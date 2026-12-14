// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Diagnostics;

namespace Box3D.NET
{
    public static class B3IdPools
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetIdCount(in B3IdPool pool)
        {
            return pool.nextIndex - pool.freeArray.count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetIdCapacity(in B3IdPool pool)
        {
            return pool.nextIndex;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetIdBytes(in B3IdPool pool)
        {
            return b3Array_ByteCount(in pool.freeArray);
        }

        public static B3IdPool b3CreateIdPool()
        {
            B3IdPool pool = default;
            b3Array_Reserve(ref pool.freeArray, 32);
            return pool;
        }

        public static void b3DestroyIdPool(ref B3IdPool pool)
        {
            b3Array_Destroy(ref pool.freeArray);
            pool = new B3IdPool();
        }

        public static int b3AllocId(ref B3IdPool pool)
        {
            int count = pool.freeArray.count;
            if (count > 0)
            {
                int id2 = b3Array_Pop(ref pool.freeArray);
                return id2;
            }

            int id = pool.nextIndex;
            pool.nextIndex += 1;
            return id;
        }

        public static void b3FreeId(ref B3IdPool pool, int id)
        {
            B3_ASSERT(pool.nextIndex > 0);
            B3_ASSERT(0 <= id && id < pool.nextIndex);

            // todo does not work with assertion above
            // should probably be `id == pool->nextIndex - 1`
            if (id == pool.nextIndex)
            {
                pool.nextIndex -= 1;
                return;
            }

            b3Array_Push(ref pool.freeArray, id);
        }

        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void b3ValidateFreeId(in B3IdPool pool, int id)
        {
            int freeCount = pool.freeArray.count;
            for (int i = 0; i < freeCount; ++i)
            {
                if (pool.freeArray.data[i] == id)
                {
                    return;
                }
            }

            B3_ASSERT(false);
        }
    }
}
