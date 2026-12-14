// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Text;
using static Box3D.NET.B3Diagnostics;

namespace Box3D.NET
{
    public static class B3NameCaches
    {
        public const uint B3_NULL_NAME = 0u;
        private const uint FNV32_OFFSET_BASIS = 0x811c9dc5u;
        private const uint FNV32_PRIME = 0x01000193u;

        // http://www.isthe.com/chongo/src/fnv/hash_32a.c
        public static uint b3Hash32(ReadOnlySpan<byte> data, int length)
        {
            uint hash = FNV32_OFFSET_BASIS;
            for (int i = 0; i < length; ++i)
            {
                hash ^= data[i];
                hash *= FNV32_PRIME;
            }

            return hash;
        }

        public static B3NameCache b3CreateNameCache()
        {
            return new B3NameCache();
        }

        public static void b3DestroyNameCache(B3NameCache cache)
        {
            cache.map.Clear();
        }

        public static uint b3AddName(B3NameCache cache, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return B3_NULL_NAME;
            }

            byte[] bytes = Encoding.UTF8.GetBytes(name);
            uint id = b3Hash32(bytes, bytes.Length);
            id = id == 0 ? 1 : id;

            if (cache.map.TryGetValue(id, out string old))
            {
                if (old != name)
                {
                    // Different name, same hash
                    b3Log($"Hash collision on {name}");
                }

                return id;
            }

            cache.map.Add(id, name);
            return id;
        }

        public static string b3FindName(B3NameCache cache, uint id)
        {
            return cache.map.TryGetValue(id, out string name) ? name : null;
        }

        public static string b3FindNameWithDefault(B3NameCache cache, uint id, string def)
        {
            return b3FindName(cache, id) ?? def;
        }
    }
}
