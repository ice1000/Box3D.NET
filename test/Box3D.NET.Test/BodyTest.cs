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
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class BodyTest
    {
        /// <summary>
        /// Diagonal inertia with inverses that are exact in float, so tolerances stay tight.
        /// </summary>
        public static readonly B3Matrix3 kDiagInertia = new B3Matrix3
        {
            cx = new Vector3(2.0f, 0.0f, 0.0f),
            cy = new Vector3(0.0f, 4.0f, 0.0f),
            cz = new Vector3(0.0f, 0.0f, 8.0f),
        };

        public static B3MassData SphereBodyMass(ReadOnlySpan<Vector3> centers, int count, float radius, float density)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = density;

            for (int i = 0; i < count; ++i)
            {
                B3Sphere sphere = new B3Sphere { center = centers[i], radius = radius };
                b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
            }

            b3Body_ApplyMassFromShapes(bodyId);
            B3MassData massData = b3Body_GetMassData(bodyId);

            b3DestroyWorld(worldId);
            return massData;
        }

        /// <summary>
        /// One sphere far from the body origin. The center of mass lands on the sphere and the inertia about
        /// it must be the bare central inertia, with no trace of the offset.
        /// </summary>
        [Test]
        public static void FarSingleSphereMass()
        {
            float radius = 0.5f;
            float density = 1.0f;
            Vector3 center = new Vector3(100.0f, -50.0f, 75.0f);
            B3MassData md = SphereBodyMass(new ReadOnlySpan<Vector3>(in center), 1, radius, density);

            float mass = density * (4.0f / 3.0f) * B3_PI * radius * radius * radius;
            float central = 0.4f * mass * radius * radius;

            Assert.That((md.mass - mass), Is.InRange(-1e-4f, 1e-4f));

            Assert.That((md.center.X - center.X), Is.InRange(-1e-3f, 1e-3f));
            Assert.That((md.center.Y - center.Y), Is.InRange(-1e-3f, 1e-3f));
            Assert.That((md.center.Z - center.Z), Is.InRange(-1e-3f, 1e-3f));

            Assert.That((md.inertia.cx.X - central), Is.InRange(-1e-3f, 1e-3f));
            Assert.That((md.inertia.cy.Y - central), Is.InRange(-1e-3f, 1e-3f));
            Assert.That((md.inertia.cz.Z - central), Is.InRange(-1e-3f, 1e-3f));

            Assert.That(md.inertia.cy.X, Is.InRange(-1e-3f, 1e-3f));
            Assert.That(md.inertia.cz.X, Is.InRange(-1e-3f, 1e-3f));
            Assert.That(md.inertia.cz.Y, Is.InRange(-1e-3f, 1e-3f));
        }

        /// <summary>
        /// Eight equal spheres on the corners of a cube, the whole cube parked far from the body origin.
        /// The center of mass is the cube center and the products of inertia cancel by symmetry, so the
        /// tensor stays diagonal no matter how far out the cube sits.
        /// </summary>
        [Test]
        public static void FarCubeSphereMass()
        {
            float radius = 0.5f;
            float density = 1.0f;
            float h = 1.0f;
            Vector3 p = new Vector3(100.0f, 100.0f, 100.0f);

            B3FixedArray8<Vector3> centers = default;
            int k = 0;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        centers[k++] = new Vector3(p.X + sx * h, p.Y + sy * h, p.Z + sz * h);
                    }
                }
            }

            B3MassData md = SphereBodyMass(centers, 8, radius, density);

            float mass = density * (4.0f / 3.0f) * B3_PI * radius * radius * radius;
            float totalMass = 8.0f * mass;

            // Per sphere central inertia summed, plus the parallel axis term for each corner offset
            // (dy^2 + dz^2) = (h^2 + h^2) about every axis.
            float diag = 8.0f * 0.4f * mass * radius * radius + 16.0f * mass * h * h;

            Assert.That((md.mass - totalMass), Is.InRange(-1e-3f, 1e-3f));

            Assert.That((md.center.X - p.X), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((md.center.Y - p.Y), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((md.center.Z - p.Z), Is.InRange(-1e-2f, 1e-2f));

            Assert.That((md.inertia.cx.X - diag), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((md.inertia.cy.Y - diag), Is.InRange(-1e-2f, 1e-2f));
            Assert.That((md.inertia.cz.Z - diag), Is.InRange(-1e-2f, 1e-2f));

            Assert.That(md.inertia.cy.X, Is.InRange(-1e-2f, 1e-2f));
            Assert.That(md.inertia.cz.X, Is.InRange(-1e-2f, 1e-2f));
            Assert.That(md.inertia.cz.Y, Is.InRange(-1e-2f, 1e-2f));
        }

        /// <summary>
        /// Shapes added with updateBodyMass = false defer the mass update, which is also the only place
        /// body extents are computed. A body that reaches the solver with minExtent == B3_HUGE never passes
        /// the continuous collision gate. The dirty mass flag must track the deferral, and both
        /// ApplyMassFromShapes and SetMassData must leave finite extents behind.
        /// </summary>
        [Test]
        public static void DeferredMassExtents()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.updateBodyMass = false;

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };

            // Deferred create leaves mass and extents untouched but marks the body dirty.
            B3BodyId applyId = b3CreateBody(worldId, bodyDef);
            b3CreateSphereShape(applyId, shapeDef, new Span<B3Sphere>(ref sphere));

            B3World world = b3GetWorld(applyId.world0);
            B3Body applyBody = b3GetBodyFullId(world, applyId);
            ref B3BodySim applySim = ref b3GetBodySim(world, applyBody);

            Assert.That((applyBody.flags & (uint)B3BodyFlags.b3_dirtyMass) != 0);
            Assert.That(applySim.minExtent == (1.0e5f * b3GetLengthUnitsPerMeter()));

            // ApplyMassFromShapes computes extents and clears the flag.
            b3Body_ApplyMassFromShapes(applyId);
            Assert.That((applyBody.flags & (uint)B3BodyFlags.b3_dirtyMass) == 0);
            Assert.That(applySim.minExtent < (1.0e5f * b3GetLengthUnitsPerMeter()));

            // SetMassData alone must also produce finite extents and clear the flag (the issue #35 repro).
            B3BodyId massId = b3CreateBody(worldId, bodyDef);
            b3CreateSphereShape(massId, shapeDef, new Span<B3Sphere>(ref sphere));

            B3Body massBody = b3GetBodyFullId(world, massId);
            ref B3BodySim massSim = ref b3GetBodySim(world, massBody);
            Assert.That((massBody.flags & (uint)B3BodyFlags.b3_dirtyMass) != 0);

            B3Matrix3 inertia = new B3Matrix3
            {
                cx = new Vector3(0.2f, 0.0f, 0.0f),
                cy = new Vector3(0.0f, 0.2f, 0.0f),
                cz = new Vector3(0.0f, 0.0f, 0.2f),
            };
            B3MassData massData = new B3MassData { mass = 2.0f, center = Vector3.Zero, inertia = inertia };
            b3Body_SetMassData(massId, massData);

            Assert.That((massBody.flags & (uint)B3BodyFlags.b3_dirtyMass) == 0);
            Assert.That(massSim.minExtent < (1.0e5f * b3GetLengthUnitsPerMeter()));

            b3DestroyWorld(worldId);
        }

        public static bool HasGyroscopicTorque(B3BodyId bodyId)
        {
            B3World world = b3GetWorld(bodyId.world0);
            B3Body body = b3GetBodyFullId(world, bodyId);
            return (body.flags & (uint)B3BodyFlags.b3_enableGyroscopicTorque) != 0;
        }

        [Test]
        public static void SetMassDataRoundTrip()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(5.0f, -3.0f, 2.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            Vector3 center = new Vector3(0.1f, 0.2f, 0.3f);
            B3MassData massData = new B3MassData { mass = 3.0f, center = center, inertia = kDiagInertia };
            b3Body_SetMassData(bodyId, massData);

            Assert.That((b3Body_GetMass(bodyId) - 3.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((b3Body_GetInverseMass(bodyId) - 1.0f / 3.0f), Is.InRange(-1e-6f, 1e-6f));

            B3MassData md = b3Body_GetMassData(bodyId);
            Assert.That((md.mass - 3.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.center.X - center.X), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.center.Y - center.Y), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.center.Z - center.Z), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cx.X - 2.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cy.Y - 4.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cz.Z - 8.0f), Is.InRange(-1e-6f, 1e-6f));

            Vector3 localCenter = b3Body_GetLocalCenter(bodyId);
            Assert.That((localCenter.X - center.X), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localCenter.Y - center.Y), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localCenter.Z - center.Z), Is.InRange(-1e-6f, 1e-6f));

            B3Matrix3 localInertia = b3Body_GetLocalRotationalInertia(bodyId);
            Assert.That((localInertia.cx.X - 2.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localInertia.cy.Y - 4.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localInertia.cz.Z - 8.0f), Is.InRange(-1e-6f, 1e-6f));

            // Identity rotation, so the world inverse inertia is just the local inverse: diag(1/2, 1/4, 1/8).
            B3Matrix3 invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            Assert.That((invWorld.cx.X - 0.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((invWorld.cy.Y - 0.25f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((invWorld.cz.Z - 0.125f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That(invWorld.cy.X, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(invWorld.cz.X, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(invWorld.cx.Y, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(invWorld.cz.Y, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(invWorld.cx.Z, Is.InRange(-1e-5f, 1e-5f));
            Assert.That(invWorld.cy.Z, Is.InRange(-1e-5f, 1e-5f));

            // World center of mass is the body origin plus the local center under identity rotation.
            B3Pos worldCenter = b3Body_GetWorldCenter(bodyId);
            Assert.That((worldCenter.X - (5.0f + center.X)), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((worldCenter.Y - (-3.0f + center.Y)), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((worldCenter.Z - (2.0f + center.Z)), Is.InRange(-1e-5f, 1e-5f));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The world inverse inertia must be the local inverse rotated into world space. A 90 degree turn about
        /// z swaps the x and y principal moments, so diag(1/2, 1/4, 1/8) becomes diag(1/4, 1/2, 1/8). This is the
        /// regression guard: before SetMassData rotated the tensor it left the world inverse inertia stale.
        /// </summary>
        [Test]
        public static void SetMassDataWorldInertiaRotated()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.rotation = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3MassData massData = new B3MassData { mass = 1.0f, center = Vector3.Zero, inertia = kDiagInertia };
            b3Body_SetMassData(bodyId, massData);

            // The local inertia is stored untouched by the world transform.
            B3Matrix3 localInertia = b3Body_GetLocalRotationalInertia(bodyId);
            Assert.That((localInertia.cx.X - 2.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localInertia.cy.Y - 4.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localInertia.cz.Z - 8.0f), Is.InRange(-1e-6f, 1e-6f));

            B3Matrix3 invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            Assert.That((invWorld.cx.X - 0.25f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((invWorld.cy.Y - 0.5f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((invWorld.cz.Z - 0.125f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That(invWorld.cy.X, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(invWorld.cz.X, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(invWorld.cx.Y, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(invWorld.cz.Y, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(invWorld.cx.Z, Is.InRange(-1e-4f, 1e-4f));
            Assert.That(invWorld.cy.Z, Is.InRange(-1e-4f, 1e-4f));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Fixed rotation zeroes only the inverse inertia. The caller's tensor survives so unlocking restores it
        /// without recomputing mass from the shapes.
        /// </summary>
        [Test]
        public static void SetMassDataFixedRotation()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.fixedRotation = true;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3MassData massData = new B3MassData { mass = 5.0f, center = Vector3.Zero, inertia = kDiagInertia };
            b3Body_SetMassData(bodyId, massData);

            Assert.That((b3Body_GetMass(bodyId) - 5.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((b3Body_GetInverseMass(bodyId) - 0.2f), Is.InRange(-1e-6f, 1e-6f));

            B3Matrix3 localInertia = b3Body_GetLocalRotationalInertia(bodyId);
            Assert.That((localInertia.cx.X - 2.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localInertia.cy.Y - 4.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((localInertia.cz.Z - 8.0f), Is.InRange(-1e-6f, 1e-6f));

            B3Matrix3 invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            Assert.That(invWorld.cx.X, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(invWorld.cy.Y, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(invWorld.cz.Z, Is.InRange(-1e-6f, 1e-6f));

            B3MassData md = b3Body_GetMassData(bodyId);
            Assert.That((md.inertia.cx.X - 2.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cy.Y - 4.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cz.Z - 8.0f), Is.InRange(-1e-6f, 1e-6f));

            // The tensor is anisotropic but the body cannot rotate
            Assert.That(HasGyroscopicTorque(bodyId) == false);

            b3Body_SetFixedRotation(bodyId, false);
            Assert.That(b3Body_IsFixedRotation(bodyId) == false);

            Assert.That((b3Body_GetMass(bodyId) - 5.0f), Is.InRange(-1e-6f, 1e-6f));

            invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            Assert.That((invWorld.cx.X - 0.5f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((invWorld.cy.Y - 0.25f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((invWorld.cz.Z - 0.125f), Is.InRange(-1e-6f, 1e-6f));

            md = b3Body_GetMassData(bodyId);
            Assert.That((md.inertia.cx.X - 2.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cy.Y - 4.0f), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((md.inertia.cz.Z - 8.0f), Is.InRange(-1e-6f, 1e-6f));

            Assert.That(HasGyroscopicTorque(bodyId));

            b3Body_SetFixedRotation(bodyId, true);
            Assert.That(b3Body_IsFixedRotation(bodyId));

            invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            Assert.That(invWorld.cx.X, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(invWorld.cy.Y, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(invWorld.cz.Z, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(HasGyroscopicTorque(bodyId) == false);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Zero inverse inertia only stops impulses from changing the spin, so every path that writes angular
        /// velocity directly has to drop it or the body spins forever.
        /// </summary>
        [Test]
        public static void FixedRotationRejectsSpin()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeCubeHull(0.5f);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.fixedRotation = true;
            bodyDef.angularVelocity = new Vector3(0.0f, 5.0f, 0.0f);
            B3BodyId dynamicId = b3CreateBody(worldId, bodyDef);
            b3CreateHullShape(dynamicId, shapeDef, box.@base);

            Assert.That(b3Length(b3Body_GetAngularVelocity(dynamicId)) == 0.0f);

            bodyDef.type = B3BodyType.b3_kinematicBody;
            bodyDef.angularVelocity = b3Vec3_zero;
            bodyDef.position = new Vector3(4.0f, 0.0f, 0.0f);
            B3BodyId kinematicId = b3CreateBody(worldId, bodyDef);
            b3CreateHullShape(kinematicId, shapeDef, box.@base);

            B3WorldTransform target = new B3WorldTransform { p = new Vector3(4.0f, 1.0f, 0.0f), q = b3MakeQuatFromAxisAngle(b3Vec3_axisY, 1.0f) };
            b3Body_SetTargetTransform(kinematicId, target, 1.0f / 60.0f, true);
            Assert.That(b3Length(b3Body_GetAngularVelocity(kinematicId)) == 0.0f);
            Assert.That(b3Length(b3Body_GetLinearVelocity(kinematicId)) > 0.0f);

            b3Body_SetType(kinematicId, B3BodyType.b3_dynamicBody);
            Assert.That(b3Length(b3Body_GetAngularVelocity(kinematicId)) == 0.0f);

            for (int i = 0; i < 10; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            Assert.That(b3Length(b3Body_GetRotation(dynamicId).v) == 0.0f);
            Assert.That(b3Length(b3Body_GetRotation(kinematicId).v) == 0.0f);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Zero mass and a zero tensor have zero determinant, so the inverses must collapse to zero rather than
        /// divide by it.
        /// </summary>
        [Test]
        public static void SetMassDataZeroMass()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3MassData massData = new B3MassData { mass = 0.0f, center = Vector3.Zero, inertia = b3Mat3_zero };
            b3Body_SetMassData(bodyId, massData);

            Assert.That(b3Body_GetInverseMass(bodyId), Is.InRange(-1e-6f, 1e-6f));

            B3Matrix3 localInertia = b3Body_GetLocalRotationalInertia(bodyId);
            Assert.That(localInertia.cx.X, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(localInertia.cy.Y, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(localInertia.cz.Z, Is.InRange(-1e-6f, 1e-6f));

            B3Matrix3 invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            Assert.That(invWorld.cx.X, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(invWorld.cy.Y, Is.InRange(-1e-6f, 1e-6f));
            Assert.That(invWorld.cz.Z, Is.InRange(-1e-6f, 1e-6f));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The stored linear velocity tracks the center of mass. Moving the center picks a different material
        /// point, so a spinning body must have its velocity re-referenced by omega x (newCenter - oldCenter),
        /// otherwise the mass edit silently injects or drains kinetic energy. Under identity rotation the world
        /// shift equals the supplied local center, keeping the expected values exact in float.
        /// </summary>
        [Test]
        public static void SetMassDataConsistentVelocity()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(7.0f, 1.0f, -4.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            // Spin about the origin center, then shift the center of mass off the origin.
            Vector3 omega = new Vector3(1.0f, 2.0f, 4.0f);
            b3Body_SetLinearVelocity(bodyId, new Vector3(1.0f, -2.0f, 3.0f));
            b3Body_SetAngularVelocity(bodyId, omega);

            Vector3 center = new Vector3(0.5f, 0.25f, 0.125f);
            B3MassData massData = new B3MassData { mass = 3.0f, center = center, inertia = kDiagInertia };
            b3Body_SetMassData(bodyId, massData);

            // omega x center = ( 2*0.125 - 4*0.25, 4*0.5 - 1*0.125, 1*0.25 - 2*0.5 ) = ( -0.75, 1.875, -0.75 )
            Vector3 v = b3Body_GetLinearVelocity(bodyId);
            Assert.That((v.X - (1.0f - 0.75f)), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((v.Y - (-2.0f + 1.875f)), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((v.Z - (3.0f - 0.75f)), Is.InRange(-1e-6f, 1e-6f));

            // Only the reference point moved, the angular velocity is untouched.
            Vector3 w = b3Body_GetAngularVelocity(bodyId);
            Assert.That((w.X - omega.X), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((w.Y - omega.Y), Is.InRange(-1e-6f, 1e-6f));
            Assert.That((w.Z - omega.Z), Is.InRange(-1e-6f, 1e-6f));

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Extents bound the shapes about the center of mass, per axis. An offset shape must count its
        /// offset, not just its own size.
        /// </summary>
        [Test]
        public static void ShapeExtents()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;

            // Kinematic bodies measure from the body origin
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_kinematicBody;

            B3BodyId capsuleId = b3CreateBody(worldId, bodyDef);
            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(-2.0f, 0.0f, 0.0f),
                center2 = new Vector3(-1.0f, 0.0f, 0.0f),
                radius = 0.2f,
            };
            b3CreateCapsuleShape(capsuleId, shapeDef, new Span<B3Capsule>(ref capsule));

            Vector3 maxExtent = b3Body_GetMaxExtent(capsuleId);
            Assert.That((maxExtent.X - 2.2f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((maxExtent.Y - 0.2f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((maxExtent.Z - 0.2f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((b3Body_GetMinExtent(capsuleId) - 0.2f), Is.InRange(-1e-5f, 1e-5f));

            B3BodyId sphereId = b3CreateBody(worldId, bodyDef);
            B3Sphere sphere = new B3Sphere { center = new Vector3(1.0f, 2.0f, 3.0f), radius = 0.5f };
            b3CreateSphereShape(sphereId, shapeDef, new Span<B3Sphere>(ref sphere));

            maxExtent = b3Body_GetMaxExtent(sphereId);
            Assert.That((maxExtent.X - 1.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((maxExtent.Y - 2.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((maxExtent.Z - 3.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((b3Body_GetMinExtent(sphereId) - 0.5f), Is.InRange(-1e-5f, 1e-5f));

            // Dynamic bodies measure from the center of mass. A light sphere hung off a cube pulls the
            // center toward it, so the far side of the sphere is the widest point.
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId cubeId = b3CreateBody(worldId, bodyDef);
            B3BoxHull cube = b3MakeCubeHull(0.5f);
            b3CreateHullShape(cubeId, shapeDef, cube.@base);
            B3Sphere offsetSphere = new B3Sphere { center = new Vector3(1.0f, 0.0f, 0.0f), radius = 0.2f };
            b3CreateSphereShape(cubeId, shapeDef, new Span<B3Sphere>(ref offsetSphere));

            Vector3 localCenter = b3Body_GetLocalCenter(cubeId);
            Assert.That(0.0f < localCenter.X && localCenter.X < 0.5f);

            maxExtent = b3Body_GetMaxExtent(cubeId);
            Assert.That((maxExtent.X - (1.2f - localCenter.X)), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((maxExtent.Y - 0.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((maxExtent.Z - 0.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((b3Body_GetMinExtent(cubeId) - 0.2f), Is.InRange(-1e-5f, 1e-5f));

            Vector3 originExtent = b3Body_GetMaxExtentOrigin(cubeId);
            Assert.That((originExtent.X - 1.2f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((originExtent.Y - 0.5f), Is.InRange(-1e-5f, 1e-5f));
            Assert.That((originExtent.Z - 0.5f), Is.InRange(-1e-5f, 1e-5f));

            // A mesh has no mass, so the sphere alone places the center at x = 1 and the far edge of the
            // mesh at x = -3 is four units out.
            Vector3[] vertices = [new Vector3(-3.0f, 0.0f, -1.0f), new Vector3(-2.0f, 0.0f, 1.0f), new Vector3(-1.0f, 0.0f, -1.0f), new Vector3(1.0f, 0.0f, -1.0f), new Vector3(2.0f, 0.0f, 1.0f), new Vector3(3.0f, 0.0f, -1.0f)];
            int[] indices = [0, 1, 2, 3, 4, 5];
            B3MeshDef meshDef = default;
            meshDef.vertices = vertices;
            meshDef.stride = (ulong)Unsafe.SizeOf<Vector3>();
            meshDef.indices = indices;
            meshDef.vertexCount = 6;
            meshDef.triangleCount = 2;
            B3MeshData mesh = b3CreateMesh(meshDef, default, 0);

            B3BodyId meshId = b3CreateBody(worldId, bodyDef);
            b3CreateSphereShape(meshId, shapeDef, new Span<B3Sphere>(ref offsetSphere));
            b3CreateMeshShape(meshId, shapeDef, mesh, new Vector3(1.0f, 1.0f, 1.0f));

            localCenter = b3Body_GetLocalCenter(meshId);
            Assert.That((localCenter.X - 1.0f), Is.InRange(-1e-5f, 1e-5f));

            maxExtent = b3Body_GetMaxExtent(meshId);
            Assert.That((maxExtent.X - 4.0f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((maxExtent.Y - 0.2f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((maxExtent.Z - 1.0f), Is.InRange(-1e-4f, 1e-4f));
            Assert.That((b3Body_GetMinExtent(meshId) - 0.2f), Is.InRange(-1e-5f, 1e-5f));

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
        }

        [Test]
        public static void CompoundInertiaConsistency()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.rotation = b3MakeQuatFromAxisAngle(b3Normalize(new Vector3(0.3f, -0.8f, 0.5f)), 1.3f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull boxA = b3MakeOffsetBoxHull(0.5f, 0.25f, 0.5f, new Vector3(1.0f, 1.0f, 0.0f));
            B3BoxHull boxB = b3MakeOffsetBoxHull(0.3f, 0.6f, 0.2f, new Vector3(-0.8f, -0.4f, 0.3f));
            b3CreateHullShape(bodyId, shapeDef, boxA.@base);
            b3CreateHullShape(bodyId, shapeDef, boxB.@base);
            b3Body_ApplyMassFromShapes(bodyId);

            B3Matrix3 local = b3Body_GetLocalRotationalInertia(bodyId);
            Assert.That(b3AbsFloat(local.cy.X) > 0.1f);

            B3Matrix3 r = b3MakeMatrixFromQuat(bodyDef.rotation);
            B3Matrix3 world = b3MulMM(b3MulMM(r, local), b3Transpose(r));
            B3Matrix3 invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            B3Matrix3 product = b3MulMM(invWorld, world);

            Assert.That((product.cx.X - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That((product.cy.Y - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That((product.cz.Z - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cx.Y, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cx.Z, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cy.X, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cy.Z, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cz.X, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cz.Y, Is.InRange(-1.0e-4f, 1.0e-4f));

            B3Quat q2 = b3MakeQuatFromAxisAngle(b3Normalize(new Vector3(-1.0f, 0.2f, 0.4f)), -2.1f);
            b3Body_SetTransform(bodyId, b3Body_GetPosition(bodyId), q2);
            r = b3MakeMatrixFromQuat(q2);
            world = b3MulMM(b3MulMM(r, local), b3Transpose(r));
            invWorld = b3Body_GetWorldInverseRotationalInertia(bodyId);
            product = b3MulMM(invWorld, world);
            Assert.That((product.cx.X - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That((product.cy.Y - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That((product.cz.Z - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cy.X, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(product.cz.Y, Is.InRange(-1.0e-4f, 1.0e-4f));

            b3DestroyWorld(worldId);
        }

        public static B3BodyId CreateSpinningHullBody(B3WorldId worldId, float x, B3HullData hull)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position.X = x;
            bodyDef.rotation = b3MakeQuatFromAxisAngle(b3Normalize(new Vector3(0.3f, -0.8f, 0.5f)), 1.3f);
            bodyDef.angularVelocity = new Vector3(1.0f, -2.0f, 3.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(bodyId, shapeDef, hull);
            return bodyId;
        }

        /// <summary>
        /// Bodies within the isotropic tolerance skip the gyroscopic solve, so in free flight the world
        /// angular velocity is untouched. Anisotropic bodies precess.
        /// </summary>
        [Test]
        public static void IsotropicInertiaTolerance()
        {
            Vector3 w0 = new Vector3(1.0f, -2.0f, 3.0f);

            B3HullData rock = b3CreateRock(0.5f);
            B3HullData complex = b3CreateComplexHull(0.5f);
            B3BoxHull cube = b3MakeCubeHull(0.5f);
            B3Transform cubeTransform = new B3Transform
            {
                p = b3Vec3_zero,
                q = b3MakeQuatFromAxisAngle(b3Normalize(new Vector3(1.0f, 2.0f, 3.0f)), 0.7f),
            };
            B3BoxHull rotatedCube = b3MakeTransformedBoxHull(0.5f, 0.5f, 0.5f, cubeTransform);
            B3BoxHull plank = b3MakeBoxHull(0.5f, 1.0f, 0.25f);

            {
                B3WorldDef worldDef = b3DefaultWorldDef();
                worldDef.gravity = b3Vec3_zero;
                B3WorldId worldId = b3CreateWorld(worldDef);

                B3BodyId rockId = CreateSpinningHullBody(worldId, 0.0f, rock);
                B3BodyId complexId = CreateSpinningHullBody(worldId, 5.0f, complex);
                B3BodyId cubeId = CreateSpinningHullBody(worldId, 10.0f, cube.@base);
                B3BodyId rotatedCubeId = CreateSpinningHullBody(worldId, 15.0f, rotatedCube.@base);
                B3BodyId plankId = CreateSpinningHullBody(worldId, 20.0f, plank.@base);

                Assert.That(HasGyroscopicTorque(rockId) == false);
                Assert.That(HasGyroscopicTorque(complexId) == false);
                Assert.That(HasGyroscopicTorque(cubeId) == false);
                Assert.That(HasGyroscopicTorque(rotatedCubeId) == false);
                Assert.That(HasGyroscopicTorque(plankId));

                for (int i = 0; i < 10; ++i)
                {
                    b3World_Step(worldId, 1.0f / 60.0f, 4);
                }

                Vector3 w = b3Body_GetAngularVelocity(rockId);
                Assert.That(w.X == w0.X && w.Y == w0.Y && w.Z == w0.Z);
                w = b3Body_GetAngularVelocity(complexId);
                Assert.That(w.X == w0.X && w.Y == w0.Y && w.Z == w0.Z);
                w = b3Body_GetAngularVelocity(rotatedCubeId);
                Assert.That(w.X == w0.X && w.Y == w0.Y && w.Z == w0.Z);
                w = b3Body_GetAngularVelocity(plankId);
                Assert.That(b3Length(b3Sub(w, w0)) > 0.01f);

                b3Body_SetFixedRotation(plankId, true);
                Assert.That(HasGyroscopicTorque(plankId) == false);

                // Gyroscopic torque stays off until a mass update proves the body anisotropic
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position.X = 25.0f;
                bodyDef.angularVelocity = w0;
                B3BodyId emptyId = b3CreateBody(worldId, bodyDef);
                Assert.That(HasGyroscopicTorque(emptyId) == false);

                bodyDef.position.X = 30.0f;
                B3BodyId deferredId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.updateBodyMass = false;
                b3CreateHullShape(deferredId, shapeDef, plank.@base);
                Assert.That(HasGyroscopicTorque(deferredId) == false);

                b3Body_ApplyMassFromShapes(deferredId);
                Assert.That(HasGyroscopicTorque(deferredId));

                b3DestroyWorld(worldId);
            }

            {
                B3WorldDef worldDef = b3DefaultWorldDef();
                worldDef.gravity = b3Vec3_zero;
                worldDef.isotropicInertiaTolerance = 0.0f;
                B3WorldId worldId = b3CreateWorld(worldDef);

                B3BodyId rockId = CreateSpinningHullBody(worldId, 0.0f, rock);
                B3BodyId cubeId = CreateSpinningHullBody(worldId, 10.0f, cube.@base);

                Assert.That(HasGyroscopicTorque(rockId));
                Assert.That(HasGyroscopicTorque(cubeId) == false);

                for (int i = 0; i < 10; ++i)
                {
                    b3World_Step(worldId, 1.0f / 60.0f, 4);
                }

                Vector3 w = b3Body_GetAngularVelocity(rockId);
                Assert.That(b3Length(b3Sub(w, w0)) > 0.001f);

                b3DestroyWorld(worldId);
            }

            b3DestroyHull(rock);
            b3DestroyHull(complex);
        }

        /// <summary>
        /// A body move index is only valid until the next step clears the move events. A body that leaves
        /// the awake set keeps its index, so putting it to sleep later must not touch another body's event.
        /// </summary>
        [Test]
        public static void StaleMoveIndexSleep()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            const int e_count = 16;

            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            B3FixedArray16<B3BodyId> bodyIds = default;
            for (int i = 0; i < e_count; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(2.0f * i, 10.0f, 0.0f);
                bodyIds[i] = b3CreateBody(worldId, bodyDef);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                b3CreateSphereShape(bodyIds[i], shapeDef, new Span<B3Sphere>(ref sphere));
            }

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            // Disable/enable leaves an index that now belongs to another body
            b3Body_Disable(bodyIds[0]);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            b3Body_Enable(bodyIds[0]);
            b3Body_SetAwake(bodyIds[0], false);
            Assert.That(b3Body_IsAwake(bodyIds[0]) == false);

            B3BodyEvents events = b3World_GetBodyEvents(worldId);
            Assert.That(events.moveCount == e_count - 1);
            for (int i = 0; i < events.moveCount; ++i)
            {
                Assert.That(events.moveEvents[i].fellAsleep == false);
            }

            // Disable/enable leaves an index past the end of the events
            b3Body_Disable(bodyIds[15]);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            b3Body_Enable(bodyIds[15]);
            b3Body_SetAwake(bodyIds[15], false);
            Assert.That(b3Body_IsAwake(bodyIds[15]) == false);

            // A zero time step clears the events without assigning new indices
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            b3World_Step(worldId, 0.0f, 4);
            b3Body_SetAwake(bodyIds[1], false);
            Assert.That(b3Body_IsAwake(bodyIds[1]) == false);
            Assert.That(b3World_GetBodyEvents(worldId).moveCount == 0);

            b3DestroyWorld(worldId);
        }
    }
}
