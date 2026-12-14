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
    public static class B3ParallelJoints
    {
        /// <summary>
        /// Set the spring stiffness in Hertz
        /// </summary>
        public static void b3ParallelJoint_SetSpringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_parallelJoint);
            @base.uj.parallelJoint.hertz = hertz;
        }

        /// <summary>
        /// Get the spring Hertz
        /// </summary>
        public static float b3ParallelJoint_GetSpringHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_parallelJoint);
            return @base.uj.parallelJoint.hertz;
        }

        /// <summary>
        /// Set the spring damping ratio, non-dimensional
        /// </summary>
        public static void b3ParallelJoint_SetSpringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_parallelJoint);
            @base.uj.parallelJoint.dampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the spring damping ratio
        /// </summary>
        public static float b3ParallelJoint_GetSpringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_parallelJoint);
            return @base.uj.parallelJoint.dampingRatio;
        }

        /// <summary>
        /// Set the maximum spring torque, usually in newton-meters
        /// </summary>
        public static void b3ParallelJoint_SetMaxTorque(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce) && maxForce >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_parallelJoint);
            @base.uj.parallelJoint.maxTorque = maxForce;
        }

        /// <summary>
        /// Get the maximum spring torque, usually in newton-meters
        /// </summary>
        public static float b3ParallelJoint_GetMaxTorque(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_parallelJoint);
            return @base.uj.parallelJoint.maxTorque;
        }

        public static Vector3 b3GetParallelJointTorque(B3World world, ref B3JointSim @base)
        {
            ref B3ParallelJoint joint = ref @base.uj.parallelJoint;
            Vector3 angularImpulse = b3Blend2(joint.perpImpulse.X, joint.perpAxisX, joint.perpImpulse.Y, joint.perpAxisY);
            Vector3 torque = b3MulSV(world.inv_h, angularImpulse);
            return torque;
        }

        public static void b3PrepareParallelJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_parallelJoint);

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

            ref B3ParallelJoint joint = ref @base.uj.parallelJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.quatA = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.quatB = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);

            B3Quat quatB = joint.quatB;
            if (b3DotQuat(joint.quatA, quatB) < 0.0f)
            {
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(joint.quatA, quatB);

            {
                // These are needed for warm starting
                joint.perpAxisX = b3MulSV(0.5f, b3RotateVector(joint.quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX))));
                joint.perpAxisY = b3MulSV(0.5f, b3RotateVector(joint.quatA, b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY))));
            }

            joint.softness = b3MakeSoft(joint.hertz, joint.dampingRatio, context.h);

            if (context.enableWarmStarting == false)
            {
                joint.perpImpulse = Vector2.Zero;
            }
            else if (@base.fixedRotation || (joint.maxTorque > 0.0f) == false)
            {
                joint.perpImpulse = Vector2.Zero;
            }
        }

        public static void b3WarmStartParallelJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_parallelJoint);

            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3ParallelJoint joint = ref @base.uj.parallelJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 wA = stateA.angularVelocity;
            Vector3 wB = stateB.angularVelocity;

            Vector3 angularImpulse = b3Blend2(joint.perpImpulse.X, joint.perpAxisX, joint.perpImpulse.Y, joint.perpAxisY);

            wA = b3Sub(wA, b3MulMV(iA, angularImpulse));
            wB = b3Add(wB, b3MulMV(iB, angularImpulse));

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.angularVelocity = wA;
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.angularVelocity = wB;
            }
        }

        public static void b3SolveParallelJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3ParallelJoint joint = ref @base.uj.parallelJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 wA = stateA.angularVelocity;
            Vector3 wB = stateB.angularVelocity;

            bool fixedRotation = @base.fixedRotation;
            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.quatA);
            B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.quatB);

            if (b3DotQuat(quatA, quatB) < 0.0f)
            {
                // this keeps the rotation angle in the range [-pi, pi]
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(quatA, quatB);

            if (fixedRotation == false && joint.maxTorque > 0.0f)
            {
                Vector2 c = new Vector2(relQ.v.X, relQ.v.Y);
                Vector2 bias = new Vector2(joint.softness.biasRate * c.X, joint.softness.biasRate * c.Y);
                float massScale = joint.softness.massScale;
                float impulseScale = joint.softness.impulseScale;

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

                float maxImpulse = context.h * joint.maxTorque;
                Vector2 oldImpulse = joint.perpImpulse;
                Vector2 cdotPlusBias = new Vector2(cdot.X + bias.X, cdot.Y + bias.Y);
                Vector2 sol = b3Solve2(k, cdotPlusBias);
                Vector2 deltaImpulse = new Vector2(-massScale * sol.X - impulseScale * oldImpulse.X, -massScale * sol.Y - impulseScale * oldImpulse.Y);
                joint.perpImpulse = new Vector2(oldImpulse.X + deltaImpulse.X, oldImpulse.Y + deltaImpulse.Y);
                if (b3LengthSquared2(joint.perpImpulse) > maxImpulse * maxImpulse)
                {
                    float s = maxImpulse / b3Length2(joint.perpImpulse);
                    joint.perpImpulse = new Vector2(s * joint.perpImpulse.X, s * joint.perpImpulse.Y);
                }

                deltaImpulse = b3Sub2(joint.perpImpulse, oldImpulse);

                Vector3 angularImpulse = b3Blend2(deltaImpulse.X, perpAxisX, deltaImpulse.Y, perpAxisY);
                wA = b3Sub(wA, b3MulMV(iA, angularImpulse));
                wB = b3Add(wB, b3MulMV(iB, angularImpulse));
            }

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.angularVelocity = wA;
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.angularVelocity = wB;
            }
        }

        public static void b3DrawParallelJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            float length = 0.1f * scale;

            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);
            draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length, b3RotateVector(frameA.q, b3Vec3_axisZ))), B3HexColor.b3_colorGreen, draw.context);

            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);
            draw.DrawSegmentFcn(frameB.p, b3OffsetPos(frameB.p, b3MulSV(length, b3RotateVector(frameB.q, b3Vec3_axisZ))), B3HexColor.b3_colorBlue, draw.context);
        }
    }
}
