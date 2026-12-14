// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3CTZs;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Manifolds;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SimdOps;
using static Box3D.NET.B3TriangleManifolds;

namespace Box3D.NET
{
    public static class B3MeshContacts
    {
        public static bool b3IsSorted(ReadOnlySpan<int> array, int count)
        {
            for (int i = 0; i < count - 1; ++i)
            {
                if (array[i] >= array[i + 1])
                {
                    return false;
                }
            }

            return true;
        }

        public static bool b3CollectTriangleIndicesCallback(Vector3 a, Vector3 b, Vector3 c, int triangleIndex, object context)
        {
            B3TriangleQueryContext triangleContext = (B3TriangleQueryContext)context;
            if (triangleContext.count == triangleContext.capacity)
            {
                int capacity = 2 * triangleContext.capacity;
                int[] indices = b3Bump<int>(triangleContext.arena, capacity);
                b3MemCpy<int>(indices, triangleContext.indices, triangleContext.count);
                triangleContext.indices = indices;
                triangleContext.capacity = capacity;
            }

            triangleContext.indices[triangleContext.count] = triangleIndex;
            triangleContext.count += 1;
            return true;
        }

        public static void b3RefreshCache(B3Contact contact, B3Shape shapeA, B3WorldTransform xfA, in B3AABB bounds, B3Arena arena)
        {
            B3_ASSERT(shapeA.type == B3ShapeType.b3_meshShape || shapeA.type == B3ShapeType.b3_heightShape);

            ref B3MeshContact meshContact = ref contact.meshContact;

            // If the dynamic body didn't move out of the cached query bounds we are done!
            if (b3AABB_Contains(meshContact.queryBounds, bounds))
            {
                if (shapeA.type == B3ShapeType.b3_meshShape)
                {
                    for (int i = 0; i < contact.meshContact.triangleCache.count; ++i)
                    {
                        B3_ASSERT(0 <= contact.meshContact.triangleCache.data[i].triangleIndex && contact.meshContact.triangleCache.data[i].triangleIndex < shapeA.us.mesh.data.triangleCount);
                    }
                }

                return;
            }

            // Enlarge to the query bounds to absorb small movement
            float radius = B3_MAX_AABB_MARGIN + B3_SPECULATIVE_DISTANCE;
            Vector3 extension = new Vector3(radius, radius, radius);
            meshContact.queryBounds.lowerBound = b3Sub(bounds.lowerBound, extension);
            meshContact.queryBounds.upperBound = b3Add(bounds.upperBound, extension);

            // Query triangles
            B3TriangleQueryContext queryContext = new B3TriangleQueryContext
            {
                arena = arena,
                indices = b3Bump<int>(arena, B3_INITIAL_TRIANGLE_CAPACITY),
                capacity = B3_INITIAL_TRIANGLE_CAPACITY,
            };

            // Bounds are in world space. Convert to the local mesh frame. The broadphase bounds are float,
            // so the demoted mesh transform is the matching float world frame (exact in float mode).
            B3Transform meshTransform = b3ToRelativeTransform(xfA, b3Pos_zero);
            B3AABB localBounds = b3AABB_Transform(b3InvertTransform(meshTransform), meshContact.queryBounds);
            if (shapeA.type == B3ShapeType.b3_meshShape)
            {
                b3QueryMesh(shapeA.us.mesh, localBounds, b3CollectTriangleIndicesCallback, queryContext);
            }
            else
            {
                B3_ASSERT(shapeA.type == B3ShapeType.b3_heightShape);
                b3QueryHeightField(shapeA.us.heightField, localBounds, b3CollectTriangleIndicesCallback, queryContext);
            }

            Span<int> triangleIndices = queryContext.indices;
            int triangleCount = queryContext.count;

            // Triangle indices must be sorted to match caches.
            B3_VALIDATE(b3IsSorted(triangleIndices, triangleCount));

            // Create new contact cache and match with old one
            Span<B3ContactCache> contactCache = b3Bump<B3ContactCache>(arena, triangleCount);

            int index2 = 0;
            for (int index1 = 0; index1 < triangleCount; ++index1)
            {
                contactCache[index1] = new B3ContactCache();

                while (index2 < contact.meshContact.triangleCache.count && contact.meshContact.triangleCache.data[index2].triangleIndex < triangleIndices[index1])
                {
                    index2 += 1;
                }

                if (index2 < contact.meshContact.triangleCache.count && contact.meshContact.triangleCache.data[index2].triangleIndex == triangleIndices[index1])
                {
                    contactCache[index1] = contact.meshContact.triangleCache.data[index2].cache;
                }
            }

            // Save new cache
            b3Array_Resize(ref contact.meshContact.triangleCache, triangleCount);
            for (int i = 0; i < triangleCount; ++i)
            {
                contact.meshContact.triangleCache.data[i] = new B3TriangleCache { triangleIndex = triangleIndices[i], cache = contactCache[i] };

                if (shapeA.type == B3ShapeType.b3_meshShape)
                {
                    B3_ASSERT(0 <= contact.meshContact.triangleCache.data[i].triangleIndex && contact.meshContact.triangleCache.data[i].triangleIndex < shapeA.us.mesh.data.triangleCount);
                }
            }
        }

        /// <summary>
        /// Returns true if (score, separation) should replace (bestScore, bestSeparation).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsBetterCullCandidate(float score, float separation, float bestScore, float bestSeparation, float scoreTol,
            float separationTol)
        {
            if (score > bestScore + scoreTol)
            {
                return true;
            }
            if (score < bestScore - scoreTol)
            {
                return false;
            }

            // Break the tie using separation
            return separation < bestSeparation - separationTol;
        }

        /// <summary>
        /// Find the farthest point from the base point.
        /// </summary>
        public static int b3FindFarthestCullPoint(ReadOnlySpan<B3Point2D> points, int count, int index, float scoreTol, float separationTol)
        {
            Vector2 origin = points[index].p;
            float bestScore = 0.0f;
            float bestSeparation = float.MaxValue;
            int bestIndex = B3_NULL_INDEX;
            for (int i = 0; i < count; ++i)
            {
                if (i == index)
                {
                    continue;
                }

                float score = b3DistanceSquared2(origin, points[i].p);
                if (b3IsBetterCullCandidate(score, points[i].separation, bestScore, bestSeparation, scoreTol, separationTol))
                {
                    bestIndex = i;
                    bestScore = score;
                    bestSeparation = points[i].separation;
                }
            }

            return bestIndex;
        }

        public static int b3CullPoints(Span<B3Point2D> points, int count, bool sweep)
        {
            if (count <= 1)
            {
                return count;
            }

            float tol = 0.25f * B3_LINEAR_SLOP;
            float tolSqr = tol * tol;
            float separationTol = B3_LINEAR_SLOP;

            B3FixedArray4<B3Point2D> finalPoints = default;

            float bestScore = 0.0f;
            float bestSeparation = float.MaxValue;
            int bestIndex1 = B3_NULL_INDEX;
            int bestIndex2 = B3_NULL_INDEX;

            if (sweep)
            {
                // Arbitrary search direction.
                Vector2 axis = new Vector2(0.92106099f, 0.38941834f);
                int startIndex = 0;
                float startScore = b3Dot2(axis, points[0].p);
                float startSeparation = points[0].separation;
                for (int i = 1; i < count; ++i)
                {
                    float score = b3Dot2(axis, points[i].p);
                    if (b3IsBetterCullCandidate(score, points[i].separation, startScore, startSeparation, tol, separationTol))
                    {
                        startIndex = i;
                        startScore = score;
                        startSeparation = points[i].separation;
                    }
                }

                bestIndex1 = b3FindFarthestCullPoint(points, count, startIndex, tolSqr, separationTol);
                B3_ASSERT(bestIndex1 != B3_NULL_INDEX);
                bestIndex2 = b3FindFarthestCullPoint(points, count, bestIndex1, tolSqr, separationTol);
                B3_ASSERT(bestIndex2 != B3_NULL_INDEX);
                bestScore = b3DistanceSquared2(points[bestIndex1].p, points[bestIndex2].p);
            }
            else
            {
                // Step 1: the two points with the largest distance, ties broken by deepest combined separation
                for (int i = 0; i < count; ++i)
                {
                    Vector2 p1 = points[i].p;
                    for (int j = i + 1; j < count; ++j)
                    {
                        float score = b3DistanceSquared2(p1, points[j].p);
                        // Separation sum heuristic
                        float separation = points[i].separation + points[j].separation;

                        if (b3IsBetterCullCandidate(score, separation, bestScore, bestSeparation, tolSqr, separationTol))
                        {
                            bestIndex1 = i;
                            bestIndex2 = j;
                            bestScore = score;
                            bestSeparation = separation;
                        }
                    }
                }
            }

            if (bestScore < tolSqr)
            {
                // Choose deepest point
                int deepestIndex = 0;
                for (int i = 1; i < count; ++i)
                {
                    if (points[i].separation < points[deepestIndex].separation)
                    {
                        deepestIndex = i;
                    }
                }

                if (deepestIndex != 0)
                {
                    points[0] = points[deepestIndex];
                }
                return 1;
            }

            finalPoints[0] = points[bestIndex1];
            finalPoints[1] = points[bestIndex2];

            if (count == 2)
            {
                points[0] = finalPoints[0];
                points[1] = finalPoints[1];
                return 2;
            }

            // First anchor point
            Vector2 a = finalPoints[0].p;

            // Second anchor point
            Vector2 b = finalPoints[1].p;
            Vector2 ba = b3Sub2(b, a);
            // float length = b3Length2( ba );
            // float areaTol = tol * length;

            // Step 2: find the point with the maximum triangular area, ties broken by deepest separation
            bestScore = 0.0f;
            bestSeparation = float.MaxValue;
            int bestIndex3 = B3_NULL_INDEX;
            float bestSignedArea = 0.0f;
            for (int i = 0; i < count; ++i)
            {
                // Skip best points 1 and 2 rather than culling them. This preserves order under octogon culling.
                if (i == bestIndex1 || i == bestIndex2)
                {
                    continue;
                }

                Vector2 p = points[i].p;
                float signedArea = b3Cross2(ba, b3Sub2(p, a));
                float score = b3AbsFloat(signedArea);

                if (b3IsBetterCullCandidate(score, points[i].separation, bestScore, bestSeparation, tolSqr, separationTol))
                {
                    bestSignedArea = signedArea;
                    bestScore = score;
                    bestSeparation = points[i].separation;
                    bestIndex3 = i;
                }
            }

            if (bestIndex3 == B3_NULL_INDEX)
            {
                // All points collinear
                points[0] = finalPoints[0];
                points[1] = finalPoints[1];
                return 2;
            }

            // Store best point
            finalPoints[2] = points[bestIndex3];

            if (count == 3)
            {
                points[0] = finalPoints[0];
                points[1] = finalPoints[1];
                points[2] = finalPoints[2];
                return 3;
            }

            // Step 4: get the point that adds the most area outside the current triangle

            // Third anchor
            Vector2 c = finalPoints[2].p;

            // Ensure CCW ordering
            if (bestSignedArea < 0.0f)
            {
                (b, c) = (c, b);
                ba = b3Sub2(b, a);
            }

            Vector2 cb = b3Sub2(c, b);
            Vector2 ac = b3Sub2(a, c);

            bestScore = 0.0f;
            bestSeparation = float.MaxValue;
            int bestIndex4 = B3_NULL_INDEX;
            for (int i = 0; i < count; ++i)
            {
                if (i == bestIndex1 || i == bestIndex2 || i == bestIndex3)
                {
                    continue;
                }

                Vector2 p = points[i].p;
                float u1 = b3Cross2(b3Sub2(p, a), ba);
                float u2 = b3Cross2(b3Sub2(p, b), cb);
                float u3 = b3Cross2(b3Sub2(p, c), ac);
                float score = b3MaxFloat(u1, b3MaxFloat(u2, u3));

                // Use the area tolerance for collinear points and hysteresis
                if (b3IsBetterCullCandidate(score, points[i].separation, bestScore, bestSeparation, tolSqr, separationTol))
                {
                    bestScore = score;
                    bestSeparation = points[i].separation;
                    bestIndex4 = i;
                }
            }

            if (bestIndex4 == B3_NULL_INDEX)
            {
                // No additional area
                points[0] = finalPoints[0];
                points[1] = finalPoints[1];
                points[2] = finalPoints[2];
                return 3;
            }

            // Store best point
            finalPoints[3] = points[bestIndex4];

            // Full quad
            points[0] = finalPoints[0];
            points[1] = finalPoints[1];
            points[2] = finalPoints[2];
            points[3] = finalPoints[3];
            return 4;
        }

