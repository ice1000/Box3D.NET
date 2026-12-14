// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3AABBs;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3HeightFields
    {
        public static Vector3 b3GetGridPoint(ReadOnlySpan<float> heights, int columnCount, Vector3 scale, int row, int column)
        {
            return b3Mul(scale, new Vector3(column, heights[row * columnCount + column], row));
        }

        public static Vector3 b3GetGridTriangleNormal(ReadOnlySpan<float> heights, int columnCount, Vector3 scale, int row, int column, bool odd)
        {
            Vector3 point11 = b3GetGridPoint(heights, columnCount, scale, row, column);
            Vector3 point12 = b3GetGridPoint(heights, columnCount, scale, row, column + 1);
            Vector3 point21 = b3GetGridPoint(heights, columnCount, scale, row + 1, column);
            Vector3 point22 = b3GetGridPoint(heights, columnCount, scale, row + 1, column + 1);

            Vector3 v1 = odd ? point22 : point11;
            Vector3 v2 = odd ? point12 : point21;
            Vector3 v3 = odd ? point21 : point12;
            return b3Normalize(b3Cross(b3Sub(v2, v1), b3Sub(v3, v1)));
        }

        /// <summary>
        /// Mark vertices as flat or concave.
        /// </summary>
        public static void b3MarkGridEdge(Span<byte> vertexFlags, int index1, int index2, Vector3 point1, Vector3 point2, Vector3 normal1,
            Vector3 normal2, bool clockwise)
        {
            Vector3 outward = b3Cross(b3Normalize(b3Sub(point2, point1)), normal1);
            float angle = b3Atan2(b3Dot(normal2, outward), b3Dot(normal2, normal1));

            // Quantize to match the mesh rule.
            sbyte quantized = b3QuantizeEdgeAngle(clockwise ? -angle : angle);

            if (quantized != 0)
            {
                vertexFlags[index1] = (byte)(vertexFlags[index1] & ~(int)B3MeshVertexFlags.b3_flatVertex);
                vertexFlags[index2] = (byte)(vertexFlags[index2] & ~(int)B3MeshVertexFlags.b3_flatVertex);
            }

            if (quantized < 0)
            {
                vertexFlags[index1] = (byte)(vertexFlags[index1] | (int)B3MeshVertexFlags.b3_concaveVertex);
                vertexFlags[index2] = (byte)(vertexFlags[index2] | (int)B3MeshVertexFlags.b3_concaveVertex);
            }
        }

        public static void b3MarkGridBoundary(Span<byte> vertexFlags, int index1, int index2)
        {
            vertexFlags[index1] = (byte)(vertexFlags[index1] & ~(int)B3MeshVertexFlags.b3_flatVertex);
            vertexFlags[index2] = (byte)(vertexFlags[index2] & ~(int)B3MeshVertexFlags.b3_flatVertex);
        }

        /// <summary>
        /// Create a generic height field.
        /// </summary>
        public static B3HeightFieldData b3CreateHeightField(in B3HeightFieldDef data)
        {
            int columnCount = data.countX;
            int rowCount = data.countZ;

            int heightCount = columnCount * rowCount;
            B3_ASSERT(heightCount >= 4);

            int cellCount = (columnCount - 1) * (rowCount - 1);
            int triangleCount = 2 * cellCount;

            // Single blob: struct followed by the height, material, and flag arrays. Layout
            // mirrors b3HullData/b3MeshData so the recording path can copy it with one memcpy.
            B3HeightFieldData hf = new B3HeightFieldData
            {
                version = B3_HEIGHT_FIELD_VERSION,
                heights = new ushort[heightCount],
                materialIndices = new byte[cellCount],
                flags = new byte[triangleCount],
                vertexBits = new byte[(heightCount + 7) / 8],
            };
            hf.scale = data.scale;
            hf.columnCount = columnCount;
            hf.rowCount = rowCount;
            hf.clockwise = (byte)(data.clockwiseWinding ? 1 : 0);

            Span<ushort> compressedHeights = hf.heights;
            Span<byte> materialIndices = hf.materialIndices;
            Span<byte> flags = hf.flags;

            ReadOnlySpan<float> heights = data.heights;

            B3_ASSERT(data.globalMinimumHeight <= data.globalMaximumHeight);
            hf.minHeight = data.globalMinimumHeight;
            hf.maxHeight = data.globalMaximumHeight;

            float height = b3MaxFloat(hf.maxHeight - hf.minHeight, B3_LINEAR_SLOP);
            hf.heightScale = height / ushort.MaxValue;

            float lowerHeightBound = hf.maxHeight;
            float upperHeightBound = hf.minHeight;

            float invHeightScale = 1.0f / hf.heightScale;
            for (int i = 0; i < heightCount; ++i)
            {
                float clampedHeight = b3ClampFloat(heights[i], hf.minHeight, hf.maxHeight);
                float scaledHeight = (clampedHeight - hf.minHeight) * invHeightScale;
                compressedHeights[i] = (ushort)b3MinFloat(scaledHeight, ushort.MaxValue);

                lowerHeightBound = b3MinFloat(lowerHeightBound, clampedHeight);
                upperHeightBound = b3MaxFloat(upperHeightBound, clampedHeight);
            }

            // Use decompressed heights for accurate convexity metrics.
            Span<float> decompressedHeights = b3Alloc<float>(heightCount);
            for (int i = 0; i < heightCount; ++i)
            {
                decompressedHeights[i] = hf.minHeight + hf.heightScale * compressedHeights[i];
            }
            heights = decompressedHeights;

            if (data.materialIndices != null)
            {
                for (int i = 0; i < cellCount; ++i)
                {
                    materialIndices[i] = data.materialIndices[i];
                }
            }
            else
            {
                for (int i = 0; i < cellCount; ++i)
                {
                    materialIndices[i] = 0;
                }
            }

            hf.aabb.lowerBound = new Vector3(0.0f, hf.scale.Y * lowerHeightBound, 0.0f);
            hf.aabb.upperBound = new Vector3(hf.scale.X * (hf.columnCount - 1), hf.scale.Y * upperHeightBound, hf.scale.Z * (hf.rowCount - 1));

            float cos5Deg = 0.9962f;
            Vector3 scale = hf.scale;

            int triangleIndex = 0;
            for (int row = 0; row < rowCount - 1; ++row)
            {
                for (int column = 0; column < columnCount - 1; ++column)
                {
                    // todo compute convexity flags
                    // This requires a couple things
                    // - determine all 3 adjacent triangles for each triangle
                    // - consider clockwise winding
                    // - consider borders where there is no adjacent triangle

                    int triangleIndex1 = triangleIndex;
                    int triangleIndex2 = triangleIndex + 1;
                    triangleIndex += 2;

                    int cellIndex = row * (columnCount - 1) + column;

                    if (materialIndices[cellIndex] == B3_HEIGHT_FIELD_HOLE)
                    {
                        continue;
                    }

                    int flags1 = 0;
                    int flags2 = 0;

                    B3Plane plane1 = default;
                    B3Plane plane2 = default;
                    Vector3 center1 = default;
                    Vector3 center2 = default;

                    int index11 = row * columnCount + column;
                    int index12 = index11 + 1;
                    int index21 = (row + 1) * columnCount + column;
                    int index22 = index21 + 1;

                    {
                        float height11 = heights[index11];
                        float height12 = heights[index12];
                        float height21 = heights[index21];
                        float height22 = heights[index22];

                        float x1 = column;
                        float x2 = (column + 1);
                        float z1 = row;
                        float z2 = (row + 1);

                        // triangle 0 : 11, 21, 12
                        B3FixedArray3<Vector3> vs0 = default;
                        vs0[0] = b3Mul(scale, new Vector3(x1, height11, z1));
                        vs0[1] = b3Mul(scale, new Vector3(x1, height21, z2));
                        vs0[2] = b3Mul(scale, new Vector3(x2, height12, z1));
                        plane1 = b3MakePlaneFromPoints(vs0[0], vs0[1], vs0[2]);

                        center1 = b3MulSV(1.0f / 3.0f, b3Add(b3Add(vs0[0], vs0[1]), vs0[2]));

                        // triangle 1 : 22, 12, 21
                        B3FixedArray3<Vector3> vs1 = default;
                        vs1[0] = b3Mul(scale, new Vector3(x2, height22, z2));
                        vs1[1] = b3Mul(scale, new Vector3(x2, height12, z1));
                        vs1[2] = b3Mul(scale, new Vector3(x1, height21, z2));
                        plane2 = b3MakePlaneFromPoints(vs1[0], vs1[1], vs1[2]);

                        center2 = b3MulSV(1.0f / 3.0f, b3Add(b3Add(vs1[0], vs1[1]), vs1[2]));

                        float separation = b3PlaneSeparation(plane1, vs1[0]);
                        float cosAngle = b3Dot(plane1.normal, plane2.normal);
                        if (separation > 0.0f || cosAngle > cos5Deg)
                        {
                            flags1 |= (int)B3MeshEdgeFlags.b3_concaveEdge2;
                            flags2 |= (int)B3MeshEdgeFlags.b3_concaveEdge2;
                        }
                        if (separation < 0.0f || cosAngle > cos5Deg)
                        {
                            flags1 |= (int)B3MeshEdgeFlags.b3_inverseConcaveEdge2;
                            flags2 |= (int)B3MeshEdgeFlags.b3_inverseConcaveEdge2;
                        }
                    }


                    // top
                    int topCellIndex = (row - 1) * (columnCount - 1) + column;
                    if (row > 0 && materialIndices[topCellIndex] != B3_HEIGHT_FIELD_HOLE)
                    {
                        B3_ASSERT(0 <= topCellIndex && topCellIndex < cellCount);

                        int r = row - 1;
                        int c = column;

                        int i11 = r * columnCount + c;
                        int i12 = i11 + 1;
                        int i21 = (r + 1) * columnCount + c;
                        int i22 = i21 + 1;

                        B3_ASSERT(i21 == index11);
                        B3_ASSERT(i22 == index12);

                        // float h11 = heights[i11];
                        float h12 = heights[i12];
                        float h21 = heights[i21];
                        float h22 = heights[i22];

                        float x1 = c;
                        float x2 = (c + 1);
                        float z1 = r;
                        float z2 = (r + 1);

                        // triangle 1
                        B3FixedArray3<Vector3> vs = default;
                        vs[0] = b3Mul(scale, new Vector3(x2, h22, z2));
                        vs[1] = b3Mul(scale, new Vector3(x2, h12, z1));
                        vs[2] = b3Mul(scale, new Vector3(x1, h21, z2));

                        Vector3 n = b3Normalize(b3Cross(b3Sub(vs[1], vs[0]), b3Sub(vs[2], vs[0])));

                        float separation = b3PlaneSeparation(plane1, vs[1]);
                        float cosAngle = b3Dot(plane1.normal, n);
                        if (separation > 0.0f || cosAngle > cos5Deg)
                        {
                            flags1 |= (int)B3MeshEdgeFlags.b3_concaveEdge3;
                        }
                        if (separation < 0.0f || cosAngle > cos5Deg)
                        {
                            flags1 |= (int)B3MeshEdgeFlags.b3_inverseConcaveEdge3;
                        }
                    }

                    int bottomCellIndex = (row + 1) * (columnCount - 1) + column;
                    if (row + 1 < rowCount - 1 && materialIndices[bottomCellIndex] != B3_HEIGHT_FIELD_HOLE)
                    {
                        B3_ASSERT(0 <= bottomCellIndex && bottomCellIndex < cellCount);

                        int r = row + 1;
                        int c = column;

                        int i11 = r * columnCount + c;
                        int i12 = i11 + 1;
                        int i21 = (r + 1) * columnCount + c;
                        // int i22 = i21 + 1;

                        B3_ASSERT(i11 == index21);
                        B3_ASSERT(i12 == index22);

                        float h11 = heights[i11];
                        float h12 = heights[i12];
                        float h21 = heights[i21];
                        // float h22 = heights[i22];

                        float x1 = c;
                        float x2 = (c + 1);
                        float z1 = r;
                        float z2 = (r + 1);

                        // triangle 0
                        B3FixedArray3<Vector3> vs = default;
                        vs[0] = b3Mul(scale, new Vector3(x1, h11, z1));
                        vs[1] = b3Mul(scale, new Vector3(x1, h21, z2));
                        vs[2] = b3Mul(scale, new Vector3(x2, h12, z1));

                        Vector3 n = b3Normalize(b3Cross(b3Sub(vs[1], vs[0]), b3Sub(vs[2], vs[0])));

                        float separation = b3PlaneSeparation(plane2, vs[1]);
                        float cosAngle = b3Dot(plane2.normal, n);
                        if (separation > 0.0f || cosAngle > cos5Deg)
                        {
                            flags2 |= (int)B3MeshEdgeFlags.b3_concaveEdge3;
                        }
                        if (separation < 0.0f || cosAngle > cos5Deg)
                        {
                            flags2 |= (int)B3MeshEdgeFlags.b3_inverseConcaveEdge3;
                        }
                    }

                    int leftCellIndex = row * (columnCount - 1) + column - 1;
                    if (column - 1 >= 0 && materialIndices[leftCellIndex] != B3_HEIGHT_FIELD_HOLE)
                    {
                        B3_ASSERT(0 <= leftCellIndex && leftCellIndex < cellCount);

                        int r = row;
                        int c = column - 1;

                        int i11 = r * columnCount + c;
                        int i12 = i11 + 1;
                        int i21 = (r + 1) * columnCount + c;
                        int i22 = i21 + 1;

                        B3_ASSERT(i12 == index11);
                        B3_ASSERT(i22 == index21);

                        // float h11 = heights[i11];
                        float h12 = heights[i12];
                        float h21 = heights[i21];
                        float h22 = heights[i22];

                        float x1 = c;
                        float x2 = (c + 1);
                        float z1 = r;
                        float z2 = (r + 1);

                        // triangle 1
                        B3FixedArray3<Vector3> vs = default;
                        vs[0] = b3Mul(scale, new Vector3(x2, h22, z2));
                        vs[1] = b3Mul(scale, new Vector3(x2, h12, z1));
                        vs[2] = b3Mul(scale, new Vector3(x1, h21, z2));

                        Vector3 n = b3Normalize(b3Cross(b3Sub(vs[1], vs[0]), b3Sub(vs[2], vs[0])));

                        float separation = b3PlaneSeparation(plane1, vs[2]);
                        float cosAngle = b3Dot(plane1.normal, n);
                        if (separation > 0.0f || cosAngle > cos5Deg)
                        {
                            flags1 |= (int)B3MeshEdgeFlags.b3_concaveEdge1;
                        }
                        if (separation < 0.0f || cosAngle > cos5Deg)
                        {
                            flags1 |= (int)B3MeshEdgeFlags.b3_inverseConcaveEdge1;
                        }
                    }

                    int rightCellIndex = row * (columnCount - 1) + column + 1;
                    if (column + 1 < columnCount - 1 && materialIndices[rightCellIndex] != B3_HEIGHT_FIELD_HOLE)
                    {
                        B3_ASSERT(0 <= rightCellIndex && rightCellIndex < cellCount);

                        int r = row;
                        int c = column + 1;

                        int i11 = r * columnCount + c;
                        int i12 = i11 + 1;
                        int i21 = (r + 1) * columnCount + c;
                        // int i22 = i21 + 1;

                        B3_ASSERT(i11 == index12);
                        B3_ASSERT(i21 == index22);

                        float h11 = heights[i11];
                        float h12 = heights[i12];
                        float h21 = heights[i21];
                        // float h22 = heights[i22];

                        float x1 = c;
                        float x2 = (c + 1);
                        float z1 = r;
                        float z2 = (r + 1);

                        // triangle 0
                        B3FixedArray3<Vector3> vs = default;
                        vs[0] = b3Mul(scale, new Vector3(x1, h11, z1));
                        vs[1] = b3Mul(scale, new Vector3(x1, h21, z2));
                        vs[2] = b3Mul(scale, new Vector3(x2, h12, z1));

                        Vector3 n = b3Normalize(b3Cross(b3Sub(vs[1], vs[0]), b3Sub(vs[2], vs[0])));

                        float separation = b3PlaneSeparation(plane2, vs[2]);
                        float cosAngle = b3Dot(plane2.normal, n);
                        if (separation > 0.0f || cosAngle > cos5Deg)
                        {
                            flags2 |= (int)B3MeshEdgeFlags.b3_concaveEdge1;
                        }
                        if (separation < 0.0f || cosAngle > cos5Deg)
                        {
                            flags2 |= (int)B3MeshEdgeFlags.b3_inverseConcaveEdge1;
                        }
                    }

                    B3_ASSERT(0 <= flags1 && flags1 <= 255);
                    B3_ASSERT(0 <= flags2 && flags2 <= 255);

                    flags[triangleIndex1] = (byte)flags1;
                    flags[triangleIndex2] = (byte)flags2;
                }
            }

            B3_ASSERT(triangleIndex == triangleCount);

            // b3MeshVertexFlags
            Span<byte> vertexFlags = b3Alloc<byte>(heightCount);
            b3MemSet<byte>(vertexFlags, (int)B3MeshVertexFlags.b3_flatVertex, heightCount);

            bool clockwise = hf.clockwise != 0;
            int cellColumnCount = columnCount - 1;
            int cellRowCount = rowCount - 1;

            for (int row = 0; row < rowCount; ++row)
            {
                for (int column = 0; column < columnCount; ++column)
                {
                    int index = row * columnCount + column;
                    Vector3 point = b3GetGridPoint(heights, columnCount, scale, row, column);

                    if (column < cellColumnCount)
                    {
                        bool below = row < cellRowCount && materialIndices[row * cellColumnCount + column] != B3_HEIGHT_FIELD_HOLE;
                        bool above = row > 0 && materialIndices[(row - 1) * cellColumnCount + column] != B3_HEIGHT_FIELD_HOLE;
                        if (below && above)
                        {
                            Vector3 next = b3GetGridPoint(heights, columnCount, scale, row, column + 1);
                            Vector3 normal1 = b3GetGridTriangleNormal(heights, columnCount, scale, row, column, false);
                            Vector3 normal2 = b3GetGridTriangleNormal(heights, columnCount, scale, row - 1, column, true);
                            b3MarkGridEdge(vertexFlags, index + 1, index, next, point, normal1, normal2, clockwise);
                        }
                        else if (below || above)
                        {
                            b3MarkGridBoundary(vertexFlags, index, index + 1);
                        }
                    }

                    if (row < cellRowCount)
                    {
                        bool right = column < cellColumnCount && materialIndices[row * cellColumnCount + column] != B3_HEIGHT_FIELD_HOLE;
                        bool left = column > 0 && materialIndices[row * cellColumnCount + column - 1] != B3_HEIGHT_FIELD_HOLE;
                        if (right && left)
                        {
                            Vector3 next = b3GetGridPoint(heights, columnCount, scale, row + 1, column);
                            Vector3 normal1 = b3GetGridTriangleNormal(heights, columnCount, scale, row, column, false);
                            Vector3 normal2 = b3GetGridTriangleNormal(heights, columnCount, scale, row, column - 1, true);
                            b3MarkGridEdge(vertexFlags, index, index + columnCount, point, next, normal1, normal2, clockwise);
                        }
                        else if (right || left)
                        {
                            b3MarkGridBoundary(vertexFlags, index, index + columnCount);
                        }
                    }

                    if (row < cellRowCount && column < cellColumnCount && materialIndices[row * cellColumnCount + column] != B3_HEIGHT_FIELD_HOLE)
                    {
                        Vector3 point21 = b3GetGridPoint(heights, columnCount, scale, row + 1, column);
                        Vector3 point12 = b3GetGridPoint(heights, columnCount, scale, row, column + 1);
                        Vector3 normal1 = b3GetGridTriangleNormal(heights, columnCount, scale, row, column, false);
                        Vector3 normal2 = b3GetGridTriangleNormal(heights, columnCount, scale, row, column, true);
                        b3MarkGridEdge(vertexFlags, index + columnCount, index + 1, point21, point12, normal1, normal2, clockwise);
                    }
                }
            }

            Span<byte> vertexBits = hf.vertexBits;
            for (int i = 0; i < heightCount; ++i)
            {
                if (vertexFlags[i] == 0)
                {
                    vertexBits[i >> 3] = (byte)(vertexBits[i >> 3] | (byte)(1 << (i & 7)));
                }
            }

            b3Free(vertexFlags);
            b3Free(decompressedHeights);

            hf.hash = 0;
            hf.byteCount = 2 * heightCount + cellCount + triangleCount + hf.vertexBits.Length + 136;
            hf.hash = b3HashHeightField(hf);

            return hf;
        }

        /// <summary>
        /// Decode the four corner vertices of a height field cell into local space.
        /// Output order matches the index naming used throughout this file:
        /// corners[0] = (column, row), corners[1] = (column + 1, row),
        /// corners[2] = (column, row + 1), corners[3] = (column + 1, row + 1).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3GetHeightFieldCellCorners(B3HeightFieldData hf, int row, int column, Span<Vector3> corners)
        {
            B3_ASSERT(0 <= row && row < hf.rowCount - 1 && 0 <= column && column < hf.columnCount - 1);

            int columnCount = hf.columnCount;
            int index11 = row * columnCount + column;
            int index12 = index11 + 1;
            int index21 = (row + 1) * columnCount + column;
            int index22 = index21 + 1;

            float minHeight = hf.minHeight;
            float heightScale = hf.heightScale;
            ReadOnlySpan<ushort> heights = b3GetHeightFieldCompressedHeights(hf);

            float height11 = minHeight + heightScale * heights[index11];
            float height12 = minHeight + heightScale * heights[index12];
            float height21 = minHeight + heightScale * heights[index21];
            float height22 = minHeight + heightScale * heights[index22];

            float x1 = column;
            float x2 = (column + 1);
            float z1 = row;
            float z2 = (row + 1);

            Vector3 scale = hf.scale;
            corners[0] = b3Mul(scale, new Vector3(x1, height11, z1));
            corners[1] = b3Mul(scale, new Vector3(x2, height12, z1));
            corners[2] = b3Mul(scale, new Vector3(x1, height21, z2));
            corners[3] = b3Mul(scale, new Vector3(x2, height22, z2));
        }

        /// <summary>
        /// Height field
        /// </summary>
        public static B3Triangle b3GetHeightFieldTriangle(B3HeightFieldData heightField, int triangleIndex)
        {
            B3_ASSERT(0 <= triangleIndex);
            B3_ASSERT(triangleIndex < 2 * (heightField.columnCount - 1) * (heightField.rowCount - 1));

            B3Triangle triangle = default;
            int columnCount = heightField.columnCount;
            int quadIndex = triangleIndex >> 1;
            int row = quadIndex / (columnCount - 1);
            int column = quadIndex - row * (columnCount - 1);

            int index11 = row * columnCount + column;
            int index12 = index11 + 1;
            int index21 = (row + 1) * columnCount + column;
            int index22 = index21 + 1;

            int cellIndex = row * (columnCount - 1) + column;

            B3_ASSERT(quadIndex == cellIndex);
            B3_ASSERT(b3GetHeightFieldMaterialIndices(heightField)[cellIndex] != B3_HEIGHT_FIELD_HOLE);

            B3FixedArray4<Vector3> corners = default;
            b3GetHeightFieldCellCorners(heightField, row, column, corners);

            if ((triangleIndex & 1) == 0)
            {
                triangle.vertices[0] = corners[0];
                triangle.vertices[1] = corners[2];
                triangle.vertices[2] = corners[1];
                triangle.i1 = index11;
                triangle.i2 = index21;
                triangle.i3 = index12;
            }
            else
            {
                triangle.vertices[0] = corners[3];
                triangle.vertices[1] = corners[1];
                triangle.vertices[2] = corners[2];
                triangle.i1 = index22;
                triangle.i2 = index12;
                triangle.i3 = index21;
            }

            if (heightField.clockwise != 0)
            {
                (triangle.vertices[1], triangle.vertices[2]) = (triangle.vertices[2], triangle.vertices[1]);
                (triangle.i2, triangle.i3) = (triangle.i3, triangle.i2);
            }

            return triangle;
        }

        public static int b3GetHeightFieldMaterial(B3HeightFieldData heightField, int triangleIndex)
        {
            B3_ASSERT(0 <= triangleIndex);
            B3_ASSERT(triangleIndex < 2 * (heightField.columnCount - 1) * (heightField.rowCount - 1));

            int cellIndex = triangleIndex >> 1;
            return b3GetHeightFieldMaterialIndices(heightField)[cellIndex];
        }

        public static bool b3GetHeightFieldNeighborNormal(B3HeightFieldData heightField, int triangleIndex, int edgeIndex, ref Vector3 normal)
        {
            B3_ASSERT(0 <= triangleIndex && triangleIndex < b3GetHeightFieldTriangleCount(heightField));
            B3_ASSERT(0 <= edgeIndex && edgeIndex < 3);

            if (heightField.clockwise != 0)
            {
                // Reflected
                edgeIndex = 2 - edgeIndex;
            }

            int cellColumnCount = heightField.columnCount - 1;
            int cellRowCount = heightField.rowCount - 1;
            int cellIndex = triangleIndex >> 1;
            int row = cellIndex / cellColumnCount;
            int column = cellIndex - row * cellColumnCount;
            bool odd = (triangleIndex & 1) == 1;

            // Get the row and column for the neighbor cell.
            if (edgeIndex == 0)
            {
                column += odd ? 1 : -1;
            }
            else if (edgeIndex == 2)
            {
                row += odd ? 1 : -1;
            }

            if (row < 0 || row >= cellRowCount || column < 0 || column >= cellColumnCount)
            {
                return false;
            }

            int neighborCell = row * cellColumnCount + column;

            ReadOnlySpan<byte> materialIndices = b3GetHeightFieldMaterialIndices(heightField);
            if (materialIndices[neighborCell] == B3_HEIGHT_FIELD_HOLE)
            {
                return false;
            }

            B3Triangle neighbor = b3GetHeightFieldTriangle(heightField, 2 * neighborCell + (odd ? 0 : 1));
            Vector3 e1 = b3Sub(neighbor.vertices[1], neighbor.vertices[0]);
            Vector3 e2 = b3Sub(neighbor.vertices[2], neighbor.vertices[0]);
            normal = b3Normalize(b3Cross(e1, e2));
            return true;
        }

        public static bool b3IsHeightFieldVertexConvex(B3HeightFieldData heightField, int triangleIndex, int vertexIndex)
        {
            B3_ASSERT(0 <= triangleIndex && triangleIndex < b3GetHeightFieldTriangleCount(heightField));
            B3_ASSERT(0 <= vertexIndex && vertexIndex < 3);

            if (heightField.vertexBits == null)
            {
                return false;
            }

            if (heightField.clockwise != 0)
            {
                vertexIndex = (3 - vertexIndex) % 3;
            }

            int columnCount = heightField.columnCount;
            int cellIndex = triangleIndex >> 1;
            int row = cellIndex / (columnCount - 1);
            int column = cellIndex - row * (columnCount - 1);

            ReadOnlySpan<int> offsets = [0, columnCount, 1, columnCount + 1, 1, columnCount];

            int index = row * columnCount + column + offsets[3 * (triangleIndex & 1) + vertexIndex];
            ReadOnlySpan<byte> vertexBits = heightField.vertexBits;
            return (vertexBits[index >> 3] & (1 << (index & 7))) != 0;
        }

        public static int b3GetHeightFieldVertexTriangles(B3HeightFieldData heightField, int vertex, Span<int> triangles)
        {
            int columnCount = heightField.columnCount;
            int cellColumnCount = columnCount - 1;
            int cellRowCount = heightField.rowCount - 1;
            int row = vertex / columnCount;
            int column = vertex - row * columnCount;

            Span<int> rowOffsets = [0, 0, -1, -1];
            Span<int> columnOffsets = [0, -1, 0, -1];
            Span<int> firstParity = [0, 0, 0, 1];
            Span<int> lastParity = [0, 1, 1, 1];

            ReadOnlySpan<byte> materialIndices = b3GetHeightFieldMaterialIndices(heightField);
            int count = 0;
            for (int i = 0; i < 4; ++i)
            {
                int cellRow = row + rowOffsets[i];
                int cellColumn = column + columnOffsets[i];
                if (cellRow < 0 || cellRow >= cellRowCount || cellColumn < 0 || cellColumn >= cellColumnCount)
                {
                    continue;
                }

                int cellIndex = cellRow * cellColumnCount + cellColumn;
                if (materialIndices[cellIndex] == B3_HEIGHT_FIELD_HOLE)
                {
                    continue;
                }

                for (int parity = firstParity[i]; parity <= lastParity[i]; ++parity)
                {
                    triangles[count] = 2 * cellIndex + parity;
                    count += 1;
                }
            }

            return count;
        }

        /// <summary>
        /// Compute the bounding box of a transformed height-field
        /// </summary>
        public static B3AABB b3ComputeHeightFieldAABB(B3HeightFieldData shape, B3Transform transform)
        {
            return b3AABB_Transform(transform, shape.aabb);
        }

        /// <summary>
        /// Ray cast versus height field in local space. A thin surface with no interior, so there is no overlap case.
        /// </summary>
        public static B3CastOutput b3RayCastHeightField(B3HeightFieldData heightField, in B3RayCastInput input)
        {
            B3ShapeCastInput shapeCastInput = default;
            shapeCastInput.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in input.origin), 1, 0.0f);
            shapeCastInput.translation = input.translation;
            shapeCastInput.maxFraction = input.maxFraction;

            return b3ShapeCastHeightField(heightField, shapeCastInput);
        }

        /// <summary>
        /// Shape cast versus a height field. Initial overlap is treated as a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCastHeightField(B3HeightFieldData heightField, in B3ShapeCastInput input)
        {
            B3AABB shapeBounds = b3MakeAABB(input.proxy.points, input.proxy.count, input.proxy.radius);
            Vector3 shapeTranslation = input.translation;
            Vector3 scale = heightField.scale;

            // The shape start is the center of the proxy.
            Vector3 shapeStart = b3AABB_Center(shapeBounds);
            Vector3 shapeDelta = b3MulSV(input.maxFraction, shapeTranslation);
            Vector3 shapeEnd = b3Add(shapeStart, shapeDelta);

            B3CastOutput result = default;

            Vector3 shapeExtents = b3AABB_Extents(shapeBounds);
            Vector3 margin = new Vector3(B3_MAX_AABB_MARGIN, B3_MAX_AABB_MARGIN, B3_MAX_AABB_MARGIN);
            B3AABB combinedBounds = new B3AABB
            {
                lowerBound = b3Sub(b3Sub(heightField.aabb.lowerBound, shapeExtents), margin),
                upperBound = b3Add(b3Add(heightField.aabb.upperBound, shapeExtents), margin),
            };

            float minFraction = 0.0f;
            float maxFraction = 0.0f;
            bool intersects = b3RayCastAABB(combinedBounds, shapeStart, shapeEnd, ref minFraction, ref maxFraction);
            if (intersects == false)
            {
                return result;
            }

            // These are for walking the grid, not the triangle cast.
            // The triangle cast uses the unclamped ray and fraction.
            Vector3 clampedStart = b3MulAdd(shapeStart, minFraction, shapeDelta);
            Vector3 clampedDelta = b3MulSV(maxFraction - minFraction, shapeDelta);
            Vector3 clampedEnd = b3Add(clampedStart, clampedDelta);

            // Preserve the un-shifted center sweep. clampedStart/clampedEnd get pushed out to the
            // leading box corner below to drive the grid DDA, but the swept-volume AABB used to
            // cull cells must stay centered on the actual shape path.
            Vector3 centerStart = clampedStart;
            Vector3 centerEnd = clampedEnd;

            // The grid traversal starts from the leading shape bounds corner
            float signX = 0.0f;
            float signZ = 0.0f;
            if (shapeTranslation.X >= 0.0f)
            {
                clampedStart.X += shapeExtents.X;
                signX = 1.0f;
            }
            else
            {
                clampedStart.X -= shapeExtents.X;
                signX = -1.0f;
            }

            if (shapeTranslation.Z >= 0.0f)
            {
                clampedStart.Z += shapeExtents.Z;
                signZ = 1.0f;
            }
            else
            {
                clampedStart.Z -= shapeExtents.Z;
                signZ = -1.0f;
            }

            // Shift the end as well
            clampedEnd = b3Add(clampedStart, clampedDelta);

            // Row and column range for the shape cast
            int columnStart = (int)MathF.Floor(clampedStart.X / scale.X);
            int columnEnd = (int)MathF.Floor(clampedEnd.X / scale.X);
            int rowStart = (int)MathF.Floor(clampedStart.Z / scale.Z);
            int rowEnd = (int)MathF.Floor(clampedEnd.Z / scale.Z);

            Vector3 absClampedDelta = b3Abs(clampedDelta);

            // Precompute increments for row and column traversal.
            // The ray can be slightly tilted yet remain within a single row or column
            // once rasterized.
            float deltaAlphaX = 0.0f;
            float nextFractionX = 0.0f;
            int deltaColumn = 0;

            if (columnStart < columnEnd)
            {
                B3_ASSERT(absClampedDelta.X > 0.0f);

                // Going forward on x columns
                deltaAlphaX = scale.X / absClampedDelta.X;
                nextFractionX = (scale.X * (columnStart + 1) - clampedStart.X) / absClampedDelta.X;
                deltaColumn = 1;
            }
            else if (columnEnd < columnStart)
            {
                B3_ASSERT(absClampedDelta.X > 0.0f);

                // Going backwards on x columns
                deltaAlphaX = scale.X / absClampedDelta.X;
                nextFractionX = (clampedStart.X - scale.X * columnStart) / absClampedDelta.X;
                deltaColumn = -1;
            }
            else
            {
                // Cast stays in a single column
                deltaAlphaX = 0.0f;
                nextFractionX = float.MaxValue;
                deltaColumn = 0;
            }

            float deltaAlphaZ = 0.0f;
            float nextFractionZ = 0.0f;
            int deltaRow = 0;

            if (rowStart < rowEnd)
            {
                B3_ASSERT(absClampedDelta.Z > 0.0f);

                // Going forward on z rows
                deltaAlphaZ = scale.Z / absClampedDelta.Z;
                nextFractionZ = (scale.Z * (rowStart + 1) - clampedStart.Z) / absClampedDelta.Z;
                deltaRow = 1;
            }
            else if (rowEnd < rowStart)
            {
                B3_ASSERT(absClampedDelta.Z > 0.0f);

                // Going backwards on z rows
                deltaAlphaZ = scale.Z / absClampedDelta.Z;
                nextFractionZ = (clampedStart.Z - scale.Z * rowStart) / absClampedDelta.Z;
                deltaRow = -1;
            }
            else
            {
                // Cast stays in a single row
                deltaAlphaZ = 0.0f;
                nextFractionZ = float.MaxValue;
                deltaRow = 0;
            }

            // Column and row range for 2D projected initial shape bounds
            int boxColumnHead = columnStart;
            int boxRowHead = rowStart;

            int boxColumnTail = (int)MathF.Floor((clampedStart.X - 2.0f * signX * shapeExtents.X) / scale.X);
            int boxRowTail = (int)MathF.Floor((clampedStart.Z - 2.0f * signZ * shapeExtents.Z) / scale.Z);

            float bestFraction = input.maxFraction;

            // nextFractionX / nextFractionZ advance in units of the clamped sweep
            // [minFraction, maxFraction], but bestFraction is a fraction of the full input
            // translation. Precompute the affine map from clamped space to input space so
            // the loop termination test compares like with like. Otherwise it can exit
            // early and miss a closer hit in a later cell.
            float gridFractionScale = input.maxFraction * (maxFraction - minFraction);
            float gridFractionOffset = input.maxFraction * minFraction;

            int rowCount = heightField.rowCount;
            int columnCount = heightField.columnCount;
            int cellCount = (heightField.rowCount - 1) * (heightField.columnCount - 1);

            B3ShapeCastPairInput pairInput = default;
            pairInput.proxyB = input.proxy;
            pairInput.transform = b3Transform_identity;
            pairInput.translationB = input.translation;
            pairInput.canEncroach = input.canEncroach;

            B3AABB castBounds = default;
            castBounds.lowerBound = b3Sub(b3Min(centerStart, centerEnd), shapeExtents);
            castBounds.upperBound = b3Add(b3Max(centerStart, centerEnd), shapeExtents);

            // The ray origin is the center of the shape.
            Vector128<float> rayOrigin = b3LoadV(in shapeStart.X);
            Vector128<float> rayTranslation = b3LoadV(in shapeTranslation.X);

            bool clockwise = heightField.clockwise != 0;

            while (true)
            {
                int column1 = 0;
                int column2 = 0;
                if (boxColumnTail < boxColumnHead)
                {
                    column1 = boxColumnTail;
                    column2 = boxColumnHead;
                }
                else
                {
                    column1 = boxColumnHead;
                    column2 = boxColumnTail;
                }

                int row1 = 0;
                int row2 = 0;
                if (boxRowTail < boxRowHead)
                {
                    row1 = boxRowTail;
                    row2 = boxRowHead;
                }
                else
                {
                    row1 = boxRowHead;
                    row2 = boxRowTail;
                }

                for (int row = row1; row <= row2; ++row)
                {
                    if (row < 0 || rowCount - 1 <= row)
                    {
                        continue;
                    }

                    for (int column = column1; column <= column2; ++column)
                    {
                        if (column < 0 || columnCount - 1 <= column)
                        {
                            continue;
                        }

                        int cellIndex = row * (columnCount - 1) + column;
                        B3_ASSERT(cellIndex < cellCount);

                        byte materialIndex = b3GetHeightFieldMaterialIndices(heightField)[cellIndex];
                        if (materialIndex == B3_HEIGHT_FIELD_HOLE)
                        {
                            continue;
                        }

                        B3FixedArray4<Vector3> corners = default;
                        b3GetHeightFieldCellCorners(heightField, row, column, corners);
                        Vector3 point11 = corners[0];
                        Vector3 point12 = corners[1];
                        Vector3 point21 = corners[2];
                        Vector3 point22 = corners[3];

                        if (clockwise)
                        {
                            (point12, point21) = (point21, point12);
                        }

                        // I know the min/max x and z values, but not the min/max heights.
                        B3AABB bounds = default;
                        bounds.lowerBound = b3Min(b3Min(point11, point12), b3Min(point21, point22));
                        bounds.upperBound = b3Max(b3Max(point11, point12), b3Max(point21, point22));

                        if (b3AABB_Overlaps(castBounds, bounds) == false)
                        {
                            continue;
                        }

                        int quadIndex = row * (columnCount - 1) + column;
                        int triangleIndex1 = 2 * quadIndex;
                        int triangleIndex2 = triangleIndex1 + 1;

                        if (input.proxy.count == 1 && input.proxy.radius == 0.0f)
                        {
                            // Ray cast
                            {
                                Vector128<float> vertex1 = b3LoadV(in point11.X);
                                Vector128<float> vertex2 = b3LoadV(in point21.X);
                                Vector128<float> vertex3 = b3LoadV(in point12.X);

                                float alpha = b3IntersectRayTriangle(rayOrigin, rayTranslation, vertex1, vertex2, vertex3);
                                B3_ASSERT(0.0f <= alpha && alpha <= 1.0f);

                                if (alpha < bestFraction)
                                {
                                    Vector3 edge1 = b3Sub(point21, point11);
                                    Vector3 edge2 = b3Sub(point12, point11);
                                    Vector3 normal = b3Cross(edge1, edge2);

                                    result.point = b3MulAdd(shapeStart, alpha, shapeTranslation);
                                    result.normal = b3Normalize(normal);
                                    result.fraction = alpha;
                                    result.triangleIndex = triangleIndex1;
                                    result.materialIndex = materialIndex;
                                    result.hit = true;
                                    bestFraction = alpha;
                                }
                            }

                            {
                                Vector128<float> vertex1 = b3LoadV(in point22.X);
                                Vector128<float> vertex2 = b3LoadV(in point12.X);
                                Vector128<float> vertex3 = b3LoadV(in point21.X);

                                float alpha = b3IntersectRayTriangle(rayOrigin, rayTranslation, vertex1, vertex2, vertex3);
                                B3_ASSERT(0.0f <= alpha && alpha <= 1.0f);

                                if (alpha < bestFraction)
                                {
                                    Vector3 edge1 = b3Sub(point22, point21);
                                    Vector3 edge2 = b3Sub(point12, point21);
                                    Vector3 normal = b3Cross(edge1, edge2);

                                    result.point = b3MulAdd(shapeStart, alpha, shapeTranslation);
                                    result.normal = b3Normalize(normal);
                                    result.fraction = alpha;
                                    result.triangleIndex = triangleIndex2;
                                    result.materialIndex = materialIndex;
                                    result.hit = true;
                                    bestFraction = alpha;
                                }
                            }
                        }
                        else
                        {
                            // Shape cast
                            {
                                // shapeStart is the center of the proxy.
                                float signedVolume = b3SignedVolume(point11, point21, point12, shapeStart);

                                if (signedVolume >= 0.0f)
                                {
                                    // Shift origin to first vertex
                                    Vector3 origin = point11;
                                    Span<Vector3> triangleVertices = [b3Vec3_zero, b3Sub(point21, origin), b3Sub(point12, origin)];
                                    pairInput.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);
                                    pairInput.maxFraction = bestFraction;
                                    pairInput.transform.p = b3Neg(origin);

                                    B3CastOutput pairOutput = b3ShapeCast(pairInput);

                                    if (pairOutput.hit)
                                    {
                                        bestFraction = pairOutput.fraction;
                                        result = pairOutput;
                                        result.point = b3Add(result.point, origin);
                                        result.triangleIndex = triangleIndex1;
                                        result.materialIndex = materialIndex;
                                    }
                                }
                            }

                            {
                                // shapeStart is the center of the proxy.
                                float signedVolume = b3SignedVolume(point21, point22, point12, shapeStart);

                                if (signedVolume >= 0.0f)
                                {
                                    // Shift origin to first vertex
                                    Vector3 origin = point21;
                                    Span<Vector3> triangleVertices = [b3Vec3_zero, b3Sub(point22, origin), b3Sub(point12, origin)];
                                    pairInput.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);
                                    pairInput.maxFraction = bestFraction;
                                    pairInput.transform.p = b3Neg(origin);

                                    B3CastOutput pairOutput = b3ShapeCast(pairInput);

                                    if (pairOutput.hit)
                                    {
                                        bestFraction = pairOutput.fraction;
                                        result = pairOutput;
                                        result.point = b3Add(result.point, origin);
                                        result.triangleIndex = triangleIndex2;
                                        result.materialIndex = materialIndex;
                                    }
                                }
                            }
                        }
                    }
                }

                // These fractions always increase to guarantee the loop eventually exits.
                // Map them from clamped-sweep space into input-translation space before
                // comparing against bestFraction.
                float inputFractionX = nextFractionX == float.MaxValue ? float.MaxValue : gridFractionOffset + nextFractionX * gridFractionScale;
                float inputFractionZ = nextFractionZ == float.MaxValue ? float.MaxValue : gridFractionOffset + nextFractionZ * gridFractionScale;
                if (inputFractionX > bestFraction && inputFractionZ > bestFraction)
                {
                    break;
                }

                // Advance the cast to the next column or row
                if (nextFractionX <= nextFractionZ)
                {
                    if (boxColumnHead == columnEnd)
                    {
                        // Hit the end already
                        break;
                    }

                    // Advance to next column
                    boxColumnHead += deltaColumn;

                    // Build a single column to cast
                    boxColumnTail = boxColumnHead;

                    if (shapeExtents.Z == 0.0f)
                    {
                        // Single row
                        boxRowTail = boxRowHead;
                    }
                    else
                    {
                        // Rasterize shape row
                        float rowIntercept = clampedStart.Z + nextFractionX * clampedDelta.Z;
                        boxRowTail = (int)MathF.Floor((rowIntercept - 2.0f * signZ * shapeExtents.Z) / scale.Z);
                    }

                    nextFractionX += deltaAlphaX;
                }
                else
                {
                    if (boxRowHead == rowEnd)
                    {
                        // Hit the end already
                        break;
                    }

                    // Advance to next row
                    boxRowHead += deltaRow;

                    // Build a single row to cast
                    boxRowTail = boxRowHead;

                    if (shapeExtents.X == 0.0f)
                    {
                        // Single column
                        boxColumnTail = boxColumnHead;
                    }
                    else
                    {
                        // Rasterize shape column
                        float columnIntercept = clampedStart.X + nextFractionZ * clampedDelta.X;
                        boxColumnTail = (int)MathF.Floor((columnIntercept - 2.0f * signX * shapeExtents.X) / scale.X);
                    }

                    nextFractionZ += deltaAlphaZ;
                }
            }

            return result;
        }

        /// <summary>
        /// Overlap shape versus height field
        /// </summary>
        public static bool b3OverlapHeightField(B3HeightFieldData shape, B3Transform shapeTransform, in B3ShapeProxy proxy)
        {
            B3FixedArray128<Vector3> buffer = default;
            B3ShapeProxy localProxy = b3MakeLocalProxy(proxy, shapeTransform, buffer);
            B3AABB aabb = b3ComputeProxyAABB(localProxy);

            Vector3 scale = shape.scale;
            int minRow = (int)MathF.Floor(aabb.lowerBound.Z / scale.Z);
            int maxRow = (int)MathF.Floor(aabb.upperBound.Z / scale.Z);
            int minCol = (int)MathF.Floor(aabb.lowerBound.X / scale.X);
            int maxCol = (int)MathF.Floor(aabb.upperBound.X / scale.X);

            Vector128<float> boundsMin = b3LoadV(in aabb.lowerBound.X);
            Vector128<float> boundsMax = b3LoadV(in aabb.upperBound.X);
            Vector128<float> boundsCenter = b3MulV(b3_halfV, b3AddV(boundsMin, boundsMax));
            Vector128<float> boundsExtent = b3SubV(boundsMax, boundsCenter);

            B3DistanceInput input = default;
            input.proxyB = localProxy;
            input.transform = b3Transform_identity;
            input.useRadii = true;

            B3SimplexCache cache = default;

            // Outer loop on rows and inner loop on columns so that triangle indices increase monotonically.
            for (int row = minRow; row <= maxRow; ++row)
            {
                if (row < 0 || shape.rowCount - 1 <= row)
                {
                    continue;
                }

                for (int column = minCol; column <= maxCol; ++column)
                {
                    if (column < 0 || shape.columnCount - 1 <= column)
                    {
                        continue;
                    }

                    int cellIndex = row * (shape.columnCount - 1) + column;
                    B3_ASSERT(cellIndex < (shape.rowCount - 1) * (shape.columnCount - 1));
                    byte material = b3GetHeightFieldMaterialIndices(shape)[cellIndex];
                    if (material == B3_HEIGHT_FIELD_HOLE)
                    {
                        continue;
                    }

                    B3FixedArray4<Vector3> corners = default;
                    b3GetHeightFieldCellCorners(shape, row, column, corners);
                    Vector3 point11 = corners[0];
                    Vector3 point12 = corners[1];
                    Vector3 point21 = corners[2];
                    Vector3 point22 = corners[3];

                    Vector128<float> v11 = b3LoadV(in point11.X);
                    Vector128<float> v12 = b3LoadV(in point12.X);
                    Vector128<float> v21 = b3LoadV(in point21.X);
                    Vector128<float> v22 = b3LoadV(in point22.X);

                    if (b3TestBoundsTriangleOverlap(boundsCenter, boundsExtent, v11, v21, v12))
                    {
                        Span<Vector3> triangleVertices = [point11, point21, point12];
                        input.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);

                        // reset the cache
                        cache.count = 0;

                        // get distance between triangle and query shape
                        B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);

                        float tolerance = 0.1f * B3_LINEAR_SLOP;
                        if (output.distance < tolerance)
                        {
                            // overlap detected
                            return true;
                        }
                    }

                    if (b3TestBoundsTriangleOverlap(boundsCenter, boundsExtent, v21, v22, v12))
                    {
                        Span<Vector3> triangleVertices = [point22, point12, point21];
                        input.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);

                        // reset the cache
                        cache.count = 0;

                        // get distance between triangle and query shape
                        B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);

                        float tolerance = 0.1f * B3_LINEAR_SLOP;
                        if (output.distance < tolerance)
                        {
                            // overlap detected
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Query a height field for triangles overlapping a bounding box in local space. May have false positives. Useful for
        /// debug draw.
        /// @param heightField the height field to query
        /// @param bounds the bounding box in local space
        /// @param fcn a user function to collect triangles
        /// @param context the context sent to the user function.
        /// </summary>
        public static void b3QueryHeightField(B3HeightFieldData heightField, B3AABB bounds, b3MeshQueryFcn fcn, object context)
        {
            Vector3 scale = heightField.scale;

            int minRow = (int)MathF.Floor(bounds.lowerBound.Z / scale.Z);
            int maxRow = (int)MathF.Floor(bounds.upperBound.Z / scale.Z);
            int minCol = (int)MathF.Floor(bounds.lowerBound.X / scale.X);
            int maxCol = (int)MathF.Floor(bounds.upperBound.X / scale.X);

            // Outer loop on rows and inner loop on columns so that triangle indices
            // increase monotonically.
            for (int row = minRow; row <= maxRow; ++row)
            {
                if (row < 0 || heightField.rowCount - 1 <= row)
                {
                    continue;
                }

                for (int column = minCol; column <= maxCol; ++column)
                {
                    if (column < 0 || heightField.columnCount - 1 <= column)
                    {
                        continue;
                    }

                    int cellIndex = row * (heightField.columnCount - 1) + column;
                    B3_ASSERT(cellIndex < (heightField.rowCount - 1) * (heightField.columnCount - 1));
                    byte material = b3GetHeightFieldMaterialIndices(heightField)[cellIndex];
                    if (material == B3_HEIGHT_FIELD_HOLE)
                    {
                        continue;
                    }

                    B3FixedArray4<Vector3> corners = default;
                    b3GetHeightFieldCellCorners(heightField, row, column, corners);
                    Vector3 point11 = corners[0];
                    Vector3 point12 = corners[1];
                    Vector3 point21 = corners[2];
                    Vector3 point22 = corners[3];

                    // I know the min/max x and z values, but not the min/max heights.
                    // This could be done with no branching in SIMD.
                    B3AABB cellBound = default;
                    cellBound.lowerBound = b3Min(b3Min(point11, point12), b3Min(point21, point22));
                    cellBound.upperBound = b3Max(b3Max(point11, point12), b3Max(point21, point22));

                    if (b3AABB_Overlaps(bounds, cellBound))
                    {
                        int quadIndex = row * (heightField.columnCount - 1) + column;
                        int triangleIndex = 2 * quadIndex;

                        if (heightField.clockwise != 0)
                        {
                            fcn(point11, point12, point21, triangleIndex, context);
                            fcn(point22, point21, point12, triangleIndex + 1, context);
                        }
                        else
                        {
                            fcn(point11, point21, point12, triangleIndex, context);
                            fcn(point22, point12, point21, triangleIndex + 1, context);
                        }
                    }
                }
            }
        }

        public static int b3CollideMoverAndHeightField(Span<B3PlaneResult> planes, int capacity, B3HeightFieldData shape, in B3Capsule mover)
        {
            B3DistanceInput distanceInput = default;
            distanceInput.proxyB = new B3ShapeProxy(b3GetCapsulePoints(mover), 2, 0.0f);
            distanceInput.transform = b3Transform_identity;
            distanceInput.useRadii = false;

            B3SimplexCache cache = default;

            float radius = mover.radius;
            Vector3 center = b3Lerp(mover.center1, mover.center2, 0.5f);
            Vector128<float> center1 = b3LoadV(in mover.center1.X);
            Vector128<float> center2 = b3LoadV(in mover.center2.X);
            Vector128<float> r = b3SplatV(radius);
            Vector128<float> boundsMin = b3SubV(b3MinV(center1, center2), r);
            Vector128<float> boundsMax = b3AddV(b3MaxV(center1, center2), r);
            Vector128<float> boundsCenter = b3MulV(b3_halfV, b3AddV(boundsMin, boundsMax));
            Vector128<float> boundsExtent = b3SubV(boundsMax, boundsCenter);

            float localMinX = b3GetXV(boundsMin);
            float localMinZ = b3GetZV(boundsMin);
            float localMaxX = b3GetXV(boundsMax);
            float localMaxZ = b3GetZV(boundsMax);

            Vector3 scale = shape.scale;
            int minRow = (int)MathF.Floor(localMinZ / scale.Z);
            int maxRow = (int)MathF.Floor(localMaxZ / scale.Z);
            int minCol = (int)MathF.Floor(localMinX / scale.X);
            int maxCol = (int)MathF.Floor(localMaxX / scale.X);

            bool clockWise = shape.clockwise != 0;

            int planeCount = 0;

            // Outer loop on rows and inner loop on columns so that triangle indices
            // increase monotonically.
            for (int row = minRow; row <= maxRow; ++row)
            {
                if (row < 0 || shape.rowCount - 1 <= row)
                {
                    continue;
                }

                for (int column = minCol; column <= maxCol; ++column)
                {
                    if (column < 0 || shape.columnCount - 1 <= column)
                    {
                        continue;
                    }

                    int cellIndex = row * (shape.columnCount - 1) + column;
                    B3_ASSERT(cellIndex < (shape.rowCount - 1) * (shape.columnCount - 1));
                    byte material = b3GetHeightFieldMaterialIndices(shape)[cellIndex];
                    if (material == B3_HEIGHT_FIELD_HOLE)
                    {
                        continue;
                    }

                    B3FixedArray4<Vector3> corners = default;
                    b3GetHeightFieldCellCorners(shape, row, column, corners);
                    Vector3 point11 = corners[0];
                    Vector3 point12 = corners[1];
                    Vector3 point21 = corners[2];
                    Vector3 point22 = corners[3];

                    if (clockWise)
                    {
                        (point12, point21) = (point21, point12);
                    }

                    Vector128<float> v11 = b3LoadV(in point11.X);
                    Vector128<float> v12 = b3LoadV(in point12.X);
                    Vector128<float> v21 = b3LoadV(in point21.X);
                    Vector128<float> v22 = b3LoadV(in point22.X);

                    bool overlap1 = b3TestBoundsTriangleOverlap(boundsCenter, boundsExtent, v11, v21, v12);
                    if (overlap1)
                    {
                        float signedVolume = b3SignedVolume(point11, point21, point12, center);

                        // Front side?
                        if (signedVolume >= 0.0f)
                        {
                            Span<Vector3> triangleVertices = [point11, point21, point12];
                            distanceInput.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);

                            // reset the cache
                            cache.count = 0;

                            // get distance between triangle and mover
                            B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);

                            if (distanceOutput.distance == 0.0f)
                            {
                                // deep overlap
                            }
                            else if (distanceOutput.distance <= mover.radius)
                            {
                                int triangleIndex = 2 * cellIndex;
                                B3Plane plane = new B3Plane { normal = distanceOutput.normal, offset = mover.radius - distanceOutput.distance };
                                planes[planeCount] = new B3PlaneResult
                                {
                                    plane = plane,
                                    point = distanceOutput.pointA,
                                    triangleIndex = triangleIndex,
                                    materialIndex = material,
                                };
                                planeCount += 1;

                                if (planeCount == capacity)
                                {
                                    return planeCount;
                                }
                            }
                        }
                    }

                    bool overlap2 = b3TestBoundsTriangleOverlap(boundsCenter, boundsExtent, v21, v22, v12);
                    if (overlap2)
                    {
                        float signedVolume = b3SignedVolume(point22, point12, point21, center);

                        // Front side?
                        if (signedVolume >= 0.0f)
                        {
                            Span<Vector3> triangleVertices = [point22, point12, point21];
                            distanceInput.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);

                            // reset the cache
                            cache.count = 0;

                            // get distance between triangle and mover
                            B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);

                            if (distanceOutput.distance == 0.0f)
                            {
                                // deep overlap
                            }
                            else if (distanceOutput.distance <= mover.radius)
                            {
                                int triangleIndex = 2 * cellIndex + 1;
                                B3Plane plane = new B3Plane { normal = distanceOutput.normal, offset = mover.radius - distanceOutput.distance };
                                planes[planeCount] = new B3PlaneResult
                                {
                                    plane = plane,
                                    point = distanceOutput.pointA,
                                    triangleIndex = triangleIndex,
                                    materialIndex = material,
                                };
                                planeCount += 1;

                                if (planeCount == capacity)
                                {
                                    return planeCount;
                                }
                            }
                        }
                    }
                }
            }

            return planeCount;
        }

        /// <summary>
        /// Create a grid as a height field.
        /// </summary>
        public static B3HeightFieldData b3CreateGrid(int rowCount, int columnCount, Vector3 scale, bool makeHoles)
        {
            int heightCount = rowCount * columnCount;
            float[] heights = b3Alloc<float>(heightCount);

            for (int i = 0; i < rowCount; ++i)
            {
                for (int j = 0; j < columnCount; ++j)
                {
                    int k = i * columnCount + j;
                    heights[k] = 0.0f;
                }
            }

            int cellCount = (rowCount - 1) * (columnCount - 1);
            byte[] materialIndices = b3Alloc<byte>(cellCount);

            for (int i = 0; i < rowCount - 1; ++i)
            {
                for (int j = 0; j < columnCount - 1; ++j)
                {
                    int k = i * (columnCount - 1) + j;

                    if (makeHoles && k > 0 && k % 16 == 0)
                    {
                        materialIndices[k] = B3_HEIGHT_FIELD_HOLE;
                    }
                    else
                    {
                        materialIndices[k] = 0;
                    }
                }
            }

            B3HeightFieldDef data = default;
            data.heights = heights;
            data.materialIndices = materialIndices;
            data.scale = scale;
            data.countX = columnCount;
            data.countZ = rowCount;
            data.globalMinimumHeight = -256.0f;
            data.globalMaximumHeight = 256.0f;
            data.clockwiseWinding = false;

            B3HeightFieldData heightField = b3CreateHeightField(data);

            b3Free(heights);
            b3Free(materialIndices);

            return heightField;
        }

        /// <summary>
        /// Create a wave grid as a height field.
        /// </summary>
        public static B3HeightFieldData b3CreateWave(int rowCount, int columnCount, Vector3 scale, float rowFrequency,
            float columnFrequency, bool makeHoles)
        {
            int heightCount = rowCount * columnCount;
            float[] heights = b3Alloc<float>(heightCount);

            float omegaZ = 2.0f * B3_PI * rowFrequency;
            float omegaX = 2.0f * B3_PI * columnFrequency;

            B3CosSin cs = default;

            for (int i = 0; i < rowCount; ++i)
            {
                cs = b3ComputeCosSin(omegaZ * i);
                float rowHeight = cs.sine;

                for (int j = 0; j < columnCount; ++j)
                {
                    int k = i * columnCount + j;
                    cs = b3ComputeCosSin(omegaX * j);
                    float columnHeight = cs.sine;
                    heights[k] = rowHeight * columnHeight;
                }
            }

            int cellCount = (rowCount - 1) * (columnCount - 1);
            byte[] materialIndices = b3Alloc<byte>(cellCount);

            for (int i = 0; i < rowCount - 1; ++i)
            {
                for (int j = 0; j < columnCount - 1; ++j)
                {
                    int k = i * (columnCount - 1) + j;

                    if (makeHoles && k > 0 && k % 16 == 0)
                    {
                        materialIndices[k] = B3_HEIGHT_FIELD_HOLE;
                    }
                    else
                    {
                        materialIndices[k] = 0;
                    }
                }
            }

            B3HeightFieldDef data = default;
            data.heights = heights;
            data.materialIndices = materialIndices;
            data.scale = scale;
            data.countX = columnCount;
            data.countZ = rowCount;
            data.globalMinimumHeight = -256.0f;
            data.globalMaximumHeight = 256.0f;
            data.clockwiseWinding = false;

            B3HeightFieldData heightField = b3CreateHeightField(data);

            b3Free(heights);
            b3Free(materialIndices);

            return heightField;
        }

        /// <summary>
        /// Destroy a height field.
        /// </summary>
        public static void b3DestroyHeightField(B3HeightFieldData heightField)
        {
            b3Free(heightField);
        }

        /// <summary>
        /// Save input height data to a file
        /// </summary>
        public static void b3DumpHeightData(in B3HeightFieldDef data, string fileName)
        {
            using StreamWriter file = new StreamWriter(fileName);
            CultureInfo c = CultureInfo.InvariantCulture;
            file.WriteLine(string.Create(c, $"{data.countX} {data.countZ}"));
            file.WriteLine(string.Create(c, $"{data.scale.X:F9} {data.scale.Y:F9} {data.scale.Z:F9}"));
            file.WriteLine(string.Create(c, $"{data.globalMinimumHeight:F9} {data.globalMaximumHeight:F9}"));
            file.WriteLine(data.clockwiseWinding ? "1" : "0");

            int heightCount = data.countX * data.countZ;
            for (int i = 0; i < heightCount; ++i)
            {
                file.WriteLine(data.heights[i].ToString("F9", c));
            }

            int materialCount = (data.countX - 1) * (data.countZ - 1);
            for (int i = 0; i < materialCount; ++i)
            {
                file.WriteLine(data.materialIndices[i].ToString(c));
            }
        }

        /// <summary>
        /// Create a height field by loading a previously saved height data
        /// </summary>
        public static B3HeightFieldData b3LoadHeightField(string fileName)
        {
            if (File.Exists(fileName) == false)
            {
                return null;
            }

            CultureInfo c = CultureInfo.InvariantCulture;
            string[] tokens = File.ReadAllText(fileName).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            try
            {
                int k = 0;
                B3HeightFieldDef data = default;
                data.countX = int.Parse(tokens[k++], c);
                data.countZ = int.Parse(tokens[k++], c);
                data.scale.X = float.Parse(tokens[k++], c);
                data.scale.Y = float.Parse(tokens[k++], c);
                data.scale.Z = float.Parse(tokens[k++], c);
                data.globalMinimumHeight = float.Parse(tokens[k++], c);
                data.globalMaximumHeight = float.Parse(tokens[k++], c);
                data.clockwiseWinding = int.Parse(tokens[k++], c) != 0;

                data.heights = new float[data.countX * data.countZ];
                for (int i = 0; i < data.heights.Length; ++i)
                {
                    data.heights[i] = float.Parse(tokens[k++], c);
                }

                data.materialIndices = new byte[(data.countX - 1) * (data.countZ - 1)];
                for (int i = 0; i < data.materialIndices.Length; ++i)
                {
                    data.materialIndices[i] = (byte)int.Parse(tokens[k++], c);
                }

                return b3CreateHeightField(data);
            }
            catch (Exception e) when (e is FormatException or IndexOutOfRangeException or OverflowException)
            {
                return null;
            }
        }
    }
}
