// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.Shared.Utils;
using static Box3D.NET.Test.BodyQueryTest;
using static Box3D.NET.Test.BroadPhaseTest;
using static Box3D.NET.Test.DynamicTreeTest;
using static Box3D.NET.Test.IdTest;
using static Box3D.NET.Test.MeshTest;
using static Box3D.NET.Test.RestitutionTest;
using static Box3D.NET.Test.TableTest;

namespace Box3D.NET.Test
{
    public class MathTest
    {
        public const float ATAN_TOL = 0.00004f;

        [Test]
        public static void Run()
        {
            for (float t = -10.0f; t < 10.0f; t += 0.01f)
            {
                float angle = B3_PI * t;
                B3CosSin cs = b3ComputeCosSin(angle);
                float c = MathF.Cos(angle);
                float s = MathF.Sin(angle);

                // The cosine and sine approximations are accurate to about 0.1 degrees (0.002 radians)
                // printf( "%g %g\n", r.c - c, r.s - s );
                Assert.That((cs.cosine - c), Is.InRange(-0.002f, 0.002f));
                Assert.That((cs.sine - s), Is.InRange(-0.002f, 0.002f));

                float xn = b3UnwindAngle(angle);
                float a = b3Atan2(s, c);
                Assert.That(b3IsValidFloat(a));

                float diff = b3AbsFloat(a - xn);

                // The two results can be off by 360 degrees (-pi and pi)
                if (diff > B3_PI)
                {
                    diff -= 2.0f * B3_PI;
                }

                // The approximate atan2 is quite accurate
                Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
            }

            for (float y = -1.0f; y <= 1.0f; y += 0.01f)
            {
                for (float x = -1.0f; x <= 1.0f; x += 0.01f)
                {
                    float a1 = b3Atan2(y, x);
                    float a2 = MathF.Atan2(y, x);
                    float diff = b3AbsFloat(a1 - a2);
                    Assert.That(b3IsValidFloat(a1));
                    Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
                }
            }

            {
                float a1 = b3Atan2(1.0f, 0.0f);
                float a2 = MathF.Atan2(1.0f, 0.0f);
                float diff = b3AbsFloat(a1 - a2);
                Assert.That(b3IsValidFloat(a1));
                Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
            }

            {
                float a1 = b3Atan2(-1.0f, 0.0f);
                float a2 = MathF.Atan2(-1.0f, 0.0f);
                float diff = b3AbsFloat(a1 - a2);
                Assert.That(b3IsValidFloat(a1));
                Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
            }

            {
                float a1 = b3Atan2(0.0f, 1.0f);
                float a2 = MathF.Atan2(0.0f, 1.0f);
                float diff = b3AbsFloat(a1 - a2);
                Assert.That(b3IsValidFloat(a1));
                Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
            }

            {
                float a1 = b3Atan2(0.0f, -1.0f);
                float a2 = MathF.Atan2(0.0f, -1.0f);
                float diff = b3AbsFloat(a1 - a2);
                Assert.That(b3IsValidFloat(a1));
                Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
            }

            {
                float a1 = b3Atan2(0.0f, 0.0f);
                float a2 = MathF.Atan2(0.0f, 0.0f);
                float diff = b3AbsFloat(a1 - a2);
                Assert.That(b3IsValidFloat(a1));
                Assert.That(diff, Is.InRange(-ATAN_TOL, ATAN_TOL));
            }

            Vector3 zero = default;
            Vector3 one = new Vector3(1.0f, 1.0f, 1.0f);
            Vector3 two = new Vector3(2.0f, 2.0f, 2.0f);

            Vector3 v = b3Add(one, two);
            Assert.That(v.X == 3.0f && v.Y == 3.0f);

            v = b3Sub(zero, two);
            Assert.That(v.X == -2.0f && v.Y == -2.0f);

            v = b3Add(two, two);
            Assert.That(v.X != 5.0f && v.Y != 5.0f);

            Vector3 axis = b3Normalize(new Vector3(-0.75f, 0.5f, 1.0f));
            B3Transform transform1 = new B3Transform { p = new Vector3(-2.0f, 3.0f, 0.0f), q = b3Quat_identity };
            B3Transform transform2 = new B3Transform { p = new Vector3(1.0f, 0.0f, 0.0f), q = b3MakeQuatFromAxisAngle(axis, B3_PI) };

            B3Transform transform = b3MulTransforms(transform2, transform1);

            v = b3TransformPoint(transform2, b3TransformPoint(transform1, two));

            Vector3 u = b3TransformPoint(transform, two);

            Assert.That((u.X - v.X), Is.InRange(-(10.0f * 1.1920929e-07f), (10.0f * 1.1920929e-07f)));
            Assert.That((u.Y - v.Y), Is.InRange(-(10.0f * 1.1920929e-07f), (10.0f * 1.1920929e-07f)));

            v = b3TransformPoint(transform1, two);
            v = b3InvTransformPoint(transform1, v);

            Assert.That((v.X - two.X), Is.InRange(-(8.0f * 1.1920929e-07f), (8.0f * 1.1920929e-07f)));
            Assert.That((v.Y - two.Y), Is.InRange(-(8.0f * 1.1920929e-07f), (8.0f * 1.1920929e-07f)));

            B3Transform relTransform = b3InvMulTransforms(transform1, transform2);
            v = b3InvTransformPoint(transform1, b3TransformPoint(transform2, two));
            u = b3TransformPoint(relTransform, two);
            Assert.That((u.X - v.X), Is.InRange(-(10.0f * 1.1920929e-07f), (10.0f * 1.1920929e-07f)));
            Assert.That((u.Y - v.Y), Is.InRange(-(10.0f * 1.1920929e-07f), (10.0f * 1.1920929e-07f)));

            {
                axis = new Vector3(0.0f, 0.0f, 1.0f);
                B3Quat q12 = b3MakeQuatFromAxisAngle(axis, -0.5f * B3_PI);
                B3Quat q22 = b3ComputeQuatBetweenUnitVectors(new Vector3(1.0f, 0.0f, 0.0f), new Vector3(0.0f, -1.0f, 0.0f));

                Assert.That((q12.v.X - q22.v.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((q12.v.Y - q22.v.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((q12.v.Z - q22.v.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((q12.s - q22.s), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                B3Quat q3 = b3NormalizeQuat(new B3Quat { v = new Vector3(1.0f, -2.0f, 3.0f), s = 4.0f });
                B3Quat q4 = b3InvMulQuat(q3, q12);
                B3Quat q5 = b3MulQuat(q3, q4);
                Assert.That((q12.v.X - q5.v.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((q12.v.Y - q5.v.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((q12.v.Z - q5.v.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((q12.s - q5.s), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                B3Quat q6 = b3ComputeQuatBetweenUnitVectors(new Vector3(0.0f, 1.0f, 0.0f), new Vector3(0.0f, -1.0f, 0.0f));
                Assert.That(q6.s, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            v = b3Normalize(new Vector3(0.2f, -0.5f, 3.0f));
            for (float z = -1.0f; z <= 1.0f; z += 0.02f)
            {
                for (float y = -1.0f; y <= 1.0f; y += 0.02f)
                {
                    for (float x = -1.0f; x <= 1.0f; x += 0.02f)
                    {
                        if (x == 0.0f && y == 0.0f && z == 0.0f)
                        {
                            continue;
                        }

                        u = b3Normalize(new Vector3(x, y, z));

                        B3Quat r = b3ComputeQuatBetweenUnitVectors(v, u);
                        Assert.That(b3IsValidQuat(r));

                        Vector3 w = b3RotateVector(r, v);

                        Assert.That((b3Dot(r.v, b3Cross(u, w)) - b3ScalarTripleProduct(r.v, u, w)), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                        // The quaternion between vectors can have lots of round off error at large angles.
                        Assert.That((w.X - u.X), Is.InRange(-0.001f, 0.001f));
                        Assert.That((w.Y - u.Y), Is.InRange(-0.001f, 0.001f));
                        Assert.That((w.Z - u.Z), Is.InRange(-0.001f, 0.001f));

                        // Twist angle testing
                        float twist = r.s < 0.0f ? b3Atan2(-r.v.Z, -r.s) : b3Atan2(r.v.Z, r.s);
                        twist *= 2.0f;
                        Assert.That(-B3_PI <= twist && twist <= B3_PI);
                    }
                }
            }

            {
                // More twist angle testing
                B3Quat q = new B3Quat { v = new Vector3(-0.0558656752f, -0.188799798f, 0.00689807534f), s = -0.980401039f };
                float twist = q.s < 0.0f ? b3Atan2(-q.v.Z, -q.s) : b3Atan2(q.v.Z, q.s);
                twist *= 2.0f;
                Assert.That(-B3_PI <= twist && twist <= B3_PI);
            }

            {
                B3Matrix3 m = new B3Matrix3
                {
                    cx = new Vector3(3.0f, 1.0f, -1.0f),
                    cy = new Vector3(-1.0f, 3.0f, 1.0f),
                    cz = new Vector3(1.0f, -1.0f, 3.0f),
                };
                B3Matrix3 invM = b3InvertMatrix(m);
                B3Matrix3 a = b3MulMM(m, invM);
                Assert.That((a.cx.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cx.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cx.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cy.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((a.cy.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cy.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cz.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cz.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((a.cz.Z - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                v = new Vector3(1.0f, -2.0f, 3.0f);
                u = b3MulMV(invM, b3MulMV(m, v));
                Assert.That((v.X - u.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((v.Y - u.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((v.Z - u.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                Vector3 w = b3MulMV(invM, v);
                u = b3Solve3(m, v);
                Assert.That((w.X - u.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((w.Y - u.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((w.Z - u.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            }

            {
                B3Matrix2 m = new B3Matrix2 { cx = new Vector2(3.0f, 1.0f), cy = new Vector2(-1.0f, 3.0f) };
                B3Matrix2 invM = b3Invert2(m);
                B3Matrix2 a = b3MulMM2(m, invM);
                Assert.That((a.cx.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cx.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That(a.cy.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((a.cy.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                Vector2 v2 = new Vector2(1.0f, -2.0f);
                Vector2 u2 = b3MulMV2(invM, b3MulMV2(m, v2));
                Assert.That((v2.X - u2.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((v2.Y - u2.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                Vector2 w = b3MulMV2(invM, v2);
                u2 = b3Solve2(m, v2);
                Assert.That((w.X - u2.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
                Assert.That((w.Y - u2.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

                w = b3MulMV2(m, u2);
                Assert.That((w.X - v2.X), Is.InRange(-(10.0f * 1.1920929e-07f), (10.0f * 1.1920929e-07f)));
                Assert.That((w.Y - v2.Y), Is.InRange(-(10.0f * 1.1920929e-07f), (10.0f * 1.1920929e-07f)));
            }

            for (int i = 0; i < 100; ++i)
            {
                float a = RandomFloat();
                double b = a;
                float c = (float)b;
                Assert.That(c == a);
            }

            B3Quat q1 = b3Quat_identity;
            B3Quat q2 = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI);
            int n = 100;
            for (int i = 0; i <= n; ++i)
            {
                float alpha = (float)i / n;
                B3Quat q = b3NLerp(q1, q2, alpha);
                float angle = b3GetTwistAngle(q);
                Assert.That((alpha * 0.5f * B3_PI - angle), Is.InRange(-(1.0f * B3_DEG_TO_RAD), (1.0f * B3_DEG_TO_RAD)));
                //printf( "angle = [%g %g %g]\n", alpha, alpha * 0.5f * B3_PI, angle );
            }

            {
                Vector3 normal = new Vector3(0.504055440f, 0.621548057f, 0.599671543f);
                Vector3 perp = b3ArbitraryPerp(normal);
                Assert.That(b3Dot(normal, perp), Is.InRange(-(2.0f * 1.1920929e-07f), (2.0f * 1.1920929e-07f)));
            }

            {
                // World position boundary helpers. The query agrees with the built type sizes.
                Assert.That(b3IsDoublePrecision() == (ulong)Unsafe.SizeOf<B3Pos>() > (ulong)Unsafe.SizeOf<Vector3>());

                // Deltas and offsets round trip exactly for representable inputs in both modes.
                Vector3 a = new Vector3(3.0f, -5.0f, 2.0f);
                Vector3 b = new Vector3(1.0f, 4.0f, -6.0f);
                B3Pos pa = b3ToPos(a);
                B3Pos pb = b3ToPos(b);

                Vector3 d = b3SubPos(pa, pb);
                Vector3 sub = b3Sub(a, b);
                Assert.That(d.X == sub.X && d.Y == sub.Y && d.Z == sub.Z);

                Vector3 back = b3SubPos(b3OffsetPos(pb, sub), pa);
                Assert.That(back.X == 0.0f && back.Y == 0.0f && back.Z == 0.0f);

                Vector3 r = b3ToVec3(pa);
                Assert.That(r.X == a.X && r.Y == a.Y && r.Z == a.Z);

                Assert.That(b3IsValidPosition(pa));

                // World transform relative ops match the pure float transform ops. Float mode is
                // bit identical, double mode keeps the relative result in float.
                Vector3 axis2 = b3Normalize(new Vector3(0.3f, -0.7f, 0.5f));
                B3Transform tA = new B3Transform { p = a, q = b3MakeQuatFromAxisAngle(axis2, 0.4f) };
                B3Transform tB = new B3Transform { p = b, q = b3MakeQuatFromAxisAngle(axis2, -1.1f) };
                B3WorldTransform wA = b3MakeWorldTransform(tA);
                B3WorldTransform wB = b3MakeWorldTransform(tB);
                Assert.That(b3IsValidWorldTransform(wA));

                B3Transform relRef = b3InvMulTransforms(tA, tB);
                B3Transform rel = b3InvMulWorldTransforms(wA, wB);
                Assert.That((rel.p.X - relRef.p.X), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((rel.p.Y - relRef.p.Y), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((rel.p.Z - relRef.p.Z), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((rel.q.s - relRef.q.s), Is.InRange(-1.0e-5f, 1.0e-5f));

                // Local point to world and back.
                Vector3 local = new Vector3(0.5f, -0.25f, 1.5f);
                Vector3 back2 = b3InvTransformWorldPoint(wA, b3TransformWorldPoint(wA, local));
                Assert.That((back2.X - local.X), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((back2.Y - local.Y), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((back2.Z - local.Z), Is.InRange(-1.0e-5f, 1.0e-5f));

                // Compose with a local transform, then strip it back off.
                B3Transform relAB = b3InvMulWorldTransforms(wA, b3MulWorldTransforms(wA, tB));
                Assert.That((relAB.p.X - tB.p.X), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((relAB.p.Y - tB.p.Y), Is.InRange(-1.0e-5f, 1.0e-5f));
                Assert.That((relAB.p.Z - tB.p.Z), Is.InRange(-1.0e-5f, 1.0e-5f));
            }

            // Far from the origin the double layer keeps the relative result accurate where pure
            // float would quantize. Two poses one meter apart at x = 1e8.

            {
                // A float pointer only promises 4 byte alignment, so the load must not assume 8. Issue #203.
                Span<float> buffer = [0.0f, 1.0f, 2.0f, 3.0f, 4.0f, 5.0f, 6.0f, 7.0f];
                for (int offset = 0; offset < 4; ++offset)
                {
                    ReadOnlySpan<float> src = buffer[offset..];
                    Vector128<float> v3 = b3LoadV(in src[0]);
                    Assert.That(b3GetXV(v3) == src[0]);
                    Assert.That(b3GetYV(v3) == src[1]);
                    Assert.That(b3GetZV(v3) == src[2]);
                }
            }
        }
    }
}
