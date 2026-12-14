// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public struct GhostReport
    {
        public B3Pos point;
        public Vector3 normal;
        public float separation;
        public float impulse;
    }
}
