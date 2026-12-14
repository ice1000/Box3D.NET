// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public struct MeshDropDepth
    {
        /// <summary>
        /// Wave height factors at the mesh vertices along x and z. A vertex height is their product times
        /// the wave amplitude.
        /// </summary>
        public B3FixedArray641<float> rowHeights;
        public B3FixedArray641<float> columnHeights;
        public int waveCount;
        public float cellWidth;
        public float waveAmplitude;

        /// <summary>
        /// Collision points in the body frame, rounded by the radius
        /// </summary>
        public B3FixedArray16<Vector3> probes;
        public int probeCount;
        public float radius;
        public float boundingRadius;
        public float amplitude;

        /// <summary>
        /// Deepest sink of each body so far, positive when inside the wave
        /// </summary>
        public B3FixedArray256<float> bodyDepths;
        public float maxDepth;
        public int maxIndex;
        public int maxStep;
        public int stepCount;
    }
}
