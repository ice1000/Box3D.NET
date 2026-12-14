// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;

namespace Box3D.NET.Shared
{
    public static class GhostCollisions
    {
        public const float GHOST_HALF_WIDTH = 3.0f;
        public const float GHOST_RAIL_HEIGHT = 0.35f;
        public const float GHOST_RAIL_SKIRT = 0.4f;
        public const int GHOST_MAX_PROFILE_POINTS = 128;
        public const float GHOST_RAIL_HALF_LENGTH = (0.5f * GHOST_HALF_LENGTH);
        public const float GHOST_HALF_LENGTH = 20.0f;
        public const float GHOST_RAIL_HALF_WIDTH = (2.0f * GHOST_HALF_WIDTH);
        public const float GHOST_CHAMFER_WIDTH = 0.05f;
        public const float GHOST_CHAMFER_DROP = (GHOST_CHAMFER_WIDTH / 1.5f);
        public const float GHOST_RAIL_THICKNESS = 0.08f;
        public const int GHOST_BEAM_COUNT = 20;
        public const float GHOST_BEAM_START_X = -8.0f;
        public const float GHOST_BEAM_PITCH = 0.75f;
        public const float GHOST_BEAM_WIDTH = 0.4f;
        public const float GHOST_BEAM_PIT_DEPTH = 0.8f;
        public const float GHOST_RAIL_START_X = -5.3f;
        public const float GHOST_START_X = -16.0f;

        public static PeelPreset[] s_peelPresets = [new PeelPreset { columnCount = 4, scaleX = 0.1f, startZ = -55.0f }, new PeelPreset { columnCount = 4, scaleX = 0.1f, startZ = -54.0f }, new PeelPreset { columnCount = 4, scaleX = 0.01f, startZ = -55.0f }, new PeelPreset { columnCount = 16, scaleX = 0.01f, startZ = -54.0f }];
        public static string[] g_ghostSceneNames = ["Flat", "Concave", "Cliff", "Crest", "Bumps", "Internal", "Chamfer", "Rail", "Beams"];
        public static string[] g_ghostBodyNames = ["Box", "H Capsule", "V Capsule", "Sphere", "Cylinder"];
        public static string[] g_ghostPeelPresetNames = ["4.1:-55", "4.1:-54", "4.01:-55", "16.01:-54"];

        public static GhostSettings GetDefaultGhostSettings()
        {
            GhostSettings settings = new GhostSettings
            {
                scene = GhostScene.e_ghostFlat,
                body = GhostBody.e_ghostBox,
                cellSize = 0.25f,
                speed = 6.0f,
                yaw = 0.0f,
                friction = 0.0f,
                speculative = true,
            };
            return settings;
        }

        /// <summary>
        /// The profile runs in +x with the solid below it. The mirror flips x in the data and the mesh
        /// scale flips it back, so the world geometry is the same either way.
        /// </summary>
        public static void AddGrid(MeshBuilder builder, ReadOnlySpan<Vector2> points, int pointCount, float halfWidth, int zCount,
            bool alternate, bool mirror)
        {
            float sign = mirror ? -1.0f : 1.0f;
            int stride = zCount + 1;
            int @base = builder.vertexCount;

            System.Array.Resize(ref builder.vertices, (builder.vertexCount + pointCount * stride));
            for (int i = 0; i < pointCount; ++i)
            {
                for (int j = 0; j <= zCount; ++j)
                {
                    float z = -halfWidth + 2.0f * halfWidth * j / zCount;
                    builder.vertices[builder.vertexCount++] = new Vector3(sign * points[i].X, points[i].Y, z);
                }
            }

            int triangleCount = 2 * (pointCount - 1) * zCount;
            System.Array.Resize(ref builder.indices, (builder.indexCount + 3 * triangleCount));
            for (int i = 0; i + 1 < pointCount; ++i)
            {
                for (int j = 0; j < zCount; ++j)
                {
                    int a = @base + i * stride + j;
                    int b = a + 1;
                    int c = a + stride + 1;
                    int d = a + stride;

                    Span<int> corners = [a, b, c, c, d, a];

                    // Alternate the diagonal like cooked level geometry
                    if (alternate && ((i + j) & 1) != 0)
                    {
                        Span<int> flipped = [a, b, d, b, c, d];
                        b3MemCpy<int>(corners, flipped, 6);
                    }

                    for (int k = 0; k < 6; k += 3)
                    {
                        builder.indices[builder.indexCount++] = corners[k];
                        builder.indices[builder.indexCount++] = mirror ? corners[k + 2] : corners[k + 1];
                        builder.indices[builder.indexCount++] = mirror ? corners[k + 1] : corners[k + 2];
                    }
                }
            }
        }

