// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// Used to create a shape
    /// @ingroup shape
    /// </summary>
    public struct B3ShapeDef
    {
        /// <summary>
        /// Optional shape name for debugging
        /// </summary>
        public string name;

        /// <summary>
        /// Use this to store application specific shape data.
        /// </summary>
        public object userData;

        /// <summary>
        /// Surface material used on mesh shapes per triangle. Ignored for convex shapes. Ignored for
        /// compound shapes.
        /// </summary>
        public B3SurfaceMaterial[] materials;

        /// <summary>
        /// Surface material count.
        /// </summary>
        public int materialCount;

        /// <summary>
        /// The base surface material. Ignored for compound shapes.
        /// </summary>
        public B3SurfaceMaterial baseMaterial;

        /// <summary>
        /// The density, usually in kg/m^3.
        /// </summary>
        public float density;

        /// <summary>
        /// Explosion scale for b3World_Explode. non-dimensional
        /// </summary>
        public float explosionScale;

        /// <summary>
        /// Contact filtering data.
        /// </summary>
        public B3Filter filter;

        /// <summary>
        /// Enable custom filtering. Only one of the two shapes needs to enable custom filtering. See
        /// b3WorldDef.
        /// </summary>
        public bool enableCustomFiltering;

        /// <summary>
        /// A sensor shape generates overlap events but never generates a collision response.
        /// Sensors do not have continuous collision. Instead, use a ray or shape cast for those
        /// scenarios. Sensors still contribute to the body mass if they have non-zero density.
        /// @note Sensor events are disabled by default.
        /// @see enableSensorEvents
        /// </summary>
        public bool isSensor;

        /// <summary>
        /// Enable sensor events for this shape. This applies to sensors and non-sensors. False by
        /// default, even for sensors. Only convex shapes may act as sensor visitors.
        /// </summary>
        public bool enableSensorEvents;

        /// <summary>
        /// Enable contact events for this shape. Only applies to kinematic and dynamic bodies. Ignored
        /// for sensors. False by default.
        /// </summary>
        public bool enableContactEvents;

        /// <summary>
        /// Enable hit events for this shape. Only applies to kinematic and dynamic bodies. Ignored for
        /// sensors. False by default.
        /// </summary>
        public bool enableHitEvents;

        /// <summary>
        /// Enable pre-solve contact events for this shape. Only applies to dynamic bodies. These are
        /// expensive
        /// and must be carefully handled due to multithreading. Ignored for sensors.
        /// </summary>
        public bool enablePreSolveEvents;

        /// <summary>
        /// When shapes are created they will scan the environment for collision the next time step.
        /// This can significantly slow down static body creation when there are many static shapes.
        /// This is flag is ignored for dynamic and kinematic shapes which always invoke contact
        /// creation.
        /// </summary>
        public bool invokeContactCreation;

        /// <summary>
        /// Should the body update the mass properties when this shape is created. Default is true.
        /// Warning: if this is false, you MUST call b3Body_ApplyMassFromShapes or b3Body_SetMassData
        /// before simulating the world.
        /// </summary>
        public bool updateBodyMass;

        /// <summary>
        /// Enable speculative collision. Leave this true unless you care about reducing ghost collision
        /// more than continuous collision under rotation.
        /// Experimental: this can only disable speculative contact between hulls and triangles (meshes
        /// and height fields).
        /// </summary>
        public bool enableSpeculativeContact;

        /// <summary>
        /// Used internally to detect a valid definition. DO NOT SET.
        /// </summary>
        public int internalValue;
    }
}
