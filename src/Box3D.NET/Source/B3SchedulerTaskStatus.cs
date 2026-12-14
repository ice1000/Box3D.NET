// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-FileCopyrightText: 2026 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    public enum B3SchedulerTaskStatus
    {
        b3_schedulerFree = 0,
        b3_schedulerPending = 1,
        b3_schedulerClaimed = 2,
        b3_schedulerComplete = 3,
    }
}
