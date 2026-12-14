// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3CTZs;

namespace Box3D.NET.Test
{
    public class BitsetTest
    {
        public const int COUNT = 169;

        [Test]
        public static void TestBitMath()
        {
            uint r1 = b3CLZ32(9);
            Assert.That(r1 == (uint)(31 - 3));

            for (int i = 1; i < 1000; ++i)
            {
                int e1 = b3LowerPowerOf2Exponent(i);
                int e2 = (int)MathF.Floor(MathF.Log2(i));
                Assert.That(e1 == e2);
            }
        }

        [Test]
        public static void TestBitSet()
        {
            B3BitSet bitSet = b3CreateBitSet(COUNT);

            b3SetBitCountAndClear(ref bitSet, COUNT);
            B3FixedArray169<bool> values = default;

            int i1 = 0;
            int i2 = 1;
            b3SetBit(ref bitSet, (uint)i1);
            values[i1] = true;

            while (i2 < COUNT)
            {
                b3SetBit(ref bitSet, (uint)i2);
                values[i2] = true;
                int next = i1 + i2;
                i1 = i2;
                i2 = next;
            }

            for (int i = 0; i < COUNT; ++i)
            {
                bool value = b3GetBit(bitSet, (uint)i);
                Assert.That(value == values[i]);
            }

            b3DestroyBitSet(ref bitSet);
        }
    }
}
