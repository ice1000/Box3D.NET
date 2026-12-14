"""Generate the Box3D.NET sources.  python gen.py [--only lib|shared|test]"""
import re,os,sys,collections,html
import load,conf,tr,patches,nunit
from emit import *
OUT=tr.S and __import__('paths').ROOT
LIB=OUT+'/src/Box3D.NET/Source'; SHARED=OUT+'/src/Box3D.NET.Shared'; TEST=OUT+'/test/Box3D.NET.Test'
HEAD='''// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

'''
CLS={'math_functions':'B3MathFunction','math_internal':'B3MathFunction','body':'B3Bodies','physics_world':'B3Worlds','id':'B3Ids','ctz':'B3CTZs','base':'B3Cores','core':'B3Cores','collision':'B3Collisions','types':'B3Types','constants':'B3Constants','mesh':'B3Meshes','hull':'B3Hulls','box3d':'B3Worlds','platform':'B3Atomics','algorithm':'B3Algorithms','parallel_for':'B3ParallelFors','arena_allocator':'B3ArenaAllocators','block_allocator':'B3BlockAllocators','constraint_graph':'B3ConstraintGraphs','container':'B3Arrays','manifold':'B3Manifolds','height_field':'B3HeightFields','simd':'B3Simds','name_cache':'B3NameCaches','aabb':'B3AABBs','id_pool':'B3IdPools','bitset':'B3BitSets','dynamic_tree':'B3DynamicTrees','broad_phase':'B3BroadPhases'}
def camel(s): return ''.join(p[:1].upper()+p[1:] for p in s.split('_'))
def clsof(f):
    b=f.split('/')[-1]; w=''
    if '#' in b: b,w=b.split('#')
    b=b.split('.')[0]
    if f.startswith('test/'): return camel(b[5:] if b.startswith('test_') else b)+'Test' if b!='test_macros' else 'TestMacros'
    if f.startswith('shared/'): return {'human':'Humans','wagon':'Wagons'}.get(b) or camel(b)
    if w: return {'contact_solver_wide':'B3ContactSolverWide','convex_manifold_wide':'B3ConvexManifoldWide'}[b]+w
    return CLS.get(b) or 'B3'+camel(b)+'s'
