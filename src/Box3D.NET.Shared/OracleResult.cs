// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// The collider output judged against the reference
    /// </summary>
    public struct OracleResult
    {
        public B3FixedArray128<OraclePoint> points;
        public int pointCount;

        /// <summary>
        /// Ghost manifolds
        /// </summary>
        public int ghostCount;

        /// <summary>
        /// The union closest pair has no collided point
        /// </summary>
        public bool missed;
    }
}
