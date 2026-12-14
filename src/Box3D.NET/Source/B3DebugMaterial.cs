// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// Debug draw material preset. Optionally packed into the unused high byte of a
    /// b3HexColor (or b3SurfaceMaterial::customColor) to drive the renderer's PBR
    /// roughness and metalness. The low 24 bits stay RGB, so a plain 0xRRGGBB color
    /// reads as b3_debugMaterialDefault and keeps the renderer's per-body-type look.
    /// </summary>
    public enum B3DebugMaterial
    {
        b3_debugMaterialDefault = 0,
        b3_debugMaterialMatte,
        b3_debugMaterialSoft,
        b3_debugMaterialDead,
        b3_debugMaterialGlossy,
        b3_debugMaterialMetallic,
    }
}
