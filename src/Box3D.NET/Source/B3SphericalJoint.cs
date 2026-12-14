// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3SphericalJoint
    {
        public Vector3 linearImpulse;
        public Vector3 springImpulse;
        public Vector3 motorImpulse;
        public float lowerTwistImpulse;
        public float upperTwistImpulse;
        public float swingImpulse;
        public float hertz;
        public float dampingRatio;
        public float maxMotorTorque;
        public Vector3 motorVelocity;
        public float lowerTwistAngle;
        public float upperTwistAngle;
        public float coneAngle;
        public B3Quat targetRotation;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 deltaCenter;
        public Vector3 swingAxis;
        public Vector3 twistJacobian;
        public B3Matrix3 rotationMass;
        public float swingMass;
        public float twistMass;
        public B3Softness springSoftness;
        public bool enableSpring;
        public bool enableMotor;
        public bool enableConeLimit;
        public bool enableTwistLimit;
    }
}
