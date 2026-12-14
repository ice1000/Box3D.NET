// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Revolute joint definition. A point on body B is fixed to a point on body A.
    /// Allows relative rotation about the z-axis.
    /// @ingroup revolute_joint
    /// </summary>
    public struct B3RevoluteJointDef
    {
        /// <summary>
        /// Base joint definition.
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// The bodyB angle minus bodyA angle in the reference state (radians).
        /// This defines the zero angle for the joint limit.
        /// </summary>
        public float targetAngle;

        /// <summary>
        /// Enable a rotational spring on the revolute hinge axis.
        /// </summary>
        public bool enableSpring;

        /// <summary>
        /// The spring stiffness Hertz, cycles per second.
        /// </summary>
        public float hertz;

        /// <summary>
        /// The spring damping ratio, non-dimensional.
        /// </summary>
        public float dampingRatio;

        /// <summary>
        /// The maximum spring torque. Usually in newton-meters.
        /// </summary>
        public float maxSpringTorque;

        /// <summary>
        /// A flag to enable joint limits.
        /// </summary>
        public bool enableLimit;

        /// <summary>
        /// The lower angle for the joint limit in radians. Minimum of -0.99*pi radians.
        /// </summary>
        public float lowerAngle;

        /// <summary>
        /// The upper angle for the joint limit in radians. Maximum of 0.99*pi radians.
        /// </summary>
        public float upperAngle;

        /// <summary>
        /// A flag to enable the joint motor.
        /// </summary>
        public bool enableMotor;

        /// <summary>
        /// The maximum motor torque, typically in newton-meters.
        /// </summary>
        public float maxMotorTorque;

        /// <summary>
        /// The desired motor speed in radians per second.
        /// </summary>
        public float motorSpeed;
    }
}
