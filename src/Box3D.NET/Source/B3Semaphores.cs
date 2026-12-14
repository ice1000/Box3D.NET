// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System.Threading;

namespace Box3D.NET
{
    public static class B3Semaphores
    {
        public static B3Semaphore b3CreateSemaphore(int initCount)
        {
            B3Semaphore s = new B3Semaphore();
            s.semaphore = new SemaphoreSlim(initCount, int.MaxValue);
            return s;
        }

        public static void b3DestroySemaphore(B3Semaphore s)
        {
            s.semaphore?.Dispose();
            s.semaphore = null;
        }

        public static void b3WaitSemaphore(B3Semaphore s)
        {
            s.semaphore.Wait();
        }

        public static void b3SignalSemaphore(B3Semaphore s)
        {
            s.semaphore.Release();
        }
    }
}