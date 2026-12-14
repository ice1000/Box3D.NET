// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Definition for creating a compound shape. All this data is fully cloned
    /// into the run-time compound shape.
    /// </summary>
    public struct B3CompoundDef
    {
        /// <summary>
        /// Capsule instances.
        /// </summary>
        public B3CompoundCapsuleDef[] capsules;

        /// <summary>
        /// Number of capsules.
        /// </summary>
        public int capsuleCount;

        /// <summary>
        /// Hulls instances.
        /// </summary>
        public B3CompoundHullDef[] hulls;

        /// <summary>
        /// Number of hull instances.
        /// </summary>
        public int hullCount;

        /// <summary>
        /// Mesh instances.
        /// </summary>
        public B3CompoundMeshDef[] meshes;

        /// <summary>
        /// Number of mesh instances.
        /// </summary>
        public int meshCount;

        /// <summary>
        /// Sphere instances.
        /// </summary>
        public B3CompoundSphereDef[] spheres;

        /// <summary>
        /// Number of spheres.
        /// </summary>
        public int sphereCount;
    }
}
