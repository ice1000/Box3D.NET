// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3ManifoldConstraintPoint
    {
        public Vector3 rA;
        public Vector3 rB;
        public float baseSeparation;
        public float relativeVelocity;
        public float normalImpulse;
        public float totalNormalImpulse;
        public float restitutionImpulse;
        public float normalMass;
        public float leverArm;
    }
}
