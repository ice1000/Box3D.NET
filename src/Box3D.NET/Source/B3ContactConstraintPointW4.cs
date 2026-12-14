// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    public struct B3ContactConstraintPointW4
    {
        public B3Vec3W4 anchorAs;
        public B3Vec3W4 anchorBs;
        public Vector128<float> baseSeparations;
        public Vector128<float> normalImpulses;
        public Vector128<float> totalNormalImpulses;
        public Vector128<float> normalMasses;
        public Vector128<float> leverArms;
        public Vector128<float> relativeVelocities;
        public Vector128<float> restitutionImpulses;
    }
}
