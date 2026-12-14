// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Half-edge for hull data structure
    /// </summary>
    public struct B3HullHalfEdge
    {
        /// <summary>
        /// Next edge index CCW
        /// </summary>
        public byte next;

        /// <summary>
        /// Twin edge index
        /// </summary>
        public byte twin;

        /// <summary>
        /// index of origin vertex and point
        /// </summary>
        public byte origin;

        /// <summary>
        /// Face to the left of this edge
        /// </summary>
        public byte face;
    }
}
