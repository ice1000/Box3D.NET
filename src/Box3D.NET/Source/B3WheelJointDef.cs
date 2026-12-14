// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Wheel joint definition
    /// Body A is the chassis and body B is the wheel.
    /// The wheel rotates around the local z-axis in frame B.
    /// The wheel translates along the local x-axis in frame A.
    /// The wheel can optionally steer along the x-axis in frame A.
    /// @ingroup wheel_joint
    /// </summary>
    public struct B3WheelJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// Enable a linear spring along the local axis
        /// </summary>
        public bool enableSuspensionSpring;

        /// <summary>
        /// Spring stiffness in Hertz
        /// </summary>
        public float suspensionHertz;

        /// <summary>
        /// Spring damping ratio, non-dimensional
        /// </summary>
        public float suspensionDampingRatio;

        /// <summary>
        /// Enable/disable the joint linear limit
        /// </summary>
        public bool enableSuspensionLimit;

        /// <summary>
        /// The lower suspension translation limit
        /// </summary>
        public float lowerSuspensionLimit;

        /// <summary>
        /// The upper translation limit
        /// </summary>
        public float upperSuspensionLimit;

        /// <summary>
        /// Enable/disable the joint rotational motor
        /// </summary>
        public bool enableSpinMotor;

        /// <summary>
        /// The maximum motor torque, typically in newton-meters
        /// </summary>
        public float maxSpinTorque;

        /// <summary>
        /// The desired motor speed in radians per second
        /// </summary>
        public float spinSpeed;

        /// <summary>
        /// Enable steering, otherwise the steering is fixed forward
        /// </summary>
        public bool enableSteering;

        /// <summary>
        /// Steering stiffness in Hertz
        /// </summary>
        public float steeringHertz;

        /// <summary>
        /// Spring damping ratio, non-dimensional
        /// </summary>
        public float steeringDampingRatio;

        /// <summary>
        /// The target steering angle in radians
        /// </summary>
        public float targetSteeringAngle;

        /// <summary>
        /// The maximum steering torque in N*m
        /// </summary>
        public float maxSteeringTorque;

        /// <summary>
        /// Enable/disable the steering angular limit
        /// </summary>
        public bool enableSteeringLimit;

        /// <summary>
        /// The lower steering angle in radians
        /// </summary>
        public float lowerSteeringLimit;

        /// <summary>
        /// The upper steering angle in radians
        /// </summary>
        public float upperSteeringLimit;
    }
}
