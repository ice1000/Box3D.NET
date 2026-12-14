// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Solvers;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3TireJoints
    {
        /// <summary>
        /// Update the tire contact point. Usually from a ray or shape cast.
        /// </summary>
        public static void b3TireJoint_SetContact(B3JointId jointId, Vector3 localPointA, Vector3 normal)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(localPointA)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(normal) && b3IsNormalized(normal)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            ref B3TireJoint joint = ref @base.uj.tireJoint;

            B3Quat rotationA = b3GetBodyTransform(world, @base.bodyIdA).q;
            Vector3 localNormal = b3InvRotateVector(rotationA, normal);

            Vector3 p = @base.localFrameA.p;
            Vector3 n = joint.localNormal;
            if (p.X == localPointA.X && p.Y == localPointA.Y && p.Z == localPointA.Z && n.X == localNormal.X && n.Y == localNormal.Y && n.Z == localNormal.Z)
            {
                return;
            }

            @base.localFrameA.p = localPointA;
            joint.localNormal = localNormal;
        }

        /// <summary>
        /// Get the tire contact normal.
        /// </summary>
        public static Vector3 b3TireJoint_GetNormal(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            B3Quat rotationA = b3GetBodyTransform(world, @base.bodyIdA).q;
            return b3RotateVector(rotationA, @base.uj.tireJoint.localNormal);
        }

        /// <summary>
        /// Set the current brake force. Used to apply brakes.
        /// </summary>
        public static void b3TireJoint_SetBrakeForce(B3JointId jointId, float force)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(force) && force >= 0.0f) == false)
            {
                return;
            }

            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            if (@base.uj.tireJoint.brakeForce == force)
            {
                return;
            }

            B3World world = b3GetWorld(jointId.world0);
            @base.uj.tireJoint.brakeForce = force;
        }

        /// <summary>
        /// Get the current brake force.
        /// </summary>
        public static float b3TireJoint_GetBrakeForce(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return @base.uj.tireJoint.brakeForce;
        }

        /// <summary>
        /// Distance of contact point to the axle accounting for lean. Equal to the wheel radius
        /// when lean is zero.
        /// </summary>
        public static float b3GetTireContactRadius(in B3TireJoint joint, Vector3 normal, Vector3 axle)
        {
            float lean = b3Dot(normal, axle);
            float upright = MathF.Sqrt(b3MaxFloat(0.0f, 1.0f - lean * lean));
            return (joint.radius - joint.halfWidth) * upright + joint.halfWidth;
        }

        public static float b3ComputeSuspensionLength(in B3JointSim @base, B3WorldTransform transformA, B3WorldTransform transformB)
        {
            ref readonly B3TireJoint joint = ref @base.uj.tireJoint;
            B3Pos pA = b3TransformWorldPoint(transformA, @base.localFrameA.p);
            B3Pos mount = b3TransformWorldPoint(transformB, @base.localFrameB.p);
            Vector3 normal = b3RotateVector(transformA.q, joint.localNormal);
            B3Quat frameQB = b3MulQuat(transformB.q, @base.localFrameB.q);
            Vector3 axis = b3RotateVector(frameQB, b3Vec3_axisX);
            Vector3 axle = b3RotateVector(frameQB, b3Vec3_axisZ);
            float cosine = b3MaxFloat(b3Dot(axis, normal), B3_TIRE_MIN_COSINE);
            float clearance = b3Dot(b3SubPos(mount, pA), normal) - b3GetTireContactRadius(joint, normal, axle);
            return clearance / cosine;
        }

        /// <summary>
        /// Get the current suspension length.
        /// </summary>
        public static float b3TireJoint_GetSuspensionLength(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            B3WorldTransform transformA = b3GetBodyTransform(world, @base.bodyIdA);
            B3WorldTransform transformB = b3GetBodyTransform(world, @base.bodyIdB);
            return b3ComputeSuspensionLength(@base, transformA, transformB);
        }

        /// <summary>
        /// Get the suspension normal force.
        /// </summary>
        public static float b3TireJoint_GetNormalForce(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return world.inv_h * (@base.uj.tireJoint.suspensionImpulse + @base.uj.tireJoint.stopImpulse);
        }

        /// <summary>
        /// Get the friction lateral (side-ways) force.
        /// </summary>
        public static float b3TireJoint_GetLateralForce(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return world.inv_h * @base.uj.tireJoint.lateralImpulse;
        }

        /// <summary>
        /// Get the rolling (grip) force.
        /// </summary>
        public static float b3TireJoint_GetRollingForce(B3JointId jointId)
        {
            B3World world = b3GetWorld(jointId.world0);
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return world.inv_h * @base.uj.tireJoint.rollingImpulse;
        }

        /// <summary>
        /// Is the tire friction at the limit?
        /// </summary>
        public static bool b3TireJoint_IsSaturated(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return @base.uj.tireJoint.saturated;
        }

        /// <summary>
        /// Get the suspension impulse.
        /// </summary>
        public static float b3TireJoint_GetSuspensionImpulse(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return @base.uj.tireJoint.suspensionImpulse;
        }

        /// <summary>
        /// Get the stop impulse (bottom out).
        /// </summary>
        public static float b3TireJoint_GetStopImpulse(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return @base.uj.tireJoint.stopImpulse;
        }

        /// <summary>
        /// Get the lateral friction impulse.
        /// </summary>
        public static float b3TireJoint_GetLateralImpulse(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return @base.uj.tireJoint.lateralImpulse;
        }

        /// <summary>
        /// Get the forward friction impulse.
        /// </summary>
        public static float b3TireJoint_GetRollingImpulse(B3JointId jointId)
        {
            ref B3JointSim @base = ref b3GetJointSimCheckType(jointId, B3JointType.b3_tireJoint);
            return @base.uj.tireJoint.rollingImpulse;
        }

        public static Vector3 b3GetTireJointForce(B3World world, ref B3JointSim @base)
        {
            ref B3TireJoint joint = ref @base.uj.tireJoint;
            Vector3 impulse = b3MulSV(joint.suspensionImpulse + joint.stopImpulse, joint.normal);
            impulse = b3MulAdd(impulse, joint.lateralImpulse, joint.lateralAxis);
            impulse = b3MulAdd(impulse, joint.rollingImpulse, joint.rollingAxis);
            return b3MulSV(world.inv_h, impulse);
        }

        public static float b3ComputeAxialMass(float mA, float mB, B3Matrix3 iA, B3Matrix3 iB, Vector3 rA, Vector3 rB, Vector3 axis)
        {
            Vector3 rnA = b3Cross(rA, axis);
            Vector3 rnB = b3Cross(rB, axis);
            float k = mA + mB + b3Dot(rnA, b3MulMV(iA, rnA)) + b3Dot(rnB, b3MulMV(iB, rnB));
            return k > 0.0f ? 1.0f / k : 0.0f;
        }

        public static void b3PrepareTireJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_tireJoint);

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

            float mA = bodySimA.invMass;
            float mB = bodySimB.invMass;
            B3Matrix3 iA = bodySimA.invInertiaWorld;
            B3Matrix3 iB = bodySimB.invInertiaWorld;

            @base.invMassA = mA;
            @base.invMassB = mB;
            @base.invIA = iA;
            @base.invIB = iB;

            ref B3TireJoint joint = ref @base.uj.tireJoint;
            joint.indexA = bodyA.setIndex == (int)B3SetType.b3_awakeSet ? localIndexA : B3_NULL_INDEX;
            joint.indexB = bodyB.setIndex == (int)B3SetType.b3_awakeSet ? localIndexB : B3_NULL_INDEX;

            B3Quat qA = bodySimA.transform.q;
            B3Quat qB = bodySimB.transform.q;
            B3Quat frameQB = b3MulQuat(qB, @base.localFrameB.q);

            joint.originA = b3RotateVector(qA, b3Sub(@base.localFrameA.p, bodySimA.localCenter));
            joint.mountB = b3RotateVector(qB, b3Sub(@base.localFrameB.p, bodySimB.localCenter));
            joint.axis = b3RotateVector(frameQB, b3Vec3_axisX);
            joint.deltaCenter = b3SubPos(bodySimB.center, bodySimA.center);

            Vector3 normal = b3RotateVector(qA, joint.localNormal);
            joint.normal = normal;
            joint.cosine = b3MaxFloat(b3Dot(joint.axis, normal), B3_TIRE_MIN_COSINE);

            Vector3 axle = b3RotateVector(frameQB, b3Vec3_axisZ);
            joint.contactRadius = b3GetTireContactRadius(joint, normal, axle);

            Vector3 separation = b3Sub(b3Add(joint.deltaCenter, joint.mountB), joint.originA);
            float clearance = b3Dot(separation, normal) - joint.contactRadius;
            float length = b3ClampFloat(clearance / joint.cosine, 0.0f, joint.maxLength);

            Vector3 wheelContact = b3Sub(b3MulSub(joint.mountB, length, joint.axis), b3MulSV(joint.contactRadius, normal));
            joint.anchorB = wheelContact;

            Vector3 contactFromA = b3Add(joint.deltaCenter, wheelContact);
            float height = b3Dot(b3Sub(contactFromA, joint.originA), normal);
            joint.anchorA = b3MulSub(contactFromA, height, normal);
            joint.frictionAnchorB = b3MulAdd(wheelContact, joint.forceHeight, normal);

            Vector3 lateral = b3MulSub(axle, b3Dot(axle, normal), normal);
            float lateralLength = 0.0f;
            lateral = b3GetLengthAndNormalize(ref lateralLength, lateral);
            if (lateralLength < 0.1f)
            {
                lateral = b3Perp(normal);
            }
            joint.lateralAxis = lateral;
            joint.rollingAxis = b3Cross(normal, lateral);

            joint.normalMass = b3ComputeAxialMass(mA, mB, iA, iB, joint.anchorA, joint.anchorB, normal);
            joint.lateralMass = b3ComputeAxialMass(mA, mB, iA, iB, joint.anchorA, joint.frictionAnchorB, lateral);
            joint.rollingMass = b3ComputeAxialMass(mA, mB, iA, iB, joint.anchorA, joint.frictionAnchorB, joint.rollingAxis);

            // Softness for extension, compression, and bottom out.
            joint.springSoftness = b3MakeSoft(joint.hertz, joint.dampingRatio, context.h);
            joint.bumpSoftness = b3MakeSoft(joint.hertz, joint.bumpDampingRatio, context.h);
            joint.stopSoftness = b3MakeSoft(joint.stopHertz, joint.stopDampingRatio, context.h);

            if (context.enableWarmStarting == false)
            {
                joint.suspensionImpulse = 0.0f;
                joint.stopImpulse = 0.0f;
                joint.lateralImpulse = 0.0f;
                joint.rollingImpulse = 0.0f;
            }
        }

        public static void b3WarmStartTireJoint(ref B3JointSim @base, B3StepContext context)
        {
            B3_ASSERT(@base.type == B3JointType.b3_tireJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            ref B3TireJoint joint = ref @base.uj.tireJoint;

            B3BodyState dummyState = b3_identityBodyState;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 normalImpulse = b3MulSV(joint.suspensionImpulse + joint.stopImpulse, joint.normal);
            Vector3 frictionImpulse = b3MulSV(joint.lateralImpulse, joint.lateralAxis);
            frictionImpulse = b3MulAdd(frictionImpulse, joint.rollingImpulse, joint.rollingAxis);
            Vector3 linearImpulse = b3Add(normalImpulse, frictionImpulse);

            Vector3 angularImpulseA = b3Cross(joint.anchorA, linearImpulse);
            Vector3 angularImpulseB = b3Add(b3Cross(joint.anchorB, normalImpulse), b3Cross(joint.frictionAnchorB, frictionImpulse));

            if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateA.linearVelocity = b3MulSub(stateA.linearVelocity, mA, linearImpulse);
                stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(iA, angularImpulseA));
            }

            if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
            {
                stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, mB, linearImpulse);
                stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(iB, angularImpulseB));
            }
        }

        public static void b3SolveTireJoint(ref B3JointSim @base, B3StepContext context, bool useBias)
        {
            B3_ASSERT(@base.type == B3JointType.b3_tireJoint);

            float mA = @base.invMassA;
            float mB = @base.invMassB;
            B3Matrix3 iA = @base.invIA;
            B3Matrix3 iB = @base.invIB;

            ref B3TireJoint joint = ref @base.uj.tireJoint;

            B3BodyState dummyState = b3_identityBodyState;
            ref B3BodyState stateA = ref (joint.indexA == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexA]);
            ref B3BodyState stateB = ref (joint.indexB == B3_NULL_INDEX ? ref dummyState : ref context.states[joint.indexB]);

            Vector3 vA = stateA.linearVelocity;
            Vector3 wA = stateA.angularVelocity;
            Vector3 vB = stateB.linearVelocity;
            Vector3 wB = stateB.angularVelocity;

            Vector3 normal = joint.normal;
            Vector3 anchorA = joint.anchorA;
            Vector3 anchorB = joint.anchorB;

            Vector3 originA = b3RotateVector(stateA.deltaRotation, joint.originA);
            Vector3 mountB = b3RotateVector(stateB.deltaRotation, joint.mountB);
            Vector3 dp = b3Sub(stateB.deltaPosition, stateA.deltaPosition);
            Vector3 separation = b3Add(b3Add(dp, joint.deltaCenter), b3Sub(mountB, originA));
            float clearance = b3Dot(separation, normal) - joint.contactRadius;

            // Suspension
            {
                float oldImpulse = joint.suspensionImpulse;
                float newImpulse = 0.0f;

                // Compute extension for speculative suspension.
                float band = B3_LINEAR_SLOP;
                float extension = clearance - joint.maxLength * joint.cosine;

                // Require a small amount of compression to engage the suspension fully.
                if (joint.hertz > 0.0f && extension <= -band)
                {
                    float c = clearance - joint.restLength * joint.cosine;
                    float vn = b3Dot(b3Sub(b3Add(vB, b3Cross(wB, anchorB)), b3Add(vA, b3Cross(wA, anchorA))), normal);

                    // Used different softness for compression and extension. Lower damping on compression to smooth the ride.
                    B3Softness softness = vn < 0.0f ? joint.bumpSoftness : joint.springSoftness;
                    float impulse2 = -softness.massScale * joint.normalMass * (vn + softness.biasRate * c) - softness.impulseScale * oldImpulse;
                    float maxImpulse = context.h * joint.maxSuspensionForce;
                    newImpulse = b3ClampFloat(oldImpulse + impulse2, 0.0f, maxImpulse);
                }
                else if (joint.hertz > 0.0f)
                {
                    // The suspension is extended. Use a speculative spring. Don't apply more force than the preload.
                    float omega = 2.0f * B3_PI * joint.hertz;
                    float preload = joint.normalMass * omega * omega * ((joint.restLength - joint.maxLength) * joint.cosine + band);
                    float maxImpulse = context.h * b3MinFloat(preload, joint.maxSuspensionForce);

                    if (maxImpulse > 0.0f)
                    {
                        float bias = 0.0f;
                        float massScale = 1.0f;
                        float impulseScale = 0.0f;

                        if (extension > 0.0f)
                        {
                            bias = extension * context.inv_h;
                        }
                        else if (useBias)
                        {
                            B3Softness softness = joint.indexA == B3_NULL_INDEX ? context.staticSoftness : context.contactSoftness;
                            bias = b3MaxFloat(softness.massScale * softness.biasRate * extension, -context.world.contactSpeed);
                            massScale = softness.massScale;
                            impulseScale = softness.impulseScale;
                        }

                        float vn = b3Dot(b3Sub(b3Add(vB, b3Cross(wB, anchorB)), b3Add(vA, b3Cross(wA, anchorA))), normal);
                        float impulse3 = -joint.normalMass * (massScale * vn + bias) - impulseScale * oldImpulse;
                        newImpulse = b3ClampFloat(oldImpulse + impulse3, 0.0f, maxImpulse);
                    }
                }

                joint.suspensionImpulse = newImpulse;
                float impulse = newImpulse - oldImpulse;

                Vector3 P = b3MulSV(impulse, normal);
                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, b3Cross(anchorA, P)));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, b3Cross(anchorB, P)));
            }

            // Bottom out
            {
                float bias = 0.0f;
                float massScale = 1.0f;
                float impulseScale = 0.0f;

                bool active = true;
                if (joint.stopHertz > 0.0f)
                {
                    // Bottom out?
                    active = clearance <= 0.0f;
                    bias = joint.stopSoftness.massScale * joint.stopSoftness.biasRate * clearance;
                    massScale = joint.stopSoftness.massScale;
                    impulseScale = joint.stopSoftness.impulseScale;
                }
                else if (clearance > 0.0f)
                {
                    // Speculative
                    bias = clearance * context.inv_h;
                }
                else if (useBias)
                {
                    B3Softness softness = joint.indexA == B3_NULL_INDEX ? context.staticSoftness : context.contactSoftness;
                    bias = b3MaxFloat(softness.massScale * softness.biasRate * clearance, -context.world.contactSpeed);
                    massScale = softness.massScale;
                    impulseScale = softness.impulseScale;
                }

                float vn = b3Dot(b3Sub(b3Add(vB, b3Cross(wB, anchorB)), b3Add(vA, b3Cross(wA, anchorA))), normal);
                float impulse = -joint.normalMass * (massScale * vn + bias) - impulseScale * joint.stopImpulse;
                float newImpulse = active ? b3MaxFloat(joint.stopImpulse + impulse, 0.0f) : 0.0f;
                impulse = newImpulse - joint.stopImpulse;
                joint.stopImpulse = newImpulse;

                Vector3 P = b3MulSV(impulse, normal);
                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, b3Cross(anchorA, P)));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, b3Cross(anchorB, P)));
            }

            // Friction. Technically shouldn't eval during bias, but testing shows it works better with it and performance
            // doesn't matter much for this joint.
            {
                Vector3 frictionAnchorB = joint.frictionAnchorB;
                Vector3 lateral = joint.lateralAxis;
                Vector3 rolling = joint.rollingAxis;

                float normalImpulse = joint.suspensionImpulse + joint.stopImpulse;

                Vector3 dv = b3Sub(b3Add(vB, b3Cross(wB, frictionAnchorB)), b3Add(vA, b3Cross(wA, anchorA)));
                float lateralImpulse = joint.lateralImpulse - joint.lateralMass * b3Dot(dv, lateral);
                float rollingImpulse = joint.rollingImpulse - joint.rollingMass * b3Dot(dv, rolling);

                // Braking.
                float maxBrakeImpulse = context.h * joint.brakeForce + joint.rollingResistance * normalImpulse;
                rollingImpulse = b3ClampFloat(rollingImpulse, -maxBrakeImpulse, maxBrakeImpulse);

                // Lateral and longitudinal friction. Restricted to an ellipse.
                float maxLateral = joint.lateralFriction * normalImpulse;
                float maxRolling = joint.rollingFriction * normalImpulse;
                bool saturated = false;
                if (maxLateral > 0.0f && maxRolling > 0.0f)
                {
                    float x = lateralImpulse / maxLateral;
                    float y = rollingImpulse / maxRolling;
                    float s2 = x * x + y * y;
                    if (s2 > 1.0f)
                    {
                        float s = 1.0f / MathF.Sqrt(s2);
                        lateralImpulse *= s;
                        rollingImpulse *= s;
                        saturated = true;
                    }
                }
                else
                {
                    lateralImpulse = b3ClampFloat(lateralImpulse, -maxLateral, maxLateral);
                    rollingImpulse = b3ClampFloat(rollingImpulse, -maxRolling, maxRolling);
                }

                joint.saturated = saturated;

                float deltaLateral = lateralImpulse - joint.lateralImpulse;
                float deltaRolling = rollingImpulse - joint.rollingImpulse;
                joint.lateralImpulse = lateralImpulse;
                joint.rollingImpulse = rollingImpulse;

                Vector3 P = b3MulAdd(b3MulSV(deltaLateral, lateral), deltaRolling, rolling);
                vA = b3MulSub(vA, mA, P);
                wA = b3Sub(wA, b3MulMV(iA, b3Cross(anchorA, P)));
                vB = b3MulAdd(vB, mB, P);
                wB = b3Add(wB, b3MulMV(iB, b3Cross(frictionAnchorB, P)));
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

        public static void b3DrawTireJoint(B3DebugDraw draw, B3World world, ref B3JointSim @base, B3WorldTransform transformA,
            B3WorldTransform transformB, float scale)
        {
            B3_ASSERT(@base.type == B3JointType.b3_tireJoint);

            ref B3TireJoint joint = ref @base.uj.tireJoint;

            B3Quat frameQB = b3MulQuat(transformB.q, @base.localFrameB.q);
            Vector3 axis = b3RotateVector(frameQB, b3Vec3_axisX);
            Vector3 axle = b3RotateVector(frameQB, b3Vec3_axisZ);
            Vector3 normal = b3RotateVector(transformA.q, joint.localNormal);
            B3Pos pA = b3TransformWorldPoint(transformA, @base.localFrameA.p);
            B3Pos mount = b3TransformWorldPoint(transformB, @base.localFrameB.p);

            float length = b3ComputeSuspensionLength(@base, transformA, transformB);
            float drawLength = b3ClampFloat(length, 0.0f, joint.maxLength);
            B3Pos hub = b3OffsetPos(mount, b3MulSV(-drawLength, axis));

            float normalForce = world.inv_h * (joint.suspensionImpulse + joint.stopImpulse);

            B3HexColor color = default;
            if (normalForce == 0.0f)
            {
                color = B3HexColor.b3_colorGray;
            }
            else if (joint.saturated)
            {
                color = B3HexColor.b3_colorRed;
            }
            else if (joint.stopImpulse > 0.0f)
            {
                color = B3HexColor.b3_colorOrange;
            }
            else
            {
                color = B3HexColor.b3_colorLimeGreen;
            }

            draw.DrawSegmentFcn(mount, hub, B3HexColor.b3_colorWhite, draw.context);
            draw.DrawPointFcn(mount, 5.0f, B3HexColor.b3_colorWhite, draw.context);

            Vector3 u = b3Cross(axle, axis);
            float ul = 0.0f;
            u = b3GetLengthAndNormalize(ref ul, u);
            Vector3 v = b3Cross(axle, u);

            int segmentCount = 16;
            float radius = joint.radius;
            B3Pos p1 = b3OffsetPos(hub, b3MulSV(radius, u));
            for (int i = 1; i <= segmentCount; ++i)
            {
                float angle = 2.0f * B3_PI * i / segmentCount;
                B3CosSin cs = b3ComputeCosSin(angle);
                Vector3 offset = b3MulAdd(b3MulSV(radius * cs.cosine, u), radius * cs.sine, v);
                B3Pos p2 = b3OffsetPos(hub, offset);
                draw.DrawSegmentFcn(p1, p2, color, draw.context);
                p1 = p2;
            }

            draw.DrawPointFcn(pA, 6.0f, color, draw.context);
            draw.DrawSegmentFcn(pA, b3OffsetPos(pA, b3MulSV(0.25f * radius, normal)), B3HexColor.b3_colorOrange, draw.context);

            if (draw.drawJointExtras)
            {
                string buffer;
                buffer = $"L = {length:F3}, N = {normalForce:F0}, lat = {world.inv_h * joint.lateralImpulse:F0}, roll = {world.inv_h * joint.rollingImpulse:F0}";
                draw.DrawStringFcn(hub, buffer, color, draw.context);
            }
        }
    }
}
