// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public struct WagonInput
    {
        public WagonGait gait;

        /// <summary>
        /// Target front gear angle, radians, positive turns left
        /// </summary>
        public float steer;
        public bool brake;
    }
}
