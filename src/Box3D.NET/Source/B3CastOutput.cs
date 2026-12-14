// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Low level ray cast or shape-cast output data.
    /// </summary>
    public struct B3CastOutput
    {
        /// <summary>
        /// The surface normal at the hit point.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The surface hit point.
        /// </summary>
        public Vector3 point;

        /// <summary>
        /// The fraction of the input translation at collision.
        /// </summary>
        public float fraction;

        /// <summary>
        /// The number of iterations used.
        /// </summary>
        public int iterations;

        /// <summary>
        /// The index of the mesh or height field triangle hit.
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// The index of the compound child shape.
        /// </summary>
        public int childIndex;

        /// <summary>
        /// The material index. May be -1 for null.
        /// </summary>
        public int materialIndex;

        /// <summary>
        /// Did the cast hit?
        /// </summary>
        public bool hit;
    }
}