def where(f): return 'test' if f.startswith('test') else 'shared' if f.startswith('shared') else 'lib'
DIR={'lib':LIB,'shared':SHARED,'test':TEST}
NS={'lib':'Box3D.NET','shared':'Box3D.NET.Shared','test':'Box3D.NET.Test'}
class Gen:
    def __init__(g):
        g.X=x=load.load(); g.members=collections.OrderedDict(); g.owner={}; g.files={}; g.prob=[]; g.hand=set(); g.types={}
        for d in (LIB,SHARED,TEST):
            if os.path.isdir(d):
                for f in os.listdir(d):
                    if f.endswith('.cs'):
                        t=open(d+'/'+f,encoding='utf-8-sig').read()
                        if 'Generated from box3d' not in t:
                            g.hand.add(d+'/'+f); m=re.search(r'static (?:partial )?class (\w+)',t)
                            if m:
                                g.reg(m.group(1),t)
                                if not hasattr(g,'handw'): g.handw={}
                                g.handw[m.group(1)]={LIB:'lib',SHARED:'shared',TEST:'test'}[d]
                            for n in re.findall(r'\b(?:struct|class|enum) (\w+)',t): g.types[n]=1
    def reg(g,c,t):
        for n in re.findall(r'^\s*(?:public|internal) (?:const |static |readonly |unsafe |ref |partial )*[\w<>\[\], .]+? (@?\w+)\s*(?:<\w[\w, ]*>)?\s*(?:\(|=|;|\{|$)',t,re.M): g.owner.setdefault(n,set()).add(c)
    def add(g,c,w,t): g.members.setdefault((w,c),[]).append(t)
    def run(g):
        x=g.X
        for key,d in x.funcs.items():
            f=d['_file']
            if key in conf.DROP or d['name'] in conf.DROP or f.split('/')[-1] in conf.SKIPFILES or f.startswith('src/simd_'): continue
            if d['name'].startswith(('b3HullMap','b3MeshMap','b3MaterialMap','b3VertexMap','b3NameMap','vt_','b3Rec')): continue
            c=clsof(f)
            if key in conf.MANUAL or d['name'] in conf.MANUAL:
                t=conf.MANUALTEXT[key if key in conf.MANUALTEXT else d['name']]; x.cur=d
                if not t.strip(): continue
                t='\n'.join(x.doc(d,'        ')+[t])
            else:
                x.problems=[]; t=x.func(d)
                g.prob+=[(key,p[1]) for p in x.problems]
            if d['name'] in conf.MESHFN:
                m=conf.MESHFN[d['name']]
                t=re.sub(r'B3MeshNode\[\]\[\] stack = .*?(\d+)\D*;',r'Span<int> stack = stackalloc int[\1];',t)
                t=re.sub(r'B3FixedArray(\d+)<B3MeshNode\[\]> stack = default;',r'Span<int> stack = stackalloc int[\1];',t)
                t=re.sub(r'stack\[count\+\+\] = new\[\] \{ (.*?) \};',r'stack[count++] = b3GetMeshNodeIndex(%s, \1);'%m,t)
                t=re.sub(r'stack\[--count\]\[0\]','b3GetMeshNodes(%s)[stack[--count]]'%m,t)
            for a,b in conf.PATCH.get(key,conf.PATCH.get(d['name'],())):
                if a not in t: g.prob.append((key,'PATCH NOT FOUND '+a))
                t=t.replace(a,b)
            if 'wide' in key and '@src/wide' in key: t=re.sub(r'\bobject (wideBase|@base)\b',r'B3WideConstraints \1',t)
            for a,b in patches.G: t=re.sub(a,b,t,flags=re.M)
            for a,b in patches.P.get(key,patches.P.get(d['name'],())):
                opt=a[0]=='?'  # leading ? marks an optional replacement
                t,k=re.subn(a[opt:],b,t,flags=re.S|re.M)
                if not k and not opt: g.prob.append((key,'regex patch not found '+a[:60]))
            if where(f)=='test':
                t=nunit.convert(d['name'],t)
                if t is None: continue
            g.add(c,where(f),(2,0,t))
        for c,t in conf.EXTRA: g.add(c,'lib' if c.startswith('B3') else 'test' if c.endswith('Test') else 'shared',(3,0,t))
        g.globals(); g.recs(); g.enums(); g.delegates(); g.consts(); g.fixed(); g.write()
    def globals(g):
        x=g.X
        for k,d in x.globals.items():
            f=d['_file']
            if f.split('/')[-1] in conf.SKIPFILES or 'verstable' in f or 'rapidhash' in f or d['name'] in conf.DROP: continue
            if d.get('storageClass')=='extern' and any(n.split('@')[0]==d['name'] and v is not d for n,v in x.globals.items()): continue
            d['_tu']=next(t for t in x.asts if (t,d['id']) in x.ids and x.ids[(t,d['id'])] is d)
            x.cur=dict(d,_key='glob'); x.rename={}; x.heaparr={d['id']}; x.ind='        '; x.nomacro=None; x.problems=[]
            if d['name'] in conf.MANUALTEXT: s=conf.MANUALTEXT[d['name']]
            else:
                s=x.decl(d); ro='const ' in d['type']['qualType'] and '[]' not in s
                s='        public static %s%s;'%('readonly ' if ro else '',s)
                g.prob+=[(d['name'],p[1]) for p in x.problems]
            for a,b in patches.G: s=re.sub(a,b,s,flags=re.M)
            g.add(clsof(f),where(f),(1,0,'\n'.join(x.xml(x.docof(d),'        ')+[s])))
    def fieldcs(g,n,c,cls):
        x=g.X; t=T(c['type']); nm=c.get('name',''); sl=('field',n,nm)
        if t.base in x.typedefs and t.base not in TYPE_MAP and t.base not in PRIM and t.base not in x.records and t.base not in x.enums and not t.fn: t=T(c['type'].get('desugaredQualType',c['type']['qualType']))
        if (n,nm) in conf.FIELDTYPE: 
            q=conf.FIELDTYPE[(n,nm)]; q=q if isinstance(q,tuple) else (q,None); return q
        if t.fn:
            if t.base in conf.FN_TYPEDEF: return t.base,None
            q='b3'+nm if not nm.startswith('b3') else nm; g.anonfn[q]=t.raw; return q,None
        if t.dims:
            e=x.cs(T(re.sub(r'(\s*\[\d*\])+$','',t.raw)),None) if t.ptr else ctype_base(t.base)
            if is_class(t.base) and not t.ptr: return e+'[]','b3Alloc<%s>(%d)'%(e,t.dims[0])
            if cls and t.dims[0]>conf.BIGFIX: return e+'[]','new %s[%d]'%(e,t.dims[0])
            return x.cs(t,sl),None
        ty=x.cs(t,sl)
        if is_class(t.base) and not t.ptr: return ty,'new %s()'%ty
        return ty,None
    def fields(g,n,r,cls,ind='        '):
        x=g.X; out=[]; info=[]; rs=[]
        for c in inner(r):
            if c['kind']=='RecordDecl': rs.append(c)
            if c['kind']!='FieldDecl': continue
            nm=c.get('name','')
            if (n,nm) in conf.DROPFIELD: continue
            if nm=='':
                u=rs[-1]
                if n in conf.UNION:
                    q=conf.UNION[n]; un='B3%sUnion'%n[2:].replace('JointSim','Joint'); out.append(ind+'public %s %s;'%(un,q)); info.append((q,un,None)); g.union(n,un,u)
                else: a,b=g.fields(n,u,cls,ind); out+=a; info+=b
                continue
            ty,init=g.fieldcs(n,c,cls)
            if not cls and init: g.prob.append((n,'class value in struct '+nm)); 
            nm=FIELD_RENAME.get((n,nm),FLD.get(n,{}).get(nm,nm))
            b=beg(c); f=norm(b[0]); tx=src(f); e=ex(c['range'][1]) or b; o=e[1]; 
            l=tx[o:tx.find(b'\n',o)].decode('utf-8','replace'); m=re.search(r';\s*//+[!/]?<?\s*(.*)$',l.strip())
            dc=x.docof(c) or ([m.group(1)] if m else [])
            if dc and out: out.append('')
            out+=x.xml(dc,ind); out.append(ind+'public %s %s%s;'%(ty,ident(nm),' => this' if init=='=>this' else ' = '+init if init else '')); info.append((ident(nm),ty,init))
        out+=conf.EXTRAFIELDS.get(n,[])
        return out,info
    def union(g,n,un,u):
        a,b=g.fields(n,u,False)
        ex=all('[]' not in t and t not in('object','string') and t[2:] not in ('Mesh',) and not is_class('b3'+t[2:]) for _,t,_ in b)
        if ex:
            o=[]
            for l in a:
                if l.strip().startswith('public'): o.append('        [FieldOffset(0)]')
                o.append(l)
            a=o
        g.type(un,'lib',('    [StructLayout(LayoutKind.Explicit)]\n' if ex else '')+'    public struct %s\n    {\n%s\n    }\n'%(un,'\n'.join(a)))
    def type(g,n,w,t): g.types[n]=1; g.files[(w,n)]=t
    def recs(g):
        x=g.X; g.anonfn={}
        for n,r in x.records.items():
            f=r['_file']; w=where(f)
            if n in TYPE_MAP or n.startswith(('b3DynamicArray','b3Rec')) or n in conf.DROP or f.split('/')[-1] in conf.SKIPFILES or 'verstable' in f or 'rapidhash' in f or f.startswith('src/simd_'): continue
            if n.startswith(('b3HullMap','b3MeshMap','b3MaterialMap','b3VertexMap','b3NameMap','vt_')): continue
            cn=cap(n)
            if cn in g.types: continue
            if cn in conf.MANUALTEXT: g.type(cn,w,conf.MANUALTEXT[cn]+'\n'); continue
            cls=is_class(n); b=beg(r); x.cur={'name':n,'_tu':'','_key':''}
            a,info=g.fields(n,r,cls)
            t='\n'.join(x.xml(x.docof(r),'    ')+['    public %s %s%s'%('ref struct' if n in conf.REFSTRUCT else 'class' if cls else 'struct',cn,conf.BASES.get(n,'')),'    {']+a)
            if cls and n in x.need_copy|conf.COPY:
                t+='\n\n        public void CopyFrom(%s other)\n        {\n'%cn
                for nm,ty,init in info:
                    if init and ty.endswith('[]'):
                        if ty=='B3BlockAllocator[]': t+='            %s = (B3BlockAllocator[])other.%s.Clone();\n'%(nm,nm)
                        elif is_class('b3'+ty[2:-2]): t+='            for (int i = 0; i < %s.Length; ++i)\n            {\n                %s[i].CopyFrom(other.%s[i]);\n            }\n'%(nm,nm,nm); g.more.add('b3'+ty[2:-2])
                        else: t+='            Array.Copy(other.%s, %s, %s.Length);\n'%(nm,nm,nm)
                    elif init and ty in ('B3Stack','B3NameCache','B3BlockAllocator','B3Arena'): t+='            %s = other.%s;\n'%(nm,nm)
                    elif init: t+='            %s.CopyFrom(other.%s);\n'%(nm,nm); g.more.add('b3'+ty[2:])
                    else: t+='            %s = other.%s;\n'%(nm,nm)
                t+='        }\n\n        public %s Clone()\n        {\n            %s r = new %s();\n            r.CopyFrom(this);\n            return r;\n        }'%(cn,cn,cn)
            t+='\n    }\n'; g.type(cn,w,t)
        m=g.more-x.need_copy-conf.COPY
        if m:
            conf.COPY|=m
            for k in m: g.types.pop(cap(k),0)
            g.recs()
    more=set()
    def enums(g):
        x=g.X
        for n,d in x.enums.items():
            f=d['_file']; cn=cap(n)
            if cn in g.types or n in conf.DROP or 'b3Rec' in n: continue
            x.cur={'name':n,'_tu':'','_key':''}; x.nomacro=None; x.rename={}; out=[]; neg=False
            for c in inner(d):
                if c['kind']!='EnumConstantDecl': continue
                dc=x.docof(c)
                if not dc:
                    tx=src(norm(beg(c)[0])); o=beg(c)[1]; m=re.search(r',?\s*//+[!/]?<?\s*(.*)$',tx[o:tx.find(b'\n',o)].decode().strip()); dc=[m.group(1)] if m else []
                if dc and out: out.append('')
                out+=x.xml(dc,'        '); i=inner(c)
                if i:
                    v=x.E(i[0]).c; v=re.sub(r'\b%s\.'%cn,'',v)
                    if re.match(r'^0x[0-9a-fA-F]{8}$',v) and int(v,16)>0x7fffffff: v='unchecked((int)%s)'%v
                    out.append('        %s = %s,'%(c['name'],v))
                else: out.append('        %s,'%c['name'])
            g.type(cn,where(f),'\n'.join(x.xml(x.docof(d),'    ')+['    public enum %s'%cn,'    {']+out)+'\n    }\n')
    def delegates(g):
        x=g.X; out=[]; seen=set()
        def one(n,q,names,doc,ret=None):
            m=re.match(r'^(.*?)\s*(?:\(\*\))?\((.*)\)$',q); r,ps=m.group(1),m.group(2)
            ps=[p.strip() for p in ps.split(',')] if ps not in('void','') else []
            o=[]
            for i,p in enumerate(ps):
                t=T(p); k=(n,i)
                ty=conf.DELPARAM.get(k) or (x.cs(t,('fnparam',n,i),'param') if t.ptr else ctype_base(t.base))
                o.append('%s %s'%(ty,ident(names[i] if i<len(names) else 'arg%d'%i)))
            rt=T(r); rs=x.cs(rt,None) if rt.ptr else ctype_base(rt.base)
            out.extend(x.xml(doc,'    ')+['    public delegate %s %s(%s);'%(rs,n,', '.join(o)),''])
        for tu,ds in x.asts.items():
            for d in ds:
                if d['kind']=='TypedefDecl' and '(' in d['type']['qualType'] and d['name'].startswith('b3') and d['name'] not in seen and d['name'] not in conf.DROP:
                    f=norm(beg(d)[0])
                    if 'recording' in f or 'verstable' in f: continue
                    seen.add(d['name']); t=src(f)[beg(d)[1]:]; t=t[:t.find(b';')].decode(); t=t[t.rfind('('):].strip('() \n')
                    names=[re.sub(r'.*?(\w+)\s*(\[\d*\])?$',r'\1',p.strip(),flags=re.S) for p in t.split(',')] if t!='void' else []
                    x.cur={'name':d['name']}; one(d['name'],d['type']['qualType'],names,x.docof(d))
        for n,q in g.anonfn.items(): one(n,q,[],[])
        g.files[('lib','B3Delegates')]='\n'.join(out).rstrip()+'\n'; 
    def consts(g):
        x=g.X; done=set()
        while True:
            todo=[k for k in x.constnode if k not in done]
            if not todo: break
            for k in todo:
                done.add(k); n=x.constnode[k]
                while n['kind']=='ImplicitCastExpr': n=inner(n)[0]
                f=x.macros[k][0]
                if k in g.owner or k in conf.DROP: continue
                x.nomacro=k; x.cur={'name':k,'_tu':'','_key':''}; x.rename={}; x.heaparr=set(); x.ind='        '; x.problems=[]
                v=x.E(n); ty=x.ct(n); g.prob+=[(k,p[1]) for p in x.problems]
                if re.search(r'\((?!int|float|uint|byte|ulong|ushort)[^()]*\)|b3_|new |\w\(',v.c) and re.search(r'b3\w+|new |Create',v.c): s='        public static %s %s => %s;'%(ty,k,v.c)
                elif v.t=='*' or ty=='*': continue
                else: s='        public const %s %s = %s;'%(ty,k,x.co(v,ty).c)
                s=re.sub(r'B3_CHILD_POWER = .*','B3_CHILD_POWER = 64 - 2 * B3_SHAPE_POWER;',s)
                d=x.xml(x.rawcomment(f,tr.src(f).rfind(b'\n',0,next(o for (ff,o),(kk,_) in Emit.macdef.items() if kk==k and ff==f)))+[] if False else [],'        ')
                w=where(f); c='B3Constants' if w=='lib' else clsof(f); g.add(c,w,(0,0,'\n'.join(d+[s]))); 
        x.nomacro=None
        # a constant that uses a property must be a property too
        allprops=set(re.findall(r'public static \w+ (\w+) =>','\n'.join(m[-1] for ms in g.members.values() for m in ms)))
        for (w,c),ms in g.members.items():
            while True:
                props=allprops|set(re.findall(r'public static \w+ (\w+) =>','\n'.join(m[-1] for m in ms))); n=0
                for i,m in enumerate(ms):
                    h=re.match(r'(\s*public )const (\w+ \w+) = (.*);$',m[-1],re.S)
                    if h and props&set(re.findall(r'\w+',h[3])): ms[i]=m[:-1]+('%sstatic %s => %s;'%h.groups(),); n=1
                if not n: break
    def fixed(g):
        for n in sorted(conf.FIXED):
            cn='B3FixedArray%d'%n
            g.type(cn,'lib','    /// <summary>\n    /// Inline storage for %d elements, like a C array member\n    /// </summary>\n    [InlineArray(Size)]\n    public struct %s<T>\n    {\n        public const int Size = %d;\n\n        private T _element0;\n    }\n'%(n,cn,n))
    def usings(g,t,c,w):
        u=[]
        for a,b in (('System.IO',r'\b(File|Stream\w+)\b'),('System.Globalization',r'\bCultureInfo\b'),('System',r'\b(String\w+Options|\w+Exception)\b|\b(MathF?|Span|ReadOnlySpan|Array|Console|IntPtr|Random|Func|Action)\b|AsSpan'),('System.Numerics',r'\bVector[234]\b'),('System.Diagnostics',r'\[Conditional'),('System.Runtime.CompilerServices',r'\bUnsafe\.|MethodImpl|InlineArray'),('System.Runtime.InteropServices',r'StructLayout|FieldOffset|MemoryMarshal'),('System.Runtime.Intrinsics',r'\bVector(128|256)\b'),('System.Runtime.Intrinsics.X86',r'\b(Sse|Avx2)\.'),('System.Collections.Generic',r'\b(Dictionary|List)<')):
            if re.search(b,t): u.append('using %s;'%a)
        cs={}; ow=g.classw
        for n in set(re.findall(r'(?<![.\w])@?[A-Za-z_]\w*',t)):
            for o in g.owner.get(n,()):
                if ow.get(o,'lib') in ('lib',w) or (w=='test' and ow[o]=='shared'): cs[o]=1
        if c in cs: del cs[c]
        for q in sorted(cs): u.append('using static %s.%s;'%(NS[ow.get(q,'lib')],q))
        if w!='lib': u.append('using Box3D.NET;'); 
        if w=='test': u+=['using Box3D.NET.Shared;','using NUnit.Framework;']
        return '\n'.join(sorted(set(u),key=lambda l:('static' in l,l)))
    def write(g):
        g.classw={**getattr(g,'handw',{}),**{c:w for w,c in g.members}}; body={}
        for (w,c),ms in g.members.items():
            ms.sort(key=lambda m:m[0]); t=''
            for i,m in enumerate(ms):
                if i: t+='\n' if m[0]<2 and ms[i-1][0]==m[0] and '\n' not in m[2] else '\n\n'
                t+=m[2]
            part='partial ' if any(h.endswith('/'+c+'.Manual.cs') for h in g.hand) else ''
            if w=='test': t='    public class %s\n    {\n%s\n    }\n'%(c,t)
            else: t='    public static %sclass %s\n    {\n%s\n    }\n'%(part,c,t)
            body[(w,c)]=t; g.reg(c,t)
        g.files.update(body); keep=set()
        for (w,n),t in g.files.items():
            p=DIR[w]+'/'+n+'.cs'; keep.add(p)
            if p in g.hand: g.prob.append((n,'hand written file wins')); continue
            u=g.usings(t,n,w); s=HEAD+(u+'\n\n' if u else '')+'namespace %s\n{\n%s}\n'%(NS[w],t)
            os.makedirs(DIR[w],exist_ok=True)
            if not os.path.exists(p) or open(p,encoding='utf-8').read()!=s: open(p,'w',encoding='utf-8',newline='\n').write(s)
        for d in DIR.values():
            if os.path.isdir(d):
                for f in os.listdir(d):
                    p=d+'/'+f
                    if f.endswith('.cs') and p not in keep and p not in g.hand: os.remove(p)
if __name__=='__main__':
    g=Gen(); g.run()
    with open(tr.S+'/problems.txt','w',encoding='utf-8') as f:
        for p in g.prob: f.write('%s | %s\n'%p)
    print(len(g.files),'files',len(g.prob),'problems; see',tr.S+'/problems.txt')
