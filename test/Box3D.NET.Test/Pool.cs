// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    public class Pool
    {
        public PoolSlot[] slots;
        public B3AtomicInt published;
        public B3AtomicInt claimed;
        public B3AtomicInt quit;
        public B3FixedArray8<B3Thread> threads;
        public int threadCount;

        public void CopyFrom(Pool other)
        {
            slots = other.slots;
            published = other.published;
            claimed = other.claimed;
            quit = other.quit;
            threads = other.threads;
            threadCount = other.threadCount;
        }

        public Pool Clone()
        {
            Pool r = new Pool();
            r.CopyFrom(this);
            return r;
        }
    }
}
