// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Cached joint data stored in the island for fast contiguous iteration.
    /// </summary>
    public struct B3JointLink
    {
        public int jointId;
        public int bodyIdA;
        public int bodyIdB;
    }
}
