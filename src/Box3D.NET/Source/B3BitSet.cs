// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Bit set provides fast operations on large arrays of bits.
    /// </summary>
    public struct B3BitSet
    {
        public ulong[] bits;
        public uint blockCapacity;
        public uint blockCount;
    }
}
