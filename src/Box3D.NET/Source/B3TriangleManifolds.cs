// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Manifolds;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3TriangleManifolds
    {
        /// <summary>
        /// Indexed by the 3-bit vertex mask
        /// </summary>
        public static B3TriangleFeature[] s_triangleFeatures = [B3TriangleFeature.b3_featureNone, B3TriangleFeature.b3_featureVertex1, B3TriangleFeature.b3_featureVertex2, B3TriangleFeature.b3_featureEdge1, B3TriangleFeature.b3_featureVertex3, B3TriangleFeature.b3_featureEdge3, B3TriangleFeature.b3_featureEdge2, B3TriangleFeature.b3_featureTriangleFace];
        public static B3AtomicInt b3_triangleConvexCalls = default;
        public static B3AtomicInt b3_triangleCacheHits = default;

        public static B3TriangleFeature b3GetTriangleFeature(in B3SimplexCache cache)
        {
            int count = cache.count;
            B3_ASSERT(0 < count && count < 4);

            // Bit i set means triangle vertex i participates in the simplex.
            int mask = 0;
            for (int i = 0; i < count; ++i)
            {
                B3_ASSERT(cache.indexA[i] < 3);
                mask |= 1 << cache.indexA[i];
            }

            return s_triangleFeatures[mask];
        }

        /// <summary>
        /// Collide a triangle and sphere. Normal points from triangle to sphere.
        /// </summary>
        public static void b3CollideTriangleAndSphere(ref B3LocalManifold manifold, int capacity, ReadOnlySpan<Vector3> triangleA,
            in B3Sphere sphereB)
        {
            manifold.pointCount = 0;

            if (capacity == 0)
            {
                return;
            }

            Vector3 center = sphereB.center;
            Vector3 v1 = triangleA[0];
            Vector3 v2 = triangleA[1];
            Vector3 v3 = triangleA[2];
            B3Plane plane = b3MakePlaneFromPoints(v1, v2, v3);

            float offset = b3PlaneSeparation(plane, center);
            if (offset < 0.0f)
            {
                // Cull back side collision
                return;
            }

            float radius = sphereB.radius;

            // Closest point on triangle to sphere center
            B3TrianglePoint closest = b3ClosestPointOnTriangle(v1, v2, v3, center);

            // Test separating axis
            float squaredDistance = b3DistanceSquared(closest.point, center);
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;
            float maxDistance = radius + speculativeDistance;
            if (squaredDistance > maxDistance * maxDistance)
            {
                return;
            }

            float distance = MathF.Sqrt(squaredDistance);

            // Normal points from triangle to sphere
            Vector3 normal = default;
            if (distance * distance > 1000.0f * FLT_MIN)
            {
                normal = b3MulSV(1.0f / distance, b3Sub(center, closest.point));
            }
            else
            {
                normal = b3Normalize(b3Cross(b3Sub(v2, v1), b3Sub(v3, v1)));
            }

            // contact point mid-way
            // p = 0.5 * (c + q) - 0.5 * r * n
            Vector3 contactPoint = b3MulSV(0.5f, b3Add(b3Sub(center, b3MulSV(radius, normal)), closest.point));

            manifold.normal = normal;
            manifold.pointCount = 1;
            manifold.feature = closest.feature;

            ref B3LocalManifoldPoint mp = ref manifold.points[0];
            mp.point = contactPoint;
            mp.separation = distance - radius;
            mp.pair = b3FeaturePair_single;
        }

        public static bool b3ClipSegmentToTriangleFace(Span<B3ClipVertex> segment, ReadOnlySpan<Vector3> points, B3Plane plane)
        {
            Vector3 vertex1 = points[2];
            for (int i = 0; i < 3; ++i)
            {
                Vector3 vertex2 = points[i];
                Vector3 tangent = b3Normalize(b3Sub(vertex2, vertex1));
                Vector3 binormal = b3Cross(tangent, plane.normal);

                B3Plane clipPlane = b3MakePlaneFromNormalAndPoint(binormal, vertex1);

                int vertexCount = 0;
                B3ClipVertex p1 = segment[0];
                B3ClipVertex p2 = segment[1];

                float distance1 = b3PlaneSeparation(clipPlane, p1.position);
                float distance2 = b3PlaneSeparation(clipPlane, p2.position);

                // If the points are behind the plane
                if (distance1 <= 0.0f)
                {
                    segment[vertexCount++] = p1;
                }
                if (distance2 <= 0.0f)
                {
                    segment[vertexCount++] = p2;
                }

                // If the points are on different sides of the plane
                if (distance1 > 0.0f != distance2 > 0.0f)
                {
                    // Find intersection point of edge and plane
                    float t = distance1 / (distance1 - distance2);
                    segment[vertexCount].position = b3Lerp(p1.position, p2.position, t);
                    segment[vertexCount].pair = distance1 > 0.0f ? p1.pair : p2.pair;
                    vertexCount++;
                }

                if (vertexCount != 2)
                {
                    return false;
                }

                vertex1 = vertex2;
            }

            return true;
        }

        public static B3SeparatingAxis b3QueryTriangleFaceAndCapsule(B3Plane plane, in B3Capsule capsule)
        {
            float separation1 = b3PlaneSeparation(plane, capsule.center1);
            float separation2 = b3PlaneSeparation(plane, capsule.center2);

            if (separation1 < separation2)
            {
                return new B3SeparatingAxis { normal = plane.normal, separation = separation1 };
            }

            return new B3SeparatingAxis { normal = plane.normal, separation = separation2, indexB = 1 };
        }

        public static B3SeparatingAxis b3QueryTriangleAndCapsuleEdges(ReadOnlySpan<Vector3> vertices, B3Plane plane, in B3Capsule capsule)
        {
            // Work in the local space of the capsule
            Vector3 p1 = capsule.center1;
            Vector3 p2 = capsule.center2;
            Vector3 capsuleEdge = b3Sub(p2, p1);

            // Find axis of minimum penetration
            Vector3 maxNormal = b3Vec3_zero;
            float maxSeparation = -float.MaxValue;
            int maxIndex1 = B3_NULL_INDEX;
            int maxIndex2 = B3_NULL_INDEX;
            float squaredTolerance = 0.005f * 0.005f;

            int edgeIndex = 2;
            float a = b3Dot(capsuleEdge, plane.normal);
            Vector3 v1 = vertices[2];
            for (int index = 0; index < 3; ++index)
            {
                Vector3 v2 = vertices[index];
                Vector3 triangleEdge = b3Sub(v2, v1);
                Vector3 sideNormal = b3Normalize(b3Cross(triangleEdge, plane.normal));

                // Pretend the triangle edge embeds a zero area face with a side normal. This
                // provides a way to find an edge-edge normal that points outward from
                // the triangle.
                float b = b3Dot(capsuleEdge, sideNormal);

                // Is the capsule edge parallel to the triangle edge? If so, face contact can handle it.
                if (a * a + b * b < squaredTolerance * b3LengthSquared(capsuleEdge))
                {
                    v1 = v2;
                    edgeIndex = index;
                    continue;
                }

                // Similar to hull vs hull (b3QueryEdgeDirections)
                Vector3 axis = default;
                if (a * b <= 0.0f)
                {
                    float t = b / (b - a);
                    axis = b3Lerp(sideNormal, plane.normal, t);
                }
                else
                {
                    float t = b / (a + b);
                    axis = b3Lerp(sideNormal, b3Neg(plane.normal), t);
                }

                B3_VALIDATE(b3LengthSquared(axis) > 1000.0f * 1.17549435e-38f);
                axis = b3Normalize(axis);
                float separation = b3Dot(axis, b3Sub(p1, v1));

                if (separation > maxSeparation)
                {
                    // Note: We don't exit early if we find a separating axis here since we want to
                    // find the best one for caching and account for the convex radius later.
                    maxNormal = axis;
                    maxSeparation = separation;
                    maxIndex1 = edgeIndex;
                    maxIndex2 = 0;
                }

                v1 = v2;
                edgeIndex = index;
            }

            // Save result
            return new B3SeparatingAxis
            {
                normal = maxNormal,
                separation = maxSeparation,
                indexA = maxIndex1,
                indexB = maxIndex2,
            };
        }

        public static void b3BuildTriangleAndCapsuleFaceContact(ref B3LocalManifold manifold, ReadOnlySpan<Vector3> triangle,
            B3Plane plane, in B3Capsule capsule)
        {
            B3_ASSERT(manifold.pointCount == 0);

            B3FixedArray2<B3ClipVertex> segment = default;
            segment[0].position = capsule.center1;
            segment[0].separation = 0.0f;
            segment[0].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 0, B3FeatureOwner.b3_featureShapeA, 0);
            segment[1].position = capsule.center2;
            segment[1].separation = 0.0f;
            segment[1].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 1, B3FeatureOwner.b3_featureShapeA, 1);

            bool havePoints = b3ClipSegmentToTriangleFace(segment, triangle, plane);
            if (havePoints == false)
            {
                return;
            }

            float radius = capsule.radius;
            float distance1 = b3PlaneSeparation(plane, segment[0].position);
            float distance2 = b3PlaneSeparation(plane, segment[1].position);

            float speculativeDistance = B3_SPECULATIVE_DISTANCE;
            if (distance1 > speculativeDistance + radius && distance2 > speculativeDistance + radius)
            {
                return;
            }

            // Average points. Half-way between capsule bottom and triangle plane.
            Vector3 point1 = b3MulSub(segment[0].position, 0.5f * (distance1 + capsule.radius), plane.normal);
            Vector3 point2 = b3MulSub(segment[1].position, 0.5f * (distance2 + capsule.radius), plane.normal);

            manifold.normal = plane.normal;
            manifold.feature = B3TriangleFeature.b3_featureTriangleFace;
            manifold.pointCount = 2;

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point1;
            pt.separation = distance1 - capsule.radius;
            pt.pair = segment[0].pair;

            pt = ref manifold.points[1];
            pt.point = point2;
            pt.separation = distance2 - capsule.radius;
            pt.pair = segment[1].pair;
        }

        public static void b3BuildTriangleAndCapsuleEdgeContact(ref B3LocalManifold manifold, ReadOnlySpan<Vector3> triangle,
            B3Plane plane, in B3Capsule capsule, B3SeparatingAxis query)
        {
            B3_ASSERT(0 <= query.indexA && query.indexA < 3);

            Vector3 p1 = capsule.center1;
            Vector3 p2 = capsule.center2;
            Vector3 capsuleEdge = b3Sub(p2, p1);

            ReadOnlySpan<Vector3> vs = triangle;

            Vector3 v1 = vs[query.indexA];
            Vector3 v2 = vs[(query.indexA + 1) % 3];
            Vector3 triangleEdge = b3Sub(v2, v1);

            Vector3 sideNormal = b3Normalize(b3Cross(triangleEdge, plane.normal));

            // Pretend the triangle edge embeds a zero area face with a side normal. This
            // provides a way to find an edge-edge normal that points outward from
            // the triangle.
            float a = b3Dot(capsuleEdge, plane.normal);
            float b = b3Dot(capsuleEdge, sideNormal);

            // Is the capsule edge parallel to the triangle edge? If so, face contact can handle it.
            float squaredTolerance = 0.005f * 0.005f;
            if (a * a + b * b < squaredTolerance * b3LengthSquared(capsuleEdge))
            {
                return;
            }

            // Similar to hull vs hull (b3QueryEdgeDirections)
            Vector3 normal = query.normal;
            B3SegmentDistanceResult result = b3LineDistance(v1, triangleEdge, p1, capsuleEdge);

            if (result.fraction1 < 0.0f || 1.0f < result.fraction1 || result.fraction2 < 0.0f || 1.0f < result.fraction2)
            {
                // closest point beyond end points
                return;
            }

            Vector3 point = b3Lerp(result.point1, b3MulSub(result.point2, capsule.radius, normal), 0.5f);
            float separation = b3Dot(normal, b3Sub(p1, v1));

            manifold.normal = normal;
            manifold.pointCount = 1;

            Span<B3TriangleFeature> edgesFeatures = [B3TriangleFeature.b3_featureEdge1, B3TriangleFeature.b3_featureEdge2, B3TriangleFeature.b3_featureEdge3];
            manifold.feature = edgesFeatures[query.indexA];

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = separation - capsule.radius;
            pt.pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, query.indexA, B3FeatureOwner.b3_featureShapeB, query.indexB);
        }

        /// <summary>
        /// Collide a triangle and capsule. Normal points from triangle to capsule.
        /// </summary>
        public static void b3CollideTriangleAndCapsule(ref B3LocalManifold manifold, int capacity, ReadOnlySpan<Vector3> triangleA,
            in B3Capsule capsuleB, ref B3SimplexCache cache)
        {
            manifold.pointCount = 0;

            if (capacity < 2)
            {
                return;
            }

            Vector3 v1 = triangleA[0];
            Vector3 v2 = triangleA[1];
            Vector3 v3 = triangleA[2];
            B3Plane plane = b3MakePlaneFromPoints(v1, v2, v3);
            Vector3 capsuleCenter = b3Lerp(capsuleB.center1, capsuleB.center2, 0.5f);

            float offset = b3PlaneSeparation(plane, capsuleCenter);
            if (offset < 0.0f)
            {
                // Cull back side collision
                return;
            }

            B3DistanceInput distanceInput = default;
            distanceInput.proxyA = new B3ShapeProxy(triangleA, 3, 0.0f);
            distanceInput.proxyB = new B3ShapeProxy(b3GetCapsulePoints(capsuleB), 2, 0.0f);
            distanceInput.transform = b3Transform_identity;
            distanceInput.useRadii = false;

            B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;
            float radius = capsuleB.radius;
            if (distanceOutput.distance > radius + speculativeDistance)
            {
                // Shapes are separated, persist the cache
                return;
            }

            if (distanceOutput.distance > 100.0f * FLT_EPSILON)
            {
                // Shallow penetration
                Vector3 delta = b3Normalize(b3Sub(distanceOutput.pointB, distanceOutput.pointA));

                // Try to create two contact points if closest points difference is nearly parallel to face normal
                float kTolerance = 0.2f;
                float cosAngle = b3AbsFloat(b3Dot(plane.normal, delta));
                if (cosAngle > kTolerance)
                {
                    // Clip capsule segment against side planes of reference face
                    B3FixedArray2<B3ClipVertex> segment = default;
                    segment[0].position = capsuleB.center1;
                    segment[0].separation = 0.0f;
                    segment[0].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 0, B3FeatureOwner.b3_featureShapeA, 0);
                    segment[1].position = capsuleB.center2;
                    segment[1].separation = 0.0f;
                    segment[1].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 1, B3FeatureOwner.b3_featureShapeA, 1);

                    bool havePoints = b3ClipSegmentToTriangleFace(segment, triangleA, plane);

                    if (havePoints == true)
                    {
                        float distance1 = b3PlaneSeparation(plane, segment[0].position);
                        float distance2 = b3PlaneSeparation(plane, segment[1].position);

                        Vector3 normal = plane.normal;
                        Vector3 point1 = b3MulSub(segment[0].position, 0.5f * (radius + distance1), normal);
                        Vector3 point2 = b3MulSub(segment[1].position, 0.5f * (radius + distance2), normal);

                        // Normal points from triangle to capsule
                        manifold.normal = normal;
                        manifold.feature = B3TriangleFeature.b3_featureTriangleFace;
                        manifold.pointCount = 2;

                        ref B3LocalManifoldPoint mp2 = ref manifold.points[0];
                        mp2.point = point1;
                        mp2.separation = distance1 - radius;
                        mp2.pair = segment[0].pair;

                        mp2 = ref manifold.points[1];
                        mp2.point = point2;
                        mp2.separation = distance2 - radius;
                        mp2.pair = segment[1].pair;

                        return;
                    }
                }

                // Create contact from closest points.
                Vector3 point = b3Lerp(distanceOutput.pointA, b3MulSub(distanceOutput.pointB, radius, delta), 0.5f);

                // Normal points from triangle to capsule.
                manifold.normal = delta;
                manifold.pointCount = 1;
                manifold.feature = b3GetTriangleFeature(cache);

                ref B3LocalManifoldPoint mp = ref manifold.points[0];
                mp.point = point;
                mp.separation = distanceOutput.distance - radius;
                mp.pair = b3FeaturePair_single;

                return;
            }

            // Deep penetration

            B3SeparatingAxis faceQuery = b3QueryTriangleFaceAndCapsule(plane, capsuleB);
            if (faceQuery.separation > radius)
            {
                // Shapes are separated. Should be impossible for a reasonable capsule radius.
                return;
            }

            B3SeparatingAxis edgeQuery = b3QueryTriangleAndCapsuleEdges(triangleA, plane, capsuleB);
            if (edgeQuery.separation > radius)
            {
                // Shapes are separated. Should be impossible for a reasonable capsule radius.
                return;
            }

            // Create face contact
            float faceSeparation = faceQuery.separation - radius;
            b3BuildTriangleAndCapsuleFaceContact(ref manifold, triangleA, plane, capsuleB);
            B3_VALIDATE(manifold.pointCount == 0 || manifold.pointCount == 2);
            if (manifold.pointCount == 2)
            {
                // This becomes the clipped separation.
                faceSeparation = b3MinFloat(manifold.points[0].separation, manifold.points[1].separation);
            }

            if (edgeQuery.indexA == B3_NULL_INDEX)
            {
                // No valid edge contact.
                return;
            }

            // Face contact can be empty if it does not realize the axis of minimum penetration.
            // Create edge contact if face contact fails or edge contact is significantly better!
            float linearSlop = B3_LINEAR_SLOP;
            float edgeSeparation = edgeQuery.separation - radius;
            if (manifold.pointCount == 0 || edgeSeparation > faceSeparation + linearSlop)
            {
                // Edge contact
                b3BuildTriangleAndCapsuleEdgeContact(ref manifold, triangleA, plane, capsuleB, edgeQuery);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetTriangleSupport(Span<Vector3> points, Vector3 direction)
        {
            int index = 0;
            float distance = b3Dot(points[0], direction);

            float d = b3Dot(points[1], direction);
            if (d > distance)
            {
                distance = d;
                index = 1;
            }

            d = b3Dot(points[2], direction);
            if (d > distance)
            {
                return 2;
            }

            return index;
        }

        public static B3SeparatingAxis b3QueryTriangleFace(in B3TriangleData triangle, B3HullData hull)
        {
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hull);
            B3Plane plane = triangle.plane;
            Vector3 normal = b3Neg(plane.normal);
            int vertexIndex = b3FindHullSupportVertex(hull, normal);
            Vector3 support = hullPoints[vertexIndex];
            float separation = b3PlaneSeparation(plane, support);

            return new B3SeparatingAxis
            {
                normal = plane.normal,
                separation = separation,
                indexB = vertexIndex,
                type = B3SeparatingFeature.b3_faceAxisA,
            };
        }

        public static B3SeparatingAxis b3QueryHullFace(in B3TriangleData triangle, B3HullData hull)
        {
            ReadOnlySpan<B3Plane> hullPlanes = b3GetHullPlanes(hull);
            int faceCount = hull.faceCount;

            Span<Vector3> trianglePoints = [triangle.v1, triangle.v2, triangle.v3];

            Vector3 maxNormal = b3Vec3_zero;
            float maxFaceSeparation = -float.PositiveInfinity;
            int maxFaceIndex = B3_NULL_INDEX;
            int maxVertexIndex = B3_NULL_INDEX;

            for (int faceIndex = 0; faceIndex < faceCount; ++faceIndex)
            {
                B3Plane plane = hullPlanes[faceIndex];

                int vertexIndex = b3GetTriangleSupport(trianglePoints, b3Neg(plane.normal));
                Vector3 support = trianglePoints[vertexIndex];
                float separation = b3PlaneSeparation(plane, support);
                if (separation > maxFaceSeparation)
                {
                    maxNormal = plane.normal;
                    maxFaceSeparation = separation;
                    maxFaceIndex = faceIndex;
                    maxVertexIndex = vertexIndex;
                }
            }

            // Normal points from triangle to hull
            return new B3SeparatingAxis
            {
                normal = b3Neg(maxNormal),
                separation = maxFaceSeparation,
                indexA = maxVertexIndex,
                indexB = maxFaceIndex,
                type = B3SeparatingFeature.b3_faceAxisB,
            };
        }

        /// <summary>
        /// A: hull, B: triangle
        /// </summary>
        public static B3SeparatingAxis b3QueryTriangleAndHullEdges(in B3TriangleData triangle, B3HullData hull)
        {
            B3SeparatingAxis result = new B3SeparatingAxis
            {
                normal = b3Vec3_zero,
                separation = -float.PositiveInfinity,
                indexA = B3_NULL_INDEX,
                indexB = B3_NULL_INDEX,
                type = B3SeparatingFeature.b3_edgePairAxis,
            };

            Span<Vector3> trianglePoints = [triangle.v1, triangle.v2, triangle.v3];
            Span<Vector3> triangleEdges = [triangle.e1, triangle.e2, triangle.e3];
            Vector3 triNormal = triangle.plane.normal;

            ReadOnlySpan<B3HullHalfEdge> hullEdges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hull);
            ReadOnlySpan<B3Plane> hullPlanes = b3GetHullPlanes(hull);
            int edgeCount = hull.edgeCount;
            float squaredTolerance = 0.005f * 0.005f;

            for (int i = 0; i < edgeCount; i += 2)
            {
                ref readonly B3HullHalfEdge edge = ref hullEdges[i];
                ref readonly B3HullHalfEdge twin = ref hullEdges[i + 1];
                B3_ASSERT(edge.twin == i + 1 && twin.twin == i);

                Vector3 hullPoint = hullPoints[edge.origin];
                Vector3 hullEdge = b3Sub(hullPoints[twin.origin], hullPoint);

                Vector3 hullNormal1 = hullPlanes[edge.face].normal;
                Vector3 hullNormal2 = hullPlanes[twin.face].normal;

                for (int j = 0; j < 3; ++j)
                {
                    Vector3 triEdge = triangleEdges[j];

                    float cab = b3Dot(hullNormal1, triEdge);
                    float dab = b3Dot(hullNormal2, triEdge);
                    float bcd = b3Dot(triNormal, hullEdge);
                    if (cab * dab >= 0.0f || cab * bcd <= 0.0f)
                    {
                        continue;
                    }

                    // Avoid nearly parallel edges that may lead to invalid separation values at the noise floor.
                    if (b3MaxFloat(cab * cab, dab * dab) < squaredTolerance * b3LengthSquared(triEdge))
                    {
                        continue;
                    }

                    // Similar to hull vs hull (b3QueryEdgeDirections)
                    // dot(hullNormal1 + t * (hullNormal2 - hullNormal1), triEdge) = 0
                    // Normal points out of hull by construction.
                    float t = cab / (cab - dab);
                    Vector3 axis = b3Lerp(hullNormal1, hullNormal2, t);
                    B3_VALIDATE(b3LengthSquared(axis) > 1000.0f * 1.17549435e-38f);
                    axis = b3Normalize(axis);
                    float separation = b3Dot(axis, b3Sub(trianglePoints[j], hullPoint));

                    if (separation > result.separation)
                    {
                        // Note: We don't exit early if we find a separating axis here since we want to
                        // find the best one for caching.
                        // Flip normal to point from triangle to hull.
                        result.normal = b3Neg(axis);
                        result.separation = separation;
                        result.indexA = j;
                        result.indexB = i;
                    }
                }
            }

            return result;
        }

        public static float b3CollideHullFace(ref B3LocalManifold manifold, int pointCapacity, in B3TriangleData triangle, B3HullData hull,
            B3SeparatingAxis query, ref B3SATCache cache, bool enableSpeculative)
        {
            B3_VALIDATE(query.type == B3SeparatingFeature.b3_faceAxisB);
            B3_VALIDATE(0 <= query.indexA && query.indexA < 3);
            B3_VALIDATE(0 <= query.indexB && query.indexB < hull.faceCount);

            manifold.pointCount = 0;

            ReadOnlySpan<B3HullFace> hullFaces = b3GetHullFaces(hull);
            ReadOnlySpan<B3HullHalfEdge> hullEdges = b3GetHullEdges(hull);
            ReadOnlySpan<B3Plane> hullPlanes = b3GetHullPlanes(hull);
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hull);

            // Reference hull face
            B3Plane refPlane = hullPlanes[query.indexB];

            // Build clip polygon from triangle face (the incident face)
            B3FixedArray64<B3ClipVertex> buffer1 = default;
            B3FixedArray64<B3ClipVertex> buffer2 = default;

            Vector3 v1 = triangle.v1;
            Vector3 v2 = triangle.v2;
            Vector3 v3 = triangle.v3;
            buffer1[0].position = v1;
            buffer1[0].separation = b3PlaneSeparation(refPlane, v1);
            buffer1[0].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeB, 2, B3FeatureOwner.b3_featureShapeB, 0);
            buffer1[1].position = v2;
            buffer1[1].separation = b3PlaneSeparation(refPlane, v2);
            buffer1[1].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeB, 0, B3FeatureOwner.b3_featureShapeB, 1);
            buffer1[2].position = v3;
            buffer1[2].separation = b3PlaneSeparation(refPlane, v3);
            buffer1[2].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeB, 1, B3FeatureOwner.b3_featureShapeB, 2);
            int pointCount = 3;

            // Clip triangle face against side planes of reference face
            Span<B3ClipVertex> input = buffer1;
            Span<B3ClipVertex> output = buffer2;

            ref readonly B3HullFace face = ref hullFaces[query.indexB];
            int edgeIndex = face.edge;

            do
            {
                ref readonly B3HullHalfEdge edge = ref hullEdges[edgeIndex];
                int nextEdgeIndex = edge.next;
                ref readonly B3HullHalfEdge next = ref hullEdges[nextEdgeIndex];
                Vector3 vertex1 = hullPoints[edge.origin];
                Vector3 vertex2 = hullPoints[next.origin];
                Vector3 tangent = b3Normalize(b3Sub(vertex2, vertex1));
                Vector3 binormal = b3Cross(tangent, refPlane.normal);

                B3Plane clipPlane = b3MakePlaneFromNormalAndPoint(binormal, vertex1);

                pointCount = b3ClipPolygon(output, input, pointCount, clipPlane, edgeIndex, refPlane);
                B3_ASSERT(pointCount <= B3_MAX_CLIP_POINTS);

                if (pointCount < 3)
                {
                    // Using a stale cache
                    cache = new B3SATCache();
                    return query.separation;
                }

                // Swap buffers, output becomes input for the next clipping plane
                Span<B3ClipVertex> temp = input;
                input = output;
                output = temp;
                edgeIndex = nextEdgeIndex;
            }
            while (edgeIndex != face.edge);

            pointCount = b3MinInt(pointCount, pointCapacity);
            float minSeparation = float.MaxValue;
            int finalPointCount = 0;

            for (int i = 0; i < pointCount; ++i)
            {
                ref B3ClipVertex clipPoint = ref input[i];
                minSeparation = b3MinFloat(minSeparation, clipPoint.separation);

                if (enableSpeculative == false && clipPoint.separation > B3_MESH_REST_OFFSET)
                {
                    continue;
                }

                // Move point onto hull face improved culling
                Vector3 point = b3MulSub(clipPoint.position, clipPoint.separation, refPlane.normal);

                ref B3LocalManifoldPoint pt = ref manifold.points[finalPointCount];
                pt.point = point;
                pt.separation = clipPoint.separation;
                pt.pair = b3FlipPair(clipPoint.pair);

                finalPointCount += 1;
            }

            float speculativeDistance = enableSpeculative ? B3_SPECULATIVE_DISTANCE : B3_MESH_REST_OFFSET;
            if (minSeparation > speculativeDistance)
            {
                // This can occur with a stale SAT cache
                manifold.pointCount = 0;
                cache = new B3SATCache();
                return minSeparation;
            }

            manifold.pointCount = finalPointCount;
            manifold.normal = b3Neg(refPlane.normal);
            manifold.feature = B3TriangleFeature.b3_featureHullFace;

            // Save cache
            cache.separation = minSeparation;
            cache.type = (byte)B3SeparatingFeature.b3_faceAxisB;
            cache.indexA = (byte)query.indexA;
            cache.indexB = (byte)query.indexB;
            return minSeparation;
        }

        public static float b3CollideTriangleFace(ref B3LocalManifold manifold, int pointCapacity, in B3TriangleData triangle,
            B3HullData hull, B3SeparatingAxis query, ref B3SATCache cache, bool enableSpeculative)
        {
            B3_VALIDATE(query.type == B3SeparatingFeature.b3_faceAxisA);
            B3_VALIDATE(query.indexA == 0);
            B3_VALIDATE(0 <= query.indexB && query.indexB < hull.vertexCount);
            B3_VALIDATE(manifold.pointCount == 0);

            ReadOnlySpan<B3HullFace> hullFaces = b3GetHullFaces(hull);
            ReadOnlySpan<B3HullHalfEdge> hullEdges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hull);

            // Find incident face
            B3Plane refPlane = triangle.plane;

            int incFace = b3FindIncidentFace(hull, refPlane.normal, query.indexB);

            // Build clip polygon from incident face
            B3FixedArray128<B3ClipVertex> buffer1 = default;
            B3FixedArray128<B3ClipVertex> buffer2 = default;
            int pointCount = 0;
            ref readonly B3HullFace face = ref hullFaces[incFace];
            int hullEdgeIndex = face.edge;

            do
            {
                ref readonly B3HullHalfEdge edge = ref hullEdges[hullEdgeIndex];

                int nextEdgeIndex = edge.next;
                ref readonly B3HullHalfEdge next = ref hullEdges[nextEdgeIndex];

                Vector3 hullPoint = hullPoints[next.origin];
                buffer1[pointCount].position = hullPoint;
                buffer1[pointCount].separation = b3PlaneSeparation(refPlane, hullPoint);
                buffer1[pointCount].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeB, hullEdgeIndex, B3FeatureOwner.b3_featureShapeB, nextEdgeIndex);

                pointCount += 1;
                hullEdgeIndex = nextEdgeIndex;
            }
            while (hullEdgeIndex != face.edge && pointCount < 2 * B3_MAX_CLIP_POINTS);

            B3_ASSERT(pointCount >= 3);

            // Clip incident face against side planes of reference face (triangle)
            Span<B3ClipVertex> input = buffer1;
            Span<B3ClipVertex> output = buffer2;

            Span<Vector3> trianglePoints = [triangle.v1, triangle.v2, triangle.v3];
            Span<Vector3> triangleEdges = [triangle.e1, triangle.e2, triangle.e3];

            for (int i = 0; i < 3 && pointCount > 0; ++i)
            {
                Vector3 sideNormal = b3Cross(triangleEdges[i], refPlane.normal);
                sideNormal = b3Normalize(sideNormal);

                B3Plane clipPlane = b3MakePlaneFromNormalAndPoint(sideNormal, trianglePoints[i]);

                pointCount = b3ClipPolygon(output, input, pointCount, clipPlane, i, refPlane);
                B3_ASSERT(pointCount <= 2 * B3_MAX_CLIP_POINTS);

                Span<B3ClipVertex> temp = input;
                input = output;
                output = temp;
            }

            if (pointCount == 0)
            {
                // Triangle face clipped away. Invalidate cache.
                cache = new B3SATCache();
                return float.MaxValue;
            }

            pointCount = b3MinInt(pointCount, pointCapacity);

            float minSeparation = float.MaxValue;

            int finalPointCount = 0;
            for (int i = 0; i < pointCount; ++i)
            {
                ref B3ClipVertex clipPoint = ref input[i];
                minSeparation = b3MinFloat(minSeparation, clipPoint.separation);

                if (enableSpeculative == false && clipPoint.separation > B3_MESH_REST_OFFSET)
                {
                    continue;
                }

                // Move point onto triangle surface for improved culling
                // b3Vec3 point = b3MulSub( clipPoint->position, clipPoint->separation, refPlane.normal );
                Vector3 point = clipPoint.position;

                ref B3LocalManifoldPoint pt = ref manifold.points[finalPointCount];
                pt.point = point;
                pt.separation = clipPoint.separation;
                pt.pair = clipPoint.pair;

                finalPointCount += 1;
            }

            float speculativeDistance = enableSpeculative ? B3_SPECULATIVE_DISTANCE : B3_MESH_REST_OFFSET;
            if (minSeparation >= speculativeDistance)
            {
                // This can happens if the objects move a part while re-using a cached axis
                cache = new B3SATCache();
                return minSeparation;
            }

            manifold.pointCount = finalPointCount;
            manifold.normal = refPlane.normal;
            manifold.feature = B3TriangleFeature.b3_featureTriangleFace;

            // Save cache
            cache.separation = minSeparation;
            cache.type = (byte)B3SeparatingFeature.b3_faceAxisA;
            cache.indexA = (byte)query.indexA;
            cache.indexB = (byte)query.indexB;
            return minSeparation;
        }

        public static void b3CollideTriangleAndHullEdges(ref B3LocalManifold manifold, int capacity, Vector3 trianglePoint,
            Vector3 triangleEdge, B3HullData hull, B3SeparatingAxis query, ref B3SATCache cache)
        {
            B3_VALIDATE(query.type == B3SeparatingFeature.b3_edgePairAxis);
            B3_VALIDATE(0 <= query.indexA && query.indexA < 3);
            B3_VALIDATE(0 <= query.indexB && query.indexB < hull.edgeCount);
            B3_VALIDATE(query.separation <= 2.0f * B3_SPECULATIVE_DISTANCE);

            Vector3 pA = trianglePoint;
            Vector3 eA = triangleEdge;

            ReadOnlySpan<B3HullHalfEdge> edgesB = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> pointsB = b3GetHullPoints(hull);
            ref readonly B3HullHalfEdge edgeB = ref edgesB[query.indexB];
            ref readonly B3HullHalfEdge twinB = ref edgesB[edgeB.twin];
            Vector3 pB = pointsB[edgeB.origin];
            Vector3 qB = pointsB[twinB.origin];
            Vector3 eB = b3Sub(qB, pB);

            // Get the closest points between the infinite edge lines
            B3SegmentDistanceResult result = b3LineDistance(pA, eA, pB, eB);

            // Is one of the closest points outside of the associated edge segment?
            if (capacity == 0 || result.fraction1 < 0.0f || 1.0f < result.fraction1 || result.fraction2 < 0.0f || 1.0f < result.fraction2)
            {
                // Invalid edge pair, no points generated
                B3_ASSERT(manifold.pointCount == 0);
                cache = new B3SATCache();
                return;
            }

            float separation = b3Dot(query.normal, b3Sub(pB, pA));
            Vector3 point = b3MulSV(0.5f, b3Add(result.point1, result.point2));

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = separation;
            pt.pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, query.indexA, B3FeatureOwner.b3_featureShapeB, query.indexB);

            // Save cache
            cache.separation = separation;
            cache.type = (byte)B3SeparatingFeature.b3_edgePairAxis;
            cache.indexA = (byte)query.indexA;
            cache.indexB = (byte)query.indexB;

            manifold.normal = query.normal;
            manifold.pointCount = 1;

            Span<B3TriangleFeature> edgesFeatures = [B3TriangleFeature.b3_featureEdge1, B3TriangleFeature.b3_featureEdge2, B3TriangleFeature.b3_featureEdge3];
            manifold.feature = edgesFeatures[query.indexA];
        }

        /// <summary>
        /// Triangle face contact wrapper.
        /// </summary>
        public static void b3BuildTriangleAndHullFaceContact(ref B3LocalManifold manifold, int capacity, ReadOnlySpan<Vector3> triangle,
            B3HullData hull, ref B3SATCache cache, bool enableSpeculative)
        {
            manifold.pointCount = 0;

            B3TriangleData triangleData = new B3TriangleData
            {
                v1 = triangle[0],
                v2 = triangle[1],
                v3 = triangle[2],
                e1 = b3Sub(triangle[1], triangle[0]),
                e2 = b3Sub(triangle[2], triangle[1]),
                e3 = b3Sub(triangle[0], triangle[2]),
                plane = b3MakePlaneFromPoints(triangle[0], triangle[1], triangle[2]),
            };

            B3SeparatingAxis query = b3QueryTriangleFace(triangleData, hull);
            B3SATCache faceCache = default;
            b3CollideTriangleFace(ref manifold, capacity, triangleData, hull, query, ref faceCache, enableSpeculative);

            if (manifold.pointCount > 0)
            {
                cache = faceCache;
            }
        }

        /// <summary>
        /// Collide a triangle and hull. Normal points from triangle to hull.
        /// </summary>
        public static void b3CollideTriangleAndHull(ref B3LocalManifold manifold, int capacity, Vector3 v1, Vector3 v2, Vector3 v3,
            B3HullData hullB, ref B3SATCache cache, bool enableSpeculative)
        {
            manifold.pointCount = 0;
            manifold.feature = B3TriangleFeature.b3_featureNone;

            if (capacity < 4)
            {
                return;
            }

            B3Plane trianglePlane = b3MakePlaneFromPoints(v1, v2, v3);
            float linearSlop = B3_LINEAR_SLOP;

            float offset = b3PlaneSeparation(trianglePlane, hullB.center);
            if (cache.type == (int)B3SeparatingFeature.b3_backsideAxis)
            {
                // Use hysteresis to avoid jitter on wavy meshes
                if (b3AbsFloat(cache.separation - offset) < linearSlop)
                {
                    return;
                }

                cache.type = (byte)B3SeparatingFeature.b3_invalidAxis;
            }

            if (offset < -linearSlop)
            {
                // Cull back side collision. Cache offset to add hysteresis.
                cache.type = (byte)B3SeparatingFeature.b3_backsideAxis;
                cache.separation = offset;
                return;
            }

            Span<Vector3> trianglePoints = [v1, v2, v3];
            Span<Vector3> triangleEdges = [b3Sub(v2, v1), b3Sub(v3, v2), b3Sub(v1, v3)];

            B3TriangleData triangle = new B3TriangleData
            {
                v1 = v1,
                v2 = v2,
                v3 = v3,
                e1 = triangleEdges[0],
                e2 = triangleEdges[1],
                e3 = triangleEdges[2],
                plane = trianglePlane,
            };

            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hullB);
            ReadOnlySpan<B3Plane> hullPlanes = b3GetHullPlanes(hullB);
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hullB);

            float speculativeDistance = enableSpeculative ? B3_SPECULATIVE_DISTANCE : B3_MESH_REST_OFFSET;
            cache.hit = 1;

            // Attempt to use the cache to speed up collision
            switch (cache.type)
            {
                case (byte)B3SeparatingFeature.b3_faceAxisA:
                    {
                        B3_ASSERT(cache.indexA == 0);

                        int vertexIndex = b3FindHullSupportVertex(hullB, b3Neg(trianglePlane.normal));
                        Vector3 support = hullPoints[vertexIndex];
                        float separation = b3PlaneSeparation(trianglePlane, support);
                        if (separation > speculativeDistance)
                        {
                            // Cache hit, shapes are separated
                            return;
                        }

                        B3SeparatingAxis faceQuery = default;
                        faceQuery.normal = trianglePlane.normal;
                        faceQuery.separation = separation;
                        faceQuery.indexA = cache.indexA;
                        faceQuery.indexB = vertexIndex;
                        faceQuery.type = B3SeparatingFeature.b3_faceAxisA;

                        // Read cache but don't modify it
                        B3SATCache localCache = cache;
                        float clippedSeparation = b3CollideTriangleFace(ref manifold, capacity, triangle, hullB, faceQuery, ref localCache, enableSpeculative);

                        if (manifold.pointCount > 0 && b3AbsFloat(cache.separation - clippedSeparation) < linearSlop)
                        {
                            // Cache hit, contact points generated
                            return;
                        }

                        // Invalidate cache and fall through
                        manifold.pointCount = 0;
                        cache = new B3SATCache();
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_faceAxisB:
                    {
                        B3_ASSERT(cache.indexB < hullB.faceCount);

                        B3Plane plane = hullPlanes[cache.indexB];

                        // Get triangle support point
                        int vertexIndex = 0;
                        float distance = -b3Dot(v1, plane.normal);
                        for (int i = 1; i < 3; ++i)
                        {
                            float d = -b3Dot(trianglePoints[i], plane.normal);
                            if (d > distance)
                            {
                                distance = d;
                                vertexIndex = i;
                            }
                        }

                        Vector3 support = trianglePoints[vertexIndex];

                        // Separation of triangle support point with hull plane
                        float separation = b3PlaneSeparation(plane, support);
                        if (separation > speculativeDistance)
                        {
                            // Cache hit, shapes are separated
                            return;
                        }

                        // Note: it is possible for a hull face to lean into an edge direction while mainting
                        // a valid cache. But this has never been observed.

                        // Deep overlap may lead to an invalid cache
                        // todo confirm
                        bool isDeep = separation < -2.0f * linearSlop;

                        // Don't persist deep cache or allow separation to change too much
                        if (isDeep == false)
                        {
                            //  Try to rebuild contact from last features
                            B3SeparatingAxis faceQuery = default;
                            faceQuery.normal = b3Neg(plane.normal);
                            faceQuery.separation = separation;
                            faceQuery.indexA = vertexIndex;
                            faceQuery.indexB = cache.indexB;
                            faceQuery.type = B3SeparatingFeature.b3_faceAxisB;

                            // Read cache but don't modify it
                            B3SATCache localCache = cache;
                            float clippedSeparation = b3CollideHullFace(ref manifold, capacity, triangle, hullB, faceQuery, ref localCache, enableSpeculative);

                            // Cache reuse is only successful if it creates contact points and the clipped separation didn't change much.
                            if (manifold.pointCount > 0 && b3AbsFloat(cache.separation - clippedSeparation) < linearSlop)
                            {
                                // Cache hit, contact points generated
                                return;
                            }
                        }

                        // Invalidate cache and fall through
                        manifold.pointCount = 0;
                        cache = new B3SATCache();
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_edgePairAxis:
                    {
                        B3_ASSERT(cache.indexA < 3);
                        int indexA = cache.indexA;

                        Vector3 triPoint = trianglePoints[indexA];
                        Vector3 triEdge = triangleEdges[indexA];

                        B3_ASSERT(cache.indexB < hullB.edgeCount - 1);
                        int indexB = cache.indexB;

                        ref readonly B3HullHalfEdge edge2 = ref edges[indexB];
                        ref readonly B3HullHalfEdge twin2 = ref edges[indexB + 1];
                        B3_ASSERT(edge2.twin == indexB + 1 && twin2.twin == indexB);

                        Vector3 hullPoint = hullPoints[edge2.origin];
                        Vector3 hullEdge = b3Sub(hullPoints[twin2.origin], hullPoint);
                        Vector3 hullNormal1 = hullPlanes[edge2.face].normal;
                        Vector3 hullNormal2 = hullPlanes[twin2.face].normal;

                        // Confirm the edge pair is still a Minkowski face.
                        // See "Collision Detection of Convex Polyhedra Based on Duality Transformation"
                        // Simplified for triangle versus hull.
                        float cab = b3Dot(hullNormal1, triEdge);
                        float dab = b3Dot(hullNormal2, triEdge);
                        float bcd = b3Dot(trianglePlane.normal, hullEdge);

                        if (cab * dab < 0.0f && cab * bcd > 0.0f)
                        {
                            float squaredTolerance = 0.005f * 0.005f;

                            // Avoid nearly parallel edges that may lead to invalid separation values at the noise floor.
                            if (b3MaxFloat(cab * cab, dab * dab) >= squaredTolerance * b3LengthSquared(triEdge))
                            {
                                // Similar to hull vs hull (b3QueryEdgeDirections)
                                // dot(hullNormal1 + t * (hullNormal2 - hullNormal1), triEdge) = 0
                                // Normal points out of hull by construction.
                                float t = cab / (cab - dab);
                                Vector3 axis = b3Lerp(hullNormal1, hullNormal2, t);
                                B3_VALIDATE(b3LengthSquared(axis) > 1000.0f * 1.17549435e-38f);
                                axis = b3Normalize(axis);
                                float separation = b3Dot(axis, b3Sub(triPoint, hullPoint));
                                if (separation > speculativeDistance)
                                {
                                    // Cache hit, shapes are separated
                                    return;
                                }

                                if (b3AbsFloat(cache.separation - separation) < linearSlop)
                                {
                                    // Try to rebuild contact from last features
                                    // Flip normal to point from triangle to hull
                                    B3SeparatingAxis edgeQuery2 = default;
                                    edgeQuery2.normal = b3Neg(axis);
                                    edgeQuery2.indexA = indexA;
                                    edgeQuery2.indexB = indexB;
                                    edgeQuery2.separation = separation;
                                    edgeQuery2.type = B3SeparatingFeature.b3_edgePairAxis;

                                    // Read cache but don't modify it
                                    B3SATCache localCache = cache;
                                    b3CollideTriangleAndHullEdges(ref manifold, capacity, triPoint, triEdge, hullB, edgeQuery2, ref localCache);

                                    if (manifold.pointCount > 0)
                                    {
                                        // Cache hit, contact point generated
                                        return;
                                    }
                                }
                            }
                        }

                        // Invalidate cache and fall through
                        cache = new B3SATCache();
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_manualFaceAxisA:
                    {
                        B3SeparatingAxis query = b3QueryTriangleFace(triangle, hullB);
                        b3CollideTriangleFace(ref manifold, capacity, triangle, hullB, query, ref cache, enableSpeculative);
                        return;
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_manualFaceAxisB:
                    {
                        B3SeparatingAxis query = b3QueryHullFace(triangle, hullB);
                        b3CollideHullFace(ref manifold, capacity, triangle, hullB, query, ref cache, enableSpeculative);
                        return;
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_manualEdgePairAxis:
                    {
                        B3SeparatingAxis query = b3QueryTriangleAndHullEdges(triangle, hullB);
                        if (query.indexA != B3_NULL_INDEX)
                        {
                            Vector3 trianglePoint = trianglePoints[query.indexA];
                            Vector3 triangleEdge = triangleEdges[query.indexA];
                            b3CollideTriangleAndHullEdges(ref manifold, capacity, trianglePoint, triangleEdge, hullB, query, ref cache);
                        }
                        return;
                    }
                    break;

                default:
                    B3_ASSERT(cache.type == (int)B3SeparatingFeature.b3_invalidAxis);
                    break;
            }

            // Cache miss
            cache.hit = 0;

            // Find axis of minimum penetration
            B3SeparatingAxis faceQueryA = b3QueryTriangleFace(triangle, hullB);
            if (faceQueryA.separation > speculativeDistance)
            {
                // Separating axis found
                cache.separation = faceQueryA.separation;
                cache.type = (byte)B3SeparatingFeature.b3_faceAxisA;
                cache.indexA = (byte)faceQueryA.indexA;
                cache.indexB = (byte)faceQueryA.indexB;
                return;
            }

            B3SeparatingAxis faceQueryB = b3QueryHullFace(triangle, hullB);
            if (faceQueryB.separation > speculativeDistance)
            {
                // Separating axis found
                cache.separation = faceQueryB.separation;
                cache.type = (byte)B3SeparatingFeature.b3_faceAxisB;
                cache.indexA = (byte)faceQueryB.indexA;
                cache.indexB = (byte)faceQueryB.indexB;
                return;
            }

            B3SeparatingAxis edgeQuery = b3QueryTriangleAndHullEdges(triangle, hullB);
            if (edgeQuery.separation > speculativeDistance)
            {
                // Separating axis found
                cache.separation = edgeQuery.separation;
                cache.type = (byte)B3SeparatingFeature.b3_edgePairAxis;
                cache.indexA = (byte)edgeQuery.indexA;
                cache.indexB = (byte)edgeQuery.indexB;
                return;
            }

            float clipSeparation = 0.0f;

            // Don't admit a hull face significantly opposed to the triangle face.
            // Need a tolerance to avoid ghost collisions.
            bool pushingDown = b3Dot(faceQueryB.normal, trianglePlane.normal) < -0.25f;
            if (faceQueryB.separation >= faceQueryA.separation && pushingDown == false)
            {
                clipSeparation = b3CollideHullFace(ref manifold, capacity, triangle, hullB, faceQueryB, ref cache, enableSpeculative);
            }
            else
            {
                clipSeparation = b3CollideTriangleFace(ref manifold, capacity, triangle, hullB, faceQueryA, ref cache, enableSpeculative);
            }

            // Does an edge axis exist?
            if (edgeQuery.indexA != B3_NULL_INDEX)
            {
                // When axes are aligned the edge separation can be garbage.
                // If a face axis has positive separation there may be no points.
                float maxFaceSeparation = b3MaxFloat(faceQueryA.separation, faceQueryB.separation);

                // The edge axis can win if the hull face axis is significantly aligned with the edge axis.
                bool crossesEdge = false;
                if (manifold.pointCount >= 1 && manifold.feature == B3TriangleFeature.b3_featureHullFace && edgeQuery.separation > clipSeparation)
                {
                    Vector3 edgeAxis = b3Normalize(triangleEdges[edgeQuery.indexA]);

                    // Is the angle less than ~84 degrees?
                    crossesEdge = b3AbsFloat(b3Dot(faceQueryB.normal, edgeAxis)) > B3_CROSSING_TOLERANCE;
                }

                if ((manifold.pointCount == 0 && edgeQuery.separation > maxFaceSeparation) || (manifold.pointCount == 1 && edgeQuery.separation > clipSeparation + linearSlop) || crossesEdge)
                {
                    B3_ASSERT(0 <= edgeQuery.indexA && edgeQuery.indexA < 3);
                    Vector3 trianglePoint = trianglePoints[edgeQuery.indexA];
                    Vector3 triangleEdge = triangleEdges[edgeQuery.indexA];
                    manifold.pointCount = 0;
                    b3CollideTriangleAndHullEdges(ref manifold, capacity, trianglePoint, triangleEdge, hullB, edgeQuery, ref cache);

                    if (crossesEdge && manifold.pointCount == 0)
                    {
                        b3CollideHullFace(ref manifold, capacity, triangle, hullB, faceQueryB, ref cache, enableSpeculative);
                    }
                }
            }

            // Using the speculative distance means that sometimes there are no valid contact points from SAT.
            // In this fall back to GJK. This is important to prevent tunneling in rare cases.
            if (manifold.pointCount == 0)
            {
                Span<Vector3> triangleB = [v1, v2, v3];
                B3DistanceInput input = default;
                input.proxyA = new B3ShapeProxy(triangleB, 3, 0.0f);
                input.proxyB = new B3ShapeProxy(hullPoints, hullB.vertexCount, 0.0f);
                input.transform = b3Transform_identity;
                input.useRadii = false;

                B3SimplexCache simplexCache = default;
                B3DistanceOutput output = b3ShapeDistance(input, ref simplexCache, default, 0);

                if (0.0f < output.distance && output.distance <= speculativeDistance)
                {
                    B3_ASSERT(0 < simplexCache.count && simplexCache.count <= 3);

                    manifold.pointCount = 1;
                    manifold.feature = b3GetTriangleFeature(simplexCache);
                    manifold.normal = output.normal;
                    manifold.points[0].point = output.pointB;
                    manifold.points[0].separation = output.distance;

                    // This feature pair not accurate but maybe it doesn't matter
                    manifold.points[0].pair = b3FeaturePair_single;
                }

                // No way to cache this scenario
                cache = new B3SATCache();
            }
        }
    }
}
