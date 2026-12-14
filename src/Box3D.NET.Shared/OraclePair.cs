// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public class OraclePair
    {
        public int triangleIndex;
        public B3FixedArray3<Vector3> vertices;
        public Vector3 faceNormal;
        public Vector3 meshPoint;
        public Vector3 hullPoint;
        public Vector3 normal;
        public float distance;
        public bool owned;

        /// <summary>
        /// Triangle index of a closer triangle containing the mesh point, or -1
        /// </summary>
        public int dominatedBy;

        public void CopyFrom(OraclePair other)
        {
            triangleIndex = other.triangleIndex;
            vertices = other.vertices;
            faceNormal = other.faceNormal;
            meshPoint = other.meshPoint;
            hullPoint = other.hullPoint;
            normal = other.normal;
            distance = other.distance;
            owned = other.owned;
            dominatedBy = other.dominatedBy;
        }

        public OraclePair Clone()
        {
            OraclePair r = new OraclePair();
            r.CopyFrom(this);
            return r;
        }
    }
}
