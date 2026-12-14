// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using static Box3D.NET.B3Constants;

namespace Box3D.NET
{
    public sealed class B3Scheduler
    {
        public B3Thread[] threads = new B3Thread[B3_MAX_WORKERS];
        public B3SchedulerWorkerContext[] workerContexts = new B3SchedulerWorkerContext[B3_MAX_WORKERS];

        /// <summary>
        /// total workers including main thread
        /// </summary>
        public int workerCount;

        /// <summary>
        /// threads created = workerCount - 1
        /// </summary>
        public int threadCount;

        public readonly B3SchedulerTask[] tasks = new B3SchedulerTask[B3_MAX_TASKS];
        public B3AtomicInt nextSlot;

        public B3Semaphore taskSemaphore;
        public B3AtomicInt sleeperCount;
        public B3AtomicInt shutdown;
    }
}