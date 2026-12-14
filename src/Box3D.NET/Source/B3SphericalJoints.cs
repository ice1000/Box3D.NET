// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Solvers;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3SphericalJoints
    {
        /// <summary>
        /// Enable/disable the spherical joint cone limit
        /// </summary>
        public static void b3SphericalJoint_EnableConeLimit(B3JointId jointId, bool enableLimit)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            if (enableLimit != @base.uj.sphericalJoint.enableConeLimit)
            {
                @base.uj.sphericalJoint.swingImpulse = 0.0f;
            }
            @base.uj.sphericalJoint.enableConeLimit = enableLimit;
        }

        /// <summary>
        /// Is the spherical joint cone limit enabled?
        /// </summary>
        public static bool b3SphericalJoint_IsConeLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.enableConeLimit;
        }

        /// <summary>
        /// Get the spherical joint cone limit in radians
        /// </summary>
        public static float b3SphericalJoint_GetConeLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.coneAngle;
        }

        /// <summary>
        /// Set the spherical joint limits in radians
        /// </summary>
        public static void b3SphericalJoint_SetConeLimit(B3JointId jointId, float angleRadians)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(angleRadians) && 0.0f <= angleRadians && angleRadians <= 0.5f * B3_PI) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.coneAngle = angleRadians;
        }

        /// <summary>
        /// Get the spherical joint current cone angle in radians.
        /// </summary>
        public static float b3SphericalJoint_GetConeAngle(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);

            B3Quat quatA = b3MulQuat(transformA.q, @base.localFrameA.q);
            B3Quat quatB = b3MulQuat(transformB.q, @base.localFrameB.q);

            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the swing angle in the range [0, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(quatA, quatB);

            return b3GetSwingAngle(relQ);
        }

        /// <summary>
        /// Enable/disable the spherical joint limit
        /// </summary>
        public static void b3SphericalJoint_EnableTwistLimit(B3JointId jointId, bool enableLimit)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            if (enableLimit != @base.uj.sphericalJoint.enableTwistLimit)
            {
                @base.uj.sphericalJoint.lowerTwistImpulse = 0.0f;
                @base.uj.sphericalJoint.upperTwistImpulse = 0.0f;
            }
            @base.uj.sphericalJoint.enableTwistLimit = enableLimit;
        }

        /// <summary>
        /// Is the spherical joint limit enabled?
        /// </summary>
        public static bool b3SphericalJoint_IsTwistLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.enableTwistLimit;
        }

        /// <summary>
        /// Get the spherical joint lower limit in radians
        /// </summary>
        public static float b3SphericalJoint_GetLowerTwistLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.lowerTwistAngle;
        }

        /// <summary>
        /// Get the spherical joint upper limit in radians
        /// </summary>
        public static float b3SphericalJoint_GetUpperTwistLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.upperTwistAngle;
        }

        /// <summary>
        /// Set the spherical joint limits in radians
        /// </summary>
        public static void b3SphericalJoint_SetTwistLimits(B3JointId jointId, float lowerLimitRadians, float upperLimitRadians)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(lowerLimitRadians)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(upperLimitRadians)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);

            float lowerAngle = b3MinFloat(lowerLimitRadians, upperLimitRadians);
            float upperAngle = b3MaxFloat(lowerLimitRadians, upperLimitRadians);

            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.lowerTwistAngle = b3ClampFloat(lowerAngle, -0.99f * B3_PI, 0.99f * B3_PI);
            @base.uj.sphericalJoint.upperTwistAngle = b3ClampFloat(upperAngle, -0.99f * B3_PI, 0.99f * B3_PI);
        }

        /// <summary>
        /// Get the spherical joint current twist angle in radians.
        /// </summary>
        public static float b3SphericalJoint_GetTwistAngle(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);

            B3Quat quatA = b3MulQuat(transformA.q, @base.localFrameA.q);
            B3Quat quatB = b3MulQuat(transformB.q, @base.localFrameB.q);

            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the twist angle in the range [-pi, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(quatA, quatB);

            return b3GetTwistAngle(relQ);
        }

        /// <summary>
        /// Enable/disable the spherical joint spring
        /// </summary>
        public static void b3SphericalJoint_EnableSpring(B3JointId jointId, bool enableSpring)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            if (enableSpring != @base.uj.sphericalJoint.enableSpring)
            {
                @base.uj.sphericalJoint.springImpulse = b3Vec3_zero;
            }
            @base.uj.sphericalJoint.enableSpring = enableSpring;
        }

        /// <summary>
        /// Is the spherical angular spring enabled?
        /// </summary>
        public static bool b3SphericalJoint_IsSpringEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.enableSpring;
        }

        /// <summary>
        /// Set the spherical joint spring target rotation
        /// </summary>
        public static void b3SphericalJoint_SetTargetRotation(B3JointId jointId, B3Quat targetRotation)
        {
            if (B3_CHECK_INPUT(b3IsValidQuat(targetRotation)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.targetRotation = targetRotation;
        }

        /// <summary>
        /// Get the spherical joint spring target rotation
        /// </summary>
        public static B3Quat b3SphericalJoint_GetTargetRotation(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.targetRotation;
        }

        /// <summary>
        /// Set the spherical joint spring stiffness in Hertz
        /// </summary>
        public static void b3SphericalJoint_SetSpringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.hertz = hertz;
        }

        /// <summary>
        /// Get the spherical joint spring stiffness in Hertz
        /// </summary>
        public static float b3SphericalJoint_GetSpringHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.hertz;
        }

        /// <summary>
        /// Set the spherical joint spring damping ratio, non-dimensional
        /// </summary>
        public static void b3SphericalJoint_SetSpringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.dampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the spherical joint spring damping ratio, non-dimensional
        /// </summary>
        public static float b3SphericalJoint_GetSpringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.dampingRatio;
        }

        /// <summary>
        /// Enable/disable a spherical joint motor
        /// </summary>
        public static void b3SphericalJoint_EnableMotor(B3JointId jointId, bool enableMotor)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            if (enableMotor != @base.uj.sphericalJoint.enableMotor)
            {
                @base.uj.sphericalJoint.motorImpulse = b3Vec3_zero;
            }
            @base.uj.sphericalJoint.enableMotor = enableMotor;
        }

        /// <summary>
        /// Is the spherical joint motor enabled?
        /// </summary>
        public static bool b3SphericalJoint_IsMotorEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.enableMotor;
        }

        /// <summary>
        /// Set the spherical joint motor velocity in radians per second.
        /// </summary>
        public static void b3SphericalJoint_SetMotorVelocity(B3JointId jointId, Vector3 motorVelocity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(motorVelocity)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.motorVelocity = motorVelocity;
        }

        /// <summary>
        /// Get the spherical joint motor velocity in radians per second
        /// </summary>
        public static Vector3 b3SphericalJoint_GetMotorVelocity(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.motorVelocity;
        }

        /// <summary>
        /// Set the spherical joint maximum motor torque, usually in newton-meters
        /// </summary>
        public static void b3SphericalJoint_SetMaxMotorTorque(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce) && maxForce >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            @base.uj.sphericalJoint.maxMotorTorque = maxForce;
        }

        /// <summary>
        /// Get the spherical joint maximum motor torque, usually in newton-meters
        /// </summary>
        public static float b3SphericalJoint_GetMaxMotorTorque(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return @base.uj.sphericalJoint.maxMotorTorque;
        }

        /// <summary>
        /// Get the spherical joint current motor torque, usually in newton-meters
        /// </summary>
        public static Vector3 b3SphericalJoint_GetMotorTorque(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_sphericalJoint);
            return b3MulSV(world.inv_h, @base.uj.sphericalJoint.motorImpulse);
        }

        public static Vector3 b3GetSphericalJointForce(B3World world, ref B3JointSim @base)
        {
            Vector3 force = b3MulSV(world.inv_h, @base.uj.sphericalJoint.linearImpulse);
            return force;
        }

        public static Vector3 b3GetSphericalJointTorque(B3World world, ref B3JointSim @base)
        {
            ref B3SphericalJoint joint = ref @base.uj.sphericalJoint;
            Vector3 impulse = b3Add(joint.springImpulse, joint.motorImpulse);
            impulse = b3MulSub(impulse, joint.swingImpulse, joint.swingAxis);
            impulse = b3MulAdd(impulse, joint.lowerTwistImpulse - joint.upperTwistImpulse, joint.twistJacobian);
            return b3MulSV(world.inv_h, impulse);
        }

        public static void b3PrepareSphericalJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_sphericalJoint);

            B3World world = context.world;

            B3Body bodyA = b3Array_Get(ref world.bodies, @base.bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, @base.bodyIdB);

            B3_ASSERT(bodyA.setIndex == (int)B3SetType.b3_awakeSet || bodyB.setIndex == (int)B3SetType.b3_awakeSet);
            B3SolverSet setA = b3GetFixedSolverSet(world, bodyA.setIndex);
            B3SolverSet setB = b3GetFixedSolverSet(world, bodyB.setIndex);

            int localIndexA = bodyA.localIndex;
            int localIndexB = bodyB.localIndex;

            ref B3BodySim bodySimA = ref b3Array_Get(ref setA.bodySims, localIndexA);
            ref B3BodySim bodySimB = ref b3Array_Get(ref setB.bodySims, localIndexB);

            @base.invMassA = bodySimA.invMass;
            @base.invMassB = bodySimB.invMass;
            @base.invIA = bodySimA.invInertiaWorld;
            @base.invIB = bodySimB.invInertiaWorld;

            B3Matrix3 invInertiaSum = b3AddMM(@base.invIA, @base.invIB);
            @base.fixedRotation = b3Det(invInertiaSum) < 1000.0f * FLT_MIN;

            ref B3SphericalJoint joint = ref @base.uj.sphericalJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            // Cone axis is the z-axis of body A.
            Vector3 coneAxis = b3RotateVector(joint.frameA.q, b3Vec3_axisZ);

            // Twist axis is the z-axis of body B.
            Vector3 twistAxis = b3RotateVector(joint.frameB.q, b3Vec3_axisZ);

            if (joint.enableConeLimit)
            {
                // Swing axis may be zero
                Vector3 swingAxis = b3Normalize(b3Cross(coneAxis, twistAxis));
                float k = b3Dot(swingAxis, b3MulMV(invInertiaSum, swingAxis));
                joint.swingMass = k > 0.0f ? 1.0f / k : 0.0f;
                joint.swingAxis = swingAxis;
            }

            if (joint.enableTwistLimit)
            {
                B3Quat relQ = b3InvMulQuat(joint.frameA.q, joint.frameB.q);
                float tanThetaOver2 = MathF.Sqrt((relQ.v.X * relQ.v.X + relQ.v.Y * relQ.v.Y) / (relQ.v.Z * relQ.v.Z + relQ.s * relQ.s));

                // todo verify this Jacobian using a finite difference, unit test?
                Vector3 swingAxis = b3Normalize(b3Cross(coneAxis, twistAxis));
                Vector3 perpAxis = b3Cross(swingAxis, coneAxis);
                Vector3 twistJacobian = b3MulAdd(coneAxis, tanThetaOver2, perpAxis);
                float k = b3Dot(twistJacobian, b3MulMV(invInertiaSum, twistJacobian));
                joint.twistMass = k > 0.0f ? 1.0f / k : 0.0f;
                joint.twistJacobian = twistJacobian;
            }

            if (@base.fixedRotation == false)
            {
                joint.rotationMass = b3InvertMatrix(invInertiaSum);
            }
            else
            {
                joint.rotationMass = b3Mat3_zero;
            }

            joint.springSoftness = b3MakeSoft(joint.hertz, joint.dampingRatio, context.h);

            if (context.enableWarmStarting == false)
            {
                joint.linearImpulse = b3Vec3_zero;
                joint.motorImpulse = b3Vec3_zero;
                joint.springImpulse = b3Vec3_zero;
                joint.swingImpulse = 0.0f;
                joint.lowerTwistImpulse = 0.0f;
                joint.upperTwistImpulse = 0.0f;
            }
            else if (@base.fixedRotation)
            {
                joint.motorImpulse = b3Vec3_zero;
                joint.springImpulse = b3Vec3_zero;
                joint.swingImpulse = 0.0f;
                joint.lowerTwistImpulse = 0.0f;
                joint.upperTwistImpulse = 0.0f;
            }
        }

        public static void b3WarmStartSphericalJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_sphericalJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3SphericalJoint joint = ref @base.uj.sphericalJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            Vector3 angularImpulse = b3Add(joint.springImpulse, joint.motorImpulse);
            angularImpulse = b3MulSub(angularImpulse, joint.swingImpulse, joint.swingAxis);
            angularImpulse = b3MulAdd(angularImpulse, joint.lowerTwistImpulse - joint.upperTwistImpulse, joint.twistJacobian);

            vA = b3MulSub(vA, mA, joint.linearImpulse);
            wA = b3Sub(wA, b3MulMV(iA, b3Add(b3Cross(rA, joint.linearImpulse), angularImpulse)));

            vB = b3MulAdd(vB, mB, joint.linearImpulse);
            wB = b3Add(wB, b3MulMV(iB, b3Add(b3Cross(rB, joint.linearImpulse), angularImpulse)));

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

        public static void b3SolveSphericalJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3SphericalJoint joint = ref @base.uj.sphericalJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            bool fixedRotation = @base.fixedRotation;
            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);
            B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);

            B3Quat relQ = b3InvMulQuat(quatA, quatB);

            if (fixedRotation == false && (joint.enableSpring || joint.enableMotor || joint.enableTwistLimit || joint.enableConeLimit))
            {
                B3Matrix3 invInertiaSum = b3AddMM(iA, iB);
                Vector3 cdot = b3Sub(wB, wA);
                Vector3 angularImpulse = b3Vec3_zero;

                // Solve spring
                if (joint.enableSpring)
                {
                    // Rotation constraint error
                    Vector3 deltaRotation = b3DeltaQuatToRotation(relQ, joint.targetRotation);
                    Vector3 c = b3Neg(b3RotateVector(quatA, deltaRotation));

                    Vector3 bias = b3MulSV(joint.springSoftness.biasRate, c);
                    float massScale = joint.springSoftness.massScale;
                    float impulseScale = joint.springSoftness.impulseScale;

                    Vector3 impulse = b3MulSub(b3MulSV(-massScale, b3MulMV(joint.rotationMass, b3Add(cdot, bias))), impulseScale, joint.springImpulse);
                    joint.springImpulse = b3Add(joint.springImpulse, impulse);

                    cdot = b3Add(cdot, b3MulMV(invInertiaSum, impulse));
                    angularImpulse = b3Add(angularImpulse, impulse);
                }

                if (joint.enableMotor)
                {
                    // Motor velocity in joint frame A.
                    Vector3 motorVelocity = b3RotateVector(quatA, joint.motorVelocity);
                    Vector3 lambda = b3Neg(b3MulMV(joint.rotationMass, b3Sub(cdot, motorVelocity)));
                    Vector3 newImpulse = b3Add(joint.motorImpulse, lambda);
                    float length = b3Length(newImpulse);
                    float maxImpulse = joint.maxMotorTorque * context.h;
                    if (length > maxImpulse)
                    {
                        newImpulse = b3MulSV(maxImpulse / length, newImpulse);
                    }

                    lambda = b3Sub(newImpulse, joint.motorImpulse);
                    joint.motorImpulse = newImpulse;

                    cdot = b3Add(cdot, b3MulMV(invInertiaSum, lambda));
                    angularImpulse = b3Add(angularImpulse, lambda);
                }

                if (joint.enableTwistLimit)
                {
                    float twistAngle = b3GetTwistAngle(relQ);

                    // todo does an updated twist axis help?

                    Vector3 twistJacobian = joint.twistJacobian;
                    Vector3 twistResponse = b3MulMV(invInertiaSum, twistJacobian);

                    // Lower limit
                    {
                        float c = twistAngle - joint.lowerTwistAngle;
                        float bias = 0.0f;
                        float massScale = 1.0f;
                        float impulseScale = 0.0f;
                        if (c > 0.0f)
                        {
                            // speculation
                            bias = c * context.inv_h;
                        }
                        else if (useBias)
                        {
                            bias = @base.constraintSoftness.biasRate * c;
                            massScale = @base.constraintSoftness.massScale;
                            impulseScale = @base.constraintSoftness.impulseScale;
                        }

                        float twistCdot = b3Dot(cdot, twistJacobian);
                        float oldImpulse = joint.lowerTwistImpulse;
                        float deltaImpulse = b3MaxFloat(-massScale * joint.twistMass * (twistCdot + bias) - impulseScale * oldImpulse, -oldImpulse);
                        joint.lowerTwistImpulse = oldImpulse + deltaImpulse;

                        cdot = b3MulAdd(cdot, deltaImpulse, twistResponse);
                        angularImpulse = b3MulAdd(angularImpulse, deltaImpulse, twistJacobian);
                    }

                    // Upper limit
                    {
                        float c = joint.upperTwistAngle - twistAngle;
                        float bias = 0.0f;
                        float massScale = 1.0f;
                        float impulseScale = 0.0f;
                        if (c > 0.0f)
                        {
                            // speculation
                            bias = c * context.inv_h;
                        }
                        else if (useBias)
                        {
                            bias = @base.constraintSoftness.biasRate * c;
                            massScale = @base.constraintSoftness.massScale;
                            impulseScale = @base.constraintSoftness.impulseScale;
                        }

                        // sign flipped on Cdot
                        float twistCdot = -b3Dot(cdot, twistJacobian);
                        float oldImpulse = joint.upperTwistImpulse;
                        float deltaImpulse = b3MaxFloat(-massScale * joint.twistMass * (twistCdot + bias) - impulseScale * oldImpulse, -oldImpulse);
                        joint.upperTwistImpulse = oldImpulse + deltaImpulse;

                        // sign flipped on applied impulse
                        cdot = b3MulSub(cdot, deltaImpulse, twistResponse);
                        angularImpulse = b3MulSub(angularImpulse, deltaImpulse, twistJacobian);
                    }
                }

                if (joint.enableConeLimit)
                {
                    float swingAngle = b3GetSwingAngle(relQ);

                    // todo does an updated swing axis help?
                    // b3Vec3 axisA = b3RotateVector( quatA, b3Vec3_axisZ );
                    // b3Vec3 axisB = b3RotateVector( quatB, b3Vec3_axisZ );
                    // b3Vec3 swingAxis = b3Normalize( b3Cross( axisA, axisB ) );
                    // joint->swingAxis = swingAxis;

                    Vector3 swingAxis = joint.swingAxis;

                    float c = joint.coneAngle - swingAngle;
                    float bias = 0.0f;
                    float massScale = 1.0f;
                    float impulseScale = 0.0f;
                    if (c > 0.0f)
                    {
                        // speculation
                        bias = c * context.inv_h;
                    }
                    else if (useBias)
                    {
                        bias = @base.constraintSoftness.biasRate * c;
                        massScale = @base.constraintSoftness.massScale;
                        impulseScale = @base.constraintSoftness.impulseScale;
                    }

                    // sign flipped on Cdot
                    float swingCdot = -b3Dot(cdot, swingAxis);
                    float oldImpulse = joint.swingImpulse;
                    float deltaImpulse = b3MaxFloat(-massScale * joint.swingMass * (swingCdot + bias) - impulseScale * oldImpulse, -oldImpulse);
                    joint.swingImpulse = oldImpulse + deltaImpulse;

                    // sign flipped on applied impulse
                    angularImpulse = b3MulSub(angularImpulse, deltaImpulse, swingAxis);
                }

                wA = b3Sub(wA, b3MulMV(iA, angularImpulse));
                wB = b3Add(wB, b3MulMV(iB, angularImpulse));
            }

            // Solve point-to-point constraint
            {
                Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
                Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

                Vector3 cdot = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, rA));

                Vector3 bias = b3Vec3_zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;
                if (useBias)
                {
                    Vector3 dcA = stateA.deltaPosition;
                    Vector3 dcB = stateB.deltaPosition;

                    Vector3 separation = b3Add(b3Sub(dcB, dcA), b3Sub(rB, rA));
                    separation = b3Add(separation, joint.deltaCenter);

                    bias = b3MulSV(@base.constraintSoftness.biasRate, separation);
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                Vector3 b = b3SolvePointConstraint(mA, mB, @base.invIA, @base.invIB, rA, rB, b3Add(cdot, bias));

                Vector3 impulse = b3MulSub(b3MulSV(-massScale, b), impulseScale, joint.linearImpulse);
                joint.linearImpulse = b3Add(joint.linearImpulse, impulse);

                vA = b3MulSub(vA, mA, impulse);
                wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, impulse)));
                vB = b3MulAdd(vB, mB, impulse);
                wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, impulse)));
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

        public static void b3DrawSphericalJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);

            float length1 = 0.1f * scale;
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length1, b3RotateVector(frameA.q, b3Vec3_axisX))), B3HexColor.b3_colorRed, draw.context);
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length1, b3RotateVector(frameA.q, b3Vec3_axisY))), B3HexColor.b3_colorGreen, draw.context);
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length1, b3RotateVector(frameA.q, b3Vec3_axisZ))), B3HexColor.b3_colorBlue, draw.context);

            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);

            float length2 = 0.2f * scale;
            draw.DrawSegmentFcn(frameB.p, b3OffsetPos(frameB.p, b3MulSV(length2, b3RotateVector(frameB.q, b3Vec3_axisZ))), B3HexColor.b3_colorOrange, draw.context);

            ref B3SphericalJoint joint = ref @base.uj.sphericalJoint;
            const int kSliceCount = 16;

            // Twist limit
            if (joint.enableTwistLimit)
            {
                B3Quat quatA = frameA.q;
                B3Quat quatB = frameB.q;

                if (b3DotQuat(quatA, quatB) < 0.0f)
                {
                    // this keeps the twist angle in the range [-pi, pi]
                    quatB = b3NegateQuat(quatB);
                }

                B3Quat relQ = b3InvMulQuat(quatA, quatB);

                float wedgeRadius = 0.1f * scale;
                for (int index = 0; index < kSliceCount; ++index)
                {
                    float t1 = (float)(index + 0) / kSliceCount;
                    float alpha1 = (1.0f - t1) * joint.lowerTwistAngle + t1 * joint.upperTwistAngle;
                    float t2 = (float)(index + 1) / kSliceCount;
                    float alpha2 = (1.0f - t2) * joint.lowerTwistAngle + t2 * joint.upperTwistAngle;

                    Vector3 vertex1 = new Vector3(wedgeRadius * b3Cos(alpha1), wedgeRadius * b3Sin(alpha1), 0.0f);
                    Vector3 vertex2 = new Vector3(wedgeRadius * b3Cos(alpha2), wedgeRadius * b3Sin(alpha2), 0.0f);

                    if (index == 0)
                    {
                        draw.DrawSegmentFcn(frameA.p, b3TransformWorldPoint(frameA, vertex1), B3HexColor.b3_colorCyan, draw.context);
                    }

                    if (index == kSliceCount - 1)
                    {
                        draw.DrawSegmentFcn(b3TransformWorldPoint(frameA, vertex2), frameA.p, B3HexColor.b3_colorCyan, draw.context);
                    }
                    draw.DrawSegmentFcn(b3TransformWorldPoint(frameA, vertex1), b3TransformWorldPoint(frameA, vertex2), B3HexColor.b3_colorCyan, draw.context);
                }

                float twistAngle = b3GetTwistAngle(relQ);
                Vector3 p2 = new Vector3(wedgeRadius * b3Cos(twistAngle), wedgeRadius * b3Sin(twistAngle), 0.0f);
                draw.DrawSegmentFcn(frameA.p, b3TransformWorldPoint(frameA, p2), B3HexColor.b3_colorYellow, draw.context);
            }

            // Swing limit
            if (joint.enableConeLimit)
            {
                float radius = 0.1f * scale;
                float coneRadius = radius * b3Sin(joint.coneAngle);
                float coneHeight = radius * b3Cos(joint.coneAngle);

                for (int index = 0; index < kSliceCount; ++index)
                {
                    float phi1 = 2.0f * (index + 0) / kSliceCount * B3_PI;
                    float phi2 = 2.0f * (index + 1) / kSliceCount * B3_PI;

                    Vector3 vertex1 = new Vector3(coneRadius * b3Cos(phi1), coneRadius * b3Sin(phi1), coneHeight);
                    Vector3 vertex2 = new Vector3(coneRadius * b3Cos(phi2), coneRadius * b3Sin(phi2), coneHeight);

                    draw.DrawSegmentFcn(frameA.p, b3TransformWorldPoint(frameA, vertex1), B3HexColor.b3_colorCyan, draw.context);
                    draw.DrawSegmentFcn(b3TransformWorldPoint(frameA, vertex1), b3TransformWorldPoint(frameA, vertex2), B3HexColor.b3_colorCyan, draw.context);
                }
            }
        }
    }
}
