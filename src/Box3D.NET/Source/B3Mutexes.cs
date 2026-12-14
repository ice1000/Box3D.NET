// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-FileCopyrightText: 2025 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System.Threading;

namespace Box3D.NET
{
    public static class B3Mutexes
    {
        public static B3Mutex b3CreateMutex()
        {
            B3Mutex m = new B3Mutex();
            m.lc = new object();
            return m;
        }

        public static void b3DestroyMutex(B3Mutex m)
        {
            m.lc = null;
        }

        public static void b3LockMutex(B3Mutex m)
        {
            Monitor.Enter(m.lc);
        }

        public static void b3UnlockMutex(B3Mutex m)
        {
            Monitor.Exit(m.lc);
        }
    }
}
