// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Efficient box hull
    /// </summary>
    public class B3BoxHull
    {
        /// <summary>
        /// The embedded hull. Pass this to functions that take a hull.
        /// </summary>
        public B3HullData @base;

        public B3BoxHull()
        {
            @base = new B3HullData
            {
                vertices = new B3HullVertex[8],
                points = new Vector3[8],
                edges = new B3HullHalfEdge[24],
                planes = new B3Plane[6],
                faces = new B3HullFace[6],
                soaVertices = new float[24],
                soaNormals = new float[24],
                edgeCosines = new float[12],
            };
        }

        public B3HullVertex[] boxVertices => @base.vertices;
        public Vector3[] boxPoints => @base.points;
        public B3HullHalfEdge[] boxEdges => @base.edges;
        public B3Plane[] boxPlanes => @base.planes;
        public B3HullFace[] boxFaces => @base.faces;
        public Span<float> vx => @base.soaVertices.AsSpan(0, 8);
        public Span<float> vy => @base.soaVertices.AsSpan(8, 8);
        public Span<float> vz => @base.soaVertices.AsSpan(16, 8);
        public Span<float> nx => @base.soaNormals.AsSpan(0, 8);
        public Span<float> ny => @base.soaNormals.AsSpan(8, 8);
        public Span<float> nz => @base.soaNormals.AsSpan(16, 8);
        public float[] edgeCosines => @base.edgeCosines;

        public void CopyFrom(B3BoxHull other)
        {
            @base = B3Blobs.b3CopyHull(other.@base);
        }

        public B3BoxHull Clone()
        {
            B3BoxHull r = new B3BoxHull();
            r.CopyFrom(this);
            return r;
        }
    }
}
