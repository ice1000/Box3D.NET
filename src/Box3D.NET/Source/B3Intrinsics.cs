// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace Box3D.NET
{
    /// <summary>
    /// The SSE2 and AVX intrinsics that the C code uses. Min and max follow the x86 rules for NaN and
    /// signed zero on all platforms so that the results do not depend on the CPU.
    /// </summary>
    internal static class B3Intrinsics
    {
        internal const int _CMP_EQ_OQ = 0;
        internal const int _CMP_LT_OQ = 17;
        internal const int _CMP_GT_OQ = 30;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_add_ps(Vector128<float> a, Vector128<float> b) => a + b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_sub_ps(Vector128<float> a, Vector128<float> b) => a - b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_mul_ps(Vector128<float> a, Vector128<float> b) => a * b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_div_ps(Vector128<float> a, Vector128<float> b) => a / b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_and_ps(Vector128<float> a, Vector128<float> b) => a & b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_or_ps(Vector128<float> a, Vector128<float> b) => a | b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_xor_ps(Vector128<float> a, Vector128<float> b) => a ^ b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_andnot_ps(Vector128<float> a, Vector128<float> b) => Vector128.AndNot(b, a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_min_ps(Vector128<float> a, Vector128<float> b) => Sse.IsSupported ? Sse.Min(a, b) : Vector128.ConditionalSelect(Vector128.LessThan(a, b), a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_max_ps(Vector128<float> a, Vector128<float> b) => Sse.IsSupported ? Sse.Max(a, b) : Vector128.ConditionalSelect(Vector128.GreaterThan(a, b), a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_sqrt_ps(Vector128<float> a) => Vector128.Sqrt(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_setzero_ps() => Vector128<float>.Zero;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_set1_ps(float a) => Vector128.Create(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_setr_ps(float e0, float e1, float e2, float e3) => Vector128.Create(e0, e1, e2, e3);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_loadu_ps(ref readonly float p) => Vector128.LoadUnsafe(in p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void _mm_storeu_ps(ref float p, Vector128<float> a) => a.StoreUnsafe(ref p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int _mm_movemask_ps(Vector128<float> a) => (int)a.ExtractMostSignificantBits();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_add_epi32(Vector128<int> a, Vector128<int> b) => a + b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_cmpeq_epi32(Vector128<int> a, Vector128<int> b) => Vector128.Equals(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_set1_epi32(int a) => Vector128.Create(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_setr_epi32(int e0, int e1, int e2, int e3) => Vector128.Create(e0, e1, e2, e3);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_setzero_si128() => Vector128<int>.Zero;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_or_si128(Vector128<int> a, Vector128<int> b) => a | b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_loadu_si128(ref readonly int p) => Vector128.LoadUnsafe(in p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_castsi128_ps(Vector128<int> a) => a.AsSingle();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_unpacklo_ps(Vector128<float> a, Vector128<float> b) => Sse.IsSupported ? Sse.UnpackLow(a, b) : Vector128.Create(a.GetElement(0), b.GetElement(0), a.GetElement(1), b.GetElement(1));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_unpackhi_ps(Vector128<float> a, Vector128<float> b) => Sse.IsSupported ? Sse.UnpackHigh(a, b) : Vector128.Create(a.GetElement(2), b.GetElement(2), a.GetElement(3), b.GetElement(3));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_add_ps(Vector256<float> a, Vector256<float> b) => a + b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_sub_ps(Vector256<float> a, Vector256<float> b) => a - b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_mul_ps(Vector256<float> a, Vector256<float> b) => a * b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_div_ps(Vector256<float> a, Vector256<float> b) => a / b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_and_ps(Vector256<float> a, Vector256<float> b) => a & b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_or_ps(Vector256<float> a, Vector256<float> b) => a | b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_xor_ps(Vector256<float> a, Vector256<float> b) => a ^ b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_andnot_ps(Vector256<float> a, Vector256<float> b) => Vector256.AndNot(b, a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_min_ps(Vector256<float> a, Vector256<float> b) => Avx.IsSupported ? Avx.Min(a, b) : Vector256.ConditionalSelect(Vector256.LessThan(a, b), a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_max_ps(Vector256<float> a, Vector256<float> b) => Avx.IsSupported ? Avx.Max(a, b) : Vector256.ConditionalSelect(Vector256.GreaterThan(a, b), a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_sqrt_ps(Vector256<float> a) => Vector256.Sqrt(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_setzero_ps() => Vector256<float>.Zero;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_set1_ps(float a) => Vector256.Create(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_setr_ps(float e0, float e1, float e2, float e3, float e4, float e5, float e6, float e7) => Vector256.Create(e0, e1, e2, e3, e4, e5, e6, e7);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_loadu_ps(ref readonly float p) => Vector256.LoadUnsafe(in p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void _mm256_storeu_ps(ref float p, Vector256<float> a) => a.StoreUnsafe(ref p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int _mm256_movemask_ps(Vector256<float> a) => (int)a.ExtractMostSignificantBits();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_add_epi32(Vector256<int> a, Vector256<int> b) => a + b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_cmpeq_epi32(Vector256<int> a, Vector256<int> b) => Vector256.Equals(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_set1_epi32(int a) => Vector256.Create(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_setr_epi32(int e0, int e1, int e2, int e3, int e4, int e5, int e6, int e7) => Vector256.Create(e0, e1, e2, e3, e4, e5, e6, e7);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_setzero_si256() => Vector256<int>.Zero;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_or_si256(Vector256<int> a, Vector256<int> b) => a | b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<int> _mm256_loadu_si256(ref readonly int p) => Vector256.LoadUnsafe(in p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_castsi256_ps(Vector256<int> a) => a.AsSingle();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_unpacklo_ps(Vector256<float> a, Vector256<float> b) => Avx.IsSupported ? Avx.UnpackLow(a, b) : Vector256.Create(_mm_unpacklo_ps(a.GetLower(), b.GetLower()), _mm_unpacklo_ps(a.GetUpper(), b.GetUpper()));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_unpackhi_ps(Vector256<float> a, Vector256<float> b) => Avx.IsSupported ? Avx.UnpackHigh(a, b) : Vector256.Create(_mm_unpackhi_ps(a.GetLower(), b.GetLower()), _mm_unpackhi_ps(a.GetUpper(), b.GetUpper()));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_cmpeq_ps(Vector128<float> a, Vector128<float> b) => Vector128.Equals(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_cmpge_ps(Vector128<float> a, Vector128<float> b) => Vector128.GreaterThanOrEqual(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_cmpgt_ps(Vector128<float> a, Vector128<float> b) => Vector128.GreaterThan(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_cmple_ps(Vector128<float> a, Vector128<float> b) => Vector128.LessThanOrEqual(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_cmplt_ps(Vector128<float> a, Vector128<float> b) => Vector128.LessThan(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_shuffle_ps(Vector128<float> a, Vector128<float> b, [ConstantExpected] byte control) => Sse.IsSupported ? Sse.Shuffle(a, b, control) : Vector128.Create(a.GetElement(control & 3), a.GetElement((control >> 2) & 3), b.GetElement((control >> 4) & 3), b.GetElement(control >> 6));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_shuffle_ps(Vector256<float> a, Vector256<float> b, [ConstantExpected] byte control) => Avx.IsSupported ? Avx.Shuffle(a, b, control) : Vector256.Create(_mm_shuffle_ps(a.GetLower(), b.GetLower(), control), _mm_shuffle_ps(a.GetUpper(), b.GetUpper(), control));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_permute2f128_ps(Vector256<float> a, Vector256<float> b, [ConstantExpected] byte control) => Avx.IsSupported ? Avx.Permute2x128(a, b, control) : control == 0x20 ? Vector256.Create(a.GetLower(), b.GetLower()) : Vector256.Create(a.GetUpper(), b.GetUpper());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector256<float> _mm256_cmp_ps(Vector256<float> a, Vector256<float> b, [ConstantExpected] int op) => op == _CMP_GT_OQ ? Vector256.GreaterThan(a, b) : op == _CMP_LT_OQ ? Vector256.LessThan(a, b) : Vector256.Equals(a, b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm256_castps256_ps128(Vector256<float> a) => a.GetLower();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm256_extractf128_ps(Vector256<float> a, [ConstantExpected] int i) => i == 0 ? a.GetLower() : a.GetUpper();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_load_ss(ref readonly float p) => Vector128.CreateScalar(p);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_loadl_epi64(ref readonly float p) => Vector128.CreateScalar(Unsafe.ReadUnaligned<long>(in Unsafe.As<float, byte>(ref Unsafe.AsRef(in p)))).AsInt32();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_movelh_ps(Vector128<float> a, Vector128<float> b) => Vector128.Create(a.GetLower(), b.GetLower());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<float> _mm_set_ps1(float a) => Vector128.Create(a);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_set_epi32(int e3, int e2, int e1, int e0) => Vector128.Create(e0, e1, e2, e3);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static float _mm_cvtss_f32(Vector128<float> a) => a.ToScalar();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int _mm_cvtsi128_si32(Vector128<int> a) => a.ToScalar();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector128<int> _mm_castps_si128(Vector128<float> a) => a.AsInt32();
    }
}
