// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3CTZs;
using static Box3D.NET.B3Capsules;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3ParallelFors;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Sorting;
using static Box3D.NET.B3Spheres;

namespace Box3D.NET
{
    public static class B3Sensors
    {
        public static bool b3OverlapSensor(B3Shape sensorShape, B3Transform sensorTransform, B3Shape visitorShape, B3Transform visitorTransform)
        {
            B3ShapeType type = sensorShape.type;

            B3ShapeProxy proxy = b3MakeShapeProxy(visitorShape);

            // Get the visitor shape in the frame of the sensor
            B3Transform relativeTransform = b3InvMulTransforms(sensorTransform, visitorTransform);

            B3FixedArray128<Vector3> localPoints = default;
            B3ShapeProxy localProxy = default;

            localProxy.count = b3MinInt(proxy.count, B3_MAX_HULL_VERTICES);
            for (int i = 0; i < localProxy.count; ++i)
            {
                localPoints[i] = b3TransformPoint(relativeTransform, proxy.points[i]);
            }

            localProxy.SetPoints(localPoints);
            localProxy.radius = proxy.radius;

            switch (type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return b3OverlapCapsule(sensorShape.us.capsule, b3Transform_identity, localProxy);

                case B3ShapeType.b3_compoundShape:
                    return b3OverlapCompound(sensorShape.us.compound, b3Transform_identity, localProxy);

                case B3ShapeType.b3_heightShape:
                    return b3OverlapHeightField(sensorShape.us.heightField, b3Transform_identity, localProxy);

                case B3ShapeType.b3_hullShape:
                    return b3OverlapHull(sensorShape.us.hull, b3Transform_identity, localProxy);

                case B3ShapeType.b3_meshShape:
                    return b3OverlapMesh(sensorShape.us.mesh, b3Transform_identity, localProxy);

                case B3ShapeType.b3_sphereShape:
                    return b3OverlapSphere(sensorShape.us.sphere, b3Transform_identity, localProxy);

                default:
                    B3_ASSERT(false);
                    return false;
            }
        }

        public static bool b3SensorQueryCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;

            B3SensorQueryContext queryContext = (B3SensorQueryContext)context;
            B3Shape sensorShape = queryContext.sensorShape;
            int sensorShapeId = sensorShape.id;

            if (shapeId == sensorShapeId)
            {
                return true;
            }

            B3World world = queryContext.world;
            B3Shape otherShape = b3Array_Get(ref world.shapes, shapeId);

            // Visitors must be convex.
            if (b3IsConvex(otherShape.type) == false)
            {
                return true;
            }

            // Are sensor events enabled on the other shape?
            if ((otherShape.flags & (int)B3ShapeFlags.b3_enableSensorEvents) == 0)
            {
                return true;
            }

            // Skip shapes on the same body
            if (otherShape.bodyId == sensorShape.bodyId)
            {
                return true;
            }

            // Check filter
            if (b3ShouldShapesCollide(sensorShape.filter, otherShape.filter) == false)
            {
                return true;
            }

            // Custom user filter
            if ((sensorShape.flags & (int)B3ShapeFlags.b3_enableCustomFiltering) != 0 || (otherShape.flags & (int)B3ShapeFlags.b3_enableCustomFiltering) != 0)
            {
                b3CustomFilterFcn customFilterFcn = queryContext.world.customFilterFcn;
                if (customFilterFcn != null)
                {
                    B3ShapeId idA = new B3ShapeId { index1 = sensorShapeId + 1, world0 = world.worldId, generation = sensorShape.generation };
                    B3ShapeId idB = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = otherShape.generation };
                    bool shouldCollide = customFilterFcn(idA, idB, queryContext.world.customFilterContext);
                    if (shouldCollide == false)
                    {
                        return true;
                    }
                }
            }

            B3Transform otherTransform = b3ToRelativeTransform(b3GetBodyTransform(world, otherShape.bodyId), b3Pos_zero);

