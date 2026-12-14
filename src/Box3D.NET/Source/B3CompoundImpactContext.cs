// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public class B3CompoundImpactContext
    {
        public B3TOIInput toiInput;
        public B3TOIOutput toiOutput;
        public B3Transform compoundTransform;

        /// <summary>
        /// Bounds local to compound
        /// </summary>
        public B3AABB localSweepBoundsB;

        /// <summary>
        /// Centroid of shape in body B local space
        /// </summary>
        public Vector3 localCentroidB;
        public float fallbackRadius;
    }
}
