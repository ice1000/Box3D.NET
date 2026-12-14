// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    /// <summary>
    /// Separates the two things a repeated hash can mean. Identical bytes repeating is normal, since
    /// distinct generator parameters can still bake to the same geometry. Distinct bytes sharing a hash
    /// is the failure this file exists to catch, so the invariant under test is that different content
    /// gets different digests, never that different parameters do.
    ///
    /// Zero doubles as "no collision", since the hash reserves that value. Results are read back only
    /// after teardown so a failing test does not also dump a leak and bury which condition broke.
    /// </summary>
    public struct HashEntry
    {
        public ulong hash;
        public int byteCount;
        public byte[] bytes;
    }
}
