// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Capsules;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3ParallelJoints;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3TireJoints;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET.Shared
{
    public static class Wagons
    {
        public const int WAGON_RING_COUNT = 12;

        public static string[] g_wagonGaitNames = ["back", "halt", "walk", "trot", "canter", "gallop"];

        public static WagonTuning GetDefaultWagonTuning()
        {
            WagonTuning tuning = default;

            // Enough travel that bumps land on the spring rather than the bump stop. The empty wagon rides
            // about a third of the way into it, leaving two thirds for compression.
            tuning.suspensionTravel = 0.2f;
            tuning.suspensionRestLength = 0.30f;
            tuning.suspensionHertz = 2.0f;

            // Light bump damping lets a wheel climb an edge without slamming the chassis up. Heavy rebound
            // damping keeps it from bouncing after.
            tuning.suspensionDampingRatio = 1.0f;
            tuning.bumpDampingRatio = 0.15f;
            tuning.maxSuspensionForce = 1.0f;

            // A wheel that bottoms out on a rock at speed sinks into it a little instead of throwing the
            // chassis.
            tuning.bumpStopHertz = 5.0f;
            tuning.bumpStopDampingRatio = 1.0f;

            // Iron tires on a dirt road. The wagon tips at half track over center of mass height, about 0.9 g,
            // so the tires slide well before that.
            tuning.lateralFriction = 0.55f;
            tuning.rollingFriction = 0.55f;
            tuning.rollingResistance = 0.02f;

            // Enough to lock the rear wheels, so the brake is limited by the tire grip
            tuning.brakeForce = 0.5f;
            tuning.tireForceHeight = 0.0f;

            tuning.draftGain = 5.0f;
            tuning.draft[(int)WagonGait.e_wagonBack] = 0.1f;
            tuning.draft[(int)WagonGait.e_wagonHalt] = 0.0f;
            tuning.draft[(int)WagonGait.e_wagonWalk] = 0.1f;
            tuning.draft[(int)WagonGait.e_wagonTrot] = 0.15f;
            tuning.draft[(int)WagonGait.e_wagonCanter] = 0.2f;
            tuning.draft[(int)WagonGait.e_wagonGallop] = 0.25f;
            tuning.holdback = 0.15f;

            // A draft horse can briefly pull well over its working draft, enough to roll a wheel over a log
            // or start a stalled wagon up a steep pitch
            tuning.strainDraft = 0.6f;
            tuning.strainSpeed = 0.5f;
            tuning.strainDuration = 3.0f;
            tuning.strainRecovery = 6.0f;

            tuning.gaitSpeed[(int)WagonGait.e_wagonBack] = -1.0f;
            tuning.gaitSpeed[(int)WagonGait.e_wagonHalt] = 0.0f;
            tuning.gaitSpeed[(int)WagonGait.e_wagonWalk] = 1.6f;
            tuning.gaitSpeed[(int)WagonGait.e_wagonTrot] = 4.0f;
            tuning.gaitSpeed[(int)WagonGait.e_wagonCanter] = 7.0f;
            tuning.gaitSpeed[(int)WagonGait.e_wagonGallop] = 12.0f;

            tuning.maxSteer = 0.25f * B3_PI;

            // A horse will not take a turn harder than this, so the cramp angle closes as the speed rises
            tuning.maxLateralAcceleration = 0.35f;

            // A horse at the end of 2.5 m shafts sidesteps about 1.3 m/s at this rate
            tuning.steerRate = B3_PI / 6.0f;

            // A wheel first touches a log as tall as its hub at a normal near level. Rejecting that lets the
            // wheel sink in until the normal is shallow, and then the bump stop kicks.
            tuning.maxGroundAngle = 85.0f * B3_PI / 180.0f;

            tuning.rollHertz = 1.0f;
            tuning.rollDampingRatio = 1.0f;
            tuning.maxRollTorque = 1.0f;

            tuning.horsePitchHertz = 3.0f;
            tuning.horsePitchDampingRatio = 1.0f;

            // Steep enough to climb any hill the draft can, and a drop shallow enough that the horse stays clear
            // of the default hull
            tuning.minShaftPitch = -25.0f * B3_PI / 180.0f;
            tuning.maxShaftPitch = 0.25f * B3_PI;
            tuning.minHorsePitch = -25.0f * B3_PI / 180.0f;
            tuning.maxHorsePitch = 35.0f * B3_PI / 180.0f;

            tuning.bumperFriction = 0.1f;
            return tuning;
        }

        /// <summary>
        /// Covers the wheels from above with the floor about at the hubs, and reaches the horse's tail cap
        /// when the front gear is near straight
        /// </summary>
        public static WagonHull GetDefaultWagonHull()
        {
            WagonHull hull = default;
            hull.rear = -1.6f;
            hull.shoulder = 1.25f;
            hull.nose = 3.00f;
            hull.halfWidth = 0.8f;
            hull.bottom = 0.57f;
            hull.top = 1.75f;
            hull.noseBottom = 1.2f;
            return hull;
        }

        public static WagonDef GetDefaultWagonDef()
        {
            WagonDef def = default;
            def.position = Vector3.Zero;
            def.rotation = b3Quat_identity;
            def.mass = 700.0f;
            def.horseMass = 100.0f;
            def.categoryBits = 0x4000000000000000ul;
            def.hull = GetDefaultWagonHull();
            def.tuning = GetDefaultWagonTuning();
            return def;
        }

        public static B3Pos GetKingbolt(Wagon wagon)
        {
            return b3Body_GetWorldPoint(wagon.chassisId, wagon.kingbolt);
        }

        /// <summary>
        /// Horizontal heading of the front gear
        /// </summary>
        public static Vector3 GetHeading(Wagon wagon)
        {
            B3Quat q = b3Body_GetRotation(wagon.chassisId);
            Vector3 heading = b3RotateVector(b3MulQuat(q, b3MakeQuatFromAxisAngle(b3Vec3_axisY, wagon.steer)), b3Vec3_axisX);
            heading.Y = 0.0f;
            return b3Normalize(heading);
        }

        /// <summary>
        /// The ground under a hoof, straight down along up
        /// </summary>
        public static bool CastHoof(Wagon wagon, B3Pos point, Vector3 up, ref B3Pos hoof)
        {
            B3QueryFilter filter = b3DefaultQueryFilter();
            filter.categoryBits = wagon.categoryBits;
            filter.maskBits = ~wagon.categoryBits;

            // Start well above the tugs so a hoof on a rising slope begins outside the ground
            float above = 2.0f * wagon.tugHeight;
            float below = 2.0f * wagon.tugHeight + wagon.tugDistance;
            B3Pos origin = b3OffsetPos(point, b3MulSV(above, up));
            B3RayResult ray = b3World_CastRayClosest(wagon.worldId, origin, b3MulSV(-(above + below), up), filter);
            if (ray.hit == false || ray.fraction <= 0.0f)
            {
                return false;
            }

            hoof = ray.point;
            return true;
        }

        /// <summary>
        /// Implicit Euler on a damped spring, stable at any step. A zero step snaps to the target.
        /// </summary>
        public static void SpringToward(ref float value, ref float rate, float target, float hertz, float dampingRatio, float timeStep)
        {
            if (timeStep == 0.0f || hertz <= 0.0f)
            {
                value = target;
                rate = 0.0f;
                return;
            }

            float omega = 2.0f * B3_PI * hertz;
            float h = timeStep;
            rate = (rate + h * omega * omega * (target - value)) / (1.0f + 2.0f * dampingRatio * omega * h + omega * omega * h * h);
            value += h * rate;
        }

        /// <summary>
        /// The shafts hinge at the front gear and rest on the horse, so their pitch is where the tugs sit at the
        /// horse's back height over the ground under its hooves. The hooves move as the pitch changes, so this
        /// iterates. The horse stays upright and does not roll with a camber.
        /// </summary>
        public static void UpdateHorse(Wagon wagon, float timeStep)
        {
            Vector3 up = b3Normalize(b3Neg(b3World_GetGravity(wagon.worldId)));
            B3Pos kingbolt = GetKingbolt(wagon);
            Vector3 heading = GetHeading(wagon);
            ref readonly WagonTuning tuning = ref wagon.tuning;
            float minSine = MathF.Sin(tuning.minShaftPitch);
            float maxSine = MathF.Sin(tuning.maxShaftPitch);
            float stride = 2.0f * wagon.halfStride;
            float minRise = stride * MathF.Tan(tuning.minHorsePitch);
            float maxRise = stride * MathF.Tan(tuning.maxHorsePitch);

            float pitch = wagon.targetShaftPitch;
            float groundHeight = -wagon.tugHeight;
            float fore = groundHeight;
            float hind = groundHeight;
            B3FixedArray2<B3Pos> hooves = default;
            B3FixedArray2<bool> grounded = default;

            for (int iteration = 0; iteration < 3; ++iteration)
            {
                float reach2 = wagon.tugDistance * MathF.Cos(pitch);
                B3Pos under = b3OffsetPos(kingbolt, b3MulSV(reach2, heading));
                Span<B3Pos> feet = [b3OffsetPos(under, b3MulSV(wagon.halfStride, heading)), b3OffsetPos(under, b3MulSV(-wagon.halfStride, heading))];

                B3FixedArray2<float> heights = default;
                for (int i = 0; i < 2; ++i)
                {
                    grounded[i] = CastHoof(wagon, feet[i], up, ref hooves[i]);
                    heights[i] = grounded[i] ? b3Dot(b3SubPos(hooves[i], kingbolt), up) : 0.0f;
                }

                if (grounded[0] == false && grounded[1] == false)
                {
                    break;
                }

                fore = grounded[0] ? heights[0] : heights[1];
                hind = grounded[1] ? heights[1] : heights[0];

                // A hoof further down than the body can pitch has stepped into a drop. It floats rather than
                // tipping the horse onto its nose.
                float rise = fore - hind;
                if (rise < minRise)
                {
                    fore = hind + minRise;
                }
                else if (rise > maxRise)
                {
                    hind = fore - maxRise;
                }

                groundHeight = 0.5f * (fore + hind);

                float sine = b3ClampFloat((groundHeight + wagon.tugHeight) / wagon.tugDistance, minSine, maxSine);
                pitch = MathF.Asin(sine);
            }

            wagon.targetShaftPitch = pitch;
            SpringToward(ref wagon.shaftPitch, ref wagon.shaftPitchRate, pitch, tuning.horsePitchHertz, tuning.horsePitchDampingRatio, timeStep);
            pitch = b3ClampFloat(wagon.shaftPitch, tuning.minShaftPitch, tuning.maxShaftPitch);
            wagon.shaftDirection = b3Blend2(MathF.Cos(pitch), heading, MathF.Sin(pitch), up);

            // The body hangs from the sprung tugs and the legs reach the hooves
            float reach = wagon.tugDistance * MathF.Cos(pitch);
            float rootHeight = wagon.tugDistance * MathF.Sin(pitch) - wagon.tugHeight;
            B3Pos root = b3OffsetPos(kingbolt, b3MulAdd(b3MulSV(reach, heading), rootHeight, up));

            // Yaw about y to the heading, then pitch the body to its hooves
            float yaw = MathF.Atan2(-heading.Z, heading.X);
            float bodyPitch = MathF.Atan2(fore - hind, stride);
            SpringToward(ref wagon.horsePitch, ref wagon.horsePitchRate, bodyPitch, tuning.horsePitchHertz, tuning.horsePitchDampingRatio, timeStep);
            B3Quat q = b3MulQuat(b3MakeQuatFromAxisAngle(b3Vec3_axisY, yaw), b3MakeQuatFromAxisAngle(b3Vec3_axisZ, wagon.horsePitch));
            wagon.horseTransform = new B3WorldTransform { p = root, q = q };

            for (int i = 0; i < 2; ++i)
            {
                float side = i == 0 ? 1.0f : -1.0f;
                float height = i == 0 ? fore : hind;
                wagon.hooves[i] = b3OffsetPos(kingbolt, b3MulAdd(b3MulSV(reach + side * wagon.halfStride, heading), height, up));
                wagon.hoofGrounded[i] = grounded[i];
            }
        }

        /// <summary>
        /// Frame B of a wheel joint, x up the suspension and z along the axle, turned by the front gear
        /// </summary>
        public static B3Quat MakeWheelFrame(float steer)
        {
            B3Quat upright = b3MakeQuatFromAxisAngle(b3Vec3_axisZ, 0.5f * B3_PI);
            return b3MulQuat(b3MakeQuatFromAxisAngle(b3Vec3_axisY, steer), upright);
        }

        public static Vector3 GetWheelMount(Wagon wagon, in WagonWheel wheel, float steer)
        {
            if (wheel.steered == false)
            {
                return wheel.baseMount;
            }

            // The turntable swings the whole front axle about the kingbolt
            Vector3 arm = b3Sub(wheel.baseMount, wagon.kingbolt);
            arm.Y = 0.0f;
            Vector3 turned = b3RotateVector(b3MakeQuatFromAxisAngle(b3Vec3_axisY, steer), arm);
            return new Vector3(wagon.kingbolt.X + turned.X, wheel.baseMount.Y, wagon.kingbolt.Z + turned.Z);
        }

        /// <summary>
        /// The leg lock turns only about frame z, so the leg frames put z on the chassis up axis
        /// </summary>
        public static B3Quat GetHorseUpright()
        {
            return b3MakeQuatFromAxisAngle(b3Vec3_axisX, -0.5f * B3_PI);
        }

        public static HorseFrames ComputeHorseFrames(Wagon wagon)
        {
            B3WorldTransform horse = wagon.horseTransform;
            B3WorldTransform chassis = b3Body_GetTransform(wagon.chassisId);
            B3WorldTransform anchor = b3Body_GetTransform(wagon.horseAnchorId);

            // The legs hold the horse along the chassis up axis, the one direction the shafts leave free, so the
            // two never fight over the horse. Along the pitched body axis they would hold the horse back when it
            // pitches into a drop and drag on the wagon. Along world up they would fight the shafts on a hill.
            // Frame B on the horse carries the body pitch.
            HorseFrames frames = default;
            B3Quat steer = b3MakeQuatFromAxisAngle(b3Vec3_axisY, wagon.steer);
            B3Quat legQ = b3MulQuat(b3MulQuat(chassis.q, steer), GetHorseUpright());
            frames.legA = b3InvMulWorldTransforms(anchor, new B3WorldTransform { p = horse.p, q = legQ });
            frames.legB = new B3Transform { p = b3Vec3_zero, q = b3InvMulQuat(horse.q, legQ) };
            frames.shaftB = new B3Transform { p = b3InvTransformWorldPoint(horse, GetKingbolt(wagon)), q = b3Quat_identity };

            // A push across the shafts at the tugs turns the front gear, and with it the wagon
            Vector3 tug = b3MulAdd(wagon.kingbolt, wagon.tugDistance, b3RotateVector(steer, b3Vec3_axisX));
            frames.tugA = new B3Transform { p = tug, q = steer };
            frames.tugB = new B3Transform
            {
                p = b3InvTransformWorldPoint(horse, b3TransformWorldPoint(chassis, tug)),
                q = b3Quat_identity,
            };
            return frames;
        }

        public static void CreateHorse(Wagon wagon, float horseMass)
        {
            // The barrel from nose to tail. The radius covers the shafts.
            float radius = 0.4f;
            float height = 1.55f;
            float nose = 1.1f;
            float tail = 1.1f;
            wagon.horseCapsule = new B3Capsule
            {
                center1 = new Vector3(radius - tail, height, 0.0f),
                center2 = new Vector3(nose - radius, height, 0.0f),
                radius = radius,
            };

            // The legs carry the horse, so gravity would only load the leg lock
            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = wagon.horseTransform.p;
            bodyDef.rotation = wagon.horseTransform.q;
            bodyDef.linearVelocity = b3Body_GetWorldPointVelocity(wagon.chassisId, wagon.horseTransform.p);
            bodyDef.angularVelocity = b3Body_GetAngularVelocity(wagon.chassisId);
            bodyDef.gravityScale = 0.0f;
            bodyDef.name = "horse";
            wagon.horseId = b3CreateBody(wagon.worldId, bodyDef);

            float volume = b3ComputeCapsuleMass(wagon.horseCapsule, 1.0f).mass;
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            shapeDef.density = horseMass / volume;
            shapeDef.filter.categoryBits = wagon.categoryBits;
            shapeDef.baseMaterial.friction = wagon.tuning.bumperFriction;
            wagon.horseShapeId = b3CreateCapsuleShape(wagon.horseId, shapeDef, new Span<B3Capsule>(ref wagon.horseCapsule));

            B3BodyDef anchorDef = b3DefaultBodyDef();
            anchorDef.position = wagon.horseTransform.p;
            anchorDef.name = "horse anchor";
            wagon.horseAnchorId = b3CreateBody(wagon.worldId, anchorDef);

            HorseFrames frames = ComputeHorseFrames(wagon);
            wagon.legFrameA = frames.legA;
            wagon.legFrameB = frames.legB;
            wagon.shaftFrameB = frames.shaftB;
            wagon.tugFrameA = frames.tugA;
            wagon.tugFrameB = frames.tugB;

            // The legs hold the height, pitch and roll the hooves give, leaving the horse free to move across
            // the ground and turn about its up axis.
            // This is a planar joint on the ground with normal along the horse up direction.
            B3MotionLockJointDef legDef = b3DefaultMotionLockJointDef();
            legDef.@base.bodyIdA = wagon.horseAnchorId;
            legDef.@base.bodyIdB = wagon.horseId;
            legDef.@base.localFrameA = frames.legA;
            legDef.@base.localFrameB = frames.legB;
            legDef.lockLinearZ = true;
            legDef.lockAngularXY = true;
            wagon.legJointId = b3CreateMotionLockJoint(wagon.worldId, legDef);

            // The shafts only act across the ground plane, so the horse never holds the chassis up or down.
            // The capsule reaches over the bed.
            // This is a point-to-line constraint. Constrains a point on the horse to the king bolt axis.
            B3MotionLockJointDef shaftDef = b3DefaultMotionLockJointDef();
            shaftDef.@base.bodyIdA = wagon.chassisId;
            shaftDef.@base.bodyIdB = wagon.horseId;
            shaftDef.@base.localFrameA = new B3Transform { p = wagon.kingbolt, q = b3Quat_identity };
            shaftDef.@base.localFrameB = frames.shaftB;
            shaftDef.@base.collideConnected = false;
            shaftDef.lockLinearX = true;
            shaftDef.lockLinearZ = true;
            wagon.shaftJointId = b3CreateMotionLockJoint(wagon.worldId, shaftDef);

            // This creates the yaw angle between the chassis and the horse. It creates a point-on-plane
            // constraint where the plane normal is the front axle as it steers and it passes through the king bolt.
            // The horse is constrained at the tug point.
            B3MotionLockJointDef tugDef = b3DefaultMotionLockJointDef();
            tugDef.@base.bodyIdA = wagon.chassisId;
            tugDef.@base.bodyIdB = wagon.horseId;
            tugDef.@base.localFrameA = frames.tugA;
            tugDef.@base.localFrameB = frames.tugB;
            tugDef.@base.collideConnected = false;
            tugDef.lockLinearZ = true;
            wagon.tugJointId = b3CreateMotionLockJoint(wagon.worldId, tugDef);
        }

        public static Wagon CreateWagon(B3WorldId worldId, in WagonDef def)
        {
            Wagon wagon = new Wagon();
            wagon.worldId = worldId;
            wagon.categoryBits = def.categoryBits;
            wagon.tuning = def.tuning;
            wagon.halfTrack = 0.725f;
            wagon.shaftLength = 2.75f;

            // A draft horse about 16 hands, the saddle tug a little below the withers
            wagon.tugDistance = 1.65f;
            wagon.tugHeight = 1.1f;
            wagon.halfStride = 0.7f;
            wagon.gait = WagonGait.e_wagonHalt;
            wagon.brake = true;

            float rearRadius = 0.55f;
            float frontRadius = 0.45f;
            float halfWidth = 0.04f;
            float travel = def.tuning.suspensionTravel;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = def.position;
            bodyDef.rotation = def.rotation;
            bodyDef.name = "wagon";
            wagon.chassisId = b3CreateBody(worldId, bodyDef);
            wagon.rollAnchorId = b3_nullBodyId;
            wagon.rollJointId = b3_nullJointId;

            // One hull over the wheels, its nose wedged into the horse so a trunk cannot catch between them.
            // The floor stays below the wheel mounts, so a tipped or bottomed wagon keeps every cast origin
            // inside the hull and clear of the ground. The front wheels swing outside it on the turntable.
            {
                ref readonly WagonHull hull = ref def.hull;
                float bottom = b3MinFloat(hull.bottom, frontRadius + travel - 0.05f);
                float w = hull.halfWidth;
                Span<Vector3> points = [new Vector3(hull.rear, bottom, -w), new Vector3(hull.rear, bottom, w), new Vector3(hull.rear, hull.top, -w), new Vector3(hull.rear, hull.top, w), new Vector3(hull.shoulder, bottom, -w), new Vector3(hull.shoulder, bottom, w), new Vector3(hull.shoulder, hull.top, -w), new Vector3(hull.shoulder, hull.top, w), new Vector3(hull.nose, hull.noseBottom, 0.0f), new Vector3(hull.nose, hull.top, 0.0f)];

                int pointCount = (int)((ulong)(10 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>());
                B3HullData hullData = b3CreateHull(points, pointCount, pointCount);

                // Massless, the mass comes from the running gear below
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 0.0f;
                shapeDef.filter.categoryBits = def.categoryBits;
                shapeDef.baseMaterial.friction = def.tuning.bumperFriction;

                if (hullData != null)
                {
                    wagon.chassisShapeId = b3CreateHullShape(wagon.chassisId, shapeDef, hullData);
                    b3DestroyHull(hullData);
                }
                else
                {
                    // The hull sliders can make a degenerate point set. Fall back to a bed sized box with its
                    // floor below the wheel mounts.
                    float boxBottom = frontRadius + travel - 0.05f;
                    float boxHalfHeight = 0.3f;
                    Vector3 center = new Vector3(0.0f, boxBottom + boxHalfHeight, 0.0f);
                    B3BoxHull box = b3MakeOffsetBoxHull(1.6f, boxHalfHeight, 0.6f, center);
                    wagon.chassisShapeId = b3CreateHullShape(wagon.chassisId, shapeDef, box.@base);
                }
            }

            // The mass and inertia of a bed, with the center pulled low by the axles, wheels and running gear.
            // Independent of the collision hull, so reshaping the hull keeps the handling.
            {
                float bedHalfLength = 1.6f;
                float bedHalfHeight = 0.2f;
                float bedHalfWidth = 0.6f;
                B3BoxHull bed = b3MakeOffsetBoxHull(bedHalfLength, bedHalfHeight, bedHalfWidth, b3Vec3_zero);
                float volume = 8.0f * bedHalfLength * bedHalfHeight * bedHalfWidth;
                B3MassData massData = b3ComputeHullMass(bed.@base, def.mass / volume);
                massData.center = new Vector3(-0.1f, 0.8f, 0.0f);
                b3Body_SetMassData(wagon.chassisId, massData);
            }

            wagon.mass = b3Body_GetMass(wagon.chassisId);
            Vector3 gravity = b3World_GetGravity(worldId);
            wagon.weight = wagon.mass * b3Length(gravity);

            // The body origin is on the ground between the axles when every spring is at full extension
            wagon.kingbolt = new Vector3(1.0f, frontRadius + travel, 0.0f);
            float rearAxle = -1.0f;
            wagon.wheelbase = wagon.kingbolt.X - rearAxle;

            for (int i = 0; i < (int)WagonWheelIndex.e_wagonWheelCount; ++i)
            {
                ref WagonWheel wheel = ref wagon.wheels[i];
                bool front = i == (int)WagonWheelIndex.e_wagonFrontLeft || i == (int)WagonWheelIndex.e_wagonFrontRight;
                float side = (i == (int)WagonWheelIndex.e_wagonFrontLeft || i == (int)WagonWheelIndex.e_wagonRearLeft) ? -1.0f : 1.0f;
                wheel.radius = front ? frontRadius : rearRadius;
                wheel.halfWidth = halfWidth;
                wheel.steered = front;
                wheel.braked = front == false;
                float x = front ? wagon.kingbolt.X : rearAxle;
                wheel.baseMount = new Vector3(x, wheel.radius + travel, side * wagon.halfTrack);
                wheel.jointId = b3_nullJointId;
                wheel.groundId = b3_nullBodyId;
                wheel.suspensionLength = travel;
            }

            UpdateHorse(wagon, 0.0f);
            CreateHorse(wagon, def.horseMass);

            return wagon;
        }

        public static void DestroyRollJoint(Wagon wagon)
        {
            if (b3Body_IsValid(wagon.rollAnchorId))
            {
                b3DestroyBody(wagon.rollAnchorId);
            }

            wagon.rollAnchorId = b3_nullBodyId;
            wagon.rollJointId = b3_nullJointId;
            wagon.rollTorque = 0.0f;
        }

        public static void DestroyWagon(Wagon wagon)
        {
            DestroyRollJoint(wagon);

            if (b3Body_IsValid(wagon.horseId))
            {
                b3DestroyBody(wagon.horseId);
            }

            if (b3Body_IsValid(wagon.horseAnchorId))
            {
                b3DestroyBody(wagon.horseAnchorId);
            }

            if (b3Body_IsValid(wagon.chassisId))
            {
                b3DestroyBody(wagon.chassisId);
            }

            wagon.CopyFrom(new Wagon());
        }

        /// <summary>
        /// Takes effect on the next update. The joints are rebuilt, carrying their impulses.
        /// </summary>
        public static void SetWagonTuning(Wagon wagon, in WagonTuning tuning)
        {
            wagon.tuning = tuning;
            wagon.tuningChanged = true;
        }

        /// <summary>
        /// Front gear heading in the horizontal plane
        /// </summary>
        public static Vector3 GetWagonHeading(Wagon wagon)
        {
            return GetHeading(wagon);
        }

        public static B3Pos GetWagonKingbolt(Wagon wagon)
        {
            return GetKingbolt(wagon);
        }

        /// <summary>
        /// Where the shafts rest on the horse, from the kingbolt along the shaft direction
        /// </summary>
        public static B3Pos GetWagonTug(Wagon wagon)
        {
            return b3OffsetPos(GetKingbolt(wagon), b3MulSV(wagon.tugDistance, wagon.shaftDirection));
        }

        public static float WheelCastFcn(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong userMaterialId,
            int triangleIndex, int childIndex, object context)
        {

            // Keep the closest hit whatever its slope. Skipping a steep hit would skip its whole shape, and
            // on a mesh that drops the ground beside it.
            WheelCastContext wheelContext = (WheelCastContext)context;
            wheelContext.shapeId = shapeId;
            wheelContext.point = point;
            wheelContext.normal = normal;
            wheelContext.fraction = fraction;
            wheelContext.hit = true;
            return fraction;
        }

        public static WheelContact CastWheel(Wagon wagon, in WagonWheel wheel, B3WorldTransform transform, float steer)
        {
            Vector3 up = b3RotateVector(transform.q, b3Vec3_axisY);
            B3Quat wheelRotation = b3MulQuat(transform.q, b3MakeQuatFromAxisAngle(b3Vec3_axisY, steer));
            Vector3 forward = b3RotateVector(wheelRotation, b3Vec3_axisX);

            // A disc in the wheel plane, rounded by the tire half width. It finds a curb or rock ahead of the
            // hub with a tilted normal, so the wheel climbs it instead of snapping up.
            float ringRadius = wheel.radius - wheel.halfWidth;
            B3FixedArray12<Vector3> points = default;

            float deltaAngle = 2.0f * B3_PI / WAGON_RING_COUNT;

            // Compute the trig once here instead of in the loop.
            B3CosSin cs = b3ComputeCosSin(deltaAngle);
            Vector2 radial = new Vector2(ringRadius, 0.0f);

            for (int i = 0; i < WAGON_RING_COUNT; ++i)
            {
                Vector3 p = b3Blend2(radial.X, up, radial.Y, forward);
                points[i] = p;

                // Rotate the frame for the next iteration.
                radial = new Vector2(cs.cosine * radial.X - cs.sine * radial.Y, cs.sine * radial.X + cs.cosine * radial.Y);
            }

            B3ShapeProxy proxy = new B3ShapeProxy(points, WAGON_RING_COUNT, wheel.halfWidth);

            // Start above the mount so a wheel pressed past full compression still begins outside the ground,
            // and reach a little past full extension so a landing wheel gets its joint a step early
            float lift = 0.5f * wheel.radius;
            float travel = wagon.tuning.suspensionTravel;
            float reach = lift + travel + 0.05f;

            Vector3 mount = GetWheelMount(wagon, wheel, steer);
            B3Pos origin = b3TransformWorldPoint(transform, b3MulAdd(mount, lift, b3Vec3_axisY));

            B3QueryFilter filter = b3DefaultQueryFilter();
            filter.categoryBits = wagon.categoryBits;
            filter.maskBits = ~wagon.categoryBits;

            WheelCastContext context = new WheelCastContext();
            context.up = up;
            context.minUpDot = MathF.Cos(wagon.tuning.maxGroundAngle);
            context.fraction = 1.0f;

            b3World_CastShape(wagon.worldId, origin, proxy, b3MulSV(-reach, up), filter, WheelCastFcn, context);

            WheelContact contact = default;

            if (context.hit == false)
            {
                return contact;
            }

            // A steep hit is the wheel meeting a log or curb face. It is ground, so the contact starts at first
            // touch and the wheel climbs. Past the limit it is a wall the chassis should hit instead.
            bool overlapped = context.fraction <= 0.0f;

            // The ring is a polygon, so on an edge the cast normal snaps to the facet that touched, 15 or 45
            // degrees for 12 sides, and the facet sits inside the wheel radius. The joint treats the wheel as
            // round. A round wheel's normal runs from the contact to the hub, so rebuild it in the wheel plane
            // and keep the sideways lean of the cast normal.
            //
            // The joint takes the wheel as the cast shape, a ring rounded by the tire half width, so a leaning
            // normal meets the wheel closer to the hub than its radius. Placing the contact at that distance
            // makes the wheel just touch at the cast pose, so the joint sees no false compression.
            Vector3 normal = context.normal;
            B3Pos point = context.point;
            if (overlapped == false)
            {
                Vector3 axle = b3Cross(forward, up);
                B3Pos hub = b3OffsetPos(origin, b3MulSV(-context.fraction * reach, up));
                Vector3 toHub = b3SubPos(hub, point);
                toHub = b3MulSub(toHub, b3Dot(toHub, axle), axle);
                float distance = 0.0f;
                Vector3 inPlane = b3GetLengthAndNormalize(ref distance, toHub);
                float lean = b3Dot(normal, axle);
                float upright = MathF.Sqrt(b3MaxFloat(0.0f, 1.0f - lean * lean));
                if (distance > 0.5f * wheel.radius)
                {
                    normal = b3Blend2(upright, inPlane, lean, axle);
                }

                float contactRadius = ringRadius * upright + wheel.halfWidth;
                point = b3OffsetPos(hub, b3MulSV(-contactRadius, normal));
            }

            bool wall = b3Dot(normal, up) < context.minUpDot;
            if (overlapped == false && wall == false)
            {
                contact.hit = true;
                contact.groundId = b3Shape_GetBody(context.shapeId);
                contact.point = point;
                contact.normal = normal;
                return contact;
            }

            contact.overlapped = overlapped;

            // The disc started inside something or brushed a wall, so its normal is no use. A ray from higher up
            // finds the surface under the hub. The joint clamps the wheel to full compression and the bump stop
            // pushes the chassis out.
            B3Pos rayOrigin = b3TransformWorldPoint(transform, b3MulAdd(mount, lift + wheel.radius, b3Vec3_axisY));
            Vector3 rayTranslation = b3MulSV(-(reach + 2.0f * wheel.radius), up);
            B3RayResult ray = b3World_CastRayClosest(wagon.worldId, rayOrigin, rayTranslation, filter);
            if (ray.hit && ray.fraction > 0.0f && b3Dot(ray.normal, up) >= context.minUpDot)
            {
                contact.hit = true;
                contact.groundId = b3Shape_GetBody(ray.shapeId);
                contact.point = ray.point;
                contact.normal = ray.normal;
            }

            return contact;
        }

        public static void DestroyWheelJoint(ref WagonWheel wheel)
        {
            if (b3Joint_IsValid(wheel.jointId))
            {
                b3DestroyJoint(wheel.jointId, false);
            }

            wheel.jointId = b3_nullJointId;
            wheel.groundId = b3_nullBodyId;
        }

        public static void UpdateWheelJoint(Wagon wagon, ref WagonWheel wheel, WheelContact contact, float steer, float brakeForce)
        {
            bool valid = b3Joint_IsValid(wheel.jointId);
            if (valid && wagon.tuningChanged == false && (wheel.groundId.index1 == contact.groundId.index1 && wheel.groundId.world0 == contact.groundId.world0 && wheel.groundId.generation == contact.groundId.generation))
            {
                Vector3 localPoint = b3Body_GetLocalPoint(contact.groundId, contact.point);
                b3TireJoint_SetContact(wheel.jointId, localPoint, contact.normal);

                if (wheel.steered && wheel.jointSteer != steer)
                {
                    B3Transform frameB = new B3Transform { p = GetWheelMount(wagon, wheel, steer), q = MakeWheelFrame(steer) };
                    b3Joint_SetLocalFrameB(wheel.jointId, frameB);
                    wheel.jointSteer = steer;
                }

                if (wheel.jointBrake != brakeForce)
                {
                    b3TireJoint_SetBrakeForce(wheel.jointId, brakeForce);
                    wheel.jointBrake = brakeForce;
                }

                return;
            }

            // A new ground body needs a new joint. The impulses carry over so the wheel does not drop.
            B3TireJointDef def = b3DefaultTireJointDef();
            if (valid)
            {
                def.suspensionImpulse = b3TireJoint_GetSuspensionImpulse(wheel.jointId);
                def.stopImpulse = b3TireJoint_GetStopImpulse(wheel.jointId);
                def.lateralImpulse = b3TireJoint_GetLateralImpulse(wheel.jointId);
                def.rollingImpulse = b3TireJoint_GetRollingImpulse(wheel.jointId);
                DestroyWheelJoint(ref wheel);
            }

            ref readonly WagonTuning tuning = ref wagon.tuning;
            def.@base.bodyIdA = contact.groundId;
            def.@base.bodyIdB = wagon.chassisId;
            def.@base.localFrameA.p = b3Body_GetLocalPoint(contact.groundId, contact.point);
            def.@base.localFrameB = new B3Transform { p = GetWheelMount(wagon, wheel, steer), q = MakeWheelFrame(steer) };

            // The chassis still collides with the ground under it
            def.@base.collideConnected = true;
            def.normal = contact.normal;
            def.radius = wheel.radius;
            def.halfWidth = wheel.halfWidth;
            def.maxSuspensionLength = tuning.suspensionTravel;
            def.restLength = tuning.suspensionRestLength;
            def.suspensionHertz = tuning.suspensionHertz;
            def.suspensionDampingRatio = tuning.suspensionDampingRatio;
            def.bumpDampingRatio = tuning.bumpDampingRatio;
            def.maxSuspensionForce = tuning.maxSuspensionForce * wagon.weight;
            def.bumpStopHertz = tuning.bumpStopHertz;
            def.bumpStopDampingRatio = tuning.bumpStopDampingRatio;
            def.lateralFriction = tuning.lateralFriction;
            def.rollingFriction = tuning.rollingFriction;
            def.rollingResistance = tuning.rollingResistance;
            def.brakeForce = brakeForce;
            def.tireForceHeight = tuning.tireForceHeight;

            wheel.jointId = b3CreateTireJoint(wagon.worldId, def);
            wheel.groundId = contact.groundId;
            wheel.jointSteer = steer;
            wheel.jointBrake = brakeForce;
        }

        /// <summary>
        /// The target up is the ground normal with its component along the chassis forward axis removed. That
        /// leaves pitch free, so the wagon still follows a hill, and it holds the wagon level across a camber
        /// rather than toward world up, which would load the downhill wheels and help it tip.
        /// </summary>
        public static void UpdateRollJoint(Wagon wagon, B3WorldTransform transform)
        {
            ref readonly WagonTuning tuning = ref wagon.tuning;
            if (tuning.maxRollTorque <= 0.0f || tuning.rollHertz <= 0.0f)
            {
                DestroyRollJoint(wagon);
                return;
            }

            Vector3 groundUp = b3Vec3_zero;
            for (int i = 0; i < (int)WagonWheelIndex.e_wagonWheelCount; ++i)
            {
                if (wagon.wheels[i].grounded)
                {
                    groundUp = b3Add(groundUp, wagon.wheels[i].contactNormal);
                }
            }

            // A wagon lying on its side has no wheel on the ground, so it rights toward world up
            if (b3LengthSquared(groundUp) == 0.0f)
            {
                groundUp = b3Neg(b3World_GetGravity(wagon.worldId));
            }

            Vector3 forward = b3RotateVector(transform.q, b3Vec3_axisX);
            float length = 0.0f;
            Vector3 up = b3GetLengthAndNormalize(ref length, b3MulSub(groundUp, b3Dot(groundUp, forward), forward));
            if (length < 0.1f)
            {
                // Pointing straight up or down a cliff, roll is undefined
                up = wagon.rollUp;
            }

            float maxTorque = tuning.maxRollTorque * wagon.weight * wagon.halfTrack;

            if (b3Joint_IsValid(wagon.rollJointId) == false)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = transform.p;
                bodyDef.name = "wagon roll anchor";
                wagon.rollAnchorId = b3CreateBody(wagon.worldId, bodyDef);

                // The joint holds frame A's z axis on frame B's, so frame B turns z onto the chassis up axis
                B3ParallelJointDef def = b3DefaultParallelJointDef();
                def.@base.bodyIdA = wagon.rollAnchorId;
                def.@base.bodyIdB = wagon.chassisId;
                def.@base.localFrameA.q = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisZ, up);
                def.@base.localFrameB.p = b3Body_GetMassData(wagon.chassisId).center;
                def.@base.localFrameB.q = b3MakeQuatFromAxisAngle(b3Vec3_axisX, -0.5f * B3_PI);
                def.hertz = tuning.rollHertz;
                def.dampingRatio = tuning.rollDampingRatio;
                def.maxTorque = maxTorque;
                wagon.rollJointId = b3CreateParallelJoint(wagon.worldId, def);
                wagon.rollUp = up;
                return;
            }

            if (wagon.tuningChanged)
            {
                b3ParallelJoint_SetSpringHertz(wagon.rollJointId, tuning.rollHertz);
                b3ParallelJoint_SetSpringDampingRatio(wagon.rollJointId, tuning.rollDampingRatio);
                b3ParallelJoint_SetMaxTorque(wagon.rollJointId, maxTorque);
            }

            // Skip tiny changes so a wagon on flat ground records nothing
            if (b3Dot(up, wagon.rollUp) < 0.99999f)
            {
                B3Transform frameA = new B3Transform { p = b3Vec3_zero, q = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisZ, up) };
                b3Joint_SetLocalFrameA(wagon.rollJointId, frameA);
                wagon.rollUp = up;
            }
        }

        /// <summary>
        /// Small enough to keep the horse on its pose, large enough that a wagon settling on flat ground
        /// records nothing and can sleep
        /// </summary>
        public static bool FrameChanged(B3Transform a, B3Transform b)
        {
            return b3Length(b3Sub(a.p, b.p)) > 1.0e-3f || b3AbsFloat(b3DotQuat(a.q, b.q)) < 1.0f - 1.0e-6f;
        }

        public static void UpdateHorseJoints(Wagon wagon)
        {
            if (wagon.tuningChanged)
            {
                float friction = wagon.tuning.bumperFriction;
                b3Shape_SetFriction(wagon.horseShapeId, friction);
                b3Shape_SetFriction(wagon.chassisShapeId, friction);
            }

            // The leg frame on the anchor is a float offset to the horse, so it loses precision as the wagon
            // travels. Bring the anchor along. The joint holds the same world frame, so the horse never feels it.
            B3Pos anchor = b3Body_GetPosition(wagon.horseAnchorId);
            if (b3Length(b3SubPos(wagon.horseTransform.p, anchor)) > 10.0f)
            {
                b3Body_SetTransform(wagon.horseAnchorId, wagon.horseTransform.p, b3Quat_identity);
            }

            HorseFrames frames = ComputeHorseFrames(wagon);
            if (FrameChanged(frames.legA, wagon.legFrameA))
            {
                b3Joint_SetLocalFrameA(wagon.legJointId, frames.legA);
                wagon.legFrameA = frames.legA;
            }

            if (FrameChanged(frames.legB, wagon.legFrameB))
            {
                b3Joint_SetLocalFrameB(wagon.legJointId, frames.legB);
                wagon.legFrameB = frames.legB;
            }

            if (FrameChanged(frames.shaftB, wagon.shaftFrameB) && (wagon.shaftJointId.index1 != 0))
            {
                b3Joint_SetLocalFrameB(wagon.shaftJointId, frames.shaftB);
                wagon.shaftFrameB = frames.shaftB;
            }

            if (FrameChanged(frames.tugA, wagon.tugFrameA) && (wagon.tugJointId.index1 != 0))
            {
                b3Joint_SetLocalFrameA(wagon.tugJointId, frames.tugA);
                wagon.tugFrameA = frames.tugA;
            }

            if (FrameChanged(frames.tugB, wagon.tugFrameB) && (wagon.tugJointId.index1 != 0))
            {
                b3Joint_SetLocalFrameB(wagon.tugJointId, frames.tugB);
                wagon.tugFrameB = frames.tugB;
            }
        }

        /// <summary>
        /// Call before stepping the world. Casts the wheels, keeps the tire joints in step with the ground and
        /// applies the draft. A sleeping wagon is skipped unless the input asks it to move.
        /// </summary>
        public static void UpdateWagon(Wagon wagon, WagonInput input, float timeStep)
        {
            ref readonly WagonTuning tuning = ref wagon.tuning;

            // Turn radius is about wheelbase over tan(steer), so v^2 tan(steer) / wheelbase is the lateral
            // acceleration the steer asks for
            Vector3 forward = b3RotateVector(b3Body_GetRotation(wagon.chassisId), b3Vec3_axisX);
            float forwardSpeed = b3Dot(b3Body_GetLinearVelocity(wagon.chassisId), forward);
            float lateralLimit = tuning.maxLateralAcceleration * b3Length(b3World_GetGravity(wagon.worldId));
            float maxSteer = tuning.maxSteer;
            float speedSquared = forwardSpeed * forwardSpeed;
            if (speedSquared * MathF.Tan(maxSteer) > wagon.wheelbase * lateralLimit)
            {
                maxSteer = MathF.Atan(wagon.wheelbase * lateralLimit / speedSquared);
            }
            wagon.steerLimit = maxSteer;

            float targetSteer = b3ClampFloat(input.steer, -maxSteer, maxSteer);
            float maxTurn = tuning.steerRate * timeStep;
            float steer = wagon.steer + b3ClampFloat(targetSteer - wagon.steer, -maxTurn, maxTurn);

            bool moving = input.gait != WagonGait.e_wagonHalt;
            bool steering = steer != wagon.steer;
            bool braking = input.brake;

            if (b3Body_IsAwake(wagon.chassisId) == false)
            {
                // A parked wagon costs nothing. Only driver input wakes it.
                if (moving == false && steering == false && braking == wagon.brake && wagon.tuningChanged == false)
                {
                    wagon.gait = input.gait;
                    return;
                }

                b3Body_SetAwake(wagon.chassisId, true);
            }

            wagon.gait = input.gait;
            wagon.brake = braking;
            wagon.steer = steer;

            B3WorldTransform transform = b3Body_GetTransform(wagon.chassisId);

            for (int i = 0; i < (int)WagonWheelIndex.e_wagonWheelCount; ++i)
            {
                ref WagonWheel wheel = ref wagon.wheels[i];
                float wheelSteer = wheel.steered ? steer : 0.0f;
                float brakeForce = braking && wheel.braked ? tuning.brakeForce * wagon.weight : 0.0f;

                WheelContact contact = CastWheel(wagon, wheel, transform, wheelSteer);
                wheel.grounded = contact.hit;
                wagon.overlapCastCount += contact.overlapped ? 1 : 0;

                if (contact.hit == false)
                {
                    DestroyWheelJoint(ref wheel);
                    continue;
                }

                wheel.contactPoint = contact.point;
                wheel.contactNormal = contact.normal;
                UpdateWheelJoint(wagon, ref wheel, contact, wheelSteer, brakeForce);
            }

            UpdateRollJoint(wagon, transform);
            UpdateHorse(wagon, timeStep);
            UpdateHorseJoints(wagon);

            wagon.tuningChanged = false;

            // The horse pulls along the shafts, so it lifts the front gear up a rise and presses it down a dip
            Vector3 heading = wagon.shaftDirection;
            B3Pos kingbolt = GetKingbolt(wagon);
            wagon.speed = b3Dot(b3Body_GetWorldPointVelocity(wagon.chassisId, kingbolt), heading);
            wagon.draftForce = 0.0f;

            float target = tuning.gaitSpeed[(int)input.gait];
            bool stalled = moving && target > 0.0f && wagon.speed < tuning.strainSpeed;
            bool straining = stalled && wagon.strainSpent == false && tuning.strainDuration > 0.0f;
            if (straining)
            {
                wagon.strainTime += timeStep;
                wagon.strainSpent = wagon.strainTime >= tuning.strainDuration;
            }
            else
            {
                float recoveryRate = tuning.strainRecovery > 0.0f ? tuning.strainDuration / tuning.strainRecovery : float.MaxValue;
                wagon.strainTime = b3MaxFloat(wagon.strainTime - recoveryRate * timeStep, 0.0f);
                wagon.strainSpent = wagon.strainSpent && wagon.strainTime > 0.0f;
            }

            // The horse takes half a second to dig in or ease off, so the pull does not step
            float strainRate = 2.0f * timeStep;
            float strainTarget = straining ? 1.0f : 0.0f;
            wagon.strain += b3ClampFloat(strainTarget - wagon.strain, -strainRate, strainRate);

            if (moving)
            {
                float draft = tuning.draft[(int)input.gait];
                draft += wagon.strain * b3MaxFloat(tuning.strainDraft - draft, 0.0f);
                float force = wagon.mass * tuning.draftGain * (target - wagon.speed);
                force = b3ClampFloat(force, -tuning.holdback * wagon.weight, draft * wagon.weight);
                wagon.draftForce = force;
                b3Body_ApplyForce(wagon.chassisId, b3MulSV(force, heading), kingbolt, true);
            }
        }

        /// <summary>
        /// Call after stepping the world. Reads the joint forces and advances the wheel spin.
        /// </summary>
        public static void UpdateWagonResults(Wagon wagon, float timeStep)
        {
            bool awake = b3Body_IsAwake(wagon.chassisId);
            B3WorldTransform transform = b3Body_GetTransform(wagon.chassisId);

            wagon.rollTorque = 0.0f;
            if (b3Joint_IsValid(wagon.rollJointId))
            {
                wagon.rollTorque = b3Length(b3Joint_GetConstraintTorque(wagon.rollJointId));
            }

            {
                // How far the shafts give, at the kingbolt across the ground plane and in heading against the
                // front gear
                B3WorldTransform horse = b3Body_GetTransform(wagon.horseId);
                Vector3 up = b3RotateVector(transform.q, b3Vec3_axisY);
                Vector3 stray = b3SubPos(b3TransformWorldPoint(horse, wagon.shaftFrameB.p), GetKingbolt(wagon));
                wagon.horseOffset = b3Length(b3MulSub(stray, b3Dot(stray, up), up));
                Vector3 forward = b3RotateVector(horse.q, b3Vec3_axisX);
                forward.Y = 0.0f;
                float cosine = b3Dot(b3Normalize(forward), GetHeading(wagon));
                wagon.horseOffsetAngle = MathF.Acos(b3ClampFloat(cosine, -1.0f, 1.0f));

                B3FixedArray8<B3ContactData> contacts = default;
                wagon.horseContactCount = b3Body_GetContactData(wagon.horseId, contacts, 8);
            }

            for (int i = 0; i < (int)WagonWheelIndex.e_wagonWheelCount; ++i)
            {
                ref WagonWheel wheel = ref wagon.wheels[i];

                if (b3Joint_IsValid(wheel.jointId) == false)
                {
                    wheel.jointId = b3_nullJointId;
                    wheel.groundId = b3_nullBodyId;
                    wheel.grounded = false;
                    wheel.normalForce = 0.0f;
                    wheel.lateralForce = 0.0f;
                    wheel.rollingForce = 0.0f;
                    wheel.saturated = false;
                    wheel.suspensionLength = wagon.tuning.suspensionTravel;
                    wheel.spinAngle = b3UnwindAngle(wheel.spinAngle + wheel.spinSpeed * timeStep);
                    continue;
                }

                float length = b3TireJoint_GetSuspensionLength(wheel.jointId);
                wheel.suspensionLength = b3ClampFloat(length, 0.0f, wagon.tuning.suspensionTravel);
                wheel.normalForce = b3TireJoint_GetNormalForce(wheel.jointId);
                wheel.lateralForce = b3TireJoint_GetLateralForce(wheel.jointId);
                wheel.rollingForce = b3TireJoint_GetRollingForce(wheel.jointId);
                wheel.saturated = b3TireJoint_IsSaturated(wheel.jointId);

                if (awake == false)
                {
                    wheel.spinSpeed = 0.0f;
                    continue;
                }

                // The wheel turns at the ground speed under its hub. A locked wheel slides instead.
                float steer = wheel.steered ? wagon.steer : 0.0f;
                Vector3 mount = GetWheelMount(wagon, wheel, steer);
                B3Pos hub = b3TransformWorldPoint(transform, b3MulSub(mount, wheel.suspensionLength, b3Vec3_axisY));
                B3Quat wheelRotation = b3MulQuat(transform.q, b3MakeQuatFromAxisAngle(b3Vec3_axisY, steer));
                Vector3 forward = b3RotateVector(wheelRotation, b3Vec3_axisX);
                float groundSpeed = b3Dot(b3Body_GetWorldPointVelocity(wagon.chassisId, hub), forward);

                bool locked = wheel.saturated && wagon.brake && wheel.braked;
                wheel.spinSpeed = locked ? 0.0f : -groundSpeed / wheel.radius;
                wheel.spinAngle = b3UnwindAngle(wheel.spinAngle + wheel.spinSpeed * timeStep);
            }
        }

        /// <summary>
        /// Hub transform for drawing. The rotation carries steering and spin, its y axis along the axle.
        /// </summary>
        public static B3WorldTransform GetWagonWheelTransform(Wagon wagon, int wheelIndex)
        {
            ref readonly WagonWheel wheel = ref wagon.wheels[wheelIndex];
            B3WorldTransform transform = b3Body_GetTransform(wagon.chassisId);
            float steer = wheel.steered ? wagon.steer : 0.0f;
            Vector3 mount = GetWheelMount(wagon, wheel, steer);
            Vector3 hub = b3MulSub(mount, wheel.suspensionLength, b3Vec3_axisY);

            B3Quat q = b3MulQuat(transform.q, b3MakeQuatFromAxisAngle(b3Vec3_axisY, steer));
            q = b3MulQuat(q, b3MakeQuatFromAxisAngle(b3Vec3_axisZ, wheel.spinAngle));
            q = b3MulQuat(q, b3MakeQuatFromAxisAngle(b3Vec3_axisX, 0.5f * B3_PI));

            return new B3WorldTransform { p = b3TransformWorldPoint(transform, hub), q = q };
        }
    }
}
