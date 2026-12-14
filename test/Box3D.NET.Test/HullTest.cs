// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.Shared.Utils;
using static Box3D.NET.Test.ManifoldTest;
using static Box3D.NET.Test.SatTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class HullTest
    {
        public const int SPHERE_N = 6;

        public static Vector3[] s_cubeCorners = [new Vector3(1.0f, 1.0f, 1.0f), new Vector3(-1.0f, 1.0f, 1.0f), new Vector3(-1.0f, -1.0f, 1.0f), new Vector3(1.0f, -1.0f, 1.0f), new Vector3(1.0f, 1.0f, -1.0f), new Vector3(-1.0f, 1.0f, -1.0f), new Vector3(-1.0f, -1.0f, -1.0f), new Vector3(1.0f, -1.0f, -1.0f)];

        /// <summary>
        /// Corner sign pattern baked by b3MakeTransformedBoxHull, in order.
        /// </summary>
        public static Vector3[] s_boxCornerSigns = [new Vector3(1.0f, 1.0f, 1.0f), new Vector3(-1.0f, 1.0f, 1.0f), new Vector3(-1.0f, -1.0f, 1.0f), new Vector3(1.0f, -1.0f, 1.0f), new Vector3(1.0f, 1.0f, -1.0f), new Vector3(-1.0f, 1.0f, -1.0f), new Vector3(-1.0f, -1.0f, -1.0f), new Vector3(1.0f, -1.0f, -1.0f)];

        [Test]
        public static void CreateHullCubeTest()
        {
            B3HullData hull = b3CreateHull(s_cubeCorners, 8, 8);
            Assert.That(hull != null);

            Assert.That(hull.vertexCount == 8);
            Assert.That(hull.edgeCount == 24);
            Assert.That(hull.faceCount == 6);

            // Euler's identity for convex polyhedron
            Assert.That(hull.vertexCount - hull.edgeCount / 2 + hull.faceCount == 2);

            B3BoxHull @ref = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

            Assert.That((hull.volume - @ref.@base.volume), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((hull.surfaceArea - @ref.@base.surfaceArea), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((hull.innerRadius - @ref.@base.innerRadius), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            Assert.That((hull.center.X - @ref.@base.center.X), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Y - @ref.@base.center.Y), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Z - @ref.@base.center.Z), Is.InRange(-1e-5f, 1e-5f));

            Assert.That((hull.aabb.lowerBound.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.lowerBound.Y + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.lowerBound.Z + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            B3Matrix3 d = b3SubMM(hull.centralInertia, @ref.@base.centralInertia);
            Assert.That(d.cx.X, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cy.Y, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cz.Z, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cx.Y, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cx.Z, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cy.Z, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cy.X, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cz.X, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(d.cz.Y, Is.InRange(-1e-4f, 1e-4f));

            b3DestroyHull(hull);
        }

        [Test]
        public static void CreateHullTetrahedronTest()
        {
            Span<Vector3> points = [Vector3.Zero, new Vector3(1.0f, 0.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f), new Vector3(0.0f, 0.0f, 1.0f)];

            B3HullData hull = b3CreateHull(points, 4, 4);
            Assert.That(hull != null);

            Assert.That(hull.vertexCount == 4);
            Assert.That(hull.edgeCount == 12);
            Assert.That(hull.faceCount == 4);
            Assert.That(hull.vertexCount - hull.edgeCount / 2 + hull.faceCount == 2);

            // Analytic values for the unit-corner tetrahedron at the origin.
            float expectedVolume = 1.0f / 6.0f;
            float expectedSurfaceArea = 1.5f + 0.5f * MathF.Sqrt(3.0f);
            float expectedInnerRadius = 0.25f / MathF.Sqrt(3.0f);

            Assert.That((hull.volume - expectedVolume), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.surfaceArea - expectedSurfaceArea), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.innerRadius - expectedInnerRadius), Is.InRange(-1e-5f, 1e-5f));

            Assert.That((hull.center.X - 0.25f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Y - 0.25f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Z - 0.25f), Is.InRange(-1e-5f, 1e-5f));

            Assert.That(hull.aabb.lowerBound.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(hull.aabb.lowerBound.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(hull.aabb.lowerBound.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            b3DestroyHull(hull);
        }

        [Test]
        public static void CreateHullDeterminismTest()
        {
            B3HullData h1 = b3CreateHull(s_cubeCorners, 8, 8);
            B3HullData h2 = b3CreateHull(s_cubeCorners, 8, 8);
            Assert.That(h1 != null && h2 != null);

            Assert.That(h1.byteCount == h2.byteCount);
            Assert.That(h1.hash != 0);
            Assert.That(h1.hash == h2.hash);
            Assert.That(b3CompareHulls(h1, h2));

            b3DestroyHull(h1);
            b3DestroyHull(h2);
        }

        [Test]
        public static void CreateHullMaxVertexTest()
        {
            // Sphere-sampled point cloud, dense enough that the builder has room to grow.
            B3FixedArray36<Vector3> points = default;
            int index = 0;
            for (int i = 0; i < SPHERE_N; ++i)
            {
                float theta = B3_PI * i / (SPHERE_N - 1);
                for (int j = 0; j < SPHERE_N; ++j)
                {
                    float phi = 2.0f * B3_PI * j / SPHERE_N;
                    points[index].X = MathF.Sin(theta) * MathF.Cos(phi);
                    points[index].Y = MathF.Sin(theta) * MathF.Sin(phi);
                    points[index].Z = MathF.Cos(theta);
                    index += 1;
                }
            }
            int count = SPHERE_N * SPHERE_N;

            // maxVertexCount honored as a strict cap.
            B3HullData h1 = b3CreateHull(points, count, 8);
            Assert.That(h1 != null);
            Assert.That(h1.vertexCount <= 8);
            b3DestroyHull(h1);

            // Below the floor: clamps up to 4.
            B3HullData h2 = b3CreateHull(points, count, 1);
            Assert.That(h2 != null);
            Assert.That(h2.vertexCount >= 4 && h2.vertexCount <= B3_MAX_HULL_VERTICES);
            b3DestroyHull(h2);

            // Above the ceiling: clamps down to B3_MAX_HULL_VERTICES.
            B3HullData h3 = b3CreateHull(points, count, 1000);
            Assert.That(h3 != null);
            Assert.That(h3.vertexCount >= 4 && h3.vertexCount <= B3_MAX_HULL_VERTICES);
            b3DestroyHull(h3);
        }

        [Test]
        public static void CreateHullRedundantInputTest()
        {
            // 8 cube corners + duplicates + interior points. Builder should produce the cube.
            Span<Vector3> points = [new Vector3(1.0f, 1.0f, 1.0f), new Vector3(-1.0f, 1.0f, 1.0f), new Vector3(-1.0f, -1.0f, 1.0f), new Vector3(1.0f, -1.0f, 1.0f), new Vector3(1.0f, 1.0f, -1.0f), new Vector3(-1.0f, 1.0f, -1.0f), new Vector3(-1.0f, -1.0f, -1.0f), new Vector3(1.0f, -1.0f, -1.0f), new Vector3(1.0f, 1.0f, 1.0f), new Vector3(1.0f, 1.0f, 1.0f), Vector3.Zero, new Vector3(0.5f, 0.0f, 0.0f), new Vector3(0.0f, 0.5f, 0.0f), new Vector3(0.0f, 0.0f, 0.5f), new Vector3(-0.5f, 0.0f, 0.0f), new Vector3(0.0f, -0.5f, 0.0f), new Vector3(0.0f, 0.0f, -0.5f), new Vector3(0.25f, 0.25f, 0.25f), new Vector3(-0.25f, -0.25f, -0.25f), new Vector3(0.5f, 0.5f, 0.5f)];

            B3HullData hull = b3CreateHull(points, 20, 8);
            Assert.That(hull != null);

            Assert.That(hull.vertexCount == 8);
            Assert.That(hull.edgeCount == 24);
            Assert.That(hull.faceCount == 6);

            B3BoxHull @ref = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

            Assert.That((hull.volume - @ref.@base.volume), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((hull.surfaceArea - @ref.@base.surfaceArea), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((hull.innerRadius - @ref.@base.innerRadius), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            Assert.That((hull.center.X - @ref.@base.center.X), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Y - @ref.@base.center.Y), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Z - @ref.@base.center.Z), Is.InRange(-1e-5f, 1e-5f));

            Assert.That((hull.aabb.lowerBound.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.lowerBound.Y + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.lowerBound.Z + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            b3DestroyHull(hull);
        }

        [Test]
        public static void CreateHullCloneTest()
        {
            B3HullData original = b3CreateHull(s_cubeCorners, 8, 8);
            Assert.That(original != null);

            B3HullData clone = b3CloneHull(original);
            Assert.That(clone != null);
            Assert.That(clone.byteCount == original.byteCount);
            Assert.That(b3CompareHulls(clone, original));

            b3DestroyHull(clone);
            b3DestroyHull(original);
        }

        [Test]
        public static void CreateHullCylinderTest()
        {
            float height = 2.0f;
            float radius = 1.0f;
            int sides = 8;
            float yOffset = 0.0f;

            B3HullData hull = b3CreateCylinder(height, radius, yOffset, sides);
            Assert.That(hull != null);

            Assert.That(hull.vertexCount == 2 * sides);
            Assert.That(hull.edgeCount == 6 * sides);
            Assert.That(hull.faceCount == sides + 2);

            // Analytic n-gon prism values (exact targets, not the circular cylinder approximations).
            float halfAngle = B3_PI / sides;
            float capArea = sides * 0.5f * radius * radius * MathF.Sin(2.0f * halfAngle);
            float chordLen = 2.0f * radius * MathF.Sin(halfAngle);
            float lateralArea = sides * chordLen * height;

            float expectedVolume = capArea * height;
            float expectedSurfaceArea = 2.0f * capArea + lateralArea;
            float expectedInnerRadius = radius * MathF.Cos(halfAngle);

            Assert.That(((hull.volume - expectedVolume) / expectedVolume), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(((hull.surfaceArea - expectedSurfaceArea) / expectedSurfaceArea), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((hull.innerRadius - expectedInnerRadius), Is.InRange(-1e-5f, 1e-5f));

            Assert.That(hull.center.X, Is.InRange(-1e-5f, 1e-5f));
            Assert.That((hull.center.Y - (yOffset + 0.5f * height)), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(hull.center.Z, Is.InRange(-1e-5f, 1e-5f));

            Assert.That((hull.aabb.lowerBound.X + radius), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.lowerBound.Y - yOffset), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.lowerBound.Z + radius), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.X - radius), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Y - (yOffset + height)), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hull.aabb.upperBound.Z - radius), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            b3DestroyHull(hull);
        }

        /// <summary>
        /// Inlined XorShift32 + Shoemake unit-vector recipe matches shared/utils.h exactly so
        /// generated points are bit-identical to samples that share the seed.
        /// </summary>
        public static void FillSphereSample(Span<Vector3> points, int count, uint seed)
        {
            uint RAND_LIMIT_LOCAL = 32767u;
            for (int i = 0; i < count; ++i)
            {
                B3FixedArray3<float> u = default;
                for (int k = 0; k < 3; ++k)
                {
                    seed ^= seed << 13;
                    seed ^= seed >> 17;
                    seed ^= seed << 5;
                    float r = (seed & RAND_LIMIT_LOCAL);
                    r /= RAND_LIMIT_LOCAL;
                    u[k] = r;
                }
                float u1 = u[0];
                float u2 = 2.0f * B3_PI * u[1];
                float u3 = 2.0f * B3_PI * u[2];
                float sqrt1MinusU1 = MathF.Sqrt(1.0f - u1);
                float sqrtU1 = MathF.Sqrt(u1);
                points[i].X = sqrt1MinusU1 * MathF.Sin(u2);
                points[i].Y = sqrt1MinusU1 * MathF.Cos(u2);
                points[i].Z = sqrtU1 * MathF.Sin(u3);
            }
        }

        /// <summary>
        /// Reproduces the HullReduction sample (Sphere, 64 points, count=20) that used to assert on
        /// b-&gt;faceCount &lt; b-&gt;faceCapacity. The free-list reclaim in NewFace/NewEdge keeps the bump
        /// counts proportional to the live hull instead of cumulative creations.
        /// </summary>
        [Test]
        public static void CreateHullSphereReductionTest()
        {
            B3FixedArray64<Vector3> points = default;
            FillSphereSample(points, 64, 12345); // RAND_SEED

            B3HullData hull = b3CreateHull(points, 64, 20);
            Assert.That(hull != null);
            Assert.That(hull.vertexCount >= 4 && hull.vertexCount <= 20);
            Assert.That(hull.vertexCount - hull.edgeCount / 2 + hull.faceCount == 2);
            b3DestroyHull(hull);
        }

        /// <summary>
        /// XorShift32 + uniform-cube point generator. Same engine as FillSphereSample.
        /// </summary>
        public static void FillCubeSample(Span<Vector3> points, int count, uint seed)
        {
            uint RAND_LIMIT_LOCAL = 32767u;
            for (int i = 0; i < count; ++i)
            {
                B3FixedArray3<float> v = default;
                for (int k = 0; k < 3; ++k)
                {
                    seed ^= seed << 13;
                    seed ^= seed >> 17;
                    seed ^= seed << 5;
                    float r = (seed & RAND_LIMIT_LOCAL);
                    r /= RAND_LIMIT_LOCAL;
                    v[k] = 2.0f * r - 1.0f;
                }
                points[i].X = v[0];
                points[i].Y = v[1];
                points[i].Z = v[2];
            }
        }

        /// <summary>
        /// Pushes the working-stage bump capacities (faceCapacity = 5*M - 10, edgeCapacity =
        /// 24*M - 48 in src/hull.c::b3ComputeHullWorkSizes) close to their peak by sweeping M
        /// on a dense random sphere. If the peak face/edge count exceeds the cap and the free
        /// list fails to reclaim slots in time, the assertion at src/hull.c::NewFace/NewEdge
        /// fires (exit code 3). A dense sphere hull is fully triangulated, so F = 2M - 4 and the
        /// final face limit B3_MAX_HULL_FACES binds well before the vertex or edge limits.
        /// </summary>
        [Test]
        public static void CreateHullSphereStressTest()
        {
            const int N = 512;
            B3FixedArray512<Vector3> points = default;

            // Multiple seeds exercise different horizon-size / merge-cascade sequences.
            Span<uint> seeds = [12345u, 1u, 0xdeadbeefu, 0xcafef00du];

            // M kept <= 32 so the final face count 2M - 4 stays under B3_MAX_HULL_FACES
            Span<int> M_values = [16, 24, 32];

            for (int s = 0; s < (int)((ulong)(4 * sizeof(uint)) / (ulong)sizeof(uint)); ++s)
            {
                FillSphereSample(points, N, seeds[s]);

                for (int m = 0; m < (int)((ulong)(3 * sizeof(int)) / (ulong)sizeof(int)); ++m)
                {
                    int M = M_values[m];
                    B3HullData hull = b3CreateHull(points, N, M);
                    Assert.That(hull != null);
                    Assert.That(hull.vertexCount >= 4 && hull.vertexCount <= M);
                    Assert.That(hull.vertexCount - hull.edgeCount / 2 + hull.faceCount == 2);
                    Assert.That(hull.faceCount >= 4);
                    b3DestroyHull(hull);
                }
            }
        }

        /// <summary>
        /// Random points inside a cube produce a small final hull (8 corners, 6 faces) but
        /// generate heavy internal churn: every interior point gets fed to the conflict-list
        /// machinery, and most cone faces created during apex insertion are then merged out
        /// when their newly-created neighbors are coplanar. Exercises the merge cascade in
        /// b3HullBuilder_ConnectEdges/ConnectFaces and the corresponding RetireFace/RetireEdge
        /// reclaim path much harder than the sphere case (which has few merges).
        /// </summary>
        [Test]
        public static void CreateHullMergeChurnStressTest()
        {
            const int N = 4096;
            B3FixedArray4096<Vector3> points = default;

            Span<uint> seeds = [12345u, 0xdeadbeefu];

            for (int s = 0; s < (int)((ulong)(2 * sizeof(uint)) / (ulong)sizeof(uint)); ++s)
            {
                FillCubeSample(points, N, seeds[s]);

                // Stamp the 8 corners last so they're guaranteed extremes.
                for (int c = 0; c < 8; ++c)
                {
                    points[N - 8 + c].X = (c & 1) != 0 ? 1.0f : -1.0f;
                    points[N - 8 + c].Y = (c & 2) != 0 ? 1.0f : -1.0f;
                    points[N - 8 + c].Z = (c & 4) != 0 ? 1.0f : -1.0f;
                }

                B3HullData hull = b3CreateHull(points, N, 64);
                Assert.That(hull != null);
                Assert.That(hull.vertexCount == 8);
                Assert.That(hull.edgeCount == 24);
                Assert.That(hull.faceCount == 6);
                b3DestroyHull(hull);
            }
        }

        /// <summary>
        /// b3ComputeCosSin is a coarse approximation, so build rotations from libm to keep the
        /// analytic corner and plane positions exact.
        /// </summary>
        public static B3Quat ExactQuat(Vector3 axis, float radians)
        {
            float half = 0.5f * radians;
            float s = MathF.Sin(half);
            return new B3Quat { v = new Vector3(s * axis.X, s * axis.Y, s * axis.Z), s = MathF.Cos(half) };
        }

        /// <summary>
        /// The baked box hull is only exercised elsewhere through mass properties, which are analytic
        /// and never read boxPoints or boxPlanes. Pin the geometry itself against the transform so an
        /// axis swap in the point or plane bake cannot pass silently.
        /// </summary>
        public static int CheckTransformedBox(Vector3 h, B3Transform xf)
        {
            B3BoxHull box = b3MakeTransformedBoxHull(h.X, h.Y, h.Z, xf);

            float tol = 1e-5f;

            // Each corner is the transform of the signed half extent.
            for (int i = 0; i < 8; ++i)
            {
                Vector3 local = new Vector3(s_boxCornerSigns[i].X * h.X, s_boxCornerSigns[i].Y * h.Y, s_boxCornerSigns[i].Z * h.Z);
                Vector3 expected = b3TransformPoint(xf, local);
                Assert.That((box.boxPoints[i].X - expected.X), Is.InRange(-tol, tol));
                Assert.That((box.boxPoints[i].Y - expected.Y), Is.InRange(-tol, tol));
                Assert.That((box.boxPoints[i].Z - expected.Z), Is.InRange(-tol, tol));
            }

            // Face normals rotate with the box, offsets carry the rotated normal through the translation.
            Span<Vector3> localNormals = [b3Neg(b3Vec3_axisX), b3Vec3_axisX, b3Neg(b3Vec3_axisY), b3Vec3_axisY, b3Neg(b3Vec3_axisZ), b3Vec3_axisZ];
            Span<float> localOffsets = [h.X, h.X, h.Y, h.Y, h.Z, h.Z];
            for (int i = 0; i < 6; ++i)
            {
                Vector3 n = b3RotateVector(xf.q, localNormals[i]);
                float offset = localOffsets[i] + b3Dot(n, xf.p);
                Assert.That((box.boxPlanes[i].normal.X - n.X), Is.InRange(-tol, tol));
                Assert.That((box.boxPlanes[i].normal.Y - n.Y), Is.InRange(-tol, tol));
                Assert.That((box.boxPlanes[i].normal.Z - n.Z), Is.InRange(-tol, tol));
                Assert.That((box.boxPlanes[i].offset - offset), Is.InRange(-tol, tol));
            }

            // SoA vertex mirrors match the AoS points on all eight lanes.
            for (int i = 0; i < 8; ++i)
            {
                Assert.That((box.vx[i] - box.boxPoints[i].X), Is.InRange(-tol, tol));
                Assert.That((box.vy[i] - box.boxPoints[i].Y), Is.InRange(-tol, tol));
                Assert.That((box.vz[i] - box.boxPoints[i].Z), Is.InRange(-tol, tol));
            }

            // SoA normal mirrors carry the six real faces and zero the two pad lanes.
            for (int i = 0; i < 6; ++i)
            {
                Assert.That((box.nx[i] - box.boxPlanes[i].normal.X), Is.InRange(-tol, tol));
                Assert.That((box.ny[i] - box.boxPlanes[i].normal.Y), Is.InRange(-tol, tol));
                Assert.That((box.nz[i] - box.boxPlanes[i].normal.Z), Is.InRange(-tol, tol));
            }
            Assert.That(box.nx[6] == 0.0f && box.nx[7] == 0.0f);
            Assert.That(box.ny[6] == 0.0f && box.ny[7] == 0.0f);
            Assert.That(box.nz[6] == 0.0f && box.nz[7] == 0.0f);

            // The stored AABB bounds every baked corner.
            B3AABB pointBox = b3MakeAABB(box.boxPoints, 8, 0.0f);
            Assert.That(b3AABB_Contains(box.@base.aabb, pointBox));

            return 0;
        }

        [Test]
        public static void TransformedBoxHullTest()
        {
            Vector3 h = new Vector3(0.25f, 0.5f, 0.3f);

            // Identity.
            if (CheckTransformedBox(h, b3Transform_identity) != 0)
            {
                Assert.Fail();
            }

            // Translation only.
            B3Transform translated = new B3Transform { p = new Vector3(0.4f, -0.7f, 0.1f), q = b3Quat_identity };
            if (CheckTransformedBox(h, translated) != 0)
            {
                Assert.Fail();
            }

            // Rotation only. A quarter turn about Y swaps the world X and Z extents.
            B3Transform rotated = new B3Transform { p = b3Vec3_zero, q = ExactQuat(b3Vec3_axisY, 0.25f * B3_PI) };
            if (CheckTransformedBox(h, rotated) != 0)
            {
                Assert.Fail();
            }

            // Translation and rotation together.
            B3Transform transformed = new B3Transform { p = new Vector3(3.0f, -2.0f, 1.5f), q = ExactQuat(b3Vec3_axisZ, 0.25f * B3_PI) };
            if (CheckTransformedBox(h, transformed) != 0)
            {
                Assert.Fail();
            }
        }

        [Test]
        public static void CreateHullDegenerateTest()
        {
            // Real (non-null) buffer; pointCount < 4 cases are guarded inside Construct().
            Span<Vector3> collinear = [Vector3.Zero, new Vector3(1.0f, 0.0f, 0.0f), new Vector3(2.0f, 0.0f, 0.0f), new Vector3(3.0f, 0.0f, 0.0f), new Vector3(4.0f, 0.0f, 0.0f), new Vector3(5.0f, 0.0f, 0.0f), new Vector3(6.0f, 0.0f, 0.0f), new Vector3(7.0f, 0.0f, 0.0f)];

            // Empty input.
            Assert.That(b3CreateHull(collinear, 0, 8) == null);

            // Fewer than 4 points.
            Assert.That(b3CreateHull(collinear, 3, 8) == null);

            // 8 coincident points.
            Span<Vector3> coincident = [new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f), new Vector3(1.0f, 2.0f, 3.0f)];
            Assert.That(b3CreateHull(coincident, 8, 8) == null);

            // Collinear (along x-axis).
            Assert.That(b3CreateHull(collinear, 8, 8) == null);

            // Coplanar (in the xy-plane).
            Span<Vector3> coplanar = [Vector3.Zero, new Vector3(1.0f, 0.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f), new Vector3(2.0f, 0.5f, 0.0f), new Vector3(0.5f, 2.0f, 0.0f)];
            Assert.That(b3CreateHull(coplanar, 6, 8) == null);
        }

        public static float SlabRandom(ref uint state)
        {
            state = state * 1664525u + 1013904223u;
            return (state >> 8) / 16777216.0f;
        }

        /// <summary>
        /// Issue #225: a slab only a few merge tolerances thick used to hang, crash, or return a hull that missed its
        /// input by meters. Thin input must return NULL.
        /// </summary>
        [Test(ExpectedResult = 0)]
        public static int CreateHullThinSlabTest()
        {
            const int pointCount = 400;

            B3FixedArray400<Vector3> points = default;
            Span<float> thicknesses = [2e-5f, 4e-5f, 8e-5f, 1e-4f, 1.5e-4f, 2e-4f, 3e-4f, 1e-3f, 5e-3f, 0.05f, 0.2f, 1.0f];
            int thicknessCount = (int)((ulong)(12 * sizeof(float)) / (ulong)sizeof(float));

            for (int i = 0; i < thicknessCount; ++i)
            {
                bool thin = thicknesses[i] < 0.01f;

                // Fewer points keep the thick slabs under the half edge limit
                int count = thin ? pointCount : 40;

                for (uint seed = 1; seed <= 40; ++seed)
                {
                    uint state = seed;
                    for (int j = 0; j < count; ++j)
                    {
                        points[j].X = SlabRandom(ref state) * 10.0f - 5.0f;
                        points[j].Y = (SlabRandom(ref state) - 0.5f) * thicknesses[i];
                        points[j].Z = SlabRandom(ref state) * 10.0f - 5.0f;
                    }

                    B3HullData hull = b3CreateHull(points, count, B3_MAX_HULL_VERTICES);
                    if (thin)
                    {
                        Assert.That(hull == null);
                        continue;
                    }

                    Assert.That(hull != null);
                    Assert.That(hull.faceCount >= 4);
                    Assert.That(hull.vertexCount - hull.edgeCount / 2 + hull.faceCount == 2);
                    b3DestroyHull(hull);
                }
            }

            // Wide enough relative to its size, but thinner than linear slop
            Span<float> halfThicknesses = [0.4f * B3_LINEAR_SLOP, 0.6f * B3_LINEAR_SLOP];
            for (int i = 0; i < 2; ++i)
            {
                float h = halfThicknesses[i];
                Span<Vector3> box = [new Vector3(-0.5f, -h, -0.5f), new Vector3(0.5f, -h, -0.5f), new Vector3(0.5f, -h, 0.5f), new Vector3(-0.5f, -h, 0.5f), new Vector3(-0.5f, h, -0.5f), new Vector3(0.5f, h, -0.5f), new Vector3(0.5f, h, 0.5f), new Vector3(-0.5f, h, 0.5f)];

                B3HullData hull = b3CreateHull(box, 8, 8);
                if (i == 0)
                {
                    Assert.That(hull == null);
                }
                else
                {
                    Assert.That(hull != null);
                    Assert.That(hull.faceCount == 6);
                    b3DestroyHull(hull);
                }
            }

            return 0;
        }

        public static void FillPoints2D(Span<B3Point2D> pts, ReadOnlySpan<Vector2> input, int count)
        {
            for (int i = 0; i < count; ++i)
            {
                pts[i].p = input[i];
                pts[i].separation = 0.0f;
                pts[i].originalIndex = i;
            }
        }

        public static float Hull2DArea(ReadOnlySpan<B3Point2D> hull, int count)
        {
            float sum = 0.0f;
            for (int i = 0; i < count; ++i)
            {
                int next = (i + 1) % count;
                sum += hull[i].p.X * hull[next].p.Y - hull[i].p.Y * hull[next].p.X;
            }

            return 0.5f * sum;
        }

        /// <summary>
        /// Interior points contribute no area, so they must not survive the hull.
        /// </summary>
        [Test]
        public static void Hull2DSquareTest()
        {
            Span<Vector2> input = [new Vector2(-1.0f, -1.0f), new Vector2(1.0f, -1.0f), new Vector2(1.0f, 1.0f), new Vector2(-1.0f, 1.0f), Vector2.Zero, new Vector2(0.5f, 0.25f), new Vector2(-0.3f, 0.6f), new Vector2(0.1f, -0.4f)];

            B3FixedArray8<B3Point2D> pts = default;
            B3FixedArray16<B3Point2D> hull = default;
            FillPoints2D(pts, input, 8);

            int count = b3Hull2D(pts, 8, hull, 0);
            Assert.That(count == 4);

            // The reduction code assumes counter clockwise winding
            Assert.That(Hull2DArea(hull, count) > 0.0f);

            B3FixedArray8<bool> onHull = default;
            for (int i = 0; i < count; ++i)
            {
                Assert.That(0 <= hull[i].originalIndex && hull[i].originalIndex < 8);
                onHull[hull[i].originalIndex] = true;
            }

            for (int i = 0; i < 4; ++i)
            {
                Assert.That(onHull[i] == true);
            }

            for (int i = 4; i < 8; ++i)
            {
                Assert.That(onHull[i] == false);
            }
        }

        [Test]
        public static void Hull2DCollinearTest()
        {
            Span<Vector2> input = [Vector2.Zero, new Vector2(1.0f, 0.0f), new Vector2(2.0f, 0.0f), new Vector2(3.0f, 0.0f), new Vector2(4.0f, 0.0f)];

            B3FixedArray5<B3Point2D> pts = default;
            B3FixedArray10<B3Point2D> hull = default;
            FillPoints2D(pts, input, 5);

            Assert.That(b3Hull2D(pts, 5, hull, 0) == 2);
        }

        /// <summary>
        /// Coincident points weld and the lower input index wins, so a sort order change cannot
        /// swap which of the two survives.
        /// </summary>
        [Test]
        public static void Hull2DWeldTest()
        {
            float offset = 0.1f * B3_LINEAR_SLOP;

            Span<Vector2> input = [new Vector2(-1.0f, -1.0f), new Vector2(1.0f, -1.0f), new Vector2(1.0f, 1.0f), new Vector2(-1.0f, 1.0f), new Vector2(-1.0f + offset, -1.0f + offset)];

            B3FixedArray5<B3Point2D> pts = default;
            B3FixedArray10<B3Point2D> hull = default;
            FillPoints2D(pts, input, 5);

            int count = b3Hull2D(pts, 5, hull, 0);
            Assert.That(count == 4);

            for (int i = 0; i < count; ++i)
            {
                Assert.That(hull[i].originalIndex != 4);
            }
        }

        [Test]
        public static void SimplifyHull2DTargetTest()
        {
            B3FixedArray20<B3Point2D> pts = default;
            B3FixedArray40<B3Point2D> hull = default;

            for (int i = 0; i < 20; ++i)
            {
                float angle = 2.0f * B3_PI * i / 20.0f;
                pts[i].p = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                pts[i].separation = 0.0f;
                pts[i].originalIndex = i;
            }

            int hullCount = b3Hull2D(pts, 20, hull, 0);
            Assert.That(hullCount == 20);

            int count = b3SimplifyHull2D(hull, hullCount, 6);
            Assert.That(count == 6);
            Assert.That(Hull2DArea(hull, count) > 0.0f);
        }

        [Test]
        public static void SimplifyHull2DNoopTest()
        {
            Span<Vector2> input = [new Vector2(-1.0f, -1.0f), new Vector2(1.0f, -1.0f), new Vector2(1.0f, 1.0f), new Vector2(-1.0f, 1.0f)];

            B3FixedArray4<B3Point2D> pts = default;
            B3FixedArray8<B3Point2D> hull = default;
            FillPoints2D(pts, input, 4);

            int hullCount = b3Hull2D(pts, 4, hull, 0);
            Assert.That(hullCount == 4);

            Assert.That(b3SimplifyHull2D(hull, hullCount, 8) == 4);
            Assert.That(b3SimplifyHull2D(hull, hullCount, 4) == 4);
        }

        /// <summary>
        /// The surviving point set must not depend on the order the points arrive in. The reduction
        /// runs inside the solver, so an input order dependence would show up as a determinism bug.
        /// </summary>
        [Test]
        public static void Hull2DOrderTest()
        {
            Span<Vector2> input = [new Vector2(-2.0f, -1.0f), new Vector2(0.0f, -1.5f), new Vector2(2.0f, -1.0f), new Vector2(2.5f, 0.5f), new Vector2(1.0f, 2.0f), new Vector2(-1.0f, 1.8f), new Vector2(-2.5f, 0.4f), new Vector2(0.2f, 0.1f)];

            Span<int> permutation = [5, 2, 7, 0, 4, 6, 1, 3];

            B3FixedArray8<B3Point2D> pts = default;
            B3FixedArray16<B3Point2D> hull = default;
            FillPoints2D(pts, input, 8);

            int count1 = b3Hull2D(pts, 8, hull, 0);
            Assert.That(count1 == 7);

            B3FixedArray8<bool> onHull1 = default;
            for (int i = 0; i < count1; ++i)
            {
                onHull1[hull[i].originalIndex] = true;
            }

            B3FixedArray8<B3Point2D> shuffled = default;
            B3FixedArray16<B3Point2D> shuffledHull = default;
            for (int i = 0; i < 8; ++i)
            {
                shuffled[i].p = input[permutation[i]];
                shuffled[i].separation = 0.0f;
                shuffled[i].originalIndex = i;
            }

            int count2 = b3Hull2D(shuffled, 8, shuffledHull, 0);
            Assert.That(count2 == count1);

            B3FixedArray8<bool> onHull2 = default;
            for (int i = 0; i < count2; ++i)
            {
                onHull2[permutation[shuffledHull[i].originalIndex]] = true;
            }

            for (int i = 0; i < 8; ++i)
            {
                Assert.That(onHull1[i] == onHull2[i]);
            }
        }

        /// <summary>
        /// Float rounding can call the middle of three nearly collinear points a left turn in both chains.
        /// Listing it twice gave the mesh manifold a duplicate point.
        /// </summary>
        [Test]
        public static void Hull2DNearCollinearTest()
        {
            Span<Vector2> input = [new Vector2(0.42742428183555603f, -0.9914372563362122f), new Vector2(0.8582707643508911f, -0.7915351390838623f), new Vector2(1.5856003761291504f, -0.45407217741012573f)];

            B3FixedArray3<B3Point2D> pts = default;
            B3FixedArray6<B3Point2D> hull = default;
            FillPoints2D(pts, input, 3);

            int count = b3Hull2D(pts, 3, hull, 0);
            Assert.That(2 <= count && count <= 3);

            for (int i = 0; i < count; ++i)
            {
                for (int j = i + 1; j < count; ++j)
                {
                    Assert.That(hull[i].originalIndex != hull[j].originalIndex);
                }
            }
        }

        /// <summary>
        /// A 3 by 3 grid has three points on each side. Only the corners are strict hull vertices.
        /// </summary>
        [Test]
        public static void Hull2DKeepCollinearTest()
        {
            B3FixedArray9<Vector2> input = default;
            for (int i = 0; i < 9; ++i)
            {
                input[i] = new Vector2((i % 3), (i / 3));
            }

            B3FixedArray9<B3Point2D> pts = default;
            B3FixedArray18<B3Point2D> hull = default;
            FillPoints2D(pts, input, 9);
            Assert.That(b3Hull2D(pts, 9, hull, 0) == 4);

            FillPoints2D(pts, input, 9);
            int count = b3Hull2D(pts, 9, hull, (int)B3Hull2DFlags.b3_hull2DKeepCollinear);
            Assert.That(count == 8);
            Assert.That(Hull2DArea(hull, count) > 0.0f);

            for (int i = 0; i < count; ++i)
            {
                Assert.That(hull[i].originalIndex != 4);
            }

            // All collinear keeps every point
            Span<Vector2> line = [Vector2.Zero, new Vector2(1.0f, 0.0f), new Vector2(2.0f, 0.0f), new Vector2(3.0f, 0.0f)];
            FillPoints2D(pts, line, 4);
            Assert.That(b3Hull2D(pts, 4, hull, (int)B3Hull2DFlags.b3_hull2DKeepCollinear) == 4);
        }

        /// <summary>
        /// Coincident points under the exact merge: the earlier point survives unless a later one is deeper by
        /// more than the linear slop. The default weld always keeps the earlier point.
        /// </summary>
        [Test]
        public static void Hull2DExactMergeTest()
        {
            Span<Vector2> input = [new Vector2(-1.0f, -1.0f), new Vector2(1.0f, -1.0f), new Vector2(1.0f, 1.0f), new Vector2(-1.0f, 1.0f), new Vector2(-1.0f, -1.0f)];

            Span<float> depths = [2.0f * B3_LINEAR_SLOP, 0.5f * B3_LINEAR_SLOP];
            Span<int> expected = [4, 0];

            for (int k = 0; k < 2; ++k)
            {
                B3FixedArray5<B3Point2D> pts = default;
                B3FixedArray10<B3Point2D> hull = default;
                FillPoints2D(pts, input, 5);
                pts[4].separation = -depths[k];

                int count = b3Hull2D(pts, 5, hull, (int)B3Hull2DFlags.b3_hull2DExactMerge);
                Assert.That(count == 4);

                int survivor = -1;
                for (int i = 0; i < count; ++i)
                {
                    if (hull[i].originalIndex == 0 || hull[i].originalIndex == 4)
                    {
                        survivor = hull[i].originalIndex;
                    }
                }
                Assert.That(survivor == expected[k]);

                FillPoints2D(pts, input, 5);
                pts[4].separation = -depths[k];
                count = b3Hull2D(pts, 5, hull, 0);
                Assert.That(count == 4);

                for (int i = 0; i < count; ++i)
                {
                    Assert.That(hull[i].originalIndex != 4);
                }
            }
        }

        /// <summary>
        /// The index order flag returns the same points sorted by input index
        /// </summary>
        [Test]
        public static void Hull2DIndexOrderTest()
        {
            Span<Vector2> input = [new Vector2(1.0f, 2.0f), new Vector2(-2.5f, 0.4f), new Vector2(2.0f, -1.0f), new Vector2(0.2f, 0.1f), new Vector2(-2.0f, -1.0f), new Vector2(2.5f, 0.5f), new Vector2(0.0f, -1.5f), new Vector2(-1.0f, 1.8f)];

            B3FixedArray8<B3Point2D> pts = default;
            B3FixedArray16<B3Point2D> hull = default;
            FillPoints2D(pts, input, 8);
            int count1 = b3Hull2D(pts, 8, hull, 0);

            B3FixedArray8<bool> onHull = default;
            for (int i = 0; i < count1; ++i)
            {
                onHull[hull[i].originalIndex] = true;
            }

            FillPoints2D(pts, input, 8);
            int count2 = b3Hull2D(pts, 8, hull, (int)B3Hull2DFlags.b3_hull2DIndexOrder);
            Assert.That(count2 == count1);

            for (int i = 0; i < count2; ++i)
            {
                Assert.That(onHull[hull[i].originalIndex]);
                Assert.That(i == 0 || hull[i - 1].originalIndex < hull[i].originalIndex);
            }
        }
    }
}
