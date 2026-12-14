// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Low level ray cast input data.
    /// </summary>
    public struct B3RayCastInput
    {
        /// <summary>
        /// Start point of the ray cast.
        /// </summary>
        public Vector3 origin;

        /// <summary>
        /// Translation of the ray cast.
        /// end = start + translation.
        /// </summary>
        public Vector3 translation;

        /// <summary>
        /// The maximum fraction of the translation to consider, typically 1
        /// </summary>
        public float maxFraction;
    }
}
