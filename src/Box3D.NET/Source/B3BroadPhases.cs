// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3ParallelFors;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Sorting;
using static Box3D.NET.B3Tables;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3BroadPhases
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3BroadPhase_MarkProxyMovedSerial(B3BroadPhase bp, int proxyKey)
        {
            B3BodyType proxyType = ((B3BodyType)(proxyKey & 3));
            int proxyId = (proxyKey >> 2);
            b3DynamicTree_MarkProxyMovedSerial(bp.trees[(uint)proxyType], proxyId);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3BroadPhase_MarkProxyMoved(B3BroadPhase bp, int proxyKey, B3AABB aabb)
        {
            B3BodyType proxyType = ((B3BodyType)(proxyKey & 3));
            int proxyId = (proxyKey >> 2);
            b3DynamicTree_MarkProxyMoved(bp.trees[(uint)proxyType], proxyId, aabb);
        }

        public static void b3CreateBroadPhase(B3BroadPhase bp, in B3Capacity capacity)
        {
            bp.pairSet = b3CreateSet(b3MaxInt(32, 2 * capacity.contactCount));

            int staticCapacity = b3MaxInt(16, capacity.staticShapeCount);
            bp.trees[(int)B3BodyType.b3_staticBody] = b3DynamicTree_Create(staticCapacity);

            int kinematicCapacity = 16;
            bp.trees[(int)B3BodyType.b3_kinematicBody] = b3DynamicTree_Create(kinematicCapacity);

            int dynamicCapacity = b3MaxInt(16, capacity.dynamicShapeCount);
            bp.trees[(int)B3BodyType.b3_dynamicBody] = b3DynamicTree_Create(dynamicCapacity);

            bp.movedSiblings = null;
            bp.crossContext = null;
        }

        public static void b3DestroyBroadPhase(B3BroadPhase bp)
        {
            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                b3DynamicTree_Destroy(bp.trees[i]);
            }

            b3DestroySet(ref bp.pairSet);

            bp.CopyFrom(new B3BroadPhase());
        }

        public static int b3BroadPhase_CreateProxy(B3BroadPhase bp, B3BodyType proxyType, B3AABB aabb, ulong categoryBits, int shapeIndex,
            bool forcePairCreation)
        {
            B3_ASSERT(0 <= (uint)proxyType && proxyType < B3BodyType.b3_bodyTypeCount);

            bool mark = (proxyType != B3BodyType.b3_staticBody || forcePairCreation);

            int proxyId = b3CreateTreeProxyInternal(bp.trees[(uint)proxyType], aabb, categoryBits, (ulong)shapeIndex, mark);
            int proxyKey = (int)((uint)(proxyId << 2) | (uint)proxyType);
            return proxyKey;
        }

        public static void b3BroadPhase_DestroyProxy(B3BroadPhase bp, int proxyKey)
        {
            B3BodyType proxyType = ((B3BodyType)(proxyKey & 3));
            int proxyId = (proxyKey >> 2);

            B3_ASSERT(0 <= (uint)proxyType && proxyType < B3BodyType.b3_bodyTypeCount);
            b3DynamicTree_DestroyProxy(bp.trees[(uint)proxyType], proxyId);
        }

        public static void b3BroadPhase_MoveProxy(B3BroadPhase bp, int proxyKey, B3AABB aabb)
        {
            B3BodyType proxyType = ((B3BodyType)(proxyKey & 3));
            int proxyId = (proxyKey >> 2);

            bool mark = true;
            b3DynamicTree_MoveProxyInternal(bp.trees[(uint)proxyType], proxyId, aabb, mark);
        }

        /// <summary>
        /// Gather the sibling pairs with a moved node. This is done serially, it is cache friendly.
        /// </summary>
        public static int b3GatherMovedSiblings(B3DynamicTree tree, Span<int> pairIndices)
        {
            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            int nodeEnd = tree.nodeEnd;

            int count = 0;

            // Skip the root.
            for (int pair = 2; pair < nodeEnd; pair += 2)
            {
                // Push when either sibling moved.
                if (((nodes[pair].flagIndex | nodes[pair + 1].flagIndex) & B3_MOVED_NODE) != 0)
                {
                    pairIndices[count++] = pair;
                }
            }

            return count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3PrefetchHash(ref B3HashSet set, uint hash)
        {
            uint capacity = set.capacity;
            uint index = hash & (capacity - 1);
        }

        /// <summary>
        /// The shape pair gauntlet. Everything here is a property of the pair, not of a compound child,
        /// so a compound runs it once for the whole pair.
        /// </summary>
        public static bool b3ShouldCreatePair(B3World world, int shapeIdA, int shapeIdB)
        {
            B3Shape shapeA = b3Array_Get(ref world.shapes, shapeIdA);
            B3Shape shapeB = b3Array_Get(ref world.shapes, shapeIdB);

            int bodyIdA = shapeA.bodyId;
            int bodyIdB = shapeB.bodyId;

            // Are the shapes on the same body?
            if (bodyIdA == bodyIdB)
            {
                return false;
            }

            // Sensors are handled elsewhere
            if (shapeA.sensorIndex != B3_NULL_INDEX || shapeB.sensorIndex != B3_NULL_INDEX)
            {
                return false;
            }

            if (b3ShouldShapesCollide(shapeA.filter, shapeB.filter) == false)
            {
                return false;
            }

            // Does a joint override collision?
            B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);
            if (b3ShouldBodiesCollide(world, bodyA, bodyB) == false)
            {
                return false;
            }

            // Custom user filter
            if ((shapeA.flags & (int)B3ShapeFlags.b3_enableCustomFiltering) != 0 || (shapeB.flags & (int)B3ShapeFlags.b3_enableCustomFiltering) != 0)
            {
                b3CustomFilterFcn customFilterFcn = world.customFilterFcn;
                if (customFilterFcn != null)
                {
                    B3ShapeId idA = new B3ShapeId { index1 = shapeIdA + 1, world0 = world.worldId, generation = shapeA.generation };
                    B3ShapeId idB = new B3ShapeId { index1 = shapeIdB + 1, world0 = world.worldId, generation = shapeB.generation };
                    if (customFilterFcn(idA, idB, world.customFilterContext) == false)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool b3CompoundChildCallback(int proxyId, ulong userData, object context)
        {
            B3CompoundPairContext compoundContext = (B3CompoundPairContext)context;
            int childIndex = (int)userData;

            ulong key = b3ShapePairKey(compoundContext.compoundShapeId, compoundContext.otherShapeId, childIndex);
            if (b3ContainsKey(compoundContext.pairContext.world.broadPhase.pairSet, key) == false)
            {
                b3Array_Push(ref compoundContext.pairContext.taskContext.pairKeys, key);
            }

            return true;
        }

        /// <summary>
        /// One of the two shapes is a compound, so the pair becomes one pair per overlapping child. The
        /// child boxes live in the compound frame, so the other shape's box has to be demoted and pulled
        /// into that frame first.
        /// </summary>
        public static void b3EmitCompoundPairs(B3PairContext context, int compoundShapeId, int otherShapeId)
        {
            B3World world = context.world;

            B3Shape compoundShape = b3Array_Get(ref world.shapes, compoundShapeId);
            B3Shape otherShape = b3Array_Get(ref world.shapes, otherShapeId);

            int otherProxyKey = otherShape.proxyKey;
            B3_ASSERT(otherProxyKey != B3_NULL_INDEX);
            B3AABB otherAABB = b3DynamicTree_GetAABB(world.broadPhase.trees[(uint)((B3BodyType)(otherProxyKey & 3))], (otherProxyKey >> 2));

            // Query bounds are float world space, so the demoted transform is the matching float frame
            B3Transform compoundTransform = b3ToRelativeTransform(b3GetBodyTransform(world, compoundShape.bodyId), b3Pos_zero);
            B3AABB localAABB = b3AABB_Transform(b3InvertTransform(compoundTransform), otherAABB);

            B3CompoundPairContext compoundContext = new B3CompoundPairContext
            {
                pairContext = context,
                compoundShapeId = compoundShapeId,
                otherShapeId = otherShapeId,
            };

            int startCount = context.taskContext.pairKeys.count;

            B3TreeView view = b3GetCompoundTreeView(compoundShape.us.compound);
            b3TreeView_Query(view, localAABB, B3_DEFAULT_MASK_BITS, false, b3CompoundChildCallback, compoundContext);

            if (context.taskContext.pairKeys.count > startCount && b3ShouldCreatePair(world, compoundShapeId, otherShapeId) == false)
            {
                b3Array_Resize(ref context.taskContext.pairKeys, startCount);
            }
        }

        public static void b3FlushCandidatePairs(B3PairContext context)
        {
            B3World world = context.world;
            B3BroadPhase bp = world.broadPhase;

            int count1 = context.batchCount;
            context.batchCount = 0;

            B3FixedArray32<B3CandidatePair> plain = default;
            int plainCount = 0;

            if (context.checkCompounds)
            {
                // A compound expands into one pair per child, so its key is not known yet and it cannot
                // ride the batched cull below.
                B3Shape[] shapes2 = world.shapes.data;
                for (int i = 0; i < count1; ++i)
                {
                    B3CandidatePair candidate = context.batch[i];
                    bool compoundA = shapes2[candidate.shapeIdA].type == B3ShapeType.b3_compoundShape;
                    bool compoundB = shapes2[candidate.shapeIdB].type == B3ShapeType.b3_compoundShape;

                    if (compoundA)
                    {
                        // Compound versus compound is not supported
                        B3_ASSERT(compoundB == false);
                        b3EmitCompoundPairs(context, candidate.shapeIdA, candidate.shapeIdB);
                    }
                    else if (compoundB)
                    {
                        b3EmitCompoundPairs(context, candidate.shapeIdB, candidate.shapeIdA);
                    }
                    else
                    {
                        plain[plainCount] = candidate;
                        plainCount += 1;
                    }
                }
            }
            else
            {
                b3MemCpy<B3CandidatePair>(plain, context.batch, count1);
                plainCount = count1;
            }

            // Prefetch hash set entries. Less than 1% gain in Box2D but the 3D shape is fatter.
            B3FixedArray32<ulong> keys = default;
            B3FixedArray32<uint> hashes = default;
            for (int i = 0; i < plainCount; ++i)
            {
                keys[i] = b3ShapePairKey(plain[i].shapeIdA, plain[i].shapeIdB, 0);
                hashes[i] = b3KeyHash(keys[i]);
            }

            // Cull existing pairs.
            B3FixedArray32<B3CandidatePair> candidates = default;
            int count2 = 0;
            for (int i = 0; i < plainCount; ++i)
            {
                if (b3ContainsHashedKey(bp.pairSet, keys[i], hashes[i]) == false)
                {
                    candidates[count2] = plain[i];
                    keys[count2] = keys[i];
                    count2 += 1;
                }
            }

            // Prefetch shapes.
            B3Shape[] shapes = world.shapes.data;
            for (int i = 0; i < count2; ++i)
            {
            }

            // Filter candidates.
            for (int i = 0; i < count2; ++i)
            {
                if (b3ShouldCreatePair(world, candidates[i].shapeIdA, candidates[i].shapeIdB))
                {
                    // The pair passed the gauntlet. A new contact will be created.
                    b3Array_Push(ref context.taskContext.pairKeys, keys[i]);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3AddCandidatePair(int shapeIdA, int shapeIdB, B3PairContext context)
        {
            // Follow shape index order.
            ref B3CandidatePair candidate = ref context.batch[context.batchCount];
            candidate.shapeIdA = b3MinInt(shapeIdA, shapeIdB);
            candidate.shapeIdB = b3MaxInt(shapeIdA, shapeIdB);
            context.batchCount += 1;
            if (context.batchCount == B3_CANDIDATE_BATCH)
            {
                b3FlushCandidatePairs(context);
            }
        }

        /// <summary>
        /// Did either move and if so do they overlap?
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3TestPair(in B3TreeNode a, in B3TreeNode b)
        {
            if (((a.flagIndex | b.flagIndex) & B3_MOVED_NODE) == 0)
            {
                return false;
            }

            return b3OverlapV(a.aabb, b.aabb);
        }

        public static void b3CollideProxyAndSubtree(in B3TreeNode proxy, ReadOnlySpan<B3TreeNode> nodes, int pair, B3PairContext context)
        {
            uint proxyMark = proxy.flagIndex & B3_MOVED_NODE;
            B3AABBV boxv = b3LoadAABBV(proxy.aabb);
            int shapeId = proxy.shapeIndex;

            B3FixedArray512<int> stack = default;
            int stackCount = 0;
            stack[stackCount++] = pair;

            while (stackCount > 0)
            {
                pair = stack[--stackCount];
                for (int i = 0; i < 2; ++i)
                {
                    ref readonly B3TreeNode node = ref nodes[pair + i];
                    if (((node.flagIndex | proxyMark) & B3_MOVED_NODE) == 0)
                    {
                        continue;
                    }

                    if (b3OverlapNode(boxv, node) == false)
                    {
                        continue;
                    }

                    if (b3IsLeaf(node))
                    {
                        b3AddCandidatePair(shapeId, node.shapeIndex, context);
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
        }

        /// <summary>
        /// Helper for b3CollideCrossPairs to avoid code duplication.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3VisitPair(ReadOnlySpan<B3TreeNode> arrayA, ReadOnlySpan<B3TreeNode> arrayB, in B3TreeNode nodeA,
            in B3TreeNode nodeB, Span<B3IndexPair> stack, ref int stackCount, B3PairContext context)
        {
            if (b3TestPair(nodeA, nodeB) == false)
            {
                return;
            }

            bool leafA = b3IsLeaf(nodeA);
            bool leafB = b3IsLeaf(nodeB);
            if (leafA && leafB)
            {
                b3AddCandidatePair(nodeA.shapeIndex, nodeB.shapeIndex, context);
            }
            else if (leafA)
            {
                b3CollideProxyAndSubtree(nodeA, arrayB, b3GetLeftChild(nodeB), context);
            }
            else if (leafB)
            {
                b3CollideProxyAndSubtree(nodeB, arrayA, b3GetLeftChild(nodeA), context);
            }
            else
            {
                if (stackCount < B3_TREE_STACK_SIZE)
                {
                    stack[stackCount] = new B3IndexPair { a = b3GetLeftChild(nodeA), b = b3GetLeftChild(nodeB) };
                    stackCount += 1;
                }
                else
                {
                    B3_ASSERT(stackCount < B3_TREE_STACK_SIZE);
                }
            }
        }

        /// <summary>
        /// This collides two sub-trees against each other. They can live in the same dynamic tree.
        /// This can only generate pairs cross sub-tree, but not within a sub-tree. This fact means
        /// this does not generate duplicate pairs.
        /// For example consider the full binary tree A (B (D  E) C (F G))
        /// Colliding children of A (B and C) can give pairs (D,F) (D,G) (E,F) and (E,G).
        /// Then colliding children of B can give the pair (D,E) and for C (F,G).
        /// So no duplicates even when used for self-collision.
        /// Whenever a proxy is moved, the flag is propagated up the hierarchy to the root. So
        /// self collision gathers all those moved internal nodes and collides their subtrees together.
        /// See Real-time collision detection section 6.3.2. This is faster than querying every moved
        /// proxy against the whole tree. Scaling is linear instead of linear * log.
        /// Many other physics engines do this (Bepu, Rapier, etc). So nothing new here.
        /// </summary>
        public static void b3CollideCrossPairs(ReadOnlySpan<B3TreeNode> arrayA, ReadOnlySpan<B3TreeNode> arrayB, in B3TreeNode subtreeA,
            in B3TreeNode subtreeB, B3PairContext context)
        {
            B3FixedArray512<B3IndexPair> stack = default;
            int stackCount = 0;

            // Seed the stack.
            b3VisitPair(arrayA, arrayB, subtreeA, subtreeB, stack, ref stackCount, context);

            while (stackCount > 0)
            {
                B3IndexPair pair = stack[--stackCount];
                for (int i = 0; i < 2; ++i)
                {
                    for (int j = 0; j < 2; ++j)
                    {
                        b3VisitPair(arrayA, arrayB, arrayA[pair.a..][i], arrayB[pair.b..][j], stack, ref stackCount, context);
                    }
                }
            }
        }

        /// <summary>
        /// This takes moved internal nodes and collides their sub-trees against each other.
        /// </summary>
        public static void b3SelfPairsTask(int startIndex, int endIndex, int workerIndex, object context)
        {
            B3World world = (B3World)context;
            B3BroadPhase bp = world.broadPhase;
            B3DynamicTree tree = bp.trees[(int)B3BodyType.b3_dynamicBody];
            ReadOnlySpan<B3TreeNode> nodes = tree.nodes;
            ReadOnlySpan<int> siblingIndices = bp.movedSiblings;

            B3PairContext pairContext = new B3PairContext
            {
                world = world,
                taskContext = world.taskContexts.data[workerIndex],
            };

            for (int i = startIndex; i < endIndex; ++i)
            {
                int nodeIndex = siblingIndices[i];
                b3CollideCrossPairs(nodes, nodes, nodes[nodeIndex], nodes[nodeIndex + 1], pairContext);
            }

            b3FlushCandidatePairs(pairContext);
        }

        /// <summary>
        /// This does a serial cross-tree breadth first search until the queue is full. Then it returns
        /// the queue pairs as seeds for a parallel search.
        /// </summary>
        public static int b3GatherCrossSeeds(B3DynamicTree treeA, B3DynamicTree treeB, Span<B3NodePair> seeds)
        {
            ReadOnlySpan<B3TreeNode> nodesA = treeA.nodes;
            ReadOnlySpan<B3TreeNode> nodesB = treeB.nodes;

            // Breadth-first search from the two roots as one pair. An empty tree has a sentinel root that
            // survives nothing.
            B3FixedArray128<B3NodePair> queue = default;
            int mask = 2 * B3_CROSS_SEED_COUNT - 1;
            int head = 0;
            int tail = 0;

            ref readonly B3TreeNode rootA = ref nodesA[B3_ROOT_NODE];
            ref readonly B3TreeNode rootB = ref nodesB[B3_ROOT_NODE];
            if (b3TestPair(rootA, rootB))
            {
                queue[tail & mask] = new B3NodePair { a = rootA, b = rootB };
                tail += 1;
            }

            int seedCount = 0;
            while (head < tail && seedCount + (tail - head) + 3 < B3_CROSS_SEED_COUNT)
            {
                B3NodePair pair = queue[head & mask];
                head += 1;

                if (b3IsLeaf(pair.a) || b3IsLeaf(pair.b))
                {
                    seeds[seedCount++] = pair;
                    continue;
                }

                ReadOnlySpan<B3TreeNode> a = nodesA[b3GetLeftChild(pair.a)..];
                ReadOnlySpan<B3TreeNode> b = nodesB[b3GetLeftChild(pair.b)..];

                // Nodes have two children each, so four combinations.
                for (int i = 0; i < 2; ++i)
                {
                    for (int j = 0; j < 2; ++j)
                    {
                        if (b3TestPair(a[i], b[j]))
                        {
                            queue[tail & mask] = new B3NodePair { a = a[i], b = b[j] };
                            tail += 1;
                        }
                    }
                }
            }

            while (head < tail)
            {
                seeds[seedCount] = queue[head & mask];
                seedCount += 1;
                head += 1;
            }

            return seedCount;
        }

        public static void b3CrossPairsTask(int startIndex, int endIndex, int workerIndex, object context)
        {
            B3CrossContext crossContext = (B3CrossContext)context;
            B3World world = crossContext.world;
            B3BroadPhase bp = world.broadPhase;
            ReadOnlySpan<B3TreeNode> staticNodes = bp.trees[(int)B3BodyType.b3_staticBody].nodes;
            ReadOnlySpan<B3TreeNode> kinematicNodes = bp.trees[(int)B3BodyType.b3_kinematicBody].nodes;
            ReadOnlySpan<B3TreeNode> dynamicNodes = bp.trees[(int)B3BodyType.b3_dynamicBody].nodes;

            B3PairContext pairContext = new B3PairContext
            {
                world = world,
                taskContext = world.taskContexts.data[workerIndex],
            };

            // Static seeds come first, so the two passes are contiguous sub-ranges. The batch is drained
            // between them because only the static pass can meet a compound.
            int staticEnd = b3MinInt(endIndex, crossContext.staticSeedCount);

            pairContext.checkCompounds = crossContext.checkCompounds;
            for (int i = startIndex; i < staticEnd; ++i)
            {
                B3NodePair seed = crossContext.seeds[i];
                b3CollideCrossPairs(dynamicNodes, staticNodes, seed.a, seed.b, pairContext);
            }
            b3FlushCandidatePairs(pairContext);

            pairContext.checkCompounds = false;
            for (int i = b3MaxInt(startIndex, crossContext.staticSeedCount); i < endIndex; ++i)
            {
                B3NodePair seed = crossContext.seeds[i];
                b3CollideCrossPairs(dynamicNodes, kinematicNodes, seed.a, seed.b, pairContext);
            }
            b3FlushCandidatePairs(pairContext);
        }

        public static void b3UpdateTreesTask(object context)
        {
            B3World world = (B3World)context;
            b3DynamicTree_Rebuild(world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody], false);
            b3DynamicTree_Rebuild(world.broadPhase.trees[(int)B3BodyType.b3_kinematicBody], false);
        }

        public static bool b3BeginPairs(B3World world)
        {
            B3BroadPhase bp = world.broadPhase;

            bool needUpdate = b3HasTreeMoved(bp.trees[(int)B3BodyType.b3_staticBody]);
            needUpdate = needUpdate || b3NeedsRebuild(bp.trees[(int)B3BodyType.b3_kinematicBody]);
            needUpdate = needUpdate || b3NeedsRebuild(bp.trees[(int)B3BodyType.b3_dynamicBody]);

            if (needUpdate == false)
            {
                return false;
            }


            B3Stack alloc = world.stack;

            for (int i = 0; i < world.workerCount; ++i)
            {
                b3Array_Clear(ref world.taskContexts.data[i].pairKeys);
            }

            // Generate pairs by querying the dynamic body tree against itself and against
            // the kinematic and static trees.
            {
                // Get the sibling pairs of the dynamic body tree that have moved.
                B3DynamicTree dynamicTree = bp.trees[(int)B3BodyType.b3_dynamicBody];
                int pairCapacity = b3MaxInt(dynamicTree.nodeEnd / 2, 1);
                bp.movedSiblings = b3StackAlloc<int>(alloc, pairCapacity, "moved pairs");
                int dynamicMoveCount = b3GatherMovedSiblings(dynamicTree, bp.movedSiblings);

                B3CrossContext crossContext = new B3CrossContext();
                bp.crossContext = crossContext;

                // Get seeds for colliding against the static and kinematic trees.
                int staticSeedCount = b3GatherCrossSeeds(dynamicTree, bp.trees[(int)B3BodyType.b3_staticBody], crossContext.seeds);
                B3_ASSERT(staticSeedCount <= B3_CROSS_SEED_COUNT);
                int kinematicSeedCount = b3GatherCrossSeeds(dynamicTree, bp.trees[(int)B3BodyType.b3_kinematicBody], crossContext.seeds.AsSpan(staticSeedCount));
                B3_ASSERT(kinematicSeedCount <= B3_CROSS_SEED_COUNT);

                crossContext.world = world;
                crossContext.staticSeedCount = staticSeedCount;
                crossContext.crossMoveCount = staticSeedCount + kinematicSeedCount;
                crossContext.dynamicMoveCount = dynamicMoveCount;
                crossContext.checkCompounds = world.compoundShapeCount > 0;

                // Collide the dynamic body tree against the static and kinematic trees.
                b3StageParallelFor(world, B3TaskType.b3_taskPairs, b3CrossPairsTask, crossContext.crossMoveCount, 1, crossContext);
            }


            return true;
        }

        public static void b3StageSelfPairs(B3World world)
        {
            // Collide the dynamic body tree against itself.
            b3StageParallelFor(world, B3TaskType.b3_taskPairs, b3SelfPairsTask, world.broadPhase.crossContext.dynamicMoveCount, 64, world);
        }

        public static void b3EndPairs(B3World world)
        {
            B3BroadPhase bp = world.broadPhase;
            B3Stack alloc = world.stack;

            b3StackFree(alloc, bp.crossContext);
            bp.crossContext = null;

            b3DynamicTree_ClearMoved(bp.trees[(int)B3BodyType.b3_staticBody]);


            // Update stale trees.
            b3StageDeferredTask(world.stepContext, B3TaskType.b3_taskTreeRebuild, b3UpdateTreesTask, world);

            // Pairs arrive in deterministic order but scrambled relative to body and shape order.
            // Sorting them here improves solver performance and makes contact order independent of
            // tree structure.
            int pairCount = 0;
            for (int i = 0; i < world.workerCount; ++i)
            {
                pairCount += world.taskContexts.data[i].pairKeys.count;
            }

            Span<ulong> pairKeys = b3StackAlloc<ulong>(alloc, b3MaxInt(pairCount, 1), "pair keys");
            int keyCount = 0;
            for (int i = 0; i < world.workerCount; ++i)
            {
                ref readonly B3Array<ulong> workerKeys = ref world.taskContexts.data[i].pairKeys;
                if (workerKeys.count > 0)
                {
                    b3MemCpy<ulong>(pairKeys[keyCount..], workerKeys.data, workerKeys.count);
                    keyCount += workerKeys.count;
                }
            }

            B3_ASSERT(keyCount == pairCount);

            {
                b3QuickSort<ulong, B3KeyLess>(pairKeys, pairCount);
            }

            for (int i = 0; i < keyCount; ++i)
            {
                ulong key = pairKeys[i];

                // The traversal is cross subtree and the seeds are disjoint, so a duplicate key means a
                // real bug. Trap it in a validation build, and skip rather than double add to the pair
                // set, which a later destroy would then remove once.
                bool duplicate = i > 0 && key == pairKeys[i - 1];
                B3_VALIDATE(duplicate == false);
                if (duplicate)
                {
                    continue;
                }

                int shapeIdA = (int)((key >> (64 - B3_SHAPE_POWER)) & B3_SHAPE_MASK);
                int shapeIdB = (int)((key >> (64 - 2 * B3_SHAPE_POWER)) & B3_SHAPE_MASK);
                int childIndex = (int)(key & B3_CHILD_MASK);

                B3Shape shapeA = b3Array_Get(ref world.shapes, shapeIdA);
                B3Shape shapeB = b3Array_Get(ref world.shapes, shapeIdB);

                b3CreateContact(world, shapeA, shapeB, childIndex);
            }

            b3StackFree(alloc, pairKeys);

            b3StackFree(alloc, bp.movedSiblings);
            bp.movedSiblings = null;

            b3ValidateSolverSets(world);
        }

        public static bool b3BroadPhase_TestOverlap(B3BroadPhase bp, int proxyKeyA, int proxyKeyB)
        {
            int typeIndexA = (int)((B3BodyType)(proxyKeyA & 3));
            int proxyIdA = (proxyKeyA >> 2);
            int typeIndexB = (int)((B3BodyType)(proxyKeyB & 3));
            int proxyIdB = (proxyKeyB >> 2);

            B3AABB aabbA = b3DynamicTree_GetAABB(bp.trees[typeIndexA], proxyIdA);
            B3AABB aabbB = b3DynamicTree_GetAABB(bp.trees[typeIndexB], proxyIdB);
            return b3AABB_Overlaps(aabbA, aabbB);
        }

        public static int b3BroadPhase_GetShapeIndex(B3BroadPhase bp, int proxyKey)
        {
            int typeIndex = (int)((B3BodyType)(proxyKey & 3));
            int proxyId = (proxyKey >> 2);

            return (int)b3DynamicTree_GetUserData(bp.trees[typeIndex], proxyId);
        }

        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateBroadPhase(B3BroadPhase bp)
        {
            b3DynamicTree_Validate(bp.trees[(int)B3BodyType.b3_dynamicBody]);
            b3DynamicTree_Validate(bp.trees[(int)B3BodyType.b3_kinematicBody]);

            // todo validate every shape AABB is contained in tree AABB
        }

        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateNoMoved(B3BroadPhase bp)
        {
            for (int j = 0; j < (int)B3BodyType.b3_bodyTypeCount; ++j)
            {
                B3DynamicTree tree = bp.trees[j];
                b3DynamicTree_ValidateNoMoved(tree);
            }
        }
    }
}
