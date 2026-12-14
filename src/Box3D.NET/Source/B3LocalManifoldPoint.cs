// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A local manifold point and normal in frame A.
    /// </summary>
    public struct B3LocalManifoldPoint
    {
        /// <summary>
        /// Local point in frame A.
        /// </summary>
        public Vector3 point;

        /// <summary>
        /// The contact point separation. Negative for overlap.
        /// </summary>
        public float separation;

        /// <summary>
        /// The feature pair for this point.
        /// </summary>
        public B3FeaturePair pair;

        /// <summary>
        /// The triangle index when collide with a mesh or height-field.
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// b3TriangleFeature
        /// </summary>
        public byte triangleFeature;

        /// <summary>
        /// b3MeshContactFlags
        /// </summary>
        public byte meshFlags;
    }
}
