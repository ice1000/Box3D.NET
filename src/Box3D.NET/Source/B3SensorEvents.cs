// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System;

namespace Box3D.NET
{
    /// <summary>
    /// Sensor events are buffered in the world and are available
    /// as begin/end overlap event arrays after the time step is complete.
    /// Note: these may become invalid if bodies and/or shapes are destroyed
    /// </summary>
    public struct B3SensorEvents
    {
        /// <summary>
        /// Array of sensor begin touch events
        /// </summary>
        public B3SensorBeginTouchEvent[] beginEvents;

        /// <summary>
        /// Array of sensor end touch events
        /// </summary>
        public B3SensorEndTouchEvent[] endEvents;

        /// <summary>
        /// The number of begin touch events
        /// </summary>
        public int beginCount;

        /// <summary>
        /// The number of end touch events
        /// </summary>
        public int endCount;
    }
}
