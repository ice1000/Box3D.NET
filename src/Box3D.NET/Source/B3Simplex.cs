// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Simplex from the GJK algorithm
    /// </summary>
    public struct B3Simplex
    {
        /// <summary>
        /// vertices
        /// </summary>
        public B3FixedArray4<B3SimplexVertex> vertices;

        /// <summary>
        /// number of valid vertices
        /// </summary>
        public int count;
    }
}
