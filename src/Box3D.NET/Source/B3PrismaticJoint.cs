// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3PrismaticJoint
    {
        public Vector2 perpImpulse;
        public Vector3 angularImpulse;
        public float springImpulse;
        public float motorImpulse;
        public float lowerImpulse;
        public float upperImpulse;
        public float hertz;
        public float dampingRatio;
        public float maxMotorForce;
        public float motorSpeed;
        public float targetTranslation;
        public float lowerTranslation;
        public float upperTranslation;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 jointAxis;
        public Vector3 perpAxisY;
        public Vector3 perpAxisZ;
        public Vector3 deltaCenter;
        public float deltaAngle;
        public B3Matrix3 rotationMass;
        public B3Softness springSoftness;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
