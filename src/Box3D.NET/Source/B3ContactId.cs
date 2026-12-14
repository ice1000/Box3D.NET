// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Contact id references a contact instance. This should be treated as an opaque handle.
    /// </summary>
    public struct B3ContactId
    {
        public int index1;
        public ushort world0;
        public short padding;
        public uint generation;
    }
}
