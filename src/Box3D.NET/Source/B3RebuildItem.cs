// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Temporary data used to track the rebuild of a tree node.
    /// </summary>
    public struct B3RebuildItem
    {
        /// <summary>
        /// Where this node is written and the pair its children go in.
        /// </summary>
        public int nodeIndex;
        public int pair;
        public int childCount;

        /// <summary>
        /// Leaf indices
        /// </summary>
        public int startIndex;
        public int splitIndex;
        public int endIndex;
    }
}
