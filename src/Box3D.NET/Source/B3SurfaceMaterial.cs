// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Types;

namespace Box3D.NET
{
    /// <summary>
    /// Material properties supported per triangle on meshes and height fields
    /// @ingroup shape
    /// </summary>
    public struct B3SurfaceMaterial
    {
        /// <summary>
        /// The Coulomb (dry) friction coefficient, usually in the range [0,1].
        /// </summary>
        public float friction;

        /// <summary>
        /// The coefficient of restitution (bounce) usually in the range [0,1].
        /// https://en.wikipedia.org/wiki/Coefficient_of_restitution
        /// </summary>
        public float restitution;

        /// <summary>
        /// The rolling resistance usually in the range [0,1]. This is only used for spheres and
        /// capsules.
        /// </summary>
        public float rollingResistance;

        /// <summary>
        /// The tangent velocity for conveyor belts. This is local to the shape and will be projected
        /// onto the contact surface.
        /// </summary>
        public Vector3 tangentVelocity;

        /// <summary>
        /// User material identifier. This is passed with query results and to friction and restitution
        /// combining functions. It is not used internally.
        /// </summary>
        public ulong userMaterialId;

        /// <summary>
        /// Custom debug draw color. Ignored if 0. The low 24 bits are RGB. The high byte may
        /// carry a b3DebugMaterial preset, see b3MakeDebugColor.
        /// @see b3HexColor
        /// </summary>
        public uint customColor;

        /// <summary>
        /// Explicit padding. Must be zero.
        /// </summary>
        public uint padding;
    }
}
