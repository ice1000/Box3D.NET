// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3CTZs;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;

namespace Box3D.NET
{
    public static class B3Tables
    {
        public static B3AtomicInt b3_probeCount = default;

        /// <summary>
        /// I need a good hash because the keys are built from pairs of increasing integers.
        /// A simple hash like hash = (integer1 XOR integer2) has many collisions.
        /// https://lemire.me/blog/2018/08/15/fast-strongly-universal-64-bit-hashing-everywhere/
        /// https://preshing.com/20130107/this-hash-set-is-faster-than-a-judy-array/
        /// todo try: https://www.jandrewrogers.com/2019/02/12/fast-perfect-hashing/
        /// todo try:
        /// https://probablydance.com/2018/06/16/fibonacci-hashing-the-optimization-that-the-world-forgot-or-a-better-alternative-to-integer-modulo/
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3KeyHash(ulong key)
        {
            ulong h = key;
            h ^= h >> 33;
            h *= 0xff51afd7ed558ccdul;
            h ^= h >> 33;
            h *= 0xc4ceb9fe1a85ec53ul;
            h ^= h >> 33;

            return (uint)h;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong b3ShapePairKey(int s1, int s2, int c)
        {
            if (s1 < s2)
            {
                return ((ulong)(B3_SHAPE_MASK & s1) << (64 - B3_SHAPE_POWER)) | ((ulong)(B3_SHAPE_MASK & s2) << (64 - 2 * B3_SHAPE_POWER)) | ((ulong)(B3_CHILD_MASK & c));
            }

            return ((ulong)(B3_SHAPE_MASK & s2) << (64 - B3_SHAPE_POWER)) | ((ulong)(B3_SHAPE_MASK & s1) << (64 - 2 * B3_SHAPE_POWER)) | ((ulong)(B3_CHILD_MASK & c));
        }

        public static B3HashSet b3CreateSet(int capacity)
        {
            B3HashSet set = default;

            // Capacity must be a power of 2
            if (capacity > 16)
            {
                set.capacity = (uint)b3RoundUpPowerOf2(capacity);
            }
            else
            {
                set.capacity = 16;
            }

            set.count = 0;
            set.items = b3Alloc<B3SetItem>((int)set.capacity);
            b3MemZero<B3SetItem>(set.items, (int)set.capacity);

            return set;
        }

        public static void b3DestroySet(ref B3HashSet set)
        {
            b3Free(set.items);
            set.items = null;
            set.count = 0;
            set.capacity = 0;
        }

        public static void b3ClearSet(ref B3HashSet set)
        {
            set.count = 0;
            b3MemZero<B3SetItem>(set.items, (int)set.capacity);
        }

        public static int b3FindSlot(in B3HashSet set, ulong key, uint hash)
        {
            uint capacity = set.capacity;
            int index = (int)(hash & (capacity - 1));
            ReadOnlySpan<B3SetItem> items = set.items;
            while (items[index].hash != 0 && items[index].key != key)
            {
                b3AtomicFetchAddInt(ref b3_probeCount, 1);
                index = (int)((uint)(index + 1) & (capacity - 1));
            }

            return index;
        }

        public static void b3AddKeyHaveCapacity(ref B3HashSet set, ulong key, uint hash)
        {
            int index = b3FindSlot(set, key, hash);
            Span<B3SetItem> items = set.items;
            B3_ASSERT(items[index].hash == 0);

            items[index].key = key;
            items[index].hash = hash;
            set.count += 1;
        }

        public static void b3GrowTable(ref B3HashSet set)
        {
            uint oldCount = set.count;

            uint oldCapacity = set.capacity;
            Span<B3SetItem> oldItems = set.items;

            set.count = 0;
            // Capacity must be a power of 2
            set.capacity = 2 * oldCapacity;
            set.items = b3Alloc<B3SetItem>((int)set.capacity);
            b3MemZero<B3SetItem>(set.items, (int)set.capacity);

            // Transfer items into new array
            for (uint i = 0; i < oldCapacity; ++i)
            {
                ref B3SetItem item = ref oldItems[(int)i];
                if (item.hash == 0)
                {
                    // this item was empty
                    continue;
                }

                b3AddKeyHaveCapacity(ref set, item.key, item.hash);
            }

            B3_ASSERT(set.count == oldCount);

            b3Free(oldItems);
        }

        public static bool b3ContainsKey(in B3HashSet set, ulong key)
        {
            // key of zero is a sentinel
            B3_ASSERT(key != 0);
            uint hash = b3KeyHash(key);
            int index = b3FindSlot(set, key, hash);
            return set.items[index].key == key;
        }

        /// <summary>
        /// The caller already has the hash, which lets a batch prefetch the slots before probing them.
        /// </summary>
        public static bool b3ContainsHashedKey(in B3HashSet set, ulong key, uint hash)
        {
            B3_ASSERT(key != 0);
            B3_ASSERT(hash == b3KeyHash(key));
            int index = b3FindSlot(set, key, hash);
            return set.items[index].key == key;
        }

        public static int b3GetHashSetBytes(ref B3HashSet set)
        {
            return (int)(set.capacity * (uint)Unsafe.SizeOf<B3SetItem>());
        }

        /// <summary>
        /// Returns true if key was already in set
        /// </summary>
        public static bool b3AddKey(ref B3HashSet set, ulong key)
        {
            // key of zero is a sentinel
            B3_ASSERT(key != 0);

            uint hash = b3KeyHash(key);
            B3_ASSERT(hash != 0);

            int index = b3FindSlot(set, key, hash);
            if (set.items[index].hash != 0)
            {
                // Already in set
                B3_ASSERT(set.items[index].hash == hash && set.items[index].key == key);
                return true;
            }

            if (2 * set.count >= set.capacity)
            {
                b3GrowTable(ref set);
            }

            b3AddKeyHaveCapacity(ref set, key, hash);
            return false;
        }

        /// <summary>
        /// See https://en.wikipedia.org/wiki/Open_addressing
        /// </summary>
        public static bool b3RemoveKey(ref B3HashSet set, ulong key)
        {
            uint hash = b3KeyHash(key);
            int i = b3FindSlot(set, key, hash);
            Span<B3SetItem> items = set.items;
            if (items[i].hash == 0)
            {
                // Not in set
                return false;
            }

            // Mark item i as unoccupied
            items[i].key = 0;
            items[i].hash = 0;

            B3_ASSERT(set.count > 0);
            set.count -= 1;

            // Attempt to fill item i
            int j = i;
            uint capacity = set.capacity;
            for (; ; )
            {
                j = (int)((uint)(j + 1) & (capacity - 1));
                if (items[j].hash == 0)
                {
                    break;
                }

                // k is the first item for the hash of j
                int k = (int)(items[j].hash & (capacity - 1));

                // determine if k lies cyclically in (i,j]
                // i <= j: | i..k..j |
                // i > j: |.k..j  i....| or |....j     i..k.|
                if (i <= j)
                {
                    if (i < k && k <= j)
                    {
                        continue;
                    }
                }
                else
                {
                    if (i < k || k <= j)
                    {
                        continue;
                    }
                }

                // Move j into i
                items[i] = items[j];

                // Mark item j as unoccupied
                items[j].key = 0;
                items[j].hash = 0;

                i = j;
            }

            return true;
        }

        /// <summary>
        /// This function is here because ctz.h is included by
        /// this file but not in bitset.c
        /// </summary>
        public static int b3CountSetBits(ref B3BitSet bitSet)
        {
            int popCount = 0;
            uint blockCount = bitSet.blockCount;
            for (uint i = 0; i < blockCount; ++i)
            {
                popCount += b3PopCount64(bitSet.bits[(int)i]);
            }

            return popCount;
        }
    }
}
