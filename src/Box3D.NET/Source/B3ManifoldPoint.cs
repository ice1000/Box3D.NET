// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// A manifold point is a contact point belonging to a contact manifold.
    /// It holds details related to the geometry and dynamics of the contact points.
    /// Box3D uses speculative collision so some contact points may be separated.
    /// You may use the maxNormalImpulse to determine if there was an interaction during
    /// the time step.
    /// </summary>
    public struct B3ManifoldPoint
    {
        /// <summary>
        /// Location of the contact point relative to the bodyA center of mass in world space.
        /// </summary>
        public Vector3 anchorA;

        /// <summary>
        /// Location of the contact point relative to the bodyB center of mass in world space.
        /// </summary>
        public Vector3 anchorB;

        /// <summary>
        /// The separation of the contact point, negative if penetrating
        /// </summary>
        public float separation;

        /// <summary>
        /// The impulse along the manifold normal vector. Since Box3D uses sub-stepping, this is
        /// result from the final sub-step.
        /// </summary>
        public float normalImpulse;

        /// <summary>
        /// The total normal impulse applied across sub-stepping and restitution. This is important
        /// to identify speculative contact points that had an interaction in the time step.
        /// This includes the warm starting impulse, the sub-step delta impulse, and the restitution
        /// impulse.
        /// </summary>
        public float totalNormalImpulse;

        /// <summary>
        /// Relative normal velocity pre-solve. Negative when approaching. This is only
        /// computed if hit events are enabled.
        /// </summary>
        public float normalVelocity;

        /// <summary>
        /// Cached separation used for contact recycling
        /// </summary>
        public float baseSeparation;

        /// <summary>
        /// Local point for matching
        /// Uniquely identifies a contact point between two shapes
        /// </summary>
        public uint featureId;

        /// <summary>
        /// Triangle index if one of the shapes is a mesh or height field
        /// </summary>
        public int triangleIndex;

        /// <summary>
        /// Did this contact point exist in the previous step?
        /// </summary>
        public bool persisted;

        /// <summary>
        /// b3TriangleFeature
        /// </summary>
        public byte triangleFeature;

        /// <summary>
        /// b3MeshContactFlags
        /// </summary>
        public byte meshFlags;
    }
}
