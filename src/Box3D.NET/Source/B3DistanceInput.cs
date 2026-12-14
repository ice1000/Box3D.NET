// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Distances;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    /// <summary>
    /// Input for b3ShapeDistance
    /// </summary>
    public struct B3DistanceInput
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
        /// (b3InvMulWorldTransforms( worldA, worldB )). The query is origin independent and runs in
        /// frame A.
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// Should the proxy radius be considered?
        /// </summary>
        public bool useRadii;
    }
}
