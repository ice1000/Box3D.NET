// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3MeshContacts;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.Shared.GhostCollisions;

namespace Box3D.NET.Shared
{
    public static class GhostOracle
    {
        public const int ORACLE_MAX_VERTICES = 256;
        public const int ORACLE_MAX_INDICES = (3 * 512);
        public const int ORACLE_MAX_TRIANGLES = 256;
        public const float ORACLE_CONTAIN_TOLERANCE = 1.0e-4f;
        public static float ORACLE_MIN_DISTANCE => 0.1f * B3_LINEAR_SLOP;
        public const int ORACLE_MAX_MANIFOLDS = 128;
        public const int ORACLE_MAX_POINTS = 128;
        public const int ORACLE_SCAN_POSES = 500;

        public static string[] g_oracleSceneNames = ["flat", "fan", "crest", "valley", "ridge", "saddle ridge", "rail", "wave"];

        public static int AddVertex(OracleBuilder builder, Vector3 vertex)
        {
            B3_ASSERT(builder.vertexCount < ORACLE_MAX_VERTICES);
            if (builder.vertexCount == ORACLE_MAX_VERTICES)
            {
                return 0;
            }

            builder.vertices[builder.vertexCount] = vertex;
            return builder.vertexCount++;
        }

        /// <summary>
        /// Winds the triangle to face the given direction
        /// </summary>
        public static void AddTriangle(OracleBuilder builder, int a, int b, int c, Vector3 facing)
        {
            B3_ASSERT(builder.indexCount + 3 <= ORACLE_MAX_INDICES);
            if (builder.indexCount + 3 > ORACLE_MAX_INDICES)
            {
                return;
            }

            Vector3 va = builder.vertices[a];
            Vector3 normal = b3Cross(b3Sub(builder.vertices[b], va), b3Sub(builder.vertices[c], va));
            if (b3Dot(normal, facing) < 0.0f)
            {
                int temp = b;
                b = c;
                c = temp;
            }

            builder.indices[builder.indexCount++] = a;
            builder.indices[builder.indexCount++] = b;
            builder.indices[builder.indexCount++] = c;
        }

        /// <summary>
        /// Up facing grid with alternating diagonals
        /// </summary>
        public static void BuildGrid(OracleBuilder builder, int countX, int countZ, float cellSize, OracleHeightFcn height)
        {
            float x0 = -0.5f * cellSize * countX;
            float z0 = -0.5f * cellSize * countZ;
            int @base = builder.vertexCount;
            for (int k = 0; k <= countZ; ++k)
            {
                for (int i = 0; i <= countX; ++i)
                {
                    float x = x0 + cellSize * i;
                    float z = z0 + cellSize * k;
                    AddVertex(builder, new Vector3(x, height(x, z), z));
                }
            }

            int stride = countX + 1;
            for (int k = 0; k < countZ; ++k)
            {
                for (int i = 0; i < countX; ++i)
                {
                    int a = @base + k * stride + i;
                    int b = a + 1;
                    int c = a + stride + 1;
                    int d = a + stride;
                    if (((i + k) & 1) != 0)
                    {
                        AddTriangle(builder, a, d, b, b3Vec3_axisY);
                        AddTriangle(builder, b, d, c, b3Vec3_axisY);
                    }
                    else
                    {
                        AddTriangle(builder, a, d, c, b3Vec3_axisY);
                        AddTriangle(builder, a, c, b, b3Vec3_axisY);
                    }
                }
            }
        }

        public static float FlatHeight(float x, float z)
        {
            return 0.0f;
        }

        public static float CrestHeight(float x, float z)
        {
            return -0.26795f * MathF.Abs(x);
        }

        public static float ValleyHeight(float x, float z)
        {
            return 0.26795f * MathF.Abs(x);
        }

        public static float RidgeHeight(float x, float z)
        {
            return -MathF.Abs(x);
        }

        /// <summary>
        /// libm trig differs in the last bit between platforms, which would make each a different mesh
        /// </summary>
        public static float WaveHeight(float x, float z)
        {
            float s1 = b3ComputeCosSin(2.3f * x + 0.4f).sine;
            float c1 = b3ComputeCosSin(1.7f * z).cosine;
            float s2 = b3ComputeCosSin(4.1f * z - 1.3f * x).sine;
            return 0.12f * s1 * c1 + 0.05f * s2;
        }

