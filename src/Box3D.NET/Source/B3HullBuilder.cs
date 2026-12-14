// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Hulls;

namespace Box3D.NET
{
    /// <summary>
    /// All working memory for one hull build, carved from a single b3Alloc block.
    /// </summary>
    public class B3HullBuilder
    {
        public float tolerance;
        public float minRadius;
        public float minOutside;
        public Vector3 interiorPoint;

        /// <summary>
        /// List sentinels. Only the link is meaningful; other fields are unused.
        /// </summary>
        public B3QHVertex orphanedList = new B3QHVertex();
        public B3QHVertex vertexList = new B3QHVertex();
        public B3QHFace faceList = new B3QHFace();

        /// <summary>
        /// Bump-allocated pools with pointer-based free lists for faces and edges.
        /// </summary>
        public B3QHVertex[] vertexBase;
        public int vertexCapacity;
        public int vertexCount;
        public B3QHHalfEdge[] edgeBase;
        public int edgeCapacity;
        public int edgeCount;

        /// <summary>
        /// LIFO free list. Built with edge-&gt;next.
        /// </summary>
        public B3QHHalfEdge edgeFreeHead;
        public B3QHFace[] faceBase;
        public int faceCapacity;
        public int faceCount;

        /// <summary>
        /// LIFO free list. Built with face-&gt;link.next.
        /// </summary>
        public B3QHFace faceFreeHead;

        /// <summary>
        /// Reusable scratch buffers.
        /// </summary>
        public B3QHHalfEdge[] horizon;
        public int horizonCapacity;
        public int horizonCount;
        public B3QHFace[] cone;
        public int coneCapacity;
        public int coneCount;
        public B3QHFace[] mergedFaces;
        public int mergedFacesCapacity;
        public int mergedFacesCount;

        /// <summary>
        /// DFS stack used by the iterative b3HullBuilder_BuildHorizon. Depth bounded by live faces.
        /// </summary>
        public B3HorizonFrame[] horizonStack;
        public int horizonStackCapacity;

        /// <summary>
        /// Final counts of the constructed hull (vertexList / faceList / half-edges around faces).
        /// </summary>
        public int finalVertexCount;
        public int finalHalfEdgeCount;
        public int finalFaceCount;
        public bool failed;
    }
}
