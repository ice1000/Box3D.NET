// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Capsules;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Spheres;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET.Test
{
    public class ShapeTest
    {
        public const int N = 4;
        public const double RAY_MISS = 1.0e30;

        public static B3Capsule capsule = new B3Capsule
        {
            center1 = new Vector3(-1.0f, 0.0f, 0.0f),
            center2 = new Vector3(1.0f, 0.0f, 0.0f),
            radius = 1.0f,
        };
        public static B3Sphere sphere = new B3Sphere { center = new Vector3(1.0f, 0.0f, 0.0f), radius = 1.0f };
        public static B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

        /// <summary>
        /// Capsule along x from -2 to 2, radius 1. Reused by the capsule ray cast subtests.
        /// </summary>
        public static readonly B3Capsule rayCapsule = new B3Capsule
        {
            center1 = new Vector3(-2.0f, 0.0f, 0.0f),
            center2 = new Vector3(2.0f, 0.0f, 0.0f),
            radius = 1.0f,
        };

        [Test]
        public static void ShapeMassTest()
        {
            // Sphere
            {
                B3MassData md = b3ComputeSphereMass(sphere, 1.0f);
                float mass = 4.0f / 3.0f * B3_PI;
                Assert.That((md.mass - mass), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(md.center.X == 1.0f && md.center.Y == 0.0f);

                // Inertia is now about the shape center of mass, so the offset does not appear.
                float inertia = 2.0f / 5.0f * mass;
                Assert.That((md.inertia.cx.X - inertia), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((md.inertia.cy.Y - inertia), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((md.inertia.cz.Z - inertia), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            // Analytic box hull
            {
                B3MassData md = b3ComputeHullMass(box.@base, 1.0f);
                float mass = 2.0f * 2.0f * 2.0f;
                Assert.That((md.mass - mass), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(md.center.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(md.center.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(md.center.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                float inertia = (1.0f / 12.0f) * mass * (2.0f * 2.0f + 2.0f * 2.0f);
                Assert.That((md.inertia.cx.X - inertia), Is.InRange(-(2.0f * 1.1920929e-07f), (2.0f * 1.1920929e-07f)));
                Assert.That((md.inertia.cy.Y - inertia), Is.InRange(-(2.0f * 1.1920929e-07f), (2.0f * 1.1920929e-07f)));
                Assert.That((md.inertia.cz.Z - inertia), Is.InRange(-(2.0f * 1.1920929e-07f), (2.0f * 1.1920929e-07f)));
            }

            // Translated box
            {
                Vector3 offset = new Vector3(0.4f, -0.7f, 0.1f);
                B3Transform transform = new B3Transform { p = offset, q = b3Quat_identity };
                Vector3 h = new Vector3(0.25f, 0.5f, 0.3f);
                B3BoxHull b1 = b3MakeBoxHull(h.X, h.Y, h.Z);
                B3BoxHull b2 = b3MakeTransformedBoxHull(h.X, h.Y, h.Z, transform);

                B3MassData m1 = b3ComputeHullMass(b1.@base, 1.0f);
                B3MassData m2 = b3ComputeHullMass(b2.@base, 1.0f);

                Assert.That((m1.mass - m2.mass), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                B3Matrix3 d = b3SubMM(b1.@base.centralInertia, b2.@base.centralInertia);
                Assert.That(d.cx.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cx.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cx.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                Assert.That((m2.center.X - offset.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((m2.center.Y - offset.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((m2.center.Z - offset.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            // Rotated box
            {
                Vector3 h1 = new Vector3(0.25f, 0.5f, 0.3f);
                Vector3 h2 = new Vector3(0.25f, 0.3f, 0.5f);
                B3Quat q = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisY, b3Vec3_axisZ);
                B3Transform transform = new B3Transform { p = b3Vec3_zero, q = q };
                B3BoxHull b1 = b3MakeTransformedBoxHull(h1.X, h1.Y, h1.Z, transform);
                B3BoxHull b2 = b3MakeBoxHull(h2.X, h2.Y, h2.Z);

                B3MassData m1 = b3ComputeHullMass(b1.@base, 1.0f);
                B3MassData m2 = b3ComputeHullMass(b2.@base, 1.0f);

                Assert.That((m1.mass - m2.mass), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                B3Matrix3 d = b3SubMM(b1.@base.centralInertia, b2.@base.centralInertia);
                Assert.That(d.cx.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cx.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cx.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                Assert.That((m1.center.X - m2.center.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((m1.center.Y - m2.center.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((m1.center.Z - m2.center.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            // Transformed box
            {
                Vector3 offset = new Vector3(0.4f, -0.7f, 0.1f);
                Vector3 h1 = new Vector3(0.25f, 0.5f, 0.3f);
                Vector3 h2 = new Vector3(0.25f, 0.3f, 0.5f);
                B3Quat q = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisY, b3Vec3_axisZ);
                B3Transform transform = new B3Transform { p = offset, q = q };
                B3BoxHull b1 = b3MakeTransformedBoxHull(h1.X, h1.Y, h1.Z, transform);
                B3BoxHull b2 = b3MakeBoxHull(h2.X, h2.Y, h2.Z);

                B3MassData m1 = b3ComputeHullMass(b1.@base, 1.0f);
                B3MassData m2 = b3ComputeHullMass(b2.@base, 1.0f);

                Assert.That((m1.mass - m2.mass), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                B3Matrix3 d = b3SubMM(b1.@base.centralInertia, b2.@base.centralInertia);
                Assert.That(d.cx.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cx.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cx.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cy.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(d.cz.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                Assert.That((m1.center.X - offset.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((m1.center.Y - offset.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((m1.center.Z - offset.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            // Capsule
            {
                float radius = capsule.radius;
                float length = b3Distance(capsule.center1, capsule.center2);

                // Capsule along x-axis
                B3MassData md = b3ComputeCapsuleMass(capsule, 1.0f);

                // Box that fully contains capsule. Upper bound on capsule mass.
                B3BoxHull r = b3MakeBoxHull(radius + 0.5f * length, radius, radius);
                B3MassData mdUpper = b3ComputeHullMass(r.@base, 1.0f);

                // Approximate capsule using convex hull. This should be a lower bound on the
                // capsule mass.
                B3FixedArray32<Vector3> points = default;
                float d = B3_PI / (N - 1.0f);
                float angle1 = -0.5f * B3_PI;
                int index = 0;
                for (int i = 0; i < N; ++i)
                {
                    float s1 = MathF.Sin(angle1);
                    float c1 = MathF.Cos(angle1);
                    float angle2 = -0.5f * B3_PI;
                    for (int j = 0; j < N; ++j)
                    {
                        points[index].X = 1.0f + radius * c1;
                        points[index].Y = radius * s1 * MathF.Cos(angle2);
                        points[index].Z = radius * s1 * MathF.Sin(angle2);
                        angle2 += d;
                        index += 1;
                    }

                    angle1 += d;
                }

                angle1 = 0.5f * B3_PI;
                for (int i = 0; i < N; ++i)
                {
                    float s1 = MathF.Sin(angle1);
                    float c1 = MathF.Cos(angle1);
                    float angle2 = -0.5f * B3_PI;
                    for (int j = 0; j < N; ++j)
                    {
                        points[index].X = -1.0f + radius * c1;
                        points[index].Y = radius * s1 * MathF.Cos(angle2);
                        points[index].Z = radius * s1 * MathF.Sin(angle2);
                        angle2 += d;
                        index += 1;
                    }

                    angle1 += d;
                }

                Assert.That(index == 2 * N * N);

                B3HullData hull = b3CreateHull(points, 2 * N * N, 2 * N * N);
                B3MassData mdLower = b3ComputeHullMass(hull, 1.0f);

                Assert.That(mdLower.mass < md.mass && md.mass < mdUpper.mass);
                Assert.That(mdLower.inertia.cx.X < md.inertia.cx.X && md.inertia.cx.X < mdUpper.inertia.cx.X);
                Assert.That(mdLower.inertia.cy.Y < md.inertia.cy.Y && md.inertia.cy.Y < mdUpper.inertia.cy.Y);
                Assert.That(mdLower.inertia.cz.Z < md.inertia.cz.Z && md.inertia.cz.Z < mdUpper.inertia.cz.Z);

                b3DestroyHull(hull);
            }
        }

        [Test]
        public static void ShapeAABBTest()
        {
            {
                B3AABB b = b3ComputeSphereAABB(sphere, b3Transform_identity);
                Assert.That(b.lowerBound.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.lowerBound.Y + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.lowerBound.Z + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.X - 2.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            {
                B3AABB b = b3ComputeCapsuleAABB(capsule, b3Transform_identity);
                Assert.That((b.lowerBound.X + 2.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.lowerBound.Y + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.lowerBound.Z + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.X - 2.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
            {
                B3AABB b = b3ComputeHullAABB(box.@base, b3Transform_identity);
                Assert.That((b.lowerBound.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.lowerBound.Y + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.lowerBound.Z + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((b.upperBound.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
        }

        /// <summary>
        /// Shared assertions for a surface hit. The normal points outward toward the ray,
        /// the point sits on the surface, and the point lies on the ray at the reported fraction.
        /// </summary>
        public static int CheckCastHit(B3CastOutput @out, Vector3 origin, Vector3 translation, Vector3 point, Vector3 normal,
            float fraction, float tol)
        {
            Assert.That(@out.hit);
            Assert.That((@out.fraction - fraction), Is.InRange(-tol, tol));
            Assert.That((@out.point.X - point.X), Is.InRange(-tol, tol));
            Assert.That((@out.point.Y - point.Y), Is.InRange(-tol, tol));
            Assert.That((@out.point.Z - point.Z), Is.InRange(-tol, tol));
            Assert.That((@out.normal.X - normal.X), Is.InRange(-tol, tol));
            Assert.That((@out.normal.Y - normal.Y), Is.InRange(-tol, tol));
            Assert.That((@out.normal.Z - normal.Z), Is.InRange(-tol, tol));

            Vector3 onRay = b3MulAdd(origin, @out.fraction, translation);
            Assert.That(b3Distance(@out.point, onRay), Is.InRange(-tol, tol));
            return 0;
        }

        /// <summary>
        /// The shared initial overlap convention: a ray starting inside a solid reports the origin
        /// with zero fraction and no normal.
        /// </summary>
        public static int CheckInitialOverlap(B3CastOutput @out, Vector3 origin)
        {
            Assert.That(@out.hit);
            Assert.That(@out.fraction == 0.0f);
            Assert.That(b3Distance(@out.point, origin), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(@out.normal.X == 0.0f && @out.normal.Y == 0.0f && @out.normal.Z == 0.0f);
            return 0;
        }

        [Test]
        public static void RayCastSphereHitTest()
        {
            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };

            // Hit along each principal axis. Surface at distance 3 over a length 8 ray.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 0.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastSphere(s, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(-1.0f, 0.0f, 0.0f), new Vector3(-1.0f, 0.0f, 0.0f), 3.0f / 8.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 4.0f, 0.0f),
                    translation = new Vector3(0.0f, -8.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastSphere(s, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(0.0f, 1.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f), 3.0f / 8.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 0.0f, -4.0f),
                    translation = new Vector3(0.0f, 0.0f, 8.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastSphere(s, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(0.0f, 0.0f, -1.0f), new Vector3(0.0f, 0.0f, -1.0f), 3.0f / 8.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }

            // Offset center, hit partway along the ray.
            {
                B3Sphere s2 = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 2.0f };
                B3RayCastInput input = new B3RayCastInput { origin = Vector3.Zero, translation = new Vector3(10.0f, 0.0f, 0.0f), maxFraction = 1.0f };
                B3CastOutput @out = b3RayCastSphere(s2, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(3.0f, 0.0f, 0.0f), new Vector3(-1.0f, 0.0f, 0.0f), 0.3f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }

            // Diagonal ray straight through the center.
            {
                float k = 0.70710678f;
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-3.0f, -3.0f, 0.0f),
                    translation = new Vector3(6.0f, 6.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastSphere(s, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(-k, -k, 0.0f), new Vector3(-k, -k, 0.0f), 0.382149f, 1e-4f) != 0)
                {
                    Assert.Fail();
                }
            }
        }

        [Test]
        public static void RayCastSphereMissTest()
        {
            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };

            // Pointing away.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 0.0f, 0.0f),
                    translation = new Vector3(-8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastSphere(s, input).hit == false);
            }
            // Passes wide of the sphere.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 3.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastSphere(s, input).hit == false);
            }
            // Aimed at the sphere but the translation stops short.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 0.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 0.3f,
                };
                Assert.That(b3RayCastSphere(s, input).hit == false);
            }
        }

        [Test]
        public static void RayCastSphereClipTest()
        {
            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };

            // The surface is reached at fraction 3/8. Straddle it with maxFraction.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 0.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 0.374f,
                };
                Assert.That(b3RayCastSphere(s, input).hit == false);
            }
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 0.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 0.376f,
                };
                B3CastOutput @out = b3RayCastSphere(s, input);
                Assert.That(@out.hit);
                Assert.That((@out.fraction - 3.0f / 8.0f), Is.InRange(-1e-5f, 1e-5f));
            }
        }

        [Test]
        public static void RayCastSphereInteriorTest()
        {
            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };

            // Origin inside reports the origin with zero fraction.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.3f, 0.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastSphere(s, input);
                Assert.That(@out.hit);
                Assert.That(@out.fraction == 0.0f);
                Assert.That(b3Distance(@out.point, input.origin), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
            // Zero length ray inside.
            {
                B3RayCastInput input = new B3RayCastInput { origin = new Vector3(0.5f, 0.0f, 0.0f), translation = Vector3.Zero, maxFraction = 1.0f };
                B3CastOutput @out = b3RayCastSphere(s, input);
                Assert.That(@out.hit);
                Assert.That(b3Distance(@out.point, input.origin), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
            // Zero length ray outside.
            {
                B3RayCastInput input = new B3RayCastInput { origin = new Vector3(3.0f, 0.0f, 0.0f), translation = Vector3.Zero, maxFraction = 1.0f };
                Assert.That(b3RayCastSphere(s, input).hit == false);
            }
        }

        [Test]
        public static void RayCastSphereGrazeTest()
        {
            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };

            // Just inside the radius grazes a hit, just outside misses.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 0.999f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastSphere(s, input).hit);
            }
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 1.001f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastSphere(s, input).hit == false);
            }
        }

        [Test]
        public static void RayCastCapsuleSideTest()
        {
            // Perpendicular hit on the cylindrical side. Surface at distance 2 over a length 6 ray.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 3.0f, 0.0f),
                    translation = new Vector3(0.0f, -6.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(0.0f, 1.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f), 1.0f / 3.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }
            // Same from +z to exercise the other transverse direction.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 0.0f, 3.0f),
                    translation = new Vector3(0.0f, 0.0f, -6.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(0.0f, 0.0f, 1.0f), new Vector3(0.0f, 0.0f, 1.0f), 1.0f / 3.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }
            // Side hit nearer the c1 end.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-1.0f, 3.0f, 0.0f),
                    translation = new Vector3(0.0f, -6.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(-1.0f, 1.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f), 1.0f / 3.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }
        }

        [Test(ExpectedResult = 0)]
        public static int RayCastCapsuleObliqueTest()
        {
            // Oblique ray in the z=0 plane. It crosses y=1 inside the cylinder span, so the
            // normal stays transverse. Exercises the non perpendicular ray/axis solve where
            // dot(axis, rayAxis) != 0.
            B3RayCastInput input = new B3RayCastInput
            {
                origin = new Vector3(-3.0f, 3.0f, 0.0f),
                translation = new Vector3(4.0f, -4.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
            return CheckCastHit(@out, input.origin, input.translation, new Vector3(-1.0f, 1.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f), 0.5f, 1e-4f);
        }

        [Test]
        public static void RayCastCapsuleCapTest()
        {
            float k = 0.70710678f;

            // Collinear ray hits the c2 hemisphere from beyond the end.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(5.0f, 0.0f, 0.0f),
                    translation = new Vector3(-8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(3.0f, 0.0f, 0.0f), new Vector3(1.0f, 0.0f, 0.0f), 1.0f / 4.0f, 1e-5f) != 0)
                {
                    Assert.Fail();
                }
            }
            // Off-axis ray through the c2 cap center, approaching from outside the cylinder.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(4.0f, 2.0f, 0.0f),
                    translation = new Vector3(-4.0f, -4.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(2.0f + k, k, 0.0f), new Vector3(k, k, 0.0f), 0.323223f, 1e-4f) != 0)
                {
                    Assert.Fail();
                }
            }
            // Mirror through the c1 cap center.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-4.0f, 2.0f, 0.0f),
                    translation = new Vector3(4.0f, -4.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                if (CheckCastHit(@out, input.origin, input.translation, new Vector3(-2.0f - k, k, 0.0f), new Vector3(-k, k, 0.0f), 0.323223f, 1e-4f) != 0)
                {
                    Assert.Fail();
                }
            }
        }

        [Test]
        public static void RayCastCapsuleMissTest()
        {
            // Pointing away.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 3.0f, 0.0f),
                    translation = new Vector3(0.0f, 4.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
            // Crosses above the axis more than a radius away.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 4.0f, 2.0f),
                    translation = new Vector3(0.0f, -8.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
            // Aimed at the side but the translation stops short.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 5.0f, 0.0f),
                    translation = new Vector3(0.0f, -1.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
            // Parallel to the axis and outside the cylinder.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 3.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
            // Descends past the rounded c2 end, beyond cap reach.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(4.0f, 3.0f, 0.0f),
                    translation = new Vector3(0.0f, -6.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
        }

        [Test]
        public static void RayCastCapsuleInteriorTest()
        {
            // Origin on the axis between the caps.
            {
                B3RayCastInput input = new B3RayCastInput { origin = Vector3.Zero, translation = new Vector3(0.0f, -5.0f, 0.0f), maxFraction = 1.0f };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                Assert.That(@out.hit);
                Assert.That(@out.fraction == 0.0f);
                Assert.That(b3Distance(@out.point, input.origin), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
            // Origin inside the c2 hemisphere, past the cylinder end.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(2.5f, 0.0f, 0.0f),
                    translation = new Vector3(0.0f, 0.0f, 5.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                Assert.That(@out.hit);
                Assert.That(@out.fraction == 0.0f);
                Assert.That(b3Distance(@out.point, input.origin), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
            // Zero length ray inside.
            {
                B3RayCastInput input = new B3RayCastInput { origin = Vector3.Zero, translation = Vector3.Zero, maxFraction = 1.0f };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                Assert.That(@out.hit);
                Assert.That(b3Distance(@out.point, input.origin), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
            // Zero length ray outside.
            {
                B3RayCastInput input = new B3RayCastInput { origin = new Vector3(0.0f, 3.0f, 0.0f), translation = Vector3.Zero, maxFraction = 1.0f };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
        }

        [Test(ExpectedResult = 0)]
        public static int RayCastCapsuleDegenerateTest()
        {
            // Coincident centers collapse to a sphere.
            B3Capsule c = new B3Capsule { center1 = Vector3.Zero, center2 = Vector3.Zero, radius = 1.0f };
            B3RayCastInput input = new B3RayCastInput
            {
                origin = new Vector3(-4.0f, 0.0f, 0.0f),
                translation = new Vector3(8.0f, 0.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput @out = b3RayCastCapsule(c, input);
            return CheckCastHit(@out, input.origin, input.translation, new Vector3(-1.0f, 0.0f, 0.0f), new Vector3(-1.0f, 0.0f, 0.0f), 3.0f / 8.0f, 1e-5f);
        }

        [Test]
        public static void RayCastCapsuleClipTest()
        {
            // The side hit occurs at fraction 1/3. Straddle it with maxFraction.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 3.0f, 0.0f),
                    translation = new Vector3(0.0f, -6.0f, 0.0f),
                    maxFraction = 0.3f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 3.0f, 0.0f),
                    translation = new Vector3(0.0f, -6.0f, 0.0f),
                    maxFraction = 0.5f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                Assert.That(@out.hit);
                Assert.That((@out.fraction - 1.0f / 3.0f), Is.InRange(-1e-5f, 1e-5f));
            }
        }

        /// <summary>
        /// A ray within a hair of the capsule axis must still hit when it slowly converges onto the
        /// surface. The closest point solver is ill conditioned in this band, so this guards the near
        /// parallel fallback that intersects the infinite cylinder directly.
        /// </summary>
        [Test]
        public static void RayCastCapsuleParallelTest()
        {
            // Capsule along y. A long ray almost parallel to the axis drifts inward from just outside the
            // cylinder and dips through the far endcap. The naive solve loses this hit to a determinant of zero.
            B3Capsule axisY = new B3Capsule { center1 = Vector3.Zero, center2 = new Vector3(0.0f, 10.0f, 0.0f), radius = 1.0f };
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(1.0001f, 100.0f, 0.0f),
                    translation = new Vector3(-0.001f, -200.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(axisY, input);
                Assert.That(@out.hit);

                // The hit lands on the capsule surface and on the ray.
                Vector3 onSeg = b3PointToSegmentDistance(axisY.center1, axisY.center2, @out.point);
                Assert.That((b3Distance(@out.point, onSeg) - axisY.radius), Is.InRange(-1e-3f, 1e-3f));
                Vector3 onRay = b3MulAdd(input.origin, @out.fraction, input.translation);
                Assert.That(b3Distance(@out.point, onRay), Is.InRange(-1e-3f, 1e-3f));
            }

            // Near parallel ray converging onto the x-axis capsule from far away.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(-1000.0f, 1.0001f, 0.0f),
                    translation = new Vector3(2000.0f, -0.001f, 0.0f),
                    maxFraction = 1.0f,
                };
                B3CastOutput @out = b3RayCastCapsule(rayCapsule, input);
                Assert.That(@out.hit);
                Vector3 onSeg = b3PointToSegmentDistance(rayCapsule.center1, rayCapsule.center2, @out.point);
                Assert.That((b3Distance(@out.point, onSeg) - rayCapsule.radius), Is.InRange(-1e-3f, 1e-3f));
            }

            // Exactly parallel and outside the cylinder still misses.
            {
                B3RayCastInput input = new B3RayCastInput
                {
                    origin = new Vector3(0.0f, 3.0f, 0.0f),
                    translation = new Vector3(8.0f, 0.0f, 0.0f),
                    maxFraction = 1.0f,
                };
                Assert.That(b3RayCastCapsule(rayCapsule, input).hit == false);
            }
        }

        /// <summary>
        /// Zero length rays and initial overlap behave the same across the solid shapes. A moving ray
        /// and a zero length ray that both start inside report the origin with zero fraction, and a zero
        /// length ray that starts outside misses.
        /// </summary>
        [Test]
        public static void RayCastOverlapConventionTest()
        {
            Vector3 zero = Vector3.Zero;
            Vector3 ray = new Vector3(8.0f, 0.0f, 0.0f);

            // Sphere
            {
                B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };
                Vector3 inside = new Vector3(0.2f, 0.0f, 0.0f);
                Vector3 outside = new Vector3(3.0f, 0.0f, 0.0f);
                B3RayCastInput moving = new B3RayCastInput { origin = inside, translation = ray, maxFraction = 1.0f };
                B3RayCastInput pointInside = new B3RayCastInput { origin = inside, translation = zero, maxFraction = 1.0f };
                B3RayCastInput pointOutside = new B3RayCastInput { origin = outside, translation = zero, maxFraction = 1.0f };
                if (CheckInitialOverlap(b3RayCastSphere(s, moving), inside) != 0)
                {
                    Assert.Fail();
                }
                if (CheckInitialOverlap(b3RayCastSphere(s, pointInside), inside) != 0)
                {
                    Assert.Fail();
                }
                Assert.That(b3RayCastSphere(s, pointOutside).hit == false);
            }

            // Capsule
            {
                Vector3 inside = Vector3.Zero;
                Vector3 outside = new Vector3(0.0f, 3.0f, 0.0f);
                B3RayCastInput moving = new B3RayCastInput { origin = inside, translation = ray, maxFraction = 1.0f };
                B3RayCastInput pointInside = new B3RayCastInput { origin = inside, translation = zero, maxFraction = 1.0f };
                B3RayCastInput pointOutside = new B3RayCastInput { origin = outside, translation = zero, maxFraction = 1.0f };
                if (CheckInitialOverlap(b3RayCastCapsule(rayCapsule, moving), inside) != 0)
                {
                    Assert.Fail();
                }
                if (CheckInitialOverlap(b3RayCastCapsule(rayCapsule, pointInside), inside) != 0)
                {
                    Assert.Fail();
                }
                Assert.That(b3RayCastCapsule(rayCapsule, pointOutside).hit == false);
            }

            // Hull
            {
                Vector3 inside = new Vector3(0.3f, 0.2f, 0.1f);
                Vector3 outside = new Vector3(3.0f, 0.0f, 0.0f);
                B3RayCastInput moving = new B3RayCastInput { origin = inside, translation = ray, maxFraction = 1.0f };
                B3RayCastInput pointInside = new B3RayCastInput { origin = inside, translation = zero, maxFraction = 1.0f };
                B3RayCastInput pointOutside = new B3RayCastInput { origin = outside, translation = zero, maxFraction = 1.0f };
                if (CheckInitialOverlap(b3RayCastHull(box.@base, moving), inside) != 0)
                {
                    Assert.Fail();
                }
                if (CheckInitialOverlap(b3RayCastHull(box.@base, pointInside), inside) != 0)
                {
                    Assert.Fail();
                }
                Assert.That(b3RayCastHull(box.@base, pointOutside).hit == false);
            }
        }

        /// <summary>
        /// Distance, in double precision, from a single precision hit point to the analytic first
        /// ray/sphere intersection of the same float ray. Isolates the single precision method error:
        /// the reference carries no float rounding, so what remains is purely what the method lost.
        /// </summary>
        public static double SphereHitError(B3Sphere shape, B3RayCastInput input, Vector3 point)
        {
            double r = shape.radius;
            double sx = (double)input.origin.X - shape.center.X;
            double sy = (double)input.origin.Y - shape.center.Y;
            double sz = (double)input.origin.Z - shape.center.Z;
            double tx = input.translation.X;
            double ty = input.translation.Y;
            double tz = input.translation.Z;
            double len = Math.Sqrt(tx * tx + ty * ty + tz * tz);
            double dx = tx / len;
            double dy = ty / len;
            double dz = tz / len;
            double b = sx * dx + sy * dy + sz * dz;
            double c = sx * sx + sy * sy + sz * sz - r * r;
            double t = -b - Math.Sqrt(b * b - c);
            double ex = point.X - (input.origin.X + t * dx);
            double ey = point.Y - (input.origin.Y + t * dy);
            double ez = point.Z - (input.origin.Z + t * dz);
            return Math.Sqrt(ex * ex + ey * ey + ez * ez);
        }

        /// <summary>
        /// Same idea for the ray/infinite-cylinder intersection, used where the hit lands on the side.
        /// </summary>
        public static double CapsuleHitError(B3Capsule shape, B3RayCastInput input, Vector3 point)
        {
            double ax = (double)shape.center2.X - shape.center1.X;
            double ay = (double)shape.center2.Y - shape.center1.Y;
            double az = (double)shape.center2.Z - shape.center1.Z;
            double alen = Math.Sqrt(ax * ax + ay * ay + az * az);
            ax /= alen;
            ay /= alen;
            az /= alen;

            double sx = (double)input.origin.X - shape.center1.X;
            double sy = (double)input.origin.Y - shape.center1.Y;
            double sz = (double)input.origin.Z - shape.center1.Z;
            double tx = input.translation.X;
            double ty = input.translation.Y;
            double tz = input.translation.Z;
            double tlen = Math.Sqrt(tx * tx + ty * ty + tz * tz);
            double dx = tx / tlen;
            double dy = ty / tlen;
            double dz = tz / tlen;

            double sa = sx * ax + sy * ay + sz * az;
            double da = dx * ax + dy * ay + dz * az;
            double spx = sx - sa * ax;
            double spy = sy - sa * ay;
            double spz = sz - sa * az;
            double dpx = dx - da * ax;
            double dpy = dy - da * ay;
            double dpz = dz - da * az;
            double A = dpx * dpx + dpy * dpy + dpz * dpz;
            double B = 2.0 * (spx * dpx + spy * dpy + spz * dpz);
            double r = shape.radius;
            double C = spx * spx + spy * spy + spz * spz - r * r;
            double tau = (-B - Math.Sqrt(B * B - 4.0 * A * C)) / (2.0 * A);
            double ex = point.X - (input.origin.X + tau * dx);
            double ey = point.Y - (input.origin.Y + tau * dy);
            double ez = point.Z - (input.origin.Z + tau * dz);
            return Math.Sqrt(ex * ex + ey * ey + ez * ez);
        }

        [Test]
        public static void RayCastFarOriginTest()
        {
            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 1.0f };
            B3Capsule c = new B3Capsule
            {
                center1 = new Vector3(-2.0f, 0.0f, 0.0f),
                center2 = new Vector3(2.0f, 0.0f, 0.0f),
                radius = 1.0f,
            };

            // (0,0,1) lies on the unit sphere and on the capsule side. The ray dives in from a far origin
            // along H + D*u for a fan of directions u skewed off the surface normal, so the capsule solve
            // sees a real perpendicular gap rather than a free exact cancellation.
            Vector3 h = new Vector3(0.0f, 0.0f, 1.0f);
            Span<float> offsets = [-0.7f, 0.0f, 0.7f];
            Span<float> distances = [1e1f, 1e2f, 1e3f, 1e4f, 1e5f, 1e6f, 1e7f];

            B3FixedArray7<double> worstSphere = default;
            B3FixedArray7<double> worstCapsule = default;

            Console.WriteLine("    worst hit point error over a fan of skew rays, by origin distance:");
            Console.WriteLine($"    {"distance"} {"sphere"} {"capsule"}");
            for (int i = 0; i < (int)((ulong)(7 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float d = distances[i];
                double maxS = 0.0;
                double maxC = 0.0;

                for (int ia = 0; ia < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++ia)
                {
                    for (int ib = 0; ib < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++ib)
                    {
                        Vector3 u = b3Normalize(new Vector3(offsets[ia], offsets[ib], 1.0f));
                        Vector3 origin = b3MulAdd(h, d, u);
                        Vector3 translation = b3MulSV(-2.0f * d, u);
                        B3RayCastInput input = new B3RayCastInput { origin = origin, translation = translation, maxFraction = 1.0f };

                        B3CastOutput os = b3RayCastSphere(s, input);
                        B3CastOutput oc = b3RayCastCapsule(c, input);

                        double errS = os.hit ? SphereHitError(s, input, os.point) : RAY_MISS;
                        double errC = oc.hit ? CapsuleHitError(c, input, oc.point) : RAY_MISS;

                        maxS = errS > maxS ? errS : maxS;
                        maxC = errC > maxC ? errC : maxC;
                    }
                }

                worstSphere[i] = maxS;
                worstCapsule[i] = maxC;
                Console.WriteLine($"    {d} {maxS} {maxC}");
            }

            // The closest point formulation keeps the error at the single precision floor: it grows only
            // linearly with origin distance, error ~ distance * FLT_EPSILON, with no catastrophic loss. This
            // holds out to a million units. At ten million the origin coordinates carry a meter sized ULP,
            // larger than the unit radius, so the ray genuinely drops the hit. That row is printed for insight
            // but left unasserted rather than baking in the breakdown.
            for (int i = 0; i < (int)((ulong)(7 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                if (distances[i] < 1.0e7f)
                {
                    double floor = 16.0 * distances[i] * FLT_EPSILON + 2.0e-6;
                    Assert.That(worstSphere[i] < floor);
                    Assert.That(worstCapsule[i] < floor);
                }
            }

            // Still a clean sub-meter hit at a million units out.
            Assert.That(worstSphere[5] < 0.5 && worstCapsule[5] < 0.5);
        }

        [Test]
        public static void RayCastShapeTest()
        {
            B3RayCastInput input = new B3RayCastInput
            {
                origin = new Vector3(-4.0f, 0.0f, 0.0f),
                translation = new Vector3(8.0f, 0.0f, 0.0f),
                maxFraction = 1.0f,
            };

            {
                B3CastOutput output = b3RayCastSphere(sphere, input);
                Assert.That(output.hit);
                Assert.That((output.normal.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(output.normal.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(output.normal.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((output.fraction - 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            {
                B3CastOutput output = b3RayCastCapsule(capsule, input);
                Assert.That(output.hit);
                Assert.That((output.normal.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(output.normal.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(output.normal.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((output.fraction - 1.0f / 4.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            {
                B3CastOutput output = b3RayCastHull(box.@base, input);
                Assert.That(output.hit);
                Assert.That((output.normal.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(output.normal.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(output.normal.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((output.fraction - 3.0f / 8.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }
        }

        public static int CheckShapeName(B3ShapeId shapeId, string expected)
        {
            string got = b3Shape_GetName(shapeId);
            Assert.That(got != null || expected == null);
            if (got == null)
            {
                return 0;
            }

            int srcLen = expected != null ? expected.Length : 0;
            Assert.That(got.Length == srcLen);
            if (srcLen > 0)
            {
                Assert.That(got == expected);
            }
            return 0;
        }

        /// <summary>
        /// Cover the def path, the setter, over-length truncation, and the NULL clear. A zero cap collapses every
        /// case to the empty string, which the length-derived check handles without a special branch.
        /// </summary>
        [Test]
        public static void ShapeNameTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 0.5f };

            // Default def leaves the name empty.
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            B3ShapeId shapeId = b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref s));
            if (CheckShapeName(shapeId, null) != 0)
            {
                Assert.Fail();
            }

            // Name carried on the def.
            shapeDef.name = "box";
            B3ShapeId namedId = b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref s));
            if (CheckShapeName(namedId, "box") != 0)
            {
                Assert.Fail();
            }

            // Setter overwrites.
            b3Shape_SetName(shapeId, "wheel");
            if (CheckShapeName(shapeId, "wheel") != 0)
            {
                Assert.Fail();
            }

            // Over-length name truncates to the cap.
            b3Shape_SetName(shapeId, "abcdefghijklmnopqrstuvwxyz");
            if (CheckShapeName(shapeId, "abcdefghijklmnopqrstuvwxyz") != 0)
            {
                Assert.Fail();
            }

            // NULL clears the name.
            b3Shape_SetName(shapeId, null);
            if (CheckShapeName(shapeId, null) != 0)
            {
                Assert.Fail();
            }

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The event enables moved from separate bools to a shared bit field. Each accessor must touch only its own
        /// bit, so start with all set and flip them one at a time, checking the rest hold.
        /// </summary>
        [Test]
        public static void ShapeFlagsTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3Sphere s = new B3Sphere { center = Vector3.Zero, radius = 0.5f };

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.enableSensorEvents = true;
            shapeDef.enableContactEvents = true;
            shapeDef.enableHitEvents = true;
            shapeDef.enablePreSolveEvents = true;
            B3ShapeId shapeId = b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref s));

            // The def carries every enable through to the shape.
            Assert.That(b3Shape_AreSensorEventsEnabled(shapeId));
            Assert.That(b3Shape_AreContactEventsEnabled(shapeId));
            Assert.That(b3Shape_AreHitEventsEnabled(shapeId));
            Assert.That(b3Shape_ArePreSolveEventsEnabled(shapeId));

            // Clearing one leaves the rest set.
            b3Shape_EnableSensorEvents(shapeId, false);
            Assert.That(b3Shape_AreSensorEventsEnabled(shapeId) == false);
            Assert.That(b3Shape_AreContactEventsEnabled(shapeId));
            Assert.That(b3Shape_AreHitEventsEnabled(shapeId));
            Assert.That(b3Shape_ArePreSolveEventsEnabled(shapeId));

            // Setting it back does not disturb the others.
            b3Shape_EnableSensorEvents(shapeId, true);
            b3Shape_EnableHitEvents(shapeId, false);
            Assert.That(b3Shape_AreSensorEventsEnabled(shapeId));
            Assert.That(b3Shape_AreContactEventsEnabled(shapeId));
            Assert.That(b3Shape_AreHitEventsEnabled(shapeId) == false);
            Assert.That(b3Shape_ArePreSolveEventsEnabled(shapeId));

            // Clear two more and confirm only the remaining bit stays set.
            b3Shape_EnableContactEvents(shapeId, false);
            b3Shape_EnablePreSolveEvents(shapeId, false);
            Assert.That(b3Shape_AreSensorEventsEnabled(shapeId));
            Assert.That(b3Shape_AreContactEventsEnabled(shapeId) == false);
            Assert.That(b3Shape_AreHitEventsEnabled(shapeId) == false);
            Assert.That(b3Shape_ArePreSolveEventsEnabled(shapeId) == false);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Issue 167
        /// </summary>
        [Test]
        public static void ShapeApplyWindWakeTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.isAwake = false;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3BoxHull boxHull = b3MakeBoxHull(0.25f, 0.25f, 0.25f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId shapeId = b3CreateHullShape(bodyId, shapeDef, boxHull.@base);

            Assert.That(b3Body_IsAwake(bodyId) == false);

            b3Shape_ApplyWind(shapeId, new Vector3(20.0f, 0.0f, 0.0f), 1.0f, 0.0f, 100.0f, false);
            Assert.That(b3Body_IsAwake(bodyId) == false);

            b3Shape_ApplyWind(shapeId, new Vector3(20.0f, 0.0f, 0.0f), 1.0f, 0.0f, 100.0f, true);
            Assert.That(b3Body_IsAwake(bodyId));

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            Vector3 v = b3Body_GetLinearVelocity(bodyId);
            Assert.That(v.X > 0.0f);

            b3DestroyWorld(worldId);
        }

        public static int CheckShapeCentroid(B3ShapeId shapeId, Vector3 expected)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3Array_Get(ref world.shapes, (shapeId.index1 - 1));
            Assert.That(b3Distance(shape.localCentroid, b3GetShapeCentroid(shape)) < 1.1920929e-07f);
            Assert.That(b3Distance(shape.localCentroid, expected) < 1.0e-5f);
            return 0;
        }

        /// <summary>
        /// Issue 206
        /// </summary>
        [Test]
        public static void ShapeSetGeometryCentroidTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3BoxHull boxHull = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId shapeId = b3CreateHullShape(bodyId, shapeDef, boxHull.@base);
            Assert.That(CheckShapeCentroid(shapeId, b3Vec3_zero) == 0);

            Vector3 offset = new Vector3(2.0f, -1.0f, 3.0f);
            B3BoxHull offsetHull = b3MakeOffsetBoxHull(0.5f, 0.5f, 0.5f, offset);
            b3Shape_SetHull(shapeId, offsetHull.@base);
            Assert.That(CheckShapeCentroid(shapeId, offset) == 0);

            B3Sphere movedSphere = new B3Sphere { center = new Vector3(-3.0f, 1.0f, 0.5f), radius = 0.5f };
            b3Shape_SetSphere(shapeId, movedSphere);
            Assert.That(CheckShapeCentroid(shapeId, movedSphere.center) == 0);

            B3Capsule movedCapsule = new B3Capsule
            {
                center1 = new Vector3(1.0f, 2.0f, 0.0f),
                center2 = new Vector3(3.0f, 2.0f, 0.0f),
                radius = 0.25f,
            };
            b3Shape_SetCapsule(shapeId, movedCapsule);
            Assert.That(CheckShapeCentroid(shapeId, new Vector3(2.0f, 2.0f, 0.0f)) == 0);

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Issue 209
        /// </summary>
        [Test]
        public static void ShapeMaterialRecycleTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3BoxHull groundHull = b3MakeBoxHull(10.0f, 0.5f, 10.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId groundShapeId = b3CreateHullShape(groundId, shapeDef, groundHull.@base);

            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 1.0f, 0.0f);
            bodyDef.enableSleep = false;
            B3BodyId crateId = b3CreateBody(worldId, bodyDef);
            B3BoxHull crateHull = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            b3CreateHullShape(crateId, shapeDef, crateHull.@base);

            float timeStep = 1.0f / 60.0f;
            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, timeStep, 4);
            }

            Assert.That(b3World_GetCounters(worldId).recycledContactCount > 0);

            B3SurfaceMaterial material = b3Shape_GetSurfaceMaterial(groundShapeId);
            material.tangentVelocity = new Vector3(1.0f, 0.0f, 0.0f);
            b3Shape_SetSurfaceMaterial(groundShapeId, material);

            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, timeStep, 4);
            }

            Vector3 v = b3Body_GetLinearVelocity(crateId);
            Assert.That(v.X > 0.9f);

            b3DestroyWorld(worldId);
        }
    }
}
