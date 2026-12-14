// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// The explosion definition is used to configure options for explosions. Explosions
    /// consider shape geometry when computing the impulse.
    /// @ingroup world
    /// </summary>
    public struct B3ExplosionDef
    {
        /// <summary>
        /// Mask bits to filter shapes
        /// </summary>
        public ulong maskBits;

        /// <summary>
        /// The center of the explosion in world space
        /// </summary>
        public B3Pos position;

        /// <summary>
        /// The radius of the explosion
        /// </summary>
        public float radius;

        /// <summary>
        /// The falloff distance beyond the radius. Impulse is reduced to zero at this distance.
        /// </summary>
        public float falloff;

        /// <summary>
        /// Impulse per unit area. This applies an impulse according to the shape area that
        /// is facing the explosion. Explosions only apply to spheres, capsules, and hulls. This
        /// may be negative for implosions.
        /// </summary>
        public float impulsePerArea;
    }
}
