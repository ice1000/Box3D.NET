// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3MoverJoints
    {
        /// <summary>
        /// Set the desired relative linear velocity, usually in meters per second.
        /// </summary>
        public static void b3MoverJoint_SetLinearVelocity(B3JointId jointId, Vector3 velocity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(velocity)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_moverJoint);
            joint.uj.moverJoint.linearVelocity = velocity;
        }

        /// <summary>
        /// Get the desired relative linear velocity, usually in meters per second.
        /// </summary>
        public static Vector3 b3MoverJoint_GetLinearVelocity(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_moverJoint);
            return joint.uj.moverJoint.linearVelocity;
        }

        /// <summary>
        /// Set the joint maximum force, usually in newtons.
        /// </summary>
        public static void b3MoverJoint_SetMaxVelocityForce(B3JointId jointId, float maxForce)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maxForce) && maxForce >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_moverJoint);
            joint.uj.moverJoint.maxForce = maxForce;
        }

        /// <summary>
        /// Get the joint maximum force, usually in newtons.
        /// </summary>
        public static float b3MoverJoint_GetMaxVelocityForce(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_moverJoint);
            return joint.uj.moverJoint.maxForce;
        }

        public static Vector3 b3GetMoverJointForce(B3World world, ref B3JointSim @base)
        {
            ref B3MoverJoint joint = ref @base.uj.moverJoint;
            Vector3 P = b3Blend2(joint.impulse.X, joint.axisX, joint.impulse.Y, joint.axisZ);
            return b3MulSV(world.inv_h, P);
        }

        public static void b3PrepareMoverJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_moverJoint);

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
            float mB = bodySimB.invMass;

            @base.invMassA = mA;
            @base.invMassB = mB;
            @base.invIA = b3Mat3_zero;
            @base.invIB = b3Mat3_zero;

            ref B3MoverJoint joint = ref @base.uj.moverJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            B3Quat quatB = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(quatB);
            joint.axisX = matrixB.cx;
            joint.axisZ = matrixB.cz;

            float k = mA + mB;
            joint.linearMass = k > 0.0f ? 1.0f / k : 0.0f;

            if (context.enableWarmStarting == false)
            {
                joint.impulse = Vector2.Zero;
            }
        }

        public static void b3WarmStartMoverJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_moverJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;

            ref B3MoverJoint joint = ref @base.uj.moverJoint;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 P = b3Blend2(joint.impulse.X, joint.axisX, joint.impulse.Y, joint.axisZ);
            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, P);
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, P);
            }
        }

        public static void b3SolveMoverJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_moverJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3MoverJoint joint = ref @base.uj.moverJoint;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 vB = stateB.linearVelocity;

            float maxForce = joint.maxForce;
            Vector3 vr = b3Sub(b3Sub(vB, vA), joint.linearVelocity);
            Vector2 cdot = new Vector2(b3Dot(vr, joint.axisX), b3Dot(vr, joint.axisZ));
            Vector2 deltaImpulse = b3MulSV2(-joint.linearMass, cdot);
            Vector2 newImpulse = new Vector2(joint.impulse.X + deltaImpulse.X, joint.impulse.Y + deltaImpulse.Y);

            float maxImpulse = context.h * maxForce;

            float lengthSquared = b3Dot2(newImpulse, newImpulse);
            if (lengthSquared > maxImpulse * maxImpulse)
            {
                float scale = maxImpulse / MathF.Sqrt(lengthSquared);
                newImpulse.X *= scale;
                newImpulse.Y *= scale;
            }

            deltaImpulse = b3Sub2(newImpulse, joint.impulse);
            joint.impulse = newImpulse;

            Vector3 P = b3Blend2(deltaImpulse.X, joint.axisX, deltaImpulse.Y, joint.axisZ);
            vA = b3MulSub(vA, mA, P);
            vB = b3MulAdd(vB, mB, P);

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = vA;
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = vB;
            }
        }

        public static B3HexColor b3LerpColor(B3HexColor a, B3HexColor b, float t)
        {
            uint result = 0;
            for (int shift = 0; shift < 24; shift += 8)
            {
                float ca = (((uint)a >> shift) & 0xFF);
                float cb = (((uint)b >> shift) & 0xFF);
                uint c = (uint)(b3LerpFloat(ca, cb, t) + 0.5f);
                result |= c << shift;
            }
            return (B3HexColor)result;
        }

        public static void b3DrawArrow(B3DebugDraw draw, B3Pos a, B3Pos b, Vector3 planeNormal, float size, B3HexColor color)
        {
            draw.DrawSegmentFcn(a, b, color, draw.context);

            Vector3 shaft = b3SubPos(b, a);
            float shaftLen = b3Length(shaft);
            if (shaftLen < 1e-6f)
            {
                return;
            }

            Vector3 dir = new Vector3(shaft.X / shaftLen, shaft.Y / shaftLen, shaft.Z / shaftLen);
            float headLen = size;

            Vector3 perp = b3Normalize(b3Cross(planeNormal, dir));
            Vector3 backFromTip = b3MulSV(-headLen, dir);
            Vector3 sideStep = b3MulSV(headLen * 0.5f, perp);
            B3Pos tip1 = b3OffsetPos(b, b3Add(backFromTip, sideStep));
            B3Pos tip2 = b3OffsetPos(b, b3Sub(backFromTip, sideStep));
            draw.DrawSegmentFcn(b, tip1, color, draw.context);
            draw.DrawSegmentFcn(b, tip2, color, draw.context);
        }

        public static void b3DrawMoverJoint(B3DebugDraw draw, B3World world, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB)
        {
            B3_ASSERT(@base.type == B3JointType.b3_moverJoint);

            ref B3MoverJoint joint = ref @base.uj.moverJoint;

            B3WorldTransform frameB = b3MulWorldTransforms(transformB, @base.localFrameB);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(frameB.q);
            Vector3 axisX = matrixB.cx;
            Vector3 axisZ = matrixB.cz;

            B3Body bodyA = b3Array_Get(ref world.bodies, @base.bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, @base.bodyIdB);
            ref B3BodyState stateA = ref b3GetBodyState(world, bodyA);
            ref B3BodyState stateB = ref b3GetBodyState(world, bodyB);
            Vector3 vA = !Unsafe.IsNullRef(ref stateA) ? stateA.linearVelocity : b3Vec3_zero;
            Vector3 vB = !Unsafe.IsNullRef(ref stateB) ? stateB.linearVelocity : b3Vec3_zero;

            Vector3 velocityError = b3Sub(b3Sub(vB, vA), joint.linearVelocity);
            Vector2 planarVelocityError = new Vector2(b3Dot(velocityError, axisX), b3Dot(velocityError, axisZ));
            Vector2 targetVelocity = new Vector2(b3Dot(joint.linearVelocity, axisX), b3Dot(joint.linearVelocity, axisZ));

            // Colorize ring by ratio of velocity error magnitude to target speed.
            B3HexColor color = B3HexColor.b3_colorWhite;
            float targetSpeed = b3Length2(targetVelocity);
            if (targetSpeed > 0.0f)
            {
                float t = b3ClampFloat(b3Length2(planarVelocityError) / targetSpeed, 0.0f, 1.0f);
                color = b3LerpColor(B3HexColor.b3_colorWhite, B3HexColor.b3_colorBlue, t);
            }

            float radius = draw.jointScale;
            Vector3 rx = b3MulSV(radius, axisX);
            Vector3 rz = b3MulSV(radius, axisZ);
            int segmentCount = 32;
            B3CosSin cs = b3ComputeCosSin(2.0f * B3_PI / segmentCount);
            float x1 = 1.0f;
            float y1 = 0.0f;
            B3Pos p1 = b3OffsetPos(frameB.p, rx);
            for (int i = 0; i < segmentCount; ++i)
            {
                float x2 = cs.cosine * x1 - cs.sine * y1;
                float y2 = cs.sine * x1 + cs.cosine * y1;
                B3Pos p2 = b3OffsetPos(frameB.p, b3Blend2(x2, rx, y2, rz));
                draw.DrawSegmentFcn(p1, p2, color, draw.context);
                x1 = x2;
                y1 = y2;
                p1 = p2;
            }

            if (joint.maxForce > 0.0f)
            {
                Vector3 force = b3Blend2(joint.impulse.X, rx, joint.impulse.Y, rz);
                Vector3 dir = b3Normalize(force);
                B3Pos origin = b3OffsetPos(frameB.p, b3MulSV(-radius, dir));
                float scale = world.inv_h / joint.maxForce;
                B3Pos tip = b3OffsetPos(origin, b3MulSV(scale, force));
                b3DrawArrow(draw, origin, tip, matrixB.cy, 0.1f * draw.jointScale, B3HexColor.b3_colorWhite);
            }
        }
    }
}
