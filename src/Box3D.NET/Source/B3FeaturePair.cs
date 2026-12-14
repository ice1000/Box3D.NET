// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Contact points are always the result of two edges intersecting.
    /// It can be two edges of the same shape, which is just a shape vertex.
    /// Or a contact point can be the result of two edges crossing from different shapes.
    /// This is designed to support hull versus hull, but it is adapted to work
    /// with all shape types. The feature pair is used to identify contact points
    /// for temporal coherence and warm starting.
    /// </summary>
    public struct B3FeaturePair
    {
        /// <summary>
        /// Incoming type (either edge on shape A or shape B)
        /// </summary>
        public byte owner1;

        /// <summary>
        /// Incoming edge index (into associated shape array)
        /// </summary>
        public byte index1;

        /// <summary>
        /// Outgoing type (either edge on shape A or shape B)
        /// </summary>
        public byte owner2;

        /// <summary>
        /// Outgoing edge index (into associated shape array)
        /// </summary>
        public byte index2;
    }
}
