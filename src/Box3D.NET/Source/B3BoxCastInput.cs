// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Input for sweeping an AABB through a dynamic tree. The box is in the tree's world float frame.
    /// The caller folds the cast shape radius and any world origin into the box, so the tree traversal
    /// stays a conservative box sweep and the precise narrow phase happens per shape in the callback.
    /// </summary>
    public struct B3BoxCastInput
    {
        /// <summary>
        /// The AABB to cast, in the tree's frame.
        /// </summary>
        public B3AABB box;

        /// <summary>
        /// The sweep translation.
        /// </summary>
        public Vector3 translation;

        /// <summary>
        /// The maximum fraction of the translation to consider, typically 1.
        /// </summary>
        public float maxFraction;
    }
}
