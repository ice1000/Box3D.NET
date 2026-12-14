// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3BroadPhases;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConstraintGraphs;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3DistanceJoints;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Islands;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3MotionLockJoints;
using static Box3D.NET.B3MotorJoints;
using static Box3D.NET.B3MoverJoints;
using static Box3D.NET.B3ParallelJoints;
using static Box3D.NET.B3PogoJoints;
using static Box3D.NET.B3PrismaticJoints;
using static Box3D.NET.B3RevoluteJoints;
using static Box3D.NET.B3SolverSets;
using static Box3D.NET.B3Solvers;
using static Box3D.NET.B3SphericalJoints;
using static Box3D.NET.B3TireJoints;
using static Box3D.NET.B3WeldJoints;
using static Box3D.NET.B3WheelJoints;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3Joints
    {
        /// <summary>
        /// K = [(1/m1 + 1/m2) * eye(2) - skew(r1) * invI1 * skew(r1) - skew(r2) * invI2 * skew(r2)]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3SolvePointConstraint(float mA, float mB, B3Matrix3 iA, B3Matrix3 iB, Vector3 rA, Vector3 rB, Vector3 rhs)
        {
            float axy = rA.Z * iA.cy.Y - rA.Y * iA.cz.Y;
            float axz = rA.Z * iA.cy.Z - rA.Y * iA.cz.Z;
            Vector3 ay = b3Sub(b3MulSV(rA.X, iA.cz), b3MulSV(rA.Z, iA.cx));
            Vector3 az = b3Sub(b3MulSV(rA.Y, iA.cx), b3MulSV(rA.X, iA.cy));

            float bxy = rB.Z * iB.cy.Y - rB.Y * iB.cz.Y;
            float bxz = rB.Z * iB.cy.Z - rB.Y * iB.cz.Z;
            Vector3 by = b3Sub(b3MulSV(rB.X, iB.cz), b3MulSV(rB.Z, iB.cx));
            Vector3 bz = b3Sub(b3MulSV(rB.Y, iB.cx), b3MulSV(rB.X, iB.cy));

            float m = mA + mB;
            float kxx = (axy * rA.Z - axz * rA.Y) + (bxy * rB.Z - bxz * rB.Y) + m;
            float kyy = (ay.Z * rA.X - ay.X * rA.Z) + (by.Z * rB.X - by.X * rB.Z) + m;
            float kzz = (az.X * rA.Y - az.Y * rA.X) + (bz.X * rB.Y - bz.Y * rB.X) + m;
            float kxy = (ay.Y * rA.Z - ay.Z * rA.Y) + (by.Y * rB.Z - by.Z * rB.Y);
            float kxz = (az.Y * rA.Z - az.Z * rA.Y) + (bz.Y * rB.Z - bz.Z * rB.Y);
            float kyz = (az.Z * rA.X - az.X * rA.Z) + (bz.Z * rB.X - bz.X * rB.Z);

            float cxx = kyy * kzz - kyz * kyz;
            float cyy = kxx * kzz - kxz * kxz;
            float czz = kxx * kyy - kxy * kxy;
            float cxy = kxz * kyz - kxy * kzz;
            float cxz = kxy * kyz - kyy * kxz;
            float cyz = kxy * kxz - kxx * kyz;

            float det = kxx * cxx + kxy * cxy + kxz * cxz;
            if (b3AbsFloat(det) > 1000.0f * FLT_MIN)
            {
                float invDet = 1.0f / det;
                Vector3 b = new Vector3(invDet * (cxx * rhs.X + cxy * rhs.Y + cxz * rhs.Z), invDet * (cxy * rhs.X + cyy * rhs.Y + cyz * rhs.Z), invDet * (cxz * rhs.X + cyz * rhs.Y + czz * rhs.Z));
                return b;
            }

            return b3Vec3_zero;
        }

        public static B3JointDef b3DefaultJointDef()
        {
            B3JointDef def = default;
            def.localFrameA.q = b3Quat_identity;
            def.localFrameB.q = b3Quat_identity;
            def.forceThreshold = float.MaxValue;
            def.torqueThreshold = float.MaxValue;
            def.constraintHertz = 60.0f;
            def.constraintDampingRatio = 2.0f;
            def.drawScale = b3GetLengthUnitsPerMeter();
            def.internalValue = B3_SECRET_COOKIE;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition.
        /// @ingroup motion_lock_joint
        /// </summary>
        public static B3MotionLockJointDef b3DefaultMotionLockJointDef()
        {
            B3MotionLockJointDef def = default;
            def.@base = b3DefaultJointDef();
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup parallel_joint
        /// </summary>
        public static B3ParallelJointDef b3DefaultParallelJointDef()
        {
            B3ParallelJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.hertz = 1.0f;
            def.dampingRatio = 1.0f;
            def.maxTorque = float.MaxValue;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup distance_joint
        /// </summary>
        public static B3DistanceJointDef b3DefaultDistanceJointDef()
        {
            B3DistanceJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.lowerSpringForce = -float.MaxValue;
            def.upperSpringForce = float.MaxValue;
            def.length = 1.0f;
            def.maxLength = B3_HUGE;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup motor_joint
        /// </summary>
        public static B3MotorJointDef b3DefaultMotorJointDef()
        {
            B3MotorJointDef def = default;
            def.@base = b3DefaultJointDef();
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup mover_joint
        /// </summary>
        public static B3MoverJointDef b3DefaultMoverJointDef()
        {
            B3MoverJointDef def = default;
            def.@base = b3DefaultJointDef();
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup pogo_joint
        /// </summary>
        public static B3PogoJointDef b3DefaultPogoJointDef()
        {
            B3PogoJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.normal = b3Vec3_axisY;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition.
        /// @ingroup tire_joint
        /// </summary>
        public static B3TireJointDef b3DefaultTireJointDef()
        {
            B3TireJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.normal = b3Vec3_axisY;
            def.radius = 0.5f * b3GetLengthUnitsPerMeter();
            def.maxSuspensionLength = 0.1f * b3GetLengthUnitsPerMeter();
            def.restLength = def.maxSuspensionLength;
            def.suspensionHertz = 2.0f;
            def.suspensionDampingRatio = 0.5f;
            def.bumpDampingRatio = 0.5f;
            def.maxSuspensionForce = float.MaxValue;
            def.bumpStopDampingRatio = 1.0f;
            def.lateralFriction = 0.8f;
            def.rollingFriction = 0.8f;
            def.rollingResistance = 0.02f;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup filter_joint
        /// </summary>
        public static B3FilterJointDef b3DefaultFilterJointDef()
        {
            B3FilterJointDef def = default;
            def.@base = b3DefaultJointDef();
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup prismatic_joint
        /// </summary>
        public static B3PrismaticJointDef b3DefaultPrismaticJointDef()
        {
            B3PrismaticJointDef def = default;
            def.@base = b3DefaultJointDef();
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition.
        /// @ingroup revolute_joint
        /// </summary>
        public static B3RevoluteJointDef b3DefaultRevoluteJointDef()
        {
            B3RevoluteJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.maxSpringTorque = float.MaxValue;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition.
        /// @ingroup spherical_joint
        /// </summary>
        public static B3SphericalJointDef b3DefaultSphericalJointDef()
        {
            B3SphericalJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.targetRotation = b3Quat_identity;
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup weld_joint
        /// </summary>
        public static B3WeldJointDef b3DefaultWeldJointDef()
        {
            B3WeldJointDef def = default;
            def.@base = b3DefaultJointDef();
            return def;
        }

        /// <summary>
        /// Use this to initialize your joint definition
        /// @ingroup wheel_joint
        /// </summary>
        public static B3WheelJointDef b3DefaultWheelJointDef()
        {
            B3WheelJointDef def = default;
            def.@base = b3DefaultJointDef();
            def.enableSuspensionSpring = true;
            def.suspensionHertz = 1.0f;
            def.suspensionDampingRatio = 0.7f;
            def.steeringHertz = 1.0f;
            def.steeringDampingRatio = 0.7f;
            return def;
        }

        /// <summary>
        /// Use this to initialize your explosion definition
        /// @ingroup world
        /// </summary>
        public static B3ExplosionDef b3DefaultExplosionDef()
        {
            B3ExplosionDef def = default;
            def.maskBits = B3_DEFAULT_MASK_BITS;
            return def;
        }

        public static B3Joint b3GetJointFullId(B3World world, B3JointId jointId)
        {
            int id = jointId.index1 - 1;
            B3Joint joint = b3Array_Get(ref world.joints, id);
            B3_ASSERT(joint.jointId == id && joint.generation == jointId.generation);
            return joint;
        }

        public static ref B3JointSim b3GetJointSim(B3World world, B3Joint joint)
        {
            if (joint.setIndex == (int)B3SetType.b3_awakeSet)
            {
                B3_ASSERT(0 <= joint.colorIndex && joint.colorIndex < B3_GRAPH_COLOR_COUNT);
                B3GraphColor color = world.constraintGraph.colors[joint.colorIndex];
                return ref b3Array_Get(ref color.jointSims, joint.localIndex);
            }

            B3SolverSet set = b3GetSolverSet(world, joint.setIndex);
            return ref b3Array_Get(ref set.jointSims, joint.localIndex);
        }

        public static ref B3JointSim b3GetJointSimCheckType(B3JointId jointId, B3JointType type)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            B3_ASSERT(joint.type == type);
            ref B3JointSim jointSim = ref b3GetJointSim(world, joint);
            B3_ASSERT(jointSim.type == type);
            return ref jointSim;
        }

        public static void b3DestroyContactsBetweenBodies(B3World world, B3Body bodyA, B3Body bodyB)
        {
            int contactKey = 0;
            int otherBodyId = 0;

            // use the smaller of the two contact lists
            if (bodyA.contactCount < bodyB.contactCount)
            {
                contactKey = bodyA.headContactKey;
                otherBodyId = bodyB.id;
            }
            else
            {
                contactKey = bodyB.headContactKey;
                otherBodyId = bodyA.id;
            }

            // no need to wake bodies when a joint removes collision between them
            bool wakeBodies = false;

            // destroy the contacts
            while (contactKey != B3_NULL_INDEX)
            {
                int contactId = contactKey >> 1;
                int edgeIndex = contactKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                contactKey = contact.edges[edgeIndex].nextKey;

                int otherEdgeIndex = edgeIndex ^ 1;
                if (contact.edges[otherEdgeIndex].bodyId == otherBodyId)
                {
                    // Careful, this removes the contact from the current doubly linked list
                    b3DestroyContact(world, contact, wakeBodies);
                }
            }

            b3ValidateSolverSets(world);
        }

        public static bool b3IsValidJointDef(in B3JointDef def)
        {
            return b3IsValidTransform(def.localFrameA) && b3IsValidTransform(def.localFrameB) && b3IsValidFloat(def.forceThreshold) && def.forceThreshold >= 0.0f && b3IsValidFloat(def.torqueThreshold) && def.torqueThreshold >= 0.0f && b3IsValidFloat(def.constraintHertz) && def.constraintHertz >= 0.0f && b3IsValidFloat(def.constraintDampingRatio) && def.constraintDampingRatio >= 0.0f && b3IsValidFloat(def.drawScale);
        }

        public static B3JointPair b3CreateJoint(B3World world, in B3JointDef def, B3JointType type)
        {
            B3_ASSERT(b3IsValidTransform(def.localFrameA));
            B3_ASSERT(b3IsValidTransform(def.localFrameB));
            B3_ASSERT(world.worldId == def.bodyIdA.world0);
            B3_ASSERT(world.worldId == def.bodyIdB.world0);
            B3_ASSERT((def.bodyIdA.index1 == def.bodyIdB.index1 && def.bodyIdA.world0 == def.bodyIdB.world0 && def.bodyIdA.generation == def.bodyIdB.generation) == false);

            B3Body bodyA = b3GetBodyFullId(world, def.bodyIdA);
            B3Body bodyB = b3GetBodyFullId(world, def.bodyIdB);

            // If the joint prevents collisions, then destroy all contacts between attached bodies.
            // Do this first so world arrays are not disturbed in the following code.
            if (def.collideConnected == false)
            {
                b3DestroyContactsBetweenBodies(world, bodyA, bodyB);
            }

            int bodyIdA = bodyA.id;
            int bodyIdB = bodyB.id;
            int maxSetIndex = b3MaxInt(bodyA.setIndex, bodyB.setIndex);

            // Create joint id and joint
            int jointId = b3AllocId(ref world.jointIdPool);
            if (jointId == world.joints.count)
            {
                b3Array_Push(ref world.joints, new B3Joint());
            }

            B3Joint joint = b3Array_Get(ref world.joints, jointId);
            joint.jointId = jointId;
            joint.userData = def.userData;
            joint.generation += 1;
            joint.setIndex = B3_NULL_INDEX;
            joint.colorIndex = B3_NULL_INDEX;
            joint.localIndex = B3_NULL_INDEX;
            joint.islandId = B3_NULL_INDEX;
            joint.islandIndex = B3_NULL_INDEX;
            joint.drawScale = def.drawScale;
            joint.type = type;
            joint.collideConnected = def.collideConnected;

            // Doubly linked list on bodyA
            joint.edges[0].bodyId = bodyIdA;
            joint.edges[0].prevKey = B3_NULL_INDEX;
            joint.edges[0].nextKey = bodyA.headJointKey;

            int keyA = (jointId << 1) | 0;
            if (bodyA.headJointKey != B3_NULL_INDEX)
            {
                B3Joint jointA = b3Array_Get(ref world.joints, (bodyA.headJointKey >> 1));
                ref B3JointEdge edgeA = ref jointA.edges[(bodyA.headJointKey & 1)];
                edgeA.prevKey = keyA;
            }
            bodyA.headJointKey = keyA;
            bodyA.jointCount += 1;

            // Doubly linked list on bodyB
            joint.edges[1].bodyId = bodyIdB;
            joint.edges[1].prevKey = B3_NULL_INDEX;
            joint.edges[1].nextKey = bodyB.headJointKey;

            int keyB = (jointId << 1) | 1;
            if (bodyB.headJointKey != B3_NULL_INDEX)
            {
                B3Joint jointB = b3Array_Get(ref world.joints, (bodyB.headJointKey >> 1));
                ref B3JointEdge edgeB = ref jointB.edges[(bodyB.headJointKey & 1)];
                edgeB.prevKey = keyB;
            }
            bodyB.headJointKey = keyB;
            bodyB.jointCount += 1;

            ref B3JointSim jointSim = ref Unsafe.NullRef<B3JointSim>();

            if (bodyA.setIndex == (int)B3SetType.b3_disabledSet || bodyB.setIndex == (int)B3SetType.b3_disabledSet)
            {
                // if either body is disabled, create in disabled set
                B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_disabledSet);
                joint.setIndex = (int)B3SetType.b3_disabledSet;
                joint.localIndex = set.jointSims.count;

                jointSim = ref b3Array_Emplace(ref set.jointSims);
                jointSim = default;

                jointSim.jointId = jointId;
                jointSim.bodyIdA = bodyIdA;
                jointSim.bodyIdB = bodyIdB;
            }
            else if (bodyA.type != B3BodyType.b3_dynamicBody && bodyB.type != B3BodyType.b3_dynamicBody)
            {
                // joint is not attached to a dynamic body
                B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_staticSet);
                joint.setIndex = (int)B3SetType.b3_staticSet;
                joint.localIndex = set.jointSims.count;

                jointSim = ref b3Array_Emplace(ref set.jointSims);
                jointSim = default;

                jointSim.jointId = jointId;
                jointSim.bodyIdA = bodyIdA;
                jointSim.bodyIdB = bodyIdB;
            }
            else if (bodyA.setIndex == (int)B3SetType.b3_awakeSet || bodyB.setIndex == (int)B3SetType.b3_awakeSet)
            {
                // if either body is sleeping, wake it
                if (maxSetIndex >= (int)B3SetType.b3_firstSleepingSet)
                {
                    b3WakeSolverSet(world, maxSetIndex);
                }

                joint.setIndex = (int)B3SetType.b3_awakeSet;

                jointSim = ref b3CreateJointInGraph(world, joint);
                jointSim.jointId = jointId;
                jointSim.bodyIdA = bodyIdA;
                jointSim.bodyIdB = bodyIdB;
            }
            else
            {
                // joint connected between sleeping and/or static bodies
                B3_ASSERT(bodyA.setIndex >= (int)B3SetType.b3_firstSleepingSet || bodyB.setIndex >= (int)B3SetType.b3_firstSleepingSet);
                B3_ASSERT(bodyA.setIndex != (int)B3SetType.b3_staticSet || bodyB.setIndex != (int)B3SetType.b3_staticSet);

                // joint should go into the sleeping set (not static set)
                int setIndex = maxSetIndex;

                B3SolverSet set = b3GetSolverSet(world, setIndex);
                joint.setIndex = setIndex;
                joint.localIndex = set.jointSims.count;

                jointSim = ref b3Array_Emplace(ref set.jointSims);
                jointSim = default;

                jointSim.jointId = jointId;
                jointSim.bodyIdA = bodyIdA;
                jointSim.bodyIdB = bodyIdB;

                if (bodyA.setIndex != bodyB.setIndex && bodyA.setIndex >= (int)B3SetType.b3_firstSleepingSet && bodyB.setIndex >= (int)B3SetType.b3_firstSleepingSet)
                {
                    // merge sleeping sets
                    b3MergeSolverSets(world, bodyA.setIndex, bodyB.setIndex);
                    B3_ASSERT(bodyA.setIndex == bodyB.setIndex);

                    // fix potentially invalid set index
                    setIndex = bodyA.setIndex;

                    B3SolverSet mergedSet = b3GetSolverSet(world, setIndex);

                    // Careful! The joint sim pointer was orphaned by the set merge.
                    jointSim = ref b3Array_Get(ref mergedSet.jointSims, joint.localIndex);
                }

                B3_ASSERT(joint.setIndex == setIndex);
            }

            jointSim.localFrameA = def.localFrameA;
            jointSim.localFrameB = def.localFrameB;
            jointSim.type = type;
            jointSim.constraintHertz = def.constraintHertz;
            jointSim.constraintDampingRatio = def.constraintDampingRatio;
            jointSim.constraintSoftness = new B3Softness { biasRate = 0.0f, massScale = 1.0f, impulseScale = 0.0f };

            B3_ASSERT(b3IsValidFloat(def.forceThreshold) && def.forceThreshold >= 0.0f);
            B3_ASSERT(b3IsValidFloat(def.torqueThreshold) && def.torqueThreshold >= 0.0f);

            jointSim.forceThreshold = def.forceThreshold;
            jointSim.torqueThreshold = def.torqueThreshold;

            B3_ASSERT(jointSim.jointId == jointId);
            B3_ASSERT(jointSim.bodyIdA == bodyIdA);
            B3_ASSERT(jointSim.bodyIdB == bodyIdB);

            if (joint.setIndex > (int)B3SetType.b3_disabledSet)
            {
                // Add edge to island graph
                b3LinkJoint(world, joint);
            }

            b3ValidateSolverSets(world);

            return new B3JointPair { joint = joint, jointSim = ref jointSim };
        }

        /// <summary>
        /// Set the joint constraint tuning. Advanced feature.
        /// @param jointId the joint
        /// @param hertz the stiffness in Hertz (cycles per second)
        /// @param dampingRatio the non-dimensional damping ratio (one for critical damping)
        /// </summary>
        public static void b3Joint_SetConstraintTuning(B3JointId jointId, float hertz, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);
            @base.constraintHertz = hertz;
            @base.constraintDampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the joint constraint tuning. Advanced feature.
        /// </summary>
        public static void b3Joint_GetConstraintTuning(B3JointId jointId, ref float hertz, ref float dampingRatio)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);
            hertz = @base.constraintHertz;
            dampingRatio = @base.constraintDampingRatio;
        }

        /// <summary>
        /// Set the force threshold for joint events (Newtons)
        /// </summary>
        public static void b3Joint_SetForceThreshold(B3JointId jointId, float threshold)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(threshold) && threshold >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);
            @base.forceThreshold = threshold;
        }

        /// <summary>
        /// Get the force threshold for joint events (Newtons)
        /// </summary>
        public static float b3Joint_GetForceThreshold(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);
            return @base.forceThreshold;
        }

        /// <summary>
        /// Set the torque threshold for joint events (N-m)
        /// </summary>
        public static void b3Joint_SetTorqueThreshold(B3JointId jointId, float threshold)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(threshold) && threshold >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);
            @base.torqueThreshold = threshold;
        }

        /// <summary>
        /// Get the torque threshold for joint events (N-m)
        /// </summary>
        public static float b3Joint_GetTorqueThreshold(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);
            return @base.torqueThreshold;
        }

        /// <summary>
        /// Create a distance joint
        /// @see b3DistanceJointDef for details
        /// </summary>
        public static B3JointId b3CreateDistanceJoint(B3WorldId worldId, in B3DistanceJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.length) && def.length > 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.dampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.minLength)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxLength)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxMotorForce)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.motorSpeed)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lowerSpringForce)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.upperSpringForce)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(def.lowerSpringForce <= def.upperSpringForce) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_distanceJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.distanceJoint = new B3DistanceJoint();
            joint.uj.distanceJoint.length = b3MaxFloat(def.length, B3_LINEAR_SLOP);
            joint.uj.distanceJoint.hertz = def.hertz;
            joint.uj.distanceJoint.dampingRatio = def.dampingRatio;
            joint.uj.distanceJoint.lowerSpringForce = def.lowerSpringForce;
            joint.uj.distanceJoint.upperSpringForce = def.upperSpringForce;
            joint.uj.distanceJoint.minLength = b3MaxFloat(def.minLength, B3_LINEAR_SLOP);
            joint.uj.distanceJoint.maxLength = b3MaxFloat(def.minLength, def.maxLength);
            joint.uj.distanceJoint.maxMotorForce = def.maxMotorForce;
            joint.uj.distanceJoint.motorSpeed = def.motorSpeed;
            joint.uj.distanceJoint.enableSpring = def.enableSpring;
            joint.uj.distanceJoint.enableLimit = def.enableLimit;
            joint.uj.distanceJoint.enableMotor = def.enableMotor;
            joint.uj.distanceJoint.impulse = 0.0f;
            joint.uj.distanceJoint.lowerImpulse = 0.0f;
            joint.uj.distanceJoint.upperImpulse = 0.0f;
            joint.uj.distanceJoint.motorImpulse = 0.0f;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a motor joint
        /// @see b3MotorJointDef for details
        /// </summary>
        public static B3JointId b3CreateMotorJoint(B3WorldId worldId, in B3MotorJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.linearVelocity)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxVelocityForce)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.angularVelocity)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxVelocityTorque)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.linearHertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.linearDampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSpringForce)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.angularHertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.angularDampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSpringTorque)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_motorJoint);
            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.motorJoint = new B3MotorJoint();
            joint.uj.motorJoint.linearVelocity = def.linearVelocity;
            joint.uj.motorJoint.maxVelocityForce = def.maxVelocityForce;
            joint.uj.motorJoint.angularVelocity = def.angularVelocity;
            joint.uj.motorJoint.maxVelocityTorque = def.maxVelocityTorque;
            joint.uj.motorJoint.linearHertz = def.linearHertz;
            joint.uj.motorJoint.linearDampingRatio = def.linearDampingRatio;
            joint.uj.motorJoint.maxSpringForce = def.maxSpringForce;
            joint.uj.motorJoint.angularHertz = def.angularHertz;
            joint.uj.motorJoint.angularDampingRatio = def.angularDampingRatio;
            joint.uj.motorJoint.maxSpringTorque = def.maxSpringTorque;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a mover joint.
        /// @see b3MoverJointDef for details
        /// </summary>
        public static B3JointId b3CreateMoverJoint(B3WorldId worldId, in B3MoverJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.linearVelocity)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxForce) && def.maxForce >= 0.0f) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_moverJoint);
            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.moverJoint = new B3MoverJoint();
            joint.uj.moverJoint.linearVelocity = def.linearVelocity;
            joint.uj.moverJoint.maxForce = def.maxForce;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a pogo joint
        /// @see b3PogoJointDef for details
        /// </summary>
        public static B3JointId b3CreatePogoJoint(B3WorldId worldId, in B3PogoJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.normal) && b3IsNormalized(def.normal)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.restLength) && def.restLength >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hertz) && def.hertz >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.dampingRatio) && def.dampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxTensionForce) && def.maxTensionForce >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxCompressionForce) && def.maxCompressionForce >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.impulse)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.velocity)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_pogoJoint);
            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.pogoJoint = new B3PogoJoint();
            joint.uj.pogoJoint.normal = def.normal;
            joint.uj.pogoJoint.restLength = def.restLength;
            joint.uj.pogoJoint.hertz = def.hertz;
            joint.uj.pogoJoint.dampingRatio = def.dampingRatio;
            joint.uj.pogoJoint.maxTensionForce = def.maxTensionForce;
            joint.uj.pogoJoint.maxCompressionForce = def.maxCompressionForce;
            joint.uj.pogoJoint.impulse = def.impulse;
            joint.uj.pogoJoint.velocity = def.velocity;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a tire joint.
        /// </summary>
        public static B3JointId b3CreateTireJoint(B3WorldId worldId, in B3TireJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.normal) && b3IsNormalized(def.normal)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.radius) && def.radius >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.halfWidth) && 0.0f <= def.halfWidth && def.halfWidth <= def.radius) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSuspensionLength) && def.maxSuspensionLength >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.restLength) && def.restLength >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.suspensionHertz) && def.suspensionHertz >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.suspensionDampingRatio) && def.suspensionDampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.bumpDampingRatio) && def.bumpDampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSuspensionForce) && def.maxSuspensionForce >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.bumpStopHertz) && def.bumpStopHertz >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.bumpStopDampingRatio) && def.bumpStopDampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lateralFriction) && def.lateralFriction >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.rollingFriction) && def.rollingFriction >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.rollingResistance) && def.rollingResistance >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.brakeForce) && def.brakeForce >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.tireForceHeight)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.suspensionImpulse)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.stopImpulse)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lateralImpulse)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.rollingImpulse)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_tireJoint);
            ref B3JointSim joint = ref pair.jointSim;

            B3Quat rotationA = b3GetBodyTransform(world, joint.bodyIdA).q;

            joint.uj.tireJoint = new B3TireJoint();
            joint.uj.tireJoint.localNormal = b3InvRotateVector(rotationA, def.normal);
            joint.uj.tireJoint.radius = def.radius;
            joint.uj.tireJoint.halfWidth = def.halfWidth;
            joint.uj.tireJoint.maxLength = def.maxSuspensionLength;
            joint.uj.tireJoint.restLength = def.restLength;
            joint.uj.tireJoint.hertz = def.suspensionHertz;
            joint.uj.tireJoint.dampingRatio = def.suspensionDampingRatio;
            joint.uj.tireJoint.bumpDampingRatio = def.bumpDampingRatio;
            joint.uj.tireJoint.maxSuspensionForce = def.maxSuspensionForce;
            joint.uj.tireJoint.stopHertz = def.bumpStopHertz;
            joint.uj.tireJoint.stopDampingRatio = def.bumpStopDampingRatio;
            joint.uj.tireJoint.lateralFriction = def.lateralFriction;
            joint.uj.tireJoint.rollingFriction = def.rollingFriction;
            joint.uj.tireJoint.rollingResistance = def.rollingResistance;
            joint.uj.tireJoint.brakeForce = def.brakeForce;
            joint.uj.tireJoint.forceHeight = def.tireForceHeight;
            joint.uj.tireJoint.suspensionImpulse = b3MaxFloat(def.suspensionImpulse, 0.0f);
            joint.uj.tireJoint.stopImpulse = b3MaxFloat(def.stopImpulse, 0.0f);
            joint.uj.tireJoint.lateralImpulse = def.lateralImpulse;
            joint.uj.tireJoint.rollingImpulse = def.rollingImpulse;
            joint.uj.tireJoint.indexA = B3_NULL_INDEX;
            joint.uj.tireJoint.indexB = B3_NULL_INDEX;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a filter joint.
        /// @see b3FilterJointDef for details
        /// </summary>
        public static B3JointId b3CreateFilterJoint(B3WorldId worldId, in B3FilterJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_filterJoint);

            ref B3JointSim joint = ref pair.jointSim;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a motion lock joint.
        /// @see b3MotionLockJointDef for details
        /// </summary>
        public static B3JointId b3CreateMotionLockJoint(B3WorldId worldId, in B3MotionLockJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_motionLockJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.motionLockJoint = new B3MotionLockJoint();
            joint.uj.motionLockJoint.lockLinear[0] = def.lockLinearX;
            joint.uj.motionLockJoint.lockLinear[1] = def.lockLinearY;
            joint.uj.motionLockJoint.lockLinear[2] = def.lockLinearZ;
            joint.uj.motionLockJoint.lockRotationXY = def.lockAngularXY;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a parallel joint
        /// @see b3ParallelJointDef for details
        /// </summary>
        public static B3JointId b3CreateParallelJoint(B3WorldId worldId, in B3ParallelJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hertz) && def.hertz >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.dampingRatio) && def.dampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxTorque) && def.maxTorque >= 0.0f) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_parallelJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.parallelJoint = new B3ParallelJoint();
            joint.uj.parallelJoint.hertz = def.hertz;
            joint.uj.parallelJoint.dampingRatio = def.dampingRatio;
            joint.uj.parallelJoint.maxTorque = def.maxTorque;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a prismatic (slider) joint.
        /// @see b3PrismaticJointDef for details
        /// </summary>
        public static B3JointId b3CreatePrismaticJoint(B3WorldId worldId, in B3PrismaticJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.dampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.targetTranslation)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lowerTranslation)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.upperTranslation)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxMotorForce)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.motorSpeed)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(def.lowerTranslation <= def.upperTranslation) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_prismaticJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.prismaticJoint = new B3PrismaticJoint();
            joint.uj.prismaticJoint.hertz = def.hertz;
            joint.uj.prismaticJoint.dampingRatio = def.dampingRatio;
            joint.uj.prismaticJoint.targetTranslation = def.targetTranslation;
            joint.uj.prismaticJoint.lowerTranslation = def.lowerTranslation;
            joint.uj.prismaticJoint.upperTranslation = def.upperTranslation;
            joint.uj.prismaticJoint.maxMotorForce = def.maxMotorForce;
            joint.uj.prismaticJoint.motorSpeed = def.motorSpeed;
            joint.uj.prismaticJoint.enableSpring = def.enableSpring;
            joint.uj.prismaticJoint.enableLimit = def.enableLimit;
            joint.uj.prismaticJoint.enableMotor = def.enableMotor;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a revolute joint
        /// @see b3RevoluteJointDef for details
        /// </summary>
        public static B3JointId b3CreateRevoluteJoint(B3WorldId worldId, in B3RevoluteJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.targetAngle)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.dampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSpringTorque)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lowerAngle)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.upperAngle)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxMotorTorque)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.motorSpeed)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_revoluteJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.revoluteJoint = new B3RevoluteJoint();
            joint.uj.revoluteJoint.hertz = def.hertz;
            joint.uj.revoluteJoint.dampingRatio = def.dampingRatio;
            joint.uj.revoluteJoint.maxSpringTorque = b3MaxFloat(0.0f, def.maxSpringTorque);
            joint.uj.revoluteJoint.targetAngle = b3ClampFloat(def.targetAngle, -B3_PI, B3_PI);

            float lowerAngle = b3MinFloat(def.lowerAngle, def.upperAngle);
            float upperAngle = b3MaxFloat(def.lowerAngle, def.upperAngle);
            joint.uj.revoluteJoint.lowerAngle = b3ClampFloat(lowerAngle, -0.99f * B3_PI, 0.99f * B3_PI);
            joint.uj.revoluteJoint.upperAngle = b3ClampFloat(upperAngle, -0.99f * B3_PI, 0.99f * B3_PI);

            joint.uj.revoluteJoint.maxMotorTorque = def.maxMotorTorque;
            joint.uj.revoluteJoint.motorSpeed = def.motorSpeed;
            joint.uj.revoluteJoint.enableSpring = def.enableSpring;
            joint.uj.revoluteJoint.enableLimit = def.enableLimit;
            joint.uj.revoluteJoint.enableMotor = def.enableMotor;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a spherical joint
        /// @see b3SphericalJointDef for details
        /// </summary>
        public static B3JointId b3CreateSphericalJoint(B3WorldId worldId, in B3SphericalJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.dampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidQuat(def.targetRotation)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.coneAngle) && 0.0f <= def.coneAngle && def.coneAngle <= 0.99f * B3_PI) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lowerTwistAngle)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.upperTwistAngle)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxMotorTorque)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(def.motorVelocity)) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_sphericalJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.sphericalJoint = new B3SphericalJoint();
            joint.uj.sphericalJoint.hertz = def.hertz;
            joint.uj.sphericalJoint.dampingRatio = def.dampingRatio;
            joint.uj.sphericalJoint.targetRotation = def.targetRotation;
            joint.uj.sphericalJoint.coneAngle = b3ClampFloat(def.coneAngle, 0.0f, 0.5f * B3_PI);

            float lowerAngle = b3MinFloat(def.lowerTwistAngle, def.upperTwistAngle);
            float upperAngle = b3MaxFloat(def.lowerTwistAngle, def.upperTwistAngle);
            joint.uj.sphericalJoint.lowerTwistAngle = b3ClampFloat(lowerAngle, -0.99f * B3_PI, 0.99f * B3_PI);
            joint.uj.sphericalJoint.upperTwistAngle = b3ClampFloat(upperAngle, -0.99f * B3_PI, 0.99f * B3_PI);

            joint.uj.sphericalJoint.maxMotorTorque = def.maxMotorTorque;
            joint.uj.sphericalJoint.motorVelocity = def.motorVelocity;
            joint.uj.sphericalJoint.enableSpring = def.enableSpring;
            joint.uj.sphericalJoint.enableConeLimit = def.enableConeLimit;
            joint.uj.sphericalJoint.enableTwistLimit = def.enableTwistLimit;
            joint.uj.sphericalJoint.enableMotor = def.enableMotor;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a weld joint
        /// @see b3WeldJointDef for details
        /// </summary>
        public static B3JointId b3CreateWeldJoint(B3WorldId worldId, in B3WeldJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.angularHertz) && def.angularHertz >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.angularDampingRatio) && def.angularDampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.linearHertz) && def.linearHertz >= 0.0f) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.linearDampingRatio) && def.linearDampingRatio >= 0.0f) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_weldJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.weldJoint = new B3WeldJoint();
            joint.uj.weldJoint.linearHertz = def.linearHertz;
            joint.uj.weldJoint.linearDampingRatio = def.linearDampingRatio;
            joint.uj.weldJoint.angularHertz = def.angularHertz;
            joint.uj.weldJoint.angularDampingRatio = def.angularDampingRatio;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        /// <summary>
        /// Create a wheel joint.
        /// @see b3WheelJointDef for details.
        /// </summary>
        public static B3JointId b3CreateWheelJoint(B3WorldId worldId, in B3WheelJointDef def)
        {
            B3_ASSERT(def.@base.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidJointDef(def.@base)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.suspensionHertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.suspensionDampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lowerSuspensionLimit)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.upperSuspensionLimit)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSpinTorque)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.spinSpeed)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.steeringHertz)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.steeringDampingRatio)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.targetSteeringAngle)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maxSteeringTorque)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.lowerSteeringLimit)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.upperSteeringLimit)) == false)
            {
                return new B3JointId();
            }
            if (B3_CHECK_INPUT(def.lowerSuspensionLimit <= def.upperSuspensionLimit) == false)
            {
                return new B3JointId();
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointId();
            }

            B3JointPair pair = b3CreateJoint(world, def.@base, B3JointType.b3_wheelJoint);

            ref B3JointSim joint = ref pair.jointSim;

            joint.uj.wheelJoint = new B3WheelJoint();
            joint.uj.wheelJoint.enableSuspensionSpring = def.enableSuspensionSpring;
            joint.uj.wheelJoint.suspensionHertz = def.suspensionHertz;
            joint.uj.wheelJoint.suspensionDampingRatio = def.suspensionDampingRatio;
            joint.uj.wheelJoint.enableSuspensionLimit = def.enableSuspensionLimit;
            joint.uj.wheelJoint.lowerSuspensionLimit = def.lowerSuspensionLimit;
            joint.uj.wheelJoint.upperSuspensionLimit = def.upperSuspensionLimit;
            joint.uj.wheelJoint.enableSpinMotor = def.enableSpinMotor;
            joint.uj.wheelJoint.maxSpinTorque = def.maxSpinTorque;
            joint.uj.wheelJoint.spinSpeed = def.spinSpeed;

            joint.uj.wheelJoint.enableSteering = def.enableSteering;
            joint.uj.wheelJoint.steeringHertz = def.steeringHertz;
            joint.uj.wheelJoint.steeringDampingRatio = def.steeringDampingRatio;
            joint.uj.wheelJoint.targetSteeringAngle = def.targetSteeringAngle;
            joint.uj.wheelJoint.maxSteeringTorque = def.maxSteeringTorque;
            joint.uj.wheelJoint.enableSteeringLimit = def.enableSteeringLimit;
            joint.uj.wheelJoint.lowerSteeringLimit = def.lowerSteeringLimit;
            joint.uj.wheelJoint.upperSteeringLimit = def.upperSteeringLimit;

            B3JointId jointId = new B3JointId { index1 = joint.jointId + 1, world0 = world.worldId, generation = pair.joint.generation };
            return jointId;
        }

        public static void b3DestroyJointInternal(B3World world, B3Joint joint, bool wakeBodies)
        {
            int jointId = joint.jointId;

            ref B3JointEdge edgeA = ref joint.edges[0];
            ref B3JointEdge edgeB = ref joint.edges[1];

            int idA = edgeA.bodyId;
            int idB = edgeB.bodyId;
            B3Body bodyA = b3Array_Get(ref world.bodies, idA);
            B3Body bodyB = b3Array_Get(ref world.bodies, idB);

            // Remove from body A
            if (edgeA.prevKey != B3_NULL_INDEX)
            {
                B3Joint prevJoint = b3Array_Get(ref world.joints, (edgeA.prevKey >> 1));
                ref B3JointEdge prevEdge = ref prevJoint.edges[(edgeA.prevKey & 1)];
                prevEdge.nextKey = edgeA.nextKey;
            }

            if (edgeA.nextKey != B3_NULL_INDEX)
            {
                B3Joint nextJoint = b3Array_Get(ref world.joints, (edgeA.nextKey >> 1));
                ref B3JointEdge nextEdge = ref nextJoint.edges[(edgeA.nextKey & 1)];
                nextEdge.prevKey = edgeA.prevKey;
            }

            int edgeKeyA = (jointId << 1) | 0;
            if (bodyA.headJointKey == edgeKeyA)
            {
                bodyA.headJointKey = edgeA.nextKey;
            }

            bodyA.jointCount -= 1;

            // Remove from body B
            if (edgeB.prevKey != B3_NULL_INDEX)
            {
                B3Joint prevJoint = b3Array_Get(ref world.joints, (edgeB.prevKey >> 1));
                ref B3JointEdge prevEdge = ref prevJoint.edges[(edgeB.prevKey & 1)];
                prevEdge.nextKey = edgeB.nextKey;
            }

            if (edgeB.nextKey != B3_NULL_INDEX)
            {
                B3Joint nextJoint = b3Array_Get(ref world.joints, (edgeB.nextKey >> 1));
                ref B3JointEdge nextEdge = ref nextJoint.edges[(edgeB.nextKey & 1)];
                nextEdge.prevKey = edgeB.prevKey;
            }

            int edgeKeyB = (jointId << 1) | 1;
            if (bodyB.headJointKey == edgeKeyB)
            {
                bodyB.headJointKey = edgeB.nextKey;
            }

            bodyB.jointCount -= 1;

            if (joint.islandId != B3_NULL_INDEX)
            {
                B3_ASSERT(joint.setIndex > (int)B3SetType.b3_disabledSet);
                b3UnlinkJoint(world, joint);
            }
            else
            {
                B3_ASSERT(joint.setIndex <= (int)B3SetType.b3_disabledSet);
            }

            // Remove joint from solver set that owns it
            int setIndex = joint.setIndex;
            int localIndex = joint.localIndex;

            if (setIndex == (int)B3SetType.b3_awakeSet)
            {
                b3RemoveJointFromGraph(world, joint.edges[0].bodyId, joint.edges[1].bodyId, joint.colorIndex, localIndex);
            }
            else
            {
                B3SolverSet set = b3GetSolverSet(world, setIndex);
                int movedIndex = b3Array_RemoveSwap(ref set.jointSims, localIndex);
                if (movedIndex != B3_NULL_INDEX)
                {
                    // Fix moved joint
                    ref B3JointSim movedJointSim = ref set.jointSims.data[localIndex];
                    int movedId = movedJointSim.jointId;
                    B3Joint movedJoint = b3Array_Get(ref world.joints, movedId);
                    B3_ASSERT(movedJoint.localIndex == movedIndex);
                    movedJoint.localIndex = localIndex;
                }
            }

            // Free joint and id (preserve joint revision)
            joint.setIndex = B3_NULL_INDEX;
            joint.localIndex = B3_NULL_INDEX;
            joint.colorIndex = B3_NULL_INDEX;
            joint.jointId = B3_NULL_INDEX;
            b3FreeId(ref world.jointIdPool, jointId);

            if (wakeBodies)
            {
                b3WakeBody(world, bodyA);
                b3WakeBody(world, bodyB);
            }

            b3ValidateSolverSets(world);
        }

        /// <summary>
        /// Destroy a joint
        /// </summary>
        public static void b3DestroyJoint(B3JointId jointId, bool wakeAttached)
        {
            B3World world = b3GetWorld(jointId.world0);
            if (world == null)
            {
                return;
            }


            B3Joint joint = b3GetJointFullId(world, jointId);

            b3DestroyJointInternal(world, joint, wakeAttached);
        }

        /// <summary>
        /// Get the joint type
        /// </summary>
        public static B3JointType b3Joint_GetType(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return joint.type;
        }

        /// <summary>
        /// Get body A id on a joint
        /// </summary>
        public static B3BodyId b3Joint_GetBodyA(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return b3MakeBodyId(world, joint.edges[0].bodyId);
        }

        /// <summary>
        /// Get body B id on a joint
        /// </summary>
        public static B3BodyId b3Joint_GetBodyB(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return b3MakeBodyId(world, joint.edges[1].bodyId);
        }

        /// <summary>
        /// Get the world that owns this joint
        /// </summary>
        public static B3WorldId b3Joint_GetWorld(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            return new B3WorldId { index1 = (ushort)(jointId.world0 + 1), generation = world.generation };
        }

        /// <summary>
        /// Set the local frame on bodyA
        /// </summary>
        public static void b3Joint_SetLocalFrameA(B3JointId jointId, B3Transform localFrame)
        {
            if (B3_CHECK_INPUT(b3IsValidTransform(localFrame)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim jointSim = ref b3GetJointSim(world, joint);
            jointSim.localFrameA = localFrame;
        }

        /// <summary>
        /// Get the local frame on bodyA
        /// </summary>
        public static B3Transform b3Joint_GetLocalFrameA(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim jointSim = ref b3GetJointSim(world, joint);
            return jointSim.localFrameA;
        }

        /// <summary>
        /// Set the local frame on bodyB
        /// </summary>
        public static void b3Joint_SetLocalFrameB(B3JointId jointId, B3Transform localFrame)
        {
            if (B3_CHECK_INPUT(b3IsValidTransform(localFrame)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim jointSim = ref b3GetJointSim(world, joint);
            jointSim.localFrameB = localFrame;
        }

        /// <summary>
        /// Get the local frame on bodyB
        /// </summary>
        public static B3Transform b3Joint_GetLocalFrameB(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim jointSim = ref b3GetJointSim(world, joint);
            return jointSim.localFrameB;
        }

        /// <summary>
        /// Toggle collision between connected bodies
        /// </summary>
        public static void b3Joint_SetCollideConnected(B3JointId jointId, bool shouldCollide)
        {
            B3World world = b3GetUnlockedWorld(jointId.world0);
            if (world == null)
            {
                return;
            }


            B3Joint joint = b3GetJointFullId(world, jointId);
            if (joint.collideConnected == shouldCollide)
            {
                return;
            }

            joint.collideConnected = shouldCollide;

            B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
            B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);

            if (shouldCollide)
            {
                // need to tell the broad-phase to look for new pairs for one of the
                // two bodies. Pick the one with the fewest shapes.
                int shapeCountA = bodyA.shapeCount;
                int shapeCountB = bodyB.shapeCount;

                int shapeId = shapeCountA < shapeCountB ? bodyA.headShapeId : bodyB.headShapeId;
                while (shapeId != B3_NULL_INDEX)
                {
                    B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

                    if (shape.proxyKey != B3_NULL_INDEX)
                    {
                        b3BroadPhase_MarkProxyMovedSerial(world.broadPhase, shape.proxyKey);
                    }

                    shapeId = shape.nextShapeId;
                }
            }
            else
            {
                b3DestroyContactsBetweenBodies(world, bodyA, bodyB);
            }
        }

        /// <summary>
        /// Is collision allowed between connected bodies?
        /// </summary>
        public static bool b3Joint_GetCollideConnected(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return joint.collideConnected;
        }

        /// <summary>
        /// Set the user data on a joint
        /// </summary>
        public static void b3Joint_SetUserData(B3JointId jointId, object userData)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            joint.userData = userData;
        }

        /// <summary>
        /// Get the user data on a joint
        /// </summary>
        public static object b3Joint_GetUserData(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return joint.userData;
        }

        /// <summary>
        /// Wake the bodies connect to this joint
        /// </summary>
        public static void b3Joint_WakeBodies(B3JointId jointId)
        {
            B3World world = b3GetUnlockedWorld(jointId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Joint joint = b3GetJointFullId(world, jointId);
            B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
            B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);

            b3WakeBody(world, bodyA);
            b3WakeBody(world, bodyB);

            world.locked = false;
        }

        /// <summary>
        /// Is the joint awake? If true then an attached body is awake.
        /// </summary>
        public static bool b3Joint_IsAwake(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);

            // Cheaper than checking if the bodies are awake.
            return joint.setIndex == (int)B3SetType.b3_awakeSet;
        }

        public static Vector3 b3GetJointSimTorque(B3World world, ref B3JointSim @base)
        {
            switch (@base.type)
            {
                case B3JointType.b3_parallelJoint:
                    return b3GetParallelJointTorque(world, ref @base);

                case B3JointType.b3_distanceJoint:
                    return b3Vec3_zero;

                case B3JointType.b3_filterJoint:
                    return b3Vec3_zero;

                case B3JointType.b3_motorJoint:
                    return b3GetMotorJointTorque(world, ref @base);

                case B3JointType.b3_prismaticJoint:
                    return b3GetPrismaticJointTorque(world, ref @base);

                case B3JointType.b3_revoluteJoint:
                    return b3GetRevoluteJointTorque(world, ref @base);

                case B3JointType.b3_sphericalJoint:
                    return b3GetSphericalJointTorque(world, ref @base);

                case B3JointType.b3_weldJoint:
                    return b3GetWeldJointTorque(world, ref @base);

                case B3JointType.b3_wheelJoint:
                    return b3GetWheelJointTorque(world, ref @base);

                case B3JointType.b3_moverJoint:
                case B3JointType.b3_pogoJoint:
                case B3JointType.b3_tireJoint:
                    return b3Vec3_zero;

                case B3JointType.b3_motionLockJoint:
                    return b3GetMotionLockJointTorque(world, ref @base);

                default:
                    B3_ASSERT(false);
                    return b3Vec3_zero;
            }
        }

        public static void b3GetJointReaction(B3World world, ref B3JointSim sim, float invTimeStep, ref float force, ref float torque)
        {
            float linearImpulse = 0.0f;

            switch (sim.type)
            {
                case B3JointType.b3_distanceJoint:
                    {
                        ref B3DistanceJoint joint = ref sim.uj.distanceJoint;
                        linearImpulse = b3AbsFloat(joint.impulse + joint.lowerImpulse - joint.upperImpulse + joint.motorImpulse);
                    }
                    break;

                case B3JointType.b3_motorJoint:
                    {
                        ref B3MotorJoint joint = ref sim.uj.motorJoint;
                        linearImpulse = b3Length(b3Add(joint.linearVelocityImpulse, joint.linearSpringImpulse));
                    }
                    break;

                case B3JointType.b3_prismaticJoint:
                    {
                        ref B3PrismaticJoint joint = ref sim.uj.prismaticJoint;
                        Vector3 impulse = new Vector3(joint.motorImpulse + joint.lowerImpulse - joint.upperImpulse, joint.perpImpulse.X, joint.perpImpulse.Y);
                        linearImpulse = b3Length(impulse);
                    }
                    break;

                case B3JointType.b3_revoluteJoint:
                    linearImpulse = b3Length(sim.uj.revoluteJoint.linearImpulse);
                    break;

                case B3JointType.b3_sphericalJoint:
                    linearImpulse = b3Length(sim.uj.sphericalJoint.linearImpulse);
                    break;

                case B3JointType.b3_weldJoint:
                    linearImpulse = b3Length(sim.uj.weldJoint.linearImpulse);
                    break;

                case B3JointType.b3_wheelJoint:
                    {
                        ref B3WheelJoint joint = ref sim.uj.wheelJoint;
                        Vector2 perpImpulse = joint.linearImpulse;
                        float axialImpulse = joint.suspensionSpringImpulse + joint.lowerSuspensionImpulse - joint.upperSuspensionImpulse;
                        linearImpulse = MathF.Sqrt(perpImpulse.X * perpImpulse.X + perpImpulse.Y * perpImpulse.Y + axialImpulse * axialImpulse);
                    }
                    break;

                case B3JointType.b3_moverJoint:
                    linearImpulse = b3Length2(sim.uj.moverJoint.impulse);
                    break;

                case B3JointType.b3_pogoJoint:
                    linearImpulse = b3AbsFloat(sim.uj.pogoJoint.impulse);
                    break;

                case B3JointType.b3_tireJoint:
                    {
                        ref B3TireJoint joint = ref sim.uj.tireJoint;
                        Vector3 impulse = new Vector3(joint.suspensionImpulse + joint.stopImpulse, joint.lateralImpulse, joint.rollingImpulse);
                        linearImpulse = b3Length(impulse);
                    }
                    break;

                case B3JointType.b3_motionLockJoint:
                    linearImpulse = b3Length(sim.uj.motionLockJoint.linearImpulse);
                    break;

                default:
                    break;
            }

            force = linearImpulse * invTimeStep;

            Vector3 torqueVector = b3GetJointSimTorque(world, ref sim);
            torque = b3Length(torqueVector);
        }

        public static Vector3 b3GetJointConstraintForce(B3World world, B3Joint joint)
        {
            ref B3JointSim @base = ref b3GetJointSim(world, joint);

            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    return b3Vec3_zero;

                case B3JointType.b3_distanceJoint:
                    return b3GetDistanceJointForce(world, ref @base);

                case B3JointType.b3_filterJoint:
                    return b3Vec3_zero;

                case B3JointType.b3_motorJoint:
                    return b3GetMotorJointForce(world, ref @base);

                case B3JointType.b3_prismaticJoint:
                    return b3GetPrismaticJointForce(world, ref @base);

                case B3JointType.b3_revoluteJoint:
                    return b3GetRevoluteJointForce(world, ref @base);

                case B3JointType.b3_sphericalJoint:
                    return b3GetSphericalJointForce(world, ref @base);

                case B3JointType.b3_weldJoint:
                    return b3GetWeldJointForce(world, ref @base);

                case B3JointType.b3_wheelJoint:
                    return b3GetWheelJointForce(world, ref @base);

                case B3JointType.b3_moverJoint:
                    return b3GetMoverJointForce(world, ref @base);

                case B3JointType.b3_pogoJoint:
                    return b3GetPogoJointForce(world, ref @base);

                case B3JointType.b3_tireJoint:
                    return b3GetTireJointForce(world, ref @base);

                case B3JointType.b3_motionLockJoint:
                    return b3GetMotionLockJointForce(world, ref @base);

                default:
                    B3_ASSERT(false);
                    return b3Vec3_zero;
            }
        }

        public static Vector3 b3GetJointConstraintTorque(B3World world, B3Joint joint)
        {
            return b3GetJointSimTorque(world, ref b3GetJointSim(world, joint));
        }

        /// <summary>
        /// Get the current constraint force for this joint
        /// </summary>
        public static Vector3 b3Joint_GetConstraintForce(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return b3GetJointConstraintForce(world, joint);
        }

        /// <summary>
        /// Get the current constraint torque for this joint
        /// </summary>
        public static Vector3 b3Joint_GetConstraintTorque(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            return b3GetJointConstraintTorque(world, joint);
        }

        /// <summary>
        /// Get the current linear separation error for this joint. Does not consider admissible movement.
        /// Usually in meters.
        /// </summary>
        public static float b3Joint_GetLinearSeparation(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);

            B3WorldTransform xfA = b3GetBodyTransform(world, joint.edges[0].bodyId);
            B3WorldTransform xfB = b3GetBodyTransform(world, joint.edges[1].bodyId);

            B3Pos pA = b3TransformWorldPoint(xfA, @base.localFrameA.p);
            B3Pos pB = b3TransformWorldPoint(xfB, @base.localFrameB.p);
            Vector3 dp = b3SubPos(pB, pA);

            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    return 0.0f;

                case B3JointType.b3_distanceJoint:
                    {
                        ref B3DistanceJoint distanceJoint = ref @base.uj.distanceJoint;
                        float length = b3Length(dp);
                        if (distanceJoint.enableSpring)
                        {
                            if (distanceJoint.enableLimit)
                            {
                                if (length < distanceJoint.minLength)
                                {
                                    return distanceJoint.minLength - length;
                                }

                                if (length > distanceJoint.maxLength)
                                {
                                    return length - distanceJoint.maxLength;
                                }

                                return 0.0f;
                            }

                            return 0.0f;
                        }

                        return b3AbsFloat(length - distanceJoint.length);
                    }
                    break;

                case B3JointType.b3_motorJoint:
                    return 0.0f;

                case B3JointType.b3_moverJoint:
                    return 0.0f;

                case B3JointType.b3_pogoJoint:
                    return 0.0f;

                case B3JointType.b3_tireJoint:
                    return 0.0f;

                case B3JointType.b3_filterJoint:
                    return 0.0f;

                case B3JointType.b3_motionLockJoint:
                    {
                        ref B3MotionLockJoint motionLockJoint = ref @base.uj.motionLockJoint;
                        Vector3 localDelta = b3InvRotateVector(b3MulQuat(xfA.q, @base.localFrameA.q), dp);
                        localDelta.X = motionLockJoint.lockLinear[0] ? localDelta.X : 0.0f;
                        localDelta.Y = motionLockJoint.lockLinear[1] ? localDelta.Y : 0.0f;
                        localDelta.Z = motionLockJoint.lockLinear[2] ? localDelta.Z : 0.0f;
                        return b3Length(localDelta);
                    }
                    break;

                case B3JointType.b3_prismaticJoint:
                    {
                        ref B3PrismaticJoint prismaticJoint = ref @base.uj.prismaticJoint;
                        Vector3 axisA = b3RotateVector(xfA.q, b3Vec3_axisX);
                        Vector3 perpA = b3Perp(axisA);
                        float perpendicularSeparation = b3AbsFloat(b3Dot(perpA, dp));
                        float limitSeparation = 0.0f;

                        if (prismaticJoint.enableLimit)
                        {
                            float translation = b3Dot(axisA, dp);
                            if (translation < prismaticJoint.lowerTranslation)
                            {
                                limitSeparation = prismaticJoint.lowerTranslation - translation;
                            }

                            if (prismaticJoint.upperTranslation < translation)
                            {
                                limitSeparation = translation - prismaticJoint.upperTranslation;
                            }
                        }

                        return MathF.Sqrt(perpendicularSeparation * perpendicularSeparation + limitSeparation * limitSeparation);
                    }
                    break;

                case B3JointType.b3_revoluteJoint:
                    return b3Length(dp);

                case B3JointType.b3_sphericalJoint:
                    return b3Length(dp);

                case B3JointType.b3_weldJoint:
                    {
                        ref B3WeldJoint weldJoint = ref @base.uj.weldJoint;
                        if (weldJoint.linearHertz == 0.0f)
                        {
                            return b3Length(dp);
                        }

                        return 0.0f;
                    }
                    break;

                case B3JointType.b3_wheelJoint:
                    {
                        ref B3WheelJoint wheelJoint = ref @base.uj.wheelJoint;
                        Vector3 axisA = b3RotateVector(xfA.q, b3Vec3_axisX);
                        Vector3 perpA = b3Perp(axisA);
                        float perpendicularSeparation = b3AbsFloat(b3Dot(perpA, dp));
                        float limitSeparation = 0.0f;

                        if (wheelJoint.enableSuspensionLimit)
                        {
                            float translation = b3Dot(axisA, dp);
                            if (translation < wheelJoint.lowerSuspensionLimit)
                            {
                                limitSeparation = wheelJoint.lowerSuspensionLimit - translation;
                            }

                            if (wheelJoint.upperSuspensionLimit < translation)
                            {
                                limitSeparation = translation - wheelJoint.upperSuspensionLimit;
                            }
                        }

                        return MathF.Sqrt(perpendicularSeparation * perpendicularSeparation + limitSeparation * limitSeparation);
                    }
                    break;

                default:
                    B3_ASSERT(false);
                    return 0.0f;
            }
        }

        /// <summary>
        /// Get the current angular separation error for this joint. Does not consider admissible movement.
        /// Usually in radians.
        /// </summary>
        public static float b3Joint_GetAngularSeparation(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            B3Joint joint = b3GetJointFullId(world, jointId);
            ref B3JointSim @base = ref b3GetJointSim(world, joint);

            B3WorldTransform xfA = b3GetBodyTransform(world, joint.edges[0].bodyId);
            B3WorldTransform xfB = b3GetBodyTransform(world, joint.edges[1].bodyId);

            B3Quat relQ = b3InvMulQuat(xfA.q, xfB.q);

            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    {
                        // Remove hinge angle
                        relQ.v.Z = 0.0f;
                        return b3GetQuatAngle(relQ);
                    }
                    break;

                case B3JointType.b3_distanceJoint:
                    return 0.0f;

                case B3JointType.b3_motorJoint:
                    return 0.0f;

                case B3JointType.b3_moverJoint:
                    return 0.0f;

                case B3JointType.b3_pogoJoint:
                    return 0.0f;

                case B3JointType.b3_tireJoint:
                    return 0.0f;

                case B3JointType.b3_filterJoint:
                    return 0.0f;

                case B3JointType.b3_motionLockJoint:
                    {
                        if (@base.uj.motionLockJoint.lockRotationXY == false)
                        {
                            return 0.0f;
                        }

                        Vector3 axisA = b3RotateVector(b3MulQuat(xfA.q, @base.localFrameA.q), b3Vec3_axisZ);
                        Vector3 axisB = b3RotateVector(b3MulQuat(xfB.q, @base.localFrameB.q), b3Vec3_axisZ);
                        return b3Atan2(b3Length(b3Cross(axisA, axisB)), b3Dot(axisA, axisB));
                    }
                    break;

                case B3JointType.b3_prismaticJoint:
                    return b3GetQuatAngle(relQ);

                case B3JointType.b3_revoluteJoint:
                    {
                        ref B3RevoluteJoint revoluteJoint = ref @base.uj.revoluteJoint;
                        if (revoluteJoint.enableLimit)
                        {
                            float angle = b3GetTwistAngle(relQ);
                            if (angle < revoluteJoint.lowerAngle)
                            {
                                return b3GetQuatAngle(relQ);
                            }

                            if (revoluteJoint.upperAngle < angle)
                            {
                                return b3GetQuatAngle(relQ);
                            }
                        }

                        // Remove hinge angle
                        relQ.v.Z = 0.0f;
                        return b3GetQuatAngle(relQ);
                    }
                    break;

                case B3JointType.b3_sphericalJoint:
                    {
                        ref B3SphericalJoint sphericalJoint = ref @base.uj.sphericalJoint;
                        float sum = 0.0f;
                        if (sphericalJoint.enableConeLimit)
                        {
                            float swingAngle = b3GetSwingAngle(relQ);
                            sum += b3MaxFloat(0.0f, swingAngle - sphericalJoint.coneAngle);
                        }

                        if (sphericalJoint.enableTwistLimit)
                        {
                            float twistAngle = b3GetTwistAngle(relQ);
                            sum += b3MaxFloat(0.0f, sphericalJoint.lowerTwistAngle - twistAngle);
                            sum += b3MaxFloat(0.0f, twistAngle - sphericalJoint.upperTwistAngle);
                        }

                        return sum;
                    }
                    break;

                case B3JointType.b3_weldJoint:
                    {
                        ref B3WeldJoint weldJoint = ref @base.uj.weldJoint;
                        if (weldJoint.angularHertz == 0.0f)
                        {
                            return b3GetQuatAngle(relQ);
                        }

                        return 0.0f;
                    }
                    break;

                case B3JointType.b3_wheelJoint:
                    B3_ASSERT(false);
                    return 0.0f;

                default:
                    B3_ASSERT(false);
                    return 0.0f;
            }
        }

        public static void b3PrepareJoint(ref B3JointSim joint, B3StepContext context)
        {
            // Clamp joint hertz based on the time step to reduce jitter.
            float hertz = b3MinFloat(joint.constraintHertz, 0.25f * context.inv_h);
            joint.constraintSoftness = b3MakeSoft(hertz, joint.constraintDampingRatio, context.h);

            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    b3PrepareParallelJoint(ref joint, context);
                    break;

                case B3JointType.b3_distanceJoint:
                    b3PrepareDistanceJoint(ref joint, context);
                    break;

                case B3JointType.b3_filterJoint:
                    break;

                case B3JointType.b3_motorJoint:
                    b3PrepareMotorJoint(ref joint, context);
                    break;

                case B3JointType.b3_prismaticJoint:
                    b3PreparePrismaticJoint(ref joint, context);
                    break;

                case B3JointType.b3_revoluteJoint:
                    b3PrepareRevoluteJoint(ref joint, context);
                    break;

                case B3JointType.b3_sphericalJoint:
                    b3PrepareSphericalJoint(ref joint, context);
                    break;

                case B3JointType.b3_weldJoint:
                    b3PrepareWeldJoint(ref joint, context);
                    break;

                case B3JointType.b3_wheelJoint:
                    b3PrepareWheelJoint(ref joint, context);
                    break;

                case B3JointType.b3_moverJoint:
                    b3PrepareMoverJoint(ref joint, context);
                    break;

                case B3JointType.b3_pogoJoint:
                    b3PreparePogoJoint(ref joint, context);
                    break;

                case B3JointType.b3_tireJoint:
                    b3PrepareTireJoint(ref joint, context);
                    break;

                case B3JointType.b3_motionLockJoint:
                    b3PrepareMotionLockJoint(ref joint, context);
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }
        }

        public static void b3WarmStartJoint(ref B3JointSim joint, B3StepContext context)
        {
            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    b3WarmStartParallelJoint(ref joint, context);
                    break;

                case B3JointType.b3_distanceJoint:
                    b3WarmStartDistanceJoint(ref joint, context);
                    break;

                case B3JointType.b3_filterJoint:
                    break;

                case B3JointType.b3_motorJoint:
                    b3WarmStartMotorJoint(ref joint, context);
                    break;

                case B3JointType.b3_prismaticJoint:
                    b3WarmStartPrismaticJoint(ref joint, context);
                    break;

                case B3JointType.b3_revoluteJoint:
                    b3WarmStartRevoluteJoint(ref joint, context);
                    break;

                case B3JointType.b3_sphericalJoint:
                    b3WarmStartSphericalJoint(ref joint, context);
                    break;

                case B3JointType.b3_weldJoint:
                    b3WarmStartWeldJoint(ref joint, context);
                    break;

                case B3JointType.b3_wheelJoint:
                    b3WarmStartWheelJoint(ref joint, context);
                    break;

                case B3JointType.b3_moverJoint:
                    b3WarmStartMoverJoint(ref joint, context);
                    break;

                case B3JointType.b3_pogoJoint:
                    b3WarmStartPogoJoint(ref joint, context);
                    break;

                case B3JointType.b3_tireJoint:
                    b3WarmStartTireJoint(ref joint, context);
                    break;

                case B3JointType.b3_motionLockJoint:
                    b3WarmStartMotionLockJoint(ref joint, context);
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }
        }

        public static void b3SolveJoint(ref B3JointSim joint, B3StepContext context, bool useBias)
        {
            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    b3SolveParallelJoint(ref joint, context);
                    break;

                case B3JointType.b3_distanceJoint:
                    b3SolveDistanceJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_filterJoint:
                    break;

                case B3JointType.b3_motorJoint:
                    b3SolveMotorJoint(ref joint, context);
                    break;

                case B3JointType.b3_prismaticJoint:
                    b3SolvePrismaticJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_revoluteJoint:
                    b3SolveRevoluteJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_sphericalJoint:
                    b3SolveSphericalJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_weldJoint:
                    b3SolveWeldJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_wheelJoint:
                    b3SolveWheelJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_moverJoint:
                    b3SolveMoverJoint(ref joint, context);
                    break;

                case B3JointType.b3_pogoJoint:
                    b3SolvePogoJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_tireJoint:
                    b3SolveTireJoint(ref joint, context, useBias);
                    break;

                case B3JointType.b3_motionLockJoint:
                    b3SolveMotionLockJoint(ref joint, context, useBias);
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }
        }

        public static void b3PrepareJoints_Overflow(B3StepContext context)
        {
            B3ConstraintGraph graph = context.graph;
            Span<B3JointSim> joints = graph.colors[B3_OVERFLOW_INDEX].jointSims.data;
            int jointCount = graph.colors[B3_OVERFLOW_INDEX].jointSims.count;

            for (int i = 0; i < jointCount; ++i)
            {
                ref B3JointSim joint = ref joints[i];
                b3PrepareJoint(ref joint, context);
            }
        }

        public static void b3WarmStartJoints_Overflow(B3StepContext context)
        {
            B3ConstraintGraph graph = context.graph;
            Span<B3JointSim> joints = graph.colors[B3_OVERFLOW_INDEX].jointSims.data;
            int jointCount = graph.colors[B3_OVERFLOW_INDEX].jointSims.count;

            for (int i = 0; i < jointCount; ++i)
            {
                ref B3JointSim joint = ref joints[i];
                b3WarmStartJoint(ref joint, context);
            }
        }

        public static void b3SolveJoints_Overflow(B3StepContext context, bool useBias)
        {
            B3ConstraintGraph graph = context.graph;
            Span<B3JointSim> joints = graph.colors[B3_OVERFLOW_INDEX].jointSims.data;
            int jointCount = graph.colors[B3_OVERFLOW_INDEX].jointSims.count;

            for (int i = 0; i < jointCount; ++i)
            {
                ref B3JointSim joint = ref joints[i];
                b3SolveJoint(ref joint, context, useBias);
            }
        }

        public static void b3DrawJoint(B3DebugDraw draw, B3World world, B3Joint joint)
        {
            B3Body bodyA = b3Array_Get(ref world.bodies, joint.edges[0].bodyId);
            B3Body bodyB = b3Array_Get(ref world.bodies, joint.edges[1].bodyId);
            if (bodyA.setIndex == (int)B3SetType.b3_disabledSet || bodyB.setIndex == (int)B3SetType.b3_disabledSet)
            {
                return;
            }

            ref B3JointSim jointSim = ref b3GetJointSim(world, joint);

            B3WorldTransform transformA = b3GetBodyTransformQuick(world, bodyA);
            B3WorldTransform transformB = b3GetBodyTransformQuick(world, bodyB);
            B3Pos pA = b3TransformWorldPoint(transformA, jointSim.localFrameA.p);
            B3Pos pB = b3TransformWorldPoint(transformB, jointSim.localFrameB.p);

            B3HexColor color = B3HexColor.b3_colorDarkSeaGreen;

            float scale = b3MaxFloat(0.0001f, draw.jointScale * joint.drawScale);

            switch (joint.type)
            {
                case B3JointType.b3_parallelJoint:
                    b3DrawParallelJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_distanceJoint:
                    b3DrawDistanceJoint(draw, ref jointSim, transformA, transformB);
                    break;

                case B3JointType.b3_filterJoint:
                    draw.DrawSegmentFcn(pA, pB, B3HexColor.b3_colorGold, draw.context);
                    break;

                case B3JointType.b3_motorJoint:
                    draw.DrawSegmentFcn(pA, pB, B3HexColor.b3_colorPlum, draw.context);
                    draw.DrawPointFcn(pA, 8.0f, B3HexColor.b3_colorYellowGreen, draw.context);
                    draw.DrawPointFcn(pB, 8.0f, B3HexColor.b3_colorPlum, draw.context);
                    break;

                case B3JointType.b3_prismaticJoint:
                    b3DrawPrismaticJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_revoluteJoint:
                    b3DrawRevoluteJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_sphericalJoint:
                    b3DrawSphericalJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_weldJoint:
                    b3DrawWeldJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_wheelJoint:
                    b3DrawWheelJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_moverJoint:
                    b3DrawMoverJoint(draw, world, ref jointSim, transformA, transformB);
                    break;

                case B3JointType.b3_pogoJoint:
                    b3DrawPogoJoint(draw, world, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_tireJoint:
                    b3DrawTireJoint(draw, world, ref jointSim, transformA, transformB, scale);
                    break;

                case B3JointType.b3_motionLockJoint:
                    b3DrawMotionLockJoint(draw, ref jointSim, transformA, transformB, scale);
                    break;

                default:
                    draw.DrawSegmentFcn(transformA.p, pA, color, draw.context);
                    draw.DrawSegmentFcn(pA, pB, color, draw.context);
                    draw.DrawSegmentFcn(transformB.p, pB, color, draw.context);
                    break;
            }

            if (draw.drawGraphColors)
            {
                Span<B3HexColor> graphColors = [B3HexColor.b3_colorRed, B3HexColor.b3_colorOrange, B3HexColor.b3_colorYellow, B3HexColor.b3_colorGreen, B3HexColor.b3_colorCyan, B3HexColor.b3_colorBlue, B3HexColor.b3_colorViolet, B3HexColor.b3_colorPink, B3HexColor.b3_colorChocolate, B3HexColor.b3_colorGoldenRod, B3HexColor.b3_colorCoral, B3HexColor.b3_colorRosyBrown, B3HexColor.b3_colorAqua, B3HexColor.b3_colorPeru, B3HexColor.b3_colorLime, B3HexColor.b3_colorGold, B3HexColor.b3_colorPlum, B3HexColor.b3_colorSnow, B3HexColor.b3_colorTeal, B3HexColor.b3_colorKhaki, B3HexColor.b3_colorSalmon, B3HexColor.b3_colorPeachPuff, B3HexColor.b3_colorHoneyDew, B3HexColor.b3_colorBlack];

                int colorIndex = joint.colorIndex;
                if (colorIndex != B3_NULL_INDEX)
                {
                    B3Pos p = b3LerpPosition(pA, pB, 0.5f);
                    draw.DrawPointFcn(p, 5.0f, graphColors[colorIndex], draw.context);
                }
            }

            if (draw.drawJointExtras && joint.type != B3JointType.b3_moverJoint && joint.type != B3JointType.b3_pogoJoint && joint.type != B3JointType.b3_tireJoint)
            {
                Vector3 force = b3GetJointConstraintForce(world, joint);
                Vector3 torque = b3GetJointConstraintTorque(world, joint);
                B3Pos p = b3LerpPosition(pA, pB, 0.5f);

                draw.DrawSegmentFcn(p, b3OffsetPos(p, b3MulSV(draw.forceScale, force)), B3HexColor.b3_colorAzure, draw.context);

                string buffer;
                buffer = $"f = {b3Length(force):G6}, t = {b3Length(torque):G6}";
                draw.DrawStringFcn(p, buffer, B3HexColor.b3_colorAzure, draw.context);
            }
        }
    }
}
