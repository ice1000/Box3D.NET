// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3WheelJoint
    {
        public Vector2 linearImpulse;
        public Vector2 angularImpulse;
        public float spinImpulse;
        public float maxSpinTorque;
        public float spinSpeed;
        public float suspensionSpringImpulse;
        public float lowerSuspensionImpulse;
        public float upperSuspensionImpulse;
        public float lowerSuspensionLimit;
        public float upperSuspensionLimit;
        public float suspensionHertz;
        public float suspensionDampingRatio;
        public float steeringSpringImpulse;
        public float lowerSteeringImpulse;
        public float upperSteeringImpulse;
        public float lowerSteeringLimit;
        public float upperSteeringLimit;
        public float targetSteeringAngle;
        public float maxSteeringTorque;
        public float steeringHertz;
        public float steeringDampingRatio;
        public int indexA;
        public int indexB;
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 deltaCenter;
        public float spinMass;
        public float suspensionMass;
        public float steeringMass;
        public B3Softness suspensionSoftness;
        public B3Softness steeringSoftness;
        public bool enableSpinMotor;
        public bool enableSuspensionSpring;
        public bool enableSuspensionLimit;
        public bool enableSteering;
        public bool enableSteeringLimit;
        public bool enableSteeringMotor;
    }
}
