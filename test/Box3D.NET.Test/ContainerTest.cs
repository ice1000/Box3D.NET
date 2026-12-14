// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using static Box3D.NET.B3Arrays;

namespace Box3D.NET.Test
{
    public class ContainerTest
    {
        [Test]
        public static void TestCreateDestroy()
        {
            B3Array<int> a = default;
            b3Array_Create(ref a);
            b3Array_Destroy(ref a);
        }

        [Test]
        public static void TestAccess()
        {
            B3Array<int> a = default;
            b3Array_Create(ref a);
            b3Array_Push(ref a, 42);
            ref int element = ref b3Array_Get(ref a, 0);
            Assert.That(element == 42);
            b3Array_Destroy(ref a);
        }

        [Test]
        public static void TestIteration()
        {
            B3Array<int> a = default;
            b3Array_Push(ref a, 1);
            b3Array_Push(ref a, 2);
            b3Array_Push(ref a, 3);

            int sum = 0;
            for (int i = 0; i < a.count; ++i)
            {
                sum += a.data[i];
            }

            Assert.That(sum == 6);
            b3Array_Destroy(ref a);
        }

        [Test]
        public static void TestArrayOfStruct()
        {
            B3Array<Foo> a = default;
            b3Array_Create(ref a);
            b3Array_Push(ref a, new Foo { a = 1, b = 5.0f });
            b3Array_Push(ref a, new Foo { a = 2, b = 6.0f });
            b3Array_Push(ref a, new Foo { a = 3, b = 7.0f });

            int sum1 = 0;
            float sum2 = 0.0f;
            for (int i = 0; i < a.count; ++i)
            {
                sum1 += a.data[i].a;
                sum2 += a.data[i].b;
            }

            Assert.That(sum1 == 6);
            Assert.That(sum2 == 18.0f);

            b3Array_Destroy(ref a);
        }

        [Test]
        public static void TestStructWithArray()
        {
            Bar a = default;
            b3Array_Create(ref a.a);
            b3Array_Push(ref a.a, 1);
            b3Array_Push(ref a.a, 2);
            b3Array_Push(ref a.a, 3);

            int sum1 = 0;
            for (int i = 0; i < a.a.count; ++i)
            {
                sum1 += a.a.data[i];
            }

            Assert.That(sum1 == 6);

            b3Array_Destroy(ref a.a);
        }

        [Test]
        public static void TestArrayEmplace()
        {
            B3Array<int> a = default;

            int n = 100;
            for (int i = 0; i < n; ++i)
            {
                ref int j = ref b3Array_Emplace(ref a);
                j = i;
            }

            int sum = 0;
            for (int i = 0; i < a.count; ++i)
            {
                sum += a.data[i];
            }

            Assert.That(sum == n * (n - 1) / 2);

            b3Array_Destroy(ref a);
        }

        [Test]
        public static void TestArrayRemove()
        {
            B3Array<short> a = default;

            int n = 100;
            b3Array_Reserve(ref a, n);
            Assert.That(a.capacity == n && a.count == 0);

            for (int i = 0; i < n; ++i)
            {
                b3Array_Push(ref a, (short)i);
            }

            int sum = 0;
            for (int i = 0; i < n; ++i)
            {
                ref short value = ref b3Array_Get(ref a, 0);
                sum += value;
                b3Array_RemoveSwap(ref a, 0);
            }

            Assert.That(sum == n * (n - 1) / 2);

            b3Array_Destroy(ref a);
        }

        [Test]
        public static void TestArrayPop()
        {
            B3Array<int> a = default;

            int n = 10;
            b3Array_Resize(ref a, n);
            Assert.That(a.capacity == n && a.count == n);

            for (int i = 0; i < n; ++i)
            {
                a.data[i] = i;
            }

            int sum = 0;
            while (a.count > 0)
            {
                sum += b3Array_Pop(ref a);
            }

            Assert.That(sum == n * (n - 1) / 2);

            b3Array_Destroy(ref a);
        }
    }
}
