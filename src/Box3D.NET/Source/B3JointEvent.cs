// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Joint events report joints that are awake and have a force and/or torque exceeding the threshold
    /// The observed forces and torques are not returned for efficiency reasons.
    /// </summary>
    public struct B3JointEvent
    {
        /// <summary>
        /// The joint id
        /// </summary>
        public B3JointId jointId;

        /// <summary>
        /// The user data from the joint for convenience
        /// </summary>
        public object userData;
    }
}
