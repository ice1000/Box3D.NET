// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Parallel joint definition. Constrains the angle between axis z in body A and axis z in body B
    /// using a spring. Useful to keep a body upright.
    /// @ingroup parallel_joint
    /// </summary>
    public struct B3ParallelJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// The spring stiffness Hertz, cycles per second
        /// </summary>
        public float hertz;

        /// <summary>
        /// The spring damping ratio, non-dimensional
        /// </summary>
        public float dampingRatio;

        /// <summary>
        /// The maximum spring torque, typically in newton-meters.
        /// </summary>
        public float maxTorque;
    }
}
