// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// This describes the motion of a body/shape for TOI computation. Shapes are defined with respect
    /// to the body origin, which may not coincide with the center of mass. However, to support dynamics
    /// we must interpolate the center of mass position.
    /// </summary>
    public struct B3Sweep
    {
        /// <summary>
        /// Local center of mass position
        /// </summary>
        public Vector3 localCenter;

        /// <summary>
        /// Starting center of mass world position
        /// </summary>
        public Vector3 c1;

        /// <summary>
        /// Ending center of mass world position
        /// </summary>
        public Vector3 c2;

        /// <summary>
        /// Starting world rotation
        /// </summary>
        public B3Quat q1;

        /// <summary>
        /// Ending world rotation
        /// </summary>
        public B3Quat q2;
    }
}
