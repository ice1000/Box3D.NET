// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Capsules;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Movers;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Spheres;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.CompoundTest;
using static Box3D.NET.Test.HeightFieldTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class MoverTest
    {
        [Test]
        public static void ParallelPlanes()
        {
            B3FixedArray3<B3CollisionPlane> planes = default;
            planes[0].plane.normal = new Vector3(0.0f, 0.0f, 1.0f);
            planes[0].plane.offset = 0.5f;
            planes[0].pushLimit = float.MaxValue;
            planes[1].plane.normal = new Vector3(0.0f, 0.0f, 1.0f);
            planes[1].plane.offset = 1.0f;
            planes[1].pushLimit = float.MaxValue;
            // planes[2].plane.normal = b3Normalize((b3Vec3){ 0.2f, 0.0f, 0.9f });
            // planes[2].plane.offset = 0.25f;
            // planes[2].pushLimit = FLT_MAX;

            Vector3 target = Vector3.Zero;
            B3PlaneSolverResult result = b3SolvePlanes(target, planes, 2);

            Assert.That(result.iterationCount == 2);
            Assert.That((result.delta.Z - 1.0f), Is.InRange(-0.0055f, 0.0055f));
        }

        [Test]
        public static void GamePlanes()
        {
            // This scenario takes many iterations because the target is deep into the plane.
            B3FixedArray3<B3CollisionPlane> planes = default;
            planes[0].plane.normal = new Vector3(0.0f, -0.23941046f, 0.970918416f);
            planes[0].plane.offset = 0.390724182f;
            planes[0].pushLimit = float.MaxValue;
            planes[1].plane.normal = new Vector3(0.0f, 0.0f, 1.0f);
            planes[1].plane.offset = 1.49998093f;
            planes[1].pushLimit = float.MaxValue;

            Vector3 target = new Vector3(-2.5390625f, 0.0f, -73.6880798f);

            planes[0].plane.offset -= b3Dot(planes[0].plane.normal, target);
            planes[1].plane.offset -= b3Dot(planes[1].plane.normal, target);
            target = b3Vec3_zero;

            B3PlaneSolverResult result = b3SolvePlanes(target, planes, 2);

            Assert.That(result.iterationCount == 20);
        }

        /// <summary>
        /// Mover-collide overlap handling
        /// b3CollideMoverAndSphere / Capsule / Hull must never emit a plane with a
        /// degenerate (zero) normal, even when the mover deeply penetrates the shape.
        /// On deep overlap the GJK path returns a {0,0,0} normal; these tests guard the
        /// fix that replaces it with an analytic (sphere/capsule) or dropped (hull) result.
        /// </summary>
        [Test]
        public static void MoverSphereSeparated()
        {
            B3Sphere shape = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(4.0f, 3.0f, 0.0f),
                center2 = new Vector3(6.0f, 3.0f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndSphere(ref result, shape, mover);
            Assert.That(count == 0);
        }

        [Test]
        public static void MoverSphereTouching()
        {
            B3Sphere shape = new B3Sphere { center = Vector3.Zero, radius = 0.5f };

            // Mover core segment runs along X at y = 0.6, leaving it 0.1 inside the
            // 0.7 combined radius.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.6f, 0.0f),
                center2 = new Vector3(1.0f, 0.6f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndSphere(ref result, shape, mover);
            Assert.That(count == 1);
            Assert.That(b3IsNormalized(result.plane.normal));

            // Push-out points from the sphere straight up toward the mover.
            Assert.That(result.plane.normal.Y > 0.99f);
            Assert.That((result.plane.offset - 0.1f), Is.InRange(-1e-5f, 1e-5f));
        }

        [Test]
        public static void MoverSphereDeepOverlap()
        {
            B3Sphere shape = new B3Sphere { center = Vector3.Zero, radius = 0.5f };

            // Mover axis runs straight through the sphere center: the bug case where
            // GJK reports a zero normal.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndSphere(ref result, shape, mover);
            Assert.That(count == 1);

            // The normal must still be a valid unit vector.
            Assert.That(b3IsNormalized(result.plane.normal));

            // The fallback axis is perpendicular to the mover axis (X).
            Assert.That(result.plane.normal.X, Is.InRange(-1e-5f, 1e-5f));

            // Deepest possible penetration: the full combined radius.
            Assert.That((result.plane.offset - 0.7f), Is.InRange(-1e-5f, 1e-5f));
        }

        [Test]
        public static void MoverCapsuleSeparated()
        {
            B3Capsule shape = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.3f,
            };
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 5.0f, 0.0f),
                center2 = new Vector3(1.0f, 5.0f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndCapsule(ref result, shape, mover);
            Assert.That(count == 0);
        }

        [Test]
        public static void MoverCapsuleTouching()
        {
            B3Capsule shape = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.3f,
            };

            // Parallel mover 0.4 above, leaving it 0.1 inside the 0.5 combined radius.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.4f, 0.0f),
                center2 = new Vector3(1.0f, 0.4f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndCapsule(ref result, shape, mover);
            Assert.That(count == 1);
            Assert.That(b3IsNormalized(result.plane.normal));
            Assert.That(result.plane.normal.Y > 0.99f);
            Assert.That((result.plane.offset - 0.1f), Is.InRange(-1e-5f, 1e-5f));
        }

        [Test]
        public static void MoverCapsuleDeepOverlap()
        {
            // Shape capsule along X, mover capsule along Z; their core segments cross
            // exactly at the origin, so GJK reports a zero normal.
            B3Capsule shape = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.3f,
            };
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(0.0f, 0.0f, -1.0f),
                center2 = new Vector3(0.0f, 0.0f, 1.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndCapsule(ref result, shape, mover);
            Assert.That(count == 1);
            Assert.That(b3IsNormalized(result.plane.normal));

            // The separating axis of two crossing segments is perpendicular to both.
            Assert.That(result.plane.normal.X, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(result.plane.normal.Z, Is.InRange(-1e-5f, 1e-5f));
            Assert.That((result.plane.offset - 0.5f), Is.InRange(-1e-5f, 1e-5f));
        }

        [Test]
        public static void MoverCapsuleParallelOverlap()
        {
            // Mover core segment coincides with the shape core segment: the cross-product
            // axis degenerates, so a perpendicular of the mover axis is used instead.
            B3Capsule shape = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.3f,
            };
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                center2 = new Vector3(1.0f, 0.0f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndCapsule(ref result, shape, mover);
            Assert.That(count == 1);
            Assert.That(b3IsNormalized(result.plane.normal));

            // The fallback axis is perpendicular to the mover axis (X).
            Assert.That(result.plane.normal.X, Is.InRange(-1e-5f, 1e-5f));
            Assert.That((result.plane.offset - 0.5f), Is.InRange(-1e-5f, 1e-5f));
        }

        [Test]
        public static void MoverHullSeparated()
        {
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.3f, 5.0f, 0.0f),
                center2 = new Vector3(0.3f, 5.0f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndHull(ref result, box.@base, mover);
            Assert.That(count == 0);
        }

        [Test]
        public static void MoverHullTouching()
        {
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Mover core segment above the +Y face; the 0.2 radius reaches 0.1 into it.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.3f, 0.6f, 0.0f),
                center2 = new Vector3(0.3f, 0.6f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndHull(ref result, box.@base, mover);
            Assert.That(count == 1);
            Assert.That(b3IsNormalized(result.plane.normal));
            Assert.That(result.plane.normal.Y > 0.99f);
            Assert.That((result.plane.offset - 0.1f), Is.InRange(-1e-4f, 1e-4f));
        }

        [Test]
        public static void MoverHullDeepOverlap()
        {
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Mover core segment lies entirely inside the box, so GJK reports overlap.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.2f, 0.0f, 0.0f),
                center2 = new Vector3(0.2f, 0.0f, 0.0f),
                radius = 0.1f,
            };

            B3PlaneResult result = default;
            int count = b3CollideMoverAndHull(ref result, box.@base, mover);

            // The overlap guard drops the plane rather than emit a zero normal.
            // todo replace with SAT once b3CollideMoverAndHull resolves overlaps.
            Assert.That(count == 0);
        }

        /// <summary>
        /// Mover queries report which material a contact plane came from
        /// b3PlaneResult::materialIndex follows different paths per shape type. Meshes
        /// report the per triangle material index. Compounds remap the child result
        /// through the child material table. Convex shapes report index 0.
        /// </summary>
        public static B3SurfaceMaterial MakeMaterial(float friction, ulong userId)
        {
            B3SurfaceMaterial m = b3DefaultSurfaceMaterial();
            m.friction = friction;
            m.userMaterialId = userId;
            return m;
        }

        /// <summary>
        /// Two separated upward facing triangles on the y = 0 plane, one per material. The bake may
        /// reorder triangles but always keeps a triangle paired with its material index.
        /// </summary>
        public static B3MeshData MakeTwoMaterialMesh()
        {
            Vector3[] vertices = [new Vector3(-3.0f, 0.0f, -1.0f), new Vector3(-2.0f, 0.0f, 1.0f), new Vector3(-1.0f, 0.0f, -1.0f), new Vector3(1.0f, 0.0f, -1.0f), new Vector3(2.0f, 0.0f, 1.0f), new Vector3(3.0f, 0.0f, -1.0f)];
            int[] indices = [0, 1, 2, 3, 4, 5];
            byte[] materialIndices = [0, 1];

            B3MeshDef def = default;
            def.vertices = vertices;
            def.stride = (ulong)Unsafe.SizeOf<Vector3>();
            def.indices = indices;
            def.materialIndices = materialIndices;
            def.vertexCount = 6;
            def.triangleCount = 2;

            return b3CreateMesh(def, default, 0);
        }

        /// <summary>
        /// Flat 3x3 vertex field at y = 0, one cell material per entry. Caller destroys.
        /// </summary>
        public static B3HeightFieldData MakeFlatField(byte[] materials, bool clockwise)
        {
            float[] heights = new float[9];

            B3HeightFieldDef def = default;
            def.heights = heights;
            def.materialIndices = materials;
            def.scale = new Vector3(1.0f, 1.0f, 1.0f);
            def.countX = 3;
            def.countZ = 3;
            def.globalMinimumHeight = -1.0f;
            def.globalMaximumHeight = 1.0f;
            def.clockwiseWinding = clockwise;

            return b3CreateHeightField(def);
        }

        public static bool CapturePlaneFcn(B3ShapeId shapeId, ReadOnlySpan<B3PlaneResult> planes, int planeCount, object context)
        {
            PlaneCapture capture = (PlaneCapture)context;
            for (int i = 0; i < planeCount && capture.count < 16; ++i)
            {
                capture.planes[capture.count++] = planes[i];
            }
            return true;
        }

        [Test]
        public static void MoverWorldMeshMaterials()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3MeshData mesh = MakeTwoMaterialMesh();
            Assert.That(mesh != null);
            Assert.That(mesh.materialCount == 2);

            B3SurfaceMaterial[] materials = [MakeMaterial(0.2f, 1), MakeMaterial(0.8f, 2)];
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.materials = materials;
            shapeDef.materialCount = 2;
            b3CreateMeshShape(bodyId, shapeDef, mesh, new Vector3(1.0f, 1.0f, 1.0f));

            b3World_Step(worldId, 1.0f / 60.0f, 1);

            ReadOnlySpan<byte> bakedMaterialIndices = b3GetMeshMaterialIndices(mesh);

            // Mover hanging just above the first triangle so its radius reaches 0.05 into the surface
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-2.0f, 0.15f, 0.0f),
                center2 = new Vector3(-2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };

            PlaneCapture capture = new PlaneCapture();
            b3World_CollideMover(worldId, b3Pos_zero, mover, b3DefaultQueryFilter(), CapturePlaneFcn, capture);

            Assert.That(capture.count == 1);
            Assert.That(capture.planes[0].plane.normal.Y > 0.99f);
            Assert.That((capture.planes[0].plane.offset - 0.05f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(capture.planes[0].point.Y, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(capture.planes[0].materialIndex == 0);
            Assert.That(capture.planes[0].triangleIndex >= 0);
            Assert.That(capture.planes[0].triangleIndex < mesh.triangleCount);
            Assert.That(bakedMaterialIndices[capture.planes[0].triangleIndex] == 0);

            // Same mover over the second triangle
            B3Capsule mover2 = new B3Capsule
            {
                center1 = new Vector3(2.0f, 0.15f, 0.0f),
                center2 = new Vector3(2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };

            PlaneCapture capture2 = new PlaneCapture();
            b3World_CollideMover(worldId, b3Pos_zero, mover2, b3DefaultQueryFilter(), CapturePlaneFcn, capture2);

            Assert.That(capture2.count == 1);
            Assert.That(capture2.planes[0].plane.normal.Y > 0.99f);
            Assert.That(capture2.planes[0].materialIndex == 1);
            Assert.That(bakedMaterialIndices[capture2.planes[0].triangleIndex] == 1);

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
        }

        [Test]
        public static void MoverWorldCompoundMeshMaterials()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3MeshData mesh = MakeTwoMaterialMesh();

            // The hull material and the two mesh materials are distinct, so the compound material
            // table gets one slot per material. Children bake in hull then mesh order.
            B3SurfaceMaterial[] meshMaterials = [MakeMaterial(0.3f, 101), MakeMaterial(0.6f, 202)];
            B3SurfaceMaterial hullMaterial = MakeMaterial(0.9f, 303);

            B3CompoundMeshDef meshChild = new B3CompoundMeshDef
            {
                meshData = mesh,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = meshMaterials,
                materialCount = 2,
            };

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3CompoundHullDef hullChild = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(-8.0f, 0.0f, 0.0f), q = b3Quat_identity },
                material = hullMaterial,
            };

            B3CompoundDef compoundDef = new B3CompoundDef
            {
                hulls = new[] { hullChild },
                hullCount = 1,
                meshes = new[] { meshChild },
                meshCount = 1,
            };
            B3CompoundData compound = b3CreateCompound(compoundDef);
            Assert.That(compound != null);
            Assert.That(compound.materialCount == 3);

            ReadOnlySpan<B3SurfaceMaterial> bakedMaterials = b3GetCompoundMaterials(compound);
            Assert.That(bakedMaterials[0].userMaterialId == 303);
            Assert.That(bakedMaterials[1].userMaterialId == 101);
            Assert.That(bakedMaterials[2].userMaterialId == 202);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateBakedCompoundShape(bodyId, ref shapeDef, compound);

            b3World_Step(worldId, 1.0f / 60.0f, 1);

            // Mover on top of the hull child face at y = 0.5
            B3Capsule hullMover = new B3Capsule
            {
                center1 = new Vector3(-8.0f, 0.65f, 0.0f),
                center2 = new Vector3(-8.0f, 0.85f, 0.0f),
                radius = 0.2f,
            };

            PlaneCapture hullCapture = new PlaneCapture();
            b3World_CollideMover(worldId, b3Pos_zero, hullMover, b3DefaultQueryFilter(), CapturePlaneFcn, hullCapture);

            Assert.That(hullCapture.count == 1);
            Assert.That(hullCapture.planes[0].plane.normal.Y > 0.99f);
            Assert.That(hullCapture.planes[0].childIndex == 0);
            Assert.That(hullCapture.planes[0].materialIndex == 0);
            Assert.That(bakedMaterials[hullCapture.planes[0].materialIndex].userMaterialId == 303);

            // Mover over the second mesh triangle. The mesh reports triangle material 1, which the
            // compound remaps through the child material table to the shared slot of meshMaterials[1].
            B3Capsule meshMover = new B3Capsule
            {
                center1 = new Vector3(2.0f, 0.15f, 0.0f),
                center2 = new Vector3(2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };

            PlaneCapture meshCapture = new PlaneCapture();
            b3World_CollideMover(worldId, b3Pos_zero, meshMover, b3DefaultQueryFilter(), CapturePlaneFcn, meshCapture);

            Assert.That(meshCapture.count == 1);
            Assert.That(meshCapture.planes[0].plane.normal.Y > 0.99f);
            Assert.That(meshCapture.planes[0].childIndex == 1);
            Assert.That(meshCapture.planes[0].materialIndex == 2);
            Assert.That(bakedMaterials[meshCapture.planes[0].materialIndex].userMaterialId == 202);

            b3DestroyWorld(worldId);
            b3DestroyCompound(compound);
            b3DestroyMesh(mesh);
        }

        [Test]
        public static void MoverBodyMaterialIndices()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            // One shape of each convex type, spaced out along X
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            B3Sphere sphere = new B3Sphere { center = new Vector3(0.0f, 0.5f, 0.0f), radius = 0.5f };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            B3BoxHull box = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, new B3Transform { p = new Vector3(5.0f, 0.0f, 0.0f), q = b3Quat_identity });
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(9.0f, 0.0f, 0.0f),
                center2 = new Vector3(11.0f, 0.0f, 0.0f),
                radius = 0.3f,
            };
            b3CreateCapsuleShape(bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

            B3WorldTransform bodyTransform = new B3WorldTransform { p = b3Pos_zero, q = b3Quat_identity };

            // Convex shapes report the base material as index 0
            Span<B3Capsule> movers = [new B3Capsule
            {
                center1 = new Vector3(0.0f, 1.15f, 0.0f),
                center2 = new Vector3(0.0f, 1.35f, 0.0f),
                radius = 0.2f,
            }, new B3Capsule
            {
                center1 = new Vector3(5.0f, 0.65f, 0.0f),
                center2 = new Vector3(5.0f, 0.85f, 0.0f),
                radius = 0.2f,
            }, new B3Capsule
            {
                center1 = new Vector3(10.0f, 0.45f, 0.0f),
                center2 = new Vector3(10.0f, 0.65f, 0.0f),
                radius = 0.2f,
            }];

            for (int i = 0; i < 3; ++i)
            {
                B3FixedArray4<B3BodyPlaneResult> planes = default;
                int count = b3Body_CollideMover(bodyId, planes, 4, b3Pos_zero, movers[i], b3DefaultQueryFilter(), bodyTransform);

                Assert.That(count == 1);
                Assert.That(b3Shape_IsValid(planes[0].shapeId));
                Assert.That(planes[0].result.plane.normal.Y > 0.99f);
                Assert.That(planes[0].result.materialIndex == 0);
                Assert.That(planes[0].result.childIndex == 0);
            }

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void MoverBodySkipsMeshAndCompound()
        {
            // The body level mover query handles convex shapes only. Mesh and compound shapes are
            // skipped, so their material indices are only available through b3World_CollideMover.
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();

            B3MeshData mesh = MakeTwoMaterialMesh();
            Assert.That(mesh != null);
            b3CreateMeshShape(bodyId, shapeDef, mesh, new Vector3(1.0f, 1.0f, 1.0f));

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3CompoundHullDef hullChild = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(10.0f, 0.0f, 0.0f), q = b3Quat_identity },
            };
            B3CompoundDef compoundDef = new B3CompoundDef { hulls = new[] { hullChild }, hullCount = 1 };
            B3CompoundData compound = b3CreateCompound(compoundDef);
            Assert.That(compound != null);
            b3CreateBakedCompoundShape(bodyId, ref shapeDef, compound);

            B3WorldTransform bodyTransform = new B3WorldTransform { p = b3Pos_zero, q = b3Quat_identity };

            // Mover over the mesh triangle and mover over the compound hull child both find nothing
            B3Capsule meshMover = new B3Capsule
            {
                center1 = new Vector3(-2.0f, 0.15f, 0.0f),
                center2 = new Vector3(-2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };
            B3Capsule compoundMover = new B3Capsule
            {
                center1 = new Vector3(10.0f, 0.65f, 0.0f),
                center2 = new Vector3(10.0f, 0.85f, 0.0f),
                radius = 0.2f,
            };

            Span<B3Capsule> movers = [meshMover, compoundMover];
            for (int i = 0; i < 2; ++i)
            {
                B3FixedArray4<B3BodyPlaneResult> planes = default;
                int count = b3Body_CollideMover(bodyId, planes, 4, b3Pos_zero, movers[i], b3DefaultQueryFilter(), bodyTransform);
                Assert.That(count == 0);
            }

            b3DestroyWorld(worldId);
            b3DestroyCompound(compound);
            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// One sided mover collision.
        /// Mover queries keep only triangles facing the mover. The front side follows the
        /// baked winding: up for a default mesh or height field, down when the height
        /// field carries clockwiseWinding. A mirror in the mesh scale must not flip it.
        /// </summary>
        [Test]
        public static void MoverMeshBackside()
        {
            B3MeshData mesh = MakeTwoMaterialMesh();
            B3Mesh shape = new B3Mesh { data = mesh, scale = new Vector3(1.0f, 1.0f, 1.0f) };

            B3FixedArray4<B3PlaneResult> planes = default;

            // On the front of the left triangle, so a plane comes back
            B3Capsule above = new B3Capsule
            {
                center1 = new Vector3(-2.0f, 0.15f, 0.0f),
                center2 = new Vector3(-2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };
            int count = b3CollideMoverAndMesh(planes, 4, shape, above);
            Assert.That(count == 1);
            Assert.That(planes[0].plane.normal.Y > 0.99f);
            Assert.That(planes[0].childIndex == 0);
            Assert.That(planes[0].triangleIndex >= 0 && planes[0].triangleIndex < mesh.triangleCount);

            // The same spot seen from behind the face is culled
            B3Capsule below = new B3Capsule
            {
                center1 = new Vector3(-2.0f, -0.35f, 0.0f),
                center2 = new Vector3(-2.0f, -0.15f, 0.0f),
                radius = 0.2f,
            };
            count = b3CollideMoverAndMesh(planes, 4, shape, below);
            Assert.That(count == 0);

            b3DestroyMesh(mesh);
        }

        [Test]
        public static void MoverMeshMirroredScale()
        {
            B3MeshData mesh = MakeTwoMaterialMesh();

            // Reflecting the scale flips the triangle winding, the collision swaps it back,
            // so the front stays up. Local x = -2 maps onto the source right triangle, material 1.
            B3Mesh shape = new B3Mesh { data = mesh, scale = new Vector3(-1.0f, 1.0f, 1.0f) };

            B3FixedArray4<B3PlaneResult> planes = default;

            B3Capsule above = new B3Capsule
            {
                center1 = new Vector3(-2.0f, 0.15f, 0.0f),
                center2 = new Vector3(-2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };
            int count = b3CollideMoverAndMesh(planes, 4, shape, above);
            Assert.That(count == 1);
            Assert.That(planes[0].plane.normal.Y > 0.99f);
            Assert.That(planes[0].materialIndex == 1);
            Assert.That(b3GetMeshMaterialIndices(mesh)[planes[0].triangleIndex] == 1);

            B3Capsule below = new B3Capsule
            {
                center1 = new Vector3(-2.0f, -0.35f, 0.0f),
                center2 = new Vector3(-2.0f, -0.15f, 0.0f),
                radius = 0.2f,
            };
            count = b3CollideMoverAndMesh(planes, 4, shape, below);
            Assert.That(count == 0);

            b3DestroyMesh(mesh);
        }

        [Test]
        public static void MoverHeightFieldBackside()
        {
            byte[] materials = new byte[4];
            B3HeightFieldData hf = MakeFlatField(materials, false);

            B3FixedArray4<B3PlaneResult> planes = default;

            // Standing on the front (upper) face of the default winding
            B3Capsule above = new B3Capsule
            {
                center1 = new Vector3(0.3f, 0.15f, 0.25f),
                center2 = new Vector3(0.3f, 0.35f, 0.25f),
                radius = 0.2f,
            };
            int count = b3CollideMoverAndHeightField(planes, 4, hf, above);
            Assert.That(count == 1);
            Assert.That(planes[0].plane.normal.Y > 0.99f);
            Assert.That((planes[0].plane.offset - 0.05f), Is.InRange(-1e-4f, 1e-4f));

            // Under the surface is the back side and gets culled
            B3Capsule below = new B3Capsule
            {
                center1 = new Vector3(0.3f, -0.35f, 0.25f),
                center2 = new Vector3(0.3f, -0.15f, 0.25f),
                radius = 0.2f,
            };
            count = b3CollideMoverAndHeightField(planes, 4, hf, below);
            Assert.That(count == 0);

            b3DestroyHeightField(hf);
        }

        [Test]
        public static void MoverHeightFieldReport()
        {
            byte[] materials = [1, 2, 0, 0];
            B3HeightFieldData hf = MakeFlatField(materials, false);

            B3FixedArray4<B3PlaneResult> planes = default;

            // (0.3, 0.25) sits on the x + z <= 1 side of cell (0,0), which holds triangle 0
            B3Capsule first = new B3Capsule
            {
                center1 = new Vector3(0.3f, 0.15f, 0.25f),
                center2 = new Vector3(0.3f, 0.35f, 0.25f),
                radius = 0.2f,
            };
            int count = b3CollideMoverAndHeightField(planes, 4, hf, first);
            Assert.That(count == 1);
            Assert.That(planes[0].triangleIndex == 0);
            Assert.That(planes[0].childIndex == 0);
            Assert.That(planes[0].materialIndex == 1);

            // (1.3, 0.3) sits on the x + z <= 2 side of cell (0,1), which holds triangle 2
            B3Capsule second = new B3Capsule
            {
                center1 = new Vector3(1.3f, 0.15f, 0.3f),
                center2 = new Vector3(1.3f, 0.35f, 0.3f),
                radius = 0.2f,
            };
            count = b3CollideMoverAndHeightField(planes, 4, hf, second);
            Assert.That(count == 1);
            Assert.That(planes[0].triangleIndex == 2);
            Assert.That(planes[0].materialIndex == 2);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// A clockwise height field faces down, see HeightFieldWinding. Backside culling
        /// must respect the flag: below the surface is the front side, above is the back.
        /// </summary>
        [Test]
        public static void MoverHeightFieldClockwise()
        {
            byte[] materials = new byte[4];
            B3HeightFieldData hf = MakeFlatField(materials, true);

            B3FixedArray4<B3PlaneResult> planes = default;

            B3Capsule below = new B3Capsule
            {
                center1 = new Vector3(0.3f, -0.35f, 0.25f),
                center2 = new Vector3(0.3f, -0.15f, 0.25f),
                radius = 0.2f,
            };
            int count = b3CollideMoverAndHeightField(planes, 4, hf, below);
            Assert.That(count == 1);
            Assert.That(planes[0].plane.normal.Y < -0.99f);
            Assert.That((planes[0].plane.offset - 0.05f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(planes[0].triangleIndex == 0 || planes[0].triangleIndex == 1);

            B3Capsule above = new B3Capsule
            {
                center1 = new Vector3(0.3f, 0.15f, 0.25f),
                center2 = new Vector3(0.3f, 0.35f, 0.25f),
                radius = 0.2f,
            };
            count = b3CollideMoverAndHeightField(planes, 4, hf, above);
            Assert.That(count == 0);

            b3DestroyHeightField(hf);
        }

        /// <summary>
        /// A mesh can be baked with more materials than the shape carries. The reported index must stay
        /// inside the shape's material array.
        /// </summary>
        [Test]
        public static void MoverWorldMeshMaterialClamp()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3MeshData mesh = MakeTwoMaterialMesh();
            Assert.That(mesh.materialCount == 2);

            // Base material only
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3ShapeId shapeId = b3CreateMeshShape(bodyId, shapeDef, mesh, new Vector3(1.0f, 1.0f, 1.0f));
            int shapeMaterialCount = b3Shape_GetMeshMaterialCount(shapeId);
            Assert.That(shapeMaterialCount == 1);

            b3World_Step(worldId, 1.0f / 60.0f, 1);

            // Over the triangle baked with material 1
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(2.0f, 0.15f, 0.0f),
                center2 = new Vector3(2.0f, 0.35f, 0.0f),
                radius = 0.2f,
            };
            PlaneCapture capture = new PlaneCapture();
            b3World_CollideMover(worldId, b3Pos_zero, mover, b3DefaultQueryFilter(), CapturePlaneFcn, capture);

            Assert.That(capture.count == 1);
            Assert.That(capture.planes[0].materialIndex == shapeMaterialCount - 1);

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
        }
    }
}
