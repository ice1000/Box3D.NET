// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Translated from simd_sse2.h and simd_avx2.h by tools/c2cs/simd.py

using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using static Box3D.NET.B3Intrinsics;

namespace Box3D.NET
{
    public static class B3SimdOps
    {
        public static readonly Vector128<float> b3_zeroV = Vector128<float>.Zero;
        public static readonly Vector128<float> b3_halfV = Vector128.Create(0.5f, 0.5f, 0.5f, 0.5f);
        public static readonly Vector128<float> b3_oneV = Vector128.Create(1.0f, 1.0f, 1.0f, 1.0f);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetV(Vector128<float> a, int index)
        {
            return a.GetElement(index);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3ZeroW4()
        {
            return _mm_setzero_ps();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SplatW4(float scalar)
        {
            return _mm_set1_ps(scalar);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SetW4(float a, float b, float c, float d)
        {
            return _mm_setr_ps(a, b, c, d);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3LoadW4(ref readonly float data)
        {
            return _mm_loadu_ps(in data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreW4(ref float data, Vector128<float> a)
        {
            _mm_storeu_ps(ref data, a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3NegW4(Vector128<float> a)
        {
            // Create a mask with the sign bit set for each element
            Vector128<float> mask = _mm_set1_ps(-0.0f);

            // XOR the input with the mask to negate each element
            return _mm_xor_ps(a, mask);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3AbsW4(Vector128<float> a)
        {
            return _mm_andnot_ps(_mm_set1_ps(-0.0f), a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3AddW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_add_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SubW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_sub_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MulW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_mul_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3DivW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_div_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SqrtW4(Vector128<float> a)
        {
            return _mm_sqrt_ps(a);
        }

        // a + b * c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MulAddW4(Vector128<float> a, Vector128<float> b, Vector128<float> c)
        {
            return _mm_add_ps(a, _mm_mul_ps(b, c));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MinW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_min_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MaxW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_max_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3AndW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_and_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3OrW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_or_ps(a, b);
        }

        // a & ~b
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3AndNotW4(Vector128<float> a, Vector128<float> b)
        {
            // Arguments are reversed
            return _mm_andnot_ps(b, a);
        }

        // This is used to optimize selection of contact softness.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SoftMaskW4(ref readonly int indexA, ref readonly int indexB)
        {
            Vector128<int> zero = _mm_setzero_si128();
            Vector128<int> a = _mm_cmpeq_epi32(_mm_loadu_si128(in indexA), zero);
            Vector128<int> b = _mm_cmpeq_epi32(_mm_loadu_si128(in indexB), zero);
            return _mm_castsi128_ps(_mm_or_si128(a, b));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3GreaterThanW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_cmpgt_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3LessThanW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_cmplt_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3EqualsW4(Vector128<float> a, Vector128<float> b)
        {
            return _mm_cmpeq_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AllZeroW4(Vector128<float> a)
        {
            // Compare each element with zero
            Vector128<float> zero = _mm_setzero_ps();
            Vector128<float> cmp = _mm_cmpeq_ps(a, zero);

            // Create a mask from the comparison results
            int mask = _mm_movemask_ps(cmp);

            // If all elements are zero, the mask will be 0xF (1111 in binary)
            return mask == 0xF;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AnyTrueW4(Vector128<float> mask)
        {
            return _mm_movemask_ps(mask) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MoveMaskW4(Vector128<float> mask)
        {
            return _mm_movemask_ps(mask);
        }

        // component-wise returns mask ? b : a
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3BlendW4(Vector128<float> a, Vector128<float> b, Vector128<float> mask)
        {
            return _mm_or_ps(_mm_and_ps(mask, b), _mm_andnot_ps(mask, a));
        }

        // Replace the low bitCount mantissa bits of each lane with baseIndex + lane. The value must be
        // positive so the embedded index sorts with the value, and ties fall to the lower index.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3EmbedIndexW4(Vector128<float> value, int baseIndex, int bitCount)
        {
            int mask = (1 << bitCount) - 1;
            Vector128<int> index = _mm_add_epi32(_mm_set1_epi32(baseIndex), _mm_setr_epi32(0, 1, 2, 3));
            Vector128<float> clearLow = _mm_castsi128_ps(_mm_set1_epi32(~mask));
            return _mm_or_ps(_mm_and_ps(value, clearLow), _mm_castsi128_ps(index));
        }

        // Recovers the index embedded by b3EmbedIndexW4 from the lane holding the minimum.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MinIndexW4(Vector128<float> a, int bitCount)
        {
            a = _mm_min_ps(a, _mm_shuffle_ps(a, a, 0xB1));
            a = _mm_min_ps(a, _mm_shuffle_ps(a, a, 0x4E));
            return _mm_cvtsi128_si32(_mm_castps_si128(a)) & ((1 << bitCount) - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3TransposeW4(Vector128<float> r0, Vector128<float> r1, Vector128<float> r2, Vector128<float> r3, ref Vector128<float> c0, ref Vector128<float> c1, ref Vector128<float> c2, ref Vector128<float> c3)
        {
            Vector128<float> t0 = _mm_unpacklo_ps(r0, r2);
            Vector128<float> t1 = _mm_unpacklo_ps(r1, r3);
            Vector128<float> t2 = _mm_unpackhi_ps(r0, r2);
            Vector128<float> t3 = _mm_unpackhi_ps(r1, r3);
            c0 = _mm_unpacklo_ps(t0, t1);
            c1 = _mm_unpackhi_ps(t0, t1);
            c2 = _mm_unpacklo_ps(t2, t3);
            c3 = _mm_unpackhi_ps(t2, t3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3AddV(Vector128<float> a, Vector128<float> b)
        {
            return _mm_add_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SubV(Vector128<float> a, Vector128<float> b)
        {
            return _mm_sub_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MulV(Vector128<float> a, Vector128<float> b)
        {
            return _mm_mul_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3DivV(Vector128<float> a, Vector128<float> b)
        {
            return _mm_div_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3NegV(Vector128<float> a)
        {
            return _mm_sub_ps(_mm_setzero_ps(), a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3LoadV(ref readonly float src)
        {
            // xy = {src[0], src[1], 0.0f, 0.0f}
            Vector128<float> xy = _mm_castsi128_ps(_mm_loadl_epi64(in src));
            // z = {src[2], src[2], src[2], src[2]}
            Vector128<float> z = _mm_load_ss(in Unsafe.Add(ref Unsafe.AsRef(in src), 2));
            return _mm_movelh_ps(xy, z); // { src[0], src[1], src[2], 0.0f }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3ZeroV()
        {
            return _mm_setzero_ps();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetXV(Vector128<float> a)
        {
            return _mm_cvtss_f32(a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetYV(Vector128<float> a)
        {
            return _mm_cvtss_f32(_mm_shuffle_ps(a, a, 0x55));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetZV(Vector128<float> a)
        {
            return _mm_cvtss_f32(_mm_shuffle_ps(a, a, 0xAA));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3SplatV(float x)
        {
            return _mm_set_ps1(x);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3AbsV(Vector128<float> a)
        {
            // Abs(V) = Max(-V, V)
            Vector128<float> zero = _mm_setzero_ps();
            return _mm_max_ps(_mm_sub_ps(zero, a), a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MinV(Vector128<float> a, Vector128<float> b)
        {
            return _mm_min_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3MaxV(Vector128<float> a, Vector128<float> b)
        {
            return _mm_max_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3CrossV(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> yzX1 = _mm_shuffle_ps(a, a, 0xC9);
            Vector128<float> zxY1 = _mm_shuffle_ps(a, a, 0xD2);
            Vector128<float> yzX2 = _mm_shuffle_ps(b, b, 0xC9);
            Vector128<float> zxY2 = _mm_shuffle_ps(b, b, 0xD2);

            return _mm_sub_ps(_mm_mul_ps(yzX1, zxY2), _mm_mul_ps(zxY1, yzX2));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3ModifiedCrossV(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> yzX1 = _mm_shuffle_ps(a, a, 0xC9);
            Vector128<float> zxY1 = _mm_shuffle_ps(a, a, 0xD2);
            Vector128<float> yzX2 = _mm_shuffle_ps(b, b, 0xC9);
            Vector128<float> zxY2 = _mm_shuffle_ps(b, b, 0xD2);

            return _mm_add_ps(_mm_mul_ps(yzX1, zxY2), _mm_mul_ps(zxY1, yzX2));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AnyLess3V(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> v = _mm_cmplt_ps(a, b);
            return (_mm_movemask_ps(v) & 0x07) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AnyLessEq3V(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> v = _mm_cmple_ps(a, b);
            return (_mm_movemask_ps(v) & 0x07) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AnyGreater3V(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> v = _mm_cmpgt_ps(a, b);
            return (_mm_movemask_ps(v) & 0x07) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AllLessEq3V(Vector128<float> a, Vector128<float> b)
        {
            Vector128<float> v = _mm_cmple_ps(a, b);
            return (_mm_movemask_ps(v) & 0x07) == 0x07;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABBV b3LoadAABBV(in B3AABB aabb)
        {
            ref float start = ref Unsafe.AsRef(in aabb.lowerBound.X);
            // Same offset as Neon to avoid UB.
            Vector128<float> v1 = _mm_loadu_ps(in Unsafe.Add(ref start, 2));
            B3AABBV result = default;
            result.lower = _mm_loadu_ps(in start);
            result.upper = _mm_shuffle_ps(v1, v1, 0xF9);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3OverlapAABBV(B3AABBV a, B3AABBV b)
        {
            Vector128<float> test = _mm_and_ps(_mm_cmple_ps(a.lower, b.upper), _mm_cmple_ps(b.lower, a.upper));
            return (_mm_movemask_ps(test) & 0x7) == 0x7;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3OverlapNode(B3AABBV av, in B3TreeNode node)
        {
            return b3OverlapAABBV(av, b3LoadAABBV(in node.aabb));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3OverlapV(in B3AABB a, in B3AABB b)
        {
            return b3OverlapAABBV(b3LoadAABBV(in a), b3LoadAABBV(in b));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABBV b3UnionAABBV(B3AABBV a, B3AABBV b)
        {
            B3AABBV result = default;
            result.lower = _mm_min_ps(a.lower, b.lower);
            result.upper = _mm_max_ps(a.upper, b.upper);
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABBV b3UnionPairV(in B3TreeNode pair)
        {
            return b3UnionAABBV(b3LoadAABBV(in pair.aabb), b3LoadAABBV(in Unsafe.Add(ref Unsafe.AsRef(in pair), 1).aabb));
        }

        // Conditionally store an AABB. Avoids a branch.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreAABBV(ref B3AABB aabb, B3AABBV value, bool condition)
        {
            Vector128<float> lane3 = _mm_castsi128_ps(_mm_set_epi32(-1, 0, 0, 0));
            Vector128<float> uxSplat = _mm_shuffle_ps(value.upper, value.upper, 0x00);
            Vector128<float> raw0 = _mm_or_ps(_mm_andnot_ps(lane3, value.lower), _mm_and_ps(lane3, uxSplat));
            Vector128<float> raw1 = _mm_shuffle_ps(raw0, value.upper, 0x9E);

            ref float start = ref aabb.lowerBound.X;
            Vector128<float> mask = _mm_castsi128_ps(_mm_set1_epi32(condition ? -1 : 0));
            Vector128<float> old0 = _mm_loadu_ps(in start);
            Vector128<float> old1 = _mm_loadu_ps(in Unsafe.Add(ref start, 2));
            _mm_storeu_ps(ref start, _mm_or_ps(_mm_and_ps(mask, raw0), _mm_andnot_ps(mask, old0)));
            _mm_storeu_ps(ref Unsafe.Add(ref start, 2), _mm_or_ps(_mm_and_ps(mask, raw1), _mm_andnot_ps(mask, old1)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3ZeroW8()
        {
            return _mm256_setzero_ps();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3SplatW8(float scalar)
        {
            return _mm256_set1_ps(scalar);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3SetW8(float a, float b, float c, float d, float e, float f, float g, float h)
        {
            return _mm256_setr_ps(a, b, c, d, e, f, g, h);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3LoadW8(ref readonly float data)
        {
            return _mm256_loadu_ps(in data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreW8(ref float data, Vector256<float> a)
        {
            _mm256_storeu_ps(ref data, a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3NegW8(Vector256<float> a)
        {
            // Create a mask with the sign bit set for each element.
            Vector256<float> mask = _mm256_set1_ps(-0.0f);

            // XOR the input with the mask to negate each element.
            return _mm256_xor_ps(a, mask);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3AbsW8(Vector256<float> a)
        {
            return _mm256_andnot_ps(_mm256_set1_ps(-0.0f), a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3AddW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_add_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3SubW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_sub_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3MulW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_mul_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3DivW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_div_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3SqrtW8(Vector256<float> a)
        {
            return _mm256_sqrt_ps(a);
        }

        // a + b * c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3MulAddW8(Vector256<float> a, Vector256<float> b, Vector256<float> c)
        {
            return _mm256_add_ps(a, _mm256_mul_ps(b, c));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3MinW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_min_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3MaxW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_max_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3AndW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_and_ps(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3OrW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_or_ps(a, b);
        }

        // a & ~b
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3AndNotW8(Vector256<float> a, Vector256<float> b)
        {
            // Arguments are reversed
            return _mm256_andnot_ps(b, a);
        }

        // This is used to optimize selection of contact softness.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3SoftMaskW8(ref readonly int indexA, ref readonly int indexB)
        {
            Vector256<int> zero = _mm256_setzero_si256();
            Vector256<int> a = _mm256_cmpeq_epi32(_mm256_loadu_si256(in indexA), zero);
            Vector256<int> b = _mm256_cmpeq_epi32(_mm256_loadu_si256(in indexB), zero);
            return _mm256_castsi256_ps(_mm256_or_si256(a, b));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3GreaterThanW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_cmp_ps(a, b, _CMP_GT_OQ);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3LessThanW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_cmp_ps(a, b, _CMP_LT_OQ);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3EqualsW8(Vector256<float> a, Vector256<float> b)
        {
            return _mm256_cmp_ps(a, b, _CMP_EQ_OQ);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AllZeroW8(Vector256<float> a)
        {
            // Compare each element with zero
            Vector256<float> zero = _mm256_setzero_ps();
            Vector256<float> cmp = _mm256_cmp_ps(a, zero, _CMP_EQ_OQ);

            // Create a mask from the comparison results
            int mask = _mm256_movemask_ps(cmp);

            // If all elements are zero, the mask will be 0xFF (11111111 in binary)
            return mask == 0xFF;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AnyTrueW8(Vector256<float> mask)
        {
            return _mm256_movemask_ps(mask) != 0;
        }

        // Component-wise returns mask ? b : a
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3BlendW8(Vector256<float> a, Vector256<float> b, Vector256<float> mask)
        {
            return _mm256_or_ps(_mm256_and_ps(mask, b), _mm256_andnot_ps(mask, a));
        }

        // Replace the low bitCount mantissa bits of each lane with baseIndex + lane. The value must be
        // positive so the embedded index sorts with the value, and ties fall to the lower index.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<float> b3EmbedIndexW8(Vector256<float> value, int baseIndex, int bitCount)
        {
            int mask = (1 << bitCount) - 1;
            Vector256<int> index = _mm256_add_epi32(_mm256_set1_epi32(baseIndex), _mm256_setr_epi32(0, 1, 2, 3, 4, 5, 6, 7));
            Vector256<float> clearLow = _mm256_castsi256_ps(_mm256_set1_epi32(~mask));
            return _mm256_or_ps(_mm256_and_ps(value, clearLow), _mm256_castsi256_ps(index));
        }

        // Recovers the index embedded by b3EmbedIndexW8 from the lane holding the minimum.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MinIndexW8(Vector256<float> a, int bitCount)
        {
            Vector128<float> min = _mm_min_ps(_mm256_castps256_ps128(a), _mm256_extractf128_ps(a, 1));
            min = _mm_min_ps(_mm_shuffle_ps(min, min, 0xB1), min);
            min = _mm_min_ps(_mm_shuffle_ps(min, min, 0x4E), min);
            return _mm_cvtsi128_si32(_mm_castps_si128(min)) & ((1 << bitCount) - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3TransposeW8(Vector256<float> r0, Vector256<float> r1, Vector256<float> r2, Vector256<float> r3, Vector256<float> r4, Vector256<float> r5, Vector256<float> r6, Vector256<float> r7, ref Vector256<float> c0, ref Vector256<float> c1, ref Vector256<float> c2, ref Vector256<float> c3, ref Vector256<float> c4, ref Vector256<float> c5, ref Vector256<float> c6, ref Vector256<float> c7)
        {
            Vector256<float> t0 = _mm256_unpacklo_ps(r0, r1);
            Vector256<float> t1 = _mm256_unpackhi_ps(r0, r1);
            Vector256<float> t2 = _mm256_unpacklo_ps(r2, r3);
            Vector256<float> t3 = _mm256_unpackhi_ps(r2, r3);
            Vector256<float> t4 = _mm256_unpacklo_ps(r4, r5);
            Vector256<float> t5 = _mm256_unpackhi_ps(r4, r5);
            Vector256<float> t6 = _mm256_unpacklo_ps(r6, r7);
            Vector256<float> t7 = _mm256_unpackhi_ps(r6, r7);
            Vector256<float> tt0 = _mm256_shuffle_ps(t0, t2, 0x44);
            Vector256<float> tt1 = _mm256_shuffle_ps(t0, t2, 0xEE);
            Vector256<float> tt2 = _mm256_shuffle_ps(t1, t3, 0x44);
            Vector256<float> tt3 = _mm256_shuffle_ps(t1, t3, 0xEE);
            Vector256<float> tt4 = _mm256_shuffle_ps(t4, t6, 0x44);
            Vector256<float> tt5 = _mm256_shuffle_ps(t4, t6, 0xEE);
            Vector256<float> tt6 = _mm256_shuffle_ps(t5, t7, 0x44);
            Vector256<float> tt7 = _mm256_shuffle_ps(t5, t7, 0xEE);

            c0 = _mm256_permute2f128_ps(tt0, tt4, 0x20);
            c1 = _mm256_permute2f128_ps(tt1, tt5, 0x20);
            c2 = _mm256_permute2f128_ps(tt2, tt6, 0x20);
            c3 = _mm256_permute2f128_ps(tt3, tt7, 0x20);
            c4 = _mm256_permute2f128_ps(tt0, tt4, 0x31);
            c5 = _mm256_permute2f128_ps(tt1, tt5, 0x31);
            c6 = _mm256_permute2f128_ps(tt2, tt6, 0x31);
            c7 = _mm256_permute2f128_ps(tt3, tt7, 0x31);
        }
    }
}
