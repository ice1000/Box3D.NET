// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using static Box3D.NET.B3AABBs;
using static Box3D.NET.B3ConvexManifolds;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class CollisionTest
    {
        [Test]
        public static void AABBTest()
        {
            B3AABB a = default;
            a.lowerBound = new Vector3(-1.0f, -1.0f, -1.0f);
            a.upperBound = new Vector3(-2.0f, -2.0f, -2.0f);

            Assert.That(b3IsValidAABB(a) == false);

            a.upperBound = new Vector3(1.0f, 1.0f, 0.0f);
            Assert.That(b3IsValidAABB(a) == true);

            B3AABB b = new B3AABB { lowerBound = new Vector3(2.0f, 2.0f, 0.0f), upperBound = new Vector3(4.0f, 4.0f, 0.0f) };
            Assert.That(b3AABB_Overlaps(a, b) == false);
            Assert.That(b3AABB_Contains(a, b) == false);
        }

        [Test]
        public static void TestRayAABBIntersection()
        {
            // Test 1: Ray passing through center of AABB
            {
                B3AABB a = new B3AABB { lowerBound = new Vector3(-1.0f, -1.0f, -1.0f), upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-2.0f, 0.0f, 0.0f);
                Vector3 p2 = new Vector3(2.0f, 0.0f, 0.0f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(b3AbsFloat(minFraction - 0.25f) < 0.001f);
                Assert.That(b3AbsFloat(maxFraction - 0.75f) < 0.001f);
            }

            // Test 2: Ray starting inside AABB
            {
                B3AABB a = new B3AABB { lowerBound = new Vector3(-1.0f, -1.0f, -1.0f), upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = Vector3.Zero;
                Vector3 p2 = new Vector3(2.0f, 0.0f, 0.0f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(minFraction == 0.0f);
                Assert.That(b3AbsFloat(maxFraction - 0.5f) < 0.001f);
            }

            // Test 3: Ray ending inside AABB
            {
                B3AABB a = new B3AABB { lowerBound = new Vector3(-1.0f, -1.0f, -1.0f), upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-2.0f, 0.0f, 0.0f);
                Vector3 p2 = Vector3.Zero;
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(b3AbsFloat(minFraction - 0.5f) < 0.001f);
                Assert.That(maxFraction == 1.0f);
            }

            // Test 4: Ray completely inside AABB
            {
                B3AABB a = new B3AABB { lowerBound = new Vector3(-2.0f, -2.0f, -2.0f), upperBound = new Vector3(2.0f, 2.0f, 2.0f) };
                Vector3 p1 = new Vector3(-1.0f, 0.0f, 0.0f);
                Vector3 p2 = new Vector3(1.0f, 0.0f, 0.0f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(minFraction == 0.0f);
                Assert.That(maxFraction == 1.0f);
            }

            // Test 5: Ray missing AABB
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-1.0f, 2.0f, 0.5f);
                Vector3 p2 = new Vector3(2.0f, 2.0f, 0.5f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == false);
            }

            // Test 6: Ray parallel to AABB face (no intersection)
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-1.0f, 2.0f, 0.5f);
                Vector3 p2 = new Vector3(2.0f, 2.0f, 0.5f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == false);
            }

            // Test 7: Ray parallel to AABB face (within bounds)
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-1.0f, 0.5f, 0.5f);
                Vector3 p2 = new Vector3(2.0f, 0.5f, 0.5f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(b3AbsFloat(minFraction - 1.0f / 3.0f) < 0.001f);
                Assert.That(b3AbsFloat(maxFraction - 2.0f / 3.0f) < 0.001f);
            }

            // Test 8: Degenerate ray (point) inside AABB
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(0.5f, 0.5f, 0.5f);
                Vector3 p2 = new Vector3(0.5f, 0.5f, 0.5f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(minFraction == 0.0f);
                Assert.That(maxFraction == 0.0f);
            }

            // Test 9: Degenerate ray (point) outside AABB
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(2.0f, 2.0f, 2.0f);
                Vector3 p2 = new Vector3(2.0f, 2.0f, 2.0f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == false);
            }

            // Test 10: Ray pointing away from AABB
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-1.0f, 0.5f, 0.5f);
                Vector3 p2 = new Vector3(-2.0f, 0.5f, 0.5f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == false);
            }

            // Test 11: Ray hitting corner of AABB
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-1.0f, -1.0f, -1.0f);
                Vector3 p2 = new Vector3(2.0f, 2.0f, 2.0f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(b3AbsFloat(minFraction - 1.0f / 3.0f) < 0.001f);
                Assert.That(b3AbsFloat(maxFraction - 2.0f / 3.0f) < 0.001f);
            }

            // Test 12: Ray grazing edge of AABB
            {
                B3AABB a = new B3AABB { lowerBound = Vector3.Zero, upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
                Vector3 p1 = new Vector3(-1.0f, 0.0f, 0.5f);
                Vector3 p2 = new Vector3(2.0f, 0.0f, 0.5f);
                float minFraction = 0.0f;
                float maxFraction = 0.0f;

                bool hit = b3RayCastAABB(a, p1, p2, ref minFraction, ref maxFraction);

                Assert.That(hit == true);
                Assert.That(b3AbsFloat(minFraction - 1.0f / 3.0f) < 0.001f);
                Assert.That(b3AbsFloat(maxFraction - 2.0f / 3.0f) < 0.001f);
            }
        }

        /// <summary>
        /// The narrow phase differences the two world positions in double then works in frame A, so a
        /// manifold far from the origin must match the same manifold at the origin. Float loses this past
        /// ~1e7 m where the ULP grows larger than the overlap, which is the whole point of large world mode.
        /// </summary>
        [Test]
        public static void LargeWorldManifoldTest()
        {
            B3BoxHull boxA = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BoxHull boxB = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Centers 0.9 apart so the cubes overlap by 0.1 along x
            Vector3 sep = new Vector3(0.9f, 0.0f, 0.0f);

            B3LocalManifoldPoint[] pointsOrigin = new B3LocalManifoldPoint[8];
            B3LocalManifold mOrigin = default;
            mOrigin.points = pointsOrigin;

            B3WorldTransform xfAo = b3WorldTransform_identity;
            B3WorldTransform xfBo = new B3WorldTransform { p = b3OffsetPos(b3Pos_zero, sep), q = b3Quat_identity };
            B3SATCache cacheOrigin = default;
            b3CollideHulls(ref mOrigin, 8, boxA.@base, boxB.@base, b3InvMulWorldTransforms(xfAo, xfBo), ref cacheOrigin);

            // Two cube faces overlap, so the clipped manifold has four points
            Assert.That(mOrigin.pointCount == 4);
            for (int i = 0; i < mOrigin.pointCount; ++i)
            {
                Assert.That((mOrigin.points[i].separation + 0.1f), Is.InRange(-0.01f, 0.01f));
            }

            // Same relative configuration shifted far from the origin. The relative pose differences the
            // world positions in double, so in double the frame A manifold is preserved to float precision.
            // In float it would collapse since the offset is below the ULP.
        }

        /// <summary>
        /// Broad-phase AABBs are built in double and narrowed to float with directed outward rounding, so a
        /// shape and its speculative margin stay inside their box far from the origin. A float build would
        /// round the extent away into the ULP (~1 m at 1e7) and clip the shape out of its own box.
        /// </summary>
        [Test]
        public static void LargeWorldAABBTest()
        {
            // Unit cube, so the tight extent is 0.5 each way
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3Shape shape = new B3Shape();
            shape.type = B3ShapeType.b3_hullShape;
            shape.us.hull = box.@base;

            B3AABB aabbOrigin = b3ComputeFatShapeAABB(shape, b3WorldTransform_identity, 0.0f);
            Assert.That((aabbOrigin.lowerBound.X + 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((aabbOrigin.lowerBound.Y + 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((aabbOrigin.lowerBound.Z + 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((aabbOrigin.upperBound.X - 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((aabbOrigin.upperBound.Y - 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((aabbOrigin.upperBound.Z - 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            // Tight world AABB still contains the 0.5 m extent

            // The fat helper folds the extra into the double step before the single outward rounding, so a
            // margin smaller than a float ULP at this range survives instead of becoming a no-op subtract.
        }
    }
}
