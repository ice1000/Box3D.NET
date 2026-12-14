// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3Distances
    {
        /// <summary>
        /// Inertia helper (Io = Ic + Is and Ic = Io - Is)
        /// </summary>
        public static int b3GetProxySupport(in B3ShapeProxy proxy, Vector3 axis)
        {
            int count = proxy.count;
            ReadOnlySpan<Vector3> points = proxy.points;

            B3_ASSERT(count > 0);
            B3_ASSERT(!points.IsEmpty);

            // We move the first vertex into the origin for improved precision.
            // This is necessary since we don't have shape transforms and
            // vertices can potentially be far away from the origin (large).
            Vector3 origin = points[0];
            int maxIndex = 0;
            float maxProjection = 0.0f;

            for (int index = 1; index < count; ++index)
            {
                // We subtract the first vertex since we are shifting into the origin.
                float projection = b3Dot(axis, b3Sub(points[index], origin));
                if (projection > maxProjection)
                {
                    maxIndex = index;
                    maxProjection = projection;
                }
            }

            return maxIndex;
        }

        public static int b3GetPointSupport(ReadOnlySpan<Vector3> points, int count, Vector3 axis)
        {
            B3_ASSERT(count > 0);
            B3_ASSERT(!points.IsEmpty);

            // We move the first vertex into the origin for improved precision.
            // This is necessary since we don't have shape transforms and
            // vertices can potentially be far away from the origin (large).
            Vector3 origin = points[0];
            int maxIndex = 0;
            float maxProjection = 0.0f;

            for (int index = 1; index < count; ++index)
            {
                // We subtract the first vertex since we are shifting into the origin.
                float projection = b3Dot(axis, b3Sub(points[index], origin));
                if (projection > maxProjection)
                {
                    maxIndex = index;
                    maxProjection = projection;
                }
            }

            return maxIndex;
        }

        public static void b3BarycentricCoordsEdge(Span<float> @out, Vector3 a, Vector3 b)
        {
            Vector3 ab = b3Sub(b, a);

            // Last element is divisor
            float divisor = b3Dot(ab, ab);

            @out[0] = b3Dot(b, ab);
            @out[1] = -b3Dot(a, ab);
            @out[2] = divisor;
        }

        public static void b3BarycentricCoordsTri(Span<float> @out, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b3Sub(b, a);
            Vector3 ac = b3Sub(c, a);

            Vector3 bXC = b3Cross(b, c);
            Vector3 cXA = b3Cross(c, a);
            Vector3 aXB = b3Cross(a, b);

            Vector3 abXAc = b3Cross(ab, ac);

            // Last element is divisor
            float divisor = b3Dot(abXAc, abXAc);

            @out[0] = b3Dot(bXC, abXAc);
            @out[1] = b3Dot(cXA, abXAc);
            @out[2] = b3Dot(aXB, abXAc);
            @out[3] = divisor;
        }

        public static void b3BarycentricCoordsTet(Span<float> @out, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Vector3 ab = b3Sub(b, a);
            Vector3 ac = b3Sub(c, a);
            Vector3 ad = b3Sub(d, a);

            // Last element is divisor (forced to be positive)
            float divisor = b3ScalarTripleProduct(ab, ac, ad);

            float sign = divisor < 0.0f ? -1.0f : 1.0f;
            @out[0] = sign * b3ScalarTripleProduct(b, c, d);
            @out[1] = sign * b3ScalarTripleProduct(a, d, c);
            @out[2] = sign * b3ScalarTripleProduct(a, b, d);
            @out[3] = sign * b3ScalarTripleProduct(a, c, b);
            @out[4] = sign * divisor;
        }

        public static float b3GetMetric(in B3Simplex simplex)
        {
            int count = simplex.count;
            B3_ASSERT(1 <= count && count <= 4);

            ReadOnlySpan<B3SimplexVertex> vertices = simplex.vertices;

            switch (count)
            {
                case 1:
                    {
                        return 0.0f;
                    }
                    break;

                case 2:
                    {
                        Vector3 a = vertices[0].w;
                        Vector3 b = vertices[1].w;
                        return b3Distance(a, b);
                    }
                    break;

                case 3:
                    {
                        Vector3 a = vertices[0].w;
                        Vector3 b = vertices[1].w;
                        Vector3 c = vertices[2].w;
                        return b3Length(b3Cross(b3Sub(b, a), b3Sub(c, a))) / 2.0f;
                    }
                    break;

                case 4:
                    {
                        Vector3 a = vertices[0].w;
                        Vector3 b = vertices[1].w;
                        Vector3 c = vertices[2].w;
                        Vector3 d = vertices[3].w;
                        return b3ScalarTripleProduct(b3Sub(b, a), b3Sub(c, a), b3Sub(d, a)) / 6.0f;
                    }
                    break;

                default:
                    B3_ASSERT("Should never get here!" == null);
                    break;
            }

            return 0.0f;
        }

        public static void b3WriteCache(ref B3SimplexCache cache, in B3Simplex simplex)
        {
            int count = simplex.count;
            cache.metric = b3GetMetric(simplex);
            cache.count = (ushort)count;
            for (int index = 0; index < count; ++index)
            {
                cache.indexA[index] = (byte)simplex.vertices[index].indexA;
                cache.indexB[index] = (byte)simplex.vertices[index].indexB;
            }
        }

        public static bool b3SolveSimplex2(ref B3Simplex simplex)
        {
            Span<B3SimplexVertex> vs = simplex.vertices;
            B3_ASSERT(simplex.count == 2);

            // Vertex regions
            //float wAB[3];

            Vector3 a = vs[0].w;
            Vector3 b = vs[1].w;
            Vector3 ab = b3Sub(b, a);

            // Last element is divisor
            float divisor = b3Dot(ab, ab);

            float u = b3Dot(b, ab);
            float v = -b3Dot(a, ab);
            //wAB[2] = divisor;

            // V( A )
            if (v <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0].a = 1.0f;

                return true;
            }

            // V( B )
            if (u <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = vs[1];
                vs[0].a = 1.0f;

                return true;
            }

            // Edge region
            if (divisor <= 0.0f)
            {
                return false;
            }

            // VR( AB )
            float denominator = 1.0f / divisor;
            vs[0].a = denominator * u;
            vs[1].a = denominator * v;

            return true;
        }

        public static bool b3SolveSimplex3(ref B3Simplex simplex)
        {
            Span<B3SimplexVertex> vs = simplex.vertices;
            B3_ASSERT(simplex.count == 3);

            // Get simplex (be aware of aliasing here!)
            B3SimplexVertex v1 = vs[0];
            B3SimplexVertex v2 = vs[1];
            B3SimplexVertex v3 = vs[2];

            // Vertex regions
            B3FixedArray3<float> wAB = default;
            B3FixedArray3<float> wBC = default;
            B3FixedArray3<float> wCA = default;
            b3BarycentricCoordsEdge(wAB, v1.w, v2.w);
            b3BarycentricCoordsEdge(wBC, v2.w, v3.w);
            b3BarycentricCoordsEdge(wCA, v3.w, v1.w);

            // VR( A )
            if (wAB[1] <= 0.0f && wCA[0] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = v1;
                vs[0].a = 1.0f;

                return true;
            }

            // VR( B )
            if (wBC[1] <= 0.0f && wAB[0] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = v2;
                vs[0].a = 1.0f;

                return true;
            }

            // VR( C )
            if (wCA[1] <= 0.0f && wBC[0] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = v3;
                vs[0].a = 1.0f;

                return true;
            }

            // Edge regions
            B3FixedArray4<float> wABC = default;
            b3BarycentricCoordsTri(wABC, v1.w, v2.w, v3.w);

            // VR( AB )
            if (wABC[2] <= 0.0f && wAB[0] > 0.0f && wAB[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = v1;
                vs[1] = v2;

                // Normalize
                float divisor2 = wAB[2];
                if (divisor2 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wAB[0] / divisor2;
                vs[1].a = wAB[1] / divisor2;

                return true;
            }

            // VR( BC )
            if (wABC[0] <= 0.0f && wBC[0] > 0.0f && wBC[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = v2;
                vs[1] = v3;

                // Normalize
                float divisor3 = wBC[2];
                if (divisor3 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wBC[0] / divisor3;
                vs[1].a = wBC[1] / divisor3;

                return true;
            }

            // VR( CA )
            if (wABC[1] <= 0.0f && wCA[0] > 0.0f && wCA[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = v3;
                vs[1] = v1;

                // Normalize
                float divisor4 = wCA[2];
                if (divisor4 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wCA[0] / divisor4;
                vs[1].a = wCA[1] / divisor4;

                return true;
            }

            // Face region
            float divisor = wABC[3];
            if (divisor <= 0.0f)
            {
                return false;
            }

            // VR( ABC )
            vs[0].a = wABC[0] / divisor;
            vs[1].a = wABC[1] / divisor;
            vs[2].a = wABC[2] / divisor;

            return true;
        }

        public static bool b3SolveSimplex4(ref B3Simplex simplex)
        {
            Span<B3SimplexVertex> vs = simplex.vertices;

            // Get simplex (be aware of aliasing here!)
            B3_ASSERT(simplex.count == 4);
            B3SimplexVertex vertexA = vs[0];
            B3SimplexVertex vertexB = vs[1];
            B3SimplexVertex vertexC = vs[2];
            B3SimplexVertex vertexD = vs[3];

            // Vertex region
            B3FixedArray3<float> wAB = default;
            B3FixedArray3<float> wAC = default;
            B3FixedArray3<float> wAD = default;
            B3FixedArray3<float> wBC = default;
            B3FixedArray3<float> wCD = default;
            B3FixedArray3<float> wDB = default;
            b3BarycentricCoordsEdge(wAB, vertexA.w, vertexB.w);
            b3BarycentricCoordsEdge(wAC, vertexA.w, vertexC.w);
            b3BarycentricCoordsEdge(wAD, vertexA.w, vertexD.w);
            b3BarycentricCoordsEdge(wBC, vertexB.w, vertexC.w);
            b3BarycentricCoordsEdge(wCD, vertexC.w, vertexD.w);
            b3BarycentricCoordsEdge(wDB, vertexD.w, vertexB.w);

            // VR( A )
            if (wAB[1] <= 0.0f && wAC[1] <= 0.0f && wAD[1] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = vertexA;

                vs[0].a = 1.0f;

                return true;
            }

            // VR( B )
            if (wAB[0] <= 0.0f && wDB[0] <= 0.0f && wBC[1] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = vertexB;

                vs[0].a = 1.0f;

                return true;
            }

            // VR( C )
            if (wAC[0] <= 0.0f && wBC[0] <= 0.0f && wCD[1] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = vertexC;

                vs[0].a = 1.0f;

                return true;
            }

            // VR( D )
            if (wAD[0] <= 0.0f && wCD[0] <= 0.0f && wDB[1] <= 0.0f)
            {
                // Reduce simplex
                simplex.count = 1;
                vs[0] = vertexD;

                vs[0].a = 1.0f;

                return true;
            }

            // Edge region
            B3FixedArray4<float> wACB = default;
            B3FixedArray4<float> wABD = default;
            B3FixedArray4<float> wADC = default;
            B3FixedArray4<float> wBCD = default;
            b3BarycentricCoordsTri(wACB, vertexA.w, vertexC.w, vertexB.w);
            b3BarycentricCoordsTri(wABD, vertexA.w, vertexB.w, vertexD.w);
            b3BarycentricCoordsTri(wADC, vertexA.w, vertexD.w, vertexC.w);
            b3BarycentricCoordsTri(wBCD, vertexB.w, vertexC.w, vertexD.w);

            // VR( AB )
            if (wABD[2] <= 0.0f && wACB[1] <= 0.0f && wAB[0] > 0.0f && wAB[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = vertexA;
                vs[1] = vertexB;

                // Normalize
                float divisor2 = wAB[2];
                if (divisor2 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wAB[0] / divisor2;
                vs[1].a = wAB[1] / divisor2;

                return true;
            }

            // VR( AC )
            if (wACB[2] <= 0.0f && wADC[1] <= 0.0f && wAC[0] > 0.0f && wAC[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = vertexA;
                vs[1] = vertexC;

                // Normalize
                float divisor3 = wAC[2];
                if (divisor3 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wAC[0] / divisor3;
                vs[1].a = wAC[1] / divisor3;

                return true;
            }

            // VR( AD )
            if (wADC[2] <= 0.0f && wABD[1] <= 0.0f && wAD[0] > 0.0f && wAD[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = vertexA;
                vs[1] = vertexD;

                // Normalize
                float divisor4 = wAD[2];
                if (divisor4 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wAD[0] / divisor4;
                vs[1].a = wAD[1] / divisor4;

                return true;
            }

            // VR( BC )
            if (wACB[0] <= 0.0f && wBCD[2] <= 0.0f && wBC[0] > 0.0f && wBC[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = vertexB;
                vs[1] = vertexC;

                // Normalize
                float divisor5 = wBC[2];
                if (divisor5 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wBC[0] / divisor5;
                vs[1].a = wBC[1] / divisor5;

                return true;
            }

            // VR( CD )
            if (wADC[0] <= 0.0f && wBCD[0] <= 0.0f && wCD[0] > 0.0f && wCD[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = vertexC;
                vs[1] = vertexD;

                // Normalize
                float divisor6 = wCD[2];
                if (divisor6 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wCD[0] / divisor6;
                vs[1].a = wCD[1] / divisor6;

                return true;
            }

            // VR( DB )
            if (wABD[0] <= 0.0f && wBCD[1] <= 0.0f && wDB[0] > 0.0f && wDB[1] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 2;
                vs[0] = vertexD;
                vs[1] = vertexB;

                // Normalize
                float divisor7 = wDB[2];
                if (divisor7 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wDB[0] / divisor7;
                vs[1].a = wDB[1] / divisor7;

                return true;
            }

            // Face regions
            B3FixedArray5<float> wABCD = default;
            b3BarycentricCoordsTet(wABCD, vertexA.w, vertexB.w, vertexC.w, vertexD.w);

            // VR( ACB )
            if (wABCD[3] < 0.0f && wACB[0] > 0.0f && wACB[1] > 0.0f && wACB[2] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 3;
                vs[0] = vertexA;
                vs[1] = vertexC;
                vs[2] = vertexB;

                // Normalize
                float divisor8 = wACB[3];
                if (divisor8 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wACB[0] / divisor8;
                vs[1].a = wACB[1] / divisor8;
                vs[2].a = wACB[2] / divisor8;

                return true;
            }

            // VR( ABD )
            if (wABCD[2] < 0.0f && wABD[0] > 0.0f && wABD[1] > 0.0f && wABD[2] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 3;
                vs[0] = vertexA;
                vs[1] = vertexB;
                vs[2] = vertexD;

                // Normalize
                float divisor9 = wABD[3];
                if (divisor9 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wABD[0] / divisor9;
                vs[1].a = wABD[1] / divisor9;
                vs[2].a = wABD[2] / divisor9;

                return true;
            }

            // VR( ADC )
            if (wABCD[1] < 0.0f && wADC[0] > 0.0f && wADC[1] > 0.0f && wADC[2] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 3;
                vs[0] = vertexA;
                vs[1] = vertexD;
                vs[2] = vertexC;

                // Normalize
                float divisor10 = wADC[3];
                if (divisor10 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wADC[0] / divisor10;
                vs[1].a = wADC[1] / divisor10;
                vs[2].a = wADC[2] / divisor10;

                return true;
            }

            // VR( BCD )
            if (wABCD[0] < 0.0f && wBCD[0] > 0.0f && wBCD[1] > 0.0f && wBCD[2] > 0.0f)
            {
                // Reduce simplex
                simplex.count = 3;
                vs[0] = vertexB;
                vs[1] = vertexC;
                vs[2] = vertexD;

                // Normalize
                float divisor11 = wBCD[3];
                if (divisor11 <= 0.0f)
                {
                    return false;
                }

                vs[0].a = wBCD[0] / divisor11;
                vs[1].a = wBCD[1] / divisor11;
                vs[2].a = wBCD[2] / divisor11;

                return true;
            }

            // *** Inside tetrahedron ***
            float divisor = wABCD[4];
            if (divisor <= 0.0f)
            {
                return false;
            }

            // VR( ABCD )
            vs[0].a = wABCD[0] / divisor;
            vs[1].a = wABCD[1] / divisor;
            vs[2].a = wABCD[2] / divisor;
            vs[3].a = wABCD[3] / divisor;

            return true;
        }

        public static void b3ComputeWitnessPoints(in B3Simplex simplex, ref Vector3 vertexA, ref Vector3 vertexB)
        {
            ReadOnlySpan<B3SimplexVertex> vs = simplex.vertices;
            int count = simplex.count;
            B3_ASSERT(1 <= count && count <= 4);

            switch (count)
            {
                case 1:
                    vertexA = vs[0].wA;
                    vertexB = vs[0].wB;
                    break;

                case 2:
                    vertexA = b3Blend2(vs[0].a, vs[0].wA, vs[1].a, vs[1].wA);
                    vertexB = b3Blend2(vs[0].a, vs[0].wB, vs[1].a, vs[1].wB);
                    break;

                case 3:
                    vertexA = b3Blend3(vs[0].a, vs[0].wA, vs[1].a, vs[1].wA, vs[2].a, vs[2].wA);
                    vertexB = b3Blend3(vs[0].a, vs[0].wB, vs[1].a, vs[1].wB, vs[2].a, vs[2].wB);
                    break;

                case 4:
                    {
                        // Force identical points and *zero* distance
                        Vector3 sum = b3Add(b3Blend2(vs[0].a, vs[0].wA, vs[1].a, vs[1].wA), b3Blend2(vs[2].a, vs[2].wA, vs[3].a, vs[3].wA));
                        vertexA = sum;
                        vertexB = sum;
                    }
                    break;

                default:
                    B3_ASSERT("Should never get here!" == null);
                    break;
            }
        }

        /// <summary>
        /// Compute the closest points between two shapes represented as point clouds.
        /// b3SimplexCache cache is input/output. On the first call set b3SimplexCache.count to zero.
        /// The query runs in frame A, so the witness points and normal are returned in frame A.
        /// The underlying GJK algorithm may be debugged by passing in debug simplexes and capacity. You may pass in NULL and 0
        /// for these.
        /// </summary>
        public static B3DistanceOutput b3ShapeDistance(in B3DistanceInput input, ref B3SimplexCache cache, Span<B3Simplex> simplexes,
            int simplexCapacity)
        {
            // The query runs in frame A using the relative pose of B in A.
            B3Transform xf = input.transform;

            // Use matrices for faster math
            B3Matrix3 m = b3MakeMatrixFromQuat(xf.q);
            B3Matrix3 mt = b3Transpose(m);

            ref readonly B3ShapeProxy proxyA = ref input.proxyA;
            ref readonly B3ShapeProxy proxyB = ref input.proxyB;

            // Compute initial simplex from cache
            B3_ASSERT(cache.count <= B3_MAX_SIMPLEX_VERTICES);

            B3Simplex simplex = default;
            Span<B3SimplexVertex> vs = simplex.vertices;

            simplex.count = cache.count;
            for (int i = 0; i < cache.count; ++i)
            {
                int index1 = cache.indexA[i];
                int index2 = cache.indexB[i];

                B3_ASSERT(0 <= index1 && index1 < proxyA.count);
                B3_ASSERT(0 <= index2 && index2 < proxyB.count);

                Vector3 vertex1 = proxyA.points[index1];
                Vector3 vertex2 = b3Add(b3MulMV(m, proxyB.points[index2]), xf.p);

                vs[i].indexA = index1;
                vs[i].indexB = index2;
                vs[i].wA = vertex1;
                vs[i].wB = vertex2;
                vs[i].w = b3Sub(vertex2, vertex1);
                vs[i].a = 0.0f;
            }

            // Compute the new simplex metric, if it is substantially
            // different than the old metric flush the simplex.
            if (simplex.count > 0)
            {
                float metric1 = cache.metric;
                float metric2 = b3GetMetric(simplex);

                // todo the tetrahedron metric can be negative
                if (2.0f * metric1 < metric2 || metric2 < 0.5f * metric1 || metric2 < FLT_EPSILON)
                {
                    // Flush the simplex
                    simplex.count = 0;
                }
            }

            // If the cache is invalid or empty
            if (simplex.count == 0)
            {
                Vector3 vertex1 = proxyA.points[0];
                Vector3 vertex2 = b3Add(b3MulMV(m, proxyB.points[0]), xf.p);

                simplex.count = 1;
                simplex.vertices[0].indexA = 0;
                simplex.vertices[0].indexB = 0;
                simplex.vertices[0].wA = vertex1;
                simplex.vertices[0].wB = vertex2;
                simplex.vertices[0].w = b3Sub(vertex2, vertex1);
                simplex.vertices[0].a = 0.0f;
            }

            B3Simplex backup = default;

            int simplexIndex = 0;
            if (!simplexes.IsEmpty && simplexIndex < simplexCapacity)
            {
                simplexes[simplexIndex] = simplex;
                simplexIndex += 1;
            }

            B3DistanceOutput distanceOutput = default;

            // Keep track of squared distance
            float distanceSq = float.MaxValue;

            Vector3 normal = b3Vec3_zero;

            // Run GJK
            int iteration = 0;
            for (; iteration < B3_MAX_GJK_ITERATIONS; ++iteration)
            {
                // Solve simplex
                bool solved = false;
                switch (simplex.count)
                {
                    case 1:
                        simplex.vertices[0].a = 1.0f;
                        solved = true;
                        break;

                    case 2:
                        solved = b3SolveSimplex2(ref simplex);
                        break;

                    case 3:
                        solved = b3SolveSimplex3(ref simplex);
                        break;

                    case 4:
                        solved = b3SolveSimplex4(ref simplex);
                        break;

                    default:
                        B3_ASSERT("Should never get here!" == null);
                        break;
                }

                if (solved == false)
                {
                    // No progress - reconstruct last simplex
                    B3_ASSERT(backup.count != 0);
                    simplex = backup;
                    break;
                }

                if (!simplexes.IsEmpty && simplexIndex < simplexCapacity)
                {
                    simplexes[simplexIndex] = simplex;
                    simplexIndex += 1;
                    distanceOutput.iterations = iteration;
                    distanceOutput.simplexCount = simplexIndex;
                }

                if (simplex.count == B3_MAX_SIMPLEX_VERTICES)
                {
                    // Overlap
                    Vector3 localPointA2 = default;
                    Vector3 localPointB2 = default;
                    b3ComputeWitnessPoints(simplex, ref localPointA2, ref localPointB2);
                    distanceOutput.pointA = localPointA2;
                    distanceOutput.pointB = localPointB2;
                    distanceOutput.normal = b3Vec3_zero;
                    distanceOutput.distance = 0.0f;
                    distanceOutput.iterations = iteration;
                    distanceOutput.simplexCount = simplexIndex;
                    return distanceOutput;
                }

                // Assure distance progression
                float oldDistanceSq = distanceSq;

                // Compute closest point
                Vector3 closestPoint = default;

                switch (simplex.count)
                {
                    case 1:
                        closestPoint = vs[0].w;
                        break;

                    case 2:
                        closestPoint = b3Blend2(vs[0].a, vs[0].w, vs[1].a, vs[1].w);
                        break;

                    case 3:
                        closestPoint = b3Blend3(vs[0].a, vs[0].w, vs[1].a, vs[1].w, vs[2].a, vs[2].w);
                        break;

                    case 4:
                        closestPoint = b3Add(b3Blend2(vs[0].a, vs[0].w, vs[1].a, vs[1].w), b3Blend2(vs[2].a, vs[2].w, vs[3].a, vs[3].w));
                        break;

                    default:
                        B3_ASSERT("Should never get here!" == null);
                        break;
                }

                distanceSq = b3Dot(closestPoint, closestPoint);

                if (distanceSq >= oldDistanceSq)
                {
                    // No progress - reconstruct last simplex
                    B3_ASSERT(backup.count != 0);
                    simplex = backup;
                    break;
                }

                // Build new tentative support point
                Vector3 searchDirection = default;

                switch (simplex.count)
                {
                    case 1:
                        {
                            // v = -A
                            searchDirection = b3Neg(vs[0].w);
                        }
                        break;

                    case 2:
                        {
                            // v = (AB x AO) x AB
                            Vector3 a = vs[0].w;
                            Vector3 b = vs[1].w;

                            Vector3 ab = b3Sub(b, a);

                            searchDirection = b3Cross(b3Cross(ab, b3Neg(a)), ab);
                        }
                        break;

                    case 3:
                        {
                            // v = AB x AC or v = AC x AB
                            Vector3 a = vs[0].w;
                            Vector3 b = vs[1].w;
                            Vector3 c = vs[2].w;

                            Vector3 ab = b3Sub(b, a);
                            Vector3 ac = b3Sub(c, a);

                            Vector3 n = b3Cross(ab, ac);

                            searchDirection = b3Dot(n, a) < 0.0f ? n : b3Neg(n);
                        }
                        break;

                    default:
                        B3_ASSERT("Should never get here!" == null);
                        break;
                }

                if (b3LengthSquared(searchDirection) < 1000.0f * FLT_MIN)
                {
                    // The origin is probably contained by a line segment or triangle.
                    // Thus the shapes are overlapped.
                    Vector3 localPointA3 = default;
                    Vector3 localPointB3 = default;
                    b3ComputeWitnessPoints(simplex, ref localPointA3, ref localPointB3);
                    distanceOutput.pointA = localPointA3;
                    distanceOutput.pointB = localPointB3;
                    distanceOutput.normal = b3Vec3_zero;
                    distanceOutput.distance = 0.0f;
                    distanceOutput.iterations = iteration;
                    distanceOutput.simplexCount = simplexIndex;
                    B3_VALIDATE(b3Distance(localPointA3, localPointB3) < 1.1920929e-07f);
                    return distanceOutput;
                }

                normal = b3Neg(searchDirection);

                // Get new support points
                Vector3 searchDirection1 = searchDirection;
                int indexA = b3GetProxySupport(input.proxyA, b3Neg(searchDirection1));
                Vector3 supportA = input.proxyA.points[indexA];
                Vector3 searchDirection2 = b3MulMV(mt, searchDirection);
                int indexB = b3GetProxySupport(input.proxyB, searchDirection2);
                Vector3 supportB = b3Add(b3MulMV(m, input.proxyB.points[indexB]), xf.p);

                // Save current simplex and add new vertex - this can fail if we detect cycling
                backup = simplex;

                // Check for duplicate support points. This is the main termination criteria.
                bool duplicate = false;
                for (int i = 0; i < simplex.count; ++i)
                {
                    if (vs[i].indexA == indexA && vs[i].indexB == indexB)
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (duplicate)
                {
                    break;
                }

                vs[simplex.count].indexA = indexA;
                vs[simplex.count].indexB = indexB;
                vs[simplex.count].wA = supportA;
                vs[simplex.count].wB = supportB;
                vs[simplex.count].w = b3Sub(supportB, supportA);
                simplex.count += 1;
            }

            // Build witness points.
            Vector3 localPointA = default;
            Vector3 localPointB = default;
            b3ComputeWitnessPoints(simplex, ref localPointA, ref localPointB);

            distanceOutput.pointA = localPointA;
            distanceOutput.pointB = localPointB;
            distanceOutput.iterations = iteration;
            distanceOutput.simplexCount = simplexIndex;

            normal = b3Normalize(normal);
            if (b3IsNormalized(normal) == false)
            {
                // Treat as overlap
                distanceOutput.distance = 0.0f;
                distanceOutput.normal = b3Vec3_zero;
                return distanceOutput;
            }

            // Results stay in frame A
            distanceOutput.distance = b3Distance(localPointA, localPointB);
            distanceOutput.normal = normal;

            // Apply radii if requested
            if (input.useRadii)
            {
                float rA = input.proxyA.radius;
                float rB = input.proxyB.radius;
                distanceOutput.distance = b3MaxFloat(0.0f, distanceOutput.distance - rA - rB);

                // Keep closest points on perimeter even if overlapped, this way the points move smoothly.
                distanceOutput.pointA = b3Add(distanceOutput.pointA, b3MulSV(rA, normal));
                distanceOutput.pointB = b3Sub(distanceOutput.pointB, b3MulSV(rB, normal));
            }

            // Simplex is useful, cache it.
            b3WriteCache(ref cache, simplex);

            return distanceOutput;
        }

        /// <summary>
        /// Perform a linear shape cast of shape B moving and shape A fixed. Determines the hit point, normal, and translation
        /// fraction. The query runs in frame A, so the hit point and normal are returned in frame A. Initially touching shapes
        /// are a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCast(in B3ShapeCastPairInput input)
        {
            // Compute tolerance
            float linearSlop = B3_LINEAR_SLOP;
            float totalRadius = input.proxyA.radius + input.proxyB.radius;
            float target = b3MaxFloat(linearSlop, totalRadius - linearSlop);
            float tolerance = 0.25f * linearSlop;

            B3_ASSERT(target > tolerance);

            // Prepare input for distance query
            B3SimplexCache cache = default;

            float alpha = 0.0f;

            B3DistanceInput distanceInput = default;
            distanceInput.proxyA = input.proxyA;
            distanceInput.proxyB = input.proxyB;
            distanceInput.useRadii = false;

            // The whole cast runs in frame A. Advance the relative pose of B in float each iteration,
            // which keeps the math near the local origin and avoids re-relativizing world poses.
            distanceInput.transform = input.transform;

            Vector3 delta2 = input.translationB;
            B3DistanceOutput distanceOutput = default;
            B3CastOutput output = default;
            output.triangleIndex = B3_NULL_INDEX;

            int iteration = 0;
            int maxIterations = 20;

            for (; iteration < maxIterations; ++iteration)
            {
                output.iterations += 1;

                distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);

                if (distanceOutput.distance < target + tolerance)
                {
                    if (iteration == 0)
                    {
                        if (input.canEncroach && distanceOutput.distance > 2.0f * linearSlop)
                        {
                            target = distanceOutput.distance - linearSlop;
                        }
                        else if (input.canEncroach && distanceOutput.distance > 0.0f)
                        {
                            // This is for box movers and can't normally be reached by capsule
                            // movers or regular shape casts.

                            // Near-target start without overlap: advance by first order while
                            // retaining a rest separation. Sweeps that cannot consume the free
                            // gap (receding, tangential, grazing) miss.
                            float retained = 0.5f * linearSlop;
                            float needed = distanceOutput.distance - retained;
                            float approach = -b3Dot(delta2, distanceOutput.normal);
                            if (approach <= b3MaxFloat(needed, 0.0f))
                            {
                                // Moving away, no hit.
                                return output;
                            }

                            float fraction = needed > 0.0f ? needed / approach : 0.0f;
                            if (fraction >= input.maxFraction)
                            {
                                // Still no hit because the max fraction is small.
                                return output;
                            }

                            output.fraction = fraction;
                            output.point = b3MulAdd(distanceOutput.pointA, input.proxyA.radius, distanceOutput.normal);
                            output.normal = distanceOutput.normal;
                            output.hit = true;
                            return output;
                        }
                        else
                        {
                            // Initial overlap
                            output.hit = true;

                            // Compute a common point
                            Vector3 c1 = b3MulAdd(distanceOutput.pointA, input.proxyA.radius, distanceOutput.normal);
                            Vector3 c2 = b3MulAdd(distanceOutput.pointB, -input.proxyB.radius, distanceOutput.normal);
                            output.point = b3Lerp(c1, c2, 0.5f);
                            return output;
                        }
                    }
                    else
                    {
                        // Logging for bad input data
                        if (distanceOutput.distance > 0.0f && b3IsNormalized(distanceOutput.normal) == false)
                        {
                            for (int i = 0; i < input.proxyA.count; ++i)
                            {
                                Vector3 p = input.proxyA.points[i];
                                b3Log($"pointA[{i}] = {{{p.X:F9}, {p.Y:F9}, {p.Z:F9}}}");
                            }
                            b3Log($"radiusA = {input.proxyA.radius:F9}");

                            for (int i = 0; i < input.proxyB.count; ++i)
                            {
                                Vector3 p = input.proxyB.points[i];
                                b3Log($"pointB[{i}] = {{{p.X:F9}, {p.Y:F9}, {p.Z:F9}}}");
                            }
                            b3Log($"radiusB = {input.proxyB.radius:F9}");

                            {
                                B3Transform xf = input.transform;
                                b3Log($"transform = {{{{{xf.p.X:F9}, {xf.p.Y:F9}, {xf.p.Z:F9}}}, {{{{{xf.q.v.X:F9}, {xf.q.v.Y:F9}, {xf.q.v.Z:F9}}}, {xf.q.s:F9}}}");
                            }

                            {
                                Vector3 t = input.translationB;
                                b3Log($"t = {{{t.X:F9}, {t.Y:F9}, {t.Z:F9}}}");
                            }

                            b3Log($"maxFraction = {input.maxFraction:F9}, canEncroach = {input.canEncroach}");

                            // Numerical problem. Likely extreme input.
                            return output;
                        }

                        // Hitting this assert implies that the algorithm brought the shapes too close.
                        // B3_ASSERT( distanceOutput.distance > 0.0f && b3IsNormalized( distanceOutput.normal ) );

                        output.fraction = alpha;
                        output.point = b3MulAdd(distanceOutput.pointA, input.proxyA.radius, distanceOutput.normal);
                        output.normal = distanceOutput.normal;
                        output.hit = true;
                        return output;
                    }
                }

                B3_ASSERT(distanceOutput.distance > 0.0f);
                B3_ASSERT(b3IsNormalized(distanceOutput.normal));

                // Check if shapes are approaching each other
                float denominator = b3Dot(delta2, distanceOutput.normal);
                if (denominator >= 0.0f)
                {
                    // Miss
                    return output;
                }

                // Advance sweep
                alpha += (target - distanceOutput.distance) / denominator;
                if (alpha >= input.maxFraction)
                {
                    // Success!
                    return output;
                }

                distanceInput.transform.p = b3MulAdd(input.transform.p, alpha, delta2);
            }

            // Failure!
            return output;
        }

        /// <summary>
        /// Evaluate the transform sweep at a specific time.
        /// </summary>
        public static B3Transform b3GetSweepTransform(in B3Sweep sweep, float time)
        {
            B3Transform transform = default;
            transform.q = b3NLerp(sweep.q1, sweep.q2, time);
            transform.p = b3Sub(b3Lerp(sweep.c1, sweep.c2, time), b3RotateVector(transform.q, sweep.localCenter));
            return transform;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Transform b3GetFinalSweepTransform(in B3Sweep sweep)
        {
            B3Transform transform = default;
            transform.q = sweep.q2;
            transform.p = b3Sub(sweep.c2, b3RotateVector(transform.q, sweep.localCenter));
            return transform;
        }

        public static int b3UniqueCount(int vertexCount, Span<int> vertices)
        {
            B3_ASSERT(1 <= vertexCount && vertexCount <= 3);

            switch (vertexCount)
            {
                case 1:
                    return 1;

                case 2:
                    return vertices[0] != vertices[1] ? 2 : 1;

                case 3:
                    if (vertices[0] != vertices[1] && vertices[0] != vertices[2] && vertices[1] != vertices[2])
                    {
                        // All different
                        return 3;
                    }

                    if (vertices[0] == vertices[1] && vertices[0] == vertices[2] && vertices[1] == vertices[2])
                    {
                        // All equal
                        return 1;
                    }

                    return 2;

                default:
                    B3_ASSERT("Should never get here!" == null);
                    break;
            }

            return 0;
        }

        /// <summary>
        /// This checks if the cross product of two edges switches direction.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3CheckFastEdges(B3Transform xfA, Vector3 localEdgeA, B3Transform xfB, Vector3 localEdgeB, Vector3 axis0)
        {
            // By taking the local witness axes we make sure that we
            // get the correct orientations (e.g. if one axis was flipped)!
            Vector3 edgeA = b3RotateVector(xfA.q, localEdgeA);
            Vector3 edgeB = b3RotateVector(xfB.q, localEdgeB);
            Vector3 axis = b3Cross(edgeA, edgeB);
            return b3Dot(axis, axis0) < 0.0f;
        }

        public static B3SeparationFunction b3MakeSeparationFunction(B3SimplexCache cache, B3ShapeProxy[] proxyA, in B3Sweep sweepA,
            B3ShapeProxy[] proxyB, in B3Sweep sweepB, Vector3 worldNormal, float t1)
        {
            B3_ASSERT(1 <= cache.count && cache.count <= 3);
            B3_VALIDATE(b3IsNormalized(worldNormal));

            B3SeparationFunction fcn = default;
            fcn.proxyA = proxyA;
            fcn.proxyB = proxyB;
            fcn.sweepA = sweepA;
            fcn.sweepB = sweepB;
            fcn.type = B3SeparationType.b3_separationUnknown;

            Span<int> indexA = [cache.indexA[0], cache.indexA[1], cache.indexA[2]];
            Span<int> indexB = [cache.indexB[0], cache.indexB[1], cache.indexB[2]];

            int uniqueCountA = b3UniqueCount(cache.count, indexA);
            int uniqueCountB = b3UniqueCount(cache.count, indexB);

            B3Transform xfA1 = b3GetSweepTransform(sweepA, t1);
            B3Transform xfB1 = b3GetSweepTransform(sweepB, t1);

            B3Quat qA = xfA1.q;
            B3Quat qB = xfB1.q;

            // Minimize round-off
            Vector3 deltaP = b3Sub(xfB1.p, xfA1.p);

            switch (cache.count)
            {
                case 1:
                    {
                        // Witness is the world space direction
                        fcn.type = B3SeparationType.b3_separationVertices;
                        fcn.witness1 = worldNormal;
                    }
                    break;

                case 2:
                    {
                        if (uniqueCountA == 2 && uniqueCountB == 2)
                        {
                            // Edge/Edge
                            Vector3 vA1 = proxyA[0].points[indexA[0]];
                            Vector3 localEdgeA = b3Sub(proxyA[0].points[indexA[1]], vA1);
                            localEdgeA = b3Normalize(localEdgeA);
                            Vector3 edgeA = b3RotateVector(qA, localEdgeA);

                            Vector3 vB1 = proxyB[0].points[indexB[0]];
                            Vector3 localEdgeB = b3Sub(proxyB[0].points[indexB[1]], vB1);
                            localEdgeB = b3Normalize(localEdgeB);
                            Vector3 edgeB = b3RotateVector(qB, localEdgeB);

                            Vector3 axis = b3Cross(edgeA, edgeB);
                            float lengthSquared = b3LengthSquared(axis);

                            // Skip near parallel edges: |e1 x e1| = sin(alpha) * |e1| * |e2|
                            float kToleranceSquared = 0.05f * 0.05f;
                            if (lengthSquared < kToleranceSquared)
                            {
                                // The axis is not safe to normalize so we use a world axis instead!
                                fcn.type = B3SeparationType.b3_separationVertices;
                                fcn.witness1 = worldNormal;
                            }
                            else
                            {
                                Vector3 delta = b3Add(b3Sub(b3RotateVector(qB, vB1), b3RotateVector(qA, vA1)), deltaP);
                                if (b3Dot(delta, axis) < 0.0f)
                                {
                                    // Make axis point from A to B
                                    axis = b3Neg(axis);
                                    localEdgeB = b3Neg(localEdgeB);
                                }

                                // Check for possible sign flip in edge/edge cross product
                                B3Transform xfA2 = b3GetFinalSweepTransform(sweepA);
                                B3Transform xfB2 = b3GetFinalSweepTransform(sweepB);
                                bool fastEdges = b3CheckFastEdges(xfA2, localEdgeA, xfB2, localEdgeB, axis);
                                if (fastEdges == true)
                                {
                                    // Not safe to use local edges, fall back to initial world space axis instead
                                    fcn.type = B3SeparationType.b3_separationVertices;
                                    fcn.witness1 = b3Normalize(axis);
                                }
                                else
                                {
                                    // Edge cross product is safe. This converges faster than a fixed axis.
                                    fcn.type = B3SeparationType.b3_separationEdges;
                                    fcn.witness1 = localEdgeA;
                                    fcn.witness2 = localEdgeB;
                                }
                            }
                        }
                        else
                        {
                            B3_VALIDATE(b3IsNormalized(worldNormal));

                            // Vertex versus edge, use world axis witness
                            fcn.type = B3SeparationType.b3_separationVertices;
                            fcn.witness1 = worldNormal;
                        }
                    }
                    break;

                case 3:
                    {
                        if (uniqueCountA == 3)
                        {
                            Vector3 vA1 = proxyA[0].points[indexA[0]];
                            Vector3 vA2 = proxyA[0].points[indexA[1]];
                            Vector3 vA3 = proxyA[0].points[indexA[2]];
                            Vector3 localAxisA = b3Cross(b3Sub(vA2, vA1), b3Sub(vA3, vA1));
                            localAxisA = b3Normalize(localAxisA);
                            Vector3 axisA = b3RotateVector(qA, localAxisA);

                            Vector3 localPointA = b3MulSV(1.0f / 3.0f, b3Add(b3Add(vA1, vA2), vA3));
                            Vector3 localPointB = proxyB[0].points[indexB[0]];
                            Vector3 delta = b3Add(b3Sub(b3RotateVector(qB, localPointB), b3RotateVector(qA, localPointA)), deltaP);

                            if (b3Dot(delta, axisA) < 0.0f)
                            {
                                // Make axis point from A to B
                                localAxisA = b3Neg(localAxisA);
                            }

                            // Witness is the local plane of faceA
                            fcn.type = B3SeparationType.b3_separationFaceA;
                            fcn.witness1 = localAxisA;
                            fcn.witness2 = localPointA;
                        }
                        else if (uniqueCountB == 3)
                        {
                            Vector3 vB1 = proxyB[0].points[indexB[0]];
                            Vector3 vB2 = proxyB[0].points[indexB[1]];
                            Vector3 vB3 = proxyB[0].points[indexB[2]];
                            Vector3 localAxisB = b3Cross(b3Sub(vB2, vB1), b3Sub(vB3, vB1));
                            localAxisB = b3Normalize(localAxisB);
                            Vector3 axisB = b3RotateVector(qB, localAxisB);

                            Vector3 localPointA = proxyA[0].points[indexA[0]];
                            Vector3 localPointB = b3MulSV(1.0f / 3.0f, b3Add(b3Add(vB1, vB2), vB3));
                            Vector3 delta = b3Sub(b3Sub(b3RotateVector(qA, localPointA), b3RotateVector(qB, localPointB)), deltaP);

                            if (b3Dot(delta, axisB) < 0.0f)
                            {
                                // Make axis point from B to A
                                localAxisB = b3Neg(localAxisB);
                            }

                            // Witness is the local plane of faceB
                            fcn.type = B3SeparationType.b3_separationFaceB;
                            fcn.witness1 = localAxisB;
                            fcn.witness2 = localPointB;
                        }
                        else
                        {
                            B3_ASSERT(uniqueCountA == 2 && uniqueCountB == 2);

                            if (indexA[0] == indexA[1])
                            {
                                // Make first two indices are unique
                                indexA[1] = indexA[2];
                                B3_ASSERT(indexA[0] != indexA[1]);
                            }

                            Vector3 vA1 = proxyA[0].points[indexA[0]];
                            Vector3 vA2 = proxyA[0].points[indexA[1]];
                            Vector3 localEdgeA = b3Normalize(b3Sub(vA2, vA1));
                            Vector3 edgeA = b3RotateVector(qA, localEdgeA);

                            if (indexB[0] == indexB[1])
                            {
                                // Make first two indices are unique
                                indexB[1] = indexB[2];
                                B3_ASSERT(indexB[0] != indexB[1]);
                            }

                            Vector3 vB1 = proxyB[0].points[indexB[0]];
                            Vector3 vB2 = proxyB[0].points[indexB[1]];
                            Vector3 localEdgeB = b3Normalize(b3Sub(vB2, vB1));
                            Vector3 edgeB = b3RotateVector(qB, localEdgeB);

                            Vector3 axis = b3Cross(edgeA, edgeB);
                            float lengthSquared = b3LengthSquared(axis);

                            // Skip near parallel edges: |e1 x e1| = sin(alpha) * |e1| * |e2|
                            float kToleranceSquared = 0.005f * 0.005f;
                            if (lengthSquared < kToleranceSquared)
                            {
                                // The axis is not safe to normalize so we use a world axis instead!
                                fcn.type = B3SeparationType.b3_separationVertices;
                                fcn.witness1 = worldNormal;
                            }
                            else
                            {
                                Vector3 delta = b3Add(b3Sub(b3RotateVector(qB, vB1), b3RotateVector(qA, vA1)), deltaP);
                                if (b3Dot(delta, axis) < 0.0f)
                                {
                                    // Make axis point from A to B
                                    axis = b3Neg(axis);
                                    localEdgeB = b3Neg(localEdgeB);
                                }

                                // Check for possible sign flip in edge/edge cross product
                                B3Transform xfA2 = b3GetFinalSweepTransform(sweepA);
                                B3Transform xfB2 = b3GetFinalSweepTransform(sweepB);
                                bool fastEdges = b3CheckFastEdges(xfA2, localEdgeA, xfB2, localEdgeB, axis);
                                if (fastEdges)
                                {
                                    // Not safe to use local edges, fall back to initial world space axis instead
                                    fcn.type = B3SeparationType.b3_separationVertices;
                                    fcn.witness1 = b3Normalize(axis);
                                }
                                else
                                {
                                    // Edge cross product is safe. This converges faster than a fixed axis.
                                    fcn.type = B3SeparationType.b3_separationEdges;
                                    fcn.witness1 = localEdgeA;
                                    fcn.witness2 = localEdgeB;
                                }
                            }
                        }
                    }
                    break;

                default:
                    B3_ASSERT("Should never get here!" == null);
                    break;
            }

            return fcn;
        }

        public static float b3FindMinSeparation(ref B3SeparationFunction fcn, ref int indexA, ref int indexB, float t)
        {
            B3Transform xfA = b3GetSweepTransform(fcn.sweepA, t);
            B3Transform xfB = b3GetSweepTransform(fcn.sweepB, t);

            switch (fcn.type)
            {
                case B3SeparationType.b3_separationVertices:
                    {
                        Vector3 axis = fcn.witness1;

                        Vector3 localAxisA = b3InvRotateVector(xfA.q, axis);
                        Vector3 localAxisB = b3InvRotateVector(xfB.q, b3Neg(axis));

                        indexA = b3GetPointSupport(fcn.proxyA[0].points, fcn.proxyA[0].count, localAxisA);
                        indexB = b3GetPointSupport(fcn.proxyB[0].points, fcn.proxyB[0].count, localAxisB);

                        Vector3 deltaP = b3Sub(xfB.p, xfA.p);
                        Vector3 localPointA = fcn.proxyA[0].points[indexA];
                        Vector3 localPointB = fcn.proxyB[0].points[indexB];
                        Vector3 delta = b3Add(b3Sub(b3RotateVector(xfB.q, localPointB), b3RotateVector(xfA.q, localPointA)), deltaP);
                        return b3Dot(delta, axis);
                    }
                    break;

                case B3SeparationType.b3_separationEdges:
                    {
                        Vector3 edgeA = b3RotateVector(xfA.q, fcn.witness1);
                        Vector3 edgeB = b3RotateVector(xfB.q, fcn.witness2);
                        Vector3 axis = b3Cross(edgeA, edgeB);
                        B3_ASSERT(axis.X != 0.0f || axis.Y != 0.0f || axis.Z != 0.0f);
                        axis = b3Normalize(axis);

                        Vector3 axisA = b3InvRotateVector(xfA.q, axis);
                        indexA = b3GetPointSupport(fcn.proxyA[0].points, fcn.proxyA[0].count, axisA);

                        Vector3 axisB = b3InvRotateVector(xfB.q, axis);
                        indexB = b3GetPointSupport(fcn.proxyB[0].points, fcn.proxyB[0].count, b3Neg(axisB));

                        Vector3 deltaP = b3Sub(xfB.p, xfA.p);
                        Vector3 localPointA = fcn.proxyA[0].points[indexA];
                        Vector3 localPointB = fcn.proxyB[0].points[indexB];
                        Vector3 delta = b3Add(b3Sub(b3RotateVector(xfB.q, localPointB), b3RotateVector(xfA.q, localPointA)), deltaP);

                        return b3Dot(delta, axis);
                    }
                    break;

                case B3SeparationType.b3_separationFaceA:
                    {
                        Vector3 normal = b3RotateVector(xfA.q, fcn.witness1);
                        indexA = -1;
                        Vector3 pointA = b3TransformPoint(xfA, fcn.witness2);

                        Vector3 axisB = b3InvRotateVector(xfB.q, normal);
                        indexB = b3GetPointSupport(fcn.proxyB[0].points, fcn.proxyB[0].count, b3Neg(axisB));
                        Vector3 pointB = b3TransformPoint(xfB, fcn.proxyB[0].points[indexB]);

                        return b3Dot(b3Sub(pointB, pointA), normal);
                    }
                    break;

                case B3SeparationType.b3_separationFaceB:
                    {
                        Vector3 normal = b3RotateVector(xfB.q, fcn.witness1);

                        Vector3 axisA = b3InvRotateVector(xfA.q, normal);
                        indexA = b3GetPointSupport(fcn.proxyA[0].points, fcn.proxyA[0].count, b3Neg(axisA));
                        Vector3 pointA = b3TransformPoint(xfA, fcn.proxyA[0].points[indexA]);

                        indexB = -1;
                        Vector3 pointB = b3TransformPoint(xfB, fcn.witness2);

                        return b3Dot(b3Sub(pointA, pointB), normal);
                    }
                    break;

                default:
                    B3_ASSERT("Should never get here!" == null);
                    break;
            }

            return 0.0f;
        }

        public static float b3EvaluateSeparation(ref B3SeparationFunction fcn, int index1, int index2, float beta)
        {
            B3Transform transform1 = b3GetSweepTransform(fcn.sweepA, beta);
            B3Transform transform2 = b3GetSweepTransform(fcn.sweepB, beta);

            switch (fcn.type)
            {
                case B3SeparationType.b3_separationVertices:
                    {
                        Vector3 axis = fcn.witness1;

                        Vector3 point1 = b3TransformPoint(transform1, fcn.proxyA[0].points[index1]);
                        Vector3 point2 = b3TransformPoint(transform2, fcn.proxyB[0].points[index2]);

                        return b3Dot(b3Sub(point2, point1), axis);
                    }
                    break;

                case B3SeparationType.b3_separationEdges:
                    {
                        Vector3 edge1 = b3RotateVector(transform1.q, fcn.witness1);
                        Vector3 edge2 = b3RotateVector(transform2.q, fcn.witness2);
                        Vector3 axis = b3Cross(edge1, edge2);
                        axis = b3Normalize(axis);

                        Vector3 point1 = b3TransformPoint(transform1, fcn.proxyA[0].points[index1]);
                        Vector3 point2 = b3TransformPoint(transform2, fcn.proxyB[0].points[index2]);

                        return b3Dot(b3Sub(point2, point1), axis);
                    }
                    break;

                case B3SeparationType.b3_separationFaceA:
                    {
                        Vector3 axis = b3RotateVector(transform1.q, fcn.witness1);

                        Vector3 point1 = b3TransformPoint(transform1, fcn.witness2);
                        Vector3 point2 = b3TransformPoint(transform2, fcn.proxyB[0].points[index2]);

                        return b3Dot(b3Sub(point2, point1), axis);
                    }
                    break;

                case B3SeparationType.b3_separationFaceB:
                    {
                        Vector3 axis = b3RotateVector(transform2.q, fcn.witness1);

                        Vector3 point1 = b3TransformPoint(transform1, fcn.proxyA[0].points[index1]);
                        Vector3 point2 = b3TransformPoint(transform2, fcn.witness2);

                        return b3Dot(b3Sub(point1, point2), axis);
                    }
                    break;

                default:
                    B3_ASSERT("Should never get here!" == null);
                    break;
            }

            return 0.0f;
        }

        public static void b3ForceFixedAxis(ref B3SeparationFunction fcn, float beta)
        {
            B3_ASSERT(fcn.type == B3SeparationType.b3_separationEdges);

            B3Transform transform1 = b3GetSweepTransform(fcn.sweepA, beta);
            B3Transform transform2 = b3GetSweepTransform(fcn.sweepB, beta);

            Vector3 edge1 = b3RotateVector(transform1.q, fcn.witness1);
            Vector3 edge2 = b3RotateVector(transform2.q, fcn.witness2);
            Vector3 axis = b3Cross(edge1, edge2);
            axis = b3Normalize(axis);

            fcn.type = B3SeparationType.b3_separationVertices;
            fcn.witness1 = axis;
            fcn.witness2 = b3Vec3_zero;
        }

        /// <summary>
        /// Compute the upper bound on time before two shapes penetrate. Time is represented as
        /// a fraction between [0,tMax]. This uses a swept separating axis and may miss some intermediate,
        /// non-tunneling collisions. If you change the time interval, you should call this function
        /// again.
        /// </summary>
        public static B3TOIOutput b3TimeOfImpact(in B3TOIInput input)
        {
            B3TOIOutput output = default;

            // Set these to invalid values so they can be validated on exit
            output.state = B3TOIState.b3_toiStateUnknown;
            output.fraction = -1.0f;

            B3Sweep sweepA = input.sweepA;
            B3Sweep sweepB = input.sweepB;

            // Shift to origin
            Vector3 origin = sweepA.c1;
            sweepA.c1 = b3Vec3_zero;
            sweepA.c2 = b3Sub(sweepA.c2, origin);
            sweepB.c1 = b3Sub(sweepB.c1, origin);
            sweepB.c2 = b3Sub(sweepB.c2, origin);

            B3ShapeProxy proxyA = input.proxyA;
            B3ShapeProxy proxyB = input.proxyB;

            int maxPushBackIterations = proxyA.count + proxyB.count;
            float tMax = input.maxFraction;

            // Setup target distance and tolerance
            float linearSlop = B3_LINEAR_SLOP;
            float totalRadius = proxyA.radius + proxyB.radius;

            // Bring it to just touch then the contact will be made rigid in the solver.
            float target = b3MaxFloat(linearSlop, totalRadius);
            float tolerance = 0.25f * linearSlop;
            B3_ASSERT(target > tolerance);

            float t1 = 0.0f;
            int maxIterations = 25;
            int distanceIterations = 0;

            // Prepare input for distance query.
            B3SimplexCache cache = default;
            B3DistanceInput distanceInput = default;
            distanceInput.proxyA = proxyA;
            distanceInput.proxyB = proxyB;
            distanceInput.useRadii = false;

            // The outer loop progressively attempts to compute new separating axes.
            // This loop terminates when an axis is repeated (no progress is made).
            for (; ; )
            {
                // Get the distance between shapes. We can also use the results to get a separating axis.
                B3Transform xfA = b3GetSweepTransform(sweepA, t1);
                B3Transform xfB = b3GetSweepTransform(sweepB, t1);
                distanceInput.transform = b3InvMulTransforms(xfA, xfB);
                B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);
                output.distance = distanceOutput.distance;

                // The distance query runs in frame A, project the witness data back to the shifted world
                Vector3 worldNormal = b3RotateVector(xfA.q, distanceOutput.normal);
                Vector3 worldPointA = b3TransformPoint(xfA, distanceOutput.pointA);
                Vector3 worldPointB = b3TransformPoint(xfA, distanceOutput.pointB);

                output.distanceIterations += 1;
                distanceIterations += 1;

                // If the shapes are overlapped, we give up on continuous collision.
                if (distanceOutput.distance <= 0.0f)
                {
                    output.state = B3TOIState.b3_toiStateOverlapped;
                    output.fraction = 0.0f;

                    // Averaged hit point
                    Vector3 pA = b3MulAdd(worldPointA, proxyA.radius, worldNormal);
                    Vector3 pB = b3MulAdd(worldPointB, -proxyB.radius, worldNormal);
                    output.point = b3Lerp(pA, pB, 0.5f);
                    output.point = b3Add(output.point, origin);
                    output.normal = worldNormal;

                    break;
                }

                if (distanceOutput.distance <= target + tolerance)
                {
                    // Success!
                    output.state = B3TOIState.b3_toiStateHit;

                    // Averaged hit point
                    Vector3 pA = b3MulAdd(worldPointA, proxyA.radius, worldNormal);
                    Vector3 pB = b3MulAdd(worldPointB, -proxyB.radius, worldNormal);
                    output.point = b3Lerp(pA, pB, 0.5f);
                    output.point = b3Add(output.point, origin);
                    output.normal = worldNormal;
                    output.fraction = t1;
                    break;
                }

                if (distanceIterations == maxIterations)
                {
                    // Progress too slow. This can happen when a capsule rotates around a
                    // triangle vertex.
                    output.state = B3TOIState.b3_toiStateFailed;
                    output.fraction = t1;

                    // Averaged hit point
                    Vector3 pA = b3MulAdd(worldPointA, input.proxyA.radius, worldNormal);
                    Vector3 pB = b3MulAdd(worldPointB, -input.proxyB.radius, worldNormal);
                    output.point = b3Lerp(pA, pB, 0.5f);
                    output.point = b3Add(output.point, origin);
                    output.normal = worldNormal;
                    break;
                }

                // Initialize the separating axis.
                B3SeparationFunction function = b3MakeSeparationFunction(cache, new[] { proxyA }, sweepA, new[] { proxyB }, sweepB, worldNormal, t1);

                // todo this can give a negative value for diagonal edge contact on faces, typical GJK problem
                // to fix this I think the separation function would need to identify faces
                // SAT should give a closer result than GJK

                // Compute the TOI on the separating axis. We do this by successively resolving the deepest point.
                bool done = false;
                float t2 = tMax;
                int pushBackIterations = 0;
                for (; ; )
                {
                    int indexA = 0;
                    int indexB = 0;
                    float s2 = b3FindMinSeparation(ref function, ref indexA, ref indexB, t2);

                    // Dump the function seen by the root finder
                    // 			for ( int Step = 0; Step <= 100; ++Step )
                    // 				{
                    // 				float Alpha = 0.01f * Step;
                    // 				float Separation = Function.Evaluate( Index1, Index2, Alpha );
                    //
                    // 				b3Report( "s(%4.2g) = %g\n", Alpha, Separation );
                    // 				}

                    // Is the final configuration separated?
                    if (s2 - target > tolerance)
                    {
                        // Success!
                        output.state = B3TOIState.b3_toiStateSeparated;
                        output.fraction = input.maxFraction;
                        done = true;
                        break;
                    }

                    // Has the separation reached tolerance?
                    if (s2 >= target - tolerance)
                    {
                        // Advance the sweeps
                        t1 = t2;
                        break;
                    }

                    // Compute the initial separation of the witness points
                    float s1 = b3EvaluateSeparation(ref function, indexA, indexB, t1);

                    // Check for overlap. This might happen if the root finder runs out of iterations.
                    if (s1 < target - tolerance)
                    {
                        // Failed!
                        B3_VALIDATE(false);
                        output.state = B3TOIState.b3_toiStateFailed;
                        output.fraction = t1;
                        done = true;
                        break;
                    }

                    // Has the separation reached tolerance?
                    if (s1 <= target + tolerance)
                    {
                        // Success! t1 should hold the TOI (could be 0.0)
                        output.state = B3TOIState.b3_toiStateHit;
                        output.fraction = t1;
                        done = true;
                        break;
                    }

                    // Compute 1D root of: f(x) - target = 0
                    int rootIterationCount = 0;
                    int maxRootIterations = 50;
                    float a1 = t1;
                    float a2 = t2;
                    for (; ; )
                    {
                        // Use a mix of false position and bisection.
                        float t = 0.0f;
                        if ((rootIterationCount & 1) != 0)
                        {
                            // False position to improve convergence.
                            t = a1 + (target - s1) * (a2 - a1) / (s2 - s1);
                        }
                        else
                        {
                            // Bisection to guarantee progress.
                            t = 0.5f * (a1 + a2);
                        }

                        output.rootIterations += 1;
                        rootIterationCount += 1;

                        float s = b3EvaluateSeparation(ref function, indexA, indexB, t);

                        // Has the separation reached tolerance?
                        if (b3AbsFloat(s - target) <= tolerance)
                        {
                            // t2 holds a tentative value for t1
                            t2 = t;
                            break;
                        }

                        // Ensure we continue to bracket the root.
                        if (s > target)
                        {
                            a1 = t;
                            s1 = s;
                        }
                        else
                        {
                            a2 = t;
                            s2 = s;
                        }

                        if (rootIterationCount == maxRootIterations)
                        {
                            B3_VALIDATE(false);
                            break;
                        }
                    }

                    // Restart the inner loop if we have a failing edge case.
                    if (rootIterationCount == maxRootIterations - 1 && function.type == B3SeparationType.b3_separationEdges)
                    {
                        B3_VALIDATE(false);

                        rootIterationCount = 0;
                        t2 = input.maxFraction;
                        b3ForceFixedAxis(ref function, t1);
                        B3_ASSERT(function.type != B3SeparationType.b3_separationEdges);
                    }

                    output.pushBackIterations += 1;
                    pushBackIterations += 1;

                    if (pushBackIterations == maxPushBackIterations)
                    {
                        break;
                    }
                }

                if (done)
                {
                    // Averaged hit point
                    Vector3 pA = b3MulAdd(worldPointA, input.proxyA.radius, worldNormal);
                    Vector3 pB = b3MulAdd(worldPointB, -input.proxyB.radius, worldNormal);
                    output.point = b3Lerp(pA, pB, 0.5f);
                    output.point = b3Add(output.point, origin);
                    output.normal = worldNormal;
                    break;
                }
            }

            // It is expected that the state and fraction are set before reaching this
            B3_ASSERT(output.state != B3TOIState.b3_toiStateUnknown);
            B3_ASSERT(output.fraction >= 0.0f);

            return output;
        }
    }
}
