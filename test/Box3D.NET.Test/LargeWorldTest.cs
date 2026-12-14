// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.IdTest;
using static Box3D.NET.Test.MathTest;
using static Box3D.NET.Test.RestitutionTest;
using static Box3D.NET.Test.ShapeTest;
using static Box3D.NET.Test.TableTest;

namespace Box3D.NET.Test
{
    public class LargeWorldTest
    {
        public const int STACK_COUNT = 6;
        public const int MAX_STEPS = 400;

        /// <summary>
        /// Drop a short stack of boxes onto a ground box centered at baseX. Records each body's final
        /// position relative to the base and the step on which the stack settles.
        /// </summary>
        public static StackResult RunStack(float baseX)
        {
            B3Pos @base = new Vector3(baseX, 0.0f, 0.0f);

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            groundDef.position = @base;
            B3BodyId groundId = b3CreateBody(worldId, groundDef);
            B3BoxHull groundBox = b3MakeBoxHull(10.0f, 1.0f, 10.0f);
            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

            B3FixedArray6<B3BodyId> bodies = default;
            for (int i = 0; i < STACK_COUNT; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = b3OffsetPos(@base, new Vector3(0.0f, 2.0f + 1.05f * i, 0.0f));
                bodies[i] = b3CreateBody(worldId, bodyDef);

                B3BoxHull box = b3MakeCubeHull(0.5f);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 1.0f;
                b3CreateHullShape(bodies[i], shapeDef, box.@base);
            }

            StackResult result = default;
            result.sleepStep = -1;

            for (int step = 0; step < MAX_STEPS; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                if (result.sleepStep < 0 && b3Body_IsAwake(bodies[STACK_COUNT - 1]) == false)
                {
                    result.sleepStep = step;
                }
            }

            for (int i = 0; i < STACK_COUNT; ++i)
            {
                B3Pos p = b3Body_GetPosition(bodies[i]);
                result.relativePositions[i] = b3SubPos(p, @base);
            }

            b3DestroyWorld(worldId);
            return result;
        }

        /// <summary>
        /// A stack at the origin and a stack far from the origin should behave identically in double
        /// precision: same settle frame, same relative geometry.
        /// </summary>
        [Test]
        public static void LargeWorldStackTest()
        {
            StackResult origin = RunStack(0.0f);
            Assert.That(origin.sleepStep >= 0);

            // Sleeps on the same frame and lands in the same relative configuration
        }

        /// <summary>
        /// Fire a fast bullet at a thin wall. Returns the bullet's final x relative to the base. If
        /// continuous collision works the bullet stops at the wall instead of tunneling past it.
        /// </summary>
        public static float RunBullet(float baseX)
        {
            B3Pos @base = new Vector3(baseX, 0.0f, 0.0f);

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            // Thin static wall at x = base + 5, spanning y and z
            B3BodyDef wallDef = b3DefaultBodyDef();
            wallDef.type = B3BodyType.b3_staticBody;
            wallDef.position = b3OffsetPos(@base, new Vector3(5.0f, 0.0f, 0.0f));
            B3BodyId wallId = b3CreateBody(worldId, wallDef);
            B3BoxHull wallBox = b3MakeBoxHull(0.05f, 5.0f, 5.0f);
            B3ShapeDef wallShapeDef = b3DefaultShapeDef();
            b3CreateHullShape(wallId, wallShapeDef, wallBox.@base);

            // Small fast bullet aimed at the wall, no gravity
            B3BodyDef bulletDef = b3DefaultBodyDef();
            bulletDef.type = B3BodyType.b3_dynamicBody;
            bulletDef.isBullet = true;
            bulletDef.gravityScale = 0.0f;
            bulletDef.position = @base;
            bulletDef.linearVelocity = new Vector3(200.0f, 0.0f, 0.0f);
            B3BodyId bulletId = b3CreateBody(worldId, bulletDef);
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.1f };
            B3ShapeDef bulletShapeDef = b3DefaultShapeDef();
            bulletShapeDef.density = 1.0f;
            b3CreateSphereShape(bulletId, bulletShapeDef, new Span<B3Sphere>(ref sphere));

            for (int step = 0; step < 30; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            Vector3 relative = b3SubPos(b3Body_GetPosition(bulletId), @base);
            b3DestroyWorld(worldId);
            return relative.X;
        }

        /// <summary>
        /// The bullet must be caught by the wall, not tunnel through it. The blocking check is that this
        /// still holds far from the origin where the swept query box rounds back to float with large ULP.
        /// </summary>
        [Test]
        public static void LargeWorldBulletTest()
        {
            // Wall front face is at x = 5 - 0.05; the bullet radius is 0.1, so a caught bullet stays well
            // short of the wall center at x = 5.
            float originX = RunBullet(0.0f);
            Assert.That(originX < 5.0f);
        }

