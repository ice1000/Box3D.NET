// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Data used to create a height field. No pointers are held to this data.
    /// </summary>
    public struct B3HeightFieldDef
    {
        /// <summary>
        /// Grid point heights
        /// count = countX * countZ
        /// </summary>
        public float[] heights;

        /// <summary>
        /// Grid cell material
        /// A value of 0xFF is reserved for holes
        /// count = (countX - 1) * (countZ - 1)
        /// </summary>
        public byte[] materialIndices;

        /// <summary>
        /// The height field scale. All components must be positive values.
        /// </summary>
        public Vector3 scale;

        /// <summary>
        /// The number of grid lines along the x-axis.
        /// </summary>
        public int countX;

        /// <summary>
        /// The number of grid lines along the z-axis.
        /// </summary>
        public int countZ;

        /// <summary>
        /// Global minimum and maximum heights used for quantization. This is important
        /// if you want height fields to be placed next to each other and line up exactly.
        /// In that case, both height fields should use the same minimum and maximum heights.
        /// All height values are clamped to this range.
        /// These values are in unscaled space.
        /// </summary>
        public float globalMinimumHeight;

        /// <summary>
        /// The maximum.
        /// </summary>
        public float globalMaximumHeight;

        /// <summary>
        /// Use clock-wise winding. This effectively inverts the height-field along the y-axis.
        /// </summary>
        public bool clockwiseWinding;
    }
}
