// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3TireJoint
    {
        public Vector3 localNormal;
        public float radius;
        public float halfWidth;
        public float maxLength;
        public float restLength;
        public float hertz;
        public float dampingRatio;
        public float bumpDampingRatio;
        public float maxSuspensionForce;
        public float stopHertz;
        public float stopDampingRatio;
        public float lateralFriction;
        public float rollingFriction;
        public float rollingResistance;
        public float brakeForce;
        public float forceHeight;
        public float suspensionImpulse;
        public float stopImpulse;
        public float lateralImpulse;
        public float rollingImpulse;
        public int indexA;
        public int indexB;
        public Vector3 originA;
        public Vector3 mountB;
        public Vector3 axis;
        public Vector3 deltaCenter;
        public Vector3 normal;
        public Vector3 lateralAxis;
        public Vector3 rollingAxis;
        public Vector3 anchorA;
        public Vector3 anchorB;
        public Vector3 frictionAnchorB;
        public float normalMass;
        public float lateralMass;
        public float rollingMass;
        public float cosine;
        public float contactRadius;
        public B3Softness springSoftness;
        public B3Softness bumpSoftness;
        public B3Softness stopSoftness;
        public bool saturated;
    }
}
