# clang AST (json) -> C# in the style of Box2D.NET
import re,sys,os,pickle,html,collections
sys.setrecursionlimit(100000)
from paths import WORK as S
C=S+'/csrc'
from conf import *
_src={}
def norm(p):
    p=p.replace('\\','/'); i=p.find('csrc/'); return p[i+5:]
def src(f):
    if f not in _src: _src[f]=open(C+'/'+f,'rb').read()
    return _src[f]
def ex(l):  # expansion location (file,offset,toklen)
    if not l: return None
    return l['ex'] if isinstance(l,dict) else l
def sp(l):
    if not l: return None
    return l['sp'] if isinstance(l,dict) else l
def beg(n): return ex(n['range'][0])
def end(n):
    e=ex(n['range'][1]); return e
def tok(l):
    if not l or not l[0] or 'csrc' not in l[0].replace('\\','/'): return None
    return src(norm(l[0]))[l[1]:l[1]+l[2]].decode('utf-8','replace')
def inner(n): return [c for c in n.get('inner',()) if c and c.get('kind')!='FullComment']
KW=set('abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while'.split())
def ident(s): return '@'+s if s in KW else s
def cap(n):
    n=RENAME_TYPE.get(n,n)
    if n.startswith('b3DynamicArray_'): return 'B3Array<%s>'%ctype_base(n[15:])
    if n.startswith('b3'): return 'B3'+n[2:]
    return n
PRIM={'int':'int','unsigned int':'uint','float':'float','double':'double','char':'byte','signed char':'sbyte','unsigned char':'byte','short':'short','unsigned short':'ushort','long long':'long','unsigned long long':'ulong','long':'int','unsigned long':'uint','_Bool':'bool','bool':'bool','void':'void','__int64':'long',
 'uint8_t':'byte','int8_t':'sbyte','uint16_t':'ushort','int16_t':'short','uint32_t':'uint','int32_t':'int','uint64_t':'ulong','int64_t':'long','size_t':'ulong','__size_t':'ulong','__ptrdiff_t':'long','ptrdiff_t':'long','intptr_t':'long','uintptr_t':'ulong','ptrdiff_t':'long',
 '__m128':'Vector128<float>','__m256':'Vector256<float>','__m128i':'Vector128<int>','__m256i':'Vector256<int>'}
PRIM.update(TYPE_MAP)
def stripq(t):
    t=re.sub(r'\b(const|volatile|struct|enum|union|restrict|__restrict)\b','',t)
    return re.sub(r'\s+',' ',t).strip()
def ctype_base(b):
    b=stripq(b)
    if b in PRIM: return PRIM[b]
    return cap(b)
class T:
    """parsed C type"""
    __slots__=('base','ptr','dims','fn','const','raw')
    def __init__(s,ty):
        q=ty if isinstance(ty,str) else ty.get('qualType','')
        s.raw=q; s.dims=[]; s.ptr=0; s.fn=False
        s.const=bool(re.match(r'\s*const\b',q)) or bool(re.search(r'\bconst\s*\*?$',q) and '*' not in q)
        if '(*' in q: s.fn=True; s.base=q; s.ptr=1; return
        m=re.search(r'((?:\s*\[\w*\])+)$',q)
        if m: s.dims=[int(x) if x.isdigit() else 0 for x in re.findall(r'\[(\w*)\]',m.group(1))]; q=q[:m.start()]
        if q.rstrip().endswith(')'): s.fn=True; s.base=q; return
        s.ptr=q.count('*'); b=stripq(q.replace('*',' ')); s.base=b
        if b in FN_TYPEDEF: s.fn=True
        if b in PTR_TYPEDEF: s.base,k=PTR_TYPEDEF[b]; s.ptr+=k
def is_class(b): return b in CLASSES
def prim(t): return not t.ptr and not t.dims and not t.fn
def strip(n,casts=True):
    while True:
        k=n['kind']
        if k=='ParenExpr': n=inner(n)[0]; continue
        if casts and k in('ImplicitCastExpr','CStyleCastExpr') and n.get('castKind') in('LValueToRValue','NoOp','BitCast','FunctionToPointerDecay'):
            n=inner(n)[0]; continue
        return n
