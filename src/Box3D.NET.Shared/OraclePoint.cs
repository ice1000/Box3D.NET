// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public struct OraclePoint
    {
        public Vector3 point;

        /// <summary>
        /// Closest point on the point's triangle
        /// </summary>
        public Vector3 meshPoint;
        public Vector3 normal;

        /// <summary>
        /// Geometric separation, without the mesh rest offset the collider subtracts
        /// </summary>
        public float separation;
        public int triangleIndex;
        public OracleVerdict verdict;
    }
}
