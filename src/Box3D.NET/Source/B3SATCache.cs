// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Separating axis test cache. Provides temporal acceleration of collision routines.
    /// </summary>
    public struct B3SATCache
    {
        /// <summary>
        /// The separation when the cache is populated. Negative for overlap.
        /// </summary>
        public float separation;

        /// <summary>
        /// b3SeparatingFeature.
        /// </summary>
        public byte type;

        /// <summary>
        /// Index of the feature on shape A.
        /// </summary>
        public byte indexA;

        /// <summary>
        /// Index of the feature on shape B.
        /// </summary>
        public byte indexB;

        /// <summary>
        /// Was the cache re-used?
        /// </summary>
        public byte hit;
    }
}
