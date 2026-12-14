CLASSES=set('''b3World b3StepContext b3Body b3Shape b3Contact b3Joint b3Island b3SolverSet b3Sensor b3TaskContext b3SensorTaskContext
b3GraphColor b3ConstraintGraph b3BroadPhase b3DynamicTree b3HullData b3BoxHull b3MeshData b3HeightFieldData b3CompoundData b3Recording b3Scheduler b3Mutex b3Semaphore b3Thread
b3NameCache b3Stack b3Arena b3ParallelForShared b3ParallelForTask b3WorkerContext b3StepTask b3HullMap b3DebugDraw b3BlockAllocator b3DebugShape
b3QHListNode b3QHVertex b3QHHalfEdge b3QHFace b3HullBuilder
b3CompoundCastContext b3CompoundImpactContext b3CompoundMoverContext b3CompoundOverlapContext b3CompoundPairContext b3CompoundQueryContext b3ContinuousContext b3CrossContext b3PairContext b3MeshImpactContext
b3SensorQueryContext b3TriangleQueryContext DrawContext ExplosionContext WorldMoverCastContext WorldMoverContext WorldOverlapContext WorldQueryContext WorldRayCastContext WorldShapeCastContext
b3StepDriver
CastContext ClosestResult HitSet LeafRootHit OraclePair OracleReference OracleBuilder PlaneCapture Pool PoolSlot QueryAccumulator QuerySpawnOverlapContext StaticCastHit StaticQueryHits StaticQueryShared VillageCast WheelCastContext
StressContext SerialHost Human Wagon RainData JunkyardData SpinnerData VillageData FallingRagdollData WavePileData QuerySpawnData FallingHingeData GhostCollisionsData MeshBuilder MeshDropData OverflowColorPileData SatBenchmarkData SleepData StaticFloorData
JointFixture MotionLockScene EnergyScene'''.split())
TYPE_MAP={'b3Vec3':'Vector3','b3Vec2':'Vector2','b3Pos':'B3Pos','b3WorldTransform':'B3WorldTransform','b3WorldCastOutput':'B3WorldCastOutput','b3FloatW4':'Vector128<float>','b3FloatW8':'Vector256<float>','b3V32':'Vector128<float>'}
RENAME_TYPE={}
FN_TYPEDEF={}
PTR_TYPEDEF={}
ENUM_NAMES={}
ARR=set(); ESC=set(); FORCE={('field','b3ShapeProxy','points'):'SPAN',('field','b3JointPair','jointSim'):'REF'}
FIXED=set()
FNAME={}
UNION={'b3JointSim':'uj','b3Shape':'us'}
FIELD_RENAME={}
REFRO=set()
RECORDING=True
BIGFIX=32
HEAPELEM=set(['string','object'])
MANUAL=set()
# ---- generator settings
BLOBS=set('b3HullData b3MeshData b3CompoundData b3HeightFieldData'.split())
DROP=set()          # functions, types, constants that the port does not need
SKIPFILES=set('core.h timer.c arena_allocator.h arena_allocator.c block_allocator.h block_allocator.c name_cache.c platform.h container.h recording.h recording_ops.inl replay.h world_snapshot.h scheduler.h verstable.h rapidhash.h qsort.h ctz.h'.split())
FIELDTYPE={}        # (record, field) -> C# type or (type, initializer)
DELPARAM={}         # (delegate, index) -> C# parameter type
REFSTRUCT={'b3JointPair'}
BASES={}
COPY=set()
PATCH={}            # function -> [(old, new)] replacements on the generated C#
EXTRA=[]            # (class, text) additional members
MANUALTEXT={}       # text of hand written replacements, loaded from manual/*.cs
import os as _os,re as _re
_d=_os.path.join(_os.path.dirname(_os.path.abspath(__file__)),'manual')
for _f in sorted(_os.listdir(_d)) if _os.path.isdir(_d) else ():
    _cls=_f[:-3]
    for _m in _re.finditer(r'^//@ (\S+)(?: (\S+))?\n(.*?)(?=^//@ |\Z)',open(_d+'/'+_f,encoding='utf-8').read(),_re.M|_re.S):
        if _m.group(1)=='extra': EXTRA.append((_m.group(2),_m.group(3).rstrip('\n')))
        else: MANUALTEXT[_m.group(1)]=_m.group(3).strip('\n'); MANUAL.add(_m.group(1))

