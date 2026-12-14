"""Per function adjustments of the generated code: name -> [(regex, replacement)], applied with re.S|re.M."""
P={}
F='        '
P['b3RunStepTask']=[(r'B3StepTask\[\] task = /\*.*?\*/;','B3StepTask task = (B3StepTask)taskContext;'),(r'task\[0\]','task'),(r'\(int\)b3PtrDiff<B3StepTask>\(task, stepContext.stepTasks\)','System.Array.IndexOf(stepContext.stepTasks, task)')]
P['b3MakeTaskBatch']=[(r'/\*FIXME.*?\*/','context.joinTree ? context.tasks : default(B3Slice<B3Task>)')]
P['b3EmitCompoundPairs']=[(r' *pairSet = /\*.*?\*/,\n','')]
P['b3SelfPairsTask']=P['b3CrossPairsTask']=[(r'taskContext = /\*.*?\*/','taskContext = world.taskContexts.data[workerIndex]')]
P['b3Body_CollideMover']=[(r'B3PlaneResult plane = default;','B3PlaneResult[] planes = new B3PlaneResult[1];'),(r'/\*FIXME.*?\*/','planes'),(r'(if \(count > 0\)\s*\{\n)',r'\1                    ref B3PlaneResult plane = ref planes[0];\n')]
P['b3PrepareContacts_Overflow']=[(r'/\*FIXME.*?\*/','new B3Slice<B3ManifoldConstraint>(manifoldBase, specs[index].manifoldStart)'),(r'B3ManifoldConstraint\[\] manifoldConstraints','B3Slice<B3ManifoldConstraint> manifoldConstraints')]
P['b3CollideHullsAtWidth']=[(r'B3LocalManifoldPoint edgePoint = default;','B3LocalManifoldPoint[] edgePoint = new B3LocalManifoldPoint[1];'),(r'edgeManifold.points = /\*.*?\*/;','edgeManifold.points = edgePoint;')]
P['b3IsHeightFieldVertexConvex']=[(r'B3FixedArray2<B3FixedArray3<int>> offsets = default/\*.*?\*/;','ReadOnlySpan<int> offsets = [0, columnCount, 1, columnCount + 1, 1, columnCount];'),(r'offsets\[triangleIndex & 1\]\[vertexIndex\]','offsets[3 * (triangleIndex & 1) + vertexIndex]'),(r'/\*FIXME.*?\*/','heightField.vertexBits')]
P['b3SortMeshTriangles']=[(r'/\*FIXME need slice: new Span<B3MeshNode>\(ref b3GetRootWrite\(mesh\)\) from REF\*/','0'),(r'/\*FIXME need slice: new Span<B3MeshNode>\(ref (b3Get\w+Write)\(ref node\)\) from REF\*/',r'b3GetMeshNodeIndex(mesh, in \1(in node))')]
P['b3CollideMeshTriangles']=[(r'/\*FIXME need slice: new Span<B3LocalManifold>\(ref manifold\) from REF\*/','new B3Slice<B3LocalManifold>(manifoldBuffer, manifoldIndex)')]
P['b3SolveContinuous']=[(r'B3BodySim\[\] fastBodySim = /\*.*?\*/;','B3Slice<B3BodySim> fastBodySim = b3Array_Slice(ref awakeSet.bodySims, bodySimIndex);')]
P['b3InitColorStages']=[]
P['b3InitColorStages']+=[(r'Span<B3Slice<B3SyncBlock>> colorBlocks, Span<int> colorBlockCounts, Span<int> activeColorIndices','scoped Span<B3Slice<B3SyncBlock>> colorBlocks, scoped Span<int> colorBlockCounts, scoped Span<int> activeColorIndices')]
P['b3BeginSolve']=[(r' *int wide\w+ByteCount = [^\n]*\n',''),
 (r'object wideConstraints = [^\n]*','B3WideConstraints wideConstraints = B3WideConstraints.Create(world.simdWidth, wideContactCount, wideContactCount);'),
 (r'object wideMeshConstraints = [^\n]*','B3WideConstraints wideMeshConstraints = B3WideConstraints.Create(world.simdWidth, meshGroupCount, meshSlotCount);'),
 (r'color\.wideConstraints = \(\(byte\)[^\n]*','color.wideConstraints = wideConstraints.Slice(wideBase);'),
 (r'color\.wideMeshConstraints = \(\(byte\)[^\n]*','color.wideMeshConstraints = wideMeshConstraints.Slice(meshGroupBase);'),

 (r'B3SyncBlock\[\] graphBlocks =','B3SyncBlock[] graphBlocks ='),(r'B3FixedArray24<B3SyncBlock\[\]> graphColorBlocks = default;','B3Slice<B3SyncBlock>[] graphColorBlocks = new B3Slice<B3SyncBlock>[B3_GRAPH_COLOR_COUNT];'),
 (r'Span<B3SyncBlock> baseGraphBlock = graphBlocks;','int baseGraphIndex = 0;'),(r'/\*FIXME need slice: baseGraphBlock from SPAN\*/','new B3Slice<B3SyncBlock>(graphBlocks, baseGraphIndex)'),
 (r'b3InitBlocks\(baseGraphBlock,','b3InitBlocks(graphBlocks.AsSpan(baseGraphIndex),'),(r'baseGraphBlock = baseGraphBlock\[(.*?)\.\.\];',r'baseGraphIndex += \1;'),(r'b3PtrDiff<B3SyncBlock>\(baseGraphBlock, graphBlocks\)','baseGraphIndex')]
