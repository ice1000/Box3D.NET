// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Profiling data. Times are in milliseconds.
    /// @ingroup world
    /// </summary>
    public struct B3Profile
    {
        /// <summary>
        ///
        /// </summary>
        public float step;

        /// <summary>
        ///
        /// </summary>
        public float pairs;

        /// <summary>
        ///
        /// </summary>
        public float collide;

        /// <summary>
        ///
        /// </summary>
        public float solve;

        /// <summary>
        ///
        /// </summary>
        public float solverSetup;

        /// <summary>
        ///
        /// </summary>
        public float constraints;

        /// <summary>
        ///
        /// </summary>
        public float prepareConstraints;

        /// <summary>
        ///
        /// </summary>
        public float integrateVelocities;

        /// <summary>
        ///
        /// </summary>
        public float warmStart;

        /// <summary>
        ///
        /// </summary>
        public float solveImpulses;

        /// <summary>
        ///
        /// </summary>
        public float integratePositions;

        /// <summary>
        ///
        /// </summary>
        public float relaxImpulses;

        /// <summary>
        ///
        /// </summary>
        public float restitution;

        /// <summary>
        ///
        /// </summary>
        public float storeImpulses;

        /// <summary>
        ///
        /// </summary>
        public float splitIslands;

        /// <summary>
        ///
        /// </summary>
        public float transforms;

        /// <summary>
        ///
        /// </summary>
        public float sensorHits;

        /// <summary>
        ///
        /// </summary>
        public float jointEvents;

        /// <summary>
        ///
        /// </summary>
        public float hitEvents;

        /// <summary>
        ///
        /// </summary>
        public float refit;

        /// <summary>
        ///
        /// </summary>
        public float bullets;

        /// <summary>
        ///
        /// </summary>
        public float sleepIslands;

        /// <summary>
        ///
        /// </summary>
        public float sensors;
    }
}
