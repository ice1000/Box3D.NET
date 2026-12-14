// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Keeps the arrays of a last in first out allocator, so a step doesn't need to allocate in the steady state.
    /// An array is found by its depth in the stack and by its element type. As in C the contents are undefined.
    /// </summary>
    public class B3BufferCache
    {
        private const int MaxTypesPerSlot = 4;

        private Array[] buffers = new Array[16 * MaxTypesPerSlot];

        public T[] Get<T>(int depth, int count)
        {
            int start = depth * MaxTypesPerSlot;
            if (start >= buffers.Length)
            {
                Array.Resize(ref buffers, 2 * (start + MaxTypesPerSlot));
            }

            // Prefer an empty entry over the eviction of another type
            int slot = start + MaxTypesPerSlot - 1;
            for (int i = start; i < start + MaxTypesPerSlot; ++i)
            {
                Array buffer = buffers[i];
                if (buffer == null)
                {
                    slot = i;
                    break;
                }

                if (buffer is T[] typed)
                {
                    if (typed.Length >= count)
                    {
                        return typed;
                    }

                    slot = i;
                    break;
                }
            }

            T[] result = new T[(int)BitOperations.RoundUpToPowerOf2((uint)count)];
            buffers[slot] = result;
            return result;
        }
    }
}
