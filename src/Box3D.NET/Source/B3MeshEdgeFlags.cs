// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Triangle mesh edge flags.
    /// </summary>
    public enum B3MeshEdgeFlags
    {
        b3_concaveEdge1 = 0x01,
        b3_concaveEdge2 = 0x02,
        b3_concaveEdge3 = 0x04,
        b3_inverseConcaveEdge1 = 0x10,
        b3_inverseConcaveEdge2 = 0x20,
        b3_inverseConcaveEdge3 = 0x40,
        b3_allConcaveEdges = (int)b3_concaveEdge1 | (int)b3_concaveEdge2 | (int)b3_concaveEdge3,
        b3_flatEdge1 = (int)b3_concaveEdge1 | (int)b3_inverseConcaveEdge1,
        b3_flatEdge2 = (int)b3_concaveEdge2 | (int)b3_inverseConcaveEdge2,
        b3_flatEdge3 = (int)b3_concaveEdge3 | (int)b3_inverseConcaveEdge3,
        b3_allFlatEdges = (int)b3_flatEdge1 | (int)b3_flatEdge2 | (int)b3_flatEdge3,
    }
}
