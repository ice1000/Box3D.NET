// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3RevoluteJoints;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SphericalJoints;
using static Box3D.NET.B3Types;
using static Box3D.NET.Shared.Utils;

namespace Box3D.NET.Shared
{
    public static class Humans
    {
        public const int FILTER_JOINT_COUNT = 9;

        public static void CreateHuman(Human human, B3WorldId worldId, B3Pos position, float frictionTorque, float hertz,
            float dampingRatio, int groupIndex, object userData, bool colorize)
        {
            B3_ASSERT(human.isSpawned == false);

            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                human.bones[i].bodyId = b3_nullBodyId;
                human.bones[i].anchorId = b3_nullBodyId;
                human.bones[i].jointId = b3_nullJointId;
                human.bones[i].jointFriction = 1.0f;
                human.bones[i].parentIndex = -1;
            }

            for (int i = 0; i < FILTER_JOINT_COUNT; ++i)
            {
                human.filterJoints[i] = b3_nullJointId;
            }

            human.frictionTorque = frictionTorque;

            B3BodyDef bodyDef = b3DefaultBodyDef();
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.userData = userData;

            B3ShapeDef shapeDef = b3DefaultShapeDef();
            float defaultDensity = shapeDef.density;

            B3HexColor shirtColor = B3HexColor.b3_colorMediumTurquoise;
            B3HexColor pantColor = B3HexColor.b3_colorDodgerBlue;
            Span<B3HexColor> skinColors = [B3HexColor.b3_colorNavajoWhite, B3HexColor.b3_colorLightYellow, B3HexColor.b3_colorPeru, B3HexColor.b3_colorTan];
            B3HexColor skinColor = skinColors[groupIndex % 4];

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_pelvis];
                bone.parentIndex = -1;

