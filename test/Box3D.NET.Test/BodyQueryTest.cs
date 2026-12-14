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
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.GhostOracle;
using static Box3D.NET.Shared.Utils;
using static Box3D.NET.Test.BroadPhaseTest;
using static Box3D.NET.Test.DynamicTreeTest;
using static Box3D.NET.Test.MeshTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class BodyQueryTest
    {
        public static B3WorldId CreateQueryWorld(ref B3BodyId bodyId)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyId = b3CreateBody(worldId, bodyDef);
            return worldId;
        }

        public static B3WorldTransform IdentityAt(float x, float y, float z)
        {
            return new B3WorldTransform { p = new Vector3(x, y, z), q = b3Quat_identity };
        }

        [Test]
        public static void CastRayHitsSphere()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 1.0f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            // Body sphere at world (5,0,0), ray straight at it along +X.
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyCastResult result = b3Body_CastRay(bodyId, Vector3.Zero, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, bodyTransform);

            Assert.That(result.hit);
            Assert.That(b3Shape_IsValid(result.shapeId));
            Assert.That((result.fraction - 0.4f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(result.normal.Y, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(result.normal.Z, Is.InRange(-1e-5f, 1e-5f));

            Vector3 point = b3ToVec3(result.point);
            Assert.That((point.X - 4.0f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(point.Y, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(point.Z, Is.InRange(-1e-4f, 1e-4f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastRayMiss()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 1.0f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            // Ray runs parallel to the body, never reaching it.
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyCastResult result = b3Body_CastRay(bodyId, Vector3.Zero, new Vector3(0.0f, 10.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, bodyTransform);

            Assert.That(result.hit == false);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastRayClosestShape()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere nearSphere = new B3Sphere { center = Vector3.Zero, radius = 1.0f };
            B3Sphere farSphere = new B3Sphere { center = new Vector3(4.0f, 0.0f, 0.0f), radius = 1.0f };
            B3ShapeId nearId = b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref nearSphere));
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref farSphere));

            // Ray crosses both spheres; the loop must shrink maxFraction to the nearer hit.
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            B3BodyCastResult result = b3Body_CastRay(bodyId, new Vector3(-5.0f, 0.0f, 0.0f), new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, bodyTransform);

            Assert.That(result.hit);
            Assert.That(result.shapeId.index1 == nearId.index1);
            Assert.That(result.shapeId.generation == nearId.generation);
            Assert.That((result.fraction - 0.4f), Is.InRange(-1e-5f, 1e-5f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastRayRotatedBody()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            // Local center (0,2,0) rotated +90 deg about Z lands at world (-2,0,0).
            B3Sphere sphere = new B3Sphere { center = new Vector3(0.0f, 2.0f, 0.0f), radius = 0.5f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            B3WorldTransform bodyTransform = new B3WorldTransform { p = Vector3.Zero, q = b3MakeQuatFromAxisAngle(new Vector3(0.0f, 0.0f, 1.0f), 0.5f * B3_PI) };
            B3BodyCastResult result = b3Body_CastRay(bodyId, Vector3.Zero, new Vector3(-4.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, bodyTransform);

            Assert.That(result.hit);
            Assert.That((result.fraction - 0.375f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((result.normal.X - 1.0f), Is.InRange(-1e-5f, 1e-5f));

            Vector3 point = b3ToVec3(result.point);
            Assert.That((point.X + 1.5f), Is.InRange(-1e-4f, 1e-4f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastRayFarFromOrigin()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 1.0f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            // Same geometry as CastRayHitsSphere shifted far from the world origin. The relative framing
            // keeps the subtraction exact, so fraction and normal must be unchanged.
            B3Pos origin = new Vector3(1.0e6f, -2.0e6f, 5.0e5f);
            B3WorldTransform bodyTransform = new B3WorldTransform { p = b3OffsetPos(origin, new Vector3(5.0f, 0.0f, 0.0f)), q = b3Quat_identity };
            B3BodyCastResult result = b3Body_CastRay(bodyId, origin, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, bodyTransform);

            Assert.That(result.hit);
            Assert.That((result.fraction - 0.4f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(result.normal.Y, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(result.normal.Z, Is.InRange(-1e-5f, 1e-5f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastShapeHitsBox()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Sphere proxy of radius 0.5 cast along +X into a box whose front face is at world x = 4.
            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyCastResult result = b3Body_CastShape(bodyId, Vector3.Zero, proxy, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, false, bodyTransform);

            // Front face at world x = 4. The fraction carries a small shape-cast skin, the contact point
            // and normal do not.
            Assert.That(result.hit);
            Assert.That(b3Shape_IsValid(result.shapeId));
            Assert.That((result.fraction - 0.35f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-4f, 1e-4f));

            Vector3 hit = b3ToVec3(result.point);
            Assert.That((hit.X - 4.0f), Is.InRange(-1e-3f, 1e-3f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastShapeMiss()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyCastResult result = b3Body_CastShape(bodyId, Vector3.Zero, proxy, new Vector3(0.0f, 10.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, false, bodyTransform);

            Assert.That(result.hit == false);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastShapeRotatedBody()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            // Body sphere local center (0,2,0) rotated +90 deg about Z lands at world (-2,0,0).
            B3Sphere sphere = new B3Sphere { center = new Vector3(0.0f, 2.0f, 0.0f), radius = 1.0f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3WorldTransform bodyTransform = new B3WorldTransform { p = Vector3.Zero, q = b3MakeQuatFromAxisAngle(new Vector3(0.0f, 0.0f, 1.0f), 0.5f * B3_PI) };
            B3BodyCastResult result = b3Body_CastShape(bodyId, Vector3.Zero, proxy, new Vector3(-4.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, false, bodyTransform);

            Assert.That(result.hit);
            Assert.That((result.fraction - 0.125f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((result.normal.X - 1.0f), Is.InRange(-1e-4f, 1e-4f));

            Vector3 hit = b3ToVec3(result.point);
            Assert.That((hit.X + 1.0f), Is.InRange(-1e-3f, 1e-3f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void CastShapeFarFromOrigin()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3Pos origin = new Vector3(1.0e6f, -2.0e6f, 5.0e5f);
            B3WorldTransform bodyTransform = new B3WorldTransform { p = b3OffsetPos(origin, new Vector3(5.0f, 0.0f, 0.0f)), q = b3Quat_identity };
            B3BodyCastResult result = b3Body_CastShape(bodyId, origin, proxy, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), 1.0f, false, bodyTransform);

            Assert.That(result.hit);
            Assert.That((result.fraction - 0.35f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-4f, 1e-4f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void OverlapTrue()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Proxy sits at the box center.
            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            bool overlaps = b3Body_OverlapShape(bodyId, new Vector3(5.0f, 0.0f, 0.0f), proxy, b3DefaultQueryFilter(), bodyTransform);

            Assert.That(overlaps);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void OverlapFalse()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            bool overlaps = b3Body_OverlapShape(bodyId, new Vector3(20.0f, 0.0f, 0.0f), proxy, b3DefaultQueryFilter(), bodyTransform);

            Assert.That(overlaps == false);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void OverlapRespectsBodyTransform()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Fixed proxy and origin: only the supplied transform decides the overlap.
            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3Pos origin = Vector3.Zero;

            Assert.That(b3Body_OverlapShape(bodyId, origin, proxy, b3DefaultQueryFilter(), IdentityAt(0.0f, 0.0f, 0.0f)));
            Assert.That(b3Body_OverlapShape(bodyId, origin, proxy, b3DefaultQueryFilter(), IdentityAt(20.0f, 0.0f, 0.0f)) == false);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void OverlapFilter()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            Vector3 point = Vector3.Zero;
            B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.5f);
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);

            // Geometry overlaps, but a zero mask rejects every category.
            B3QueryFilter filter = b3DefaultQueryFilter();
            filter.maskBits = 0;
            bool overlaps = b3Body_OverlapShape(bodyId, Vector3.Zero, proxy, filter, bodyTransform);

            Assert.That(overlaps == false);

            b3DestroyWorld(worldId);
        }

        public static bool CountOverlapCallback(B3ShapeId shapeId, object context)
        {
            Unsafe.Unbox<int>(context) += 1;
            return true;
        }

        /// <summary>
        /// A baked compound keeps its tree and its child placements in the compound frame while the query
        /// proxy is in world space, so a compound on a turned body only answers correctly if the proxy is
        /// brought back into that frame first.
        /// </summary>
        [Test]
        public static void OverlapCompoundRotatedBody()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-3.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(3.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }];
            B3CompoundDef compoundDef = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData compound = b3CreateCompound(compoundDef);
            Assert.That(compound != null);

            B3Transform pose = new B3Transform
            {
                p = new Vector3(10.0f, 20.0f, 30.0f),
                q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI),
            };

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(pose.p.X, pose.p.Y, pose.p.Z);
            bodyDef.rotation = pose.q;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateBakedCompoundShape(bodyId, ref shapeDef, compound);

            B3QueryFilter filter = b3DefaultQueryFilter();

            // Sitting on the second child, which the body pose has swung onto the +Y side
            Vector3 onChild = b3TransformPoint(pose, new Vector3(3.0f, 0.0f, 0.0f));
            B3ShapeProxy hitProxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in onChild), 1, 0.1f);

            int hits = 0;
            object hitsBox = hits;
            b3World_OverlapShape(worldId, b3Pos_zero, hitProxy, filter, CountOverlapCallback, hitsBox);
            b3Unbox(hitsBox, out hits);
            Assert.That(hits == 1);

            B3WorldTransform bodyTransform = new B3WorldTransform { p = bodyDef.position, q = bodyDef.rotation };
            Assert.That(b3Body_OverlapShape(bodyId, b3Pos_zero, hitProxy, filter, bodyTransform));

            // The gap between the two children stays empty
            Vector3 inGap = b3TransformPoint(pose, Vector3.Zero);
            B3ShapeProxy gapProxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in inGap), 1, 0.25f);

            hits = 0;
            object hitsBox2 = hits;
            b3World_OverlapShape(worldId, b3Pos_zero, gapProxy, filter, CountOverlapCallback, hitsBox2);
            b3Unbox(hitsBox2, out hits);
            Assert.That(hits == 0);
            Assert.That(b3Body_OverlapShape(bodyId, b3Pos_zero, gapProxy, filter, bodyTransform) == false);

            b3DestroyWorld(worldId);
            b3DestroyCompound(compound);
        }

        /// <summary>
        /// A box hull proxy built around a world target with a zero origin must hit the same shapes as the
        /// same box built at the local origin and queried with the target as origin. This is the origin
        /// relative equivalence the world query promises, and the pattern users reach for when they bake a
        /// query box with b3MakeTransformedBoxHull.
        /// </summary>
        [Test]
        public static void OverlapHullProxyEquivalence()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(10.0f, 0.0f, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            b3World_Step(worldId, 1.0f / 60.0f, 1);

            B3QueryFilter filter = b3DefaultQueryFilter();

            // Overlapping target: a 10 wide query box centered on the body.
            {
                Vector3 offset = new Vector3(10.0f, 0.0f, 0.0f);

                B3BoxHull baked = b3MakeTransformedBoxHull(5.0f, 5.0f, 5.0f, new B3Transform { p = offset, q = b3Quat_identity });
                B3ShapeProxy bakedProxy = new B3ShapeProxy(baked.boxPoints, baked.@base.vertexCount, 0.0f);
                int bakedHits = 0;
                object bakedHitsBox = bakedHits;
                b3World_OverlapShape(worldId, b3Pos_zero, bakedProxy, filter, CountOverlapCallback, bakedHitsBox);
                b3Unbox(bakedHitsBox, out bakedHits);

                B3Pos origin = b3OffsetPos(b3Pos_zero, offset);
                B3BoxHull local = b3MakeBoxHull(5.0f, 5.0f, 5.0f);
                B3ShapeProxy localProxy = new B3ShapeProxy(local.boxPoints, local.@base.vertexCount, 0.0f);
                int localHits = 0;
                object localHitsBox = localHits;
                b3World_OverlapShape(worldId, origin, localProxy, filter, CountOverlapCallback, localHitsBox);
                b3Unbox(localHitsBox, out localHits);

                Assert.That(bakedHits == 1);
                Assert.That(localHits == bakedHits);
            }

            // Clearing target: same box far from the body, both formulations agree on the miss.
            {
                Vector3 offset = new Vector3(100.0f, 0.0f, 0.0f);

                B3BoxHull baked = b3MakeTransformedBoxHull(5.0f, 5.0f, 5.0f, new B3Transform { p = offset, q = b3Quat_identity });
                B3ShapeProxy bakedProxy = new B3ShapeProxy(baked.boxPoints, baked.@base.vertexCount, 0.0f);
                int bakedHits = 0;
                object bakedHitsBox2 = bakedHits;
                b3World_OverlapShape(worldId, b3Pos_zero, bakedProxy, filter, CountOverlapCallback, bakedHitsBox2);
                b3Unbox(bakedHitsBox2, out bakedHits);

                B3Pos origin = b3OffsetPos(b3Pos_zero, offset);
                B3BoxHull local = b3MakeBoxHull(5.0f, 5.0f, 5.0f);
                B3ShapeProxy localProxy = new B3ShapeProxy(local.boxPoints, local.@base.vertexCount, 0.0f);
                int localHits = 0;
                object localHitsBox2 = localHits;
                b3World_OverlapShape(worldId, origin, localProxy, filter, CountOverlapCallback, localHitsBox2);
                b3Unbox(localHitsBox2, out localHits);

                Assert.That(bakedHits == 0);
                Assert.That(localHits == bakedHits);
            }

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// A quarter turn baked into the query hull must reach the overlap test. A long thin bar hits a body
        /// off the origin when aligned along X and clears it once rotated to lie along Z.
        /// </summary>
        [Test]
        public static void OverlapHullProxyRotation()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(3.0f, 0.0f, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            b3World_Step(worldId, 1.0f / 60.0f, 1);

            B3QueryFilter filter = b3DefaultQueryFilter();

            // Bar long in local X, centered at the origin, reaches the body at x = 3.
            B3BoxHull aligned = b3MakeTransformedBoxHull(4.0f, 0.3f, 0.3f, b3Transform_identity);
            B3ShapeProxy alignedProxy = new B3ShapeProxy(aligned.boxPoints, aligned.@base.vertexCount, 0.0f);
            int alignedHits = 0;
            object alignedHitsBox = alignedHits;
            b3World_OverlapShape(worldId, b3Pos_zero, alignedProxy, filter, CountOverlapCallback, alignedHitsBox);
            b3Unbox(alignedHitsBox, out alignedHits);
            Assert.That(alignedHits == 1);

            // Rotated a quarter turn about Y the long axis points along Z, so the bar no longer reaches x = 3.
            B3Quat q = b3MakeQuatFromAxisAngle(new Vector3(0.0f, 1.0f, 0.0f), 0.5f * B3_PI);
            B3BoxHull turned = b3MakeTransformedBoxHull(4.0f, 0.3f, 0.3f, new B3Transform { p = b3Vec3_zero, q = q });
            B3ShapeProxy turnedProxy = new B3ShapeProxy(turned.boxPoints, turned.@base.vertexCount, 0.0f);
            int turnedHits = 0;
            object turnedHitsBox = turnedHits;
            b3World_OverlapShape(worldId, b3Pos_zero, turnedProxy, filter, CountOverlapCallback, turnedHitsBox);
            b3Unbox(turnedHitsBox, out turnedHits);
            Assert.That(turnedHits == 0);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverTouchesBox()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Mover core runs above the +Y face; its 0.2 radius reaches 0.1 into it.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.3f, 0.6f, 0.0f),
                center2 = new Vector3(0.3f, 0.6f, 0.0f),
                radius = 0.2f,
            };
            B3FixedArray4<B3BodyPlaneResult> planes = default;
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            int count = b3Body_CollideMover(bodyId, planes, 4, Vector3.Zero, mover, b3DefaultQueryFilter(), bodyTransform);

            Assert.That(count == 1);
            Assert.That(b3Shape_IsValid(planes[0].shapeId));
            Assert.That(b3IsNormalized(planes[0].result.plane.normal));
            Assert.That(planes[0].result.plane.normal.Y > 0.99f);
            Assert.That((planes[0].result.plane.offset - 0.1f), Is.InRange(-1e-4f, 1e-4f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverSeparated()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.3f, 5.0f, 0.0f),
                center2 = new Vector3(0.3f, 5.0f, 0.0f),
                radius = 0.2f,
            };
            B3FixedArray4<B3BodyPlaneResult> planes = default;
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            int count = b3Body_CollideMover(bodyId, planes, 4, Vector3.Zero, mover, b3DefaultQueryFilter(), bodyTransform);

            Assert.That(count == 0);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverRotatedBody()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Rotating +90 deg about X turns the local +Y face toward world +Z. The mover sits above the
            // world +Z face, so the returned normal must come back rotated into world space.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.3f, 0.0f, 0.6f),
                center2 = new Vector3(0.3f, 0.0f, 0.6f),
                radius = 0.2f,
            };
            B3FixedArray4<B3BodyPlaneResult> planes = default;
            B3WorldTransform bodyTransform = new B3WorldTransform { p = Vector3.Zero, q = b3MakeQuatFromAxisAngle(new Vector3(1.0f, 0.0f, 0.0f), 0.5f * B3_PI) };
            int count = b3Body_CollideMover(bodyId, planes, 4, Vector3.Zero, mover, b3DefaultQueryFilter(), bodyTransform);

            Assert.That(count == 1);
            Assert.That(b3IsNormalized(planes[0].result.plane.normal));
            Assert.That(planes[0].result.plane.normal.Z > 0.99f);
            Assert.That((planes[0].result.plane.offset - 0.1f), Is.InRange(-1e-4f, 1e-4f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverCapacity()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            // Two spheres each touch a mover that runs between them along X at y = 0.
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere left = new B3Sphere { center = new Vector3(-0.4f, 0.6f, 0.0f), radius = 0.5f };
            B3Sphere right = new B3Sphere { center = new Vector3(0.4f, 0.6f, 0.0f), radius = 0.5f };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref left));
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref right));

            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.2f,
            };
            B3FixedArray4<B3BodyPlaneResult> planes = default;
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);

            // Capacity caps the result and prevents writing past the buffer.
            int capped = b3Body_CollideMover(bodyId, planes, 1, Vector3.Zero, mover, b3DefaultQueryFilter(), bodyTransform);
            Assert.That(capped == 1);

            int full = b3Body_CollideMover(bodyId, planes, 4, Vector3.Zero, mover, b3DefaultQueryFilter(), bodyTransform);
            Assert.That(full == 2);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The mover capsule is expressed in the query frame, so a core segment starting at the origin
        /// stands the character on the query point. Targets sit on the sweep line at y = 0.
        /// </summary>
        public static B3Capsule MakeStandingMover()
        {
            return new B3Capsule { center1 = Vector3.Zero, center2 = new Vector3(0.0f, 1.0f, 0.0f), radius = 0.25f };
        }

        [Test]
        public static void MoverTOIHitsBox()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId shapeId = b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Face at x = 4.5, mover radius 0.25, so 4.25 of the 10 unit sweep is free.
            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, mover, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            Assert.That((result.fraction - 0.425f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That(b3IsNormalized(result.normal));
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-3f, 1e-3f));

            // The result carries a shape id, so the hit shape must come back identified.
            Assert.That(b3Shape_IsValid(result.shapeId));
            Assert.That(result.shapeId.index1 == shapeId.index1);
            Assert.That(result.shapeId.generation == shapeId.generation);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverTOISeparated()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Sweeping along +Y holds the X gap at 4.25 for the whole interval.
            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, mover, new Vector3(0.0f, 10.0f, 0.0f), b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            Assert.That((result.fraction - 1.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That(b3Shape_IsValid(result.shapeId) == false);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverTOIOverlapped()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Mover starts buried in the box, so there is no free interval to search.
            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, mover, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            // Overlap should be ignored.
            Assert.That((result.fraction - 1.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That(result.shapeId.index1 == 0);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Two shapes on the sweep line must resolve to the nearer one whatever order the shape list
        /// hands them to the loop. Shapes are pushed on the head of the list, so the two bodies below
        /// walk their shapes in opposite orders.
        /// </summary>
        [Test]
        public static void MoverTOIClosestShape()
        {
            B3BodyId nearFirstId = default;
            B3WorldId worldId = CreateQueryWorld(ref nearFirstId);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId nearLastId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere nearSphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 0.5f };
            B3Sphere farSphere = new B3Sphere { center = new Vector3(9.0f, 0.0f, 0.0f), radius = 0.5f };

            B3ShapeId nearFirstHit = b3CreateSphereShape(nearFirstId, shapeDef, new Span<B3Sphere>(ref nearSphere));
            b3CreateSphereShape(nearFirstId, shapeDef, new Span<B3Sphere>(ref farSphere));

            b3CreateSphereShape(nearLastId, shapeDef, new Span<B3Sphere>(ref farSphere));
            B3ShapeId nearLastHit = b3CreateSphereShape(nearLastId, shapeDef, new Span<B3Sphere>(ref nearSphere));

            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            Vector3 translation = new Vector3(10.0f, 0.0f, 0.0f);

            B3BodyTOIResult nearFirst = b3Body_TimeOfImpactMover(nearFirstId, b3Pos_zero, mover, translation, b3DefaultQueryFilter(), bodyTransform, bodyTransform);
            B3BodyTOIResult nearLast = b3Body_TimeOfImpactMover(nearLastId, b3Pos_zero, mover, translation, b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            Assert.That((nearFirst.fraction - 0.425f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That(nearFirst.shapeId.index1 == nearFirstHit.index1);

            Assert.That((nearLast.fraction - nearFirst.fraction), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(nearLast.shapeId.index1 == nearLastHit.index1);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// A shape the sweep clears must not erase a hit found earlier in the list. The off path sphere
        /// is created first so the list hands it over last.
        /// </summary>
        [Test]
        public static void MoverTOIKeepsHitAfterMiss()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere offPath = new B3Sphere { center = new Vector3(5.0f, 0.0f, 20.0f), radius = 0.5f };
            B3Sphere onPath = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 0.5f };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref offPath));
            B3ShapeId onPathId = b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref onPath));

            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, mover, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            Assert.That((result.fraction - 0.425f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That(result.shapeId.index1 == onPathId.index1);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The mover capsule points live in the query frame, so sliding both the mover and the body by
        /// the same offset must not move the impact.
        /// </summary>
        [Test]
        public static void MoverTOIMoverOffset()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            Vector3 translation = new Vector3(10.0f, 0.0f, 0.0f);
            B3QueryFilter filter = b3DefaultQueryFilter();

            B3Capsule atOrigin = MakeStandingMover();
            B3WorldTransform transformA = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyTOIResult resultA = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, atOrigin, translation, filter, transformA, transformA);

            B3Capsule offset = new B3Capsule
            {
                center1 = new Vector3(2.0f, 0.0f, 0.0f),
                center2 = new Vector3(2.0f, 1.0f, 0.0f),
                radius = 0.25f,
            };
            B3WorldTransform transformB = IdentityAt(7.0f, 0.0f, 0.0f);
            B3BodyTOIResult resultB = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, offset, translation, filter, transformB, transformB);

            Assert.That((resultB.fraction - resultA.fraction), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((resultB.point.X - resultA.point.X - 2.0f), Is.InRange(-1e-3f, 1e-3f));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The body sweeps between the two supplied transforms. A bar spinning a quarter turn about Y
        /// reaches a mover that its start pose clears.
        /// </summary>
        [Test]
        public static void MoverTOIRotatingBody()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull bar = b3MakeBoxHull(2.0f, 0.25f, 0.25f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, bar.@base);

            // Query origin puts the mover at world (0,0,2.1), just inside the swept end of the bar.
            B3Pos origin = new Vector3(0.0f, 0.0f, 2.1f);
            B3Capsule mover = MakeStandingMover();
            B3WorldTransform transform1 = IdentityAt(0.0f, 0.0f, 0.0f);
            B3WorldTransform transform2 = new B3WorldTransform { p = Vector3.Zero, q = b3MakeQuatFromAxisAngle(new Vector3(0.0f, 1.0f, 0.0f), 0.5f * B3_PI) };

            B3BodyTOIResult spinning = b3Body_TimeOfImpactMover(bodyId, origin, mover, b3Vec3_zero, b3DefaultQueryFilter(), transform1, transform2);

            Assert.That(0.0f < spinning.fraction && spinning.fraction < 1.0f);

            // Holding the start pose leaves the bar along X and well clear.
            B3BodyTOIResult still = b3Body_TimeOfImpactMover(bodyId, origin, mover, b3Vec3_zero, b3DefaultQueryFilter(), transform1, transform1);

            Assert.That((still.fraction - 1.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That(still.shapeId.index1 == 0);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Everything is re-centered on the origin, so a huge origin must not shift the fraction and the
        /// hit point comes back in the origin frame.
        /// </summary>
        [Test]
        public static void MoverTOIFarFromOrigin()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            B3Pos origin = new Vector3(1.0e6f, -2.0e6f, 5.0e5f);
            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = new B3WorldTransform { p = b3OffsetPos(origin, new Vector3(5.0f, 0.0f, 0.0f)), q = b3Quat_identity };
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, origin, mover, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            Assert.That((result.fraction - 0.425f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(((result.point.X - origin.X) - 4.4f), Is.InRange(-0.5f, 0.5f));

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverTOIFilter()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Geometry is on the sweep line, but a zero mask rejects every category.
            B3Capsule mover = MakeStandingMover();
            B3QueryFilter filter = b3DefaultQueryFilter();
            filter.maskBits = 0;
            B3WorldTransform bodyTransform = IdentityAt(5.0f, 0.0f, 0.0f);
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, mover, new Vector3(10.0f, 0.0f, 0.0f), filter, bodyTransform, bodyTransform);

            Assert.That((result.fraction - 1.0f), Is.InRange(-1e-6f, 1e-6f));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// A shape the mover starts inside is skipped, but the sweep still runs against the other shapes
        /// on the body.
        /// </summary>
        [Test]
        public static void MoverTOIOverlapSkipsShape()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3ShapeDef shapeDef = b3DefaultShapeDef();

            B3BoxHull buried = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            b3CreateHullShape(bodyId, shapeDef, buried.@base);

            // Face at x = 4.5 like MoverTOIHitsBox
            B3BoxHull onPath = b3MakeOffsetBoxHull(0.5f, 0.5f, 0.5f, new Vector3(5.0f, 0.0f, 0.0f));
            B3ShapeId onPathId = b3CreateHullShape(bodyId, shapeDef, onPath.@base);

            B3Capsule mover = MakeStandingMover();
            B3WorldTransform bodyTransform = IdentityAt(0.0f, 0.0f, 0.0f);
            B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, b3Pos_zero, mover, new Vector3(10.0f, 0.0f, 0.0f), b3DefaultQueryFilter(), bodyTransform, bodyTransform);

            Assert.That((result.fraction - 0.425f), Is.InRange(-1e-2f, 1e-2f));
            Assert.That(result.shapeId.index1 == onPathId.index1);
            Assert.That((result.normal.X + 1.0f), Is.InRange(-1e-3f, 1e-3f));

            b3DestroyWorld(worldId);
        }

        public static float RandomFloat(ref uint seed, float lower, float upper)
        {
            uint x = seed;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            seed = x;
            float unit = (x >> 8) / 16777216.0f;
            return lower + (upper - lower) * unit;
        }

        public static Vector3 RandomVector(ref uint seed, float lower, float upper)
        {
            Vector3 v = default;
            v.X = RandomFloat(ref seed, lower, upper);
            v.Y = RandomFloat(ref seed, lower, upper);
            v.Z = RandomFloat(ref seed, lower, upper);
            return v;
        }

        public static Vector3 RandomDirection(ref uint seed)
        {
            for (; ; )
            {
                Vector3 v = RandomVector(ref seed, -1.0f, 1.0f);
                float length = b3Length(v);
                if (0.1f < length && length < 1.0f)
                {
                    return b3MulSV(1.0f / length, v);
                }
            }
        }

        /// <summary>
        /// The mover sweep follows the solver's continuous rule: any time of impact strictly inside the
        /// sweep counts, whatever the root finder reports. A capsule pivoting around a hull vertex can
        /// exhaust the iteration cap, and that must not read as a clean miss. Compare against the raw
        /// sweep built from the same inputs.
        /// </summary>
        [Test]
        public static void MoverTOIMatchesSweep()
        {
            B3BodyId bodyId = default;
            B3WorldId worldId = CreateQueryWorld(ref bodyId);

            B3BoxHull bar = b3MakeBoxHull(2.0f, 0.25f, 0.25f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId shapeId = b3CreateHullShape(bodyId, shapeDef, bar.@base);

            uint seed = 0x9E3779B9u;
            int hitCount = 0;
            for (int i = 0; i < 2000; ++i)
            {
                B3Capsule mover = default;
                mover.center1 = RandomVector(ref seed, -0.2f, 0.2f);
                mover.center2 = b3MulAdd(mover.center1, RandomFloat(ref seed, 0.05f, 1.5f), RandomDirection(ref seed));
                mover.radius = RandomFloat(ref seed, 0.05f, 0.5f);
                Span<Vector3> capsulePoints = [mover.center1, mover.center2];

                Vector3 o = RandomVector(ref seed, -3.5f, 3.5f);
                B3Pos origin = new Vector3(o.X, o.Y, o.Z);
                Vector3 translation = b3MulSV(RandomFloat(ref seed, 0.0f, 3.0f), RandomDirection(ref seed));

                B3WorldTransform transform1 = new B3WorldTransform
                {
                    p = b3Pos_zero,
                    q = b3MakeQuatFromAxisAngle(RandomDirection(ref seed), RandomFloat(ref seed, 0.0f, B3_PI)),
                };
                B3Quat spin = b3MakeQuatFromAxisAngle(RandomDirection(ref seed), RandomFloat(ref seed, 0.001f, B3_PI));
                Vector3 shift = RandomVector(ref seed, -1.0f, 1.0f);
                B3WorldTransform transform2 = new B3WorldTransform { p = new Vector3(shift.X, shift.Y, shift.Z), q = b3MulQuat(spin, transform1.q) };

                B3BodyTOIResult result = b3Body_TimeOfImpactMover(bodyId, origin, mover, translation, b3DefaultQueryFilter(), transform1, transform2);

                // Same sweep the body query builds. The static body keeps its center at the body origin.
                B3Transform xf1 = b3ToRelativeTransform(transform1, origin);
                B3Transform xf2 = b3ToRelativeTransform(transform2, origin);

                B3TOIInput input = default;
                input.proxyA = new B3ShapeProxy(b3GetHullPoints(bar.@base), bar.@base.vertexCount, 0.0f);
                input.proxyB = new B3ShapeProxy(capsulePoints, 2, mover.radius);
                input.sweepA.c1 = xf1.p;
                input.sweepA.c2 = xf2.p;
                input.sweepA.q1 = transform1.q;
                input.sweepA.q2 = transform2.q;
                input.sweepA.localCenter = b3Vec3_zero;
                input.sweepB.c1 = b3Vec3_zero;
                input.sweepB.c2 = translation;
                input.sweepB.q1 = b3Quat_identity;
                input.sweepB.q2 = b3Quat_identity;
                input.sweepB.localCenter = b3Vec3_zero;
                input.maxFraction = 1.0f;

                B3TOIOutput raw = b3TimeOfImpact(input);

                if (0.0f < raw.fraction && raw.fraction < 1.0f)
                {
                    Assert.That((result.fraction - raw.fraction), Is.InRange(-1e-6f, 1e-6f));
                    Assert.That(result.shapeId.index1 == shapeId.index1);
                    Assert.That(b3IsNormalized(result.normal));
                    Assert.That(b3Distance(b3SubPos(result.point, origin), raw.point), Is.InRange(-1e-4f, 1e-4f));
                    hitCount += 1;
                }
                else
                {
                    Assert.That((result.fraction - 1.0f), Is.InRange(-1e-6f, 1e-6f));
                    Assert.That(result.shapeId.index1 == 0);
                }
            }

            Assert.That(hitCount > 0);

            b3DestroyWorld(worldId);
        }
    }
}
