// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public enum B3NeighborResult
    {
        /// <summary>
        /// Admit for flat edges.
        /// </summary>
        b3_neighborAdmit,

        /// <summary>
        /// Skip for convex edges.
        /// </summary>
        b3_neighborSkip,

        /// <summary>
        /// Snap for concave edges.
        /// </summary>
        b3_neighborSnap,

        /// <summary>
        /// Drop for a cliff.
        /// </summary>
        b3_neighborDrop,
    }
}
