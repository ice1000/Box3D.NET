// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// An AABB in two SIMD registers. The last lane of each is unused.
    /// </summary>
    public struct B3AABBV
    {
        public Vector128<float> lower;
        public Vector128<float> upper;
    }
}