P['b3World_CastRayClosest']=[(r'(\n *)WorldRayCastContext worldContext',r'\1object resultBox = result;\1WorldRayCastContext worldContext'),(r'/\*FIXME.*?\*/','resultBox'),(r'(B3TreeStats treeResult)',r'\1'),(r'(            for \(int i = 0)',r'            int nodeVisits = 0;\n            int leafVisits = 0;\n\1'),(r'result\.(nodeVisits|leafVisits) \+=',r'\1 +='),(r'\n *// Closed query[^\n]*\n(\s*return result;\n\s*\}$)',r'\n            result = (B3RayResult)resultBox;\n            result.nodeVisits = nodeVisits;\n            result.leafVisits = leafVisits;\n\1')]
for w in '48':
    P['b3PrepareConstraintW@src/wide%s.c'%w]=[(r'\(ulong\)/\*FIXME expr OffsetOfExpr\*/ / \(ulong\)sizeof\(float\)','10')]
P['b3CollideHullsAtWidth'].append((r'B3LocalManifoldPoint\[\] points = /\*.*?\*/;','B3Slice<B3LocalManifoldPoint> points = manifold.points;'))
P['b3CollideHullsAtWidth'].append((r'manifold\.points\[0\] = edgePoint;','manifold.points[0] = edgePoint[0];'))
P['b3CreateCapsuleShape']=[(r'/\*FIXME.*?\*/','sphere')]
P['b3RayCastCompound']=P['b3ShapeCastCompound']=[(r'output = /\*.*?\*/,','output = new B3CastOutput[1],'),(r'return result;(\s*\}\s*)\Z',r'return context.output[0];\1')]
P['b3GetCompoundTreeView']=[(r'/\*FIXME need array: /\*.*?\* / from BAD\*/','compound.nodes')]
P['b3GetCompoundMaterials']=[(r'return /\*.*\*/;','return compound.materials;')]
# hulls and meshes without byte offsets
W=r' *ulong byteCount = b3AlignUp8\(\(ulong\)Unsafe.*?'
P['b3CreateHull']=[(W+r'hull\.edgeCosineOffset = edgeCosineOffset;\n','''            B3HullData hull = new B3HullData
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
'''),(r'hull\.byteCount = \(int\)byteCount;','hull.byteCount = b3GetHullByteCount(vertexCount, edgeCount, faceCount);'),(r'/\*FIXME pcast IntegralToPointer\*/','hull.faces'),
 (r'b3GetHull(Vertices|Edges|Points|Planes|SoaVertices|SoaNormals)Write\(',r'b3GetHull\1('),
 (r'hull\.hash = b3Hash64NonZero\([^\n]*','hull.hash = b3HashHull(hull);'),
 (r' *\w+ work = b3Alloc[^\n]*\n',''),(r' *b3Free\(work\);\n',''),(r'b3HullBuilder_Init\(([^,]*), ref work, ',r'b3HullBuilder_Init(\1, '),(r'(\n *)[\w<>\[\]]+ shiftedPoints = [^\n]*',r'\1Vector3[] shiftedPoints = new Vector3[pointCount];')]
