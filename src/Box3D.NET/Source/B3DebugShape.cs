// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// This is sent to the user for debug shape creation. The user should know the type in case they
    /// have custom sphere or capsule rendering.
    /// </summary>
    public class B3DebugShape
    {
        /// <summary>
        /// Shape id.
        /// </summary>
        public B3ShapeId shapeId;

        /// <summary>
        /// Shape type.
        /// </summary>
        public B3ShapeType type;
        /// <summary>
        /// Capsule shape.
        /// </summary>
        public B3Capsule[] capsule;

        /// <summary>
        /// Compound shape.
        /// </summary>
        public B3CompoundData compound;

        /// <summary>
        /// Height-field shape.
        /// </summary>
        public B3HeightFieldData heightField;

        /// <summary>
        /// Convex hull shape.
        /// </summary>
        public B3HullData hull;

        /// <summary>
        /// Mesh shape with scale.
        /// </summary>
        public B3Mesh[] mesh;

        /// <summary>
        /// Sphere shape.
        /// </summary>
        public B3Sphere[] sphere;
    }
}
