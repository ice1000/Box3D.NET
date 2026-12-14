// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// The base joint class. Joints are used to constraint two bodies together in
    /// various fashions. Some joints also feature limits and motors.
    /// </summary>
    public struct B3JointSim
    {
        public int jointId;
        public int bodyIdA;
        public int bodyIdB;
        public B3JointType type;

        /// <summary>
        /// Joint frames local to body origin
        /// </summary>
        public B3Transform localFrameA;
        public B3Transform localFrameB;
        public float invMassA;
        public float invMassB;
        public B3Matrix3 invIA;
        public B3Matrix3 invIB;
        public float constraintHertz;
        public float constraintDampingRatio;
        public B3Softness constraintSoftness;
        public float forceThreshold;
        public float torqueThreshold;
        public bool fixedRotation;
        public B3JointUnion uj;
    }
}
