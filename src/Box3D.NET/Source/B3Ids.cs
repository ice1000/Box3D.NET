// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.CompilerServices;
using System;

namespace Box3D.NET
{
    public static class B3Ids
    {
        /// <summary>
        /// Use these to make your identifiers null.
        /// You may also use zero initialization to get null.
        /// </summary>
        public static readonly B3WorldId b3_nullWorldId = default;
        public static readonly B3BodyId b3_nullBodyId = default;
        public static readonly B3ShapeId b3_nullShapeId = default;
        public static readonly B3JointId b3_nullJointId = default;
        public static readonly B3ContactId b3_nullContactId = default;

        /// <summary>
        /// Store a world id into a uint32_t.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3StoreWorldId(B3WorldId id)
        {
            return ((uint)id.index1 << 16) | id.generation;
        }

        /// <summary>
        /// Load a uint32_t into a world id.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3WorldId b3LoadWorldId(uint x)
        {
            B3WorldId id = new B3WorldId { index1 = (ushort)(x >> 16), generation = (ushort)x };
            return id;
        }

        /// <summary>
        /// Store a body id into a uint64_t.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong b3StoreBodyId(B3BodyId id)
        {
            return ((ulong)id.index1 << 32) | (ulong)id.world0 << 16 | id.generation;
        }

        /// <summary>
        /// Load a uint64_t into a body id.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3BodyId b3LoadBodyId(ulong x)
        {
            B3BodyId id = new B3BodyId { index1 = (int)(x >> 32), world0 = (ushort)(x >> 16), generation = (ushort)x };
            return id;
        }

        /// <summary>
        /// Store a shape id into a uint64_t.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong b3StoreShapeId(B3ShapeId id)
        {
            return ((ulong)id.index1 << 32) | (ulong)id.world0 << 16 | id.generation;
        }

        /// <summary>
        /// Load a uint64_t into a shape id.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3ShapeId b3LoadShapeId(ulong x)
        {
            B3ShapeId id = new B3ShapeId { index1 = (int)(x >> 32), world0 = (ushort)(x >> 16), generation = (ushort)x };
            return id;
        }

        /// <summary>
        /// Store a joint id into a uint64_t.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong b3StoreJointId(B3JointId id)
        {
            return ((ulong)id.index1 << 32) | (ulong)id.world0 << 16 | id.generation;
        }

        /// <summary>
        /// Load a uint64_t into a joint id.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3JointId b3LoadJointId(ulong x)
        {
            B3JointId id = new B3JointId { index1 = (int)(x >> 32), world0 = (ushort)(x >> 16), generation = (ushort)x };
            return id;
        }

        /// <summary>
        /// Store a contact id into three uint32 values
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreContactId(B3ContactId id, Span<uint> values)
        {
            values[0] = (uint)id.index1;
            values[1] = id.world0;
            values[2] = id.generation;
        }

        /// <summary>
        /// Load a contact id from three uint32 values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3ContactId b3LoadContactId(Span<uint> values)
        {
            B3ContactId id = default;
            id.index1 = (int)values[0];
            id.world0 = (ushort)values[1];
            id.padding = 0;
            id.generation = values[2];
            return id;
        }
    }
}
