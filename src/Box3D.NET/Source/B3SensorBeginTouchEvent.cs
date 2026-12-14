// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// A begin-touch event is generated when a shape starts to overlap a sensor shape.
    /// </summary>
    public struct B3SensorBeginTouchEvent
    {
        /// <summary>
        /// The id of the sensor shape
        /// </summary>
        public B3ShapeId sensorShapeId;

        /// <summary>
        /// The id of the shape that began touching the sensor shape
        /// </summary>
        public B3ShapeId visitorShapeId;
    }
}
