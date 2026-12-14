// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3Capsules;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3Hulls;
using static Box3D.NET.B3Maps;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Meshes;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3Spheres;

namespace Box3D.NET
{
    public static class B3Compounds
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3TreeView b3GetCompoundTreeView(B3CompoundData compound)
        {
            B3TreeView view = new B3TreeView { nodes = compound.nodes };
            return view;
        }

        /// <summary>
        /// Access the compound material array.
        /// </summary>
        public static B3SurfaceMaterial[] b3GetCompoundMaterials(B3CompoundData compound)
        {
            if (compound.materials == null)
            {
                return null;
            }

            return compound.materials;
        }

        /// <summary>
        /// Access a child capsule by index.
        /// </summary>
        public static B3CompoundCapsule b3GetCompoundCapsule(B3CompoundData compound, int index)
        {
            B3_ASSERT(0 <= index && index < compound.capsuleCount);

            B3CompoundCapsule result = default;
            B3CompoundCapsule[] capsules = compound.capsules;
            return capsules[index];
        }

        /// <summary>
        /// Access a child hull by index.
        /// </summary>
        public static B3CompoundHull b3GetCompoundHull(B3CompoundData compound, int index)
        {
            B3_ASSERT(0 <= index && index < compound.hullCount);

            B3CompoundHull result = default;
            B3HullInstance[] hullInstances = compound.hulls;
            uint hullOffset = hullInstances[index].hullOffset;
            result.hull = compound.sharedHulls[hullOffset];
            result.transform = hullInstances[index].transform;
            result.materialIndex = hullInstances[index].materialIndex;
            return result;
        }

        /// <summary>
        /// Access a child mesh by index.
        /// </summary>
        public static B3CompoundMesh b3GetCompoundMesh(B3CompoundData compound, int index)
        {
            B3_ASSERT(0 <= index && index < compound.meshCount);

            B3CompoundMesh result = default;
            B3MeshInstance[] meshInstances = compound.meshes;
            uint meshOffset = meshInstances[index].meshOffset;
            result.meshData = compound.sharedMeshes[meshOffset];
            result.transform = meshInstances[index].transform;
            result.scale = meshInstances[index].scale;
            result.materialIndices = new B3Slice<ushort>(compound.meshMaterials, (int)meshInstances[index].materialOffset);
            result.materialCount = (int)meshInstances[index].materialCount;
            return result;
        }

        /// <summary>
        /// Access a child sphere by index.
        /// </summary>
        public static B3CompoundSphere b3GetCompoundSphere(B3CompoundData compound, int index)
        {
            B3_ASSERT(0 <= index && index < compound.sphereCount);

            B3CompoundSphere result = default;
            B3CompoundSphere[] spheres = compound.spheres;
            return spheres[index];
        }

        /// <summary>
        /// Get a child shape of a compound.
        /// </summary>
        public static B3ChildShape b3GetCompoundChild(B3CompoundData compound, int childIndex)
        {
            // Capsule?
            if (0 <= childIndex && childIndex < compound.capsuleCount)
            {
                B3CompoundCapsule[] capsules = compound.capsules;
                return new B3ChildShape
                {
                    capsule = capsules[childIndex].capsule,
                    transform = b3Transform_identity,
                    materialIndices = new B3Slice<ushort>(compound.capsuleMaterials, childIndex),
                    materialCount = 1,
                    type = B3ShapeType.b3_capsuleShape,
                };
            }
            childIndex -= compound.capsuleCount;

            // Hull?
            if (0 <= childIndex && childIndex < compound.hullCount)
            {
                B3HullInstance[] hullInstances = compound.hulls;
                uint hullOffset = hullInstances[childIndex].hullOffset;
                return new B3ChildShape
                {
                    hull = compound.sharedHulls[hullOffset],
                    transform = hullInstances[childIndex].transform,
                    materialIndices = new B3Slice<ushort>(compound.hullMaterials, childIndex),
                    materialCount = 1,
                    type = B3ShapeType.b3_hullShape,
                };
            }
            childIndex -= compound.hullCount;

            // Mesh?
            if (0 <= childIndex && childIndex < compound.meshCount)
            {
                B3CompoundMesh compoundMesh = b3GetCompoundMesh(compound, childIndex);

                return new B3ChildShape
                {
                    mesh = new B3Mesh { data = compoundMesh.meshData, scale = compoundMesh.scale },
                    transform = compoundMesh.transform,
                    materialIndices = compoundMesh.materialIndices,
                    materialCount = compoundMesh.materialCount,
                    type = B3ShapeType.b3_meshShape,
                };
            }
            childIndex -= compound.meshCount;

            B3_ASSERT(0 <= childIndex && childIndex < compound.sphereCount);

            // Sphere?
            {
                B3CompoundSphere[] spheres = compound.spheres;
                return new B3ChildShape
                {
                    sphere = spheres[childIndex].sphere,
                    transform = b3Transform_identity,
                    materialIndices = new B3Slice<ushort>(compound.sphereMaterials, childIndex),
                    materialCount = 1,
                    type = B3ShapeType.b3_sphereShape,
                };
            }
        }

