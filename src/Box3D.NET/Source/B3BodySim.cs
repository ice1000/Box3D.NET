// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Body simulation data used for integration of position and velocity
    /// Transform data used for collision and solver preparation.
    /// </summary>
    public struct B3BodySim
    {
        /// <summary>
        /// transform for body origin, double translation in large world mode
        /// </summary>
        public B3WorldTransform transform;

        /// <summary>
        /// center of mass position in world space
        /// </summary>
        public B3Pos center;

        /// <summary>
        /// b3BodyFlags
        /// </summary>
        public uint flags;
        public float minExtent;
        public Vector3 maxExtent;

        /// <summary>
        /// previous rotation and COM for TOI
        /// </summary>
        public B3Quat rotation0;
        public B3Pos center0;

        /// <summary>
        /// location of center of mass relative to the body origin
        /// </summary>
        public Vector3 localCenter;
        public Vector3 force;
        public Vector3 torque;
        public float invMass;

        /// <summary>
        /// Local space inertia
        /// </summary>
        public B3Matrix3 inertia;

        /// <summary>
        /// Rotational inertia about the center of mass. The world space inverse inertia tensor
        /// must be updated whenever the body rotation is modified.
        /// </summary>
        public B3Matrix3 invInertiaLocal;
        public B3Matrix3 invInertiaWorld;
        public float linearDamping;
        public float angularDamping;
        public float gravityScale;

        /// <summary>
        /// Index of b3Body
        /// </summary>
        public int bodyId;
    }
}
