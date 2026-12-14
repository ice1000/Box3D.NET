// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// The pogo joint is used for the dynamic character mover. The pogo axis is along the frame B
    /// y-axis.
    /// @ingroup pogo_joint
    /// </summary>
    public struct B3PogoJointDef
    {
        /// <summary>
        /// Base joint definition
        /// </summary>
        public B3JointDef @base;

        /// <summary>
        /// Normal vector at the contact
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The spring stiffness Hertz, cycles per second
        /// </summary>
        public float hertz;

        /// <summary>
        /// The spring damping ratio, non-dimensional
        /// </summary>
        public float dampingRatio;

        /// <summary>
        /// Spring length.
        /// </summary>
        public float restLength;

        /// <summary>
        /// Maximum tension force. Controls how sticky the mover is to ground.
        /// </summary>
        public float maxTensionForce;

        /// <summary>
        /// Maximum compression force. How hard the pogo pushes the mover up from the ground.
        /// </summary>
        public float maxCompressionForce;

        /// <summary>
        /// The initial pogo internal impulse. The pogo is typically recreated every frame. This gives a
        /// way to move the internal state forward for smoother spring behavior.
        /// </summary>
        public float impulse;

        /// <summary>
        /// The initial pogo internal velocity. The pogo is typically recreated every frame. This gives
        /// a way to move the internal state forward for smoother spring behavior.
        /// </summary>
        public float velocity;
    }
}
