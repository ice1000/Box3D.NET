// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// An end touch event is generated when two shapes stop touching.
    /// You will get an end event if you do anything that destroys contacts previous to the last
    /// world step. These include things like setting the transform, destroying a body
    /// or shape, or changing a filter or body type.
    /// </summary>
    public struct B3ContactEndTouchEvent
    {
        /// <summary>
        /// Id of the first shape
        /// @warning this shape may have been destroyed
        /// @see b3Shape_IsValid
        /// </summary>
        public B3ShapeId shapeIdA;

        /// <summary>
        /// Id of the first shape
        /// @warning this shape may have been destroyed
        /// @see b3Shape_IsValid
        /// </summary>
        public B3ShapeId shapeIdB;

        /// <summary>
        /// Id of the contact.
        /// @warning this contact may have been destroyed
        /// @see b3Contact_IsValid
        /// </summary>
        public B3ContactId contactId;
    }
}
