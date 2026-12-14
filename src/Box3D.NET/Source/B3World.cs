// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Buffers;

namespace Box3D.NET
{
    /// <summary>
    /// The world struct manages all physics entities, dynamic simulation,  and asynchronous queries.
    /// The world also contains efficient memory management facilities.
    /// </summary>
    public class B3World
    {
        public B3Stack stack = new B3Stack();
        public B3BroadPhase broadPhase = new B3BroadPhase();
        public B3ConstraintGraph constraintGraph = new B3ConstraintGraph();

        /// <summary>
        /// Manifold allocators have one allocator for each manifold count.
        /// </summary>
        public B3BlockAllocator[] manifoldAllocators = b3Alloc<B3BlockAllocator>(8);
        public B3Mutex manifoldAllocatorMutex;

        /// <summary>
        /// The body id pool is used to allocate and recycle body ids. Body ids
        /// provide a stable identifier for users, but incur caches misses when used
        /// to access body data. Aligns with b3Body.
        /// </summary>
        public B3IdPool bodyIdPool;

        /// <summary>
        /// This is a sparse array that maps body ids to the body data
        /// stored in solver sets. As sims move within a set or across set.
        /// Indices come from id pool.
        /// </summary>
        public B3Array<B3Body> bodies;

        /// <summary>
        /// Provides free list for solver sets.
        /// </summary>
        public B3IdPool solverSetIdPool;

        /// <summary>
        /// Solvers sets allow body sims to be stored in contiguous arrays. The first holds static bodies. The second set
        /// holds disabled bodies. The third holds awake bodies. A growable array holds the sleeping islands.
        /// This is split up so that the static set can be accessed without being remapped during a static query while
        /// the physics step is concurrently putting an island to sleep (race condition).
        /// </summary>
        public B3SolverSet[] fixedSets = b3Alloc<B3SolverSet>(3);
        public B3Array<B3SolverSet> sleepingSets;

        /// <summary>
        /// Used to create stable ids for joints
        /// </summary>
        public B3IdPool jointIdPool;

        /// <summary>
        /// This is a sparse array that maps joint ids to the joint data stored in the constraint graph
        /// or in the solver sets.
        /// </summary>
        public B3Array<B3Joint> joints;

        /// <summary>
        /// Used to create stable ids for contacts
        /// </summary>
        public B3IdPool contactIdPool;

        /// <summary>
        /// This is a sparse array that maps contact ids to the contact data stored in the constraint graph
        /// or in the solver sets.
        /// </summary>
        public B3Array<B3Contact> contacts;

        /// <summary>
        /// Used to create stable ids for islands
        /// </summary>
        public B3IdPool islandIdPool;

        /// <summary>
        /// This is a sparse array that maps island ids to the island data stored in the solver sets.
        /// </summary>
        public B3Array<B3Island> islands;
        public B3IdPool shapeIdPool;

        /// <summary>
        /// These are sparse arrays that point into the pools above
        /// </summary>
        public B3Array<B3Shape> shapes;

        /// <summary>
        /// This follows the shape array and is split out for the hot path in the narrow phase.
        /// </summary>
        public B3Array<B3AABB> fatAABBs;

        /// <summary>
        /// Compound shapes are static only, so only the broad-phase static pass can meet one. This
        /// lets a world without compounds skip the shape type read in the pair batch.
        /// </summary>
        public int compoundShapeCount;

        /// <summary>
        /// Reference counted store of shared hull data keyed by content. Shapes hold a
        /// pointer to the hull stored in the db. Type erased to avoid leaking the verstable map
        /// type into this header.
        /// </summary>
        public object hullDatabase;

        /// <summary>
        /// Name cache for shape and body names. This works with recording.
        /// </summary>
        public B3NameCache names = new B3NameCache();

        /// <summary>
        /// This is a dense array of sensor data.
        /// </summary>
        public B3Array<B3Sensor> sensors;

