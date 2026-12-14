// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3AABBs;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3DynamicTrees
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsLeaf(in B3TreeNode node)
        {
            return (node.flagIndex & B3_LEAF_NODE) == B3_LEAF_NODE;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsNodeMoved(in B3TreeNode node)
        {
            return (node.flagIndex & B3_MOVED_NODE) == B3_MOVED_NODE;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsEmptyNode(in B3TreeNode node)
        {
            return node.flagIndex == B3_EMPTY_NODE;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetLeftChild(in B3TreeNode node)
        {
            return (int)(node.flagIndex & B3_NODE_INDEX_MASK);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetProxyId(in B3TreeNode node)
        {
            return (int)(node.flagIndex & B3_NODE_INDEX_MASK);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetRootPair(ReadOnlySpan<B3TreeNode> nodes)
        {
            ref readonly B3TreeNode root = ref nodes[B3_ROOT_NODE];
            return b3IsLeaf(root) ? B3_ROOT_NODE : b3GetLeftChild(root);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeNode b3MakeEmptyNode()
        {
            return new B3TreeNode
            {
                aabb = new B3AABB
                {
                    lowerBound = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity),
                    upperBound = new Vector3(-float.PositiveInfinity, -float.PositiveInfinity, -float.PositiveInfinity),
                },
                flagIndex = B3_EMPTY_NODE,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeView b3MakeTreeView(B3DynamicTree tree)
        {
            B3TreeView view = new B3TreeView { nodes = tree.nodes, proxies = tree.proxies };
            return view;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3HasTreeMoved(B3DynamicTree tree)
        {
            return b3IsNodeMoved(tree.nodes[B3_ROOT_NODE]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3NeedsRebuild(B3DynamicTree tree)
        {
            return b3IsNodeMoved(tree.nodes[B3_ROOT_NODE]) || tree.dfsOrdered == false;
        }

        /// <summary>
        /// The free sibling pair list is chained through the parent index of their first node. A pair comes from the
        /// free list when there is one and from the bump pointer otherwise. A rebuild empties the free list, so
        /// allocations can just bump.
        /// </summary>
        public static int b3AllocateSiblingPair(B3DynamicTree tree)
        {
            // Allocate from free list.
            if (tree.pairFreeList != B3_NULL_INDEX)
            {
                int pair2 = tree.pairFreeList;
                tree.pairFreeList = tree.parents[pair2];
                return pair2;
            }

            // Extend the bump allocator if needed.
            if (tree.nodeEnd + 2 > tree.nodeCapacity)
            {
                int oldCapacity = tree.nodeCapacity;
                int newCapacity = oldCapacity + (oldCapacity >> 1);
                newCapacity += newCapacity & 1;
                tree.nodes = b3GrowAlloc(tree.nodes, oldCapacity, newCapacity);
                tree.parents = b3GrowAlloc(tree.parents, oldCapacity, newCapacity);
                tree.nodeCapacity = newCapacity;

                // The spare has to match, the rebuild allocates it again.
                b3Free(tree.swapNodes);
                tree.swapNodes = null;
            }

            int pair = tree.nodeEnd;
            tree.nodeEnd += 2;
            return pair;
        }

        public static void b3FreePair(B3DynamicTree tree, int pair)
        {
            B3_ASSERT((pair & 1) == 0 && 2 <= pair && pair < tree.nodeEnd);
            tree.nodes[pair] = b3MakeEmptyNode();
            tree.nodes[pair + 1] = b3MakeEmptyNode();
            tree.parents[pair] = tree.pairFreeList;
            tree.parents[pair + 1] = B3_NULL_INDEX;
            tree.pairFreeList = pair;
        }

        /// <summary>
        /// Constructing the tree initializes the node pool.
        /// </summary>
        public static B3DynamicTree b3DynamicTree_Create(int proxyCapacity)
        {
            int capacity = b3MaxInt(proxyCapacity, 16);

            // Intentionally _not_ initialized with brace initialization, which can leave
            // uninitialized gaps.
            B3DynamicTree tree = new B3DynamicTree();

            // memset needed for deterministic serialization
            tree.CopyFrom(new B3DynamicTree());

            tree.version = B3_DYNAMIC_TREE_VERSION;

            // A tree of n proxies has 2n - 1 nodes plus the empty node beside the root
            tree.nodeCapacity = 2 * capacity;
            tree.nodes = b3Alloc<B3TreeNode>(tree.nodeCapacity);
            tree.parents = b3Alloc<int>(tree.nodeCapacity);
            tree.pairFreeList = B3_NULL_INDEX;

            // The root and the empty node always exist
            tree.nodes[B3_ROOT_NODE] = b3MakeEmptyNode();
            tree.nodes[B3_ROOT_NODE + 1] = b3MakeEmptyNode();
            tree.parents[B3_ROOT_NODE] = B3_NULL_INDEX;
            tree.parents[B3_ROOT_NODE + 1] = B3_NULL_INDEX;

            // This is the bump index.
            tree.nodeEnd = 2;
            tree.dfsOrdered = true;

            tree.proxyCapacity = capacity;
            tree.proxyCount = 0;
            tree.proxies = b3Alloc<B3TreeProxy>(tree.proxyCapacity);

            // Build a linked list for the free list.
            for (int i = 0; i < tree.proxyCapacity - 1; ++i)
            {
                tree.proxies[i].node = B3_NULL_INDEX;
                tree.proxies[i].next = i + 1;
            }

            tree.proxies[tree.proxyCapacity - 1].node = B3_NULL_INDEX;
            tree.proxies[tree.proxyCapacity - 1].next = B3_NULL_INDEX;
            tree.proxyFreeList = 0;

            tree.swapNodes = null;
            tree.leafIndices = null;
            tree.leafNodes = null;
            tree.leafBoxes = null;
            tree.leafCenters = null;
            tree.binIndices = null;
            tree.rebuildCapacity = 0;

            return tree;
        }

        /// <summary>
        /// Destroy the tree, freeing the node pool.
        /// </summary>
        public static void b3DynamicTree_Destroy(B3DynamicTree tree)
        {
            b3Free(tree.nodes);
            b3Free(tree.parents);
            b3Free(tree.proxies);
            b3Free(tree.swapNodes);
            b3Free(tree.leafIndices);
            b3Free(tree.leafNodes);
            b3Free(tree.leafBoxes);
            b3Free(tree.leafCenters);
            b3Free(tree.binIndices);

            tree.CopyFrom(new B3DynamicTree());
        }

        /// <summary>
        /// Allocate a proxy from the pool. Grow the pool if necessary.
        /// </summary>
        public static int b3AllocateProxy(B3DynamicTree tree)
        {
            // Expand the pool as needed.
            if (tree.proxyFreeList == B3_NULL_INDEX)
            {
                B3_ASSERT(tree.proxyCount == tree.proxyCapacity);

                // The free list is empty. Rebuild a bigger pool.
                // A restored pool can have capacity 1, so guarantee strict growth.
                int oldCapacity = tree.proxyCapacity;
                tree.proxyCapacity += b3MaxInt(oldCapacity >> 1, 1);
                tree.proxies = b3GrowAlloc(tree.proxies, oldCapacity, tree.proxyCapacity);

                // Build a linked list for the free list.
                for (int i = oldCapacity; i < tree.proxyCapacity - 1; ++i)
                {
                    tree.proxies[i].node = B3_NULL_INDEX;
                    tree.proxies[i].next = i + 1;
                }

                tree.proxies[tree.proxyCapacity - 1].node = B3_NULL_INDEX;
                tree.proxies[tree.proxyCapacity - 1].next = B3_NULL_INDEX;
                tree.proxyFreeList = oldCapacity;
            }

            // Peel a proxy off the free list.
            int proxyIndex = tree.proxyFreeList;
            tree.proxyFreeList = tree.proxies[proxyIndex].next;
            tree.proxies[proxyIndex] = default;
            tree.proxies[proxyIndex].node = B3_NULL_INDEX;
            tree.proxies[proxyIndex].next = B3_NULL_INDEX;
            ++tree.proxyCount;
            return proxyIndex;
        }

        /// <summary>
        /// Return a proxy to the pool.
        /// </summary>
        public static void b3FreeProxy(B3DynamicTree tree, int proxyId)
        {
            B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);
            B3_ASSERT(0 < tree.proxyCount);
            tree.proxies[proxyId].node = B3_NULL_INDEX;
            tree.proxies[proxyId].next = tree.proxyFreeList;
            tree.proxyFreeList = proxyId;
            --tree.proxyCount;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetNodeHeight(in B3TreeNode node)
        {
            return b3IsLeaf(node) ? 0 : node.height;
        }

        /// <summary>
        /// The internal node above a children pair
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeNode b3MakeInternalNode(ReadOnlySpan<B3TreeNode> nodes, int pair)
        {
            ref readonly B3TreeNode c1 = ref nodes[pair];
            ref readonly B3TreeNode c2 = ref nodes[pair + 1];

            B3TreeNode node = default;
            b3StoreAABBV(ref node.aabb, b3UnionPairV(nodes[pair]), true);
            node.flagIndex = (uint)pair | ((c1.flagIndex | c2.flagIndex) & B3_MOVED_NODE);
            node.height = 1 + b3MaxInt(b3GetNodeHeight(c1), b3GetNodeHeight(c2));
            return node;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeNode b3MakeLeafNode(B3AABB aabb, int proxyId, ulong userData, bool moved)
        {
            B3TreeNode node = default;
            node.aabb = aabb;
            node.flagIndex = (uint)proxyId | B3_LEAF_NODE | (moved ? B3_MOVED_NODE : 0);
            node.shapeIndex = (int)(uint)userData;
            return node;
        }

        /// <summary>
        /// A node landed at a new index, so tell what hangs below it
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3LinkChildren(B3DynamicTree tree, int nodeIndex)
        {
            ref readonly B3TreeNode node = ref tree.nodes[nodeIndex];
            if (b3IsLeaf(node))
            {
                tree.proxies[b3GetProxyId(node)].node = nodeIndex;
            }
            else
            {
                int pair = b3GetLeftChild(node);
                tree.parents[pair] = nodeIndex;
                tree.parents[pair + 1] = nodeIndex;
            }
        }

        /// <summary>
        /// The sweep refit visits indices from high to low, so it needs every child above its parent
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsNodeOrdered(ReadOnlySpan<B3TreeNode> nodes, int nodeIndex)
        {
            ref readonly B3TreeNode node = ref nodes[nodeIndex];
            return b3IsLeaf(node) || nodeIndex < b3GetLeftChild(node);
        }

        /// <summary>
        /// Suppose B (or C) is an internal node, then the lowest cost would be one of two cases:
        /// case1: D becomes a sibling of B
        /// case2: D becomes a descendant of B along with a new internal node of area(D).
        /// </summary>
        public static int b3FindBestSibling(B3DynamicTree tree, B3AABB boxD)
        {
            Vector3 centerD = b3AABB_Center(boxD);
            float areaD = b3Perimeter(boxD);

            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            int nodeIndex = B3_ROOT_NODE;

            if (b3IsLeaf(nodes[nodeIndex]))
            {
                return nodeIndex;
            }

            B3AABB rootBox = nodes[nodeIndex].aabb;

            // Area of current node
            float areaBase = b3Perimeter(rootBox);

            // Area of inflated node
            float directCost = b3Perimeter(b3AABB_Union(rootBox, boxD));
            float inheritedCost = 0.0f;

            int bestSibling = nodeIndex;
            float bestCost = directCost;

            // Descend the tree, following a single greedy path.
            for (; ; )
            {
                int child1 = b3GetLeftChild(nodes[nodeIndex]);
                int child2 = child1 + 1;

                // Cost of creating a new parent for this node and the new leaf
                float cost = directCost + inheritedCost;

                // Sometimes there are multiple identical costs within tolerance.
                // This breaks the ties using the centroid distance.
                if (cost < bestCost)
                {
                    bestSibling = nodeIndex;
                    bestCost = cost;
                }

                // Inheritance cost seen by children
                inheritedCost += directCost - areaBase;

                bool leaf1 = b3IsLeaf(nodes[child1]);
                bool leaf2 = b3IsLeaf(nodes[child2]);

                // Cost of descending into child 1
                float lowerCost1 = float.MaxValue;
                B3AABB box1 = nodes[child1].aabb;
                float directCost1 = b3Perimeter(b3AABB_Union(box1, boxD));
                float area1 = 0.0f;
                if (leaf1)
                {
                    // Child 1 is a leaf
                    // Cost of creating new node and increasing area of node P
                    float cost1 = directCost1 + inheritedCost;
                    if (cost1 < bestCost)
                    {
                        bestSibling = child1;
                        bestCost = cost1;
                    }
                }
                else
                {
                    // Child 1 is an internal node
                    area1 = b3Perimeter(box1);

                    // Lower bound cost of inserting under child 1. The minimum accounts for two possibilities:
                    // 1. Child1 could be the sibling with cost1 = inheritedCost + directCost1
                    // 2. A descendant of child1 could be the sibling with the lower bound cost of
                    //       cost1 = inheritedCost + (directCost1 - area1) + areaD
                    // This minimum here leads to the minimum of these two costs.
                    lowerCost1 = inheritedCost + directCost1 + b3MinFloat(areaD - area1, 0.0f);
                }

                // Cost of descending into child 2
                float lowerCost2 = float.MaxValue;
                B3AABB box2 = nodes[child2].aabb;
                float directCost2 = b3Perimeter(b3AABB_Union(box2, boxD));
                float area2 = 0.0f;
                if (leaf2)
                {
                    float cost2 = directCost2 + inheritedCost;
                    if (cost2 < bestCost)
                    {
                        bestSibling = child2;
                        bestCost = cost2;
                    }
                }
                else
                {
                    area2 = b3Perimeter(box2);
                    lowerCost2 = inheritedCost + directCost2 + b3MinFloat(areaD - area2, 0.0f);
                }

                if (leaf1 && leaf2)
                {
                    break;
                }

                // Can the cost possibly be decreased?
                if (bestCost <= lowerCost1 && bestCost <= lowerCost2)
                {
                    break;
                }

                if (lowerCost1 == lowerCost2 && leaf1 == false)
                {
                    B3_ASSERT(lowerCost1 < 3.40282347e+38f);
                    B3_ASSERT(lowerCost2 < 3.40282347e+38f);

                    // No clear choice based on lower bound surface area. This can happen when both
                    // children fully contain D. Fall back to node distance.
                    Vector3 d1 = b3Sub(b3AABB_Center(box1), centerD);
                    Vector3 d2 = b3Sub(b3AABB_Center(box2), centerD);
                    lowerCost1 = b3LengthSquared(d1);
                    lowerCost2 = b3LengthSquared(d2);
                }

                // Descend
                if (lowerCost1 < lowerCost2 && leaf1 == false)
                {
                    nodeIndex = child1;
                    areaBase = area1;
                    directCost = directCost1;
                }
                else
                {
                    nodeIndex = child2;
                    areaBase = area2;
                    directCost = directCost2;
                }
            }

            return bestSibling;
        }

        /// <summary>
        /// Swap a child of A with a grandchild under the other child.
        /// Example swapping B with G:
        /// (A (B (D E) C (F G)) -&gt; (A (G) C (F B (D E))
        /// </summary>
        public static void b3SwapNodes(B3DynamicTree tree, int iDown, int iUp)
        {
            Span<B3TreeNode> nodes = tree.nodes;
            (nodes[iDown], nodes[iUp]) = (nodes[iUp], nodes[iDown]);
            b3LinkChildren(tree, iDown);
            b3LinkChildren(tree, iUp);

            if (b3IsNodeOrdered(nodes, iDown) == false || b3IsNodeOrdered(nodes, iUp) == false)
            {
                tree.dfsOrdered = false;
            }

            // The sibling of the node that went down holds a different subtree now
            int iC = iDown ^ 1;
            nodes[iC] = b3MakeInternalNode(nodes, b3GetLeftChild(nodes[iC]));
        }

        /// <summary>
        /// Perform a left or right rotation if node A is imbalanced.
        /// Tree: (A (B (D E) C (F G))
        /// </summary>
        public static void b3RotateNodes(B3DynamicTree tree, int iA)
        {
            Span<B3TreeNode> nodes = tree.nodes;
            ref readonly B3TreeNode A = ref nodes[iA];
            B3_ASSERT(b3IsLeaf(A) == false);

            int iB = b3GetLeftChild(A);
            int iC = iB + 1;
            ref readonly B3TreeNode B = ref nodes[iB];
            ref readonly B3TreeNode C = ref nodes[iC];

            bool leafB = b3IsLeaf(B);
            bool leafC = b3IsLeaf(C);
            if (leafB && leafC)
            {
                return;
            }

            int bestDown = B3_NULL_INDEX;
            int bestUp = B3_NULL_INDEX;
            float bestDelta = 0.0f;

            if (leafC == false)
            {
                // Swap B with F or G
                int iF = b3GetLeftChild(C);
                int iG = iF + 1;
                float areaC = b3Perimeter(C.aabb);

                // B <-> F then C (B G)
                float deltaBF = b3Perimeter(b3UnionV(B.aabb, nodes[iG].aabb)) - areaC;
                if (deltaBF < bestDelta)
                {
                    bestDown = iB;
                    bestUp = iF;
                    bestDelta = deltaBF;
                }

                // B <-> G then C (F B)
                float deltaBG = b3Perimeter(b3UnionV(B.aabb, nodes[iF].aabb)) - areaC;
                if (deltaBG < bestDelta)
                {
                    bestDown = iB;
                    bestUp = iG;
                    bestDelta = deltaBG;
                }
            }

            if (leafB == false)
            {
                // Swap C with D or E
                int iD = b3GetLeftChild(B);
                int iE = iD + 1;
                float areaB = b3Perimeter(B.aabb);

                // C <-> D then B (C E)
                float deltaCD = b3Perimeter(b3UnionV(C.aabb, nodes[iE].aabb)) - areaB;
                if (deltaCD < bestDelta)
                {
                    bestDown = iC;
                    bestUp = iD;
                    bestDelta = deltaCD;
                }

                // C <-> E then B (D C)
                float deltaCE = b3Perimeter(b3UnionV(C.aabb, nodes[iD].aabb)) - areaB;
                if (deltaCE < bestDelta)
                {
                    bestDown = iC;
                    bestUp = iE;
                    bestDelta = deltaCE;
                }
            }

            if (bestDown != B3_NULL_INDEX)
            {
                b3SwapNodes(tree, bestDown, bestUp);
            }
        }

        public static void b3InsertLeaf(B3DynamicTree tree, B3AABB aabb, int proxyId, bool moved, bool shouldRotate)
        {
            ref B3TreeProxy proxy = ref tree.proxies[proxyId];
            B3TreeNode leaf = b3MakeLeafNode(aabb, proxyId, proxy.userData, moved);

            if (b3IsEmptyNode(tree.nodes[B3_ROOT_NODE]))
            {
                tree.nodes[B3_ROOT_NODE] = leaf;
                proxy.node = B3_ROOT_NODE;
                return;
            }

            int sibling = b3FindBestSibling(tree, aabb);

            // The sibling's position becomes the new parent. The sibling moves down into a new pair
            // beside the leaf, which puts it below its own children when it is internal.
            int pair = b3AllocateSiblingPair(tree);
            Span<B3TreeNode> nodes = tree.nodes;
            Span<int> parents = tree.parents;

            nodes[pair] = nodes[sibling];
            nodes[pair + 1] = leaf;
            parents[pair] = sibling;
            parents[pair + 1] = sibling;
            b3LinkChildren(tree, pair);
            proxy.node = pair + 1;

            nodes[sibling] = b3MakeInternalNode(nodes, pair);

            if (b3IsNodeOrdered(nodes, sibling) == false || b3IsNodeOrdered(nodes, pair) == false)
            {
                tree.dfsOrdered = false;
            }

            // Walk back up the tree refitting ancestors, the root included.
            int index = sibling;
            while (index != B3_NULL_INDEX)
            {
                if (shouldRotate)
                {
                    b3RotateNodes(tree, index);
                }

                nodes[index] = b3MakeInternalNode(nodes, b3GetLeftChild(nodes[index]));
                index = parents[index];
            }
        }

        public static void b3RemoveLeaf(B3DynamicTree tree, int proxyId)
        {
            Span<B3TreeNode> nodes = tree.nodes;
            Span<int> parents = tree.parents;

            int leaf = tree.proxies[proxyId].node;
            B3_ASSERT(0 <= leaf && leaf < tree.nodeEnd);
            B3_ASSERT(b3IsLeaf(nodes[leaf]) && b3GetProxyId(nodes[leaf]) == proxyId);

            if (leaf == B3_ROOT_NODE)
            {
                nodes[B3_ROOT_NODE] = b3MakeEmptyNode();
                return;
            }

            // The sibling takes the parent's position and the pair is freed. This keeps the order,
            // the sibling only moves down.
            int parent = parents[leaf];
            nodes[parent] = nodes[leaf ^ 1];
            b3LinkChildren(tree, parent);
            b3FreePair(tree, leaf & ~1);

            // Update ancestors.
            int index = parents[parent];
            while (index != B3_NULL_INDEX)
            {
                nodes[index] = b3MakeInternalNode(nodes, b3GetLeftChild(nodes[index]));
                index = parents[index];
            }
        }

        /// <summary>
        /// Create a proxy in the tree as a leaf node. We return the index of the node instead of a pointer so that we can grow
        /// the node pool.
        /// </summary>
        public static int b3CreateTreeProxyInternal(B3DynamicTree tree, B3AABB aabb, ulong categoryBits, ulong userData, bool markMoved)
        {
            B3_VALIDATE(b3IsValidAABB(aabb));

            int proxyId = b3AllocateProxy(tree);

            ref B3TreeProxy proxy = ref tree.proxies[proxyId];
            proxy.categoryBits = categoryBits;
            proxy.userData = userData;

            bool shouldRotate = true;
            b3InsertLeaf(tree, aabb, proxyId, markMoved, shouldRotate);

            return proxyId;
        }

        /// <summary>
        /// Create a proxy. Provide an AABB and a userData value.
        /// </summary>
        public static int b3DynamicTree_CreateProxy(B3DynamicTree tree, B3AABB aabb, ulong categoryBits, ulong userData)
        {
            return b3CreateTreeProxyInternal(tree, aabb, categoryBits, userData, false);
        }

        /// <summary>
        /// Destroy a proxy. This asserts if the id is invalid.
        /// </summary>
        public static void b3DynamicTree_DestroyProxy(B3DynamicTree tree, int proxyId)
        {
            B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);

            b3RemoveLeaf(tree, proxyId);
            b3FreeProxy(tree, proxyId);
        }

        /// <summary>
        /// Get the number of proxies created
        /// </summary>
        public static int b3DynamicTree_GetProxyCount(B3DynamicTree tree)
        {
            return tree.proxyCount;
        }

        public static void b3DynamicTree_MoveProxyInternal(B3DynamicTree tree, int proxyId, B3AABB aabb, bool markMoved)
        {
            B3_VALIDATE(b3IsValidAABB(aabb));
            B3_VALIDATE(aabb.upperBound.X - aabb.lowerBound.X < (1.0e5f * b3GetLengthUnitsPerMeter()));
            B3_VALIDATE(aabb.upperBound.Y - aabb.lowerBound.Y < (1.0e5f * b3GetLengthUnitsPerMeter()));
            B3_VALIDATE(aabb.upperBound.Z - aabb.lowerBound.Z < (1.0e5f * b3GetLengthUnitsPerMeter()));
            B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);

            b3RemoveLeaf(tree, proxyId);

            bool shouldRotate = false;
            b3InsertLeaf(tree, aabb, proxyId, markMoved, shouldRotate);
        }

        /// <summary>
        /// Move a proxy to a new AABB by removing and reinserting into the tree.
        /// </summary>
        public static void b3DynamicTree_MoveProxy(B3DynamicTree tree, int proxyId, B3AABB aabb)
        {
            b3DynamicTree_MoveProxyInternal(tree, proxyId, aabb, false);
        }

        /// <summary>
        /// Enlarge a proxy and enlarge ancestors as necessary.
        /// </summary>
        public static void b3DynamicTree_EnlargeProxy(B3DynamicTree tree, int proxyId, B3AABB aabb)
        {
            B3_VALIDATE(b3IsValidAABB(aabb));
            B3_VALIDATE(aabb.upperBound.X - aabb.lowerBound.X < (1.0e5f * b3GetLengthUnitsPerMeter()));
            B3_VALIDATE(aabb.upperBound.Y - aabb.lowerBound.Y < (1.0e5f * b3GetLengthUnitsPerMeter()));
            B3_VALIDATE(aabb.upperBound.Z - aabb.lowerBound.Z < (1.0e5f * b3GetLengthUnitsPerMeter()));
            B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);

            Span<B3TreeNode> nodes = tree.nodes;
            ReadOnlySpan<int> parents = tree.parents;

            int index = tree.proxies[proxyId].node;
            ref B3TreeNode node = ref nodes[index];
            B3_ASSERT(b3IsLeaf(node));

            // Caller must ensure this
            B3_VALIDATE(b3AABB_Contains(node.aabb, aabb) == false);

            node.aabb = aabb;
            node.flagIndex |= B3_MOVED_NODE;

            index = parents[index];
            while (index != B3_NULL_INDEX)
            {
                node = ref nodes[index];
                bool changed = b3EnlargeAABB(ref node.aabb, aabb);

                // This is marked to ensure the root is marked in this loop or the one below.
                node.flagIndex |= B3_MOVED_NODE;

                index = parents[index];

                if (changed == false)
                {
                    break;
                }
            }

            // Mark all the way up to the root.
            while (index != B3_NULL_INDEX)
            {
                node = ref nodes[index];
                if ((node.flagIndex & B3_MOVED_NODE) != 0)
                {
                    // Early out because this ancestor was previously ascended and marked as moved.
                    break;
                }

                node.flagIndex |= B3_MOVED_NODE;
                index = parents[index];
            }
        }

        /// <summary>
        /// Modify the category bits on a proxy. This is an expensive operation.
        /// </summary>
        public static void b3DynamicTree_SetCategoryBits(B3DynamicTree tree, int proxyId, ulong categoryBits)
        {
            B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);
            tree.proxies[proxyId].categoryBits = categoryBits;
        }

        /// <summary>
        /// Get the category bits on a proxy.
        /// </summary>
        public static ulong b3DynamicTree_GetCategoryBits(B3DynamicTree tree, int proxyId)
        {
            B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);
            return tree.proxies[proxyId].categoryBits;
        }

        /// <summary>
        /// Get the height of the binary tree.
        /// </summary>
        public static int b3DynamicTree_GetHeight(B3DynamicTree tree)
        {
            return b3GetNodeHeight(tree.nodes[B3_ROOT_NODE]);
        }

        /// <summary>
        /// Get the ratio of the sum of the node areas to the root area.
        /// </summary>
        public static float b3DynamicTree_GetAreaRatio(B3DynamicTree tree)
        {
            if (tree.proxyCount == 0)
            {
                return 0.0f;
            }

            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            float rootArea = b3Perimeter(nodes[B3_ROOT_NODE].aabb);
            if (rootArea <= 0.0f)
            {
                return 0.0f;
            }

            // Free nodes and the empty node are leaf tagged.
            float internalArea = 0.0f;
            int nodeEnd = tree.nodeEnd;
            for (int i = 2; i < nodeEnd; ++i)
            {
                if (b3IsLeaf(nodes[i]) == false)
                {
                    internalArea += b3Perimeter(nodes[i].aabb);
                }
            }

            return internalArea / rootArea;
        }

        /// <summary>
        /// Get the bounding box that contains the entire tree
        /// </summary>
        public static B3AABB b3DynamicTree_GetRootBounds(B3DynamicTree tree)
        {
            if (tree.proxyCount == 0)
            {
                return new B3AABB { lowerBound = b3Vec3_zero, upperBound = b3Vec3_zero };
            }

            return tree.nodes[B3_ROOT_NODE].aabb;
        }

        public static int b3ValidateSubtree(B3DynamicTree tree, int nodeIndex, ref int leafCount)
        {
            B3_ASSERT(0 <= nodeIndex && nodeIndex < tree.nodeEnd);
            ref readonly B3TreeNode node = ref tree.nodes[nodeIndex];
            B3_ASSERT(b3IsEmptyNode(node) == false);
            B3_ASSERT(b3IsValidAABB(node.aabb));

            if (b3IsLeaf(node))
            {
                int proxyId = b3GetProxyId(node);
                B3_ASSERT(0 <= proxyId && proxyId < tree.proxyCapacity);
                B3_ASSERT(tree.proxies[proxyId].node == nodeIndex);
                B3_ASSERT((int)(uint)tree.proxies[proxyId].userData == node.shapeIndex);
                leafCount += 1;
                return 0;
            }

            int pair = b3GetLeftChild(node);
            B3_ASSERT((pair & 1) == 0 && 2 <= pair && pair < tree.nodeEnd);
            B3_ASSERT(tree.parents[pair] == nodeIndex);
            B3_ASSERT(tree.parents[pair + 1] == nodeIndex);
            B3_ASSERT(tree.dfsOrdered == false || nodeIndex < pair);

            ref readonly B3TreeNode c1 = ref tree.nodes[pair];
            ref readonly B3TreeNode c2 = ref tree.nodes.AsSpan(pair)[1];
            B3_ASSERT(b3AABB_Contains(node.aabb, c1.aabb));
            B3_ASSERT(b3AABB_Contains(node.aabb, c2.aabb));
            B3_ASSERT(b3IsNodeMoved(node) == (b3IsNodeMoved(c1) || b3IsNodeMoved(c2)));

            // A bad tree can stack overflow, but that is validation on its own.
            int height1 = b3ValidateSubtree(tree, pair, ref leafCount);
            int height2 = b3ValidateSubtree(tree, pair + 1, ref leafCount);
            int height = 1 + b3MaxInt(height1, height2);
            B3_ASSERT(node.height == height);
            return height;
        }

        /// <summary>
        /// Validate this tree. For testing.
        /// </summary>
        public static void b3DynamicTree_Validate(B3DynamicTree tree)
        {
            B3_ASSERT(2 <= tree.nodeEnd && tree.nodeEnd <= tree.nodeCapacity);
            B3_ASSERT((tree.nodeEnd & 1) == 0);
            B3_ASSERT(tree.parents[B3_ROOT_NODE] == B3_NULL_INDEX);
            B3_ASSERT(b3IsEmptyNode(tree.nodes.AsSpan(B3_ROOT_NODE)[1]));

            int freePairCount = 0;
            int pair = tree.pairFreeList;
            while (pair != B3_NULL_INDEX)
            {
                B3_ASSERT((pair & 1) == 0 && 2 <= pair && pair < tree.nodeEnd);
                B3_ASSERT(b3IsEmptyNode(tree.nodes[pair]));
                B3_ASSERT(b3IsEmptyNode(tree.nodes.AsSpan(pair)[1]));
                pair = tree.parents[pair];
                ++freePairCount;
                B3_ASSERT(2 * freePairCount < tree.nodeEnd);
            }

            // Validate proxy free list.
            int freeProxyCount = 0;
            int freeIndex = tree.proxyFreeList;
            while (freeIndex != B3_NULL_INDEX)
            {
                B3_ASSERT(0 <= freeIndex && freeIndex < tree.proxyCapacity);
                B3_ASSERT(tree.proxies[freeIndex].node == B3_NULL_INDEX);
                freeIndex = tree.proxies[freeIndex].next;
                ++freeProxyCount;
            }
            B3_ASSERT(tree.proxyCount + freeProxyCount == tree.proxyCapacity);

            B3_ASSERT(tree.nodeEnd == 2 * b3MaxInt(tree.proxyCount, 1) + 2 * freePairCount);

            if (tree.proxyCount == 0)
            {
                B3_ASSERT(b3IsEmptyNode(tree.nodes[B3_ROOT_NODE]));
                return;
            }

            int leafCount = 0;
            b3ValidateSubtree(tree, B3_ROOT_NODE, ref leafCount);
            B3_ASSERT(leafCount == tree.proxyCount);
        }

        /// <summary>
        /// Validate this tree has no moved nodes. For testing.
        /// </summary>
        public static void b3DynamicTree_ValidateNoMoved(B3DynamicTree tree)
        {
            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            int nodeEnd = tree.nodeEnd;
            for (int i = 0; i < nodeEnd; ++i)
            {
                B3_ASSERT(b3IsNodeMoved(nodes[i]) == false);
            }
        }

        /// <summary>
        /// Get the number of bytes used by this tree
        /// </summary>
        public static int b3DynamicTree_GetByteCount(B3DynamicTree tree)
        {
            ulong size = (ulong)Unsafe.SizeOf<B3DynamicTree>();
            size += (ulong)tree.nodeCapacity * (ulong)Unsafe.SizeOf<B3TreeNode>();
            size += (ulong)tree.nodeCapacity * (ulong)sizeof(int);
            size += (ulong)tree.proxyCapacity * (ulong)Unsafe.SizeOf<B3TreeProxy>();
            size += tree.swapNodes == null ? 0 : (ulong)tree.nodeCapacity * (ulong)Unsafe.SizeOf<B3TreeNode>();

            // leafIndices
            size += (ulong)tree.rebuildCapacity * (ulong)sizeof(int);
            // leafNodes
            size += (ulong)tree.rebuildCapacity * (ulong)Unsafe.SizeOf<B3TreeNode>();
            // leafBoxes
            size += (ulong)tree.rebuildCapacity * (ulong)Unsafe.SizeOf<B3AABB>();
            // leafCenters
            size += (ulong)tree.rebuildCapacity * (ulong)Unsafe.SizeOf<Vector3>();
            // binIndices
            size += (ulong)tree.rebuildCapacity * (ulong)sizeof(int);

            return (int)size;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3TestCategory(ulong categoryBits, ulong maskBits, bool requireAllBits)
        {
            return requireAllBits ? (categoryBits & maskBits) == maskBits : (categoryBits & maskBits) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3LoadNodeFlags(in B3TreeNode node, bool relaxedFlags)
        {
            return relaxedFlags ? b3AtomicLoadU32Raw(node.flagIndex) : node.flagIndex;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3QueryTreeView(in B3TreeView view, B3AABB aabb, ulong maskBits, bool requireAllBits,
            b3TreeQueryCallbackFcn callback, object context, bool hasProxies, bool relaxedFlags)
        {
            B3TreeStats result = default;

            ReadOnlySpan<B3TreeNode> nodes = view.nodes;

            uint rootFlags = b3LoadNodeFlags(nodes[B3_ROOT_NODE], relaxedFlags);
            if (rootFlags == B3_EMPTY_NODE)
            {
                return result;
            }

            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            stack[stackCount++] = (rootFlags & B3_LEAF_NODE) != 0 ? B3_ROOT_NODE : (int)(rootFlags & B3_NODE_INDEX_MASK);

            B3AABBV boxv = b3LoadAABBV(aabb);

            while (stackCount > 0)
            {
                int pair = stack[--stackCount];
                result.nodeVisits += 1;

                for (int i = 0; i < 2; ++i)
                {
                    ref readonly B3TreeNode node = ref nodes[pair + i];
                    if (b3OverlapNode(boxv, node) == false)
                    {
                        continue;
                    }

                    uint flags = b3LoadNodeFlags(node, relaxedFlags);
                    if ((flags & B3_LEAF_NODE) != 0)
                    {
                        int proxyId = (int)(flags & B3_NODE_INDEX_MASK);
                        ulong userData = (uint)node.shapeIndex;
                        if (hasProxies)
                        {
                            ref readonly B3TreeProxy proxy = ref view.proxies[proxyId];
                            if (b3TestCategory(proxy.categoryBits, maskBits, requireAllBits) == false)
                            {
                                continue;
                            }
                            userData = proxy.userData;
                        }

                        bool proceed = callback(proxyId, userData, context);
                        result.leafVisits += 1;

                        if (proceed == false)
                        {
                            return result;
                        }
                    }
                    else
                    {
                        if (stackCount < B3_TREE_STACK_SIZE - 1)
                        {
                            stack[stackCount++] = (int)(flags & B3_NODE_INDEX_MASK);
                        }
                        else
                        {
                            B3_ASSERT(stackCount < B3_TREE_STACK_SIZE - 1);
                        }
                    }
                }
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3DistanceToNodeSqr(Vector3 point, in B3TreeNode node)
        {
            Vector3 r = b3Sub(point, b3Clamp(point, node.aabb.lowerBound, node.aabb.upperBound));
            return b3Dot(r, r);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3QueryClosestTreeView(in B3TreeView view, Vector3 point, ulong maskBits, bool requireAllBits,
            b3TreeQueryClosestCallbackFcn callback, object context, ref float minDistanceSqr, bool hasProxies)
        {
            B3TreeStats result = default;

            if (b3IsEmptyNode(view.nodes[B3_ROOT_NODE]))
            {
                return result;
            }

            ReadOnlySpan<B3TreeNode> nodes = view.nodes;

            float minSqr = minDistanceSqr;
            B3FixedArray512<B3QueryClosestItem> stack = default;
            int stackCount = 0;

            int rootPair = b3GetRootPair(nodes);
            B3QueryClosestItem seed1 = new B3QueryClosestItem { nodeIndex = rootPair, distanceToNodeSqr = b3DistanceToNodeSqr(point, nodes[rootPair]) };

            if (rootPair == B3_ROOT_NODE)
            {
                stack[stackCount++] = seed1;
            }
            else
            {
                B3QueryClosestItem seed2 = new B3QueryClosestItem
                {
                    nodeIndex = rootPair + 1,
                    distanceToNodeSqr = b3DistanceToNodeSqr(point, nodes[rootPair + 1]),
                };

                // Ensure we iterate the closest child first as we pop off the stack
                if (seed2.distanceToNodeSqr < seed1.distanceToNodeSqr)
                {
                    stack[stackCount++] = seed1;
                    stack[stackCount++] = seed2;
                }
                else
                {
                    stack[stackCount++] = seed2;
                    stack[stackCount++] = seed1;
                }
            }

            while (stackCount > 0)
            {
                B3QueryClosestItem item = stack[--stackCount];
                ref readonly B3TreeNode node = ref nodes[item.nodeIndex];
                result.nodeVisits += 1;

                if (item.distanceToNodeSqr >= minSqr)
                {
                    continue;
                }

                if (b3IsLeaf(node))
                {
                    int proxyId = b3GetProxyId(node);
                    ulong userData = (uint)node.shapeIndex;
                    if (hasProxies)
                    {
                        ref readonly B3TreeProxy proxy = ref view.proxies[proxyId];
                        if (b3TestCategory(proxy.categoryBits, maskBits, requireAllBits) == false)
                        {
                            continue;
                        }
                        userData = proxy.userData;
                    }

                    // callback to user code with minimum distance squared so far and proxy id
                    float dd = callback(minSqr, proxyId, userData, context);

                    if (dd < minSqr)
                    {
                        minSqr = dd;
                    }

                    result.leafVisits += 1;
                    continue;
                }

                if (stackCount + 2 > B3_TREE_STACK_SIZE)
                {
                    B3_ASSERT(stackCount + 2 <= B3_TREE_STACK_SIZE);
                    continue;
                }

                int pair = b3GetLeftChild(node);

                // Store the distance to node in the stack instead of recomputing after pop
                B3QueryClosestItem item1 = new B3QueryClosestItem { nodeIndex = pair, distanceToNodeSqr = b3DistanceToNodeSqr(point, nodes[pair]) };

                B3QueryClosestItem item2 = new B3QueryClosestItem { nodeIndex = pair + 1, distanceToNodeSqr = b3DistanceToNodeSqr(point, nodes[pair + 1]) };

                // Ensure we iterate the closest child first as we pop off the stack
                if (item2.distanceToNodeSqr < item1.distanceToNodeSqr)
                {
                    stack[stackCount++] = item1;
                    stack[stackCount++] = item2;
                }
                else
                {
                    stack[stackCount++] = item2;
                    stack[stackCount++] = item1;
                }
            }

            minDistanceSqr = minSqr;

            return result;
        }

        /// <summary>
        /// A lot of optimization work went into this. The children of a popped pair are both tested
        /// before either is followed, then the survivors are ordered so the closer one narrows first.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3RayCastTreeView(in B3TreeView view, in B3RayCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeRayCastCallbackFcn callback, object context, bool hasProxies, bool relaxedFlags)
        {
            B3TreeStats result = default;

            ReadOnlySpan<B3TreeNode> nodes = view.nodes;

            uint rootFlags = b3LoadNodeFlags(nodes[B3_ROOT_NODE], relaxedFlags);
            if (rootFlags == B3_EMPTY_NODE)
            {
                return result;
            }

            Vector3 p1 = input.origin;
            Vector3 d = input.translation;

            Vector128<float> pv1 = b3LoadV(in p1.X);
            Vector128<float> dv = b3LoadV(in d.X);

            float maxFraction = input.maxFraction;

            Vector3 p2 = b3MulAdd(p1, maxFraction, d);

            // Build a bounding box for the segment.
            B3AABB segmentAABB = new B3AABB { lowerBound = b3Min(p1, p2), upperBound = b3Max(p1, p2) };
            B3AABBV boxv = b3LoadAABBV(segmentAABB);

            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            stack[stackCount++] = (rootFlags & B3_LEAF_NODE) != 0 ? B3_ROOT_NODE : (int)(rootFlags & B3_NODE_INDEX_MASK);

            B3RayCastInput subInput = input;

            while (stackCount > 0)
            {
                int pair = stack[--stackCount];
                result.nodeVisits += 1;

                B3FixedArray2<int> hit = default;
                B3FixedArray2<bool> isLeaf = default;
                B3FixedArray2<int> index = default;
                int hitCount = 0;
                for (int i = 0; i < 2; ++i)
                {
                    ref readonly B3TreeNode node = ref nodes[pair + i];

                    if (b3OverlapNode(boxv, node) == false)
                    {
                        continue;
                    }

                    B3AABB nodeAABB = node.aabb;
                    Vector128<float> lower = b3LoadV(in nodeAABB.lowerBound.X);
                    Vector128<float> upper = b3LoadV(in nodeAABB.upperBound.X);
                    if (b3TestBoundsRayOverlap(lower, upper, pv1, dv) == false)
                    {
                        continue;
                    }

                    uint flags = b3LoadNodeFlags(node, relaxedFlags);
                    isLeaf[hitCount] = (flags & B3_LEAF_NODE) != 0;
                    index[hitCount] = (int)(flags & B3_NODE_INDEX_MASK);
                    hit[hitCount] = pair + i;
                    hitCount += 1;
                }

                if (hitCount == 2 && isLeaf[0] == false && isLeaf[1] == false)
                {
                    Vector3 center1 = b3AABB_Center(nodes[hit[0]].aabb);
                    Vector3 center2 = b3AABB_Center(nodes[hit[1]].aabb);
                    float d1 = b3DistanceSquared(center1, p1);
                    float d2 = b3DistanceSquared(center2, p1);

                    // Want to push the closest one last. Both have the same isLeaf, so they don't swap.
                    if (d1 < d2)
                    {
                        (hit[0], hit[1]) = (hit[1], hit[0]);
                        (index[0], index[1]) = (index[1], index[0]);
                    }
                }

                for (int i = 0; i < hitCount; ++i)
                {
                    if (isLeaf[i])
                    {
                        int proxyId = index[i];
                        ulong userData = (uint)nodes[hit[i]].shapeIndex;
                        if (hasProxies)
                        {
                            ref readonly B3TreeProxy proxy = ref view.proxies[proxyId];
                            if (b3TestCategory(proxy.categoryBits, maskBits, requireAllBits) == false)
                            {
                                continue;
                            }
                            userData = proxy.userData;
                        }

                        subInput.maxFraction = maxFraction;

                        float value = callback(in subInput, proxyId, userData, context);
                        result.leafVisits += 1;

                        // The user may return -1 to indicate this shape should be skipped

                        if (value == 0.0f)
                        {
                            // The client has terminated the ray cast.
                            return result;
                        }

                        if (0.0f < value && value <= maxFraction)
                        {
                            // Update segment bounding box.
                            maxFraction = value;
                            p2 = b3MulAdd(p1, maxFraction, d);
                            segmentAABB.lowerBound = b3Min(p1, p2);
                            segmentAABB.upperBound = b3Max(p1, p2);
                            boxv = b3LoadAABBV(segmentAABB);
                        }
                    }
                    else
                    {
                        if (stackCount < B3_TREE_STACK_SIZE - 1)
                        {
                            stack[stackCount++] = index[i];
                        }
                        else
                        {
                            B3_ASSERT(stackCount < B3_TREE_STACK_SIZE - 1);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Follows structure of ray cast with small tweaks to handle a swept box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3BoxCastTreeView(in B3TreeView view, in B3BoxCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeBoxCastCallbackFcn callback, object context, bool hasProxies, bool relaxedFlags)
        {
            B3TreeStats result = default;

            ReadOnlySpan<B3TreeNode> nodes = view.nodes;

            uint rootFlags = b3LoadNodeFlags(nodes[B3_ROOT_NODE], relaxedFlags);
            if (rootFlags == B3_EMPTY_NODE)
            {
                return result;
            }

            // The caller folds the shape radius and the world origin into the box
            B3AABB originAABB = input.box;

            Vector3 p1 = b3AABB_Center(originAABB);
            Vector3 extension = b3AABB_Extents(originAABB);

            Vector3 d = input.translation;

            Vector128<float> pv1 = b3LoadV(in p1.X);
            Vector128<float> dv = b3LoadV(in d.X);
            Vector128<float> ev = b3LoadV(in extension.X);

            float maxFraction = input.maxFraction;

            // Build total box for the cast
            Vector3 t = b3MulSV(maxFraction, input.translation);
            B3AABB totalAABB = new B3AABB
            {
                lowerBound = b3Min(originAABB.lowerBound, b3Add(originAABB.lowerBound, t)),
                upperBound = b3Max(originAABB.upperBound, b3Add(originAABB.upperBound, t)),
            };
            B3AABBV boxv = b3LoadAABBV(totalAABB);

            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            stack[stackCount++] = (rootFlags & B3_LEAF_NODE) != 0 ? B3_ROOT_NODE : (int)(rootFlags & B3_NODE_INDEX_MASK);

            B3BoxCastInput subInput = input;

            while (stackCount > 0)
            {
                int pair = stack[--stackCount];
                result.nodeVisits += 1;

                B3FixedArray2<int> hit = default;
                B3FixedArray2<bool> isLeaf = default;
                B3FixedArray2<int> index = default;
                int hitCount = 0;
                for (int i = 0; i < 2; ++i)
                {
                    ref readonly B3TreeNode node = ref nodes[pair + i];

                    if (b3OverlapNode(boxv, node) == false)
                    {
                        continue;
                    }

                    // radius extension is added to the node in this case
                    B3AABB nodeAABB = node.aabb;
                    Vector128<float> lower = b3SubV(b3LoadV(in nodeAABB.lowerBound.X), ev);
                    Vector128<float> upper = b3AddV(b3LoadV(in nodeAABB.upperBound.X), ev);
                    if (b3TestBoundsRayOverlap(lower, upper, pv1, dv) == false)
                    {
                        continue;
                    }

                    uint flags = b3LoadNodeFlags(node, relaxedFlags);
                    isLeaf[hitCount] = (flags & B3_LEAF_NODE) != 0;
                    index[hitCount] = (int)(flags & B3_NODE_INDEX_MASK);
                    hit[hitCount] = pair + i;
                    hitCount += 1;
                }

                if (hitCount == 2 && isLeaf[0] == false && isLeaf[1] == false)
                {
                    Vector3 center1 = b3AABB_Center(nodes[hit[0]].aabb);
                    Vector3 center2 = b3AABB_Center(nodes[hit[1]].aabb);
                    float d1 = b3DistanceSquared(center1, p1);
                    float d2 = b3DistanceSquared(center2, p1);

                    // Want to push the closest one last. Both have the same isLeaf, so they don't swap.
                    if (d1 < d2)
                    {
                        (hit[0], hit[1]) = (hit[1], hit[0]);
                        (index[0], index[1]) = (index[1], index[0]);
                    }
                }

                for (int i = 0; i < hitCount; ++i)
                {
                    if (isLeaf[i])
                    {
                        int proxyId = index[i];
                        ulong userData = (uint)nodes[hit[i]].shapeIndex;
                        if (hasProxies)
                        {
                            ref readonly B3TreeProxy proxy = ref view.proxies[proxyId];
                            if (b3TestCategory(proxy.categoryBits, maskBits, requireAllBits) == false)
                            {
                                continue;
                            }
                            userData = proxy.userData;
                        }

                        subInput.maxFraction = maxFraction;

                        float value = callback(in subInput, proxyId, userData, context);
                        result.leafVisits += 1;

                        if (value == 0.0f)
                        {
                            // The client has terminated the cast.
                            return result;
                        }

                        if (0.0f < value && value < maxFraction)
                        {
                            maxFraction = value;
                            t = b3MulSV(maxFraction, input.translation);
                            totalAABB.lowerBound = b3Min(originAABB.lowerBound, b3Add(originAABB.lowerBound, t));
                            totalAABB.upperBound = b3Max(originAABB.upperBound, b3Add(originAABB.upperBound, t));
                            boxv = b3LoadAABBV(totalAABB);
                        }
                    }
                    else
                    {
                        if (stackCount < B3_TREE_STACK_SIZE - 1)
                        {
                            stack[stackCount++] = index[i];
                        }
                        else
                        {
                            B3_ASSERT(stackCount < B3_TREE_STACK_SIZE - 1);
                        }
                    }
                }
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3QueryDynamicTree(B3DynamicTree tree, B3AABB aabb, ulong maskBits, bool requireAllBits,
            b3TreeQueryCallbackFcn callback, object context, bool relaxedFlags)
        {
            if (tree.proxyCount == 0)
            {
                return new B3TreeStats();
            }

            B3TreeView view = b3MakeTreeView(tree);
            return b3QueryTreeView(view, aabb, maskBits, requireAllBits, callback, context, true, relaxedFlags);
        }

        /// <summary>
        /// Query an AABB for overlapping proxies. The callback function is called for each proxy that overlaps the supplied
        /// AABB.
        /// @return performance data
        /// </summary>
        public static B3TreeStats b3DynamicTree_Query(B3DynamicTree tree, B3AABB aabb, ulong maskBits, bool requireAllBits,
            b3TreeQueryCallbackFcn callback, object context)
        {
            return b3QueryDynamicTree(tree, aabb, maskBits, requireAllBits, callback, context, false);
        }

        public static B3TreeStats b3DynamicTree_QueryRelaxed(B3DynamicTree tree, B3AABB aabb, ulong maskBits, bool requireAllBits,
            b3TreeQueryCallbackFcn callback, object context)
        {
            return b3QueryDynamicTree(tree, aabb, maskBits, requireAllBits, callback, context, true);
        }

        /// <summary>
        /// Query an AABB for the closest object. The callback function is called for each proxy that might be closest to the
        /// supplied point.
        /// @param tree the dynamic tree to query
        /// @param point the query point
        /// @param maskBits proxies are skipped if the bit-wise AND with the proxy category bits is zero
        /// @param requireAllBits proxies are skipped if the bit-wise AND with the proxy category bits does not equal the
        /// maskBits
        /// @param callback a user provided instance of b3TreeQueryClosestCallbackFcn
        /// @param context a user context object that is provided to the callback
        /// @param minDistanceSqr the initial and final minimum squared distance. Provide a small initial to restrict the search
        /// and improve performance. If the value is large this query has performance that scales linearly with the number of
        /// proxies and would be slower than a brute force search.
        /// @return performance data
        /// </summary>
        public static B3TreeStats b3DynamicTree_QueryClosest(B3DynamicTree tree, Vector3 point, ulong maskBits, bool requireAllBits,
            b3TreeQueryClosestCallbackFcn callback, object context, ref float minDistanceSqr)
        {
            if (tree.proxyCount == 0)
            {
                return new B3TreeStats();
            }

            B3TreeView view = b3MakeTreeView(tree);
            return b3QueryClosestTreeView(view, point, maskBits, requireAllBits, callback, context, ref minDistanceSqr, true);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3RayCastDynamicTree(B3DynamicTree tree, in B3RayCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeRayCastCallbackFcn callback, object context, bool relaxedFlags)
        {
            if (tree.proxyCount == 0)
            {
                return new B3TreeStats();
            }

            B3TreeView view = b3MakeTreeView(tree);
            return b3RayCastTreeView(view, input, maskBits, requireAllBits, callback, context, true, relaxedFlags);
        }

        /// <summary>
        /// Ray cast against the proxies in the tree. This relies on the callback
        /// to perform an exact ray cast in the case where the proxy contains a shape.
        /// The callback also performs any collision filtering. This has performance
        /// roughly equal to k * log(n), where k is the number of collisions and n is the
        /// number of proxies in the tree.
        /// Bit-wise filtering using mask bits can greatly improve performance in some scenarios.
        /// However, this filtering may be approximate, so the user should still apply filtering to results.
        /// @param tree the dynamic tree to ray cast
        /// @param input the ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1)
        /// @param maskBits bit mask test: `bool accept = (maskBits &amp; proxy-&gt;categoryBits) != 0;`
        /// @param requireAllBits modifies bit mask test: `bool accept = (maskBits &amp; proxy-&gt;categoryBits) == maskBits;`
        /// @param callback a callback function that is called for each proxy that is hit by the ray
        /// @param context user context that is passed to the callback
        /// @return performance data
        /// </summary>
        public static B3TreeStats b3DynamicTree_RayCast(B3DynamicTree tree, in B3RayCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeRayCastCallbackFcn callback, object context)
        {
            return b3RayCastDynamicTree(tree, input, maskBits, requireAllBits, callback, context, false);
        }

        public static B3TreeStats b3DynamicTree_RayCastRelaxed(B3DynamicTree tree, in B3RayCastInput input, ulong maskBits,
            bool requireAllBits, b3TreeRayCastCallbackFcn callback, object context)
        {
            return b3RayCastDynamicTree(tree, input, maskBits, requireAllBits, callback, context, true);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeStats b3BoxCastDynamicTree(B3DynamicTree tree, in B3BoxCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeBoxCastCallbackFcn callback, object context, bool relaxedFlags)
        {
            if (tree.proxyCount == 0)
            {
                return new B3TreeStats();
            }

            B3TreeView view = b3MakeTreeView(tree);
            return b3BoxCastTreeView(view, input, maskBits, requireAllBits, callback, context, true, relaxedFlags);
        }

        /// <summary>
        /// Sweep an AABB through the tree. The box is in the tree's world float frame and the callback
        /// re-differences each shape at full precision against the query origin. Used by the large world
        /// spatial queries so the tree traversal stays float while the narrow phase stays precise.
        /// </summary>
        public static B3TreeStats b3DynamicTree_BoxCast(B3DynamicTree tree, in B3BoxCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeBoxCastCallbackFcn callback, object context)
        {
            return b3BoxCastDynamicTree(tree, input, maskBits, requireAllBits, callback, context, false);
        }

        public static B3TreeStats b3DynamicTree_BoxCastRelaxed(B3DynamicTree tree, in B3BoxCastInput input, ulong maskBits,
            bool requireAllBits, b3TreeBoxCastCallbackFcn callback, object context)
        {
            return b3BoxCastDynamicTree(tree, input, maskBits, requireAllBits, callback, context, true);
        }

        public static B3TreeStats b3TreeView_Query(in B3TreeView view, B3AABB aabb, ulong maskBits, bool requireAllBits,
            b3TreeQueryCallbackFcn callback, object context)
        {
            if (view.proxies == null)
            {
                return b3QueryTreeView(view, aabb, maskBits, requireAllBits, callback, context, false, false);
            }

            return b3QueryTreeView(view, aabb, maskBits, requireAllBits, callback, context, true, false);
        }

        public static B3TreeStats b3TreeView_QueryClosest(in B3TreeView view, Vector3 point, ulong maskBits, bool requireAllBits,
            b3TreeQueryClosestCallbackFcn callback, object context, ref float minDistanceSqr)
        {
            if (view.proxies == null)
            {
                return b3QueryClosestTreeView(view, point, maskBits, requireAllBits, callback, context, ref minDistanceSqr, false);
            }

            return b3QueryClosestTreeView(view, point, maskBits, requireAllBits, callback, context, ref minDistanceSqr, true);
        }

        public static B3TreeStats b3TreeView_RayCast(in B3TreeView view, in B3RayCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeRayCastCallbackFcn callback, object context)
        {
            if (view.proxies == null)
            {
                return b3RayCastTreeView(view, input, maskBits, requireAllBits, callback, context, false, false);
            }

            return b3RayCastTreeView(view, input, maskBits, requireAllBits, callback, context, true, false);
        }

        public static B3TreeStats b3TreeView_BoxCast(in B3TreeView view, in B3BoxCastInput input, ulong maskBits, bool requireAllBits,
            b3TreeBoxCastCallbackFcn callback, object context)
        {
            if (view.proxies == null)
            {
                return b3BoxCastTreeView(view, input, maskBits, requireAllBits, callback, context, false, false);
            }

            return b3BoxCastTreeView(view, input, maskBits, requireAllBits, callback, context, true, false);
        }

        /// <summary>
        /// Median split heuristic
        /// </summary>
        public static int b3PartitionMid(Span<int> indices, Span<Vector3> centers, int count)
        {
            // Handle trivial case
            if (count <= 2)
            {
                return count / 2;
            }

            Vector3 lowerBound = centers[0];
            Vector3 upperBound = centers[0];

            for (int i = 1; i < count; ++i)
            {
                lowerBound = b3Min(lowerBound, centers[i]);
                upperBound = b3Max(upperBound, centers[i]);
            }

            Vector3 d = b3Sub(upperBound, lowerBound);
            Vector3 c = b3MulSV(0.5f, b3Add(lowerBound, upperBound));

            // Partition longest axis using the Hoare partition scheme
            // https://en.wikipedia.org/wiki/Quicksort
            // https://nicholasvadivelu.com/2021/01/11/array-partition/
            int i1 = 0;
            int i2 = count;
            if (d.X >= d.Y && d.X >= d.Z)
            {
                float pivot = c.X;

                while (i1 < i2)
                {
                    while (i1 < i2 && centers[i1].X < pivot)
                    {
                        i1 += 1;
                    }

                    while (i1 < i2 && centers[i2 - 1].X >= pivot)
                    {
                        i2 -= 1;
                    }

                    if (i1 < i2)
                    {
                        // Swap indices
                        {
                            int temp = indices[i1];
                            indices[i1] = indices[i2 - 1];
                            indices[i2 - 1] = temp;
                        }

                        // Swap centers
                        {
                            Vector3 temp = centers[i1];
                            centers[i1] = centers[i2 - 1];
                            centers[i2 - 1] = temp;
                        }

                        i1 += 1;
                        i2 -= 1;
                    }
                }
            }
            else if (d.Y >= d.Z)
            {
                float pivot = c.Y;

                while (i1 < i2)
                {
                    while (i1 < i2 && centers[i1].Y < pivot)
                    {
                        i1 += 1;
                    }

                    while (i1 < i2 && centers[i2 - 1].Y >= pivot)
                    {
                        i2 -= 1;
                    }

                    if (i1 < i2)
                    {
                        // Swap indices
                        {
                            int temp = indices[i1];
                            indices[i1] = indices[i2 - 1];
                            indices[i2 - 1] = temp;
                        }

                        // Swap centers
                        {
                            Vector3 temp = centers[i1];
                            centers[i1] = centers[i2 - 1];
                            centers[i2 - 1] = temp;
                        }

                        i1 += 1;
                        i2 -= 1;
                    }
                }
            }
            else
            {
                float pivot = c.Z;

                while (i1 < i2)
                {
                    while (i1 < i2 && centers[i1].Z < pivot)
                    {
                        i1 += 1;
                    }

                    while (i1 < i2 && centers[i2 - 1].Z >= pivot)
                    {
                        i2 -= 1;
                    }

                    if (i1 < i2)
                    {
                        // Swap indices
                        {
                            int temp = indices[i1];
                            indices[i1] = indices[i2 - 1];
                            indices[i2 - 1] = temp;
                        }

                        // Swap centers
                        {
                            Vector3 temp = centers[i1];
                            centers[i1] = centers[i2 - 1];
                            centers[i2 - 1] = temp;
                        }

                        i1 += 1;
                        i2 -= 1;
                    }
                }
            }
            B3_ASSERT(i1 == i2);

            if (i1 > 0 && i1 < count)
            {
                return i1;
            }

            return count / 2;
        }

        /// <summary>
        /// Bump allocate a pair of sibling nodes. Returns index to the first one.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3BumpPair(B3DynamicTree tree, int parent)
        {
            int pair = tree.nodeEnd;
            B3_ASSERT(pair + 2 <= tree.nodeCapacity);
            tree.nodeEnd += 2;
            tree.parents[pair] = parent;
            tree.parents[pair + 1] = parent;
            return pair;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3SetLeftChild(ref B3TreeNode node, int pair)
        {
            node.flagIndex = (node.flagIndex & ~B3_NODE_INDEX_MASK) | (uint)pair;
        }

        /// <summary>
        /// Copy a retained subtree from the old array into the rebuilt DFS array using
        /// a bump allocator.
        /// </summary>
        public static void b3CopySubtree(B3DynamicTree tree, B3TreeNode node, int newIndex)
        {
            ReadOnlySpan<B3TreeNode> oldNodes = tree.nodes;
            Span<B3TreeNode> newNodes = tree.swapNodes;
            Span<B3TreeProxy> proxies = tree.proxies;

            if (b3IsLeaf(node))
            {
                newNodes[newIndex] = node;
                proxies[b3GetProxyId(node)].node = newIndex;
                return;
            }

            B3FixedArray512<B3CopyItem> stack = default;
            int stackCount = 0;

            int oldPair = b3GetLeftChild(node);
            int newPair = b3BumpPair(tree, newIndex);
            b3SetLeftChild(ref node, newPair);

            // Copy the subtree root. This can be a left or right sibling (even or odd).
            newNodes[newIndex] = node;

            for (; ; )
            {
                Span<B3TreeNode> pair = newNodes[newPair..];

                // Copy the siblings.
                pair[0] = oldNodes[oldPair];
                pair[1] = oldNodes[oldPair + 1];

                if (b3IsLeaf(pair[1]))
                {
                    // Hook up proxy on right sibling.
                    int proxyId = b3GetProxyId(pair[1]);
                    proxies[proxyId].node = newPair + 1;
                }
                else
                {
                    // Push the left child of the right sibling.
                    if (stackCount < B3_TREE_STACK_SIZE)
                    {
                        int leftChild = b3GetLeftChild(pair[1]);
                        stack[stackCount++] = new B3CopyItem { oldPair = leftChild, newIndex = newPair + 1 };
                    }
                    else
                    {
                        // todo fail gracefully if the stack runs out in release
                        B3_ASSERT(stackCount < B3_TREE_STACK_SIZE);
                    }
                }

                if (b3IsLeaf(pair[0]) == false)
                {
                    // Descend into left subtree.
                    int leftIndex = newPair;
                    oldPair = b3GetLeftChild(pair[0]);
                    newPair = b3BumpPair(tree, leftIndex);
                    b3SetLeftChild(ref newNodes[leftIndex], newPair);
                    continue;
                }

                // Hook up proxy on left sibling.
                proxies[b3GetProxyId(pair[0])].node = newPair;

                if (stackCount == 0)
                {
                    break;
                }

                // Descend a right subtree that was previously pushed.
                B3CopyItem item = stack[--stackCount];
                oldPair = item.oldPair;
                newPair = b3BumpPair(tree, item.newIndex);
                b3SetLeftChild(ref newNodes[item.newIndex], newPair);
            }
        }

        public static void b3PlaceLeaf(B3DynamicTree tree, B3TreeNode leaf, int newIndex)
        {
            if (b3IsLeaf(leaf))
            {
                tree.swapNodes[newIndex] = leaf;
                tree.proxies[b3GetProxyId(leaf)].node = newIndex;
            }
            else
            {
                b3CopySubtree(tree, leaf, newIndex);
            }
        }

        public static void b3BuildTree(B3DynamicTree tree, int leafCount)
        {
            Span<B3TreeNode> nodes = tree.swapNodes;
            ReadOnlySpan<B3TreeNode> leaves = tree.leafNodes;
            Span<int> leafIndices = tree.leafIndices;

            Span<Vector3> leafCenters = tree.leafCenters;

            // Bump allocation into the swap nodes.
            tree.nodeEnd = 2;
            nodes[B3_ROOT_NODE + 1] = b3MakeEmptyNode();
            tree.parents[B3_ROOT_NODE] = B3_NULL_INDEX;
            tree.parents[B3_ROOT_NODE + 1] = B3_NULL_INDEX;

            if (leafCount == 1)
            {
                b3PlaceLeaf(tree, leaves[leafIndices[0]], B3_ROOT_NODE);
                return;
            }

            B3FixedArray512<B3RebuildItem> stack = default;
            int top = 0;

            stack[0].nodeIndex = B3_ROOT_NODE;
            stack[0].pair = b3BumpPair(tree, B3_ROOT_NODE);
            stack[0].childCount = -1;
            stack[0].startIndex = 0;
            stack[0].endIndex = leafCount;
            stack[0].splitIndex = b3PartitionMid(leafIndices, leafCenters, leafCount);

            while (true)
            {
                ref B3RebuildItem item = ref stack[top];
                item.childCount += 1;

                if (item.childCount == 2)
                {
                    // Both children written, so the parent node can be finalized.
                    nodes[item.nodeIndex] = b3MakeInternalNode(nodes, item.pair);
                    if (top == 0)
                    {
                        break;
                    }

                    top -= 1;
                    continue;
                }

                int slot = item.childCount;
                int startIndex = slot == 0 ? item.startIndex : item.splitIndex;
                int endIndex = slot == 0 ? item.splitIndex : item.endIndex;
                int count = endIndex - startIndex;
                B3_ASSERT(count > 0);

                int nodeIndex = item.pair + slot;
                if (count == 1)
                {
                    b3PlaceLeaf(tree, leaves[leafIndices[startIndex]], nodeIndex);
                    continue;
                }

                // todo fail gracefully if the stack runs out in release
                B3_ASSERT(top < B3_TREE_STACK_SIZE - 1);

                top += 1;
                ref B3RebuildItem newItem = ref stack[top];
                newItem.nodeIndex = nodeIndex;
                newItem.pair = b3BumpPair(tree, nodeIndex);
                newItem.childCount = -1;
                newItem.startIndex = startIndex;
                newItem.endIndex = endIndex;
                newItem.splitIndex = startIndex;
                newItem.splitIndex += b3PartitionMid(leafIndices[startIndex..], leafCenters[startIndex..], count);
            }
        }

        /// <summary>
        /// Rebuild the tree while retaining subtrees that haven't changed. Returns the number of boxes sorted.
        /// </summary>
        public static int b3DynamicTree_Rebuild(B3DynamicTree tree, bool fullBuild)
        {
            int proxyCount = tree.proxyCount;
            if (proxyCount == 0)
            {
                return 0;
            }

            // An unordered tree is rebuilt even when nothing moved, the sweep refit needs the order
            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            ref readonly B3TreeNode root = ref nodes[B3_ROOT_NODE];
            if (fullBuild == false && b3IsNodeMoved(root) == false && tree.dfsOrdered)
            {
                return 0;
            }

            if (tree.swapNodes == null)
            {
                tree.swapNodes = b3Alloc<B3TreeNode>(tree.nodeCapacity);
            }

            if (proxyCount > tree.rebuildCapacity)
            {
                int oldCapacity = tree.rebuildCapacity;
                int newCapacity = proxyCount + proxyCount / 2;

                b3Free(tree.leafIndices);
                tree.leafIndices = b3Alloc<int>(newCapacity);

                b3Free(tree.leafNodes);
                tree.leafNodes = b3Alloc<B3TreeNode>(newCapacity);

                b3Free(tree.leafCenters);
                tree.leafCenters = b3Alloc<Vector3>(newCapacity);
                tree.rebuildCapacity = newCapacity;
            }

            Span<int> leafIndices = tree.leafIndices;
            Span<B3TreeNode> leaves = tree.leafNodes;
            Span<Vector3> leafCenters = tree.leafCenters;

            // Gather build leaves. A marked internal node is descended and abandoned in the old array.
            // Everything else is a build leaf, kept subtrees included. A leaf root, or an unmarked root
            // on an unordered array, is the one build leaf.
            int leafCount = 0;
            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            if (b3IsLeaf(root) == false && (fullBuild || b3IsNodeMoved(root)))
            {
                stack[stackCount++] = b3GetLeftChild(root);
            }
            else
            {
                B3TreeNode node = root;
                if (fullBuild == false)
                {
                    node.flagIndex &= ~B3_MOVED_NODE;
                }
                leafIndices[0] = 0;
                leaves[0] = node;
                leafCenters[0] = b3AABB_Center(node.aabb);
                leafCount = 1;
            }

            while (stackCount > 0)
            {
                int pair = stack[--stackCount];
                for (int i = 0; i < 2; ++i)
                {
                    B3TreeNode node = nodes[pair + i];
                    if (b3IsLeaf(node) == false && (fullBuild || b3IsNodeMoved(node)))
                    {
                        // todo fail gracefully if the stack runs out in release
                        B3_ASSERT(stackCount < B3_TREE_STACK_SIZE);
                        stack[stackCount++] = b3GetLeftChild(node);
                        continue;
                    }

                    if (fullBuild == false)
                    {
                        node.flagIndex &= ~B3_MOVED_NODE;
                    }
                    leafIndices[leafCount] = leafCount;
                    leaves[leafCount] = node;
                    leafCenters[leafCount] = b3AABB_Center(node.aabb);
                    leafCount += 1;
                }
            }

            B3_ASSERT(0 < leafCount && leafCount <= proxyCount);

            b3BuildTree(tree, leafCount);

            // The spare is now the tree and the old array is the spare. The build is dense, so the
            // stale tail of the old array sits above the end and is never read.
            (tree.nodes, tree.swapNodes) = (tree.swapNodes, tree.nodes);
            tree.pairFreeList = B3_NULL_INDEX;
            tree.dfsOrdered = true;

            b3DynamicTree_Validate(tree);
            if (fullBuild == false)
            {
                b3DynamicTree_ValidateNoMoved(tree);
            }

            return leafCount;
        }

        /// <summary>
        /// Set the moved flag on the ancestors of the proxy. Serial use case.
        /// </summary>
        public static void b3DynamicTree_MarkProxyMovedSerial(B3DynamicTree tree, int proxyId)
        {
            B3_VALIDATE(0 <= proxyId && proxyId < tree.proxyCapacity);

            Span<B3TreeNode> nodes = tree.nodes;
            ReadOnlySpan<int> parents = tree.parents;

            int index = tree.proxies[proxyId].node;
            B3_VALIDATE(0 <= index && index < tree.nodeEnd);
            B3_VALIDATE(b3IsLeaf(nodes[index]));

            while (index != B3_NULL_INDEX)
            {
                nodes[index].flagIndex |= B3_MOVED_NODE;
                index = parents[index];
            }
        }

        /// <summary>
        /// Update a proxy AABB and flag the ancestors as moved. Thread-safe using atomics.
        /// </summary>
        public static void b3DynamicTree_MarkProxyMoved(B3DynamicTree tree, int proxyId, B3AABB aabb)
        {
            B3_VALIDATE(0 <= proxyId && proxyId < tree.proxyCapacity);

            Span<B3TreeNode> nodes = tree.nodes;
            ReadOnlySpan<int> parents = tree.parents;

            int index = tree.proxies[proxyId].node;
            B3_VALIDATE(0 <= index && index < tree.nodeEnd);

            ref B3TreeNode node = ref nodes[index];
            B3_VALIDATE(b3IsLeaf(node));
            B3_VALIDATE(b3AABB_Contains(node.aabb, aabb) == false);

            // This is not raced since it is the leaf.
            node.aabb = aabb;
            node.flagIndex |= B3_MOVED_NODE;

            index = parents[index];
            while (index != B3_NULL_INDEX)
            {
                node = ref nodes[index];

                // Read first to avoid the FetchOr if possible.
                if ((b3AtomicLoadU32Raw(node.flagIndex) & B3_MOVED_NODE) != 0)
                {
                    break;
                }

                uint previousFlags = b3AtomicFetchOrU32(ref node.flagIndex, B3_MOVED_NODE);
                if ((previousFlags & B3_MOVED_NODE) != 0)
                {
                    // Ancestor already visited.
                    break;
                }

                index = parents[index];
            }
        }

        /// <summary>
        /// Clear the moved flags from the entire tree.
        /// </summary>
        public static void b3DynamicTree_ClearMoved(B3DynamicTree tree)
        {
            Span<B3TreeNode> nodes = tree.nodes;

            ref B3TreeNode root = ref nodes[B3_ROOT_NODE];
            if (b3IsNodeMoved(root) == false)
            {
                return;
            }

            b3AtomicStoreU32Raw(ref root.flagIndex, root.flagIndex & ~B3_MOVED_NODE);
            if (b3IsLeaf(root))
            {
                return;
            }

            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            stack[stackCount++] = b3GetLeftChild(root);

            while (stackCount > 0)
            {
                int pair = stack[--stackCount];
                for (int i = 0; i < 2; ++i)
                {
                    ref B3TreeNode node = ref nodes[pair + i];
                    if ((node.flagIndex & B3_MOVED_NODE) != 0)
                    {
                        b3AtomicStoreU32Raw(ref node.flagIndex, node.flagIndex & ~B3_MOVED_NODE);
                        if (b3IsLeaf(node) == false)
                        {
                            if (stackCount < B3_TREE_STACK_SIZE)
                            {
                                stack[stackCount++] = b3GetLeftChild(node);
                            }
                            else
                            {
                                // Bad stuff will happen if the moved flags don't get cleared.
                                B3_ASSERT(stackCount < B3_TREE_STACK_SIZE);
                            }
                        }
                    }
                }
            }
        }

        public static int b3DynamicTree_GatherMovedProxies(B3DynamicTree tree, Span<int> proxyIds)
        {
            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            ref readonly B3TreeNode root = ref nodes[B3_ROOT_NODE];
            if (b3IsNodeMoved(root) == false)
            {
                return 0;
            }

            if (b3IsLeaf(root))
            {
                proxyIds[0] = b3GetProxyId(root);
                return 1;
            }

            int count = 0;
            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            stack[stackCount++] = b3GetLeftChild(root);

            while (stackCount > 0)
            {
                int pair = stack[--stackCount];
                for (int i = 0; i < 2; ++i)
                {
                    ref readonly B3TreeNode node = ref nodes[pair + i];
                    if (b3IsNodeMoved(node) == false)
                    {
                        continue;
                    }

                    if (b3IsLeaf(node))
                    {
                        proxyIds[count++] = b3GetProxyId(node);
                    }
                    else
                    {
                        if (stackCount < B3_TREE_STACK_SIZE)
                        {
                            stack[stackCount++] = b3GetLeftChild(node);
                        }
                        else
                        {
                            B3_ASSERT(stackCount < B3_TREE_STACK_SIZE);
                        }
                    }
                }
            }

            return count;
        }

        /// <summary>
        /// Slow refit for unit tests.
        /// </summary>
        public static void b3RefitSubtree(Span<B3TreeNode> nodes, int rootIndex)
        {
            ref B3TreeNode root = ref nodes[rootIndex];
            if (b3IsLeaf(root) || b3IsNodeMoved(root) == false)
            {
                return;
            }

            // Negative entries indicate deferred unions. A parent is pushed before its children so the
            // LIFO order guarantees both children are finished when the union runs.
            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            // ~0 == -1
            stack[stackCount++] = ~rootIndex;
            stack[stackCount++] = b3GetLeftChild(root);
            stack[stackCount++] = b3GetLeftChild(root) + 1;

            while (stackCount > 0)
            {
                int item = stack[--stackCount];
                if (item < 0)
                {
                    ref B3TreeNode node2 = ref nodes[~item];
                    int pair = b3GetLeftChild(node2);
                    node2.aabb = b3UnionV(nodes[pair].aabb, nodes[pair + 1].aabb);
                    continue;
                }

                ref B3TreeNode node = ref nodes[item];
                if (b3IsLeaf(node) || b3IsNodeMoved(node) == false)
                {
                    continue;
                }

                if (stackCount + 3 <= B3_TREE_STACK_SIZE)
                {
                    int pair = b3GetLeftChild(node);
                    stack[stackCount++] = ~item;
                    stack[stackCount++] = pair;
                    stack[stackCount++] = pair + 1;
                }
                else
                {
                    B3_ASSERT(stackCount + 3 <= B3_TREE_STACK_SIZE);
                }
            }
        }

        public static void b3DynamicTree_Refit(B3DynamicTree tree)
        {
            if (b3HasTreeMoved(tree) == false)
            {
                return;
            }

            Span<B3TreeNode> nodes = tree.nodes;

            if (tree.dfsOrdered == false)
            {
                // This only happens in unit tests.
                b3RefitSubtree(nodes, B3_ROOT_NODE);
                return;
            }

            for (int pair = tree.nodeEnd - 2; pair >= 0; pair -= 2)
            {
                Span<B3TreeNode> node = nodes[pair..];
                uint flags1 = node[0].flagIndex;
                uint flags2 = node[1].flagIndex;

                // Did either move?
                if (((flags1 | flags2) & B3_MOVED_NODE) == 0)
                {
                    continue;
                }

                // Is the node internal and moved?
                bool refit1 = (flags1 & (B3_LEAF_NODE | B3_MOVED_NODE)) == B3_MOVED_NODE;
                bool refit2 = (flags2 & (B3_LEAF_NODE | B3_MOVED_NODE)) == B3_MOVED_NODE;

                // If the node needs a refit then get the child index. Otherwise use a valid dummy index.
                // The store function won't actually modify the node at the dummy index. This
                // avoids an unpredictable branch. SIMD FTW.
                int children1 = refit1 ? (int)(flags1 & B3_NODE_INDEX_MASK) : pair;
                int children2 = refit2 ? (int)(flags2 & B3_NODE_INDEX_MASK) : pair;

                // Conditionally store the union.
                b3StoreAABBV(ref node[0].aabb, b3UnionPairV(nodes[children1]), refit1);
                b3StoreAABBV(ref node[1].aabb, b3UnionPairV(nodes[children2]), refit2);
            }
        }
    }
}
