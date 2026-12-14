// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3WorkerContext
    {
        public B3StepContext context;
        public int workerIndex;

        public void CopyFrom(B3WorkerContext other)
        {
            context = other.context;
            workerIndex = other.workerIndex;
        }

        public B3WorkerContext Clone()
        {
            B3WorkerContext r = new B3WorkerContext();
            r.CopyFrom(this);
            return r;
        }
    }
}
