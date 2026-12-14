// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// The contact data for two shapes. By convention the manifold normal points
    /// from shape A to shape B.
    /// @see b3Shape_GetContactData() and b3Body_GetContactData()
    /// </summary>
    public struct B3ContactData
    {
        /// <summary>
        /// The contact id. You may hold onto this to track a contact across time steps.
        /// This id may become orphaned. Use b3Contact_IsValid before using it for other functions.
        /// </summary>
        public B3ContactId contactId;

        /// <summary>
        /// The first shape id.
        /// </summary>
        public B3ShapeId shapeIdA;

        /// <summary>
        /// The second shape id.
        /// </summary>
        public B3ShapeId shapeIdB;

        /// <summary>
        /// The contact manifold. This points to internal data and may become invalid. Do not store
        /// this pointer.
        /// </summary>
        public B3Manifold[] manifolds;

        /// <summary>
        /// The number of contact manifolds. For mesh and height-field collision there can be multiple
        /// manifolds.
        /// </summary>
        public int manifoldCount;
    }
}
