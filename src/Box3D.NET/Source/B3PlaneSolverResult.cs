// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Movers;

namespace Box3D.NET
{
    /// <summary>
    /// Result returned by b3SolvePlanes.
    /// </summary>
    public struct B3PlaneSolverResult
    {
        /// <summary>
        /// The final relative translation.
        /// </summary>
        public Vector3 delta;

        /// <summary>
        /// The number of iterations used by the plane solver. For diagnostics.
        /// </summary>
        public int iterationCount;
    }
}
