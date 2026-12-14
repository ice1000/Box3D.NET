// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3MotionLockJoints
    {
        /// <summary>
        /// Enable/disable a linear lock.
        /// </summary>
        public static void b3MotionLockJoint_EnableLinearLock(B3JointId jointId, int axis, bool flag)
        {
            if (B3_CHECK_INPUT(0 <= axis && axis < 3) == false)
            {
                return;
            }
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motionLockJoint);
            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;
            if (flag != joint.lockLinear[axis])
            {
                joint.lockLinear[axis] = flag;
                if (axis == 0)
                {
                    joint.linearImpulse.X = 0.0f;
                }
                else if (axis == 1)
                {
                    joint.linearImpulse.Y = 0.0f;
                }
                else
                {
                    joint.linearImpulse.Z = 0.0f;
                }
            }
        }

        /// <summary>
        /// Is a linear lock enabled?
        /// </summary>
        public static bool b3MotionLockJoint_IsLinearLockEnabled(B3JointId jointId, int axis)
        {
            if (B3_CHECK_INPUT(0 <= axis && axis < 3) == false)
            {
                return false;
            }
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motionLockJoint);
            return @base.uj.motionLockJoint.lockLinear[axis];
        }

        /// <summary>
        /// Enable/disable the angular lock.
        /// </summary>
        public static void b3MotionLockJoint_EnableAngularLock(B3JointId jointId, bool flag)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motionLockJoint);
            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;
            if (flag != joint.lockRotationXY)
            {
                joint.lockRotationXY = flag;
                joint.angularImpulse = Vector2.Zero;
            }
        }

        /// <summary>
        /// Is the angular lock enabled?
        /// </summary>
        public static bool b3MotionLockJoint_IsAngularLockEnabled(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_motionLockJoint);
            return @base.uj.motionLockJoint.lockRotationXY;
        }

        public static Vector3 b3GetMotionLockJointForce(B3World world, ref B3JointSim @base)
        {
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            Vector3 force = b3MulSV(world.inv_h, @base.uj.motionLockJoint.linearImpulse);
            force = b3RotateVector(@base.localFrameA.q, force);
            return b3RotateVector(transformA.q, force);
        }

        public static Vector3 b3GetMotionLockJointTorque(B3World world, ref B3JointSim @base)
        {
            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;
            Vector3 impulse = b3Blend2(joint.angularImpulse.X, joint.perpAxisX, joint.angularImpulse.Y, joint.perpAxisY);
            return b3MulSV(world.inv_h, impulse);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsZeroInverseInertia(B3Matrix3 m)
        {
            return m.cx.X == 0.0f && m.cy.Y == 0.0f && m.cz.Z == 0.0f;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3ComputePerpAxes(B3Quat quatA, B3Quat relQ, ref Vector3 perpAxisX, ref Vector3 perpAxisY)
        {
            Vector3 rX = b3Add(b3MulSV(relQ.s, b3Vec3_axisX), b3Cross(relQ.v, b3Vec3_axisX));
            Vector3 rY = b3Add(b3MulSV(relQ.s, b3Vec3_axisY), b3Cross(relQ.v, b3Vec3_axisY));
            perpAxisX = b3MulSV(0.5f, b3RotateVector(quatA, rX));
            perpAxisY = b3MulSV(0.5f, b3RotateVector(quatA, rY));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3GetMotionLockSeparation(in B3MotionLockJoint joint, in B3BodyState stateA, in B3BodyState stateB,
            Vector3 rA, Vector3 rB)
        {
            Vector3 dpA = b3Add(stateA.deltaPosition, b3Sub(rA, joint.frameA.p));
            Vector3 dpB = b3Add(stateB.deltaPosition, b3Sub(rB, joint.frameB.p));
            return b3Add(joint.separation, b3Sub(dpB, dpA));
        }

        public static void b3PrepareMotionLockJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_motionLockJoint);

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

            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            // In double precision the frameA position can be very large when body A is at the origin. This helps mitigate it.
            // But it is probably better to use a motion lock body that is closer.
            B3Pos posA = b3OffsetPos(bodySimA.center, joint.frameA.p);
            B3Pos posB = b3OffsetPos(bodySimB.center, joint.frameB.p);
            joint.separation = b3SubPos(posB, posA);

            bool zeroIA = b3IsZeroInverseInertia(@base.invIA);
            bool zeroIB = b3IsZeroInverseInertia(@base.invIB);
            bool anchorAtCenterB = joint.frameB.p.X == 0.0f && joint.frameB.p.Y == 0.0f && joint.frameB.p.Z == 0.0f;
            joint.diagonal = zeroIA && (zeroIB || anchorAtCenterB);

            B3Quat quatB = joint.frameB.q;
            if (b3DotQuat(joint.frameA.q, quatB) < 0.0f)
            {
                quatB = b3NegateQuat(quatB);
            }

            B3Quat relQ = b3InvMulQuat(joint.frameA.q, quatB);
            b3ComputePerpAxes(joint.frameA.q, relQ, ref joint.perpAxisX, ref joint.perpAxisY);

            if (context.enableWarmStarting == false)
            {
                joint.linearImpulse = b3Vec3_zero;
                joint.angularImpulse = Vector2.Zero;
            }
            else if (@base.fixedRotation)
            {
                joint.angularImpulse = Vector2.Zero;
            }
        }

        public static void b3WarmStartMotionLockJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_motionLockJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            B3BodyState dummyState = b3_identityBodyState;

            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);
            Vector3 d = b3GetMotionLockSeparation(joint, stateA, stateB, rA, rB);

            B3Matrix3 axes = b3MakeMatrixFromQuat(b3MulQuat(stateA.deltaRotation, joint.frameA.q));
            Vector3 lambda = joint.linearImpulse;
            Vector3 P = b3Blend3(lambda.X, axes.cx, lambda.Y, axes.cy, lambda.Z, axes.cz);

            Vector3 angularImpulse = b3Blend2(joint.angularImpulse.X, joint.perpAxisX, joint.angularImpulse.Y, joint.perpAxisY);
            Vector3 LA = b3Add(b3Cross(b3Add(rA, d), P), angularImpulse);
            Vector3 LB = b3Add(b3Cross(rB, P), angularImpulse);

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, P);
                stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(iA, LA));
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, P);
                stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(iB, LB));
            }
        }

        public static void b3SolveMotionLockJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            B3_ASSERT(@base.type == B3JointType.b3_motionLockJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            B3BodyState dummyState = b3_identityBodyState;

            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            B3Quat quatA = b3MulQuat(stateA.deltaRotation, joint.frameA.q);

            float massScale = 1.0f;
            float impulseScale = 0.0f;
            if (useBias)
            {
                massScale = @base.constraintSoftness.massScale;
                impulseScale = @base.constraintSoftness.impulseScale;
            }

            if (joint.lockRotationXY && @base.fixedRotation == false)
            {
                B3Quat quatB = b3MulQuat(stateB.deltaRotation, joint.frameB.q);
                if (b3DotQuat(quatA, quatB) < 0.0f)
                {
                    quatB = b3NegateQuat(quatB);
                }

                B3Quat relQ = b3InvMulQuat(quatA, quatB);

                Vector3 perpAxisX = default;
                Vector3 perpAxisY = default;
                b3ComputePerpAxes(quatA, relQ, ref perpAxisX, ref perpAxisY);
                joint.perpAxisX = perpAxisX;
                joint.perpAxisY = perpAxisY;

                Vector2 bias = Vector2.Zero;
                if (useBias)
                {
                    float rate = @base.constraintSoftness.biasRate;
                    bias = new Vector2(rate * relQ.v.X, rate * relQ.v.Y);
                }

                // Block solver to constrain rotation.
                B3Matrix3 invInertiaSum = b3AddMM(iA, iB);
                Vector3 kx = b3MulMV(invInertiaSum, perpAxisX);
                Vector3 ky = b3MulMV(invInertiaSum, perpAxisY);
                float kxx = b3Dot(perpAxisX, kx);
                float kxy = b3Dot(perpAxisY, kx);
                float kyy = b3Dot(perpAxisY, ky);
                B3Matrix2 k = new B3Matrix2 { cx = new Vector2(kxx, kxy), cy = new Vector2(kxy, kyy) };

                Vector3 wRel = b3Sub(wB, wA);
                Vector2 cdot = new Vector2(b3Dot(wRel, perpAxisX) + bias.X, b3Dot(wRel, perpAxisY) + bias.Y);
                Vector2 solution = b3Solve2(k, cdot);

                Vector2 oldImpulse = joint.angularImpulse;
                Vector2 impulse = new Vector2(-massScale * solution.X - impulseScale * oldImpulse.X, -massScale * solution.Y - impulseScale * oldImpulse.Y);
                joint.angularImpulse = b3Add2(oldImpulse, impulse);

                Vector3 angularImpulse = b3Blend2(impulse.X, perpAxisX, impulse.Y, perpAxisY);
                wA = b3Sub(wA, b3MulMV(iA, angularImpulse));
                wB = b3Add(wB, b3MulMV(iB, angularImpulse));
            }

            B3FixedArray3<int> axisIndices = default;
            int count = 0;
            for (int i = 0; i < 3; ++i)
            {
                if (joint.lockLinear[i])
                {
                    axisIndices[count] = i;
                    count += 1;
                }
            }

            if (count > 0)
            {
                Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
                Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);
                Vector3 d = b3GetMotionLockSeparation(joint, stateA, stateB, rA, rB);
                Vector3 rAd = b3Add(rA, d);

                B3Matrix3 frameAxes = b3MakeMatrixFromQuat(quatA);
                Span<Vector3> allAxes = [frameAxes.cx, frameAxes.cy, frameAxes.cz];

                Vector3 vRel = b3Sub(b3Add(vB, b3Cross(wB, rB)), b3Add(vA, b3Cross(wA, rAd)));
                float biasRate = useBias ? @base.constraintSoftness.biasRate : 0.0f;

                B3FixedArray3<Vector3> axes = default;
                B3FixedArray3<Vector3> sA = default;
                B3FixedArray3<Vector3> sB = default;
                B3FixedArray3<float> rhs = default;
                Span<float> oldImpulses = [joint.linearImpulse.X, joint.linearImpulse.Y, joint.linearImpulse.Z];
                Span<float> impulses = [0.0f, 0.0f, 0.0f];

                for (int i = 0; i < count; ++i)
                {
                    Vector3 axis = allAxes[axisIndices[i]];
                    axes[i] = axis;
                    sA[i] = b3Cross(rAd, axis);
                    sB[i] = b3Cross(rB, axis);
                    rhs[i] = b3Dot(vRel, axis) + biasRate * b3Dot(d, axis);
                }

                float m = mA + mB;

                if (joint.diagonal)
                {
                    // The block matrix is diagonal. No need to do a matrix inverse.
                    float invM = m > 0.0f ? 1.0f / m : 0.0f;
                    for (int i = 0; i < count; ++i)
                    {
                        impulses[i] = -massScale * invM * rhs[i] - impulseScale * oldImpulses[axisIndices[i]];
                    }
                }
                else
                {
                    B3FixedArray3<B3FixedArray3<float>> kd = default;
                    for (int i = 0; i < count; ++i)
                    {
                        Vector3 iAsA = b3MulMV(iA, sA[i]);
                        Vector3 iBsB = b3MulMV(iB, sB[i]);
                        for (int j = i; j < count; ++j)
                        {
                            float k = b3Dot(sA[j], iAsA) + b3Dot(sB[j], iBsB);
                            if (i == j)
                            {
                                k += m;
                            }
                            kd[i][j] = k;
                            kd[j][i] = k;
                        }
                    }

                    Span<float> solution = [0.0f, 0.0f, 0.0f];
                    if (count == 1)
                    {
                        solution[0] = kd[0][0] > 0.0f ? rhs[0] / kd[0][0] : 0.0f;
                    }
                    else if (count == 2)
                    {
                        B3Matrix2 k = new B3Matrix2 { cx = new Vector2(kd[0][0], kd[1][0]), cy = new Vector2(kd[0][1], kd[1][1]) };
                        Vector2 s = b3Solve2(k, new Vector2(rhs[0], rhs[1]));
                        solution[0] = s.X;
                        solution[1] = s.Y;
                    }
                    else
                    {
                        B3Matrix3 k = new B3Matrix3
                        {
                            cx = new Vector3(kd[0][0], kd[1][0], kd[2][0]),
                            cy = new Vector3(kd[0][1], kd[1][1], kd[2][1]),
                            cz = new Vector3(kd[0][2], kd[1][2], kd[2][2]),
                        };
                        Vector3 s = b3Solve3(k, new Vector3(rhs[0], rhs[1], rhs[2]));
                        solution[0] = s.X;
                        solution[1] = s.Y;
                        solution[2] = s.Z;
                    }

                    for (int i = 0; i < count; ++i)
                    {
                        impulses[i] = -massScale * solution[i] - impulseScale * oldImpulses[axisIndices[i]];
                    }
                }

                Vector3 P = b3Vec3_zero;
                Vector3 LA = b3Vec3_zero;
                Vector3 LB = b3Vec3_zero;
                for (int i = 0; i < count; ++i)
                {
                    oldImpulses[axisIndices[i]] += impulses[i];
                    P = b3MulAdd(P, impulses[i], axes[i]);
                    LA = b3MulAdd(LA, impulses[i], sA[i]);
                    LB = b3MulAdd(LB, impulses[i], sB[i]);
                }

                joint.linearImpulse = new Vector3(oldImpulses[0], oldImpulses[1], oldImpulses[2]);

                vA = b3MulSub(vA, mA, P);
                vB = b3MulAdd(vB, mB, P);

                if (joint.diagonal == false)
                {
                    wA = b3Sub(wA, b3MulMV(iA, LA));
                    wB = b3Add(wB, b3MulMV(iB, LB));
                }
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

        public static void b3DrawRing(B3DebugDraw draw, B3WorldTransform frame, float radius, B3HexColor color)
        {
            const int kSliceCount = 16;

            Vector3 v1 = new Vector3(radius, 0.0f, 0.0f);
            for (int index = 1; index <= kSliceCount; ++index)
            {
                float alpha = 2.0f * B3_PI * index / kSliceCount;
                Vector3 v2 = new Vector3(radius * b3Cos(alpha), radius * b3Sin(alpha), 0.0f);
                draw.DrawSegmentFcn(b3TransformWorldPoint(frame, v1), b3TransformWorldPoint(frame, v2), color, draw.context);
                v1 = v2;
            }
        }

        public static void b3DrawMotionLockJoint(B3DebugDraw draw, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            ref B3MotionLockJoint joint = ref @base.uj.motionLockJoint;

            B3WorldTransform frameA = b3MulWorldTransforms(transformA, @base.localFrameA);
            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);

            B3Matrix3 axesA = b3MakeMatrixFromQuat(frameA.q);
            Span<Vector3> axes = [axesA.cx, axesA.cy, axesA.cz];
            Vector3 delta = b3SubPos(frameB.p, frameA.p);

            float margin = 0.25f * scale;
            B3FixedArray3<Vector3> freeAxes = default;
            B3FixedArray3<float> lower = default;
            B3FixedArray3<float> upper = default;
            int freeCount = 0;
            Vector3 freeDelta = b3Vec3_zero;

            for (int i = 0; i < 3; ++i)
            {
                if (joint.lockLinear[i])
                {
                    continue;
                }

                float d = b3Dot(delta, axes[i]);
                freeAxes[freeCount] = axes[i];
                lower[freeCount] = b3MinFloat(d, 0.0f) - margin;
                upper[freeCount] = b3MaxFloat(d, 0.0f) + margin;
                freeDelta = b3MulAdd(freeDelta, d, axes[i]);
                freeCount += 1;
            }

            B3HexColor lockColor = B3HexColor.b3_colorOrange;

            if (freeCount == 1)
            {
                B3Pos p1 = b3OffsetPos(frameA.p, b3MulSV(lower[0], freeAxes[0]));
                B3Pos p2 = b3OffsetPos(frameA.p, b3MulSV(upper[0], freeAxes[0]));
                draw.DrawSegmentFcn(p1, p2, lockColor, draw.context);
            }
            else if (freeCount == 2)
            {
                Span<B3Pos> corners = [b3OffsetPos(frameA.p, b3Blend2(lower[0], freeAxes[0], lower[1], freeAxes[1])), b3OffsetPos(frameA.p, b3Blend2(upper[0], freeAxes[0], lower[1], freeAxes[1])), b3OffsetPos(frameA.p, b3Blend2(upper[0], freeAxes[0], upper[1], freeAxes[1])), b3OffsetPos(frameA.p, b3Blend2(lower[0], freeAxes[0], upper[1], freeAxes[1]))];

                for (int i = 0; i < 4; ++i)
                {
                    draw.DrawSegmentFcn(corners[i], corners[(i + 1) % 4], lockColor, draw.context);
                }
            }

            if (freeCount < 3)
            {
                draw.DrawPointFcn(frameA.p, 6.0f, lockColor, draw.context);
                draw.DrawSegmentFcn(b3OffsetPos(frameA.p, freeDelta), frameB.p, B3HexColor.b3_colorRed, draw.context);
            }

            if (joint.lockRotationXY)
            {
                float length = 0.2f * scale;
                Vector3 axisB = b3RotateVector(frameB.q, b3Vec3_axisZ);
                draw.DrawSegmentFcn(frameA.p, b3OffsetPos(frameA.p, b3MulSV(length, axes[2])), B3HexColor.b3_colorYellow, draw.context);
                b3DrawRing(draw, frameA, 0.5f * length, B3HexColor.b3_colorYellow);
                draw.DrawSegmentFcn(frameB.p, b3OffsetPos(frameB.p, b3MulSV(length, axisB)), B3HexColor.b3_colorViolet, draw.context);
            }

            draw.DrawPointFcn(frameB.p, 8.0f, B3HexColor.b3_colorViolet, draw.context);
        }
    }
}
