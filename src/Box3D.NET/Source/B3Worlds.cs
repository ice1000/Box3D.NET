// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3BlockAllocators;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3BroadPhases;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3CTZs;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConstraintGraphs;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Islands;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3Maps;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Movers;
using static Box3D.NET.B3Mutexes;
using static Box3D.NET.B3NameCaches;
using static Box3D.NET.B3ParallelFors;
using static Box3D.NET.B3Schedulers;
using static Box3D.NET.B3Semaphores;
using static Box3D.NET.B3Sensors;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;
using static Box3D.NET.B3SolverSets;
using static Box3D.NET.B3Solvers;
using static Box3D.NET.B3Tables;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Types;

namespace Box3D.NET
{
    public static class B3Worlds
    {
        public static B3World[] b3_worlds = b3Alloc<B3World>(128);
        public static B3AtomicInt b3_worldCount = default;
        public static int b3_maxWorldCount = 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SolverSet b3GetSolverSet(B3World world, int setIndex)
        {
            if (setIndex < (int)B3SetType.b3_firstSleepingSet)
            {
                B3_ASSERT(0 <= setIndex);
                return world.fixedSets[setIndex];
            }

            return b3Array_Get(ref world.sleepingSets, (setIndex - (int)B3SetType.b3_firstSleepingSet));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SolverSet b3GetFixedSolverSet(B3World world, int setIndex)
        {
            B3_ASSERT(0 <= setIndex && setIndex < (int)B3SetType.b3_firstSleepingSet);
            return world.fixedSets[setIndex];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetSolverSetCount(B3World world)
        {
            return (int)B3SetType.b3_firstSleepingSet + world.sleepingSets.count;
        }

        public static B3Manifold[] b3AllocateManifolds(B3World world, int count)
        {
            if (count == 0)
            {
                return null;
            }

            B3_ASSERT(count <= B3_MAX_MANIFOLDS);
            return new B3Manifold[count];
        }

        public static void b3FreeManifolds(B3World world, B3Manifold[] manifolds, int count)
        {
        }

        /// <summary>
        /// Register a hull in the world database, returning the owned shared copy. Identical hulls
        /// share one copy with a reference count. The input may be freed after this call.
        /// </summary>
        public static B3HullData b3AddHullToDatabase(B3World world, B3HullData src)
        {
            B3HullMap database = (B3HullMap)world.hullDatabase;

            // Compare by content to de-duplicate. Not trusting the hash.
            var itr = b3HullMap_get(database, src);
            if (b3HullMap_is_end(itr) == false)
            {
                // Bump reference count.
                itr.data.val += 1;
                return itr.data.key;
            }

            B3HullData clone = b3CloneHull(src);
            B3_ASSERT(clone != null);

            // Start with reference count of 1.
            b3HullMap_insert(database, clone, 1);
            return clone;
        }

        /// <summary>
        /// Like b3AddHullToDatabase but takes ownership of a heap hull: inserted directly on a miss,
        /// freed on a hit. Avoids cloning data the caller already allocated.
        /// </summary>
        public static B3HullData b3AddOwnedHullToDatabase(B3World world, B3HullData owned)
        {
            B3HullMap database = (B3HullMap)world.hullDatabase;

            var itr = b3HullMap_get(database, owned);
            if (b3HullMap_is_end(itr) == false)
            {
                itr.data.val += 1;
                b3DestroyHull(owned);
                return itr.data.key;
            }

            // Take ownership of input hull.
            b3HullMap_insert(database, owned, 1);
            return owned;
        }

        /// <summary>
        /// Release a reference to a shared hull. The owned copy is freed when the count reaches zero.
        /// </summary>
        public static void b3RemoveHullFromDatabase(B3World world, B3HullData data)
        {
            B3HullMap database = (B3HullMap)world.hullDatabase;

            var itr = b3HullMap_get(database, data);
            B3_ASSERT(b3HullMap_is_end(itr) == false);

            if (--itr.data.val == 0)
            {
                // Erase through the iterator we already have so the lookup runs once.
                B3HullData owned = itr.data.key;
                b3HullMap_erase_itr(database, itr);
                b3DestroyHull(owned);
            }
        }

        public static B3World b3GetUnlockedWorldFromId(B3WorldId id)
        {
            B3_ASSERT(1 <= id.index1 && id.index1 <= B3_MAX_WORLDS);
            B3World world = b3_worlds[(id.index1 - 1)];
            B3_ASSERT(id.index1 == world.worldId + 1);
            B3_ASSERT(id.generation == world.generation);

            // A world accessed from an id should not be locked
            if (world.locked)
            {
                B3_ASSERT(false);
                return null;
            }
            return world;
        }

        public static B3World b3GetWorldFromId(B3WorldId id)
        {
            B3_ASSERT(1 <= id.index1 && id.index1 <= B3_MAX_WORLDS);
            B3World world = b3_worlds[(id.index1 - 1)];
            B3_ASSERT(id.index1 == world.worldId + 1);
            B3_ASSERT(id.generation == world.generation);
            return world;
        }

        public static B3World b3GetWorld(int index)
        {
            B3_ASSERT(0 <= index && index < B3_MAX_WORLDS);
            B3World world = b3_worlds[index];
            B3_ASSERT(world.worldId == index);
            return world;
        }

        public static B3World b3GetUnlockedWorld(int index)
        {
            B3_ASSERT(0 <= index && index < B3_MAX_WORLDS);
            B3World world = b3_worlds[index];
            B3_ASSERT(world.worldId == index);
            if (world.locked)
            {
                B3_ASSERT(false);
                return null;
            }

            return world;
        }

        public static object b3DefaultAddTaskFcn(b3TaskCallback task, object taskContext, object userContext, B3TaskType taskType)
        {
            task(taskContext);
            return null;
        }

        public static void b3DefaultFinishTaskFcn(object userTask, object userContext)
        {
        }

        public static float b3DefaultFrictionCallback(float frictionA, ulong materialA, float frictionB, ulong materialB)
        {
            return MathF.Sqrt(frictionA * frictionB);
        }

        public static float b3DefaultRestitutionCallback(float restitutionA, ulong materialA, float restitutionB, ulong materialB)
        {
            return b3MaxFloat(restitutionA, restitutionB);
        }

        public static void b3CreateWorkerContexts(B3World world)
        {
            b3Array_Resize(ref world.taskContexts, world.workerCount);
            b3Array_MemZero(ref world.taskContexts);

            b3Array_Resize(ref world.sensorTaskContexts, world.workerCount);
            b3Array_MemZero(ref world.sensorTaskContexts);

            for (int i = 0; i < world.workerCount; ++i)
            {
                world.taskContexts.data[i].arena = b3CreateArena(128 * 1024);
                b3Array_Reserve(ref world.taskContexts.data[i].sensorHits, 8);
                b3Array_Reserve(ref world.taskContexts.data[i].pairKeys, 64);
                world.taskContexts.data[i].contactStateBitSet = b3CreateBitSet(1024);
                world.taskContexts.data[i].hitEventBitSet = b3CreateBitSet(1024);
                world.taskContexts.data[i].hasHitEvents = false;
                world.taskContexts.data[i].jointStateBitSet = b3CreateBitSet(1024);
                world.taskContexts.data[i].awakeIslandBitSet = b3CreateBitSet(256);
                world.taskContexts.data[i].splitIslandId = B3_NULL_INDEX;

                world.sensorTaskContexts.data[i].eventBits = b3CreateBitSet(128);
            }
        }

        public static void b3DestroyWorkerContexts(B3World world)
        {
            for (int i = 0; i < world.workerCount; ++i)
            {
                b3DestroyArena(world.taskContexts.data[i].arena);
                b3Array_Destroy(ref world.taskContexts.data[i].sensorHits);
                b3Array_Destroy(ref world.taskContexts.data[i].pairKeys);
                b3DestroyBitSet(ref world.taskContexts.data[i].contactStateBitSet);
                b3DestroyBitSet(ref world.taskContexts.data[i].hitEventBitSet);
                b3DestroyBitSet(ref world.taskContexts.data[i].jointStateBitSet);
                b3DestroyBitSet(ref world.taskContexts.data[i].awakeIslandBitSet);

                b3DestroyBitSet(ref world.sensorTaskContexts.data[i].eventBits);
            }

            b3Array_Destroy(ref world.taskContexts);
            b3Array_Destroy(ref world.sensorTaskContexts);
        }

        /// <summary>
        /// Create a world for rigid body simulation. A world contains bodies, shapes, and constraints. You
        /// may create up to 128 worlds. Each world is completely independent and may be simulated in
        /// parallel.
        /// @return the world id.
        /// </summary>
        public static B3WorldId b3CreateWorld(in B3WorldDef def)
        {
            B3_ASSERT(def.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidVec3(def.gravity)) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.restitutionThreshold)) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(def.restitutionIterations >= 0) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.hitEventThreshold)) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.contactHertz)) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.contactDampingRatio)) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.contactSpeed)) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.maximumLinearSpeed) && def.maximumLinearSpeed > 0.0f) == false)
            {
                return new B3WorldId();
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(def.isotropicInertiaTolerance)) == false)
            {
                return new B3WorldId();
            }

            B3_ASSERT(B3_LINEAR_SLOP <= B3_MESH_REST_OFFSET);
            B3_ASSERT(B3_MESH_REST_OFFSET < B3_SPECULATIVE_DISTANCE);

            int worldId = B3_NULL_INDEX;
            for (int i = 0; i < B3_MAX_WORLDS; ++i)
            {
                if (b3_worlds[i].inUse == false)
                {
                    worldId = i;
                    break;
                }
            }

            if (worldId == B3_NULL_INDEX)
            {
                b3Log($"B3_MAX_WORLDS of {B3_MAX_WORLDS} exceeded!!!");
                B3_ASSERT(worldId != B3_NULL_INDEX);
                return new B3WorldId();
            }

            // b3Log( "b3_lengthUnitsPerMeter = %g", b3_lengthUnitsPerMeter );

            int oldCount = b3AtomicFetchAddInt(ref b3_worldCount, 1);
            b3_maxWorldCount = b3MaxInt(b3_maxWorldCount, oldCount + 1);

            // b3Log( "Created world %d", worldId );

            b3InitializeContactRegisters();

            B3World world = b3_worlds[worldId];
            ushort revision = world.generation;

            world.CopyFrom(new B3World());

            world.simdWidth = b3GetSIMDWidth();

            world.worldId = (ushort)worldId;
            world.generation = revision;
            world.inUse = true;

            world.stack = b3CreateStack(2048);

            for (int i = 0; i < B3_MAX_MANIFOLDS; ++i)
            {
                world.manifoldAllocators[i] = b3CreateBlockAllocator((i + 1) * Unsafe.SizeOf<B3Manifold>(), 0);
            }
            world.manifoldAllocatorMutex = b3CreateMutex();

            b3CreateBroadPhase(world.broadPhase, def.capacity);
            b3CreateGraph(world.constraintGraph, 16);

            // pools
            world.bodyIdPool = b3CreateIdPool();

            int bodyCapacity = b3MaxInt(16, def.capacity.staticBodyCount + def.capacity.dynamicBodyCount);
            b3Array_Reserve(ref world.bodies, bodyCapacity);
            b3Array_Reserve(ref world.sleepingSets, 8);

            // add empty static, active, and disabled body sets
            world.solverSetIdPool = b3CreateIdPool();
            B3SolverSet set = new B3SolverSet();

            // static set
            set.setIndex = b3AllocId(ref world.solverSetIdPool);
            world.fixedSets[set.setIndex].CopyFrom(set);
            b3Array_Reserve(ref b3GetSolverSet(world, (int)B3SetType.b3_staticSet).bodySims, b3MaxInt(16, def.capacity.staticBodyCount));
            B3_ASSERT(b3GetSolverSet(world, (int)B3SetType.b3_staticSet).setIndex == (int)B3SetType.b3_staticSet);

            // disabled set
            set.setIndex = b3AllocId(ref world.solverSetIdPool);
            world.fixedSets[set.setIndex].CopyFrom(set);
            B3_ASSERT(b3GetSolverSet(world, (int)B3SetType.b3_disabledSet).setIndex == (int)B3SetType.b3_disabledSet);

            // awake set
            set.setIndex = b3AllocId(ref world.solverSetIdPool);
            world.fixedSets[set.setIndex].CopyFrom(set);
            b3Array_Reserve(ref b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).bodySims, b3MaxInt(16, def.capacity.dynamicBodyCount));
            b3Array_Reserve(ref b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).bodyStates, b3MaxInt(16, def.capacity.dynamicBodyCount));
            b3Array_Reserve(ref b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).contactIndices, b3MaxInt(16, def.capacity.contactCount));
            B3_ASSERT(b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).setIndex == (int)B3SetType.b3_awakeSet);

            world.shapeIdPool = b3CreateIdPool();

            int shapeCapacity = b3MaxInt(16, def.capacity.staticShapeCount + def.capacity.dynamicShapeCount);
            b3Array_Reserve(ref world.shapes, shapeCapacity);
            b3Array_Reserve(ref world.fatAABBs, shapeCapacity);

            world.hullDatabase = new B3HullMap();
            b3HullMap_init((B3HullMap)world.hullDatabase);

            world.names = b3CreateNameCache();

            world.contactIdPool = b3CreateIdPool();
            b3Array_Reserve(ref world.contacts, b3MaxInt(16, def.capacity.contactCount));

            world.jointIdPool = b3CreateIdPool();
            b3Array_Reserve(ref world.joints, 16);

            world.islandIdPool = b3CreateIdPool();
            b3Array_Reserve(ref world.islands, b3MaxInt(16, def.capacity.dynamicBodyCount));

            b3Array_Reserve(ref world.sensors, 4);

            b3Array_Reserve(ref world.bodyMoveEvents, 4);
            b3Array_Reserve(ref world.sensorBeginEvents, 4);
            b3Array_Reserve(ref world.sensorEndEvents[0], 4);
            b3Array_Reserve(ref world.sensorEndEvents[1], 4);
            b3Array_Reserve(ref world.contactBeginEvents, 4);
            b3Array_Reserve(ref world.contactEndEvents[0], 4);
            b3Array_Reserve(ref world.contactEndEvents[1], 4);
            b3Array_Reserve(ref world.contactHitEvents, 4);
            b3Array_Reserve(ref world.jointEvents, 4);
            world.endEventArrayIndex = 0;

            world.stepIndex = 0;
            world.splitIslandId = B3_NULL_INDEX;
            world.gravity = def.gravity;
            world.hitEventThreshold = def.hitEventThreshold;
            world.restitutionThreshold = def.restitutionThreshold;
            world.restitutionIterations = b3ClampInt(def.restitutionIterations, 0, B3_MAX_RESTITUTION_ITERATIONS);
            world.enableRestitutionPropagation = def.enableRestitutionPropagation;
            world.maxLinearSpeed = def.maximumLinearSpeed;
            world.isotropicInertiaTolerance = b3ClampFloat(def.isotropicInertiaTolerance, 0.0f, 1.0f);
            world.contactSpeed = def.contactSpeed;
            world.contactHertz = def.contactHertz;
            world.contactDampingRatio = def.contactDampingRatio;
            world.contactRecycleDistance = B3_CONTACT_RECYCLE_DISTANCE;

            if (def.frictionCallback == null)
            {
                world.frictionCallback = b3DefaultFrictionCallback;
            }
            else
            {
                world.frictionCallback = def.frictionCallback;
            }

            if (def.restitutionCallback == null)
            {
                world.restitutionCallback = b3DefaultRestitutionCallback;
            }
            else
            {
                world.restitutionCallback = def.restitutionCallback;
            }

            world.enableSleep = def.enableSleep;
            world.locked = false;
            world.enableWarmStarting = true;
            world.enableContinuous = def.enableContinuous;
            world.enableSpeculative = true;
            world.useScheduler = false;
            world.userData = def.userData;

            if (def.workerCount > 0 && def.enqueueTask != null)
            {
                // External task system
                world.workerCount = b3MinInt((int)def.workerCount, B3_MAX_WORKERS);
                world.enqueueTaskFcn = def.enqueueTask;
                world.finishTaskFcn = def.finishTask;
                world.userTaskContext = def.userTaskContext;
                world.scheduler = null;
            }
            else if (def.workerCount > 1)
            {
                // Built-in scheduler, created on the first b3World_Step
                world.workerCount = b3MinInt((int)def.workerCount, B3_MAX_WORKERS);
                world.useScheduler = true;
                world.scheduler = null;
                world.enqueueTaskFcn = b3SchedulerEnqueueTask;
                world.finishTaskFcn = b3SchedulerFinishTask;
                world.userTaskContext = null;
            }
            else
            {
                // Serial fallback
                world.workerCount = 1;
                world.enqueueTaskFcn = b3DefaultAddTaskFcn;
                world.finishTaskFcn = b3DefaultFinishTaskFcn;
                world.userTaskContext = null;
                world.scheduler = null;
            }

            b3CreateWorkerContexts(world);

            world.stepContext = new B3StepContext();

            if (world.finishTaskFcn == null)
            {
                world.stepContext.batchSemaphore = b3CreateSemaphore(0);
                world.stepContext.treeSemaphore = b3CreateSemaphore(0);
            }

            world.debugBodySet = b3CreateBitSet(256);
            world.debugJointSet = b3CreateBitSet(256);
            world.debugContactSet = b3CreateBitSet(256);
            world.debugIslandSet = b3CreateBitSet(256);
            world.createDebugShape = def.createDebugShape;
            world.destroyDebugShape = def.destroyDebugShape;
            world.userDebugShapeContext = def.userDebugShapeContext;

            // add one to worldId so that 0 represents a null b3WorldId
            return new B3WorldId { index1 = (ushort)(worldId + 1), generation = world.generation };
        }

        /// <summary>
        /// Destroy a world
        /// </summary>
        public static void b3DestroyWorld(B3WorldId worldId)
        {
            b3AtomicFetchAddInt(ref b3_worldCount, -1);

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            world.locked = true;

            // Detach any recording before teardown. The user owns and frees the recording buffer.

            if (world.scheduler != null)
            {
                b3DestroyScheduler(world.scheduler);
                world.scheduler = null;
            }

            if (world.stepContext.batchSemaphore != null)
            {
                b3DestroySemaphore(world.stepContext.batchSemaphore);
                b3DestroySemaphore(world.stepContext.treeSemaphore);
            }

            b3Free(world.stepContext);
            world.stepContext = null;

            b3DestroyBitSet(ref world.debugBodySet);
            b3DestroyBitSet(ref world.debugJointSet);
            b3DestroyBitSet(ref world.debugContactSet);
            b3DestroyBitSet(ref world.debugIslandSet);

            b3DestroyWorkerContexts(world);

            b3Array_Destroy(ref world.bodyMoveEvents);
            b3Array_Destroy(ref world.sensorBeginEvents);
            b3Array_Destroy(ref world.sensorEndEvents[0]);
            b3Array_Destroy(ref world.sensorEndEvents[1]);
            b3Array_Destroy(ref world.contactBeginEvents);
            b3Array_Destroy(ref world.contactEndEvents[0]);
            b3Array_Destroy(ref world.contactEndEvents[1]);
            b3Array_Destroy(ref world.contactHitEvents);
            b3Array_Destroy(ref world.jointEvents);

            int sensorCount = world.sensors.count;
            for (int i = 0; i < sensorCount; ++i)
            {
                b3Array_Destroy(ref world.sensors.data[i].hits);
                b3Array_Destroy(ref world.sensors.data[i].overlaps1);
                b3Array_Destroy(ref world.sensors.data[i].overlaps2);
            }

            b3Array_Destroy(ref world.sensors);
            b3Array_Destroy(ref world.bodies);

            int shapeCapacity = world.shapes.count;
            B3Shape[] shapes = world.shapes.data;
            for (int i = 0; i < shapeCapacity; ++i)
            {
                B3Shape shape = shapes[i];
                if (shape.id != B3_NULL_INDEX)
                {
                    b3DestroyShapeAllocations(world, shapes[i]);
                }
            }

            int contactCapacity = world.contacts.count;
            B3Contact[] contacts = world.contacts.data;
            for (int i = 0; i < contactCapacity; ++i)
            {
                B3Contact contact = contacts[i];
                if (contact.contactId != B3_NULL_INDEX)
                {
                    if ((contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0)
                    {
                        b3Array_Destroy(ref contact.meshContact.triangleCache);
                    }
                }
            }

            // Destroying every shape above released all hull references, so the database is empty.
            B3_ASSERT(b3HullMap_size((B3HullMap)world.hullDatabase) == 0);
            b3HullMap_cleanup((B3HullMap)world.hullDatabase);
            b3Free(world.hullDatabase);
            world.hullDatabase = null;

            b3DestroyNameCache(world.names);

            b3Array_Destroy(ref world.shapes);
            b3Array_Destroy(ref world.fatAABBs);
            b3Array_Destroy(ref world.contacts);
            b3Array_Destroy(ref world.joints);

            for (int i = 0; i < world.islands.count; ++i)
            {
                b3Array_Destroy(ref world.islands.data[i].bodies);
                b3Array_Destroy(ref world.islands.data[i].contacts);
                b3Array_Destroy(ref world.islands.data[i].joints);
            }
            b3Array_Destroy(ref world.islands);

            // Destroy solver sets
            int setCapacity = b3GetSolverSetCount(world);
            for (int i = 0; i < setCapacity; ++i)
            {
                B3SolverSet set = b3GetSolverSet(world, i);
                if (set.setIndex != B3_NULL_INDEX)
                {
                    b3DestroySolverSet(world, i);
                }
            }

            b3Array_Destroy(ref world.sleepingSets);

            b3DestroyGraph(world.constraintGraph);
            b3DestroyBroadPhase(world.broadPhase);

            b3DestroyIdPool(ref world.bodyIdPool);
            b3DestroyIdPool(ref world.shapeIdPool);
            b3DestroyIdPool(ref world.contactIdPool);
            b3DestroyIdPool(ref world.jointIdPool);
            b3DestroyIdPool(ref world.islandIdPool);
            b3DestroyIdPool(ref world.solverSetIdPool);

            for (int i = 0; i < B3_MAX_MANIFOLDS; ++i)
            {
                b3DestroyBlockAllocator(world.manifoldAllocators[i]);
            }
            b3DestroyMutex(world.manifoldAllocatorMutex);

            b3DestroyStack(world.stack);

            // Wipe world but preserve generation
            ushort generation = world.generation;
            world.CopyFrom(new B3World());
            world.generation = (ushort)(generation + 1);

            // b3Log( "Destroyed world %d", worldId.index1 - 1 );
        }

        /// <summary>
        /// Get the current number of worlds
        /// </summary>
        public static int b3GetWorldCount()
        {
            return b3AtomicLoadInt(ref b3_worldCount);
        }

        /// <summary>
        /// Get the maximum number of simultaneous worlds that have been created
        /// </summary>
        public static int b3GetMaxWorldCount()
        {
            return b3_maxWorldCount;
        }

        /// <summary>
        /// Stage 2: requires the contact header. Prefetch the body sims, the fat AABBs, and the single manifold.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3PrefetchContactData(B3Contact contact, ReadOnlySpan<B3BodySim> awakeSims, ReadOnlySpan<B3BodySim> staticSims,
            ReadOnlySpan<B3AABB> fatAABBs)
        {
            // Contacts that are not recycled read and write the manifold in the narrow phase
            int encodedA = contact.encodedBodySimA;
            int encodedB = contact.encodedBodySimB;

            if (encodedA >= 0)
            {
            }
            else if (b3IsStaticSimIndex(encodedA))
            {
            }

            if (encodedB >= 0)
            {
            }
            else if (b3IsStaticSimIndex(encodedB))
            {
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3BodySim b3ResolveContactBodySim(B3World world, Span<B3BodySim> awakeSims, Span<B3BodySim> staticSims,
            int encodedIndex, int bodyId)
        {
            if (encodedIndex >= 0)
            {
                return ref awakeSims[encodedIndex];
            }

            if (b3IsStaticSimIndex(encodedIndex))
            {
                return ref staticSims[-encodedIndex - 2];
            }

            B3Body body = b3Array_Get(ref world.bodies, bodyId);
            B3SolverSet set = b3GetSolverSet(world, body.setIndex);
            return ref b3Array_Get(ref set.bodySims, body.localIndex);
        }

        public static void b3CollideTask(int startIndex, int endIndex, int workerIndex, object context)
        {
            B3StepContext stepContext = (B3StepContext)context;
            B3World world = stepContext.world;
            B3ConstraintGraph graph = world.constraintGraph;
            B3TaskContext taskContext = world.taskContexts.data[workerIndex];
            Span<int> contactIndices = stepContext.awakeContactIndices;
            B3Contact[] contacts = world.contacts.data;
            B3Shape[] shapes = world.shapes.data;
            ReadOnlySpan<B3AABB> fatAABBs = world.fatAABBs.data;
            Span<B3BodySim> awakeSims = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).bodySims.data;
            Span<B3BodySim> staticSims = b3GetSolverSet(world, (int)B3SetType.b3_staticSet).bodySims.data;

            B3_ASSERT(startIndex < endIndex);

            float recycleDistance = world.contactRecycleDistance;
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;
            float recycleDistanceNonTouching = b3MinFloat(recycleDistance, speculativeDistance);

            // Touching contacts are in the constraint graph and the contact solver prepare stage
            // updates recycled manifolds. This only works if the solver runs.
            bool deferRecycledUpdate = stepContext.solveSkipped == false;

            // Two stage prefetch. The header is prefetched first so the second stage can read
            // the manifold count, body sim indices, and shape ids.
            int headerPrefetchDistance = 8;
            int dataPrefetchDistance = 4;

            for (int i = startIndex; i < endIndex; ++i)
            {
                int contactIndex = contactIndices[i];
                B3_ASSERT(contactIndex < world.contacts.count);

                B3Contact contact = contacts[contactIndex];
                B3_VALIDATE(contact.contactId == contactIndex);

                int shapeIdA = contact.shapeIdA;
                int shapeIdB = contact.shapeIdB;

                // Do proxies still overlap?
                bool overlap = b3OverlapV(fatAABBs[shapeIdA], fatAABBs[shapeIdB]);
                if (overlap == false)
                {
                    // This contact will be destroyed
                    contact.flags |= (uint)B3ContactFlags.b3_simDisjoint;
                    contact.flags &= ~(uint)B3ContactFlags.b3_simTouchingFlag;
                    b3SetBit(ref taskContext.contactStateBitSet, (uint)contactIndex);
                    continue;
                }

                B3Shape shapeA = shapes[shapeIdA];
                B3Shape shapeB = shapes[shapeIdB];

                // Update contact respecting shape/body order (A,B)
                int encodedA = contact.encodedBodySimA;
                int encodedB = contact.encodedBodySimB;
                ref B3BodySim bodySimA = ref b3ResolveContactBodySim(world, awakeSims, staticSims, encodedA, contact.edges[0].bodyId);
                ref B3BodySim bodySimB = ref b3ResolveContactBodySim(world, awakeSims, staticSims, encodedB, contact.edges[1].bodyId);

                bool wasTouching = (contact.flags & (uint)B3ContactFlags.b3_simTouchingFlag) != 0;

                B3WorldTransform transformA = bodySimA.transform;
                B3WorldTransform transformB = bodySimB.transform;

                // This is really just needed for mesh collision to prevent tunneling.
                bool isFast = ((bodySimA.flags | bodySimB.flags) & (uint)B3BodyFlags.b3_isFast) != 0;

                float recycleTolerance = wasTouching ? recycleDistance : recycleDistanceNonTouching;

                // Contact recycling optimization. Please cite this library if you use this optimization.
                // This is inspired by persistent contact manifolds used in some physics engines, such as PhysX.
                // However, this allows larger relative motion and has fewer tuning parameters (just one).
                if (isFast == false && recycleDistance > 0.0f && (contact.flags & (uint)B3ContactFlags.b3_relativeTransformValid) != 0 && (contact.flags & (uint)B3ContactFlags.b3_contactRecycleFlag) != 0)
                {
                    // The scalar part of b3InvMulQuat is just the quaternion dot product.
                    // cos(relative_angle/2) = scalar(conj(q1) * q2) = dot(q1, q2)
                    // A small relative angle means this value is close to 1. Need to use abs or square
                    // due to double cover.
                    float angleA = b3DotQuat(transformA.q, contact.cachedRotationA);
                    float angleB = b3DotQuat(transformB.q, contact.cachedRotationB);
                    float angularDistance = b3MinFloat(angleA * angleA, angleB * angleB);

                    B3Transform xf = b3InvMulWorldTransforms(transformA, transformB);
                    B3Transform xfc = contact.cachedRelativePose;
                    Vector3 maxExtentA = b3IsStaticSimIndex(encodedA) ? b3Vec3_zero : bodySimA.maxExtent;
                    Vector3 maxExtentB = b3IsStaticSimIndex(encodedB) ? b3Vec3_zero : bodySimB.maxExtent;
                    Vector3 maxExtent = b3Max(maxExtentA, maxExtentB);

                    // Variation of Conservative Advancement
                    // distance + 2 * length(modified_cross(|qr.v|, maxExtent)) < recycleTolerance.
                    // 2*|qr.v| == 2*|sin(theta/2)| ~= theta for small angles.
                    float distSquared = b3DistanceSquared(xf.p, xfc.p);

                    if (angularDistance > B3_CONTACT_RECYCLE_ANGULAR_DISTANCE && distSquared < recycleTolerance * recycleTolerance)
                    {
                        float distance = MathF.Sqrt(distSquared);
                        float slack = recycleTolerance - distance;

                        // qr = inv( inv(qA0) * qB0 ) * inv(qA) * qB
                        //    = inv(qB0) * qA0 * inv(qA) * qB
                        // Suppose A is static
                        // qr = inv(qB0) * qA0 * inv(qA0) * qB
                        //    = inv(qB0) * qB
                        // qB = qB0 * qr
                        // Therefore qr is associated with the local angular velocity of body B when A is static.
                        B3Quat qr = b3InvMulQuat(xfc.q, xf.q);
                        Vector3 arc = b3ModifiedCross(b3Abs(qr.v), maxExtent);

                        float arcSq = 4.0f * b3LengthSquared(arc);
                        if (arcSq < slack * slack)
                        {
                            contact.flags |= (uint)B3ContactFlags.b3_simRecycleHint;

                            int manifoldCount = contact.manifoldCount;
                            if (manifoldCount > 0)
                            {
                                if (deferRecycledUpdate)
                                {
                                    // The contact solver updates the separation while it loads the manifolds.
                                    // This avoids touching the manifolds in the narrow phase.
                                    contact.flags |= (uint)B3ContactFlags.b3_simRecycled;
                                }
                                else
                                {
                                    b3UpdateRecycledManifolds(contact, bodySimA, bodySimB);
                                }
                            }

                            // Diagnostics
                            taskContext.recycledContactCount += 1;
                            int bucketIndex2 = b3MinInt(manifoldCount, B3_MAX_MANIFOLDS);
                            if (bucketIndex2 > 0)
                            {
                                taskContext.manifoldCounts[bucketIndex2 - 1] += 1;
                            }

                            // Contact is recycled. This also skips updating other aspects of the contact
                            // such as material parameters.
                            continue;
                        }
                    }
                }

                // Caching for contact recycling.
                contact.flags &= ~((uint)B3ContactFlags.b3_simRecycled | (uint)B3ContactFlags.b3_simRecycleHint);
                contact.cachedRotationA = transformA.q;
                contact.cachedRotationB = transformB.q;
                contact.cachedRelativePose = b3InvMulWorldTransforms(transformA, transformB);
                contact.flags |= (uint)B3ContactFlags.b3_relativeTransformValid;

                // This updates solid contacts
                bool touching = b3UpdateContact(world, workerIndex, contact, shapeA, bodySimA.localCenter, bodySimA.transform, shapeB, bodySimB.localCenter, bodySimB.transform, isFast, taskContext.arena);

                int bucketIndex = b3MinInt(contact.manifoldCount, B3_MAX_MANIFOLDS);
                if (bucketIndex > 0)
                {
                    taskContext.manifoldCounts[bucketIndex - 1] += 1;
                }

                // Update the mesh contact spec
                if (touching == true && wasTouching == true && (contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0)
                {
                    B3_ASSERT(contact.colorIndex != B3_NULL_INDEX);
                    B3_ASSERT(0 <= contact.colorIndex && contact.colorIndex < B3_GRAPH_COLOR_COUNT);
                    B3GraphColor color = graph.colors[contact.colorIndex];
                    ref B3ContactSpec spec = ref b3Array_Get(ref color.contacts, contact.localIndex);
                    spec.manifoldCount = (ushort)contact.manifoldCount;
                }

                // State changes that affect island connectivity. Also affects contact events.
                if (touching == true && wasTouching == false)
                {
                    contact.flags |= (uint)B3ContactFlags.b3_simStartedTouching;
                    b3SetBit(ref taskContext.contactStateBitSet, (uint)contactIndex);
                }
                else if (touching == false && wasTouching == true)
                {
                    contact.flags |= (uint)B3ContactFlags.b3_simStoppedTouching;
                    b3SetBit(ref taskContext.contactStateBitSet, (uint)contactIndex);
                }

                if (touching)
                {
                    int manifoldCount = contact.manifoldCount;
                    Span<B3Manifold> manifolds = contact.manifolds;
                    for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
                    {
                        ref B3Manifold manifold = ref manifolds[manifoldIndex];
                        int pointCount = manifold.pointCount;
                        for (int pointIndex = 0; pointIndex < pointCount; ++pointIndex)
                        {
                            // Cache separation
                            ref B3ManifoldPoint mp = ref manifold.points[pointIndex];
                            mp.baseSeparation = mp.separation;
                        }
                    }
                }
            }
        }

        public static void b3AddNonTouchingContact(B3World world, B3Contact contact)
        {
            B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);
            B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            contact.colorIndex = B3_NULL_INDEX;
            contact.localIndex = set.contactIndices.count;
            b3Array_Push(ref set.contactIndices, contact.contactId);
        }

        public static void b3RemoveNonTouchingContact(B3World world, int setIndex, int localIndex)
        {
            B3SolverSet set = b3GetSolverSet(world, setIndex);
            int movedIndex = b3Array_RemoveSwap(ref set.contactIndices, localIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                int movedContactIndex = set.contactIndices.data[localIndex];
                B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactIndex);
                B3_ASSERT(movedContact.setIndex == setIndex);
                B3_ASSERT(movedContact.colorIndex == B3_NULL_INDEX);
                B3_ASSERT(movedContact.localIndex == movedIndex);
                movedContact.localIndex = localIndex;
            }
        }

        /// <summary>
        /// Narrow-phase collision
        /// </summary>
        public static void b3BeginCollide(B3StepContext context)
        {
            B3World world = context.world;

            B3_ASSERT(world.workerCount > 0);

            // Gather contacts from all the graph colors into a single array for easier parallel-for
            int touchingCount = 0;

            B3GraphColor[] graphColors = world.constraintGraph.colors;
            for (int i = 0; i < B3_GRAPH_COLOR_COUNT; ++i)
            {
                touchingCount += graphColors[i].convexContacts.count + graphColors[i].contacts.count;
            }

            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            int nonTouchingCount = awakeSet.contactIndices.count;

            int contactCount = touchingCount + nonTouchingCount;
            context.collideContactCount = contactCount;

            if (contactCount == 0)
            {
                return;
            }


            int[] contactIndices = b3StackAlloc<int>(world.stack, contactCount, "contact indices");

            int contactIndex = 0;
            for (int i = 0; i < B3_GRAPH_COLOR_COUNT; ++i)
            {
                B3GraphColor color = graphColors[i];
                int count = color.convexContacts.count;
                for (int j = 0; j < count; ++j)
                {
                    contactIndices[contactIndex] = color.convexContacts.data[j];
                    contactIndex += 1;
                }

                count = color.contacts.count;
                for (int j = 0; j < count; ++j)
                {
                    contactIndices[contactIndex] = color.contacts.data[j].contactId;
                    contactIndex += 1;
                }
            }

            B3_ASSERT(contactIndex == touchingCount);

            if (nonTouchingCount > 0)
            {
                Span<int> nonTouchingIndices = awakeSet.contactIndices.data;
                b3MemCpy<int>(contactIndices.AsSpan(touchingCount), nonTouchingIndices, nonTouchingCount);
            }

            context.awakeContactIndices = contactIndices;

            // Contact bit set on ids because contact pointers are unstable as they move between touching and not touching.
            int contactIdCapacity = b3GetIdCapacity(world.contactIdPool);
            for (int i = 0; i < world.workerCount; ++i)
            {
                B3TaskContext taskContext = world.taskContexts.data[i];
                b3SetBitCountAndClear(ref taskContext.contactStateBitSet, (uint)contactIdCapacity);
                taskContext.satCallCount = 0;
                taskContext.satCacheHitCount = 0;
                taskContext.recycledContactCount = 0;
                b3MemZero<int>(taskContext.manifoldCounts, 8);
            }

            // Task should take at least 40us on a 4GHz CPU (10K cycles)
            int minRange = 20;
            b3StageParallelFor(world, B3TaskType.b3_taskCollide, b3CollideTask, contactCount, minRange, context);
        }

        public static void b3EndCollide(B3StepContext context)
        {
            B3World world = context.world;

            if (context.collideContactCount == 0)
            {
                return;
            }

            b3StackFree(world.stack, context.awakeContactIndices);
            context.awakeContactIndices = null;

            // Serially update contact state
            // todo bring this zone together with island merge

            int satMultiplier = context.dt > 0.0f ? 1 : 0;

            // Bitwise OR all contact bits
            ref B3BitSet bitSet = ref world.taskContexts.data[0].contactStateBitSet;
            world.satCallCount = satMultiplier * world.taskContexts.data[0].satCallCount;
            world.satCacheHitCount = satMultiplier * world.taskContexts.data[0].satCacheHitCount;
            b3MemCpy<int>(world.manifoldCounts, world.taskContexts.data[0].manifoldCounts, B3_MAX_MANIFOLDS);

            for (int i = 1; i < world.workerCount; ++i)
            {
                b3InPlaceUnion(ref bitSet, world.taskContexts.data[i].contactStateBitSet);
                world.satCallCount += world.taskContexts.data[i].satCallCount;
                world.satCacheHitCount += world.taskContexts.data[i].satCacheHitCount;
                for (int j = 0; j < B3_MAX_MANIFOLDS; ++j)
                {
                    world.manifoldCounts[j] += world.taskContexts.data[i].manifoldCounts[j];
                }
            }

            // Release per-step overflow blocks and grow the backing capacity if last
            // step's demand exceeded it. Contact processing is the only consumer of
            // these arenas and is finished by this point.
            for (int i = 0; i < world.workerCount; ++i)
            {
                b3ArenaSync(world.taskContexts.data[i].arena);
            }

            int endEventArrayIndex = world.endEventArrayIndex;

            B3Shape[] shapes = world.shapes.data;
            ushort worldId = world.worldId;

            // Process contact state changes. Iterate over set bits
            for (uint k = 0; k < bitSet.blockCount; ++k)
            {
                ulong bits = bitSet.bits[(int)k];
                while (bits != 0)
                {
                    uint ctz = b3CTZ64(bits);
                    int contactId = (int)(64 * k + ctz);

                    B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                    B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);

                    B3Shape shapeA = shapes[contact.shapeIdA];
                    B3Shape shapeB = shapes[contact.shapeIdB];
                    B3ShapeId shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = worldId, generation = shapeA.generation };
                    B3ShapeId shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = worldId, generation = shapeB.generation };
                    B3ContactId contactFullId = new B3ContactId { index1 = contactId + 1, world0 = worldId, generation = contact.generation };
                    uint flags = contact.flags;

                    if ((flags & (uint)B3ContactFlags.b3_simDisjoint) != 0)
                    {
                        // Bounding boxes no longer overlap
                        b3DestroyContact(world, contact, false);
                        contact = null;
                    }
                    else if ((flags & (uint)B3ContactFlags.b3_simStartedTouching) != 0)
                    {
                        B3_ASSERT(contact.islandId == B3_NULL_INDEX);

                        if ((flags & (uint)B3ContactFlags.b3_contactEnableContactEvents) != 0)
                        {
                            B3ContactBeginTouchEvent @event = new B3ContactBeginTouchEvent { shapeIdA = shapeIdA, shapeIdB = shapeIdB, contactId = contactFullId };
                            b3Array_Push(ref world.contactBeginEvents, @event);
                        }

                        B3_ASSERT(contact.manifoldCount > 0);
                        B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);

                        // Link first because this wakes colliding bodies and ensures the body sims
                        // are in the correct place.
                        contact.flags &= ~(uint)B3ContactFlags.b3_simStartedTouching;
                        contact.flags |= (uint)B3ContactFlags.b3_contactTouchingFlag;
                        b3LinkContact(world, contact);

                        // Make sure these didn't change
                        B3_ASSERT(contact.colorIndex == B3_NULL_INDEX);

                        // Contact sim pointer may have become orphaned due to awake set growth,
                        // so I just need to refresh it.

                        int oldLocalIndex = contact.localIndex;

                        b3AddContactToGraph(world, contact);
                        b3RemoveNonTouchingContact(world, (int)B3SetType.b3_awakeSet, oldLocalIndex);
                    }
                    else if ((flags & (uint)B3ContactFlags.b3_simStoppedTouching) != 0)
                    {
                        contact.flags &= ~(uint)B3ContactFlags.b3_simStoppedTouching;
                        contact.flags &= ~(uint)B3ContactFlags.b3_contactTouchingFlag;

                        if ((contact.flags & (uint)B3ContactFlags.b3_contactEnableContactEvents) != 0)
                        {
                            B3ContactEndTouchEvent @event = new B3ContactEndTouchEvent { shapeIdA = shapeIdA, shapeIdB = shapeIdB, contactId = contactFullId };
                            b3Array_Push(ref world.contactEndEvents[endEventArrayIndex], @event);
                        }

                        B3_ASSERT(contact.manifoldCount == 0);

                        // Cache these here for the remove below
                        int colorIndex = contact.colorIndex;
                        int localIndex = contact.localIndex;

                        b3UnlinkContact(world, contact);
                        int bodyIdA = contact.edges[0].bodyId;
                        int bodyIdB = contact.edges[1].bodyId;

                        b3AddNonTouchingContact(world, contact);

                        bool isMeshContact = (contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0;
                        b3RemoveContactFromGraph(world, bodyIdA, bodyIdB, colorIndex, localIndex, isMeshContact);
                        contact = null;
                    }

                    // Clear the smallest set bit
                    bits = bits & (bits - 1);
                }
            }

            b3ValidateSolverSets(world);
            b3ValidateContacts(world);
        }

        public static void b3PrepareStepContext(B3World world, B3StepContext context)
        {
            float timeStep = context.dt;
            context.subStepCount = b3MaxInt(1, context.subStepCount);

            if (timeStep > 0.0f)
            {
                context.inv_dt = 1.0f / timeStep;
                context.h = timeStep / context.subStepCount;
                context.inv_h = context.subStepCount * context.inv_dt;
            }
            else
            {
                context.inv_dt = 0.0f;
                context.h = 0.0f;
                context.inv_h = 0.0f;
            }

            world.inv_h = context.inv_h;
            world.inv_dt = context.inv_dt;

            // Hertz values get reduced for large time steps
            float contactHertz = b3MinFloat(world.contactHertz, 0.125f * context.inv_h);
            context.contactSoftness = b3MakeSoft(contactHertz, world.contactDampingRatio, context.h);
            context.staticSoftness = b3MakeSoft(2.0f * contactHertz, 0.5f * world.contactDampingRatio, context.h);

            context.maxLinearVelocity = world.maxLinearSpeed;
            context.enableWarmStarting = world.enableWarmStarting;
        }

        public static B3TaskBatch b3MakeTaskBatch(B3StepContext context)
        {
            int deferredCount = context.batchTaskBase == 0 && context.tasks[0].deferred ? 1 : 0;
            b3AtomicStoreInt(ref context.pendingCount, context.batchTaskCount - deferredCount);

            return new B3TaskBatch
            {
                tasks = new B3Slice<B3Task>(context.tasks, context.batchTaskBase),
                count = context.batchTaskCount,
                joinTasks = context.joinTree ? context.tasks : default(B3Slice<B3Task>),
                joinCount = context.joinTree ? 1 : 0,
            };
        }

        public static void b3LaunchTreeTask(B3StepContext context, bool deferred)
        {
            B3_ASSERT(context.treeStaged && context.treeLaunched == false);
            context.batchTaskBase = 0;
            context.batchTaskCount += 1;
            context.treeLaunched = true;

            if (deferred == false)
            {
                context.tasks[0].deferred = false;
                b3AtomicStoreInt(ref context.treePending, 0);
            }
        }

        public static void b3JoinTreeTask(B3StepContext context)
        {
            if (context.treeStaged)
            {
                B3_ASSERT(b3AtomicLoadInt(ref context.treePending) == 0);
                context.treeStaged = false;
                b3ValidateNoMoved(context.world.broadPhase);
            }
        }

        public static void b3EnterSensors(B3World world, B3StepContext context)
        {
            context.phase = B3StepPhase.b3_stepSensors;
            context.sensorTicks = b3GetTicks();
            b3BeginSensors(world);
        }

        public static void b3EndStep(B3World world)
        {
            B3StepContext context = world.stepContext;
            B3_ASSERT(context.treeStaged == false);

            world.profile.step = b3GetMilliseconds(context.stepTicks);

            B3_ASSERT(world.stack.allocation == 0);

            // Ensure stack is large enough
            b3GrowStack(world.stack);

            // Swap end event array buffers
            world.endEventArrayIndex = 1 - world.endEventArrayIndex;
            b3Array_Clear(ref world.sensorEndEvents[world.endEventArrayIndex]);
            b3Array_Clear(ref world.contactEndEvents[world.endEventArrayIndex]);


            context.phase = B3StepPhase.b3_stepIdle;
            world.locked = false;
        }

        public static B3TaskBatch b3AdvanceStep(B3World world)
        {
            B3StepContext context = world.stepContext;

            for (; ; )
            {
                b3ResetTaskBatch(context);

                switch (context.phase)
                {
                    case B3StepPhase.b3_stepBegin:
                        context.phase = B3StepPhase.b3_stepCrossPairs;
                        context.pairTicks = b3GetTicks();
                        context.pairsUpdated = b3BeginPairs(world);
                        break;

                    case B3StepPhase.b3_stepCrossPairs:
                        context.phase = B3StepPhase.b3_stepSelfPairs;
                        if (context.pairsUpdated)
                        {
                            b3StageSelfPairs(world);
                        }
                        break;

                    case B3StepPhase.b3_stepSelfPairs:
                        if (context.pairsUpdated)
                        {
                            b3EndPairs(world);
                        }
                        world.profile.pairs = b3GetMilliseconds(context.pairTicks);

                        b3PrepareStepContext(world, context);

                        context.phase = B3StepPhase.b3_stepCollide;
                        context.collideTicks = b3GetTicks();
                        context.solveSkipped = (context.dt > 0.0f) == false || b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).bodySims.count == 0;

                        b3BeginCollide(context);

                        if (context.treeStaged && (context.batchTaskCount > 0 || context.solveSkipped))
                        {
                            b3LaunchTreeTask(context, context.solveSkipped == false);
                        }
                        break;

                    case B3StepPhase.b3_stepCollide:
                        b3EndCollide(context);
                        world.profile.collide = b3GetMilliseconds(context.collideTicks);

                        // Integrate velocities, solve velocity constraints, and integrate positions.
                        if (context.dt > 0.0f)
                        {
                            context.phase = B3StepPhase.b3_stepSolve;
                            context.solveTicks = b3GetTicks();
                            if (b3BeginSolve(world, context))
                            {
                                B3_ASSERT(context.solveSkipped == false);
                                if (context.treeStaged)
                                {
                                    if (context.treeLaunched)
                                    {
                                        context.joinTree = true;
                                    }
                                    else
                                    {
                                        b3LaunchTreeTask(context, false);
                                    }
                                }
                                break;
                            }

                            world.profile.solve = b3GetMilliseconds(context.solveTicks);
                        }

                        B3_ASSERT(context.solveSkipped);
                        b3JoinTreeTask(context);
                        b3EnterSensors(world, context);
                        break;

                    case B3StepPhase.b3_stepSolve:
                        b3JoinTreeTask(context);
                        context.phase = B3StepPhase.b3_stepFinalize;
                        b3BeginFinalize(world, context);
                        break;

                    case B3StepPhase.b3_stepFinalize:
                        context.phase = B3StepPhase.b3_stepBullets;
                        b3BeginBullets(world, context);
                        break;

                    case B3StepPhase.b3_stepBullets:
                        b3EndBullets(world, context);
                        world.profile.solve = b3GetMilliseconds(context.solveTicks);
                        b3EnterSensors(world, context);
                        break;

                    case B3StepPhase.b3_stepSensors:
                        b3EndSensors(world);
                        world.profile.sensors = b3GetMilliseconds(context.sensorTicks);
                        b3EndStep(world);
                        return new B3TaskBatch();

                    default:
                        B3_ASSERT(false);
                        return new B3TaskBatch();
                }

                if (context.batchTaskCount > 0)
                {
                    return b3MakeTaskBatch(context);
                }
            }
        }

        public static B3TaskBatch b3StartStep(B3World world, B3WorldId worldId, float timeStep, int subStepCount, bool signalSemaphores)
        {
            // Record step inputs before simulation runs
            // Clear debug buffers
            for (int i = 0; i < world.workerCount; ++i)
            {
                world.taskContexts.data[i].pointCount = 0;
                world.taskContexts.data[i].lineCount = 0;
            }

            // Prepare to capture events
            // Ensure user does not access stale data if there is an early return
            b3Array_Clear(ref world.bodyMoveEvents);
            b3Array_Clear(ref world.sensorBeginEvents);
            b3Array_Clear(ref world.contactBeginEvents);
            b3Array_Clear(ref world.contactHitEvents);
            b3Array_Clear(ref world.jointEvents);

            world.profile = new B3Profile();

            world.locked = true;

            B3StepContext context = world.stepContext;
            B3Semaphore batchSemaphore = context.batchSemaphore;
            B3Semaphore treeSemaphore = context.treeSemaphore;
            context.CopyFrom(new B3StepContext());
            context.batchSemaphore = batchSemaphore;
            context.treeSemaphore = treeSemaphore;
            context.signalSemaphores = signalSemaphores;
            B3_ASSERT(signalSemaphores == false || (batchSemaphore != null && treeSemaphore != null));

            context.world = world;
            context.dt = timeStep;
            context.subStepCount = subStepCount;
            context.phase = B3StepPhase.b3_stepBegin;
            context.stepTicks = b3GetTicks();

            {
                ref B3Capacity c = ref world.maxCapacity;
                c.staticShapeCount = b3MaxInt(c.staticShapeCount, world.broadPhase.trees[(int)B3BodyType.b3_staticBody].proxyCount);
                c.dynamicShapeCount = b3MaxInt(c.dynamicShapeCount, world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody].proxyCount);

                int staticBodyCount = b3GetSolverSet(world, (int)B3SetType.b3_staticSet).bodySims.count;
                c.staticBodyCount = b3MaxInt(c.staticBodyCount, staticBodyCount);

                // this includes kinematic bodies
                int totalBodyCount = b3GetIdCount(world.bodyIdPool);
                c.dynamicBodyCount = b3MaxInt(c.dynamicBodyCount, totalBodyCount - staticBodyCount);

                int totalContactCount = b3GetIdCount(world.contactIdPool);
                c.contactCount = b3MaxInt(c.contactCount, totalContactCount);
            }

            return b3AdvanceStep(world);
        }

        public static B3TaskBatch b3ContinueStepInternal(B3World world)
        {
            B3StepContext context = world.stepContext;
            B3_ASSERT(b3AtomicLoadInt(ref context.pendingCount) == 0);
            B3_ASSERT(context.joinTree == false || b3AtomicLoadInt(ref context.treePending) == 0);
            return b3AdvanceStep(world);
        }

        public static void b3RunTaskBatch(B3StepDriver driver, B3TaskBatch batch)
        {
            B3World world = driver.world;
            object userContext = world.userTaskContext;

            B3FixedArray34<object> handles = default;
            bool waitBatch = false;
            int lastIndex = batch.count - 1;
            B3_ASSERT(0 <= lastIndex && lastIndex < B3_STEP_TASK_CAPACITY);

            for (int i = 0; i < lastIndex; ++i)
            {
                ref readonly B3Task task = ref batch.tasks[i];
                object handle = null;
                if (driver.enqueueCount < B3_MAX_TASKS)
                {
                    handle = world.enqueueTaskFcn(task.fcn, task.context, userContext, task.type);
                    driver.enqueueCount += 1;
                }
                else
                {
                    task.fcn(task.context);
                }

                if (task.deferred)
                {
                    B3_ASSERT(driver.treeTask == null);
                    driver.treeTask = handle;
                    handles[i] = null;
                }
                else
                {
                    handles[i] = handle;
                    waitBatch = true;
                }
            }

            ref readonly B3Task lastTask = ref batch.tasks[lastIndex];
            waitBatch = waitBatch || lastTask.deferred == false;
            lastTask.fcn(lastTask.context);

            if (driver.useFinish)
            {
                for (int i = 0; i < lastIndex; ++i)
                {
                    if (handles[i] != null)
                    {
                        world.finishTaskFcn(handles[i], userContext);
                    }
                }
            }
            else if (waitBatch)
            {
                b3WaitSemaphore(world.stepContext.batchSemaphore);
            }

            if (batch.joinCount > 0)
            {
                if (driver.useFinish)
                {
                    if (driver.treeTask != null)
                    {
                        world.finishTaskFcn(driver.treeTask, userContext);
                    }
                }
                else
                {
                    b3WaitSemaphore(world.stepContext.treeSemaphore);
                }

                driver.treeTask = null;
            }
        }

        /// <summary>
        /// Simulate a world for one time step. This performs collision detection, integration, and
        /// constraint solution. A time step of zero runs the broad-phase and collision, but skips the
        /// solver. So you can still get contact and sensor events.
        /// @param worldId The world to simulate
        /// @param timeStep The amount of time to simulate, this should be a fixed number. Usually 1/60.
        /// @param subStepCount The number of sub-steps, increasing the sub-step count can increase
        /// accuracy. Usually 4.
        /// </summary>
        public static void b3World_Step(B3WorldId worldId, float timeStep, int subStepCount)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(timeStep)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            if (world.useScheduler)
            {
                if (world.scheduler == null)
                {
                    world.scheduler = b3CreateScheduler(world.workerCount);
                    world.userTaskContext = world.scheduler;
                }

                b3ResetScheduler(world.scheduler);
            }

            B3StepDriver driver = new B3StepDriver { world = world, useFinish = world.finishTaskFcn != null };

            B3TaskBatch batch = b3StartStep(world, worldId, timeStep, subStepCount, driver.useFinish == false);
            while (batch.count > 0)
            {
                switch (world.stepContext.phase)
                {
                    case B3StepPhase.b3_stepCrossPairs:
                    case B3StepPhase.b3_stepSelfPairs:
                        {
                            b3RunTaskBatch(driver, batch);
                        }
                        break;

                    case B3StepPhase.b3_stepCollide:
                        {
                            b3RunTaskBatch(driver, batch);
                        }
                        break;

                    case B3StepPhase.b3_stepSolve:
                        {
                            b3RunTaskBatch(driver, batch);
                        }
                        break;

                    case B3StepPhase.b3_stepFinalize:
                        {
                            b3RunTaskBatch(driver, batch);
                        }
                        break;

                    case B3StepPhase.b3_stepBullets:
                        {
                            b3RunTaskBatch(driver, batch);
                        }
                        break;

                    case B3StepPhase.b3_stepSensors:
                        {
                            b3RunTaskBatch(driver, batch);
                        }
                        break;

                    default:
                        B3_ASSERT(false);
                        break;
                }

                batch = b3ContinueStepInternal(world);
            }

            B3_ASSERT(driver.treeTask == null);
            world.stepContext.enqueueCount = driver.enqueueCount;
        }

        /// <summary>
        /// The pull model for tasking. Instead of getting task callbacks from b3World_Step you can call
        /// this to kick off a step and get an array of tasks to execute.
        /// </summary>
        public static B3TaskBatch b3World_BeginStep(B3WorldId worldId, float timeStep, int subStepCount)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(timeStep)) == false)
            {
                return new B3TaskBatch();
            }

            B3World world = b3GetWorldFromId(worldId);
            B3_ASSERT(world.locked == false);
            if (world.locked)
            {
                return new B3TaskBatch();
            }

            return b3StartStep(world, worldId, timeStep, subStepCount, false);
        }

        /// <summary>
        /// Call this after executing each task batch. The step is done when the batch is empty.
        /// </summary>
        public static B3TaskBatch b3World_ContinueStep(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            B3StepContext context = world.stepContext;
            B3_ASSERT(world.locked && context.phase != B3StepPhase.b3_stepIdle);
            if (context.phase == B3StepPhase.b3_stepIdle)
            {
                return new B3TaskBatch();
            }

            return b3ContinueStepInternal(world);
        }

        public static bool DrawQueryCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;


            DrawContext drawContext = (DrawContext)context;
            B3World world = drawContext.world;
            B3DebugDraw draw = drawContext.draw;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
            B3_ASSERT(shape.id == shapeId);

            b3SetBit(ref world.debugBodySet, (uint)shape.bodyId);

            if (draw.drawShapes)
            {
                B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
                ref B3BodySim bodySim = ref b3GetBodySim(world, body);

                B3HexColor color = default;

                ref readonly B3SurfaceMaterial surfaceMaterial = ref b3GetShapeMaterials(shape)[0];
                if (surfaceMaterial.customColor != 0)
                {
                    // May already carry a packed material preset, pass through unchanged
                    color = (B3HexColor)surfaceMaterial.customColor;
                }
                else
                {
                    // Hue carries the state, material carries its energy. Calm matte for the
                    // resting masses, glossy for fast bodies, metallic for the driven kinematic.
                    // Diagnostic states keep a saturated hue and the default material so they pop.
                    B3HexColor rgb = default;
                    B3DebugMaterial material = B3DebugMaterial.b3_debugMaterialDefault;

                    if (body.type == B3BodyType.b3_dynamicBody && body.mass == 0.0f)
                    {
                        // Bad body
                        rgb = B3HexColor.b3_colorRed;
                    }
                    else if (body.setIndex == (int)B3SetType.b3_disabledSet)
                    {
                        rgb = B3HexColor.b3_colorSlateGray;
                    }
                    else if (shape.sensorIndex != B3_NULL_INDEX)
                    {
                        rgb = B3HexColor.b3_colorWheat;
                    }
                    else if ((bodySim.flags & (uint)B3BodyFlags.b3_hadTimeOfImpact) != 0)
                    {
                        rgb = B3HexColor.b3_colorLime;
                    }
                    else if ((bodySim.flags & (uint)B3BodyFlags.b3_isBullet) != 0 && body.setIndex == (int)B3SetType.b3_awakeSet)
                    {
                        rgb = B3HexColor.b3_colorTurquoise;
                    }
                    else if ((body.flags & (uint)B3BodyFlags.b3_isSpeedCapped) != 0)
                    {
                        rgb = B3HexColor.b3_colorYellow;
                    }
                    else if ((bodySim.flags & (uint)B3BodyFlags.b3_isFast) != 0)
                    {
                        rgb = B3HexColor.b3_colorOrange;
                        material = B3DebugMaterial.b3_debugMaterialGlossy;
                    }
                    else if (body.type == B3BodyType.b3_staticBody)
                    {
                        rgb = B3HexColor.b3_colorDarkGray;
                        material = B3DebugMaterial.b3_debugMaterialMatte;
                    }
                    else if (body.type == B3BodyType.b3_kinematicBody)
                    {
                        if (body.setIndex == (int)B3SetType.b3_awakeSet)
                        {
                            rgb = B3HexColor.b3_colorSteelBlue;
                            material = B3DebugMaterial.b3_debugMaterialMetallic;
                        }
                        else
                        {
                            rgb = B3HexColor.b3_colorLightSteelBlue;
                            material = B3DebugMaterial.b3_debugMaterialMatte;
                        }
                    }
                    else if (body.setIndex == (int)B3SetType.b3_awakeSet)
                    {
                        rgb = B3HexColor.b3_colorTan;
                        material = B3DebugMaterial.b3_debugMaterialSoft;
                    }
                    else
                    {
                        rgb = B3HexColor.b3_colorLightSlateGray;
                        material = B3DebugMaterial.b3_debugMaterialDead;
                    }

                    color = (B3HexColor)b3MakeDebugColor(rgb, material);
                }

                if (shape.userShape == null && world.createDebugShape != null)
                {
                    B3DebugShape debugShape = new B3DebugShape();
                    debugShape.shapeId = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = shape.generation };
                    debugShape.type = shape.type;

                    switch (shape.type)
                    {
                        case B3ShapeType.b3_capsuleShape:
                            debugShape.capsule = new[] { shape.us.capsule };
                            shape.userShape = world.createDebugShape(debugShape, world.userDebugShapeContext);
                            break;

                        case B3ShapeType.b3_compoundShape:
                            debugShape.compound = shape.us.compound;
                            shape.userShape = world.createDebugShape(debugShape, world.userDebugShapeContext);
                            break;

                        case B3ShapeType.b3_heightShape:
                            debugShape.heightField = shape.us.heightField;
                            shape.userShape = world.createDebugShape(debugShape, world.userDebugShapeContext);
                            break;

                        case B3ShapeType.b3_hullShape:
                            debugShape.hull = shape.us.hull;
                            shape.userShape = world.createDebugShape(debugShape, world.userDebugShapeContext);
                            break;

                        case B3ShapeType.b3_meshShape:
                            debugShape.mesh = new[] { shape.us.mesh };
                            shape.userShape = world.createDebugShape(debugShape, world.userDebugShapeContext);
                            break;

                        case B3ShapeType.b3_sphereShape:
                            debugShape.sphere = new[] { shape.us.sphere };
                            shape.userShape = world.createDebugShape(debugShape, world.userDebugShapeContext);
                            break;

                        default:
                            B3_ASSERT(false);
                            break;
                    }
                }

                if (shape.userShape != null)
                {
                    draw.DrawShapeFcn(shape.userShape, bodySim.transform, color, draw.context);
                }
            }

            if (draw.drawBounds)
            {
                draw.DrawBoundsFcn(world.fatAABBs.data[shapeId], B3HexColor.b3_colorGold, draw.context);
            }

            return true;
        }

        /// <summary>
        /// Call this to draw shapes and other debug draw data
        /// </summary>
        public static void b3World_Draw(B3WorldId worldId, B3DebugDraw draw, ulong maskBits)
        {
            if (B3_CHECK_INPUT(b3IsValidAABB(draw.drawingBounds)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            float lengthScale = b3GetLengthUnitsPerMeter();
            float axisScale = 0.3f * lengthScale;
            B3HexColor farColor = B3HexColor.b3_colorDarkBlue;
            B3HexColor speculativeColor = B3HexColor.b3_colorBlue;
            B3HexColor addColor = B3HexColor.b3_colorLimeGreen;
            B3HexColor persistColor = B3HexColor.b3_colorLightBlue;
            // b3HexColor normalColors[3] = { b3_colorLightGray, b3_colorLightSalmon, b3_colorLightSeaGreen };
            B3HexColor impulseColor = B3HexColor.b3_colorMagenta;
            B3HexColor frictionColor = B3HexColor.b3_colorYellow;

            Span<B3HexColor> graphColors = [B3HexColor.b3_colorRed, B3HexColor.b3_colorOrange, B3HexColor.b3_colorYellow, B3HexColor.b3_colorGreen, B3HexColor.b3_colorCyan, B3HexColor.b3_colorBlue, B3HexColor.b3_colorViolet, B3HexColor.b3_colorPink, B3HexColor.b3_colorChocolate, B3HexColor.b3_colorGoldenRod, B3HexColor.b3_colorCoral, B3HexColor.b3_colorRosyBrown, B3HexColor.b3_colorAqua, B3HexColor.b3_colorPeru, B3HexColor.b3_colorLime, B3HexColor.b3_colorGold, B3HexColor.b3_colorPlum, B3HexColor.b3_colorSnow, B3HexColor.b3_colorTeal, B3HexColor.b3_colorKhaki, B3HexColor.b3_colorSalmon, B3HexColor.b3_colorPeachPuff, B3HexColor.b3_colorHoneyDew, B3HexColor.b3_colorBlack];

            int bodyCapacity = b3GetIdCapacity(world.bodyIdPool);
            b3SetBitCountAndClear(ref world.debugBodySet, (uint)bodyCapacity);

            int jointCapacity = b3GetIdCapacity(world.jointIdPool);
            b3SetBitCountAndClear(ref world.debugJointSet, (uint)jointCapacity);

            int contactCapacity = b3GetIdCapacity(world.contactIdPool);
            b3SetBitCountAndClear(ref world.debugContactSet, (uint)contactCapacity);

            int islandCapacity = b3GetIdCapacity(world.islandIdPool);
            b3SetBitCountAndClear(ref world.debugIslandSet, (uint)islandCapacity);

            DrawContext drawContext = new DrawContext { world = world, draw = draw };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                b3DynamicTree_Query(world.broadPhase.trees[i], draw.drawingBounds, maskBits, false, DrawQueryCallback, drawContext);
            }

            uint wordCount = world.debugBodySet.blockCount;
            Span<ulong> bits = world.debugBodySet.bits;
            for (uint wordIndex = 0; wordIndex < wordCount; ++wordIndex)
            {
                ulong word = bits[(int)wordIndex];
                while (word != 0)
                {
                    uint ctz = b3CTZ64(word);
                    int bodyId = (int)(64 * wordIndex + ctz);

                    B3Body body = b3Array_Get(ref world.bodies, bodyId);
                    ref B3BodySim bodySim = ref b3GetBodySim(world, body);

                    if (draw.drawBodyNames && body.nameId != B3_NULL_NAME)
                    {
                        Vector3 offset2 = new Vector3(0.05f, 0.05f, 0.05f);
                        B3WorldTransform transform = new B3WorldTransform { p = bodySim.center, q = bodySim.transform.q };
                        B3Pos p = b3TransformWorldPoint(transform, offset2);
                        string name = b3FindName(world.names, body.nameId);
                        if (name != null)
                        {
                            draw.DrawStringFcn(p, name, B3HexColor.b3_colorWhite, draw.context);
                        }
                    }

                    if (draw.drawMass)
                    {
                        B3WorldTransform transform = new B3WorldTransform { p = bodySim.center, q = bodySim.transform.q };
                        draw.DrawTransformFcn(transform, draw.context);

                        if (body.type == B3BodyType.b3_dynamicBody)
                        {
                            Vector3 offset3 = new Vector3(0.05f, 0.05f, 0.05f);
                            B3Pos p = b3TransformWorldPoint(transform, offset3);
                            string buffer2;
                            buffer2 = $"{body.mass:F2}";
                            draw.DrawStringFcn(p, buffer2, B3HexColor.b3_colorWhite, draw.context);
                        }
                    }

                    if (draw.drawSleep)
                    {
                        ref B3BodyState bodyState = ref b3GetBodyState(world, body);

                        if (!Unsafe.IsNullRef(ref bodyState))
                        {
                            Span<B3HexColor> colors = [B3HexColor.b3_colorBlue, B3HexColor.b3_colorSkyBlue, B3HexColor.b3_colorOrange, B3HexColor.b3_colorRed];

                            B3HexColor color = B3HexColor.b3_colorBlack;
                            if (body.sleepThreshold > 0.0f)
                            {
                                float ratio = body.sleepVelocity / body.sleepThreshold;
                                int index = b3ClampInt((int)ratio, 0, 3);
                                color = colors[index];
                            }

                            B3Pos center = bodySim.center;
                            draw.DrawPointFcn(center, 10.0f, color, draw.context);

                            Vector3 offset4 = new Vector3(0.1f, 0.1f, 0.1f);
                            B3Pos p = b3OffsetPos(center, offset4);

                            string buffer3;
                            buffer3 = $"  {body.sleepVelocity:F3}";
                            draw.DrawStringFcn(p, buffer3, color, draw.context);
                        }
                    }

                    if (draw.drawJoints)
                    {
                        int jointKey = body.headJointKey;
                        while (jointKey != B3_NULL_INDEX)
                        {
                            int jointId = jointKey >> 1;
                            int edgeIndex = jointKey & 1;
                            B3Joint joint = b3Array_Get(ref world.joints, jointId);

                            // avoid double draw
                            if (b3GetBit(world.debugJointSet, (uint)jointId) == false)
                            {
                                b3DrawJoint(draw, world, joint);
                                b3SetBit(ref world.debugJointSet, (uint)jointId);
                            }

                            jointKey = joint.edges[edgeIndex].nextKey;
                        }
                    }

                    float speculativeDistance = B3_SPECULATIVE_DISTANCE;
                    if (draw.drawContacts && body.type == B3BodyType.b3_dynamicBody && body.setIndex == (int)B3SetType.b3_awakeSet)
                    {
                        int contactKey = body.headContactKey;
                        while (contactKey != B3_NULL_INDEX)
                        {
                            int contactId = contactKey >> 1;
                            int edgeIndex = contactKey & 1;
                            B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                            contactKey = contact.edges[edgeIndex].nextKey;

                            if (contact.setIndex != (int)B3SetType.b3_awakeSet || contact.colorIndex == B3_NULL_INDEX)
                            {
                                continue;
                            }

                            // avoid double draw
                            if (b3GetBit(world.debugContactSet, (uint)contactId) == false)
                            {
                                B3Body bodyA = b3Array_Get(ref world.bodies, contact.edges[0].bodyId);
                                ref B3BodySim bodySimA = ref b3GetBodySim(world, bodyA);
                                B3Body bodyB = b3Array_Get(ref world.bodies, contact.edges[1].bodyId);
                                ref B3BodySim bodySimB = ref b3GetBodySim(world, bodyB);

                                ReadOnlySpan<B3Manifold> manifolds = contact.manifolds;
                                for (int manifoldIndex = 0; manifoldIndex < contact.manifoldCount; ++manifoldIndex)
                                {
                                    ref readonly B3Manifold manifold = ref manifolds[manifoldIndex];
                                    B3_ASSERT(manifold.pointCount > 0);

                                    Vector3 normal = manifold.normal;

                                    // Average the anchors not the world points so the friction center stays exact far from the origin
                                    B3Pos contactCenter = draw.drawAnchorA ? bodySimA.center : bodySimB.center;
                                    Vector3 frictionAnchor = b3Vec3_zero;
                                    float totalWeight = 0.0f;
                                    float invTau = 1.0f / B3_SPECULATIVE_DISTANCE;

                                    ReadOnlySpan<B3ManifoldPoint> points = manifold.points;
                                    for (int pointIndex = 0; pointIndex < manifold.pointCount; ++pointIndex)
                                    {
                                        ref readonly B3ManifoldPoint mp = ref points[pointIndex];

                                        string buffer4;

                                        Vector3 anchor = draw.drawAnchorA ? mp.anchorA : mp.anchorB;
                                        B3Pos p = b3OffsetPos(contactCenter, anchor);

                                        // See similar friction anchor weights in b3PrepareContacts_Mesh.
                                        float weight = b3ClampFloat(2.0f - mp.separation * invTau, B3_MIN_FRICTION_WEIGHT, 1.0f);
                                        frictionAnchor = b3MulAdd(frictionAnchor, weight, anchor);
                                        totalWeight += weight;

                                        if (draw.drawContactNormals)
                                        {
                                            B3Pos p1 = p;
                                            B3Pos p2 = b3OffsetPos(p1, b3MulSV(axisScale, normal));
                                            draw.DrawSegmentFcn(p1, p2, B3HexColor.b3_colorLightGray, draw.context);

                                            buffer4 = $"   {100.0f * mp.separation:F2}";
                                            draw.DrawStringFcn(p, buffer4, B3HexColor.b3_colorWhite, draw.context);
                                        }
                                        else if (draw.drawContactForces)
                                        {
                                            // Hack inv_dt for single step debugging
                                            float inv_dt = world.inv_dt > 0.0f ? world.inv_dt : 60.0f;
                                            float force = mp.totalNormalImpulse * inv_dt;
                                            B3Pos p1 = p;
                                            B3Pos p2 = b3OffsetPos(p1, b3MulSV(draw.forceScale * force, normal));
                                            draw.DrawSegmentFcn(p1, p2, impulseColor, draw.context);
                                            buffer4 = $"  {force:F1}";
                                            draw.DrawStringFcn(p1, buffer4, B3HexColor.b3_colorWhite, draw.context);
                                        }
                                        else if (draw.drawContactFeatures)
                                        {
                                            buffer4 = $"   {mp.featureId:X}";
                                            draw.DrawStringFcn(p, buffer4, B3HexColor.b3_colorWhite, draw.context);
                                        }

                                        if (draw.drawGraphColors)
                                        {
                                            // graph color
                                            float pointSize = contact.colorIndex == B3_OVERFLOW_INDEX ? 15.0f : 10.0f;
                                            draw.DrawPointFcn(p, pointSize, graphColors[contact.colorIndex], draw.context);
                                            // g_draw.DrawString(point->position, "%d", point->color);
                                        }
                                        else if (mp.persisted == false)
                                        {
                                            // Add
                                            draw.DrawPointFcn(p, 20.0f, addColor, draw.context);
                                        }
                                        else if (mp.separation > speculativeDistance)
                                        {
                                            // Speculative
                                            draw.DrawPointFcn(p, 10.0f, farColor, draw.context);
                                        }
                                        else if (mp.separation > 0.0f)
                                        {
                                            // Speculative
                                            draw.DrawPointFcn(p, 10.0f, speculativeColor, draw.context);
                                        }
                                        else
                                        {
                                            // Persist
                                            draw.DrawPointFcn(p, 10.0f, persistColor, draw.context);
                                        }
                                    }

                                    if (draw.drawContactForces)
                                    {
                                        // Hack inv_dt for single step debugging
                                        float inv_dt = world.inv_dt > 0.0f ? world.inv_dt : 60.0f;
                                        frictionAnchor = b3MulSV(1.0f / totalWeight, frictionAnchor);
                                        B3Pos p1 = b3OffsetPos(contactCenter, frictionAnchor);
                                        Vector3 frictionForce = b3MulSV(0.5f * inv_dt, manifold.frictionImpulse);
                                        B3Pos p2 = b3OffsetPos(p1, b3MulSV(draw.forceScale, frictionForce));
                                        draw.DrawSegmentFcn(p1, p2, frictionColor, draw.context);
                                        draw.DrawPointFcn(p1, 5.0f, frictionColor, draw.context);

                                        p1 = b3OffsetPos(p1, b3MulSV(0.05f * lengthScale, normal));
                                        string buffer5;
                                        buffer5 = $"{b3Length(frictionForce):F2}";
                                        draw.DrawStringFcn(p1, buffer5, B3HexColor.b3_colorWhite, draw.context);
                                    }
                                }

                                b3SetBit(ref world.debugContactSet, (uint)contactId);
                            }

                            contactKey = contact.edges[edgeIndex].nextKey;
                        }
                    }

                    if (draw.drawIslands)
                    {
                        int islandId = body.islandId;
                        if (islandId != B3_NULL_INDEX && b3GetBit(world.debugIslandSet, (uint)islandId) == false)
                        {
                            B3Island island = world.islands.data[islandId];
                            if (island.setIndex == B3_NULL_INDEX)
                            {
                                continue;
                            }

                            int shapeCount = 0;
                            B3AABB aabb = new B3AABB
                            {
                                lowerBound = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue),
                                upperBound = new Vector3(-float.MaxValue, -float.MaxValue, -float.MaxValue),
                            };

                            for (int b = 0; b < island.bodies.count; ++b)
                            {
                                int islandBodyId = island.bodies.data[b];
                                B3Body islandBody = b3Array_Get(ref world.bodies, islandBodyId);
                                int shapeId = islandBody.headShapeId;
                                while (shapeId != B3_NULL_INDEX)
                                {
                                    B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                                    aabb = b3AABB_Union(aabb, world.fatAABBs.data[shapeId]);
                                    shapeCount += 1;
                                    shapeId = shape.nextShapeId;
                                }
                            }

                            if (shapeCount > 0)
                            {
                                draw.DrawBoundsFcn(aabb, B3HexColor.b3_colorOrangeRed, draw.context);
                            }

                            b3SetBit(ref world.debugIslandSet, (uint)islandId);
                        }
                    }

                    // Clear the smallest set bit
                    word = word & (word - 1);
                }
            }

            string buffer;
            float lengthUnits = b3GetLengthUnitsPerMeter();
            Vector3 offset = new Vector3(0.002f * lengthUnits, 0.002f * lengthUnits, 0.002f * lengthUnits);
            for (int i = 0; i < world.workerCount; ++i)
            {
                int pointCount = world.taskContexts.data[i].pointCount;
                Span<B3DebugPoint> points = world.taskContexts.data[i].points;
                for (int j = 0; j < pointCount; ++j)
                {
                    ref B3DebugPoint point = ref points[j];
                    B3Pos p = point.p;
                    draw.DrawPointFcn(p, 5.0f, point.color, draw.context);
                    buffer = $"   {point.label}, {point.value:F2}";
                    B3Pos ps = b3OffsetPos(p, offset);
                    draw.DrawStringFcn(ps, buffer, point.color, draw.context);
                }

                int lineCount = world.taskContexts.data[i].lineCount;
                Span<B3DebugLine> lines = world.taskContexts.data[i].lines;
                for (int j = 0; j < lineCount; ++j)
                {
                    ref B3DebugLine line = ref lines[j];
                    B3Pos p1 = line.p1;
                    B3Pos p2 = line.p2;
                    draw.DrawSegmentFcn(p1, p2, line.color, draw.context);
                    draw.DrawPointFcn(p1, 10.0f, line.color, draw.context);
                    buffer = $"{line.label}";
                    B3Pos ps = b3OffsetPos(p1, offset);
                    draw.DrawStringFcn(ps, buffer, line.color, draw.context);
                }
            }
        }

        /// <summary>
        /// Get the world's bounds. This is the bounding box that covers the current simulation. May have a
        /// small amount of padding.
        /// </summary>
        public static B3AABB b3World_GetBounds(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3AABB();
            }

            B3AABB worldBounds = default;
            bool haveBounds = false;

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                B3DynamicTree tree = world.broadPhase.trees[i];
                if (b3DynamicTree_GetProxyCount(tree) == 0)
                {
                    continue;
                }

                B3AABB bounds = b3DynamicTree_GetRootBounds(world.broadPhase.trees[i]);

                if (haveBounds)
                {
                    worldBounds = b3AABB_Union(worldBounds, bounds);
                }
                else
                {
                    worldBounds = bounds;
                    haveBounds = true;
                }
            }

            return worldBounds;
        }

        /// <summary>
        /// Get the body events for the current time step. The event data is transient. Do not store a
        /// reference to this data.
        /// </summary>
        public static B3BodyEvents b3World_GetBodyEvents(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3BodyEvents();
            }

            int count = world.bodyMoveEvents.count;
            B3BodyEvents events = new B3BodyEvents { moveEvents = world.bodyMoveEvents.data, moveCount = count };
            return events;
        }

        /// <summary>
        /// Get sensor events for the current time step. The event data is transient. Do not store a
        /// reference to this data.
        /// </summary>
        public static B3SensorEvents b3World_GetSensorEvents(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3SensorEvents();
            }

            // Careful to use previous buffer
            int endEventArrayIndex = 1 - world.endEventArrayIndex;

            int beginCount = world.sensorBeginEvents.count;
            int endCount = world.sensorEndEvents[endEventArrayIndex].count;

            B3SensorEvents events = new B3SensorEvents
            {
                beginEvents = world.sensorBeginEvents.data,
                endEvents = world.sensorEndEvents[endEventArrayIndex].data,
                beginCount = beginCount,
                endCount = endCount,
            };
            return events;
        }

        /// <summary>
        /// Get contact events for this current time step. The event data is transient. Do not store a
        /// reference to this data.
        /// </summary>
        public static B3ContactEvents b3World_GetContactEvents(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3ContactEvents();
            }

            // Careful to use previous buffer
            int endEventArrayIndex = 1 - world.endEventArrayIndex;

            int beginCount = world.contactBeginEvents.count;
            int endCount = world.contactEndEvents[endEventArrayIndex].count;
            int hitCount = world.contactHitEvents.count;

            B3ContactEvents events = new B3ContactEvents
            {
                beginEvents = world.contactBeginEvents.data,
                endEvents = world.contactEndEvents[endEventArrayIndex].data,
                hitEvents = world.contactHitEvents.data,
                beginCount = beginCount,
                endCount = endCount,
                hitCount = hitCount,
            };

            return events;
        }

        /// <summary>
        /// Get the joint events for the current time step. The event data is transient. Do not store a
        /// reference to this data.
        /// </summary>
        public static B3JointEvents b3World_GetJointEvents(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3JointEvents();
            }

            int count = world.jointEvents.count;
            B3JointEvents events = new B3JointEvents { jointEvents = world.jointEvents.data, count = count };
            return events;
        }

        /// <summary>
        /// World id validation. Provides validation for up to 64K allocations.
        /// </summary>
        public static bool b3World_IsValid(B3WorldId id)
        {
            if (id.index1 < 1 || B3_MAX_WORLDS < id.index1)
            {
                return false;
            }

            B3World world = b3_worlds[(id.index1 - 1)];

            if (world.worldId != id.index1 - 1)
            {
                // world is not allocated
                return false;
            }

            return id.generation == world.generation;
        }

        /// <summary>
        /// Body identifier validation. A valid body exists in a world and is non-null.
        /// This can be used to detect orphaned ids. Provides validation for up to 64K allocations.
        /// </summary>
        public static bool b3Body_IsValid(B3BodyId id)
        {
            if (B3_MAX_WORLDS <= id.world0)
            {
                // invalid world
                return false;
            }

            B3World world = b3_worlds[id.world0];
            if (world.worldId != id.world0)
            {
                // world is free
                return false;
            }

            if (id.index1 < 1 || world.bodies.count < id.index1)
            {
                // invalid index
                return false;
            }

            B3Body body = world.bodies.data[(id.index1 - 1)];
            if (body.setIndex == B3_NULL_INDEX)
            {
                // this was freed
                return false;
            }

            B3_ASSERT(body.localIndex != B3_NULL_INDEX);

            if (body.generation != id.generation)
            {
                // this id is orphaned
                return false;
            }

            return true;
        }

        /// <summary>
        /// Shape identifier validation. Provides validation for up to 64K allocations.
        /// </summary>
        public static bool b3Shape_IsValid(B3ShapeId id)
        {
            if (B3_MAX_WORLDS <= id.world0)
            {
                return false;
            }

            B3World world = b3_worlds[id.world0];
            if (world.worldId != id.world0)
            {
                // world is free
                return false;
            }

            int shapeId = id.index1 - 1;
            if (shapeId < 0 || world.shapes.count <= shapeId)
            {
                return false;
            }

            B3Shape shape = world.shapes.data[shapeId];
            if (shape.id == B3_NULL_INDEX)
            {
                // shape is free
                return false;
            }

            B3_ASSERT(shape.id == shapeId);

            return id.generation == shape.generation;
        }

        /// <summary>
        /// Joint identifier validation. Provides validation for up to 64K allocations.
        /// </summary>
        public static bool b3Joint_IsValid(B3JointId id)
        {
            if (B3_MAX_WORLDS <= id.world0)
            {
                return false;
            }

            B3World world = b3_worlds[id.world0];
            if (world.worldId != id.world0)
            {
                // world is free
                return false;
            }

            int jointId = id.index1 - 1;
            if (jointId < 0 || world.joints.count <= jointId)
            {
                return false;
            }

            B3Joint joint = world.joints.data[jointId];
            if (joint.jointId == B3_NULL_INDEX)
            {
                // joint is free
                return false;
            }

            B3_ASSERT(joint.jointId == jointId);

            return id.generation == joint.generation;
        }

        /// <summary>
        /// Contact identifier validation. Provides validation for up to 2^32 allocations.
        /// </summary>
        public static bool b3Contact_IsValid(B3ContactId id)
        {
            if (B3_MAX_WORLDS <= id.world0)
            {
                return false;
            }

            B3World world = b3_worlds[id.world0];
            if (world.worldId != id.world0)
            {
                // world is free
                return false;
            }

            int contactId = id.index1 - 1;
            if (contactId < 0 || world.contacts.count <= contactId)
            {
                return false;
            }

            B3Contact contact = world.contacts.data[contactId];
            if (contact.contactId == B3_NULL_INDEX)
            {
                // contact is free
                return false;
            }

            B3_ASSERT(contact.contactId == contactId);

            return id.generation == contact.generation;
        }

        /// <summary>
        /// Enable/disable sleep. If your application does not need sleeping, you can gain some performance
        /// by disabling sleep completely at the world level.
        /// @see b3WorldDef
        /// </summary>
        public static void b3World_EnableSleeping(B3WorldId worldId, bool flag)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            if (flag == world.enableSleep)
            {
                return;
            }


            world.enableSleep = flag;

            if (flag == false)
            {
                int setCount = b3GetSolverSetCount(world);
                for (int i = (int)B3SetType.b3_firstSleepingSet; i < setCount; ++i)
                {
                    B3SolverSet set = b3GetSolverSet(world, i);
                    if (set.bodySims.count > 0)
                    {
                        b3WakeSolverSet(world, i);
                    }
                }
            }
        }

        /// <summary>
        /// Is body sleeping enabled?
        /// </summary>
        public static bool b3World_IsSleepingEnabled(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.enableSleep;
        }

        /// <summary>
        /// Enable/disable constraint warm starting. Advanced feature for testing. Disabling
        /// warm starting greatly reduces stability and provides no performance gain.
        /// </summary>
        public static void b3World_EnableWarmStarting(B3WorldId worldId, bool flag)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.enableWarmStarting = flag;
        }

        /// <summary>
        /// Is constraint warm starting enabled?
        /// </summary>
        public static bool b3World_IsWarmStartingEnabled(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.enableWarmStarting;
        }

        /// <summary>
        /// Enable the SSE2 fallback even when AVX2 is present. This is for testing.
        /// Normally you should use the CMake build settings to disable AVX2.
        /// </summary>
        public static void b3World_EnableSSE2Fallback(B3WorldId worldId, bool flag)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            world.simdWidth = flag ? 4 : b3GetSIMDWidth();
        }

        /// <summary>
        /// Get the number of awake bodies
        /// </summary>
        public static int b3World_GetAwakeBodyCount(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return 0;
            }
            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            return awakeSet.bodySims.count;
        }

        /// <summary>
        /// Enable/disable continuous collision between dynamic and static bodies. Generally you should keep
        /// continuous collision enabled to prevent fast moving objects from going through static objects.
        /// The performance gain from disabling continuous collision is minor.
        /// @see b3WorldDef
        /// </summary>
        public static void b3World_EnableContinuous(B3WorldId worldId, bool flag)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.enableContinuous = flag;
        }

        /// <summary>
        /// Is continuous collision enabled?
        /// </summary>
        public static bool b3World_IsContinuousEnabled(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.enableContinuous;
        }

        /// <summary>
        /// Adjust the restitution threshold. It is recommended not to make this value very small
        /// because it will prevent bodies from sleeping. Usually in meters per second.
        /// @see b3WorldDef
        /// </summary>
        public static void b3World_SetRestitutionThreshold(B3WorldId worldId, float value)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(value)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.restitutionThreshold = b3ClampFloat(value, 0.0f, float.MaxValue);
        }

        /// <summary>
        /// Get the restitution speed threshold. Usually in meters per second.
        /// </summary>
        public static float b3World_GetRestitutionThreshold(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.restitutionThreshold;
        }

        /// <summary>
        /// Set the number of iterations used by the restitution solver.
        /// @see B3_MAX_RESTITUTION_ITERATIONS
        /// </summary>
        public static void b3World_SetRestitutionIterations(B3WorldId worldId, int iterations)
        {
            if (B3_CHECK_INPUT(iterations >= 0) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            iterations = b3ClampInt(iterations, 0, B3_MAX_RESTITUTION_ITERATIONS);
            if (iterations == world.restitutionIterations)
            {
                return;
            }


            world.restitutionIterations = iterations;
        }

        /// <summary>
        /// Get the number of iterations used by the restitution solver.
        /// </summary>
        public static int b3World_GetRestitutionIterations(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.restitutionIterations;
        }

        /// <summary>
        /// Enable restitution propagation.
        /// </summary>
        public static void b3World_EnableRestitutionPropagation(B3WorldId worldId, bool flag)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            if (flag == world.enableRestitutionPropagation)
            {
                return;
            }


            world.enableRestitutionPropagation = flag;
        }

        /// <summary>
        /// Is restitution propagation enabled?
        /// </summary>
        public static bool b3World_IsRestitutionPropagationEnabled(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.enableRestitutionPropagation;
        }

        /// <summary>
        /// Adjust the hit event threshold. This controls the collision speed needed to generate a
        /// b3ContactHitEvent. Usually in meters per second.
        /// @see b3WorldDef::hitEventThreshold
        /// </summary>
        public static void b3World_SetHitEventThreshold(B3WorldId worldId, float value)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(value)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.hitEventThreshold = b3ClampFloat(value, 0.0f, float.MaxValue);
        }

        /// <summary>
        /// Get the hit event speed threshold. Usually in meters per second.
        /// </summary>
        public static float b3World_GetHitEventThreshold(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.hitEventThreshold;
        }

        /// <summary>
        /// Adjust contact tuning parameters
        /// @param worldId The world id
        /// @param hertz The contact stiffness (cycles per second)
        /// @param dampingRatio The contact bounciness with 1 being critical damping (non-dimensional)
        /// @param contactSpeed The maximum contact constraint push out speed (meters per second)
        /// @note Advanced feature
        /// </summary>
        public static void b3World_SetContactTuning(B3WorldId worldId, float hertz, float dampingRatio, float contactSpeed)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(hertz)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(dampingRatio)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(contactSpeed)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.contactHertz = b3ClampFloat(hertz, 0.0f, float.MaxValue);
            world.contactDampingRatio = b3ClampFloat(dampingRatio, 0.0f, float.MaxValue);
            world.contactSpeed = b3ClampFloat(contactSpeed, 0.0f, float.MaxValue);
        }

        /// <summary>
        /// Set the contact point recycling distance. Setting this to zero disables contact point recycling.
        /// Usually in meters.
        /// </summary>
        public static void b3World_SetContactRecycleDistance(B3WorldId worldId, float recycleDistance)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(recycleDistance)) == false)
            {
                return;
            }

            B3World world = b3GetWorldFromId(worldId);
            B3_ASSERT(world.locked == false);
            if (world.locked)
            {
                return;
            }


            world.contactRecycleDistance = b3ClampFloat(recycleDistance, 0.0f, float.MaxValue);
        }

        /// <summary>
        /// Get the contact point recycling distance. Usually in meters.
        /// </summary>
        public static float b3World_GetContactRecycleDistance(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.contactRecycleDistance;
        }

        /// <summary>
        /// Set the maximum linear speed. Usually in m/s.
        /// </summary>
        public static void b3World_SetMaximumLinearSpeed(B3WorldId worldId, float maximumLinearSpeed)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(maximumLinearSpeed) && maximumLinearSpeed > 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.maxLinearSpeed = maximumLinearSpeed;
        }

        /// <summary>
        /// Get the maximum linear speed. Usually in m/s.
        /// </summary>
        public static float b3World_GetMaximumLinearSpeed(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.maxLinearSpeed;
        }

        /// <summary>
        /// Set the tolerance for gyroscopic torque. [0, 1]
        /// @note modifying this only affects new bodies or bodies that get their mass updated.
        /// </summary>
        public static void b3World_SetIsotropicInertiaTolerance(B3WorldId worldId, float tolerance)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(tolerance)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.isotropicInertiaTolerance = b3ClampFloat(tolerance, 0.0f, 1.0f);
        }

        /// <summary>
        /// Get the tolerance for gyroscopic torque. [0, 1]
        /// </summary>
        public static float b3World_GetIsotropicInertiaTolerance(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.isotropicInertiaTolerance;
        }

        /// <summary>
        /// Get the current world performance profile
        /// </summary>
        public static B3Profile b3World_GetProfile(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3Profile();
            }
            return world.profile;
        }

        /// <summary>
        /// Get max capacity. This can be used with b3WorldDef to avoid run-time allocations and copies
        /// </summary>
        public static B3Capacity b3World_GetMaxCapacity(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3Capacity();
            }
            return world.maxCapacity;
        }

        /// <summary>
        /// Set the user data pointer.
        /// </summary>
        public static void b3World_SetUserData(B3WorldId worldId, object userData)
        {
            B3World world = b3GetWorldFromId(worldId);
            world.userData = userData;
        }

        /// <summary>
        /// Get the user data pointer.
        /// </summary>
        public static object b3World_GetUserData(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.userData;
        }

        /// <summary>
        /// Set the friction callback. Passing NULL resets to default.
        /// </summary>
        public static void b3World_SetFrictionCallback(B3WorldId worldId, b3FrictionCallback callback)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            world.frictionCallback = callback != null ? callback : b3DefaultFrictionCallback;
        }

        /// <summary>
        /// Set the restitution callback. Passing NULL resets to default.
        /// </summary>
        public static void b3World_SetRestitutionCallback(B3WorldId worldId, b3RestitutionCallback callback)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            world.restitutionCallback = callback != null ? callback : b3DefaultRestitutionCallback;
        }

        /// <summary>
        /// Set the worker count. Must be in the range [1, B3_MAX_WORKERS]
        /// </summary>
        public static void b3World_SetWorkerCount(B3WorldId worldId, int count)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            int clampedCount = b3ClampInt(count, 1, B3_MAX_WORKERS);

            if (clampedCount == world.workerCount)
            {
                return;
            }

            if (world.enqueueTaskFcn == b3DefaultAddTaskFcn && clampedCount > 1)
            {
                world.useScheduler = true;
                world.enqueueTaskFcn = b3SchedulerEnqueueTask;
                world.finishTaskFcn = b3SchedulerFinishTask;
            }

            b3DestroyWorkerContexts(world);
            world.workerCount = clampedCount;
            b3CreateWorkerContexts(world);

            if (world.scheduler != null)
            {
                // The scheduler will be recreated on the next world step.
                b3DestroyScheduler(world.scheduler);
                world.scheduler = null;
                world.userTaskContext = null;
            }
        }

        /// <summary>
        /// Get the worker count.
        /// </summary>
        public static int b3World_GetWorkerCount(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return 0;
            }

            return world.workerCount;
        }

        public static ulong b3GetWorldByteCount(B3World world, bool log)
        {
            ulong total = 0;

            // id pools
            int bodyIdBytes = b3GetIdBytes(world.bodyIdPool);
            int solverSetIdBytes = b3GetIdBytes(world.solverSetIdPool);
            int jointIdBytes = b3GetIdBytes(world.jointIdPool);
            int contactIdBytes = b3GetIdBytes(world.contactIdPool);
            int islandIdBytes = b3GetIdBytes(world.islandIdPool);
            int shapeIdBytes = b3GetIdBytes(world.shapeIdPool);
            total += (ulong)bodyIdBytes + (ulong)solverSetIdBytes + (ulong)jointIdBytes + (ulong)contactIdBytes + (ulong)islandIdBytes + (ulong)shapeIdBytes;

            if (log)
            {
                b3Log("id pools");
                b3Log($"body ids: {bodyIdBytes}");
                b3Log($"solver set ids: {solverSetIdBytes}");
                b3Log($"joint ids: {jointIdBytes}");
                b3Log($"contact ids: {contactIdBytes}");
                b3Log($"island ids: {islandIdBytes}");
                b3Log($"shape ids: {shapeIdBytes}");
            }

            // Islands own per-island body/contact/joint link arrays
            int islandLinkBytes = 0;
            for (int i = 0; i < world.islands.count; ++i)
            {
                B3Island island = world.islands.data[i];
                islandLinkBytes += b3Array_ByteCount(in island.bodies);
                islandLinkBytes += b3Array_ByteCount(in island.contacts);
                islandLinkBytes += b3Array_ByteCount(in island.joints);
            }

            // world arrays
            int bodyArrayBytes = b3Array_ByteCount(in world.bodies);
            int solverSetArrayBytes = b3Array_ByteCount(in world.sleepingSets);
            int jointArrayBytes = b3Array_ByteCount(in world.joints);
            int contactArrayBytes = b3Array_ByteCount(in world.contacts);
            int islandArrayBytes = b3Array_ByteCount(in world.islands);
            int shapeArrayBytes = b3Array_ByteCount(in world.shapes);
            int sensorArrayBytes = b3Array_ByteCount(in world.sensors);
            total += (ulong)bodyArrayBytes + (ulong)solverSetArrayBytes + (ulong)jointArrayBytes + (ulong)contactArrayBytes + (ulong)islandArrayBytes + (ulong)islandLinkBytes + (ulong)shapeArrayBytes + (ulong)sensorArrayBytes;

            if (log)
            {
                b3Log("world arrays");
                b3Log($"bodies: {bodyArrayBytes}");
                b3Log($"solver sets: {solverSetArrayBytes}");
                b3Log($"joints: {jointArrayBytes}");
                b3Log($"contacts: {contactArrayBytes}");
                b3Log($"islands: {islandArrayBytes}");
                b3Log($"island links: {islandLinkBytes}");
                b3Log($"shapes: {shapeArrayBytes}");
                b3Log($"sensors: {sensorArrayBytes}");
            }

            // Sensors own overlap tracking arrays. The sensor array is dense.
            int sensorOverlapBytes = 0;
            for (int i = 0; i < world.sensors.count; ++i)
            {
                B3Sensor sensor = world.sensors.data[i];
                sensorOverlapBytes += b3Array_ByteCount(in sensor.hits);
                sensorOverlapBytes += b3Array_ByteCount(in sensor.overlaps1);
                sensorOverlapBytes += b3Array_ByteCount(in sensor.overlaps2);
            }
            total += (ulong)sensorOverlapBytes;

            if (log)
            {
                b3Log("owned arrays");
                b3Log($"sensor overlaps: {sensorOverlapBytes}");
            }

            // Shared hull database. The map owns a combined bucket and metadata allocation
            // plus the small map struct. Each stored key is an owned clone sized by byteCount.
            B3HullMap hullDatabase = (B3HullMap)world.hullDatabase;
            int hullCount = (int)b3HullMap_size(hullDatabase);
            int hullBucketCount = (int)b3HullMap_bucket_count(hullDatabase);
            ulong hullMapBytes = b3HullMapByteCount(hullDatabase);
            ulong hullDataBytes = 0;
            foreach (B3MapEntry<B3HullData> entry in hullDatabase.table.Values)
            {
                var itr = new B3MapItr<B3HullData> { data = entry };
                hullDataBytes += (ulong)itr.data.key.byteCount;
            }
            total += hullMapBytes + hullDataBytes;

            if (log)
            {
                b3Log("hulls");
                b3Log($"database: {(int)hullMapBytes} ({hullCount}, {hullBucketCount})");
                b3Log($"hull data: {(int)hullDataBytes}");
            }

            // broad-phase
            int staticTreeBytes = b3DynamicTree_GetByteCount(world.broadPhase.trees[(int)B3BodyType.b3_staticBody]);
            int kinematicTreeBytes = b3DynamicTree_GetByteCount(world.broadPhase.trees[(int)B3BodyType.b3_kinematicBody]);
            int dynamicTreeBytes = b3DynamicTree_GetByteCount(world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody]);
            ref B3HashSet pairSet = ref world.broadPhase.pairSet;
            int pairSetBytes = b3GetHashSetBytes(ref pairSet);
            total += (ulong)staticTreeBytes + (ulong)kinematicTreeBytes + (ulong)dynamicTreeBytes + (ulong)pairSetBytes;

            if (log)
            {
                b3Log("broad-phase");
                b3Log($"static tree: {staticTreeBytes}");
                b3Log($"kinematic tree: {kinematicTreeBytes}");
                b3Log($"dynamic tree: {dynamicTreeBytes}");
                b3Log($"pairSet: {pairSetBytes} ({pairSet.count}, {pairSet.capacity})");
            }

            int stepContextBytes = Unsafe.SizeOf<B3StepContext>();
            total += (ulong)stepContextBytes;

            if (log)
            {
                b3Log($"step context: {stepContextBytes}");
            }

            // Manifold block allocators, one per manifold point count
            int manifoldBlockBytes = 0;
            for (int i = 0; i < B3_MAX_MANIFOLDS; ++i)
            {
                B3BlockAllocator allocator = world.manifoldAllocators[i];
                manifoldBlockBytes += allocator.allocationCount * allocator.elementSize;
            }
            total += (ulong)manifoldBlockBytes;

            if (log)
            {
                b3Log("manifold allocators");
                b3Log($"blocks: {manifoldBlockBytes}");
            }

            // solver sets
            int bodySimCapacity = 0;
            int bodyStateCapacity = 0;
            int jointSimCapacity = 0;
            int contactIndexCapacity = 0;
            int islandSimCapacity = 0;
            int solverSetCapacity = b3GetSolverSetCount(world);
            for (int i = 0; i < solverSetCapacity; ++i)
            {
                B3SolverSet set = b3GetSolverSet(world, i);
                if (set.setIndex == B3_NULL_INDEX)
                {
                    continue;
                }

                bodySimCapacity += set.bodySims.capacity;
                bodyStateCapacity += set.bodyStates.capacity;
                jointSimCapacity += set.jointSims.capacity;
                contactIndexCapacity += set.contactIndices.capacity;
                islandSimCapacity += set.islandSims.capacity;
            }

            int setBodySimBytes = bodySimCapacity * Unsafe.SizeOf<B3BodySim>();
            int setBodyStateBytes = bodyStateCapacity * Unsafe.SizeOf<B3BodyState>();
            int setJointSimBytes = jointSimCapacity * Unsafe.SizeOf<B3JointSim>();
            int setContactSimBytes = contactIndexCapacity * sizeof(int);
            int setIslandSimBytes = islandSimCapacity * Unsafe.SizeOf<B3IslandSim>();
            total += (ulong)setBodySimBytes + (ulong)setBodyStateBytes + (ulong)setJointSimBytes + (ulong)setContactSimBytes + (ulong)setIslandSimBytes;

            if (log)
            {
                b3Log("solver sets");
                b3Log($"body sim: {setBodySimBytes}");
                b3Log($"body state: {setBodyStateBytes}");
                b3Log($"joint sim: {setJointSimBytes}");
                b3Log($"contact sim: {setContactSimBytes}");
                b3Log($"island sim: {setIslandSimBytes}");
            }

            // constraint graph
            int bodyBitSetBytes = 0;
            int graphContactBytes = 0;
            int graphJointSimBytes = 0;
            for (int i = 0; i < B3_GRAPH_COLOR_COUNT; ++i)
            {
                B3GraphColor c = world.constraintGraph.colors[i];
                bodyBitSetBytes += b3GetBitSetBytes(ref c.bodySet);
                graphContactBytes += b3Array_ByteCount(in c.convexContacts) + b3Array_ByteCount(in c.contacts);
                graphJointSimBytes += b3Array_ByteCount(in c.jointSims);
            }
            total += (ulong)bodyBitSetBytes + (ulong)graphJointSimBytes + (ulong)graphContactBytes;

            if (log)
            {
                b3Log("constraint graph");
                b3Log($"body bit sets: {bodyBitSetBytes}");
                b3Log($"joint sim: {graphJointSimBytes}");
                b3Log($"contact sim: {graphContactBytes}");
            }

            // Per worker task storage and its bit sets
            int taskContextBytes = b3Array_ByteCount(in world.taskContexts);
            for (int i = 0; i < world.taskContexts.count; ++i)
            {
                B3TaskContext taskContext = world.taskContexts.data[i];
                taskContextBytes += b3Array_ByteCount(in taskContext.sensorHits);
                taskContextBytes += b3Array_ByteCount(in taskContext.pairKeys);
                taskContextBytes += b3GetBitSetBytes(ref taskContext.contactStateBitSet);
                taskContextBytes += b3GetBitSetBytes(ref taskContext.jointStateBitSet);
                taskContextBytes += b3GetBitSetBytes(ref taskContext.hitEventBitSet);
                taskContextBytes += b3GetBitSetBytes(ref taskContext.awakeIslandBitSet);
            }

            int sensorTaskContextBytes = b3Array_ByteCount(in world.sensorTaskContexts);
            for (int i = 0; i < world.sensorTaskContexts.count; ++i)
            {
                B3SensorTaskContext taskContext = world.sensorTaskContexts.data[i];
                sensorTaskContextBytes += b3GetBitSetBytes(ref taskContext.eventBits);
            }
            total += (ulong)taskContextBytes + (ulong)sensorTaskContextBytes;

            if (log)
            {
                b3Log("task contexts");
                b3Log($"worker: {taskContextBytes}");
                b3Log($"sensor: {sensorTaskContextBytes}");
            }

            // Double buffered event arrays
            int eventBytes = 0;
            eventBytes += b3Array_ByteCount(in world.bodyMoveEvents);
            eventBytes += b3Array_ByteCount(in world.sensorBeginEvents);
            eventBytes += b3Array_ByteCount(in world.contactBeginEvents);
            eventBytes += b3Array_ByteCount(in world.sensorEndEvents[0]);
            eventBytes += b3Array_ByteCount(in world.sensorEndEvents[1]);
            eventBytes += b3Array_ByteCount(in world.contactEndEvents[0]);
            eventBytes += b3Array_ByteCount(in world.contactEndEvents[1]);
            eventBytes += b3Array_ByteCount(in world.contactHitEvents);
            eventBytes += b3Array_ByteCount(in world.jointEvents);
            total += (ulong)eventBytes;

            if (log)
            {
                b3Log($"events: {eventBytes}");
            }

            // Debug draw bit sets
            int debugBytes = 0;
            debugBytes += b3GetBitSetBytes(ref world.debugBodySet);
            debugBytes += b3GetBitSetBytes(ref world.debugJointSet);
            debugBytes += b3GetBitSetBytes(ref world.debugContactSet);
            debugBytes += b3GetBitSetBytes(ref world.debugIslandSet);
            total += (ulong)debugBytes;

            if (log)
            {
                b3Log($"debug draw: {debugBytes}");
            }

            // stack allocator
            total += (ulong)world.stack.capacity;

            if (log)
            {
                b3Log($"stack allocator: {world.stack.capacity}");
                b3Log($"total: {(uint)(total / 1024)} KB");
            }

            return total;
        }

        /// <summary>
        /// Dump memory stats to log.
        /// </summary>
        public static void b3World_DumpMemoryStats(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            b3GetWorldByteCount(world, true);
        }

        /// <summary>
        /// Get world counters and sizes
        /// </summary>
        public static B3Counters b3World_GetCounters(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return new B3Counters();
            }

            B3Counters s = default;
            s.bodyCount = b3GetIdCount(world.bodyIdPool);
            s.shapeCount = b3GetIdCount(world.shapeIdPool);
            s.contactCount = b3GetIdCount(world.contactIdPool);
            s.jointCount = b3GetIdCount(world.jointIdPool);
            s.islandCount = b3GetIdCount(world.islandIdPool);

            B3DynamicTree staticTree = world.broadPhase.trees[(int)B3BodyType.b3_staticBody];
            s.staticTreeHeight = b3DynamicTree_GetHeight(staticTree);

            B3DynamicTree dynamicTree = world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody];
            B3DynamicTree kinematicTree = world.broadPhase.trees[(int)B3BodyType.b3_kinematicBody];
            s.treeHeight = b3MaxInt(b3DynamicTree_GetHeight(dynamicTree), b3DynamicTree_GetHeight(kinematicTree));

            s.satCallCount = world.satCallCount;
            s.satCacheHitCount = world.satCacheHitCount;
            b3MemCpy<int>(s.manifoldCounts, world.manifoldCounts, B3_MAX_MANIFOLDS);
            s.stackUsed = world.stack.maxAllocation;
            s.byteCount = (long)b3GetWorldByteCount(world, false);
            s.taskCount = world.stepContext.taskCount;
            s.enqueueCount = world.stepContext.enqueueCount;


            s.awakeContactCount = 0;
            for (int i = 0; i < B3_GRAPH_COLOR_COUNT; ++i)
            {
                B3GraphColor color = world.constraintGraph.colors[i];
                int colorContactCount = color.convexContacts.count + color.contacts.count;
                s.colorCounts[i] = colorContactCount + color.jointSims.count;
                s.awakeContactCount += colorContactCount;
            }
            s.awakeContactCount += b3GetSolverSet(world, (int)B3SetType.b3_awakeSet).contactIndices.count;

            s.recycledContactCount = 0;
            s.arenaCapacity = 0;
            s.distanceIterations = 0;
            s.pushBackIterations = 0;
            s.rootIterations = 0;
            for (int i = 0; i < world.workerCount; ++i)
            {
                s.recycledContactCount += world.taskContexts.data[i].recycledContactCount;

                s.distanceIterations = b3MaxInt(s.distanceIterations, world.taskContexts.data[i].distanceIterations);
                s.pushBackIterations = b3MaxInt(s.pushBackIterations, world.taskContexts.data[i].pushBackIterations);
                s.rootIterations = b3MaxInt(s.rootIterations, world.taskContexts.data[i].rootIterations);

                int peak = world.taskContexts.data[i].arena.capacity;
                if (peak > s.arenaCapacity)
                {
                    s.arenaCapacity = peak;
                }
            }

            return s;
        }

        public static bool TreeQueryCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            WorldQueryContext worldContext = (WorldQueryContext)context;
            B3World world = worldContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

            B3Filter shapeFilter = shape.filter;
            B3QueryFilter queryFilter = worldContext.filter;

            if (b3ShouldQueryCollide(shapeFilter, queryFilter) == false)
            {
                return true;
            }

            B3ShapeId id = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = shape.generation };
            bool result = worldContext.fcn(id, worldContext.userContext);
            return result;
        }

        /// <summary>
        /// Overlap test for all shapes that *potentially* overlap the provided AABB.
        /// </summary>
        public static B3TreeStats b3World_OverlapAABB(B3WorldId worldId, B3AABB aabb, B3QueryFilter filter, b3OverlapResultFcn fcn, object context)
        {
            B3TreeStats treeStats = default;

            if (B3_CHECK_INPUT(b3IsValidAABB(aabb)) == false)
            {
                return treeStats;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return treeStats;
            }

            WorldQueryContext worldContext = new WorldQueryContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                userContext = context,
            };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                B3TreeStats treeResult = b3DynamicTree_Query(world.broadPhase.trees[i], aabb, filter.maskBits, false, TreeQueryCallback, worldContext);

                treeStats.nodeVisits += treeResult.nodeVisits;
                treeStats.leafVisits += treeResult.leafVisits;
            }


            return treeStats;
        }

        /// <summary>
        /// Overlap test for all shapes that *potentially* overlap the provided AABB. This only considers static bodies,
        /// so it may be invoked concurrently with b3World_Step. This is not thread-safe with creation and destruction
        /// operations. This is a workaround for The Legend of California and may be removed later if the workaround is no
        /// longer needed. This is not part of a strategy to make concurrent queries thread-safe.
        /// </summary>
        public static B3TreeStats b3World_OverlapAABB_Static(B3WorldId worldId, B3AABB aabb, B3QueryFilter filter, b3OverlapResultFcn fcn,
            object context)
        {
            if (B3_CHECK_INPUT(b3IsValidAABB(aabb)) == false)
            {
                return new B3TreeStats();
            }

            B3World world = b3GetWorldFromId(worldId);

            WorldQueryContext worldContext = new WorldQueryContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                userContext = context,
            };
            return b3DynamicTree_QueryRelaxed(world.broadPhase.trees[(int)B3BodyType.b3_staticBody], aabb, filter.maskBits, false, TreeQueryCallback, worldContext);
        }

        public static bool b3TreeOverlapCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            WorldOverlapContext worldContext = (WorldOverlapContext)context;
            B3World world = worldContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

            B3Filter shapeFilter = shape.filter;
            B3QueryFilter queryFilter = worldContext.filter;

            if (b3ShouldQueryCollide(shapeFilter, queryFilter) == false)
            {
                return true;
            }

            // Re-center on the query origin so the overlap test stays in float precision far from the origin
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            B3Transform transform = b3ToRelativeTransform(b3GetBodyTransformQuick(world, body), worldContext.origin);

            bool overlapping = b3OverlapShape(shape, transform, worldContext.proxy);
            if (overlapping == false)
            {
                return true;
            }

            B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = world.worldId, generation = shape.generation };
            bool result = worldContext.fcn(id, worldContext.userContext);
            return result;
        }

        /// <summary>
        /// Overlap test for all shapes that overlap the provided shape proxy. The proxy points are relative
        /// to the world origin, which lets the query stay precise far from the world origin.
        /// </summary>
        public static B3TreeStats b3World_OverlapShape(B3WorldId worldId, B3Pos origin, in B3ShapeProxy proxy, B3QueryFilter filter,
            b3OverlapResultFcn fcn, object context)
        {
            B3TreeStats treeStats = default;

            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return treeStats;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return treeStats;
            }

            // Bound the proxy in origin relative space then lift to a conservative world float box
            B3AABB aabb = b3OffsetAABB(b3MakeAABB(proxy.points, proxy.count, proxy.radius), origin);
            WorldOverlapContext worldContext = new WorldOverlapContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                proxy = proxy,
                origin = origin,
                userContext = context,
            };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                B3TreeStats treeResult = b3DynamicTree_Query(world.broadPhase.trees[i], aabb, filter.maskBits, false, b3TreeOverlapCallback, worldContext);

                treeStats.nodeVisits += treeResult.nodeVisits;
                treeStats.leafVisits += treeResult.leafVisits;
            }


            return treeStats;
        }

        /// <summary>
        /// Similar for shape overlap.
        /// </summary>
        public static B3TreeStats b3World_OverlapShape_Static(B3WorldId worldId, B3Pos origin, in B3ShapeProxy proxy, B3QueryFilter filter,
            b3OverlapResultFcn fcn, object context)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return new B3TreeStats();
            }

            B3World world = b3GetWorldFromId(worldId);

            B3AABB aabb = b3OffsetAABB(b3MakeAABB(proxy.points, proxy.count, proxy.radius), origin);
            WorldOverlapContext worldContext = new WorldOverlapContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                proxy = proxy,
                origin = origin,
                userContext = context,
            };

            return b3DynamicTree_QueryRelaxed(world.broadPhase.trees[(int)B3BodyType.b3_staticBody], aabb, filter.maskBits, false, b3TreeOverlapCallback, worldContext);
        }

        public static bool TreeCollideCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            WorldMoverContext worldContext = (WorldMoverContext)context;
            B3World world = worldContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

            B3Filter shapeFilter = shape.filter;
            B3QueryFilter queryFilter = worldContext.filter;

            if (b3ShouldQueryCollide(shapeFilter, queryFilter) == false)
            {
                return true;
            }

            // Re-center on the query origin, the mover and the resulting planes are origin relative
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            B3WorldTransform bodyTransform = b3GetBodyTransformQuick(world, body);
            B3Transform transform = b3ToRelativeTransform(bodyTransform, worldContext.origin);

            B3PlaneResult[] buffer = new B3PlaneResult[64];
            int count = b3CollideMover(buffer, 64, shape, transform, worldContext.mover);

            if (count > 0)
            {
                B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = world.worldId, generation = shape.generation };
                return worldContext.fcn(id, buffer, count, worldContext.userContext);
            }

            return true;
        }

        /// <summary>
        /// Collide a capsule mover with the world, gathering collision planes that can be fed to
        /// b3SolvePlanes. Useful for kinematic character movement. The mover and the returned planes are
        /// relative to the origin. Ignores back-side collision on meshes and height-fields.
        /// </summary>
        public static void b3World_CollideMover(B3WorldId worldId, B3Pos origin, in B3Capsule mover, B3QueryFilter filter,
            b3PlaneResultFcn fcn, object context)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }

            Vector3 r = new Vector3(mover.radius, mover.radius, mover.radius);

            B3AABB relBox = default;
            relBox.lowerBound = b3Sub(b3Min(mover.center1, mover.center2), r);
            relBox.upperBound = b3Add(b3Max(mover.center1, mover.center2), r);
            B3AABB aabb = b3OffsetAABB(relBox, origin);

            WorldMoverContext worldContext = new WorldMoverContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                mover = mover,
                origin = origin,
                userContext = context,
            };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                b3DynamicTree_Query(world.broadPhase.trees[i], aabb, filter.maskBits, false, TreeCollideCallback, worldContext);
            }
        }

        public static float RayCastCallback(in B3RayCastInput input, int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            WorldRayCastContext worldContext = (WorldRayCastContext)context;
            B3World world = worldContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
            B3Filter shapeFilter = shape.filter;
            B3QueryFilter queryFilter = worldContext.filter;

            if (b3ShouldQueryCollide(shapeFilter, queryFilter) == false)
            {
                return input.maxFraction;
            }

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            B3WorldTransform bodyTransform = b3GetBodyTransformQuick(world, body);
            B3Transform transform = b3ToRelativeTransform(bodyTransform, worldContext.origin);

            B3RayCastInput localInput = input;
            localInput.origin = b3Vec3_zero;
            B3CastOutput output = b3RayCastShape(shape, transform, localInput);

            if (output.hit)
            {
                B3_ASSERT(output.fraction <= input.maxFraction);

                B3ShapeId id = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = shape.generation };
                B3Pos point = b3OffsetPos(worldContext.origin, output.point);
                int materialIndex = b3ClampInt(output.materialIndex, 0, shape.materialCount - 1);
                ulong userMaterialId = b3GetShapeMaterials(shape)[materialIndex].userMaterialId;

                int triangleIndex = output.triangleIndex;
                int childIndex = output.childIndex;
                float fraction = worldContext.fcn(id, point, output.normal, output.fraction, userMaterialId, triangleIndex, childIndex, worldContext.userContext);

                // The user may return -1 to skip this shape
                if (0.0f <= fraction && fraction <= 1.0f)
                {
                    worldContext.fraction = fraction;
                }

                return fraction;
            }

            return input.maxFraction;
        }

        /// <summary>
        /// Cast a ray into the world to collect shapes in the path of the ray.
        /// Your callback function controls whether you get the closest point, any point, or n-points.
        /// Ignores back-side collision on meshes and height-fields.
        /// @note The callback function may receive shapes in any order
        /// @param worldId The world to cast the ray against
        /// @param origin The start point of the ray
        /// @param translation The translation of the ray from the start point to the end point
        /// @param filter Contains bit flags to filter unwanted shapes from the results
        /// @param fcn A user implemented callback function
        /// @param context A user context that is passed along to the callback function
        /// @return traversal performance counters
        /// </summary>
        public static B3TreeStats b3World_CastRay(B3WorldId worldId, B3Pos origin, Vector3 translation, B3QueryFilter filter,
            b3CastResultFcn fcn, object context)
        {
            B3TreeStats treeStats = default;

            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return treeStats;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return treeStats;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return treeStats;
            }

            // The tree traverses in float relative to the world origin. Each shape is then re-differenced at
            // full precision against the origin, so a hit stays accurate far from the origin.
            B3RayCastInput input = new B3RayCastInput { origin = b3ToVec3(origin), translation = translation, maxFraction = 1.0f };

            WorldRayCastContext worldContext = new WorldRayCastContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                fraction = 1.0f,
                origin = origin,
                userContext = context,
            };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                B3TreeStats treeResult = b3DynamicTree_RayCast(world.broadPhase.trees[i], input, filter.maskBits, false, RayCastCallback, worldContext);
                treeStats.nodeVisits += treeResult.nodeVisits;
                treeStats.leafVisits += treeResult.leafVisits;

                if (worldContext.fraction == 0.0f)
                {
                    break;
                }

                input.maxFraction = worldContext.fraction;
            }


            return treeStats;
        }

        /// <summary>
        /// Similar for cast ray.
        /// </summary>
        public static B3TreeStats b3World_CastRay_Static(B3WorldId worldId, B3Pos origin, Vector3 translation, B3QueryFilter filter,
            b3CastResultFcn fcn, object context)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return new B3TreeStats();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return new B3TreeStats();
            }

            B3World world = b3GetWorldFromId(worldId);

            B3RayCastInput input = new B3RayCastInput { origin = b3ToVec3(origin), translation = translation, maxFraction = 1.0f };
            WorldRayCastContext worldContext = new WorldRayCastContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                fraction = 1.0f,
                origin = origin,
                userContext = context,
            };

            return b3DynamicTree_RayCastRelaxed(world.broadPhase.trees[(int)B3BodyType.b3_staticBody], input, filter.maskBits, false, RayCastCallback, worldContext);
        }

        /// <summary>
        /// This callback finds the closest hit. This is the most common callback used in games.
        /// </summary>
        public static float b3RayCastClosestFcn(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong userMaterialId,
            int triangleIndex, int childIndex, object context)
        {
            // Ignore initial overlap
            if (fraction == 0.0f)
            {
                return -1.0f;
            }

            ref B3RayResult rayResult = ref Unsafe.Unbox<B3RayResult>(context);
            rayResult.shapeId = shapeId;
            rayResult.point = point;
            rayResult.normal = normal;
            rayResult.fraction = fraction;
            rayResult.userMaterialId = userMaterialId;
            rayResult.triangleIndex = triangleIndex;
            rayResult.childIndex = childIndex;
            rayResult.hit = true;
            return fraction;
        }

        /// <summary>
        /// Cast a ray into the world to collect the closest hit. This is a convenience function. Ignores
        /// initial overlap. This is less general than b3World_CastRay() and does not allow for custom
        /// filtering. Ignores back-side collision on meshes and height-fields.
        /// </summary>
        public static B3RayResult b3World_CastRayClosest(B3WorldId worldId, B3Pos origin, Vector3 translation, B3QueryFilter filter)
        {
            B3RayResult result = default;

            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return result;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return result;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return result;
            }

            // The tree traverses in float relative to the world origin. Each shape is then re-differenced at
            // full precision against its body, so a hit stays accurate far from the origin.
            B3RayCastInput input = new B3RayCastInput { origin = b3ToVec3(origin), translation = translation, maxFraction = 1.0f };
            object resultBox = result;
            WorldRayCastContext worldContext = new WorldRayCastContext
            {
                world = world,
                fcn = b3RayCastClosestFcn,
                filter = filter,
                fraction = 1.0f,
                origin = origin,
                userContext = resultBox,
            };

            int nodeVisits = 0;
            int leafVisits = 0;
            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                B3TreeStats treeResult = b3DynamicTree_RayCast(world.broadPhase.trees[i], input, filter.maskBits, false, RayCastCallback, worldContext);
                nodeVisits += treeResult.nodeVisits;
                leafVisits += treeResult.leafVisits;

                if (worldContext.fraction == 0.0f)
                {
                    break;
                }

                input.maxFraction = worldContext.fraction;
            }

            result = (B3RayResult)resultBox;
            result.nodeVisits = nodeVisits;
            result.leafVisits = leafVisits;

            return result;
        }

        public static float b3ShapeCastCallback(in B3BoxCastInput input, int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            WorldShapeCastContext worldContext = (WorldShapeCastContext)context;
            B3World world = worldContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
            B3Filter shapeFilter = shape.filter;
            B3QueryFilter queryFilter = worldContext.filter;

            if (b3ShouldQueryCollide(shapeFilter, queryFilter) == false)
            {
                return input.maxFraction;
            }

            // Rebuild from the origin relative input, taking only the advancing fraction from the tree.
            // The tree box is world float and would lose the cast far from the origin.
            B3ShapeCastInput localInput = worldContext.input;
            localInput.maxFraction = input.maxFraction;

            // Re-center on the query origin so the per-shape cast stays in float precision far from the origin
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            B3Transform transform = b3ToRelativeTransform(b3GetBodyTransformQuick(world, body), worldContext.origin);

            B3CastOutput output = b3ShapeCastShape(shape, transform, localInput);

            if (output.hit)
            {
                B3ShapeId id = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = shape.generation };
                int materialIndex = b3ClampInt(output.materialIndex, 0, shape.materialCount - 1);
                ulong userMaterialId = b3GetShapeMaterials(shape)[materialIndex].userMaterialId;

                int triangleIndex = output.triangleIndex;
                int childIndex = output.childIndex;
                float fraction = worldContext.fcn(id, b3OffsetPos(worldContext.origin, output.point), output.normal, output.fraction, userMaterialId, triangleIndex, childIndex, worldContext.userContext);

                // The user may return -1 to skip this shape
                if (0.0f <= fraction && fraction <= 1.0f)
                {
                    worldContext.fraction = fraction;
                }

                return fraction;
            }

            return input.maxFraction;
        }

        /// <summary>
        /// Cast a shape through the world. Similar to a cast ray except that a shape is cast instead of a
        /// point. The proxy points are relative to the origin and the hit points come back as world
        /// positions, so the cast stays precise far from the world origin. Ignores back-side collision on
        /// meshes and height-fields.
        /// @see b3World_CastRay
        /// </summary>
        public static B3TreeStats b3World_CastShape(B3WorldId worldId, B3Pos origin, in B3ShapeProxy proxy, Vector3 translation,
            B3QueryFilter filter, b3CastResultFcn fcn, object context)
        {
            B3TreeStats treeStats = default;

            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return treeStats;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return treeStats;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return treeStats;
            }

            WorldShapeCastContext worldContext = new WorldShapeCastContext();
            worldContext.world = world;
            worldContext.fcn = fcn;
            worldContext.filter = filter;
            worldContext.fraction = 1.0f;
            worldContext.origin = origin;
            worldContext.input.proxy = proxy;
            worldContext.input.translation = translation;
            worldContext.input.maxFraction = 1.0f;
            worldContext.input.canEncroach = false;
            worldContext.userContext = context;

            // Bound the proxy in origin relative space then lift to a conservative world float box. The tree
            // node boxes use the same directed rounding, so the swept box never clips a shape far from the
            // origin. Per shape casts re-difference at full precision against the carried origin.
            B3AABB localBox = b3MakeAABB(proxy.points, proxy.count, proxy.radius);
            B3BoxCastInput treeInput = new B3BoxCastInput { box = b3OffsetAABB(localBox, origin), translation = translation, maxFraction = 1.0f };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                B3TreeStats treeResult = b3DynamicTree_BoxCast(world.broadPhase.trees[i], treeInput, filter.maskBits, false, b3ShapeCastCallback, worldContext);
                treeStats.nodeVisits += treeResult.nodeVisits;
                treeStats.leafVisits += treeResult.leafVisits;

                if (worldContext.fraction == 0.0f)
                {
                    break;
                }

                treeInput.maxFraction = worldContext.fraction;
            }


            return treeStats;
        }

        /// <summary>
        /// Similar for cast shape.
        /// </summary>
        public static B3TreeStats b3World_CastShape_Static(B3WorldId worldId, B3Pos origin, in B3ShapeProxy proxy, Vector3 translation,
            B3QueryFilter filter, b3CastResultFcn fcn, object context)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return new B3TreeStats();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return new B3TreeStats();
            }

            B3World world = b3GetWorldFromId(worldId);

            WorldShapeCastContext worldContext = new WorldShapeCastContext();
            worldContext.world = world;
            worldContext.fcn = fcn;
            worldContext.filter = filter;
            worldContext.fraction = 1.0f;
            worldContext.origin = origin;
            worldContext.input.proxy = proxy;
            worldContext.input.translation = translation;
            worldContext.input.maxFraction = 1.0f;
            worldContext.input.canEncroach = false;
            worldContext.userContext = context;

            B3AABB localBox = b3MakeAABB(proxy.points, proxy.count, proxy.radius);
            B3BoxCastInput treeInput = new B3BoxCastInput { box = b3OffsetAABB(localBox, origin), translation = translation, maxFraction = 1.0f };

            return b3DynamicTree_BoxCastRelaxed(world.broadPhase.trees[(int)B3BodyType.b3_staticBody], treeInput, filter.maskBits, false, b3ShapeCastCallback, worldContext);
        }

        public static float MoverCastCallback(in B3BoxCastInput input, int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            WorldMoverCastContext worldContext = (WorldMoverCastContext)context;
            B3World world = worldContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
            B3Filter shapeFilter = shape.filter;
            B3QueryFilter queryFilter = worldContext.filter;

            if (b3ShouldQueryCollide(shapeFilter, queryFilter) == false)
            {
                return worldContext.fraction;
            }

            if (worldContext.fcn != null)
            {
                B3ShapeId id = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = shape.generation };
                bool shouldCollide = worldContext.fcn(id, worldContext.userContext);
                if (shouldCollide == false)
                {
                    return worldContext.fraction;
                }
            }

            // Rebuild from the origin relative input, taking only the advancing fraction from the tree
            B3ShapeCastInput localInput = worldContext.input;
            localInput.maxFraction = input.maxFraction;

            // Re-center on the query origin so the per-shape cast stays in float precision far from the origin
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            B3Transform transform = b3ToRelativeTransform(b3GetBodyTransformQuick(world, body), worldContext.origin);

            B3CastOutput output = b3ShapeCastShape(shape, transform, localInput);
            if (output.fraction == 0.0f)
            {
                // Ignore overlapping shapes
                return worldContext.fraction;
            }

            worldContext.fraction = output.fraction;
            return output.fraction;
        }

        /// <summary>
        /// Cast a capsule mover through the world. This is a special shape cast that handles sliding along
        /// other shapes while reducing clipping. This is not a good source of information about what the
        /// mover is touching. Instead use the planes returned by b3World_CollideMover. Ignores back-side
        /// collision on meshes and height-fields.
        /// @param worldId World to cast the mover against
        /// @param origin World position the mover capsule is relative to
        /// @param mover Capsule mover, relative to the origin
        /// @param translation Desired mover translation
        /// @param filter Contains bit flags to filter unwanted shapes from the results
        /// @param fcn Optional callback for custom shape filtering
        /// @param context A user context that is passed along to the callback function
        /// @return the translation fraction
        /// </summary>
        public static float b3World_CastMover(B3WorldId worldId, B3Pos origin, in B3Capsule mover, Vector3 translation,
            B3QueryFilter filter, b3MoverFilterFcn fcn, object context)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return 1.0f;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return 1.0f;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return 1.0f;
            }

            // The mover filter is a per-shape bool(shapeId, ctx) decision, the same shape as an overlap
            // callback, so the overlap trampoline captures it. Installing it even when the user passed no
            // filter records an accept-all stream that replays identically.
            WorldMoverCastContext worldContext = new WorldMoverCastContext
            {
                world = world,
                fcn = fcn,
                filter = filter,
                fraction = 1.0f,
                origin = origin,
                userContext = context,
            };
            worldContext.input.proxy = new B3ShapeProxy(b3GetCapsulePoints(mover), 2, mover.radius);
            worldContext.input.translation = translation;
            worldContext.input.maxFraction = 1.0f;
            worldContext.input.canEncroach = mover.radius > 0.0f;

            // Bound the capsule in origin relative space then lift to a conservative world float box
            Span<Vector3> centers = [mover.center1, mover.center2];
            B3BoxCastInput treeInput = new B3BoxCastInput
            {
                box = b3OffsetAABB(b3MakeAABB(centers, 2, mover.radius), origin),
                translation = translation,
                maxFraction = 1.0f,
            };

            for (int i = 0; i < (int)B3BodyType.b3_bodyTypeCount; ++i)
            {
                b3DynamicTree_BoxCast(world.broadPhase.trees[i], treeInput, filter.maskBits, false, MoverCastCallback, worldContext);

                if (worldContext.fraction == 0.0f)
                {
                    break;
                }

                treeInput.maxFraction = worldContext.fraction;
            }


            return worldContext.fraction;
        }

        /// <summary>
        /// Register the custom filter callback. This is optional.
        /// </summary>
        public static void b3World_SetCustomFilterCallback(B3WorldId worldId, b3CustomFilterFcn fcn, object context)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }
            world.customFilterFcn = fcn;
            world.customFilterContext = context;
        }

        /// <summary>
        /// Register the pre-solve callback. This is optional.
        /// </summary>
        public static void b3World_SetPreSolveCallback(B3WorldId worldId, b3PreSolveFcn fcn, object context)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }
            world.preSolveFcn = fcn;
            world.preSolveContext = context;
        }

        /// <summary>
        /// Set the gravity vector for the entire world. Box3D has no concept of an up direction and this
        /// is left as a decision for the application. Usually in m/s^2.
        /// @see b3WorldDef
        /// </summary>
        public static void b3World_SetGravity(B3WorldId worldId, Vector3 gravity)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(gravity)) == false)
            {
                return;
            }

            B3World world = b3GetWorldFromId(worldId);


            world.gravity = gravity;
        }

        /// <summary>
        /// Get the gravity vector
        /// </summary>
        public static Vector3 b3World_GetGravity(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            return world.gravity;
        }

        public static bool ExplosionCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            ExplosionContext explosionContext = (ExplosionContext)context;
            B3World world = explosionContext.world;

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
            if (shape.explosionScale == 0.0f)
            {
                return true;
            }

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            B3_ASSERT(body.type == B3BodyType.b3_dynamicBody);

            B3WorldTransform xf = b3GetBodyTransformQuick(world, body);

            // Re-center the explosion into the shape local frame so distance and direction stay precise
            // far from the origin. Everything below runs in that near-origin frame.
            Vector3 localPosition = b3InvTransformWorldPoint(xf, explosionContext.position);

            B3DistanceInput input = default;
            input.proxyA = b3MakeShapeProxy(shape);
            input.proxyB = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in localPosition), 1, 0.0f);
            input.transform = b3Transform_identity;
            input.useRadii = true;

            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);

            float radius = explosionContext.radius;
            float falloff = explosionContext.falloff;
            if (output.distance > radius + falloff)
            {
                return true;
            }

            b3WakeBody(world, body);

            if (body.setIndex != (int)B3SetType.b3_awakeSet)
            {
                return true;
            }

            // Witness point is already in the body local query frame
            Vector3 closestPoint = output.pointA;
            if (output.distance == 0.0f)
            {
                closestPoint = b3GetShapeCentroid(shape);
            }

            Vector3 direction = b3Sub(closestPoint, localPosition);
            if (b3LengthSquared(direction) > 100.0f * FLT_EPSILON * FLT_EPSILON)
            {
                direction = b3Normalize(direction);
            }
            else
            {
                direction = new Vector3(1.0f, 0.0f, 0.0f);
            }

            float area = b3GetShapeProjectedArea(shape, direction);
            float scale = 1.0f;
            if (output.distance > radius && falloff > 0.0f)
            {
                scale = b3ClampFloat((radius + falloff - output.distance) / falloff, 0.0f, 1.0f);
            }

            float magnitude = explosionContext.impulsePerArea * area * scale * shape.explosionScale;
            Vector3 impulse = b3MulSV(magnitude, b3RotateVector(xf.q, direction));

            int localIndex = body.localIndex;
            B3SolverSet set = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            ref B3BodyState state = ref b3Array_Get(ref set.bodyStates, localIndex);
            ref B3BodySim bodySim = ref b3Array_Get(ref set.bodySims, localIndex);
            state.linearVelocity = b3MulAdd(state.linearVelocity, bodySim.invMass, impulse);

            // Lever arm from the center of mass to the closest point, rotated to world
            Vector3 r = b3RotateVector(xf.q, b3Sub(closestPoint, bodySim.localCenter));
            state.angularVelocity = b3Add(state.angularVelocity, b3MulMV(bodySim.invInertiaWorld, b3Cross(r, impulse)));

            return true;
        }

        /// <summary>
        /// Apply a radial explosion
        /// @param worldId The world id
        /// @param explosionDef The explosion definition
        /// </summary>
        public static void b3World_Explode(B3WorldId worldId, in B3ExplosionDef explosionDef)
        {
            ulong maskBits = explosionDef.maskBits;
            B3Pos position = explosionDef.position;
            float radius = explosionDef.radius;
            float falloff = explosionDef.falloff;
            float impulsePerArea = explosionDef.impulsePerArea;

            if (B3_CHECK_INPUT(b3IsValidPosition(position)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(radius) && radius >= 0.0f) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(falloff) && falloff >= 0.0f) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(impulsePerArea)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            // Locked due to waking
            world.locked = true;

            ExplosionContext explosionContext = new ExplosionContext
            {
                world = world,
                position = position,
                radius = radius,
                falloff = falloff,
                impulsePerArea = impulsePerArea,
            };

            // The broad-phase tree is float, so translate a local query box out to world with outward rounding
            float extent = radius + falloff;
            B3AABB localBox = new B3AABB
            {
                lowerBound = new Vector3(-extent, -extent, -extent),
                upperBound = new Vector3(extent, extent, extent),
            };
            B3AABB aabb = b3OffsetAABB(localBox, position);

            b3DynamicTree_Query(world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody], aabb, maskBits, false, ExplosionCallback, explosionContext);

            world.locked = false;
        }

        public static void b3World_RebuildStaticTree(B3WorldId worldId)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            B3DynamicTree staticTree = world.broadPhase.trees[(int)B3BodyType.b3_staticBody];
            b3DynamicTree_Rebuild(staticTree, true);
        }

        /// <summary>
        /// This is for internal testing
        /// </summary>
        public static void b3World_EnableSpeculative(B3WorldId worldId, bool flag)
        {
            B3World world = b3GetUnlockedWorldFromId(worldId);
            if (world == null)
            {
                return;
            }


            world.enableSpeculative = flag;
        }

        /// <summary>
        /// This validates island graph connectivity for each body
        /// </summary>
        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateConnectivity(B3World world)
        {
            B3Body[] bodies = world.bodies.data;
            int bodyCapacity = world.bodies.count;

            for (int bodyIndex = 0; bodyIndex < bodyCapacity; ++bodyIndex)
            {
                B3Body body = bodies[bodyIndex];
                if (body.id == B3_NULL_INDEX)
                {
                    b3ValidateFreeId(world.bodyIdPool, bodyIndex);
                    continue;
                }

                B3_ASSERT(bodyIndex == body.id);

                // Need to get the root island because islands are not merged until the next time step
                int bodyIslandId = body.islandId;
                int bodySetIndex = body.setIndex;

                int contactKey = body.headContactKey;
                while (contactKey != B3_NULL_INDEX)
                {
                    int contactId = contactKey >> 1;
                    int edgeIndex = contactKey & 1;

                    B3Contact contact = b3Array_Get(ref world.contacts, contactId);

                    bool touching = (contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0;
                    if (touching)
                    {
                        if (bodySetIndex != (int)B3SetType.b3_staticSet)
                        {
                            int contactIslandId = contact.islandId;
                            B3_ASSERT(contactIslandId == bodyIslandId);
                        }
                    }
                    else
                    {
                        B3_ASSERT(contact.islandId == B3_NULL_INDEX);
                    }

                    contactKey = contact.edges[edgeIndex].nextKey;
                }

                int jointKey = body.headJointKey;
                while (jointKey != B3_NULL_INDEX)
                {
                    int jointId = jointKey >> 1;
                    int edgeIndex = jointKey & 1;

                    B3Joint joint = b3Array_Get(ref world.joints, jointId);

                    int otherEdgeIndex = edgeIndex ^ 1;

                    B3Body otherBody = b3Array_Get(ref world.bodies, joint.edges[otherEdgeIndex].bodyId);

                    if (bodySetIndex == (int)B3SetType.b3_disabledSet || otherBody.setIndex == (int)B3SetType.b3_disabledSet)
                    {
                        B3_ASSERT(joint.islandId == B3_NULL_INDEX);
                    }
                    else if (bodySetIndex == (int)B3SetType.b3_staticSet)
                    {
                        // Intentional nesting
                        if (otherBody.setIndex == (int)B3SetType.b3_staticSet)
                        {
                            B3_ASSERT(joint.islandId == B3_NULL_INDEX);
                        }
                    }
                    else if (body.type != B3BodyType.b3_dynamicBody && otherBody.type != B3BodyType.b3_dynamicBody)
                    {
                        B3_ASSERT(joint.islandId == B3_NULL_INDEX);
                    }
                    else
                    {
                        int jointIslandId = joint.islandId;
                        B3_ASSERT(jointIslandId == bodyIslandId);
                    }

                    jointKey = joint.edges[edgeIndex].nextKey;
                }
            }
        }

        /// <summary>
        /// Validates solver sets, but not island connectivity
        /// </summary>
        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateSolverSets(B3World world)
        {
            B3_ASSERT(b3GetIdCapacity(world.bodyIdPool) == world.bodies.count);
            B3_ASSERT(b3GetIdCapacity(world.contactIdPool) == world.contacts.count);
            B3_ASSERT(b3GetIdCapacity(world.jointIdPool) == world.joints.count);
            B3_ASSERT(b3GetIdCapacity(world.islandIdPool) == world.islands.count);
            B3_ASSERT(b3GetIdCapacity(world.solverSetIdPool) == b3GetSolverSetCount(world));

            // Ensure the encoded body sim indices are correct.
            for (int contactIndex = 0; contactIndex < world.contacts.count; ++contactIndex)
            {
                B3Contact contact = world.contacts.data[contactIndex];
                if (contact.contactId == B3_NULL_INDEX)
                {
                    continue;
                }

                B3Body bodyA = b3Array_Get(ref world.bodies, contact.edges[0].bodyId);
                B3Body bodyB = b3Array_Get(ref world.bodies, contact.edges[1].bodyId);
                B3_ASSERT(contact.encodedBodySimA == b3EncodeBodySimIndex(bodyA));
                B3_ASSERT(contact.encodedBodySimB == b3EncodeBodySimIndex(bodyB));
            }

            int activeSetCount = 0;
            int totalBodyCount = 0;
            int totalJointCount = 0;
            int totalContactCount = 0;
            int totalIslandCount = 0;

            // Validate all solver sets
            int setCount = b3GetSolverSetCount(world);
            for (int setIndex = 0; setIndex < setCount; ++setIndex)
            {
                B3SolverSet set = b3GetSolverSet(world, setIndex);
                if (set.setIndex != B3_NULL_INDEX)
                {
                    activeSetCount += 1;

                    if (setIndex == (int)B3SetType.b3_staticSet)
                    {
                        B3_ASSERT(set.contactIndices.count == 0);
                        B3_ASSERT(set.islandSims.count == 0);
                        B3_ASSERT(set.bodyStates.count == 0);
                    }
                    else if (setIndex == (int)B3SetType.b3_disabledSet)
                    {
                        B3_ASSERT(set.islandSims.count == 0);
                        B3_ASSERT(set.bodyStates.count == 0);
                    }
                    else if (setIndex == (int)B3SetType.b3_awakeSet)
                    {
                        B3_ASSERT(set.bodySims.count == set.bodyStates.count);
                        B3_ASSERT(set.jointSims.count == 0);
                    }
                    else
                    {
                        B3_ASSERT(set.bodyStates.count == 0);
                    }

                    // Validate bodies
                    {
                        B3Body[] bodies = world.bodies.data;
                        B3_ASSERT(set.bodySims.count >= 0);
                        totalBodyCount += set.bodySims.count;
                        for (int i = 0; i < set.bodySims.count; ++i)
                        {
                            ref B3BodySim bodySim = ref set.bodySims.data[i];

                            int bodyId = bodySim.bodyId;
                            B3_ASSERT(0 <= bodyId && bodyId < world.bodies.count);
                            B3Body body = bodies[bodyId];
                            B3_ASSERT(body.setIndex == setIndex);
                            B3_ASSERT(body.localIndex == i);

                            uint syncedFlags = body.flags & ~((uint)B3BodyFlags.b3_isFast | (uint)B3BodyFlags.b3_bodyTransientFlags);
                            B3_ASSERT((bodySim.flags & syncedFlags) == syncedFlags);

                            ref B3BodyState bodyState = ref b3GetBodyState(world, body);
                            if (!Unsafe.IsNullRef(ref bodyState))
                            {
                                B3_ASSERT((bodyState.flags & syncedFlags) == syncedFlags);
                            }

                            if (body.type == B3BodyType.b3_dynamicBody)
                            {
                                B3_ASSERT((body.flags & (uint)B3BodyFlags.b3_dynamicFlag) != 0);
                            }

                            if (setIndex == (int)B3SetType.b3_disabledSet)
                            {
                                B3_ASSERT(body.headContactKey == B3_NULL_INDEX);
                            }

                            // Validate body shapes
                            int prevShapeId = B3_NULL_INDEX;
                            int shapeId = body.headShapeId;
                            while (shapeId != B3_NULL_INDEX)
                            {
                                B3Shape shape = b3Array_Get(ref world.shapes, shapeId);
                                B3_ASSERT(shape.id == shapeId);
                                B3_ASSERT(shape.prevShapeId == prevShapeId);

                                if (setIndex == (int)B3SetType.b3_disabledSet)
                                {
                                    B3_ASSERT(shape.proxyKey == B3_NULL_INDEX);
                                }
                                else if (setIndex == (int)B3SetType.b3_staticSet)
                                {
                                    B3_ASSERT((B3BodyType)(shape.proxyKey & 3) == B3BodyType.b3_staticBody);
                                }
                                else
                                {
                                    B3BodyType proxyType = ((B3BodyType)(shape.proxyKey & 3));
                                    B3_ASSERT(proxyType == B3BodyType.b3_kinematicBody || proxyType == B3BodyType.b3_dynamicBody);
                                }

                                prevShapeId = shapeId;
                                shapeId = shape.nextShapeId;
                            }

                            // Validate body contacts
                            int contactKey = body.headContactKey;
                            while (contactKey != B3_NULL_INDEX)
                            {
                                int contactId = contactKey >> 1;
                                int edgeIndex = contactKey & 1;

                                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                                B3_ASSERT(contact.setIndex != (int)B3SetType.b3_staticSet);
                                B3_ASSERT(contact.edges[0].bodyId == bodyId || contact.edges[1].bodyId == bodyId);
                                contactKey = contact.edges[edgeIndex].nextKey;
                            }

                            // Validate body joints
                            int jointKey = body.headJointKey;
                            while (jointKey != B3_NULL_INDEX)
                            {
                                int jointId = jointKey >> 1;
                                int edgeIndex = jointKey & 1;

                                B3Joint joint = b3Array_Get(ref world.joints, jointId);

                                int otherEdgeIndex = edgeIndex ^ 1;

                                B3Body otherBody = b3Array_Get(ref world.bodies, joint.edges[otherEdgeIndex].bodyId);

                                if (setIndex == (int)B3SetType.b3_disabledSet || otherBody.setIndex == (int)B3SetType.b3_disabledSet)
                                {
                                    B3_ASSERT(joint.setIndex == (int)B3SetType.b3_disabledSet);
                                }
                                else if (setIndex == (int)B3SetType.b3_staticSet && otherBody.setIndex == (int)B3SetType.b3_staticSet)
                                {
                                    B3_ASSERT(joint.setIndex == (int)B3SetType.b3_staticSet);
                                }
                                else if (body.type != B3BodyType.b3_dynamicBody && otherBody.type != B3BodyType.b3_dynamicBody)
                                {
                                    B3_ASSERT(joint.setIndex == (int)B3SetType.b3_staticSet);
                                }
                                else if (setIndex == (int)B3SetType.b3_awakeSet)
                                {
                                    B3_ASSERT(joint.setIndex == (int)B3SetType.b3_awakeSet);
                                }
                                else if (setIndex >= (int)B3SetType.b3_firstSleepingSet)
                                {
                                    B3_ASSERT(joint.setIndex == setIndex);
                                }

                                ref B3JointSim jointSim = ref b3GetJointSim(world, joint);
                                B3_ASSERT(jointSim.jointId == jointId);
                                B3_ASSERT(jointSim.bodyIdA == joint.edges[0].bodyId);
                                B3_ASSERT(jointSim.bodyIdB == joint.edges[1].bodyId);

                                jointKey = joint.edges[edgeIndex].nextKey;
                            }
                        }
                    }

                    // Validate contacts
                    {
                        B3_ASSERT(set.contactIndices.count >= 0);
                        totalContactCount += set.contactIndices.count;
                        for (int i = 0; i < set.contactIndices.count; ++i)
                        {
                            int contactIndex = set.contactIndices.data[i];
                            B3Contact contact = b3Array_Get(ref world.contacts, contactIndex);
                            if (setIndex == (int)B3SetType.b3_awakeSet)
                            {
                                // contact should be non-touching if awake
                                // or it could be this contact hasn't been transferred yet
                                B3_ASSERT(contact.manifoldCount == 0 || (contact.flags & (uint)B3ContactFlags.b3_simStartedTouching) != 0);
                            }
                            B3_ASSERT(contact.setIndex == setIndex);
                            B3_ASSERT(contact.colorIndex == B3_NULL_INDEX);
                            B3_ASSERT(contact.localIndex == i);
                        }
                    }

                    // Validate joints
                    {
                        B3_ASSERT(set.jointSims.count >= 0);
                        totalJointCount += set.jointSims.count;
                        for (int i = 0; i < set.jointSims.count; ++i)
                        {
                            ref B3JointSim jointSim = ref set.jointSims.data[i];
                            B3Joint joint = b3Array_Get(ref world.joints, jointSim.jointId);
                            B3_ASSERT(joint.setIndex == setIndex);
                            B3_ASSERT(joint.colorIndex == B3_NULL_INDEX);
                            B3_ASSERT(joint.localIndex == i);
                        }
                    }

                    // Validate islands
                    {
                        B3_ASSERT(set.islandSims.count >= 0);
                        totalIslandCount += set.islandSims.count;
                        for (int i = 0; i < set.islandSims.count; ++i)
                        {
                            ref B3IslandSim islandSim = ref set.islandSims.data[i];
                            B3Island island = b3Array_Get(ref world.islands, islandSim.islandId);
                            B3_ASSERT(island.setIndex == setIndex);
                            B3_ASSERT(island.localIndex == i);
                        }
                    }
                }
                else
                {
                    B3_ASSERT(set.bodySims.count == 0);
                    B3_ASSERT(set.contactIndices.count == 0);
                    B3_ASSERT(set.jointSims.count == 0);
                    B3_ASSERT(set.islandSims.count == 0);
                    B3_ASSERT(set.bodyStates.count == 0);
                }
            }

            int setIdCount = b3GetIdCount(world.solverSetIdPool);
            B3_ASSERT(activeSetCount == setIdCount);

            int bodyIdCount = b3GetIdCount(world.bodyIdPool);
            B3_ASSERT(totalBodyCount == bodyIdCount);

            int islandIdCount = b3GetIdCount(world.islandIdPool);
            B3_ASSERT(totalIslandCount == islandIdCount);

            // Validate constraint graph
            for (int colorIndex = 0; colorIndex < B3_GRAPH_COLOR_COUNT; ++colorIndex)
            {
                B3GraphColor color = world.constraintGraph.colors[colorIndex];
                int bitCount = 0;

                B3_ASSERT(color.convexContacts.count >= 0);
                totalContactCount += color.convexContacts.count;
                for (int i = 0; i < color.convexContacts.count; ++i)
                {
                    int contactId = color.convexContacts.data[i];
                    B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                    // contact should be touching in the constraint graph or awaiting transfer to non-touching
                    B3_ASSERT(contact.manifoldCount > 0 || (contact.flags & (uint)((int)B3ContactFlags.b3_simStoppedTouching | (int)B3ContactFlags.b3_simDisjoint)) != 0);
                    B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(contact.colorIndex == colorIndex);
                    B3_ASSERT(contact.localIndex == i);

                    int bodyIdA = contact.edges[0].bodyId;
                    int bodyIdB = contact.edges[1].bodyId;

                    if (colorIndex < B3_OVERFLOW_INDEX)
                    {
                        B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
                        B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);
                        B3_ASSERT(b3GetBit(color.bodySet, (uint)bodyIdA) == (bodyA.type == B3BodyType.b3_dynamicBody));
                        B3_ASSERT(b3GetBit(color.bodySet, (uint)bodyIdB) == (bodyB.type == B3BodyType.b3_dynamicBody));

                        bitCount += bodyA.type == B3BodyType.b3_dynamicBody ? 1 : 0;
                        bitCount += bodyB.type == B3BodyType.b3_dynamicBody ? 1 : 0;
                    }
                }

                totalContactCount += color.contacts.count;
                for (int i = 0; i < color.contacts.count; ++i)
                {
                    int contactId = color.contacts.data[i].contactId;
                    B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                    // contact should be touching in the constraint graph or awaiting transfer to non-touching
                    B3_ASSERT(contact.manifoldCount > 0 || (contact.flags & (uint)((int)B3ContactFlags.b3_simStoppedTouching | (int)B3ContactFlags.b3_simDisjoint)) != 0);
                    B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(contact.colorIndex == colorIndex);
                    B3_ASSERT(contact.localIndex == i);

                    int bodyIdA = contact.edges[0].bodyId;
                    int bodyIdB = contact.edges[1].bodyId;

                    if (colorIndex < B3_OVERFLOW_INDEX)
                    {
                        B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
                        B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);
                        B3_ASSERT(b3GetBit(color.bodySet, (uint)bodyIdA) == (bodyA.type == B3BodyType.b3_dynamicBody));
                        B3_ASSERT(b3GetBit(color.bodySet, (uint)bodyIdB) == (bodyB.type == B3BodyType.b3_dynamicBody));

                        bitCount += bodyA.type == B3BodyType.b3_dynamicBody ? 1 : 0;
                        bitCount += bodyB.type == B3BodyType.b3_dynamicBody ? 1 : 0;
                    }
                }

                B3_ASSERT(color.jointSims.count >= 0);
                totalJointCount += color.jointSims.count;
                for (int i = 0; i < color.jointSims.count; ++i)
                {
                    ref B3JointSim jointSim = ref color.jointSims.data[i];
                    B3Joint joint = b3Array_Get(ref world.joints, jointSim.jointId);
                    B3_ASSERT(joint.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(joint.colorIndex == colorIndex);
                    B3_ASSERT(joint.localIndex == i);

                    int bodyIdA = joint.edges[0].bodyId;
                    int bodyIdB = joint.edges[1].bodyId;

                    if (colorIndex < B3_OVERFLOW_INDEX)
                    {
                        B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
                        B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);
                        B3_ASSERT(b3GetBit(color.bodySet, (uint)bodyIdA) == (bodyA.type == B3BodyType.b3_dynamicBody));
                        B3_ASSERT(b3GetBit(color.bodySet, (uint)bodyIdB) == (bodyB.type == B3BodyType.b3_dynamicBody));

                        bitCount += bodyA.type == B3BodyType.b3_dynamicBody ? 1 : 0;
                        bitCount += bodyB.type == B3BodyType.b3_dynamicBody ? 1 : 0;
                    }
                }

                // Validate the bit population for this graph color
                B3_ASSERT(bitCount == b3CountSetBits(ref color.bodySet));
            }

            int contactIdCount = b3GetIdCount(world.contactIdPool);
            B3_ASSERT(totalContactCount == contactIdCount);
            B3_ASSERT(totalContactCount == (int)world.broadPhase.pairSet.count);

            int jointIdCount = b3GetIdCount(world.jointIdPool);
            B3_ASSERT(totalJointCount == jointIdCount);

            // Validate shapes
            // This is very slow on compounds
        }

        /// <summary>
        /// Validate contact touching status.
        /// </summary>
        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateContacts(B3World world)
        {
            B3ConstraintGraph graph = world.constraintGraph;
            int contactCount = world.contacts.count;
            B3_ASSERT(contactCount == b3GetIdCapacity(world.contactIdPool));
            int allocatedContactCount = 0;

            for (int contactIndex = 0; contactIndex < contactCount; ++contactIndex)
            {
                B3Contact contact = b3Array_Get(ref world.contacts, contactIndex);
                if (contact.contactId == B3_NULL_INDEX)
                {
                    continue;
                }

                B3_ASSERT(contact.contactId == contactIndex);

                allocatedContactCount += 1;

                bool touching = (contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0;

                int setId = contact.setIndex;
                B3SolverSet set = b3GetSolverSet(world, setId);

                if (setId == (int)B3SetType.b3_awakeSet)
                {
                    if (touching)
                    {
                        B3_ASSERT(0 <= contact.colorIndex && contact.colorIndex < B3_GRAPH_COLOR_COUNT);

                        if ((contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0 || contact.colorIndex == B3_OVERFLOW_INDEX)
                        {
                            B3GraphColor color = graph.colors[contact.colorIndex];
                            int contactId = b3Array_Get(ref color.contacts, contact.localIndex).contactId;
                            B3_ASSERT(contactId == contactIndex);
                        }
                        else
                        {
                            B3GraphColor color = graph.colors[contact.colorIndex];
                            int contactId = b3Array_Get(ref color.convexContacts, contact.localIndex);
                            B3_ASSERT(contactId == contactIndex);
                        }
                    }
                    else
                    {
                        B3_ASSERT(contact.colorIndex == B3_NULL_INDEX);
                        B3_ASSERT(contact.manifolds == null);
                        B3_ASSERT(contact.manifoldCount == 0);

                        ref int index = ref b3Array_Get(ref set.contactIndices, contact.localIndex);
                        B3_ASSERT(index == contactIndex);
                    }
                }
                else if (setId >= (int)B3SetType.b3_firstSleepingSet)
                {
                    // Only touching contacts allowed in a sleeping set
                    B3_ASSERT(touching == true);
                    B3_ASSERT(contact.manifolds != null);
                    B3_ASSERT(contact.manifoldCount > 0);
                    ref int index = ref b3Array_Get(ref set.contactIndices, contact.localIndex);
                    B3_ASSERT(index == contactIndex);
                }
                else
                {
                    // Sleeping and non-touching contacts belong in the disabled set
                    B3_ASSERT(touching == false && setId == (int)B3SetType.b3_disabledSet);
                    B3_ASSERT(contact.manifolds == null);
                    B3_ASSERT(contact.manifoldCount == 0);
                    ref int index = ref b3Array_Get(ref set.contactIndices, contact.localIndex);
                    B3_ASSERT(index == contactIndex);
                }

                if ((contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0)
                {
                    int cacheCount = contact.meshContact.triangleCache.count;
                    if (cacheCount > 0)
                    {
                        B3_ASSERT(contact.meshContact.triangleCache.data != null);
                        B3_ASSERT(contact.meshContact.triangleCache.capacity >= cacheCount);

                        B3Shape shapeA = b3Array_Get(ref world.shapes, contact.shapeIdA);
                        if (shapeA.type == B3ShapeType.b3_meshShape)
                        {
                            int triangleCount = shapeA.us.mesh.data.triangleCount;
                            for (int i = 0; i < cacheCount; ++i)
                            {
                                int triangleIndex = contact.meshContact.triangleCache.data[i].triangleIndex;
                                B3_ASSERT(0 <= triangleIndex && triangleIndex < triangleCount);
                            }
                        }
                        else if (shapeA.type == B3ShapeType.b3_heightShape)
                        {
                            int triangleCount = b3GetHeightFieldTriangleCount(shapeA.us.heightField);
                            for (int i = 0; i < cacheCount; ++i)
                            {
                                int triangleIndex = contact.meshContact.triangleCache.data[i].triangleIndex;
                                B3_ASSERT(0 <= triangleIndex && triangleIndex < triangleCount);
                            }
                        }
                        else
                        {
                            B3_ASSERT(shapeA.type == B3ShapeType.b3_compoundShape);
                            B3ChildShape child = b3GetCompoundChild(shapeA.us.compound, contact.childIndex);
                            B3_ASSERT(child.type == B3ShapeType.b3_meshShape);

                            int triangleCount = child.mesh.data.triangleCount;
                            for (int i = 0; i < cacheCount; ++i)
                            {
                                int triangleIndex = contact.meshContact.triangleCache.data[i].triangleIndex;
                                B3_ASSERT(0 <= triangleIndex && triangleIndex < triangleCount);
                            }
                        }
                    }
                }
            }

            int contactIdCount = b3GetIdCount(world.contactIdPool);
            B3_ASSERT(allocatedContactCount == contactIdCount);
        }
    }
}
