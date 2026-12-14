// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3DistanceJoint
    {
        public float length;
        public float hertz;
        public float dampingRatio;
        public float lowerSpringForce;
        public float upperSpringForce;
        public float minLength;
        public float maxLength;
        public float maxMotorForce;
        public float motorSpeed;
        public float impulse;
        public float lowerImpulse;
        public float upperImpulse;
        public float motorImpulse;
        public int indexA;
        public int indexB;
        public Vector3 anchorA;
        public Vector3 anchorB;
        public Vector3 deltaCenter;
        public B3Softness distanceSoftness;
        public float axialMass;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
