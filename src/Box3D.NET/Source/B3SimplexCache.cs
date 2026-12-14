// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Used to warm start the GJK simplex. If you call this function multiple times with nearby
    /// transforms this might improve performance. Otherwise you can zero initialize this.
    /// The distance cache must be initialized to zero on the first call.
    /// Users should generally just zero initialize this structure for each call.
    /// </summary>
    public struct B3SimplexCache
    {
        /// <summary>
        /// Value use to compare length, area, volume of two simplexes.
        /// </summary>
        public float metric;

        /// <summary>
        /// The number of stored simplex points
        /// </summary>
        public ushort count;

        /// <summary>
        /// The cached simplex indices on shape A
        /// </summary>
        public B3FixedArray4<byte> indexA;

        /// <summary>
        /// The cached simplex indices on shape B
        /// </summary>
        public B3FixedArray4<byte> indexB;
    }
}
