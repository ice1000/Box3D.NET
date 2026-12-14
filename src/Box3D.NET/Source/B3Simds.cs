// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Intrinsics;
using static Box3D.NET.B3SimdOps;

namespace Box3D.NET
{
    public static class B3Simds
    {
        public static B3AtomicInt b3_simdWidth = default;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3Atan2W4(Vector128<float> y, Vector128<float> x)
        {
            Vector128<float> zero = b3ZeroW4();
            Vector128<float> ax = b3AbsW4(x);
            Vector128<float> ay = b3AbsW4(y);
            Vector128<float> mx = b3MaxW4(ay, ax);
            Vector128<float> mn = b3MinW4(ay, ax);
            Vector128<float> a = b3DivW4(mn, mx);

            Vector128<float> s = b3MulW4(a, a);
            Vector128<float> c = b3MulW4(s, a);
            Vector128<float> q = b3MulW4(s, s);
            Vector128<float> r = b3MulAddW4(b3SplatW4(0.18681418f), b3SplatW4(0.024840285f), q);
            Vector128<float> t = b3SubW4(b3MulW4(b3SplatW4(-0.094097948f), q), b3SplatW4(0.33213072f));
            r = b3MulAddW4(t, r, s);
            r = b3MulAddW4(a, r, c);

            r = b3BlendW4(r, b3SubW4(b3SplatW4(1.57079637f), r), b3GreaterThanW4(ay, ax));
            r = b3BlendW4(r, b3SubW4(b3SplatW4(3.14159274f), r), b3LessThanW4(x, zero));
            r = b3BlendW4(r, b3NegW4(r), b3LessThanW4(y, zero));

            return b3BlendW4(r, zero, b3EqualsW4(b3AddW4(ax, ay), zero));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3LoadVW4(ref readonly float x, ref readonly float y, ref readonly float z)
        {
            return new B3Vec3W4 { X = b3LoadW4(in x), Y = b3LoadW4(in y), Z = b3LoadW4(in z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreVW4(ref float x, ref float y, ref float z, B3Vec3W4 v)
        {
            b3StoreW4(ref x, v.X);
            b3StoreW4(ref y, v.Y);
            b3StoreW4(ref z, v.Z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3SplatVW4(Vector3 v)
        {
            return new B3Vec3W4 { X = b3SplatW4(v.X), Y = b3SplatW4(v.Y), Z = b3SplatW4(v.Z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3NegVW4(B3Vec3W4 a)
        {
            return new B3Vec3W4 { X = b3NegW4(a.X), Y = b3NegW4(a.Y), Z = b3NegW4(a.Z) };
        }

        /// <summary>
        /// s * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulSVW4(Vector128<float> s, B3Vec3W4 a)
        {
            return new B3Vec3W4 { X = b3MulW4(s, a.X), Y = b3MulW4(s, a.Y), Z = b3MulW4(s, a.Z) };
        }

        /// <summary>
        /// a - s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulSubSVW4(B3Vec3W4 a, Vector128<float> s, B3Vec3W4 b)
        {
            return new B3Vec3W4
            {
                X = b3SubW4(a.X, b3MulW4(s, b.X)),
                Y = b3SubW4(a.Y, b3MulW4(s, b.Y)),
                Z = b3SubW4(a.Z, b3MulW4(s, b.Z)),
            };
        }

        /// <summary>
        /// a + s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3MulAddSVW4(B3Vec3W4 a, Vector128<float> s, B3Vec3W4 b)
        {
            return new B3Vec3W4
            {
                X = b3AddW4(a.X, b3MulW4(s, b.X)),
                Y = b3AddW4(a.Y, b3MulW4(s, b.Y)),
                Z = b3AddW4(a.Z, b3MulW4(s, b.Z)),
            };
        }

        /// <summary>
        /// a - b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3SubVW4(B3Vec3W4 a, B3Vec3W4 b)
        {
            return new B3Vec3W4 { X = b3SubW4(a.X, b.X), Y = b3SubW4(a.Y, b.Y), Z = b3SubW4(a.Z, b.Z) };
        }

        /// <summary>
        /// a + b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3AddVW4(B3Vec3W4 a, B3Vec3W4 b)
        {
            return new B3Vec3W4 { X = b3AddW4(a.X, b.X), Y = b3AddW4(a.Y, b.Y), Z = b3AddW4(a.Z, b.Z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3DotW4(B3Vec3W4 a, B3Vec3W4 b)
        {
            return b3AddW4(b3AddW4(b3MulW4(a.X, b.X), b3MulW4(a.Y, b.Y)), b3MulW4(a.Z, b.Z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W4 b3CrossW4(B3Vec3W4 a, B3Vec3W4 b)
        {
            B3Vec3W4 c = default;
            c.X = b3SubW4(b3MulW4(a.Y, b.Z), b3MulW4(a.Z, b.Y));
            c.Y = b3SubW4(b3MulW4(a.Z, b.X), b3MulW4(a.X, b.Z));
            c.Z = b3SubW4(b3MulW4(a.X, b.Y), b3MulW4(a.Y, b.X));
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3LoadVW8(ref readonly float x, ref readonly float y, ref readonly float z)
        {
            return new B3Vec3W8 { X = b3LoadW8(in x), Y = b3LoadW8(in y), Z = b3LoadW8(in z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreVW8(ref float x, ref float y, ref float z, B3Vec3W8 v)
        {
            b3StoreW8(ref x, v.X);
            b3StoreW8(ref y, v.Y);
            b3StoreW8(ref z, v.Z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3SplatVW8(Vector3 v)
        {
            return new B3Vec3W8 { X = b3SplatW8(v.X), Y = b3SplatW8(v.Y), Z = b3SplatW8(v.Z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3NegVW8(B3Vec3W8 a)
        {
            return new B3Vec3W8 { X = b3NegW8(a.X), Y = b3NegW8(a.Y), Z = b3NegW8(a.Z) };
        }

        /// <summary>
        /// s * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulSVW8(Vector256<float> s, B3Vec3W8 a)
        {
            return new B3Vec3W8 { X = b3MulW8(s, a.X), Y = b3MulW8(s, a.Y), Z = b3MulW8(s, a.Z) };
        }

        /// <summary>
        /// a - s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulSubSVW8(B3Vec3W8 a, Vector256<float> s, B3Vec3W8 b)
        {
            return new B3Vec3W8
            {
                X = b3SubW8(a.X, b3MulW8(s, b.X)),
                Y = b3SubW8(a.Y, b3MulW8(s, b.Y)),
                Z = b3SubW8(a.Z, b3MulW8(s, b.Z)),
            };
        }

        /// <summary>
        /// a + s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3MulAddSVW8(B3Vec3W8 a, Vector256<float> s, B3Vec3W8 b)
        {
            return new B3Vec3W8
            {
                X = b3AddW8(a.X, b3MulW8(s, b.X)),
                Y = b3AddW8(a.Y, b3MulW8(s, b.Y)),
                Z = b3AddW8(a.Z, b3MulW8(s, b.Z)),
            };
        }

        /// <summary>
        /// a - b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3SubVW8(B3Vec3W8 a, B3Vec3W8 b)
        {
            return new B3Vec3W8 { X = b3SubW8(a.X, b.X), Y = b3SubW8(a.Y, b.Y), Z = b3SubW8(a.Z, b.Z) };
        }

        /// <summary>
        /// a + b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3AddVW8(B3Vec3W8 a, B3Vec3W8 b)
        {
            return new B3Vec3W8 { X = b3AddW8(a.X, b.X), Y = b3AddW8(a.Y, b.Y), Z = b3AddW8(a.Z, b.Z) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3DotW8(B3Vec3W8 a, B3Vec3W8 b)
        {
            return b3AddW8(b3AddW8(b3MulW8(a.X, b.X), b3MulW8(a.Y, b.Y)), b3MulW8(a.Z, b.Z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Vec3W8 b3CrossW8(B3Vec3W8 a, B3Vec3W8 b)
        {
            B3Vec3W8 c = default;
            c.X = b3SubW8(b3MulW8(a.Y, b.Z), b3MulW8(a.Z, b.Y));
            c.Y = b3SubW8(b3MulW8(a.Z, b.X), b3MulW8(a.X, b.Z));
            c.Z = b3SubW8(b3MulW8(a.X, b.Y), b3MulW8(a.Y, b.X));
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3TestBoundsOverlap(Vector128<float> nodeMin1, Vector128<float> nodeMax1, Vector128<float> nodeMin2,
            Vector128<float> nodeMax2)
        {
            Vector128<float> separation = b3MaxV(b3SubV(nodeMin2, nodeMax1), b3SubV(nodeMin1, nodeMax2));
            return b3AllLessEq3V(separation, b3_zeroV);
        }

        /// <summary>
        /// Test a ray for edge separation with an AABB (Gino, p80).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3TestBoundsRayOverlap(Vector128<float> nodeMin, Vector128<float> nodeMax, Vector128<float> rayStart,
            Vector128<float> rayDelta)
        {
            // Setup node
            Vector128<float> nodeCenter = b3MulV(b3_halfV, b3AddV(nodeMin, nodeMax));
            Vector128<float> nodeExtent = b3SubV(nodeMax, nodeCenter);

            // Setup ray
            rayStart = b3SubV(rayStart, nodeCenter);

            // SAT: Edge separation
            Vector128<float> edgeSeparation = b3SubV(b3AbsV(b3CrossV(rayDelta, rayStart)), b3ModifiedCrossV(b3AbsV(rayDelta), nodeExtent));
            return b3AllLessEq3V(edgeSeparation, b3_zeroV);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3UnionV(B3AABB a, B3AABB b)
        {
            B3AABB result = default;
            b3StoreAABBV(ref result, b3UnionAABBV(b3LoadAABBV(a), b3LoadAABBV(b)), true);
            return result;
        }

        private static bool b3HasAVX2()
        {
            return Avx2.IsSupported;
        }

        public static int b3DetectSIMDWidth()
        {
            return b3HasAVX2() ? 8 : 4;
        }

        public static int b3GetSIMDWidth()
        {
            int width = b3AtomicLoadInt(ref b3_simdWidth);
            if (width == 0)
            {
                width = b3DetectSIMDWidth();
                b3AtomicStoreInt(ref b3_simdWidth, width);
            }

            return width;
        }

        /// <summary>
        /// @return true if the current CPU has the AVX2 instruction set.
        /// </summary>
        public static bool b3IsAVX2Available()
        {
            return b3DetectSIMDWidth() == 8;
        }

        public static void b3SetSIMDWidth(int width)
        {
            B3_ASSERT(width == 0 || width == 4 || width == 8);
            if (width == 8 && b3DetectSIMDWidth() != 8)
            {
                width = 4;
            }

            b3AtomicStoreInt(ref b3_simdWidth, width);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SplatXV(Vector128<float> v)
        {
            return Sse.Shuffle(v, v, ((0 << 6) | (0 << 4) | (0 << 2) | 0));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SplatYV(Vector128<float> v)
        {
            return Sse.Shuffle(v, v, ((1 << 6) | (1 << 4) | (1 << 2) | 1));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SplatZV(Vector128<float> v)
        {
            return Sse.Shuffle(v, v, ((2 << 6) | (2 << 4) | (2 << 2) | 2));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AnyGreaterEq3V(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> v = _mm_cmpge_ps(a, b);
            return (_mm_movemask_ps(v) & 0x07) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3Dot3V(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> m = _mm_mul_ps(a, b);
            Vector128<float> x = Sse.Shuffle(m, m, ((0 << 6) | (0 << 4) | (0 << 2) | 0));
            Vector128<float> y = Sse.Shuffle(m, m, ((1 << 6) | (1 << 4) | (1 << 2) | 1));
            Vector128<float> z = Sse.Shuffle(m, m, ((2 << 6) | (2 << 4) | (2 << 2) | 2));

            return _mm_add_ps(_mm_add_ps(x, y), z);
        }

        public static bool b3TestBoundsTriangleOverlap(Vector128<float> nodeCenter, Vector128<float> nodeExtent, Vector128<float> vertex1,
            Vector128<float> vertex2, Vector128<float> vertex3)
        {
            Vector128<float> two = b3SplatV(2.0f);

            // Setup triangle
            vertex1 = b3SubV(vertex1, nodeCenter);
            vertex2 = b3SubV(vertex2, nodeCenter);
            vertex3 = b3SubV(vertex3, nodeCenter);

            // Face separation
            Vector128<float> triangleMin = b3MinV(vertex1, b3MinV(vertex2, vertex3));
            Vector128<float> triangleMax = b3MaxV(vertex1, b3MaxV(vertex2, vertex3));

            Vector128<float> separation1 = b3SubV(triangleMin, nodeExtent);
            Vector128<float> separation2 = b3AddV(triangleMax, nodeExtent);

            Vector128<float> faceSeparation = b3MaxV(separation1, b3NegV(separation2));
            if (b3AnyGreater3V(faceSeparation, b3_zeroV))
            {
                return false;
            }

            // SAT: Face separation
            Vector128<float> edge1 = b3SubV(vertex2, vertex1);
            Vector128<float> edge2 = b3SubV(vertex3, vertex2);
            Vector128<float> edge3 = b3SubV(vertex1, vertex3);

            Vector128<float> normal = b3CrossV(edge1, edge2);

            Vector128<float> triangleSeparation = b3SubV(b3AbsV(b3Dot3V(normal, vertex1)), b3Dot3V(b3AbsV(normal), nodeExtent));
            if (b3AnyGreater3V(triangleSeparation, b3_zeroV))
            {
                return false;
            }

            // SAT: Edge separation
            Vector128<float> edgeSeparation1 = b3SubV(b3SubV(b3AbsV(b3CrossV(edge1, b3AddV(vertex1, vertex3))), b3AbsV(b3CrossV(edge1, edge3))), b3MulV(two, b3ModifiedCrossV(b3AbsV(edge1), nodeExtent)));
            if (b3AnyGreater3V(edgeSeparation1, b3_zeroV))
            {
                return false;
            }

            Vector128<float> edgeSeparation2 = b3SubV(b3SubV(b3AbsV(b3CrossV(edge2, b3AddV(vertex1, vertex2))), b3AbsV(b3CrossV(edge2, edge1))), b3MulV(two, b3ModifiedCrossV(b3AbsV(edge2), nodeExtent)));
            if (b3AnyGreater3V(edgeSeparation2, b3_zeroV))
            {
                return false;
            }

            Vector128<float> edgeSeparation3 = b3SubV(b3SubV(b3AbsV(b3CrossV(edge3, b3AddV(vertex2, vertex3))), b3AbsV(b3CrossV(edge3, edge2))), b3MulV(two, b3ModifiedCrossV(b3AbsV(edge3), nodeExtent)));
            if (b3AnyGreater3V(edgeSeparation3, b3_zeroV))
            {
                return false;
            }

            return true;
        }

        public static float b3IntersectRayTriangle(Vector128<float> rayStart, Vector128<float> rayDelta, Vector128<float> vertex1,
            Vector128<float> vertex2, Vector128<float> vertex3)
        {
            // Test if ray intersects this triangle sharing same calculations for each triangle
            {
                Vector128<float> edge12 = b3SubV(vertex3, vertex2);
                Vector128<float> edge22 = b3SubV(vertex1, vertex3);
                Vector128<float> edge3 = b3SubV(vertex2, vertex1);

                Vector128<float> midPoint1 = b3MulV(b3_halfV, b3AddV(vertex2, vertex3));
                Vector128<float> midPoint2 = b3MulV(b3_halfV, b3AddV(vertex3, vertex1));
                Vector128<float> midPoint3 = b3MulV(b3_halfV, b3AddV(vertex1, vertex2));

                Vector128<float> normal1 = b3CrossV(edge12, b3SubV(midPoint1, rayStart));
                Vector128<float> normal2 = b3CrossV(edge22, b3SubV(midPoint2, rayStart));
                Vector128<float> normal3 = b3CrossV(edge3, b3SubV(midPoint3, rayStart));
                {
                    Vector128<float> T1 = _mm_unpacklo_ps(normal1, normal2);
                    Vector128<float> T2 = _mm_unpackhi_ps(normal1, normal2);
                    normal1 = Sse.Shuffle(T1, normal3, ((0 << 6) | (0 << 4) | (1 << 2) | 0));
                    normal2 = Sse.Shuffle(T1, normal3, ((1 << 6) | (1 << 4) | (3 << 2) | 2));
                    normal3 = Sse.Shuffle(T2, normal3, ((2 << 6) | (2 << 4) | (1 << 2) | 0));
                }

                Vector128<float> rayDeltaX = b3SplatXV(rayDelta);
                Vector128<float> rayDeltaY = b3SplatYV(rayDelta);
                Vector128<float> rayDeltaZ = b3SplatZV(rayDelta);

                Vector128<float> volumes = b3AddV(b3AddV(b3MulV(normal1, rayDeltaX), b3MulV(normal2, rayDeltaY)), b3MulV(normal3, rayDeltaZ));
                if (b3AnyLess3V(volumes, b3_zeroV))
                {
                    return 1.0f;
                }
            }

            // Compute intersection with triangle plane
            Vector128<float> edge1 = b3SubV(vertex2, vertex1);
            Vector128<float> edge2 = b3SubV(vertex3, vertex1);
            Vector128<float> normal = b3CrossV(edge1, edge2);

            Vector128<float> denominator = b3Dot3V(normal, rayDelta);
            if (b3AnyGreaterEq3V(denominator, b3_zeroV))
            {
                return 1.0f;
            }

            Vector128<float> lambda = b3DivV(b3Dot3V(normal, b3SubV(vertex1, rayStart)), denominator);
            if (b3AnyLessEq3V(lambda, b3_zeroV))
            {
                return 1.0f;
            }

            lambda = b3MinV(lambda, b3_oneV);
            return b3GetXV(lambda);
        }
    }
}
