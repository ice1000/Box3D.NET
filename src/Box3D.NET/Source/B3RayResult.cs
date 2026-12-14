// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Result from b3World_RayCastClosest.
    /// </summary>
    public struct B3RayResult
    {
        /// <summary>
        /// The shape hit.
        /// </summary>
        public B3ShapeId shapeId;

        /// <summary>
        /// The world point of the hit.
        /// </summary>
        public B3Pos point;

        /// <summary>
        /// The world normal of the shape surface at the hit point.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The user material id at the hit point. This can be per triangle
        /// if the shape is a mesh, height-field, or compound with child mesh.
        /// </summary>
        public ulong userMaterialId;

        /// <summary>
        /// The fraction of the input ray.
        /// </summary>
        public float fraction;

        /// <summary>
        /// The triangle index if the shape is a mesh, height-field, or compound with
        /// child mesh.
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// The child index if the shape is a compound.
        /// </summary>
        public int childIndex;

        /// <summary>
        /// The number of BVH nodes visited. Diagnostic.
        /// </summary>
        public int nodeVisits;

        /// <summary>
        /// The number of BVH leaves visited. Diagnostic.
        /// </summary>
        public int leafVisits;

        /// <summary>
        /// Did the ray hit? If false, all other data is invalid.
        /// </summary>
        public bool hit;
    }
}
