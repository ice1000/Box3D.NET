// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public class GhostCollisionsData
    {
        public GhostSettings settings;
        public Vector2[] profile = new Vector2[128];
        public int profileCount;

        /// <summary>
        /// The ground spans x in [-halfLength, halfLength] and z in [-halfWidth, halfWidth]
        /// </summary>
        public float halfLength;
        public float halfWidth;
        public B3FixedArray2<B3MeshData> meshes;
        public int meshCount;

        /// <summary>
        /// A height field shape has no local transform, so each one gets its own static body
        /// </summary>
        public B3FixedArray2<B3HeightFieldData> heightFields;
        public B3FixedArray2<B3BodyId> heightBodyIds;
        public int heightFieldCount;
        public B3HullData cylinder;
        public B3HullData peelCylinder;
        public B3BodyId groundId;
        public B3BodyId bodyId;
        public B3ShapeId shapeId;

        /// <summary>
        /// Body bounds at the start of the step, where the contacts were computed. A fast body can cross a fold
        /// within a step, so the bounds after the step can miss the face a contact came from.
        /// </summary>
        public B3AABB contactBounds;

        /// <summary>
        /// Steps in the current run
        /// </summary>
        public int runSteps;

        /// <summary>
        /// Completed runs, each ending when the body reaches the end or falls off
        /// </summary>
        public int runCount;
        public int runGhostCount;
        public int ghostCount;
    }
}
