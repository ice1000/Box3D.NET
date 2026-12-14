//@ g_treeData
        public static BenchmarkMeshData g_treeData;
//@ g_meshDropData
        public static BenchmarkMeshData g_meshDropData;
//@ GetNumberOfCores
        public static int GetNumberOfCores()
        {
            return System.Environment.ProcessorCount;
        }
//@ extra Stability
        private const int MESH_DROP_GRID_COUNT = 20;
