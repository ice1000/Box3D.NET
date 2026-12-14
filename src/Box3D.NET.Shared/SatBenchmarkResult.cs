// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public struct SatBenchmarkResult
    {
        public float distanceMs;
        public float satMs;
        public int queryCount;
        public float averageDistance;
        public float averageSeparation;
        public float averageIterations;

        /// <summary>
        /// Should be zero, otherwise the placement let SAT exit early
        /// </summary>
        public int earlyReturnCount;
    }
}
