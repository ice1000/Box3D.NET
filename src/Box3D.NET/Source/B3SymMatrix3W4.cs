// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// Wide symmetric matrix3
    /// </summary>
    public struct B3SymMatrix3W4
    {
        public Vector128<float> cxx;
        public Vector128<float> cxy;
        public Vector128<float> cxz;
        public Vector128<float> cyy;
        public Vector128<float> cyz;
        public Vector128<float> czz;
    }
}
