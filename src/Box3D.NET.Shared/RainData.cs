// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public class RainData
    {
        public Group[] groups;
        public B3MeshData gridMesh;
        public B3MeshData torusMesh;
        public int columnCount;
        public int columnIndex;

        public void CopyFrom(RainData other)
        {
            groups = other.groups;
            gridMesh = other.gridMesh;
            torusMesh = other.torusMesh;
            columnCount = other.columnCount;
            columnIndex = other.columnIndex;
        }

        public RainData Clone()
        {
            RainData r = new RainData();
            r.CopyFrom(this);
            return r;
        }
    }
}
