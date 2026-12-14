//@ b3GetHullVertices
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3HullVertex[] b3GetHullVertices(B3HullData hull)
        {
            return hull.vertices;
        }
//@ b3GetHullPoints
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3[] b3GetHullPoints(B3HullData hull)
        {
            return hull.points;
        }
//@ b3GetHullEdges
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3HullHalfEdge[] b3GetHullEdges(B3HullData hull)
        {
            return hull.edges;
        }
//@ b3GetHullPlanes
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Plane[] b3GetHullPlanes(B3HullData hull)
        {
            return hull.planes;
        }
//@ b3GetHullFaces
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3HullFace[] b3GetHullFaces(B3HullData hull)
        {
            return hull.faces;
        }
//@ b3GetHullSoaVertices
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float[] b3GetHullSoaVertices(B3HullData hull)
        {
            return hull.soaVertices;
        }
//@ b3GetHullSoaNormals
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float[] b3GetHullSoaNormals(B3HullData hull)
        {
            return hull.soaNormals;
        }
//@ b3GetHullEdgeCosines
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float[] b3GetHullEdgeCosines(B3HullData hull)
        {
            return hull.edgeCosines;
        }
//@ b3GetHullPointsWrite
//@ b3GetHullPlanesWrite
//@ b3GetHullVerticesWrite
//@ b3GetHullEdgesWrite
//@ b3GetHullSoaVerticesWrite
//@ b3GetHullSoaNormalsWrite
//@ b3CloneHull
        public static B3HullData b3CloneHull(B3HullData hull)
        {
            if (hull == null || b3IsValidHull(hull) == false)
            {
                return null;
            }

            return b3CopyHull(hull);
        }
//@ b3CompareHullData
        public static bool b3CompareHullData(B3HullData hull1, B3HullData hull2)
        {
            return b3CompareHulls(hull1, hull2);
        }
//@ extra B3Hulls
        public static ulong b3HullMapByteCount(B3HullMap map)
        {
            return (ulong)b3HullMap_bucket_count(map) * 16;
        }
//@ b3HullBuilder_Init
        public static void b3HullBuilder_Init(B3HullBuilder b, in B3HullWorkSizes s)
        {
            b3QHList_Init(b.orphanedList.link);
            b3QHList_Init(b.vertexList.link);
            b3QHList_Init(b.faceList.link);

            b.vertexBase = b3Alloc<B3QHVertex>(s.vertexCapacity);
            b.vertexCapacity = s.vertexCapacity;

            b.edgeBase = b3Alloc<B3QHHalfEdge>(s.edgeCapacity);
            b.edgeCapacity = s.edgeCapacity;

            b.faceBase = b3Alloc<B3QHFace>(s.faceCapacity);
            b.faceCapacity = s.faceCapacity;

            b.horizon = new B3QHHalfEdge[s.horizonCapacity];
            b.horizonCapacity = s.horizonCapacity;

            b.cone = new B3QHFace[s.coneCapacity];
            b.coneCapacity = s.coneCapacity;

            b.mergedFaces = new B3QHFace[s.mergedFacesCapacity];
            b.mergedFacesCapacity = s.mergedFacesCapacity;

            b.horizonStack = b3Alloc<B3HorizonFrame>(s.horizonStackCapacity);
            b.horizonStackCapacity = s.horizonStackCapacity;
        }
//@ s_boxHull
        // Constant template box (vertex/edge/face/topology). b3MakeTransformedBoxHull copies and
        // fills in the runtime-dependent fields (boxPoints, boxPlanes, aabb, mass properties, hash).
        private static readonly B3BoxHull s_boxHull = b3CreateBoxTemplate();

        private static B3BoxHull b3CreateBoxTemplate()
        {
            B3BoxHull box = new B3BoxHull();
            box.@base.version = B3_HULL_VERSION;
            box.@base.byteCount = 696;
            box.@base.vertexCount = 8;
            box.@base.edgeCount = 24;
            box.@base.faceCount = 6;

            ReadOnlySpan<byte> vertexEdges = [8, 1, 0, 9, 13, 3, 5, 11];
            for (int i = 0; i < 8; ++i)
            {
                box.boxVertices[i].edge = vertexEdges[i];
            }

            // next, twin, origin, face
            ReadOnlySpan<byte> edges =
            [
                2, 1, 2, 0, 17, 0, 1, 5, 4, 3, 1, 0, 20, 2, 5, 3,
                6, 5, 5, 0, 23, 4, 6, 4, 0, 7, 6, 0, 18, 6, 2, 2,
                10, 9, 0, 1, 21, 8, 3, 5, 12, 11, 3, 1, 16, 10, 7, 2,
                14, 13, 7, 1, 19, 12, 4, 4, 8, 15, 4, 1, 22, 14, 0, 3,
                7, 17, 3, 2, 9, 16, 2, 5, 11, 19, 6, 2, 5, 18, 7, 4,
                15, 21, 1, 3, 1, 20, 0, 5, 3, 23, 4, 3, 13, 22, 5, 4,
            ];
            for (int i = 0; i < 24; ++i)
            {
                box.boxEdges[i] = new B3HullHalfEdge { next = edges[4 * i], twin = edges[4 * i + 1], origin = edges[4 * i + 2], face = edges[4 * i + 3] };
            }

            ReadOnlySpan<byte> faceEdges = [0, 8, 16, 20, 19, 21];
            for (int i = 0; i < 6; ++i)
            {
                box.boxFaces[i].edge = faceEdges[i];
            }

            return box;
        }
//@ extra B3Hulls
        /// <summary>
        /// The size of the hull in the C version
        /// </summary>
        private static int b3GetHullByteCount(int vertexCount, int edgeCount, int faceCount)
        {
            int soaVertexCount = b3GetHullSoaStride(vertexCount);
            int soaNormalCount = b3GetHullSoaStride(faceCount);
            ulong byteCount = 152 + b3AlignUp8((ulong)(vertexCount)) + b3AlignUp8((ulong)(12 * vertexCount)) + b3AlignUp8((ulong)(4 * edgeCount)) + b3AlignUp8((ulong)(16 * faceCount)) +
                              b3AlignUp8((ulong)(faceCount)) + b3AlignUp8((ulong)(12 * soaVertexCount)) + b3AlignUp8((ulong)(12 * soaNormalCount)) + b3AlignUp8((ulong)(4 * (edgeCount / 2)));
            return (int)byteCount;
        }
