// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System;

namespace Box3D.NET
{
    /// <summary>
    /// Body events are buffered in the world and are available
    /// as event arrays after the time step is complete.
    /// Note: this data becomes invalid if bodies are destroyed
    /// </summary>
    public struct B3BodyEvents
    {
        /// <summary>
        /// Array of move events
        /// </summary>
        public B3BodyMoveEvent[] moveEvents;

        /// <summary>
        /// Number of move events
        /// </summary>
        public int moveCount;
    }
}
