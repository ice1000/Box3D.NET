// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ConvexManifoldWide4;
using static Box3D.NET.B3ConvexManifoldWide8;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Manifolds;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Simds;

namespace Box3D.NET
{
    public static class B3ConvexManifolds
    {
        public static int b3ClipSegment(Span<B3ClipVertex> segment, B3Plane plane)
        {
            int vertexCount = 0;
            B3ClipVertex vertex1 = segment[0];
            B3ClipVertex vertex2 = segment[1];

            float distance1 = b3PlaneSeparation(plane, vertex1.position);
            float distance2 = b3PlaneSeparation(plane, vertex2.position);

            // If the points are behind the plane
            if (distance1 <= 0.0f)
            {
                segment[vertexCount++] = vertex1;
            }
            if (distance2 <= 0.0f)
            {
                segment[vertexCount++] = vertex2;
            }

            // If the points are on different sides of the plane
            if (distance1 * distance2 < 0.0f)
            {
                // Find intersection point of edge and plane
                float t = distance1 / (distance1 - distance2);
                segment[vertexCount].position = b3Add(b3MulSV(1.0f - t, vertex1.position), b3MulSV(t, vertex2.position));
                segment[vertexCount].pair = distance1 > 0.0f ? vertex1.pair : vertex2.pair;
                vertexCount++;
            }

            return vertexCount;
        }

        public static int b3ClipSegmentToHullFace(Span<B3ClipVertex> segment, B3HullData hull, int refFace)
        {
            ReadOnlySpan<B3HullFace> faces = b3GetHullFaces(hull);
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);

            B3Plane refPlane = planes[refFace];

            ref readonly B3HullFace face = ref faces[refFace];

            int edgeIndex = face.edge;

            do
            {
                ref readonly B3HullHalfEdge edge = ref edges[edgeIndex];
                int nextEdgeIndex = edge.next;
                ref readonly B3HullHalfEdge next = ref edges[nextEdgeIndex];

                Vector3 vertex1 = points[edge.origin];
                Vector3 vertex2 = points[next.origin];
                Vector3 tangent = b3Normalize(b3Sub(vertex2, vertex1));
                Vector3 binormal = b3Cross(tangent, refPlane.normal);

                int pointCount = b3ClipSegment(segment, b3MakePlaneFromNormalAndPoint(binormal, vertex1));
                if (pointCount < 2)
                {
                    return 0;
                }

                edgeIndex = nextEdgeIndex;
            }
            while (edgeIndex != face.edge);

            return 2;
        }

        public static B3SeparatingAxis b3QueryFaceDirectionHullAndCapsule(B3HullData hull, in B3Capsule capsule, B3Transform capsuleTransform)
        {
            int maxFaceIndex = -1;
            int maxVertexIndex = -1;
            float maxFaceSeparation = -float.MaxValue;
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);

            Span<Vector3> capsulePoints = [b3TransformPoint(capsuleTransform, capsule.center1), b3TransformPoint(capsuleTransform, capsule.center2)];

            for (int faceIndex = 0; faceIndex < hull.faceCount; ++faceIndex)
            {
                B3Plane plane = planes[faceIndex];

                int vertexIndex = b3GetPointSupport(capsulePoints, 2, b3Neg(plane.normal));
                Vector3 support = capsulePoints[vertexIndex];
                float separation = b3PlaneSeparation(plane, support);
                if (separation > maxFaceSeparation)
                {
                    maxVertexIndex = vertexIndex;
                    maxFaceIndex = faceIndex;
                    maxFaceSeparation = separation;
                }
            }

