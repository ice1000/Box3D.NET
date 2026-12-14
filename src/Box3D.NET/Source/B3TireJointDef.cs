// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Tire joint definition. The axle is along the local z-axis in body B.
    /// @ingroup tire_joint
    /// </summary>
    public struct B3TireJointDef
    {
        /// <summary>
        /// Base joint definition.
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// The contact normal.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The wheel radius.
        /// </summary>
        public float radius;

        /// <summary>
        /// The wheel half width.
        /// </summary>
        public float halfWidth;

        /// <summary>
        /// The maximum suspension length.
        /// </summary>
        public float maxSuspensionLength;

        /// <summary>
        /// The rest length can be longer than the suspension length to preload the spring.
        /// </summary>
        public float restLength;

        /// <summary>
        /// The supension stiffness in Hertz.
        /// </summary>
        public float suspensionHertz;

        /// <summary>
        /// The suspension damping ratio during extension. 1 for critical damping.
        /// </summary>
        public float suspensionDampingRatio;

        /// <summary>
        /// The suspension damping ratio under compression.
        /// </summary>
        public float bumpDampingRatio;

        /// <summary>
        /// Used to clamp the suspension force.
        /// </summary>
        public float maxSuspensionForce;

        /// <summary>
        /// The bottom-out stiffness.
        /// </summary>
        public float bumpStopHertz;

        /// <summary>
        /// The bottom-out damping ratio.
        /// </summary>
        public float bumpStopDampingRatio;

        /// <summary>
        /// The lateral friction coeffiction.
        /// </summary>
        public float lateralFriction;

        /// <summary>
        /// The longitudinal friction coefficient.
        /// </summary>
        public float rollingFriction;

        /// <summary>
        /// The tire rolling resistance.
        /// </summary>
        public float rollingResistance;

        /// <summary>
        /// The current brake force.
        /// </summary>
        public float brakeForce;

        /// <summary>
        /// Used to offset the friction force vertically to reduce the chance of roll-over.
        /// </summary>
        public float tireForceHeight;

        /// <summary>
        /// The suspension impulse brought forward from the previous tire joint.
        /// </summary>
        public float suspensionImpulse;

        /// <summary>
        /// The bottom-out impulse brought forward from the previous tire joint.
        /// </summary>
        public float stopImpulse;

        /// <summary>
        /// The lateral friction impulse brought forward from the previous tire joint.
        /// </summary>
        public float lateralImpulse;

        /// <summary>
        /// The longitudinal friction impulse brought forward from the previous tire joint.
        /// </summary>
        public float rollingImpulse;
    }
}
