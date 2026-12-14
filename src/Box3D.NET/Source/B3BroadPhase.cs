// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Buffers;

namespace Box3D.NET
{
    /// <summary>
    /// The broad-phase is used for computing pairs and performing volume queries and ray casts.
    /// This broad-phase does not persist pairs. Instead, this reports potentially new pairs.
    /// It is up to the client to consume the new pairs and to track subsequent overlap.
    /// </summary>
    public class B3BroadPhase
    {
        /// <summary>
        /// One tree for each body type.
        /// </summary>
        public B3DynamicTree[] trees = b3Alloc<B3DynamicTree>(3);

        /// <summary>
        /// The moved siblings gathered from the dynamic body tree.
        /// </summary>
        public int[] movedSiblings;
        public B3CrossContext crossContext;

        /// <summary>
        /// Tracks shape pairs that have a b3Contact
        /// todo pairSet can grow quite large on the first time step and remain large
        /// </summary>
        public B3HashSet pairSet;

        public void CopyFrom(B3BroadPhase other)
        {
            for (int i = 0; i < trees.Length; ++i)
            {
                trees[i].CopyFrom(other.trees[i]);
            }
            movedSiblings = other.movedSiblings;
            crossContext = other.crossContext;
            pairSet = other.pairSet;
        }

        public B3BroadPhase Clone()
        {
            B3BroadPhase r = new B3BroadPhase();
            r.CopyFrom(this);
            return r;
        }
    }
}
