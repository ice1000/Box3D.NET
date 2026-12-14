// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.Shared.MeshDrop;

namespace Box3D.NET.Shared
{
    public static class Utils
    {
        public const int RAND_LIMIT = 32767;
        public const int RAND_SEED = 12345;

        public static uint g_randomSeed = RAND_SEED;

        /// <summary>
        /// Simple random number generator. Using this instead of rand() for cross platform determinism.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RandomInt()
        {
            // XorShift32 algorithm
            uint x = g_randomSeed;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            g_randomSeed = x;

            // Map the 32-bit value to the range 0 to RAND_LIMIT
            return (int)(x % (uint)(RAND_LIMIT + 1));
        }

        /// <summary>
        /// Random integer in range [lo, hi]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float RandomIntRange(int lo, int hi)
        {
            return lo + RandomInt() % (hi - lo + 1);
        }

        /// <summary>
        /// Random number in range [-1,1]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float RandomFloat()
        {
            float r = (RandomInt() & RAND_LIMIT);
            r /= RAND_LIMIT;
            r = 2.0f * r - 1.0f;
            return r;
        }

        /// <summary>
        /// Random floating point number in range [lo, hi]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float RandomFloatRange(float lo, float hi)
        {
            float r = (RandomInt() & RAND_LIMIT);
            r /= RAND_LIMIT;
            r = (hi - lo) * r + lo;
            return r;
        }

        /// <summary>
        /// Random vector with coordinates in range [lo, hi]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 RandomVec3(Vector3 lo, Vector3 hi)
        {
            Vector3 v = default;
            v.X = RandomFloatRange(lo.X, hi.X);
            v.Y = RandomFloatRange(lo.Y, hi.Y);
            v.Z = RandomFloatRange(lo.Z, hi.Z);
            return v;
        }

        /// <summary>
        /// Random world position with coordinates in range [lo, hi]
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Pos RandomPos(Vector3 lo, Vector3 hi)
        {
            B3Pos v = default;
            v.X = RandomFloatRange(lo.X, hi.X);
            v.Y = RandomFloatRange(lo.Y, hi.Y);
            v.Z = RandomFloatRange(lo.Z, hi.Z);
            return v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 RandomVec3Uniform(float lo, float hi)
        {
            Vector3 v = default;
            v.X = RandomFloatRange(lo, hi);
            v.Y = RandomFloatRange(lo, hi);
            v.Z = RandomFloatRange(lo, hi);
            return v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 RandomUnitVector()
        {
            // Generate uniformly distributed random quaternion using Shoemake's method
            // Reference: "Uniform Random Rotations", Ken Shoemake, Graphics Gems III, 1992

            float u1 = RandomFloatRange(0.0f, 1.0f);
            float u2 = RandomFloatRange(0.0f, 2.0f * B3_PI);
            float u3 = RandomFloatRange(0.0f, 2.0f * B3_PI);

            float sqrt1MinusU1 = MathF.Sqrt(1.0f - u1);
            float sqrtU1 = MathF.Sqrt(u1);

            B3CosSin cs2 = b3ComputeCosSin(u2);
            B3CosSin cs3 = b3ComputeCosSin(u3);

            Vector3 v = default;
            v.X = sqrt1MinusU1 * cs2.sine;
            v.Y = sqrt1MinusU1 * cs2.cosine;
            v.Z = sqrtU1 * cs3.sine;

            return v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat RandomQuat()
        {
            // Generate uniformly distributed random quaternion using Shoemake's method
            // Reference: "Uniform Random Rotations", Ken Shoemake, Graphics Gems III, 1992

            float u1 = RandomFloatRange(0.0f, 1.0f);
            float u2 = RandomFloatRange(0.0f, 2.0f * B3_PI);
            float u3 = RandomFloatRange(0.0f, 2.0f * B3_PI);

            float sqrt1MinusU1 = MathF.Sqrt(1.0f - u1);
            float sqrtU1 = MathF.Sqrt(u1);

            B3CosSin cs2 = b3ComputeCosSin(u2);
            B3CosSin cs3 = b3ComputeCosSin(u3);

            B3Quat q = default;
            q.v.X = sqrt1MinusU1 * cs2.sine;
            q.v.Y = sqrt1MinusU1 * cs2.cosine;
            q.v.Z = sqrtU1 * cs3.sine;
            q.s = sqrtU1 * cs3.cosine;

            return q;
        }

        public static int GetNumberOfCores()
        {
            return System.Environment.ProcessorCount;
        }
    }
}
