// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3AABBs;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3BroadPhases;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Capsules;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Compounds;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3HeightFields;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Ids;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3NameCaches;
using static Box3D.NET.B3Spheres;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3Shapes
    {
        /// <summary>
        /// A single material shape keeps its material inline. Multi material meshes and compounds own a heap
        /// array. Reach the materials the same way for both: a single material shape presents its inline
        /// material as a one element array. Do not cache the pointer, the shapes array can move.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<B3SurfaceMaterial> b3GetShapeMaterials(B3Shape shape)
        {
            return shape.materials != null ? shape.materials : new Span<B3SurfaceMaterial>(ref shape.material);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3GetHeightFieldTriangleCount(B3HeightFieldData heightField)
        {
            int cellCount = (heightField.rowCount - 1) * (heightField.columnCount - 1);
            return 2 * cellCount;
        }

        /// <summary>
        /// Making this inline made the tree benchmarks faster.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Triangle b3GetMeshTriangle(in B3Mesh mesh, int triangleIndex)
        {
            B3_ASSERT(0 <= triangleIndex && triangleIndex < mesh.data.triangleCount);

            ReadOnlySpan<B3MeshTriangle> triangles = b3GetMeshTriangles(mesh.data);
            ReadOnlySpan<Vector3> vertices = b3GetMeshVertices(mesh.data);

            B3Triangle result = default;
            B3MeshTriangle triangle = triangles[triangleIndex];

            Vector3 scale = mesh.scale;

            result.vertices[0] = b3Mul(scale, vertices[triangle.index1]);
            result.i1 = triangle.index1;

            if (scale.X * scale.Y * scale.Z < 0.0f)
            {
                result.vertices[1] = b3Mul(scale, vertices[triangle.index3]);
                result.vertices[2] = b3Mul(scale, vertices[triangle.index2]);

                result.i2 = triangle.index3;
                result.i3 = triangle.index2;
            }
            else
            {
                result.vertices[1] = b3Mul(scale, vertices[triangle.index2]);
                result.vertices[2] = b3Mul(scale, vertices[triangle.index3]);

                result.i2 = triangle.index2;
                result.i3 = triangle.index3;
            }

            return result;
        }

        /// <summary>
        /// Returns false if edge is isolated.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3GetNeighborNormal(B3Shape shape, int triangleIndex, int edgeIndex, ref Vector3 normal)
        {
            if (shape.type == B3ShapeType.b3_meshShape)
            {
                return b3GetMeshNeighborNormal(shape.us.mesh, triangleIndex, edgeIndex, ref normal);
            }

            B3_ASSERT(shape.type == B3ShapeType.b3_heightShape);
            return b3GetHeightFieldNeighborNormal(shape.us.heightField, triangleIndex, edgeIndex, ref normal);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsConvexVertex(B3Shape shape, int triangleIndex, int vertexIndex)
        {
            if (shape.type == B3ShapeType.b3_meshShape)
            {
                int flags = b3GetMeshVertexFlag(shape.us.mesh, triangleIndex, vertexIndex);
                return (flags & ((int)B3MeshVertexFlags.b3_flatVertex | (int)B3MeshVertexFlags.b3_concaveVertex)) == 0;
            }

            B3_ASSERT(shape.type == B3ShapeType.b3_heightShape);
            return b3IsHeightFieldVertexConvex(shape.us.heightField, triangleIndex, vertexIndex);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3ShouldShapesCollide(B3Filter filterA, B3Filter filterB)
        {
            if (filterA.groupIndex == filterB.groupIndex && filterA.groupIndex != 0)
            {
                return filterA.groupIndex > 0;
            }

            return (filterA.maskBits & filterB.categoryBits) != 0 && (filterA.categoryBits & filterB.maskBits) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3ShouldQueryCollide(in B3Filter shapeFilter, in B3QueryFilter queryFilter)
        {
            return (shapeFilter.categoryBits & queryFilter.maskBits) != 0 && (shapeFilter.maskBits & queryFilter.categoryBits) != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsConvex(B3ShapeType type)
        {
            return type == B3ShapeType.b3_sphereShape || type == B3ShapeType.b3_capsuleShape || type == B3ShapeType.b3_hullShape;
        }

        public static B3Shape b3GetShape(B3World world, B3ShapeId shapeId)
        {
            int id = shapeId.index1 - 1;
            B3Shape shape = b3Array_Get(ref world.shapes, id);
            B3_ASSERT(shape.id == id && shape.generation == shapeId.generation);
            return shape;
        }

        public static float b3ComputeShapeMargin(B3Shape shape)
        {
            float margin = 0.0f;

            switch (shape.type)
            {
                case B3ShapeType.b3_sphereShape:
                    {
                        margin = shape.us.sphere.radius;
                    }
                    break;

                case B3ShapeType.b3_capsuleShape:
                    {
                        margin = 0.5f * b3Distance(shape.us.capsule.center2, shape.us.capsule.center1) + shape.us.capsule.radius;
                    }
                    break;

                case B3ShapeType.b3_hullShape:
                    {
                        B3HullData hull = shape.us.hull;
                        ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
                        float maxExtentSqr = 0.0f;
                        int count = hull.vertexCount;
                        for (int i = 0; i < count; ++i)
                        {
                            float distSqr = b3DistanceSquared(points[i], hull.center);
                            maxExtentSqr = b3MaxFloat(maxExtentSqr, distSqr);
                        }
                        margin = MathF.Sqrt(maxExtentSqr);
                    }
                    break;

                case B3ShapeType.b3_meshShape:
                case B3ShapeType.b3_heightShape:
                case B3ShapeType.b3_compoundShape:
                    {
                        // Static-only shapes: broadphase uses speculative distance for static
                        // proxies, so the per-shape margin is never consumed in practice.
                        // Return the cap so any incidental use is generous.
                        return B3_MAX_AABB_MARGIN;
                    }
                    break;

                default:
                    B3_VALIDATE(false);
                    return B3_MAX_AABB_MARGIN;
            }

            return b3MinFloat(B3_MAX_AABB_MARGIN, B3_AABB_MARGIN_FRACTION * margin);
        }

        public static void b3UpdateShapeAABBs(B3Shape shape, ref B3AABB fatAABB, B3WorldTransform transform, B3BodyType proxyType)
        {
            // Compute a bounding box with a speculative margin
            float speculativeDistance = B3_SPECULATIVE_DISTANCE;
            float aabbMargin = shape.aabbMargin;

            B3AABB aabb = b3ComputeFatShapeAABB(shape, transform, speculativeDistance);
            shape.aabb = aabb;

            // Smaller margin for static bodies. Cannot be zero due to TOI tolerance.
            float margin = proxyType == B3BodyType.b3_staticBody ? speculativeDistance : aabbMargin;
            fatAABB = b3AABB_Inflate(aabb, margin);
        }

        public static B3Shape b3CreateShapeInternal(B3World world, B3Body body, B3WorldTransform bodyTransform, in B3ShapeDef def,
            object geometry, B3ShapeType shapeType, B3Transform shapeTransform, Vector3 scale, bool haveShapeTransform)
        {
            int shapeId = b3AllocId(ref world.shapeIdPool);

            if (shapeId == world.shapes.count)
            {
                b3Array_Push(ref world.shapes, new B3Shape());
                b3Array_Push(ref world.fatAABBs, new B3AABB());
            }
            else
            {
                B3_ASSERT(world.shapes.data[shapeId].id == B3_NULL_INDEX);
            }

            B3_ASSERT(world.fatAABBs.count == world.shapes.count);

            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

            switch (shapeType)
            {
                case B3ShapeType.b3_capsuleShape:
                    shape.us.capsule = Unsafe.Unbox<B3Capsule>(geometry);
                    break;

                case B3ShapeType.b3_compoundShape:
                    B3_ASSERT(body.type == B3BodyType.b3_staticBody);
                    B3_ASSERT(def.isSensor == false);
                    shape.us.compound = (B3CompoundData)geometry;
                    break;

                case B3ShapeType.b3_sphereShape:
                    shape.us.sphere = Unsafe.Unbox<B3Sphere>(geometry);
                    break;

                case B3ShapeType.b3_hullShape:
                    if (haveShapeTransform)
                    {
                        // The transform and non-uniform scale are baked into fresh data, then shared.
                        B3HullData baked = b3CloneAndTransformHull((B3HullData)geometry, shapeTransform, scale);
                        if (baked == null)
                        {
                            // This can fail to produce a valid hull in extreme cases
                            b3FreeId(ref world.shapeIdPool, shapeId);
                            shape.id = B3_NULL_INDEX;
                            return null;
                        }

                        shape.us.hull = b3AddOwnedHullToDatabase(world, baked);
                    }
                    else
                    {
                        shape.us.hull = b3AddHullToDatabase(world, (B3HullData)geometry);
                    }
                    break;

                case B3ShapeType.b3_meshShape:
                    {
                        shape.us.mesh.data = (B3MeshData)geometry;
                        shape.us.mesh.scale = b3SafeScale(scale);
                    }
                    break;

                case B3ShapeType.b3_heightShape:
                    shape.us.heightField = (B3HeightFieldData)geometry;
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            shape.id = shapeId;
            shape.bodyId = body.id;
            shape.type = shapeType;
            shape.density = def.density;
            shape.explosionScale = def.explosionScale;
            shape.filter = def.filter;
            shape.userData = def.userData;
            shape.userShape = null;
            shape.flags = 0;
            shape.flags = (byte)(shape.flags | (def.enableSensorEvents ? (int)B3ShapeFlags.b3_enableSensorEvents : 0));
            shape.flags = (byte)(shape.flags | (def.enableContactEvents ? (int)B3ShapeFlags.b3_enableContactEvents : 0));
            shape.flags = (byte)(shape.flags | (def.enableCustomFiltering ? (int)B3ShapeFlags.b3_enableCustomFiltering : 0));
            shape.flags = (byte)(shape.flags | (def.enableHitEvents ? (int)B3ShapeFlags.b3_enableHitEvents : 0));
            shape.flags = (byte)(shape.flags | (def.enablePreSolveEvents ? (int)B3ShapeFlags.b3_enablePreSolveEvents : 0));
            shape.flags = (byte)(shape.flags | (def.enableSpeculativeContact ? (int)B3ShapeFlags.b3_enableSpeculative : 0));
            shape.proxyKey = B3_NULL_INDEX;
            shape.localCentroid = b3GetShapeCentroid(shape);
            shape.aabbMargin = b3ComputeShapeMargin(shape);
            shape.aabb = new B3AABB { lowerBound = b3Vec3_zero, upperBound = b3Vec3_zero };
            world.fatAABBs.data[shapeId] = new B3AABB { lowerBound = b3Vec3_zero, upperBound = b3Vec3_zero };
            shape.nameId = b3AddName(world.names, def.name);
            shape.generation += 1;

            if (shape.type == B3ShapeType.b3_compoundShape)
            {
                world.compoundShapeCount += 1;

                // Own a copy of the compound materials so every shape frees its array the same way. Compounds
                // are few, so the copy is cheap and avoids aliasing the geometry blob.
                int materialCount = shape.us.compound.materialCount;
                shape.materialCount = materialCount;
                shape.materials = b3Alloc<B3SurfaceMaterial>(materialCount);
                b3MemCpy<B3SurfaceMaterial>(shape.materials, b3GetCompoundMaterials(shape.us.compound), materialCount);
            }
            else if (def.materialCount > 1 && def.materials != null)
            {
                // Per triangle materials need a heap array.
                shape.materialCount = def.materialCount;
                shape.materials = b3Alloc<B3SurfaceMaterial>(def.materialCount);
                b3MemCpy<B3SurfaceMaterial>(shape.materials, def.materials, def.materialCount);
            }
            else
            {
                // The common case is one material, stored inline with no allocation.
                shape.material = (def.materialCount == 1 && def.materials != null) ? def.materials[0] : def.baseMaterial;
                shape.materialCount = 1;
                shape.materials = null;
            }

            if (body.setIndex != (int)B3SetType.b3_disabledSet)
            {
                B3BodyType proxyType = body.type;
                bool forcePairCreation = def.invokeContactCreation && shape.type != B3ShapeType.b3_compoundShape;
                b3CreateShapeProxy(world, shape, proxyType, bodyTransform, forcePairCreation);
            }

            // Add to shape doubly linked list
            if (body.headShapeId != B3_NULL_INDEX)
            {
                B3Shape headShape = b3Array_Get(ref world.shapes, body.headShapeId);
                headShape.prevShapeId = shapeId;
            }

            shape.prevShapeId = B3_NULL_INDEX;
            shape.nextShapeId = body.headShapeId;
            body.headShapeId = shapeId;
            body.shapeCount += 1;

            if (def.isSensor)
            {
                shape.sensorIndex = world.sensors.count;
                B3Sensor sensor = b3Array_Emplace(ref world.sensors);
                b3Array_CreateN(ref sensor.hits, 4);
                b3Array_CreateN(ref sensor.overlaps1, 16);
                b3Array_CreateN(ref sensor.overlaps2, 16);
                sensor.shapeId = shapeId;
            }
            else
            {
                shape.sensorIndex = B3_NULL_INDEX;
            }

            b3ValidateSolverSets(world);

            return shape;
        }

        public static bool b3IsValidMaterial(in B3SurfaceMaterial material)
        {
            return b3IsValidFloat(material.friction) && material.friction >= 0.0f && b3IsValidFloat(material.restitution) && material.restitution >= 0.0f && b3IsValidFloat(material.rollingResistance) && material.rollingResistance >= 0.0f && b3IsValidVec3(material.tangentVelocity);
        }

        public static bool b3IsValidSphere(in B3Sphere sphere)
        {
            return b3IsValidVec3(sphere.center) && b3IsValidFloat(sphere.radius) && sphere.radius >= 0.0f;
        }

        public static bool b3IsValidCapsule(in B3Capsule capsule)
        {
            return b3IsValidVec3(capsule.center1) && b3IsValidVec3(capsule.center2) && b3IsValidFloat(capsule.radius) && capsule.radius >= 0.0f;
        }

        public static B3ShapeId b3CreateShape(B3BodyId bodyId, in B3ShapeDef def, object geometry, B3ShapeType shapeType,
            B3Transform transform, Vector3 scale, bool haveTransform)
        {
            B3_ASSERT(def.internalValue == B3_SECRET_COOKIE);
            if (B3_CHECK_INPUT(b3IsValidFloat(def.density) && def.density >= 0.0f) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(b3IsValidMaterial(def.baseMaterial)) == false)
            {
                return b3_nullShapeId;
            }

            B3World world = b3GetUnlockedWorld(bodyId.world0);
            if (world == null)
            {
                return new B3ShapeId();
            }

            if (world.shapes.count == B3_MAX_SHAPES && world.shapeIdPool.freeArray.count == 0)
            {
                B3_ASSERT(false);
                return b3_nullShapeId;
            }

            B3Body body = b3GetBodyFullId(world, bodyId);
            if (body.type != B3BodyType.b3_staticBody && (shapeType == B3ShapeType.b3_compoundShape || shapeType == B3ShapeType.b3_heightShape))
            {
                // Compound and height shapes must be on static bodies.
                return b3_nullShapeId;
            }

            world.locked = true;

            B3WorldTransform bodyTransform = b3GetBodyTransformQuick(world, body);

            B3Shape shape = b3CreateShapeInternal(world, body, bodyTransform, def, geometry, shapeType, transform, scale, haveTransform);

            if (shape == null)
            {
                world.locked = false;
                return b3_nullShapeId;
            }

            if (def.updateBodyMass == true)
            {
                b3UpdateBodyMassData(world, body);
            }
            else if ((body.flags & (uint)B3BodyFlags.b3_dirtyMass) == 0)
            {
                body.flags |= (uint)B3BodyFlags.b3_dirtyMass;
                b3SyncBodyFlags(world, body);
            }

            b3ValidateSolverSets(world);

            B3ShapeId id = new B3ShapeId { index1 = shape.id + 1, world0 = bodyId.world0, generation = shape.generation };

            world.locked = false;

            return id;
        }

        /// <summary>
        /// Create a circle shape and attach it to a body. The shape definition and geometry are fully
        /// cloned. Contacts are not created until the next time step.
        /// @return the shape id for accessing the shape
        /// </summary>
        public static B3ShapeId b3CreateSphereShape(B3BodyId bodyId, in B3ShapeDef def, ReadOnlySpan<B3Sphere> sphere)
        {
            if (B3_CHECK_INPUT(!sphere.IsEmpty && b3IsValidSphere(sphere[0])) == false)
            {
                return b3_nullShapeId;
            }

            B3ShapeId shapeId = b3CreateShape(bodyId, def, sphere[0], B3ShapeType.b3_sphereShape, b3Transform_identity, b3Vec3_one, false);
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
                if (world != null)
                {
                }
            }
            return shapeId;
        }

        /// <summary>
        /// Create a capsule shape and attach it to a body. The shape definition and geometry are fully
        /// cloned. Contacts are not created until the next time step.
        /// @return the shape id for accessing the shape
        /// </summary>
        public static B3ShapeId b3CreateCapsuleShape(B3BodyId bodyId, in B3ShapeDef def, ReadOnlySpan<B3Capsule> capsule)
        {
            if (B3_CHECK_INPUT(!capsule.IsEmpty && b3IsValidCapsule(capsule[0])) == false)
            {
                return b3_nullShapeId;
            }

            float lengthSqr = b3DistanceSquared(capsule[0].center1, capsule[0].center2);
            B3ShapeId shapeId = default;
            if (lengthSqr <= B3_LINEAR_SLOP * B3_LINEAR_SLOP)
            {
                B3Sphere sphere = new B3Sphere { center = b3Lerp(capsule[0].center1, capsule[0].center2, 0.5f), radius = capsule[0].radius };
                shapeId = b3CreateShape(bodyId, def, sphere, B3ShapeType.b3_sphereShape, b3Transform_identity, b3Vec3_one, false);
            }
            else
            {
                shapeId = b3CreateShape(bodyId, def, capsule[0], B3ShapeType.b3_capsuleShape, b3Transform_identity, b3Vec3_one, false);
            }
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
                if (world != null)
                {
                }
            }
            return shapeId;
        }

        /// <summary>
        /// Create a convex hull shape and attach it to a body. The shape definition is fully cloned.
        /// Contacts are not created until the next time step.
        /// @return the shape id for accessing the shape
        /// </summary>
        public static B3ShapeId b3CreateHullShape(B3BodyId bodyId, in B3ShapeDef def, B3HullData hull)
        {
            if (B3_CHECK_INPUT(hull != null) == false)
            {
                return b3_nullShapeId;
            }
            B3_VALIDATE(b3IsValidHull(hull));
            if (B3_CHECK_INPUT(hull.version == B3_HULL_VERSION) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(hull.hash != 0) == false)
            {
                return b3_nullShapeId;
            }

            B3ShapeId shapeId = b3CreateShape(bodyId, def, hull, B3ShapeType.b3_hullShape, b3Transform_identity, b3Vec3_one, false);
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
            }
            return shapeId;
        }

        /// <summary>
        /// Create a convex hull shape and attach it to a body. The hull is cloned then transformed with
        /// scale applied first. Use this for non-uniform or mirrored scale or a baked local transform. The
        /// baked result is shared through the world hull database. The shape definition and geometry are
        /// fully cloned. Contacts are not created until the next time step.
        /// @return the shape id for accessing the shape
        /// </summary>
        public static B3ShapeId b3CreateTransformedHullShape(B3BodyId bodyId, in B3ShapeDef def, B3HullData hull, B3Transform transform,
            Vector3 scale)
        {
            if (B3_CHECK_INPUT(hull != null) == false)
            {
                return b3_nullShapeId;
            }
            B3_VALIDATE(b3IsValidHull(hull));
            if (B3_CHECK_INPUT(hull.version == B3_HULL_VERSION) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(hull.hash != 0) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(b3IsValidTransform(transform)) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(scale)) == false)
            {
                return b3_nullShapeId;
            }

            B3ShapeId shapeId = b3CreateShape(bodyId, def, hull, B3ShapeType.b3_hullShape, transform, scale, true);
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
            }
            return shapeId;
        }

        /// <summary>
        /// Create a mesh hull shape and attach it to a body. The shape definition is fully cloned but the
        /// mesh is not. Contacts are not created until the next time step. Mesh collision only creates
        /// contacts on static bodies.
        /// @warning this holds reference to the input mesh data which must remain valid for the lifetime of
        /// this shape
        /// @return the shape id for accessing the shape
        /// </summary>
        public static B3ShapeId b3CreateMeshShape(B3BodyId bodyId, in B3ShapeDef def, B3MeshData mesh, Vector3 scale)
        {
            if (B3_CHECK_INPUT(mesh != null) == false)
            {
                return b3_nullShapeId;
            }
            B3_VALIDATE(b3IsValidMesh(mesh));
            if (B3_CHECK_INPUT(mesh.version == B3_MESH_VERSION) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(mesh.hash != 0) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(scale)) == false)
            {
                return b3_nullShapeId;
            }

            B3ShapeId shapeId = b3CreateShape(bodyId, def, mesh, B3ShapeType.b3_meshShape, b3Transform_identity, scale, true);
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
            }
            return shapeId;
        }

        /// <summary>
        /// Create a height-field shape and attach it to a body. The shape definition is fully cloned but
        /// the height field is not. Contacts are not created until the next time step. Height field is only
        /// allowed on static bodies.
        /// @warning this holds reference to the input height field which must remain valid for the lifetime
        /// of this shape
        /// @return the shape id for accessing the shape
        /// </summary>
        public static B3ShapeId b3CreateHeightFieldShape(B3BodyId bodyId, in B3ShapeDef def, B3HeightFieldData heightField)
        {
            if (B3_CHECK_INPUT(heightField != null) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(heightField.version == B3_HEIGHT_FIELD_VERSION) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(heightField.hash != 0) == false)
            {
                return b3_nullShapeId;
            }

            B3ShapeId shapeId = b3CreateShape(bodyId, def, heightField, B3ShapeType.b3_heightShape, b3Transform_identity, b3Vec3_one, false);
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
            }
            return shapeId;
        }

        /// <summary>
        /// Baked compound shapes are only allowed on static bodies.
        /// Note: runtime compounds are achieved by adding multiple shapes to a body.
        /// Runtime compounds can be dynamic and/or kinematic.
        /// </summary>
        public static B3ShapeId b3CreateBakedCompoundShape(B3BodyId bodyId, ref B3ShapeDef def, B3CompoundData compound)
        {
            if (B3_CHECK_INPUT(compound != null) == false)
            {
                return b3_nullShapeId;
            }
            if (B3_CHECK_INPUT(compound.version == B3_COMPOUND_VERSION) == false)
            {
                return b3_nullShapeId;
            }

            B3ShapeId shapeId = b3CreateShape(bodyId, def, compound, B3ShapeType.b3_compoundShape, b3Transform_identity, b3Vec3_one, false);
            if (shapeId.index1 != 0)
            {
                B3World world = b3GetUnlockedWorld(bodyId.world0);
            }
            return shapeId;
        }

        /// <summary>
        /// Destroy a shape on a body. This doesn't need to be called when destroying a body.
        /// </summary>
        public static void b3DestroyShapeInternal(B3World world, B3Shape shape, B3Body body, bool wakeBodies)
        {
            int shapeId = shape.id;

            if (shape.type == B3ShapeType.b3_compoundShape)
            {
                B3_ASSERT(world.compoundShapeCount > 0);
                world.compoundShapeCount -= 1;
            }

            // Remove the shape from the body's doubly linked list.
            if (shape.prevShapeId != B3_NULL_INDEX)
            {
                B3Shape prevShape = b3Array_Get(ref world.shapes, shape.prevShapeId);
                prevShape.nextShapeId = shape.nextShapeId;
            }

            if (shape.nextShapeId != B3_NULL_INDEX)
            {
                B3Shape nextShape = b3Array_Get(ref world.shapes, shape.nextShapeId);
                nextShape.prevShapeId = shape.prevShapeId;
            }

            if (shapeId == body.headShapeId)
            {
                body.headShapeId = shape.nextShapeId;
            }

            body.shapeCount -= 1;

            // Remove from broad-phase.
            b3DestroyShapeProxy(shape, world.broadPhase);

            // Destroy any contacts associated with the shape.
            int contactKey = body.headContactKey;
            while (contactKey != B3_NULL_INDEX)
            {
                int contactId = contactKey >> 1;
                int edgeIndex = contactKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                contactKey = contact.edges[edgeIndex].nextKey;

                if (contact.shapeIdA == shapeId || contact.shapeIdB == shapeId)
                {
                    b3DestroyContact(world, contact, wakeBodies);
                }
            }

            if (shape.sensorIndex != B3_NULL_INDEX)
            {
                B3Sensor sensor = b3Array_Get(ref world.sensors, shape.sensorIndex);
                for (int i = 0; i < sensor.overlaps2.count; ++i)
                {
                    ref B3Visitor @ref = ref sensor.overlaps2.data[i];
                    B3SensorEndTouchEvent @event = new B3SensorEndTouchEvent
                    {
                        sensorShapeId = new B3ShapeId { index1 = shapeId + 1, world0 = world.worldId, generation = shape.generation },
                        visitorShapeId = new B3ShapeId { index1 = @ref.shapeId + 1, world0 = world.worldId, generation = @ref.generation },
                    };

                    b3Array_Push(ref world.sensorEndEvents[world.endEventArrayIndex], @event);
                }

                // Destroy sensor
                b3Array_Destroy(ref sensor.hits);
                b3Array_Destroy(ref sensor.overlaps1);
                b3Array_Destroy(ref sensor.overlaps2);

                int movedIndex = b3Array_RemoveSwap(ref world.sensors, shape.sensorIndex);
                if (movedIndex != B3_NULL_INDEX)
                {
                    // Fixup moved sensor
                    B3Sensor movedSensor = b3Array_Get(ref world.sensors, shape.sensorIndex);
                    B3Shape otherSensorShape = b3Array_Get(ref world.shapes, movedSensor.shapeId);
                    otherSensorShape.sensorIndex = shape.sensorIndex;
                }
            }

            // Destroy every shape member from b3Alloc
            b3DestroyShapeAllocations(world, shape);

            // Return shape to free list.
            b3FreeId(ref world.shapeIdPool, shapeId);
            shape.id = B3_NULL_INDEX;

            b3ValidateSolverSets(world);
        }

        /// <summary>
        /// Destroy a shape. You may defer the body mass update which can improve performance if several
        /// shapes on a
        /// body are destroyed at once.
        /// @see b3Body_ApplyMassFromShapes
        /// </summary>
        public static void b3DestroyShape(B3ShapeId shapeId, bool updateBodyMass)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Shape shape = b3GetShape(world, shapeId);

            // need to wake bodies because this might be a static body
            bool wakeBodies = true;

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            b3DestroyShapeInternal(world, shape, body, wakeBodies);

            if (updateBodyMass == true)
            {
                b3UpdateBodyMassData(world, body);
            }

            world.locked = false;
        }

        public static B3AABB b3ComputeShapeAABB(B3Shape shape, B3Transform transform)
        {
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return b3ComputeCapsuleAABB(shape.us.capsule, transform);

                case B3ShapeType.b3_compoundShape:
                    return b3ComputeCompoundAABB(shape.us.compound, transform);

                case B3ShapeType.b3_heightShape:
                    return b3ComputeHeightFieldAABB(shape.us.heightField, transform);

                case B3ShapeType.b3_hullShape:
                    return b3ComputeHullAABB(shape.us.hull, transform);

                case B3ShapeType.b3_meshShape:
                    return b3ComputeMeshAABB(shape.us.mesh.data, transform, shape.us.mesh.scale);

                case B3ShapeType.b3_sphereShape:
                    return b3ComputeSphereAABB(shape.us.sphere, transform);

                default:
                    {
                        B3_ASSERT(false);
                        B3AABB empty = new B3AABB { lowerBound = transform.p, upperBound = transform.p };
                        return empty;
                    }
                    break;
            }
        }

        /// <summary>
        /// Conservative world AABB for a shape inflated by extra margin. In double precision mode the
        /// box is built in the body local frame, translated by the double origin, and rounded outward.
        /// </summary>
        public static B3AABB b3ComputeFatShapeAABB(B3Shape shape, B3WorldTransform transform, float extra)
        {
            Vector3 r = new Vector3(extra, extra, extra);
            // Build the box in the body local frame, inflate, then translate by the double origin and
            // round outward. Inflating before the single rounding matters far from the origin where the
            // float margin would otherwise vanish.
            B3AABB aabb = b3ComputeShapeAABB(shape, transform);
            aabb.lowerBound = b3Sub(aabb.lowerBound, r);
            aabb.upperBound = b3Add(aabb.upperBound, r);
            return aabb;
        }

        public static B3AABB b3ComputeSweptShapeAABB(B3Shape shape, in B3Sweep sweep, float time)
        {
            B3_ASSERT(0.0f <= time && time <= 1.0f);
            B3Transform xf1 = new B3Transform { p = b3Sub(sweep.c1, b3RotateVector(sweep.q1, sweep.localCenter)), q = sweep.q1 };
            B3Transform xf2 = b3GetSweepTransform(sweep, time);

            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return b3ComputeSweptCapsuleAABB(shape.us.capsule, xf1, xf2);

                case B3ShapeType.b3_hullShape:
                    return b3ComputeSweptHullAABB(shape.us.hull, xf1, xf2);

                case B3ShapeType.b3_sphereShape:
                    return b3ComputeSweptSphereAABB(shape.us.sphere, xf1, xf2);

                default:
                    B3_ASSERT(false);
                    return new B3AABB { lowerBound = xf1.p, upperBound = xf1.p };
            }
        }

        public static Vector3 b3GetShapeCentroid(B3Shape shape)
        {
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return b3Lerp(shape.us.capsule.center1, shape.us.capsule.center2, 0.5f);

                case B3ShapeType.b3_compoundShape:
                    {
                        B3AABB aabb = b3ComputeCompoundAABB(shape.us.compound, b3Transform_identity);
                        return b3AABB_Center(aabb);
                    }
                    break;

                case B3ShapeType.b3_sphereShape:
                    return shape.us.sphere.center;

                case B3ShapeType.b3_hullShape:
                    return shape.us.hull.center;

                case B3ShapeType.b3_meshShape:
                    {
                        B3AABB aabb = b3ComputeMeshAABB(shape.us.mesh.data, b3Transform_identity, shape.us.mesh.scale);
                        return b3AABB_Center(aabb);
                    }
                    break;

                case B3ShapeType.b3_heightShape:
                    {
                        B3AABB aabb = b3ComputeHeightFieldAABB(shape.us.heightField, b3Transform_identity);
                        return b3AABB_Center(aabb);
                    }
                    break;

                default:
                    return b3Vec3_zero;
            }
        }

        public static float b3GetShapeArea(B3Shape shape)
        {
            // todo_erin fix these
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return 2.0f * b3Length(b3Sub(shape.us.capsule.center1, shape.us.capsule.center2)) + 2.0f * B3_PI * shape.us.capsule.radius;

                case B3ShapeType.b3_hullShape:
                    return shape.us.hull.surfaceArea;

                case B3ShapeType.b3_sphereShape:
                    return 2.0f * B3_PI * shape.us.sphere.radius;

                default:
                    return 0.0f;
            }
        }

        /// <summary>
        /// This projects the shape surface area onto a plane
        /// </summary>
        public static float b3GetShapeProjectedArea(B3Shape shape, Vector3 planeNormal)
        {
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    {
                        float radius = shape.us.capsule.radius;
                        Vector3 axis = b3Sub(shape.us.capsule.center2, shape.us.capsule.center1);
                        float projectedLength = b3Length(b3Cross(axis, planeNormal));
                        float cylinderArea = 2.0f * radius * projectedLength;
                        float sphereArea = B3_PI * radius * radius;
                        return sphereArea + cylinderArea;
                    }
                    break;

                case B3ShapeType.b3_hullShape:
                    return b3ComputeHullProjectedArea(shape.us.hull, planeNormal);

                case B3ShapeType.b3_sphereShape:
                    return B3_PI * shape.us.sphere.radius * shape.us.sphere.radius;

                default:
                    return 0.0f;
            }
        }

        public static B3MassData b3ComputeShapeMass(B3Shape shape)
        {
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return b3ComputeCapsuleMass(shape.us.capsule, shape.density);

                case B3ShapeType.b3_hullShape:
                    return b3ComputeHullMass(shape.us.hull, shape.density);

                case B3ShapeType.b3_sphereShape:
                    return b3ComputeSphereMass(shape.us.sphere, shape.density);

                default:
                    return new B3MassData();
            }
        }

        public static B3ShapeExtent b3ComputeShapeExtent(B3Shape shape, Vector3 localCenter)
        {
            B3ShapeExtent extent = default;

            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    {
                        float radius = shape.us.capsule.radius;
                        extent.minExtent = radius;
                        Vector3 c1 = b3Sub(shape.us.capsule.center1, localCenter);
                        Vector3 c2 = b3Sub(shape.us.capsule.center2, localCenter);
                        Vector3 r = new Vector3(radius, radius, radius);
                        extent.maxExtent = b3Add(b3Max(b3Abs(c1), b3Abs(c2)), r);
                    }
                    break;

                case B3ShapeType.b3_compoundShape:
                    {
                        // This is shouldn't be needed but here for completeness
                        B3AABB aabb = b3ComputeCompoundAABB(shape.us.compound, b3Transform_identity);
                        float r1 = b3Length(b3Sub(aabb.lowerBound, localCenter));
                        float r2 = b3Length(b3Sub(aabb.upperBound, localCenter));
                        extent.minExtent = b3MinFloat(r1, r2);
                        Vector3 p = b3FarthestPointOnAABB(aabb, localCenter);
                        extent.maxExtent = b3Abs(b3Sub(p, localCenter));
                    }
                    break;

                case B3ShapeType.b3_sphereShape:
                    {
                        float radius = shape.us.sphere.radius;
                        extent.minExtent = radius;
                        Vector3 h = b3Abs(b3Sub(shape.us.sphere.center, localCenter));
                        Vector3 r = new Vector3(radius, radius, radius);
                        extent.maxExtent = b3Add(h, r);
                    }
                    break;

                case B3ShapeType.b3_hullShape:
                    extent = b3ComputeHullExtent(shape.us.hull, localCenter);
                    break;

                case B3ShapeType.b3_meshShape:
                    {
                        // This is needed for kinematic mesh sleeping
                        B3AABB aabb = b3ComputeMeshAABB(shape.us.mesh.data, b3Transform_identity, shape.us.mesh.scale);
                        float r1 = b3Length(b3Sub(aabb.lowerBound, localCenter));
                        float r2 = b3Length(b3Sub(aabb.upperBound, localCenter));
                        extent.minExtent = b3MinFloat(r1, r2);
                        Vector3 p = b3FarthestPointOnAABB(aabb, localCenter);
                        extent.maxExtent = b3Abs(b3Sub(p, localCenter));
                    }
                    break;

                default:
                    break;
            }

            return extent;
        }

        public static float b3ComputeShapeMinExtent(B3Shape shape, Vector3 localCenter)
        {
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return shape.us.capsule.radius;

                case B3ShapeType.b3_sphereShape:
                    return shape.us.sphere.radius;

                case B3ShapeType.b3_hullShape:
                    return shape.us.hull.innerRadius;

                default:
                    return b3ComputeShapeExtent(shape, localCenter).minExtent;
            }
        }

        public static B3CastOutput b3RayCastShape(B3Shape shape, B3Transform transform, in B3RayCastInput input)
        {
            B3RayCastInput localInput = input;
            localInput.origin = b3InvTransformPoint(transform, input.origin);
            localInput.translation = b3InvRotateVector(transform.q, input.translation);

            B3CastOutput output = default;
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    output = b3RayCastCapsule(shape.us.capsule, localInput);
                    break;

                case B3ShapeType.b3_compoundShape:
                    output = b3RayCastCompound(shape.us.compound, localInput);
                    break;

                case B3ShapeType.b3_sphereShape:
                    output = b3RayCastSphere(shape.us.sphere, localInput);
                    break;

                case B3ShapeType.b3_hullShape:
                    output = b3RayCastHull(shape.us.hull, localInput);
                    break;

                case B3ShapeType.b3_meshShape:
                    output = b3RayCastMesh(shape.us.mesh, localInput);
                    break;

                case B3ShapeType.b3_heightShape:
                    output = b3RayCastHeightField(shape.us.heightField, localInput);
                    break;

                default:
                    return output;
            }

            output.point = b3TransformPoint(transform, output.point);
            output.normal = b3RotateVector(transform.q, output.normal);
            return output;
        }

        public static B3CastOutput b3ShapeCastShape(B3Shape shape, B3Transform transform, in B3ShapeCastInput input)
        {
            B3ShapeCastInput localInput = input;
            B3FixedArray128<Vector3> localPoints = default;

            localInput.proxy.count = b3MinInt(input.proxy.count, B3_MAX_HULL_VERTICES);
            for (int i = 0; i < localInput.proxy.count; ++i)
            {
                localPoints[i] = b3InvTransformPoint(transform, input.proxy.points[i]);
            }

            localInput.proxy.SetPoints(localPoints);
            localInput.translation = b3InvRotateVector(transform.q, input.translation);

            B3CastOutput output = default;
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    output = b3ShapeCastCapsule(shape.us.capsule, localInput);
                    break;

                case B3ShapeType.b3_compoundShape:
                    output = b3ShapeCastCompound(shape.us.compound, new[] { localInput });
                    break;

                case B3ShapeType.b3_heightShape:
                    output = b3ShapeCastHeightField(shape.us.heightField, localInput);
                    break;

                case B3ShapeType.b3_hullShape:
                    output = b3ShapeCastHull(shape.us.hull, localInput);
                    break;

                case B3ShapeType.b3_meshShape:
                    output = b3ShapeCastMesh(shape.us.mesh, localInput);
                    break;

                case B3ShapeType.b3_sphereShape:
                    output = b3ShapeCastSphere(shape.us.sphere, localInput);
                    break;

                default:
                    return output;
            }

            output.point = b3TransformPoint(transform, output.point);
            output.normal = b3RotateVector(transform.q, output.normal);
            return output;
        }

        public static bool b3OverlapShape(B3Shape shape, B3Transform transform, in B3ShapeProxy proxy)
        {
            B3ShapeType type = shape.type;
            switch (type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return b3OverlapCapsule(shape.us.capsule, transform, proxy);

                case B3ShapeType.b3_compoundShape:
                    return b3OverlapCompound(shape.us.compound, transform, proxy);

                case B3ShapeType.b3_heightShape:
                    return b3OverlapHeightField(shape.us.heightField, transform, proxy);

                case B3ShapeType.b3_hullShape:
                    return b3OverlapHull(shape.us.hull, transform, proxy);

                case B3ShapeType.b3_meshShape:
                    return b3OverlapMesh(shape.us.mesh, transform, proxy);

                case B3ShapeType.b3_sphereShape:
                    return b3OverlapSphere(shape.us.sphere, transform, proxy);

                default:
                    B3_ASSERT(false);
                    return false;
            }
        }

        public static int b3CollideMover(B3PlaneResult[] planes, int planeCapacity, B3Shape shape, B3Transform transform, in B3Capsule mover)
        {
            if (planeCapacity == 0)
            {
                return 0;
            }

            B3Capsule localMover = default;
            localMover.center1 = b3InvTransformPoint(transform, mover.center1);
            localMover.center2 = b3InvTransformPoint(transform, mover.center2);
            localMover.radius = mover.radius;

            int planeCount = 0;
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    planeCount = b3CollideMoverAndCapsule(ref planes[0], shape.us.capsule, localMover);
                    break;

                case B3ShapeType.b3_compoundShape:
                    planeCount = b3CollideMoverAndCompound(planes, planeCapacity, shape.us.compound, localMover);
                    break;

                case B3ShapeType.b3_sphereShape:
                    planeCount = b3CollideMoverAndSphere(ref planes[0], shape.us.sphere, localMover);
                    break;

                case B3ShapeType.b3_hullShape:
                    planeCount = b3CollideMoverAndHull(ref planes[0], shape.us.hull, localMover);
                    break;

                case B3ShapeType.b3_meshShape:
                    planeCount = b3CollideMoverAndMesh(planes, planeCapacity, shape.us.mesh, localMover);
                    break;

                case B3ShapeType.b3_heightShape:
                    planeCount = b3CollideMoverAndHeightField(planes, planeCapacity, shape.us.heightField, localMover);
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            for (int i = 0; i < planeCount; ++i)
            {
                planes[i].plane.normal = b3RotateVector(transform.q, planes[i].plane.normal);
                planes[i].point = b3TransformPoint(transform, planes[i].point);
                planes[i].materialIndex = b3ClampInt(planes[i].materialIndex, 0, shape.materialCount - 1);
            }

            return planeCount;
        }

        public static void b3CreateShapeProxy(B3World world, B3Shape shape, B3BodyType type, B3WorldTransform transform, bool forcePairCreation)
        {
            B3_ASSERT(shape.proxyKey == B3_NULL_INDEX);

            ref B3AABB fatAABB = ref world.fatAABBs.data[shape.id];
            b3UpdateShapeAABBs(shape, ref fatAABB, transform, type);

            // Create proxies in the broad-phase.
            shape.proxyKey = b3BroadPhase_CreateProxy(world.broadPhase, type, fatAABB, shape.filter.categoryBits, shape.id, forcePairCreation);
            B3_ASSERT((B3BodyType)(shape.proxyKey & 3) < B3BodyType.b3_bodyTypeCount);
        }

        public static void b3DestroyShapeProxy(B3Shape shape, B3BroadPhase bp)
        {
            if (shape.proxyKey != B3_NULL_INDEX)
            {
                b3BroadPhase_DestroyProxy(bp, shape.proxyKey);
                shape.proxyKey = B3_NULL_INDEX;
            }
        }

        public static void b3DestroyShapeAllocationForShapeChange(B3World world, B3Shape shape)
        {
            B3ShapeType type = shape.type;
            switch (type)
            {
                case B3ShapeType.b3_hullShape:
                    b3RemoveHullFromDatabase(world, shape.us.hull);
                    shape.us.hull = null;
                    break;

                default:
                    break;
            }

            if (shape.userShape != null)
            {
                world.destroyDebugShape(shape.userShape, world.userDebugShapeContext);
                shape.userShape = null;
            }
        }

        public static void b3DestroyShapeAllocations(B3World world, B3Shape shape)
        {
            b3DestroyShapeAllocationForShapeChange(world, shape);

            if (shape.materials != null)
            {
                B3_ASSERT(shape.materialCount > 0);
                b3Free(shape.materials);
                shape.materials = null;
                shape.materialCount = 0;
            }

            // Name is stored inline. Sensor data is destroyed elsewhere
        }

        public static B3ShapeProxy b3MakeShapeProxy(B3Shape shape)
        {
            switch (shape.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    return new B3ShapeProxy(b3GetCapsulePoints(shape.us.capsule), 2, shape.us.capsule.radius);

                case B3ShapeType.b3_sphereShape:
                    return new B3ShapeProxy(new ReadOnlySpan<Vector3>(in shape.us.sphere.center), 1, shape.us.sphere.radius);

                case B3ShapeType.b3_hullShape:
                    {
                        B3HullData hull = shape.us.hull;
                        ReadOnlySpan<Vector3> points = b3GetHullPoints(hull);
                        return new B3ShapeProxy(points, hull.vertexCount, 0.0f);
                    }
                    break;

                default:
                    {
                        B3_ASSERT(false);
                        return new B3ShapeProxy();
                    }
                    break;
            }
        }

        public static B3ShapeProxy b3MakeLocalProxy(in B3ShapeProxy proxy, B3Transform transform, Span<Vector3> buffer)
        {
            B3Transform invTransform = b3InvertTransform(transform);
            B3Matrix3 R = b3MakeMatrixFromQuat(invTransform.q);

            int count = b3MinInt(proxy.count, B3_MAX_HULL_VERTICES);
            for (int i = 0; i < count; ++i)
            {
                buffer[i] = b3Add(b3MulMV(R, proxy.points[i]), invTransform.p);
            }

            return new B3ShapeProxy(buffer, count, proxy.radius);
        }

        public static B3AABB b3ComputeProxyAABB(in B3ShapeProxy proxy)
        {
            ReadOnlySpan<Vector3> points = proxy.points;
            B3AABB aabb = new B3AABB { lowerBound = points[0], upperBound = points[0] };

            for (int i = 1; i < proxy.count; ++i)
            {
                aabb.lowerBound = b3Min(aabb.lowerBound, points[i]);
                aabb.upperBound = b3Max(aabb.upperBound, points[i]);
            }

            Vector3 r = new Vector3(proxy.radius, proxy.radius, proxy.radius);
            aabb.lowerBound = b3Sub(aabb.lowerBound, r);
            aabb.upperBound = b3Add(aabb.upperBound, r);
            return aabb;
        }

        /// <summary>
        /// Get the id of the body that a shape is attached to
        /// </summary>
        public static B3BodyId b3Shape_GetBody(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return b3MakeBodyId(world, shape.bodyId);
        }

        /// <summary>
        /// Get the world that owns this shape
        /// </summary>
        public static B3WorldId b3Shape_GetWorld(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            return new B3WorldId { index1 = (ushort)(shapeId.world0 + 1), generation = world.generation };
        }

        /// <summary>
        /// Set the user data for a shape
        /// </summary>
        public static void b3Shape_SetUserData(B3ShapeId shapeId, object userData)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            shape.userData = userData;
        }

        /// <summary>
        /// Get the user data for a shape. This is useful when you get a shape id
        /// from an event or query.
        /// </summary>
        public static object b3Shape_GetUserData(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return shape.userData;
        }

        /// <summary>
        /// Set the shape name.
        /// </summary>
        public static void b3Shape_SetName(B3ShapeId shapeId, string name)
        {
            B3World world = b3GetWorld(shapeId.world0);


            B3Shape shape = b3GetShape(world, shapeId);
            shape.nameId = b3AddName(world.names, name);
        }

        /// <summary>
        /// Get the shape name. Returns an empty string if the name isn't set.
        /// </summary>
        public static string b3Shape_GetName(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return b3FindNameWithDefault(world.names, shape.nameId, "");
        }

        /// <summary>
        /// Returns true if the shape is a sensor
        /// </summary>
        public static bool b3Shape_IsSensor(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return shape.sensorIndex != B3_NULL_INDEX;
        }

        /// <summary>
        /// Ray cast a shape directly. The ray runs from origin to origin + translation and the hit point
        /// comes back as a world position, so the cast stays precise far from the world origin.
        /// </summary>
        public static B3CastOutput b3Shape_RayCast(B3ShapeId shapeId, B3Pos origin, Vector3 translation)
        {
            if (B3_CHECK_INPUT(b3IsValidPosition(origin)) == false)
            {
                return new B3CastOutput();
            }
            if (B3_CHECK_INPUT(b3IsValidVec3(translation)) == false)
            {
                return new B3CastOutput();
            }

            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);

            // Re-center on the origin so the cast runs in float precision far from the world origin
            B3Transform transform = b3ToRelativeTransform(b3GetBodyTransform(world, shape.bodyId), origin);

            // The ray starts at the origin, so its origin in the re-centered frame is zero
            B3RayCastInput input = new B3RayCastInput { origin = b3Vec3_zero, translation = translation, maxFraction = 1.0f };

            // Lift the re-centered float result back to a world position
            B3CastOutput local = b3RayCastShape(shape, transform, input);
            B3CastOutput output = default;
            output.normal = local.normal;
            output.point = b3OffsetPos(origin, local.point);
            output.fraction = local.fraction;
            output.iterations = local.iterations;
            output.triangleIndex = local.triangleIndex;
            output.childIndex = local.childIndex;
            output.materialIndex = local.materialIndex;
            output.hit = local.hit;

            return output;
        }

        /// <summary>
        /// Set the mass density of a shape, usually in kg/m^3.
        /// This will optionally update the mass properties on the parent body.
        /// @see b3ShapeDef::density, b3Body_ApplyMassFromShapes
        /// </summary>
        public static void b3Shape_SetDensity(B3ShapeId shapeId, float density, bool updateBodyMass)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(density) && density >= 0.0f) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);
            if (density == shape.density)
            {
                // early return to avoid expensive function
                return;
            }

            shape.density = density;

            if (updateBodyMass == true)
            {
                B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
                b3UpdateBodyMassData(world, body);
            }
        }

        /// <summary>
        /// Get the density of a shape, usually in kg/m^3
        /// </summary>
        public static float b3Shape_GetDensity(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return shape.density;
        }

        public static void b3InvalidateContactRecycling(B3World world, B3Shape shape)
        {
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            int edgeKey = body.headContactKey;
            while (edgeKey != B3_NULL_INDEX)
            {
                int contactId = edgeKey >> 1;
                int edgeIndex = edgeKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                if (contact.shapeIdA == shape.id || contact.shapeIdB == shape.id)
                {
                    contact.flags &= ~(uint)B3ContactFlags.b3_relativeTransformValid;
                }

                edgeKey = contact.edges[edgeIndex].nextKey;
            }
        }

        /// <summary>
        /// Set the friction on a shape
        /// </summary>
        public static void b3Shape_SetFriction(B3ShapeId shapeId, float friction)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(friction) && friction >= 0.0f) == false)
            {
                return;
            }
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type != B3ShapeType.b3_compoundShape);
            b3GetShapeMaterials(shape)[0].friction = friction;
            b3InvalidateContactRecycling(world, shape);
        }

        /// <summary>
        /// Get the friction of a shape
        /// </summary>
        public static float b3Shape_GetFriction(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return b3GetShapeMaterials(shape)[0].friction;
        }

        /// <summary>
        /// Set the shape restitution (bounciness)
        /// </summary>
        public static void b3Shape_SetRestitution(B3ShapeId shapeId, float restitution)
        {
            if (B3_CHECK_INPUT(b3IsValidFloat(restitution) && restitution >= 0.0f) == false)
            {
                return;
            }
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type != B3ShapeType.b3_compoundShape);
            b3GetShapeMaterials(shape)[0].restitution = restitution;
            b3InvalidateContactRecycling(world, shape);
        }

        /// <summary>
        /// Get the shape restitution
        /// </summary>
        public static float b3Shape_GetRestitution(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return b3GetShapeMaterials(shape)[0].restitution;
        }

        /// <summary>
        /// Set the shape base surface material. Does not change per triangle materials.
        /// </summary>
        public static void b3Shape_SetSurfaceMaterial(B3ShapeId shapeId, B3SurfaceMaterial surfaceMaterial)
        {
            if (B3_CHECK_INPUT(b3IsValidMaterial(surfaceMaterial)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type != B3ShapeType.b3_compoundShape);
            b3GetShapeMaterials(shape)[0] = surfaceMaterial;
            b3InvalidateContactRecycling(world, shape);
        }

        /// <summary>
        /// Get the base shape surface material.
        /// </summary>
        public static B3SurfaceMaterial b3Shape_GetSurfaceMaterial(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return b3GetShapeMaterials(shape)[0];
        }

        /// <summary>
        /// Get the number of mesh surface materials.
        /// </summary>
        public static int b3Shape_GetMeshMaterialCount(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return shape.materialCount;
        }

        /// <summary>
        /// Set a surface material for a mesh shape.
        /// </summary>
        public static void b3Shape_SetMeshMaterial(B3ShapeId shapeId, B3SurfaceMaterial surfaceMaterial, int index)
        {
            if (B3_CHECK_INPUT(b3IsValidMaterial(surfaceMaterial)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);

            B3_ASSERT(0 <= index && index < shape.materialCount);
            B3_ASSERT(shape.type != B3ShapeType.b3_compoundShape);

            b3GetShapeMaterials(shape)[index] = surfaceMaterial;
            b3InvalidateContactRecycling(world, shape);
        }

        /// <summary>
        /// Get a surface material for a mesh shape
        /// </summary>
        public static B3SurfaceMaterial b3Shape_GetMeshSurfaceMaterial(B3ShapeId shapeId, int index)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(0 <= index && index < shape.materialCount);
            return b3GetShapeMaterials(shape)[index];
        }

        /// <summary>
        /// Get the shape filter
        /// </summary>
        public static B3Filter b3Shape_GetFilter(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return shape.filter;
        }

        public static void b3ResetProxy(B3World world, B3Shape shape, bool wakeBodies, bool destroyProxy)
        {
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);

            int shapeId = shape.id;

            // destroy all contacts associated with this shape
            int contactKey = body.headContactKey;
            while (contactKey != B3_NULL_INDEX)
            {
                int contactId = contactKey >> 1;
                int edgeIndex = contactKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);
                contactKey = contact.edges[edgeIndex].nextKey;

                if (contact.shapeIdA == shapeId || contact.shapeIdB == shapeId)
                {
                    b3DestroyContact(world, contact, wakeBodies);
                }
            }

            B3WorldTransform transform = b3GetBodyTransformQuick(world, body);
            if (shape.proxyKey != B3_NULL_INDEX)
            {
                B3BodyType proxyType = ((B3BodyType)(shape.proxyKey & 3));
                ref B3AABB fatAABB = ref world.fatAABBs.data[shapeId];
                b3UpdateShapeAABBs(shape, ref fatAABB, transform, proxyType);

                if (destroyProxy)
                {
                    b3BroadPhase_DestroyProxy(world.broadPhase, shape.proxyKey);

                    bool forcePairCreation = true;
                    shape.proxyKey = b3BroadPhase_CreateProxy(world.broadPhase, proxyType, fatAABB, shape.filter.categoryBits, shapeId, forcePairCreation);
                }
                else
                {
                    b3BroadPhase_MoveProxy(world.broadPhase, shape.proxyKey, fatAABB);
                }
            }
            else
            {
                B3BodyType proxyType = body.type;
                b3UpdateShapeAABBs(shape, ref world.fatAABBs.data[shapeId], transform, proxyType);
            }

            b3ValidateSolverSets(world);
        }

        /// <summary>
        /// Set the current filter. This is almost as expensive as recreating the shape.
        /// @see b3ShapeDef::filter
        /// @param shapeId the shape
        /// @param filter the new filter
        /// @param invokeContacts if true then the shape will have all contacts recomputed the next time
        /// step (expensive)
        /// </summary>
        public static void b3Shape_SetFilter(B3ShapeId shapeId, B3Filter filter, bool invokeContacts)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);
            if (filter.maskBits == shape.filter.maskBits && filter.categoryBits == shape.filter.categoryBits && filter.groupIndex == shape.filter.groupIndex)
            {
                return;
            }

            shape.filter = filter;

            if (invokeContacts)
            {
                world.locked = true;
                bool wakeBodies = true;

                // If the category bits change, I need to destroy the proxy because it affects the tree sorting.
                bool destroyProxy = filter.categoryBits == shape.filter.categoryBits;

                // need to wake bodies because a filter change may destroy contacts
                b3ResetProxy(world, shape, wakeBodies, destroyProxy);
                world.locked = false;
            }

            // note: this does not immediately update sensor overlaps. Instead sensor
            // overlaps are updated the next time step
        }

        /// <summary>
        /// Enable sensor events for this shape. Only applies to kinematic and dynamic bodies. Ignored for
        /// sensors.
        /// @see b3ShapeDef::isSensor
        /// </summary>
        public static void b3Shape_EnableSensorEvents(B3ShapeId shapeId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);
            shape.flags = (byte)(flag ? shape.flags | (int)B3ShapeFlags.b3_enableSensorEvents : shape.flags & ~(int)B3ShapeFlags.b3_enableSensorEvents);
        }

        /// <summary>
        /// Returns true if sensor events are enabled
        /// </summary>
        public static bool b3Shape_AreSensorEventsEnabled(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return (shape.flags & (int)B3ShapeFlags.b3_enableSensorEvents) != 0;
        }

        /// <summary>
        /// Enable contact events for this shape. Only applies to kinematic and dynamic bodies. Ignored for
        /// sensors.
        /// @see b3ShapeDef::enableContactEvents
        /// </summary>
        public static void b3Shape_EnableContactEvents(B3ShapeId shapeId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);
            shape.flags = (byte)(flag ? shape.flags | (int)B3ShapeFlags.b3_enableContactEvents : shape.flags & ~(int)B3ShapeFlags.b3_enableContactEvents);
        }

        /// <summary>
        /// Returns true if contact events are enabled
        /// </summary>
        public static bool b3Shape_AreContactEventsEnabled(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return (shape.flags & (int)B3ShapeFlags.b3_enableContactEvents) != 0;
        }

        /// <summary>
        /// Enable pre-solve contact events for this shape. Only applies to dynamic bodies. These are
        /// expensive and must be carefully handled due to multithreading. Ignored for sensors.
        /// @see b3PreSolveFcn
        /// </summary>
        public static void b3Shape_EnablePreSolveEvents(B3ShapeId shapeId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);
            shape.flags = (byte)(flag ? shape.flags | (int)B3ShapeFlags.b3_enablePreSolveEvents : shape.flags & ~(int)B3ShapeFlags.b3_enablePreSolveEvents);
        }

        /// <summary>
        /// Returns true if pre-solve events are enabled
        /// </summary>
        public static bool b3Shape_ArePreSolveEventsEnabled(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return (shape.flags & (int)B3ShapeFlags.b3_enablePreSolveEvents) != 0;
        }

        /// <summary>
        /// Enable contact hit events for this shape. Ignored for sensors.
        /// @see b3WorldDef.hitEventThreshold
        /// </summary>
        public static void b3Shape_EnableHitEvents(B3ShapeId shapeId, bool flag)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);
            shape.flags = (byte)(flag ? shape.flags | (int)B3ShapeFlags.b3_enableHitEvents : shape.flags & ~(int)B3ShapeFlags.b3_enableHitEvents);
            b3InvalidateContactRecycling(world, shape);
        }

        /// <summary>
        /// Returns true if hit events are enabled
        /// </summary>
        public static bool b3Shape_AreHitEventsEnabled(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return (shape.flags & (int)B3ShapeFlags.b3_enableHitEvents) != 0;
        }

        /// <summary>
        /// Get the type of a shape
        /// </summary>
        public static B3ShapeType b3Shape_GetType(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            return shape.type;
        }

        /// <summary>
        /// Get a copy of the shape's sphere. Asserts the type is correct.
        /// </summary>
        public static B3Sphere b3Shape_GetSphere(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type == B3ShapeType.b3_sphereShape);
            return shape.us.sphere;
        }

        /// <summary>
        /// Get a copy of the shape's capsule. Asserts the type is correct.
        /// </summary>
        public static B3Capsule b3Shape_GetCapsule(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type == B3ShapeType.b3_capsuleShape);
            return shape.us.capsule;
        }

        /// <summary>
        /// Get the shape's convex hull. Asserts the type is correct.
        /// </summary>
        public static B3HullData b3Shape_GetHull(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type == B3ShapeType.b3_hullShape);
            return shape.us.hull;
        }

        /// <summary>
        /// Get the shape's mesh. Asserts the type is correct.
        /// </summary>
        public static B3Mesh b3Shape_GetMesh(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type == B3ShapeType.b3_meshShape);
            return shape.us.mesh;
        }

        /// <summary>
        /// Get the shape's height field. Asserts the type is correct.
        /// </summary>
        public static B3HeightFieldData b3Shape_GetHeightField(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type == B3ShapeType.b3_heightShape);
            return shape.us.heightField;
        }

        /// <summary>
        /// Get the shape's compound. Asserts the type is correct.
        /// </summary>
        public static B3CompoundData b3Shape_GetCompound(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            B3Shape shape = b3GetShape(world, shapeId);
            B3_ASSERT(shape.type == B3ShapeType.b3_compoundShape);
            return shape.us.compound;
        }

        /// <summary>
        /// Allows you to change a shape to be a sphere or update the current sphere.
        /// This does not modify the mass properties.
        /// @see b3Body_ApplyMassFromShapes
        /// </summary>
        public static void b3Shape_SetSphere(B3ShapeId shapeId, in B3Sphere sphere)
        {
            if (B3_CHECK_INPUT(!Unsafe.IsNullRef(in sphere) && b3IsValidSphere(sphere)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Shape shape = b3GetShape(world, shapeId);

            b3DestroyShapeAllocationForShapeChange(world, shape);

            shape.us.sphere = sphere;
            shape.type = B3ShapeType.b3_sphereShape;
            shape.localCentroid = b3GetShapeCentroid(shape);
            shape.aabbMargin = b3ComputeShapeMargin(shape);

            // need to wake bodies so they can react to the shape change
            bool wakeBodies = true;
            bool destroyProxy = true;
            b3ResetProxy(world, shape, wakeBodies, destroyProxy);

            world.locked = false;
        }

        /// <summary>
        /// Allows you to change a shape to be a capsule or update the current capsule.
        /// This does not modify the mass properties.
        /// @see b3Body_ApplyMassFromShapes
        /// </summary>
        public static void b3Shape_SetCapsule(B3ShapeId shapeId, in B3Capsule capsule)
        {
            if (B3_CHECK_INPUT(!Unsafe.IsNullRef(in capsule) && b3IsValidCapsule(capsule)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            world.locked = true;

            B3Shape shape = b3GetShape(world, shapeId);

            b3DestroyShapeAllocationForShapeChange(world, shape);

            shape.us.capsule = capsule;
            shape.type = B3ShapeType.b3_capsuleShape;
            shape.localCentroid = b3GetShapeCentroid(shape);
            shape.aabbMargin = b3ComputeShapeMargin(shape);

            // need to wake bodies so they can react to the shape change
            bool wakeBodies = true;
            bool destroyProxy = true;
            b3ResetProxy(world, shape, wakeBodies, destroyProxy);

            world.locked = false;
        }

        /// <summary>
        /// Allows you to change a shape to be a hull or update the current hull.
        /// This does not modify the mass properties.
        /// @see b3Body_ApplyMassFromShapes
        /// </summary>
        public static void b3Shape_SetHull(B3ShapeId shapeId, B3HullData hull)
        {
            if (B3_CHECK_INPUT(hull != null) == false)
            {
                return;
            }
            B3_VALIDATE(b3IsValidHull(hull));
            if (B3_CHECK_INPUT(hull.hash != 0) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }

            world.locked = true;

            B3Shape shape = b3GetShape(world, shapeId);

            // Acquire the new hull before releasing the old so the input may safely alias
            // the shape's current shared data.
            B3HullData data = b3AddHullToDatabase(world, hull);

            // Same shared hull, avoid destroying contacts and recreating the proxy
            if (shape.type == B3ShapeType.b3_hullShape && data == shape.us.hull)
            {
                b3RemoveHullFromDatabase(world, data);
                world.locked = false;
                return;
            }


            b3DestroyShapeAllocationForShapeChange(world, shape);

            shape.us.hull = data;
            shape.type = B3ShapeType.b3_hullShape;
            shape.localCentroid = b3GetShapeCentroid(shape);
            shape.aabbMargin = b3ComputeShapeMargin(shape);

            // need to wake bodies so they can react to the shape change
            bool wakeBodies = true;
            bool destroyProxy = true;
            b3ResetProxy(world, shape, wakeBodies, destroyProxy);

            world.locked = false;
        }

        /// <summary>
        /// Allows you to change a shape to be a mesh or update the current mesh.
        /// This does not modify the mass properties.
        /// @see b3Body_ApplyMassFromShapes
        /// </summary>
        public static void b3Shape_SetMesh(B3ShapeId shapeId, B3MeshData meshData, Vector3 scale)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(scale)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(meshData != null && b3IsValidMesh(meshData)) == false)
            {
                return;
            }

            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }

            world.locked = true;


            B3Shape shape = b3GetShape(world, shapeId);

            b3DestroyShapeAllocationForShapeChange(world, shape);

            shape.us.mesh.data = meshData;
            shape.us.mesh.scale = b3SafeScale(scale);
            shape.type = B3ShapeType.b3_meshShape;
            shape.localCentroid = b3GetShapeCentroid(shape);
            shape.aabbMargin = b3ComputeShapeMargin(shape);

            // need to wake bodies so they can react to the shape change
            bool wakeBodies = true;
            bool destroyProxy = true;
            b3ResetProxy(world, shape, wakeBodies, destroyProxy);

            world.locked = false;
        }

        /// <summary>
        /// Get the maximum capacity required for retrieving all the touching contacts on a shape
        /// </summary>
        public static int b3Shape_GetContactCapacity(B3ShapeId shapeId)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return 0;
            }

            B3Shape shape = b3GetShape(world, shapeId);
            if (shape.sensorIndex != B3_NULL_INDEX)
            {
                return 0;
            }

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);

            // Conservative and fast
            return body.contactCount;
        }

        /// <summary>
        /// Get the touching contact data for a shape. The provided shapeId will be either shapeIdA or
        /// shapeIdB on the contact data.
        /// @note Box3D uses speculative collision so some contact points may be separated.
        /// @returns the number of elements filled in the provided array
        /// @warning do not ignore the return value, it specifies the valid number of elements
        /// </summary>
        public static int b3Shape_GetContactData(B3ShapeId shapeId, Span<B3ContactData> contactData, int capacity)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return 0;
            }

            B3Shape shape = b3GetShape(world, shapeId);
            if (shape.sensorIndex != B3_NULL_INDEX)
            {
                return 0;
            }

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            int contactKey = body.headContactKey;
            int index = 0;
            while (contactKey != B3_NULL_INDEX && index < capacity)
            {
                int contactId = contactKey >> 1;
                int edgeIndex = contactKey & 1;

                B3Contact contact = b3Array_Get(ref world.contacts, contactId);

                // Does contact involve this shape and is it touching?
                if ((contact.shapeIdA == shapeId.index1 - 1 || contact.shapeIdB == shapeId.index1 - 1) && (contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0)
                {
                    B3Shape shapeA = world.shapes.data[contact.shapeIdA];
                    B3Shape shapeB = world.shapes.data[contact.shapeIdB];

                    contactData[index].contactId = new B3ContactId { index1 = contact.contactId + 1, world0 = shapeId.world0, generation = contact.generation };
                    contactData[index].shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = shapeId.world0, generation = shapeA.generation };
                    contactData[index].shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = shapeId.world0, generation = shapeB.generation };
                    contactData[index].manifolds = contact.manifolds;
                    contactData[index].manifoldCount = contact.manifoldCount;
                    index += 1;
                }

                contactKey = contact.edges[edgeIndex].nextKey;
            }

            B3_ASSERT(index <= capacity);

            return index;
        }

        /// <summary>
        /// Get the maximum capacity required for retrieving all the overlapped shapes on a sensor shape.
        /// This returns 0 if the provided shape is not a sensor.
        /// @param shapeId the id of a sensor shape
        /// @returns the required capacity to get all the overlaps in b3Shape_GetSensorOverlaps
        /// </summary>
        public static int b3Shape_GetSensorCapacity(B3ShapeId shapeId)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return 0;
            }

            B3Shape shape = b3GetShape(world, shapeId);
            if (shape.sensorIndex == B3_NULL_INDEX)
            {
                return 0;
            }

            B3Sensor sensor = b3Array_Get(ref world.sensors, shape.sensorIndex);
            return sensor.overlaps2.count;
        }

        /// <summary>
        /// Get the overlap data for a sensor shape.
        /// @param shapeId the id of a sensor shape
        /// @param visitorIds a user allocated array that is filled with the overlapping shapes (visitors)
        /// @param capacity the capacity of overlappedShapes
        /// @returns the number of elements filled in the provided array
        /// @warning do not ignore the return value, it specifies the valid number of elements
        /// @warning overlaps may contain destroyed shapes so use b3Shape_IsValid to confirm each overlap
        /// </summary>
        public static int b3Shape_GetSensorData(B3ShapeId shapeId, Span<B3ShapeId> visitorIds, int capacity)
        {
            B3World world = b3GetUnlockedWorld(shapeId.world0);
            if (world == null)
            {
                return 0;
            }

            B3Shape shape = b3GetShape(world, shapeId);
            if (shape.sensorIndex == B3_NULL_INDEX)
            {
                return 0;
            }

            B3Sensor sensor = b3Array_Get(ref world.sensors, shape.sensorIndex);

            int count = b3MinInt(sensor.overlaps2.count, capacity);
            Span<B3Visitor> refs = sensor.overlaps2.data;
            for (int i = 0; i < count; ++i)
            {
                B3ShapeId visitorId = new B3ShapeId { index1 = refs[i].shapeId + 1, world0 = shapeId.world0, generation = refs[i].generation };

                visitorIds[i] = visitorId;
            }

            return count;
        }

        /// <summary>
        /// Get the current world AABB
        /// </summary>
        public static B3AABB b3Shape_GetAABB(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            if (world == null)
            {
                return new B3AABB();
            }

            B3Shape shape = b3GetShape(world, shapeId);
            return shape.aabb;
        }

        /// <summary>
        /// Compute the mass data for a shape
        /// </summary>
        public static B3MassData b3Shape_ComputeMassData(B3ShapeId shapeId)
        {
            B3World world = b3GetWorld(shapeId.world0);
            if (world == null)
            {
                return new B3MassData();
            }

            B3Shape shape = b3GetShape(world, shapeId);
            return b3ComputeShapeMass(shape);
        }

        /// <summary>
        /// Get the closest point on a shape to a target point. Target and result are in world space.
        /// </summary>
        public static Vector3 b3Shape_GetClosestPoint(B3ShapeId shapeId, Vector3 target)
        {
            B3World world = b3GetWorld(shapeId.world0);
            if (world == null)
            {
                return b3Vec3_zero;
            }

            B3Shape shape = b3GetShape(world, shapeId);
            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);
            // Low level closest point query is a documented float carve-out far from the origin
            B3Transform transform = b3ToRelativeTransform(b3GetBodyTransformQuick(world, body), b3Pos_zero);

            B3DistanceInput input = default;
            input.proxyA = b3MakeShapeProxy(shape);
            input.proxyB = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in target), 1, 0.0f);
            input.transform = b3InvMulTransforms(transform, b3Transform_identity);
            input.useRadii = true;

            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);

            // Witness point comes back in frame A, lift it back to the query frame
            return b3TransformPoint(transform, output.pointA);
        }

        /// <summary>
        /// Apply a wind force to the body for this shape using the density of air. This considers
        /// the projected area of the shape in the wind direction. This also considers
        /// the relative velocity of the shape.
        /// @param shapeId the shape id
        /// @param wind the wind velocity in world space
        /// @param drag the drag coefficient, the force that opposes the relative velocity
        /// @param lift the lift coefficient, the force that is perpendicular to the relative velocity
        /// @param maxSpeed the maximum relative speed. Speed cap is necessary for stability. Typically
        /// 10m/s or less.
        /// @param wake should this wake the body
        /// </summary>
        public static void b3Shape_ApplyWind(B3ShapeId shapeId, Vector3 wind, float drag, float lift, float maxSpeed, bool wake)
        {
            if (B3_CHECK_INPUT(b3IsValidVec3(wind)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(drag)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(lift)) == false)
            {
                return;
            }
            if (B3_CHECK_INPUT(b3IsValidFloat(maxSpeed)) == false)
            {
                return;
            }

            B3World world = b3GetWorld(shapeId.world0);
            if (world == null)
            {
                return;
            }


            B3Shape shape = b3GetShape(world, shapeId);

            B3ShapeType shapeType = shape.type;
            if (shapeType != B3ShapeType.b3_sphereShape && shapeType != B3ShapeType.b3_capsuleShape && shapeType != B3ShapeType.b3_hullShape)
            {
                return;
            }

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);

            if (body.type != B3BodyType.b3_dynamicBody)
            {
                return;
            }

            if (body.setIndex == (int)B3SetType.b3_disabledSet)
            {
                return;
            }

            if (body.setIndex >= (int)B3SetType.b3_firstSleepingSet && wake == false)
            {
                return;
            }

            if (body.setIndex != (int)B3SetType.b3_awakeSet)
            {
                // Must wake for state to exist
                b3WakeBodyWithLock(world, body);
            }

            B3_ASSERT(body.setIndex == (int)B3SetType.b3_awakeSet);

            ref B3BodySim sim = ref b3GetBodySim(world, body);
            ref B3BodyState state = ref b3GetBodyState(world, body);
            // Only the rotation is used below, so the demoted world transform is exact
            B3Transform transform = b3ToRelativeTransform(sim.transform, b3Pos_zero);

            float lengthUnits = b3GetLengthUnitsPerMeter();
            float volumeUnits = lengthUnits * lengthUnits * lengthUnits;

            float airDensity = 1.2250f / volumeUnits;

            Vector3 force = default;
            Vector3 torque = default;

            switch (shape.type)
            {
                case B3ShapeType.b3_sphereShape:
                    {
                        float radius = shape.us.sphere.radius;
                        Vector3 centroid = shape.localCentroid;
                        Vector3 lever = b3RotateVector(transform.q, b3Sub(centroid, sim.localCenter));
                        Vector3 shapeVelocity = b3Add(state.linearVelocity, b3Cross(state.angularVelocity, lever));
                        Vector3 relativeVelocity = b3MulSub(wind, drag, shapeVelocity);
                        float speed = 0.0f;
                        Vector3 direction = b3GetLengthAndNormalize(ref speed, relativeVelocity);
                        speed = b3MinFloat(speed, maxSpeed);
                        float projectedArea = B3_PI * radius * radius;
                        force = b3MulSV(0.5f * airDensity * projectedArea * speed * speed, direction);
                        torque = b3Cross(lever, force);
                    }
                    break;

                case B3ShapeType.b3_capsuleShape:
                    {
                        Vector3 centroid = shape.localCentroid;
                        Vector3 lever = b3RotateVector(transform.q, b3Sub(centroid, sim.localCenter));
                        Vector3 shapeVelocity = b3Add(state.linearVelocity, b3Cross(state.angularVelocity, lever));
                        Vector3 relativeVelocity = b3MulSub(wind, drag, shapeVelocity);
                        float speed = 0.0f;
                        Vector3 direction = b3GetLengthAndNormalize(ref speed, relativeVelocity);
                        speed = b3MinFloat(speed, maxSpeed);

                        Vector3 d = b3Sub(shape.us.capsule.center2, shape.us.capsule.center1);
                        d = b3RotateVector(transform.q, d);

                        float radius = shape.us.capsule.radius;
                        float projectedArea = B3_PI * radius * radius + 2.0f * radius * b3Length(b3Cross(d, direction));

                        // Normal that opposes the wind
                        Vector3 e = b3Normalize(d);
                        Vector3 normal = b3Sub(b3MulSV(b3Dot(direction, e), e), direction);

                        // portion of wind that is perpendicular to surface
                        Vector3 liftDirection = b3Cross(b3Cross(normal, direction), direction);

                        float forceMagnitude = 0.5f * airDensity * projectedArea * speed * speed;
                        force = b3MulSV(forceMagnitude, b3MulAdd(direction, lift, liftDirection));

                        Vector3 edgeLever = b3MulAdd(lever, radius, normal);
                        torque = b3Cross(edgeLever, force);
                    }
                    break;

                case B3ShapeType.b3_hullShape:
                    {
                        B3Matrix3 matrix = b3MakeMatrixFromQuat(transform.q);

                        int faceCount = shape.us.hull.faceCount;
                        ReadOnlySpan<Vector3> points = b3GetHullPoints(shape.us.hull);
                        ReadOnlySpan<B3HullFace> faces = b3GetHullFaces(shape.us.hull);
                        ReadOnlySpan<B3HullHalfEdge> edges = b3GetHullEdges(shape.us.hull);
                        ReadOnlySpan<B3Plane> planes = b3GetHullPlanes(shape.us.hull);

                        Vector3 linearVelocity = state.linearVelocity;
                        Vector3 angularVelocity = state.angularVelocity;
                        Vector3 localCenterOfMass = sim.localCenter;

                        for (int i = 0; i < faceCount; ++i)
                        {
                            ref readonly B3HullFace face = ref faces[i];
                            ref readonly B3HullHalfEdge edge1 = ref edges[face.edge];
                            ref readonly B3HullHalfEdge edge2 = ref edges[edge1.next];
                            ref readonly B3HullHalfEdge edge3 = ref edges[edge2.next];

                            B3_ASSERT(!Unsafe.AreSame(in edge1, in edge3));
                            B3_ASSERT(edge1.origin < shape.us.hull.vertexCount);
                            B3_ASSERT(edge2.origin < shape.us.hull.vertexCount);

                            Vector3 localPoint1 = points[edge1.origin];
                            Vector3 localPoint2 = points[edge2.origin];
                            Vector3 v1 = b3MulMV(matrix, localPoint1);
                            Vector3 v2 = b3MulMV(matrix, localPoint2);
                            Vector3 normal = b3MulMV(matrix, planes[i].normal);

                            do
                            {
                                B3_ASSERT(edge3.origin < shape.us.hull.vertexCount);
                                Vector3 localPoint3 = points[edge3.origin];
                                Vector3 v3 = b3MulMV(matrix, localPoint3);

                                // Triangle center
                                Vector3 localCenter = b3MulSV(0.333333f, b3Add(localPoint1, b3Add(localPoint2, localPoint3)));

                                // Lever arm from center of mass to triangle center in world space
                                Vector3 lever = b3MulMV(matrix, b3Sub(localCenter, localCenterOfMass));

                                // Velocity of the triangle center in world space
                                Vector3 centerVelocity = b3Add(linearVelocity, b3Cross(angularVelocity, lever));

                                Vector3 relativeVelocity = b3MulSub(wind, drag, centerVelocity);
                                float speed = 0.0f;
                                Vector3 direction = b3GetLengthAndNormalize(ref speed, relativeVelocity);

                                // Check for back-side
                                if (b3Dot(normal, direction) < -FLT_EPSILON)
                                {
                                    float projectedArea = -0.5f * b3Dot(b3Cross(b3Sub(v2, v1), b3Sub(v3, v1)), direction);
                                    B3_VALIDATE(projectedArea >= -1.1920929e-07f);

                                    Vector3 liftDirection = b3Cross(b3Cross(normal, direction), direction);

                                    speed = b3MinFloat(speed, maxSpeed);

                                    float forceMagnitude = 0.5f * airDensity * projectedArea * speed * speed;
                                    Vector3 deltaForce = b3MulSV(forceMagnitude, b3MulAdd(direction, lift, liftDirection));
                                    Vector3 deltaTorque = b3Cross(lever, deltaForce);

                                    force = b3Add(force, deltaForce);
                                    torque = b3Add(torque, deltaTorque);
                                }

                                edge2 = ref edge3;
                                edge3 = ref edges[edge3.next];
                                v2 = v3;
                                localPoint2 = localPoint3;
                            }
                            while (!Unsafe.AreSame(in edge1, in edge3));
                        }
                    }
                    break;

                default:
                    break;
            }

            sim.force = b3Add(sim.force, force);
            sim.torque = b3Add(sim.torque, torque);
        }

        public static bool b3MeshTimeOfImpactFcn(Vector3 a, Vector3 b, Vector3 c, int triangleIndex, object context)
        {
            B3MeshImpactContext toiContext = (B3MeshImpactContext)context;

            // Early out for parallel movement
            Vector3 c1 = toiContext.meshLocalCentroidB1;
            Vector3 c2 = toiContext.meshLocalCentroidB2;

            Vector3 n = b3Normalize(b3Cross(b3Sub(b, a), b3Sub(c, a)));
            float offset1 = b3Dot(n, b3Sub(c1, a));
            float offset2 = b3Dot(n, b3Sub(c2, a));

            if (offset1 < 0.0f)
            {
                // Started behind or finished in front
                return true;
            }

            if (toiContext.isSensor == false && offset1 - offset2 < toiContext.fallbackRadius && offset2 > toiContext.fallbackRadius)
            {
                // Finished in front
                return true;
            }

            Span<Vector3> triangle = [a, b, c];
            toiContext.toiInput.proxyA.SetPoints(triangle);
            toiContext.toiInput.proxyA.count = 3;

            B3TOIOutput output = b3TimeOfImpact(toiContext.toiInput);

            // It is possible for a hit at fraction == 0

            if (0.0f < output.fraction && output.fraction < toiContext.toiInput.maxFraction)
            {
                toiContext.toiOutput = output;
                toiContext.toiInput.maxFraction = output.fraction;
            }
            else if (0.0f == output.fraction)
            {
                // fallback to TOI of a small circle around the fast shape centroid
                B3TOIInput fallbackInput = toiContext.toiInput;
                fallbackInput.proxyB = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in toiContext.localCentroidB), 1, toiContext.fallbackRadius + B3_LINEAR_SLOP);
                output = b3TimeOfImpact(fallbackInput);

                if (0.0f < output.fraction && output.fraction < toiContext.toiInput.maxFraction)
                {
                    toiContext.toiOutput = output;
                    toiContext.toiInput.maxFraction = output.fraction;
                    toiContext.toiOutput.usedFallback = true;
                }
            }

            // Continue the query
            return true;
        }

        /// <summary>
        /// Implements b3CompoundQueryFcn
        /// </summary>
        public static bool b3CompoundTimeOfImpactFcn(B3CompoundData compound, int childIndex, object context)
        {
            B3CompoundImpactContext toiContext = (B3CompoundImpactContext)context;

            B3ChildShape child = b3GetCompoundChild(compound, childIndex);

            B3TOIOutput output = default;
            toiContext.toiInput.sweepA = b3MakeCompoundChildSweep(toiContext.compoundTransform, child.transform);

            switch (child.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    {
                        toiContext.toiInput.proxyA.SetPoints(b3GetCapsulePoints(child.capsule));
                        toiContext.toiInput.proxyA.count = 2;
                        toiContext.toiInput.proxyA.radius = child.capsule.radius;
                        output = b3TimeOfImpact(toiContext.toiInput);
                    }
                    break;

                case B3ShapeType.b3_hullShape:
                    {
                        toiContext.toiInput.proxyA.SetPoints(b3GetHullPoints(child.hull));
                        toiContext.toiInput.proxyA.count = child.hull.vertexCount;
                        toiContext.toiInput.proxyA.radius = 0.0f;
                        output = b3TimeOfImpact(toiContext.toiInput);
                    }
                    break;

                case B3ShapeType.b3_meshShape:
                    {
                        B3MeshImpactContext meshContext = new B3MeshImpactContext();
                        meshContext.toiInput = toiContext.toiInput;
                        meshContext.isSensor = false;
                        meshContext.localCentroidB = toiContext.localCentroidB;
                        meshContext.fallbackRadius = toiContext.fallbackRadius;

                        B3Transform meshWorldTransform = b3MulTransforms(toiContext.compoundTransform, child.transform);

                        ref readonly B3Sweep sweepB = ref toiContext.toiInput.sweepB;
                        B3Transform xfB1 = new B3Transform { p = b3Sub(sweepB.c1, b3RotateVector(sweepB.q1, sweepB.localCenter)), q = sweepB.q1 };

                        B3Transform xfB2 = new B3Transform { p = b3Sub(sweepB.c2, b3RotateVector(sweepB.q2, sweepB.localCenter)), q = sweepB.q2 };

                        meshContext.meshLocalCentroidB1 = b3InvTransformPoint(meshWorldTransform, b3TransformPoint(xfB1, meshContext.localCentroidB));
                        meshContext.meshLocalCentroidB2 = b3InvTransformPoint(meshWorldTransform, b3TransformPoint(xfB2, meshContext.localCentroidB));

                        // Bounds local to mesh
                        B3AABB localBounds = b3AABB_Transform(b3InvertTransform(child.transform), toiContext.localSweepBoundsB);

                        b3QueryMesh(child.mesh, localBounds, b3MeshTimeOfImpactFcn, meshContext);

                        output = meshContext.toiOutput;
                    }
                    break;

                case B3ShapeType.b3_sphereShape:
                    {
                        toiContext.toiInput.proxyA.SetPoints(new Span<Vector3>(ref child.sphere.center));
                        toiContext.toiInput.proxyA.count = 1;
                        toiContext.toiInput.proxyA.radius = child.sphere.radius;
                        output = b3TimeOfImpact(toiContext.toiInput);
                    }
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            if (0.0f < output.fraction && output.fraction < toiContext.toiInput.maxFraction)
            {
                toiContext.toiOutput = output;
                toiContext.toiInput.maxFraction = output.fraction;
            }

            // Clear this to be safe
            toiContext.toiInput.proxyA = new B3ShapeProxy();

            // Continue the query
            return true;
        }

        public static B3TOIOutput b3ShapeTimeOfImpact(B3Shape shapeA, B3Shape shapeB, ref B3Sweep sweepA, ref B3Sweep sweepB, float maxFraction)
        {
            bool isSensor = shapeA.sensorIndex != B3_NULL_INDEX;

            B3ShapeType typeA = shapeA.type;
            if (typeA == B3ShapeType.b3_compoundShape)
            {
                // todo implement b3CompoundTimeOfImpact
                B3CompoundImpactContext context = new B3CompoundImpactContext();
                context.toiInput.proxyB = b3MakeShapeProxy(shapeB);
                context.toiInput.sweepB = sweepB;
                context.toiInput.maxFraction = maxFraction;

                context.compoundTransform = new B3Transform { p = sweepA.c1, q = sweepA.q1 };

                Vector3 localCentroidB = b3GetShapeCentroid(shapeB);
                context.localCentroidB = localCentroidB;

                float minExtent = b3ComputeShapeMinExtent(shapeB, context.localCentroidB);
                context.fallbackRadius = b3MaxFloat(0.75f * minExtent, B3_SPECULATIVE_DISTANCE);

                // Swept bounds of shapeB
                B3AABB bounds = b3ComputeSweptShapeAABB(shapeB, sweepB, maxFraction);

                // Bounds local to mesh
                B3AABB localBounds = b3AABB_Transform(b3InvertTransform(context.compoundTransform), bounds);
                context.localSweepBoundsB = localBounds;

                b3QueryCompound(shapeA.us.compound, localBounds, b3CompoundTimeOfImpactFcn, context);

                return context.toiOutput;
            }

            if (typeA == B3ShapeType.b3_heightShape || typeA == B3ShapeType.b3_meshShape)
            {
                // todo implement b3MeshTimeOfImpact and b3HeightFieldTimeOfImpact
                // Note: assuming mesh is static

                B3MeshImpactContext context = new B3MeshImpactContext();
                context.toiInput.sweepA = sweepA;
                context.toiInput.proxyA.count = 3;
                context.toiInput.proxyB = b3MakeShapeProxy(shapeB);
                context.toiInput.sweepB = sweepB;
                context.toiInput.maxFraction = maxFraction;
                context.isSensor = isSensor;

                Vector3 localCentroidB = b3GetShapeCentroid(shapeB);
                context.localCentroidB = localCentroidB;

                // Assume mesh is static
                B3Transform xfA = new B3Transform { p = b3Sub(sweepA.c1, b3RotateVector(sweepA.q1, sweepA.localCenter)), q = sweepA.q1 };

                B3Transform xfB1 = new B3Transform { p = b3Sub(sweepB.c1, b3RotateVector(sweepB.q1, sweepB.localCenter)), q = sweepB.q1 };

                B3Transform xfB2 = new B3Transform { p = b3Sub(sweepB.c2, b3RotateVector(sweepB.q2, sweepB.localCenter)), q = sweepB.q2 };

                context.meshLocalCentroidB1 = b3InvTransformPoint(xfA, b3TransformPoint(xfB1, localCentroidB));
                context.meshLocalCentroidB2 = b3InvTransformPoint(xfA, b3TransformPoint(xfB2, localCentroidB));

                float minExtent = b3ComputeShapeMinExtent(shapeB, context.localCentroidB);
                context.fallbackRadius = b3MaxFloat(0.5f * minExtent, B3_LINEAR_SLOP);

                // Swept bounds of shapeB
                // todo pass in xfA to get local bounds directly
                B3AABB bounds = b3ComputeSweptShapeAABB(shapeB, sweepB, maxFraction);

                // Bounds local to mesh
                B3AABB localBounds = b3AABB_Transform(b3InvertTransform(xfA), bounds);

                if (typeA == B3ShapeType.b3_meshShape)
                {
                    b3QueryMesh(shapeA.us.mesh, localBounds, b3MeshTimeOfImpactFcn, context);
                }
                else if (typeA == B3ShapeType.b3_heightShape)
                {
                    b3QueryHeightField(shapeA.us.heightField, localBounds, b3MeshTimeOfImpactFcn, context);
                }

                return context.toiOutput;
            }

            B3_ASSERT(shapeB.type != B3ShapeType.b3_compoundShape && shapeB.type != B3ShapeType.b3_meshShape && shapeB.type != B3ShapeType.b3_heightShape);

            B3TOIInput input = default;
            input.proxyA = b3MakeShapeProxy(shapeA);
            input.proxyB = b3MakeShapeProxy(shapeB);
            input.sweepA = sweepA;
            input.sweepB = sweepB;
            input.maxFraction = maxFraction;

            B3TOIOutput output = b3TimeOfImpact(input);

            // todo I'm not sure this is worth it for convex vs convex.

            // fallback to TOI of a small circle around the fast shape centroid

            return output;
        }

        /// <summary>
        /// Resolve the user material id for a hit point on the given shape. Mesh/heightfield shapes
        /// use the manifold-point triangleIndex to pick a per-triangle material. Compound shapes use
        /// the contact's childIndex to find the participating child, then for a mesh child apply the
        /// child's materialIndices indirection on top of the per-triangle index. Convex shapes fall
        /// back to materials[0]. childIndex is unused for non-compound shapes.
        /// </summary>
        public static ulong b3GetShapeUserMaterialId(B3Shape shape, int childIndex, int triangleIndex)
        {
            if (shape.materialCount == 0)
            {
                return 0;
            }

            int materialIndex = 0;
            if (shape.type == B3ShapeType.b3_meshShape)
            {
                ReadOnlySpan<byte> indices = b3GetMeshMaterialIndices(shape.us.mesh.data);
                if (!indices.IsEmpty)
                {
                    materialIndex = indices[triangleIndex];
                }
            }
            else if (shape.type == B3ShapeType.b3_heightShape)
            {
                materialIndex = b3GetHeightFieldMaterial(shape.us.heightField, triangleIndex);
            }
            else if (shape.type == B3ShapeType.b3_compoundShape)
            {
                B3ChildShape child = b3GetCompoundChild(shape.us.compound, childIndex);
                if (child.type == B3ShapeType.b3_meshShape)
                {
                    ReadOnlySpan<byte> indices = b3GetMeshMaterialIndices(child.mesh.data);
                    int meshMaterialIndex = !indices.IsEmpty ? indices[triangleIndex] : 0;
                    B3_ASSERT(0 <= meshMaterialIndex && meshMaterialIndex < child.materialCount);
                    materialIndex = child.materialIndices[meshMaterialIndex];
                }
                else
                {
                    materialIndex = child.materialIndices[0];
                }
            }

            materialIndex = b3ClampInt(materialIndex, 0, shape.materialCount - 1);
            return b3GetShapeMaterials(shape)[materialIndex].userMaterialId;
        }
    }
}
