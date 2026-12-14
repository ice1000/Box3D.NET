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
using static Box3D.NET.B3DistanceJoints;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3MotionLockJoints;
using static Box3D.NET.B3MotorJoints;
using static Box3D.NET.B3MoverJoints;
using static Box3D.NET.B3ParallelJoints;
using static Box3D.NET.B3PogoJoints;
using static Box3D.NET.B3PrismaticJoints;
using static Box3D.NET.B3RevoluteJoints;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SphericalJoints;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3WeldJoints;
using static Box3D.NET.B3WheelJoints;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class JointTest
    {
        public static readonly Vector3 kLockOrigin = new Vector3(1.0f, 4.0f, -2.0f);

        /// <summary>
        /// Static ground plus a dynamic box, anchored so a point-coincident joint starts
        /// satisfied. Gravity is off so the body stays put across the handful of steps
        /// each sub-test takes.
        /// </summary>
        public static JointFixture CreateJointFixture()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;

            JointFixture f = new JointFixture();
            f.worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            f.groundId = b3CreateBody(f.worldId, groundDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 4.0f, 0.0f);
            f.bodyId = b3CreateBody(f.worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            B3BoxHull box = b3MakeCubeHull(0.5f);
            b3CreateHullShape(f.bodyId, shapeDef, box.@base);

            return f;
        }

        /// <summary>
        /// Place the joint anchor at the dynamic body so both local frames map to the
        /// same world point.
        /// </summary>
        public static void SetCommonFrames(ref B3JointDef @base, JointFixture f)
        {
            @base.bodyIdA = f.groundId;
            @base.bodyIdB = f.bodyId;
            @base.localFrameA.p = new Vector3(0.0f, 4.0f, 0.0f);
            @base.localFrameB.p = Vector3.Zero;
        }

        /// <summary>
        /// Step a few times, destroy the joint, then the world. Destroying the joint
        /// explicitly also covers b3DestroyJoint and stale-handle detection.
        /// </summary>
        public static int FinishJoint(B3JointId jointId, B3WorldId worldId)
        {
            for (int i = 0; i < 8; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            b3DestroyJoint(jointId, true);
            Assert.That(b3Joint_IsValid(jointId) == false);

            b3DestroyWorld(worldId);
            return 0;
        }

        /// <summary>
        /// Exercise the API shared by every joint type. Frames are saved and restored so
        /// the caller's setup survives.
        /// </summary>
        public static int ExerciseJointBase(B3JointId jointId, B3WorldId worldId, B3BodyId bodyIdA, B3BodyId bodyIdB, B3JointType expectedType)
        {
            Assert.That(b3Joint_IsValid(jointId));
            Assert.That(b3Joint_GetType(jointId) == expectedType);
            Assert.That(b3Joint_GetBodyA(jointId).index1 == bodyIdA.index1 && b3Joint_GetBodyA(jointId).world0 == bodyIdA.world0 && b3Joint_GetBodyA(jointId).generation == bodyIdA.generation);
            Assert.That(b3Joint_GetBodyB(jointId).index1 == bodyIdB.index1 && b3Joint_GetBodyB(jointId).world0 == bodyIdB.world0 && b3Joint_GetBodyB(jointId).generation == bodyIdB.generation);

            // B3_ID_EQUALS does not work for world ids
            B3WorldId gotWorld = b3Joint_GetWorld(jointId);
            Assert.That(gotWorld.index1 == worldId.index1 && gotWorld.generation == worldId.generation);

            B3Transform originalA = b3Joint_GetLocalFrameA(jointId);
            B3Transform originalB = b3Joint_GetLocalFrameB(jointId);

            B3Transform frameA = new B3Transform { p = new Vector3(0.1f, 0.2f, 0.3f), q = b3Quat_identity };
            b3Joint_SetLocalFrameA(jointId, frameA);
            B3Transform gotA = b3Joint_GetLocalFrameA(jointId);
            Assert.That(gotA.p.X == frameA.p.X && gotA.p.Y == frameA.p.Y && gotA.p.Z == frameA.p.Z);

            B3Transform frameB = new B3Transform { p = new Vector3(-0.4f, 0.5f, -0.6f), q = b3Quat_identity };
            b3Joint_SetLocalFrameB(jointId, frameB);
            B3Transform gotB = b3Joint_GetLocalFrameB(jointId);
            Assert.That(gotB.p.X == frameB.p.X && gotB.p.Y == frameB.p.Y && gotB.p.Z == frameB.p.Z);

            b3Joint_SetCollideConnected(jointId, true);
            Assert.That(b3Joint_GetCollideConnected(jointId) == true);
            b3Joint_SetCollideConnected(jointId, false);
            Assert.That(b3Joint_GetCollideConnected(jointId) == false);

            object userData = new object();
            b3Joint_SetUserData(jointId, userData);
            Assert.That(ReferenceEquals(b3Joint_GetUserData(jointId), userData));

            b3Joint_SetConstraintTuning(jointId, 90.0f, 3.0f);
            float hertz = 0.0f;
            float dampingRatio = 0.0f;
            b3Joint_GetConstraintTuning(jointId, ref hertz, ref dampingRatio);
            Assert.That(hertz == 90.0f);
            Assert.That(dampingRatio == 3.0f);

            b3Joint_SetForceThreshold(jointId, 100.0f);
            Assert.That(b3Joint_GetForceThreshold(jointId) == 100.0f);

            b3Joint_SetTorqueThreshold(jointId, 200.0f);
            Assert.That(b3Joint_GetTorqueThreshold(jointId) == 200.0f);

            b3Joint_WakeBodies(jointId);

            // No stable value to assert before the first step, call for coverage
            Vector3 force = b3Joint_GetConstraintForce(jointId);
            Vector3 torque = b3Joint_GetConstraintTorque(jointId);
            float linearSeparation = b3Joint_GetLinearSeparation(jointId);

            // Wheel joint angular separation is an unimplemented todo in joint.c that
            // asserts. Every other type computes it.
            if (expectedType != B3JointType.b3_wheelJoint)
            {
                float angularSeparation = b3Joint_GetAngularSeparation(jointId);
            }

            b3Joint_SetLocalFrameA(jointId, originalA);
            b3Joint_SetLocalFrameB(jointId, originalB);

            return 0;
        }

        [Test(ExpectedResult = 0)]
        public static int TestMotionLockJoint()
        {
            JointFixture f = CreateJointFixture();

            B3MotionLockJointDef def = b3DefaultMotionLockJointDef();
            SetCommonFrames(ref def.@base, f);
            def.lockLinearY = true;
            def.lockAngularXY = true;
            B3JointId jointId = b3CreateMotionLockJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_motionLockJoint) != 0)
            {
                return 1;
            }

            Assert.That(b3MotionLockJoint_IsLinearLockEnabled(jointId, 0) == false);
            Assert.That(b3MotionLockJoint_IsLinearLockEnabled(jointId, 1));
            Assert.That(b3MotionLockJoint_IsLinearLockEnabled(jointId, 2) == false);
            Assert.That(b3MotionLockJoint_IsAngularLockEnabled(jointId));

            b3MotionLockJoint_EnableLinearLock(jointId, 0, true);
            b3MotionLockJoint_EnableLinearLock(jointId, 2, true);
            Assert.That(b3MotionLockJoint_IsLinearLockEnabled(jointId, 0));
            Assert.That(b3MotionLockJoint_IsLinearLockEnabled(jointId, 2));

            b3MotionLockJoint_EnableAngularLock(jointId, false);
            Assert.That(b3MotionLockJoint_IsAngularLockEnabled(jointId) == false);

            return FinishJoint(jointId, f.worldId);
        }

        /// <summary>
        /// A box under gravity locked to the ground. An anchor at the center of mass takes the decoupled path.
        /// </summary>
        public static MotionLockScene CreateMotionLockScene(B3MotionLockJointDef def, Vector3 localAnchor)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, -10.0f, 0.0f);

            MotionLockScene s = new MotionLockScene();
            s.worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            s.groundId = b3CreateBody(s.worldId, groundDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(kLockOrigin.X, kLockOrigin.Y, kLockOrigin.Z);
            bodyDef.enableSleep = false;
            s.bodyId = b3CreateBody(s.worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.25f, 1.0f);
            b3CreateHullShape(s.bodyId, shapeDef, box.@base);

            def.@base.bodyIdA = s.groundId;
            def.@base.bodyIdB = s.bodyId;
            def.@base.localFrameA.p = b3Add(kLockOrigin, localAnchor);
            def.@base.localFrameB.p = localAnchor;
            s.jointId = b3CreateMotionLockJoint(s.worldId, def);
            return s;
        }

        public static void StepScene(B3WorldId worldId, int count)
        {
            for (int i = 0; i < count; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }
        }

        /// <summary>
        /// Every combination of linear locks holds its axes against gravity and a push while the free axes move.
        /// </summary>
        [Test]
        public static void TestMotionLockJointLinear()
        {
            Vector3 push = new Vector3(2.0f, 3.0f, -1.0f);

            for (int mask = 1; mask < 8; ++mask)
            {
                B3MotionLockJointDef def = b3DefaultMotionLockJointDef();
                def.lockLinearX = (mask & 1) != 0;
                def.lockLinearY = (mask & 2) != 0;
                def.lockLinearZ = (mask & 4) != 0;

                MotionLockScene s = CreateMotionLockScene(def, b3Vec3_zero);
                b3Body_SetLinearVelocity(s.bodyId, push);
                StepScene(s.worldId, 60);

                B3Pos p = b3Body_GetPosition(s.bodyId);
                Vector3 delta = new Vector3(p.X - kLockOrigin.X, p.Y - kLockOrigin.Y, p.Z - kLockOrigin.Z);

                Assert.That(def.lockLinearX ? b3AbsFloat(delta.X) < 0.01f : b3AbsFloat(delta.X) > 1.0f);
                Assert.That(def.lockLinearY ? b3AbsFloat(delta.Y) < 0.01f : b3AbsFloat(delta.Y) > 1.0f);
                Assert.That(def.lockLinearZ ? b3AbsFloat(delta.Z) < 0.01f : b3AbsFloat(delta.Z) > 0.5f);
                Assert.That(b3Joint_GetLinearSeparation(s.jointId) < 0.01f);

                b3DestroyWorld(s.worldId);
            }
        }

        /// <summary>
        /// An anchor off the center of mass couples the rows. The point lock becomes a pendulum pivot.
        /// </summary>
        [Test]
        public static void TestMotionLockJointCoupled()
        {
            B3MotionLockJointDef def = b3DefaultMotionLockJointDef();
            def.lockLinearX = true;
            def.lockLinearY = true;
            def.lockLinearZ = true;

            MotionLockScene s = CreateMotionLockScene(def, new Vector3(0.5f, 0.0f, 0.5f));
            StepScene(s.worldId, 120);

            Assert.That(b3Joint_GetLinearSeparation(s.jointId) < 0.01f);
            Assert.That(b3IsValidVec3(b3Body_GetLinearVelocity(s.bodyId)));

            b3MotionLockJoint_EnableLinearLock(s.jointId, 1, false);
            StepScene(s.worldId, 60);
            Assert.That(b3Joint_GetLinearSeparation(s.jointId) < 0.01f);

            b3DestroyWorld(s.worldId);
        }

        /// <summary>
        /// The rotation lock keeps the body z axis on the world z axis while spin about it stays free.
        /// </summary>
        [Test]
        public static void TestMotionLockJointRotation()
        {
            B3MotionLockJointDef def = b3DefaultMotionLockJointDef();
            def.lockLinearX = true;
            def.lockLinearY = true;
            def.lockLinearZ = true;
            def.lockAngularXY = true;

            MotionLockScene s = CreateMotionLockScene(def, b3Vec3_zero);
            b3Body_SetAngularVelocity(s.bodyId, new Vector3(3.0f, -2.0f, 4.0f));
            StepScene(s.worldId, 60);

            Vector3 w = b3Body_GetAngularVelocity(s.bodyId);
            Assert.That(b3AbsFloat(w.X) < 0.01f);
            Assert.That(b3AbsFloat(w.Y) < 0.01f);
            Assert.That(b3AbsFloat(w.Z) > 1.0f);

            Vector3 axisZ = b3RotateVector(b3Body_GetRotation(s.bodyId), b3Vec3_axisZ);
            Assert.That(axisZ.Z > 0.999f);
            Assert.That(b3Joint_GetAngularSeparation(s.jointId) < 0.01f);

            b3DestroyWorld(s.worldId);
        }

        /// <summary>
        /// Issue 211: a heavy sphere resting on a light platform held by a point lock and a rotation lock.
        /// The lock rows iterate with the contact, so the platform supports the sphere like a static body.
        /// </summary>
        [Test]
        public static void TestMotionLockJointPlatform()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, -20.0f, 0.0f);
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, groundDef);

            B3BodyDef platformDef = b3DefaultBodyDef();
            platformDef.type = B3BodyType.b3_dynamicBody;
            platformDef.enableSleep = false;
            B3BodyId platformId = b3CreateBody(worldId, platformDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(2.0f, 0.05f, 0.5f);
            b3CreateHullShape(platformId, shapeDef, box.@base);

            B3MassData massData = b3Body_GetMassData(platformId);
            massData.inertia = b3MulSM(1.0f / massData.mass, massData.inertia);
            massData.mass = 1.0f;
            b3Body_SetMassData(platformId, massData);

            B3MotionLockJointDef lockDef = b3DefaultMotionLockJointDef();
            lockDef.@base.bodyIdA = groundId;
            lockDef.@base.bodyIdB = platformId;
            lockDef.lockLinearX = true;
            lockDef.lockLinearY = true;
            lockDef.lockLinearZ = true;
            lockDef.lockAngularXY = true;
            b3CreateMotionLockJoint(worldId, lockDef);

            B3BodyDef sphereDef = b3DefaultBodyDef();
            sphereDef.type = B3BodyType.b3_dynamicBody;
            sphereDef.position = new Vector3(0.0f, 0.65f, 0.0f);
            sphereDef.enableSleep = false;
            B3BodyId sphereId = b3CreateBody(worldId, sphereDef);

            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = 0.5f };
            b3CreateSphereShape(sphereId, shapeDef, new Span<B3Sphere>(ref sphere));

            massData = b3Body_GetMassData(sphereId);
            massData.inertia = b3MulSM(10.0f / massData.mass, massData.inertia);
            massData.mass = 10.0f;
            b3Body_SetMassData(sphereId, massData);

            for (int i = 0; i < 200; ++i)
            {
                b3World_Step(worldId, 1.0f / 50.0f, 4);
            }

            float gap = b3Body_GetPosition(sphereId).Y - 0.55f;
            Assert.That(b3AbsFloat(gap) < 0.02f);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// A revolute pivot off the center of mass plus a full point lock at the center is redundant. The two
        /// constraints share the load through iteration instead of forming one singular block.
        /// </summary>
        [Test]
        public static void TestMotionLockJointRedundant()
        {
            B3MotionLockJointDef def = b3DefaultMotionLockJointDef();
            def.lockLinearX = true;
            def.lockLinearY = true;
            def.lockLinearZ = true;

            MotionLockScene s = CreateMotionLockScene(def, b3Vec3_zero);

            B3RevoluteJointDef revoluteDef = b3DefaultRevoluteJointDef();
            revoluteDef.@base.bodyIdA = s.groundId;
            revoluteDef.@base.bodyIdB = s.bodyId;
            revoluteDef.@base.localFrameA.p = new Vector3(kLockOrigin.X - 0.5f, kLockOrigin.Y, kLockOrigin.Z);
            revoluteDef.@base.localFrameB.p = new Vector3(-0.5f, 0.0f, 0.0f);
            b3CreateRevoluteJoint(s.worldId, revoluteDef);

            StepScene(s.worldId, 120);

            Assert.That(b3Length(b3Body_GetLinearVelocity(s.bodyId)) < 0.1f);
            Assert.That(b3Length(b3Body_GetAngularVelocity(s.bodyId)) < 0.1f);
            Assert.That(b3Joint_GetLinearSeparation(s.jointId) < 0.01f);

            b3DestroyWorld(s.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestParallelJoint()
        {
            JointFixture f = CreateJointFixture();

            B3ParallelJointDef def = b3DefaultParallelJointDef();
            SetCommonFrames(ref def.@base, f);
            def.hertz = 2.0f;
            def.dampingRatio = 0.5f;
            def.maxTorque = 100.0f;
            B3JointId jointId = b3CreateParallelJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_parallelJoint) != 0)
            {
                return 1;
            }

            b3ParallelJoint_SetSpringHertz(jointId, 5.0f);
            Assert.That(b3ParallelJoint_GetSpringHertz(jointId) == 5.0f);

            b3ParallelJoint_SetSpringDampingRatio(jointId, 0.7f);
            Assert.That(b3ParallelJoint_GetSpringDampingRatio(jointId) == 0.7f);

            b3ParallelJoint_SetMaxTorque(jointId, 250.0f);
            Assert.That(b3ParallelJoint_GetMaxTorque(jointId) == 250.0f);

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestDistanceJoint()
        {
            JointFixture f = CreateJointFixture();

            B3DistanceJointDef def = b3DefaultDistanceJointDef();
            SetCommonFrames(ref def.@base, f);
            def.length = 2.0f;
            B3JointId jointId = b3CreateDistanceJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_distanceJoint) != 0)
            {
                return 1;
            }

            b3DistanceJoint_SetLength(jointId, 3.0f);
            Assert.That(b3DistanceJoint_GetLength(jointId) == 3.0f);

            b3DistanceJoint_EnableSpring(jointId, true);
            Assert.That(b3DistanceJoint_IsSpringEnabled(jointId) == true);

            b3DistanceJoint_SetSpringForceRange(jointId, -50.0f, 75.0f);
            float lowerForce = 0.0f;
            float upperForce = 0.0f;
            b3DistanceJoint_GetSpringForceRange(jointId, ref lowerForce, ref upperForce);
            Assert.That(lowerForce == -50.0f && upperForce == 75.0f);

            b3DistanceJoint_SetSpringHertz(jointId, 4.0f);
            Assert.That(b3DistanceJoint_GetSpringHertz(jointId) == 4.0f);

            b3DistanceJoint_SetSpringDampingRatio(jointId, 0.6f);
            Assert.That(b3DistanceJoint_GetSpringDampingRatio(jointId) == 0.6f);

            b3DistanceJoint_EnableLimit(jointId, true);
            Assert.That(b3DistanceJoint_IsLimitEnabled(jointId) == true);

            b3DistanceJoint_SetLengthRange(jointId, 1.0f, 5.0f);
            Assert.That(b3DistanceJoint_GetMinLength(jointId) == 1.0f);
            Assert.That(b3DistanceJoint_GetMaxLength(jointId) == 5.0f);

            float currentLength = b3DistanceJoint_GetCurrentLength(jointId);

            b3DistanceJoint_EnableMotor(jointId, true);
            Assert.That(b3DistanceJoint_IsMotorEnabled(jointId) == true);

            b3DistanceJoint_SetMotorSpeed(jointId, 1.5f);
            Assert.That(b3DistanceJoint_GetMotorSpeed(jointId) == 1.5f);

            b3DistanceJoint_SetMaxMotorForce(jointId, 25.0f);
            Assert.That(b3DistanceJoint_GetMaxMotorForce(jointId) == 25.0f);

            float motorForce = b3DistanceJoint_GetMotorForce(jointId);

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestFilterJoint()
        {
            JointFixture f = CreateJointFixture();

            // The filter joint has no type-specific API. It only disables collision and
            // keeps both bodies in the same island.
            B3FilterJointDef def = b3DefaultFilterJointDef();
            def.@base.bodyIdA = f.groundId;
            def.@base.bodyIdB = f.bodyId;
            B3JointId jointId = b3CreateFilterJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_filterJoint) != 0)
            {
                return 1;
            }

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestMotorJoint()
        {
            JointFixture f = CreateJointFixture();

            B3MotorJointDef def = b3DefaultMotorJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreateMotorJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_motorJoint) != 0)
            {
                return 1;
            }

            Vector3 linearVelocity = new Vector3(1.0f, 2.0f, 3.0f);
            b3MotorJoint_SetLinearVelocity(jointId, linearVelocity);
            Vector3 gotLinear = b3MotorJoint_GetLinearVelocity(jointId);
            Assert.That(gotLinear.X == 1.0f && gotLinear.Y == 2.0f && gotLinear.Z == 3.0f);

            Vector3 angularVelocity = new Vector3(0.1f, 0.2f, 0.3f);
            b3MotorJoint_SetAngularVelocity(jointId, angularVelocity);
            Vector3 gotAngular = b3MotorJoint_GetAngularVelocity(jointId);
            Assert.That(gotAngular.X == 0.1f && gotAngular.Y == 0.2f && gotAngular.Z == 0.3f);

            b3MotorJoint_SetMaxVelocityForce(jointId, 500.0f);
            Assert.That(b3MotorJoint_GetMaxVelocityForce(jointId) == 500.0f);

            b3MotorJoint_SetMaxVelocityTorque(jointId, 600.0f);
            Assert.That(b3MotorJoint_GetMaxVelocityTorque(jointId) == 600.0f);

            b3MotorJoint_SetLinearHertz(jointId, 3.0f);
            Assert.That(b3MotorJoint_GetLinearHertz(jointId) == 3.0f);

            b3MotorJoint_SetLinearDampingRatio(jointId, 0.8f);
            Assert.That(b3MotorJoint_GetLinearDampingRatio(jointId) == 0.8f);

            b3MotorJoint_SetAngularHertz(jointId, 4.0f);
            Assert.That(b3MotorJoint_GetAngularHertz(jointId) == 4.0f);

            b3MotorJoint_SetAngularDampingRatio(jointId, 0.9f);
            Assert.That(b3MotorJoint_GetAngularDampingRatio(jointId) == 0.9f);

            b3MotorJoint_SetMaxSpringForce(jointId, 700.0f);
            Assert.That(b3MotorJoint_GetMaxSpringForce(jointId) == 700.0f);

            b3MotorJoint_SetMaxSpringTorque(jointId, 800.0f);
            Assert.That(b3MotorJoint_GetMaxSpringTorque(jointId) == 800.0f);

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestMoverJoint()
        {
            JointFixture f = CreateJointFixture();

            B3MoverJointDef def = b3DefaultMoverJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreateMoverJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_moverJoint) != 0)
            {
                return 1;
            }

            Vector3 velocity = new Vector3(1.0f, 2.0f, -3.0f);
            b3MoverJoint_SetLinearVelocity(jointId, velocity);
            Vector3 gotVelocity = b3MoverJoint_GetLinearVelocity(jointId);
            Assert.That(gotVelocity.X == 1.0f && gotVelocity.Y == 2.0f && gotVelocity.Z == -3.0f);

            // The y axis has no force budget, so it must stay at rest while x and z reach the target
            float maxForce = 1000.0f;
            b3MoverJoint_SetMaxVelocityForce(jointId, maxForce);
            float gotForce = b3MoverJoint_GetMaxVelocityForce(jointId);
            Assert.That(gotForce == 1000.0f);

            for (int i = 0; i < 30; ++i)
            {
                b3World_Step(f.worldId, 1.0f / 60.0f, 4);
            }

            Vector3 v = b3Body_GetLinearVelocity(f.bodyId);
            Assert.That((v.X - 1.0f), Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That(v.Y, Is.InRange(-1.0e-4f, 1.0e-4f));
            Assert.That((v.Z + 3.0f), Is.InRange(-1.0e-4f, 1.0e-4f));

            Vector3 w = b3Body_GetAngularVelocity(f.bodyId);
            Assert.That(w.X == 0.0f && w.Y == 0.0f && w.Z == 0.0f);

            return FinishJoint(jointId, f.worldId);
        }

        /// <summary>
        /// A box held up by a pogo spring under gravity should settle at the rest length
        /// </summary>
        [Test(ExpectedResult = 0)]
        public static int TestPogoJoint()
        {
            JointFixture f = CreateJointFixture();
            b3World_SetGravity(f.worldId, new Vector3(0.0f, -10.0f, 0.0f));

            float restLength = 2.0f;
            float mass = b3Body_GetMass(f.bodyId);

            B3PogoJointDef def = b3DefaultPogoJointDef();
            def.@base.bodyIdA = f.groundId;
            def.@base.bodyIdB = f.bodyId;
            def.@base.localFrameA.p = new Vector3(0.0f, 1.0f, 0.0f);
            def.@base.localFrameB.p = Vector3.Zero;
            def.normal = b3Vec3_axisY;
            def.restLength = restLength;
            def.hertz = 2.0f;
            def.dampingRatio = 1.0f;
            def.maxCompressionForce = 100.0f * 10.0f * mass;
            def.maxTensionForce = 100.0f * 10.0f * mass;
            B3JointId jointId = b3CreatePogoJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_pogoJoint) != 0)
            {
                return 1;
            }

            b3PogoJoint_SetRestLength(jointId, restLength);
            Assert.That(b3PogoJoint_GetRestLength(jointId) == restLength);

            b3PogoJoint_SetSpringHertz(jointId, 3.0f);
            Assert.That(b3PogoJoint_GetSpringHertz(jointId) == 3.0f);

            b3PogoJoint_SetSpringDampingRatio(jointId, 0.9f);
            Assert.That(b3PogoJoint_GetSpringDampingRatio(jointId) == 0.9f);

            float maxTension = 50.0f * 10.0f * mass;
            b3PogoJoint_SetMaxTensionForce(jointId, maxTension);
            Assert.That(b3PogoJoint_GetMaxTensionForce(jointId) == maxTension);

            float maxCompression = 60.0f * 10.0f * mass;
            b3PogoJoint_SetMaxCompressionForce(jointId, maxCompression);
            Assert.That(b3PogoJoint_GetMaxCompressionForce(jointId) == maxCompression);

            Vector3 normal = b3Normalize(new Vector3(0.2f, 1.0f, 0.0f));
            b3PogoJoint_SetNormal(jointId, normal);
            Vector3 gotNormal = b3PogoJoint_GetNormal(jointId);
            Assert.That(gotNormal.X == normal.X && gotNormal.Y == normal.Y && gotNormal.Z == normal.Z);
            b3PogoJoint_SetNormal(jointId, b3Vec3_axisY);

            // Starts stretched by one meter
            Assert.That((b3PogoJoint_GetCurrentLength(jointId) - 3.0f), Is.InRange(-1.0e-5f, 1.0e-5f));

            for (int i = 0; i < 300; ++i)
            {
                b3World_Step(f.worldId, 1.0f / 60.0f, 4);
            }

            Assert.That((b3PogoJoint_GetCurrentLength(jointId) - restLength), Is.InRange(-0.01f, 0.01f));
            Assert.That(b3Body_GetLinearVelocity(f.bodyId).Y, Is.InRange(-0.01f, 0.01f));

            // Holding the weight takes an impulse of m * g * h each sub-step
            Assert.That((b3PogoJoint_GetImpulse(jointId) - mass * 10.0f / 240.0f), Is.InRange(-(0.001f * mass), (0.001f * mass)));

            Vector3 force = b3Joint_GetConstraintForce(jointId);
            Assert.That((force.Y - mass * 10.0f), Is.InRange(-(0.1f * mass), (0.1f * mass)));

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestPrismaticJoint()
        {
            JointFixture f = CreateJointFixture();

            B3PrismaticJointDef def = b3DefaultPrismaticJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreatePrismaticJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_prismaticJoint) != 0)
            {
                return 1;
            }

            b3PrismaticJoint_EnableSpring(jointId, true);
            Assert.That(b3PrismaticJoint_IsSpringEnabled(jointId) == true);

            b3PrismaticJoint_SetSpringHertz(jointId, 5.0f);
            Assert.That(b3PrismaticJoint_GetSpringHertz(jointId) == 5.0f);

            b3PrismaticJoint_SetSpringDampingRatio(jointId, 0.5f);
            Assert.That(b3PrismaticJoint_GetSpringDampingRatio(jointId) == 0.5f);

            b3PrismaticJoint_SetTargetTranslation(jointId, 1.0f);
            Assert.That(b3PrismaticJoint_GetTargetTranslation(jointId) == 1.0f);

            b3PrismaticJoint_EnableLimit(jointId, true);
            Assert.That(b3PrismaticJoint_IsLimitEnabled(jointId) == true);

            b3PrismaticJoint_SetLimits(jointId, -2.0f, 2.0f);
            Assert.That(b3PrismaticJoint_GetLowerLimit(jointId) == -2.0f);
            Assert.That(b3PrismaticJoint_GetUpperLimit(jointId) == 2.0f);

            b3PrismaticJoint_EnableMotor(jointId, true);
            Assert.That(b3PrismaticJoint_IsMotorEnabled(jointId) == true);

            b3PrismaticJoint_SetMotorSpeed(jointId, 1.5f);
            Assert.That(b3PrismaticJoint_GetMotorSpeed(jointId) == 1.5f);

            b3PrismaticJoint_SetMaxMotorForce(jointId, 30.0f);
            Assert.That(b3PrismaticJoint_GetMaxMotorForce(jointId) == 30.0f);

            float motorForce = b3PrismaticJoint_GetMotorForce(jointId);
            float translation = b3PrismaticJoint_GetTranslation(jointId);
            float speed = b3PrismaticJoint_GetSpeed(jointId);

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestRevoluteJoint()
        {
            JointFixture f = CreateJointFixture();

            B3RevoluteJointDef def = b3DefaultRevoluteJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreateRevoluteJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_revoluteJoint) != 0)
            {
                return 1;
            }

            b3RevoluteJoint_EnableSpring(jointId, true);
            Assert.That(b3RevoluteJoint_IsSpringEnabled(jointId) == true);

            b3RevoluteJoint_SetSpringHertz(jointId, 5.0f);
            Assert.That(b3RevoluteJoint_GetSpringHertz(jointId) == 5.0f);

            b3RevoluteJoint_SetSpringDampingRatio(jointId, 0.5f);
            Assert.That(b3RevoluteJoint_GetSpringDampingRatio(jointId) == 0.5f);

            b3RevoluteJoint_SetTargetAngle(jointId, 0.5f);
            Assert.That(b3RevoluteJoint_GetTargetAngle(jointId) == 0.5f);

            float angle = b3RevoluteJoint_GetAngle(jointId);

            b3RevoluteJoint_EnableLimit(jointId, true);
            Assert.That(b3RevoluteJoint_IsLimitEnabled(jointId) == true);

            b3RevoluteJoint_SetLimits(jointId, -1.0f, 1.0f);
            Assert.That(b3RevoluteJoint_GetLowerLimit(jointId) == -1.0f);
            Assert.That(b3RevoluteJoint_GetUpperLimit(jointId) == 1.0f);

            b3RevoluteJoint_EnableMotor(jointId, true);
            Assert.That(b3RevoluteJoint_IsMotorEnabled(jointId) == true);

            b3RevoluteJoint_SetMotorSpeed(jointId, 2.0f);
            Assert.That(b3RevoluteJoint_GetMotorSpeed(jointId) == 2.0f);

            b3RevoluteJoint_SetMaxMotorTorque(jointId, 40.0f);
            Assert.That(b3RevoluteJoint_GetMaxMotorTorque(jointId) == 40.0f);

            float motorTorque = b3RevoluteJoint_GetMotorTorque(jointId);

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestSphericalJoint()
        {
            JointFixture f = CreateJointFixture();

            B3SphericalJointDef def = b3DefaultSphericalJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreateSphericalJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_sphericalJoint) != 0)
            {
                return 1;
            }

            b3SphericalJoint_EnableConeLimit(jointId, true);
            Assert.That(b3SphericalJoint_IsConeLimitEnabled(jointId) == true);

            b3SphericalJoint_SetConeLimit(jointId, 0.5f);
            Assert.That(b3SphericalJoint_GetConeLimit(jointId) == 0.5f);

            float coneAngle = b3SphericalJoint_GetConeAngle(jointId);

            b3SphericalJoint_EnableTwistLimit(jointId, true);
            Assert.That(b3SphericalJoint_IsTwistLimitEnabled(jointId) == true);

            b3SphericalJoint_SetTwistLimits(jointId, -0.5f, 0.5f);
            Assert.That(b3SphericalJoint_GetLowerTwistLimit(jointId) == -0.5f);
            Assert.That(b3SphericalJoint_GetUpperTwistLimit(jointId) == 0.5f);

            float twistAngle = b3SphericalJoint_GetTwistAngle(jointId);

            b3SphericalJoint_EnableSpring(jointId, true);
            Assert.That(b3SphericalJoint_IsSpringEnabled(jointId) == true);

            b3SphericalJoint_SetSpringHertz(jointId, 5.0f);
            Assert.That(b3SphericalJoint_GetSpringHertz(jointId) == 5.0f);

            b3SphericalJoint_SetSpringDampingRatio(jointId, 0.5f);
            Assert.That(b3SphericalJoint_GetSpringDampingRatio(jointId) == 0.5f);

            // 90 degrees about z, a unit quaternion that round-trips through storage
            B3Quat targetRotation = new B3Quat { v = new Vector3(0.0f, 0.0f, 0.7071068f), s = 0.7071068f };
            b3SphericalJoint_SetTargetRotation(jointId, targetRotation);
            B3Quat gotRotation = b3SphericalJoint_GetTargetRotation(jointId);
            Assert.That((gotRotation.v.X - targetRotation.v.X), Is.InRange(-1.0e-5f, 1.0e-5f));
            Assert.That((gotRotation.v.Y - targetRotation.v.Y), Is.InRange(-1.0e-5f, 1.0e-5f));
            Assert.That((gotRotation.v.Z - targetRotation.v.Z), Is.InRange(-1.0e-5f, 1.0e-5f));
            Assert.That((gotRotation.s - targetRotation.s), Is.InRange(-1.0e-5f, 1.0e-5f));

            b3SphericalJoint_EnableMotor(jointId, true);
            Assert.That(b3SphericalJoint_IsMotorEnabled(jointId) == true);

            Vector3 motorVelocity = new Vector3(0.1f, 0.2f, 0.3f);
            b3SphericalJoint_SetMotorVelocity(jointId, motorVelocity);
            Vector3 gotMotorVelocity = b3SphericalJoint_GetMotorVelocity(jointId);
            Assert.That(gotMotorVelocity.X == 0.1f && gotMotorVelocity.Y == 0.2f && gotMotorVelocity.Z == 0.3f);

            b3SphericalJoint_SetMaxMotorTorque(jointId, 50.0f);
            Assert.That(b3SphericalJoint_GetMaxMotorTorque(jointId) == 50.0f);

            Vector3 motorTorque = b3SphericalJoint_GetMotorTorque(jointId);

            return FinishJoint(jointId, f.worldId);
        }

        [Test]
        public static void TestSphericalMotorFrame()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_kinematicBody;
            bodyDef.angularVelocity = new Vector3(0.0f, 2.0f, 0.0f);
            B3BodyId bodyIdA = b3CreateBody(worldId, bodyDef);

            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.angularVelocity = b3Vec3_zero;
            B3BodyId bodyIdB = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeCubeHull(0.5f);
            b3CreateHullShape(bodyIdB, shapeDef, box.@base);

            Vector3 motorVelocity = new Vector3(1.0f, 0.0f, 0.0f);
            B3SphericalJointDef jointDef = b3DefaultSphericalJointDef();
            jointDef.@base.bodyIdA = bodyIdA;
            jointDef.@base.bodyIdB = bodyIdB;
            jointDef.enableMotor = true;
            jointDef.maxMotorTorque = 1000.0f;
            jointDef.motorVelocity = motorVelocity;
            B3JointId jointId = b3CreateSphericalJoint(worldId, jointDef);

            for (int i = 0; i < 120; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            Vector3 relativeVelocity = b3Sub(b3Body_GetAngularVelocity(bodyIdB), b3Body_GetAngularVelocity(bodyIdA));
            Vector3 localVelocity = b3InvRotateVector(b3Body_GetRotation(bodyIdA), relativeVelocity);
            Assert.That((localVelocity.X - motorVelocity.X), Is.InRange(-0.02f, 0.02f));
            Assert.That((localVelocity.Y - motorVelocity.Y), Is.InRange(-0.02f, 0.02f));
            Assert.That((localVelocity.Z - motorVelocity.Z), Is.InRange(-0.02f, 0.02f));

            Assert.That(b3Joint_IsValid(jointId));
            b3DestroyWorld(worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestWeldJoint()
        {
            JointFixture f = CreateJointFixture();

            B3WeldJointDef def = b3DefaultWeldJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreateWeldJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_weldJoint) != 0)
            {
                return 1;
            }

            b3WeldJoint_SetLinearHertz(jointId, 3.0f);
            Assert.That(b3WeldJoint_GetLinearHertz(jointId) == 3.0f);

            b3WeldJoint_SetLinearDampingRatio(jointId, 0.5f);
            Assert.That(b3WeldJoint_GetLinearDampingRatio(jointId) == 0.5f);

            b3WeldJoint_SetAngularHertz(jointId, 4.0f);
            Assert.That(b3WeldJoint_GetAngularHertz(jointId) == 4.0f);

            b3WeldJoint_SetAngularDampingRatio(jointId, 0.7f);
            Assert.That(b3WeldJoint_GetAngularDampingRatio(jointId) == 0.7f);

            return FinishJoint(jointId, f.worldId);
        }

        [Test(ExpectedResult = 0)]
        public static int TestWheelJoint()
        {
            JointFixture f = CreateJointFixture();

            B3WheelJointDef def = b3DefaultWheelJointDef();
            SetCommonFrames(ref def.@base, f);
            B3JointId jointId = b3CreateWheelJoint(f.worldId, def);

            if (ExerciseJointBase(jointId, f.worldId, f.groundId, f.bodyId, B3JointType.b3_wheelJoint) != 0)
            {
                return 1;
            }

            b3WheelJoint_EnableSuspension(jointId, true);
            Assert.That(b3WheelJoint_IsSuspensionEnabled(jointId) == true);

            b3WheelJoint_SetSuspensionHertz(jointId, 5.0f);
            Assert.That(b3WheelJoint_GetSuspensionHertz(jointId) == 5.0f);

            b3WheelJoint_SetSuspensionDampingRatio(jointId, 0.5f);
            Assert.That(b3WheelJoint_GetSuspensionDampingRatio(jointId) == 0.5f);

            b3WheelJoint_EnableSuspensionLimit(jointId, true);
            Assert.That(b3WheelJoint_IsSuspensionLimitEnabled(jointId) == true);

            b3WheelJoint_SetSuspensionLimits(jointId, -1.0f, 1.0f);
            Assert.That(b3WheelJoint_GetLowerSuspensionLimit(jointId) == -1.0f);
            Assert.That(b3WheelJoint_GetUpperSuspensionLimit(jointId) == 1.0f);

            b3WheelJoint_EnableSpinMotor(jointId, true);
            Assert.That(b3WheelJoint_IsSpinMotorEnabled(jointId) == true);

            b3WheelJoint_SetSpinMotorSpeed(jointId, 6.0f);
            Assert.That(b3WheelJoint_GetSpinMotorSpeed(jointId) == 6.0f);

            b3WheelJoint_SetMaxSpinTorque(jointId, 35.0f);
            Assert.That(b3WheelJoint_GetMaxSpinTorque(jointId) == 35.0f);

            float spinSpeed = b3WheelJoint_GetSpinSpeed(jointId);
            float spinTorque = b3WheelJoint_GetSpinTorque(jointId);

            b3WheelJoint_EnableSteering(jointId, true);
            Assert.That(b3WheelJoint_IsSteeringEnabled(jointId) == true);

            b3WheelJoint_SetSteeringHertz(jointId, 7.0f);
            Assert.That(b3WheelJoint_GetSteeringHertz(jointId) == 7.0f);

            b3WheelJoint_SetSteeringDampingRatio(jointId, 0.8f);
            Assert.That(b3WheelJoint_GetSteeringDampingRatio(jointId) == 0.8f);

            b3WheelJoint_SetMaxSteeringTorque(jointId, 45.0f);
            Assert.That(b3WheelJoint_GetMaxSteeringTorque(jointId) == 45.0f);

            b3WheelJoint_EnableSteeringLimit(jointId, true);
            Assert.That(b3WheelJoint_IsSteeringLimitEnabled(jointId) == true);

            b3WheelJoint_SetSteeringLimits(jointId, -0.6f, 0.6f);
            Assert.That(b3WheelJoint_GetLowerSteeringLimit(jointId) == -0.6f);
            Assert.That(b3WheelJoint_GetUpperSteeringLimit(jointId) == 0.6f);

            b3WheelJoint_SetTargetSteeringAngle(jointId, 0.25f);
            Assert.That(b3WheelJoint_GetTargetSteeringAngle(jointId) == 0.25f);

            float steeringAngle = b3WheelJoint_GetSteeringAngle(jointId);
            float steeringTorque = b3WheelJoint_GetSteeringTorque(jointId);

            return FinishJoint(jointId, f.worldId);
        }

        /// <summary>
        /// The body starts at -3 radians with a spring target of +3. The short way crosses pi and never
        /// comes near zero. The long way sweeps through zero.
        /// </summary>
        public static int CheckSpringShortWay(B3JointType type)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);

            Vector3 axis = type == B3JointType.b3_revoluteJoint ? b3Vec3_axisZ : b3Vec3_axisX;
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.rotation = b3MakeQuatFromAxisAngle(axis, -3.0f);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.1f, 0.1f);
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            B3JointId jointId = default;
            if (type == B3JointType.b3_revoluteJoint)
            {
                B3RevoluteJointDef def = b3DefaultRevoluteJointDef();
                def.@base.bodyIdA = groundId;
                def.@base.bodyIdB = bodyId;
                def.enableSpring = true;
                def.hertz = 2.0f;
                def.dampingRatio = 1.0f;
                def.targetAngle = 3.0f;
                jointId = b3CreateRevoluteJoint(worldId, def);
            }
            else
            {
                B3WheelJointDef def = b3DefaultWheelJointDef();
                def.@base.bodyIdA = groundId;
                def.@base.bodyIdB = bodyId;
                def.enableSteering = true;
                def.steeringHertz = 2.0f;
                def.steeringDampingRatio = 1.0f;
                def.maxSteeringTorque = 1000.0f;
                def.targetSteeringAngle = 3.0f;
                jointId = b3CreateWheelJoint(worldId, def);
            }

            float startAngle = type == B3JointType.b3_revoluteJoint ? b3RevoluteJoint_GetAngle(jointId) : b3WheelJoint_GetSteeringAngle(jointId);
            Assert.That((startAngle + 3.0f), Is.InRange(-0.01f, 0.01f));

            float closestToZero = B3_PI;
            float angle = startAngle;
            for (int i = 0; i < 180; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                angle = type == B3JointType.b3_revoluteJoint ? b3RevoluteJoint_GetAngle(jointId) : b3WheelJoint_GetSteeringAngle(jointId);
                closestToZero = b3MinFloat(closestToZero, MathF.Abs(angle));
            }

            Assert.That(closestToZero > 2.5f);
            Assert.That((angle - 3.0f), Is.InRange(-0.05f, 0.05f));

            b3DestroyWorld(worldId);
            return 0;
        }

        [Test(ExpectedResult = 0)]
        public static int TestRevoluteSpringShortWay()
        {
            return CheckSpringShortWay(B3JointType.b3_revoluteJoint);
        }

        [Test(ExpectedResult = 0)]
        public static int TestWheelSteeringShortWay()
        {
            return CheckSpringShortWay(B3JointType.b3_wheelJoint);
        }

        public static void SetHeldFrames(ref B3JointDef @base, B3BodyId groundId, B3BodyId bodyId, Vector3 origin, Vector3 anchor, B3Quat q)
        {
            @base.bodyIdA = groundId;
            @base.bodyIdB = bodyId;
            @base.localFrameA = new B3Transform { p = b3Add(origin, anchor), q = q };
            @base.localFrameB = new B3Transform { p = anchor, q = q };
        }

        /// <summary>
        /// A box held still under gravity by one joint. The force at the anchor carries the weight and the
        /// torque cancels the moment of that force about the center of mass.
        /// </summary>
        public static int CheckHeldWeight(B3JointType type, float anchorOffset)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = new Vector3(0.0f, -10.0f, 0.0f);
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef groundDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, groundDef);

            Vector3 origin = new Vector3(0.0f, 4.0f, 0.0f);
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(origin.X, origin.Y, origin.Z);
            bodyDef.enableSleep = false;
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.25f, 1.0f);
            b3CreateHullShape(bodyId, shapeDef, box.@base);

            // Yaw keeps the frame x and z axes level, so neither a slider nor a free spin axis takes gravity
            B3Quat q = b3MakeQuatFromAxisAngle(b3Vec3_axisY, 0.5f);
            Vector3 anchor = b3RotateVector(q, new Vector3(0.0f, 0.0f, anchorOffset));

            B3JointId jointId = b3_nullJointId;
            switch (type)
            {
                case B3JointType.b3_motionLockJoint:
                    {
                        B3MotionLockJointDef def = b3DefaultMotionLockJointDef();
                        SetHeldFrames(ref def.@base, groundId, bodyId, origin, anchor, q);
                        def.lockLinearX = true;
                        def.lockLinearY = true;
                        def.lockLinearZ = true;
                        def.lockAngularXY = true;
                        jointId = b3CreateMotionLockJoint(worldId, def);
                    }
                    break;

                case B3JointType.b3_prismaticJoint:
                    {
                        B3PrismaticJointDef def = b3DefaultPrismaticJointDef();
                        SetHeldFrames(ref def.@base, groundId, bodyId, origin, anchor, q);
                        jointId = b3CreatePrismaticJoint(worldId, def);
                    }
                    break;

                case B3JointType.b3_revoluteJoint:
                    {
                        B3RevoluteJointDef def = b3DefaultRevoluteJointDef();
                        SetHeldFrames(ref def.@base, groundId, bodyId, origin, anchor, q);
                        jointId = b3CreateRevoluteJoint(worldId, def);
                    }
                    break;

                case B3JointType.b3_sphericalJoint:
                    {
                        B3SphericalJointDef def = b3DefaultSphericalJointDef();
                        SetHeldFrames(ref def.@base, groundId, bodyId, origin, anchor, q);
                        jointId = b3CreateSphericalJoint(worldId, def);
                    }
                    break;

                case B3JointType.b3_weldJoint:
                    {
                        B3WeldJointDef def = b3DefaultWeldJointDef();
                        SetHeldFrames(ref def.@base, groundId, bodyId, origin, anchor, q);
                        jointId = b3CreateWeldJoint(worldId, def);
                    }
                    break;

                case B3JointType.b3_wheelJoint:
                    {
                        B3WheelJointDef def = b3DefaultWheelJointDef();
                        SetHeldFrames(ref def.@base, groundId, bodyId, origin, anchor, q);
                        jointId = b3CreateWheelJoint(worldId, def);
                    }
                    break;

                default:
                    do
                    {
                        if (0 == 0)
                        {
                            Console.WriteLine("condition false: false");
                            return 1;
                        }
                    }
                    while (false);
                    break;
            }

            for (int i = 0; i < 120; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            float weight = 10.0f * b3Body_GetMass(bodyId);
            Vector3 expectedForce = new Vector3(0.0f, weight, 0.0f);
            Vector3 expectedTorque = b3Neg(b3Cross(anchor, expectedForce));

            Vector3 force = b3Joint_GetConstraintForce(jointId);
            Vector3 torque = b3Joint_GetConstraintTorque(jointId);
            Assert.That(b3Length(b3Sub(force, expectedForce)), Is.InRange(-(0.02f * weight), (0.02f * weight)));
            Assert.That(b3Length(b3Sub(torque, expectedTorque)), Is.InRange(-(0.02f * weight), (0.02f * weight)));

            float torqueLength = b3Length(expectedTorque);
            b3Joint_SetForceThreshold(jointId, float.MaxValue);
            b3Joint_SetTorqueThreshold(jointId, 1.1f * torqueLength + 0.05f * weight);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(b3World_GetJointEvents(worldId).count == 0);

            if (torqueLength > 0.1f * weight)
            {
                b3Joint_SetTorqueThreshold(jointId, 0.9f * torqueLength);
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                B3JointEvents events = b3World_GetJointEvents(worldId);
                Assert.That(events.count == 1 && (events.jointEvents[0].jointId.index1 == jointId.index1 && events.jointEvents[0].jointId.world0 == jointId.world0 && events.jointEvents[0].jointId.generation == jointId.generation));
            }

            b3Joint_SetTorqueThreshold(jointId, float.MaxValue);

            // A body that cannot rotate needs no angular impulse, so none may linger for warm starting
            b3Body_SetFixedRotation(bodyId, true);
            b3World_Step(worldId, 1.0f / 60.0f, 4);

            force = b3Joint_GetConstraintForce(jointId);
            torque = b3Joint_GetConstraintTorque(jointId);
            Assert.That(b3Length(b3Sub(force, expectedForce)), Is.InRange(-(0.02f * weight), (0.02f * weight)));
            Assert.That(b3Length(torque) == 0.0f);

            b3DestroyWorld(worldId);
            return 0;
        }

        [Test(ExpectedResult = 0)]
        public static int TestConstraintForceAndTorque()
        {
            Span<B3JointType> offsetTypes = [B3JointType.b3_motionLockJoint, B3JointType.b3_prismaticJoint, B3JointType.b3_revoluteJoint, B3JointType.b3_weldJoint, B3JointType.b3_wheelJoint];

            for (int i = 0; i < (int)((ulong)(5 * Unsafe.SizeOf<B3JointType>()) / (ulong)Unsafe.SizeOf<B3JointType>()); ++i)
            {
                if (CheckHeldWeight(offsetTypes[i], 0.0f) != 0 || CheckHeldWeight(offsetTypes[i], 0.5f) != 0)
                {
                    Console.WriteLine($"joint type {(int)offsetTypes[i]}");
                    return 1;
                }
            }

            // A ball joint cannot hold a moment, so its anchor sits at the center of mass
            return CheckHeldWeight(B3JointType.b3_sphericalJoint, 0.0f);
        }

        /// <summary>
        /// Issue #117: a joint created with collideConnected false must clear contacts
        /// that already exist between the two bodies.
        /// </summary>
        [Test]
        public static void TestCreateJointClearsContacts()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;

            bodyDef.position = Vector3.Zero;
            B3BodyId bodyIdA = b3CreateBody(worldId, bodyDef);

            // Overlapping so a touching contact forms
            bodyDef.position = new Vector3(0.5f, 0.0f, 0.0f);
            B3BodyId bodyIdB = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = 1.0f;
            B3BoxHull box = b3MakeBoxHull(0.5f, 0.5f, 0.5f);
            b3CreateHullShape(bodyIdA, shapeDef, box.@base);
            b3CreateHullShape(bodyIdB, shapeDef, box.@base);

            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(b3Body_GetContactCapacity(bodyIdA) > 0);

            B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
            jointDef.@base.bodyIdA = bodyIdA;
            jointDef.@base.bodyIdB = bodyIdB;
            jointDef.@base.collideConnected = false;
            b3CreateRevoluteJoint(worldId, jointDef);

            Assert.That(b3Body_GetContactCapacity(bodyIdA) == 0);
            Assert.That(b3Body_GetContactCapacity(bodyIdB) == 0);

            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(b3Body_GetContactCapacity(bodyIdA) == 0);

            b3DestroyWorld(worldId);
        }

        /// <summary>
        /// Issue #164: a joint with no dynamic body lives in the static set even when one body is an awake
        /// kinematic. Disabling and enabling that body has to respect this, whether the joint was created
        /// that way or got there through body type changes.
        /// </summary>
        [Test]
        public static void TestNonDynamicJointDisable()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            B3BodyId bodyIdA = b3CreateBody(worldId, bodyDef);
            bodyDef.position = new Vector3(2.0f, 0.0f, 0.0f);
            B3BodyId bodyIdB = b3CreateBody(worldId, bodyDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3BoxHull box = b3MakeCubeHull(0.5f);
            b3CreateHullShape(bodyIdA, shapeDef, box.@base);
            b3CreateHullShape(bodyIdB, shapeDef, box.@base);

            B3WeldJointDef jointDef = b3DefaultWeldJointDef();
            jointDef.@base.bodyIdA = bodyIdA;
            jointDef.@base.bodyIdB = bodyIdB;
            B3JointId weldId = b3CreateWeldJoint(worldId, jointDef);

            b3Body_SetType(bodyIdA, B3BodyType.b3_staticBody);
            b3Body_SetType(bodyIdB, B3BodyType.b3_kinematicBody);
            b3World_Step(worldId, 1.0f / 60.0f, 4);

            b3Body_Disable(bodyIdB);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            b3Body_Enable(bodyIdB);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(b3Joint_IsValid(weldId));

            b3Body_SetType(bodyIdB, B3BodyType.b3_dynamicBody);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(b3Joint_IsAwake(weldId));

            // Created directly between a static and a kinematic body
            bodyDef.type = B3BodyType.b3_kinematicBody;
            bodyDef.position = new Vector3(4.0f, 0.0f, 0.0f);
            B3BodyId bodyIdC = b3CreateBody(worldId, bodyDef);
            b3CreateHullShape(bodyIdC, shapeDef, box.@base);

            B3RevoluteJointDef revoluteDef = b3DefaultRevoluteJointDef();
            revoluteDef.@base.bodyIdA = bodyIdA;
            revoluteDef.@base.bodyIdB = bodyIdC;
            B3JointId revoluteId = b3CreateRevoluteJoint(worldId, revoluteDef);

            b3Body_Disable(bodyIdC);
            b3Body_Enable(bodyIdC);
            b3World_Step(worldId, 1.0f / 60.0f, 4);
            Assert.That(b3Joint_IsAwake(revoluteId) == false);

            b3DestroyWorld(worldId);
        }

        public static B3JointId CreateReleaseJoint(JointFixture f, int releaseCase)
        {
            switch (releaseCase)
            {
                case (int)ReleaseCase.e_motorSpringForce:
                case (int)ReleaseCase.e_motorLinearHertz:
                    {
                        B3MotorJointDef def = b3DefaultMotorJointDef();
                        SetCommonFrames(ref def.@base, f);
                        def.linearHertz = 5.0f;
                        def.linearDampingRatio = 1.0f;
                        def.maxSpringForce = 1000.0f;
                        return b3CreateMotorJoint(f.worldId, def);
                    }
                    break;

                case (int)ReleaseCase.e_motorVelocityForce:
                    {
                        B3MotorJointDef def = b3DefaultMotorJointDef();
                        SetCommonFrames(ref def.@base, f);
                        def.maxVelocityForce = 1000.0f;
                        return b3CreateMotorJoint(f.worldId, def);
                    }
                    break;

                case (int)ReleaseCase.e_motorSpringTorque:
                case (int)ReleaseCase.e_motorAngularHertz:
                    {
                        B3MotorJointDef def = b3DefaultMotorJointDef();
                        SetCommonFrames(ref def.@base, f);
                        def.angularHertz = 5.0f;
                        def.angularDampingRatio = 1.0f;
                        def.maxSpringTorque = 1000.0f;
                        return b3CreateMotorJoint(f.worldId, def);
                    }
                    break;

                case (int)ReleaseCase.e_motorVelocityTorque:
                    {
                        B3MotorJointDef def = b3DefaultMotorJointDef();
                        SetCommonFrames(ref def.@base, f);
                        def.maxVelocityTorque = 1000.0f;
                        return b3CreateMotorJoint(f.worldId, def);
                    }
                    break;

                case (int)ReleaseCase.e_distanceHertz:
                case (int)ReleaseCase.e_distanceLimit:
                    {
                        B3DistanceJointDef def = b3DefaultDistanceJointDef();
                        def.@base.bodyIdA = f.groundId;
                        def.@base.bodyIdB = f.bodyId;
                        def.@base.localFrameA.p = new Vector3(0.0f, 6.0f, 0.0f);
                        def.length = 2.0f;
                        def.enableSpring = true;
                        if (releaseCase == (int)ReleaseCase.e_distanceHertz)
                        {
                            def.hertz = 5.0f;
                            def.dampingRatio = 1.0f;
                        }
                        else
                        {
                            def.enableLimit = true;
                            def.maxLength = 2.0f;
                        }
                        return b3CreateDistanceJoint(f.worldId, def);
                    }
                    break;

                default:
                    {
                        B3ParallelJointDef def = b3DefaultParallelJointDef();
                        SetCommonFrames(ref def.@base, f);
                        def.hertz = 5.0f;
                        def.dampingRatio = 1.0f;
                        def.maxTorque = 1000.0f;
                        return b3CreateParallelJoint(f.worldId, def);
                    }
                    break;
            }
        }

        public static void ReleaseJoint(B3JointId jointId, int releaseCase)
        {
            switch (releaseCase)
            {
                case (int)ReleaseCase.e_motorSpringForce:
                    b3MotorJoint_SetMaxSpringForce(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_motorLinearHertz:
                    b3MotorJoint_SetLinearHertz(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_motorVelocityForce:
                    b3MotorJoint_SetMaxVelocityForce(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_motorSpringTorque:
                    b3MotorJoint_SetMaxSpringTorque(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_motorAngularHertz:
                    b3MotorJoint_SetAngularHertz(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_motorVelocityTorque:
                    b3MotorJoint_SetMaxVelocityTorque(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_distanceHertz:
                    b3DistanceJoint_SetSpringHertz(jointId, 0.0f);
                    break;

                case (int)ReleaseCase.e_distanceLimit:
                    b3DistanceJoint_EnableLimit(jointId, false);
                    break;

                default:
                    b3ParallelJoint_SetMaxTorque(jointId, 0.0f);
                    break;
            }
        }

        /// <summary>
        /// A joint term that is switched off must let go of a loaded body, not keep warm starting the impulse that held it
        /// </summary>
        [Test]
        public static void TestJointReleasesLoad()
        {
            for (int releaseCase = 0; releaseCase < (int)ReleaseCase.e_releaseCaseCount; ++releaseCase)
            {
                JointFixture f = CreateJointFixture();
                B3JointId jointId = CreateReleaseJoint(f, releaseCase);

                bool angular = releaseCase == (int)ReleaseCase.e_motorSpringTorque || releaseCase == (int)ReleaseCase.e_motorAngularHertz || releaseCase == (int)ReleaseCase.e_motorVelocityTorque || releaseCase == (int)ReleaseCase.e_parallelTorque;

                // Unit cube, so 1 kg and 1/6 kg m^2
                Vector3 force = angular ? b3Vec3_zero : new Vector3(0.0f, -10.0f, 0.0f);
                Vector3 torque = angular ? new Vector3(1.0f, 0.0f, 0.0f) : b3Vec3_zero;

                for (int i = 0; i < 120; ++i)
                {
                    if (i == 60)
                    {
                        Vector3 v = b3Body_GetLinearVelocity(f.bodyId);
                        Vector3 w = b3Body_GetAngularVelocity(f.bodyId);
                        Assert.That(b3Length(v) < 0.1f && b3Length(w) < 0.1f);
                        ReleaseJoint(jointId, releaseCase);
                    }

                    b3Body_ApplyForceToCenter(f.bodyId, force, true);
                    b3Body_ApplyTorque(f.bodyId, torque, true);
                    b3World_Step(f.worldId, 1.0f / 60.0f, 4);
                }

                // Free motion after one second is 10 m/s and 6 rad/s
                if (angular)
                {
                    Vector3 w = b3Body_GetAngularVelocity(f.bodyId);
                    Assert.That(w.X > 5.0f);
                }
                else
                {
                    Vector3 v = b3Body_GetLinearVelocity(f.bodyId);
                    Assert.That(v.Y < -9.0f);
                }

                b3DestroyWorld(f.worldId);
            }
        }

        /// <summary>
        /// Issue #208. Joints to one kinematic body share graph colors, so a multithreaded warm start or solve must never
        /// store to the kinematic body. Only ThreadSanitizer sees the race itself; this checks the kinematic body is untouched.
        /// </summary>
        [Test]
        public static void TestKinematicJointFan()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.workerCount = 8;
            B3WorldId worldId = b3CreateWorld(worldDef);

            Vector3 anchorVelocity = new Vector3(1.0f, 0.0f, 0.0f);
            B3BodyDef anchorDef = b3DefaultBodyDef();
            anchorDef.type = B3BodyType.b3_kinematicBody;
            anchorDef.linearVelocity = anchorVelocity;
            B3BodyId anchorId = b3CreateBody(worldId, anchorDef);

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            B3Sphere sphere = new B3Sphere { center = Vector3.Zero, radius = 0.25f };

            const int e_jointTypeCount = 4;
            const int e_bodyCount = 128;

            for (int i = 0; i < e_bodyCount; ++i)
            {
                // Spaced so the spheres never touch, only joints
                Vector3 p = new Vector3((i % 16), 2.0f + (i / 16), 0.0f);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(p.X, p.Y, p.Z);
                B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));

                switch (i % e_jointTypeCount)
                {
                    case 0:
                        {
                            B3MotorJointDef def = b3DefaultMotorJointDef();
                            def.@base.bodyIdA = anchorId;
                            def.@base.bodyIdB = bodyId;
                            def.@base.localFrameA.p = p;
                            def.linearHertz = 4.0f;
                            def.linearDampingRatio = 0.7f;
                            def.maxSpringForce = 1000.0f;
                            def.maxVelocityForce = 100.0f;
                            b3CreateMotorJoint(worldId, def);
                        }
                        break;

                    case 1:
                        {
                            B3SphericalJointDef def = b3DefaultSphericalJointDef();
                            def.@base.bodyIdA = anchorId;
                            def.@base.bodyIdB = bodyId;
                            def.@base.localFrameA.p = p;
                            b3CreateSphericalJoint(worldId, def);
                        }
                        break;

                    case 2:
                        {
                            B3WeldJointDef def = b3DefaultWeldJointDef();
                            def.@base.bodyIdA = anchorId;
                            def.@base.bodyIdB = bodyId;
                            def.@base.localFrameA.p = p;
                            b3CreateWeldJoint(worldId, def);
                        }
                        break;

                    default:
                        {
                            B3DistanceJointDef def = b3DefaultDistanceJointDef();
                            def.@base.bodyIdA = anchorId;
                            def.@base.bodyIdB = bodyId;
                            def.@base.localFrameA.p = p;
                            def.length = 0.5f;
                            def.enableSpring = true;
                            def.hertz = 2.0f;
                            def.dampingRatio = 0.5f;
                            b3CreateDistanceJoint(worldId, def);
                        }
                        break;
                }
            }

            for (int i = 0; i < 20; ++i)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            Vector3 v = b3Body_GetLinearVelocity(anchorId);
            Vector3 w = b3Body_GetAngularVelocity(anchorId);
            Assert.That(v.X == anchorVelocity.X && v.Y == anchorVelocity.Y && v.Z == anchorVelocity.Z);
            Assert.That(w.X == 0.0f && w.Y == 0.0f && w.Z == 0.0f);

            b3DestroyWorld(worldId);
        }
    }
}
