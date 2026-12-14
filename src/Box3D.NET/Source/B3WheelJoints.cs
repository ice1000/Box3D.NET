// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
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
    public static class B3WheelJoints
    {
        /// <summary>
        /// Enable/disable the wheel joint spring.
        /// </summary>
        public static void b3WheelJoint_EnableSuspension(B3JointId jointId, bool enableSpring)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);

            if (enableSpring != joint.uj.wheelJoint.enableSuspensionSpring)
            {
                joint.uj.wheelJoint.enableSuspensionSpring = enableSpring;
                joint.uj.wheelJoint.suspensionSpringImpulse = 0.0f;
            }
        }

        /// <summary>
        /// Is the wheel joint spring enabled?
        /// </summary>
        public static bool b3WheelJoint_IsSuspensionEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.enableSuspensionSpring;
        }

        /// <summary>
        /// Set the wheel joint stiffness in Hertz.
        /// </summary>
        public static void b3WheelJoint_SetSuspensionHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.suspensionHertz = hertz;
        }

        /// <summary>
        /// Get the wheel joint stiffness in Hertz.
        /// </summary>
        public static float b3WheelJoint_GetSuspensionHertz(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.suspensionHertz;
        }

        /// <summary>
        /// Set the wheel joint damping ratio, non-dimensional.
        /// </summary>
        public static void b3WheelJoint_SetSuspensionDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.suspensionDampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the wheel joint damping ratio, non-dimensional.
        /// </summary>
        public static float b3WheelJoint_GetSuspensionDampingRatio(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.suspensionDampingRatio;
        }

        /// <summary>
        /// Enable/disable the wheel joint limit.
        /// </summary>
        public static void b3WheelJoint_EnableSuspensionLimit(B3JointId jointId, bool enableLimit)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            if (joint.uj.wheelJoint.enableSuspensionLimit != enableLimit)
            {
                joint.uj.wheelJoint.lowerSuspensionImpulse = 0.0f;
                joint.uj.wheelJoint.upperSuspensionImpulse = 0.0f;
                joint.uj.wheelJoint.enableSuspensionLimit = enableLimit;
            }
        }

        /// <summary>
        /// Is the wheel joint limit enabled?
        /// </summary>
        public static bool b3WheelJoint_IsSuspensionLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.enableSuspensionLimit;
        }

        /// <summary>
        /// Get the wheel joint lower limit.
        /// </summary>
        public static float b3WheelJoint_GetLowerSuspensionLimit(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.lowerSuspensionLimit;
        }

        /// <summary>
        /// Get the wheel joint upper limit.
        /// </summary>
        public static float b3WheelJoint_GetUpperSuspensionLimit(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.upperSuspensionLimit;
        }

        /// <summary>
        /// Set the wheel joint limits.
        /// </summary>
        public static void b3WheelJoint_SetSuspensionLimits(B3JointId jointId, float lower, float upper)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(lower)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(upper)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(lower <= upper) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            if (lower != joint.uj.wheelJoint.lowerSuspensionLimit || upper != joint.uj.wheelJoint.upperSuspensionLimit)
            {
                joint.uj.wheelJoint.lowerSuspensionLimit = lower;
                joint.uj.wheelJoint.upperSuspensionLimit = upper;
                joint.uj.wheelJoint.lowerSuspensionImpulse = 0.0f;
                joint.uj.wheelJoint.upperSuspensionImpulse = 0.0f;
            }
        }

        /// <summary>
        /// Enable/disable the wheel joint motor.
        /// </summary>
        public static void b3WheelJoint_EnableSpinMotor(B3JointId jointId, bool enableMotor)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            if (joint.uj.wheelJoint.enableSpinMotor != enableMotor)
            {
                joint.uj.wheelJoint.spinImpulse = 0.0f;
                joint.uj.wheelJoint.enableSpinMotor = enableMotor;
            }
        }

        /// <summary>
        /// Is the wheel joint motor enabled?
        /// </summary>
        public static bool b3WheelJoint_IsSpinMotorEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.enableSpinMotor;
        }

        /// <summary>
        /// Set the wheel joint motor speed in radians per second.
        /// </summary>
        public static void b3WheelJoint_SetSpinMotorSpeed(B3JointId jointId, float motorSpeed)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(motorSpeed)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.spinSpeed = motorSpeed;
        }

        /// <summary>
        /// Get the wheel joint motor speed in radians per second.
        /// </summary>
        public static float b3WheelJoint_GetSpinMotorSpeed(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.spinSpeed;
        }

        /// <summary>
        /// Set the wheel joint maximum motor torque, usually in newton-meters.
        /// </summary>
        public static void b3WheelJoint_SetMaxSpinTorque(B3JointId jointId, float torque)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(torque)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.maxSpinTorque = torque;
        }

        /// <summary>
        /// Get the wheel joint maximum motor torque, usually in newton-meters.
        /// </summary>
        public static float b3WheelJoint_GetMaxSpinTorque(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.maxSpinTorque;
        }

        /// <summary>
        /// Enable/disable wheel steering. Steering allows the wheel to rotate about the suspension axis.
        /// </summary>
        public static void b3WheelJoint_EnableSteering(B3JointId jointId, bool flag)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            if (joint.uj.wheelJoint.enableSteering != flag)
            {
                joint.uj.wheelJoint.angularImpulse = Vector2.Zero;
                joint.uj.wheelJoint.steeringSpringImpulse = 0.0f;
                joint.uj.wheelJoint.lowerSteeringImpulse = 0.0f;
                joint.uj.wheelJoint.upperSteeringImpulse = 0.0f;
                joint.uj.wheelJoint.enableSteering = flag;
            }
        }

        /// <summary>
        /// Can the wheel steer?
        /// </summary>
        public static bool b3WheelJoint_IsSteeringEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.enableSteering;
        }

        /// <summary>
        /// Set the wheel joint steering stiffness in Hertz.
        /// </summary>
        public static void b3WheelJoint_SetSteeringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.steeringHertz = hertz;
        }

        /// <summary>
        /// Get the wheel joint steering stiffness in Hertz.
        /// </summary>
        public static float b3WheelJoint_GetSteeringHertz(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.steeringHertz;
        }

        /// <summary>
        /// Set the wheel joint steering damping ratio, non-dimensional.
        /// </summary>
        public static void b3WheelJoint_SetSteeringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.steeringDampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the wheel joint steering damping ratio, non-dimensional.
        /// </summary>
        public static float b3WheelJoint_GetSteeringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.steeringDampingRatio;
        }

        /// <summary>
        /// Set the wheel joint maximum steering torque in N*m.
        /// </summary>
        public static void b3WheelJoint_SetMaxSteeringTorque(B3JointId jointId, float maxTorque)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxTorque)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.maxSteeringTorque = maxTorque;
        }

        /// <summary>
        /// Get the wheel joint maximum steering torque in N*m.
        /// </summary>
        public static float b3WheelJoint_GetMaxSteeringTorque(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.maxSteeringTorque;
        }

        /// <summary>
        /// Enable/disable the wheel joint steering limit.
        /// </summary>
        public static void b3WheelJoint_EnableSteeringLimit(B3JointId jointId, bool flag)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            if (joint.uj.wheelJoint.enableSteeringLimit != flag)
            {
                joint.uj.wheelJoint.lowerSteeringImpulse = 0.0f;
                joint.uj.wheelJoint.upperSteeringImpulse = 0.0f;
                joint.uj.wheelJoint.enableSteeringLimit = flag;
            }
        }

        /// <summary>
        /// Is the wheel joint steering limit enabled?
        /// </summary>
        public static bool b3WheelJoint_IsSteeringLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.enableSteeringLimit;
        }

        /// <summary>
        /// Get the wheel joint lower steering limit in radians.
        /// </summary>
        public static float b3WheelJoint_GetLowerSteeringLimit(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.lowerSteeringLimit;
        }

        /// <summary>
        /// Get the wheel joint upper steering limit in radians.
        /// </summary>
        public static float b3WheelJoint_GetUpperSteeringLimit(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.upperSteeringLimit;
        }

        /// <summary>
        /// Set the wheel joint steering limits in radians.
        /// </summary>
        public static void b3WheelJoint_SetSteeringLimits(B3JointId jointId, float lowerRadians, float upperRadians)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(lowerRadians)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(upperRadians)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(lowerRadians <= upperRadians) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.lowerSteeringLimit = lowerRadians;
            joint.uj.wheelJoint.upperSteeringLimit = upperRadians;
        }

        /// <summary>
        /// Set the wheel joint target steering angle in radians.
        /// </summary>
        public static void b3WheelJoint_SetTargetSteeringAngle(B3JointId jointId, float radians)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(radians)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            joint.uj.wheelJoint.targetSteeringAngle = radians;
        }

        /// <summary>
        /// Get the wheel joint target steering angle in radians.
        /// </summary>
        public static float b3WheelJoint_GetTargetSteeringAngle(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return joint.uj.wheelJoint.targetSteeringAngle;
        }

        /// <summary>
        /// Get the current spin speed in radians per second.
        /// </summary>
        public static float b3WheelJoint_GetSpinSpeed(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);

            int idA = @base.bodyIdA;
            int idB = @base.bodyIdB;

            B3Body bodyA = b3Array_Get(ref world.bodies, idA);
            B3Body bodyB = b3Array_Get(ref world.bodies, idB);

            B3SolverSet setB = b3GetSolverSet(world, bodyB.setIndex);
            int localIndexB = bodyB.localIndex;
            ref B3BodySim bodySimB = ref b3Array_Get(ref setB.bodySims, localIndexB);

            B3Quat quatB = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            Vector3 spinAxis = b3RotateVector(quatB, b3Vec3_axisZ);

            Vector3 wA = b3Vec3_zero;
            ref B3BodyState stateA = ref b3GetBodyState(world, bodyA);
            if (!Unsafe.IsNullRef(ref stateA))
            {
                wA = stateA.angularVelocity;
            }

            Vector3 wB = b3Vec3_zero;
            ref B3BodyState stateB = ref b3GetBodyState(world, bodyB);
            if (!Unsafe.IsNullRef(ref stateB))
            {
                wB = stateB.angularVelocity;
            }

            float speed = b3Dot(b3Sub(wB, wA), spinAxis);
            return speed;
        }

        /// <summary>
        /// Get the wheel joint current motor torque, usually in newton-meters.
        /// </summary>
        public static float b3WheelJoint_GetSpinTorque(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return world.inv_h * joint.uj.wheelJoint.spinImpulse;
        }

        /// <summary>
        /// Get the current steering angle in radians.
        /// </summary>
        public static float b3WheelJoint_GetSteeringAngle(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);

            int idA = @base.bodyIdA;
            int idB = @base.bodyIdB;

            B3Body bodyA = b3Array_Get(ref world.bodies, idA);
            B3Body bodyB = b3Array_Get(ref world.bodies, idB);

            B3SolverSet setA = b3GetSolverSet(world, bodyA.setIndex);
            B3SolverSet setB = b3GetSolverSet(world, bodyB.setIndex);

            int localIndexA = bodyA.localIndex;
            int localIndexB = bodyB.localIndex;

            ref B3BodySim bodySimA = ref b3Array_Get(ref setA.bodySims, localIndexA);
            ref B3BodySim bodySimB = ref b3Array_Get(ref setB.bodySims, localIndexB);

            B3Quat quatA = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            B3Quat quatB = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);

            B3Matrix3 matrixA = b3MakeMatrixFromQuat(quatA);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(quatB);

            // Twist around x-axis
            float cs = b3Dot(matrixB.cz, matrixA.cz);
            float ss = -b3Dot(matrixB.cz, matrixA.cy);

            return b3Atan2(ss, cs);
        }

        /// <summary>
        /// Get the current steering torque in N*m.
        /// </summary>
        public static float b3WheelJoint_GetSteeringTorque(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_wheelJoint);
            return world.inv_h * joint.uj.wheelJoint.steeringSpringImpulse;
        }

        public static Vector3 b3GetWheelJointForce(B3World world, ref B3JointSim @base)
        {
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            ref B3WheelJoint joint = ref @base.uj.wheelJoint;

            // impulse in joint space
            Vector3 impulse = new Vector3(joint.suspensionSpringImpulse + joint.lowerSuspensionImpulse - joint.upperSuspensionImpulse, joint.linearImpulse.X, joint.linearImpulse.Y);

            // convert impulse to force
            Vector3 force = b3MulSV(world.inv_h, impulse);

            // convert to body space
            force = b3RotateVector(@base.localFrameA.q, force);

            // convert to world space
            force = b3RotateVector(transformA.q, force);
            return force;
        }

        public static Vector3 b3GetWheelJointTorque(B3World world, ref B3JointSim @base)
        {
            B3_ASSERT(@base.type == B3JointType.b3_wheelJoint);

            ref B3WheelJoint joint = ref @base.uj.wheelJoint;

            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);
            B3Quat quatA = b3MulQuat(transformA.q, @base.localFrameA.q);
            B3Quat quatB = b3MulQuat(transformB.q, @base.localFrameB.q);
            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                quatB = b3NegateQuat(quatB);
            }

            B3Matrix3 matrixA = b3MakeMatrixFromQuat(quatA);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(quatB);
            Vector3 spinAxis = matrixB.cz;

            Vector3 impulse = default;
            if (joint.enableSteering)
            {
                float cs = b3Dot(matrixB.cz, matrixA.cz);
                float ss = -b3Dot(matrixB.cz, matrixA.cy);
                float den = cs * cs + ss * ss;
                den = den > 0.0f ? 1.0f / den : 0.0f;
                Vector3 steeringAxis = b3MulSV(den, b3Cross(matrixB.cz, b3Sub(b3MulSV(-cs, matrixA.cy), b3MulSV(ss, matrixA.cz))));

                Vector3 perpAxis = b3Cross(spinAxis, matrixA.cx);
                float steeringImpulse = joint.steeringSpringImpulse + joint.lowerSteeringImpulse - joint.upperSteeringImpulse;
                impulse = b3Blend3(joint.angularImpulse.X, perpAxis, joint.spinImpulse, spinAxis, steeringImpulse, steeringAxis);
            }
            else
            {
                B3Quat relQ = b3InvMulQuat(quatA, quatB);
                Vector3 perpAxisX = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX))));
                Vector3 perpAxisY = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY))));
                impulse = b3Blend3(joint.angularImpulse.X, perpAxisX, joint.angularImpulse.Y, perpAxisY, joint.spinImpulse, spinAxis);
            }

            return b3MulSV(world.inv_h, impulse);
        }

        public static void b3PrepareWheelJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_wheelJoint);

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

            @base.invMassA = bodySimA.invMass;
            @base.invMassB = bodySimB.invMass;
            @base.invIA = bodySimA.invInertiaWorld;
            @base.invIB = bodySimB.invInertiaWorld;

            B3Matrix3 invInertiaSum = b3AddMM(@base.invIA, @base.invIB);
            @base.fixedRotation = b3Det(invInertiaSum) < 1000.0f * FLT_MIN;

            ref B3WheelJoint joint = ref @base.uj.wheelJoint;

            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            // Compute the initial center delta. Incremental position updates are relative to this.
            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            Vector3 rA = joint.frameA.p;
            Vector3 rB = joint.frameB.p;

            B3Matrix3 matrixA = b3MakeMatrixFromQuat(joint.frameA.q);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(joint.frameB.q);

            // todo use fresh effective masses in the sub-step to avoid divergence like I saw for the prismatic joint

            {
                Vector3 suspensionAxis = matrixA.cx;
                Vector3 rAn = b3Cross(rA, suspensionAxis);
                Vector3 rBn = b3Cross(rB, suspensionAxis);

                float k = @base.invMassA + @base.invMassB + b3Dot(rAn, b3MulMV(@base.invIA, rAn)) + b3Dot(rBn, b3MulMV(@base.invIB, rBn));
                joint.suspensionMass = k > 0.0f ? 1.0f / k : 0.0f;
            }

            joint.suspensionSoftness = b3MakeSoft(joint.suspensionHertz, joint.suspensionDampingRatio, context.h);
            joint.steeringSoftness = b3MakeSoft(joint.steeringHertz, joint.steeringDampingRatio, context.h);

            {
                // Rotation axis is the z-axis of body A.
                Vector3 spinAxis = matrixB.cz;
                float k = b3Dot(spinAxis, b3MulMV(invInertiaSum, spinAxis));
                joint.spinMass = k > 0.0f ? 1.0f / k : 0.0f;
            }

            {
                // Twist constraint around x-axis
                float cs = b3Dot(matrixB.cz, matrixA.cz);
                float ss = -b3Dot(matrixB.cz, matrixA.cy);
                float den = cs * cs + ss * ss;
                den = den > 0.0f ? 1.0f / den : 0.0f;
                Vector3 steeringAxis = b3MulSV(den, b3Cross(matrixB.cz, b3Sub(b3MulSV(-cs, matrixA.cy), b3MulSV(ss, matrixA.cz))));

                float k = b3Dot(steeringAxis, b3MulMV(invInertiaSum, steeringAxis));
                joint.steeringMass = k > 0.0f ? 1.0f / k : 0.0f;
            }

            if (context.enableWarmStarting == false)
            {
                joint.linearImpulse = Vector2.Zero;
                joint.angularImpulse = Vector2.Zero;
                joint.spinImpulse = 0.0f;
                joint.suspensionSpringImpulse = 0.0f;
                joint.lowerSuspensionImpulse = 0.0f;
                joint.upperSuspensionImpulse = 0.0f;
                joint.steeringSpringImpulse = 0.0f;
                joint.lowerSteeringImpulse = 0.0f;
                joint.upperSteeringImpulse = 0.0f;
            }
            else if (@base.fixedRotation)
            {
                joint.angularImpulse = Vector2.Zero;
                joint.spinImpulse = 0.0f;
                joint.steeringSpringImpulse = 0.0f;
                joint.lowerSteeringImpulse = 0.0f;
                joint.upperSteeringImpulse = 0.0f;
            }
        }

        public static void b3WarmStartWheelJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_wheelJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3WheelJoint joint = ref @base.uj.wheelJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            Vector3 d = b3Add(b3Add(b3Sub(stateB.deltaPosition, stateA.deltaPosition), joint.deltaCenter), b3Sub(rB, rA));

            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);
            B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);
            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the rotation angle in the range [-pi, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Matrix3 matrixA = b3MakeMatrixFromQuat(quatA);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(quatB);

            Vector3 sAx = b3Cross(b3Add(d, rA), matrixA.cx);
            Vector3 sBx = b3Cross(rB, matrixA.cx);
            Vector3 sAy = b3Cross(b3Add(d, rA), matrixA.cy);
            Vector3 sBy = b3Cross(rB, matrixA.cy);
            Vector3 sAz = b3Cross(b3Add(d, rA), matrixA.cz);
            Vector3 sBz = b3Cross(rB, matrixA.cz);

            float suspensionImpulse = joint.suspensionSpringImpulse + joint.lowerSuspensionImpulse - joint.upperSuspensionImpulse;

            float linearImpulseY = joint.linearImpulse.X;
            float linearImpulseZ = joint.linearImpulse.Y;
            float angularImpulseX = joint.angularImpulse.X;
            float angularImpulseY = joint.angularImpulse.Y;

            Vector3 linearImpulse = b3Blend3(suspensionImpulse, matrixA.cx, linearImpulseY, matrixA.cy, linearImpulseZ, matrixA.cz);
            Vector3 angularImpulseA = b3Blend3(suspensionImpulse, sAx, linearImpulseY, sAy, linearImpulseZ, sAz);
            Vector3 angularImpulseB = b3Blend3(suspensionImpulse, sBx, linearImpulseY, sBy, linearImpulseZ, sBz);
            Vector3 angularImpulse = default;

            Vector3 spinAxis = matrixB.cz;

            if (joint.enableSteering)
            {
                // Twist constraint around x-axis
                float cs = b3Dot(matrixB.cz, matrixA.cz);
                float ss = -b3Dot(matrixB.cz, matrixA.cy);
                float den = cs * cs + ss * ss;
                den = den > 0.0f ? 1.0f / den : 0.0f;
                Vector3 steeringAxis = b3MulSV(den, b3Cross(matrixB.cz, b3Sub(b3MulSV(-cs, matrixA.cy), b3MulSV(ss, matrixA.cz))));

                Vector3 perpAxis = b3Cross(spinAxis, matrixA.cx);
                float steeringImpulse = joint.steeringSpringImpulse + joint.lowerSteeringImpulse - joint.upperSteeringImpulse;
                angularImpulse = b3Blend3(angularImpulseX, perpAxis, joint.spinImpulse, spinAxis, steeringImpulse, steeringAxis);
            }
            else
            {
                B3Quat relQ = b3InvMulQuat(quatA, quatB);
                Vector3 perpAxisX = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX))));
                Vector3 perpAxisY = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY))));
                angularImpulse = b3Blend3(angularImpulseX, perpAxisX, angularImpulseY, perpAxisY, joint.spinImpulse, spinAxis);
            }

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, linearImpulse);
                stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(iA, b3Add(angularImpulseA, angularImpulse)));
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, linearImpulse);
                stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(iB, b3Add(angularImpulseB, angularImpulse)));
            }
        }

        public static void b3SolveWheelJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            B3_ASSERT(@base.type == B3JointType.b3_wheelJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3WheelJoint joint = ref @base.uj.wheelJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            bool fixedRotation = @base.fixedRotation;

            // current anchors
            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);
            B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);

            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the rotation angle in the range [-pi, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(quatA, quatB);
            B3Matrix3 matrixA = b3MakeMatrixFromQuat(quatA);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(quatB);

            // b3Vec3 spinAxis = b3RotateVector( quatB, b3Vec3_axisZ );

            Vector3 d = b3Add(b3Add(b3Sub(stateB.deltaPosition, stateA.deltaPosition), joint.deltaCenter), b3Sub(rB, rA));
            Vector3 sAx = b3Cross(b3Add(d, rA), matrixA.cx);
            Vector3 sBx = b3Cross(rB, matrixA.cx);
            Vector3 sAy = b3Cross(b3Add(d, rA), matrixA.cy);
            Vector3 sBy = b3Cross(rB, matrixA.cy);
            Vector3 sAz = b3Cross(b3Add(d, rA), matrixA.cz);
            Vector3 sBz = b3Cross(rB, matrixA.cz);

            float translation = b3Dot(matrixA.cx, d);

            // Steering param ib = cz_b, ia = cz_a, ja = -cy_a
            float cs = b3Dot(matrixB.cz, matrixA.cz);
            float ss = -b3Dot(matrixB.cz, matrixA.cy);
            float den = cs * cs + ss * ss;
            den = den > 0.0f ? 1.0f / den : 0.0f;
            Vector3 steeringAxis = b3MulSV(den, b3Cross(matrixB.cz, b3Sub(b3MulSV(-cs, matrixA.cy), b3MulSV(ss, matrixA.cz))));

            // motor constraint
            if (joint.enableSpinMotor && fixedRotation == false)
            {
                Vector3 spinAxis = matrixB.cz;
                float cdot = b3Dot(b3Sub(wB, wA), spinAxis) - joint.spinSpeed;
                float impulse = -joint.spinMass * cdot;
                float oldImpulse = joint.spinImpulse;
                float maxImpulse = context.h * joint.maxSpinTorque;
                joint.spinImpulse = b3ClampFloat(joint.spinImpulse + impulse, -maxImpulse, maxImpulse);
                impulse = joint.spinImpulse - oldImpulse;

                wA = b3Sub(wA, b3MulMV(iA, b3MulSV(impulse, spinAxis)));
                wB = b3Add(wB, b3MulMV(iB, b3MulSV(impulse, spinAxis)));
            }

            // suspension
            if (joint.enableSuspensionSpring)
            {
                // This is a real spring and should be applied even during relax
                float c = translation;
                float bias = joint.suspensionSoftness.biasRate * c;
                float massScale = joint.suspensionSoftness.massScale;
                float impulseScale = joint.suspensionSoftness.impulseScale;

                float cdot = b3Dot(matrixA.cx, b3Sub(vB, vA)) + b3Dot(sBx, wB) - b3Dot(sAx, wA);
                float impulse = -massScale * joint.suspensionMass * (cdot + bias) - impulseScale * joint.suspensionSpringImpulse;
                joint.suspensionSpringImpulse += impulse;

                Vector3 linearImpulse = b3MulSV(impulse, matrixA.cx);
                Vector3 angularImpulseA = b3MulSV(impulse, sAx);
                Vector3 angularImpulseB = b3MulSV(impulse, sBx);

                vA = b3MulSub(vA, mA, linearImpulse);
                wA = b3Sub(wA, b3MulMV(iA, angularImpulseA));
                vB = b3MulAdd(vB, mB, linearImpulse);
                wB = b3Add(wB, b3MulMV(iB, angularImpulseB));
            }

            // steering
            if (joint.enableSteering && fixedRotation == false)
            {
                float steeringAngle = b3Atan2(ss, cs);

                {
                    // This is a real spring and should be applied even during relax
                    float c = b3UnwindAngle(steeringAngle - joint.targetSteeringAngle);
                    float bias = joint.steeringSoftness.biasRate * c;
                    float massScale = joint.steeringSoftness.massScale;
                    float impulseScale = joint.steeringSoftness.impulseScale;

                    float cdot = b3Dot(steeringAxis, b3Sub(wB, wA));
                    float oldImpulse = joint.steeringSpringImpulse;
                    float impulse = -massScale * joint.steeringMass * (cdot + bias) - impulseScale * oldImpulse;
                    float maxImpulse = context.h * joint.maxSteeringTorque;
                    joint.steeringSpringImpulse = b3ClampFloat(oldImpulse + impulse, -maxImpulse, maxImpulse);
                    impulse = joint.steeringSpringImpulse - oldImpulse;

                    wA = b3Sub(wA, b3MulMV(iA, b3MulSV(impulse, steeringAxis)));
                    wB = b3Add(wB, b3MulMV(iB, b3MulSV(impulse, steeringAxis)));
                }

                if (joint.enableSteeringLimit)
                {
                    // Lower limit
                    {
                        float c = steeringAngle - joint.lowerSteeringLimit;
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

                        float cdot = b3Dot(steeringAxis, b3Sub(wB, wA));
                        float oldImpulse = joint.lowerSteeringImpulse;
                        float impulse = -massScale * joint.steeringMass * (cdot + bias) - impulseScale * oldImpulse;
                        joint.lowerSteeringImpulse = b3MaxFloat(oldImpulse + impulse, 0.0f);
                        impulse = joint.lowerSteeringImpulse - oldImpulse;

                        wA = b3Sub(wA, b3MulMV(iA, b3MulSV(impulse, steeringAxis)));
                        wB = b3Add(wB, b3MulMV(iB, b3MulSV(impulse, steeringAxis)));
                    }

                    // Upper limit
                    // Note: signs are flipped to keep c positive when the constraint is satisfied.
                    // This also keeps the impulse positive when the limit is active.
                    {
                        // sign flipped
                        float c = joint.upperSteeringLimit - steeringAngle;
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

                        // sign flipped on cdot
                        float cdot = b3Dot(steeringAxis, b3Sub(wA, wB));
                        float oldImpulse = joint.upperSteeringImpulse;
                        float impulse = -massScale * joint.steeringMass * (cdot + bias) - impulseScale * oldImpulse;
                        joint.upperSteeringImpulse = b3MaxFloat(oldImpulse + impulse, 0.0f);
                        impulse = joint.upperSteeringImpulse - oldImpulse;

                        // sign flipped on applied impulse
                        wA = b3Add(wA, b3MulMV(iA, b3MulSV(impulse, steeringAxis)));
                        wB = b3Sub(wB, b3MulMV(iB, b3MulSV(impulse, steeringAxis)));
                    }
                }
            }

            if (joint.enableSuspensionLimit)
            {
                // Lower limit
                {
                    float c = translation - joint.lowerSuspensionLimit;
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

                    float cdot = b3Dot(matrixA.cx, b3Sub(vB, vA)) + b3Dot(sBx, wB) - b3Dot(sAx, wA);
                    float impulse = -massScale * joint.suspensionMass * (cdot + bias) - impulseScale * joint.lowerSuspensionImpulse;
                    float oldImpulse = joint.lowerSuspensionImpulse;
                    joint.lowerSuspensionImpulse = b3MaxFloat(oldImpulse + impulse, 0.0f);
                    impulse = joint.lowerSuspensionImpulse - oldImpulse;

                    Vector3 linearImpulse = b3MulSV(impulse, matrixA.cx);
                    Vector3 angularImpulseA = b3MulSV(impulse, sAx);
                    Vector3 angularImpulseB = b3MulSV(impulse, sBx);

                    vA = b3MulSub(vA, mA, linearImpulse);
                    wA = b3Sub(wA, b3MulMV(iA, angularImpulseA));
                    vB = b3MulAdd(vB, mB, linearImpulse);
                    wB = b3Add(wB, b3MulMV(iB, angularImpulseB));
                }

                // Upper limit
                // Note: signs are flipped to keep c positive when the constraint is satisfied.
                // This also keeps the impulse positive when the limit is active.
                {
                    // sign flipped
                    float c = joint.upperSuspensionLimit - translation;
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

                    // sign flipped on cdot
                    float cdot = b3Dot(matrixA.cx, b3Sub(vA, vB)) + b3Dot(sAx, wA) - b3Dot(sBx, wB);
                    float impulse = -massScale * joint.suspensionMass * (cdot + bias) - impulseScale * joint.upperSuspensionImpulse;
                    float oldImpulse = joint.upperSuspensionImpulse;
                    joint.upperSuspensionImpulse = b3MaxFloat(oldImpulse + impulse, 0.0f);
                    impulse = joint.upperSuspensionImpulse - oldImpulse;

                    Vector3 linearImpulse = b3MulSV(impulse, matrixA.cx);
                    Vector3 angularImpulseA = b3MulSV(impulse, sAx);
                    Vector3 angularImpulseB = b3MulSV(impulse, sBx);

                    // sign flipped on applied impulse
                    vA = b3MulAdd(vA, mA, linearImpulse);
                    wA = b3Add(wA, b3MulMV(iA, angularImpulseA));
                    vB = b3MulSub(vB, mB, linearImpulse);
                    wB = b3Sub(wB, b3MulMV(iB, angularImpulseB));
                }
            }

            // Collinearity constraint
            if (fixedRotation == false)
            {
                if (joint.enableSteering == true)
                {
                    float bias = 0.0f;
                    float massScale = 1.0f;
                    float impulseScale = 0.0f;
                    if (useBias)
                    {
                        float c = b3Dot(matrixA.cx, matrixB.cz);

                        bias = @base.constraintSoftness.biasRate * c;
                        massScale = @base.constraintSoftness.massScale;
                        impulseScale = @base.constraintSoftness.impulseScale;
                    }

                    Vector3 u = b3Cross(matrixB.cz, matrixA.cx);
                    float cdot = b3Dot(b3Sub(wB, wA), u);

                    B3Matrix3 invInertiaSum = b3AddMM(iA, iB);
                    float k = b3Dot(u, b3MulMV(invInertiaSum, u));
                    float perpMass = k > 0.0f ? 1.0f / k : 0.0f;

                    float deltaImpulse = -massScale * perpMass * (cdot + bias) - impulseScale * joint.angularImpulse.X;
                    joint.angularImpulse.X += deltaImpulse;

                    wA = b3MulSub(wA, deltaImpulse, b3MulMV(iA, u));
                    wB = b3MulAdd(wB, deltaImpulse, b3MulMV(iB, u));
                }
                else
                {
                    Vector2 bias = Vector2.Zero;
                    float massScale = 1.0f;
                    float impulseScale = 0.0f;

                    if (useBias)
                    {
                        Vector2 c = new Vector2(relQ.v.X, relQ.v.Y);
                        bias = new Vector2(@base.constraintSoftness.biasRate * c.X, @base.constraintSoftness.biasRate * c.Y);
                        massScale = @base.constraintSoftness.massScale;
                        impulseScale = @base.constraintSoftness.impulseScale;
                    }

                    // Collinearity constraint as 2-by-2
                    Vector3 perpAxisX = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX))));
                    Vector3 perpAxisY = b3MulSV(0.5f, b3RotateVector(quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY))));

                    B3Matrix3 invInertiaSum = b3AddMM(iA, iB);
                    float kxx = b3Dot(perpAxisX, b3MulMV(invInertiaSum, perpAxisX));
                    float kyy = b3Dot(perpAxisY, b3MulMV(invInertiaSum, perpAxisY));
                    float kxy = b3Dot(perpAxisX, b3MulMV(invInertiaSum, perpAxisY));

                    B3Matrix2 k = new B3Matrix2 { cx = new Vector2(kxx, kxy), cy = new Vector2(kxy, kyy) };

                    Vector3 wRel = b3Sub(wB, wA);
                    Vector2 cdot = new Vector2(b3Dot(wRel, perpAxisX), b3Dot(wRel, perpAxisY));
                    Vector2 oldImpulse = joint.angularImpulse;
                    Vector2 cdotPlusBias = new Vector2(cdot.X + bias.X, cdot.Y + bias.Y);
                    Vector2 sol = b3Solve2(k, cdotPlusBias);
                    Vector2 deltaImpulse = new Vector2(-massScale * sol.X - impulseScale * oldImpulse.X, -massScale * sol.Y - impulseScale * oldImpulse.Y);
                    joint.angularImpulse = new Vector2(oldImpulse.X + deltaImpulse.X, oldImpulse.Y + deltaImpulse.Y);

                    Vector3 angularImpulse = b3Blend2(deltaImpulse.X, perpAxisX, deltaImpulse.Y, perpAxisY);
                    wA = b3Sub(wA, b3MulMV(iA, angularImpulse));
                    wB = b3Add(wB, b3MulMV(iB, angularImpulse));
                }
            }

            // Solve point-to-line constraint
            {
                Vector3 perpY = matrixA.cy;
                Vector3 perpZ = matrixA.cz;

                Vector2 bias = Vector2.Zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;
                if (useBias)
                {
                    Vector2 c = new Vector2(b3Dot(perpY, d), b3Dot(perpZ, d));
                    bias = new Vector2(@base.constraintSoftness.biasRate * c.X, @base.constraintSoftness.biasRate * c.Y);
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                Vector3 vRel = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, b3Add(rA, d)));
                Vector2 cdot = new Vector2(b3Dot(perpY, vRel), b3Dot(perpZ, vRel));

                //// K = [(1/m1 + 1/m2) * eye(2) - skew(r1) * invI1 * skew(r1) - skew(r2) * invI2 * skew(r2)]
                ///// Jx = [-perpX, -cross(d + rA, perpX), perpX, cross(rB, perpX)]

                float kyy = mA + mB + b3Dot(sAy, b3MulMV(iA, sAy)) + b3Dot(sBy, b3MulMV(iB, sBy));
                float kyz = b3Dot(sAy, b3MulMV(iA, sAz)) + b3Dot(sBy, b3MulMV(iB, sBz));
                float kzz = mA + mB + b3Dot(sAz, b3MulMV(iA, sAz)) + b3Dot(sBz, b3MulMV(iB, sBz));

                B3Matrix2 k = new B3Matrix2 { cx = new Vector2(kyy, kyz), cy = new Vector2(kyz, kzz) };

                Vector2 oldImpulse = joint.linearImpulse;
                Vector2 cdotPlusBias = new Vector2(cdot.X + bias.X, cdot.Y + bias.Y);
                Vector2 sol = b3Solve2(k, cdotPlusBias);
                Vector2 deltaImpulse = new Vector2(-massScale * sol.X - impulseScale * oldImpulse.X, -massScale * sol.Y - impulseScale * oldImpulse.Y);
                joint.linearImpulse = new Vector2(oldImpulse.X + deltaImpulse.X, oldImpulse.Y + deltaImpulse.Y);

                Vector3 linearImpulse = b3Blend2(deltaImpulse.X, perpY, deltaImpulse.Y, perpZ);

                vA = b3MulSub(vA, mA, linearImpulse);
                wA = b3Sub(wA, b3MulMV(iA, b3Blend2(deltaImpulse.X, sAy, deltaImpulse.Y, sAz)));
                vB = b3MulAdd(vB, mB, linearImpulse);
                wB = b3Add(wB, b3MulMV(iB, b3Blend2(deltaImpulse.X, sBy, deltaImpulse.Y, sBz)));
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

        public static void b3DrawWheelJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3_ASSERT(@base.type == B3JointType.b3_wheelJoint);

            ref B3WheelJoint joint = ref @base.uj.wheelJoint;

            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);
            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);

            B3Matrix3 matrixA = b3MakeMatrixFromQuat(frameA.q);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(frameB.q);

            draw.DrawSegmentFcn(frameA.p, frameB.p, B3HexColor.b3_colorBlue, draw.context);

            if (joint.enableSuspensionLimit)
            {
                B3Pos lower = b3OffsetPos(frameA.p, b3MulSV(joint.lowerSuspensionLimit, matrixA.cx));
                B3Pos upper = b3OffsetPos(frameA.p, b3MulSV(joint.upperSuspensionLimit, matrixA.cx));
                Vector3 perp = matrixA.cy;
                draw.DrawSegmentFcn(lower, upper, B3HexColor.b3_colorGray, draw.context);
                draw.DrawSegmentFcn(b3OffsetPos(lower, b3MulSV(-0.1f * scale, perp)), b3OffsetPos(lower, b3MulSV(0.1f * scale, perp)), B3HexColor.b3_colorGreen, draw.context);
                draw.DrawSegmentFcn(b3OffsetPos(upper, b3MulSV(-0.1f * scale, perp)), b3OffsetPos(upper, b3MulSV(0.1f * scale, perp)), B3HexColor.b3_colorRed, draw.context);
            }
            else
            {
                draw.DrawSegmentFcn(b3OffsetPos(frameA.p, b3MulSV(-1.0f * scale, matrixA.cx)), b3OffsetPos(frameA.p, b3MulSV(1.0f * scale, matrixA.cx)), B3HexColor.b3_colorGray, draw.context);
            }

            if (joint.enableSteering && joint.enableSteeringLimit)
            {
                // b3Quat quatA = frameA.q;
                // b3Quat quatB = frameB.q;

                // if ( b3DotQuat( quatA, quatB ) < 0.0f )
                //{
                //	// this keeps the twist angle in the range [-pi, pi]
                //	quatB = -quatB;
                // }

                // b3Quat relQ = b3InvMulQuat( quatA, quatB );

                B3WorldTransform frame = new B3WorldTransform { p = frameB.p, q = frameA.q };

                float radius = 0.5f * scale;
                int sliceCount = 16;
                float lower = joint.lowerSteeringLimit;
                float upper = joint.upperSteeringLimit;

                B3CosSin cs = b3ComputeCosSin(lower);
                B3CosSin delta = b3ComputeCosSin((upper - lower) / sliceCount);
                B3Pos vertex1 = b3TransformWorldPoint(frame, new Vector3(0.0f, -radius * cs.sine, radius * cs.cosine));

                for (int index = 0; index < sliceCount; ++index)
                {
                    float cosine = delta.cosine * cs.cosine - delta.sine * cs.sine;
                    float sine = delta.sine * cs.cosine + delta.cosine * cs.sine;
                    cs.cosine = cosine;
                    cs.sine = sine;

                    B3Pos vertex2 = b3TransformWorldPoint(frame, new Vector3(0.0f, -radius * cs.sine, radius * cs.cosine));

                    if (index == 0)
                    {
                        draw.DrawSegmentFcn(frame.p, vertex1, B3HexColor.b3_colorCyan, draw.context);
                    }

                    if (index == sliceCount - 1)
                    {
                        draw.DrawSegmentFcn(vertex2, frame.p, B3HexColor.b3_colorCyan, draw.context);
                    }
                    draw.DrawSegmentFcn(vertex1, vertex2, B3HexColor.b3_colorCyan, draw.context);

                    vertex1 = vertex2;
                }
            }

            draw.DrawSegmentFcn(b3OffsetPos(frameB.p, b3MulSV(-0.5f * scale, matrixB.cz)), b3OffsetPos(frameB.p, b3MulSV(0.5f * scale, matrixB.cz)), B3HexColor.b3_colorMagenta, draw.context);

            draw.DrawPointFcn(frameA.p, 5.0f, B3HexColor.b3_colorGray, draw.context);
            draw.DrawPointFcn(frameB.p, 5.0f, B3HexColor.b3_colorDimGray, draw.context);
        }
    }
}