                bodyDef.name = "pelvis";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.000000f, 0.996219f, -0.023868f),
                    q = new B3Quat { v = new Vector3(1.000000f, 0.000000f, 0.000000f), s = 0.000000f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)pantColor : 0;

                shapeDef.baseMaterial.friction = 0.6f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(0.040000f, 0.000001f, 0.000000f),
                    center2 = new Vector3(-0.040000f, -0.000001f, 0.000000f),
                    radius = 0.150000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_spine_01];
                bone.parentIndex = (int)BoneId.bone_pelvis;

                bodyDef.name = "spine_01";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.000000f, 1.017288f, -0.024882f),
                    q = new B3Quat { v = new Vector3(1.000000f, 0.000000f, 0.000000f), s = 0.000000f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = -groupIndex;
                shapeDef.baseMaterial.customColor = colorize ? (uint)shirtColor : 0;

                shapeDef.baseMaterial.friction = 0.5f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(0.029876f, -0.146581f, 0.006260f),
                    center2 = new Vector3(-0.029876f, -0.146574f, 0.006260f),
                    radius = 0.145663f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.000000f, -0.021069f, 0.001014f),
                    q = new B3Quat { v = new Vector3(-0.642737f, 0.000000f, 0.000000f), s = -0.766087f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.707107f, 0.000000f, 0.000000f), s = -0.707107f },
                };
                bone.swingLimit = 35.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-17.5f * B3_DEG_TO_RAD, 17.5f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_spine_03];
                bone.parentIndex = (int)BoneId.bone_spine_01;

                bodyDef.name = "spine_03";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.000000f, 1.267766f, -0.022320f),
                    q = new B3Quat { v = new Vector3(1.000000f, 0.000000f, 0.000000f), s = 0.000000f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)shirtColor : 0;

                shapeDef.baseMaterial.friction = 0.5f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(0.063996f, -0.117434f, -0.040199f),
                    center2 = new Vector3(-0.063996f, -0.117432f, -0.040199f),
                    radius = 0.165004f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.000000f, -0.250478f, -0.002562f),
                    q = new B3Quat { v = new Vector3(-0.642766f, 0.000000f, 0.000000f), s = -0.766063f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.707107f, 0.000000f, 0.000000f), s = -0.707107f },
                };
                bone.swingLimit = 35.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-17.5f * B3_DEG_TO_RAD, 17.5f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_neck];
                bone.parentIndex = (int)BoneId.bone_spine_03;

                bodyDef.name = "neck_01";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.000000f, 1.498783f, 0.024462f),
                    q = new B3Quat { v = new Vector3(0.987879f, 0.000000f, 0.000000f), s = 0.155228f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)skinColor : 0;

                shapeDef.baseMaterial.friction = 0.2f;
                shapeDef.baseMaterial.rollingResistance = 0.05f;
                B3Capsule head = new B3Capsule
                {
                    center1 = new Vector3(0.000000f, -0.212340f, 0.000000f),
                    center2 = new Vector3(0.000000f, -0.087340f, 0.000000f),
                    radius = 0.110000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref head));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.000000f, -0.231017f, -0.046781f),
                    q = new B3Quat { v = new Vector3(-0.516157f, -0.000002f, 0.000003f), s = -0.856494f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.707108f, -0.000002f, 0.000002f), s = -0.707106f },
                };
                bone.swingLimit = 30.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-17.5f * B3_DEG_TO_RAD, 17.5f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_thigh_l];
                bone.parentIndex = (int)BoneId.bone_pelvis;

                bodyDef.name = "thigh_l";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.092175f, 0.971562f, -0.011177f),
                    q = new B3Quat { v = new Vector3(0.471412f, 0.529510f, -0.499888f), s = -0.497495f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = -groupIndex;
                shapeDef.baseMaterial.customColor = colorize ? (uint)pantColor : 0;

                shapeDef.baseMaterial.friction = 0.6f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(-0.047269f, 0.000001f, 0.000000f),
                    center2 = new Vector3(-0.379769f, 0.000005f, 0.000000f),
                    radius = 0.091539f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.092175f, 0.024656f, -0.012691f),
                    q = new B3Quat { v = new Vector3(-0.460186f, -0.365368f, -0.637662f), s = 0.498118f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.499997f, -0.500003f, 0.500002f), s = 0.499998f },
                };
                bone.swingLimit = 30.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-10.0f * B3_DEG_TO_RAD, 10.0f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_calf_l];
                bone.parentIndex = (int)BoneId.bone_thigh_l;

                bodyDef.name = "calf_l";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.118720f, 0.534541f, -0.035362f),
                    q = new B3Quat { v = new Vector3(0.521188f, 0.480597f, -0.546380f), s = -0.445935f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)pantColor : 0;

                shapeDef.baseMaterial.friction = 0.1f;
                shapeDef.baseMaterial.rollingResistance = 0.0f;
                B3Capsule shin = new B3Capsule
                {
                    center1 = new Vector3(-0.445000f, 0.000001f, 0.000000f),
                    center2 = new Vector3(0.005000f, -0.000001f, 0.000000f),
                    radius = 0.080000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref shin));

                shapeDef.density = 0.5f * defaultDensity;
                B3Capsule foot = new B3Capsule
                {
                    center1 = new Vector3(-0.456371f, 0.129321f, 0.000013f),
                    center2 = new Vector3(-0.359977f, 0.014394f, 0.000013f),
                    radius = 0.070000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref foot));
                shapeDef.density = defaultDensity;

                bone.jointType = B3JointType.b3_revoluteJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(-0.438494f, -0.000175f, 0.000000f),
                    q = new B3Quat { v = new Vector3(0.344866f, -0.938652f, 0.000002f), s = -0.000008f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.008182f, -0.999967f, 0.000001f), s = -0.000007f },
                };
                bone.twistLimit = new Vector2(-30.0f * B3_DEG_TO_RAD, 30.0f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_thigh_r];
                bone.parentIndex = (int)BoneId.bone_pelvis;

                bodyDef.name = "thigh_r";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(-0.092175f, 0.971562f, -0.011177f),
                    q = new B3Quat { v = new Vector3(-0.497495f, 0.499888f, 0.529510f), s = -0.471412f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = -groupIndex;
                shapeDef.baseMaterial.customColor = colorize ? (uint)pantColor : 0;

                shapeDef.baseMaterial.friction = 0.6f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(0.047269f, -0.000001f, 0.000000f),
                    center2 = new Vector3(0.379769f, -0.000005f, 0.000000f),
                    radius = 0.092587f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(-0.092175f, 0.024656f, -0.012691f),
                    q = new B3Quat { v = new Vector3(0.380666f, 0.491846f, 0.488644f), s = -0.611889f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.500002f, 0.499998f, -0.499998f), s = 0.500002f },
                };
                bone.swingLimit = 30.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-10.0f * B3_DEG_TO_RAD, 10.0f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_calf_r];
                bone.parentIndex = (int)BoneId.bone_thigh_r;

                bodyDef.name = "calf_r";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(-0.118720f, 0.534541f, -0.035362f),
                    q = new B3Quat { v = new Vector3(-0.445935f, 0.546380f, 0.480597f), s = -0.521188f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)pantColor : 0;

                shapeDef.baseMaterial.friction = 0.1f;
                shapeDef.baseMaterial.rollingResistance = 0.0f;
                B3Capsule shin = new B3Capsule
                {
                    center1 = new Vector3(0.445000f, -0.000002f, 0.000003f),
                    center2 = new Vector3(-0.005000f, 0.000000f, 0.000003f),
                    radius = 0.080000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref shin));

                shapeDef.density = 0.5f * defaultDensity;
                B3Capsule foot = new B3Capsule
                {
                    center1 = new Vector3(0.369113f, -0.006830f, 0.000017f),
                    center2 = new Vector3(0.465507f, -0.121757f, 0.000017f),
                    radius = 0.070000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref foot));
                shapeDef.density = defaultDensity;

                bone.jointType = B3JointType.b3_revoluteJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.438494f, 0.000175f, 0.000000f),
                    q = new B3Quat { v = new Vector3(0.000007f, 0.000005f, -0.344860f), s = -0.938654f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(0.000006f, 0.000005f, 0.008188f), s = -0.999966f },
                };
                bone.twistLimit = new Vector2(-30.0f * B3_DEG_TO_RAD, 30.0f * B3_DEG_TO_RAD);
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_upper_arm_l];
                bone.parentIndex = (int)BoneId.bone_spine_03;

                bodyDef.name = "upperarm_l";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.185817f, 1.443630f, 0.031306f),
                    q = new B3Quat { v = new Vector3(0.560220f, -0.307179f, 0.366233f), s = -0.676512f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)shirtColor : 0;

                shapeDef.baseMaterial.friction = 0.6f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(0.296038f, 0.004386f, -0.000794f),
                    center2 = new Vector3(-0.016086f, 0.004384f, -0.016127f),
                    radius = 0.065000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.185817f, -0.175865f, -0.053625f),
                    q = new B3Quat { v = new Vector3(-0.559466f, -0.213784f, -0.670199f), s = 0.438323f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.500953f, -0.502617f, -0.509318f), s = -0.486844f },
                };
                bone.swingLimit = 45.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-20.0f * B3_DEG_TO_RAD, 20.0f * B3_DEG_TO_RAD);
                bone.jointFriction = 0.8f;
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_lower_arm_l];
                bone.parentIndex = (int)BoneId.bone_upper_arm_l;

                bodyDef.name = "lowerarm_l";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(0.347683f, 1.193455f, 0.029378f),
                    q = new B3Quat { v = new Vector3(0.406736f, -0.493012f, 0.089135f), s = -0.763911f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)skinColor : 0;

                shapeDef.baseMaterial.friction = 0.3f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(0.312329f, -0.008256f, -0.016454f),
                    center2 = new Vector3(0.033153f, 0.008259f, -0.002741f),
                    radius = 0.060000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_revoluteJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(0.297979f, 0.000361f, 0.000000f),
                    q = new B3Quat { v = new Vector3(0.916726f, 0.399352f, 0.000839f), s = -0.011456f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(0.999922f, -0.003857f, 0.004659f), s = -0.010908f },
                };
                bone.twistLimit = new Vector2(-35.0f * B3_DEG_TO_RAD, 35.0f * B3_DEG_TO_RAD);
                bone.jointFriction = 0.06f;
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_upper_arm_r];
                bone.parentIndex = (int)BoneId.bone_spine_03;

                bodyDef.name = "upperarm_r";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(-0.185817f, 1.443630f, 0.031306f),
                    q = new B3Quat { v = new Vector3(0.676512f, 0.366233f, 0.307179f), s = 0.560220f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)shirtColor : 0;

                shapeDef.baseMaterial.friction = 0.6f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(-0.300237f, -0.000001f, -0.000319f),
                    center2 = new Vector3(0.011887f, 0.000001f, 0.015013f),
                    radius = 0.065000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_sphericalJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(-0.185817f, -0.175865f, -0.053625f),
                    q = new B3Quat { v = new Vector3(0.213793f, 0.559449f, 0.438334f), s = -0.670204f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.509319f, 0.486843f, 0.500954f), s = -0.502617f },
                };
                bone.swingLimit = 45.0f * B3_DEG_TO_RAD;
                bone.twistLimit = new Vector2(-20.0f * B3_DEG_TO_RAD, 20.0f * B3_DEG_TO_RAD);
                bone.jointFriction = 0.8f;
            }

            {
                ref Bone bone = ref human.bones[(int)BoneId.bone_lower_arm_r];
                bone.parentIndex = (int)BoneId.bone_upper_arm_r;

                bodyDef.name = "lowerarm_r";
                bone.referenceFrame = new B3Transform
                {
                    p = new Vector3(-0.347683f, 1.193455f, 0.029378f),
                    q = new B3Quat { v = new Vector3(0.763911f, 0.089135f, 0.493012f), s = 0.406736f },
                };
                bodyDef.rotation = bone.referenceFrame.q;
                bodyDef.position = b3OffsetPos(position, bone.referenceFrame.p);
                bone.bodyId = b3CreateBody(worldId, bodyDef);

                shapeDef.filter.groupIndex = 0;
                shapeDef.baseMaterial.customColor = colorize ? (uint)skinColor : 0;

                shapeDef.baseMaterial.friction = 0.3f;
                shapeDef.baseMaterial.rollingResistance = 0.1f;
                B3Capsule capsule = new B3Capsule
                {
                    center1 = new Vector3(-0.312649f, -0.000003f, 0.016471f),
                    center2 = new Vector3(-0.032986f, 0.000000f, 0.002732f),
                    radius = 0.060000f,
                };
                b3CreateCapsuleShape(bone.bodyId, shapeDef, new Span<B3Capsule>(ref capsule));

                bone.jointType = B3JointType.b3_revoluteJoint;
                bone.localFrameA = new B3Transform
                {
                    p = new Vector3(-0.297979f, -0.000361f, 0.000000f),
                    q = new B3Quat { v = new Vector3(-0.405444f, 0.914059f, 0.010541f), s = 0.000852f },
                };
                bone.localFrameB = new B3Transform
                {
                    p = Vector3.Zero,
                    q = new B3Quat { v = new Vector3(-0.002794f, 0.999936f, 0.010042f), s = 0.004364f },
                };
                bone.twistLimit = new Vector2(-35.0f * B3_DEG_TO_RAD, 35.0f * B3_DEG_TO_RAD);
                bone.jointFriction = 0.06f;
            }

            for (int i = 1; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];
                ref Bone parent = ref human.bones[bone.parentIndex];

                B3BodyId bodyIdA = parent.bodyId;
                B3BodyId bodyIdB = bone.bodyId;

                bone.localFrameA.q = b3NormalizeQuat(bone.localFrameA.q);
                bone.localFrameB.q = b3NormalizeQuat(bone.localFrameB.q);

                if (bone.jointType == B3JointType.b3_revoluteJoint)
                {
                    B3RevoluteJointDef jointDef = b3DefaultRevoluteJointDef();
                    jointDef.@base.bodyIdA = bodyIdA;
                    jointDef.@base.bodyIdB = bodyIdB;
                    jointDef.@base.localFrameA = bone.localFrameA;
                    jointDef.@base.localFrameB = bone.localFrameB;
                    jointDef.enableLimit = true;
                    jointDef.lowerAngle = bone.twistLimit.X;
                    jointDef.upperAngle = bone.twistLimit.Y;
                    jointDef.enableSpring = hertz > 0.0f;
                    jointDef.hertz = hertz;
                    jointDef.dampingRatio = dampingRatio;
                    jointDef.enableMotor = true;
                    jointDef.maxMotorTorque = bone.jointFriction * frictionTorque;
                    bone.jointId = b3CreateRevoluteJoint(worldId, jointDef);
                }
                else if (bone.jointType == B3JointType.b3_sphericalJoint)
                {
                    B3SphericalJointDef jointDef = b3DefaultSphericalJointDef();
                    jointDef.@base.bodyIdA = bodyIdA;
                    jointDef.@base.bodyIdB = bodyIdB;
                    jointDef.@base.localFrameA = bone.localFrameA;
                    jointDef.@base.localFrameB = bone.localFrameB;
                    jointDef.enableConeLimit = true;
                    jointDef.coneAngle = bone.swingLimit;
                    jointDef.enableTwistLimit = true;
                    jointDef.lowerTwistAngle = bone.twistLimit.X;
                    jointDef.upperTwistAngle = bone.twistLimit.Y;
                    jointDef.enableSpring = hertz > 0.0f;
                    jointDef.hertz = hertz;
                    jointDef.dampingRatio = dampingRatio;
                    jointDef.enableMotor = true;
                    jointDef.maxMotorTorque = bone.jointFriction * frictionTorque;
                    bone.jointId = b3CreateSphericalJoint(worldId, jointDef);
                }
            }

            // Disable some collisions
            human.filterJointCount = 0;
            B3FilterJointDef filterDef = b3DefaultFilterJointDef();
            filterDef.@base.bodyIdA = human.bones[(int)BoneId.bone_thigh_l].bodyId;
            filterDef.@base.bodyIdB = human.bones[(int)BoneId.bone_thigh_r].bodyId;
            human.filterJoints[human.filterJointCount++] = b3CreateFilterJoint(worldId, filterDef);
            filterDef.@base.bodyIdA = human.bones[(int)BoneId.bone_neck].bodyId;
            filterDef.@base.bodyIdB = human.bones[(int)BoneId.bone_upper_arm_l].bodyId;
            human.filterJoints[human.filterJointCount++] = b3CreateFilterJoint(worldId, filterDef);
            filterDef.@base.bodyIdA = human.bones[(int)BoneId.bone_neck].bodyId;
            filterDef.@base.bodyIdB = human.bones[(int)BoneId.bone_upper_arm_r].bodyId;
            human.filterJoints[human.filterJointCount++] = b3CreateFilterJoint(worldId, filterDef);

            human.isSpawned = true;
        }

        /// <summary>
        /// There are no allocations so this does not need to be called when the world is destroyed.
        /// </summary>
        public static void DestroyHuman(Human human)
        {
            B3_ASSERT(human.isSpawned == true);

            for (int i = 0; i < human.filterJointCount; ++i)
            {
                b3DestroyJoint(human.filterJoints[i], false);
                human.filterJoints[i] = b3_nullJointId;
            }

            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                if ((human.bones[i].jointId.index1 == 0))
                {
                    continue;
                }

                b3DestroyJoint(human.bones[i].jointId, false);
                human.bones[i].jointId = b3_nullJointId;
            }

            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                if ((human.bones[i].bodyId.index1 == 0))
                {
                    continue;
                }

                b3DestroyBody(human.bones[i].bodyId);
                human.bones[i].bodyId = b3_nullBodyId;
            }

            human.isSpawned = false;
        }

        public static void Human_SetVelocity(Human human, Vector3 velocity)
        {
            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                B3BodyId bodyId = human.bones[i].bodyId;

                if ((bodyId.index1 == 0))
                {
                    continue;
                }

                b3Body_SetLinearVelocity(bodyId, velocity);
            }
        }

        public static void Human_ApplyRandomAngularImpulse(Human human, float magnitude)
        {
            B3_ASSERT(human.isSpawned == true);
            Vector3 range = new Vector3(magnitude, magnitude, magnitude);
            Vector3 impulse = RandomVec3(b3Neg(range), range);
            b3Body_ApplyAngularImpulse(human.bones[(int)BoneId.bone_spine_01].bodyId, impulse, true);
        }

        public static void Human_SetJointFrictionTorque(Human human, float torque)
        {
            B3_ASSERT(human.isSpawned == true);
            human.frictionTorque = torque;

            for (int i = 1; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];
                if (bone.jointType == B3JointType.b3_revoluteJoint)
                {
                    b3RevoluteJoint_SetMaxMotorTorque(bone.jointId, bone.jointFriction * torque);
                }
                else
                {
                    b3SphericalJoint_SetMaxMotorTorque(bone.jointId, bone.jointFriction * torque);
                }
            }
        }

        public static void Human_SetJointSpringHertz(Human human, float hertz)
        {
            B3_ASSERT(human.isSpawned == true);
            for (int i = 1; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];
                if (bone.jointType == B3JointType.b3_revoluteJoint)
                {
                    b3RevoluteJoint_SetSpringHertz(bone.jointId, hertz);
                }
                else
                {
                    b3SphericalJoint_SetSpringHertz(bone.jointId, hertz);
                }
            }
        }

        public static void Human_SetJointDampingRatio(Human human, float dampingRatio)
        {
            B3_ASSERT(human.isSpawned == true);
            for (int i = 1; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];
                if (bone.jointType == B3JointType.b3_revoluteJoint)
                {
                    b3RevoluteJoint_SetSpringDampingRatio(bone.jointId, dampingRatio);
                }
                else
                {
                    b3SphericalJoint_SetSpringDampingRatio(bone.jointId, dampingRatio);
                }
            }
        }

        public static void Human_AlignSpring(Human human, B3WorldId worldId, B3BodyId groundId, float hertz, float dampingRatio)
        {
            B3_ASSERT(human.isSpawned == true);

            ref Bone bone = ref human.bones[(int)BoneId.bone_pelvis];
            B3_ASSERT((bone.jointId.index1 == 0) == true);
            B3Quat q = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisZ, b3Vec3_axisY);
            B3Quat qb = b3Body_GetRotation(bone.bodyId);

            B3ParallelJointDef jointDef = b3DefaultParallelJointDef();
            jointDef.@base.bodyIdA = groundId;
            jointDef.@base.bodyIdB = bone.bodyId;
            jointDef.@base.localFrameA.q = q;
            jointDef.@base.localFrameB.q = b3InvMulQuat(qb, q);
            jointDef.@base.drawScale = 2.0f;
            jointDef.@base.collideConnected = true;
            jointDef.hertz = hertz;
            jointDef.dampingRatio = dampingRatio;

            bone.jointId = b3CreateParallelJoint(worldId, jointDef);
        }

        public static void Human_CreateMotorAnchors(Human human, B3WorldId worldId)
        {
            B3BodyDef anchorDef = b3DefaultBodyDef();
            anchorDef.type = B3BodyType.b3_kinematicBody;

            B3MotorJointDef motorDef = b3DefaultMotorJointDef();
            motorDef.angularHertz = 5.0f;
            motorDef.angularDampingRatio = 1.0f;
            motorDef.linearHertz = 5.0f;
            motorDef.linearDampingRatio = 1.0f;
            motorDef.maxSpringForce = float.MaxValue;
            motorDef.maxSpringTorque = float.MaxValue;

            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];

                B3WorldTransform bodyTransform = b3Body_GetTransform(bone.bodyId);
                anchorDef.position = bodyTransform.p;
                anchorDef.rotation = bodyTransform.q;
                bone.anchorId = b3CreateBody(worldId, anchorDef);

                motorDef.@base.bodyIdA = bone.anchorId;
                motorDef.@base.bodyIdB = bone.bodyId;

                bone.anchorJointId = b3CreateMotorJoint(worldId, motorDef);
            }
        }

        public static void Human_CreateParallelAnchors(Human human, B3WorldId worldId)
        {
            B3BodyDef anchorDef = b3DefaultBodyDef();
            anchorDef.type = B3BodyType.b3_kinematicBody;

            B3Quat qFrameWorld = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisZ, b3Vec3_axisY);
            B3ParallelJointDef jointDef = b3DefaultParallelJointDef();
            jointDef.hertz = 8.0f;
            jointDef.dampingRatio = 1.0f;
            jointDef.maxTorque = 800.0f;

            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];

                B3WorldTransform bodyTransform = b3Body_GetTransform(bone.bodyId);
                anchorDef.position = bodyTransform.p;
                anchorDef.rotation = bodyTransform.q;
                bone.anchorId = b3CreateBody(worldId, anchorDef);

                jointDef.@base.bodyIdA = bone.anchorId;
                jointDef.@base.bodyIdB = bone.bodyId;

                B3Quat frameQuat = b3InvMulQuat(bodyTransform.q, qFrameWorld);
                jointDef.@base.localFrameA.q = frameQuat;
                jointDef.@base.localFrameB.q = frameQuat;

                bone.anchorJointId = b3CreateParallelJoint(worldId, jointDef);
            }
        }

        public static void Human_SetBullet(Human human, bool flag)
        {
            for (int i = 0; i < (int)BoneId.bone_count; ++i)
            {
                ref Bone bone = ref human.bones[i];
                b3Body_SetBullet(bone.bodyId, flag);
            }
        }
    }
}
