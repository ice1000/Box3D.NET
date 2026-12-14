// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Runtime.CompilerServices;

namespace Box3D.NET
{
    public static class B3ArenaAllocators
    {
        public static B3Stack b3CreateStack(int capacity)
        {
            return new B3Stack { capacity = capacity };
        }

        public static void b3DestroyStack(B3Stack stack)
        {
            stack.capacity = 0;
        }

        public static T[] b3StackAlloc<T>(B3Stack stack, int count, string name)
        {
            if (count <= 0)
            {
                return null;
            }

            T[] mem = stack.buffers.Get<T>(stack.allocation, count);
            stack.allocation += 1;
            stack.maxAllocation = Math.Max(stack.maxAllocation, stack.allocation);
            return mem;
        }

        public static void b3StackFree(B3Stack stack, object mem)
        {
            // Only arrays come from the stack. Objects such as the wide constraints are garbage collected and not counted.
            stack.allocation -= mem is Array ? 1 : 0;
        }

        public static void b3StackFree<T>(B3Stack stack, Span<T> mem)
        {
            stack.allocation -= mem.IsEmpty ? 0 : 1;
        }

        public static void b3StackFree<T>(B3Stack stack, B3Slice<T> mem)
        {
            stack.allocation -= mem.array != null ? 1 : 0;
        }

        public static void b3GrowStack(B3Stack stack)
        {
        }

        public static int b3GetStackCapacity(B3Stack stack)
        {
            return stack.capacity;
        }

        public static int b3GetStackAllocation(B3Stack stack)
        {
            return stack.allocation;
        }

        public static int b3GetMaxStackAllocation(B3Stack stack)
        {
            return stack.maxAllocation;
        }

        public static B3Arena b3CreateArena(int capacity)
        {
            return new B3Arena { capacity = capacity };
        }

        public static void b3DestroyArena(B3Arena arena)
        {
            arena.capacity = 0;
        }

        public static void b3ArenaSync(B3Arena arena)
        {
            arena.index = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T[] b3Bump<T>(B3Arena arena, int count)
        {
            return count > 0 ? arena.buffers.Get<T>(arena.index++, count) : null;
        }
    }
}
