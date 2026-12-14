// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A motor joint is used to control the relative position and velocity between two bodies.
    /// @ingroup motor_joint
    /// </summary>
    public struct B3MotorJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// The desired linear velocity
        /// </summary>
        public Vector3 linearVelocity;

        /// <summary>
        /// The maximum motor force in newtons
        /// </summary>
        public float maxVelocityForce;

        /// <summary>
        /// The desired angular velocity
        /// </summary>
        public Vector3 angularVelocity;

        /// <summary>
        /// The maximum motor torque in newton-meters
        /// </summary>
        public float maxVelocityTorque;

        /// <summary>
        /// Linear spring hertz for position control
        /// </summary>
        public float linearHertz;

        /// <summary>
        /// Linear spring damping ratio
        /// </summary>
        public float linearDampingRatio;

        /// <summary>
        /// Maximum spring force in newtons
        /// </summary>
        public float maxSpringForce;

        /// <summary>
        /// Angular spring hertz for position control
        /// </summary>
        public float angularHertz;

        /// <summary>
        /// Angular spring damping ratio
        /// </summary>
        public float angularDampingRatio;

        /// <summary>
        /// Maximum spring torque in newton-meters
        /// </summary>
        public float maxSpringTorque;
    }
}
