// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    public struct B3ContactConstraintPointW8
    {
        public B3Vec3W8 anchorAs;
        public B3Vec3W8 anchorBs;
        public Vector256<float> baseSeparations;
        public Vector256<float> normalImpulses;
        public Vector256<float> totalNormalImpulses;
        public Vector256<float> normalMasses;
        public Vector256<float> leverArms;
        public Vector256<float> relativeVelocities;
        public Vector256<float> restitutionImpulses;
    }
}
