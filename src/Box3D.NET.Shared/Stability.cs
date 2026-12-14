// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.MeshDrop;
using static Box3D.NET.Shared.Utils;

namespace Box3D.NET.Shared
{
    public static class Stability
    {
        public static MeshDropData CreateMeshDrop(B3WorldId worldId, B3Pos origin)
        {
            MeshDropData data = new MeshDropData();
            {
                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.position = origin;
                B3BodyId groundId = b3CreateBody(worldId, bodyDef);

                int gridCount = 40;
                float cellWidth = 1.0f;
                float rowHz = 0.1f;
                float columnHz = 0.2f;
                float groundAmplitude = 0.5f;

                data.mesh = b3CreateWaveMesh(gridCount, gridCount, cellWidth, groundAmplitude, rowHz, columnHz);
                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.filter.categoryBits = 1;
                b3CreateMeshShape(groundId, shapeDef, data.mesh, b3Vec3_one);
            }

            {
                B3BoxHull box = b3MakeBoxHull(0.02f, 0.2f, 0.04f);

                B3BodyDef bodyDef = b3DefaultBodyDef();
                bodyDef.type = B3BodyType.b3_dynamicBody;

                B3ShapeDef shapeDef = b3DefaultShapeDef();
                shapeDef.baseMaterial.rollingResistance = 0.1f;

                // Don't allow shapes to collide with each other.
                shapeDef.filter.categoryBits = 2;
                shapeDef.filter.maskBits = 1;

                g_randomSeed = 3963634789;

                int gridCount = MESH_DROP_GRID_COUNT;

                for (int i = 0; i < gridCount; ++i)
                {
                    for (int j = 0; j < gridCount; ++j)
                    {
                        Vector3 linearVelocity = RandomVec3Uniform(-1.0f, 1.0f);
                        Vector3 angularVelocity = RandomVec3Uniform(-5.0f, 5.0f);

                        bodyDef.position = b3OffsetPos(origin, new Vector3(0.5f * (i - 0.5f * gridCount), 5.0f, 0.5f * (j - 0.5f * gridCount)));
                        bodyDef.linearVelocity = linearVelocity;
                        bodyDef.angularVelocity = angularVelocity;
                        B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
                        data.bodies[i * gridCount + j] = bodyId;

                        b3CreateHullShape(bodyId, shapeDef, box.@base);
                    }
                }
            }

            return data;
        }

        public static bool UpdateMeshDrop(B3WorldId worldId, MeshDropData data)
        {
            if (data.hash == 0)
            {
                if (b3World_GetAwakeBodyCount(worldId) == 0)
                {
                    data.hash = B3_HASH_INIT;
                    int bodyCount = MESH_DROP_GRID_COUNT * MESH_DROP_GRID_COUNT;
                    for (int i = 0; i < bodyCount; ++i)
                    {
                        B3WorldTransform xf = b3Body_GetTransform(data.bodies[i]);
                        data.hash = b3HashValue(data.hash, in xf);
                    }

                    data.sleepStep = data.stepCount;
                }
            }

            data.stepCount += 1;

            return data.hash != 0;
        }

        public static void DestroyMeshDrop(MeshDropData data)
        {
            b3DestroyMesh(data.mesh);
        }

        private const int MESH_DROP_GRID_COUNT = 20;
    }
}
