// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Semaphores;
using static Box3D.NET.B3Threads;

namespace Box3D.NET
{
    public static class B3Schedulers
    {
        public const float B3_SCHEDULER_SPIN_MILLISECONDS = 0.05f;

        private static bool b3SchedulerHasPending(B3Scheduler scheduler)
        {
            int taskCount = b3AtomicLoadInt(ref scheduler.nextSlot);
            for (int t = 0; t < taskCount; ++t)
            {
                if (b3AtomicLoadInt(ref scheduler.tasks[t].status) == (int)B3SchedulerTaskStatus.b3_schedulerPending)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool b3SchedulerSpin(B3Scheduler scheduler)
        {
            ulong ticks = b3GetTicks();
            while (true)
            {
                if (b3SchedulerHasPending(scheduler) || b3AtomicLoadInt(ref scheduler.shutdown) != 0)
                {
                    return true;
                }

                if (b3GetMilliseconds(ticks) >= B3_SCHEDULER_SPIN_MILLISECONDS)
                {
                    return false;
                }

                for (int i = 0; i < 8; ++i)
                {
                    b3Pause();
                }
            }
        }

        private static bool b3SchedulerTakeSleeper(B3Scheduler scheduler)
        {
            int sleeperCount = b3AtomicLoadInt(ref scheduler.sleeperCount);
            while (sleeperCount > 0)
            {
                if (b3AtomicCompareExchangeInt(ref scheduler.sleeperCount, sleeperCount, sleeperCount - 1))
                {
                    return true;
                }

                sleeperCount = b3AtomicLoadInt(ref scheduler.sleeperCount);
            }

            return false;
        }

        // Try to claim and execute one pending task.
        // Returns true if work was performed, false otherwise.
        private static bool b3SchedulerExecuteOne(B3Scheduler scheduler)
        {
            int taskCount = b3AtomicLoadInt(ref scheduler.nextSlot);
            for (int t = 0; t < taskCount; ++t)
            {
                ref B3SchedulerTask task = ref scheduler.tasks[t];
                if (b3AtomicLoadInt(ref task.status) != (int)B3SchedulerTaskStatus.b3_schedulerPending)
                {
                    continue;
                }

                if (b3AtomicCompareExchangeInt(ref task.status, (int)B3SchedulerTaskStatus.b3_schedulerPending, (int)B3SchedulerTaskStatus.b3_schedulerClaimed) == false)
                {
                    continue;
                }

                task.callbackFcn(task.taskContext);

                b3AtomicStoreInt(ref task.status, (int)B3SchedulerTaskStatus.b3_schedulerComplete);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Background worker thread entry point.
        /// </summary>
        internal static void b3SchedulerWorkerMain(object context)
        {
            B3SchedulerWorkerContext workerContext = (B3SchedulerWorkerContext)context;
            B3Scheduler scheduler = workerContext.scheduler;

            while (true)
            {
                // Claim and execute all available work
                while (b3SchedulerExecuteOne(scheduler))
                {
                }

                if (b3AtomicLoadInt(ref scheduler.shutdown) != 0)
                {
                    break;
                }

                if (b3SchedulerSpin(scheduler))
                {
                    continue;
                }

                b3AtomicFetchAddInt(ref scheduler.sleeperCount, 1);

                if (b3SchedulerHasPending(scheduler) || b3AtomicLoadInt(ref scheduler.shutdown) != 0)
                {
                    b3SchedulerTakeSleeper(scheduler);
                    continue;
                }

                b3WaitSemaphore(scheduler.taskSemaphore);
            }
        }

        internal static B3Scheduler b3CreateScheduler(int workerCount)
        {
            B3_ASSERT(0 < workerCount && workerCount <= B3_MAX_WORKERS);
            B3Scheduler scheduler = new B3Scheduler();

            scheduler.workerCount = workerCount;
            int threadCount = workerCount - 1;
            scheduler.threadCount = threadCount;
            scheduler.taskSemaphore = b3CreateSemaphore(0);
            b3AtomicStoreInt(ref scheduler.sleeperCount, 0);
            b3AtomicStoreInt(ref scheduler.shutdown, 0);
            b3AtomicStoreInt(ref scheduler.nextSlot, 0);

            for (int i = 0; i < scheduler.tasks.Length; ++i)
            {
                scheduler.tasks[i] = new B3SchedulerTask();
            }

            // Background threads use indices 1..workerCount-1.
            // Main thread uses index 0.
            for (int i = 0; i < threadCount; ++i)
            {
                scheduler.workerContexts[i] = new B3SchedulerWorkerContext();
                scheduler.workerContexts[i].scheduler = scheduler;
                scheduler.workerContexts[i].threadIndex = i + 1;

                string name = $"box2d_worker_{i + 1:00}";
                scheduler.threads[i] = b3CreateThread(b3SchedulerWorkerMain, scheduler.workerContexts[i], name);
            }

            return scheduler;
        }


        internal static void b3DestroyScheduler(B3Scheduler scheduler)
        {
            b3AtomicStoreInt(ref scheduler.shutdown, 1);

            // Wake all background threads so they see the shutdown flag
            for (int i = 0; i < scheduler.threadCount; ++i)
            {
                b3SignalSemaphore(scheduler.taskSemaphore);
            }

            for (int i = 0; i < scheduler.threadCount; ++i)
            {
                b3JoinThread(scheduler.threads[i]);
                scheduler.threads[i] = null;
            }

            b3DestroySemaphore(scheduler.taskSemaphore);

            scheduler.threads = null;
            scheduler.workerContexts = null;
            scheduler.workerCount = 0;
        }

        internal static void b3ResetScheduler(B3Scheduler scheduler)
        {
            b3AtomicStoreInt(ref scheduler.nextSlot, 0);
        }

        /// <summary>
        /// See b3EnqueueTaskCallback and b3FinishTaskCallback
        /// </summary>
        internal static object b3SchedulerEnqueueTask(b3TaskCallback task, object taskContext, object userContext, B3TaskType taskType)
        {
            B3Scheduler scheduler = (B3Scheduler)userContext;

            int slot = b3AtomicFetchAddInt(ref scheduler.nextSlot, 1);
            B3_ASSERT(slot < B3_MAX_TASKS);

            ref B3SchedulerTask schedulerTask = ref scheduler.tasks[slot];
            schedulerTask.callbackFcn = task;
            schedulerTask.taskContext = taskContext;

            // Memory fence: status must be published after callback and context are written
            b3AtomicStoreInt(ref schedulerTask.status, (int)B3SchedulerTaskStatus.b3_schedulerPending);

            // One wake per enqueue is enough: at most one worker picks up each task.
            if (b3SchedulerTakeSleeper(scheduler))
            {
                b3SignalSemaphore(scheduler.taskSemaphore);
            }

            return schedulerTask;
        }

        internal static void b3SchedulerFinishTask(object userTask, object userContext)
        {
            if (userTask == null)
            {
                return;
            }

            B3Scheduler scheduler = (B3Scheduler)userContext;
            B3SchedulerTask waitTask = (B3SchedulerTask)userTask;

            // Main thread helps execute any available work while waiting for the
            // target task to complete. This keeps the main thread from idling when
            // background threads are busy on other tasks from the same phase.
            while (b3AtomicLoadInt(ref waitTask.status) != (int)B3SchedulerTaskStatus.b3_schedulerComplete)
            {
                if (b3SchedulerExecuteOne(scheduler) == false)
                {
                    b3Yield();
                }
            }
        }
    }
}
