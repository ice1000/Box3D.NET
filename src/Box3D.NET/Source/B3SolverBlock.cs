// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Solver block describes a multithreaded unit of work.
    /// </summary>
    public struct B3SolverBlock
    {
        public int startIndex;
        public ushort count;

        /// <summary>
        /// b3SolverBlockType
        /// </summary>
        public byte blockType;
        public byte colorIndex;
    }
}
