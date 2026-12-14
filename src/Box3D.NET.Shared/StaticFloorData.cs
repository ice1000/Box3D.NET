// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public class StaticFloorData
    {
        public int spheresDropped;

        public void CopyFrom(StaticFloorData other)
        {
            spheresDropped = other.spheresDropped;
        }

        public StaticFloorData Clone()
        {
            StaticFloorData r = new StaticFloorData();
            r.CopyFrom(this);
            return r;
        }
    }
}