        public static void AddStrip(MeshBuilder builder, ReadOnlySpan<Vector2> profile, int count, float cellSize, float zCell, bool mirror)
        {
            int pointCount = 1;
            for (int k = 0; k + 1 < count; ++k)
            {
                Vector2 a = profile[k];
                Vector2 b = profile[k + 1];
                float length = MathF.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                pointCount += b3MaxInt(1, (int)MathF.Ceiling(length / cellSize - 0.01f));
            }

            Span<Vector2> points = b3Alloc<Vector2>(pointCount);
            int index = 0;
            points[index++] = profile[0];
            for (int k = 0; k + 1 < count; ++k)
            {
                Vector2 a = profile[k];
                Vector2 b = profile[k + 1];
                float length = MathF.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                int n = b3MaxInt(1, (int)MathF.Ceiling(length / cellSize - 0.01f));
                for (int s = 1; s <= n; ++s)
                {
                    float t = (float)s / n;
                    points[index++] = new Vector2(a.X + t * (b.X - a.X), a.Y + t * (b.Y - a.Y));
                }
            }

            int zCount = b3MaxInt(1, (int)MathF.Ceiling(2.0f * GHOST_HALF_WIDTH / zCell - 0.01f));
            AddGrid(builder, points, pointCount, GHOST_HALF_WIDTH, zCount, true, mirror);
            b3Free(points);
        }

        /// <summary>
        /// The rail cross section is a profile in zy extruded along x. Each quad side is its edge direction along
        /// the section crossed with x, which is the outward normal for a section traversed with air on the left.
        /// </summary>
        public static void AddRail(MeshBuilder builder, ReadOnlySpan<Vector2> section, int count, float halfLength, float cellSize, bool mirror)
        {
            float sign = mirror ? -1.0f : 1.0f;
            int xCount = b3MaxInt(1, (int)MathF.Ceiling(2.0f * halfLength / cellSize - 0.01f));
            int stride = xCount + 1;

            int pointCount = 1;
            for (int k = 0; k + 1 < count; ++k)
            {
                float dz = section[k + 1].X - section[k].X;
                float dy = section[k + 1].Y - section[k].Y;
                pointCount += b3MaxInt(1, (int)MathF.Ceiling(MathF.Sqrt(dz * dz + dy * dy) / cellSize - 0.01f));
            }

            System.Array.Resize(ref builder.vertices, (pointCount * stride));
            int index = 0;
            for (int k = 0; k < count; ++k)
            {
                int n = 1;
                if (k + 1 < count)
                {
                    float dz = section[k + 1].X - section[k].X;
                    float dy = section[k + 1].Y - section[k].Y;
                    n = b3MaxInt(1, (int)MathF.Ceiling(MathF.Sqrt(dz * dz + dy * dy) / cellSize - 0.01f));
                }

                // The last point only closes the final segment
                int last = k + 1 < count ? n : 1;
                for (int s = 0; s < last; ++s)
                {
                    float t = k + 1 < count ? (float)s / n : 0.0f;
                    Vector2 a = section[k];
                    Vector2 b = k + 1 < count ? section[k + 1] : a;
                    float z = a.X + t * (b.X - a.X);
                    float y = a.Y + t * (b.Y - a.Y);
                    for (int j = 0; j <= xCount; ++j)
                    {
                        float x = -halfLength + 2.0f * halfLength * j / xCount;
                        builder.vertices[index++] = new Vector3(sign * x, y, z);
                    }
                }
            }

            builder.vertexCount = index;

            int triangleCount = 2 * (pointCount - 1) * xCount;
            System.Array.Resize(ref builder.indices, (3 * triangleCount));
            builder.indexCount = 0;
            for (int i = 0; i + 1 < pointCount; ++i)
            {
                for (int j = 0; j < xCount; ++j)
                {
                    int a = i * stride + j;
                    int b = a + 1;
                    int c = a + stride + 1;
                    int d = a + stride;

                    Span<int> corners = [a, d, c, c, b, a];
                    if (((i + j) & 1) != 0)
                    {
                        Span<int> flipped = [a, d, b, d, c, b];
                        b3MemCpy<int>(corners, flipped, 6);
                    }

                    for (int k = 0; k < 6; k += 3)
                    {
                        builder.indices[builder.indexCount++] = corners[k];
                        builder.indices[builder.indexCount++] = mirror ? corners[k + 2] : corners[k + 1];
                        builder.indices[builder.indexCount++] = mirror ? corners[k + 1] : corners[k + 2];
                    }
                }
            }
        }

