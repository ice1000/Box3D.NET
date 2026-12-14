// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Numerics;

namespace Box3D.NET
{
    public delegate void b3DrawShapeFcn(object userShape, B3WorldTransform transform, B3HexColor color, object context);

    public delegate void b3DrawSegmentFcn(B3Pos p1, B3Pos p2, B3HexColor color, object context);

    public delegate void b3DrawTransformFcn(B3WorldTransform transform, object context);

    public delegate void b3DrawPointFcn(B3Pos p, float size, B3HexColor color, object context);

    public delegate void b3DrawSphereFcn(B3Pos p, float radius, B3HexColor color, float alpha, object context);

    public delegate void b3DrawCapsuleFcn(B3Pos p1, B3Pos p2, float radius, B3HexColor color, float alpha, object context);

    public delegate void b3DrawBoundsFcn(B3AABB aabb, B3HexColor color, object context);

    public delegate void b3DrawBoxFcn(Vector3 extents, B3WorldTransform transform, B3HexColor color, object context);

    public delegate void b3DrawStringFcn(B3Pos p, string s, B3HexColor color, object context);
}
