// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Options for how a 2D hull is built.
    /// </summary>
    public enum B3Hull2DFlags
    {
        /// <summary>
        /// Keep collinear points.
        /// </summary>
        b3_hull2DKeepCollinear = 0x01,

        /// <summary>
        /// Only merge identical points.
        /// </summary>
        b3_hull2DExactMerge = 0x02,

        /// <summary>
        /// Order the output points by the input order.
        /// </summary>
        b3_hull2DIndexOrder = 0x04,
    }
}
