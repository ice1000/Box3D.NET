// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConvexManifolds;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3TriangleManifolds;
using static Box3D.NET.Test.HullTest;
using static Box3D.NET.Test.SatTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class ManifoldTest
    {
        public static readonly float kRoot2 = 1.41421356f;
        public static readonly float kHalfRoot2 = 0.70710678f;
        public static readonly Vector3 kAxisX = new Vector3(1.0f, 0.0f, 0.0f);
        public static readonly Vector3 kAxisY = new Vector3(0.0f, 1.0f, 0.0f);
        public static readonly Vector3 kAxisZ = new Vector3(0.0f, 0.0f, 1.0f);
        public static Vector3[] kTiltAxes = [new Vector3(0.57735027f, 0.57735027f, 0.57735027f), new Vector3(0.70710678f, 0.0f, 0.70710678f), new Vector3(0.26726124f, 0.53452248f, 0.80178373f), new Vector3(-0.48507125f, 0.72760688f, -0.48507125f)];

        /// <summary>
        /// Angles that straddle the 0.005 rejection threshold
        /// </summary>
        public static float[] kTiltAngles = [0.0f, 1e-7f, 1e-6f, 1e-5f, 1e-4f, 1e-3f, 0.004f, 0.005f, 0.006f, 0.01f, 0.05f];

        /// <summary>
        /// A cube corner is root3/2 from the center of rotation
        /// </summary>
        public static readonly float kHalfDiagonal = 0.87f;
        public static uint g_seed = 12345;

        /// <summary>
        /// b3ComputeCosSin is a rational approximation good to about 1e-3. That is coarse enough to
        /// shift an edge off the position the analytic result expects, so these fixtures need libm.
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
        /// Cube A yawed 45 degrees presents an edge along y at x = +h*root2.
        /// Cube B rolled 45 degrees presents an edge along z at x = -h*root2.
        /// Sliding B along x makes those two edges the closest features, so the axis of minimum
        /// penetration is x, the separation is d - 2*h*root2 and the contact point sits at x = d/2.
        /// Both hulls are far from a face axis here, which keeps the edge query in charge.
        /// </summary>
        public static void MakeCrossedEdgeHulls(B3BoxHull hullA, B3BoxHull hullB, float halfWidth)
        {
            hullA.CopyFrom(b3MakeTransformedBoxHull(halfWidth, halfWidth, halfWidth, ExactRotation(kAxisY, 0.25f * B3_PI)));
            hullB.CopyFrom(b3MakeTransformedBoxHull(halfWidth, halfWidth, halfWidth, ExactRotation(kAxisZ, 0.25f * B3_PI)));
        }

        public static B3Transform SlideX(float x)
        {
            return new B3Transform { p = new Vector3(x, 0.0f, 0.0f), q = b3Quat_identity };
        }

        public static B3Transform SlideY(float y)
        {
            return new B3Transform { p = new Vector3(0.0f, y, 0.0f), q = b3Quat_identity };
        }

        public static float MinSeparation(in B3LocalManifold manifold)
        {
            float minSeparation = float.MaxValue;
            for (int i = 0; i < manifold.pointCount; ++i)
            {
                minSeparation = b3MinFloat(minSeparation, manifold.points[i].separation);
            }

            return minSeparation;
        }

        /// <summary>
        /// The edge pair axis is built by intersecting the two Gauss map arcs. Walk the crossed edges from
        /// speculative contact into deep overlap and check the axis, the separation and the point.
        /// </summary>
        [Test]
        public static void CrossedEdgeTest()
        {
            B3BoxHull hullA = new B3BoxHull();
            B3BoxHull hullB = new B3BoxHull();
            MakeCrossedEdgeHulls(hullA, hullB, 0.5f);

            Span<float> distances = [1.42f, kRoot2, 1.41f, 1.3f];

            for (int i = 0; i < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float d = distances[i];
                float expected = d - kRoot2;

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = default;
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, SlideX(d), ref cache);

                Assert.That(manifold.pointCount == 1);
                Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
                Assert.That((manifold.normal.X - 1.0f), Is.InRange(-1e-6f, 1e-6f));
                Assert.That(manifold.normal.Y, Is.InRange(-1e-6f, 1e-6f));
                Assert.That(manifold.normal.Z, Is.InRange(-1e-6f, 1e-6f));
                Assert.That((manifold.points[0].separation - expected), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.points[0].point.X - 0.5f * d), Is.InRange(-1e-5f, 1e-5f));
                Assert.That(manifold.points[0].point.Y, Is.InRange(-1e-5f, 1e-5f));
                Assert.That(manifold.points[0].point.Z, Is.InRange(-1e-5f, 1e-5f));

                // The forced edge query must agree with what the full solver chose
                B3LocalManifold manual = default;
                manual.points = points;
                B3SATCache manualCache = new B3SATCache { type = (byte)B3SeparatingFeature.b3_manualEdgePairAxis };
                b3CollideHulls(ref manual, 8, hullA.@base, hullB.@base, SlideX(d), ref manualCache);

                Assert.That(manual.pointCount == 1);
                Assert.That((manual.points[0].separation - expected), Is.InRange(-1e-5f, 1e-5f));
            }

            // Beyond the speculative distance the query reports the axis without building a contact.
            // The axis carries its own orientation now, so a sign error here would read as deep overlap.
            {
                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = default;
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, SlideX(1.5f), ref cache);

                Assert.That(manifold.pointCount == 0);
                Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
                Assert.That((cache.separation - (1.5f - kRoot2)), Is.InRange(-1e-5f, 1e-5f));
            }
        }

        /// <summary>
        /// The parallel edge rejection compares dot products against the edge length, so it is a sine
        /// threshold and must hold at any size.
        /// </summary>
        [Test]
        public static void EdgeAxisScaleTest()
        {
            Span<float> scales = [100.0f, 1.0f, 0.2f];

            for (int i = 0; i < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float s = scales[i];
                B3BoxHull hullA = new B3BoxHull();
                B3BoxHull hullB = new B3BoxHull();
                MakeCrossedEdgeHulls(hullA, hullB, 0.5f * s);

                float expected = -0.002f;
                float d = s * kRoot2 + expected;

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = default;
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, SlideX(d), ref cache);

                // Differencing coordinates of magnitude d costs precision proportional to the scale
                float tolerance = 1e-5f * s + 1e-6f;

                Assert.That(manifold.pointCount == 1);
                Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
                Assert.That((manifold.normal.X - 1.0f), Is.InRange(-1e-6f, 1e-6f));
                Assert.That((manifold.points[0].separation - expected), Is.InRange(-tolerance, tolerance));
                Assert.That((manifold.points[0].point.X - 0.5f * d), Is.InRange(-tolerance, tolerance));
                Assert.That(manifold.points[0].point.Y, Is.InRange(-tolerance, tolerance));
                Assert.That(manifold.points[0].point.Z, Is.InRange(-tolerance, tolerance));
            }
        }

        /// <summary>
        /// The cached edge pair rebuilds the axis without a fresh query. An untouched cache proves the
        /// cached branch answered rather than falling through to the full SAT.
        /// </summary>
        [Test]
        public static void EdgeCacheTest()
        {
            B3BoxHull hullA = new B3BoxHull();
            B3BoxHull hullB = new B3BoxHull();
            MakeCrossedEdgeHulls(hullA, hullB, 0.5f);

            B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
            B3LocalManifold manifold = default;
            manifold.points = points;
            B3SATCache cache = default;

            b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, SlideX(1.41f), ref cache);
            Assert.That(manifold.pointCount == 1);
            Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
            // Cached edges are the even half of each twin pair
            Assert.That((cache.indexA & 1) == 0 && cache.indexA < hullA.@base.edgeCount);
            Assert.That((cache.indexB & 1) == 0 && cache.indexB < hullB.@base.edgeCount);

            float seededSeparation = cache.separation;
            Assert.That((seededSeparation - (1.41f - kRoot2)), Is.InRange(-1e-5f, 1e-5f));

            // Small motion, the cached features still describe the contact
            b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, SlideX(1.4105f), ref cache);
            Assert.That(manifold.pointCount == 1);
            Assert.That(cache.separation == seededSeparation);
            Assert.That((manifold.points[0].separation - (1.4105f - kRoot2)), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((manifold.normal.X - 1.0f), Is.InRange(-1e-6f, 1e-6f));

            // Jump past the speculative distance. The cached axis alone must report the separation.
            b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, SlideX(1.5f), ref cache);
            Assert.That(manifold.pointCount == 0);
            Assert.That(cache.separation == seededSeparation);
        }

        /// <summary>
        /// Sliding B along the direction of edge A walks the closest point off the end of the segment.
        /// </summary>
        [Test]
        public static void EdgeEndpointTest()
        {
            B3BoxHull hullA = new B3BoxHull();
            B3BoxHull hullB = new B3BoxHull();
            MakeCrossedEdgeHulls(hullA, hullB, 0.5f);

            float d = 1.41f;
            float expected = d - kRoot2;

            // Just inside the end of edge A
            {
                B3Transform transform = new B3Transform { p = new Vector3(d, 0.49f, 0.0f), q = b3Quat_identity };
                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = new B3SATCache { type = (byte)B3SeparatingFeature.b3_manualEdgePairAxis };
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                Assert.That(manifold.pointCount == 1);
                Assert.That((manifold.points[0].separation - expected), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.points[0].point.Y - 0.49f), Is.InRange(-1e-5f, 1e-5f));
            }

            // Off the end. The edge pair no longer describes a contact, so the builder rejects it and
            // clears the cache rather than clamping to a point that is not on the hulls.
            {
                B3Transform transform = new B3Transform { p = new Vector3(d, 0.55f, 0.0f), q = b3Quat_identity };
                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = new B3SATCache { type = (byte)B3SeparatingFeature.b3_manualEdgePairAxis };
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                Assert.That(manifold.pointCount == 0);
                Assert.That(cache.type == (int)B3SeparatingFeature.b3_invalidAxis);

                // The true gap is a vertex to edge distance well past the speculative distance
                B3SATCache freshCache = default;
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref freshCache);
                Assert.That(manifold.pointCount == 0);
                Assert.That(freshCache.separation > 0.0f);
            }
        }

        /// <summary>
        /// Cubes stacked face to face and tipped by a hair. A third of the edge pairs are then nearly
        /// parallel, the angle between them is at the noise floor and the arc intersection carries no
        /// information. The face contact has to survive that untouched.
        /// </summary>
        [Test]
        public static void ParallelEdgeTest()
        {
            B3BoxHull hullA = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            float overlap = 0.01f;

            for (int i = 0; i < (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++i)
            {
                for (int j = 0; j < (int)((ulong)(11 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    float angle = kTiltAngles[j];
                    B3Transform transform = new B3Transform { p = new Vector3(0.0f, 1.0f - overlap, 0.0f), q = ExactQuat(kTiltAxes[i], angle) };

                    B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                    B3LocalManifold manifold = default;
                    manifold.points = points;
                    B3SATCache cache = default;
                    b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                    Assert.That(4 <= manifold.pointCount && manifold.pointCount <= B3_MAX_MANIFOLD_POINTS);
                    Assert.That(cache.type == (int)B3SeparatingFeature.b3_faceAxisA || cache.type == (int)B3SeparatingFeature.b3_faceAxisB);
                    Assert.That(b3Dot(manifold.normal, kAxisY) > 0.998f);

                    // The tilt can only lift or sink a face point by the length of the arc it sweeps
                    float bound = kHalfDiagonal * angle + 1e-5f;
                    for (int k = 0; k < manifold.pointCount; ++k)
                    {
                        Assert.That((manifold.points[k].separation + overlap), Is.InRange(-bound, bound));
                    }
                }
            }
        }

        /// <summary>
        /// Same stack, but force the edge query to answer. With the edges exactly parallel no pair forms a
        /// Minkowski face at all, and once a pair does form its separation can never be positive because
        /// the hulls overlap.
        /// </summary>
        [Test]
        public static void ParallelEdgeManualTest()
        {
            B3BoxHull hullA = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            float overlap = 0.01f;

            for (int i = 0; i < (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++i)
            {
                for (int j = 0; j < (int)((ulong)(11 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    float angle = kTiltAngles[j];
                    B3Transform transform = new B3Transform { p = new Vector3(0.0f, 1.0f - overlap, 0.0f), q = ExactQuat(kTiltAxes[i], angle) };

                    B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                    B3LocalManifold manifold = default;
                    manifold.points = points;
                    B3SATCache cache = new B3SATCache { type = (byte)B3SeparatingFeature.b3_manualEdgePairAxis };
                    b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                    if (angle == 0.0f)
                    {
                        // Every pair is parallel so the query finds nothing and leaves the cache alone
                        Assert.That(manifold.pointCount == 0);
                        Assert.That(cache.type == (int)B3SeparatingFeature.b3_manualEdgePairAxis);
                        continue;
                    }

                    // The closest points can fall off the ends of the segments
                    if (manifold.pointCount == 0)
                    {
                        continue;
                    }

                    Assert.That(manifold.pointCount == 1);
                    Assert.That(b3Dot(manifold.normal, kAxisY) > 0.99f);

                    float separation = manifold.points[0].separation;
                    Assert.That(separation <= 0.0f);
                    Assert.That(separation >= -overlap - kHalfDiagonal * angle - 1e-4f);
                }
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
        /// Overlapping hulls admit no separating axis, so an edge separation that comes back positive is
        /// always noise. It shows up as a manifold with no points, which the solver reads as no contact.
        /// </summary>
        [Test]
        public static void OverlapNeverEmptyTest()
        {
            B3BoxHull hullA = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BoxHull hullB = b3MakeBoxHull(0.4f, 0.6f, 0.5f);

            for (int i = 0; i < 2000; ++i)
            {
                Vector3 axis = NextDirection();

                // Half the samples are nearly aligned, where the edge cross products are smallest
                float angle = (i & 1) != 0 ? NextFloat(-0.01f, 0.01f) : NextFloat(-B3_PI, B3_PI);

                // Shorter than the smallest half width, so the center of B is inside A
                Vector3 offset = b3MulSV(0.4f, NextDirection());

                B3Transform transform = new B3Transform { p = offset, q = ExactQuat(axis, angle) };

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = default;
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                Assert.That(manifold.pointCount > 0);
                Assert.That((b3Length(manifold.normal) - 1.0f), Is.InRange(-1e-5f, 1e-5f));

                // Clipping keeps points that are separated, but the deepest one must penetrate
                Assert.That(MinSeparation(manifold) < 0.0f);
            }
        }

        /// <summary>
        /// A cube pitched 45 degrees rests on an edge along x at y = -h*root2. The two faces meeting there
        /// have normals (0,-r,r) and (0,-r,-r), so the arc between them spans the whole lower quadrant.
        /// A triangle edge crossing under it at an angle picks out an interior point of that arc, which is
        /// where a wrong lerp parameter would show up.
        /// </summary>
        [Test]
        public static void TriangleEdgeTest()
        {
            float beta = 20.0f * B3_PI / 180.0f;
            float gamma = 30.0f * B3_PI / 180.0f;

            B3BoxHull hull = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisX, 0.25f * B3_PI));

            // Tipping the triangle plane about z keeps its normal off the hull edge, which the Minkowski
            // test needs. Tipping the edge within that plane moves the arc intersection off the midpoint.
            Vector3 triNormal = new Vector3(MathF.Sin(beta), MathF.Cos(beta), 0.0f);
            Vector3 triEdge = new Vector3(MathF.Sin(gamma) * MathF.Cos(beta), -MathF.Sin(gamma) * MathF.Sin(beta), MathF.Cos(gamma));

            // Perpendicular to both edges and pointing out of the hull
            Vector3 axis = b3Normalize(b3Cross(kAxisX, triEdge));
            Vector3 hullPoint = new Vector3(0.0f, -kHalfRoot2, 0.0f);

            Span<float> gaps = [0.03f, 0.01f, 0.0f, -0.01f, -0.1f];

            for (int i = 0; i < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float gap = gaps[i];
                Vector3 trianglePoint = b3MulAdd(hullPoint, gap, axis);

                Vector3 v1 = b3MulAdd(trianglePoint, -1.0f, triEdge);
                Vector3 v2 = b3MulAdd(trianglePoint, 1.0f, triEdge);
                Vector3 v3 = b3MulAdd(v1, 1.5f, b3Cross(triNormal, triEdge));

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = new B3SATCache { type = (byte)B3SeparatingFeature.b3_manualEdgePairAxis };
                b3CollideTriangleAndHull(ref manifold, 8, v1, v2, v3, hull.@base, ref cache, true);

                Vector3 expectedNormal = b3Neg(axis);
                Vector3 expectedPoint = b3MulAdd(hullPoint, 0.5f * gap, axis);

                Assert.That(manifold.pointCount == 1);
                Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
                Assert.That((manifold.normal.X - expectedNormal.X), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.normal.Y - expectedNormal.Y), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.normal.Z - expectedNormal.Z), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.points[0].separation - gap), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.points[0].point.X - expectedPoint.X), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.points[0].point.Y - expectedPoint.Y), Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.points[0].point.Z - expectedPoint.Z), Is.InRange(-1e-5f, 1e-5f));
            }

            // The tipped triangle plane buries a corner of the hull, so neither face axis separates and
            // the edge axis has to carry the speculative cull on its own.
            Span<float> culled = [0.03f, 0.05f];

            for (int i = 0; i < (int)((ulong)(2 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float gap = culled[i];
                Vector3 trianglePoint = b3MulAdd(hullPoint, gap, axis);

                Vector3 v1 = b3MulAdd(trianglePoint, -1.0f, triEdge);
                Vector3 v2 = b3MulAdd(trianglePoint, 1.0f, triEdge);
                Vector3 v3 = b3MulAdd(v1, 1.5f, b3Cross(triNormal, triEdge));

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = default;
                b3CollideTriangleAndHull(ref manifold, 8, v1, v2, v3, hull.@base, ref cache, true);

                Assert.That(manifold.pointCount == 0);
                Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
                Assert.That((cache.separation - gap), Is.InRange(-1e-5f, 1e-5f));
            }
        }

        /// <summary>
        /// The same cube resting its bottom edge on a triangle whose first edge runs along x. Tipping the
        /// triangle takes that pair from exactly parallel through the rejection threshold.
        /// </summary>
        [Test]
        public static void TriangleParallelEdgeTest()
        {
            B3BoxHull hull = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisX, 0.25f * B3_PI));

            float overlap = 0.01f;
            float y = -kHalfRoot2 + overlap;

            for (int i = 0; i < (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++i)
            {
                for (int j = 0; j < (int)((ulong)(11 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    B3Quat q = ExactQuat(kTiltAxes[i], kTiltAngles[j]);

                    Vector3 v1 = b3RotateVector(q, new Vector3(-2.0f, y, -1.0f));
                    Vector3 v2 = b3RotateVector(q, new Vector3(0.0f, y, 2.0f));
                    Vector3 v3 = b3RotateVector(q, new Vector3(2.0f, y, -1.0f));

                    B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                    B3LocalManifold manifold = default;
                    manifold.points = points;
                    B3SATCache cache = default;
                    b3CollideTriangleAndHull(ref manifold, 8, v1, v2, v3, hull.@base, ref cache, true);

                    Assert.That(4 <= manifold.pointCount && manifold.pointCount <= B3_MAX_MANIFOLD_POINTS);
                    Assert.That(cache.type == (int)B3SeparatingFeature.b3_faceAxisA);
                    Assert.That(b3Dot(manifold.normal, kAxisY) > 0.99f);

                    // The tilt can only sink the contact by the length of the arc it sweeps
                    float bound = kHalfDiagonal * kTiltAngles[j] + 1e-5f;
                    Assert.That((MinSeparation(manifold) + overlap), Is.InRange(-bound, bound));
                }
            }
        }

        /// <summary>
        /// A crossed ridge pair must land on a four point roof face contact. The clipped face
        /// separation can be no deeper than root2 times the vertical overlap.
        /// </summary>
        public static int CheckRoofFaceContact(in B3LocalManifold manifold, in B3SATCache cache, float overlap)
        {
            Assert.That(4 <= manifold.pointCount && manifold.pointCount <= B3_MAX_MANIFOLD_POINTS);
            Assert.That(cache.type == (int)B3SeparatingFeature.b3_faceAxisA || cache.type == (int)B3SeparatingFeature.b3_faceAxisB);

            // A roof face of one hull, so 45 degrees off the vertical
            Assert.That((manifold.normal.Y - kHalfRoot2), Is.InRange(-1e-4f, 1e-4f));

            float minSeparation = MinSeparation(manifold);
            Assert.That(minSeparation < -kHalfRoot2 * overlap + 1e-4f);
            Assert.That(minSeparation > -kRoot2 * overlap - 1e-4f);

            return 0;
        }

        /// <summary>
        /// Two long roof ridges laid across each other. The axis of minimum penetration is the edge
        /// pair, but a one point edge contact is weak for stacking. The collider builds the roof face
        /// contact first and only switches to the edge contact when the edge axis beats the clipped
        /// face separation by more than the slop. This pins all three regimes of that policy.
        /// </summary>
        [Test]
        public static void RidgeCrossingTest()
        {
            B3BoxHull hullA = b3MakeTransformedBoxHull(1.5f, 0.1f, 0.1f, ExactRotation(kAxisX, 0.25f * B3_PI));
            B3BoxHull hullB = b3MakeTransformedBoxHull(1.5f, 0.1f, 0.1f, ExactRotation(kAxisX, 0.25f * B3_PI));

            float ridgeY = 0.1f * kRoot2;

            // Shallow overlap. The edge axis is better by only ( root2 - 1 ) * overlap, inside the
            // slop, so the four point face contact carries the crossing at every angle.
            {
                float overlap = 0.01f;
                float lift = 2.0f * ridgeY - overlap;
                Span<float> crossingAngles = [0.0f, 1e-3f, 0.02f, 0.1f, 0.5f];

                for (int i = 0; i < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++i)
                {
                    B3Transform transform = new B3Transform { p = new Vector3(0.0f, lift, 0.0f), q = ExactQuat(kAxisY, crossingAngles[i]) };

                    B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                    B3LocalManifold manifold = default;
                    manifold.points = points;
                    B3SATCache cache = default;
                    b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                    if (CheckRoofFaceContact(manifold, cache, overlap) != 0)
                    {
                        Assert.Fail();
                    }
                }
            }

            // Deep overlap at a clear crossing. The edge axis now beats the clipped face separation
            // by more than the slop, so the edge contact replaces the face contact.
            {
                float overlap = 0.05f;
                float lift = 2.0f * ridgeY - overlap;
                Span<float> crossingAngles = [0.05f, 0.1f, 0.2f, 0.5f];

                for (int i = 0; i < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++i)
                {
                    B3Transform transform = new B3Transform { p = new Vector3(0.0f, lift, 0.0f), q = ExactQuat(kAxisY, crossingAngles[i]) };

                    B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                    B3LocalManifold manifold = default;
                    manifold.points = points;
                    B3SATCache cache = default;
                    b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                    Assert.That(manifold.pointCount == 1);
                    Assert.That(cache.type == (int)B3SeparatingFeature.b3_edgePairAxis);
                    Assert.That(manifold.normal.X, Is.InRange(-1e-4f, 1e-4f));
                    Assert.That((manifold.normal.Y - 1.0f), Is.InRange(-1e-4f, 1e-4f));
                    Assert.That(manifold.normal.Z, Is.InRange(-1e-4f, 1e-4f));
                    Assert.That((manifold.points[0].separation + overlap), Is.InRange(-1e-4f, 1e-4f));
                    Assert.That((manifold.points[0].point.Y - (ridgeY - 0.5f * overlap)), Is.InRange(-1e-4f, 1e-4f));

                    // Only has to land near the crossing, not at the end of a three meter beam
                    Assert.That(manifold.points[0].point.X, Is.InRange(-0.01f, 0.01f));
                    Assert.That(manifold.points[0].point.Z, Is.InRange(-0.01f, 0.01f));
                }
            }

            // Deep overlap near parallel. A one point edge contact off a parallel pair would have a
            // normal built from noise, so the roof faces keep the contact.
            {
                float overlap = 0.05f;
                float lift = 2.0f * ridgeY - overlap;
                Span<float> shallowAngles = [0.0f, 1e-4f, 1e-3f, 0.003f];

                for (int i = 0; i < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++i)
                {
                    B3Transform transform = new B3Transform { p = new Vector3(0.0f, lift, 0.0f), q = ExactQuat(kAxisY, shallowAngles[i]) };

                    B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                    B3LocalManifold manifold = default;
                    manifold.points = points;
                    B3SATCache cache = default;
                    b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                    if (CheckRoofFaceContact(manifold, cache, overlap) != 0)
                    {
                        Assert.Fail();
                    }
                }
            }
        }

        /// <summary>
        /// The edge pair axis produced by the arc intersection must match the classic edge cross product.
        /// Rebuild the axis, the separation and the contact point from the two contributing edges and the
        /// convex radius, then compare against the manifold. orientRef fixes the sign of the axis to match
        /// the manifold normal convention for the shape pair. e1 belongs to the shape whose contact point is
        /// pulled in by the radius (the hull or triangle when it meets a capsule), e2 to the other edge.
        /// </summary>
        public static int CheckEdgeContact(in B3LocalManifold manifold, Vector3 p1, Vector3 e1, Vector3 p2, Vector3 e2, Vector3 orientRef,
            float radius, float normalTol, float sepTol, float pointTol)
        {
            Vector3 axis = b3Normalize(b3Cross(e1, e2));
            if (b3Dot(axis, orientRef) < 0.0f)
            {
                axis = b3Neg(axis);
            }

            // Normal matches the cross product and is perpendicular to both edges
            Assert.That((manifold.normal.X - axis.X), Is.InRange(-normalTol, normalTol));
            Assert.That((manifold.normal.Y - axis.Y), Is.InRange(-normalTol, normalTol));
            Assert.That((manifold.normal.Z - axis.Z), Is.InRange(-normalTol, normalTol));
            Assert.That(b3Dot(manifold.normal, b3Normalize(e1)), Is.InRange(-normalTol, normalTol));
            Assert.That(b3Dot(manifold.normal, b3Normalize(e2)), Is.InRange(-normalTol, normalTol));

            B3SegmentDistanceResult closest = b3LineDistance(p1, e1, p2, e2);

            // Signed gap between the edge lines along the axis, less the capsule radius
            float expectedSeparation = b3Dot(axis, b3Sub(closest.point2, closest.point1)) - radius;
            Assert.That((manifold.points[0].separation - expectedSeparation), Is.InRange(-sepTol, sepTol));

            // Midpoint of the closest approach, pulling the first point in by the radius
            Vector3 expectedPoint = b3MulSV(0.5f, b3Add(b3MulSub(closest.point1, radius, axis), closest.point2));
            Assert.That((manifold.points[0].point.X - expectedPoint.X), Is.InRange(-pointTol, pointTol));
            Assert.That((manifold.points[0].point.Y - expectedPoint.Y), Is.InRange(-pointTol, pointTol));
            Assert.That((manifold.points[0].point.Z - expectedPoint.Z), Is.InRange(-pointTol, pointTol));

            return 0;
        }

        public static void HullEdgeSegment(B3HullData hull, int edgeIndex, B3Transform transform, ref Vector3 point, ref Vector3 edge)
        {
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
            ref readonly B3HullHalfEdge e = ref edges[edgeIndex];
            Vector3 tail = b3TransformPoint(transform, points[e.origin]);
            Vector3 head = b3TransformPoint(transform, points[edges[e.twin].origin]);
            point = tail;
            edge = b3Sub(head, tail);
        }

        /// <summary>
        /// Two boxes crossing edge to edge. A holds a vertical edge, B is rolled to present a crossing edge
        /// and yawed so the arc intersection walks off the midpoint. For every configuration that resolves
        /// to an edge pair the recovered axis, separation and point must match the cross product oracle to
        /// tight tolerance. The oracle reads the edges the solver actually latched onto, so the check is
        /// exact regardless of which pair wins.
        /// </summary>
        [Test]
        public static void EdgeAxisOracleTest()
        {
            B3BoxHull hullA = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisY, 0.25f * B3_PI));

            Span<float> rolls = [0.18f * B3_PI, 0.25f * B3_PI, 0.32f * B3_PI];
            Span<float> yaws = [-0.35f, -0.15f, 0.0f, 0.15f, 0.35f];
            Span<float> distances = [1.38f, 1.40f, kRoot2, 1.44f];

            int edgeContacts = 0;

            for (int i = 0; i < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                B3BoxHull hullB = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisZ, rolls[i]));

                for (int j = 0; j < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    for (int k = 0; k < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++k)
                    {
                        B3Transform transform = new B3Transform { p = new Vector3(distances[k], 0.0f, 0.0f), q = ExactQuat(kAxisY, yaws[j]) };

                        B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                        B3LocalManifold manifold = default;
                        manifold.points = points;
                        B3SATCache cache = default;
                        b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                        if (cache.type != (int)B3SeparatingFeature.b3_edgePairAxis || manifold.pointCount != 1)
                        {
                            continue;
                        }

                        Vector3 p1 = default;
                        Vector3 e1 = default;
                        Vector3 p2 = default;
                        Vector3 e2 = default;
                        HullEdgeSegment(hullA.@base, cache.indexA, b3Transform_identity, ref p1, ref e1);
                        HullEdgeSegment(hullB.@base, cache.indexB, transform, ref p2, ref e2);

                        Vector3 centerA = hullA.@base.center;
                        Vector3 centerB = b3TransformPoint(transform, hullB.@base.center);
                        Vector3 orientRef = b3Sub(centerB, centerA);

                        if (CheckEdgeContact(manifold, p1, e1, p2, e2, orientRef, 0.0f, 2e-4f, 2e-4f, 2e-3f) != 0)
                        {
                            Assert.Fail();
                        }

                        ++edgeContacts;
                    }
                }
            }

            // The sweep is only meaningful if it actually drove the edge path
            Assert.That(edgeContacts >= 15);
        }

        /// <summary>
        /// The same oracle over randomly oriented box pairs. Whenever the solver reports an edge pair the
        /// recovered axis must be perpendicular to both edges and match the cross product. This casts a wide
        /// net over the arc that the structured sweep cannot reach.
        /// </summary>
        [Test]
        public static void EdgeAxisRandomOracleTest()
        {
            g_seed = 246813579u;

            int edgeContacts = 0;

            for (int i = 0; i < 2000; ++i)
            {
                float angleA = NextFloat(0.2f, 0.5f) * B3_PI;
                float angleB = NextFloat(0.2f, 0.5f) * B3_PI;
                B3BoxHull hullA = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(NextDirection(), angleA));
                B3BoxHull hullB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

                float d = NextFloat(1.2f, 1.55f);
                B3Transform transform = new B3Transform { p = b3MulSV(d, NextDirection()), q = ExactQuat(NextDirection(), angleB) };

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SATCache cache = default;
                b3CollideHulls(ref manifold, 8, hullA.@base, hullB.@base, transform, ref cache);

                if (cache.type != (int)B3SeparatingFeature.b3_edgePairAxis || manifold.pointCount != 1)
                {
                    continue;
                }

                Vector3 p1 = default;
                Vector3 e1 = default;
                Vector3 p2 = default;
                Vector3 e2 = default;
                HullEdgeSegment(hullA.@base, cache.indexA, b3Transform_identity, ref p1, ref e1);
                HullEdgeSegment(hullB.@base, cache.indexB, transform, ref p2, ref e2);

                // Skip crossings near parallel where the closest point solve is ill conditioned. The
                // parallel rejection itself is covered by ParallelEdgeTest.
                float sine = b3Length(b3Cross(b3Normalize(e1), b3Normalize(e2)));
                if (sine < 0.1f)
                {
                    continue;
                }

                Vector3 orientRef = b3Sub(b3TransformPoint(transform, hullB.@base.center), hullA.@base.center);

                if (CheckEdgeContact(manifold, p1, e1, p2, e2, orientRef, 0.0f, 1e-3f, 1e-3f, 5e-3f) != 0)
                {
                    Assert.Fail();
                }

                ++edgeContacts;
            }

            Assert.That(edgeContacts >= 100);
        }

        /// <summary>
        /// A thin capsule stabbed through the +x +y edge of a box so the edge pair is the axis of minimum
        /// penetration. This drives the isolated edge axis (arc versus circle on the Gauss map) that a
        /// capsule presents. The edge is nearly parallel to a box face normal, exactly where the old center
        /// based orientation flickered, so the axis, the penetration and the point are all checked.
        /// </summary>
        [Test]
        public static void HullCapsuleEdgeDeepTest()
        {
            B3BoxHull hull = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // The +x +y edge runs along z between the +x and +y faces
            Vector3 edgePoint = new Vector3(0.5f, 0.5f, 0.0f);
            Vector3 edgeDir = new Vector3(0.0f, 0.0f, 1.0f);
            Vector3 outward = b3Normalize(new Vector3(1.0f, 1.0f, 0.0f));

            // Penetrate far enough that the core segment clearly overlaps the box so the deep path runs,
            // but keep the radius small enough that the edge stays the axis of minimum penetration.
            Span<float> depths = [0.12f, 0.18f, 0.25f];
            Span<float> radii = [0.05f, 0.1f, 0.2f];
            Span<float> tilts = [0.0f, 0.25f, -0.25f];

            int count = 0;

            for (int i = 0; i < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                for (int j = 0; j < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    for (int k = 0; k < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++k)
                    {
                        Vector3 capsuleDir = b3Normalize(new Vector3(1.0f, -1.0f, tilts[k]));
                        Vector3 mid = b3MulAdd(edgePoint, -depths[i], outward);
                        Vector3 c1 = b3MulAdd(mid, -0.5f, capsuleDir);
                        Vector3 c2 = b3MulAdd(mid, 0.5f, capsuleDir);
                        B3Capsule capsule = new B3Capsule { center1 = c1, center2 = c2, radius = radii[j] };

                        B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                        B3LocalManifold manifold = default;
                        manifold.points = points;
                        B3SimplexCache cache = default;
                        b3CollideHullAndCapsule(ref manifold, 8, hull.@base, capsule, b3Transform_identity, ref cache);

                        Assert.That(manifold.pointCount == 1);
                        Assert.That(manifold.points[0].separation < 0.0f);

                        // Hull edge is e1, capsule axis is e2, normal points out of the hull
                        if (CheckEdgeContact(manifold, edgePoint, edgeDir, c1, b3Sub(c2, c1), outward, radii[j], 1e-4f, 1e-4f, 1e-4f) != 0)
                        {
                            Assert.Fail();
                        }

                        ++count;
                    }
                }
            }

            Assert.That(count == (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)));
        }

        /// <summary>
        /// Force the triangle versus hull edge query over a broad sweep of crossing geometries. A cube tipped
        /// 45 degrees rests an edge along x at y = -h*root2. A triangle edge is laid across it at a range of
        /// yaws, plane tips and gaps so the arc intersection lands all over the arc. The manual axis hands
        /// the winning pair to the builder, and the recovered axis must match the cross product of the chosen
        /// triangle and hull edges and point from the triangle into the hull.
        /// </summary>
        [Test]
        public static void TriangleHullEdgeSweepTest()
        {
            B3BoxHull hull = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, ExactRotation(kAxisX, 0.25f * B3_PI));
            Vector3 hullEdgePoint = new Vector3(0.0f, -kHalfRoot2, 0.0f);

            // Degrees: triangle plane tip about z, and triangle edge yaw
            Span<float> betas = [8.0f, 20.0f, 32.0f];
            Span<float> gammas = [20.0f, 35.0f, 50.0f, 70.0f];
            Span<float> gaps = [0.02f, 0.0f, -0.03f, -0.08f];

            int edgeContacts = 0;

            for (int a = 0; a < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++a)
            {
                for (int b = 0; b < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++b)
                {
                    for (int c = 0; c < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++c)
                    {
                        float beta = betas[a] * B3_PI / 180.0f;
                        float gamma = gammas[b] * B3_PI / 180.0f;

                        // Tip the plane off the hull edge so the Minkowski test holds, then yaw the edge
                        Vector3 triNormal = new Vector3(MathF.Sin(beta), MathF.Cos(beta), 0.0f);
                        Vector3 triEdge = new Vector3(MathF.Sin(gamma) * MathF.Cos(beta), -MathF.Sin(gamma) * MathF.Sin(beta), MathF.Cos(gamma));

                        // Perpendicular to both edges and pointing out of the hull
                        Vector3 axis = b3Normalize(b3Cross(kAxisX, triEdge));
                        Vector3 trianglePoint = b3MulAdd(hullEdgePoint, gaps[c], axis);

                        Vector3 v1 = b3MulAdd(trianglePoint, -1.0f, triEdge);
                        Vector3 v2 = b3MulAdd(trianglePoint, 1.0f, triEdge);
                        Vector3 v3 = b3MulAdd(v1, 1.5f, b3Cross(triNormal, triEdge));

                        Span<Vector3> triangleVerts = [v1, v2, v3];
                        Span<Vector3> triangleEdges = [b3Sub(v2, v1), b3Sub(v3, v2), b3Sub(v1, v3)];
                        Vector3 triangleCenter = b3MulSV(1.0f / 3.0f, b3Add(v1, b3Add(v2, v3)));

                        B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                        B3LocalManifold manifold = default;
                        manifold.points = points;
                        B3SATCache cache = new B3SATCache { type = (byte)B3SeparatingFeature.b3_manualEdgePairAxis };
                        b3CollideTriangleAndHull(ref manifold, 8, v1, v2, v3, hull.@base, ref cache, true);

                        if (cache.type != (int)B3SeparatingFeature.b3_edgePairAxis || manifold.pointCount != 1)
                        {
                            continue;
                        }

                        Vector3 p1 = triangleVerts[cache.indexA];
                        Vector3 e1 = triangleEdges[cache.indexA];

                        Vector3 p2 = default;
                        Vector3 e2 = default;
                        HullEdgeSegment(hull.@base, cache.indexB, b3Transform_identity, ref p2, ref e2);

                        // Normal points from the triangle into the hull
                        Vector3 orientRef = b3Sub(hull.@base.center, triangleCenter);

                        if (CheckEdgeContact(manifold, p1, e1, p2, e2, orientRef, 0.0f, 1e-4f, 1e-4f, 1e-3f) != 0)
                        {
                            Assert.Fail();
                        }

                        ++edgeContacts;
                    }
                }
            }

            Assert.That(edgeContacts >= 30);
        }

        /// <summary>
        /// A capsule laid nearly in a triangle plane and pushed across one edge so the edge pair drives the
        /// deep contact. This exercises the two sided triangle edge, where the side normal trick chooses
        /// which half of the arc holds the axis. Validate every edge contact the sweep produces.
        /// </summary>
        [Test]
        public static void CapsuleTriangleEdgeDeepTest()
        {
            // Triangle in the y = 0 plane. The v1 v2 edge runs along x at z = 0, the interior lies at z < 0.
            Vector3 v1 = new Vector3(-2.0f, 0.0f, 0.0f);
            Vector3 v2 = new Vector3(2.0f, 0.0f, 0.0f);
            Vector3 v3 = new Vector3(0.0f, 0.0f, -2.0f);
            Span<Vector3> triangle = [v1, v2, v3];
            Span<Vector3> triangleEdges = [b3Sub(v2, v1), b3Sub(v3, v2), b3Sub(v1, v3)];
            Vector3 triangleCenter = b3MulSV(1.0f / 3.0f, b3Add(v1, b3Add(v2, v3)));

            // A nearly in plane core crossing the edge at (0,0,z0) with a small out of plane tilt. The core
            // pierces the triangle just inside the edge so the deep path runs and the tilted edge pair wins.
            Span<float> z0s = [-0.05f, -0.03f, -0.01f];
            Span<float> tilts = [0.2f, 0.3f, 0.4f];
            Span<float> yaws = [0.4f, 0.6f, 0.8f];
            Span<float> radii = [0.05f, 0.1f];

            int edgeContacts = 0;

            for (int i = 0; i < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                for (int j = 0; j < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    for (int y = 0; y < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++y)
                    {
                        for (int r = 0; r < (int)((ulong)(2 * sizeof(float)) / (ulong)sizeof(float)); ++r)
                        {
                            Vector3 capsuleDir = b3Normalize(new Vector3(MathF.Sin(yaws[y]), tilts[j], MathF.Cos(yaws[y])));
                            Vector3 mid = new Vector3(0.0f, 0.0f, z0s[i]);
                            Vector3 c1 = b3MulAdd(mid, -0.6f, capsuleDir);
                            Vector3 c2 = b3MulAdd(mid, 0.6f, capsuleDir);
                            B3Capsule capsule = new B3Capsule { center1 = c1, center2 = c2, radius = radii[r] };

                            B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                            B3LocalManifold manifold = default;
                            manifold.points = points;
                            B3SimplexCache cache = default;
                            b3CollideTriangleAndCapsule(ref manifold, 8, triangle, capsule, ref cache);

                            // Only the edge contacts exercise the new axis. Face contacts are handled elsewhere.
                            if (manifold.pointCount != 1 || manifold.feature < B3TriangleFeature.b3_featureEdge1 || manifold.feature > B3TriangleFeature.b3_featureEdge3)
                            {
                                continue;
                            }

                            int edgeIndex = (int)((uint)manifold.feature - (uint)B3TriangleFeature.b3_featureEdge1);
                            Vector3 p1 = triangle[edgeIndex];
                            Vector3 e1 = triangleEdges[edgeIndex];

                            // Normal points from the triangle toward the capsule
                            Vector3 capsuleEdge = b3Sub(c2, c1);
                            Vector3 capsuleCenter = b3Lerp(c1, c2, 0.5f);
                            Vector3 orientRef = b3Sub(capsuleCenter, triangleCenter);

                            if (CheckEdgeContact(manifold, p1, e1, c1, capsuleEdge, orientRef, radii[r], 1e-4f, 1e-4f, 2e-4f) != 0)
                            {
                                Assert.Fail();
                            }

                            ++edgeContacts;
                        }
                    }
                }
            }

            // The sweep must actually reach the edge path
            Assert.That(edgeContacts >= 15);
        }

        /// <summary>
        /// A sphere driven straight through a box face, from separated, across the surface where the collider
        /// switches from GJK closest points to the SAT face pick, and on into deep overlap. The separation
        /// must stay the analytic gap the whole way and the normal must not flip. A jump at the seam would
        /// read as a pop in the solver. The sweep is fine enough to land samples on both sides of the seam.
        /// </summary>
        [Test]
        public static void SphereHullSeamTest()
        {
            B3BoxHull hull = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            float radius = 0.15f;

            float yStart = 0.5f + radius + 0.4f * B3_SPECULATIVE_DISTANCE;
            float yEnd = 0.1f;
            int steps = 400;
            float dy = (yStart - yEnd) / steps;

            float previous = 0.0f;
            int shallowSamples = 0;
            int deepSamples = 0;

            for (int i = 0; i <= steps; ++i)
            {
                float y = yStart - i * dy;
                B3Sphere sphere = new B3Sphere { center = new Vector3(0.0f, y, 0.0f), radius = radius };

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SimplexCache cache = default;
                b3CollideHullAndSphere(ref manifold, 8, hull.@base, sphere, b3Transform_identity, ref cache);

                Assert.That(manifold.pointCount == 1);

                float separation = manifold.points[0].separation;
                float expected = (y - 0.5f) - radius;

                // Separation is the analytic gap on both sides of the seam
                Assert.That((separation - expected), Is.InRange(-1e-5f, 1e-5f));

                // Normal holds the face direction with no flip
                Assert.That(manifold.normal.X, Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.normal.Y - 1.0f), Is.InRange(-1e-5f, 1e-5f));
                Assert.That(manifold.normal.Z, Is.InRange(-1e-5f, 1e-5f));

                // No jump across the seam: consecutive separations track the step
                if (i > 0)
                {
                    Assert.That(((previous - separation) - dy), Is.InRange(-1e-5f, 1e-5f));
                }
                previous = separation;

                if (y > 0.5f)
                {
                    shallowSamples += 1;
                }
                else
                {
                    deepSamples += 1;
                }
            }

            // The sweep must straddle the surface so both the GJK and the SAT branch run
            Assert.That(shallowSamples > 0 && deepSamples > 0);
        }

        /// <summary>
        /// The same seam for a capsule laid parallel to the face. Above the surface the shallow path clips two
        /// points, in overlap the face path builds two, and every point must sit at the analytic gap through
        /// the transition with the normal fixed on the face.
        /// </summary>
        [Test]
        public static void CapsuleHullSeamTest()
        {
            B3BoxHull hull = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            float radius = 0.15f;
            float halfLength = 0.3f;

            float yStart = 0.5f + radius + 0.4f * B3_SPECULATIVE_DISTANCE;
            float yEnd = 0.1f;
            int steps = 400;
            float dy = (yStart - yEnd) / steps;

            float previous = 0.0f;
            int shallowSamples = 0;
            int deepSamples = 0;

            for (int i = 0; i <= steps; ++i)
            {
                float y = yStart - i * dy;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(-halfLength, y, 0.0f),
                    center2 = new Vector3(halfLength, y, 0.0f),
                    radius = radius,
                };

                B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                B3LocalManifold manifold = default;
                manifold.points = points;
                B3SimplexCache cache = default;
                b3CollideHullAndCapsule(ref manifold, 8, hull.@base, capsule, b3Transform_identity, ref cache);

                Assert.That(manifold.pointCount >= 1);

                float expected = (y - 0.5f) - radius;

                // Every point sits at the analytic gap
                for (int k = 0; k < manifold.pointCount; ++k)
                {
                    Assert.That((manifold.points[k].separation - expected), Is.InRange(-1e-5f, 1e-5f));
                }

                // Normal holds the face direction with no flip
                Assert.That(manifold.normal.X, Is.InRange(-1e-5f, 1e-5f));
                Assert.That((manifold.normal.Y - 1.0f), Is.InRange(-1e-5f, 1e-5f));
                Assert.That(manifold.normal.Z, Is.InRange(-1e-5f, 1e-5f));

                // No jump across the seam
                float minSeparation = MinSeparation(manifold);
                if (i > 0)
                {
                    Assert.That(((previous - minSeparation) - dy), Is.InRange(-1e-5f, 1e-5f));
                }
                previous = minSeparation;

                if (y > 0.5f)
                {
                    shallowSamples += 1;
                }
                else
                {
                    deepSamples += 1;
                }
            }

            Assert.That(shallowSamples > 0 && deepSamples > 0);
        }

        /// <summary>
        /// A capsule core straddling a triangle face inside the interior. The core pierces the plane so the
        /// deep path runs, and with the tilt kept small the face stays the axis of minimum penetration, so the
        /// clip must return two points on the triangle face. This is the branch that had no coverage.
        /// </summary>
        [Test(ExpectedResult = 0)]
        public static int CapsuleTriangleFaceDeepTest()
        {
            // Triangle in the y = 0 plane, normal +y, centroid at the origin
            Vector3 v1 = new Vector3(-3.0f, 0.0f, -2.0f);
            Vector3 v2 = new Vector3(0.0f, 0.0f, 4.0f);
            Vector3 v3 = new Vector3(3.0f, 0.0f, -2.0f);
            Span<Vector3> triangle = [v1, v2, v3];

            Span<float> yaws = [0.0f, 0.6f, 1.2f, 1.8f, 2.4f];
            Span<float> tilts = [0.06f, 0.1f, 0.15f];
            Span<float> radii = [0.05f, 0.1f, 0.2f];

            // Bias the center just above the plane so the back side cull passes while the lower endpoint dips through
            float bias = 0.01f;
            float halfLength = 1.0f;

            int faceContacts = 0;

            for (int i = 0; i < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                for (int j = 0; j < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    for (int r = 0; r < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++r)
                    {
                        // Axis is the in-plane heading tipped up so the segment straddles the plane
                        Vector3 axis = new Vector3(MathF.Cos(tilts[j]) * MathF.Cos(yaws[i]), MathF.Sin(tilts[j]), MathF.Cos(tilts[j]) * MathF.Sin(yaws[i]));
                        Vector3 center = new Vector3(0.0f, bias, 0.0f);
                        Vector3 c1 = b3MulAdd(center, -halfLength, axis);
                        Vector3 c2 = b3MulAdd(center, halfLength, axis);
                        B3Capsule capsule = new B3Capsule { center1 = c1, center2 = c2, radius = radii[r] };

                        B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                        B3LocalManifold manifold = default;
                        manifold.points = points;
                        B3SimplexCache cache = default;
                        b3CollideTriangleAndCapsule(ref manifold, 8, triangle, capsule, ref cache);

                        // Two points on the triangle face with the plane normal
                        Assert.That(manifold.pointCount == 2);
                        Assert.That(manifold.feature == B3TriangleFeature.b3_featureTriangleFace);
                        Assert.That(manifold.normal.X, Is.InRange(-1e-5f, 1e-5f));
                        Assert.That((manifold.normal.Y - 1.0f), Is.InRange(-1e-5f, 1e-5f));
                        Assert.That(manifold.normal.Z, Is.InRange(-1e-5f, 1e-5f));

                        // Separations are the endpoint heights pulled in by the radius. The lower endpoint is below
                        // the plane, so the deepest separation is negative.
                        float lower = b3MinFloat(c1.Y, c2.Y) - radii[r];
                        float upper = b3MaxFloat(c1.Y, c2.Y) - radii[r];
                        float minSep = b3MinFloat(manifold.points[0].separation, manifold.points[1].separation);
                        float maxSep = b3MaxFloat(manifold.points[0].separation, manifold.points[1].separation);
                        Assert.That((minSep - lower), Is.InRange(-1e-5f, 1e-5f));
                        Assert.That((maxSep - upper), Is.InRange(-1e-5f, 1e-5f));
                        Assert.That(minSep < 0.0f);

                        ++faceContacts;
                    }
                }
            }

            // Every configuration must reach the face path
            Assert.That(faceContacts == (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)));

            return 0;
        }

        /// <summary>
        /// A capsule laid flat with its core below a box top face. The core sits inside the box so the deep
        /// path runs, and across a sweep of depths, headings and radii the face clip must return two points.
        /// </summary>
        [Test(ExpectedResult = 0)]
        public static int HullCapsuleFaceDeepTest()
        {
            B3BoxHull hull = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            Span<float> depths = [0.1f, 0.2f, 0.3f, 0.4f, 0.45f];
            Span<float> yaws = [0.0f, 0.4f, 0.8f, 1.2f];
            Span<float> radii = [0.1f, 0.15f, 0.2f];
            Span<float> offsets = [-0.1f, 0.0f, 0.1f];
            float halfLength = 0.3f;

            int faceContacts = 0;

            for (int i = 0; i < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                for (int j = 0; j < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    for (int r = 0; r < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++r)
                    {
                        for (int o = 0; o < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++o)
                        {
                            float y = depths[i];
                            Vector3 dir = new Vector3(MathF.Cos(yaws[j]), 0.0f, MathF.Sin(yaws[j]));
                            Vector3 center = new Vector3(offsets[o], y, 0.0f);
                            Vector3 c1 = b3MulAdd(center, -halfLength, dir);
                            Vector3 c2 = b3MulAdd(center, halfLength, dir);
                            B3Capsule capsule = new B3Capsule { center1 = c1, center2 = c2, radius = radii[r] };

                            B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[8];
                            B3LocalManifold manifold = default;
                            manifold.points = points;
                            B3SimplexCache cache = default;
                            b3CollideHullAndCapsule(ref manifold, 8, hull.@base, capsule, b3Transform_identity, ref cache);

                            // Two points on the top face. The hull path does not tag a feature, so the face is
                            // identified by the normal and the point count.
                            Assert.That(manifold.pointCount == 2);
                            Assert.That(manifold.normal.X, Is.InRange(-1e-5f, 1e-5f));
                            Assert.That((manifold.normal.Y - 1.0f), Is.InRange(-1e-5f, 1e-5f));
                            Assert.That(manifold.normal.Z, Is.InRange(-1e-5f, 1e-5f));

                            // Flat capsule, so both points sit at the same analytic gap
                            float expected = (y - 0.5f) - radii[r];
                            Assert.That((manifold.points[0].separation - expected), Is.InRange(-1e-5f, 1e-5f));
                            Assert.That((manifold.points[1].separation - expected), Is.InRange(-1e-5f, 1e-5f));
                            Assert.That(expected < 0.0f);

                            ++faceContacts;
                        }
                    }
                }
            }

            Assert.That(faceContacts == (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)) * (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)));

            return 0;
        }

        public static int CheckSpeculativePoints(in B3LocalManifold manifold, float gap)
        {
            Assert.That(manifold.pointCount > 0);
            Assert.That((MinSeparation(manifold) - gap), Is.InRange(-1e-4f, 1e-4f));
            return 0;
        }

        /// <summary>
        /// Contact recycling treats a pair without points as separated by at least the speculative distance.
        /// Every manifold routine must report a pair inside that distance or recycling can skip real overlap.
        /// Discussion #175.
        /// </summary>
        [Test]
        public static void SpeculativeMarginTest()
        {
            Span<float> gaps = [0.0f, 0.25f * B3_SPECULATIVE_DISTANCE, 0.75f * B3_SPECULATIVE_DISTANCE];
            int gapCount = (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float));

            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = 0.25f };
            B3Sphere bigSphere = new B3Sphere { center = b3Vec3_zero, radius = 0.5f };
            B3Capsule capsuleX = new B3Capsule
            {
                center1 = new Vector3(-0.5f, 0.0f, 0.0f),
                center2 = new Vector3(0.5f, 0.0f, 0.0f),
                radius = 0.25f,
            };
            B3Capsule capsuleZ = new B3Capsule
            {
                center1 = new Vector3(0.0f, 0.0f, -0.5f),
                center2 = new Vector3(0.0f, 0.0f, 0.5f),
                radius = 0.25f,
            };
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Normal is +y
            Span<Vector3> triangle = [new Vector3(-2.0f, 0.0f, -2.0f), new Vector3(0.0f, 0.0f, 2.0f), new Vector3(2.0f, 0.0f, -2.0f)];

            B3LocalManifoldPoint[] points = new B3LocalManifoldPoint[4];
            B3LocalManifold manifold = default;
            manifold.points = points;

            for (int i = 0; i < gapCount; ++i)
            {
                float gap = gaps[i];

                manifold.pointCount = 0;
                b3CollideSpheres(ref manifold, B3_MAX_MANIFOLD_POINTS, bigSphere, sphere, SlideY(0.75f + gap));
                Assert.That(CheckSpeculativePoints(manifold, gap) == 0);

                manifold.pointCount = 0;
                b3CollideCapsuleAndSphere(ref manifold, B3_MAX_MANIFOLD_POINTS, capsuleX, sphere, SlideY(0.5f + gap));
                Assert.That(CheckSpeculativePoints(manifold, gap) == 0);

                manifold.pointCount = 0;
                b3CollideCapsules(ref manifold, B3_MAX_MANIFOLD_POINTS, capsuleX, capsuleZ, SlideY(0.5f + gap));
                Assert.That(CheckSpeculativePoints(manifold, gap) == 0);

                {
                    manifold.pointCount = 0;
                    B3SimplexCache cache = default;
                    b3CollideHullAndSphere(ref manifold, B3_MAX_MANIFOLD_POINTS, box.@base, sphere, SlideY(0.75f + gap), ref cache);
                    Assert.That(CheckSpeculativePoints(manifold, gap) == 0);
                }

                {
                    manifold.pointCount = 0;
                    B3SimplexCache cache = default;
                    b3CollideHullAndCapsule(ref manifold, B3_MAX_MANIFOLD_POINTS, box.@base, capsuleX, SlideY(0.75f + gap), ref cache);
                    Assert.That(CheckSpeculativePoints(manifold, gap) == 0);
                }

                {
                    manifold.pointCount = 0;
                    B3SATCache cache = default;
                    b3CollideHulls(ref manifold, B3_MAX_MANIFOLD_POINTS, box.@base, box.@base, SlideY(1.0f + gap), ref cache);
                    Assert.That(CheckSpeculativePoints(manifold, gap) == 0);
                }

                {
                    manifold.pointCount = 0;
                    B3Sphere raised = new B3Sphere { center = new Vector3(0.0f, 0.25f + gap, 0.0f), radius = 0.25f };
                    b3CollideTriangleAndSphere(ref manifold, B3_MAX_MANIFOLD_POINTS, triangle, raised);
                    Assert.That(CheckSpeculativePoints(manifold, gap) == 0);
                }

                {
                    manifold.pointCount = 0;
                    B3Capsule raised = capsuleX;
                    raised.center1.Y = 0.25f + gap;
                    raised.center2.Y = 0.25f + gap;
                    B3SimplexCache cache = default;
                    b3CollideTriangleAndCapsule(ref manifold, B3_MAX_MANIFOLD_POINTS, triangle, raised, ref cache);
                    Assert.That(CheckSpeculativePoints(manifold, gap) == 0);
                }

                {
                    manifold.pointCount = 0;
                    B3BoxHull raised = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, SlideY(0.5f + gap));
                    B3SATCache cache = default;
                    b3CollideTriangleAndHull(ref manifold, B3_MAX_MANIFOLD_POINTS, triangle[0], triangle[1], triangle[2], raised.@base, ref cache, true);
                    Assert.That(CheckSpeculativePoints(manifold, gap) == 0);
                }
            }

            // Beyond the speculative distance the closed form routines report nothing
            float farGap = 1.5f * B3_SPECULATIVE_DISTANCE;

            manifold.pointCount = 0;
            b3CollideSpheres(ref manifold, B3_MAX_MANIFOLD_POINTS, bigSphere, sphere, SlideY(0.75f + farGap));
            Assert.That(manifold.pointCount == 0);

            manifold.pointCount = 0;
            b3CollideCapsuleAndSphere(ref manifold, B3_MAX_MANIFOLD_POINTS, capsuleX, sphere, SlideY(0.5f + farGap));
            Assert.That(manifold.pointCount == 0);
        }

        /// <summary>
        /// The library reports the point count it was built with. A mismatch against the manifold
        /// this translation unit sees means the app and the library disagree on b3Manifold.
        /// </summary>
        [Test]
        public static void MaxPointCountTest()
        {
            B3Manifold manifold = default;
            Assert.That(b3GetMaxManifoldPoints() == (int)((ulong)(4 * Unsafe.SizeOf<B3ManifoldPoint>()) / (ulong)Unsafe.SizeOf<B3ManifoldPoint>()));
        }
    }
}
