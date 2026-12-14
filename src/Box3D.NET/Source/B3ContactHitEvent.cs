// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// A hit touch event is generated when two shapes collide with a speed faster than the hit speed
    /// threshold. This may be reported for speculative contacts that have a confirmed impulse.
    /// </summary>
    public struct B3ContactHitEvent
    {
        /// <summary>
        /// Id of the first shape
        /// </summary>
        public B3ShapeId shapeIdA;

        /// <summary>
        /// Id of the second shape
        /// </summary>
        public B3ShapeId shapeIdB;

        /// <summary>
        /// Id of the contact.
        /// @warning this contact may have been destroyed
        /// @see b3Contact_IsValid
        /// </summary>
        public B3ContactId contactId;

        /// <summary>
        /// Point where the shapes hit at the beginning of the time step.
        /// This is a mid-point between the two surfaces. It could be at speculative
        /// point where the two shapes were not touching at the beginning of the time step.
        /// </summary>
        public B3Pos point;

        /// <summary>
        /// Normal vector pointing from shape A to shape B
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The speed the shapes are approaching. Always positive. Typically in meters per second.
        /// </summary>
        public float approachSpeed;

        /// <summary>
        /// User material on shape A
        /// </summary>
        public ulong userMaterialIdA;

        /// <summary>
        /// User material on shape B
        /// </summary>
        public ulong userMaterialIdB;
    }
}
