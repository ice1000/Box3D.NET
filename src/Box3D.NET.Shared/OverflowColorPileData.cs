// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using static Box3D.NET.B3Constants;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// One heavy dynamic hub surrounded by enough dynamic neighbors that the hub's
    /// degree in the dyn-dyn contact graph exceeds B3_DYNAMIC_COLOR_COUNT (= 20).
    /// The excess contacts land in the overflow color (B3_GRAPH_COLOR_COUNT - 1),
    /// exercising the b3*_Overflow solver path that no other scene reaches.
    /// </summary>
    public class OverflowColorPileData
    {
        public B3ShapeId groundShapeId;
        public B3BodyId hubId;
        public int neighborCount;
    }
}
