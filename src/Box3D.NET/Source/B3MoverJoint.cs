// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3MoverJoint
    {
        public Vector3 linearVelocity;
        public float maxForce;
        public Vector3 axisX;
        public Vector3 axisZ;
        public Vector2 impulse;
        public int indexA;
        public int indexB;
        public float linearMass;
    }
}