        public static float EvaluateRail(float z, float cellZ)
        {
            if (z < -0.5f * cellZ)
            {
                return 0.0f;
            }

            return z < 0.5f * cellZ ? GHOST_RAIL_HEIGHT : -GHOST_RAIL_SKIRT;
        }

        public static void AddMesh(GhostCollisionsData data, MeshBuilder builder, bool frictionless)
        {
            B3MeshDef meshDef = default;
            meshDef.vertices = builder.vertices;
            meshDef.indices = builder.indices;
            meshDef.vertexCount = builder.vertexCount;
            meshDef.triangleCount = builder.indexCount / 3;
            meshDef.weldVertices = true;
            meshDef.weldTolerance = 0.001f;
            meshDef.identifyEdges = true;

            B3MeshData mesh = b3CreateMesh(meshDef, default, 0);
            data.meshes[data.meshCount++] = mesh;

            Vector3 scale = data.settings.mirror ? new Vector3(-1.0f, 1.0f, 1.0f) : b3Vec3_one;
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            if (frictionless)
            {
                shapeDef.baseMaterial.friction = 0.0f;
            }
            b3CreateMeshShape(data.groundId, shapeDef, mesh, scale);

            builder.vertexCount = 0;
            builder.indexCount = 0;
        }

        /// <summary>
        /// The bodies holding height field shapes must go first
        /// </summary>
        public static void DestroyGhostGroundData(GhostCollisionsData data)
        {
            for (int i = 0; i < data.meshCount; ++i)
            {
                b3DestroyMesh(data.meshes[i]);
                data.meshes[i] = null;
            }
            data.meshCount = 0;

            for (int i = 0; i < data.heightFieldCount; ++i)
            {
                b3DestroyHeightField(data.heightFields[i]);
                data.heightFields[i] = null;
            }
            data.heightFieldCount = 0;
        }

        public static void PushProfile(GhostCollisionsData data, float x, float y)
        {
            if (data.profileCount < GHOST_MAX_PROFILE_POINTS)
            {
                data.profile[data.profileCount++] = new Vector2(x, y);
            }
        }

        /// <summary>
        /// The profile is a function of x, a vertical step has two points at the same x
        /// </summary>
        public static float EvaluateProfile(GhostCollisionsData data, float x)
        {
            ReadOnlySpan<Vector2> profile = data.profile;
            int count = data.profileCount;
            for (int k = 0; k + 1 < count; ++k)
            {
                if (x <= profile[k + 1].X)
                {
                    float dx = profile[k + 1].X - profile[k].X;
                    float t = dx > 0.0f ? b3ClampFloat((x - profile[k].X) / dx, 0.0f, 1.0f) : 1.0f;
                    return profile[k].Y + t * (profile[k + 1].Y - profile[k].Y);
                }
            }

            return profile[count - 1].Y;
        }

        public static int GetCellCount(float length, float cellSize)
        {
            return b3MaxInt(1, (int)MathF.Ceiling(length / cellSize - 0.01f));
        }

