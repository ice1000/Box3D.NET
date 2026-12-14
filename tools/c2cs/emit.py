import re,html
from tr import *
import conf
BP={'*':2,'/':2,'%':2,'+':3,'-':3,'<<':4,'>>':4,'<':5,'>':5,'<=':5,'>=':5,'==':6,'!=':6,'&':7,'^':8,'|':9,'&&':10,'||':11}
RANK={'sbyte':1,'byte':1,'short':2,'ushort':2,'int':3,'uint':3,'long':4,'ulong':4}
IMPL={('sbyte','short'),('sbyte','int'),('sbyte','long'),('byte','short'),('byte','ushort'),('byte','int'),('byte','uint'),('byte','long'),('byte','ulong'),
('short','int'),('short','long'),('ushort','int'),('ushort','uint'),('ushort','long'),('ushort','ulong'),('int','long'),('uint','long'),('uint','ulong'),('float','double')}
for a in RANK: IMPL|={(a,'float'),(a,'double')}
RNG={'sbyte':(-128,127),'byte':(0,255),'short':(-2**15,2**15-1),'ushort':(0,2**16-1),'int':(-2**31,2**31-1),'uint':(0,2**32-1),'long':(-2**63,2**63-1),'ulong':(0,2**64-1)}
class X:
    # n is the type that C# gives the text. It differs from t when C# converts implicitly.
    __slots__=('c','p','t','v','raw','n')
    def __init__(s,c,p,t,v=None,raw=None,n=None): s.c=c; s.p=p; s.t=t; s.v=v; s.raw=raw; s.n=n or t
    def at(s,p): return s.c if s.p<=p else '('+s.c+')'
