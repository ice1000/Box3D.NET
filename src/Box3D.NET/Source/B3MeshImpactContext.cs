// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public class B3MeshImpactContext
    {
        public B3TOIInput toiInput;
        public B3TOIOutput toiOutput;

        /// <summary>
        /// Centroid of shape in body B local space
        /// </summary>
        public Vector3 localCentroidB;

        /// <summary>
        /// Centroid of shape at beginning and end of sweep in mesh local space. Used for early out.
        /// </summary>
        public Vector3 meshLocalCentroidB1;

        /// <summary>
        /// Centroid of shape at beginning and end of sweep in mesh local space. Used for early out.
        /// </summary>
        public Vector3 meshLocalCentroidB2;
        public float fallbackRadius;
        public bool isSensor;
    }
}