P['b3CloneAndTransformHull']=[(r'B3HullData hull = b3Alloc[^\n]*\n[^\n]*','B3HullData hull = b3CopyHull(original);'),(r'b3GetHull(Vertices|Edges|Points|Planes|SoaVertices|SoaNormals)Write\(',r'b3GetHull\1('),(r'hull\.hash = b3Hash64NonZero\([^\n]*','hull.hash = b3HashHull(hull);')]
P['b3MakeTransformedBoxHull']=[(r'hash = b3Hash64NonZero\([^\n]*','hash = b3HashHull(boxHull.@base);')]
P['b3UpdateHullEdgeCosines']=[(r'/\*FIXME.*?\*/','hull.edgeCosines')]
MW=(r'b3GetMesh(Nodes|Triangles|Vertices|MaterialIndices|Flags|EdgeAngles|VertexFlags)Write\(',r'b3GetMesh\1(')
P['b3CreateMesh']=[(W+r'mesh\.version = B3_MESH_VERSION;\n *mesh.byteCount = [^\n]*\n','''            B3MeshData mesh = new B3MeshData
            {
                version = B3_MESH_VERSION,
                nodes = new B3MeshNode[tempNodes.count],
                vertices = new Vector3[vertexCount],
                triangles = new B3MeshTriangle[triangleCount],
                materialIndices = new byte[triangleCount],
                flags = new byte[triangleCount],
            };

            if (def.identifyEdges)
            {
                mesh.edgeAngles = new sbyte[3 * triangleCount];
                mesh.vertexFlags = new byte[vertexCount];
            }

'''),(r' *mesh\.\w+Offset = [^\n]*\n',''),(r'(mesh\.materialCount = materialCount;\n)',r'\1            mesh.byteCount = b3GetMeshByteCount(mesh);\n'),(r'ref B3MeshNode nodes = ref [^\n]*','B3MeshNode[] nodes = mesh.nodes;'),(r'new Span<B3MeshNode>\(ref nodes\)','nodes'),MW,(r'mesh\.hash = b3Hash64NonZero\([^\n]*','mesh.hash = b3HashMesh(mesh);')]
P['b3SortMeshTriangles'].append(MW); P['b3IdentifyEdges']=[MW]
P['b3AppendVertexRings']=[(r' *// Hey dude.*?b3AlignUp8\([^\n]*\n',''),(r' *// The vertex ring offset for the current vertex\.\n *ulong offset = ringOffset;\n',''),(r' *ringStarts\[i\] = \(int\)offset;\n',''),(r' *offset \+= [^\n]*\n',''),(r' *ringStarts\[vertexCount\] = [^\n]*\n',''),(r' *int entryCount = encoder\.count - entryStarts\[i\];\n',''),
 (r' *// We now have the required space.*?(            b3Free\(cliffCounts\);)',r'''            // Unlike the C code the ring entries are separate arrays, so the mesh does not move.
            mesh.ringStarts = entryStarts.ToArray();
            mesh.ringCliffCounts = new ushort[vertexCount];
            for (int i = 0; i < vertexCount; ++i)
            {
                B3_ASSERT(cliffCounts[i] <= 65535);
                mesh.ringCliffCounts[i] = (ushort)cliffCounts[i];
            }

            mesh.ringCodes = new ushort[encoder.count];
            for (int i = 0; i < encoder.count; ++i)
            {
                mesh.ringCodes[i] = encoder.entries[i].code;
            }

            mesh.byteCount = b3GetMeshByteCount(mesh);

\1'''),(r'return result;','return mesh;'),(r' *// Byte offsets for each sub-array of ring entries per vertex\.\n *[^\n]*ringStarts = [^\n]*\n\n?',''),(r' *b3Free\(ringStarts\);\n','')]
P['b3IsInMeshVertexRing']=[(r'data\.vertexRingOffset == 0','data.ringStarts == null'),(r'ReadOnlySpan<int> starts = /\*.*?\*/;','int[] starts = data.ringStarts;'),(r'int byteCount = starts\[vertex \+ 1\] - starts\[vertex\];\n( *)if \(byteCount == 0\)',r'int entryCount = starts[vertex + 1] - starts[vertex];\n\1if (entryCount == 0)'),(r' *[\w<> ]+ ring = .*?int edgeCount = [^\n]*','            ReadOnlySpan<ushort> codes = data.ringCodes.AsSpan(starts[vertex], entryCount);\n            int edgeCount = entryCount - data.ringCliffCounts[vertex];'),(r'entries\[i\]\.code','codes[i]')]
P['b3CreateHeightField']=[(W+r'hf\.byteCount = \(int\)byteCount;\n','''            B3HeightFieldData hf = new B3HeightFieldData
            {
                version = B3_HEIGHT_FIELD_VERSION,
                heights = new ushort[heightCount],
                materialIndices = new byte[cellCount],
                flags = new byte[triangleCount],
                vertexBits = new byte[(heightCount + 7) / 8],
            };
'''),(r' *hf\.\w+Offset = [^\n]*\n',''),(r'compressedHeights = /\*.*?\*/','compressedHeights = hf.heights'),(r'materialIndices = /\*.*?\*/','materialIndices = hf.materialIndices'),(r'flags = /\*.*?\*/','flags = hf.flags'),(r'vertexBits = /\*.*?\*/','vertexBits = hf.vertexBits'),(r'hf\.hash = b3Hash64NonZero\([^\n]*','hf.byteCount = 2 * heightCount + cellCount + triangleCount + hf.vertexBits.Length + 136;\n            hf.hash = b3HashHeightField(hf);')]
P['b3CreateCompound']=[(r' *ulong byteCount = b3AlignUp8.*?( *compound\.version = )',r'            B3CompoundData compound = new B3CompoundData();\n\1'),(r' *compound\.(byteCount|\w+Offset) = [^\n]*\n',''),
 (r'Span<B3TreeNode> nodes = /\*.*?\*/;','compound.nodes = new B3TreeNode[tree.nodeEnd];'),(r'b3MemCpy\(nodes,','b3MemCpy(compound.nodes,'),
 (r'Span<B3SurfaceMaterial> destinationMaterials = /\*.*?\*/;','B3SurfaceMaterial[] destinationMaterials = new B3SurfaceMaterial[materialCount];\n            compound.materials = destinationMaterials;'),
 (r' *B3_ASSERT\(compound\.\w+Offset > 0\);\n',''),
 (r'Span<B3CompoundCapsule> capsules = /\*.*?\*/;','B3CompoundCapsule[] capsules = new B3CompoundCapsule[capsuleCount];\n                compound.capsules = capsules;\n                compound.capsuleMaterials = new ushort[capsuleCount];\n                for (int i = 0; i < capsuleCount; ++i)\n                {\n                    compound.capsuleMaterials[i] = capsuleInstances[i].materialIndex;\n                }\n'),
 (r' *for \(int i = 0; i < hullCount; \+\+i\)\n *\{\n *// Fix up offsets.*?\n            \}\n\n',''),
 (r'Span<B3HullInstance> destinationHullInstances = /\*.*?\*/;','B3HullInstance[] destinationHullInstances = new B3HullInstance[hullCount];\n                compound.hulls = destinationHullInstances;\n                compound.hullMaterials = new ushort[hullCount];\n                for (int i = 0; i < hullCount; ++i)\n                {\n                    compound.hullMaterials[i] = hullInstances[i].materialIndex;\n                }\n'),
 (r'(            )for \(int i = 0; i < sharedHullCount; \+\+i\)\n *\{\n *int offset.*?\n            \}\n',r'\1compound.sharedHulls = new B3HullData[sharedHullCount];\n\1for (int i = 0; i < sharedHullCount; ++i)\n\1{\n\1    compound.sharedHulls[i] = b3CopyHull(sharedHulls[i].hull);\n\1}\n'),
 (r' *for \(int i = 0; i < meshCount; \+\+i\)\n *\{\n *// Fix up offsets.*?\n            \}\n\n',''),
 (r'Span<B3MeshInstance> destinationMeshInstances = /\*.*?\*/;','B3MeshInstance[] destinationMeshInstances = new B3MeshInstance[meshCount];\n                compound.meshes = destinationMeshInstances;'),
 (r'Span<ushort> destinationMeshMaterials = /\*.*?\*/;','ushort[] destinationMeshMaterials = new ushort[meshMaterialTotal];\n                compound.meshMaterials = destinationMeshMaterials;'),
 (r'(            )for \(int i = 0; i < sharedMeshCount; \+\+i\)\n *\{\n *int offset.*?\n            \}\n',r'\1// Meshes are immutable, so they are shared instead of copied.\n\1compound.sharedMeshes = new B3MeshData[sharedMeshCount];\n\1for (int i = 0; i < sharedMeshCount; ++i)\n\1{\n\1    compound.sharedMeshes[i] = sharedMeshes[i].meshData;\n\1}\n'),
 (r'Span<B3CompoundSphere> spheres = /\*.*?\*/;','B3CompoundSphere[] spheres = new B3CompoundSphere[sphereCount];\n                compound.spheres = spheres;\n                compound.sphereMaterials = new ushort[sphereCount];\n                for (int i = 0; i < sphereCount; ++i)\n                {\n                    compound.sphereMaterials[i] = sphereInstances[i].materialIndex;\n                }\n')]
