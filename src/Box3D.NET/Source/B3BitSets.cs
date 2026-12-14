// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.CompilerServices;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Diagnostics;

namespace Box3D.NET
{
    public static class B3BitSets
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3SetBit(ref B3BitSet bitSet, uint bitIndex)
        {
            uint blockIndex = bitIndex / 64;
            B3_ASSERT(blockIndex < bitSet.blockCount);
            bitSet.bits[(int)blockIndex] |= (1ul << (int)(bitIndex % 64));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3SetBitGrow(ref B3BitSet bitSet, uint bitIndex)
        {
            uint blockIndex = bitIndex / 64;
            if (blockIndex >= bitSet.blockCount)
            {
                b3GrowBitSet(ref bitSet, blockIndex + 1);
            }
            bitSet.bits[(int)blockIndex] |= (1ul << (int)(bitIndex % 64));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3ClearBit(ref B3BitSet bitSet, uint bitIndex)
        {
            uint blockIndex = bitIndex / 64;
            if (blockIndex >= bitSet.blockCount)
            {
                return;
            }
            bitSet.bits[(int)blockIndex] &= ~(1ul << (int)(bitIndex % 64));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3GetBit(in B3BitSet bitSet, uint bitIndex)
        {
            uint blockIndex = bitIndex / 64;
            if (blockIndex >= bitSet.blockCount)
            {
                return false;
            }
            return (bitSet.bits[(int)blockIndex] & (1ul << (int)(bitIndex % 64))) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetBitSetBytes(ref B3BitSet bitSet)
        {
            return (int)(bitSet.blockCapacity * (ulong)sizeof(ulong));
        }

        public static B3BitSet b3CreateBitSet(uint bitCapacity)
        {
            B3BitSet bitSet = default;
            bitSet.blockCapacity = (uint)((bitCapacity + (ulong)sizeof(ulong) * 8 - 1) / ((ulong)sizeof(ulong) * 8));
            bitSet.blockCount = 0;
            bitSet.bits = b3Alloc<ulong>((int)bitSet.blockCapacity);
            b3MemZero<ulong>(bitSet.bits, (int)bitSet.blockCapacity);
            return bitSet;
        }

        public static void b3DestroyBitSet(ref B3BitSet bitSet)
        {
            b3Free(bitSet.bits);
            bitSet.blockCapacity = 0;
            bitSet.blockCount = 0;
            bitSet.bits = null;
        }

        public static void b3SetBitCountAndClear(ref B3BitSet bitSet, uint bitCount)
        {
            uint blockCount = (uint)((bitCount + (ulong)sizeof(ulong) * 8 - 1) / ((ulong)sizeof(ulong) * 8));
            if (bitSet.blockCapacity < blockCount)
            {
                b3DestroyBitSet(ref bitSet);
                uint newBitCapacity = bitCount + (bitCount >> 1);
                bitSet = b3CreateBitSet(newBitCapacity);
            }

            bitSet.blockCount = blockCount;
            b3MemZero<ulong>(bitSet.bits, (int)bitSet.blockCount);
        }

        public static void b3GrowBitSet(ref B3BitSet bitSet, uint blockCount)
        {
            B3_ASSERT(blockCount > bitSet.blockCount);
            if (blockCount > bitSet.blockCapacity)
            {
                uint oldCapacity = bitSet.blockCapacity;
                bitSet.blockCapacity = blockCount + blockCount / 2;
                ulong[] newBits = b3Alloc<ulong>((int)bitSet.blockCapacity);
                b3MemZero<ulong>(newBits, (int)bitSet.blockCapacity);
                B3_ASSERT(bitSet.bits != null);
                b3MemCpy<ulong>(newBits, bitSet.bits, (int)oldCapacity);
                b3Free(bitSet.bits);
                bitSet.bits = newBits;
            }

            bitSet.blockCount = blockCount;
        }

        public static void b3InPlaceUnion(ref B3BitSet setA, in B3BitSet setB)
        {
            B3_ASSERT(setA.blockCount == setB.blockCount);
            uint blockCount = setA.blockCount;
            for (uint i = 0; i < blockCount; ++i)
            {
                setA.bits[(int)i] |= setB.bits[(int)i];
            }
        }
    }
}
