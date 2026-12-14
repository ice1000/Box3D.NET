// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3MeshContacts;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Types;
using static Box3D.NET.B3Worlds;
using static Box3D.NET.Shared.GhostCollisions;
using static Box3D.NET.Shared.GhostOracle;
using static Box3D.NET.Shared.Utils;
using static Box3D.NET.Test.BodyQueryTest;
using static Box3D.NET.Test.BroadPhaseTest;
using static Box3D.NET.Test.DynamicTreeTest;
using static Box3D.NET.Test.ShapeTest;

namespace Box3D.NET.Test
{
    public class MeshTest
    {
        public const int VALLEY_VERTEX_COUNT = 6;
        public const int VALLEY_TRIANGLE_COUNT = 4;

        public static void MakeValley(Span<Vector3> vertices, Span<int> indices)
        {
            Span<Vector3> v = [new Vector3(-1.0f, 1.0f, -1.0f), new Vector3(0.0f, 0.0f, -1.0f), new Vector3(1.0f, 1.0f, -1.0f), new Vector3(-1.0f, 1.0f, 1.0f), new Vector3(0.0f, 0.0f, 1.0f), new Vector3(1.0f, 1.0f, 1.0f)];

            Span<int> i = [0, 3, 1, 3, 4, 1, 1, 4, 2, 4, 5, 2];

            b3MemCpy<Vector3>(vertices, v, 6);
            b3MemCpy<int>(indices, i, 12);
        }

        public static void MakeFatVertices(Span<FatVertex> fat, ReadOnlySpan<Vector3> vertices, int count)
        {
            for (int i = 0; i < count; ++i)
            {
                // Poison the padding so a stride mistake bakes obvious garbage instead of near misses
                fat[i].weight = 1000.0f + i;
                fat[i].position = vertices[i];
                fat[i].uv[0] = -1000.0f;
                fat[i].uv[1] = -2000.0f;
            }
        }

        public static void ReverseWinding(Span<int> indices, int triangleCount)
        {
            for (int i = 0; i < triangleCount; ++i)
            {
                int temp = indices[3 * i + 1];
                indices[3 * i + 1] = indices[3 * i + 2];
                indices[3 * i + 2] = temp;
            }
        }

        /// <summary>
        /// The hash covers every byte of the mesh block, so this compares the tree, the vertices,
        /// the baked triangles and the edge flags in one shot.
        /// </summary>
        public static bool MeshesMatch(B3MeshData mesh1, B3MeshData mesh2)
        {
            return mesh1.byteCount == mesh2.byteCount && mesh1.hash == mesh2.hash;
        }

        public static bool VerticesMatch(B3MeshData mesh, ReadOnlySpan<Vector3> expected, int count)
        {
            if (mesh.vertexCount != count)
            {
                return false;
            }

            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);
            for (int i = 0; i < count; ++i)
            {
                if (b3DistanceSquared(vertices[i], expected[i]) > FLT_EPSILON)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The valley faces up, so every baked triangle should wind counter clockwise about +Y
        /// </summary>
        public static bool FacesUp(B3MeshData mesh)
        {
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);
            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh);

            for (int i = 0; i < mesh.triangleCount; ++i)
            {
                Vector3 v1 = vertices[triangles[i].index1];
                Vector3 v2 = vertices[triangles[i].index2];
                Vector3 v3 = vertices[triangles[i].index3];

                Vector3 normal = b3Cross(b3Sub(v2, v1), b3Sub(v3, v1));
                if (normal.Y <= 0.0f)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool HasConcaveEdge(B3MeshData mesh)
        {
            ReadOnlySpan<byte> flags = b3GetMeshFlags(mesh);

            for (int i = 0; i < mesh.triangleCount; ++i)
            {
                if ((flags[i] & (int)B3MeshEdgeFlags.b3_allConcaveEdges) != 0)
                {
                    return true;
                }
            }

            return false;
        }

        public static B3MeshDef MakeValleyDef(Vector3[] vertices, int[] indices)
        {
            B3MeshDef def = default;
            def.vertices = vertices;
            def.stride = (ulong)Unsafe.SizeOf<Vector3>();
            def.indices = indices;
            def.vertexCount = VALLEY_VERTEX_COUNT;
            def.triangleCount = VALLEY_TRIANGLE_COUNT;
            def.identifyEdges = true;
            return def;
        }

        /// <summary>
        /// Dense input is the reference the other cases are measured against
        /// </summary>
        [Test]
        public static void MeshDenseStride()
        {
            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);

            B3MeshDef def = MakeValleyDef(vertices, indices);
            B3MeshData mesh = b3CreateMesh(def, default, 0);
            Assert.That(mesh != null);

            Assert.That(mesh.vertexCount == VALLEY_VERTEX_COUNT);
            Assert.That(mesh.triangleCount == VALLEY_TRIANGLE_COUNT);
            Assert.That(mesh.degenerateCount == 0);
            Assert.That(VerticesMatch(mesh, vertices, VALLEY_VERTEX_COUNT));
            Assert.That(FacesUp(mesh));
            Assert.That(HasConcaveEdge(mesh));

            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// Interleaved input must bake to exactly the same mesh as dense input
        /// </summary>
        [Test]
        public static void MeshFatStride()
        {
            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);

            B3MeshDef denseDef = MakeValleyDef(vertices, indices);
            B3MeshData denseMesh = b3CreateMesh(denseDef, default, 0);
            Assert.That(denseMesh != null);

            B3FixedArray6<FatVertex> fat = default;
            MakeFatVertices(fat, vertices, VALLEY_VERTEX_COUNT);

            B3MeshDef fatDef = MakeValleyDef(FatPositions(fat), indices);
            fatDef.stride = (ulong)Unsafe.SizeOf<FatVertex>();
            B3MeshData fatMesh = b3CreateMesh(fatDef, default, 0);
            Assert.That(fatMesh != null);

            Assert.That(VerticesMatch(fatMesh, vertices, VALLEY_VERTEX_COUNT));
            Assert.That(FacesUp(fatMesh));
            Assert.That(MeshesMatch(denseMesh, fatMesh));

            b3DestroyMesh(fatMesh);
            b3DestroyMesh(denseMesh);
        }

