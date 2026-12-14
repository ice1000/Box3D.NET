// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// This is used to filter collision on shapes. It affects shape-vs-shape collision
    /// and shape-versus-query collision (such as b3World_CastRay).
    /// @ingroup shape
    /// </summary>
    public struct B3Filter
    {
        /// <summary>
        /// The collision category bits. Normally you would just set one bit. The category bits should
        /// represent your application object types. For example:
        /// @code{.cpp}
        /// enum MyCategories
        /// {
        ///    Static  = 0x00000001,
        ///    Dynamic = 0x00000002,
        ///    Debris  = 0x00000004,
        ///    Player  = 0x00000008,
        ///    // etc
        /// };
        /// @endcode
        /// </summary>
        public ulong categoryBits;

        /// <summary>
        /// The collision mask bits. This states the categories that this
        /// shape would accept for collision.
        /// For example, you may want your player to only collide with static objects
        /// and other players.
        /// @code{.c}
        /// maskBits = Static | Player;
        /// @endcode
        /// </summary>
        public ulong maskBits;

        /// <summary>
        /// Collision groups allow a certain group of objects to never collide (negative)
        /// or always collide (positive). A group index of zero has no effect. Non-zero group filtering
        /// always wins against the mask bits.
        /// For example, you may want ragdolls to collide with other ragdolls but you don't want
        /// ragdoll self-collision. In this case you would give each ragdoll a unique negative group
        /// index and apply that group index to all shapes on the ragdoll.
        /// </summary>
        public int groupIndex;
    }
}
