// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConvexManifolds;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Manifolds;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Simds;
using static Box3D.NET.B3Timers;
using static Box3D.NET.Shared.Utils;

namespace Box3D.NET.Shared
{
    public static class SatBenchmark
    {
        public const int SAT_PAIR_COUNT = 1000;

        public static string GetSatHullName(SatHullType type)
        {
            switch (type)
            {
                case SatHullType.satHull_complex:
                    return "complex";

                case SatHullType.satHull_rock:
                    return "rock";

                case SatHullType.satHull_cylinder:
                    return "cylinder";

                default:
                    return "unknown";
            }
        }

        public static B3HullData CreateSatHull(SatHullType type)
        {
            switch (type)
            {
                case SatHullType.satHull_complex:
                    return b3CreateComplexHull(0.5f);

                case SatHullType.satHull_rock:
                    return b3CreateRock(0.5f);

                case SatHullType.satHull_cylinder:
                    return b3CreateCylinder(1.0f, 0.1f, -0.5f, 32);

                default:
                    B3_ASSERT(false);
                    return null;
            }
        }

        public static float GetBoundingRadius(B3HullData hull)
        {
            Vector3 center = b3AABB_Center(hull.aabb);
            Vector3 extents = b3AABB_Extents(hull.aabb);
            return b3Length(center) + b3Length(extents);
        }

        public static SatBenchmarkData CreateSatBenchmark(SatHullType typeA, SatHullType typeB)
        {
            SatBenchmarkData data = new SatBenchmarkData();
            data.hullA = CreateSatHull(typeA);
            data.hullB = CreateSatHull(typeB);
            data.innerRadiusA = data.hullA.innerRadius;
            data.innerRadiusB = data.hullB.innerRadius;

            B3HullData hullA = data.hullA;
            B3HullData hullB = data.hullB;

            B3DistanceInput input = new B3DistanceInput
            {
                proxyA = new B3ShapeProxy(b3GetHullPoints(hullA), hullA.vertexCount, 0.0f),
                proxyB = new B3ShapeProxy(b3GetHullPoints(hullB), hullB.vertexCount, 0.0f),
            };

            float target = 0.5f * B3_SPECULATIVE_DISTANCE;
            float tolerance = 0.01f * target;
            float reach = GetBoundingRadius(hullA) + GetBoundingRadius(hullB) + 0.5f;

            data.targetDistance = target;
            data.maxPlacementError = 0.0f;

            uint savedSeed = g_randomSeed;
            g_randomSeed = 1234;

            for (int i = 0; i < SAT_PAIR_COUNT; ++i)
            {
                B3Quat q = RandomQuat();
                Vector3 direction = b3RotateVector(RandomQuat(), b3Vec3_axisX);
                B3Transform transform = new B3Transform { p = b3MulSV(reach, direction), q = q };

                // Newton iteration, the gradient of distance with respect to the position of B is the
                // normal. Distance is 1-Lipschitz so each step lands at or above the target and never overlaps.
                B3SimplexCache cache = default;
                float error = 0.0f;
                for (int iteration = 0; iteration < 20; ++iteration)
                {
                    input.transform = transform;
                    B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
                    error = output.distance - target;
                    if (b3AbsFloat(error) < tolerance)
                    {
                        break;
                    }

                    transform.p = b3MulSub(transform.p, error, output.normal);
                }

                data.transforms[i] = transform;
                data.caches[i] = cache;
                data.maxPlacementError = b3MaxFloat(data.maxPlacementError, b3AbsFloat(error));
            }

            g_randomSeed = savedSeed;

            return data;
        }

        public static void DestroySatBenchmark(SatBenchmarkData data)
        {
            b3DestroyHull(data.hullA);
            b3DestroyHull(data.hullB);
            b3Free(data);
        }

        /// <summary>
        /// Disabling the inscribed sphere bound makes SAT evaluate every face and edge candidate
        /// </summary>
        public static void EnableSatInscribedSphere(SatBenchmarkData data, bool flag)
        {
            // A hugely negative radius drives the SAT upper bound so high that no candidate is skipped.
            // It must stay finite or the bound becomes NaN.
            float disabledRadius = -B3_HUGE;
            data.hullA.innerRadius = flag ? data.innerRadiusA : disabledRadius;
            data.hullB.innerRadius = flag ? data.innerRadiusB : disabledRadius;
        }

        public static SatBenchmarkResult RunSatBenchmark(SatBenchmarkData data, int repeatCount, bool warmStartDistance)
        {
            B3HullData hullA = data.hullA;
            B3HullData hullB = data.hullB;

            B3DistanceInput input = new B3DistanceInput
            {
                proxyA = new B3ShapeProxy(b3GetHullPoints(hullA), hullA.vertexCount, 0.0f),
                proxyB = new B3ShapeProxy(b3GetHullPoints(hullB), hullB.vertexCount, 0.0f),
            };

            float distanceSum = 0.0f;
            int iterationSum = 0;

            ulong ticks = b3GetTicks();

            for (int repeat = 0; repeat < repeatCount; ++repeat)
            {
                for (int i = 0; i < SAT_PAIR_COUNT; ++i)
                {
                    input.transform = data.transforms[i];
                    B3SimplexCache cache = warmStartDistance ? data.caches[i] : new B3SimplexCache();
                    B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
                    distanceSum += output.distance;
                    iterationSum += output.iterations;
                }
            }

            float distanceMs = b3GetMillisecondsAndReset(ref ticks);

            float separationSum = 0.0f;
            int earlyReturnCount = 0;

            for (int repeat = 0; repeat < repeatCount; ++repeat)
            {
                for (int i = 0; i < SAT_PAIR_COUNT; ++i)
                {
                    // Early return enabled to match the manifold path. The placement keeps it from firing.
                    B3AxisQuery query = b3ComputeSeparatingAxis(hullA, hullB, data.transforms[i], true);
                    B3SeparatingAxis axis = b3GetBestAxis(query);
                    separationSum += axis.separation;
                    earlyReturnCount += query.separatedFeature != B3SeparatingFeature.b3_invalidAxis ? 1 : 0;
                }
            }

            float satMs = b3GetMilliseconds(ticks);

            int queryCount = repeatCount * SAT_PAIR_COUNT;
            SatBenchmarkResult result = new SatBenchmarkResult
            {
                distanceMs = distanceMs,
                satMs = satMs,
                queryCount = queryCount,
                averageDistance = distanceSum / queryCount,
                averageSeparation = separationSum / queryCount,
                averageIterations = (float)iterationSum / queryCount,
                earlyReturnCount = earlyReturnCount,
            };
            return result;
        }

        public static void SetSimdWidth(int width)
        {
            b3SetSIMDWidth(width);
        }

        public static int GetSimdWidth()
        {
            return b3GetSIMDWidth();
        }
    }
}
