import re,shutil,os,sys,subprocess,json,pickle,gzip
from concurrent.futures import ThreadPoolExecutor
from paths import SRC as R, WORK as S
os.makedirs(S,exist_ok=True)
C=S+'/csrc'
def rd(p): return open(p,encoding='utf-8-sig',newline='').read().replace('\r\n','\n')
def wr(p,t): open(p,'w',encoding='utf-8',newline='\n').write(t)
def dropmacro(t,name,new):
    # remove a (possibly multi line) define and put a new one in its place
    pat=re.compile(r'^[ \t]*#[ \t]*define[ \t]+'+re.escape(name)+r'(?![A-Za-z0-9_])(?:[^\n]*\\\n)*[^\n]*\n',re.M)
    t2,n=pat.subn(lambda m:new+'\n'+'\n'*(m.group(0).count('\n')-1),t)
    assert n>=1,name
    return t2
def main():
    if os.path.exists(C): shutil.rmtree(C)
    for d in('src','include','shared','test'): shutil.copytree(R+'/'+d,C+'/'+d)
    for root,_,fs in os.walk(C):
        for f in fs:
            if f.endswith(('.c','.h','.inl')): wr(root+'/'+f,rd(root+'/'+f))
    p=C+'/src/container.h'; t=rd(p)
    m={
    'b3Array_Create':'#define b3Array_Create( a ) x_arr_create( &( a ) )',
    'b3Array_CreateN':'#define b3Array_CreateN( a, n ) x_arr_createn( &( a ), ( n ) )',
    'b3Array_Destroy':'#define b3Array_Destroy( a ) x_arr_destroy( &( a ) )',
    'b3Array_Reserve':'#define b3Array_Reserve( a, n ) x_arr_reserve( &( a ), ( n ) )',
    'b3Array_Resize':'#define b3Array_Resize( a, n ) x_arr_resize( &( a ), ( n ) )',
    'b3Array_Push':'#define b3Array_Push( a, value ) x_arr_push( &( a ), ( value ) )',
    'b3Array_Get':'#define b3Array_Get( a, index ) ( (__typeof__( ( a ).data ))x_arr_get( &( a ), ( index ) ) )',
    'b3Array_Emplace':'#define b3Array_Emplace( a ) ( (__typeof__( ( a ).data ))x_arr_emplace( &( a ) ) )',
    'b3Array_Pop':'#define b3Array_Pop( a ) ( *(__typeof__( ( a ).data ))x_arr_pop( &( a ) ) )',
    'b3Array_AddIndex':'#define b3Array_AddIndex( a ) x_arr_addindex( &( a ) )',
    'b3Array_Append':'#define b3Array_Append( a, src, n ) x_arr_append( &( a ), ( src ), ( n ) )',
    'b3Array_MemZero':'#define b3Array_MemZero( a ) x_arr_memzero( &( a ) )',
    'b3Array_RemoveSwap':'#define b3Array_RemoveSwap( a, index ) x_arr_removeswap( &( a ), ( index ) )',
    'b3Array_Clear':'#define b3Array_Clear( a ) x_arr_clear( &( a ) )',
    'b3Array_ByteCount':'#define b3Array_ByteCount( a ) x_arr_bytecount( &( a ) )'}
    for k,v in m.items(): t=dropmacro(t,k,v)
    wr(p,t)
    p=C+'/src/algorithm.h'; t=rd(p); t=dropmacro(t,'B3_SWAP','#define B3_SWAP( x, y ) x_swap( &( x ), &( y ) )'); wr(p,t)
    p=C+'/src/core.h'; t=rd(p)
    t=dropmacro(t,'B3_CHECK_INPUT','#define B3_CHECK_INPUT( CONDITION ) if ( B3_CHECK_INPUT_F( CONDITION ) == false ) return')
    t=dropmacro(t,'B3_CHECK_INPUT_RETURN','#define B3_CHECK_INPUT_RETURN( CONDITION, RESULT ) if ( B3_CHECK_INPUT_F( CONDITION ) == false ) return RESULT')
    t=dropmacro(t,'B3_UNUSED','#define B3_UNUSED( ... ) x_unused()')
    t=dropmacro(t,'B3_ARRAY_COUNT','#define B3_ARRAY_COUNT( A ) x_array_count( A )')
    t=dropmacro(t,'B3_GROW','#define B3_GROW( A, N, M ) ( (__typeof__( A ))x_grow( ( A ), (int)( N ), (int)( M ) ) )')
    t=dropmacro(t,'B3_GROW_ZERO','#define B3_GROW_ZERO( A, N, M ) ( (__typeof__( A ))x_grow( ( A ), (int)( N ), (int)( M ) ) )')
    wr(p,t)
    p=C+'/include/box3d/base.h'; t=rd(p)
    t=dropmacro(t,'B3_ASSERT','#define B3_ASSERT( ... ) x_assert( __VA_ARGS__ )')
    t=dropmacro(t,'B3_VALIDATE','#define B3_VALIDATE( ... ) x_validate( __VA_ARGS__ )')
    t=t.replace('#define B3_NULL_INDEX','''void x_assert( _Bool c );
void x_validate( _Bool c );
_Bool B3_CHECK_INPUT_F( _Bool c );
void x_unused( void );
int x_array_count( const void* a );
void* x_grow( void* a, int n, int m );
void x_swap( void* a, void* b );
void x_arr_create( void* a );
void x_arr_createn( void* a, int n );
void x_arr_destroy( void* a );
void x_arr_reserve( void* a, int n );
void x_arr_resize( void* a, int n );
void x_arr_push( void* a, ... );
void* x_arr_get( const void* a, int i );
void* x_arr_emplace( void* a );
void* x_arr_pop( void* a );
int x_arr_addindex( void* a );
void x_arr_append( void* a, const void* src, int n );
void x_arr_memzero( void* a );
int x_arr_removeswap( void* a, int i );
void x_arr_clear( void* a );
int x_arr_bytecount( const void* a );
void x_qsort( int n );
#define B3_NULL_INDEX''',1)
    wr(p,t)
    p=C+'/src/recording.h'; t=rd(p)
    t=dropmacro(t,'B3_REC','#define B3_REC( world, Name, ... ) x_unused()')
    t=dropmacro(t,'B3_REC_CREATE','#define B3_REC_CREATE( world, Name, id, ... ) x_unused()')
    wr(p,t)
    p=C+'/src/qsort.h'; t=rd(p)
    t=dropmacro(t,'QSORT','#define QSORT(Q_N, Q_LESS, Q_SWAP) x_qsort( (int)( Q_N ) )'); wr(p,t)