        /// <summary>
        /// Drop interior points before computing the farthest two points. This is faster than brute-force O(N^2).
        /// </summary>
        public static int b3DropInteriorPoints(Span<B3Point2D> points, int count, float margin)
        {
            B3FixedArray8<int> extremes = default;
            Span<float> bests = [points[0].p.X, points[0].p.X + points[0].p.Y, points[0].p.Y, points[0].p.Y - points[0].p.X, -points[0].p.X, -points[0].p.X - points[0].p.Y, -points[0].p.Y, points[0].p.X - points[0].p.Y];

            // Find the maximum offsets in the octogon.
            for (int i = 1; i < count; ++i)
            {
                Vector2 p = points[i].p;
                Span<float> values = [p.X, p.X + p.Y, p.Y, p.Y - p.X, -p.X, -p.X - p.Y, -p.Y, p.X - p.Y];
                for (int k = 0; k < 8; ++k)
                {
                    if (values[k] > bests[k])
                    {
                        bests[k] = values[k];
                        extremes[k] = i;
                    }
                }
            }

            // Build 8 planes as an approximate convex hull for culling.
            B3FixedArray8<Vector2> normals = default;
            B3FixedArray8<float> offsets = default;
            int edgeCount = 0;
            for (int k = 0; k < 8; ++k)
            {
                Vector2 a = points[extremes[k]].p;
                Vector2 b = points[extremes[(k + 1) & 7]].p;
                Vector2 normal = new Vector2(a.Y - b.Y, b.X - a.X);
                float length = b3Length2(normal);
                if (length == 0.0f)
                {
                    continue;
                }

                normals[edgeCount] = normal;
                offsets[edgeCount] = b3Dot2(normal, a) + margin * length;
                edgeCount += 1;
            }

            if (edgeCount < 3)
            {
                return count;
            }

            // Cull points.
            int keptCount = 0;
            for (int i = 0; i < count; ++i)
            {
                Vector2 p = points[i].p;
                bool interior = true;
                for (int k = 0; k < edgeCount; ++k)
                {
                    if (b3Dot2(normals[k], p) <= offsets[k])
                    {
                        interior = false;
                        break;
                    }
                }

                if (interior == false)
                {
                    points[keptCount] = points[i];
                    keptCount += 1;
                }
            }

            return keptCount;
        }

        /// <summary>
        /// Fallback if culling leads to all points separated. Rare.
        /// </summary>
        public static void b3KeepDeepestPoint(Span<B3Point2D> kept, int keptCount, ReadOnlySpan<B3LocalManifoldPoint> points, int count,
            Vector3 origin, Vector3 u, Vector3 v)
        {
            int deepest = 0;
            for (int i = 1; i < count; ++i)
            {
                if (points[i].separation < points[deepest].separation)
                {
                    deepest = i;
                }
            }

            float keptSeparation = float.MaxValue;
            for (int i = 0; i < keptCount; ++i)
            {
                if (kept[i].originalIndex == deepest)
                {
                    return;
                }

                keptSeparation = b3MinFloat(keptSeparation, points[kept[i].originalIndex].separation);
            }

            float separation = points[deepest].separation;
            if (separation <= 0.0f || separation >= keptSeparation - B3_LINEAR_SLOP)
            {
                return;
            }

            int replaceIndex = 0;
            float bestArea = -1.0f;
            for (int candidate = 0; candidate < keptCount; ++candidate)
            {
                B3FixedArray4<Vector2> ring = default;
                int ringCount = 0;
                for (int i = 0; i < keptCount; ++i)
                {
                    int index = i == candidate ? deepest : kept[i].originalIndex;
                    Vector3 d = b3Sub(points[index].point, origin);
                    ring[ringCount] = new Vector2(b3Dot(d, u), b3Dot(d, v));
                    ringCount += 1;
                }

                float area = 0.0f;
                for (int i = 0; i < ringCount; ++i)
                {
                    for (int j = i + 1; j < ringCount; ++j)
                    {
                        for (int k = j + 1; k < ringCount; ++k)
                        {
                            float signedArea = b3Cross2(b3Sub2(ring[j], ring[i]), b3Sub2(ring[k], ring[i]));
                            area = b3MaxFloat(area, b3AbsFloat(signedArea));
                        }
                    }
                }

                if (area > bestArea)
                {
                    bestArea = area;
                    replaceIndex = candidate;
                }
            }

            kept[replaceIndex].originalIndex = deepest;
        }

        public static int b3ReduceCluster(Span<B3LocalManifoldPoint> points, int count1, Vector3 normal, B3Arena arena)
        {
            int targetCount = 1;
            if (count1 <= targetCount)
            {
                return count1;
            }

            Span<B3Point2D> pts = b3Bump<B3Point2D>(arena, count1);
            Vector3 u = b3Perp(normal);
            Vector3 v = b3Cross(normal, u);
            Vector3 origin = points[0].point;

            for (int i = 0; i < count1; ++i)
            {
                Vector3 d = b3Sub(points[i].point, origin);
                pts[i].p = new Vector2(b3Dot(d, u), b3Dot(d, v));
                pts[i].separation = points[i].separation;
                pts[i].originalIndex = i;
            }

            Span<B3Point2D> hull = pts;
            int count2 = 0;
            if (count1 <= B3_CULL_FILTER_THRESHOLD)
            {
                count2 = b3CullPoints(pts, count1, false);
            }
            else
            {
                // Many points. Reduce point count using bounding octogon.
                int keptCount = b3DropInteriorPoints(pts, count1, 0.25f * B3_LINEAR_SLOP);
                count2 = b3CullPoints(pts, keptCount, keptCount > B3_CULL_SWEEP_THRESHOLD);
            }
            B3_ASSERT(count2 <= B3_MAX_MANIFOLD_POINTS);

            b3KeepDeepestPoint(hull, count2, points, count1, origin, u, v);

            B3FixedArray4<B3LocalManifoldPoint> finalPoints = default;
            for (int i = 0; i < count2; ++i)
            {
                int index = hull[i].originalIndex;
                B3_ASSERT(0 <= index && index < count1);
                finalPoints[i] = points[index];
            }

            b3MemCpy<B3LocalManifoldPoint>(points, finalPoints, count2);
            return count2;
        }

        /// <summary>
        /// Cross product of triangle edge with neighbor triangle normal. A vector pointing away from the edge
        /// in the neighbor triangle plane towards its center.
        /// tangent = cross(e, n)
        /// </summary>
        public static bool b3GetNeighborTangent(B3Shape shape, int triangleIndex, ReadOnlySpan<Vector3> vertices, B3Matrix3 meshToLocal,
            int edgeIndex, ref Vector3 tangent)
        {
            Vector3 neighborNormal = default;

            bool haveNeighbor = b3GetNeighborNormal(shape, triangleIndex, edgeIndex, ref neighborNormal);
            if (haveNeighbor == false)
            {
                // Cliff edge axis along negative triangle normal.
                tangent = b3Neg(b3MakeNormalFromPoints(vertices[0], vertices[1], vertices[2]));
                return false;
            }

            neighborNormal = b3MulMV(meshToLocal, neighborNormal);
            Vector3 edge = b3Normalize(b3Sub(vertices[(edgeIndex + 1) % 3], vertices[edgeIndex]));
            tangent = b3Cross(edge, neighborNormal);
            return true;
        }

        /// <summary>
        /// Is the normal in the vertex Voronoi region?
        /// </summary>
        public static bool b3IsInVertexRegion(ReadOnlySpan<Vector3> vertices, int vertexIndex, Vector3 normal)
        {
            Vector3 vertex = vertices[vertexIndex];
            Vector3 next = vertices[vertexIndex < 2 ? vertexIndex + 1 : 0];
            Vector3 previous = vertices[vertexIndex > 0 ? vertexIndex - 1 : 2];
            Vector3 e1 = b3Sub(next, vertex);
            Vector3 e2 = b3Sub(previous, vertex);
            return b3Dot(normal, e1) <= 0.0f && b3Dot(normal, e2) <= 0.0f;
        }

