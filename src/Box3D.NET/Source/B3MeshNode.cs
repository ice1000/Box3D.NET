// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Numerics;
using System.Runtime.InteropServices;

namespace Box3D.NET
{
    /// <summary>
    /// A node of the mesh bounding volume hierarchy. The left child follows its parent directly.
    /// </summary>
    public struct B3MeshNode
    {
        public Vector3 lowerBound;

        public B3MeshNodeData data;

        public Vector3 upperBound;

        public uint triangleOffset;
    }

    /// <summary>
    /// Interpretation depends on the node type
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    public struct B3MeshNodeData
    {
        [FieldOffset(0)]
        public B3MeshInternalNode asNode;

        [FieldOffset(0)]
        public B3MeshLeafNode asLeaf;
    }

    /// <summary>
    /// Internal node: 2 bits of split axis and 30 bits of offset to the right child
    /// </summary>
    public struct B3MeshInternalNode
    {
        public uint bits;

        public uint axis
        {
            readonly get => bits & 3;
            set => bits = (bits & ~3u) | (value & 3);
        }

        public uint childOffset
        {
            readonly get => bits >> 2;
            set => bits = (bits & 3u) | (value << 2);
        }
    }

    /// <summary>
    /// Leaf node: 2 bits of type (always 3) and 30 bits of triangle count
    /// </summary>
    public struct B3MeshLeafNode
    {
        public uint bits;

        public uint type
        {
            readonly get => bits & 3;
            set => bits = (bits & ~3u) | (value & 3);
        }

        public uint triangleCount
        {
            readonly get => bits >> 2;
            set => bits = (bits & 3u) | (value << 2);
        }
    }
}
