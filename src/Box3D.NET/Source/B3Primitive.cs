// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3Primitive
    {
        public B3AABB aabb;
        public Vector3 center;
        public int triangleIndex;
        public B3FixedArray3<sbyte> binIndex;
    }
}
