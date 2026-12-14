// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using System.Numerics;
using NUnit.Framework;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3NameCaches;

namespace Box3D.NET.Test
{
    /// <summary>
    /// Written by hand. These cover the parts where the port stores data differently from C: the name cache
    /// (test_name_cache.c) and the content hashes of hulls, meshes and height fields (test_hash.c).
    /// </summary>
    public class PortSpecificTest
    {
        [Test]
        public static void NameCacheUnit()
        {
            B3NameCache cache = b3CreateNameCache();

            // Empty and null map to the null id, which resolves to no string.
            Assert.That(b3AddName(cache, "") == B3_NULL_NAME);
            Assert.That(b3AddName(cache, null) == B3_NULL_NAME);
            Assert.That(b3FindName(cache, B3_NULL_NAME) == null);

            uint crate = b3AddName(cache, "crate");
            uint barrel = b3AddName(cache, "barrel");
            Assert.That(crate != B3_NULL_NAME && barrel != B3_NULL_NAME && crate != barrel);
            Assert.That(b3FindName(cache, crate) == "crate");
            Assert.That(b3FindName(cache, barrel) == "barrel");
            Assert.That(b3AddName(cache, "crate") == crate);
            Assert.That(cache.map.Count == 2);

            string longName = new string('a', 4095);
            uint longId = b3AddName(cache, longName);
            Assert.That(b3FindName(cache, longId) == longName);
            Assert.That(cache.map.Count == 3);

            b3DestroyNameCache(cache);
        }

        [Test]
        public static void BoxHullHashes()
        {
            HashSet<ulong> hashes = new HashSet<ulong>();
            for (int i = 1; i <= 8; ++i)
            {
                for (int j = 1; j <= 8; ++j)
                {
                    for (int k = 1; k <= 8; ++k)
                    {
                        ulong hash = b3MakeBoxHull(0.1f * i, 0.1f * j, 0.1f * k).@base.hash;
                        Assert.That(hash != 0);
                        Assert.That(hash == b3MakeBoxHull(0.1f * i, 0.1f * j, 0.1f * k).@base.hash);
                        Assert.That(hashes.Add(hash));
                    }
                }
            }
        }

        [Test]
        public static void MeshHashes()
        {
            ulong a = b3CreateGridMesh(4, 4, 1.0f, 1, true).hash;
            Assert.That(a != 0);
            Assert.That(a == b3CreateGridMesh(4, 4, 1.0f, 1, true).hash);
            Assert.That(a != b3CreateGridMesh(4, 4, 1.5f, 1, true).hash);
            Assert.That(a != b3CreateGridMesh(5, 4, 1.0f, 1, true).hash);
        }

        [Test]
        public static void HeightFieldHashes()
        {
            ulong a = b3CreateWave(8, 8, Vector3.One, 0.1f, 0.1f, false).hash;
            Assert.That(a != 0);
            Assert.That(a == b3CreateWave(8, 8, Vector3.One, 0.1f, 0.1f, false).hash);
            Assert.That(a != b3CreateWave(8, 8, Vector3.One, 0.2f, 0.1f, false).hash);
        }
    }
}
