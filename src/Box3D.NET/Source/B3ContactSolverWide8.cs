// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ContactSolverWide4;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3ContactSolverWide8
    {
        /// <summary>
        /// a + b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec2W8 b3AddV2W(B3Vec2W8 a, B3Vec2W8 b)
        {
            return new B3Vec2W8 { x = b3AddW8(a.x, b.x), y = b3AddW8(a.y, b.y) };
        }

        /// <summary>
        /// m * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec2W8 b3MulMV2W(B3SymMatrix2W8 m, B3Vec2W8 a)
        {
            B3Vec2W8 b = new B3Vec2W8
            {
                x = b3AddW8(b3MulW8(m.cxx, a.x), b3MulW8(m.cxy, a.y)),
                y = b3AddW8(b3MulW8(m.cxy, a.x), b3MulW8(m.cyy, a.y)),
            };

            return b;
        }

        /// <summary>
        /// m * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulMVW(B3SymMatrix3W8 m, B3Vec3W8 a)
        {
            B3Vec3W8 b = new B3Vec3W8
            {
                X = b3AddW8(b3MulW8(m.cxx, a.X), b3AddW8(b3MulW8(m.cxy, a.Y), b3MulW8(m.cxz, a.Z))),
                Y = b3AddW8(b3MulW8(m.cxy, a.X), b3AddW8(b3MulW8(m.cyy, a.Y), b3MulW8(m.cyz, a.Z))),
                Z = b3AddW8(b3MulW8(m.cxz, a.X), b3AddW8(b3MulW8(m.cyz, a.Y), b3MulW8(m.czz, a.Z))),
            };

            return b;
        }

        /// <summary>
        /// a - m * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulSubMVW(B3Vec3W8 a, B3SymMatrix3W8 m, B3Vec3W8 b)
        {
            B3Vec3W8 c = new B3Vec3W8
            {
                X = b3AddW8(b3MulW8(m.cxx, b.X), b3AddW8(b3MulW8(m.cxy, b.Y), b3MulW8(m.cxz, b.Z))),
                Y = b3AddW8(b3MulW8(m.cxy, b.X), b3AddW8(b3MulW8(m.cyy, b.Y), b3MulW8(m.cyz, b.Z))),
                Z = b3AddW8(b3MulW8(m.cxz, b.X), b3AddW8(b3MulW8(m.cyz, b.Y), b3MulW8(m.czz, b.Z))),
            };

            return new B3Vec3W8 { X = b3SubW8(a.X, c.X), Y = b3SubW8(a.Y, c.Y), Z = b3SubW8(a.Z, c.Z) };
        }

        /// <summary>
        /// a + m * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulAddMVW(B3Vec3W8 a, B3SymMatrix3W8 m, B3Vec3W8 b)
        {
            B3Vec3W8 c = new B3Vec3W8
            {
                X = b3AddW8(b3MulW8(m.cxx, b.X), b3AddW8(b3MulW8(m.cxy, b.Y), b3MulW8(m.cxz, b.Z))),
                Y = b3AddW8(b3MulW8(m.cxy, b.X), b3AddW8(b3MulW8(m.cyy, b.Y), b3MulW8(m.cyz, b.Z))),
                Z = b3AddW8(b3MulW8(m.cxz, b.X), b3AddW8(b3MulW8(m.cyz, b.Y), b3MulW8(m.czz, b.Z))),
            };

            return new B3Vec3W8 { X = b3AddW8(a.X, c.X), Y = b3AddW8(a.Y, c.Y), Z = b3AddW8(a.Z, c.Z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulM3VW(B3Matrix3W8 m, B3Vec3W8 a)
        {
            B3Vec3W8 b = new B3Vec3W8
            {
                X = b3AddW8(b3MulW8(m.cx.X, a.X), b3AddW8(b3MulW8(m.cy.X, a.Y), b3MulW8(m.cz.X, a.Z))),
                Y = b3AddW8(b3MulW8(m.cx.Y, a.X), b3AddW8(b3MulW8(m.cy.Y, a.Y), b3MulW8(m.cz.Y, a.Z))),
                Z = b3AddW8(b3MulW8(m.cx.Z, a.X), b3AddW8(b3MulW8(m.cy.Z, a.Y), b3MulW8(m.cz.Z, a.Z))),
            };

            return b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3InvRotateVectorW(B3QuatW8 q, B3Vec3W8 a)
        {
            B3Vec3W8 t = b3CrossW8(q.V, a);
            t = new B3Vec3W8 { X = b3AddW8(t.X, t.X), Y = b3AddW8(t.Y, t.Y), Z = b3AddW8(t.Z, t.Z) };
            B3Vec3W8 u = b3CrossW8(q.V, t);
            return new B3Vec3W8
            {
                X = b3AddW8(b3SubW8(a.X, b3MulW8(q.S, t.X)), u.X),
                Y = b3AddW8(b3SubW8(a.Y, b3MulW8(q.S, t.Y)), u.Y),
                Z = b3AddW8(b3SubW8(a.Z, b3MulW8(q.S, t.Z)), u.Z),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3BodyStateW8 b3GatherBodies(ReadOnlySpan<B3BodyState> states, ReadOnlySpan<int> indices)
        {
            ReadOnlySpan<float> identity = b3AsFloats(in b3_identityBodyState);

            // Indices are 0 for null
            ReadOnlySpan<float> p1 = indices[0] == 0 ? identity : b3AsFloats(in states[indices[0] - 1]);
            ReadOnlySpan<float> p2 = indices[1] == 0 ? identity : b3AsFloats(in states[indices[1] - 1]);
            ReadOnlySpan<float> p3 = indices[2] == 0 ? identity : b3AsFloats(in states[indices[2] - 1]);
            ReadOnlySpan<float> p4 = indices[3] == 0 ? identity : b3AsFloats(in states[indices[3] - 1]);
            ReadOnlySpan<float> p5 = indices[4] == 0 ? identity : b3AsFloats(in states[indices[4] - 1]);
            ReadOnlySpan<float> p6 = indices[5] == 0 ? identity : b3AsFloats(in states[indices[5] - 1]);
            ReadOnlySpan<float> p7 = indices[6] == 0 ? identity : b3AsFloats(in states[indices[6] - 1]);
            ReadOnlySpan<float> p8 = indices[7] == 0 ? identity : b3AsFloats(in states[indices[7] - 1]);

            B3BodyStateW8 s = default;
            Vector256<float> pad = default;

            b3TransposeW8(b3LoadW8(in p1[0]), b3LoadW8(in p2[0]), b3LoadW8(in p3[0]), b3LoadW8(in p4[0]), b3LoadW8(in p5[0]), b3LoadW8(in p6[0]), b3LoadW8(in p7[0]), b3LoadW8(in p8[0]), ref s.v.X, ref s.v.Y, ref s.v.Z, ref pad, ref s.w.X, ref s.w.Y, ref s.w.Z, ref pad);
            b3TransposeW8(b3LoadW8(in p1[8]), b3LoadW8(in p2[8]), b3LoadW8(in p3[8]), b3LoadW8(in p4[8]), b3LoadW8(in p5[8]), b3LoadW8(in p6[8]), b3LoadW8(in p7[8]), b3LoadW8(in p8[8]), ref s.dp.X, ref s.dp.Y, ref s.dp.Z, ref pad, ref s.dq.V.X, ref s.dq.V.Y, ref s.dq.V.Z, ref s.dq.S);

            return s;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreBodyVelocity(Span<B3BodyState> states, int index, Vector256<float> vw)
        {
            // Indices are 0 for null
            if (index == 0)
            {
                return;
            }

            ref B3BodyState state = ref states[index - 1];
            uint flags = state.flags;
            if ((flags & (uint)B3BodyFlags.b3_dynamicFlag) == 0)
            {
                return;
            }

            b3StoreW8(ref b3AsFloats(in state)[0], vw);
        }

        /// <summary>
        /// This writes only the velocities back to the solver bodies
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3ScatterBodies(Span<B3BodyState> states, ReadOnlySpan<int> indices, in B3BodyStateW8 simdBody)
        {
            // I don't use any dummy body in the body array because this will lead to multithreaded sharing and the
            // associated cache flushing.
            Vector256<float> zero = b3ZeroW8();
            Vector256<float> vw1 = default;
            Vector256<float> vw2 = default;
            Vector256<float> vw3 = default;
            Vector256<float> vw4 = default;
            Vector256<float> vw5 = default;
            Vector256<float> vw6 = default;
            Vector256<float> vw7 = default;
            Vector256<float> vw8 = default;
            b3TransposeW8(simdBody.v.X, simdBody.v.Y, simdBody.v.Z, zero, simdBody.w.X, simdBody.w.Y, simdBody.w.Z, zero, ref vw1, ref vw2, ref vw3, ref vw4, ref vw5, ref vw6, ref vw7, ref vw8);

            b3StoreBodyVelocity(states, indices[0], vw1);
            b3StoreBodyVelocity(states, indices[1], vw2);
            b3StoreBodyVelocity(states, indices[2], vw3);
            b3StoreBodyVelocity(states, indices[3], vw4);
            b3StoreBodyVelocity(states, indices[4], vw5);
            b3StoreBodyVelocity(states, indices[5], vw6);
            b3StoreBodyVelocity(states, indices[6], vw7);
            b3StoreBodyVelocity(states, indices[7], vw8);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SymMatrix3W8 b3GatherInvInertiaW(ReadOnlySpan<B3Slice<B3BodySim>> simLanes)
        {
            ReadOnlySpan<float> i0 = b3FloatSpan(in simLanes[0][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i1 = b3FloatSpan(in simLanes[1][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i2 = b3FloatSpan(in simLanes[2][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i3 = b3FloatSpan(in simLanes[3][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i4 = b3FloatSpan(in simLanes[4][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i5 = b3FloatSpan(in simLanes[5][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i6 = b3FloatSpan(in simLanes[6][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i7 = b3FloatSpan(in simLanes[7][0].invInertiaWorld.cx.X);

            B3SymMatrix3W8 m = default;
            Vector256<float> unused = default;
            b3TransposeW8(b3LoadW8(in i0[0]), b3LoadW8(in i1[0]), b3LoadW8(in i2[0]), b3LoadW8(in i3[0]), b3LoadW8(in i4[0]), b3LoadW8(in i5[0]), b3LoadW8(in i6[0]), b3LoadW8(in i7[0]), ref m.cxx, ref m.cxy, ref m.cxz, ref unused, ref m.cyy, ref m.cyz, ref unused, ref unused);
            m.czz = b3SetW8(i0[8], i1[8], i2[8], i3[8], i4[8], i5[8], i6[8], i7[8]);
            return m;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SymMatrix3W8 b3AddSymW(B3SymMatrix3W8 a, B3SymMatrix3W8 b)
        {
            return new B3SymMatrix3W8
            {
                cxx = b3AddW8(a.cxx, b.cxx),
                cxy = b3AddW8(a.cxy, b.cxy),
                cxz = b3AddW8(a.cxz, b.cxz),
                cyy = b3AddW8(a.cyy, b.cyy),
                cyz = b3AddW8(a.cyz, b.cyz),
                czz = b3AddW8(a.czz, b.czz),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SymMatrix3W8 b3InvertSymW(B3SymMatrix3W8 m)
        {
            Vector256<float> cxx = b3SubW8(b3MulW8(m.cyy, m.czz), b3MulW8(m.cyz, m.cyz));
            Vector256<float> cxy = b3SubW8(b3MulW8(m.cxz, m.cyz), b3MulW8(m.cxy, m.czz));
            Vector256<float> cxz = b3SubW8(b3MulW8(m.cxy, m.cyz), b3MulW8(m.cxz, m.cyy));
            Vector256<float> cyy = b3SubW8(b3MulW8(m.cxx, m.czz), b3MulW8(m.cxz, m.cxz));
            Vector256<float> cyz = b3SubW8(b3MulW8(m.cxy, m.cxz), b3MulW8(m.cxx, m.cyz));
            Vector256<float> czz = b3SubW8(b3MulW8(m.cxx, m.cyy), b3MulW8(m.cxy, m.cxy));

            Vector256<float> det = b3AddW8(b3MulW8(m.cxx, cxx), b3AddW8(b3MulW8(m.cxy, cxy), b3MulW8(m.cxz, cxz)));
            Vector256<float> valid = b3GreaterThanW8(b3AbsW8(det), b3SplatW8(1000.0f * FLT_MIN));
            Vector256<float> invDet = b3BlendW8(b3ZeroW8(), b3DivW8(b3SplatW8(1.0f), det), valid);

            return new B3SymMatrix3W8
            {
                cxx = b3MulW8(invDet, cxx),
                cxy = b3MulW8(invDet, cxy),
                cxz = b3MulW8(invDet, cxz),
                cyy = b3MulW8(invDet, cyy),
                cyz = b3MulW8(invDet, cyz),
                czz = b3MulW8(invDet, czz),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3PerpW(B3Vec3W8 a)
        {
            Vector256<float> zero = b3ZeroW8();
            Vector256<float> half = b3SplatW8(0.5f);
            Vector256<float> mask = b3OrW8(b3LessThanW8(a.X, b3NegW8(half)), b3GreaterThanW8(a.X, half));

            B3Vec3W8 p = default;
            p.X = b3BlendW8(zero, a.Y, mask);
            p.Y = b3BlendW8(a.Z, b3NegW8(a.X), mask);
            p.Z = b3BlendW8(b3NegW8(a.Y), zero, mask);

            Vector256<float> lengthSquared = b3DotW8(p, p);
            Vector256<float> valid = b3GreaterThanW8(lengthSquared, b3SplatW8(1000.0f * FLT_MIN));
            Vector256<float> s = b3BlendW8(zero, b3DivW8(b3SplatW8(1.0f), b3SqrtW8(lengthSquared)), valid);
            return b3MulSVW8(s, p);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3IntsToFloatW(ReadOnlySpan<int> v)
        {
            return b3SetW8(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7]);
        }

        /// <summary>
        /// Get the contiguous manifold array that trails the constraint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<B3ContactManifoldW8> b3GetManifoldsW(ref readonly B3ContactConstraintW8 c)
        {
            return c.manifolds.AsSpan();
        }

        /// <summary>
        /// fixedManifoldCount is 1 to indicate a convex contact with one manifold.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW8 b3GetConstraintW(B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts, int index,
            int fixedManifoldCount)
        {
            return ref ((B3ContactConstraintW8[])@base.constraints)[@base.start + index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW8 b3NextConstraintW(ref B3ContactConstraintW8 c, int manifoldCount)
        {
            // The loops advance after the last constraint as well, so this may point to the end of the array.
            return ref Unsafe.Add(ref c, 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector256<float> b3GatherRecycleW(ReadOnlySpan<B3RecycleLane> lanes, ReadOnlySpan<float> first)
        {
            ref float p = ref MemoryMarshal.GetReference(first);
            int stride = Unsafe.SizeOf<B3RecycleLane>() / sizeof(float);
            return b3SetW8(p, Unsafe.Add(ref p, stride), Unsafe.Add(ref p, 2 * stride), Unsafe.Add(ref p, 3 * stride), Unsafe.Add(ref p, 4 * stride), Unsafe.Add(ref p, 5 * stride), Unsafe.Add(ref p, 6 * stride), Unsafe.Add(ref p, 7 * stride));
        }

        /// <summary>
        /// m * a with the same operation order as b3MulMV
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulFullMVW(B3Matrix3W8 m, B3Vec3W8 a)
        {
            B3Vec3W8 b = new B3Vec3W8
            {
                X = b3AddW8(b3AddW8(b3MulW8(m.cx.X, a.X), b3MulW8(m.cy.X, a.Y)), b3MulW8(m.cz.X, a.Z)),
                Y = b3AddW8(b3AddW8(b3MulW8(m.cx.Y, a.X), b3MulW8(m.cy.Y, a.Y)), b3MulW8(m.cz.Y, a.Z)),
                Z = b3AddW8(b3AddW8(b3MulW8(m.cx.Z, a.X), b3MulW8(m.cy.Z, a.Y)), b3MulW8(m.cz.Z, a.Z)),
            };
            return b;
        }

        /// <summary>
        /// Contact constraint data is stored in a heterogious stream. Constraints followed by an array of constraint manifolds.
        /// [c1 m11 m12 c2 m21 c3 m31 m32 m33 ... ]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3PrepareConstraintW(ref B3ContactConstraintW8 c, Span<B3Contact> contacts, int manifoldCount,
            B3StepContext context, Vector256<float> warmStartScale)
        {
            B3BodySim[] sims = context.sims;
            ReadOnlySpan<B3BodySim> staticSims = context.staticSims;
            Span<B3BodyState> states = context.states;
            B3Body[] bodies = context.world.bodies.data;

            Vector256<float> zeroW = b3ZeroW8();
            Vector256<float> oneW = b3SplatW8(1.0f);
            Vector256<float> twoW = b3SplatW8(2.0f);
            Vector256<float> invTau = b3SplatW8(1.0f / B3_SPECULATIVE_DISTANCE);
            Vector256<float> minFrictionWeight = b3SplatW8(B3_MIN_FRICTION_WEIGHT);
            Vector256<float> minDet = b3SplatW8(1000.0f * FLT_MIN);
            Vector256<float> separationLimit = b3SplatW8(B3_TOI_RIGID_SEPARATION_LIMIT);

            B3FixedArray8<B3Contact> contactLanes = default;
            B3FixedArray8<B3Slice<B3BodySim>> simLanesA = default;
            B3FixedArray8<B3Slice<B3BodySim>> simLanesB = default;
            B3FixedArray8<int> manifoldCounts = default;
            int hitEventLanes = 0;
            B3FixedArray8<float> separationFloors = default;
            int maxManifoldCount = 0;

            B3FixedArray8<B3RecycleLane> recycleLanes = default;
            B3FixedArray8<int> recycledLanes = default;
            int anyRecycled = 0;

            for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
            {
                B3Contact contact = contacts[lane];
                c.contacts[lane] = contact;

                if (contact != null)
                {
                    int indexA = b3DecodeAwakeIndex(contact.encodedBodySimA);
                    int indexB = b3DecodeAwakeIndex(contact.encodedBodySimB);

                    B3Body bodyA = bodies[contact.edges[0].bodyId];
                    B3Body bodyB = bodies[contact.edges[1].bodyId];
                    B3_ASSERT(contact.encodedBodySimA == b3EncodeBodySimIndex(bodyA));
                    B3_ASSERT(contact.encodedBodySimB == b3EncodeBodySimIndex(bodyB));

                    c.indexA[lane] = indexA + 1;
                    c.indexB[lane] = indexB + 1;
                    manifoldCounts[lane] = contact.manifoldCount;

                    if ((contact.flags & (uint)B3ContactFlags.b3_simRecycled) != 0)
                    {
                        // Contacts in the constraint graph only have awake and static bodies
                        int encodedA = contact.encodedBodySimA;
                        int encodedB = contact.encodedBodySimB;
                        B3_ASSERT(encodedA >= 0 || b3IsStaticSimIndex(encodedA));
                        B3_ASSERT(encodedB >= 0 || b3IsStaticSimIndex(encodedB));
                        ref readonly B3BodySim bodySimA = ref (encodedA >= 0 ? ref sims[encodedA] : ref staticSims[-encodedA - 2]);
                        ref readonly B3BodySim bodySimB = ref (encodedB >= 0 ? ref sims[encodedB] : ref staticSims[-encodedB - 2]);

                        B3Quat dqA = b3MulQuat(bodySimA.transform.q, b3Conjugate(contact.cachedRotationA));
                        B3Quat dqB = b3MulQuat(bodySimB.transform.q, b3Conjugate(contact.cachedRotationB));
                        recycleLanes[lane].matrixA = b3MakeMatrixFromQuat(dqA);
                        recycleLanes[lane].matrixB = b3MakeMatrixFromQuat(dqB);

                        // Minimize round-off
                        recycleLanes[lane].dc = b3SubPos(bodySimB.center, bodySimA.center);

                        recycledLanes[lane] = 1;
                        anyRecycled = 1;
                        contact.flags &= ~(uint)B3ContactFlags.b3_simRecycled;
                    }
                    else
                    {
                        recycleLanes[lane] = new B3RecycleLane();
                        recycledLanes[lane] = 0;
                    }

                    contactLanes[lane] = contact;
                    simLanesA[lane] = indexA == B3_NULL_INDEX ? b3_zeroBodySims : new B3Slice<B3BodySim>(sims, indexA);
                    simLanesB[lane] = indexB == B3_NULL_INDEX ? b3_zeroBodySims : new B3Slice<B3BodySim>(sims, indexB);
                    hitEventLanes |= (contact.flags & (uint)B3ContactFlags.b3_simEnableHitEvent) != 0 ? 1 << lane : 0;

                    // When a body has a TOI event, we make the contact rigid by putting it slightly into the speculative band.
                    uint simFlags = simLanesA[lane][0].flags | simLanesB[lane][0].flags;
                    separationFloors[lane] = (simFlags & (uint)B3BodyFlags.b3_hadTimeOfImpact) != 0 ? B3_TOI_RIGID_SEPARATION : -float.MaxValue;
                    maxManifoldCount = b3MaxInt(maxManifoldCount, contact.manifoldCount);
                }
                else
                {
                    c.indexA[lane] = 0;
                    c.indexB[lane] = 0;
                    manifoldCounts[lane] = 0;

                    contactLanes[lane] = b3_zeroContact;
                    simLanesA[lane] = b3_zeroBodySims;
                    simLanesB[lane] = b3_zeroBodySims;
                    separationFloors[lane] = -float.MaxValue;
                    recycleLanes[lane] = new B3RecycleLane();
                    recycledLanes[lane] = 0;
                }
            }

            B3Matrix3W8 recycleMatrixA = default;
            B3Matrix3W8 recycleMatrixB = default;
            B3Vec3W8 recycleDC = default;
            Vector256<float> recycledMask = default;
            if (anyRecycled != 0)
            {
                ReadOnlySpan<B3RecycleLane> r = recycleLanes;
                recycleMatrixA.cx = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cx.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cx.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cx.Z)),
                };
                recycleMatrixA.cy = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cy.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cy.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cy.Z)),
                };
                recycleMatrixA.cz = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cz.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cz.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cz.Z)),
                };
                recycleMatrixB.cx = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cx.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cx.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cx.Z)),
                };
                recycleMatrixB.cy = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cy.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cy.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cy.Z)),
                };
                recycleMatrixB.cz = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cz.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cz.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cz.Z)),
                };
                recycleDC = new B3Vec3W8
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].dc.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].dc.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].dc.Z)),
                };
                recycledMask = b3GreaterThanW8(b3IntsToFloatW(recycledLanes), b3ZeroW8());
            }
            else
            {
                recycleMatrixA = new B3Matrix3W8();
                recycleMatrixB = new B3Matrix3W8();
                recycleDC = new B3Vec3W8();
                recycledMask = b3ZeroW8();
            }

            Vector256<float> separationFloor = b3SetW8(separationFloors[0], separationFloors[1], separationFloors[2], separationFloors[3], separationFloors[4], separationFloors[5], separationFloors[6], separationFloors[7]);

            B3_VALIDATE(maxManifoldCount == manifoldCount);
            c.manifoldCount = manifoldCount;

            Vector256<float> mA = default;
            Vector256<float> mB = default;
            mA = b3SetW8(simLanesA[0][0].invMass, simLanesA[1][0].invMass, simLanesA[2][0].invMass, simLanesA[3][0].invMass, simLanesA[4][0].invMass, simLanesA[5][0].invMass, simLanesA[6][0].invMass, simLanesA[7][0].invMass);
            mB = b3SetW8(simLanesB[0][0].invMass, simLanesB[1][0].invMass, simLanesB[2][0].invMass, simLanesB[3][0].invMass, simLanesB[4][0].invMass, simLanesB[5][0].invMass, simLanesB[6][0].invMass, simLanesB[7][0].invMass);
            B3SymMatrix3W8 iA = b3GatherInvInertiaW(simLanesA);
            B3SymMatrix3W8 iB = b3GatherInvInertiaW(simLanesB);
            c.invMassA = mA;
            c.invMassB = mB;
            c.invIA = iA;
            c.invIB = iB;

            B3Vec3W8 tangentVelocity = default;
            c.friction = b3SetW8(contactLanes[0].friction, contactLanes[1].friction, contactLanes[2].friction, contactLanes[3].friction, contactLanes[4].friction, contactLanes[5].friction, contactLanes[6].friction, contactLanes[7].friction);
            c.rollingResistance = b3SetW8(contactLanes[0].rollingResistance, contactLanes[1].rollingResistance, contactLanes[2].rollingResistance, contactLanes[3].rollingResistance, contactLanes[4].rollingResistance, contactLanes[5].rollingResistance, contactLanes[6].rollingResistance, contactLanes[7].rollingResistance);
            c.restitution = b3SetW8(contactLanes[0].restitution, contactLanes[1].restitution, contactLanes[2].restitution, contactLanes[3].restitution, contactLanes[4].restitution, contactLanes[5].restitution, contactLanes[6].restitution, contactLanes[7].restitution);
            tangentVelocity.X = b3SetW8(contactLanes[0].tangentVelocity.X, contactLanes[1].tangentVelocity.X, contactLanes[2].tangentVelocity.X, contactLanes[3].tangentVelocity.X, contactLanes[4].tangentVelocity.X, contactLanes[5].tangentVelocity.X, contactLanes[6].tangentVelocity.X, contactLanes[7].tangentVelocity.X);
            tangentVelocity.Y = b3SetW8(contactLanes[0].tangentVelocity.Y, contactLanes[1].tangentVelocity.Y, contactLanes[2].tangentVelocity.Y, contactLanes[3].tangentVelocity.Y, contactLanes[4].tangentVelocity.Y, contactLanes[5].tangentVelocity.Y, contactLanes[6].tangentVelocity.Y, contactLanes[7].tangentVelocity.Y);
            tangentVelocity.Z = b3SetW8(contactLanes[0].tangentVelocity.Z, contactLanes[1].tangentVelocity.Z, contactLanes[2].tangentVelocity.Z, contactLanes[3].tangentVelocity.Z, contactLanes[4].tangentVelocity.Z, contactLanes[5].tangentVelocity.Z, contactLanes[6].tangentVelocity.Z, contactLanes[7].tangentVelocity.Z);

            B3SymMatrix3W8 invIAB = b3AddSymW(iA, iB);
            if (b3AllZeroW8(c.rollingResistance) == false)
            {
                c.rollingMass = b3InvertSymW(invIAB);
            }
            else
            {
                c.rollingMass = new B3SymMatrix3W8
                {
                    cxx = zeroW,
                    cxy = zeroW,
                    cxz = zeroW,
                    cyy = zeroW,
                    cyz = zeroW,
                    czz = zeroW,
                };
            }

            Vector256<float> rollingResistanceMask = b3GreaterThanW8(c.rollingResistance, zeroW);

            Span<B3ContactManifoldW8> manifolds = b3GetManifoldsW(ref c);
            for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
            {
                ref B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];

                B3FixedArray8<B3Slice<B3Manifold>> manifoldLanes = default;
                B3FixedArray8<int> activeLanes = default;
                B3FixedArray8<int> pointCounts = default;
                int pointCount = 0;
                for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                {
                    if (manifoldIndex < manifoldCounts[lane])
                    {
                        ref readonly B3Manifold manifold = ref contactLanes[lane].manifolds[manifoldIndex];
                        manifoldLanes[lane] = new B3Slice<B3Manifold>(contactLanes[lane].manifolds, manifoldIndex);
                        activeLanes[lane] = 1;
                        pointCounts[lane] = manifold.pointCount;
                    }
                    else
                    {
                        manifoldLanes[lane] = new B3Slice<B3Manifold>(b3_zeroManifold, 0);
                        activeLanes[lane] = 0;
                        pointCounts[lane] = 0;
                    }

                    pointCount = b3MaxInt(pointCount, pointCounts[lane]);
                }

                B3_VALIDATE(0 <= pointCount && pointCount <= B3_MAX_MANIFOLD_POINTS);
                cm.pointCount = pointCount;
                cm.rollingMask = b3AndW8(rollingResistanceMask, b3GreaterThanW8(b3IntsToFloatW(activeLanes), zeroW));

                B3Vec3W8 normal = default;
                B3Vec3W8 frictionImpulse = default;
                B3Vec3W8 rollingImpulse = default;
                Vector256<float> twistImpulse = default;
                {
                    ReadOnlySpan<float> m0 = b3FloatSpan(in manifoldLanes[0][0].normal.X);
                    ReadOnlySpan<float> m1 = b3FloatSpan(in manifoldLanes[1][0].normal.X);
                    ReadOnlySpan<float> m2 = b3FloatSpan(in manifoldLanes[2][0].normal.X);
                    ReadOnlySpan<float> m3 = b3FloatSpan(in manifoldLanes[3][0].normal.X);
                    ReadOnlySpan<float> m4 = b3FloatSpan(in manifoldLanes[4][0].normal.X);
                    ReadOnlySpan<float> m5 = b3FloatSpan(in manifoldLanes[5][0].normal.X);
                    ReadOnlySpan<float> m6 = b3FloatSpan(in manifoldLanes[6][0].normal.X);
                    ReadOnlySpan<float> m7 = b3FloatSpan(in manifoldLanes[7][0].normal.X);
                    b3TransposeW8(b3LoadW8(in m0[0]), b3LoadW8(in m1[0]), b3LoadW8(in m2[0]), b3LoadW8(in m3[0]), b3LoadW8(in m4[0]), b3LoadW8(in m5[0]), b3LoadW8(in m6[0]), b3LoadW8(in m7[0]), ref normal.X, ref normal.Y, ref normal.Z, ref twistImpulse, ref frictionImpulse.X, ref frictionImpulse.Y, ref frictionImpulse.Z, ref rollingImpulse.X);
                    rollingImpulse.Y = b3SetW8(m0[8], m1[8], m2[8], m3[8], m4[8], m5[8], m6[8], m7[8]);
                    rollingImpulse.Z = b3SetW8(m0[9], m1[9], m2[9], m3[9], m4[9], m5[9], m6[9], m7[9]);
                }

                B3Vec3W8 tangent1 = b3PerpW(normal);
                B3Vec3W8 tangent2 = b3CrossW8(tangent1, normal);
                cm.normal = normal;
                cm.tangent1 = tangent1;
                cm.tangent2 = tangent2;
                cm.tangentVelocity1 = b3DotW8(tangentVelocity, tangent1);
                cm.tangentVelocity2 = b3DotW8(tangentVelocity, tangent2);

                cm.twistImpulse = b3MulW8(warmStartScale, twistImpulse);
                cm.rollingImpulse.X = b3BlendW8(zeroW, b3MulW8(warmStartScale, rollingImpulse.X), cm.rollingMask);
                cm.rollingImpulse.Y = b3BlendW8(zeroW, b3MulW8(warmStartScale, rollingImpulse.Y), cm.rollingMask);
                cm.rollingImpulse.Z = b3BlendW8(zeroW, b3MulW8(warmStartScale, rollingImpulse.Z), cm.rollingMask);
                cm.frictionImpulse.x = b3MulW8(warmStartScale, b3DotW8(frictionImpulse, tangent1));
                cm.frictionImpulse.y = b3MulW8(warmStartScale, b3DotW8(frictionImpulse, tangent2));

                Vector256<float> pointCountW = b3IntsToFloatW(pointCounts);

                B3Vec3W8 centerA = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };
                B3Vec3W8 centerB = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };
                Vector256<float> totalFrictionWeight = zeroW;

                for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                {
                    ref B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];
                    Vector256<float> pointMask = b3GreaterThanW8(pointCountW, b3SplatW8(pointIndex));

                    ReadOnlySpan<float> p0 = b3AsFloats(in manifoldLanes[0][0].points[pointIndex]);
                    ReadOnlySpan<float> p1 = b3AsFloats(in manifoldLanes[1][0].points[pointIndex]);
                    ReadOnlySpan<float> p2 = b3AsFloats(in manifoldLanes[2][0].points[pointIndex]);
                    ReadOnlySpan<float> p3 = b3AsFloats(in manifoldLanes[3][0].points[pointIndex]);
                    ReadOnlySpan<float> p4 = b3AsFloats(in manifoldLanes[4][0].points[pointIndex]);
                    ReadOnlySpan<float> p5 = b3AsFloats(in manifoldLanes[5][0].points[pointIndex]);
                    ReadOnlySpan<float> p6 = b3AsFloats(in manifoldLanes[6][0].points[pointIndex]);
                    ReadOnlySpan<float> p7 = b3AsFloats(in manifoldLanes[7][0].points[pointIndex]);

                    B3Vec3W8 rA = default;
                    B3Vec3W8 rB = default;
                    Vector256<float> separation = default;
                    Vector256<float> normalImpulse = default;
                    b3TransposeW8(b3LoadW8(in p0[0]), b3LoadW8(in p1[0]), b3LoadW8(in p2[0]), b3LoadW8(in p3[0]), b3LoadW8(in p4[0]), b3LoadW8(in p5[0]), b3LoadW8(in p6[0]), b3LoadW8(in p7[0]), ref rA.X, ref rA.Y, ref rA.Z, ref rB.X, ref rB.Y, ref rB.Z, ref separation, ref normalImpulse);

                    if (anyRecycled != 0)
                    {
                        // Recycled contact: keep anchors but update separation, same as sub-stepping.
                        // Same math and operation order as b3UpdateRecycledManifolds.
                        ulong baseOffset = 10;
                        Vector256<float> baseSeparation = b3SetW8(p0[(int)baseOffset], p1[(int)baseOffset], p2[(int)baseOffset], p3[(int)baseOffset], p4[(int)baseOffset], p5[(int)baseOffset], p6[(int)baseOffset], p7[(int)baseOffset]);
                        B3Vec3W8 qA = b3MulFullMVW(recycleMatrixA, rA);
                        B3Vec3W8 qB = b3MulFullMVW(recycleMatrixB, rB);
                        B3Vec3W8 dp = new B3Vec3W8
                        {
                            X = b3AddW8(recycleDC.X, b3SubW8(qB.X, qA.X)),
                            Y = b3AddW8(recycleDC.Y, b3SubW8(qB.Y, qA.Y)),
                            Z = b3AddW8(recycleDC.Z, b3SubW8(qB.Z, qA.Z)),
                        };
                        Vector256<float> dot = b3AddW8(b3AddW8(b3MulW8(dp.X, normal.X), b3MulW8(dp.Y, normal.Y)), b3MulW8(dp.Z, normal.Z));
                        Vector256<float> recycledSeparation = b3AddW8(baseSeparation, dot);
                        separation = b3BlendW8(separation, recycledSeparation, recycledMask);

                        // Write back for users and debug draw
                        B3FixedArray8<float> separations = default;
                        b3StoreW8(ref separations[0], recycledSeparation);
                        for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                        {
                            if (recycledLanes[lane] != 0 && pointIndex < pointCounts[lane])
                            {
                                ref B3ManifoldPoint mp = ref manifoldLanes[lane][0].points[pointIndex];
                                mp.separation = separations[lane];
                                mp.normalVelocity = 0.0f;
                                mp.persisted = true;
                            }
                        }
                    }

                    rA.X = b3BlendW8(zeroW, rA.X, pointMask);
                    rA.Y = b3BlendW8(zeroW, rA.Y, pointMask);
                    rA.Z = b3BlendW8(zeroW, rA.Z, pointMask);
                    rB.X = b3BlendW8(zeroW, rB.X, pointMask);
                    rB.Y = b3BlendW8(zeroW, rB.Y, pointMask);
                    rB.Z = b3BlendW8(zeroW, rB.Z, pointMask);
                    separation = b3BlendW8(zeroW, separation, pointMask);
                    normalImpulse = b3BlendW8(zeroW, normalImpulse, pointMask);

                    // C0 friction center decay. Needed to prevent spinning top drift (GyroscopicPrecession sample).
                    // See details in b3PrepareContacts_Mesh. This code should stay in sync.
                    Vector256<float> weight = b3MinW8(b3MaxW8(b3SubW8(twoW, b3MulW8(separation, invTau)), minFrictionWeight), oneW);
                    weight = b3BlendW8(zeroW, weight, pointMask);
                    centerA = b3MulAddSVW8(centerA, weight, rA);
                    centerB = b3MulAddSVW8(centerB, weight, rB);
                    totalFrictionWeight = b3AddW8(totalFrictionWeight, weight);

                    cp.anchorAs = rA;
                    cp.anchorBs = rB;
                    Vector256<float> liftMask = b3GreaterThanW8(separation, separationLimit);
                    Vector256<float> lifted = b3BlendW8(separation, b3MaxW8(separation, separationFloor), liftMask);
                    cp.baseSeparations = b3SubW8(lifted, b3DotW8(b3SubVW8(rB, rA), normal));
                    cp.normalImpulses = b3MulW8(warmStartScale, normalImpulse);
                    cp.totalNormalImpulses = zeroW;
                    cp.relativeVelocities = zeroW;
                    cp.restitutionImpulses = zeroW;

                    B3Vec3W8 rnA = b3CrossW8(rA, normal);
                    B3Vec3W8 rnB = b3CrossW8(rB, normal);
                    Vector256<float> kNormal = b3AddW8(mA, mB);
                    kNormal = b3AddW8(kNormal, b3DotW8(rnA, b3MulMVW(iA, rnA)));
                    kNormal = b3AddW8(kNormal, b3DotW8(rnB, b3MulMVW(iB, rnB)));
                    Vector256<float> valid = b3AndW8(b3GreaterThanW8(kNormal, zeroW), pointMask);
                    cp.normalMasses = b3BlendW8(zeroW, b3DivW8(oneW, kNormal), valid);
                }

                Vector256<float> frictionValid = b3GreaterThanW8(totalFrictionWeight, zeroW);
                Vector256<float> invWeight = b3BlendW8(zeroW, b3DivW8(oneW, totalFrictionWeight), frictionValid);
                centerA = b3MulSVW8(invWeight, centerA);
                centerB = b3MulSVW8(invWeight, centerB);
                cm.centerA = centerA;
                cm.centerB = centerB;

                for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                {
                    ref B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];
                    Vector256<float> pointMask = b3GreaterThanW8(pointCountW, b3SplatW8(pointIndex));
                    B3Vec3W8 d = b3SubVW8(cp.anchorAs, centerA);
                    cp.leverArms = b3BlendW8(zeroW, b3SqrtW8(b3DotW8(d, d)), pointMask);
                }

                {
                    B3Vec3W8 rtA1 = b3CrossW8(centerA, tangent1);
                    B3Vec3W8 rtA2 = b3CrossW8(centerA, tangent2);
                    B3Vec3W8 rtB1 = b3CrossW8(centerB, tangent1);
                    B3Vec3W8 rtB2 = b3CrossW8(centerB, tangent2);
                    B3Vec3W8 iArtA1 = b3MulMVW(iA, rtA1);
                    B3Vec3W8 iArtA2 = b3MulMVW(iA, rtA2);
                    B3Vec3W8 iBrtB1 = b3MulMVW(iB, rtB1);
                    B3Vec3W8 iBrtB2 = b3MulMVW(iB, rtB2);

                    Vector256<float> kxx = b3AddW8(b3AddW8(b3AddW8(mA, mB), b3DotW8(rtA1, iArtA1)), b3DotW8(rtB1, iBrtB1));
                    Vector256<float> kyy = b3AddW8(b3AddW8(b3AddW8(mA, mB), b3DotW8(rtA2, iArtA2)), b3DotW8(rtB2, iBrtB2));
                    Vector256<float> kxy = b3AddW8(b3DotW8(rtA1, iArtA2), b3DotW8(rtB1, iBrtB2));

                    Vector256<float> det = b3SubW8(b3MulW8(kxx, kyy), b3MulW8(kxy, kxy));
                    Vector256<float> valid = b3AndW8(b3GreaterThanW8(b3AbsW8(det), minDet), frictionValid);
                    Vector256<float> invDet = b3BlendW8(zeroW, b3DivW8(oneW, det), valid);
                    cm.tangentMass.cxx = b3MulW8(invDet, kyy);
                    cm.tangentMass.cxy = b3NegW8(b3MulW8(invDet, kxy));
                    cm.tangentMass.cyy = b3MulW8(invDet, kxx);
                }

                {
                    Vector256<float> kTwist = b3DotW8(normal, b3MulMVW(invIAB, normal));
                    cm.twistMass = b3BlendW8(zeroW, b3DivW8(oneW, kTwist), b3GreaterThanW8(kTwist, zeroW));
                }
            }

            // Only sample contact point normal velocity if needed.
            bool haveRestitution = b3AnyTrueW8(b3GreaterThanW8(c.restitution, zeroW));
            if (hitEventLanes != 0 || haveRestitution)
            {
                B3BodyStateW8 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW8 bB = b3GatherBodies(states, c.indexB);

                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];

                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];

                        B3Vec3W8 vrA = b3AddVW8(bA.v, b3CrossW8(bA.w, cp.anchorAs));
                        B3Vec3W8 vrB = b3AddVW8(bB.v, b3CrossW8(bB.w, cp.anchorBs));
                        Vector256<float> vn = b3DotW8(cm.normal, b3SubVW8(vrB, vrA));
                        cp.relativeVelocities = vn;

                        if (hitEventLanes != 0)
                        {
                            B3FixedArray8<float> normalVelocities = default;
                            b3StoreW8(ref normalVelocities[0], vn);

                            for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                            {
                                if ((hitEventLanes & (1 << lane)) == 0 || manifoldIndex >= manifoldCounts[lane])
                                {
                                    continue;
                                }

                                ref B3Manifold manifold = ref c.contacts[lane].manifolds[manifoldIndex];
                                if (pointIndex < manifold.pointCount)
                                {
                                    manifold.points[pointIndex].normalVelocity = normalVelocities[lane];
                                }
                            }
                        }
                    }
                }
            }

            return haveRestitution;
        }

        public static void b3PrepareContacts_ConvexW8(B3SolverBlock block, B3StepContext context)
        {
            B3World world = context.world;
            Span<B3WidePrepareSpan> spans = context.widePrepareSpans;
            B3WideConstraints wideBase = context.wideConstraints;
            Vector256<float> warmStartScale = world.enableWarmStarting ? b3SplatW8(1.0f) : b3ZeroW8();
            bool anyRestitution = false;

            int wideIndex = block.startIndex;
            int endWideIndex = block.startIndex + block.count;

            // Find color for start index. Linear search but fast.
            int colorIndex = 0;
            while (spans[colorIndex + 1].start <= wideIndex)
            {
                colorIndex += 1;
            }

            // Loop over block
            while (wideIndex < endWideIndex)
            {
                int colorWideStart = spans[colorIndex].start;
                int colorWideEndIndex = b3MinInt(spans[colorIndex + 1].start, endWideIndex);
                int colorContactCount = spans[colorIndex].count;
                Span<int> contactIds = spans[colorIndex].contacts;

                // Loop over color
                for (; wideIndex < colorWideEndIndex; ++wideIndex)
                {
                    ref B3ContactConstraintW8 c = ref b3GetConstraintW(wideBase, default, wideIndex, 1);
                    c.manifolds = new B3Slice<B3ContactManifoldW8>((B3ContactManifoldW8[])wideBase.manifolds, wideIndex);
                    int localWideIndex = wideIndex - colorWideStart;

                    B3FixedArray8<B3Contact> contacts = default;
                    for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                    {
                        int contactIndex = B3_SIMD_WIDTH * localWideIndex + lane;
                        if (contactIndex < colorContactCount)
                        {
                            contacts[lane] = b3Array_Get(ref world.contacts, contactIds[contactIndex]);
                            B3_ASSERT(contacts[lane].manifoldCount == 1);
                        }
                        else
                        {
                            contacts[lane] = null;
                        }
                    }

                    bool haveRestitution = b3PrepareConstraintW(ref c, contacts, 1, context, warmStartScale);
                    anyRestitution = anyRestitution || haveRestitution;
                }

                // Advance to next color
                colorIndex += 1;
            }

            if (anyRestitution)
            {
                b3AtomicStoreInt(ref context.anyRestitution, 1);
            }
        }

        public static void b3PrepareContacts_MeshWideW8(B3SolverBlock block, B3StepContext context)
        {
            B3World world = context.world;
            Span<B3MeshPrepareSpan> spans = context.meshPrepareSpans;
            B3WideConstraints wideBase = context.wideMeshConstraints;
            ReadOnlySpan<int> manifoldStarts = context.wideMeshManifoldStarts;
            Vector256<float> warmStartScale = world.enableWarmStarting ? b3SplatW8(1.0f) : b3ZeroW8();
            bool anyRestitution = false;

            int wideIndex = block.startIndex;
            int endWideIndex = block.startIndex + block.count;

            int colorIndex = 0;
            while (spans[colorIndex + 1].start <= wideIndex)
            {
                colorIndex += 1;
            }

            while (wideIndex < endWideIndex)
            {
                int colorWideStart = spans[colorIndex].start;
                int colorWideEndIndex = b3MinInt(spans[colorIndex + 1].start, endWideIndex);
                int colorContactCount = spans[colorIndex].count;
                Span<B3ContactSpec> specs = spans[colorIndex].contacts;

                // This order is used to group contacts with similar manifold counts to keep the lanes full.
                ReadOnlySpan<int> order = spans[colorIndex].order;

                for (; wideIndex < colorWideEndIndex; ++wideIndex)
                {
                    ref B3ContactConstraintW8 c = ref b3GetConstraintW(wideBase, manifoldStarts, wideIndex, 0);
                    c.manifolds = new B3Slice<B3ContactManifoldW8>((B3ContactManifoldW8[])wideBase.manifolds, manifoldStarts[wideIndex]);
                    int localWideIndex = wideIndex - colorWideStart;

                    B3FixedArray8<B3Contact> contacts = default;
                    for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                    {
                        int contactIndex = B3_SIMD_WIDTH * localWideIndex + lane;
                        if (contactIndex < colorContactCount)
                        {
                            ref B3ContactSpec spec = ref specs[order[contactIndex]];
                            B3Contact contact = b3Array_Get(ref world.contacts, spec.contactId);
                            B3_ASSERT(contact.contactId == spec.contactId);
                            B3_ASSERT(contact.manifoldCount == spec.manifoldCount);
                            contacts[lane] = contact;
                        }
                        else
                        {
                            contacts[lane] = null;
                        }
                    }

                    int manifoldCount = manifoldStarts[wideIndex + 1] - manifoldStarts[wideIndex];
                    bool haveRestitution = b3PrepareConstraintW(ref c, contacts, manifoldCount, context, warmStartScale);
                    anyRestitution = anyRestitution || haveRestitution;
                }

                colorIndex += 1;
            }

            if (anyRestitution)
            {
                b3AtomicStoreInt(ref context.anyRestitution, 1);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3WarmStartContactsW(B3SolverBlock block, B3StepContext context, B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts,
            int fixedManifoldCount)
        {
            Span<B3BodyState> states = context.states;
            Vector256<float> zeroW = b3ZeroW8();

            ref B3ContactConstraintW8 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                bool anyRolling = b3AllZeroW8(c.rollingResistance) == false;

                B3Vec3W8 linearImpulse = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };
                B3Vec3W8 angularImpulseA = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };
                B3Vec3W8 angularImpulseB = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };

                ReadOnlySpan<B3ContactManifoldW8> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref readonly B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];

                    Vector256<float> totalNormalImpulse = zeroW;
                    B3Vec3W8 momentA = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };
                    B3Vec3W8 momentB = new B3Vec3W8 { X = zeroW, Y = zeroW, Z = zeroW };

                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref readonly B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];
                        Vector256<float> normalImpulse = cp.normalImpulses;
                        totalNormalImpulse = b3AddW8(totalNormalImpulse, normalImpulse);
                        momentA = b3MulAddSVW8(momentA, normalImpulse, cp.anchorAs);
                        momentB = b3MulAddSVW8(momentB, normalImpulse, cp.anchorBs);
                    }

                    B3Vec3W8 normal = cm.normal;
                    B3Vec3W8 frictionImpulse = b3MulSVW8(cm.frictionImpulse.x, cm.tangent1);
                    frictionImpulse = b3MulAddSVW8(frictionImpulse, cm.frictionImpulse.y, cm.tangent2);

                    B3Vec3W8 linear = b3MulAddSVW8(frictionImpulse, totalNormalImpulse, normal);

                    B3Vec3W8 twistImpulse = b3MulSVW8(cm.twistImpulse, normal);
                    B3Vec3W8 angularA = b3AddVW8(b3AddVW8(b3CrossW8(momentA, normal), b3CrossW8(cm.centerA, frictionImpulse)), twistImpulse);
                    B3Vec3W8 angularB = b3AddVW8(b3AddVW8(b3CrossW8(momentB, normal), b3CrossW8(cm.centerB, frictionImpulse)), twistImpulse);

                    if (anyRolling)
                    {
                        angularA = b3AddVW8(angularA, cm.rollingImpulse);
                        angularB = b3AddVW8(angularB, cm.rollingImpulse);
                    }

                    linearImpulse = b3AddVW8(linearImpulse, linear);
                    angularImpulseA = b3AddVW8(angularImpulseA, angularA);
                    angularImpulseB = b3AddVW8(angularImpulseB, angularB);
                }

                B3BodyStateW8 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW8 bB = b3GatherBodies(states, c.indexB);

                bA.w = b3MulSubMVW(bA.w, c.invIA, angularImpulseA);
                bA.v = b3MulSubSVW8(bA.v, c.invMassA, linearImpulse);
                bB.w = b3MulAddMVW(bB.w, c.invIB, angularImpulseB);
                bB.v = b3MulAddSVW8(bB.v, c.invMassB, linearImpulse);

                b3ScatterBodies(states, c.indexA, bA);
                b3ScatterBodies(states, c.indexB, bB);

                c = ref b3NextConstraintW(ref c, manifoldCount);
            }
        }

        /// <summary>
        /// Solve the non-penetration constraints with the soft bias. No friction and no restitution.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3PushContactsW(B3SolverBlock block, B3StepContext context, B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts,
            int fixedManifoldCount)
        {
            Span<B3BodyState> states = context.states;
            Vector256<float> inv_h = b3SplatW8(context.inv_h);
            Vector256<float> contactSpeed = b3SplatW8(-context.world.contactSpeed);
            Vector256<float> oneW = b3SplatW8(1.0f);
            Vector256<float> zeroW = b3ZeroW8();

            // Stiffer for static contacts to avoid bodies getting pushed through the ground. Selected per
            // lane from the null body index instead of stored per constraint.
            Vector256<float> dynamicBiasRate = b3SplatW8(context.contactSoftness.massScale * context.contactSoftness.biasRate);
            Vector256<float> dynamicMassScale = b3SplatW8(context.contactSoftness.massScale);
            Vector256<float> dynamicImpulseScale = b3SplatW8(context.contactSoftness.impulseScale);
            Vector256<float> staticBiasRate = b3SplatW8(context.staticSoftness.massScale * context.staticSoftness.biasRate);
            Vector256<float> staticMassScale = b3SplatW8(context.staticSoftness.massScale);
            Vector256<float> staticImpulseScale = b3SplatW8(context.staticSoftness.impulseScale);

            ref B3ContactConstraintW8 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                B3BodyStateW8 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW8 bB = b3GatherBodies(states, c.indexB);

                Vector256<float> softMask = b3SoftMaskW8(in c.indexA[0], in c.indexB[0]);
                Vector256<float> biasRate = b3BlendW8(dynamicBiasRate, staticBiasRate, softMask);
                Vector256<float> massScale = b3BlendW8(dynamicMassScale, staticMassScale, softMask);
                Vector256<float> impulseScale = b3BlendW8(dynamicImpulseScale, staticImpulseScale, softMask);

                B3Vec3W8 dp = b3SubVW8(bB.dp, bA.dp);
                Vector256<float> invMass = b3AddW8(c.invMassA, c.invMassB);

                Span<B3ContactManifoldW8> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];

                    // Convert to normals to local space to reduce transform math.
                    // Read the normal rather than put on stack to avoid register spills.
                    Vector256<float> normalSeparation = b3DotW8(cm.normal, dp);
                    B3Vec3W8 normalA = b3InvRotateVectorW(bA.dq, cm.normal);
                    B3Vec3W8 normalB = b3InvRotateVectorW(bB.dq, cm.normal);

                    Vector256<float> linearNormalVelocity = b3DotW8(cm.normal, b3SubVW8(bB.v, bA.v));
                    Vector256<float> manifoldImpulse = zeroW;

                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];

                        // Fixed anchor points for applying impulses
                        B3Vec3W8 rA = cp.anchorAs;
                        B3Vec3W8 rB = cp.anchorBs;

                        Vector256<float> s = b3AddW8(b3AddW8(normalSeparation, b3SubW8(b3DotW8(normalB, rB), b3DotW8(normalA, rA))), cp.baseSeparations);

                        // Apply speculative bias if separation is greater than zero, otherwise apply soft constraint bias
                        Vector256<float> separated = b3GreaterThanW8(s, zeroW);

                        // Speculative bias - positive
                        Vector256<float> specBias = b3MulW8(s, inv_h);

                        // Overlap bias - negative
                        Vector256<float> overlapBias = b3MaxW8(b3MulW8(biasRate, s), contactSpeed);
                        Vector256<float> velocityBias = b3BlendW8(overlapBias, specBias, separated);

                        Vector256<float> pointMassScale = b3BlendW8(massScale, oneW, separated);
                        Vector256<float> pointImpulseScale = b3BlendW8(impulseScale, zeroW, separated);

                        B3Vec3W8 uA = b3CrossW8(rA, cm.normal);
                        B3Vec3W8 uB = b3CrossW8(rB, cm.normal);
                        B3Vec3W8 gA = b3MulMVW(c.invIA, uA);
                        B3Vec3W8 gB = b3MulMVW(c.invIB, uB);

                        Vector256<float> vn = b3AddW8(linearNormalVelocity, b3SubW8(b3DotW8(uB, bB.w), b3DotW8(uA, bA.w)));

                        Vector256<float> negImpulse = b3AddW8(b3MulW8(cp.normalMasses, b3AddW8(b3MulW8(pointMassScale, vn), velocityBias)), b3MulW8(pointImpulseScale, cp.normalImpulses));
                        Vector256<float> impulse = b3MaxW8(b3NegW8(negImpulse), b3NegW8(cp.normalImpulses));
                        cp.normalImpulses = b3AddW8(cp.normalImpulses, impulse);

                        linearNormalVelocity = b3MulAddW8(linearNormalVelocity, invMass, impulse);
                        manifoldImpulse = b3AddW8(manifoldImpulse, impulse);
                        bA.w = b3MulSubSVW8(bA.w, impulse, gA);
                        bB.w = b3MulAddSVW8(bB.w, impulse, gB);
                    }

                    B3Vec3W8 P = b3MulSVW8(manifoldImpulse, cm.normal);
                    bA.v = b3MulSubSVW8(bA.v, c.invMassA, P);
                    bB.v = b3MulAddSVW8(bB.v, c.invMassB, P);
                }

                b3ScatterBodies(states, c.indexA, bA);
                b3ScatterBodies(states, c.indexB, bB);

                c = ref b3NextConstraintW(ref c, manifoldCount);
            }
        }

        /// <summary>
        /// Solve the normal constraint, friction, and rolling resistance.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3SolveContactsW(B3SolverBlock block, B3StepContext context, B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts,
            int fixedManifoldCount)
        {
            Span<B3BodyState> states = context.states;
            Vector256<float> inv_h = b3SplatW8(context.inv_h);
            Vector256<float> oneW = b3SplatW8(1.0f);
            Vector256<float> zeroW = b3ZeroW8();
            Vector256<float> epsilonW = b3SplatW8(FLT_EPSILON);

            ref B3ContactConstraintW8 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                B3BodyStateW8 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW8 bB = b3GatherBodies(states, c.indexB);

                bool anyRolling = b3AllZeroW8(c.rollingResistance) == false;
                B3Vec3W8 dp = b3SubVW8(bB.dp, bA.dp);
                Vector256<float> invMass = b3AddW8(c.invMassA, c.invMassB);

                Span<B3ContactManifoldW8> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];

                    // Read the normal rather than put on stack to avoid register spills.
                    Vector256<float> normalSeparation = b3DotW8(cm.normal, dp);
                    B3Vec3W8 normalA = b3InvRotateVectorW(bA.dq, cm.normal);
                    B3Vec3W8 normalB = b3InvRotateVectorW(bB.dq, cm.normal);

                    B3Vec3W8 dv = b3SubVW8(bB.v, bA.v);
                    Vector256<float> linearNormalVelocity = b3DotW8(cm.normal, dv);
                    Vector256<float> linearTangentVelocity1 = b3SubW8(b3DotW8(cm.tangent1, dv), cm.tangentVelocity1);
                    Vector256<float> linearTangentVelocity2 = b3SubW8(b3DotW8(cm.tangent2, dv), cm.tangentVelocity2);
                    Vector256<float> manifoldImpulse = zeroW;

                    Vector256<float> totalNormalImpulse = zeroW;
                    Vector256<float> totalTwistLimit = zeroW;

                    // Normal contraints
                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];

                        // Fixed anchor points for applying impulses
                        B3Vec3W8 rA = cp.anchorAs;
                        B3Vec3W8 rB = cp.anchorBs;

                        Vector256<float> s = b3AddW8(b3AddW8(normalSeparation, b3SubW8(b3DotW8(normalB, rB), b3DotW8(normalA, rA))), cp.baseSeparations);

                        // Speculative bias, positive if separated and zero if overlapped
                        Vector256<float> velocityBias = b3MaxW8(zeroW, b3MulW8(s, inv_h));

                        B3Vec3W8 uA = b3CrossW8(rA, cm.normal);
                        B3Vec3W8 uB = b3CrossW8(rB, cm.normal);
                        B3Vec3W8 gA = b3MulMVW(c.invIA, uA);
                        B3Vec3W8 gB = b3MulMVW(c.invIB, uB);

                        Vector256<float> vn = b3AddW8(linearNormalVelocity, b3SubW8(b3DotW8(uB, bB.w), b3DotW8(uA, bA.w)));

                        Vector256<float> negImpulse = b3MulW8(cp.normalMasses, b3AddW8(vn, velocityBias));
                        Vector256<float> impulse = b3MaxW8(b3NegW8(negImpulse), b3NegW8(cp.normalImpulses));
                        Vector256<float> newImpulse = b3AddW8(cp.normalImpulses, impulse);
                        cp.normalImpulses = newImpulse;
                        cp.totalNormalImpulses = b3AddW8(cp.totalNormalImpulses, newImpulse);
                        totalNormalImpulse = b3AddW8(totalNormalImpulse, newImpulse);
                        totalTwistLimit = b3AddW8(totalTwistLimit, b3MulW8(cp.leverArms, newImpulse));

                        linearNormalVelocity = b3MulAddW8(linearNormalVelocity, invMass, impulse);
                        manifoldImpulse = b3AddW8(manifoldImpulse, impulse);
                        bA.w = b3MulSubSVW8(bA.w, impulse, gA);
                        bB.w = b3MulAddSVW8(bB.w, impulse, gB);
                    }

                    // Rolling resistance. After normal constraints because it uses the normal impulse.
                    if (anyRolling)
                    {
                        // flip A/B order to negate
                        B3Vec3W8 deltaImpulse = b3MulMVW(c.rollingMass, b3SubVW8(bA.w, bB.w));
                        B3Vec3W8 oldImpulse = cm.rollingImpulse;
                        cm.rollingImpulse = b3AddVW8(oldImpulse, deltaImpulse);

                        Vector256<float> maxImpulse = b3MulW8(c.rollingResistance, totalNormalImpulse);
                        Vector256<float> lengthSquared = b3DotW8(cm.rollingImpulse, cm.rollingImpulse);

                        // if ( magSqr > maxLambda * maxLambda + FLT_EPSILON )
                        //{
                        //	c->rollingImpulse *= maxLambda / sqrtf( magSqr );
                        // }

                        Vector256<float> mask = b3GreaterThanW8(lengthSquared, b3MulAddW8(epsilonW, maxImpulse, maxImpulse));

                        // No approximate _mm_rsqrt_ps here to maintain cross-platform determinism
                        Vector256<float> normalize = b3DivW8(maxImpulse, b3AddW8(b3SqrtW8(lengthSquared), epsilonW));
                        Vector256<float> scale = b3BlendW8(oneW, normalize, mask);

                        // Blend the result to ensure there are no +/-0 determinism problems, since 0 * -1 == -0.
                        B3Vec3W8 scaledImpulse = b3MulSVW8(scale, cm.rollingImpulse);
                        cm.rollingImpulse.X = b3BlendW8(zeroW, scaledImpulse.X, cm.rollingMask);
                        cm.rollingImpulse.Y = b3BlendW8(zeroW, scaledImpulse.Y, cm.rollingMask);
                        cm.rollingImpulse.Z = b3BlendW8(zeroW, scaledImpulse.Z, cm.rollingMask);

                        deltaImpulse = b3SubVW8(cm.rollingImpulse, oldImpulse);

                        bA.w = b3MulSubMVW(bA.w, c.invIA, deltaImpulse);
                        bB.w = b3MulAddMVW(bB.w, c.invIB, deltaImpulse);
                    }

                    // Central twist friction. Friction goes last to improve stacking stability.
                    {
                        Vector256<float> twistSpeed = b3DotW8(cm.normal, b3SubVW8(bB.w, bA.w));
                        Vector256<float> maxLambda = b3MulW8(c.friction, totalTwistLimit);
                        Vector256<float> oldImpulse = cm.twistImpulse;
                        Vector256<float> impulse = b3NegW8(b3MulW8(cm.twistMass, twistSpeed));
                        impulse = b3MaxW8(b3SubW8(b3NegW8(maxLambda), oldImpulse), b3MinW8(impulse, b3SubW8(maxLambda, oldImpulse)));
                        cm.twistImpulse = b3AddW8(oldImpulse, impulse);

                        bA.w = b3MulSubSVW8(bA.w, impulse, b3MulMVW(c.invIA, cm.normal));
                        bB.w = b3MulAddSVW8(bB.w, impulse, b3MulMVW(c.invIB, cm.normal));
                    }

                    // Central friction. Friction goes last to improve stacking stability.
                    {
                        B3Vec3W8 tangent1 = cm.tangent1;
                        B3Vec3W8 tangent2 = cm.tangent2;

                        // Fixed anchor points for applying impulses
                        B3Vec3W8 rA = cm.centerA;
                        B3Vec3W8 rB = cm.centerB;

                        B3Vec3W8 angularRelativeVelocity = b3SubVW8(b3CrossW8(bB.w, rB), b3CrossW8(bA.w, rA));

                        // Relative tangent velocity at contact
                        B3Vec2W8 vt = new B3Vec2W8
                        {
                            x = b3AddW8(linearTangentVelocity1, b3DotW8(angularRelativeVelocity, tangent1)),
                            y = b3AddW8(linearTangentVelocity2, b3DotW8(angularRelativeVelocity, tangent2)),
                        };

                        // Incremental tangent impulse
                        B3Vec2W8 deltaImpulse = b3MulMV2W(cm.tangentMass, vt);
                        deltaImpulse = new B3Vec2W8 { x = b3NegW8(deltaImpulse.x), y = b3NegW8(deltaImpulse.y) };
                        B3Vec2W8 newImpulse = b3AddV2W(cm.frictionImpulse, deltaImpulse);

                        Vector256<float> maxImpulse = b3MulW8(c.friction, totalNormalImpulse);

                        // Clamp the accumulated impulse
                        Vector256<float> lengthSquared = b3AddW8(b3MulW8(newImpulse.x, newImpulse.x), b3MulW8(newImpulse.y, newImpulse.y));

                        // Max impulse can be zero
                        Vector256<float> mask = b3GreaterThanW8(lengthSquared, b3MulW8(maxImpulse, maxImpulse));

                        // No approximate _mm_rsqrt_ps here to maintain cross-platform determinism. Add epsilon to avoid divide by
                        // zero.
                        Vector256<float> normalize = b3DivW8(maxImpulse, b3AddW8(b3SqrtW8(lengthSquared), epsilonW));
                        Vector256<float> scale = b3BlendW8(oneW, normalize, mask);
                        newImpulse = new B3Vec2W8 { x = b3MulW8(scale, newImpulse.x), y = b3MulW8(scale, newImpulse.y) };

                        deltaImpulse = new B3Vec2W8
                        {
                            x = b3SubW8(newImpulse.x, cm.frictionImpulse.x),
                            y = b3SubW8(newImpulse.y, cm.frictionImpulse.y),
                        };

                        cm.frictionImpulse = newImpulse;

                        // Apply delta impulse
                        B3Vec3W8 P = b3AddVW8(b3MulSVW8(deltaImpulse.x, tangent1), b3MulSVW8(deltaImpulse.y, tangent2));
                        bA.w = b3MulSubMVW(bA.w, c.invIA, b3CrossW8(rA, P));
                        bB.w = b3MulAddMVW(bB.w, c.invIB, b3CrossW8(rB, P));

                        P = b3MulAddSVW8(P, manifoldImpulse, cm.normal);
                        bA.v = b3MulSubSVW8(bA.v, c.invMassA, P);
                        bB.v = b3MulAddSVW8(bB.v, c.invMassB, P);
                    }
                }

                b3ScatterBodies(states, c.indexA, bA);
                b3ScatterBodies(states, c.indexB, bB);

                c = ref b3NextConstraintW(ref c, manifoldCount);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3ApplyRestitutionW(B3SolverBlock block, B3StepContext context, B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts,
            int fixedManifoldCount)
        {
            Span<B3BodyState> states = context.states;
            Vector256<float> inv_h = b3SplatW8(context.inv_h);
            Vector256<float> negRestitutionThreshold = b3SplatW8(-context.world.restitutionThreshold);
            Vector256<float> zeroW = b3ZeroW8();
            bool propagate = context.world.enableRestitutionPropagation;

            ref B3ContactConstraintW8 next = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                ref B3ContactConstraintW8 c = ref next;
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                next = ref b3NextConstraintW(ref c, manifoldCount);

                if (propagate == false && b3AllZeroW8(c.restitution))
                {
                    continue;
                }

                B3BodyStateW8 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW8 bB = b3GatherBodies(states, c.indexB);

                Vector256<float> restitutionMask = b3GreaterThanW8(c.restitution, zeroW);
                B3Vec3W8 dp = b3SubVW8(bB.dp, bA.dp);

                Span<B3ContactManifoldW8> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];

                    Vector256<float> normalSeparation = b3DotW8(cm.normal, dp);
                    B3Vec3W8 normalA = b3InvRotateVectorW(bA.dq, cm.normal);
                    B3Vec3W8 normalB = b3InvRotateVectorW(bB.dq, cm.normal);

                    // Read the point count rather than put on stack to avoid register spills.
                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];

                        B3Vec3W8 rA = cp.anchorAs;
                        B3Vec3W8 rB = cp.anchorBs;

                        Vector256<float> s = b3AddW8(b3AddW8(normalSeparation, b3SubW8(b3DotW8(normalB, rB), b3DotW8(normalA, rA))), cp.baseSeparations);

                        Vector256<float> normalMass = propagate ? cp.normalMasses : b3BlendW8(zeroW, cp.normalMasses, restitutionMask);

                        Vector256<float> compressionImpulse = b3SubW8(cp.totalNormalImpulses, cp.restitutionImpulses);
                        Vector256<float> armed = b3AndW8(b3AndW8(restitutionMask, b3LessThanW8(cp.relativeVelocities, negRestitutionThreshold)), b3GreaterThanW8(compressionImpulse, zeroW));

                        Vector256<float> specBias = b3MaxW8(zeroW, b3MulW8(s, inv_h));
                        Vector256<float> velocityBias = b3BlendW8(specBias, b3MulW8(c.restitution, cp.relativeVelocities), armed);

                        B3Vec3W8 vrA = b3AddVW8(bA.v, b3CrossW8(bA.w, rA));
                        B3Vec3W8 vrB = b3AddVW8(bB.v, b3CrossW8(bB.w, rB));
                        Vector256<float> vn = b3DotW8(b3SubVW8(vrB, vrA), cm.normal);

                        Vector256<float> negImpulse = b3MulW8(normalMass, b3AddW8(vn, velocityBias));

                        Vector256<float> newImpulse = b3MaxW8(b3SubW8(cp.normalImpulses, negImpulse), zeroW);
                        Vector256<float> impulse = b3SubW8(newImpulse, cp.normalImpulses);

                        Vector256<float> approachImpulse = b3MinW8(b3MaxW8(b3NegW8(b3MulW8(normalMass, vn)), zeroW), b3MaxW8(impulse, zeroW));
                        Vector256<float> allowance = b3SubW8(b3MulW8(c.restitution, b3AddW8(compressionImpulse, approachImpulse)), cp.restitutionImpulses);
                        Vector256<float> maxImpulse = b3AddW8(approachImpulse, b3MaxW8(allowance, zeroW));
                        impulse = b3BlendW8(impulse, b3MinW8(impulse, maxImpulse), armed);

                        cp.normalImpulses = b3AddW8(cp.normalImpulses, impulse);
                        cp.restitutionImpulses = b3AddW8(cp.restitutionImpulses, b3SubW8(impulse, approachImpulse));
                        cp.totalNormalImpulses = b3AddW8(cp.totalNormalImpulses, impulse);

                        B3Vec3W8 P = b3MulSVW8(impulse, cm.normal);
                        bA.w = b3MulSubMVW(bA.w, c.invIA, b3CrossW8(rA, P));
                        bA.v = b3MulSubSVW8(bA.v, c.invMassA, P);
                        bB.w = b3MulAddMVW(bB.w, c.invIB, b3CrossW8(rB, P));
                        bB.v = b3MulAddSVW8(bB.v, c.invMassB, P);
                    }
                }

                b3ScatterBodies(states, c.indexA, bA);
                b3ScatterBodies(states, c.indexB, bB);
            }
        }

        /// <summary>
        /// Store impulses by contact constraint
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreImpulsesW(B3SolverBlock block, B3StepContext context, int workerIndex, B3WideConstraints @base,
            ReadOnlySpan<int> manifoldStarts, int fixedManifoldCount)
        {
            B3World world = context.world;
            B3TaskContext taskContext = world.taskContexts.data[workerIndex];
            ref B3BitSet hitEventBitSet = ref taskContext.hitEventBitSet;
            bool hasHitEvents = taskContext.hasHitEvents;
            float negHitThreshold = -world.hitEventThreshold;

            ref B3ContactConstraintW8 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                ReadOnlySpan<B3ContactManifoldW8> manifolds = b3GetManifoldsW(ref c);

                // Prefetch the next wide constraint's convex manifolds and the contacts two ahead.
                // The manifold address comes from the contact, which was prefetched in the previous iteration.


                // Pay the cache misses up front.
                B3FixedArray8<B3Manifold[]> laneManifolds = default;
                for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                {
                    B3Contact contact = c.contacts[lane];
                    laneManifolds[lane] = contact != null ? contact.manifolds : null;
                }

                for (int lane = 0; lane < B3_SIMD_WIDTH; ++lane)
                {
                    B3Contact contact = c.contacts[lane];
                    if (contact == null)
                    {
                        continue;
                    }

                    int laneManifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : contact.manifoldCount;
                    B3_ASSERT(laneManifoldCount == contact.manifoldCount && laneManifoldCount <= manifoldCount);

                    for (int manifoldIndex = 0; manifoldIndex < laneManifoldCount; ++manifoldIndex)
                    {
                        ref readonly B3ContactManifoldW8 cm = ref manifolds[manifoldIndex];
                        ref B3Manifold m = ref laneManifolds[lane][manifoldIndex];

                        ReadOnlySpan<float> frictionImpulse1 = b3AsFloats(in cm.frictionImpulse.x);
                        ReadOnlySpan<float> frictionImpulse2 = b3AsFloats(in cm.frictionImpulse.y);
                        ReadOnlySpan<float> tangent1X = b3AsFloats(in cm.tangent1.X);
                        ReadOnlySpan<float> tangent1Y = b3AsFloats(in cm.tangent1.Y);
                        ReadOnlySpan<float> tangent1Z = b3AsFloats(in cm.tangent1.Z);
                        ReadOnlySpan<float> tangent2X = b3AsFloats(in cm.tangent2.X);
                        ReadOnlySpan<float> tangent2Y = b3AsFloats(in cm.tangent2.Y);
                        ReadOnlySpan<float> tangent2Z = b3AsFloats(in cm.tangent2.Z);
                        ReadOnlySpan<float> twistImpulse = b3AsFloats(in cm.twistImpulse);
                        ReadOnlySpan<float> rollingImpulseX = b3AsFloats(in cm.rollingImpulse.X);
                        ReadOnlySpan<float> rollingImpulseY = b3AsFloats(in cm.rollingImpulse.Y);
                        ReadOnlySpan<float> rollingImpulseZ = b3AsFloats(in cm.rollingImpulse.Z);

                        float f1 = frictionImpulse1[lane];
                        float f2 = frictionImpulse2[lane];
                        m.frictionImpulse = new Vector3(f1 * tangent1X[lane] + f2 * tangent2X[lane], f1 * tangent1Y[lane] + f2 * tangent2Y[lane], f1 * tangent1Z[lane] + f2 * tangent2Z[lane]);
                        m.twistImpulse = twistImpulse[lane];
                        m.rollingImpulse = new Vector3(rollingImpulseX[lane], rollingImpulseY[lane], rollingImpulseZ[lane]);

                        int pointCount = m.pointCount;
                        B3_ASSERT(pointCount <= cm.pointCount);
                        for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                        {
                            ref readonly B3ContactConstraintPointW8 cp = ref cm.points[pointIndex];
                            ReadOnlySpan<float> normalImpulse = b3AsFloats(in cp.normalImpulses);
                            ReadOnlySpan<float> totalNormalImpulse = b3AsFloats(in cp.totalNormalImpulses);

                            ref B3ManifoldPoint mp = ref m.points[pointIndex];
                            mp.normalImpulse = normalImpulse[lane];
                            mp.totalNormalImpulse = totalNormalImpulse[lane];
                        }
                    }

                    if ((contact.flags & (uint)B3ContactFlags.b3_simEnableHitEvent) != 0)
                    {
                        bool flagged = false;
                        for (int manifoldIndex = 0; manifoldIndex < laneManifoldCount && flagged == false; ++manifoldIndex)
                        {
                            ref readonly B3Manifold m = ref contact.manifolds[manifoldIndex];
                            for (int pointIndex = 0; pointIndex < m.pointCount; ++pointIndex)
                            {
                                ref readonly B3ManifoldPoint mp = ref m.points[pointIndex];

                                // Need to check total impulse because the point may be speculative and not colliding
                                if (mp.normalVelocity < negHitThreshold && mp.totalNormalImpulse > 0.0f)
                                {
                                    b3SetBit(ref hitEventBitSet, (uint)contact.contactId);
                                    hasHitEvents = true;
                                    flagged = true;
                                    break;
                                }
                            }
                        }
                    }
                }

                c = ref b3NextConstraintW(ref c, manifoldCount);
            }

            taskContext.hasHitEvents = hasHitEvents;
        }

        public static void b3WarmStartContacts_ConvexW8(B3SolverBlock block, B3StepContext context)
        {
            b3WarmStartContactsW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3PushContacts_ConvexW8(B3SolverBlock block, B3StepContext context)
        {
            b3PushContactsW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3SolveContacts_ConvexW8(B3SolverBlock block, B3StepContext context)
        {
            b3SolveContactsW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3ApplyRestitution_ConvexW8(B3SolverBlock block, B3StepContext context)
        {
            b3ApplyRestitutionW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3StoreImpulses_ConvexW8(B3SolverBlock block, B3StepContext context, int workerIndex)
        {
            b3StoreImpulsesW(block, context, workerIndex, context.wideConstraints, default, 1);
        }

        public static void b3WarmStartContacts_MeshWideW8(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3WarmStartContactsW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3PushContacts_MeshWideW8(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3PushContactsW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3SolveContacts_MeshWideW8(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3SolveContactsW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3ApplyRestitution_MeshWideW8(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3ApplyRestitutionW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3StoreImpulses_MeshWideW8(B3SolverBlock block, B3StepContext context, int workerIndex)
        {
            b3StoreImpulsesW(block, context, workerIndex, context.wideMeshConstraints, context.wideMeshManifoldStarts, 0);
        }

        private const int B3_SIMD_WIDTH = 8;
    }
}
