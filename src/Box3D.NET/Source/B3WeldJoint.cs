// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3WeldJoint
    {
        public float linearHertz;
        public float linearDampingRatio;
        public float angularHertz;
        public float angularDampingRatio;
        public B3Softness linearSpring;
        public B3Softness angularSpring;
        public Vector3 linearImpulse;
        public Vector3 angularImpulse;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 deltaCenter;
        public B3Matrix3 angularMass;
    }
}
