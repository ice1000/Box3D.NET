// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public class VillageCast
    {
        public B3Pos origin;
        public B3Pos point;
        public Vector3 normal;
        public float fraction;
        public bool hit;

        public void CopyFrom(VillageCast other)
        {
            origin = other.origin;
            point = other.point;
            normal = other.normal;
            fraction = other.fraction;
            hit = other.hit;
        }

        public VillageCast Clone()
        {
            VillageCast r = new VillageCast();
            r.CopyFrom(this);
            return r;
        }
    }
}
