// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// The closest points between to segments or infinite lines.
    /// </summary>
    public struct B3SegmentDistanceResult
    {
        public Vector3 point1;
        public float fraction1;
        public Vector3 point2;
        public float fraction2;
    }
}
