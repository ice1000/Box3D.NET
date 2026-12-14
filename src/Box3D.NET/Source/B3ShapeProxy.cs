// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Box3D.NET
{
    /// <summary>
    /// A distance proxy is used by the GJK algorithm. It encapsulates any shape.
    /// You can provide between 1 and B3_MAX_SHAPE_CAST_POINTS and a radius.
    /// Up to four points are stored inline so that spheres, capsules, and triangles do not allocate.
    /// Larger point clouds refer to the array that was passed in.
    /// </summary>
    public struct B3ShapeProxy
    {
        public const int InlineCapacity = 4;

        private B3FixedArray4<System.Numerics.Vector3> inlinePoints;
        private System.Numerics.Vector3[] array;

        /// <summary>
        /// The number of points, must be greater than 0.
        /// </summary>
        public int count;

        /// <summary>
        /// The external radius of the point cloud. May be zero.
        /// </summary>
        public float radius;

        public B3ShapeProxy(System.Numerics.Vector3[] points, int count, float radius)
        {
            SetPoints(points);
            this.count = count;
            this.radius = radius;
        }

        public B3ShapeProxy(ReadOnlySpan<System.Numerics.Vector3> points, int count, float radius)
        {
            SetPoints(points.Slice(0, count));
            this.count = count;
            this.radius = radius;
        }

        /// <summary>
        /// The point cloud
        /// </summary>
        [UnscopedRef]
        public readonly ReadOnlySpan<System.Numerics.Vector3> points
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => array != null ? array : (ReadOnlySpan<System.Numerics.Vector3>)inlinePoints;
        }

        /// <summary>
        /// Refer to an array without copying it
        /// </summary>
        public void SetPoints(System.Numerics.Vector3[] points)
        {
            array = points;
        }

        /// <summary>
        /// Copy the points
        /// </summary>
        public void SetPoints(ReadOnlySpan<System.Numerics.Vector3> points)
        {
            if (points.Length <= InlineCapacity)
            {
                array = null;
                points.CopyTo(inlinePoints);
            }
            else
            {
                array = points.ToArray();
            }
        }
    }
}
