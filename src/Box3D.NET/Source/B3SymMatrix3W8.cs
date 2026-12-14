// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// Wide symmetric matrix3
    /// </summary>
    public struct B3SymMatrix3W8
    {
        public Vector256<float> cxx;
        public Vector256<float> cxy;
        public Vector256<float> cxz;
        public Vector256<float> cyy;
        public Vector256<float> cyz;
        public Vector256<float> czz;
    }
}
