// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// Local state and 24 bits per draw, which the global 15 bit generator in utils.h does not give
    /// </summary>
    public struct OracleRandom
    {
        public uint state;
    }
}
