// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A hull that lives in a compound.
    /// </summary>
    public struct B3CompoundHull
    {
        /// <summary>
        /// Pointer to the unique shared hull.
        /// </summary>
        public B3HullData hull;

        /// <summary>
        /// The transform of this hull instance.
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// Index to a shared material.
        /// </summary>
        public ushort materialIndex;

        /// <summary>
        /// Padding for determinism.
        /// </summary>
        public ushort padding;
    }
}
