// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3RevoluteJoint
    {
        public Vector3 linearImpulse;
        public Vector2 perpImpulse;
        public float springImpulse;
        public float motorImpulse;
        public float lowerImpulse;
        public float upperImpulse;
        public float hertz;
        public float dampingRatio;
        public float maxSpringTorque;
        public float maxMotorTorque;
        public float motorSpeed;
        public float targetAngle;
        public float lowerAngle;
        public float upperAngle;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 rotationAxisZ;
        public Vector3 perpAxisX;
        public Vector3 perpAxisY;
        public Vector3 deltaCenter;
        public float deltaAngle;
        public float axialMass;
        public B3Softness springSoftness;
        public bool enableSpring;
        public bool enableMotor;
        public bool enableLimit;
    }
}
