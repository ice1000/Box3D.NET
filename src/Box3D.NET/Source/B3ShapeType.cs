// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Shape type
    /// @ingroup shape
    /// </summary>
    public enum B3ShapeType
    {
        /// <summary>
        /// A capsule is an extruded sphere
        /// </summary>
        b3_capsuleShape,

        /// <summary>
        /// A baked compound shape composed of spheres, capsules, hulls, and meshes
        /// </summary>
        b3_compoundShape,

        /// <summary>
        /// A height field useful for terrain
        /// </summary>
        b3_heightShape,

        /// <summary>
        /// A convex hull
        /// </summary>
        b3_hullShape,

        /// <summary>
        /// A triangle soup
        /// </summary>
        b3_meshShape,

        /// <summary>
        /// A sphere with an offset
        /// </summary>
        b3_sphereShape,

        /// <summary>
        /// The number of shape types
        /// </summary>
        b3_shapeTypeCount,
    }
}
