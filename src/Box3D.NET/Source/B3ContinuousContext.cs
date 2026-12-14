// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public class B3ContinuousContext
    {
        public B3World world;
        public B3Slice<B3BodySim> fastBodySim;
        public B3Shape fastShape;
        public Vector3 centroid1;
        public Vector3 centroid2;
        public B3Sweep sweep;

        /// <summary>
        /// World base for re-centering sweeps. Keeps TOI in float precision far from the origin.
        /// </summary>
        public B3Pos @base;
        public float fraction;
        public B3FixedArray8<B3SensorHit> sensorHits;
        public B3FixedArray8<float> sensorFractions;
        public int sensorCount;
        public int distanceIterations;
        public int pushBackIterations;
        public int rootIterations;
    }
}
