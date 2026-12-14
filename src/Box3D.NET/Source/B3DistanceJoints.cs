// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Solvers;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3DistanceJoints
    {
        /// <summary>
        /// Set the rest length of a distance joint
        /// @param jointId The id for a distance joint
        /// @param length The new distance joint length
        /// </summary>
        public static void b3DistanceJoint_SetLength(B3JointId jointId, float length)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(length)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;

            joint.length = b3ClampFloat(length, B3_LINEAR_SLOP, B3_HUGE);
            joint.impulse = 0.0f;
            joint.lowerImpulse = 0.0f;
            joint.upperImpulse = 0.0f;
        }

        /// <summary>
        /// Get the rest length of a distance joint
        /// </summary>
        public static float b3DistanceJoint_GetLength(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            return joint.length;
        }

        /// <summary>
        /// Enable joint limit. The limit only works if the joint spring is enabled. Otherwise the joint is
        /// rigid and the limit has no effect.
        /// </summary>
        public static void b3DistanceJoint_EnableLimit(B3JointId jointId, bool enableLimit)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            joint.enableLimit = enableLimit;
        }

        /// <summary>
        /// Is the distance joint limit enabled?
        /// </summary>
        public static bool b3DistanceJoint_IsLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            return joint.uj.distanceJoint.enableLimit;
        }

        /// <summary>
        /// Set the minimum and maximum length parameters of a distance joint
        /// </summary>
        public static void b3DistanceJoint_SetLengthRange(B3JointId jointId, float minLength, float maxLength)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(minLength)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(maxLength)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;

            minLength = b3ClampFloat(minLength, B3_LINEAR_SLOP, B3_HUGE);
            maxLength = b3ClampFloat(maxLength, B3_LINEAR_SLOP, B3_HUGE);
            joint.minLength = b3MinFloat(minLength, maxLength);
            joint.maxLength = b3MaxFloat(minLength, maxLength);
            joint.impulse = 0.0f;
            joint.lowerImpulse = 0.0f;
            joint.upperImpulse = 0.0f;
        }

        /// <summary>
        /// Get the distance joint minimum length
        /// </summary>
        public static float b3DistanceJoint_GetMinLength(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            return joint.minLength;
        }

        /// <summary>
        /// Get the distance joint maximum length
        /// </summary>
        public static float b3DistanceJoint_GetMaxLength(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            return joint.maxLength;
        }

        /// <summary>
        /// Get the current length of a distance joint
        /// </summary>
        public static float b3DistanceJoint_GetCurrentLength(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);

            B3World world = b3GetUnlockedWorld(jointId.world0);
            if (world == null)
            {
                return 0.0f;
            }

            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);

            B3Pos pA = b3TransformWorldPoint(transformA, @base.localFrameA.p);
            B3Pos pB = b3TransformWorldPoint(transformB, @base.localFrameB.p);
            Vector3 d = b3SubPos(pB, pA);
            float length = b3Length(d);
            return length;
        }

        /// <summary>
        /// Enable/disable the distance joint spring. When disabled the distance joint is rigid.
        /// </summary>
        public static void b3DistanceJoint_EnableSpring(B3JointId jointId, bool enableSpring)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            @base.uj.distanceJoint.enableSpring = enableSpring;
        }

        /// <summary>
        /// Is the distance joint spring enabled?
        /// </summary>
        public static bool b3DistanceJoint_IsSpringEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            return @base.uj.distanceJoint.enableSpring;
        }

        /// <summary>
        /// Set the force range for the spring.
        /// </summary>
        public static void b3DistanceJoint_SetSpringForceRange(B3JointId jointId, float lowerForce, float upperForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(lowerForce)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(upperForce)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(lowerForce <= upperForce) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            @base.uj.distanceJoint.lowerSpringForce = lowerForce;
            @base.uj.distanceJoint.upperSpringForce = upperForce;
        }

        /// <summary>
        /// Get the force range for the spring.
        /// </summary>
        public static void b3DistanceJoint_GetSpringForceRange(B3JointId jointId, ref float lowerForce, ref float upperForce)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            lowerForce = @base.uj.distanceJoint.lowerSpringForce;
            upperForce = @base.uj.distanceJoint.upperSpringForce;
        }

        /// <summary>
        /// Set the spring stiffness in Hertz
        /// </summary>
        public static void b3DistanceJoint_SetSpringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            @base.uj.distanceJoint.hertz = hertz;
        }

        /// <summary>
        /// Set the spring damping ratio, non-dimensional
        /// </summary>
        public static void b3DistanceJoint_SetSpringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            @base.uj.distanceJoint.dampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the spring Hertz
        /// </summary>
        public static float b3DistanceJoint_GetSpringHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            return joint.hertz;
        }

        /// <summary>
        /// Get the spring damping ratio
        /// </summary>
        public static float b3DistanceJoint_GetSpringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            return joint.dampingRatio;
        }

        /// <summary>
        /// Enable/disable the distance joint motor
        /// </summary>
        public static void b3DistanceJoint_EnableMotor(B3JointId jointId, bool enableMotor)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            if (enableMotor != joint.uj.distanceJoint.enableMotor)
            {
                joint.uj.distanceJoint.enableMotor = enableMotor;
                joint.uj.distanceJoint.motorImpulse = 0.0f;
            }
        }

        /// <summary>
        /// Is the distance joint motor enabled?
        /// </summary>
        public static bool b3DistanceJoint_IsMotorEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            return joint.uj.distanceJoint.enableMotor;
        }

        /// <summary>
        /// Set the distance joint motor speed, usually in meters per second
        /// </summary>
        public static void b3DistanceJoint_SetMotorSpeed(B3JointId jointId, float motorSpeed)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(motorSpeed)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            joint.uj.distanceJoint.motorSpeed = motorSpeed;
        }

        /// <summary>
        /// Get the distance joint motor speed, usually in meters per second
        /// </summary>
        public static float b3DistanceJoint_GetMotorSpeed(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            return joint.uj.distanceJoint.motorSpeed;
        }

        /// <summary>
        /// Get the distance joint current motor force, usually in newtons
        /// </summary>
        public static float b3DistanceJoint_GetMotorForce(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            return world.inv_h * @base.uj.distanceJoint.motorImpulse;
        }

        /// <summary>
        /// Set the distance joint maximum motor force, usually in newtons
        /// </summary>
        public static void b3DistanceJoint_SetMaxMotorForce(B3JointId jointId, float force)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(force)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            joint.uj.distanceJoint.maxMotorForce = force;
        }

        /// <summary>
        /// Get the distance joint maximum motor force, usually in newtons
        /// </summary>
        public static float b3DistanceJoint_GetMaxMotorForce(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_distanceJoint);
            return joint.uj.distanceJoint.maxMotorForce;
        }

        public static Vector3 b3GetDistanceJointForce(B3World world, ref B3JointSim @base)
        {
            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;

            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);

            B3Pos pA = b3TransformWorldPoint(transformA, @base.localFrameA.p);
            B3Pos pB = b3TransformWorldPoint(transformB, @base.localFrameB.p);
            Vector3 d = b3SubPos(pB, pA);
            Vector3 axis = b3Normalize(d);
            float force = (joint.impulse + joint.lowerImpulse - joint.upperImpulse + joint.motorImpulse) * world.inv_h;
            return b3MulSV(force, axis);
        }

        public static void b3PrepareDistanceJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_distanceJoint);

            // chase body id to the solver set where the body lives
            int idA = @base.bodyIdA;
            int idB = @base.bodyIdB;

            B3World world = context.world;
            B3Body bodyA = b3Array_Get(ref world.bodies, idA);
            B3Body bodyB = b3Array_Get(ref world.bodies, idB);

            B3_ASSERT(bodyA.setIndex == (int)B3SetType.b3_awakeSet || bodyB.setIndex == (int)B3SetType.b3_awakeSet);

            B3SolverSet setA = b3GetFixedSolverSet(world, bodyA.setIndex);
            B3SolverSet setB = b3GetFixedSolverSet(world, bodyB.setIndex);

            int localIndexA = bodyA.localIndex;
            int localIndexB = bodyB.localIndex;

            ref B3BodySim bodySimA = ref b3Array_Get(ref setA.bodySims, localIndexA);
            ref B3BodySim bodySimB = ref b3Array_Get(ref setB.bodySims, localIndexB);

            float mA = bodySimA.invMass;
            B3Matrix3 iA = bodySimA.invInertiaWorld;
            float mB = bodySimB.invMass;
            B3Matrix3 iB = bodySimB.invInertiaWorld;

            @base.invMassA = mA;
            @base.invMassB = mB;
            @base.invIA = iA;
            @base.invIB = iB;

            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;

            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // initial anchors in world space
            joint.anchorA = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.anchorB = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));
            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            Vector3 rA = joint.anchorA;
            Vector3 rB = joint.anchorB;
            Vector3 separation = b3Add(b3Sub(rB, rA), joint.deltaCenter);
            Vector3 axis = b3Normalize(separation);

            // compute effective mass
            Vector3 crA = b3Cross(rA, axis);
            Vector3 crB = b3Cross(rB, axis);
            float k = mA + mB + b3Dot(crA, b3MulMV(iA, crA)) + b3Dot(crB, b3MulMV(iB, crB));
            joint.axialMass = k > 0.0f ? 1.0f / k : 0.0f;

            joint.distanceSoftness = b3MakeSoft(joint.hertz, joint.dampingRatio, context.h);

            if (context.enableWarmStarting == false)
            {
                joint.impulse = 0.0f;
                joint.lowerImpulse = 0.0f;
                joint.upperImpulse = 0.0f;
                joint.motorImpulse = 0.0f;
            }
            else
            {
                // Clear impulses when features are disabled.
                bool soft = joint.enableSpring && (joint.minLength < joint.maxLength || joint.enableLimit == false);

                if (soft && (joint.hertz > 0.0f) == false)
                {
                    joint.impulse = 0.0f;
                }

                if (soft == false || joint.enableLimit == false)
                {
                    joint.lowerImpulse = 0.0f;
                    joint.upperImpulse = 0.0f;
                }

                if (soft == false || joint.enableMotor == false)
                {
                    joint.motorImpulse = 0.0f;
                }
            }
        }

        public static void b3WarmStartDistanceJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_distanceJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.anchorA);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.anchorB);

            Vector3 ds = b3Add(b3Sub(stateB.deltaPosition, stateA.deltaPosition), b3Sub(rB, rA));
            Vector3 separation = b3Add(joint.deltaCenter, ds);
            Vector3 axis = b3Normalize(separation);

            float axialImpulse = joint.impulse + joint.lowerImpulse - joint.upperImpulse + joint.motorImpulse;
            Vector3 P = b3MulSV(axialImpulse, axis);

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, P);
                stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(iA, b3Cross(rA, P)));
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, P);
                stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(iB, b3Cross(rB, P)));
            }
        }

        public static void b3SolveDistanceJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            B3_ASSERT(@base.type == B3JointType.b3_distanceJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            // current anchors
            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.anchorA);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.anchorB);

            // current separation
            Vector3 ds = b3Add(b3Sub(stateB.deltaPosition, stateA.deltaPosition), b3Sub(rB, rA));
            Vector3 separation = b3Add(joint.deltaCenter, ds);

            float length = b3Length(separation);
            Vector3 axis = b3Normalize(separation);

            // joint is soft if
            // - spring is enabled
            // - and (joint limit is disabled or limits are not equal)
            if (joint.enableSpring && (joint.minLength < joint.maxLength || joint.enableLimit == false))
            {
                // spring
                if (joint.hertz > 0.0f)
                {
                    // Cdot = dot(u, v + cross(w, r))
                    Vector3 vr = b3Add(b3Sub(vB, vA), b3Sub(b3Cross(wB, rB), b3Cross(wA, rA)));
                    float Cdot = b3Dot(axis, vr);
                    float C = length - joint.length;
                    float bias = joint.distanceSoftness.biasRate * C;

                    float m = joint.distanceSoftness.massScale * joint.axialMass;
                    float oldImpulse = joint.impulse;
                    float impulse = -m * (Cdot + bias) - joint.distanceSoftness.impulseScale * oldImpulse;
                    float h = context.h;
                    joint.impulse = b3ClampFloat(joint.impulse + impulse, joint.lowerSpringForce * h, joint.upperSpringForce * h);
                    impulse = joint.impulse - oldImpulse;

                    Vector3 P = b3MulSV(impulse, axis);
                    vA = b3MulSub(vA, mA, P);
                    wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
                    vB = b3MulAdd(vB, mB, P);
                    wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
                }

                if (joint.enableLimit)
                {
                    // lower limit
                    {
                        Vector3 vr = b3Add(b3Sub(vB, vA), b3Sub(b3Cross(wB, rB), b3Cross(wA, rA)));
                        float Cdot = b3Dot(axis, vr);

                        float C = length - joint.minLength;

                        float bias = 0.0f;
                        float massCoeff = 1.0f;
                        float impulseCoeff = 0.0f;
                        if (C > 0.0f)
                        {
                            // speculative
                            bias = C * context.inv_h;
                        }
                        else if (useBias)
                        {
                            bias = @base.constraintSoftness.biasRate * C;
                            massCoeff = @base.constraintSoftness.massScale;
                            impulseCoeff = @base.constraintSoftness.impulseScale;
                        }

                        float impulse = -massCoeff * joint.axialMass * (Cdot + bias) - impulseCoeff * joint.lowerImpulse;
                        float newImpulse = b3MaxFloat(0.0f, joint.lowerImpulse + impulse);
                        impulse = newImpulse - joint.lowerImpulse;
                        joint.lowerImpulse = newImpulse;

                        Vector3 P = b3MulSV(impulse, axis);
                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
                    }

                    // upper
                    {
                        Vector3 vr = b3Add(b3Sub(vA, vB), b3Sub(b3Cross(wA, rA), b3Cross(wB, rB)));
                        float Cdot = b3Dot(axis, vr);

                        float C = joint.maxLength - length;

                        float bias = 0.0f;
                        float massScale = 1.0f;
                        float impulseScale = 0.0f;
                        if (C > 0.0f)
                        {
                            // speculative
                            bias = C * context.inv_h;
                        }
                        else if (useBias)
                        {
                            bias = @base.constraintSoftness.biasRate * C;
                            massScale = @base.constraintSoftness.massScale;
                            impulseScale = @base.constraintSoftness.impulseScale;
                        }

                        float impulse = -massScale * joint.axialMass * (Cdot + bias) - impulseScale * joint.upperImpulse;
                        float newImpulse = b3MaxFloat(0.0f, joint.upperImpulse + impulse);
                        impulse = newImpulse - joint.upperImpulse;
                        joint.upperImpulse = newImpulse;

                        Vector3 P = b3MulSV(-impulse, axis);
                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
                    }
                }

                if (joint.enableMotor)
                {
                    Vector3 vr = b3Add(b3Sub(vB, vA), b3Sub(b3Cross(wB, rB), b3Cross(wA, rA)));
                    float Cdot = b3Dot(axis, vr);
                    float impulse = joint.axialMass * (joint.motorSpeed - Cdot);
                    float oldImpulse = joint.motorImpulse;
                    float maxImpulse = context.h * joint.maxMotorForce;
                    joint.motorImpulse = b3ClampFloat(joint.motorImpulse + impulse, -maxImpulse, maxImpulse);
                    impulse = joint.motorImpulse - oldImpulse;

                    Vector3 P = b3MulSV(impulse, axis);
                    vA = b3MulSub(vA, mA, P);
                    wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
                    vB = b3MulAdd(vB, mB, P);
                    wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
                }
            }
            else
            {
                // rigid constraint
                Vector3 vr = b3Add(b3Sub(vB, vA), b3Sub(b3Cross(wB, rB), b3Cross(wA, rA)));
                float Cdot = b3Dot(axis, vr);

                float C = length - joint.length;

                float bias = 0.0f;
                float massScale = 1.0f;
                float impulseScale = 0.0f;
                if (useBias)
                {
                    bias = @base.constraintSoftness.biasRate * C;
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                float impulse = -massScale * joint.axialMass * (Cdot + bias) - impulseScale * joint.impulse;
                joint.impulse += impulse;

                Vector3 P = b3MulSV(impulse, axis);
                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
            }

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = vA;
                stateA.angularVelocity = wA;
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = vB;
                stateB.angularVelocity = wB;
            }
        }

        public static void b3DrawDistanceJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA, B3WorldTransform transformB)
        {
            B3_ASSERT(@base.type == B3JointType.b3_distanceJoint);

            ref B3DistanceJoint joint = ref @base.uj.distanceJoint;

            B3Pos pA = b3TransformWorldPoint(transformA, @base.localFrameA.p);
            B3Pos pB = b3TransformWorldPoint(transformB, @base.localFrameB.p);

            Vector3 axis = b3Normalize(b3SubPos(pB, pA));

            if (joint.minLength < joint.maxLength && joint.enableLimit)
            {
                B3Pos pMin = b3OffsetPos(pA, b3MulSV(joint.minLength, axis));
                B3Pos pMax = b3OffsetPos(pA, b3MulSV(joint.maxLength, axis));

                if (joint.minLength > B3_LINEAR_SLOP)
                {
                    draw.DrawPointFcn(pMin, 6.0f, B3HexColor.b3_colorLightGreen, draw.context);
                }

                if (joint.maxLength < B3_HUGE)
                {
                    draw.DrawPointFcn(pMax, 6.0f, B3HexColor.b3_colorRed, draw.context);
                }

                if (joint.minLength > B3_LINEAR_SLOP && joint.maxLength < B3_HUGE)
                {
                    draw.DrawSegmentFcn(pMin, pMax, B3HexColor.b3_colorGray, draw.context);
                }
            }

            draw.DrawSegmentFcn(pA, pB, B3HexColor.b3_colorWhite, draw.context);
            draw.DrawPointFcn(pA, 4.0f, B3HexColor.b3_colorWhite, draw.context);
            draw.DrawPointFcn(pB, 4.0f, B3HexColor.b3_colorWhite, draw.context);

            if (joint.hertz > 0.0f && joint.enableSpring)
            {
                B3Pos pRest = b3OffsetPos(pA, b3MulSV(joint.length, axis));
                draw.DrawPointFcn(pRest, 4.0f, B3HexColor.b3_colorBlue, draw.context);
            }
        }
    }
}
