// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    public struct HashProbe
    {
        public B3HashSet set;
        public HashEntry[] entries;
        public int count;
        public int capacity;
        public ulong collision;
        public int duplicates;
        public bool sawZero;
        public bool overflow;
    }
}
