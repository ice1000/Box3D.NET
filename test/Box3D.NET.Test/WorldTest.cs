// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Threads;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3WorldHashes;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Benchmarks;
using static Box3D.NET.Shared.OverflowColor;
using static Box3D.NET.Test.MaterialIds;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class WorldTest
    {
        public const int BODY_COUNT = 10;
        public const int WORLD_COUNT = B3_MAX_WORLDS / 2;

        /// <summary>
        /// No context pointer on mixing callbacks, so capture through file scope
        /// </summary>
        public static MaterialCapture materialCapture;

        /// <summary>
        /// This is a simple example of building and running a simulation
        /// using Box3D. Here we create a large ground box and a small dynamic
        /// box.
        /// There are no graphics for this example. Box3D is meant to be used
        /// with your rendering engine in your game engine.
        /// </summary>
        [Test]
        public static void HelloWorld()
        {
            // Construct a world object, which will hold and simulate the rigid bodies.
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, -10.0f, 0.0f);

            B3WorldId worldId = b3CreateWorld(worldDef);
            Assert.That(b3World_IsValid(worldId));

            // Define the ground body.
            B3BodyDef groundBodyDef = b3DefaultBodyDef();
            groundBodyDef.position = new Vector3(0.0f, -10.0f, 0.0f);

            // Call the body factory which allocates memory for the ground body
            // from a pool and creates the ground box shape (also from a pool).
            // The body is also added to the world.
            B3BodyId groundId = b3CreateBody(worldId, groundBodyDef);
            Assert.That(b3Body_IsValid(groundId));

            // Define the ground box shape. The extents are the half-widths of the box.
            B3BoxHull groundBox = b3MakeBoxHull(50.0f, 10.0f, 50.0f);

            // Add the box shape to the ground body.
            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

            // Define the dynamic body. We set its position and call the body factory.
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 4.0f, 0.0f);

            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            // Define another box shape for our dynamic body.
            B3BoxHull dynamicBox = b3MakeCubeHull(1.0f);

            // Define the dynamic body shape
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            // Set the box density to be non-zero, so it will be dynamic.
            shapeDef.density = 1.0f;

            // Override the default friction.
            shapeDef.baseMaterial.friction = 0.3f;

            // Add the shape to the body.
            b3CreateHullShape(bodyId, shapeDef, dynamicBox.@base);

            // Prepare for simulation. Typically we use a time step of 1/60 of a
            // second (60Hz) and 4 sub-steps. This provides a high quality simulation
            // in most game scenarios.
            float timeStep = 1.0f / 60.0f;
            int subStepCount = 4;

            B3Pos position = b3Body_GetPosition(bodyId);
            B3Quat rotation = b3Body_GetRotation(bodyId);

            // This is our little game loop.
            for (int i = 0; i < 90; ++i)
            {
                // Instruct the world to perform a single step of simulation.
                // It is generally best to keep the time step and iterations fixed.
                b3World_Step(worldId, timeStep, subStepCount);

                // Now print the position and angle of the body.
                position = b3Body_GetPosition(bodyId);
                rotation = b3Body_GetRotation(bodyId);

                // printf("%4.2f %4.2f %4.2f\n", position.x, position.y, b3Rot_GetAngle(rotation));
            }

            // When the world destructor is called, all bodies and joints are freed. This can
            // create orphaned ids, so be careful about your world management.
            b3DestroyWorld(worldId);

            Assert.That((position.Y - 1.00f), Is.InRange(-0.01f, 0.01f));
            Assert.That(rotation.v.X, Is.InRange(-0.01f, 0.01f));
            Assert.That(rotation.v.Z, Is.InRange(-0.01f, 0.01f));
        }

        [Test]
        public static void EmptyWorld()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            Assert.That(b3World_IsValid(worldId) == true);

            float timeStep = 1.0f / 60.0f;
            int subStepCount = 1;

            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, timeStep, subStepCount);
            }

            b3DestroyWorld(worldId);

            Assert.That(b3World_IsValid(worldId) == false);
        }

        [Test]
        public static void DestroyAllBodiesWorld()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            Assert.That(b3World_IsValid(worldId) == true);

            int count = 0;
            bool creating = true;

            B3FixedArray10<B3BodyId> bodyIds = default;
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BoxHull cube = b3MakeCubeHull(0.5f);

            for (int i = 0; i < 2 * BODY_COUNT + 10; ++i)
            {
                if (creating)
                {
                    if (count < BODY_COUNT)
                    {
                        bodyIds[count] = b3CreateBody(worldId, bodyDef);

                        B3ShapeDef shapeDef = b3DefaultShapeDef();
                        b3CreateHullShape(bodyIds[count], shapeDef, cube.@base);
                        count += 1;
                    }
                    else
                    {
                        creating = false;
                    }
                }
                else if (count > 0)
                {
                    b3DestroyBody(bodyIds[count - 1]);
                    bodyIds[count - 1] = b3_nullBodyId;
                    count -= 1;
                }

                b3World_Step(worldId, 1.0f / 60.0f, 3);
            }

            B3Counters counters = b3World_GetCounters(worldId);
            Assert.That(counters.bodyCount == 0);

            b3DestroyWorld(worldId);

            Assert.That(b3World_IsValid(worldId) == false);
        }

        [Test]
        public static void TestIsValid()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            Assert.That(b3World_IsValid(worldId));

            B3BodyDef bodyDef = b3DefaultBodyDef();

            B3BodyId bodyId1 = b3CreateBody(worldId, bodyDef);
            Assert.That(b3Body_IsValid(bodyId1) == true);

            B3BodyId bodyId2 = b3CreateBody(worldId, bodyDef);
            Assert.That(b3Body_IsValid(bodyId2) == true);

            b3DestroyBody(bodyId1);
            Assert.That(b3Body_IsValid(bodyId1) == false);

            b3DestroyBody(bodyId2);
            Assert.That(b3Body_IsValid(bodyId2) == false);

            b3DestroyWorld(worldId);

            Assert.That(b3World_IsValid(worldId) == false);
            Assert.That(b3Body_IsValid(bodyId2) == false);
            Assert.That(b3Body_IsValid(bodyId1) == false);
        }

        [Test]
        public static void TestWorldRecycle()
        {
            int count = 100;

            B3FixedArray64<B3WorldId> worldIds = default;

            for (int i = 0; i < count; ++i)
            {
                B3WorldDef worldDef = b3DefaultWorldDef();
                for (int j = 0; j < WORLD_COUNT; ++j)
                {
                    worldIds[j] = b3CreateWorld(worldDef);
                    Assert.That(b3World_IsValid(worldIds[j]) == true);

                    B3BodyDef bodyDef = b3DefaultBodyDef();
                    b3CreateBody(worldIds[j], bodyDef);
                }

                for (int j = 0; j < WORLD_COUNT; ++j)
                {
                    float timeStep = 1.0f / 60.0f;
                    int subStepCount = 1;

                    for (int k = 0; k < 10; ++k)
                    {
                        b3World_Step(worldIds[j], timeStep, subStepCount);
                    }
                }

                for (int j = WORLD_COUNT - 1; j >= 0; --j)
                {
                    b3DestroyWorld(worldIds[j]);
                    Assert.That(b3World_IsValid(worldIds[j]) == false);
                    worldIds[j] = b3_nullWorldId;
                }
            }
        }

        public static bool CustomFilter(B3ShapeId shapeIdA, B3ShapeId shapeIdB, object context)
        {
            do
            {
                if ((context == null) == false)
                {
                    Console.WriteLine("condition false: context == NULL");
                    return true;
                }
            }
            while (false);
            return true;
        }

        public static bool PreSolveStatic(B3ShapeId shapeIdA, B3ShapeId shapeIdB, B3Pos point, Vector3 normal, object context)
        {
            do
            {
                if ((context == null) == false)
                {
                    Console.WriteLine("condition false: context == NULL");
                    return true;
                }
            }
            while (false);
            return false;
        }

        /// <summary>
        /// This test is here to ensure all API functions link correctly.
        /// </summary>
        [Test]
        public static void TestWorldCoverage()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();

            B3WorldId worldId = b3CreateWorld(worldDef);
            Assert.That(b3World_IsValid(worldId));

            b3World_EnableSleeping(worldId, true);
            b3World_EnableSleeping(worldId, false);
            bool flag = b3World_IsSleepingEnabled(worldId);
            Assert.That(flag == false);

            b3World_EnableContinuous(worldId, false);
            b3World_EnableContinuous(worldId, true);
            flag = b3World_IsContinuousEnabled(worldId);
            Assert.That(flag == true);

            b3World_SetRestitutionThreshold(worldId, 0.0f);
            b3World_SetRestitutionThreshold(worldId, 2.0f);
            float value = b3World_GetRestitutionThreshold(worldId);
            Assert.That(value == 2.0f);

            b3World_SetHitEventThreshold(worldId, 0.0f);
            b3World_SetHitEventThreshold(worldId, 100.0f);
            value = b3World_GetHitEventThreshold(worldId);
            Assert.That(value == 100.0f);

            b3World_SetCustomFilterCallback(worldId, CustomFilter, null);
            b3World_SetPreSolveCallback(worldId, PreSolveStatic, null);

            Vector3 g = new Vector3(1.0f, 2.0f, 0.0f);
            b3World_SetGravity(worldId, g);
            Vector3 v = b3World_GetGravity(worldId);
            Assert.That(v.X == g.X);
            Assert.That(v.Y == g.Y);

            B3ExplosionDef explosionDef = b3DefaultExplosionDef();
            b3World_Explode(worldId, explosionDef);

            b3World_SetContactTuning(worldId, 10.0f, 2.0f, 4.0f);

            b3World_SetMaximumLinearSpeed(worldId, 10.0f);
            value = b3World_GetMaximumLinearSpeed(worldId);
            Assert.That(value == 10.0f);

            b3World_SetIsotropicInertiaTolerance(worldId, 0.5f);
            value = b3World_GetIsotropicInertiaTolerance(worldId);
            Assert.That(value == 0.5f);

            b3World_SetIsotropicInertiaTolerance(worldId, 2.0f);
            value = b3World_GetIsotropicInertiaTolerance(worldId);
            Assert.That(value == 1.0f);

            b3World_EnableWarmStarting(worldId, true);
            flag = b3World_IsWarmStartingEnabled(worldId);
            Assert.That(flag == true);

            int count = b3World_GetAwakeBodyCount(worldId);
            Assert.That(count == 0);

            object worldData = new object();
            b3World_SetUserData(worldId, worldData);
            object userData = b3World_GetUserData(worldId);
            Assert.That(ReferenceEquals(userData, worldData));

            b3World_Step(worldId, 1.0f, 1);

            b3DestroyWorld(worldId);
        }

        [Test]
        public static void TestSensor()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            // Wall from x = 1 to x = 2
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(1.5f, 11.0f, 0.0f);
            B3BodyId wallId = b3CreateBody(worldId, bodyDef);
            B3BoxHull box = b3MakeBoxHull(0.5f, 10.0f, 1.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.enableSensorEvents = true;
            b3CreateHullShape(wallId, shapeDef, box.@base);

            // Bullet fired towards the wall
            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.isBullet = true;
            bodyDef.gravityScale = 0.0f;
            bodyDef.position = new Vector3(7.39814f, 4.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(-20.0f, 0.0f, 0.0f);
            B3BodyId bulletId = b3CreateBody(worldId, bodyDef);
            shapeDef = b3DefaultShapeDef();
            shapeDef.isSensor = true;
            shapeDef.enableSensorEvents = true;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.1f };
            b3CreateSphereShape(bulletId, shapeDef, new Span<B3Sphere>(ref sphere));

            int beginCount = 0;
            int endCount = 0;

            while (true)
            {
                float timeStep = 1.0f / 60.0f;
                int subStepCount = 4;
                b3World_Step(worldId, timeStep, subStepCount);

                B3Pos bulletPos = b3Body_GetPosition(bulletId);
                // printf( "Bullet pos: %g %g\n", bulletPos.x, bulletPos.y );

                B3SensorEvents events = b3World_GetSensorEvents(worldId);

                if (events.beginCount > 0)
                {
                    beginCount += 1;
                }

                if (events.endCount > 0)
                {
                    endCount += 1;
                }

                if (bulletPos.X < -1.0f)
                {
                    break;
                }
            }

            b3DestroyWorld(worldId);

            Assert.That(beginCount == 1);
            Assert.That(endCount == 1);
        }

        [Test]
        public static void TestContactEvents()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            // Static ground
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(0.0f, -0.5f, 0.0f);
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3BoxHull groundBox = b3MakeBoxHull(10.0f, 0.5f, 10.0f);
            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            B3ShapeId groundShapeId = b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

            // Dynamic sphere dropped onto the ground; restitution causes it to bounce so we get end events
            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 5.0f, 0.0f);
            B3BodyId sphereBodyId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.enableContactEvents = true;
            shapeDef.baseMaterial.restitution = 0.6f;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            B3ShapeId sphereShapeId = b3CreateSphereShape(sphereBodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            int beginCount = 0;
            int endCount = 0;
            bool idsChecked = false;

            for (int i = 0; i < 120; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3ContactEvents events = b3World_GetContactEvents(worldId);

                if (events.beginCount > 0 && idsChecked == false)
                {
                    B3ContactBeginTouchEvent be = events.beginEvents[0];
                    bool aIsSphere = (be.shapeIdA.index1 == sphereShapeId.index1 && be.shapeIdA.world0 == sphereShapeId.world0 && be.shapeIdA.generation == sphereShapeId.generation);
                    bool bIsSphere = (be.shapeIdB.index1 == sphereShapeId.index1 && be.shapeIdB.world0 == sphereShapeId.world0 && be.shapeIdB.generation == sphereShapeId.generation);
                    bool aIsGround = (be.shapeIdA.index1 == groundShapeId.index1 && be.shapeIdA.world0 == groundShapeId.world0 && be.shapeIdA.generation == groundShapeId.generation);
                    bool bIsGround = (be.shapeIdB.index1 == groundShapeId.index1 && be.shapeIdB.world0 == groundShapeId.world0 && be.shapeIdB.generation == groundShapeId.generation);
                    Assert.That((aIsSphere && bIsGround) || (aIsGround && bIsSphere));
                    Assert.That(b3Contact_IsValid(be.contactId));
                    idsChecked = true;
                }

                beginCount += events.beginCount;
                endCount += events.endCount;
            }

            b3DestroyWorld(worldId);

            Assert.That(idsChecked);
            Assert.That(beginCount >= 1);
            Assert.That(endCount >= 1);
        }

        [Test]
        public static void TestHitEvents()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.hitEventThreshold = 1.0f;
            B3WorldId worldId = b3CreateWorld(worldDef);

            // Static ground
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(0.0f, -0.5f, 0.0f);
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3BoxHull groundBox = b3MakeBoxHull(10.0f, 0.5f, 10.0f);
            B3ShapeDef groundShapeDef = b3DefaultShapeDef();
            b3CreateHullShape(groundId, groundShapeDef, groundBox.@base);

            // Sphere driven into the ground fast enough to clear the hit threshold
            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.gravityScale = 0.0f;
            bodyDef.position = new Vector3(0.0f, 2.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(0.0f, -30.0f, 0.0f);
            B3BodyId sphereBodyId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            shapeDef.enableHitEvents = true;
            shapeDef.baseMaterial.userMaterialId = 7;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            b3CreateSphereShape(sphereBodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            int hitCount = 0;
            float capturedSpeed = 0.0f;
            ulong capturedMaterialA = 0;
            ulong capturedMaterialB = 0;
            Vector3 capturedNormal = Vector3.Zero;

            for (int i = 0; i < 30; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3ContactEvents events = b3World_GetContactEvents(worldId);
                if (events.hitCount > 0 && hitCount == 0)
                {
                    B3ContactHitEvent hit = events.hitEvents[0];
                    capturedSpeed = hit.approachSpeed;
                    capturedNormal = hit.normal;
                    capturedMaterialA = hit.userMaterialIdA;
                    capturedMaterialB = hit.userMaterialIdB;
                }

                hitCount += events.hitCount;
            }

            b3DestroyWorld(worldId);

            Assert.That(hitCount >= 1);
            Assert.That(capturedSpeed > 1.0f);
            // Head-on vertical impact: normal lies along Y
            Assert.That(capturedNormal.X, Is.InRange(-0.01f, 0.01f));
            Assert.That(capturedNormal.Z, Is.InRange(-0.01f, 0.01f));
            // One side of the contact carries the sphere's user material
            Assert.That(capturedMaterialA == 7 || capturedMaterialB == 7);
        }

        /// <summary>
        /// Hit-event material lookup must respect the compound child that participated in the
        /// contact. Two children with distinct userMaterialIds at separated positions, dropped
        /// sphere strikes one specifically. Without the fix, both children would report
        /// materials[0] and the strike on hull 1 would be misattributed.
        /// </summary>
        [Test]
        public static void TestCompoundHitEvents()
        {
            ulong kHullMaterialA = 11;
            ulong kHullMaterialB = 22;
            ulong kSphereMaterial = 99;
            float kHullCenterX = 3.0f;

            for (int side = 0; side < 2; ++side)
            {
                ulong expectedHullMaterial = (side == 0) ? kHullMaterialA : kHullMaterialB;
                float spawnX = (side == 0) ? -kHullCenterX : kHullCenterX;

                B3WorldDef worldDef = b3DefaultWorldDef();
                worldDef.hitEventThreshold = 1.0f;
                B3WorldId worldId = b3CreateWorld(worldDef);

                // Build a compound with two hulls at opposite x positions, distinct userMaterialIds
                B3BoxHull boxA = b3MakeBoxHull(1.0f, 1.0f, 1.0f);
                B3BoxHull boxB = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

                B3SurfaceMaterial matA = b3DefaultSurfaceMaterial();
                matA.userMaterialId = kHullMaterialA;

                B3SurfaceMaterial matB = b3DefaultSurfaceMaterial();
                matB.userMaterialId = kHullMaterialB;

                B3CompoundHullDef[] hulls = new B3CompoundHullDef[2];
                hulls[0].hull = boxA.@base;
                hulls[0].transform = new B3Transform { p = new Vector3(-kHullCenterX, 0.0f, 0.0f), q = b3Quat_identity };
                hulls[0].material = matA;
                hulls[1].hull = boxB.@base;
                hulls[1].transform = new B3Transform { p = new Vector3(kHullCenterX, 0.0f, 0.0f), q = b3Quat_identity };
                hulls[1].material = matB;

                B3CompoundDef compoundDef = default;
                compoundDef.hulls = hulls;
                compoundDef.hullCount = 2;
                B3CompoundData compound = b3CreateCompound(compoundDef);
                Assert.That(compound != null);

                // Static body holds the compound
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_staticBody;
                B3BodyId compoundBodyId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef compoundShapeDef = b3DefaultShapeDef();
                b3CreateBakedCompoundShape(compoundBodyId, ref compoundShapeDef, compound);

                // Sphere driven straight down onto the chosen child
                bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.gravityScale = 0.0f;
                bodyDef.position = new Vector3(spawnX, 3.0f, 0.0f);
                bodyDef.linearVelocity = new Vector3(0.0f, -30.0f, 0.0f);
                B3BodyId sphereBodyId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef sphereShapeDef = b3DefaultShapeDef();
                sphereShapeDef.density = 1.0f;
                sphereShapeDef.enableHitEvents = true;
                sphereShapeDef.baseMaterial.userMaterialId = kSphereMaterial;
                B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
                b3CreateSphereShape(sphereBodyId, sphereShapeDef, new Span<B3Sphere>(ref sphere));

                int hitCount = 0;
                ulong capturedMaterialA = 0;
                ulong capturedMaterialB = 0;

                for (int i = 0; i < 30; ++i)
                {
                    b3World_Step(worldId, 1.0f / 60.0f, 4);

                    B3ContactEvents events = b3World_GetContactEvents(worldId);
                    if (events.hitCount > 0 && hitCount == 0)
                    {
                        B3ContactHitEvent hit = events.hitEvents[0];
                        capturedMaterialA = hit.userMaterialIdA;
                        capturedMaterialB = hit.userMaterialIdB;
                    }
                    hitCount += events.hitCount;
                }

                b3DestroyWorld(worldId);
                b3DestroyCompound(compound);

                Assert.That(hitCount >= 1);
                // Sphere material on one side
                Assert.That(capturedMaterialA == kSphereMaterial || capturedMaterialB == kSphereMaterial);
                // Struck compound child's material on the other side. The pre-fix code returned
                // materials[0] (kHullMaterialA) for both sides, so a strike on the +x child would fail.
                Assert.That(capturedMaterialA == expectedHullMaterial || capturedMaterialB == expectedHullMaterial);
            }
        }

        public static float CaptureFrictionMix(float frictionA, ulong userMaterialIdA, float frictionB, ulong userMaterialIdB)
        {
            materialCapture.callCount += 1;

            if (userMaterialIdA == (ulong)kChild0MaterialId || userMaterialIdB == (ulong)kChild0MaterialId)
            {
                materialCapture.sawChild0 = true;
            }

            if (userMaterialIdA == (ulong)kChild1MaterialId || userMaterialIdB == (ulong)kChild1MaterialId)
            {
                materialCapture.sawChild1 = true;
                materialCapture.mixedFriction = MathF.Sqrt(frictionA * frictionB);
            }

            return MathF.Sqrt(frictionA * frictionB);
        }

        /// <summary>
        /// Contact material selection must use the struck compound child's material, not entry 0
        /// of the compound material table. Child 0 gets low friction, child 1 high friction, and a
        /// unit friction sphere strikes only child 1, so the mixing callback must see child 1's
        /// values. Covers sphere, capsule, and hull children. Issue #69.
        /// </summary>
        [Test]
        public static void TestCompoundContactMaterials()
        {
            B3SurfaceMaterial mat0 = b3DefaultSurfaceMaterial();
            mat0.friction = 0.04f;
            mat0.userMaterialId = (ulong)kChild0MaterialId;

            B3SurfaceMaterial mat1 = b3DefaultSurfaceMaterial();
            mat1.friction = 0.81f;
            mat1.userMaterialId = (ulong)kChild1MaterialId;

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            // Children at x = -3 and x = +3, all with their top face or surface at y = 0.5
            B3CompoundSphereDef[] spheres = [new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(-3.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat0,
            }, new B3CompoundSphereDef
            {
                sphere = new B3Sphere { center = new Vector3(3.0f, 0.0f, 0.0f), radius = 0.5f },
                material = mat1,
            }];

            B3CompoundCapsuleDef[] capsules = [new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(-3.0f, 0.0f, -0.5f),
                    center2 = new Vector3(-3.0f, 0.0f, 0.5f),
                    radius = 0.5f,
                },
                material = mat0,
            }, new B3CompoundCapsuleDef
            {
                capsule = new B3Capsule
                {
                    center1 = new Vector3(3.0f, 0.0f, -0.5f),
                    center2 = new Vector3(3.0f, 0.0f, 0.5f),
                    radius = 0.5f,
                },
                material = mat1,
            }];

            B3CompoundHullDef[] hulls = [new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(-3.0f, 0.0f, 0.0f), q = b3Quat_identity },
                material = mat0,
            }, new B3CompoundHullDef
            {
                hull = box.@base,
                transform = new B3Transform { p = new Vector3(3.0f, 0.0f, 0.0f), q = b3Quat_identity },
                material = mat1,
            }];

            for (int childType = 0; childType < 3; ++childType)
            {
                B3CompoundDef compoundDef = default;
                if (childType == 0)
                {
                    compoundDef.spheres = spheres;
                    compoundDef.sphereCount = 2;
                }
                else if (childType == 1)
                {
                    compoundDef.capsules = capsules;
                    compoundDef.capsuleCount = 2;
                }
                else
                {
                    compoundDef.hulls = hulls;
                    compoundDef.hullCount = 2;
                }

                B3CompoundData compound = b3CreateCompound(compoundDef);
                Assert.That(compound != null);

                materialCapture = default;

                B3WorldDef worldDef = b3DefaultWorldDef();
                worldDef.frictionCallback = CaptureFrictionMix;
                B3WorldId worldId = b3CreateWorld(worldDef);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_staticBody;
                B3BodyId compoundBodyId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef compoundShapeDef = b3DefaultShapeDef();
                b3CreateBakedCompoundShape(compoundBodyId, ref compoundShapeDef, compound);

                // Sphere driven straight down onto child 1
                bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.gravityScale = 0.0f;
                bodyDef.position = new Vector3(3.0f, 3.0f, 0.0f);
                bodyDef.linearVelocity = new Vector3(0.0f, -30.0f, 0.0f);
                B3BodyId sphereBodyId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef sphereShapeDef = b3DefaultShapeDef();
                sphereShapeDef.density = 1.0f;
                sphereShapeDef.baseMaterial.friction = 1.0f;
                sphereShapeDef.baseMaterial.userMaterialId = (ulong)kProbeMaterialId;
                B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
                b3CreateSphereShape(sphereBodyId, sphereShapeDef, new Span<B3Sphere>(ref sphere));

                for (int i = 0; i < 30; ++i)
                {
                    b3World_Step(worldId, 1.0f / 60.0f, 4);
                }

                b3DestroyWorld(worldId);
                b3DestroyCompound(compound);

                Assert.That(materialCapture.callCount > 0);
                // The pre-fix code fed material table entry 0 to the mixing callback for every child
                Assert.That(materialCapture.sawChild0 == false);
                Assert.That(materialCapture.sawChild1 == true);
                // sqrt(0.81 * 1.0)
                Assert.That((materialCapture.mixedFriction - 0.9f), Is.InRange(-1e-5f, 1e-5f));
            }
        }

        [Test]
        public static void TestSetWorkerCount()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 1;
            B3WorldId worldId = b3CreateWorld(worldDef);
            Assert.That(b3World_IsValid(worldId));
            Assert.That(b3World_GetWorkerCount(worldId) == 1);

            CreateJunkyard(worldId);
            StepJunkyard(worldId, 1);

            b3World_SetWorkerCount(worldId, 4);
            Assert.That(b3World_GetWorkerCount(worldId) == 4);

            StepJunkyard(worldId, 2);

            b3World_SetWorkerCount(worldId, 4);
            Assert.That(b3World_GetWorkerCount(worldId) == 4);

            StepJunkyard(worldId, 3);

            b3World_SetWorkerCount(worldId, 0);
            Assert.That(b3World_GetWorkerCount(worldId) == 1);

            StepJunkyard(worldId, 4);

            b3World_SetWorkerCount(worldId, -5);
            Assert.That(b3World_GetWorkerCount(worldId) == 1);

            StepJunkyard(worldId, 5);

            b3World_SetWorkerCount(worldId, B3_MAX_WORKERS + 10);
            Assert.That(b3World_GetWorkerCount(worldId) == B3_MAX_WORKERS);

            StepJunkyard(worldId, 2);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Verifies the b3*_Overflow solver path. The scene puts &gt;B3_DYNAMIC_COLOR_COUNT
        /// dyn-dyn contacts on a single hub body so several land in the overflow color.
        /// The new Prepare/Store contactId-pairing asserts in contact_solver.c fire here
        /// if Store reads constraints from the wrong (base, spans) pair, so the test
        /// catches the bug even though world state ends up plausible (memory layout is
        /// stable within a build, so determinism alone is not a witness).
        /// </summary>
        [Test]
        public static void TestOverflowColorPile()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 1;
            B3WorldId worldId = b3CreateWorld(worldDef);

            OverflowColorPileData data = CreateOverflowColorPile(worldId);

            float timeStep = 1.0f / 60.0f;
            int subStepCount = 4;

            // One step would be enough to trip the asserts, but several steps also
            // exercise the warm-start path (Store -> manifold impulse -> Prepare).
            int stepCount = 10;
            for (int i = 0; i < stepCount; ++i)
            {
                b3World_Step(worldId, timeStep, subStepCount);
            }

            // Confirm the scene actually populated the overflow color. Without this,
            // a future change to graph coloring could silently turn the test into a
            // no-op.
            B3Counters counters = b3World_GetCounters(worldId);
            int overflowContacts = counters.colorCounts[B3_GRAPH_COLOR_COUNT - 1];

            b3DestroyWorld(worldId);

            Assert.That(overflowContacts > 0);
        }

        /// <summary>
        /// s&amp;box report: more than UINT16_MAX overflow contacts tripped an assert in the overflow
        /// prepare and truncated the block count in the other overflow stages. Every contact joins
        /// the same two bodies, so all but one land in the overflow color. Two bodies keep it fast in Debug.
        /// </summary>
        [Test]
        public static void TestOverflowColorLarge()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            worldDef.workerCount = 1;
            B3WorldId worldId = b3CreateWorld(worldDef);

            int side = 260;
            float spacing = 1.5f;
            float extent = 0.5f * spacing * side;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId slabId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull slab = b3MakeBoxHull(extent, 0.5f, extent);
            b3CreateHullShape(slabId, shapeDef, slab.@base);

            bodyDef.position = new Vector3(0.0f, 0.99f, 0.0f);
            B3BodyId bedId = b3CreateBody(worldId, bodyDef);
            shapeDef.updateBodyMass = false;
            for (int i = 0; i < side; ++i)
            {
                for (int j = 0; j < side; ++j)
                {
                    B3Sphere sphere = new B3Sphere
                    {
                        center = new Vector3(-extent + spacing * (i + 0.5f), 0.0f, -extent + spacing * (j + 0.5f)),
                        radius = 0.5f,
                    };
                    b3CreateSphereShape(bedId, shapeDef, new Span<B3Sphere>(ref sphere));
                }
            }
            b3Body_ApplyMassFromShapes(bedId);

            for (int i = 0; i < 2; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            B3Counters counters = b3World_GetCounters(worldId);
            int overflowContacts = counters.colorCounts[B3_GRAPH_COLOR_COUNT - 1];

            b3DestroyWorld(worldId);

            Assert.That(overflowContacts > 65535);
        }

        /// <summary>
        /// Exposes that b3Body_EnableSleep mutates body-&gt;flags but never syncs
        /// bodySim-&gt;flags / bodyState-&gt;flags. When a body created with
        /// enableSleep=false is later flipped on, body-&gt;flags gains b3_enableSleep
        /// but bodySim/bodyState do not. The flag-sync assertion in
        /// b3ValidateSolverSets then fires on the next world step.
        ///
        /// Under Debug + BOX3D_VALIDATE this crashes; after b3Body_EnableSleep
        /// calls b3SyncBodyFlags the test runs cleanly.
        /// </summary>
        [Test]
        public static void EnableSleepFlagSyncTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.enableSleep = false;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            Assert.That(b3Body_IsSleepEnabled(bodyId) == false);

            b3Body_EnableSleep(bodyId, true);
            Assert.That(b3Body_IsSleepEnabled(bodyId) == true);

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Exposes that b3Body_SetBullet writes only bodySim-&gt;flags without
        /// touching body-&gt;flags, while b3SyncBodyFlags overwrites bodySim from
        /// body-&gt;flags. Any subsequent b3Body_SetFixedRotation or b3Body_SetType
        /// silently wipes (or re-asserts) the bullet bit.
        ///
        /// Reproducer A: create with isBullet=false, SetBullet(true), then
        /// SetFixedRotation. b3Body_IsBullet returns false today (wiped); should be
        /// true after fix.
        ///
        /// Reproducer B: create with isBullet=true, SetBullet(false), then
        /// SetFixedRotation. b3Body_IsBullet returns true today (re-asserted); should
        /// be false after fix.
        /// </summary>
        [Test]
        public static void SetBulletDriftTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.isBullet = false;
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                Assert.That(b3Body_IsBullet(bodyId) == false);

                b3Body_SetBullet(bodyId, true);
                Assert.That(b3Body_IsBullet(bodyId) == true);

                b3Body_SetFixedRotation(bodyId, true);

                Assert.That(b3Body_IsBullet(bodyId) == true);
            }

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.isBullet = true;
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                Assert.That(b3Body_IsBullet(bodyId) == true);

                b3Body_SetBullet(bodyId, false);
                Assert.That(b3Body_IsBullet(bodyId) == false);

                b3Body_SetFixedRotation(bodyId, true);

                Assert.That(b3Body_IsBullet(bodyId) == false);
            }

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Regression: b3Body_EnableSleep used to set world-&gt;locked = true before checking
        /// for a no-op change, then early-return without unlocking. The next mutator call
        /// would then trip the assert in b3GetUnlockedWorld.
        /// </summary>
        [Test(ExpectedResult = 0)]
        public static int EnableSleepNoopUnlockTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.enableSleep = true;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            // No-op: enableSleep is already true. Must not leak the world lock.
            b3Body_EnableSleep(bodyId, true);

            // Would assert in b3GetUnlockedWorld if the lock had leaked.
            b3Body_EnableSleep(bodyId, false);
            Assert.That(b3Body_IsSleepEnabled(bodyId) == false);

            b3DestroyWorld(worldId);
            return 0;
        }

        [Test]
        public static void EnableContactRecyclingTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            // Default is enabled
            B3BodyId bodyA = b3CreateBody(worldId, bodyDef);
            Assert.That(b3Body_IsContactRecyclingEnabled(bodyA) == true);

            b3Body_EnableContactRecycling(bodyA, false);
            Assert.That(b3Body_IsContactRecyclingEnabled(bodyA) == false);

            b3Body_EnableContactRecycling(bodyA, true);
            Assert.That(b3Body_IsContactRecyclingEnabled(bodyA) == true);

            // Per-def opt-out at creation
            bodyDef.enableContactRecycling = false;
            B3BodyId bodyB = b3CreateBody(worldId, bodyDef);
            Assert.That(b3Body_IsContactRecyclingEnabled(bodyB) == false);

            // Stepping after toggling must not trip the flag-sync validator
            b3World_Step(worldId, 1.0f / 60.0f, 4);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// A slow sphere closes on a static round shape from just outside contact. The step is too short
        /// to make the sphere fast, so the pair is eligible for recycling. A routine without a speculative
        /// margin left the pair empty and recycling then let the sphere sink without a contact. Discussion #175.
        /// </summary>
        public static int RunRecycledApproach(bool capsuleTarget)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            B3BodyId targetId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            float targetRadius = 0.5f;
            if (capsuleTarget)
            {
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(-1.0f, 0.0f, 0.0f),
                    center2 = new Vector3(1.0f, 0.0f, 0.0f),
                    radius = targetRadius,
                };
                b3CreateCapsuleShape(targetId, shapeDef, new Span<B3Capsule>(ref capsule));
            }
            else
            {
                B3Sphere sphere2 = new B3Sphere { center = b3Vec3_zero, radius = targetRadius };
                b3CreateSphereShape(targetId, shapeDef, new Span<B3Sphere>(ref sphere2));
            }

            float radius = 0.25f;
            float totalRadius = targetRadius + radius;
            float timeStep = 1.0f / 60.0f;

            // Half the speculative distance per step
            float speed = 0.5f * B3_SPECULATIVE_DISTANCE / timeStep;

            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, totalRadius + 0.25f * B3_SPECULATIVE_DISTANCE, 0.0f);
            bodyDef.linearVelocity = new Vector3(0.0f, -speed, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = radius };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            float minSeparation = float.MaxValue;
            for (int i = 0; i < 20; ++i)
            {
                b3World_Step(worldId, timeStep, 4);

                B3Pos p = b3Body_GetPosition(bodyId);
                minSeparation = b3MinFloat(minSeparation, p.Y - totalRadius);
            }

            b3DestroyWorld(worldId);

            Assert.That(minSeparation > -B3_LINEAR_SLOP);

            return 0;
        }

        [Test]
        public static void RecycledSphereApproachTest()
        {
            Assert.That(RunRecycledApproach(false) == 0);
            Assert.That(RunRecycledApproach(true) == 0);
        }

        public static bool PreSolveReject(B3ShapeId shapeIdA, B3ShapeId shapeIdB, B3Pos point, Vector3 normal, object context)
        {
            ref bool reject = ref Unsafe.Unbox<bool>(context);
            return reject == false;
        }

        /// <summary>
        /// A rejected pre-solve frees the manifold while the shapes may already touch. The next step must
        /// rebuild the contact and ask again instead of recycling the empty pair.
        /// </summary>
        [Test]
        public static void PreSolveRejectRecycleTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.enableSleep = false;
            B3WorldId worldId = b3CreateWorld(worldDef);

            object reject = true;
            b3World_SetPreSolveCallback(worldId, PreSolveReject, reject);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(0.0f, -0.5f, 0.0f);
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3BoxHull groundBox = b3MakeBoxHull(10.0f, 0.5f, 10.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(groundId, shapeDef, groundBox.@base);

            float radius = 0.25f;
            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, radius, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            shapeDef.enablePreSolveEvents = true;
            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = radius };
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            Unsafe.Unbox<bool>(reject) = false;

            float minSeparation = float.MaxValue;
            for (int i = 0; i < 30; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3Pos p = b3Body_GetPosition(bodyId);
                minSeparation = b3MinFloat(minSeparation, p.Y - radius);
            }

            b3DestroyWorld(worldId);

            Assert.That(minSeparation > -B3_LINEAR_SLOP);
        }

        public static int CountRecycledResting(bool enableSpeculative)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.enableSleep = false;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3(0.0f, -0.5f, 0.0f);
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3BoxHull groundBox = b3MakeBoxHull(10.0f, 0.5f, 10.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(groundId, shapeDef, groundBox.@base);

            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 0.5f, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            shapeDef.enableSpeculativeContact = enableSpeculative;
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            int recycledCount = 0;
            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                recycledCount += b3World_GetCounters(worldId).recycledContactCount;
            }

            b3DestroyWorld(worldId);

            return recycledCount;
        }

        /// <summary>
        /// Without speculative points an empty pair may be closer than the speculative distance, so these
        /// contacts must never recycle
        /// </summary>
        [Test]
        public static void SpeculativeOffRecycleTest()
        {
            Assert.That(CountRecycledResting(true) > 0);
            Assert.That(CountRecycledResting(false) == 0);
        }

        public static int CountMovedNodes(B3DynamicTree tree)
        {
            int count = 0;
            for (int i = 0; i < tree.nodeEnd; ++i)
            {
                ref readonly B3TreeNode node = ref tree.nodes[i];
                if (b3IsEmptyNode(node) == false && b3IsNodeMoved(node))
                {
                    count += 1;
                }
            }

            return count;
        }

        /// <summary>
        /// A proxy can be enlarged in one step and destroyed before the next, emptying the move buffer.
        /// The trees must still be rebuilt or the enlarged nodes survive into the next step. Issue #149.
        /// </summary>
        [Test]
        public static void TestEnlargedProxyDestroyed()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3World world = b3GetWorldFromId(worldId);
            B3DynamicTree tree = world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody];

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = 0.25f };

            // Resting bodies keep the tree deep enough that the mover has an ancestor that outlives it
            for (int i = 0; i < 8; ++i)
            {
                bodyDef.position = new Vector3(2.0f * i, 0.0f, 0.0f);
                B3BodyId restingId = b3CreateBody(worldId, bodyDef);
                b3CreateSphereShape(restingId, shapeDef, new Span<B3Sphere>(ref sphere));
            }

            // This body outruns its AABB margin every step
            bodyDef.position = new Vector3(7.0f, 1.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(6.0f, 0.0f, 0.0f);
            B3BodyId moverId = b3CreateBody(worldId, bodyDef);
            b3CreateSphereShape(moverId, shapeDef, new Span<B3Sphere>(ref sphere));

            float timeStep = 1.0f / 60.0f;
            b3World_Step(worldId, timeStep, 4);

            Assert.That(CountMovedNodes(tree) > 0);

            b3DestroyBody(moverId);

            // Removing the leaf re-derives the marks along its path, so the tree is already consistent
            // here and nothing is left marked to drive a rebuild. What the destroy can still leave
            // stale is the DFS order the sweep refit needs, so the step has to rebuild regardless.
            b3DynamicTree_Validate(tree);
            Assert.That(CountMovedNodes(tree) == 0);

            b3World_Step(worldId, timeStep, 4);

            Assert.That(CountMovedNodes(tree) == 0);
            Assert.That(tree.dfsOrdered);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// b3DestroyBody tears shapes down inline instead of going through the shape destroy path, so it
        /// needs its own compound census decrement. A leaked count pins the broad-phase on the slow
        /// per-candidate compound path for the life of the world and rides along into snapshots.
        /// </summary>
        [Test]
        public static void TestCompoundShapeCount()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3World world = b3GetWorldFromId(worldId);
            Assert.That(world.compoundShapeCount == 0);

            B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);

            B3CompoundHullDef hull = default;
            hull.hull = box.@base;
            hull.transform = new B3Transform { p = b3Vec3_zero, q = b3Quat_identity };
            hull.material = b3DefaultSurfaceMaterial();

            B3CompoundDef compoundDef = default;
            compoundDef.hulls = new[] { hull };
            compoundDef.hullCount = 1;
            B3CompoundData compound = b3CreateCompound(compoundDef);
            Assert.That(compound != null);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            // Shape destroyed on its own
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
            B3ShapeId shapeId = b3CreateBakedCompoundShape(bodyId, ref shapeDef, compound);
            Assert.That(world.compoundShapeCount == 1);
            b3DestroyShape(shapeId, true);
            Assert.That(world.compoundShapeCount == 0);
            b3DestroyBody(bodyId);

            // Shape carried away by its body
            bodyId = b3CreateBody(worldId, bodyDef);
            b3CreateBakedCompoundShape(bodyId, ref shapeDef, compound);
            Assert.That(world.compoundShapeCount == 1);
            b3DestroyBody(bodyId);
            Assert.That(world.compoundShapeCount == 0);

            b3DestroyWorld(worldId);
            b3DestroyCompound(compound);
        }

        /// <summary>
        /// Identical hull data is shared through a reference counted world database.
        /// </summary>
        [Test]
        public static void TestHullDatabase()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyA = b3CreateBody(worldId, bodyDef);
            B3BodyId bodyB = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();

            // Two shapes built from identical data share one owned copy in the world database.
            B3ShapeId shapeA = b3CreateHullShape(bodyA, shapeDef, box.@base);
            B3ShapeId shapeB = b3CreateHullShape(bodyB, shapeDef, box.@base);

            B3HullData gotA = b3Shape_GetHull(shapeA);
            B3HullData gotB = b3Shape_GetHull(shapeB);

            // Both shapes point at the single shared copy
            Assert.That(gotA == gotB);

            // The shared copy is owned by the world, not the caller's stack hull
            Assert.That(gotA != box.@base);

            // A box built on an independent stack frame must de-duplicate to the same shared copy.
            // This holds only if content hashing sees deterministic padding bytes.
            B3BoxHull box2 = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            B3BodyId bodyC = b3CreateBody(worldId, bodyDef);
            B3ShapeId shapeC = b3CreateHullShape(bodyC, shapeDef, box2.@base);
            Assert.That(b3Shape_GetHull(shapeC) == gotA);
            b3DestroyShape(shapeC, true);

            // Setting a shape's hull to its own sole shared copy must not free it mid update.
            B3BoxHull box3 = b3MakeBoxHull(0.3f, 0.3f, 0.3f);
            B3BodyId bodyD = b3CreateBody(worldId, bodyDef);
            B3ShapeId shapeD = b3CreateHullShape(bodyD, shapeDef, box3.@base);
            B3HullData gotD = b3Shape_GetHull(shapeD);
            b3Shape_SetHull(shapeD, gotD);
            Assert.That(b3Shape_GetHull(shapeD) == gotD);
            b3DestroyShape(shapeD, true);

            // Releasing one reference keeps the other alive
            b3DestroyShape(shapeA, true);
            B3HullData stillB = b3Shape_GetHull(shapeB);
            Assert.That(stillB == gotB);

            b3DestroyShape(shapeB, true);

            // World destroy asserts the database drained to zero references
            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Explode just off the +x side of a centered sphere and capture the impulse it receives.
        /// The shape, the blast point, and the witness math all run in the body local frame, so the
        /// result must not depend on how far the body sits from the world origin.
        /// </summary>
        public static ExplosionResult RunExplosion(B3Pos @base)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = @base;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = 1.0f };
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

            // Blast sits 3 units along +x, so the body is pushed back along -x
            B3ExplosionDef explosionDef = b3DefaultExplosionDef();
            explosionDef.position = b3OffsetPos(@base, new Vector3(3.0f, 0.0f, 0.0f));
            explosionDef.radius = 5.0f;
            explosionDef.falloff = 0.0f;
            explosionDef.impulsePerArea = 10.0f;
            b3World_Explode(worldId, explosionDef);

            ExplosionResult result = default;
            result.linearVelocity = b3Body_GetLinearVelocity(bodyId);
            result.angularVelocity = b3Body_GetAngularVelocity(bodyId);

            b3DestroyWorld(worldId);
            return result;
        }

        [Test]
        public static void TestExplosion()
        {
            ExplosionResult origin = RunExplosion(b3Pos_zero);

            // Pushed away from the blast along -x. A centered sphere has no transverse or angular component.
            Assert.That(origin.linearVelocity.X < -1.0e-4f);
            Assert.That(origin.linearVelocity.Y, Is.InRange(-1.0e-6f, 1.0e-6f));
            Assert.That(origin.linearVelocity.Z, Is.InRange(-1.0e-6f, 1.0e-6f));
            Assert.That(b3Length(origin.angularVelocity), Is.InRange(-1.0e-6f, 1.0e-6f));

            // The same blast far from the origin must produce the same impulse. The world position only
            // reaches float in the relative difference, so the result holds where a naive cast would not.
            ExplosionResult far = RunExplosion(new Vector3(1.0e7f, 1.0e7f, 1.0e7f));
            Assert.That((far.linearVelocity.X - origin.linearVelocity.X), Is.InRange(-1.0e-5f, 1.0e-5f));
            Assert.That((far.linearVelocity.Y - origin.linearVelocity.Y), Is.InRange(-1.0e-5f, 1.0e-5f));
            Assert.That((far.linearVelocity.Z - origin.linearVelocity.Z), Is.InRange(-1.0e-5f, 1.0e-5f));
        }

        /// <summary>
        /// Ensure correct move events from bodies involved in CCD.
        /// </summary>
        [Test]
        public static void TestContinuousMoveEvent()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            b3World_EnableContinuous(worldId, true);

            // Thin static wall, near face at x = 0.1
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = Vector3.Zero;
            B3BodyId wallId = b3CreateBody(worldId, bodyDef);
            B3BoxHull wallBox = b3MakeBoxHull(0.1f, 5.0f, 5.0f);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateHullShape(wallId, shapeDef, wallBox.@base);

            // Fast dynamic sphere fired at the wall.
            bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.gravityScale = 0.0f;
            bodyDef.position = new Vector3(3.0f, 0.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(-30.0f, 0.0f, 0.0f);
            B3BodyId ballId = b3CreateBody(worldId, bodyDef);
            shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.25f };
            b3CreateSphereShape(ballId, shapeDef, new Span<B3Sphere>(ref sphere));

            float timeStep = 1.0f / 60.0f;
            int subStepCount = 4;
            bool haveMove = false;

            for (int step = 0; step < 30; ++step)
            {
                b3World_Step(worldId, timeStep, subStepCount);

                B3WorldTransform xf = b3Body_GetTransform(ballId);

                B3BodyEvents events = b3World_GetBodyEvents(worldId);
                for (int i = 0; i < events.moveCount; ++i)
                {
                    ref B3BodyMoveEvent @event = ref events.moveEvents[i];
                    if ((@event.bodyId.index1 == ballId.index1 && @event.bodyId.world0 == ballId.world0 && @event.bodyId.generation == ballId.generation) == false)
                    {
                        continue;
                    }

                    haveMove = true;

                    // The move event must carry the same pose the body reports, CCD rewind included
                    Assert.That(@event.transform.p.X == xf.p.X);
                    Assert.That(@event.transform.p.Y == xf.p.Y);
                    Assert.That(@event.transform.p.Z == xf.p.Z);
                    Assert.That(@event.transform.q.v.X == xf.q.v.X);
                    Assert.That(@event.transform.q.v.Y == xf.q.v.Y);
                    Assert.That(@event.transform.q.v.Z == xf.q.v.Z);
                    Assert.That(@event.transform.q.s == xf.q.s);
                }
            }

            Assert.That(haveMove == true);

            // Tunnel check
            B3Pos finalPos = b3Body_GetPosition(ballId);
            Assert.That(0.2f < finalPos.X && finalPos.X < 0.8f);

            b3DestroyWorld(worldId);
        }

        public static B3WorldId CreateLocatorWorld(int workerCount)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;
            return b3CreateWorld(worldDef);
        }

        public static B3BodyId CreateLocatorBody(B3WorldId worldId, B3BodyType type, B3Pos position, float hx, float hy, float hz)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = type;
            bodyDef.position = position;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(hx, hy, hz);
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            return bodyId;
        }

        public static void StepLocatorWorld(B3WorldId worldId, int stepCount)
        {
            for (int i = 0; i < stepCount; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }
        }

        /// <summary>
        /// Steps until the body sleeps or the budget runs out. Returns the steps taken.
        /// </summary>
        public static int StepUntilAsleep(B3WorldId worldId, B3BodyId bodyId, int maxSteps)
        {
            for (int i = 0; i < maxSteps; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                if (b3Body_IsAwake(bodyId) == false)
                {
                    return i + 1;
                }
            }

            return maxSteps;
        }

        /// <summary>
        /// Sleep and wake: first touch puts contacts in the graph, sleeping nulls the locators of the
        /// island bodies, waking restores their awake indices. The plate beside the stack holds a
        /// non-touching contact across the whole cycle, and that is the contact the wake path has to fix up
        /// itself. A touching contact would get a fresh encoding from the graph add and hide a dropped
        /// refresh.
        /// </summary>
        public static ulong LocatorSleepWakeScene(int workerCount, ref int failed)
        {
            B3WorldId worldId = CreateLocatorWorld(workerCount);
            CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(0.0f, -1.0f, 0.0f), 5.0f, 1.0f, 5.0f);

            B3FixedArray3<B3BodyId> stackId = default;
            for (int i = 0; i < 3; ++i)
            {
                stackId[i] = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(0.0f, 0.5f + i, 0.0f), 0.5f, 0.5f, 0.5f);
            }

            // Beside the top box, close enough that the fat bounds overlap and far enough that the
            // shapes never touch. Kinematic and awake, so the contact stays in the awake set while the
            // stack sleeps. Off to the side so it does not catch the body dropped later.
            B3BodyId plateId = CreateLocatorBody(worldId, B3BodyType.b3_kinematicBody, new Vector3(1.04f, 2.5f, 0.0f), 0.5f, 0.5f, 0.5f);
            b3Body_EnableSleep(plateId, false);

            int steps = StepUntilAsleep(worldId, stackId[0], 300);
            if (steps == 300 || b3Body_IsAwake(stackId[2]) == true)
            {
                failed = 1;
            }

            // Wake without contact so the non-touching contact keeps its stale locator if the wake
            // path forgets to refresh
            b3Body_SetAwake(stackId[0], true);
            StepLocatorWorld(worldId, 5);

            if (b3Body_IsAwake(stackId[2]) == false)
            {
                failed = 1;
            }

            steps = StepUntilAsleep(worldId, stackId[0], 300);
            if (steps == 300)
            {
                failed = 1;
            }

            // Dropping a body on the pile drives the wake path through first touch. The pile can settle
            // and sleep again, so catch the wake as it happens.
            CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(0.0f, 8.0f, 0.0f), 0.5f, 0.5f, 0.5f);

            bool woke = false;
            for (int i = 0; i < 180; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                woke = woke || b3Body_IsAwake(stackId[0]);
            }

            if (woke == false)
            {
                failed = 1;
            }

            ulong hash = b3HashWorldState(b3GetWorldFromId(worldId));
            b3DestroyWorld(worldId);
            return hash;
        }

        /// <summary>
        /// An island falling asleep and a body leaving the awake set both swap the last awake sim into
        /// the hole. The pile that never sleeps supplies a moved body that still owns contacts.
        /// </summary>
        public static ulong LocatorAwakeNeighborScene(int workerCount, ref int failed)
        {
            B3WorldId worldId = CreateLocatorWorld(workerCount);
            CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(0.0f, -1.0f, 0.0f), 30.0f, 1.0f, 5.0f);

            // This island sleeps
            B3FixedArray2<B3BodyId> sleeperId = default;
            for (int i = 0; i < 2; ++i)
            {
                sleeperId[i] = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(-10.0f, 0.5f + i, 0.0f), 0.5f, 0.5f, 0.5f);
            }

            // Created after the sleepers so its sims sit at the end of the awake set and get swapped
            // into the holes the sleeping island leaves behind
            B3BodyId spareId = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(20.0f, 0.5f, 0.0f), 0.5f, 0.5f, 0.5f);
            b3Body_EnableSleep(spareId, false);

            B3FixedArray3<B3BodyId> awakeId = default;
            for (int i = 0; i < 3; ++i)
            {
                awakeId[i] = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(10.0f, 0.5f + i, 0.0f), 0.5f, 0.5f, 0.5f);
                b3Body_EnableSleep(awakeId[i], false);
            }

            int steps = StepUntilAsleep(worldId, sleeperId[0], 300);
            if (steps == 300 || b3Body_IsAwake(awakeId[0]) == false)
            {
                failed = 1;
            }

            StepLocatorWorld(worldId, 10);

            // Leaving the awake set swaps a body that owns contacts into the spare's slot
            b3Body_Disable(spareId);
            StepLocatorWorld(worldId, 10);

            b3Body_Enable(spareId);
            StepLocatorWorld(worldId, 10);

            ulong hash = b3HashWorldState(b3GetWorldFromId(worldId));
            b3DestroyWorld(worldId);
            return hash;
        }

        /// <summary>
        /// Destroying a body swaps the last sim of its set into the hole. The moved body keeps its
        /// contacts, so its side of each one has to follow it.
        /// </summary>
        public static ulong LocatorDestroyScene(int workerCount, ref int failed)
        {
            B3WorldId worldId = CreateLocatorWorld(workerCount);
            CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(0.0f, -1.0f, 0.0f), 5.0f, 1.0f, 5.0f);

            B3FixedArray4<B3BodyId> stackId = default;
            for (int i = 0; i < 4; ++i)
            {
                stackId[i] = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(0.0f, 0.5f + i, 0.0f), 0.5f, 0.5f, 0.5f);
            }

            StepLocatorWorld(worldId, 30);

            // The last awake sim moves into this hole while its contacts live
            b3DestroyBody(stackId[0]);
            StepLocatorWorld(worldId, 30);

            // Three static boxes, one resting box each. Destroying the first moves the last static sim.
            B3FixedArray3<B3BodyId> staticId = default;
            for (int i = 0; i < 3; ++i)
            {
                float x = 10.0f + 4.0f * i;
                staticId[i] = CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(x, -1.0f, 0.0f), 1.0f, 1.0f, 1.0f);
                CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(x, 0.5f, 0.0f), 0.5f, 0.5f, 0.5f);
            }

            StepLocatorWorld(worldId, 30);

            b3DestroyBody(staticId[0]);
            StepLocatorWorld(worldId, 30);


            ulong hash = b3HashWorldState(b3GetWorldFromId(worldId));
            b3DestroyWorld(worldId);
            return hash;
        }

        /// <summary>
        /// A kinematic body parked a hair above a pile keeps a non-touching contact to a body that falls
        /// asleep, which is the one case the locator cannot name and has to leave to the cold path.
        /// </summary>
        public static ulong LocatorKinematicScene(int workerCount, ref int failed)
        {
            B3WorldId worldId = CreateLocatorWorld(workerCount);
            CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(0.0f, -1.0f, 0.0f), 5.0f, 1.0f, 5.0f);

            B3BodyId boxId = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(0.0f, 0.5f, 0.0f), 0.5f, 0.5f, 0.5f);

            // Close enough that the fat bounds overlap and a non-touching contact exists
            B3BodyId plateId = CreateLocatorBody(worldId, B3BodyType.b3_kinematicBody, new Vector3(0.0f, 1.52f, 0.0f), 1.0f, 0.5f, 1.0f);

            int steps = StepUntilAsleep(worldId, boxId, 300);
            if (steps == 300)
            {
                failed = 1;
            }

            // Drive the plate down to touch and wake the sleeper
            b3Body_SetLinearVelocity(plateId, new Vector3(0.0f, -1.0f, 0.0f));
            StepLocatorWorld(worldId, 60);

            if (b3Body_IsAwake(boxId) == false)
            {
                failed = 1;
            }

            ulong hash = b3HashWorldState(b3GetWorldFromId(worldId));
            b3DestroyWorld(worldId);
            return hash;
        }

        /// <summary>
        /// Set type and disable move a body between solver sets, which changes the encoding of every
        /// contact it has. A joint across two sleeping sets drives the merge path.
        /// </summary>
        public static ulong LocatorTransferScene(int workerCount, ref int failed)
        {
            B3WorldId worldId = CreateLocatorWorld(workerCount);
            CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(0.0f, -1.0f, 0.0f), 20.0f, 1.0f, 5.0f);

            B3BodyId boxId = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(0.0f, 0.5f, 0.0f), 0.5f, 0.5f, 0.5f);
            StepLocatorWorld(worldId, 30);

            b3Body_SetType(boxId, B3BodyType.b3_staticBody);
            StepLocatorWorld(worldId, 5);
            b3Body_SetType(boxId, B3BodyType.b3_dynamicBody);
            StepLocatorWorld(worldId, 5);

            b3Body_Disable(boxId);
            StepLocatorWorld(worldId, 5);
            b3Body_Enable(boxId);
            StepLocatorWorld(worldId, 30);

            // Two piles far enough apart to sleep in separate sets
            B3FixedArray2<B3BodyId> sleeperId = default;
            sleeperId[0] = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(-12.0f, 0.5f, 0.0f), 0.5f, 0.5f, 0.5f);
            sleeperId[1] = CreateLocatorBody(worldId, B3BodyType.b3_dynamicBody, new Vector3(12.0f, 0.5f, 0.0f), 0.5f, 0.5f, 0.5f);

            int steps = StepUntilAsleep(worldId, sleeperId[0], 300);
            if (steps == 300 || b3Body_IsAwake(sleeperId[1]) == true)
            {
                failed = 1;
            }

            B3SphericalJointDef jointDef = b3DefaultSphericalJointDef();
            jointDef.@base.bodyIdA = sleeperId[0];
            jointDef.@base.bodyIdB = sleeperId[1];
            b3CreateSphericalJoint(worldId, jointDef);

            StepLocatorWorld(worldId, 30);

            ulong hash = b3HashWorldState(b3GetWorldFromId(worldId));
            b3DestroyWorld(worldId);
            return hash;
        }

        /// <summary>
        /// The fast flag lives on the body sim and gates contact recycling, but a flag sync rebuilds the
        /// sim flags from the body row, which never carries it. A public setter called on a body in
        /// flight must not drop it, or the recycle path can take a fast pair.
        /// </summary>
        public static int LocatorFastFlagTest()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            CreateLocatorBody(worldId, B3BodyType.b3_staticBody, new Vector3(0.0f, -1.0f, 0.0f), 5.0f, 1.0f, 5.0f);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(-20.0f, 2.0f, 0.0f);
            bodyDef.linearVelocity = new Vector3(400.0f, 0.0f, 0.0f);
            B3BodyId bulletId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.1f };
            b3CreateSphereShape(bulletId, shapeDef, new Span<B3Sphere>(ref sphere));

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            B3World world = b3GetWorldFromId(worldId);
            B3Body body = b3GetBodyFullId(world, bulletId);
            ref B3BodySim sim = ref b3GetBodySim(world, body);
            Assert.That((sim.flags & (uint)B3BodyFlags.b3_isFast) != 0);

            // Any public setter that syncs flags. The flag has to actually change or the setter
            // returns early and never syncs.
            b3Body_SetFixedRotation(bulletId, true);

            sim = ref b3GetBodySim(world, b3GetBodyFullId(world, bulletId));
            Assert.That((sim.flags & (uint)B3BodyFlags.b3_isFast) != 0);

            b3World_Step(worldId, 1.0f / 60.0f, 4);

            b3DestroyWorld(worldId);
            return 0;
        }

        [Test(ExpectedResult = 0)]
        public static int BodySimLocatorTest()
        {
            LocatorScene[] scenes = [LocatorSleepWakeScene, LocatorAwakeNeighborScene, LocatorDestroyScene, LocatorKinematicScene, LocatorTransferScene];

            for (int i = 0; i < 5; ++i)
            {
                int failed = 0;
                ulong hash1 = scenes[i](1, ref failed);
                ulong hash4 = scenes[i](4, ref failed);
                Assert.That(failed == 0);
                Assert.That(hash1 == hash4);
            }

            return LocatorFastFlagTest();
        }

        public static bool StaticQueryFcn(B3ShapeId shapeId, object context)
        {
            StaticQueryHits hits = (StaticQueryHits)context;
            B3BodyId bodyId = b3Shape_GetBody(shapeId);
            hits.count += 1;

            // Body type is read through the body array, which the step mutates for awake bodies. Static
            // bodies are not touched by the step.
            if (b3Body_GetType(bodyId) != B3BodyType.b3_staticBody)
            {
                hits.nonStatic = true;
            }
            return true;
        }

        public static float StaticCastFcn(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong userMaterialId,
            int triangleIndex, int childIndex, object context)
        {
            StaticCastHit hit = (StaticCastHit)context;
            hit.count += 1;
            hit.fraction = fraction;
            if (b3Body_GetType(b3Shape_GetBody(shapeId)) != B3BodyType.b3_staticBody)
            {
                hit.nonStatic = true;
            }
            return fraction;
        }

        public static bool CheckStaticQueries(B3WorldId worldId, int expectedCount)
        {
            B3QueryFilter filter = b3DefaultQueryFilter();

            B3FixedArray8<Vector3> corners = default;
            for (int i = 0; i < 8; ++i)
            {
                corners[i] = new Vector3((i & 1) != 0 ? 100.0f : -100.0f, (i & 2) != 0 ? 10.0f : -10.0f, (i & 4) != 0 ? 100.0f : -100.0f);
            }
            B3ShapeProxy boxProxy = new B3ShapeProxy(corners, 8, 0.0f);

            StaticQueryHits hits = new StaticQueryHits { worldId = worldId };
            b3World_OverlapShape_Static(worldId, b3Pos_zero, boxProxy, filter, StaticQueryFcn, hits);
            if (hits.count != expectedCount || hits.nonStatic)
            {
                return false;
            }

            // Straight down through the column of a dynamic cube, so only the static tile can answer
            B3Pos origin = new Vector3(0.5f, 5.0f, -9.5f);
            Vector3 translation = new Vector3(0.0f, -10.0f, 0.0f);

            StaticCastHit rayHit = new StaticCastHit { fraction = 1.0f };
            b3World_CastRay_Static(worldId, origin, translation, filter, StaticCastFcn, rayHit);
            if (rayHit.count == 0 || rayHit.nonStatic || b3AbsFloat(rayHit.fraction - 0.5f) > 0.001f)
            {
                return false;
            }

            Vector3 center = b3Vec3_zero;
            B3ShapeProxy sphereProxy = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in center), 1, 0.25f);
            StaticCastHit shapeHit = new StaticCastHit { fraction = 1.0f };
            b3World_CastShape_Static(worldId, origin, sphereProxy, translation, filter, StaticCastFcn, shapeHit);
            if (shapeHit.count == 0 || shapeHit.nonStatic || b3AbsFloat(shapeHit.fraction - 0.475f) > 0.001f)
            {
                return false;
            }

            return true;
        }

        public static void StaticQueryThread(object context)
        {
            StaticQueryShared shared = (StaticQueryShared)context;
            B3AABB box = new B3AABB
            {
                lowerBound = new Vector3(-100.0f, -10.0f, -100.0f),
                upperBound = new Vector3(100.0f, 10.0f, 100.0f),
            };
            B3QueryFilter filter = b3DefaultQueryFilter();

            while (b3AtomicLoadInt(ref shared.quit) == 0)
            {
                if (b3AtomicLoadInt(ref shared.stepping) == 0)
                {
                    b3AtomicStoreInt(ref shared.idle, 1);
                    b3Yield();
                    continue;
                }

                b3AtomicStoreInt(ref shared.idle, 0);
                b3AtomicStoreInt(ref shared.started, 1);
                int expected = b3AtomicLoadInt(ref shared.expectedCount);

                StaticQueryHits hits = new StaticQueryHits { worldId = shared.worldId };
                b3World_OverlapAABB_Static(shared.worldId, box, filter, StaticQueryFcn, hits);
                bool castsPassed = CheckStaticQueries(shared.worldId, expected);
                b3AtomicFetchAddInt(ref shared.queryCount, 1);

                if (hits.count != expected || hits.nonStatic || castsPassed == false)
                {
                    b3AtomicFetchAddInt(ref shared.failCount, 1);
                }
            }
        }

        [Test]
        public static void TestOverlapStaticDuringStep()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 4;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull tile = b3MakeBoxHull(1.0f, 0.5f, 1.0f);
            int staticCount = 0;

            for (int i = -10; i < 10; ++i)
            {
                for (int j = -10; j < 10; ++j)
                {
                    B3BodyDef bodyDef = b3DefaultBodyDef();
                    bodyDef.position = new Vector3(2.0f * i + 1.0f, -0.5f, 2.0f * j + 1.0f);
                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                    b3CreateHullShape(bodyId, shapeDef, tile.@base);
                    staticCount += 1;
                }
            }

            B3BoxHull cube = b3MakeBoxHull(0.4f, 0.4f, 0.4f);
            for (int i = 0; i < 400; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(-9.5f + (i % 20), 1.0f + 0.9f * (i / 100), -9.5f + ((i / 20) % 5) * 4.0f);
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                b3CreateHullShape(bodyId, shapeDef, cube.@base);
            }

            StaticQueryShared shared = new StaticQueryShared();
            shared.worldId = worldId;
            B3Thread thread = b3CreateThread(StaticQueryThread, shared, "static query");

            B3BoxHull post = b3MakeBoxHull(0.1f, 1.0f, 0.1f);
            for (int step = 0; step < 120; ++step)
            {
                // The query thread is idle, so the static tree may change.
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = new Vector3(-50.0f + step, 1.0f, 50.0f);
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                b3CreateHullShape(bodyId, shapeDef, post.@base);
                staticCount += 1;

                Assert.That(b3HasTreeMoved(b3GetWorldFromId(worldId).broadPhase.trees[(int)B3BodyType.b3_staticBody]));

                b3AtomicStoreInt(ref shared.expectedCount, staticCount);
                b3AtomicStoreInt(ref shared.started, 0);
                b3AtomicStoreInt(ref shared.stepping, 1);

                // Scheduling decides how many rounds land inside the step, so only wait for one to begin
                while (b3AtomicLoadInt(ref shared.started) == 0)
                {
                    b3Yield();
                }

                b3World_Step(worldId, 1.0f / 60.0f, 4);

                b3AtomicStoreInt(ref shared.stepping, 0);
                b3AtomicStoreInt(ref shared.idle, 0);
                while (b3AtomicLoadInt(ref shared.idle) == 0)
                {
                    b3Yield();
                }

                Assert.That(b3HasTreeMoved(b3GetWorldFromId(worldId).broadPhase.trees[(int)B3BodyType.b3_staticBody]) == false);
            }

            b3AtomicStoreInt(ref shared.quit, 1);
            b3JoinThread(thread);

            // Each step started a round, and the thread cannot report idle until that round finishes
            Assert.That(b3AtomicLoadInt(ref shared.queryCount) >= 120);
            Assert.That(b3AtomicLoadInt(ref shared.failCount) == 0);

            // The serial path agrees with the regular overlap filtered to static bodies.
            StaticQueryHits hits = new StaticQueryHits { worldId = worldId };
            B3AABB box = new B3AABB
            {
                lowerBound = new Vector3(-100.0f, -10.0f, -100.0f),
                upperBound = new Vector3(100.0f, 10.0f, 100.0f),
            };
            b3World_OverlapAABB_Static(worldId, box, b3DefaultQueryFilter(), StaticQueryFcn, hits);
            Assert.That(hits.count == staticCount);
            Assert.That(hits.nonStatic == false);
            Assert.That(CheckStaticQueries(worldId, staticCount));

            b3DestroyWorld(worldId);
        }
    }
}
