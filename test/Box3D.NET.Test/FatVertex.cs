// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;

namespace Box3D.NET.Test
{
    /// <summary>
    /// A vertex laid out the way a renderer would hand it over. The position sits off the
    /// front of the struct so a non-zero base offset gets exercised too.
    /// </summary>
    public struct FatVertex
    {
        public float weight;
        public Vector3 position;
        public B3FixedArray2<float> uv;
    }
}