        /// <summary>
        /// This is used to avoid ghost collisions at vertices. It is called rarely.
        /// trees25 : 2.6%
        /// mesh_drop : 0.04%
        /// </summary>
        public static bool b3IsInVertexCone(B3Shape shape, int triangleIndex, int vertexIndex, B3Matrix3 meshToLocal, Vector3 normal)
        {
            Vector3 meshNormal = b3MulMV(b3Transpose(meshToLocal), normal);
            float tolerance = B3_NEIGHBOR_TOLERANCE;

            if (shape.type == B3ShapeType.b3_meshShape)
            {
                return b3IsInMeshVertexRing(shape.us.mesh, triangleIndex, vertexIndex, meshNormal, tolerance);
            }

            B3_ASSERT(shape.type == B3ShapeType.b3_heightShape);
            float toleranceSquared = tolerance * tolerance;

            B3Triangle triangle = b3GetHeightFieldTriangle(shape.us.heightField, triangleIndex);
            Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];
            int vertex = indices[vertexIndex];

            B3FixedArray6<int> fanTriangles = default;
            int fanCount = b3GetHeightFieldVertexTriangles(shape.us.heightField, vertex, fanTriangles);

            for (int i = 0; i < fanCount; ++i)
            {
                int fanIndex = fanTriangles[i];
                B3Triangle fan = b3GetHeightFieldTriangle(shape.us.heightField, fanIndex);
                Span<int> fanIndices = [fan.i1, fan.i2, fan.i3];
                int k = fanIndices[0] == vertex ? 0 : (fanIndices[1] == vertex ? 1 : 2);
                B3_ASSERT(fanIndices[k] == vertex);

                int next = k < 2 ? k + 1 : 0;
                int previous = k > 0 ? k - 1 : 2;
                Span<Vector3> edges = [b3Sub(fan.vertices[next], fan.vertices[k]), b3Sub(fan.vertices[previous], fan.vertices[k])];
                Span<int> edgeIndices = [k, previous];

                for (int j = 0; j < 2; ++j)
                {
                    float lean = b3Dot(meshNormal, edges[j]);
                    if (lean > 0.0f && lean * lean > toleranceSquared * b3LengthSquared(edges[j]))
                    {
                        return false;
                    }

                    Vector3 neighborNormal = default;
                    if (b3GetNeighborNormal(shape, fanIndex, edgeIndices[j], ref neighborNormal) == false)
                    {
                        // Cliff at boundary or hole.
                        Vector3 fanNormal = b3MakeNormalFromPoints(fan.vertices[0], fan.vertices[1], fan.vertices[2]);
                        if (b3Dot(meshNormal, fanNormal) < -tolerance)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Check the vertex flags to determined if this normal is admissible.
        /// </summary>
        public static bool b3AdmitsVertexNormal(B3Shape shape, int triangleIndex, ReadOnlySpan<Vector3> vertices, int vertexIndex,
            B3Matrix3 meshToLocal, Vector3 normal)
        {
            if (b3IsInVertexRegion(vertices, vertexIndex, normal) == false)
            {
                // Not in the vertex region so this vertex cannot admit the normal.
                return false;
            }

            if (b3IsConvexVertex(shape, triangleIndex, vertexIndex) == false)
            {
                return false;
            }

            return b3IsInVertexCone(shape, triangleIndex, vertexIndex, meshToLocal, normal);
        }

        /// <summary>
        /// Voronoi test of an edge or vertex normal against the neighbor normals.
        /// </summary>
        public static B3NeighborResult b3TestNeighbors(B3Shape shape, int triangleIndex, ReadOnlySpan<Vector3> vertices,
            B3Matrix3 meshToLocal, B3TriangleFeature feature, Vector3 candidateNormal, ref int ownerEdge)
        {
            ownerEdge = B3_NULL_INDEX;

            B3FixedArray2<int> edges = default;
            int edgeCount = 1;
            int vertexIndex = B3_NULL_INDEX;

            switch (feature)
            {
                case B3TriangleFeature.b3_featureEdge1:
                    edges[0] = 0;
                    break;

                case B3TriangleFeature.b3_featureEdge2:
                    edges[0] = 1;
                    break;

                case B3TriangleFeature.b3_featureEdge3:
                    edges[0] = 2;
                    break;

                case B3TriangleFeature.b3_featureVertex1:
                    edges[0] = 0;
                    edges[1] = 2;
                    edgeCount = 2;
                    vertexIndex = 0;
                    break;

                case B3TriangleFeature.b3_featureVertex2:
                    edges[0] = 0;
                    edges[1] = 1;
                    edgeCount = 2;
                    vertexIndex = 1;
                    break;

                case B3TriangleFeature.b3_featureVertex3:
                    edges[0] = 1;
                    edges[1] = 2;
                    edgeCount = 2;
                    vertexIndex = 2;
                    break;

                default:
                    return B3NeighborResult.b3_neighborAdmit;
            }

            Vector3 triangleNormal = b3MakeNormalFromPoints(vertices[0], vertices[1], vertices[2]);
            float tolerance = B3_NEIGHBOR_TOLERANCE;
            bool admit = true;
            bool convex = false;

            for (int i = 0; i < edgeCount; ++i)
            {
                // neighborTangent = cross(edgeAxis, neighborTriangleNormal)
                Vector3 neighborTangent = default;
                bool haveNeighbor = b3GetNeighborTangent(shape, triangleIndex, vertices, meshToLocal, edges[i], ref neighborTangent);

                // Does the candidate normal lean into the neighbor's face region?
                bool admitted = b3Dot(candidateNormal, neighborTangent) <= tolerance;
                if (admitted == false && haveNeighbor && ownerEdge == B3_NULL_INDEX)
                {
                    ownerEdge = edges[i];
                }

                admit = admit && admitted;

                // Convex if at least one edge is convex.
                convex = convex || b3Dot(triangleNormal, neighborTangent) < -tolerance;
            }

            if (admit)
            {
                if (vertexIndex == B3_NULL_INDEX || b3IsInVertexCone(shape, triangleIndex, vertexIndex, meshToLocal, candidateNormal))
                {
                    return B3NeighborResult.b3_neighborAdmit;
                }

                bool inVertexRegion = b3IsInVertexRegion(vertices, vertexIndex, candidateNormal);
                return inVertexRegion ? B3NeighborResult.b3_neighborSkip : B3NeighborResult.b3_neighborSnap;
            }

            // Check vertex area first to avoid a saddle tunnel.
            if (vertexIndex != B3_NULL_INDEX && b3IsInVertexRegion(vertices, vertexIndex, candidateNormal) && b3IsInVertexCone(shape, triangleIndex, vertexIndex, meshToLocal, candidateNormal))
            {
                return B3NeighborResult.b3_neighborAdmit;
            }

            if (convex)
            {
                // Edge is convex. Drop for a cliff with no deep consideration.
                return ownerEdge == B3_NULL_INDEX ? B3NeighborResult.b3_neighborDrop : B3NeighborResult.b3_neighborSkip;
            }

            return B3NeighborResult.b3_neighborSnap;
        }

        /// <summary>
        /// Classify a clipped hull point relative to the triangle features. ORs into the vertex and edge masks.
        /// Returns false if the point isn't close to an edge or vertex.
        /// </summary>
        public static bool b3ClassifyHullFacePoint(ReadOnlySpan<Vector3> vertices, Vector3 triangleNormal, Vector3 point,
            B3FeaturePair pair, ref int vertexMask, ref int edgeMask)
        {
            B3_ASSERT(pair.owner1 != pair.owner2 || pair.index1 != pair.index2);

            float linearSlop = B3_LINEAR_SLOP;

            B3FixedArray3<int> edges = default;
            int edgeCount = 0;
            if (pair.owner1 == (int)B3FeatureOwner.b3_featureShapeA)
            {
                edges[edgeCount] = pair.index1;
                edgeCount += 1;
            }

            if (pair.owner2 == (int)B3FeatureOwner.b3_featureShapeA && (edgeCount == 0 || pair.index2 != edges[0]))
            {
                edges[edgeCount] = pair.index2;
                edgeCount += 1;
            }

            if (edgeCount == 0)
            {
                // Close to an edge?
                for (int i = 0; i < 3; ++i)
                {
                    Vector3 vertex = vertices[i];
                    Vector3 edge2 = b3Normalize(b3Sub(vertices[i < 2 ? i + 1 : 0], vertex));
                    Vector3 inwardTangent = b3Cross(triangleNormal, edge2);
                    if (b3Dot(inwardTangent, b3Sub(point, vertex)) <= linearSlop)
                    {
                        edges[edgeCount] = i;
                        edgeCount += 1;
                    }
                }
            }

            if (edgeCount == 0 || edgeCount == 3)
            {
                // Not close to any triangle edge or triangle is very small.
                return false;
            }

            if (edgeCount == 2)
            {
                // Close to two edges, mask the shared vertex.
                int a = edges[0];
                int b = edges[1];
                int vertex = (a < 2 ? a + 1 : 0) == b ? b : a;
                vertexMask |= 1 << vertex;
                return true;
            }

            B3_ASSERT(edgeCount == 1);

            // Close to only one edge. Determine if it should be classified as a vertex or edge point.
            int edge = edges[0];
            int next = edge < 2 ? edge + 1 : 0;
            if (b3DistanceSquared(point, vertices[edge]) <= linearSlop * linearSlop)
            {
                vertexMask |= 1 << edge;
            }
            else if (b3DistanceSquared(point, vertices[next]) <= linearSlop * linearSlop)
            {
                vertexMask |= 1 << next;
            }
            else
            {
                edgeMask |= 1 << edge;
            }

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsSubset(int mask, int allowed)
        {
            return (mask & ~allowed) == 0;
        }

        /// <summary>
        /// Voronoi test of neighbors based on deepest point.
        /// Ghost collisions arise when the chose manifold normal does not align with what GJK would give with slight separation.
        /// A non-ghosting normal must be within the Voronoi regions the triangles face, edges, and vertices. However, even
        /// normals within the Voronoi regions can ghost. So we use the deepest point as a proxy for what GJK would yield with
        /// slight separation.
        /// </summary>
        public static B3NeighborResult b3TestHullFaceNeighbors(B3Shape shape, int triangleIndex, ReadOnlySpan<Vector3> vertices,
            B3Matrix3 meshToLocal, in B3LocalManifold manifold, ref B3TriangleFeature nearFeature)
        {
            nearFeature = B3TriangleFeature.b3_featureNone;
            Vector3 normal = manifold.normal;
            Vector3 triangleNormal = b3MakeNormalFromPoints(vertices[0], vertices[1], vertices[2]);
            float tolerance = B3_NEIGHBOR_TOLERANCE;
            float cosAngle = b3Dot(normal, triangleNormal);
            if (cosAngle > 0.0f && cosAngle * cosAngle >= 1.0f - tolerance * tolerance)
            {
                // Face normal (flipped to point from A to B) is parallel to triangle normal.
                return B3NeighborResult.b3_neighborAdmit;
            }

            float minSeparation = manifold.points[0].separation;
            for (int i = 1; i < manifold.pointCount; ++i)
            {
                minSeparation = b3MinFloat(minSeparation, manifold.points[i].separation);
            }

            // Determine if the overlapped points are on the triangle face or boundary. Classify
            // considering all points within slop of deepest point.
            float depthLimit = minSeparation + B3_LINEAR_SLOP;
            int vertexMask = 0;
            int edgeMask = 0;
            bool onFace = false;
            for (int i = 0; i < manifold.pointCount; ++i)
            {
                ref readonly B3LocalManifoldPoint manifoldPoint = ref manifold.points[i];
                if (manifoldPoint.separation > depthLimit)
                {
                    continue;
                }

                // Clip points were moved onto the hull face, step back along the normal to the triangle.
                Vector3 point = b3MulSub(manifoldPoint.point, manifoldPoint.separation, normal);
                bool onBoundary = b3ClassifyHullFacePoint(vertices, triangleNormal, point, manifoldPoint.pair, ref vertexMask, ref edgeMask);

                onFace = onFace || onBoundary == false;
            }

            Span<B3TriangleFeature> vertexFeatures = [B3TriangleFeature.b3_featureVertex1, B3TriangleFeature.b3_featureVertex2, B3TriangleFeature.b3_featureVertex3];
            Span<B3TriangleFeature> edgeFeatures = [B3TriangleFeature.b3_featureEdge1, B3TriangleFeature.b3_featureEdge2, B3TriangleFeature.b3_featureEdge3];

            // If the hull overlaps this triangle then determine if a deepest point is close to a vertex.
            if (minSeparation < 0.0f)
            {
                for (int i = 0; i < 3; ++i)
                {
                    if ((vertexMask & (1 << i)) == 0)
                    {
                        continue;
                    }

                    bool admit = b3AdmitsVertexNormal(shape, triangleIndex, vertices, i, meshToLocal, normal);
                    if (admit)
                    {
                        // This vertex tentatively accepts the normal.
                        nearFeature = vertexFeatures[i];
                        return B3NeighborResult.b3_neighborAdmit;
                    }
                }
            }

            if (onFace)
            {
                // A tilted hull face over the triangle interior, the triangle face owns the normal.
                return B3NeighborResult.b3_neighborSnap;
            }

            B3_ASSERT(edgeMask != 0 || vertexMask != 0);

            B3TriangleFeature feature = B3TriangleFeature.b3_featureNone;
            B3FixedArray2<int> edges = default;
            int edgeCount = 0;

            // Is the contact point close to only one vertex?
            if (edgeMask == 0 && vertexMask != 0 && (vertexMask & (vertexMask - 1)) == 0)
            {
                int vertex = vertexMask == 1 ? 0 : (vertexMask == 2 ? 1 : 2);
                feature = vertexFeatures[vertex];
                edges[0] = vertex;
                edges[1] = vertex > 0 ? vertex - 1 : 2;
                edgeCount = 2;
            }
            else
            {
                // Is the contact point close to an edge
                for (int i = 0; i < 3; ++i)
                {
                    int next = i < 2 ? i + 1 : 0;
                    int edgeBit = 1 << i;
                    int vertexBits = (1 << i) | (1 << next);

                    // Is this edge and its vertices a subset? One mask can be zero and always a subset.
                    if (b3IsSubset(edgeMask, edgeBit) && b3IsSubset(vertexMask, vertexBits))
                    {
                        feature = edgeFeatures[i];
                        edges[0] = i;
                        edgeCount = 1;
                        break;
                    }
                }
            }

            if (feature == B3TriangleFeature.b3_featureNone)
            {
                return B3NeighborResult.b3_neighborSnap;
            }

            for (int i = 0; i < edgeCount; ++i)
            {
                int edgeIndex = edges[i];
                Vector3 vertex = vertices[edgeIndex];
                Vector3 edge = b3Normalize(b3Sub(vertices[edgeIndex < 2 ? edgeIndex + 1 : 0], vertex));
                Vector3 inwardTangent = b3Cross(triangleNormal, edge);

                // An edge or vertex normal cone tilts outward from the triangle and an edge cone is perpendicular to the
                // edge, a hull face normal need be neither.
                if (b3Dot(normal, inwardTangent) > tolerance)
                {
                    return B3NeighborResult.b3_neighborSnap;
                }

                if (edgeCount == 1 && b3AbsFloat(b3Dot(normal, edge)) > tolerance)
                {
                    return B3NeighborResult.b3_neighborSnap;
                }
            }

            nearFeature = feature;

            // Never skip a hull face, its normal can miss the whole vertex cone so every triangle would
            // skip, the face contact is empty when the hull is off this triangle.
            int ownerEdge = 0;
            B3NeighborResult result = b3TestNeighbors(shape, triangleIndex, vertices, meshToLocal, feature, normal, ref ownerEdge);
            return (B3NeighborResult)(result == B3NeighborResult.b3_neighborSkip || result == B3NeighborResult.b3_neighborDrop ? (uint)B3NeighborResult.b3_neighborSnap : (uint)result);
        }

        /// <summary>
        /// Special handling if a boundary collision drops all points. Rare.
        /// </summary>
        public static void b3CollideBoundaryEdge(ref B3LocalManifold manifold, B3Shape shapeA, int triangleIndex,
            ReadOnlySpan<Vector3> vertices, B3Matrix3 meshToLocal, B3HullData hull, float speculativeDistance)
        {
            float linearSlop = B3_LINEAR_SLOP;

            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(vertices, 3, 0.0f);
            input.proxyB = new B3ShapeProxy(b3GetHullPoints(hull), hull.vertexCount, 0.0f);
            input.transform = b3Transform_identity;
            input.useRadii = false;
            B3SimplexCache simplexCache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref simplexCache, default, 0);

            if (output.distance < B3_OVERLAP_SLOP || output.distance > speculativeDistance)
            {
                return;
            }

            float tolerance = 0.01f * linearSlop;
            B3TriangleFeature feature = B3TriangleFeature.b3_featureNone;
            bool onBoundary = false;
            Span<B3TriangleFeature> vertexFeatures = [B3TriangleFeature.b3_featureVertex1, B3TriangleFeature.b3_featureVertex2, B3TriangleFeature.b3_featureVertex3];
            Span<B3TriangleFeature> edgeFeatures = [B3TriangleFeature.b3_featureEdge1, B3TriangleFeature.b3_featureEdge2, B3TriangleFeature.b3_featureEdge3];
            for (int i = 0; i < 3; ++i)
            {
                Vector3 a = vertices[i];
                Vector3 e = b3Sub(vertices[i < 2 ? i + 1 : 0], a);
                float t = b3ClampFloat(b3Dot(b3Sub(output.pointA, a), e) / b3LengthSquared(e), 0.0f, 1.0f);
                Vector3 closest = b3MulAdd(a, t, e);
                if (b3DistanceSquared(closest, output.pointA) >= tolerance * tolerance)
                {
                    continue;
                }

                Vector3 neighborNormal = default;
                onBoundary = onBoundary || b3GetNeighborNormal(shapeA, triangleIndex, i, ref neighborNormal) == false;

                if (b3DistanceSquared(a, output.pointA) < tolerance * tolerance)
                {
                    feature = vertexFeatures[i];
                }
                else if (b3DistanceSquared(b3Add(a, e), output.pointA) < tolerance * tolerance)
                {
                    feature = vertexFeatures[i < 2 ? i + 1 : 0];
                }
                else if (feature == B3TriangleFeature.b3_featureNone)
                {
                    feature = edgeFeatures[i];
                }
            }

            if (onBoundary == false || feature == B3TriangleFeature.b3_featureNone)
            {
                return;
            }

            int ownerEdge = 0;
            if (b3TestNeighbors(shapeA, triangleIndex, vertices, meshToLocal, feature, output.normal, ref ownerEdge) != B3NeighborResult.b3_neighborAdmit)
            {
                return;
            }

            ref B3LocalManifoldPoint point = ref manifold.points[0];
            point.point = b3Lerp(output.pointA, output.pointB, 0.5f);
            point.separation = output.distance;
            point.pair = b3MakeFeaturePair(B3FeatureOwner.b3_featureShapeA, (int)feature, B3FeatureOwner.b3_featureShapeA, (int)feature);
            manifold.normal = output.normal;
            manifold.pointCount = 1;
            manifold.feature = feature;
        }

        public static int b3CollideMeshTriangles(ref B3Slice<B3Cluster> clustersOut, B3Shape shapeA, B3Shape shapeB,
            B3Transform transformAtoB, Span<B3TriangleCache> triangleCaches, int triangleCount, bool enableSpeculative, bool handleGhosts,
            bool isFast, int manifoldCapacity, B3TaskContext context, B3Arena arena)
        {
            clustersOut = default;

            // Collide with triangles and build manifolds
            Span<B3Slice<B3LocalManifold>> acceptedManifolds = b3Bump<B3Slice<B3LocalManifold>>(arena, triangleCount);
            int acceptedManifoldCount = 0;

            B3Matrix3 relativeMatrix = b3MakeMatrixFromQuat(transformAtoB.q);
            float linearSlop = B3_LINEAR_SLOP;

            // This should push apart shapes after a time of impact event.
            // In the past I've called this `polygon skin`, but PhysX and Unreal
            // call it `rest offset` which seems appropriate in this case.
            // It leads to a small visual gap but seems to improve the quality of mesh
            // collision, especially for hull versus mesh.
            float restOffset = B3_MESH_REST_OFFSET;

            B3HullData hullB = shapeB.type == B3ShapeType.b3_hullShape ? shapeB.us.hull : null;
            float hullSpeculativeDistance = enableSpeculative ? B3_SPECULATIVE_DISTANCE : restOffset;
            Vector3 hullMargin = new Vector3(hullSpeculativeDistance, hullSpeculativeDistance, hullSpeculativeDistance);

            Span<int> survivorIndices = b3Bump<int>(arena, triangleCount);
            Span<Vector3> survivorVertices = b3Bump<Vector3>(arena, 3 * triangleCount);
            int survivorCount = 0;

            ReadOnlySpan<B3MeshTriangle> meshTriangles = default;
            ReadOnlySpan<Vector3> meshVertices = default;
            Vector3 meshScale = b3Vec3_one;
            bool meshFlipped = false;
            bool unitScale = true;
            if (shapeA.type == B3ShapeType.b3_meshShape)
            {
                meshTriangles = b3GetMeshTriangles(shapeA.us.mesh.data);
                meshVertices = b3GetMeshVertices(shapeA.us.mesh.data);
                meshScale = shapeA.us.mesh.scale;
                meshFlipped = meshScale.X * meshScale.Y * meshScale.Z < 0.0f;
                unitScale = meshScale.X == 1.0f && meshScale.Y == 1.0f && meshScale.Z == 1.0f;
            }

            Vector128<float> cxx = b3SplatW4(relativeMatrix.cx.X);
            Vector128<float> cxy = b3SplatW4(relativeMatrix.cx.Y);
            Vector128<float> cxz = b3SplatW4(relativeMatrix.cx.Z);
            Vector128<float> cyx = b3SplatW4(relativeMatrix.cy.X);
            Vector128<float> cyy = b3SplatW4(relativeMatrix.cy.Y);
            Vector128<float> cyz = b3SplatW4(relativeMatrix.cy.Z);
            Vector128<float> czx = b3SplatW4(relativeMatrix.cz.X);
            Vector128<float> czy = b3SplatW4(relativeMatrix.cz.Y);
            Vector128<float> czz = b3SplatW4(relativeMatrix.cz.Z);
            Vector128<float> px = b3SplatW4(transformAtoB.p.X);
            Vector128<float> py = b3SplatW4(transformAtoB.p.Y);
            Vector128<float> pz = b3SplatW4(transformAtoB.p.Z);

            Vector128<float> marginW = b3SplatW4(hullMargin.X);
            B3AABB hullBounds = hullB != null ? hullB.aabb : new B3AABB();
            Vector128<float> hullLowerX = b3SplatW4(hullBounds.lowerBound.X);
            Vector128<float> hullLowerY = b3SplatW4(hullBounds.lowerBound.Y);
            Vector128<float> hullLowerZ = b3SplatW4(hullBounds.lowerBound.Z);
            Vector128<float> hullUpperX = b3SplatW4(hullBounds.upperBound.X);
            Vector128<float> hullUpperY = b3SplatW4(hullBounds.upperBound.Y);
            Vector128<float> hullUpperZ = b3SplatW4(hullBounds.upperBound.Z);

            for (int baseIndex = 0; baseIndex < triangleCount; baseIndex += 4)
            {
                int laneCount = b3MinInt(4, triangleCount - baseIndex);

                B3FixedArray3<B3FixedArray4<Vector3>> lanes = default;
                for (int lane = 0; lane < 4; ++lane)
                {
                    int index = baseIndex + b3MinInt(lane, laneCount - 1);
                    int triangleIndex = triangleCaches[index].triangleIndex;

                    if (!meshVertices.IsEmpty)
                    {
                        B3MeshTriangle meshTriangle = meshTriangles[triangleIndex];
                        Vector3 v1 = meshVertices[meshTriangle.index1];
                        Vector3 v2 = meshVertices[meshFlipped ? meshTriangle.index3 : meshTriangle.index2];
                        Vector3 v3 = meshVertices[meshFlipped ? meshTriangle.index2 : meshTriangle.index3];

                        // This bool gets predicted, so worth it.
                        if (unitScale == false)
                        {
                            v1 = b3Mul(meshScale, v1);
                            v2 = b3Mul(meshScale, v2);
                            v3 = b3Mul(meshScale, v3);
                        }

                        lanes[0][lane] = v1;
                        lanes[1][lane] = v2;
                        lanes[2][lane] = v3;
                    }
                    else
                    {
                        B3_ASSERT(shapeA.type == B3ShapeType.b3_heightShape);
                        B3Triangle triangle = b3GetHeightFieldTriangle(shapeA.us.heightField, triangleIndex);
                        lanes[0][lane] = triangle.vertices[0];
                        lanes[1][lane] = triangle.vertices[1];
                        lanes[2][lane] = triangle.vertices[2];
                    }
                }

                // Transform triangle into the shape frame
                B3FixedArray3<Vector128<float>> vx = default;
                B3FixedArray3<Vector128<float>> vy = default;
                B3FixedArray3<Vector128<float>> vz = default;
                for (int k = 0; k < 3; ++k)
                {
                    Vector128<float> ax = b3SetW4(lanes[k][0].X, lanes[k][1].X, lanes[k][2].X, lanes[k][3].X);
                    Vector128<float> ay = b3SetW4(lanes[k][0].Y, lanes[k][1].Y, lanes[k][2].Y, lanes[k][3].Y);
                    Vector128<float> az = b3SetW4(lanes[k][0].Z, lanes[k][1].Z, lanes[k][2].Z, lanes[k][3].Z);

                    vx[k] = b3AddW4(b3AddW4(b3AddW4(b3MulW4(cxx, ax), b3MulW4(cyx, ay)), b3MulW4(czx, az)), px);
                    vy[k] = b3AddW4(b3AddW4(b3AddW4(b3MulW4(cxy, ax), b3MulW4(cyy, ay)), b3MulW4(czy, az)), py);
                    vz[k] = b3AddW4(b3AddW4(b3AddW4(b3MulW4(cxz, ax), b3MulW4(cyz, ay)), b3MulW4(czz, az)), pz);
                }

                uint keepMask = (1u << laneCount) - 1u;
                if (hullB != null)
                {
                    Vector128<float> lowerX = b3SubW4(b3MinW4(vx[0], b3MinW4(vx[1], vx[2])), marginW);
                    Vector128<float> lowerY = b3SubW4(b3MinW4(vy[0], b3MinW4(vy[1], vy[2])), marginW);
                    Vector128<float> lowerZ = b3SubW4(b3MinW4(vz[0], b3MinW4(vz[1], vz[2])), marginW);
                    Vector128<float> upperX = b3AddW4(b3MaxW4(vx[0], b3MaxW4(vx[1], vx[2])), marginW);
                    Vector128<float> upperY = b3AddW4(b3MaxW4(vy[0], b3MaxW4(vy[1], vy[2])), marginW);
                    Vector128<float> upperZ = b3AddW4(b3MaxW4(vz[0], b3MaxW4(vz[1], vz[2])), marginW);

                    Vector128<float> separated = b3OrW4(b3LessThanW4(upperX, hullLowerX), b3GreaterThanW4(lowerX, hullUpperX));
                    separated = b3OrW4(separated, b3OrW4(b3LessThanW4(upperY, hullLowerY), b3GreaterThanW4(lowerY, hullUpperY)));
                    separated = b3OrW4(separated, b3OrW4(b3LessThanW4(upperZ, hullLowerZ), b3GreaterThanW4(lowerZ, hullUpperZ)));

                    uint cullMask = keepMask & (uint)b3MoveMaskW4(separated);
                    keepMask &= ~cullMask;

                    while (cullMask != 0)
                    {
                        uint lane = b3CTZ32(cullMask);
                        cullMask &= cullMask - 1u;
                        triangleCaches[baseIndex + (int)lane].cache.satCache = new B3SATCache();
                    }
                }

                if (keepMask == 0)
                {
                    continue;
                }

                B3FixedArray3<B3FixedArray4<float>> x = default;
                B3FixedArray3<B3FixedArray4<float>> y = default;
                B3FixedArray3<B3FixedArray4<float>> z = default;
                for (int k = 0; k < 3; ++k)
                {
                    b3StoreW4(ref x[k][0], vx[k]);
                    b3StoreW4(ref y[k][0], vy[k]);
                    b3StoreW4(ref z[k][0], vz[k]);
                }

                while (keepMask != 0)
                {
                    uint lane = b3CTZ32(keepMask);
                    keepMask &= keepMask - 1u;

                    Span<Vector3> survivor = survivorVertices[(3 * survivorCount)..];
                    survivor[0] = new Vector3(x[0][(int)lane], y[0][(int)lane], z[0][(int)lane]);
                    survivor[1] = new Vector3(x[1][(int)lane], y[1][(int)lane], z[1][(int)lane]);
                    survivor[2] = new Vector3(x[2][(int)lane], y[2][(int)lane], z[2][(int)lane]);
                    survivorIndices[survivorCount] = baseIndex + (int)lane;
                    survivorCount += 1;
                }
            }

            if (survivorCount == 0)
            {
                return 0;
            }

            // Make room for clip points. Additional capacity for a heavy clip.
            int pointBufferCapacity = B3_MAX_POINTS_PER_TRIANGLE * survivorCount + 2 * B3_MAX_CLIP_POINTS;

            B3LocalManifoldPoint[] pointBuffer = b3Bump<B3LocalManifoldPoint>(arena, pointBufferCapacity);
            int totalPointCount = 0;

            B3LocalManifold[] manifoldBuffer = b3Bump<B3LocalManifold>(arena, survivorCount);
            int manifoldCount = 0;

            Span<int> survivorManifolds = b3Bump<int>(arena, survivorCount);
            b3MemSet<int>(survivorManifolds, 0xFF, survivorCount);

            for (int survivorIndex = 0; survivorIndex < survivorCount && totalPointCount + 3 < pointBufferCapacity; ++survivorIndex)
            {
                int index = survivorIndices[survivorIndex];
                int triangleIndex = triangleCaches[index].triangleIndex;
                ReadOnlySpan<Vector3> vertices = survivorVertices[(3 * survivorIndex)..];

                ref B3ContactCache cache = ref triangleCaches[index].cache;
                int pointCapacity = pointBufferCapacity - totalPointCount;
                ref B3LocalManifold manifold = ref manifoldBuffer[manifoldCount];
                manifold.points = new B3Slice<B3LocalManifoldPoint>(pointBuffer, totalPointCount);
                manifold.pointCount = 0;
                manifold.feature = B3TriangleFeature.b3_featureNone;

                switch (shapeB.type)
                {
                    case B3ShapeType.b3_capsuleShape:
                        b3CollideTriangleAndCapsule(ref manifold, pointCapacity, vertices, shapeB.us.capsule, ref cache.simplexCache);
                        break;

                    case B3ShapeType.b3_hullShape:
                        if (isFast && cache.satCache.type == (int)B3SeparatingFeature.b3_edgePairAxis)
                        {
                            cache.satCache = new B3SATCache();
                        }

                        b3CollideTriangleAndHull(ref manifold, pointCapacity, vertices[0], vertices[1], vertices[2], hullB, ref cache.satCache, enableSpeculative);
                        if (context != null)
                        {
                            context.satCallCount += 1;
                            context.satCacheHitCount += cache.satCache.hit;
                        }
                        break;

                    case B3ShapeType.b3_sphereShape:
                        b3CollideTriangleAndSphere(ref manifold, pointCapacity, vertices, shapeB.us.sphere);
                        break;

                    default:
                        B3_ASSERT(false);
                        return 0;
                }

                B3TriangleFeature nearFeature = manifold.feature;
                B3NeighborResult result = B3NeighborResult.b3_neighborAdmit;
                int ownerEdge = B3_NULL_INDEX;
                byte meshFlags = (byte)(manifold.feature == B3TriangleFeature.b3_featureHullFace ? (int)B3MeshContactFlags.b3_meshContactHullFace : 0);
                if (handleGhosts && manifold.pointCount > 0 && manifold.feature != B3TriangleFeature.b3_featureTriangleFace)
                {
                    if (manifold.feature == B3TriangleFeature.b3_featureHullFace)
                    {
                        result = b3TestHullFaceNeighbors(shapeA, triangleIndex, vertices, relativeMatrix, manifold, ref nearFeature);
                    }
                    else
                    {
                        result = b3TestNeighbors(shapeA, triangleIndex, vertices, relativeMatrix, manifold.feature, manifold.normal, ref ownerEdge);
                    }

                    // Check deep overlap before skipping.
                    if (result == B3NeighborResult.b3_neighborSkip)
                    {
                        bool deep = false;
                        for (int i = 0; i < manifold.pointCount; ++i)
                        {
                            if (manifold.points[i].separation < -2.0f * linearSlop)
                            {
                                deep = true;
                                break;
                            }
                        }

                        if (deep)
                        {
                            meshFlags = (byte)(meshFlags | (int)B3MeshContactFlags.b3_meshContactDeep);

                            // Handle deep overlap.
                            if (shapeB.type == B3ShapeType.b3_sphereShape)
                            {
                                // No way to snap a deep sphere normal.
                                Vector3 neighborNormal = default;
                                if (ownerEdge != B3_NULL_INDEX && b3GetNeighborNormal(shapeA, triangleIndex, ownerEdge, ref neighborNormal))
                                {
                                    neighborNormal = b3MulMV(relativeMatrix, neighborNormal);
                                    float neighborSeparation = b3Dot(neighborNormal, b3Sub(shapeB.us.sphere.center, vertices[ownerEdge]));
                                    if (neighborSeparation < 0.0f)
                                    {
                                        // Neighbor would cull, so better keep this one.
                                        result = B3NeighborResult.b3_neighborAdmit;
                                    }
                                }
                            }
                            else
                            {
                                // In deep overlap the owning neighbor may apply backside culling. Experiments show that in this
                                // case the neighbor should snap the normal.
                                result = B3NeighborResult.b3_neighborSnap;
                            }
                        }
                    }

                    if (result == B3NeighborResult.b3_neighborSnap)
                    {
                        meshFlags = (byte)(meshFlags | (int)B3MeshContactFlags.b3_meshContactSnapped);
                    }

                    float rawSeparation = float.MaxValue;
                    for (int i = 0; i < manifold.pointCount; ++i)
                    {
                        rawSeparation = b3MinFloat(rawSeparation, manifold.points[i].separation);
                    }

                    if (result == B3NeighborResult.b3_neighborSkip || result == B3NeighborResult.b3_neighborSnap || result == B3NeighborResult.b3_neighborDrop)
                    {
                        // Skip leaves the normal to the neighbor. A sphere off the face cannot snap.
                        manifold.pointCount = 0;
                    }

                    if (result == B3NeighborResult.b3_neighborSnap && shapeB.type == B3ShapeType.b3_capsuleShape)
                    {
                        // Snap clips the segment to the triangle for a face contact. May clip all points.
                        B3Plane plane = b3MakePlaneFromPoints(vertices[0], vertices[1], vertices[2]);
                        b3BuildTriangleAndCapsuleFaceContact(ref manifold, vertices, plane, shapeB.us.capsule);
                    }
                    else if (result == B3NeighborResult.b3_neighborSnap && shapeB.type == B3ShapeType.b3_hullShape)
                    {
                        b3BuildTriangleAndHullFaceContact(ref manifold, pointCapacity, vertices, hullB, ref cache.satCache, enableSpeculative);
                        if (rawSeparation > 0.0f)
                        {
                            b3CollideBoundaryEdge(ref manifold, shapeA, triangleIndex, vertices, relativeMatrix, hullB, hullSpeculativeDistance);
                        }
                    }
                }

                int manifoldPointCount = manifold.pointCount;

                if (manifoldPointCount > 0)
                {
                    B3_ASSERT(manifold.feature != B3TriangleFeature.b3_featureNone);

                    B3TriangleFeature pointFeature = manifold.feature;
                    if (pointFeature == B3TriangleFeature.b3_featureHullFace && nearFeature != B3TriangleFeature.b3_featureHullFace && nearFeature != B3TriangleFeature.b3_featureNone)
                    {
                        pointFeature = nearFeature;
                    }
                    else if (pointFeature == B3TriangleFeature.b3_featureHullFace && nearFeature == B3TriangleFeature.b3_featureNone && result == B3NeighborResult.b3_neighborAdmit)
                    {
                        pointFeature = B3TriangleFeature.b3_featureTriangleFace;
                    }

                    for (int i = 0; i < manifoldPointCount; ++i)
                    {
                        manifold.points[i].triangleFeature = (byte)pointFeature;
                        manifold.points[i].meshFlags = meshFlags;
                    }

                    manifold.triangleIndex = triangleIndex;
                    manifold.triangleNormal = b3MakeNormalFromPoints(vertices[0], vertices[1], vertices[2]);

                    survivorManifolds[survivorIndex] = manifoldCount;
                    manifoldCount += 1;
                    totalPointCount += manifoldPointCount;
                }
            }

            if (hullB != null && handleGhosts)
            {
                // Cull triangles fully below the hull face when it rests on a triangle and has a tilted manifold normal. This
                // helps when a box slides across a chamfered channel.
                float tolerance = B3_NEIGHBOR_TOLERANCE;
                float cosSquaredTolerance = 1.0f - tolerance * tolerance;
                ref readonly B3LocalManifold resting = ref Unsafe.NullRef<B3LocalManifold>();
                for (int i = 0; i < manifoldCount && Unsafe.IsNullRef(in resting); ++i)
                {
                    ref readonly B3LocalManifold manifold = ref manifoldBuffer[i];
                    float cosAngle = b3Dot(manifold.normal, manifold.triangleNormal);
                    if (manifold.pointCount > 0 && manifold.feature == B3TriangleFeature.b3_featureHullFace && cosAngle > 0.0f && cosAngle * cosAngle >= cosSquaredTolerance)
                    {
                        resting = ref manifold;
                    }
                }

                if (!Unsafe.IsNullRef(in resting))
                {
                    Vector3 normal = resting.triangleNormal;
                    ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(hullB);
                    float hullBottom = float.MaxValue;
                    for (int i = 0; i < hullB.vertexCount; ++i)
                    {
                        hullBottom = b3MinFloat(hullBottom, b3Dot(normal, hullPoints[i]));
                    }

                    float restingSeparation = float.MaxValue;
                    for (int i = 0; i < resting.pointCount; ++i)
                    {
                        restingSeparation = b3MinFloat(restingSeparation, resting.points[i].separation);
                    }

                    // Padding
                    hullBottom = b3MinFloat(hullBottom, hullBottom - restingSeparation + 0.25f * linearSlop);

                    for (int i = 0; i < survivorCount; ++i)
                    {
                        if (survivorManifolds[i] == B3_NULL_INDEX)
                        {
                            continue;
                        }

                        ref B3LocalManifold manifold = ref manifoldBuffer[survivorManifolds[i]];
                        ReadOnlySpan<Vector3> vertices = survivorVertices[(3 * i)..];
                        float cosAngle = b3Dot(manifold.normal, normal);
                        float height = b3MaxFloat(b3Dot(normal, vertices[0]), b3MaxFloat(b3Dot(normal, vertices[1]), b3Dot(normal, vertices[2])));
                        if ((cosAngle <= 0.0f || cosAngle * cosAngle < cosSquaredTolerance) && height < hullBottom)
                        {
                            manifold.pointCount = 0;
                        }
                    }
                }
            }

            for (int manifoldIndex = 0; manifoldIndex < manifoldCount; ++manifoldIndex)
            {
                ref B3LocalManifold manifold = ref manifoldBuffer[manifoldIndex];
                if (manifold.pointCount > 0)
                {
                    acceptedManifolds[acceptedManifoldCount++] = new B3Slice<B3LocalManifold>(manifoldBuffer, manifoldIndex);
                }
            }

            B3_ASSERT(acceptedManifoldCount <= triangleCount);

            if (acceptedManifoldCount == 0)
            {
                return 0;
            }

            B3Cluster[] clusters = b3Bump<B3Cluster>(arena, acceptedManifoldCount);
            Span<int> clusterMemberships = b3Bump<int>(arena, acceptedManifoldCount);

            // Cluster tolerance is tighter than the warm starting manifold matching tolerance. These
            // serve different purposes.
            float clusterThreshold = 0.996f;
            int clusterCount = 0;
            int clusterPointCount = 0;
            for (int i = 0; i < acceptedManifoldCount; ++i)
            {
                clusterMemberships[i] = B3_NULL_INDEX;

                ref readonly B3LocalManifold manifold = ref acceptedManifolds[i][0];
                clusterPointCount += manifold.pointCount;

                // Cluster based on the triangle normal and contact normal.
                // The first cluster found is accepted because the tolerance is tight.
                // todo consider requiring the triangles to be connect by an edge.
                // todo consider looking for the best cluster instead of the first one within tolerance
                // This bool is here to allow quick testing with and without clustering.
                bool allowClustering = true;
                Vector3 manifoldNormal = manifold.normal;
                Vector3 triangleNormal = manifold.triangleNormal;
                int clusterIndex = B3_NULL_INDEX;
                for (int j = 0; j < clusterCount && allowClustering; ++j)
                {
                    float cosManifoldAngle = b3Dot(clusters[j].manifoldNormal, manifoldNormal);
                    float cosTriangleAngle = b3Dot(clusters[j].triangleNormal, triangleNormal);
                    if (cosManifoldAngle <= clusterThreshold || cosTriangleAngle <= clusterThreshold)
                    {
                        continue;
                    }

                    // Found a cluster
                    clusterIndex = j;
                    break;
                }

                if (clusterIndex != B3_NULL_INDEX)
                {
                    clusterMemberships[i] = clusterIndex;
                    clusters[clusterIndex].pointCapacity += manifold.pointCount;
                }
                else
                {
                    clusters[clusterCount].manifoldNormal = manifoldNormal;
                    clusters[clusterCount].triangleNormal = triangleNormal;
                    clusters[clusterCount].pointCapacity = manifold.pointCount;
                    clusterMemberships[i] = clusterCount;
                    clusterCount += 1;
                }
            }

            if (clusterPointCount == 0)
            {
                return 0;
            }

            if (clusterCount > manifoldCapacity)
            {
                Span<float> clusterSeparations = b3Bump<float>(arena, clusterCount);
                Span<int> clusterRemap = b3Bump<int>(arena, clusterCount);
                for (int i = 0; i < clusterCount; ++i)
                {
                    clusterSeparations[i] = float.MaxValue;
                    clusterRemap[i] = B3_NULL_INDEX;
                }

                // Compute cluster separations.
                for (int i = 0; i < acceptedManifoldCount; ++i)
                {
                    ref readonly B3LocalManifold manifold = ref acceptedManifolds[i][0];
                    int clusterIndex = clusterMemberships[i];
                    for (int j = 0; j < manifold.pointCount; ++j)
                    {
                        clusterSeparations[clusterIndex] = b3MinFloat(clusterSeparations[clusterIndex], manifold.points[j].separation);
                    }
                }

                int keptCount = 0;

                // If there are 8 or more manifolds then find the best per octant region.
                if (manifoldCapacity >= 8)
                {
                    Span<int> octantClusters = [B3_NULL_INDEX, B3_NULL_INDEX, B3_NULL_INDEX, B3_NULL_INDEX, B3_NULL_INDEX, B3_NULL_INDEX, B3_NULL_INDEX, B3_NULL_INDEX];
                    for (int i = 0; i < clusterCount; ++i)
                    {
                        Vector3 normal = b3InvRotateVector(transformAtoB.q, clusters[i].manifoldNormal);
                        int octant = (normal.X > 0.0f ? 1 : 0) | (normal.Y > 0.0f ? 2 : 0) | (normal.Z > 0.0f ? 4 : 0);
                        int best = octantClusters[octant];
                        if (best == B3_NULL_INDEX || clusterSeparations[i] < clusterSeparations[best])
                        {
                            octantClusters[octant] = i;
                        }
                    }

                    for (int i = 0; i < 8; ++i)
                    {
                        if (octantClusters[i] != B3_NULL_INDEX)
                        {
                            // This cluster wins the octant.
                            clusterRemap[octantClusters[i]] = 0;
                            keptCount += 1;
                        }
                    }
                }

                // If the octant culling left some capacity then find the deepest remaining clusters.
                while (keptCount < manifoldCapacity)
                {
                    int best = B3_NULL_INDEX;
                    for (int i = 0; i < clusterCount; ++i)
                    {
                        if (clusterRemap[i] != B3_NULL_INDEX)
                        {
                            continue;
                        }

                        if (best == B3_NULL_INDEX || clusterSeparations[i] < clusterSeparations[best])
                        {
                            best = i;
                        }
                    }

                    B3_ASSERT(best != B3_NULL_INDEX);

                    // This cluster wins the separation test.
                    clusterRemap[best] = 0;
                    keptCount += 1;
                }

                // Remap the winning clusters.
                keptCount = 0;
                for (int i = 0; i < clusterCount; ++i)
                {
                    if (clusterRemap[i] != B3_NULL_INDEX)
                    {
                        clusters[keptCount] = clusters[i];
                        clusterRemap[i] = keptCount;
                        keptCount += 1;
                    }
                }

                for (int i = 0; i < acceptedManifoldCount; ++i)
                {
                    clusterMemberships[i] = clusterRemap[clusterMemberships[i]];
                }

                clusterCount = keptCount;
            }

            // Setup clusters
            B3LocalManifoldPoint[] clusterPoints = b3Bump<B3LocalManifoldPoint>(arena, clusterPointCount);
            int pointOffset = 0;

            for (int i = 0; i < clusterCount; ++i)
            {
                ref B3Cluster cluster = ref clusters[i];
                cluster.points = new B3Slice<B3LocalManifoldPoint>(clusterPoints, pointOffset);
                cluster.pointCount = 0;
                pointOffset += cluster.pointCapacity;
            }

            // Populate clusters
            for (int i = 0; i < acceptedManifoldCount; ++i)
            {
                int clusterIndex = clusterMemberships[i];
                if (clusterIndex == B3_NULL_INDEX)
                {
                    continue;
                }

                B3_ASSERT(0 <= clusterIndex && clusterIndex < clusterCount);

                ref B3LocalManifold am = ref acceptedManifolds[i][0];
                ref B3Cluster cm = ref clusters[clusterIndex];
                for (int j = 0; j < am.pointCount; ++j)
                {
                    B3_ASSERT(cm.pointCount < cm.pointCapacity);
                    ref B3LocalManifoldPoint ap = ref am.points[j];
                    ref B3LocalManifoldPoint cp = ref cm.points[cm.pointCount];

                    cp.triangleIndex = am.triangleIndex;
                    cp.point = ap.point;
                    cp.separation = ap.separation;
                    cp.pair = ap.pair;
                    cp.triangleFeature = ap.triangleFeature;
                    cp.meshFlags = ap.meshFlags;
                    cm.pointCount += 1;
                }
            }

            // Simplify clusters
            for (int i = 0; i < clusterCount; ++i)
            {
                ref B3Cluster cm = ref clusters[i];
                B3_ASSERT(cm.pointCount == cm.pointCapacity);
                int reducedCount = b3ReduceCluster(cm.points, cm.pointCount, cm.triangleNormal, arena);
                cm.pointCount = reducedCount;
            }

            clustersOut = clusters;
            return clusterCount;
        }

        public static bool b3ComputeMeshManifolds(B3World world, int workerIndex, B3Contact contact, B3Shape shapeA,
            ReadOnlySpan<ushort> materialMap, in B3WorldTransform transformA, B3Shape shapeB, in B3WorldTransform transformB, bool isFast,
            B3Arena parentArena)
        {
            B3WorldTransform xfA = transformA;
            B3WorldTransform xfB = transformB;

            // Local copy so the allocations are released on return
            B3Arena arena = parentArena.Clone();

            B3_ASSERT(shapeA.type == B3ShapeType.b3_meshShape || shapeA.type == B3ShapeType.b3_heightShape);
            B3TaskContext context = b3Array_Get(ref world.taskContexts, workerIndex);

            b3RefreshCache(contact, shapeA, xfA, shapeB.aabb, arena);

            ref B3MeshContact meshContact = ref contact.meshContact;
            B3Transform transformAtoB = b3InvMulWorldTransforms(xfB, xfA);
            bool enableSpeculative = (contact.flags & (uint)B3ContactFlags.b3_enableSpeculativePoints) != 0;
            bool handleGhosts = B3_FORCE_GHOST_COLLISIONS == 0;

            B3Slice<B3Cluster> clusters = default;
            int clusterCount = b3CollideMeshTriangles(ref clusters, shapeA, shapeB, transformAtoB, meshContact.triangleCache.data, meshContact.triangleCache.count, enableSpeculative, handleGhosts, isFast, B3_MAX_MANIFOLDS, context, arena);

            if (clusterCount == 0)
            {
                // Avoid the call in the common case of no manifold. This path is hot for non-touching contacts.
                if (contact.manifoldCount > 0)
                {
                    b3ResizeContactManifolds(world, contact, 0);
                }
                return false;
            }

            float restOffset = B3_MESH_REST_OFFSET;

            // Make a temporary copy of previous manifolds
            int oldManifoldCount = contact.manifoldCount;
            B3_ASSERT(oldManifoldCount <= B3_MAX_MANIFOLDS);
            B3FixedArray8<B3Manifold> oldManifolds = default;
            if (oldManifoldCount > 0)
            {
                b3MemCpy<B3Manifold>(oldManifolds, contact.manifolds, oldManifoldCount);
            }

            // Resize and zero manifolds
            b3ResizeContactManifolds(world, contact, clusterCount);
            Span<B3Manifold> manifolds = contact.manifolds;

            B3FixedArray8<bool> consumed = default;

            B3Matrix3 matrixB = b3MakeMatrixFromQuat(xfB.q);
            Vector3 offsetA = b3SubPos(xfB.p, xfA.p);

            float normalMatchTolerance = 0.995f;
            for (int i = 0; i < clusterCount; ++i)
            {
                ref B3Cluster cm = ref clusters[i];
                int pointCount = cm.pointCount;
                B3_ASSERT(0 < pointCount && pointCount <= B3_MAX_MANIFOLD_POINTS);

                ref B3Manifold manifold = ref manifolds[i];
                manifold.pointCount = pointCount;
                manifold.normal = b3MulMV(matrixB, cm.manifoldNormal);

                Vector3 clusterNormal = b3MulMV(matrixB, cm.manifoldNormal);
                float bestDot = normalMatchTolerance;
                int bestIndex = B3_NULL_INDEX;

                for (int j = 0; j < oldManifoldCount; ++j)
                {
                    if (consumed[j] == true)
                    {
                        continue;
                    }

                    float dot = b3Dot(oldManifolds[j].normal, clusterNormal);
                    if (dot > bestDot)
                    {
                        bestIndex = j;
                        bestDot = dot;
                    }
                }

                scoped ref B3Manifold matchedManifold = ref Unsafe.NullRef<B3Manifold>();
                if (bestIndex != B3_NULL_INDEX)
                {
                    matchedManifold = ref oldManifolds[bestIndex];
                    manifold.frictionImpulse = matchedManifold.frictionImpulse;
                    manifold.rollingImpulse = matchedManifold.rollingImpulse;
                    manifold.twistImpulse = matchedManifold.twistImpulse;
                    consumed[bestIndex] = true;
                }

                for (int j = 0; j < pointCount; ++j)
                {
                    ref readonly B3LocalManifoldPoint source = ref cm.points[j];
                    ref B3ManifoldPoint target = ref manifold.points[j];

                    // Contact points are computed in frame B
                    target.anchorB = b3MulMV(matrixB, source.point);
                    target.anchorA = b3Add(target.anchorB, offsetA);
                    target.separation = source.separation - restOffset;
                    target.featureId = b3MakeFeatureId(source.pair);
                    target.triangleIndex = source.triangleIndex;
                    target.triangleFeature = source.triangleFeature;
                    target.meshFlags = source.meshFlags;

                    // Preserve normal impulse if possible
                    if (!Unsafe.IsNullRef(ref matchedManifold))
                    {
                        int oldPointCount = matchedManifold.pointCount;
                        for (int k = 0; k < oldPointCount; ++k)
                        {
                            ref B3ManifoldPoint oldPt = ref matchedManifold.points[k];

                            if (target.featureId == oldPt.featureId && target.triangleIndex == oldPt.triangleIndex)
                            {
                                target.normalImpulse = oldPt.normalImpulse;
                                target.persisted = true;

                                // claimed
                                oldPt.triangleIndex = B3_NULL_INDEX;
                                break;
                            }
                        }
                    }
                }
            }

            ReadOnlySpan<B3SurfaceMaterial> materialsA = b3GetShapeMaterials(shapeA);
            ref readonly B3SurfaceMaterial materialB = ref b3GetShapeMaterials(shapeB)[0];
            Vector3 tangentVelocityA = b3Vec3_zero;

            // Update friction and restitution if the mesh has per triangle material
            if (shapeA.materialCount > 0)
            {
                float friction = 0.0f;
                float restitution = 0.0f;
                float sampleCount = 0.0f;

                ReadOnlySpan<byte> materialIndices = default;
                if (shapeA.type == B3ShapeType.b3_meshShape)
                {
                    materialIndices = b3GetMeshMaterialIndices(shapeA.us.mesh.data);
                }
                else
                {
                    materialIndices = b3GetHeightFieldMaterialIndices(shapeA.us.heightField);
                }

                for (int i = 0; i < clusterCount; ++i)
                {
                    ref B3Manifold manifold = ref manifolds[i];
                    int pointCount = manifold.pointCount;
                    for (int j = 0; j < pointCount; ++j)
                    {
                        int triangleIndex = manifold.points[j].triangleIndex;
                        int materialIndex = 0;
                        if (shapeA.type == B3ShapeType.b3_meshShape)
                        {
                            materialIndex = materialIndices[triangleIndex];

                            if (!materialMap.IsEmpty)
                            {
                                materialIndex = materialMap[materialIndex];
                            }
                        }
                        else
                        {
                            materialIndex = materialIndices[triangleIndex >> 1];
                        }

                        materialIndex = b3ClampInt(materialIndex, 0, shapeA.materialCount - 1);
                        B3SurfaceMaterial material = materialsA[materialIndex];
                        friction += world.frictionCallback(material.friction, material.userMaterialId, materialB.friction, materialB.userMaterialId);
                        restitution += world.restitutionCallback(material.restitution, material.userMaterialId, materialB.restitution, materialB.userMaterialId);

                        tangentVelocityA = b3Add(tangentVelocityA, material.tangentVelocity);

                        sampleCount += 1.0f;
                    }
                }

                if (sampleCount > 0.0f)
                {
                    float invCount = 1.0f / sampleCount;
                    contact.friction = invCount * friction;
                    contact.restitution = invCount * restitution;
                    tangentVelocityA = b3MulSV(invCount, tangentVelocityA);
                }

                B3_ASSERT(b3IsValidFloat(contact.friction) && contact.friction >= 0.0f);
                B3_ASSERT(b3IsValidFloat(contact.restitution) && contact.restitution >= 0.0f);
            }
            else
            {
                // Keep these updated in case the values on the shapes are modified
                contact.friction = world.frictionCallback(materialsA[0].friction, materialsA[0].userMaterialId, materialB.friction, materialB.userMaterialId);
                contact.restitution = world.restitutionCallback(materialsA[0].restitution, materialsA[0].userMaterialId, materialB.restitution, materialB.userMaterialId);
                tangentVelocityA = materialsA[0].tangentVelocity;
            }

            tangentVelocityA = b3RotateVector(xfA.q, tangentVelocityA);

            float radiusB = 0.0f;
            if (shapeB.type == B3ShapeType.b3_sphereShape)
            {
                radiusB = shapeB.us.sphere.radius;
            }
            else if (shapeB.type == B3ShapeType.b3_capsuleShape)
            {
                radiusB = shapeB.us.capsule.radius;
            }
            else if (shapeB.type == B3ShapeType.b3_hullShape)
            {
                radiusB = shapeB.us.hull.innerRadius;
            }

            contact.rollingResistance = materialB.rollingResistance * radiusB;

            Vector3 tangentVelocityB = b3RotateVector(xfB.q, materialB.tangentVelocity);
            contact.tangentVelocity = b3Sub(tangentVelocityA, tangentVelocityB);
            return true;
        }

        /// <summary>
        /// Mesh collision testing interface.
        /// </summary>
        public static int b3CollideMeshAndShape(Span<B3Manifold> manifolds, int capacity, in B3Mesh mesh, B3Shape shapeB,
            B3AABB localBounds, B3Transform transformBtoA, bool enableSpeculative, bool handleGhosts)
        {
            if (capacity <= 0)
            {
                return 0;
            }

            B3Shape meshShape = new B3Shape { type = B3ShapeType.b3_meshShape, us = { mesh = mesh } };

            B3Arena arena = b3CreateArena(64 * 1024);

            float margin = B3_SPECULATIVE_DISTANCE;
            Vector3 extension = new Vector3(margin, margin, margin);
            B3AABB shapeBounds = b3AABB_Transform(transformBtoA, localBounds);
            B3AABB queryBounds = new B3AABB
            {
                lowerBound = b3Sub(shapeBounds.lowerBound, extension),
                upperBound = b3Add(shapeBounds.upperBound, extension),
            };

            B3TriangleQueryContext queryContext = new B3TriangleQueryContext
            {
                arena = arena,
                indices = b3Bump<int>(arena, B3_INITIAL_TRIANGLE_CAPACITY),
                capacity = B3_INITIAL_TRIANGLE_CAPACITY,
            };

            b3QueryMesh(mesh, queryBounds, b3CollectTriangleIndicesCallback, queryContext);

            int triangleCount = queryContext.count;
            Span<B3TriangleCache> triangleCaches = b3Bump<B3TriangleCache>(arena, triangleCount);
            for (int i = 0; i < triangleCount; ++i)
            {
                triangleCaches[i] = new B3TriangleCache { triangleIndex = queryContext.indices[i] };
            }

            B3Transform transformAtoB = b3InvertTransform(transformBtoA);

            B3Slice<B3Cluster> clusters = default;
            int manifoldCapacity = b3MinInt(capacity, B3_MAX_MANIFOLDS);
            int clusterCount = b3CollideMeshTriangles(ref clusters, meshShape, shapeB, transformAtoB, triangleCaches, triangleCount, enableSpeculative, handleGhosts, false, manifoldCapacity, null, arena);

            int count = b3MinInt(clusterCount, capacity);
            B3Matrix3 matrixB = b3MakeMatrixFromQuat(transformBtoA.q);
            float restOffset = B3_MESH_REST_OFFSET;

            for (int i = 0; i < count; ++i)
            {
                ref readonly B3Cluster cluster = ref clusters[i];
                ref B3Manifold manifold = ref manifolds[i];
                manifold = new B3Manifold();
                manifold.normal = b3MulMV(matrixB, cluster.manifoldNormal);
                manifold.pointCount = cluster.pointCount;

                for (int j = 0; j < cluster.pointCount; ++j)
                {
                    ref readonly B3LocalManifoldPoint source = ref cluster.points[j];
                    ref B3ManifoldPoint target = ref manifold.points[j];
                    target.anchorB = b3MulMV(matrixB, source.point);
                    target.anchorA = b3Add(target.anchorB, transformBtoA.p);
                    target.separation = source.separation - restOffset;
                    target.featureId = b3MakeFeatureId(source.pair);
                    target.triangleIndex = source.triangleIndex;
                    target.triangleFeature = source.triangleFeature;
                    target.meshFlags = source.meshFlags;
                }
            }

            b3DestroyArena(arena);
            return count;
        }

        /// <summary>
        /// Collide a mesh and hull for testing.
        /// </summary>
        public static int b3CollideMeshAndHull(Span<B3Manifold> manifolds, int capacity, in B3Mesh mesh, B3HullData hull,
            B3Transform transformBtoA, bool enableSpeculative, bool handleGhosts)
        {
            B3Shape hullShape = new B3Shape { type = B3ShapeType.b3_hullShape, us = { hull = hull } };

            return b3CollideMeshAndShape(manifolds, capacity, mesh, hullShape, hull.aabb, transformBtoA, enableSpeculative, handleGhosts);
        }

        /// <summary>
        /// Collide a mesh and sphere for testing.
        /// </summary>
        public static int b3CollideMeshAndSphere(Span<B3Manifold> manifolds, int capacity, in B3Mesh mesh, in B3Sphere sphere,
            B3Transform transformBtoA, bool enableSpeculative, bool handleGhosts)
        {
            B3Shape sphereShape = new B3Shape { type = B3ShapeType.b3_sphereShape, us = { sphere = sphere } };

            Vector3 extent = new Vector3(sphere.radius, sphere.radius, sphere.radius);
            B3AABB bounds = new B3AABB { lowerBound = b3Sub(sphere.center, extent), upperBound = b3Add(sphere.center, extent) };
            return b3CollideMeshAndShape(manifolds, capacity, mesh, sphereShape, bounds, transformBtoA, enableSpeculative, handleGhosts);
        }
    }
}