        /// <summary>
        /// Create a compound shape. All input data in the definition is cloned into the resulting compound.
        /// </summary>
        public static B3CompoundData b3CreateCompound(in B3CompoundDef def)
        {
            int convexCount = def.capsuleCount + def.hullCount + def.sphereCount;
            int shapeCount = convexCount + def.meshCount;

            if (shapeCount >= B3_MAX_CHILD_SHAPES)
            {
                B3_ASSERT(false);
                return null;
            }

            B3DynamicTree tree = b3DynamicTree_Create(shapeCount);

            int childIndex = 0;

            // Instances
            int capsuleCount = def.capsuleCount;
            Span<B3CompoundCapsule> capsuleInstances = b3Alloc<B3CompoundCapsule>(capsuleCount);
            int hullCount = def.hullCount;
            Span<B3HullInstance> hullInstances = b3Alloc<B3HullInstance>(hullCount);
            int meshCount = def.meshCount;
            Span<B3MeshInstance> meshInstances = b3Alloc<B3MeshInstance>(meshCount);
            int sphereCount = def.sphereCount;
            Span<B3CompoundSphere> sphereInstances = b3Alloc<B3CompoundSphere>(sphereCount);

            // Determine material capacity.
            int materialCapacity = convexCount;
            for (int i = 0; i < def.meshCount; ++i)
            {
                B3_ASSERT(def.meshes[i].materialCount > 0);
                materialCapacity += def.meshes[i].materialCount;
            }

            // Material map for convex material sharing. Mesh materials are not shared for simplicity.
            B3MaterialMap materialMap = new B3MaterialMap();
            b3MaterialMap_init(materialMap);
            b3MaterialMap_reserve(materialMap, (ulong)materialCapacity);
            Span<B3SurfaceMaterial> materials = b3Alloc<B3SurfaceMaterial>(materialCapacity);
            int materialCount = 0;

            int meshMaterialTotal = materialCapacity - convexCount;
            Span<ushort> meshMaterialStaging = b3Alloc<ushort>(meshMaterialTotal);
            int meshMaterialCursor = 0;

            for (int i = 0; i < def.capsuleCount; ++i)
            {
                ref readonly B3CompoundCapsuleDef capsuleDef = ref def.capsules[i];
                capsuleInstances[i].capsule = capsuleDef.capsule;

                // Look for an existing material.
                var materialItr = b3MaterialMap_get_or_insert(materialMap, capsuleDef.material, materialCount);

                // Get the shared material index.
                int materialIndex = materialItr.data.val;
                capsuleInstances[i].materialIndex = (ushort)materialIndex;

                // Is this a new material?
                if (materialIndex == materialCount)
                {
                    materials[materialIndex] = capsuleDef.material;
                    materialCount += 1;
                }

                B3AABB aabb = b3ComputeCapsuleAABB(capsuleDef.capsule, b3Transform_identity);
                b3DynamicTree_CreateProxy(tree, aabb, ~0ul, (ulong)childIndex);
                childIndex += 1;
            }

            // Hulls
            Span<B3SharedHull> sharedHulls = b3Alloc<B3SharedHull>(hullCount);
            int sharedHullCount = 0;

            if (hullCount > 0)
            {
                B3HullMap hullMap = new B3HullMap();
                b3HullMap_init(hullMap);
                b3HullMap_reserve(hullMap, (ulong)hullCount);

                for (int i = 0; i < hullCount; ++i)
                {
                    ref readonly B3CompoundHullDef hullDef = ref def.hulls[i];
                    B3HullData hull = hullDef.hull;
                    B3AABB aabb = b3ComputeHullAABB(hull, hullDef.transform);
                    b3DynamicTree_CreateProxy(tree, aabb, ~0ul, (ulong)childIndex);
                    childIndex += 1;

                    // Look for an existing material.
                    var materialItr = b3MaterialMap_get_or_insert(materialMap, hullDef.material, materialCount);

                    // Get the shared material index.
                    int materialIndex = materialItr.data.val;
                    hullInstances[i].materialIndex = (ushort)materialIndex;

                    // Is this a new material?
                    if (materialIndex == materialCount)
                    {
                        materials[materialIndex] = hullDef.material;
                        materialCount += 1;
                    }

                    hullInstances[i].transform = hullDef.transform;

                    // Look for an existing matching hull
                    var itr = b3HullMap_get_or_insert(hullMap, hull, sharedHullCount);

                    // Get the unique index for this hull
                    int sharedHullIndex = itr.data.val;

                    // The offset isn't known yet, so store the index of the shared hull
                    hullInstances[i].hullOffset = (uint)sharedHullIndex;

                    // Is this a new hull?
                    if (sharedHullIndex == sharedHullCount)
                    {
                        // Create a shared hull. The offset is determined below.
                        sharedHulls[sharedHullIndex].hull = hull;
                        sharedHulls[sharedHullIndex].hullOffset = B3_NULL_INDEX;
                        sharedHullCount += 1;
                    }
                }

                b3HullMap_cleanup(hullMap);
            }

            // Meshes
            Span<B3SharedMesh> sharedMeshes = b3Alloc<B3SharedMesh>(meshCount);
            int sharedMeshCount = 0;

            if (meshCount > 0)
            {
                B3MeshMap meshMap = new B3MeshMap();
                b3MeshMap_init(meshMap);
                b3MeshMap_reserve(meshMap, (ulong)meshCount);

                for (int i = 0; i < meshCount; ++i)
                {
                    ref readonly B3CompoundMeshDef meshDef = ref def.meshes[i];

                    B3MeshData meshData = meshDef.meshData;
                    B3AABB aabb = b3ComputeMeshAABB(meshData, meshDef.transform, meshDef.scale);
                    b3DynamicTree_CreateProxy(tree, aabb, ~0ul, (ulong)childIndex);
                    childIndex += 1;

                    // No effort to share mesh materials. It would be easier to do if the number of materials was limited.
                    B3_ASSERT(meshData.materialCount == meshDef.materialCount);

                    int meshMaterialStart = meshMaterialCursor;

                    for (int j = 0; j < meshDef.materialCount; ++j)
                    {
                        // Look for an existing material.
                        var materialItr = b3MaterialMap_get_or_insert(materialMap, meshDef.materials[j], materialCount);

                        // Get the shared material index.
                        int materialIndex = materialItr.data.val;
                        meshMaterialStaging[meshMaterialCursor] = (ushort)materialIndex;
                        meshMaterialCursor += 1;

                        // Is this a new material?
                        if (materialIndex == materialCount)
                        {
                            materials[materialIndex] = meshDef.materials[j];
                            materialCount += 1;
                        }
                    }

                    // Look for an existing matching mesh.
                    var itr = b3MeshMap_get_or_insert(meshMap, meshData, sharedMeshCount);

                    // Get the shared mesh index.
                    int sharedMeshIndex = itr.data.val;

                    // Create mesh instance.
                    meshInstances[i].transform = def.meshes[i].transform;
                    meshInstances[i].scale = def.meshes[i].scale;

                    meshInstances[i].materialOffset = (uint)meshMaterialStart;
                    meshInstances[i].materialCount = (uint)meshDef.materialCount;

                    // The offset isn't known yet, so store the index of the shared mesh.
                    meshInstances[i].meshOffset = (uint)sharedMeshIndex;

                    // Is this a new mesh?
                    if (sharedMeshIndex == sharedMeshCount)
                    {
                        // Create a shared mesh. The offset is determined below.
                        sharedMeshes[sharedMeshIndex].meshData = meshData;
                        sharedMeshes[sharedMeshIndex].meshOffset = B3_NULL_INDEX;
                        sharedMeshCount += 1;
                    }
                }

                b3MeshMap_cleanup(meshMap);
            }

            // Spheres
            for (int i = 0; i < def.sphereCount; ++i)
            {
                ref readonly B3CompoundSphereDef sphereDef = ref def.spheres[i];
                sphereInstances[i].sphere = sphereDef.sphere;

                // Look for an existing material.
                var materialItr = b3MaterialMap_get_or_insert(materialMap, sphereDef.material, materialCount);

                // Get the shared material index.
                int materialIndex = materialItr.data.val;
                sphereInstances[i].materialIndex = (ushort)materialIndex;

                // Is this a new material?
                if (materialIndex == materialCount)
                {
                    materials[materialIndex] = sphereDef.material;
                    materialCount += 1;
                }

                B3AABB aabb = b3ComputeSphereAABB(sphereDef.sphere, b3Transform_identity);
                b3DynamicTree_CreateProxy(tree, aabb, ~0ul, (ulong)childIndex);
                childIndex += 1;
            }

            B3_ASSERT(materialCount <= materialCapacity);
            B3_ASSERT(materialCount <= 65535);
            B3_ASSERT(tree.proxyCount > 0);

            b3DynamicTree_Rebuild(tree, true);

            // Tree nodes. The rebuild is dense, so only the live nodes travel.
            B3CompoundData compound = new B3CompoundData();
            compound.version = B3_COMPOUND_VERSION;
            compound.bounds = b3DynamicTree_GetRootBounds(tree);
            compound.treeHeight = b3DynamicTree_GetHeight(tree);
            compound.nodeCount = tree.nodeEnd;
            compound.materialCount = materialCount;
            compound.capsuleCount = capsuleCount;
            compound.hullCount = hullCount;
            compound.meshCount = meshCount;
            compound.sphereCount = sphereCount;

            // Tree nodes
            compound.nodes = new B3TreeNode[tree.nodeEnd];
            b3MemCpy(compound.nodes, tree.nodes, tree.nodeEnd);

            // Materials
            B3_ASSERT(materialCount > 0);
            B3SurfaceMaterial[] destinationMaterials = new B3SurfaceMaterial[materialCount];
            compound.materials = destinationMaterials;
            if (!materials.IsEmpty)
            {
                b3MemCpy<B3SurfaceMaterial>(destinationMaterials, materials, materialCount);
            }

            // Capsules
            if (def.capsuleCount > 0)
            {
                B3CompoundCapsule[] capsules = new B3CompoundCapsule[capsuleCount];
                compound.capsules = capsules;
                compound.capsuleMaterials = new ushort[capsuleCount];
                for (int i = 0; i < capsuleCount; ++i)
                {
                    compound.capsuleMaterials[i] = capsuleInstances[i].materialIndex;
                }

                b3MemCpy<B3CompoundCapsule>(capsules, capsuleInstances, capsuleCount);
            }

            // Hulls
            if (hullCount > 0)
            {
                B3HullInstance[] destinationHullInstances = new B3HullInstance[hullCount];
                compound.hulls = destinationHullInstances;
                compound.hullMaterials = new ushort[hullCount];
                for (int i = 0; i < hullCount; ++i)
                {
                    compound.hullMaterials[i] = hullInstances[i].materialIndex;
                }

                b3MemCpy<B3HullInstance>(destinationHullInstances, hullInstances, hullCount);
            }

            compound.sharedHulls = new B3HullData[sharedHullCount];
            for (int i = 0; i < sharedHullCount; ++i)
            {
                compound.sharedHulls[i] = b3CopyHull(sharedHulls[i].hull);
            }

            compound.sharedHullCount = sharedHullCount;

            // Meshes
            if (meshCount > 0)
            {
                B3MeshInstance[] destinationMeshInstances = new B3MeshInstance[meshCount];
                compound.meshes = destinationMeshInstances;
                b3MemCpy<B3MeshInstance>(destinationMeshInstances, meshInstances, meshCount);
            }

            if (meshMaterialTotal > 0)
            {
                ushort[] destinationMeshMaterials = new ushort[meshMaterialTotal];
                compound.meshMaterials = destinationMeshMaterials;
                b3MemCpy<ushort>(destinationMeshMaterials, meshMaterialStaging, meshMaterialTotal);
            }

            // Meshes are immutable, so they are shared instead of copied.
            compound.sharedMeshes = new B3MeshData[sharedMeshCount];
            for (int i = 0; i < sharedMeshCount; ++i)
            {
                compound.sharedMeshes[i] = sharedMeshes[i].meshData;
            }

            compound.sharedMeshCount = sharedMeshCount;

            // Spheres
            if (def.sphereCount > 0)
            {
                B3CompoundSphere[] spheres = new B3CompoundSphere[sphereCount];
                compound.spheres = spheres;
                compound.sphereMaterials = new ushort[sphereCount];
                for (int i = 0; i < sphereCount; ++i)
                {
                    compound.sphereMaterials[i] = sphereInstances[i].materialIndex;
                }

                b3MemCpy<B3CompoundSphere>(spheres, sphereInstances, sphereCount);
            }

            b3MaterialMap_cleanup(materialMap);
            b3Free(sharedHulls);
            b3Free(sharedMeshes);
            b3Free(capsuleInstances);
            b3Free(hullInstances);
            b3Free(meshInstances);
            b3Free(sphereInstances);
            b3Free(materials);
            b3Free(meshMaterialStaging);
            b3DynamicTree_Destroy(tree);

            return compound;
        }

