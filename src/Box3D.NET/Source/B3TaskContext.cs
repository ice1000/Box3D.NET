// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Per thread task storage
    /// </summary>
    public class B3TaskContext
    {
        public B3Arena arena = new B3Arena();

        /// <summary>
        /// Collect per thread sensor continuous hit events.
        /// </summary>
        public B3Array<B3SensorHit> sensorHits;

        /// <summary>
        /// Broad-phase pairs.
        /// </summary>
        public B3Array<ulong> pairKeys;

        /// <summary>
        /// These bits align with the b3ConstraintGraph::contactBlocks and signal a change in contact status
        /// </summary>
        public B3BitSet contactStateBitSet;

        /// <summary>
        /// These bits align with the joint id capacity and signal a change in contact status
        /// </summary>
        public B3BitSet jointStateBitSet;

        /// <summary>
        /// These bits align with the contact id capacity and signal a hit event.
        /// </summary>
        public B3BitSet hitEventBitSet;

        /// <summary>
        /// Fast-path flag: true when this worker set at least one bit in hitEventBitSet this step.
        /// </summary>
        public bool hasHitEvents;

        /// <summary>
        /// Used to put islands to sleep
        /// </summary>
        public B3BitSet awakeIslandBitSet;

        /// <summary>
        /// Per worker split island candidate
        /// </summary>
        public float splitSleepTime;
        public int splitIslandId;

        /// <summary>
        /// Profiling
        /// </summary>
        public int satCallCount;
        public int satCacheHitCount;
        public int distanceIterations;
        public int pushBackIterations;
        public int rootIterations;

        /// <summary>
        /// Number of contacts recycled this step (collide pass).
        /// </summary>
        public int recycledContactCount;
        public B3DebugPoint[] points = new B3DebugPoint[64];
        public int pointCount;
        public B3DebugLine[] lines = new B3DebugLine[64];
        public int lineCount;
        public B3FixedArray8<int> manifoldCounts;

        /// <summary>
        /// Prevent false sharing
        /// </summary>
        public byte[] cacheLine = new byte[64];
    }
}
