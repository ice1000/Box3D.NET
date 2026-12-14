// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    public struct QueryResult
    {
        public bool castHit;

        /// <summary>
        /// shape cast hit point x relative to the base
        /// </summary>
        public float castRelX;
        public bool overlapHit;
        public float moverFraction;
        public int planeCount;
        public bool rayHit;

        /// <summary>
        /// world ray cast hit point x relative to the base
        /// </summary>
        public float rayRelX;
        public bool shapeRayHit;

        /// <summary>
        /// direct shape ray cast hit point x relative to the base
        /// </summary>
        public float shapeRayRelX;
    }
}
