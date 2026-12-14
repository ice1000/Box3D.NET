// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public struct WheelContact
    {
        public bool hit;

        /// <summary>
        /// The disc began inside the ground and a ray found the surface instead
        /// </summary>
        public bool overlapped;
        public B3BodyId groundId;
        public B3Pos point;
        public Vector3 normal;
    }
}