CA=[(r' && compound\.\w+Offset > 0\)',')'),(r' *if \(compound\.\w+Offset == 0\)\n *\{.*?\}\n\n',''),(r' *B3_ASSERT\((\w+Offset >= )?compound\.\w+Offset[^\n]*\n',''),
 (r'(ReadOnlySpan|Span)<B3CompoundCapsule> capsules = /\*.*?\*/','B3CompoundCapsule[] capsules = compound.capsules'),(r'ReadOnlySpan<B3CompoundSphere> spheres = /\*.*?\*/','B3CompoundSphere[] spheres = compound.spheres'),
 (r'ReadOnlySpan<B3HullInstance> hullInstances = /\*.*?\*/','B3HullInstance[] hullInstances = compound.hulls'),(r'ReadOnlySpan<B3MeshInstance> meshInstances = /\*.*?\*/','B3MeshInstance[] meshInstances = compound.meshes'),
 (r'hull = /\*FIXME pcast IntegralToPointer\*/','hull = compound.sharedHulls[hullOffset]'),(r'meshData = /\*FIXME pcast IntegralToPointer\*/','meshData = compound.sharedMeshes[meshOffset]'),
 (r'materialIndices = /\*FIXME need slice: /\*.*?\* / from BAD\*/','materialIndices = new B3Slice<ushort>(compound.meshMaterials, (int)meshInstances[index].materialOffset)'),
 (r'new\[\] \{ capsules\[childIndex\]\.materialIndex \}','new B3Slice<ushort>(compound.capsuleMaterials, childIndex)'),(r'new\[\] \{ hullInstances\[childIndex\]\.materialIndex \}','new B3Slice<ushort>(compound.hullMaterials, childIndex)'),(r'new\[\] \{ spheres\[childIndex\]\.materialIndex \}','new B3Slice<ushort>(compound.sphereMaterials, childIndex)')]
