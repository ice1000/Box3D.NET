// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3CTZs;
using static Box3D.NET.B3Tables;
using static Box3D.NET.B3Timers;
using static Box3D.NET.Test.IdTest;
using static Box3D.NET.Test.MathTest;
using static Box3D.NET.Test.RestitutionTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class TableTest
    {
        public const int SET_SPAN = 317;
        public const int ITEM_COUNT = ((SET_SPAN * SET_SPAN - SET_SPAN) / 2);

        [Test]
        public static void Run()
        {
            int power = b3BoundingPowerOf2(3008);
            Assert.That(power == 12);

            int nextPowerOf2 = b3RoundUpPowerOf2(3008);
            Assert.That(nextPowerOf2 == (1 << power));

            int N = SET_SPAN;
            uint itemCount = ITEM_COUNT;
            B3FixedArray50086<bool> removed = default;

            for (int iter = 0; iter < 1; ++iter)
            {
                B3HashSet set = b3CreateSet(16);

                // Fill set
                for (int i = 0; i < N; ++i)
                {
                    for (int j = i + 1; j < N; ++j)
                    {
                        ulong key = b3ShapePairKey(i, j, 0);
                        b3AddKey(ref set, key);
                    }
                }

                Assert.That(set.count == itemCount);

                // Remove a portion of the set
                int k = 0;
                uint removeCount = 0;
                for (int i = 0; i < N; ++i)
                {
                    for (int j = i + 1; j < N; ++j)
                    {
                        if (j == i + 1)
                        {
                            ulong key = b3ShapePairKey(i, j, 0);
                            b3RemoveKey(ref set, key);
                            removed[k++] = true;
                            removeCount += 1;
                        }
                        else
                        {
                            removed[k++] = false;
                        }
                    }
                }

                Assert.That(set.count == (itemCount - removeCount));

                B3AtomicInt b3_probeCount = default;
                b3AtomicStoreInt(ref b3_probeCount, 0);

                // Test key search
                // ~5ns per search on an AMD 7950x
                ulong ticks = b3GetTicks();

                k = 0;
                for (int i = 0; i < N; ++i)
                {
                    for (int j = i + 1; j < N; ++j)
                    {
                        ulong key = b3ShapePairKey(j, i, 0);
                        Assert.That(b3ContainsKey(set, key) || removed[k]);
                        k += 1;
                    }
                }

                float ms = b3GetMilliseconds(ticks);
                Console.WriteLine($"set: count = {itemCount}, b3ContainsKey = {ms:F5} ms, ave = {1000.0f * ms / itemCount:F5} us");

                int probeCount = b3AtomicLoadInt(ref b3_probeCount);
                float aveProbeCount = (float)probeCount / itemCount;
                Console.WriteLine($"item count = {itemCount}, probe count = {probeCount}, ave probe count {aveProbeCount:F2}");

                // Remove all keys from set
                for (int i = 0; i < N; ++i)
                {
                    for (int j = i + 1; j < N; ++j)
                    {
                        ulong key = b3ShapePairKey(i, j, 0);
                        b3RemoveKey(ref set, key);
                    }
                }

                Assert.That(set.count == 0);

                b3DestroySet(ref set);
            }
        }
    }
}
