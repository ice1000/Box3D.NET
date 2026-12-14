// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System;

namespace Box3D.NET
{
    /// <summary>
    /// Joint events are buffered in the world and are available
    /// as event arrays after the time step is complete.
    /// Note: this data becomes invalid if joints are destroyed
    /// </summary>
    public struct B3JointEvents
    {
        /// <summary>
        /// Array of events
        /// </summary>
        public B3JointEvent[] jointEvents;

        /// <summary>
        /// Number of events
        /// </summary>
        public int count;
    }
}
