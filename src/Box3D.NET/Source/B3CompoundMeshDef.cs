// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Definition for a triangle mesh in a compound shape.
    /// </summary>
    public struct B3CompoundMeshDef
    {
        /// <summary>
        /// Shared mesh.
        /// </summary>
        public B3MeshData meshData;

        /// <summary>
        /// Transform of the shared mesh into compound local space.
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// Local space non-uniform mesh scale. May have negative components.
        /// </summary>
        public Vector3 scale;

        /// <summary>
        /// Material properties.
        /// This array must line up with the material indices on the triangles.
        /// </summary>
        public B3SurfaceMaterial[] materials;

        /// <summary>
        /// Number of materials.
        /// </summary>
        public int materialCount;
    }
}
