// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public struct B3HullWorkSizes
    {
        /// <summary>
        /// Input point count
        /// </summary>
        public int N;

        /// <summary>
        /// Output point limit
        /// </summary>
        public int M;
        public int vertexCapacity;
        public int edgeCapacity;
        public int faceCapacity;
        public int horizonCapacity;
        public int coneCapacity;
        public int mergedFacesCapacity;
        public int horizonStackCapacity;
        public ulong totalBytes;
        public ulong offsetVertex;
        public ulong offsetEdge;
        public ulong offsetFace;
        public ulong offsetHorizon;
        public ulong offsetCone;
        public ulong offsetMergedFaces;
        public ulong offsetHorizonStack;
        public ulong offsetShiftedPoints;
    }
}
