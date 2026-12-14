// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    public static class B3BlockAllocators
    {
        public static B3BlockAllocator b3CreateBlockAllocator(int elementSize, int initialCount)
        {
            return new B3BlockAllocator { elementSize = elementSize };
        }

        public static void b3DestroyBlockAllocator(B3BlockAllocator allocator)
        {
            allocator.allocationCount = 0;
        }
    }
}
