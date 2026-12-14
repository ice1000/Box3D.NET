// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET.Test
{
    /// <summary>
    /// No context on mixing callbacks, so capture through a static
    /// </summary>
    public struct MaterialCapture
    {
        public int callCount;
        public bool sawChild0;
        public bool sawChild1;
        public float mixedFriction;
    }
}
