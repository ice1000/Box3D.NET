// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3ParallelForShared
    {
        public B3AtomicInt nextBlock;
        public int blockCount;
        public int blockSize;
        public int itemCount;
        public b3ParallelForCallback callback;
        public object context;

        public void CopyFrom(B3ParallelForShared other)
        {
            nextBlock = other.nextBlock;
            blockCount = other.blockCount;
            blockSize = other.blockSize;
            itemCount = other.itemCount;
            callback = other.callback;
            context = other.context;
        }

        public B3ParallelForShared Clone()
        {
            B3ParallelForShared r = new B3ParallelForShared();
            r.CopyFrom(this);
            return r;
        }
    }
}
