// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3Manifolds
    {
        /// <summary>
        /// For single point contact, such as sphere-sphere, sphere-capsule, sphere-triangle
        /// </summary>
        public static readonly B3FeaturePair b3FeaturePair_single = default;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint b3MakeFeatureId(B3FeaturePair pair)
        {
            return ((uint)pair.owner1 << 24) | ((uint)pair.index1 << 16) | ((uint)pair.owner2 << 8) | pair.index2;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3SeparatingAxis b3GetBestAxis(in B3AxisQuery query)
        {
            B3_VALIDATE(query.faceA.type == B3SeparatingFeature.b3_faceAxisA);
            B3_VALIDATE(query.edge.type == B3SeparatingFeature.b3_edgePairAxis);
            B3_VALIDATE(query.faceB.type == B3SeparatingFeature.b3_faceAxisB);

            if (query.faceA.separation > query.faceB.separation)
            {
                if (query.edge.separation > query.faceA.separation)
                {
                    return query.edge;
                }

                return query.faceA;
            }

            if (query.edge.separation > query.faceB.separation)
            {
                return query.edge;
            }

            return query.faceB;
        }

        /// <summary>
        /// This was extended to make the wedge shape get the correct incident face.
        /// Instead of looking directly for the most anti-parallel face, we first find the closest vertex (passed in).
        /// Then we look for all edges coming out of that vertex and look for the edge that is
        /// most perpendicular to the reference normal.
        /// Then from that edge, we select the adjacent face that is most anti-parallel to the reference normal.
        /// </summary>
        public static int b3FindIncidentFace(B3HullData hull, Vector3 refNormal, int vertexIndex)
        {
            B3_ASSERT(0 <= vertexIndex && vertexIndex < hull.vertexCount);

            ReadOnlySpan<B3HullVertex> vertices = b3GetHullVertices(hull);
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);

            int minEdgeIndex = -1;
            float minEdgeProjection = float.MaxValue;

            ref readonly B3HullVertex vertex = ref vertices[vertexIndex];
            B3_ASSERT(!Unsafe.IsNullRef(in vertex));

            int edgeIndex = vertex.edge;
            ref readonly B3HullHalfEdge edge = ref edges[edgeIndex];
            Vector3 edgeOrigin = points[edge.origin];
            B3_ASSERT(edge.origin == vertexIndex);

            do
            {
                ref readonly B3HullHalfEdge twin = ref edges[edge.twin];
                Vector3 twinOrigin = points[twin.origin];

                Vector3 axis = b3Normalize(b3Sub(twinOrigin, edgeOrigin));
                float edgeProjection = b3AbsFloat(b3Dot(axis, refNormal));
                if (edgeProjection < minEdgeProjection)
                {
                    minEdgeIndex = edgeIndex;
                    minEdgeProjection = edgeProjection;
                }

                edgeIndex = twin.next;
                edge = ref edges[edgeIndex];
                B3_ASSERT(edge.origin == vertexIndex);
            }
            while (!Unsafe.AreSame(in edge, in edges[vertex.edge]));
            B3_ASSERT(minEdgeIndex >= 0);

            ref readonly B3HullHalfEdge minEdge = ref edges[minEdgeIndex];
            int minFaceIndex1 = minEdge.face;
            B3Plane minPlane1 = planes[minFaceIndex1];

            ref readonly B3HullHalfEdge minTwin = ref edges[minEdge.twin];
            int minFaceIndex2 = minTwin.face;
            B3Plane minPlane2 = planes[minFaceIndex2];

            return b3Dot(minPlane1.normal, refNormal) < b3Dot(minPlane2.normal, refNormal) ? minFaceIndex1 : minFaceIndex2;
        }

        public static B3FeaturePair b3MakeFeaturePair(B3FeatureOwner owner1, int index1, B3FeatureOwner owner2, int index2)
        {
            B3_ASSERT(0 <= index1 && index1 <= 255);
            B3_ASSERT(0 <= index2 && index2 <= 255);

            B3FeaturePair pair = default;
            pair.index1 = (byte)index1;
            pair.owner1 = (byte)owner1;
            pair.index2 = (byte)index2;
            pair.owner2 = (byte)owner2;
            return pair;
        }

        /// <summary>
        /// This logic seems wrong but it is designed so that choosing
        /// face A or B as the reference face does not change the resulting
        /// feature pair. This way the contact impulses are persisted even
        /// if there is reference face flip-flop. This is verified in the
        /// HullAndHull sample using the b3SATCache with a manual feature
        /// specified such as b3_manualFaceAxisA.
        /// </summary>
        public static B3FeaturePair b3FlipPair(B3FeaturePair pair)
        {
            B3_ASSERT(pair.owner1 == 0 || pair.owner1 == 1);
            B3_ASSERT(pair.owner2 == 0 || pair.owner2 == 1);
            (pair.owner1, pair.owner2) = (pair.owner2, pair.owner1);
            pair.owner1 = (byte)(1 - pair.owner1);
            pair.owner2 = (byte)(1 - pair.owner2);
            (pair.index1, pair.index2) = (pair.index2, pair.index1);
            return pair;
        }

        public static bool b3ValidatePolygon(Span<B3ClipVertex> polygon, int count)
        {
            // Empty polygons are valid (we can clip away all points when re-constructing manifolds from cache)
            if (count == 0)
            {
                return true;
            }

            // Validate that incoming and outgoing edges match
            B3ClipVertex vertex1 = polygon[count - 1];
            for (int i = 0; i < count; ++i)
            {
                B3ClipVertex vertex2 = polygon[i];

                if (vertex1.pair.owner2 != vertex2.pair.owner1)
                {
                    return false;
                }

                if (vertex1.pair.index2 != vertex2.pair.index1)
                {
                    return false;
                }

                vertex1 = vertex2;
            }

            return true;
        }

        public static int b3ClipPolygon(Span<B3ClipVertex> @out, Span<B3ClipVertex> polygon, int count, B3Plane clipPlane, int edge, B3Plane refPlane)
        {
            B3_ASSERT(count >= 3);

            B3ClipVertex vertex1 = polygon[count - 1];
            float distance1 = b3PlaneSeparation(clipPlane, vertex1.position);
            int outCount = 0;

            for (int index = 0; index < count; ++index)
            {
                B3ClipVertex vertex2 = polygon[index];
                float distance2 = b3PlaneSeparation(clipPlane, vertex2.position);

                // Clip edge against plane (Sutherland-Hodgman clipping)
                if (distance1 <= 0.0f && distance2 <= 0.0f)
                {
                    // Both vertices are behind the plane - keep vertex2
                    @out[outCount] = vertex2;
                    outCount += 1;
                }
                else if (distance1 <= 0.0f && distance2 > 0.0f)
                {
                    // Vertex1 is behind of the plane, vertex2 is in front -> intersection point
                    float fraction = distance1 / (distance1 - distance2);
                    Vector3 position = b3MulAdd(vertex1.position, fraction, b3Sub(vertex2.position, vertex1.position));

                    // Keep intersection point and adjust outgoing edge
                    B3ClipVertex vertex = default;
                    vertex.position = position;
                    vertex.separation = b3PlaneSeparation(refPlane, position);
                    vertex.pair = vertex2.pair;
                    vertex.pair.owner2 = (byte)B3FeatureOwner.b3_featureShapeA;
                    vertex.pair.index2 = (byte)edge;
                    @out[outCount] = vertex;
                    outCount += 1;
                }
                else if (distance2 <= 0.0f && distance1 > 0.0f)
                {
                    // Vertex1 is in front, vertex2 is behind of the plane, -> intersection point
                    float fraction = distance1 / (distance1 - distance2);
                    Vector3 position = b3MulAdd(vertex1.position, fraction, b3Sub(vertex2.position, vertex1.position));

                    // Keep intersection point and adjust incoming edge
                    B3ClipVertex vertex = default;
                    vertex.position = position;
                    vertex.separation = b3PlaneSeparation(refPlane, position);
                    vertex.pair = vertex1.pair;
                    vertex.pair.owner1 = (byte)B3FeatureOwner.b3_featureShapeA;
                    vertex.pair.index1 = (byte)edge;
                    @out[outCount] = vertex;
                    outCount += 1;

                    // And also keep vertex2
                    @out[outCount] = vertex2;
                    outCount += 1;
                }

                // Keep vertex2 as starting vertex for next edge
                vertex1 = vertex2;
                distance1 = distance2;
            }

            B3_VALIDATE(b3ValidatePolygon(@out, outCount));

            return outCount;
        }
    }
}
