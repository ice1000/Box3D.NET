// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-FileCopyrightText: 2025 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    /// <summary>
    /// Array declaration that doesn't need the type T to be defined
    /// </summary>
    public struct B3Array<T>
    {
        public T[] data;
        public int count;
        public int capacity;
    }
}