            bool overlap = b3OverlapSensor(sensorShape, queryContext.transform, otherShape, otherTransform);
            if (overlap == false)
            {
                return true;
            }

            // Record the overlap
            B3Sensor sensor = queryContext.sensor;
            ref B3Visitor shapeRef = ref b3Array_Emplace(ref sensor.overlaps2);
            shapeRef.shapeId = shapeId;
            shapeRef.generation = otherShape.generation;

            return true;
        }

        public static void b3SensorTask(int startIndex, int endIndex, int workerIndex, object context)
        {
            B3World world = (B3World)context;
            B3_ASSERT(workerIndex < world.workerCount);
            B3SensorTaskContext taskContext = world.sensorTaskContexts.data[workerIndex];

            B3_ASSERT(startIndex < endIndex);

            B3DynamicTree[] trees = world.broadPhase.trees;
            for (int sensorIndex = startIndex; sensorIndex < endIndex; ++sensorIndex)
            {
                B3Sensor sensor = b3Array_Get(ref world.sensors, sensorIndex);
                B3Shape sensorShape = b3Array_Get(ref world.shapes, sensor.shapeId);

                // Swap overlap arrays
                B3Array<B3Visitor> temp = sensor.overlaps1;
                sensor.overlaps1 = sensor.overlaps2;
                sensor.overlaps2 = temp;
                b3Array_Clear(ref sensor.overlaps2);

                // Append sensor hits
                b3Array_Append(ref sensor.overlaps2, sensor.hits.data, sensor.hits.count);

                // Clear the hits
                b3Array_Clear(ref sensor.hits);

                B3Body body = b3Array_Get(ref world.bodies, sensorShape.bodyId);
                if (body.setIndex == (int)B3SetType.b3_disabledSet || (sensorShape.flags & (int)B3ShapeFlags.b3_enableSensorEvents) == 0)
                {
                    if (sensor.overlaps1.count != 0)
                    {
                        // This sensor is dropping all overlaps because it has been disabled.
                        b3SetBit(ref taskContext.eventBits, (uint)sensorIndex);
                    }
                    continue;
                }

                B3Transform transform = b3ToRelativeTransform(b3GetBodyTransformQuick(world, body), b3Pos_zero);

                B3SensorQueryContext queryContext = new B3SensorQueryContext
                {
                    world = world,
                    taskContext = taskContext,
                    sensor = sensor,
                    sensorShape = sensorShape,
                    transform = transform,
                };

                B3_ASSERT(sensorShape.sensorIndex == sensorIndex);
                B3AABB queryBounds = sensorShape.aabb;

                // Query all trees
                b3DynamicTree_Query(trees[0], queryBounds, sensorShape.filter.maskBits, false, b3SensorQueryCallback, queryContext);
                b3DynamicTree_Query(trees[1], queryBounds, sensorShape.filter.maskBits, false, b3SensorQueryCallback, queryContext);
                b3DynamicTree_Query(trees[2], queryBounds, sensorShape.filter.maskBits, false, b3SensorQueryCallback, queryContext);

                // Sort the overlaps to enable finding begin and end events.
                {
                    ref B3Visitor visitors = ref sensor.overlaps2.data[0];

                    b3QuickSort<B3Visitor, B3VisitorLess>(sensor.overlaps2.data, sensor.overlaps2.count);
                }

                // Remove duplicates from overlaps2 (sorted). Duplicates are possible due to the hit events appended earlier.
                int uniqueCount = 0;
                int overlapCount = sensor.overlaps2.count;
                Span<B3Visitor> overlapData = sensor.overlaps2.data;
                for (int i = 0; i < overlapCount; ++i)
                {
                    if (uniqueCount == 0 || overlapData[i].shapeId != overlapData[uniqueCount - 1].shapeId)
                    {
                        overlapData[uniqueCount] = overlapData[i];
                        uniqueCount += 1;
                    }
                }
                sensor.overlaps2.count = uniqueCount;

                int count1 = sensor.overlaps1.count;
                int count2 = sensor.overlaps2.count;
                if (count1 != count2)
                {
                    // something changed
                    b3SetBit(ref taskContext.eventBits, (uint)sensorIndex);
                }
                else
                {
                    for (int i = 0; i < count1; ++i)
                    {
                        ref B3Visitor s1 = ref sensor.overlaps1.data[i];
                        ref B3Visitor s2 = ref sensor.overlaps2.data[i];

                        if (s1.shapeId != s2.shapeId || s1.generation != s2.generation)
                        {
                            // something changed
                            b3SetBit(ref taskContext.eventBits, (uint)sensorIndex);
                            break;
                        }
                    }
                }
            }
        }

        public static void b3BeginSensors(B3World world)
        {
            int sensorCount = world.sensors.count;
            if (sensorCount == 0)
            {
                return;
            }

            B3_ASSERT(world.workerCount > 0);

            for (int i = 0; i < world.workerCount; ++i)
            {
                b3SetBitCountAndClear(ref world.sensorTaskContexts.data[i].eventBits, (uint)sensorCount);
            }

            // Parallel-for sensors overlaps
            int minRange = 16;
            b3StageParallelFor(world, B3TaskType.b3_taskSensors, b3SensorTask, sensorCount, minRange, world);
        }

        public static void b3EndSensors(B3World world)
        {
            int sensorCount = world.sensors.count;
            if (sensorCount == 0)
            {
                return;
            }


            ref B3BitSet bitSet = ref world.sensorTaskContexts.data[0].eventBits;
            for (int i = 1; i < world.workerCount; ++i)
            {
                b3InPlaceUnion(ref bitSet, world.sensorTaskContexts.data[i].eventBits);
            }

            // Iterate sensors bits and publish events
            // Process sensor state changes. Iterate over set bits
            Span<ulong> bits = bitSet.bits;
            uint blockCount = bitSet.blockCount;

            for (uint k = 0; k < blockCount; ++k)
            {
                ulong word = bits[(int)k];
                while (word != 0)
                {
                    uint ctz = b3CTZ64(word);
                    int sensorIndex = (int)(64 * k + ctz);

                    B3Sensor sensor = b3Array_Get(ref world.sensors, sensorIndex);
                    B3Shape sensorShape = b3Array_Get(ref world.shapes, sensor.shapeId);
                    B3ShapeId sensorId = new B3ShapeId { index1 = sensor.shapeId + 1, world0 = world.worldId, generation = sensorShape.generation };

                    int count1 = sensor.overlaps1.count;
                    int count2 = sensor.overlaps2.count;
                    ReadOnlySpan<B3Visitor> refs1 = sensor.overlaps1.data;
                    ReadOnlySpan<B3Visitor> refs2 = sensor.overlaps2.data;

                    // overlaps1 can have overlaps that end
                    // overlaps2 can have overlaps that begin
                    int index1 = 0;
                    int index2 = 0;
                    while (index1 < count1 && index2 < count2)
                    {
                        ref readonly B3Visitor r1 = ref refs1[index1];
                        ref readonly B3Visitor r2 = ref refs2[index2];
                        if (r1.shapeId == r2.shapeId)
                        {
                            if (r1.generation < r2.generation)
                            {
                                // end
                                B3ShapeId visitorId = new B3ShapeId { index1 = r1.shapeId + 1, world0 = world.worldId, generation = r1.generation };
                                B3SensorEndTouchEvent @event = new B3SensorEndTouchEvent { sensorShapeId = sensorId, visitorShapeId = visitorId };
                                b3Array_Push(ref world.sensorEndEvents[world.endEventArrayIndex], @event);
                                index1 += 1;
                            }
                            else if (r1.generation > r2.generation)
                            {
                                // begin
                                B3ShapeId visitorId = new B3ShapeId { index1 = r2.shapeId + 1, world0 = world.worldId, generation = r2.generation };
                                B3SensorBeginTouchEvent @event = new B3SensorBeginTouchEvent { sensorShapeId = sensorId, visitorShapeId = visitorId };
                                b3Array_Push(ref world.sensorBeginEvents, @event);
                                index2 += 1;
                            }
                            else
                            {
                                // persisted
                                index1 += 1;
                                index2 += 1;
                            }
                        }
                        else if (r1.shapeId < r2.shapeId)
                        {
                            // end
                            B3ShapeId visitorId = new B3ShapeId { index1 = r1.shapeId + 1, world0 = world.worldId, generation = r1.generation };
                            B3SensorEndTouchEvent @event = new B3SensorEndTouchEvent { sensorShapeId = sensorId, visitorShapeId = visitorId };
                            b3Array_Push(ref world.sensorEndEvents[world.endEventArrayIndex], @event);
                            index1 += 1;
                        }
                        else
                        {
                            // begin
                            B3ShapeId visitorId = new B3ShapeId { index1 = r2.shapeId + 1, world0 = world.worldId, generation = r2.generation };
                            B3SensorBeginTouchEvent @event = new B3SensorBeginTouchEvent { sensorShapeId = sensorId, visitorShapeId = visitorId };
                            b3Array_Push(ref world.sensorBeginEvents, @event);
                            index2 += 1;
                        }
                    }

                    while (index1 < count1)
                    {
                        // end
                        ref readonly B3Visitor r1 = ref refs1[index1];
                        B3ShapeId visitorId = new B3ShapeId { index1 = r1.shapeId + 1, world0 = world.worldId, generation = r1.generation };
                        B3SensorEndTouchEvent @event = new B3SensorEndTouchEvent { sensorShapeId = sensorId, visitorShapeId = visitorId };
                        b3Array_Push(ref world.sensorEndEvents[world.endEventArrayIndex], @event);
                        index1 += 1;
                    }

                    while (index2 < count2)
                    {
                        // begin
                        ref readonly B3Visitor r2 = ref refs2[index2];
                        B3ShapeId visitorId = new B3ShapeId { index1 = r2.shapeId + 1, world0 = world.worldId, generation = r2.generation };
                        B3SensorBeginTouchEvent @event = new B3SensorBeginTouchEvent { sensorShapeId = sensorId, visitorShapeId = visitorId };
                        b3Array_Push(ref world.sensorBeginEvents, @event);
                        index2 += 1;
                    }

                    // Clear the smallest set bit
                    word = word & (word - 1);
                }
            }
        }

        public static void b3DestroySensor(B3World world, B3Shape sensorShape)
        {
            B3Sensor sensor = b3Array_Get(ref world.sensors, sensorShape.sensorIndex);
            for (int i = 0; i < sensor.overlaps2.count; ++i)
            {
                ref B3Visitor @ref = ref sensor.overlaps2.data[i];
                B3SensorEndTouchEvent @event = new B3SensorEndTouchEvent
                {
                    sensorShapeId = new B3ShapeId { index1 = sensorShape.id + 1, world0 = world.worldId, generation = sensorShape.generation },
                    visitorShapeId = new B3ShapeId { index1 = @ref.shapeId + 1, world0 = world.worldId, generation = @ref.generation },
                };

                b3Array_Push(ref world.sensorEndEvents[world.endEventArrayIndex], @event);
            }

            // Destroy sensor
            b3Array_Destroy(ref sensor.hits);
            b3Array_Destroy(ref sensor.overlaps1);
            b3Array_Destroy(ref sensor.overlaps2);

            int movedIndex = b3Array_RemoveSwap(ref world.sensors, sensorShape.sensorIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                // Fixup moved sensor
                B3Sensor movedSensor = b3Array_Get(ref world.sensors, sensorShape.sensorIndex);
                B3Shape otherSensorShape = b3Array_Get(ref world.shapes, movedSensor.shapeId);
                otherSensorShape.sensorIndex = sensorShape.sensorIndex;
            }
        }
    }
}
