// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConstraintGraphs;
using static Box3D.NET.B3ConvexManifolds;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Islands;
using static Box3D.NET.B3Manifolds;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3MeshContacts;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Tables;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3Contacts
    {
        public static B3FixedArray6<B3FixedArray6<B3ContactRegister>> s_registers = default;
        public static bool s_initialized = false;

        public static B3Contact b3GetContactFullId(B3World world, B3ContactId contactId)
        {
            int id = contactId.index1 - 1;
            B3Contact contact = b3Array_Get(ref world.contacts, id);
            B3_ASSERT(contact.contactId == id && contact.generation == contactId.generation);
            return contact;
        }

        /// <summary>
        /// Get the manifolds for a contact. The manifold may have no points if the contact is not touching.
        /// </summary>
        public static B3ContactData b3Contact_GetData(B3ContactId contactId)
        {
            B3World world = b3GetWorld(contactId.world0);
            B3Contact contact = b3GetContactFullId(world, contactId);

            B3Shape shapeA = b3Array_Get(ref world.shapes, contact.shapeIdA);
            B3Shape shapeB = b3Array_Get(ref world.shapes, contact.shapeIdB);

            B3ContactData data = default;
            data.contactId = contactId;
            data.shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = contactId.world0, generation = shapeA.generation };
            data.shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = contactId.world0, generation = shapeB.generation };

            if (contact.manifoldCount > 0)
            {
                data.manifolds = contact.manifolds;
                data.manifoldCount = contact.manifoldCount;
            }
            else
            {
                data.manifolds = null;
                data.manifoldCount = 0;
            }

            return data;
        }

        public static void b3AddType(B3ShapeType type1, B3ShapeType type2)
        {
            B3_ASSERT(0 <= (uint)type1 && type1 < B3ShapeType.b3_shapeTypeCount);
            B3_ASSERT(0 <= (uint)type2 && type2 < B3ShapeType.b3_shapeTypeCount);

            s_registers[(int)type1][(int)type2].supported = true;
            s_registers[(int)type1][(int)type2].primary = true;

            if (type1 != type2)
            {
                s_registers[(int)type2][(int)type1].supported = true;
                s_registers[(int)type2][(int)type1].primary = false;
            }
        }

        public static void b3InitializeContactRegisters()
        {
            if (s_initialized == false)
            {
                b3AddType(B3ShapeType.b3_sphereShape, B3ShapeType.b3_sphereShape);
                b3AddType(B3ShapeType.b3_capsuleShape, B3ShapeType.b3_sphereShape);
                b3AddType(B3ShapeType.b3_capsuleShape, B3ShapeType.b3_capsuleShape);
                b3AddType(B3ShapeType.b3_compoundShape, B3ShapeType.b3_sphereShape);
                b3AddType(B3ShapeType.b3_compoundShape, B3ShapeType.b3_capsuleShape);
                b3AddType(B3ShapeType.b3_compoundShape, B3ShapeType.b3_hullShape);
                b3AddType(B3ShapeType.b3_hullShape, B3ShapeType.b3_sphereShape);
                b3AddType(B3ShapeType.b3_hullShape, B3ShapeType.b3_capsuleShape);
                b3AddType(B3ShapeType.b3_hullShape, B3ShapeType.b3_hullShape);
                b3AddType(B3ShapeType.b3_meshShape, B3ShapeType.b3_sphereShape);
                b3AddType(B3ShapeType.b3_meshShape, B3ShapeType.b3_capsuleShape);
                b3AddType(B3ShapeType.b3_meshShape, B3ShapeType.b3_hullShape);
                b3AddType(B3ShapeType.b3_heightShape, B3ShapeType.b3_sphereShape);
                b3AddType(B3ShapeType.b3_heightShape, B3ShapeType.b3_capsuleShape);
                b3AddType(B3ShapeType.b3_heightShape, B3ShapeType.b3_hullShape);
                s_initialized = true;
            }
        }

        /// <summary>
        /// Set the manifold count and zero the manifolds. A count of zero releases any heap storage.
        /// </summary>
        public static void b3ResizeContactManifolds(B3World world, B3Contact contact, int count)
        {
            B3_ASSERT(0 <= count && count <= B3_MAX_MANIFOLDS);

            int oldCount = contact.manifoldCount;
            if (oldCount != count)
            {
                // Zeroed by the allocator.
                b3FreeManifolds(world, contact.manifolds, oldCount);
                contact.manifolds = b3AllocateManifolds(world, count);
                contact.manifoldCount = count;
            }
            else if (count > 0)
            {
                b3MemZero<B3Manifold>(contact.manifolds, count);
            }
        }

        /// <summary>
        /// Update the separation of a recycled contact's manifold points using the current body poses.
        /// The anchors are kept, same as sub-stepping. This eliminates jitter.
        /// </summary>
        public static void b3UpdateRecycledManifolds(B3Contact contact, in B3BodySim bodySimA, in B3BodySim bodySimB)
        {
            B3Quat dqA = b3MulQuat(bodySimA.transform.q, b3Conjugate(contact.cachedRotationA));
            B3Quat dqB = b3MulQuat(bodySimB.transform.q, b3Conjugate(contact.cachedRotationB));
            B3Matrix3 matrixA = b3MakeMatrixFromQuat(dqA);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(dqB);

            // Minimize round-off.
            Vector3 dc = b3SubPos(bodySimB.center, bodySimA.center);

            int manifoldCount = contact.manifoldCount;
            Span<B3Manifold> manifolds = contact.manifolds;
            for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
            {
                ref B3Manifold manifold = ref manifolds[manifoldIndex];
                Vector3 normal = manifold.normal;

                int pointCount = manifold.pointCount;
                for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                {
                    // Keep anchors but update separation, same as sub-stepping. This eliminates jitter.
                    ref B3ManifoldPoint mp = ref manifold.points[pointIndex];
                    Vector3 rA = b3MulMV(matrixA, mp.anchorA);
                    Vector3 rB = b3MulMV(matrixB, mp.anchorB);
                    Vector3 dp = b3Add(dc, b3Sub(rB, rA));
                    mp.separation = mp.baseSeparation + b3Dot(dp, normal);
                    mp.normalVelocity = 0.0f;
                    mp.persisted = true;
                }
            }
        }

        /// <summary>
        /// Called by the contact solver prepare stage. If the narrow phase deferred the recycled
        /// manifold update, do it now while the manifolds are being loaded anyway.
        /// </summary>
        public static void b3PrepareRecycledContact(B3Contact contact, ReadOnlySpan<B3BodySim> awakeSims, ReadOnlySpan<B3BodySim> staticSims)
        {
            if ((contact.flags & (uint)B3ContactFlags.b3_simRecycled) == 0)
            {
                return;
            }

            // Contacts in the constraint graph only have awake and static bodies.
            int encodedA = contact.encodedBodySimA;
            int encodedB = contact.encodedBodySimB;
            B3_ASSERT(encodedA >= 0 || b3IsStaticSimIndex(encodedA));
            B3_ASSERT(encodedB >= 0 || b3IsStaticSimIndex(encodedB));
            ref readonly B3BodySim bodySimA = ref (encodedA >= 0 ? ref awakeSims[encodedA] : ref staticSims[-encodedA - 2]);
            ref readonly B3BodySim bodySimB = ref (encodedB >= 0 ? ref awakeSims[encodedB] : ref staticSims[-encodedB - 2]);

            b3UpdateRecycledManifolds(contact, bodySimA, bodySimB);
            contact.flags &= ~(uint)B3ContactFlags.b3_simRecycled;
        }

        public static void b3CreateContact(B3World world, B3Shape shapeA, B3Shape shapeB, int childIndex)
        {
            B3ShapeType typeA = shapeA.type;
            B3ShapeType typeB = shapeB.type;

            B3_ASSERT(0 <= (uint)typeA && typeA < B3ShapeType.b3_shapeTypeCount);
            B3_ASSERT(0 <= (uint)typeB && typeB < B3ShapeType.b3_shapeTypeCount);

            if (s_registers[(int)typeA][(int)typeB].supported == false)
            {
                // For example, no mesh vs mesh collision
                return;
            }

            if (s_registers[(int)typeA][(int)typeB].primary == false)
            {
                // flip order
                b3CreateContact(world, shapeB, shapeA, childIndex);
                return;
            }

            B3Body bodyA = b3Array_Get(ref world.bodies, shapeA.bodyId);
            B3Body bodyB = b3Array_Get(ref world.bodies, shapeB.bodyId);

            B3_ASSERT(bodyA.setIndex != (int)B3SetType.b3_disabledSet && bodyB.setIndex != (int)B3SetType.b3_disabledSet);
            B3_ASSERT(bodyA.setIndex != (int)B3SetType.b3_staticSet || bodyB.setIndex != (int)B3SetType.b3_staticSet);

            int setIndex = 0;
            if (bodyA.setIndex == (int)B3SetType.b3_awakeSet || bodyB.setIndex == (int)B3SetType.b3_awakeSet)
            {
                setIndex = (int)B3SetType.b3_awakeSet;
            }
            else
            {
                // sleeping and non-touching contacts live in the disabled set
                // later if this set is found to be touching then the sleeping
                // islands will be linked and the contact moved to the merged island

                // This is possible if a shape moves slightly then falls asleep
                setIndex = (int)B3SetType.b3_disabledSet;
            }

            B3SolverSet set = b3GetFixedSolverSet(world, setIndex);

            // Create contact key and contact
            int contactId = b3AllocId(ref world.contactIdPool);
            if (contactId == world.contacts.count)
            {
                B3Contact emptyContact = new B3Contact();
                b3Array_Push(ref world.contacts, emptyContact);
            }

            int shapeIdA = shapeA.id;
            int shapeIdB = shapeB.id;

            B3Contact contact = b3Array_Get(ref world.contacts, contactId);
            int generation = (int)contact.generation;
            contact.CopyFrom(new B3Contact());
            contact.contactId = contactId;
            contact.generation = (uint)(generation + 1);
            contact.setIndex = setIndex;
            contact.colorIndex = B3_NULL_INDEX;
            contact.localIndex = set.contactIndices.count;
            contact.islandId = B3_NULL_INDEX;
            contact.islandIndex = B3_NULL_INDEX;
            contact.shapeIdA = shapeIdA;
            contact.shapeIdB = shapeIdB;
            contact.childIndex = childIndex;
            contact.encodedBodySimA = b3EncodeBodySimIndex(bodyA);
            contact.encodedBodySimB = b3EncodeBodySimIndex(bodyB);

            if (shapeA.type == B3ShapeType.b3_meshShape || shapeA.type == B3ShapeType.b3_heightShape)
            {
                contact.flags |= (uint)B3ContactFlags.b3_simMeshContact;
            }
            else if (shapeA.type == B3ShapeType.b3_compoundShape)
            {
                B3ChildShape child = b3GetCompoundChild(shapeA.us.compound, childIndex);
                if (child.type == B3ShapeType.b3_meshShape)
                {
                    contact.flags |= (uint)B3ContactFlags.b3_simMeshContact;
                }
            }

            // todo impose these restrictions to make life easier
            B3_ASSERT(shapeB.type == B3ShapeType.b3_sphereShape || shapeB.type == B3ShapeType.b3_capsuleShape || shapeB.type == B3ShapeType.b3_hullShape);
            // B3_ASSERT( bodyB->type != b3_staticBody );

            // Is either body static?
            // Note: it is possible to have a dynamic mesh collide with a static convex shape. Maybe I should disallow this.
            if (bodyA.type == B3BodyType.b3_staticBody || bodyB.type == B3BodyType.b3_staticBody)
            {
                contact.flags |= (uint)B3ContactFlags.b3_contactStaticFlag;
            }

            B3_ASSERT(shapeA.sensorIndex == B3_NULL_INDEX && shapeB.sensorIndex == B3_NULL_INDEX);

            if ((shapeA.flags & (int)B3ShapeFlags.b3_enableContactEvents) != 0 || (shapeB.flags & (int)B3ShapeFlags.b3_enableContactEvents) != 0)
            {
                contact.flags |= (uint)B3ContactFlags.b3_contactEnableContactEvents;
            }

            if ((shapeA.flags & (int)B3ShapeFlags.b3_enableSpeculative) != 0 && (shapeB.flags & (int)B3ShapeFlags.b3_enableSpeculative) != 0)
            {
                contact.flags |= (uint)B3ContactFlags.b3_enableSpeculativePoints;
            }

            // Disabling speculative collision also disables recycling.
            if ((bodyA.flags & (uint)B3BodyFlags.b3_enableContactRecycling) != 0 && (bodyB.flags & (uint)B3BodyFlags.b3_enableContactRecycling) != 0 && (contact.flags & (uint)B3ContactFlags.b3_enableSpeculativePoints) != 0)
            {
                contact.flags |= (uint)B3ContactFlags.b3_contactRecycleFlag;
            }

            // Connect to body A
            {
                contact.edges[0].bodyId = shapeA.bodyId;
                contact.edges[0].prevKey = B3_NULL_INDEX;
                contact.edges[0].nextKey = bodyA.headContactKey;

                int keyA = (contactId << 1) | 0;
                int headContactKey = bodyA.headContactKey;
                if (headContactKey != B3_NULL_INDEX)
                {
                    B3Contact headContact = b3Array_Get(ref world.contacts, (headContactKey >> 1));
                    headContact.edges[headContactKey & 1].prevKey = keyA;
                }
                bodyA.headContactKey = keyA;
                bodyA.contactCount += 1;
            }

            // Connect to body B
            {
                contact.edges[1].bodyId = shapeB.bodyId;
                contact.edges[1].prevKey = B3_NULL_INDEX;
                contact.edges[1].nextKey = bodyB.headContactKey;

                int keyB = (contactId << 1) | 1;
                int headContactKey = bodyB.headContactKey;
                if (bodyB.headContactKey != B3_NULL_INDEX)
                {
                    B3Contact headContact = b3Array_Get(ref world.contacts, (headContactKey >> 1));
                    headContact.edges[headContactKey & 1].prevKey = keyB;
                }
                bodyB.headContactKey = keyB;
                bodyB.contactCount += 1;
            }

            // Add to pair set for fast lookup
            ulong pairKey = b3ShapePairKey(shapeIdA, shapeIdB, childIndex);
            b3AddKey(ref world.broadPhase.pairSet, pairKey);

            // Contacts are created as non-touching. Later if they are found to be touching
            // they will link islands and be moved into the constraint graph.
            b3Array_Push(ref set.contactIndices, contactId);

            float radiusA = 0.0f;
            if (typeA == B3ShapeType.b3_sphereShape)
            {
                radiusA = shapeA.us.sphere.radius;
            }
            else if (typeA == B3ShapeType.b3_capsuleShape)
            {
                radiusA = shapeA.us.capsule.radius;
            }

            float radiusB = 0.0f;
            if (typeB == B3ShapeType.b3_sphereShape)
            {
                radiusB = shapeB.us.sphere.radius;
            }
            else if (typeB == B3ShapeType.b3_capsuleShape)
            {
                radiusB = shapeB.us.capsule.radius;
            }

            float maxRadius = b3MaxFloat(radiusA, radiusB);

            // Assuming the rolling resistance doesn't change
            contact.rollingResistance = b3MaxFloat(b3GetShapeMaterials(shapeA)[0].rollingResistance, b3GetShapeMaterials(shapeB)[0].rollingResistance) * maxRadius;

            if ((shapeA.flags & (int)B3ShapeFlags.b3_enablePreSolveEvents) != 0 || (shapeB.flags & (int)B3ShapeFlags.b3_enablePreSolveEvents) != 0)
            {
                contact.flags |= (uint)B3ContactFlags.b3_simEnablePreSolveEvents;
            }
        }

        /// <summary>
        /// A contact is destroyed when:
        /// - broad-phase proxies stop overlapping
        /// - a body is destroyed
        /// - a body is disabled
        /// - a body changes type from dynamic to kinematic or static
        /// - a shape is destroyed
        /// - contact filtering is modified
        /// </summary>
        public static void b3DestroyContact(B3World world, B3Contact contact, bool wakeBodies)
        {
            // Remove pair from set
            ulong pairKey = b3ShapePairKey(contact.shapeIdA, contact.shapeIdB, contact.childIndex);
            b3RemoveKey(ref world.broadPhase.pairSet, pairKey);

            b3ResizeContactManifolds(world, contact, 0);

            ref B3ContactEdge edgeA = ref contact.edges[0];
            ref B3ContactEdge edgeB = ref contact.edges[1];

            int bodyIdA = edgeA.bodyId;
            int bodyIdB = edgeB.bodyId;
            B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);

            uint flags = contact.flags;
            bool touching = (flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0;

            // End touch event
            if (touching && (flags & (uint)B3ContactFlags.b3_contactEnableContactEvents) != 0)
            {
                ushort worldId = world.worldId;
                B3Shape shapeA = b3Array_Get(ref world.shapes, contact.shapeIdA);
                B3Shape shapeB = b3Array_Get(ref world.shapes, contact.shapeIdB);
                B3ShapeId shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = worldId, generation = shapeA.generation };
                B3ShapeId shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = worldId, generation = shapeB.generation };

                B3ContactId contactId2 = new B3ContactId { index1 = contact.contactId + 1, world0 = world.worldId, generation = contact.generation };

                B3ContactEndTouchEvent @event = new B3ContactEndTouchEvent { shapeIdA = shapeIdA, shapeIdB = shapeIdB, contactId = contactId2 };

                b3Array_Push(ref world.contactEndEvents[world.endEventArrayIndex], @event);
            }

            // Remove from body A
            if (edgeA.prevKey != B3_NULL_INDEX)
            {
                B3Contact prevContact = b3Array_Get(ref world.contacts, (edgeA.prevKey >> 1));
                ref B3ContactEdge prevEdge = ref prevContact.edges[(edgeA.prevKey & 1)];
                prevEdge.nextKey = edgeA.nextKey;
            }

            if (edgeA.nextKey != B3_NULL_INDEX)
            {
                B3Contact nextContact = b3Array_Get(ref world.contacts, (edgeA.nextKey >> 1));
                ref B3ContactEdge nextEdge = ref nextContact.edges[(edgeA.nextKey & 1)];
                nextEdge.prevKey = edgeA.prevKey;
            }

            int contactId = contact.contactId;

            int edgeKeyA = (contactId << 1) | 0;
            if (bodyA.headContactKey == edgeKeyA)
            {
                bodyA.headContactKey = edgeA.nextKey;
            }

            bodyA.contactCount -= 1;

            // Remove from body B
            if (edgeB.prevKey != B3_NULL_INDEX)
            {
                B3Contact prevContact = b3Array_Get(ref world.contacts, (edgeB.prevKey >> 1));
                ref B3ContactEdge prevEdge = ref prevContact.edges[(edgeB.prevKey & 1)];
                prevEdge.nextKey = edgeB.nextKey;
            }

            if (edgeB.nextKey != B3_NULL_INDEX)
            {
                B3Contact nextContact = b3Array_Get(ref world.contacts, (edgeB.nextKey >> 1));
                ref B3ContactEdge nextEdge = ref nextContact.edges[(edgeB.nextKey & 1)];
                nextEdge.prevKey = edgeB.prevKey;
            }

            int edgeKeyB = (contactId << 1) | 1;
            if (bodyB.headContactKey == edgeKeyB)
            {
                bodyB.headContactKey = edgeB.nextKey;
            }

            bodyB.contactCount -= 1;

            if ((contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0)
            {
                b3Array_Destroy(ref contact.meshContact.triangleCache);
            }

            // Remove contact from the array that owns it
            if (contact.islandId != B3_NULL_INDEX)
            {
                b3UnlinkContact(world, contact);
            }

            if (contact.colorIndex != B3_NULL_INDEX)
            {
                // contact is an active constraint
                B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);
                bool meshContact = (contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0;
                b3RemoveContactFromGraph(world, bodyIdA, bodyIdB, contact.colorIndex, contact.localIndex, meshContact);
            }
            else
            {
                // contact is non-touching or is sleeping or is a sensor
                B3_ASSERT(contact.setIndex != (int)B3SetType.b3_awakeSet || (contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) == 0);
                B3SolverSet set = b3GetSolverSet(world, contact.setIndex);

                int localIndex = contact.localIndex;
                int movedIndex = b3Array_RemoveSwap(ref set.contactIndices, localIndex);
                if (movedIndex != B3_NULL_INDEX)
                {
                    int movedContactIndex = set.contactIndices.data[localIndex];
                    B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactIndex);
                    movedContact.localIndex = localIndex;
                }
            }

            // Free contact and id (preserve generation)
            contact.contactId = B3_NULL_INDEX;
            contact.setIndex = B3_NULL_INDEX;
            contact.colorIndex = B3_NULL_INDEX;
            contact.localIndex = B3_NULL_INDEX;
            b3FreeId(ref world.contactIdPool, contactId);

            if (wakeBodies && touching)
            {
                b3WakeBody(world, bodyA);
                b3WakeBody(world, bodyB);
            }
        }

        public static bool b3ComputeConvexManifold(B3World world, int workerIndex, B3Contact contact, B3Shape shapeA,
            in B3WorldTransform xfA, B3Shape shapeB, in B3WorldTransform xfB, B3Arena parentArena)
        {
            // Local copy so the allocations are released on return
            B3Arena arena = parentArena.Clone();

            B3ShapeType typeA = shapeA.type;
            B3ShapeType typeB = shapeB.type;

            ref B3ContactCache cache = ref contact.convexContact.cache;

            int pointCapacity = B3_MAX_MANIFOLD_POINTS;
            B3LocalManifoldPoint[] pointBuffer = b3Bump<B3LocalManifoldPoint>(arena, pointCapacity);

            B3LocalManifold geomManifold = default;
            geomManifold.points = pointBuffer;

            B3Transform transformBtoA = b3InvMulWorldTransforms(xfA, xfB);

            if (typeA == B3ShapeType.b3_sphereShape)
            {
                B3_ASSERT(typeB == B3ShapeType.b3_sphereShape);
                b3CollideSpheres(ref geomManifold, pointCapacity, shapeA.us.sphere, shapeB.us.sphere, transformBtoA);
            }
            else if (typeA == B3ShapeType.b3_capsuleShape)
            {
                if (typeB == B3ShapeType.b3_sphereShape)
                {
                    b3CollideCapsuleAndSphere(ref geomManifold, pointCapacity, shapeA.us.capsule, shapeB.us.sphere, transformBtoA);
                }
                else
                {
                    B3_ASSERT(typeB == B3ShapeType.b3_capsuleShape);
                    b3CollideCapsules(ref geomManifold, pointCapacity, shapeA.us.capsule, shapeB.us.capsule, transformBtoA);
                }
            }
            else
            {
                B3_ASSERT(typeA == B3ShapeType.b3_hullShape);

                if (typeB == B3ShapeType.b3_sphereShape)
                {
                    b3CollideHullAndSphere(ref geomManifold, pointCapacity, shapeA.us.hull, shapeB.us.sphere, transformBtoA, ref cache.simplexCache);
                }
                else if (typeB == B3ShapeType.b3_capsuleShape)
                {
                    b3CollideHullAndCapsule(ref geomManifold, pointCapacity, shapeA.us.hull, shapeB.us.capsule, transformBtoA, ref cache.simplexCache);
                }
                else
                {
                    B3_ASSERT(typeB == B3ShapeType.b3_hullShape);
                    b3CollideHullsAtWidth(ref geomManifold, pointCapacity, shapeA.us.hull, shapeB.us.hull, transformBtoA, ref cache.satCache, world.simdWidth);
                    world.taskContexts.data[workerIndex].satCallCount += 1;
                    world.taskContexts.data[workerIndex].satCacheHitCount += cache.satCache.hit;
                }
            }

            if (geomManifold.pointCount == 0)
            {
                // Avoid the call in the common case of no manifold. This path is hot for non-touching contacts.
                if (contact.manifoldCount > 0)
                {
                    b3ResizeContactManifolds(world, contact, 0);
                }
                return false;
            }

            B3FixedArray4<B3ManifoldPoint> oldPoints = default;
            int oldCount = 0;

            B3_ASSERT(contact.manifoldCount <= 1);
            if (contact.manifoldCount == 0)
            {
                b3ResizeContactManifolds(world, contact, 1);
            }
            else
            {
                ref readonly B3Manifold oldManifold = ref contact.manifolds[0];
                oldCount = oldManifold.pointCount;
                b3MemCpy<B3ManifoldPoint>(oldPoints, oldManifold.points, oldCount);
            }

            ref B3Manifold manifold = ref contact.manifolds[0];
            B3_ASSERT(0 < geomManifold.pointCount && geomManifold.pointCount <= B3_MAX_MANIFOLD_POINTS);
            manifold.pointCount = geomManifold.pointCount;

            B3Matrix3 matrixA = b3MakeMatrixFromQuat(xfA.q);
            manifold.normal = b3MulMV(matrixA, geomManifold.normal);

            // Store point data in contact
            for (int i = 0; i < geomManifold.pointCount; ++i)
            {
                ref readonly B3LocalManifoldPoint source = ref geomManifold.points[i];
                ref B3ManifoldPoint target = ref manifold.points[i];

                // Contact points are computed in frame A
                target.anchorA = b3MulMV(matrixA, source.point);
                target.anchorB = b3Add(target.anchorA, b3SubPos(xfA.p, xfB.p));
                target.separation = source.separation;
                target.featureId = b3MakeFeatureId(source.pair);
                target.triangleIndex = B3_NULL_INDEX;
                target.triangleFeature = (byte)B3TriangleFeature.b3_featureNone;
                target.meshFlags = 0;
                target.normalVelocity = 0.0f;
            }

            // Copy impulses from old points
            for (int i = 0; i < geomManifold.pointCount; ++i)
            {
                ref B3ManifoldPoint pt2 = ref manifold.points[i];
                pt2.totalNormalImpulse = 0.0f;
                pt2.persisted = false;

                for (int j = 0; j < oldCount; ++j)
                {
                    ref B3ManifoldPoint pt1 = ref oldPoints[j];

                    if (pt2.featureId == pt1.featureId)
                    {
                        pt2.normalImpulse = pt1.normalImpulse;
                        pt2.persisted = true;

                        // claimed
                        pt1.featureId = uint.MaxValue;

                        break;
                    }
                }

                if (pt2.persisted == false)
                {
                    pt2.normalImpulse = 0.0f;
                }
            }

            return true;
        }

        public static bool b3UpdateConvexContact(B3World world, int workerIndex, B3Contact contact, B3Shape shapeA,
            in B3WorldTransform xfA, B3Shape shapeB, in B3WorldTransform xfB, bool flip, B3Arena arena)
        {
            // Compute new manifold
            bool touching = b3ComputeConvexManifold(world, workerIndex, contact, shapeA, xfA, shapeB, xfB, arena);

            if (touching == false)
            {
                B3_ASSERT(contact.manifolds == null && contact.manifoldCount == 0);
                return false;
            }

            B3_ASSERT(contact.manifoldCount == 1);

            if (flip)
            {
                // Not flipping the feature ids because they just need to match and flipping is consistent.
                ref B3Manifold manifold = ref contact.manifolds[0];
                manifold.normal = b3Neg(manifold.normal);
                int pointCount = manifold.pointCount;
                for (int i = 0; i < pointCount; ++i)
                {
                    ref B3ManifoldPoint mp = ref manifold.points[i];
                    (mp.anchorA, mp.anchorB) = (mp.anchorB, mp.anchorA);
                }
            }

            ref readonly B3SurfaceMaterial materialA = ref b3GetShapeMaterials(shapeA)[0];
            ref readonly B3SurfaceMaterial materialB = ref b3GetShapeMaterials(shapeB)[0];

            // Keep these updated in case the values on the shapes are modified
            contact.friction = world.frictionCallback(materialA.friction, materialA.userMaterialId, materialB.friction, materialB.userMaterialId);
            contact.restitution = world.restitutionCallback(materialA.restitution, materialA.userMaterialId, materialB.restitution, materialB.userMaterialId);

            if (materialA.rollingResistance > 0.0f || materialB.rollingResistance > 0.0f)
            {
                B3ShapeType typeA = shapeA.type;
                B3ShapeType typeB = shapeB.type;

                float radiusA = 0.0f;
                if (typeA == B3ShapeType.b3_sphereShape)
                {
                    radiusA = shapeA.us.sphere.radius;
                }
                else if (typeA == B3ShapeType.b3_capsuleShape)
                {
                    radiusA = shapeA.us.capsule.radius;
                }
                else if (typeA == B3ShapeType.b3_hullShape)
                {
                    radiusA = 0.25f * shapeA.us.hull.innerRadius;
                }

                float radiusB = 0.0f;
                if (typeB == B3ShapeType.b3_sphereShape)
                {
                    radiusB = shapeB.us.sphere.radius;
                }
                else if (typeB == B3ShapeType.b3_capsuleShape)
                {
                    radiusB = shapeB.us.capsule.radius;
                }
                else if (typeB == B3ShapeType.b3_hullShape)
                {
                    radiusB = 0.25f * shapeB.us.hull.innerRadius;
                }

                float maxRadius = b3MaxFloat(radiusA, radiusB);
                contact.rollingResistance = b3MaxFloat(materialA.rollingResistance, materialB.rollingResistance) * maxRadius;
            }
            else
            {
                contact.rollingResistance = 0.0f;
            }

            Vector3 tangentVelocityA = b3RotateVector(xfA.q, materialA.tangentVelocity);
            Vector3 tangentVelocityB = b3RotateVector(xfB.q, materialB.tangentVelocity);
            contact.tangentVelocity = b3Sub(tangentVelocityA, tangentVelocityB);

            if (world.preSolveFcn != null && (contact.flags & (uint)B3ContactFlags.b3_simEnablePreSolveEvents) != 0)
            {
                B3ShapeId shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = world.worldId, generation = shapeA.generation };
                B3ShapeId shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = world.worldId, generation = shapeB.generation };

                // this call assumes thread safety
                ref readonly B3Manifold manifold = ref contact.manifolds[0];
                B3Pos point = b3OffsetPos(xfA.p, manifold.points[0].anchorA);
                Vector3 normal = manifold.normal;
                touching = world.preSolveFcn(shapeIdA, shapeIdB, point, normal, world.preSolveContext);
                if (touching == false)
                {
                    // disable contact
                    b3ResizeContactManifolds(world, contact, 0);

                    // Invalidate recycling cache.
                    contact.flags &= ~(uint)B3ContactFlags.b3_relativeTransformValid;
                    return false;
                }
            }

            if ((shapeA.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0 || (shapeB.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0)
            {
                contact.flags |= (uint)B3ContactFlags.b3_simEnableHitEvent;
            }
            else
            {
                contact.flags &= ~(uint)B3ContactFlags.b3_simEnableHitEvent;
            }

            return true;
        }

        /// <summary>
        /// Update the contact manifold and touching status.
        /// Note: do not assume the shape AABBs are overlapping or are valid.
        /// The transforms and the arena are passed by pointer through the narrow phase. Passing these 24-28 byte structs by
        /// value puts them on the stack and the compiler's piecewise copy caused store forwarding stalls. Pass the
        /// caller's pointers down rather than pointers to recently written locals.
        /// </summary>
        public static bool b3UpdateContact(B3World world, int workerIndex, B3Contact contact, B3Shape shapeA, Vector3 localCenterA,
            in B3WorldTransform transformA, B3Shape shapeB, Vector3 localCenterB, in B3WorldTransform transformB, bool isFast,
            B3Arena arena)
        {
            B3WorldTransform xfA = transformA;
            B3WorldTransform xfB = transformB;

            bool touching = false;

            B3_ASSERT(shapeB.type != B3ShapeType.b3_compoundShape);

            if (shapeA.type == B3ShapeType.b3_compoundShape)
            {
                int childIndex = contact.childIndex;
                B3ChildShape child = b3GetCompoundChild(shapeA.us.compound, childIndex);

                // Temporary child shape to match existing function signatures
                B3Shape childShapeA = new B3Shape();
                childShapeA.CopyFrom(shapeA);

                childShapeA.type = child.type;

                // Handle child material for non-meshes.
                if (child.type != B3ShapeType.b3_meshShape)
                {
                    B3_ASSERT(0 <= child.materialIndices[0] && child.materialIndices[0] < shapeA.materialCount);
                    ReadOnlySpan<B3SurfaceMaterial> parentMaterials = b3GetShapeMaterials(shapeA);
                    childShapeA.material = parentMaterials[child.materialIndices[0]];
                    childShapeA.materials = null;
                    childShapeA.materialCount = 1;
                }

                if (child.type == B3ShapeType.b3_capsuleShape)
                {
                    childShapeA.us.capsule = child.capsule;
                    if (shapeB.type == B3ShapeType.b3_hullShape)
                    {
                        // Flip
                        bool flip = true;
                        touching = b3UpdateConvexContact(world, workerIndex, contact, shapeB, transformB, childShapeA, transformA, flip, arena);
                    }
                    else
                    {
                        bool flip = false;
                        touching = b3UpdateConvexContact(world, workerIndex, contact, childShapeA, transformA, shapeB, transformB, flip, arena);
                    }
                }
                else if (child.type == B3ShapeType.b3_hullShape)
                {
                    childShapeA.us.hull = child.hull;
                    B3WorldTransform xfChild = b3MulWorldTransforms(xfA, child.transform);
                    bool flip = false;
                    touching = b3UpdateConvexContact(world, workerIndex, contact, childShapeA, xfChild, shapeB, transformB, flip, arena);
                }
                else if (child.type == B3ShapeType.b3_meshShape)
                {
                    childShapeA.us.mesh = child.mesh;
                    B3WorldTransform xfChild = b3MulWorldTransforms(xfA, child.transform);

                    touching = b3ComputeMeshManifolds(world, workerIndex, contact, childShapeA, child.materialIndices, xfChild, shapeB, transformB, isFast, arena);

                    if (touching && ((shapeA.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0 || (shapeB.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0))
                    {
                        contact.flags |= (uint)B3ContactFlags.b3_simEnableHitEvent;
                    }
                    else
                    {
                        contact.flags &= ~(uint)B3ContactFlags.b3_simEnableHitEvent;
                    }

                    B3_ASSERT((touching == true && contact.manifoldCount > 0) || (touching == false && contact.manifoldCount == 0));
                }
                else
                {
                    B3_ASSERT(child.type == B3ShapeType.b3_sphereShape);

                    childShapeA.us.sphere = child.sphere;
                    if (shapeB.type == B3ShapeType.b3_capsuleShape || shapeB.type == B3ShapeType.b3_hullShape)
                    {
                        // Flip
                        bool flip = true;
                        touching = b3UpdateConvexContact(world, workerIndex, contact, shapeB, transformB, childShapeA, transformA, flip, arena);
                    }
                    else
                    {
                        bool flip = false;
                        touching = b3UpdateConvexContact(world, workerIndex, contact, childShapeA, transformA, shapeB, transformB, flip, arena);
                    }
                }

                // The anchor is relative to the child origin but oriented in world space.
                // Offset the anchor to be relative to the compound origin.
                int manifoldCount = contact.manifoldCount;
                Span<B3Manifold> manifolds = contact.manifolds;
                Vector3 offset = b3RotateVector(xfA.q, child.transform.p);
                for (int i = 0; i < manifoldCount; ++i)
                {
                    ref B3Manifold manifold = ref manifolds[i];
                    int pointCount = manifold.pointCount;
                    for (int j = 0; j < pointCount; ++j)
                    {
                        ref B3ManifoldPoint mp = ref manifold.points[j];
                        mp.anchorA = b3Add(mp.anchorA, offset);
                    }
                }
            }
            else if (shapeA.type == B3ShapeType.b3_meshShape || shapeA.type == B3ShapeType.b3_heightShape)
            {
                // Does this contact touch a mesh or height-field?

                // Compute mesh manifolds
                touching = b3ComputeMeshManifolds(world, workerIndex, contact, shapeA, default, transformA, shapeB, transformB, isFast, arena);

                if (touching && ((shapeA.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0 || (shapeB.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0))
                {
                    contact.flags |= (uint)B3ContactFlags.b3_simEnableHitEvent;
                }
                else
                {
                    contact.flags &= ~(uint)B3ContactFlags.b3_simEnableHitEvent;
                }

                B3_ASSERT((touching == true && contact.manifoldCount > 0) || (touching == false && contact.manifoldCount == 0));
            }
            else
            {
                // Convex-vs-convex
                bool flip = false;
                touching = b3UpdateConvexContact(world, workerIndex, contact, shapeA, transformA, shapeB, transformB, flip, arena);
            }

            if (touching)
            {
                Vector3 centerA = b3RotateVector(xfA.q, localCenterA);
                Vector3 centerB = b3RotateVector(xfB.q, localCenterB);

                // Adjust anchors to be relative to center of mass
                Span<B3Manifold> manifolds = contact.manifolds;
                for (int i = 0; i < contact.manifoldCount; ++i)
                {
                    ref B3Manifold manifold = ref manifolds[i];
                    for (int j = 0; j < manifold.pointCount; ++j)
                    {
                        ref B3ManifoldPoint mp = ref manifold.points[j];
                        mp.anchorA = b3Sub(mp.anchorA, centerA);
                        mp.anchorB = b3Sub(mp.anchorB, centerB);
                    }
                }

                contact.flags |= (uint)B3ContactFlags.b3_simTouchingFlag;
            }
            else
            {
                contact.flags &= ~(uint)B3ContactFlags.b3_simTouchingFlag;
            }

            return touching;
        }
    }
}
