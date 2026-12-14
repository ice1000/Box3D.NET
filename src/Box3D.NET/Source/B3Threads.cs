// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System.Threading;

namespace Box3D.NET
{

    public static class B3Threads
    {
        /// <summary>
        /// SetThreadDescription exists on Windows 10 1607+. Resolve it dynamically so
        /// older Windows versions still link. Resolved once, cached for subsequent calls.
        /// </summary>
        public static void b3SetCurrentThreadName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            Thread.CurrentThread.Name = name;
        }

        public static void b3ThreadStart(object param)
        {
            B3Thread t = (B3Thread)param;
            b3SetCurrentThreadName(t.name);
            t.function(t.context);
        }

        /// <summary>
        /// Name may be NULL, otherwise it is copied.
        /// </summary>
        public static B3Thread b3CreateThread(b3ThreadFunction function, object context, string name)
        {
            var t = new B3Thread();
            t.function = function;
            t.context = context;
            if (!string.IsNullOrEmpty(name))
            {
                t.name = name;
            }
            else
            {
                t.name = string.Empty;
            }

            t.thread = new Thread(b3ThreadStart)
            {
                IsBackground = true,
            };
            t.thread.Start(t);
            return t;
        }

        public static void b3JoinThread(B3Thread t)
        {
            t.thread.Join();
            t.thread = null;
            t.name = string.Empty;
            t.function = null;
            t.context = null;
        }
    }
}
