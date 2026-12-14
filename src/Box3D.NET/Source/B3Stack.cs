// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    /// <summary>
    /// This is a stack used for fast per step allocations. The C version hands out raw memory. Here the
    /// garbage collector owns the memory and arrays are reused by the next allocation at the same depth.
    /// </summary>
    public class B3Stack
    {
        public int capacity;
        public int allocation;
        public int maxAllocation;
        public readonly B3BufferCache buffers = new B3BufferCache();
    }
}
