// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public enum OracleVerdict
    {
        /// <summary>
        /// Face normal of a triangle containing the point
        /// </summary>
        e_oracleFace,

        /// <summary>
        /// Proximal normal at an edge or vertex
        /// </summary>
        e_oracleFeature,

        /// <summary>
        /// Not valid here, but valid at a deep point of the same manifold
        /// </summary>
        e_oracleShared,

        /// <summary>
        /// Point of a manifold whose normal is valid at none of its deep points
        /// </summary>
        e_oracleGhost,
    }
}
