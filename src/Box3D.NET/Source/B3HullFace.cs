// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A hull face. Hulls use a half-edge data structure, so a face
    /// can be determined from a single half-edge index.
    /// </summary>
    public struct B3HullFace
    {
        /// <summary>
        /// An arbitrary half-edge on this face
        /// </summary>
        public byte edge;
    }
}
