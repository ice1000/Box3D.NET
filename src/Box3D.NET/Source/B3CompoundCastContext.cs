// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3CompoundCastContext
    {
        public B3CompoundData compound;
        public B3CastOutput[] output;

        /// <summary>
        /// origin of the shape cast, the box cast callback only carries the advancing fraction
        /// </summary>
        public B3ShapeCastInput[] shapeInput;
    }
}
