// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// This struct is passed to b3World_Draw to draw a debug view of the simulation world.
    /// Callbacks receive world coordinates. In large world mode the translation is double precision so
    /// it stays accurate far from the origin. Shift into your own camera frame inside the callbacks.
    /// </summary>
    public class B3DebugDraw
    {
        /// <summary>
        /// Draws a user shape. The userShape pointer is owned by the application and is known to Box3D
        /// as an opaque pointer returned from b3CreateDebugShapeCallback. When this is called the drawn
        /// shape has passed a culling test against drawingBounds below.
        /// </summary>
        public b3DrawShapeFcn DrawShapeFcn;

        /// <summary>
        /// Draw a line segment.
        /// </summary>
        public b3DrawSegmentFcn DrawSegmentFcn;

        /// <summary>
        /// Draw a transform. Choose your own length scale.
        /// </summary>
        public b3DrawTransformFcn DrawTransformFcn;

        /// <summary>
        /// Draw a point.
        /// </summary>
        public b3DrawPointFcn DrawPointFcn;

        /// <summary>
        /// Draw a sphere.
        /// </summary>
        public b3DrawSphereFcn DrawSphereFcn;

        /// <summary>
        /// Draw a capsule.
        /// </summary>
        public b3DrawCapsuleFcn DrawCapsuleFcn;

        /// <summary>
        /// Draw a bounding box.
        /// </summary>
        public b3DrawBoundsFcn DrawBoundsFcn;

        /// <summary>
        /// Draw an oriented box.
        /// </summary>
        public b3DrawBoxFcn DrawBoxFcn;

        /// <summary>
        /// Draw a string in world space
        /// </summary>
        public b3DrawStringFcn DrawStringFcn;

        /// <summary>
        /// World bounds to use for debug draw
        /// </summary>
        public B3AABB drawingBounds;

        /// <summary>
        /// Scale to use when drawing forces
        /// </summary>
        public float forceScale;

        /// <summary>
        /// Global scaling for joint drawing
        /// </summary>
        public float jointScale;

        /// <summary>
        /// Option to draw shapes
        /// </summary>
        public bool drawShapes;

        /// <summary>
        /// Option to draw joints
        /// </summary>
        public bool drawJoints;

        /// <summary>
        /// Option to draw additional information for joints
        /// </summary>
        public bool drawJointExtras;

        /// <summary>
        /// Option to draw the bounding boxes for shapes
        /// </summary>
        public bool drawBounds;

        /// <summary>
        /// Option to draw the mass and center of mass of dynamic bodies
        /// </summary>
        public bool drawMass;

        /// <summary>
        /// Option to draw the sleep information for dynamic and kinematic bodies
        /// </summary>
        public bool drawSleep;

        /// <summary>
        /// Option to draw body names
        /// </summary>
        public bool drawBodyNames;

        /// <summary>
        /// Option to draw contact points
        /// </summary>
        public bool drawContacts;

        /// <summary>
        /// Draw contact anchor A or B
        /// </summary>
        public bool drawAnchorA;

        /// <summary>
        /// Option to visualize the graph coloring used for contacts and joints
        /// </summary>
        public bool drawGraphColors;

        /// <summary>
        /// Option to draw contact features
        /// </summary>
        public bool drawContactFeatures;

        /// <summary>
        /// Option to draw contact normals
        /// </summary>
        public bool drawContactNormals;

        /// <summary>
        /// Option to draw contact normal forces
        /// </summary>
        public bool drawContactForces;

        /// <summary>
        /// Option to draw islands as bounding boxes
        /// </summary>
        public bool drawIslands;

        /// <summary>
        /// User context that is passed as an argument to drawing callback functions
        /// </summary>
        public object context;
    }
}
