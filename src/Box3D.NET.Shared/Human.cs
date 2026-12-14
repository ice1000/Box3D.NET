// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// This must be zero initialized
    /// </summary>
    public class Human
    {
        public B3FixedArray12<Bone> bones;
        public B3FixedArray9<B3JointId> filterJoints;
        public int filterJointCount;
        public float frictionTorque;
        public bool isSpawned;
    }
}
