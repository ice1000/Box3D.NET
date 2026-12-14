// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Per lane data for recycled contacts. The narrow phase deferred the separation update to here.
    /// See b3UpdateRecycledManifolds. The math must match exactly for determinism.
    /// </summary>
    internal struct B3RecycleLane
    {
        public B3Matrix3 matrixA;
        public B3Matrix3 matrixB;
        public Vector3 dc;
    }
}
