// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3Types
    {
        public static readonly B3SimplexCache b3_emptyDistanceCache = B3_ZERO_INIT;

        /// <summary>
        /// Pack an RGB color with a material preset for debug draw. The preset rides in
        /// the high byte where the color converters ignore it.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3MakeDebugColor(B3HexColor rgb, B3DebugMaterial material)
        {
            return ((uint)rgb & 0x00FFFFFFu) | ((uint)material << 24);
        }

        /// <summary>
        /// Helper to get a string for a task type.
        /// </summary>
        public static string b3GetTaskTypeName(B3TaskType type)
        {
            switch (type)
            {
                case B3TaskType.b3_taskPairs:
                    return "pairs";

                case B3TaskType.b3_taskCollide:
                    return "collide";

                case B3TaskType.b3_taskTreeRebuild:
                    return "tree";

                case B3TaskType.b3_taskIslandSplit:
                    return "split";

                case B3TaskType.b3_taskSolver:
                    return "solve";

                case B3TaskType.b3_taskFinalize:
                    return "finalize";

                case B3TaskType.b3_taskContinuous:
                    return "continuous";

                case B3TaskType.b3_taskSensors:
                    return "sensors";

                default:
                    return "";
            }
        }

        /// <summary>
        /// Use this to initialize your world definition
        /// @ingroup world
        /// </summary>
        public static B3WorldDef b3DefaultWorldDef()
        {
            float lengthUnits = b3GetLengthUnitsPerMeter();

            B3WorldDef def = default;
            def.gravity.X = 0.0f;
            def.gravity.Y = -10.0f;
            def.hitEventThreshold = 1.0f * lengthUnits;
            def.restitutionThreshold = 1.0f * lengthUnits;
            def.restitutionIterations = 2;
            def.enableRestitutionPropagation = false;
            def.contactSpeed = 3.0f * lengthUnits;
            def.contactHertz = 30.0f;
            def.contactDampingRatio = 10.0f;

            // 400 meters per second, faster than the speed of sound
            def.maximumLinearSpeed = 400.0f * lengthUnits;

            def.isotropicInertiaTolerance = 0.2f;

            def.enableSleep = true;
            def.enableContinuous = true;
            def.internalValue = B3_SECRET_COOKIE;
            return def;
        }

        /// <summary>
        /// Use this to initialize your body definition
        /// @ingroup body
        /// </summary>
        public static B3BodyDef b3DefaultBodyDef()
        {
            B3BodyDef def = default;
            def.type = B3BodyType.b3_staticBody;
            def.rotation = b3Quat_identity;
            def.sleepThreshold = 0.05f * b3GetLengthUnitsPerMeter();
            def.safetyFactor = 0.5f;
            def.gravityScale = 1.0f;
            def.enableSleep = true;
            def.isAwake = true;
            def.isEnabled = true;
            def.enableContactRecycling = true;
            def.internalValue = B3_SECRET_COOKIE;
            return def;
        }

        /// <summary>
        /// Use this to initialize your filter
        /// @ingroup shape
        /// </summary>
        public static B3Filter b3DefaultFilter()
        {
            B3Filter filter = new B3Filter { categoryBits = B3_DEFAULT_CATEGORY_BITS, maskBits = B3_DEFAULT_MASK_BITS };
            return filter;
        }

        /// <summary>
        /// Use this to initialize your query filter
        /// </summary>
        public static B3QueryFilter b3DefaultQueryFilter()
        {
            B3QueryFilter filter = new B3QueryFilter { categoryBits = B3_DEFAULT_CATEGORY_BITS, maskBits = B3_DEFAULT_MASK_BITS };
            return filter;
        }

        /// <summary>
        /// Use this to initialize your surface material
        /// @ingroup shape
        /// </summary>
        public static B3SurfaceMaterial b3DefaultSurfaceMaterial()
        {
            B3SurfaceMaterial surfaceMaterial = default;
            surfaceMaterial.friction = 0.6f;
            return surfaceMaterial;
        }

        /// <summary>
        /// Use this to initialize your shape definition
        /// @ingroup shape
        /// </summary>
        public static B3ShapeDef b3DefaultShapeDef()
        {
            float lengthUnits = b3GetLengthUnitsPerMeter();

            B3ShapeDef def = default;
            def.baseMaterial = b3DefaultSurfaceMaterial();
            // density of water
            def.density = 1000.0f / (lengthUnits * lengthUnits * lengthUnits);
            def.explosionScale = 1.0f;
            def.filter = b3DefaultFilter();
            def.updateBodyMass = true;
            def.invokeContactCreation = true;
            def.enableSpeculativeContact = true;
            def.internalValue = B3_SECRET_COOKIE;
            return def;
        }

        public static void b3EmptyDrawShape(object userShape, B3WorldTransform transform, B3HexColor color, object context)
        {
        }

        public static void b3EmptyDrawSegment(B3Pos p1, B3Pos p2, B3HexColor color, object context)
        {
        }

        public static void b3EmptyDrawTransform(B3WorldTransform transform, object context)
        {
        }

        public static void b3EmptyDrawPoint(B3Pos p, float size, B3HexColor color, object context)
        {
        }

        public static void b3EmptyDrawSphere(B3Pos p, float radius, B3HexColor color, float alpha, object context)
        {
        }

        public static void b3EmptyDrawCapsule(B3Pos p1, B3Pos p2, float radius, B3HexColor color, float alpha, object context)
        {
        }

        public static void b3EmptyDrawBounds(B3AABB aabb, B3HexColor color, object context)
        {
        }

        public static void b3EmptyDrawBox(Vector3 extents, B3WorldTransform transform, B3HexColor color, object context)
        {
        }

        public static void b3EmptyDrawString(B3Pos p, string s, B3HexColor color, object context)
        {
        }

        /// <summary>
        /// Create a debug draw struct with default values.
        /// </summary>
        public static B3DebugDraw b3DefaultDebugDraw()
        {
            B3DebugDraw draw = new B3DebugDraw();

            // These allow the user to skip some implementations and not hit null exceptions.
            draw.DrawShapeFcn = b3EmptyDrawShape;
            draw.DrawSegmentFcn = b3EmptyDrawSegment;
            draw.DrawTransformFcn = b3EmptyDrawTransform;
            draw.DrawPointFcn = b3EmptyDrawPoint;
            draw.DrawSphereFcn = b3EmptyDrawSphere;
            draw.DrawCapsuleFcn = b3EmptyDrawCapsule;
            draw.DrawBoundsFcn = b3EmptyDrawBounds;
            draw.DrawBoxFcn = b3EmptyDrawBox;
            draw.DrawStringFcn = b3EmptyDrawString;

            // Not too small, not too big.
            float h = 100.0f * b3GetLengthUnitsPerMeter();
            draw.drawingBounds = new B3AABB { lowerBound = new Vector3(-h, -h, -h), upperBound = new Vector3(h, h, h) };

            draw.jointScale = 1.0f;
            draw.forceScale = 0.001f;

            return draw;
        }
    }
}
