// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// The sphere casts from the latest village step, for drawing
    /// </summary>
    public struct VillageCurtain
    {
        public VillageCast[] casts;
        public int castCount;
        public Vector3 translation;
        public float radius;
    }
}
