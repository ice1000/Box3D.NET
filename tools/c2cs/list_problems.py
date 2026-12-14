import load,collections,sys
X=load.load()
n=0
for k,d in X.funcs.items():
    f=d['_file']
    if not f.startswith(('src/','include/')) or 'verstable' in f or 'rapidhash' in f or f.startswith('src/simd_'): continue
    if d['name'].startswith(('b3HullMap','b3MeshMap','b3MaterialMap','b3VertexMap','b3NameMap','vt_','b3Rec')): continue
    X.problems=[]
    try: c=X.func(d)
    except Exception as e: print(f,k,'EXC',type(e).__name__,e); continue
    n+=c.count('\n')
    for p in X.problems: print(f[4:],p[0],'|',p[1][:170])
print(n)
