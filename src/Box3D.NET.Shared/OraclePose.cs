// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    public class OraclePose
    {
        public B3BoxHull box = new B3BoxHull();
        public B3Transform transform;
        public OracleReference reference = new OracleReference();

        /// <summary>
        /// Collided without and with ghost handling
        /// </summary>
        public OracleResult raw;
        public OracleResult handled;
    }
}
