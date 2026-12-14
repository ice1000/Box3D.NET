// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3WeldData
    {
        public Vector3[] srcVertices;
        public int[] srcIndices;
        public Vector3[] dstVertices;
        public int[] dstIndices;
        public int vertexCount;
        public int indexCount;
        public ulong stride;
    }
}
