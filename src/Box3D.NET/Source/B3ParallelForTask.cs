// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3ParallelForTask
    {
        public B3ParallelForShared shared;
        public int workerIndex;

        public void CopyFrom(B3ParallelForTask other)
        {
            shared = other.shared;
            workerIndex = other.workerIndex;
        }

        public B3ParallelForTask Clone()
        {
            B3ParallelForTask r = new B3ParallelForTask();
            r.CopyFrom(this);
            return r;
        }
    }
}
