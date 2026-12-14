// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Benchmarks;
using static Box3D.NET.Shared.Humans;
using static Box3D.NET.Shared.MeshDrop;
using static Box3D.NET.Shared.Utils;

namespace Box3D.NET.Shared
{
    public static class Determinism
    {
        public const int RAGDOLL_GRID_COUNT = 2;
        public const float GRID_SIZE = 15.0f;
        public const int RAGDOLL_GROUP_SIZE = 2;
        public const int WAVE_PILE_LAYERS = 4;
        public const int WAVE_PILE_GRID = 5;
        public const int WAVE_PILE_BODY_COUNT = 100;
        public const float QUERY_SPAWN_CAST_RADIUS = 0.5f;
        public const int QUERY_SPAWN_COUNT = 50;
        public const int FALLING_HINGE_SLEEP_STEP = 248;
        public const uint FALLING_HINGE_HASH = 0xF4CAB37Cu;

        public static void CreateGroup(FallingRagdollData data, B3WorldId worldId, int rowIndex, int columnIndex)
        {
            B3_ASSERT(rowIndex < RAGDOLL_GRID_COUNT && columnIndex < RAGDOLL_GRID_COUNT);

            int groupIndex = rowIndex * RAGDOLL_GRID_COUNT + columnIndex;

            float span = RAGDOLL_GRID_COUNT * GRID_SIZE;
            float groupDistance = 1.0f * span / RAGDOLL_GRID_COUNT;

            B3Pos position = default;
            position.X = -0.5f * span + groupDistance * (columnIndex + 0.5f);
            position.Y = 15.0f;
            position.Z = -0.5f * span + groupDistance * (rowIndex + 0.5f);

            float frictionTorque = 5.0f;
            float hertz = 1.0f;
            float dampingRatio = 0.7f;
            bool colorize = false;

            for (int i = 0; i < RAGDOLL_GROUP_SIZE; ++i)
            {
                Human human = data.groups[groupIndex].humans[i];
                CreateHuman(human, worldId, position, frictionTorque, hertz, dampingRatio, groupIndex, null, colorize);
                position.X += 0.75f;
            }
        }

        public static FallingRagdollData CreateFallingRagdolls(B3WorldId worldId)
        {
            FallingRagdollData data = new FallingRagdollData();

            int halfMeshGridRows = 4;
            float meshGridCellWidth = GRID_SIZE / (2.0f * halfMeshGridRows);
            data.gridMesh = b3CreateGridMesh(2 * halfMeshGridRows, 2 * halfMeshGridRows, meshGridCellWidth, 0, true);
            data.torusMesh = b3CreateTorusMesh(16, 16, 0.25f * GRID_SIZE, 1.0f);

            float span = GRID_SIZE * RAGDOLL_GRID_COUNT;
            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            bodyDef.position.X = -0.5f * span + 0.5f * GRID_SIZE;
            for (int i = 0; i < RAGDOLL_GRID_COUNT; ++i)
            {
                bodyDef.position.Z = -0.5f * span + 0.5f * GRID_SIZE;
                for (int j = 0; j < RAGDOLL_GRID_COUNT; ++j)
                {
                    B3BodyId body = b3CreateBody(worldId, bodyDef);
                    b3CreateMeshShape(body, shapeDef, data.gridMesh, b3Vec3_one);
                    b3CreateMeshShape(body, shapeDef, data.torusMesh, b3Vec3_one);

                    CreateGroup(data, worldId, i, j);

                    bodyDef.position.Z += GRID_SIZE;
                }

                bodyDef.position.X += GRID_SIZE;
            }

            return data;
        }

        public static bool UpdateFallingRagdolls(B3WorldId worldId, FallingRagdollData data)
        {
            if (data.hash == 0)
            {
                B3BodyEvents bodyEvents = b3World_GetBodyEvents(worldId);

                if (bodyEvents.moveCount == 0)
                {
                    int awakeCount = b3World_GetAwakeBodyCount(worldId);
                    B3_ASSERT(awakeCount == 0);

                    data.hash = B3_HASH_INIT;
                    for (int i = 0; i < RAGDOLL_GRID_COUNT; ++i)
                    {
                        for (int j = 0; j < RAGDOLL_GRID_COUNT; ++j)
                        {
                            for (int k = 0; k < RAGDOLL_GROUP_SIZE; ++k)
                            {
                                int groupIndex = i * RAGDOLL_GRID_COUNT + j;

                                Human human = data.groups[groupIndex].humans[k];

                                for (int b = 0; b < (int)BoneId.bone_count; ++b)
                                {
                                    B3BodyId bodyId = human.bones[b].bodyId;
                                    B3WorldTransform xf = b3Body_GetTransform(bodyId);
                                    data.hash = b3HashValue(data.hash, in xf);
                                }
                            }
                        }
                    }

                    data.sleepStep = data.stepCount;
                }
            }

            data.stepCount += 1;

            return data.hash != 0;
        }

