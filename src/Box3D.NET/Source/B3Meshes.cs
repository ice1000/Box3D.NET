// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3Maps;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3Meshes
    {
        /// <summary>
        /// Lookup table for 8-bit compressed triangle neighbor angles.
        /// </summary>
        public static B3CosSin[] s_quantizedCosSin = [new B3CosSin { cosine = 1.0f, sine = 0.0f }, new B3CosSin { cosine = 0.9999235f, sine = 0.012368159f }, new B3CosSin { cosine = 0.99969405f, sine = 0.024734428f }, new B3CosSin { cosine = 0.9993117f, sine = 0.03709691f }, new B3CosSin { cosine = 0.99877644f, sine = 0.04945372f }, new B3CosSin { cosine = 0.99808836f, sine = 0.061802965f }, new B3CosSin { cosine = 0.99724764f, sine = 0.074142754f }, new B3CosSin { cosine = 0.9962543f, sine = 0.0864712f }, new B3CosSin { cosine = 0.99510866f, sine = 0.09878642f }, new B3CosSin { cosine = 0.9938107f, sine = 0.111086525f }, new B3CosSin { cosine = 0.9923608f, sine = 0.12336964f }, new B3CosSin { cosine = 0.990759f, sine = 0.13563387f }, new B3CosSin { cosine = 0.9890057f, sine = 0.14787737f }, new B3CosSin { cosine = 0.9871011f, sine = 0.16009824f }, new B3CosSin { cosine = 0.9850455f, sine = 0.17229462f }, new B3CosSin { cosine = 0.98283917f, sine = 0.18446463f }, new B3CosSin { cosine = 0.98048246f, sine = 0.19660644f }, new B3CosSin { cosine = 0.97797585f, sine = 0.20871817f }, new B3CosSin { cosine = 0.97531956f, sine = 0.22079796f }, new B3CosSin { cosine = 0.9725141f, sine = 0.23284398f }, new B3CosSin { cosine = 0.96955985f, sine = 0.24485438f }, new B3CosSin { cosine = 0.9664573f, sine = 0.25682732f }, new B3CosSin { cosine = 0.9632069f, sine = 0.26876098f }, new B3CosSin { cosine = 0.9598091f, sine = 0.2806535f }, new B3CosSin { cosine = 0.95626456f, sine = 0.29250312f }, new B3CosSin { cosine = 0.9525737f, sine = 0.304308f }, new B3CosSin { cosine = 0.9487371f, sine = 0.3160663f }, new B3CosSin { cosine = 0.9447554f, sine = 0.32777625f }, new B3CosSin { cosine = 0.9406291f, sine = 0.33943605f }, new B3CosSin { cosine = 0.936359f, sine = 0.35104394f }, new B3CosSin { cosine = 0.9319456f, sine = 0.36259815f }, new B3CosSin { cosine = 0.9273896f, sine = 0.37409684f }, new B3CosSin { cosine = 0.9226918f, sine = 0.38553834f }, new B3CosSin { cosine = 0.9178528f, sine = 0.39692086f }, new B3CosSin { cosine = 0.91287345f, sine = 0.40824264f }, new B3CosSin { cosine = 0.9077544f, sine = 0.419502f }, new B3CosSin { cosine = 0.9024965f, sine = 0.43069714f }, new B3CosSin { cosine = 0.89710057f, sine = 0.44182643f }, new B3CosSin { cosine = 0.89156735f, sine = 0.4528881f }, new B3CosSin { cosine = 0.88589776f, sine = 0.4638805f }, new B3CosSin { cosine = 0.8800927f, sine = 0.47480196f }, new B3CosSin { cosine = 0.8741529f, sine = 0.48565078f }, new B3CosSin { cosine = 0.8680794f, sine = 0.4964253f }, new B3CosSin { cosine = 0.8618732f, sine = 0.5071239f }, new B3CosSin { cosine = 0.8555351f, sine = 0.51774484f }, new B3CosSin { cosine = 0.8490661f, sine = 0.52828664f }, new B3CosSin { cosine = 0.8424672f, sine = 0.5387476f }, new B3CosSin { cosine = 0.83573943f, sine = 0.5491262f }, new B3CosSin { cosine = 0.8288838f, sine = 0.55942076f }, new B3CosSin { cosine = 0.82190144f, sine = 0.5696297f }, new B3CosSin { cosine = 0.8147933f, sine = 0.57975155f }, new B3CosSin { cosine = 0.8075605f, sine = 0.58978474f }, new B3CosSin { cosine = 0.8002042f, sine = 0.59972763f }, new B3CosSin { cosine = 0.79272544f, sine = 0.60957885f }, new B3CosSin { cosine = 0.78512543f, sine = 0.6193367f }, new B3CosSin { cosine = 0.7774054f, sine = 0.62899995f }, new B3CosSin { cosine = 0.7695663f, sine = 0.6385669f }, new B3CosSin { cosine = 0.76160955f, sine = 0.6480362f }, new B3CosSin { cosine = 0.7535363f, sine = 0.65740633f }, new B3CosSin { cosine = 0.74534774f, sine = 0.66667587f }, new B3CosSin { cosine = 0.73704517f, sine = 0.6758435f }, new B3CosSin { cosine = 0.7286299f, sine = 0.6849077f }, new B3CosSin { cosine = 0.7201031f, sine = 0.6938671f }, new B3CosSin { cosine = 0.71146613f, sine = 0.70272034f }, new B3CosSin { cosine = 0.70272034f, sine = 0.71146613f }, new B3CosSin { cosine = 0.6938671f, sine = 0.7201031f }, new B3CosSin { cosine = 0.6849077f, sine = 0.7286299f }, new B3CosSin { cosine = 0.6758435f, sine = 0.73704517f }, new B3CosSin { cosine = 0.66667587f, sine = 0.74534774f }, new B3CosSin { cosine = 0.65740633f, sine = 0.7535363f }, new B3CosSin { cosine = 0.6480362f, sine = 0.76160955f }, new B3CosSin { cosine = 0.6385669f, sine = 0.7695663f }, new B3CosSin { cosine = 0.62899995f, sine = 0.7774054f }, new B3CosSin { cosine = 0.6193367f, sine = 0.78512543f }, new B3CosSin { cosine = 0.60957885f, sine = 0.79272544f }, new B3CosSin { cosine = 0.59972763f, sine = 0.8002042f }, new B3CosSin { cosine = 0.58978474f, sine = 0.8075605f }, new B3CosSin { cosine = 0.57975155f, sine = 0.8147933f }, new B3CosSin { cosine = 0.5696297f, sine = 0.82190144f }, new B3CosSin { cosine = 0.55942076f, sine = 0.8288838f }, new B3CosSin { cosine = 0.5491262f, sine = 0.83573943f }, new B3CosSin { cosine = 0.5387476f, sine = 0.8424672f }, new B3CosSin { cosine = 0.52828664f, sine = 0.8490661f }, new B3CosSin { cosine = 0.51774484f, sine = 0.8555351f }, new B3CosSin { cosine = 0.5071239f, sine = 0.8618732f }, new B3CosSin { cosine = 0.4964253f, sine = 0.8680794f }, new B3CosSin { cosine = 0.48565078f, sine = 0.8741529f }, new B3CosSin { cosine = 0.47480196f, sine = 0.8800927f }, new B3CosSin { cosine = 0.4638805f, sine = 0.88589776f }, new B3CosSin { cosine = 0.4528881f, sine = 0.89156735f }, new B3CosSin { cosine = 0.44182643f, sine = 0.89710057f }, new B3CosSin { cosine = 0.43069714f, sine = 0.9024965f }, new B3CosSin { cosine = 0.419502f, sine = 0.9077544f }, new B3CosSin { cosine = 0.40824264f, sine = 0.91287345f }, new B3CosSin { cosine = 0.39692086f, sine = 0.9178528f }, new B3CosSin { cosine = 0.38553834f, sine = 0.9226918f }, new B3CosSin { cosine = 0.37409684f, sine = 0.9273896f }, new B3CosSin { cosine = 0.36259815f, sine = 0.9319456f }, new B3CosSin { cosine = 0.35104394f, sine = 0.936359f }, new B3CosSin { cosine = 0.33943605f, sine = 0.9406291f }, new B3CosSin { cosine = 0.32777625f, sine = 0.9447554f }, new B3CosSin { cosine = 0.3160663f, sine = 0.9487371f }, new B3CosSin { cosine = 0.304308f, sine = 0.9525737f }, new B3CosSin { cosine = 0.29250312f, sine = 0.95626456f }, new B3CosSin { cosine = 0.2806535f, sine = 0.9598091f }, new B3CosSin { cosine = 0.26876098f, sine = 0.9632069f }, new B3CosSin { cosine = 0.25682732f, sine = 0.9664573f }, new B3CosSin { cosine = 0.24485438f, sine = 0.96955985f }, new B3CosSin { cosine = 0.23284398f, sine = 0.9725141f }, new B3CosSin { cosine = 0.22079796f, sine = 0.97531956f }, new B3CosSin { cosine = 0.20871817f, sine = 0.97797585f }, new B3CosSin { cosine = 0.19660644f, sine = 0.98048246f }, new B3CosSin { cosine = 0.18446463f, sine = 0.98283917f }, new B3CosSin { cosine = 0.17229462f, sine = 0.9850455f }, new B3CosSin { cosine = 0.16009824f, sine = 0.9871011f }, new B3CosSin { cosine = 0.14787737f, sine = 0.9890057f }, new B3CosSin { cosine = 0.13563387f, sine = 0.990759f }, new B3CosSin { cosine = 0.12336964f, sine = 0.9923608f }, new B3CosSin { cosine = 0.111086525f, sine = 0.9938107f }, new B3CosSin { cosine = 0.09878642f, sine = 0.99510866f }, new B3CosSin { cosine = 0.0864712f, sine = 0.9962543f }, new B3CosSin { cosine = 0.074142754f, sine = 0.99724764f }, new B3CosSin { cosine = 0.061802965f, sine = 0.99808836f }, new B3CosSin { cosine = 0.04945372f, sine = 0.99877644f }, new B3CosSin { cosine = 0.03709691f, sine = 0.9993117f }, new B3CosSin { cosine = 0.024734428f, sine = 0.99969405f }, new B3CosSin { cosine = 0.012368159f, sine = 0.9999235f }, new B3CosSin { cosine = 0.0f, sine = 1.0f }, new B3CosSin { cosine = -0.012368159f, sine = 0.9999235f }, new B3CosSin { cosine = -0.024734428f, sine = 0.99969405f }, new B3CosSin { cosine = -0.03709691f, sine = 0.9993117f }, new B3CosSin { cosine = -0.04945372f, sine = 0.99877644f }, new B3CosSin { cosine = -0.061802965f, sine = 0.99808836f }, new B3CosSin { cosine = -0.074142754f, sine = 0.99724764f }, new B3CosSin { cosine = -0.0864712f, sine = 0.9962543f }, new B3CosSin { cosine = -0.09878642f, sine = 0.99510866f }, new B3CosSin { cosine = -0.111086525f, sine = 0.9938107f }, new B3CosSin { cosine = -0.12336964f, sine = 0.9923608f }, new B3CosSin { cosine = -0.13563387f, sine = 0.990759f }, new B3CosSin { cosine = -0.14787737f, sine = 0.9890057f }, new B3CosSin { cosine = -0.16009824f, sine = 0.9871011f }, new B3CosSin { cosine = -0.17229462f, sine = 0.9850455f }, new B3CosSin { cosine = -0.18446463f, sine = 0.98283917f }, new B3CosSin { cosine = -0.19660644f, sine = 0.98048246f }, new B3CosSin { cosine = -0.20871817f, sine = 0.97797585f }, new B3CosSin { cosine = -0.22079796f, sine = 0.97531956f }, new B3CosSin { cosine = -0.23284398f, sine = 0.9725141f }, new B3CosSin { cosine = -0.24485438f, sine = 0.96955985f }, new B3CosSin { cosine = -0.25682732f, sine = 0.9664573f }, new B3CosSin { cosine = -0.26876098f, sine = 0.9632069f }, new B3CosSin { cosine = -0.2806535f, sine = 0.9598091f }, new B3CosSin { cosine = -0.29250312f, sine = 0.95626456f }, new B3CosSin { cosine = -0.304308f, sine = 0.9525737f }, new B3CosSin { cosine = -0.3160663f, sine = 0.9487371f }, new B3CosSin { cosine = -0.32777625f, sine = 0.9447554f }, new B3CosSin { cosine = -0.33943605f, sine = 0.9406291f }, new B3CosSin { cosine = -0.35104394f, sine = 0.936359f }, new B3CosSin { cosine = -0.36259815f, sine = 0.9319456f }, new B3CosSin { cosine = -0.37409684f, sine = 0.9273896f }, new B3CosSin { cosine = -0.38553834f, sine = 0.9226918f }, new B3CosSin { cosine = -0.39692086f, sine = 0.9178528f }, new B3CosSin { cosine = -0.40824264f, sine = 0.91287345f }, new B3CosSin { cosine = -0.419502f, sine = 0.9077544f }, new B3CosSin { cosine = -0.43069714f, sine = 0.9024965f }, new B3CosSin { cosine = -0.44182643f, sine = 0.89710057f }, new B3CosSin { cosine = -0.4528881f, sine = 0.89156735f }, new B3CosSin { cosine = -0.4638805f, sine = 0.88589776f }, new B3CosSin { cosine = -0.47480196f, sine = 0.8800927f }, new B3CosSin { cosine = -0.48565078f, sine = 0.8741529f }, new B3CosSin { cosine = -0.4964253f, sine = 0.8680794f }, new B3CosSin { cosine = -0.5071239f, sine = 0.8618732f }, new B3CosSin { cosine = -0.51774484f, sine = 0.8555351f }, new B3CosSin { cosine = -0.52828664f, sine = 0.8490661f }, new B3CosSin { cosine = -0.5387476f, sine = 0.8424672f }, new B3CosSin { cosine = -0.5491262f, sine = 0.83573943f }, new B3CosSin { cosine = -0.55942076f, sine = 0.8288838f }, new B3CosSin { cosine = -0.5696297f, sine = 0.82190144f }, new B3CosSin { cosine = -0.57975155f, sine = 0.8147933f }, new B3CosSin { cosine = -0.58978474f, sine = 0.8075605f }, new B3CosSin { cosine = -0.59972763f, sine = 0.8002042f }, new B3CosSin { cosine = -0.60957885f, sine = 0.79272544f }, new B3CosSin { cosine = -0.6193367f, sine = 0.78512543f }, new B3CosSin { cosine = -0.62899995f, sine = 0.7774054f }, new B3CosSin { cosine = -0.6385669f, sine = 0.7695663f }, new B3CosSin { cosine = -0.6480362f, sine = 0.76160955f }, new B3CosSin { cosine = -0.65740633f, sine = 0.7535363f }, new B3CosSin { cosine = -0.66667587f, sine = 0.74534774f }, new B3CosSin { cosine = -0.6758435f, sine = 0.73704517f }, new B3CosSin { cosine = -0.6849077f, sine = 0.7286299f }, new B3CosSin { cosine = -0.6938671f, sine = 0.7201031f }, new B3CosSin { cosine = -0.70272034f, sine = 0.71146613f }, new B3CosSin { cosine = -0.71146613f, sine = 0.70272034f }, new B3CosSin { cosine = -0.7201031f, sine = 0.6938671f }, new B3CosSin { cosine = -0.7286299f, sine = 0.6849077f }, new B3CosSin { cosine = -0.73704517f, sine = 0.6758435f }, new B3CosSin { cosine = -0.74534774f, sine = 0.66667587f }, new B3CosSin { cosine = -0.7535363f, sine = 0.65740633f }, new B3CosSin { cosine = -0.76160955f, sine = 0.6480362f }, new B3CosSin { cosine = -0.7695663f, sine = 0.6385669f }, new B3CosSin { cosine = -0.7774054f, sine = 0.62899995f }, new B3CosSin { cosine = -0.78512543f, sine = 0.6193367f }, new B3CosSin { cosine = -0.79272544f, sine = 0.60957885f }, new B3CosSin { cosine = -0.8002042f, sine = 0.59972763f }, new B3CosSin { cosine = -0.8075605f, sine = 0.58978474f }, new B3CosSin { cosine = -0.8147933f, sine = 0.57975155f }, new B3CosSin { cosine = -0.82190144f, sine = 0.5696297f }, new B3CosSin { cosine = -0.8288838f, sine = 0.55942076f }, new B3CosSin { cosine = -0.83573943f, sine = 0.5491262f }, new B3CosSin { cosine = -0.8424672f, sine = 0.5387476f }, new B3CosSin { cosine = -0.8490661f, sine = 0.52828664f }, new B3CosSin { cosine = -0.8555351f, sine = 0.51774484f }, new B3CosSin { cosine = -0.8618732f, sine = 0.5071239f }, new B3CosSin { cosine = -0.8680794f, sine = 0.4964253f }, new B3CosSin { cosine = -0.8741529f, sine = 0.48565078f }, new B3CosSin { cosine = -0.8800927f, sine = 0.47480196f }, new B3CosSin { cosine = -0.88589776f, sine = 0.4638805f }, new B3CosSin { cosine = -0.89156735f, sine = 0.4528881f }, new B3CosSin { cosine = -0.89710057f, sine = 0.44182643f }, new B3CosSin { cosine = -0.9024965f, sine = 0.43069714f }, new B3CosSin { cosine = -0.9077544f, sine = 0.419502f }, new B3CosSin { cosine = -0.91287345f, sine = 0.40824264f }, new B3CosSin { cosine = -0.9178528f, sine = 0.39692086f }, new B3CosSin { cosine = -0.9226918f, sine = 0.38553834f }, new B3CosSin { cosine = -0.9273896f, sine = 0.37409684f }, new B3CosSin { cosine = -0.9319456f, sine = 0.36259815f }, new B3CosSin { cosine = -0.936359f, sine = 0.35104394f }, new B3CosSin { cosine = -0.9406291f, sine = 0.33943605f }, new B3CosSin { cosine = -0.9447554f, sine = 0.32777625f }, new B3CosSin { cosine = -0.9487371f, sine = 0.3160663f }, new B3CosSin { cosine = -0.9525737f, sine = 0.304308f }, new B3CosSin { cosine = -0.95626456f, sine = 0.29250312f }, new B3CosSin { cosine = -0.9598091f, sine = 0.2806535f }, new B3CosSin { cosine = -0.9632069f, sine = 0.26876098f }, new B3CosSin { cosine = -0.9664573f, sine = 0.25682732f }, new B3CosSin { cosine = -0.96955985f, sine = 0.24485438f }, new B3CosSin { cosine = -0.9725141f, sine = 0.23284398f }, new B3CosSin { cosine = -0.97531956f, sine = 0.22079796f }, new B3CosSin { cosine = -0.97797585f, sine = 0.20871817f }, new B3CosSin { cosine = -0.98048246f, sine = 0.19660644f }, new B3CosSin { cosine = -0.98283917f, sine = 0.18446463f }, new B3CosSin { cosine = -0.9850455f, sine = 0.17229462f }, new B3CosSin { cosine = -0.9871011f, sine = 0.16009824f }, new B3CosSin { cosine = -0.9890057f, sine = 0.14787737f }, new B3CosSin { cosine = -0.990759f, sine = 0.13563387f }, new B3CosSin { cosine = -0.9923608f, sine = 0.12336964f }, new B3CosSin { cosine = -0.9938107f, sine = 0.111086525f }, new B3CosSin { cosine = -0.99510866f, sine = 0.09878642f }, new B3CosSin { cosine = -0.9962543f, sine = 0.0864712f }, new B3CosSin { cosine = -0.99724764f, sine = 0.074142754f }, new B3CosSin { cosine = -0.99808836f, sine = 0.061802965f }, new B3CosSin { cosine = -0.99877644f, sine = 0.04945372f }, new B3CosSin { cosine = -0.9993117f, sine = 0.03709691f }, new B3CosSin { cosine = -0.99969405f, sine = 0.024734428f }, new B3CosSin { cosine = -0.9999235f, sine = 0.012368159f }, new B3CosSin { cosine = -1.0f, sine = 0.0f }];

        public static bool b3IsLeaf(ref readonly B3MeshNode node)
        {
            return (int)node.data.asLeaf.type == B3_LEAF_NODE;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3MeshNode b3GetLeftChildWrite(ref readonly B3MeshNode node)
        {
            return ref Unsafe.AsRef(in b3GetLeftChild(in node));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly B3MeshNode b3GetLeftChild(ref readonly B3MeshNode node)
        {
            B3_ASSERT(b3IsLeaf(in node) == false);
            return ref Unsafe.Add(ref Unsafe.AsRef(in node), 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3MeshNode b3GetRightChildWrite(ref readonly B3MeshNode node)
        {
            return ref Unsafe.AsRef(in b3GetRightChild(in node));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly B3MeshNode b3GetRightChild(ref readonly B3MeshNode node)
        {
            B3_ASSERT(b3IsLeaf(in node) == false);
            return ref Unsafe.Add(ref Unsafe.AsRef(in node), (int)node.data.asNode.childOffset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly B3MeshNode b3GetRoot(B3MeshData mesh)
        {
            return ref mesh.nodes[0];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref B3MeshNode b3GetRootWrite(B3MeshData mesh)
        {
            return ref mesh.nodes[0];
        }

        public static int b3GetNodeHeight(in B3MeshNode node)
        {
            if (b3IsLeaf(in node))
            {
                return 0;
            }

            ref readonly B3MeshNode leftChild = ref b3GetLeftChild(in node);
            int leftHeight = b3GetNodeHeight(leftChild);
            ref readonly B3MeshNode rightChild = ref b3GetRightChild(in node);
            int rightHeight = b3GetNodeHeight(rightChild);

            return 1 + b3MaxInt(leftHeight, rightHeight);
        }

        /// <summary>
        /// Get the height of the mesh BVH.
        /// </summary>
        public static int b3GetHeight(B3MeshData mesh)
        {
            ref readonly B3MeshNode root = ref b3GetRoot(mesh);
            if (Unsafe.IsNullRef(in root))
            {
                return 0;
            }

            return b3GetNodeHeight(root);
        }

        public static bool b3IsDegenerate(Vector3 v1, Vector3 v2, Vector3 v3, float minArea)
        {
            Vector3 normal = b3Cross(b3Sub(v2, v1), b3Sub(v3, v1));
            float lengthSq = b3LengthSquared(normal);
            return lengthSq < minArea * minArea;
        }

        public static bool b3IsNonDegenerate(B3MeshData mesh, float minArea)
        {
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);

            // Check triangles
            for (int index = 0; index < mesh.triangleCount; ++index)
            {
                // Index range
                B3MeshTriangle triangle = triangles[index];
                if (triangle.index1 >= mesh.vertexCount)
                {
                    return false;
                }

                if (triangle.index2 >= mesh.vertexCount)
                {
                    return false;
                }

                if (triangle.index3 >= mesh.vertexCount)
                {
                    return false;
                }

                // Degenerate topology
                if (triangle.index1 == triangle.index2)
                {
                    return false;
                }
                if (triangle.index1 == triangle.index3)
                {
                    return false;
                }
                if (triangle.index2 == triangle.index3)
                {
                    return false;
                }

                // Degenerate geometry
                Vector3 vertex1 = vertices[triangle.index1];
                Vector3 vertex2 = vertices[triangle.index2];
                Vector3 vertex3 = vertices[triangle.index3];
                if (b3IsDegenerate(vertex1, vertex2, vertex3, minArea))
                {
                    return false;
                }
            }

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3GetNodeAABB(in B3MeshNode node)
        {
            return new B3AABB { lowerBound = node.lowerBound, upperBound = node.upperBound };
        }

        public static bool b3IsConsistent(B3MeshData mesh)
        {
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);

            // Check nodes
            int count = 0;
            Span<int> stack = stackalloc int[64];
            stack[count++] = b3GetMeshNodeIndex(mesh, b3GetRoot(mesh));

            while (count > 0)
            {
                ref readonly B3MeshNode node = ref b3GetMeshNodes(mesh)[stack[--count]];
                B3AABB nodeBounds = b3GetNodeAABB(node);

                if (b3IsLeaf(in node) == false)
                {
                    ref readonly B3MeshNode child1 = ref b3GetLeftChild(in node);
                    B3AABB bounds1 = b3GetNodeAABB(child1);
                    ref readonly B3MeshNode child2 = ref b3GetRightChild(in node);
                    B3AABB bounds2 = b3GetNodeAABB(child2);

                    if (b3AABB_Contains(nodeBounds, bounds1) == false)
                    {
                        return false;
                    }

                    if (b3AABB_Contains(nodeBounds, bounds2) == false)
                    {
                        return false;
                    }

                    stack[count++] = b3GetMeshNodeIndex(mesh, child2);
                    stack[count++] = b3GetMeshNodeIndex(mesh, child1);
                }
                else
                {
                    B3AABB triangleBounds = B3_BOUNDS3_EMPTY;
                    for (uint index = 0; index < node.data.asLeaf.triangleCount; ++index)
                    {
                        int triangleIndex = (int)(node.triangleOffset + index);
                        B3_ASSERT(0 <= triangleIndex && triangleIndex < mesh.triangleCount);

                        B3MeshTriangle triangle = triangles[triangleIndex];

                        B3AABB vertexBounds = B3_BOUNDS3_EMPTY;
                        vertexBounds = b3AABB_AddPoint(vertexBounds, vertices[triangle.index1]);
                        vertexBounds = b3AABB_AddPoint(vertexBounds, vertices[triangle.index2]);
                        vertexBounds = b3AABB_AddPoint(vertexBounds, vertices[triangle.index3]);

                        triangleBounds = b3AABB_Union(triangleBounds, vertexBounds);
                    }

                    if (!b3AABB_Contains(nodeBounds, triangleBounds))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool b3IsValidMesh(B3MeshData meshData)
        {
            if (meshData == null)
            {
                return false;
            }

            if (meshData.version != B3_MESH_VERSION)
            {
                return false;
            }

            if (meshData.byteCount < Unsafe.SizeOf<B3MeshData>())
            {
                return false;
            }

            return b3IsConsistent(meshData);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3GetStridedVertex(ReadOnlySpan<Vector3> vertices, int index, ulong stride)
        {
            return MemoryMarshal.Read<Vector3>(MemoryMarshal.AsBytes(vertices)[(int)((ulong)index * stride)..]);
        }

        public static void b3CreateSpatialHash(B3SpatialHash h, Vector3[] vertices, int vertexCount, ulong stride, float tolerance)
        {
            h.vertices = vertices;
            h.vertexCount = vertexCount;
            h.stride = stride;
            h.tolerance = tolerance;
            h.cellSize = 2.0f * tolerance;
            b3Array_CreateN(ref h.nodes, vertexCount);

            b3VertexMap_init(h.vertexMap);
            b3VertexMap_reserve(h.vertexMap, (ulong)vertexCount);

            B3_ASSERT(h.cellSize > 0.0f);
        }

        public static void b3DestroySpatialHash(B3SpatialHash h)
        {
            b3VertexMap_cleanup(h.vertexMap);
            b3Array_Destroy(ref h.nodes);
        }

        /// <summary>
        /// Welding works by bucketing nearby vertices into identical keys in a hash table.
        /// Bucketing is done manually with an array.
        /// </summary>
        public static int b3SpatialHash_FindDuplicate(B3SpatialHash h, int currentIndex)
        {
            B3_ASSERT(currentIndex < h.vertexCount);
            ulong stride = h.stride;
            Vector3 vertex = b3GetStridedVertex(h.vertices, currentIndex, stride);
            float cellSize = h.cellSize;
            float tolerance = h.tolerance;

            // Get the grid coordinates for the current vertex
            int baseX = (int)MathF.Floor(vertex.X / cellSize);
            int baseY = (int)MathF.Floor(vertex.Y / cellSize);
            int baseZ = (int)MathF.Floor(vertex.Z / cellSize);

            // Check the current cell and all 26 neighboring cells (3x3x3 - 1)
            for (int dx = -1; dx <= 1; ++dx)
            {
                for (int dy = -1; dy <= 1; ++dy)
                {
                    for (int dz = -1; dz <= 1; ++dz)
                    {
                        int x = baseX + dx;
                        int y = baseY + dy;
                        int z = baseZ + dz;

                        // Compute hash for this neighboring cell (this is the key in the map)
                        ulong key = 0;
                        key ^= (ulong)x + 0x9e3779b9u + (key << 6) + (key >> 2);
                        key ^= (ulong)y + 0x9e3779b9u + (key << 6) + (key >> 2);
                        key ^= (ulong)z + 0x9e3779b9u + (key << 6) + (key >> 2);

                        var it2 = b3VertexMap_get(h.vertexMap, key);
                        if (b3VertexMap_is_end(it2) == false)
                        {
                            // Check all vertices in this key
                            int nodeIndex = it2.data.val;

                            while (nodeIndex != B3_NULL_INDEX)
                            {
                                B3VertexNode node = h.nodes.data[nodeIndex];

                                int existingIndex = node.vertexIndex;
                                B3_ASSERT(existingIndex < currentIndex);
                                B3_ASSERT(existingIndex < h.vertexCount);

                                Vector3 other = b3GetStridedVertex(h.vertices, existingIndex, stride);

                                // IsEqual inlined: check if vertices are within tolerance
                                if (MathF.Abs(vertex.X - other.X) <= tolerance && MathF.Abs(vertex.Y - other.Y) <= tolerance && MathF.Abs(vertex.Z - other.Z) <= tolerance)
                                {
                                    // Found duplicate
                                    return existingIndex;
                                }

                                nodeIndex = node.nextNodeIndex;
                            }
                        }
                    }
                }
            }

            // No duplicate found, add to hash table
            ulong currentKey = 0;
            currentKey ^= (ulong)baseX + 0x9e3779b9u + (currentKey << 6) + (currentKey >> 2);
            currentKey ^= (ulong)baseY + 0x9e3779b9u + (currentKey << 6) + (currentKey >> 2);
            currentKey ^= (ulong)baseZ + 0x9e3779b9u + (currentKey << 6) + (currentKey >> 2);

            var it = b3VertexMap_get(h.vertexMap, currentKey);
            if (b3VertexMap_is_end(it) == false)
            {
                int nodeIndex = it.data.val;

                B3VertexNode node = new B3VertexNode { vertexIndex = currentIndex, nextNodeIndex = nodeIndex };

                it.data.val = h.nodes.count;
                b3Array_Push(ref h.nodes, node);
            }
            else
            {
                B3VertexNode node = new B3VertexNode { vertexIndex = currentIndex, nextNodeIndex = B3_NULL_INDEX };

                b3VertexMap_insert(h.vertexMap, currentKey, h.nodes.count);
                b3Array_Push(ref h.nodes, node);
            }

            // Not welded
            return B3_NULL_INDEX;
        }

        public static int b3WeldVertices(ref B3WeldData data, float tolerance)
        {
            int vertexCount = data.vertexCount;
            int uniqueCount = 0;
            ulong stride = data.stride;

            // Create spatial hash and find duplicates
            B3SpatialHash spatialHash = new B3SpatialHash();
            b3CreateSpatialHash(spatialHash, data.srcVertices, vertexCount, stride, tolerance);
            B3Array<int> vertexMapping = default;
            b3Array_Resize(ref vertexMapping, vertexCount);

            for (int i = 0; i < vertexCount; ++i)
            {
                int duplicateIndex = b3SpatialHash_FindDuplicate(spatialHash, i);

                if (duplicateIndex == B3_NULL_INDEX)
                {
                    // New unique vertex
                    vertexMapping.data[i] = uniqueCount;
                    data.dstVertices[uniqueCount] = b3GetStridedVertex(data.srcVertices, i, stride);
                    uniqueCount += 1;
                }
                else
                {
                    // Found duplicate, map to existing vertex
                    vertexMapping.data[i] = vertexMapping.data[duplicateIndex];
                }
            }

            // Update indices to reference the new vertex array
            int indexCount = data.indexCount;
            for (int i = 0; i < indexCount; ++i)
            {
                int srcIndex = data.srcIndices[i];
                B3_ASSERT(0 <= srcIndex && srcIndex < vertexCount);
                data.dstIndices[i] = vertexMapping.data[srcIndex];
            }

            b3DestroySpatialHash(spatialHash);
            b3Array_Destroy(ref vertexMapping);

            return uniqueCount;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3StoreLeaf(ref B3MeshNode node, in B3AABB aabb, int triangleCount, int triangleOffset)
        {
            node.data.asLeaf.type = B3_LEAF_NODE;
            node.data.asLeaf.triangleCount = (uint)triangleCount;
            node.triangleOffset = (uint)triangleOffset;
            node.lowerBound = aabb.lowerBound;
            node.upperBound = aabb.upperBound;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3PrimitiveMinW4(Vector128<float> a, Vector128<float> b)
        {
            return b3MinW4(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> b3PrimitiveMaxW4(Vector128<float> a, Vector128<float> b)
        {
            return b3MaxW4(a, b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3PrimitiveLanes(Vector128<float> v, int first)
        {
            B3FixedArray4<float> lanes = default;
            b3StoreW4(ref lanes[0], v);
            return new Vector3(lanes[first], lanes[first + 1], lanes[first + 2]);
        }

        public static B3AABB b3PrimitiveBounds(ReadOnlySpan<B3Primitive> primitives, int count)
        {
            Vector128<float> lower = b3SplatW4(float.MaxValue);
            Vector128<float> upper = b3SplatW4(-float.MaxValue);

            for (int i = 0; i < count; ++i)
            {
                ReadOnlySpan<float> p = b3FloatSpan(in primitives[i].aabb.lowerBound.X);
                lower = b3PrimitiveMinW4(lower, b3LoadW4(in p[0]));
                upper = b3PrimitiveMaxW4(upper, b3LoadW4(in p[2]));
            }

            return new B3AABB { lowerBound = b3PrimitiveLanes(lower, 0), upperBound = b3PrimitiveLanes(upper, 1) };
        }

        public static B3AABB b3PrimitiveCenterBounds(ReadOnlySpan<B3Primitive> primitives, int count)
        {
            Vector128<float> lower = b3LoadW4(in b3FloatSpan(in primitives[0].aabb.lowerBound.X)[5]);
            Vector128<float> upper = lower;

            for (int i = 1; i < count; ++i)
            {
                Vector128<float> center = b3LoadW4(in b3FloatSpan(in primitives[i].aabb.lowerBound.X)[5]);
                lower = b3PrimitiveMinW4(lower, center);
                upper = b3PrimitiveMaxW4(upper, center);
            }

            return new B3AABB { lowerBound = b3PrimitiveLanes(lower, 1), upperBound = b3PrimitiveLanes(upper, 1) };
        }

        public static B3Split b3SplitBinnedSah(int count, Span<B3Primitive> primitives)
        {
            B3Split split = default;
            split.axis = -1;
            split.index = -1;

            // Compute bounds of primitive centroids and choose split axis
            B3AABB bounds = b3PrimitiveCenterBounds(primitives, count);
            Vector128<float> emptyLower = b3SplatW4(float.MaxValue);
            Vector128<float> emptyUpper = b3SplatW4(-float.MaxValue);

            // Compute costs for splitting after each bucket and keep track of best split
            // This is a small O(n^2) loop. This can be further optimized, but it is already
            // very fast and is kept for simplicity right now.
            int bestBucket = -1;
            float bestCost = float.MaxValue;

            Vector3 extent = b3AABB_Extents(bounds);
            B3FixedArray3<bool> binAxis = default;
            B3FixedArray3<float> factors = default;
            B3FixedArray3<B3FixedArray8<B3Bucket>> axisBuckets = default;
            for (int axis = 0; axis < 3; ++axis)
            {
                binAxis[axis] = b3GetByIndex(extent, axis) >= B3_LINEAR_SLOP;
                factors[axis] = binAxis[axis] ? B3_BIN_COUNT * (1.0f - FLT_EPSILON) / (b3GetByIndex(bounds.upperBound, axis) - b3GetByIndex(bounds.lowerBound, axis)) : 0.0f;

                for (int i = 0; i < B3_BIN_COUNT; ++i)
                {
                    axisBuckets[axis][i].lower = emptyLower;
                    axisBuckets[axis][i].upper = emptyUpper;
                    axisBuckets[axis][i].count = 0;
                }
            }

            for (int i = 0; i < count; ++i)
            {
                Vector3 center = primitives[i].center;
                int indexX = (int)(factors[0] * (center.X - bounds.lowerBound.X));
                int indexY = (int)(factors[1] * (center.Y - bounds.lowerBound.Y));
                int indexZ = (int)(factors[2] * (center.Z - bounds.lowerBound.Z));
                B3_ASSERT(0 <= indexX && indexX < 8);
                B3_ASSERT(0 <= indexY && indexY < 8);
                B3_ASSERT(0 <= indexZ && indexZ < 8);

                primitives[i].binIndex[0] = (sbyte)indexX;
                primitives[i].binIndex[1] = (sbyte)indexY;
                primitives[i].binIndex[2] = (sbyte)indexZ;

                ReadOnlySpan<float> p = b3FloatSpan(in primitives[i].aabb.lowerBound.X);
                Vector128<float> lower = b3LoadW4(in p[0]);
                Vector128<float> upper = b3LoadW4(in p[2]);

                ref B3Bucket bucketX = ref axisBuckets[0][indexX];
                bucketX.count += 1;
                bucketX.lower = b3PrimitiveMinW4(bucketX.lower, lower);
                bucketX.upper = b3PrimitiveMaxW4(bucketX.upper, upper);

                ref B3Bucket bucketY = ref axisBuckets[1][indexY];
                bucketY.count += 1;
                bucketY.lower = b3PrimitiveMinW4(bucketY.lower, lower);
                bucketY.upper = b3PrimitiveMaxW4(bucketY.upper, upper);

                ref B3Bucket bucketZ = ref axisBuckets[2][indexZ];
                bucketZ.count += 1;
                bucketZ.lower = b3PrimitiveMinW4(bucketZ.lower, lower);
                bucketZ.upper = b3PrimitiveMaxW4(bucketZ.upper, upper);
            }

            for (int axis = 0; axis < 3; ++axis)
            {
                if (binAxis[axis] == false)
                {
                    continue;
                }

                Span<B3Bucket> buckets = axisBuckets[axis];

                // Evaluate splits
                for (int i = 0; i < B3_BIN_COUNT - 1; ++i)
                {
                    int leftCount = 0;
                    Vector128<float> leftLower = emptyLower;
                    Vector128<float> leftUpper = emptyUpper;
                    for (int k = 0; k <= i; ++k)
                    {
                        leftCount += buckets[k].count;
                        leftLower = b3PrimitiveMinW4(leftLower, buckets[k].lower);
                        leftUpper = b3PrimitiveMaxW4(leftUpper, buckets[k].upper);
                    }

                    int rightCount = 0;
                    Vector128<float> rightLower = emptyLower;
                    Vector128<float> rightUpper = emptyUpper;
                    for (int k = i + 1; k < B3_BIN_COUNT; ++k)
                    {
                        rightCount += buckets[k].count;
                        rightLower = b3PrimitiveMinW4(rightLower, buckets[k].lower);
                        rightUpper = b3PrimitiveMaxW4(rightUpper, buckets[k].upper);
                    }

                    B3AABB leftBounds = new B3AABB { lowerBound = b3PrimitiveLanes(leftLower, 0), upperBound = b3PrimitiveLanes(leftUpper, 1) };
                    B3AABB rightBounds = new B3AABB { lowerBound = b3PrimitiveLanes(rightLower, 0), upperBound = b3PrimitiveLanes(rightUpper, 1) };

                    B3_ASSERT(leftCount + rightCount == count);
                    if (leftCount > 0 && rightCount > 0)
                    {
                        float cost = leftCount * b3AABB_Area(leftBounds) + rightCount * b3AABB_Area(rightBounds);

                        if (cost < bestCost)
                        {
                            bestBucket = i;
                            bestCost = cost;

                            split.axis = axis;
                            split.index = leftCount;
                            split.leftBounds = leftBounds;
                            split.rightBounds = rightBounds;
                        }
                    }
                }
            }

            // Partition
            if (bestBucket >= 0)
            {
                int axis = split.axis;

                int splitIndex = 0;
                for (int i = 0; i < count; ++i)
                {
                    int index = primitives[i].binIndex[axis];

                    if (index <= bestBucket)
                    {
                        B3Primitive temp = primitives[i];
                        primitives[i] = primitives[splitIndex];
                        primitives[splitIndex] = temp;
                        splitIndex++;
                    }
                }
                B3_ASSERT(splitIndex == split.index);
            }

            return split;
        }

        public static B3Split b3SplitHalf(int count, Span<B3Primitive> primitives)
        {
            // Split in the middle
            int splitIndex = count / 2;

            B3AABB leftBounds = b3PrimitiveBounds(primitives, splitIndex);
            B3AABB rightBounds = b3PrimitiveBounds(primitives[splitIndex..], count - splitIndex);

            B3AABB bounds = b3AABB_Union(leftBounds, rightBounds);
            int axis = b3MajorAxis(b3AABB_Extents(bounds));

            B3Split split = default;
            split.axis = axis;
            split.index = splitIndex;
            split.leftBounds = leftBounds;
            split.rightBounds = rightBounds;

            return split;
        }

        public static B3Split b3SplitMedian(int count, Span<B3Primitive> primitives)
        {
            B3_ASSERT(count > 2);

            B3AABB centerBounds = b3PrimitiveCenterBounds(primitives, count);
            Vector3 lowerBound = centerBounds.lowerBound;
            Vector3 upperBound = centerBounds.upperBound;

            Vector3 d = b3Sub(upperBound, lowerBound);
            Vector3 c = b3MulSV(0.5f, b3Add(lowerBound, upperBound));

            B3Split split = default;
            split.index = -1;

            // Partition longest axis using the Hoare partition scheme
            // https://en.wikipedia.org/wiki/Quicksort
            // https://nicholasvadivelu.com/2021/01/11/array-partition/
            int i1 = 0;
            int i2 = count;
            if (d.X >= d.Y && d.X >= d.Z)
            {
                split.axis = 0;

                float pivot = c.X;

                while (i1 < i2)
                {
                    while (i1 < i2 && primitives[i1].center.X < pivot)
                    {
                        i1 += 1;
                    }

                    while (i1 < i2 && primitives[i2 - 1].center.X >= pivot)
                    {
                        i2 -= 1;
                    }

                    if (i1 < i2)
                    {
                        // Swap primitives
                        B3Primitive temp = primitives[i1];
                        primitives[i1] = primitives[i2 - 1];
                        primitives[i2 - 1] = temp;

                        i1 += 1;
                        i2 -= 1;
                    }
                }
            }
            else if (d.Y >= d.Z)
            {
                split.axis = 1;

                float pivot = c.Y;

                while (i1 < i2)
                {
                    while (i1 < i2 && primitives[i1].center.Y < pivot)
                    {
                        i1 += 1;
                    }

                    while (i1 < i2 && primitives[i2 - 1].center.Y >= pivot)
                    {
                        i2 -= 1;
                    }

                    if (i1 < i2)
                    {
                        // Swap primitives
                        B3Primitive temp = primitives[i1];
                        primitives[i1] = primitives[i2 - 1];
                        primitives[i2 - 1] = temp;

                        i1 += 1;
                        i2 -= 1;
                    }
                }
            }
            else
            {
                split.axis = 2;

                float pivot = c.Z;

                while (i1 < i2)
                {
                    while (i1 < i2 && primitives[i1].center.Z < pivot)
                    {
                        i1 += 1;
                    }

                    while (i1 < i2 && primitives[i2 - 1].center.Z >= pivot)
                    {
                        i2 -= 1;
                    }

                    if (i1 < i2)
                    {
                        // Swap primitives
                        B3Primitive temp = primitives[i1];
                        primitives[i1] = primitives[i2 - 1];
                        primitives[i2 - 1] = temp;

                        i1 += 1;
                        i2 -= 1;
                    }
                }
            }
            B3_ASSERT(i1 == i2);
            B3_ASSERT(0 <= i1 && i1 < count);

            if (i1 == 0 || i1 == count - 1)
            {
                // failed to split
                i1 = count / 2;
            }

            split.index = i1;
            split.leftBounds = b3PrimitiveBounds(primitives, i1);
            split.rightBounds = b3PrimitiveBounds(primitives[i1..], count - i1);
            return split;
        }

        public static bool b3ValidateSplit(int count, Span<B3Primitive> primitives, in B3Split split)
        {
            if (split.axis < 0)
            {
                return false;
            }

            for (int i = 0; i < split.index; ++i)
            {
                if (!b3AABB_Contains(split.leftBounds, primitives[i].aabb))
                {
                    return false;
                }
            }

            for (int i = split.index; i < count; ++i)
            {
                if (!b3AABB_Contains(split.rightBounds, primitives[i].aabb))
                {
                    return false;
                }
            }

            return true;
        }

        public static int b3BuildRecursive(ref B3Array<B3MeshNode> nodes, int count, Span<B3Primitive> primitives, Span<B3Primitive> @base,
            bool useMedianSplit, ref int height)
        {
            if (count > B3_DESIRED_TRIANGLES_PER_LEAF)
            {
                // Try to split the input set using the SAH
                B3Split split = default;
                if (useMedianSplit)
                {
                    split = b3SplitMedian(count, primitives);
                }
                else
                {
                    split = b3SplitBinnedSah(count, primitives);
                }

                if (split.axis < 0)
                {
                    if (count > B3_MAXIMUM_TRIANGLES_PER_LEAF)
                    {
                        // Re-split. This is a less optimal split and can create more false positives!
                        split = b3SplitHalf(count, primitives);
                    }
                    else
                    {
                        B3AABB bounds = b3PrimitiveBounds(primitives, count);

                        // We have only a few triangles left. Create a leaf.
                        int index3 = b3Array_AddIndex(ref nodes);
                        b3StoreLeaf(ref nodes.data[index3], bounds, count, (int)b3PtrDiff<B3Primitive>(primitives, @base));

                        return index3;
                    }
                }
                B3_VALIDATE(b3ValidateSplit(count, primitives, split));

                // Allocate node and recurse
                int index2 = b3Array_AddIndex(ref nodes);
                int heightLeft = 0;
                int heightRight = 0;
                int leftIndex = b3BuildRecursive(ref nodes, split.index, primitives, @base, useMedianSplit, ref heightLeft);
                int rightIndex = b3BuildRecursive(ref nodes, count - split.index, primitives[split.index..], @base, useMedianSplit, ref heightRight);

                height = b3MaxInt(heightLeft, heightRight) + 1;

                B3_ASSERT(leftIndex - index2 == 1 && rightIndex - index2 > 1);

                B3AABB aabb2 = b3AABB_Union(split.leftBounds, split.rightBounds);
                ref B3MeshNode node = ref b3Array_Get(ref nodes, index2);
                node.data.asNode.axis = (uint)split.axis;
                node.data.asNode.childOffset = (uint)(rightIndex - index2);
                node.lowerBound = aabb2.lowerBound;
                node.upperBound = aabb2.upperBound;

                // Zero so mesh->hash is deterministic
                node.triangleOffset = 0;

                return index2;
            }

            B3AABB aabb = b3PrimitiveBounds(primitives, count);

            int index = b3Array_AddIndex(ref nodes);
            b3StoreLeaf(ref nodes.data[index], aabb, count, (int)b3PtrDiff<B3Primitive>(primitives, @base));

            height = 1;

            return index;
        }

        public static bool b3SortMeshTriangles(B3MeshData mesh)
        {
            Span<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            Span<byte> materialIndices = b3GetMeshMaterialIndices(mesh);

            // Sort triangles in depth-first-order
            int offset = 0;
            B3Array<B3MeshTriangle> tempTriangles = default;
            b3Array_CreateN(ref tempTriangles, mesh.triangleCount);

            B3Array<byte> tempMaterialIndices = default;
            b3Array_CreateN(ref tempMaterialIndices, mesh.triangleCount);

            int count = 0;
            Span<int> stack = stackalloc int[256];
            stack[count++] = 0;

            while (count > 0)
            {
                ref B3MeshNode node = ref b3GetMeshNodes(mesh)[stack[--count]];

                if (b3IsLeaf(in node) == false)
                {
                    if (count >= B3_MESH_STACK_SIZE - 2)
                    {
                        return false;
                    }

                    stack[count++] = b3GetMeshNodeIndex(mesh, in b3GetRightChildWrite(in node));
                    stack[count++] = b3GetMeshNodeIndex(mesh, in b3GetLeftChildWrite(in node));
                }
                else
                {
                    int triangleCount = (int)node.data.asLeaf.triangleCount;
                    int triangleOffset = (int)node.triangleOffset;

                    for (int triangle = 0; triangle < triangleCount; ++triangle)
                    {
                        int index = triangleOffset + triangle;
                        b3Array_Push(ref tempTriangles, triangles[index]);
                        b3Array_Push(ref tempMaterialIndices, (byte)materialIndices[index]);
                    }

                    node.triangleOffset = (uint)offset;
                    offset += triangleCount;
                }
            }

            B3_ASSERT(offset == tempTriangles.count);
            B3_ASSERT(tempTriangles.count == mesh.triangleCount);
            B3_ASSERT(tempMaterialIndices.count == mesh.triangleCount);

            // Copy sorted triangle array back to tree
            b3MemCpy<B3MeshTriangle>(triangles, tempTriangles.data, mesh.triangleCount);
            b3MemCpy<byte>(materialIndices, tempMaterialIndices.data, mesh.triangleCount);

            b3Array_Destroy(ref tempTriangles);
            b3Array_Destroy(ref tempMaterialIndices);

            return true;
        }

        public static B3CosSin b3GetQuantizedCosSin(int code)
        {
            B3_ASSERT(-254 <= code && code <= 254);
            int index = b3MinInt(code < 0 ? -code : code, 254);
            B3CosSin cs = s_quantizedCosSin[index];
            if (code < 0)
            {
                cs.sine = -cs.sine;
            }

            return cs;
        }

        public static sbyte b3QuantizeEdgeAngle(float radians)
        {
            float scaled = radians * (B3_EDGE_ANGLE_STEPS / B3_PI);
            int quantized = scaled >= 0.0f ? (int)(scaled + 0.5f) : -(int)(0.5f - scaled);
            return (sbyte)b3ClampInt(quantized, -127, 127);
        }

        public static Vector3 b3FoldOctahedral(float x, float y)
        {
            return new Vector3((1.0f - b3AbsFloat(y)) * (x >= 0.0f ? 1.0f : -1.0f), (1.0f - b3AbsFloat(x)) * (y >= 0.0f ? 1.0f : -1.0f), 0.0f);
        }

        public static Vector3 b3DecodeRingDirection(ushort code)
        {
            float x = (code & 0xFF) * (2.0f / 255.0f) - 1.0f;
            float y = (code >> 8) * (2.0f / 255.0f) - 1.0f;
            float z = 1.0f - b3AbsFloat(x) - b3AbsFloat(y);
            if (z < 0.0f)
            {
                Vector3 folded = b3FoldOctahedral(x, y);
                x = folded.X;
                y = folded.Y;
            }

            return b3Normalize(new Vector3(x, y, z));
        }

        public static void b3PushRingEntry(ref B3RingEncoder encoder, Vector3 direction)
        {
            int index = encoder.count;
            B3_ASSERT(index < encoder.capacity);
            encoder.x[index] = direction.X;
            encoder.y[index] = direction.Y;
            encoder.z[index] = direction.Z;
            encoder.count = index + 1;
        }

        public static void b3EncodeRingEntries(ref B3RingEncoder encoder)
        {
            Span<float> xs = encoder.x;
            Span<float> ys = encoder.y;
            Span<float> zs = encoder.z;
            int count = encoder.count;

            int paddedCount = (count + 3) & ~3;
            B3_ASSERT(paddedCount <= encoder.capacity);
            for (int i = count; i < paddedCount; ++i)
            {
                xs[i] = 0.0f;
                ys[i] = 0.0f;
                zs[i] = 1.0f;
            }

            for (int i = 0; i < count; i += 4)
            {
                Vector128<float> x = b3LoadW4(in xs[i]);
                Vector128<float> y = b3LoadW4(in ys[i]);
                Vector128<float> z = b3LoadW4(in zs[i]);
                Vector128<float> zero = b3ZeroW4();
                Vector128<float> one = b3SplatW4(1.0f);
                Vector128<float> minusOne = b3SplatW4(-1.0f);
                Vector128<float> sum = b3AddW4(b3AddW4(b3AbsW4(x), b3AbsW4(y)), b3AbsW4(z));
                Vector128<float> ox = b3DivW4(x, sum);
                Vector128<float> oy = b3DivW4(y, sum);
                Vector128<float> fx = b3MulW4(b3SubW4(one, b3AbsW4(oy)), b3BlendW4(one, minusOne, b3LessThanW4(ox, zero)));
                Vector128<float> fy = b3MulW4(b3SubW4(one, b3AbsW4(ox)), b3BlendW4(one, minusOne, b3LessThanW4(oy, zero)));
                Vector128<float> below = b3LessThanW4(z, zero);
                ox = b3BlendW4(ox, fx, below);
                oy = b3BlendW4(oy, fy, below);
                Vector128<float> scale = b3SplatW4(127.5f);
                Vector128<float> half = b3SplatW4(0.5f);
                b3StoreW4(ref xs[i], b3AddW4(b3MulW4(scale, b3AddW4(ox, one)), half));
                b3StoreW4(ref ys[i], b3AddW4(b3MulW4(scale, b3AddW4(oy, one)), half));
            }

            for (int i = 0; i < count; ++i)
            {
                int u = b3ClampInt((int)xs[i], 0, 255);
                int v = b3ClampInt((int)ys[i], 0, 255);
                encoder.entries[i].code = (ushort)(u | (v << 8));
            }
        }

        public static bool b3GetMeshNeighborNormal(in B3Mesh mesh, int triangleIndex, int edgeIndex, ref Vector3 normal)
        {
            B3MeshData data = mesh.data;
            B3_ASSERT(0 <= triangleIndex && triangleIndex < data.triangleCount);
            B3_ASSERT(0 <= edgeIndex && edgeIndex < 3);

            ReadOnlySpan<sbyte> edgeAngles = b3GetMeshEdgeAngles(data);
            if (edgeAngles.IsEmpty)
            {
                return false;
            }

            Vector3 scale = mesh.scale;
            if (scale.X * scale.Y * scale.Z < 0.0f)
            {
                // Reflected mesh.
                edgeIndex = 2 - edgeIndex;
            }

            sbyte quantized = edgeAngles[3 * triangleIndex + edgeIndex];
            if (quantized == B3_BOUNDARY_EDGE_ANGLE)
            {
                return false;
            }

            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(data);
            B3MeshTriangle triangle = triangles[triangleIndex];
            Span<int> indices = [triangle.index1, triangle.index2, triangle.index3];

            Vector3 a = vertices[indices[edgeIndex]];
            Vector3 b = vertices[indices[(edgeIndex + 1) % 3]];
            Vector3 c = vertices[indices[(edgeIndex + 2) % 3]];
            Vector3 n = b3Normalize(b3Cross(b3Sub(b, a), b3Sub(c, a)));
            Vector3 outward = b3Cross(b3Normalize(b3Sub(b, a)), n);

            B3CosSin cs = b3GetQuantizedCosSin(2 * quantized);
            Vector3 unscaled = b3Add(b3MulSV(cs.cosine, n), b3MulSV(cs.sine, outward));

            Vector3 absScale = b3Abs(scale);
            if (absScale.Y == absScale.X && absScale.Z == absScale.X)
            {
                // Shortcut for uniform scale. Common case.
                normal = new Vector3(scale.X < 0.0f ? -unscaled.X : unscaled.X, scale.Y < 0.0f ? -unscaled.Y : unscaled.Y, scale.Z < 0.0f ? -unscaled.Z : unscaled.Z);
                return true;
            }

            // Handle non-uniform scale.
            Vector3 invScale = new Vector3(1.0f / scale.X, 1.0f / scale.Y, 1.0f / scale.Z);
            normal = b3Normalize(b3Mul(invScale, unscaled));
            return true;
        }

        public static int b3GetMeshVertexIndex(in B3Mesh mesh, B3MeshTriangle triangle, int vertexIndex)
        {
            Vector3 scale = mesh.scale;
            if (scale.X * scale.Y * scale.Z < 0.0f)
            {
                // Handle reflection.
                vertexIndex = (3 - vertexIndex) % 3;
            }

            Span<int> indices = [triangle.index1, triangle.index2, triangle.index3];
            return indices[vertexIndex];
        }

        public static int b3GetMeshVertexFlag(in B3Mesh mesh, int triangleIndex, int vertexIndex)
        {
            B3MeshData data = mesh.data;
            B3_ASSERT(0 <= triangleIndex && triangleIndex < data.triangleCount);
            B3_ASSERT(0 <= vertexIndex && vertexIndex < 3);

            ReadOnlySpan<byte> vertexFlags = b3GetMeshVertexFlags(data);
            if (vertexFlags.IsEmpty)
            {
                return (int)B3MeshVertexFlags.b3_flatVertex;
            }

            B3MeshTriangle triangle = b3GetMeshTriangles(data)[triangleIndex];
            int index = b3GetMeshVertexIndex(mesh, triangle, vertexIndex);
            return vertexFlags[index];
        }

        /// <summary>
        /// Is the candidate manifold normal in vertex Voronoi region?
        /// </summary>
        public static bool b3IsInMeshVertexRing(in B3Mesh mesh, int triangleIndex, int vertexIndex, Vector3 normal, float tolerance)
        {
            B3MeshData data = mesh.data;
            B3_ASSERT(0 <= triangleIndex && triangleIndex < data.triangleCount);
            B3_ASSERT(0 <= vertexIndex && vertexIndex < 3);

            if (data.ringStarts == null)
            {
                return true;
            }

            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(data);
            B3MeshTriangle triangle = triangles[triangleIndex];
            int vertex = b3GetMeshVertexIndex(mesh, triangle, vertexIndex);

            // Account for the mesh scale, including reflection. The cliff scale is separate
            // to maintain the 90 degree angle that all cliffs use.
            Vector3 scale = mesh.scale;
            Vector3 edgeScale = default;
            Vector3 cliffScale = default;
            Vector3 absScale = b3Abs(scale);
            bool uniform = absScale.Y == absScale.X && absScale.Z == absScale.X;
            if (uniform)
            {
                edgeScale = new Vector3(scale.X < 0.0f ? -1.0f : 1.0f, scale.Y < 0.0f ? -1.0f : 1.0f, scale.Z < 0.0f ? -1.0f : 1.0f);
                cliffScale = edgeScale;
            }
            else
            {
                edgeScale = scale;
                cliffScale = new Vector3(1.0f / scale.X, 1.0f / scale.Y, 1.0f / scale.Z);
            }

            int[] starts = data.ringStarts;
            int entryCount = starts[vertex + 1] - starts[vertex];
            if (entryCount == 0)
            {
                // Flat vertex
                ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(data);
                Vector3 faceNormal = b3MakeNormalFromPoints(vertices[triangle.index1], vertices[triangle.index2], vertices[triangle.index3]);
                faceNormal = b3Normalize(b3Mul(cliffScale, faceNormal));
                float cosAngle = b3Dot(normal, faceNormal);
                return cosAngle > 0.0f && cosAngle * cosAngle >= 1.0f - tolerance * tolerance;
            }

            ReadOnlySpan<ushort> codes = data.ringCodes.AsSpan(starts[vertex], entryCount);
            int edgeCount = entryCount - data.ringCliffCounts[vertex];

            Vector3 edgeNormal = b3Mul(edgeScale, normal);
            Vector3 cliffNormal = b3Mul(cliffScale, normal);

            for (int i = 0; i < entryCount; ++i)
            {
                bool isCliff = i >= edgeCount;
                Vector3 direction = b3DecodeRingDirection(codes[i]);
                float lean = b3Dot(isCliff ? cliffNormal : edgeNormal, direction);

                float limit = tolerance;
                if (uniform == false)
                {
                    limit *= b3Length(b3Mul(isCliff ? cliffScale : edgeScale, direction));
                }

                if (lean > limit)
                {
                    return false;
                }
            }

            return true;
        }

        public static void b3IdentifyEdges(B3MeshData mesh, Span<Vector3> normals)
        {
            Span<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);
            Span<byte> flags = b3GetMeshFlags(mesh);
            Span<sbyte> edgeAngles = b3GetMeshEdgeAngles(mesh);
            B3_ASSERT(!edgeAngles.IsEmpty);

            int triangleCount = mesh.triangleCount;
            int edgeCount = 3 * triangleCount;

            for (int i = 0; i < edgeCount; ++i)
            {
                edgeAngles[i] = B3_BOUNDARY_EDGE_ANGLE;
            }

            Span<B3MeshEdge> edges = b3Alloc<B3MeshEdge>(edgeCount);

            for (int i = 0; i < triangleCount; ++i)
            {
                ref B3MeshTriangle triangle = ref triangles[i];
                int i1 = triangle.index1;
                int i2 = triangle.index2;
                int i3 = triangle.index3;

                edges[3 * i + 0].vertex1 = b3MinInt(i1, i2);
                edges[3 * i + 0].vertex2 = b3MaxInt(i1, i2);
                edges[3 * i + 0].triangle1 = i;
                edges[3 * i + 0].triangle2 = B3_NULL_INDEX;
                edges[3 * i + 0].triangleEdgeIndex1 = 0;
                edges[3 * i + 0].triangleEdgeIndex2 = 0xFF;
                edges[3 * i + 0].triangleCount = 1;

                edges[3 * i + 1].vertex1 = b3MinInt(i2, i3);
                edges[3 * i + 1].vertex2 = b3MaxInt(i2, i3);
                edges[3 * i + 1].triangle1 = i;
                edges[3 * i + 1].triangle2 = B3_NULL_INDEX;
                edges[3 * i + 1].triangleEdgeIndex1 = 1;
                edges[3 * i + 1].triangleEdgeIndex2 = 0xFF;
                edges[3 * i + 1].triangleCount = 1;

                edges[3 * i + 2].vertex1 = b3MinInt(i3, i1);
                edges[3 * i + 2].vertex2 = b3MaxInt(i3, i1);
                edges[3 * i + 2].triangle1 = i;
                edges[3 * i + 2].triangle2 = B3_NULL_INDEX;
                edges[3 * i + 2].triangleEdgeIndex1 = 2;
                edges[3 * i + 2].triangleEdgeIndex2 = 0xFF;
                edges[3 * i + 2].triangleCount = 1;

                Vector3 v1 = vertices[i1];
                Vector3 v2 = vertices[i2];
                Vector3 v3 = vertices[i3];

                Vector3 e1 = b3Sub(v2, v1);
                Vector3 e2 = b3Sub(v3, v1);
                Vector3 n = b3Cross(e1, e2);

                normals[i] = b3Normalize(n);
            }

            // Counting sort for edges. Faster than a hashtable.
            int vertexCount = mesh.vertexCount;
            Span<int> edgeStarts = b3Alloc<int>((vertexCount + 1));
            Span<int> sortedEdges = b3Alloc<int>(edgeCount);
            Span<int> stamps = b3Alloc<int>(vertexCount);
            Span<int> firstEdges = b3Alloc<int>(vertexCount);

            for (int i = 0; i <= vertexCount; ++i)
            {
                edgeStarts[i] = 0;
            }

            for (int i = 0; i < vertexCount; ++i)
            {
                stamps[i] = B3_NULL_INDEX;
            }

            for (int i = 0; i < edgeCount; ++i)
            {
                B3_ASSERT(0 <= edges[i].vertex1 && edges[i].vertex2 < vertexCount);
                edgeStarts[edges[i].vertex1 + 1] += 1;
            }

            for (int i = 0; i < vertexCount; ++i)
            {
                edgeStarts[i + 1] += edgeStarts[i];
            }

            for (int i = 0; i < edgeCount; ++i)
            {
                int vertex1 = edges[i].vertex1;
                sortedEdges[edgeStarts[vertex1]] = i;
                edgeStarts[vertex1] += 1;
            }

            // Find unique edges and assign adjacency
            int begin = 0;
            for (int vertex1 = 0; vertex1 < vertexCount; ++vertex1)
            {
                int end = edgeStarts[vertex1];
                for (int j = begin; j < end; ++j)
                {
                    int i = sortedEdges[j];
                    ref B3MeshEdge edge = ref edges[i];
                    int vertex2 = edge.vertex2;

                    // Establish twin.
                    if (stamps[vertex2] != vertex1)
                    {
                        stamps[vertex2] = vertex1;
                        firstEdges[vertex2] = i;
                        continue;
                    }

                    int otherIndex = firstEdges[vertex2];
                    B3_ASSERT(otherIndex < i);

                    ref B3MeshEdge @base = ref edges[otherIndex];
                    if (@base.triangleCount == 1)
                    {
                        @base.triangle2 = edge.triangle1;
                        @base.triangleEdgeIndex2 = edge.triangleEdgeIndex1;
                    }

                    @base.triangleCount += 1;
                }

                begin = end;
            }

            b3Free(firstEdges);
            b3Free(stamps);
            b3Free(sortedEdges);
            b3Free(edgeStarts);

            int angleCapacity = (edgeCount / 2 + 3) & ~3;
            Span<float> angleYs = b3Alloc<float>(angleCapacity);
            Span<float> angleXs = b3Alloc<float>(angleCapacity);
            Span<float> angleLengthSqs = b3Alloc<float>(angleCapacity);
            Span<int> angleSlots = b3Alloc<int>(2 * angleCapacity);
            int angleCount = 0;

            for (int i = 0; i < edgeCount; ++i)
            {
                ref B3MeshEdge edge = ref edges[i];
                if (edge.triangleCount != 2)
                {
                    continue;
                }

                B3_ASSERT(edge.triangleEdgeIndex1 < 3);
                B3_ASSERT(edge.triangleEdgeIndex2 < 3);

                ref B3MeshTriangle triangle1 = ref triangles[edge.triangle1];
                ref B3MeshTriangle triangle2 = ref triangles[edge.triangle2];
                ref byte flag1 = ref flags[edge.triangle1];
                ref byte flag2 = ref flags[edge.triangle2];

                int j1 = triangle2.index1;
                int j2 = triangle2.index2;
                int j3 = triangle2.index3;

                int opposite = B3_NULL_INDEX;

                switch (edge.triangleEdgeIndex2)
                {
                    case 0:
                        opposite = j3;
                        break;

                    case 1:
                        opposite = j1;
                        break;

                    case 2:
                        opposite = j2;
                        break;

                    default:
                        B3_ASSERT(false);
                        break;
                }

                int i1 = triangle1.index1;
                int i2 = triangle1.index2;
                int i3 = triangle1.index3;

                Vector3 v1 = vertices[i1];
                Vector3 v2 = vertices[i2];
                Vector3 v3 = vertices[i3];
                Vector3 p = vertices[opposite];
                Vector3 n1 = normals[edge.triangle1];
                Vector3 n2 = normals[edge.triangle2];

                // Quantize the angles between neighboring normals.
                Span<int> indices1 = [i1, i2, i3];
                Span<int> indices2 = [j1, j2, j3];
                int k1 = edge.triangleEdgeIndex1;
                int k2 = edge.triangleEdgeIndex2;
                if (indices1[k1] == indices2[(k2 + 1) % 3])
                {
                    Vector3 a = vertices[indices1[k1]];
                    Vector3 b = vertices[indices1[(k1 + 1) % 3]];
                    Vector3 edgeVector = b3Sub(b, a);
                    Vector3 outward = b3Cross(edgeVector, n1);
                    B3_ASSERT(angleCount < angleCapacity);
                    angleYs[angleCount] = b3Dot(n2, outward);
                    angleXs[angleCount] = b3Dot(n2, n1);
                    angleLengthSqs[angleCount] = b3Dot(edgeVector, edgeVector);
                    angleSlots[2 * angleCount + 0] = 3 * edge.triangle1 + k1;
                    angleSlots[2 * angleCount + 1] = 3 * edge.triangle2 + k2;
                    angleCount += 1;
                }

                float cos5Deg = 0.9962f;
                float signedVolume = b3SignedVolume(v1, v2, v3, p);
                float cosAngle = b3Dot(n1, n2);
                if (signedVolume > 0.0f || cosAngle > cos5Deg)
                {
                    Span<int> edgeFlags = [(int)B3MeshEdgeFlags.b3_concaveEdge1, (int)B3MeshEdgeFlags.b3_concaveEdge2, (int)B3MeshEdgeFlags.b3_concaveEdge3];
                    flag1 = (byte)(flag1 | edgeFlags[edge.triangleEdgeIndex1]);
                    flag2 = (byte)(flag2 | edgeFlags[edge.triangleEdgeIndex2]);
                }

                if (signedVolume < 0.0f || cosAngle > cos5Deg)
                {
                    Span<int> edgeFlags = [(int)B3MeshEdgeFlags.b3_inverseConcaveEdge1, (int)B3MeshEdgeFlags.b3_inverseConcaveEdge2, (int)B3MeshEdgeFlags.b3_inverseConcaveEdge3];
                    flag1 = (byte)(flag1 | edgeFlags[edge.triangleEdgeIndex1]);
                    flag2 = (byte)(flag2 | edgeFlags[edge.triangleEdgeIndex2]);
                }
            }

            int paddedAngleCount = (angleCount + 3) & ~3;
            B3_ASSERT(paddedAngleCount <= angleCapacity);
            for (int i = angleCount; i < paddedAngleCount; ++i)
            {
                angleYs[i] = 0.0f;
                angleXs[i] = 0.0f;
                angleLengthSqs[i] = 0.0f;
            }

            for (int i = 0; i < angleCount; i += 4)
            {
                Vector128<float> x = b3MulW4(b3LoadW4(in angleXs[i]), b3SqrtW4(b3LoadW4(in angleLengthSqs[i])));
                Vector128<float> angle = b3Atan2W4(b3LoadW4(in angleYs[i]), x);
                b3StoreW4(ref angleYs[i], angle);
            }

            for (int i = 0; i < angleCount; ++i)
            {
                sbyte quantized = b3QuantizeEdgeAngle(angleYs[i]);
                edgeAngles[angleSlots[2 * i + 0]] = quantized;
                edgeAngles[angleSlots[2 * i + 1]] = quantized;
            }

            b3Free(angleSlots);
            b3Free(angleLengthSqs);
            b3Free(angleXs);
            b3Free(angleYs);

            Span<byte> vertexFlags = b3GetMeshVertexFlags(mesh);
            B3_ASSERT(!vertexFlags.IsEmpty);

            for (int i = 0; i < mesh.vertexCount; ++i)
            {
                vertexFlags[i] = (byte)B3MeshVertexFlags.b3_flatVertex;
            }

            // Vertex flags for ghost collision handling.
            for (int i = 0; i < triangleCount; ++i)
            {
                Span<int> indices = [triangles[i].index1, triangles[i].index2, triangles[i].index3];
                for (int k = 0; k < 3; ++k)
                {
                    sbyte angle = edgeAngles[3 * i + k];
                    int a = indices[k];
                    int b = indices[k < 2 ? k + 1 : 0];

                    // Edge not flat?
                    if (angle != 0)
                    {
                        vertexFlags[a] = (byte)(vertexFlags[a] & ~(int)B3MeshVertexFlags.b3_flatVertex);
                        vertexFlags[b] = (byte)(vertexFlags[b] & ~(int)B3MeshVertexFlags.b3_flatVertex);
                    }

                    // Edge concave?
                    if (angle < 0 && angle != B3_BOUNDARY_EDGE_ANGLE)
                    {
                        vertexFlags[a] = (byte)(vertexFlags[a] | (int)B3MeshVertexFlags.b3_concaveVertex);
                        vertexFlags[b] = (byte)(vertexFlags[b] | (int)B3MeshVertexFlags.b3_concaveVertex);
                    }
                }
            }

            b3Free(edges);
        }

        /// <summary>
        /// Push the ring entry directions of a vertex to the encoder. Returns the cliff count.
        /// </summary>
        public static int b3BuildVertexRing(B3MeshData mesh, ReadOnlySpan<Vector3> normals, ReadOnlySpan<int> fan, int fanCount,
            int vertex, Span<int> stamps, ref B3RingEncoder encoder)
        {
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);
            ReadOnlySpan<sbyte> edgeAngles = b3GetMeshEdgeAngles(mesh);

            for (int i = 0; i < fanCount; ++i)
            {
                B3MeshTriangle triangle = triangles[fan[i]];
                Span<int> indices = [triangle.index1, triangle.index2, triangle.index3];
                int k = indices[0] == vertex ? 0 : (indices[1] == vertex ? 1 : 2);

                // The other vertex indices on this triangle that are not the input vertex index.
                Span<int> others = [indices[k < 2 ? k + 1 : 0], indices[k > 0 ? k - 1 : 2]];

                for (int j = 0; j < 2; ++j)
                {
                    int other = others[j];
                    if (stamps[other] == vertex)
                    {
                        continue;
                    }

                    stamps[other] = vertex;

                    // This encodes every edge. The intersection of all planes perpendicular to the edge axis builds
                    // the Voronoi region. That process can identify edges that don't contribute to the Voronoi region.
                    // That culling could save storage but is skipped for simplicity.
                    b3PushRingEntry(ref encoder, b3Sub(vertices[other], vertices[vertex]));
                }
            }

            int cliffCount = 0;
            for (int i = 0; i < fanCount; ++i)
            {
                int triangleIndex = fan[i];
                B3MeshTriangle triangle = triangles[triangleIndex];
                Span<int> indices = [triangle.index1, triangle.index2, triangle.index3];
                int k = indices[0] == vertex ? 0 : (indices[1] == vertex ? 1 : 2);
                Span<int> edgeIndices = [k, k > 0 ? k - 1 : 2];

                for (int j = 0; j < 2; ++j)
                {
                    if (edgeAngles[3 * triangleIndex + edgeIndices[j]] != B3_BOUNDARY_EDGE_ANGLE)
                    {
                        continue;
                    }

                    // The cliff is a 90 degree drop.
                    b3PushRingEntry(ref encoder, b3Neg(normals[triangleIndex]));
                    cliffCount += 1;
                }
            }

            return cliffCount;
        }

        /// <summary>
        /// Build a neighbor angle ring for each vertex. Used to mitigate ghost collisions with minimal tolerances
        /// and fudge factors.
        /// </summary>
        public static B3MeshData b3AppendVertexRings(B3MeshData mesh, ReadOnlySpan<Vector3> normals)
        {
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            ReadOnlySpan<byte> vertexFlags = b3GetMeshVertexFlags(mesh);
            B3_ASSERT(!vertexFlags.IsEmpty);

            int vertexCount = mesh.vertexCount;
            int triangleCount = mesh.triangleCount;

            // Triangle fan counts per vertex via counting sort and prefix sum.
            Span<int> fanStarts = b3Alloc<int>((vertexCount + 1));

            // Sub-arrays of triangle fans for each vertex.
            Span<int> fans = b3Alloc<int>((3 * triangleCount));

            // Cursors for walking fan sub-arrays.
            Span<int> cursors = b3Alloc<int>(vertexCount);

            // Edge stamps to avoid visiting the same edge twice when
            // iterating triangles.
            Span<int> stamps = b3Alloc<int>(vertexCount);

            // Counting sort
            b3MemZero<int>(fanStarts, (vertexCount + 1));
            for (int i = 0; i < triangleCount; ++i)
            {
                fanStarts[triangles[i].index1 + 1] += 1;
                fanStarts[triangles[i].index2 + 1] += 1;
                fanStarts[triangles[i].index3 + 1] += 1;
            }

            for (int i = 0; i < vertexCount; ++i)
            {
                fanStarts[i + 1] += fanStarts[i];
            }

            b3MemCpy<int>(cursors, fanStarts, vertexCount);
            for (int i = 0; i < triangleCount; ++i)
            {
                fans[cursors[triangles[i].index1]++] = i;
                fans[cursors[triangles[i].index2]++] = i;
                fans[cursors[triangles[i].index3]++] = i;
            }

            for (int i = 0; i < vertexCount; ++i)
            {
                stamps[i] = B3_NULL_INDEX;
            }


            // Upper bound on entries: two edges per fan triangle and two cliffs per boundary edge.
            ReadOnlySpan<sbyte> edgeAngles = b3GetMeshEdgeAngles(mesh);
            int entryBound = 0;
            for (int i = 0; i < vertexCount; ++i)
            {
                if ((vertexFlags[i] & (int)B3MeshVertexFlags.b3_flatVertex) == 0)
                {
                    entryBound += 2 * (fanStarts[i + 1] - fanStarts[i]);
                }
            }

            for (int i = 0; i < 3 * triangleCount; ++i)
            {
                if (edgeAngles[i] == B3_BOUNDARY_EDGE_ANGLE)
                {
                    entryBound += 2;
                }
            }

            B3RingEncoder encoder = default;
            encoder.capacity = (entryBound + 3) & ~3;
            encoder.x = b3Alloc<float>(encoder.capacity);
            encoder.y = b3Alloc<float>(encoder.capacity);
            encoder.z = b3Alloc<float>(encoder.capacity);
            encoder.entries = b3Alloc<B3VertexRingEntry>(encoder.capacity);

            Span<int> entryStarts = b3Alloc<int>((vertexCount + 1));
            Span<int> cliffCounts = b3Alloc<int>(vertexCount);


            for (int i = 0; i < vertexCount; ++i)
            {
                entryStarts[i] = encoder.count;
                cliffCounts[i] = 0;
                if ((vertexFlags[i] & (int)B3MeshVertexFlags.b3_flatVertex) != 0)
                {
                    // Flat vertices don't store ring data.
                    continue;
                }

                ReadOnlySpan<int> fan = fans[fanStarts[i]..];
                int fanCount = fanStarts[i + 1] - fanStarts[i];
                cliffCounts[i] = b3BuildVertexRing(mesh, normals, fan, fanCount, i, stamps, ref encoder);
            }

            entryStarts[vertexCount] = encoder.count;

            b3EncodeRingEntries(ref encoder);

            // Unlike the C code the ring entries are separate arrays, so the mesh does not move.
            mesh.ringStarts = entryStarts.ToArray();
            mesh.ringCliffCounts = new ushort[vertexCount];
            for (int i = 0; i < vertexCount; ++i)
            {
                B3_ASSERT(cliffCounts[i] <= 65535);
                mesh.ringCliffCounts[i] = (ushort)cliffCounts[i];
            }

            mesh.ringCodes = new ushort[encoder.count];
            for (int i = 0; i < encoder.count; ++i)
            {
                mesh.ringCodes[i] = encoder.entries[i].code;
            }

            mesh.byteCount = b3GetMeshByteCount(mesh);

            b3Free(cliffCounts);
            b3Free(entryStarts);
            b3Free(encoder.entries);
            b3Free(encoder.z);
            b3Free(encoder.y);
            b3Free(encoder.x);
            b3Free(stamps);
            b3Free(cursors);
            b3Free(fans);
            b3Free(fanStarts);

            return mesh;
        }

        /// <summary>
        /// Create a grid mesh along the x and z axes.
        /// @param xCount the number of rows in the x direction
        /// @param zCount the number of rows in the z direction
        /// @param cellWidth the width of each cell
        /// @param materialCount the number of materials to generate
        /// @param identifyEdges compute adjacency information
        /// </summary>
        public static B3MeshData b3CreateGridMesh(int xCount, int zCount, float cellWidth, int materialCount, bool identifyEdges)
        {
            B3_ASSERT(0 <= materialCount && materialCount <= 255);

            // Create vertices
            int vertexCount = (xCount + 1) * (zCount + 1);

            B3Array<Vector3> vertices = default;
            b3Array_Resize(ref vertices, vertexCount);
            int index = 0;

            float xWidth = cellWidth * xCount;
            float zWidth = cellWidth * zCount;

            float x = -0.5f * xWidth;
            for (int ix = 0; ix <= xCount; ++ix)
            {
                float z = -0.5f * zWidth;
                for (int iz = 0; iz <= zCount; ++iz)
                {
                    vertices.data[index] = new Vector3(x, 0.0f, z);
                    z += cellWidth;
                    index += 1;
                }
                x += cellWidth;
            }
            B3_ASSERT(index == vertexCount);

            // Triangles
            int triangleCount = 2 * xCount * zCount;

            B3Array<int> indices = default;
            b3Array_Resize(ref indices, (3 * triangleCount));

            B3Array<byte> materialIndices = default;
            b3Array_Resize(ref materialIndices, triangleCount);

            int materialIndex = 0;
            index = 0;
            for (int ix = 0; ix < xCount; ++ix)
            {
                for (int iz = 0; iz < zCount; ++iz)
                {
                    int index1 = iz + (zCount + 1) * ix;
                    int index2 = index1 + 1;
                    int index3 = index2 + (zCount + 1);
                    int index4 = index3 - 1;

                    B3_ASSERT(index1 < vertexCount);
                    B3_ASSERT(index2 < vertexCount);
                    B3_ASSERT(index3 < vertexCount);
                    B3_ASSERT(index4 < vertexCount);

                    indices.data[index + 0] = index1;
                    indices.data[index + 1] = index2;
                    indices.data[index + 2] = index3;

                    indices.data[index + 3] = index3;
                    indices.data[index + 4] = index4;
                    indices.data[index + 5] = index1;

                    if (materialCount > 0)
                    {
                        materialIndices.data[2 * materialIndex + 0] = (byte)(materialIndex % materialCount);
                        materialIndices.data[2 * materialIndex + 1] = (byte)(materialIndex % materialCount);
                    }

                    materialIndex += 1;
                    index += 6;
                }
            }
            B3_ASSERT(index == 3 * triangleCount);

            B3MeshDef def = default;
            def.vertexCount = vertices.count;
            def.vertices = vertices.data;
            def.triangleCount = indices.count / 3;
            def.indices = indices.data;
            def.materialIndices = materialCount > 0 ? materialIndices.data : null;
            def.useMedianSplit = true;
            def.identifyEdges = identifyEdges;

            B3MeshData meshData = b3CreateMesh(def, default, 0);

            b3Array_Destroy(ref indices);
            b3Array_Destroy(ref vertices);
            b3Array_Destroy(ref materialIndices);

            return meshData;
        }

        /// <summary>
        /// Create a wave mesh along the x and z axes.
        /// </summary>
        public static B3MeshData b3CreateWaveMesh(int xCount, int zCount, float cellWidth, float amplitude, float rowFrequency, float columnFrequency)
        {
            // Create vertices
            int vertexCount = (xCount + 1) * (zCount + 1);

            B3Array<Vector3> vertices = default;
            b3Array_Resize(ref vertices, vertexCount);
            int index = 0;

            float xWidth = cellWidth * xCount;
            float zWidth = cellWidth * zCount;

            float omegaZ = 2.0f * B3_PI * rowFrequency * cellWidth;
            float omegaX = 2.0f * B3_PI * columnFrequency * cellWidth;

            float x = -0.5f * xWidth;
            B3CosSin cs = default;
            for (int ix = 0; ix <= xCount; ++ix)
            {
                cs = b3ComputeCosSin(omegaX * ix);
                float rowHeight = cs.sine;

                float z = -0.5f * zWidth;
                for (int iz = 0; iz <= zCount; ++iz)
                {
                    cs = b3ComputeCosSin(omegaZ * iz);
                    float columnHeight = cs.sine;

                    float y = amplitude * rowHeight * columnHeight;
                    vertices.data[index] = new Vector3(x, y, z);
                    z += cellWidth;
                    index += 1;
                }
                x += cellWidth;
            }
            B3_ASSERT(index == vertexCount);

            // Triangles
            int triangleCount = 2 * xCount * zCount;

            B3Array<int> indices = default;
            b3Array_Resize(ref indices, (3 * triangleCount));

            index = 0;
            for (int ix = 0; ix < xCount; ++ix)
            {
                for (int iz = 0; iz < zCount; ++iz)
                {
                    int index1 = iz + (zCount + 1) * ix;
                    int index2 = index1 + 1;
                    int index3 = index2 + (zCount + 1);
                    int index4 = index3 - 1;

                    B3_ASSERT(index1 < vertexCount);
                    B3_ASSERT(index2 < vertexCount);
                    B3_ASSERT(index3 < vertexCount);
                    B3_ASSERT(index4 < vertexCount);

                    indices.data[index + 0] = index1;
                    indices.data[index + 1] = index2;
                    indices.data[index + 2] = index3;

                    indices.data[index + 3] = index3;
                    indices.data[index + 4] = index4;
                    indices.data[index + 5] = index1;

                    index += 6;
                }
            }
            B3_ASSERT(index == 3 * triangleCount);

            B3MeshDef def = default;
            def.vertexCount = vertices.count;
            def.vertices = vertices.data;
            def.triangleCount = indices.count / 3;
            def.indices = indices.data;
            def.useMedianSplit = true;
            def.identifyEdges = true;

            B3MeshData meshData = b3CreateMesh(def, default, 0);

            b3Array_Destroy(ref indices);
            b3Array_Destroy(ref vertices);

            return meshData;
        }

        /// <summary>
        /// Create a torus mesh.
        /// </summary>
        public static B3MeshData b3CreateTorusMesh(int radialResolution, int tubularResolution, float radius, float thickness)
        {
            // Create vertices
            B3Array<Vector3> vertices = default;

            for (int radialIndex = 0; radialIndex < radialResolution; radialIndex++)
            {
                for (int tubularIndex = 0; tubularIndex < tubularResolution; tubularIndex++)
                {
                    float u = (float)tubularIndex / tubularResolution * B3_TWO_PI;
                    float v = (float)radialIndex / radialResolution * B3_TWO_PI;

                    float x = (radius + thickness * b3Cos(v)) * b3Cos(u);
                    float y = (radius + thickness * b3Cos(v)) * b3Sin(u);
                    float z = thickness * b3Sin(v);

                    Vector3 vertex = new Vector3(x, y, z);
                    b3Array_Push(ref vertices, vertex);
                }
            }

            // Triangles
            B3Array<int> indices = default;
            for (int radialIndex1 = 0; radialIndex1 < radialResolution; radialIndex1++)
            {
                int radialIndex2 = (radialIndex1 + 1) % radialResolution;
                for (int tubularIndex1 = 0; tubularIndex1 < tubularResolution; tubularIndex1++)
                {
                    int tubularIndex2 = (tubularIndex1 + 1) % tubularResolution;
                    int index1 = radialIndex1 * tubularResolution + tubularIndex1;
                    int index2 = radialIndex1 * tubularResolution + tubularIndex2;
                    int index3 = radialIndex2 * tubularResolution + tubularIndex2;
                    int index4 = radialIndex2 * tubularResolution + tubularIndex1;

                    b3Array_Push(ref indices, index1);
                    b3Array_Push(ref indices, index2);
                    b3Array_Push(ref indices, index3);

                    b3Array_Push(ref indices, index3);
                    b3Array_Push(ref indices, index4);
                    b3Array_Push(ref indices, index1);
                }
            }

            B3MeshDef def = default;
            def.vertexCount = vertices.count;
            def.vertices = vertices.data;
            def.triangleCount = indices.count / 3;
            def.indices = indices.data;
            def.useMedianSplit = false;
            def.identifyEdges = true;

            B3MeshData meshData = b3CreateMesh(def, default, 0);

            b3Array_Destroy(ref vertices);
            b3Array_Destroy(ref indices);
            return meshData;
        }

        /// <summary>
        /// Create a box mesh.
        /// </summary>
        public static B3MeshData b3CreateBoxMesh(Vector3 center, Vector3 extent, bool identifyEdges)
        {
            float x = extent.X;
            float y = extent.Y;
            float z = extent.Z;
            Vector3[] vertices = [new Vector3(x, y, z), new Vector3(-x, y, z), new Vector3(-x, -y, z), new Vector3(x, -y, z), new Vector3(x, y, -z), new Vector3(-x, y, -z), new Vector3(-x, -y, -z), new Vector3(x, -y, -z)];

            for (int i = 0; i < 8; ++i)
            {
                vertices[i] = b3Add(vertices[i], center);
            }

            int[] indices = [0, 1, 3, 1, 2, 3, 0, 4, 1, 1, 4, 5, 0, 3, 7, 4, 0, 7, 4, 7, 5, 6, 5, 7, 1, 5, 2, 6, 2, 5, 3, 2, 7, 6, 7, 2];

            B3MeshDef def = default;
            def.vertexCount = 8;
            def.vertices = vertices;
            def.triangleCount = 12;
            def.indices = indices;
            def.useMedianSplit = false;
            def.identifyEdges = identifyEdges;

            return b3CreateMesh(def, default, 0);
        }

        /// <summary>
        /// Create a hollow box mesh.
        /// </summary>
        public static B3MeshData b3CreateHollowBoxMesh(Vector3 center, Vector3 extent)
        {
            float x = extent.X;
            float y = extent.Y;
            float z = extent.Z;
            Vector3[] vertices = [new Vector3(x, y, z), new Vector3(-x, y, z), new Vector3(-x, -y, z), new Vector3(x, -y, z), new Vector3(x, y, -z), new Vector3(-x, y, -z), new Vector3(-x, -y, -z), new Vector3(x, -y, -z)];

            for (int i = 0; i < 8; ++i)
            {
                vertices[i] = b3Add(vertices[i], center);
            }

            int[] indices = [3, 1, 0, 3, 2, 1, 1, 4, 0, 5, 4, 1, 7, 3, 0, 7, 0, 4, 5, 7, 4, 7, 5, 6, 2, 5, 1, 5, 2, 6, 7, 2, 3, 2, 7, 6];

            B3MeshDef def = default;
            def.vertexCount = 8;
            def.vertices = vertices;
            def.triangleCount = 12;
            def.indices = indices;
            def.useMedianSplit = false;
            def.identifyEdges = true;

            return b3CreateMesh(def, default, 0);
        }

        /// <summary>
        /// Create a platform mesh. A truncated pyramid.
        /// </summary>
        public static B3MeshData b3CreatePlatformMesh(Vector3 center, float height, float topWidth, float bottomWidth)
        {
            float hb = 0.5f * bottomWidth;
            float ht = 0.5f * topWidth;
            float hy = 0.5f * height;
            Vector3[] vertices = [new Vector3(ht, hy, ht), new Vector3(-ht, hy, ht), new Vector3(-hb, -hy, hb), new Vector3(hb, -hy, hb), new Vector3(ht, hy, -ht), new Vector3(-ht, hy, -ht), new Vector3(-hb, -hy, -hb), new Vector3(hb, -hy, -hb)];

            for (int i = 0; i < 8; ++i)
            {
                vertices[i] = b3Add(vertices[i], center);
            }

            int[] indices = [0, 1, 3, 1, 2, 3, 0, 4, 1, 1, 4, 5, 0, 3, 7, 4, 0, 7, 4, 7, 5, 6, 5, 7, 1, 5, 2, 6, 2, 5, 3, 2, 7, 6, 7, 2];

            B3MeshDef def = default;
            def.vertexCount = 8;
            def.vertices = vertices;
            def.triangleCount = 12;
            def.indices = indices;
            def.useMedianSplit = true;
            def.identifyEdges = true;

            return b3CreateMesh(def, default, 0);
        }

        public static void b3CopyVerticesWithStride(Span<Vector3> dst, ReadOnlySpan<Vector3> src, int count, ulong stride)
        {
            if (stride == (ulong)Unsafe.SizeOf<Vector3>())
            {
                b3MemCpy<Vector3>(dst, src, count);
                return;
            }

            for (int i = 0; i < count; ++i)
            {
                dst[i] = b3GetStridedVertex(src, i, stride);
            }
        }

        /// <summary>
        /// Create a generic mesh.
        /// </summary>
        public static B3MeshData b3CreateMesh(in B3MeshDef def, Span<int> degenerateTriangleIndices, int degenerateCapacity)
        {
            if (def.stride != 0 && (def.stride < (ulong)Unsafe.SizeOf<Vector3>() || B3_MAX_STRIDE < def.stride))
            {
                return null;
            }

            if ((def.stride & 3) != 0)
            {
                return null;
            }

            if (def.vertexCount < 3 || def.vertices == null || def.triangleCount <= 0 || def.indices == null)
            {
                return null;
            }

            int triangleCount = def.triangleCount;
            if (triangleCount == 0)
            {
                return null;
            }

            int vertexCount = def.vertexCount;
            ulong stride = def.stride == 0 ? (ulong)Unsafe.SizeOf<Vector3>() : def.stride;

            B3AABB meshBounds = B3_BOUNDS3_EMPTY;

            // Clone indices and vertices to support welding
            B3Array<int> indices = default;
            b3Array_CreateN(ref indices, (3 * triangleCount));

            B3Array<Vector3> vertices = default;
            b3Array_CreateN(ref vertices, vertexCount);

            if (def.weldVertices && def.weldTolerance > 0.0f)
            {
                b3Array_Resize(ref vertices, vertexCount);
                b3Array_Resize(ref indices, (3 * triangleCount));

                B3WeldData data = new B3WeldData
                {
                    srcVertices = def.vertices,
                    srcIndices = def.indices,
                    dstVertices = vertices.data,
                    dstIndices = indices.data,
                    vertexCount = vertexCount,
                    indexCount = 3 * triangleCount,
                    stride = stride,
                };

                vertices.count = b3WeldVertices(ref data, def.weldTolerance);
                vertexCount = vertices.count;
                B3_ASSERT(vertexCount <= def.vertexCount);
            }
            else
            {
                vertices.count = vertexCount;
                b3CopyVerticesWithStride(vertices.data, def.vertices, vertexCount, stride);
                b3Array_Append(ref indices, def.indices, (3 * triangleCount));
            }

            B3Array<B3Primitive> primitives = default;
            b3Array_CreateN(ref primitives, triangleCount);
            int degenerateCount = 0;
            float minArea = 0.01f * B3_LINEAR_SLOP * B3_LINEAR_SLOP;
            float surfaceArea = 0.0f;
            int materialCount = 1;
            bool clockWise = def.clockWiseWinding;

            for (int index = 0; index < triangleCount; ++index)
            {
                int index1 = indices.data[3 * index + 0];
                int index2 = indices.data[3 * index + 1];
                int index3 = indices.data[3 * index + 2];

                B3_ASSERT(0 <= index1 && index1 < vertexCount);
                B3_ASSERT(0 <= index2 && index2 < vertexCount);
                B3_ASSERT(0 <= index3 && index3 < vertexCount);

                Vector3 vertex1 = vertices.data[index1];
                Vector3 vertex2 = vertices.data[index2];
                Vector3 vertex3 = vertices.data[index3];

                Vector3 normal = b3Cross(b3Sub(vertex2, vertex1), b3Sub(vertex3, vertex1));
                float area = 0.5f * b3Length(normal);

                if (area < minArea)
                {
                    // b3Log( "degenerate: %d %d %d\n", index1, index2, index3 );

                    if (index1 != index2 && index1 != index3 && index2 != index3)
                    {
                        if (!degenerateTriangleIndices.IsEmpty && degenerateCount < degenerateCapacity)
                        {
                            degenerateTriangleIndices[degenerateCount] = index;
                        }

                        degenerateCount += 1;
                    }

                    continue;
                }

                surfaceArea += area;

                B3AABB box = new B3AABB
                {
                    lowerBound = b3Min(vertex1, b3Min(vertex2, vertex3)),
                    upperBound = b3Max(vertex1, b3Max(vertex2, vertex3)),
                };

                Vector3 center = b3AABB_Center(box);

                B3Primitive primitive = new B3Primitive { aabb = box, center = center, triangleIndex = index };
                b3Array_Push(ref primitives, primitive);

                if (def.materialIndices != null)
                {
                    materialCount = b3MaxInt(materialCount, def.materialIndices[index] + 1);
                }

                meshBounds = b3AABB_Union(meshBounds, box);
            }

            // Update triangle count due to degenerates being skipped
            triangleCount = primitives.count;

            if (b3IsSaneAABB(meshBounds) == false)
            {
                b3Array_Destroy(ref primitives);
                b3Array_Destroy(ref indices);
                b3Array_Destroy(ref vertices);
                return null;
            }

            // Build the tree (this reorders the builder triangles)
            B3Array<B3MeshNode> tempNodes = default;
            b3Array_CreateN(ref tempNodes, (2 * triangleCount - 1));

            int treeHeight = 0;
            b3BuildRecursive(ref tempNodes, triangleCount, primitives.data, primitives.data, def.useMedianSplit, ref treeHeight);

            // Allocate the mesh
            B3MeshData mesh = new B3MeshData
            {
                version = B3_MESH_VERSION,
                nodes = new B3MeshNode[tempNodes.count],
                vertices = new Vector3[vertexCount],
                triangles = new B3MeshTriangle[triangleCount],
                materialIndices = new byte[triangleCount],
                flags = new byte[triangleCount],
            };

            if (def.identifyEdges)
            {
                mesh.edgeAngles = new sbyte[3 * triangleCount];
                mesh.vertexFlags = new byte[vertexCount];
            }

            mesh.bounds = meshBounds;
            mesh.surfaceArea = surfaceArea;
            mesh.nodeCount = tempNodes.count;
            mesh.treeHeight = treeHeight;
            mesh.vertexCount = vertexCount;
            mesh.triangleCount = triangleCount;
            mesh.degenerateCount = degenerateCount;
            mesh.materialCount = materialCount;
            mesh.byteCount = b3GetMeshByteCount(mesh);

            B3MeshNode[] nodes = mesh.nodes;
            Span<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            Span<Vector3> meshVertices = b3GetMeshVertices(mesh);
            Span<byte> materialIndices = b3GetMeshMaterialIndices(mesh);
            Span<byte> flags = b3GetMeshFlags(mesh);

            b3MemCpy<B3MeshNode>(nodes, tempNodes.data, tempNodes.count);
            b3MemCpy<Vector3>(meshVertices, vertices.data, vertexCount);

            for (int index = 0; index < triangleCount; ++index)
            {
                B3Primitive primitive = primitives.data[index];

                int i1 = 3 * primitive.triangleIndex + 0;
                int i2 = 3 * primitive.triangleIndex + 1;
                int i3 = 3 * primitive.triangleIndex + 2;
                if (clockWise)
                {
                    (i2, i3) = (i3, i2);
                }

                triangles[index].index1 = indices.data[i1];
                triangles[index].index2 = indices.data[i2];
                triangles[index].index3 = indices.data[i3];
                flags[index] = 0;

                // Copy material indices if they exist. Otherwise the material indices are all zeroes.
                if (def.materialIndices != null)
                {
                    byte materialIndex = def.materialIndices[primitive.triangleIndex];
                    materialIndices[index] = materialIndex;
                }
            }

            // Sort triangle in DFS order. Casts and volume queries will return sorted arrays.
            // This also sorts material indices, but not the materials.
            // This can fail if the BVH height is too large.
            bool success = b3SortMeshTriangles(mesh);
            if (success == false)
            {
                b3Array_Destroy(ref tempNodes);
                b3Array_Destroy(ref primitives);
                b3Array_Destroy(ref indices);
                b3Array_Destroy(ref vertices);
                b3Free(mesh);
                return null;
            }

            if (def.identifyEdges)
            {
                int meshTriangleCount = mesh.triangleCount;
                Span<Vector3> normals = b3Alloc<Vector3>(meshTriangleCount);

                b3IdentifyEdges(mesh, normals);

                mesh = b3AppendVertexRings(mesh, normals);

                b3Free(normals);
            }

            B3_VALIDATE(b3IsNonDegenerate(mesh, minArea));
            B3_VALIDATE(b3IsConsistent(mesh));

            b3Array_Destroy(ref tempNodes);
            b3Array_Destroy(ref primitives);
            b3Array_Destroy(ref indices);
            b3Array_Destroy(ref vertices);

            mesh.hash = 0;
            mesh.hash = b3HashMesh(mesh);

            return mesh;
        }

        /// <summary>
        /// Destroy a mesh.
        /// </summary>
        public static void b3DestroyMesh(B3MeshData mesh)
        {
            b3Free(mesh);
        }

        /// <summary>
        /// Overlap shape versus mesh
        /// </summary>
        public static bool b3OverlapMesh(in B3Mesh shape, B3Transform shapeTransform, in B3ShapeProxy proxy)
        {
            B3_ASSERT(proxy.count > 0);
            B3SimplexCache cache = default;

            B3FixedArray128<Vector3> buffer = default;
            B3ShapeProxy localProxy = b3MakeLocalProxy(proxy, shapeTransform, buffer);
            B3AABB aabb = b3ComputeProxyAABB(localProxy);

            Vector3 meshScale = shape.scale;

            // Scale may have reflection so min/max may become invalid when unscaled
            Vector128<float> scale = b3LoadV(in meshScale.X);
            Vector128<float> invScale = b3DivV(b3_oneV, scale);
            Vector128<float> temp1 = b3MulV(invScale, b3LoadV(in aabb.lowerBound.X));
            Vector128<float> temp2 = b3MulV(invScale, b3LoadV(in aabb.upperBound.X));
            Vector128<float> invScaledBoundsMin = b3MinV(temp1, temp2);
            Vector128<float> invScaledBoundsMax = b3MaxV(temp1, temp2);
            Vector128<float> invScaledBoundsCenter = b3MulV(b3_halfV, b3AddV(invScaledBoundsMin, invScaledBoundsMax));
            Vector128<float> invScaledBoundsExtent = b3SubV(invScaledBoundsMax, invScaledBoundsCenter);

            B3DistanceInput input = default;
            input.proxyB = localProxy;
            input.transform = b3Transform_identity;
            input.useRadii = true;

            int count = 0;
            Span<int> stack = stackalloc int[256];
            ref readonly B3MeshNode node = ref b3GetRoot(shape.data);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(shape.data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(shape.data);

            while (true)
            {
                // Test node overlap in unscaled space
                Vector128<float> nodeMin = b3LoadV(in node.lowerBound.X);
                Vector128<float> nodeMax = b3LoadV(in node.upperBound.X);
                if (b3TestBoundsOverlap(nodeMin, nodeMax, invScaledBoundsMin, invScaledBoundsMax))
                {
                    if (b3IsLeaf(in node))
                    {
                        int triangleCount = (int)node.data.asLeaf.triangleCount;
                        int triangleOffset = (int)node.triangleOffset;

                        for (int index = 0; index < triangleCount; ++index)
                        {
                            int triangleIndex = triangleOffset + index;
                            B3MeshTriangle triangle = triangles[triangleIndex];

                            Vector3 vertex1 = vertices[triangle.index1];
                            Vector3 vertex2 = vertices[triangle.index2];
                            Vector3 vertex3 = vertices[triangle.index3];
                            Vector128<float> v1 = b3LoadV(in vertex1.X);
                            Vector128<float> v2 = b3LoadV(in vertex2.X);
                            Vector128<float> v3 = b3LoadV(in vertex3.X);

                            // Bounding box overlap test in unscaled space
                            if (b3TestBoundsTriangleOverlap(invScaledBoundsCenter, invScaledBoundsExtent, v1, v2, v3))
                            {
                                // Shape-triangle overlap test in scaled space. Winding order doesn't matter.
                                Span<Vector3> triangleVertices = [b3Mul(meshScale, vertex1), b3Mul(meshScale, vertex2), b3Mul(meshScale, vertex3)];
                                input.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);

                                // reset the cache
                                cache.count = 0;

                                // get distance between triangle and query shape
                                B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);

                                float tolerance = 0.1f * B3_LINEAR_SLOP;
                                if (output.distance < tolerance)
                                {
                                    // overlap detected
                                    return true;
                                }
                            }
                        }
                    }
                    else
                    {
                        // Recurse
                        B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                        stack[count++] = b3GetMeshNodeIndex(shape.data, b3GetRightChild(in node));
                        node = ref b3GetLeftChild(in node);

                        continue;
                    }
                }

                if (count == 0)
                {
                    break;
                }
                node = ref b3GetMeshNodes(shape.data)[stack[--count]];
            }

            return false;
        }

        /// <summary>
        /// Compute the bounding box of a transformed mesh. Scale may be non-uniform and have negative components.
        /// </summary>
        public static B3AABB b3ComputeMeshAABB(B3MeshData shape, B3Transform transform, Vector3 scale)
        {
            Vector3 scaledLower = b3Mul(scale, shape.bounds.lowerBound);
            Vector3 scaledUpper = b3Mul(scale, shape.bounds.upperBound);
            B3AABB bounds = new B3AABB { lowerBound = b3Min(scaledLower, scaledUpper), upperBound = b3Max(scaledLower, scaledUpper) };
            return b3AABB_Transform(transform, bounds);
        }

        /// <summary>
        /// Ray cast versus mesh in local space. A thin surface with no interior, so there is no overlap case.
        /// </summary>
        public static B3CastOutput b3RayCastMesh(in B3Mesh mesh, in B3RayCastInput input)
        {
            B3MeshData data = mesh.data;
            Vector3 meshScale = mesh.scale;

            B3CastOutput bestOutput = default;
            bestOutput.fraction = input.maxFraction;
            bestOutput.triangleIndex = B3_NULL_INDEX;

            Vector128<float> lambda = b3SplatV(input.maxFraction);

            Vector128<float> rayStart = b3LoadV(in input.origin.X);
            Vector128<float> rayDelta = b3LoadV(in input.translation.X);

            Vector128<float> scale = b3LoadV(in meshScale.X);
            Vector128<float> invScale = b3DivV(b3_oneV, scale);
            bool ccw = meshScale.X * meshScale.Y * meshScale.Z > 0.0f;

            // Use the inverse scaled ray for traversal of the BVH
            Vector128<float> invScaledRayStart = b3MulV(invScale, rayStart);
            Vector128<float> invScaledRayDelta = b3MulV(invScale, rayDelta);
            Vector128<float> invScaledRayEnd = b3AddV(invScaledRayStart, b3MulV(lambda, invScaledRayDelta));
            Vector128<float> invScaledRayMin = b3MinV(invScaledRayStart, invScaledRayEnd);
            Vector128<float> invScaledRayMax = b3MaxV(invScaledRayStart, invScaledRayEnd);

            int count = 0;
            Span<int> stack = stackalloc int[256];
            ref readonly B3MeshNode node = ref b3GetRoot(data);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(data);
            ReadOnlySpan<byte> materialIndices = b3GetMeshMaterialIndices(data);

            while (true)
            {
                // Test node/ray overlap using SAT
                Vector128<float> nodeMin = b3LoadV(in node.lowerBound.X);
                Vector128<float> nodeMax = b3LoadV(in node.upperBound.X);
                if (b3TestBoundsOverlap(nodeMin, nodeMax, invScaledRayMin, invScaledRayMax) && b3TestBoundsRayOverlap(nodeMin, nodeMax, invScaledRayStart, invScaledRayDelta))
                {
                    // SAT: The node and ray overlap - process leaf node or recurse
                    if (b3IsLeaf(in node))
                    {
                        int triangleCount = (int)node.data.asLeaf.triangleCount;
                        int triangleOffset = (int)node.triangleOffset;

                        for (int index = 0; index < triangleCount; ++index)
                        {
                            int triangleIndex = triangleOffset + index;
                            B3MeshTriangle triangle = triangles[triangleIndex];

                            // Collide ray with triangle in scaled space
                            Vector3 vertex1 = b3Mul(meshScale, vertices[triangle.index1]);
                            Vector3 vertex2 = default;
                            Vector3 vertex3 = default;

                            // The CPU should predict this branch
                            if (ccw)
                            {
                                vertex2 = b3Mul(meshScale, vertices[triangle.index2]);
                                vertex3 = b3Mul(meshScale, vertices[triangle.index3]);
                            }
                            else
                            {
                                vertex2 = b3Mul(meshScale, vertices[triangle.index3]);
                                vertex3 = b3Mul(meshScale, vertices[triangle.index2]);
                            }

                            // Collide ray with triangle in scaled space
                            Vector128<float> v1 = b3LoadV(in vertex1.X);
                            Vector128<float> v2 = b3LoadV(in vertex2.X);
                            Vector128<float> v3 = b3LoadV(in vertex3.X);

                            float alpha = b3IntersectRayTriangle(rayStart, rayDelta, v1, v2, v3);
                            B3_ASSERT(0.0f <= alpha && alpha <= 1.0f);

                            if (alpha < bestOutput.fraction)
                            {
                                Vector3 edge1 = b3Sub(vertex2, vertex1);
                                Vector3 edge2 = b3Sub(vertex3, vertex1);
                                bestOutput.normal = b3Normalize(b3Cross(edge1, edge2));
                                bestOutput.point = b3Add(input.origin, b3MulSV(alpha, input.translation));
                                bestOutput.fraction = alpha;
                                bestOutput.triangleIndex = triangleIndex;
                                bestOutput.materialIndex = materialIndices[triangleIndex];
                                bestOutput.hit = true;

                                // Update ray bounds in unscaled space
                                lambda = b3SplatV(alpha);
                                invScaledRayEnd = b3AddV(invScaledRayStart, b3MulV(lambda, invScaledRayDelta));
                                invScaledRayMin = b3MinV(invScaledRayStart, invScaledRayEnd);
                                invScaledRayMax = b3MaxV(invScaledRayStart, invScaledRayEnd);
                            }
                        }
                    }
                    else
                    {
                        // Determine traversal order (front -> back) and recurse
                        int axis = (int)node.data.asNode.axis;
                        if (b3GetV(invScaledRayDelta, axis) > 0.0f)
                        {
                            B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                            stack[count++] = b3GetMeshNodeIndex(data, b3GetRightChild(in node));
                            node = ref b3GetLeftChild(in node);
                        }
                        else
                        {
                            B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                            stack[count++] = b3GetMeshNodeIndex(data, b3GetLeftChild(in node));
                            node = ref b3GetRightChild(in node);
                        }

                        continue;
                    }
                }

                if (count == 0)
                {
                    break;
                }
                node = ref b3GetMeshNodes(data)[stack[--count]];
            }

            return bestOutput;
        }

        /// <summary>
        /// Shape cast versus a mesh. Initial overlap is treated as a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCastMesh(in B3Mesh mesh, in B3ShapeCastInput input)
        {
            B3MeshData data = mesh.data;
            Vector3 meshScale = mesh.scale;

            B3CastOutput bestOutput = default;
            bestOutput.fraction = input.maxFraction;
            bestOutput.triangleIndex = B3_NULL_INDEX;

            Vector128<float> lambda = b3SplatV(input.maxFraction);

            B3AABB shapeBounds = b3MakeAABB(input.proxy.points, input.proxy.count, input.proxy.radius);
            Vector3 center = b3AABB_Center(shapeBounds);
            Vector3 extents = b3AABB_Extents(shapeBounds);
            Vector128<float> shapeExtent = b3LoadV(in extents.X);

            Vector128<float> rayStart = b3LoadV(in center.X);
            Vector128<float> rayDelta = b3LoadV(in input.translation.X);
            Vector128<float> rayEnd = b3AddV(rayStart, b3MulV(lambda, rayDelta));
            Vector128<float> rayMin = b3MinV(rayStart, rayEnd);
            Vector128<float> rayMax = b3MaxV(rayStart, rayEnd);

            Vector128<float> scale = b3LoadV(in meshScale.X);
            Vector128<float> invScale = b3DivV(b3_oneV, scale);
            Vector128<float> absInvScale = b3AbsV(invScale);
            bool ccw = meshScale.X * meshScale.Y * meshScale.Z > 0.0f;

            // Use the inverse scaled shape cast for traversal of the BVH
            Vector128<float> invScaledRayStart = b3MulV(invScale, rayStart);
            Vector128<float> invScaledRayDelta = b3MulV(invScale, rayDelta);
            Vector128<float> invScaledRayEnd = b3AddV(invScaledRayStart, b3MulV(lambda, invScaledRayDelta));
            Vector128<float> invScaledRayMin = b3MinV(invScaledRayStart, invScaledRayEnd);
            Vector128<float> invScaledRayMax = b3MaxV(invScaledRayStart, invScaledRayEnd);
            Vector128<float> invScaledShapeExtent = b3MulV(absInvScale, shapeExtent);

            int count = 0;
            Span<int> stack = stackalloc int[256];
            ref readonly B3MeshNode node = ref b3GetRoot(data);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(data);
            ReadOnlySpan<byte> materialIndices = b3GetMeshMaterialIndices(data);

            while (true)
            {
                // Test node/ray overlap using SAT in unscaled space
                Vector128<float> nodeMin = b3SubV(b3LoadV(in node.lowerBound.X), invScaledShapeExtent);
                Vector128<float> nodeMax = b3AddV(b3LoadV(in node.upperBound.X), invScaledShapeExtent);

                if (b3TestBoundsOverlap(nodeMin, nodeMax, invScaledRayMin, invScaledRayMax) && b3TestBoundsRayOverlap(nodeMin, nodeMax, invScaledRayStart, invScaledRayDelta))
                {
                    // SAT: The node and ray overlap - process leaf node or recurse
                    if (b3IsLeaf(in node))
                    {
                        int triangleCount = (int)node.data.asLeaf.triangleCount;
                        int triangleOffset = (int)node.triangleOffset;

                        for (int index = 0; index < triangleCount; ++index)
                        {
                            int triangleIndex = triangleOffset + index;
                            B3MeshTriangle triangle = triangles[triangleIndex];

                            // Collide shape with triangle in scaled space
                            Vector3 vertex1 = b3Mul(meshScale, vertices[triangle.index1]);
                            Vector3 vertex2 = default;
                            Vector3 vertex3 = default;

                            // The CPU should predict this branch
                            if (ccw)
                            {
                                vertex2 = b3Mul(meshScale, vertices[triangle.index2]);
                                vertex3 = b3Mul(meshScale, vertices[triangle.index3]);
                            }
                            else
                            {
                                vertex2 = b3Mul(meshScale, vertices[triangle.index3]);
                                vertex3 = b3Mul(meshScale, vertices[triangle.index2]);
                            }

                            Vector128<float> v1 = b3LoadV(in vertex1.X);
                            Vector128<float> v2 = b3LoadV(in vertex2.X);
                            Vector128<float> v3 = b3LoadV(in vertex3.X);

                            Vector128<float> triangleMin = b3SubV(b3MinV(v1, b3MinV(v2, v3)), shapeExtent);
                            Vector128<float> triangleMax = b3AddV(b3MaxV(v1, b3MaxV(v2, v3)), shapeExtent);

                            // Test extended triangle vs ray bounds overlap in scaled space. Skip edge tests.
                            bool overlap = b3TestBoundsOverlap(triangleMin, triangleMax, rayMin, rayMax);
                            if (overlap == false)
                            {
                                continue;
                            }

                            // This test is in scaled space. vertices and center are scaled.
                            float signedVolume = b3SignedVolume(vertex1, vertex2, vertex3, center);
                            if (signedVolume < 0.0f)
                            {
                                // Backside
                                continue;
                            }

                            // Collide shape with triangle in scaled space.
                            Vector3 origin = vertex1;
                            Span<Vector3> triangleVertices = [b3Vec3_zero, b3Sub(vertex2, origin), b3Sub(vertex3, origin)];
                            B3Transform shiftedOrigin = new B3Transform { p = b3Neg(origin), q = b3Quat_identity };

                            B3ShapeCastPairInput pairInput = default;
                            pairInput.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);
                            pairInput.proxyB = input.proxy;
                            pairInput.transform = shiftedOrigin;
                            pairInput.maxFraction = bestOutput.fraction;
                            pairInput.translationB = input.translation;
                            pairInput.canEncroach = input.canEncroach;

                            B3CastOutput pairOutput = b3ShapeCast(pairInput);

                            if (pairOutput.hit)
                            {
                                pairOutput.point = b3Add(pairOutput.point, origin);

                                bestOutput = pairOutput;
                                bestOutput.triangleIndex = triangleIndex;
                                bestOutput.materialIndex = materialIndices[triangleIndex];

                                // Update ray bounds in scaled space
                                lambda = b3SplatV(pairOutput.fraction);
                                rayEnd = b3AddV(rayStart, b3MulV(lambda, rayDelta));
                                rayMin = b3MinV(rayStart, rayEnd);
                                rayMax = b3MaxV(rayStart, rayEnd);

                                // Ray bounds in unscaled space
                                invScaledRayEnd = b3AddV(invScaledRayStart, b3MulV(lambda, invScaledRayDelta));
                                invScaledRayMin = b3MinV(invScaledRayStart, invScaledRayEnd);
                                invScaledRayMax = b3MaxV(invScaledRayStart, invScaledRayEnd);
                            }
                        }
                    }
                    else
                    {
                        // Determine traversal order (front -> back) and recurse
                        int axis = (int)node.data.asNode.axis;
                        if (b3GetV(invScaledRayDelta, axis) > 0.0f)
                        {
                            B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                            stack[count++] = b3GetMeshNodeIndex(data, b3GetRightChild(in node));
                            node = ref b3GetLeftChild(in node);
                        }
                        else
                        {
                            B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                            stack[count++] = b3GetMeshNodeIndex(data, b3GetLeftChild(in node));
                            node = ref b3GetRightChild(in node);
                        }

                        continue;
                    }
                }

                if (count == 0)
                {
                    break;
                }
                node = ref b3GetMeshNodes(data)[stack[--count]];
            }

            return bestOutput;
        }

        public static int b3CollideMoverAndMesh(Span<B3PlaneResult> planes, int capacity, in B3Mesh shape, in B3Capsule mover)
        {
            if (capacity == 0)
            {
                return 0;
            }

            B3DistanceInput distanceInput = default;
            distanceInput.proxyB = new B3ShapeProxy(b3GetCapsulePoints(mover), 2, 0.0f);
            distanceInput.transform = b3Transform_identity;
            distanceInput.useRadii = false;

            B3SimplexCache cache = default;
            float radius = mover.radius;
            Vector3 center = b3Lerp(mover.center1, mover.center2, 0.5f);
            Vector128<float> center1 = b3LoadV(in mover.center1.X);
            Vector128<float> center2 = b3LoadV(in mover.center2.X);
            Vector128<float> r = b3SplatV(radius);
            Vector128<float> boundsMin = b3SubV(b3MinV(center1, center2), r);
            Vector128<float> boundsMax = b3AddV(b3MaxV(center1, center2), r);

            // Scale may have reflection so min/max may become invalid when unscaled
            Vector3 meshScale = shape.scale;
            bool ccw = meshScale.X * meshScale.Y * meshScale.Z > 0.0f;
            Vector128<float> scale = b3LoadV(in meshScale.X);
            Vector128<float> invScale = b3DivV(b3_oneV, scale);
            Vector128<float> temp1 = b3MulV(invScale, boundsMin);
            Vector128<float> temp2 = b3MulV(invScale, boundsMax);
            Vector128<float> invScaledBoundsMin = b3MinV(temp1, temp2);
            Vector128<float> invScaledBoundsMax = b3MaxV(temp1, temp2);
            Vector128<float> invScaledBoundsCenter = b3MulV(b3_halfV, b3AddV(invScaledBoundsMin, invScaledBoundsMax));
            Vector128<float> invScaledBoundsExtent = b3SubV(invScaledBoundsMax, invScaledBoundsCenter);

            int count = 0;
            Span<int> stack = stackalloc int[256];
            ref readonly B3MeshNode node = ref b3GetRoot(shape.data);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(shape.data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(shape.data);
            ReadOnlySpan<byte> materialIndices = b3GetMeshMaterialIndices(shape.data);

            int planeCount = 0;
            while (planeCount < capacity)
            {
                // Test node overlap in unscaled space
                Vector128<float> nodeMin = b3LoadV(in node.lowerBound.X);
                Vector128<float> nodeMax = b3LoadV(in node.upperBound.X);
                if (b3TestBoundsOverlap(nodeMin, nodeMax, invScaledBoundsMin, invScaledBoundsMax))
                {
                    if (b3IsLeaf(in node))
                    {
                        int triangleCount = (int)node.data.asLeaf.triangleCount;
                        int triangleOffset = (int)node.triangleOffset;

                        for (int index = 0; index < triangleCount; ++index)
                        {
                            int triangleIndex = triangleOffset + index;
                            B3MeshTriangle triangle = triangles[triangleIndex];

                            Vector3 vertex1 = vertices[triangle.index1];
                            Vector3 vertex2 = vertices[triangle.index2];
                            Vector3 vertex3 = vertices[triangle.index3];

                            if (ccw == false)
                            {
                                (vertex2, vertex3) = (vertex3, vertex2);
                            }

                            Vector128<float> v1 = b3LoadV(in vertex1.X);
                            Vector128<float> v2 = b3LoadV(in vertex2.X);
                            Vector128<float> v3 = b3LoadV(in vertex3.X);

                            // Test triangle bounds overlap in unscaled space
                            if (b3TestBoundsTriangleOverlap(invScaledBoundsCenter, invScaledBoundsExtent, v1, v2, v3))
                            {
                                // Compute shape distance in scaled space.
                                Span<Vector3> triangleVertices = [b3Mul(meshScale, vertex1), b3Mul(meshScale, vertex2), b3Mul(meshScale, vertex3)];

                                // Vertices and center are in scaled space.
                                float signedVolume = b3SignedVolume(triangleVertices[0], triangleVertices[1], triangleVertices[2], center);
                                if (signedVolume < 0.0f)
                                {
                                    // Backside
                                    continue;
                                }

                                distanceInput.proxyA = new B3ShapeProxy(triangleVertices, 3, 0.0f);

                                // reset the cache
                                cache.count = 0;

                                // get distance between triangle and query shape
                                B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);

                                if (distanceOutput.distance == 0.0f)
                                {
                                    // deep overlap
                                }
                                else if (distanceOutput.distance <= mover.radius)
                                {
                                    B3Plane plane = new B3Plane { normal = distanceOutput.normal, offset = mover.radius - distanceOutput.distance };
                                    planes[planeCount] = new B3PlaneResult
                                    {
                                        plane = plane,
                                        point = distanceOutput.pointA,
                                        triangleIndex = triangleIndex,
                                        materialIndex = materialIndices[triangleIndex],
                                    };
                                    planeCount += 1;

                                    if (planeCount == capacity)
                                    {
                                        return planeCount;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        // Recurse
                        B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                        stack[count++] = b3GetMeshNodeIndex(shape.data, b3GetRightChild(in node));
                        node = ref b3GetLeftChild(in node);

                        continue;
                    }
                }

                if (count == 0)
                {
                    break;
                }
                node = ref b3GetMeshNodes(shape.data)[stack[--count]];
            }

            return planeCount;
        }

        /// <summary>
        /// Query a mesh for triangles overlapping a bounding box in local space. May have false positives. Useful for debug
        /// draw.
        /// @param mesh the mesh to query, includes scale
        /// @param bounds the bounding box in local space
        /// @param fcn a user function to collect triangles
        /// @param context the context sent to the user function.
        /// </summary>
        public static void b3QueryMesh(in B3Mesh mesh, B3AABB bounds, b3MeshQueryFcn fcn, object context)
        {
            Vector3 meshScale = mesh.scale;
            bool ccw = meshScale.X * meshScale.Y * meshScale.Z > 0.0f;

            // Scale may have reflection so min/max may become invalid when unscaled
            Vector128<float> scale = b3LoadV(in meshScale.X);
            Vector128<float> invScale = b3DivV(b3_oneV, scale);
            Vector128<float> temp1 = b3MulV(invScale, b3LoadV(in bounds.lowerBound.X));
            Vector128<float> temp2 = b3MulV(invScale, b3LoadV(in bounds.upperBound.X));
            Vector128<float> invScaledBoundsMin = b3MinV(temp1, temp2);
            Vector128<float> invScaledBoundsMax = b3MaxV(temp1, temp2);
            Vector128<float> invScaledBoundsCenter = b3MulV(b3_halfV, b3AddV(invScaledBoundsMin, invScaledBoundsMax));
            Vector128<float> invScaledBoundsExtent = b3SubV(invScaledBoundsMax, invScaledBoundsCenter);

            B3MeshData data = mesh.data;

            int count = 0;
            Span<int> stack = stackalloc int[256];
            ref readonly B3MeshNode node = ref b3GetRoot(data);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(data);

            // Test node overlap in unscaled space
            if (b3TestBoundsOverlap(b3LoadV(in node.lowerBound.X), b3LoadV(in node.upperBound.X), invScaledBoundsMin, invScaledBoundsMax) == false)
            {
                return;
            }

            while (true)
            {
                if (b3IsLeaf(in node))
                {
                    int triangleCount = (int)node.data.asLeaf.triangleCount;
                    int triangleOffset = (int)node.triangleOffset;

                    for (int index = 0; index < triangleCount; ++index)
                    {
                        int triangleIndex = triangleOffset + index;
                        B3MeshTriangle triangle = triangles[triangleIndex];

                        Vector3 vertex1 = vertices[triangle.index1];
                        Vector3 vertex2 = vertices[triangle.index2];
                        Vector3 vertex3 = vertices[triangle.index3];
                        Vector128<float> v1 = b3LoadV(in vertex1.X);
                        Vector128<float> v2 = b3LoadV(in vertex2.X);
                        Vector128<float> v3 = b3LoadV(in vertex3.X);

                        // Perform triangle overlap test in unscaled space.
                        // todo it is possible that some margins are getting scaled
                        if (b3TestBoundsTriangleOverlap(invScaledBoundsCenter, invScaledBoundsExtent, v1, v2, v3))
                        {
                            Vector3 a = b3Mul(meshScale, vertex1);
                            Vector3 b = default;
                            Vector3 c = default;
                            if (ccw)
                            {
                                b = b3Mul(meshScale, vertex2);
                                c = b3Mul(meshScale, vertex3);
                            }
                            else
                            {
                                b = b3Mul(meshScale, vertex3);
                                c = b3Mul(meshScale, vertex2);
                            }

                            bool result = fcn(a, b, c, triangleIndex, context);
                            if (result == false)
                            {
                                return;
                            }
                        }
                    }
                }
                else
                {
                    ref readonly B3MeshNode leftChild = ref b3GetLeftChild(in node);
                    ref readonly B3MeshNode rightChild = ref b3GetRightChild(in node);

                    bool overlapLeft = b3TestBoundsOverlap(b3LoadV(in leftChild.lowerBound.X), b3LoadV(in leftChild.upperBound.X), invScaledBoundsMin, invScaledBoundsMax);
                    bool overlapRight = b3TestBoundsOverlap(b3LoadV(in rightChild.lowerBound.X), b3LoadV(in rightChild.upperBound.X), invScaledBoundsMin, invScaledBoundsMax);

                    if (overlapLeft)
                    {
                        if (overlapRight)
                        {
                            B3_ASSERT(count <= B3_MESH_STACK_SIZE - 1);
                            stack[count++] = b3GetMeshNodeIndex(data, rightChild);
                        }

                        node = ref leftChild;
                        continue;
                    }

                    if (overlapRight)
                    {
                        node = ref rightChild;
                        continue;
                    }
                }

                if (count == 0)
                {
                    break;
                }
                node = ref b3GetMeshNodes(data)[stack[--count]];
            }
        }

        /// <summary>
        /// The approximate memory used by the mesh
        /// </summary>
        private static int b3GetMeshByteCount(B3MeshData mesh)
        {
            int byteCount = 120 + 32 * mesh.nodes.Length + 12 * mesh.vertices.Length + 14 * mesh.triangles.Length;
            byteCount += mesh.edgeAngles != null ? mesh.edgeAngles.Length : 0;
            byteCount += mesh.vertexFlags != null ? mesh.vertexFlags.Length : 0;
            byteCount += mesh.ringStarts != null ? 4 * mesh.ringStarts.Length : 0;
            byteCount += mesh.ringCliffCounts != null ? 2 * mesh.ringCliffCounts.Length : 0;
            byteCount += mesh.ringCodes != null ? 2 * mesh.ringCodes.Length : 0;
            return byteCount;
        }

        /// <summary>
        /// The type bits of a mesh leaf. The dynamic tree has another constant with this name.
        /// </summary>
        private const uint B3_LEAF_NODE = 3;
    }
}