        /// <summary>
        /// Per thread storage
        /// </summary>
        public B3Array<B3TaskContext> taskContexts;
        public B3Array<B3SensorTaskContext> sensorTaskContexts;
        public B3Array<B3BodyMoveEvent> bodyMoveEvents;
        public B3Array<B3SensorBeginTouchEvent> sensorBeginEvents;
        public B3Array<B3ContactBeginTouchEvent> contactBeginEvents;

        /// <summary>
        /// End events are double buffered so that the user doesn't need to flush events
        /// </summary>
        public B3FixedArray2<B3Array<B3SensorEndTouchEvent>> sensorEndEvents;
        public B3FixedArray2<B3Array<B3ContactEndTouchEvent>> contactEndEvents;
        public int endEventArrayIndex;
        public B3Array<B3ContactHitEvent> contactHitEvents;
        public B3Array<B3JointEvent> jointEvents;

        /// <summary>
        /// Used to track debug draw
        /// </summary>
        public B3BitSet debugBodySet;
        public B3BitSet debugJointSet;
        public B3BitSet debugContactSet;
        public B3BitSet debugIslandSet;
        public b3CreateDebugShapeCallback createDebugShape;
        public b3DestroyDebugShapeCallback destroyDebugShape;
        public object userDebugShapeContext;

        /// <summary>
        /// Id that is incremented every time step
        /// </summary>
        public ulong stepIndex;

        /// <summary>
        /// Identify islands for splitting as follows:
        /// - I want to split islands so smaller islands can sleep
        /// - when a body comes to rest and its sleep timer trips, I can look at the island and flag it for splitting
        ///   if it has removed constraints
        /// - islands that have removed constraints must be put split first because I don't want to wake bodies incorrectly
        /// - otherwise I can use the awake islands that have bodies wanting to sleep as the splitting candidates
        /// - if no bodies want to sleep then there is no reason to perform island splitting
        /// </summary>
        public int splitIslandId;
        public Vector3 gravity;
        public float hitEventThreshold;
        public float restitutionThreshold;
        public int restitutionIterations;
        public bool enableRestitutionPropagation;
        public float maxLinearSpeed;
        public float isotropicInertiaTolerance;
        public float contactSpeed;
        public float contactHertz;
        public float contactDampingRatio;
        public float contactRecycleDistance;
        public b3FrictionCallback frictionCallback;
        public b3RestitutionCallback restitutionCallback;
        public ushort generation;
        public B3Profile profile;
        public int satCallCount;
        public int satCacheHitCount;
        public B3FixedArray8<int> manifoldCounts;
        public B3Capacity maxCapacity;
        public b3PreSolveFcn preSolveFcn;
        public object preSolveContext;
        public b3CustomFilterFcn customFilterFcn;
        public object customFilterContext;
        public int workerCount;
        public int simdWidth;
        public b3EnqueueTaskCallback enqueueTaskFcn;
        public b3FinishTaskCallback finishTaskFcn;
        public object userTaskContext;
        public B3StepContext stepContext;
        public B3Scheduler scheduler;
        public bool useScheduler;
        public object userData;

        /// <summary>
        /// latest inverse sub-step
        /// </summary>
        public float inv_h;

        /// <summary>
        /// latest inverse full-step
        /// </summary>
        public float inv_dt;
        public ushort worldId;
        public bool enableSleep;

        /// <summary>
        /// This indicates there is a world write operation in progress. This is for debugging and
        /// not a real mutex. This should have minimal performance impact.
        /// </summary>
        public bool locked;
        public bool enableWarmStarting;
        public bool enableContinuous;
        public bool enableSpeculative;
        public bool inUse;

