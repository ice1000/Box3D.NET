//@ b3GetManifoldsW@src/wide8.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<B3ContactManifoldW8> b3GetManifoldsW(ref readonly B3ContactConstraintW8 c)
        {
            return c.manifolds.AsSpan();
        }
//@ b3GetConstraintW@src/wide8.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW8 b3GetConstraintW(B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts, int index,
            int fixedManifoldCount)
        {
            return ref ((B3ContactConstraintW8[])@base.constraints)[@base.start + index];
        }
//@ b3NextConstraintW@src/wide8.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW8 b3NextConstraintW(ref B3ContactConstraintW8 c, int manifoldCount)
        {
            // The loops advance after the last constraint as well, so this may point to the end of the array.
            return ref Unsafe.Add(ref c, 1);
        }
//@ b3GatherRecycleW@src/wide8.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector256<float> b3GatherRecycleW(ReadOnlySpan<B3RecycleLane> lanes, ReadOnlySpan<float> first)
        {
            ref float p = ref MemoryMarshal.GetReference(first);
            int stride = Unsafe.SizeOf<B3RecycleLane>() / sizeof(float);
            return b3SetW8(p, Unsafe.Add(ref p, stride), Unsafe.Add(ref p, 2 * stride), Unsafe.Add(ref p, 3 * stride), Unsafe.Add(ref p, 4 * stride), Unsafe.Add(ref p, 5 * stride), Unsafe.Add(ref p, 6 * stride), Unsafe.Add(ref p, 7 * stride));
        }
//@ extra B3ContactSolverWide8
        private const int B3_SIMD_WIDTH = 8;
//@ extra B3ConvexManifoldWide8
        private const int B3_SIMD_WIDTH = 8;
