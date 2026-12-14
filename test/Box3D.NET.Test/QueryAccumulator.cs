// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    public class QueryAccumulator
    {
        public B3FixedArray8<int> childIndices;
        public int count;

        /// <summary>
        /// -1 = never stop early
        /// </summary>
        public int stopAfter;
    }
}
