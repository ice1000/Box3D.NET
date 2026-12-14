// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    /// <summary>
    /// A compound shape with a tree of children. The C version is a single block of memory with byte offsets to
    /// the arrays. Here the arrays are regular members. Compounds are not serializable in this port.
    /// </summary>
    public class B3CompoundData
    {
        /// <summary>
        /// Version must be first and match B3_COMPOUND_VERSION
        /// </summary>
        public ulong version;

        /// <summary>
        /// Bounding box of all children
        /// </summary>
        public B3AABB bounds;

        public int treeHeight;
        public int nodeCount;
        public int materialCount;
        public int capsuleCount;
        public int hullCount;

        /// <summary>
        /// The number of unique hulls
        /// </summary>
        public int sharedHullCount;

        public int meshCount;

        /// <summary>
        /// The number of unique meshes
        /// </summary>
        public int sharedMeshCount;

        public int sphereCount;

        public B3TreeNode[] nodes;
        public B3SurfaceMaterial[] materials;
        public B3CompoundCapsule[] capsules;

        /// <summary>
        /// The hull offset is an index into sharedHulls
        /// </summary>
        public B3HullInstance[] hulls;

        public B3HullData[] sharedHulls;

        /// <summary>
        /// The mesh offset is an index into sharedMeshes and the material offset is an index into meshMaterials
        /// </summary>
        public B3MeshInstance[] meshes;

        public B3MeshData[] sharedMeshes;
        public ushort[] meshMaterials;
        public B3CompoundSphere[] spheres;

        /// <summary>
        /// The material index of each capsule
        /// </summary>
        public ushort[] capsuleMaterials;

        public ushort[] hullMaterials;
        public ushort[] sphereMaterials;
    }
}
