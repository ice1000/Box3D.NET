//@ b3GetHeightFieldCompressedHeights
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort[] b3GetHeightFieldCompressedHeights(B3HeightFieldData hf)
        {
            return hf.heights;
        }
//@ b3GetHeightFieldMaterialIndices
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetHeightFieldMaterialIndices(B3HeightFieldData hf)
        {
            return hf.materialIndices;
        }
//@ b3GetHeightFieldFlags
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] b3GetHeightFieldFlags(B3HeightFieldData hf)
        {
            return hf.flags;
        }
//@ b3DumpHeightData
        public static void b3DumpHeightData(in B3HeightFieldDef data, string fileName)
        {
            using StreamWriter file = new StreamWriter(fileName);
            CultureInfo c = CultureInfo.InvariantCulture;
            file.WriteLine(string.Create(c, $"{data.countX} {data.countZ}"));
            file.WriteLine(string.Create(c, $"{data.scale.X:F9} {data.scale.Y:F9} {data.scale.Z:F9}"));
            file.WriteLine(string.Create(c, $"{data.globalMinimumHeight:F9} {data.globalMaximumHeight:F9}"));
            file.WriteLine(data.clockwiseWinding ? "1" : "0");

            int heightCount = data.countX * data.countZ;
            for (int i = 0; i < heightCount; ++i)
            {
                file.WriteLine(data.heights[i].ToString("F9", c));
            }

            int materialCount = (data.countX - 1) * (data.countZ - 1);
            for (int i = 0; i < materialCount; ++i)
            {
                file.WriteLine(data.materialIndices[i].ToString(c));
            }
        }
//@ b3LoadHeightField
        public static B3HeightFieldData b3LoadHeightField(string fileName)
        {
            if (File.Exists(fileName) == false)
            {
                return null;
            }

            CultureInfo c = CultureInfo.InvariantCulture;
            string[] tokens = File.ReadAllText(fileName).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            try
            {
                int k = 0;
                B3HeightFieldDef data = default;
                data.countX = int.Parse(tokens[k++], c);
                data.countZ = int.Parse(tokens[k++], c);
                data.scale.X = float.Parse(tokens[k++], c);
                data.scale.Y = float.Parse(tokens[k++], c);
                data.scale.Z = float.Parse(tokens[k++], c);
                data.globalMinimumHeight = float.Parse(tokens[k++], c);
                data.globalMaximumHeight = float.Parse(tokens[k++], c);
                data.clockwiseWinding = int.Parse(tokens[k++], c) != 0;

                data.heights = new float[data.countX * data.countZ];
                for (int i = 0; i < data.heights.Length; ++i)
                {
                    data.heights[i] = float.Parse(tokens[k++], c);
                }

                data.materialIndices = new byte[(data.countX - 1) * (data.countZ - 1)];
                for (int i = 0; i < data.materialIndices.Length; ++i)
                {
                    data.materialIndices[i] = (byte)int.Parse(tokens[k++], c);
                }

                return b3CreateHeightField(data);
            }
            catch (Exception e) when (e is FormatException or IndexOutOfRangeException or OverflowException)
            {
                return null;
            }
        }
