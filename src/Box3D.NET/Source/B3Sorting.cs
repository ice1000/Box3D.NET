// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using static Box3D.NET.B3Hulls;

namespace Box3D.NET
{
    public interface IB3Less<T>
    {
        static abstract bool Less(in T a, in T b);
    }

    internal struct B3KeyLess : IB3Less<ulong>
    {
        public static bool Less(in ulong a, in ulong b) => a < b;
    }

    internal struct B3Point2DLess : IB3Less<B3Point2D>
    {
        public static bool Less(in B3Point2D a, in B3Point2D b) => b3IsPoint2DLess(a, b);
    }

    internal struct B3OriginalIndexLess : IB3Less<B3Point2D>
    {
        public static bool Less(in B3Point2D a, in B3Point2D b) => a.originalIndex < b.originalIndex;
    }

    internal struct B3VisitorLess : IB3Less<B3Visitor>
    {
        public static bool Less(in B3Visitor a, in B3Visitor b) => a.shapeId < b.shapeId;
    }

    /// <summary>
    /// The quick sort by Alexey Tourbin that the C code uses (qsort.h). The sort is not stable, so the same steps are
    /// needed to get the same order of equal elements.
    /// </summary>
    public static class B3Sorting
    {
        // When the size of a subfile is greater than or equal to this, the subfile is partitioned.
        private const int Q_THRESH = 16;

        public static void b3QuickSort<T, TLess>(Span<T> a, int count) where TLess : struct, IB3Less<T>
        {
            if (count <= 1)
            {
                return;
            }

            a = a.Slice(0, count);
            int l = 0;
            int r = count - 1;
            int sp = 0;
            Span<int> stack = stackalloc int[64];

            while (true)
            {
                if (r - l + 1 >= Q_THRESH)
                {
                    b3Partition<T, TLess>(a, l, r, out int i, out int j);

                    // Now have two subfiles: [l,j] and [i,r]. Process the smaller one first.
                    (int l1, int r1, int l2, int r2) = j - l >= r - i ? (l, j, i, r) : (i, r, l, j);
                    if (l2 == r2)
                    {
                        // If the second subfile is only a single element, it needs no further processing.
                        l = l1;
                        r = r1;
                    }
                    else
                    {
                        stack[sp++] = l1;
                        stack[sp++] = r1;
                        l = l2;
                        r = r2;
                    }
                }
                else
                {
                    for (int i = l + 1; i <= r; ++i)
                    {
                        for (int j = i; j > l && TLess.Less(a[j], a[j - 1]); --j)
                        {
                            (a[j], a[j - 1]) = (a[j - 1], a[j]);
                        }
                    }

                    if (sp == 0)
                    {
                        break;
                    }

                    r = stack[--sp];
                    l = stack[--sp];
                }
            }
        }

        private static void b3Partition<T, TLess>(Span<T> a, int l, int r, out int i, out int j) where TLess : struct, IB3Less<T>
        {
            int m = l + ((r - l) >> 1);

            // Reorder the second, the middle, and the last items
            b3Sort3<T, TLess>(ref a[l + 1], ref a[m], ref a[r]);

            // Place the median at the beginning
            (a[l], a[m]) = (a[m], a[l]);

            i = l + 1;
            j = r;
            while (true)
            {
                do
                {
                    i++;
                }
                while (TLess.Less(a[i], a[l]));

                do
                {
                    j--;
                }
                while (TLess.Less(a[l], a[j]));

                if (i >= j)
                {
                    break;
                }

                (a[i], a[j]) = (a[j], a[i]);
            }

            // Compensate for the i==j case
            i = j + 1;

            // Put the median to its final place
            (a[l], a[j]) = (a[j], a[l]);

            // The median is not part of the left subfile
            j--;
        }

        private static void b3Sort3<T, TLess>(ref T a1, ref T a2, ref T a3) where TLess : struct, IB3Less<T>
        {
            if (TLess.Less(a2, a1))
            {
                if (TLess.Less(a3, a2))
                {
                    (a1, a3) = (a3, a1);
                }
                else
                {
                    (a1, a2) = (a2, a1);
                    if (TLess.Less(a3, a2))
                    {
                        (a2, a3) = (a3, a2);
                    }
                }
            }
            else if (TLess.Less(a3, a2))
            {
                (a2, a3) = (a3, a2);
                if (TLess.Less(a2, a1))
                {
                    (a1, a2) = (a2, a1);
                }
            }
        }
    }
}
