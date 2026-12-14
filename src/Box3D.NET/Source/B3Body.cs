// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    /// <summary>
    /// Body organizational details that are not used in the solver.
    /// </summary>
    public class B3Body
    {
        public object userData;

        /// <summary>
        /// index of solver set stored in b3World
        /// may be B3_NULL_INDEX
        /// </summary>
        public int setIndex;

        /// <summary>
        /// body sim and state index within set
        /// may be B3_NULL_INDEX
        /// </summary>
        public int localIndex;

        /// <summary>
        /// [31 : contactId | 1 : edgeIndex]
        /// </summary>
        public int headContactKey;
        public int contactCount;

        /// <summary>
        /// todo maybe move this to the body sim
        /// </summary>
        public int headShapeId;
        public int shapeCount;
        public int headChainId;

        /// <summary>
        /// [31 : jointId | 1 : edgeIndex]
        /// </summary>
        public int headJointKey;
        public int jointCount;

        /// <summary>
        /// All enabled dynamic and kinematic bodies are in an island.
        /// </summary>
        public int islandId;

        /// <summary>
        /// Index into the island's bodies array for O(1) swap-removal.
        /// B3_NULL_INDEX when not in an island.
        /// </summary>
        public int islandIndex;
        public float sleepThreshold;
        public float sleepTime;
        public float sleepVelocity;
        public float safetyFactor;
        public float mass;

        /// <summary>
        /// this is used to adjust the fellAsleep flag in the body move array
        /// </summary>
        public int bodyMoveIndex;
        public int id;

        /// <summary>
        /// b3BodyFlags
        /// </summary>
        public uint flags;
        public uint nameId;
        public B3BodyType type;

        /// <summary>
        /// This is monotonically advanced when a body is allocated in this slot
        /// Used to check for invalid b3BodyId
        /// </summary>
        public ushort generation;
    }
}
