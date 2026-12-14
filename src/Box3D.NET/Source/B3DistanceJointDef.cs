// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Distance joint definition.
    /// Connects a point on body A with a point on body B by a segment.
    /// Useful for ropes and springs.
    /// @ingroup distance_joint
    /// </summary>
    public struct B3DistanceJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// The rest length of this joint. Clamped to a stable minimum value.
        /// </summary>
        public float length;

        /// <summary>
        /// Enable the distance constraint to behave like a spring. If false
        /// then the distance joint will be rigid, overriding the limit and motor.
        /// </summary>
        public bool enableSpring;

        /// <summary>
        /// The lower spring force controls how much tension it can sustain
        /// </summary>
        public float lowerSpringForce;

        /// <summary>
        /// The upper spring force controls how much compression it can sustain
        /// </summary>
        public float upperSpringForce;

        /// <summary>
        /// The spring linear stiffness Hertz, cycles per second
        /// </summary>
        public float hertz;

        /// <summary>
        /// The spring linear damping ratio, non-dimensional
        /// </summary>
        public float dampingRatio;

        /// <summary>
        /// Enable/disable the joint limit
        /// </summary>
        public bool enableLimit;

        /// <summary>
        /// Minimum length. Clamped to a stable minimum value.
        /// </summary>
        public float minLength;

        /// <summary>
        /// Maximum length. Must be greater than or equal to the minimum length.
        /// </summary>
        public float maxLength;

        /// <summary>
        /// Enable/disable the joint motor
        /// </summary>
        public bool enableMotor;

        /// <summary>
        /// The maximum motor force, usually in newtons
        /// </summary>
        public float maxMotorForce;

        /// <summary>
        /// The desired motor speed, usually in meters per second
        /// </summary>
        public float motorSpeed;
    }
}
