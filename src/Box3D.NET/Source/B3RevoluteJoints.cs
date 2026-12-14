// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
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
    public static class B3RevoluteJoints
    {
        /// <summary>
        /// Enable/disable the revolute joint limit
        /// </summary>
        public static void b3RevoluteJoint_EnableLimit(B3JointId jointId, bool enableLimit)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            if (enableLimit != @base.uj.revoluteJoint.enableLimit)
            {
                @base.uj.revoluteJoint.lowerImpulse = 0.0f;
                @base.uj.revoluteJoint.upperImpulse = 0.0f;
            }
            @base.uj.revoluteJoint.enableLimit = enableLimit;
        }

        /// <summary>
        /// Is the revolute joint limit enabled?
        /// </summary>
        public static bool b3RevoluteJoint_IsLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.enableLimit;
        }

        /// <summary>
        /// Get the revolute joint lower limit in radians
        /// </summary>
        public static float b3RevoluteJoint_GetLowerLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.lowerAngle;
        }

        /// <summary>
        /// Get the revolute joint upper limit in radians
        /// </summary>
        public static float b3RevoluteJoint_GetUpperLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.upperAngle;
        }

        /// <summary>
        /// Set the revolute joint limits in radians
        /// </summary>
        public static void b3RevoluteJoint_SetLimits(B3JointId jointId, float lowerLimitRadians, float upperLimitRadians)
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

            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.lowerAngle = b3ClampFloat(lowerAngle, -0.99f * B3_PI, 0.99f * B3_PI);
            @base.uj.revoluteJoint.upperAngle = b3ClampFloat(upperAngle, -0.99f * B3_PI, 0.99f * B3_PI);
        }

        /// <summary>
        /// Get the revolute joint current angle in radians relative to the reference angle
        /// @see b3RevoluteJointDef::referenceAngle
        /// </summary>
        public static float b3RevoluteJoint_GetAngle(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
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
        /// Enable/disable the revolute joint spring
        /// </summary>
        public static void b3RevoluteJoint_EnableSpring(B3JointId jointId, bool enableSpring)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            if (enableSpring != @base.uj.revoluteJoint.enableSpring)
            {
                @base.uj.revoluteJoint.springImpulse = 0.0f;
            }
            @base.uj.revoluteJoint.enableSpring = enableSpring;
        }

        /// <summary>
        /// Is the revolute angular spring enabled?
        /// </summary>
        public static bool b3RevoluteJoint_IsSpringEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.enableSpring;
        }

        /// <summary>
        /// Set the revolute joint target angle in radians
        /// </summary>
        public static void b3RevoluteJoint_SetTargetAngle(B3JointId jointId, float targetRadians)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(targetRadians) && -B3_PI <= targetRadians && targetRadians <= B3_PI) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.targetAngle = targetRadians;
        }

        /// <summary>
        /// Get the revolute joint target angle in radians
        /// </summary>
        public static float b3RevoluteJoint_GetTargetAngle(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.targetAngle;
        }

        /// <summary>
        /// Set the revolute joint spring stiffness in Hertz
        /// </summary>
        public static void b3RevoluteJoint_SetSpringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.hertz = hertz;
        }

        /// <summary>
        /// Get the revolute joint spring stiffness in Hertz
        /// </summary>
        public static float b3RevoluteJoint_GetSpringHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.hertz;
        }

        /// <summary>
        /// Set the revolute joint spring damping ratio, non-dimensional
        /// </summary>
        public static void b3RevoluteJoint_SetSpringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.dampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the revolute joint spring damping ratio, non-dimensional
        /// </summary>
        public static float b3RevoluteJoint_GetSpringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.dampingRatio;
        }

        /// <summary>
        /// Set the maximum spring torque. Usually in newton-meters.
        /// </summary>
        public static void b3RevoluteJoint_SetMaxSpringTorque(B3JointId jointId, float torque)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(torque) && torque >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.maxSpringTorque = torque;
        }

        /// <summary>
        /// Get the maximum spring torque. Usually in newton-meters.
        /// </summary>
        public static float b3RevoluteJoint_GetMaxSpringTorque(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.maxSpringTorque;
        }

        /// <summary>
        /// Enable/disable a revolute joint motor
        /// </summary>
        public static void b3RevoluteJoint_EnableMotor(B3JointId jointId, bool enableMotor)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            if (enableMotor != @base.uj.revoluteJoint.enableMotor)
            {
                @base.uj.revoluteJoint.motorImpulse = 0.0f;
            }
            @base.uj.revoluteJoint.enableMotor = enableMotor;
        }

        /// <summary>
        /// Is the revolute joint motor enabled?
        /// </summary>
        public static bool b3RevoluteJoint_IsMotorEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.enableMotor;
        }

        /// <summary>
        /// Set the revolute joint motor speed in radians per second
        /// </summary>
        public static void b3RevoluteJoint_SetMotorSpeed(B3JointId jointId, float motorSpeed)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(motorSpeed)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.motorSpeed = motorSpeed;
        }

        /// <summary>
        /// Get the revolute joint motor speed in radians per second
        /// </summary>
        public static float b3RevoluteJoint_GetMotorSpeed(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.motorSpeed;
        }

        /// <summary>
        /// Set the revolute joint maximum motor torque, usually in newton-meters
        /// </summary>
        public static void b3RevoluteJoint_SetMaxMotorTorque(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce) && maxForce >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            @base.uj.revoluteJoint.maxMotorTorque = maxForce;
        }

        /// <summary>
        /// Get the revolute joint maximum motor torque, usually in newton-meters
        /// </summary>
        public static float b3RevoluteJoint_GetMaxMotorTorque(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return @base.uj.revoluteJoint.maxMotorTorque;
        }

        /// <summary>
        /// Get the revolute joint current motor torque, usually in newton-meters
        /// </summary>
        public static float b3RevoluteJoint_GetMotorTorque(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_revoluteJoint);
            return world.inv_h * @base.uj.revoluteJoint.motorImpulse;
        }

        public static Vector3 b3GetRevoluteJointForce(B3World world, ref B3JointSim @base)
        {
            Vector3 force = b3MulSV(world.inv_h, @base.uj.revoluteJoint.linearImpulse);
            return force;
        }

        public static Vector3 b3GetRevoluteJointTorque(B3World world, ref B3JointSim @base)
        {
            ref B3RevoluteJoint joint = ref @base.uj.revoluteJoint;

            float axialImpulse = joint.springImpulse + joint.motorImpulse + joint.lowerImpulse - joint.upperImpulse;
            Vector3 angularImpulse = b3Add(b3MulSV(joint.perpImpulse.X, joint.perpAxisX), b3MulSV(joint.perpImpulse.Y, joint.perpAxisY));
            angularImpulse = b3MulAdd(angularImpulse, axialImpulse, joint.rotationAxisZ);

            return b3MulSV(world.inv_h, angularImpulse);
        }

        public static void b3PrepareRevoluteJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_revoluteJoint);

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

            ref B3RevoluteJoint joint = ref @base.uj.revoluteJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            // Avoid round-off here as much as possible.
            // b3Vec3 pf = (xf.p - c) + rot(xf.q, f.p)
            // pf = xf.p - (xf.p + rot(xf.q, lc)) + rot(xf.q, f.p)
            // pf = rot(xf.q, f.p - lc)
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            {
                // Rotation axis is the z-axis of body A.
                Vector3 rotationAxisZ = b3RotateVector(joint.frameA.q, b3Vec3_axisZ);
                float k = b3Dot(rotationAxisZ, b3MulMV(invInertiaSum, rotationAxisZ));
                joint.axialMass = k > 0.0f ? 1.0f / k : 0.0f;
                joint.rotationAxisZ = rotationAxisZ;
            }

            B3Quat quatB = joint.frameB.q;
            if (b3DotQuat(joint.frameA.q, quatB) < 0.0f)
            {
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(joint.frameA.q, quatB);

            {
                // These are needed for warm starting
                joint.perpAxisX = b3MulSV(0.5f, b3RotateVector(joint.frameA.q, b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX))));
                joint.perpAxisY = b3MulSV(0.5f, b3RotateVector(joint.frameA.q, b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY))));
            }

            joint.springSoftness = b3MakeSoft(joint.hertz, joint.dampingRatio, context.h);

            if (context.enableWarmStarting == false)
            {
                joint.linearImpulse = b3Vec3_zero;
                joint.perpImpulse = Vector2.Zero;
                joint.motorImpulse = 0.0f;
                joint.springImpulse = 0.0f;
                joint.lowerImpulse = 0.0f;
                joint.upperImpulse = 0.0f;
            }
            else if (@base.fixedRotation)
            {
                joint.perpImpulse = Vector2.Zero;
                joint.motorImpulse = 0.0f;
                joint.springImpulse = 0.0f;
                joint.lowerImpulse = 0.0f;
                joint.upperImpulse = 0.0f;
            }
        }

        public static void b3WarmStartRevoluteJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_revoluteJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3RevoluteJoint joint = ref @base.uj.revoluteJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            float axialImpulse = joint.springImpulse + joint.motorImpulse + joint.lowerImpulse - joint.upperImpulse;
            Vector3 angularImpulse = b3Add(b3MulSV(joint.perpImpulse.X, joint.perpAxisX), b3MulSV(joint.perpImpulse.Y, joint.perpAxisY));
            angularImpulse = b3MulAdd(angularImpulse, axialImpulse, joint.rotationAxisZ);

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

        public static void b3SolveRevoluteJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3RevoluteJoint joint = ref @base.uj.revoluteJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            bool fixedRotation = @base.fixedRotation;
            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);
            B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);

            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the rotation angle in the range [-pi, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(quatA, quatB);

            if (fixedRotation == false && (joint.enableSpring || joint.enableMotor || joint.enableLimit))
            {
                Vector3 axis = joint.rotationAxisZ;
                Vector3 gA = b3MulMV(iA, axis);
                Vector3 gB = b3MulMV(iB, axis);
                float k = b3Dot(axis, b3Add(gA, gB));
                float axialCdot = b3Dot(b3Sub(wB, wA), axis);
                float axialImpulse = 0.0f;

                // Solve spring
                if (joint.enableSpring)
                {
                    // Get the substep relative rotation
                    float targetAngle = joint.targetAngle;
                    float angle = b3GetTwistAngle(relQ);
                    float c = b3UnwindAngle(angle - targetAngle);

                    float bias = joint.springSoftness.biasRate * c;
                    float massScale = joint.springSoftness.massScale;
                    float impulseScale = joint.springSoftness.impulseScale;

                    float maxImpulse = context.h * joint.maxSpringTorque;
                    float oldImpulse = joint.springImpulse;
                    float deltaImpulse = -massScale * joint.axialMass * (axialCdot + bias) - impulseScale * oldImpulse;
                    float newImpulse = oldImpulse + deltaImpulse;
                    if (newImpulse < -maxImpulse || maxImpulse < newImpulse)
                    {
                        newImpulse = b3ClampFloat(newImpulse, -maxImpulse, maxImpulse);
                        deltaImpulse = newImpulse - oldImpulse;
                    }
                    joint.springImpulse = newImpulse;

                    axialCdot += k * deltaImpulse;
                    axialImpulse += deltaImpulse;
                }

                if (joint.enableMotor)
                {
                    float cdot = axialCdot - joint.motorSpeed;
                    float oldImpulse = joint.motorImpulse;
                    float maxImpulse = joint.maxMotorTorque * context.h;
                    float deltaImpulse = b3ClampFloat(-joint.axialMass * cdot, -maxImpulse - oldImpulse, maxImpulse - oldImpulse);
                    joint.motorImpulse = oldImpulse + deltaImpulse;

                    axialCdot += k * deltaImpulse;
                    axialImpulse += deltaImpulse;
                }

                if (joint.enableLimit)
                {
                    float angle = b3GetTwistAngle(relQ);

                    // todo does an updated twist axis help?

                    // Lower limit
                    {
                        float c = angle - joint.lowerAngle;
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

                        float oldImpulse = joint.lowerImpulse;
                        float deltaImpulse = b3MaxFloat(-massScale * joint.axialMass * (axialCdot + bias) - impulseScale * oldImpulse, -oldImpulse);
                        joint.lowerImpulse = oldImpulse + deltaImpulse;

                        axialCdot += k * deltaImpulse;
                        axialImpulse += deltaImpulse;
                    }

                    // Upper limit
                    {
                        float c = joint.upperAngle - angle;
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
                        float cdot = -axialCdot;
                        float oldImpulse = joint.upperImpulse;
                        float deltaImpulse = b3MaxFloat(-massScale * joint.axialMass * (cdot + bias) - impulseScale * oldImpulse, -oldImpulse);
                        joint.upperImpulse = oldImpulse + deltaImpulse;

                        // sign flipped on applied impulse
                        axialImpulse -= deltaImpulse;
                    }
                }

                wA = b3MulSub(wA, axialImpulse, gA);
                wB = b3MulAdd(wB, axialImpulse, gB);
            }

            // Collinearity constraint
            if (fixedRotation == false)
            {
                Vector2 bias = Vector2.Zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;

                if (useBias)
                {
                    Vector2 c = new Vector2(relQ.v.X, relQ.v.Y);
                    bias = b3MulSV2(@base.constraintSoftness.biasRate, c);
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                // Collinearity constraint as 2-by-2
                Vector3 perpAxisX = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX))));
                Vector3 perpAxisY = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY))));
                joint.perpAxisX = perpAxisX;
                joint.perpAxisY = perpAxisY;

                B3Matrix3 invInertiaSum = b3AddMM(iA, iB);
                float kxx = b3Dot(perpAxisX, b3MulMV(invInertiaSum, perpAxisX));
                float kyy = b3Dot(perpAxisY, b3MulMV(invInertiaSum, perpAxisY));
                float kxy = b3Dot(perpAxisX, b3MulMV(invInertiaSum, perpAxisY));

                B3Matrix2 k = new B3Matrix2 { cx = new Vector2(kxx, kxy), cy = new Vector2(kxy, kyy) };

                Vector3 wRel = b3Sub(wB, wA);
                Vector2 cdot = new Vector2(b3Dot(wRel, perpAxisX), b3Dot(wRel, perpAxisY));
                Vector2 oldImpulse = joint.perpImpulse;
                Vector2 solution = b3Solve2(k, b3Add2(cdot, bias));
                Vector2 deltaImpulse = b3Sub2(b3MulSV2(-massScale, solution), b3MulSV2(impulseScale, oldImpulse));
                joint.perpImpulse = b3Add2(joint.perpImpulse, deltaImpulse);

                Vector3 angularImpulse = b3Add(b3MulSV(deltaImpulse.X, perpAxisX), b3MulSV(deltaImpulse.Y, perpAxisY));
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

                    Vector3 separation = b3Add(b3Add(b3Sub(dcB, dcA), b3Sub(rB, rA)), joint.deltaCenter);

                    bias = b3MulSV(@base.constraintSoftness.biasRate, separation);
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                Vector3 b = b3SolvePointConstraint(mA, mB, @base.invIA, @base.invIB, rA, rB, b3Add(cdot, bias));

                Vector3 impulse = b3Sub(b3MulSV(-massScale, b), b3MulSV(impulseScale, joint.linearImpulse));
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

        public static void b3DrawRevoluteJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);

            float length1 = 0.1f * scale;
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length1, b3RotateVector(frameA.q, b3Vec3_axisX))), B3HexColor.b3_colorRed, draw.context);
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length1, b3RotateVector(frameA.q, b3Vec3_axisY))), B3HexColor.b3_colorGreen, draw.context);
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length1, b3RotateVector(frameA.q, b3Vec3_axisZ))), B3HexColor.b3_colorBlue, draw.context);

            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);

            ref B3RevoluteJoint joint = ref @base.uj.revoluteJoint;
            const int kSliceCount = 16;

            // Twist limit
            if (joint.enableLimit)
            {
                B3Quat quatA = frameA.q;
                B3Quat quatB = frameB.q;

                if (b3DotQuat(quatA, quatB) < 0.0f)
                {
                    // this keeps the twist angle in the range [-pi, pi]
                    quatB = b3NegateQuat(quatB);
                }

                B3Quat relQ = b3InvMulQuat(quatA, quatB);

                float wedgeRadius = 0.2f * scale;
                for (int index = 0; index < kSliceCount; ++index)
                {
                    float t1 = (float)(index + 0) / kSliceCount;
                    float alpha1 = (1.0f - t1) * joint.lowerAngle + t1 * joint.upperAngle;
                    float t2 = (float)(index + 1) / kSliceCount;
                    float alpha2 = (1.0f - t2) * joint.lowerAngle + t2 * joint.upperAngle;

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
        }
    }
}
