// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3MotorJoint
    {
        public Vector3 linearVelocity;
        public Vector3 angularVelocity;
        public float maxVelocityForce;
        public float maxVelocityTorque;
        public float linearHertz;
        public float linearDampingRatio;
        public float maxSpringForce;
        public float angularHertz;
        public float angularDampingRatio;
        public float maxSpringTorque;
        public Vector3 linearVelocityImpulse;
        public Vector3 angularVelocityImpulse;
        public Vector3 linearSpringImpulse;
        public Vector3 angularSpringImpulse;
        public B3Softness linearSpring;
        public B3Softness angularSpring;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 deltaCenter;
        public B3Matrix3 angularMass;
    }
}
