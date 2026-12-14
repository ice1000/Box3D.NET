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
using static Box3D.NET.B3ContactSolverWide8;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3ContactSolverWide4
    {
        public static readonly B3Contact b3_zeroContact = new B3Contact();
        public static readonly B3Manifold[] b3_zeroManifold = new B3Manifold[1];
        public static readonly B3BodySim b3_zeroBodySim = default;

        /// <summary>
        /// a + b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec2W4 b3AddV2W(B3Vec2W4 a, B3Vec2W4 b)
        {
            return new B3Vec2W4 { x = b3AddW4(a.x, b.x), y = b3AddW4(a.y, b.y) };
        }

        /// <summary>
        /// m * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec2W4 b3MulMV2W(B3SymMatrix2W4 m, B3Vec2W4 a)
        {
            B3Vec2W4 b = new B3Vec2W4
            {
                x = b3AddW4(b3MulW4(m.cxx, a.x), b3MulW4(m.cxy, a.y)),
                y = b3AddW4(b3MulW4(m.cxy, a.x), b3MulW4(m.cyy, a.y)),
            };

            return b;
        }

        /// <summary>
        /// m * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulMVW(B3SymMatrix3W4 m, B3Vec3W4 a)
        {
            B3Vec3W4 b = new B3Vec3W4
            {
                X = b3AddW4(b3MulW4(m.cxx, a.X), b3AddW4(b3MulW4(m.cxy, a.Y), b3MulW4(m.cxz, a.Z))),
                Y = b3AddW4(b3MulW4(m.cxy, a.X), b3AddW4(b3MulW4(m.cyy, a.Y), b3MulW4(m.cyz, a.Z))),
                Z = b3AddW4(b3MulW4(m.cxz, a.X), b3AddW4(b3MulW4(m.cyz, a.Y), b3MulW4(m.czz, a.Z))),
            };

            return b;
        }

        /// <summary>
        /// a - m * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulSubMVW(B3Vec3W4 a, B3SymMatrix3W4 m, B3Vec3W4 b)
        {
            B3Vec3W4 c = new B3Vec3W4
            {
                X = b3AddW4(b3MulW4(m.cxx, b.X), b3AddW4(b3MulW4(m.cxy, b.Y), b3MulW4(m.cxz, b.Z))),
                Y = b3AddW4(b3MulW4(m.cxy, b.X), b3AddW4(b3MulW4(m.cyy, b.Y), b3MulW4(m.cyz, b.Z))),
                Z = b3AddW4(b3MulW4(m.cxz, b.X), b3AddW4(b3MulW4(m.cyz, b.Y), b3MulW4(m.czz, b.Z))),
            };

            return new B3Vec3W4 { X = b3SubW4(a.X, c.X), Y = b3SubW4(a.Y, c.Y), Z = b3SubW4(a.Z, c.Z) };
        }

        /// <summary>
        /// a + m * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulAddMVW(B3Vec3W4 a, B3SymMatrix3W4 m, B3Vec3W4 b)
        {
            B3Vec3W4 c = new B3Vec3W4
            {
                X = b3AddW4(b3MulW4(m.cxx, b.X), b3AddW4(b3MulW4(m.cxy, b.Y), b3MulW4(m.cxz, b.Z))),
                Y = b3AddW4(b3MulW4(m.cxy, b.X), b3AddW4(b3MulW4(m.cyy, b.Y), b3MulW4(m.cyz, b.Z))),
                Z = b3AddW4(b3MulW4(m.cxz, b.X), b3AddW4(b3MulW4(m.cyz, b.Y), b3MulW4(m.czz, b.Z))),
            };

            return new B3Vec3W4 { X = b3AddW4(a.X, c.X), Y = b3AddW4(a.Y, c.Y), Z = b3AddW4(a.Z, c.Z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulM3VW(B3Matrix3W4 m, B3Vec3W4 a)
        {
            B3Vec3W4 b = new B3Vec3W4
            {
                X = b3AddW4(b3MulW4(m.cx.X, a.X), b3AddW4(b3MulW4(m.cy.X, a.Y), b3MulW4(m.cz.X, a.Z))),
                Y = b3AddW4(b3MulW4(m.cx.Y, a.X), b3AddW4(b3MulW4(m.cy.Y, a.Y), b3MulW4(m.cz.Y, a.Z))),
                Z = b3AddW4(b3MulW4(m.cx.Z, a.X), b3AddW4(b3MulW4(m.cy.Z, a.Y), b3MulW4(m.cz.Z, a.Z))),
            };

            return b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3InvRotateVectorW(B3QuatW4 q, B3Vec3W4 a)
        {
            B3Vec3W4 t = b3CrossW4(q.V, a);
            t = new B3Vec3W4 { X = b3AddW4(t.X, t.X), Y = b3AddW4(t.Y, t.Y), Z = b3AddW4(t.Z, t.Z) };
            B3Vec3W4 u = b3CrossW4(q.V, t);
            return new B3Vec3W4
            {
                X = b3AddW4(b3SubW4(a.X, b3MulW4(q.S, t.X)), u.X),
                Y = b3AddW4(b3SubW4(a.Y, b3MulW4(q.S, t.Y)), u.Y),
                Z = b3AddW4(b3SubW4(a.Z, b3MulW4(q.S, t.Z)), u.Z),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3BodyStateW4 b3GatherBodies(ReadOnlySpan<B3BodyState> states, ReadOnlySpan<int> indices)
        {
            ReadOnlySpan<float> identity = b3AsFloats(in b3_identityBodyState);

            // Indices are 0 for null
            ReadOnlySpan<float> p1 = indices[0] == 0 ? identity : b3AsFloats(in states[indices[0] - 1]);
            ReadOnlySpan<float> p2 = indices[1] == 0 ? identity : b3AsFloats(in states[indices[1] - 1]);
            ReadOnlySpan<float> p3 = indices[2] == 0 ? identity : b3AsFloats(in states[indices[2] - 1]);
            ReadOnlySpan<float> p4 = indices[3] == 0 ? identity : b3AsFloats(in states[indices[3] - 1]);

            B3BodyStateW4 s = default;
            Vector128<float> pad = default;
            b3TransposeW4(b3LoadW4(in p1[0]), b3LoadW4(in p2[0]), b3LoadW4(in p3[0]), b3LoadW4(in p4[0]), ref s.v.X, ref s.v.Y, ref s.v.Z, ref pad);
            b3TransposeW4(b3LoadW4(in p1[4]), b3LoadW4(in p2[4]), b3LoadW4(in p3[4]), b3LoadW4(in p4[4]), ref s.w.X, ref s.w.Y, ref s.w.Z, ref pad);
            b3TransposeW4(b3LoadW4(in p1[8]), b3LoadW4(in p2[8]), b3LoadW4(in p3[8]), b3LoadW4(in p4[8]), ref s.dp.X, ref s.dp.Y, ref s.dp.Z, ref pad);
            b3TransposeW4(b3LoadW4(in p1[12]), b3LoadW4(in p2[12]), b3LoadW4(in p3[12]), b3LoadW4(in p4[12]), ref s.dq.V.X, ref s.dq.V.Y, ref s.dq.V.Z, ref s.dq.S);
            return s;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreBodyVelocity(Span<B3BodyState> states, int index, Vector128<float> v, Vector128<float> w)
        {
            // Indices are 0 for null
            if (index == 0)
            {
                return;
            }

            ref B3BodyState bodyState = ref states[index - 1];
            Span<float> state = b3AsFloats(in bodyState);
            uint flags = bodyState.flags;
            if ((flags & (uint)B3BodyFlags.b3_dynamicFlag) == 0)
            {
                return;
            }

            b3StoreW4(ref state[0], v);
            b3StoreW4(ref state[4], w);
        }

        /// <summary>
        /// This writes only the velocities back to the solver bodies
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3ScatterBodies(Span<B3BodyState> states, ReadOnlySpan<int> indices, in B3BodyStateW4 simdBody)
        {
            // I don't use any dummy body in the body array because this will lead to multithreaded sharing and the
            // associated cache flushing.
            Vector128<float> zero = b3ZeroW4();
            Vector128<float> v1 = default;
            Vector128<float> v2 = default;
            Vector128<float> v3 = default;
            Vector128<float> v4 = default;
            b3TransposeW4(simdBody.v.X, simdBody.v.Y, simdBody.v.Z, zero, ref v1, ref v2, ref v3, ref v4);
            Vector128<float> w1 = default;
            Vector128<float> w2 = default;
            Vector128<float> w3 = default;
            Vector128<float> w4 = default;
            b3TransposeW4(simdBody.w.X, simdBody.w.Y, simdBody.w.Z, zero, ref w1, ref w2, ref w3, ref w4);

            b3StoreBodyVelocity(states, indices[0], v1, w1);
            b3StoreBodyVelocity(states, indices[1], v2, w2);
            b3StoreBodyVelocity(states, indices[2], v3, w3);
            b3StoreBodyVelocity(states, indices[3], v4, w4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SymMatrix3W4 b3GatherInvInertiaW(ReadOnlySpan<B3Slice<B3BodySim>> simLanes)
        {
            ReadOnlySpan<float> i0 = b3FloatSpan(in simLanes[0][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i1 = b3FloatSpan(in simLanes[1][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i2 = b3FloatSpan(in simLanes[2][0].invInertiaWorld.cx.X);
            ReadOnlySpan<float> i3 = b3FloatSpan(in simLanes[3][0].invInertiaWorld.cx.X);

            B3SymMatrix3W4 m = default;
            Vector128<float> unused = default;
            b3TransposeW4(b3LoadW4(in i0[0]), b3LoadW4(in i1[0]), b3LoadW4(in i2[0]), b3LoadW4(in i3[0]), ref m.cxx, ref m.cxy, ref m.cxz, ref unused);
            b3TransposeW4(b3LoadW4(in i0[4]), b3LoadW4(in i1[4]), b3LoadW4(in i2[4]), b3LoadW4(in i3[4]), ref m.cyy, ref m.cyz, ref unused, ref unused);
            m.czz = b3SetW4(i0[8], i1[8], i2[8], i3[8]);
            return m;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SymMatrix3W4 b3AddSymW(B3SymMatrix3W4 a, B3SymMatrix3W4 b)
        {
            return new B3SymMatrix3W4
            {
                cxx = b3AddW4(a.cxx, b.cxx),
                cxy = b3AddW4(a.cxy, b.cxy),
                cxz = b3AddW4(a.cxz, b.cxz),
                cyy = b3AddW4(a.cyy, b.cyy),
                cyz = b3AddW4(a.cyz, b.cyz),
                czz = b3AddW4(a.czz, b.czz),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SymMatrix3W4 b3InvertSymW(B3SymMatrix3W4 m)
        {
            Vector128<float> cxx = b3SubW4(b3MulW4(m.cyy, m.czz), b3MulW4(m.cyz, m.cyz));
            Vector128<float> cxy = b3SubW4(b3MulW4(m.cxz, m.cyz), b3MulW4(m.cxy, m.czz));
            Vector128<float> cxz = b3SubW4(b3MulW4(m.cxy, m.cyz), b3MulW4(m.cxz, m.cyy));
            Vector128<float> cyy = b3SubW4(b3MulW4(m.cxx, m.czz), b3MulW4(m.cxz, m.cxz));
            Vector128<float> cyz = b3SubW4(b3MulW4(m.cxy, m.cxz), b3MulW4(m.cxx, m.cyz));
            Vector128<float> czz = b3SubW4(b3MulW4(m.cxx, m.cyy), b3MulW4(m.cxy, m.cxy));

            Vector128<float> det = b3AddW4(b3MulW4(m.cxx, cxx), b3AddW4(b3MulW4(m.cxy, cxy), b3MulW4(m.cxz, cxz)));
            Vector128<float> valid = b3GreaterThanW4(b3AbsW4(det), b3SplatW4(1000.0f * FLT_MIN));
            Vector128<float> invDet = b3BlendW4(b3ZeroW4(), b3DivW4(b3SplatW4(1.0f), det), valid);

            return new B3SymMatrix3W4
            {
                cxx = b3MulW4(invDet, cxx),
                cxy = b3MulW4(invDet, cxy),
                cxz = b3MulW4(invDet, cxz),
                cyy = b3MulW4(invDet, cyy),
                cyz = b3MulW4(invDet, cyz),
                czz = b3MulW4(invDet, czz),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3PerpW(B3Vec3W4 a)
        {
            Vector128<float> zero = b3ZeroW4();
            Vector128<float> half = b3SplatW4(0.5f);
            Vector128<float> mask = b3OrW4(b3LessThanW4(a.X, b3NegW4(half)), b3GreaterThanW4(a.X, half));

            B3Vec3W4 p = default;
            p.X = b3BlendW4(zero, a.Y, mask);
            p.Y = b3BlendW4(a.Z, b3NegW4(a.X), mask);
            p.Z = b3BlendW4(b3NegW4(a.Y), zero, mask);

            Vector128<float> lengthSquared = b3DotW4(p, p);
            Vector128<float> valid = b3GreaterThanW4(lengthSquared, b3SplatW4(1000.0f * FLT_MIN));
            Vector128<float> s = b3BlendW4(zero, b3DivW4(b3SplatW4(1.0f), b3SqrtW4(lengthSquared)), valid);
            return b3MulSVW4(s, p);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3IntsToFloatW(ReadOnlySpan<int> v)
        {
            return b3SetW4(v[0], v[1], v[2], v[3]);
        }

        /// <summary>
        /// Get the contiguous manifold array that trails the constraint.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<B3ContactManifoldW4> b3GetManifoldsW(ref readonly B3ContactConstraintW4 c)
        {
            return c.manifolds.AsSpan();
        }

        /// <summary>
        /// fixedManifoldCount is 1 to indicate a convex contact with one manifold.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW4 b3GetConstraintW(B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts, int index,
            int fixedManifoldCount)
        {
            return ref ((B3ContactConstraintW4[])@base.constraints)[@base.start + index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW4 b3NextConstraintW(ref B3ContactConstraintW4 c, int manifoldCount)
        {
            // The loops advance after the last constraint as well, so this may point to the end of the array.
            return ref Unsafe.Add(ref c, 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<float> b3GatherRecycleW(ReadOnlySpan<B3RecycleLane> lanes, ReadOnlySpan<float> first)
        {
            ref float p = ref MemoryMarshal.GetReference(first);
            int stride = Unsafe.SizeOf<B3RecycleLane>() / sizeof(float);
            return b3SetW4(p, Unsafe.Add(ref p, stride), Unsafe.Add(ref p, 2 * stride), Unsafe.Add(ref p, 3 * stride));
        }

        /// <summary>
        /// m * a with the same operation order as b3MulMV
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulFullMVW(B3Matrix3W4 m, B3Vec3W4 a)
        {
            B3Vec3W4 b = new B3Vec3W4
            {
                X = b3AddW4(b3AddW4(b3MulW4(m.cx.X, a.X), b3MulW4(m.cy.X, a.Y)), b3MulW4(m.cz.X, a.Z)),
                Y = b3AddW4(b3AddW4(b3MulW4(m.cx.Y, a.X), b3MulW4(m.cy.Y, a.Y)), b3MulW4(m.cz.Y, a.Z)),
                Z = b3AddW4(b3AddW4(b3MulW4(m.cx.Z, a.X), b3MulW4(m.cy.Z, a.Y)), b3MulW4(m.cz.Z, a.Z)),
            };
            return b;
        }

        /// <summary>
        /// Contact constraint data is stored in a heterogious stream. Constraints followed by an array of constraint manifolds.
        /// [c1 m11 m12 c2 m21 c3 m31 m32 m33 ... ]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3PrepareConstraintW(ref B3ContactConstraintW4 c, Span<B3Contact> contacts, int manifoldCount,
            B3StepContext context, Vector128<float> warmStartScale)
        {
            B3BodySim[] sims = context.sims;
            ReadOnlySpan<B3BodySim> staticSims = context.staticSims;
            Span<B3BodyState> states = context.states;
            B3Body[] bodies = context.world.bodies.data;

            Vector128<float> zeroW = b3ZeroW4();
            Vector128<float> oneW = b3SplatW4(1.0f);
            Vector128<float> twoW = b3SplatW4(2.0f);
            Vector128<float> invTau = b3SplatW4(1.0f / B3_SPECULATIVE_DISTANCE);
            Vector128<float> minFrictionWeight = b3SplatW4(B3_MIN_FRICTION_WEIGHT);
            Vector128<float> minDet = b3SplatW4(1000.0f * FLT_MIN);
            Vector128<float> separationLimit = b3SplatW4(B3_TOI_RIGID_SEPARATION_LIMIT);

            B3FixedArray4<B3Contact> contactLanes = default;
            B3FixedArray4<B3Slice<B3BodySim>> simLanesA = default;
            B3FixedArray4<B3Slice<B3BodySim>> simLanesB = default;
            B3FixedArray4<int> manifoldCounts = default;
            int hitEventLanes = 0;
            B3FixedArray4<float> separationFloors = default;
            int maxManifoldCount = 0;

            B3FixedArray4<B3RecycleLane> recycleLanes = default;
            B3FixedArray4<int> recycledLanes = default;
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

            B3Matrix3W4 recycleMatrixA = default;
            B3Matrix3W4 recycleMatrixB = default;
            B3Vec3W4 recycleDC = default;
            Vector128<float> recycledMask = default;
            if (anyRecycled != 0)
            {
                ReadOnlySpan<B3RecycleLane> r = recycleLanes;
                recycleMatrixA.cx = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cx.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cx.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cx.Z)),
                };
                recycleMatrixA.cy = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cy.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cy.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cy.Z)),
                };
                recycleMatrixA.cz = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cz.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cz.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixA.cz.Z)),
                };
                recycleMatrixB.cx = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cx.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cx.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cx.Z)),
                };
                recycleMatrixB.cy = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cy.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cy.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cy.Z)),
                };
                recycleMatrixB.cz = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cz.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cz.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].matrixB.cz.Z)),
                };
                recycleDC = new B3Vec3W4
                {
                    X = b3GatherRecycleW(r, b3FloatSpan(in r[0].dc.X)),
                    Y = b3GatherRecycleW(r, b3FloatSpan(in r[0].dc.Y)),
                    Z = b3GatherRecycleW(r, b3FloatSpan(in r[0].dc.Z)),
                };
                recycledMask = b3GreaterThanW4(b3IntsToFloatW(recycledLanes), b3ZeroW4());
            }
            else
            {
                recycleMatrixA = new B3Matrix3W4();
                recycleMatrixB = new B3Matrix3W4();
                recycleDC = new B3Vec3W4();
                recycledMask = b3ZeroW4();
            }

            Vector128<float> separationFloor = b3SetW4(separationFloors[0], separationFloors[1], separationFloors[2], separationFloors[3]);

            B3_VALIDATE(maxManifoldCount == manifoldCount);
            c.manifoldCount = manifoldCount;

            Vector128<float> mA = default;
            Vector128<float> mB = default;
            mA = b3SetW4(simLanesA[0][0].invMass, simLanesA[1][0].invMass, simLanesA[2][0].invMass, simLanesA[3][0].invMass);
            mB = b3SetW4(simLanesB[0][0].invMass, simLanesB[1][0].invMass, simLanesB[2][0].invMass, simLanesB[3][0].invMass);
            B3SymMatrix3W4 iA = b3GatherInvInertiaW(simLanesA);
            B3SymMatrix3W4 iB = b3GatherInvInertiaW(simLanesB);
            c.invMassA = mA;
            c.invMassB = mB;
            c.invIA = iA;
            c.invIB = iB;

            B3Vec3W4 tangentVelocity = default;
            c.friction = b3SetW4(contactLanes[0].friction, contactLanes[1].friction, contactLanes[2].friction, contactLanes[3].friction);
            c.rollingResistance = b3SetW4(contactLanes[0].rollingResistance, contactLanes[1].rollingResistance, contactLanes[2].rollingResistance, contactLanes[3].rollingResistance);
            c.restitution = b3SetW4(contactLanes[0].restitution, contactLanes[1].restitution, contactLanes[2].restitution, contactLanes[3].restitution);
            tangentVelocity.X = b3SetW4(contactLanes[0].tangentVelocity.X, contactLanes[1].tangentVelocity.X, contactLanes[2].tangentVelocity.X, contactLanes[3].tangentVelocity.X);
            tangentVelocity.Y = b3SetW4(contactLanes[0].tangentVelocity.Y, contactLanes[1].tangentVelocity.Y, contactLanes[2].tangentVelocity.Y, contactLanes[3].tangentVelocity.Y);
            tangentVelocity.Z = b3SetW4(contactLanes[0].tangentVelocity.Z, contactLanes[1].tangentVelocity.Z, contactLanes[2].tangentVelocity.Z, contactLanes[3].tangentVelocity.Z);

            B3SymMatrix3W4 invIAB = b3AddSymW(iA, iB);
            if (b3AllZeroW4(c.rollingResistance) == false)
            {
                c.rollingMass = b3InvertSymW(invIAB);
            }
            else
            {
                c.rollingMass = new B3SymMatrix3W4
                {
                    cxx = zeroW,
                    cxy = zeroW,
                    cxz = zeroW,
                    cyy = zeroW,
                    cyz = zeroW,
                    czz = zeroW,
                };
            }

            Vector128<float> rollingResistanceMask = b3GreaterThanW4(c.rollingResistance, zeroW);

            Span<B3ContactManifoldW4> manifolds = b3GetManifoldsW(ref c);
            for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
            {
                ref B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];

                B3FixedArray4<B3Slice<B3Manifold>> manifoldLanes = default;
                B3FixedArray4<int> activeLanes = default;
                B3FixedArray4<int> pointCounts = default;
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
                cm.rollingMask = b3AndW4(rollingResistanceMask, b3GreaterThanW4(b3IntsToFloatW(activeLanes), zeroW));

                B3Vec3W4 normal = default;
                B3Vec3W4 frictionImpulse = default;
                B3Vec3W4 rollingImpulse = default;
                Vector128<float> twistImpulse = default;
                {
                    ReadOnlySpan<float> m0 = b3FloatSpan(in manifoldLanes[0][0].normal.X);
                    ReadOnlySpan<float> m1 = b3FloatSpan(in manifoldLanes[1][0].normal.X);
                    ReadOnlySpan<float> m2 = b3FloatSpan(in manifoldLanes[2][0].normal.X);
                    ReadOnlySpan<float> m3 = b3FloatSpan(in manifoldLanes[3][0].normal.X);
                    b3TransposeW4(b3LoadW4(in m0[0]), b3LoadW4(in m1[0]), b3LoadW4(in m2[0]), b3LoadW4(in m3[0]), ref normal.X, ref normal.Y, ref normal.Z, ref twistImpulse);
                    b3TransposeW4(b3LoadW4(in m0[4]), b3LoadW4(in m1[4]), b3LoadW4(in m2[4]), b3LoadW4(in m3[4]), ref frictionImpulse.X, ref frictionImpulse.Y, ref frictionImpulse.Z, ref rollingImpulse.X);
                    rollingImpulse.Y = b3SetW4(m0[8], m1[8], m2[8], m3[8]);
                    rollingImpulse.Z = b3SetW4(m0[9], m1[9], m2[9], m3[9]);
                }

                B3Vec3W4 tangent1 = b3PerpW(normal);
                B3Vec3W4 tangent2 = b3CrossW4(tangent1, normal);
                cm.normal = normal;
                cm.tangent1 = tangent1;
                cm.tangent2 = tangent2;
                cm.tangentVelocity1 = b3DotW4(tangentVelocity, tangent1);
                cm.tangentVelocity2 = b3DotW4(tangentVelocity, tangent2);

                cm.twistImpulse = b3MulW4(warmStartScale, twistImpulse);
                cm.rollingImpulse.X = b3BlendW4(zeroW, b3MulW4(warmStartScale, rollingImpulse.X), cm.rollingMask);
                cm.rollingImpulse.Y = b3BlendW4(zeroW, b3MulW4(warmStartScale, rollingImpulse.Y), cm.rollingMask);
                cm.rollingImpulse.Z = b3BlendW4(zeroW, b3MulW4(warmStartScale, rollingImpulse.Z), cm.rollingMask);
                cm.frictionImpulse.x = b3MulW4(warmStartScale, b3DotW4(frictionImpulse, tangent1));
                cm.frictionImpulse.y = b3MulW4(warmStartScale, b3DotW4(frictionImpulse, tangent2));

                Vector128<float> pointCountW = b3IntsToFloatW(pointCounts);

                B3Vec3W4 centerA = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };
                B3Vec3W4 centerB = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };
                Vector128<float> totalFrictionWeight = zeroW;

                for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                {
                    ref B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];
                    Vector128<float> pointMask = b3GreaterThanW4(pointCountW, b3SplatW4(pointIndex));

                    ReadOnlySpan<float> p0 = b3AsFloats(in manifoldLanes[0][0].points[pointIndex]);
                    ReadOnlySpan<float> p1 = b3AsFloats(in manifoldLanes[1][0].points[pointIndex]);
                    ReadOnlySpan<float> p2 = b3AsFloats(in manifoldLanes[2][0].points[pointIndex]);
                    ReadOnlySpan<float> p3 = b3AsFloats(in manifoldLanes[3][0].points[pointIndex]);

                    B3Vec3W4 rA = default;
                    B3Vec3W4 rB = default;
                    Vector128<float> separation = default;
                    Vector128<float> normalImpulse = default;
                    b3TransposeW4(b3LoadW4(in p0[0]), b3LoadW4(in p1[0]), b3LoadW4(in p2[0]), b3LoadW4(in p3[0]), ref rA.X, ref rA.Y, ref rA.Z, ref rB.X);
                    b3TransposeW4(b3LoadW4(in p0[4]), b3LoadW4(in p1[4]), b3LoadW4(in p2[4]), b3LoadW4(in p3[4]), ref rB.Y, ref rB.Z, ref separation, ref normalImpulse);

                    if (anyRecycled != 0)
                    {
                        // Recycled contact: keep anchors but update separation, same as sub-stepping.
                        // Same math and operation order as b3UpdateRecycledManifolds.
                        ulong baseOffset = 10;
                        Vector128<float> baseSeparation = b3SetW4(p0[(int)baseOffset], p1[(int)baseOffset], p2[(int)baseOffset], p3[(int)baseOffset]);
                        B3Vec3W4 qA = b3MulFullMVW(recycleMatrixA, rA);
                        B3Vec3W4 qB = b3MulFullMVW(recycleMatrixB, rB);
                        B3Vec3W4 dp = new B3Vec3W4
                        {
                            X = b3AddW4(recycleDC.X, b3SubW4(qB.X, qA.X)),
                            Y = b3AddW4(recycleDC.Y, b3SubW4(qB.Y, qA.Y)),
                            Z = b3AddW4(recycleDC.Z, b3SubW4(qB.Z, qA.Z)),
                        };
                        Vector128<float> dot = b3AddW4(b3AddW4(b3MulW4(dp.X, normal.X), b3MulW4(dp.Y, normal.Y)), b3MulW4(dp.Z, normal.Z));
                        Vector128<float> recycledSeparation = b3AddW4(baseSeparation, dot);
                        separation = b3BlendW4(separation, recycledSeparation, recycledMask);

                        // Write back for users and debug draw
                        B3FixedArray4<float> separations = default;
                        b3StoreW4(ref separations[0], recycledSeparation);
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

                    rA.X = b3BlendW4(zeroW, rA.X, pointMask);
                    rA.Y = b3BlendW4(zeroW, rA.Y, pointMask);
                    rA.Z = b3BlendW4(zeroW, rA.Z, pointMask);
                    rB.X = b3BlendW4(zeroW, rB.X, pointMask);
                    rB.Y = b3BlendW4(zeroW, rB.Y, pointMask);
                    rB.Z = b3BlendW4(zeroW, rB.Z, pointMask);
                    separation = b3BlendW4(zeroW, separation, pointMask);
                    normalImpulse = b3BlendW4(zeroW, normalImpulse, pointMask);

                    // C0 friction center decay. Needed to prevent spinning top drift (GyroscopicPrecession sample).
                    // See details in b3PrepareContacts_Mesh. This code should stay in sync.
                    Vector128<float> weight = b3MinW4(b3MaxW4(b3SubW4(twoW, b3MulW4(separation, invTau)), minFrictionWeight), oneW);
                    weight = b3BlendW4(zeroW, weight, pointMask);
                    centerA = b3MulAddSVW4(centerA, weight, rA);
                    centerB = b3MulAddSVW4(centerB, weight, rB);
                    totalFrictionWeight = b3AddW4(totalFrictionWeight, weight);

                    cp.anchorAs = rA;
                    cp.anchorBs = rB;
                    Vector128<float> liftMask = b3GreaterThanW4(separation, separationLimit);
                    Vector128<float> lifted = b3BlendW4(separation, b3MaxW4(separation, separationFloor), liftMask);
                    cp.baseSeparations = b3SubW4(lifted, b3DotW4(b3SubVW4(rB, rA), normal));
                    cp.normalImpulses = b3MulW4(warmStartScale, normalImpulse);
                    cp.totalNormalImpulses = zeroW;
                    cp.relativeVelocities = zeroW;
                    cp.restitutionImpulses = zeroW;

                    B3Vec3W4 rnA = b3CrossW4(rA, normal);
                    B3Vec3W4 rnB = b3CrossW4(rB, normal);
                    Vector128<float> kNormal = b3AddW4(mA, mB);
                    kNormal = b3AddW4(kNormal, b3DotW4(rnA, b3MulMVW(iA, rnA)));
                    kNormal = b3AddW4(kNormal, b3DotW4(rnB, b3MulMVW(iB, rnB)));
                    Vector128<float> valid = b3AndW4(b3GreaterThanW4(kNormal, zeroW), pointMask);
                    cp.normalMasses = b3BlendW4(zeroW, b3DivW4(oneW, kNormal), valid);
                }

                Vector128<float> frictionValid = b3GreaterThanW4(totalFrictionWeight, zeroW);
                Vector128<float> invWeight = b3BlendW4(zeroW, b3DivW4(oneW, totalFrictionWeight), frictionValid);
                centerA = b3MulSVW4(invWeight, centerA);
                centerB = b3MulSVW4(invWeight, centerB);
                cm.centerA = centerA;
                cm.centerB = centerB;

                for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                {
                    ref B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];
                    Vector128<float> pointMask = b3GreaterThanW4(pointCountW, b3SplatW4(pointIndex));
                    B3Vec3W4 d = b3SubVW4(cp.anchorAs, centerA);
                    cp.leverArms = b3BlendW4(zeroW, b3SqrtW4(b3DotW4(d, d)), pointMask);
                }

                {
                    B3Vec3W4 rtA1 = b3CrossW4(centerA, tangent1);
                    B3Vec3W4 rtA2 = b3CrossW4(centerA, tangent2);
                    B3Vec3W4 rtB1 = b3CrossW4(centerB, tangent1);
                    B3Vec3W4 rtB2 = b3CrossW4(centerB, tangent2);
                    B3Vec3W4 iArtA1 = b3MulMVW(iA, rtA1);
                    B3Vec3W4 iArtA2 = b3MulMVW(iA, rtA2);
                    B3Vec3W4 iBrtB1 = b3MulMVW(iB, rtB1);
                    B3Vec3W4 iBrtB2 = b3MulMVW(iB, rtB2);

                    Vector128<float> kxx = b3AddW4(b3AddW4(b3AddW4(mA, mB), b3DotW4(rtA1, iArtA1)), b3DotW4(rtB1, iBrtB1));
                    Vector128<float> kyy = b3AddW4(b3AddW4(b3AddW4(mA, mB), b3DotW4(rtA2, iArtA2)), b3DotW4(rtB2, iBrtB2));
                    Vector128<float> kxy = b3AddW4(b3DotW4(rtA1, iArtA2), b3DotW4(rtB1, iBrtB2));

                    Vector128<float> det = b3SubW4(b3MulW4(kxx, kyy), b3MulW4(kxy, kxy));
                    Vector128<float> valid = b3AndW4(b3GreaterThanW4(b3AbsW4(det), minDet), frictionValid);
                    Vector128<float> invDet = b3BlendW4(zeroW, b3DivW4(oneW, det), valid);
                    cm.tangentMass.cxx = b3MulW4(invDet, kyy);
                    cm.tangentMass.cxy = b3NegW4(b3MulW4(invDet, kxy));
                    cm.tangentMass.cyy = b3MulW4(invDet, kxx);
                }

                {
                    Vector128<float> kTwist = b3DotW4(normal, b3MulMVW(invIAB, normal));
                    cm.twistMass = b3BlendW4(zeroW, b3DivW4(oneW, kTwist), b3GreaterThanW4(kTwist, zeroW));
                }
            }

            // Only sample contact point normal velocity if needed.
            bool haveRestitution = b3AnyTrueW4(b3GreaterThanW4(c.restitution, zeroW));
            if (hitEventLanes != 0 || haveRestitution)
            {
                B3BodyStateW4 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW4 bB = b3GatherBodies(states, c.indexB);

                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];

                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];

                        B3Vec3W4 vrA = b3AddVW4(bA.v, b3CrossW4(bA.w, cp.anchorAs));
                        B3Vec3W4 vrB = b3AddVW4(bB.v, b3CrossW4(bB.w, cp.anchorBs));
                        Vector128<float> vn = b3DotW4(cm.normal, b3SubVW4(vrB, vrA));
                        cp.relativeVelocities = vn;

                        if (hitEventLanes != 0)
                        {
                            B3FixedArray4<float> normalVelocities = default;
                            b3StoreW4(ref normalVelocities[0], vn);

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

        public static void b3PrepareContacts_ConvexW4(B3SolverBlock block, B3StepContext context)
        {
            B3World world = context.world;
            Span<B3WidePrepareSpan> spans = context.widePrepareSpans;
            B3WideConstraints wideBase = context.wideConstraints;
            Vector128<float> warmStartScale = world.enableWarmStarting ? b3SplatW4(1.0f) : b3ZeroW4();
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
                    ref B3ContactConstraintW4 c = ref b3GetConstraintW(wideBase, default, wideIndex, 1);
                    c.manifolds = new B3Slice<B3ContactManifoldW4>((B3ContactManifoldW4[])wideBase.manifolds, wideIndex);
                    int localWideIndex = wideIndex - colorWideStart;

                    B3FixedArray4<B3Contact> contacts = default;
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

        public static void b3PrepareContacts_MeshWideW4(B3SolverBlock block, B3StepContext context)
        {
            B3World world = context.world;
            Span<B3MeshPrepareSpan> spans = context.meshPrepareSpans;
            B3WideConstraints wideBase = context.wideMeshConstraints;
            ReadOnlySpan<int> manifoldStarts = context.wideMeshManifoldStarts;
            Vector128<float> warmStartScale = world.enableWarmStarting ? b3SplatW4(1.0f) : b3ZeroW4();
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
                    ref B3ContactConstraintW4 c = ref b3GetConstraintW(wideBase, manifoldStarts, wideIndex, 0);
                    c.manifolds = new B3Slice<B3ContactManifoldW4>((B3ContactManifoldW4[])wideBase.manifolds, manifoldStarts[wideIndex]);
                    int localWideIndex = wideIndex - colorWideStart;

                    B3FixedArray4<B3Contact> contacts = default;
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
            Vector128<float> zeroW = b3ZeroW4();

            ref B3ContactConstraintW4 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                bool anyRolling = b3AllZeroW4(c.rollingResistance) == false;

                B3Vec3W4 linearImpulse = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };
                B3Vec3W4 angularImpulseA = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };
                B3Vec3W4 angularImpulseB = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };

                ReadOnlySpan<B3ContactManifoldW4> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref readonly B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];

                    Vector128<float> totalNormalImpulse = zeroW;
                    B3Vec3W4 momentA = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };
                    B3Vec3W4 momentB = new B3Vec3W4 { X = zeroW, Y = zeroW, Z = zeroW };

                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref readonly B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];
                        Vector128<float> normalImpulse = cp.normalImpulses;
                        totalNormalImpulse = b3AddW4(totalNormalImpulse, normalImpulse);
                        momentA = b3MulAddSVW4(momentA, normalImpulse, cp.anchorAs);
                        momentB = b3MulAddSVW4(momentB, normalImpulse, cp.anchorBs);
                    }

                    B3Vec3W4 normal = cm.normal;
                    B3Vec3W4 frictionImpulse = b3MulSVW4(cm.frictionImpulse.x, cm.tangent1);
                    frictionImpulse = b3MulAddSVW4(frictionImpulse, cm.frictionImpulse.y, cm.tangent2);

                    B3Vec3W4 linear = b3MulAddSVW4(frictionImpulse, totalNormalImpulse, normal);

                    B3Vec3W4 twistImpulse = b3MulSVW4(cm.twistImpulse, normal);
                    B3Vec3W4 angularA = b3AddVW4(b3AddVW4(b3CrossW4(momentA, normal), b3CrossW4(cm.centerA, frictionImpulse)), twistImpulse);
                    B3Vec3W4 angularB = b3AddVW4(b3AddVW4(b3CrossW4(momentB, normal), b3CrossW4(cm.centerB, frictionImpulse)), twistImpulse);

                    if (anyRolling)
                    {
                        angularA = b3AddVW4(angularA, cm.rollingImpulse);
                        angularB = b3AddVW4(angularB, cm.rollingImpulse);
                    }

                    linearImpulse = b3AddVW4(linearImpulse, linear);
                    angularImpulseA = b3AddVW4(angularImpulseA, angularA);
                    angularImpulseB = b3AddVW4(angularImpulseB, angularB);
                }

                B3BodyStateW4 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW4 bB = b3GatherBodies(states, c.indexB);

                bA.w = b3MulSubMVW(bA.w, c.invIA, angularImpulseA);
                bA.v = b3MulSubSVW4(bA.v, c.invMassA, linearImpulse);
                bB.w = b3MulAddMVW(bB.w, c.invIB, angularImpulseB);
                bB.v = b3MulAddSVW4(bB.v, c.invMassB, linearImpulse);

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
            Vector128<float> inv_h = b3SplatW4(context.inv_h);
            Vector128<float> contactSpeed = b3SplatW4(-context.world.contactSpeed);
            Vector128<float> oneW = b3SplatW4(1.0f);
            Vector128<float> zeroW = b3ZeroW4();

            // Stiffer for static contacts to avoid bodies getting pushed through the ground. Selected per
            // lane from the null body index instead of stored per constraint.
            Vector128<float> dynamicBiasRate = b3SplatW4(context.contactSoftness.massScale * context.contactSoftness.biasRate);
            Vector128<float> dynamicMassScale = b3SplatW4(context.contactSoftness.massScale);
            Vector128<float> dynamicImpulseScale = b3SplatW4(context.contactSoftness.impulseScale);
            Vector128<float> staticBiasRate = b3SplatW4(context.staticSoftness.massScale * context.staticSoftness.biasRate);
            Vector128<float> staticMassScale = b3SplatW4(context.staticSoftness.massScale);
            Vector128<float> staticImpulseScale = b3SplatW4(context.staticSoftness.impulseScale);

            ref B3ContactConstraintW4 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                B3BodyStateW4 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW4 bB = b3GatherBodies(states, c.indexB);

                Vector128<float> softMask = b3SoftMaskW4(in c.indexA[0], in c.indexB[0]);
                Vector128<float> biasRate = b3BlendW4(dynamicBiasRate, staticBiasRate, softMask);
                Vector128<float> massScale = b3BlendW4(dynamicMassScale, staticMassScale, softMask);
                Vector128<float> impulseScale = b3BlendW4(dynamicImpulseScale, staticImpulseScale, softMask);

                B3Vec3W4 dp = b3SubVW4(bB.dp, bA.dp);
                Vector128<float> invMass = b3AddW4(c.invMassA, c.invMassB);

                Span<B3ContactManifoldW4> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];

                    // Convert to normals to local space to reduce transform math.
                    // Read the normal rather than put on stack to avoid register spills.
                    Vector128<float> normalSeparation = b3DotW4(cm.normal, dp);
                    B3Vec3W4 normalA = b3InvRotateVectorW(bA.dq, cm.normal);
                    B3Vec3W4 normalB = b3InvRotateVectorW(bB.dq, cm.normal);

                    Vector128<float> linearNormalVelocity = b3DotW4(cm.normal, b3SubVW4(bB.v, bA.v));
                    Vector128<float> manifoldImpulse = zeroW;

                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];

                        // Fixed anchor points for applying impulses
                        B3Vec3W4 rA = cp.anchorAs;
                        B3Vec3W4 rB = cp.anchorBs;

                        Vector128<float> s = b3AddW4(b3AddW4(normalSeparation, b3SubW4(b3DotW4(normalB, rB), b3DotW4(normalA, rA))), cp.baseSeparations);

                        // Apply speculative bias if separation is greater than zero, otherwise apply soft constraint bias
                        Vector128<float> separated = b3GreaterThanW4(s, zeroW);

                        // Speculative bias - positive
                        Vector128<float> specBias = b3MulW4(s, inv_h);

                        // Overlap bias - negative
                        Vector128<float> overlapBias = b3MaxW4(b3MulW4(biasRate, s), contactSpeed);
                        Vector128<float> velocityBias = b3BlendW4(overlapBias, specBias, separated);

                        Vector128<float> pointMassScale = b3BlendW4(massScale, oneW, separated);
                        Vector128<float> pointImpulseScale = b3BlendW4(impulseScale, zeroW, separated);

                        B3Vec3W4 uA = b3CrossW4(rA, cm.normal);
                        B3Vec3W4 uB = b3CrossW4(rB, cm.normal);
                        B3Vec3W4 gA = b3MulMVW(c.invIA, uA);
                        B3Vec3W4 gB = b3MulMVW(c.invIB, uB);

                        Vector128<float> vn = b3AddW4(linearNormalVelocity, b3SubW4(b3DotW4(uB, bB.w), b3DotW4(uA, bA.w)));

                        Vector128<float> negImpulse = b3AddW4(b3MulW4(cp.normalMasses, b3AddW4(b3MulW4(pointMassScale, vn), velocityBias)), b3MulW4(pointImpulseScale, cp.normalImpulses));
                        Vector128<float> impulse = b3MaxW4(b3NegW4(negImpulse), b3NegW4(cp.normalImpulses));
                        cp.normalImpulses = b3AddW4(cp.normalImpulses, impulse);

                        linearNormalVelocity = b3MulAddW4(linearNormalVelocity, invMass, impulse);
                        manifoldImpulse = b3AddW4(manifoldImpulse, impulse);
                        bA.w = b3MulSubSVW4(bA.w, impulse, gA);
                        bB.w = b3MulAddSVW4(bB.w, impulse, gB);
                    }

                    B3Vec3W4 P = b3MulSVW4(manifoldImpulse, cm.normal);
                    bA.v = b3MulSubSVW4(bA.v, c.invMassA, P);
                    bB.v = b3MulAddSVW4(bB.v, c.invMassB, P);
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
            Vector128<float> inv_h = b3SplatW4(context.inv_h);
            Vector128<float> oneW = b3SplatW4(1.0f);
            Vector128<float> zeroW = b3ZeroW4();
            Vector128<float> epsilonW = b3SplatW4(FLT_EPSILON);

            ref B3ContactConstraintW4 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                B3BodyStateW4 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW4 bB = b3GatherBodies(states, c.indexB);

                bool anyRolling = b3AllZeroW4(c.rollingResistance) == false;
                B3Vec3W4 dp = b3SubVW4(bB.dp, bA.dp);
                Vector128<float> invMass = b3AddW4(c.invMassA, c.invMassB);

                Span<B3ContactManifoldW4> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];

                    // Read the normal rather than put on stack to avoid register spills.
                    Vector128<float> normalSeparation = b3DotW4(cm.normal, dp);
                    B3Vec3W4 normalA = b3InvRotateVectorW(bA.dq, cm.normal);
                    B3Vec3W4 normalB = b3InvRotateVectorW(bB.dq, cm.normal);

                    B3Vec3W4 dv = b3SubVW4(bB.v, bA.v);
                    Vector128<float> linearNormalVelocity = b3DotW4(cm.normal, dv);
                    Vector128<float> linearTangentVelocity1 = b3SubW4(b3DotW4(cm.tangent1, dv), cm.tangentVelocity1);
                    Vector128<float> linearTangentVelocity2 = b3SubW4(b3DotW4(cm.tangent2, dv), cm.tangentVelocity2);
                    Vector128<float> manifoldImpulse = zeroW;

                    Vector128<float> totalNormalImpulse = zeroW;
                    Vector128<float> totalTwistLimit = zeroW;

                    // Normal contraints
                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];

                        // Fixed anchor points for applying impulses
                        B3Vec3W4 rA = cp.anchorAs;
                        B3Vec3W4 rB = cp.anchorBs;

                        Vector128<float> s = b3AddW4(b3AddW4(normalSeparation, b3SubW4(b3DotW4(normalB, rB), b3DotW4(normalA, rA))), cp.baseSeparations);

                        // Speculative bias, positive if separated and zero if overlapped
                        Vector128<float> velocityBias = b3MaxW4(zeroW, b3MulW4(s, inv_h));

                        B3Vec3W4 uA = b3CrossW4(rA, cm.normal);
                        B3Vec3W4 uB = b3CrossW4(rB, cm.normal);
                        B3Vec3W4 gA = b3MulMVW(c.invIA, uA);
                        B3Vec3W4 gB = b3MulMVW(c.invIB, uB);

                        Vector128<float> vn = b3AddW4(linearNormalVelocity, b3SubW4(b3DotW4(uB, bB.w), b3DotW4(uA, bA.w)));

                        Vector128<float> negImpulse = b3MulW4(cp.normalMasses, b3AddW4(vn, velocityBias));
                        Vector128<float> impulse = b3MaxW4(b3NegW4(negImpulse), b3NegW4(cp.normalImpulses));
                        Vector128<float> newImpulse = b3AddW4(cp.normalImpulses, impulse);
                        cp.normalImpulses = newImpulse;
                        cp.totalNormalImpulses = b3AddW4(cp.totalNormalImpulses, newImpulse);
                        totalNormalImpulse = b3AddW4(totalNormalImpulse, newImpulse);
                        totalTwistLimit = b3AddW4(totalTwistLimit, b3MulW4(cp.leverArms, newImpulse));

                        linearNormalVelocity = b3MulAddW4(linearNormalVelocity, invMass, impulse);
                        manifoldImpulse = b3AddW4(manifoldImpulse, impulse);
                        bA.w = b3MulSubSVW4(bA.w, impulse, gA);
                        bB.w = b3MulAddSVW4(bB.w, impulse, gB);
                    }

                    // Rolling resistance. After normal constraints because it uses the normal impulse.
                    if (anyRolling)
                    {
                        // flip A/B order to negate
                        B3Vec3W4 deltaImpulse = b3MulMVW(c.rollingMass, b3SubVW4(bA.w, bB.w));
                        B3Vec3W4 oldImpulse = cm.rollingImpulse;
                        cm.rollingImpulse = b3AddVW4(oldImpulse, deltaImpulse);

                        Vector128<float> maxImpulse = b3MulW4(c.rollingResistance, totalNormalImpulse);
                        Vector128<float> lengthSquared = b3DotW4(cm.rollingImpulse, cm.rollingImpulse);

                        // if ( magSqr > maxLambda * maxLambda + FLT_EPSILON )
                        //{
                        //	c->rollingImpulse *= maxLambda / sqrtf( magSqr );
                        // }

                        Vector128<float> mask = b3GreaterThanW4(lengthSquared, b3MulAddW4(epsilonW, maxImpulse, maxImpulse));

                        // No approximate _mm_rsqrt_ps here to maintain cross-platform determinism
                        Vector128<float> normalize = b3DivW4(maxImpulse, b3AddW4(b3SqrtW4(lengthSquared), epsilonW));
                        Vector128<float> scale = b3BlendW4(oneW, normalize, mask);

                        // Blend the result to ensure there are no +/-0 determinism problems, since 0 * -1 == -0.
                        B3Vec3W4 scaledImpulse = b3MulSVW4(scale, cm.rollingImpulse);
                        cm.rollingImpulse.X = b3BlendW4(zeroW, scaledImpulse.X, cm.rollingMask);
                        cm.rollingImpulse.Y = b3BlendW4(zeroW, scaledImpulse.Y, cm.rollingMask);
                        cm.rollingImpulse.Z = b3BlendW4(zeroW, scaledImpulse.Z, cm.rollingMask);

                        deltaImpulse = b3SubVW4(cm.rollingImpulse, oldImpulse);

                        bA.w = b3MulSubMVW(bA.w, c.invIA, deltaImpulse);
                        bB.w = b3MulAddMVW(bB.w, c.invIB, deltaImpulse);
                    }

                    // Central twist friction. Friction goes last to improve stacking stability.
                    {
                        Vector128<float> twistSpeed = b3DotW4(cm.normal, b3SubVW4(bB.w, bA.w));
                        Vector128<float> maxLambda = b3MulW4(c.friction, totalTwistLimit);
                        Vector128<float> oldImpulse = cm.twistImpulse;
                        Vector128<float> impulse = b3NegW4(b3MulW4(cm.twistMass, twistSpeed));
                        impulse = b3MaxW4(b3SubW4(b3NegW4(maxLambda), oldImpulse), b3MinW4(impulse, b3SubW4(maxLambda, oldImpulse)));
                        cm.twistImpulse = b3AddW4(oldImpulse, impulse);

                        bA.w = b3MulSubSVW4(bA.w, impulse, b3MulMVW(c.invIA, cm.normal));
                        bB.w = b3MulAddSVW4(bB.w, impulse, b3MulMVW(c.invIB, cm.normal));
                    }

                    // Central friction. Friction goes last to improve stacking stability.
                    {
                        B3Vec3W4 tangent1 = cm.tangent1;
                        B3Vec3W4 tangent2 = cm.tangent2;

                        // Fixed anchor points for applying impulses
                        B3Vec3W4 rA = cm.centerA;
                        B3Vec3W4 rB = cm.centerB;

                        B3Vec3W4 angularRelativeVelocity = b3SubVW4(b3CrossW4(bB.w, rB), b3CrossW4(bA.w, rA));

                        // Relative tangent velocity at contact
                        B3Vec2W4 vt = new B3Vec2W4
                        {
                            x = b3AddW4(linearTangentVelocity1, b3DotW4(angularRelativeVelocity, tangent1)),
                            y = b3AddW4(linearTangentVelocity2, b3DotW4(angularRelativeVelocity, tangent2)),
                        };

                        // Incremental tangent impulse
                        B3Vec2W4 deltaImpulse = b3MulMV2W(cm.tangentMass, vt);
                        deltaImpulse = new B3Vec2W4 { x = b3NegW4(deltaImpulse.x), y = b3NegW4(deltaImpulse.y) };
                        B3Vec2W4 newImpulse = b3AddV2W(cm.frictionImpulse, deltaImpulse);

                        Vector128<float> maxImpulse = b3MulW4(c.friction, totalNormalImpulse);

                        // Clamp the accumulated impulse
                        Vector128<float> lengthSquared = b3AddW4(b3MulW4(newImpulse.x, newImpulse.x), b3MulW4(newImpulse.y, newImpulse.y));

                        // Max impulse can be zero
                        Vector128<float> mask = b3GreaterThanW4(lengthSquared, b3MulW4(maxImpulse, maxImpulse));

                        // No approximate _mm_rsqrt_ps here to maintain cross-platform determinism. Add epsilon to avoid divide by
                        // zero.
                        Vector128<float> normalize = b3DivW4(maxImpulse, b3AddW4(b3SqrtW4(lengthSquared), epsilonW));
                        Vector128<float> scale = b3BlendW4(oneW, normalize, mask);
                        newImpulse = new B3Vec2W4 { x = b3MulW4(scale, newImpulse.x), y = b3MulW4(scale, newImpulse.y) };

                        deltaImpulse = new B3Vec2W4
                        {
                            x = b3SubW4(newImpulse.x, cm.frictionImpulse.x),
                            y = b3SubW4(newImpulse.y, cm.frictionImpulse.y),
                        };

                        cm.frictionImpulse = newImpulse;

                        // Apply delta impulse
                        B3Vec3W4 P = b3AddVW4(b3MulSVW4(deltaImpulse.x, tangent1), b3MulSVW4(deltaImpulse.y, tangent2));
                        bA.w = b3MulSubMVW(bA.w, c.invIA, b3CrossW4(rA, P));
                        bB.w = b3MulAddMVW(bB.w, c.invIB, b3CrossW4(rB, P));

                        P = b3MulAddSVW4(P, manifoldImpulse, cm.normal);
                        bA.v = b3MulSubSVW4(bA.v, c.invMassA, P);
                        bB.v = b3MulAddSVW4(bB.v, c.invMassB, P);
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
            Vector128<float> inv_h = b3SplatW4(context.inv_h);
            Vector128<float> negRestitutionThreshold = b3SplatW4(-context.world.restitutionThreshold);
            Vector128<float> zeroW = b3ZeroW4();
            bool propagate = context.world.enableRestitutionPropagation;

            ref B3ContactConstraintW4 next = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                ref B3ContactConstraintW4 c = ref next;
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                next = ref b3NextConstraintW(ref c, manifoldCount);

                if (propagate == false && b3AllZeroW4(c.restitution))
                {
                    continue;
                }

                B3BodyStateW4 bA = b3GatherBodies(states, c.indexA);
                B3BodyStateW4 bB = b3GatherBodies(states, c.indexB);

                Vector128<float> restitutionMask = b3GreaterThanW4(c.restitution, zeroW);
                B3Vec3W4 dp = b3SubVW4(bB.dp, bA.dp);

                Span<B3ContactManifoldW4> manifolds = b3GetManifoldsW(ref c);
                for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                {
                    ref B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];

                    Vector128<float> normalSeparation = b3DotW4(cm.normal, dp);
                    B3Vec3W4 normalA = b3InvRotateVectorW(bA.dq, cm.normal);
                    B3Vec3W4 normalB = b3InvRotateVectorW(bB.dq, cm.normal);

                    // Read the point count rather than put on stack to avoid register spills.
                    for (int pointIndex = 0; pointIndex < cm.pointCount; ++pointIndex)
                    {
                        ref B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];

                        B3Vec3W4 rA = cp.anchorAs;
                        B3Vec3W4 rB = cp.anchorBs;

                        Vector128<float> s = b3AddW4(b3AddW4(normalSeparation, b3SubW4(b3DotW4(normalB, rB), b3DotW4(normalA, rA))), cp.baseSeparations);

                        Vector128<float> normalMass = propagate ? cp.normalMasses : b3BlendW4(zeroW, cp.normalMasses, restitutionMask);

                        Vector128<float> compressionImpulse = b3SubW4(cp.totalNormalImpulses, cp.restitutionImpulses);
                        Vector128<float> armed = b3AndW4(b3AndW4(restitutionMask, b3LessThanW4(cp.relativeVelocities, negRestitutionThreshold)), b3GreaterThanW4(compressionImpulse, zeroW));

                        Vector128<float> specBias = b3MaxW4(zeroW, b3MulW4(s, inv_h));
                        Vector128<float> velocityBias = b3BlendW4(specBias, b3MulW4(c.restitution, cp.relativeVelocities), armed);

                        B3Vec3W4 vrA = b3AddVW4(bA.v, b3CrossW4(bA.w, rA));
                        B3Vec3W4 vrB = b3AddVW4(bB.v, b3CrossW4(bB.w, rB));
                        Vector128<float> vn = b3DotW4(b3SubVW4(vrB, vrA), cm.normal);

                        Vector128<float> negImpulse = b3MulW4(normalMass, b3AddW4(vn, velocityBias));

                        Vector128<float> newImpulse = b3MaxW4(b3SubW4(cp.normalImpulses, negImpulse), zeroW);
                        Vector128<float> impulse = b3SubW4(newImpulse, cp.normalImpulses);

                        Vector128<float> approachImpulse = b3MinW4(b3MaxW4(b3NegW4(b3MulW4(normalMass, vn)), zeroW), b3MaxW4(impulse, zeroW));
                        Vector128<float> allowance = b3SubW4(b3MulW4(c.restitution, b3AddW4(compressionImpulse, approachImpulse)), cp.restitutionImpulses);
                        Vector128<float> maxImpulse = b3AddW4(approachImpulse, b3MaxW4(allowance, zeroW));
                        impulse = b3BlendW4(impulse, b3MinW4(impulse, maxImpulse), armed);

                        cp.normalImpulses = b3AddW4(cp.normalImpulses, impulse);
                        cp.restitutionImpulses = b3AddW4(cp.restitutionImpulses, b3SubW4(impulse, approachImpulse));
                        cp.totalNormalImpulses = b3AddW4(cp.totalNormalImpulses, impulse);

                        B3Vec3W4 P = b3MulSVW4(impulse, cm.normal);
                        bA.w = b3MulSubMVW(bA.w, c.invIA, b3CrossW4(rA, P));
                        bA.v = b3MulSubSVW4(bA.v, c.invMassA, P);
                        bB.w = b3MulAddMVW(bB.w, c.invIB, b3CrossW4(rB, P));
                        bB.v = b3MulAddSVW4(bB.v, c.invMassB, P);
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

            ref B3ContactConstraintW4 c = ref b3GetConstraintW(@base, manifoldStarts, block.startIndex, fixedManifoldCount);
            for (int i = 0; i < block.count; ++i)
            {
                int manifoldCount = fixedManifoldCount > 0 ? fixedManifoldCount : c.manifoldCount;
                ReadOnlySpan<B3ContactManifoldW4> manifolds = b3GetManifoldsW(ref c);

                // Prefetch the next wide constraint's convex manifolds and the contacts two ahead.
                // The manifold address comes from the contact, which was prefetched in the previous iteration.


                // Pay the cache misses up front.
                B3FixedArray4<B3Manifold[]> laneManifolds = default;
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
                        ref readonly B3ContactManifoldW4 cm = ref manifolds[manifoldIndex];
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
                            ref readonly B3ContactConstraintPointW4 cp = ref cm.points[pointIndex];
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

        public static void b3WarmStartContacts_ConvexW4(B3SolverBlock block, B3StepContext context)
        {
            b3WarmStartContactsW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3PushContacts_ConvexW4(B3SolverBlock block, B3StepContext context)
        {
            b3PushContactsW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3SolveContacts_ConvexW4(B3SolverBlock block, B3StepContext context)
        {
            b3SolveContactsW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3ApplyRestitution_ConvexW4(B3SolverBlock block, B3StepContext context)
        {
            b3ApplyRestitutionW(block, context, context.graph.colors[block.colorIndex].wideConstraints, default, 1);
        }

        public static void b3StoreImpulses_ConvexW4(B3SolverBlock block, B3StepContext context, int workerIndex)
        {
            b3StoreImpulsesW(block, context, workerIndex, context.wideConstraints, default, 1);
        }

        public static void b3WarmStartContacts_MeshWideW4(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3WarmStartContactsW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3PushContacts_MeshWideW4(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3PushContactsW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3SolveContacts_MeshWideW4(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3SolveContactsW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3ApplyRestitution_MeshWideW4(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            b3ApplyRestitutionW(block, context, color.wideMeshConstraints, color.wideMeshManifoldStarts, 0);
        }

        public static void b3StoreImpulses_MeshWideW4(B3SolverBlock block, B3StepContext context, int workerIndex)
        {
            b3StoreImpulsesW(block, context, workerIndex, context.wideMeshConstraints, context.wideMeshManifoldStarts, 0);
        }

        private const int B3_SIMD_WIDTH = 4;
    }
}
