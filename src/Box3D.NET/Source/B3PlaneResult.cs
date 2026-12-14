// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// The plane between a character mover and a shape
    /// </summary>
    public struct B3PlaneResult
    {
        /// <summary>
        /// Outward pointing plane.
        /// </summary>
        public B3Plane plane;

        /// <summary>
        /// Closest point on the shape. May not be unique.
        /// </summary>
        public Vector3 point;

        /// <summary>
        /// The index of the mesh or height field triangle hit.
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// The index of the compound child shape.
        /// </summary>
        public int childIndex;

        /// <summary>
        /// The material index.
        /// </summary>
        public int materialIndex;
    }
}
