// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3SeparationFunction
    {
        public B3Slice<B3ShapeProxy> proxyA;
        public B3Slice<B3ShapeProxy> proxyB;
        public B3Sweep sweepA;
        public B3Sweep sweepB;

        /// <summary>
        /// These are associated with different bodies depending on the separation function type.
        /// It could be two local vectors/points on the same body (for example, both on bodyA).
        /// </summary>
        public Vector3 witness1;
        public Vector3 witness2;
        public B3SeparationType type;
    }
}
