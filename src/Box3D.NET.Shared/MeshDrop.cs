// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Utils;

namespace Box3D.NET.Shared
{
    public static class MeshDrop
    {
        public const int ROUGH_WAVE_COUNT = 640;
        public const float ROUGH_CELL_WIDTH = 0.03125f;
        public const float ROUGH_ROW_FREQUENCY = 4.7f;
        public const float ROUGH_COLUMN_FREQUENCY = 5.9f;
        public const int WAVE_COUNT = 40;
        public const float WAVE_CELL_WIDTH = 1.0f;
        public const float WAVE_ROW_FREQUENCY = 0.1f;
        public const float WAVE_COLUMN_FREQUENCY = 0.2f;
        public const float WAVE_AMPLITUDE = 0.5f;
        public const float ROUGH_AMPLITUDE = 0.015f;
        public const float BODY_RADIUS = 0.05f;
        public const float CAPSULE_HALF_LENGTH = 0.2f;
        public const int MESH_DROP_GRID_COUNT = 16;
        public const float DROP_SPACING = 0.5f;
        public const float DROP_HEIGHT = 5.0f;
        public const int MESH_DROP_BODY_COUNT = 16;
        public const int MESH_DROP_MAX_PROBES = 16;
        public const int MESH_DROP_DEPTH_LEVEL_COUNT = 4;

        public static string[] g_meshDropShapeNames = ["box", "capsule", "cylinder", "sphere"];
        public static float[] g_meshDropDepthLevels = [4.0f, 8.0f, 16.0f, 32.0f];

        /// <summary>
        /// Same XorShift32 and mapping as the samples, but with local state so worlds can run on many threads
        /// </summary>
        public static float RandomFloatRange(ref uint state, float lo, float hi)
        {
            uint x = state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            state = x;

            int i = (int)(x % 32768);
            float r = (i & 32767) / 32767.0f;
            return (hi - lo) * r + lo;
        }

        public static Vector3 RandomVec3Uniform(ref uint state, float lo, float hi)
        {
            Vector3 v = default;
            v.X = RandomFloatRange(ref state, lo, hi);
            v.Y = RandomFloatRange(ref state, lo, hi);
            v.Z = RandomFloatRange(ref state, lo, hi);
            return v;
        }

        public static uint HashSeed(uint x)
        {
            x ^= x >> 16;
            x *= 0x7feb352du;
            x ^= x >> 15;
            x *= 0x846ca68bu;
            x ^= x >> 16;
            return x != 0 ? x : 1;
        }

        public static WaveGrid GetWaveGrid(bool rough)
        {
            if (rough)
            {
                return new WaveGrid
                {
                    count = ROUGH_WAVE_COUNT,
                    cellWidth = ROUGH_CELL_WIDTH,
                    rowFrequency = ROUGH_ROW_FREQUENCY,
                    columnFrequency = ROUGH_COLUMN_FREQUENCY,
                };
            }

            return new WaveGrid
            {
                count = WAVE_COUNT,
                cellWidth = WAVE_CELL_WIDTH,
                rowFrequency = WAVE_ROW_FREQUENCY,
                columnFrequency = WAVE_COLUMN_FREQUENCY,
            };
        }

        public static B3BoxHull MakeDropBox()
        {
            // The soft contact solver cannot always resolve a smaller box at 4 sub-steps, and its size gets
            // close to the time of impact tolerances
            return b3MakeBoxHull(0.02f, 0.2f, 0.04f);
        }

        public static MeshDropSettings GetDefaultMeshDropSettings()
        {
            MeshDropSettings settings = new MeshDropSettings { shape = MeshDropShape.e_meshDropBox, amplitude = WAVE_AMPLITUDE, soloIndex = -1 };
            return settings;
        }

        public static float GetMeshDropDefaultAmplitude(bool rough)
        {
            return rough ? ROUGH_AMPLITUDE : WAVE_AMPLITUDE;
        }