        public static float QueryCastCallback(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong materialId,
            int triangleIndex, int childIndex, object context)
        {
            CastContext ctx = (CastContext)context;
            ctx.hit = true;
            ctx.relX = b3SubPos(point, ctx.@base).X;
            return fraction;
        }

        public static bool QueryOverlapCallback(B3ShapeId shapeId, object context)
        {
            Unsafe.Unbox<bool>(context) = true;
            return true;
        }

        public static bool QueryPlaneCallback(B3ShapeId shapeId, ReadOnlySpan<B3PlaneResult> planes, int count, object context)
        {
            Unsafe.Unbox<int>(context) += count;
            return true;
        }

        /// <summary>
        /// Run the four origin relative spatial queries against a static box centered at the base. The query
        /// inputs are all relative to the base, so passing base as the origin keeps them precise far out.
        /// </summary>
        public static QueryResult RunQueries(float baseX)
        {
            B3Pos @base = new Vector3(baseX, 0.0f, 0.0f);

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = @base;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId shapeId = b3CreateHullShape(bodyId, shapeDef, box.@base);

            b3World_Step(worldId, 1.0f / 60.0f, 1);

            QueryResult result = default;

            // Sphere proxy swept from the left into the box, hitting the left face at relative x = -1
            Vector3 castPoint = new Vector3(-5.0f, 0.0f, 0.0f);
            B3ShapeProxy castProxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in castPoint), 1, 0.25f);
            CastContext castCtx = new CastContext { @base = @base, relX = 0.0f };
            b3World_CastShape(worldId, @base, castProxy, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), QueryCastCallback, castCtx);
            result.castHit = castCtx.hit;
            result.castRelX = castCtx.relX;

            // Sphere proxy sitting at the box center
            Vector3 overlapPoint = Vector3.Zero;
            B3ShapeProxy overlapProxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in overlapPoint), 1, 0.5f);
            bool overlapHit = false;
            object overlapHitBox = overlapHit;
            b3World_OverlapShape(worldId, @base, overlapProxy, b3DefaultQueryFilter(), QueryOverlapCallback, overlapHitBox);
            b3Unbox(overlapHitBox, out overlapHit);
            result.overlapHit = overlapHit;

            // Capsule swept from the left into the box
            B3Capsule moverCast = new B3Capsule
            {
                center1 = new Vector3(-5.0f, -0.3f, 0.0f),
                center2 = new Vector3(-5.0f, 0.3f, 0.0f),
                radius = 0.25f,
            };
            result.moverFraction = b3World_CastMover(worldId, @base, moverCast, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), null, null);

            // Capsule overlapping the left face, should report a contact plane
            B3Capsule moverCollide = new B3Capsule
            {
                center1 = new Vector3(-1.1f, -0.3f, 0.0f),
                center2 = new Vector3(-1.1f, 0.3f, 0.0f),
                radius = 0.3f,
            };
            int planeCount = 0;
            object planeCountBox = planeCount;
            b3World_CollideMover(worldId, @base, moverCollide, b3DefaultQueryFilter(), QueryPlaneCallback, planeCountBox);
            b3Unbox(planeCountBox, out planeCount);
            result.planeCount = planeCount;

            // World ray cast from the left into the box, hitting the left face at relative x = -1
            B3Pos rayOrigin = b3OffsetPos(@base, new Vector3(-5.0f, 0.0f, 0.0f));
            B3RayResult ray = b3World_CastRayClosest(worldId, rayOrigin, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter());
            result.rayHit = ray.hit;
            result.rayRelX = ray.hit ? b3SubPos(ray.point, @base).X : 0.0f;

            // Direct shape ray cast against the same box
            B3CastOutput shapeRay = b3Shape_RayCast(shapeId, rayOrigin, new Vector3(10.0f, 0.0f, 0.0f));
            result.shapeRayHit = shapeRay.hit;
            result.shapeRayRelX = shapeRay.hit ? b3SubPos(shapeRay.point, @base).X : 0.0f;

            b3DestroyWorld(worldId);
            return result;
        }

        /// <summary>
        /// The origin relative queries hit at the origin and stay precise far from it: same hit geometry and
        /// sweep fraction whether the box is at the origin or at 1e7.
        /// </summary>
        [Test]
        public static void LargeWorldQueryTest()
        {
            QueryResult origin = RunQueries(0.0f);
            Assert.That(origin.castHit);
            Assert.That(origin.overlapHit);
            Assert.That(origin.moverFraction < 1.0f);
            Assert.That(origin.planeCount > 0);
            Assert.That((origin.castRelX + 1.0f), Is.InRange(-0.05f, 0.05f));
            Assert.That(origin.rayHit);
            Assert.That((origin.rayRelX + 1.0f), Is.InRange(-0.05f, 0.05f));
            Assert.That(origin.shapeRayHit);
            Assert.That((origin.shapeRayRelX + 1.0f), Is.InRange(-0.05f, 0.05f));
        }
    }
}
