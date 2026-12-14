// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Low level shape cast input in generic form. This allows casting an arbitrary point
    /// cloud wrap with a radius. For example, a sphere is a single point with a non-zero radius.
    /// A capsule is two points with a non-zero radius. A box is four points with a zero radius.
    /// </summary>
    public struct B3ShapeCastInput
    {
        /// <summary>
        /// A generic query shape.
        /// </summary>
        public B3ShapeProxy proxy;

        /// <summary>
        /// The translation of the shape cast.
        /// </summary>
        public Vector3 translation;

        /// <summary>
        /// The maximum fraction of the translation to consider, typically 1.
        /// </summary>
        public float maxFraction;

        /// <summary>
        /// Allow shape cast to encroach when initially touching. This only works if the radius is
        /// greater than zero.
        /// </summary>
        public bool canEncroach;
    }
}
