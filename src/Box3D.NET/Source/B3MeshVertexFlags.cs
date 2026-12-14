// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Mesh vertex flags. Used for ghost collision handling.
    /// </summary>
    public enum B3MeshVertexFlags
    {
        /// <summary>
        /// All edges are flat.
        /// </summary>
        b3_flatVertex = 0x01,

        /// <summary>
        /// Any edge is concave.
        /// </summary>
        b3_concaveVertex = 0x02,
    }
}
