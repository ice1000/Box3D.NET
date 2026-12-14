// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET.Shared
{
    /// <summary>
    /// The ground of the benchmarks that use a mesh or a height field
    /// </summary>
    public struct BenchmarkMeshData
    {
        public B3MeshData meshData;
        public B3HeightFieldData heightField;
    }
}
