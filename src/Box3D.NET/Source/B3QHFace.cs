// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    public class B3QHFace : B3QHListNode
    {
        /// <summary>
        /// Intrusive list link. Must be first so (b3QHFace*)nodePtr is valid.
        /// </summary>
        public B3QHListNode link => this;
        public B3QHHalfEdge edge;
        public int mark;
        public float area;
        public B3Plane plane;
        public Vector3 centroid;
        public float maxConflictDistance;

        /// <summary>
        /// Sentinel head for this face's conflict list of b3QHVertex.
        /// </summary>
        public B3QHVertex conflictListHead = new B3QHVertex();

        /// <summary>
        /// Cached farthest conflict vertex (above b3HullBuilder::minOutside).
        /// NULL when no conflict above threshold; maxConflictDistance is then minOutside.
        /// </summary>
        public B3QHVertex maxConflict;

        /// <summary>
        /// Index in the finalized hull, stamped during emit. B3_NULL_INDEX until then.
        /// </summary>
        public int finalIndex;
        public bool flipped;
    }
}
