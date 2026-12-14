// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Islands;

namespace Box3D.NET
{
    /// <summary>
    /// Cached contact data stored in the island for fast contiguous iteration.
    /// Avoids touching b3Contact during union-find in b3SplitIsland.
    /// </summary>
    public struct B3ContactLink
    {
        public int contactId;
        public int bodyIdA;
        public int bodyIdB;
    }
}
