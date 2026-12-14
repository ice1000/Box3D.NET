// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Maps;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET.Test
{
    public class HashTest
    {
        /// <summary>
        /// Voxel colliders sit on a regular grid, so their coordinate floats vary only in high bits. The
        /// hull database takes its home bucket from the low bits of the hash, so a mixer that cannot carry
        /// high bits downward funnels every hull into one bucket. The digests stay distinct throughout,
        /// which is exactly why the collision tests above cannot see it. From issue 120.
        /// </summary>
        [Test]
        public static void HashVoxelDispersion()
        {
            const int hullCount = 3000;
            const int lowBits = 13;
            const int lowCount = 8192;

            Span<bool> seen = b3Alloc<bool>(lowCount);
            b3MemZero<bool>(seen, lowCount);

            int distinctLow = 0;
            for (int i = 0; i < hullCount; ++i)
            {
                float cell = 0.25f;
                Vector3 offset = new Vector3((i % 15) * cell, ((i / 15) % 20) * cell, (i / 300) * cell);

                B3BoxHull hull = b3MakeOffsetBoxHull(0.5f * cell, 0.5f * cell, 0.5f * cell, offset);

                int low = (int)(hull.@base.hash & (ulong)(lowCount - 1));
                if (seen[low] == false)
                {
                    seen[low] = true;
                    distinctLow += 1;
                }
            }

            b3Free(seen);

            // Filling 8192 slots with 3000 draws tops out near 2500. The 32 bit hash this replaced reached 1.
            Assert.That(distinctLow > hullCount / 2);
        }

        /// <summary>
        /// The consequence of the above, measured where it hurt. These hulls drove the world hull database
        /// to two million buckets and a hundred and fifty milliseconds, since every insert walked one chain.
        /// </summary>
        [Test]
        public static void HashVoxelHullDatabase()
        {
            const int hullCount = 3000;

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();

            B3World world = b3GetWorldFromId(worldId);
            B3HullMap map = (B3HullMap)world.hullDatabase;

            bool created = true;
            for (int i = 0; i < hullCount; ++i)
            {
                float cell = 0.25f;
                Vector3 offset = new Vector3((i % 15) * cell, ((i / 15) % 20) * cell, (i / 300) * cell);

                B3BoxHull hull = b3MakeOffsetBoxHull(0.5f * cell, 0.5f * cell, 0.5f * cell, offset);
                B3ShapeId shapeId = b3CreateHullShape(bodyId, shapeDef, hull.@base);
                if (shapeId.index1 == 0)
                {
                    created = false;
                    break;
                }
            }

            ulong entryCount = (ulong)b3HullMap_size(map);
            ulong bucketCount = (ulong)b3HullMap_bucket_count(map);

            b3DestroyWorld(worldId);

            Assert.That(created);
            Assert.That(entryCount == (ulong)hullCount);

            // Healthy growth settles at 4096 for this many distinct hulls
            Assert.That(bucketCount <= (ulong)(4 * hullCount));
        }
    }
}