        /// <summary>
        /// Samples the profile on a grid spanning x0 to x1. The mirror samples in reverse and turns the body half
        /// way around y, so the world geometry is the same either way. All tiles of a scene share one height range
        /// so their quantized heights line up at a seam.
        /// </summary>
        public static void AddHeightField(B3WorldId worldId, GhostCollisionsData data, float x0, float x1, int cellCountX, float halfWidth,
            int cellCountZ, bool frictionless)
        {
            float minHeight = float.MaxValue;
            float maxHeight = -float.MaxValue;
            for (int k = 0; k < data.profileCount; ++k)
            {
                minHeight = b3MinFloat(minHeight, data.profile[k].Y);
                maxHeight = b3MaxFloat(maxHeight, data.profile[k].Y);
            }

            bool mirror = data.settings.mirror;
            int countX = cellCountX + 1;
            int countZ = cellCountZ + 1;
            float cellX = (x1 - x0) / cellCountX;
            float cellZ = 2.0f * halfWidth / cellCountZ;

            // The mirror turns the body half way around y, which also reverses z
            bool rail = data.settings.scene == GhostScene.e_ghostRail;
            float[] heights = b3Alloc<float>(countX * countZ);
            for (int row = 0; row < countZ; ++row)
            {
                float z = mirror ? halfWidth - cellZ * row : -halfWidth + cellZ * row;
                for (int column = 0; column < countX; ++column)
                {
                    float x = mirror ? x1 - cellX * column : x0 + cellX * column;
                    heights[row * countX + column] = rail ? EvaluateRail(z, cellZ) : EvaluateProfile(data, x);
                }
            }

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.scale = new Vector3(cellX, 1.0f, cellZ);
            def.countX = countX;
            def.countZ = countZ;
            def.globalMinimumHeight = minHeight;
            def.globalMaximumHeight = maxHeight;
            B3HeightFieldData heightField = b3CreateHeightField(def);
            b3Free(heights);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            if (mirror)
            {
                bodyDef.position = new Vector3(x1, 0.0f, halfWidth);
                bodyDef.rotation = new B3Quat { v = new Vector3(0.0f, 1.0f, 0.0f), s = 0.0f };
            }
            else
            {
                bodyDef.position = new Vector3(x0, 0.0f, -halfWidth);
            }

            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            if (frictionless)
            {
                shapeDef.baseMaterial.friction = 0.0f;
            }
            b3CreateHeightFieldShape(bodyId, shapeDef, heightField);

            data.heightFields[data.heightFieldCount] = heightField;
            data.heightBodyIds[data.heightFieldCount] = bodyId;
            data.heightFieldCount += 1;
        }

