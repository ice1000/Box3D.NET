// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class StressContext
    {
        public B3WorldId worldId;
        public RandomState random;
        public B3Pos origin;
        public float extent;
        public BodySlot[] slots = new BodySlot[64];
        public B3FixedArray4<B3JointId> joints;
        public int jointCount;
        public B3BoxHull box = new B3BoxHull();
    }
}
