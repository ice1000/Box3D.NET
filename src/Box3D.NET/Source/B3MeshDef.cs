// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// This is used to create a re-usable collision mesh. No pointers
    /// are held to this data in b3MeshData. So all this data can be temporary.
    /// </summary>
    public struct B3MeshDef
    {
        /// <summary>
        /// Triangle vertices.
        /// </summary>
        public Vector3[] vertices;

        /// <summary>
        /// Stride between vertices. Use 0 for contiguous vertices.
        /// </summary>
        public ulong stride;

        /// <summary>
        /// Triangle vertex indices. 3 for each triangle. CCW winding unless CW is indicated below.
        /// </summary>
        public int[] indices;

        /// <summary>
        /// Triangle material index. 1 per triangle. Indexes into b3ShapeDef::materials.
        /// This allows different run-time material data to be associated with different
        /// instances of this mesh.
        /// </summary>
        public byte[] materialIndices;

        /// <summary>
        /// Tolerance for vertex welding in length units.
        /// </summary>
        public float weldTolerance;

        /// <summary>
        /// The vertex count. Must be 3 or more.
        /// </summary>
        public int vertexCount;

        /// <summary>
        /// The triangle count. Must be 1 or more.
        /// </summary>
        public int triangleCount;

        /// <summary>
        /// Optionally weld nearby vertices.
        /// </summary>
        public bool weldVertices;

        /// <summary>
        /// Use the median split instead of SAH to speed up mesh creation. Good
        /// for meshes that are structured like a grid.
        /// </summary>
        public bool useMedianSplit;

        /// <summary>
        /// Compute triangle adjacency information using shared edges
        /// </summary>
        public bool identifyEdges;

        /// <summary>
        /// Input indices have clockWise winding order.
        /// </summary>
        public bool clockWiseWinding;
    }
}
