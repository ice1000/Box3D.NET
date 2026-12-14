// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// Wide quaternion
    /// </summary>
    public struct B3QuatW8
    {
        public B3Vec3W8 V;
        public Vector256<float> S;
    }
}
