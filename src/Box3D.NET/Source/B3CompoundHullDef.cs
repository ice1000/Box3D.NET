// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Definition for a convex hull in a compound shape.
    /// </summary>
    public struct B3CompoundHullDef
    {
        /// <summary>
        /// Shared hull.
        /// </summary>
        public B3HullData hull;

        /// <summary>
        /// Transform of the shared hull into compound local space.
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// Material properties.
        /// </summary>
        public B3SurfaceMaterial material;
    }
}
