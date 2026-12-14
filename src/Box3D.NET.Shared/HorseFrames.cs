// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// Joint frames that hold the horse body at the pose the hooves give it
    /// </summary>
    public struct HorseFrames
    {
        public B3Transform legA;
        public B3Transform legB;
        public B3Transform shaftB;
        public B3Transform tugA;
        public B3Transform tugB;
    }
}
