// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public class B3SpatialHash
    {
        public B3Array<B3VertexNode> nodes;
        public Vector3[] vertices;
        public int vertexCount;
        public ulong stride;
        public B3VertexMap vertexMap = new B3VertexMap();
        public float cellSize;
        public float tolerance;
    }
}
