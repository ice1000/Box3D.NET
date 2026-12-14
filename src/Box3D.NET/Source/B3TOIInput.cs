// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Time of impact input
    /// </summary>
    public struct B3TOIInput
    {
        /// <summary>
        /// The proxy for shape A
        /// </summary>
        public B3ShapeProxy proxyA;

        /// <summary>
        /// The proxy for shape B
        /// </summary>
        public B3ShapeProxy proxyB;

        /// <summary>
        /// The movement of shape A
        /// </summary>
        public B3Sweep sweepA;

        /// <summary>
        /// The movement of shape B
        /// </summary>
        public B3Sweep sweepB;

        /// <summary>
        /// Defines the sweep interval [0, tMax]
        /// </summary>
        public float maxFraction;
    }
}
