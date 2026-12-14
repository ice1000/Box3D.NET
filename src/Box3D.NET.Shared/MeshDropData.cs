// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// Thin fast boxes dropped on a wave mesh. Stresses continuous collision and mesh contact
    /// stability, and doubles as a determinism scenario via the sleep hash.
    /// </summary>
    public class MeshDropData
    {
        public B3MeshData mesh;
        public B3BodyId[] bodies = new B3BodyId[400];
        public int stepCount;
        public int sleepStep;
        public uint hash;
    }
}
