// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3ParallelJoint
    {
        public float hertz;
        public float dampingRatio;
        public float maxTorque;
        public Vector2 perpImpulse;
        public Vector3 perpAxisX;
        public Vector3 perpAxisY;
        public B3Quat quatA;
        public B3Quat quatB;
        public int indexA;
        public int indexB;
        public B3Softness softness;
    }
}
