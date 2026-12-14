// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Weld joint definition
    /// Connects two bodies together rigidly. This constraint provides springs to mimic
    /// soft-body simulation.
    /// @note The approximate solver in Box3D cannot hold many bodies together rigidly
    /// @ingroup weld_joint
    /// </summary>
    public struct B3WeldJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// Linear stiffness expressed as Hertz (cycles per second). Use zero for maximum stiffness.
        /// </summary>
        public float linearHertz;

        /// <summary>
        /// Angular stiffness as Hertz (cycles per second). Use zero for maximum stiffness.
        /// </summary>
        public float angularHertz;

        /// <summary>
        /// Linear damping ratio, non-dimensional. Use 1 for critical damping.
        /// </summary>
        public float linearDampingRatio;

        /// <summary>
        /// Linear damping ratio, non-dimensional. Use 1 for critical damping.
        /// </summary>
        public float angularDampingRatio;
    }
}
