// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A batch of tasks for the pull model.
    /// @ingroup world
    /// </summary>
    public struct B3TaskBatch
    {
        /// <summary>
        /// The regular tasks that must be executed in this stage.
        /// </summary>
        public B3Slice<B3Task> tasks;

        /// <summary>
        /// The task count.
        /// </summary>
        public int count;

        /// <summary>
        /// Earlier tasks that must now be joined before the next stage.
        /// </summary>
        public B3Slice<B3Task> joinTasks;

        /// <summary>
        /// The join task count.
        /// </summary>
        public int joinCount;
    }
}
