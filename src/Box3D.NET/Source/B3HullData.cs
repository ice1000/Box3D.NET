// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A convex hull. The C version is a single block of memory with byte offsets to the arrays. Here the
    /// arrays are regular members.
    /// </summary>
    public class B3HullData
    {
        /// <summary>
        /// Version must be first and match B3_HULL_VERSION
        /// </summary>
        public ulong version;

        /// <summary>
        /// The hash of this hull, computed with the hash field set to zero
        /// </summary>
        public ulong hash;

        /// <summary>
        /// Axis-aligned box in local space
        /// </summary>
        public B3AABB aabb;

        /// <summary>
        /// Surface area, typically in squared meters
        /// </summary>
        public float surfaceArea;

        /// <summary>
        /// Volume, typically in cubic meters
        /// </summary>
        public float volume;

        /// <summary>
        /// The radius of the largest sphere at the center
        /// </summary>
        public float innerRadius;

        /// <summary>
        /// Local centroid
        /// </summary>
        public Vector3 center;

        /// <summary>
        /// The inertia tensor about the centroid
        /// </summary>
        public B3Matrix3 centralInertia;

        /// <summary>
        /// The vertex count
        /// </summary>
        public int vertexCount;

        /// <summary>
        /// This is the half-edge count (double the edge count)
        /// </summary>
        public int edgeCount;

        /// <summary>
        /// The number of faces
        /// </summary>
        public int faceCount;

        /// <summary>
        /// The size of the hull in bytes, as in the C version
        /// </summary>
        public int byteCount;

        public B3HullVertex[] vertices;

        public Vector3[] points;

        public B3HullHalfEdge[] edges;

        public B3Plane[] planes;

        public B3HullFace[] faces;

        /// <summary>
        /// Padded x, y, and z arrays
        /// </summary>
        public float[] soaVertices;

        /// <summary>
        /// Padded x, y, and z arrays
        /// </summary>
        public float[] soaNormals;

        /// <summary>
        /// The cosine of the angle between the faces of each edge
        /// </summary>
        public float[] edgeCosines;
    }
}
