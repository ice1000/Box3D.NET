// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Joint type enumeration. This is useful because all joint types use b3JointId and sometimes you
    /// want to get the type of a joint.
    /// @ingroup joint
    /// </summary>
    public enum B3JointType
    {
        b3_parallelJoint,
        b3_distanceJoint,
        b3_filterJoint,
        b3_motorJoint,
        b3_prismaticJoint,
        b3_revoluteJoint,
        b3_sphericalJoint,
        b3_weldJoint,
        b3_wheelJoint,
        b3_moverJoint,
        b3_pogoJoint,
        b3_motionLockJoint,
        b3_tireJoint,
    }
}
