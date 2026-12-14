// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace Box3D.NET
{
    /// <summary>
    /// Dynamic tree node. Siblings are stored in adjacent pairs.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 32)]
    public struct B3TreeNode
    {
        /// <summary>
        /// The node bounding box
        /// </summary>
        [FieldOffset(0)]
        public B3AABB aabb;

        /// <summary>
        /// Node flags and child index, see b3DynamicTree
        /// </summary>
        [FieldOffset(24)]
        public uint flagIndex;

        /// <summary>
        /// The height of an internal node, shares storage with shapeIndex
        /// </summary>
        [FieldOffset(28)]
        public int height;

        /// <summary>
        /// The shape index of a leaf node, shares storage with height
        /// </summary>
        [FieldOffset(28)]
        public int shapeIndex;
    }
}
