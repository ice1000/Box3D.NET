// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Semaphores;

namespace Box3D.NET
{
    public static class B3ParallelFors
    {
        public static void b3RunStepTask(object taskContext)
        {
            B3StepTask task = (B3StepTask)taskContext;
            B3StepContext stepContext = task.stepContext;

            task.fcn(task.context);

            int index = System.Array.IndexOf(stepContext.stepTasks, task);
            if (stepContext.tasks[index].deferred)
            {
                if (b3AtomicFetchAddInt(ref stepContext.treePending, -1) == 1 && stepContext.signalSemaphores)
                {
                    b3SignalSemaphore(stepContext.treeSemaphore);
                }
            }
            else
            {
                if (b3AtomicFetchAddInt(ref stepContext.pendingCount, -1) == 1 && stepContext.signalSemaphores)
                {
                    b3SignalSemaphore(stepContext.batchSemaphore);
                }
            }
        }

        public static void b3ResetTaskBatch(B3StepContext stepContext)
        {
            stepContext.batchTaskBase = 1;
            stepContext.batchTaskCount = 0;
            stepContext.joinTree = false;
        }

        public static void b3AddTask(B3StepContext stepContext, B3TaskType type, b3TaskCallback fcn, object context)
        {
            int index = stepContext.batchTaskBase + stepContext.batchTaskCount;
            B3_ASSERT(1 <= index && index < B3_STEP_TASK_CAPACITY);

            B3StepTask stepTask = stepContext.stepTasks[index];
            stepTask.fcn = fcn;
            stepTask.context = context;
            stepTask.stepContext = stepContext;

            stepContext.tasks[index] = new B3Task { fcn = b3RunStepTask, context = stepTask, type = type };

            stepContext.batchTaskCount += 1;
            stepContext.taskCount += 1;
        }

        public static void b3StageDeferredTask(B3StepContext stepContext, B3TaskType type, b3TaskCallback fcn, object context)
        {
            B3_ASSERT(stepContext.treeStaged == false);

            B3StepTask stepTask = stepContext.stepTasks[0];
            stepTask.fcn = fcn;
            stepTask.context = context;
            stepTask.stepContext = stepContext;

            stepContext.tasks[0] = new B3Task
            {
                fcn = b3RunStepTask,
                context = stepTask,
                type = type,
                deferred = true,
            };

            stepContext.treeStaged = true;
            stepContext.taskCount += 1;
            b3AtomicStoreInt(ref stepContext.treePending, 1);
        }

        public static void b3ParallelForTrampoline(object taskContext)
        {
            B3ParallelForTask task = (B3ParallelForTask)taskContext;
            B3ParallelForShared shared = task.shared;
            int workerIndex = task.workerIndex;
            object context = shared.context;
            b3ParallelForCallback callback = shared.callback;

            int blockCount = shared.blockCount;
            int blockSize = shared.blockSize;
            int itemCount = shared.itemCount;

            for (; ; )
            {
                int blockIndex = b3AtomicFetchAddInt(ref shared.nextBlock, 1);
                if (blockIndex >= blockCount)
                {
                    break;
                }

                int start = blockIndex * blockSize;
                int end = start + blockSize;
                if (end > itemCount)
                {
                    end = itemCount;
                }

                callback(start, end, workerIndex, context);
            }
        }

        /// <summary>
        /// Divide [0, itemCount) into blocks and add up to world-&gt;workerCount tasks to the current
        /// batch. Each task loops, atomically claiming the next unclaimed block until the range is
        /// drained. minRange is the minimum block size. Block size grows once itemCount exceeds
        /// 32 * workerCount * minRange so block count stays bounded.
        /// </summary>
        public static void b3StageParallelFor(B3World world, B3TaskType type, b3ParallelForCallback callback, int itemCount, int minRange,
            object context)
        {
            if (itemCount <= 0)
            {
                return;
            }

            B3_ASSERT(minRange > 0);

            int workerCount = world.workerCount;
            B3_ASSERT(0 < workerCount && workerCount <= B3_MAX_WORKERS);

            // Target multiple blocks per worker to reduce thread stalls.
            // block size grows once items exceed maxBlockCount * minRange
            // so the block count stays bounded and per-block sync overhead stays low.
            // Benchmarking shows 32 is optimal for the convex pile benchmark and others.
            int blocksPerWorker = 32;
            int maxBlockCount = blocksPerWorker * workerCount;

            int blockSize = 0;
            int blockCount = 0;
            if (itemCount <= minRange * maxBlockCount)
            {
                blockSize = minRange;
                blockCount = (itemCount + blockSize - 1) / blockSize;
            }
            else
            {
                blockSize = (itemCount + maxBlockCount - 1) / maxBlockCount;
                blockCount = (itemCount + blockSize - 1) / blockSize;
            }
            B3_ASSERT(blockCount >= 1);
            B3_ASSERT(blockSize * blockCount >= itemCount);

            // No point enqueueing more tasks than blocks.
            int taskCount = workerCount < blockCount ? workerCount : blockCount;

            B3StepContext stepContext = world.stepContext;
            B3ParallelForShared shared = stepContext.parallelFor;
            shared.blockCount = blockCount;
            shared.blockSize = blockSize;
            shared.itemCount = itemCount;
            shared.callback = callback;
            shared.context = context;
            b3AtomicStoreInt(ref shared.nextBlock, 0);

            for (int i = 0; i < taskCount; ++i)
            {
                B3ParallelForTask task = stepContext.parallelForTasks[i];
                task.shared = shared;
                task.workerIndex = i;
                b3AddTask(stepContext, type, b3ParallelForTrampoline, task);
            }
        }
    }
}