for _k,_v in (('b3GetHullVertices b3GetHullPoints b3GetHullEdges b3GetHullPlanes b3GetHullFaces b3GetHullSoaVertices b3GetHullSoaNormals b3GetHullEdgeCosines b3GetMeshNodes b3GetMeshVertices b3GetMeshTriangles b3GetMeshMaterialIndices b3GetMeshFlags b3GetMeshEdgeAngles b3GetMeshVertexFlags b3GetHeightFieldCompressedHeights b3GetHeightFieldMaterialIndices b3GetHeightFieldFlags b3GetCompoundMaterials','ARR'),('b3GetHullPointsWrite b3GetHullPlanesWrite b3GetHullVerticesWrite b3GetHullEdgesWrite b3GetHullSoaVerticesWrite b3GetHullSoaNormalsWrite','hull.c'),('b3GetMeshNodesWrite b3GetMeshTrianglesWrite b3GetMeshVerticesWrite b3GetMeshMaterialIndicesWrite b3GetMeshFlagsWrite b3GetMeshEdgeAnglesWrite b3GetMeshVertexFlagsWrite','mesh.c')):
    for _n in _k.split(): FORCE[('ret',_n if _v=='ARR' else _n+'@src/'+_v)]='ARR'
# mesh tree traversal: the C code keeps node pointers on a stack, C# keeps node indices
MESHFN={'b3IsConsistent':'mesh','b3SortMeshTriangles':'mesh','b3OverlapMesh':'shape.data','b3RayCastMesh':'data','b3ShapeCastMesh':'data','b3CollideMoverAndMesh':'shape.data','b3QueryMesh':'data'}

# pointers into the middle of arrays that are stored in structs: emitted as B3Slice<T>
SLC=set(('field',a,b) for a,b in [('b3LocalManifold','points'),('b3Cluster','points'),('b3ContactConstraint','constraints'),('b3SolverStage','blocks'),('b3CompoundMesh','materialIndices'),('b3ChildShape','materialIndices'),('b3ContinuousContext','fastBodySim'),('b3TaskBatch','tasks'),('b3TaskBatch','joinTasks'),('b3SeparationFunction','proxyA'),('b3SeparationFunction','proxyB'),
 ('b3WidePrepareSpan','contacts'),('b3MeshPrepareSpan','contacts'),('b3MeshPrepareSpan','order'),('b3JointPrepareSpan','joints')])
for _f in ('vertexBase','edgeBase','faceBase'): FORCE[('field','b3HullBuilder',_f)]='ARR'
BASES.update({'b3QHVertex':' : B3QHListNode','b3QHFace':' : B3QHListNode'})
for _n in ('b3QHVertex','b3QHFace'): FIELDTYPE[(_n,'link')]=('B3QHListNode','=>this')
DROP|={'b3CpuId','b3GetExtendedControlRegister','b3DoAVX2Feature'}

