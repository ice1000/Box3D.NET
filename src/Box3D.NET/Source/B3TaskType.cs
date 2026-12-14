// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// The task type for the pull model.
    /// @ingroup world
    /// </summary>
    public enum B3TaskType
    {
        /// <summary>
        /// Finding pairs of potentially colliding shapes. The broad-phase.
        /// </summary>
        b3_taskPairs,

        /// <summary>
        /// Computing contact manifolds. The narrow-phase.
        /// </summary>
        b3_taskCollide,

        /// <summary>
        /// Rebuilding the bounding volume hierarchy. A long running side task.
        /// </summary>
        b3_taskTreeRebuild,

        /// <summary>
        /// Splitting an island in order to let an island sleep.
        /// </summary>
        b3_taskIslandSplit,

        /// <summary>
        /// Solving constraints.
        /// </summary>
        b3_taskSolver,

        /// <summary>
        /// Updating body transforms and shape bounding boxes.
        /// </summary>
        b3_taskFinalize,

        /// <summary>
        /// Continuous collision detection.
        /// </summary>
        b3_taskContinuous,

        /// <summary>
        /// Sensor overlaps and events.
        /// </summary>
        b3_taskSensors,

        /// <summary>
        /// The type count.
        /// </summary>
        b3_taskTypeCount,
    }
}