        /// <summary>
        /// Rebuild the ground after a scene, preset, mirror, height field or cell size change. Relaunch after this.
        /// </summary>
        public static void CreateGhostGround(B3WorldId worldId, GhostCollisionsData data)
        {
            if ((data.groundId.index1 != 0))
            {
                b3DestroyBody(data.groundId);
            }

            for (int i = 0; i < data.heightFieldCount; ++i)
            {
                b3DestroyBody(data.heightBodyIds[i]);
            }

            DestroyGhostGroundData(data);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            data.groundId = b3CreateBody(worldId, bodyDef);

            ref readonly GhostSettings settings = ref data.settings;
            bool rail = settings.scene == GhostScene.e_ghostRail;
            float h = rail ? GHOST_RAIL_HALF_LENGTH : GHOST_HALF_LENGTH;
            data.profileCount = 0;
            data.halfLength = h;
            data.halfWidth = rail ? GHOST_RAIL_HALF_WIDTH : GHOST_HALF_WIDTH;

            switch (settings.scene)
            {
                case GhostScene.e_ghostConcave:
                    {
                        float slope = 8.0f * B3_PI / 180.0f;
                        PushProfile(data, -h, h * MathF.Tan(slope));
                        PushProfile(data, 0.0f, 0.0f);
                        PushProfile(data, h, 0.0f);
                    }
                    break;

                case GhostScene.e_ghostCliff:
                    PushProfile(data, -h, 3.0f);
                    PushProfile(data, 0.0f, 3.0f);
                    PushProfile(data, settings.heightField ? settings.cellSize : 0.0f, 0.0f);
                    PushProfile(data, h, 0.0f);
                    break;

                case GhostScene.e_ghostCrest:
                    PushProfile(data, -h, 0.0f);
                    PushProfile(data, -10.0f, 0.0f);
                    PushProfile(data, 0.0f, 1.0f);
                    PushProfile(data, 10.0f, 0.0f);
                    PushProfile(data, h, 0.0f);
                    break;

                case GhostScene.e_ghostBumps:
                    for (int i = 0; i <= 80; ++i)
                    {
                        float x = -h + 0.5f * i;
                        float y = x < -10.0f ? 0.0f : 0.05f * (1.0f - MathF.Cos(B3_PI * x));
                        PushProfile(data, x, y);
                    }
                    break;

                case GhostScene.e_ghostInternal:
                    for (int i = 31; i >= 0; --i)
                    {
                        PushProfile(data, 62.0f - 4.0f * i, 1.0f + 0.1f * MathF.Pow(1.25f, i));
                    }
                    break;

                case GhostScene.e_ghostChamfer:
                    PushProfile(data, -h, 0.0f);
                    for (int i = 0; i < 30; ++i)
                    {
                        float x = -8.0f + i;
                        PushProfile(data, x, 0.0f);
                        PushProfile(data, x + GHOST_CHAMFER_WIDTH, -GHOST_CHAMFER_DROP);
                        PushProfile(data, x + 2.0f * GHOST_CHAMFER_WIDTH, -GHOST_CHAMFER_DROP);
                        PushProfile(data, x + 3.0f * GHOST_CHAMFER_WIDTH, 0.0f);
                    }
                    PushProfile(data, h, 0.0f);
                    break;

                case GhostScene.e_ghostRail:
                    PushProfile(data, -data.halfWidth, 0.0f);
                    PushProfile(data, 0.0f, 0.0f);
                    PushProfile(data, 0.0f, GHOST_RAIL_HEIGHT);
                    PushProfile(data, GHOST_RAIL_THICKNESS, GHOST_RAIL_HEIGHT);
                    PushProfile(data, GHOST_RAIL_THICKNESS, -GHOST_RAIL_SKIRT);
                    break;

                case GhostScene.e_ghostBeams:
                    {
                        // A height field cannot hold the vertical pit walls, so there each wall takes one cell
                        float wallRun = settings.heightField ? GHOST_CHAMFER_WIDTH : 0.0f;
                        PushProfile(data, -h, 0.0f);
                        for (int i = 0; i + 1 < GHOST_BEAM_COUNT; ++i)
                        {
                            float pitLeft = GHOST_BEAM_START_X + GHOST_BEAM_PITCH * i + GHOST_BEAM_WIDTH;
                            float pitRight = GHOST_BEAM_START_X + GHOST_BEAM_PITCH * (i + 1);
                            PushProfile(data, pitLeft - GHOST_CHAMFER_WIDTH, 0.0f);
                            PushProfile(data, pitLeft, -GHOST_CHAMFER_DROP);
                            PushProfile(data, pitLeft + wallRun, -GHOST_BEAM_PIT_DEPTH);
                            PushProfile(data, pitRight - wallRun, -GHOST_BEAM_PIT_DEPTH);
                            PushProfile(data, pitRight, -GHOST_CHAMFER_DROP);
                            PushProfile(data, pitRight + GHOST_CHAMFER_WIDTH, 0.0f);
                        }
                        PushProfile(data, h, 0.0f);
                    }
                    break;

                default:
                    PushProfile(data, -h, 0.0f);
                    PushProfile(data, h, 0.0f);
                    break;
            }

            MeshBuilder builder = new MeshBuilder();
            float cellSize = settings.cellSize;
            bool mirror = settings.mirror;
            float groundHalfWidth = data.halfWidth;
            int cellCountZ = GetCellCount(2.0f * groundHalfWidth, cellSize);

            if (settings.heightField)
            {
                if (settings.scene == GhostScene.e_ghostInternal)
                {
                    // One grid line per profile row, as in the mesh
                    PeelPreset preset = s_peelPresets[settings.peelPreset];
                    int zCount = preset.columnCount - 1;
                    data.halfWidth = 20.0f * preset.scaleX * zCount;
                    float x0 = data.profile[0].X;
                    float x1 = data.profile[data.profileCount - 1].X;
                    AddHeightField(worldId, data, x0, x1, data.profileCount - 1, data.halfWidth, zCount, true);

                    B3BoxHull box = b3MakeOffsetBoxHull(140.0f, 1.0f, 30.0f, new Vector3(65.0f, -1.0f, 0.0f));
                    B3ShapeDef shapeDef = b3DefaultShapeDef();
                    b3CreateHullShape(data.groundId, shapeDef, box.@base);
                }
                else if (settings.scene == GhostScene.e_ghostChamfer || settings.scene == GhostScene.e_ghostBeams)
                {
                    // One cell per chamfer puts every notch vertex on the grid
                    AddHeightField(worldId, data, -h, h, GetCellCount(2.0f * h, GHOST_CHAMFER_WIDTH), groundHalfWidth, cellCountZ, false);
                }
                else
                {
                    AddHeightField(worldId, data, -h, h, GetCellCount(2.0f * h, cellSize), groundHalfWidth, cellCountZ, false);
                }
            }
            else if (settings.scene == GhostScene.e_ghostRail)
            {
                AddRail(builder, data.profile, data.profileCount, h, cellSize, mirror);
                AddMesh(data, builder, false);
            }
            else if (settings.scene == GhostScene.e_ghostInternal)
            {
                // The mesh has no friction and the ground plane under it does, as in PEEL
                PeelPreset preset = s_peelPresets[settings.peelPreset];
                int zCount = preset.columnCount - 1;
                float halfWidth = 20.0f * preset.scaleX * zCount;
                AddGrid(builder, data.profile, data.profileCount, halfWidth, zCount, false, mirror);
                data.halfWidth = halfWidth;
                AddMesh(data, builder, true);

                B3BoxHull box = b3MakeOffsetBoxHull(140.0f, 1.0f, 30.0f, new Vector3(65.0f, -1.0f, 0.0f));
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                b3CreateHullShape(data.groundId, shapeDef, box.@base);
            }
            else
            {
                AddStrip(builder, data.profile, data.profileCount, cellSize, cellSize, mirror);
                AddMesh(data, builder, false);
            }

            b3Free(builder.vertices);
            b3Free(builder.indices);
        }

