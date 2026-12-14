// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public enum B3BodyFlags
    {
        b3_fixedRotation = 0x00000001,

        /// <summary>
        /// This flag is used for debug draw and contact recycling. Only lives on b3BodySim.
        /// </summary>
        b3_isFast = 0x00000002,

        /// <summary>
        /// This dynamic body does a final CCD pass against all body types, but not other bullets
        /// </summary>
        b3_isBullet = 0x00000004,

        /// <summary>
        /// This body was speed capped in the current time step
        /// </summary>
        b3_isSpeedCapped = 0x00000008,

        /// <summary>
        /// This body had a time of impact event in the current time step (body sim only)
        /// </summary>
        b3_hadTimeOfImpact = 0x00000010,

        /// <summary>
        /// This body has no limit on angular velocity
        /// </summary>
        b3_allowFastRotation = 0x00000020,

        /// <summary>
        /// This bullet body needs to have its AABB increased. Needed because bullets don't follow
        /// the standard broad-phase update.
        /// </summary>
        b3_enlargeBulletBounds = 0x00000040,

        /// <summary>
        /// This body is dynamic so the solver should write to it.
        /// This prevents writing to kinematic bodies that causes a multithreaded sharing
        /// cache coherence problem even when the values are not changing.
        /// Used for b3BodyState flags.
        /// </summary>
        b3_dynamicFlag = 0x00000080,
        b3_enableSleep = 0x00000100,
        b3_enableContactRecycling = 0x00000200,

        /// <summary>
        /// The user deferred mass computation via the updateBodyMass shape option and mass
        /// data still hasn't been set.
        /// </summary>
        b3_dirtyMass = 0x00000400,
        b3_enableGyroscopicTorque = 0x00000800,

        /// <summary>
        /// These flags are transient per time step. These may be different across b3Body, b3BodySim, and b3BodyState.
        /// </summary>
        b3_bodyTransientFlags = (int)b3_isSpeedCapped | (int)b3_hadTimeOfImpact,
    }
}
