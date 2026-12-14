// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// This holds the mass data computed for a shape.
    /// </summary>
    public struct B3MassData
    {
        /// <summary>
        /// The shape mass
        /// </summary>
        public float mass;

        /// <summary>
        /// The local center of mass position.
        /// </summary>
        public Vector3 center;

        /// <summary>
        /// The inertia tensor about the shape center of mass.
        /// </summary>
        public B3Matrix3 inertia;
    }
}