        public static void BuildFan(OracleBuilder builder)
        {
            int center = AddVertex(builder, b3Vec3_zero);
            for (int i = 0; i < 6; ++i)
            {
                B3CosSin cs = b3ComputeCosSin((i + 0.5f) * B3_PI / 3.0f);
                AddVertex(builder, new Vector3(2.0f * cs.cosine, 0.0f, 2.0f * cs.sine));
            }

            for (int i = 0; i < 6; ++i)
            {
                AddTriangle(builder, center, 1 + i, 1 + (i + 1) % 6, b3Vec3_axisY);
            }
        }

        /// <summary>
        /// A ridge along x running into a rising wall, so the ridge end is a saddle vertex
        /// </summary>
        public static void BuildSaddleRidge(OracleBuilder builder)
        {
            Span<float> xs = [-2.0f, 0.0f, 1.0f];
            Span<float> crests = [-0.004f, 0.0f, 0.3f];
            Span<float> sides = [-0.7f, -0.7f, -0.4f];
            for (int i = 0; i < 3; ++i)
            {
                AddVertex(builder, new Vector3(xs[i], sides[i], -1.0f));
                AddVertex(builder, new Vector3(xs[i], crests[i], 0.0f));
                AddVertex(builder, new Vector3(xs[i], sides[i], 1.0f));
            }

            for (int i = 0; i < 2; ++i)
            {
                for (int k = 0; k < 2; ++k)
                {
                    int a = 3 * i + k;
                    AddTriangle(builder, a, a + 1, a + 3, b3Vec3_axisY);
                    AddTriangle(builder, a + 3, a + 1, a + 4, b3Vec3_axisY);
                }
            }
        }

        /// <summary>
        /// A wall facing -z meeting a narrow top at a convex edge, like a conveyor side rail
        /// </summary>
        public static void BuildRail(OracleBuilder builder)
        {
            Span<float> sectionZ = [0.0f, 0.0f, GHOST_RAIL_THICKNESS, GHOST_RAIL_THICKNESS];
            Span<float> sectionY = [0.0f, GHOST_RAIL_HEIGHT, GHOST_RAIL_HEIGHT, 0.0f];
            int columns = 5;
            for (int row = 0; row < 4; ++row)
            {
                for (int column = 0; column < columns; ++column)
                {
                    AddVertex(builder, new Vector3(-0.5f + 0.25f * column, sectionY[row], sectionZ[row]));
                }
            }

            Span<Vector3> facings = [new Vector3(0.0f, 0.0f, -1.0f), b3Vec3_axisY, b3Vec3_axisZ];
            for (int row = 0; row < 3; ++row)
            {
                for (int column = 0; column < columns - 1; ++column)
                {
                    int a = columns * row + column;
                    int b = a + 1;
                    int c = a + columns + 1;
                    int d = a + columns;
                    if (((row + column) & 1) != 0)
                    {
                        AddTriangle(builder, a, d, b, facings[row]);
                        AddTriangle(builder, d, c, b, facings[row]);
                    }
                    else
                    {
                        AddTriangle(builder, a, d, c, facings[row]);
                        AddTriangle(builder, c, b, a, facings[row]);
                    }
                }
            }
        }

