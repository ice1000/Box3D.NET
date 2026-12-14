// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System;

namespace Box3D.NET
{
    /// <summary>
    /// Contact events are buffered in the world and are available
    /// as event arrays after the time step is complete.
    /// Note: these may become invalid if bodies and/or shapes are destroyed
    /// </summary>
    public struct B3ContactEvents
    {
        /// <summary>
        /// Array of begin touch events
        /// </summary>
        public B3ContactBeginTouchEvent[] beginEvents;

        /// <summary>
        /// Array of end touch events
        /// </summary>
        public B3ContactEndTouchEvent[] endEvents;

        /// <summary>
        /// Array of hit events
        /// </summary>
        public B3ContactHitEvent[] hitEvents;

        /// <summary>
        /// Number of begin touch events
        /// </summary>
        public int beginCount;

        /// <summary>
        /// Number of end touch events
        /// </summary>
        public int endCount;

        /// <summary>
        /// Number of hit events
        /// </summary>
        public int hitCount;
    }
}
