// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public struct WagonDef
    {
        public B3Pos position;
        public B3Quat rotation;

        /// <summary>
        /// Chassis mass, kilograms
        /// </summary>
        public float mass;

        /// <summary>
        /// Mass of the horse body, kilograms. Its legs carry it, so it only adds to the wagon's inertia
        /// across the ground and decides how hard a collision shoves it. Light keeps the tuned handling.
        /// </summary>
        public float horseMass;

        /// <summary>
        /// Category of the wagon's own shapes, which the wheel casts skip
        /// </summary>
        public ulong categoryBits;
        public WagonHull hull;
        public WagonTuning tuning;
    }
}
