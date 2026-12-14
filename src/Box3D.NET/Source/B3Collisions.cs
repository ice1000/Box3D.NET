// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;

namespace Box3D.NET
{
    public static class B3Collisions
    {
        /// <summary>
        /// Get proxy user data
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong b3DynamicTree_GetUserData(B3DynamicTree tree, int proxyId)
        {
            return tree.proxies[proxyId].userData;
        }

        /// <summary>
        /// Get the AABB of a proxy
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3DynamicTree_GetAABB(B3DynamicTree tree, int proxyId)
        {
            return tree.nodes[tree.proxies[proxyId].node].aabb;
        }

        /// <summary>
        /// Get read only hull vertices.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3HullVertex[] b3GetHullVertices(B3HullData hull)
        {
            return hull.vertices;
        }

        /// <summary>
        /// Get read only hull points.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3[] b3GetHullPoints(B3HullData hull)
        {
            return hull.points;
        }

        /// <summary>
        /// Get read only hull half edges.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3HullHalfEdge[] b3GetHullEdges(B3HullData hull)
        {
            return hull.edges;
        }

        /// <summary>
        /// Get read only hull planes.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Plane[] b3GetHullPlanes(B3HullData hull)
        {
            return hull.planes;
        }

        /// <summary>
        /// Get read only hull faces.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3HullFace[] b3GetHullFaces(B3HullData hull)
        {
            return hull.faces;
        }

        /// <summary>
        /// Get read only SOA vertices. This is an array of vertices with all x values,
        /// y values, and z values as separate arrays. The array lengths are padded to
        /// a multiple of 8. The padded values are repeats of the first value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float[] b3GetHullSoaVertices(B3HullData hull)
        {
            return hull.soaVertices;
        }

        /// <summary>
        /// Get read only SOA unit normal vectors. This is an array of normals with all x values,
        /// y values, and z values as separate arrays. The array lengths are padded to
        /// a multiple of 8. The padded values are 0.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float[] b3GetHullSoaNormals(B3HullData hull)
        {
            return hull.soaNormals;
        }

        /// <summary>
        /// Get the dot products of the two adjacent face normals for each full edge.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float[] b3GetHullEdgeCosines(B3HullData hull)
        {
            return hull.edgeCosines;
        }

        /// <summary>
        /// Get read only mesh BVH nodes.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3MeshNode[] b3GetMeshNodes(B3MeshData mesh)
        {
            return mesh.nodes;
        }

        /// <summary>
        /// Get read only mesh vertices.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3[] b3GetMeshVertices(B3MeshData mesh)
        {
            return mesh.vertices;
        }

        /// <summary>
        /// Get read only mesh triangles.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3MeshTriangle[] b3GetMeshTriangles(B3MeshData mesh)
        {
            return mesh.triangles;
        }

        /// <summary>
        /// Get read only mesh materials. The count is equal to the triangle count.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetMeshMaterialIndices(B3MeshData mesh)
        {
            return mesh.materialIndices;
        }

        /// <summary>
        /// Get read only mesh flags. The count is equal to the triangle count.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetMeshFlags(B3MeshData mesh)
        {
            return mesh.flags;
        }

        /// <summary>
        /// Get read only quantized angles between neighboring triangle normals.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte[] b3GetMeshEdgeAngles(B3MeshData mesh)
        {
            return mesh.edgeAngles;
        }

        /// <summary>
        /// Get read only vertex flags.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetMeshVertexFlags(B3MeshData mesh)
        {
            return mesh.vertexFlags;
        }

        /// <summary>
        /// Get read only compressed heights. One uint16_t per grid point.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort[] b3GetHeightFieldCompressedHeights(B3HeightFieldData hf)
        {
            return hf.heights;
        }

        /// <summary>
        /// Get read only material indices. One uint8_t per cell.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetHeightFieldMaterialIndices(B3HeightFieldData hf)
        {
            return hf.materialIndices;
        }

        /// <summary>
        /// Get read only triangle flags. One uint8_t per triangle.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetHeightFieldFlags(B3HeightFieldData hf)
        {
            return hf.flags;
        }
    }
}
