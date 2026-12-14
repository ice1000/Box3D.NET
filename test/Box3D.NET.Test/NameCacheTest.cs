// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class NameCacheTest
    {
        /// <summary>
        /// Build a ground plus named dynamic boxes. Two share a name to exercise dedup and one is longer
        /// than the old inline buffer to exercise variable length. Ground is ordinal 0, boxes 1..N.
        /// </summary>
        public static string[] s_bodyNames = ["crate", "barrel", "crate", "a_very_long_body_name_that_exceeds_any_inline_name_buffer"];

        /// <summary>
        /// Each box also carries a named hull shape. Shapes could not hold a name at all before the cache
        /// (the old inline shape buffer had length 0), so this is a new path. Two shapes share a name for
        /// dedup, one shape shares a body's name to prove shape ids intern independently, and one is far
        /// longer than any inline buffer.
        /// </summary>
        public static string[] s_shapeNames = ["box_hull", "box_hull", "crate", "a_very_long_shape_name_that_never_fit_the_old_inline_buffer"];

        public static void BuildNamedScene(B3WorldId worldId)
        {
            b3World_SetGravity(worldId, new Vector3(0.0f, -10.0f, 0.0f));

            B3BodyDef groundDef = b3DefaultBodyDef();
            groundDef.type = B3BodyType.b3_staticBody;
            B3BodyId groundId = b3CreateBody(worldId, groundDef);
            B3BoxHull groundBox = b3MakeBoxHull(20.0f, 1.0f, 20.0f);
            B3ShapeDef groundShape = b3DefaultShapeDef();
            b3CreateHullShape(groundId, groundShape, groundBox.@base);

            B3ShapeDef boxShape = b3DefaultShapeDef();
            boxShape.density = 1.0f;
            for (int i = 0; i < (int)((ulong)IntPtr.Size / (ulong)IntPtr.Size); ++i)
            {
                B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(0.0f, 1.0f + 1.1f * i, 0.0f);
                bodyDef.name = s_bodyNames[i];
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                boxShape.name = s_shapeNames[i];
                b3CreateHullShape(bodyId, boxShape, box.@base);
            }
        }
    }
}
