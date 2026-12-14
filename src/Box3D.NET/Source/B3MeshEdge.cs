// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public struct B3MeshEdge
    {
        public int vertex1;
        public int vertex2;
        public int triangle1;
        public int triangle2;
        public ushort triangleCount;

        /// <summary>
        /// The index of an edge within the parent triangle: 0, 1, or 2. 0xFF is unset
        /// </summary>
        public byte triangleEdgeIndex1;
        public byte triangleEdgeIndex2;
    }
}