        /// <summary>
        /// Launch a new body from the start, after a body, speed, yaw, friction or rotation change
        /// </summary>
        public static void LaunchGhostBody(B3WorldId worldId, GhostCollisionsData data)
        {
            if ((data.bodyId.index1 != 0))
            {
                b3DestroyBody(data.bodyId);
            }

            ref readonly GhostSettings settings = ref data.settings;

            // PEEL drops its bodies from rest, sized in meters rather than tenths
            bool peel = settings.scene == GhostScene.e_ghostInternal;
            float boxHalf = peel ? 1.0f : 0.2f;
            float capsuleRadius = peel ? 1.0f : 0.2f;
            float capsuleHalf = peel ? 2.0f : 0.4f;
            float sphereRadius = peel ? 1.0f : 0.25f;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.enableContactRecycling = false;
            B3Quat yaw = b3MakeQuatFromAxisAngle(b3Vec3_axisY, settings.yaw * B3_PI / 180.0f);

            if (peel)
            {
                bodyDef.position = new Vector3(s_peelPresets[settings.peelPreset].startZ, 80.0f, 0.0f);
                bodyDef.rotation = yaw;
            }
            else if (settings.scene == GhostScene.e_ghostRail)
            {
                // Dropped across the rail top, pitched so a box face sweeps into the rail edge at an angle. The real
                // contact is edge on edge and perpendicular to the rail, a face normal there leans along the rail
                // and catches the body. Found in the Conveyor Circuit sample.
                B3Quat pitch = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 60.0f * B3_PI / 180.0f);
                bodyDef.position = new Vector3(GHOST_RAIL_START_X, GHOST_RAIL_HEIGHT + 0.45f, -0.15f);
                bodyDef.rotation = b3MulQuat(pitch, yaw);
                bodyDef.linearVelocity = new Vector3(settings.speed, 0.0f, 0.0f);
            }
            else
            {
                int segment = 0;
                for (int k = 0; k + 1 < data.profileCount; ++k)
                {
                    if (data.profile[k].X <= GHOST_START_X && GHOST_START_X < data.profile[k + 1].X)
                    {
                        segment = k;
                        break;
                    }
                }

                Vector2 a = data.profile[segment];
                Vector2 b = data.profile[segment + 1];
                float length = MathF.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                Vector2 d = new Vector2((b.X - a.X) / length, (b.Y - a.Y) / length);
                Vector2 n = new Vector2(-d.Y, d.X);
                float y = a.Y + (GHOST_START_X - a.X) * d.Y / d.X;

                float lift = boxHalf;
                if (settings.body == GhostBody.e_ghostSphere)
                {
                    lift = sphereRadius;
                }
                else if (settings.body == GhostBody.e_ghostVCapsule)
                {
                    lift = capsuleHalf + capsuleRadius;
                }
                lift += 0.01f;

                bodyDef.position = new Vector3(GHOST_START_X + lift * n.X, y + lift * n.Y, 0.0f);
                B3Quat slope = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, MathF.Atan2(d.Y, d.X));
                bodyDef.rotation = b3MulQuat(slope, yaw);
                bodyDef.linearVelocity = new Vector3(settings.speed * d.X, settings.speed * d.Y, 0.0f);
            }

            bodyDef.fixedRotation = settings.fixedRotation;
            bodyDef.enableSleep = false;
            bodyDef.name = "slider";
            data.bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.friction = settings.friction;
            shapeDef.enableSpeculativeContact = settings.speculative;

