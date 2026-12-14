// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.CompilerServices;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConstraintGraphs;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3SolverSets
    {
        public static void b3DestroySolverSet(B3World world, int setIndex)
        {
            B3SolverSet set = b3GetSolverSet(world, setIndex);

            b3Array_Destroy(ref set.bodySims);
            b3Array_Destroy(ref set.bodyStates);
            b3Array_Destroy(ref set.contactIndices);
            b3Array_Destroy(ref set.jointSims);
            b3Array_Destroy(ref set.islandSims);

            b3FreeId(ref world.solverSetIdPool, setIndex);
            set.CopyFrom(new B3SolverSet());
            set.setIndex = B3_NULL_INDEX;
        }

        /// <summary>
        /// Wake a solver set. Does not merge islands.
        /// Contacts can be in several places:
        /// 1. non-touching contacts in the disabled set
        /// 2. non-touching contacts already in the awake set
        /// 3. touching contacts in the sleeping set
        /// This handles contact types 1 and 3. Type 2 doesn't need any action.
        /// </summary>
        public static void b3WakeSolverSet(B3World world, int setIndex)
        {
            B3_ASSERT(setIndex >= (int)B3SetType.b3_firstSleepingSet);
            B3SolverSet set = b3GetSolverSet(world, setIndex);
            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            B3SolverSet disabledSet = b3GetSolverSet(world, (int)B3SetType.b3_disabledSet);

            B3Body[] bodies = world.bodies.data;

            int bodyCount = set.bodySims.count;
            for (int i = 0; i < bodyCount; ++i)
            {
                ref B3BodySim simSrc = ref set.bodySims.data[i];

                B3Body body = bodies[simSrc.bodyId];
                B3_ASSERT(body.setIndex == setIndex);
                body.setIndex = (int)B3SetType.b3_awakeSet;
                body.localIndex = awakeSet.bodySims.count;

                // Reset sleep timer
                body.sleepTime = 0.0f;

                ref B3BodySim simDst = ref b3Array_Emplace(ref awakeSet.bodySims);
                simDst = simSrc;

                ref B3BodyState state = ref b3Array_Emplace(ref awakeSet.bodyStates);
                state = b3_identityBodyState;
                state.flags = body.flags;

                // Move non-touching contacts from disabled set to awake set.
                int encodedBodySimIndex = body.localIndex;
                int contactKey = body.headContactKey;
                while (contactKey != B3_NULL_INDEX)
                {
                    int edgeIndex = contactKey & 1;
                    int contactId = contactKey >> 1;

                    B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                    contactKey = contact.edges[edgeIndex].nextKey;

                    if (contact.setIndex != (int)B3SetType.b3_disabledSet)
                    {
                        B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet || contact.setIndex == setIndex);

                        // If this contact is awake but not touching I need to fixup the body sim index here.
                        if (contact.setIndex == (int)B3SetType.b3_awakeSet)
                        {
                            B3_ASSERT(contact.colorIndex == B3_NULL_INDEX);
                            if (edgeIndex == 0)
                            {
                                contact.encodedBodySimA = encodedBodySimIndex;
                            }
                            else
                            {
                                contact.encodedBodySimB = encodedBodySimIndex;
                            }
                        }

                        continue;
                    }

                    int localIndex = contact.localIndex;

                    B3_ASSERT(0 <= localIndex && localIndex < disabledSet.contactIndices.count);
                    B3_ASSERT(disabledSet.contactIndices.data[localIndex] == contactId);

                    B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) == 0 && contact.manifoldCount == 0);

                    contact.setIndex = (int)B3SetType.b3_awakeSet;
                    contact.localIndex = awakeSet.contactIndices.count;
                    b3Array_Push(ref awakeSet.contactIndices, contactId);

                    if (edgeIndex == 0)
                    {
                        contact.encodedBodySimA = encodedBodySimIndex;
                    }
                    else
                    {
                        contact.encodedBodySimB = encodedBodySimIndex;
                    }

                    int movedLocalIndex = b3Array_RemoveSwap(ref disabledSet.contactIndices, localIndex);
                    if (movedLocalIndex != B3_NULL_INDEX)
                    {
                        // fix moved element
                        int movedContactIndex = disabledSet.contactIndices.data[localIndex];
                        B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactIndex);
                        B3_ASSERT(movedContact.localIndex == movedLocalIndex);
                        movedContact.localIndex = localIndex;
                    }
                }
            }

            // Transfer touching contacts from sleeping set to constraint graph.
            {
                int contactCount = set.contactIndices.count;
                for (int i = 0; i < contactCount; ++i)
                {
                    int contactIndex = set.contactIndices.data[i];
                    B3Contact contact = b3Array_Get(ref world.contacts, contactIndex);
                    B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0);
                    B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_simTouchingFlag) != 0);
                    B3_ASSERT(contact.setIndex == setIndex);
                    b3AddContactToGraph(world, contact);
                    contact.setIndex = (int)B3SetType.b3_awakeSet;
                }
            }

            // transfer joints from sleeping set to awake set
            {
                int jointCount = set.jointSims.count;
                for (int i = 0; i < jointCount; ++i)
                {
                    ref B3JointSim jointSim = ref set.jointSims.data[i];
                    B3Joint joint = b3Array_Get(ref world.joints, jointSim.jointId);
                    B3_ASSERT(joint.setIndex == setIndex);
                    b3AddJointToGraph(world, ref jointSim, joint);
                    joint.setIndex = (int)B3SetType.b3_awakeSet;
                }
            }

            // transfer island from sleeping set to awake set
            // Usually a sleeping set has only one island, but it is possible
            // that joints are created between sleeping islands and they
            // are moved to the same sleeping set.
            {
                int islandCount = set.islandSims.count;
                for (int i = 0; i < islandCount; ++i)
                {
                    ref B3IslandSim islandSrc = ref set.islandSims.data[i];
                    B3Island island = b3Array_Get(ref world.islands, islandSrc.islandId);
                    island.setIndex = (int)B3SetType.b3_awakeSet;
                    island.localIndex = awakeSet.islandSims.count;
                    ref B3IslandSim islandDst = ref b3Array_Emplace(ref awakeSet.islandSims);
                    islandDst = islandSrc;
                }
            }

            // destroy the sleeping set
            b3DestroySolverSet(world, setIndex);
        }

        public static void b3TrySleepIsland(B3World world, int islandId)
        {
            B3Island island = b3Array_Get(ref world.islands, islandId);
            B3_ASSERT(island.setIndex == (int)B3SetType.b3_awakeSet);

            // Cannot put an island to sleep while it has a pending split and more than one body.
            if (island.constraintRemoveCount > 0 && island.bodies.count > 1)
            {
                return;
            }

            // island is sleeping
            // - create new sleeping solver set
            // - move island to sleeping solver set
            // - identify non-touching contacts that should move to sleeping solver set or disabled set
            // - remove old island
            // - fix island
            int sleepSetId = b3AllocId(ref world.solverSetIdPool);
            if (sleepSetId == b3GetSolverSetCount(world))
            {
                B3SolverSet set = new B3SolverSet();
                set.setIndex = B3_NULL_INDEX;
                b3Array_Push(ref world.sleepingSets, set);
            }

            B3SolverSet sleepSet = b3GetSolverSet(world, sleepSetId);
            sleepSet.CopyFrom(new B3SolverSet());

            B3SolverSet awakeSet = b3GetFixedSolverSet(world, (int)B3SetType.b3_awakeSet);
            B3SolverSet disabledSet = b3GetFixedSolverSet(world, (int)B3SetType.b3_disabledSet);
            B3_ASSERT(0 <= island.localIndex && island.localIndex < awakeSet.islandSims.count);

            sleepSet.setIndex = sleepSetId;
            b3Array_Reserve(ref sleepSet.bodySims, island.bodies.count);
            b3Array_Reserve(ref sleepSet.contactIndices, island.contacts.count);
            b3Array_Reserve(ref sleepSet.jointSims, island.joints.count);

            // move awake bodies to sleeping set
            // this shuffles around bodies in the awake set
            {
                for (int i = 0; i < island.bodies.count; ++i)
                {
                    int bodyId = island.bodies.data[i];
                    B3Body body = b3Array_Get(ref world.bodies, bodyId);
                    B3_ASSERT(body.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(body.islandId == islandId);
                    B3_ASSERT(body.islandIndex == i);

                    // Update the body move event to indicate this body fell asleep
                    // It could happen the body is forced asleep before it ever moves.
                    if (body.bodyMoveIndex != B3_NULL_INDEX)
                    {
                        // The move index can be stale on a snapshot restore.
                        if (body.bodyMoveIndex < world.bodyMoveEvents.count)
                        {
                            ref B3BodyMoveEvent moveEvent = ref world.bodyMoveEvents.data[body.bodyMoveIndex];
                            if (moveEvent.bodyId.index1 - 1 == bodyId && moveEvent.bodyId.generation == body.generation)
                            {
                                moveEvent.fellAsleep = true;
                            }
                        }
                        body.bodyMoveIndex = B3_NULL_INDEX;
                    }

                    int awakeBodyIndex = body.localIndex;
                    ref B3BodySim awakeSim = ref b3Array_Get(ref awakeSet.bodySims, awakeBodyIndex);

                    // move body sim to sleep set
                    int sleepBodyIndex = sleepSet.bodySims.count;
                    ref B3BodySim sleepBodySim = ref b3Array_Emplace(ref sleepSet.bodySims);
                    sleepBodySim = awakeSim;

                    int movedIndex = b3Array_RemoveSwap(ref awakeSet.bodySims, awakeBodyIndex);
                    if (movedIndex != B3_NULL_INDEX)
                    {
                        // fix local index on moved element
                        ref B3BodySim movedSim = ref awakeSet.bodySims.data[awakeBodyIndex];
                        int movedId = movedSim.bodyId;
                        B3Body movedBody = b3Array_Get(ref world.bodies, movedId);
                        B3_ASSERT(movedBody.localIndex == movedIndex);
                        movedBody.localIndex = awakeBodyIndex;

                        if (movedBody.islandId != islandId)
                        {
                            b3RefreshBodyContactIndices(world, movedBody);
                        }
                    }

                    // destroy state, no need to clone
                    b3Array_RemoveSwap(ref awakeSet.bodyStates, awakeBodyIndex);

                    body.setIndex = sleepSetId;
                    body.localIndex = sleepBodyIndex;

                    // Move non-touching contacts to the disabled set.
                    // Non-touching contacts may exist between sleeping islands and there is no clear ownership.
                    int contactKey = body.headContactKey;
                    while (contactKey != B3_NULL_INDEX)
                    {
                        int contactId = contactKey >> 1;
                        int edgeIndex = contactKey & 1;

                        B3Contact contact = b3Array_Get(ref world.contacts, contactId);

                        B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);

                        contactKey = contact.edges[edgeIndex].nextKey;

                        if (contact.colorIndex != B3_NULL_INDEX)
                        {
                            // contact is touching and will be moved separately
                            B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0);
                            continue;
                        }

                        if (edgeIndex == 0)
                        {
                            contact.encodedBodySimA = B3_NULL_INDEX;
                        }
                        else
                        {
                            contact.encodedBodySimB = B3_NULL_INDEX;
                        }

                        // the other body may still be awake, it still may go to sleep and then it will be responsible
                        // for moving this contact to the disabled set.
                        int otherEdgeIndex = edgeIndex ^ 1;
                        int otherBodyId = contact.edges[otherEdgeIndex].bodyId;
                        B3Body otherBody = b3Array_Get(ref world.bodies, otherBodyId);
                        if (otherBody.setIndex == (int)B3SetType.b3_awakeSet)
                        {
                            continue;
                        }

                        int localIndex = contact.localIndex;
                        B3_ASSERT(awakeSet.contactIndices.data[localIndex] == contactId);

                        B3_ASSERT(contact.manifoldCount == 0);
                        B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) == 0);

                        // Move the non-touching contact to the disabled set.
                        contact.setIndex = (int)B3SetType.b3_disabledSet;

                        // This is mandatory for validation to work correctly
                        contact.localIndex = disabledSet.contactIndices.count;
                        b3Array_Push(ref disabledSet.contactIndices, contact.contactId);

                        int movedLocalIndex = b3Array_RemoveSwap(ref awakeSet.contactIndices, localIndex);
                        if (movedLocalIndex != B3_NULL_INDEX)
                        {
                            // fix moved element
                            int movedContactIndex = awakeSet.contactIndices.data[localIndex];
                            B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactIndex);
                            B3_ASSERT(movedContact.localIndex == movedLocalIndex);
                            movedContact.localIndex = localIndex;
                        }
                    }
                }
            }

            // move touching contacts to sleeping set
            // this shuffles contacts in the awake set
            {
                for (int i = 0; i < island.contacts.count; ++i)
                {
                    int contactId = island.contacts.data[i].contactId;
                    B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                    B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(contact.islandId == islandId);
                    B3_ASSERT(contact.islandIndex == i);
                    int colorIndex = contact.colorIndex;
                    B3_ASSERT(0 <= colorIndex && colorIndex < B3_GRAPH_COLOR_COUNT);

                    B3GraphColor color = world.constraintGraph.colors[colorIndex];

                    // Remove bodies from graph coloring associated with this constraint
                    if (colorIndex != B3_OVERFLOW_INDEX)
                    {
                        // might clear a bit for a static body, but this has no effect
                        b3ClearBit(ref color.bodySet, (uint)contact.edges[0].bodyId);
                        b3ClearBit(ref color.bodySet, (uint)contact.edges[1].bodyId);
                    }

                    int sleepContactIndex = sleepSet.contactIndices.count;
                    b3Array_Push(ref sleepSet.contactIndices, contactId);

                    int localIndex = contact.localIndex;
                    if ((contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0 || colorIndex == B3_OVERFLOW_INDEX)
                    {
                        int movedLocalIndex = b3Array_RemoveSwap(ref color.contacts, localIndex);
                        if (movedLocalIndex != B3_NULL_INDEX)
                        {
                            // fix moved element
                            int movedContactId = color.contacts.data[localIndex].contactId;
                            B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactId);
                            B3_ASSERT(movedContact.localIndex == movedLocalIndex);
                            movedContact.localIndex = localIndex;
                        }
                    }
                    else
                    {
                        int movedLocalIndex = b3Array_RemoveSwap(ref color.convexContacts, localIndex);
                        if (movedLocalIndex != B3_NULL_INDEX)
                        {
                            // fix moved element
                            int movedContactId = color.convexContacts.data[localIndex];
                            B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactId);
                            B3_ASSERT(movedContact.localIndex == movedLocalIndex);
                            movedContact.localIndex = localIndex;
                        }
                    }

                    contact.setIndex = sleepSetId;
                    contact.colorIndex = B3_NULL_INDEX;
                    contact.localIndex = sleepContactIndex;
                    contact.encodedBodySimA = b3SleepBodySimIndex(contact.encodedBodySimA);
                    contact.encodedBodySimB = b3SleepBodySimIndex(contact.encodedBodySimB);
                }
            }

            // move joints
            // this shuffles joints in the awake set
            {
                for (int i = 0; i < island.joints.count; ++i)
                {
                    int jointId = island.joints.data[i].jointId;
                    B3Joint joint = b3Array_Get(ref world.joints, jointId);
                    B3_ASSERT(joint.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(joint.islandId == islandId);
                    B3_ASSERT(joint.islandIndex == i);
                    int colorIndex = joint.colorIndex;
                    int localIndex = joint.localIndex;

                    B3_ASSERT(0 <= colorIndex && colorIndex < B3_GRAPH_COLOR_COUNT);

                    B3GraphColor color = world.constraintGraph.colors[colorIndex];

                    ref B3JointSim awakeJointSim = ref b3Array_Get(ref color.jointSims, localIndex);

                    if (colorIndex != B3_OVERFLOW_INDEX)
                    {
                        // might clear a bit for a static body, but this has no effect
                        b3ClearBit(ref color.bodySet, (uint)joint.edges[0].bodyId);
                        b3ClearBit(ref color.bodySet, (uint)joint.edges[1].bodyId);
                    }

                    int sleepJointIndex = sleepSet.jointSims.count;
                    ref B3JointSim sleepJointSim = ref b3Array_Emplace(ref sleepSet.jointSims);
                    sleepJointSim = awakeJointSim;

                    int movedIndex = b3Array_RemoveSwap(ref color.jointSims, localIndex);
                    if (movedIndex != B3_NULL_INDEX)
                    {
                        // fix moved element
                        ref B3JointSim movedJointSim = ref color.jointSims.data[localIndex];
                        int movedId = movedJointSim.jointId;
                        B3Joint movedJoint = b3Array_Get(ref world.joints, movedId);
                        B3_ASSERT(movedJoint.localIndex == movedIndex);
                        movedJoint.localIndex = localIndex;
                    }

                    joint.setIndex = sleepSetId;
                    joint.colorIndex = B3_NULL_INDEX;
                    joint.localIndex = sleepJointIndex;
                }
            }

            // move island struct
            {
                B3_ASSERT(island.setIndex == (int)B3SetType.b3_awakeSet);

                int islandIndex = island.localIndex;
                ref B3IslandSim sleepIsland = ref b3Array_Emplace(ref sleepSet.islandSims);
                sleepIsland.islandId = islandId;

                int movedIslandIndex = b3Array_RemoveSwap(ref awakeSet.islandSims, islandIndex);
                if (movedIslandIndex != B3_NULL_INDEX)
                {
                    // fix index on moved element
                    ref B3IslandSim movedIslandSim = ref awakeSet.islandSims.data[islandIndex];
                    int movedIslandId = movedIslandSim.islandId;
                    B3Island movedIsland = b3Array_Get(ref world.islands, movedIslandId);
                    B3_ASSERT(movedIsland.localIndex == movedIslandIndex);
                    movedIsland.localIndex = islandIndex;
                }

                island.setIndex = sleepSetId;
                island.localIndex = 0;
            }

            if (world.splitIslandId == islandId)
            {
                world.splitIslandId = B3_NULL_INDEX;
            }

            b3ValidateSolverSets(world);
        }

        /// <summary>
        /// This is called when joints are created between sets. I want to allow the sets
        /// to continue sleeping if both are asleep. Otherwise one set is waked.
        /// Islands will get merge when the set is woke.
        /// </summary>
        public static void b3MergeSolverSets(B3World world, int setId1, int setId2)
        {
            B3_ASSERT(setId1 >= (int)B3SetType.b3_firstSleepingSet);
            B3_ASSERT(setId2 >= (int)B3SetType.b3_firstSleepingSet);
            B3SolverSet set1 = b3GetSolverSet(world, setId1);
            B3SolverSet set2 = b3GetSolverSet(world, setId2);

            // Move the fewest number of bodies
            if (set1.bodySims.count < set2.bodySims.count)
            {
                B3SolverSet tempSet = set1;
                set1 = set2;
                set2 = tempSet;

                int tempId = setId1;
                setId1 = setId2;
                setId2 = tempId;
            }

            // transfer bodies
            {
                B3Body[] bodies = world.bodies.data;
                int bodyCount = set2.bodySims.count;
                for (int i = 0; i < bodyCount; ++i)
                {
                    ref B3BodySim simSrc = ref set2.bodySims.data[i];

                    B3Body body = bodies[simSrc.bodyId];
                    B3_ASSERT(body.setIndex == setId2);
                    body.setIndex = setId1;
                    body.localIndex = set1.bodySims.count;

                    ref B3BodySim simDst = ref b3Array_Emplace(ref set1.bodySims);
                    simDst = simSrc;
                }
            }

            // transfer contacts
            {
                int contactCount = set2.contactIndices.count;
                for (int i = 0; i < contactCount; ++i)
                {
                    int contactIndex = set2.contactIndices.data[i];
                    B3Contact contact = b3Array_Get(ref world.contacts, contactIndex);
                    B3_ASSERT(contact.setIndex == setId2);
                    contact.setIndex = setId1;
                    contact.localIndex = set1.contactIndices.count;
                    b3Array_Push(ref set1.contactIndices, contactIndex);
                }
            }

            // transfer joints
            {
                int jointCount = set2.jointSims.count;
                for (int i = 0; i < jointCount; ++i)
                {
                    ref B3JointSim jointSrc = ref set2.jointSims.data[i];

                    B3Joint joint = b3Array_Get(ref world.joints, jointSrc.jointId);
                    B3_ASSERT(joint.setIndex == setId2);
                    joint.setIndex = setId1;
                    joint.localIndex = set1.jointSims.count;

                    ref B3JointSim jointDst = ref b3Array_Emplace(ref set1.jointSims);
                    jointDst = jointSrc;
                }
            }

            // transfer islands
            {
                int islandCount = set2.islandSims.count;
                for (int i = 0; i < islandCount; ++i)
                {
                    ref B3IslandSim islandSrc = ref set2.islandSims.data[i];
                    int islandId = islandSrc.islandId;

                    B3Island island = b3Array_Get(ref world.islands, islandId);
                    island.setIndex = setId1;
                    island.localIndex = set1.islandSims.count;

                    ref B3IslandSim islandDst = ref b3Array_Emplace(ref set1.islandSims);
                    islandDst = islandSrc;
                }
            }

            // destroy the merged set
            // Warning: need to be careful not to destroy things that got transferred, like triangle caches.
            b3DestroySolverSet(world, setId2);

            b3ValidateSolverSets(world);
        }

        public static void b3TransferBody(B3World world, B3SolverSet targetSet, B3SolverSet sourceSet, B3Body body)
        {
            B3_ASSERT(body.headContactKey == B3_NULL_INDEX);

            if (targetSet == sourceSet)
            {
                return;
            }

            int sourceIndex = body.localIndex;
            ref B3BodySim sourceSim = ref b3Array_Get(ref sourceSet.bodySims, sourceIndex);

            int targetIndex = targetSet.bodySims.count;
            ref B3BodySim targetSim = ref b3Array_Emplace(ref targetSet.bodySims);
            targetSim = sourceSim;

            // Clear transient body flags
            body.flags &= ~(uint)B3BodyFlags.b3_bodyTransientFlags;
            targetSim.flags &= ~((uint)B3BodyFlags.b3_isFast | (uint)B3BodyFlags.b3_bodyTransientFlags);

            // Remove body sim from solver set that owns it
            int movedIndex = b3Array_RemoveSwap(ref sourceSet.bodySims, sourceIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                // Fix moved body index
                ref B3BodySim movedSim = ref sourceSet.bodySims.data[sourceIndex];
                int movedId = movedSim.bodyId;
                B3Body movedBody = b3Array_Get(ref world.bodies, movedId);
                B3_ASSERT(movedBody.localIndex == movedIndex);
                movedBody.localIndex = sourceIndex;
                b3RefreshBodyContactIndices(world, movedBody);
            }

            if (sourceSet.setIndex == (int)B3SetType.b3_awakeSet)
            {
                b3Array_RemoveSwap(ref sourceSet.bodyStates, sourceIndex);
            }
            else if (targetSet.setIndex == (int)B3SetType.b3_awakeSet)
            {
                ref B3BodyState state = ref b3Array_Emplace(ref targetSet.bodyStates);
                state = b3_identityBodyState;
                state.flags = body.flags;
            }

            body.setIndex = targetSet.setIndex;
            body.localIndex = targetIndex;
        }

        public static void b3TransferJoint(B3World world, B3SolverSet targetSet, B3SolverSet sourceSet, B3Joint joint)
        {
            if (targetSet == sourceSet)
            {
                return;
            }

            int localIndex = joint.localIndex;
            int colorIndex = joint.colorIndex;

            // Retrieve source.
            ref B3JointSim sourceSim = ref Unsafe.NullRef<B3JointSim>();
            if (sourceSet.setIndex == (int)B3SetType.b3_awakeSet)
            {
                B3_ASSERT(0 <= colorIndex && colorIndex < B3_GRAPH_COLOR_COUNT);
                B3GraphColor color = world.constraintGraph.colors[colorIndex];

                sourceSim = ref b3Array_Get(ref color.jointSims, localIndex);
            }
            else
            {
                B3_ASSERT(colorIndex == B3_NULL_INDEX);
                sourceSim = ref b3Array_Get(ref sourceSet.jointSims, localIndex);
            }

            // Create target and copy. Fix joint.
            if (targetSet.setIndex == (int)B3SetType.b3_awakeSet)
            {
                b3AddJointToGraph(world, ref sourceSim, joint);
                joint.setIndex = (int)B3SetType.b3_awakeSet;
            }
            else
            {
                joint.setIndex = targetSet.setIndex;
                joint.localIndex = targetSet.jointSims.count;
                joint.colorIndex = B3_NULL_INDEX;

                ref B3JointSim targetSim = ref b3Array_Emplace(ref targetSet.jointSims);
                targetSim = sourceSim;
            }

            // Destroy source.
            if (sourceSet.setIndex == (int)B3SetType.b3_awakeSet)
            {
                b3RemoveJointFromGraph(world, joint.edges[0].bodyId, joint.edges[1].bodyId, colorIndex, localIndex);
            }
            else
            {
                int movedIndex = b3Array_RemoveSwap(ref sourceSet.jointSims, localIndex);
                if (movedIndex != B3_NULL_INDEX)
                {
                    // fix swapped element
                    ref B3JointSim movedJointSim = ref sourceSet.jointSims.data[localIndex];
                    int movedId = movedJointSim.jointId;
                    B3Joint movedJoint = b3Array_Get(ref world.joints, movedId);
                    movedJoint.localIndex = localIndex;
                }
            }
        }
    }
}
