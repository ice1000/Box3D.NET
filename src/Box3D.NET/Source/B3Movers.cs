// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3Movers
    {
        /// <summary>
        /// Solves the position of a mover that satisfies the given collision planes.
        /// @param targetDelta the desired translation from the position used to generate the collision planes
        /// @param planes the collision planes
        /// @param count the number of collision planes
        /// </summary>
        public static B3PlaneSolverResult b3SolvePlanes(Vector3 targetDelta, Span<B3CollisionPlane> planes, int count)
        {
            for (int i = 0; i < count; ++i)
            {
                planes[i].push = 0.0f;
            }

            Vector3 delta = targetDelta;
            float tolerance = B3_LINEAR_SLOP;

            int iteration = 0;
            for (iteration = 0; iteration < 20; ++iteration)
            {
                float totalPush = 0.0f;
                for (int planeIndex = 0; planeIndex < count; ++planeIndex)
                {
                    ref B3CollisionPlane plane = ref planes[planeIndex];

                    // Add slop to prevent jitter
                    float separation = b3PlaneSeparation(plane.plane, delta) + B3_LINEAR_SLOP;

                    float push = -separation;

                    // Clamp accumulated push
                    float accumulatedPush = plane.push;
                    plane.push = b3ClampFloat(plane.push + push, 0.0f, plane.pushLimit);
                    push = plane.push - accumulatedPush;
                    delta = b3MulAdd(delta, push, plane.plane.normal);

                    // Track maximum push for convergence
                    totalPush += b3AbsFloat(push);
                }

                if (totalPush < tolerance)
                {
                    break;
                }
            }

            return new B3PlaneSolverResult { delta = delta, iterationCount = iteration };
        }

        /// <summary>
        /// Clips the velocity against the given collision planes. Planes with zero push or clipVelocity
        /// set to false are skipped.
        /// </summary>
        public static Vector3 b3ClipVector(Vector3 vector, ReadOnlySpan<B3CollisionPlane> planes, int count)
        {
            Vector3 v = vector;

            for (int planeIndex = 0; planeIndex < count; ++planeIndex)
            {
                ref readonly B3CollisionPlane plane = ref planes[planeIndex];
                if (plane.push == 0.0f || plane.clipVelocity == false)
                {
                    continue;
                }

                v = b3MulSub(v, b3MinFloat(0.0f, b3Dot(v, plane.plane.normal)), plane.plane.normal);
            }

            return v;
        }
    }
}
