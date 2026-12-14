// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public struct B3MotionLockJoint
    {
        public B3Transform frameA;
        public B3Transform frameB;
        public Vector3 separation;
        public Vector3 linearImpulse;
        public Vector2 angularImpulse;
        public Vector3 perpAxisX;
        public Vector3 perpAxisY;
        public int indexA;
        public int indexB;
        public B3FixedArray3<bool> lockLinear;
        public bool lockRotationXY;

        /// <summary>
        /// This indicates the linear block solve would have no off-diagonal elements.
        /// </summary>
        public bool diagonal;
    }
}
