// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// The body simulation type.
    /// Each body is one of these three types. The type determines how the body behaves in the
    /// simulation.
    /// @ingroup body
    /// </summary>
    public enum B3BodyType
    {
        /// <summary>
        /// zero mass, zero velocity, may be manually moved
        /// </summary>
        b3_staticBody = 0,

        /// <summary>
        /// zero mass, velocity set by user, moved by solver
        /// </summary>
        b3_kinematicBody = 1,

        /// <summary>
        /// positive mass, velocity determined by forces, moved by solver
        /// </summary>
        b3_dynamicBody = 2,

        /// <summary>
        /// number of body types
        /// </summary>
        b3_bodyTypeCount,
    }
}
