// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public struct GhostSettings
    {
        public GhostScene scene;
        public GhostBody body;
        public int peelPreset;
        public bool mirror;

        /// <summary>
        /// Build the ground from height fields instead of meshes. Each height field is its own shape.
        /// </summary>
        public bool heightField;
        public float cellSize;
        public float speed;

        /// <summary>
        /// Degrees
        /// </summary>
        public float yaw;
        public float friction;
        public bool fixedRotation;
        public bool speculative;
    }
}
