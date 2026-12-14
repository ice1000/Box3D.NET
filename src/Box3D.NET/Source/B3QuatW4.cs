// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// Wide quaternion
    /// </summary>
    public struct B3QuatW4
    {
        public B3Vec3W4 V;
        public Vector128<float> S;
    }
}
