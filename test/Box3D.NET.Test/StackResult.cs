// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;

namespace Box3D.NET.Test
{
    public struct StackResult
    {
        /// <summary>
        /// Final body positions relative to the base, so origin and far runs are directly comparable
        /// </summary>
        public B3FixedArray6<Vector3> relativePositions;

        /// <summary>
        /// First step on which the top body fell asleep, or -1 if it never settled
        /// </summary>
        public int sleepStep;
    }
}
