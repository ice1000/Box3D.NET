// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Threads;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3WorldHashes;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Determinism;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class StepTest
    {
        public const int MAX_BATCH_TASKS = (B3_MAX_WORKERS + 2);
        public const int POOL_SLOT_CAPACITY = (1 << 18);

        public static int enqueueOnlyCount = 0;

        public static void RunSerialBatch(SerialHost host, B3TaskBatch batch)
        {
            host.maxBatchSize = batch.count > host.maxBatchSize ? batch.count : host.maxBatchSize;

            int deferredCount = 0;
            for (int k = 0; k < batch.count; ++k)
            {
                int i = host.order == TaskOrder.e_forward ? k : batch.count - 1 - k;
                B3Slice<B3Task> task = batch.tasks.Slice(i);
                if (task[0].deferred)
                {
                    deferredCount += 1;
                    host.deferredBatch = host.batchCount;
                    if (host.honorDeferred)
                    {
                        host.heldTask = task;
                        continue;
                    }
                }

                task[0].fcn(task[0].context);
            }

            if (deferredCount == batch.count)
            {
                host.deferredOnlyBatchCount += 1;
            }

            if (batch.joinCount > 0)
            {
                host.joinBatch = host.batchCount;
                if (host.heldTask != null)
                {
                    host.heldTask[0].fcn(host.heldTask[0].context);
                    host.heldTask = null;
                }
            }

            host.batchCount += 1;
        }

        public static int SerialPhasedStep(SerialHost host, B3WorldId worldId, float timeStep, int subStepCount)
        {
            host.batchCount = 0;
            host.taskCount = 0;
            host.deferredBatch = -1;
            host.joinBatch = -1;
            host.heldTask = null;

            B3TaskBatch batch = b3World_BeginStep(worldId, timeStep, subStepCount);
            while (batch.count > 0)
            {
                Assert.That(batch.count <= MAX_BATCH_TASKS);
                Assert.That(batch.joinCount == 0 || batch.joinCount == 1);
                for (int i = 0; i < batch.count; ++i)
                {
                    B3TaskType type = batch.tasks[i].type;
                    Assert.That(0 <= (uint)type && type < B3TaskType.b3_taskTypeCount);
                    Assert.That(batch.tasks[i].deferred == false || type == B3TaskType.b3_taskTreeRebuild);
                }
                host.taskCount += batch.count;
                RunSerialBatch(host, batch);
                batch = b3World_ContinueStep(worldId);
            }

            Assert.That(host.heldTask == null);
            Assert.That(b3World_GetCounters(worldId).taskCount == host.taskCount);
            Assert.That(b3World_GetCounters(worldId).enqueueCount == 0);
            Assert.That(host.deferredBatch == -1 == (host.joinBatch == -1));
            Assert.That(host.deferredBatch < host.joinBatch || host.deferredBatch == -1);
            return 0;
        }

        public static bool PoolRunOne(Pool pool)
        {
            int claimed = b3AtomicLoadInt(ref pool.claimed);
            int published = b3AtomicLoadInt(ref pool.published);
            if (claimed >= published)
            {
                return false;
            }

            if (b3AtomicCompareExchangeInt(ref pool.claimed, claimed, claimed + 1) == false)
            {
                return true;
            }

            PoolSlot slot = pool.slots[claimed];
            slot.fcn(slot.context);
            if (slot.counter != null)
            {
                b3AtomicFetchAddInt(ref slot.counter[0], -1);
            }

            return true;
        }

        public static void PoolThreadMain(object context)
        {
            Pool pool = (Pool)context;
            while (b3AtomicLoadInt(ref pool.quit) == 0)
            {
                if (PoolRunOne(pool) == false)
                {
                    b3Yield();
                }
            }
        }

        public static void PoolPush(Pool pool, b3TaskCallback fcn, object context, B3AtomicInt[] counter)
        {
            int index = b3AtomicLoadInt(ref pool.published);
            B3_ASSERT(index < POOL_SLOT_CAPACITY);
            pool.slots[index] = new PoolSlot { fcn = fcn, context = context, counter = counter };
            b3AtomicStoreInt(ref pool.published, index + 1);
        }

        public static void PoolHelpUntilZero(Pool pool, ref B3AtomicInt counter)
        {
            while (b3AtomicLoadInt(ref counter) > 0)
            {
                if (PoolRunOne(pool) == false)
                {
                    b3Yield();
                }
            }
        }

        public static void CreatePool(Pool pool, int threadCount)
        {
            pool.CopyFrom(new Pool());
            pool.slots = b3Alloc<PoolSlot>(POOL_SLOT_CAPACITY);
            pool.threadCount = threadCount;
            for (int i = 0; i < threadCount; ++i)
            {
                pool.threads[i] = b3CreateThread(PoolThreadMain, pool, "step_test");
            }
        }

        public static void DestroyPool(Pool pool)
        {
            b3AtomicStoreInt(ref pool.quit, 1);
            for (int i = 0; i < pool.threadCount; ++i)
            {
                b3JoinThread(pool.threads[i]);
            }
            b3Free(pool.slots);
        }

        /// <summary>
        /// Pull host on the pool. The rebuild stays in flight across Continue calls until a batch joins it.
        /// </summary>
        public static void PooledPhasedStep(Pool pool, B3WorldId worldId, float timeStep, int subStepCount)
        {
            B3AtomicInt[] batchCounter = new B3AtomicInt[1];
            B3AtomicInt[] treeCounter = new B3AtomicInt[1];
            b3AtomicStoreInt(ref treeCounter[0], 0);

            B3TaskBatch batch = b3World_BeginStep(worldId, timeStep, subStepCount);
            while (batch.count > 0)
            {
                int nonDeferred = 0;
                for (int i = 0; i < batch.count; ++i)
                {
                    nonDeferred += batch.tasks[i].deferred ? 0 : 1;
                }

                b3AtomicStoreInt(ref batchCounter[0], nonDeferred);

                for (int i = 0; i < batch.count; ++i)
                {
                    ref readonly B3Task task = ref batch.tasks[i];
                    if (task.deferred)
                    {
                        b3AtomicStoreInt(ref treeCounter[0], 1);
                        PoolPush(pool, task.fcn, task.context, treeCounter);
                    }
                    else
                    {
                        PoolPush(pool, task.fcn, task.context, batchCounter);
                    }
                }

                PoolHelpUntilZero(pool, ref batchCounter[0]);

                if (batch.joinCount > 0)
                {
                    PoolHelpUntilZero(pool, ref treeCounter[0]);
                }

                batch = b3World_ContinueStep(worldId);
            }

            B3_ASSERT(b3AtomicLoadInt(ref treeCounter[0]) == 0);
        }

        public static object EnqueueOnlyTask(b3TaskCallback task, object taskContext, object userContext, B3TaskType taskType)
        {
            enqueueOnlyCount += 1;
            Pool pool = (Pool)userContext;
            PoolPush(pool, task, taskContext, null);
            return pool;
        }

        public static int RunFallingHinges(HostConfig config)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)config.workerCount;
            B3WorldId worldId = b3CreateWorld(worldDef);

            Pool pool = new Pool();
            if (config.kind == HostKind.e_pooledHost)
            {
                CreatePool(pool, config.threadCount - 1);
            }

            SerialHost serialHost = new SerialHost { order = config.order, honorDeferred = config.honorDeferred };

            FallingHingeData data = CreateFallingHinges(worldId);

            float timeStep = 1.0f / 60.0f;
            int stepLimit = 1000;
            for (int i = 0; i < stepLimit; ++i)
            {
                int subStepCount = 4;
                if (config.kind == HostKind.e_serialHost)
                {
                    int result = SerialPhasedStep(serialHost, worldId, timeStep, subStepCount);
                    Assert.That(result == 0);
                }
                else if (config.kind == HostKind.e_pooledHost)
                {
                    PooledPhasedStep(pool, worldId, timeStep, subStepCount);
                }
                else
                {
                    b3World_Step(worldId, timeStep, subStepCount);
                }

                if (UpdateFallingHinges(worldId, data))
                {
                    break;
                }
            }

            if (config.kind != HostKind.e_syncHost)
            {
                Assert.That(b3GetWorldFromId(worldId).scheduler == null);
            }

            Assert.That(serialHost.maxBatchSize <= config.workerCount + 2);

            b3DestroyWorld(worldId);

            if (config.kind == HostKind.e_pooledHost)
            {
                DestroyPool(pool);
            }

            if (data.sleepStep != FALLING_HINGE_SLEEP_STEP || data.hash != FALLING_HINGE_HASH)
            {
                Console.WriteLine($"  host={(uint)config.kind} order={(uint)config.order} deferred={(config.honorDeferred ? 1 : 0)} workers={config.workerCount} threads={config.threadCount} sleepStep={data.sleepStep} hash=0x{data.hash:X8}");
            }

            Assert.That(data.sleepStep == 248);
            Assert.That(data.hash == 0xF4CAB37Cu);

            DestroyFallingHinges(data);

            return 0;
        }

        [Test]
        public static void SerialPullTest()
        {
            Span<int> workerCounts = [1, 4, 8];
            for (int i = 0; i < 3; ++i)
            {
                HostConfig config = new HostConfig { kind = HostKind.e_serialHost, order = TaskOrder.e_forward, workerCount = workerCounts[i] };
                Assert.That(RunFallingHinges(config) == 0);
            }
        }

        /// <summary>
        /// The first solver task to run must orchestrate whatever its slot, or a serial host strands a spinner
        /// </summary>
        [Test]
        public static void ReverseOrderTest()
        {
            Span<int> workerCounts = [4, 8];
            for (int i = 0; i < 2; ++i)
            {
                HostConfig config = new HostConfig { kind = HostKind.e_serialHost, order = TaskOrder.e_reverse, workerCount = workerCounts[i] };
                Assert.That(RunFallingHinges(config) == 0);
            }
        }

        [Test]
        public static void DeferredJoinTest()
        {
            Span<int> workerCounts = [1, 4];
            for (int i = 0; i < 2; ++i)
            {
                HostConfig config = new HostConfig
                {
                    kind = HostKind.e_serialHost,
                    order = TaskOrder.e_forward,
                    honorDeferred = true,
                    workerCount = workerCounts[i],
                };
                Assert.That(RunFallingHinges(config) == 0);

                config.order = TaskOrder.e_reverse;
                Assert.That(RunFallingHinges(config) == 0);
            }
        }

        [Test]
        public static void PooledPullTest()
        {
            int[][] pairs = [[ 1, 1 ], [ 2, 2 ], [ 4, 4 ], [ 8, 8 ], [ 8, 2 ], [ 2, 8 ]];
            for (int i = 0; i < 6; ++i)
            {
                HostConfig config = new HostConfig { kind = HostKind.e_pooledHost, workerCount = pairs[i][0], threadCount = pairs[i][1] };
                Assert.That(RunFallingHinges(config) == 0);
            }
        }

        [Test]
        public static void EnqueueOnlyTest()
        {
            Span<int> workerCounts = [2, 4];
            for (int i = 0; i < 2; ++i)
            {
                Pool pool = new Pool();
                CreatePool(pool, 3);

                B3WorldDef worldDef = b3DefaultWorldDef();
                worldDef.workerCount = (uint)workerCounts[i];
                worldDef.enqueueTask = EnqueueOnlyTask;
                worldDef.finishTask = null;
                worldDef.userTaskContext = pool;
                B3WorldId worldId = b3CreateWorld(worldDef);

                FallingHingeData data = CreateFallingHinges(worldId);

                float timeStep = 1.0f / 60.0f;
                for (int step = 0; step < 1000; ++step)
                {
                    enqueueOnlyCount = 0;
                    b3World_Step(worldId, timeStep, 4);
                    B3Counters counters = b3World_GetCounters(worldId);
                    Assert.That(counters.enqueueCount == enqueueOnlyCount);
                    Assert.That(counters.enqueueCount <= counters.taskCount);

                    if (UpdateFallingHinges(worldId, data))
                    {
                        break;
                    }
                }

                Assert.That(b3GetWorldFromId(worldId).scheduler == null);

                b3DestroyWorld(worldId);
                DestroyPool(pool);

                Assert.That(data.sleepStep == 248);
                Assert.That(data.hash == 0xF4CAB37Cu);

                DestroyFallingHinges(data);
            }
        }

        [Test]
        public static void AlternateTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 4;
            B3WorldId worldId = b3CreateWorld(worldDef);

            FallingHingeData data = CreateFallingHinges(worldId);
            SerialHost host = new SerialHost { order = TaskOrder.e_reverse, honorDeferred = true };

            float timeStep = 1.0f / 60.0f;
            for (int i = 0; i < 1000; ++i)
            {
                if ((i & 1) == 0)
                {
                    b3World_Step(worldId, timeStep, 4);
                }
                else
                {
                    Assert.That(SerialPhasedStep(host, worldId, timeStep, 4) == 0);
                }

                if (UpdateFallingHinges(worldId, data))
                {
                    break;
                }
            }

            b3DestroyWorld(worldId);

            Assert.That(data.sleepStep == 248);
            Assert.That(data.hash == 0xF4CAB37Cu);

            DestroyFallingHinges(data);
        }

        [Test]
        public static void EmptyWorldTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 4;
            B3WorldId worldId = b3CreateWorld(worldDef);

            SerialHost host = new SerialHost { order = TaskOrder.e_forward };
            Assert.That(SerialPhasedStep(host, worldId, 1.0f / 60.0f, 4) == 0);
            Assert.That(host.batchCount == 0);
            Assert.That(host.deferredBatch == -1);

            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(SerialPhasedStep(host, worldId, 0.0f, 4) == 0);
            Assert.That(host.batchCount == 0);

            b3DestroyWorld(worldId);
        }

        public static B3BodyId CreateBall(B3WorldId worldId, B3Pos position)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = position;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
            return bodyId;
        }

        /// <summary>
        /// The rebuild must join on the solve batch normally and on the collide batch when solve is skipped
        /// </summary>
        [Test]
        public static void JoinPlacementTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 4;

            // A lone ball, no contacts. A zero step skips solve, so the collide batch is the rebuild alone and
            // nothing later can join it. It runs as a regular task.
            {
                B3WorldId worldId = b3CreateWorld(worldDef);
                B3BodyId bodyId = CreateBall(worldId, new Vector3(0.0f, 4.0f, 0.0f));

                SerialHost host = new SerialHost { order = TaskOrder.e_forward, honorDeferred = true };
                Assert.That(SerialPhasedStep(host, worldId, 0.0f, 4) == 0);
                Assert.That(host.batchCount > 0);
                Assert.That(host.deferredBatch == -1);
                Assert.That(host.deferredOnlyBatchCount == 0);

                B3Pos p = b3Body_GetPosition(bodyId);
                Assert.That(p.X == 0.0f && p.Y == 4.0f);

                b3DestroyWorld(worldId);
            }

            // A lone moving ball, no contacts. The collide batch is empty, so the rebuild rides with the solver
            // tasks as a regular task instead of running alone.
            {
                B3WorldId worldId = b3CreateWorld(worldDef);
                B3BodyId bodyId = CreateBall(worldId, new Vector3(0.0f, 4.0f, 0.0f));
                b3Body_SetLinearVelocity(bodyId, new Vector3(10.0f, 0.0f, 0.0f));

                SerialHost host = new SerialHost { order = TaskOrder.e_forward, honorDeferred = true };
                for (int i = 0; i < 4; ++i)
                {
                    Assert.That(SerialPhasedStep(host, worldId, 1.0f / 60.0f, 4) == 0);
                    Assert.That(host.deferredBatch == -1);
                }

                Assert.That(host.deferredOnlyBatchCount == 0);

                b3DestroyWorld(worldId);
            }

            // Touching balls on the ground with a zero step: the collide batch has contacts and the join
            {
                B3WorldId worldId = b3CreateWorld(worldDef);

                B3BodyDef groundDef = b3DefaultBodyDef();
                B3BodyId groundId = b3CreateBody(worldId, groundDef);
                B3ShapeDef groundShapeDef = b3DefaultShapeDef();
                B3BoxHull groundBox = b3MakeBoxHull(20.0f, 1.0f, 20.0f);
                b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

                for (int i = 0; i < 8; ++i)
                {
                    CreateBall(worldId, new Vector3(-4.0f + 1.0f * i, 0.5f, 0.0f));
                }

                SerialHost host = new SerialHost { order = TaskOrder.e_forward, honorDeferred = true };
                Assert.That(SerialPhasedStep(host, worldId, 0.0f, 4) == 0);
                Assert.That(SerialPhasedStep(host, worldId, 0.0f, 4) == 0);

                // Moving step: the join lands on a later batch than the rebuild
                for (int i = 0; i < 4; ++i)
                {
                    Assert.That(SerialPhasedStep(host, worldId, 1.0f / 60.0f, 4) == 0);
                    if (host.deferredBatch >= 0)
                    {
                        Assert.That(host.joinBatch > host.deferredBatch);
                    }
                }

                b3DestroyWorld(worldId);
            }
        }

        /// <summary>
        /// No contacts, a moving ball that keeps the rebuild staged, and a resting pair whose joint is destroyed.
        /// The pair can only sleep after its island splits, so the solve batch carries the rebuild, the split and
        /// the solver tasks together.
        /// </summary>
        [Test]
        public static void SplitBatchTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 4;
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyId bodyA = CreateBall(worldId, Vector3.Zero);
            B3BodyId bodyB = CreateBall(worldId, new Vector3(2.0f, 0.0f, 0.0f));
            B3BodyId ballId = CreateBall(worldId, new Vector3(0.0f, 20.0f, 0.0f));
            b3Body_SetLinearVelocity(ballId, new Vector3(10.0f, 0.0f, 0.0f));

            B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
            jointDef.@base.bodyIdA = bodyA;
            jointDef.@base.bodyIdB = bodyB;
            jointDef.@base.localFrameA.p = new Vector3(1.0f, 0.0f, 0.0f);
            jointDef.@base.localFrameB.p = new Vector3(-1.0f, 0.0f, 0.0f);
            B3JointId jointId = b3CreateRevoluteJoint(worldId, jointDef);

            SerialHost host = new SerialHost { order = TaskOrder.e_forward, honorDeferred = true };
            Assert.That(SerialPhasedStep(host, worldId, 1.0f / 60.0f, 4) == 0);

            b3DestroyJoint(jointId, true);

            int stepCount = 0;
            while (b3Body_IsAwake(bodyA) && stepCount < 120)
            {
                Assert.That(SerialPhasedStep(host, worldId, 1.0f / 60.0f, 4) == 0);
                stepCount += 1;
            }

            Assert.That((uint)host.maxBatchSize == worldDef.workerCount + 2);
            Assert.That(b3Body_IsAwake(bodyA) == false);
            Assert.That(b3Body_IsAwake(ballId));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// A scene with bullets, a sensor, joints and sleeping islands, checked against the synchronous step
        /// every step by state hash.
        /// </summary>
        public static B3WorldId CreateMixedScene(int workerCount)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, groundDef);
            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            B3BoxHull groundBox = b3MakeBoxHull(40.0f, 1.0f, 40.0f);
            b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

            B3ShapeDef sensorDef = b3DefaultShapeDef();
            sensorDef.isSensor = true;
            sensorDef.enableSensorEvents = true;
            B3BoxHull sensorBox = b3MakeOffsetBoxHull(4.0f, 2.0f, 4.0f, new Vector3(10.0f, 2.0f, 0.0f));
            b3CreateHullShape(groundId, sensorDef, sensorBox.@base);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef boxDef = b3DefaultShapeDef();
            boxDef.enableSensorEvents = true;
            boxDef.enableHitEvents = true;

            for (int row = 0; row < 10; ++row)
            {
                for (int col = 0; col < 10 - row; ++col)
                {
                    B3BodyDef bodyDef = b3DefaultBodyDef();
                    bodyDef.type = B3BodyType.b3_dynamicBody;
                    bodyDef.position = new Vector3(-5.0f + col * 1.05f + row * 0.525f, 0.5f + row * 1.0f, 0.0f);
                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                    b3CreateHullShape(bodyId, boxDef, box.@base);
                }
            }

            B3BodyId prevId = groundId;
            for (int i = 0; i < 6; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(12.0f + i * 1.0f, 8.0f, 0.0f);
                B3BodyId linkId = b3CreateBody(worldId, bodyDef);
                B3BoxHull link = b3MakeBoxHull(0.5f, 0.125f, 0.125f);
                b3CreateHullShape(linkId, boxDef, link.@base);

                B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
                jointDef.@base.bodyIdA = prevId;
                jointDef.@base.bodyIdB = linkId;
                jointDef.@base.localFrameA.p = prevId.index1 == groundId.index1 ? new Vector3(11.5f, 8.0f, 0.0f) : new Vector3(0.5f, 0.0f, 0.0f);
                jointDef.@base.localFrameB.p = new Vector3(-0.5f, 0.0f, 0.0f);
                b3CreateRevoluteJoint(worldId, jointDef);
                prevId = linkId;
            }

            for (int i = 0; i < 4; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.isBullet = true;
                bodyDef.position = new Vector3(-30.0f, 1.0f + 2.0f * i, 0.0f);
                bodyDef.linearVelocity = new Vector3(200.0f, 0.0f, 0.0f);
                B3BodyId bulletId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef bulletDef = b3DefaultShapeDef();
                bulletDef.enableSensorEvents = true;
                B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.1f };
                b3CreateSphereShape(bulletId, bulletDef, new Span<B3Sphere>(ref sphere));
            }

            return worldId;
        }

        public static ulong StateHash(B3WorldId worldId)
        {
            return b3HashWorldState(b3GetWorldFromId(worldId));
        }

        [Test]
        public static void MixedSceneTest()
        {
            Span<int> workerCounts = [1, 4, 8];
            for (int w = 0; w < 3; ++w)
            {
                int workerCount = workerCounts[w];
                B3WorldId syncId = CreateMixedScene(workerCount);
                B3WorldId serialId = CreateMixedScene(workerCount);
                B3WorldId pooledId = CreateMixedScene(workerCount);

                Pool pool = new Pool();
                CreatePool(pool, 3);
                SerialHost host = new SerialHost { order = TaskOrder.e_reverse, honorDeferred = true };

                int sensorBeginTotal = 0;
                int hitTotal = 0;
                int maxBatchCount = 0;
                float timeStep = 1.0f / 60.0f;
                for (int i = 0; i < 400; ++i)
                {
                    b3World_Step(syncId, timeStep, 4);
                    Assert.That(SerialPhasedStep(host, serialId, timeStep, 4) == 0);
                    PooledPhasedStep(pool, pooledId, timeStep, 4);

                    ulong syncHash = StateHash(syncId);
                    Assert.That(StateHash(serialId) == syncHash);
                    Assert.That(StateHash(pooledId) == syncHash);

                    B3SensorEvents syncSensors = b3World_GetSensorEvents(syncId);
                    B3SensorEvents serialSensors = b3World_GetSensorEvents(serialId);
                    Assert.That(syncSensors.beginCount == serialSensors.beginCount);
                    Assert.That(syncSensors.endCount == serialSensors.endCount);

                    B3ContactEvents syncContacts = b3World_GetContactEvents(syncId);
                    B3ContactEvents serialContacts = b3World_GetContactEvents(serialId);
                    Assert.That(syncContacts.beginCount == serialContacts.beginCount);
                    Assert.That(syncContacts.hitCount == serialContacts.hitCount);

                    B3BodyEvents syncBodies = b3World_GetBodyEvents(syncId);
                    B3BodyEvents serialBodies = b3World_GetBodyEvents(serialId);
                    Assert.That(syncBodies.moveCount == serialBodies.moveCount);

                    sensorBeginTotal += serialSensors.beginCount;
                    hitTotal += serialContacts.hitCount;
                    maxBatchCount = host.batchCount > maxBatchCount ? host.batchCount : maxBatchCount;
                }

                Assert.That(sensorBeginTotal > 0);
                Assert.That(hitTotal > 0);
                Assert.That(maxBatchCount == 7);
                Assert.That(b3World_GetAwakeBodyCount(serialId) < 55 + 6 + 4);

                Assert.That(b3World_GetAwakeBodyCount(syncId) == b3World_GetAwakeBodyCount(serialId));
                Assert.That(b3World_GetCounters(serialId).taskCount > 0);

                DestroyPool(pool);
                b3DestroyWorld(syncId);
                b3DestroyWorld(serialId);
                b3DestroyWorld(pooledId);
            }
        }
    }
}