            switch (settings.body)
            {
                case GhostBody.e_ghostBox:
                    {
                        B3BoxHull box = (peel ? b3MakeBoxHull(1.0f, 1.0f, 1.0f) : b3MakeBoxHull(0.4f, 0.2f, 0.4f)).Clone();
                        data.shapeId = b3CreateHullShape(data.bodyId, shapeDef, box.@base);
                    }
                    break;

                case GhostBody.e_ghostHCapsule:
                    {
                        B3Capsule capsule = new B3Capsule
                        {
                            center1 = new Vector3(0.0f, 0.0f, -capsuleHalf),
                            center2 = new Vector3(0.0f, 0.0f, capsuleHalf),
                            radius = capsuleRadius,
                        };
                        data.shapeId = b3CreateCapsuleShape(data.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
                    }
                    break;

                case GhostBody.e_ghostVCapsule:
                    {
                        B3Capsule capsule = new B3Capsule
                        {
                            center1 = new Vector3(0.0f, -capsuleHalf, 0.0f),
                            center2 = new Vector3(0.0f, capsuleHalf, 0.0f),
                            radius = capsuleRadius,
                        };
                        data.shapeId = b3CreateCapsuleShape(data.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
                    }
                    break;

                case GhostBody.e_ghostSphere:
                    {
                        B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = sphereRadius };
                        data.shapeId = b3CreateSphereShape(data.bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
                    }
                    break;

                default:
                    data.shapeId = b3CreateHullShape(data.bodyId, shapeDef, peel ? data.peelCylinder : data.cylinder);
                    break;
            }

            data.contactBounds = b3Shape_GetAABB(data.shapeId);
            data.runGhostCount = 0;
            data.runSteps = 0;
        }

        /// <summary>
        /// Creates the ground and launches the body
        /// </summary>
        public static GhostCollisionsData CreateGhostCollisions(B3WorldId worldId, GhostSettings settings)
        {
            GhostCollisionsData data = new GhostCollisionsData();
            data.settings = settings;
            data.cylinder = b3CreateCylinder(0.4f, 0.4f, -0.2f, 16);
            data.peelCylinder = b3CreateCylinder(2.0f, 1.0f, -1.0f, 16);
            data.groundId = b3_nullBodyId;
            data.bodyId = b3_nullBodyId;
            data.shapeId = b3_nullShapeId;

            CreateGhostGround(worldId, data);
            LaunchGhostBody(worldId, data);
            return data;
        }

        public static float SegmentAngle(GhostCollisionsData data, int k)
        {
            Vector2 a = data.profile[k];
            Vector2 b = data.profile[k + 1];
            return MathF.Atan2(b.X - a.X, a.Y - b.Y);
        }

        /// <summary>
        /// The normal points from the ground to the body. A hull face can be the reference face, so any
        /// normal within the span of face normals under the body is valid. At a side edge of the ground the
        /// normal may also lean off that side, perpendicular to the edge.
        /// </summary>
        public static bool IsGhost(GhostCollisionsData data, Vector3 normal, float xMin, float xMax, float zMin, float zMax)
        {
            float tolerance = 5.0f * B3_PI / 180.0f;
            float sinTolerance = MathF.Sin(tolerance);
            if (b3AbsFloat(normal.Z) > sinTolerance)
            {
                // The manifold must reach the side it leans off
                float margin = 0.05f;
                bool atSide = normal.Z < 0.0f ? zMin < -data.halfWidth + margin : zMax > data.halfWidth - margin;
                if (atSide == false)
                {
                    return true;
                }
            }

            // A normal leaning off a side has a short projection, which leaves little room to lean along the edge
            float planarLength = MathF.Sqrt(normal.X * normal.X + normal.Y * normal.Y);
            if (planarLength < sinTolerance)
            {
                return false;
            }

            GhostBody body = data.settings.body;
            bool chamferScene = data.settings.scene == GhostScene.e_ghostChamfer || data.settings.scene == GhostScene.e_ghostBeams;
            bool chamferHull = chamferScene && (body == GhostBody.e_ghostBox || body == GhostBody.e_ghostCylinder);

            float lower = B3_PI;
            float upper = -B3_PI;
            int segmentCount = data.profileCount - 1;
            for (int k = 0; k < segmentCount; ++k)
            {
                float x0 = b3MinFloat(data.profile[k].X, data.profile[k + 1].X);
                float x1 = b3MaxFloat(data.profile[k].X, data.profile[k + 1].X);
                if (x1 < xMin || xMax < x0)
                {
                    continue;
                }

                // A flat hull bottom resting on the top edges must keep its own normal, so for a hull only the tops
                // count. A round body's normal comes from the closest ground feature, which can be a top edge.
                if (chamferHull && (data.profile[k].Y < 0.0f || data.profile[k + 1].Y < 0.0f))
                {
                    continue;
                }

                float angle2 = SegmentAngle(data, k);
                lower = b3MinFloat(lower, angle2);
                upper = b3MaxFloat(upper, angle2);
            }

            float angle = MathF.Atan2(normal.Y, normal.X);
            float deviation = b3MaxFloat(lower - angle, angle - upper);
            if (deviation <= 0.0f)
            {
                return false;
            }

            // Measure the lean outside the span in 3D so a steep side normal is not over counted
            return deviation > 0.5f * B3_PI || planarLength * MathF.Sin(deviation) > sinTolerance;
        }

        /// <summary>
        /// Call after each world step. Relaunches a body that finished its run, then counts the ghost
        /// manifolds on the body. Returns the ghost count for this step and writes up to capacity reports.
        /// </summary>
        public static int UpdateGhostCollisions(B3WorldId worldId, GhostCollisionsData data, Span<GhostReport> reports, int capacity)
        {
            B3Pos center = b3Body_GetWorldCenter(data.bodyId);
            bool done = center.X > data.halfLength - 1.0f || center.Y < -3.0f;
            if (data.settings.scene == GhostScene.e_ghostInternal)
            {
                // Run out onto the ground plane, or give up on a body knocked off the side
                done = center.X > 100.0f || center.Y < -3.0f || data.runSteps > 900;
            }

            if (done)
            {
                data.runCount += 1;
                LaunchGhostBody(worldId, data);
                center = b3Body_GetWorldCenter(data.bodyId);
            }

            data.runSteps += 1;

            B3AABB bounds = data.contactBounds;
            float xMin = bounds.lowerBound.X - 0.1f;
            float xMax = bounds.upperBound.X + 0.1f;
            data.contactBounds = b3Shape_GetAABB(data.shapeId);

            int ghostCount = 0;
            B3FixedArray8<B3ContactData> contacts = default;
            int contactCount = b3Body_GetContactData(data.bodyId, contacts, 8);
            for (int i = 0; i < contactCount; ++i)
            {
                bool bodyIsA = (contacts[i].shapeIdA.index1 == data.shapeId.index1 && contacts[i].shapeIdA.world0 == data.shapeId.world0 && contacts[i].shapeIdA.generation == data.shapeId.generation);
                B3ShapeId otherId = bodyIsA ? contacts[i].shapeIdB : contacts[i].shapeIdA;
                B3ShapeType otherType = b3Shape_GetType(otherId);
                if (otherType != B3ShapeType.b3_meshShape && otherType != B3ShapeType.b3_heightShape)
                {
                    continue;
                }

                for (int j = 0; j < contacts[i].manifoldCount; ++j)
                {
                    ref readonly B3Manifold manifold = ref contacts[i].manifolds[j];

                    // Speculative points that never pushed are harmless
                    float impulse = 0.0f;
                    for (int k = 0; k < manifold.pointCount; ++k)
                    {
                        impulse += manifold.points[k].totalNormalImpulse;
                    }

                    if (manifold.pointCount == 0 || impulse <= 0.0f)
                    {
                        continue;
                    }

                    float zMin = float.MaxValue;
                    float zMax = -float.MaxValue;
                    for (int k = 0; k < manifold.pointCount; ++k)
                    {
                        Vector3 anchor = bodyIsA ? manifold.points[k].anchorA : manifold.points[k].anchorB;
                        float z = center.Z + anchor.Z;
                        zMin = b3MinFloat(zMin, z);
                        zMax = b3MaxFloat(zMax, z);
                    }

                    Vector3 normal = bodyIsA ? b3Neg(manifold.normal) : manifold.normal;
                    if (data.settings.scene == GhostScene.e_ghostRail)
                    {
                        // The rail is the same all along x, so no valid normal leans along it
                        if (b3AbsFloat(normal.X) <= MathF.Sin(5.0f * B3_PI / 180.0f))
                        {
                            continue;
                        }
                    }
                    else if (IsGhost(data, normal, xMin, xMax, zMin, zMax) == false)
                    {
                        continue;
                    }

                    if (ghostCount < capacity)
                    {
                        Vector3 anchor = bodyIsA ? manifold.points[0].anchorA : manifold.points[0].anchorB;
                        reports[ghostCount] = new GhostReport
                        {
                            point = b3OffsetPos(center, anchor),
                            normal = normal,
                            separation = manifold.points[0].separation,
                            impulse = impulse,
                        };
                    }

                    ghostCount += 1;
                }
            }

            data.runGhostCount += ghostCount;
            data.ghostCount += ghostCount;
            return ghostCount;
        }

        public static void DestroyGhostCollisions(GhostCollisionsData data)
        {
            DestroyGhostGroundData(data);
            b3DestroyHull(data.cylinder);
            b3DestroyHull(data.peelCylinder);
            data.cylinder = null;
            data.peelCylinder = null;
        }
    }
}