        /// <summary>
        /// Caller destroys with b3DestroyMesh
        /// </summary>
        public static B3MeshData CreateOracleMesh(OracleScene scene)
        {
            OracleBuilder builder = new OracleBuilder();
            builder.vertexCount = 0;
            builder.indexCount = 0;

            switch (scene)
            {
                case OracleScene.e_oracleFlat:
                    BuildGrid(builder, 6, 6, 0.5f, FlatHeight);
                    break;

                case OracleScene.e_oracleFan:
                    BuildFan(builder);
                    break;

                case OracleScene.e_oracleCrest:
                    BuildGrid(builder, 8, 4, 0.5f, CrestHeight);
                    break;

                case OracleScene.e_oracleValley:
                    BuildGrid(builder, 8, 4, 0.5f, ValleyHeight);
                    break;

                case OracleScene.e_oracleRidge:
                    BuildGrid(builder, 6, 4, 0.5f, RidgeHeight);
                    break;

                case OracleScene.e_oracleSaddleRidge:
                    BuildSaddleRidge(builder);
                    break;

                case OracleScene.e_oracleRail:
                    BuildRail(builder);
                    break;

                case OracleScene.e_oracleWave:
                    BuildGrid(builder, 12, 12, 0.25f, WaveHeight);
                    break;

                default:
                    return null;
            }

            B3MeshDef def = default;
            def.vertices = builder.vertices;
            def.stride = (ulong)Unsafe.SizeOf<Vector3>();
            def.vertexCount = builder.vertexCount;
            def.indices = builder.indices;
            def.triangleCount = builder.indexCount / 3;
            def.weldVertices = true;
            def.weldTolerance = 0.001f;
            def.identifyEdges = true;
            return b3CreateMesh(def, default, 0);
        }

        public static float RandomUnit(ref OracleRandom random)
        {
            uint x = random.state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            random.state = x;
            return (x >> 8) / 16777216.0f;
        }

        public static float RandomRange(ref OracleRandom random, float lower, float upper)
        {
            return lower + (upper - lower) * RandomUnit(ref random);
        }

        public static Vector3 RandomDirection(ref OracleRandom random)
        {
            for (int i = 0; i < 16; ++i)
            {
                Vector3 v = new Vector3(RandomRange(ref random, -1.0f, 1.0f), RandomRange(ref random, -1.0f, 1.0f), RandomRange(ref random, -1.0f, 1.0f));
                float lengthSquared = b3LengthSquared(v);
                if (0.01f < lengthSquared && lengthSquared <= 1.0f)
                {
                    return b3MulSV(1.0f / MathF.Sqrt(lengthSquared), v);
                }
            }

            return b3Vec3_axisY;
        }

        /// <summary>
        /// Direction within the given angle of the axis
        /// </summary>
        public static Vector3 RandomTilt(ref OracleRandom random, Vector3 axis, float maxAngle)
        {
            Vector3 perp = b3Cross(axis, RandomDirection(ref random));
            float length = b3Length(perp);
            if (length < 1.0e-4f)
            {
                return axis;
            }

            perp = b3MulSV(1.0f / length, perp);
            B3CosSin cs = b3ComputeCosSin(RandomRange(ref random, 0.0f, maxAngle));
            return b3Add(b3MulSV(cs.cosine, axis), b3MulSV(cs.sine, perp));
        }

        public static bool CollectPair(Vector3 a, Vector3 b, Vector3 c, int triangleIndex, object context)
        {
            OracleReference reference = (OracleReference)context;

            // A truncated union would misjudge the pose
            B3_ASSERT(reference.pairCount < ORACLE_MAX_TRIANGLES);
            if (reference.pairCount == ORACLE_MAX_TRIANGLES)
            {
                return false;
            }

            OraclePair pair = reference.pairs[reference.pairCount];
            pair.CopyFrom(new OraclePair());
            pair.triangleIndex = triangleIndex;
            pair.vertices[0] = a;
            pair.vertices[1] = b;
            pair.vertices[2] = c;
            pair.faceNormal = b3Normalize(b3Cross(b3Sub(b, a), b3Sub(c, a)));
            pair.owned = true;
            pair.dominatedBy = -1;
            reference.pairCount += 1;
            return true;
        }

        /// <summary>
        /// From Real-time Collision Detection, p141
        /// </summary>
        public static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b3Sub(b, a);
            Vector3 ac = b3Sub(c, a);
            Vector3 ap = b3Sub(p, a);
            float d1 = b3Dot(ab, ap);
            float d2 = b3Dot(ac, ap);
            if (d1 <= 0.0f && d2 <= 0.0f)
            {
                return a;
            }

            Vector3 bp = b3Sub(p, b);
            float d3 = b3Dot(ab, bp);
            float d4 = b3Dot(ac, bp);
            if (d3 >= 0.0f && d4 <= d3)
            {
                return b;
            }

            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0.0f && d1 >= 0.0f && d3 <= 0.0f)
            {
                return b3MulAdd(a, d1 / (d1 - d3), ab);
            }

