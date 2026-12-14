// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    /// <summary>
    /// Map from b3JointId to b3Joint in the solver sets
    /// </summary>
    public class B3Joint
    {
        public object userData;

        /// <summary>
        /// index of simulation set stored in b3World
        /// B3_NULL_INDEX when slot is free
        /// </summary>
        public int setIndex;

        /// <summary>
        /// index into the constraint graph color array, may be B3_NULL_INDEX for sleeping/disabled joints
        /// B3_NULL_INDEX when slot is free
        /// </summary>
        public int colorIndex;

        /// <summary>
        /// joint index within set or graph color
        /// B3_NULL_INDEX when slot is free
        /// </summary>
        public int localIndex;
        public B3FixedArray2<B3JointEdge> edges;
        public int jointId;
        public int islandId;

        /// <summary>
        /// Index into the island's joints array for O(1) swap-removal.
        /// B3_NULL_INDEX when not in an island.
        /// </summary>
        public int islandIndex;
        public float drawScale;
        public B3JointType type;

        /// <summary>
        /// This is monotonically advanced when a body is allocated in this slot
        /// Used to check for invalid b3JointId
        /// </summary>
        public ushort generation;
        public bool collideConnected;
    }
}