DROP|={'b3PrefetchRange','b3PrefetchContactHeader','b3Pause','b3GetWideContactConstraintByteCount','b3GetWideMeshConstraintByteCount','b3GetWideMeshManifoldByteCount'}
DROP|={_n+_w for _n in ('b3GetWideContactConstraintByteCount','b3GetWideMeshConstraintByteCount','b3GetWideMeshManifoldByteCount') for _w in ('W4','W8')}
REFRO|=set('b3LoadW4 b3LoadW8 b3LoadV b3LoadVW4 b3LoadVW8 b3SoftMaskW4 b3SoftMaskW8 b3IsLeaf@src/mesh.c b3GetLeftChild@src/mesh.c b3GetRightChild@src/mesh.c b3GetLeftChildWrite@src/mesh.c b3GetRightChildWrite@src/mesh.c'.split())
for _w in '48':
    FIELDTYPE[('b3ContactConstraintW'+_w,'manifolds')]='B3Slice<B3ContactManifoldW%s>'%_w
    EXTRAFIELDS=globals().get('EXTRAFIELDS',{}); EXTRAFIELDS['b3ContactConstraintW'+_w]=['        /// <summary>','        /// The manifolds of this constraint. In C they follow the constraint in memory.','        /// </summary>','        public B3Slice<B3ContactManifoldW%s> manifolds;'%_w]
    for _a,_i in (('b3PrepareContacts_Convex','wideIndex'),('b3PrepareContacts_MeshWide','manifoldStarts[wideIndex]')):
        _d='default, wideIndex, 1' if _i=='wideIndex' else 'manifoldStarts, wideIndex, 0'
        PATCH[_a+'W'+_w]=[(' = ref b3GetConstraintW(wideBase, %s);'%_d,' = ref b3GetConstraintW(wideBase, %s);\n                    c.manifolds = new B3Slice<B3ContactManifoldW%s>((B3ContactManifoldW%s[])wideBase.manifolds, %s);'%(_d,_w,_w,_i))]
for _k in (('b3GraphColor','wideConstraints'),('b3GraphColor','wideMeshConstraints'),('b3StepContext','wideConstraints'),('b3StepContext','wideMeshConstraints')): FORCE[('field',)+_k]='=B3WideConstraints'

DROP|={'b3CompoundData','b3HashMaterial','b3CompareMaterials','b3HashMesh','b3CompareMeshes','b3CompareMaterial','b3ValidateCompound','b3ConvertCompoundToBytes','b3ConvertBytesToCompound','b3LoadName','b3DestroyHeightField'}&set('b3HashMaterial b3CompareMaterials b3HashMesh b3CompareMeshes b3CompareMaterial b3LoadName'.split())
FIELDTYPE[('b3PairContext','pairKeys')]=('B3TaskContext',None); FIELD_RENAME[('b3PairContext','pairKeys')]='taskContext'
for _f in ('b3GraphColor','b3StepContext'): SLC.add(('field',_f,'wideMeshManifoldStarts'))
REFRO|={'b3GetManifoldsW@src/wide4.c','b3GetManifoldsW@src/wide8.c'}

DROP|=set('b3OpenTreeFile b3DynamicTree_Save b3DynamicTree_Load'.split())
DROPFIELD={('b3World','recording')}
DROP|=set('b3World_StartRecording b3World_StopRecording'.split())
CLASSES|={'b3HullMap','b3MeshMap','b3MaterialMap','b3VertexMap'}
DROP|={'b3GetExtendedControlRegister','b3CpuId','b3_zeroV','b3_halfV','b3_oneV'}
CLASSES|={'b3SpatialHash'}
DROP|={'b3ConvertCompoundToBytes','b3ConvertBytesToCompound'}
FORCE[('param','b3InitStage@src/solver.c',2)]='SLC'
FORCE[('param','b3InitStage',2)]='SLC'
DROP|={'b3ValidateCompound'}
DELPARAM[('b3PlaneResultFcn',1)]='ReadOnlySpan<B3PlaneResult>'
CLASSES|={'Group','RagdollGroup','OraclePose'}
FORCE[('field','VillageCurtain','casts')]='ARR'
SKIPFILES|={'test_allocator.c','main.c'}
SLC.add(('field','SerialHost','heldTask'))
DROP|={'HashBytes'}
DROP|={'B3_SIMD_WIDTH'}
