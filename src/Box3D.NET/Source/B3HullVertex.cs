// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A hull vertex. Identified by a half-edge with this vertex as its tail.
    /// </summary>
    public struct B3HullVertex
    {
        /// <summary>
        /// A half-edge that has this vertex as the origin
        /// Can be used along with edge twins and winding order
        /// to traverse all the edges connected to this vertex.
        /// </summary>
        public byte edge;
    }
}
