// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    /// <summary>
    /// Separate storage for tree leaves.
    /// </summary>
    public struct B3TreeProxy
    {
        /// <summary>
        /// User data is an index instead of void* because it is used internally as a shape index.
        /// </summary>
        public ulong userData;

        /// <summary>
        /// Category bits for collision filtering.
        /// </summary>
        public ulong categoryBits;

        /// <summary>
        /// The leaf node. B3_NULL_INDEX for a free proxy.
        /// </summary>
        public int node;

        /// <summary>
        /// Next free proxy.
        /// </summary>
        public int next;
    }
}
