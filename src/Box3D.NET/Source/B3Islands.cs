// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3SolverSets;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3Islands
    {
        public static B3Island b3CreateIsland(B3World world, int setIndex)
        {
            B3_ASSERT(setIndex == (int)B3SetType.b3_awakeSet || setIndex >= (int)B3SetType.b3_firstSleepingSet);

            int islandId = b3AllocId(ref world.islandIdPool);

            if (islandId == world.islands.count)
            {
                B3Island emptyIsland = new B3Island();
                b3Array_Push(ref world.islands, emptyIsland);
            }
            else
            {
                B3_ASSERT(world.islands.data[islandId].setIndex == B3_NULL_INDEX);
            }

            B3SolverSet set = b3GetSolverSet(world, setIndex);

            B3Island island = b3Array_Get(ref world.islands, islandId);
            island.setIndex = setIndex;
            island.localIndex = set.islandSims.count;
            island.islandId = islandId;
            b3Array_Create(ref island.bodies);
            b3Array_Create(ref island.contacts);
            b3Array_Create(ref island.joints);
            island.constraintRemoveCount = 0;

            ref B3IslandSim islandSim = ref b3Array_Emplace(ref set.islandSims);
            islandSim.islandId = islandId;

            return island;
        }

        public static void b3DestroyIsland(B3World world, int islandId)
        {
            if (world.splitIslandId == islandId)
            {
                world.splitIslandId = B3_NULL_INDEX;
            }

            // assume island is empty
            B3Island island = b3Array_Get(ref world.islands, islandId);
            B3SolverSet set = b3GetSolverSet(world, island.setIndex);
            {
                int localIndex = island.localIndex;
                int lastIndex = set.islandSims.count - 1;
                B3_ASSERT(0 <= localIndex && localIndex <= lastIndex);
                int moveIslandId = set.islandSims.data[lastIndex].islandId;
                set.islandSims.data[localIndex] = set.islandSims.data[lastIndex];
                world.islands.data[moveIslandId].localIndex = localIndex;
                set.islandSims.count -= 1;
            }

            // Free island and id (preserve island generation)
            b3Array_Destroy(ref island.bodies);
            b3Array_Destroy(ref island.contacts);
            b3Array_Destroy(ref island.joints);
            island.constraintRemoveCount = 0;
            island.localIndex = B3_NULL_INDEX;
            island.islandId = B3_NULL_INDEX;
            island.setIndex = B3_NULL_INDEX;

            b3FreeId(ref world.islandIdPool, islandId);
        }

        public static int b3MergeIslands(B3World world, int islandIdA, int islandIdB)
        {
            if (islandIdA == islandIdB)
            {
                return islandIdA;
            }

            if (islandIdA == B3_NULL_INDEX)
            {
                B3_ASSERT(islandIdB != B3_NULL_INDEX);
                return islandIdB;
            }

            if (islandIdB == B3_NULL_INDEX)
            {
                B3_ASSERT(islandIdA != B3_NULL_INDEX);
                return islandIdA;
            }

            B3Island smallIsland = null;
            B3Island bigIsland = null;
            {
                B3Island islandA = b3Array_Get(ref world.islands, islandIdA);
                B3Island islandB = b3Array_Get(ref world.islands, islandIdB);

                // Keep the biggest island to reduce cache misses
                if (islandA.bodies.count >= islandB.bodies.count)
                {
                    bigIsland = islandA;
                    smallIsland = islandB;
                }
                else
                {
                    bigIsland = islandB;
                    smallIsland = islandA;
                }
            }

            int bigIslandId = bigIsland.islandId;
            b3Array_Reserve(ref bigIsland.bodies, (bigIsland.bodies.count + smallIsland.bodies.count));

            // Move bodies from smaller island to larger island
            for (int i = 0; i < smallIsland.bodies.count; ++i)
            {
                int bodyId = smallIsland.bodies.data[i];
                B3Body body = b3Array_Get(ref world.bodies, bodyId);
                B3_VALIDATE(body.islandId == smallIsland.islandId);
                body.islandId = bigIslandId;
                body.islandIndex = bigIsland.bodies.count;
                b3Array_Push(ref bigIsland.bodies, bodyId);
            }

            // Migrate contacts from smaller island to larger island
            if (smallIsland.contacts.count > 0)
            {
                b3Array_Reserve(ref bigIsland.contacts, (bigIsland.contacts.count + smallIsland.contacts.count));

                for (int i = 0; i < smallIsland.contacts.count; ++i)
                {
                    ref B3ContactLink link = ref smallIsland.contacts.data[i];
                    B3Contact contact = b3Array_Get(ref world.contacts, link.contactId);
                    contact.islandId = bigIslandId;
                    contact.islandIndex = bigIsland.contacts.count;
                    b3Array_Push(ref bigIsland.contacts, link);
                }
            }

            // Migrate joints from smaller island to larger island
            if (smallIsland.joints.count > 0)
            {
                b3Array_Reserve(ref bigIsland.joints, (bigIsland.joints.count + smallIsland.joints.count));

                for (int i = 0; i < smallIsland.joints.count; ++i)
                {
                    ref B3JointLink link = ref smallIsland.joints.data[i];
                    B3Joint joint = b3Array_Get(ref world.joints, link.jointId);
                    joint.islandId = bigIslandId;
                    joint.islandIndex = bigIsland.joints.count;
                    b3Array_Push(ref bigIsland.joints, link);
                }
            }

            // Track removed constraints
            bigIsland.constraintRemoveCount += smallIsland.constraintRemoveCount;

            b3DestroyIsland(world, smallIsland.islandId);

            b3ValidateIsland(world, bigIslandId);

            return bigIslandId;
        }

        public static void b3AddContactToIsland(B3World world, int islandId, B3Contact contact)
        {
            B3_ASSERT(contact.islandId == B3_NULL_INDEX);
            B3_ASSERT(contact.islandIndex == B3_NULL_INDEX);

            B3Island island = b3Array_Get(ref world.islands, islandId);

            contact.islandId = islandId;
            contact.islandIndex = island.contacts.count;

            B3ContactLink link = default;
            link.contactId = contact.contactId;
            link.bodyIdA = contact.edges[0].bodyId;
            link.bodyIdB = contact.edges[1].bodyId;
            b3Array_Push(ref island.contacts, link);

            b3ValidateIsland(world, islandId);
        }

        /// <summary>
        /// Link a contact into an island.
        /// </summary>
        public static void b3LinkContact(B3World world, B3Contact contact)
        {
            B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0);

            int bodyIdA = contact.edges[0].bodyId;
            int bodyIdB = contact.edges[1].bodyId;

            B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);

            B3_ASSERT(bodyA.setIndex != (int)B3SetType.b3_disabledSet && bodyB.setIndex != (int)B3SetType.b3_disabledSet);
            B3_ASSERT(bodyA.setIndex != (int)B3SetType.b3_staticSet || bodyB.setIndex != (int)B3SetType.b3_staticSet);

            // Wake bodyB if bodyA is awake and bodyB is sleeping
            if (bodyA.setIndex == (int)B3SetType.b3_awakeSet && bodyB.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeSolverSet(world, bodyB.setIndex);
            }

            // Wake bodyA if bodyB is awake and bodyA is sleeping
            if (bodyB.setIndex == (int)B3SetType.b3_awakeSet && bodyA.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeSolverSet(world, bodyA.setIndex);
            }

            int islandIdA = bodyA.islandId;
            int islandIdB = bodyB.islandId;

            // Static bodies have null island indices.
            B3_ASSERT(bodyA.setIndex != (int)B3SetType.b3_staticSet || islandIdA == B3_NULL_INDEX);
            B3_ASSERT(bodyB.setIndex != (int)B3SetType.b3_staticSet || islandIdB == B3_NULL_INDEX);
            B3_ASSERT(islandIdA != B3_NULL_INDEX || islandIdB != B3_NULL_INDEX);

            // Merge islands. This will destroy one of the islands.
            int finalIslandId = b3MergeIslands(world, islandIdA, islandIdB);

            // Add contact to the island that survived
            b3AddContactToIsland(world, finalIslandId, contact);
        }

        /// <summary>
        /// This is called when a contact no longer has contact points or when a contact is destroyed.
        /// </summary>
        public static void b3UnlinkContact(B3World world, B3Contact contact)
        {
            B3_ASSERT(contact.islandId != B3_NULL_INDEX);

            // remove from island
            int islandId = contact.islandId;
            B3Island island = b3Array_Get(ref world.islands, islandId);

            int removeIndex = contact.islandIndex;
            B3_ASSERT(0 <= removeIndex && removeIndex < island.contacts.count);
            B3_ASSERT(island.contacts.data[removeIndex].contactId == contact.contactId);

            int movedIndex = b3Array_RemoveSwap(ref island.contacts, removeIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                // Fix islandIndex on the contact that was swapped into removeIndex
                ref B3ContactLink movedLink = ref island.contacts.data[removeIndex];
                B3Contact movedContact = b3Array_Get(ref world.contacts, movedLink.contactId);
                B3_ASSERT(movedContact.islandIndex == movedIndex);
                movedContact.islandIndex = removeIndex;
            }

            contact.islandId = B3_NULL_INDEX;
            contact.islandIndex = B3_NULL_INDEX;
            island.constraintRemoveCount += 1;

            b3ValidateIsland(world, islandId);
        }

        public static void b3AddJointToIsland(B3World world, int islandId, B3Joint joint)
        {
            B3_ASSERT(joint.islandId == B3_NULL_INDEX);
            B3_ASSERT(joint.islandIndex == B3_NULL_INDEX);

            B3Island island = b3Array_Get(ref world.islands, islandId);

            joint.islandId = islandId;
            joint.islandIndex = island.joints.count;

            B3JointLink link = default;
            link.jointId = joint.jointId;
            link.bodyIdA = joint.edges[0].bodyId;
            link.bodyIdB = joint.edges[1].bodyId;
            b3Array_Push(ref island.joints, link);

            b3ValidateIsland(world, islandId);
        }

        /// <summary>
        /// Link a joint into the island graph when it is created
        /// </summary>
        public static void b3LinkJoint(B3World world, B3Joint joint)
        {
            B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
            B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);

            B3_ASSERT(bodyA.type == B3BodyType.b3_dynamicBody || bodyB.type == B3BodyType.b3_dynamicBody);

            if (bodyA.setIndex == (int)B3SetType.b3_awakeSet && bodyB.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeSolverSet(world, bodyB.setIndex);
            }
            else if (bodyB.setIndex == (int)B3SetType.b3_awakeSet && bodyA.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeSolverSet(world, bodyA.setIndex);
            }

            int islandIdA = bodyA.islandId;
            int islandIdB = bodyB.islandId;

            B3_ASSERT(islandIdA != B3_NULL_INDEX || islandIdB != B3_NULL_INDEX);

            // Merge islands. This will destroy one of the islands.
            int finalIslandId = b3MergeIslands(world, islandIdA, islandIdB);

            // Add joint the island that survived
            b3AddJointToIsland(world, finalIslandId, joint);
        }

        /// <summary>
        /// Unlink a joint from the island graph when it is destroyed
        /// </summary>
        public static void b3UnlinkJoint(B3World world, B3Joint joint)
        {
            if (joint.islandId == B3_NULL_INDEX)
            {
                return;
            }

            // remove from island
            int islandId = joint.islandId;
            B3Island island = b3Array_Get(ref world.islands, islandId);

            int removeIndex = joint.islandIndex;
            B3_ASSERT(0 <= removeIndex && removeIndex < island.joints.count);
            B3_ASSERT(island.joints.data[removeIndex].jointId == joint.jointId);

            int movedIndex = b3Array_RemoveSwap(ref island.joints, removeIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                // Fix islandIndex on the joint that was swapped into removeIndex
                ref B3JointLink movedLink = ref island.joints.data[removeIndex];
                B3Joint movedJoint = b3Array_Get(ref world.joints, movedLink.jointId);
                B3_ASSERT(movedJoint.islandIndex == movedIndex);
                movedJoint.islandIndex = removeIndex;
            }

            joint.islandId = B3_NULL_INDEX;
            joint.islandIndex = B3_NULL_INDEX;
            island.constraintRemoveCount += 1;

            b3ValidateIsland(world, islandId);
        }

        /// <summary>
        /// Find parent of a node. Use path halving to speed up further queries.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3IslandFindParent(Span<int> parents, int node)
        {
            // Walk the chain of parents to find the node that is its own parent (the root)
            while (parents[node] != node)
            {
                int grandParent = parents[parents[node]];
                parents[node] = grandParent;
                node = grandParent;
            }

            return node;
        }

        /// <summary>
        /// Connect the components containing node1 and node2.
        /// Uses rank to keep tree balanced. Tracks per-component contact and joint counts.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3IslandUnion(Span<int> parents, Span<int> ranks, int node1, int node2, Span<int> contactCounts, Span<int> jointCounts)
        {
            int root1 = b3IslandFindParent(parents, node1);
            int root2 = b3IslandFindParent(parents, node2);
            if (root1 != root2)
            {
                if (ranks[root1] < ranks[root2])
                {
                    parents[root1] = root2;
                    contactCounts[root2] += contactCounts[root1];
                    jointCounts[root2] += jointCounts[root1];
                }
                else if (ranks[root1] > ranks[root2])
                {
                    parents[root2] = root1;
                    contactCounts[root1] += contactCounts[root2];
                    jointCounts[root1] += jointCounts[root2];
                }
                else
                {
                    parents[root2] = root1;
                    ranks[root1] += 1;
                    contactCounts[root1] += contactCounts[root2];
                    jointCounts[root1] += jointCounts[root2];
                }
            }
        }

        /// <summary>
        /// This uses union-find.
        /// https://en.wikipedia.org/wiki/Disjoint-set_data_structure
        /// </summary>
        public static void b3SplitIsland(B3World world, int baseId)
        {
            B3Island baseIsland = b3Array_Get(ref world.islands, baseId);
            B3_ASSERT(baseIsland.constraintRemoveCount > 0);
            B3_ASSERT(baseIsland.setIndex == (int)B3SetType.b3_awakeSet);

            b3ValidateIsland(world, baseId);

            // Cache base island fields before b3CreateIsland, which may reallocate
            // world->islands and invalidate the baseIsland pointer.
            int baseBodyCount = baseIsland.bodies.count;
            Span<int> baseBodyIds = baseIsland.bodies.data;
            int baseBodyCapacity = baseIsland.bodies.capacity;

            int baseContactCount = baseIsland.contacts.count;
            Span<B3ContactLink> baseContacts = baseIsland.contacts.data;
            int baseContactCapacity = baseIsland.contacts.capacity;

            int baseJointCount = baseIsland.joints.count;
            Span<B3JointLink> baseJoints = baseIsland.joints.data;
            int baseJointCapacity = baseIsland.joints.capacity;

            B3Stack alloc = world.stack;

            // No lock is needed because I ensure the allocator is not used while this task is active.
            // Allocate contactCounts and jointCounts before ranks so ranks can be freed first (LIFO arena).
            Span<int> parents = b3StackAlloc<int>(alloc, baseBodyCount, "parents");
            Span<int> contactCounts = b3StackAlloc<int>(alloc, baseBodyCount, "contact counts");
            Span<int> jointCounts = b3StackAlloc<int>(alloc, baseBodyCount, "joint counts");
            Span<int> ranks = b3StackAlloc<int>(alloc, baseBodyCount, "ranks");
            for (int i = 0; i < baseBodyCount; ++i)
            {
                parents[i] = i;
                ranks[i] = 0;
                contactCounts[i] = 0;
                jointCounts[i] = 0;
            }

            B3Body[] bodies = world.bodies.data;

            // Union over contacts, tracking per-component contact counts
            for (int i = 0; i < baseContactCount; ++i)
            {
                int bodyIdA = baseContacts[i].bodyIdA;
                int bodyIdB = baseContacts[i].bodyIdB;
                B3_VALIDATE(0 <= bodyIdA && bodyIdA < world.bodies.count);
                B3_VALIDATE(0 <= bodyIdB && bodyIdB < world.bodies.count);
                B3Body bodyA = bodies[bodyIdA];
                B3Body bodyB = bodies[bodyIdB];
                int islandIndexA = bodyA.islandIndex;
                int islandIndexB = bodyB.islandIndex;

                // Only connect non-static bodies
                if (islandIndexA != B3_NULL_INDEX && islandIndexB != B3_NULL_INDEX)
                {
                    B3_VALIDATE(0 <= islandIndexA && islandIndexA < baseBodyCount);
                    B3_VALIDATE(0 <= islandIndexB && islandIndexB < baseBodyCount);
                    b3IslandUnion(parents, ranks, islandIndexA, islandIndexB, contactCounts, jointCounts);
                    int root = b3IslandFindParent(parents, islandIndexA);
                    contactCounts[root] += 1;
                }
                else
                {
                    int islandIndex = islandIndexA != B3_NULL_INDEX ? islandIndexA : islandIndexB;
                    int root = b3IslandFindParent(parents, islandIndex);
                    contactCounts[root] += 1;
                }
            }

            // Union over joints, tracking per-component joint counts
            for (int i = 0; i < baseJointCount; ++i)
            {
                int bodyIdA = baseJoints[i].bodyIdA;
                int bodyIdB = baseJoints[i].bodyIdB;
                B3_VALIDATE(0 <= bodyIdA && bodyIdA < world.bodies.count);
                B3_VALIDATE(0 <= bodyIdB && bodyIdB < world.bodies.count);
                B3Body bodyA = bodies[bodyIdA];
                B3Body bodyB = bodies[bodyIdB];
                int islandIndexA = bodyA.islandIndex;
                int islandIndexB = bodyB.islandIndex;

                // Only connect non-static bodies
                if (islandIndexA != B3_NULL_INDEX && islandIndexB != B3_NULL_INDEX)
                {
                    B3_VALIDATE(0 <= islandIndexA && islandIndexA < baseBodyCount);
                    B3_VALIDATE(0 <= islandIndexB && islandIndexB < baseBodyCount);
                    b3IslandUnion(parents, ranks, islandIndexA, islandIndexB, contactCounts, jointCounts);
                    int root = b3IslandFindParent(parents, islandIndexA);
                    jointCounts[root] += 1;
                }
                else
                {
                    int islandIndex = islandIndexA != B3_NULL_INDEX ? islandIndexA : islandIndexB;
                    int root = b3IslandFindParent(parents, islandIndex);
                    jointCounts[root] += 1;
                }
            }

            // Done with ranks
            b3StackFree(alloc, ranks);
            ranks = default;

            // Flatten all parent indices and count connected components.
            int componentCount = 0;
            for (int i = 0; i < baseBodyCount; ++i)
            {
                parents[i] = b3IslandFindParent(parents, i);
                if (parents[i] == i)
                {
                    componentCount += 1;
                }
            }

            // Island is still fully connected, no split needed.
            if (componentCount == 1)
            {
                baseIsland.constraintRemoveCount = 0;
                b3StackFree(alloc, jointCounts);
                b3StackFree(alloc, contactCounts);
                b3StackFree(alloc, parents);
                return;
            }

            // Detach body/contact/joint arrays from base island so b3DestroyIsland won't free them
            baseIsland.bodies.data = null;
            baseIsland.bodies.count = 0;
            baseIsland.bodies.capacity = 0;

            baseIsland.contacts.data = null;
            baseIsland.contacts.count = 0;
            baseIsland.contacts.capacity = 0;

            baseIsland.joints.data = null;
            baseIsland.joints.count = 0;
            baseIsland.joints.capacity = 0;

            // Null so code below doesn't accidentally use this.
            baseIsland = null;

            // Map from body index to new island index. Only set for root bodies.
            Span<int> rootMap = b3StackAlloc<int>(alloc, baseBodyCount, "root map");
            for (int i = 0; i < baseBodyCount; ++i)
            {
                rootMap[i] = B3_NULL_INDEX;
            }

            Span<int> componentBodyCounts = b3StackAlloc<int>(alloc, componentCount, "component body counts");
            Span<int> componentContactCounts = b3StackAlloc<int>(alloc, componentCount, "component contact counts");
            Span<int> componentJointCounts = b3StackAlloc<int>(alloc, componentCount, "component joint counts");
            int islandCount = 0;

            // Find the root body for each body and create islands as needed.
            // Extract per-component counts from the root nodes' accumulated counts.
            for (int i = 0; i < baseBodyCount; ++i)
            {
                int rootIndex = parents[i];
                if (rootMap[rootIndex] == B3_NULL_INDEX)
                {
                    rootMap[rootIndex] = islandCount;
                    componentBodyCounts[islandCount] = 0;
                    componentContactCounts[islandCount] = contactCounts[rootIndex];
                    componentJointCounts[islandCount] = jointCounts[rootIndex];
                    islandCount += 1;
                }

                componentBodyCounts[rootMap[rootIndex]] += 1;
            }

            B3_ASSERT(islandCount == componentCount);

            // Map from new island index to island id
            Span<int> islandIds = b3StackAlloc<int>(alloc, islandCount, "island ids");

            // Create new islands and reserve body/contact/joint arrays
            for (int i = 0; i < islandCount; ++i)
            {
                // WARNING: this invalidates baseIsland pointer
                B3Island newIsland = b3CreateIsland(world, (int)B3SetType.b3_awakeSet);
                islandIds[i] = newIsland.islandId;

                // Reserve arrays to avoid wasteful growth and memcpy.
                b3Array_Reserve(ref newIsland.bodies, componentBodyCounts[i]);
                b3Array_Reserve(ref newIsland.contacts, componentContactCounts[i]);
                b3Array_Reserve(ref newIsland.joints, componentJointCounts[i]);
            }

            // Assign bodies to new islands
            for (int i = 0; i < baseBodyCount; ++i)
            {
                int bodyId = baseBodyIds[i];
                int root = b3IslandFindParent(parents, i);
                int newIslandId = islandIds[rootMap[root]];

                B3Body body = b3Array_Get(ref world.bodies, bodyId);
                B3Island newIsland = b3Array_Get(ref world.islands, newIslandId);

                body.islandId = newIslandId;
                body.islandIndex = newIsland.bodies.count;

                // Ensure the array has the correct capacity
                B3_VALIDATE(newIsland.bodies.count < newIsland.bodies.capacity);
                b3Array_Push(ref newIsland.bodies, bodyId);
            }

            // Assign contacts to the island of their bodies
            for (int i = 0; i < baseContactCount; ++i)
            {
                ref B3ContactLink link = ref baseContacts[i];
                B3Contact contact = b3Array_Get(ref world.contacts, link.contactId);

                // Static bodies don't have an island id.
                B3Body bodyA = b3Array_Get(ref world.bodies, link.bodyIdA);
                B3Body bodyB = b3Array_Get(ref world.bodies, link.bodyIdB);
                int targetIslandId = bodyA.islandId != B3_NULL_INDEX ? bodyA.islandId : bodyB.islandId;

                B3Island targetIsland = b3Array_Get(ref world.islands, targetIslandId);
                contact.islandId = targetIslandId;
                contact.islandIndex = targetIsland.contacts.count;

                // Ensure the array has the correct capacity
                B3_VALIDATE(targetIsland.contacts.count < targetIsland.contacts.capacity);
                b3Array_Push(ref targetIsland.contacts, link);
            }

            // Assign joints to the island of their bodies
            for (int i = 0; i < baseJointCount; ++i)
            {
                ref B3JointLink link = ref baseJoints[i];
                B3Joint joint = b3Array_Get(ref world.joints, link.jointId);

                // Static bodies don't have an island id.
                B3Body bodyA = b3Array_Get(ref world.bodies, link.bodyIdA);
                B3Body bodyB = b3Array_Get(ref world.bodies, link.bodyIdB);
                int targetIslandId = bodyA.islandId != B3_NULL_INDEX ? bodyA.islandId : bodyB.islandId;

                B3Island targetIsland = b3Array_Get(ref world.islands, targetIslandId);
                joint.islandId = targetIslandId;
                joint.islandIndex = targetIsland.joints.count;

                // Ensure the array has the correct capacity
                B3_VALIDATE(targetIsland.joints.count < targetIsland.joints.capacity);
                b3Array_Push(ref targetIsland.joints, link);
            }

            // Destroy the base island
            b3DestroyIsland(world, baseId);

            // Free the detached arrays manually
            b3Free(baseBodyIds);
            b3Free(baseContacts);
            b3Free(baseJoints);

            // Free arena items in LIFO order
            b3StackFree(alloc, islandIds);
            b3StackFree(alloc, componentJointCounts);
            b3StackFree(alloc, componentContactCounts);
            b3StackFree(alloc, componentBodyCounts);
            b3StackFree(alloc, rootMap);
            b3StackFree(alloc, jointCounts);
            b3StackFree(alloc, contactCounts);
            b3StackFree(alloc, parents);
        }

        /// <summary>
        /// Split an island because some contacts and/or joints have been removed.
        /// This is called during the constraint solve while islands are not being touched. This uses union find and
        /// touches a lot of memory, so it can be slow.
        /// Note: contacts/joints connected to static bodies must belong to an island but don't affect island connectivity
        /// Note: static bodies are never in an island
        /// Note: this task interacts with some allocators without locks under the assumption that no other tasks
        /// are interacting with these data structures.
        /// </summary>
        public static void b3SplitIslandTask(object context)
        {
            ulong ticks = b3GetTicks();
            B3World world = (B3World)context;

            B3_ASSERT(world.splitIslandId != B3_NULL_INDEX);

            b3SplitIsland(world, world.splitIslandId);

            world.splitIslandId = B3_NULL_INDEX;
            world.profile.splitIslands += b3GetMilliseconds(ticks);
        }

        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateIsland(B3World world, int islandId)
        {
            if (islandId == B3_NULL_INDEX)
            {
                return;
            }

            B3Island island = b3Array_Get(ref world.islands, islandId);
            B3_ASSERT(island.islandId == islandId);
            B3_ASSERT(island.setIndex != B3_NULL_INDEX);

            {
                B3_ASSERT(island.bodies.count > 0);
                B3_ASSERT(island.bodies.count <= b3GetIdCount(world.bodyIdPool));

                for (int i = 0; i < island.bodies.count; ++i)
                {
                    B3Body body = b3Array_Get(ref world.bodies, island.bodies.data[i]);
                    B3_ASSERT(body.islandId == islandId);
                    B3_ASSERT(body.islandIndex == i);
                    B3_ASSERT(body.setIndex == island.setIndex);
                }
            }

            if (island.contacts.count > 0)
            {
                B3_ASSERT(island.contacts.count <= b3GetIdCount(world.contactIdPool));

                for (int i = 0; i < island.contacts.count; ++i)
                {
                    ref B3ContactLink link = ref island.contacts.data[i];
                    B3Contact contact = b3Array_Get(ref world.contacts, link.contactId);
                    B3_ASSERT(contact.setIndex == island.setIndex);
                    B3_ASSERT(contact.islandId == islandId);
                    B3_ASSERT(contact.islandIndex == i);
                }
            }

            if (island.joints.count > 0)
            {
                B3_ASSERT(island.joints.count <= b3GetIdCount(world.jointIdPool));

                for (int i = 0; i < island.joints.count; ++i)
                {
                    ref B3JointLink link = ref island.joints.data[i];
                    B3Joint joint = b3Array_Get(ref world.joints, link.jointId);
                    B3_ASSERT(joint.setIndex == island.setIndex);
                    B3_ASSERT(joint.islandId == islandId);
                    B3_ASSERT(joint.islandIndex == i);
                }
            }
        }
    }
}
