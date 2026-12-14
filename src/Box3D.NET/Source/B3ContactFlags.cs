// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public enum B3ContactFlags
    {
        /// <summary>
        /// Set when the solid shapes are touching.
        /// </summary>
        b3_contactTouchingFlag = 0x00000001,

        /// <summary>
        /// Contact has a hit event
        /// </summary>
        b3_contactHitEventFlag = 0x00000002,

        /// <summary>
        /// This contact wants contact events
        /// </summary>
        b3_contactEnableContactEvents = 0x00000004,

        /// <summary>
        /// This is contact is between a dynamic and static body
        /// </summary>
        b3_contactStaticFlag = 0x00000008,
        b3_contactRecycleFlag = 0x00000010,

        /// <summary>
        /// Set when the shapes are touching
        /// </summary>
        b3_simTouchingFlag = 0x00010000,

        /// <summary>
        /// This contact no longer has overlapping AABBs
        /// </summary>
        b3_simDisjoint = 0x00020000,

        /// <summary>
        /// This contact started touching
        /// </summary>
        b3_simStartedTouching = 0x00040000,

        /// <summary>
        /// This contact stopped touching
        /// </summary>
        b3_simStoppedTouching = 0x00080000,

        /// <summary>
        /// This contact has a hit event
        /// </summary>
        b3_simEnableHitEvent = 0x00100000,

        /// <summary>
        /// This contact wants pre-solve events
        /// </summary>
        b3_simEnablePreSolveEvents = 0x00200000,

        /// <summary>
        /// This is a mesh contact
        /// </summary>
        b3_simMeshContact = 0x00400000,

        /// <summary>
        /// Relative transform is cached for contact recycling
        /// </summary>
        b3_relativeTransformValid = 0x00800000,

        /// <summary>
        /// Enable speculative contact points
        /// </summary>
        b3_enableSpeculativePoints = 0x01000000,

        /// <summary>
        /// The narrow phase recycled this contact and deferred the manifold separation
        /// update to the contact solver prepare stage. Cleared by the prepare stage.
        /// </summary>
        b3_simRecycled = 0x02000000,

        /// <summary>
        /// The narrow phase recycled this contact in the previous step. Recycling tends to persist, so
        /// this is used to skip prefetching the manifold in the narrow phase. Only used as a hint.
        /// </summary>
        b3_simRecycleHint = 0x04000000,
    }
}