for n in('b3GetCompoundCapsule','b3GetCompoundHull','b3GetCompoundMesh','b3GetCompoundSphere','b3GetCompoundChild'): P[n]=[('?'+a,b) for a,b in CA]

# replacements for all generated functions
G=[(r'\[(B3\w+\.b3_\w+)\]',r'[(int)\1]'),(r'\b(itr|it|it2|materialItr)\.data\[0\]',r'\1.data'),
 (r'ref new Span<B3BodySim>\(ref staticSims\[-(\w+)\]\)\[-2\]',r'ref staticSims[-\1 - 2]'),
 (r'new Span<Vector3>\(ref ([^()]*)\), 1,',r'new ReadOnlySpan<Vector3>(in \1), 1,'),
 (r'AreSame\(ref (.*?), ref ',r'AreSame(in \1, in '),(r'b3Array_ByteCount\(ref ','b3Array_ByteCount(in '),
 (r'\(uint\)~\(\(int\)(B3\w+\.\w+) \| \(int\)(B3\w+\.\w+)\)',r'~((uint)\1 | (uint)\2)'),
 (r'(b3_null\w+Id) = B3_NULL_ID',r'\1 = default'),(r'^ *B3RecQueryWriter recWriter = default;\n\n?',''),
 (r'b3StoreW4\(ref state\[(\d)\], (\w+)\)',r'b3StoreW4(ref state[\1], \2)'),(r'b3StoreW8\(ref state, vw\)','b3StoreW8(ref b3AsFloats(in state)[0], vw)'),
 (r'B3FixedArray(\d)<B3BodySim\[\]> (simLanes\w)',r'B3FixedArray\1<B3Slice<B3BodySim>> \2'),
 (r'new\[\] \{ \(index(\w) == B3_NULL_INDEX \? ref b3_zeroBodySim : ref sims\[index\w\]\) \}',r'index\1 == B3_NULL_INDEX ? b3_zeroBodySims : new B3Slice<B3BodySim>(sims, index\1)'),
 (r'new\[\] \{ b3_zeroBodySim \}','b3_zeroBodySims'),(r'Span<B3BodySim> sims = context\.sims;','B3BodySim[] sims = context.sims;'),
 (r'surfaceMaterial\[0\]\.','surfaceMaterial.'),(r'arena\.shared\[0\]\.peakDemand','arena.capacity'),
(r'\(uint\)~\(int\)(B3\w+\.\w+)',r'~(uint)\1'),(r'b3FloatSpan\(ref ','b3FloatSpan(in '),
 (r'\[([^\[\]]*(?:\[[^\[\]]*\])?)\.\.\]\[-1\]',r'[\1 - 1]'),
 (r'((?:ReadOnly)?Span<float> \w+ = (?:[^;\n]*? : )?)new Span<[^()\n]*?>\(ref ([^;\n]*)\);',r'\1b3AsFloats(in \2);'),
 (r'(ReadOnlySpan<float> \w+ = )([^;\n]*\.points)\[(\w+)\.\.\];',r'\1b3AsFloats(in \2[\3]);'),
 (r'B3FixedArray\d+<byte> (\w*[bB]uffer\d*) = default;',r'string \1;'),
 (r'__builtin_ia32_shufps\(ref (\w+), ref (\w+), ',r'Sse.Shuffle(\1, \2, '),
 (r'\bB3\w*Map_itr (\w+) =',r'var \1 ='),
 (r'^ *b3StopRecordingInternal\(world\);\n',''),(r'b3Alloc<void>\(1\)','new B3HullMap()')]

