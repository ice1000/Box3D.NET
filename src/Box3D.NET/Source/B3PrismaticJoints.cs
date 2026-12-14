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
    public static class B3PrismaticJoints
    {
        /// <summary>
        /// Enable/disable a prismatic joint limit
        /// </summary>
        public static void b3PrismaticJoint_EnableLimit(B3JointId jointId, bool enableLimit)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            if (enableLimit != @base.uj.prismaticJoint.enableLimit)
            {
                @base.uj.prismaticJoint.lowerImpulse = 0.0f;
                @base.uj.prismaticJoint.upperImpulse = 0.0f;
            }
            @base.uj.prismaticJoint.enableLimit = enableLimit;
        }

        /// <summary>
        /// Is the prismatic joint limit enabled?
        /// </summary>
        public static bool b3PrismaticJoint_IsLimitEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.enableLimit;
        }

        /// <summary>
        /// Get the prismatic joint lower limit
        /// </summary>
        public static float b3PrismaticJoint_GetLowerLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.lowerTranslation;
        }

        /// <summary>
        /// Get the prismatic joint upper limit
        /// </summary>
        public static float b3PrismaticJoint_GetUpperLimit(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.upperTranslation;
        }

        /// <summary>
        /// Set the prismatic joint limits
        /// </summary>
        public static void b3PrismaticJoint_SetLimits(B3JointId jointId, float lower, float upper)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(lower)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(upper)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            float lowerAngle = b3MinFloat(lower, upper);
            float upperAngle = b3MaxFloat(lower, upper);

            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            @base.uj.prismaticJoint.lowerTranslation = lowerAngle;
            @base.uj.prismaticJoint.upperTranslation = upperAngle;
        }

        /// <summary>
        /// Get the current joint translation, usually in meters.
        /// </summary>
        public static float b3PrismaticJoint_GetTranslation(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);

            Vector3 jointAxis = b3RotateVector(@base.localFrameA.q, b3Vec3_axisX);
            jointAxis = b3RotateVector(transformA.q, jointAxis);

            Vector3 anchorA = b3RotateVector(transformA.q, @base.localFrameA.p);
            Vector3 anchorB = b3RotateVector(transformB.q, @base.localFrameB.p);
            Vector3 d = b3Add(b3SubPos(transformB.p, transformA.p), b3Sub(anchorB, anchorA));
            float translation = b3Dot(d, jointAxis);
            return translation;
        }

        /// <summary>
        /// Enable/disable the joint spring.
        /// </summary>
        public static void b3PrismaticJoint_EnableSpring(B3JointId jointId, bool enableSpring)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            if (enableSpring != @base.uj.prismaticJoint.enableSpring)
            {
                @base.uj.prismaticJoint.springImpulse = 0.0f;
            }
            @base.uj.prismaticJoint.enableSpring = enableSpring;
        }

        /// <summary>
        /// Is the prismatic joint spring enabled or not?
        /// </summary>
        public static bool b3PrismaticJoint_IsSpringEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.enableSpring;
        }

        /// <summary>
        /// Set the prismatic joint target translation. Usually in meters.
        /// </summary>
        public static void b3PrismaticJoint_SetTargetTranslation(B3JointId jointId, float targetTranslation)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(targetTranslation)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            @base.uj.prismaticJoint.targetTranslation = targetTranslation;
        }

        /// <summary>
        /// Get the prismatic joint target translation. Usually in meters.
        /// </summary>
        public static float b3PrismaticJoint_GetTargetTranslation(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.targetTranslation;
        }

        /// <summary>
        /// Set the prismatic joint stiffness in Hertz.
        /// This should usually be less than a quarter of the simulation rate. For example, if the
        /// simulation runs at 60Hz then the joint stiffness should be 15Hz or less.
        /// </summary>
        public static void b3PrismaticJoint_SetSpringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            @base.uj.prismaticJoint.hertz = hertz;
        }

        /// <summary>
        /// Get the prismatic joint stiffness in Hertz
        /// </summary>
        public static float b3PrismaticJoint_GetSpringHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.hertz;
        }

        /// <summary>
        /// Set the prismatic joint damping ratio (non-dimensional)
        /// </summary>
        public static void b3PrismaticJoint_SetSpringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            @base.uj.prismaticJoint.dampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the prismatic spring damping ratio (non-dimensional)
        /// </summary>
        public static float b3PrismaticJoint_GetSpringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.dampingRatio;
        }

        /// <summary>
        /// Enable/disable a prismatic joint motor
        /// </summary>
        public static void b3PrismaticJoint_EnableMotor(B3JointId jointId, bool enableMotor)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            if (enableMotor != @base.uj.prismaticJoint.enableMotor)
            {
                @base.uj.prismaticJoint.motorImpulse = 0.0f;
            }
            @base.uj.prismaticJoint.enableMotor = enableMotor;
        }

        /// <summary>
        /// Is the prismatic joint motor enabled?
        /// </summary>
        public static bool b3PrismaticJoint_IsMotorEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.enableMotor;
        }

        /// <summary>
        /// Set the prismatic joint motor speed, usually in meters per second
        /// </summary>
        public static void b3PrismaticJoint_SetMotorSpeed(B3JointId jointId, float motorSpeed)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(motorSpeed)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            @base.uj.prismaticJoint.motorSpeed = motorSpeed;
        }

        /// <summary>
        /// Get the prismatic joint motor speed, usually in meters per second
        /// </summary>
        public static float b3PrismaticJoint_GetMotorSpeed(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.motorSpeed;
        }

        /// <summary>
        /// Set the prismatic joint maximum motor force, usually in newtons
        /// </summary>
        public static void b3PrismaticJoint_SetMaxMotorForce(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce) && maxForce >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            @base.uj.prismaticJoint.maxMotorForce = maxForce;
        }

        /// <summary>
        /// Get the prismatic joint maximum motor force, usually in newtons
        /// </summary>
        public static float b3PrismaticJoint_GetMaxMotorForce(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return @base.uj.prismaticJoint.maxMotorForce;
        }

        /// <summary>
        /// Get the prismatic joint current motor force, usually in newtons
        /// </summary>
        public static float b3PrismaticJoint_GetMotorForce(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);
            return world.inv_h * @base.uj.prismaticJoint.motorImpulse;
        }

        /// <summary>
        /// Get the current joint translation speed, usually in meters per second.
        /// </summary>
        public static float b3PrismaticJoint_GetSpeed(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_prismaticJoint);

            B3Body bodyA = b3Array_Get(ref world.bodies, @base.bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, @base.bodyIdB);
            ref B3BodySim bodySimA = ref b3GetBodySim(world, bodyA);
            ref B3BodySim bodySimB = ref b3GetBodySim(world, bodyB);
            ref B3BodyState stateA = ref b3GetBodyState(world, bodyA);
            ref B3BodyState stateB = ref b3GetBodyState(world, bodyB);

            B3Quat qA = bodySimA.transform.q;
            B3Quat qB = bodySimB.transform.q;

            Vector3 axisA = b3RotateVector(qA, b3RotateVector(@base.localFrameA.q, b3Vec3_axisX));
            Vector3 rA = b3RotateVector(qA, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            Vector3 rB = b3RotateVector(qB, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            // Difference the centers in double so the speed stays exact far from the origin.
            Vector3 d = b3Add(b3SubPos(bodySimB.center, bodySimA.center), b3Sub(rB, rA));

            Vector3 vA = !Unsafe.IsNullRef(ref stateA) ? stateA.linearVelocity : b3Vec3_zero;
            Vector3 vB = !Unsafe.IsNullRef(ref stateB) ? stateB.linearVelocity : b3Vec3_zero;
            Vector3 wA = !Unsafe.IsNullRef(ref stateA) ? stateA.angularVelocity : b3Vec3_zero;
            Vector3 wB = !Unsafe.IsNullRef(ref stateB) ? stateB.angularVelocity : b3Vec3_zero;

            Vector3 vRel = b3Sub(b3Add(vB, b3Cross(wB, rB)), b3Add(vA, b3Cross(wA, rA)));

            // The axis moves with body A, so account for its rotation.
            float speed = b3Dot(d, b3Cross(wA, axisA)) + b3Dot(axisA, vRel);
            return speed;
        }

        public static Vector3 b3GetPrismaticJointForce(B3World world, ref B3JointSim @base)
        {
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            ref B3PrismaticJoint joint = ref @base.uj.prismaticJoint;

            // impulse in joint space
            Vector3 impulse = new Vector3(joint.motorImpulse + joint.lowerImpulse - joint.upperImpulse + joint.springImpulse, joint.perpImpulse.X, joint.perpImpulse.Y);

            // convert impulse to force
            Vector3 force = b3MulSV(world.inv_h, impulse);

            // convert to body space
            force = b3RotateVector(@base.localFrameA.q, force);

            // convert to world space
            force = b3RotateVector(transformA.q, force);
            return force;
        }

        public static Vector3 b3GetPrismaticJointTorque(B3World world, ref B3JointSim @base)
        {
            return b3MulSV(world.inv_h, @base.uj.prismaticJoint.angularImpulse);
        }

        public static void b3PreparePrismaticJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_prismaticJoint);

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

            ref B3PrismaticJoint joint = ref @base.uj.prismaticJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);
            joint.rotationMass = b3InvertMatrix(invInertiaSum);

            // Initial joint axes in world space
            B3Matrix3 matrixA = b3MakeMatrixFromQuat(joint.frameA.q);
            joint.jointAxis = matrixA.cx;
            joint.perpAxisY = matrixA.cy;
            joint.perpAxisZ = matrixA.cz;

            joint.springSoftness = b3MakeSoft(joint.hertz, joint.dampingRatio, context.h);

            if (context.enableWarmStarting == false)
            {
                joint.perpImpulse = Vector2.Zero;
                joint.angularImpulse = Vector3.Zero;
                joint.motorImpulse = 0.0f;
                joint.springImpulse = 0.0f;
                joint.lowerImpulse = 0.0f;
                joint.upperImpulse = 0.0f;
            }
            else if (@base.fixedRotation)
            {
                joint.angularImpulse = b3Vec3_zero;
            }
        }

        public static void b3WarmStartPrismaticJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_prismaticJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3PrismaticJoint joint = ref @base.uj.prismaticJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            // todo make this code and the wheel joint more similar

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);
            Vector3 d = b3Add(b3Add(b3Sub(stateB.deltaPosition, stateA.deltaPosition), joint.deltaCenter), b3Sub(rB, rA));
            Vector3 jointAxis = b3RotateVector(stateA.deltaRotation, joint.jointAxis);
            Vector3 sAx = b3Cross(b3Add(rA, d), jointAxis);
            Vector3 sBx = b3Cross(rB, jointAxis);

            Vector3 perpY = b3RotateVector(stateA.deltaRotation, joint.perpAxisY);
            Vector3 perpZ = b3RotateVector(stateA.deltaRotation, joint.perpAxisZ);
            Vector3 sAy = b3Cross(b3Add(rA, d), perpY);
            Vector3 sBy = b3Cross(rB, perpY);
            Vector3 sAz = b3Cross(b3Add(rA, d), perpZ);
            Vector3 sBz = b3Cross(rB, perpZ);

            float axialImpulse = joint.springImpulse + joint.motorImpulse + joint.lowerImpulse - joint.upperImpulse;
            Vector2 perpImpulse = joint.perpImpulse;

            Vector3 P = b3Blend3(axialImpulse, jointAxis, perpImpulse.X, perpY, perpImpulse.Y, perpZ);
            Vector3 LA = b3Add(b3Blend3(axialImpulse, sAx, perpImpulse.X, sAy, perpImpulse.Y, sAz), joint.angularImpulse);
            Vector3 LB = b3Add(b3Blend3(axialImpulse, sBx, perpImpulse.X, sBy, perpImpulse.Y, sBz), joint.angularImpulse);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;
            vA = b3MulSub(vA, mA, P);
            wA = b3Sub(wA, b3MulMV(iA, LA));
            vB = b3MulAdd(vB, mB, P);
            wB = b3Add(wB, b3MulMV(iB, LB));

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

        public static void b3SolvePrismaticJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3PrismaticJoint joint = ref @base.uj.prismaticJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            bool fixedRotation = @base.fixedRotation;
            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            Vector3 dcA = stateA.deltaPosition;
            Vector3 dcB = stateB.deltaPosition;
            Vector3 d = b3Add(b3Add(b3Sub(dcB, dcA), joint.deltaCenter), b3Sub(rB, rA));

            Vector3 jointAxis = b3RotateVector(stateA.deltaRotation, joint.jointAxis);
            Vector3 sAx = b3Cross(b3Add(rA, d), jointAxis);
            Vector3 sBx = b3Cross(rB, jointAxis);
            float jointTranslation = b3Dot(d, jointAxis);
            float targetTranslation = joint.targetTranslation;

            // The axial effective mass must be fresh to avoid divergence when the joint is stressed
            float ka = mA + mB + b3Dot(sAx, b3MulMV(iA, sAx)) + b3Dot(sBx, b3MulMV(iB, sBx));
            float axialMass = ka > 0.0f ? 1.0f / ka : 0.0f;

            // Solve spring
            if (joint.enableSpring)
            {
                // Get the substep relative rotation
                float c = jointTranslation - targetTranslation;

                float bias = joint.springSoftness.biasRate * c;
                float massScale = joint.springSoftness.massScale;
                float impulseScale = joint.springSoftness.impulseScale;

                Vector3 vRel = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, b3Add(rA, d)));
                float cdot = b3Dot(vRel, jointAxis);
                float deltaImpulse = -massScale * axialMass * (cdot + bias) - impulseScale * joint.springImpulse;
                joint.springImpulse += deltaImpulse;

                Vector3 P = b3MulSV(deltaImpulse, jointAxis);
                Vector3 LA = b3MulSV(deltaImpulse, sAx);
                Vector3 LB = b3MulSV(deltaImpulse, sBx);

                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, LA));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, LB));
            }

            if (joint.enableMotor)
            {
                Vector3 vRel = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, b3Add(rA, d)));
                float cdot = b3Dot(vRel, jointAxis) - joint.motorSpeed;

                float deltaImpulse = -axialMass * cdot;
                float newImpulse = joint.motorImpulse + deltaImpulse;
                float maxImpulse = joint.maxMotorForce * context.h;
                newImpulse = b3ClampFloat(newImpulse, -maxImpulse, maxImpulse);
                deltaImpulse = newImpulse - joint.motorImpulse;
                joint.motorImpulse = newImpulse;

                Vector3 P = b3MulSV(deltaImpulse, jointAxis);
                Vector3 LA = b3MulSV(deltaImpulse, sAx);
                Vector3 LB = b3MulSV(deltaImpulse, sBx);

                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, LA));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, LB));
            }

            if (joint.enableLimit)
            {
                float speculativeDistance = 0.25f * (joint.upperTranslation - joint.lowerTranslation);

                // Lower limit
                {
                    float C = jointTranslation - joint.lowerTranslation;

                    if (C < speculativeDistance)
                    {
                        float bias = 0.0f;
                        float massScale = 1.0f;
                        float impulseScale = 0.0f;
                        if (C > 0.0f)
                        {
                            // speculation
                            bias = C * context.inv_h;
                        }
                        else if (useBias)
                        {
                            bias = @base.constraintSoftness.biasRate * C;
                            massScale = @base.constraintSoftness.massScale;
                            impulseScale = @base.constraintSoftness.impulseScale;
                        }

                        Vector3 vRel = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, b3Add(rA, d)));
                        float cdot = b3Dot(vRel, jointAxis);
                        float oldImpulse = joint.lowerImpulse;
                        float deltaImpulse = -massScale * axialMass * (cdot + bias) - impulseScale * oldImpulse;
                        joint.lowerImpulse = b3MaxFloat(oldImpulse + deltaImpulse, 0.0f);
                        deltaImpulse = joint.lowerImpulse - oldImpulse;

                        Vector3 P = b3MulSV(deltaImpulse, jointAxis);
                        Vector3 LA = b3MulSV(deltaImpulse, sAx);
                        Vector3 LB = b3MulSV(deltaImpulse, sBx);

                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, LA));
                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, LB));
                    }
                    else
                    {
                        joint.lowerImpulse = 0.0f;
                    }
                }

                // Upper limit
                {
                    float C = joint.upperTranslation - jointTranslation;

                    if (C < speculativeDistance)
                    {
                        float bias = 0.0f;
                        float massScale = 1.0f;
                        float impulseScale = 0.0f;
                        if (C > 0.0f)
                        {
                            // speculation
                            bias = C * context.inv_h;
                        }
                        else if (useBias)
                        {
                            bias = @base.constraintSoftness.biasRate * C;
                            massScale = @base.constraintSoftness.massScale;
                            impulseScale = @base.constraintSoftness.impulseScale;
                        }

                        // sign flipped on Cdot
                        Vector3 vRel = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, b3Add(rA, d)));
                        float cdot = -b3Dot(vRel, jointAxis);
                        float oldImpulse = joint.upperImpulse;
                        float deltaImpulse = -massScale * axialMass * (cdot + bias) - impulseScale * oldImpulse;
                        joint.upperImpulse = b3MaxFloat(oldImpulse + deltaImpulse, 0.0f);

                        // sign flipped on applied impulse
                        float negDeltaImpulse = oldImpulse - joint.upperImpulse;
                        Vector3 P = b3MulSV(negDeltaImpulse, jointAxis);
                        Vector3 LA = b3MulSV(negDeltaImpulse, sAx);
                        Vector3 LB = b3MulSV(negDeltaImpulse, sBx);

                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, LA));
                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, LB));
                    }
                    else
                    {
                        joint.upperImpulse = 0.0f;
                    }
                }
            }

            // Rotation constraint
            if (fixedRotation == false)
            {
                Vector3 bias = Vector3.Zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;

                if (useBias)
                {
                    B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);
                    B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);

                    B3Quat relQ = b3InvMulQuat(quatA, quatB);
                    B3Quat targetQuat = b3Quat_identity;
                    Vector3 deltaRotation = b3DeltaQuatToRotation(relQ, targetQuat);
                    Vector3 c = b3Neg(b3RotateVector(quatA, deltaRotation));

                    bias = b3MulSV(@base.constraintSoftness.biasRate, c);
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                Vector3 cdot = b3Sub(wB, wA);
                Vector3 impulse = b3Sub(b3MulSV(-massScale, b3MulMV(joint.rotationMass, b3Add(cdot, bias))), b3MulSV(impulseScale, joint.angularImpulse));
                joint.angularImpulse = b3Add(joint.angularImpulse, impulse);

                wA = b3Sub(wA, b3MulMV(iA, impulse));
                wB = b3Add(wB, b3MulMV(iB, impulse));
            }

            // Solve point-to-line constraint
            {
                Vector3 perpY = b3RotateVector(stateA.deltaRotation, joint.perpAxisY);
                Vector3 perpZ = b3RotateVector(stateA.deltaRotation, joint.perpAxisZ);

                Vector2 bias = Vector2.Zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;
                if (useBias)
                {
                    Vector2 c = new Vector2(b3Dot(perpY, d), b3Dot(perpZ, d));
                    bias = b3MulSV2(@base.constraintSoftness.biasRate, c);
                    massScale = @base.constraintSoftness.massScale;
                    impulseScale = @base.constraintSoftness.impulseScale;
                }

                Vector3 vRel = b3Sub(b3Sub(b3Add(vB, b3Cross(wB, rB)), vA), b3Cross(wA, b3Add(rA, d)));
                Vector2 cdot = new Vector2(b3Dot(perpY, vRel), b3Dot(perpZ, vRel));

                // K = [(1/mA + 1/mB) * eye(2) - skew(rA) * invIA * skew(rA) - skew(rB) * invIB * skew(rB)]
                // Jx = [-perpX, -cross(d + rA, perpX), perpX, cross(rB, perpX)]
                Vector3 sAy = b3Cross(b3Add(rA, d), perpY);
                Vector3 sBy = b3Cross(rB, perpY);
                Vector3 sAz = b3Cross(b3Add(rA, d), perpZ);
                Vector3 sBz = b3Cross(rB, perpZ);

                float kyy = mA + mB + b3Dot(sAy, b3MulMV(iA, sAy)) + b3Dot(sBy, b3MulMV(iB, sBy));
                float kyz = b3Dot(sAy, b3MulMV(iA, sAz)) + b3Dot(sBy, b3MulMV(iB, sBz));
                float kzz = mA + mB + b3Dot(sAz, b3MulMV(iA, sAz)) + b3Dot(sBz, b3MulMV(iB, sBz));

                B3Matrix2 K = new B3Matrix2 { cx = new Vector2(kyy, kyz), cy = new Vector2(kyz, kzz) };

                Vector2 oldImpulse = joint.perpImpulse;
                Vector2 sol = b3Solve2(K, b3Add2(cdot, bias));
                Vector2 deltaImpulse = b3Sub2(b3MulSV2(-massScale, sol), b3MulSV2(impulseScale, oldImpulse));
                joint.perpImpulse = b3Add2(oldImpulse, deltaImpulse);

                Vector3 P = b3Blend2(deltaImpulse.X, perpY, deltaImpulse.Y, perpZ);

                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, b3Blend2(deltaImpulse.X, sAy, deltaImpulse.Y, sAz)));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, b3Blend2(deltaImpulse.X, sBy, deltaImpulse.Y, sBz)));
            }

            B3_ASSERT(b3IsValidVec3(vA));
            B3_ASSERT(b3IsValidVec3(wA));
            B3_ASSERT(b3IsValidVec3(vB));
            B3_ASSERT(b3IsValidVec3(wB));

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

        public static void b3DrawPrismaticJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);
            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);

            B3Matrix3 R = b3MakeMatrixFromQuat(frameA.q);
            Vector3 axis = R.cx;
            Vector3 perpY = R.cy;
            Vector3 perpZ = R.cz;

            float s = 0.2f * scale;
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(s, perpY)), B3HexColor.b3_colorGreen, draw.context);
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(s, perpZ)), B3HexColor.b3_colorBlue, draw.context);

            ref B3PrismaticJoint joint = ref @base.uj.prismaticJoint;
            if (joint.enableLimit)
            {
                B3Pos p1 = b3OffsetPos(frameA.p, b3MulSV(joint.lowerTranslation, axis));
                B3Pos p2 = b3OffsetPos(frameA.p, b3MulSV(joint.upperTranslation, axis));
                draw.DrawSegmentFcn(p1, p2, B3HexColor.b3_colorOrange, draw.context);
                draw.DrawPointFcn(p1, 10.0f, B3HexColor.b3_colorGreen, draw.context);
                draw.DrawPointFcn(p2, 10.0f, B3HexColor.b3_colorRed, draw.context);
            }
            else
            {
                B3Pos p1 = b3OffsetPos(frameA.p, b3MulSV(-0.5f * scale, axis));
                B3Pos p2 = b3OffsetPos(frameA.p, b3MulSV(0.5f * scale, axis));
                draw.DrawSegmentFcn(p1, p2, B3HexColor.b3_colorOrange, draw.context);
            }

            draw.DrawPointFcn(frameB.p, 8.0f, B3HexColor.b3_colorViolet, draw.context);
        }
    }
}
