// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A capsule that lives in a compound.
    /// </summary>
    public struct B3CompoundCapsule
    {
        /// <summary>
        /// Local capsule.
        /// </summary>
        public B3Capsule capsule;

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
