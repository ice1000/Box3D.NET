// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Spherical joint definition. A point on body B is fixed to a point on body A.
    /// Allows rotation about the shared point.
    /// @ingroup spherical_joint
    /// </summary>
    public struct B3SphericalJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// Enable a rotational spring that attempts to align the two joint frames. Avoid creating a conflict
        /// between the spring and the limits. A conflict can lead to undesirable rotation.
        /// </summary>
        public bool enableSpring;

        /// <summary>
        /// The spring stiffness Hertz, cycles per second. This may be clamped internally
        /// according to the time step to maintain stability. Non-negative number.
        /// </summary>
        public float hertz;

        /// <summary>
        /// The spring damping ratio, non-dimensional. Non-negative number.
        /// </summary>
        public float dampingRatio;

        /// <summary>
        /// Target spring rotation, joint frame B relative to joint frame A.
        /// </summary>
        public B3Quat targetRotation;

        /// <summary>
        /// A flag to enable the cone limit. The cone is centered on the frameA z-axis.
        /// </summary>
        public bool enableConeLimit;

        /// <summary>
        /// The angle for the cone limit in radians. Valid range is [0, pi]
        /// </summary>
        public float coneAngle;

        /// <summary>
        /// A flag to enable the twist limit. The twist is centered on the frameB z-axis.
        /// </summary>
        public bool enableTwistLimit;

        /// <summary>
        /// The angle for the lower twist limit in radians. Minimum of -0.99*pi radians.
        /// </summary>
        public float lowerTwistAngle;

        /// <summary>
        /// The angle for the upper twist limit in radians. Maximum of 0.99*pi radians.
        /// </summary>
        public float upperTwistAngle;

        /// <summary>
        /// A flag to enable the joint motor
        /// </summary>
        public bool enableMotor;

        /// <summary>
        /// The maximum motor torque, typically in newton-meters. Non-negative number.
        /// </summary>
        public float maxMotorTorque;

        /// <summary>
        /// The desired motor angular velocity in joint frame A in radians per second.
        /// </summary>
        public Vector3 motorVelocity;
    }
}
