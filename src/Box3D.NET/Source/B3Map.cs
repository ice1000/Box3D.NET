// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Collections.Generic;

namespace Box3D.NET
{
    /// <summary>
    /// An entry of a B3Map
    /// </summary>
    public class B3MapEntry<TKey>
    {
        public TKey key;
        public int val;
    }

    /// <summary>
    /// Map iterator. The data is null at the end.
    /// </summary>
    public struct B3MapItr<TKey>
    {
        public B3MapEntry<TKey> data;
        internal int index;
    }

    /// <summary>
    /// Replaces the verstable hash maps of the C code with a Dictionary
    /// </summary>
    public class B3Map<TKey>
    {
        internal Dictionary<TKey, B3MapEntry<TKey>> table;

        public B3Map(IEqualityComparer<TKey> comparer = null)
        {
            table = new Dictionary<TKey, B3MapEntry<TKey>>(comparer);
        }
    }

    /// <summary>
    /// Compare hulls by content
    /// </summary>
    internal sealed class B3HullComparer : IEqualityComparer<B3HullData>
    {
        public bool Equals(B3HullData a, B3HullData b) => B3Hulls.b3CompareHullData(a, b);
        public int GetHashCode(B3HullData hull) => hull.hash.GetHashCode();
    }

    /// <summary>
    /// Compare meshes by content
    /// </summary>
    internal sealed class B3MeshComparer : IEqualityComparer<B3MeshData>
    {
        public bool Equals(B3MeshData a, B3MeshData b) => B3Blobs.b3CompareMeshData(a, b);
        public int GetHashCode(B3MeshData mesh) => mesh.hash.GetHashCode();
    }

    public class B3HullMap : B3Map<B3HullData>
    {
        public B3HullMap() : base(new B3HullComparer())
        {
        }
    }

    public class B3MeshMap : B3Map<B3MeshData>
    {
        public B3MeshMap() : base(new B3MeshComparer())
        {
        }
    }

    public class B3MaterialMap : B3Map<B3SurfaceMaterial>
    {
        public B3MaterialMap() : base(new B3MaterialComparer())
        {
        }
    }

    /// <summary>
    /// Compare materials bit by bit, like the C code
    /// </summary>
    internal sealed class B3MaterialComparer : IEqualityComparer<B3SurfaceMaterial>
    {
        public bool Equals(B3SurfaceMaterial a, B3SurfaceMaterial b) => B3Blobs.b3BytesEqual(a, b);
        public int GetHashCode(B3SurfaceMaterial m) => System.HashCode.Combine(m.friction, m.restitution, m.rollingResistance, m.tangentVelocity, m.userMaterialId, m.customColor);
    }

    public class B3VertexMap : B3Map<ulong>
    {
    }
}
