// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3TireJoints;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.Wagons;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class VehicleTest
    {
        public const float MAX_TREE_DEPTH = 0.05f;

        public static B3WorldId CreateVehicleWorld(int workerCount)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = (uint)workerCount;
            return b3CreateWorld(worldDef);
        }

        /// <summary>
        /// A static slab whose top passes through the origin. Positive slope descends along +x.
        /// </summary>
        public static B3BodyId CreateGround(B3WorldId worldId, float slope)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.rotation = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, -MathF.Atan(slope));
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeOffsetBoxHull(200.0f, 1.0f, 200.0f, new Vector3(0.0f, -1.0f, 0.0f));
            b3CreateHullShape(groundId, shapeDef, box.@base);
            return groundId;
        }

        public static Wagon CreateTestWagon(B3WorldId worldId, float slope)
        {
            WagonDef def = GetDefaultWagonDef();
            def.position = new Vector3(0.0f, 0.1f, 0.0f);
            def.rotation = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, -MathF.Atan(slope));
            return CreateWagon(worldId, def);
        }

        public static void StepWagon(B3WorldId worldId, Wagon wagon, WagonInput input)
        {
            float timeStep = 1.0f / 60.0f;
            UpdateWagon(wagon, input, timeStep);
            b3World_Step(worldId, timeStep, 4);
            UpdateWagonResults(wagon, timeStep);
        }

        [Test]
        public static void TireJointApi()
        {
            B3WorldId worldId = CreateVehicleWorld(1);
            B3BodyId groundId = CreateGround(worldId, 0.0f);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 1.0f, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            B3TireJointDef def = b3DefaultTireJointDef();
            def.@base.bodyIdA = groundId;
            def.@base.bodyIdB = bodyId;
            def.@base.localFrameB.q = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI);
            def.@base.collideConnected = true;
            B3JointId jointId = b3CreateTireJoint(worldId, def);

            Assert.That(b3Joint_IsValid(jointId));
            Assert.That(b3Joint_GetType(jointId) == B3JointType.b3_tireJoint);

            Vector3 tilted = b3Normalize(new Vector3(0.1f, 1.0f, 0.0f));
            b3TireJoint_SetContact(jointId, new Vector3(0.2f, 0.0f, 0.0f), tilted);
            Assert.That(b3Length(b3Sub(b3TireJoint_GetNormal(jointId), tilted)), Is.InRange(-1.0e-6f, 1.0e-6f));
            Assert.That(b3Joint_GetLocalFrameA(jointId).p.X == 0.2f);

            b3TireJoint_SetBrakeForce(jointId, 50.0f);
            Assert.That(b3TireJoint_GetBrakeForce(jointId) == 50.0f);

            for (int i = 0; i < 60; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            Assert.That(b3IsValidVec3(b3Joint_GetConstraintForce(jointId)));

            b3DestroyJoint(jointId, false);
            Assert.That(b3Joint_IsValid(jointId) == false);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Dropped on flat ground the wagon lands on all four wheels and goes to sleep
        /// </summary>
        [Test]
        public static void SettleFlat()
        {
            B3WorldId worldId = CreateVehicleWorld(1);
            CreateGround(worldId, 0.0f);
            Wagon wagon = CreateTestWagon(worldId, 0.0f);

            // The front wheels rest at full extension, so one reads no load now and then. Grounded means every
            // wheel carried load in the last few steps before sleep.
            WagonInput input = new WagonInput { gait = WagonGait.e_wagonHalt, steer = 0.0f, brake = true };
            bool grounded = false;
            Span<int> lastLoaded = [-100, -100, -100, -100];
            int sleepStep = -1;
            for (int i = 0; i < 10 * 60 && sleepStep < 0; ++i)
            {
                StepWagon(worldId, wagon, input);
                if (b3Body_IsAwake(wagon.chassisId))
                {
                    grounded = true;
                    for (int j = 0; j < (int)WagonWheelIndex.e_wagonWheelCount; ++j)
                    {
                        ref readonly WagonWheel wheel = ref wagon.wheels[j];
                        lastLoaded[j] = wheel.grounded && wheel.normalForce > 0.0f ? i : lastLoaded[j];
                        grounded = grounded && wheel.grounded && i - lastLoaded[j] < 10;
                    }
                }
                else
                {
                    sleepStep = i;
                }
            }

            Console.WriteLine($"  settle flat: grounded {(grounded ? 1 : 0)}, sleep step {sleepStep}");
            Assert.That(grounded);
            Assert.That(sleepStep >= 0);

            DestroyWagon(wagon);
            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Parked with the brake on a 10 percent slope the wagon goes to sleep
        /// </summary>
        [Test]
        public static void SlopeSleep()
        {
            B3WorldId worldId = CreateVehicleWorld(1);
            CreateGround(worldId, 0.1f);
            Wagon wagon = CreateTestWagon(worldId, 0.1f);

            WagonInput input = new WagonInput { gait = WagonGait.e_wagonHalt, steer = 0.0f, brake = true };
            int sleepStep = -1;
            for (int i = 0; i < 10 * 60 && sleepStep < 0; ++i)
            {
                StepWagon(worldId, wagon, input);
                if (b3Body_IsAwake(wagon.chassisId) == false)
                {
                    sleepStep = i;
                }
            }

            Console.WriteLine($"  slope sleep: sleep step {sleepStep}");
            Assert.That(sleepStep >= 0);

            DestroyWagon(wagon);
            b3DestroyWorld(worldId);
        }

        public static void CreateTree(B3WorldId worldId, float x, float z, float radius)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.position = new Vector3(x, 0.0f, z);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3HullData hull = b3CreateCylinder(8.0f, radius, 0.0f, 16);
            b3CreateHullShape(bodyId, shapeDef, hull);
            b3DestroyHull(hull);
        }

        /// <summary>
        /// Gap between a capsule and a tall tree in the horizontal plane, negative when they overlap. The
        /// cylinder hull is a polygon inside the radius, so this is slightly pessimistic.
        /// </summary>
        public static float CapsuleTreeGap(B3ShapeId shapeId, float x, float z, float radius)
        {
            B3WorldTransform transform = b3Body_GetTransform(b3Shape_GetBody(shapeId));
            B3Capsule capsule = b3Shape_GetCapsule(shapeId);
            B3Pos p1 = b3TransformWorldPoint(transform, capsule.center1);
            B3Pos p2 = b3TransformWorldPoint(transform, capsule.center2);

            float ax = p1.X - x;
            float az = p1.Z - z;
            float dx = (p2.X - p1.X);
            float dz = (p2.Z - p1.Z);
            float lengthSquared = dx * dx + dz * dz;
            float t = lengthSquared > 0.0f ? b3ClampFloat(-(ax * dx + az * dz) / lengthSquared, 0.0f, 1.0f) : 0.0f;
            float cx = ax + t * dx;
            float cz = az + t * dz;
            return MathF.Sqrt(cx * cx + cz * cz) - capsule.radius - radius;
        }

        /// <summary>
        /// Gap between a hull and a tall tree down to a depth of the tolerance. GJK reports zero for any
        /// overlap, so it measures against the tree shrunk by the tolerance.
        /// </summary>
        public static float HullTreeGap(B3ShapeId shapeId, float x, float z, float radius)
        {
            float tolerance = 0.1f;
            B3HullData hull = b3Shape_GetHull(shapeId);
            B3WorldTransform transform = b3Body_GetTransform(b3Shape_GetBody(shapeId));
            Span<Vector3> axis = [new Vector3(0.0f, -10.0f, 0.0f), new Vector3(0.0f, 10.0f, 0.0f)];

            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(b3GetHullPoints(hull), hull.vertexCount, 0.0f);
            input.proxyB = new B3ShapeProxy(axis, 2, radius - tolerance);
            input.transform = b3InvMulWorldTransforms(transform, new B3WorldTransform { p = new Vector3(x, 0.0f, z), q = b3Quat_identity });
            input.useRadii = true;
            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
            return output.distance - tolerance;
        }

        /// <summary>
        /// The wagon starts at the origin heading along +x toward a tree. After the drive it halts with the
        /// brake on for the rest of the run.
        /// </summary>
        public static TreeRun DriveAtTree(float treeZ, float treeRadius, WagonGait gait, int driveSteps, int totalSteps)
        {
            B3WorldId worldId = CreateVehicleWorld(1);
            CreateGround(worldId, 0.0f);
            float treeX = 12.0f;
            CreateTree(worldId, treeX, treeZ, treeRadius);
            Wagon wagon = CreateTestWagon(worldId, 0.0f);

            TreeRun run = new TreeRun
            {
                passStep = -1,
                minHorseGap = float.MaxValue,
                minHullGap = float.MaxValue,
                maxHorseOffset = 0.0f,
                minUp = 1.0f,
            };
            float touch = 0.5f * B3_SPECULATIVE_DISTANCE;
            for (int i = 0; i < totalSteps; ++i)
            {
                WagonInput input = new WagonInput { gait = gait, steer = 0.0f };
                if (i >= driveSteps)
                {
                    input = new WagonInput { gait = WagonGait.e_wagonHalt, steer = 0.0f, brake = true };
                }

                StepWagon(worldId, wagon, input);

                float horseGap = CapsuleTreeGap(wagon.horseShapeId, treeX, treeZ, treeRadius);
                float hullGap = HullTreeGap(wagon.chassisShapeId, treeX, treeZ, treeRadius);
                run.minHorseGap = b3MinFloat(run.minHorseGap, horseGap);
                run.minHullGap = b3MinFloat(run.minHullGap, hullGap);
                run.horseContactSteps += horseGap < touch ? 1 : 0;
                run.hullContactSteps += hullGap < touch ? 1 : 0;
                // The wagon starts in the air and the weightless horse lags the drop
                if (i >= 60)
                {
                    run.maxHorseOffset = b3MaxFloat(run.maxHorseOffset, wagon.horseOffset);
                }

                Vector3 up = b3RotateVector(b3Body_GetRotation(wagon.chassisId), b3Vec3_axisY);
                run.minUp = b3MinFloat(run.minUp, up.Y);

                // The back of the wagon
                B3Pos back = b3Body_GetWorldPoint(wagon.chassisId, new Vector3(-1.6f, 0.0f, 0.0f));
                if (run.passStep < 0 && back.X > treeX + treeRadius)
                {
                    run.passStep = i;
                }
            }

            run.asleep = b3Body_IsAwake(wagon.chassisId) == false && b3Body_IsAwake(wagon.horseId) == false;

            DestroyWagon(wagon);
            b3DestroyWorld(worldId);
            return run;
        }

        public static void PrintTreeRun(string name, TreeRun run)
        {
            Console.WriteLine($"  {name}: pass step {run.passStep}, gap horse {run.minHorseGap:F4} hull {run.minHullGap:F4}, contact steps horse {run.horseContactSteps} hull {run.hullContactSteps}, horse offset {run.maxHorseOffset:F4}, min up {run.minUp:F3}, asleep {(run.asleep ? 1 : 0)}");
        }

        /// <summary>
        /// The horse meets a trunk off center. The shafts turn the front gear away and the wagon slides past.
        /// </summary>
        [Test]
        public static void TreeGlance()
        {
            TreeRun run = DriveAtTree(0.5f, 0.2f, WagonGait.e_wagonTrot, 15 * 60, 25 * 60);
            PrintTreeRun("tree glance", run);
            Assert.That(run.horseContactSteps > 0);
            Assert.That(run.passStep >= 0);
            Assert.That(run.minHorseGap > -MAX_TREE_DEPTH);
            Assert.That(run.minHullGap > -MAX_TREE_DEPTH);
            Assert.That(run.maxHorseOffset < 0.05f);
            Assert.That(run.minUp > 0.9f);
            Assert.That(run.asleep);
        }

        /// <summary>
        /// A trunk outside the horse slides along the side of the hull
        /// </summary>
        [Test]
        public static void TreeSideSwipe()
        {
            TreeRun run = DriveAtTree(1.0f, 0.3f, WagonGait.e_wagonTrot, 15 * 60, 15 * 60);
            PrintTreeRun("tree side swipe", run);
            Assert.That(run.horseContactSteps == 0);
            Assert.That(run.hullContactSteps > 0);
            Assert.That(run.passStep >= 0);
            Assert.That(run.minHullGap > -MAX_TREE_DEPTH);
            Assert.That(run.minUp > 0.9f);
        }

        /// <summary>
        /// Dead center the horse stalls against the trunk, straining until spent. It stays out of the trunk
        /// and the shafts hold. Halted and braked against the trunk the wagon goes to sleep.
        /// </summary>
        [Test]
        public static void TreeHeadOn()
        {
            TreeRun run = DriveAtTree(0.0f, 0.3f, WagonGait.e_wagonWalk, 15 * 60, 25 * 60);
            PrintTreeRun("tree head on", run);
            Assert.That(run.horseContactSteps > 0);
            Assert.That(run.minHorseGap > -MAX_TREE_DEPTH);
            Assert.That(run.maxHorseOffset < 0.05f);
            Assert.That(run.minUp > 0.9f);
            Assert.That(run.asleep);
        }

        /// <summary>
        /// A gallop into a trunk. The light horse is squeezed between the wagon and the trunk and sinks in
        /// for a few steps, so this only checks the wagon stays upright and settles.
        /// </summary>
        [Test]
        public static void TreeCrash()
        {
            TreeRun run = DriveAtTree(0.0f, 0.3f, WagonGait.e_wagonGallop, 10 * 60, 20 * 60);
            PrintTreeRun("tree crash", run);
            Assert.That(run.horseContactSteps > 0);
            Assert.That(run.minUp > 0.9f);
            Assert.That(run.asleep);
        }

        /// <summary>
        /// The leg force along the axes the shafts lock, as a multiple of the wagon weight. Anything here is the
        /// world holding the wagon through the horse.
        /// </summary>
        public static float LegDrag(Wagon wagon)
        {
            Vector3 force = b3Joint_GetConstraintForce(wagon.legJointId);
            B3Quat q = b3Body_GetRotation(wagon.chassisId);
            float forward = b3Dot(force, b3RotateVector(q, b3Vec3_axisX));
            float lateral = b3Dot(force, b3RotateVector(q, b3Vec3_axisZ));
            return MathF.Sqrt(forward * forward + lateral * lateral) / wagon.weight;
        }

        /// <summary>
        /// A deck with its top at the given height that ends in a drop to the ground at x = 10
        /// </summary>
        public static void CreateLedge(B3WorldId worldId, float height)
        {
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.position = new Vector3(-10.0f, 0.5f * height, 0.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(20.0f, 0.5f * height, 5.0f);
            b3CreateHullShape(bodyId, shapeDef, box.@base);
        }

        /// <summary>
        /// The wagon canters off the end of a deck. The horse floats into the drop instead of pitching down to
        /// the ground below or tucking under the bed, and its legs do not hold the wagon back while the wagon is
        /// still on the deck. Once the wagon tips over the edge the chassis turns within a step and the legs
        /// pass it a little load.
        /// </summary>
        [Test]
        public static void LedgeDrop()
        {
            float height = 1.5f;
            B3WorldId worldId = CreateVehicleWorld(1);
            CreateGround(worldId, 0.0f);
            CreateLedge(worldId, height);

            WagonDef def = GetDefaultWagonDef();
            def.position = new Vector3(-5.0f, height + 0.1f, 0.0f);
            Wagon wagon = CreateWagon(worldId, def);

            float minPitch = 0.0f;
            float maxPitch = 0.0f;
            float maxDrop = 0.0f;
            float deckDrag = 0.0f;
            float fallDrag = 0.0f;
            for (int i = 0; i < 6 * 60; ++i)
            {
                StepWagon(worldId, wagon, new WagonInput { gait = WagonGait.e_wagonCanter, steer = 0.0f });

                // The wagon starts in the air
                if (i < 60)
                {
                    continue;
                }

                B3WorldTransform horse = b3Body_GetTransform(wagon.horseId);
                Vector3 forward = b3RotateVector(horse.q, b3Vec3_axisX);
                float pitch = MathF.Asin(b3ClampFloat(forward.Y, -1.0f, 1.0f));
                minPitch = b3MinFloat(minPitch, pitch);
                maxPitch = b3MaxFloat(maxPitch, pitch);

                B3Pos kingbolt = GetWagonKingbolt(wagon);
                maxDrop = b3MaxFloat(maxDrop, (kingbolt.Y - horse.p.Y));

                if (kingbolt.X < 9.5f)
                {
                    deckDrag = b3MaxFloat(deckDrag, LegDrag(wagon));
                }
                else
                {
                    fallDrag = b3MaxFloat(fallDrag, LegDrag(wagon));
                }
            }

            float dropLimit = wagon.tugHeight - wagon.tugDistance * MathF.Sin(wagon.tuning.minShaftPitch);
            Console.WriteLine($"  ledge drop: horse pitch {minPitch * 180.0f / B3_PI:F1} to {maxPitch * 180.0f / B3_PI:F1} deg, drop below kingbolt {maxDrop:F2} m (limit {dropLimit:F2}), leg drag {deckDrag:F4} W on the deck, {fallDrag:F4} W falling");

            Assert.That(minPitch > wagon.tuning.minHorsePitch - 0.05f);
            Assert.That(maxPitch < wagon.tuning.maxHorsePitch + 0.05f);
            Assert.That(maxDrop < dropLimit + 0.05f);
            Assert.That(deckDrag < 1.0e-3f);

            DestroyWagon(wagon);
            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The wagon canters up a hill. The horse pitches with it and its legs never hold the wagon back.
        /// </summary>
        [Test]
        public static void HillClimb()
        {
            float slope = -0.12f;
            B3WorldId worldId = CreateVehicleWorld(1);
            CreateGround(worldId, slope);
            Wagon wagon = CreateTestWagon(worldId, slope);

            float maxDrag = 0.0f;
            float maxShaftForce = 0.0f;
            float maxPitch = 0.0f;
            float speed = 0.0f;
            float maxAnchorGap = 0.0f;
            B3Pos startAnchor = b3Body_GetPosition(wagon.horseAnchorId);
            for (int i = 0; i < 10 * 60; ++i)
            {
                StepWagon(worldId, wagon, new WagonInput { gait = WagonGait.e_wagonCanter, steer = 0.0f });
                Vector3 anchorGap = b3SubPos(b3Body_GetPosition(wagon.horseAnchorId), wagon.horseTransform.p);
                maxAnchorGap = b3MaxFloat(maxAnchorGap, b3Length(anchorGap));
                if (i < 120)
                {
                    continue;
                }

                maxDrag = b3MaxFloat(maxDrag, LegDrag(wagon));
                maxShaftForce = b3MaxFloat(maxShaftForce, b3Length(b3Joint_GetConstraintForce(wagon.shaftJointId)) / wagon.weight);
                Vector3 forward = b3RotateVector(b3Body_GetRotation(wagon.horseId), b3Vec3_axisX);
                maxPitch = b3MaxFloat(maxPitch, MathF.Asin(b3ClampFloat(forward.Y, -1.0f, 1.0f)));
                speed = wagon.speed;
            }

            float hill = MathF.Atan(-slope);
            Console.WriteLine($"  hill climb: speed {speed:F2} m/s, horse pitch {maxPitch * 180.0f / B3_PI:F1} deg (hill {hill * 180.0f / B3_PI:F1}), leg drag {maxDrag:F4} W, shaft force {maxShaftForce:F4} W");

            float anchorTravel = b3Length(b3SubPos(b3Body_GetPosition(wagon.horseAnchorId), startAnchor));
            Console.WriteLine($"  hill climb: anchor gap {maxAnchorGap:F2} m, anchor travel {anchorTravel:F2} m");

            Assert.That(speed > 0.5f * wagon.tuning.gaitSpeed[(int)WagonGait.e_wagonCanter]);
            Assert.That(b3AbsFloat(maxPitch - hill) < 0.05f);
            Assert.That(maxDrag < 1.0e-3f);

            // The anchor follows the horse so the leg frame offset stays small
            Assert.That(anchorTravel > 10.0f);
            Assert.That(maxAnchorGap < 11.0f);

            DestroyWagon(wagon);
            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// The wagon drives over a curb under its left wheels and through light crates while steering, and the
        /// horse brushes a trunk
        /// </summary>
        public static uint RunDeterminismScene(int workerCount, ref int horseContactSteps)
        {
            B3WorldId worldId = CreateVehicleWorld(workerCount);
            CreateGround(worldId, 0.0f);

            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = new Vector3(60.0f, 0.05f, -5.0f);
                B3BodyId curbId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                B3BoxHull box = b3MakeBoxHull(50.0f, 0.05f, 5.0f);
                b3CreateHullShape(curbId, shapeDef, box.@base);
            }

            for (int i = 0; i < 3; ++i)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(4.0f + 1.5f * i, 0.08f, 0.725f);
                B3BodyId boxId = b3CreateBody(worldId, bodyDef);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 150.0f;
                B3BoxHull box = b3MakeBoxHull(0.3f, 0.08f, 0.3f);
                b3CreateHullShape(boxId, shapeDef, box.@base);
            }

            CreateTree(worldId, 13.0f, -1.5f, 0.25f);

            Wagon wagon = CreateTestWagon(worldId, 0.0f);

            WagonInput input = new WagonInput { gait = WagonGait.e_wagonTrot, steer = 0.0f };
            uint hash = 2166136261u;
            horseContactSteps = 0;
            for (int i = 0; i < 8 * 60; ++i)
            {
                input.steer = i < 240 ? 0.05f : -0.05f;
                StepWagon(worldId, wagon, input);

                B3WorldTransform transform = b3Body_GetTransform(wagon.chassisId);
                Vector3 v = b3Body_GetLinearVelocity(wagon.chassisId);
                Vector3 w = b3Body_GetAngularVelocity(wagon.chassisId);
                hash = b3HashValue(hash, in transform);
                hash = b3HashValue(hash, in v);
                hash = b3HashValue(hash, in w);

                B3WorldTransform horse = b3Body_GetTransform(wagon.horseId);
                hash = b3HashValue(hash, in horse);
                horseContactSteps += wagon.horseContactCount > 0 ? 1 : 0;
            }

            DestroyWagon(wagon);
            b3DestroyWorld(worldId);
            return hash;
        }

        [Test]
        public static void MultithreadedDeterminism()
        {
            int contactSteps = 0;
            uint reference = RunDeterminismScene(1, ref contactSteps);
            Console.WriteLine($"  determinism: workers 1 hash 0x{reference:X8}, horse contact steps {contactSteps}");
            Assert.That(contactSteps > 0);
            for (int workerCount = 2; workerCount <= 4; ++workerCount)
            {
                uint hash = RunDeterminismScene(workerCount, ref contactSteps);
                Console.WriteLine($"  determinism: workers {workerCount} hash 0x{hash:X8}");
                Assert.That(hash == reference);
            }

            Assert.That(RunDeterminismScene(1, ref contactSteps) == reference);
        }
    }
}
