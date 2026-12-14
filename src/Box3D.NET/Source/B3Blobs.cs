// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Box3D.NET
{
    /// <summary>
    /// Hash, copy, and compare functions for the geometry that the C code keeps in single memory blocks.
    /// The hash values differ from the C version, they are only used to detect equal content.
    /// </summary>
    public static class B3Blobs
    {
        private const ulong Multiplier = 0x9E3779B97F4A7C15ul;

        private static ulong Mix(ulong h, ulong value)
        {
            ulong high = Math.BigMul(h ^ value, Multiplier, out ulong low);
            return high ^ low ^ (h << 1);
        }

        private static ulong HashArray<T>(ulong h, T[] array) where T : unmanaged
        {
            return b3HashBytes(h, MemoryMarshal.AsBytes(array.AsSpan()));
        }

        public static ulong b3HashBytes(ulong h, ReadOnlySpan<byte> bytes)
        {
            h = Mix(h, (ulong)bytes.Length + 1);
            while (bytes.Length >= 8)
            {
                h = Mix(h, MemoryMarshal.Read<ulong>(bytes));
                bytes = bytes[8..];
            }

            ulong tail = 0;
            for (int i = 0; i < bytes.Length; ++i)
            {
                tail |= (ulong)bytes[i] << (8 * i);
            }

            return Mix(h, tail);
        }

        private static ulong NonZero(ulong h)
        {
            return h == 0 ? 1 : h;
        }

        public static ulong b3HashHull(B3HullData hull)
        {
            ulong h = Mix(hull.version, (ulong)hull.vertexCount);
            h = HashArray(h, hull.vertices);
            h = HashArray(h, hull.points);
            h = HashArray(h, hull.edges);
            h = HashArray(h, hull.planes);
            h = HashArray(h, hull.faces);
            return NonZero(h);
        }

        public static ulong b3HashMesh(B3MeshData mesh)
        {
            ulong h = Mix(mesh.version, (ulong)mesh.vertexCount);
            h = HashArray(h, mesh.nodes);
            h = HashArray(h, mesh.vertices);
            h = HashArray(h, mesh.triangles);
            h = HashArray(h, mesh.materialIndices);
            h = HashArray(h, mesh.flags);
            h = HashArray(h, mesh.edgeAngles);
            h = HashArray(h, mesh.vertexFlags);
            return NonZero(h);
        }

        public static ulong b3HashHeightField(B3HeightFieldData hf)
        {
            ulong h = Mix(hf.version, ((ulong)hf.columnCount << 32) | (uint)hf.rowCount);
            h = b3HashBytes(h, MemoryMarshal.AsBytes(new ReadOnlySpan<System.Numerics.Vector3>(in hf.scale)));
            h = Mix(h, ((ulong)BitConverter.SingleToUInt32Bits(hf.minHeight) << 32) | BitConverter.SingleToUInt32Bits(hf.maxHeight));
            h = Mix(h, hf.clockwise);
            h = HashArray(h, hf.heights);
            h = HashArray(h, hf.materialIndices);
            h = HashArray(h, hf.flags);
            return NonZero(h);
        }

        private static T[] Copy<T>(T[] a)
        {
            return (T[])a?.Clone();
        }

        /// <summary>
        /// Deep copy without validation
        /// </summary>
        public static B3HullData b3CopyHull(B3HullData hull)
        {
            return new B3HullData
            {
                version = hull.version,
                hash = hull.hash,
                aabb = hull.aabb,
                surfaceArea = hull.surfaceArea,
                volume = hull.volume,
                innerRadius = hull.innerRadius,
                center = hull.center,
                centralInertia = hull.centralInertia,
                vertexCount = hull.vertexCount,
                edgeCount = hull.edgeCount,
                faceCount = hull.faceCount,
                byteCount = hull.byteCount,
                vertices = Copy(hull.vertices),
                points = Copy(hull.points),
                edges = Copy(hull.edges),
                planes = Copy(hull.planes),
                faces = Copy(hull.faces),
                soaVertices = Copy(hull.soaVertices),
                soaNormals = Copy(hull.soaNormals),
                edgeCosines = Copy(hull.edgeCosines),
            };
        }

        private static bool ArrayEqual<T>(T[] a, T[] b) where T : unmanaged
        {
            return MemoryMarshal.AsBytes(a.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(b.AsSpan()));
        }

        public static bool b3BytesEqual<T>(in T a, in T b) where T : unmanaged
        {
            return MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in a)).SequenceEqual(MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in b)));
        }

        public static bool b3CompareHulls(B3HullData a, B3HullData b)
        {
            return ReferenceEquals(a, b) ||
                   (a.hash == b.hash && a.byteCount == b.byteCount && a.version == b.version && b3BytesEqual(a.centralInertia, b.centralInertia) &&
                    b3BytesEqual(a.center, b.center) && a.volume == b.volume && a.surfaceArea == b.surfaceArea &&
                    ArrayEqual(a.vertices, b.vertices) && ArrayEqual(a.points, b.points) && ArrayEqual(a.edges, b.edges) &&
                    ArrayEqual(a.planes, b.planes) && ArrayEqual(a.faces, b.faces));
        }

        public static bool b3CompareMeshData(B3MeshData a, B3MeshData b)
        {
            return ReferenceEquals(a, b) ||
                   (a.hash == b.hash && a.byteCount == b.byteCount && a.version == b.version && ArrayEqual(a.nodes, b.nodes) &&
                    ArrayEqual(a.vertices, b.vertices) && ArrayEqual(a.triangles, b.triangles) &&
                    ArrayEqual(a.materialIndices, b.materialIndices) && ArrayEqual(a.flags, b.flags) &&
                    ArrayEqual(a.edgeAngles, b.edgeAngles) && ArrayEqual(a.vertexFlags, b.vertexFlags));
        }

        /// <summary>
        /// The two segment points of a capsule as a span
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<System.Numerics.Vector3> b3GetCapsulePoints(in B3Capsule capsule)
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in capsule.center1), 2);
        }

        /// <summary>
        /// View consecutive float members as a span. The caller must stay inside of the struct.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<float> b3FloatSpan(ref readonly float first)
        {
            return MemoryMarshal.CreateSpan(ref Unsafe.AsRef(in first), 16);
        }

        /// <summary>
        /// Hash the bytes of a value, see b3Hash
        /// </summary>
        public static uint b3HashValue<T>(uint hash, in T value) where T : unmanaged
        {
            return B3Timers.b3Hash(hash, MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in value)), Unsafe.SizeOf<T>());
        }

        /// <summary>
        /// Read back a value that was boxed to use it as a callback context
        /// </summary>
        public static void b3Unbox<T>(object box, out T value) where T : struct
        {
            value = (T)box;
        }

        /// <summary>
        /// View a struct that consists of floats as a span
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<float> b3AsFloats<T>(ref readonly T value) where T : struct
        {
            return MemoryMarshal.CreateSpan(ref Unsafe.As<T, float>(ref Unsafe.AsRef(in value)), Unsafe.SizeOf<T>() / sizeof(float));
        }

        /// <summary>
        /// The index of a mesh node that is a reference into the node array
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetMeshNodeIndex(B3MeshData mesh, in B3MeshNode node)
        {
            return (int)(Unsafe.ByteOffset(ref MemoryMarshal.GetArrayDataReference(mesh.nodes), ref Unsafe.AsRef(in node)) / Unsafe.SizeOf<B3MeshNode>());
        }
    }
}
