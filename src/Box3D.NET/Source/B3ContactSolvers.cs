// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ContactSolverWide4;
using static Box3D.NET.B3ContactSolverWide8;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3ContactSolvers
    {
        /// <summary>
        /// Prepare overflow constraints
        /// </summary>
        public static void b3PrepareContacts_Overflow(B3StepContext context)
        {
            B3World world = context.world;
            Span<B3BodySim> bodySims = context.sims;
            Span<B3BodyState> states = context.states;

            float warmStartScale = world.enableWarmStarting ? 1.0f : 0.0f;
            bool anyRestitution = false;

            // Used for friction center weighting.
            float invTau = 1.0f / B3_SPECULATIVE_DISTANCE;

            B3GraphColor overflow = world.constraintGraph.colors[B3_OVERFLOW_INDEX];
            B3ManifoldConstraint[] manifoldBase = overflow.manifoldConstraints;
            Span<B3ContactConstraint> @base = overflow.contactConstraints;
            Span<B3ContactSpec> specs = overflow.contacts.data;
            int contactCount = overflow.contacts.count;

            for (int index = 0; index < contactCount; ++index)
            {
                ref B3ContactConstraint contactConstraint = ref @base[index];

                int contactId = specs[index].contactId;
                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                B3_ASSERT(contact.contactId == contactId);

                int indexA = b3DecodeAwakeIndex(contact.encodedBodySimA);
                int indexB = b3DecodeAwakeIndex(contact.encodedBodySimB);

                b3PrepareRecycledContact(contact, bodySims, context.staticSims);

                {
                    B3Body bodyA = b3Array_Get(ref world.bodies, contact.edges[0].bodyId);
                    B3Body bodyB = b3Array_Get(ref world.bodies, contact.edges[1].bodyId);
                    B3_ASSERT(contact.encodedBodySimA == b3EncodeBodySimIndex(bodyA));
                    B3_ASSERT(contact.encodedBodySimB == b3EncodeBodySimIndex(bodyB));
                }

                uint simFlags = 0;

                // Body A data
                float mA = 0.0f;
                B3Matrix3 iA = default;

                if (indexA == B3_NULL_INDEX)
                {
                    mA = 0.0f;
                    iA = b3Mat3_zero;
                }
                else
                {
                    ref B3BodySim simA = ref bodySims[indexA];
                    mA = simA.invMass;
                    iA = simA.invInertiaWorld;
                    simFlags |= simA.flags;
                }

                // Body B data
                float mB = 0.0f;
                B3Matrix3 iB = default;

                if (indexB == B3_NULL_INDEX)
                {
                    mB = 0.0f;
                    iB = b3Mat3_zero;
                }
                else
                {
                    ref B3BodySim simB = ref bodySims[indexB];
                    mB = simB.invMass;
                    iB = simB.invInertiaWorld;
                    simFlags |= simB.flags;
                }

                // When a body has a TOI event, we make the contact rigid by putting it slightly into the speculative band.
                float separationFloor = (simFlags & (uint)B3BodyFlags.b3_hadTimeOfImpact) != 0 ? B3_TOI_RIGID_SEPARATION : -float.MaxValue;

                int manifoldCount = contact.manifoldCount;
                contactConstraint.contact = contact;
                contactConstraint.manifoldCount = manifoldCount;
                contactConstraint.indexA = indexA;
                contactConstraint.indexB = indexB;
                contactConstraint.invIA = iA;
                contactConstraint.invMassA = mA;
                contactConstraint.invIB = iB;
                contactConstraint.invMassB = mB;
                contactConstraint.rollingMass = b3InvertMatrix(b3AddMM(iA, iB));
                contactConstraint.softness = (contact.flags & (uint)B3ContactFlags.b3_contactStaticFlag) != 0 ? context.staticSoftness : context.contactSoftness;
                contactConstraint.friction = contact.friction;
                contactConstraint.restitution = contact.restitution;
                contactConstraint.rollingResistance = contact.rollingResistance;

                // Only sample contact point normal velocity if needed.
                bool haveRestitution = contact.restitution > 0.0f;
                bool hitEvents = (contact.flags & (uint)B3ContactFlags.b3_simEnableHitEvent) != 0;
                bool sampleVelocity = haveRestitution || hitEvents;
                anyRestitution = anyRestitution || haveRestitution;

                Vector3 vA = b3Vec3_zero;
                Vector3 wA = b3Vec3_zero;
                Vector3 vB = b3Vec3_zero;
                Vector3 wB = b3Vec3_zero;

                if (sampleVelocity)
                {
                    if (indexA != B3_NULL_INDEX)
                    {
                        vA = states[indexA].linearVelocity;
                        wA = states[indexA].angularVelocity;
                    }

                    if (indexB != B3_NULL_INDEX)
                    {
                        vB = states[indexB].linearVelocity;
                        wB = states[indexB].angularVelocity;
                    }
                }

                B3Slice<B3ManifoldConstraint> manifoldConstraints = new B3Slice<B3ManifoldConstraint>(manifoldBase, specs[index].manifoldStart);
                contactConstraint.constraints = manifoldConstraints;

                Span<B3Manifold> manifolds = contact.manifolds;
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3Manifold manifold = ref manifolds[manifoldIndex];
                    ref B3ManifoldConstraint constraint = ref manifoldConstraints[manifoldIndex];
                    int pointCount = manifold.pointCount;
                    Vector3 normal = manifold.normal;
                    Vector3 tangent1 = b3Perp(normal);
                    Vector3 tangent2 = b3Cross(tangent1, normal);

                    constraint.pointCount = pointCount;
                    constraint.normal = normal;
                    constraint.tangent1 = tangent1;
                    constraint.tangent2 = tangent2;

                    // Stiffer for static contacts to avoid bodies getting pushed through the ground
                    constraint.tangentVelocity1 = b3Dot(contact.tangentVelocity, constraint.tangent1);
                    constraint.tangentVelocity2 = b3Dot(contact.tangentVelocity, constraint.tangent2);

                    Vector3 centerA = b3Vec3_zero;
                    Vector3 centerB = b3Vec3_zero;
                    float totalFrictionWeight = 0.0f;

                    for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                    {
                        ref B3ManifoldConstraintPoint cp = ref constraint.points[pointIndex];

                        // Copy data from manifold point
                        ref B3ManifoldPoint mp = ref manifold.points[pointIndex];
                        cp.rA = mp.anchorA;
                        cp.rB = mp.anchorB;

                        float s = mp.separation;
                        if (s > B3_TOI_RIGID_SEPARATION_LIMIT)
                        {
                            s = b3MaxFloat(s, separationFloor);
                        }

                        cp.baseSeparation = s - b3Dot(b3Sub(cp.rB, cp.rA), normal);
                        cp.normalImpulse = warmStartScale * mp.normalImpulse;
                        cp.totalNormalImpulse = 0.0f;
                        cp.restitutionImpulse = 0.0f;

                        Vector3 rA = cp.rA;
                        Vector3 rB = cp.rB;

                        Vector3 rnA = b3Cross(rA, normal);
                        Vector3 rnB = b3Cross(rB, normal);
                        float kNormal = mA + mB + b3Dot(rnA, b3MulMV(iA, rnA)) + b3Dot(rnB, b3MulMV(iB, rnB));
                        cp.normalMass = kNormal > 0.0f ? 1.0f / kNormal : 0.0f;

                        // Only compute the normal velocity terms if needed.
                        if (sampleVelocity)
                        {
                            Vector3 vrA = b3Add(vA, b3Cross(wA, rA));
                            Vector3 vrB = b3Add(vB, b3Cross(wB, rB));
                            float vn = b3Dot(normal, b3Sub(vrB, vrA));

                            cp.relativeVelocity = vn;
                            mp.normalVelocity = hitEvents ? vn : 0.0f;
                        }
                        else
                        {
                            cp.relativeVelocity = 0.0f;
                            mp.normalVelocity = 0.0f;
                        }

                        // C0 friction center decay. Needed to prevent spinning top drift (GyroscopicPrecession sample).
                        // Contacts with separation greater than twice the speculative distance only matter for CCD and
                        // should not contribute to the friction center. They are not important for jitter reduction. Closer
                        // points may begin to touch on and off, so the friction center needs to move smoothly.
                        // Epsilon to avoid a branch below (or divide by zero). Small enough to get washed out normally.
                        //
                        // Dirk suggested to weight the points by their normal impulse. This would use the total impulse from
                        // the previous time step. I suspect this could jump around if the active point set jitters, leading
                        // to a limit cycle.
                        float weight = b3ClampFloat(2.0f - s * invTau, B3_MIN_FRICTION_WEIGHT, 1.0f);
                        centerA = b3MulAdd(centerA, weight, rA);
                        centerB = b3MulAdd(centerB, weight, rB);
                        totalFrictionWeight += weight;
                    }

                    float invWeight = 1.0f / totalFrictionWeight;
                    centerA = b3MulSV(invWeight, centerA);
                    centerB = b3MulSV(invWeight, centerB);
                    constraint.centerA = centerA;
                    constraint.centerB = centerB;

                    for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                    {
                        ref B3ManifoldConstraintPoint cp = ref constraint.points[pointIndex];
                        cp.leverArm = b3Distance(cp.rA, centerA);
                    }

                    Vector3 rtA1 = b3Cross(centerA, tangent1);
                    Vector3 rtA2 = b3Cross(centerA, tangent2);
                    Vector3 rtB1 = b3Cross(centerB, tangent1);
                    Vector3 rtB2 = b3Cross(centerB, tangent2);

                    {
                        B3Matrix2 k = default;
                        k.cx.X = mA + mB + b3Dot(rtA1, b3MulMV(iA, rtA1)) + b3Dot(rtB1, b3MulMV(iB, rtB1));
                        k.cy.Y = mA + mB + b3Dot(rtA2, b3MulMV(iA, rtA2)) + b3Dot(rtB2, b3MulMV(iB, rtB2));
                        k.cx.Y = k.cy.X = b3Dot(rtA1, b3MulMV(iA, rtA2)) + b3Dot(rtB1, b3MulMV(iB, rtB2));

                        constraint.tangentMass = b3Invert2(k);
                        constraint.frictionImpulse.X = warmStartScale * b3Dot(manifold.frictionImpulse, tangent1);
                        constraint.frictionImpulse.Y = warmStartScale * b3Dot(manifold.frictionImpulse, tangent2);
                    }

                    {
                        float k = b3Dot(normal, b3MulMV(b3AddMM(iA, iB), normal));
                        constraint.twistMass = k > 0.0f ? 1.0f / k : 0.0f;
                        constraint.twistImpulse = warmStartScale * manifold.twistImpulse;
                    }

                    {
                        constraint.rollingImpulse = b3MulSV(warmStartScale, manifold.rollingImpulse);
                    }
                }
            }

            if (anyRestitution)
            {
                b3AtomicStoreInt(ref context.anyRestitution, 1);
            }
        }

        public static void b3WarmStartContacts_Overflow(B3StepContext context)
        {
            B3World world = context.world;
            B3GraphColor color = world.constraintGraph.colors[B3_OVERFLOW_INDEX];
            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            Span<B3BodyState> states = awakeSet.bodyStates.data;
            Span<B3ContactConstraint> constraints = color.contactConstraints;

            // This is a dummy state to represent a static body because static bodies don't have a solver body.
            B3BodyState dummyState = b3_identityBodyState;

            int contactCount = color.contacts.count;

            for (int constraintIndex = 0; constraintIndex < contactCount; ++constraintIndex)
            {
                ref readonly B3ContactConstraint contactConstraint = ref constraints[constraintIndex];

                Vector3 linearImpulse = b3Vec3_zero;
                Vector3 angularImpulseA = b3Vec3_zero;
                Vector3 angularImpulseB = b3Vec3_zero;

                int manifoldCount = contactConstraint.manifoldCount;
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ManifoldConstraint constraint = ref contactConstraint.constraints[manifoldIndex];

                    // Normal impulses
                    Vector3 normal = constraint.normal;
                    float totalNormalImpulse = 0.0f;
                    Vector3 momentA = b3Vec3_zero;
                    Vector3 momentB = b3Vec3_zero;

                    int pointCount = constraint.pointCount;
                    for (int j = 0; j < pointCount; ++j)
                    {
                        ref readonly B3ManifoldConstraintPoint cp = ref constraint.points[j];

                        // fixed anchors
                        totalNormalImpulse += cp.normalImpulse;
                        momentA = b3MulAdd(momentA, cp.normalImpulse, cp.rA);
                        momentB = b3MulAdd(momentB, cp.normalImpulse, cp.rB);
                    }

                    // Central friction
                    Vector3 frictionImpulse = b3MulSV(constraint.frictionImpulse.X, constraint.tangent1);
                    frictionImpulse = b3MulAdd(frictionImpulse, constraint.frictionImpulse.Y, constraint.tangent2);

                    linearImpulse = b3Add(linearImpulse, b3MulAdd(frictionImpulse, totalNormalImpulse, normal));

                    // Central twist friction
                    Vector3 twistImpulse = b3MulSV(constraint.twistImpulse, normal);

                    Vector3 angularA = b3Add(b3Add(b3Cross(momentA, normal), b3Cross(constraint.centerA, frictionImpulse)), twistImpulse);
                    Vector3 angularB = b3Add(b3Add(b3Cross(momentB, normal), b3Cross(constraint.centerB, frictionImpulse)), twistImpulse);

                    // Rolling resistance
                    angularImpulseA = b3Add(angularImpulseA, b3Add(angularA, constraint.rollingImpulse));
                    angularImpulseB = b3Add(angularImpulseB, b3Add(angularB, constraint.rollingImpulse));
                }

                int indexA = contactConstraint.indexA;
                int indexB = contactConstraint.indexB;

                ref B3BodyState stateA = ref (indexA == B3_NULL_INDEX ? ref dummyState : ref states[indexA]);
                ref B3BodyState stateB = ref (indexB == B3_NULL_INDEX ? ref dummyState : ref states[indexB]);

                if ((stateA.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
                {
                    stateA.linearVelocity = b3MulSub(stateA.linearVelocity, contactConstraint.invMassA, linearImpulse);
                    stateA.angularVelocity = b3Sub(stateA.angularVelocity, b3MulMV(contactConstraint.invIA, angularImpulseA));
                }

                if ((stateB.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0)
                {
                    stateB.linearVelocity = b3MulAdd(stateB.linearVelocity, contactConstraint.invMassB, linearImpulse);
                    stateB.angularVelocity = b3Add(stateB.angularVelocity, b3MulMV(contactConstraint.invIB, angularImpulseB));
                }
            }
        }

        /// <summary>
        /// Merged normal and friction loops. This is much more stable for the Jenga stack.
        /// Solve the non-penetration constraints with the soft bias. No friction and no restitution.
        /// </summary>
        public static void b3PushContacts_Overflow(B3StepContext context)
        {
            B3World world = context.world;
            B3GraphColor color = world.constraintGraph.colors[B3_OVERFLOW_INDEX];
            Span<B3ContactConstraint> contactConstraints = color.contactConstraints;
            Span<B3BodyState> states = context.states;

            // This is a dummy state to represent a static body because static bodies have no solver body.
            B3BodyState dummyState = b3_identityBodyState;

            int contactCount = color.contacts.count;

            float inv_h = context.inv_h;
            float contactSpeed = context.world.contactSpeed;

            for (int i = 0; i < contactCount; ++i)
            {
                ref B3ContactConstraint contactConstraint = ref contactConstraints[i];
                int manifoldCount = contactConstraint.manifoldCount;

                int indexA = contactConstraint.indexA;
                int indexB = contactConstraint.indexB;

                float mA = contactConstraint.invMassA;
                B3Matrix3 iA = contactConstraint.invIA;
                float mB = contactConstraint.invMassB;
                B3Matrix3 iB = contactConstraint.invIB;

                ref B3BodyState stateA = ref (indexA == B3_NULL_INDEX ? ref dummyState : ref states[indexA]);
                Vector3 vA = stateA.linearVelocity;
                Vector3 wA = stateA.angularVelocity;
                B3Quat dqA = stateA.deltaRotation;

                ref B3BodyState stateB = ref (indexB == B3_NULL_INDEX ? ref dummyState : ref states[indexB]);
                Vector3 vB = stateB.linearVelocity;
                Vector3 wB = stateB.angularVelocity;
                B3Quat dqB = stateB.deltaRotation;

                Vector3 dp = b3Sub(stateB.deltaPosition, stateA.deltaPosition);
                B3Softness softness = contactConstraint.softness;

                for (int j = 0; j < manifoldCount; ++j)
                {
                    ref B3ManifoldConstraint constraint = ref contactConstraint.constraints[j];

                    int pointCount = constraint.pointCount;
                    Vector3 normal = constraint.normal;

                    for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                    {
                        ref B3ManifoldConstraintPoint cp = ref constraint.points[pointIndex];

                        // Fixed anchor points for applying impulses
                        Vector3 rA = cp.rA;
                        Vector3 rB = cp.rB;

                        // compute current separation
                        // this is subject to round-off error if the anchor is far from the body center of mass
                        Vector3 ds = b3Add(dp, b3Sub(b3RotateVector(dqB, rB), b3RotateVector(dqA, rA)));
                        float s = b3Dot(ds, normal) + cp.baseSeparation;

                        float velocityBias = 0.0f;
                        float massScale = 0.0f;
                        float impulseScale = 0.0f;
                        if (s > 0.0f)
                        {
                            // speculative bias is positive
                            velocityBias = s * inv_h;
                            massScale = 1.0f;
                            impulseScale = 0.0f;
                        }
                        else
                        {
                            // overlap bias is negative
                            velocityBias = b3MaxFloat(softness.massScale * softness.biasRate * s, -contactSpeed);
                            massScale = softness.massScale;
                            impulseScale = softness.impulseScale;
                        }

                        // relative normal velocity at contact
                        Vector3 vrA = b3Add(vA, b3Cross(wA, rA));
                        Vector3 vrB = b3Add(vB, b3Cross(wB, rB));
                        float vn = b3Dot(b3Sub(vrB, vrA), normal);

                        // incremental normal impulse
                        float deltaImpulse = -cp.normalMass * (massScale * vn + velocityBias) - impulseScale * cp.normalImpulse;

                        // clamp the accumulated impulse
                        float newImpulse = b3MaxFloat(cp.normalImpulse + deltaImpulse, 0.0f);
                        deltaImpulse = newImpulse - cp.normalImpulse;
                        cp.normalImpulse = newImpulse;

                        // apply normal impulse
                        Vector3 P = b3MulSV(deltaImpulse, normal);
                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));

                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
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
        }

        /// <summary>
        /// Solve contacts: normal, friction and rolling resistance.
        /// </summary>
        public static void b3SolveContacts_Overflow(B3StepContext context)
        {
            B3World world = context.world;
            B3GraphColor color = world.constraintGraph.colors[B3_OVERFLOW_INDEX];
            Span<B3ContactConstraint> contactConstraints = color.contactConstraints;
            Span<B3BodyState> states = context.states;

            // This is a dummy state to represent a static body because static bodies have no solver body.
            B3BodyState dummyState = b3_identityBodyState;

            int contactCount = color.contacts.count;

            float inv_h = context.inv_h;

            for (int i = 0; i < contactCount; ++i)
            {
                ref B3ContactConstraint contactConstraint = ref contactConstraints[i];
                int manifoldCount = contactConstraint.manifoldCount;

                int indexA = contactConstraint.indexA;
                int indexB = contactConstraint.indexB;

                float mA = contactConstraint.invMassA;
                B3Matrix3 iA = contactConstraint.invIA;
                float mB = contactConstraint.invMassB;
                B3Matrix3 iB = contactConstraint.invIB;

                ref B3BodyState stateA = ref (indexA == B3_NULL_INDEX ? ref dummyState : ref states[indexA]);
                Vector3 vA = stateA.linearVelocity;
                Vector3 wA = stateA.angularVelocity;
                B3Quat dqA = stateA.deltaRotation;

                ref B3BodyState stateB = ref (indexB == B3_NULL_INDEX ? ref dummyState : ref states[indexB]);
                Vector3 vB = stateB.linearVelocity;
                Vector3 wB = stateB.angularVelocity;
                B3Quat dqB = stateB.deltaRotation;

                Vector3 dp = b3Sub(stateB.deltaPosition, stateA.deltaPosition);
                float friction = contactConstraint.friction;
                float rollingResistance = contactConstraint.rollingResistance;

                for (int j = 0; j < manifoldCount; ++j)
                {
                    ref B3ManifoldConstraint constraint = ref contactConstraint.constraints[j];

                    int pointCount = constraint.pointCount;
                    Vector3 normal = constraint.normal;

                    float totalNormalImpulse = 0.0f;
                    float totalTwistLimit = 0.0f;

                    for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                    {
                        ref B3ManifoldConstraintPoint cp = ref constraint.points[pointIndex];

                        // Fixed anchor points for applying impulses
                        Vector3 rA = cp.rA;
                        Vector3 rB = cp.rB;

                        // compute current separation
                        // this is subject to round-off error if the anchor is far from the body center of mass
                        Vector3 ds = b3Add(dp, b3Sub(b3RotateVector(dqB, rB), b3RotateVector(dqA, rA)));
                        float s = b3Dot(ds, normal) + cp.baseSeparation;

                        // speculative bias, zero when overlapped
                        float velocityBias = s > 0.0f ? s * inv_h : 0.0f;

                        // relative normal velocity at contact
                        Vector3 vrA = b3Add(vA, b3Cross(wA, rA));
                        Vector3 vrB = b3Add(vB, b3Cross(wB, rB));
                        float vn = b3Dot(b3Sub(vrB, vrA), normal);

                        // incremental normal impulse
                        float deltaImpulse = -cp.normalMass * (vn + velocityBias);

                        // clamp the accumulated impulse
                        float newImpulse = b3MaxFloat(cp.normalImpulse + deltaImpulse, 0.0f);
                        deltaImpulse = newImpulse - cp.normalImpulse;
                        cp.normalImpulse = newImpulse;
                        cp.totalNormalImpulse += newImpulse;
                        totalNormalImpulse += newImpulse;
                        totalTwistLimit += cp.leverArm * newImpulse;

                        // apply normal impulse
                        Vector3 P = b3MulSV(deltaImpulse, normal);
                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));

                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
                    }

                    // Central twist friction
                    {
                        float twistSpeed = b3Dot(constraint.normal, b3Sub(wB, wA));
                        float maxImpulse = friction * totalTwistLimit;
                        float deltaImpulse = -constraint.twistMass * twistSpeed;
                        float oldImpulse = constraint.twistImpulse;
                        constraint.twistImpulse = b3ClampFloat(oldImpulse + deltaImpulse, -maxImpulse, maxImpulse);
                        deltaImpulse = constraint.twistImpulse - oldImpulse;

                        wA = b3Sub(wA, b3MulMV(iA, b3MulSV(deltaImpulse, constraint.normal)));
                        wB = b3Add(wB, b3MulMV(iB, b3MulSV(deltaImpulse, constraint.normal)));
                    }

                    // Rolling resistance
                    if (rollingResistance > 0.0f)
                    {
                        Vector3 deltaImpulse = b3Neg(b3MulMV(contactConstraint.rollingMass, b3Sub(wB, wA)));
                        Vector3 oldImpulse = constraint.rollingImpulse;
                        constraint.rollingImpulse = b3Add(oldImpulse, deltaImpulse);

                        float maxImpulse = rollingResistance * totalNormalImpulse;
                        float magSqr = b3Dot(constraint.rollingImpulse, constraint.rollingImpulse);
                        if (magSqr > maxImpulse * maxImpulse + FLT_EPSILON)
                        {
                            constraint.rollingImpulse = b3MulSV(maxImpulse / MathF.Sqrt(magSqr), constraint.rollingImpulse);
                        }

                        deltaImpulse = b3Sub(constraint.rollingImpulse, oldImpulse);

                        wA = b3Sub(wA, b3MulMV(iA, deltaImpulse));
                        wB = b3Add(wB, b3MulMV(iB, deltaImpulse));
                    }

                    // Central friction
                    {
                        Vector3 tangent1 = constraint.tangent1;
                        Vector3 tangent2 = constraint.tangent2;

                        // Fixed anchor points for applying impulses
                        Vector3 rA = constraint.centerA;
                        Vector3 rB = constraint.centerB;

                        // Relative tangent velocity at contact
                        Vector3 vrA = b3Add(vA, b3Cross(wA, rA));
                        Vector3 vrB = b3Add(vB, b3Cross(wB, rB));
                        Vector3 vr = b3Sub(vrB, vrA);
                        Vector2 vt = new Vector2(b3Dot(vr, tangent1) - constraint.tangentVelocity1, b3Dot(vr, tangent2) - constraint.tangentVelocity2);

                        // Incremental tangent impulse
                        Vector2 tm = b3MulMV2(constraint.tangentMass, vt);
                        Vector2 deltaImpulse = new Vector2(-tm.X, -tm.Y);
                        Vector2 newImpulse = new Vector2(constraint.frictionImpulse.X + deltaImpulse.X, constraint.frictionImpulse.Y + deltaImpulse.Y);

                        float maxImpulse = friction * totalNormalImpulse;

                        // Clamp the accumulated impulse
                        float lengthSquared = b3Dot2(newImpulse, newImpulse);
                        if (lengthSquared > maxImpulse * maxImpulse)
                        {
                            float scale = maxImpulse / MathF.Sqrt(lengthSquared);
                            newImpulse.X *= scale;
                            newImpulse.Y *= scale;
                        }
                        deltaImpulse = b3Sub2(newImpulse, constraint.frictionImpulse);
                        constraint.frictionImpulse = newImpulse;

                        // Apply delta impulse
                        Vector3 P = b3Blend2(deltaImpulse.X, tangent1, deltaImpulse.Y, tangent2);
                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));
                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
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
        }

        public static void b3ApplyRestitution_Overflow(B3StepContext context)
        {
            B3World world = context.world;
            B3GraphColor color = world.constraintGraph.colors[B3_OVERFLOW_INDEX];
            Span<B3ContactConstraint> contactConstraints = color.contactConstraints;
            Span<B3BodyState> states = context.states;

            float threshold = world.restitutionThreshold;
            float inv_h = context.inv_h;
            bool propagate = world.enableRestitutionPropagation;

            B3BodyState dummyState = b3_identityBodyState;

            int contactCount = color.contacts.count;

            for (int i = 0; i < contactCount; ++i)
            {
                ref B3ContactConstraint contactConstraint = ref contactConstraints[i];
                float restitution = contactConstraint.restitution;
                if (propagate == false && restitution == 0.0f)
                {
                    continue;
                }

                int manifoldCount = contactConstraint.manifoldCount;

                int indexA = contactConstraint.indexA;
                int indexB = contactConstraint.indexB;

                float mA = contactConstraint.invMassA;
                B3Matrix3 iA = contactConstraint.invIA;
                float mB = contactConstraint.invMassB;
                B3Matrix3 iB = contactConstraint.invIB;

                ref B3BodyState stateA = ref (indexA == B3_NULL_INDEX ? ref dummyState : ref states[indexA]);
                Vector3 vA = stateA.linearVelocity;
                Vector3 wA = stateA.angularVelocity;
                B3Quat dqA = stateA.deltaRotation;

                ref B3BodyState stateB = ref (indexB == B3_NULL_INDEX ? ref dummyState : ref states[indexB]);
                Vector3 vB = stateB.linearVelocity;
                Vector3 wB = stateB.angularVelocity;
                B3Quat dqB = stateB.deltaRotation;

                Vector3 dp = b3Sub(stateB.deltaPosition, stateA.deltaPosition);

                for (int j = 0; j < manifoldCount; ++j)
                {
                    ref B3ManifoldConstraint constraint = ref contactConstraint.constraints[j];

                    int pointCount = constraint.pointCount;
                    Vector3 normal = constraint.normal;

                    for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                    {
                        ref B3ManifoldConstraintPoint cp = ref constraint.points[pointIndex];

                        Vector3 rA = cp.rA;
                        Vector3 rB = cp.rB;

                        // The total normal impulse is 0 for speculative points.
                        float compressionImpulse = cp.totalNormalImpulse - cp.restitutionImpulse;
                        bool armed = restitution > 0.0f && cp.relativeVelocity < -threshold && compressionImpulse > 0.0f;

                        float velocityBias = 0.0f;
                        if (armed)
                        {
                            velocityBias = restitution * cp.relativeVelocity;
                        }
                        else
                        {
                            Vector3 ds = b3Add(dp, b3Sub(b3RotateVector(dqB, rB), b3RotateVector(dqA, rA)));
                            float s = b3Dot(ds, normal) + cp.baseSeparation;

                            velocityBias = s > 0.0f ? s * inv_h : 0.0f;
                        }

                        Vector3 vrA = b3Add(vA, b3Cross(wA, rA));
                        Vector3 vrB = b3Add(vB, b3Cross(wB, rB));
                        float vn = b3Dot(b3Sub(vrB, vrA), normal);

                        float impulse = -cp.normalMass * (vn + velocityBias);

                        float newImpulse = b3MaxFloat(cp.normalImpulse + impulse, 0.0f);
                        impulse = newImpulse - cp.normalImpulse;

                        float approachImpulse = b3MinFloat(b3MaxFloat(-cp.normalMass * vn, 0.0f), b3MaxFloat(impulse, 0.0f));

                        if (armed)
                        {
                            // Poisson kinetic restitution guarantees no energy gain.
                            float allowance = restitution * (compressionImpulse + approachImpulse) - cp.restitutionImpulse;
                            impulse = b3MinFloat(impulse, approachImpulse + b3MaxFloat(allowance, 0.0f));
                        }

                        cp.normalImpulse += impulse;
                        cp.restitutionImpulse += impulse - approachImpulse;
                        cp.totalNormalImpulse += impulse;

                        Vector3 P = b3MulSV(impulse, normal);
                        vA = b3MulSub(vA, mA, P);
                        wA = b3Sub(wA, b3MulMV(iA, b3Cross(rA, P)));

                        vB = b3MulAdd(vB, mB, P);
                        wB = b3Add(wB, b3MulMV(iB, b3Cross(rB, P)));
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
        }

        public static void b3StoreImpulses_Overflow(B3StepContext context)
        {
            B3World world = context.world;

            B3GraphColor overflow = world.constraintGraph.colors[B3_OVERFLOW_INDEX];
            Span<B3ContactConstraint> @base = overflow.contactConstraints;
            int contactCount = overflow.contacts.count;

            B3TaskContext taskContext = world.taskContexts.data[0];
            ref B3BitSet hitEventBitSet = ref taskContext.hitEventBitSet;
            bool hasHitEvents = taskContext.hasHitEvents;
            float negHitThreshold = -world.hitEventThreshold;

            for (int index = 0; index < contactCount; ++index)
            {
                ref B3ContactConstraint contactConstraint = ref @base[index];

                // Having this contact pointer simplifies impulse storage
                B3Contact contact = contactConstraint.contact;
                B3_ASSERT(contact != null);

                B3_VALIDATE(contact.contactId == overflow.contacts.data[index].contactId);

                int manifoldCount = contactConstraint.manifoldCount;
                B3_ASSERT(manifoldCount == contact.manifoldCount);

                bool checkHitEvents = (contact.flags & (uint)B3ContactFlags.b3_simEnableHitEvent) != 0;
                bool flagged = false;

                Span<B3Manifold> manifolds = contact.manifolds;
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3Manifold manifold = ref manifolds[manifoldIndex];
                    ref B3ManifoldConstraint constraint = ref contactConstraint.constraints[manifoldIndex];
                    manifold.twistImpulse = constraint.twistImpulse;
                    manifold.frictionImpulse = b3Blend2(constraint.frictionImpulse.X, constraint.tangent1, constraint.frictionImpulse.Y, constraint.tangent2);
                    manifold.rollingImpulse = constraint.rollingImpulse;

                    int count = constraint.pointCount;
                    B3_ASSERT(count == manifold.pointCount);
                    for (int pointIndex = 0; pointIndex < count; ++pointIndex)
                    {
                        ref B3ManifoldConstraintPoint cp = ref constraint.points[pointIndex];
                        ref B3ManifoldPoint mp = ref manifold.points[pointIndex];
                        mp.normalImpulse = cp.normalImpulse;
                        mp.totalNormalImpulse = cp.totalNormalImpulse;

                        if (checkHitEvents && flagged == false && mp.normalVelocity < negHitThreshold && mp.totalNormalImpulse > 0.0f)
                        {
                            b3SetBit(ref hitEventBitSet, (uint)contact.contactId);
                            hasHitEvents = true;
                            flagged = true;
                        }
                    }
                }
            }

            taskContext.hasHitEvents = hasHitEvents;
        }

        public static void b3PrepareContacts_Convex(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3PrepareContacts_ConvexW8(block, context);
                return;
            }

            b3PrepareContacts_ConvexW4(block, context);
        }

        public static void b3WarmStartContacts_Convex(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3WarmStartContacts_ConvexW8(block, context);
                return;
            }

            b3WarmStartContacts_ConvexW4(block, context);
        }

        public static void b3PushContacts_Convex(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3PushContacts_ConvexW8(block, context);
                return;
            }

            b3PushContacts_ConvexW4(block, context);
        }

        public static void b3SolveContacts_Convex(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3SolveContacts_ConvexW8(block, context);
                return;
            }

            b3SolveContacts_ConvexW4(block, context);
        }

        public static void b3ApplyRestitution_Convex(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3ApplyRestitution_ConvexW8(block, context);
                return;
            }

            b3ApplyRestitution_ConvexW4(block, context);
        }

        public static void b3StoreImpulses_Convex(B3SolverBlock block, B3StepContext context, int workerIndex)
        {
            if (context.world.simdWidth == 8)
            {
                b3StoreImpulses_ConvexW8(block, context, workerIndex);
                return;
            }

            b3StoreImpulses_ConvexW4(block, context, workerIndex);
        }

        public static void b3PrepareContacts_MeshWide(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3PrepareContacts_MeshWideW8(block, context);
                return;
            }

            b3PrepareContacts_MeshWideW4(block, context);
        }

        public static void b3WarmStartContacts_MeshWide(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3WarmStartContacts_MeshWideW8(block, context);
                return;
            }

            b3WarmStartContacts_MeshWideW4(block, context);
        }

        public static void b3PushContacts_MeshWide(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3PushContacts_MeshWideW8(block, context);
                return;
            }

            b3PushContacts_MeshWideW4(block, context);
        }

        public static void b3SolveContacts_MeshWide(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3SolveContacts_MeshWideW8(block, context);
                return;
            }

            b3SolveContacts_MeshWideW4(block, context);
        }

        public static void b3ApplyRestitution_MeshWide(B3SolverBlock block, B3StepContext context)
        {
            if (context.world.simdWidth == 8)
            {
                b3ApplyRestitution_MeshWideW8(block, context);
                return;
            }

            b3ApplyRestitution_MeshWideW4(block, context);
        }

        public static void b3StoreImpulses_MeshWide(B3SolverBlock block, B3StepContext context, int workerIndex)
        {
            if (context.world.simdWidth == 8)
            {
                b3StoreImpulses_MeshWideW8(block, context, workerIndex);
                return;
            }

            b3StoreImpulses_MeshWideW4(block, context, workerIndex);
        }
    }
}