def skipfn(d):
    f=d['_file']
    return 'verstable' in f or 'rapidhash' in f or f.startswith('src/simd_') or d['name'] in MANUAL or d['_key'] in MANUAL or d['name'].startswith(('b3HullMap','b3MeshMap','b3MaterialMap','b3VertexMap','b3NameMap','vt_','b3Rec'))
WIDE={'src/wide4.c':'4','src/wide8.c':'8'}
WT=set('b3FloatW b3Vec3W b3Vec2W b3QuatW b3SymMatrix2W b3SymMatrix3W b3Matrix3W b3ContactConstraintPointWide b3ContactManifoldWide b3ContactConstraintWide b3ConvexConstraintWide b3BodyStateW'.split())
class Tr:
    def __init__(s,asts):
        s.asts=asts; s.funcs={}; s.records={}; s.enums={}; s.enumconst={}; s.decls={}; s.typedefs={}
        s.globals={}; s.ids={}; s.arr=set(); s.esc=set(); s.edges=[]; s.order=collections.defaultdict(list)
        s.consts={}; s.problems=[]; s.need_copy=set(); s.const_slot={}
        for tu in WIDE:
            for d in asts.get(tu,()): s.wide(d,WIDE[tu])
        for tu,ds in asts.items():
            s.curtu=tu
            for d in ds: s.top(tu,d)
        for tu,ds in asts.items(): s.paramids(tu,ds)
        s.infer()
    # ---- collection
    def wide(s,n,w):
        "resolve per width type names"
        t=n.get('type')
        for o in (t,n.get('argType')):
            if o:
                for k in o:
                    if isinstance(o[k],str) and 'W' in o[k]: o[k]=re.sub(r'\b(b3\w+?)(W|Wide)\b(?!\()',lambda m:m.group(1)+'W'+w if m.group(1)+m.group(2) in WT else m.group(0),o[k])
        for c in inner(n): s.wide(c,w)
    def fkey(s,d,f):
        n=d['name']
        if d.get('storageClass')=='static' and f.endswith('.c'): return n+'@'+f
        if f.endswith('_wide.inl') and s.curtu in WIDE: return n if n.endswith(WIDE[s.curtu]) and not n.endswith('W'+WIDE[s.curtu]) and d.get('storageClass')!='static' else n+'@'+s.curtu
        return n
    def top(s,tu,d):
        l=ex(d.get('loc')) or beg(d)
        if not l: return
        f=norm(l[0]); k=d['kind']; f0=f
        if f.endswith('_wide.inl') and tu in WIDE: f=f+'#'+WIDE[tu]
        s.ids[(tu,d['id'])]=d
        if k!='TypedefDecl' and k!='RecordDecl': s.lastanon=None
        if k=='FunctionDecl':
            key=s.fkey(d,f0); body=[c for c in inner(d) if c['kind']=='CompoundStmt']
            d['_file']=f; d['_key']=key; d['_tu']=tu
            if body:
                if key not in s.funcs: s.funcs[key]=d; s.order[f].append(d)
            else: s.decls.setdefault(key,d)
        elif k=='RecordDecl':
            n=d.get('name')
            if n is None:
                d['_anon']=True; s.lastanon=d; return
            if d.get('completeDefinition') and n not in s.records: d['_file']=f; s.records[n]=d
        elif k=='TypedefDecl':
            t=d['type']['qualType']
            s.typedefs[d['name']]=t
            a=getattr(s,'lastanon',None); s.lastanon=None
            if a is not None and d['name'] not in s.records and a.get('completeDefinition') and beg(a)[1]>=beg(d)[1] and beg(a)[0]==beg(d)[0]: a['name']=d['name']; a['_file']=f; s.records[d['name']]=a
        elif k=='EnumDecl':
            n=d.get('name') or ENUM_NAMES.get(inner(d)[0]['name'],None)
            if n and n not in s.enums: d['_file']=f; s.enums[n]=d
            for c in inner(d):
                if c['kind']=='EnumConstantDecl': s.enumconst[c['name']]=n
        elif k=='VarDecl':
            d['_file']=f
            key=d['name']+('@'+f if f.endswith('.c') else '')
            if key not in s.globals: s.globals[key]=d; s.order[f].append(d)
    def paramids(s,tu,ds):
        s.slotof=getattr(s,'slotof',{})
        for d in ds:
            if d['kind']=='FunctionDecl' and '_key' in d:
                i=0
                for c in inner(d):
                    if c['kind']=='ParmVarDecl':
                        s.slotof[(tu,c['id'])]=('param',d['_key'],i); i+=1
                s.ids[(tu,d['id'])]=d
            elif d['kind']=='VarDecl': s.slotof[(tu,d['id'])]=('glob',d['name'],d['_file'] if d['_file'].endswith('.c') else '')
    # ---- inference
    def callee(s,tu,n):
        c=strip(inner(n)[0])
        while c['kind'] in('ImplicitCastExpr','ParenExpr'): c=inner(c)[0]
        if c['kind']=='DeclRefExpr' and c['referencedDecl']['kind']=='FunctionDecl':
            r=c['referencedDecl']; d=s.ids.get((tu,r['id']))
            return (d['_key'] if d else r['name']),r['name']
        return None,None
    def rec_of(s,n):
        """record name of member expression base"""
        b=inner(n)[0]; t=T(b['type'].get('desugaredQualType',b['type']['qualType']))
        if b['type']['qualType'].startswith('b3DynamicArray_'): return b['type']['qualType'].rstrip(' *')
        m=re.match(r'(?:const )?(?:struct )?(\w+)',t.raw); return stripq(T(b['type']).base).split('::')[0].split('(')[0].strip() if not t.fn else m.group(1)
    def slot(s,tu,n):
        n=strip(n)
        k=n['kind']
        if k=='ImplicitCastExpr' and n.get('castKind')=='ArrayToPointerDecay':
            n=strip(inner(n)[0],False); k=n['kind']
            if k!='DeclRefExpr': return None
        if k=='DeclRefExpr':
            r=n['referencedDecl']
            if r['kind']=='FunctionDecl': return None
            return s.slotof.get((tu,r['id']),('var',tu,r['id']))
        if k=='MemberExpr': return ('field',s.rec_of(n),n.get('name',''))
        if k=='CallExpr':
            key,nm=s.callee(tu,n)
            if key: return ('ret',key)
        return None
    def isptr(s,n):
        t=n['type']; q=t.get('desugaredQualType',t['qualType']); return q.rstrip().endswith('*') or '(*' in q or '*' in re.sub(r'\bconst$','',q.rstrip())[-2:]
    def need(s,tu,n,why='arr'):
        """expression n is used as an array"""
        n=strip(n); k=n['kind']
        if k=='ConditionalOperator':
            for c in inner(n)[1:]: s.need(tu,c,why)
            return
        sl=s.slot(tu,n)
        if sl: s.arr.add(sl); 
        if sl and why=='esc': s.esc.add(sl)
    def flow(s,tu,dst,n):
        n0=n; n=strip(n)
        if n['kind']=='ConditionalOperator':
            for c in inner(n)[1:]: s.flow(tu,dst,c)
            return
        if n['kind']=='BinaryOperator' and n['opcode'] in('+','-') and s.isptr(n):
            for c in inner(n):
                if s.isptr(c): s.flow(tu,dst,c)
            return
        if n['kind']=='UnaryOperator' and n['opcode']=='&' and dst and (dst in SLC or (dst[0]=='field' and s.fieldarr(dst))):
            c=strip(inner(n)[0],False)
            if c['kind']=='ArraySubscriptExpr': s.flow(tu,dst,inner(c)[0])
            return
        sl=s.slot(tu,n)
        if sl and dst: s.edges.append((dst,sl))
    def manualkinds(s):
        "the hand written signatures decide the pointer kinds of manual functions"
        import conf
        def kind(p):
            p=p.strip()
            if p.startswith(('ref ','in ','out ')): return 'REF'
            if p.startswith(('Span<','ReadOnlySpan<')): return 'SPAN'
            y=p if p.endswith(('>',']')) else p.rsplit(' ',1)[0]
            if y.endswith(']'): return 'ARR'
            if y.startswith('B3Slice<'): return 'SLC'
            if y=='B3WideConstraints': return '='+y
            return {'object':'OBJ','string':'STR'}.get(y)
        for key,d in s.funcs.items():
            x=conf.MANUALTEXT.get(key) or conf.MANUALTEXT.get(d['name'])
            if not x: continue
            m=re.search(r'(?:public|private|internal) static (?:unsafe )?(.*?) '+re.escape(d['name'])+r'(?:<\w+>)?\((.*?)\)\s*(?:where.*?)?\n\s*\{',x,re.S)
            if not m: continue
            k=kind(m[1]+' x') if not m[1].startswith('ref') else 'REF'
            if k and '*' in d['type']['qualType'].split('(')[0]: FORCE.setdefault(('ret',key),k)
            ps=re.split(r',(?![^<]*>)',m[2]) if m[2].strip() else []
            cp=[c for c in inner(d) if c['kind']=='ParmVarDecl']
            for i,(p,c) in enumerate(zip(ps,cp)):
                k=kind(' '.join(p.split()))
                if k and T(c['type']).ptr:
                    FORCE.setdefault(('param',key,i),k)
                    if k=='SPAN': s.arr.add(('param',key,i))
                    if k in('ARR','SLC'): s.arr.add(('param',key,i)); s.esc.add(('param',key,i))
    def infer(s):
        s.manualkinds()
        for d in list(s.funcs.values()):
            if skipfn(d): continue
            s.cur=d; s.walk(d['_tu'],d)
        for k in ARR: s.arr.add(k)
        for k in ESC: s.arr.add(k); s.esc.add(k)
        ch=True
        while ch:
            ch=False
            for a,b in s.edges:
                if (a in s.arr or (a[0]=='field' and s.fieldarr(a))) and b not in s.arr and b not in FORCE: s.arr.add(b); ch=True
                if (a in s.esc or (a[0]=='field' and s.fieldarr(a))) and b not in s.esc and b not in FORCE: s.esc.add(b); ch=True
    def fieldarr(s,a):
        if a in SLC: return True
        if a in FORCE: return FORCE[a]=='ARR'
        t=s.fieldtype(a)
        return bool(t and t.ptr==1 and not t.fn and t.base!='void' and not is_class(t.base) and t.base!='char')
    def fieldtype(s,a):
        r=s.records.get(a[1])
        if a[1].startswith('b3DynamicArray_') and a[2]=='data': return T(a[1][15:]+' *')
        if not r: return None
        def find(r):
            for c in inner(r):
                if c['kind']=='FieldDecl' and c.get('name')==a[2]: return T(c['type'])
                if c['kind']=='RecordDecl':
                    x=find(c)
                    if x: return x
        return find(r)
    def walk(s,tu,n):
        k=n['kind']; ch=inner(n)
        if k=='ArraySubscriptExpr':
            if not(strip(ch[1])['kind']=='IntegerLiteral' and strip(ch[1])['value']=='0'): s.need(tu,ch[0])
        elif k in('BinaryOperator','CompoundAssignOperator'):
            op=n['opcode']
            if op in('+','-','+=','-=','<','>','<=','>='):
                for c in ch:
                    if s.isptr(c): s.need(tu,c)
            if op=='=' and s.isptr(ch[0]): s.flow(tu,s.slot(tu,ch[0]),ch[1])
        elif k=='UnaryOperator' and n['opcode'] in('++','--') and s.isptr(ch[0]): s.need(tu,ch[0])
        elif k=='VarDecl' and ch and s.isptr(n): s.flow(tu,('var',tu,n['id']),ch[-1])
        elif k=='ReturnStmt' and ch and s.isptr(ch[0]): s.flow(tu,('ret',s.cur['_key']),ch[0])
        elif k=='CallExpr':
            key,nm=s.callee(tu,n); args=ch[1:]
            if nm in('memcpy','memset','memmove','memcmp'):
                sz=args[2]
                if s.sizeinfo(sz)[0]!='1':
                    for a in args[:2]:
                        if s.isptr(a): s.need(tu,a)
            elif nm=='x_arr_append': s.need(tu,args[1])
            elif nm=='x_grow': s.need(tu,args[0],'esc')
            elif key:
                for i,a in enumerate(args):
                    if s.isptr(a): s.flow(tu,('param',key,i),a)
        elif k=='InitListExpr':
            r=s.records.get(stripq(n['type']['qualType']))
            if r:
                fs=[c for c in inner(r) if c['kind']=='FieldDecl']
                for f,c in zip(fs,ch):
                    if s.isptr(c): s.flow(tu,('field',r['name'],f.get('name','')),c)
        for c in ch: s.walk(tu,c)
    def sizeinfo(s,n):
        """returns (count code or '1' or None, C type) for a byte size expression"""
        n0=n
        while n['kind'] in('ImplicitCastExpr','CStyleCastExpr','ParenExpr'): n=inner(n)[0]
        if n['kind']=='UnaryExprOrTypeTraitExpr' and n.get('name')=='sizeof':
            t=n.get('argType')
            if t: return '1',T(t['qualType']).base if not T(t['qualType']).ptr else t['qualType']
            a=inner(n)[0]; 
            tt=T(a['type'])
            if tt.dims: return str(tt.dims[0]),tt.base
            return '1',a['type']['qualType']
        if n['kind']=='BinaryOperator' and n['opcode']=='*':
            a,b=inner(n)
            for x,y in((a,b),(b,a)):
                c,t=s.sizeinfo(x)
                if t and c=='1': return y,t
        return None,None
    # ---- kinds
    def kind(s,sl,t):
        """kind of pointer slot of C type t"""
        if sl in SLC: return 'SLC'
        if sl in FORCE: return FORCE[sl]
        if t.base=='b3MeshNode' and t.ptr==1 and sl and sl[0]!='field': return 'REF'
        if t.fn: return 'DEL'
        if t.dims: return 'SPAN'
        if t.ptr==1 and t.base in('void',): return 'OBJ'
        if t.ptr==1 and t.base in('char',): return 'STR'
        if t.ptr>=2: return 'ARR' if sl in s.esc or (sl and sl[0]=='field') else 'SPAN' if sl in s.arr else 'REF'
        if is_class(t.base):
            return 'ARR' if sl in s.arr and t.base not in BLOBS else 'CLASS'
        if sl and sl[0]=='field': return 'ARR'
        if sl in s.esc: return 'ARR'
        if sl in s.arr: return 'SPAN'
        return 'REF'
    def elem(s,t):
        if t.ptr>=2:
            u=T(t.raw); u.ptr-=1
            if u.ptr==1 and not is_class(u.base) and u.base not in('void','char'): return 'B3Slice<%s>'%ctype_base(u.base)
            return s.cs(u,None)
        return ctype_base(t.base)
    def cs(s,t,sl,where='var'):
        """C# type for C type in given place"""
        if t.fn: return s.fnty(t)
        if t.dims and not t.ptr:
            e=ctype_base(t.base)
            if where=='param': return ('ReadOnlySpan<%s>' if t.const else 'Span<%s>')%e
            for d in reversed(t.dims): FIXED.add(d); e='B3FixedArray%d<%s>'%(d,e)
            return e
        if t.dims and t.ptr:
            u=T(t.raw); u.dims=[]; e=s.cs(u,None)
            if e.endswith('[]') and not is_class(u.base): e='B3Slice<%s>'%e[:-2]
            FIXED.add(t.dims[0]); return 'B3FixedArray%d<%s>'%(t.dims[0],e)
        if not t.ptr: return ctype_base(t.base)
        k=s.kind(sl,t) if sl else ('CLASS' if is_class(t.base) and t.ptr==1 else 'OBJ' if t.base=='void' else 'STR' if t.base=='char' else 'ARR')
        if k=='OBJ': return 'object'
        if k=='STR': return 'string'
        if k.startswith('='): return k[1:]
        if k=='CLASS': return ctype_base(t.base)
        e=s.elem(t)
        if k=='ARR': return e+'[]'
        if k=='SLC': return 'B3Slice<%s>'%e
        if k=='SPAN': return ('ReadOnlySpan<%s>' if t.const else 'Span<%s>')%e
        if k=='REF':
            if where=='param': return ('in ' if t.const else 'ref ')+e
            return ('ref readonly ' if t.const else 'ref ')+e
        raise Exception(k)
    def fnty(s,t):
        b=stripq(t.base.split('(')[0] if '(' in t.base else t.base)
        if t.base in FN_TYPEDEF or b in FN_TYPEDEF: return FN_TYPEDEF.get(t.base) or FN_TYPEDEF[b]
        return 'Delegate /*%s*/'%t.raw
