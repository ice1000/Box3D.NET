// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public struct B3ContactSpec
    {
        public int contactId;

        /// <summary>
        /// Start of the global manifold constraint array
        /// </summary>
        public int manifoldStart;
        public ushort manifoldCount;
    }
}