P.setdefault('b3UpdateBroadPhasePairs',[])
def _sort(args): return [('?x_qsort\\(','b3QuickSort<%s'%args)]
SORT={'pairCount':'ulong, B3KeyLess>(pairKeys, ','count':'B3Point2D, B3Point2DLess>(pts, ','count2':'B3Point2D, B3OriginalIndexLess>(hull, ','sensor.overlaps2.count':'B3Visitor, B3VisitorLess>(visitors, '}
G+=[(r'x_qsort\(%s\)'%k.replace('.','\\.'),'b3QuickSort<%s%s)'%(v,k)) for k,v in SORT.items()]

P['_unused']=[(r'(B3FixedArray32<Vector3> points)',r'const int pointCount = 32;\n            \1')]
P['b3GetCompoundMaterials'].append((r'compound\.materialOffset == 0','compound.materials == null'))
P['b3CreateCompound']=[(a.replace('b3MemCpy\\(nodes,','b3MemCpy<B3TreeNode>\\(nodes,'),b) for a,b in P['b3CreateCompound']]
P['b3CreateSphereShape']=[(r'def, sphere, B3','def, sphere[0], B3')]
P['b3CreateCapsuleShape'].append((r'def, capsule, B3','def, capsule[0], B3'))
P['b3IsHeightFieldVertexConvex'].append((r'heightField\.vertexFlagOffset == 0','heightField.vertexBits == null'))
P['b3CreateHeightField'].append((r'vertexFlags, B3MeshVertexFlags','vertexFlags, (int)B3MeshVertexFlags'))
P['b3CollideMeshTriangles']+=[(r'ref B3Cluster\w* clustersOut|ref B3Slice<B3Cluster> clustersOut','ref B3Slice<B3Cluster> clustersOut'),(r'clustersOut = ref Unsafe\.NullRef<B3Cluster>\(\)','clustersOut = default'),(r'clustersOut = ref clusters\[0\]','clustersOut = clusters'),(r'Span<B3Cluster> clusters = b3Bump','B3Cluster[] clusters = b3Bump'),(r'b3Bump<B3LocalManifold\[\]>','b3Bump<B3Slice<B3LocalManifold>>'),(r'Span<B3LocalManifold> manifoldBuffer','B3LocalManifold[] manifoldBuffer')]
G+=[(r'Span<B3Cluster> clusters = default;','B3Slice<B3Cluster> clusters = default;')]
G+=[(r'b3QuickSort<B3Visitor, B3VisitorLess>\(visitors,','b3QuickSort<B3Visitor, B3VisitorLess>(sensor.overlaps2.data,')]

G+=[(r'for \(\w+ itr = b3HullMap_first\((\w+)\);[^{]*?\n( *)\{',r'foreach (B3MapEntry<B3HullData> entry in \1.table.Values)\n\2{\n\2    var itr = new B3MapItr<B3HullData> { data = entry };')]

G+=[(r'(context|pairContext)\.taskContext\[0\]',r'\1.taskContext.pairKeys'),(r' \(hullOffset','(hullOffset'),
 (r'\(output, input\) = \(input, output\);','Span<B3ClipVertex> temp = input;\n                input = output;\n                output = temp;'),
 (r'\[\(ulong\)(\w+) \* stride\]',r'[(int)((ulong)\1 * stride)]'),
 (r' *manifoldBlockBytes \+= [^\n]*blocks\)?;\n',''),
 (r'ref B3Manifold matchedManifold = ref Unsafe.NullRef<B3Manifold>\(\);','scoped ref B3Manifold matchedManifold = ref Unsafe.NullRef<B3Manifold>();'),
]
G+=[(r' *manifoldBlockBytes \+= b3Array_ByteCount[^\n]*\n',''),(r'allocator\.blocks\.count \* B3_BLOCK_SIZE \* allocator\.elementSize','allocator.allocationCount * allocator.elementSize')]
CB=[('?'+r' *B3_ASSERT\((hull|mesh)Offset >= [^\n]*\n','')]
for n in('b3GetCompoundHull','b3GetCompoundMesh'): P[n]=P[n]+CB
G+=[(r'Span<B3BodyState> state = new Span<B3BodyState>\(ref states\[index - 1\]\);\n( *)uint flags = state\[0\]\.flags;',r'ref B3BodyState bodyState = ref states[index - 1];\n\1Span<float> state = b3AsFloats(in bodyState);\n\1uint flags = bodyState.flags;'),]