        /// <summary>
        /// Welding reads the source vertices through the stride as well
        /// </summary>
        [Test]
        public static void MeshStrideWeld()
        {
            B3FixedArray6<Vector3> vertices = default;
            B3FixedArray12<int> indices = default;
            MakeValley(vertices, indices);

            // Split the crease so each quad owns a copy of the shared edge
            B3FixedArray8<Vector3> splitVertices = default;
            b3MemCpy<Vector3>(splitVertices, vertices, 6);
            splitVertices[6] = vertices[1];
            splitVertices[7] = vertices[4];

            // Point the right quad at the copies
            int[] splitIndices = new int[12];
            b3MemCpy<int>(splitIndices, indices, 12);
            splitIndices[6] = 6;
            splitIndices[7] = 7;
            splitIndices[9] = 7;

            B3FixedArray8<FatVertex> fat = default;
            MakeFatVertices(fat, splitVertices, 8);

            B3MeshDef def = MakeValleyDef(FatPositions(fat), splitIndices);
            def.stride = (ulong)Unsafe.SizeOf<FatVertex>();
            def.vertexCount = 8;
            def.weldVertices = true;
            def.weldTolerance = 0.01f;

            B3MeshData mesh = b3CreateMesh(def, default, 0);
            Assert.That(mesh != null);

            Assert.That(mesh.vertexCount == VALLEY_VERTEX_COUNT);
            Assert.That(mesh.triangleCount == VALLEY_TRIANGLE_COUNT);
            Assert.That(VerticesMatch(mesh, vertices, VALLEY_VERTEX_COUNT));
            Assert.That(FacesUp(mesh));
            Assert.That(HasConcaveEdge(mesh));

            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// Clockwise input plus the flag must bake to the same mesh as counter clockwise input
        /// </summary>
        [Test]
        public static void MeshClockWise()
        {
            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);

            B3MeshDef ccwDef = MakeValleyDef(vertices, indices);
            B3MeshData ccwMesh = b3CreateMesh(ccwDef, default, 0);
            Assert.That(ccwMesh != null);

            int[] reversed = new int[12];
            b3MemCpy<int>(reversed, indices, 12);
            ReverseWinding(reversed, VALLEY_TRIANGLE_COUNT);

            B3MeshDef cwDef = MakeValleyDef(vertices, reversed);
            cwDef.clockWiseWinding = true;
            B3MeshData cwMesh = b3CreateMesh(cwDef, default, 0);
            Assert.That(cwMesh != null);

            Assert.That(FacesUp(cwMesh));
            Assert.That(HasConcaveEdge(cwMesh));
            Assert.That(MeshesMatch(ccwMesh, cwMesh));

            b3DestroyMesh(cwMesh);
            b3DestroyMesh(ccwMesh);
        }

        /// <summary>
        /// Without the flag the same clockwise input must bake inside out
        /// </summary>
        [Test]
        public static void MeshClockWiseIgnored()
        {
            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);
            ReverseWinding(indices, VALLEY_TRIANGLE_COUNT);

            B3MeshDef def = MakeValleyDef(vertices, indices);
            B3MeshData mesh = b3CreateMesh(def, default, 0);
            Assert.That(mesh != null);

            Assert.That(FacesUp(mesh) == false);

            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// Winding, stride and welding have to compose
        /// </summary>
        [Test]
        public static void MeshClockWiseStrideWeld()
        {
            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);

            B3MeshDef ccwDef = MakeValleyDef(vertices, indices);
            ccwDef.weldVertices = true;
            ccwDef.weldTolerance = 0.01f;
            B3MeshData ccwMesh = b3CreateMesh(ccwDef, default, 0);
            Assert.That(ccwMesh != null);

            int[] reversed = new int[12];
            b3MemCpy<int>(reversed, indices, 12);
            ReverseWinding(reversed, VALLEY_TRIANGLE_COUNT);

            B3FixedArray6<FatVertex> fat = default;
            MakeFatVertices(fat, vertices, VALLEY_VERTEX_COUNT);

            B3MeshDef cwDef = MakeValleyDef(FatPositions(fat), reversed);
            cwDef.stride = (ulong)Unsafe.SizeOf<FatVertex>();
            cwDef.clockWiseWinding = true;
            cwDef.weldVertices = true;
            cwDef.weldTolerance = 0.01f;
            B3MeshData cwMesh = b3CreateMesh(cwDef, default, 0);
            Assert.That(cwMesh != null);

            Assert.That(FacesUp(cwMesh));
            Assert.That(MeshesMatch(ccwMesh, cwMesh));

            b3DestroyMesh(cwMesh);
            b3DestroyMesh(ccwMesh);
        }

        /// <summary>
        /// The built in creators fill their own def, so a missed stride shows up here
        /// </summary>
        [Test]
        public static void MeshCreators()
        {
            Vector3 center = new Vector3(1.0f, 2.0f, 3.0f);
            Vector3 extent = new Vector3(0.5f, 1.0f, 1.5f);

            Span<B3MeshData> meshes = [b3CreateGridMesh(4, 4, 1.0f, 2, true), b3CreateWaveMesh(4, 4, 1.0f, 0.5f, 1.0f, 1.0f), b3CreateTorusMesh(8, 6, 2.0f, 0.5f), b3CreateBoxMesh(center, extent, true), b3CreateHollowBoxMesh(center, extent), b3CreatePlatformMesh(center, 2.0f, 1.0f, 2.0f)];

            for (int i = 0; i < (int)((ulong)IntPtr.Size / (ulong)IntPtr.Size); ++i)
            {
                Assert.That(meshes[i] != null);
                Assert.That(meshes[i].vertexCount >= 3);
                Assert.That(meshes[i].triangleCount >= 1);
                Assert.That(b3IsSaneAABB(meshes[i].bounds));

                b3DestroyMesh(meshes[i]);
            }
        }

        /// <summary>
        /// Brute force search for the triangle across edge a-b, walked b to a with consistent winding
        /// </summary>
        public static int FindNeighbor(in B3Mesh mesh, int triangleIndex, int a, int b, ref int edgeIndex)
        {
            for (int i = 0; i < mesh.data.triangleCount; ++i)
            {
                if (i == triangleIndex)
                {
                    continue;
                }

                B3Triangle triangle = b3GetMeshTriangle(mesh, i);
                Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];
                for (int j = 0; j < 3; ++j)
                {
                    if (indices[j] == b && indices[(j + 1) % 3] == a)
                    {
                        edgeIndex = j;
                        return i;
                    }
                }
            }

