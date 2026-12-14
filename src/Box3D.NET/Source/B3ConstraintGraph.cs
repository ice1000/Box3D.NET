// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Buffers;

namespace Box3D.NET
{
    public class B3ConstraintGraph
    {
        /// <summary>
        /// including overflow at the end
        /// </summary>
        public B3GraphColor[] colors = b3Alloc<B3GraphColor>(24);

        public void CopyFrom(B3ConstraintGraph other)
        {
            for (int i = 0; i < colors.Length; ++i)
            {
                colors[i].CopyFrom(other.colors[i]);
            }
        }

        public B3ConstraintGraph Clone()
        {
            B3ConstraintGraph r = new B3ConstraintGraph();
            r.CopyFrom(this);
            return r;
        }
    }
}
