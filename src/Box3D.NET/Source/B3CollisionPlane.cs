// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Movers;

namespace Box3D.NET
{
    /// <summary>
    /// These are collision planes that can be fed to b3SolvePlanes. Normally
    /// this is assembled by the user from plane results in b3PlaneResult.
    /// </summary>
    public struct B3CollisionPlane
    {
        /// <summary>
        /// The collision plane between the mover and some shape.
        /// </summary>
        public B3Plane plane;

        /// <summary>
        /// Setting this to FLT_MAX makes the plane as rigid as possible. Lower values can
        /// make the plane collision soft. Usually in meters.
        /// </summary>
        public float pushLimit;

        /// <summary>
        /// The push on the mover determined by b3SolvePlanes. Usually in meters.
        /// </summary>
        public float push;

        /// <summary>
        /// Indicates if b3ClipVector should clip against this plane. Should be false for soft
        /// collision.
        /// </summary>
        public bool clipVelocity;
    }
}
