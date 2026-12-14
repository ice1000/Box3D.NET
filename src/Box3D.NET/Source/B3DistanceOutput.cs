// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Distances;

namespace Box3D.NET
{
    /// <summary>
    /// Output for b3ShapeDistance
    /// </summary>
    public struct B3DistanceOutput
    {
        /// <summary>
        /// Closest point on shapeA, in shape A's frame
        /// </summary>
        public Vector3 pointA;

        /// <summary>
        /// Closest point on shapeB, in shape A's frame
        /// </summary>
        public Vector3 pointB;

        /// <summary>
        /// A to B normal in shape A's frame. Invalid if distance is zero.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The final distance, zero if overlapped
        /// </summary>
        public float distance;

        /// <summary>
        /// Number of GJK iterations used
        /// </summary>
        public int iterations;

        /// <summary>
        /// The number of simplexes stored in the simplex array
        /// </summary>
        public int simplexCount;
    }
}
