// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Box3D.NET
{
    /// <summary>
    /// Memory helpers. The garbage collector owns all memory, so freeing does nothing.
    /// </summary>
    public static class B3Buffers
    {
        /// <summary>
        /// Allocate a zeroed array. Elements of class types are constructed.
        /// </summary>
        public static T[] b3Alloc<T>(int count)
        {
            if (count <= 0)
            {
                return null;
            }

            T[] mem = new T[count];
            b3Construct(mem, 0);
            return mem;
        }

        /// <summary>
        /// Grow an array and keep the old elements
        /// </summary>
        public static T[] b3GrowAlloc<T>(T[] oldMem, int oldSize, int newSize)
        {
            T[] newMem = new T[newSize];
            if (oldSize > 0)
            {
                Array.Copy(oldMem, newMem, oldSize);
            }

            b3Construct(newMem, oldSize);
            return newMem;
        }

        private static void b3Construct<T>(T[] mem, int start)
        {
            if (B3TypeInfo<T>.Constructed)
            {
                for (int i = start; i < mem.Length; ++i)
                {
                    mem[i] = Activator.CreateInstance<T>();
                }
            }
        }

        public static void b3Free(object mem)
        {
        }

        public static void b3Free<T>(Span<T> mem)
        {
        }

        public static void b3Free<T>(ReadOnlySpan<T> mem)
        {
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemCpy<T>(Span<T> dst, ReadOnlySpan<T> src, int count)
        {
            src.Slice(0, count).CopyTo(dst);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemCpy<T>(T[] dst, ReadOnlySpan<T> src, int count)
        {
            src.Slice(0, count).CopyTo(dst);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemCpy<T>(Span<T> dst, T[] src, int count)
        {
            src.AsSpan(0, count).CopyTo(dst);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemCpy<T>(T[] dst, T[] src, int count)
        {
            src.AsSpan(0, count).CopyTo(dst);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemZero<T>(Span<T> dst, int count)
        {
            dst.Slice(0, count).Clear();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemZero<T>(T[] dst, int count)
        {
            dst.AsSpan(0, count).Clear();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3MemSet<T>(Span<T> dst, int value, int count) where T : unmanaged
        {
            MemoryMarshal.AsBytes(dst.Slice(0, count)).Fill((byte)value);
        }

        /// <summary>
        /// Pointer subtraction, a - b in elements
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long b3PtrDiff<T>(ReadOnlySpan<T> a, ReadOnlySpan<T> b)
        {
            return (long)Unsafe.ByteOffset(ref MemoryMarshal.GetReference(b), ref MemoryMarshal.GetReference(a)) / Unsafe.SizeOf<T>();
        }
    }

    internal static class B3TypeInfo<T>
    {
        /// <summary>
        /// True for class types that live by value in the C code
        /// </summary>
        public static readonly bool Constructed = !typeof(T).IsValueType && !typeof(T).IsArray && typeof(T) != typeof(string) && typeof(T) != typeof(object);
    }
}
