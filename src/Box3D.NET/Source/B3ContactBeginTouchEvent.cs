// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// A begin-touch event is generated when two shapes begin touching.
    /// </summary>
    public struct B3ContactBeginTouchEvent
    {
        /// <summary>
        /// Id of the first shape
        /// </summary>
        public B3ShapeId shapeIdA;

        /// <summary>
        /// Id of the second shape
        /// </summary>
        public B3ShapeId shapeIdB;

        /// <summary>
        /// The transient contact id. This contact may be destroyed automatically when the world is
        /// modified or simulated. Use b3Contact_IsValid before using this id.
        /// </summary>
        public B3ContactId contactId;
    }
}