# --- AST
def annotate(tu):
    """clang prints file/line only when they change; carry them over in document order and prune system decls."""
    st={'file':None}
    def loc(l):
        if not l: return None
        if 'spellingLoc' in l:
            a=loc(l['spellingLoc']); b=loc(l['expansionLoc'])
            return {'sp':a,'ex':b,'arg':l['expansionLoc'].get('isMacroArgExpansion',False)}
        if 'file' in l: st['file']=l['file']
        if 'offset' not in l: return None
        return (st['file'],l['offset'],l.get('tokLen',0))
    def walk(n):
        if 'loc' in n: n['loc']=loc(n['loc'])
        if 'range' in n:
            b=loc(n['range']['begin']); e=loc(n['range']['end']); n['range']=(b,e)
        for c in n.get('inner',()):
            if c: walk(c)
    sys.setrecursionlimit(100000)
    walk(tu)
    def f(l):
        if not l: return None
        return (l['ex'] if isinstance(l,dict) else l)
    out=[]
    for d in tu['inner']:
        l=f(d.get('loc'))
        if l and l[0] and 'csrc' in l[0].replace('\\','/'): out.append(d)
    return out
def ast(rel,flags=()):
    src=C+'/'+rel
    r=subprocess.run(['zig','cc','-fsyntax-only','-Xclang','-ast-dump=json','-DBOX3D_VALIDATE','-mavx2','-I',C+'/include','-I',C+'/src','-I',C+'/shared','-I',C+'/test',*flags,src],capture_output=True)
    err=r.stderr.decode(errors='replace')
    i=r.stdout.find(b'{')
    tu=json.loads(r.stdout[i:])
    bad=[l for l in err.splitlines() if 'error:' in l and 'failed to rename' not in l]
    if bad: print(rel,bad[:8])
    return annotate(tu)
SKIP={'recording.c','replay.c','world_snapshot.c','timer.c','scheduler.c','core.c','simd_neon.h'}
def files():
    a=['src/'+f for f in sorted(os.listdir(C+'/src')) if f.endswith('.c') and f not in SKIP]
    b=['shared/'+f for f in sorted(os.listdir(C+'/shared')) if f.endswith('.c')]
    c=['test/'+f for f in sorted(os.listdir(C+'/test')) if f.endswith('.c') and f not in('main.c','test_recording.c')]
    return a+b+c
if __name__=='__main__':
    main()
    res={}
    with ThreadPoolExecutor(6) as ex:
        fs=files()
        for f,a in zip(fs,ex.map(ast,fs)): res[f]=a; print(f,len(a),flush=True)
    pickle.dump(res,open(S+'/ast.pkl','wb'),protocol=5)
