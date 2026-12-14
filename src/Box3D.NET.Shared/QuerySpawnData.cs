// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public class QuerySpawnData
    {
        public B3BodyId[] bodies = new B3BodyId[50];
        public int spawnCount;
        public int queryHitCount;
        public uint queryHash;
        public int stepCount;
        public int sleepStep;
        public uint hash;

        /// <summary>
        /// Last query cycle, recorded for visualization
        /// </summary>
        public B3Pos rayOrigin;
        public Vector3 rayTranslation;
        public B3Pos rayPoint;
        public Vector3 rayNormal;
        public bool rayDidHit;
        public B3AABB overlapBounds;
        public int overlapCount;
        public float castFraction;
        public B3Pos lastSpawnPosition;
    }
}
