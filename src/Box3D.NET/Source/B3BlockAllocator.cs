// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    /// <summary>
    /// Counts the manifold arrays of one size. The garbage collector owns the memory.
    /// </summary>
    public class B3BlockAllocator
    {
        public int elementSize;
        public int allocationCount;
    }
}
