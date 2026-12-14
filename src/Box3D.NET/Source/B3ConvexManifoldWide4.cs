// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConvexManifoldWide8;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3ConvexManifoldWide4
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3RoundUpToSIMDWidth(int count)
        {
            return (count + B3_SIMD_WIDTH - 1) & ~(B3_SIMD_WIDTH - 1);
        }

        /// <summary>
        /// Transform a SoA point/normal stream (already split into X/Y/Z) by out = -(R*v (+t)).
        /// The inputs come straight from the hull's stored SoA arrays, so there's no transpose here.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3NegativeTransformFromSoA(B3Matrix3 R, Vector3 p, ReadOnlySpan<float> inX, ReadOnlySpan<float> inY,
            ReadOnlySpan<float> inZ, int n, Span<float> outX, Span<float> outY, Span<float> outZ, bool isPoint)
        {
            // row-column
            B3Vec3W4 r0 = new B3Vec3W4 { X = b3SplatW4(R.cx.X), Y = b3SplatW4(R.cy.X), Z = b3SplatW4(R.cz.X) };
            B3Vec3W4 r1 = new B3Vec3W4 { X = b3SplatW4(R.cx.Y), Y = b3SplatW4(R.cy.Y), Z = b3SplatW4(R.cz.Y) };
            B3Vec3W4 r2 = new B3Vec3W4 { X = b3SplatW4(R.cx.Z), Y = b3SplatW4(R.cy.Z), Z = b3SplatW4(R.cz.Z) };

            B3Vec3W4 t = new B3Vec3W4 { X = b3ZeroW4(), Y = b3ZeroW4(), Z = b3ZeroW4() };
            if (isPoint)
            {
                t = b3SplatVW4(p);
            }

            for (int i = 0; i < n; i += B3_SIMD_WIDTH)
            {
                B3Vec3W4 v = b3LoadVW4(in inX[i], in inY[i], in inZ[i]);

                // Rotate one vector per lane
                B3Vec3W4 @out = new B3Vec3W4 { X = b3DotW4(r0, v), Y = b3DotW4(r1, v), Z = b3DotW4(r2, v) };

                if (isPoint)
                {
                    @out = b3AddVW4(@out, t);
                }

                b3StoreVW4(ref outX[i], ref outY[i], ref outZ[i], b3NegVW4(@out));
            }
        }

        /// <summary>
        /// SIMD support point calculation using a SoA vertex array padded with repeats of the first vertex
        /// to a multiple of 8.
        ///
        /// This minimizes (bias - dot), where the caller is expected to provide a bias that makes this always positive.
        /// It can be direction dependent. The bias should be just big enough to ensure the value is positive because
        /// an excessive bias causes a precision loss in the support calculation.
        ///
        /// The vertex index is embedded in the low B3_HULL_BIT_COUNT mantissa bits of the value. By minimizing a value that
        /// is always positive, the minimum carries the smallest index so that padded SoA values will never win. This is the
        /// purpose of using the bias instead of maximizing the dot directly.
        ///
        /// The support is then recomputed exactly as dot(normal, vertex), without the embedded index.
        /// todo consider using this for GJK
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3GetSupportWide(Vector3 normal, ReadOnlySpan<float> vx, ReadOnlySpan<float> vy, ReadOnlySpan<float> vz, int n,
            float bias, ref float support, ref int vertexIndex)
        {
            B3Vec3W4 normalW = b3SplatVW4(normal);
            Vector128<float> biasV = b3SplatW4(bias);

            // Start the minimum at a large value.
            Vector128<float> minValue = b3SplatW4(float.PositiveInfinity);

            // Tail lanes hold vertex 0 with index bits >= vertexCount, so they never become the min value.
            for (int i = 0; i < n; i += B3_SIMD_WIDTH)
            {
                B3Vec3W4 v = b3LoadVW4(in vx[i], in vy[i], in vz[i]);
                Vector128<float> d = b3DotW4(normalW, v);

                // This is always positive.
                Vector128<float> value = b3SubW4(biasV, d);
                Vector128<float> augmentedValue = b3EmbedIndexW4(value, i, B3_HULL_BIT_COUNT);
                minValue = b3MinW4(minValue, augmentedValue);
            }

            // One horizontal min, the winning lane's value and index bits ride through.
            int vi = b3MinIndexW4(minValue, B3_HULL_BIT_COUNT);

            // Exact support for the chosen vertex.
            vertexIndex = vi;

            // Dot product
            support = normal.X * vx[vi] + normal.Y * vy[vi] + normal.Z * vz[vi];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetFaceSeparation(Vector3 direction, float planeSeparation, ReadOnlySpan<float> vx, ReadOnlySpan<float> vy,
            ReadOnlySpan<float> vz, int n, Vector3 center, Vector3 extents, ref int vertexIndex)
        {
            float bias = b3Dot(direction, center) + 1.0625f * b3Dot(b3Abs(direction), extents);
            float support = 0.0f;
            b3GetSupportWide(direction, vx, vy, vz, n, bias, ref support, ref vertexIndex);
            return planeSeparation - support;
        }

        /// <summary>
        /// Wide dot(n, d) for all face normals n of the hull, padded to the SIMD width.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3GetFaceDots(B3HullData hull, Vector3 d, Span<float> dots)
        {
            int faceStride = b3GetHullSoaStride(hull.faceCount);
            ReadOnlySpan<float> nx = b3GetHullSoaNormals(hull);
            ReadOnlySpan<float> ny = nx[faceStride..];
            ReadOnlySpan<float> nz = ny[faceStride..];

            B3Vec3W4 dW = b3SplatVW4(d);

            int wideFaceCount = b3RoundUpToSIMDWidth(hull.faceCount);
            for (int i = 0; i < wideFaceCount; i += B3_SIMD_WIDTH)
            {
                // dot product per lane
                Vector128<float> m = b3DotW4(b3LoadVW4(in nx[i], in ny[i], in nz[i]), dW);
                b3StoreW4(ref dots[i], m);
            }
        }

        /// <summary>
        /// Inscribed sphere edge test. https://box2d.org/posts/2026/09/inscribed-spheres/
        /// The implementation here is a mix of the versions from Cairn Overturf and Dirk Gregorius:
        /// https://gist.github.com/cairnc/dee7a2866da0709f2d9a77b6493b57b5
        /// https://gist.github.com/dgregorius/e6751b5c00937cd21af63cba3c53c861
        /// This benchmarks faster than the version from the blog post.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3TestEdgeCandidateSorted(float a1, float a2, float c, float bound)
        {
            // We want to maximize
            //
            //   f(t) = dot(d, nlerp(n1, n2, t))
            //
            // over t in [0, 1], where
            //
            //   a1 = dot(n1, d)
            //   a2 = dot(n2, d)
            //   c  = dot(n1, n2).
            //
            // The maximum can occur either at an endpoint or at an interior
            // critical point where f'(t) = 0.

            // Since the endpoint values are a1 and a2, only the larger endpoint
            // needs to be tested against the bound.
            float hi = b3MaxFloat(a1, a2);
            float lo = b3MinFloat(a1, a2);
            int exterior = hi >= bound ? 1 : 0;

            // Differentiating f(t) gives
            //
            //           a2 - c*a1 - (1 - c)*(a1 + a2)*t
            //   f'(t) = --------------------------------------
            //           ((1 - t)^2 + t^2 + 2*c*t*(1 - t))^(3/2)
            //
            // The denominator is positive and the numerator is linear in t.
            // An interior maximum therefore requires
            //
            //   f'(0) >= 0  ->  a2 >= c*a1
            //   f'(1) <= 0  ->  a1 >= c*a2.
            //
            // After sorting these become
            //
            //   hi >= c*lo
            //   lo >= c*hi.
            //
            // The second is always the stricter condition since
            //
            //   (hi - c*lo) - (lo - c*hi)
            //       = (1 + c)*(hi - lo) >= 0.
            //
            // Thus both conditions reduce to u >= 0.
            float u = lo - c * hi;
            int maxIsInterior = u >= 0.0f ? 1 : 0;

            // Solving f'(t) = 0 and evaluating f(t) at tmax gives
            //
            //   f(tmax)^2 =
            //       (a1^2 + a2^2 - 2*c*a1*a2) / (1 - c^2).
            //
            // After sorting,
            //
            //   hi^2 + lo^2 - 2*c*hi*lo
            //       = hi^2*(1 - c^2) + u^2.
            //
            // Let s = 1 - c^2 and rearrange f(tmax) >= bound:
            //
            //   u^2 >= (bound^2 - hi^2)*s.
            float s = 1.0f - c * c;
            float boundTerm = (bound - hi) * (bound + hi);
            float lhs = u * u;
            float rhs = boundTerm * s;
            int maxBeatsBound = lhs >= rhs ? 1 : 0;

            // The interior expression contains 1 - c^2 in its denominator.
            // When this approaches zero the arc is degenerate or ill-conditioned,
            // so conservatively keep the edge as a candidate.
            int nearlyParallel = s < B3_PARALLEL_TOL ? 1 : 0;

            int interior = maxIsInterior & (maxBeatsBound | nearlyParallel);

            return exterior | interior;
        }

        /// <summary>
        /// dot(n, otherCenter) - offset for all faces of the hull, padded to the SIMD width.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3GetFacePlaneSeparations(B3HullData hull, Vector3 otherCenter, Span<float> separations)
        {
            b3GetFaceDots(hull, otherCenter, separations);

            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);
            int faceCount = hull.faceCount;
            for (int i = 0; i < faceCount; ++i)
            {
                separations[i] -= planes[i].offset;
            }
        }

        /// <summary>
        /// Re-test edge candidates against the plane separations of a probe point on the other hull
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3FilterEdgeCandidates(B3HullData hull, ReadOnlySpan<float> planeSeparations, float bound, Span<int> edgeIndices, int count)
        {
            ReadOnlySpan<B3HullHalfEdge> halfEdges = b3GetHullEdges(hull);
            ReadOnlySpan<float> cosines = b3GetHullEdgeCosines(hull);
            int keptCount = 0;

            for (int k = 0; k < count; ++k)
            {
                int i = edgeIndices[k];
                int i1 = halfEdges[i].face;
                int i2 = halfEdges[i + 1].face;
                float c = cosines[i >> 1];
                edgeIndices[keptCount] = i;
                keptCount += b3TestEdgeCandidateSorted(planeSeparations[i1], planeSeparations[i2], c, bound);
            }

            return keptCount;
        }

        /// <summary>
        /// SIMD separating axis test based on an implementation developed by Cairn Overturf.
        /// See his article: https://cairnc.github.io/posts/improvements-to-the-separating-axis/
        /// </summary>
        public static B3AxisQuery b3ComputeSeparatingAxisW4(B3HullData hullA, B3HullData hullB, B3Transform xfB, bool earlyReturn)
        {
            B3Matrix3 R = b3MakeMatrixFromQuat(xfB.q);
            B3Matrix3 invR = b3Transpose(R);

            float speculativeDistance = B3_SPECULATIVE_DISTANCE;

            B3AxisQuery res = new B3AxisQuery
            {
                faceA = new B3SeparatingAxis
                {
                    normal = b3Vec3_zero,
                    separation = -float.PositiveInfinity,
                    indexA = B3_NULL_INDEX,
                    indexB = B3_NULL_INDEX,
                    type = B3SeparatingFeature.b3_faceAxisA,
                },
                faceB = new B3SeparatingAxis
                {
                    normal = b3Vec3_zero,
                    separation = -float.PositiveInfinity,
                    indexA = B3_NULL_INDEX,
                    indexB = B3_NULL_INDEX,
                    type = B3SeparatingFeature.b3_faceAxisB,
                },
                edge = new B3SeparatingAxis
                {
                    normal = b3Vec3_zero,
                    separation = -float.PositiveInfinity,
                    indexA = B3_NULL_INDEX,
                    indexB = B3_NULL_INDEX,
                    type = B3SeparatingFeature.b3_edgePairAxis,
                },
                separatedFeature = B3SeparatingFeature.b3_invalidAxis,
            };

            int faceCountA = hullA.faceCount;
            ReadOnlySpan<B3Plane> planesA = b3GetHullPlanes(hullA);

            int vertexStrideB = b3GetHullSoaStride(hullB.vertexCount);
            ReadOnlySpan<float> vxB = b3GetHullSoaVertices(hullB);
            ReadOnlySpan<float> vyB = vxB[vertexStrideB..];
            ReadOnlySpan<float> vzB = vyB[vertexStrideB..];
            int wideVertexCountB = b3RoundUpToSIMDWidth(hullB.vertexCount);

            Vector3 cB = b3AABB_Center(hullB.aabb);
            Vector3 hB = b3AABB_Extents(hullB.aabb);

            // The hulls have a precomputed inner radius and centroid.
            // A given axis cannot achieve a separation larger than:
            // dot(axis, centerB - centerA) - innerRadiusA - innerRadiusB
            // So this is the upper bound for the separation of a candidate axis.
            // An axis can be skipped if it has an upper bound that is less than the current
            // best separation. This lets me skip many of the candidates without computing
            // support points.

            Vector3 deltaCenter = b3Sub(b3Add(b3MulMV(R, hullB.center), xfB.p), hullA.center);
            float centerDistance = b3Length(deltaCenter);
            float radius = hullA.innerRadius + hullB.innerRadius;

            // Adjust the radius to ensure the best axis isn't skipped.
            float radiusBound = radius - (B3_LINEAR_SLOP + 0.001f * (centerDistance + radius));

            // Compute dot(normalA, centerDelta) for all face normals of hullA.
            B3FixedArray132<float> dotA = default;
            b3GetFaceDots(hullA, deltaCenter, dotA);

            // Find the face of hullA that most aligns with centerDelta.
            int seedIndexA = 0;
            float maxDotA = dotA[0];
            for (int i = 1; i < faceCountA; ++i)
            {
                if (dotA[i] > maxDotA)
                {
                    maxDotA = dotA[i];
                    seedIndexA = i;
                }
            }

            // Use the seed to get a lower bound on the separation for the faces of hullA.
            float floorA = -float.PositiveInfinity;
            float seedSeparationA = -float.PositiveInfinity;
            int seedVertexB = 0;
            if (earlyReturn)
            {
                B3Plane plane = planesA[seedIndexA];
                Vector3 direction = b3Neg(b3MulMV(invR, plane.normal));
                float planeSeparation = b3Dot(plane.normal, xfB.p) - plane.offset;
                seedSeparationA = b3GetFaceSeparation(direction, planeSeparation, vxB, vyB, vzB, wideVertexCountB, cB, hB, ref seedVertexB);
                floorA = b3MinFloat(seedSeparationA, speculativeDistance);
            }

            // Test A's face planes against B's vertices.
            for (int i = 0; i < faceCountA; ++i)
            {
                // The bound offset ensures the seed will be evaluated.
                if (dotA[i] - radiusBound < b3MaxFloat(floorA, res.faceA.separation))
                {
                    continue;
                }

                B3Plane plane = planesA[i];
                int vertexIndex = seedVertexB;
                float separation = seedSeparationA;

                // Avoid recomputing the seed face separation.
                if (earlyReturn == false || i != seedIndexA)
                {
                    Vector3 direction = b3Neg(b3MulMV(invR, plane.normal));
                    float planeSeparation = b3Dot(plane.normal, xfB.p) - plane.offset;
                    separation = b3GetFaceSeparation(direction, planeSeparation, vxB, vyB, vzB, wideVertexCountB, cB, hB, ref vertexIndex);
                }

                if (separation > res.faceA.separation)
                {
                    res.faceA.normal = plane.normal;
                    res.faceA.separation = separation;
                    res.faceA.indexA = i;
                    res.faceA.indexB = vertexIndex;
                    if (separation > speculativeDistance && earlyReturn)
                    {
                        res.separatedFeature = B3SeparatingFeature.b3_faceAxisA;
                        return res;
                    }
                }
            }

            B3_VALIDATE(res.faceA.indexA != B3_NULL_INDEX);

            int faceCountB = hullB.faceCount;
            ReadOnlySpan<B3Plane> planesB = b3GetHullPlanes(hullB);

            int vertexStrideA = b3GetHullSoaStride(hullA.vertexCount);
            ReadOnlySpan<float> vxA = b3GetHullSoaVertices(hullA);
            ReadOnlySpan<float> vyA = vxA[vertexStrideA..];
            ReadOnlySpan<float> vzA = vyA[vertexStrideA..];
            int wideVertexCountA = b3RoundUpToSIMDWidth(hullA.vertexCount);

            Vector3 cA = b3AABB_Center(hullA.aabb);
            Vector3 hA = b3AABB_Extents(hullA.aabb);

            // Similarly, find the face of hullB that most aligns with the vector pointing from centerB to centerA.
            B3FixedArray132<float> dotB = default;
            b3GetFaceDots(hullB, b3Neg(b3MulMV(invR, deltaCenter)), dotB);

            int seedIndexB = 0;
            float maxDotB = dotB[0];
            for (int i = 1; i < faceCountB; ++i)
            {
                if (dotB[i] > maxDotB)
                {
                    maxDotB = dotB[i];
                    seedIndexB = i;
                }
            }

            // Get a lower bound on the separation for the faces of hullB.
            float floorB = -float.PositiveInfinity;
            float seedSeparationB = -float.PositiveInfinity;
            int seedVertexA = 0;
            if (earlyReturn)
            {
                B3Plane plane = planesB[seedIndexB];
                Vector3 direction = b3Neg(b3MulMV(R, plane.normal));
                float planeSeparation = b3Dot(direction, xfB.p) - plane.offset;
                seedSeparationB = b3GetFaceSeparation(direction, planeSeparation, vxA, vyA, vzA, wideVertexCountA, cA, hA, ref seedVertexA);

                // Include the floor set by hull A faces.
                floorB = b3MaxFloat(seedSeparationB, res.faceA.separation);
                floorB = b3MinFloat(floorB, speculativeDistance);
            }

            // Test B's face planes against A's vertices.
            for (int i = 0; i < faceCountB; ++i)
            {
                if (dotB[i] - radiusBound < b3MaxFloat(floorB, res.faceB.separation))
                {
                    continue;
                }

                B3Plane plane = planesB[i];
                Vector3 direction = b3Neg(b3MulMV(R, plane.normal));
                int vertexIndex = seedVertexA;
                float separation = seedSeparationB;

                // Avoid recomputing the seed face separation.
                if (earlyReturn == false || i != seedIndexB)
                {
                    float planeSeparation = b3Dot(direction, xfB.p) - plane.offset;
                    separation = b3GetFaceSeparation(direction, planeSeparation, vxA, vyA, vzA, wideVertexCountA, cA, hA, ref vertexIndex);
                }

                if (separation > res.faceB.separation)
                {
                    res.faceB.normal = direction;
                    res.faceB.separation = separation;
                    res.faceB.indexA = vertexIndex;
                    res.faceB.indexB = i;
                    if (separation > speculativeDistance && earlyReturn)
                    {
                        res.separatedFeature = B3SeparatingFeature.b3_faceAxisB;
                        return res;
                    }
                }
            }

            // Transform B into A's space once, into SoA arrays. Extra space so tail can be set to zero.

            B3_VALIDATE(earlyReturn == false || centerDistance >= b3MaxFloat(res.faceA.separation, res.faceB.separation) + radiusBound);

            // Gather edges of A that can feasibly create a separating axis that beats the maximum face separation.
            int halfEdgeCountA = hullA.edgeCount;
            ReadOnlySpan<B3HullHalfEdge> halfEdgesA = b3GetHullEdges(hullA);
            B3FixedArray132<int> edgeIndicesA = default;
            int na = 0;

            int halfEdgeCountB = hullB.edgeCount;
            ReadOnlySpan<B3HullHalfEdge> halfEdgesB = b3GetHullEdges(hullB);
            B3FixedArray128<int> edgeIndicesB = default;
            int nb = 0;

            float maxFaceSeparation = b3MaxFloat(res.faceA.separation, res.faceB.separation);
            float boundSlack = radius - radiusBound;
            float thresholdA = earlyReturn ? maxFaceSeparation + hullB.innerRadius - boundSlack : -float.PositiveInfinity;
            float thresholdB = earlyReturn ? maxFaceSeparation + hullA.innerRadius - boundSlack : -float.PositiveInfinity;

            Vector3 centerBinA = b3Add(b3MulMV(R, hullB.center), xfB.p);
            Vector3 centerAinB = b3MulMV(invR, b3Sub(hullA.center, xfB.p));

            B3FixedArray132<float> planeDotA = default;
            B3FixedArray132<float> planeDotB = default;
            b3GetFacePlaneSeparations(hullA, centerBinA, planeDotA);
            b3GetFacePlaneSeparations(hullB, centerAinB, planeDotB);

            ReadOnlySpan<float> cosinesA = b3GetHullEdgeCosines(hullA);
            ReadOnlySpan<float> cosinesB = b3GetHullEdgeCosines(hullB);

            for (int i = 0; i < halfEdgeCountA; i += 2)
            {
                int i1 = halfEdgesA[i].face;
                int i2 = halfEdgesA[i + 1].face;
                float c = cosinesA[i >> 1];
                edgeIndicesA[na] = i;
                na += b3TestEdgeCandidateSorted(planeDotA[i1], planeDotA[i2], c, thresholdA);
            }

            for (int i = 0; i < halfEdgeCountB; i += 2)
            {
                int i1 = halfEdgesB[i].face;
                int i2 = halfEdgesB[i + 1].face;
                float c = cosinesB[i >> 1];
                edgeIndicesB[nb] = i;
                nb += b3TestEdgeCandidateSorted(planeDotB[i1], planeDotB[i2], c, thresholdB);
            }

            // Apply additional culling use the support points for the best face axes.
            // The support vertices of the best faces are points on the other hull, so an edge pair axis cannot
            // have a larger separation than the plane separation of these points over the arc of the edge.
            // This can slow down boxes so skip this if there are not enough edge candidates.
            if (earlyReturn && nb * ((na + 3) >> 2) >= B3_EDGE_PROBE_MIN_TESTS)
            {
                float probeBound = maxFaceSeparation - (0.1f * B3_LINEAR_SLOP + 0.001f * b3AbsFloat(centerDistance + radius));

                int vertexB = res.faceA.indexB != B3_NULL_INDEX ? res.faceA.indexB : seedVertexB;
                Vector3 probeB = new Vector3(vxB[vertexB], vyB[vertexB], vzB[vertexB]);
                b3GetFacePlaneSeparations(hullA, b3Add(b3MulMV(R, probeB), xfB.p), planeDotA);
                na = b3FilterEdgeCandidates(hullA, planeDotA, probeBound, edgeIndicesA, na);

                int vertexA = res.faceB.indexA != B3_NULL_INDEX ? res.faceB.indexA : seedVertexA;
                Vector3 probeA = new Vector3(vxA[vertexA], vyA[vertexA], vzA[vertexA]);
                b3GetFacePlaneSeparations(hullB, b3MulMV(invR, b3Sub(probeA, xfB.p)), planeDotB);
                nb = b3FilterEdgeCandidates(hullB, planeDotB, probeBound, edgeIndicesB, nb);
            }

            if (na == 0 || nb == 0)
            {
                // No edge candidates found.
                return res;
            }

            // The alignments below are not necessary, but they don't hurt.

            // B face normals in A space, negated.
            B3FixedArray132<float> bFNx = default;
            B3FixedArray132<float> bFNy = default;
            B3FixedArray132<float> bFNz = default;

            // B vertices in A space, negated.
            B3FixedArray132<float> bWx = default;
            B3FixedArray132<float> bWy = default;
            B3FixedArray132<float> bWz = default;

            int faceStrideB = b3GetHullSoaStride(faceCountB);
            ReadOnlySpan<float> nxB = b3GetHullSoaNormals(hullB);
            ReadOnlySpan<float> nyB = nxB[faceStrideB..];
            ReadOnlySpan<float> nzB = nyB[faceStrideB..];

            int wideFaceCountB = b3RoundUpToSIMDWidth(faceCountB);
            b3NegativeTransformFromSoA(R, xfB.p, nxB, nyB, nzB, wideFaceCountB, bFNx, bFNy, bFNz, false);
            b3NegativeTransformFromSoA(R, xfB.p, vxB, vyB, vzB, wideVertexCountB, bWx, bWy, bWz, true);

            // Per A edge data, already in A's space so just gathered. n0 and n1 are the two face
            // normals, d the edge vector av1-av0, v0 the first vertex. Tol is the
            // parallel edge tolerance, scaled by the edge length.
            B3FixedArray132<float> aN0x = default;
            B3FixedArray132<float> aN0y = default;
            B3FixedArray132<float> aN0z = default;
            B3FixedArray132<float> aN1x = default;
            B3FixedArray132<float> aN1y = default;
            B3FixedArray132<float> aN1z = default;
            // dir = av1 - av0
            B3FixedArray132<float> aDx = default;
            B3FixedArray132<float> aDy = default;
            B3FixedArray132<float> aDz = default;
            B3FixedArray132<float> aV0x = default;
            B3FixedArray132<float> aV0y = default;
            B3FixedArray132<float> aV0z = default;
            B3FixedArray132<float> aTol = default;

            float squaredTol = B3_PARALLEL_EDGE_TOL * B3_PARALLEL_EDGE_TOL;
            for (int k = 0; k < na; ++k)
            {
                ReadOnlySpan<B3HullHalfEdge> edge = halfEdgesA[edgeIndicesA[k]..];
                ref readonly B3HullHalfEdge twin = ref edge[1];

                Vector3 A = planesA[edge[0].face].normal;
                Vector3 B = planesA[twin.face].normal;
                aN0x[k] = A.X;
                aN0y[k] = A.Y;
                aN0z[k] = A.Z;
                aN1x[k] = B.X;
                aN1y[k] = B.Y;
                aN1z[k] = B.Z;

                int v0 = edge[0].origin;
                int v1 = twin.origin;

                aDx[k] = vxA[v1] - vxA[v0];
                aDy[k] = vyA[v1] - vyA[v0];
                aDz[k] = vzA[v1] - vzA[v0];
                aV0x[k] = vxA[v0];
                aV0y[k] = vyA[v0];
                aV0z[k] = vzA[v0];

                aTol[k] = squaredTol * (aDx[k] * aDx[k] + aDy[k] * aDy[k] + aDz[k] * aDz[k]);
            }

            // Zero the tail lanes.
            Vector128<float> zero = b3ZeroW4();
            B3Vec3W4 zeroV = new B3Vec3W4 { X = zero, Y = zero, Z = zero };
            b3StoreVW4(ref aN0x[na], ref aN0y[na], ref aN0z[na], zeroV);
            b3StoreVW4(ref aN1x[na], ref aN1y[na], ref aN1z[na], zeroV);
            b3StoreVW4(ref aDx[na], ref aDy[na], ref aDz[na], zeroV);
            b3StoreVW4(ref aV0x[na], ref aV0y[na], ref aV0z[na], zeroV);

            b3StoreW4(ref aTol[na], zero);

            float linearSlop = B3_LINEAR_SLOP;

            // The SIMD emulated version of this code is very slow. This is a purely scalar version
            // for platforms that don't have SIMD capability. It is much faster than SIMD emulation.
            // WARNING: this math needs to match the SIMD version for cross platform determinism.

            // CBA = C.dir, DBA = D.dir, where dir = B_x_A

            // ADC = n0.DC, BDC = n1.DC, where DC = D_x_C

            // Reject near parallel edges

            // t = -CBA / (DBA - CBA)

            // normal = lerp(t, C, D) = C + (D-C)*t

            // separation = -dot(normal, av0 + bv0)

            // Half edge index

            // This tolerance can skip edges shorter than 1cm.
            Vector128<float> EPS = b3SplatW4(-linearSlop * linearSlop);
            Vector128<float> INF = b3SplatW4(float.PositiveInfinity);

            for (int j = 0; j < nb; ++j)
            {
                ReadOnlySpan<B3HullHalfEdge> edge = halfEdgesB[edgeIndicesB[j]..];
                ref readonly B3HullHalfEdge twin = ref edge[1];
                int f0 = edge[0].face;
                int f1 = twin.face;
                int v0 = edge[0].origin;
                int v1 = twin.origin;

                Vector3 nC = new Vector3(bFNx[f0], bFNy[f0], bFNz[f0]);
                Vector3 nD = new Vector3(bFNx[f1], bFNy[f1], bFNz[f1]);
                Vector3 pB = new Vector3(bWx[v0], bWy[v0], bWz[v0]);
                Vector3 qB = new Vector3(bWx[v1], bWy[v1], bWz[v1]);

                B3Vec3W4 C = b3SplatVW4(nC);
                B3Vec3W4 D = b3SplatVW4(nD);
                B3Vec3W4 DC = b3SplatVW4(b3Sub(qB, pB));
                B3Vec3W4 bv0 = b3SplatVW4(pB);

                for (int i = 0; i < na; i += B3_SIMD_WIDTH)
                {
                    B3Vec3W4 n0 = b3LoadVW4(in aN0x[i], in aN0y[i], in aN0z[i]);
                    B3Vec3W4 n1 = b3LoadVW4(in aN1x[i], in aN1y[i], in aN1z[i]);
                    B3Vec3W4 d = b3LoadVW4(in aDx[i], in aDy[i], in aDz[i]);
                    B3Vec3W4 av0 = b3LoadVW4(in aV0x[i], in aV0y[i], in aV0z[i]);

                    Vector128<float> tol = b3LoadW4(in aTol[i]);

                    // CBA = C.dir, DBA = D.dir, where dir = B_x_A
                    Vector128<float> CBA = b3DotW4(C, d);
                    Vector128<float> DBA = b3DotW4(D, d);
                    // ADC = n0.DC, BDC = n1.DC, where DC = D_x_C
                    Vector128<float> ADC = b3DotW4(n0, DC);
                    Vector128<float> BDC = b3DotW4(n1, DC);

                    // Gauss map arc crossing test, CBA*DBA<eps and ADC*BDC<eps and CBA*BDC<eps
                    Vector128<float> m1 = b3LessThanW4(b3MulW4(CBA, DBA), EPS);
                    Vector128<float> m2 = b3LessThanW4(b3MulW4(ADC, BDC), EPS);
                    Vector128<float> m3 = b3LessThanW4(b3MulW4(CBA, BDC), EPS);

                    // Reject near parallel edges. The arc lerp is ill conditioned when both of B's normals are nearly
                    // perpendicular to edge A, a scale invariant sine threshold relative to the edge length.
                    Vector128<float> maxCD = b3MaxW4(b3MulW4(CBA, CBA), b3MulW4(DBA, DBA));
                    Vector128<float> notParallel = b3GreaterThanW4(maxCD, tol);
                    Vector128<float> mask = b3AndW4(b3AndW4(m1, m2), b3AndW4(m3, notParallel));

                    // Most A-edges fail the Gauss test, so skip the divide, sqrt and support work when no
                    // lane passed.
                    if (b3AnyTrueW4(mask) == false)
                    {
                        continue;
                    }

                    // t = -CBA / (DBA - CBA)
                    Vector128<float> t = b3DivW4(b3NegW4(CBA), b3SubW4(DBA, CBA));

                    // normal = lerp(t, C, D) = C + (D-C)*t
                    B3Vec3W4 n = b3MulAddSVW4(C, t, b3SubVW4(D, C));

                    // normalize
                    Vector128<float> len2 = b3DotW4(n, n);
                    Vector128<float> inv = b3DivW4(b3SplatW4(1.0f), b3SqrtW4(len2));
                    n = b3MulSVW4(inv, n);

                    // support = dot(normal, av0 + bv0)
                    Vector128<float> support = b3DotW4(b3AddVW4(av0, bv0), n);

                    // Lanes that fail the Gauss test can never win.
                    support = b3BlendW4(INF, support, mask);
                    Vector128<float> separation = b3NegW4(support);

                    // Test all supports against the running best at once. If none beats it, skip the
                    // store and scalar reduction.
                    Vector128<float> improves = b3GreaterThanW4(separation, b3SplatW4(res.edge.separation));
                    if (b3AnyTrueW4(improves) == false)
                    {
                        continue;
                    }

                    B3FixedArray4<float> sA = default;
                    B3FixedArray4<float> nxA = default;
                    B3FixedArray4<float> nyA = default;
                    B3FixedArray4<float> nzA = default;
                    b3StoreW4(ref sA[0], separation);
                    b3StoreVW4(ref nxA[0], ref nyA[0], ref nzA[0], n);

                    // Reduce in lane order so ties keep the first edge and the early out takes the first
                    // improving support below zero. Padded tail lanes carry +INF support, so they never
                    // update or index edges out of range.
                    for (int lane = 0; lane < B3_SIMD_WIDTH; lane++)
                    {
                        int ei = i + lane;
                        float s = sA[lane];
                        if (s > res.edge.separation)
                        {
                            res.edge.normal = new Vector3(nxA[lane], nyA[lane], nzA[lane]);
                            res.edge.separation = s;

                            // Half edge index
                            res.edge.indexA = edgeIndicesA[ei];
                            res.edge.indexB = edgeIndicesB[j];

                            if (s > speculativeDistance && earlyReturn)
                            {
                                res.separatedFeature = B3SeparatingFeature.b3_edgePairAxis;
                                return res;
                            }
                        }
                    }
                }
            }

            return res;
        }

        private const int B3_SIMD_WIDTH = 4;
    }
}
