// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Runtime.CompilerServices;

namespace Box3D.NET
{
    /// <summary>
    /// A pointer into an array. This stands in for the C pointers that are stored in structs and that
    /// refer to the middle of an array or to a single element.
    /// </summary>
    public struct B3Slice<T>
    {
        public T[] array;
        public int offset;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public B3Slice(T[] array, int offset)
        {
            this.array = array;
            this.offset = offset;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public B3Slice<T> Slice(int start)
        {
            return new B3Slice<T>(this, start);
        }

        public B3Slice(B3Slice<T> slice, int offset)
        {
            array = slice.array;
            this.offset = slice.offset + offset;
        }

        public readonly ref T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref array[offset + index];
        }

        public readonly bool IsNull => array == null;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly Span<T> AsSpan() => array.AsSpan(array == null ? 0 : offset);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly Span<T> AsSpan(int start) => array.AsSpan(offset + start);

        public static implicit operator B3Slice<T>(T[] array) => new B3Slice<T>(array, 0);
        public static implicit operator Span<T>(B3Slice<T> slice) => slice.AsSpan();
        public static implicit operator ReadOnlySpan<T>(B3Slice<T> slice) => slice.AsSpan();

        public static bool operator ==(B3Slice<T> a, B3Slice<T> b) => a.array == b.array && (a.array == null || a.offset == b.offset);
        public static bool operator !=(B3Slice<T> a, B3Slice<T> b) => !(a == b);
        public override readonly bool Equals(object obj) => obj is B3Slice<T> other && this == other;
        public override readonly int GetHashCode() => HashCode.Combine(RuntimeHelpers.GetHashCode(array), offset);
    }
}