        public static void DestroyFallingRagdolls(FallingRagdollData data)
        {
            b3DestroyMesh(data.gridMesh);
            b3DestroyMesh(data.torusMesh);

            data.gridMesh = null;
            data.torusMesh = null;
        }

        public static WavePileData CreateWavePile(B3WorldId worldId)
        {
            WavePileData data = new WavePileData();

            g_randomSeed = 52977;

            // Height fields grow from a corner, offset the body to center the patch.
            int fieldCount = 21;
            Vector3 fieldScale = new Vector3(1.0f, 0.6f, 1.0f);
            data.heightField = b3CreateWave(fieldCount, fieldCount, fieldScale, 0.08f, 0.06f, false);

            {
                float extent = fieldScale.X * (fieldCount - 1);
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                bodyDef2.position.X = -0.5f * extent;
                bodyDef2.position.Z = -0.5f * extent;
                B3BodyId groundId = b3CreateBody(worldId, bodyDef2);

                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                b3CreateHeightFieldShape(groundId, shapeDef2, data.heightField);
            }

            B3HullData rock = b3CreateRock(0.55f);
            B3BoxHull box = b3MakeBoxHull(0.45f, 0.3f, 0.55f);
            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = 0.5f };
            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(0.0f, -0.3f, 0.0f),
                center2 = new Vector3(0.0f, 0.3f, 0.0f),
                radius = 0.35f,
            };

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            // Rolling resistance so the pile sleeps quickly.
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.rollingResistance = 0.3f;

            float spacing = 1.7f;
            int index = 0;
            for (int layer = 0; layer < WAVE_PILE_LAYERS; ++layer)
            {
                for (int i = 0; i < WAVE_PILE_GRID; ++i)
                {
                    for (int j = 0; j < WAVE_PILE_GRID; ++j)
                    {
                        Vector3 jitter = RandomVec3Uniform(-0.3f, 0.3f);
                        bodyDef.position.X = spacing * (i - 0.5f * (WAVE_PILE_GRID - 1)) + jitter.X;
                        bodyDef.position.Y = 2.5f + 1.6f * layer + 0.3f * jitter.Y;
                        bodyDef.position.Z = spacing * (j - 0.5f * (WAVE_PILE_GRID - 1)) + jitter.Z;
                        bodyDef.rotation = RandomQuat();

                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                        data.bodies[index] = bodyId;

                        switch (index % 4)
                        {
                            case 0:
                                b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
                                break;

                            case 1:
                                b3CreateCapsuleShape(bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
                                break;

                            case 2:
                                b3CreateHullShape(bodyId, shapeDef, box.@base);
                                break;

                            default:
                                b3CreateHullShape(bodyId, shapeDef, rock);
                                break;
                        }

                        index += 1;
                    }
                }
            }

            B3_ASSERT(index == WAVE_PILE_BODY_COUNT);

            // The world keeps its own copy.
            b3DestroyHull(rock);

            return data;
        }

        public static bool UpdateWavePile(B3WorldId worldId, WavePileData data)
        {
            if (data.hash == 0)
            {
                if (b3World_GetAwakeBodyCount(worldId) == 0)
                {
                    data.hash = B3_HASH_INIT;
                    for (int i = 0; i < WAVE_PILE_BODY_COUNT; ++i)
                    {
                        B3WorldTransform xf = b3Body_GetTransform(data.bodies[i]);
                        data.hash = b3HashValue(data.hash, in xf);
                    }

                    data.sleepStep = data.stepCount;
                }
            }

            data.stepCount += 1;

            return data.hash != 0;
        }

        public static void DestroyWavePile(WavePileData data)
        {
            b3DestroyHeightField(data.heightField);
            data.heightField = null;
        }

        public static bool QuerySpawnOverlapCallback(B3ShapeId shapeId, object context)
        {
            QuerySpawnOverlapContext overlap = (QuerySpawnOverlapContext)context;
            overlap.count += 1;
            overlap.data.queryHitCount += 1;
            overlap.data.queryHash = b3HashValue(overlap.data.queryHash, in shapeId.index1);
            return true;
        }

        public static float QuerySpawnCastCallback(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong userMaterialId,
            int triangleIndex, int childIndex, object context)
        {
            ref float closest = ref Unsafe.Unbox<float>(context);
            closest = fraction;
            return fraction;
        }

