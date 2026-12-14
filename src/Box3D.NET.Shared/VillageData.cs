// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System;
using static Box3D.NET.B3Buffers;

namespace Box3D.NET.Shared
{
    public class VillageData
    {
        public B3CompoundData compound;
        public B3Quat rotation;
        public float halfSpan;
        public Vector3 castTranslation;
        public int castCount;
        public VillageCast[] casts = b3Alloc<VillageCast>(41);

        public void CopyFrom(VillageData other)
        {
            compound = other.compound;
            rotation = other.rotation;
            halfSpan = other.halfSpan;
            castTranslation = other.castTranslation;
            castCount = other.castCount;
            Array.Copy(other.casts, casts, casts.Length);
        }

        public VillageData Clone()
        {
            VillageData r = new VillageData();
            r.CopyFrom(this);
            return r;
        }
    }
}
