// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System.Threading;

namespace Box3D.NET
{
    public class B3Thread
    {
        public Thread thread;
        public string name;
        public b3ThreadFunction function;
        public object context;
    }
}
