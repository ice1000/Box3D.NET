// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3AABBs;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.Shared.Utils;
using static Box3D.NET.Test.BodyQueryTest;
using static Box3D.NET.Test.BroadPhaseTest;
using static Box3D.NET.Test.MeshTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class DynamicTreeTest
    {
        public const int PROXY_COUNT = 300;

        public static uint s_seed = 12345;

        public static uint NextRandom()
        {
            s_seed = 1664525u * s_seed + 1013904223u;
            return s_seed;
        }

        public static float RandomFloat(float lo, float hi)
        {
            float t = (float)(NextRandom() >> 8) / (1 << 24);
            return lo + t * (hi - lo);
        }

        public static B3AABB RandomBox(float extent, float size)
        {
            Vector3 center = new Vector3(RandomFloat(-extent, extent), RandomFloat(-extent, extent), RandomFloat(-extent, extent));
            Vector3 half = new Vector3(RandomFloat(0.1f, size), RandomFloat(0.1f, size), RandomFloat(0.1f, size));
            return new B3AABB { lowerBound = b3Sub(center, half), upperBound = b3Add(center, half) };
        }

        /// <summary>
        /// Every test seeds user data with the index of the box it created the proxy from, so the sets
        /// are keyed on user data. Proxy ids recycle, box indices do not.
        /// A callback cannot fail the test directly, so bad news rides back on the context.
        /// </summary>
        public static bool CollectCallback(int proxyId, ulong userData, object context)
        {
            HitSet set = (HitSet)context;
            if (set.count >= PROXY_COUNT || (int)userData < 0 || (int)userData >= PROXY_COUNT)
            {
                set.bad = true;
                return false;
            }

            set.ids[set.count] = (int)userData;
            set.count += 1;
            return true;
        }

        public static int CompareInt(object a, object b)
        {
            int x = Unsafe.Unbox<int>(a);
            int y = Unsafe.Unbox<int>(b);
            return x < y ? -1 : (x > y ? 1 : 0);
        }

        public static int SameSet(HitSet a, HitSet b)
        {
            Assert.That(a.bad == false);
            Assert.That(b.bad == false);
            Assert.That(a.count == b.count);
            System.Array.Sort(a.ids, 0, a.count);
            System.Array.Sort(b.ids, 0, b.count);
            for (int i = 0; i < a.count; ++i)
            {
                Assert.That(a.ids[i] == b.ids[i]);
            }

            return 0;
        }

        /// <summary>
        /// The tree must agree with a linear scan over the stored boxes. This is the gate on the
        /// SIMD box helpers, which have three separate lane layouts.
        /// </summary>
        [Test]
        public static void TreeQueryBruteForce()
        {
            s_seed = 12345;

            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3FixedArray300<B3AABB> boxes = default;
            B3FixedArray300<int> proxies = default;

            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                boxes[i] = RandomBox(6.0f, 1.5f);
                proxies[i] = b3DynamicTree_CreateProxy(tree, boxes[i], B3_DEFAULT_CATEGORY_BITS, (ulong)i);
                Assert.That(proxies[i] == i);
            }

            b3DynamicTree_Validate(tree);
            Assert.That(b3DynamicTree_GetProxyCount(tree) == PROXY_COUNT);

            int totalHits = 0;
            for (int round = 0; round < 200; ++round)
            {
                B3AABB queryBox = RandomBox(7.0f, 3.0f);

                HitSet treeHits = new HitSet();
                b3DynamicTree_Query(tree, queryBox, B3_DEFAULT_MASK_BITS, false, CollectCallback, treeHits);

                HitSet bruteHits = new HitSet();
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    if (b3AABB_Overlaps(boxes[i], queryBox))
                    {
                        bruteHits.ids[bruteHits.count] = i;
                        bruteHits.count += 1;
                    }
                }

                Assert.That(SameSet(treeHits, bruteHits) == 0);
                totalHits += treeHits.count;
            }

            // Guard against the comparison above agreeing on nothing
            Assert.That(totalHits > 1000);

            b3DynamicTree_Destroy(tree);
        }

        /// <summary>
        /// Moving and enlarging every proxy exercises remove, insert, the ordered flag, the sweep refit
        /// and the partial rebuild, then the query has to still agree with the scan.
        /// </summary>
        [Test]
        public static void TreeMoveRefitRebuild()
        {
            s_seed = 777;

            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3FixedArray300<B3AABB> boxes = default;
            B3FixedArray300<int> proxies = default;

            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                boxes[i] = RandomBox(6.0f, 1.0f);
                proxies[i] = b3DynamicTree_CreateProxy(tree, boxes[i], B3_DEFAULT_CATEGORY_BITS, (ulong)i);
            }

            b3DynamicTree_Rebuild(tree, true);
            b3DynamicTree_Validate(tree);
            Assert.That(tree.dfsOrdered);

            int totalHits = 0;
            for (int round = 0; round < 8; ++round)
            {
                // Half the proxies move, half grow in place
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    if ((i & 1) == 0)
                    {
                        boxes[i] = RandomBox(6.0f, 1.0f);
                        b3DynamicTree_MoveProxy(tree, proxies[i], boxes[i]);
                    }
                    else
                    {
                        B3AABB grown = b3AABB_Inflate(boxes[i], 0.35f);
                        boxes[i] = grown;
                        b3DynamicTree_EnlargeProxy(tree, proxies[i], grown);
                    }
                }

                b3DynamicTree_Refit(tree);
                b3DynamicTree_Validate(tree);

                b3DynamicTree_Rebuild(tree, false);
                b3DynamicTree_Validate(tree);
                b3DynamicTree_ValidateNoMoved(tree);
                Assert.That(tree.dfsOrdered);

                // Every stored box must still be inside its leaf and inside the root
                B3AABB rootBounds = b3DynamicTree_GetRootBounds(tree);
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    Assert.That(b3AABB_Contains(b3DynamicTree_GetAABB(tree, proxies[i]), boxes[i]));
                    Assert.That(b3AABB_Contains(rootBounds, boxes[i]));
                    Assert.That((int)b3DynamicTree_GetUserData(tree, proxies[i]) == i);
                }

                B3AABB queryBox = RandomBox(7.0f, 3.0f);

                HitSet treeHits = new HitSet();
                b3DynamicTree_Query(tree, queryBox, B3_DEFAULT_MASK_BITS, false, CollectCallback, treeHits);

                HitSet bruteHits = new HitSet();
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    if (b3AABB_Overlaps(boxes[i], queryBox))
                    {
                        bruteHits.ids[bruteHits.count] = i;
                        bruteHits.count += 1;
                    }
                }

                Assert.That(SameSet(treeHits, bruteHits) == 0);
                totalHits += treeHits.count;
            }

            // Guard against the comparison above agreeing on nothing
            Assert.That(totalHits > 50);

            b3DynamicTree_Destroy(tree);
        }

        /// <summary>
        /// Destroying proxies in a scrambled order recycles sibling pairs through the free list and
        /// leaves the array unordered, which is the path the fallback refit has to handle.
        /// </summary>
        [Test]
        public static void TreeDestroyScrambled()
        {
            s_seed = 4242;

            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3FixedArray300<B3AABB> boxes = default;
            B3FixedArray300<int> proxies = default;
            B3FixedArray300<bool> alive = default;

            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                boxes[i] = RandomBox(10.0f, 0.8f);
                proxies[i] = b3DynamicTree_CreateProxy(tree, boxes[i], B3_DEFAULT_CATEGORY_BITS, (ulong)i);
                alive[i] = true;
            }

            for (int i = 0; i < PROXY_COUNT; i += 3)
            {
                b3DynamicTree_DestroyProxy(tree, proxies[i]);
                alive[i] = false;
            }

            b3DynamicTree_Validate(tree);

            // Re-create into the holes
            for (int i = 0; i < PROXY_COUNT; i += 3)
            {
                boxes[i] = RandomBox(10.0f, 0.8f);
                proxies[i] = b3DynamicTree_CreateProxy(tree, boxes[i], B3_DEFAULT_CATEGORY_BITS, (ulong)i);
                alive[i] = true;
            }

            b3DynamicTree_Validate(tree);
            Assert.That(b3DynamicTree_GetProxyCount(tree) == PROXY_COUNT);

            // The user data has to have followed each proxy through the churn
            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                Assert.That(alive[i]);
                Assert.That((int)b3DynamicTree_GetUserData(tree, proxies[i]) == i);
                Assert.That(b3AABB_Contains(b3DynamicTree_GetAABB(tree, proxies[i]), boxes[i]));
            }

            B3AABB queryBox = new B3AABB
            {
                lowerBound = new Vector3(-10.0f, -10.0f, -10.0f),
                upperBound = new Vector3(10.0f, 10.0f, 10.0f),
            };
            HitSet treeHits = new HitSet();
            b3DynamicTree_Query(tree, queryBox, B3_DEFAULT_MASK_BITS, false, CollectCallback, treeHits);

            HitSet bruteHits = new HitSet();
            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                if (b3AABB_Overlaps(boxes[i], queryBox))
                {
                    bruteHits.ids[bruteHits.count] = i;
                    bruteHits.count += 1;
                }
            }

            Assert.That(SameSet(treeHits, bruteHits) == 0);
            Assert.That(treeHits.count == PROXY_COUNT);

            // Empty the tree
            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                b3DynamicTree_DestroyProxy(tree, proxies[i]);
            }

            b3DynamicTree_Validate(tree);
            Assert.That(b3DynamicTree_GetProxyCount(tree) == 0);
            Assert.That(b3DynamicTree_GetHeight(tree) == 0);

            // Queries on an empty tree must be silent
            HitSet emptyHits = new HitSet();
            b3DynamicTree_Query(tree, queryBox, B3_DEFAULT_MASK_BITS, false, CollectCallback, emptyHits);
            Assert.That(emptyHits.count == 0);

            b3DynamicTree_Destroy(tree);
        }

        public static bool LeafRootCallback(int proxyId, ulong userData, object context)
        {
            LeafRootHit hit = (LeafRootHit)context;
            hit.count += 1;
            hit.proxyId = proxyId;
            hit.userData = userData;
            return true;
        }

        /// <summary>
        /// A one proxy tree is a leaf at the root with an empty node beside it, which every traversal
        /// has to survive.
        /// </summary>
        [Test]
        public static void TreeLeafRoot()
        {
            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3AABB box = new B3AABB { lowerBound = new Vector3(-1.0f, -1.0f, -1.0f), upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
            int proxyId = b3DynamicTree_CreateProxy(tree, box, B3_DEFAULT_CATEGORY_BITS, 7);

            b3DynamicTree_Validate(tree);
            Assert.That(b3DynamicTree_GetProxyCount(tree) == 1);
            Assert.That(b3DynamicTree_GetHeight(tree) == 0);
            Assert.That(b3DynamicTree_GetAreaRatio(tree) == 0.0f);
            Assert.That(b3DynamicTree_GetUserData(tree, proxyId) == 7);

            LeafRootHit hit = new LeafRootHit();
            B3AABB hitBox = new B3AABB { lowerBound = new Vector3(0.5f, 0.5f, 0.5f), upperBound = new Vector3(2.0f, 2.0f, 2.0f) };
            b3DynamicTree_Query(tree, hitBox, B3_DEFAULT_MASK_BITS, false, LeafRootCallback, hit);
            Assert.That(hit.count == 1);
            Assert.That(hit.proxyId == proxyId);
            Assert.That(hit.userData == 7);

            hit.count = 0;
            B3AABB missBox = new B3AABB { lowerBound = new Vector3(4.0f, 4.0f, 4.0f), upperBound = new Vector3(5.0f, 5.0f, 5.0f) };
            b3DynamicTree_Query(tree, missBox, B3_DEFAULT_MASK_BITS, false, LeafRootCallback, hit);
            Assert.That(hit.count == 0);

            // The rebuild has one build leaf and the refit has nothing above it
            b3DynamicTree_Rebuild(tree, true);
            b3DynamicTree_Validate(tree);
            b3DynamicTree_Refit(tree);
            b3DynamicTree_Validate(tree);
            Assert.That(b3DynamicTree_GetProxyCount(tree) == 1);

            B3AABB grown = b3AABB_Inflate(box, 1.0f);
            b3DynamicTree_EnlargeProxy(tree, proxyId, grown);
            Assert.That(b3AABB_Contains(b3DynamicTree_GetAABB(tree, proxyId), grown));

            b3DynamicTree_Destroy(tree);
        }

        /// <summary>
        /// Category bits live on the proxy now, so the filter has to bite at the leaf.
        /// </summary>
        [Test]
        public static void TreeCategoryFilter()
        {
            s_seed = 99;

            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3FixedArray300<B3AABB> boxes = default;
            B3FixedArray300<ulong> bits = default;
            B3FixedArray300<int> proxies = default;

            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                boxes[i] = RandomBox(8.0f, 0.6f);
                bits[i] = 1ul << (i % 3);
                proxies[i] = b3DynamicTree_CreateProxy(tree, boxes[i], bits[i], (ulong)i);
                Assert.That(b3DynamicTree_GetCategoryBits(tree, proxies[i]) == bits[i]);
            }

            B3AABB queryBox = new B3AABB { lowerBound = new Vector3(-8.0f, -8.0f, -8.0f), upperBound = new Vector3(8.0f, 8.0f, 8.0f) };

            // A single bit mask makes requireAll equivalent to the any-bit test, so the last pass is
            // the one that proves requireAll accepts rather than just rejects
            Span<ulong> masks = [0x1ul, 0x3ul, 0x2ul];
            Span<bool> requireAlls = [false, false, true];

            for (int pass = 0; pass < 3; ++pass)
            {
                ulong mask = masks[pass];
                bool requireAll = requireAlls[pass];

                HitSet treeHits = new HitSet();
                b3DynamicTree_Query(tree, queryBox, mask, requireAll, CollectCallback, treeHits);

                HitSet bruteHits = new HitSet();
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    bool accept = requireAll ? (bits[i] & mask) == mask : (bits[i] & mask) != 0;
                    if (accept && b3AABB_Overlaps(boxes[i], queryBox))
                    {
                        bruteHits.ids[bruteHits.count] = i;
                        bruteHits.count += 1;
                    }
                }

                Assert.That(SameSet(treeHits, bruteHits) == 0);
                Assert.That(treeHits.count > PROXY_COUNT / 4);
            }

            // requireAll with two bits can never match a single bit proxy
            HitSet noHits = new HitSet();
            b3DynamicTree_Query(tree, queryBox, 0x5ul, true, CollectCallback, noHits);
            Assert.That(noHits.count == 0);

            // Changing the bits has to change the filter without touching the structure
            b3DynamicTree_SetCategoryBits(tree, proxies[0], 0x8ul);
            Assert.That(b3DynamicTree_GetCategoryBits(tree, proxies[0]) == 0x8ul);
            b3DynamicTree_Validate(tree);

            HitSet oneHit = new HitSet();
            b3DynamicTree_Query(tree, queryBox, 0x8ul, false, CollectCallback, oneHit);
            Assert.That(oneHit.count == 1);
            Assert.That(oneHit.ids[0] == 0);

            b3DynamicTree_Destroy(tree);
        }

        /// <summary>
        /// Returning -1 skips the proxy without shrinking the fraction, so the traversal keeps going
        /// and reports every proxy whose node box the segment crosses.
        /// </summary>
        public static float RayCastCollectCallback(in B3RayCastInput input, int proxyId, ulong userData, object context)
        {
            HitSet set = (HitSet)context;
            if (set.count >= PROXY_COUNT || (int)userData < 0 || (int)userData >= PROXY_COUNT)
            {
                set.bad = true;
                return 0.0f;
            }

            set.ids[set.count] = (int)userData;
            set.count += 1;
            return -1.0f;
        }

        public static float BoxCastCollectCallback(in B3BoxCastInput input, int proxyId, ulong userData, object context)
        {
            HitSet set = (HitSet)context;
            if (set.count >= PROXY_COUNT || (int)userData < 0 || (int)userData >= PROXY_COUNT)
            {
                set.bad = true;
                return 0.0f;
            }

            set.ids[set.count] = (int)userData;
            set.count += 1;
            return -1.0f;
        }

        /// <summary>
        /// The casts pop a pair, test both nodes and order the survivors. A ray that skips every hit
        /// must still reach every proxy its segment crosses.
        /// </summary>
        [Test]
        public static void TreeCastBruteForce()
        {
            s_seed = 31337;

            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3FixedArray300<B3AABB> boxes = default;
            B3FixedArray300<int> proxies = default;

            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                boxes[i] = RandomBox(6.0f, 1.0f);
                proxies[i] = b3DynamicTree_CreateProxy(tree, boxes[i], B3_DEFAULT_CATEGORY_BITS, (ulong)i);
            }

            b3DynamicTree_Rebuild(tree, true);
            b3DynamicTree_Validate(tree);

            int totalCrossings = 0;
            for (int round = 0; round < 100; ++round)
            {
                Vector3 origin = new Vector3(RandomFloat(-8.0f, 8.0f), RandomFloat(-8.0f, 8.0f), RandomFloat(-8.0f, 8.0f));
                Vector3 translation = new Vector3(RandomFloat(-16.0f, 16.0f), RandomFloat(-16.0f, 16.0f), RandomFloat(-16.0f, 16.0f));

                B3RayCastInput rayInput = new B3RayCastInput { origin = origin, translation = translation, maxFraction = 1.0f };

                HitSet treeHits = new HitSet();
                b3DynamicTree_RayCast(tree, rayInput, B3_DEFAULT_MASK_BITS, false, RayCastCollectCallback, treeHits);
                Assert.That(treeHits.bad == false);

                // The tree may report a superset because it tests the node box, not the shape. Every
                // proxy the segment actually crosses has to be in there.
                Vector3 p2 = b3MulAdd(origin, 1.0f, translation);
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    float minFraction = 0.0f;
                    float maxFraction = 1.0f;
                    if (b3RayCastAABB(boxes[i], origin, p2, ref minFraction, ref maxFraction) == false)
                    {
                        continue;
                    }

                    bool found = false;
                    for (int j = 0; j < treeHits.count; ++j)
                    {
                        if (treeHits.ids[j] == i)
                        {
                            found = true;
                            break;
                        }
                    }

                    Assert.That(found);
                    totalCrossings += 1;
                }

                // Every reported proxy has to at least overlap the segment box
                B3AABB segmentBox = new B3AABB { lowerBound = b3Min(origin, p2), upperBound = b3Max(origin, p2) };
                for (int j = 0; j < treeHits.count; ++j)
                {
                    Assert.That(b3AABB_Overlaps(boxes[treeHits.ids[j]], segmentBox));
                }

                // A zero extent box cast has to reach the same proxies as the ray
                B3AABB castBox = new B3AABB { lowerBound = origin, upperBound = origin };
                B3BoxCastInput boxInput = new B3BoxCastInput { box = castBox, translation = translation, maxFraction = 1.0f };

                HitSet boxHits = new HitSet();
                b3DynamicTree_BoxCast(tree, boxInput, B3_DEFAULT_MASK_BITS, false, BoxCastCollectCallback, boxHits);
                Assert.That(boxHits.bad == false);

                for (int j = 0; j < treeHits.count; ++j)
                {
                    bool found = false;
                    for (int k = 0; k < boxHits.count; ++k)
                    {
                        if (boxHits.ids[k] == treeHits.ids[j])
                        {
                            found = true;
                            break;
                        }
                    }

                    Assert.That(found);
                }
            }

            // Guard against the comparisons above agreeing on nothing
            Assert.That(totalCrossings > 100);

            b3DynamicTree_Destroy(tree);
        }

        public static float DistanceToBoxSqr(Vector3 point, B3AABB box)
        {
            Vector3 r = b3Sub(point, b3Clamp(point, box.lowerBound, box.upperBound));
            return b3Dot(r, r);
        }

        public static float ClosestCollectCallback(float distanceSqrMin, int proxyId, ulong userData, object context)
        {
            ClosestResult result = (ClosestResult)context;
            if ((int)userData != proxyId)
            {
                result.bad = true;
                return distanceSqrMin;
            }

            float d = DistanceToBoxSqr(result.point, result.boxes[proxyId]);
            return d < distanceSqrMin ? d : distanceSqrMin;
        }

        /// <summary>
        /// The closest query orders by distance and prunes on the running minimum, so seeding it from
        /// the root pair has to be right or it prunes away a whole half of the tree.
        /// </summary>
        [Test]
        public static void TreeQueryClosest()
        {
            s_seed = 5150;

            B3DynamicTree tree = b3DynamicTree_Create(16);

            B3AABB[] boxes = new B3AABB[300];
            for (int i = 0; i < PROXY_COUNT; ++i)
            {
                boxes[i] = RandomBox(6.0f, 0.9f);
                int proxyId = b3DynamicTree_CreateProxy(tree, boxes[i], B3_DEFAULT_CATEGORY_BITS, (ulong)i);
                Assert.That(proxyId == i);
            }

            for (int round = 0; round < 100; ++round)
            {
                Vector3 point = new Vector3(RandomFloat(-8.0f, 8.0f), RandomFloat(-8.0f, 8.0f), RandomFloat(-8.0f, 8.0f));

                float bruteBest = float.MaxValue;
                for (int i = 0; i < PROXY_COUNT; ++i)
                {
                    float d = DistanceToBoxSqr(point, boxes[i]);
                    if (d < bruteBest)
                    {
                        bruteBest = d;
                    }
                }

                // The callback reports the exact box distance, so the pruned search has to land on the
                // same minimum as the scan. Same arithmetic both ways, so this is an exact compare.
                ClosestResult result = new ClosestResult { boxes = boxes, point = point };
                float minDistanceSqr = float.MaxValue;
                b3DynamicTree_QueryClosest(tree, point, B3_DEFAULT_MASK_BITS, false, ClosestCollectCallback, result, ref minDistanceSqr);

                Assert.That(result.bad == false);
                Assert.That(minDistanceSqr == bruteBest);
            }

            b3DynamicTree_Destroy(tree);
        }
    }
}
