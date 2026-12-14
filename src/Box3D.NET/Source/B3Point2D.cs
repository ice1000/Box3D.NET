// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// This is used for computing 2D hulls in service of contact manifold simplification.
    /// Placed here for testing. Internal.
    /// </summary>
    public struct B3Point2D
    {
        /// <summary>
        /// 2D point
        /// </summary>
        public Vector2 p;

        /// <summary>
        /// separation of the associated contact point
        /// </summary>
        public float separation;

        /// <summary>
        /// original index of the associated contact point
        /// </summary>
        public int originalIndex;
    }
}
