//@ b3GetManifoldsW@src/wide4.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<B3ContactManifoldW4> b3GetManifoldsW(ref readonly B3ContactConstraintW4 c)
        {
            return c.manifolds.AsSpan();
        }
//@ b3GetConstraintW@src/wide4.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW4 b3GetConstraintW(B3WideConstraints @base, ReadOnlySpan<int> manifoldStarts, int index,
            int fixedManifoldCount)
        {
            return ref ((B3ContactConstraintW4[])@base.constraints)[@base.start + index];
        }
//@ b3NextConstraintW@src/wide4.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3ContactConstraintW4 b3NextConstraintW(ref B3ContactConstraintW4 c, int manifoldCount)
        {
            // The loops advance after the last constraint as well, so this may point to the end of the array.
            return ref Unsafe.Add(ref c, 1);
        }
//@ b3GatherRecycleW@src/wide4.c
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<float> b3GatherRecycleW(ReadOnlySpan<B3RecycleLane> lanes, ReadOnlySpan<float> first)
        {
            ref float p = ref MemoryMarshal.GetReference(first);
            int stride = Unsafe.SizeOf<B3RecycleLane>() / sizeof(float);
            return b3SetW4(p, Unsafe.Add(ref p, stride), Unsafe.Add(ref p, 2 * stride), Unsafe.Add(ref p, 3 * stride));
        }
//@ extra B3ContactSolverWide4
        private const int B3_SIMD_WIDTH = 4;
//@ extra B3ConvexManifoldWide4
        private const int B3_SIMD_WIDTH = 4;
