// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public enum B3ShapeFlags
    {
        b3_enableSensorEvents = 0x01,
        b3_enableContactEvents = 0x02,
        b3_enableCustomFiltering = 0x04,
        b3_enableHitEvents = 0x08,
        b3_enablePreSolveEvents = 0x10,

        /// <summary>
        /// 0x20 is free, it was the enlarged AABB flag before the broad-phase marked the tree
        /// </summary>
        b3_enableSpeculative = 0x40,
    }
}
