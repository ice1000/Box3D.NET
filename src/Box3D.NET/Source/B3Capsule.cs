// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A solid capsule can be viewed as two hemispheres connected by a cylinder.
    /// </summary>
    public struct B3Capsule
    {
        /// <summary>
        /// Local center of the first hemisphere
        /// </summary>
        public Vector3 center1;

        /// <summary>
        /// Local center of the second hemisphere
        /// </summary>
        public Vector3 center2;

        /// <summary>
        /// The radius of the hemispheres
        /// </summary>
        public float radius;
    }
}
