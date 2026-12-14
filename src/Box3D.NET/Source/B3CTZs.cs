// SPDX-FileCopyrightText: 2023 Erin Catto
// SPDX-FileCopyrightText: 2025 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace Box3D.NET
{
    public static class B3CTZs
    {
        /// <summary>
        /// https://en.wikipedia.org/wiki/Find_first_set
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3CTZ32(uint block)
        {
            if (block == 0) return 32;
            uint count = 0;
            while ((block & 1) == 0)
            {
                count++;
                block >>= 1;
            }

            return count;
        }

        /// <summary>
        /// This function doesn't need to be fast, so using the Ivy Bridge fallback.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3CLZ32(uint value)
        {
            if (value == 0) return 32;
            uint count = 0;
            uint mask = 1u << 31;
            while ((value & mask) == 0)
            {
                count++;
                mask >>= 1;
            }

            return count;
        }

        /// <summary>
        /// ulong에 대해 trailing zero count (CTZ)
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3CTZ64(ulong block)
        {
            if (block == 0) return 64;
            uint count = 0;
            while ((block & 1) == 0)
            {
                count++;
                block >>= 1;
            }

            return count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3PopCount64(ulong block)
        {
            int count = 0;
            while (block != 0)
            {
                count += (int)(block & 1);
                block >>= 1;
            }

            return count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsPowerOf2(int x)
        {
            return (x & (x - 1)) == 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3BoundingPowerOf2(int x)
        {
            if (x <= 1)
            {
                return 1;
            }

            return 32 - (int)b3CLZ32((uint)x - 1);
        }

        /// <summary>
        /// Position of the most significant bit, floor(log2(x))
        /// </summary>
        public static int b3LowerPowerOf2Exponent(int x)
        {
            return 31 - (int)b3CLZ32((uint)x);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3RoundUpPowerOf2(int x)
        {
            if (x <= 1)
            {
                return 1;
            }

            return 1 << (32 - (int)b3CLZ32((uint)x - 1));
        }
    }
}
