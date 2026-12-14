// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    public struct B3ContactManifoldW4
    {
        public B3Vec3W4 normal;
        public B3Vec3W4 tangent1;
        public B3Vec3W4 tangent2;

        /// <summary>
        /// Friction centers
        /// </summary>
        public B3Vec3W4 centerA;

        /// <summary>
        /// Friction centers
        /// </summary>
        public B3Vec3W4 centerB;
        public Vector128<float> twistMass;
        public Vector128<float> twistImpulse;
        public B3SymMatrix2W4 tangentMass;
        public B3Vec2W4 frictionImpulse;
        public B3Vec3W4 rollingImpulse;
        public Vector128<float> rollingMask;
        public Vector128<float> tangentVelocity1;
        public Vector128<float> tangentVelocity2;
        public int pointCount;
        public B3FixedArray4<B3ContactConstraintPointW4> points;
    }
}
