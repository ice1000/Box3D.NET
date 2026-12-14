// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    public class B3QHVertex : B3QHListNode
    {
        /// <summary>
        /// Intrusive list link. Must be first so (b3QHVertex*)nodePtr is valid.
        /// </summary>
        public B3QHListNode link => this;
        public B3QHFace conflictFace;
        public Vector3 position;

        /// <summary>
        /// Index in the finalized hull, stamped during emit. B3_NULL_INDEX until then.
        /// </summary>
        public int finalIndex;
        public bool reachable;
    }
}
