// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public struct WagonWheel
    {
        public float radius;
        public float halfWidth;
        public bool steered;
        public bool braked;

        /// <summary>
        /// Mount with the front gear straight
        /// </summary>
        public Vector3 baseMount;
        public B3JointId jointId;
        public B3BodyId groundId;

        /// <summary>
        /// The steer angle and brake the joint was last given, so an unchanged wheel records nothing
        /// </summary>
        public float jointSteer;
        public float jointBrake;
        public bool grounded;
        public B3Pos contactPoint;
        public Vector3 contactNormal;

        /// <summary>
        /// Hub distance below the mount, clamped to the travel
        /// </summary>
        public float suspensionLength;
        public float normalForce;
        public float lateralForce;
        public float rollingForce;
        public bool saturated;

        /// <summary>
        /// Rotation about the axle, for drawing only
        /// </summary>
        public float spinAngle;
        public float spinSpeed;
    }
}
