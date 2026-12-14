// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Maps;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3Sorting;

namespace Box3D.NET
{
    public static class B3Hulls
    {
        /// <summary>
        /// Constant template box (vertex/edge/face/topology). b3MakeTransformedBoxHull copies and
        /// fills in the runtime-dependent fields (boxPoints, boxPlanes, aabb, mass properties, hash).
        /// </summary>
        // Constant template box (vertex/edge/face/topology). b3MakeTransformedBoxHull copies and
        // fills in the runtime-dependent fields (boxPoints, boxPlanes, aabb, mass properties, hash).
        private static readonly B3BoxHull s_boxHull = b3CreateBoxTemplate();

        private static B3BoxHull b3CreateBoxTemplate()
        {
            B3BoxHull box = new B3BoxHull();
            box.@base.version = B3_HULL_VERSION;
            box.@base.byteCount = 696;
            box.@base.vertexCount = 8;
            box.@base.edgeCount = 24;
            box.@base.faceCount = 6;

            ReadOnlySpan<byte> vertexEdges = [8, 1, 0, 9, 13, 3, 5, 11];
            for (int i = 0; i < 8; ++i)
            {
                box.boxVertices[i].edge = vertexEdges[i];
            }

            // next, twin, origin, face
            ReadOnlySpan<byte> edges =
            [
                2, 1, 2, 0, 17, 0, 1, 5, 4, 3, 1, 0, 20, 2, 5, 3,
                6, 5, 5, 0, 23, 4, 6, 4, 0, 7, 6, 0, 18, 6, 2, 2,
                10, 9, 0, 1, 21, 8, 3, 5, 12, 11, 3, 1, 16, 10, 7, 2,
                14, 13, 7, 1, 19, 12, 4, 4, 8, 15, 4, 1, 22, 14, 0, 3,
                7, 17, 3, 2, 9, 16, 2, 5, 11, 19, 6, 2, 5, 18, 7, 4,
                15, 21, 1, 3, 1, 20, 0, 5, 3, 23, 4, 3, 13, 22, 5, 4,
            ];
            for (int i = 0; i < 24; ++i)
            {
                box.boxEdges[i] = new B3HullHalfEdge { next = edges[4 * i], twin = edges[4 * i + 1], origin = edges[4 * i + 2], face = edges[4 * i + 3] };
            }

            ReadOnlySpan<byte> faceEdges = [0, 8, 16, 20, 19, 21];
            for (int i = 0; i < 6; ++i)
            {
                box.boxFaces[i].edge = faceEdges[i];
            }

            return box;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetHullSoaStride(int count)
        {
            return (count + B3_HULL_SOA_PADDING - 1) & ~(B3_HULL_SOA_PADDING - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3QHList_Init(B3QHListNode head)
        {
            head.prev = head;
            head.next = head;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3QHList_Contains(B3QHListNode node)
        {
            return node.prev != null && node.next != null;
        }

        /// <summary>
        /// Insert node before `where`.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3QHList_Insert(B3QHListNode node, B3QHListNode where)
        {
            B3_ASSERT(!b3QHList_Contains(node) && b3QHList_Contains(where));

            node.prev = where.prev;
            node.next = where;

            node.prev.next = node;
            node.next.prev = node;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3QHList_Remove(B3QHListNode node)
        {
            B3_ASSERT(b3QHList_Contains(node));

            node.prev.next = node.next;
            node.next.prev = node.prev;

            node.prev = null;
            node.next = null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3QHList_PushBack(B3QHListNode head, B3QHListNode node)
        {
            b3QHList_Insert(node, head.prev);
        }

        public static B3QHVertex b3HullBuilder_NewVertex(B3HullBuilder b, Vector3 position)
        {
            B3_ASSERT(b.vertexCount < b.vertexCapacity);
            B3QHVertex vertex = b.vertexBase[b.vertexCount++];

            vertex.link.prev = null;
            vertex.link.next = null;
            vertex.conflictFace = null;
            vertex.position = position;
            vertex.finalIndex = B3_NULL_INDEX;
            vertex.reachable = false;

            return vertex;
        }

        public static B3QHHalfEdge b3HullBuilder_NewEdge(B3HullBuilder b)
        {
            B3QHHalfEdge edge = null;
            if (b.edgeFreeHead != null)
            {
                edge = b.edgeFreeHead;
                b.edgeFreeHead = edge.next;
            }
            else
            {
                B3_ASSERT(b.edgeCount < b.edgeCapacity);
                edge = b.edgeBase[b.edgeCount++];
            }
            // All other fields (prev/next/origin/face/twin) are written by NewFace immediately after.
            edge.finalIndex = B3_NULL_INDEX;
            return edge;
        }

        public static void b3HullBuilder_RetireEdge(B3HullBuilder b, B3QHHalfEdge edge)
        {
            edge.next = b.edgeFreeHead;
            b.edgeFreeHead = edge;
        }

        public static B3QHFace b3HullBuilder_NewFace(B3HullBuilder b, B3QHVertex v1, B3QHVertex v2, B3QHVertex v3)
        {
            B3QHFace face = null;
            if (b.faceFreeHead != null)
            {
                face = b.faceFreeHead;
                // link.next was used as free-list pointer; recover next head before we clobber.
                b.faceFreeHead = (B3QHFace)face.link.next;
            }
            else
            {
                B3_ASSERT(b.faceCount < b.faceCapacity);
                face = b.faceBase[b.faceCount++];
            }

            // link.prev: NULL on retired faces (cleared by Remove); NULL here so PushBack's
            // !b3QHList_Contains assert holds for fresh bump slots too.
            // link.next: was the free-list pointer on reused slots, now stale; PushBack overwrites.
            face.link.prev = null;
            face.link.next = null;
            face.maxConflict = null;
            face.maxConflictDistance = 0.0f;
            face.finalIndex = B3_NULL_INDEX;

            B3QHHalfEdge edge1 = b3HullBuilder_NewEdge(b);
            B3QHHalfEdge edge2 = b3HullBuilder_NewEdge(b);
            B3QHHalfEdge edge3 = b3HullBuilder_NewEdge(b);

            Vector3 p1 = v1.position;
            Vector3 p2 = v2.position;
            Vector3 p3 = v3.position;

            B3Plane plane = default;
            plane.normal = b3Cross(b3Sub(p2, p1), b3Sub(p3, p1));
            float length = 0.0f;
            plane.normal = b3GetLengthAndNormalize(ref length, plane.normal);
            plane.offset = b3Dot(plane.normal, p1);

            float area = 0.5f * length;

            face.edge = edge1;
            face.mark = B3_MARK_VISIBLE;
            face.area = area;
            face.centroid = b3MulSV(1.0f / 3.0f, b3Add(v1.position, b3Add(v2.position, v3.position)));
            face.plane = plane;
            face.flipped = b3PlaneSeparation(plane, b.interiorPoint) > 0.0f;
            b3QHList_Init(face.conflictListHead.link);

            edge1.prev = edge3;
            edge1.next = edge2;
            edge1.origin = v1;
            edge1.face = face;
            edge1.twin = null;

            edge2.prev = edge1;
            edge2.next = edge3;
            edge2.origin = v2;
            edge2.face = face;
            edge2.twin = null;

            edge3.prev = edge2;
            edge3.next = edge1;
            edge3.origin = v3;
            edge3.face = face;
            edge3.twin = null;

            return face;
        }

        /// <summary>
        /// Remove face and add to free list.
        /// </summary>
        public static void b3HullBuilder_RetireFace(B3HullBuilder b, B3QHFace face)
        {
            // Sometimes a cone face gets merged and never added to the list.
            if (b3QHList_Contains(face.link))
            {
                b3QHList_Remove(face.link);
            }

            face.edge = null;
            // link.prev is already NULL after Remove (or was never set).
            B3_VALIDATE(face.link.prev == null);
            face.link.next = (B3QHListNode)b.faceFreeHead;
            b.faceFreeHead = face;
        }

        public static B3AABB b3BuildBounds(int vertexCount, ReadOnlySpan<Vector3> vertices)
        {
            B3AABB bounds = B3_BOUNDS3_EMPTY;
            for (int i = 0; i < vertexCount; ++i)
            {
                bounds.lowerBound = b3Min(bounds.lowerBound, vertices[i]);
                bounds.upperBound = b3Max(bounds.upperBound, vertices[i]);
            }
            return bounds;
        }

        public static void b3FindFarthestPointsAlongCardinalAxes(ref int index1Out, ref int index2Out, float tolerance, int vertexCount,
            ReadOnlySpan<Vector3> vertexBase)
        {
            index1Out = B3_NULL_INDEX;
            index2Out = B3_NULL_INDEX;

            Vector3 v0 = vertexBase[0];
            Span<Vector3> minPt = [v0, v0, v0];
            Span<Vector3> maxPt = [v0, v0, v0];

            B3FixedArray3<int> minIndex = default;
            B3FixedArray3<int> maxIndex = default;

            for (int i = 1; i < vertexCount; ++i)
            {
                Vector3 v = vertexBase[i];

                if (v.X < minPt[B3_AXIS_X].X)
                {
                    minPt[B3_AXIS_X] = v;
                    minIndex[B3_AXIS_X] = i;
                }
                else if (v.X > maxPt[B3_AXIS_X].X)
                {
                    maxPt[B3_AXIS_X] = v;
                    maxIndex[B3_AXIS_X] = i;
                }

                if (v.Y < minPt[B3_AXIS_Y].Y)
                {
                    minPt[B3_AXIS_Y] = v;
                    minIndex[B3_AXIS_Y] = i;
                }
                else if (v.Y > maxPt[B3_AXIS_Y].Y)
                {
                    maxPt[B3_AXIS_Y] = v;
                    maxIndex[B3_AXIS_Y] = i;
                }

                if (v.Z < minPt[B3_AXIS_Z].Z)
                {
                    minPt[B3_AXIS_Z] = v;
                    minIndex[B3_AXIS_Z] = i;
                }
                else if (v.Z > maxPt[B3_AXIS_Z].Z)
                {
                    maxPt[B3_AXIS_Z] = v;
                    maxIndex[B3_AXIS_Z] = i;
                }
            }

            Vector3 distance = default;
            distance.X = maxPt[B3_AXIS_X].X - minPt[B3_AXIS_X].X;
            distance.Y = maxPt[B3_AXIS_Y].Y - minPt[B3_AXIS_Y].Y;
            distance.Z = maxPt[B3_AXIS_Z].Z - minPt[B3_AXIS_Z].Z;

            Span<float> distanceArray = [distance.X, distance.Y, distance.Z];
            int maxElement = b3MaxElementIndex(distance);

            if (distanceArray[maxElement] > 2.0f * tolerance)
            {
                index1Out = minIndex[maxElement];
                index2Out = maxIndex[maxElement];
            }
        }

        public static int b3FindFarthestPointFromLine(int index1, int index2, float tolerance, int vertexCount, ReadOnlySpan<Vector3> vertexBase)
        {
            Vector3 a = vertexBase[index1];
            Vector3 b = vertexBase[index2];

            // |ap x ab|^2 / |ab|^2 is the squared perpendicular distance from p to the line.
            // Compares against (2 * tolerance)^2
            Vector3 ab = b3Sub(b, a);
            float abLengthSqr = b3Dot(ab, ab);
            B3_ASSERT(abLengthSqr > 0.0f);

            float invAbLengthSqr = 1.0f / abLengthSqr;
            float maxDistanceSqr = 4.0f * tolerance * tolerance;
            int maxIndex = B3_NULL_INDEX;

            for (int i = 0; i < vertexCount; ++i)
            {
                if (i == index1 || i == index2)
                {
                    continue;
                }

                Vector3 ap = b3Sub(vertexBase[i], a);
                Vector3 cross = b3Cross(ap, ab);
                float distanceSqr = b3Dot(cross, cross) * invAbLengthSqr;
                if (distanceSqr > maxDistanceSqr)
                {
                    maxDistanceSqr = distanceSqr;
                    maxIndex = i;
                }
            }

            return maxIndex;
        }

        public static int b3FindFarthestPointFromPlane(int index1, int index2, int index3, float tolerance, int vertexCount,
            ReadOnlySpan<Vector3> vertexBase)
        {
            Vector3 a = vertexBase[index1];
            Vector3 b = vertexBase[index2];
            Vector3 c = vertexBase[index3];

            B3Plane plane = b3MakePlaneFromPoints(a, b, c);

            float maxDistance = 2.0f * tolerance;
            int maxIndex = B3_NULL_INDEX;

            for (int i = 0; i < vertexCount; ++i)
            {
                if (i == index1 || i == index2 || i == index3)
                {
                    continue;
                }

                float distance = b3AbsFloat(b3PlaneSeparation(plane, vertexBase[i]));
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    maxIndex = i;
                }
            }

            return maxIndex;
        }

        public static bool b3IsEdgeConvex(B3QHHalfEdge edge, float tolerance)
        {
            float distance = b3PlaneSeparation(edge.face.plane, edge.twin.face.centroid);
            return distance < -tolerance;
        }

        public static bool b3IsEdgeConcave(B3QHHalfEdge edge, float tolerance)
        {
            float distance = b3PlaneSeparation(edge.face.plane, edge.twin.face.centroid);
            return distance > tolerance;
        }

        public static int b3VertexCountOfFace(B3QHFace face)
        {
            int count = 0;
            B3QHHalfEdge edge = face.edge;
            do
            {
                count++;
                edge = edge.next;
            }
            while (edge != face.edge);

            return count;
        }

        public static void b3LinkFace(B3QHFace face, int index, B3QHHalfEdge twin)
        {
            B3_ASSERT(face != twin.face);

            B3QHHalfEdge edge = face.edge;
            while (index-- > 0)
            {
                B3_ASSERT(edge.face == face);
                edge = edge.next;
            }

            B3_ASSERT(edge != twin);
            edge.twin = twin;
            twin.twin = edge;
        }

        public static void b3LinkFaces(B3QHFace face1, int index1, B3QHFace face2, int index2)
        {
            B3_ASSERT(face1 != face2);

            B3QHHalfEdge edge1 = face1.edge;
            while (index1-- > 0)
            {
                edge1 = edge1.next;
            }

            B3QHHalfEdge edge2 = face2.edge;
            while (index2-- > 0)
            {
                edge2 = edge2.next;
            }

            B3_ASSERT(edge1 != edge2);
            edge1.twin = edge2;
            edge2.twin = edge1;
        }

        public static bool b3NewellPlane(B3QHFace face)
        {
            int count = 0;
            Vector3 centroid = b3Vec3_zero;
            Vector3 normal = b3Vec3_zero;

            B3QHHalfEdge edge = face.edge;
            B3_ASSERT(edge.face == face);

            // Use the first vertex as the origin to reduce round-off
            Vector3 origin = edge.origin.position;

            do
            {
                B3QHHalfEdge twin = edge.twin;
                B3_ASSERT(twin.twin == edge);

                Vector3 v1 = b3Sub(edge.origin.position, origin);
                Vector3 v2 = b3Sub(twin.origin.position, origin);

                count++;
                centroid = b3Add(centroid, v1);
                normal.X += (v1.Y - v2.Y) * (v1.Z + v2.Z);
                normal.Y += (v1.Z - v2.Z) * (v1.X + v2.X);
                normal.Z += (v1.X - v2.X) * (v1.Y + v2.Y);

                edge = edge.next;
            }
            while (edge != face.edge);

            float length = b3Length(normal);
            if (count < 3 || (length > 0.0f) == false)
            {
                return false;
            }

            centroid = b3MulSV(1.0f / count, centroid);
            centroid = b3Add(centroid, origin);
            normal = b3MulSV(1.0f / length, normal);

            face.centroid = centroid;
            face.plane = b3MakePlaneFromNormalAndPoint(normal, centroid);
            face.area = 0.5f * length;
            return true;
        }

        public static bool b3CheckConsistency(B3QHFace face)
        {
            if (face.mark == B3_MARK_DELETE)
            {
                return false;
            }

            if (b3VertexCountOfFace(face) < 3)
            {
                return false;
            }

            B3QHHalfEdge edge = face.edge;

            do
            {
                B3QHHalfEdge twin = edge.twin;

                if (twin == null)
                {
                    return false;
                }
                if (twin.face == null)
                {
                    return false;
                }
                if (twin.face == face)
                {
                    return false;
                }
                if (twin.face.mark == B3_MARK_DELETE)
                {
                    return false;
                }
                if (twin.twin != edge)
                {
                    return false;
                }
                if (edge.next.origin != twin.origin)
                {
                    return false;
                }
                if (edge.origin != twin.next.origin)
                {
                    return false;
                }
                if (edge.face != face)
                {
                    return false;
                }

                edge = edge.next;
            }
            while (edge != face.edge);

            return true;
        }

        public static void b3HullBuilder_ComputeTolerance(B3HullBuilder b, int pointCount, ReadOnlySpan<Vector3> points)
        {
            B3AABB bounds = b3BuildBounds(pointCount, points);
            Vector3 maxAbs = b3Max(b3Abs(bounds.lowerBound), b3Abs(bounds.upperBound));

            float maxSum = maxAbs.X + maxAbs.Y + maxAbs.Z;
            float maxCoord = b3MaxFloat(maxAbs.X, b3MaxFloat(maxAbs.Y, maxAbs.Z));
            float maxDistance = b3MinFloat(B3_SQRT3 * maxCoord, maxSum);

            float tolerance = (3.0f * maxDistance * 1.01f + maxCoord) * FLT_EPSILON;

            b.tolerance = tolerance;
            b.minRadius = 4.0f * b.tolerance;
            b.minOutside = 2.0f * b.minRadius;
            B3_ASSERT(b.minRadius < b.minOutside + 3.0f * 1.1920929e-07f);
        }

        public static bool b3HullBuilder_BuildInitialHull(B3HullBuilder b, int pointCount, ReadOnlySpan<Vector3> points)
        {
            int index1 = 0;
            int index2 = 0;
            b3FindFarthestPointsAlongCardinalAxes(ref index1, ref index2, b.tolerance, pointCount, points);
            if (index1 < 0 || index2 < 0)
            {
                return false;
            }

            int index3 = b3FindFarthestPointFromLine(index1, index2, b.tolerance, pointCount, points);
            if (index3 < 0)
            {
                return false;
            }

            int index4 = b3FindFarthestPointFromPlane(index1, index2, index3, b.tolerance, pointCount, points);
            if (index4 < 0)
            {
                return false;
            }

            Vector3 v1 = b3Sub(points[index1], points[index4]);
            Vector3 v2 = b3Sub(points[index2], points[index4]);
            Vector3 v3 = b3Sub(points[index3], points[index4]);

            if (b3ScalarTripleProduct(v1, v2, v3) < 0.0f)
            {
                int temp = index2;
                index2 = index3;
                index3 = temp;
            }

            b.interiorPoint = b3Vec3_zero;
            b.interiorPoint = b3Add(b.interiorPoint, points[index1]);
            b.interiorPoint = b3Add(b.interiorPoint, points[index2]);
            b.interiorPoint = b3Add(b.interiorPoint, points[index3]);
            b.interiorPoint = b3Add(b.interiorPoint, points[index4]);
            b.interiorPoint = b3MulSV(0.25f, b.interiorPoint);

            B3QHVertex vertex1 = b3HullBuilder_NewVertex(b, points[index1]);
            b3QHList_PushBack(b.vertexList.link, vertex1.link);
            B3QHVertex vertex2 = b3HullBuilder_NewVertex(b, points[index2]);
            b3QHList_PushBack(b.vertexList.link, vertex2.link);
            B3QHVertex vertex3 = b3HullBuilder_NewVertex(b, points[index3]);
            b3QHList_PushBack(b.vertexList.link, vertex3.link);
            B3QHVertex vertex4 = b3HullBuilder_NewVertex(b, points[index4]);
            b3QHList_PushBack(b.vertexList.link, vertex4.link);

            B3QHFace face1 = b3HullBuilder_NewFace(b, vertex1, vertex2, vertex3);
            b3QHList_PushBack(b.faceList.link, face1.link);
            B3QHFace face2 = b3HullBuilder_NewFace(b, vertex4, vertex2, vertex1);
            b3QHList_PushBack(b.faceList.link, face2.link);
            B3QHFace face3 = b3HullBuilder_NewFace(b, vertex4, vertex3, vertex2);
            b3QHList_PushBack(b.faceList.link, face3.link);
            B3QHFace face4 = b3HullBuilder_NewFace(b, vertex4, vertex1, vertex3);
            b3QHList_PushBack(b.faceList.link, face4.link);

            b3LinkFaces(face1, 0, face2, 1);
            b3LinkFaces(face1, 1, face3, 1);
            b3LinkFaces(face1, 2, face4, 1);

            b3LinkFaces(face2, 0, face3, 2);
            b3LinkFaces(face3, 0, face4, 2);
            b3LinkFaces(face4, 0, face2, 2);

            B3_ASSERT(b3CheckConsistency(face1));
            B3_ASSERT(b3CheckConsistency(face2));
            B3_ASSERT(b3CheckConsistency(face3));
            B3_ASSERT(b3CheckConsistency(face4));

            for (int index = 0; index < pointCount; ++index)
            {
                if (index == index1 || index == index2 || index == index3 || index == index4)
                {
                    continue;
                }

                Vector3 point = points[index];

                float maxDistance = b.minOutside;
                B3QHFace maxFace = null;

                for (B3QHListNode node = b.faceList.link.next; node != b.faceList.link; node = node.next)
                {
                    B3QHFace face = (B3QHFace)node;
                    float distance = b3PlaneSeparation(face.plane, point);
                    if (distance > maxDistance)
                    {
                        maxDistance = distance;
                        maxFace = face;
                    }
                }

                if (maxFace != null)
                {
                    B3QHVertex vertex = b3HullBuilder_NewVertex(b, point);
                    vertex.conflictFace = maxFace;
                    b3QHList_PushBack(maxFace.conflictListHead.link, vertex.link);
                    if (maxDistance > maxFace.maxConflictDistance)
                    {
                        maxFace.maxConflictDistance = maxDistance;
                        maxFace.maxConflict = vertex;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Recompute the farthest-conflict cache after a face's plane changes.
        /// Walks the existing conflict list once; cost is bounded by that list, not the global pool.
        /// </summary>
        public static void b3HullBuilder_RecacheConflicts(B3QHFace face, float minOutside)
        {
            B3QHVertex maxVertex = null;
            float maxDistance = minOutside;

            for (B3QHListNode node = face.conflictListHead.link.next; node != face.conflictListHead.link; node = node.next)
            {
                B3QHVertex vertex = (B3QHVertex)node;
                float distance = b3PlaneSeparation(face.plane, vertex.position);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    maxVertex = vertex;
                }
            }

            face.maxConflict = maxVertex;
            face.maxConflictDistance = maxDistance;
        }

        public static B3QHVertex b3HullBuilder_NextConflictVertex(B3HullBuilder b)
        {
            B3QHVertex maxVertex = null;
            float maxDistance = b.minOutside;

            for (B3QHListNode faceNode = b.faceList.link.next; faceNode != b.faceList.link; faceNode = faceNode.next)
            {
                B3QHFace face = (B3QHFace)faceNode;
                if (face.maxConflict != null && face.maxConflictDistance > maxDistance)
                {
                    maxDistance = face.maxConflictDistance;
                    maxVertex = face.maxConflict;
                }
            }

            return maxVertex;
        }

        /// <summary>
        /// Move every conflict vertex of `face` onto the orphaned list and clear their conflictFace.
        /// </summary>
        public static void b3HullBuilder_DrainConflictList(B3HullBuilder b, B3QHFace face)
        {
            B3QHListNode node = face.conflictListHead.link.next;
            while (node != face.conflictListHead.link)
            {
                B3QHVertex orphan = (B3QHVertex)node;
                node = node.next;

                orphan.conflictFace = null;
                b3QHList_Remove(orphan.link);
                b3QHList_PushBack(b.orphanedList.link, orphan.link);
            }
            B3_ASSERT((face.conflictListHead.link.next == face.conflictListHead.link));
        }

        /// <summary>
        /// Mark a face for deletion, drain its conflict list, and populate a fresh DFS frame for it.
        /// `entryEdge` is the half-edge in `face` whose twin lies in the just-deleted parent face, or
        /// NULL for the seed. The frame skips `entryEdge` on recursive entries (it would be ignored
        /// anyway since the parent's mark is now DELETE, but skipping saves one iteration).
        /// </summary>
        public static void b3HullBuilder_EnterHorizonFace(B3HullBuilder b, B3QHFace face, B3QHHalfEdge entryEdge, ref B3HorizonFrame frameOut)
        {
            face.mark = B3_MARK_DELETE;
            b3HullBuilder_DrainConflictList(b, face);

            frameOut.face = face;
            frameOut.started = false;
            if (entryEdge != null)
            {
                frameOut.startEdge = entryEdge;
                frameOut.edge = entryEdge.next;
            }
            else
            {
                frameOut.startEdge = face.edge;
                frameOut.edge = face.edge;
            }
        }

        public static void b3HullBuilder_BuildHorizon(B3HullBuilder b, B3QHVertex apex, B3QHFace seed)
        {
            Span<B3HorizonFrame> stack = b.horizonStack;
            int top = 0;

            B3_ASSERT(top < b.horizonStackCapacity);
            b3HullBuilder_EnterHorizonFace(b, seed, null, ref stack[top++]);

            while (top > 0)
            {
                ref B3HorizonFrame f = ref stack[top - 1];

                if (f.started && f.edge == f.startEdge)
                {
                    top--;
                    continue;
                }
                f.started = true;

                B3QHHalfEdge edge = f.edge;
                B3QHHalfEdge twin = edge.twin;
                f.edge = edge.next;

                if (twin.face.mark != B3_MARK_VISIBLE)
                {
                    continue;
                }

                float distance = b3PlaneSeparation(twin.face.plane, apex.position);
                if (distance > b.minRadius)
                {
                    B3_ASSERT(top < b.horizonStackCapacity);
                    b3HullBuilder_EnterHorizonFace(b, twin.face, twin, ref stack[top++]);
                }
                else
                {
                    B3_ASSERT(b.horizonCount < b.horizonCapacity);
                    b.horizon[b.horizonCount++] = edge;
                }
            }
        }

        public static void b3HullBuilder_BuildCone(B3HullBuilder b, B3QHVertex apex)
        {
            for (int i = 0; i < b.horizonCount; ++i)
            {
                B3QHHalfEdge edge = b.horizon[i];
                B3_ASSERT(edge.twin.twin == edge);

                B3QHFace face = b3HullBuilder_NewFace(b, apex, edge.origin, edge.twin.origin);
                B3_ASSERT(b.coneCount < b.coneCapacity);
                b.cone[b.coneCount++] = face;

                b3LinkFace(face, 1, edge.twin);
            }

            B3QHFace face1 = b.cone[b.coneCount - 1];
            for (int i = 0; i < b.coneCount; ++i)
            {
                B3QHFace face2 = b.cone[i];
                b3LinkFaces(face1, 2, face2, 0);
                face1 = face2;
            }
        }

        /// <summary>
        /// Retire half-edges in the half-open ring range [begin, end) by pushing each onto edgeFreeHead.
        /// The caller has already detached these edges from the live face ring (rewire happens before
        /// destroy), so they are unreachable from the live hull.
        /// </summary>
        public static void b3HullBuilder_DestroyEdges(B3HullBuilder b, B3QHHalfEdge begin, B3QHHalfEdge end)
        {
            B3QHHalfEdge edge = begin;
            while (edge != end)
            {
                B3QHHalfEdge next = edge.next;
                b3HullBuilder_RetireEdge(b, edge);
                edge = next;
            }
        }

        public static void b3HullBuilder_ConnectEdges(B3HullBuilder b, B3QHHalfEdge prev, B3QHHalfEdge next)
        {
            B3_ASSERT(prev != next);
            B3_ASSERT(prev.face == next.face);

            // If both shared neighbors are the same face, prev and next together would orphan that face.
            if (prev.twin.face == next.twin.face)
            {
                // next is redundant.
                if (next.face.edge == next)
                {
                    next.face.edge = prev;
                }

                B3QHHalfEdge twin = null;
                if (b3VertexCountOfFace(prev.twin.face) == 3)
                {
                    // Capture all 3 half-edges of the dead triangle before the rewire overwrites prev->twin.
                    B3QHHalfEdge deadEdge0 = prev.twin; // prev->twin (will be rewired below)
                    B3QHHalfEdge deadEdge1 = next.twin; // next->twin
                    B3QHHalfEdge deadEdge2 = next.twin.prev; // third edge of the dead triangle

                    twin = deadEdge2.twin;
                    B3_ASSERT(twin.face.mark != B3_MARK_DELETE);

                    if (twin.face == prev.face)
                    {
                        b.failed = true;
                        return;
                    }

                    B3QHFace opposingFace = prev.twin.face;
                    opposingFace.mark = B3_MARK_DELETE;
                    B3_ASSERT(b.mergedFacesCount < b.mergedFacesCapacity);
                    b.mergedFaces[b.mergedFacesCount++] = opposingFace;

                    prev.next = next.next;
                    prev.next.prev = prev;

                    prev.twin = twin;
                    twin.twin = prev;

                    // Drop the redundant vertex (slot abandoned in the bump allocator).
                    b3QHList_Remove(next.origin.link);

                    // Retire the 3 half-edges of the dead triangle now that the rewire is complete.
                    b3HullBuilder_RetireEdge(b, deadEdge0);
                    b3HullBuilder_RetireEdge(b, deadEdge1);
                    b3HullBuilder_RetireEdge(b, deadEdge2);
                }
                else
                {
                    twin = next.twin;

                    if (twin.face.edge == prev.twin)
                    {
                        twin.face.edge = twin;
                    }

                    twin.next = prev.twin.next;
                    twin.next.prev = twin;
                    // prev->twin slot is retired to the edge free list.
                    b3HullBuilder_RetireEdge(b, prev.twin);

                    prev.next = next.next;
                    prev.next.prev = prev;

                    prev.twin = twin;
                    twin.twin = prev;

                    // Drop the redundant vertex (slot abandoned in the bump allocator).
                    b3QHList_Remove(next.origin.link);
                }

                // Twin->face changed shape; recompute its plane and refresh its cached max conflict.
                if (b3NewellPlane(twin.face) == false)
                {
                    b.failed = true;
                    return;
                }

                b3HullBuilder_RecacheConflicts(twin.face, b.minOutside);
            }
            else
            {
                prev.next = next;
                next.prev = prev;
            }
        }

        public static void b3HullBuilder_AbsorbFaces(B3HullBuilder b, B3QHFace face)
        {
            for (int i = 0; i < b.mergedFacesCount; ++i)
            {
                B3_ASSERT(b.mergedFaces[i].mark == B3_MARK_DELETE);
                B3QHListNode head = b.mergedFaces[i].conflictListHead.link;

                B3QHListNode node = head.next;
                while (node != head)
                {
                    B3QHVertex vertex = (B3QHVertex)node;
                    node = node.next;

                    b3QHList_Remove(vertex.link);

                    float distance = b3PlaneSeparation(face.plane, vertex.position);
                    if (distance > b.minOutside)
                    {
                        b3QHList_PushBack(face.conflictListHead.link, vertex.link);
                        vertex.conflictFace = face;
                        if (distance > face.maxConflictDistance)
                        {
                            face.maxConflictDistance = distance;
                            face.maxConflict = vertex;
                        }
                    }
                    else
                    {
                        b3QHList_PushBack(b.orphanedList.link, vertex.link);
                        vertex.conflictFace = null;
                    }
                }

                B3_ASSERT((head.next == head));

                // Conflict list is now drained. Retire this face to the free list.
                b3HullBuilder_RetireFace(b, b.mergedFaces[i]);
            }
        }

        public static void b3HullBuilder_ConnectFaces(B3HullBuilder b, B3QHHalfEdge edge)
        {
            B3QHFace face = edge.face;

            B3QHHalfEdge twin = edge.twin;

            B3QHHalfEdge edgePrev = edge.prev;
            B3QHHalfEdge edgeNext = edge.next;
            B3QHHalfEdge twinPrev = twin.prev;
            B3QHHalfEdge twinNext = twin.next;

            while (edgePrev.twin.face == twin.face)
            {
                B3_ASSERT(edgePrev.twin == twinNext);
                B3_ASSERT(twinNext.twin == edgePrev);

                edgePrev = edgePrev.prev;
                twinNext = twinNext.next;

                if (edgePrev == edge)
                {
                    b.failed = true;
                    return;
                }
            }
            B3_ASSERT(edgePrev.face != twinNext.face);

            while (edgeNext.twin.face == twin.face)
            {
                B3_ASSERT(edgeNext.twin == twinPrev);
                B3_ASSERT(twinPrev.twin == edgeNext);

                edgeNext = edgeNext.next;
                twinPrev = twinPrev.prev;

                if (edgeNext == edge)
                {
                    b.failed = true;
                    return;
                }
            }
            B3_ASSERT(edgeNext.face != twinPrev.face);

            face.edge = edgePrev;

            // Discard opposing face. mergedFaces is single-buffered: ConnectFaces does not nest.
            b.mergedFacesCount = 0;
            B3_ASSERT(b.mergedFacesCount < b.mergedFacesCapacity);
            b.mergedFaces[b.mergedFacesCount++] = twin.face;
            twin.face.mark = B3_MARK_DELETE;
            twin.face.edge = null;

            for (B3QHHalfEdge absorbed = twinNext; absorbed != twinPrev.next; absorbed = absorbed.next)
            {
                absorbed.face = face;
            }

            b3HullBuilder_DestroyEdges(b, edgePrev.next, edgeNext);
            b3HullBuilder_DestroyEdges(b, twinPrev.next, twinNext);

            if (twinNext == twinPrev && edgePrev.twin.face == twinNext.twin.face)
            {
                b.failed = true;
                return;
            }

            b3HullBuilder_ConnectEdges(b, edgePrev, twinNext);
            if (b.failed)
            {
                return;
            }

            b3HullBuilder_ConnectEdges(b, twinPrev, edgeNext);
            if (b.failed || b3NewellPlane(face) == false)
            {
                b.failed = true;
                return;
            }

            // Existing conflicts now have stale distances under the new plane; AbsorbFaces will then
            // add more incrementally and update the cache as it goes.
            b3HullBuilder_RecacheConflicts(face, b.minOutside);
            B3_ASSERT(b3CheckConsistency(face));

            b3HullBuilder_AbsorbFaces(b, face);
        }

        public static bool b3HullBuilder_MergeConcave(B3HullBuilder b, B3QHFace face)
        {
            B3QHHalfEdge edge = face.edge;

            do
            {
                B3QHHalfEdge twin = edge.twin;

                if (b3IsEdgeConcave(edge, b.minRadius) || b3IsEdgeConcave(twin, b.minRadius))
                {
                    b3HullBuilder_ConnectFaces(b, edge);
                    return b.failed == false;
                }

                edge = edge.next;
            }
            while (edge != face.edge);

            return false;
        }

        public static bool b3HullBuilder_MergeCoplanar(B3HullBuilder b, B3QHFace face)
        {
            B3QHHalfEdge edge = face.edge;

            do
            {
                B3QHHalfEdge twin = edge.twin;

                if (!b3IsEdgeConvex(edge, b.minRadius) || !b3IsEdgeConvex(twin, b.minRadius))
                {
                    b3HullBuilder_ConnectFaces(b, edge);
                    return b.failed == false;
                }

                edge = edge.next;
            }
            while (edge != face.edge);

            return false;
        }

        public static void b3HullBuilder_MergeFaces(B3HullBuilder b)
        {
            for (int i = 0; i < b.coneCount; ++i)
            {
                B3QHFace face = b.cone[i];
                if (face.mark == B3_MARK_VISIBLE && face.flipped)
                {
                    face.flipped = false;

                    float bestArea = 0.0f;
                    B3QHHalfEdge bestEdge = null;

                    B3QHHalfEdge edge = face.edge;
                    do
                    {
                        B3QHHalfEdge twin = edge.twin;
                        float area = twin.face.area;
                        if (area > bestArea)
                        {
                            bestArea = area;
                            bestEdge = edge;
                        }

                        edge = edge.next;
                    }
                    while (edge != face.edge);

                    B3_ASSERT(bestEdge != null);
                    b3HullBuilder_ConnectFaces(b, bestEdge);
                    if (b.failed)
                    {
                        return;
                    }
                }
            }

            for (int i = 0; i < b.coneCount; ++i)
            {
                B3QHFace face = b.cone[i];
                if (face.mark == B3_MARK_VISIBLE)
                {
                    while (b3HullBuilder_MergeConcave(b, face))
                    {
                    }

                    if (b.failed)
                    {
                        return;
                    }
                }
            }

            for (int i = 0; i < b.coneCount; ++i)
            {
                B3QHFace face = b.cone[i];
                if (face.mark == B3_MARK_VISIBLE)
                {
                    while (b3HullBuilder_MergeCoplanar(b, face))
                    {
                    }

                    if (b.failed)
                    {
                        return;
                    }
                }
            }
        }

        public static void b3HullBuilder_ResolveVertices(B3HullBuilder b)
        {
            B3QHListNode node = b.orphanedList.link.next;
            while (node != b.orphanedList.link)
            {
                B3QHVertex vertex = (B3QHVertex)node;
                node = node.next;
                b3QHList_Remove(vertex.link);

                float maxDistance = b.minOutside;
                B3QHFace maxFace = null;

                for (int i = 0; i < b.coneCount; ++i)
                {
                    if (b.cone[i].mark == B3_MARK_VISIBLE)
                    {
                        float distance = b3PlaneSeparation(b.cone[i].plane, vertex.position);
                        if (distance > maxDistance)
                        {
                            maxDistance = distance;
                            maxFace = b.cone[i];
                        }
                    }
                }

                if (maxFace != null)
                {
                    B3_ASSERT(maxFace.mark == B3_MARK_VISIBLE);
                    b3QHList_PushBack(maxFace.conflictListHead.link, vertex.link);
                    vertex.conflictFace = maxFace;
                    if (maxDistance > maxFace.maxConflictDistance)
                    {
                        maxFace.maxConflictDistance = maxDistance;
                        maxFace.maxConflict = vertex;
                    }
                }
                // Otherwise: vertex is interior to the hull. Its slot in the bump pool is abandoned.
            }

            B3_ASSERT((b.orphanedList.link.next == b.orphanedList.link));
        }

        public static void b3HullBuilder_ResolveFaces(B3HullBuilder b)
        {
            // Splice deleted faces out of the face list. Faces already retired by AbsorbFaces are no
            // longer on faceList, so guard with b3QHList_Contains before removing.
            B3QHListNode node = b.faceList.link.next;
            while (node != b.faceList.link)
            {
                B3QHFace face = (B3QHFace)node;
                node = node.next;

                if (face.mark == B3_MARK_DELETE && b3QHList_Contains(face.link))
                {
                    B3_ASSERT((face.conflictListHead.link.next == face.conflictListHead.link));

                    // Each half-edge is owned by exactly one face, so ring walks over the
                    // dead region retire every interior edge exactly once. Merge deleted
                    // faces are already off the face list.
                    B3QHHalfEdge start = face.edge;
                    B3QHHalfEdge edge = start;
                    do
                    {
                        B3QHHalfEdge next = edge.next;
                        b3HullBuilder_RetireEdge(b, edge);
                        edge = next;
                    }
                    while (edge != start);

                    b3HullBuilder_RetireFace(b, face);
                }
            }

            for (int i = 0; i < b.coneCount; ++i)
            {
                B3QHFace face = b.cone[i];
                if (face.mark == B3_MARK_DELETE)
                {
                    continue;
                }
                b3QHList_PushBack(b.faceList.link, face.link);
            }
        }

        public static void b3HullBuilder_AddVertexToHull(B3HullBuilder b, B3QHVertex vertex)
        {
            B3QHFace face = vertex.conflictFace;
            vertex.conflictFace = null;
            b3QHList_Remove(vertex.link);
            b3QHList_PushBack(b.vertexList.link, vertex.link);

            b.horizonCount = 0;
            b3HullBuilder_BuildHorizon(b, vertex, face);
            B3_ASSERT(b.horizonCount >= 3);

            b.coneCount = 0;
            b3HullBuilder_BuildCone(b, vertex);
            B3_ASSERT(b.coneCount >= 3);

            b3HullBuilder_MergeFaces(b);
            if (b.failed)
            {
                return;
            }

            b3HullBuilder_ResolveVertices(b);
            b3HullBuilder_ResolveFaces(b);
        }

        public static void b3HullBuilder_CleanHull(B3HullBuilder b, Vector3 origin)
        {
            int faceCount = 0;
            int halfEdgeCount = 0;

            for (B3QHListNode faceNode = b.faceList.link.next; faceNode != b.faceList.link; faceNode = faceNode.next)
            {
                B3QHFace face = (B3QHFace)faceNode;
                B3QHHalfEdge edge = face.edge;

                do
                {
                    edge.origin.reachable = true;
                    edge = edge.next;
                    halfEdgeCount++;
                }
                while (edge != face.edge);

                face.plane.offset += b3Dot(face.plane.normal, origin);
                face.centroid = b3Add(face.centroid, origin);
                faceCount++;
            }

            int vertexCount = 0;
            B3QHListNode node = b.vertexList.link.next;
            while (node != b.vertexList.link)
            {
                B3QHVertex vertex = (B3QHVertex)node;
                node = node.next;

                if (!vertex.reachable)
                {
                    b3QHList_Remove(vertex.link);
                }
                else
                {
                    vertex.position = b3Add(vertex.position, origin);
                    vertexCount++;
                }
            }

            b.interiorPoint = b3Add(b.interiorPoint, origin);

            b.finalVertexCount = vertexCount;
            b.finalHalfEdgeCount = halfEdgeCount;
            b.finalFaceCount = faceCount;
        }

        public static bool b3HullBuilder_IsConsistent(B3HullBuilder b)
        {
            int v = b.finalVertexCount;
            int e = b.finalHalfEdgeCount / 2;
            int f = b.finalFaceCount;

            if (v - e + f != 2 || f < 4)
            {
                return false;
            }

            for (B3QHListNode faceNode = b.faceList.link.next; faceNode != b.faceList.link; faceNode = faceNode.next)
            {
                B3QHFace face = (B3QHFace)faceNode;
                if (face.edge.face != face)
                {
                    return false;
                }

                if (!b3CheckConsistency(face))
                {
                    return false;
                }

                if (b3PlaneSeparation(face.plane, b.interiorPoint) > 0.0f)
                {
                    return false;
                }

                if (face.mark != B3_MARK_VISIBLE)
                {
                    return false;
                }

                B3QHHalfEdge edge = face.edge;

                do
                {
                    if (edge.next.origin != edge.twin.origin)
                    {
                        return false;
                    }
                    if (edge.prev.next != edge)
                    {
                        return false;
                    }
                    if (edge.next.prev != edge)
                    {
                        return false;
                    }
                    if (edge.twin.twin != edge)
                    {
                        return false;
                    }
                    if (edge.face != face)
                    {
                        return false;
                    }
                    if (b3DistanceSquared(edge.origin.position, edge.twin.origin.position) < 1000.0f * FLT_MIN)
                    {
                        return false;
                    }

                    edge = edge.next;
                }
                while (edge != face.edge);
            }

            return true;
        }

        /// <summary>
        /// Determine if this hull is too thin to be usable as a collision shape.
        /// </summary>
        public static bool b3HullBuilder_IsThin(B3HullBuilder b)
        {
            B3QHVertex first = (B3QHVertex)b.vertexList.link.next;
            Vector3 lower = first.position;
            Vector3 upper = first.position;
            for (B3QHListNode node = b.vertexList.link.next; node != b.vertexList.link; node = node.next)
            {
                B3QHVertex vertex = (B3QHVertex)node;
                lower = b3Min(lower, vertex.position);
                upper = b3Max(upper, vertex.position);
            }

            Vector3 extent = b3Sub(upper, lower);
            float maxExtent = b3MaxFloat(extent.X, b3MaxFloat(extent.Y, extent.Z));
            float minWidth = b3MaxFloat(0.001f * maxExtent, B3_LINEAR_SLOP);

            for (B3QHListNode faceNode = b.faceList.link.next; faceNode != b.faceList.link; faceNode = faceNode.next)
            {
                B3QHFace face = (B3QHFace)faceNode;
                float width = 0.0f;
                for (B3QHListNode node = b.vertexList.link.next; node != b.vertexList.link; node = node.next)
                {
                    B3QHVertex vertex = (B3QHVertex)node;
                    width = b3MaxFloat(width, -b3PlaneSeparation(face.plane, vertex.position));
                    if (width >= minWidth)
                    {
                        break;
                    }
                }

                if (width < minWidth)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns false if hull creation failed.
        /// </summary>
        public static bool b3HullBuilder_Construct(B3HullBuilder b, ReadOnlySpan<Vector3> points, int pointCount, int maxVertexCount,
            Vector3 origin, Span<Vector3> shiftedPoints)
        {
            if (pointCount < 4)
            {
                return false;
            }

            for (int i = 0; i < pointCount; ++i)
            {
                shiftedPoints[i] = b3Sub(points[i], origin);
            }

            b3HullBuilder_ComputeTolerance(b, pointCount, shiftedPoints);
            bool haveInitialHull = b3HullBuilder_BuildInitialHull(b, pointCount, shiftedPoints);
            if (haveInitialHull == false)
            {
                return false;
            }

            int budget = b3ClampInt(maxVertexCount - 4, 0, B3_HULL_MAX_COUNT - 4);

            B3QHVertex vertex = b3HullBuilder_NextConflictVertex(b);
            while (vertex != null && budget > 0)
            {
                b3HullBuilder_AddVertexToHull(b, vertex);
                if (b.failed)
                {
                    return false;
                }

                vertex = b3HullBuilder_NextConflictVertex(b);
                budget -= 1;
            }

            if (b3HullBuilder_IsThin(b))
            {
                return false;
            }

            b3HullBuilder_CleanHull(b, origin);
            return b3HullBuilder_IsConsistent(b);
        }

        public static B3HullWorkSizes b3ComputeHullWorkSizes(int pointCount, int clampedMaxCount)
        {
            B3HullWorkSizes s = default;
            s.N = pointCount;
            s.M = clampedMaxCount;

            // Vertices: 4 initial hull vertices + at most one per remaining input point. No free list.
            s.vertexCapacity = pointCount + 4;

            // Edges and faces use free-list recycling; capacity is proportional to live hull size.
            // edgeCapacity: peak is ~twice live edges plus cone edges. Minimum 48.
            s.edgeCapacity = b3MaxInt(48, 24 * s.M - 48);

            // faceCapacity: peak intermediate state live faces (<=2*M-4) plus full cone (<=3*M-6). Minimum 16.
            s.faceCapacity = b3MaxInt(16, 5 * s.M - 10);

            // Horizon/cone bounded by current half-edge count. Merged faces by face count.
            s.horizonCapacity = b3MaxInt(6, 3 * s.M - 6);
            s.coneCapacity = s.horizonCapacity;
            s.mergedFacesCapacity = b3MaxInt(4, 2 * s.M - 4);

            // Horizon DFS depth is bounded by the number of live faces (Euler: <=2*M-4).
            s.horizonStackCapacity = b3MaxInt(4, 2 * s.M - 4);

            ulong offset = 0;

            s.offsetVertex = offset;
            offset = b3AlignUp8(offset + (ulong)s.vertexCapacity * (ulong)Unsafe.SizeOf<B3QHVertex>());

            s.offsetEdge = offset;
            offset = b3AlignUp8(offset + (ulong)s.edgeCapacity * (ulong)Unsafe.SizeOf<B3QHHalfEdge>());

            s.offsetFace = offset;
            offset = b3AlignUp8(offset + (ulong)s.faceCapacity * (ulong)Unsafe.SizeOf<B3QHFace>());

            s.offsetHorizon = offset;
            offset = b3AlignUp8(offset + (ulong)s.horizonCapacity * (ulong)IntPtr.Size);

            s.offsetCone = offset;
            offset = b3AlignUp8(offset + (ulong)s.coneCapacity * (ulong)IntPtr.Size);

            s.offsetMergedFaces = offset;
            offset = b3AlignUp8(offset + (ulong)s.mergedFacesCapacity * (ulong)IntPtr.Size);

            s.offsetHorizonStack = offset;
            offset = b3AlignUp8(offset + (ulong)s.horizonStackCapacity * (ulong)Unsafe.SizeOf<B3HorizonFrame>());

            s.offsetShiftedPoints = offset;
            offset += (ulong)pointCount * (ulong)Unsafe.SizeOf<Vector3>();

            s.totalBytes = offset;
            return s;
        }

        public static void b3HullBuilder_Init(B3HullBuilder b, in B3HullWorkSizes s)
        {
            b3QHList_Init(b.orphanedList.link);
            b3QHList_Init(b.vertexList.link);
            b3QHList_Init(b.faceList.link);

            b.vertexBase = b3Alloc<B3QHVertex>(s.vertexCapacity);
            b.vertexCapacity = s.vertexCapacity;

            b.edgeBase = b3Alloc<B3QHHalfEdge>(s.edgeCapacity);
            b.edgeCapacity = s.edgeCapacity;

            b.faceBase = b3Alloc<B3QHFace>(s.faceCapacity);
            b.faceCapacity = s.faceCapacity;

            b.horizon = new B3QHHalfEdge[s.horizonCapacity];
            b.horizonCapacity = s.horizonCapacity;

            b.cone = new B3QHFace[s.coneCapacity];
            b.coneCapacity = s.coneCapacity;

            b.mergedFaces = new B3QHFace[s.mergedFacesCapacity];
            b.mergedFacesCapacity = s.mergedFacesCapacity;

            b.horizonStack = b3Alloc<B3HorizonFrame>(s.horizonStackCapacity);
            b.horizonStackCapacity = s.horizonStackCapacity;
        }

        public static void b3UpdateHullEdgeCosines(B3HullData hull)
        {
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);
            Span<float> cosines = hull.edgeCosines;
            int count = hull.edgeCount / 2;

            for (int i = 0; i < count; ++i)
            {
                cosines[i] = b3Dot(planes[edges[2 * i].face].normal, planes[edges[2 * i + 1].face].normal);
            }
        }

        /// <summary>
        /// Hull
        /// </summary>
        public static int b3FindHullSupportVertex(B3HullData hull, Vector3 direction)
        {
            int bestIndex = B3_NULL_INDEX;
            float bestDot = -float.MaxValue;

            int vertexCount = hull.vertexCount;
            ReadOnlySpan<float> vx = b3GetHullSoaVertices(hull);

            int soaVertexCount = b3GetHullSoaStride(vertexCount);
            ReadOnlySpan<float> vy = vx[soaVertexCount..];
            ReadOnlySpan<float> vz = vy[soaVertexCount..];

            Vector128<float> dx = b3SplatW4(direction.X);
            Vector128<float> dy = b3SplatW4(direction.Y);
            Vector128<float> dz = b3SplatW4(direction.Z);
            Vector128<float> four = b3SplatW4(4.0f);
            Vector128<float> index = b3SetW4(0.0f, 1.0f, 2.0f, 3.0f);
            Vector128<float> bestDotW = b3SplatW4(-float.MaxValue);
            Vector128<float> bestIndexW = b3SplatW4(-1.0f);

            // Keep this at 4 wide to avoid regressing 4 wide platforms.
            int loopCount = (vertexCount + 3) & ~3;
            for (int i = 0; i < loopCount; i += 4)
            {
                Vector128<float> dot = b3AddW4(b3AddW4(b3MulW4(dx, b3LoadW4(in vx[i])), b3MulW4(dy, b3LoadW4(in vy[i]))), b3MulW4(dz, b3LoadW4(in vz[i])));
                Vector128<float> mask = b3GreaterThanW4(dot, bestDotW);
                bestDotW = b3BlendW4(bestDotW, dot, mask);
                bestIndexW = b3BlendW4(bestIndexW, index, mask);
                index = b3AddW4(index, four);
            }

            B3FixedArray4<float> dots = default;
            B3FixedArray4<float> indices = default;
            b3StoreW4(ref dots[0], bestDotW);
            b3StoreW4(ref indices[0], bestIndexW);

            for (int lane = 0; lane < 4; ++lane)
            {
                int laneIndex = (int)indices[lane];
                if (laneIndex >= 0 && (dots[lane] > bestDot || (dots[lane] == bestDot && laneIndex < bestIndex)))
                {
                    bestIndex = laneIndex;
                    bestDot = dots[lane];
                }
            }

            B3_ASSERT(0 <= bestIndex && bestIndex < vertexCount);
            return bestIndex;
        }

        public static int b3FindHullSupportFace(B3HullData hull, Vector3 direction)
        {
            int bestIndex = B3_NULL_INDEX;
            float bestDot = -float.MaxValue;

            int faceCount = hull.faceCount;
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);

            for (int index = 0; index < faceCount; ++index)
            {
                float dot = b3Dot(planes[index].normal, direction);
                if (dot > bestDot)
                {
                    bestDot = dot;
                    bestIndex = index;
                }
            }
            B3_ASSERT(bestIndex >= 0);

            return bestIndex;
        }

        public static bool b3IsValidHull(B3HullData hull)
        {
            if (hull.version != B3_HULL_VERSION)
            {
                return false;
            }

            int v = hull.vertexCount;
            int e = hull.edgeCount / 2;
            int f = hull.faceCount;

            if (v - e + f != 2)
            {
                return false;
            }

            ReadOnlySpan<B3HullVertex> vertices = b3GetHullVertices(hull);
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            for (int index = 0; index < hull.vertexCount; ++index)
            {
                ref readonly B3HullVertex vertex = ref vertices[index];
                ref readonly B3HullHalfEdge edge = ref edges[vertex.edge];

                if (edge.origin != index)
                {
                    return false;
                }
            }

            for (int index = 0; index < hull.edgeCount; index += 2)
            {
                ref readonly B3HullHalfEdge edge = ref edges[index + 0];
                ref readonly B3HullHalfEdge twin = ref edges[index + 1];

                if (edge.twin != index + 1)
                {
                    return false;
                }

                if (twin.twin != index + 0)
                {
                    return false;
                }
            }

            ReadOnlySpan<B3HullFace> faces = b3GetHullFaces(hull);
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);
            for (int faceIndex = 0; faceIndex < hull.faceCount; ++faceIndex)
            {
                ref readonly B3HullFace face = ref faces[faceIndex];

                int baseEdgeIndex = face.edge;
                ref readonly B3HullHalfEdge edge = ref edges[baseEdgeIndex];

                B3Plane plane = planes[faceIndex];
                if (b3PlaneSeparation(plane, hull.center) >= 0.0f)
                {
                    return false;
                }

                int edgeIndex = baseEdgeIndex;
                do
                {
                    edge = ref edges[edgeIndex];
                    ref readonly B3HullHalfEdge next = ref edges[edge.next];
                    ref readonly B3HullHalfEdge twin = ref edges[edge.twin];

                    if (edge.face != faceIndex)
                    {
                        return false;
                    }

                    if (twin.twin != edgeIndex)
                    {
                        return false;
                    }

                    if (next.origin != twin.origin)
                    {
                        return false;
                    }

                    edgeIndex = edge.next;
                }
                while (edgeIndex != baseEdgeIndex);
            }

            if (hull.volume <= 0.0f)
            {
                return false;
            }

            if (hull.surfaceArea <= 0.0f)
            {
                return false;
            }

            if (hull.innerRadius <= 0.0f)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Create a tessellated cylinder as a hull.
        /// </summary>
        public static B3HullData b3CreateCylinder(float height, float radius, float yOffset, int sides)
        {
            B3_ASSERT(height > 0.0f);
            B3_ASSERT(radius > 0.0f);
            B3_ASSERT(3 <= sides && sides <= 32);

            int pointCount = 2 * sides;
            Span<Vector3> points = b3Alloc<Vector3>(pointCount);
            B3_ASSERT(!points.IsEmpty);

            float alpha = 0.0f;
            float deltaAlpha = 2.0f * B3_PI / sides;

            for (int index = 0; index < sides; ++index)
            {
                float sinAlpha = b3Sin(alpha);
                float cosAlpha = b3Cos(alpha);

                points[2 * index + 0] = new Vector3(radius * cosAlpha, yOffset, radius * sinAlpha);
                points[2 * index + 1] = new Vector3(radius * cosAlpha, yOffset + height, radius * sinAlpha);

                alpha += deltaAlpha;
            }

            B3HullData hull = b3CreateHull(points, pointCount, pointCount);
            B3_ASSERT(hull.vertexCount == pointCount);
            B3_ASSERT(hull.edgeCount == 6 * sides);
            B3_ASSERT(hull.faceCount == sides + 2);

            b3Free(points);

            return hull;
        }

        /// <summary>
        /// Create a tessellated cone as a hull.
        /// </summary>
        public static B3HullData b3CreateCone(float height, float radius1, float radius2, int slices)
        {
            B3_ASSERT(height > 0.0f);
            B3_ASSERT(radius1 > 0.0f);
            B3_ASSERT(radius2 > 0.0f);
            B3_ASSERT(4 <= slices && slices <= 32);

            int pointCount = 2 * slices;
            Span<Vector3> points = b3Alloc<Vector3>(pointCount);
            B3_ASSERT(!points.IsEmpty);

            float alpha = 0.0f;
            float deltaAlpha = 2.0f * B3_PI / slices;

            for (int index = 0; index < slices; ++index)
            {
                float sinAlpha = b3Sin(alpha);
                float cosAlpha = b3Cos(alpha);

                points[2 * index + 0] = new Vector3(radius1 * cosAlpha, 0.0f, radius1 * sinAlpha);
                points[2 * index + 1] = new Vector3(radius2 * cosAlpha, height, radius2 * sinAlpha);

                alpha += deltaAlpha;
            }

            B3HullData hull = b3CreateHull(points, pointCount, pointCount);
            B3_ASSERT(hull.vertexCount == pointCount);
            B3_ASSERT(hull.edgeCount == 6 * slices);
            B3_ASSERT(hull.faceCount == slices + 2);

            b3Free(points);

            return hull;
        }

        /// <summary>
        /// Create a rock shaped hull.
        /// </summary>
        public static B3HullData b3CreateRock(float radius)
        {
            int pointCount = 10;

            // Golden ratio
            float phi = (1.0f + MathF.Sqrt(5.0f)) / 2.0f;

            // Fibonacci lattice
            B3FixedArray10<Vector3> points = default;

            // Azimuthal angle
            float theta = 2.0f * B3_PI / phi;

            B3CosSin cs = new B3CosSin { cosine = 1.0f, sine = (float)0.0 };
            B3CosSin deltaCS = b3ComputeCosSin(theta);

            for (int i = 0; i < pointCount; ++i)
            {
                // Z coordinate
                float z = 1.0f - (2.0f * i + 1.0f) / pointCount;
                // Radius in xy-plane
                float radius_XY = MathF.Sqrt(1.0f - z * z);

                points[i].X = radius * radius_XY * cs.cosine;
                points[i].Y = radius * radius_XY * cs.sine;
                points[i].Z = radius * z;

                B3CosSin cs0 = cs;
                cs.cosine = deltaCS.cosine * cs0.cosine - deltaCS.sine * cs0.sine;
                cs.sine = deltaCS.sine * cs0.cosine + deltaCS.cosine * cs0.sine;
            }

            return b3CreateHull(points, pointCount, pointCount);
        }

        /// <summary>
        /// PEEL's BasicRandom. This is just for testing.
        /// </summary>
        public static uint b3NextComplexHullRandom(ref uint state)
        {
            state = state * 2147001325u + 715136305u;
            return state;
        }

        public static float b3ComplexHullRandomFloat(ref uint state)
        {
            return (b3NextComplexHullRandom(ref state) & 0xffff) / 65535.0f - 0.5f;
        }

        public static Vector3 b3ComplexHullRandomDirection(ref uint state)
        {
            Vector3 point = default;
            float lengthSquared = 0.0f;
            do
            {
                point.X = b3ComplexHullRandomFloat(ref state);
                point.Y = b3ComplexHullRandomFloat(ref state);
                point.Z = b3ComplexHullRandomFloat(ref state);
                lengthSquared = b3Dot(point, point);
            }
            while (lengthSquared > 0.25f);

            return b3Normalize(point);
        }

        /// <summary>
        /// Hull of 32 pseudo random points on a sphere. From the convex pile hull in PEEL.
        /// </summary>
        public static B3HullData b3CreateComplexHull(float radius)
        {
            const int pointCount = 32;

            B3FixedArray32<Vector3> points = default;
            uint state = 42;
            for (int i = 0; i < pointCount; ++i)
            {
                points[i] = b3MulSV(radius, b3ComplexHullRandomDirection(ref state));
            }

            return b3CreateHull(points, pointCount, pointCount);
        }

        public static void b3UpdateHullBounds(B3HullData hull)
        {
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
            int vertexCount = hull.vertexCount;

            B3_ASSERT(vertexCount > 0);
            B3AABB bounds = default;
            bounds.lowerBound = points[0];
            bounds.upperBound = points[0];

            for (int i = 1; i < vertexCount; ++i)
            {
                Vector3 p = points[i];
                bounds.lowerBound = b3Min(bounds.lowerBound, p);
                bounds.upperBound = b3Max(bounds.upperBound, p);
            }

            hull.aabb = bounds;
        }

        /// <summary>
        /// M. Kallay - "Computing the Moment of Inertia of a Solid Defined by a Triangle Mesh"
        /// </summary>
        public static bool b3UpdateHullBulkProperties(B3HullData hull)
        {
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
            ReadOnlySpan<B3HullFace> faces = b3GetHullFaces(hull);
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);

            float area = 0.0f;
            float volume = 0.0f;
            Vector3 center = b3Vec3_zero;

            // Use the first vertex to reduce round-off errors.
            Vector3 origin = points[0];

            float xx = 0.0f;
            float xy = 0.0f;
            float yy = 0.0f;
            float xz = 0.0f;
            float zz = 0.0f;
            float yz = 0.0f;

            int faceCount = hull.faceCount;

            for (int faceIndex = 0; faceIndex < faceCount; ++faceIndex)
            {
                ref readonly B3HullFace face = ref faces[faceIndex];
                ref readonly B3HullHalfEdge edge1 = ref edges[face.edge];
                ref readonly B3HullHalfEdge edge2 = ref edges[edge1.next];
                ref readonly B3HullHalfEdge edge3 = ref edges[edge2.next];

                B3_ASSERT(!Unsafe.AreSame(in edge1, in edge3));
                B3_ASSERT(edge1.origin < hull.vertexCount);

                Vector3 v1 = b3Sub(points[edge1.origin], origin);

                do
                {
                    B3_ASSERT(edge2.origin < hull.vertexCount);
                    B3_ASSERT(edge3.origin < hull.vertexCount);

                    Vector3 v2 = b3Sub(points[edge2.origin], origin);
                    Vector3 v3 = b3Sub(points[edge3.origin], origin);

                    area += b3Length(b3Cross(b3Sub(v2, v1), b3Sub(v3, v1)));

                    float det = b3ScalarTripleProduct(v1, v2, v3);

                    volume += det;

                    Vector3 v4 = b3Add(v1, b3Add(v2, v3));
                    center = b3Add(center, b3MulSV(det, v4));

                    xx += det * (v1.X * v1.X + v2.X * v2.X + v3.X * v3.X + v4.X * v4.X);
                    yy += det * (v1.Y * v1.Y + v2.Y * v2.Y + v3.Y * v3.Y + v4.Y * v4.Y);
                    zz += det * (v1.Z * v1.Z + v2.Z * v2.Z + v3.Z * v3.Z + v4.Z * v4.Z);
                    xy += det * (v1.X * v1.Y + v2.X * v2.Y + v3.X * v3.Y + v4.X * v4.Y);
                    xz += det * (v1.X * v1.Z + v2.X * v2.Z + v3.X * v3.Z + v4.X * v4.Z);
                    yz += det * (v1.Y * v1.Z + v2.Y * v2.Z + v3.Y * v3.Z + v4.Y * v4.Z);

                    edge2 = ref edge3;
                    edge3 = ref edges[edge3.next];
                }
                while (!Unsafe.AreSame(in edge1, in edge3));
            }

            B3_VALIDATE(volume > 0.0f);

            Vector3 localCenter = volume > 0.0f ? b3MulSV(0.25f / volume, center) : b3Vec3_zero;
            center = b3Add(localCenter, origin);

            float radius = float.MaxValue;
            for (int faceIndex = 0; faceIndex < faceCount; ++faceIndex)
            {
                B3Plane plane = planes[faceIndex];
                float distance = b3PlaneSeparation(plane, center);
                B3_VALIDATE(distance < 0.0f);

                radius = b3MinFloat(radius, -distance);
            }

            B3_VALIDATE(0.0f < radius && radius < 3.40282347e+38f);

            B3Matrix3 inertia = default;
            inertia.cx.X = yy + zz;
            inertia.cy.X = -xy;
            inertia.cz.X = -xz;
            inertia.cx.Y = -xy;
            inertia.cy.Y = xx + zz;
            inertia.cz.Y = -yz;
            inertia.cx.Z = -xz;
            inertia.cy.Z = -yz;
            inertia.cz.Z = xx + yy;

            float mass = volume / 6.0f;

            B3Matrix3 centralInertia = b3MulSM(1.0f / 120.0f, inertia);
            centralInertia = b3SubMM(centralInertia, b3Steiner(mass, localCenter));

            hull.center = center;
            hull.centralInertia = centralInertia;
            hull.volume = mass;
            hull.surfaceArea = 0.5f * area;
            hull.innerRadius = radius;

            if (mass <= 0.0f)
            {
                return false;
            }

            if (volume <= 0.0f)
            {
                return false;
            }

            if (area <= 0.0f)
            {
                return false;
            }

            if (radius <= 0.0f)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Create a generic convex hull from a point cloud. Fails on degenerate input such as fewer than four
        /// points, coplanar points, or a hull thinner than the larger of B3_LINEAR_SLOP and 0.1% of its largest
        /// extent. Also fails if B3_MAX_HULL_VERTICES, B3_MAX_HULL_FACES, or B3_MAX_HULL_EDGES is exceeded.
        /// @param points the point cloud
        /// @param pointCount the number of points
        /// @param maxVertexCount the vertex limit of the result, clamped to [4, B3_MAX_HULL_VERTICES]
        /// @return the hull or NULL on failure. Free it with b3DestroyHull.
        /// </summary>
        public static B3HullData b3CreateHull(ReadOnlySpan<Vector3> points, int pointCount, int maxVertexCount)
        {
            if (pointCount < 4)
            {
                return null;
            }

            Vector3 origin = points[0];
            int clampedMaxCount = b3ClampInt(maxVertexCount, 4, B3_MAX_HULL_VERTICES);

            // Single allocation for all working memory.
            B3HullWorkSizes sizes = b3ComputeHullWorkSizes(pointCount, clampedMaxCount);

            B3HullBuilder builder = new B3HullBuilder();
            b3HullBuilder_Init(builder, sizes);

            Vector3[] shiftedPoints = new Vector3[pointCount];

            bool ok = b3HullBuilder_Construct(builder, points, pointCount, clampedMaxCount, origin, shiftedPoints);
            if (ok == false)
            {
                return null;
            }

            if (builder.finalVertexCount > B3_MAX_HULL_VERTICES)
            {
                b3Log($"hull final vertex count of {builder.finalVertexCount} exceeds limit of {B3_MAX_HULL_VERTICES}");
                return null;
            }

            if (builder.finalFaceCount > B3_MAX_HULL_FACES)
            {
                b3Log($"hull final face count of {builder.finalFaceCount} exceeds limit of {B3_MAX_HULL_FACES}");
                return null;
            }

            int maxHalfEdgeCount = 2 * B3_MAX_HULL_EDGES;
            if (builder.finalHalfEdgeCount > maxHalfEdgeCount)
            {
                b3Log($"hull final half edge count of {builder.finalHalfEdgeCount} exceeds limit of {maxHalfEdgeCount}");
                return null;
            }

            // Walk lists into temp arrays bounded by B3_HULL_MAX_COUNT, stamping finalIndex on each node so
            // the resolution pass below is O(E + F) instead of O(E^2 + F^2).
            B3FixedArray256<B3QHVertex> tempVertices = default;
            int vertexCount = 0;
            for (B3QHListNode node = builder.vertexList.link.next; node != builder.vertexList.link; node = node.next)
            {
                B3_ASSERT(vertexCount < B3_HULL_MAX_COUNT);

                B3QHVertex vertex = (B3QHVertex)node;
                vertex.finalIndex = vertexCount;
                tempVertices[vertexCount++] = vertex;
            }

            // Collect edges in twin-paired order (i, i+1) by stamping each pair as we discover it.
            B3FixedArray256<B3QHFace> tempFaces = default;
            B3FixedArray256<B3QHHalfEdge> tempEdges = default;
            int faceCount = 0;
            int edgeCount = 0;

            for (B3QHListNode faceNode = builder.faceList.link.next; faceNode != builder.faceList.link; faceNode = faceNode.next)
            {
                B3_ASSERT(faceCount < B3_HULL_MAX_COUNT);

                B3QHFace face = (B3QHFace)faceNode;
                face.finalIndex = faceCount;
                tempFaces[faceCount++] = face;

                B3QHHalfEdge edge = face.edge;
                do
                {
                    if (edge.finalIndex < 0)
                    {
                        B3_ASSERT(edgeCount + 1 < B3_HULL_MAX_COUNT);

                        edge.finalIndex = edgeCount;
                        tempEdges[edgeCount++] = edge;
                        edge.twin.finalIndex = edgeCount;
                        tempEdges[edgeCount++] = edge.twin;
                    }
                    edge = edge.next;
                }
                while (edge != face.edge);
            }

            int soaVertexCount = b3GetHullSoaStride(vertexCount);
            int soaNormalCount = b3GetHullSoaStride(faceCount);

            // Allocate the hull. Arrays hang off the end.
            B3HullData hull = new B3HullData
            {
                version = B3_HULL_VERSION,
                vertices = new B3HullVertex[vertexCount],
                points = new Vector3[vertexCount],
                edges = new B3HullHalfEdge[edgeCount],
                planes = new B3Plane[faceCount],
                faces = new B3HullFace[faceCount],
                soaVertices = new float[3 * soaVertexCount],
                soaNormals = new float[3 * soaNormalCount],
                edgeCosines = new float[edgeCount / 2],
            };

            hull.vertexCount = vertexCount;
            hull.edgeCount = edgeCount;
            hull.faceCount = faceCount;

            hull.byteCount = b3GetHullByteCount(vertexCount, edgeCount, faceCount);

            Span<B3HullVertex> vertices = b3GetHullVertices(hull);
            Span<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            Span<B3HullFace> faces = hull.faces;
            Span<Vector3> finalPoints = b3GetHullPoints(hull);
            Span<B3Plane> planes = b3GetHullPlanes(hull);
            Span<float> soaVertices = b3GetHullSoaVertices(hull);
            Span<float> soaNormals = b3GetHullSoaNormals(hull);

            Span<float> vx = soaVertices;
            Span<float> vy = vx[soaVertexCount..];
            Span<float> vz = vy[soaVertexCount..];

            for (int index = 0; index < vertexCount; ++index)
            {
                vertices[index].edge = 0;
                Vector3 p = tempVertices[index].position;
                finalPoints[index] = p;

                vx[index] = p.X;
                vy[index] = p.Y;
                vz[index] = p.Z;
            }

            for (int index = vertexCount; index < soaVertexCount; ++index)
            {
                vx[index] = vx[0];
                vy[index] = vy[0];
                vz[index] = vz[0];
            }

            for (int index = 0; index < edgeCount; ++index)
            {
                B3QHHalfEdge edge = tempEdges[index];
                B3_ASSERT(0 <= edge.next.finalIndex && edge.next.finalIndex <= 255);
                B3_ASSERT(0 <= edge.twin.finalIndex && edge.twin.finalIndex <= 255);
                B3_ASSERT(0 <= edge.face.finalIndex && edge.face.finalIndex <= 255);
                B3_ASSERT(0 <= edge.origin.finalIndex && edge.origin.finalIndex <= 255);

                edges[index].next = (byte)edge.next.finalIndex;
                edges[index].twin = (byte)edge.twin.finalIndex;
                edges[index].face = (byte)edge.face.finalIndex;
                edges[index].origin = (byte)edge.origin.finalIndex;

                vertices[edge.origin.finalIndex].edge = (byte)index;
            }

            Span<float> nx = soaNormals;
            Span<float> ny = nx[soaNormalCount..];
            Span<float> nz = ny[soaNormalCount..];

            for (int index = 0; index < faceCount; ++index)
            {
                B3QHFace face = tempFaces[index];
                B3_ASSERT(0 <= face.edge.finalIndex && face.edge.finalIndex <= 255);

                faces[index].edge = (byte)face.edge.finalIndex;
                planes[index] = face.plane;

                Vector3 n = face.plane.normal;
                nx[index] = n.X;
                ny[index] = n.Y;
                nz[index] = n.Z;
            }

            for (int index = faceCount; index < soaNormalCount; ++index)
            {
                nx[index] = 0.0f;
                ny[index] = 0.0f;
                nz[index] = 0.0f;
            }

            // All builder pointers are dead from here on.

            b3UpdateHullEdgeCosines(hull);

            b3UpdateHullBounds(hull);
            bool success = b3UpdateHullBulkProperties(hull);
            if (success == false)
            {
                b3DestroyHull(hull);
                return null;
            }

            if (b3IsValidHull(hull) == false)
            {
                b3DestroyHull(hull);
                return null;
            }

            hull.hash = 0;
            hull.hash = b3HashHull(hull);

            return hull;
        }

        /// <summary>
        /// Deep clone a hull.
        /// </summary>
        public static B3HullData b3CloneHull(B3HullData hull)
        {
            if (hull == null || b3IsValidHull(hull) == false)
            {
                return null;
            }

            return b3CopyHull(hull);
        }

        public static ulong b3HashHullData(B3HullData hull)
        {
            return hull.hash;
        }

        public static bool b3CompareHullData(B3HullData hull1, B3HullData hull2)
        {
            return b3CompareHulls(hull1, hull2);
        }

        /// <summary>
        /// Clone and transform a hull. Supports non-uniform and mirroring scale.
        /// </summary>
        public static B3HullData b3CloneAndTransformHull(B3HullData original, B3Transform transform, Vector3 scale)
        {
            if (original == null || b3IsValidHull(original) == false)
            {
                return null;
            }

            B3HullData hull = b3CopyHull(original);

            Vector3 safeScale = b3SafeScale(scale);

            Span<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<B3HullFace> faces = b3GetHullFaces(hull);
            int faceCount = hull.faceCount;
            int vertexCount = hull.vertexCount;

            if (safeScale.X * safeScale.Y * safeScale.Z < 0.0f)
            {
                // Reflected: reverse edge winding for each face.
                for (int i = 0; i < faceCount; ++i)
                {
                    ref readonly B3HullFace face = ref faces[i];

                    int startEdgeIndex = face.edge;
                    int currentEdgeIndex = startEdgeIndex;
                    int prevEdgeIndex = B3_NULL_INDEX;

                    do
                    {
                        ref B3HullHalfEdge edge = ref edges[currentEdgeIndex];

                        if (edge.next == startEdgeIndex)
                        {
                            prevEdgeIndex = currentEdgeIndex;
                            break;
                        }

                        currentEdgeIndex = edge.next;
                    }
                    while (currentEdgeIndex != startEdgeIndex);

                    B3_ASSERT(prevEdgeIndex != B3_NULL_INDEX);

                    currentEdgeIndex = startEdgeIndex;

                    do
                    {
                        ref B3HullHalfEdge edge = ref edges[currentEdgeIndex];
                        byte nextIndex = edge.next;
                        edge.next = (byte)prevEdgeIndex;

                        if (currentEdgeIndex < edge.twin)
                        {
                            ref B3HullHalfEdge twin = ref edges[edge.twin];
                            (edge.origin, twin.origin) = (twin.origin, edge.origin);
                        }

                        prevEdgeIndex = currentEdgeIndex;
                        currentEdgeIndex = nextIndex;
                    }
                    while (currentEdgeIndex != startEdgeIndex);
                }

                Span<B3HullVertex> vertices = b3GetHullVertices(hull);

                for (int i = 0; i < vertexCount; ++i)
                {
                    ref B3HullVertex vertex = ref vertices[i];
                    ref readonly B3HullHalfEdge edge = ref edges[vertex.edge];
                    vertex.edge = edge.twin;
                }
            }

            B3Matrix3 matrix = b3MakeMatrixFromQuat(transform.q);
            Span<Vector3> points = b3GetHullPoints(hull);

            int soaVertexCount = b3GetHullSoaStride(vertexCount);
            Span<float> vx = b3GetHullSoaVertices(hull);
            Span<float> vy = vx[soaVertexCount..];
            Span<float> vz = vy[soaVertexCount..];

            for (int i = 0; i < vertexCount; ++i)
            {
                Vector3 p = b3Add(b3MulMV(matrix, b3Mul(safeScale, points[i])), transform.p);
                points[i] = p;
                vx[i] = p.X;
                vy[i] = p.Y;
                vz[i] = p.Z;
            }

            for (int i = vertexCount; i < soaVertexCount; ++i)
            {
                vx[i] = vx[0];
                vy[i] = vy[0];
                vz[i] = vz[0];
            }

            Span<B3Plane> planes = b3GetHullPlanes(hull);
            int soaNormalCount = b3GetHullSoaStride(faceCount);
            Span<float> nx = b3GetHullSoaNormals(hull);
            Span<float> ny = nx[soaNormalCount..];
            Span<float> nz = ny[soaNormalCount..];

            for (int i = 0; i < faceCount; ++i)
            {
                int count = 0;
                Vector3 centroid = b3Vec3_zero;
                Vector3 normal = b3Vec3_zero;

                ref readonly B3HullFace face = ref faces[i];
                byte startEdgeIndex = face.edge;
                byte currentEdgeIndex = startEdgeIndex;

                ref readonly B3HullHalfEdge startEdge = ref edges[currentEdgeIndex];
                B3_ASSERT(startEdge.face == i);
                B3_ASSERT(startEdge.origin < vertexCount);

                Vector3 origin = points[startEdge.origin];

                do
                {
                    ref B3HullHalfEdge edge = ref edges[currentEdgeIndex];
                    ref B3HullHalfEdge twin = ref edges[edge.twin];
                    B3_ASSERT(twin.twin == currentEdgeIndex);

                    Vector3 v1 = b3Sub(points[edge.origin], origin);
                    Vector3 v2 = b3Sub(points[twin.origin], origin);

                    count++;
                    centroid = b3Add(centroid, v1);
                    normal.X += (v1.Y - v2.Y) * (v1.Z + v2.Z);
                    normal.Y += (v1.Z - v2.Z) * (v1.X + v2.X);
                    normal.Z += (v1.X - v2.X) * (v1.Y + v2.Y);

                    currentEdgeIndex = edge.next;
                }
                while (currentEdgeIndex != startEdgeIndex);

                B3_ASSERT(count > 0);
                centroid = b3MulSV(1.0f / count, centroid);
                centroid = b3Add(centroid, origin);

                float area = b3Length(normal);
                B3_ASSERT(area > 0.0f);
                normal = b3MulSV(1.0f / area, normal);

                planes[i] = b3MakePlaneFromNormalAndPoint(normal, centroid);

                nx[i] = normal.X;
                ny[i] = normal.Y;
                nz[i] = normal.Z;
            }

            for (int i = faceCount; i < soaNormalCount; ++i)
            {
                nx[i] = 0.0f;
                ny[i] = 0.0f;
                nz[i] = 0.0f;
            }

            b3UpdateHullEdgeCosines(hull);

            b3UpdateHullBounds(hull);
            bool success = b3UpdateHullBulkProperties(hull);
            if (success == false)
            {
                b3Free(hull);
                return null;
            }

            // Must ensure the hash is 0 so it doesn't contribute to itself.
            hull.hash = 0;
            hull.hash = b3HashHull(hull);

            B3_VALIDATE(b3IsValidHull(hull));

            return hull;
        }

        /// <summary>
        /// Destroy a hull. NULL is ignored.
        /// </summary>
        public static void b3DestroyHull(B3HullData hull)
        {
            if (hull == null)
            {
                return;
            }

            b3Free(hull);
        }

        /// <summary>
        /// Compute mass properties of a hull
        /// </summary>
        public static B3MassData b3ComputeHullMass(B3HullData shape, float density)
        {
            B3MassData @out = default;
            @out.mass = density * shape.volume;
            @out.center = shape.center;

            // Inertia about the center of mass
            @out.inertia = b3MulSM(density, shape.centralInertia);
            return @out;
        }

        /// <summary>
        /// Compute the bounding box of a transformed hull
        /// </summary>
        public static B3AABB b3ComputeHullAABB(B3HullData shape, B3Transform transform)
        {
            return b3AABB_Transform(transform, shape.aabb);
        }

        public static B3AABB b3ComputeSweptHullAABB(B3HullData shape, B3Transform xf1, B3Transform xf2)
        {
            B3AABB aabb1 = b3AABB_Transform(xf1, shape.aabb);
            B3AABB aabb2 = b3AABB_Transform(xf2, shape.aabb);
            return b3AABB_Union(aabb1, aabb2);
        }

        /// <summary>
        /// Overlap shape versus hull
        /// </summary>
        public static bool b3OverlapHull(B3HullData shape, B3Transform shapeTransform, in B3ShapeProxy proxy)
        {
            ReadOnlySpan<Vector3> points = b3GetHullPoints(shape);

            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(points, shape.vertexCount, 0.0f);
            input.proxyB = proxy;
            input.transform = b3InvMulTransforms(shapeTransform, b3Transform_identity);
            input.useRadii = true;

            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
            return output.distance < B3_OVERLAP_SLOP;
        }

        /// <summary>
        /// Ray cast versus hull shape in local space. A zero length ray is a point query. Initial overlap
        /// reports a hit at the ray origin with zero fraction and zero normal.
        /// </summary>
        public static B3CastOutput b3RayCastHull(B3HullData shape, in B3RayCastInput input)
        {
            B3_ASSERT(b3IsValidRay(input));
            B3CastOutput output = default;

            float lower = 0.0f;
            float upper = input.maxFraction;
            int bestFace = B3_NULL_INDEX;

            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(shape);

            for (int faceIndex = 0; faceIndex < shape.faceCount; ++faceIndex)
            {
                B3Plane plane = planes[faceIndex];

                float distance = plane.offset - b3Dot(plane.normal, input.origin);
                float denominator = b3Dot(plane.normal, input.translation);

                if (denominator == 0.0f)
                {
                    if (distance < 0.0f)
                    {
                        return output;
                    }
                }
                else
                {
                    float fraction = distance / denominator;

                    if (denominator < 0.0f)
                    {
                        if (fraction > lower)
                        {
                            bestFace = faceIndex;
                            lower = fraction;
                        }
                    }
                    else
                    {
                        if (fraction < upper)
                        {
                            upper = fraction;
                        }
                    }

                    if (upper < lower)
                    {
                        return output;
                    }
                }
            }

            if (bestFace >= 0)
            {
                output.point = b3Add(input.origin, b3MulSV(lower, input.translation));
                output.normal = planes[bestFace].normal;
                output.fraction = lower;
                output.hit = true;
            }
            else
            {
                output.point = input.origin;
                output.hit = true;
            }

            return output;
        }

        /// <summary>
        /// Shape cast versus a hull. Initial overlap is treated as a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCastHull(B3HullData shape, in B3ShapeCastInput input)
        {
            ReadOnlySpan<Vector3> points = b3GetHullPoints(shape);

            B3ShapeCastPairInput pairInput = default;
            pairInput.proxyA = new B3ShapeProxy(points, shape.vertexCount, 0.0f);
            pairInput.proxyB = input.proxy;
            pairInput.transform = b3Transform_identity;
            pairInput.translationB = input.translation;
            pairInput.maxFraction = input.maxFraction;
            pairInput.canEncroach = input.canEncroach;

            B3CastOutput output = b3ShapeCast(pairInput);
            return output;
        }

        public static int b3CollideMoverAndHull(ref B3PlaneResult result, B3HullData shape, in B3Capsule mover)
        {
            ReadOnlySpan<Vector3> points = b3GetHullPoints(shape);
            B3DistanceInput distanceInput = default;
            distanceInput.proxyA = new B3ShapeProxy(points, shape.vertexCount, 0.0f);
            distanceInput.proxyB = new B3ShapeProxy(b3GetCapsulePoints(mover), 2, mover.radius);
            distanceInput.transform = b3Transform_identity;
            distanceInput.useRadii = false;

            float totalRadius = mover.radius;

            B3SimplexCache cache = default;
            B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);

            if (distanceOutput.distance == 0.0f)
            {
                // I could handle deep overlap on hulls, but there is no reasonable solution for
                // deep overlap on meshes. So if someone converted a hull to a mesh there would be
                // different behavior. So I think there is not a good reason to handle deep overlap
                // on hulls.
                return 0;
            }

            if (distanceOutput.distance <= totalRadius)
            {
                B3Plane plane = new B3Plane { normal = distanceOutput.normal, offset = totalRadius - distanceOutput.distance };
                result = new B3PlaneResult { plane = plane, point = distanceOutput.pointA };
                return 1;
            }

            return 0;
        }

        public static B3ShapeExtent b3ComputeHullExtent(B3HullData hull, Vector3 origin)
        {
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);

            B3ShapeExtent extent = default;
            extent.minExtent = hull.innerRadius;
            extent.maxExtent = b3Vec3_zero;
            for (int index = 0; index < hull.vertexCount; ++index)
            {
                Vector3 point = points[index];
                extent.maxExtent = b3Max(extent.maxExtent, b3Abs(b3Sub(point, origin)));
            }

            return extent;
        }

        public static float b3ComputeHullProjectedArea(B3HullData hull, Vector3 direction)
        {
            float area = 0.0f;

            int faceCount = hull.faceCount;
            ReadOnlySpan<B3HullFace> hullFaces = b3GetHullFaces(hull);
            ReadOnlySpan<B3HullHalfEdge> hullEdges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hull);

            for (int i = 0; i < faceCount; ++i)
            {
                ref readonly B3HullFace face = ref hullFaces[i];

                int baseEdge = face.edge;
                ref readonly B3HullHalfEdge edge = ref hullEdges[baseEdge];
                Vector3 p1 = hullPoints[edge.origin];

                int edgeIndex = edge.next;
                edge = ref hullEdges[edgeIndex];
                Vector3 p2 = hullPoints[edge.origin];

                edgeIndex = edge.next;

                do
                {
                    edge = ref hullEdges[edgeIndex];
                    Vector3 p3 = hullPoints[edge.origin];

                    Vector3 e1 = b3Sub(p2, p1);
                    Vector3 e2 = b3Sub(p3, p1);
                    Vector3 n = b3Cross(e1, e2);
                    float a = b3Dot(n, direction);
                    area += b3MaxFloat(a, 0.0f);

                    p2 = p3;
                    edgeIndex = edge.next;
                }
                while (edgeIndex != baseEdge);
            }

            return 0.5f * area;
        }

        /// <summary>
        /// Make a transformed box as a hull. Do not call b3DestroyHull on this.
        /// @param hx, hy, hz positive half widths
        /// @param transform local transform of box
        /// </summary>
        public static B3BoxHull b3MakeTransformedBoxHull(float hx, float hy, float hz, B3Transform transform)
        {
            B3_ASSERT(b3IsValidTransform(transform));

            B3BoxHull boxHull = s_boxHull.Clone();

            float minH = 0.2f * B3_LINEAR_SLOP;
            Vector3 h = b3Max(new Vector3(minH, minH, minH), new Vector3(hx, hy, hz));

            boxHull.@base.aabb = b3AABB_Transform(transform, new B3AABB { lowerBound = b3Neg(h), upperBound = h });
            boxHull.@base.surfaceArea = 8.0f * (h.X * h.Y + h.X * h.Z + h.Y * h.Z);
            boxHull.@base.volume = 8.0f * h.X * h.Y * h.Z;
            boxHull.@base.innerRadius = b3MinFloat(h.X, b3MinFloat(h.Y, h.Z));
            boxHull.@base.center = transform.p;

            B3Matrix3 boxInertia = b3BoxInertia(boxHull.@base.volume, b3Neg(h), h);
            boxHull.@base.centralInertia = b3RotateInertia(transform.q, boxInertia);

            Vector3 lower = b3Neg(h);
            Vector3 upper = h;

            boxHull.boxPlanes[0] = b3TransformPlane(transform, b3MakePlaneFromNormalAndPoint(b3Neg(b3Vec3_axisX), lower));
            boxHull.boxPlanes[1] = b3TransformPlane(transform, b3MakePlaneFromNormalAndPoint(b3Vec3_axisX, upper));
            boxHull.boxPlanes[2] = b3TransformPlane(transform, b3MakePlaneFromNormalAndPoint(b3Neg(b3Vec3_axisY), lower));
            boxHull.boxPlanes[3] = b3TransformPlane(transform, b3MakePlaneFromNormalAndPoint(b3Vec3_axisY, upper));
            boxHull.boxPlanes[4] = b3TransformPlane(transform, b3MakePlaneFromNormalAndPoint(b3Neg(b3Vec3_axisZ), lower));
            boxHull.boxPlanes[5] = b3TransformPlane(transform, b3MakePlaneFromNormalAndPoint(b3Vec3_axisZ, upper));

            boxHull.boxPoints[0] = b3TransformPoint(transform, new Vector3(h.X, h.Y, h.Z));
            boxHull.boxPoints[1] = b3TransformPoint(transform, new Vector3(-h.X, h.Y, h.Z));
            boxHull.boxPoints[2] = b3TransformPoint(transform, new Vector3(-h.X, -h.Y, h.Z));
            boxHull.boxPoints[3] = b3TransformPoint(transform, new Vector3(h.X, -h.Y, h.Z));
            boxHull.boxPoints[4] = b3TransformPoint(transform, new Vector3(h.X, h.Y, -h.Z));
            boxHull.boxPoints[5] = b3TransformPoint(transform, new Vector3(-h.X, h.Y, -h.Z));
            boxHull.boxPoints[6] = b3TransformPoint(transform, new Vector3(-h.X, -h.Y, -h.Z));
            boxHull.boxPoints[7] = b3TransformPoint(transform, new Vector3(h.X, -h.Y, -h.Z));

            // SOA
            boxHull.vx[0] = boxHull.boxPoints[0].X;
            boxHull.vx[1] = boxHull.boxPoints[1].X;
            boxHull.vx[2] = boxHull.boxPoints[2].X;
            boxHull.vx[3] = boxHull.boxPoints[3].X;
            boxHull.vx[4] = boxHull.boxPoints[4].X;
            boxHull.vx[5] = boxHull.boxPoints[5].X;
            boxHull.vx[6] = boxHull.boxPoints[6].X;
            boxHull.vx[7] = boxHull.boxPoints[7].X;

            boxHull.vy[0] = boxHull.boxPoints[0].Y;
            boxHull.vy[1] = boxHull.boxPoints[1].Y;
            boxHull.vy[2] = boxHull.boxPoints[2].Y;
            boxHull.vy[3] = boxHull.boxPoints[3].Y;
            boxHull.vy[4] = boxHull.boxPoints[4].Y;
            boxHull.vy[5] = boxHull.boxPoints[5].Y;
            boxHull.vy[6] = boxHull.boxPoints[6].Y;
            boxHull.vy[7] = boxHull.boxPoints[7].Y;

            boxHull.vz[0] = boxHull.boxPoints[0].Z;
            boxHull.vz[1] = boxHull.boxPoints[1].Z;
            boxHull.vz[2] = boxHull.boxPoints[2].Z;
            boxHull.vz[3] = boxHull.boxPoints[3].Z;
            boxHull.vz[4] = boxHull.boxPoints[4].Z;
            boxHull.vz[5] = boxHull.boxPoints[5].Z;
            boxHull.vz[6] = boxHull.boxPoints[6].Z;
            boxHull.vz[7] = boxHull.boxPoints[7].Z;

            boxHull.nx[0] = boxHull.boxPlanes[0].normal.X;
            boxHull.nx[1] = boxHull.boxPlanes[1].normal.X;
            boxHull.nx[2] = boxHull.boxPlanes[2].normal.X;
            boxHull.nx[3] = boxHull.boxPlanes[3].normal.X;
            boxHull.nx[4] = boxHull.boxPlanes[4].normal.X;
            boxHull.nx[5] = boxHull.boxPlanes[5].normal.X;
            boxHull.nx[6] = 0.0f;
            boxHull.nx[7] = 0.0f;

            boxHull.ny[0] = boxHull.boxPlanes[0].normal.Y;
            boxHull.ny[1] = boxHull.boxPlanes[1].normal.Y;
            boxHull.ny[2] = boxHull.boxPlanes[2].normal.Y;
            boxHull.ny[3] = boxHull.boxPlanes[3].normal.Y;
            boxHull.ny[4] = boxHull.boxPlanes[4].normal.Y;
            boxHull.ny[5] = boxHull.boxPlanes[5].normal.Y;
            boxHull.ny[6] = 0.0f;
            boxHull.ny[7] = 0.0f;

            boxHull.nz[0] = boxHull.boxPlanes[0].normal.Z;
            boxHull.nz[1] = boxHull.boxPlanes[1].normal.Z;
            boxHull.nz[2] = boxHull.boxPlanes[2].normal.Z;
            boxHull.nz[3] = boxHull.boxPlanes[3].normal.Z;
            boxHull.nz[4] = boxHull.boxPlanes[4].normal.Z;
            boxHull.nz[5] = boxHull.boxPlanes[5].normal.Z;
            boxHull.nz[6] = 0.0f;
            boxHull.nz[7] = 0.0f;

            // Must ensure the hash is 0 so it doesn't contribute to itself.
            boxHull.@base.hash = 0;
            boxHull.@base.hash = b3HashHull(boxHull.@base);

            return boxHull;
        }

        /// <summary>
        /// Make a cube as a hull. Do not call b3DestroyHull on this.
        /// </summary>
        public static B3BoxHull b3MakeCubeHull(float halfWidth)
        {
            return b3MakeBoxHull(halfWidth, halfWidth, halfWidth);
        }

        /// <summary>
        /// Make an offset box as a hull. Do not call b3DestroyHull on this.
        /// </summary>
        public static B3BoxHull b3MakeOffsetBoxHull(float hx, float hy, float hz, Vector3 offset)
        {
            B3Transform transform = new B3Transform { p = offset, q = b3Quat_identity };
            return b3MakeTransformedBoxHull(hx, hy, hz, transform);
        }

        /// <summary>
        /// Make a box as a hull. Do not call b3DestroyHull on this.
        /// </summary>
        public static B3BoxHull b3MakeBoxHull(float hx, float hy, float hz)
        {
            return b3MakeTransformedBoxHull(hx, hy, hz, b3Transform_identity);
        }

        /// <summary>
        /// This takes a box with a transform and post scale and converts it into a box with the post scale
        /// resolved with new half-widths and transform. This accepts non-uniform and negative scale.
        /// This is approximate if there is shear.
        /// @param halfWidths [in/out] the box half widths
        /// @param transform [in/out] the box transform with rotation and translation
        /// @param postScale the post scale being applied to the box after the transform
        /// @param minHalfWidth the minimum half width after scale is applied
        /// </summary>
        public static void b3ScaleBox(ref Vector3 halfWidths, ref B3Transform transform, Vector3 postScale, float minHalfWidth)
        {
            B3_ASSERT(b3IsValidFloat(minHalfWidth) && minHalfWidth > 0.0f);

            B3Quat q = transform.q;

            if (postScale.X < 0.0f || postScale.Y < 0.0f || postScale.Z < 0.0f)
            {
                // todo this might be unnecessary if rotation is identity
                // todo compare with polar decomposition (much more expensive)
                B3Matrix3 m = b3MakeMatrixFromQuat(q);
                m.cx.X *= postScale.X;
                m.cy.X *= postScale.X;
                m.cz.X *= postScale.X;
                m.cx.Y *= postScale.Y;
                m.cy.Y *= postScale.Y;
                m.cz.Y *= postScale.Y;
                m.cx.Z *= postScale.Z;
                m.cy.Z *= postScale.Z;
                m.cz.Z *= postScale.Z;
                m.cx = b3Normalize(m.cx);
                m.cy = b3Normalize(m.cy);
                m.cz = b3Normalize(m.cz);
                m.cx = postScale.X < 0.0f ? b3Neg(m.cx) : m.cx;
                m.cy = postScale.Y < 0.0f ? b3Neg(m.cy) : m.cy;
                m.cz = postScale.Z < 0.0f ? b3Neg(m.cz) : m.cz;
                q = b3MakeQuatFromMatrix(m);
            }

            Vector3 absScale = b3Abs(postScale);

            Vector3 h = halfWidths;
            Vector3 p1 = b3Mul(absScale, b3RotateVector(q, b3Neg(h)));
            Vector3 p2 = b3Mul(absScale, b3RotateVector(q, h));

            Vector3 localP1 = b3InvRotateVector(q, p1);
            Vector3 localP2 = b3InvRotateVector(q, p2);

            Vector3 lower = b3Min(localP1, localP2);
            Vector3 upper = b3Max(localP1, localP2);

            Vector3 scaledHalfWidth = b3MulSV(0.5f, b3Sub(upper, lower));

            Vector3 mLimit = new Vector3(minHalfWidth, minHalfWidth, minHalfWidth);
            halfWidths = b3Max(scaledHalfWidth, mLimit);
            transform.p = b3Mul(postScale, transform.p);
            transform.q = q;
        }

        /// <summary>
        /// This makes a transformed box hull with post scaling. This is useful for boxes that are scaled in
        /// a level editor. Such scaling can have reflection and shear. In the case of shear the result
        /// may be approximate. If you need to support shear consider using b3CreateHull.
        /// Do not call b3DestroyHull on this.
        /// @param halfWidths positive half widths
        /// @param transform local transform of box
        /// @param postScale scale applied after the transform, may be negative
        /// </summary>
        public static B3BoxHull b3MakeScaledBoxHull(Vector3 halfWidths, B3Transform transform, Vector3 postScale)
        {
            B3_ASSERT(b3IsValidTransform(transform));

            Vector3 h = halfWidths;
            B3Transform xf = transform;
            b3ScaleBox(ref h, ref xf, postScale, 4.0f * B3_LINEAR_SLOP);
            return b3MakeTransformedBoxHull(h.X, h.Y, h.Z, xf);
        }

        /// <summary>
        /// cross(b - a, c - a)
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Cross2D(Vector2 a, Vector2 b, Vector2 c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }

        /// <summary>
        /// Simplify a 2D hull. Used internally for contact manifold simplification. Here for testing.
        /// </summary>
        public static int b3SimplifyHull2D(Span<B3Point2D> hull, int count1, int target)
        {
            B3_ASSERT(target >= 3);

            if (count1 <= 3)
            {
                return count1;
            }

            float linearSlop = B3_LINEAR_SLOP;
            float areaTol = 0.25f * linearSlop * linearSlop;
            int count2 = count1;

            for (; ; )
            {
                float minArea = float.MaxValue;
                int minIndex = 0;

                for (int i = 0; i < count2; i++)
                {
                    int prev = (i + count2 - 1) % count2;
                    int next = (i + 1) % count2;
                    float area = b3Cross2D(hull[prev].p, hull[i].p, hull[next].p);
                    B3_VALIDATE(area >= -1.1920929e-07f);

                    if (area + areaTol < minArea)
                    {
                        minArea = area;
                        minIndex = i;
                    }
                }

                if (count2 <= 3 || (minArea > areaTol && count2 <= target))
                {
                    break;
                }

                count2 -= 1;
                if (minIndex < count2)
                {
                    b3MemCpy<B3Point2D>(hull[minIndex..], hull[(minIndex + 1)..], (count2 - minIndex));
                }
            }

            return count2;
        }

        /// <summary>
        /// Comparator for sorting points for the 2D hull.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsPoint2DLess(in B3Point2D a, in B3Point2D b)
        {
            if (a.p.X != b.p.X)
            {
                return a.p.X < b.p.X;
            }

            if (a.p.Y != b.p.Y)
            {
                return a.p.Y < b.p.Y;
            }

            return a.originalIndex < b.originalIndex;
        }

        /// <summary>
        /// Welds points that have been sorted O(n) time
        /// </summary>
        public static int b3Weld2D(Span<B3Point2D> pts, int count1)
        {
            if (count1 <= 1)
            {
                return count1;
            }

            float linearSlop = 0.25f * B3_LINEAR_SLOP;
            float tolSqr = linearSlop * linearSlop;

            int count2 = 1;
            int baseIndex = 0;
            for (int i = 1; i < count1; i++)
            {
                float distanceSqr = b3DistanceSquared2(pts[i].p, pts[baseIndex].p);
                if (distanceSqr < tolSqr)
                {
                    if (pts[i].originalIndex < pts[baseIndex].originalIndex)
                    {
                        pts[baseIndex] = pts[i];
                    }
                }
                else
                {
                    pts[count2] = pts[i];
                    baseIndex = count2;
                    count2 += 1;
                }
            }

            return count2;
        }

        /// <summary>
        /// Only merge points that line up exactly.
        /// </summary>
        public static int b3MergeExact2D(Span<B3Point2D> pts, int count1)
        {
            float separationTol = B3_LINEAR_SLOP;

            int count2 = 0;
            for (int i = 0; i < count1; i++)
            {
                B3Point2D point = pts[i];
                if (count2 > 0 && pts[count2 - 1].p.X == point.p.X && pts[count2 - 1].p.Y == point.p.Y)
                {
                    if (point.separation < pts[count2 - 1].separation - separationTol)
                    {
                        pts[count2 - 1] = point;
                    }
                }
                else
                {
                    pts[count2] = point;
                    count2 += 1;
                }
            }

            return count2;
        }

        /// <summary>
        /// Compute a 2D hull. Used internally for contact manifold simplification. Here for testing.
        /// </summary>
        public static int b3Hull2D(Span<B3Point2D> pts, int count, Span<B3Point2D> hull, int flags)
        {
            if (count <= 0)
            {
                return 0;
            }

            b3QuickSort<B3Point2D, B3Point2DLess>(pts, count);

            int count1 = 0;
            if ((flags & (int)B3Hull2DFlags.b3_hull2DExactMerge) != 0)
            {
                count1 = b3MergeExact2D(pts, count);
            }
            else
            {
                count1 = b3Weld2D(pts, count);
            }

            bool keepCollinear = (flags & (int)B3Hull2DFlags.b3_hull2DKeepCollinear) != 0;

            int count2 = 0;
            if (count1 <= 2)
            {
                for (int i = 0; i < count1; i++)
                {
                    hull[i] = pts[i];
                }

                count2 = count1;
            }
            else
            {
                for (int i = 0; i < count1; i++)
                {
                    while (count2 >= 2)
                    {
                        float area = b3Cross2D(hull[count2 - 2].p, hull[count2 - 1].p, pts[i].p);
                        if (area > 0.0f || (keepCollinear && area == 0.0f))
                        {
                            break;
                        }

                        count2 -= 1;
                    }

                    B3_VALIDATE(count2 < 2 * count1);
                    hull[count2] = pts[i];
                    count2 += 1;
                }

                int lowerCount = count2 + 1;
                int lowerIndex = count2 - 2;

                for (int i = count1 - 2; i >= 0; i--)
                {
                    if (lowerIndex >= 0 && hull[lowerIndex].p.X == pts[i].p.X && hull[lowerIndex].p.Y == pts[i].p.Y)
                    {
                        lowerIndex -= 1;
                        if (i > 0)
                        {
                            continue;
                        }
                    }

                    while (count2 >= lowerCount)
                    {
                        float area = b3Cross2D(hull[count2 - 2].p, hull[count2 - 1].p, pts[i].p);
                        if (area > 0.0f || (keepCollinear && area == 0.0f))
                        {
                            break;
                        }

                        count2 -= 1;
                    }

                    B3_VALIDATE(count2 < 2 * count1);
                    hull[count2] = pts[i];
                    count2 += 1;
                }

                B3_VALIDATE(hull[0].originalIndex == hull[count2 - 1].originalIndex);
                count2 -= 1;
            }

            B3_VALIDATE(count2 <= count1);

            if ((flags & (int)B3Hull2DFlags.b3_hull2DIndexOrder) != 0)
            {
                b3QuickSort<B3Point2D, B3OriginalIndexLess>(hull, count2);
            }

            return count2;
        }

        public static ulong b3HullMapByteCount(B3HullMap map)
        {
            return (ulong)b3HullMap_bucket_count(map) * 16;
        }

        /// <summary>
        /// The size of the hull in the C version
        /// </summary>
        private static int b3GetHullByteCount(int vertexCount, int edgeCount, int faceCount)
        {
            int soaVertexCount = b3GetHullSoaStride(vertexCount);
            int soaNormalCount = b3GetHullSoaStride(faceCount);
            ulong byteCount = 152 + b3AlignUp8((ulong)(vertexCount)) + b3AlignUp8((ulong)(12 * vertexCount)) + b3AlignUp8((ulong)(4 * edgeCount)) + b3AlignUp8((ulong)(16 * faceCount)) +
                              b3AlignUp8((ulong)(faceCount)) + b3AlignUp8((ulong)(12 * soaVertexCount)) + b3AlignUp8((ulong)(12 * soaNormalCount)) + b3AlignUp8((ulong)(4 * (edgeCount / 2)));
            return (int)byteCount;
        }
    }
}
