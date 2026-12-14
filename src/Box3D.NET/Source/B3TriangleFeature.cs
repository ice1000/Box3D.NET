// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Cached triangle feature.
    /// </summary>
    public enum B3TriangleFeature
    {
        b3_featureNone = 0,
        b3_featureTriangleFace,
        b3_featureHullFace,

        /// <summary>
        /// v1-v2
        /// </summary>
        b3_featureEdge1,

        /// <summary>
        /// v2-v3
        /// </summary>
        b3_featureEdge2,

        /// <summary>
        /// v3-v1
        /// </summary>
        b3_featureEdge3,
        b3_featureVertex1,
        b3_featureVertex2,
        b3_featureVertex3,
    }
}
