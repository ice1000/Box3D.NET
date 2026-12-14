import load
from tr import *
X=load.load()
print([k for k in X.funcs if 'wide' in X.funcs[k]['_file']][:200:9])
def ty(sl):
    if sl[0]=='field': return X.fieldtype(sl)
    if sl[0]=='param':
        d=X.funcs.get(sl[1]) or X.decls.get(sl[1])
        if d: return T([c for c in inner(d) if c['kind']=='ParmVarDecl'][sl[2]]['type'])
    if sl[0]=='ret':
        d=X.funcs.get(sl[1]) or X.decls.get(sl[1])
        if d: return T(re.match(r'^(.*?)\s*\((?!\*)',d['type']['qualType']).group(1))
for sl in sorted(X.arr,key=str):
    t=ty(sl)
    if t and is_class(t.base) and t.ptr==1: print(sl,t.base,sl in X.esc)
