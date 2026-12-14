// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    public struct B3ContactManifoldW8
    {
        public B3Vec3W8 normal;
        public B3Vec3W8 tangent1;
        public B3Vec3W8 tangent2;

        /// <summary>
        /// Friction centers
        /// </summary>
        public B3Vec3W8 centerA;

        /// <summary>
        /// Friction centers
        /// </summary>
        public B3Vec3W8 centerB;
        public Vector256<float> twistMass;
        public Vector256<float> twistImpulse;
        public B3SymMatrix2W8 tangentMass;
        public B3Vec2W8 frictionImpulse;
        public B3Vec3W8 rollingImpulse;
        public Vector256<float> rollingMask;
        public Vector256<float> tangentVelocity1;
        public Vector256<float> tangentVelocity2;
        public int pointCount;
        public B3FixedArray4<B3ContactConstraintPointW8> points;
    }
}
