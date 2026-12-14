// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class DistanceTest
    {
        [Test]
        public static void SegmentDistanceTest()
        {
            Vector3 p1 = new Vector3(-1.0f, -1.0f, 0.0f);
            Vector3 q1 = new Vector3(-1.0f, 1.0f, 0.0f);
            Vector3 p2 = new Vector3(2.0f, 0.0f, 0.0f);
            Vector3 q2 = new Vector3(1.0f, 0.0f, 0.0f);

            B3SegmentDistanceResult result = b3SegmentDistance(p1, q1, p2, q2);

            Assert.That((result.fraction1 - 0.5f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((result.fraction2 - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((result.point1.X + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(result.point1.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(result.point1.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((result.point2.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(result.point2.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(result.point2.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
        }

        [Test]
        public static void ShapeDistanceTest()
        {
            Span<Vector3> vas = [new Vector3(-1.0f, -1.0f, 0.0f), new Vector3(1.0f, -1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f), new Vector3(-1.0f, 1.0f, 0.0f)];

            Span<Vector3> vbs = [new Vector3(2.0f, -1.0f, 0.0f), new Vector3(2.0f, 1.0f, 0.0f)];

            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(vas, (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.transform = b3Transform_identity;
            input.useRadii = false;

            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);

            Assert.That((output.distance - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
        }

        [Test]
        public static void ShapeCastTest()
        {
            Span<Vector3> vas = [new Vector3(-1.0f, -1.0f, 0.0f), new Vector3(1.0f, -1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f), new Vector3(-1.0f, 1.0f, 0.0f)];

            Span<Vector3> vbs = [new Vector3(2.0f, -1.0f, 0.0f), new Vector3(2.0f, 1.0f, 0.0f)];

            B3ShapeCastPairInput input = default;
            input.proxyA = new B3ShapeProxy(vas, (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.transform = b3Transform_identity;
            input.translationB = new Vector3(-2.0f, 0.0f, 0.0f);
            input.maxFraction = 1.0f;
            input.canEncroach = false;

            B3CastOutput output = b3ShapeCast(input);

            Assert.That(output.hit);
            Assert.That((output.fraction - 0.5f), Is.InRange(-0.005f, 0.005f));
        }

        /// <summary>
        /// unit box with a segment resting 2mm from its +x face: inside the cast
        /// target distance, not overlapped
        /// </summary>
        public static B3ShapeCastPairInput EncroachCastInput(Vector3 translationB)
        {
            Span<Vector3> vas = [new Vector3(-1.0f, -1.0f, 0.0f), new Vector3(1.0f, -1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f), new Vector3(-1.0f, 1.0f, 0.0f)];
            Span<Vector3> vbs = [new Vector3(1.002f, -1.0f, 0.0f), new Vector3(1.002f, 1.0f, 0.0f)];

            B3ShapeCastPairInput input = default;
            input.proxyA = new B3ShapeProxy(vas, (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.transform = b3Transform_identity;
            input.translationB = translationB;
            input.maxFraction = 1.0f;
            input.canEncroach = true;
            return input;
        }

        [Test]
        public static void ShapeCastEncroachRecedeTest()
        {
            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(1.0f, 0.0f, 0.0f));
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit == false);
        }

        [Test]
        public static void ShapeCastEncroachSlideTest()
        {
            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(0.0f, 2.0f, 0.0f));
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit == false);
        }

        [Test]
        public static void ShapeCastEncroachClosingTest()
        {
            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(-1.0f, 0.0f, 0.0f));
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit);
            Assert.That(output.fraction, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((output.normal.X - 1.0f), Is.InRange(-0.001f, 0.001f));
        }

        [Test]
        public static void ShapeCastEncroachGradedTest()
        {
            // 5mm gap: closing consumes the gap down to the retained rest separation
            Span<Vector3> vbs = [new Vector3(1.005f, -1.0f, 0.0f), new Vector3(1.005f, 1.0f, 0.0f)];

            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(-1.0f, 0.0f, 0.0f));
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit);
            Assert.That((output.fraction - 0.0025f), Is.InRange(-0.0005f, 0.0005f));
            Assert.That((output.normal.X - 1.0f), Is.InRange(-0.001f, 0.001f));
        }

        [Test]
        public static void ShapeCastEncroachMaxFractionTest()
        {
            // 5mm gap closes at fraction 0.0025
            Span<Vector3> vbs = [new Vector3(1.005f, -1.0f, 0.0f), new Vector3(1.005f, 1.0f, 0.0f)];

            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(-1.0f, 0.0f, 0.0f));
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.maxFraction = 0.002f;
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit == false);

            input.maxFraction = 0.003f;
            output = b3ShapeCast(input);
            Assert.That(output.hit);
            Assert.That((output.fraction - 0.0025f), Is.InRange(-0.0005f, 0.0005f));
        }

        [Test]
        public static void ShapeCastEncroachGrazeTest()
        {
            // mostly tangential slide with a slight closing component: free
            Span<Vector3> vbs = [new Vector3(1.005f, -1.0f, 0.0f), new Vector3(1.005f, 1.0f, 0.0f)];

            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(-0.001f, 2.0f, 0.0f));
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit == false);
        }

        [Test]
        public static void ShapeCastStartTouchingDefaultTest()
        {
            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(1.0f, 0.0f, 0.0f));
            input.canEncroach = false;
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit);
        }

        [Test]
        public static void ShapeCastEncroachOverlapTest()
        {
            Span<Vector3> vcs = [new Vector3(0.5f, -1.0f, 0.0f), new Vector3(0.5f, 1.0f, 0.0f)];

            B3ShapeCastPairInput input = EncroachCastInput(new Vector3(1.0f, 0.0f, 0.0f));
            input.proxyB = new B3ShapeProxy(vcs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            B3CastOutput output = b3ShapeCast(input);
            Assert.That(output.hit);
        }

        [Test]
        public static void TimeOfImpactTest()
        {
            Span<Vector3> vas = [new Vector3(-1.0f, -1.0f, 0.0f), new Vector3(1.0f, -1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f), new Vector3(-1.0f, 1.0f, 0.0f)];

            Span<Vector3> vbs = [new Vector3(2.0f, -1.0f, 0.0f), new Vector3(2.0f, 1.0f, 0.0f)];

            B3TOIInput input = default;
            input.proxyA = new B3ShapeProxy(vas, (int)((ulong)(4 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.proxyB = new B3ShapeProxy(vbs, (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()), 0.0f);
            input.sweepA = new B3Sweep
            {
                localCenter = b3Vec3_zero,
                c1 = b3Vec3_zero,
                c2 = b3Vec3_zero,
                q1 = b3Quat_identity,
                q2 = b3Quat_identity,
            };
            input.sweepB = new B3Sweep
            {
                localCenter = b3Vec3_zero,
                c1 = b3Vec3_zero,
                c2 = new Vector3(-2.0f, 0.0f, 0.0f),
                q1 = b3Quat_identity,
                q2 = b3Quat_identity,
            };
            input.maxFraction = 1.0f;

            B3TOIOutput output = b3TimeOfImpact(input);

            Assert.That(output.state == B3TOIState.b3_toiStateHit);
            Assert.That((output.fraction - 0.5f), Is.InRange(-0.005f, 0.005f));
        }
    }
}
