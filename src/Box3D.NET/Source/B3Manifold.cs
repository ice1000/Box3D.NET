// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A contact manifold describes the contact points between colliding shapes.
    /// @note Box3D uses speculative collision so some contact points may be separated.
    /// </summary>
    public struct B3Manifold
    {
        /// <summary>
        /// The manifold points. There may be 1 to 4 valid points.
        /// </summary>
        public B3FixedArray4<B3ManifoldPoint> points;

        /// <summary>
        /// The unit normal vector in world space, points from shape A to shape B
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// Central friction angular impulse (applied about the normal). This is the result for the final internal sub-step.
        /// </summary>
        public float twistImpulse;

        /// <summary>
        /// Central friction linear impulse. This is the result for the final internal sub-step.
        /// </summary>
        public Vector3 frictionImpulse;

        /// <summary>
        /// Rolling resistance angular impulse. This is the result for the final internal sub-step.
        /// </summary>
        public Vector3 rollingImpulse;

        /// <summary>
        /// The number of contact points, will be 0 to 4
        /// </summary>
        public int pointCount;
    }
}
