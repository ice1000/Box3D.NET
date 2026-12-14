// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Simds;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Determinism;
using static Box3D.NET.Shared.Stability;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class DeterminismTest
    {
        public const int RAGDOLL_SLEEP_STEP = 306;
        public const uint RAGDOLL_HASH = 0xACFD7F3Bu;
        public const int WAVE_PILE_SLEEP_STEP = 300;
        public const int WAVE_PILE_HASH = 0x3155DA54;
        public const int QUERY_SPAWN_SLEEP_STEP = 242;
        public const uint QUERY_SPAWN_HASH = 0xF3AD9BA6u;
        public const int QUERY_SPAWN_HIT_COUNT = 59;
        public const uint QUERY_SPAWN_QUERY_HASH = 0xE3271F3Du;
        public const int MESH_DROP_SLEEP_STEP = 221;
        public const uint MESH_DROP_HASH = 0xD1421FCFu;

        /// <summary>
        /// Every worker count has to reproduce the first run exactly. Scenarios without queries leave
        /// the query fields zero in both the reference and the result.
        /// </summary>
        public static int EnsureRepeatable(ref DeterminismResult reference, DeterminismResult result)
        {
            if (reference.seeded == false)
            {
                result.seeded = true;
                reference = result;
                return 0;
            }

            Assert.That(result.sleepStep == reference.sleepStep);
            Assert.That(result.hash == reference.hash);
            Assert.That(result.queryHitCount == reference.queryHitCount);
            Assert.That(result.queryHash == reference.queryHash);

            return 0;
        }

        public static int SingleMultithreadingTest(int workerCount, ref DeterminismResult reference)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;

            B3WorldId worldId = b3CreateWorld(worldDef);

            FallingRagdollData data = CreateFallingRagdolls(worldId);

            float timeStep = 1.0f / 60.0f;

            int stepLimit = 500;
            for (int i = 0; i < stepLimit; ++i)
            {
                int subStepCount = 4;
                b3World_Step(worldId, timeStep, subStepCount);

                bool done = UpdateFallingRagdolls(worldId, data);
                if (done)
                {
                    break;
                }
            }

            b3DestroyWorld(worldId);

            if (data.sleepStep != RAGDOLL_SLEEP_STEP || data.hash != RAGDOLL_HASH)
            {
                Console.WriteLine($"  workers={workerCount} sleepStep={data.sleepStep} hash=0x{data.hash:X8}");
            }

            Assert.That(data.sleepStep == 306);
            Assert.That(data.hash == 0xACFD7F3Bu);
            Assert.That(EnsureRepeatable(ref reference, new DeterminismResult { sleepStep = data.sleepStep, hash = data.hash }) == 0);

            DestroyFallingRagdolls(data);

            return 0;
        }

        /// <summary>
        /// Test multithreaded determinism.
        /// </summary>
        [Test]
        public static void MultithreadingTest()
        {
            DeterminismResult reference = default;
            for (int workerCount = 1; workerCount < 6; ++workerCount)
            {
                int result = SingleMultithreadingTest(workerCount, ref reference);
                Assert.That(result == 0);
            }
        }

        /// <summary>
        /// Test cross platform determinism.
        /// </summary>
        [Test]
        public static void CrossPlatformTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            FallingRagdollData data = CreateFallingRagdolls(worldId);

            float timeStep = 1.0f / 60.0f;

            bool done = false;
            while (done == false)
            {
                int subStepCount = 4;
                b3World_Step(worldId, timeStep, subStepCount);

                done = UpdateFallingRagdolls(worldId, data);
            }

            if (data.sleepStep != RAGDOLL_SLEEP_STEP || data.hash != RAGDOLL_HASH)
            {
                Console.WriteLine($"  cross-platform sleepStep={data.sleepStep} hash=0x{data.hash:X8}");
            }

            Assert.That(data.sleepStep == 306);
            Assert.That(data.hash == 0xACFD7F3Bu);

            DestroyFallingRagdolls(data);

            b3DestroyWorld(worldId);
        }

        public static int SingleWavePileTest(int workerCount, ref DeterminismResult reference)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;

            B3WorldId worldId = b3CreateWorld(worldDef);

            WavePileData data = CreateWavePile(worldId);

            float timeStep = 1.0f / 60.0f;

            // Rolling resistance must put the pile to sleep within 500 steps
            bool done = false;
            for (int i = 0; i < 500 && done == false; ++i)
            {
                int subStepCount = 4;
                b3World_Step(worldId, timeStep, subStepCount);

                done = UpdateWavePile(worldId, data);
            }

            b3DestroyWorld(worldId);

            if (data.sleepStep != WAVE_PILE_SLEEP_STEP || data.hash != WAVE_PILE_HASH)
            {
                Console.WriteLine($"  wave pile workers={workerCount} sleepStep={data.sleepStep} hash=0x{data.hash:X8}");
            }

            Assert.That(done == true);
            Assert.That(data.sleepStep == 300);
            Assert.That(data.hash == 0x3155DA54);
            Assert.That(EnsureRepeatable(ref reference, new DeterminismResult { sleepStep = data.sleepStep, hash = data.hash }) == 0);

            DestroyWavePile(data);

            return 0;
        }

        /// <summary>
        /// Test multithreaded determinism of a mixed convex pile on a wave height field.
        /// </summary>
        [Test]
        public static void WavePileTest()
        {
            DeterminismResult reference = default;
            for (int workerCount = 1; workerCount <= 4; ++workerCount)
            {
                int result = SingleWavePileTest(workerCount, ref reference);
                Assert.That(result == 0);
            }
        }

        public static int SingleQuerySpawnTest(int workerCount, ref DeterminismResult reference)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;

            B3WorldId worldId = b3CreateWorld(worldDef);

            QuerySpawnData data = CreateQuerySpawn(worldId);

            float timeStep = 1.0f / 60.0f;

            bool done = false;
            for (int i = 0; i < 1000 && done == false; ++i)
            {
                int subStepCount = 4;
                b3World_Step(worldId, timeStep, subStepCount);

                done = UpdateQuerySpawn(worldId, data);
            }

            b3DestroyWorld(worldId);

            if (data.sleepStep != QUERY_SPAWN_SLEEP_STEP || data.hash != QUERY_SPAWN_HASH || data.queryHitCount != QUERY_SPAWN_HIT_COUNT || data.queryHash != QUERY_SPAWN_QUERY_HASH)
            {
                Console.WriteLine($"  query spawn workers={workerCount} sleepStep={data.sleepStep} hash=0x{data.hash:X8} hits={data.queryHitCount} queryHash=0x{data.queryHash:X8}");
            }

            Assert.That(done == true);
            Assert.That(data.spawnCount == QUERY_SPAWN_COUNT);
            Assert.That(data.sleepStep == 242);
            Assert.That(data.hash == 0xF3AD9BA6u);
            Assert.That(data.queryHitCount == 59);
            Assert.That(data.queryHash == 0xE3271F3Du);
            do
            {
                if ((EnsureRepeatable(ref reference, new DeterminismResult
                {
                    sleepStep = data.sleepStep,
                    hash = data.hash,
                    queryHitCount = data.queryHitCount,
                    queryHash = data.queryHash,
                }) == 0) == false)
                {
                    Console.WriteLine("condition false: EnsureRepeatable( reference, (DeterminismResult){ .sleepStep = data.sleepStep, .hash = data.hash, .queryHitCount = data.queryHitCount, .queryHash = data.queryHash } ) == 0");
                    return 1;
                }
            }
            while (false);

            DestroyQuerySpawn(data);

            return 0;
        }

        /// <summary>
        /// Test determinism of world queries by feeding their results back into the simulation.
        /// </summary>
        [Test]
        public static void QuerySpawnTest()
        {
            DeterminismResult reference = default;
            for (int workerCount = 1; workerCount <= 4; ++workerCount)
            {
                int result = SingleQuerySpawnTest(workerCount, ref reference);
                Assert.That(result == 0);
            }
        }

        public static int SingleMeshDropTest(int workerCount, ref DeterminismResult reference)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;

            B3WorldId worldId = b3CreateWorld(worldDef);

            MeshDropData data = CreateMeshDrop(worldId, b3Pos_zero);

            float timeStep = 1.0f / 60.0f;

            bool done = false;
            for (int i = 0; i < 400 && done == false; ++i)
            {
                int subStepCount = 4;
                b3World_Step(worldId, timeStep, subStepCount);

                done = UpdateMeshDrop(worldId, data);
            }

            b3DestroyWorld(worldId);

            if (data.sleepStep != MESH_DROP_SLEEP_STEP || data.hash != MESH_DROP_HASH)
            {
                Console.WriteLine($"  mesh drop workers={workerCount} sleepStep={data.sleepStep} hash=0x{data.hash:X8}");
            }

            Assert.That(done == true);
            Assert.That(data.sleepStep == 221);
            Assert.That(data.hash == 0xD1421FCFu);
            Assert.That(EnsureRepeatable(ref reference, new DeterminismResult { sleepStep = data.sleepStep, hash = data.hash }) == 0);

            DestroyMeshDrop(data);

            return 0;
        }

        /// <summary>
        /// Test continuous collision determinism. Thin fast boxes need CCD against the wave mesh.
        /// The scene is large, so only the single threaded and widest schedules run.
        /// </summary>
        [Test]
        public static void MeshDropTest()
        {
            DeterminismResult reference = default;
            Span<int> workerCounts = [1, 4];
            for (int i = 0; i < 2; ++i)
            {
                int result = SingleMeshDropTest(workerCounts[i], ref reference);
                Assert.That(result == 0);
            }
        }

        public static uint HashFloats(uint hash, ReadOnlySpan<float> values, int count)
        {
            return b3Hash(hash, MemoryMarshal.AsBytes(values.Slice(0, count)), count * sizeof(float));
        }

        /// <summary>
        /// Rolling resistance is mixed per contact and the manifolds have one, two, and four points, so a width 8
        /// constraint can mix lanes that width 4 keeps in separate constraints. The hash covers the stored contact
        /// impulses bitwise, including the sign of zero, because those survive into warm starting and contact data.
        /// </summary>
        public static int SingleRollingMixTest(int workerCount, ref DeterminismResult reference)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, groundDef);
            B3BoxHull groundBox = b3MakeBoxHull(40.0f, 1.0f, 40.0f);
            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

            const int rowCount = 8;
            const int columnCount = 8;
            const int bodyCount = 64;

            B3FixedArray64<B3BodyId> bodyIds = default;
            B3BoxHull box = b3MakeBoxHull(0.4f, 0.4f, 0.4f);
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.4f };
            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(-0.3f, 0.0f, 0.0f),
                center2 = new Vector3(0.3f, 0.0f, 0.0f),
                radius = 0.25f,
            };

            uint seed = 271828u;
            for (int i = 0; i < bodyCount; ++i)
            {
                int row = i / columnCount;
                int column = i % columnCount;

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(2.0f * column - 7.0f, 1.45f, 2.0f * row - 7.0f);
                bodyIds[i] = b3CreateBody(worldId, bodyDef);

                seed = seed * 1664525u + 1013904223u;
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 1.0f;
                shapeDef.baseMaterial.rollingResistance = (seed >> 28) < 5 ? 0.2f : 0.0f;

                switch (i % 3)
                {
                    case 0:
                        b3CreateSphereShape(bodyIds[i], shapeDef, new Span<B3Sphere>(ref sphere));
                        break;

                    case 1:
                        b3CreateCapsuleShape(bodyIds[i], shapeDef, new Span<B3Capsule>(ref capsule));
                        break;

                    default:
                        b3CreateHullShape(bodyIds[i], shapeDef, box.@base);
                        break;
                }

                float sign = (i & 1) != 0 ? -1.0f : 1.0f;
                b3Body_SetLinearVelocity(bodyIds[i], new Vector3(-0.0f, -0.5f, sign * 0.5f));
                b3Body_SetAngularVelocity(bodyIds[i], new Vector3(sign * 3.0f, -0.0f, -2.0f * sign));
            }

            uint hash = B3_HASH_INIT;
            int stepCount = 120;
            for (int step = 0; step < stepCount; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                for (int i = 0; i < bodyCount; ++i)
                {
                    B3WorldTransform xf = b3Body_GetTransform(bodyIds[i]);
                    hash = b3HashValue(hash, in xf);

                    B3FixedArray4<B3ContactData> contactData = default;
                    int contactCount = b3Body_GetContactData(bodyIds[i], contactData, (int)((ulong)(4 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
                    for (int c = 0; c < contactCount; ++c)
                    {
                        for (int m = 0; m < contactData[c].manifoldCount; ++m)
                        {
                            ref readonly B3Manifold manifold = ref contactData[c].manifolds[m];
                            hash = HashFloats(hash, b3FloatSpan(in manifold.rollingImpulse.X), 3);
                            hash = HashFloats(hash, b3FloatSpan(in manifold.frictionImpulse.X), 3);
                            hash = HashFloats(hash, [manifold.twistImpulse], 1);

                            for (int p = 0; p < manifold.pointCount; ++p)
                            {
                                hash = HashFloats(hash, [manifold.points[p].normalImpulse], 1);
                                hash = HashFloats(hash, [manifold.points[p].totalNormalImpulse], 1);
                            }
                        }
                    }
                }
            }

            b3DestroyWorld(worldId);

            Assert.That(EnsureRepeatable(ref reference, new DeterminismResult { sleepStep = stepCount, hash = hash }) == 0);
            return 0;
        }

        /// <summary>
        /// Mesh contacts are grouped across lanes by manifold count and padded to the largest count in the group. Width 8 groups
        /// differ from width 4 groups, so mixing large and small shapes on a fine mesh gives each body a width dependent number
        /// of padded manifolds. The hash covers velocities and impulses bitwise to catch a padded manifold flipping a signed zero.
        /// </summary>
        public static int SingleMeshMixTest(int workerCount, ref DeterminismResult reference)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3MeshData mesh = b3CreateWaveMesh(40, 40, 0.5f, 0.3f, 0.2f, 0.3f);
            {
                B3BodyDef groundDef = b3DefaultBodyDef();
                groundDef.position = new Vector3(-10.0f, 0.0f, -10.0f);
                B3BodyId groundId = b3CreateBody(worldId, groundDef);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                b3CreateMeshShape(groundId, shapeDef, mesh, b3Vec3_one);
            }

            const int rowCount = 8;
            const int columnCount = 8;
            const int bodyCount = 64;

            B3FixedArray64<B3BodyId> bodyIds = default;
            B3BoxHull smallBox = b3MakeBoxHull(0.2f, 0.2f, 0.2f);
            B3BoxHull largeBox = b3MakeBoxHull(0.9f, 0.3f, 0.9f);
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.3f };
            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(-0.5f, 0.0f, 0.0f),
                center2 = new Vector3(0.5f, 0.0f, 0.0f),
                radius = 0.2f,
            };

            uint seed = 314159u;
            for (int i = 0; i < bodyCount; ++i)
            {
                int row = i / columnCount;
                int column = i % columnCount;

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(2.2f * column - 7.7f, 1.2f, 2.2f * row - 7.7f);
                bodyIds[i] = b3CreateBody(worldId, bodyDef);

                seed = seed * 1664525u + 1013904223u;
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 1.0f;
                shapeDef.baseMaterial.rollingResistance = (seed >> 28) < 5 ? 0.2f : 0.0f;

                switch ((seed >> 24) & 3)
                {
                    case 0:
                        b3CreateHullShape(bodyIds[i], shapeDef, largeBox.@base);
                        break;

                    case 1:
                        b3CreateHullShape(bodyIds[i], shapeDef, smallBox.@base);
                        break;

                    case 2:
                        b3CreateSphereShape(bodyIds[i], shapeDef, new Span<B3Sphere>(ref sphere));
                        break;

                    default:
                        b3CreateCapsuleShape(bodyIds[i], shapeDef, new Span<B3Capsule>(ref capsule));
                        break;
                }

                float sign = (i & 1) != 0 ? -1.0f : 1.0f;
                b3Body_SetLinearVelocity(bodyIds[i], new Vector3(-0.0f, -0.5f, -0.0f));
                b3Body_SetAngularVelocity(bodyIds[i], new Vector3(-0.0f, sign * 0.5f, -0.0f));
            }

            uint hash = B3_HASH_INIT;
            int stepCount = 180;
            for (int step = 0; step < stepCount; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                for (int i = 0; i < bodyCount; ++i)
                {
                    B3WorldTransform xf = b3Body_GetTransform(bodyIds[i]);
                    hash = b3HashValue(hash, in xf);

                    Vector3 v = b3Body_GetLinearVelocity(bodyIds[i]);
                    Vector3 w = b3Body_GetAngularVelocity(bodyIds[i]);
                    hash = HashFloats(hash, b3FloatSpan(in v.X), 3);
                    hash = HashFloats(hash, b3FloatSpan(in w.X), 3);

                    B3FixedArray8<B3ContactData> contactData = default;
                    int contactCount = b3Body_GetContactData(bodyIds[i], contactData, (int)((ulong)(8 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
                    for (int c = 0; c < contactCount; ++c)
                    {
                        for (int m = 0; m < contactData[c].manifoldCount; ++m)
                        {
                            ref readonly B3Manifold manifold = ref contactData[c].manifolds[m];
                            hash = HashFloats(hash, b3FloatSpan(in manifold.rollingImpulse.X), 3);
                            hash = HashFloats(hash, b3FloatSpan(in manifold.frictionImpulse.X), 3);
                            hash = HashFloats(hash, [manifold.twistImpulse], 1);

                            for (int p = 0; p < manifold.pointCount; ++p)
                            {
                                hash = HashFloats(hash, [manifold.points[p].normalImpulse], 1);
                                hash = HashFloats(hash, [manifold.points[p].totalNormalImpulse], 1);
                            }
                        }
                    }
                }
            }

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);

            Assert.That(EnsureRepeatable(ref reference, new DeterminismResult { sleepStep = stepCount, hash = hash }) == 0);
            return 0;
        }

        public static int RunSceneAtWidth(SceneFcn scene, int width, ref DeterminismResult result)
        {
            b3SetSIMDWidth(width);
            int status = scene(1, ref result);
            b3SetSIMDWidth(0);
            return status;
        }

        /// <summary>
        /// Width 4 and the native width must produce bitwise identical simulations.
        /// </summary>
        [Test]
        public static void SIMDWidthTest()
        {
            b3SetSIMDWidth(0);
            int nativeWidth = b3GetSIMDWidth();
            if (nativeWidth == 4)
            {
                Console.WriteLine("  subtest skipped: SIMDWidthTest, native SIMD width is 4");
                return;
            }

            SceneFcn[] scenes = [SingleMultithreadingTest, SingleWavePileTest, SingleQuerySpawnTest, SingleMeshDropTest, SingleRollingMixTest, SingleMeshMixTest];

            for (int i = 0; i < (int)((ulong)IntPtr.Size / (ulong)IntPtr.Size); ++i)
            {
                DeterminismResult narrow = default;
                DeterminismResult wide = default;

                int narrowStatus = RunSceneAtWidth(scenes[i], 4, ref narrow);
                int wideStatus = RunSceneAtWidth(scenes[i], nativeWidth, ref wide);

                Assert.That(narrowStatus == 0);
                Assert.That(wideStatus == 0);
                Assert.That(narrow.seeded && wide.seeded);
                Assert.That(narrow.sleepStep == wide.sleepStep);
                Assert.That(narrow.hash == wide.hash);
                Assert.That(narrow.queryHitCount == wide.queryHitCount);
                Assert.That(narrow.queryHash == wide.queryHash);
            }
        }
    }
}
