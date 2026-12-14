import sys,pickle,re,os
import tr,conf
from emit import *
def load(only=None):
    A=pickle.load(open(tr.S+'/ast.pkl','rb'))
    for ds in A.values():
        for d in ds:
            if d['kind']=='TypedefDecl' and '(' in d['type']['qualType']: conf.FN_TYPEDEF[d['name']]=cap(d['name']) if 0 else d['name']
    mac={}
    for root in('include/box3d','src','shared','test'):
        for f in os.listdir(tr.C+'/'+root):
            if not f.endswith(('.h','.c','.inl')) or f in('verstable.h','rapidhash.h','qsort.h'): continue
            for m in re.finditer(r'^[ \t]*#[ \t]*define[ \t]+(\w+)[ \t]+(\S.*)$',tr.src(root+'/'+f).decode(),re.M): mac.setdefault(m.group(1),(root+'/'+f,m.group(2),m.start()))
    Emit.macdef={}
    for k,(f,b,o) in mac.items():
        raw=tr.src(f); m=re.compile(rb'#[ \t]*define[ \t]+'+k.encode()+rb'[ \t]+([^\r\n]*)').search(raw,0)
        if not m: continue
        body=re.sub(rb'\s*//.*$','',m.group(1)) if 0 else re.sub(rb'[ \t]*//.*$',b'',m.group(1)).rstrip()
        Emit.macdef[(f,m.start(1))]=(k,m.start(1)+len(body))
    Emit.macros=mac; Emit.constnode={}
    return Emit(A)
if __name__=='__main__':
    X=load()
    for a in sys.argv[1:]:
        for k,d in X.funcs.items():
            if k==a or d['_file']==a: print(X.func(d)); print()
    for p in X.problems: print('PROBLEM',p)
