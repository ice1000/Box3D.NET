// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Collections.Generic;

namespace Box3D.NET
{
    /// <summary>
    /// The hash map functions that verstable.h instantiates in C
    /// </summary>
    public static class B3Maps
    {
        public static void b3HullMap_init(B3HullMap map)
        {
            map = new B3HullMap();
        }

        public static void b3HullMap_reserve(B3HullMap map, ulong capacity)
        {
            map.table.EnsureCapacity((int)capacity);
        }

        public static void b3HullMap_cleanup(B3HullMap map)
        {
            map.table.Clear();
        }

        public static int b3HullMap_size(B3HullMap map)
        {
            return map.table.Count;
        }

        public static int b3HullMap_bucket_count(B3HullMap map)
        {
            return map.table.Capacity;
        }

        public static bool b3HullMap_is_end(B3MapItr<B3HullData> itr)
        {
            return itr.data == null;
        }

        public static B3MapItr<B3HullData> b3HullMap_get(B3HullMap map, B3HullData key)
        {
            map.table.TryGetValue(key, out B3MapEntry<B3HullData> entry);
            return new B3MapItr<B3HullData> { data = entry };
        }

        public static B3MapItr<B3HullData> b3HullMap_insert(B3HullMap map, B3HullData key, int value)
        {
            B3MapEntry<B3HullData> entry = new B3MapEntry<B3HullData> { key = key, val = value };
            map.table[key] = entry;
            return new B3MapItr<B3HullData> { data = entry };
        }

        public static B3MapItr<B3HullData> b3HullMap_get_or_insert(B3HullMap map, B3HullData key, int value)
        {
            B3MapItr<B3HullData> itr = b3HullMap_get(map, key);
            return itr.data != null ? itr : b3HullMap_insert(map, key, value);
        }

        public static void b3HullMap_erase_itr(B3HullMap map, B3MapItr<B3HullData> itr)
        {
            map.table.Remove(itr.data.key);
        }

        public static void b3MeshMap_init(B3MeshMap map)
        {
            map = new B3MeshMap();
        }

        public static void b3MeshMap_reserve(B3MeshMap map, ulong capacity)
        {
            map.table.EnsureCapacity((int)capacity);
        }

        public static void b3MeshMap_cleanup(B3MeshMap map)
        {
            map.table.Clear();
        }

        public static int b3MeshMap_size(B3MeshMap map)
        {
            return map.table.Count;
        }

        public static int b3MeshMap_bucket_count(B3MeshMap map)
        {
            return map.table.Capacity;
        }

        public static bool b3MeshMap_is_end(B3MapItr<B3MeshData> itr)
        {
            return itr.data == null;
        }

        public static B3MapItr<B3MeshData> b3MeshMap_get(B3MeshMap map, B3MeshData key)
        {
            map.table.TryGetValue(key, out B3MapEntry<B3MeshData> entry);
            return new B3MapItr<B3MeshData> { data = entry };
        }

        public static B3MapItr<B3MeshData> b3MeshMap_insert(B3MeshMap map, B3MeshData key, int value)
        {
            B3MapEntry<B3MeshData> entry = new B3MapEntry<B3MeshData> { key = key, val = value };
            map.table[key] = entry;
            return new B3MapItr<B3MeshData> { data = entry };
        }

        public static B3MapItr<B3MeshData> b3MeshMap_get_or_insert(B3MeshMap map, B3MeshData key, int value)
        {
            B3MapItr<B3MeshData> itr = b3MeshMap_get(map, key);
            return itr.data != null ? itr : b3MeshMap_insert(map, key, value);
        }

        public static void b3MeshMap_erase_itr(B3MeshMap map, B3MapItr<B3MeshData> itr)
        {
            map.table.Remove(itr.data.key);
        }

        public static void b3MaterialMap_init(B3MaterialMap map)
        {
            map = new B3MaterialMap();
        }

        public static void b3MaterialMap_reserve(B3MaterialMap map, ulong capacity)
        {
            map.table.EnsureCapacity((int)capacity);
        }

        public static void b3MaterialMap_cleanup(B3MaterialMap map)
        {
            map.table.Clear();
        }

        public static int b3MaterialMap_size(B3MaterialMap map)
        {
            return map.table.Count;
        }

        public static int b3MaterialMap_bucket_count(B3MaterialMap map)
        {
            return map.table.Capacity;
        }

        public static bool b3MaterialMap_is_end(B3MapItr<B3SurfaceMaterial> itr)
        {
            return itr.data == null;
        }

        public static B3MapItr<B3SurfaceMaterial> b3MaterialMap_get(B3MaterialMap map, in B3SurfaceMaterial key)
        {
            map.table.TryGetValue(key, out B3MapEntry<B3SurfaceMaterial> entry);
            return new B3MapItr<B3SurfaceMaterial> { data = entry };
        }

        public static B3MapItr<B3SurfaceMaterial> b3MaterialMap_insert(B3MaterialMap map, in B3SurfaceMaterial key, int value)
        {
            B3MapEntry<B3SurfaceMaterial> entry = new B3MapEntry<B3SurfaceMaterial> { key = key, val = value };
            map.table[key] = entry;
            return new B3MapItr<B3SurfaceMaterial> { data = entry };
        }

        public static B3MapItr<B3SurfaceMaterial> b3MaterialMap_get_or_insert(B3MaterialMap map, in B3SurfaceMaterial key, int value)
        {
            B3MapItr<B3SurfaceMaterial> itr = b3MaterialMap_get(map, key);
            return itr.data != null ? itr : b3MaterialMap_insert(map, key, value);
        }

        public static void b3MaterialMap_erase_itr(B3MaterialMap map, B3MapItr<B3SurfaceMaterial> itr)
        {
            map.table.Remove(itr.data.key);
        }

        public static void b3VertexMap_init(B3VertexMap map)
        {
            map = new B3VertexMap();
        }

        public static void b3VertexMap_reserve(B3VertexMap map, ulong capacity)
        {
            map.table.EnsureCapacity((int)capacity);
        }

        public static void b3VertexMap_cleanup(B3VertexMap map)
        {
            map.table.Clear();
        }

        public static int b3VertexMap_size(B3VertexMap map)
        {
            return map.table.Count;
        }

        public static int b3VertexMap_bucket_count(B3VertexMap map)
        {
            return map.table.Capacity;
        }

        public static bool b3VertexMap_is_end(B3MapItr<ulong> itr)
        {
            return itr.data == null;
        }

        public static B3MapItr<ulong> b3VertexMap_get(B3VertexMap map, ulong key)
        {
            map.table.TryGetValue(key, out B3MapEntry<ulong> entry);
            return new B3MapItr<ulong> { data = entry };
        }

        public static B3MapItr<ulong> b3VertexMap_insert(B3VertexMap map, ulong key, int value)
        {
            B3MapEntry<ulong> entry = new B3MapEntry<ulong> { key = key, val = value };
            map.table[key] = entry;
            return new B3MapItr<ulong> { data = entry };
        }

        public static B3MapItr<ulong> b3VertexMap_get_or_insert(B3VertexMap map, ulong key, int value)
        {
            B3MapItr<ulong> itr = b3VertexMap_get(map, key);
            return itr.data != null ? itr : b3VertexMap_insert(map, key, value);
        }

        public static void b3VertexMap_erase_itr(B3VertexMap map, B3MapItr<ulong> itr)
        {
            map.table.Remove(itr.data.key);
        }

    }
}
