// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public struct Bone
    {
        public B3BodyId bodyId;
        public B3JointId jointId;
        public B3BodyId anchorId;
        public B3JointId anchorJointId;
        public B3Transform localFrameA;
        public B3Transform localFrameB;
        public B3Transform referenceFrame;
        public B3JointType jointType;
        public float swingLimit;
        public Vector2 twistLimit;
        public float jointFriction;
        public int parentIndex;
    }
}
