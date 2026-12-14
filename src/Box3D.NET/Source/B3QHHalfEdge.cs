// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    public class B3QHHalfEdge
    {
        /// <summary>
        /// Edge ring (CCW) around the owning face. Not an external list.
        /// </summary>
        public B3QHHalfEdge prev;
        public B3QHHalfEdge next;
        public B3QHVertex origin;
        public B3QHFace face;
        public B3QHHalfEdge twin;

        /// <summary>
        /// Index in the finalized hull, stamped during emit. B3_NULL_INDEX until then.
        /// </summary>
        public int finalIndex;
    }
}
