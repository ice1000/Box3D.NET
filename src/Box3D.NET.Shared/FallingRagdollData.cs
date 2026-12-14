// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using static Box3D.NET.B3Buffers;

namespace Box3D.NET.Shared
{
    public class FallingRagdollData
    {
        public RagdollGroup[] groups = b3Alloc<RagdollGroup>(4);
        public B3MeshData gridMesh;
        public B3MeshData torusMesh;
        public int columnCount;
        public int columnIndex;
        public int stepCount;
        public int sleepStep;
        public uint hash;
    }
}
