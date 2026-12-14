// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;

namespace Box3D.NET.Shared
{
    public static class OverflowColor
    {
        public const int OVERFLOW_PILE_RING_COUNT = 5;
        public const int OVERFLOW_PILE_PER_RING = 5;

        public static OverflowColorPileData CreateOverflowColorPile(B3WorldId worldId)
        {
            OverflowColorPileData data = new OverflowColorPileData();
            data.neighborCount = OVERFLOW_PILE_RING_COUNT * OVERFLOW_PILE_PER_RING;

            // Static ground (top surface at y = 0)
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = new Vector3(0.0f, -1.0f, 0.0f);
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                B3BoxHull box = b3MakeBoxHull(20.0f, 1.0f, 20.0f);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                data.groundShapeId = b3CreateHullShape(groundId, shapeDef, box.@base);
            }

            // Tall, heavy hub. Tall so neighbors can ring around it in multiple
            // vertical layers; heavy so it stays roughly still under uneven inward
            // pressure from the ring.
            float hubHalfX = 0.5f;
            float hubHalfY = 2.5f;
            float hubHalfZ = 0.5f;
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;
                bodyDef.position = new Vector3(0.0f, hubHalfY, 0.0f);
                data.hubId = b3CreateBody(worldId, bodyDef);

                B3BoxHull box = b3MakeBoxHull(hubHalfX, hubHalfY, hubHalfZ);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.density = 50.0f;
                b3CreateHullShape(data.hubId, shapeDef, box.@base);
            }

            // Neighbors: vertical rings around the hub, each box slightly overlapping
            // the hub so a contact exists on the very first step.
            float neighborHalf = 0.2f;
            float ringRadius = hubHalfX + neighborHalf - 0.03f;

            B3BoxHull neighborBox = b3MakeBoxHull(neighborHalf, neighborHalf, neighborHalf);
            B3ShapeDef neighborShape = b3DefaultShapeDef();

            float ringSpacing = 0.5f;
            float baseY = neighborHalf + 0.05f;

            for (int ring = 0; ring < OVERFLOW_PILE_RING_COUNT; ++ring)
            {
                float y = baseY + ringSpacing * ring;

                // Offset alternate rings by half a slot so neighbors don't sit
                // directly above each other.
                float thetaOffset = (ring & 1) != 0 ? (B3_PI / OVERFLOW_PILE_PER_RING) : 0.0f;

                for (int slot = 0; slot < OVERFLOW_PILE_PER_RING; ++slot)
                {
                    float theta = thetaOffset + (2.0f * B3_PI * slot) / OVERFLOW_PILE_PER_RING;

                    B3BodyDef bodyDef = b3DefaultBodyDef();
                    bodyDef.type = B3BodyType.b3_dynamicBody;
                    bodyDef.position = new Vector3(ringRadius * MathF.Cos(theta), y, ringRadius * MathF.Sin(theta));
                    B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

                    b3CreateHullShape(bodyId, neighborShape, neighborBox.@base);
                }
            }

            return data;
        }
    }
}
