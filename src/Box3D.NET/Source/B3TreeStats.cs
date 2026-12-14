// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// These are performance results returned by dynamic tree queries.
    /// </summary>
    public struct B3TreeStats
    {
        /// <summary>
        /// Number of internal nodes visited during the query
        /// </summary>
        public int nodeVisits;

        /// <summary>
        /// Number of leaf nodes visited during the query
        /// </summary>
        public int leafVisits;
    }
}
