// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// An end touch event is generated when a shape stops overlapping a sensor shape.
    /// These include things like setting the transform, destroying a body or shape, or changing
    /// a filter. You will also get an end event if the sensor or visitor are destroyed.
    /// Therefore you should always confirm the shape id is valid using b3Shape_IsValid.
    /// </summary>
    public struct B3SensorEndTouchEvent
    {
        /// <summary>
        /// The id of the sensor shape
        /// @warning this shape may have been destroyed
        /// @see b3Shape_IsValid
        /// </summary>
        public B3ShapeId sensorShapeId;

        /// <summary>
        /// The id of the shape that stopped touching the sensor shape
        /// @warning this shape may have been destroyed
        /// @see b3Shape_IsValid
        /// </summary>
        public B3ShapeId visitorShapeId;
    }
}
