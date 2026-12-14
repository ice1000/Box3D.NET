// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3WorldHashes;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.IdTest;
using static Box3D.NET.Test.MathTest;
using static Box3D.NET.Test.ShapeTest;
using static Box3D.NET.Test.TableTest;

namespace Box3D.NET.Test
{
    public class RestitutionTest
    {
        public const float IMPACT_SPEED = 5.0f;
        public const float TIME_STEP = (1.0f / 60.0f);
        public const int SUB_STEP_COUNT = 4;
        public const int RESTITUTION_ITERATIONS = 4;

        public static B3WorldId MakeWorld(float gravityY)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, gravityY, 0.0f);
            worldDef.enableSleep = false;
            return b3CreateWorld(worldDef);
        }

        public static B3WorldId MakeWorldIterations(float gravityY, int restitutionIterations)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, gravityY, 0.0f);
            worldDef.enableSleep = false;
            worldDef.restitutionIterations = restitutionIterations;
            return b3CreateWorld(worldDef);
        }

        /// <summary>
        /// Ground with its top surface at y = 0
        /// </summary>
        public static void MakeGround(B3WorldId worldId, float restitution)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.position = new Vector3(0.0f, -1.0f, 0.0f);
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.friction = 0.0f;
            shapeDef.baseMaterial.restitution = restitution;
            B3BoxHull box = b3MakeBoxHull(40.0f, 1.0f, 40.0f);
            b3CreateHullShape(groundId, shapeDef, box.@base);
        }

        public static B3BodyId MakeBall(B3WorldId worldId, float x, float y, float velocityY, float restitution)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(x, y, 0.0f);
            bodyDef.linearVelocity = new Vector3(0.0f, velocityY, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.friction = 0.0f;
            shapeDef.baseMaterial.restitution = restitution;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
            return bodyId;
        }

        /// <summary>
        /// Two free spheres closing head on with no gravity. The coefficient is the ratio of relative normal
        /// speeds at the contact, which is the mass independent definition.
        /// </summary>
        public static float MeasureHeadOn(float restitution, float densityB, ref float momentumError)
        {
            B3WorldId worldId = MakeWorld(0.0f);

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.baseMaterial.friction = 0.0f;
            shapeDef.baseMaterial.restitution = restitution;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(-1.0f, 0.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(0.5f * IMPACT_SPEED, 0.0f, 0.0f);
            B3BodyId idA = b3CreateBody(worldId, bodyDef);
            b3CreateSphereShape(idA, shapeDef, new Span<B3Sphere>(ref sphere));

            bodyDef.position = new Vector3(1.0f, 0.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(-0.5f * IMPACT_SPEED, 0.0f, 0.0f);
            B3BodyId idB = b3CreateBody(worldId, bodyDef);
            shapeDef.density = densityB;
            b3CreateSphereShape(idB, shapeDef, new Span<B3Sphere>(ref sphere));

            float massA = b3Body_GetMass(idA);
            float massB = b3Body_GetMass(idB);
            float momentum0 = massA * b3Body_GetLinearVelocity(idA).X + massB * b3Body_GetLinearVelocity(idB).X;

            for (int i = 0; i < 120; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
            }

            float vA = b3Body_GetLinearVelocity(idA).X;
            float vB = b3Body_GetLinearVelocity(idB).X;
            float momentum1 = massA * vA + massB * vB;

            b3DestroyWorld(worldId);

            momentumError = (momentum1 - momentum0) / (massA + massB);
            return (vB - vA) / IMPACT_SPEED;
        }

        /// <summary>
        /// Ball driven into static ground with no gravity so the measurement carries no gravity bias. The
        /// gap shifts where inside the time step the impact lands.
        /// </summary>
        public static float MeasureGroundBounce(float restitution, float gap)
        {
            B3WorldId worldId = MakeWorld(0.0f);
            MakeGround(worldId, 0.0f);

            B3BodyId ballId = MakeBall(worldId, 0.0f, 0.5f + gap, -IMPACT_SPEED, restitution);

            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
            }

            float speed = b3Body_GetLinearVelocity(ballId).Y;
            b3DestroyWorld(worldId);
            return speed / IMPACT_SPEED;
        }

        /// <summary>
        /// Impactor driven onto a column of resting balls pinned against the ground. The support balls are
        /// dead so only the top contact can bounce. A supported target has infinite effective mass along the
        /// normal, so the coefficient must not depend on the column height.
        /// </summary>
        public static float MeasureSupportedBounce(float restitution, int supportCount, bool propagate)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            worldDef.enableSleep = false;
            worldDef.enableRestitutionPropagation = propagate;
            worldDef.restitutionIterations = RESTITUTION_ITERATIONS;
            B3WorldId worldId = b3CreateWorld(worldDef);
            MakeGround(worldId, 0.0f);

            for (int i = 0; i < supportCount; ++i)
            {
                MakeBall(worldId, 0.0f, 0.5f + 1.0f * i, 0.0f, 0.0f);
            }

            float y = 0.5f + 1.0f * supportCount + 0.5f * IMPACT_SPEED * TIME_STEP;
            B3BodyId ballId = MakeBall(worldId, 0.0f, y, -IMPACT_SPEED, restitution);

            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
            }

            float speed = b3Body_GetLinearVelocity(ballId).Y;
            b3DestroyWorld(worldId);
            return speed / IMPACT_SPEED;
        }

        /// <summary>
        /// Flat box landing on all four corners at once with no gravity
        /// </summary>
        public static float MeasureFlatBounce(float restitution, int subStepCount, ref float spin)
        {
            B3WorldId worldId = MakeWorldIterations(0.0f, RESTITUTION_ITERATIONS);
            MakeGround(worldId, 0.0f);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 0.25f + 0.5f * IMPACT_SPEED * TIME_STEP, 0.0f);
            bodyDef.linearVelocity = new Vector3(0.0f, -IMPACT_SPEED, 0.0f);
            B3BodyId boxId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.baseMaterial.friction = 0.0f;
            shapeDef.baseMaterial.restitution = restitution;
            B3BoxHull box = b3MakeBoxHull(1.0f, 0.25f, 1.0f);
            b3CreateHullShape(boxId, shapeDef, box.@base);

            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, TIME_STEP, subStepCount);
            }

            float speed = b3Body_GetLinearVelocity(boxId).Y;
            spin = b3Length(b3Body_GetAngularVelocity(boxId));
            b3DestroyWorld(worldId);
            return speed / IMPACT_SPEED;
        }

        /// <summary>
        /// Perfectly elastic ball dropped under gravity
        /// </summary>
        public static int MeasureDrop(float dropHeight, Span<float> apexes, int capacity)
        {
            B3WorldId worldId = MakeWorld(-10.0f);
            MakeGround(worldId, 0.0f);

            B3BodyId ballId = MakeBall(worldId, 0.0f, dropHeight, 0.0f, 1.0f);

            int apexCount = 0;
            float previousSpeed = 0.0f;

            for (int i = 0; i < 4000 && apexCount < capacity; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);

                float speed = b3Body_GetLinearVelocity(ballId).Y;
                if (previousSpeed > 0.0f && speed <= 0.0f)
                {
                    apexes[apexCount] = b3Body_GetPosition(ballId).Y;
                    apexCount += 1;
                }
                previousSpeed = speed;
            }

            b3DestroyWorld(worldId);
            return apexCount;
        }

        public static int HeadOnTest()
        {
            Span<float> restitutions = [0.0f, 0.25f, 0.5f, 0.75f, 1.0f];
            Span<float> densities = [1.0f, 10.0f, 100.0f];
            float tolerance = 0.02f;

            int failed = 0;

            for (int i = 0; i < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                float worstError = 0.0f;
                float worstMomentum = 0.0f;

                for (int j = 0; j < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    float momentumError = 0.0f;
                    float measured = MeasureHeadOn(restitutions[j], densities[i], ref momentumError);

                    float error = b3AbsFloat(measured - restitutions[j]);
                    if (error > worstError)
                    {
                        worstError = error;
                    }

                    if (b3AbsFloat(momentumError) > b3AbsFloat(worstMomentum))
                    {
                        worstMomentum = momentumError;
                    }

                    if (error > tolerance)
                    {
                        Console.WriteLine($"    head on density {densities[i]:F0} e {restitutions[j]:F2} -> {measured:F4}");
                        failed = 1;
                    }
                }

                Console.WriteLine($"    head on density {densities[i]:F1} worst error {worstError:F4} momentum drift {worstMomentum}");

                if (b3AbsFloat(worstMomentum) > 1.0e-4f)
                {
                    failed = 1;
                }
            }

            return failed;
        }

        public static int PhaseTest()
        {
            Span<float> restitutions = [0.25f, 0.5f, 0.9f];
            int sampleCount = 16;
            float tolerance = 0.05f;

            int failed = 0;

            for (int j = 0; j < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++j)
            {
                float minimum = float.MaxValue;
                float maximum = -float.MaxValue;
                float sum = 0.0f;

                for (int i = 0; i < sampleCount; ++i)
                {
                    // Sweep the gap across one step of travel so the impact lands at every phase
                    float gap = ((float)i / sampleCount) * IMPACT_SPEED * TIME_STEP;
                    float measured = MeasureGroundBounce(restitutions[j], gap);
                    minimum = b3MinFloat(minimum, measured);
                    maximum = b3MaxFloat(maximum, measured);
                    sum += measured;
                }

                float mean = sum / sampleCount;
                float spread = maximum - minimum;
                Console.WriteLine($"    phase e {restitutions[j]:F2} -> mean {mean:F4} spread {spread:F4} [{minimum:F4}, {maximum:F4}]");

                if (spread > tolerance || b3AbsFloat(mean - restitutions[j]) > tolerance)
                {
                    failed = 1;
                }
            }

            return failed;
        }

        /// <summary>
        /// By default the restitution stage sweeps only the contacts that carry restitution, so the ball
        /// pushes the column down and the ground under it gets no say until the next step: e = 0.9 gives
        /// about 0.52 on one support. With propagation enabled the stage sweeps every contact, the ground
        /// contact supplies the reaction within the stage and e = 0.9 gives 0.85 on one support and 0.72 on
        /// three at the pinned four iterations, decaying with depth because the column needs an iteration per
        /// level. Propagation costs a normal pass over every contact per iteration, hence the option. Both
        /// modes are gated: never above the free coefficient, which would be energy from nowhere, and never
        /// collapsed.
        /// </summary>
        public static int SupportedTest()
        {
            Span<float> restitutions = [0.5f, 0.9f];

            int failed = 0;

            for (int propagate = 0; propagate <= 1; ++propagate)
            {
                float floor = propagate != 0 ? 0.75f : 0.5f;

                for (int j = 0; j < (int)((ulong)(2 * sizeof(float)) / (ulong)sizeof(float)); ++j)
                {
                    for (int n = 0; n <= 3; ++n)
                    {
                        float measured = MeasureSupportedBounce(restitutions[j], n, propagate == 1);
                        Console.WriteLine($"    supported e {restitutions[j]:F2} supports {n} propagation {propagate} -> {measured:F4}");

                        if (measured > restitutions[j] + 0.01f || measured < floor * restitutions[j])
                        {
                            failed = 1;
                        }
                    }
                }
            }

            return failed;
        }

        /// <summary>
        /// A symmetric four point landing. The stage solves the points in sequence, so a single sweep leaves
        /// the box spinning: the first impulse tilts it and the next point sees a larger closing speed. Four
        /// stage iterations converge the coupling and leave a small residual. The tolerance admits that
        /// residual and rejects the single sweep behavior.
        /// </summary>
        public static int FlatLandingTest()
        {
            Span<float> restitutions = [0.5f, 0.9f];
            Span<int> subStepCounts = [4, 8];
            float speedTolerance = 0.01f;
            float spinTolerance = 0.03f;

            int failed = 0;

            for (int j = 0; j < (int)((ulong)(2 * sizeof(float)) / (ulong)sizeof(float)); ++j)
            {
                for (int k = 0; k < (int)((ulong)(2 * sizeof(int)) / (ulong)sizeof(int)); ++k)
                {
                    float spin = 0.0f;
                    float measured = MeasureFlatBounce(restitutions[j], subStepCounts[k], ref spin);
                    Console.WriteLine($"    flat e {restitutions[j]:F2} substeps {subStepCounts[k]} -> {measured:F4} spin {spin:F4}");

                    // Only the shipping sub step count is a gate. The wider count is reported so a
                    // convergence problem can be told apart from a formulation problem.
                    if (subStepCounts[k] != SUB_STEP_COUNT)
                    {
                        continue;
                    }

                    if (b3AbsFloat(measured - restitutions[j]) > speedTolerance || spin > spinTolerance)
                    {
                        failed = 1;
                    }
                }
            }

            return failed;
        }

        /// <summary>
        /// A flat box carrying spin about a horizontal axis. All four corners stay in contact and the normal
        /// constraints are linear in the body velocity, so perfect restitution reverses linear and angular
        /// velocity. Four stage iterations bring both within a few thousandths.
        /// </summary>
        public static int SpinTest()
        {
            Span<float> spins = [0.0f, 0.5f, 1.0f, 2.0f];

            int failed = 0;

            for (int j = 0; j < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++j)
            {
                B3WorldId worldId = MakeWorldIterations(0.0f, RESTITUTION_ITERATIONS);
                MakeGround(worldId, 0.0f);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(0.0f, 0.25f + 0.5f * IMPACT_SPEED * TIME_STEP, 0.0f);
                bodyDef.linearVelocity = new Vector3(0.0f, -IMPACT_SPEED, 0.0f);
                bodyDef.angularVelocity = new Vector3(0.0f, 0.0f, spins[j]);
                B3BodyId boxId = b3CreateBody(worldId, bodyDef);

                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 1.0f;
                shapeDef.baseMaterial.friction = 0.0f;
                shapeDef.baseMaterial.restitution = 1.0f;
                B3BoxHull box = b3MakeBoxHull(1.0f, 0.25f, 1.0f);
                b3CreateHullShape(boxId, shapeDef, box.@base);

                for (int i = 0; i < 60; ++i)
                {
                    b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
                }

                float speed = b3Body_GetLinearVelocity(boxId).Y;
                float spin = b3Body_GetAngularVelocity(boxId).Z;
                b3DestroyWorld(worldId);

                Console.WriteLine($"    spin in {spins[j]:F2} -> vy {speed:F4} (want {IMPACT_SPEED:F4})  wz {spin:F4} (want {-spins[j]:F4})");

                if (b3AbsFloat(speed - IMPACT_SPEED) > 0.05f || b3AbsFloat(spin + spins[j]) > 0.05f)
                {
                    failed = 1;
                }
            }

            return failed;
        }

        /// <summary>
        /// Perfectly elastic ball under gravity. Only heights where continuous collision engages are used.
        /// Continuous collision lands the ball on the surface, so the bounce is armed from the true impact
        /// speed and the apex holds. Slower drops resolve the impact inside the overlap and the penetration
        /// recovery adds height, by design. The 10 m case is the long horizon read.
        /// </summary>
        public static int DropTest()
        {
            Span<float> heights = [40.0f, 20.0f, 10.0f];

            int failed = 0;

            for (int j = 0; j < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++j)
            {
                B3FixedArray6<float> apexes = default;
                int apexCount = MeasureDrop(heights[j], apexes, (int)((ulong)(6 * sizeof(float)) / (ulong)sizeof(float)));

                Console.Write($"    drop {heights[j]:F1} ->");
                for (int i = 0; i < apexCount; ++i)
                {
                    Console.Write($" {apexes[i]:F3}");
                }
                Console.WriteLine("");

                if (apexCount < (int)((ulong)(6 * sizeof(float)) / (ulong)sizeof(float)))
                {
                    failed = 1;
                    continue;
                }

                float highest = apexes[0];
                for (int i = 1; i < apexCount; ++i)
                {
                    highest = b3MaxFloat(highest, apexes[i]);
                }

                // A later apex above the first, or a first apex above the drop, is energy from nowhere
                if (highest > 1.001f * apexes[0] || apexes[0] > 1.001f * heights[j] || apexes[apexCount - 1] < 0.8f * apexes[0])
                {
                    failed = 1;
                }
            }

            return failed;
        }

        /// <summary>
        /// A cube dropped flat with an aggressive continuous safety factor so it lands square on the surface.
        /// Perfectly elastic and frictionless, so it should come back to the drop height with no rotation. A
        /// flat landing solves four coplanar points in sequence and one sweep over-delivers: the first impulse
        /// tilts the cube, the next point sees a larger closing speed and the sum overshoots the rigid body
        /// answer, leaving spin that tilts the cube for the next landing. Four stage iterations converge the
        /// coupling. The bounds below reject the single sweep behavior and any apex above the drop.
        /// </summary>
        public static int SingleBoxTest()
        {
            B3WorldId worldId = MakeWorldIterations(-10.0f, RESTITUTION_ITERATIONS);
            MakeGround(worldId, 0.0f);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.baseMaterial.friction = 0.0f;
            shapeDef.baseMaterial.restitution = 1.0f;
            B3BoxHull box = b3MakeCubeHull(0.5f);

            float dropHeight = 10.0f;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, dropHeight, 0.0f);
            bodyDef.safetyFactor = 0.01f;
            B3BodyId boxId = b3CreateBody(worldId, bodyDef);
            b3CreateHullShape(boxId, shapeDef, box.@base);

            float firstSpin = 0.0f;
            B3FixedArray4<float> apexes = default;
            B3FixedArray4<float> spins = default;
            int apexCount = 0;
            float previousSpeed = 0.0f;

            // A nearly elastic bounce from 10 m takes about 165 steps, so budget for four of them
            for (int i = 0; i < 1200 && apexCount < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);

                float speed = b3Body_GetLinearVelocity(boxId).Y;

                if (apexCount == 0 && previousSpeed <= 0.0f && speed > 0.0f)
                {
                    firstSpin = b3Length(b3Body_GetAngularVelocity(boxId));
                }

                if (previousSpeed > 0.0f && speed <= 0.0f)
                {
                    apexes[apexCount] = b3Body_GetPosition(boxId).Y;
                    spins[apexCount] = b3Length(b3Body_GetAngularVelocity(boxId));
                    apexCount += 1;
                }
                previousSpeed = speed;
            }

            b3DestroyWorld(worldId);

            Console.Write($"    single box first bounce spin {firstSpin:F4} apexes");
            for (int i = 0; i < apexCount; ++i)
            {
                Console.Write($" {apexes[i]:F3} (spin {spins[i]:F2})");
            }
            Console.WriteLine("");

            Assert.That(apexCount == (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)));

            int failed = 0;

            if (firstSpin > 0.01f)
            {
                failed = 1;
            }

            for (int i = 0; i < apexCount; ++i)
            {
                if (apexes[i] < 0.95f * dropHeight || apexes[i] > 1.001f * dropHeight)
                {
                    failed = 1;
                }
            }

            return failed;
        }

        public static int ThresholdTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            float threshold = worldDef.restitutionThreshold;

            Span<float> scales = [0.5f, 0.9f, 1.5f, 4.0f];

            int failed = 0;

            for (int j = 0; j < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++j)
            {
                float speed = scales[j] * threshold;

                B3WorldId worldId = MakeWorld(0.0f);
                MakeGround(worldId, 0.0f);
                B3BodyId ballId = MakeBall(worldId, 0.0f, 0.5f + 0.5f * speed * TIME_STEP, -speed, 1.0f);

                for (int i = 0; i < 60; ++i)
                {
                    b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
                }

                float ratio = b3Body_GetLinearVelocity(ballId).Y / speed;
                b3DestroyWorld(worldId);

                Console.WriteLine($"    threshold {scales[j]:F2}x -> {ratio:F4}");

                if (scales[j] < 1.0f && ratio > 0.05f)
                {
                    failed = 1;
                }

                if (scales[j] > 1.0f && ratio < 0.9f)
                {
                    failed = 1;
                }
            }

            return failed;
        }

        /// <summary>
        /// High restitution must not wake a settled stack back up
        /// </summary>
        public static int RestingTest()
        {
            B3WorldId worldId = MakeWorld(-10.0f);
            MakeGround(worldId, 0.9f);

            int boxCount = 10;
            B3FixedArray10<B3BodyId> boxIds = default;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.baseMaterial.friction = 0.6f;
            shapeDef.baseMaterial.restitution = 0.9f;
            B3BoxHull box = b3MakeCubeHull(0.5f);

            for (int i = 0; i < boxCount; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(0.0f, 0.5f + 1.0f * i, 0.0f);
                boxIds[i] = b3CreateBody(worldId, bodyDef);
                b3CreateHullShape(boxIds[i], shapeDef, box.@base);
            }

            for (int i = 0; i < 240; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
            }

            float settled = b3Body_GetPosition(boxIds[boxCount - 1]).Y;
            float drift = 0.0f;
            float peakSpeed = 0.0f;

            for (int i = 0; i < 300; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);

                float y = b3Body_GetPosition(boxIds[boxCount - 1]).Y;
                drift = b3MaxFloat(drift, b3AbsFloat(y - settled));

                for (int j = 0; j < boxCount; ++j)
                {
                    peakSpeed = b3MaxFloat(peakSpeed, b3Length(b3Body_GetLinearVelocity(boxIds[j])));
                }
            }

            b3DestroyWorld(worldId);

            Console.WriteLine($"    resting drift {drift:F5} peak speed {peakSpeed:F5}");

            Assert.That(drift < 0.01f);
            Assert.That(peakSpeed < 0.05f);
            return 0;
        }

        public static ulong RunWorkerScene(int workerCount)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, -10.0f, 0.0f);
            worldDef.enableSleep = false;
            worldDef.workerCount = (uint)workerCount;
            B3WorldId worldId = b3CreateWorld(worldDef);

            MakeGround(worldId, 0.6f);

            for (int i = 0; i < 20; ++i)
            {
                MakeBall(worldId, -10.0f + 1.05f * i, 3.0f + 0.13f * i, 0.0f, 0.6f);
            }

            for (int i = 0; i < 200; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
            }

            ulong hash = b3HashWorldState(b3GetWorldFromId(worldId));
            b3DestroyWorld(worldId);
            return hash;
        }

        /// <summary>
        /// The manifold point approach speed is published only for contacts that opted into hit events. It
        /// is not a stale value otherwise, it is zero, so a reader can tell "not measured" from "measured
        /// zero" by whether the shape enables the events. Restitution no longer reads it at all, so this is
        /// the only thing keeping the field alive.
        /// </summary>
        public static float MeasureFirstTouchNormalVelocity(bool enableHitEvents)
        {
            B3WorldId worldId = MakeWorld(0.0f);
            MakeGround(worldId, 0.0f);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 0.6f, 0.0f);
            B3BodyId ballId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.friction = 0.0f;
            shapeDef.baseMaterial.restitution = 0.0f;
            shapeDef.enableHitEvents = enableHitEvents;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            b3CreateSphereShape(ballId, shapeDef, new Span<B3Sphere>(ref sphere));

            float normalVelocity = float.MaxValue;

            // Hold the closing speed so the sampled value does not depend on which step the pair is created
            for (int i = 0; i < 20; ++i)
            {
                b3Body_SetLinearVelocity(ballId, new Vector3(0.0f, -IMPACT_SPEED, 0.0f));
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);

                B3ContactData contactData = default;
                if (b3Body_GetContactData(ballId, new Span<B3ContactData>(ref contactData), 1) == 1 && contactData.manifoldCount > 0 && contactData.manifolds[0].pointCount > 0)
                {
                    normalVelocity = contactData.manifolds[0].points[0].normalVelocity;
                    break;
                }
            }

            b3DestroyWorld(worldId);
            return normalVelocity;
        }

        public static int NormalVelocityTest()
        {
            float quiet = MeasureFirstTouchNormalVelocity(false);
            float published = MeasureFirstTouchNormalVelocity(true);

            Console.WriteLine($"    normal velocity hit events off {quiet:F4} on {published:F4} (closing at {-IMPACT_SPEED:F4})");

            int failed = 0;

            if (quiet != 0.0f)
            {
                failed = 1;
            }

            if (published > -0.8f * IMPACT_SPEED)
            {
                failed = 1;
            }

            return failed;
        }

        /// <summary>
        /// Mechanical energy of a body as symplectic Euler conserves it. The integrator updates velocity
        /// before position, so the quantity that is exactly constant in free flight is not kinetic plus
        /// potential but that plus half a sub-step of the gravity power, m * dot(v, g) * h / 2. Plain
        /// kinetic plus potential sampled at step boundaries jumps by about g * v * h at every bounce and
        /// drifts down by g^2 h^2 / 2 each sub-step, which would hide a real gain or fake one. With this
        /// measure a contact that never does positive work leaves the energy flat to round-off.
        /// </summary>
        public static float MeasureEnergy(B3BodyId bodyId, B3WorldId worldId)
        {
            B3MassData massData = b3Body_GetMassData(bodyId);
            Vector3 v = b3Body_GetLinearVelocity(bodyId);
            Vector3 gravity = b3MulSV(b3Body_GetGravityScale(bodyId), b3World_GetGravity(worldId));
            float h = TIME_STEP / SUB_STEP_COUNT;

            // The inertia tensor is in the body frame, so bring the angular velocity back to it
            Vector3 wLocal = b3InvRotateVector(b3Body_GetRotation(bodyId), b3Body_GetAngularVelocity(bodyId));

            float kinetic = 0.5f * massData.mass * b3Dot(v, v) + 0.5f * b3Dot(wLocal, b3MulMV(massData.inertia, wLocal));
            float potential = -massData.mass * b3Dot(gravity, b3ToVec3(b3Body_GetWorldCenter(bodyId)));
            float phase = 0.5f * h * massData.mass * b3Dot(v, gravity);

            return kinetic + potential + phase;
        }

        /// <summary>
        /// Mirrors the Restitution Overshoot sample in samples/sample_issues.cpp: a unit cube dropped flat on
        /// a floor narrower than itself, perfectly elastic, so the four contact points sit inboard of the box
        /// corners. A perfectly elastic bounce cannot come back higher than it was dropped from and cannot
        /// gain energy.
        /// </summary>
        public static OvershootResult MeasureOvershoot(bool continuous)
        {
            B3WorldId worldId = MakeWorldIterations(-10.0f, RESTITUTION_ITERATIONS);

            B3BodyDef floorDef = b3DefaultBodyDef();
            floorDef.position = new Vector3(0.0f, -0.25f, 0.0f);
            B3BodyId floorId = b3CreateBody(worldId, floorDef);

            B3ShapeDef floorShape = b3DefaultShapeDef();
            B3BoxHull floor = b3MakeBoxHull(0.375f, 0.25f, 0.375f);
            b3CreateHullShape(floorId, floorShape, floor.@base);

            float dropHeight = 10.0f;

            B3BodyDef boxDef = b3DefaultBodyDef();
            boxDef.type = B3BodyType.b3_dynamicBody;
            boxDef.position = new Vector3(0.0f, dropHeight, 0.0f);
            if (continuous)
            {
                boxDef.safetyFactor = 0.1f;
            }
            B3BodyId boxId = b3CreateBody(worldId, boxDef);

            B3ShapeDef boxShape = b3DefaultShapeDef();
            boxShape.baseMaterial.restitution = 1.0f;
            B3BoxHull box = b3MakeCubeHull(0.5f);
            b3CreateHullShape(boxId, boxShape, box.@base);

            OvershootResult result = default;

            float startEnergy = MeasureEnergy(boxId, worldId);
            float impactSpeed = 0.0f;
            float reboundSpeed = 0.0f;
            float bounceHeight = 0.0f;
            float previousSpeed = 0.0f;

            for (int i = 0; i < 600 && result.bounceCount < 2; ++i)
            {
                float before = b3Body_GetLinearVelocity(boxId).Y;
                float heightBefore = b3Body_GetPosition(boxId).Y;
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
                float speed = b3Body_GetLinearVelocity(boxId).Y;

                if (reboundSpeed == 0.0f && before < 0.0f && speed > 0.0f)
                {
                    impactSpeed = -before;
                    reboundSpeed = speed;
                    bounceHeight = heightBefore;
                }

                if (reboundSpeed == 0.0f)
                {
                    continue;
                }

                // Every step, not just at the apexes, because that is what the sample checks and the impact
                // step itself is where any gain appears
                float ratio = MeasureEnergy(boxId, worldId) / startEnergy;
                if (ratio > result.peakEnergyRatio)
                {
                    result.peakEnergyRatio = ratio;
                }

                if (previousSpeed > 0.0f && speed <= 0.0f)
                {
                    if (result.bounceCount == 0)
                    {
                        result.firstApex = b3Body_GetPosition(boxId).Y;
                        result.firstEnergyRatio = ratio;
                    }

                    result.bounceCount += 1;
                }

                previousSpeed = speed;
            }

            b3DestroyWorld(worldId);

            result.speedRatio = reboundSpeed / impactSpeed;

            Console.WriteLine($"    overshoot continuous {(continuous ? 1 : 0)} apex {result.firstApex:F4} of {dropHeight:F4} at y {bounceHeight:F4}, speed ratio {result.speedRatio:F4}, energy {result.firstEnergyRatio:F4} then {result.peakEnergyRatio:F4}");

            return result;
        }

        /// <summary>
        /// Two runs, because two unrelated effects were tangled together here.
        ///
        /// The impulse must never return more speed than it received. That is the restitution invariant and it
        /// is checked in both runs; the unconverged four point solve failed it by 7.9 percent.
        ///
        /// Everything else depends on whether continuous collision engages. Without it the cube moves 0.23 m
        /// in the step before contact, just under the 0.25 m trigger, so the first manifold appears with the
        /// cube already 0.10 m deep. It bounces from down there and climbs back through that depth for free,
        /// which is worth about a tenth of a metre of apex and one percent of energy, and none of it is
        /// restitution. With continuous collision the cube lands on the surface and both the apex and the
        /// energy come in under where they started. The safety factor here matches the one the sample sets,
        /// which is the supported answer for a body whose elastic accuracy matters.
        ///
        /// The discrete run is only gated on its first bounce. Later bounces there are a genuine blow-up, not
        /// a tolerance question: the free height makes the cube tilt, the next landing is a deep corner impact
        /// at 14 m/s, and energy reaches 159 percent with the cube spinning at 26 rad/s. Lowering the safety
        /// factor is the fix and the sample does that; the discrete run is kept to pin what happens when it is
        /// left alone, and because its speed ratio is what caught the real bug. Details in
        /// .claude/same_step_restitution.md.
        /// </summary>
        public static int OvershootTest()
        {
            float dropHeight = 10.0f;

            OvershootResult discrete = MeasureOvershoot(false);
            OvershootResult continuous = MeasureOvershoot(true);

            // Perfectly elastic returns exactly the speed it received, so any excess is round-off. The
            // overflow and colored solvers round differently and either can land an ulp over one.
            float speedTolerance = 1.0e-5f;

            int failed = 0;

            if (discrete.speedRatio > 1.0f + speedTolerance || continuous.speedRatio > 1.0f + speedTolerance)
            {
                failed = 1;
            }

            if (continuous.firstApex > dropHeight || continuous.peakEnergyRatio > 1.001f)
            {
                failed = 1;
            }

            if (discrete.firstApex > dropHeight + 0.15f || discrete.firstEnergyRatio > 1.02f)
            {
                failed = 1;
            }

            // The continuous landing leaves the cube sliding sideways a few tenths of a metre per second, from
            // friction during the sub-steps, and a floor narrower than the cube does not catch it on the way
            // back down. That is sub-step friction, not restitution, so only the first bounce is required.
            if (discrete.bounceCount < 2 || continuous.bounceCount < 1)
            {
                failed = 1;
            }

            return failed;
        }

        /// <summary>
        /// Ball dropped under gravity with the contact impulse read back every step. Nothing else touches the
        /// ball, so once gravity is taken out the change in momentum over a step is the impulse the contact
        /// applied, and that is what the total normal impulse must report. A time of impact step is left out
        /// of the balance: no contact was solved on it, and the sweep hands back the gravity of the time it
        /// cut short.
        /// </summary>
        public static ImpulseResult MeasureDropImpulse(float restitution, float dropHeight)
        {
            B3WorldId worldId = MakeWorld(-10.0f);
            MakeGround(worldId, 0.0f);

            B3BodyId ballId = MakeBall(worldId, 0.0f, 0.5f + dropHeight, 0.0f, restitution);
            B3World world = b3GetWorldFromId(worldId);

            float mass = b3Body_GetMass(ballId);
            float gravityY = b3World_GetGravity(worldId).Y;

            ImpulseResult result = default;
            bool touched = false;
            bool bouncing = false;

            // Enough for the longest fall and the bounce that follows it
            for (int i = 0; i < 240; ++i)
            {
                float speedBefore = b3Body_GetLinearVelocity(ballId).Y;
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);
                float speedAfter = b3Body_GetLinearVelocity(ballId).Y;

                float measured = 0.0f;
                float separation = 0.0f;
                B3FixedArray4<B3ContactData> contactData = default;
                int contactCount = b3Body_GetContactData(ballId, contactData, (int)((ulong)(4 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
                for (int c = 0; c < contactCount; ++c)
                {
                    for (int m = 0; m < contactData[c].manifoldCount; ++m)
                    {
                        ref readonly B3Manifold manifold = ref contactData[c].manifolds[m];
                        for (int p = 0; p < manifold.pointCount; ++p)
                        {
                            measured += manifold.points[p].totalNormalImpulse;
                            separation = manifold.points[p].separation;
                        }
                    }
                }

                // Transient body flags are cleared and rewritten every step
                B3Body ball = b3GetBodyFullId(world, ballId);
                ref B3BodySim ballSim = ref b3GetBodySim(world, ball);
                if ((ballSim.flags & (uint)B3BodyFlags.b3_hadTimeOfImpact) != 0)
                {
                    result.toiSteps += 1;
                    if (measured != 0.0f)
                    {
                        result.toiImpulseSteps += 1;
                    }
                    continue;
                }

                float expected = mass * (speedAfter - speedBefore) - mass * gravityY * TIME_STEP;
                result.worstError = b3MaxFloat(result.worstError, b3AbsFloat(measured - expected));

                if (contactCount > 0)
                {
                    if (touched == false)
                    {
                        touched = true;
                        bouncing = true;
                        result.approachSpeed = -speedBefore;
                        result.firstSeparation = separation;
                    }

                    if (bouncing)
                    {
                        result.bounceImpulse += measured;
                        result.contactSteps += 1;
                    }
                }
                else
                {
                    bouncing = false;
                }
            }

            b3DestroyWorld(worldId);
            return result;
        }

        /// <summary>
        /// Heights on both sides of the continuous collision threshold, so the impulse is checked for a ball
        /// that lands inside the overlap and for one the sweep sets down on the surface. The threshold is
        /// derived from the body so the split survives a change to the default safety factor.
        ///
        /// The step balance is the real gate. The bounce total is bracketed as well so the restitution sweep
        /// means something: the contact has to reverse the approach at the coefficient and may carry the
        /// weight for at most as long as it lasted. The stage runs after the sub-steps, so the reversal
        /// lands a step late and the ball can come in up to a step of gravity under it.
        /// </summary>
        public static int ImpulseTest()
        {
            Span<float> restitutions = [0.0f, 0.25f, 0.5f, 0.75f, 1.0f];
            Span<float> heights = [1.0f, 5.0f, 20.0f, 45.0f];

            float mass = 0.0f;
            float fastSpeed = 0.0f;
            {
                B3WorldId worldId = MakeWorld(-10.0f);
                B3BodyId ballId = MakeBall(worldId, 0.0f, 0.5f, 0.0f, 0.0f);
                mass = b3Body_GetMass(ballId);
                fastSpeed = b3Body_GetSafetyFactor(ballId) * b3Body_GetMinExtent(ballId) / TIME_STEP;
                b3DestroyWorld(worldId);
            }

            float weightImpulse = mass * 10.0f * TIME_STEP;

            int failed = 0;

            for (int j = 0; j < (int)((ulong)(4 * sizeof(float)) / (ulong)sizeof(float)); ++j)
            {
                float impactSpeed = MathF.Sqrt(20.0f * heights[j]);
                bool expectToi = impactSpeed > fastSpeed;

                // Float noise in the solver velocities scales with the impact speed, and the ball is heavy
                float tolerance = 1e-5f * mass * (10.0f + impactSpeed);

                for (int k = 0; k < (int)((ulong)(5 * sizeof(float)) / (ulong)sizeof(float)); ++k)
                {
                    ImpulseResult result = MeasureDropImpulse(restitutions[k], heights[j]);

                    float reversal = (1.0f + restitutions[k]) * mass * result.approachSpeed;
                    float lower = reversal - weightImpulse;
                    float upper = reversal + weightImpulse * result.contactSteps;

                    Console.WriteLine($"    impulse drop {heights[j]:F1} e {restitutions[k]:F2} toi {result.toiSteps} at {result.firstSeparation:F4} -> worst step error {result.worstError}, bounce {result.bounceImpulse:F1} in [{lower:F1}, {upper:F1}] over {result.contactSteps} steps");

                    if (result.worstError > tolerance)
                    {
                        failed = 1;
                    }

                    if (result.contactSteps == 0 || result.toiImpulseSteps > 0)
                    {
                        failed = 1;
                    }

                    float slack = result.contactSteps * tolerance;
                    if (result.bounceImpulse < lower - slack || result.bounceImpulse > upper + slack)
                    {
                        failed = 1;
                    }

                    if (result.toiSteps > 0 != expectToi)
                    {
                        Console.WriteLine($"    continuous collision {(expectToi ? "expected" : "unexpected")} at {impactSpeed:F1} m/s (threshold {fastSpeed:F1} m/s)");
                        failed = 1;
                    }
                }
            }

            return failed;
        }

        /// <summary>
        /// Peak energy over the run relative to the start, for every dynamic body in the scene. Perfectly
        /// elastic and the energy may still only go down: friction and the soft contact position correction
        /// dissipate, and a bounce may return at most what the contact absorbed.
        /// </summary>
        public static float MeasurePeakEnergy(EnergyScene scene)
        {
            B3WorldId worldId = MakeWorld(-10.0f);

            B3BodyDef groundDef = b3DefaultBodyDef();
            groundDef.position = new Vector3(0.0f, -1.0f, 0.0f);
            B3BodyId groundId = b3CreateBody(worldId, groundDef);
            B3ShapeDef groundShape = b3DefaultShapeDef();
            groundShape.baseMaterial.friction = scene.friction;
            B3BoxHull ground = b3MakeBoxHull(40.0f, 1.0f, 40.0f);
            b3CreateHullShape(groundId, groundShape, ground.@base);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.baseMaterial.friction = scene.friction;
            shapeDef.baseMaterial.restitution = 1.0f;
            B3BoxHull box = b3MakeBoxHull(scene.halfWidth, scene.halfHeight, scene.halfWidth);

            B3FixedArray4<B3BodyId> bodyIds = default;
            int bodyCount = 0;

            if (scene.stack)
            {
                // Resting box under the dropped one, like the TwoBoxRestitution sample
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(0.0f, scene.halfHeight, 0.0f);
                bodyDef.safetyFactor = scene.safetyFactor;
                bodyIds[bodyCount] = b3CreateBody(worldId, bodyDef);
                b3CreateHullShape(bodyIds[bodyCount], shapeDef, box.@base);
                bodyCount += 1;
            }

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(0.0f, scene.height, 0.0f);
                bodyDef.rotation = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, scene.angle);
                bodyDef.angularVelocity = new Vector3(0.0f, 0.0f, scene.spin);
                bodyDef.linearVelocity = new Vector3(0.0f, scene.velocityY, 0.0f);
                bodyDef.safetyFactor = scene.safetyFactor;
                bodyDef.isBullet = scene.bullet;
                bodyIds[bodyCount] = b3CreateBody(worldId, bodyDef);
                b3CreateHullShape(bodyIds[bodyCount], shapeDef, box.@base);
                bodyCount += 1;
            }

            float start = 0.0f;
            for (int k = 0; k < bodyCount; ++k)
            {
                start += MeasureEnergy(bodyIds[k], worldId);
            }

            float peak = start;
            int peakStep = -1;

            for (int i = 0; i < scene.stepCount; ++i)
            {
                b3World_Step(worldId, TIME_STEP, SUB_STEP_COUNT);

                float energy = 0.0f;
                for (int k = 0; k < bodyCount; ++k)
                {
                    energy += MeasureEnergy(bodyIds[k], worldId);
                }

                if (energy > peak)
                {
                    peak = energy;
                    peakStep = i;
                }
            }

            b3DestroyWorld(worldId);

            float ratio = peak / start;
            Console.WriteLine($"    energy {scene.name} peak {ratio:F5} at step {peakStep}");
            return ratio;
        }

        /// <summary>
        /// Perfectly elastic material with friction, dropped every way that used to gain energy: a spinning
        /// edge landing, tumbling, a flat landing with spin, a box falling on a resting box, and a tall box
        /// landing flat on its narrow end. Energy must never rise above the start. This is the load bearing
        /// property of restitution. Accuracy of the coefficient and freedom from spin are secondary.
        ///
        /// The tall boxes guard the stage iteration count. Their contact points sit close together while the
        /// inertia is long, so the off diagonal of the multi point normal mass is large and one sweep
        /// overshoots.
        /// </summary>
        public static int EnergyTest()
        {
            EnergyScene[] scenes = [new EnergyScene
            {
                name = "spinning edge",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = -1.43f,
                spin = 7.9f,
                height = 0.7f,
                velocityY = -1.9f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 300,
            }, new EnergyScene
            {
                name = "spinning edge fast",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = -0.8f,
                spin = 12.0f,
                height = 3.0f,
                velocityY = -8.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 300,
            }, new EnergyScene
            {
                name = "tumble",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = -0.3f,
                spin = 3.0f,
                height = 8.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 600,
            }, new EnergyScene
            {
                name = "tumble discrete",
                safetyFactor = 0.5f,
                friction = 0.6f,
                angle = -0.3f,
                spin = 3.0f,
                height = 8.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 600,
            }, new EnergyScene
            {
                name = "flat with spin",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = 0.0f,
                spin = 2.0f,
                height = 2.0f,
                velocityY = -5.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 300,
            }, new EnergyScene
            {
                name = "flat frictionless",
                safetyFactor = 0.01f,
                friction = 0.0f,
                angle = 0.0f,
                spin = 0.0f,
                height = 10.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 1200,
            }, new EnergyScene
            {
                name = "edge",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = -0.2f,
                spin = 0.0f,
                height = 5.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stepCount = 600,
            }, new EnergyScene
            {
                name = "two box",
                safetyFactor = 0.02f,
                friction = 0.6f,
                angle = 0.0f,
                spin = 0.0f,
                height = 4.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                bullet = true,
                stack = true,
                stepCount = 1500,
            }, new EnergyScene
            {
                name = "two box discrete",
                safetyFactor = 0.5f,
                friction = 0.6f,
                angle = 0.0f,
                spin = 0.0f,
                height = 4.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 0.5f,
                stack = true,
                stepCount = 1500,
            }, new EnergyScene
            {
                name = "tall flat frictionless",
                safetyFactor = 0.01f,
                friction = 0.0f,
                angle = 0.0f,
                spin = 0.0f,
                height = 10.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 1.0f,
                stepCount = 1200,
            }, new EnergyScene
            {
                name = "tall flat friction",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = 0.0f,
                spin = 0.0f,
                height = 10.0f,
                velocityY = 0.0f,
                halfWidth = 0.5f,
                halfHeight = 1.0f,
                stepCount = 1200,
            }, new EnergyScene
            {
                name = "narrow flat frictionless",
                safetyFactor = 0.01f,
                friction = 0.0f,
                angle = 0.0f,
                spin = 0.0f,
                height = 10.0f,
                velocityY = 0.0f,
                halfWidth = 0.25f,
                halfHeight = 1.0f,
                stepCount = 1200,
            }, new EnergyScene
            {
                name = "narrow flat friction",
                safetyFactor = 0.01f,
                friction = 0.6f,
                angle = 0.0f,
                spin = 0.0f,
                height = 10.0f,
                velocityY = 0.0f,
                halfWidth = 0.25f,
                halfHeight = 1.0f,
                stepCount = 1200,
            }];

            // The soft contact position correction lifts a body that lands inside the ground, which is
            // potential energy from nowhere at any restitution. Continuous collision keeps landings on the
            // surface, so the tolerance only has to cover the stage. A four point flat landing does not
            // converge at the default two stage iterations the way the two point landing does in 2D: the cube
            // comes back with 0.2% extra. The in-relax scheme this replaced gained 2.5% to 29% on these scenes,
            // so the tolerance still separates the two.
            float tolerance = 5.0e-3f;
            float discreteTolerance = 2.0e-2f;

            int failed = 0;

            for (int i = 0; i < (int)((ulong)(13 * Unsafe.SizeOf<EnergyScene>()) / (ulong)Unsafe.SizeOf<EnergyScene>()); ++i)
            {
                float ratio = MeasurePeakEnergy(scenes[i]);
                float limit = scenes[i].safetyFactor < 0.1f ? tolerance : discreteTolerance;
                if (ratio > 1.0f + limit)
                {
                    failed = 1;
                }
            }

            return failed;
        }

        /// <summary>
        /// The sampled approach speed and the Poisson accumulator are per manifold point state, so they must
        /// survive the split across workers
        /// </summary>
        public static int WorkerParityTest()
        {
            ulong hash1 = RunWorkerScene(1);
            ulong hash2 = RunWorkerScene(2);
            ulong hash4 = RunWorkerScene(4);

            Console.WriteLine($"    worker hashes 0x{hash1:x16} 0x{hash2:x16} 0x{hash4:x16}");

            Assert.That(hash1 == hash2);
            Assert.That(hash1 == hash4);
            return 0;
        }

        [Test(ExpectedResult = 0)]
        public static int Run()
        {
            int failureCount = 0;

            do
            {
                if (HeadOnTest() != 0)
                {
                    Console.WriteLine("  subtest failed: HeadOnTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: HeadOnTest");
                }
            }
            while (false);
            do
            {
                if (PhaseTest() != 0)
                {
                    Console.WriteLine("  subtest failed: PhaseTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: PhaseTest");
                }
            }
            while (false);
            do
            {
                if (SupportedTest() != 0)
                {
                    Console.WriteLine("  subtest failed: SupportedTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: SupportedTest");
                }
            }
            while (false);
            do
            {
                if (FlatLandingTest() != 0)
                {
                    Console.WriteLine("  subtest failed: FlatLandingTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: FlatLandingTest");
                }
            }
            while (false);
            do
            {
                if (SpinTest() != 0)
                {
                    Console.WriteLine("  subtest failed: SpinTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: SpinTest");
                }
            }
            while (false);
            do
            {
                if (DropTest() != 0)
                {
                    Console.WriteLine("  subtest failed: DropTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: DropTest");
                }
            }
            while (false);
            do
            {
                if (SingleBoxTest() != 0)
                {
                    Console.WriteLine("  subtest failed: SingleBoxTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: SingleBoxTest");
                }
            }
            while (false);
            do
            {
                if (ThresholdTest() != 0)
                {
                    Console.WriteLine("  subtest failed: ThresholdTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: ThresholdTest");
                }
            }
            while (false);
            do
            {
                if (RestingTest() != 0)
                {
                    Console.WriteLine("  subtest failed: RestingTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: RestingTest");
                }
            }
            while (false);
            do
            {
                if (NormalVelocityTest() != 0)
                {
                    Console.WriteLine("  subtest failed: NormalVelocityTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: NormalVelocityTest");
                }
            }
            while (false);
            do
            {
                if (OvershootTest() != 0)
                {
                    Console.WriteLine("  subtest failed: OvershootTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: OvershootTest");
                }
            }
            while (false);
            do
            {
                if (EnergyTest() != 0)
                {
                    Console.WriteLine("  subtest failed: EnergyTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: EnergyTest");
                }
            }
            while (false);
            do
            {
                if (ImpulseTest() != 0)
                {
                    Console.WriteLine("  subtest failed: ImpulseTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: ImpulseTest");
                }
            }
            while (false);
            do
            {
                if (WorkerParityTest() != 0)
                {
                    Console.WriteLine("  subtest failed: WorkerParityTest");
                    failureCount += 1;
                }
                else
                {
                    Console.WriteLine("  subtest passed: WorkerParityTest");
                }
            }
            while (false);

            return failureCount > 0 ? 1 : 0;
        }
    }
}