FLD={'b3Vec3':{'x':'X','y':'Y','z':'Z'},'b3Vec2':{'x':'X','y':'Y'},'b3Pos':{'x':'X','y':'Y','z':'Z'}}
MATH={'sqrtf':'MathF.Sqrt','fabsf':'MathF.Abs','sinf':'MathF.Sin','cosf':'MathF.Cos','tanf':'MathF.Tan','atan2f':'MathF.Atan2','acosf':'MathF.Acos','asinf':'MathF.Asin','atanf':'MathF.Atan','floorf':'MathF.Floor','ceilf':'MathF.Ceiling','roundf':'MathF.Round','remainderf':'MathF.IEEERemainder','powf':'MathF.Pow','expf':'MathF.Exp','logf':'MathF.Log','fminf':'MathF.Min','fmaxf':'MathF.Max','abs':'Math.Abs','sqrt':'Math.Sqrt','fabs':'Math.Abs','sin':'Math.Sin','cos':'Math.Cos','isnan':'float.IsNaN','isinf':'float.IsInfinity','isfinite':'float.IsFinite','llabs':'Math.Abs'}
SYSCONST={'FLT_MAX':'float.MaxValue','FLT_EPSILON':'FLT_EPSILON','FLT_MIN':'FLT_MIN','INT_MAX':'int.MaxValue','INT32_MAX':'int.MaxValue','INT_MIN':'int.MinValue','UINT32_MAX':'uint.MaxValue','UINT64_MAX':'ulong.MaxValue','UINT16_MAX':'ushort.MaxValue','UINT8_MAX':'byte.MaxValue','INFINITY':'float.PositiveInfinity','NAN':'float.NaN','DBL_MAX':'double.MaxValue','INT8_MAX':'sbyte.MaxValue','INT64_MAX':'long.MaxValue','NULL':None}
ALLOCS=('b3Alloc','b3AllocZero','x_grow','b3GrowAlloc','b3GrowAllocZeroed','b3StackAlloc','b3Bump','malloc','calloc')
class Emit(Tr):
    cur=None
    def err(s,m):
        s.problems.append((s.cur['name'] if s.cur else '?',m)); return '/*FIXME %s*/'%m.replace('*/','* /')
    # --- helpers
    def ct(s,n):
        """C# value type of C expression node ('*' for pointers, arrays, functions)"""
        q=n['type']; t=T(q)
        if t.base in s.typedefs and t.base not in TYPE_MAP and t.base not in PRIM and t.base not in s.records and t.base not in s.enums: t=T(q.get('desugaredQualType',q['qualType']))
        if t.ptr or t.fn or t.dims: return '*'
        return ctype_base(t.base)
    def isenum(s,t): return bool(t) and (t in s.enums or (t.startswith('B3') and 'b3'+t[2:] in s.enums))
    def co(s,x,t):
        """coerce x to C# type t"""
        if x.t==t or t in('*','void',None): return x
        if isinstance(x.v,int) and not isinstance(x.v,bool):
            if t in RNG:
                lo,hi=RNG[t]
                if lo<=x.v<=hi and re.fullmatch(r'\d+(u|ul|L)',x.c) and x.t!=t: return X(x.c.rstrip('ulL'),x.p,t,x.v,n='lit')
                if lo<=x.v<=hi: return X(x.c,x.p,t,x.v,n='lit' if x.n in('int','lit') else x.n)
                return X('unchecked((%s)%s)'%(t,x.at(1)),0,t)
            if t in('float','double'):
                return X(x.c+('.0f' if t=='float' else '.0') if re.match(r'^-?\d+$',x.c) else x.c,x.p,t)
        if t=='bool':
            if x.v in(0,1) and x.t in RANK: return X('true' if x.v else 'false',0,'bool')
            if x.t in RANK or x.t in('float','double') or s.isenum(x.t): return X('%s != 0'%x.at(6),6,'bool')
            return x
        if x.t=='bool' and (t in RANK or t in('float','double')):
            if t in('byte','sbyte','short','ushort'): return X('(%s)(%s ? 1 : 0)'%(t,x.at(11)),1,t)
            a,b={'float':('1.0f','0.0f'),'double':('1.0','0.0'),'uint':('1u','0u'),'ulong':('1ul','0ul')}.get(t,('1','0'))
            return X('%s ? %s : %s'%(x.at(11),a,b),12,t)
        if (x.t,t) in IMPL: return X(x.c,x.p,t,n=x.n)
        num=lambda q:q in RANK or q in('float','double') or s.isenum(q)
        if num(x.t) and num(t):
            if x.raw is not None and x.raw.t==t: return x.raw
            y=x.raw if x.raw is not None else x
            r=X('(%s)%s'%(t,y.at(1)),1,t)
            if s.isenum(y.t): r.raw=y
            return r
        return x
    def macro(s,n):
        """if the whole node is the expansion of one object like macro give its name"""
        a,b=n['range']
        if not isinstance(a,dict): return None
        x,y=sp(a),sp(b); p,q=a.get('ex'),ex(b)
        if x and y and x[1]==y[1] and n['kind'] in('BinaryOperator','CallExpr','ConditionalOperator','ArraySubscriptExpr','MemberExpr'): return None
        if p and q and p[1]!=q[1]: return None
        if x and y and x[0] and 'csrc' in x[0].replace('\\','/'):
            h=s.macdef.get((norm(x[0]),x[1]))
            if h and x[0]==y[0] and h[1]==y[1]+y[2]: return h[0]
        if a['arg']: return None
        e=a['ex']; f=ex(b)
        if not e or not f or e[1]!=f[1]: return None
        t=tok(e)
        if not t or not re.match(r'^[A-Za-z_]\w*$',t): return None
        if t in SYSCONST: return t
        if t in s.macros: return t
        return None
    def lit(s,n):
        l=n['range'][0]; t=tok(sp(l)) if l else None
        k=n['kind']
        if k=='IntegerLiteral':
            v=int(n['value']); ty=s.ct(n)
            m=re.match(r"^(0[xX][0-9A-Fa-f]+|\d+)[uUlL]*$",t or '')
            b=m.group(1) if m else str(v)
            b+={'uint':'u','ulong':'ul','long':'L'}.get(ty,'')
            return X(b,0,ty,v)
        if k=='FloatingLiteral':
            ty=s.ct(n)
            if not t or not re.match(r'^[\d.]+([eE][-+]?\d+)?[fF]?$',t): t=repr(float(n['value']))
            t=re.sub(r'\.($|[eE])',r'.0\1',t.rstrip('fF'))
            if t.startswith('.'): t='0'+t
            return X(t+('f' if ty=='float' else ''),0,ty)
        if k=='CharacterLiteral':
            c=chr(n['value']); return X("(byte)'%s'"%{'\0':'\\0','\n':'\\n','\\':'\\\\',"'":"\\'"}.get(c,c),1,'byte')
        return X(re.sub(r'\\0','',n['value']),0,'string')
    # --- values
    def E(s,n):
        k=n['kind']
        m=s.macro(n) if k!='CallExpr' else None
        if m and m!='NULL' and s.nomacro!=m:
            t=s.ct(n)
            if t not in('*','void'):
                if m=='B3_NULL_INDEX': s.constnode.setdefault(m,n); return X(m,0,'int')
                if m in SYSCONST: return X(SYSCONST[m],0,t)
                s.constnode.setdefault(m,n); return X(m,0,t)
        f=getattr(s,'e_'+k,None)
        if not f: return X(s.err('expr '+k),0,'?')
        return f(n)
    def e_IntegerLiteral(s,n): return s.lit(n)
    e_FloatingLiteral=e_CharacterLiteral=e_StringLiteral=e_IntegerLiteral
    def e_ParenExpr(s,n):
        x=s.E(inner(n)[0])
        if x.p==0: return x
        return X('('+x.c+')',0,x.t,x.v)
    def e_ExprWithCleanups(s,n): return s.E(inner(n)[0])
    e_MaterializeTemporaryExpr=e_ExprWithCleanups
    def e_ChooseExpr(s,n):
        f,o,l=beg(n); b=src(norm(f)); m=re.match(r'(isnan|isinf|isfinite)\s*\(\s*([\w.>-]+)\s*\)',b[o:o+80].decode())
        if not m: return X(s.err('choose'),0,'bool')
        a=m.group(2).replace('->','.'); a=re.sub(r'\.([xyz])\b',lambda q:'.'+q.group(1).upper(),a)
        return X('%s(%s)'%(MATH[m.group(1)],a),0,'bool')
    def e_ConstantExpr(s,n): return s.E(inner(n)[0])
    def e_CStyleCastExpr(s,n): return s.e_ImplicitCastExpr(n,True)
    def e_ImplicitCastExpr(s,n,explicit=False):
        ck=n['castKind']; c=inner(n)[0]
        if ck in('LValueToRValue','NoOp','FunctionToPointerDecay','BuiltinFnToFnPtr','ToVoid'):
            if ck=='LValueToRValue' and s.isptr(n): return s.P(c)
            return s.E(c)
        if ck in('IntegralCast','IntegralToFloating','FloatingToIntegral','FloatingCast','IntegralToBoolean','FloatingToBoolean','BooleanToSignedIntegral'):
            x=s.E(c); t=s.ct(n)
            if x.t=='bool' and not explicit and t in('int','bool'): return x
            if ck=='FloatingToIntegral' or (ck=='FloatingCast' and t=='float'):
                if x.t==t: return x
                return X('(%s)%s'%(t,x.at(1)),1,t)
            return s.co(x,t)
        if ck=='PointerToBoolean': return s.nulltest(c,False)
        if ck in('NullToPointer','BitCast','ArrayToPointerDecay'): return s.P(n)
        return X(s.err('cast '+ck),0,s.ct(n))
    def isnullx(s,n):
        while n['kind'] in('ImplicitCastExpr','CStyleCastExpr','ParenExpr'):
            if n.get('castKind')=='NullToPointer': return True
            n=inner(n)[0]
        return False
    def nulltest(s,n,eq):
        k=s.pk(n)
        if k=='REF': return X('%sUnsafe.IsNullRef(%s)'%('' if eq else '!',('in ' if s.isconst(n) else 'ref ')+s.L(n)),0 if eq else 1,'bool')
        if k=='SPAN': return X('%s%s.IsEmpty'%('' if eq else '!',s.SP(n)),0 if eq else 1,'bool')
        return X('%s %s null'%(s.P(n).at(6),'==' if eq else '!='),6,'bool')
    def isconst(s,n): return bool(re.match(r'\s*const\b',strip(n)['type']['qualType']))
    def e_DeclRefExpr(s,n):
        r=n['referencedDecl']; nm=r['name']
        if r['kind']=='EnumConstantDecl':
            e=s.enumconst.get(nm)
            if not e: return X(nm,0,'int')
            return X('%s.%s'%(cap(e),nm),0,cap(e))
        if r['kind']=='FunctionDecl': return X(s.fname(nm),0,'fn')
        if s.isptr(n): return s.P(n)
        return X(ident(s.rename.get(r['id'],nm)),0,s.ct(n))
    def fname(s,nm): return MATH.get(nm,FNAME.get(nm,nm))
    def fld(s,n):
        b=inner(n)[0]; nm=n.get('name','')
        base=s.L(b) if n.get('isArrow') else s.E(b).at(0)
        rec=s.rec_of(n)
        if nm=='': return base+('.'+UNION[rec] if rec in UNION else '')
        nm=FLD.get(rec,{}).get(nm,nm); nm=FIELD_RENAME.get((rec,nm),nm)
        return base+'.'+ident(nm)
    def e_MemberExpr(s,n):
        if s.isptr(n): return s.P(n)
        return X(s.fld(n),0,s.ct(n))
    def ix(s,n):
        "array index, C# wants an int"
        x=s.E(n)
        return x.c if x.t in('int','short','ushort','byte','sbyte') or x.v is not None and not s.isenum(x.t) else s.co(x,'int').c
    def e_ArraySubscriptExpr(s,n):
        a,i=inner(n)
        return X('%s[%s]'%(s.A(a),s.ix(i)),0,s.ct(n))
    def e_UnaryOperator(s,n):
        op=n['opcode']; c=inner(n)[0]
        if op=='*': return X(s.L(c),0,s.ct(n))
        if op=='&': return s.P(n)
        if op=='!':
            if s.isptr(c): return s.nulltest(c,True)
            x=s.co(s.E(c),'bool'); return X('!'+x.at(1),1,'bool')
        if op in('++','--'):
            if s.isptr(c):
                k=s.pk(c); v=s.P(c).c
                if k=='SPAN' and op=='++': return X('%s = %s[1..]'%(v,v),13,'*')
                return X(s.err('ptr ++ '+k),0,'*')
            x=s.E(c); return X(x.c+op if n.get('isPostfix') else op+x.c,1,x.t)
        x=s.E(c)
        if op=='-':
            x=s.co(x,s.ct(n)); v=-x.v if isinstance(x.v,int) else None
            if x.c.startswith('-'): return X('-('+x.c+')',1,x.t,v)
            return X('-'+x.at(1),1,x.t,v)
        if op=='~':
            t=s.ct(n); x=s.co(x,t)
            if x.n!=t: x=X(x.c+{'uint':'u','ulong':'ul','long':'L'}[t],0,t) if t in('uint','ulong','long') and re.fullmatch(r'\d+',x.c) else X('(%s)%s'%(t,x.at(1)),1,t)
            return X('~'+x.at(1),1,s.ct(n))
        return x
    def bare(s,n):
        """strip casts that C only needed for enum comparisons"""
        while n['kind'] in('ImplicitCastExpr','ParenExpr') and n.get('castKind','IntegralCast') in('IntegralCast','LValueToRValue'): n=inner(n)[0]
        return n
    def e_BinaryOperator(s,n):
        op=n['opcode']; a,b=inner(n)
        if op==',' : return X('%s, %s'%(s.E(a).c,s.E(b).c),14,s.ct(b))
        if op=='=': return s.assign(a,b)
        if (s.isptr(a) or s.isptr(b)) and op not in('&&','||'):
            if op in('==','!='):
                if s.isnullx(b): return s.nulltest(a,op=='==')
                if s.isnullx(a): return s.nulltest(b,op=='==')
                if 'REF' in(s.pk(a),s.pk(b)): return X('%sUnsafe.AreSame(ref %s, ref %s)'%('' if op=='==' else '!',s.L(a),s.L(b)),0,'bool')
                return X('%s %s %s'%(s.P(a).at(6),op,s.P(b).at(6)),6,'bool')
            if op in('+','-') and s.isptr(n): return s.P(n)
            if op=='-': return X('b3PtrDiff<%s>(%s, %s)'%(ctype_base(s.pt(a).base),s.SP(a),s.SP(b)),0,'long')
            return X(s.err('ptr op '+op),0,'long')
        if op in('&&','||'):
            x,y=[s.nulltest(q,False) if s.isptr(q) else s.co(s.E(q),'bool') for q in(a,b)]; p=BP[op]
            return X('%s %s %s'%(x.at(p),op,y.at(p-1)),p,'bool')
        if op in('==','!=','<','>','<=','>='):
            x,y=s.E(s.bare(a)),s.E(s.bare(b))
            if (s.isenum(x.t) and x.t==y.t) or (x.t=='bool' and y.t=='bool'): pass
            else:
                x,y=s.E(a),s.E(b)
                if x.t=='bool' or y.t=='bool':
                    if y.v in(0,1): y=X('true' if y.v else 'false',0,'bool')
                    if x.t!=y.t: x,y=s.co(x,'int'),s.co(y,'int')
                else: x,y=s.co(x,s.ct(a)),s.co(y,s.ct(b))
            p=BP[op]; return X('%s %s %s'%(x.at(p),op,y.at(p-1)),p,'bool')
        t=s.ct(n); p=BP[op]; x,y=s.E(a),s.E(b)
        if op in('<<','>>'): x=s.co(x,t); y=s.co(y,'int')
        elif x.t=='bool' and y.t=='bool' and op in '&|^': return X('%s %s %s'%(x.at(p),op,y.at(p-1)),p,'bool')
        else: x,y=s.co(x,s.ct(a)),s.co(y,s.ct(b))
        if t in('float','double') and t not in(x.n,y.n): x=X('(%s)%s'%(t,x.at(1)),1,t)
        if t in('uint','ulong','long'):
            small={'uint':('byte','ushort','lit'),'ulong':('byte','ushort','uint','lit'),'long':RANK}[t]
            def cast(q): return X('(%s)%s'%(t,q.at(1)),1,t)
            if op in('<<','>>'):
                if x.n!=t: x=X(x.c+{'uint':'u','ulong':'ul','long':'L'}[t],0,t) if x.n=='lit' and re.fullmatch(r'\d+',x.c) else cast(x)
            else:
                if x.n!=t and x.n not in small: x=cast(x)
                if y.n!=t and y.n not in small: y=cast(y)
                if t not in(x.n,y.n):
                    if x.n=='lit' and y.n!='lit': y=cast(y)
                    else: x=cast(x)
        return X('%s %s %s'%(x.at(p),op,y.at(p-1)),p,t)
    def e_CompoundAssignOperator(s,n):
        op=n['opcode']; a,b=inner(n); o=op[:-1]
        if s.isptr(a):
            k=s.pk(a); v=s.P(a).c
            if op=='+=' and k=='SPAN': return X('%s = %s[%s..]'%(v,v,s.E(b).at(0)),13,'*')
            return X(s.err('ptr '+op+' '+k),0,'*')
        x=s.E(a); y=s.E(b); t=x.t
        if t=='bool': return X('%s %s %s'%(x.c,op,s.co(y,'bool').c),13,t)
        if o in('<<','>>'): return X('%s %s %s'%(x.c,op,s.co(y,'int').c),13,t)
        if t in('byte','ushort','sbyte','short') and y.v is None:
            return X('%s = (%s)(%s %s %s)'%(x.c,t,x.c,o,s.co(y,'int').at(BP[o]-1)),13,t)
        if s.isenum(t): return X('%s %s (%s)%s'%(x.c,op,t,y.at(1)),13,t)
        if not(t=='float' and y.t=='double'): y=s.co(y,t)
        else: return X('%s = (float)(%s %s %s)'%(x.c,x.c,o,y.at(BP[o]-1)),13,t)
        return X('%s %s %s'%(x.c,op,y.c),13,t)
    def e_ConditionalOperator(s,n):
        c,a,b=inner(n)
        if s.isptr(n): return s.P(n)
        t=s.ct(n); x,y=s.E(a),s.E(b)
        if x.t=='bool' and y.t=='bool': t='bool'
        elif s.isenum(x.t) and x.t==y.t: t=x.t
        x,y=s.co(x,t),s.co(y,t)
        return X('%s ? %s : %s'%(s.cond(c).at(11),x.at(12),y.at(12)),12,t)
    def cond(s,c): return s.nulltest(c,False) if s.isptr(c) else s.co(s.E(c),'bool')
    def PP(s,n):
        "points of a shape proxy"
        b=strip(n)
        if b['kind']=='UnaryOperator' and b['opcode']=='&':
            m=strip(inner(b)[0],False)
            if m['kind']=='MemberExpr' and m['name']=='center1': return 'b3GetCapsulePoints(%s)'%s.L(inner(m)[0]) if m.get('isArrow') else 'b3GetCapsulePoints(%s)'%s.E(inner(m)[0]).c
        return s.SP(n)
    def assign(s,a,b):
        if s.isptr(a):
            k=s.pk(a); m=strip(a)
            if m['kind']=='MemberExpr' and m['name']=='points' and s.rec_of(m)=='b3ShapeProxy': return X('%s.SetPoints(%s)'%(s.fld(m).rsplit('.',1)[0],s.PP(b)),0,'void')
            if k=='REF': return X('%s = %s'%(s.P(a).c,s.R(b)),13,'*')
            return X('%s = %s'%(s.P(a).c,s.to(b,k,s.isconst(a))),13,'*')
        t=T(a['type']); l=strip(a)
        if is_class(t.base):
            x=s.E(a)
            if l['kind'] in('DeclRefExpr','MemberExpr','ArraySubscriptExpr') and s.fresh(b): return X('%s = %s'%(x.c,s.E(b).c),13,x.t)
            s.need_copy.add(t.base); return X('%s.CopyFrom(%s)'%(x.c,s.E(b).c),0,'void')
        x=s.E(a); y=s.co(s.E(b),x.t if x.t not in('*','?') else None)
        return X('%s = %s'%(x.c,y.c),13,x.t)
    def fresh(s,b): return strip(b)['kind'] in('CallExpr','CompoundLiteralExpr','InitListExpr')
    def e_CompoundLiteralExpr(s,n): return s.E(inner(n)[0])
    def e_ImplicitValueInitExpr(s,n): return X('default',0,s.ct(n))
    def e_InitListExpr(s,n):
        q=n['type']['qualType']; t=T(n['type']); ch=inner(n)
        if t.dims: return X('b3MakeFixed%d<%s>(%s)'%(t.dims[0],ctype_base(t.base),', '.join(s.val(c,t.base) for c in ch)),0,'*')
        ty=ctype_base(t.base)
        if ty in RANK or ty in('float','double','bool'): return s.E(ch[0])
        base={'b3Pos':'b3Vec3','b3WorldTransform':'b3Transform','b3WorldCastOutput':'b3CastOutput'}.get(t.base,t.base)
        if ty.startswith('Vector128') or ty.startswith('Vector256'): return X('%s.Create(%s)'%(ty.split('<')[0],', '.join(s.co(s.E(c),'float').c for c in ch)),0,ty)
        if base in('b3Vec3','b3Vec2'):
            d=3 if base=='b3Vec3' else 2; w='Vector%d'%d
            v=[s.co(s.E(c),'float').c if c['kind']!='ImplicitValueInitExpr' else '0.0f' for c in ch]
            v+=['0.0f']*(d-len(v))
            if all(x=='0.0f' for x in v): return X(w+'.Zero',0,ty)
            return X('new %s(%s)'%(w,', '.join(v)),0,ty)
        if base=='b3ShapeProxy' and ch and not s.zero(ch[0]):
            return X('new B3ShapeProxy(%s, %s, %s)'%(s.PP(ch[0]),s.co(s.E(ch[1]),'int').c,s.val(ch[2],'float') if len(ch)>2 and ch[2]['kind']!='ImplicitValueInitExpr' else '0.0f'),0,ty)
        r=s.records.get(base)
        if not r: return X(s.err('init '+q),0,ty)
        fs=[c for c in inner(r) if c['kind']=='FieldDecl']; out=[]; old=s.ind; s.ind+='    '
        for f,c in zip(fs,ch):
            if s.zero(c): continue
            fn=f.get('name','')
            if fn=='':
                uf=c.get('field',{}).get('name'); uc=inner(c)
                if not uf or not uc: out.append(s.err('union init')); continue
                fn=uf; c=uc[0]
                ft=s.fieldtype(('field',base,fn))
                v=s.to(c,s.kind(('field',base,fn),ft),ft.const) if s.isptr(c) else s.val(c,ft.base)
                if base in UNION: v='{ %s = %s }'%(fn,v); fn=UNION[base]
                out.append('%s = %s'%(fn,v)); continue
            rn=FIELD_RENAME.get((base,fn),fn); ft=T(f['type'])
            if s.isptr(c) or ft.ptr or ft.fn: out.append('%s = %s'%(ident(rn),s.to(c,s.kind(('field',base,fn),ft),ft.const)))
            else: out.append('%s = %s'%(ident(rn),s.val(c,ft.base)))
        s.ind=old
        if not out: return X('new %s()'%ty,0,ty)
        j=', '.join(out)
        if len(j)>90 or len(out)>3 or '\n' in j:
            return X('new %s\n%s{\n%s%s}'%(ty,s.ind,''.join(s.ind+'    '+o+',\n' for o in out),s.ind),0,ty)
        return X('new %s { %s }'%(ty,j),0,ty)
    def zero(s,c):
        if c['kind']=='ImplicitValueInitExpr': return True
        if c['kind']=='InitListExpr': return all(s.zero(x) for x in inner(c))
        if s.isptr(c): return s.isnullx(c)
        b=c
        while b['kind'] in('ImplicitCastExpr','ParenExpr'): b=inner(b)[0]
        return b['kind']=='IntegerLiteral' and b['value']=='0' and not s.macro(c)
    def val(s,c,base):
        if s.isptr(c): return s.to(c,'CLASS' if is_class(T(c['type']).base) or T(c['type']).base in('void','char') or T(c['type']).fn else 'SLC',True)
        if c['kind']=='ImplicitValueInitExpr': return 'default'
        return s.co(s.E(c),ctype_base(base)).c
    def e_UnaryExprOrTypeTraitExpr(s,n):
        t=n.get('argType'); t=T(t['qualType'] if t else inner(n)[0]['type'])
        if t.ptr: return X('IntPtr.Size',0,'int')
        b=ctype_base(t.base); z='sizeof(%s)'%b if b in RANK or b=='float' else 'Unsafe.SizeOf<%s>()'%b
        if t.dims: return X('%d * %s'%(t.dims[0],z),2,'int')
        return X(z,0,'int')
    def e_PredefinedExpr(s,n): return X('"%s"'%s.cur['name'],0,'string')
    # --- pointers
    def pt(s,n):
        n=strip(n); t=T(n['type'])
        if t.base in s.typedefs and t.base not in TYPE_MAP and not t.ptr and t.base not in s.records: t=T(n['type'].get('desugaredQualType',n['type']['qualType']))
        return t
    def pk(s,n):
        """native kind of a pointer expression"""
        n=strip(n); k=n['kind']
        if k in('ImplicitCastExpr','CStyleCastExpr'):
            ck=n['castKind']
            if ck=='NullToPointer': return 'NULL'
            if ck=='ArrayToPointerDecay': return 'STR' if inner(n)[0]['kind'] in('StringLiteral','PredefinedExpr') else 'FIX'
            return 'BAD'
        if k=='StringLiteral': return 'STR'
        if k=='UnaryOperator':
            if n['opcode']=='&':
                t=T(strip(inner(n)[0],False)['type'])
                return 'CLASS' if is_class(t.base) and not t.ptr else 'REF'
            if n['opcode']=='*': return s.kind(None,s.pt(n))
            return s.pk(inner(n)[0])
        if k=='BinaryOperator':
            if n['opcode']=='=': return s.pk(inner(n)[0])
            a=inner(n)[0] if s.isptr(inner(n)[0]) else inner(n)[1]; t=s.pt(a)
            return 'CLASS' if is_class(t.base) and t.ptr==1 else 'REF'
        if k=='ConditionalOperator':
            a,b=s.pk(inner(n)[1]),s.pk(inner(n)[2])
            return b if a=='NULL' else a
        if k=='CallExpr':
            key,nm=s.callee(s.cur['_tu'],n)
            if nm in('x_arr_get','x_arr_emplace','x_arr_pop'): return 'XREF'
            if nm in ALLOCS: return 'ALLOC'
        t=s.pt(n)
        if k=='ArraySubscriptExpr':
            if t.fn: return 'DEL'
            return {'char':'STR','void':'OBJ'}.get(t.base,'CLASS' if is_class(t.base) else 'ARR' if t.ptr>1 else 'SLC')
        return s.kind(s.slot(s.cur['_tu'],n),t)
    def xarr(s,n):
        n=strip(n); ch=inner(n); nm=s.callee(s.cur['_tu'],n)[1]
        nm={'x_arr_get':'b3Array_Get','x_arr_emplace':'b3Array_Emplace','x_arr_pop':'b3Array_Pop'}[nm]
        return '%s(ref %s%s)'%(nm,s.L(ch[1]),', '+s.co(s.E(ch[2]),'int').c if len(ch)>2 else '')
    def alloc(s,n):
        """typed allocation; n is the (cast) allocation expression"""
        t=T(n['type']); c=strip(n); key,nm=s.callee(s.cur['_tu'],c); ch=inner(c)
        ty=ctype_base(t.base)+('[]' if t.ptr==2 and not is_class(t.base) else '')
        if nm=='x_grow': return 'b3GrowAlloc(%s, %s, %s)'%(s.P(ch[1]).c,s.co(s.E(ch[2]),'int').c,s.co(s.E(ch[3]),'int').c)
        if nm in('b3GrowAlloc','b3GrowAllocZeroed'): return 'b3GrowAlloc(%s, %s, %s)'%(s.P(ch[1]).c,s.cnt(ch[2]),s.cnt(ch[3]))
        cn=s.cnt(ch[2] if nm in('b3StackAlloc','b3Bump') else ch[1])
        if cn=='1' and is_class(t.base) and t.ptr==1: return 'new %s()'%ty
        if nm=='b3StackAlloc': return 'b3StackAlloc<%s>(%s, %s, %s)'%(ty,s.P(ch[1]).c,cn,s.P(ch[3]).c)
        if nm=='b3Bump': return 'b3Bump<%s>(%s, %s)'%(ty,s.to(ch[1],'CLASS'),cn)
        return 'b3Alloc<%s>(%s)'%(ty,cn)
    def cnt(s,sz):
        c,t=s.sizeinfo(sz)
        if c is None: return s.co(s.E(sz),'int').c
        if isinstance(c,str): return c
        while c['kind']=='ImplicitCastExpr' and c.get('castKind')=='IntegralCast': c=inner(c)[0]
        return s.co(s.E(c),'int').c
    def casttype(s,n):
        while n['kind']=='ParenExpr' or (n['kind'] in('ImplicitCastExpr','CStyleCastExpr') and n.get('castKind') in('LValueToRValue','NoOp')): n=inner(n)[0]
        return T(n['type'])
    def P(s,n):
        """natural pointer value (arrays, spans, class refs, objects, strings); REF gives the bare lvalue"""
        n0=n; n=strip(n); k=n['kind']
        if k in('ImplicitCastExpr','CStyleCastExpr'):
            ck=n['castKind']
            if ck=='NullToPointer': return X('null',0,'*')
            if ck=='ArrayToPointerDecay':
                c=inner(n)[0]
                return s.E(c)
            return X(s.err('pcast '+ck),0,'*')
        if k=='StringLiteral': return s.lit(n)
        pk=s.pk(n)
        if pk=='ALLOC': return X(s.alloc(n0),0,'*')
        if pk=='XREF': return X(s.xarr(n),0,'*')
        if k=='DeclRefExpr':
            r=n['referencedDecl']
            if r['kind']=='FunctionDecl': return X(s.fname(r['name']),0,'fn')
            x=X(ident(s.rename.get(r['id'],r['name'])),0,'*')
        elif k=='MemberExpr': x=X(s.fld(n),0,'*')
        elif k=='ArraySubscriptExpr': x=X('%s[%s]'%(s.A(inner(n)[0]),s.ix(inner(n)[1])),0,'*')
        elif k=='CallExpr': x=X(s.call(n),0,'*')
        elif k=='UnaryOperator':
            c=inner(n)[0]
            if n['opcode']=='&': x=X(s.E(c).c,0,'*')
            elif n['opcode']=='*': x=X(s.L(c),0,'*')
            else: x=s.e_UnaryOperator(n)
        elif k=='BinaryOperator' and n['opcode']=='=': x=s.assign(*inner(n))
        elif k=='BinaryOperator': x=X(s.L(n),0,'*')
        elif k=='ConditionalOperator':
            c,a,b=inner(n)
            x=X('%s ? %s : %s'%(s.co(s.E(c),'bool').at(11),s.P(a).at(12),s.P(b).at(12)),12,'*')
        else: x=X(s.err('P '+k),0,'*')
        if pk=='CLASS' and n0 is not n:
            t=s.casttype(n0); u=s.pt(n)
            if is_class(t.base) and is_class(u.base) and t.base!=u.base and t.ptr==1: x=X('(%s)%s'%(ctype_base(t.base),x.at(1)),1,'*')
        if pk=='OBJ':
            t=s.casttype(n0)
            if t.base!='void' and t.ptr==1 and not t.fn: x=X('(%s)%s'%(ctype_base(t.base),x.at(1)),1,'*')
        return x
    def L(s,n):
        """lvalue (or class object) that pointer expression n points at"""
        n0=n; n=strip(n); k=n['kind']; pk=s.pk(n)
        if pk=='NULL': return 'Unsafe.NullRef<%s>()'%ctype_base(T(n0['type']).base)
        if pk=='OBJ':
            t=s.casttype(n0)
            if not is_class(t.base) and t.base!='void': return 'Unsafe.Unbox<%s>(%s)'%(ctype_base(t.base),s.P(n).at(12))
            return s.P(n0).at(0)
        if pk=='XREF': return s.xarr(n)
        if k=='UnaryOperator' and n['opcode']=='&': return s.E(inner(n)[0]).at(0)
        if k=='UnaryOperator' and n['opcode'] in('++','--'): return s.err('deref of '+n['opcode'])
        if k=='BinaryOperator' and n['opcode'] in('+','-'):
            a,b=inner(n)
            if not s.isptr(a): a,b=b,a
            i=s.E(b)
            return '%s[%s]'%(s.A(a),i.c if n['opcode']=='+' else '-'+i.at(1))
        if k=='ConditionalOperator' and pk!='CLASS':
            c,a,b=inner(n)
            return '(%s ? ref %s : ref %s)'%(s.co(s.E(c),'bool').at(11),s.L(a),s.L(b))
        if pk in('SPAN','ARR','FIX','ALLOC','SLC'): return s.P(n0).at(0)+'[0]'
        return s.P(n0).at(0)
    def A(s,n):
        """indexable"""
        n0=n; n=strip(n); pk=s.pk(n)
        if pk in('SPAN','ARR','FIX','SLC'): return s.P(n).at(0)
        if pk=='REF' and n['kind'] in('BinaryOperator','UnaryOperator'): return s.SP(n)
        if pk=='CLASS' and n['kind']=='BinaryOperator': return s.err('class ptr index')
        return s.P(n0).at(0)
    def SP(s,n):
        """span expression"""
        n0=n; n=strip(n); k=n['kind']; pk=s.pk(n)
        if pk=='NULL': return 'default'
        if k=='UnaryOperator' and n['opcode']=='&':
            b=strip(inner(n)[0],False)
            if b['kind']=='ArraySubscriptExpr': a,i=inner(b); return s.slice(a,s.E(i))
            if ctype_base(T(b['type']).base)=='float': return 'b3FloatSpan(ref %s)'%s.E(b).c
            return 'new Span<%s>(ref %s)'%(ctype_base(T(b['type']).base),s.E(b).c)
        if k=='BinaryOperator' and n['opcode']=='+':
            a,b=inner(n)
            if not s.isptr(a): a,b=b,a
            return s.slice(a,s.E(b))
        if k=='ConditionalOperator':
            c,a,b=inner(n); return '%s ? %s : %s'%(s.co(s.E(c),'bool').at(11),s.SP(a),s.SP(b))
        if pk=='REF': return 'new Span<%s>(ref %s)'%(ctype_base(s.pt(n).base),s.L(n))
        if pk=='XREF': return 'new Span<%s>(ref %s)'%(ctype_base(T(n0['type']).base),s.L(n))
        return s.P(n0).c
    def slice(s,a,i):
        if i.v==0: return s.SP(a)
        pk=s.pk(a); b=strip(a)
        if b['kind']=='BinaryOperator': return '%s[%s..]'%(s.SP(a),i.at(0))
        if pk=='ARR' or (pk=='FIX' and s.managedarr(inner(b)[0])): return '%s.AsSpan(%s)'%(s.P(a).at(0),i.c)
        if pk=='REF': return s.err('slice of ref')
        return '%s[%s..]'%(s.P(a).at(0),i.at(0))
    def managedarr(s,e):
        e=strip(e,False)
        if e['kind']=='MemberExpr':
            r=s.rec_of(e); t=T(e['type']); return is_class(t.base) or (is_class(r) and bool(t.dims) and t.dims[0]>BIGFIX)
        if e['kind']=='DeclRefExpr':
            return s.slot(s.cur['_tu'],e)[0]=='glob' or e['referencedDecl']['id'] in s.heaparr
        return False
    def R(s,n):
        if s.pk(n)=='NULL': return 'ref Unsafe.NullRef<%s>()'%ctype_base(T(n['type']).base)
        return 'ref '+s.L(n)
    def to(s,n,k,const=False):
        """emit pointer expression n for a slot of kind k"""
        pk=s.pk(n); b=strip(n)
        if pk=='NULL':
            if k=='REF': return s.R(n)
            return 'default' if k=='SPAN' else 'null'
        if k=='REF': return s.L(n) if const else s.R(n)
        if k=='SPAN': return s.SP(n)
        if k=='SLC':
            if pk in('ARR','ALLOC','SLC') and b['kind']!='BinaryOperator': return s.P(n).c
            if pk=='FIX' and s.managedarr(inner(b)[0]): return s.P(n).c
            ty=ctype_base(T(b['type']).base) if b['kind']!='CallExpr' else ctype_base(T(n['type']).base)
            if ty.startswith('typeof'): ty='?'
            if pk=='XREF':
                ch=inner(b); return 'b3Array_Slice(ref %s, %s)'%(s.L(ch[1]),s.co(s.E(ch[2]),'int').c)
            a=i=None
            if b['kind']=='BinaryOperator' and b['opcode']=='+':
                a,i=inner(b)
                if not s.isptr(a): a,i=i,a
            elif b['kind']=='UnaryOperator' and b['opcode']=='&':
                q=strip(inner(b)[0],False)
                if q['kind']=='ArraySubscriptExpr': a,i=inner(q)
            if a is not None and (s.pk(a) in('ARR','SLC') or (s.pk(a)=='FIX' and s.managedarr(inner(strip(a))[0]))): return 'new B3Slice<%s>(%s, %s)'%(ty,s.P(a).c,s.E(i).c)
            if pk=='REF' and const: return 'new[] { %s }'%s.L(n)
            return s.err('need slice: %s from %s'%(re.sub(r'\s+',' ',s.SP(n)),pk))
        if k=='ARR':
            if b['kind']=='ConditionalOperator':
                c,x,y=inner(b); return '%s ? %s : %s'%(s.co(s.E(c),'bool').at(11),s.to(x,k),s.to(y,k))
            if pk in('ARR','ALLOC'): return s.P(n).c
            if pk=='FIX' and s.managedarr(inner(b)[0]): return s.P(n).c
            if pk in('REF','XREF') and (const or s.cur.get('_file','').startswith(('test','shared'))) and b['kind']!='BinaryOperator': return 'new[] { %s }'%s.L(n)
            return s.err('need array: %s from %s'%(re.sub(r'\s+',' ',s.SP(n)),pk))
        if pk=='REF' and k=='OBJ': return s.err('box %s'%s.L(n))
        return s.P(n).c
    # --- calls
    def call(s,n):
        tu=s.cur['_tu']; key,nm=s.callee(tu,n); ch=inner(n); args=ch[1:]
        if nm is None:
            f=s.P(ch[0]) if s.isptr(ch[0]) else s.E(ch[0])
            return '%s(%s)'%(f.at(0),s.fnargs(args))
        h=getattr(s,'c_'+nm,None)
        if h: return h(args,n)
        if nm.startswith('x_arr_'): return s.arrcall(nm,s.L(args[0]),args[1:],strip(args[0]))
        if nm in MATH: return '%s(%s)'%(MATH[nm],', '.join(s.co(s.E(a),'float' if nm.endswith('f') else None).c for a in args))
        d=s.funcs.get(key) or s.decls.get(key)
        ps=[c for c in inner(d) if c['kind']=='ParmVarDecl'] if d else []
        out=[]
        for i,a in enumerate(args):
            if i<len(ps): out.append(s.arg(key,i,ps[i],a))
            else: out.append(s.P(a).c if s.isptr(a) else s.E(a).c)
        return '%s(%s)'%(s.fname(nm),', '.join(out))
    def arg(s,key,i,p,a):
        t=T(p['type'])
        if s.isptr(p) or t.ptr or t.dims or t.fn:
            k=s.kind(('param',key,i),t)
            r=s.to(a,k,t.const)
            if k=='REF' and t.const and key in REFRO: r='in '+r
            return r
        return s.co(s.E(a),s.ct(p)).c
    def fnargs(s,args):
        out=[]
        for a in args:
            if s.isptr(a):
                t=T(a['type']); k=s.pk(a)
                if k=='REF': out.append(('in ' if t.const else 'ref ')+s.L(a))
                elif k=='NULL': out.append('null')
                else: out.append(s.P(a).c)
            else: out.append(s.co(s.E(a),s.ct(a)).c)
        return ', '.join(out)
    def arrcall(s,nm,base,args,ar):
        m=re.search(r'b3DynamicArray_(\w+)',ar['type']['qualType']); e=m.group(1) if m else None
        f={'push':'Push','create':'Create','createn':'CreateN','destroy':'Destroy','reserve':'Reserve','resize':'Resize','addindex':'AddIndex','append':'Append','memzero':'MemZero','removeswap':'RemoveSwap','clear':'Clear','bytecount':'ByteCount'}[nm[6:]]
        out=['ref '+base]
        for a in args: out.append(s.SP(a) if s.isptr(a) else s.co(s.E(a),ctype_base(e) if f=='Push' else 'int').c)
        return 'b3Array_%s(%s)'%(f,', '.join(out))
    def e_CallExpr(s,n):
        if s.isptr(n): return s.P(n)
        t=s.ct(n); return X(s.call(n),0,t)
    def c_x_assert(s,a,n): return 'B3_ASSERT(%s)'%s.co(s.E(a[0]),'bool').c
    def c_x_validate(s,a,n): return 'B3_VALIDATE(%s)'%s.co(s.E(a[0]),'bool').c
    def c_B3_CHECK_INPUT_F(s,a,n): return 'B3_CHECK_INPUT(%s)'%s.co(s.E(a[0]),'bool').c
    def c_x_array_count(s,a,n): return str(T(inner(strip(a[0]))[0]['type']).dims[0])
    def c_x_swap(s,a,n): x,y=s.L(a[0]),s.L(a[1]); return '(%s, %s) = (%s, %s)'%(x,y,y,x)
    def targ(s,*ns):
        for n in ns:
            t=s.pt(n)
            if t.base not in('void','?') and (t.ptr==1 or t.dims): return '<%s>'%ctype_base(t.base)
        return ''
    def c_snprintf(s,a,n):
        t=s.printf('',[a[2]]+a[3:]); return '%s = %s'%(s.P(a[0]).c,t[1:-1])
    def c___builtin_inff(s,a,n): return 'float.PositiveInfinity'
    def c_memcpy(s,a,n):
        c,t=s.sizeinfo(a[2])
        if c=='1' and t and not t.endswith('*'):
            if is_class(stripq(t)): s.need_copy.add(stripq(t)); return '%s.CopyFrom(%s)'%(s.L(a[0]),s.L(a[1]))
            x,y=ctype_base(s.pt(a[0]).base),ctype_base(s.pt(a[1]).base)
            f={('uint','float'):'BitConverter.SingleToUInt32Bits(%s)',('float','uint'):'BitConverter.UInt32BitsToSingle(%s)',('int','float'):'BitConverter.SingleToInt32Bits(%s)',('float','int'):'BitConverter.Int32BitsToSingle(%s)'}.get((x,y),'%s')
            return '%s = %s'%(s.L(a[0]),f%s.L(a[1]))
        pre=s.err('memcpy bytes') if c is None else ''
        return pre+'b3MemCpy%s(%s, %s, %s)'%(s.targ(a[0],a[1]),s.SP(a[0]),s.SP(a[1]),s.cnt(a[2]))
    c_memmove=c_memcpy
    def c_memset(s,a,n):
        c,t=s.sizeinfo(a[2]); z=s.E(a[1])
        if c=='1' and t:
            if is_class(stripq(t)): s.need_copy.add(stripq(t)); return '%s.CopyFrom(new %s())'%(s.L(a[0]),ctype_base(t))
            return '%s = default'%s.L(a[0])
        if z.v==0: return 'b3MemZero%s(%s, %s)'%(s.targ(a[0]),s.SP(a[0]),s.cnt(a[2]))
        return 'b3MemSet%s(%s, %s, %s)'%(s.targ(a[0]),s.SP(a[0]),z.c,s.cnt(a[2]))
    def c_b3Free(s,a,n): return 'b3Free(%s)'%s.P(a[0]).c
    def c_free(s,a,n): return 'b3Free(%s)'%s.P(a[0]).c
    def c_b3StackFree(s,a,n): return 'b3StackFree(%s, %s)'%(s.P(a[0]).c,s.P(a[1]).c)
    def c_b3Log(s,a,n): return s.printf('b3Log',a)
    def c_printf(s,a,n):
        f=s.P(a[0]).c; return s.printf('Console.WriteLine' if f.endswith('\\n"') else 'Console.Write',a)
    def printf(s,fn,a):
        f=s.P(a[0]).c; r=[s.P(x).c if s.isptr(x) else s.E(x).at(11) for x in a[1:]]
        if fn.endswith('WriteLine'): f=f[:-3]+'"'
        if r: f=f.replace('{','{{').replace('}','}}')
        it=iter(r)
        def sub(m):
            if m.group(0)=='%%': return '%'
            x=next(it,'?').replace('"',"'") if 0 else next(it,'?'); p=m.group(1); c=m.group(2)
            if c in 'xX': w=re.search(r'\d+',m.group(0)); return '{%s:%s%s}'%(x,c,w.group(0).lstrip('0') if w else '')
            return '{%s%s}'%(x,':F'+p[1:] if p and p[1:].isdigit() and c=='f' else ':G6' if c=='g' else '')
        return '%s(%s%s)'%(fn,'$' if r else '',re.sub(r'%[-+ 0#]*\d*(\.\d+)?(?:ll|l|z|h)*([diufgeEsxXcp%])',sub,f))
    # --- statements
    def prefetch(s,n):
        "statement that does nothing but prefetch"
        calls=[]; bad=[]
        def go(n,top):
            k=n['kind']
            if k=='CallExpr': calls.append(s.callee(s.cur['_tu'],n)[1] or '')
            if not top and (k=='CompoundAssignOperator' or (k=='BinaryOperator' and n['opcode']=='=')): bad.append(1)
            for c in inner(n): go(c,False)
        go(n,True)
        return any(c.startswith('b3Prefetch') for c in calls) and not bad and all(c.startswith(('b3Prefetch','b3GetConstraintW','x_arr_get')) for c in calls)
    def S(s,n,out):
        k=n['kind']; i=s.ind
        if k in('IfStmt','ForStmt','CallExpr') and s.prefetch(n): return
        if k=='CompoundStmt': out.append(i+'{'); s.block(n,out); out.append(i+'}'); return
        if k=='DeclStmt':
            for c in inner(n):
                if c['kind']=='VarDecl': out.append(i+s.decl(c)+';')
                elif c['kind']=='EnumDecl' and not c.get('name'):
                    v=-1
                    for e in inner(c):
                        x=[q for q in inner(e) if 'Comment' not in q['kind']]; v=v+1 if not x else int(x[0].get('value') or s.E(x[0]).v)
                        out.append(i+'const int %s = %d;'%(e['name'],v))
                elif c['kind'] not in('StaticAssertDecl','RecordDecl','EnumDecl','TypedefDecl'): out.append(i+s.err('decl '+c['kind']))
            return
        if k=='ReturnStmt':
            ch=inner(n)
            if not ch: out.append(i+'return;'); return
            e=ch[0]; t=T(re.match(r'^(.*?)\s*\(',s.cur['type']['qualType']).group(1))
            if t.ptr and not t.fn:
                kd=s.kind(('ret',s.cur['_key']),t)
                out.append(i+'return %s;'%(s.R(e) if kd=='REF' else s.to(e,kd))); return
            out.append(i+'return %s;'%s.co(s.E(e),ctype_base(t.base)).c); return
        if k=='IfStmt':
            ch=inner(n); c=s.co(s.E(ch[0]),'bool')
            if RECORDING and re.search(r'\.recording\b|b3Rec',c.c): return
            out.append(i+'if (%s)'%c.c); s.body(ch[1],out)
            if len(ch)>2:
                if ch[2]['kind']=='IfStmt':
                    t=[]; s.S(ch[2],t)
                    if t: t[0]=i+'else '+t[0].lstrip(); out+=t
                else: out.append(i+'else'); s.body(ch[2],out)
            return
        if k=='ForStmt':
            ch=n['inner']; init,cond,inc,body=ch[0],ch[2],ch[3],ch[4]; a=''
            if init:
                if init['kind']=='DeclStmt':
                    ds=[s.decl(c) for c in inner(init)]; a=ds[0]
                    for d in ds[1:]: a+=', '+d.split(' ',1)[1]
                else: a=s.E(init).c
            out.append(i+'for (%s; %s; %s)'%(a,s.co(s.E(cond),'bool').c if cond else '',s.E(inc).c if inc else '')); s.body(body,out); return
        if k=='WhileStmt':
            ch=inner(n); out.append(i+'while (%s)'%s.co(s.E(ch[0]),'bool').c); s.body(ch[1],out); return
        if k=='DoStmt':
            b,c=inner(n); out.append(i+'do'); s.body(b,out); out.append(i+'while (%s);'%s.co(s.E(c),'bool').c); return
        if k=='SwitchStmt':
            c,b=inner(n)[:2]; x=s.E(s.bare(c)); out.append(i+'switch (%s)'%x.c); out.append(i+'{'); s.ind+='    '
            s.switch(b,x.t,out); s.ind=i; out.append(i+'}'); return
        if k=='BreakStmt': out.append(i+'break;'); return
        if k=='ContinueStmt': out.append(i+'continue;'); return
        if k=='NullStmt': return
        if k=='GotoStmt': out.append(i+'goto %s;'%s.labels.get(n.get('targetLabelDeclId'),s.err('goto'))); return
        if k=='LabelStmt': out.append(i+n['name']+':'); s.S(inner(n)[0],out); return
        if k=='AttributedStmt': s.S(inner(n)[-1],out); return
        e=strip(n,False)
        while e['kind'] in('ImplicitCastExpr','CStyleCastExpr') and e.get('castKind')=='ToVoid': e=strip(inner(e)[0],False)
        if e['kind']=='CallExpr':
            nm=s.callee(s.cur['_tu'],e)[1]
            if nm=='x_unused' or (nm or '').startswith(('_mm_prefetch','__builtin_prefetch','b3Rec')): return
        if e['kind'] in('IntegerLiteral','DeclRefExpr','UnaryExprOrTypeTraitExpr'): return
        out.append(i+s.E(e).c+';')
    def switch(s,b,t,out):
        i=s.ind; cur=[]; prev=None; started=False
        def flush():
            if cur and not re.match(r'\s*(break|return|continue|goto)\b',cur[-1]): cur.append(i+'    break;')
            out.extend(cur); cur.clear()
        for c in inner(b):
            while c['kind'] in('CaseStmt','DefaultStmt'):
                if cur: flush(); out.append('')
                if c['kind']=='CaseStmt':
                    e=inner(c)[0]; e=inner(e)[0] if e['kind']=='ConstantExpr' else e
                    x=s.E(s.bare(e)); out.append(i+'case %s:'%s.co(x,t).c)
                else: out.append(i+'default:')
                c=inner(c)[-1]; prev=None
            s.ind=i+'    '
            if prev: s.gap(prev,c,cur)
            s.S(c,cur); s.ind=i; prev=c
        flush()
    def body(s,n,out):
        if n['kind']=='CompoundStmt': s.S(n,out)
        else:
            i=s.ind; out.append(i+'{'); s.ind+='    '; t=[]; s.S(n,t); out+=t; s.ind=i; out.append(i+'}')
    def semi(s,n):
        f,o,l=end(n); o+=l; b=src(norm(f))
        while o<len(b) and b[o:o+1] in b' \t;)': o+=1
        return norm(f),o
    def comments(s,t,i,out,first=False,trail=True):
        """emit comments found in source gap t"""
        ls=t.split('\n'); blank=False; dead=0; res=[]
        for j,l in enumerate(ls):
            x=l.strip()
            if x.startswith('#if'): dead+=1; continue
            if x.startswith('#endif'): dead=max(0,dead-1); continue
            if x.startswith('#'): continue
            if j==0 and trail:
                m=re.match(r'//.*$|/\*.*?\*/',x)
                if m and out and not first and out[-1].strip() and not dead: out[-1]+=' '+m.group(0)
                continue
            if not x:
                if j<len(ls)-1: blank=True
                continue
            if x.startswith('//') or (x.startswith('/*') and x.endswith('*/')):
                if blank and (res or not first): res.append('')
                blank=False; res.append(i+x)
        if blank and (res or not first): res.append('')
        out+=res
    def gap(s,prev,c,out,first=False):
        b=beg(c); f=norm(b[0]); pf,po=prev if isinstance(prev,tuple) else s.semi(prev)
        if pf==f and po<=b[1]: s.comments(src(f)[po:b[1]].decode('utf-8','replace'),s.ind,out,first)
    def block(s,n,out):
        i=s.ind; s.ind+='    '; b=beg(n); prev=(norm(b[0]),b[1]+1); first=True
        for c in inner(n):
            s.gap(prev,c,out,first); k=len(out); s.S(c,out)
            if len(out)>k: first=False
            prev=c
        if not isinstance(n['range'][0],dict):
            pf,po=prev if isinstance(prev,tuple) else s.semi(prev)
            s.comments(src(pf)[po:end(n)[1]].decode('utf-8','replace'),s.ind,out,first)
            while out and out[-1]=='': out.pop()
        s.ind=i
    def decl(s,d):
        nm=ident(s.rename.get(d['id'],d['name'])); t=T(d['type']); ch=[c for c in inner(d) if not c['kind'].endswith('Attr')]; init=ch[-1] if ch else None
        sl=('var',s.cur['_tu'],d['id'])
        if t.base in s.typedefs and t.base not in TYPE_MAP and t.base not in PRIM and t.base not in s.records and t.base not in s.enums and not t.fn: t=T(d['type'].get('desugaredQualType',d['type']['qualType']))
        if t.fn: return '%s %s = %s'%(s.fnty(t),nm,s.E(init).c if init else 'null')
        if t.dims:
            e=ctype_base(t.base) if not t.ptr else s.cs(T(re.sub(r'\s*\[\d+\]$','',t.raw)),None)
            if len(t.dims)>1: return '%s %s = default'%(s.cs(t,None),nm)+('' if not init else s.err('2d init'))
            cls=is_class(t.base)
            if (cls and not t.ptr) or d['id'] in s.heaparr:
                if init is not None and not s.zero(init): return '%s[] %s = [%s]'%(e,nm,', '.join(s.val(c,t.base) for c in inner(init)))
                return '%s[] %s = %s'%(e,nm,('b3Alloc<%s>(%d)'%(e,t.dims[0])) if cls and not t.ptr else 'new %s[%d]'%(e,t.dims[0]))
            if init is not None and not s.zero(init):
                if init['kind']!='InitListExpr': return 'string %s = %s'%(nm,s.P(init).c)
                cs=[c for c in init.get('array_filler',[]) if c][1:] or inner(init)
                vs=[s.val(c,t.base) for c in cs]; vs+=['default']*(t.dims[0]-len(vs))
                return 'Span<%s> %s = [%s]'%(e,nm,', '.join(vs))
            FIXED.add(t.dims[0]); return 'B3FixedArray%d<%s> %s = default'%(t.dims[0],e,nm)
        if t.ptr:
            ty=s.cs(t,sl); k=s.kind(sl,t)
            if init is None: return '%s %s = %s'%(ty,nm,'ref Unsafe.NullRef<%s>()'%s.elem(t) if k=='REF' else 'default' if k=='SPAN' else 'null')
            return '%s %s = %s'%(ty,nm,s.R(init) if k=='REF' else s.to(init,k))
        ty=ctype_base(t.base)
        if init is None or (init['kind']=='InitListExpr' and s.zero(init)):
            v='0' if ty in RANK else {'float':'0.0f','double':'0.0','bool':'false'}.get(ty,'new %s()'%ty if is_class(t.base) else 'default')
            return '%s %s = %s'%(ty,nm,v)
        if is_class(t.base) and not s.fresh(init): return '%s %s = %s.Clone()'%(ty,nm,s.E(init).at(0))
        x=s.co(s.E(init),ty)
        return '%s %s = %s'%(ty,nm,x.c)
    # --- functions
    def scan(s,d):
        """avoid C# shadowing errors; find arrays that must live on the heap; labels"""
        s.rename={}; s.heaparr=set(); s.labels={}; tu=d['_tu']
        params={c['name'] for c in inner(d) if c['kind']=='ParmVarDecl' and 'name' in c}; alln=set(params)
        def names(n):
            for c in inner(n):
                if c['kind']=='VarDecl' and c.get('name'): alln.add(c['name'])
                names(c)
        def go(n,scope):
            k=n['kind']
            if k in('CompoundStmt','ForStmt'):
                mine={}
                for c in inner(n):
                    if c['kind']=='DeclStmt':
                        for v in inner(c):
                            if v['kind']=='VarDecl': mine[v['name']]=v
                for nm,v in mine.items():
                    if nm in scope:
                        j=2
                        while nm+str(j) in alln: j+=1
                        s.rename[v['id']]=nm+str(j); alln.add(nm+str(j))
                scope=scope|set(mine)
            if k=='LabelStmt': s.labels[n['declId']]=n['name']
            if k=='VarDecl' and ('var',tu,n['id']) in s.esc and T(n['type']).dims: s.heaparr.add(n['id'])
            for c in inner(n): go(c,scope)
        names(d)
        for c in inner(d):
            if c['kind']=='CompoundStmt': go(c,params)
    def sig(s,d):
        key=d['_key']; t=T(re.match(r'^(.*?)\s*\((?!\*)',d['type']['qualType']).group(1))
        r=s.cs(t,('ret',key)) if t.ptr else ('void' if t.base=='void' else ctype_base(t.base))
        ps=[]; i=0
        for c in inner(d):
            if c['kind']!='ParmVarDecl': continue
            ty=s.cs(T(c['type']),('param',key,i),'param')
            if key in REFRO and ty.startswith('in '): ty='ref readonly '+ty[3:]
            ps.append('%s %s'%(ty,ident(c.get('name','arg%d'%i)))); i+=1
        return r,ps
    def func(s,d,ind='        '):
        s.cur=d; s.scan(d); s.ind=ind; s.nomacro=None
        r,ps=s.sig(d); out=s.doc(d,ind)
        if d.get('inline') or any(c['kind']=='AlwaysInlineAttr' for c in inner(d)): out.append(ind+'[MethodImpl(MethodImplOptions.AggressiveInlining)]')
        h='%spublic static %s %s('%(ind,r,s.fname(d['name'])); l=h+', '.join(ps)+')'
        if len(l)>150:
            l=h
            for j,p in enumerate(ps):
                piece=p+(', ' if j<len(ps)-1 else ')')
                if len(l.split('\n')[-1])+len(piece)>140: l=l.rstrip()+'\n'+ind+'    '
                l+=piece
        out.append(l)
        for c in inner(d):
            if c['kind']=='CompoundStmt': s.S(c,out)
        return '\n'.join(out)
    def rawcomment(s,f,o):
        """comment block that ends right before offset o (start of a line)"""
        ls=src(f)[:o].decode('utf-8','replace').split('\n'); ls.pop(); r=[]
        while ls and re.match(r'\s*//',ls[-1]): r.append(re.sub(r'^\s*//+[/!<]?\s?','',ls.pop()).rstrip())
        if not r and ls and ls[-1].strip().endswith('*/') and '//' not in ls[-1]:
            while ls:
                l=ls.pop(); r.append(re.sub(r'^\s*(/\*+!?|\*/|\*)\s?','',l).replace('*/','').rstrip())
                if '/*' in l: break
            if any(re.match(r'\s*@(\{|\}|addtogroup|defgroup)',x) for x in r): return []
        r.reverse()
        while r and not r[0].strip(): r.pop(0)
        while r and not r[-1].strip(): r.pop()
        if any(x.startswith(('SPDX','@cond','@endcond')) for x in r): return []
        return r
    def xml(s,r,ind):
        if not r: return []
        return [ind+'/// <summary>']+[(ind+'/// '+html.escape(x,quote=False)).rstrip() for x in r]+[ind+'/// </summary>']
    def docof(s,d):
        b=beg(d); f=norm(b[0]); return s.rawcomment(f,src(f).rfind(b'\n',0,b[1])+1)
    def doc(s,d,ind):
        x=s.decls.get(d['_key']); r=s.docof(d)
        if x:
            q=s.docof(x)
            if q and (not r or x['_file'].startswith('include')): r=q
        return s.xml(r,ind)
