// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A height field with compressed storage. The C version is a single block of memory with byte offsets to
    /// the arrays. Here the arrays are regular members.
    /// </summary>
    public class B3HeightFieldData
    {
        /// <summary>
        /// Version must be first and match B3_HEIGHT_FIELD_VERSION
        /// </summary>
        public ulong version;

        /// <summary>
        /// The hash of this height field, computed with the hash field set to zero
        /// </summary>
        public ulong hash;

        /// <summary>
        /// The size of the height field in bytes, as in the C version
        /// </summary>
        public int byteCount;

        /// <summary>
        /// The local axis-aligned bounding box
        /// </summary>
        public B3AABB aabb;

        /// <summary>
        /// The minimum y value
        /// </summary>
        public float minHeight;

        /// <summary>
        /// The maximum y value
        /// </summary>
        public float maxHeight;

        /// <summary>
        /// The quantization scale
        /// </summary>
        public float heightScale;

        /// <summary>
        /// The overall scale
        /// </summary>
        public Vector3 scale;

        /// <summary>
        /// The number of columns along the local x-axis
        /// </summary>
        public int columnCount;

        /// <summary>
        /// The number of rows along the local z-axis
        /// </summary>
        public int rowCount;

        /// <summary>
        /// Triangle winding
        /// </summary>
        public byte clockwise;

        public ushort[] heights;

        public byte[] materialIndices;

        public byte[] flags;

        /// <summary>
        /// One bit per grid vertex
        /// </summary>
        public byte[] vertexBits;
    }
}
