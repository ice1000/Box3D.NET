// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConvexManifolds;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Manifolds;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.Test.HullTest;
using static Box3D.NET.Test.ManifoldTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class SatTest
    {
        public static readonly float kRoot2 = 1.41421356f;
        public static readonly Vector3 kAxisY = new Vector3(0.0f, 1.0f, 0.0f);
        public static readonly Vector3 kAxisZ = new Vector3(0.0f, 0.0f, 1.0f);
        public static uint g_seed = 987654321u;

        /// <summary>
        /// b3ComputeCosSin is a coarse rational approximation, so the fixtures build their rotations from
        /// libm to keep the analytic edge and face positions exact.
        /// </summary>
        public static B3Quat ExactQuat(Vector3 axis, float radians)
        {
            float half = 0.5f * radians;
            float s = MathF.Sin(half);
            return new B3Quat { v = new Vector3(s * axis.X, s * axis.Y, s * axis.Z), s = MathF.Cos(half) };
        }

        public static B3Transform ExactRotation(Vector3 axis, float radians)
        {
            return new B3Transform { p = b3Vec3_zero, q = ExactQuat(axis, radians) };
        }

        /// <summary>
        /// Directed separation along a unit axis n pointing from A to B. Positive means B clears A along n.
        /// This is the projection gap min over B minus max over A, which is exactly what a valid separating
        /// axis measures, so the winning face or edge axis must reproduce it.
        /// </summary>
        public static float SepAlong(B3HullData hullA, B3HullData hullB, B3Transform xfB, Vector3 n)
        {
            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA);
            float maxA = -float.MaxValue;
            for (int i = 0; i < hullA.vertexCount; ++i)
            {
                maxA = b3MaxFloat(maxA, b3Dot(n, pointsA[i]));
            }

            ReadOnlySpan<Vector3> pointsB = b3GetHullPoints(hullB);
            float minB = float.MaxValue;
            for (int i = 0; i < hullB.vertexCount; ++i)
            {
                minB = b3MinFloat(minB, b3Dot(n, b3TransformPoint(xfB, pointsB[i])));
            }

            return minB - maxA;
        }

        public static void TryAxis(B3HullData hullA, B3HullData hullB, B3Transform xfB, Vector3 n, ref float best, ref Vector3 bestNormal)
        {
            float s = SepAlong(hullA, hullB, xfB, n);
            if (s > best)
            {
                best = s;
                bestNormal = n;
            }
        }

        /// <summary>
        /// Brute force SAT. The maximum separation over every face normal and every edge cross product is
        /// the true answer the SIMD query has to match. Each undirected axis is tried both ways so the
        /// winner comes out oriented from A to B with no sign bookkeeping.
        /// </summary>
        public static float OracleSeparation(B3HullData hullA, B3HullData hullB, B3Transform xfB, ref Vector3 outNormal)
        {
            float best = -float.MaxValue;
            Vector3 bestNormal = Vector3.Zero;

            ReadOnlySpan<B3Plane> planesA = b3GetHullPlanes(hullA);
            for (int i = 0; i < hullA.faceCount; ++i)
            {
                TryAxis(hullA, hullB, xfB, planesA[i].normal, ref best, ref bestNormal);
                TryAxis(hullA, hullB, xfB, b3Neg(planesA[i].normal), ref best, ref bestNormal);
            }

            ReadOnlySpan<B3Plane> planesB = b3GetHullPlanes(hullB);
            for (int i = 0; i < hullB.faceCount; ++i)
            {
                Vector3 n = b3RotateVector(xfB.q, planesB[i].normal);
                TryAxis(hullA, hullB, xfB, n, ref best, ref bestNormal);
                TryAxis(hullA, hullB, xfB, b3Neg(n), ref best, ref bestNormal);
            }

            ReadOnlySpan<B3HullHalfEdge> edgesA = b3GetHullEdges(hullA);
            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA);
            ReadOnlySpan<B3HullHalfEdge> edgesB = b3GetHullEdges(hullB);
            ReadOnlySpan<Vector3> pointsB = b3GetHullPoints(hullB);

            // Half edges are stored as adjacent twin pairs, so the even index and its successor bound one edge.
            for (int i = 0; i < hullA.edgeCount; i += 2)
            {
                Vector3 dirA = b3Sub(pointsA[edgesA[i + 1].origin], pointsA[edgesA[i].origin]);
                for (int j = 0; j < hullB.edgeCount; j += 2)
                {
                    Vector3 dirB = b3RotateVector(xfB.q, b3Sub(pointsB[edgesB[j + 1].origin], pointsB[edgesB[j].origin]));
                    Vector3 cross = b3Cross(dirA, dirB);

                    // Near parallel edges give no useful axis and cannot be the true maximum.
                    if (b3Dot(cross, cross) < 1e-10f)
                    {
                        continue;
                    }

                    cross = b3Normalize(cross);
                    TryAxis(hullA, hullB, xfB, cross, ref best, ref bestNormal);
                    TryAxis(hullA, hullB, xfB, b3Neg(cross), ref best, ref bestNormal);
                }
            }

            outNormal = bestNormal;
            return best;
        }

        /// <summary>
        /// Two axis aligned cubes pushed apart along x. A's plus x face is the separating axis, the gap is
        /// large enough to trip the speculative early out, and the reference vertex on B is its minus x side.
        /// </summary>
        [Test]
        public static void FaceAxisASeparatedTest()
        {
            B3BoxHull hullA = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            B3Transform xfB = new B3Transform { p = new Vector3(1.2f, 0.0f, 0.0f), q = b3Quat_identity };
            B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
            B3SeparatingAxis q = b3GetBestAxis(aq);

            Assert.That(q.type == B3SeparatingFeature.b3_faceAxisA);
            Assert.That((q.separation - 0.2f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((q.normal.X - 1.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That(q.normal.Y, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(q.normal.Z, Is.InRange(-1e-6f, 1e-6f));

            ReadOnlySpan<B3Plane> planesA = b3GetHullPlanes(hullA.@base);
            Assert.That((planesA[q.indexA].normal.X - 1.0f), Is.InRange(-1e-6f, 1e-6f));

            ReadOnlySpan<Vector3> pointsB = b3GetHullPoints(hullB.@base);
            Assert.That((pointsB[q.indexB].X + 0.5f), Is.InRange(-1e-6f, 1e-6f));

            Assert.That((SepAlong(hullA.@base, hullB.@base, xfB, q.normal) - q.separation), Is.InRange(-1e-5f, 1e-5f));
        }

        /// <summary>
        /// A yawed 45 degrees about z so all of its faces sit oblique to x. Only B still has a face square to
        /// the gap, so the reference has to be B's minus x face. This is the case that ties when both hulls
        /// are aligned, and the tie is what a face A bias would hide.
        /// </summary>
        [Test]
        public static void FaceAxisBSeparatedTest()
        {
            B3BoxHull hullA = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisZ, 0.25f * B3_PI));
            B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            float aExtent = 0.5f * kRoot2;
            float gap = 0.2f;
            float d = aExtent + 0.5f + gap;
            B3Transform xfB = new B3Transform { p = new Vector3(d, 0.0f, 0.0f), q = b3Quat_identity };

            B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
            B3SeparatingAxis q = b3GetBestAxis(aq);

            Assert.That(q.type == B3SeparatingFeature.b3_faceAxisB);
            Assert.That((q.separation - gap), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((q.normal.X - 1.0f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(q.normal.Y, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(q.normal.Z, Is.InRange(-1e-5f, 1e-5f));

            ReadOnlySpan<B3Plane> planesB = b3GetHullPlanes(hullB.@base);
            Assert.That((planesB[q.indexB].normal.X + 1.0f), Is.InRange(-1e-5f, 1e-5f));

            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA.@base);
            Assert.That((pointsA[q.indexA].X - aExtent), Is.InRange(-1e-4f, 1e-4f));

            Assert.That((SepAlong(hullA.@base, hullB.@base, xfB, q.normal) - q.separation), Is.InRange(-1e-4f, 1e-4f));
        }

        /// <summary>
        /// Well beyond the speculative distance the face phase must report the axis and separation without
        /// running the edge phase. A sign slip in the early out would read as deep overlap.
        /// </summary>
        [Test]
        public static void FaceFarSeparatedTest()
        {
            B3BoxHull hullA = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            B3Transform xfB = new B3Transform { p = new Vector3(3.0f, 0.0f, 0.0f), q = b3Quat_identity };
            B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
            B3SeparatingAxis q = b3GetBestAxis(aq);

            Assert.That(q.type == B3SeparatingFeature.b3_faceAxisA);
            Assert.That((q.separation - 2.0f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((q.normal.X - 1.0f), Is.InRange(-1e-6f, 1e-6f));

            Vector3 oracleNormal = default;
            float oracleSep = OracleSeparation(hullA.@base, hullB.@base, xfB, ref oracleNormal);
            Assert.That((q.separation - oracleSep), Is.InRange(-1e-5f, 1e-5f));
        }

        /// <summary>
        /// The support bias is derived from each hull's AABB, not from an origin assumed to sit inside it. A
        /// box built far from its own local origin is the case the old diagonal bias got wrong. A is yawed
        /// and pushed out to x = 5, so the face B query has to run getSupport over vertices clustered near
        /// x = 5 and still pick the right one.
        /// </summary>
        [Test]
        public static void OffsetFaceAxisBTest()
        {
            float cx = 5.0f;
            B3Transform placeA = new B3Transform { p = new Vector3(cx, 0.0f, 0.0f), q = ExactQuat(kAxisZ, 0.25f * B3_PI) };
            B3BoxHull hullA = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, placeA);
            B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            float aExtent = cx + 0.5f * kRoot2;
            float gap = 0.2f;
            float d = aExtent + 0.5f + gap;
            B3Transform xfB = new B3Transform { p = new Vector3(d, 0.0f, 0.0f), q = b3Quat_identity };

            B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
            B3SeparatingAxis q = b3GetBestAxis(aq);

            Assert.That(q.type == B3SeparatingFeature.b3_faceAxisB);
            Assert.That((q.separation - gap), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((q.normal.X - 1.0f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(q.normal.Y, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(q.normal.Z, Is.InRange(-1e-5f, 1e-5f));

            ReadOnlySpan<B3Plane> planesB = b3GetHullPlanes(hullB.@base);
            Assert.That((planesB[q.indexB].normal.X + 1.0f), Is.InRange(-1e-5f, 1e-5f));

            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA.@base);
            Assert.That((pointsA[q.indexA].X - aExtent), Is.InRange(-1e-4f, 1e-4f));

            Vector3 oracleNormal = default;
            float oracleSep = OracleSeparation(hullA.@base, hullB.@base, xfB, ref oracleNormal);
            Assert.That((q.separation - oracleSep), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((SepAlong(hullA.@base, hullB.@base, xfB, q.normal) - q.separation), Is.InRange(-1e-4f, 1e-4f));
        }

        /// <summary>
        /// Cube A yawed 45 about y presents an edge along y at x = h*root2. Cube B rolled 45 about z presents
        /// an edge along z at x = -h*root2. Sliding B along x makes those edges the closest features, so the
        /// axis is x and the separation is d - root2. The sweep straddles contact into overlap while staying
        /// under the speculative distance, so no face axis can short circuit the edge phase. The overlap rows
        /// pin the maximum separation, which is where a premature edge early out shows up.
        /// </summary>
        [Test]
        public static void EdgePairSweepTest()
        {
            B3BoxHull hullA = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisY, 0.25f * B3_PI));
            B3BoxHull hullB = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisZ, 0.25f * B3_PI));

            Span<float> distances = [1.43f, 1.42f, kRoot2, 1.40f, 1.38f, 1.35f, 1.30f];

            for (int i = 0; i < (int)((ulong)(7 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float d = distances[i];
                float expected = d - kRoot2;

                B3Transform xfB = new B3Transform { p = new Vector3(d, 0.0f, 0.0f), q = b3Quat_identity };
                B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
                B3SeparatingAxis q = b3GetBestAxis(aq);

                Assert.That(q.type == B3SeparatingFeature.b3_edgePairAxis);
                Assert.That((q.separation - expected), Is.InRange(-1e-4f, 1e-4f));
                Assert.That((q.normal.X - 1.0f), Is.InRange(-1e-4f, 1e-4f));
                Assert.That(q.normal.Y, Is.InRange(-1e-4f, 1e-4f));
                Assert.That(q.normal.Z, Is.InRange(-1e-4f, 1e-4f));

                // Half edge indices are the even twin of each pair.
                Assert.That((q.indexA & 1) == 0);
                Assert.That((q.indexB & 1) == 0);

                Vector3 oracleNormal = default;
                float oracleSep = OracleSeparation(hullA.@base, hullB.@base, xfB, ref oracleNormal);
                Assert.That((q.separation - oracleSep), Is.InRange(-1e-4f, 1e-4f));
                Assert.That((SepAlong(hullA.@base, hullB.@base, xfB, q.normal) - q.separation), Is.InRange(-1e-4f, 1e-4f));
            }
        }

        public static float NextFloat(float lower, float upper)
        {
            g_seed = 1664525u * g_seed + 1013904223u;
            float t = (float)(g_seed >> 8) / (1 << 24);
            return lower + t * (upper - lower);
        }

        public static Vector3 NextDirection()
        {
            Vector3 v = new Vector3(NextFloat(-1.0f, 1.0f), NextFloat(-1.0f, 1.0f), NextFloat(-1.0f, 1.0f));
            return b3Normalize(v);
        }

        /// <summary>
        /// A wide net over randomly oriented box pairs, from clearly separated to deep overlap. The brute
        /// force oracle is the source of truth. Whatever axis the query returns it must be a unit vector that
        /// reproduces its own separation, it must not exceed the true maximum, and it must not fall short of
        /// it. The short fall bound is what a suboptimal edge pick trips. Thin boxes are mixed in because a
        /// crossed pair of long edges stays the axis of minimum penetration even deep in overlap, which is
        /// the hardest case for the edge phase.
        /// </summary>
        [Test]
        public static void SeparatingAxisOracleTest()
        {
            g_seed = 987654321u;

            int separated = 0;
            int penetrating = 0;
            int edgeWins = 0;
            float worstBandShortfall = 0.0f;
            float worstExcess = 0.0f;

            for (int i = 0; i < 4000; ++i)
            {
                Vector3 halfA = default;
                Vector3 halfB = default;
                float reach = 0.0f;

                if ((i & 1) != 0)
                {
                    // Thin crossed beams driven into deep overlap.
                    halfA = new Vector3(NextFloat(1.0f, 1.6f), NextFloat(0.08f, 0.15f), NextFloat(0.08f, 0.15f));
                    halfB = new Vector3(NextFloat(1.0f, 1.6f), NextFloat(0.08f, 0.15f), NextFloat(0.08f, 0.15f));
                    reach = NextFloat(0.0f, 0.4f);
                }
                else
                {
                    // Chunky boxes across the whole separated to overlapping range.
                    halfA = new Vector3(NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f));
                    halfB = new Vector3(NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f));
                    reach = NextFloat(0.0f, 1.7f);
                }

                // Rotate A in place so it stays centered on the origin, which keeps the support bias valid.
                B3BoxHull hullA = b3MakeTransformedBoxHull(halfA.X, halfA.Y, halfA.Z, ExactRotation(NextDirection(), NextFloat(0.0f, B3_PI)));
                B3BoxHull hullB = b3MakeBoxHull(halfB.X, halfB.Y, halfB.Z);

                B3Transform xfB = new B3Transform
                {
                    p = b3MulSV(reach, NextDirection()),
                    q = ExactQuat(NextDirection(), NextFloat(0.0f, B3_PI)),
                };

                B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
                B3SeparatingAxis q = b3GetBestAxis(aq);

                Vector3 oracleNormal = default;
                float oracleSep = OracleSeparation(hullA.@base, hullB.@base, xfB, ref oracleNormal);

                Assert.That((b3Length(q.normal) - 1.0f), Is.InRange(-1e-3f, 1e-3f));
                Assert.That((SepAlong(hullA.@base, hullB.@base, xfB, q.normal) - q.separation), Is.InRange(-2e-3f, 2e-3f));

                worstExcess = b3MaxFloat(worstExcess, q.separation - oracleSep);

                // Never overstate the true maximum. This holds on every path since the reported axis is real.
                Assert.That(q.separation <= oracleSep + 2e-3f);

                // The scan stops at the first axis that clears the speculative band, so a widely separated pair
                // reports some separating axis rather than the deepest one. That is all the collide path needs,
                // since past the band it drops the pair either way. Inside the band nothing stops the scan, so
                // the result there is the exhaustive maximum, and that is what a manifold gets built from.
                if (q.separation <= B3_SPECULATIVE_DISTANCE)
                {
                    worstBandShortfall = b3MaxFloat(worstBandShortfall, oracleSep - q.separation);

                    // A suboptimal axis pick lands a discrete step below the true maximum. The bound sits well
                    // under that step yet clear of the edge normalization noise floor near 6e-4.
                    Assert.That(q.separation >= oracleSep - 4e-3f);
                }

                if (oracleSep > 0.0f)
                {
                    separated += 1;
                }
                else
                {
                    penetrating += 1;
                }

                if (q.type == B3SeparatingFeature.b3_edgePairAxis)
                {
                    edgeWins += 1;
                }
            }

            Console.WriteLine($"    oracle: separated={separated} penetrating={penetrating} edgeWins={edgeWins} worstBandShortfall={worstBandShortfall} worstExcess={worstExcess}");

            // The sweep has to cover both regimes and actually drive the edge path.
            Assert.That(separated > 100);
            Assert.That(penetrating > 100);
            Assert.That(edgeWins > 20);
        }

        /// <summary>
        /// The oracle over hulls whose vertices sit far from their own local origin, which the AABB based
        /// bias must handle. Half the pairs offset A in its own frame, half offset B, and B is placed so the
        /// two centers land near each other across the separated to overlapping range. Any bias that assumed
        /// the origin was inside the hull would pick the wrong support and blow the separation.
        /// </summary>
        [Test]
        public static void OffsetHullOracleTest()
        {
            g_seed = 24681012u;

            int separated = 0;
            int penetrating = 0;
            int edgeWins = 0;
            float worstBandShortfall = 0.0f;
            float worstExcess = 0.0f;
            float worstConsistency = 0.0f;

            for (int i = 0; i < 3000; ++i)
            {
                Vector3 halfA = new Vector3(NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f));
                Vector3 halfB = new Vector3(NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f), NextFloat(0.3f, 0.8f));

                Vector3 offset = b3MulSV(NextFloat(2.0f, 6.0f), NextDirection());
                float reach = NextFloat(0.0f, 1.7f);
                Vector3 dir = NextDirection();

                B3BoxHull hullA = new B3BoxHull();
                B3BoxHull hullB = new B3BoxHull();
                B3Transform xfB = default;

                if ((i & 1) != 0)
                {
                    // A carries the offset in its own frame. B is centered and dropped near A's center.
                    B3Transform placeA = new B3Transform { p = offset, q = ExactQuat(NextDirection(), NextFloat(0.0f, B3_PI)) };
                    hullA = b3MakeTransformedBoxHull(halfA.X, halfA.Y, halfA.Z, placeA);
                    hullB = b3MakeBoxHull(halfB.X, halfB.Y, halfB.Z);
                    xfB = new B3Transform { p = b3MulAdd(offset, reach, dir), q = ExactQuat(NextDirection(), NextFloat(0.0f, B3_PI)) };
                }
                else
                {
                    // B carries the offset in its own frame. Place it so its world center lands near the origin.
                    B3Quat qB = ExactQuat(NextDirection(), NextFloat(0.0f, B3_PI));
                    hullA = b3MakeBoxHull(halfA.X, halfA.Y, halfA.Z);
                    hullB = b3MakeOffsetBoxHull(halfB.X, halfB.Y, halfB.Z, offset);
                    xfB = new B3Transform { p = b3Sub(b3MulSV(reach, dir), b3RotateVector(qB, offset)), q = qB };
                }

                B3AxisQuery aq = b3ComputeSeparatingAxis(hullA.@base, hullB.@base, xfB, true);
                B3SeparatingAxis q = b3GetBestAxis(aq);

                Vector3 oracleNormal = default;
                float oracleSep = OracleSeparation(hullA.@base, hullB.@base, xfB, ref oracleNormal);

                float consistency = b3AbsFloat(SepAlong(hullA.@base, hullB.@base, xfB, q.normal) - q.separation);
                worstConsistency = b3MaxFloat(worstConsistency, consistency);
                worstExcess = b3MaxFloat(worstExcess, q.separation - oracleSep);

                // Consistency is the sharp bias check: a wrong support pick on an offset hull would throw the
                // returned normal off its own separation by a vertex spacing, not a noise floor. It holds on
                // every path, early out or not, so it stays unconditional. The oracle bounds are looser since
                // differencing coordinates out at radius six costs a few more digits.
                Assert.That((b3Length(q.normal) - 1.0f), Is.InRange(-1e-3f, 1e-3f));
                Assert.That(consistency < 1e-3f);
                Assert.That(q.separation <= oracleSep + 3e-3f);

                // Only the in band result feeds a manifold, and only there does the scan run to completion.
                if (q.separation <= B3_SPECULATIVE_DISTANCE)
                {
                    worstBandShortfall = b3MaxFloat(worstBandShortfall, oracleSep - q.separation);
                    Assert.That(q.separation >= oracleSep - 8e-3f);
                }

                if (oracleSep > 0.0f)
                {
                    separated += 1;
                }
                else
                {
                    penetrating += 1;
                }

                if (q.type == B3SeparatingFeature.b3_edgePairAxis)
                {
                    edgeWins += 1;
                }
            }

            Console.WriteLine($"    offset: separated={separated} penetrating={penetrating} edgeWins={edgeWins} worstBandShortfall={worstBandShortfall} worstExcess={worstExcess} worstConsistency={worstConsistency}");

            Assert.That(separated > 100);
            Assert.That(penetrating > 100);
            Assert.That(edgeWins > 20);
        }
    }
}
