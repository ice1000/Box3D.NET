// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Cached separating axis feature.
    /// </summary>
    public enum B3SeparatingFeature
    {
        b3_invalidAxis = 0,
        b3_backsideAxis,
        b3_faceAxisA,
        b3_faceAxisB,
        b3_edgePairAxis,
        b3_closestPointsAxis,

        /// <summary>
        /// These are for testing
        /// </summary>
        b3_manualFaceAxisA,
        b3_manualFaceAxisB,
        b3_manualEdgePairAxis,
    }
}