            return B3_NULL_INDEX;
        }

        /// <summary>
        /// Both sides of an edge store the same angle
        /// </summary>
        public static bool EdgeAnglesAreSymmetric(B3MeshData data, ref int boundaryCount)
        {
            B3Mesh mesh = new B3Mesh { data = data, scale = b3Vec3_one };
            ReadOnlySpan<sbyte> edgeAngles = b3GetMeshEdgeAngles(data);
            boundaryCount = 0;

            for (int i = 0; i < data.triangleCount; ++i)
            {
                B3Triangle triangle = b3GetMeshTriangle(mesh, i);
                Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];

                for (int k = 0; k < 3; ++k)
                {
                    sbyte angle = edgeAngles[3 * i + k];
                    if (angle == B3_BOUNDARY_EDGE_ANGLE)
                    {
                        boundaryCount += 1;
                        continue;
                    }

                    int edgeIndex = -1;
                    int neighbor = FindNeighbor(mesh, i, indices[k], indices[(k + 1) % 3], ref edgeIndex);
                    if (neighbor == B3_NULL_INDEX || edgeAngles[3 * neighbor + edgeIndex] != angle)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// The rebuilt neighbor normal must match the real one under any scale. A non-uniform scale
        /// stretches the quantization error by up to the ratio of its largest and smallest components.
        /// </summary>
        public static bool NeighborNormalsMatch(B3MeshData data, Vector3 scale)
        {
            B3Mesh mesh = new B3Mesh { data = data, scale = scale };

            Vector3 s = b3Abs(scale);
            float spread = b3MaxFloat(s.X, b3MaxFloat(s.Y, s.Z)) / b3MinFloat(s.X, b3MinFloat(s.Y, s.Z));
            float tolerance = 0.8f * spread * B3_PI / 180.0f;
            float cosTolerance = MathF.Cos(tolerance);

            for (int i = 0; i < data.triangleCount; ++i)
            {
                B3Triangle triangle = b3GetMeshTriangle(mesh, i);
                Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];

                for (int k = 0; k < 3; ++k)
                {
                    int edgeIndex = -1;
                    int neighbor = FindNeighbor(mesh, i, indices[k], indices[(k + 1) % 3], ref edgeIndex);

                    Vector3 rebuilt = default;
                    bool found = b3GetMeshNeighborNormal(mesh, i, k, ref rebuilt);
                    if (found != (neighbor != B3_NULL_INDEX))
                    {
                        return false;
                    }

                    if (found == false)
                    {
                        continue;
                    }

                    B3Triangle other = b3GetMeshTriangle(mesh, neighbor);
                    Vector3 e1 = b3Sub(other.vertices[1], other.vertices[0]);
                    Vector3 e2 = b3Sub(other.vertices[2], other.vertices[0]);
                    Vector3 actual = b3Normalize(b3Cross(e1, e2));
                    if (b3Dot(rebuilt, actual) < cosTolerance)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Positive angles are convex, negative are concave. A right angle sits on a rounding boundary.
        /// </summary>
        public static bool HasRightAngle(B3MeshData data, int sign)
        {
            ReadOnlySpan<sbyte> edgeAngles = b3GetMeshEdgeAngles(data);
            for (int i = 0; i < 3 * data.triangleCount; ++i)
            {
                int angle = sign * edgeAngles[i];
                if (angle == 63 || angle == 64)
                {
                    return true;
                }
            }

            return false;
        }

        [Test]
        public static void MeshEdgeAngles()
        {
            {
                B3MeshData grid = b3CreateGridMesh(4, 4, 1.0f, 0, true);
                Assert.That(b3GetMeshEdgeAngles(grid) != null);

                int boundaryCount2 = 0;
                Assert.That(EdgeAnglesAreSymmetric(grid, ref boundaryCount2));
                Assert.That(boundaryCount2 == 16);

                ReadOnlySpan<sbyte> edgeAngles = b3GetMeshEdgeAngles(grid);
                for (int i = 0; i < 3 * grid.triangleCount; ++i)
                {
                    Assert.That(edgeAngles[i] == 0 || edgeAngles[i] == B3_BOUNDARY_EDGE_ANGLE);
                }

                b3DestroyMesh(grid);
            }

            {
                B3MeshData grid = b3CreateGridMesh(4, 4, 1.0f, 0, false);
                Assert.That(b3GetMeshEdgeAngles(grid) == null);
                b3DestroyMesh(grid);
            }

            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);
            B3MeshDef def = MakeValleyDef(vertices, indices);

            Span<B3MeshData> meshes = [b3CreateMesh(def, default, 0), b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 2.0f, 3.0f), true), b3CreateWaveMesh(8, 8, 1.0f, 0.5f, 0.2f, 0.15f), b3CreateTorusMesh(8, 6, 2.0f, 0.5f)];

            B3MeshData valley = meshes[0];
            B3MeshData box = meshes[1];
            Assert.That(HasRightAngle(valley, -1));
            Assert.That(HasRightAngle(box, 1));

            int boundaryCount = 0;
            Assert.That(EdgeAnglesAreSymmetric(box, ref boundaryCount));
            Assert.That(boundaryCount == 0);

            Span<Vector3> scales = [new Vector3(1.0f, 1.0f, 1.0f), new Vector3(3.0f, 3.0f, 3.0f), new Vector3(-1.0f, 1.0f, 1.0f), new Vector3(2.0f, 0.5f, 1.5f), new Vector3(0.5f, -2.0f, 1.0f), new Vector3(-1.0f, -1.0f, -1.0f)];

            for (int i = 0; i < (int)((ulong)IntPtr.Size / (ulong)IntPtr.Size); ++i)
            {
                Assert.That(meshes[i] != null);
                Assert.That(EdgeAnglesAreSymmetric(meshes[i], ref boundaryCount));

                for (int j = 0; j < (int)((ulong)(6 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++j)
                {
                    Assert.That(NeighborNormalsMatch(meshes[i], scales[j]));
                }

                b3DestroyMesh(meshes[i]);
            }

            {
                // Three triangles on edge 0-1 are non-manifold. The last two share edge 5-6 walked the
                // same way, which is inconsistent winding. Neither gets an angle.
                Vector3[] finVertices = [Vector3.Zero, new Vector3(1.0f, 0.0f, 0.0f), new Vector3(0.0f, 0.0f, 1.0f), new Vector3(0.0f, 0.0f, -1.0f), new Vector3(0.0f, 1.0f, 0.0f), new Vector3(5.0f, 0.0f, 0.0f), new Vector3(5.0f, 0.0f, 1.0f), new Vector3(5.0f, 1.0f, 0.0f)];

                int[] finIndices = [0, 1, 2, 1, 0, 3, 0, 1, 4, 5, 6, 7, 5, 6, 2];

                B3MeshDef finDef = default;
                finDef.vertices = finVertices;
                finDef.vertexCount = (int)((ulong)(8 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>());
                finDef.indices = finIndices;
                finDef.triangleCount = (int)((ulong)(15 * sizeof(int)) / (ulong)sizeof(int)) / 3;
                finDef.identifyEdges = true;
                B3MeshData fin = b3CreateMesh(finDef, default, 0);
                Assert.That(fin != null);

                Assert.That(EdgeAnglesAreSymmetric(fin, ref boundaryCount));
                Assert.That(boundaryCount == 15);
                b3DestroyMesh(fin);
            }
        }

        /// <summary>
        /// A wide box sliding over a fine grid sits on hundreds of flat internal edges. With no friction
        /// any manifold off the face normal is a ghost that slows or lifts the box.
        /// </summary>
        public static int WideHullSlide(Vector3 meshScale)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3MeshData mesh = b3CreateGridMesh(120, 40, 0.25f, 0, true);
            Assert.That(mesh != null);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateMeshShape(groundId, shapeDef, mesh, meshScale);

            float speed = 4.0f;
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(-10.0f, 0.5f, 0.0f);
            bodyDef.linearVelocity = new Vector3(speed, 0.0f, 0.0f);
            B3BodyId boxId = b3CreateBody(worldId, bodyDef);

            B3BoxHull box = b3MakeBoxHull(1.25f, 0.5f, 1.25f);
            shapeDef.baseMaterial.friction = 0.0f;
            b3CreateHullShape(boxId, shapeDef, box.@base);

            int ghostCount = 0;
            for (int step = 0; step < 120; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3FixedArray4<B3ContactData> contacts = default;
                int contactCount = b3Body_GetContactData(boxId, contacts, (int)((ulong)(4 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
                for (int i = 0; i < contactCount; ++i)
                {
                    for (int j = 0; j < contacts[i].manifoldCount; ++j)
                    {
                        if (b3AbsFloat(contacts[i].manifolds[j].normal.Y) < 0.99f)
                        {
                            ghostCount += 1;
                        }
                    }
                }
            }

            Vector3 velocity = b3Body_GetLinearVelocity(boxId);

            Assert.That(ghostCount == 0);
            Assert.That(velocity.X > 0.99f * speed);
            Assert.That(b3AbsFloat(velocity.Y) < 0.01f);

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
            return 0;
        }

        /// <summary>
        /// The box overlaps more than a thousand grid triangles. All of them must reach the narrow
        /// phase, so the reduced manifold reaches all four sides of the footprint.
        /// </summary>
        [Test]
        public static void MeshManyTriangles()
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3MeshData mesh = b3CreateGridMesh(40, 40, 0.25f, 0, true);
            Assert.That(mesh != null);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateMeshShape(groundId, shapeDef, mesh, b3Vec3_one);

            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, 0.5f, 0.0f);
            B3BodyId boxId = b3CreateBody(worldId, bodyDef);

            B3BoxHull box = b3MakeBoxHull(3.0f, 0.5f, 3.0f);
            B3ShapeId boxShapeId = b3CreateHullShape(boxId, shapeDef, box.@base);

            for (int step = 0; step < 30; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
            }

            B3Pos position = b3Body_GetPosition(boxId);
            B3Quat rotation = b3Body_GetRotation(boxId);

            Assert.That(b3AbsFloat(position.Y - 0.5f) < 0.02f);
            Assert.That(b3AbsFloat(rotation.v.X) < 0.001f);
            Assert.That(b3AbsFloat(rotation.v.Z) < 0.001f);

            Vector3 lower = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 upper = new Vector3(-float.MaxValue, -float.MaxValue, -float.MaxValue);

            B3FixedArray4<B3ContactData> contacts = default;
            int contactCount = b3Body_GetContactData(boxId, contacts, (int)((ulong)(4 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
            for (int i = 0; i < contactCount; ++i)
            {
                bool boxIsA = (contacts[i].shapeIdA.index1 == boxShapeId.index1 && contacts[i].shapeIdA.world0 == boxShapeId.world0 && contacts[i].shapeIdA.generation == boxShapeId.generation);
                for (int j = 0; j < contacts[i].manifoldCount; ++j)
                {
                    ref readonly B3Manifold manifold = ref contacts[i].manifolds[j];
                    for (int k = 0; k < manifold.pointCount; ++k)
                    {
                        Vector3 anchor = boxIsA ? manifold.points[k].anchorA : manifold.points[k].anchorB;
                        lower = b3Min(lower, anchor);
                        upper = b3Max(upper, anchor);
                    }
                }
            }

            Assert.That(lower.X < -2.5f && upper.X > 2.5f);
            Assert.That(lower.Z < -2.5f && upper.Z > 2.5f);

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// The grid is symmetric in x, so the mirror only changes the winding
        /// </summary>
        [Test]
        public static void MeshWideHullSlide()
        {
            Assert.That(WideHullSlide(b3Vec3_one) == 0);
            Assert.That(WideHullSlide(new Vector3(-1.0f, 1.0f, 1.0f)) == 0);
        }

        public static bool HasVertex(B3MeshData mesh, int triangleIndex, Vector3 point)
        {
            ref readonly B3MeshTriangle triangle = ref b3GetMeshTriangles(mesh)[triangleIndex];
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh);
            Span<int> indices = [triangle.index1, triangle.index2, triangle.index3];
            for (int i = 0; i < 3; ++i)
            {
                if (b3DistanceSquared(vertices[indices[i]], point) < 1.0e-8f)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// A box face rests on a ridge that runs into a rising wall, so the ridge end is a saddle vertex. The
        /// ridge sags slightly away from the saddle, leaving the saddle the deepest point by less than linear
        /// slop. The ridge edge admits the up normal and the saddle cone does not, so the deepest points have
        /// to be taken as the edge they span, not as the single deepest vertex, or the contact snaps to a slope.
        /// </summary>
        [Test]
        public static void MeshHullOnSaddleRidge()
        {
            Vector3 ridgeStart = new Vector3(-2.0f, -0.004f, 0.0f);
            Vector3 saddle = Vector3.Zero;

            Vector3[] vertices = [new Vector3(-2.0f, -0.7f, -1.0f), ridgeStart, new Vector3(-2.0f, -0.7f, 1.0f), new Vector3(0.0f, -0.7f, -1.0f), saddle, new Vector3(0.0f, -0.7f, 1.0f), new Vector3(1.0f, -0.4f, -1.0f), new Vector3(1.0f, 0.3f, 0.0f), new Vector3(1.0f, -0.4f, 1.0f)];

            int[] indices = [0, 1, 3, 3, 1, 4, 1, 2, 4, 4, 2, 5, 3, 4, 6, 6, 4, 7, 4, 5, 7, 7, 5, 8];

            B3MeshDef def = default;
            def.vertices = vertices;
            def.vertexCount = (int)((ulong)(9 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>());
            def.indices = indices;
            def.triangleCount = (int)((ulong)(24 * sizeof(int)) / (ulong)sizeof(int)) / 3;
            def.identifyEdges = true;
            B3MeshData meshData = b3CreateMesh(def, default, 0);
            Assert.That(meshData != null);

            // The footprint covers the saddle and a stretch of the ridge, slightly overlapping
            float hy = 0.1f;
            B3BoxHull box = b3MakeBoxHull(0.46f, hy, 0.5f);
            B3Transform transform = new B3Transform { p = new Vector3(-0.44f, hy - 0.004f, 0.0f), q = b3Quat_identity };

            B3Mesh mesh = new B3Mesh { data = meshData, scale = b3Vec3_one };
            B3FixedArray16<B3Manifold> manifolds = default;
            int manifoldCount = b3CollideMeshAndHull(manifolds, (int)((ulong)(16 * Unsafe.SizeOf<B3Manifold>()) / (ulong)Unsafe.SizeOf<B3Manifold>()), mesh, box.@base, transform, true, true);

            int ridgePointCount = 0;
            for (int i = 0; i < manifoldCount; ++i)
            {
                ref readonly B3Manifold manifold = ref manifolds[i];
                for (int j = 0; j < manifold.pointCount; ++j)
                {
                    int triangleIndex = manifold.points[j].triangleIndex;
                    if (HasVertex(meshData, triangleIndex, ridgeStart) && HasVertex(meshData, triangleIndex, saddle))
                    {
                        ridgePointCount += 1;
                        Assert.That(manifold.normal.Y > 0.999f);
                    }
                }
            }

            Assert.That(ridgePointCount > 0);

            b3DestroyMesh(meshData);
        }

        /// <summary>
        /// A sphere balanced on a convex ridge is held up by edge contacts alone. Their normals lie between
        /// the two face normals, so neighbor validation must keep them.
        /// </summary>
        [Test]
        public static void MeshSphereOnRidge()
        {
            Vector3[] vertices = [new Vector3(-2.0f, -0.7f, -1.0f), new Vector3(0.0f, 0.0f, -1.0f), new Vector3(2.0f, -0.7f, -1.0f), new Vector3(-2.0f, -0.7f, 1.0f), new Vector3(0.0f, 0.0f, 1.0f), new Vector3(2.0f, -0.7f, 1.0f)];

            int[] indices = [0, 3, 1, 3, 4, 1, 1, 4, 2, 4, 5, 2];

            B3MeshDef def = default;
            def.vertices = vertices;
            def.vertexCount = (int)((ulong)(6 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>());
            def.indices = indices;
            def.triangleCount = (int)((ulong)(12 * sizeof(int)) / (ulong)sizeof(int)) / 3;
            def.identifyEdges = true;
            B3MeshData mesh = b3CreateMesh(def, default, 0);
            Assert.That(mesh != null);

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateMeshShape(groundId, shapeDef, mesh, b3Vec3_one);

            float radius = 0.25f;
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(0.0f, radius, 0.0f);
            B3BodyId sphereId = b3CreateBody(worldId, bodyDef);
            B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = radius };
            b3CreateSphereShape(sphereId, shapeDef, new Span<B3Sphere>(ref sphere));

            for (int step = 0; step < 30; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3FixedArray4<B3ContactData> contacts = default;
                int contactCount = b3Body_GetContactData(sphereId, contacts, (int)((ulong)(4 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
                Assert.That(contactCount == 1);
                Assert.That(contacts[0].manifoldCount >= 1);

                for (int j = 0; j < contacts[0].manifoldCount; ++j)
                {
                    Assert.That(b3AbsFloat(contacts[0].manifolds[j].normal.Y) > 0.99f);
                }
            }

            B3Pos position = b3Body_GetPosition(sphereId);
            Assert.That(position.Y > 0.9f * radius);

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// The normal points from the mesh to the body. Any normal in the span of the face normals under
        /// the body is real, anything else is a ghost.
        /// </summary>
        public static bool IsProfileGhost(ReadOnlySpan<Vector2> profile, int count, Vector3 normal, float xMin, float xMax)
        {
            float tolerance = 5.0f * B3_PI / 180.0f;
            if (b3AbsFloat(normal.Z) > MathF.Sin(tolerance))
            {
                return true;
            }

            float lower = B3_PI;
            float upper = -B3_PI;
            for (int k = 0; k + 1 < count; ++k)
            {
                if (profile[k + 1].X < xMin || xMax < profile[k].X)
                {
                    continue;
                }

                Vector2 a = profile[k];
                Vector2 b = profile[k + 1];
                float angle2 = MathF.Atan2(b.X - a.X, a.Y - b.Y);
                lower = b3MinFloat(lower, angle2);
                upper = b3MaxFloat(upper, angle2);
            }

            float angle = MathF.Atan2(normal.Y, normal.X);
            return angle < lower - tolerance || upper + tolerance < angle;
        }

        /// <summary>
        /// A capsule lying across the slide direction crosses a 5.7 degree crest at speed, like the crest
        /// scene in the ghost collision sample. The edges are flat, convex and concave, and a capsule edge
        /// contact on the wrong side of a fold kicks the capsule.
        /// </summary>
        public static int CapsuleOverCrest(bool mirror)
        {
            Span<Vector2> profile = [new Vector2(-20.0f, 0.0f), new Vector2(-10.0f, 0.0f), new Vector2(0.0f, 1.0f), new Vector2(10.0f, 0.0f), new Vector2(20.0f, 0.0f)];
            int profileCount = (int)((ulong)(5 * Unsafe.SizeOf<Vector2>()) / (ulong)Unsafe.SizeOf<Vector2>());

            // Quarter meter cells with alternating diagonals, like cooked level geometry
            float cellSize = 0.25f;
            B3FixedArray256<Vector2> points = default;
            int pointCount = 0;
            points[pointCount++] = profile[0];
            for (int k = 0; k + 1 < profileCount; ++k)
            {
                Vector2 a = profile[k];
                Vector2 b = profile[k + 1];
                float length = MathF.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                int n = (int)MathF.Ceiling(length / cellSize - 0.01f);
                for (int s = 1; s <= n; ++s)
                {
                    Assert.That(pointCount < (int)((ulong)(256 * Unsafe.SizeOf<Vector2>()) / (ulong)Unsafe.SizeOf<Vector2>()));
                    float t = (float)s / n;
                    points[pointCount++] = new Vector2(a.X + t * (b.X - a.X), a.Y + t * (b.Y - a.Y));
                }
            }

            // Mirror the data and flip it back with the mesh scale, so the world geometry is the same
            float halfWidth = 3.0f;
            int zCount = 24;
            int stride = zCount + 1;
            float sign = mirror ? -1.0f : 1.0f;

            int vertexCount = pointCount * stride;
            Vector3[] vertices = b3Alloc<Vector3>(vertexCount);
            for (int i = 0; i < pointCount; ++i)
            {
                for (int j = 0; j <= zCount; ++j)
                {
                    float z = -halfWidth + 2.0f * halfWidth * j / zCount;
                    vertices[i * stride + j] = new Vector3(sign * points[i].X, points[i].Y, z);
                }
            }

            int triangleCount = 2 * (pointCount - 1) * zCount;
            int[] indices = b3Alloc<int>(3 * triangleCount);
            int indexCount = 0;
            for (int i = 0; i + 1 < pointCount; ++i)
            {
                for (int j = 0; j < zCount; ++j)
                {
                    int a = i * stride + j;
                    int b = a + 1;
                    int c = a + stride + 1;
                    int d = a + stride;

                    Span<int> corners = [a, b, c, c, d, a];
                    if (((i + j) & 1) != 0)
                    {
                        Span<int> alternate = [a, b, d, b, c, d];
                        b3MemCpy<int>(corners, alternate, 6);
                    }

                    for (int k = 0; k < 6; k += 3)
                    {
                        indices[indexCount++] = corners[k];
                        indices[indexCount++] = mirror ? corners[k + 2] : corners[k + 1];
                        indices[indexCount++] = mirror ? corners[k + 1] : corners[k + 2];
                    }
                }
            }

            B3MeshDef def = default;
            def.vertices = vertices;
            def.vertexCount = vertexCount;
            def.indices = indices;
            def.triangleCount = triangleCount;
            def.identifyEdges = true;
            B3MeshData mesh = b3CreateMesh(def, default, 0);
            b3Free(vertices);
            b3Free(indices);
            Assert.That(mesh != null);

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            Vector3 scale = mirror ? new Vector3(-1.0f, 1.0f, 1.0f) : b3Vec3_one;
            b3CreateMeshShape(groundId, shapeDef, mesh, scale);

            float radius = 0.2f;
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = new Vector3(-16.0f, radius + 0.01f, 0.0f);
            bodyDef.linearVelocity = new Vector3(6.0f, 0.0f, 0.0f);
            bodyDef.enableSleep = false;
            B3BodyId capsuleId = b3CreateBody(worldId, bodyDef);

            B3Capsule capsule = new B3Capsule
            {
                center1 = new Vector3(0.0f, 0.0f, -0.4f),
                center2 = new Vector3(0.0f, 0.0f, 0.4f),
                radius = radius,
            };
            shapeDef.baseMaterial.friction = 0.0f;
            B3ShapeId capsuleShapeId = b3CreateCapsuleShape(capsuleId, shapeDef, new Span<B3Capsule>(ref capsule));

            int ghostCount = 0;
            for (int step = 0; step < 600 && b3Body_GetPosition(capsuleId).X < 15.0f; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3AABB bounds = b3Shape_GetAABB(capsuleShapeId);
                float xMin = bounds.lowerBound.X - 0.1f;
                float xMax = bounds.upperBound.X + 0.1f;

                B3FixedArray4<B3ContactData> contacts = default;
                int contactCount = b3Body_GetContactData(capsuleId, contacts, (int)((ulong)(4 * Unsafe.SizeOf<B3ContactData>()) / (ulong)Unsafe.SizeOf<B3ContactData>()));
                for (int i = 0; i < contactCount; ++i)
                {
                    bool capsuleIsA = (contacts[i].shapeIdA.index1 == capsuleShapeId.index1 && contacts[i].shapeIdA.world0 == capsuleShapeId.world0 && contacts[i].shapeIdA.generation == capsuleShapeId.generation);
                    for (int j = 0; j < contacts[i].manifoldCount; ++j)
                    {
                        ref readonly B3Manifold manifold = ref contacts[i].manifolds[j];

                        // Speculative points that never pushed are harmless
                        float impulse = 0.0f;
                        for (int k = 0; k < manifold.pointCount; ++k)
                        {
                            impulse += manifold.points[k].totalNormalImpulse;
                        }

                        Vector3 normal = capsuleIsA ? b3Neg(manifold.normal) : manifold.normal;
                        if (impulse > 0.0f && IsProfileGhost(profile, profileCount, normal, xMin, xMax))
                        {
                            ghostCount += 1;
                        }
                    }
                }
            }

            Assert.That(ghostCount == 0);
            Assert.That(b3Body_GetPosition(capsuleId).X >= 15.0f);

            b3DestroyWorld(worldId);
            b3DestroyMesh(mesh);
            return 0;
        }

        [Test]
        public static void MeshCapsuleOverCrest()
        {
            Assert.That(CapsuleOverCrest(false) == 0);
            Assert.That(CapsuleOverCrest(true) == 0);
        }

        /// <summary>
        /// Fires a sphere or the end of a capsule at the apex along the given direction, without gravity,
        /// and returns the deepest separation from the apex.
        /// </summary>
        public static float ApexImpact(B3MeshData mesh, Vector3 direction, bool useCapsule)
        {
            B3WorldDef worldDef = b3DefaultWorldDef();
            worldDef.gravity = b3Vec3_zero;
            B3WorldId worldId = b3CreateWorld(worldDef);

            B3BodyDef bodyDef = b3DefaultBodyDef();
            B3BodyId groundId = b3CreateBody(worldId, bodyDef);
            B3ShapeDef shapeDef = b3DefaultShapeDef();
            b3CreateMeshShape(groundId, shapeDef, mesh, b3Vec3_one);

            float radius = 0.25f;
            bodyDef.type = B3BodyType.b3_dynamicBody;
            bodyDef.position = b3ToPos(b3MulSV(radius + 0.1f, direction));
            bodyDef.linearVelocity = b3MulSV(-2.0f, direction);
            B3BodyId bodyId = b3CreateBody(worldId, bodyDef);

            // The capsule points away from the apex, so its lower end is the closest point
            Vector3 tip = b3MulSV(0.5f, direction);
            if (useCapsule)
            {
                B3Capsule capsule = new B3Capsule { center1 = b3Vec3_zero, center2 = tip, radius = radius };
                b3CreateCapsuleShape(bodyId, shapeDef, new Span<B3Capsule>(ref capsule));
            }
            else
            {
                B3Sphere sphere = new B3Sphere { center = b3Vec3_zero, radius = radius };
                b3CreateSphereShape(bodyId, shapeDef, new Span<B3Sphere>(ref sphere));
            }

            float minSeparation = float.MaxValue;
            for (int step = 0; step < 60; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);

                B3Pos p1 = b3Body_GetWorldPoint(bodyId, b3Vec3_zero);
                B3Pos p2 = b3Body_GetWorldPoint(bodyId, useCapsule ? tip : b3Vec3_zero);
                Vector3 a = b3ToVec3(p1);
                Vector3 segment = b3Sub(b3ToVec3(p2), a);
                float lengthSquared = b3LengthSquared(segment);
                float t = lengthSquared > 0.0f ? b3ClampFloat(-b3Dot(a, segment) / lengthSquared, 0.0f, 1.0f) : 0.0f;
                float distance = b3Length(b3MulAdd(a, t, segment));
                minSeparation = b3MinFloat(minSeparation, distance - radius);
            }

            b3DestroyWorld(worldId);
            return minSeparation;
        }

        /// <summary>
        /// A vertex manifold that fails a neighbor test is dropped. That relies on some triangle around a
        /// convex vertex admitting every normal in the vertex normal cone. On this irregular valence 6 apex
        /// each direction is inside the cone and exactly one of the six triangles admits it.
        /// </summary>
        [Test]
        public static void MeshApexContact()
        {
            Vector3[] vertices = [Vector3.Zero, new Vector3(1.08f, -1.9f, -0.45f), new Vector3(-1.1f, -0.89f, -0.35f), new Vector3(-1.73f, -1.91f, -0.06f), new Vector3(-0.8f, -1.45f, 0.27f), new Vector3(0.35f, -1.63f, 0.35f), new Vector3(0.79f, -1.96f, 0.07f)];

            int[] indices = [0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 5, 0, 5, 6, 0, 6, 1];

            B3MeshDef def = default;
            def.vertices = vertices;
            def.vertexCount = (int)((ulong)(7 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>());
            def.indices = indices;
            def.triangleCount = (int)((ulong)(18 * sizeof(int)) / (ulong)sizeof(int)) / 3;
            def.identifyEdges = true;
            B3MeshData mesh = b3CreateMesh(def, default, 0);
            Assert.That(mesh != null);

            Span<Vector3> directions = [new Vector3(-0.5703f, 0.7369f, 0.3629f), new Vector3(0.8019f, 0.4956f, 0.3337f)];

            // Dropping every vertex manifold here lets the body sink a full step before the deep overlap
            // fallback catches it
            for (int i = 0; i < (int)((ulong)(2 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++i)
            {
                Vector3 direction = b3Normalize(directions[i]);
                Assert.That(ApexImpact(mesh, direction, false) > -B3_LINEAR_SLOP);
                Assert.That(ApexImpact(mesh, direction, true) > -B3_LINEAR_SLOP);
            }

            b3DestroyMesh(mesh);
        }

        /// <summary>
        /// Runs a Mesh / Ghost Collisions scene with the cylinder and returns the ghost count
        /// </summary>
        public static int CountCylinderGhosts(GhostScene scene, int peelPreset, bool mirror, ref int runCount)
        {
            GhostSettings settings = GetDefaultGhostSettings();
            settings.scene = scene;
            settings.peelPreset = peelPreset;
            settings.body = GhostBody.e_ghostCylinder;
            settings.mirror = mirror;

            B3WorldDef worldDef = b3DefaultWorldDef();
            B3WorldId worldId = b3CreateWorld(worldDef);
            GhostCollisionsData data = CreateGhostCollisions(worldId, settings);

            for (int step = 0; step < 900; ++step)
            {
                b3World_Step(worldId, 1.0f / 60.0f, 4);
                UpdateGhostCollisions(worldId, data, default, 0);
            }

            runCount = data.runCount;
            int ghostCount = data.ghostCount;

            b3DestroyWorld(worldId);
            DestroyGhostCollisions(data);
            return ghostCount;
        }

        /// <summary>
        /// The PEEL cylinder slides along its axis on a polygon edge that runs along an internal edge of the
        /// strip. Deep edge contacts on the far side fail the neighbor test and their face snap is empty, so
        /// the triangles under the cylinder own the contact.
        /// </summary>
        [Test]
        public static void MeshPeelCylinder()
        {
            int runCount = 0;
            Assert.That(CountCylinderGhosts(GhostScene.e_ghostInternal, 2, false, ref runCount) == 0);
            Assert.That(runCount >= 1);
        }

        /// <summary>
        /// Exact vertex cone from every triangle at the vertex. Returns the largest lean of the normal past
        /// an edge at the vertex or past the cliff below a boundary edge.
        /// </summary>
        public static float ExactVertexLean(in B3Mesh mesh, int vertex, Vector3 normal)
        {
            float lean = -float.MaxValue;
            for (int i = 0; i < mesh.data.triangleCount; ++i)
            {
                B3Triangle triangle = b3GetMeshTriangle(mesh, i);
                Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];
                int k = indices[0] == vertex ? 0 : (indices[1] == vertex ? 1 : (indices[2] == vertex ? 2 : -1));
                if (k < 0)
                {
                    continue;
                }

                int next = (k + 1) % 3;
                int previous = (k + 2) % 3;
                Span<Vector3> edges = [b3Sub(triangle.vertices[next], triangle.vertices[k]), b3Sub(triangle.vertices[previous], triangle.vertices[k])];
                Span<int> edgeIndices = [k, previous];
                Vector3 faceNormal = b3MakeNormalFromPoints(triangle.vertices[0], triangle.vertices[1], triangle.vertices[2]);

                for (int j = 0; j < 2; ++j)
                {
                    lean = b3MaxFloat(lean, b3Dot(normal, b3Normalize(edges[j])));

                    Vector3 neighborNormal = default;
                    if (b3GetMeshNeighborNormal(mesh, i, edgeIndices[j], ref neighborNormal) == false)
                    {
                        lean = b3MaxFloat(lean, -b3Dot(normal, faceNormal));
                    }
                }
            }

            return lean;
        }

        public static uint NextRandom(ref uint state)
        {
            state = state * 1664525u + 1013904223u;
            return state;
        }

        public static float RandomFloat(ref uint state)
        {
            return (float)(NextRandom(ref state) >> 8) / (1 << 24) * 2.0f - 1.0f;
        }

        /// <summary>
        /// The quantized ring must admit normals well inside the exact cone and reject normals well outside.
        /// The band between is quantization noise. A non-uniform scale stretches it.
        /// </summary>
        public static bool VertexRingMatches(B3MeshData data, Vector3 scale, ref int insideCount, ref int outsideCount)
        {
            B3Mesh mesh = new B3Mesh { data = data, scale = scale };

            Vector3 s = b3Abs(scale);
            float spread = b3MaxFloat(s.X, b3MaxFloat(s.Y, s.Z)) / b3MinFloat(s.X, b3MinFloat(s.Y, s.Z));
            float tolerance = 0.0175f;
            float margin = 0.025f * spread;
            uint state = 12345;

            for (int i = 0; i < data.triangleCount; ++i)
            {
                B3Triangle triangle = b3GetMeshTriangle(mesh, i);
                Span<int> indices = [triangle.i1, triangle.i2, triangle.i3];
                Vector3 faceNormal = b3MakeNormalFromPoints(triangle.vertices[0], triangle.vertices[1], triangle.vertices[2]);

                for (int k = 0; k < 3; ++k)
                {
                    B3FixedArray24<Vector3> samples = default;
                    int sampleCount = 0;
                    samples[sampleCount++] = faceNormal;

                    // Fan normals and their blends land near the cone
                    for (int j = 0; j < data.triangleCount && sampleCount < 12; ++j)
                    {
                        B3Triangle other = b3GetMeshTriangle(mesh, j);
                        if (j == i || (other.i1 != indices[k] && other.i2 != indices[k] && other.i3 != indices[k]))
                        {
                            continue;
                        }

                        Vector3 otherNormal = b3MakeNormalFromPoints(other.vertices[0], other.vertices[1], other.vertices[2]);
                        samples[sampleCount++] = otherNormal;
                        samples[sampleCount++] = b3Normalize(b3Add(faceNormal, otherNormal));
                    }

                    while (sampleCount < 24)
                    {
                        Vector3 tilt = new Vector3(RandomFloat(ref state), RandomFloat(ref state), RandomFloat(ref state));
                        float amount = sampleCount % 2 == 0 ? 0.1f : 1.0f;
                        samples[sampleCount++] = b3Normalize(b3MulAdd(faceNormal, amount, tilt));
                    }

                    for (int j = 0; j < sampleCount; ++j)
                    {
                        Vector3 normal = samples[j];
                        float lean = ExactVertexLean(mesh, indices[k], normal);
                        bool admit = b3IsInMeshVertexRing(mesh, i, k, normal, tolerance);

                        if (lean <= tolerance - margin)
                        {
                            insideCount += 1;
                            if (admit == false)
                            {
                                return false;
                            }
                        }
                        else if (lean > tolerance + margin)
                        {
                            outsideCount += 1;
                            if (admit)
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        [Test]
        public static void MeshVertexRing()
        {
            Vector3[] vertices = new Vector3[6];
            int[] indices = new int[12];
            MakeValley(vertices, indices);
            B3MeshDef def = MakeValleyDef(vertices, indices);

            Span<B3MeshData> meshes = [b3CreateMesh(def, default, 0), b3CreateBoxMesh(b3Vec3_zero, new Vector3(1.0f, 2.0f, 3.0f), true), b3CreateWaveMesh(8, 8, 1.0f, 0.5f, 0.2f, 0.15f), b3CreateTorusMesh(8, 6, 2.0f, 0.5f), b3CreateGridMesh(4, 4, 1.0f, 0, true)];

            Span<Vector3> scales = [new Vector3(1.0f, 1.0f, 1.0f), new Vector3(3.0f, 3.0f, 3.0f), new Vector3(-1.0f, 1.0f, 1.0f), new Vector3(2.0f, 0.5f, 1.5f), new Vector3(0.5f, -2.0f, 1.0f), new Vector3(-1.0f, -1.0f, -1.0f)];

            for (int i = 0; i < (int)((ulong)IntPtr.Size / (ulong)IntPtr.Size); ++i)
            {
                Assert.That(meshes[i] != null);

                for (int j = 0; j < (int)((ulong)(6 * Unsafe.SizeOf<Vector3>()) / (ulong)Unsafe.SizeOf<Vector3>()); ++j)
                {
                    int insideCount = 0;
                    int outsideCount = 0;
                    Assert.That(VertexRingMatches(meshes[i], scales[j], ref insideCount, ref outsideCount));
                    Assert.That(insideCount > 0 && outsideCount > 0);
                }

                b3DestroyMesh(meshes[i]);
            }

            // Without edge data every normal passes
            B3MeshData bare = b3CreateGridMesh(4, 4, 1.0f, 0, false);
            B3Mesh mesh = new B3Mesh { data = bare, scale = b3Vec3_one };
            Assert.That(b3IsInMeshVertexRing(mesh, 0, 0, new Vector3(1.0f, 0.0f, 0.0f), 0.0175f));
            b3DestroyMesh(bare);
        }

        /// <summary>
        /// Separated poses have an exact reference, the union of the triangles, see ghost_oracle.h. Without ghost
        /// handling the oracle has to find ghosts in every scene, which shows it has teeth.
        ///
        /// With ghost handling a pose fails as a ghost when a manifold carries a normal the union lacks at its
        /// deep points, and as a miss when the union closest pair goes unrepresented with ghost handling but not
        /// without it. Both are rare rather than absent, so each has a budget holding the current count. The
        /// counts belong to the first ORACLE_SCAN_POSES poses, so a change to a scene or to the pose stream moves
        /// them without the collider changing. Lower a budget when a case is fixed.
        ///
        /// The remaining ghost, wave pose 291, is a hull face normal admitted by a vertex cone with the deepest
        /// point half a linear slop from the vertex, where the oracle only accepts the normal at the vertex.
        /// </summary>
        [Test]
        public static void MeshGhostOracle()
        {
            Span<int> ghostBudget = [0, 0, 0, 0, 0, 0, 0, 1];
            B3FixedArray8<int> missedBudget = default;

            for (int scene = 0; scene < (int)OracleScene.e_oracleSceneCount; ++scene)
            {
                B3MeshData mesh = CreateOracleMesh((OracleScene)scene);
                Assert.That(mesh != null);

                OracleScan scan = ScanGhostOracle(mesh, (OracleScene)scene, ORACLE_SCAN_POSES);
                b3DestroyMesh(mesh);

                if (scan.validCount <= ORACLE_SCAN_POSES / 2 || scan.rawGhostPoses == 0 || scan.ghostPoses != ghostBudget[scene] || scan.missedPoses != missedBudget[scene])
                {
                    Console.WriteLine($"  oracle {g_oracleSceneNames[scene]}: valid {scan.validCount}, unhandled ghosts {scan.rawGhostPoses}, ghosts {scan.ghostPoses} of {ghostBudget[scene]} (first pose {scan.firstGhost}), missed {scan.missedPoses} of {missedBudget[scene]} (first pose {scan.firstMissed})");
                }

                Assert.That(scan.validCount > ORACLE_SCAN_POSES / 2);
                Assert.That(scan.rawGhostPoses > 0);
                Assert.That(scan.ghostPoses <= ghostBudget[scene]);
                Assert.That(scan.missedPoses <= missedBudget[scene]);
            }
        }

        /// <summary>
        /// The C test points into the middle of an array of structures. Here the same bytes are copied, starting at the first position.
        /// </summary>
        public static Vector3[] FatPositions(ReadOnlySpan<FatVertex> fat)
        {
            ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(fat).Slice(sizeof(float));
            Vector3[] positions = new Vector3[2 * fat.Length];
            bytes.CopyTo(MemoryMarshal.AsBytes(positions.AsSpan()));
            return positions;
        }
    }
}
