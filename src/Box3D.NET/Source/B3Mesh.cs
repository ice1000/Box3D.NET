// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// This allows mesh data to be re-used with different scales.
    /// </summary>
    public struct B3Mesh
    {
        /// <summary>
        /// Immutable pointer to the mesh data.
        /// </summary>
        public B3MeshData data;

        /// <summary>
        /// This scale may be non-uniform and have negative components. However,
        /// no component may be very small in magnitude.
        /// </summary>
        public Vector3 scale;
    }
}
