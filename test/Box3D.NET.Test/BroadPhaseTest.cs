// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Tables;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Utils;
using static Box3D.NET.Test.BodyQueryTest;
using static Box3D.NET.Test.DynamicTreeTest;
using static Box3D.NET.Test.MeshTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class BroadPhaseTest
    {
        public const int TILE_COUNT = 9;
        public const int STATIC_COUNT = 60;
        public const int MAX_BODIES = 64;

        /// <summary>
        /// Brute force check of the broad-phase pair set against every live shape pair. Must run right
        /// after a zero time step so the pair update and the disjoint contact purge have both happened
        /// against the current fat boxes.
        /// </summary>
        public static int CheckPairSet(B3WorldId worldId)
        {
            B3World world = b3GetWorldFromId(worldId);
            B3BroadPhase bp = world.broadPhase;
            B3Shape[] shapes = world.shapes.data;
            ReadOnlySpan<B3AABB> fatAABBs = world.fatAABBs.data;
            int shapeCount = world.shapes.count;

            for (int i = 0; i < shapeCount; ++i)
            {
                B3Shape shapeA = shapes[i];
                if (shapeA.id == B3_NULL_INDEX || shapeA.proxyKey == B3_NULL_INDEX || shapeA.sensorIndex != B3_NULL_INDEX)
                {
                    continue;
                }

                B3Body bodyA = b3Array_Get(ref world.bodies, shapeA.bodyId);

                for (int j = i + 1; j < shapeCount; ++j)
                {
                    B3Shape shapeB = shapes[j];
                    if (shapeB.id == B3_NULL_INDEX || shapeB.proxyKey == B3_NULL_INDEX || shapeB.sensorIndex != B3_NULL_INDEX)
                    {
                        continue;
                    }

                    if (shapeA.bodyId == shapeB.bodyId)
                    {
                        continue;
                    }

                    B3Body bodyB = b3Array_Get(ref world.bodies, shapeB.bodyId);

                    bool expected = b3ShouldShapesCollide(shapeA.filter, shapeB.filter) && b3ShouldBodiesCollide(world, bodyA, bodyB) && b3AABB_Overlaps(fatAABBs[i], fatAABBs[j]);

                    bool actual = b3ContainsKey(bp.pairSet, b3ShapePairKey(i, j, 0));

                    // A sleeping contact is never refreshed, so a stale pair can outlive the overlap when
                    // the other body is teleported, and a set woken by the narrow phase carries its stale
                    // contacts into the awake set one collide late. With sleeping on only a missing pair
                    // is a bug.
                    if (world.enableSleep && actual && expected == false)
                    {
                        continue;
                    }

                    if (expected != actual)
                    {
                        Console.WriteLine($"  pair mismatch: shapes {i} (body {shapeA.bodyId} type {(uint)bodyA.type} set {bodyA.setIndex}) and {j} (body {shapeB.bodyId} type {(uint)bodyB.type} set {bodyB.setIndex}), expected {expected}, actual {actual}");
                        Console.Out.Flush();
                        return 1;
                    }
                }
            }

            return 0;
        }

        public static uint NextRandom(ref RandomState state)
        {
            // xorshift32
            uint x = state.seed;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            state.seed = x;
            return x;
        }

        public static float RandomFloat(ref RandomState state, float lower, float upper)
        {
            float u = (NextRandom(ref state) & 0xFFFFFF) / 0x1000000;
            return lower + (upper - lower) * u;
        }

        public static int RandomInt(ref RandomState state, int count)
        {
            return (int)(NextRandom(ref state) % (uint)count);
        }

        public static B3Pos RandomPosition(StressContext context)
        {
            float e = context.extent;
            Vector3 offset = new Vector3(RandomFloat(ref context.random, -e, e), RandomFloat(ref context.random, -e, e), RandomFloat(ref context.random, -e, e));
            return b3OffsetPos(context.origin, offset);
        }

        public static Vector3 RandomVelocity(StressContext context)
        {
            // Some bodies outrun their margin every step and go through continuous collision
            float s = RandomInt(ref context.random, 4) == 0 ? 40.0f : 12.0f;
            return new Vector3(RandomFloat(ref context.random, -s, s), RandomFloat(ref context.random, -s, s), RandomFloat(ref context.random, -s, s));
        }

        public static void CreateSlotBody(StressContext context, int slot)
        {
            ref RandomState random = ref context.random;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = RandomInt(ref random, 10) == 0 ? B3BodyType.b3_kinematicBody : B3BodyType.b3_dynamicBody;
            bodyDef.position = RandomPosition(context);
            bodyDef.linearVelocity = RandomVelocity(context);
            bodyDef.isBullet = RandomInt(ref random, 3) == 0;
            bodyDef.gravityScale = 0.0f;
            B3BodyId bodyId = b3CreateBody(context.worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.filter.categoryBits = 1ul << RandomInt(ref random, 3);
            shapeDef.filter.maskBits = RandomInt(ref random, 4) == 0 ? 0x5ul : B3_DEFAULT_MASK_BITS;

            int shapeCount = 1 + RandomInt(ref random, 2);
            for (int i = 0; i < shapeCount; ++i)
            {
                if (RandomInt(ref random, 2) == 0)
                {
                    B3Sphere sphere = new B3Sphere
                    {
                        center = new Vector3(RandomFloat(ref random, -1.0f, 1.0f), 0.0f, 0.0f),
                        radius = RandomFloat(ref random, 0.2f, 1.5f),
                    };
                    b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
                }
                else
                {
                    b3CreateHullShape(bodyId, shapeDef, context.box.@base);
                }
            }

            context.slots[slot].bodyId = bodyId;
            context.slots[slot].active = true;
        }

        /// <summary>
        /// A swarm of bodies churning through every proxy mutation the world API offers, with the pair
        /// set checked against a brute force scan after every step.
        /// </summary>
        public static int RunBroadPhaseStress(int workerCount, uint seed, bool enableSleep)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;
            worldDef.enableSleep = enableSleep;
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            StressContext context = new StressContext();
            context.worldId = worldId;
            context.random.seed = seed;
            context.origin = new Vector3((float)-1900.0, (float)0.0, (float)1330.0);
            context.extent = 12.0f;
            context.box = b3MakeBoxHull(0.95f, 0.6f, 2.2f);

            // Kilometre tiles far from the origin under the swarm, like a streamed terrain
            B3HeightFieldData tile = b3CreateGrid(65, 65, new Vector3(16.0f, 1.0f, 16.0f), false);
            for (int i = 0; i < TILE_COUNT; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_staticBody;
                bodyDef.position = new Vector3((float)(-3072.0 + 1024.0 * (i % 3)), (float)-30.0, (float)(1024.0 * (i / 3)));
                B3BodyId tileId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.enableSpeculativeContact = false;
                b3CreateHeightFieldShape(tileId, shapeDef, tile);
            }

            // Static clutter inside the swarm. Some pieces ask for contacts on creation.
            B3FixedArray60<B3BodyId> staticIds = default;
            B3HeightFieldData grid = b3CreateGrid(5, 5, new Vector3(2.0f, 1.0f, 2.0f), false);
            B3BoxHull staticBox = b3MakeBoxHull(3.0f, 0.5f, 3.0f);
            for (int i = 0; i < STATIC_COUNT; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_staticBody;
                bodyDef.position = RandomPosition(context);
                staticIds[i] = b3CreateBody(worldId, bodyDef);

                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.invokeContactCreation = (i % 4) == 0;
                shapeDef.enableSpeculativeContact = (i % 2) == 0;

                if (i % 3 == 0)
                {
                    b3CreateHeightFieldShape(staticIds[i], shapeDef, grid);
                }
                else
                {
                    b3CreateHullShape(staticIds[i], shapeDef, staticBox.@base);
                }
            }

            for (int i = 0; i < MAX_BODIES; ++i)
            {
                if (RandomInt(ref context.random, 4) != 0)
                {
                    CreateSlotBody(context, i);
                }
            }

            float timeStep = 1.0f / 60.0f;
            int stepCount = 400;

            for (int step = 0; step < stepCount; ++step)
            {
                ref RandomState random = ref context.random;

                int mutationCount = RandomInt(ref random, 4);
                for (int m = 0; m < mutationCount; ++m)
                {
                    int slot = RandomInt(ref random, MAX_BODIES);
                    ref BodySlot body = ref context.slots[slot];
                    int action = RandomInt(ref random, 12);

                    if (body.active == false)
                    {
                        if (action < 6)
                        {
                            CreateSlotBody(context, slot);
                        }
                        continue;
                    }

                    switch (action)
                    {
                        case 0:
                            b3DestroyBody(body.bodyId);
                            body.active = false;
                            break;

                        case 1:
                        case 2:
                            b3Body_SetTransform(body.bodyId, RandomPosition(context), b3Quat_identity);
                            break;

                        case 3:
                            b3Body_SetLinearVelocity(body.bodyId, RandomVelocity(context));
                            break;

                        case 4:
                            b3Body_Disable(body.bodyId);
                            break;

                        case 5:
                            b3Body_Enable(body.bodyId);
                            break;

                        case 6:
                            b3Body_SetBullet(body.bodyId, RandomInt(ref random, 2) == 0);
                            break;

                        case 7:
                            {
                                Span<B3BodyType> types = [B3BodyType.b3_staticBody, B3BodyType.b3_kinematicBody, B3BodyType.b3_dynamicBody];
                                b3Body_SetType(body.bodyId, types[RandomInt(ref random, 3)]);
                                if (b3Body_GetType(body.bodyId) != B3BodyType.b3_staticBody)
                                {
                                    b3Body_SetLinearVelocity(body.bodyId, RandomVelocity(context));
                                }
                            }
                            break;

                        case 8:
                            {
                                // Add a joint that blocks collision, or toggle one
                                if (context.jointCount < 4)
                                {
                                    int otherSlot = RandomInt(ref random, MAX_BODIES);
                                    ref BodySlot other = ref context.slots[otherSlot];
                                    if (otherSlot != slot && other.active && b3Body_GetType(body.bodyId) == B3BodyType.b3_dynamicBody && b3Body_GetType(other.bodyId) == B3BodyType.b3_dynamicBody)
                                    {
                                        B3WeldJointDef jointDef = b3DefaultWeldJointDef();
                                        jointDef.@base.bodyIdA = body.bodyId;
                                        jointDef.@base.bodyIdB = other.bodyId;
                                        jointDef.@base.collideConnected = false;
                                        context.joints[context.jointCount++] = b3CreateWeldJoint(worldId, jointDef);
                                    }
                                }
                                else
                                {
                                    B3JointId jointId = context.joints[RandomInt(ref random, context.jointCount)];
                                    if (b3Joint_IsValid(jointId))
                                    {
                                        b3Joint_SetCollideConnected(jointId, RandomInt(ref random, 2) == 0);
                                    }
                                }
                            }
                            break;

                        case 9:
                            {
                                int staticIndex = RandomInt(ref random, STATIC_COUNT);
                                b3Body_SetTransform(staticIds[staticIndex], RandomPosition(context), b3Quat_identity);
                            }
                            break;

                        case 10:
                            b3World_RebuildStaticTree(worldId);
                            break;

                        default:
                            break;
                    }
                }

                // Joints whose bodies were destroyed are gone too
                for (int j = 0; j < context.jointCount; )
                {
                    if (b3Joint_IsValid(context.joints[j]) == false)
                    {
                        context.joints[j] = context.joints[context.jointCount - 1];
                        context.jointCount -= 1;
                    }
                    else
                    {
                        j += 1;
                    }
                }

                // Keep the swarm inside the clutter
                for (int i = 0; i < MAX_BODIES; ++i)
                {
                    ref BodySlot body = ref context.slots[i];
                    if (body.active == false || b3Body_IsEnabled(body.bodyId) == false)
                    {
                        continue;
                    }

                    B3Pos p = b3Body_GetPosition(body.bodyId);
                    Vector3 d = b3SubPos(p, context.origin);
                    if (b3AbsFloat(d.X) > 2.0f * context.extent || b3AbsFloat(d.Y) > 2.0f * context.extent || b3AbsFloat(d.Z) > 2.0f * context.extent)
                    {
                        b3Body_SetTransform(body.bodyId, RandomPosition(context), b3Quat_identity);
                        b3Body_SetLinearVelocity(body.bodyId, RandomVelocity(context));
                    }
                }

                b3World_Step(worldId, timeStep, 4);

                // A zero step finds pairs and purges disjoint contacts without moving anything
                b3World_Step(worldId, 0.0f, 1);

                if (CheckPairSet(worldId) != 0)
                {
                    Console.WriteLine($"  workers={workerCount} seed={seed} sleep={enableSleep} step={step}");
                    Console.Out.Flush();
                    b3DestroyWorld(worldId);
                    b3DestroyHeightField(grid);
                    b3DestroyHeightField(tile);
                    return 1;
                }
            }

            b3DestroyWorld(worldId);
            b3DestroyHeightField(grid);
            b3DestroyHeightField(tile);
            return 0;
        }

        [Test]
        public static void BroadPhaseStressTest()
        {
            Span<uint> seeds = [12345u, 0xC0FFEEu, 777u];
            for (int i = 0; i < 3; ++i)
            {
                Assert.That(RunBroadPhaseStress(1, seeds[i], false) == 0);
                Assert.That(RunBroadPhaseStress(4, seeds[i], false) == 0);
                Assert.That(RunBroadPhaseStress(3, seeds[i], true) == 0);
            }
        }

        /// <summary>
        /// The broad-phase keeps its pending pair marks inside the static tree, so a full rebuild between
        /// a static mutation and the next step used to wipe them and the contact never appeared. Covers
        /// both ways a static proxy gets marked: a teleport and a shape created with invokeContactCreation.
        /// </summary>
        public static int RunStaticRebuildKeepsMarks(bool useInvoke)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3((float)0.0, (float)1.0, (float)0.0);
            B3BodyId sphereId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.5f };
            b3CreateSphereShape(sphereId, shapeDef, new Span<B3Sphere>(ref sphere));

            bodyDef.type = B3BodyType.b3_staticBody;
            bodyDef.position = new Vector3((float)100.0, (float)0.0, (float)0.0);
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3BoxHull box = b3MakeBoxHull(2.0f, 0.5f, 2.0f);
            if (useInvoke == false)
            {
                b3CreateHullShape(groundId, shapeDef, box.@base);
            }

            // Settle so the resting sphere carries no mark of its own
            for (int i = 0; i < 3; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            b3Body_SetTransform(groundId, b3Pos_zero, b3Quat_identity);
            if (useInvoke)
            {
                B3ShapeDef invokeDef = b3DefaultShapeDef();
                invokeDef.invokeContactCreation = true;
                b3CreateHullShape(groundId, invokeDef, box.@base);
            }

            b3World_RebuildStaticTree(worldId);
            b3World_Step(worldId, 1.0f / 60.0f, 4);

            Assert.That(b3Body_GetContactCapacity(sphereId) == 1);

            b3DestroyWorld(worldId);
            return 0;
        }

        [Test]
        public static void StaticRebuildKeepsMarks()
        {
            Assert.That(RunStaticRebuildKeepsMarks(false) == 0);
            Assert.That(RunStaticRebuildKeepsMarks(true) == 0);
        }

        public static int FlushingAssert(string condition, string fileName, int lineNumber)
        {
            Console.WriteLine($"BOX3D ASSERTION: {condition}, {fileName}, line {lineNumber}");
            Console.Out.Flush();
            return 1;
        }
    }
}
