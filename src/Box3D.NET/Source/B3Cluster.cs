// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3Cluster
    {
        public Vector3 manifoldNormal;
        public Vector3 triangleNormal;
        public B3Slice<B3LocalManifoldPoint> points;
        public int pointCapacity;
        public int pointCount;
    }
}
