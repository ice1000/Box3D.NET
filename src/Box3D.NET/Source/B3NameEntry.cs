// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public struct B3NameEntry
    {
        /// <summary>
        /// Names are used for debugging and I'm favoring simplicity and
        /// minimal storage. Collisions will be logged.
        /// </summary>
        public uint hash;
        public int length;
        public string name;
    }
}
