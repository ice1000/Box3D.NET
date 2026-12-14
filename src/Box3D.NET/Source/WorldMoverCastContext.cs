// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class WorldMoverCastContext
    {
        public B3World world;
        public b3MoverFilterFcn fcn;
        public B3QueryFilter filter;
        public float fraction;
        public B3Pos origin;

        /// <summary>
        /// origin relative input
        /// </summary>
        public B3ShapeCastInput input;
        public object userContext;
    }
}
