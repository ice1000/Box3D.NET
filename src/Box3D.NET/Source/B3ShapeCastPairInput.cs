// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Distances;

namespace Box3D.NET
{
    /// <summary>
    /// Input parameters for b3ShapeCast
    /// </summary>
    public struct B3ShapeCastPairInput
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
        /// Transform of shape B in shape A's frame, the relative pose B in A
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// The translation of shape B, in A's frame
        /// </summary>
        public Vector3 translationB;

        /// <summary>
        /// The fraction of the translation to consider, typically 1
        /// </summary>
        public float maxFraction;

        /// <summary>
        /// Allows shapes with a radius to move slightly closer if already touching
        /// </summary>
        public bool canEncroach;
    }
}
