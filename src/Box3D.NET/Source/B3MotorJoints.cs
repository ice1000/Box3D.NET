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
    public static class B3MotorJoints
    {
        /// <summary>
        /// Set the desired relative linear velocity in meters per second
        /// </summary>
        public static void b3MotorJoint_SetLinearVelocity(B3JointId jointId, Vector3 velocity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(velocity)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.linearVelocity = velocity;
        }

        /// <summary>
        /// Get the desired relative linear velocity in meters per second
        /// </summary>
        public static Vector3 b3MotorJoint_GetLinearVelocity(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.linearVelocity;
        }

        /// <summary>
        /// Set the desired relative angular velocity in radians per second
        /// </summary>
        public static void b3MotorJoint_SetAngularVelocity(B3JointId jointId, Vector3 velocity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(velocity)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.angularVelocity = velocity;
        }

        /// <summary>
        /// Get the desired relative angular velocity in radians per second
        /// </summary>
        public static Vector3 b3MotorJoint_GetAngularVelocity(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.angularVelocity;
        }

        /// <summary>
        /// Set the motor joint maximum torque, usually in newton-meters
        /// </summary>
        public static void b3MotorJoint_SetMaxVelocityTorque(B3JointId jointId, float maxTorque)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxTorque)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.maxVelocityTorque = maxTorque;
        }

        /// <summary>
        /// Get the motor joint maximum torque, usually in newton-meters
        /// </summary>
        public static float b3MotorJoint_GetMaxVelocityTorque(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.maxVelocityTorque;
        }

        /// <summary>
        /// Set the motor joint maximum force, usually in newtons
        /// </summary>
        public static void b3MotorJoint_SetMaxVelocityForce(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.maxVelocityForce = maxForce;
        }

        /// <summary>
        /// Get the motor joint maximum force, usually in newtons
        /// </summary>
        public static float b3MotorJoint_GetMaxVelocityForce(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.maxVelocityForce;
        }

        /// <summary>
        /// Set the spring linear hertz stiffness
        /// </summary>
        public static void b3MotorJoint_SetLinearHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.linearHertz = hertz;
        }

        /// <summary>
        /// Get the spring linear hertz stiffness
        /// </summary>
        public static float b3MotorJoint_GetLinearHertz(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.linearHertz;
        }

        /// <summary>
        /// Set the spring linear damping ratio. Use 1.0 for critical damping.
        /// </summary>
        public static void b3MotorJoint_SetLinearDampingRatio(B3JointId jointId, float damping)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(damping)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.linearDampingRatio = damping;
        }

        /// <summary>
        /// Get the spring linear damping ratio.
        /// </summary>
        public static float b3MotorJoint_GetLinearDampingRatio(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.linearDampingRatio;
        }

        /// <summary>
        /// Set the spring angular hertz stiffness
        /// </summary>
        public static void b3MotorJoint_SetAngularHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.angularHertz = hertz;
        }

        /// <summary>
        /// Get the spring angular hertz stiffness
        /// </summary>
        public static float b3MotorJoint_GetAngularHertz(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.angularHertz;
        }

        /// <summary>
        /// Set the spring angular damping ratio. Use 1.0 for critical damping.
        /// </summary>
        public static void b3MotorJoint_SetAngularDampingRatio(B3JointId jointId, float damping)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(damping)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.angularDampingRatio = damping;
        }

        /// <summary>
        /// Get the spring angular damping ratio.
        /// </summary>
        public static float b3MotorJoint_GetAngularDampingRatio(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.angularDampingRatio;
        }

        /// <summary>
        /// Set the maximum spring force in newtons.
        /// </summary>
        public static void b3MotorJoint_SetMaxSpringForce(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.maxSpringForce = b3MaxFloat(0.0f, maxForce);
        }

        /// <summary>
        /// Get the maximum spring force in newtons.
        /// </summary>
        public static float b3MotorJoint_GetMaxSpringForce(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.maxSpringForce;
        }

        /// <summary>
        /// Set the maximum spring torque in newtons * meters
        /// </summary>
        public static void b3MotorJoint_SetMaxSpringTorque(B3JointId jointId, float maxTorque)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxTorque)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            joint.uj.motorJoint.maxSpringTorque = b3MaxFloat(0.0f, maxTorque);
        }

        /// <summary>
        /// Get the maximum spring torque in newtons * meters
        /// </summary>
        public static float b3MotorJoint_GetMaxSpringTorque(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motorJoint);
            return joint.uj.motorJoint.maxSpringTorque;
        }

        public static Vector3 b3GetMotorJointForce(B3World world, ref B3JointSim @base)
        {
            Vector3 force = b3MulSV(world.inv_h, b3Add(@base.uj.motorJoint.linearVelocityImpulse, @base.uj.motorJoint.linearSpringImpulse));
            return force;
        }

        public static Vector3 b3GetMotorJointTorque(B3World world, ref B3JointSim @base)
        {
            return b3MulSV(world.inv_h, b3Add(@base.uj.motorJoint.angularVelocityImpulse, @base.uj.motorJoint.angularSpringImpulse));
        }

        public static void b3PrepareMotorJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_motorJoint);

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

            ref B3MotorJoint joint = ref @base.uj.motorJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            // Compute the initial center delta. Incremental position updates are relative to this.
            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            joint.linearSpring = b3MakeSoft(joint.linearHertz, joint.linearDampingRatio, context.h);
            joint.angularSpring = b3MakeSoft(joint.angularHertz, joint.angularDampingRatio, context.h);

            joint.angularMass = b3InvertMatrix(invInertiaSum);

            if (context.enableWarmStarting == false)
            {
                joint.linearVelocityImpulse = b3Vec3_zero;
                joint.angularVelocityImpulse = b3Vec3_zero;
                joint.linearSpringImpulse = b3Vec3_zero;
                joint.angularSpringImpulse = b3Vec3_zero;
            }
            else
            {
                // Clear impulses when features are disabled.
                if ((joint.maxSpringForce > 0.0f && joint.linearHertz > 0.0f) == false)
                {
                    joint.linearSpringImpulse = b3Vec3_zero;
                }

                if ((joint.maxVelocityForce > 0.0f) == false)
                {
                    joint.linearVelocityImpulse = b3Vec3_zero;
                }

                if (@base.fixedRotation || (joint.maxSpringTorque > 0.0f && joint.angularHertz > 0.0f) == false)
                {
                    joint.angularSpringImpulse = b3Vec3_zero;
                }

                if (@base.fixedRotation || (joint.maxVelocityTorque > 0.0f) == false)
                {
                    joint.angularVelocityImpulse = b3Vec3_zero;
                }
            }
        }

        public static void b3WarmStartMotorJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_motorJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            ref B3MotorJoint joint = ref @base.uj.motorJoint;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            Vector3 linearImpulse = b3Add(joint.linearVelocityImpulse, joint.linearSpringImpulse);
            Vector3 angularImpulse = b3Add(joint.angularVelocityImpulse, joint.angularSpringImpulse);

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, linearImpulse);
                stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(iA, b3Add(b3Cross(rA, linearImpulse), angularImpulse)));
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, linearImpulse);
                stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(iB, b3Add(b3Cross(rB, linearImpulse), angularImpulse)));
            }
        }

        public static void b3SolveMotorJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_motorJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3MotorJoint joint = ref @base.uj.motorJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);
            B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);

            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the rotation angle in the range [-pi, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(quatA, quatB);

            // angular spring
            if (joint.maxSpringTorque > 0.0f && joint.angularHertz > 0.0f)
            {
                B3Quat targetQuat = b3Quat_identity;
                Vector3 deltaRotation = b3DeltaQuatToRotation(relQ, targetQuat);
                Vector3 c = b3Neg(b3RotateVector(quatA, deltaRotation));

                Vector3 bias = b3MulSV(joint.angularSpring.biasRate, c);
                float massScale = joint.angularSpring.massScale;
                float impulseScale = joint.angularSpring.impulseScale;

                Vector3 cdot = b3Sub(wB, wA);

                float maxImpulse = context.h * joint.maxSpringTorque;
                Vector3 oldImpulse = joint.angularSpringImpulse;
                Vector3 impulse = b3MulSub(b3MulSV(-massScale, b3MulMV(joint.angularMass, b3Add(cdot, bias))), impulseScale, oldImpulse);
                joint.angularSpringImpulse = b3Add(oldImpulse, impulse);
                if (b3LengthSquared(joint.angularSpringImpulse) > maxImpulse * maxImpulse)
                {
                    joint.angularSpringImpulse = b3MulSV(maxImpulse, b3Normalize(joint.angularSpringImpulse));
                }
                impulse = b3Sub(joint.angularSpringImpulse, oldImpulse);

                wA = b3Sub(wA, b3MulMV(iA, impulse));
                wB = b3Add(wB, b3MulMV(iB, impulse));
            }

            // angular velocity
            if (joint.maxVelocityTorque > 0.0)
            {
                Vector3 cdot = b3Sub(b3Sub(wB, wA), joint.angularVelocity);
                Vector3 impulse = b3Neg(b3MulMV(joint.angularMass, cdot));

                float maxImpulse = context.h * joint.maxVelocityTorque;
                Vector3 oldImpulse = joint.angularVelocityImpulse;
                joint.angularVelocityImpulse = b3Add(oldImpulse, impulse);
                if (b3LengthSquared(joint.angularVelocityImpulse) > maxImpulse * maxImpulse)
                {
                    joint.angularVelocityImpulse = b3MulSV(maxImpulse, b3Normalize(joint.angularVelocityImpulse));
                }
                impulse = b3Sub(joint.angularVelocityImpulse, oldImpulse);

                wA = b3Sub(wA, b3MulMV(iA, impulse));
                wB = b3Add(wB, b3MulMV(iB, impulse));
            }

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            // linear spring
            if (joint.maxSpringForce > 0.0f && joint.linearHertz > 0.0f)
            {
                Vector3 dcA = stateA.deltaPosition;
                Vector3 dcB = stateB.deltaPosition;
                Vector3 c = b3Add(b3Add(b3Sub(dcB, dcA), b3Sub(rB, rA)), joint.deltaCenter);

                Vector3 bias = b3MulSV(joint.linearSpring.biasRate, c);
                float massScale = joint.linearSpring.massScale;
                float impulseScale = joint.linearSpring.impulseScale;

                Vector3 cdot = b3Sub(b3Add(vB, b3Cross(wB, rB)), b3Add(vA, b3Cross(wA, rA)));

                Vector3 b = b3SolvePointConstraint(mA, mB, @base.invIA, @base.invIB, rA, rB, b3Add(cdot, bias));

                Vector3 oldImpulse = joint.linearSpringImpulse;
                Vector3 impulse = b3MulSub(b3MulSV(-massScale, b), impulseScale, oldImpulse);
                float maxImpulse = context.h * joint.maxSpringForce;
                joint.linearSpringImpulse = b3Add(joint.linearSpringImpulse, impulse);

                if (b3LengthSquared(joint.linearSpringImpulse) > maxImpulse * maxImpulse)
                {
                    joint.linearSpringImpulse = b3MulSV(maxImpulse, b3Normalize(joint.linearSpringImpulse));
                }

                impulse = b3Sub(joint.linearSpringImpulse, oldImpulse);

                vA = b3MulSub(vA, mA, impulse);
                wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, impulse)));
                vB = b3MulAdd(vB, mB, impulse);
                wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, impulse)));
            }

            // linear velocity
            if (joint.maxVelocityForce > 0.0f)
            {
                Vector3 cdot = b3Sub(b3Add(vB, b3Cross(wB, rB)), b3Add(vA, b3Cross(wA, rA)));
                cdot = b3Sub(cdot, joint.linearVelocity);

                Vector3 b = b3SolvePointConstraint(mA, mB, @base.invIA, @base.invIB, rA, rB, cdot);
                Vector3 impulse = b3Neg(b);

                Vector3 oldImpulse = joint.linearVelocityImpulse;
                float maxImpulse = context.h * joint.maxVelocityForce;
                joint.linearVelocityImpulse = b3Add(joint.linearVelocityImpulse, impulse);

                if (b3LengthSquared(joint.linearVelocityImpulse) > maxImpulse * maxImpulse)
                {
                    joint.linearVelocityImpulse = b3MulSV(maxImpulse, b3Normalize(joint.linearVelocityImpulse));
                }

                impulse = b3Sub(joint.linearVelocityImpulse, oldImpulse);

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
    }
}
