// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Body time of impact result for movers.
    /// </summary>
    public struct B3BodyTOIResult
    {
        /// <summary>
        /// The hit point in world space.
        /// </summary>
        public B3Pos point;

        /// <summary>
        /// The hit normal. Points from the body to the mover.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The sweep time of the collision. Returns 1 for a miss.
        /// </summary>
        public float fraction;

        /// <summary>
        /// The hit shape.
        /// </summary>
        public B3ShapeId shapeId;
    }
}