            return new B3SeparatingAxis
            {
                normal = planes[maxFaceIndex].normal,
                separation = maxFaceSeparation,
                indexA = (byte)maxFaceIndex,
                indexB = (byte)maxVertexIndex,
            };
        }

        public static B3SeparatingAxis b3QueryEdgeDirectionHullAndCapsule(B3HullData hull, in B3Capsule capsule, B3Transform capsuleTransform)
        {
            // Find axis of minimum penetration
            Vector3 maxNormal = b3Vec3_zero;
            float maxSeparation = -float.MaxValue;
            int maxIndexA = B3_NULL_INDEX;
            int maxIndexB = B3_NULL_INDEX;

            // We perform all computations in local space of the hull
            Vector3 pA = b3TransformPoint(capsuleTransform, capsule.center1);
            Vector3 qA = b3TransformPoint(capsuleTransform, capsule.center2);
            Vector3 eA = b3Sub(qA, pA);

            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hull);
            float squaredTolerance = B3_PARALLEL_EDGE_TOL * B3_PARALLEL_EDGE_TOL;

            for (int index = 0; index < hull.edgeCount; index += 2)
            {
                ref readonly B3HullHalfEdge edge = ref edges[index];
                ref readonly B3HullHalfEdge twin = ref edges[index + 1];
                B3_ASSERT(edge.twin == index + 1 && twin.twin == index);

                Vector3 qB = points[twin.origin];
                Vector3 uB = planes[edge.face].normal;
                Vector3 vB = planes[twin.face].normal;

                // An isolated edge (e.g. like in a capsule) defines a circle through the
                // origin on the Gauss map. So testing for overlap between this circle and
                // the arc AB simplifies to a plane test.
                float cba = b3Dot(uB, eA);
                float dba = b3Dot(vB, eA);

                if (cba * dba < 0.0f)
                {
                    // Avoid nearly parallel edges that may lead to invalid separation values at the noise floor.
                    if (b3MaxFloat(cba * cba, dba * dba) < squaredTolerance * b3LengthSquared(eA))
                    {
                        continue;
                    }

                    // The intersection of the arcs on the Gauss map is the edge pair axis. Cast the
                    // arc of hull B (from uB to vB) against the plane containing the arc of hull A:
                    // dot(uB + t * (vB - uB), eA) == 0
                    // then
                    // t = cba / (cba - dba)
                    //
                    // The signs of cba and dba differ (Minkowski test), so the division is safe.
                    //
                    // The axis generated points from B to A by construction since it lands between
                    // two face normals on B. This removes the need to orient the separation axis
                    // using the hull centers.
                    //
                    // The axis is perpendicular to both edges so I can use qA and qB as arbitrary
                    // points on edgeA and edgeB to measure the separation.

                    float t = cba / (cba - dba);
                    Vector3 axis = b3Lerp(uB, vB, t);
                    B3_VALIDATE(b3LengthSquared(axis) > 1000.0f * 1.17549435e-38f);
                    axis = b3Normalize(axis);
                    float separation = b3Dot(axis, b3Sub(qA, qB));

                    if (separation > maxSeparation)
                    {
                        // Note: We don't exit early if we find a separating axis here since we want to
                        // find the best one for caching and account for the convex radius later.
                        maxNormal = axis;
                        maxSeparation = separation;
                        maxIndexA = 0;
                        maxIndexB = index;
                    }
                }
            }

            // Save result
            return new B3SeparatingAxis
            {
                normal = maxNormal,
                separation = maxSeparation,
                indexA = maxIndexA,
                indexB = maxIndexB,
            };
        }

        /// <summary>
        /// Collide two spheres.
        /// </summary>
        public static void b3CollideSpheres(ref B3LocalManifold manifold, int capacity, in B3Sphere sphereA, in B3Sphere sphereB,
            B3Transform transformBtoA)
        {
            if (capacity == 0)
            {
                return;
            }

            // Work in shapeB coordinates
            Vector3 center1 = sphereA.center;
            Vector3 center2 = b3TransformPoint(transformBtoA, sphereB.center);

            float totalRadius = sphereA.radius + sphereB.radius;
            float maxDistance = totalRadius + B3_SPECULATIVE_DISTANCE;
            Vector3 offset = b3Sub(center2, center1);
            float distanceSq = b3LengthSquared(offset);

            if (distanceSq > maxDistance * maxDistance)
            {
                // We found a separating axis
                return;
            }

            Vector3 normal = new Vector3(0.0f, 1.0f, 0.0f);
            float distance = MathF.Sqrt(distanceSq);
            if (distance * distance > 1000.0f * FLT_MIN)
            {
                normal = b3MulSV(1.0f / distance, offset);
            }

            // Contact at the midpoint
            // 0.5 * ( ((c1 + rA*n) + c2) - rB*n )
            Vector3 point = b3MulSV(0.5f, b3MulSub(b3Add(b3MulAdd(center1, sphereA.radius, normal), center2), sphereB.radius, normal));

            // Manifold in frame B
            manifold.normal = normal;
            manifold.pointCount = 1;

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = distance - totalRadius;
            pt.pair = b3FeaturePair_single;
        }

        /// <summary>
        /// Collide a capsule and a sphere.
        /// </summary>
        public static void b3CollideCapsuleAndSphere(ref B3LocalManifold manifold, int capacity, in B3Capsule capsuleA,
            in B3Sphere sphereB, B3Transform transformBtoA)
        {
            manifold.pointCount = 0;

            if (capacity < 1)
            {
                return;
            }

            // Work in shape B coordinates
            Vector3 center = b3TransformPoint(transformBtoA, sphereB.center);
            Vector3 center1 = capsuleA.center1;
            Vector3 center2 = capsuleA.center2;

            float totalRadius = sphereB.radius + capsuleA.radius;
            float maxDistance = totalRadius + B3_SPECULATIVE_DISTANCE;

            Vector3 closestPoint = b3PointToSegmentDistance(center1, center2, center);
            Vector3 offset = b3Sub(center, closestPoint);
            float distanceSq = b3LengthSquared(offset);

            if (distanceSq > maxDistance * maxDistance)
            {
                // We found a separating axis
                return;
            }

            Vector3 normal = new Vector3(0.0f, 1.0f, 0.0f);
            float distance = MathF.Sqrt(distanceSq);
            if (distance * distance > 1000.0f * FLT_MIN)
            {
                normal = b3MulSV(1.0f / distance, offset);
            }

            // Contact at the midpoint
            // 0.5 * (((center - sB*n) + closestPoint) + cA*n)
            Vector3 point = b3MulSV(0.5f, b3MulAdd(b3Add(b3MulSub(center, sphereB.radius, normal), closestPoint), capsuleA.radius, normal));

            // Manifold in frame B
            manifold.normal = normal;
            manifold.pointCount = 1;

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = distance - totalRadius;
            pt.pair = b3FeaturePair_single;
        }

        /// <summary>
        /// Collide a hull and a sphere.
        /// </summary>
        public static void b3CollideHullAndSphere(ref B3LocalManifold manifold, int capacity, B3HullData hullA, in B3Sphere sphereB,
            B3Transform transformBtoA, ref B3SimplexCache cache)
        {
            manifold.pointCount = 0;

            if (capacity == 0)
            {
                return;
            }

            Vector3 center = b3TransformPoint(transformBtoA, sphereB.center);

            float speculativeDistance = B3_SPECULATIVE_DISTANCE;

            // Work in shapeA coordinates

            B3DistanceInput distanceInput = default;
            distanceInput.proxyA = new B3ShapeProxy(b3GetHullPoints(hullA), hullA.vertexCount, 0.0f);
            distanceInput.proxyB = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in center), 1, 0.0f);
            distanceInput.transform = b3Transform_identity;
            distanceInput.useRadii = false;

            float radiusA = 0.0f;
            float radiusB = sphereB.radius;
            float radius = radiusA + radiusB;

            B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);

            if (distanceOutput.distance > radius + speculativeDistance)
            {
                // We found a separating axis
                cache = new B3SimplexCache();
                return;
            }

            if (distanceOutput.distance > 100.0f * FLT_EPSILON)
            {
                // Shallow penetration
                Vector3 normal = b3Normalize(b3Sub(distanceOutput.pointB, distanceOutput.pointA));

                // cA is the projection of the sphere center onto to the hull (pointA if radiusA == 0).
                Vector3 cA = b3MulAdd(center, radiusA - b3Dot(b3Sub(center, distanceOutput.pointA), normal), normal);

                // cB is the deepest point on the sphere with respect to the reference f
                Vector3 cB = b3MulSub(center, radiusB, normal);

                Vector3 point = b3Lerp(cA, cB, 0.5f);

                // Manifold in frame A
                manifold.normal = normal;
                manifold.pointCount = 1;

                ref B3LocalManifoldPoint pt = ref manifold.points[0];
                pt.point = point;
                pt.separation = distanceOutput.distance - radius;
                pt.pair = b3FeaturePair_single;
            }
            else
            {
                // Deep penetration
                int bestIndex = -1;
                float bestDistance = -float.MaxValue;
                ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hullA);

                for (int index = 0; index < hullA.faceCount; ++index)
                {
                    B3Plane plane = planes[index];

                    float distance = b3PlaneSeparation(plane, center);
                    if (distance > bestDistance)
                    {
                        bestIndex = index;
                        bestDistance = distance;
                    }
                }
                B3_ASSERT(bestIndex >= 0);

                Vector3 normal = planes[bestIndex].normal;

                // cA is the projection of the sphere center onto to the hull
                Vector3 cA = b3MulAdd(center, radiusA - b3Dot(b3Sub(center, distanceOutput.pointA), normal), normal);

                // cB is the deepest point on the sphere with respect to the reference f
                Vector3 cB = b3MulSub(center, radiusB, normal);

                Vector3 point = b3Lerp(cA, cB, 0.5f);

                // Manifold in frame A
                manifold.normal = normal;
                manifold.pointCount = 1;

                ref B3LocalManifoldPoint pt = ref manifold.points[0];
                pt.point = point;
                pt.separation = bestDistance - radius;
                pt.pair = b3FeaturePair_single;
            }
        }

        /// <summary>
        /// Collide two capsules.
        /// </summary>
        public static void b3CollideCapsules(ref B3LocalManifold manifold, int capacity, in B3Capsule capsuleA, in B3Capsule capsuleB,
            B3Transform transformBtoA)
        {
            manifold.pointCount = 0;

            if (capacity < 2)
            {
                return;
            }

            // Work in shapeA coordinates
            Vector3 centerA1 = capsuleA.center1;
            Vector3 centerA2 = capsuleA.center2;
            Vector3 centerB1 = b3TransformPoint(transformBtoA, capsuleB.center1);
            Vector3 centerB2 = b3TransformPoint(transformBtoA, capsuleB.center2);

            float radius = capsuleA.radius + capsuleB.radius;
            float maxDistance = radius + B3_SPECULATIVE_DISTANCE;

            B3SegmentDistanceResult result = b3SegmentDistance(centerA1, centerA2, centerB1, centerB2);
            Vector3 offset = b3Sub(result.point2, result.point1);
            float distanceSquared = b3LengthSquared(offset);
            float linearSlop = B3_LINEAR_SLOP;
            float minDistance = 0.01f * linearSlop;

            if (distanceSquared > maxDistance * maxDistance || distanceSquared < minDistance * minDistance)
            {
                // We found a separating axis
                return;
            }

            float lengthA = 0.0f;
            Vector3 segmentA = b3Sub(centerA2, centerA1);
            Vector3 edgeA = b3GetLengthAndNormalize(ref lengthA, segmentA);
            if (lengthA < B3_MIN_CAPSULE_LENGTH)
            {
                return;
            }

            float lengthB = 0.0f;
            Vector3 segmentB = b3Sub(centerB2, centerB1);
            Vector3 edgeB = b3GetLengthAndNormalize(ref lengthB, segmentB);
            if (lengthB < B3_MIN_CAPSULE_LENGTH)
            {
                return;
            }

            // Parallel edges: |eA x eB| = sin(alpha)
            float alphaTol = 0.05f;
            float alphaTolSqr = alphaTol * alphaTol;
            Vector3 axis = b3Cross(edgeA, edgeB);

            // Try to create two contact points if the capsules are nearly parallel
            if (b3LengthSquared(axis) < alphaTolSqr)
            {
                // Clip segment B against side planes of segment A

                // Sides planes of A
                B3FixedArray2<B3Plane> planesA = default;
                planesA[0].normal = b3Neg(edgeA);
                planesA[0].offset = -b3Dot(edgeA, capsuleA.center1);
                planesA[1].normal = edgeA;
                planesA[1].offset = b3Dot(edgeA, capsuleA.center2);

                // Clip points for B
                B3FixedArray2<B3ClipVertex> verticesB = default;
                verticesB[0].position = centerB1;
                verticesB[0].separation = 0.0f;
                verticesB[0].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 0, B3FeatureOwner.b3_featureShapeA, 0);
                verticesB[1].position = centerB2;
                verticesB[1].separation = 0.0f;
                verticesB[1].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 1, B3FeatureOwner.b3_featureShapeA, 1);

                int pointCount = b3ClipSegment(verticesB, planesA[0]);
                if (pointCount == 2)
                {
                    pointCount = b3ClipSegment(verticesB, planesA[1]);
                }

                if (pointCount == 2)
                {
                    // Closest points on A to the clipped points on B.
                    Vector3 closestPoint1 = b3PointToSegmentDistance(centerA1, centerA2, verticesB[0].position);
                    Vector3 closestPoint2 = b3PointToSegmentDistance(centerA1, centerA2, verticesB[1].position);

                    float distance1 = b3Distance(closestPoint1, verticesB[0].position);
                    float distance2 = b3Distance(closestPoint2, verticesB[1].position);
                    if (distance1 <= radius && distance2 <= radius)
                    {
                        if (distance1 < minDistance || distance2 < minDistance)
                        {
                            // Avoid divide by zero
                            return;
                        }

                        Vector3 normal1 = b3MulSV(1.0f / distance1, b3Sub(verticesB[0].position, closestPoint1));
                        Vector3 normal2 = b3MulSV(1.0f / distance2, b3Sub(verticesB[1].position, closestPoint2));
                        Vector3 normal3 = b3Normalize(b3Add(normal1, normal2));
                        float radiusA = capsuleA.radius;
                        float radiusB = capsuleB.radius;

                        // Contact is at the midpoint: 0.5 * (((vB.pos + rA*nK) + cP) - rB*n)
                        Vector3 point1 = b3MulSV(0.5f, b3MulSub(b3Add(b3MulAdd(verticesB[0].position, radiusA, normal1), closestPoint1), radiusB, normal3));
                        Vector3 point2 = b3MulSV(0.5f, b3MulSub(b3Add(b3MulAdd(verticesB[1].position, radiusA, normal2), closestPoint2), radiusB, normal3));

                        // Manifold in frame A
                        manifold.normal = normal3;
                        manifold.pointCount = 2;

                        ref B3LocalManifoldPoint pt1 = ref manifold.points[0];
                        pt1.point = point1;
                        pt1.separation = distance1 - radius;
                        pt1.pair = verticesB[0].pair;

                        ref B3LocalManifoldPoint pt2 = ref manifold.points[1];
                        pt2.point = point2;
                        pt2.separation = distance2 - radius;
                        pt2.pair = verticesB[1].pair;

                        return;
                    }
                }
            }

            float distance = 0.0f;
            Vector3 normal = b3GetLengthAndNormalize(ref distance, offset);
            // Contact at the midpoint 0.5 * (((p1 + rA*n) + p2) - rB*n)
            Vector3 point = b3MulSV(0.5f, b3MulSub(b3Add(b3MulAdd(result.point1, capsuleA.radius, normal), result.point2), capsuleB.radius, normal));

            // Manifold in frame A
            manifold.normal = normal;
            manifold.pointCount = 1;

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = distance - radius;
            pt.pair = b3FeaturePair_single;
        }

        public static bool b3BuildHullFaceAndCapsuleContact(ref B3LocalManifold manifold, B3HullData hullA, in B3Capsule capsuleB,
            B3Transform transformBtoA, B3SeparatingAxis query)
        {
            // Work in shapeA coordinates
            ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hullA);

            // Clip the capsule edge against the side planes of the reference face
            int refFace = query.indexA;
            B3Plane refPlane = planes[refFace];

            B3FixedArray2<B3ClipVertex> segmentB = default;
            segmentB[0].position = b3TransformPoint(transformBtoA, capsuleB.center1);
            segmentB[0].separation = 0.0f;
            segmentB[0].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 0, B3FeatureOwner.b3_featureShapeA, 0);
            segmentB[1].position = b3TransformPoint(transformBtoA, capsuleB.center2);
            segmentB[1].separation = 0.0f;
            segmentB[1].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 1, B3FeatureOwner.b3_featureShapeA, 1);

            int pointCount = b3ClipSegmentToHullFace(segmentB, hullA, refFace);
            if (pointCount < 2)
            {
                return false;
            }

            float distance1 = b3PlaneSeparation(refPlane, segmentB[0].position);
            float distance2 = b3PlaneSeparation(refPlane, segmentB[1].position);
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;

            if (distance1 <= speculativeDistance || distance2 <= speculativeDistance)
            {
                Vector3 normal = refPlane.normal;
                Vector3 point1 = b3MulSub(segmentB[0].position, 0.5f * (distance1 + capsuleB.radius), normal);
                Vector3 point2 = b3MulSub(segmentB[1].position, 0.5f * (distance2 + capsuleB.radius), normal);

                // Manifold in frame A
                manifold.normal = normal;
                manifold.pointCount = 2;

                ref B3LocalManifoldPoint pt1 = ref manifold.points[0];
                pt1.point = point1;
                pt1.separation = distance1 - capsuleB.radius;
                pt1.pair = segmentB[0].pair;

                ref B3LocalManifoldPoint pt2 = ref manifold.points[1];
                pt2.point = point2;
                pt2.separation = distance2 - capsuleB.radius;
                pt2.pair = segmentB[1].pair;

                return true;
            }

            return false;
        }

        public static bool b3BuildHullAndCapsuleEdgeContact(ref B3LocalManifold manifold, int capacity, B3HullData hullA,
            in B3Capsule capsuleB, B3Transform transformBtoA, B3SeparatingAxis query)
        {
            if (capacity < 1)
            {
                return false;
            }

            // Work in shapeA coordinates

            Vector3 pc = b3TransformPoint(transformBtoA, capsuleB.center1);
            Vector3 qc = b3TransformPoint(transformBtoA, capsuleB.center2);
            Vector3 ec = b3Sub(qc, pc);

            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hullA);
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hullA);

            ref readonly B3HullHalfEdge edge2 = ref edges[query.indexB];
            ref readonly B3HullHalfEdge twin2 = ref edges[edge2.twin];
            Vector3 ph = points[edge2.origin];
            Vector3 qh = points[twin2.origin];
            Vector3 eh = b3Sub(qh, ph);

            Vector3 normal = query.normal;

            B3SegmentDistanceResult result = b3LineDistance(ph, eh, pc, ec);

            if (b3IsWithinSegments(result) == false)
            {
                // closest point beyond end points
                return false;
            }

            Vector3 point = b3MulSV(0.5f, b3Add(b3MulSub(result.point1, capsuleB.radius, normal), result.point2));
            float separation = b3Dot(normal, b3Sub(result.point2, result.point1));
            B3_VALIDATE(b3AbsFloat(separation - query.separation) < B3_LINEAR_SLOP);

            // Manifold in frame A
            manifold.normal = normal;
            manifold.pointCount = 1;

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = separation - capsuleB.radius;
            pt.pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, query.indexA, B3FeatureOwner.b3_featureShapeB, query.indexB);
            return true;
        }

        /// <summary>
        /// Collide a hull and a capsule.
        /// </summary>
        public static void b3CollideHullAndCapsule(ref B3LocalManifold manifold, int capacity, B3HullData hullA, in B3Capsule capsuleB,
            B3Transform transformBtoA, ref B3SimplexCache cache)
        {
            manifold.pointCount = 0;

            if (capacity < 2)
            {
                return;
            }

            // Work in shapeA coordinates
            B3DistanceInput distanceInput = default;
            distanceInput.proxyA = new B3ShapeProxy(b3GetHullPoints(hullA), hullA.vertexCount, 0.0f);
            distanceInput.proxyB = new B3ShapeProxy(b3GetCapsulePoints(capsuleB), 2, 0.0f);
            distanceInput.transform = transformBtoA;
            distanceInput.useRadii = false;

            B3DistanceOutput distanceOutput = b3ShapeDistance(distanceInput, ref cache, default, 0);
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;

            if (distanceOutput.distance > capsuleB.radius + speculativeDistance)
            {
                // We found a separating axis
                cache = new B3SimplexCache();
                return;
            }

            if (distanceOutput.distance > 100.0f * FLT_EPSILON)
            {
                ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(hullA);

                // Shallow penetration
                Vector3 delta = distanceOutput.normal;
                int refFace = b3FindHullSupportFace(hullA, delta);
                B3Plane refPlane = planes[refFace];

                // Try to create two contact points if closest
                // points difference is nearly parallel to face normal
                float kTolerance = 0.998f;
                if (b3AbsFloat(b3Dot(refPlane.normal, delta)) > kTolerance)
                {
                    // Clip capsule segment against side planes of reference face
                    B3FixedArray2<B3ClipVertex> verticesB = default;
                    verticesB[0].position = b3TransformPoint(transformBtoA, capsuleB.center1);
                    verticesB[0].separation = 0.0f;
                    verticesB[0].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 0, B3FeatureOwner.b3_featureShapeA, 0);
                    verticesB[1].position = b3TransformPoint(transformBtoA, capsuleB.center2);
                    verticesB[1].separation = 0.0f;
                    verticesB[1].pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, 1, B3FeatureOwner.b3_featureShapeA, 1);

                    int pointCount = b3ClipSegmentToHullFace(verticesB, hullA, refFace);

                    if (pointCount == 2)
                    {
                        float distance1 = b3PlaneSeparation(refPlane, verticesB[0].position);
                        float distance2 = b3PlaneSeparation(refPlane, verticesB[1].position);
                        if (distance1 <= capsuleB.radius + speculativeDistance || distance2 <= capsuleB.radius + speculativeDistance)
                        {
                            Vector3 normal = refPlane.normal;
                            Vector3 point1 = b3MulSub(verticesB[0].position, 0.5f * (capsuleB.radius + distance1), normal);
                            Vector3 point2 = b3MulSub(verticesB[1].position, 0.5f * (capsuleB.radius + distance2), normal);

                            // Manifold in frame A
                            manifold.normal = normal;
                            manifold.pointCount = 2;

                            ref B3LocalManifoldPoint pt1 = ref manifold.points[0];
                            pt1.point = point1;
                            pt1.separation = distance1 - capsuleB.radius;
                            pt1.pair = verticesB[0].pair;

                            ref B3LocalManifoldPoint pt2 = ref manifold.points[1];
                            pt2.point = point2;
                            pt2.separation = distance2 - capsuleB.radius;
                            pt2.pair = verticesB[1].pair;

                            return;
                        }
                    }
                }

                // Create contact from closest points
                Vector3 point = b3MulSV(0.5f, b3Add(b3MulSub(distanceOutput.pointA, capsuleB.radius, delta), distanceOutput.pointB));

                // Manifold in frame A
                manifold.normal = delta;
                manifold.pointCount = 1;

                ref B3LocalManifoldPoint pt = ref manifold.points[0];
                pt.point = point;
                pt.separation = distanceOutput.distance - capsuleB.radius;
                pt.pair = b3FeaturePair_single;
                return;
            }

            // Deep penetration

            B3SeparatingAxis faceQuery = b3QueryFaceDirectionHullAndCapsule(hullA, capsuleB, transformBtoA);
            if (faceQuery.separation > capsuleB.radius)
            {
                // We found a separating axis
                return;
            }

            B3SeparatingAxis edgeQuery = b3QueryEdgeDirectionHullAndCapsule(hullA, capsuleB, transformBtoA);
            if (edgeQuery.separation > capsuleB.radius)
            {
                // We found a separating axis
                return;
            }

            // Create face contact
            float faceSeparation = faceQuery.separation - capsuleB.radius;
            b3BuildHullFaceAndCapsuleContact(ref manifold, hullA, capsuleB, transformBtoA, faceQuery);
            B3_VALIDATE(manifold.pointCount == 0 || manifold.pointCount == 2);
            if (manifold.pointCount == 2)
            {
                // This becomes the clipped separation.
                faceSeparation = b3MinFloat(manifold.points[0].separation, manifold.points[1].separation);
            }

            // Is there a valid edge-edge axis?
            if (edgeQuery.indexA == B3_NULL_INDEX)
            {
                return;
            }

            // Face contact can be empty if it does not realize the axis of minimum penetration.
            // Create edge contact if face contact fails or edge contact is significantly better!
            float linearSlop = B3_LINEAR_SLOP;
            float edgeSeparation = edgeQuery.separation - capsuleB.radius;
            if (manifold.pointCount == 0 || edgeSeparation > faceSeparation + linearSlop)
            {
                // Edge contact
                b3BuildHullAndCapsuleEdgeContact(ref manifold, capacity, hullA, capsuleB, transformBtoA, edgeQuery);
            }
        }

        /// <summary>
        /// Reduce the manifold points to a maximum of 4 points.
        /// Note: this modifies the input point array to improve performance
        /// </summary>
        public static void b3ReduceManifoldPoints(ref B3LocalManifold manifold, int capacity, Span<B3LocalManifoldPoint> points, int count)
        {
            if (capacity < 4)
            {
                return;
            }

            if (count <= 4)
            {
                for (int i = 0; i < count; ++i)
                {
                    manifold.points[i] = points[i];
                }

                manifold.pointCount = count;
                return;
            }

            Vector3 normal = manifold.normal;
            // float linearSlop = B3_LINEAR_SLOP;
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;
            float tolSqr = speculativeDistance * speculativeDistance;

            // This bias is very important for contact point consistency across time steps.
            // It creates a pecking order to avoid flickering between candidates with similar scores.
            float bias = 0.95f;

            // Step 1: find extreme point that is touching
            int bestIndex = B3_NULL_INDEX;
            float bestScore = -float.MaxValue;

            // Arbitrary tangent direction
            // b3Vec3 perp1 = b3Perp( normal );
            // b3Vec3 perp2 = b3Cross( perp1, normal );
            // b3Vec3 searchDirection = -0.4535961214255773f * perp1 + 0.8912073600614354f * perp2;
            Vector3 searchDirection = b3ArbitraryPerp(normal);
            for (int index = 0; index < count; ++index)
            {
                ref B3LocalManifoldPoint pt = ref points[index];

                if (pt.separation > speculativeDistance)
                {
                    continue;
                }

                // The deeper the better
                float score = -pt.separation + b3Dot(searchDirection, pt.point);
                if (bias * score > bestScore)
                {
                    bestIndex = index;
                    bestScore = score;
                }
            }

            B3_VALIDATE(0 <= bestIndex && bestIndex < count);
            if (bestIndex == B3_NULL_INDEX)
            {
                manifold.pointCount = 0;
                return;
            }

            manifold.points[0] = points[bestIndex];
            manifold.pointCount = 1;

            // Remove best point from array
            points[bestIndex] = points[count - 1];
            count -= 1;

            Vector3 a = manifold.points[0].point;

            // Step 2: Find farthest point in 2D
            bestScore = 0.0f;
            bestIndex = B3_NULL_INDEX;

            for (int index = 0; index < count; ++index)
            {
                Vector3 p = points[index].point;
                Vector3 d = b3Sub(p, a);
                Vector3 v = b3MulSub(d, b3Dot(d, normal), normal);
                float distanceSquared = b3LengthSquared(v);
                float separation = b3MaxFloat(0.0f, -points[index].separation);
                float score = distanceSquared + 4.0f * separation * separation;
                if (bias * score > bestScore)
                {
                    bestScore = score;
                    bestIndex = index;
                }
            }

            if (bestScore < tolSqr)
            {
                return;
            }

            B3_ASSERT(0 <= bestIndex && bestIndex < count);
            manifold.points[1] = points[bestIndex];
            manifold.pointCount = 2;

            // Remove best point from array
            points[bestIndex] = points[count - 1];
            count -= 1;

            Vector3 b = manifold.points[1].point;

            // Step 3: Find the point with the maximum triangular area
            bestScore = tolSqr;
            bestIndex = B3_NULL_INDEX;
            float bestSignedArea = 0.0f;
            Vector3 ba = b3Sub(b, a);
            for (int index = 0; index < count; ++index)
            {
                Vector3 p = points[index].point;
                float signedArea = b3Dot(normal, b3Cross(ba, b3Sub(p, a)));
                float score = b3AbsFloat(signedArea);
                if (bias * score >= bestScore)
                {
                    bestScore = score;
                    bestIndex = index;
                    bestSignedArea = signedArea;
                }
            }

            if (bestIndex == B3_NULL_INDEX)
            {
                return;
            }

            B3_ASSERT(bestIndex != B3_NULL_INDEX);

            manifold.points[2] = points[bestIndex];
            manifold.pointCount = 3;
            points[bestIndex] = points[count - 1];
            count -= 1;

            Vector3 c = manifold.points[2].point;

            // Step 4: get the point that adds the most area outside the current triangle
            bestScore = tolSqr;
            bestIndex = B3_NULL_INDEX;
            float sign = bestSignedArea < 0.0f ? -1.0f : 1.0f;
            for (int index = 0; index < count; ++index)
            {
                Vector3 p = points[index].point;
                float u1 = sign * b3Dot(normal, b3Cross(b3Sub(p, a), ba));
                float u2 = sign * b3Dot(normal, b3Cross(b3Sub(p, b), b3Sub(c, b)));
                float u3 = sign * b3Dot(normal, b3Cross(b3Sub(p, c), b3Sub(a, c)));
                float score = b3MaxFloat(u1, b3MaxFloat(u2, u3));

                if (bias * score > bestScore)
                {
                    bestScore = score;
                    bestIndex = index;
                }
            }

            if (bestIndex != B3_NULL_INDEX)
            {
                manifold.points[manifold.pointCount] = points[bestIndex];
                manifold.pointCount += 1;
            }
        }

        public static int b3BuildPolygon(Span<B3ClipVertex> @out, B3Transform transform, B3HullData hull, int incFace, B3Plane refPlane)
        {
            ReadOnlySpan<B3HullFace> faces = b3GetHullFaces(hull);
            ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(hull);
            ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);

            ref readonly B3HullFace face = ref faces[incFace];
            int edgeIndex = face.edge;
            B3_ASSERT(edges[edgeIndex].face == incFace);

            int outCount = 0;

            B3Matrix3 matrix = b3MakeMatrixFromQuat(transform.q);

            do
            {
                ref readonly B3HullHalfEdge edge = ref edges[edgeIndex];

                int nextEdgeIndex = edge.next;
                ref readonly B3HullHalfEdge next = ref edges[nextEdgeIndex];

                B3ClipVertex vertex = default;
                vertex.position = b3Add(b3MulMV(matrix, points[next.origin]), transform.p);
                vertex.separation = b3PlaneSeparation(refPlane, vertex.position);
                vertex.pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeB, edgeIndex, B3FeatureOwner.b3_featureShapeB, nextEdgeIndex);

                @out[outCount] = vertex;
                outCount += 1;

                edgeIndex = nextEdgeIndex;
            }
            while (edgeIndex != face.edge && outCount < B3_MAX_CLIP_POINTS);

            B3_VALIDATE(b3ValidatePolygon(@out, outCount));

            return outCount;
        }

        public static bool b3BuildFaceAContact(ref B3LocalManifold manifold, int capacity, B3HullData hullA, B3HullData hullB,
            B3Transform transformBtoA, B3SeparatingAxis query, ref B3SATCache cache)
        {
            B3_ASSERT(capacity > 0);
            B3_VALIDATE(query.type == B3SeparatingFeature.b3_faceAxisA);
            B3_VALIDATE(0 <= query.indexA && query.indexA < hullA.faceCount);
            B3_VALIDATE(0 <= query.indexB && query.indexB < hullB.vertexCount);

            ReadOnlySpan<B3HullFace> facesA = b3GetHullFaces(hullA);
            ReadOnlySpan<B3HullHalfEdge> edgesA = b3GetHullEdges(hullA);
            ReadOnlySpan<B3Plane> planesA = b3GetHullPlanes(hullA);
            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA);

            // Reference face
            int refFace = query.indexA;
            B3Plane refPlane = planesA[refFace];

            // Find incident face
            Vector3 refNormalInB = b3InvRotateVector(transformBtoA.q, refPlane.normal);
            int incFace = b3FindIncidentFace(hullB, refNormalInB, query.indexB);

            // Build clip polygon from incident face in frame A
            B3FixedArray64<B3ClipVertex> buffer1 = default;
            B3FixedArray64<B3ClipVertex> buffer2 = default;
            int pointCount = b3BuildPolygon(buffer1, transformBtoA, hullB, incFace, refPlane);

            // Clip incident face against side planes of reference face
            Span<B3ClipVertex> input = buffer1;
            Span<B3ClipVertex> output = buffer2;

            ref readonly B3HullFace face = ref facesA[refFace];
            int edgeIndex = face.edge;

            do
            {
                ref readonly B3HullHalfEdge edge = ref edgesA[edgeIndex];
                int nextEdgeIndex = edge.next;
                ref readonly B3HullHalfEdge next = ref edgesA[nextEdgeIndex];
                Vector3 vertex1 = pointsA[edge.origin];
                Vector3 vertex2 = pointsA[next.origin];
                Vector3 tangent = b3Normalize(b3Sub(vertex2, vertex1));
                Vector3 binormal = b3Cross(tangent, refPlane.normal);

                B3Plane clipPlane = b3MakePlaneFromNormalAndPoint(binormal, vertex1);

                pointCount = b3ClipPolygon(output, input, pointCount, clipPlane, edgeIndex, refPlane);
                B3_ASSERT(pointCount <= B3_MAX_CLIP_POINTS);

                Span<B3ClipVertex> temp = input;
                input = output;
                output = temp;

                if (pointCount < 3)
                {
                    cache = new B3SATCache();
                    return false;
                }

                edgeIndex = nextEdgeIndex;
            }
            while (edgeIndex != face.edge);

            pointCount = b3MinInt(pointCount, B3_MAX_CLIP_POINTS);

            B3FixedArray64<B3LocalManifoldPoint> points = default;
            float minSeparation = float.MaxValue;

            manifold.normal = refPlane.normal;

            for (int i = 0; i < pointCount; ++i)
            {
                ref B3ClipVertex clipPoint = ref input[i];
                ref B3LocalManifoldPoint pt = ref points[i];
                pt = new B3LocalManifoldPoint();

                // Using the half-way point keeps the points in the same position when swapping reference face from A to B.
                Vector3 point = b3MulSub(clipPoint.position, 0.5f * clipPoint.separation, refPlane.normal);

                // Old way of pushing onto the reference face.
                // b3Vec3 point = clipPoint->position - clipPoint->separation * refPlane.normal;

                pt.point = point;
                pt.separation = clipPoint.separation;
                pt.pair = clipPoint.pair;

                minSeparation = b3MinFloat(minSeparation, clipPoint.separation);
            }

            if (minSeparation >= B3_SPECULATIVE_DISTANCE)
            {
                cache = new B3SATCache();
                return false;
            }

            b3ReduceManifoldPoints(ref manifold, capacity, points, pointCount);

            // Save cache
            cache.separation = minSeparation;
            cache.type = (byte)B3SeparatingFeature.b3_faceAxisA;
            cache.indexA = (byte)query.indexA;
            cache.indexB = (byte)query.indexB;

            return true;
        }

        public static bool b3BuildFaceBContact(ref B3LocalManifold manifold, int capacity, B3HullData hullA, B3HullData hullB,
            B3Transform transformBtoA, B3SeparatingAxis query, ref B3SATCache cache)
        {
            B3_VALIDATE(query.type == B3SeparatingFeature.b3_faceAxisB);

            B3Transform transformAtoB = b3InvertTransform(transformBtoA);
            B3SeparatingAxis flippedQuery = new B3SeparatingAxis
            {
                normal = b3Neg(query.normal),
                separation = query.separation,
                indexA = query.indexB,
                indexB = query.indexA,
                type = B3SeparatingFeature.b3_faceAxisA,
            };

            bool touching = b3BuildFaceAContact(ref manifold, capacity, hullB, hullA, transformAtoB, flippedQuery, ref cache);
            if (touching == false)
            {
                cache = new B3SATCache();
                return false;
            }

            // Results are in frame B, need to transform them into frame A
            B3Matrix3 matrix = b3MakeMatrixFromQuat(transformBtoA.q);

            // Transform and flip normal so it points from A to B, even though the B has the reference face.
            manifold.normal = b3Neg(b3MulMV(matrix, manifold.normal));

            // Transform points from frame B to frame A.
            // Also flip the pairs to ensure correct matches.
            for (int i = 0; i < manifold.pointCount; ++i)
            {
                ref B3LocalManifoldPoint pt = ref manifold.points[i];
                pt.point = b3Add(b3MulMV(matrix, pt.point), transformBtoA.p);
                pt.pair = b3FlipPair(pt.pair);
            }

            cache.type = (byte)B3SeparatingFeature.b3_faceAxisB;
            cache.indexA = (byte)query.indexA;
            cache.indexB = (byte)query.indexB;

            return true;
        }

        public static bool b3BuildEdgeContact(ref B3LocalManifold manifold, B3HullData hullA, B3HullData hullB, B3Transform transformBtoA,
            B3SeparatingAxis query, ref B3SATCache cache)
        {
            B3_VALIDATE(query.type == B3SeparatingFeature.b3_edgePairAxis);
            B3_VALIDATE(0 <= query.indexA && query.indexA < hullA.edgeCount);
            B3_VALIDATE(0 <= query.indexB && query.indexB < hullB.edgeCount);

            // Work in shapeA coordinates
            ReadOnlySpan<B3HullHalfEdge> edgesA = b3GetHullEdges(hullA);
            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA);

            ReadOnlySpan<B3HullHalfEdge> edgesB = b3GetHullEdges(hullB);
            ReadOnlySpan<Vector3> pointsB = b3GetHullPoints(hullB);

            // B3_VALIDATE( query.separation <= 2.0f * B3_SPECULATIVE_DISTANCE );

            ref readonly B3HullHalfEdge edgeA = ref edgesA[query.indexA];
            ref readonly B3HullHalfEdge twinA = ref edgesA[edgeA.twin];
            Vector3 pA = pointsA[edgeA.origin];
            Vector3 qA = pointsA[twinA.origin];
            Vector3 eA = b3Sub(qA, pA);

            ref readonly B3HullHalfEdge edgeB = ref edgesB[query.indexB];
            ref readonly B3HullHalfEdge twinB = ref edgesB[edgeB.twin];
            Vector3 pB = b3TransformPoint(transformBtoA, pointsB[edgeB.origin]);
            Vector3 qB = b3TransformPoint(transformBtoA, pointsB[twinB.origin]);
            Vector3 eB = b3Sub(qB, pB);

            Vector3 normal = query.normal;
            B3SegmentDistanceResult result = b3LineDistance(pA, eA, pB, eB);

            if (b3IsWithinSegments(result) == false)
            {
                cache = new B3SATCache();
                return false;
            }

            // This can slide off the end from caching
            float separation = b3Dot(normal, b3Sub(result.point2, result.point1));
            Vector3 point = b3MulSV(0.5f, b3Add(result.point1, result.point2));

            // Result in frame A
            manifold.normal = normal;
            manifold.pointCount = 1;

            ref B3LocalManifoldPoint pt = ref manifold.points[0];
            pt.point = point;
            pt.separation = separation;
            pt.pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, query.indexA, B3FeatureOwner.b3_featureShapeB, query.indexB);

            // Save cache
            cache.separation = separation;
            cache.type = (byte)B3SeparatingFeature.b3_edgePairAxis;
            cache.indexA = (byte)query.indexA;
            cache.indexB = (byte)query.indexB;

            return true;
        }

        public static B3AxisQuery b3ComputeSeparatingAxisAtWidth(B3HullData hullA, B3HullData hullB, B3Transform xfB, bool earlyReturn, int simdWidth)
        {
            if (simdWidth == 8)
            {
                return b3ComputeSeparatingAxisW8(hullA, hullB, xfB, earlyReturn);
            }

            return b3ComputeSeparatingAxisW4(hullA, hullB, xfB, earlyReturn);
        }

        public static B3AxisQuery b3ComputeSeparatingAxis(B3HullData hullA, B3HullData hullB, B3Transform xfB, bool earlyReturn)
        {
            return b3ComputeSeparatingAxisAtWidth(hullA, hullB, xfB, earlyReturn, b3GetSIMDWidth());
        }

        public static void b3CollideHullsAtWidth(ref B3LocalManifold manifold, int capacity, B3HullData hullA, B3HullData hullB,
            B3Transform transformBtoA, ref B3SATCache cache, int simdWidth)
        {
            manifold.pointCount = 0;

            if (capacity < 4)
            {
                return;
            }

            // Work in shapeA coordinates
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;

            float linearSlop = B3_LINEAR_SLOP;
            ReadOnlySpan<B3HullHalfEdge> edgesA = b3GetHullEdges(hullA);
            ReadOnlySpan<B3Plane> planesA = b3GetHullPlanes(hullA);
            ReadOnlySpan<Vector3> pointsA = b3GetHullPoints(hullA);

            ReadOnlySpan<B3HullHalfEdge> edgesB = b3GetHullEdges(hullB);
            ReadOnlySpan<B3Plane> planesB = b3GetHullPlanes(hullB);
            ReadOnlySpan<Vector3> pointsB = b3GetHullPoints(hullB);

            cache.hit = 0;

            // Attempt to use the cache to speed up collision
            switch (cache.type)
            {
                case (byte)B3SeparatingFeature.b3_invalidAxis:
                    break;

                case (byte)B3SeparatingFeature.b3_faceAxisA:
                    {
                        B3_ASSERT(cache.indexA < hullA.faceCount);

                        // Check for separation using cached face
                        B3Plane plane = planesA[cache.indexA];
                        Vector3 searchDirectionInB = b3Neg(b3InvRotateVector(transformBtoA.q, plane.normal));

                        int vertexIndex = b3FindHullSupportVertex(hullB, searchDirectionInB);
                        Vector3 support = b3TransformPoint(transformBtoA, pointsB[vertexIndex]);
                        float separation = b3PlaneSeparation(plane, support);

                        if (separation >= speculativeDistance)
                        {
                            // Cache hit, shapes are separated
                            cache.hit = 1;
                            return;
                        }

                        // Attempt face contact using cached feature
                        B3SeparatingAxis faceQuery = default;
                        faceQuery.normal = plane.normal;
                        faceQuery.separation = 0.0f;
                        faceQuery.indexA = cache.indexA;
                        faceQuery.indexB = vertexIndex;
                        faceQuery.type = B3SeparatingFeature.b3_faceAxisA;

                        B3SATCache localCache = default;
                        bool touching = b3BuildFaceAContact(ref manifold, capacity, hullA, hullB, transformBtoA, faceQuery, ref localCache);
                        if (touching == true && b3AbsFloat(cache.separation - localCache.separation) < linearSlop)
                        {
                            // Cache hit, contact points generated
                            cache.hit = 1;
                            return;
                        }
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_faceAxisB:
                    {
                        B3_ASSERT(cache.indexB < hullB.faceCount);

                        // Check for separation using cached face
                        B3Plane plane = planesB[cache.indexB];
                        Vector3 searchDirectionInA = b3Neg(b3RotateVector(transformBtoA.q, plane.normal));

                        // todo use b3GetSupportWide
                        int vertexIndex = b3FindHullSupportVertex(hullA, searchDirectionInA);
                        Vector3 support = b3InvTransformPoint(transformBtoA, pointsA[vertexIndex]);
                        float separation = b3PlaneSeparation(plane, support);

                        if (separation >= speculativeDistance)
                        {
                            // Cache hit, shapes are separated
                            cache.hit = 1;
                            return;
                        }

                        // Attempt face contact using cached feature
                        B3SeparatingAxis faceQuery = default;
                        faceQuery.normal = b3Neg(plane.normal);
                        faceQuery.separation = 0.0f;
                        faceQuery.indexA = vertexIndex;
                        faceQuery.indexB = cache.indexB;
                        faceQuery.type = B3SeparatingFeature.b3_faceAxisB;

                        B3SATCache localCache = default;
                        bool touching = b3BuildFaceBContact(ref manifold, capacity, hullA, hullB, transformBtoA, faceQuery, ref localCache);
                        if (touching == true && b3AbsFloat(cache.separation - localCache.separation) < linearSlop)
                        {
                            // Cache hit, contact points generated
                            cache.hit = 1;
                            return;
                        }
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_edgePairAxis:
                    {
                        int indexA = cache.indexA;
                        ref readonly B3HullHalfEdge edge1 = ref edgesA[indexA];
                        ref readonly B3HullHalfEdge twin1 = ref edgesA[indexA + 1];
                        B3_ASSERT(edge1.twin == indexA + 1 && twin1.twin == indexA);

                        Vector3 pA = pointsA[edge1.origin];
                        Vector3 qA = pointsA[twin1.origin];
                        Vector3 eA = b3Sub(qA, pA);

                        Vector3 uA = planesA[edge1.face].normal;
                        Vector3 vA = planesA[twin1.face].normal;

                        int indexB = cache.indexB;
                        ref readonly B3HullHalfEdge edge2 = ref edgesB[indexB];
                        ref readonly B3HullHalfEdge twin2 = ref edgesB[indexB + 1];
                        B3_ASSERT(edge2.twin == indexB + 1 && twin2.twin == indexB);

                        Vector3 pB = b3TransformPoint(transformBtoA, pointsB[edge2.origin]);
                        Vector3 qB = b3TransformPoint(transformBtoA, pointsB[twin2.origin]);
                        Vector3 eB = b3Sub(qB, pB);

                        Vector3 uB = b3RotateVector(transformBtoA.q, planesB[edge2.face].normal);
                        Vector3 vB = b3RotateVector(transformBtoA.q, planesB[twin2.face].normal);

                        // flipping the signs of u2 and v2
                        // cross(v2, u2) == cross(-v2, -u2)
                        // so we still use -e2
                        // but we can also use e1 = cross(u1, v1) and e2 = cross(u2, v2)
                        float cba = b3Dot(uB, eA);
                        float dba = b3Dot(vB, eA);
                        float adc = -b3Dot(uA, eB);
                        float bdc = -b3Dot(vA, eB);

                        if (cba * dba < 0.0f && adc * bdc < 0.0f && cba * bdc > 0.0f)
                        {
                            // Avoid nearly parallel edges that may lead to invalid separation values at the noise floor.
                            float squaredTolerance = B3_PARALLEL_EDGE_TOL * B3_PARALLEL_EDGE_TOL;
                            if (b3MaxFloat(cba * cba, dba * dba) >= squaredTolerance * b3LengthSquared(eA))
                            {
                                // Transform reference center of the first hull into local space of the second hull
                                float t = cba / (cba - dba);
                                Vector3 axis = b3Lerp(uB, vB, t);
                                B3_VALIDATE(b3LengthSquared(axis) > 1000.0f * 1.17549435e-38f);
                                axis = b3Normalize(axis);
                                float separation = b3Dot(axis, b3Sub(qA, qB));

                                if (separation > speculativeDistance)
                                {
                                    // Cache hit, shapes are separated
                                    cache.hit = 1;
                                    return;
                                }

                                // Try to rebuild contact from last features
                                B3SeparatingAxis edgeQuery2 = default;
                                edgeQuery2.normal = b3Neg(axis);
                                edgeQuery2.separation = 0.0f;
                                edgeQuery2.indexA = cache.indexA;
                                edgeQuery2.indexB = cache.indexB;
                                edgeQuery2.type = B3SeparatingFeature.b3_edgePairAxis;

                                B3SATCache localCache = default;
                                bool touching = b3BuildEdgeContact(ref manifold, hullA, hullB, transformBtoA, edgeQuery2, ref localCache);

                                // This separation tolerance may have a big impact on performance in some benchmarks.
                                if (touching && b3AbsFloat(cache.separation - localCache.separation) < linearSlop)
                                {
                                    // Cache hit, contact point generated
                                    cache.hit = 1;
                                    return;
                                }
                            }
                        }
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_manualFaceAxisA:
                    {
                        B3AxisQuery axisQuery2 = b3ComputeSeparatingAxisAtWidth(hullA, hullB, transformBtoA, false, simdWidth);
                        B3SeparatingAxis faceQuery = axisQuery2.faceA;
                        b3BuildFaceAContact(ref manifold, capacity, hullA, hullB, transformBtoA, faceQuery, ref cache);
                        return;
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_manualFaceAxisB:
                    {
                        B3AxisQuery axisQuery3 = b3ComputeSeparatingAxisAtWidth(hullA, hullB, transformBtoA, false, simdWidth);
                        B3SeparatingAxis faceQuery = axisQuery3.faceB;
                        b3BuildFaceBContact(ref manifold, capacity, hullA, hullB, transformBtoA, faceQuery, ref cache);
                        return;
                    }
                    break;

                case (byte)B3SeparatingFeature.b3_manualEdgePairAxis:
                    {
                        B3AxisQuery axisQuery4 = b3ComputeSeparatingAxisAtWidth(hullA, hullB, transformBtoA, false, simdWidth);
                        B3SeparatingAxis edgeQuery3 = axisQuery4.edge;
                        if (edgeQuery3.indexA != B3_NULL_INDEX)
                        {
                            b3BuildEdgeContact(ref manifold, hullA, hullB, transformBtoA, edgeQuery3, ref cache);
                        }
                        return;
                    }
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            manifold.pointCount = 0;
            cache = new B3SATCache();

            B3AxisQuery axisQuery = b3ComputeSeparatingAxisAtWidth(hullA, hullB, transformBtoA, true, simdWidth);

            if (axisQuery.separatedFeature != B3SeparatingFeature.b3_invalidAxis)
            {
                // We found a separating axis
                cache.type = (byte)axisQuery.separatedFeature;

                if (axisQuery.separatedFeature == B3SeparatingFeature.b3_faceAxisA)
                {
                    B3_VALIDATE(axisQuery.faceA.separation > speculativeDistance);
                    cache.separation = axisQuery.faceA.separation;
                    cache.indexA = (byte)axisQuery.faceA.indexA;
                    cache.indexB = (byte)axisQuery.faceA.indexB;
                }
                else if (axisQuery.separatedFeature == B3SeparatingFeature.b3_faceAxisB)
                {
                    B3_VALIDATE(axisQuery.faceB.separation > speculativeDistance);
                    cache.separation = axisQuery.faceB.separation;
                    cache.indexA = (byte)axisQuery.faceB.indexA;
                    cache.indexB = (byte)axisQuery.faceB.indexB;
                }
                else
                {
                    B3_ASSERT(axisQuery.separatedFeature == B3SeparatingFeature.b3_edgePairAxis);
                    B3_VALIDATE(axisQuery.edge.separation > speculativeDistance);
                    cache.separation = axisQuery.edge.separation;
                    cache.indexA = (byte)axisQuery.edge.indexA;
                    cache.indexB = (byte)axisQuery.edge.indexB;
                }
                return;
            }

            B3_VALIDATE(axisQuery.faceA.separation <= speculativeDistance || axisQuery.faceB.separation <= speculativeDistance || axisQuery.edge.separation <= speculativeDistance);

            if (axisQuery.faceA.separation > axisQuery.faceB.separation)
            {
                B3SeparatingAxis faceQuery = axisQuery.faceA;
                B3_VALIDATE(0 <= faceQuery.indexA && faceQuery.indexA < hullA.faceCount);
                B3_VALIDATE(0 <= faceQuery.indexB && faceQuery.indexB < hullB.vertexCount);

                // Face contact A
                b3BuildFaceAContact(ref manifold, capacity, hullA, hullB, transformBtoA, faceQuery, ref cache);

                B3_VALIDATE(cache.indexA < hullA.faceCount);
                B3_VALIDATE(cache.indexB < hullB.vertexCount);
            }
            else
            {
                B3SeparatingAxis faceQuery = axisQuery.faceB;
                B3_VALIDATE(0 <= faceQuery.indexA && faceQuery.indexA < hullA.vertexCount);
                B3_VALIDATE(0 <= faceQuery.indexB && faceQuery.indexB < hullB.faceCount);

                // Face contact B
                b3BuildFaceBContact(ref manifold, capacity, hullA, hullB, transformBtoA, faceQuery, ref cache);

                B3_VALIDATE(cache.indexA < hullA.vertexCount);
                B3_VALIDATE(cache.indexB < hullB.faceCount);
            }

            B3SeparatingAxis edgeQuery = axisQuery.edge;

            if (edgeQuery.indexA == B3_NULL_INDEX)
            {
                // There are no valid edge pairs (all edges parallel)
                return;
            }

            float faceSeparation = b3MaxFloat(axisQuery.faceA.separation, axisQuery.faceB.separation);
            float clipSeparation = cache.separation;
            float edgeTol = linearSlop;

            // Face contact can be empty if it is not the axis of maximum separation. It can also
            // be empty in narrow cases in the speculative region. If that case was important then
            // a GJK fallback would be used. So far it doesn't seem important.
            // Create edge contact if face contact fails or edge contact is significantly better.
            if ((manifold.pointCount == 0 && edgeQuery.separation > faceSeparation) || edgeQuery.separation > clipSeparation + edgeTol)
            {
                B3_ASSERT(0 <= edgeQuery.indexA && edgeQuery.indexA < hullA.edgeCount);
                B3_ASSERT(0 <= edgeQuery.indexB && edgeQuery.indexB < hullB.edgeCount);

                // Edge contact
                B3LocalManifold edgeManifold = default;
                B3LocalManifoldPoint[] edgePoint = new B3LocalManifoldPoint[1];
                edgeManifold.points = edgePoint;

                B3SATCache edgeCache = default;
                b3BuildEdgeContact(ref edgeManifold, hullA, hullB, transformBtoA, edgeQuery, ref edgeCache);

                // It is possible with speculation to have vertex-vertex collision that is missed by SAT,
                // so edge contact yields no points. In that case perhaps the face contact has some points.
                if (edgeManifold.pointCount == 1)
                {
                    // Copy edge manifold out, being careful to preserve manifold point buffer.
                    B3Slice<B3LocalManifoldPoint> points = manifold.points;
                    manifold = edgeManifold;
                    manifold.points = points;
                    manifold.points[0] = edgePoint[0];
                    cache = edgeCache;
                }
            }
        }

        /// <summary>
        /// Collide two hulls.
        /// </summary>
        public static void b3CollideHulls(ref B3LocalManifold manifold, int capacity, B3HullData hullA, B3HullData hullB,
            B3Transform transformBtoA, ref B3SATCache cache)
        {
            b3CollideHullsAtWidth(ref manifold, capacity, hullA, hullB, transformBtoA, ref cache, b3GetSIMDWidth());
        }
    }
}
