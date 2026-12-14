// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Body cast result for ray and shape casts.
    /// </summary>
    public struct B3BodyCastResult
    {
        /// <summary>
        /// The shape hit.
        /// </summary>
        public B3ShapeId shapeId;

        /// <summary>
        /// The world point on the shape surface.
        /// </summary>
        public B3Pos point;

        /// <summary>
        /// The world normal vector on the shape surface.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The fraction along the ray hit.
        /// hit point = origin + fraction * translation
        /// </summary>
        public float fraction;

        /// <summary>
        /// The triangle index if the shape is a mesh or height-field.
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// The user material id at the hit point. This can be per triangle
        /// if the shape is a mesh, height-field, or compound with child mesh.
        /// </summary>
        public ulong userMaterialId;

        /// <summary>
        /// The number of iterations used. Diagnostic.
        /// </summary>
        public int iterations;

        /// <summary>
        /// Did the cast hit? If false, all other fields are invalid.
        /// </summary>
        public bool hit;
    }
}
