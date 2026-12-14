// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.InteropServices;

namespace Box3D.NET
{
    [StructLayout(LayoutKind.Explicit)]
    public struct B3JointUnion
    {
        [FieldOffset(0)]
        public B3DistanceJoint distanceJoint;
        [FieldOffset(0)]
        public B3MotorJoint motorJoint;
        [FieldOffset(0)]
        public B3MoverJoint moverJoint;
        [FieldOffset(0)]
        public B3MotionLockJoint motionLockJoint;
        [FieldOffset(0)]
        public B3ParallelJoint parallelJoint;
        [FieldOffset(0)]
        public B3PogoJoint pogoJoint;
        [FieldOffset(0)]
        public B3RevoluteJoint revoluteJoint;
        [FieldOffset(0)]
        public B3SphericalJoint sphericalJoint;
        [FieldOffset(0)]
        public B3PrismaticJoint prismaticJoint;
        [FieldOffset(0)]
        public B3TireJoint tireJoint;
        [FieldOffset(0)]
        public B3WeldJoint weldJoint;
        [FieldOffset(0)]
        public B3WheelJoint wheelJoint;
    }
}
