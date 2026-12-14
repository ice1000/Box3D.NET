// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A local manifold with no dynamic information. Used by b3Collide functions.
    /// </summary>
    public struct B3LocalManifold
    {
        /// <summary>
        /// Local normal in frame A.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The triangle normal.
        /// </summary>
        public Vector3 triangleNormal;

        /// <summary>
        /// The manifold points. From a point buffer.
        /// </summary>
        public B3Slice<B3LocalManifoldPoint> points;

        /// <summary>
        /// The number of manifold points. Only bounded by the buffer capacity.
        /// </summary>
        public int pointCount;

        /// <summary>
        /// The index of the triangle.
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// The triangle feature involved.
        /// </summary>
        public B3TriangleFeature feature;
    }
}