        /// <summary>
        /// Destroy a compound shape.
        /// </summary>
        public static void b3DestroyCompound(B3CompoundData compound)
        {
            b3Free(compound);
        }

        /// <summary>
        /// Compute the bounding box of a compound
        /// </summary>
        public static B3AABB b3ComputeCompoundAABB(B3CompoundData shape, B3Transform transform)
        {
            return b3AABB_Transform(transform, shape.bounds);
        }

        public static bool b3CompoundOverlapCallback(int proxyId, ulong userData, object context)
        {
            int childIndex = (int)userData;
            B3CompoundOverlapContext overlapContext = (B3CompoundOverlapContext)context;
            B3ChildShape child = b3GetCompoundChild(overlapContext.compound, childIndex);

            bool overlap = false;
            switch (child.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    overlap = b3OverlapCapsule(child.capsule, child.transform, overlapContext.proxy);
                    break;

                case B3ShapeType.b3_hullShape:
                    overlap = b3OverlapHull(child.hull, child.transform, overlapContext.proxy);
                    break;

                case B3ShapeType.b3_meshShape:
                    overlap = b3OverlapMesh(child.mesh, child.transform, overlapContext.proxy);
                    break;

                case B3ShapeType.b3_sphereShape:
                    overlap = b3OverlapSphere(child.sphere, child.transform, overlapContext.proxy);
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            if (overlap)
            {
                // Done
                overlapContext.overlap = true;
                return false;
            }

            // Continue the query if there is no overlap
            return true;
        }

        /// <summary>
        /// Overlap shape versus compound
        /// </summary>
        public static bool b3OverlapCompound(B3CompoundData shape, B3Transform shapeTransform, in B3ShapeProxy proxy)
        {
            B3_ASSERT(0 < proxy.count && proxy.count <= B3_MAX_HULL_VERTICES);

            // Use local proxy.
            B3FixedArray128<Vector3> buffer = default;
            B3CompoundOverlapContext context = new B3CompoundOverlapContext { compound = shape, proxy = b3MakeLocalProxy(proxy, shapeTransform, buffer) };

            B3AABB aabb = b3ComputeProxyAABB(context.proxy);

            // This query must be in the compound frame.
            B3TreeView view = b3GetCompoundTreeView(shape);
            b3TreeView_Query(view, aabb, ~0ul, false, b3CompoundOverlapCallback, context);

            return context.overlap;
        }

        public static float b3CompoundRayCastCallback(in B3RayCastInput input, int proxyId, ulong userData, object context)
        {
            B3CompoundCastContext castContext = (B3CompoundCastContext)context;
            B3CompoundData compound = castContext.compound;

            int childIndex = (int)userData;

            B3ChildShape child = b3GetCompoundChild(compound, childIndex);

            // Get the input in child local space.
            B3RayCastInput localInput = input;
            localInput.origin = b3InvTransformPoint(child.transform, input.origin);
            localInput.translation = b3InvRotateVector(child.transform.q, input.translation);

            B3CastOutput output = default;

            switch (child.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    output = b3RayCastCapsule(child.capsule, localInput);
                    output.materialIndex = child.materialIndices[0];
                    break;

                case B3ShapeType.b3_hullShape:
                    output = b3RayCastHull(child.hull, localInput);
                    output.materialIndex = child.materialIndices[0];
                    break;

                case B3ShapeType.b3_meshShape:
                    {
                        output = b3RayCastMesh(child.mesh, localInput);
                        B3_ASSERT(0 <= output.materialIndex && output.materialIndex < child.materialCount);
                        output.materialIndex = child.materialIndices[output.materialIndex];
                    }
                    break;

                case B3ShapeType.b3_sphereShape:
                    output = b3RayCastSphere(child.sphere, localInput);
                    output.materialIndex = child.materialIndices[0];
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            if (output.hit)
            {
                output.point = b3TransformPoint(child.transform, output.point);
                output.normal = b3RotateVector(child.transform.q, output.normal);
                output.childIndex = childIndex;
                castContext.output[0] = output;
                return output.fraction;
            }

            return input.maxFraction;
        }

        /// <summary>
        /// Ray cast versus compound in local space. A zero length ray is a point query. Initial overlap
        /// with a child reports a hit at the ray origin with zero fraction and zero normal.
        /// </summary>
        public static B3CastOutput b3RayCastCompound(B3CompoundData shape, in B3RayCastInput input)
        {
            B3CastOutput result = default;

            B3CompoundCastContext context = new B3CompoundCastContext
            {
                compound = shape,
                output = new B3CastOutput[1],
            };
            B3TreeView view = b3GetCompoundTreeView(shape);
            b3TreeView_RayCast(view, input, ~0ul, false, b3CompoundRayCastCallback, context);
            return context.output[0];
        }

        public static float b3CompoundShapeCastCallback(in B3BoxCastInput input, int proxyId, ulong userData, object context)
        {
            B3CompoundCastContext castContext = (B3CompoundCastContext)context;
            B3CompoundData compound = castContext.compound;
            ref readonly B3ShapeCastInput shapeInput = ref castContext.shapeInput[0];

            int childIndex = (int)userData;

            B3ChildShape child = b3GetCompoundChild(compound, childIndex);

            // Get the input in the child local space.
            B3ShapeCastInput localInput = default;
            B3FixedArray128<Vector3> localPoints = default;
            localInput.proxy = b3MakeLocalProxy(shapeInput.proxy, child.transform, localPoints);
            localInput.translation = b3InvRotateVector(child.transform.q, shapeInput.translation);
            localInput.maxFraction = input.maxFraction;
            localInput.canEncroach = shapeInput.canEncroach;

            B3CastOutput output = default;

            switch (child.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    output = b3ShapeCastCapsule(child.capsule, localInput);
                    output.materialIndex = child.materialIndices[0];
                    break;

                case B3ShapeType.b3_hullShape:
                    output = b3ShapeCastHull(child.hull, localInput);
                    output.materialIndex = child.materialIndices[0];
                    break;

                case B3ShapeType.b3_meshShape:
                    {
                        output = b3ShapeCastMesh(child.mesh, localInput);
                        B3_ASSERT(0 <= output.materialIndex && output.materialIndex < child.materialCount);
                        output.materialIndex = child.materialIndices[output.materialIndex];
                    }
                    break;

                case B3ShapeType.b3_sphereShape:
                    output = b3ShapeCastSphere(child.sphere, localInput);
                    output.materialIndex = child.materialIndices[0];
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            if (output.hit)
            {
                output.point = b3TransformPoint(child.transform, output.point);
                output.normal = b3RotateVector(child.transform.q, output.normal);
                output.childIndex = childIndex;
                castContext.output[0] = output;
                return output.fraction;
            }

            return input.maxFraction;
        }

        /// <summary>
        /// Shape cast versus compound. Initial overlap is treated as a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCastCompound(B3CompoundData shape, B3ShapeCastInput[] input)
        {
            B3CastOutput result = default;

            if (input[0].proxy.count == 0)
            {
                return result;
            }

            B3CompoundCastContext context = new B3CompoundCastContext
            {
                compound = shape,
                output = new B3CastOutput[1],
                shapeInput = input,
            };

            // The compound tree is in the compound local frame, so the proxy box needs no origin offset
            B3AABB box = b3MakeAABB(input[0].proxy.points, input[0].proxy.count, input[0].proxy.radius);
            B3BoxCastInput treeInput = new B3BoxCastInput { box = box, translation = input[0].translation, maxFraction = input[0].maxFraction };
            B3TreeView view = b3GetCompoundTreeView(shape);
            b3TreeView_BoxCast(view, treeInput, ~0ul, false, b3CompoundShapeCastCallback, context);
            return context.output[0];
        }

        public static bool TreeQueryCallbackFcn(int proxyId, ulong userData, object treeContext)
        {
            B3CompoundQueryContext context = (B3CompoundQueryContext)treeContext;
            return context.fcn(context.compound, (int)userData, context.userContext);
        }

        /// <summary>
        /// Query a compound shape for children that overlap an AABB.
        /// </summary>
        public static void b3QueryCompound(B3CompoundData compound, B3AABB aabb, b3CompoundQueryFcn fcn, object context)
        {
            B3CompoundQueryContext compoundContext = new B3CompoundQueryContext { compound = compound, fcn = fcn, userContext = context };

            B3TreeView view = b3GetCompoundTreeView(compound);
            b3TreeView_Query(view, aabb, B3_DEFAULT_MASK_BITS, false, TreeQueryCallbackFcn, compoundContext);
        }

        /// <summary>
        /// xf = xfP * xfC
        /// </summary>
        public static B3Sweep b3MakeCompoundChildSweep(B3Transform compoundTransform, B3Transform childTransform)
        {
            B3Transform xf = b3MulTransforms(compoundTransform, childTransform);
            return new B3Sweep
            {
                localCenter = b3Vec3_zero,
                c1 = xf.p,
                c2 = xf.p,
                q1 = xf.q,
                q2 = xf.q,
            };
        }

        public static bool b3CompoundMoverCallback(int proxyId, ulong userData, object context)
        {
            int childIndex = (int)userData;
            B3CompoundMoverContext moverContext = (B3CompoundMoverContext)context;
            B3ChildShape child = b3GetCompoundChild(moverContext.compound, childIndex);

            // Transform mover to child space
            B3Capsule localMover = default;
            localMover.center1 = b3InvTransformPoint(child.transform, moverContext.mover.center1);
            localMover.center2 = b3InvTransformPoint(child.transform, moverContext.mover.center2);
            localMover.radius = moverContext.mover.radius;

            int capacity = moverContext.planeCapacity - moverContext.planeCount;
            B3_ASSERT(capacity > 0);

            Span<B3PlaneResult> planes = moverContext.planes.AsSpan(moverContext.planeCount);
            int planeCount = 0;

            switch (child.type)
            {
                case B3ShapeType.b3_capsuleShape:
                    planeCount = b3CollideMoverAndCapsule(ref planes[0], child.capsule, localMover);
                    break;

                case B3ShapeType.b3_hullShape:
                    planeCount = b3CollideMoverAndHull(ref planes[0], child.hull, localMover);
                    break;

                case B3ShapeType.b3_meshShape:
                    planeCount = b3CollideMoverAndMesh(planes, capacity, child.mesh, localMover);
                    break;

                case B3ShapeType.b3_sphereShape:
                    planeCount = b3CollideMoverAndSphere(ref planes[0], child.sphere, localMover);
                    break;

                default:
                    B3_ASSERT(false);
                    break;
            }

            // Transform results back to shape space
            for (int i = 0; i < planeCount; ++i)
            {
                planes[i].plane.normal = b3RotateVector(child.transform.q, planes[i].plane.normal);
                planes[i].point = b3TransformPoint(child.transform, planes[i].point);

                planes[i].childIndex = childIndex;
                B3_ASSERT(0 <= planes[i].materialIndex && planes[i].materialIndex < child.materialCount);
                planes[i].materialIndex = child.materialIndices[planes[i].materialIndex];
            }

            moverContext.planeCount += planeCount;

            // Continue query while there is room for more planes
            return moverContext.planeCount < moverContext.planeCapacity;
        }

        public static int b3CollideMoverAndCompound(B3PlaneResult[] planes, int capacity, B3CompoundData shape, in B3Capsule mover)
        {
            B3CompoundMoverContext context = new B3CompoundMoverContext
            {
                compound = shape,
                planes = planes,
                planeCapacity = capacity,
                mover = mover,
            };

            B3AABB aabb = default;
            aabb.lowerBound = b3Min(mover.center1, mover.center2);
            aabb.upperBound = b3Max(mover.center1, mover.center2);
            Vector3 r = new Vector3(mover.radius, mover.radius, mover.radius);
            aabb.lowerBound = b3Sub(aabb.lowerBound, r);
            aabb.upperBound = b3Add(aabb.upperBound, r);

            B3TreeView view = b3GetCompoundTreeView(shape);
            b3TreeView_Query(view, aabb, ~0ul, false, b3CompoundMoverCallback, context);

            return context.planeCount;
        }
    }
}
