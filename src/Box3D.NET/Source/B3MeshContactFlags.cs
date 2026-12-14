// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// This gives debug information about how a contact point was generated.
    /// </summary>
    public enum B3MeshContactFlags
    {
        /// <summary>
        /// Normal is a hull face normal.
        /// </summary>
        b3_meshContactHullFace = 0x01,

        /// <summary>
        /// The normal is snapped to the triangle normal.
        /// </summary>
        b3_meshContactSnapped = 0x02,

        /// <summary>
        /// The contact is considered deep (2 * linear slop).
        /// </summary>
        b3_meshContactDeep = 0x04,
    }
}
