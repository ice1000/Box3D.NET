// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3PogoJoint
    {
        public Vector3 normal;
        public float restLength;
        public float hertz;
        public float dampingRatio;
        public float maxTensionForce;
        public float maxCompressionForce;
        public float impulse;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 deltaCenter;
        public float linearMass;
        public float velocity;
    }
}
