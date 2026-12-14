// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Optional world capacities that can be use to avoid run-time allocations. The biggest benefit of these it to avoid
    /// the associated memory copy costs for large worlds.
    /// @ingroup world
    /// </summary>
    public struct B3Capacity
    {
        /// <summary>
        /// Number of expected static shapes.
        /// </summary>
        public int staticShapeCount;

        /// <summary>
        /// Number of expected dynamic and kinematic shapes.
        /// </summary>
        public int dynamicShapeCount;

        /// <summary>
        /// Number of expected static bodies.
        /// </summary>
        public int staticBodyCount;

        /// <summary>
        /// Number of expected dynamic and kinematic bodies.
        /// </summary>
        public int dynamicBodyCount;

        /// <summary>
        /// Number of expected contacts.
        /// </summary>
        public int contactCount;
    }
}
