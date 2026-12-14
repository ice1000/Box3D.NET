// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using static Box3D.NET.Test.IdTest;
using static Box3D.NET.Test.MathTest;
using static Box3D.NET.Test.RestitutionTest;
using static Box3D.NET.Test.TableTest;

namespace Box3D.NET.Test
{
    /// <summary>
    /// A query thread runs static overlaps while the main thread steps. A static body is added before
    /// each step so the step clears moved flags in the static tree under the reader. Run under TSan
    /// to check the relaxed flag access.
    /// </summary>
    public class StaticQueryShared
    {
        public B3WorldId worldId;
        public B3AtomicInt stepping;
        public B3AtomicInt quit;
        public B3AtomicInt idle;
        public B3AtomicInt started;
        public B3AtomicInt expectedCount;
        public B3AtomicInt queryCount;
        public B3AtomicInt failCount;
    }
}
