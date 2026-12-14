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
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.MoverTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class CompoundTest
    {
        public static ulong s_compoundContactMaterialId = 0;

        public static B3SurfaceMaterial MakeMaterial(float friction, ulong userId)
        {
            B3SurfaceMaterial m = b3DefaultSurfaceMaterial();
            m.friction = friction;
            m.userMaterialId = userId;
            return m;
        }

        [Test]
        public static void CompoundCreateMixed()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();

            B3CompoundCapsuleDef[] capsules = [new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                    center2 = new Vector3(1.0f, 0.0f, 0.0f),
                    radius = 0.25f,
                },
                material = mat,
            }];

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3CompoundHullDef[] hulls = [new B3CompoundHullDef { hull = box.@base, transform = b3Transform_identity, material = mat }];

            B3MeshData meshData = b3CreateBoxMesh(b3Vec3_zero, new Vector3(0.5f, 0.5f, 0.5f), false);
            B3CompoundMeshDef[] meshes = [new B3CompoundMeshDef
            {
                meshData = meshData,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            }];

            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-5.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }];

            B3CompoundDef def = new B3CompoundDef
            {
                capsules = capsules,
                capsuleCount = 1,
                hulls = hulls,
                hullCount = 1,
                meshes = meshes,
                meshCount = 1,
                spheres = spheres,
                sphereCount = 2,
            };

            B3CompoundData compound = b3CreateCompound(def);
            Assert.That(compound != null);
            Assert.That(compound.version == B3_COMPOUND_VERSION);

            Assert.That(compound.capsuleCount == 1);
            Assert.That(compound.hullCount == 1);
            Assert.That(compound.meshCount == 1);
            Assert.That(compound.sphereCount == 2);

            Assert.That(compound.materialCount == 1);
            Assert.That(compound.sharedHullCount == 1);
            Assert.That(compound.sharedMeshCount == 1);

            Assert.That(compound.nodeCount >= 2);
            Assert.That(compound.bounds.lowerBound.X < compound.bounds.upperBound.X);

            b3DestroyCompound(compound);
            b3DestroyMesh(meshData);
        }

        [Test]
        public static void CompoundCreateSingleType()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();

            // Capsule only
            {
                B3CompoundCapsuleDef cap = new B3CompoundCapsuleDef
                {
                    capsule = new B3Capsule { center2 = new Vector3(1.0f, 0.0f, 0.0f), radius = 0.5f },
                    material = mat,
                };
                B3CompoundDef def = new B3CompoundDef { capsules = new[] { cap }, capsuleCount = 1 };
                B3CompoundData c = b3CreateCompound(def);
                Assert.That(c != null && c.capsuleCount == 1 && c.hullCount == 0 && c.meshCount == 0 && c.sphereCount == 0);
                b3DestroyCompound(c);
            }

            // Hull only
            {
                B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
                B3CompoundHullDef h = new B3CompoundHullDef { hull = box.@base, transform = b3Transform_identity, material = mat };
                B3CompoundDef def = new B3CompoundDef { hulls = new[] { h }, hullCount = 1 };
                B3CompoundData c = b3CreateCompound(def);
                Assert.That(c != null && c.hullCount == 1 && c.sharedHullCount == 1 && c.capsuleCount == 0);
                b3DestroyCompound(c);
            }

            // Mesh only
            {
                B3MeshData md = b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 1.0f, 1.0f), false);
                B3CompoundMeshDef m = new B3CompoundMeshDef
                {
                    meshData = md,
                    transform = b3Transform_identity,
                    scale = new Vector3(1.0f, 1.0f, 1.0f),
                    materials = new[] { mat },
                    materialCount = 1,
                };
                B3CompoundDef def = new B3CompoundDef { meshes = new[] { m }, meshCount = 1 };
                B3CompoundData c = b3CreateCompound(def);
                Assert.That(c != null && c.meshCount == 1 && c.sharedMeshCount == 1);
                b3DestroyCompound(c);
                b3DestroyMesh(md);
            }

            // Sphere only
            {
                B3CompoundSphereDef s = new B3CompoundSphereDef { sphere = new B3Sphere { radius = 1.0f }, material = mat };
                B3CompoundDef def = new B3CompoundDef { spheres = new[] { s }, sphereCount = 1 };
                B3CompoundData c = b3CreateCompound(def);
                Assert.That(c != null && c.sphereCount == 1);
                b3DestroyCompound(c);
            }
        }

        [Test]
        public static void CompoundMaterialDedup()
        {
            B3SurfaceMaterial mat = MakeMaterial(0.4f, 7);

            B3CompoundCapsuleDef[] caps = new B3CompoundCapsuleDef[3];
            for (int i = 0; i < 3; ++i)
            {
                caps[i].capsule = new B3Capsule
                {
                    center1 = new Vector3(i, 0.0f, 0.0f),
                    center2 = new Vector3(i + 1.0f, 0.0f, 0.0f),
                    radius = 0.25f,
                };
                caps[i].material = mat;
            }

            B3CompoundDef def = new B3CompoundDef { capsules = caps, capsuleCount = 3 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.materialCount == 1);
            for (int i = 0; i < 3; ++i)
            {
                B3CompoundCapsule cc = b3GetCompoundCapsule(c, i);
                Assert.That(cc.materialIndex == 0);
            }
            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundMaterialDistinct()
        {
            B3CompoundCapsuleDef[] caps = new B3CompoundCapsuleDef[3];
            for (int i = 0; i < 3; ++i)
            {
                caps[i].capsule = new B3Capsule
                {
                    center1 = new Vector3(i, 0.0f, 0.0f),
                    center2 = new Vector3(i + 1.0f, 0.0f, 0.0f),
                    radius = 0.25f,
                };
                caps[i].material = MakeMaterial(0.1f * (i + 1), (ulong)(i + 1));
            }

            B3CompoundDef def = new B3CompoundDef { capsules = caps, capsuleCount = 3 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.materialCount == 3);

            ReadOnlySpan<B3SurfaceMaterial> mats = b3GetCompoundMaterials(c);
            Assert.That(!mats.IsEmpty);

            for (int i = 0; i < 3; ++i)
            {
                B3CompoundCapsule cc = b3GetCompoundCapsule(c, i);
                Assert.That(cc.materialIndex < 3);
                Assert.That(mats[cc.materialIndex].userMaterialId == (ulong)(i + 1));
            }

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundMaterialCrossShape()
        {
            // One material shared across capsule, hull, and sphere -> 1 material slot.
            B3SurfaceMaterial mat = MakeMaterial(0.5f, 99);

            B3CompoundCapsuleDef cap = new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule { center2 = new Vector3(1.0f, 0.0f, 0.0f), radius = 0.25f },
                material = mat,
            };
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3CompoundHullDef hull = new B3CompoundHullDef { hull = box.@base, transform = b3Transform_identity, material = mat };
            B3CompoundSphereDef sph = new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            };

            B3CompoundDef def = new B3CompoundDef
            {
                capsules = new[] { cap },
                capsuleCount = 1,
                hulls = new[] { hull },
                hullCount = 1,
                spheres = new[] { sph },
                sphereCount = 1,
            };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.materialCount == 1);

            Assert.That(b3GetCompoundCapsule(c, 0).materialIndex == 0);
            Assert.That(b3GetCompoundHull(c, 0).materialIndex == 0);
            Assert.That(b3GetCompoundSphere(c, 0).materialIndex == 0);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundMaterialMeshShared()
        {
            // Mesh material entries are routed through the same material map as convex
            // materials, so an identical material is deduped across mesh and convex.
            // (The comment in compound.c about meshes "not being shared" refers to the
            // per-instance materialIndices arrays, not the b3SurfaceMaterial table.)
            B3SurfaceMaterial mat = MakeMaterial(0.3f, 11);

            B3MeshData md = b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 1.0f, 1.0f), false);
            Assert.That(md.materialCount == 1);

            B3CompoundSphereDef sph = new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            };
            B3CompoundMeshDef mesh = new B3CompoundMeshDef
            {
                meshData = md,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            };

            B3CompoundDef def = new B3CompoundDef
            {
                meshes = new[] { mesh },
                meshCount = 1,
                spheres = new[] { sph },
                sphereCount = 1,
            };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.materialCount == 1);

            b3DestroyCompound(c);
            b3DestroyMesh(md);
        }

        [Test]
        public static void CompoundHullSharingPointer()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

            B3CompoundHullDef[] hulls = new B3CompoundHullDef[3];
            for (int i = 0; i < 3; ++i)
            {
                hulls[i].hull = box.@base;
                hulls[i].transform = b3Transform_identity;
                hulls[i].transform.p.X = (4 * i);
                hulls[i].material = mat;
            }

            B3CompoundDef def = new B3CompoundDef { hulls = hulls, hullCount = 3 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.hullCount == 3);
            Assert.That(c.sharedHullCount == 1);
            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundHullSharingContent()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();

            // Two box hulls built independently with identical args are byte-identical
            // (b3MakeBoxHull is deterministic and the hash is computed over the bytes).
            B3BoxHull boxA = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3BoxHull boxB = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            Assert.That(boxA != boxB);

            B3CompoundHullDef[] hulls = [new B3CompoundHullDef { hull = boxA.@base, transform = b3Transform_identity, material = mat }, new B3CompoundHullDef { hull = boxB.@base, transform = b3Transform_identity, material = mat }];
            hulls[1].transform.p.X = 5.0f;

            B3CompoundDef def = new B3CompoundDef { hulls = hulls, hullCount = 2 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.sharedHullCount == 1);
            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundHullDistinct()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull boxA = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
            B3BoxHull boxB = b3MakeBoxHull(2.0f, 1.0f, 1.0f);

            B3CompoundHullDef[] hulls = [new B3CompoundHullDef { hull = boxA.@base, transform = b3Transform_identity, material = mat }, new B3CompoundHullDef { hull = boxB.@base, transform = b3Transform_identity, material = mat }];
            hulls[1].transform.p.X = 5.0f;

            B3CompoundDef def = new B3CompoundDef { hulls = hulls, hullCount = 2 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.sharedHullCount == 2);
            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundMeshSharingPointer()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3MeshData md = b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 1.0f, 1.0f), false);

            B3CompoundMeshDef[] meshes = new B3CompoundMeshDef[3];
            for (int i = 0; i < 3; ++i)
            {
                meshes[i].meshData = md;
                meshes[i].transform = b3Transform_identity;
                meshes[i].transform.p.X = (4 * i);
                meshes[i].scale = new Vector3(1.0f, 1.0f, 1.0f);
                meshes[i].materials = new[] { mat };
                meshes[i].materialCount = 1;
            }

            B3CompoundDef def = new B3CompoundDef { meshes = meshes, meshCount = 3 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.meshCount == 3);
            Assert.That(c.sharedMeshCount == 1);

            b3DestroyCompound(c);
            b3DestroyMesh(md);
        }

        [Test]
        public static void CompoundMeshSharingContent()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3MeshData mdA = b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 1.0f, 1.0f), false);
            B3MeshData mdB = b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 1.0f, 1.0f), false);
            Assert.That(mdA != mdB);

            B3CompoundMeshDef[] meshes = [new B3CompoundMeshDef
            {
                meshData = mdA,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            }, new B3CompoundMeshDef
            {
                meshData = mdB,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            }];
            meshes[1].transform.p.X = 5.0f;

            B3CompoundDef def = new B3CompoundDef { meshes = meshes, meshCount = 2 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.sharedMeshCount == 1);

            b3DestroyCompound(c);
            b3DestroyMesh(mdA);
            b3DestroyMesh(mdB);
        }

        [Test]
        public static void CompoundMeshDistinct()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3MeshData mdA = b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 1.0f, 1.0f), false);
            B3MeshData mdB = b3CreateBoxMesh(b3Vec3_zero, new Vector3(2.0f, 1.0f, 1.0f), false);

            B3CompoundMeshDef[] meshes = [new B3CompoundMeshDef
            {
                meshData = mdA,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            }, new B3CompoundMeshDef
            {
                meshData = mdB,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            }];
            meshes[1].transform.p.X = 5.0f;

            B3CompoundDef def = new B3CompoundDef { meshes = meshes, meshCount = 2 };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c.sharedMeshCount == 2);

            b3DestroyCompound(c);
            b3DestroyMesh(mdA);
            b3DestroyMesh(mdB);
        }

        [Test]
        public static void CompoundChildDispatch()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3MeshData md = b3CreateBoxMesh(b3Vec3_zero, new Vector3(0.5f, 0.5f, 0.5f), false);

            B3CompoundCapsuleDef[] caps = [new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule { center2 = new Vector3(1.0f, 0.0f, 0.0f), radius = 0.2f },
                material = mat,
            }, new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(0.0f, 2.0f, 0.0f),
                    center2 = new Vector3(1.0f, 2.0f, 0.0f),
                    radius = 0.2f,
                },
                material = mat,
            }];
            B3CompoundHullDef[] hulls = [new B3CompoundHullDef { hull = box.@base, transform = b3Transform_identity, material = mat }];
            hulls[0].transform.p = new Vector3(5.0f, 0.0f, 0.0f);
            B3CompoundMeshDef[] meshes = [new B3CompoundMeshDef
            {
                meshData = md,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            }];
            meshes[0].transform.p = new Vector3(0.0f, 0.0f, 5.0f);
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-5.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }];

            B3CompoundDef def = new B3CompoundDef
            {
                capsules = caps,
                capsuleCount = 2,
                hulls = hulls,
                hullCount = 1,
                meshes = meshes,
                meshCount = 1,
                spheres = spheres,
                sphereCount = 1,
            };
            B3CompoundData c = b3CreateCompound(def);

            // Index ordering is capsules -> hulls -> meshes -> spheres.
            Assert.That(b3GetCompoundChild(c, 0).type == B3ShapeType.b3_capsuleShape);
            Assert.That(b3GetCompoundChild(c, 1).type == B3ShapeType.b3_capsuleShape);
            Assert.That(b3GetCompoundChild(c, 2).type == B3ShapeType.b3_hullShape);
            Assert.That(b3GetCompoundChild(c, 3).type == B3ShapeType.b3_meshShape);
            Assert.That(b3GetCompoundChild(c, 4).type == B3ShapeType.b3_sphereShape);

            // Capsule and sphere children always report identity transform. The position
            // is encoded in the shape itself (capsule->center{1,2}, sphere->center).
            B3ChildShape cap0 = b3GetCompoundChild(c, 0);
            Assert.That(cap0.transform.p.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(cap0.transform.p.Y, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(cap0.transform.p.Z, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((cap0.capsule.center2.X - 1.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            B3ChildShape sph = b3GetCompoundChild(c, 4);
            Assert.That(sph.transform.p.X, Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That((sph.sphere.center.X + 5.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            // Hull and mesh children carry their stored transform.
            B3ChildShape hull = b3GetCompoundChild(c, 2);
            Assert.That((hull.transform.p.X - 5.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));

            B3ChildShape mesh = b3GetCompoundChild(c, 3);
            Assert.That((mesh.transform.p.Z - 5.0f), Is.InRange(-1.1920929e-07f, 1.1920929e-07f));
            Assert.That(mesh.mesh.data != null);

            b3DestroyCompound(c);
            b3DestroyMesh(md);
        }

        [Test]
        public static void CompoundAABBContainsChildren()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-3.0f, 0.0f, 0.0f), radius = 1.0f },
                material = mat,
            }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(4.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }];
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            B3AABB local = b3ComputeCompoundAABB(c, b3Transform_identity);
            Assert.That(local.lowerBound.X <= -4.0f + 1e-5f);
            Assert.That(local.upperBound.X >= 4.5f - 1e-5f);
            Assert.That(local.lowerBound.Y <= -1.0f + 1e-5f);
            Assert.That(local.upperBound.Y >= 1.0f - 1e-5f);

            // Translation commutes through the bounding-box transform.
            B3Transform xf = new B3Transform { p = new Vector3(10.0f, 20.0f, 30.0f), q = b3Quat_identity };
            B3AABB world = b3ComputeCompoundAABB(c, xf);
            Assert.That((world.lowerBound.X - (local.lowerBound.X + 10.0f)), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((world.upperBound.Y - (local.upperBound.Y + 20.0f)), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((world.lowerBound.Z - (local.lowerBound.Z + 30.0f)), Is.InRange(-1e-4f, 1e-4f));

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundRayCastMiss()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3CompoundSphereDef sph = new B3CompoundSphereDef { sphere = new B3Sphere { radius = 0.5f }, material = mat };
            B3CompoundDef def = new B3CompoundDef { spheres = new[] { sph }, sphereCount = 1 };
            B3CompoundData c = b3CreateCompound(def);

            // Ray well above the sphere on a parallel path.
            B3RayCastInput input = new B3RayCastInput
            {
                origin = new Vector3(-5.0f, 5.0f, 0.0f),
                translation = new Vector3(10.0f, 0.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput @out = b3RayCastCompound(c, input);
            Assert.That(@out.hit == false);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundRayCastClosest()
        {
            B3SurfaceMaterial matA = MakeMaterial(0.4f, 100);
            B3SurfaceMaterial matB = MakeMaterial(0.4f, 200);

            // Two unit spheres along +X. Ray from origin must hit the nearer one first.
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 1.0f },
                material = matA,
            }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(10.0f, 0.0f, 0.0f), radius = 1.0f },
                material = matB,
            }];
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            B3RayCastInput input = new B3RayCastInput { translation = new Vector3(20.0f, 0.0f, 0.0f), maxFraction = 1.0f };
            B3CastOutput @out = b3RayCastCompound(c, input);
            Assert.That(@out.hit == true);

            // Front face of the nearer sphere is at x=4 -> fraction 4/20 = 0.2.
            Assert.That((@out.fraction - 0.2f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((@out.normal.X + 1.0f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(@out.childIndex == 0);

            ReadOnlySpan<B3SurfaceMaterial> mats = b3GetCompoundMaterials(c);
            Assert.That(mats[@out.materialIndex].userMaterialId == 100);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundRayCastHullNormalRotation()
        {
            // A unit box rotated 90 degrees about Z, placed at compound +X. The ray hits the
            // face that, in compound space, points back toward -X. Verifies that the
            // normal returned by the cast has been rotated from hull-local space back
            // into compound space.
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

            B3CompoundHullDef hull = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(5.0f, 0.0f, 0.0f), q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI) },
                material = mat,
            };
            B3CompoundDef def = new B3CompoundDef { hulls = new[] { hull }, hullCount = 1 };
            B3CompoundData c = b3CreateCompound(def);

            B3RayCastInput input = new B3RayCastInput { translation = new Vector3(20.0f, 0.0f, 0.0f), maxFraction = 1.0f };
            B3CastOutput @out = b3RayCastCompound(c, input);
            Assert.That(@out.hit == true);
            // Box has |hx|=1; with the rotation a face still intersects the +X ray at x=4.
            Assert.That((@out.fraction - 0.2f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((@out.normal.X + 1.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.normal.Y, Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.normal.Z, Is.InRange(-1e-3f, 1e-3f));

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundShapeCastClosest()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 1.0f },
                material = mat,
            }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(10.0f, 0.0f, 0.0f), radius = 1.0f },
                material = mat,
            }];
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            Vector3 point = default;
            B3ShapeCastInput input = new B3ShapeCastInput
            {
                proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.25f),
                translation = new Vector3(20.0f, 0.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput @out = b3ShapeCastCompound(c, new[] { input });
            Assert.That(@out.hit == true);
            // Closest contact: caster radius 0.25 + sphere radius 1.0 -> first contact at x ~= 3.75.
            Assert.That((@out.fraction - 3.75f / 20.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.childIndex == 0);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundShapeCastMiss()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3CompoundSphereDef sph = new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(5.0f, 0.0f, 0.0f), radius = 1.0f },
                material = mat,
            };
            B3CompoundDef def = new B3CompoundDef { spheres = new[] { sph }, sphereCount = 1 };
            B3CompoundData c = b3CreateCompound(def);

            Vector3 point = new Vector3(0.0f, 5.0f, 0.0f);
            B3ShapeCastInput input = new B3ShapeCastInput
            {
                proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.25f),
                translation = new Vector3(20.0f, 0.0f, 0.0f),
                maxFraction = 1.0f,
            };
            Assert.That(b3ShapeCastCompound(c, new[] { input }).hit == false);

            // An empty proxy has nothing to sweep
            input.proxy.count = 0;
            Assert.That(b3ShapeCastCompound(c, new[] { input }).hit == false);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundShapeCastHullNormalRotation()
        {
            // Same setup as the ray cast rotation test. The result comes back in compound space, so the
            // hull local face the sweep lands on says nothing about the reported normal and point.
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

            B3CompoundHullDef hull = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(5.0f, 0.0f, 0.0f), q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI) },
                material = mat,
            };
            B3CompoundDef def = new B3CompoundDef { hulls = new[] { hull }, hullCount = 1 };
            B3CompoundData c = b3CreateCompound(def);

            Vector3 point = default;
            B3ShapeCastInput input = new B3ShapeCastInput
            {
                proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.25f),
                translation = new Vector3(20.0f, 0.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput @out = b3ShapeCastCompound(c, new[] { input });
            Assert.That(@out.hit == true);

            // Near face at x=4, caster radius 0.25 so contact at x=3.75
            Assert.That((@out.fraction - 3.75f / 20.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That((@out.normal.X + 1.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.normal.Y, Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.normal.Z, Is.InRange(-1e-3f, 1e-3f));
            Assert.That((@out.point.X - 4.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.point.Y, Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.point.Z, Is.InRange(-1e-3f, 1e-3f));
            Assert.That(@out.childIndex == 0);

            b3DestroyCompound(c);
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

        [Test]
        public static void CompoundMeshMaterialRemap()
        {
            // A mesh child carries its own small material table. Casts report the triangle material
            // after it has been remapped into the compound material array.
            B3SurfaceMaterial matA = MakeMaterial(0.3f, 100);
            B3SurfaceMaterial matB = MakeMaterial(0.7f, 200);
            B3SurfaceMaterial[] materials = [matA, matB];

            B3MeshData md = MakeTwoMaterialMesh();
            B3CompoundMeshDef mesh = new B3CompoundMeshDef
            {
                meshData = md,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = materials,
                materialCount = 2,
            };
            B3CompoundDef def = new B3CompoundDef { meshes = new[] { mesh }, meshCount = 1 };
            B3CompoundData c = b3CreateCompound(def);

            ReadOnlySpan<B3SurfaceMaterial> table = b3GetCompoundMaterials(c);

            // Straight down onto the material 0 triangle
            B3RayCastInput rayA = new B3RayCastInput
            {
                origin = new Vector3(-2.0f, 5.0f, 0.0f),
                translation = new Vector3(0.0f, -10.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput outA = b3RayCastCompound(c, rayA);
            Assert.That(outA.hit == true);
            Assert.That(table[outA.materialIndex].userMaterialId == 100);

            B3RayCastInput rayB = new B3RayCastInput
            {
                origin = new Vector3(2.0f, 5.0f, 0.0f),
                translation = new Vector3(0.0f, -10.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput outB = b3RayCastCompound(c, rayB);
            Assert.That(outB.hit == true);
            Assert.That(table[outB.materialIndex].userMaterialId == 200);

            // The shape cast path does the same remap
            Vector3 point = new Vector3(2.0f, 5.0f, 0.0f);
            B3ShapeCastInput castInput = new B3ShapeCastInput
            {
                proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in point), 1, 0.1f),
                translation = new Vector3(0.0f, -10.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput outCast = b3ShapeCastCompound(c, new[] { castInput });
            Assert.That(outCast.hit == true);
            Assert.That(table[outCast.materialIndex].userMaterialId == 200);

            b3DestroyCompound(c);
            b3DestroyMesh(md);
        }

        /// <summary>
        /// Six separated upward facing triangles, one per material index 0 to 5
        /// </summary>
        public static B3MeshData MakeSixMaterialMesh()
        {
            Vector3[] vertices = new Vector3[18];
            int[] indices = new int[18];
            byte[] materialIndices = new byte[6];

            for (int i = 0; i < 6; ++i)
            {
                float x = 3.0f * i;
                vertices[3 * i + 0] = new Vector3(x - 1.0f, 0.0f, -1.0f);
                vertices[3 * i + 1] = new Vector3(x, 0.0f, 1.0f);
                vertices[3 * i + 2] = new Vector3(x + 1.0f, 0.0f, -1.0f);

                indices[3 * i + 0] = 3 * i + 0;
                indices[3 * i + 1] = 3 * i + 1;
                indices[3 * i + 2] = 3 * i + 2;

                materialIndices[i] = (byte)i;
            }

            B3MeshDef def = default;
            def.vertices = vertices;
            def.stride = (ulong)Unsafe.SizeOf<Vector3>();
            def.indices = indices;
            def.materialIndices = materialIndices;
            def.vertexCount = 18;
            def.triangleCount = 6;

            return b3CreateMesh(def, default, 0);
        }

        [Test]
        public static void CompoundMeshManyMaterials()
        {
            // The capsule material bakes first so the mesh map is not the identity
            B3SurfaceMaterial capsuleMat = MakeMaterial(0.4f, 1000);

            B3MeshData md = MakeSixMaterialMesh();
            Assert.That(md.materialCount == 6);

            B3SurfaceMaterial[] meshMats = new B3SurfaceMaterial[6];
            for (int i = 0; i < 6; ++i)
            {
                meshMats[i] = MakeMaterial(0.2f + 0.1f * i, (ulong)(i + 1));
            }

            B3CompoundCapsuleDef cap = new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(-10.0f, 0.0f, 0.0f),
                    center2 = new Vector3(-9.0f, 0.0f, 0.0f),
                    radius = 0.25f,
                },
                material = capsuleMat,
            };
            B3CompoundMeshDef mesh = new B3CompoundMeshDef
            {
                meshData = md,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = meshMats,
                materialCount = 6,
            };

            B3CompoundDef def = new B3CompoundDef
            {
                capsules = new[] { cap },
                capsuleCount = 1,
                meshes = new[] { mesh },
                meshCount = 1,
            };
            B3CompoundData c = b3CreateCompound(def);
            Assert.That(c != null);
            Assert.That(c.materialCount == 7);

            ReadOnlySpan<B3SurfaceMaterial> table = b3GetCompoundMaterials(c);

            B3ChildShape capChild = b3GetCompoundChild(c, 0);
            Assert.That(capChild.type == B3ShapeType.b3_capsuleShape);
            Assert.That(capChild.materialCount == 1);
            Assert.That(table[capChild.materialIndices[0]].userMaterialId == 1000);

            B3ChildShape meshChild = b3GetCompoundChild(c, 1);
            Assert.That(meshChild.type == B3ShapeType.b3_meshShape);
            Assert.That(meshChild.materialCount == 6);
            for (int k = 0; k < 6; ++k)
            {
                Assert.That(table[meshChild.materialIndices[k]].userMaterialId == (ulong)(k + 1));
            }

            // Sixth triangle, material index 5
            ReadOnlySpan<byte> triangleMaterials = b3GetMeshMaterialIndices(md);
            B3RayCastInput ray = new B3RayCastInput
            {
                origin = new Vector3(15.0f, 5.0f, 0.0f),
                translation = new Vector3(0.0f, -10.0f, 0.0f),
                maxFraction = 1.0f,
            };
            B3CastOutput @out = b3RayCastCompound(c, ray);
            Assert.That(@out.hit == true);
            Assert.That(@out.childIndex == 1);
            int rawIndex = triangleMaterials[@out.triangleIndex];
            Assert.That(rawIndex >= 4);
            Assert.That(table[@out.materialIndex].userMaterialId == (ulong)(rawIndex + 1));

            b3DestroyCompound(c);
            b3DestroyMesh(md);
        }

        /// <summary>
        /// Flat quad with every triangle on material index 5, so the mesh has six materials
        /// </summary>
        public static B3MeshData MakeFlatMaterial5Mesh()
        {
            Vector3[] vertices = [new Vector3(-5.0f, 0.0f, -5.0f), new Vector3(-5.0f, 0.0f, 5.0f), new Vector3(5.0f, 0.0f, -5.0f), new Vector3(5.0f, 0.0f, 5.0f)];
            int[] indices = [0, 1, 3, 3, 2, 0];
            byte[] materialIndices = [5, 5];

            B3MeshDef def = default;
            def.vertices = vertices;
            def.stride = (ulong)Unsafe.SizeOf<Vector3>();
            def.indices = indices;
            def.materialIndices = materialIndices;
            def.vertexCount = 4;
            def.triangleCount = 2;

            return b3CreateMesh(def, default, 0);
        }

        public static float CompoundContactFrictionCallback(float frictionA, ulong userMaterialIdA, float frictionB, ulong userMaterialIdB)
        {
            if (userMaterialIdA == 6 || userMaterialIdB == 6)
            {
                s_compoundContactMaterialId = 6;
            }
            return 0.5f * (frictionA + frictionB);
        }

        [Test]
        public static void CompoundMeshContactMaterial()
        {
            s_compoundContactMaterialId = 0;

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            b3World_SetFrictionCallback(worldId, CompoundContactFrictionCallback);

            B3BodyDef groundBodyDef = b3DefaultBodyDef();
            groundBodyDef.type = B3BodyType.b3_staticBody;
            B3BodyId groundBodyId = b3CreateBody(worldId, groundBodyDef);

            B3MeshData md = MakeFlatMaterial5Mesh();
            Assert.That(md.materialCount == 6);

            B3SurfaceMaterial[] meshMats = new B3SurfaceMaterial[6];
            for (int i = 0; i < 6; ++i)
            {
                meshMats[i] = MakeMaterial(0.5f, (ulong)(i + 1));
            }

            B3CompoundMeshDef meshChild = new B3CompoundMeshDef
            {
                meshData = md,
                transform = b3Transform_identity,
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = meshMats,
                materialCount = 6,
            };
            B3CompoundDef compoundDef = new B3CompoundDef { meshes = new[] { meshChild }, meshCount = 1 };
            B3CompoundData compound = b3CreateCompound(compoundDef);
            Assert.That(compound != null);

            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            B3ShapeId compoundShapeId = b3CreateBakedCompoundShape(groundBodyId, ref groundShapeDef, compound);
            Assert.That(b3Shape_GetCompound(compoundShapeId) == compound);

            B3BodyDef sphereBodyDef = b3DefaultBodyDef();
            sphereBodyDef.type = B3BodyType.b3_dynamicBody;
            sphereBodyDef.position = new Vector3(0.0f, 3.0f, 0.0f);
            B3BodyId sphereBodyId = b3CreateBody(worldId, sphereBodyDef);
            B3ShapeDef sphereShapeDef = b3DefaultShapeDef();
            sphereShapeDef.density = 1.0f;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            b3CreateSphereShape(sphereBodyId, sphereShapeDef, new Span<B3Sphere>(ref sphere));

            for (int i = 0; i < 120; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            Assert.That(s_compoundContactMaterialId == 6);

            b3DestroyWorld(worldId);
            b3DestroyCompound(compound);
            b3DestroyMesh(md);
        }

        [Test]
        public static void CompoundOverlap()
        {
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
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            // Proxy at the origin lies in the gap between the two spheres.
            Vector3 origin = default;
            B3ShapeProxy gap = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in origin), 1, 0.25f);
            Assert.That(b3OverlapCompound(c, b3Transform_identity, gap) == false);

            // Proxy at the center of the second sphere overlaps it.
            Vector3 onSecond = new Vector3(3.0f, 0.0f, 0.0f);
            B3ShapeProxy hit = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in onSecond), 1, 0.1f);
            Assert.That(b3OverlapCompound(c, b3Transform_identity, hit) == true);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundOverlapTransformed()
        {
            // The tree and the child geometry live in the compound frame while the proxy arrives in world
            // space, so a compound that is moved and turned has to pull the proxy back before querying.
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
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            B3Transform transform = new B3Transform
            {
                p = new Vector3(10.0f, 20.0f, 30.0f),
                q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI),
            };

            Vector3 gapPoint = b3TransformPoint(transform, Vector3.Zero);
            B3ShapeProxy gap = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in gapPoint), 1, 0.25f);
            Assert.That(b3OverlapCompound(c, transform, gap) == false);

            Vector3 hitPoint = b3TransformPoint(transform, new Vector3(3.0f, 0.0f, 0.0f));
            B3ShapeProxy hit = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in hitPoint), 1, 0.1f);
            Assert.That(b3OverlapCompound(c, transform, hit) == true);

            // A proxy left in the compound frame must not register against the moved compound
            Vector3 localPoint = new Vector3(3.0f, 0.0f, 0.0f);
            B3ShapeProxy stale = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in localPoint), 1, 0.1f);
            Assert.That(b3OverlapCompound(c, transform, stale) == false);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundOverlapChildTypes()
        {
            // One child of every type, spaced far enough apart that a hit names the type it came from.
            // Hull and mesh children add a child transform underneath the compound transform.
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3MeshData md = b3CreateBoxMesh(b3Vec3_zero, new Vector3(0.5f, 0.5f, 0.5f), false);

            B3CompoundCapsuleDef capsule = new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(-10.0f, 0.0f, 0.0f),
                    center2 = new Vector3(-9.0f, 0.0f, 0.0f),
                    radius = 0.25f,
                },
                material = mat,
            };
            B3CompoundHullDef hull = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.25f * B3_PI) },
                material = mat,
            };
            B3CompoundMeshDef mesh = new B3CompoundMeshDef
            {
                meshData = md,
                transform = new B3Transform
                {
                    p = new Vector3(10.0f, 0.0f, 0.0f),
                    q = b3MakeQuatFromAxisAngle(b3Vec3_axisY, 0.5f * B3_PI),
                },
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            };
            B3CompoundSphereDef sphere = new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(20.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            };

            B3CompoundDef def = new B3CompoundDef
            {
                capsules = new[] { capsule },
                capsuleCount = 1,
                hulls = new[] { hull },
                hullCount = 1,
                meshes = new[] { mesh },
                meshCount = 1,
                spheres = new[] { sphere },
                sphereCount = 1,
            };
            B3CompoundData c = b3CreateCompound(def);

            B3Transform transform = new B3Transform
            {
                p = new Vector3(100.0f, 200.0f, 300.0f),
                q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI),
            };

            // Points sitting on or inside each child, then carried out to world space
            Span<Vector3> localPoints = [new Vector3(-9.5f, 0.0f, 0.0f), Vector3.Zero, new Vector3(10.0f, 0.45f, 0.0f), new Vector3(20.0f, 0.0f, 0.0f)];

            for (int i = 0; i < 4; ++i)
            {
                Vector3 worldPoint = b3TransformPoint(transform, localPoints[i]);
                B3ShapeProxy proxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in worldPoint), 1, 0.1f);
                Assert.That(b3OverlapCompound(c, transform, proxy) == true);
            }

            // A gap between the hull and the mesh
            Vector3 gapPoint = b3TransformPoint(transform, new Vector3(5.0f, 0.0f, 0.0f));
            B3ShapeProxy gap = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in gapPoint), 1, 0.1f);
            Assert.That(b3OverlapCompound(c, transform, gap) == false);

            b3DestroyCompound(c);
            b3DestroyMesh(md);
        }

        [Test]
        public static void CompoundOverlapSegmentProxy()
        {
            // A multi point proxy has to be carried into the compound frame point by point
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
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            B3Transform transform = new B3Transform
            {
                p = new Vector3(-40.0f, 15.0f, 7.0f),
                q = b3MakeQuatFromAxisAngle(b3Vec3_axisY, 0.5f * B3_PI),
            };

            // Segment that stays inside the gap
            Span<Vector3> inGap = [b3TransformPoint(transform, new Vector3(-1.0f, 0.0f, 0.0f)), b3TransformPoint(transform, new Vector3(1.0f, 0.0f, 0.0f))];
            B3ShapeProxy gap = new B3ShapeProxy(inGap, 2, 0.25f);
            Assert.That(b3OverlapCompound(c, transform, gap) == false);

            // Same segment stretched until one end reaches the second sphere
            Span<Vector3> reaching = [b3TransformPoint(transform, new Vector3(-1.0f, 0.0f, 0.0f)), b3TransformPoint(transform, new Vector3(2.9f, 0.0f, 0.0f))];
            B3ShapeProxy hit = new B3ShapeProxy(reaching, 2, 0.25f);
            Assert.That(b3OverlapCompound(c, transform, hit) == true);

            b3DestroyCompound(c);
        }

        public static bool QueryCallback(B3CompoundData compound, int childIndex, object context)
        {
            QueryAccumulator acc = (QueryAccumulator)context;
            if (acc.count < (int)((ulong)(8 * sizeof(int)) / (ulong)sizeof(int)))
            {
                acc.childIndices[acc.count++] = childIndex;
            }
            if (acc.stopAfter >= 0 && acc.count >= acc.stopAfter)
            {
                return false;
            }
            return true;
        }

        [Test]
        public static void CompoundQuery()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-10.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }, new B3CompoundSphereDef { sphere = new B3Sphere { radius = 0.5f }, material = mat }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(10.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            }];
            B3CompoundDef def = new B3CompoundDef { spheres = spheres, sphereCount = 3 };
            B3CompoundData c = b3CreateCompound(def);

            // Tight box around the middle sphere. Only it should be reported.
            B3AABB middle = new B3AABB { lowerBound = new Vector3(-1.0f, -1.0f, -1.0f), upperBound = new Vector3(1.0f, 1.0f, 1.0f) };
            QueryAccumulator acc = new QueryAccumulator { stopAfter = -1 };
            b3QueryCompound(c, middle, QueryCallback, acc);
            Assert.That(acc.count == 1);
            Assert.That(acc.childIndices[0] == 1);

            // Wide box overlapping all three; early-exit after the first reported child.
            B3AABB wide = new B3AABB
            {
                lowerBound = new Vector3(-20.0f, -1.0f, -1.0f),
                upperBound = new Vector3(20.0f, 1.0f, 1.0f),
            };
            QueryAccumulator stop = new QueryAccumulator { stopAfter = 1 };
            b3QueryCompound(c, wide, QueryCallback, stop);
            Assert.That(stop.count == 1);

            // Without early-exit, all three are visited.
            QueryAccumulator all = new QueryAccumulator { stopAfter = -1 };
            b3QueryCompound(c, wide, QueryCallback, all);
            Assert.That(all.count == 3);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundMover()
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Two boxes side-by-side along X, gap of 1 between them.
            B3CompoundHullDef[] hulls = [new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(-1.0f, 0.0f, 0.0f), q = b3Quat_identity },
                material = mat,
            }, new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(1.0f, 0.0f, 0.0f), q = b3Quat_identity },
                material = mat,
            }];
            B3CompoundDef def = new B3CompoundDef { hulls = hulls, hullCount = 2 };
            B3CompoundData c = b3CreateCompound(def);

            // Small capsule mover sitting on top of the boxes, low enough to penetrate both.
            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-1.0f, 0.6f, 0.0f),
                center2 = new Vector3(1.0f, 0.6f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult[] planes = new B3PlaneResult[8];
            int planeCount = b3CollideMoverAndCompound(planes, 8, c, mover);

            // Both boxes contribute at least one plane each; the +Y face of each box
            // should produce a plane whose normal points roughly +Y in compound space.
            Assert.That(planeCount >= 2);

            int upPlanes = 0;
            for (int i = 0; i < planeCount; ++i)
            {
                if (planes[i].plane.normal.Y > 0.9f)
                {
                    upPlanes += 1;
                }
            }
            Assert.That(upPlanes >= 2);

            // Capacity cap is honored: ask for 1 and the call must not exceed it.
            B3PlaneResult[] one = new B3PlaneResult[1];
            int capped = b3CollideMoverAndCompound(one, 1, c, mover);
            Assert.That(capped <= 1);

            b3DestroyCompound(c);
        }

        [Test]
        public static void CompoundMoverRotatedChild()
        {
            // The child solves the mover in its own frame, so the plane it returns has to be carried
            // back into the compound frame before the caller sees it.
            B3SurfaceMaterial mat = MakeMaterial(0.25f, 77);
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Quarter turn about z, so the compound space top face is a side face of the hull
            B3CompoundHullDef hull = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI) },
                material = mat,
            };
            B3CompoundDef def = new B3CompoundDef { hulls = new[] { hull }, hullCount = 1 };
            B3CompoundData c = b3CreateCompound(def);

            B3Capsule mover = new B3Capsule
            {
                center1 = new Vector3(-0.1f, 0.6f, 0.0f),
                center2 = new Vector3(0.1f, 0.6f, 0.0f),
                radius = 0.2f,
            };

            B3PlaneResult[] planes = new B3PlaneResult[8];
            int planeCount = b3CollideMoverAndCompound(planes, 8, c, mover);
            Assert.That(planeCount >= 1);

            Assert.That(planes[0].plane.normal.X, Is.InRange(-1e-3f, 1e-3f));
            Assert.That((planes[0].plane.normal.Y - 1.0f), Is.InRange(-1e-3f, 1e-3f));
            Assert.That(planes[0].plane.normal.Z, Is.InRange(-1e-3f, 1e-3f));
            Assert.That((planes[0].point.Y - 0.5f), Is.InRange(-1e-3f, 1e-3f));

            Assert.That(planes[0].childIndex == 0);
            ReadOnlySpan<B3SurfaceMaterial> table = b3GetCompoundMaterials(c);
            Assert.That(table[planes[0].materialIndex].userMaterialId == 77);

            b3DestroyCompound(c);
        }

        public static B3CompoundData BuildSerializableCompound(B3MeshData md)
        {
            B3SurfaceMaterial mat = b3DefaultSurfaceMaterial();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            B3CompoundCapsuleDef cap = new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(-2.0f, 0.0f, 0.0f),
                    center2 = new Vector3(-1.0f, 0.0f, 0.0f),
                    radius = 0.2f,
                },
                material = mat,
            };
            B3CompoundHullDef hull = new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(5.0f, 0.0f, 0.0f), q = b3Quat_identity },
                material = mat,
            };
            B3CompoundMeshDef mesh = new B3CompoundMeshDef
            {
                meshData = md,
                transform = new B3Transform { p = new Vector3(0.0f, 0.0f, 5.0f), q = b3Quat_identity },
                scale = new Vector3(1.0f, 1.0f, 1.0f),
                materials = new[] { mat },
                materialCount = 1,
            };
            B3CompoundSphereDef sph = new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-5.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat,
            };

            B3CompoundDef def = new B3CompoundDef
            {
                capsules = new[] { cap },
                capsuleCount = 1,
                hulls = new[] { hull },
                hullCount = 1,
                meshes = new[] { mesh },
                meshCount = 1,
                spheres = new[] { sph },
                sphereCount = 1,
            };
            return b3CreateCompound(def);
        }
    }
}
