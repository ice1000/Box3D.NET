// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A triangle mesh with a bounding volume hierarchy. The C version is a single block of memory with byte
    /// offsets to the arrays. Here the arrays are regular members.
    /// </summary>
    public class B3MeshData
    {
        /// <summary>
        /// Version must be first and match B3_MESH_VERSION
        /// </summary>
        public ulong version;

        /// <summary>
        /// The hash of this mesh, computed with the hash field set to zero
        /// </summary>
        public ulong hash;

        /// <summary>
        /// The size of the mesh in bytes, as in the C version
        /// </summary>
        public int byteCount;

        /// <summary>
        /// Local axis-aligned box
        /// </summary>
        public B3AABB bounds;

        /// <summary>
        /// Combined surface area of all triangles (single-sided)
        /// </summary>
        public float surfaceArea;

        /// <summary>
        /// The height of the bounding volume hierarchy
        /// </summary>
        public int treeHeight;

        /// <summary>
        /// The number of degenerate triangles that were dropped
        /// </summary>
        public int degenerateCount;

        public int nodeCount;

        public int vertexCount;

        public int triangleCount;

        public int materialCount;

        public B3MeshNode[] nodes;

        public Vector3[] vertices;

        public B3MeshTriangle[] triangles;

        public byte[] materialIndices;

        public byte[] flags;

        /// <summary>
        /// Null if edges are not identified
        /// </summary>
        public sbyte[] edgeAngles;

        /// <summary>
        /// Null if edges are not identified
        /// </summary>
        public byte[] vertexFlags;

        /// <summary>
        /// The first ring entry of each vertex with an extra end marker. Null if edges are not identified.
        /// </summary>
        public int[] ringStarts;

        /// <summary>
        /// The number of cliff entries at the end of the ring of each vertex
        /// </summary>
        public ushort[] ringCliffCounts;

        public ushort[] ringCodes;
    }
}