        public static void QuerySpawnOnce(B3WorldId worldId, QuerySpawnData data)
        {
            B3QueryFilter filter = b3DefaultQueryFilter();

            // Ray result decides the spawn position, a miss seeds the cloud near the origin.
            B3Pos rayOrigin = RandomPos(new Vector3(-12.0f, -12.0f, -12.0f), new Vector3(12.0f, 12.0f, 12.0f));
            Vector3 rayTranslation = b3MulSV(30.0f, RandomUnitVector());

            B3Pos spawnPosition = default;
            B3RayResult ray = b3World_CastRayClosest(worldId, rayOrigin, rayTranslation, filter);
            if (ray.hit)
            {
                data.queryHitCount += 1;
                data.queryHash = b3HashValue(data.queryHash, in ray.fraction);
                data.queryHash = b3HashValue(data.queryHash, in ray.normal);
                spawnPosition = b3OffsetPos(ray.point, b3MulSV(1.2f, ray.normal));
            }
            else
            {
                spawnPosition = RandomPos(new Vector3(-6.0f, -6.0f, -6.0f), new Vector3(6.0f, 6.0f, 6.0f));
            }

            data.rayOrigin = rayOrigin;
            data.rayTranslation = rayTranslation;
            data.rayDidHit = ray.hit;
            data.rayPoint = ray.hit ? ray.point : b3OffsetPos(rayOrigin, rayTranslation);
            data.rayNormal = ray.hit ? ray.normal : b3Vec3_zero;

            // Overlap count picks the shape type.
            Vector3 center = RandomVec3Uniform(-10.0f, 10.0f);
            float extent = RandomFloatRange(1.0f, 4.0f);
            B3AABB aabb = default;
            aabb.lowerBound = new Vector3(center.X - extent, center.Y - extent, center.Z - extent);
            aabb.upperBound = new Vector3(center.X + extent, center.Y + extent, center.Z + extent);

            QuerySpawnOverlapContext overlap = new QuerySpawnOverlapContext { data = data };
            b3World_OverlapAABB(worldId, aabb, filter, QuerySpawnOverlapCallback, overlap);

            data.overlapBounds = aabb;
            data.overlapCount = overlap.count;

            // Sphere cast fraction sets the spawn size.
            float fraction = 1.0f;
            Vector3 proxyPoint = b3Vec3_zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in proxyPoint), 1, QUERY_SPAWN_CAST_RADIUS);
            object fractionBox = fraction;
            b3World_CastShape(worldId, rayOrigin, proxy, rayTranslation, filter, QuerySpawnCastCallback, fractionBox);
            b3Unbox(fractionBox, out fraction);
            if (fraction < 1.0f)
            {
                data.queryHitCount += 1;
                data.queryHash = b3HashValue(data.queryHash, in fraction);
            }

            data.castFraction = fraction;

            float size = 0.3f + 0.2f * fraction;

            // Damping guarantees everything comes to rest.
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = spawnPosition;
            bodyDef.rotation = RandomQuat();
            bodyDef.linearVelocity = RandomVec3Uniform(-0.2f, 0.2f);
            bodyDef.angularVelocity = RandomVec3Uniform(-0.5f, 0.5f);
            bodyDef.linearDamping = 1.0f;
            bodyDef.angularDamping = 1.0f;

            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.rollingResistance = 0.2f;

            switch ((data.spawnCount + overlap.count) % 3)
            {
                case 0:
                    {
                        B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = size };
                        b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
                        break;
                    }
                    break;

                case 1:
                    {
                        B3Capsule capsule = new B3Capsule
                        {
                            center1 = new Vector3(0.0f, -size, 0.0f),
                            center2 = new Vector3(0.0f, size, 0.0f),
                            radius = 0.7f * size,
                        };
                        b3CreateCapsuleShape(bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
                        break;
                    }
                    break;

                default:
                    {
                        B3BoxHull box = b3MakeBoxHull(size, 0.7f * size, 0.5f * size);
                        b3CreateHullShape(bodyId, shapeDef, box.@base);
                        break;
                    }
                    break;
            }

            data.bodies[data.spawnCount] = bodyId;
            data.spawnCount += 1;
            data.lastSpawnPosition = spawnPosition;
        }

        public static QuerySpawnData CreateQuerySpawn(B3WorldId worldId)
        {
            QuerySpawnData data = new QuerySpawnData();

            g_randomSeed = 71689;

            // Empty space, motion comes only from spawn velocities and overlap pushes.
            b3World_SetGravity(worldId, b3Vec3_zero);

            return data;
        }

        public static bool UpdateQuerySpawn(B3WorldId worldId, QuerySpawnData data)
        {
            if (data.spawnCount < QUERY_SPAWN_COUNT)
            {
                QuerySpawnOnce(worldId, data);
            }
            else if (data.hash == 0 && b3World_GetAwakeBodyCount(worldId) == 0)
            {
                data.hash = B3_HASH_INIT;
                for (int i = 0; i < QUERY_SPAWN_COUNT; ++i)
                {
                    B3WorldTransform xf = b3Body_GetTransform(data.bodies[i]);
                    data.hash = b3HashValue(data.hash, in xf);
                }

                data.sleepStep = data.stepCount;
            }

            data.stepCount += 1;

            return data.hash != 0;
        }

        public static void DestroyQuerySpawn(QuerySpawnData data)
        {
        }

        public static FallingHingeData CreateFallingHinges(B3WorldId worldId)
        {
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                B3BoxHull box2 = b3MakeBoxHull(40.0f, 1.0f, 40.0f);
                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                b3CreateHullShape(groundId, shapeDef2, box2.@base);
            }

            int columnCount = 4;
            int rowCount = 20;
            int bodyCount = rowCount * columnCount;

            B3BodyId[] bodyIds = b3Alloc<B3BodyId>((int)(ulong)bodyCount);

            float h = 0.25f;
            B3BoxHull box = b3MakeBoxHull(h, h, h);

            B3ShapeDef shapeDef = b3DefaultShapeDef();

            B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
            jointDef.enableLimit = true;
            jointDef.lowerAngle = -0.1f * B3_PI;
            jointDef.upperAngle = 0.2f * B3_PI;
            jointDef.enableSpring = true;
            jointDef.hertz = 1.0f;
            jointDef.dampingRatio = 1.0f;
            jointDef.enableMotor = true;
            jointDef.maxMotorTorque = 0.25f;
            jointDef.@base.localFrameA.p = new Vector3(-h, h, 0.0f);
            jointDef.@base.localFrameB.p = new Vector3(-h, -h, 0.0f);
            jointDef.@base.constraintHertz = 60.0f;
            jointDef.@base.constraintDampingRatio = 0.0f;
            jointDef.@base.drawScale = 0.5f;

            int bodyIndex = 0;
            float offset = 0.4f * h;
            float dx = 10.0f * h;
            float xBase = -0.5f * dx * (columnCount - 1.0f);

            for (int j = 0; j < columnCount; ++j)
            {
                float x = xBase + j * dx;

                B3BodyId prevBodyId = b3_nullBodyId;

                for (int i = 0; i < rowCount; ++i)
                {
                    B3BodyDef bodyDef = b3DefaultBodyDef();
                    bodyDef.type = B3BodyType.b3_dynamicBody;

                    bodyDef.position.X = x + offset * i;
                    bodyDef.position.Y = h + 2.0f * h * i;

                    // this tests the deterministic cosine and sine functions
                    float angle = (i & 1) == 0 ? -0.1f : 0.1f;
                    bodyDef.rotation = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, angle);

                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                    if ((i & 1) == 0)
                    {
                        prevBodyId = bodyId;
                    }
                    else
                    {
                        jointDef.@base.bodyIdA = prevBodyId;
                        jointDef.@base.bodyIdB = bodyId;
                        b3CreateRevoluteJoint(worldId, jointDef);
                        prevBodyId = b3_nullBodyId;
                    }

                    b3CreateHullShape(bodyId, shapeDef, box.@base);

                    B3_ASSERT(bodyIndex < bodyCount);
                    bodyIds[bodyIndex] = bodyId;

                    bodyIndex += 1;
                }
            }

            B3_ASSERT(bodyIndex == bodyCount);

            FallingHingeData data = new FallingHingeData { bodyIds = bodyIds, bodyCount = bodyCount, sleepStep = -1 };
            return data;
        }

        public static bool UpdateFallingHinges(B3WorldId worldId, FallingHingeData data)
        {
            if (data.hash == 0)
            {
                B3BodyEvents bodyEvents = b3World_GetBodyEvents(worldId);

                if (bodyEvents.moveCount == 0)
                {
                    B3_ASSERT(b3World_GetAwakeBodyCount(worldId) == 0);

                    data.hash = B3_HASH_INIT;
                    for (int i = 0; i < data.bodyCount; ++i)
                    {
                        B3WorldTransform transform = b3Body_GetTransform(data.bodyIds[i]);
                        data.hash = b3HashValue(data.hash, in transform);
                    }

                    data.sleepStep = data.stepCount;
                }
            }

            data.stepCount += 1;

            return data.hash != 0;
        }

        public static void DestroyFallingHinges(FallingHingeData data)
        {
            b3Free(data.bodyIds);
            data.bodyIds = null;
        }
    }
}
