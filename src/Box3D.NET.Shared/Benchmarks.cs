// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3RevoluteJoints;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Determinism;
using static Box3D.NET.Shared.Humans;
using static Box3D.NET.Shared.MeshDrop;
using static Box3D.NET.Shared.Utils;

namespace Box3D.NET.Shared
{
    public static class Benchmarks
    {
        public const int BENCHMARK_DEBUG = 1;
        public const int RAIN_GRID_COUNT = 3;
        public const float RAIN_GRID_SIZE = 15.0f;
        public const int RAIN_GROUP_SIZE = 2;
        public const int RAIN_LARGE_WORLD = 0;
        public const int STATIC_FLOOR_GRID = 32;
        public const int STATIC_FLOOR_SPHERES = 16;
        public const float STATIC_FLOOR_CELL_SIZE = 10.0f;
        public const int STATIC_FLOOR_DROP_INTERVAL = 8;
        public const int SPINNER_SEGMENT_COUNT = 90;
        public const int SLEEP_PYRAMID_COUNT = 10;
        public const int VILLAGE_BODY_GRID = 10;
        public const int VILLAGE_GRID = 10;
        public const int VILLAGE_TILE_WIDTH = 4;
        public const int VILLAGE_STEP_COUNT = 600;
        public const float VILLAGE_CAST_LENGTH = 12.0f;
        public const float VILLAGE_CAST_RADIUS = 0.05f;
        public const int VILLAGE_MAX_CASTS = (VILLAGE_GRID * VILLAGE_TILE_WIDTH + 1);
        public const float VILLAGE_CAST_HEIGHT = 10.0f;

        public static B3ShapeId g_groundShapeId = default;
        public static RainData g_rainData = new RainData();
        public static StaticFloorData g_staticFloorData = new StaticFloorData();
        public static BenchmarkMeshData g_treeData;
        public static BenchmarkMeshData g_meshDropData;
        public static JunkyardData g_junkyardData = new JunkyardData();
        public static SpinnerData g_spinnerData = new SpinnerData();
        public static SleepData g_sleepData = new SleepData();
        public static VillageData g_villageData = new VillageData();

        /// <summary>
        /// This is used by the sample app to draw a ground grid. Should only
        /// be used for box hulls.
        /// </summary>
        public static B3ShapeId GetGroundShapeId()
        {
            return g_groundShapeId;
        }

        public static void ResetGroundShapeId()
        {
            g_groundShapeId = b3_nullShapeId;
        }

        public static void CreateJointGrid(B3WorldId worldId)
        {
            b3World_EnableSleeping(worldId, false);

            int n = BENCHMARK_DEBUG != 0 ? 10 : 100;

            // Allocate to avoid huge stack usage
            Span<B3BodyId> bodies = b3Alloc<B3BodyId>(n * n);
            int index = 0;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.filter.categoryBits = 2;
            shapeDef.filter.maskBits = ~2u;

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.4f };

            B3SphericalJointDef jointDef = b3DefaultSphericalJointDef();
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.enableSleep = false;

            for (int k = 0; k < n; ++k)
            {
                for (int i = 0; i < n; ++i)
                {
                    float fk = k;
                    float fi = i;

                    if (i == 0)
                    {
                        bodyDef.type = B3BodyType.b3_staticBody;
                    }
                    else
                    {
                        bodyDef.type = B3BodyType.b3_dynamicBody;
                    }

                    bodyDef.position = new Vector3(fk, -fi, 0.0f);

                    B3BodyId body = b3CreateBody(worldId, bodyDef);

                    b3CreateSphereShape(body, shapeDef, new Span<B3Sphere>(ref sphere));

                    if (i > 0)
                    {
                        jointDef.@base.bodyIdA = bodies[index - 1];
                        jointDef.@base.bodyIdB = body;
                        jointDef.@base.localFrameA.p = new Vector3(0.0f, -0.5f, 0.0f);
                        jointDef.@base.localFrameB.p = new Vector3(0.0f, 0.5f, 0.0f);
                        b3CreateSphericalJoint(worldId, jointDef);
                    }

                    if (k > 0)
                    {
                        jointDef.@base.bodyIdA = bodies[index - n];
                        jointDef.@base.bodyIdB = body;
                        jointDef.@base.localFrameA.p = new Vector3(0.5f, 0.0f, 0.0f);
                        jointDef.@base.localFrameB.p = new Vector3(-0.5f, 0.0f, 0.0f);
                        b3CreateSphericalJoint(worldId, jointDef);
                    }

                    bodies[index++] = body;
                }
            }

            b3Free(bodies);
        }

        /// <summary>
        /// The 80 block version falls over after 1000 steps.
        /// </summary>
        public static void CreateLargePyramid(B3WorldId worldId)
        {
            b3World_EnableSleeping(worldId, false);

            int baseCount = BENCHMARK_DEBUG != 0 ? 20 : 100;

            {
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                bodyDef2.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef2);

                B3BoxHull box2 = b3MakeBoxHull(400.0f, 1.0f, 400.0f);
                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                g_groundShapeId = b3CreateHullShape(groundId, shapeDef2, box2.@base);
            }

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 100.0f;

            float h = 0.5f;
            B3BoxHull box = b3MakeBoxHull(h, h, h);

            float shift = 1.0f * h;

