// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Solver stages
    /// </summary>
    public enum B3SolverStageType
    {
        b3_stagePrepareJoints,
        b3_stagePrepareWideContacts,
        b3_stagePrepareContacts,
        b3_stageIntegrateVelocities,
        b3_stageWarmStart,
        b3_stageSolve,
        b3_stageIntegratePositions,
        b3_stageRelax,
        b3_stageRestitution,
        b3_stageStoreWideImpulses,
        b3_stageStoreImpulses,
    }
}
