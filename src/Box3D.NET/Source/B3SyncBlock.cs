// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A unit of multithreaded work along with atomic synchronization. The syncIndex grows
    /// monotonically allowing the solver block to be re-used across sub-steps.
    /// </summary>
    public struct B3SyncBlock
    {
        public B3SolverBlock block;
        public B3AtomicInt syncIndex;
    }
}