            Vector3 cp = b3Sub(p, c);
            float d5 = b3Dot(ab, cp);
            float d6 = b3Dot(ac, cp);
            if (d6 >= 0.0f && d5 <= d6)
            {
                return c;
            }

            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0.0f && d2 >= 0.0f && d6 <= 0.0f)
            {
                return b3MulAdd(a, d2 / (d2 - d6), ac);
            }

            float va = d3 * d6 - d5 * d4;
            if (va <= 0.0f && (d4 - d3) >= 0.0f && (d5 - d6) >= 0.0f)
            {
                float w2 = (d4 - d3) / ((d4 - d3) + (d5 - d6));
                return b3MulAdd(b, w2, b3Sub(c, b));
            }

            float denom = 1.0f / (va + vb + vc);
            float v = vb * denom;
            float w = vc * denom;
            return b3Add(a, b3Add(b3MulSV(v, ab), b3MulSV(w, ac)));
        }

        /// <summary>
        /// The closest pair of each nearby triangle and the union distance
        /// </summary>
        public static float ComputePairs(OracleReference reference, B3MeshData mesh, B3HullData hull, B3Transform transform)
        {
            reference.pairCount = 0;

            B3AABB bounds = b3ComputeHullAABB(hull, transform);
            // Collided points can be well past the speculative distance and the proximal test looks around them
            float margin = 0.25f;
            bounds.lowerBound = b3Sub(bounds.lowerBound, new Vector3(margin, margin, margin));
            bounds.upperBound = b3Add(bounds.upperBound, new Vector3(margin, margin, margin));

            B3Mesh meshShape = new B3Mesh { data = mesh, scale = b3Vec3_one };
            b3QueryMesh(meshShape, bounds, CollectPair, reference);

            float minDistance = float.MaxValue;
            for (int i = 0; i < reference.pairCount; ++i)
            {
                OraclePair pair = reference.pairs[i];
                B3DistanceInput input = default;
                input.proxyA = new B3ShapeProxy(pair.vertices, 3, 0.0f);
                input.proxyB = new B3ShapeProxy(b3GetHullPoints(hull), hull.vertexCount, 0.0f);
                input.transform = transform;
                input.useRadii = false;
                B3SimplexCache cache = default;
                B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
                pair.meshPoint = output.pointA;
                pair.hullPoint = output.pointB;
                pair.normal = output.normal;
                pair.distance = output.distance;

                if (output.distance < minDistance)
                {
                    minDistance = output.distance;
                    reference.closestMeshPoint = output.pointA;
                    reference.closestHullPoint = output.pointB;
                }
            }

            reference.distance = minDistance;
            return minDistance;
        }

        public static bool TriangleContains(OraclePair pair, Vector3 point)
        {
            Vector3 closest = ClosestPointOnTriangle(point, pair.vertices[0], pair.vertices[1], pair.vertices[2]);
            return b3DistanceSquared(closest, point) < ORACLE_CONTAIN_TOLERANCE * ORACLE_CONTAIN_TOLERANCE;
        }

        /// <summary>
        /// A closest pair is a contact of the union unless a closer triangle also contains its mesh point
        /// </summary>
        public static void ComputeOwnership(OracleReference reference)
        {
            // Ties along shared features differ only by GJK round off
            float tieTolerance = 0.02f * B3_LINEAR_SLOP;

            for (int i = 0; i < reference.pairCount; ++i)
            {
                OraclePair pair = reference.pairs[i];
                pair.owned = true;
                pair.dominatedBy = -1;
                for (int j = 0; j < reference.pairCount; ++j)
                {
                    OraclePair other = reference.pairs[j];
                    if (j == i || other.distance >= pair.distance - tieTolerance)
                    {
                        continue;
                    }

                    if (TriangleContains(other, pair.meshPoint))
                    {
                        pair.owned = false;
                        pair.dominatedBy = other.triangleIndex;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// On success the reference holds the closest pairs of the returned pose
        /// </summary>
        public static bool MakeOraclePose(OracleReference reference, B3MeshData mesh, OracleScene scene, int index, B3BoxHull box,
            ref B3Transform transform)
        {
            OracleRandom random = new OracleRandom { state = 0x9E3779B9u ^ (2654435761u * (uint)(index + 1)) ^ (40503u * (uint)scene) };
            for (int i = 0; i < 4; ++i)
            {
                RandomUnit(ref random);
            }

            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);
            int triangleIndex = (int)(RandomUnit(ref random) * mesh.triangleCount);
            triangleIndex = triangleIndex < mesh.triangleCount ? triangleIndex : mesh.triangleCount - 1;
            Vector3 a = vertices[triangles[triangleIndex].index1];
            Vector3 b = vertices[triangles[triangleIndex].index2];
            Vector3 c = vertices[triangles[triangleIndex].index3];
            Vector3 faceNormal = b3Normalize(b3Cross(b3Sub(b, a), b3Sub(c, a)));

            float u = RandomUnit(ref random);
            float v = RandomUnit(ref random);
            if (u + v > 1.0f)
            {
                u = 1.0f - u;
                v = 1.0f - v;
            }

            Vector3 target = b3Add(a, b3Add(b3MulSV(u, b3Sub(b, a)), b3MulSV(v, b3Sub(c, a))));

            float hx = RandomRange(ref random, 0.05f, 0.4f);
            float hy = RandomRange(ref random, 0.05f, 0.4f);
            float hz = RandomRange(ref random, 0.05f, 0.4f);
            box.CopyFrom(b3MakeBoxHull(hx, hy, hz));

            // Half the boxes rest nearly flat on the face, where parallel faces make ties
            B3Quat rotation = default;
            if (RandomUnit(ref random) < 0.5f)
            {
                Vector3 up = RandomTilt(ref random, faceNormal, 0.2f);
                B3Quat align = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisY, up);
                B3Quat yaw = b3MakeQuatFromAxisAngle(b3Vec3_axisY, RandomRange(ref random, -B3_PI, B3_PI));
                rotation = b3MulQuat(align, yaw);
            }
            else
            {
                Vector3 axis = RandomDirection(ref random);
                rotation = b3MakeQuatFromAxisAngle(axis, RandomRange(ref random, -B3_PI, B3_PI));
            }

            Vector3 approach = RandomTilt(ref random, faceNormal, 1.0f);

            // Put the hull support point against the target
            ReadOnlySpan<Vector3> hullPoints = b3GetHullPoints(box.@base);
            Vector3 localDirection = b3InvRotateVector(rotation, b3Neg(approach));
            Vector3 support = hullPoints[0];
            for (int i = 1; i < box.@base.vertexCount; ++i)
            {
                if (b3Dot(hullPoints[i], localDirection) > b3Dot(support, localDirection))
                {
                    support = hullPoints[i];
                }
            }

            float linearSlop = B3_LINEAR_SLOP;
            float gap = linearSlop * (0.2f + 3.4f * RandomUnit(ref random) * RandomUnit(ref random));
            B3Transform pose = new B3Transform { p = b3Sub(target, b3RotateVector(rotation, support)), q = rotation };
            pose.p = b3MulAdd(pose.p, gap, approach);

            for (int iteration = 0; iteration < 20; ++iteration)
            {
                transform = pose;

                float distance2 = ComputePairs(reference, mesh, box.@base, pose);
                if (reference.pairCount == 0)
                {
                    return false;
                }

                if (distance2 <= 0.0f)
                {
                    pose.p = b3MulAdd(pose.p, 2.0f * linearSlop, approach);
                    continue;
                }

                if (b3AbsFloat(distance2 - gap) < 0.05f * linearSlop)
                {
                    return true;
                }

                Vector3 direction = b3Normalize(b3Sub(reference.closestHullPoint, reference.closestMeshPoint));
                pose.p = b3MulAdd(pose.p, gap - distance2, direction);
            }

            transform = pose;
            float distance = ComputePairs(reference, mesh, box.@base, pose);
            return reference.pairCount > 0 && ORACLE_MIN_DISTANCE <= distance && distance <= B3_SPECULATIVE_DISTANCE;
        }

        /// <summary>
        /// Smallest squared sine between the normal and the face normal of a triangle that contains the mesh
        /// point and faces the normal. FLT_MAX if there is no such triangle.
        /// </summary>
        public static float FacingSineSquared(OracleReference reference, Vector3 meshPoint, Vector3 normal)
        {
            float best = float.MaxValue;
            for (int i = 0; i < reference.pairCount; ++i)
            {
                OraclePair pair = reference.pairs[i];
                if (b3Dot(pair.faceNormal, normal) <= 0.0f || TriangleContains(pair, meshPoint) == false)
                {
                    continue;
                }

                best = b3MinFloat(best, b3LengthSquared(b3Cross(pair.faceNormal, normal)));
            }

            return best;
        }

        /// <summary>
        /// The mesh point is the closest union point to a point a little way out along the normal
        /// </summary>
        public static bool IsProximalNormal(OracleReference reference, Vector3 meshPoint, Vector3 normal, float sinTolerance)
        {
            float probeDistance = 0.01f;
            Vector3 probe = b3MulAdd(meshPoint, probeDistance, normal);
            float bestDistanceSquared = float.MaxValue;
            Vector3 best = meshPoint;
            for (int i = 0; i < reference.pairCount; ++i)
            {
                OraclePair pair = reference.pairs[i];
                Vector3 closest = ClosestPointOnTriangle(probe, pair.vertices[0], pair.vertices[1], pair.vertices[2]);
                float distanceSquared = b3DistanceSquared(closest, probe);
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    best = closest;
                }
            }

            float offset = sinTolerance * probeDistance;
            return b3DistanceSquared(best, meshPoint) < offset * offset;
        }

        /// <summary>
        /// Collides the hull and judges every manifold against the reference
        /// </summary>
        public static void JudgeCollision(ref OracleResult result, OracleReference reference, B3MeshData mesh, B3HullData hull,
            B3Transform transform, bool handleGhosts)
        {
            result.pointCount = 0;
            result.ghostCount = 0;
            result.missed = false;

            B3FixedArray128<B3Manifold> manifolds = default;
            B3Mesh meshShape = new B3Mesh { data = mesh, scale = b3Vec3_one };
            int manifoldCount = b3CollideMeshAndHull(manifolds, ORACLE_MAX_MANIFOLDS, meshShape, hull, transform, true, handleGhosts);
            B3_ASSERT(manifoldCount < ORACLE_MAX_MANIFOLDS);

            // Clustering merges manifolds whose normals are within about 5 degrees
            float sinTolerance = 0.1f;
            float minSeparation = float.MaxValue;
            for (int i = 0; i < manifoldCount; ++i)
            {
                ref readonly B3Manifold manifold = ref manifolds[i];
                int firstPoint = result.pointCount;
                for (int j = 0; j < manifold.pointCount; ++j)
                {
                    B3_ASSERT(result.pointCount < ORACLE_MAX_POINTS);
                    if (result.pointCount == ORACLE_MAX_POINTS)
                    {
                        break;
                    }

                    ref readonly B3ManifoldPoint manifoldPoint = ref manifold.points[j];
                    ref OraclePoint point = ref result.points[result.pointCount];
                    point.point = manifoldPoint.anchorA;
                    point.meshPoint = manifoldPoint.anchorA;
                    point.normal = manifold.normal;
                    point.separation = manifoldPoint.separation + B3_MESH_REST_OFFSET;
                    point.triangleIndex = manifoldPoint.triangleIndex;
                    point.verdict = OracleVerdict.e_oracleGhost;
                    result.pointCount += 1;

                    minSeparation = b3MinFloat(minSeparation, point.separation);

                    OraclePair pair = null;
                    for (int k = 0; k < reference.pairCount; ++k)
                    {
                        if (reference.pairs[k].triangleIndex == point.triangleIndex)
                        {
                            pair = reference.pairs[k];
                            break;
                        }
                    }

                    // The reference bounds contain the collider bounds, so every collided triangle has a pair
                    B3_ASSERT(pair != null);
                    if (pair == null)
                    {
                        continue;
                    }

                    Vector3 meshPoint = ClosestPointOnTriangle(point.point, pair.vertices[0], pair.vertices[1], pair.vertices[2]);
                    point.meshPoint = meshPoint;

                    // A proximal normal also has to be in front of a face here, or an inverted face normal would pass
                    float sineSquared = FacingSineSquared(reference, meshPoint, point.normal);
                    if (sineSquared < sinTolerance * sinTolerance)
                    {
                        point.verdict = OracleVerdict.e_oracleFace;
                    }
                    else if (sineSquared < float.MaxValue && IsProximalNormal(reference, meshPoint, point.normal, sinTolerance))
                    {
                        point.verdict = OracleVerdict.e_oracleFeature;
                    }
                }

                float deepest = float.MaxValue;
                for (int j = firstPoint; j < result.pointCount; ++j)
                {
                    deepest = b3MinFloat(deepest, result.points[j].separation);
                }

                bool valid = false;
                for (int j = firstPoint; j < result.pointCount; ++j)
                {
                    ref readonly OraclePoint point = ref result.points[j];
                    if (point.separation <= deepest + B3_LINEAR_SLOP && point.verdict != OracleVerdict.e_oracleGhost)
                    {
                        valid = true;
                        break;
                    }
                }

                for (int j = firstPoint; j < result.pointCount && valid; ++j)
                {
                    ref OraclePoint point = ref result.points[j];
                    point.verdict = (OracleVerdict)(point.verdict == OracleVerdict.e_oracleGhost ? (uint)OracleVerdict.e_oracleShared : (uint)point.verdict);
                }

                if (valid == false && result.pointCount > firstPoint)
                {
                    result.ghostCount += 1;
                }
            }

            // The union closest pair has to be represented. SAT separation is a lower bound on distance.
            float linearSlop = B3_LINEAR_SLOP;
            float distance = reference.distance;
            if (distance < B3_SPECULATIVE_DISTANCE - linearSlop && minSeparation > distance + linearSlop)
            {
                result.missed = true;
            }
        }

        /// <summary>
        /// Deterministic random box and pose for the scene and index, separated from the mesh by
        /// [ORACLE_MIN_DISTANCE, B3_SPECULATIVE_DISTANCE], collided and judged with and without ghost handling.
        /// Returns false if no separated pose was found, in which case the reference and results mean nothing.
        /// </summary>
        public static bool EvaluateOraclePose(OraclePose pose, B3MeshData mesh, OracleScene scene, int index)
        {
            if (MakeOraclePose(pose.reference, mesh, scene, index, pose.box, ref pose.transform) == false)
            {
                return false;
            }

            B3_ASSERT(pose.reference.distance >= ORACLE_MIN_DISTANCE);
            ComputeOwnership(pose.reference);

            B3HullData hull = pose.box.@base;
            JudgeCollision(ref pose.raw, pose.reference, mesh, hull, pose.transform, false);
            JudgeCollision(ref pose.handled, pose.reference, mesh, hull, pose.transform, true);
            return true;
        }

        /// <summary>
        /// A miss counts against ghost handling only when the collider represents the closest pair without it
        /// </summary>
        public static bool IsOracleCullingMiss(OraclePose pose)
        {
            return pose.handled.missed && pose.raw.missed == false;
        }

        /// <summary>
        /// Poses [0, poseCount) of the scene
        /// </summary>
        public static OracleScan ScanGhostOracle(B3MeshData mesh, OracleScene scene, int poseCount)
        {
            OraclePose pose = new OraclePose();
            OracleScan scan = default;
            scan.firstGhost = -1;
            scan.firstMissed = -1;

            for (int i = 0; i < poseCount; ++i)
            {
                if (EvaluateOraclePose(pose, mesh, scene, i) == false)
                {
                    continue;
                }

                scan.validCount += 1;
                scan.rawGhostPoses += pose.raw.ghostCount > 0 ? 1 : 0;

                if (pose.handled.ghostCount > 0)
                {
                    scan.ghostPoses += 1;
                    scan.firstGhost = scan.firstGhost < 0 ? i : scan.firstGhost;
                }

                if (IsOracleCullingMiss(pose))
                {
                    scan.missedPoses += 1;
                    scan.firstMissed = scan.firstMissed < 0 ? i : scan.firstMissed;
                }
            }

            return scan;
        }
    }
}
