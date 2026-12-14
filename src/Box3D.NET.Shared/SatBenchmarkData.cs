// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public class SatBenchmarkData
    {
        public B3HullData hullA;
        public B3HullData hullB;
        public float innerRadiusA;
        public float innerRadiusB;

        /// <summary>
        /// Hull A sits at the origin so these are the poses of B in the frame of A
        /// </summary>
        public B3Transform[] transforms = new B3Transform[1000];

        /// <summary>
        /// Converged GJK caches for a warm started distance query
        /// </summary>
        public B3SimplexCache[] caches = new B3SimplexCache[1000];
        public float targetDistance;
        public float maxPlacementError;
    }
}
