// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Compounds;

namespace Box3D.NET
{
    /// <summary>
    /// A mesh with non-uniform scale that lives in a compound.
    /// </summary>
    public struct B3CompoundMesh
    {
        /// <summary>
        /// Pointer to the unique shared mesh.
        /// </summary>
        public B3MeshData meshData;

        /// <summary>
        /// The transform of this mesh instance.
        /// </summary>
        public B3Transform transform;

        /// <summary>
        /// Non-uniform scale of this mesh instance.
        /// </summary>
        public Vector3 scale;

        /// <summary>
        /// This is used to access the surface material from b3GetCompoundMaterials.
        /// Requires an extra level of indirection.
        /// materialIndex = materialIndices[triangle-&gt;materialIndex]
        /// </summary>
        public B3Slice<ushort> materialIndices;

        /// <summary>
        /// The number of materials. 1 for convex hapes.
        /// </summary>
        public int materialCount;
    }
}