        /// <summary>
        /// Hashes the base before adding the generation, so nearby base seeds share no generations
        /// </summary>
        public static uint GetMeshDropSeed(uint baseSeed, int generation)
        {
            return HashSeed(HashSeed(baseSeed) + (uint)generation);
        }

        /// <summary>
        /// Steps a generation may take to fall asleep
        /// </summary>
        public static int GetMeshDropStepLimit(MeshDropShape shape)
        {
            return shape == MeshDropShape.e_meshDropCapsule ? 3000 : 1000;
        }

        /// <summary>
        /// A body below this height tunneled
        /// </summary>
        public static float GetMeshDropTunnelHeight()
        {
            return -2.0f;
        }

        public static B3MeshData CreateMeshDropMesh(MeshDropSettings settings)
        {
            WaveGrid grid = GetWaveGrid(settings.rough);
            return b3CreateWaveMesh(grid.count, grid.count, grid.cellWidth, settings.amplitude, grid.rowFrequency, grid.columnFrequency);
        }

        public static B3HullData CreateMeshDropCylinder()
        {
            return b3CreateCylinder(0.4f, BODY_RADIUS, 0.0f, 6);
        }

        /// <summary>
        /// Creates a static body with the wave mesh and four walls
        /// </summary>
        public static B3BodyId CreateMeshDropGround(B3WorldId worldId, B3MeshData mesh, MeshDropSettings settings)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.filter.categoryBits = 1;
            b3CreateMeshShape(groundId, shapeDef, mesh, b3Vec3_one);

            WaveGrid grid = GetWaveGrid(settings.rough);
            float extent = 0.5f * grid.count * grid.cellWidth;
            float halfHeight = 1.0f;

            Span<B3Transform> transforms = [new B3Transform { p = new Vector3(0.0f, halfHeight, -extent), q = b3Quat_identity }, new B3Transform { p = new Vector3(0.0f, halfHeight, extent), q = b3Quat_identity }, new B3Transform { p = new Vector3(-extent, halfHeight, 0.0f), q = b3Quat_identity }, new B3Transform { p = new Vector3(extent, halfHeight, 0.0f), q = b3Quat_identity }];

            for (int i = 0; i < 4; ++i)
            {
                float hx = i < 2 ? extent : 0.1f;
                float hz = i < 2 ? 0.1f : extent;
                B3BoxHull wallBox = b3MakeTransformedBoxHull(hx, halfHeight, hz, transforms[i]);
                b3CreateHullShape(groundId, shapeDef, wallBox.@base);
            }

            return groundId;
        }

