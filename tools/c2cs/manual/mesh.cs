//@ b3GetMeshNodes
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3MeshNode[] b3GetMeshNodes(B3MeshData mesh)
        {
            return mesh.nodes;
        }
//@ b3GetMeshNodesWrite
//@ b3GetMeshVertices
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3[] b3GetMeshVertices(B3MeshData mesh)
        {
            return mesh.vertices;
        }
//@ b3GetMeshVerticesWrite
//@ b3GetMeshTriangles
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3MeshTriangle[] b3GetMeshTriangles(B3MeshData mesh)
        {
            return mesh.triangles;
        }
//@ b3GetMeshTrianglesWrite
//@ b3GetMeshMaterialIndices
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetMeshMaterialIndices(B3MeshData mesh)
        {
            return mesh.materialIndices;
        }
//@ b3GetMeshMaterialIndicesWrite
//@ b3GetMeshFlags
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetMeshFlags(B3MeshData mesh)
        {
            return mesh.flags;
        }
//@ b3GetMeshFlagsWrite
//@ b3GetMeshEdgeAngles
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte[] b3GetMeshEdgeAngles(B3MeshData mesh)
        {
            return mesh.edgeAngles;
        }
//@ b3GetMeshEdgeAnglesWrite
//@ b3GetMeshVertexFlags
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetMeshVertexFlags(B3MeshData mesh)
        {
            return mesh.vertexFlags;
        }
//@ b3GetMeshVertexFlagsWrite
//@ b3GetLeftChild@src/mesh.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly B3MeshNode b3GetLeftChild(ref readonly B3MeshNode node)
        {
            B3_ASSERT(b3IsLeaf(in node) == false);
            return ref Unsafe.Add(ref Unsafe.AsRef(in node), 1);
        }
//@ b3GetRightChild@src/mesh.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly B3MeshNode b3GetRightChild(ref readonly B3MeshNode node)
        {
            B3_ASSERT(b3IsLeaf(in node) == false);
            return ref Unsafe.Add(ref Unsafe.AsRef(in node), (int)node.data.asNode.childOffset);
        }
//@ b3GetLeftChildWrite@src/mesh.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3MeshNode b3GetLeftChildWrite(ref readonly B3MeshNode node)
        {
            return ref Unsafe.AsRef(in b3GetLeftChild(in node));
        }
//@ b3GetRightChildWrite@src/mesh.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3MeshNode b3GetRightChildWrite(ref readonly B3MeshNode node)
        {
            return ref Unsafe.AsRef(in b3GetRightChild(in node));
        }
//@ b3GetRoot@src/mesh.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly B3MeshNode b3GetRoot(B3MeshData mesh)
        {
            return ref mesh.nodes[0];
        }
//@ b3GetRootWrite@src/mesh.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3MeshNode b3GetRootWrite(B3MeshData mesh)
        {
            return ref mesh.nodes[0];
        }
//@ extra B3Meshes
        /// <summary>
        /// The approximate memory used by the mesh
        /// </summary>
        private static int b3GetMeshByteCount(B3MeshData mesh)
        {
            int byteCount = 120 + 32 * mesh.nodes.Length + 12 * mesh.vertices.Length + 14 * mesh.triangles.Length;
            byteCount += mesh.edgeAngles != null ? mesh.edgeAngles.Length : 0;
            byteCount += mesh.vertexFlags != null ? mesh.vertexFlags.Length : 0;
            byteCount += mesh.ringStarts != null ? 4 * mesh.ringStarts.Length : 0;
            byteCount += mesh.ringCliffCounts != null ? 2 * mesh.ringCliffCounts.Length : 0;
            byteCount += mesh.ringCodes != null ? 2 * mesh.ringCodes.Length : 0;
            return byteCount;
        }
//@ extra B3Meshes
        /// <summary>
        /// The type bits of a mesh leaf. The dynamic tree has another constant with this name.
        /// </summary>
        private const uint B3_LEAF_NODE = 3;
