// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A motion lock joint is designed to restriction motion to a point, line, plane. It
    /// can also be used to simulate 2D planar motion. All restrictions are relative to the joint
    /// frame in body A.
    /// @ingroup motion_lock_joint
    /// </summary>
    public struct B3MotionLockJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// Lock movement along the x axis.
        /// </summary>
        public bool lockLinearX;

        /// <summary>
        /// Lock movement along the y axis.
        /// </summary>
        public bool lockLinearY;

        /// <summary>
        /// Lock movement along the z axis.
        /// </summary>
        public bool lockLinearZ;

        /// <summary>
        /// Only allow rotation about the frame A z-axis.
        /// </summary>
        public bool lockAngularXY;
    }
}
