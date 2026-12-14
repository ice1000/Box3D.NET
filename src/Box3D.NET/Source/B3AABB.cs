// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Axis aligned bounding box.
    /// </summary>
    public struct B3AABB
    {
        public Vector3 lowerBound;
        public Vector3 upperBound;
    }
}
