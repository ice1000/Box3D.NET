// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Collections.Generic;

namespace Box3D.NET
{
    /// <summary>
    /// Stores each name once. Names are referred to by hash.
    /// </summary>
    public class B3NameCache
    {
        public Dictionary<uint, string> map = new Dictionary<uint, string>();
    }
}