G+=[(r'taskContext = world\.taskContexts\.data;','taskContext = world.taskContexts.data[0];')]
G+=[(r'return vertices\[\(int\)\(\(ulong\)index \* stride\)\];','return MemoryMarshal.Read<Vector3>(MemoryMarshal.AsBytes(vertices)[(int)((ulong)index * stride)..]);')]

G+=[(r'dst\[i\] = src\[\(int\)\(\(ulong\)i \* stride\)\];','dst[i] = b3GetStridedVertex(src, i, stride);')]

G+=[(r'ref oldItems\[i\]','ref oldItems[(int)i]')]

# shared scenes and tests
G+=[(r'^ *\w+(?:, \w+)+;\n',''),
 (r'(\S+) = /\*FIXME need array: \(\w+\)realloc\(\1, \(ulong\)(\(.*\)) \* \(ulong\)(?:Unsafe\.SizeOf<\w+>\(\)|sizeof\(\w+\))\) from OBJ\*/;',r'System.Array.Resize(ref \1, \2);'),
 (r'^( *)(b3World_\w+\(.*)/\*FIXME box (fraction|\w*[hH]its?|planeCount|overlapHit)\*/\);$',r'\1object \3Box = \3;\n\1\2\3Box);\n\1b3Unbox(\3Box, out \3);'),
]
P['GetMeshDropBodyIndex']=[(r'long value = /\*.*?\*/;','int value = userData is int x ? x : 0;')]
G+=[(r'bodyDef\.userData = /\*FIXME pcast IntegralToPointer\*/;','bodyDef.userData = index + 1;')]
G+=[(r'\bB3WorldCastOutput\b','B3CastOutput')]

G+=[(r'\(!!\((.*?)\)\) \|\| \(_assert\([^\n]*;$',r'B3_ASSERT(\1);'),(r'^ *(?!break|continue|return)\w+;\n',''),
 (r'\[((?:BoneId|\w*Index|\w*Kind|\w*Type)\.\w+)\]',r'[(int)\1]'),
 (r'\b(?:b3Hash|HashBytes)\((\w+(?:\.\w+)*), (.*), (?:Unsafe\.SizeOf<\w+>\(\)|sizeof\(\w+\))\);',r'b3HashValue(\1, in \2);'),
]

for _n in ('UserDataTest','JointUserDataTest'): pass
G+=[(r'^( *)int userData = 0;',r'\1object userData = new object();'),(r'/\*FIXME box (userData|reject)\*/',r'\1'),
 (r'AreSame\(in (b3Joint_GetUserData\(jointId\)), in userData\)',r'ReferenceEquals(\1, userData)'),
 (r'AreSame\(in userData, in value\)','ReferenceEquals(userData, value)'),(r'Unsafe\.ReferenceEquals','ReferenceEquals'),
 (r'/\*FIXME box (transform|v|w|horse)\*/',r'\1'),(r'\{(\w+ \? "\w+" : "\w+")\}',r'{(\1)}'),
 (r'^( *)ax /= alen, ay /= alen, az /= alen;',r'\1ax /= alen;\n\1ay /= alen;\n\1az /= alen;'),
 (r'B3Task\[\] task = /\*.*?\*/;','B3Slice<B3Task> task = batch.tasks.Slice(i);'),
 (r'^( *)bool reject = true;',r'\1object reject = true;'),(r'/\*FIXME box value\*/','value'),
]

