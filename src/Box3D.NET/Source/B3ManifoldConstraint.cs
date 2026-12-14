// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3ManifoldConstraint
    {
        public B3FixedArray4<B3ManifoldConstraintPoint> points;
        public int pointCount;
        public Vector3 normal;
        public Vector3 tangent1;
        public Vector3 tangent2;

        /// <summary>
        /// Friction centers
        /// </summary>
        public Vector3 centerA;

        /// <summary>
        /// Friction centers
        /// </summary>
        public Vector3 centerB;
        public float twistMass;
        public float twistImpulse;
        public B3Matrix2 tangentMass;
        public Vector2 frictionImpulse;
        public Vector3 rollingImpulse;
        public float tangentVelocity1;
        public float tangentVelocity2;
    }
}
