//@ materialCapture
        public static MaterialCapture materialCapture;
//@ extra MeshTest
        /// <summary>
        /// The C test points into the middle of an array of structures. Here the same bytes are copied, starting at the first position.
        /// </summary>
        public static Vector3[] FatPositions(ReadOnlySpan<FatVertex> fat)
        {
            ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(fat).Slice(sizeof(float));
            Vector3[] positions = new Vector3[2 * fat.Length];
            bytes.CopyTo(MemoryMarshal.AsBytes(positions.AsSpan()));
            return positions;
        }
