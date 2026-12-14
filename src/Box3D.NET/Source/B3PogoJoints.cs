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
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3PogoJoints
    {
        /// <summary>
        /// Set the rest length of a pogo joint
        /// @param jointId The id for a pogo joint
        /// @param length The new pogo joint length
        /// </summary>
        public static void b3PogoJoint_SetRestLength(B3JointId jointId, float length)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(length) && length >= 0.0f) == false)
            {
                return;
            }

            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            if (joint.uj.pogoJoint.restLength == length)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            joint.uj.pogoJoint.restLength = length;
        }

        /// <summary>
        /// Get the rest length of a pogo joint
        /// </summary>
        public static float b3PogoJoint_GetRestLength(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.restLength;
        }

        /// <summary>
        /// Set the spring stiffness in Hertz
        /// </summary>
        public static void b3PogoJoint_SetSpringHertz(B3JointId jointId, float hertz)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz) && hertz >= 0.0f) == false)
            {
                return;
            }

            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            if (joint.uj.pogoJoint.hertz == hertz)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            joint.uj.pogoJoint.hertz = hertz;
        }

        /// <summary>
        /// Get the spring Hertz
        /// </summary>
        public static float b3PogoJoint_GetSpringHertz(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.hertz;
        }

        /// <summary>
        /// Set the spring damping ratio, non-dimensional
        /// </summary>
        public static void b3PogoJoint_SetSpringDampingRatio(B3JointId jointId, float dampingRatio)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio) && dampingRatio >= 0.0f) == false)
            {
                return;
            }

            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            if (joint.uj.pogoJoint.dampingRatio == dampingRatio)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            joint.uj.pogoJoint.dampingRatio = dampingRatio;
        }

        /// <summary>
        /// Get the spring damping ratio
        /// </summary>
        public static float b3PogoJoint_GetSpringDampingRatio(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.dampingRatio;
        }

        /// <summary>
        /// Set the max tension force, usually in Newtons.
        /// </summary>
        public static void b3PogoJoint_SetMaxTensionForce(B3JointId jointId, float force)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(force) && force >= 0.0f) == false)
            {
                return;
            }

            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            if (joint.uj.pogoJoint.maxTensionForce == force)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            joint.uj.pogoJoint.maxTensionForce = force;
        }

        /// <summary>
        /// Get the max tension force, usually in Newtons.
        /// </summary>
        public static float b3PogoJoint_GetMaxTensionForce(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.maxTensionForce;
        }

        /// <summary>
        /// Set the max compression force, usually in Newtons.
        /// </summary>
        public static void b3PogoJoint_SetMaxCompressionForce(B3JointId jointId, float force)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(force) && force >= 0.0f) == false)
            {
                return;
            }

            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            if (joint.uj.pogoJoint.maxCompressionForce == force)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            joint.uj.pogoJoint.maxCompressionForce = force;
        }

        /// <summary>
        /// Get the max compression force, usually in Newtons.
        /// </summary>
        public static float b3PogoJoint_GetMaxCompressionForce(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.maxCompressionForce;
        }

        /// <summary>
        /// Set the unit ground normal.
        /// </summary>
        public static void b3PogoJoint_SetNormal(B3JointId jointId, Vector3 normal)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(normal) && b3IsNormalized(normal)) == false)
            {
                return;
            }

            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            Vector3 current = joint.uj.pogoJoint.normal;
            if (current.X == normal.X && current.Y == normal.Y && current.Z == normal.Z)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            joint.uj.pogoJoint.normal = normal;
        }

        /// <summary>
        /// Get the unit ground normal.
        /// </summary>
        public static Vector3 b3PogoJoint_GetNormal(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.normal;
        }

        /// <summary>
        /// Get the current length of the pogo.
        /// </summary>
        public static float b3PogoJoint_GetCurrentLength(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);

            B3WorldTransform worldTransformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3Transform transformA = b3ToRelativeTransform(worldTransformA, worldTransformA.p);
            B3Transform transformB = b3ToRelativeTransform(b3GetBodyTransform(world, @base.bodyIdB), worldTransformA.p);

            Vector3 axis = b3RotateVector(b3MulQuat(transformB.q, @base.localFrameB.q), b3Vec3_axisY);
            Vector3 pA = b3TransformPoint(transformA, @base.localFrameA.p);
            Vector3 pB = b3TransformPoint(transformB, @base.localFrameB.p);
            return b3Dot(b3Sub(pB, pA), axis);
        }

        /// <summary>
        /// Get the internal pogo impulse.
        /// </summary>
        public static float b3PogoJoint_GetImpulse(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.impulse;
        }

        /// <summary>
        /// Get the internal pogo velocity.
        /// </summary>
        public static float b3PogoJoint_GetCurrentSpeed(B3JointId jointId)
        {
            ref B3JointSim joint = ref b3GetJointSimCheckType(jointId, B3JointType.b3_pogoJoint);
            return joint.uj.pogoJoint.velocity;
        }

        public static Vector3 b3GetPogoJointForce(B3World world, ref B3JointSim @base)
        {
            return b3MulSV(world.inv_h * @base.uj.pogoJoint.impulse, @base.uj.pogoJoint.normal);
        }

        public static void b3PreparePogoJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_pogoJoint);

            B3World world = context.world;

            // chase body id to the solver set where the body lives
            int idA = @base.bodyIdA;
            int idB = @base.bodyIdB;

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
            B3Matrix3 iA = bodySimA.invInertiaWorld;
            B3Matrix3 iB = bodySimB.invInertiaWorld;

            @base.invMassA = mA;
            @base.invMassB = mB;
            @base.invIA = iA;
            @base.invIB = iB;

            ref B3PogoJoint joint = ref @base.uj.pogoJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            // Compute joint anchor frames with world space rotation, relative to center of mass
            joint.frameA.q = b3MulQuat(bodySimA.transform.q, @base.localFrameA.q);
            joint.frameA.p = b3RotateVector(bodySimA.transform.q, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.frameB.q = b3MulQuat(bodySimB.transform.q, @base.localFrameB.q);
            joint.frameB.p = b3RotateVector(bodySimB.transform.q, b3Sub(@base.localFrameB.p, bodySimB.localCenter));

            // Compute the initial center delta. Incremental position updates are relative to this.
            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            Vector3 rnA = b3Cross(joint.frameA.p, joint.normal);
            Vector3 rnB = b3Cross(joint.frameB.p, joint.normal);
            float k = mA + mB + b3Dot(rnA, b3MulMV(iA, rnA)) + b3Dot(rnB, b3MulMV(iB, rnB));
            joint.linearMass = k > 0.0f ? 1.0f / k : 0.0f;

            if (context.enableWarmStarting == false)
            {
                joint.velocity = 0.0f;
                joint.impulse = 0.0f;
            }
        }

        public static void b3WarmStartPogoJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_pogoJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            ref B3PogoJoint joint = ref @base.uj.pogoJoint;

            if (joint.hertz == 0.0f)
            {
                joint.impulse = 0.0f;
                return;
            }

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            Vector3 linearImpulse = b3MulSV(joint.impulse, joint.normal);

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, linearImpulse);
                stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(iA, b3Cross(rA, linearImpulse)));
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, linearImpulse);
                stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(iB, b3Cross(rB, linearImpulse)));
            }
        }

        public static void b3SolvePogoJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            B3_ASSERT(@base.type == B3JointType.b3_pogoJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            // dummy state for static bodies
            B3BodyState dummyState = b3_identityBodyState;

            ref B3PogoJoint joint = ref @base.uj.pogoJoint;
            if (joint.hertz == 0.0f)
            {
                joint.impulse = 0.0f;
                joint.velocity = 0.0f;
                return;
            }

            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            Vector3 rA = b3RotateVector(stateA.deltaRotation, joint.frameA.p);
            Vector3 rB = b3RotateVector(stateB.deltaRotation, joint.frameB.p);

            float bias = 0.0f;
            if (useBias)
            {
                // This is a custom pogo position correction designed to avoid feeding velocity into
                // the mover body. Otherwise the mover can make huge jumps going up stairs. This still
                // works with continuous collision.

                Vector3 dcA = stateA.deltaPosition;
                Vector3 dcB = stateB.deltaPosition;
                Vector3 d = b3Add(b3Add(b3Sub(dcB, dcA), b3Sub(rB, rA)), joint.deltaCenter);

                // The pogo axis is usually fixed as the world y-axis. Different than the ground normal.
                Vector3 pogoAxis = b3RotateVector(joint.frameB.q, b3Vec3_axisY);
                float c = b3Dot(pogoAxis, d) - joint.restLength;

                // This could be divided by dot(joint->normal, pogoAxis) to account for the constraint
                // direction, but I'd rather diminish the pogo recovery rate than risk making it huge.
                joint.velocity = b3SpringDamper(joint.hertz, joint.dampingRatio, c, joint.velocity, context.h);
                bias = -joint.velocity;
            }

            Vector3 vr = b3Sub(b3Add(vB, b3Cross(wB, rB)), b3Add(vA, b3Cross(wA, rA)));
            float cdot = b3Dot(joint.normal, vr);

            float maxTensionImpulse = context.h * joint.maxTensionForce;
            float maxCompressionImpulse = context.h * joint.maxCompressionForce;
            float oldImpulse = joint.impulse;
            float impulse = -joint.linearMass * (cdot + bias);
            joint.impulse = b3ClampFloat(joint.impulse + impulse, -maxTensionImpulse, maxCompressionImpulse);
            impulse = joint.impulse - oldImpulse;

            Vector3 P = b3MulSV(impulse, joint.normal);
            vA = b3MulSub(vA, mA, P);
            wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
            vB = b3MulAdd(vB, mB, P);
            wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));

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

        public static void b3DrawPogoJoint(B3DebugDraw draw, B3World world, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3_ASSERT(@base.type == B3JointType.b3_pogoJoint);

            ref B3PogoJoint joint = ref @base.uj.pogoJoint;

            B3Pos pA = b3TransformWorldPoint(transformA, @base.localFrameA.p);
            B3Pos pB = b3TransformWorldPoint(transformB, @base.localFrameB.p);
            Vector3 axis = b3RotateVector(b3MulQuat(transformB.q, @base.localFrameB.q), b3Vec3_axisY);
            Vector3 perp1 = b3Perp(axis);
            Vector3 perp2 = b3Cross(axis, perp1);

            float length = b3Dot(b3SubPos(pB, pA), axis);
            B3Pos foot = b3OffsetPos(pB, b3MulSV(-length, axis));

            float force = world.inv_h * joint.impulse;

            // Tolerance for reaching max force.
            float saturation = 0.99f;

            B3HexColor color = default;
            if (joint.hertz == 0.0f)
            {
                color = B3HexColor.b3_colorGray;
            }
            else if (force > 0.0f && force >= saturation * joint.maxCompressionForce)
            {
                color = B3HexColor.b3_colorRed;
            }
            else if (force < 0.0f && -force >= saturation * joint.maxTensionForce)
            {
                color = B3HexColor.b3_colorRed;
            }
            else if (force > 0.0f)
            {
                color = B3HexColor.b3_colorLimeGreen;
            }
            else if (force < 0.0f)
            {
                color = B3HexColor.b3_colorDeepSkyBlue;
            }
            else
            {
                color = B3HexColor.b3_colorLightGray;
            }

            // Spring
            int segmentCount = 12;
            float width = 0.1f * scale;
            B3Pos p1 = pB;
            for (int i = 1; i <= segmentCount; ++i)
            {
                float side = i == segmentCount ? 0.0f : (i & 1) != 0 ? width : -width;
                float t = (float)i / segmentCount;
                B3Pos p2 = b3OffsetPos(pB, b3MulAdd(b3MulSV(-t * length, axis), side, perp2));
                draw.DrawSegmentFcn(p1, p2, color, draw.context);
                p1 = p2;
            }

            // Ground plane
            B3Pos rest = b3OffsetPos(pB, b3MulSV(-joint.restLength, axis));
            float tick = 1.5f * width;
            draw.DrawSegmentFcn(b3OffsetPos(rest, b3MulSV(-tick, perp1)), b3OffsetPos(rest, b3MulSV(tick, perp1)), B3HexColor.b3_colorWhite, draw.context);
            draw.DrawSegmentFcn(b3OffsetPos(rest, b3MulSV(-tick, perp2)), b3OffsetPos(rest, b3MulSV(tick, perp2)), B3HexColor.b3_colorWhite, draw.context);

            if (b3Length(b3SubPos(pA, foot)) > B3_LINEAR_SLOP)
            {
                draw.DrawSegmentFcn(foot, pA, B3HexColor.b3_colorDimGray, draw.context);
            }

            draw.DrawPointFcn(pA, 6.0f, color, draw.context);
            draw.DrawSegmentFcn(pA, b3OffsetPos(pA, b3MulSV(0.5f * scale, joint.normal)), B3HexColor.b3_colorOrange, draw.context);

            if (draw.drawJointExtras)
            {
                string buffer;
                buffer = $"length = {length:F3}, rest = {joint.restLength:F3}, f = {force:F1}, v = {joint.velocity:F3}";
                draw.DrawStringFcn(pB, buffer, color, draw.context);
            }
        }
    }
}
