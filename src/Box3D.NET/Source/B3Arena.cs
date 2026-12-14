// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    /// <summary>
    /// Per worker bump allocator. The memory is owned by the garbage collector, see B3ArenaAllocators.
    /// </summary>
    public class B3Arena
    {
        public int capacity;
        public int index;
        public B3BufferCache buffers = new B3BufferCache();

        /// <summary>
        /// C passes the arena by value, so everything a function allocates is released when it returns.
        /// The copy continues at the same depth and shares the arrays.
        /// </summary>
        public B3Arena Clone()
        {
            return new B3Arena { capacity = capacity, index = index, buffers = buffers };
        }
    }
}
