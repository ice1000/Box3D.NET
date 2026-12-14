// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3BroadPhases;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Islands;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3NameCaches;
using static Box3D.NET.B3Sensors;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SolverSets;
using static Box3D.NET.B3Solvers;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3Bodies
    {
        /// <summary>
        /// Identity body state, notice the deltaRotation is identity
        /// </summary>
        public static readonly B3BodyState b3_identityBodyState = new B3BodyState
        {
            linearVelocity = Vector3.Zero,
            padding1 = 0.0f,
            angularVelocity = Vector3.Zero,
            padding2 = 0.0f,
            deltaPosition = Vector3.Zero,
            deltaRotation = new B3Quat { v = Vector3.Zero, s = 1.0f },
        };

        /// <summary>
        /// Encode the body sim index for storage in the contact.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3EncodeBodySimIndex(B3Body body)
        {
            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                return body.localIndex;
            }

            if (body.setIndex == (int)B3SetType.b3_staticSet)
            {
                return -(body.localIndex + 2);
            }

            return B3_NULL_INDEX;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsStaticSimIndex(int encodedBodySimIndex)
        {
            return encodedBodySimIndex < B3_NULL_INDEX;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3DecodeAwakeIndex(int encodedBodySimIndex)
        {
            return encodedBodySimIndex >= 0 ? encodedBodySimIndex : B3_NULL_INDEX;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3SleepBodySimIndex(int encodedBodySimIndex)
        {
            return encodedBodySimIndex >= 0 ? B3_NULL_INDEX : encodedBodySimIndex;
        }

        /// <summary>
        /// Make a sweep relative to a base position to keep TOI in float precision far from the origin.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Sweep b3MakeRelativeSweep(in B3BodySim bodySim, B3Pos @base)
        {
            B3Sweep s = default;
            s.c1 = b3SubPos(bodySim.center0, @base);
            s.c2 = b3SubPos(bodySim.center, @base);
            s.q1 = bodySim.rotation0;
            s.q2 = bodySim.transform.q;
            s.localCenter = bodySim.localCenter;
            return s;
        }

        /// <summary>
        /// Get a validated body from a world using an id.
        /// </summary>
        public static B3Body b3GetBodyFullId(B3World world, B3BodyId bodyId)
        {
            B3_ASSERT(b3Body_IsValid(bodyId));

            // id index starts at one so that zero can represent null
            // id index starts at one so that zero can represent null
            return b3Array_Get(ref world.bodies, (bodyId.index1 - 1));
        }

        public static B3WorldTransform b3GetBodyTransformQuick(B3World world, B3Body body)
        {
            B3SolverSet set = b3GetSolverSet(world, body.setIndex);
            ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, body.localIndex);
            return bodySim.transform;
        }

        public static B3WorldTransform b3GetBodyTransform(B3World world, int bodyId)
        {
            B3Body body = b3Array_Get(ref world.bodies, bodyId);
            return b3GetBodyTransformQuick(world, body);
        }

        /// <summary>
        /// Create a b3BodyId from a raw id.
        /// </summary>
        public static B3BodyId b3MakeBodyId(B3World world, int bodyId)
        {
            B3Body body = b3Array_Get(ref world.bodies, bodyId);
            return new B3BodyId { index1 = bodyId + 1, world0 = world.worldId, generation = body.generation };
        }

        public static ref B3BodySim b3GetBodySim(B3World world, B3Body body)
        {
            B3SolverSet set = b3GetSolverSet(world, body.setIndex);
            ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, body.localIndex);
            return ref bodySim;
        }

        public static ref B3BodyState b3GetBodyState(B3World world, B3Body body)
        {
            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
                return ref b3Array_Get(ref set.bodyStates, body.localIndex);
            }

            return ref Unsafe.NullRef<B3BodyState>();
        }

        public static void b3RefreshBodyContactIndices(B3World world, B3Body body)
        {
            int encodedBodySimIndex = b3EncodeBodySimIndex(body);

            int contactKey = body.headContactKey;
            while (contactKey != B3_NULL_INDEX)
            {
                int edgeIndex = contactKey & 1;
                int contactId = contactKey >> 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                contactKey = contact.edges[edgeIndex].nextKey;

                if (edgeIndex == 0)
                {
                    contact.encodedBodySimA = encodedBodySimIndex;
                }
                else
                {
                    contact.encodedBodySimB = encodedBodySimIndex;
                }
            }
        }

        public static void b3SyncBodyFlags(B3World world, B3Body body)
        {
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);

            // Preserve the sim only flags: fast for contact recycling, time of impact for debug draw.
            bodySim.flags = (bodySim.flags & (uint)((int)B3BodyFlags.b3_isFast | (int)B3BodyFlags.b3_hadTimeOfImpact)) | (body.flags & ~(uint)B3BodyFlags.b3_bodyTransientFlags);

            ref B3BodyState bodyState = ref b3GetBodyState(world, body);
            if (!Unsafe.IsNullRef(ref bodyState))
            {
                bodyState.flags = body.flags & ~(uint)B3BodyFlags.b3_bodyTransientFlags;
            }
        }

        public static void b3CreateIslandForBody(B3World world, int setIndex, B3Body body)
        {
            B3_ASSERT(body.islandId == B3_NULL_INDEX);
            B3_ASSERT(setIndex != (int)B3SetType.b3_disabledSet);

            B3Island island = b3CreateIsland(world, setIndex);
            b3Array_Push(ref island.bodies, body.id);
            body.islandId = island.islandId;
            body.islandIndex = 0;

            b3ValidateIsland(world, island.islandId);
        }

        public static void b3RemoveBodyFromIsland(B3World world, B3Body body)
        {
            if (body.islandId == B3_NULL_INDEX)
            {
                B3_ASSERT(body.islandIndex == B3_NULL_INDEX);
                return;
            }

            int islandId = body.islandId;
            B3Island island = b3Array_Get(ref world.islands, islandId);
            {
                int localIndex = body.islandIndex;
                int movedBodyId = island.bodies.data[island.bodies.count - 1];
                island.bodies.data[localIndex] = movedBodyId;
                B3_VALIDATE(world.bodies.data[movedBodyId].islandIndex == island.bodies.count - 1);
                world.bodies.data[movedBodyId].islandIndex = localIndex;
                island.bodies.count -= 1;
            }

            if (island.bodies.count == 0)
            {
                // Destroy empty island
                B3_ASSERT(island.contacts.count == 0);
                B3_ASSERT(island.joints.count == 0);

                // Free the island
                b3DestroyIsland(world, island.islandId);
            }
            else
            {
                b3ValidateIsland(world, islandId);
            }

            body.islandId = B3_NULL_INDEX;
            body.islandIndex = B3_NULL_INDEX;
        }

        public static void b3DestroyBodyContacts(B3World world, B3Body body, bool wakeBodies)
        {
            // Destroy the attached contacts
            int edgeKey = body.headContactKey;
            while (edgeKey != B3_NULL_INDEX)
            {
                int contactId = edgeKey >> 1;
                int edgeIndex = edgeKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                edgeKey = contact.edges[edgeIndex].nextKey;
                b3DestroyContact(world, contact, wakeBodies);
            }

            b3ValidateSolverSets(world);
        }

        /// <summary>
        /// Create a rigid body given a definition. No reference to the definition is retained. So you can
        /// create the definition on the stack and pass it as a pointer.
        /// @code{.c}
        /// b3BodyDef bodyDef = b3DefaultBodyDef();
        /// b3BodyId myBodyId = b3CreateBody(myWorldId, &amp;bodyDef);
        /// @endcode
        /// @warning This function is locked during callbacks.
        /// </summary>
        public static B3BodyId b3CreateBody(B3WorldId worldId, in B3BodyDef def)
        {
            B3_ASSERT(def.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidPosition(def.position)) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidQuat(def.rotation)) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.linearVelocity)) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.angularVelocity)) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.linearDamping) && def.linearDamping >= 0.0f) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.angularDamping) && def.angularDamping >= 0.0f) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.sleepThreshold) && def.sleepThreshold >= 0.0f) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.safetyFactor) && def.safetyFactor >= 0.0f) == false)
            {
                return b3_nullBodyId;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.gravityScale)) == false)
            {
                return b3_nullBodyId;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);

            if (world == null)
            {
                return b3_nullBodyId;
            }

            world.locked = true;

            bool isAwake = (def.isAwake || def.enableSleep == false) && def.isEnabled;

            // determine the solver set
            int setId = 0;
            if (def.isEnabled == false)
            {
                // any body type can be disabled
                setId = (int)B3SetType.b3_disabledSet;
            }
            else if (def.type == B3BodyType.b3_staticBody)
            {
                setId = (int)B3SetType.b3_staticSet;
            }
            else if (isAwake == true)
            {
                setId = (int)B3SetType.b3_awakeSet;
            }
            else
            {
                // new set for a sleeping body in its own island
                setId = b3AllocId(ref world.solverSetIdPool);
                if (setId == b3GetSolverSetCount(world))
                {
                    // Create a zero initialized solver set. All sub-arrays are also zero initialized.
                    b3Array_Push(ref world.sleepingSets, new B3SolverSet());
                }
                else
                {
                    B3_ASSERT(b3GetSolverSet(world, setId).setIndex == B3_NULL_INDEX);
                }

                b3GetSolverSet(world, setId).setIndex = setId;
            }

            B3_ASSERT(0 <= setId && setId < b3GetSolverSetCount(world));

            int bodyId = b3AllocId(ref world.bodyIdPool);

            B3SolverSet set = b3GetSolverSet(world, setId);
            ref B3BodySim bodySim = ref b3Array_Emplace(ref set.bodySims);
            bodySim = new B3BodySim();
            bodySim.transform.p = def.position;
            bodySim.transform.q = def.rotation;
            bodySim.center = def.position;
            bodySim.rotation0 = bodySim.transform.q;
            bodySim.center0 = bodySim.center;
            bodySim.localCenter = b3Vec3_zero;
            bodySim.force = b3Vec3_zero;
            bodySim.torque = b3Vec3_zero;
            bodySim.invMass = 0.0f;
            bodySim.inertia = b3Mat3_zero;
            bodySim.invInertiaLocal = b3Mat3_zero;
            bodySim.minExtent = B3_HUGE;
            bodySim.maxExtent = b3Vec3_zero;
            bodySim.linearDamping = def.linearDamping;
            bodySim.angularDamping = def.angularDamping;
            bodySim.gravityScale = def.gravityScale;
            bodySim.bodyId = bodyId;
            bodySim.flags = (uint)(def.fixedRotation ? (int)B3BodyFlags.b3_fixedRotation : 0);
            bodySim.flags |= (uint)(def.isBullet ? (int)B3BodyFlags.b3_isBullet : 0);
            bodySim.flags |= (uint)(def.allowFastRotation ? (int)B3BodyFlags.b3_allowFastRotation : 0);
            bodySim.flags |= (uint)(def.type == B3BodyType.b3_dynamicBody ? (int)B3BodyFlags.b3_dynamicFlag : 0);
            bodySim.flags |= (uint)(def.enableSleep ? (int)B3BodyFlags.b3_enableSleep : 0);
            bodySim.flags |= (uint)(def.enableContactRecycling ? (int)B3BodyFlags.b3_enableContactRecycling : 0);

            if (setId == (int)B3SetType.b3_awakeSet)
            {
                ref B3BodyState bodyState = ref b3Array_Emplace(ref set.bodyStates);

                bodyState = new B3BodyState();
                bodyState.linearVelocity = def.linearVelocity;
                bodyState.angularVelocity = def.fixedRotation ? b3Vec3_zero : def.angularVelocity;
                bodyState.deltaRotation = b3Quat_identity;
                bodyState.flags = bodySim.flags;
            }

            if (bodyId == world.bodies.count)
            {
                b3Array_Push(ref world.bodies, new B3Body());
            }
            else
            {
                B3_ASSERT(world.bodies.data[bodyId].id == B3_NULL_INDEX);
            }

            B3Body body = b3Array_Get(ref world.bodies, bodyId);
            body.userData = def.userData;
            body.setIndex = setId;
            body.localIndex = set.bodySims.count - 1;
            body.generation += 1;
            body.headShapeId = B3_NULL_INDEX;
            body.shapeCount = 0;
            body.headChainId = B3_NULL_INDEX;
            body.headContactKey = B3_NULL_INDEX;
            body.contactCount = 0;
            body.headJointKey = B3_NULL_INDEX;
            body.jointCount = 0;
            body.islandId = B3_NULL_INDEX;
            body.islandIndex = B3_NULL_INDEX;
            body.bodyMoveIndex = B3_NULL_INDEX;
            body.id = bodyId;
            body.sleepThreshold = def.sleepThreshold;
            body.sleepTime = 0.0f;
            body.sleepVelocity = 0.0f;
            body.safetyFactor = def.safetyFactor;
            body.mass = 0.0f;
            body.nameId = b3AddName(world.names, def.name);
            body.type = def.type;
            body.flags = bodySim.flags;

            // dynamic and kinematic bodies that are enabled need a island
            if (setId >= (int)B3SetType.b3_awakeSet)
            {
                b3CreateIslandForBody(world, setId, body);
            }

            b3ValidateSolverSets(world);

            B3BodyId id = new B3BodyId { index1 = bodyId + 1, world0 = world.worldId, generation = body.generation };

            world.locked = false;


            return id;
        }

        public static bool b3IsBodyAwake(B3World world, B3Body body)
        {
            return body.setIndex == (int)B3SetType.b3_awakeSet;
        }

        /// <summary>
        /// careful calling this because it can invalidate body, state, joint, and contact pointers
        /// </summary>
        public static bool b3WakeBody(B3World world, B3Body body)
        {
            if (body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeSolverSet(world, body.setIndex);
                b3ValidateSolverSets(world);
                return true;
            }

            return false;
        }

        public static bool b3WakeBodyWithLock(B3World world, B3Body body)
        {
            B3_ASSERT(world.locked == false);
            world.locked = true;
            bool woke = b3WakeBody(world, body);
            world.locked = false;
            return woke;
        }

        /// <summary>
        /// Destroy a rigid body given an id. This destroys all shapes and joints attached to the body.
        /// Do not keep references to the associated shapes and joints.
        /// </summary>
        public static void b3DestroyBody(B3BodyId bodyId)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Body body = b3GetBodyFullId(world, bodyId);

            // Wake bodies attached to this body, even if this body is static.
            bool wakeBodies = true;

            // Destroy the attached joints
            int edgeKey = body.headJointKey;
            while (edgeKey != B3_NULL_INDEX)
            {
                int jointId = edgeKey >> 1;
                int edgeIndex = edgeKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);
                edgeKey = joint.edges[edgeIndex].nextKey;

                // Careful because this modifies the list being traversed
                b3DestroyJointInternal(world, joint, wakeBodies);
            }

            // Destroy all contacts attached to this body.
            b3DestroyBodyContacts(world, body, wakeBodies);

            // Destroy the attached shapes and their broad-phase proxies.
            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

                if (shape.type == B3ShapeType.b3_compoundShape)
                {
                    B3_ASSERT(world.compoundShapeCount > 0);
                    world.compoundShapeCount -= 1;
                }

                if (shape.sensorIndex != B3_NULL_INDEX)
                {
                    b3DestroySensor(world, shape);
                }

                b3DestroyShapeProxy(shape, world.broadPhase);

                b3DestroyShapeAllocations(world, shape);

                // Return shape to free list.
                b3FreeId(ref world.shapeIdPool, shapeId);
                shape.id = B3_NULL_INDEX;

                shapeId = shape.nextShapeId;
            }

            b3RemoveBodyFromIsland(world, body);

            // Remove body sim from solver set that owns it
            B3SolverSet set = b3GetSolverSet(world, body.setIndex);
            int movedIndex = b3Array_RemoveSwap(ref set.bodySims, body.localIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                // Fix moved body index
                ref B3BodySim movedSim = ref set.bodySims.data[body.localIndex];
                int movedId = movedSim.bodyId;
                B3Body movedBody = b3Array_Get(ref world.bodies, movedId);
                B3_ASSERT(movedBody.localIndex == movedIndex);
                movedBody.localIndex = body.localIndex;
                b3RefreshBodyContactIndices(world, movedBody);
            }

            // Remove body state from awake set
            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                int result = b3Array_RemoveSwap(ref set.bodyStates, body.localIndex);
                B3_ASSERT(result == movedIndex);
            }
            else if (set.setIndex >= (int)B3SetType.b3_firstSleepingSet && set.bodySims.count == 0)
            {
                // Remove solver set if it's now an orphan.
                b3DestroySolverSet(world, set.setIndex);
            }

            // Free body and id (preserve body revision)
            b3FreeId(ref world.bodyIdPool, body.id);

            body.setIndex = B3_NULL_INDEX;
            body.localIndex = B3_NULL_INDEX;
            body.id = B3_NULL_INDEX;

            b3ValidateSolverSets(world);

            world.locked = false;
        }

        /// <summary>
        /// Get the maximum capacity required for retrieving all the touching contacts on a body
        /// </summary>
        public static int b3Body_GetContactCapacity(B3BodyId bodyId)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return 0;
            }

            B3Body body = b3GetBodyFullId(world, bodyId);

            // Conservative and fast
            return body.contactCount;
        }

        /// <summary>
        /// Get the touching contact data for a body
        /// </summary>
        public static int b3Body_GetContactData(B3BodyId bodyId, Span<B3ContactData> contactData, int capacity)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return 0;
            }

            B3Body body = b3GetBodyFullId(world, bodyId);

            int contactKey = body.headContactKey;
            int index = 0;
            while (contactKey != B3_NULL_INDEX && index < capacity)
            {
                int contactId = contactKey >> 1;
                int edgeIndex = contactKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);

                // Is contact touching?
                if ((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0)
                {
                    B3Shape shapeA = b3Array_Get(ref world.shapes, contact.shapeIdA);
                    B3Shape shapeB = b3Array_Get(ref world.shapes, contact.shapeIdB);

                    contactData[index].contactId = new B3ContactId { index1 = contact.contactId + 1, world0 = bodyId.world0, generation = contact.generation };
                    contactData[index].shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = bodyId.world0, generation = shapeA.generation };
                    contactData[index].shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = bodyId.world0, generation = shapeB.generation };
                    contactData[index].manifolds = contact.manifolds;
                    contactData[index].manifoldCount = contact.manifoldCount;
                    index += 1;
                }

                contactKey = contact.edges[edgeIndex].nextKey;
            }

            B3_ASSERT(index <= capacity);

            return index;
        }

        /// <summary>
        /// Get the current world AABB that contains all the attached shapes. Note that this may not
        /// encompass the body origin. If there are no shapes attached then the returned AABB is empty and
        /// centered on the body origin.
        /// </summary>
        public static B3AABB b3Body_ComputeAABB(B3BodyId bodyId)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return new B3AABB();
            }

            B3Body body = b3GetBodyFullId(world, bodyId);
            if (body.headShapeId == B3_NULL_INDEX)
            {
                B3WorldTransform transform = b3GetBodyTransform(world, body.id);
                Vector3 p = b3ToVec3(transform.p);
                return new B3AABB { lowerBound = p, upperBound = p };
            }

            B3Shape shape = b3Array_Get(ref world.shapes, body.headShapeId);
            B3AABB aabb = shape.aabb;
            while (shape.nextShapeId != B3_NULL_INDEX)
            {
                shape = b3Array_Get(ref world.shapes, shape.nextShapeId);
                aabb = b3AABB_Union(aabb, shape.aabb);
            }

            return aabb;
        }

        /// <summary>
        /// Get the closest point on a body to a world target.
        /// </summary>
        public static float b3Body_GetClosestPoint(B3BodyId bodyId, ref Vector3 result, Vector3 target)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                result = Vector3.Zero;
                return 0.0f;
            }

            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform worldTransform = b3GetBodyTransform(world, body.id);
            B3Transform transform = b3ToRelativeTransform(worldTransform, b3Pos_zero);

            float closestDistance = float.MaxValue;
            Vector3 closestPoint = transform.p;

            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in target), 1, 0.0f);

            // Target rides in frame A at the origin, so the relative pose of the shape in A is the body transform
            input.transform = transform;
            input.useRadii = false;

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                B3ShapeType type = shape.type;
                if (type != B3ShapeType.b3_sphereShape && type != B3ShapeType.b3_capsuleShape && type != B3ShapeType.b3_hullShape)
                {
                    continue;
                }

                input.proxyB = b3MakeShapeProxy(shape);

                B3SimplexCache cache = default;
                B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
                if (output.distance < closestDistance)
                {
                    closestDistance = output.distance;
                    closestPoint = output.pointB;
                }
            }

            result = closestPoint;
            return closestDistance;
        }

        /// <summary>
        /// Cast a ray at a specific body using a specified body transform.
        /// Ignores back-side collision on meshes and height-fields.
        /// </summary>
        public static B3BodyCastResult b3Body_CastRay(B3BodyId bodyId, B3Pos origin, Vector3 translation, B3QueryFilter filter,
            float maxFraction, B3WorldTransform bodyTransform)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return new B3BodyCastResult();
            }

            B3BodyCastResult result = default;
            B3Body body = b3GetBodyFullId(world, bodyId);

            // The consistent framing is to center on the ray origin.
            B3RayCastInput shapeInput = default;
            shapeInput.origin = b3Vec3_zero;
            shapeInput.translation = translation;
            shapeInput.maxFraction = maxFraction;

            B3Transform transform = b3ToRelativeTransform(bodyTransform, origin);

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                if (b3ShouldQueryCollide(shape.filter, filter) == false)
                {
                    continue;
                }

                B3CastOutput shapeOutput = b3RayCastShape(shape, transform, shapeInput);

                if (shapeOutput.hit == false)
                {
                    continue;
                }

                if (shapeOutput.fraction > shapeInput.maxFraction)
                {
                    continue;
                }

                // Careful with id, shapeId is the next shape.
                B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = bodyId.world0, generation = shape.generation };

                int materialIndex = b3ClampInt(shapeOutput.materialIndex, 0, shape.materialCount - 1);
                ulong userMaterialId = b3GetShapeMaterials(shape)[materialIndex].userMaterialId;

                result = new B3BodyCastResult
                {
                    shapeId = id,
                    point = b3OffsetPos(origin, shapeOutput.point),
                    normal = shapeOutput.normal,
                    fraction = shapeOutput.fraction,
                    triangleIndex = shapeOutput.triangleIndex,
                    userMaterialId = userMaterialId,
                    iterations = shapeOutput.iterations,
                    hit = true,
                };

                shapeInput.maxFraction = shapeOutput.fraction;
            }

            return result;
        }

        /// <summary>
        /// Cast a shape at a specific body using a specified body transform.
        /// Ignores back-side collision on meshes and height-fields.
        /// </summary>
        public static B3BodyCastResult b3Body_CastShape(B3BodyId bodyId, B3Pos origin, in B3ShapeProxy proxy, Vector3 translation,
            B3QueryFilter filter, float maxFraction, bool canEncroach, B3WorldTransform bodyTransform)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return new B3BodyCastResult();
            }

            B3BodyCastResult result = default;
            B3Body body = b3GetBodyFullId(world, bodyId);

            B3Transform transform = b3ToRelativeTransform(bodyTransform, origin);

            B3ShapeCastInput shapeInput = default;
            shapeInput.proxy = proxy;
            shapeInput.translation = translation;
            shapeInput.maxFraction = maxFraction;
            shapeInput.canEncroach = canEncroach;

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                if (b3ShouldQueryCollide(shape.filter, filter) == false)
                {
                    continue;
                }

                B3CastOutput shapeOutput = b3ShapeCastShape(shape, transform, shapeInput);

                if (shapeOutput.hit == false)
                {
                    continue;
                }

                if (shapeOutput.fraction > shapeInput.maxFraction)
                {
                    continue;
                }

                // Careful with id, shapeId is the next shape.
                B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = bodyId.world0, generation = shape.generation };
                int materialIndex = b3ClampInt(shapeOutput.materialIndex, 0, shape.materialCount - 1);
                ulong userMaterialId = b3GetShapeMaterials(shape)[materialIndex].userMaterialId;

                result = new B3BodyCastResult
                {
                    shapeId = id,
                    point = b3OffsetPos(origin, shapeOutput.point),
                    normal = shapeOutput.normal,
                    fraction = shapeOutput.fraction,
                    triangleIndex = shapeOutput.triangleIndex,
                    userMaterialId = userMaterialId,
                    iterations = shapeOutput.iterations,
                    hit = true,
                };

                shapeInput.maxFraction = shapeOutput.fraction;
            }

            return result;
        }

        /// <summary>
        /// Overlap a shape with a specific body using a specified body transform.
        /// </summary>
        public static bool b3Body_OverlapShape(B3BodyId bodyId, B3Pos origin, in B3ShapeProxy proxy, B3QueryFilter filter,
            B3WorldTransform bodyTransform)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return false;
            }

            B3Body body = b3GetBodyFullId(world, bodyId);
            B3Transform transform = b3ToRelativeTransform(bodyTransform, origin);

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                if (b3ShouldQueryCollide(shape.filter, filter) == false)
                {
                    continue;
                }

                bool overlaps = b3OverlapShape(shape, transform, proxy);
                if (overlaps)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Collide a character mover with a specific body using a specified body transform.
        /// Only considers convex shapes on the body.
        /// </summary>
        public static int b3Body_CollideMover(B3BodyId bodyId, Span<B3BodyPlaneResult> bodyPlanes, int planeCapacity, B3Pos origin,
            in B3Capsule mover, B3QueryFilter filter, B3WorldTransform bodyTransform)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return 0;
            }

            if (planeCapacity == 0)
            {
                return 0;
            }

            int resultCount = 0;
            B3Body body = b3GetBodyFullId(world, bodyId);

            B3Transform transform = b3ToRelativeTransform(bodyTransform, origin);

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                if (b3ShouldQueryCollide(shape.filter, filter) == false)
                {
                    continue;
                }

                B3ShapeType type = shape.type;
                if (type != B3ShapeType.b3_sphereShape && type != B3ShapeType.b3_capsuleShape && type != B3ShapeType.b3_hullShape)
                {
                    continue;
                }

                B3PlaneResult[] planes = new B3PlaneResult[1];
                int count = b3CollideMover(planes, 1, shape, transform, mover);

                if (count > 0)
                {
                    ref B3PlaneResult plane = ref planes[0];
                    B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = bodyId.world0, generation = shape.generation };
                    bodyPlanes[resultCount] = new B3BodyPlaneResult { shapeId = id, result = plane };
                    resultCount += 1;
                    if (resultCount == planeCapacity)
                    {
                        return resultCount;
                    }
                }
            }

            return resultCount;
        }

        /// <summary>
        /// Perform a time of impact between a character mover and a body using specified sweep transforms.
        /// Initial overlap of any shape on the body is ignored. A non-overlapped shape can still be hit.
        /// Only considers convex shapes on the body.
        /// </summary>
        public static B3BodyTOIResult b3Body_TimeOfImpactMover(B3BodyId bodyId, B3Pos origin, in B3Capsule mover, Vector3 moverTranslation,
            B3QueryFilter filter, B3WorldTransform bodyTransform1, B3WorldTransform bodyTransform2)
        {
            B3BodyTOIResult result = default;
            result.fraction = 1.0f;

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return result;
            }

            B3Transform xf1 = b3ToRelativeTransform(bodyTransform1, origin);
            B3Transform xf2 = b3ToRelativeTransform(bodyTransform2, origin);

            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            Vector3 localCenter = bodySim.localCenter;

            Span<Vector3> capsulePoints = [mover.center1, mover.center2];
            B3TOIInput input = default;
            input.proxyB = new B3ShapeProxy(capsulePoints, 2, mover.radius);
            input.sweepA.c1 = b3TransformPoint(xf1, localCenter);
            input.sweepA.c2 = b3TransformPoint(xf2, localCenter);
            input.sweepA.q1 = bodyTransform1.q;
            input.sweepA.q2 = bodyTransform2.q;
            input.sweepA.localCenter = localCenter;

            input.sweepB.c1 = b3Vec3_zero;
            input.sweepB.c2 = moverTranslation;
            input.sweepB.q1 = b3Quat_identity;
            input.sweepB.q2 = b3Quat_identity;
            input.sweepB.localCenter = b3Vec3_zero;

            input.maxFraction = 1.0f;

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                if (b3ShouldQueryCollide(shape.filter, filter) == false)
                {
                    continue;
                }

                B3ShapeType type = shape.type;
                if (type != B3ShapeType.b3_sphereShape && type != B3ShapeType.b3_capsuleShape && type != B3ShapeType.b3_hullShape)
                {
                    continue;
                }

                input.proxyA = b3MakeShapeProxy(shape);

                B3TOIOutput output = b3TimeOfImpact(input);
                B3_VALIDATE(output.state != B3TOIState.b3_toiStateUnknown);

                // Mimic behavior in b3ContinuousQueryCallback. Ignore shapes that initially overlap.
                if (0.0f < output.fraction && output.fraction < result.fraction)
                {
                    input.maxFraction = output.fraction;

                    result.point = b3OffsetPos(origin, output.point);
                    result.normal = output.normal;
                    result.fraction = output.fraction;
                    result.shapeId = new B3ShapeId { index1 = shape.id + 1, world0 = world.worldId, generation = shape.generation };
                }
            }

            return result;
        }

        /// <summary>
        /// This computes the deviation of the principal inertia values without computing eigenvalues.
        /// It computes:
        /// ((I1 - I2)^2 + (I1 - I3)^2 + (I2 - I3)^2) / (I1^2 + I2^2 + I3^2)
        /// https://en.wikipedia.org/wiki/Cauchy_stress_tensor#Stress_deviator_tensor
        /// </summary>
        public static void b3UpdateIsotropicInertia(B3World world, B3Body body, ref B3BodySim bodySim)
        {
            B3Matrix3 inertia = bodySim.inertia;
            float mean = (inertia.cx.X + inertia.cy.Y + inertia.cz.Z) / 3.0f;
            float dx = inertia.cx.X - mean;
            float dy = inertia.cy.Y - mean;
            float dz = inertia.cz.Z - mean;
            float offDiagonal = inertia.cy.X * inertia.cy.X + inertia.cz.X * inertia.cz.X + inertia.cz.Y * inertia.cz.Y;

            // This is the square of the Frobenius matrix norm.
            // https://en.wikipedia.org/wiki/Matrix_norm
            float deviation = dx * dx + dy * dy + dz * dz + 2.0f * offDiagonal;

            float tolerance = world.isotropicInertiaTolerance;

            bool fixedRotation = (body.flags & (uint)B3BodyFlags.b3_fixedRotation) != 0;
            if (fixedRotation == false && 2.0f * deviation > 3.0f * tolerance * tolerance * mean * mean)
            {
                body.flags |= (uint)B3BodyFlags.b3_enableGyroscopicTorque;
            }
            else
            {
                body.flags &= ~(uint)B3BodyFlags.b3_enableGyroscopicTorque;
            }

            b3SyncBodyFlags(world, body);
        }

        public static void b3UpdateInverseInertia(ref B3BodySim bodySim)
        {
            float det = b3Det(bodySim.inertia);
            B3_ASSERT(det >= 0.0f);

            if (det > 0.0f && (bodySim.flags & (uint)B3BodyFlags.b3_fixedRotation) == 0)
            {
                // This call is faster than b3Invert
                bodySim.invInertiaLocal = b3InvertT(bodySim.inertia);

                B3Matrix3 rotationMatrix = b3MakeMatrixFromQuat(bodySim.transform.q);
                bodySim.invInertiaWorld = b3MulMM(b3MulMM(rotationMatrix, bodySim.invInertiaLocal), b3Transpose(rotationMatrix));
            }
            else
            {
                bodySim.invInertiaLocal = b3Mat3_zero;
                bodySim.invInertiaWorld = b3Mat3_zero;
            }
        }

        public static void b3UpdateBodyMassData(B3World world, B3Body body)
        {
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);

            // Mass is no longer dirty
            body.flags &= ~(uint)B3BodyFlags.b3_dirtyMass;
            body.flags &= ~(uint)B3BodyFlags.b3_enableGyroscopicTorque;
            b3SyncBodyFlags(world, body);

            // Compute mass data from shapes. Each shape has its own density.
            body.mass = 0.0f;
            bodySim.inertia = b3Mat3_zero;
            bodySim.invMass = 0.0f;
            bodySim.invInertiaLocal = b3Mat3_zero;
            bodySim.invInertiaWorld = b3Mat3_zero;
            bodySim.localCenter = b3Vec3_zero;
            bodySim.minExtent = B3_HUGE;
            bodySim.maxExtent = b3Vec3_zero;

            if (body.headShapeId == B3_NULL_INDEX)
            {
                return;
            }

            // Static and kinematic sims have zero mass.
            if (body.type != B3BodyType.b3_dynamicBody)
            {
                bodySim.center = bodySim.transform.p;
                bodySim.center0 = bodySim.center;

                // Need extents for kinematic bodies for sleeping to work correctly.
                if (body.type == B3BodyType.b3_kinematicBody)
                {
                    int shapeId2 = body.headShapeId;
                    while (shapeId2 != B3_NULL_INDEX)
                    {
                        B3Shape s = b3Array_Get(ref world.shapes, shapeId2);

                        B3ShapeExtent extent = b3ComputeShapeExtent(s, b3Vec3_zero);
                        bodySim.minExtent = b3MinFloat(bodySim.minExtent, extent.minExtent);
                        bodySim.maxExtent = b3Max(bodySim.maxExtent, extent.maxExtent);

                        shapeId2 = s.nextShapeId;
                    }
                }

                return;
            }

            int shapeCount = body.shapeCount;
            Span<B3MassData> masses = b3StackAlloc<B3MassData>(world.stack, shapeCount, "mass data");

            // Accumulate mass over all shapes.
            Vector3 localCenter = b3Vec3_zero;
            int shapeId = body.headShapeId;
            int shapeIndex = 0;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape s = b3Array_Get(ref world.shapes, shapeId);
                shapeId = s.nextShapeId;

                if (s.density == 0.0f)
                {
                    masses[shapeIndex] = new B3MassData();
                    shapeIndex += 1;
                    continue;
                }

                B3MassData massData = b3ComputeShapeMass(s);
                body.mass += massData.mass;
                localCenter = b3MulAdd(localCenter, massData.mass, massData.center);

                masses[shapeIndex] = massData;
                shapeIndex += 1;
            }

            // Compute center of mass.
            if (body.mass > 0.0f)
            {
                bodySim.invMass = 1.0f / body.mass;
                localCenter = b3MulSV(bodySim.invMass, localCenter);
            }

            // Second loop to accumulate the rotational inertia about the center of mass
            for (shapeIndex = 0; shapeIndex < shapeCount; ++shapeIndex)
            {
                B3MassData massData = masses[shapeIndex];
                if (massData.mass == 0.0f)
                {
                    continue;
                }

                // Shift to center of mass. This is safe because it can only increase.
                Vector3 offset = b3Sub(localCenter, massData.center);
                B3Matrix3 inertia = b3AddMM(massData.inertia, b3Steiner(massData.mass, offset));
                bodySim.inertia = b3AddMM(bodySim.inertia, inertia);
            }

            b3StackFree(world.stack, masses);
            masses = default;

            b3UpdateInverseInertia(ref bodySim);

            // Move center of mass.
            B3Pos oldCenter = bodySim.center;
            bodySim.localCenter = localCenter;
            bodySim.center = b3TransformWorldPoint(bodySim.transform, bodySim.localCenter);
            bodySim.center0 = bodySim.center;

            // Update center of mass velocity
            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (!Unsafe.IsNullRef(ref state))
            {
                Vector3 deltaLinear = b3Cross(state.angularVelocity, b3SubPos(bodySim.center, oldCenter));
                state.linearVelocity = b3Add(state.linearVelocity, deltaLinear);
            }

            // Compute body extents relative to center of mass
            shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape s = b3Array_Get(ref world.shapes, shapeId);

                B3ShapeExtent extent = b3ComputeShapeExtent(s, localCenter);
                bodySim.minExtent = b3MinFloat(bodySim.minExtent, extent.minExtent);
                bodySim.maxExtent = b3Max(bodySim.maxExtent, extent.maxExtent);

                shapeId = s.nextShapeId;
            }

            // When the center of mass changes, any cached contact manifold becomes invalid.
            int edgeKey = body.headContactKey;
            while (edgeKey != B3_NULL_INDEX)
            {
                int contactId = edgeKey >> 1;
                int edgeIndex = edgeKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                contact.flags &= ~(uint)B3ContactFlags.b3_relativeTransformValid;

                edgeKey = contact.edges[edgeIndex].nextKey;
            }

            b3UpdateIsotropicInertia(world, body, ref bodySim);
        }

        /// <summary>
        /// Get the world position of a body. This is the location of the body origin.
        /// </summary>
        public static B3Pos b3Body_GetPosition(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            return transform.p;
        }

        /// <summary>
        /// Get the world rotation of a body as a quaternion
        /// </summary>
        public static B3Quat b3Body_GetRotation(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            return transform.q;
        }

        /// <summary>
        /// Get the world transform of a body.
        /// </summary>
        public static B3WorldTransform b3Body_GetTransform(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return b3GetBodyTransformQuick(world, body);
        }

        /// <summary>
        /// Get a local point on a body given a world point.
        /// </summary>
        public static Vector3 b3Body_GetLocalPoint(B3BodyId bodyId, B3Pos worldPoint)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            return b3InvTransformWorldPoint(transform, worldPoint);
        }

        /// <summary>
        /// Get a world point on a body given a local point.
        /// </summary>
        public static B3Pos b3Body_GetWorldPoint(B3BodyId bodyId, Vector3 localPoint)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            return b3TransformWorldPoint(transform, localPoint);
        }

        /// <summary>
        /// Get a local vector on a body given a world vector.
        /// </summary>
        public static Vector3 b3Body_GetLocalVector(B3BodyId bodyId, Vector3 worldVector)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            return b3InvRotateVector(transform.q, worldVector);
        }

        /// <summary>
        /// Get a world vector on a body given a local vector.
        /// </summary>
        public static Vector3 b3Body_GetWorldVector(B3BodyId bodyId, Vector3 localVector)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            return b3RotateVector(transform.q, localVector);
        }

        /// <summary>
        /// Set the world transform of a body. This acts as a teleport and is fairly expensive.
        /// @note Generally you should create a body with the intended transform.
        /// @see b3BodyDef::position and b3BodyDef::rotation.
        /// </summary>
        public static void b3Body_SetTransform(B3BodyId bodyId, B3Pos position, B3Quat rotation)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(position)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidQuat(rotation)) == false)
            {
                return;
            }
            B3_ASSERT(b3Body_IsValid(bodyId));
            B3World world = b3GetWorld(bodyId.world0);
            B3_ASSERT(world.locked == false);


            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);

            bodySim.transform.p = position;
            bodySim.transform.q = rotation;
            bodySim.center = b3TransformWorldPoint(bodySim.transform, bodySim.localCenter);

            B3Matrix3 rotationMatrix = b3MakeMatrixFromQuat(bodySim.transform.q);
            bodySim.invInertiaWorld = b3MulMM(b3MulMM(rotationMatrix, bodySim.invInertiaLocal), b3Transpose(rotationMatrix));

            bodySim.rotation0 = bodySim.transform.q;
            bodySim.center0 = bodySim.center;

            B3BroadPhase broadPhase = world.broadPhase;

            B3WorldTransform transform = bodySim.transform;
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;

            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                B3AABB aabb = b3ComputeFatShapeAABB(shape, transform, speculativeDistance);
                shape.aabb = aabb;

                ref B3AABB shapeFatAABB = ref world.fatAABBs.data[shapeId];
                if (b3AABB_Contains(shapeFatAABB, aabb) == false)
                {
                    B3AABB fatAABB = b3AABB_Inflate(aabb, shape.aabbMargin);
                    shapeFatAABB = fatAABB;

                    // The body could be disabled
                    if (shape.proxyKey != B3_NULL_INDEX)
                    {
                        b3BroadPhase_MoveProxy(broadPhase, shape.proxyKey, fatAABB);
                    }
                }

                shapeId = shape.nextShapeId;
            }
        }

        /// <summary>
        /// Get the linear velocity of a body's center of mass. Usually in meters per second.
        /// </summary>
        public static Vector3 b3Body_GetLinearVelocity(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (!Unsafe.IsNullRef(ref state))
            {
                return state.linearVelocity;
            }
            return b3Vec3_zero;
        }

        /// <summary>
        /// Get the angular velocity of a body in radians per second.
        /// </summary>
        public static Vector3 b3Body_GetAngularVelocity(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (!Unsafe.IsNullRef(ref state))
            {
                return state.angularVelocity;
            }
            return b3Vec3_zero;
        }

        /// <summary>
        /// Set the linear velocity of a body at the center of mass. Usually in meters per second.
        /// </summary>
        public static void b3Body_SetLinearVelocity(B3BodyId bodyId, Vector3 linearVelocity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(linearVelocity)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (body.type == B3BodyType.b3_staticBody)
            {
                return;
            }

            if (b3LengthSquared(linearVelocity) > 0.0f)
            {
                b3WakeBodyWithLock(world, body);
            }

            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (Unsafe.IsNullRef(ref state))
            {
                return;
            }

            state.linearVelocity = linearVelocity;
        }

        /// <summary>
        /// Set the angular velocity of a body in radians per second.
        /// </summary>
        public static void b3Body_SetAngularVelocity(B3BodyId bodyId, Vector3 angularVelocity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(angularVelocity)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (body.type == B3BodyType.b3_staticBody)
            {
                return;
            }

            Vector3 w = (body.flags & (uint)B3BodyFlags.b3_fixedRotation) != 0 ? b3Vec3_zero : angularVelocity;

            if (b3LengthSquared(w) != 0.0f)
            {
                b3WakeBodyWithLock(world, body);
            }

            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (Unsafe.IsNullRef(ref state))
            {
                return;
            }

            state.angularVelocity = w;
        }

        /// <summary>
        /// Set the velocity to reach the given transform after a given time step.
        /// The result will be close but maybe not exact. This is meant for kinematic bodies.
        /// The target is not applied if the velocity would be below the sleep threshold.
        /// This will optionally wake the body if asleep, but only if the movement is significant.
        /// </summary>
        public static void b3Body_SetTargetTransform(B3BodyId bodyId, B3WorldTransform target, float timeStep, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidWorldTransform(target)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(timeStep)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (body.setIndex == (int)B3SetType.b3_disabledSet)
            {
                return;
            }

            if (body.type == B3BodyType.b3_staticBody || timeStep <= 0.0f)
            {
                return;
            }

            if (body.setIndex != (int)B3SetType.b3_awakeSet && wake == false)
            {
                return;
            }

            ref B3BodySim sim = ref b3GetBodySim(world, body);

            // Compute linear velocity. The center difference is taken in world precision then demoted.
            B3Pos center1 = sim.center;
            B3Pos center2 = b3TransformWorldPoint(target, sim.localCenter);
            float invTimeStep = 1.0f / timeStep;
            Vector3 linearVelocity = b3MulSV(invTimeStep, b3SubPos(center2, center1));

            // Compute angular velocity:
            // q' = 0.5 * w * q
            // <~> ( q2 - q1 ) / dt =  0.5 * w * q1
            // <=> w = 2 * ( q2 - q1 ) * Conjugate( q1 ) / dt
            B3Quat q1 = sim.transform.q;
            B3Quat q2 = target.q;

            // Use the shortest arc quaternion
            if (b3DotQuat(q1, q2) < 0.0f)
            {
                q2 = b3NegateQuat(q2);
            }

            B3Quat dq = new B3Quat { v = b3Sub(q2.v, q1.v), s = q2.s - q1.s };
            B3Quat omega = b3MulQuat(dq, b3Conjugate(q1));
            Vector3 angularVelocity = b3MulSV(2.0f * invTimeStep, omega.v);

            if ((body.flags & (uint)B3BodyFlags.b3_fixedRotation) != 0)
            {
                angularVelocity = b3Vec3_zero;
            }

            // Early out if the body is asleep already and the desired movement is small
            if (body.setIndex != (int)B3SetType.b3_awakeSet)
            {
                float maxVelocity = b3Length(linearVelocity) + b3Length(b3Mul(angularVelocity, sim.maxExtent));

                // Return if velocity would be sleepy
                if (maxVelocity < body.sleepThreshold)
                {
                    return;
                }

                // Must wake for state to exist
                b3WakeBodyWithLock(world, body);
            }

            B3_ASSERT(body.setIndex == (int)B3SetType.b3_awakeSet);

            ref B3BodyState state = ref b3GetBodyState(world, body);
            state.linearVelocity = linearVelocity;
            state.angularVelocity = angularVelocity;
        }

        /// <summary>
        /// Get the linear velocity of a local point attached to a body. Usually in meters per second.
        /// </summary>
        public static Vector3 b3Body_GetLocalPointVelocity(B3BodyId bodyId, Vector3 localPoint)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (Unsafe.IsNullRef(ref state))
            {
                return b3Vec3_zero;
            }

            B3SolverSet set = b3GetSolverSet(world, body.setIndex);
            ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, body.localIndex);

            Vector3 r = b3RotateVector(bodySim.transform.q, b3Sub(localPoint, bodySim.localCenter));
            Vector3 v = b3Add(state.linearVelocity, b3Cross(state.angularVelocity, r));
            return v;
        }

        /// <summary>
        /// Get the linear velocity of a world point attached to a body. Usually in meters per second.
        /// </summary>
        public static Vector3 b3Body_GetWorldPointVelocity(B3BodyId bodyId, B3Pos worldPoint)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (Unsafe.IsNullRef(ref state))
            {
                return b3Vec3_zero;
            }

            B3SolverSet set = b3GetSolverSet(world, body.setIndex);
            ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, body.localIndex);

            Vector3 r = b3SubPos(worldPoint, bodySim.center);
            Vector3 v = b3Add(state.linearVelocity, b3Cross(state.angularVelocity, r));
            return v;
        }

        /// <summary>
        /// Apply a force at a world point. If the force is not applied at the center of mass,
        /// it will generate a torque and affect the angular velocity. This optionally wakes up the body.
        /// The force is ignored if the body is not awake.
        /// @param bodyId The body id
        /// @param force The world force vector, usually in newtons (N)
        /// @param point The world position of the point of application
        /// @param wake Option to wake up the body
        /// </summary>
        public static void b3Body_ApplyForce(B3BodyId bodyId, Vector3 force, B3Pos point, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(force)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidPosition(point)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (wake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeBodyWithLock(world, body);
            }

            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                ref B3BodySim bodySim = ref b3GetBodySim(world, body);
                bodySim.force = b3Add(bodySim.force, force);
                bodySim.torque = b3Add(bodySim.torque, b3Cross(b3SubPos(point, bodySim.center), force));
            }
        }

        /// <summary>
        /// Apply a force to the center of mass. This optionally wakes up the body.
        /// The force is ignored if the body is not awake.
        /// @param bodyId The body id
        /// @param force the world force vector, usually in newtons (N).
        /// @param wake also wake up the body
        /// </summary>
        public static void b3Body_ApplyForceToCenter(B3BodyId bodyId, Vector3 force, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(force)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (wake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeBodyWithLock(world, body);
            }

            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                ref B3BodySim bodySim = ref b3GetBodySim(world, body);
                bodySim.force = b3Add(bodySim.force, force);
            }
        }

        /// <summary>
        /// Apply a torque. This affects the angular velocity without affecting the linear velocity.
        /// This optionally wakes the body. The torque is ignored if the body is not awake.
        /// @param bodyId The body id
        /// @param torque the world torque vector, usually in N*m.
        /// @param wake also wake up the body
        /// </summary>
        public static void b3Body_ApplyTorque(B3BodyId bodyId, Vector3 torque, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(torque)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (wake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeBodyWithLock(world, body);
            }

            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                ref B3BodySim bodySim = ref b3GetBodySim(world, body);
                bodySim.torque = b3Add(bodySim.torque, torque);
            }
        }

        /// <summary>
        /// Apply an impulse at a point. This immediately modifies the velocity.
        /// It also modifies the angular velocity if the point of application
        /// is not at the center of mass. This optionally wakes the body.
        /// The impulse is ignored if the body is not awake.
        /// @param bodyId The body id
        /// @param impulse the world impulse vector, usually in N*s or kg*m/s.
        /// @param point the world position of the point of application.
        /// @param wake also wake up the body
        /// @warning This should be used for one-shot impulses. If you need a steady force,
        /// use a force instead, which will work better with the sub-stepping solver.
        /// </summary>
        public static void b3Body_ApplyLinearImpulse(B3BodyId bodyId, Vector3 impulse, B3Pos point, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(impulse)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidPosition(point)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (wake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeBodyWithLock(world, body);
            }

            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                int localIndex = body.localIndex;
                B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
                ref B3BodyState state = ref b3Array_Get(ref set.bodyStates, localIndex);
                ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, localIndex);

                state.linearVelocity = b3MulAdd(state.linearVelocity, bodySim.invMass, impulse);

                float maxLinearSpeed = world.maxLinearSpeed;
                if (b3LengthSquared(state.linearVelocity) > maxLinearSpeed * maxLinearSpeed)
                {
                    state.linearVelocity = b3MulSV(maxLinearSpeed, b3Normalize(state.linearVelocity));
                }

                Vector3 delta = b3MulMV(bodySim.invInertiaWorld, b3Cross(b3SubPos(point, bodySim.center), impulse));
                state.angularVelocity = b3Add(state.angularVelocity, delta);
            }
        }

        /// <summary>
        /// Apply an impulse to the center of mass. This immediately modifies the velocity.
        /// The impulse is ignored if the body is not awake. This optionally wakes the body.
        /// @param bodyId The body id
        /// @param impulse the world impulse vector, usually in N*s or kg*m/s.
        /// @param wake also wake up the body
        /// @warning This should be used for one-shot impulses. If you need a steady force,
        /// use a force instead, which will work better with the sub-stepping solver.
        /// </summary>
        public static void b3Body_ApplyLinearImpulseToCenter(B3BodyId bodyId, Vector3 impulse, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(impulse)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);

            if (wake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeBodyWithLock(world, body);
            }

            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                int localIndex = body.localIndex;
                B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
                ref B3BodyState state = ref b3Array_Get(ref set.bodyStates, localIndex);
                ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, localIndex);
                state.linearVelocity = b3MulAdd(state.linearVelocity, bodySim.invMass, impulse);

                float maxLinearSpeed = world.maxLinearSpeed;
                if (b3LengthSquared(state.linearVelocity) > maxLinearSpeed * maxLinearSpeed)
                {
                    state.linearVelocity = b3MulSV(maxLinearSpeed, b3Normalize(state.linearVelocity));
                }
            }
        }

        /// <summary>
        /// Apply an angular impulse in world space. The impulse is ignored if the body is not awake.
        /// This optionally wakes the body.
        /// @param bodyId The body id
        /// @param impulse the world angular impulse vector, usually in units of kg*m*m/s
        /// @param wake also wake up the body
        /// @warning This should be used for one-shot impulses. If you need a steady torque,
        /// use a torque instead, which will work better with the sub-stepping solver.
        /// </summary>
        public static void b3Body_ApplyAngularImpulse(B3BodyId bodyId, Vector3 impulse, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(impulse)) == false)
            {
                return;
            }
            B3_ASSERT(b3Body_IsValid(bodyId));

            B3World world = b3GetWorld(bodyId.world0);


            int id = bodyId.index1 - 1;
            B3Body body = b3Array_Get(ref world.bodies, id);
            B3_ASSERT(body.generation == bodyId.generation);

            if (wake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                // this will not invalidate body pointer
                b3WakeBodyWithLock(world, body);
            }

            if (body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                int localIndex = body.localIndex;
                B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
                ref B3BodyState state = ref b3Array_Get(ref set.bodyStates, localIndex);
                ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, localIndex);

                Vector3 localImpulse = b3InvRotateVector(bodySim.transform.q, impulse);
                Vector3 localAngularVelocityDelta = b3MulMV(bodySim.invInertiaLocal, localImpulse);
                state.angularVelocity = b3Add(state.angularVelocity, b3RotateVector(bodySim.transform.q, localAngularVelocityDelta));
            }
        }

        /// <summary>
        /// Get the body type: static, kinematic, or dynamic
        /// </summary>
        public static B3BodyType b3Body_GetType(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.type;
        }

        /// <summary>
        /// Change the body type. This is an expensive operation. This automatically updates the mass
        /// properties regardless of the automatic mass setting.
        /// </summary>
        public static void b3Body_SetType(B3BodyId bodyId, B3BodyType type)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;
            B3Body body = b3GetBodyFullId(world, bodyId);

            B3BodyType originalType = body.type;
            if (originalType == type)
            {
                world.locked = false;
                return;
            }

            if (type != B3BodyType.b3_staticBody)
            {
                int shapeId2 = body.headShapeId;
                while (shapeId2 != B3_NULL_INDEX)
                {
                    B3Shape shape = b3Array_Get(ref world.shapes, shapeId2);
                    if (shape.type == B3ShapeType.b3_compoundShape || shape.type == B3ShapeType.b3_heightShape)
                    {
                        // Setting the body type is not supported for bodies with compound shapes
                        return;
                    }

                    shapeId2 = shape.nextShapeId;
                }
            }

            // Stage 1: skip disabled bodies
            if (body.setIndex == (int)B3SetType.b3_disabledSet)
            {
                // Disabled bodies don't change solver sets or islands when they change type.
                body.type = type;

                if (type == B3BodyType.b3_dynamicBody)
                {
                    body.flags |= (uint)B3BodyFlags.b3_dynamicFlag;
                }
                else
                {
                    body.flags &= ~(uint)B3BodyFlags.b3_dynamicFlag;
                }

                b3SyncBodyFlags(world, body);

                // Body type affects the mass properties
                b3UpdateBodyMassData(world, body);
                world.locked = false;
                return;
            }

            // Stage 2: destroy all contacts but don't wake bodies (because we don't need to)
            bool wakeBodies = false;
            b3DestroyBodyContacts(world, body, wakeBodies);

            // Stage 3: wake this body (does nothing if body is static), otherwise it will also wake
            // all bodies in the same sleeping solver set.
            b3WakeBody(world, body);

            // Stage 4: move joints to temporary storage
            B3SolverSet staticSet = b3GetSolverSet(world, (int)B3SetType.b3_staticSet);

            int jointKey = body.headJointKey;
            while (jointKey != B3_NULL_INDEX)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);
                jointKey = joint.edges[edgeIndex].nextKey;

                // Joint may be disabled by other body
                if (joint.setIndex == (int)B3SetType.b3_disabledSet)
                {
                    continue;
                }

                // Wake attached bodies. The b3WakeBody call above does not wake bodies
                // attached to a static body. But it is necessary because the body may have
                // no joints.
                B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
                B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);
                b3WakeBody(world, bodyA);
                b3WakeBody(world, bodyB);

                // Remove joint from island
                b3UnlinkJoint(world, joint);

                // It is necessary to transfer all joints to the static set
                // so they can be added to the constraint graph below and acquire consistent colors.
                B3SolverSet jointSourceSet = b3GetSolverSet(world, joint.setIndex);
                b3TransferJoint(world, staticSet, jointSourceSet, joint);
            }

            // Stage 5: change the body type and transfer body
            body.type = type;

            if (type == B3BodyType.b3_dynamicBody)
            {
                body.flags |= (uint)B3BodyFlags.b3_dynamicFlag;
            }
            else
            {
                body.flags &= ~(uint)B3BodyFlags.b3_dynamicFlag;
            }

            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            B3SolverSet sourceSet = b3GetSolverSet(world, body.setIndex);
            B3SolverSet targetSet = type == B3BodyType.b3_staticBody ? staticSet : awakeSet;

            // Transfer body
            b3TransferBody(world, targetSet, sourceSet, body);

            // Stage 6: update island participation for the body
            if (originalType == B3BodyType.b3_staticBody)
            {
                // Create island for body
                b3CreateIslandForBody(world, (int)B3SetType.b3_awakeSet, body);
            }
            else if (type == B3BodyType.b3_staticBody)
            {
                // Remove body from island.
                b3RemoveBodyFromIsland(world, body);
            }

            // Stage 7: Transfer joints to the target set
            jointKey = body.headJointKey;
            while (jointKey != B3_NULL_INDEX)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);

                jointKey = joint.edges[edgeIndex].nextKey;

                // Joint may be disabled by other body
                if (joint.setIndex == (int)B3SetType.b3_disabledSet)
                {
                    continue;
                }

                // All joints were transferred to the static set in an earlier stage
                B3_ASSERT(joint.setIndex == (int)B3SetType.b3_staticSet);

                B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
                B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);
                B3_ASSERT(bodyA.setIndex == (int)B3SetType.b3_staticSet || bodyA.setIndex == (int)B3SetType.b3_awakeSet);
                B3_ASSERT(bodyB.setIndex == (int)B3SetType.b3_staticSet || bodyB.setIndex == (int)B3SetType.b3_awakeSet);

                if (bodyA.type == B3BodyType.b3_dynamicBody || bodyB.type == B3BodyType.b3_dynamicBody)
                {
                    b3TransferJoint(world, awakeSet, staticSet, joint);
                }
            }

            // Recreate shape proxies in broadphase
            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

                // Setting the body type is not supported for bodies with compound shapes
                B3_ASSERT(shape.type != B3ShapeType.b3_compoundShape);

                shapeId = shape.nextShapeId;
                b3DestroyShapeProxy(shape, world.broadPhase);
                bool forcePairCreation = true;
                b3CreateShapeProxy(world, shape, type, transform, forcePairCreation);
            }

            // Relink all joints
            jointKey = body.headJointKey;
            while (jointKey != B3_NULL_INDEX)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);
                jointKey = joint.edges[edgeIndex].nextKey;

                int otherEdgeIndex = edgeIndex ^ 1;
                int otherBodyId = joint.edges[otherEdgeIndex].bodyId;
                B3Body otherBody = b3Array_Get(ref world.bodies, otherBodyId);

                if (otherBody.setIndex == (int)B3SetType.b3_disabledSet)
                {
                    continue;
                }

                if (body.type != B3BodyType.b3_dynamicBody && otherBody.type != B3BodyType.b3_dynamicBody)
                {
                    continue;
                }

                b3LinkJoint(world, joint);
            }

            b3SyncBodyFlags(world, body);

            // Body type affects the mass
            b3UpdateBodyMassData(world, body);

            b3ValidateSolverSets(world);
            b3ValidateIsland(world, body.islandId);

            world.locked = false;
        }

        /// <summary>
        /// Set the body name.
        /// </summary>
        public static void b3Body_SetName(B3BodyId bodyId, string name)
        {
            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);
            body.nameId = b3AddName(world.names, name);
        }

        /// <summary>
        /// Get the body name. Returns an empty string if the name isn't set.
        /// </summary>
        public static string b3Body_GetName(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return b3FindNameWithDefault(world.names, body.nameId, "");
        }

        /// <summary>
        /// Set the user data for a body
        /// </summary>
        public static void b3Body_SetUserData(B3BodyId bodyId, object userData)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            body.userData = userData;
        }

        /// <summary>
        /// Get the user data stored in a body
        /// </summary>
        public static object b3Body_GetUserData(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.userData;
        }

        /// <summary>
        /// Get the mass of the body, usually in kilograms
        /// </summary>
        public static float b3Body_GetMass(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.mass;
        }

        /// <summary>
        /// Get the rotational inertia of the body in local space, usually in kg*m^2
        /// </summary>
        public static B3Matrix3 b3Body_GetLocalRotationalInertia(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.inertia;
        }

        /// <summary>
        /// Get the inverse mass of the body, usually in 1/kilograms
        /// </summary>
        public static float b3Body_GetInverseMass(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim sim = ref b3GetBodySim(world, body);
            return sim.invMass;
        }

        /// <summary>
        /// Get the inverse rotational inertia of the body in world space, usually in 1/kg*m^2
        /// </summary>
        public static B3Matrix3 b3Body_GetWorldInverseRotationalInertia(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim sim = ref b3GetBodySim(world, body);
            return sim.invInertiaWorld;
        }

        /// <summary>
        /// Get the center of mass position of the body in local space
        /// </summary>
        public static Vector3 b3Body_GetLocalCenter(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.localCenter;
        }

        /// <summary>
        /// Get the center of mass position of the body in world space
        /// </summary>
        public static B3Pos b3Body_GetWorldCenter(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.center;
        }

        /// <summary>
        /// Override the body's mass properties. Normally this is computed automatically using the
        /// shape geometry and density. This information is lost if a shape is added or removed or if the
        /// body type changes.
        /// </summary>
        public static void b3Body_SetMassData(B3BodyId bodyId, B3MassData massData)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(massData.mass) && massData.mass >= 0.0f) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidMatrix3(massData.inertia)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(massData.center)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);

            // Mass is no longer dirty
            body.flags &= ~(uint)B3BodyFlags.b3_dirtyMass;
            b3SyncBodyFlags(world, body);

            body.mass = massData.mass;
            bodySim.localCenter = massData.center;

            B3Pos oldCenter = bodySim.center;
            B3Pos center = b3TransformWorldPoint(bodySim.transform, massData.center);
            bodySim.center = center;
            bodySim.center0 = center;
            bodySim.invMass = body.mass > 0.0f ? 1.0f / body.mass : 0.0f;
            bodySim.inertia = massData.inertia;

            // Update center of mass velocity
            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (!Unsafe.IsNullRef(ref state))
            {
                Vector3 deltaLinear = b3Cross(state.angularVelocity, b3SubPos(bodySim.center, oldCenter));
                state.linearVelocity = b3Add(state.linearVelocity, deltaLinear);
            }

            b3UpdateInverseInertia(ref bodySim);
            b3UpdateIsotropicInertia(world, body, ref bodySim);

            // Update extents using supplied mass center.
            bodySim.minExtent = B3_HUGE;
            bodySim.maxExtent = b3Vec3_zero;
            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape s = b3Array_Get(ref world.shapes, shapeId);
                B3ShapeExtent extent = b3ComputeShapeExtent(s, massData.center);
                bodySim.minExtent = b3MinFloat(bodySim.minExtent, extent.minExtent);
                bodySim.maxExtent = b3Max(bodySim.maxExtent, extent.maxExtent);
                shapeId = s.nextShapeId;
            }

            // When the center of mass changes, any cached contact manifold becomes invalid.
            int edgeKey = body.headContactKey;
            while (edgeKey != B3_NULL_INDEX)
            {
                int contactId = edgeKey >> 1;
                int edgeIndex = edgeKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                contact.flags &= ~(uint)B3ContactFlags.b3_relativeTransformValid;

                edgeKey = contact.edges[edgeIndex].nextKey;
            }
        }

        /// <summary>
        /// Get the mass data for a body
        /// </summary>
        public static B3MassData b3Body_GetMassData(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            B3MassData massData = new B3MassData { mass = body.mass, center = bodySim.localCenter, inertia = bodySim.inertia };
            return massData;
        }

        /// <summary>
        /// This updates the mass properties to the sum of the mass properties of the shapes.
        /// This normally does not need to be called unless you called SetMassData to override
        /// the mass and you later want to reset the mass.
        /// You may also use this when automatic mass computation has been disabled.
        /// You should call this regardless of body type.
        /// </summary>
        public static void b3Body_ApplyMassFromShapes(B3BodyId bodyId)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            b3UpdateBodyMassData(world, body);
        }

        /// <summary>
        /// Adjust the linear damping. Normally this is set in b3BodyDef before creation.
        /// </summary>
        public static void b3Body_SetLinearDamping(B3BodyId bodyId, float linearDamping)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(linearDamping) && linearDamping >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            bodySim.linearDamping = linearDamping;
        }

        /// <summary>
        /// Get the current linear damping.
        /// </summary>
        public static float b3Body_GetLinearDamping(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.linearDamping;
        }

        /// <summary>
        /// Adjust the angular damping. Normally this is set in b3BodyDef before creation.
        /// </summary>
        public static void b3Body_SetAngularDamping(B3BodyId bodyId, float angularDamping)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(angularDamping) && angularDamping >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            bodySim.angularDamping = angularDamping;
        }

        /// <summary>
        /// Get the current angular damping.
        /// </summary>
        public static float b3Body_GetAngularDamping(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.angularDamping;
        }

        /// <summary>
        /// Adjust the gravity scale. Normally this is set in b3BodyDef before creation.
        /// @see b3BodyDef::gravityScale
        /// </summary>
        public static void b3Body_SetGravityScale(B3BodyId bodyId, float gravityScale)
        {
            B3_ASSERT(b3Body_IsValid(bodyId));
            if (B3_CHECK_INPUT(b3IsValidFloat(gravityScale)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            bodySim.gravityScale = gravityScale;
        }

        /// <summary>
        /// Get the current gravity scale
        /// </summary>
        public static float b3Body_GetGravityScale(B3BodyId bodyId)
        {
            B3_ASSERT(b3Body_IsValid(bodyId));
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.gravityScale;
        }

        /// <summary>
        /// @return true if this body is awake
        /// </summary>
        public static bool b3Body_IsAwake(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.setIndex == (int)B3SetType.b3_awakeSet;
        }

        /// <summary>
        /// Wake a body from sleep. This wakes the entire island the body is touching.
        /// @warning Putting a body to sleep will put the entire island of bodies touching this body to
        /// sleep, which can be expensive and possibly unintuitive.
        /// </summary>
        public static void b3Body_SetAwake(B3BodyId bodyId, bool awake)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Body body = b3GetBodyFullId(world, bodyId);

            if (awake && body.setIndex >= (int)B3SetType.b3_firstSleepingSet)
            {
                b3WakeBody(world, body);
            }
            else if (awake == false && body.setIndex == (int)B3SetType.b3_awakeSet)
            {
                B3Island island = b3Array_Get(ref world.islands, body.islandId);
                if (island.constraintRemoveCount > 0)
                {
                    // Must split the island before sleeping. This is expensive.
                    b3SplitIsland(world, body.islandId);
                }

                b3TrySleepIsland(world, body.islandId);
            }

            world.locked = false;
        }

        /// <summary>
        /// Returns true if this body is enabled
        /// </summary>
        public static bool b3Body_IsEnabled(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.setIndex != (int)B3SetType.b3_disabledSet;
        }

        /// <summary>
        /// Returns true if sleeping is enabled for this body
        /// </summary>
        public static bool b3Body_IsSleepEnabled(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return (body.flags & (uint)B3BodyFlags.b3_enableSleep) == (uint)B3BodyFlags.b3_enableSleep;
        }

        /// <summary>
        /// Set the sleep threshold, usually in meters per second
        /// </summary>
        public static void b3Body_SetSleepThreshold(B3BodyId bodyId, float sleepThreshold)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(sleepThreshold) && sleepThreshold >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);
            body.sleepThreshold = sleepThreshold;
        }

        /// <summary>
        /// Get the sleep threshold, usually in meters per second.
        /// </summary>
        public static float b3Body_GetSleepThreshold(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.sleepThreshold;
        }

        /// <summary>
        /// Set the continuous collision safety factor. Smaller is safer but can lead to hitching.
        /// Recommended range [0.01, 0.5]. Non-dimensional.
        /// </summary>
        public static void b3Body_SetSafetyFactor(B3BodyId bodyId, float safetyFactor)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(safetyFactor) && safetyFactor >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            body.safetyFactor = safetyFactor;
        }

        /// <summary>
        /// Get the continuous collision safety factor. Non-dimensional.
        /// </summary>
        public static float b3Body_GetSafetyFactor(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.safetyFactor;
        }

        /// <summary>
        /// Enable or disable sleeping for this body. If sleeping is disabled the body will wake.
        /// </summary>
        public static void b3Body_EnableSleep(B3BodyId bodyId, bool enableSleep)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);

            bool flag = (body.flags & (uint)B3BodyFlags.b3_enableSleep) == (uint)B3BodyFlags.b3_enableSleep;
            if (enableSleep == flag)
            {
                return;
            }

            world.locked = true;

            body.flags = enableSleep ? body.flags | (uint)B3BodyFlags.b3_enableSleep : body.flags & ~(uint)B3BodyFlags.b3_enableSleep;
            b3SyncBodyFlags(world, body);

            if (enableSleep == false)
            {
                b3WakeBody(world, body);
            }

            world.locked = false;
        }

        /// <summary>
        /// Disable a body by removing it completely from the simulation. This is expensive.
        /// </summary>
        public static void b3Body_Disable(B3BodyId bodyId)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Body body = b3GetBodyFullId(world, bodyId);
            if (body.setIndex == (int)B3SetType.b3_disabledSet)
            {
                world.locked = false;
                return;
            }

            // Destroy contacts and wake bodies touching this body. This avoid floating bodies.
            // This is necessary even for static bodies.
            bool wakeBodies = true;
            b3DestroyBodyContacts(world, body, wakeBodies);

            // The current solver set of the body
            B3SolverSet set = b3GetSolverSet(world, body.setIndex);

            // Disabled bodies and connected joints are moved to the disabled set
            B3SolverSet disabledSet = b3GetSolverSet(world, (int)B3SetType.b3_disabledSet);

            // Unlink joints and transfer them to the disabled set
            int jointKey = body.headJointKey;
            while (jointKey != B3_NULL_INDEX)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);
                jointKey = joint.edges[edgeIndex].nextKey;

                // joint may already be disabled by other body
                if (joint.setIndex == (int)B3SetType.b3_disabledSet)
                {
                    continue;
                }

                B3_ASSERT(joint.setIndex == set.setIndex || set.setIndex == (int)B3SetType.b3_staticSet || joint.setIndex == (int)B3SetType.b3_staticSet);

                // Remove joint from island
                b3UnlinkJoint(world, joint);

                // Transfer joint to disabled set
                B3SolverSet jointSet = b3GetSolverSet(world, joint.setIndex);
                b3TransferJoint(world, disabledSet, jointSet, joint);
            }

            // Remove shapes from broad-phase
            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;
                b3DestroyShapeProxy(shape, world.broadPhase);
            }

            // Disabled bodies are not in an island. If the island becomes empty it will be destroyed.
            b3RemoveBodyFromIsland(world, body);

            // Transfer body sim
            b3TransferBody(world, disabledSet, set, body);

            b3ValidateConnectivity(world);
            b3ValidateSolverSets(world);

            world.locked = false;
        }

        /// <summary>
        /// Enable a body by adding it to the simulation. This is expensive.
        /// </summary>
        public static void b3Body_Enable(B3BodyId bodyId)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            if (body.setIndex != (int)B3SetType.b3_disabledSet)
            {
                return;
            }

            B3SolverSet disabledSet = b3GetSolverSet(world, (int)B3SetType.b3_disabledSet);
            int setId = (int)(body.type == B3BodyType.b3_staticBody ? B3SetType.b3_staticSet : B3SetType.b3_awakeSet);
            B3SolverSet targetSet = b3GetSolverSet(world, setId);

            b3TransferBody(world, targetSet, disabledSet, body);

            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);

            // Add shapes to broad-phase
            B3BodyType proxyType = body.type;
            bool forcePairCreation = true;
            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = shape.nextShapeId;

                b3CreateShapeProxy(world, shape, proxyType, transform, forcePairCreation);
            }

            if (setId != (int)B3SetType.b3_staticSet)
            {
                b3CreateIslandForBody(world, setId, body);
            }

            // Transfer joints. If the other body is disabled, don't transfer.
            // If the other body is sleeping, wake it.
            int jointKey = body.headJointKey;
            while (jointKey != B3_NULL_INDEX)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);
                B3_ASSERT(joint.setIndex == (int)B3SetType.b3_disabledSet);
                B3_ASSERT(joint.islandId == B3_NULL_INDEX);

                jointKey = joint.edges[edgeIndex].nextKey;

                B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
                B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);

                if (bodyA.setIndex == (int)B3SetType.b3_disabledSet || bodyB.setIndex == (int)B3SetType.b3_disabledSet)
                {
                    // one body is still disabled
                    continue;
                }

                // Transfer joint first
                int jointSetId = 0;
                if (bodyA.type != B3BodyType.b3_dynamicBody && bodyB.type != B3BodyType.b3_dynamicBody)
                {
                    jointSetId = (int)B3SetType.b3_staticSet;
                }
                else if (bodyA.setIndex == (int)B3SetType.b3_staticSet)
                {
                    jointSetId = bodyB.setIndex;
                }
                else
                {
                    jointSetId = bodyA.setIndex;
                }

                B3SolverSet jointSet = b3GetSolverSet(world, jointSetId);
                b3TransferJoint(world, jointSet, disabledSet, joint);

                // Now that the joint is in the correct set, I can link the joint in the island.
                if (jointSetId != (int)B3SetType.b3_staticSet)
                {
                    b3LinkJoint(world, joint);
                }
            }

            b3ValidateSolverSets(world);
        }

        /// <summary>
        /// Fix the rotation of this body. Sets the angular velocity to zero.
        /// </summary>
        public static void b3Body_SetFixedRotation(B3BodyId bodyId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            B3Body body = b3GetBodyFullId(world, bodyId);
            bool fixedRotation = (body.flags & (uint)B3BodyFlags.b3_fixedRotation) != 0;
            if (fixedRotation == flag)
            {
                return;
            }

            if (flag)
            {
                body.flags |= (uint)B3BodyFlags.b3_fixedRotation;
            }
            else
            {
                body.flags &= ~(uint)B3BodyFlags.b3_fixedRotation;
            }

            b3SyncBodyFlags(world, body);

            ref B3BodyState state = ref b3GetBodyState(world, body);
            if (!Unsafe.IsNullRef(ref state) && flag)
            {
                state.angularVelocity = b3Vec3_zero;
            }

            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            b3UpdateInverseInertia(ref bodySim);
            b3UpdateIsotropicInertia(world, body, ref bodySim);
        }

        /// <summary>
        /// Does this body have fixed rotation?
        /// </summary>
        public static bool b3Body_IsFixedRotation(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return (body.flags & (uint)B3BodyFlags.b3_fixedRotation) != 0;
        }

        /// <summary>
        /// Set this body to be a bullet. A bullet does continuous collision detection
        /// against dynamic bodies (but not other bullets).
        /// </summary>
        public static void b3Body_SetBullet(B3BodyId bodyId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            uint newFlag = (uint)(flag ? (int)B3BodyFlags.b3_isBullet : 0);

            B3Body body = b3GetBodyFullId(world, bodyId);
            if ((body.flags & (uint)B3BodyFlags.b3_isBullet) == newFlag)
            {
                return;
            }

            body.flags &= ~(uint)B3BodyFlags.b3_isBullet;
            body.flags |= newFlag;

            b3SyncBodyFlags(world, body);
        }

        /// <summary>
        /// Is this body a bullet?
        /// </summary>
        public static bool b3Body_IsBullet(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return (body.flags & (uint)B3BodyFlags.b3_isBullet) != 0;
        }

        /// <summary>
        /// Allow this body to rotate fast. Useful for axially symmetric bodies, such as vehicle wheels.
        /// Normally rotation speed is clamped to improve CCD. However, this clamping is unnecessary for
        /// bodies that only rotate fast around an axis of symmetry.
        /// </summary>
        public static void b3Body_AllowFastRotation(B3BodyId bodyId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            uint newFlag = (uint)(flag ? (int)B3BodyFlags.b3_allowFastRotation : 0);

            B3Body body = b3GetBodyFullId(world, bodyId);
            if ((body.flags & (uint)B3BodyFlags.b3_allowFastRotation) == newFlag)
            {
                return;
            }

            body.flags &= ~(uint)B3BodyFlags.b3_allowFastRotation;
            body.flags |= newFlag;

            b3SyncBodyFlags(world, body);
        }

        /// <summary>
        /// Is this body allowed to rotate fast?
        /// </summary>
        public static bool b3Body_IsFastRotationAllowed(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return (body.flags & (uint)B3BodyFlags.b3_allowFastRotation) != 0;
        }

        /// <summary>
        /// Enable or disable contact recycling for this body. Contact recycling is a performance
        /// optimization that reuses contact manifolds when bodies move slightly. Disabling it can avoid
        /// ghost collisions on characters at the cost of higher per-step work. Existing contacts retain
        /// their prior setting; only contacts created after this call see the new value.
        /// @see b3BodyDef::enableContactRecycling
        /// </summary>
        public static void b3Body_EnableContactRecycling(B3BodyId bodyId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return;
            }


            uint newFlag = (uint)(flag ? (int)B3BodyFlags.b3_enableContactRecycling : 0);

            B3Body body = b3GetBodyFullId(world, bodyId);
            if ((body.flags & (uint)B3BodyFlags.b3_enableContactRecycling) == newFlag)
            {
                return;
            }

            body.flags &= ~(uint)B3BodyFlags.b3_enableContactRecycling;
            body.flags |= newFlag;

            b3SyncBodyFlags(world, body);
        }

        /// <summary>
        /// Is contact recycling enabled on this body?
        /// </summary>
        public static bool b3Body_IsContactRecyclingEnabled(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return (body.flags & (uint)B3BodyFlags.b3_enableContactRecycling) != 0;
        }

        /// <summary>
        /// Enable/disable hit events on all shapes
        /// @see b3ShapeDef::enableHitEvents
        /// </summary>
        public static void b3Body_EnableHitEvents(B3BodyId bodyId, bool flag)
        {
            B3World world = b3GetWorld(bodyId.world0);


            B3Body body = b3GetBodyFullId(world, bodyId);
            int shapeId = body.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                shape.flags = (byte)(flag ? shape.flags | (int)B3ShapeFlags.b3_enableHitEvents : shape.flags & ~(int)B3ShapeFlags.b3_enableHitEvents);
                shapeId = shape.nextShapeId;
            }
        }

        /// <summary>
        /// Get the world that owns this body
        /// </summary>
        public static B3WorldId b3Body_GetWorld(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            return new B3WorldId { index1 = (ushort)(bodyId.world0 + 1), generation = world.generation };
        }

        /// <summary>
        /// Get the number of shapes on this body
        /// </summary>
        public static int b3Body_GetShapeCount(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.shapeCount;
        }

        /// <summary>
        /// Get the shape ids for all shapes on this body, up to the provided capacity.
        /// @returns the number of shape ids stored in the user array
        /// </summary>
        public static int b3Body_GetShapes(B3BodyId bodyId, Span<B3ShapeId> shapeArray, int capacity)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            int shapeId = body.headShapeId;
            int shapeCount = 0;
            while (shapeId != B3_NULL_INDEX && shapeCount < capacity)
            {
                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = bodyId.world0, generation = shape.generation };
                shapeArray[shapeCount] = id;
                shapeCount += 1;

                shapeId = shape.nextShapeId;
            }

            return shapeCount;
        }

        /// <summary>
        /// Get the number of joints on this body
        /// </summary>
        public static int b3Body_GetJointCount(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return body.jointCount;
        }

        /// <summary>
        /// Get the joint ids for all joints on this body, up to the provided capacity
        /// @returns the number of joint ids stored in the user array
        /// </summary>
        public static int b3Body_GetJoints(B3BodyId bodyId, Span<B3JointId> jointArray, int capacity)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            int jointKey = body.headJointKey;

            int jointCount = 0;
            while (jointKey != B3_NULL_INDEX && jointCount < capacity)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);

                B3JointId id = new B3JointId { index1 = jointId + 1, world0 = bodyId.world0, generation = joint.generation };
                jointArray[jointCount] = id;
                jointCount += 1;

                jointKey = joint.edges[edgeIndex].nextKey;
            }

            return jointCount;
        }

        public static bool b3ShouldBodiesCollide(B3World world, B3Body bodyA, B3Body bodyB)
        {
            if (bodyA.type != B3BodyType.b3_dynamicBody && bodyB.type != B3BodyType.b3_dynamicBody)
            {
                return false;
            }

            int jointKey = 0;
            int otherBodyId = 0;
            if (bodyA.jointCount < bodyB.jointCount)
            {
                jointKey = bodyA.headJointKey;
                otherBodyId = bodyB.id;
            }
            else
            {
                jointKey = bodyB.headJointKey;
                otherBodyId = bodyA.id;
            }

            while (jointKey != B3_NULL_INDEX)
            {
                int jointId = jointKey >> 1;
                int edgeIndex = jointKey & 1;
                int otherEdgeIndex = edgeIndex ^ 1;

                B3Joint joint = b3Array_Get(ref world.joints, jointId);
                if (joint.collideConnected == false && joint.edges[otherEdgeIndex].bodyId == otherBodyId)
                {
                    return false;
                }

                jointKey = joint.edges[edgeIndex].nextKey;
            }

            return true;
        }

        /// <summary>
        /// The minimum distance from any shape to the shape centroid.
        /// </summary>
        public static float b3Body_GetMinExtent(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.minExtent;
        }

        /// <summary>
        /// The maximum extent vector from any point on the body shapes to the center of mass.
        /// </summary>
        public static Vector3 b3Body_GetMaxExtent(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return bodySim.maxExtent;
        }

        /// <summary>
        /// The maximum extent vector from any point on the body shapes to the body origin. Conservative.
        /// </summary>
        public static Vector3 b3Body_GetMaxExtentOrigin(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            return b3Add(bodySim.maxExtent, b3Abs(bodySim.localCenter));
        }
    }
}
