// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Base joint definition used by all joint types. The local frames are measured from the
    /// body's origin rather than the center of mass because:
    /// 1. You might not know where the center of mass will be.
    /// 2. If you add/remove shapes from a body and recompute the mass, the joints will be broken.
    /// @ingroup joint
    /// </summary>
    public struct B3JointDef
    {
        /// <summary>
        /// User data pointer
        /// </summary>
        public object userData;

        /// <summary>
        /// The first attached body
        /// </summary>
        public B3BodyId bodyIdA;

        /// <summary>
        /// The second attached body
        /// </summary>
        public B3BodyId bodyIdB;

        /// <summary>
        /// The first local joint frame
        /// </summary>
        public B3Transform localFrameA;

        /// <summary>
        /// The second local joint frame
        /// </summary>
        public B3Transform localFrameB;

        /// <summary>
        /// Force threshold for joint events
        /// </summary>
        public float forceThreshold;

        /// <summary>
        /// Torque threshold for joint events
        /// </summary>
        public float torqueThreshold;

        /// <summary>
        /// Constraint hertz (advanced feature)
        /// </summary>
        public float constraintHertz;

        /// <summary>
        /// Constraint damping ratio (advanced feature)
        /// </summary>
        public float constraintDampingRatio;

        /// <summary>
        /// Debug draw scale
        /// </summary>
        public float drawScale;

        /// <summary>
        /// Set this flag to true if the attached bodies should collide
        /// </summary>
        public bool collideConnected;

        /// <summary>
        /// Used internally to detect a valid definition. DO NOT SET.
        /// </summary>
        public int internalValue;
    }
}