        /// <summary>
        /// Creates the bodies of one generation in grid order. Bodies left out by the solo index are null. The
        /// body user data encodes the grid index, see GetMeshDropBodyIndex.
        /// </summary>
        public static void CreateMeshDropBodies(B3WorldId worldId, MeshDropSettings settings, uint seed, B3HullData cylinder, Span<B3BodyId> bodies)
        {
            B3BoxHull box = MakeDropBox();
            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(0.0f, -CAPSULE_HALF_LENGTH, 0.0f),
                center2 = new Vector3(0.0f, CAPSULE_HALF_LENGTH, 0.0f),
                radius = BODY_RADIUS,
            };
            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = BODY_RADIUS };

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            bool round = settings.shape == MeshDropShape.e_meshDropCapsule || settings.shape == MeshDropShape.e_meshDropSphere;
            shapeDef.baseMaterial.rollingResistance = round ? 0.4f : 0.1f;

            if (settings.collide == false)
            {
                shapeDef.filter.categoryBits = 2;
                shapeDef.filter.maskBits = 1;
            }

            uint state = seed;
            int index = 0;
            for (int i = 0; i < MESH_DROP_GRID_COUNT; ++i)
            {
                for (int j = 0; j < MESH_DROP_GRID_COUNT; ++j)
                {
                    // Draw for every body so a solo body gets the same velocity it has in the full drop
                    Vector3 linearVelocity = RandomVec3Uniform(ref state, -1.0f, 1.0f);
                    Vector3 angularVelocity = RandomVec3Uniform(ref state, -5.0f, 5.0f);

                    if (settings.soloIndex >= 0 && settings.soloIndex != index)
                    {
                        bodies[index] = b3_nullBodyId;
                        index += 1;
                        continue;
                    }

                    bodyDef.position = new Vector3(DROP_SPACING * (i - 0.5f * MESH_DROP_GRID_COUNT), DROP_HEIGHT, DROP_SPACING * (j - 0.5f * MESH_DROP_GRID_COUNT));
                    bodyDef.linearVelocity = linearVelocity;
                    bodyDef.angularVelocity = angularVelocity;
                    bodyDef.userData = index + 1;
                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                    switch (settings.shape)
                    {
                        case MeshDropShape.e_meshDropBox:
                            b3CreateHullShape(bodyId, shapeDef, box.@base);
                            break;

                        case MeshDropShape.e_meshDropCapsule:
                            b3CreateCapsuleShape(bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
                            break;

                        case MeshDropShape.e_meshDropCylinder:
                            b3CreateHullShape(bodyId, shapeDef, cylinder);
                            break;

                        default:
                            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
                            break;
                    }

                    bodies[index] = bodyId;
                    index += 1;
                }
            }
        }

        /// <summary>
        /// Grid index from body user data, or -1 if the body is not part of the drop
        /// </summary>
        public static int GetMeshDropBodyIndex(object userData)
        {
            int value = userData is int x ? x : 0;
            return 1 <= value && value <= MESH_DROP_BODY_COUNT ? (int)value - 1 : -1;
        }

        /// <summary>
        /// Starts tracking a new generation
        /// </summary>
        public static void ResetMeshDropDepth(ref MeshDropDepth depth, MeshDropSettings settings, B3HullData cylinder)
        {
            // Same heights as b3CreateWaveMesh
            WaveGrid grid = GetWaveGrid(settings.rough);
            float omegaZ = 2.0f * B3_PI * grid.rowFrequency * grid.cellWidth;
            float omegaX = 2.0f * B3_PI * grid.columnFrequency * grid.cellWidth;
            for (int i = 0; i <= grid.count; ++i)
            {
                depth.rowHeights[i] = b3ComputeCosSin(omegaX * i).sine;
                depth.columnHeights[i] = b3ComputeCosSin(omegaZ * i).sine;
            }

            depth.waveCount = grid.count;
            depth.cellWidth = grid.cellWidth;
            depth.waveAmplitude = settings.amplitude;
            depth.amplitude = MathF.Abs(settings.amplitude);
            depth.probeCount = 0;
            depth.radius = 0.0f;

            switch (settings.shape)
            {
                case MeshDropShape.e_meshDropBox:
                case MeshDropShape.e_meshDropCylinder:
                    {
                        B3BoxHull box = MakeDropBox();
                        B3HullData hull = settings.shape == MeshDropShape.e_meshDropBox ? box.@base : cylinder;
                        ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
                        int count = hull.vertexCount < MESH_DROP_MAX_PROBES ? hull.vertexCount : MESH_DROP_MAX_PROBES;
                        for (int i = 0; i < count; ++i)
                        {
                            depth.probes[i] = points[i];
                        }
                        depth.probeCount = count;
                    }
                    break;

                case MeshDropShape.e_meshDropCapsule:
                    depth.probes[0] = new Vector3(0.0f, -CAPSULE_HALF_LENGTH, 0.0f);
                    depth.probes[1] = new Vector3(0.0f, CAPSULE_HALF_LENGTH, 0.0f);
                    depth.probeCount = 2;
                    depth.radius = BODY_RADIUS;
                    break;

                default:
                    depth.probes[0] = b3Vec3_zero;
                    depth.probeCount = 1;
                    depth.radius = BODY_RADIUS;
                    break;
            }

            float maxLength = 0.0f;
            for (int i = 0; i < depth.probeCount; ++i)
            {
                maxLength = MathF.Max(maxLength, b3Length(depth.probes[i]));
            }
            depth.boundingRadius = maxLength + depth.radius;

            for (int i = 0; i < MESH_DROP_BODY_COUNT; ++i)
            {
                depth.bodyDepths[i] = -float.MaxValue;
            }

            depth.maxDepth = -float.MaxValue;
            depth.maxIndex = -1;
            depth.maxStep = 0;
            depth.stepCount = 0;
        }

        /// <summary>
        /// Signed distance to the plane of the wave triangle under the point. Exact away from the folds, where
        /// it reads a little deep on a crest and shallow in a valley.
        /// </summary>
        public static float GetWaveDistance(in MeshDropDepth depth, Vector3 p)
        {
            float w = depth.cellWidth;
            float origin = -0.5f * depth.waveCount * w;
            float u = (p.X - origin) / w;
            float v = (p.Z - origin) / w;
            int ix = b3ClampInt((int)MathF.Floor(u), 0, depth.waveCount - 1);
            int iz = b3ClampInt((int)MathF.Floor(v), 0, depth.waveCount - 1);

            float amplitude = depth.waveAmplitude;
            float ha = amplitude * depth.rowHeights[ix] * depth.columnHeights[iz];
            float hb = amplitude * depth.rowHeights[ix] * depth.columnHeights[iz + 1];
            float hc = amplitude * depth.rowHeights[ix + 1] * depth.columnHeights[iz + 1];
            float hd = amplitude * depth.rowHeights[ix + 1] * depth.columnHeights[iz];

            // The cell diagonal runs from a to c, matching b3CreateWaveMesh
            Vector3 a = new Vector3(origin + ix * w, ha, origin + iz * w);
            Vector3 ac = new Vector3(w, hc - ha, w);
            Vector3 side = v - iz >= u - ix ? new Vector3(0.0f, hb - ha, w) : new Vector3(w, hd - ha, 0.0f);
            Vector3 normal = b3Normalize(b3Cross(side, ac));
            if (normal.Y < 0.0f)
            {
                normal = b3Neg(normal);
            }

            return b3Dot(normal, b3Sub(p, a));
        }

        /// <summary>
        /// Call after each world step
        /// </summary>
        public static void UpdateMeshDropDepth(B3WorldId worldId, ref MeshDropDepth depth)
        {
            depth.stepCount += 1;

            B3BodyEvents events = b3World_GetBodyEvents(worldId);
            for (int i = 0; i < events.moveCount; ++i)
            {
                ref readonly B3BodyMoveEvent @event = ref events.moveEvents[i];
                int index = GetMeshDropBodyIndex(@event.userData);
                if (index < 0)
                {
                    continue;
                }

                B3WorldTransform transform = @event.transform;
                if (transform.p.Y - depth.boundingRadius > depth.amplitude)
                {
                    continue;
                }

                float sink = -float.MaxValue;
                for (int j = 0; j < depth.probeCount; ++j)
                {
                    B3Pos point = b3TransformWorldPoint(transform, depth.probes[j]);
                    Vector3 p = new Vector3(point.X, point.Y, point.Z);
                    sink = MathF.Max(sink, depth.radius - GetWaveDistance(depth, p));
                }

                if (sink > depth.bodyDepths[index])
                {
                    depth.bodyDepths[index] = sink;
                }

                if (sink > depth.maxDepth)
                {
                    depth.maxDepth = sink;
                    depth.maxIndex = index;
                    depth.maxStep = depth.stepCount;
                }
            }
        }

        /// <summary>
        /// Number of bodies that sank deeper than each depth level
        /// </summary>
        public static void GetMeshDropDepthCounts(in MeshDropDepth depth, Span<int> counts)
        {
            for (int level = 0; level < MESH_DROP_DEPTH_LEVEL_COUNT; ++level)
            {
                float threshold = g_meshDropDepthLevels[level] * B3_LINEAR_SLOP;
                int count = 0;
                for (int i = 0; i < MESH_DROP_BODY_COUNT; ++i)
                {
                    count += depth.bodyDepths[i] > threshold ? 1 : 0;
                }
                counts[level] = count;
            }
        }
    }
}
