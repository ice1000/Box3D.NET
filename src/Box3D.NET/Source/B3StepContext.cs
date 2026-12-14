// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System;
using static Box3D.NET.B3Buffers;

namespace Box3D.NET
{
    /// <summary>
    /// Context for a time step. Recreated each time step.
    /// </summary>
    public class B3StepContext
    {
        public B3StepPhase phase;
        public bool pairsUpdated;
        public bool treeStaged;
        public bool treeLaunched;
        public bool solveSkipped;
        public bool joinTree;
        public bool signalSemaphores;
        public int batchTaskBase;
        public int batchTaskCount;
        public int taskCount;
        public int enqueueCount;
        public B3Task[] tasks = new B3Task[34];
        public B3StepTask[] stepTasks = b3Alloc<B3StepTask>(34);
        public B3ParallelForShared parallelFor = new B3ParallelForShared();
        public B3ParallelForTask[] parallelForTasks = b3Alloc<B3ParallelForTask>(32);
        public B3WorkerContext[] workerContexts = b3Alloc<B3WorkerContext>(32);
        public B3Semaphore batchSemaphore;
        public B3Semaphore treeSemaphore;
        public ulong stepTicks;
        public ulong pairTicks;
        public ulong collideTicks;
        public ulong solveTicks;
        public ulong constraintTicks;
        public ulong transformTicks;
        public ulong bulletTicks;
        public ulong sensorTicks;
        public int awakeBodyCount;
        public int collideContactCount;
        public B3SyncBlock[] bodyBlocks;
        public B3SyncBlock[] convexBlocks;
        public B3SyncBlock[] meshBlocks;
        public B3SyncBlock[] jointBlocks;
        public B3SyncBlock[] graphBlocks;
        public int[] meshLaneOrder;

        /// <summary>
        /// time step
        /// </summary>
        public float dt;

        /// <summary>
        /// inverse time step (0 if dt == 0).
        /// </summary>
        public float inv_dt;

        /// <summary>
        /// sub-step
        /// </summary>
        public float h;
        public float inv_h;
        public int subStepCount;
        public B3Softness contactSoftness;
        public B3Softness staticSoftness;
        public float maxLinearVelocity;
        public B3World world;
        public B3ConstraintGraph graph;

        /// <summary>
        /// shortcut to body states from awake set
        /// </summary>
        public B3BodyState[] states;

        /// <summary>
        /// shortcut to body sims from awake set
        /// </summary>
        public B3BodySim[] sims;

        /// <summary>
        /// shortcut to body sims from static set
        /// </summary>
        public B3BodySim[] staticSims;

        /// <summary>
        /// array of all shape ids for shapes that have enlarged AABBs
        /// </summary>
        public int[] enlargedShapes;
        public int enlargedShapeCount;

        /// <summary>
        /// Array of bullet bodies that need continuous collision handling
        /// </summary>
        public int[] bulletBodies;
        public B3AtomicInt bulletBodyCount;
        public B3AtomicInt anyRestitution;

        /// <summary>
        /// Contact ids for simplified parallel-for access. Used in narrow-phase.
        /// These contacts may or may not be touching. They are associated with awake bodies.
        /// </summary>
        public int[] awakeContactIndices;

        /// <summary>
        /// Flat view of the wide contact constraint array used by prepare and store.
        /// widePrepareSpans has activeColorCount + 1 entries, the last being a sentinel
        /// at wideContactCount. wideConstraints is the contiguous base
        /// pointer. Per-color slices live at colors[i].wideConstraints.
        /// </summary>
        public B3WideConstraints wideConstraints;
        public B3FixedArray25<B3WidePrepareSpan> widePrepareSpans;
        public int wideContactCount;
        public B3WideConstraints wideMeshConstraints;
        public B3Slice<int> wideMeshManifoldStarts;
        public B3FixedArray25<B3MeshPrepareSpan> meshPrepareSpans;
        public B3FixedArray25<B3JointPrepareSpan> jointPrepareSpans;
        public int activeColorCount;
        public int workerCount;
        public B3SolverStage[] stages;
        public int stageCount;
        public int orchestratorIndex;
        public bool enableWarmStarting;

        /// <summary>
        /// padding to prevent false sharing
        /// </summary>
        public byte[] padding1 = new byte[64];