            for (int i = 0; i < baseCount; ++i)
            {
                float y = (2.0f * i + 1.0f) * shift;

                for (int j = i; j < baseCount; ++j)
                {
                    float x = (i + 1.0f) * shift + 2.0f * (j - i) * shift - h * baseCount;

                    bodyDef.position = new Vector3(x, y, 0.0f);

                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                    b3CreateHullShape(bodyId, shapeDef, box.@base);
                }
            }
        }

        public static void CreateWidePyramid(B3WorldId worldId)
        {
            {
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                bodyDef2.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef2);

                B3BoxHull box2 = b3MakeBoxHull(100.0f, 1.0f, 100.0f);
                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                g_groundShapeId = b3CreateHullShape(groundId, shapeDef2, box2.@base);
            }

            float boxSize = 2.0f;
            float boxSeparation = 0.5f;
            float halfBoxSize = 0.5f * boxSize;
            int pyramidHeight = BENCHMARK_DEBUG != 0 ? 5 : 15;

            float h = (float)(halfBoxSize - 0.025);
            B3BoxHull box = b3MakeBoxHull(h, h, h);
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            B3ShapeDef shapeDef = b3DefaultShapeDef();

            for (int i = 0; i < pyramidHeight; ++i)
            {
                for (int j = i / 2; j < pyramidHeight - (i + 1) / 2; ++j)
                {
                    for (int k = i / 2; k < pyramidHeight - (i + 1) / 2; ++k)
                    {
                        float x = -pyramidHeight + boxSize * j + ((i & 1) != 0 ? halfBoxSize : 0.0f);
                        float y = 1.0f + (boxSize + boxSeparation) * i;
                        float z = -pyramidHeight + boxSize * k + ((i & 1) != 0 ? halfBoxSize : 0.0f);
                        bodyDef.position = new Vector3(x, y, z);

                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                        b3CreateHullShape(bodyId, shapeDef, box.@base);
                    }
                }
            }
        }

        public static void CreateSmallPyramid(B3WorldId worldId, int baseCount, float extent, float centerX, float baseZ)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.enableSleep = false;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 100.0f;

            B3BoxHull box = b3MakeBoxHull(extent, extent, extent);

            for (int i = 0; i < baseCount; ++i)
            {
                float y = (2.0f * i + 1.0f) * extent;

                for (int j = i; j < baseCount; ++j)
                {
                    float x = (i + 1.0f) * extent + 2.0f * (j - i) * extent + centerX - 0.5f;
                    bodyDef.position = new Vector3(x, y, baseZ);

                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                    b3CreateHullShape(bodyId, shapeDef, box.@base);
                }
            }
        }

        public static void CreateManyPyramids(B3WorldId worldId)
        {
            int baseCount = 10;
            float extent = 0.5f;
            int rowCount = BENCHMARK_DEBUG != 0 ? 3 : 14;
            int columnCount = BENCHMARK_DEBUG != 0 ? 3 : 14;
            float groundExtent = extent * columnCount * (baseCount + 1.0f);

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                B3ShapeDef shapeDef = b3DefaultShapeDef();
                B3BoxHull box = b3MakeBoxHull(groundExtent, 1.0f, groundExtent);
                g_groundShapeId = b3CreateHullShape(groundId, shapeDef, box.@base);
            }

            float baseWidth = 2.0f * extent * baseCount;
            float baseZ = -groundExtent + 2.0f * extent;
            float deltaZ = 2.0f * (groundExtent - 2.0f * extent) / (rowCount - 1.0f);

            for (int i = 0; i < rowCount; ++i)
            {
                for (int j = 0; j < columnCount; ++j)
                {
                    float centerX = -groundExtent + j * (baseWidth + 2.0f * extent) + 2.0f * extent;
                    CreateSmallPyramid(worldId, baseCount, extent, centerX, baseZ);
                }

                baseZ += deltaZ;
            }
        }

        public static void GetRainCapacity(ref B3Capacity capacity)
        {
        }

        public static void CreateRain(B3WorldId worldId)
        {
            g_rainData.CopyFrom(new RainData());

            g_rainData.groups = b3Alloc<Group>(RAIN_GRID_COUNT * RAIN_GRID_COUNT);
            b3MemZero<Group>(g_rainData.groups, RAIN_GRID_COUNT * RAIN_GRID_COUNT);

            int halfMeshGridRows = 4;
            float meshGridCellWidth = RAIN_GRID_SIZE / (2.0f * halfMeshGridRows);
            g_rainData.gridMesh = b3CreateGridMesh(2 * halfMeshGridRows, 2 * halfMeshGridRows, meshGridCellWidth, 1, true);
            g_rainData.torusMesh = b3CreateTorusMesh(16, 16, 0.25f * RAIN_GRID_SIZE, 1.0f);

            float span = RAIN_GRID_SIZE * RAIN_GRID_COUNT;
            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            bodyDef.position.X = -0.5f * span + 0.5f * RAIN_GRID_SIZE;
            for (int i = 0; i < RAIN_GRID_COUNT; ++i)
            {
                bodyDef.position.Z = -0.5f * span + 0.5f * RAIN_GRID_SIZE;
                for (int j = 0; j < RAIN_GRID_COUNT; ++j)
                {
                    B3BodyId body = b3CreateBody(worldId, bodyDef);
                    b3CreateMeshShape(body, shapeDef, g_rainData.gridMesh, b3Vec3_one);
                    b3CreateMeshShape(body, shapeDef, g_rainData.torusMesh, b3Vec3_one);

                    bodyDef.position.Z += RAIN_GRID_SIZE;
                }

                bodyDef.position.X += RAIN_GRID_SIZE;
            }

            // b3World_SetJointTuning( worldId, 60.0f, 1.0f );
        }

        public static void DestroyRain()
        {
            b3DestroyMesh(g_rainData.gridMesh);
            b3DestroyMesh(g_rainData.torusMesh);

            b3Free(g_rainData.groups);
            g_rainData.groups = null;
        }

        public static void CreateGroup(B3WorldId worldId, int rowIndex, int columnIndex)
        {
            B3_ASSERT(rowIndex < 3 && columnIndex < 3);

            int groupIndex = rowIndex * RAIN_GRID_COUNT + columnIndex;

            float span = RAIN_GRID_COUNT * RAIN_GRID_SIZE;
            float groupDistance = 1.0f * span / RAIN_GRID_COUNT;

            B3Pos position = default;
            position.X = -0.5f * span + groupDistance * (columnIndex + 0.5f);
            position.Y = 20.0f;
            position.Z = -0.5f * span + groupDistance * (rowIndex + 0.5f);

            float frictionTorque = 5.0f;
            float hertz = 1.0f;
            float dampingRatio = 0.7f;
            bool colorize = false;

            for (int i = 0; i < RAIN_GROUP_SIZE; ++i)
            {
                Human human = g_rainData.groups[groupIndex].humans[i];
                CreateHuman(human, worldId, position, frictionTorque, hertz, dampingRatio, groupIndex, null, colorize);
                position.X += 0.75f;
            }
        }

        public static void DestroyGroup(int rowIndex, int columnIndex)
        {
            B3_ASSERT(rowIndex < 3 && columnIndex < 3);

            int groupIndex = rowIndex * RAIN_GRID_COUNT + columnIndex;

            for (int i = 0; i < RAIN_GROUP_SIZE; ++i)
            {
                DestroyHuman(g_rainData.groups[groupIndex].humans[i]);
            }
        }

        public static void StepRain(B3WorldId worldId, int stepCount)
        {
            int delay = BENCHMARK_DEBUG != 0 ? 0x7F : 0x2F;
            int increment = RAIN_LARGE_WORLD != 0 ? 100 : 1;

            if ((stepCount & delay) == 0)
            {
                if (g_rainData.columnCount < RAIN_GRID_COUNT)
                {
                    for (int i = 0; i < RAIN_GRID_COUNT; i += increment)
                    {
                        CreateGroup(worldId, i, g_rainData.columnCount);
                    }

                    g_rainData.columnCount = b3MinInt(g_rainData.columnCount + increment, RAIN_GRID_COUNT);
                }
                else
                {
                    for (int i = 0; i < RAIN_GRID_COUNT; i += increment)
                    {
                        DestroyGroup(i, g_rainData.columnIndex);
                        CreateGroup(worldId, i, g_rainData.columnIndex);
                    }

                    g_rainData.columnIndex = g_rainData.columnIndex + increment;
                    if (g_rainData.columnIndex >= RAIN_GRID_COUNT)
                    {
                        g_rainData.columnIndex = 0;
                    }
                }
            }
        }

        public static void GetLargeWorldCapacity(ref B3Capacity capacity)
        {
            int floorCount = STATIC_FLOOR_GRID * STATIC_FLOOR_GRID;
            capacity.staticShapeCount = floorCount;
            capacity.staticBodyCount = floorCount;
            capacity.dynamicShapeCount = STATIC_FLOOR_SPHERES;
            capacity.dynamicBodyCount = STATIC_FLOOR_SPHERES;
            capacity.contactCount = b3MaxInt(1024, 8 * STATIC_FLOOR_SPHERES);
        }

        public static void CreateLargeWorld(B3WorldId worldId)
        {
            g_staticFloorData.CopyFrom(new StaticFloorData());

            float cell = STATIC_FLOOR_CELL_SIZE;
            int gridCount = STATIC_FLOOR_GRID;
            float halfSpan = 0.5f * cell * gridCount;

            B3BoxHull box = b3MakeBoxHull(0.5f * cell, 0.25f, 0.5f * cell);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            // The trigger: every static shape gets buffered into the move set on creation.
            shapeDef.invokeContactCreation = true;

            for (int i = 0; i < gridCount; ++i)
            {
                float x = -halfSpan + (i + 0.5f) * cell;
                for (int j = 0; j < gridCount; ++j)
                {
                    float z = -halfSpan + (j + 0.5f) * cell;
                    bodyDef.position = new Vector3(x, 0.0f, z);
                    B3BodyId body = b3CreateBody(worldId, bodyDef);
                    b3CreateHullShape(body, shapeDef, box.@base);
                }
            }
        }

        public static void StepLargeWorld(B3WorldId worldId, int stepCount)
        {
            if (g_staticFloorData.spheresDropped >= STATIC_FLOOR_SPHERES)
            {
                return;
            }

            if (stepCount == 0)
            {
                return;
            }

            if ((stepCount % STATIC_FLOOR_DROP_INTERVAL) != 0)
            {
                return;
            }

            // Spread spheres in a coarse grid across the floor so they don't all pile on one box.
            int side = 1;
            while (side * side < STATIC_FLOOR_SPHERES)
            {
                side += 1;
            }

            int idx = g_staticFloorData.spheresDropped;
            int gi = idx % side;
            int gj = idx / side;

            float halfSpan = 0.5f * STATIC_FLOOR_CELL_SIZE * STATIC_FLOOR_GRID;
            // Confine drops to the inner 80% of the floor so spheres can't roll off the edge.
            float inset = 0.1f * 2.0f * halfSpan;
            float usable = 2.0f * halfSpan - 2.0f * inset;
            float x = -halfSpan + inset + (gi + 0.5f) * (usable / side);
            float z = -halfSpan + inset + (gj + 0.5f) * (usable / side);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(x, 1.5f, z);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };

            B3BodyId body = b3CreateBody(worldId, bodyDef);
            b3CreateSphereShape(body, shapeDef, new Span<B3Sphere>(ref sphere));

            g_staticFloorData.spheresDropped += 1;
        }

        public static void GetWasherCapacity(ref B3Capacity capacity)
        {
            capacity.staticShapeCount = 16;
            capacity.dynamicShapeCount = 10000;
            capacity.staticBodyCount = 16;
            capacity.dynamicBodyCount = 10000;
            capacity.contactCount = 60000;
        }

        public static void CreateWasher(B3WorldId worldId)
        {
            bool kinematic = true;

            B3BodyId groundId = default;
            {
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                bodyDef2.position.Y = -1.0f;
                groundId = b3CreateBody(worldId, bodyDef2);

                B3BoxHull box = b3MakeBoxHull(60.0f, 1.0f, 60.0f);
                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                g_groundShapeId = b3CreateHullShape(groundId, shapeDef2, box.@base);
            }

            {
                float motorSpeed = 25.0f;

                B3BodyDef bodyDef3 = b3DefaultBodyDef();
                bodyDef3.position = new Vector3(0.0f, 21.0f, 0.0f);

                if (kinematic == true)
                {
                    bodyDef3.type = B3BodyType.b3_kinematicBody;
                    bodyDef3.angularVelocity = new Vector3(0.0f, 0.0f, (B3_PI / 180.0f) * motorSpeed);
                    bodyDef3.linearVelocity = new Vector3(0.001f, -0.002f, 0.0f);
                }
                else
                {
                    bodyDef3.type = B3BodyType.b3_dynamicBody;
                }

                B3BodyId bodyId = b3CreateBody(worldId, bodyDef3);

                B3ShapeDef shapeDef3 = b3DefaultShapeDef();

                float r0 = 14.0f;
                float r1 = 16.0f;
                float r2 = 18.0f;
                Vector3 nd = new Vector3(0.0f, 0.0f, -10.0f);
                Vector3 pd = new Vector3(0.0f, 0.0f, 10.0f);

                float angle = B3_PI / 18.0f;
                B3Quat q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, angle);
                B3Quat qo = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.1f * angle);
                Vector3 u1 = new Vector3(1.0f, 0.0f, 0.0f);
                for (int i = 0; i < 36; ++i)
                {
                    Vector3 u2 = default;
                    if (i == 35)
                    {
                        u2 = new Vector3(1.0f, 0.0f, 0.0f);
                    }
                    else
                    {
                        u2 = b3RotateVector(q, u1);
                    }

                    {
                        Vector3 a1 = b3InvRotateVector(qo, u1);
                        Vector3 a2 = b3RotateVector(qo, u2);
                        Vector3 p1 = b3MulAdd(nd, r1, a1);
                        Vector3 p2 = b3MulAdd(nd, r2, a1);
                        Vector3 p3 = b3MulAdd(nd, r1, a2);
                        Vector3 p4 = b3MulAdd(nd, r2, a2);
                        Vector3 p5 = b3MulAdd(pd, r1, a1);
                        Vector3 p6 = b3MulAdd(pd, r2, a1);
                        Vector3 p7 = b3MulAdd(pd, r1, a2);
                        Vector3 p8 = b3MulAdd(pd, r2, a2);

                        Span<Vector3> points = [p1, p2, p3, p4, p5, p6, p7, p8];
                        B3HullData hull = b3CreateHull(points, 8, 8);
                        b3CreateHullShape(bodyId, shapeDef3, hull);
                        b3DestroyHull(hull);
                    }

                    if (i % 9 == 0)
                    {
                        Vector3 p1 = b3MulAdd(nd, r0, u1);
                        Vector3 p2 = b3MulAdd(nd, r1, u1);
                        Vector3 p3 = b3MulAdd(nd, r0, u2);
                        Vector3 p4 = b3MulAdd(nd, r1, u2);
                        Vector3 p5 = b3MulAdd(pd, r0, u1);
                        Vector3 p6 = b3MulAdd(pd, r1, u1);
                        Vector3 p7 = b3MulAdd(pd, r0, u2);
                        Vector3 p8 = b3MulAdd(pd, r1, u2);

                        Span<Vector3> points = [p1, p2, p3, p4, p5, p6, p7, p8];
                        B3HullData hull = b3CreateHull(points, 8, 8);
                        b3CreateHullShape(bodyId, shapeDef3, hull);
                        b3DestroyHull(hull);
                    }

                    u1 = u2;
                }

                if (kinematic == false)
                {
                    B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
                    jointDef.@base.bodyIdA = groundId;
                    jointDef.@base.bodyIdB = bodyId;
                    jointDef.@base.localFrameA.p.Y = 10.0f;
                    jointDef.motorSpeed = (B3_PI / 180.0f) * motorSpeed;
                    jointDef.maxMotorTorque = 1e8f;
                    jointDef.enableMotor = true;

                    b3CreateRevoluteJoint(worldId, jointDef);
                }
            }

            int gridCount = BENCHMARK_DEBUG != 0 ? 8 : 20;
            float a = 0.2f;

            B3BoxHull cube = b3MakeBoxHull(a, a, a);
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            float x = -2.0f * a * gridCount;
            for (int i = 0; i < gridCount; ++i)
            {
                float y = -2.0f * a * gridCount + 21.0f;
                for (int j = 0; j < gridCount; ++j)
                {
                    float z = -2.0f * a * gridCount;
                    for (int k = 0; k < gridCount; ++k)
                    {
                        bodyDef.position = new Vector3(x, y, z);
                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                        b3CreateHullShape(bodyId, shapeDef, cube.@base);
                        z += 4.0f * a;
                    }

                    y += 4.0f * a;
                }

                x += 4.0f * a;
            }
        }

        public static void CreateTrees(B3WorldId worldId, int scale, bool useHeightField)
        {
            g_treeData = default;

            // float tilt = 0.15f * B3_PI;
            float tilt = 0.0f * B3_PI;
            int xCount = scale * 150;
            // int zCount = BENCHMARK_DEBUG ? 100 : 400;
            int zCount = scale * 200;

            float cellWidth = 1.0f / scale;
            float amplitude = 0.4f;
            float rowHz = 0.05f;
            float columnHz = 0.1f;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.position = Vector3.Zero;
            bodyDef.rotation = b3MakeQuatFromAxisAngle(new Vector3(1.0f, 0.0f, (float)0.0), tilt);
            if (useHeightField)
            {
                Vector3 corner = new Vector3(-0.5f * cellWidth * xCount, 0.0f, -0.5f * cellWidth * zCount);
                corner = b3RotateVector(bodyDef.rotation, corner);
                bodyDef.position = new Vector3(corner.X, corner.Y, corner.Z);
            }
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();

            if (useHeightField)
            {
                int countX = xCount + 1;
                int countZ = zCount + 1;
                float[] heights = b3Alloc<float>(countX * countZ);
                byte[] materialIndices = b3Alloc<byte>((int)(ulong)(xCount * zCount));

                float omegaX = 2.0f * B3_PI * columnHz * cellWidth;
                float omegaZ = 2.0f * B3_PI * rowHz * cellWidth;
                for (int iz = 0; iz < countZ; ++iz)
                {
                    float sz = b3ComputeCosSin(omegaZ * iz).sine;
                    for (int ix = 0; ix < countX; ++ix)
                    {
                        float sx = b3ComputeCosSin(omegaX * ix).sine;
                        heights[iz * countX + ix] = sx * sz;
                    }
                }

                B3HeightFieldDef hfDef = default;
                hfDef.heights = heights;
                hfDef.materialIndices = materialIndices;
                hfDef.scale = new Vector3(cellWidth, amplitude, cellWidth);
                hfDef.countX = countX;
                hfDef.countZ = countZ;
                hfDef.globalMinimumHeight = -1.0f;
                hfDef.globalMaximumHeight = 1.0f;
                hfDef.clockwiseWinding = false;

                g_treeData.heightField = b3CreateHeightField(hfDef);
                b3Free(heights);
                b3Free(materialIndices);

                b3CreateHeightFieldShape(groundId, shapeDef, g_treeData.heightField);
            }
            else
            {
                g_treeData.meshData = b3CreateWaveMesh(xCount, zCount, cellWidth, amplitude, rowHz, columnHz);
                b3CreateMeshShape(groundId, shapeDef, g_treeData.meshData, b3Vec3_one);
            }

            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.sleepThreshold = 0.2f;
            bodyDef.rotation = b3Quat_identity;

            int bodyCount = BENCHMARK_DEBUG != 0 ? 10 : 50;

            shapeDef.baseMaterial.friction = 0.9f;
            shapeDef.baseMaterial.rollingResistance = 0.05f;
            shapeDef.updateBodyMass = false;
            shapeDef.density = 1.0f;

            int hullCount = 22;
            B3FixedArray22<B3HullData> hulls = default;

            float y = 1.0f;
            float r = 0.75f;
            float l = 1.5f;
            for (int i = 0; i < hullCount; ++i)
            {
                hulls[i] = b3CreateCylinder(l + 2.0f * r, r, y - r, 6);
                y += l + 2.0f * r;
                r = 0.95f * r;
            }

            float angularVelocity = -0.5f;
            float z = BENCHMARK_DEBUG != 0 ? -15.0f : -70.0f;
            B3CosSin cs = b3ComputeCosSin(tilt);
            float yTilt = cs.sine / cs.cosine;
            for (int bodyIndex = 0; bodyIndex < bodyCount; ++bodyIndex)
            {
                bodyDef.position = new Vector3((float)0.0, 1.0f - z * yTilt, z);
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                for (int shapeIndex = 0; shapeIndex < 22; ++shapeIndex)
                {
                    // Random rotation provided no benefit to behavior.
                    // float angle = B3_PI * RandomFloat();
                    // b3Transform xf;
                    // xf.p = b3Vec3_zero;
                    // xf.q = b3MakeQuatFromAxisAngle( (b3Vec3){ 0.0f, 1.0f, 0.0f }, angle );
                    // b3Vec3 scale = {1.0f, 1.0f, 1.0f};
                    // b3CreateTransformedHullShape( bodyId, &shapeDef, hulls[shapeIndex], xf, scale );
                    b3CreateHullShape(bodyId, shapeDef, hulls[shapeIndex]);
                }

                float velocityScale = 0.5f + (0.5f * bodyIndex) / bodyCount;
                b3Body_ApplyMassFromShapes(bodyId);
                B3Pos center = b3Body_GetWorldCenter(bodyId);
                Vector3 omega = new Vector3(0.0f, 0.0f, velocityScale * angularVelocity);
                Vector3 v = b3Cross(omega, b3SubPos(center, bodyDef.position));
                b3Body_SetAngularVelocity(bodyId, omega);
                b3Body_SetLinearVelocity(bodyId, v);

                z += 3.0f;
                angularVelocity = -angularVelocity;
            }

            for (int i = 0; i < hullCount; ++i)
            {
                b3DestroyHull(hulls[i]);
            }
        }

        public static void CreateTrees25(B3WorldId worldId)
        {
            CreateTrees(worldId, 4, false);
        }

        public static void CreateTrees50(B3WorldId worldId)
        {
            CreateTrees(worldId, 2, false);
        }

        public static void CreateTrees100(B3WorldId worldId)
        {
            CreateTrees(worldId, 1, false);
        }

        public static void CreateTrees25HeightField(B3WorldId worldId)
        {
            CreateTrees(worldId, 4, true);
        }

        public static void CreateTrees50HeightField(B3WorldId worldId)
        {
            CreateTrees(worldId, 2, true);
        }

        public static void CreateTrees100HeightField(B3WorldId worldId)
        {
            CreateTrees(worldId, 1, true);
        }

        public static void DestroyTrees()
        {
            if (g_treeData.meshData != null)
            {
                b3DestroyMesh(g_treeData.meshData);
            }

            if (g_treeData.heightField != null)
            {
                b3DestroyHeightField(g_treeData.heightField);
            }

            g_treeData = default;
        }

        public static void CreateMeshDropBenchmark(B3WorldId worldId)
        {
            g_meshDropData = default;

            int meshGridCount = 120;
            int borderCount = 10;
            float cellWidth = 1.0f;

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                float rowHz = 0.1f;
                float columnHz = 0.2f;
                float groundAmplitude = 0.5f;

                g_meshDropData.meshData = b3CreateWaveMesh(meshGridCount, meshGridCount, cellWidth, groundAmplitude, rowHz, columnHz);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.filter.categoryBits = 1;
                b3CreateMeshShape(groundId, shapeDef, g_meshDropData.meshData, b3Vec3_one);
            }

            {
                B3BoxHull box = b3MakeBoxHull(0.02f, 0.2f, 0.04f);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;

                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.baseMaterial.rollingResistance = 0.1f;

                // Don't allow shapes to collide with each other.
                shapeDef.filter.categoryBits = 2;
                shapeDef.filter.maskBits = 1;

                g_randomSeed = 3963634789;

                int gridCount = BENCHMARK_DEBUG != 0 ? 20 : 100;
                float spacing = cellWidth * (meshGridCount - 2 * borderCount) / gridCount;
                float offset = 0.5f * spacing * (1 - gridCount);

                for (int i = 0; i < gridCount; ++i)
                {
                    for (int j = 0; j < gridCount; ++j)
                    {
                        Vector3 linearVelocity = RandomVec3Uniform(-1.0f, 1.0f);
                        Vector3 angularVelocity = RandomVec3Uniform(-5.0f, 5.0f);

                        bodyDef.position = new Vector3(offset + spacing * i, 5.0f, offset + spacing * j);
                        bodyDef.linearVelocity = linearVelocity;
                        bodyDef.angularVelocity = angularVelocity;
                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                        b3CreateHullShape(bodyId, shapeDef, box.@base);
                    }
                }
            }
        }

        public static void DestroyMeshDropBenchmark()
        {
            b3DestroyMesh(g_meshDropData.meshData);
            g_meshDropData = default;
        }

        public static void CreateJunkyard(B3WorldId worldId)
        {
            B3BodyId groundId = default;
            {
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                bodyDef2.position.Y = -1.0f;
                groundId = b3CreateBody(worldId, bodyDef2);
            }

            {
                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                {
                    B3BoxHull box = b3MakeBoxHull(120.0f, 1.0f, 120.0f);
                    g_groundShapeId = b3CreateHullShape(groundId, shapeDef2, box.@base);
                }
                {
                    Vector3 offset = new Vector3(-50.0f, 8.0f, 0.0f);
                    B3BoxHull box = b3MakeOffsetBoxHull(1.0f, 8.0f, 50.0f, offset);
                    b3CreateHullShape(groundId, shapeDef2, box.@base);
                }
                {
                    Vector3 offset = new Vector3(50.0f, 8.0f, 0.0f);
                    B3BoxHull box = b3MakeOffsetBoxHull(1.0f, 8.0f, 50.0f, offset);
                    b3CreateHullShape(groundId, shapeDef2, box.@base);
                }
                {
                    Vector3 offset = new Vector3(0.0f, 8.0f, -50.0f);
                    B3BoxHull box = b3MakeOffsetBoxHull(50.0f, 8.0f, 1.0f, offset);
                    b3CreateHullShape(groundId, shapeDef2, box.@base);
                }
                {
                    Vector3 offset = new Vector3(0.0f, 8.0f, 50.0f);
                    B3BoxHull box = b3MakeOffsetBoxHull(50.0f, 8.0f, 1.0f, offset);
                    b3CreateHullShape(groundId, shapeDef2, box.@base);
                }
            }
            {
                B3HullData rockHull = b3CreateRock(1.5f);

                int count = BENCHMARK_DEBUG != 0 ? 2 : 24;
                float height = 24.0f;
                B3BodyDef bodyDef3 = b3DefaultBodyDef();
                bodyDef3.type = B3BodyType.b3_dynamicBody;
                B3ShapeDef shapeDef3 = b3DefaultShapeDef();
                for (int Y = 0; Y < count; ++Y)
                {
                    for (int X = 0; X <= 20; ++X)
                    {
                        for (int Z = 0; Z <= 20; ++Z)
                        {
                            bodyDef3.position.X = -40.0f + 4.0f * X;
                            bodyDef3.position.Y = 4.0f * Y + height + 1.0f;
                            bodyDef3.position.Z = -40.0f + 4.0f * Z;
                            B3BodyId bodyId = b3CreateBody(worldId, bodyDef3);
                            b3CreateHullShape(bodyId, shapeDef3, rockHull);
                        }
                    }
                }

                b3DestroyHull(rockHull);
            }

            g_junkyardData.radius = 35.0f;
            float mHeight = 24.0f;

            B3HullData hull = b3CreateCylinder(mHeight, 4.0f, 0.0f, 16);
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_kinematicBody;
            bodyDef.position = new Vector3(g_junkyardData.radius, 0.0f, 0.0f);
            g_junkyardData.pusherId = b3CreateBody(worldId, bodyDef);
            g_junkyardData.degrees = 0.0f;
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(g_junkyardData.pusherId, shapeDef, hull);
            b3DestroyHull(hull);
        }

        public static void GetJunkyardCapacity(ref B3Capacity capacity)
        {
            capacity.staticShapeCount = 16;
            capacity.dynamicShapeCount = 20 * 20 * 2 + 1;
            capacity.staticBodyCount = 16;
            capacity.dynamicBodyCount = 20 * 20 * 2 + 1;
        }

        public static void StepJunkyard(B3WorldId worldId, int stepCount)
        {

            float timeStep = 1.0f / 60.0f;
            float omega = -6.0f;
            g_junkyardData.degrees += omega * timeStep;
            B3CosSin cs = b3ComputeCosSin(g_junkyardData.degrees * B3_PI / 180.0f);
            float r = g_junkyardData.radius;
            B3Pos targetPos = new Vector3(r * cs.cosine, 0.0f, r * cs.sine);
            B3WorldTransform target = new B3WorldTransform { p = targetPos, q = b3Quat_identity };
            b3Body_SetTargetTransform(g_junkyardData.pusherId, target, timeStep, false);
        }

        public static void GetConvexPileCapacity(ref B3Capacity capacity)
        {
        }

        public static void CreateConvexPile(B3WorldId worldId)
        {
            {
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                bodyDef2.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef2);

                B3BoxHull box = b3MakeBoxHull(250.0f, 1.0f, 250.0f);
                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                g_groundShapeId = b3CreateHullShape(groundId, shapeDef2, box.@base);
            }

            int countX = 8;
            int countZ = 8;
            int layers = BENCHMARK_DEBUG != 0 ? 10 : 80;
            float amplitude = 2.0f;
            float scatter = 2.0f * amplitude;

            B3HullData convex = b3CreateComplexHull(amplitude);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            // Grid tall enough to collapse into a pile
            for (int layer = 0; layer < layers; ++layer)
            {
                for (int z = 0; z < countZ; ++z)
                {
                    for (int x = 0; x < countX; ++x)
                    {
                        float posX = (x - 0.5f * countX) * scatter;
                        float posZ = (z - 0.5f * countZ) * scatter;
                        float posY = amplitude + 2.0f * amplitude * layer;

                        bodyDef.position = new Vector3(posX, posY, posZ);
                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                        b3CreateHullShape(bodyId, shapeDef, convex);
                    }
                }
            }

            b3DestroyHull(convex);
        }

        /// <summary>
        /// An inward facing cylinder capped on both ends, axis along z. Every triangle is wound so its
        /// normal points at the axis, which is what holds the contents in. The caps do the same job along
        /// the axis that the 2D loop had for free.
        /// </summary>
        public static B3MeshData CreateInwardCylinderMesh(float radius, float halfDepth, float yCenter, int segmentCount)
        {
            int vertexCount = 2 * segmentCount + 2;
            int triangleCount = 4 * segmentCount;

            Vector3[] vertices = b3Alloc<Vector3>(vertexCount);
            int[] indices = b3Alloc<int>(3 * triangleCount);

            for (int i = 0; i < segmentCount; ++i)
            {
                float angle = 2.0f * B3_PI * i / segmentCount;
                B3CosSin cs = b3ComputeCosSin(angle);
                float x = radius * cs.cosine;
                float y = radius * cs.sine + yCenter;
                vertices[2 * i + 0] = new Vector3(x, y, -halfDepth);
                vertices[2 * i + 1] = new Vector3(x, y, halfDepth);
            }

            int centerNegative = 2 * segmentCount;
            int centerPositive = 2 * segmentCount + 1;
            vertices[centerNegative] = new Vector3(0.0f, yCenter, -halfDepth);
            vertices[centerPositive] = new Vector3(0.0f, yCenter, halfDepth);

            int index = 0;
            for (int i = 0; i < segmentCount; ++i)
            {
                int j = (i + 1) % segmentCount;

                // Wall, normal towards the axis
                indices[index++] = 2 * i + 0;
                indices[index++] = 2 * i + 1;
                indices[index++] = 2 * j + 1;

                indices[index++] = 2 * i + 0;
                indices[index++] = 2 * j + 1;
                indices[index++] = 2 * j + 0;

                // Near cap, normal towards positive z
                indices[index++] = centerNegative;
                indices[index++] = 2 * i + 0;
                indices[index++] = 2 * j + 0;

                // Far cap, normal towards negative z
                indices[index++] = centerPositive;
                indices[index++] = 2 * j + 1;
                indices[index++] = 2 * i + 1;
            }

            B3_ASSERT(index == 3 * triangleCount);

            B3MeshDef meshDef = default;
            meshDef.vertices = vertices;
            meshDef.vertexCount = vertexCount;
            meshDef.indices = indices;
            meshDef.triangleCount = triangleCount;
            meshDef.identifyEdges = true;

            B3MeshData meshData = b3CreateMesh(meshDef, default, 0);

            b3Free(vertices);
            b3Free(indices);

            return meshData;
        }

        public static void GetSpinnerCapacity(ref B3Capacity capacity)
        {
            capacity.staticShapeCount = 4;
            capacity.staticBodyCount = 4;
            capacity.dynamicShapeCount = 2000;
            capacity.dynamicBodyCount = 2000;
            capacity.contactCount = 20000;
        }

        /// <summary>
        /// A paddle on a motor churning a pile of small shapes inside a closed cylinder. The cylinder axis
        /// is z so the cross section matches the 2D benchmark and the hinge, which turns about the local
        /// frame z axis, lines up with it. The paddle circle is internally tangent to the cylinder at the
        /// bottom, so the tip scrapes the floor.
        /// </summary>
        public static void CreateSpinner(B3WorldId worldId)
        {
            g_spinnerData = new SpinnerData();

            float radius = 12.0f;
            float halfDepth = 1.0f;
            float yCenter = radius;

            B3BodyId groundId = default;
            {
                B3BodyDef bodyDef2 = b3DefaultBodyDef();
                groundId = b3CreateBody(worldId, bodyDef2);

                g_spinnerData.cylinderMesh = CreateInwardCylinderMesh(radius, halfDepth, yCenter, SPINNER_SEGMENT_COUNT);

                B3ShapeDef shapeDef2 = b3DefaultShapeDef();
                shapeDef2.baseMaterial.friction = 0.1f;
                b3CreateMeshShape(groundId, shapeDef2, g_spinnerData.cylinderMesh, b3Vec3_one);
            }

            {
                float halfLength = 0.5f * radius;

                B3BodyDef bodyDef3 = b3DefaultBodyDef();
                bodyDef3.type = B3BodyType.b3_dynamicBody;
                bodyDef3.position = new Vector3(0.0f, yCenter - halfLength, 0.0f);
                bodyDef3.enableSleep = false;

                B3BodyId spinnerId = b3CreateBody(worldId, bodyDef3);

                B3BoxHull paddle = b3MakeBoxHull(0.3f, halfLength + 0.1f, halfDepth + 0.1f);
                B3ShapeDef shapeDef3 = b3DefaultShapeDef();
                shapeDef3.baseMaterial.friction = 0.0f;
                b3CreateHullShape(spinnerId, shapeDef3, paddle.@base);

                B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
                jointDef.@base.bodyIdA = groundId;
                jointDef.@base.bodyIdB = spinnerId;
                jointDef.@base.localFrameA.p = new Vector3(0.0f, yCenter - halfLength, 0.0f);
                jointDef.enableMotor = true;
                jointDef.motorSpeed = 8.0f;
                jointDef.maxMotorTorque = float.MaxValue;

                g_spinnerData.spinnerId = b3CreateRevoluteJoint(worldId, jointDef);
            }

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.2f };

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.baseMaterial.friction = 0.1f;
            shapeDef.baseMaterial.restitution = 0.1f;
            shapeDef.density = 0.25f;

            int bodyCount = BENCHMARK_DEBUG != 0 ? 500 : 1500;

            // The grid starts low where the cylinder is narrow, so the span has to fit the chord there
            float spacing = 0.55f;
            float yStart = 2.0f;
            float chordHalfWidth = MathF.Sqrt(radius * radius - (yCenter - yStart) * (yCenter - yStart));
            float xLimit = chordHalfWidth - 2.0f * spacing;
            float zLimit = halfDepth - 2.0f * sphere.radius;

            float x = -xLimit;
            float y = yStart;
            float z = -zLimit;

            for (int i = 0; i < bodyCount; ++i)
            {
                bodyDef.position = new Vector3(x, y, z);
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

                z += spacing;

                if (z > zLimit)
                {
                    z = -zLimit;
                    x += spacing;

                    if (x > xLimit)
                    {
                        x = -xLimit;
                        y += spacing;
                    }
                }
            }
        }

        public static void DestroySpinner()
        {
            if (g_spinnerData.cylinderMesh != null)
            {
                b3DestroyMesh(g_spinnerData.cylinderMesh);
                g_spinnerData.cylinderMesh = null;
            }
        }

        /// <summary>
        /// The motor is unbounded, so a healthy run holds the commanded speed and the angle advances
        /// steadily. A stalling solver shows up here before it shows up in the step time.
        /// </summary>
        public static float GetSpinnerAngle()
        {
            if (b3Joint_IsValid(g_spinnerData.spinnerId) == false)
            {
                return 0.0f;
            }

            return b3RevoluteJoint_GetAngle(g_spinnerData.spinnerId);
        }

        /// <summary>
        /// Reports two bodies that are certain to share a touching contact, so the filter joint below
        /// always lands inside one island.
        /// </summary>
        public static void CreateSleepPyramid(B3WorldId worldId, int baseCount, float extent, float centerX, ref B3BodyId bodyIdA,
            ref B3BodyId bodyIdB)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.sleepThreshold = 1.0f;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(extent, extent, extent);

            for (int i = 0; i < baseCount; ++i)
            {
                float y = (2.0f * i + 1.0f) * extent;

                for (int j = i; j < baseCount; ++j)
                {
                    float x = (i + 1.0f) * extent + 2.0f * (j - i) * extent + centerX;
                    bodyDef.position = new Vector3(x, y, 0.0f);

                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                    b3CreateHullShape(bodyId, shapeDef, box.@base);

                    if (i == 0 && j == 0)
                    {
                        bodyIdA = bodyId;
                    }
                    else if (i == 1 && j == 1)
                    {
                        // Rests on the base body above, so the pair always has a touching contact
                        bodyIdB = bodyId;
                    }
                }
            }
        }

        public static void GetSleepCapacity(ref B3Capacity capacity)
        {
            capacity.staticShapeCount = 4;
            capacity.staticBodyCount = 4;
            capacity.dynamicShapeCount = 2200;
            capacity.dynamicBodyCount = 2200;
            capacity.contactCount = 12000;
        }

        /// <summary>
        /// Stress tests waking and sleeping. Each pyramid settles into its own island and the step below
        /// wakes one of them again, so the island splitter never gets to rest.
        /// </summary>
        public static void CreateSleep(B3WorldId worldId)
        {
            g_sleepData = new SleepData();

            int baseCount = BENCHMARK_DEBUG != 0 ? 8 : 20;
            float extent = 0.5f;

            float baseWidth = 2.0f * extent * baseCount;
            float pitch = baseWidth + 8.0f * extent;
            float span = pitch * (SLEEP_PYRAMID_COUNT - 1);

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                B3BoxHull box = b3MakeBoxHull(0.5f * span + baseWidth, 1.0f, 4.0f);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                g_groundShapeId = b3CreateHullShape(groundId, shapeDef, box.@base);
            }

            for (int i = 0; i < SLEEP_PYRAMID_COUNT; ++i)
            {
                float centerX = -0.5f * span + i * pitch - 0.5f * baseWidth;
                CreateSleepPyramid(worldId, baseCount, extent, centerX, ref g_sleepData.bodyIdA[i], ref g_sleepData.bodyIdB[i]);
            }
        }

        public static void StepSleep(B3WorldId worldId, int stepCount)
        {

            for (int i = 0; i < SLEEP_PYRAMID_COUNT; ++i)
            {
                if (b3Body_IsAwake(g_sleepData.bodyIdA[i]) == false)
                {
                    // Creating and destroying a joint engages the island splitter
                    B3FilterJointDef jointDef = b3DefaultFilterJointDef();
                    jointDef.@base.bodyIdA = g_sleepData.bodyIdA[i];
                    jointDef.@base.bodyIdB = g_sleepData.bodyIdB[i];
                    B3JointId jointId = b3CreateFilterJoint(worldId, jointDef);

                    // This wakes the island
                    b3DestroyJoint(jointId, true);

                    // Only one per step
                    break;
                }
            }
        }

        public static void GetVillageCapacity(ref B3Capacity capacity)
        {
            int bodyCount = VILLAGE_BODY_GRID * VILLAGE_BODY_GRID;
            capacity.staticShapeCount = 1;
            capacity.staticBodyCount = 1;
            capacity.dynamicShapeCount = bodyCount;
            capacity.dynamicBodyCount = bodyCount;
            capacity.contactCount = 4 * bodyCount;
        }

        public static void CreateVillage(B3WorldId worldId)
        {
            g_villageData.CopyFrom(new VillageData());
            g_randomSeed = 2718281828;

            int gridCount = VILLAGE_GRID;
            float tileWidth = VILLAGE_TILE_WIDTH;
            float halfSpan = 0.5f * tileWidth * gridCount;
            g_villageData.halfSpan = halfSpan;

            {
                int tileCount = gridCount * gridCount;
                int propCapacity = tileCount / 8 + 1;

                B3CompoundHullDef[] hulls = b3Alloc<B3CompoundHullDef>(tileCount);
                B3CompoundMeshDef[] meshes = b3Alloc<B3CompoundMeshDef>(tileCount);
                B3CompoundCapsuleDef[] capsules = b3Alloc<B3CompoundCapsuleDef>(propCapacity);
                B3CompoundSphereDef[] spheres = b3Alloc<B3CompoundSphereDef>(propCapacity);

                B3SurfaceMaterial material = b3DefaultSurfaceMaterial();
                B3BoxHull tile = b3MakeBoxHull(0.5f * tileWidth, 0.5f, 0.5f * tileWidth);

                // A wave patch replaces a sparse set of tiles so the compound carries mesh children
                B3MeshData wave = b3CreateWaveMesh(8, 8, tileWidth / 8.0f, 0.25f, 0.25f, 0.25f);

                int hullCount = 0;
                int meshCount = 0;
                int capsuleCount = 0;
                int sphereCount = 0;

                for (int i = 0; i < gridCount; ++i)
                {
                    float x = -halfSpan + (i + 0.5f) * tileWidth;

                    for (int j = 0; j < gridCount; ++j)
                    {
                        float z = -halfSpan + (j + 0.5f) * tileWidth;

                        if (i % 16 == 8 && j % 16 == 8)
                        {
                            meshes[meshCount] = new B3CompoundMeshDef
                            {
                                meshData = wave,
                                transform = new B3Transform { p = new Vector3(x, 0.0f, z), q = b3Quat_identity },
                                scale = b3Vec3_one,
                                materials = new[] { material },
                                materialCount = 1,
                            };
                            meshCount += 1;
                            continue;
                        }

                        hulls[hullCount] = new B3CompoundHullDef
                        {
                            hull = tile.@base,
                            transform = new B3Transform { p = new Vector3(x, -0.5f, z), q = b3Quat_identity },
                            material = material,
                        };
                        hullCount += 1;

                        int tileIndex = i * gridCount + j;
                        if (tileIndex % 8 != 0)
                        {
                            continue;
                        }

                        if (((tileIndex / 8) & 1) != 0)
                        {
                            float radius = 0.25f;
                            capsules[capsuleCount] = new B3CompoundCapsuleDef
                            {
                                capsule = new B3Capsule
                                {
                                    center1 = new Vector3(x - 1.0f, radius, z),
                                    center2 = new Vector3(x + 1.0f, radius, z),
                                    radius = radius,
                                },
                                material = material,
                            };
                            capsuleCount += 1;
                        }
                        else
                        {
                            float radius = 0.5f;
                            spheres[sphereCount] = new B3CompoundSphereDef
                            {
                                sphere = new B3Sphere { center = new Vector3(x, radius, z), radius = radius },
                                material = material,
                            };
                            sphereCount += 1;
                        }
                    }
                }

                B3CompoundDef def = new B3CompoundDef
                {
                    capsules = capsules,
                    capsuleCount = capsuleCount,
                    hulls = hulls,
                    hullCount = hullCount,
                    meshes = meshes,
                    meshCount = meshCount,
                    spheres = spheres,
                    sphereCount = sphereCount,
                };

                g_villageData.compound = b3CreateCompound(def);

                // The compound clones its inputs
                b3DestroyMesh(wave);
                b3Free(hulls);
                b3Free(meshes);
                b3Free(capsules);
                b3Free(spheres);

                // Rotated so broad-phase lookups transform into the compound frame
                g_villageData.rotation = b3MakeQuatFromAxisAngle(new Vector3(0.0f, 1.0f, 0.0f), -1.15f * B3_PI);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.rotation = g_villageData.rotation;
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                B3ShapeDef shapeDef = b3DefaultShapeDef();
                b3CreateBakedCompoundShape(groundId, ref shapeDef, g_villageData.compound);
            }

            {
                B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.3f };
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(-0.3f, 0.0f, 0.0f),
                    center2 = new Vector3(0.3f, 0.0f, 0.0f),
                    radius = 0.2f,
                };
                B3BoxHull box = b3MakeCubeHull(0.3f);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                B3ShapeDef shapeDef = b3DefaultShapeDef();

                int bodyGrid = VILLAGE_BODY_GRID;
                float spacing = 1.6f;
                float offset = 0.5f * spacing * (1 - bodyGrid);

                for (int i = 0; i < bodyGrid; ++i)
                {
                    for (int j = 0; j < bodyGrid; ++j)
                    {
                        int index = i * bodyGrid + j;

                        bodyDef.position = new Vector3(offset + spacing * i, RandomFloatRange(2.0f, 6.0f), offset + spacing * j);
                        bodyDef.linearVelocity = b3Vec3_zero;
                        bodyDef.angularVelocity = RandomVec3Uniform(-2.0f, 2.0f);

                        // Fast enough to need continuous collision against the compound
                        if (index % 20 == 0)
                        {
                            bodyDef.position.Y = 20.0f;
                            bodyDef.linearVelocity = new Vector3(0.0f, -80.0f, 0.0f);
                        }

                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                        switch (index % 3)
                        {
                            case 0:
                                b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
                                break;

                            case 1:
                                b3CreateCapsuleShape(bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
                                break;

                            default:
                                b3CreateHullShape(bodyId, shapeDef, box.@base);
                                break;
                        }
                    }
                }
            }
        }

        public static float VillageCastCallback(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong userMaterialId,
            int triangleIndex, int childIndex, object context)
        {

            // Clipping makes each report closer than the last, so the final one is the closest
            VillageCast cast = (VillageCast)context;
            cast.point = point;
            cast.normal = normal;
            cast.fraction = fraction;
            cast.hit = true;
            return fraction;
        }

        /// <summary>
        /// A curtain of tilted sphere casts, one per meter, sweeps across the compound once per run.
        /// </summary>
        public static void StepVillage(B3WorldId worldId, int stepIndex)
        {
            float halfSpan = g_villageData.halfSpan;
            float t = (float)(stepIndex % VILLAGE_STEP_COUNT) / (VILLAGE_STEP_COUNT - 1);
            float x = -halfSpan + 2.0f * halfSpan * t;

            B3CosSin tilt = b3ComputeCosSin((20.0f / 180.0f) * B3_PI);
            Vector3 localTranslation = new Vector3(VILLAGE_CAST_LENGTH * tilt.sine, -VILLAGE_CAST_LENGTH * tilt.cosine, 0.0f);

            // The curtain is laid out in the compound frame
            B3Quat q = g_villageData.rotation;
            Vector3 translation = b3RotateVector(q, localTranslation);

            Vector3 point = b3Vec3_zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, VILLAGE_CAST_RADIUS);
            B3QueryFilter filter = b3DefaultQueryFilter();

            int castCount = (int)(2.0f * halfSpan) + 1;
            B3_ASSERT(castCount <= VILLAGE_MAX_CASTS);

            for (int i = 0; i < castCount; ++i)
            {
                Vector3 localOrigin = new Vector3(x, VILLAGE_CAST_HEIGHT, -halfSpan + i);

                VillageCast cast = g_villageData.casts[i];
                cast.CopyFrom(new VillageCast());
                cast.origin = b3ToPos(b3RotateVector(q, localOrigin));
                cast.fraction = 1.0f;

                b3World_CastShape(worldId, cast.origin, proxy, translation, filter, VillageCastCallback, cast);
            }

            g_villageData.castTranslation = translation;
            g_villageData.castCount = castCount;
        }

        public static VillageCurtain GetVillageCurtain()
        {
            return new VillageCurtain
            {
                casts = g_villageData.casts,
                castCount = g_villageData.castCount,
                translation = g_villageData.castTranslation,
                radius = VILLAGE_CAST_RADIUS,
            };
        }

        public static void DestroyVillage()
        {
            b3DestroyCompound(g_villageData.compound);
            g_villageData.CopyFrom(new VillageData());
        }
    }
}
