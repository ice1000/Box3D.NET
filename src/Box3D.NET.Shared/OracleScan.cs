// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public struct OracleScan
    {
        /// <summary>
        /// Separated poses
        /// </summary>
        public int validCount;

        /// <summary>
        /// Poses with a ghost manifold, without and with ghost handling
        /// </summary>
        public int rawGhostPoses;
        public int ghostPoses;

        /// <summary>
        /// Poses where ghost handling lost the closest pair
        /// </summary>
        public int missedPoses;

        /// <summary>
        /// Pose indices, -1 for none
        /// </summary>
        public int firstGhost;
        public int firstMissed;
    }
}