G+=[(r'memcmp\((\w+), (\w+), \(ulong\)\w+\.byteCount\) == 0',r'b3CompareHulls(\1, \2)'),(r'strcmp\((.*), (\w+|"\w*")\) == 0',r'\1 == \2'),
 (r'strncmp\((\w+), (\w+), .*?\) == 0',r'\1 == \2'),(r'\(int\)strlen\((\w+)\)',r'\1.Length'),(r'cache\.entries\.count','cache.map.Count'),
 (r'\blog2f\(','MathF.Log2('),(r'fflush\(__acrt_iob_func\(\d\)\)','Console.Out.Flush()'),(r'^( *)remove\((\w+)\);',r'\1File.Delete(\2);'),
 (r'qsort\((\w+\.ids), \(ulong\)(\w+\.count), sizeof\(int\), CompareInt\);',r'System.Array.Sort(\1, 0, \2);'),
 (r'SceneFcn scenes = b3MakeFixed6<SceneFcn>\((.*)\);',r'SceneFcn[] scenes = [\1];'),(r'Span<LocatorScene> scenes','LocatorScene[] scenes'),
 (r'uint HashFloats\(uint hash, in float values, int count\)','uint HashFloats(uint hash, ReadOnlySpan<float> values, int count)'),
 (r'return b3Hash\(hash, values, count \* sizeof\(float\)\);','return b3Hash(hash, MemoryMarshal.AsBytes(values.Slice(0, count)), count * sizeof(float));'),
 (r'HashFloats\(hash, (.*), 3\)',r'HashFloats(hash, b3FloatSpan(in \1), 3)'),(r'HashFloats\(hash, (.*), 1\)',r'HashFloats(hash, [\1], 1)'),
 (r'in B3PlaneResult planes, int count, object context','ReadOnlySpan<B3PlaneResult> planes, int count, object context'),
]

G+=[(r'ulong (entryCount|bucketCount) = (b3HullMap_\w+\(map\));',r'ulong \1 = (ulong)\2;')]
G+=[(r'new Foo \{ value1 = (.*?), value2 = ',r'new Foo { a = \1, b = ')]
G+=[(r'new\[\] \{ fat\[0\]\.position \}','FatPositions(fat)')]

G+=[(r'compoundContext\.pairSet\[0\]','compoundContext.pairContext.world.broadPhase.pairSet'),(r'^( *)pairSet = /\*.*?\*/.*,\n',''),(r'public static B3BoxHull box = new B3BoxHull\(\);','public static B3BoxHull box = b3MakeBoxHull(1.0f, 1.0f, 1.0f);')]

# keep references to the live objects instead of copies
G+=[(r'B3FixedArray2<B3TreeNode\[\]> hit','B3FixedArray2<int> hit'),(r'hit\[hitCount\] = new\[\] \{ node \};','hit[hitCount] = pair + i;'),(r'\bhit\[(\w)\]\[0\]\.',r'nodes[hit[\1]].'),
 (r'B3FixedArray(\d)<B3Manifold\[\]> manifoldLanes',r'B3FixedArray\1<B3Slice<B3Manifold>> manifoldLanes'),
 (r'manifoldLanes\[lane\] = new\[\] \{ manifold \};','manifoldLanes[lane] = new B3Slice<B3Manifold>(contactLanes[lane].manifolds, manifoldIndex);'),
 (r'manifoldLanes\[lane\] = new\[\] \{ b3_zeroManifold \};','manifoldLanes[lane] = new B3Slice<B3Manifold>(b3_zeroManifold, 0);'),
 (r'B3Manifold b3_zeroManifold = default;','B3Manifold[] b3_zeroManifold = new B3Manifold[1];'),
 (r'\b(\w+)\[(\w+)\.\.\]\[(\w+)\]',r'\1[\2 + \3]'),
]

G+=[(r'B3AtomicInt (batch|tree)Counter = default;',r'B3AtomicInt[] \1Counter = new B3AtomicInt[1];'),(r'ref (batch|tree)Counter\b',r'ref \1Counter[0]'),(r'new\[\] \{ (batch|tree)Counter \}',r'\1Counter')]
P['b3EmitCompoundPairs']=[]

G+=[(r'^( *)reject = false;',r'\1Unsafe.Unbox<bool>(reject) = false;'),(r'b3World_SetUserData\(worldId, value\);','object worldData = new object();\n            b3World_SetUserData(worldId, worldData);'),
 (r'ReferenceEquals\(userData, value\)','ReferenceEquals(userData, worldData)')]
G+=[(r'B3FixedArray6<B3FixedArray2<int>> pairs = default/\*.*?\*/;','int[][] pairs = [[ 1, 1 ], [ 2, 2 ], [ 4, 4 ], [ 8, 8 ], [ 8, 2 ], [ 2, 8 ]];')]
G+=[(r'b3GetMeshNodeIndex\(mesh, ref ','b3GetMeshNodeIndex(mesh, in '),(r'\| \(ulong\)\(B3_CHILD_MASK & (\w+)\)',r'| (uint)(B3_CHILD_MASK & \1)')]
# validation is compiled out of C release builds
G+=[(r'^( *)(public static void b3Validate(?:BroadPhase|NoMoved|FreeId|Island|Connectivity|SolverSets|Contacts)\()',r'\1[Conditional("DEBUG")]\n\1[Conditional("BOX3D_VALIDATE")]\n\1\2')]

