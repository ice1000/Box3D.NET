// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public struct MeshDropSettings
    {
        public MeshDropShape shape;
        public float amplitude;

        /// <summary>
        /// Fine bumps instead of the broad wave. The amplitude should be a few centimeters.
        /// </summary>
        public bool rough;

        /// <summary>
        /// Let the bodies collide with each other. Off isolates mesh collision.
        /// </summary>
        public bool collide;

        /// <summary>
        /// Create only this grid index, or -1 for all. Without body collision a body moves the same alone.
        /// </summary>
        public int soloIndex;
    }
}
