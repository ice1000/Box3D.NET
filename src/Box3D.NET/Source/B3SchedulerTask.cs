// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    public class B3SchedulerTask
    {
        public b3TaskCallback callbackFcn;
        public object taskContext;
        public B3AtomicInt status;
    }
}
