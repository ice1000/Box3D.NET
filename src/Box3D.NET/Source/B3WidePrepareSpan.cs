// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Prepare/store run as a flat parallel-for over the whole wide-constraint
    /// range. Each span maps a slice of that range back to the owning color's
    /// contacts so workers can decode flat wide-slot indices without touching
    /// graph state. The spans array has one entry per active color plus a sentinel
    /// whose start == wideContactCount.
    /// </summary>
    public struct B3WidePrepareSpan
    {
        public int start;
        public int count;
        public B3Slice<int> contacts;
    }
}
