// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A task in the pull model.
    /// @ingroup world
    /// </summary>
    public struct B3Task
    {
        /// <summary>
        /// The task function.
        /// </summary>
        public b3TaskCallback fcn;

        /// <summary>
        /// The context that must be passed to the task function.
        /// </summary>
        public object context;

        /// <summary>
        /// The task type. Informational.
        /// </summary>
        public B3TaskType type;

        /// <summary>
        /// Is this task deferred? This indicates that this task must be joined
        /// at a later stage instead of immediately before the next stage.
        /// @see b3TaskBatch::joinTasks
        /// </summary>
        public bool deferred;
    }
}
