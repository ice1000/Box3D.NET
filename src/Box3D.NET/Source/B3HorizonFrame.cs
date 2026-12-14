// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Hulls;

namespace Box3D.NET
{
    /// <summary>
    /// One frame of the iterative horizon DFS. Replaces a recursive call to b3HullBuilder_BuildHorizon.
    /// </summary>
    public struct B3HorizonFrame
    {
        public B3QHFace face;

        /// <summary>
        /// ring termination sentinel
        /// </summary>
        public B3QHHalfEdge startEdge;

        /// <summary>
        /// next edge to process
        /// </summary>
        public B3QHHalfEdge edge;

        /// <summary>
        /// false until the first edge of this ring has been processed
        /// </summary>
        public bool started;
    }
}
