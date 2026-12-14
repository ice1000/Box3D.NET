import load,tr
from tr import *
X=load.load()
import pickle
for n,r in X.records.items():
    f=r['_file']
    if 'verstable' in f or 'rapidhash' in f or f.startswith('src/simd_'): continue
    fs=[]
    for c in inner(r):
        if c['kind']=='FieldDecl':
            t=T(c['type']); 
            try: cs=X.cs(t,('field',n,c.get('name','')))
            except Exception as e: cs='EXC '+str(e)
            fs.append('%s %s%s'%(cs,c.get('name','?'),':bits' if c.get('isBitfield') else ''))
        elif c['kind']=='RecordDecl': fs.append('{'+c.get('tagUsed','')+' '+'; '.join(T(q['type']).raw+' '+q.get('name','?') for q in inner(c) if q['kind']=='FieldDecl')+'}')
    print('%s%s [%s]: %s'%('*' if n in CLASSES else '',n,f,'; '.join(fs)))
