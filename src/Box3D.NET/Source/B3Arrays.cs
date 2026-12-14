// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-FileCopyrightText: 2025 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System;
using System.Runtime.CompilerServices;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;

namespace Box3D.NET
{
    /// <summary>
    /// Functions for dynamic arrays. Elements of class types are constructed up front, so they behave like the
    /// values of the C code.
    /// </summary>
    public static class B3Arrays
    {
        /// <summary>
        /// Create an empty array
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3Array_Create<T>(ref B3Array<T> a)
        {
            a = default;
        }

        /// <summary>
        /// Create an empty array with room for n elements
        /// </summary>
        public static void b3Array_CreateN<T>(ref B3Array<T> a, int n)
        {
            a.data = b3Alloc<T>(n);
            a.count = 0;
            a.capacity = n;
        }

        public static void b3Array_Destroy<T>(ref B3Array<T> a)
        {
            a = default;
        }

        public static void b3Array_Reserve<T>(ref B3Array<T> a, int newCapacity)
        {
            if (newCapacity <= a.capacity)
            {
                return;
            }

            a.data = b3GrowAlloc(a.data, a.capacity, newCapacity);
            a.capacity = newCapacity;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3Array_Resize<T>(ref B3Array<T> a, int count)
        {
            b3Array_Reserve(ref a, count);
            a.count = count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T b3Array_Get<T>(ref B3Array<T> a, int index)
        {
            B3_ASSERT(0 <= index && index < a.count);
            return ref a.data[index];
        }

        /// <summary>
        /// Create a new uninitialized element and return a reference to it
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T b3Array_Emplace<T>(ref B3Array<T> a)
        {
            if (a.count >= a.capacity)
            {
                b3Array_Reserve(ref a, a.capacity == 0 ? 16 : 2 * a.capacity);
            }

            return ref a.data[a.count++];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3Array_Push<T>(ref B3Array<T> a, T value)
        {
            b3Array_Emplace(ref a) = value;
        }

        /// <summary>
        /// Add an uninitialized element and return its index
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3Array_AddIndex<T>(ref B3Array<T> a)
        {
            b3Array_Emplace(ref a);
            return a.count - 1;
        }

        /// <summary>
        /// Remove the last element and return it by value
        /// </summary>
        public static T b3Array_Pop<T>(ref B3Array<T> a)
        {
            B3_ASSERT(0 < a.count);
            a.count -= 1;
            T value = a.data[a.count];

            // The caller owns the object now
            if (B3TypeInfo<T>.Constructed)
            {
                a.data[a.count] = Activator.CreateInstance<T>();
            }

            return value;
        }

        /// <summary>
        /// Append a contiguous run of values
        /// </summary>
        public static void b3Array_Append<T>(ref B3Array<T> a, ReadOnlySpan<T> src, int n)
        {
            if (a.count + n > a.capacity)
            {
                int req = a.count + n;
                b3Array_Reserve(ref a, req > 2 ? req + (req >> 1) : 8);
            }

            if (n > 0)
            {
                src.Slice(0, n).CopyTo(a.data.AsSpan(a.count));
                a.count += n;
            }
        }

        /// <summary>
        /// Zero the entire allocated buffer (capacity, not just count)
        /// </summary>
        public static void b3Array_MemZero<T>(ref B3Array<T> a)
        {
            if (a.capacity > 0)
            {
                a.data = b3Alloc<T>(a.capacity);
            }
        }

        /// <summary>
        /// Remove an element by swapping with the last element. If the index is the last element it returns
        /// B3_NULL_INDEX, otherwise it returns the index of the last element (which is now out of bounds).
        /// </summary>
        public static int b3Array_RemoveSwap<T>(ref B3Array<T> a, int index)
        {
            B3_ASSERT(0 <= index && index < a.count);

            a.count -= 1;
            if (index != a.count)
            {
                a.data[index] = a.data[a.count];

                // Two slots must never share an object
                if (B3TypeInfo<T>.Constructed)
                {
                    a.data[a.count] = Activator.CreateInstance<T>();
                }

                return a.count;
            }

            return B3_NULL_INDEX;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3Array_Clear<T>(ref B3Array<T> a)
        {
            a.count = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3Array_ByteCount<T>(ref readonly B3Array<T> a)
        {
            return a.capacity * Unsafe.SizeOf<T>();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Slice<T> b3Array_Slice<T>(ref B3Array<T> a, int index)
        {
            B3_ASSERT(0 <= index && index < a.count);
            return new B3Slice<T>(a.data, index);
        }
    }
}
