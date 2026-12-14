// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Simplex vertex for debugging the GJK algorithm
    /// </summary>
    public struct B3SimplexVertex
    {
        /// <summary>
        /// support point in proxyA
        /// </summary>
        public Vector3 wA;

        /// <summary>
        /// support point in proxyB
        /// </summary>
        public Vector3 wB;

        /// <summary>
        /// wB - wA
        /// </summary>
        public Vector3 w;

        /// <summary>
        /// barycentric coordinates
        /// </summary>
        public float a;

        /// <summary>
        /// wA index
        /// </summary>
        public int indexA;

        /// <summary>
        /// wB index
        /// </summary>
        public int indexB;
    }
}
