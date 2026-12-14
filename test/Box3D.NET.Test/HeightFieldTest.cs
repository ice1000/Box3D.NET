// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;
using static Box3D.NET.Test.MoverTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class HeightFieldTest
    {
        public const int BUMPY_COUNT_Z = 7;
        public const int BUMPY_COUNT_X = 9;

        [Test]
        public static void HeightFieldCreate()
        {
            Vector3 scale = new Vector3(1.0f, 1.0f, 1.0f);
            B3HeightFieldData hf = b3CreateGrid(4, 4, scale, false);

            Assert.That(hf.rowCount == 4);
            Assert.That(hf.columnCount == 4);
            Assert.That(hf.clockwise == 0);
            Assert.That(hf.version == B3_HEIGHT_FIELD_VERSION);

            Assert.That(hf.aabb.lowerBound.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(hf.aabb.lowerBound.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(hf.aabb.lowerBound.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            Assert.That((hf.aabb.upperBound.X - 3.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(hf.aabb.upperBound.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((hf.aabb.upperBound.Z - 3.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            b3DestroyHeightField(hf);
        }

        [Test]
        public static void HeightFieldTriangleIndex()
        {
            // Asymmetric grid (rows != cols) catches off-by-one errors between
            // vertex stride (columnCount) and cell stride (columnCount - 1).
            int rowCount = 4;
            int columnCount = 5;
            Vector3 scale = new Vector3(1.0f, 1.0f, 1.0f);
            B3HeightFieldData hf = b3CreateGrid(rowCount, columnCount, scale, false);

            int triangleCount = 2 * (rowCount - 1) * (columnCount - 1);

            for (int triangleIndex = 0; triangleIndex < triangleCount; ++triangleIndex)
            {
                int quadIndex = triangleIndex >> 1;
                int sub = triangleIndex & 1;
                int row = quadIndex / (columnCount - 1);
                int column = quadIndex - row * (columnCount - 1);

                int index11 = row * columnCount + column;
                int index12 = index11 + 1;
                int index21 = (row + 1) * columnCount + column;
                int index22 = index21 + 1;

                B3Triangle t = b3GetHeightFieldTriangle(hf, triangleIndex);

                if (sub == 0)
                {
                    // Triangle 0 (CCW): {11, 21, 12}
                    Assert.That(t.i1 == index11);
                    Assert.That(t.i2 == index21);
                    Assert.That(t.i3 == index12);
                }
                else
                {
                    // Triangle 1 (CCW): {22, 12, 21}
                    Assert.That(t.i1 == index22);
                    Assert.That(t.i2 == index12);
                    Assert.That(t.i3 == index21);
                }
            }

            b3DestroyHeightField(hf);
        }

        [Test]
        public static void HeightFieldWinding()
        {
            // Build the same flat 3x3 field with CCW and CW winding. The cross-product
            // normal of triangle 0 must flip sign accordingly.
            float[] heights = new float[9];
            byte[] materials = new byte[4];

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.0f, 1.0f, 1.0f);
            def.countX = 3;
            def.countZ = 3;
            def.globalMinimumHeight = -1.0f;
            def.globalMaximumHeight = 1.0f;

            def.clockwiseWinding = false;
            B3HeightFieldData ccw = b3CreateHeightField(def);

            def.clockwiseWinding = true;
            B3HeightFieldData cw = b3CreateHeightField(def);

            B3Triangle ta = b3GetHeightFieldTriangle(ccw, 0);
            B3Triangle tb = b3GetHeightFieldTriangle(cw, 0);

            Vector3 na = b3Normalize(b3Cross(b3Sub(ta.vertices[1], ta.vertices[0]), b3Sub(ta.vertices[2], ta.vertices[0])));
            Vector3 nb = b3Normalize(b3Cross(b3Sub(tb.vertices[1], tb.vertices[0]), b3Sub(tb.vertices[2], tb.vertices[0])));

            Assert.That(na.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((na.Y - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(na.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            Assert.That(nb.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((nb.Y + 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(nb.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            b3DestroyHeightField(ccw);
            b3DestroyHeightField(cw);
        }

        [Test]
        public static void RayCastFlatField()
        {
            // Build a flat 4x4 field with a tight quantization range so the recovered
            // surface stays within ~1e-5 of y=0 (b3CreateGrid uses -256..256 which
            // blows the 1/UINT16_MAX quantum up to ~4e-3 in y).
            float[] heights = new float[16];
            byte[] materials = new byte[9];

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.0f, 1.0f, 1.0f);
            def.countX = 4;
            def.countZ = 4;
            def.globalMinimumHeight = -1.0f;
            def.globalMaximumHeight = 1.0f;
            def.clockwiseWinding = false;

            B3HeightFieldData hf = b3CreateHeightField(def);

            // Origin sits clearly inside triangle 0 of cell (1, 1). Off the cell
            // diagonal x+z = 3. The translation overshoots the surface so the hit
            // fraction is strictly less than maxFraction.
            B3RayCastInput input = default;
            input.origin = new Vector3(1.25f, 10.0f, 1.25f);
            input.translation = new Vector3(0.0f, -20.0f, 0.0f);
            input.maxFraction = 1.0f;

            B3CastOutput @out = b3RayCastHeightField(hf, input);

            Assert.That(@out.hit == true);
            Assert.That((@out.fraction - 0.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(@out.normal.X, Is.InRange(-1e-5f, 1e-5f));
            Assert.That((@out.normal.Y - 1.0f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(@out.normal.Z, Is.InRange(-1e-5f, 1e-5f));

            b3DestroyHeightField(hf);
        }

        [Test]
        public static void OverlapAtSurface()
        {
            Vector3 scale = new Vector3(1.0f, 1.0f, 1.0f);
            B3HeightFieldData hf = b3CreateGrid(4, 4, scale, false);

            // Sphere center 1.0 above the surface, radius 0.5. Clear gap.
            Vector3 above = new Vector3(1.5f, 1.0f, 1.5f);
            B3ShapeProxy proxyAbove = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in above), 1, 0.5f);
            bool hitAbove = b3OverlapHeightField(hf, b3Transform_identity, proxyAbove);
            Assert.That(hitAbove == false);

            // Sphere centered on the surface. Radius pokes through.
            Vector3 through = new Vector3(1.5f, 0.0f, 1.5f);
            B3ShapeProxy proxyThrough = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in through), 1, 0.5f);
            bool hitThrough = b3OverlapHeightField(hf, b3Transform_identity, proxyThrough);
            Assert.That(hitThrough == true);

            b3DestroyHeightField(hf);
        }

        [Test]
        public static void FileRoundtrip()
        {
            float[] heights = [0.0f, 0.5f, -0.3f, 0.1f, 0.0f, 0.0f, 0.0f, 0.2f, 0.0f];
            byte[] materials = [0, B3_HEIGHT_FIELD_HOLE, 1, 2];

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.5f, 2.0f, 0.75f);
            def.countX = 3;
            def.countZ = 3;
            def.globalMinimumHeight = -1.0f;
            def.globalMaximumHeight = 1.0f;
            def.clockwiseWinding = true;

            string path = "test_height_field_roundtrip.dat";
            b3DumpHeightData(def, path);

            B3HeightFieldData loaded = b3LoadHeightField(path);
            File.Delete(path);

            Assert.That(loaded != null);
            Assert.That(loaded.rowCount == def.countZ);
            Assert.That(loaded.columnCount == def.countX);
            Assert.That(loaded.clockwise == (def.clockwiseWinding ? 1 : 0));

            Assert.That((loaded.scale.X - def.scale.X), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((loaded.scale.Y - def.scale.Y), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((loaded.scale.Z - def.scale.Z), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((loaded.minHeight - def.globalMinimumHeight), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((loaded.maxHeight - def.globalMaximumHeight), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            int cellCount = (def.countX - 1) * (def.countZ - 1);
            for (int i = 0; i < cellCount; ++i)
            {
                Assert.That(b3GetHeightFieldMaterialIndices(loaded)[i] == materials[i]);
            }

            // Recovered heights round-trip within the quantization tolerance.
            float quantum = (def.globalMaximumHeight - def.globalMinimumHeight) / ushort.MaxValue;
            for (int i = 0; i < def.countX * def.countZ; ++i)
            {
                float recovered = loaded.minHeight + loaded.heightScale * b3GetHeightFieldCompressedHeights(loaded)[i];
                Assert.That((recovered - heights[i]), Is.InRange(-(2.0f * quantum), (2.0f * quantum)));
            }

            b3DestroyHeightField(loaded);
        }

        [Test]
        public static void ShapeCastVerticalStraddle()
        {
            // Regression: a vertical shape cast whose swept volume straddles a cell
            // boundary must test every cell it overlaps. The field is flat at y = 0 with
            // only cell (0,0) solid; the surrounding cells are holes. Each sphere is
            // dropped straight down with its center nudged just past a boundary of the
            // solid cell, so that cell sits on the trailing (-x / -z) side of the sweep.
            // A cull AABB pinned to the leading box corner skips the solid cell entirely
            // and reports a miss.
            float[] heights = new float[9];
            byte[] materials = [0, B3_HEIGHT_FIELD_HOLE, B3_HEIGHT_FIELD_HOLE, B3_HEIGHT_FIELD_HOLE];

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.0f, 1.0f, 1.0f);
            def.countX = 3;
            def.countZ = 3;
            def.globalMinimumHeight = -1.0f;
            def.globalMaximumHeight = 1.0f;
            def.clockwiseWinding = false;

            B3HeightFieldData hf = b3CreateHeightField(def);

            // Solid cell (0,0) spans x,z in [0,1]. Radius 0.3 with the center 0.05 past a
            // boundary still reaches back into the solid cell.
            float radius = 0.3f;

            // Straddle the x = 1 edge: solid cell is on the -x side. Contact lands on the
            // cell edge, sqrt(0.05^2 + cy^2) = radius -> cy = 0.2958040,
            // fraction = (10 - cy) / 20 = 0.4852098.
            {
                Vector3 center = new Vector3(1.05f, 10.0f, 0.5f);
                B3ShapeCastInput input = default;
                input.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in center), 1, radius);
                input.translation = new Vector3(0.0f, -20.0f, 0.0f);
                input.maxFraction = 1.0f;

                B3CastOutput @out = b3ShapeCastHeightField(hf, input);
                Assert.That(@out.hit == true);
                Assert.That((@out.fraction - 0.4852098f), Is.InRange(-2e-3f, 2e-3f));
            }

            // Straddle the z = 1 edge: solid cell is on the -z side (same geometry).
            {
                Vector3 center = new Vector3(0.5f, 10.0f, 1.05f);
                B3ShapeCastInput input = default;
                input.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in center), 1, radius);
                input.translation = new Vector3(0.0f, -20.0f, 0.0f);
                input.maxFraction = 1.0f;

                B3CastOutput @out = b3ShapeCastHeightField(hf, input);
                Assert.That(@out.hit == true);
                Assert.That((@out.fraction - 0.4852098f), Is.InRange(-2e-3f, 2e-3f));
            }

            // Straddle the (1,1) corner: solid cell is diagonally trailing. Contact lands
            // on the corner vertex, sqrt(2*0.05^2 + cy^2) = radius -> cy = 0.2915476,
            // fraction = (10 - cy) / 20 = 0.4854226.
            {
                Vector3 center = new Vector3(1.05f, 10.0f, 1.05f);
                B3ShapeCastInput input = default;
                input.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in center), 1, radius);
                input.translation = new Vector3(0.0f, -20.0f, 0.0f);
                input.maxFraction = 1.0f;

                B3CastOutput @out = b3ShapeCastHeightField(hf, input);
                Assert.That(@out.hit == true);
                Assert.That((@out.fraction - 0.4854226f), Is.InRange(-2e-3f, 2e-3f));
            }

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// Brute-force shape cast: cast the proxy against every (non-hole) triangle and
        /// keep the closest hit. This is the ground truth for b3ShapeCastHeightField.
        /// </summary>
        public static B3CastOutput BruteForceShapeCast(B3HeightFieldData hf, in B3ShapeCastInput input)
        {
            B3CastOutput best = default;
            float bestFraction = input.maxFraction;

            int triangleCount = b3GetHeightFieldTriangleCount(hf);
            for (int t = 0; t < triangleCount; ++t)
            {
                int cellIndex = t >> 1;
                if (b3GetHeightFieldMaterialIndices(hf)[cellIndex] == B3_HEIGHT_FIELD_HOLE)
                {
                    continue;
                }

                B3Triangle tri = b3GetHeightFieldTriangle(hf, t);

                B3ShapeCastPairInput pair = default;
                pair.proxyA = new B3ShapeProxy(tri.vertices, 3, 0.0f);
                pair.proxyB = input.proxy;
                pair.transform = b3Transform_identity;
                pair.translationB = input.translation;
                pair.maxFraction = bestFraction;
                pair.canEncroach = input.canEncroach;

                B3CastOutput @out = b3ShapeCast(pair);
                if (@out.hit && @out.fraction < bestFraction)
                {
                    bestFraction = @out.fraction;
                    best = @out;
                    best.triangleIndex = t;
                }
            }

            return best;
        }

        [Test]
        public static void ShapeCastBruteForce()
        {
            // b3ShapeCastHeightField walks the grid and culls cells; the brute-force cast
            // against every triangle is the ground truth. The grid walk must never miss a
            // closer hit, regardless of cast direction, origin or radius.
            Vector3 scale = new Vector3(2.0f, 1.5f, 2.0f);
            B3HeightFieldData hf = b3CreateWave(10, 10, scale, 0.1f, 0.03333f, false);

            // Documented repro from sample/sample_mesh.cpp "Height Field": a sphere cast
            // that moves only in z (and y). Body at (-9,0,-9), world origin (5.5,4,2.913)
            // -> local (14.5,4,11.913). The grid walk used to terminate one row early
            // because it compared a clamped-sweep fraction against an input-space one.
            {
                Vector3 origin = new Vector3(14.5f, 4.0f, 11.913f);
                B3ShapeCastInput input = default;
                input.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in origin), 1, 0.2f);
                input.translation = new Vector3(0.0f, -8.0f, 6.397f);
                input.maxFraction = 1.0f;

                B3CastOutput grid = b3ShapeCastHeightField(hf, input);
                B3CastOutput brute = BruteForceShapeCast(hf, input);
                Assert.That(brute.hit == true);
                Assert.That(grid.hit == brute.hit);
                Assert.That((grid.fraction - brute.fraction), Is.InRange(-2e-3f, 2e-3f));
            }

            // Sweep origins across the field with assorted directions and radii.
            Span<float> radii = [0.15f, 0.4f, 0.9f];
            Span<Vector3> deltas = [new Vector3(0.0f, -8.0f, 0.0f), new Vector3(0.0f, -8.0f, 6.4f), new Vector3(5.1f, -8.0f, 0.0f), new Vector3(0.0f, -8.0f, -6.4f), new Vector3(-5.1f, -8.0f, 0.0f), new Vector3(6.0f, -8.0f, 5.0f), new Vector3(-7.0f, -8.0f, 4.0f), new Vector3(9.0f, -3.0f, -9.0f)];

            int failures = 0;
            for (int xi = 0; xi < 5; ++xi)
            {
                for (int zi = 0; zi < 5; ++zi)
                {
                    // 0.05 nudge keeps the swept box straddling cell boundaries.
                    Vector3 origin = new Vector3(1.0f + 4.0f * xi + 0.05f, 4.0f, 1.0f + 4.0f * zi + 0.05f);

                    for (int di = 0; di < (int)((ulong)(8 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++di)
                    {
                        for (int ri = 0; ri < (int)((ulong)(3 * sizeof(float)) / (ulong)sizeof(float)); ++ri)
                        {
                            B3ShapeCastInput input = default;
                            input.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in origin), 1, radii[ri]);
                            input.translation = deltas[di];
                            input.maxFraction = 1.0f;

                            B3CastOutput grid = b3ShapeCastHeightField(hf, input);
                            B3CastOutput brute = BruteForceShapeCast(hf, input);

                            float diff = grid.fraction - brute.fraction;
                            diff = diff < 0.0f ? -diff : diff;

                            if (grid.hit != brute.hit || (brute.hit && diff > 2e-3f))
                            {
                                Console.WriteLine($"  mismatch: origin=({origin.X:F2},{origin.Y:F2},{origin.Z:F2}) delta=({deltas[di].X:F2},{deltas[di].Y:F2},{deltas[di].Z:F2}) r={radii[ri]:F2} grid(hit={grid.hit},f={grid.fraction:F5}) brute(hit={brute.hit},f={brute.fraction:F5} tri={brute.triangleIndex})");
                                failures += 1;
                            }
                        }
                    }
                }
            }

            Assert.That(failures == 0);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// Brute-force ray cast: cast the ray against every (non-hole) triangle and keep
        /// the closest hit. b3GetHeightFieldTriangle returns vertices in the same winding
        /// order that b3ShapeCastHeightField feeds to b3IntersectRayTriangle, so this is a
        /// pure traversal/culling check. The per-triangle math is identical.
        /// </summary>
        public static B3CastOutput BruteForceRayCast(B3HeightFieldData hf, in B3RayCastInput input)
        {
            B3CastOutput best = default;
            float bestFraction = input.maxFraction;

            Vector128<float> rayStart = b3LoadV(in input.origin.X);
            Vector128<float> rayDelta = b3LoadV(in input.translation.X);

            int triangleCount = b3GetHeightFieldTriangleCount(hf);
            for (int t = 0; t < triangleCount; ++t)
            {
                int cellIndex = t >> 1;
                if (b3GetHeightFieldMaterialIndices(hf)[cellIndex] == B3_HEIGHT_FIELD_HOLE)
                {
                    continue;
                }

                B3Triangle tri = b3GetHeightFieldTriangle(hf, t);
                Vector128<float> v1 = b3LoadV(in tri.vertices[0].X);
                Vector128<float> v2 = b3LoadV(in tri.vertices[1].X);
                Vector128<float> v3 = b3LoadV(in tri.vertices[2].X);

                // b3IntersectRayTriangle returns 1.0 on a miss.
                float alpha = b3IntersectRayTriangle(rayStart, rayDelta, v1, v2, v3);
                if (alpha < bestFraction)
                {
                    bestFraction = alpha;
                    best.hit = true;
                    best.fraction = alpha;
                    best.triangleIndex = t;
                }
            }

            return best;
        }

        [Test]
        public static void RayCastBruteForce()
        {
            // b3RayCastHeightField routes through the same grid walk as the shape cast
            // (radius-zero point proxy), so it is subject to the same early-termination
            // bug. The brute-force cast against every triangle is the ground truth.
            Vector3 scale = new Vector3(2.0f, 1.5f, 2.0f);
            B3HeightFieldData hf = b3CreateWave(10, 10, scale, 0.1f, 0.03333f, false);

            Span<Vector3> deltas = [new Vector3(0.0f, -8.0f, 0.0f), new Vector3(0.0f, -8.0f, 12.0f), new Vector3(12.0f, -8.0f, 0.0f), new Vector3(0.0f, -8.0f, -12.0f), new Vector3(-12.0f, -8.0f, 0.0f), new Vector3(14.0f, -8.0f, 11.0f), new Vector3(-13.0f, -8.0f, 9.0f), new Vector3(16.0f, -4.0f, -15.0f)];

            int failures = 0;
            for (int xi = 0; xi < 5; ++xi)
            {
                for (int zi = 0; zi < 5; ++zi)
                {
                    // 0.05 nudge keeps the ray off cell boundaries.
                    Vector3 origin = new Vector3(1.0f + 4.0f * xi + 0.05f, 4.0f, 1.0f + 4.0f * zi + 0.05f);

                    for (int di = 0; di < (int)((ulong)(8 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++di)
                    {
                        B3RayCastInput input = default;
                        input.origin = origin;
                        input.translation = deltas[di];
                        input.maxFraction = 1.0f;

                        B3CastOutput grid = b3RayCastHeightField(hf, input);
                        B3CastOutput brute = BruteForceRayCast(hf, input);

                        float diff = grid.fraction - brute.fraction;
                        diff = diff < 0.0f ? -diff : diff;

                        if (grid.hit != brute.hit || (brute.hit && diff > 1e-4f))
                        {
                            Console.WriteLine($"  mismatch: origin=({origin.X:F2},{origin.Y:F2},{origin.Z:F2}) delta=({deltas[di].X:F2},{deltas[di].Y:F2},{deltas[di].Z:F2}) grid(hit={grid.hit},f={grid.fraction:F6} tri={grid.triangleIndex}) brute(hit={brute.hit},f={brute.fraction:F6} tri={brute.triangleIndex})");
                            failures += 1;
                        }
                    }
                }
            }

            Assert.That(failures == 0);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// Flat 3x3 vertex field at y = 0, one cell material per entry. Caller destroys.
        /// </summary>
        public static B3HeightFieldData MakeFlatField(byte[] materials, bool clockwise)
        {
            float[] heights = new float[9];

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.0f, 1.0f, 1.0f);
            def.countX = 3;
            def.countZ = 3;
            def.globalMinimumHeight = -1.0f;
            def.globalMaximumHeight = 1.0f;
            def.clockwiseWinding = clockwise;

            return b3CreateHeightField(def);
        }

        [Test]
        public static void ShapeCastBackside()
        {
            byte[] materials = [1, 0, 0, 0];
            B3HeightFieldData hf = MakeFlatField(materials, false);

            // Falling onto the front (upper) face reports the hit, the triangle, and its material.
            // The surface sits at y = 0, so a sphere of radius 0.2 stops with its center at y = 0.2.
            Vector3 above = new Vector3(0.3f, 5.0f, 0.25f);
            B3ShapeCastInput down = default;
            down.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in above), 1, 0.2f);
            down.translation = new Vector3(0.0f, -10.0f, 0.0f);
            down.maxFraction = 1.0f;

            B3CastOutput @out = b3ShapeCastHeightField(hf, down);
            Assert.That(@out.hit == true);
            Assert.That((@out.fraction - 0.48f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That(@out.normal.Y > 0.99f);
            Assert.That(@out.triangleIndex == 0 || @out.triangleIndex == 1);
            Assert.That(@out.materialIndex == 1);

            // Rising from behind the face is culled
            Vector3 below = new Vector3(0.3f, -5.0f, 0.25f);
            B3ShapeCastInput up = default;
            up.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in below), 1, 0.2f);
            up.translation = new Vector3(0.0f, 10.0f, 0.0f);
            up.maxFraction = 1.0f;

            B3CastOutput missed = b3ShapeCastHeightField(hf, up);
            Assert.That(missed.hit == false);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// A clockwise height field faces down, see HeightFieldWinding. Shape cast backside
        /// culling must respect the flag: a rising sphere hits from below, not from above.
        /// </summary>
        [Test]
        public static void ShapeCastClockwiseWinding()
        {
            byte[] materials = [1, 0, 0, 0];
            B3HeightFieldData hf = MakeFlatField(materials, true);

            Vector3 below = new Vector3(0.3f, -5.0f, 0.25f);
            B3ShapeCastInput up = default;
            up.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in below), 1, 0.2f);
            up.translation = new Vector3(0.0f, 10.0f, 0.0f);
            up.maxFraction = 1.0f;

            B3CastOutput @out = b3ShapeCastHeightField(hf, up);
            Assert.That(@out.hit == true);
            Assert.That((@out.fraction - 0.48f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That(@out.normal.Y < -0.99f);
            Assert.That(@out.triangleIndex == 0 || @out.triangleIndex == 1);
            Assert.That(@out.materialIndex == 1);

            Vector3 above = new Vector3(0.3f, 5.0f, 0.25f);
            B3ShapeCastInput down = default;
            down.proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in above), 1, 0.2f);
            down.translation = new Vector3(0.0f, -10.0f, 0.0f);
            down.maxFraction = 1.0f;

            B3CastOutput missed = b3ShapeCastHeightField(hf, down);
            Assert.That(missed.hit == false);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// Ray casts run through the shape cast. The default winding faces up, so a ray from below is the
        /// back side and gets culled.
        /// </summary>
        [Test]
        public static void RayCastBackside()
        {
            byte[] materials = [1, 0, 0, 0];
            B3HeightFieldData hf = MakeFlatField(materials, false);

            B3RayCastInput down = default;
            down.origin = new Vector3(0.3f, 5.0f, 0.25f);
            down.translation = new Vector3(0.0f, -10.0f, 0.0f);
            down.maxFraction = 1.0f;

            B3CastOutput @out = b3RayCastHeightField(hf, down);
            Assert.That(@out.hit == true);
            Assert.That((@out.fraction - 0.5f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.normal.Y > 0.99f);
            Assert.That(@out.triangleIndex == 0 || @out.triangleIndex == 1);
            Assert.That(@out.materialIndex == 1);

            B3RayCastInput up = default;
            up.origin = new Vector3(0.3f, -5.0f, 0.25f);
            up.translation = new Vector3(0.0f, 10.0f, 0.0f);
            up.maxFraction = 1.0f;

            B3CastOutput missed = b3RayCastHeightField(hf, up);
            Assert.That(missed.hit == false);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// A clockwise field faces down. The winding swap already flips the triangle, so the ray normal
        /// must not be flipped a second time.
        /// </summary>
        [Test]
        public static void RayCastClockwiseWinding()
        {
            byte[] materials = [1, 0, 0, 0];
            B3HeightFieldData hf = MakeFlatField(materials, true);

            B3RayCastInput up = default;
            up.origin = new Vector3(0.3f, -5.0f, 0.25f);
            up.translation = new Vector3(0.0f, 10.0f, 0.0f);
            up.maxFraction = 1.0f;

            B3CastOutput @out = b3RayCastHeightField(hf, up);
            Assert.That(@out.hit == true);
            Assert.That((@out.fraction - 0.5f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.normal.Y < -0.99f);
            Assert.That(@out.triangleIndex == 0 || @out.triangleIndex == 1);
            Assert.That(@out.materialIndex == 1);

            B3RayCastInput down = default;
            down.origin = new Vector3(0.3f, 5.0f, 0.25f);
            down.translation = new Vector3(0.0f, -10.0f, 0.0f);
            down.maxFraction = 1.0f;

            B3CastOutput missed = b3RayCastHeightField(hf, down);
            Assert.That(missed.hit == false);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// A bumpy field with holes, so cells have every mix of interior, border and hole neighbors
        /// </summary>
        public static B3HeightFieldData MakeBumpyField(bool clockwise)
        {
            float[] heights = new float[63];
            for (int i = 0; i < BUMPY_COUNT_Z; ++i)
            {
                for (int j = 0; j < BUMPY_COUNT_X; ++j)
                {
                    heights[i * BUMPY_COUNT_X + j] = MathF.Sin(0.9f * i) * MathF.Cos(0.7f * j) + 0.1f * ((i * j) % 3);
                }
            }

            byte[] materials = new byte[48];
            materials[9] = B3_HEIGHT_FIELD_HOLE;
            materials[20] = B3_HEIGHT_FIELD_HOLE;
            materials[47] = B3_HEIGHT_FIELD_HOLE;

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.5f, 0.8f, 0.5f);
            def.countX = BUMPY_COUNT_X;
            def.countZ = BUMPY_COUNT_Z;
            def.globalMinimumHeight = -2.0f;
            def.globalMaximumHeight = 2.0f;
            def.clockwiseWinding = clockwise;
            return b3CreateHeightField(def);
        }

        public static bool IsHole(B3HeightFieldData hf, int triangleIndex)
        {
            return b3GetHeightFieldMaterial(hf, triangleIndex) == B3_HEIGHT_FIELD_HOLE;
        }

        public static Vector3 TriangleNormal(B3Triangle triangle)
        {
            Vector3 e1 = b3Sub(triangle.vertices[1], triangle.vertices[0]);
            Vector3 e2 = b3Sub(triangle.vertices[2], triangle.vertices[0]);
            return b3Normalize(b3Cross(e1, e2));
        }

        /// <summary>
        /// Neighbors found by brute force over shared grid points must match the grid walk
        /// </summary>
        [Test]
        public static void HeightFieldNeighborNormals()
        {
            for (int pass = 0; pass < 2; ++pass)
            {
                B3HeightFieldData hf = MakeBumpyField(pass == 1);
                int triangleCount = b3GetHeightFieldTriangleCount(hf);
                int interiorCount = 0;
                int boundaryCount = 0;

                for (int i = 0; i < triangleCount; ++i)
                {
                    if (IsHole(hf, i))
                    {
                        continue;
                    }

                    B3Triangle triangle = b3GetHeightFieldTriangle(hf, i);
                    Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];

                    for (int k = 0; k < 3; ++k)
                    {
                        int a = indices[k];
                        int b = indices[(k + 1) % 3];

                        int neighbor = B3_NULL_INDEX;
                        for (int j = 0; j < triangleCount && neighbor == B3_NULL_INDEX; ++j)
                        {
                            if (j == i || IsHole(hf, j))
                            {
                                continue;
                            }

                            B3Triangle other = b3GetHeightFieldTriangle(hf, j);
                            Span<int> otherIndices = [other.i1, other.i2, other.i3];
                            for (int m = 0; m < 3; ++m)
                            {
                                if (otherIndices[m] == b && otherIndices[(m + 1) % 3] == a)
                                {
                                    neighbor = j;
                                }
                            }
                        }

                        Vector3 normal = default;
                        bool found = b3GetHeightFieldNeighborNormal(hf, i, k, ref normal);
                        Assert.That(found == (neighbor != B3_NULL_INDEX));

                        if (found == false)
                        {
                            boundaryCount += 1;
                            continue;
                        }

                        interiorCount += 1;
                        Vector3 expected = TriangleNormal(b3GetHeightFieldTriangle(hf, neighbor));
                        Assert.That(b3Dot(normal, expected) > 0.99999f);
                    }
                }

                Assert.That(interiorCount > 0);
                Assert.That(boundaryCount > 0);
                b3DestroyHeightField(hf);
            }
        }

        /// <summary>
        /// The shape level lookup dispatches to the mesh and height field versions
        /// </summary>
        [Test]
        public static void NeighborNormalDispatch()
        {
            B3HeightFieldData hf = MakeBumpyField(false);
            B3Shape heightShape = new B3Shape();
            heightShape.type = B3ShapeType.b3_heightShape;
            heightShape.us.heightField = hf;

            Vector3 normal1 = default;
            Vector3 normal2 = default;
            Assert.That(b3GetNeighborNormal(heightShape, 1, 1, ref normal1));
            Assert.That(b3GetHeightFieldNeighborNormal(hf, 1, 1, ref normal2));
            Assert.That(normal1.X == normal2.X && normal1.Y == normal2.Y && normal1.Z == normal2.Z);
            b3DestroyHeightField(hf);

            B3MeshData data = b3CreateWaveMesh(4, 4, 1.0f, 0.5f, 0.2f, 0.15f);
            B3Shape meshShape = new B3Shape();
            meshShape.type = B3ShapeType.b3_meshShape;
            meshShape.us.mesh = new B3Mesh { data = data, scale = new Vector3(2.0f, 0.5f, -1.0f) };

            bool found1 = b3GetNeighborNormal(meshShape, 5, 1, ref normal1);
            bool found2 = b3GetMeshNeighborNormal(meshShape.us.mesh, 5, 1, ref normal2);
            Assert.That(found1 && found2);
            Assert.That(normal1.X == normal2.X && normal1.Y == normal2.Y && normal1.Z == normal2.Z);
            b3DestroyMesh(data);
        }
    }
}
