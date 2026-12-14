// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A mover joint is used to move a dynamic character mover through velocity commands. Force is only
    /// applied in the xz plane of joint frame B. Does not affect rotation.
    /// @ingroup mover_joint
    /// </summary>
    public struct B3MoverJointDef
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
        /// The maximum motor force in newtons.
        /// </summary>
        public float maxForce;
    }
}
