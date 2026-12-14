// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public enum B3SolverBlockType
    {
        /// <summary>
        /// Block for iterating across bodies.
        /// </summary>
        b3_bodyBlock,

        /// <summary>
        /// Block for iterating across joints. For prepare.
        /// </summary>
        b3_jointBlock,

        /// <summary>
        /// Block for iterating across wide contacts. For prepare and store.
        /// </summary>
        b3_wideContactBlock,

        /// <summary>
        /// Block for iterating across contacts. For prepare and store.
        /// </summary>
        b3_contactBlock,

        /// <summary>
        /// Block for iterating across joints of a single graph color.
        /// </summary>
        b3_graphJointBlock,

        /// <summary>
        /// Block for iterating across wide contacts of a single graph color.
        /// </summary>
        b3_graphWideContactBlock,

        /// <summary>
        /// Block for iterating across contacts of a single graph color.
        /// </summary>
        b3_graphContactBlock,
    }
}