        /// <summary>
        /// This atomic is central to multi-threaded solver task synchronization.
        /// It prevents ABA problems by monotonically growing as the solver advances.
        /// This means a delayed worker thread will catch up without repeating already completed
        /// work (causing a race condition).
        /// sync index (16-bits) | stage type (16-bits)
        /// </summary>
        public B3AtomicU32 atomicSyncBits;

        /// <summary>
        /// padding to prevent false sharing
        /// </summary>
        public byte[] padding2 = new byte[64];
        public B3AtomicInt orchestratorClaimed;

        /// <summary>
        /// padding to prevent false sharing
        /// </summary>
        public byte[] padding3 = new byte[64];
        public B3AtomicInt pendingCount;
        public B3AtomicInt treePending;

        public void CopyFrom(B3StepContext other)
        {
            phase = other.phase;
            pairsUpdated = other.pairsUpdated;
            treeStaged = other.treeStaged;
            treeLaunched = other.treeLaunched;
            solveSkipped = other.solveSkipped;
            joinTree = other.joinTree;
            signalSemaphores = other.signalSemaphores;
            batchTaskBase = other.batchTaskBase;
            batchTaskCount = other.batchTaskCount;
            taskCount = other.taskCount;
            enqueueCount = other.enqueueCount;
            Array.Copy(other.tasks, tasks, tasks.Length);
            for (int i = 0; i < stepTasks.Length; ++i)
            {
                stepTasks[i].CopyFrom(other.stepTasks[i]);
            }
            parallelFor.CopyFrom(other.parallelFor);
            for (int i = 0; i < parallelForTasks.Length; ++i)
            {
                parallelForTasks[i].CopyFrom(other.parallelForTasks[i]);
            }
            for (int i = 0; i < workerContexts.Length; ++i)
            {
                workerContexts[i].CopyFrom(other.workerContexts[i]);
            }
            batchSemaphore = other.batchSemaphore;
            treeSemaphore = other.treeSemaphore;
            stepTicks = other.stepTicks;
            pairTicks = other.pairTicks;
            collideTicks = other.collideTicks;
            solveTicks = other.solveTicks;
            constraintTicks = other.constraintTicks;
            transformTicks = other.transformTicks;
            bulletTicks = other.bulletTicks;
            sensorTicks = other.sensorTicks;
            awakeBodyCount = other.awakeBodyCount;
            collideContactCount = other.collideContactCount;
            bodyBlocks = other.bodyBlocks;
            convexBlocks = other.convexBlocks;
            meshBlocks = other.meshBlocks;
            jointBlocks = other.jointBlocks;
            graphBlocks = other.graphBlocks;
            meshLaneOrder = other.meshLaneOrder;
            dt = other.dt;
            inv_dt = other.inv_dt;
            h = other.h;
            inv_h = other.inv_h;
            subStepCount = other.subStepCount;
            contactSoftness = other.contactSoftness;
            staticSoftness = other.staticSoftness;
            maxLinearVelocity = other.maxLinearVelocity;
            world = other.world;
            graph = other.graph;
            states = other.states;
            sims = other.sims;
            staticSims = other.staticSims;
            enlargedShapes = other.enlargedShapes;
            enlargedShapeCount = other.enlargedShapeCount;
            bulletBodies = other.bulletBodies;
            bulletBodyCount = other.bulletBodyCount;
            anyRestitution = other.anyRestitution;
            awakeContactIndices = other.awakeContactIndices;
            wideConstraints = other.wideConstraints;
            widePrepareSpans = other.widePrepareSpans;
            wideContactCount = other.wideContactCount;
            wideMeshConstraints = other.wideMeshConstraints;
            wideMeshManifoldStarts = other.wideMeshManifoldStarts;
            meshPrepareSpans = other.meshPrepareSpans;
            jointPrepareSpans = other.jointPrepareSpans;
            activeColorCount = other.activeColorCount;
            workerCount = other.workerCount;
            stages = other.stages;
            stageCount = other.stageCount;
            orchestratorIndex = other.orchestratorIndex;
            enableWarmStarting = other.enableWarmStarting;
            Array.Copy(other.padding1, padding1, padding1.Length);
            atomicSyncBits = other.atomicSyncBits;
            Array.Copy(other.padding2, padding2, padding2.Length);
            orchestratorClaimed = other.orchestratorClaimed;
            Array.Copy(other.padding3, padding3, padding3.Length);
            pendingCount = other.pendingCount;
            treePending = other.treePending;
        }

        public B3StepContext Clone()
        {
            B3StepContext r = new B3StepContext();
            r.CopyFrom(this);
            return r;
        }
    }
}
