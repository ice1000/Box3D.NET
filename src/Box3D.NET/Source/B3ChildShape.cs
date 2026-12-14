// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Child shape of a compound
    /// </summary>
    public struct B3ChildShape
    {
        /// <summary>
        /// Capsule.
        /// </summary>
        public B3Capsule capsule;

        /// <summary>
        /// Hull.
        /// </summary>
        public B3HullData hull;

        /// <summary>
        /// Mesh.
        /// </summary>
        public B3Mesh mesh;

        /// <summary>
        /// Sphere.
        /// </summary>
        public B3Sphere sphere;

        /// <summary>
        /// Transform of the shape into compound local space.
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// Material indices. Index 0 is used for convex shapes.
        /// </summary>
        public B3Slice<ushort> materialIndices;

        /// <summary>
        /// The number of materials. This is one for convex shapes. For
        /// meshes it is determined by the maximum triangle material index.
        /// </summary>
        public int materialCount;

        /// <summary>
        /// The shape type (union tag).
        /// </summary>
        public B3ShapeType type;
    }
}
