// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Each stage must be completed before going to the next stage.
    /// Non-iterative stages use a stage instance once while iterative stages re-use the same instance each iteration.
    /// </summary>
    public struct B3SolverStage
    {
        public B3Slice<B3SyncBlock> blocks;
        public B3SolverStageType type;
        public int blockCount;
        public byte colorIndex;
        public B3AtomicInt completionCount;
    }
}
