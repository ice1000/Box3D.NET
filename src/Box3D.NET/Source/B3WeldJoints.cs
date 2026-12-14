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
    public static class B3WeldJoints
    {
        /// <summary>
        /// Set the weld joint linear stiffness in Hertz. 0 is rigid.
        /// </summary>
        public static void b3WeldJoint_SetLinearHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            @base.uj.weldJoint.linearHertz = hertz;
        }

        /// <summary>
        /// Get the weld joint linear stiffness in Hertz
        /// </summary>
        public static float b3WeldJoint_GetLinearHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            return @base.uj.weldJoint.linearHertz;
        }

        /// <summary>
        /// Set the weld joint linear damping ratio (non-dimensional)
        /// </summary>
        public static void b3WeldJoint_SetLinearDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            @base.uj.weldJoint.linearDampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the weld joint linear damping ratio (non-dimensional)
        /// </summary>
        public static float b3WeldJoint_GetLinearDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            return @base.uj.weldJoint.linearDampingRatio;
        }

        /// <summary>
        /// Set the weld joint angular stiffness in Hertz. 0 is rigid.
        /// </summary>
        public static void b3WeldJoint_SetAngularHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            @base.uj.weldJoint.angularHertz = hertz;
        }

        /// <summary>
        /// Get the weld joint angular stiffness in Hertz
        /// </summary>
        public static float b3WeldJoint_GetAngularHertz(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            return @base.uj.weldJoint.angularHertz;
        }

        /// <summary>
        /// Set weld joint angular damping ratio, non-dimensional
        /// </summary>
        public static void b3WeldJoint_SetAngularDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            @base.uj.weldJoint.angularDampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the weld joint angular damping ratio, non-dimensional
        /// </summary>
        public static float b3WeldJoint_GetAngularDampingRatio(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_weldJoint);
            return @base.uj.weldJoint.angularDampingRatio;
        }

        public static Vector3 b3GetWeldJointForce(B3World world, ref B3JointSim @base)
        {
            Vector3 force = b3MulSV(world.inv_h, @base.uj.weldJoint.linearImpulse);
            return force;
        }

        public static Vector3 b3GetWeldJointTorque(B3World world, ref B3JointSim @base)
        {
            return b3MulSV(world.inv_h, @base.uj.weldJoint.angularImpulse);
        }

        public static void b3PrepareWeldJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_weldJoint);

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

            ref B3WeldJoint joint = ref @base.uj.weldJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);
            joint.angularMass = b3InvertMatrix(invInertiaSum);

            if (joint.linearHertz == 0.0f)
            {
                joint.linearSpring = @base.constraintSoftness;
            }
            else
            {
                joint.linearSpring = b3MakeSoft(joint.linearHertz, joint.linearDampingRatio, context.h);
            }

            if (joint.angularHertz == 0.0f)
            {
                joint.angularSpring = @base.constraintSoftness;
            }
            else
            {
                joint.angularSpring = b3MakeSoft(joint.angularHertz, joint.angularDampingRatio, context.h);
            }

            if (context.enableWarmStarting == false)
            {
                joint.linearImpulse = b3Vec3_zero;
                joint.angularImpulse = b3Vec3_zero;
            }
            else if (@base.fixedRotation)
            {
                joint.angularImpulse = b3Vec3_zero;
            }
        }

        public static void b3WarmStartWeldJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_weldJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3WeldJoint joint = ref @base.uj.weldJoint;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            vA = b3MulSub(vA, mA, joint.linearImpulse);
            wA = b3Sub(wA, b3MulMV(iA, b3Add(b3Cross(rA, joint.linearImpulse), joint.angularImpulse)));

            vB = b3MulAdd(vB, mB, joint.linearImpulse);
            wB = b3Add(wB, b3MulMV(iB, b3Add(b3Cross(rB, joint.linearImpulse), joint.angularImpulse)));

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

        public static void b3SolveWeldJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3WeldJoint joint = ref @base.uj.weldJoint;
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

            // angular constraint
            if (fixedRotation == false)
            {
                Vector3 bias = b3Vec3_zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;
                if (useBias || joint.angularHertz > 0.0f)
                {
                    B3Quat targetQuat = b3Quat_identity;
                    Vector3 deltaRotation = b3DeltaQuatToRotation(relQ, targetQuat);
                    Vector3 c = b3Neg(b3RotateVector(quatA, deltaRotation));

                    bias = b3MulSV(joint.angularSpring.biasRate, c);
                    massScale = joint.angularSpring.massScale;
                    impulseScale = joint.angularSpring.impulseScale;
                }

                Vector3 cdot = b3Sub(wB, wA);
                Vector3 impulse = b3MulSub(b3MulSV(-massScale, b3MulMV(joint.angularMass, b3Add(cdot, bias))), impulseScale, joint.angularImpulse);
                joint.angularImpulse = b3Add(joint.angularImpulse, impulse);

                wA = b3Sub(wA, b3MulMV(iA, impulse));
                wB = b3Add(wB, b3MulMV(iB, impulse));
            }

            // linear constraint
            {
                Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
                Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

                Vector3 cdot = b3Sub(b3Add(vB, b3Cross(wB, rB)), b3Add(vA, b3Cross(wA, rA)));

                Vector3 bias = b3Vec3_zero;
                float massScale = 1.0f;
                float impulseScale = 0.0f;
                if (useBias || joint.linearHertz > 0.0f)
                {
                    Vector3 dcA = stateA.deltaPosition;
                    Vector3 dcB = stateB.deltaPosition;

                    Vector3 separation = b3Add(b3Add(b3Sub(dcB, dcA), b3Sub(rB, rA)), joint.deltaCenter);

                    bias = b3MulSV(joint.linearSpring.biasRate, separation);
                    massScale = joint.linearSpring.massScale;
                    impulseScale = joint.linearSpring.impulseScale;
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

        public static void b3DrawWeldJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);
            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);

            Vector3 extents = new Vector3(0.1f * scale, 0.05f * scale, 0.025f * scale);
            draw.DrawBoxFcn(extents, frameA, B3HexColor.b3_colorDarkOrange, draw.context);
            draw.DrawBoxFcn(extents, frameB, B3HexColor.b3_colorDarkCyan, draw.context);
        }
    }
}