        public void CopyFrom(B3World other)
        {
            stack = other.stack;
            broadPhase.CopyFrom(other.broadPhase);
            constraintGraph.CopyFrom(other.constraintGraph);
            manifoldAllocators = (B3BlockAllocator[])other.manifoldAllocators.Clone();
            manifoldAllocatorMutex = other.manifoldAllocatorMutex;
            bodyIdPool = other.bodyIdPool;
            bodies = other.bodies;
            solverSetIdPool = other.solverSetIdPool;
            for (int i = 0; i < fixedSets.Length; ++i)
            {
                fixedSets[i].CopyFrom(other.fixedSets[i]);
            }
            sleepingSets = other.sleepingSets;
            jointIdPool = other.jointIdPool;
            joints = other.joints;
            contactIdPool = other.contactIdPool;
            contacts = other.contacts;
            islandIdPool = other.islandIdPool;
            islands = other.islands;
            shapeIdPool = other.shapeIdPool;
            shapes = other.shapes;
            fatAABBs = other.fatAABBs;
            compoundShapeCount = other.compoundShapeCount;
            hullDatabase = other.hullDatabase;
            names = other.names;
            sensors = other.sensors;
            taskContexts = other.taskContexts;
            sensorTaskContexts = other.sensorTaskContexts;
            bodyMoveEvents = other.bodyMoveEvents;
            sensorBeginEvents = other.sensorBeginEvents;
            contactBeginEvents = other.contactBeginEvents;
            sensorEndEvents = other.sensorEndEvents;
            contactEndEvents = other.contactEndEvents;
            endEventArrayIndex = other.endEventArrayIndex;
            contactHitEvents = other.contactHitEvents;
            jointEvents = other.jointEvents;
            debugBodySet = other.debugBodySet;
            debugJointSet = other.debugJointSet;
            debugContactSet = other.debugContactSet;
            debugIslandSet = other.debugIslandSet;
            createDebugShape = other.createDebugShape;
            destroyDebugShape = other.destroyDebugShape;
            userDebugShapeContext = other.userDebugShapeContext;
            stepIndex = other.stepIndex;
            splitIslandId = other.splitIslandId;
            gravity = other.gravity;
            hitEventThreshold = other.hitEventThreshold;
            restitutionThreshold = other.restitutionThreshold;
            restitutionIterations = other.restitutionIterations;
            enableRestitutionPropagation = other.enableRestitutionPropagation;
            maxLinearSpeed = other.maxLinearSpeed;
            isotropicInertiaTolerance = other.isotropicInertiaTolerance;
            contactSpeed = other.contactSpeed;
            contactHertz = other.contactHertz;
            contactDampingRatio = other.contactDampingRatio;
            contactRecycleDistance = other.contactRecycleDistance;
            frictionCallback = other.frictionCallback;
            restitutionCallback = other.restitutionCallback;
            generation = other.generation;
            profile = other.profile;
            satCallCount = other.satCallCount;
            satCacheHitCount = other.satCacheHitCount;
            manifoldCounts = other.manifoldCounts;
            maxCapacity = other.maxCapacity;
            preSolveFcn = other.preSolveFcn;
            preSolveContext = other.preSolveContext;
            customFilterFcn = other.customFilterFcn;
            customFilterContext = other.customFilterContext;
            workerCount = other.workerCount;
            simdWidth = other.simdWidth;
            enqueueTaskFcn = other.enqueueTaskFcn;
            finishTaskFcn = other.finishTaskFcn;
            userTaskContext = other.userTaskContext;
            stepContext = other.stepContext;
            scheduler = other.scheduler;
            useScheduler = other.useScheduler;
            userData = other.userData;
            inv_h = other.inv_h;
            inv_dt = other.inv_dt;
            worldId = other.worldId;
            enableSleep = other.enableSleep;
            locked = other.locked;
            enableWarmStarting = other.enableWarmStarting;
            enableContinuous = other.enableContinuous;
            enableSpeculative = other.enableSpeculative;
            inUse = other.inUse;
        }

        public B3World Clone()
        {
            B3World r = new B3World();
            r.CopyFrom(this);
            return r;
        }
    }
}
