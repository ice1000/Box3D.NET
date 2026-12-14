// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Counters that give details of the simulation size.
    /// @ingroup world
    /// </summary>
    public struct B3Counters
    {
        /// <summary>
        ///
        /// </summary>
        public long byteCount;

        /// <summary>
        ///
        /// </summary>
        public int bodyCount;

        /// <summary>
        ///
        /// </summary>
        public int shapeCount;

        /// <summary>
        ///
        /// </summary>
        public int contactCount;

        /// <summary>
        ///
        /// </summary>
        public int jointCount;

        /// <summary>
        ///
        /// </summary>
        public int islandCount;

        /// <summary>
        ///
        /// </summary>
        public int stackUsed;

        /// <summary>
        ///
        /// </summary>
        public int arenaCapacity;

        /// <summary>
        ///
        /// </summary>
        public int staticTreeHeight;

        /// <summary>
        ///
        /// </summary>
        public int treeHeight;

        /// <summary>
        ///
        /// </summary>
        public int satCallCount;

        /// <summary>
        ///
        /// </summary>
        public int satCacheHitCount;

        /// <summary>
        ///
        /// </summary>
        public int taskCount;

        /// <summary>
        ///
        /// </summary>
        public int enqueueCount;

        /// <summary>
        ///
        /// </summary>
        public B3FixedArray24<int> colorCounts;

        /// <summary>
        ///
        /// </summary>
        public B3FixedArray8<int> manifoldCounts;

        /// <summary>
        /// Number of contacts touched by the collide pass
        /// graph contacts + awake-set non-touching
        /// </summary>
        public int awakeContactCount;

        /// <summary>
        /// Number of contacts recycled in the most recent step.
        /// </summary>
        public int recycledContactCount;

        /// <summary>
        /// Maximum number of time of impact outer iterations
        /// </summary>
        public int distanceIterations;

        /// <summary>
        /// Maximum TOI push backs.
        /// </summary>
        public int pushBackIterations;

        /// <summary>
        /// Maximum TOI root solver iterations.
        /// </summary>
        public int rootIterations;
    }
}
