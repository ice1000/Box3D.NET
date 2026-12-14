// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public class WavePileData
    {
        public B3BodyId[] bodies = new B3BodyId[100];
        public B3HeightFieldData heightField;
        public int stepCount;
        public int sleepStep;
        public uint hash;
    }
}
