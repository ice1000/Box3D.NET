// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using static Box3D.NET.B3Buffers;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// The union of the triangles near the hull. Depends only on the pose, not on the collider.
    /// </summary>
    public class OracleReference
    {
        /// <summary>
        /// Distance between the hull and the mesh
        /// </summary>
        public float distance;
        public Vector3 closestMeshPoint;
        public Vector3 closestHullPoint;
        public OraclePair[] pairs = b3Alloc<OraclePair>(256);
        public int pairCount;
    }
}
