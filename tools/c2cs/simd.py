"""Translate simd_sse2.h and simd_avx2.h to C#. The intrinsics map to B3Intrinsics, written by hand."""
import re
from paths import SRC,ROOT
T={'b3FloatW4':'Vector128<float>','b3V32':'Vector128<float>','__m128':'Vector128<float>','__m128i':'Vector128<int>','b3FloatW8':'Vector256<float>','__m256':'Vector256<float>','__m256i':'Vector256<int>','b3AABBV':'B3AABBV'}
def conv(f):
    s=open(SRC+'/src/'+f,encoding='utf-8').read(); out=[]
    for m in re.finditer(r'((?:^//[^\n]*\n)*)^(?:static inline|B3_FORCE_INLINE) ([\w* ]+?) (b3\w+)\(([^)]*)\)\n\{\n(.*?)^\}',s,re.M|re.S):
        doc,ret,name,ps,body=m.groups()
        if name in('b3GetV','b3CpuId'): continue
        p=[]
        for q in re.sub(r'\s+',' ',ps).strip().split(','):
            q=q.strip()
            if q in('','void'): continue
            c=q.startswith('const '); q=q[6:] if c else q
            if '*' in q:
                t,n=[x.strip() for x in q.split('*')]; t=T.get(t,{'b3AABB':'B3AABB','b3TreeNode':'B3TreeNode'}.get(t,t)); p.append(('ref readonly ' if c else 'ref ')+t+' '+n)
            else: t,n=q.split(' '); p.append(T.get(t,t)+' '+n)
        b=body.replace('\t','    ')
        b=re.sub(r'#if defined\( _MSC_VER \).*?#else\n(.*?)#endif\n',r'\1',b,flags=re.S)
        b=re.sub(r'\( ',r'(',b); b=re.sub(r' \)',')',b)
        b=re.sub(r'\(const __m(?:128|256)i\*\)(\w+)',r'in \1',b)
        b=b.replace('const float* base = &aabb->lowerBound.x;','ref float start = ref Unsafe.AsRef(in aabb.lowerBound.X);').replace('float* base = &aabb->lowerBound.x;','ref float start = ref aabb.lowerBound.X;')
        b=re.sub(r'base \+ 2','ref Unsafe.Add(ref start, 2)',b); b=re.sub(r'\bbase\b','ref start',b)
        b=b.replace('_mm_loadu_ps(ref ','_mm_loadu_ps(in ').replace('(in Unsafe','(in Unsafe')
        b=b.replace('src + 2','in Unsafe.Add(ref Unsafe.AsRef(in src), 2)').replace('loadl_epi64(in src)','loadl_epi64(in src)')
        b=b.replace('loadu_ps(data)','loadu_ps(in data)').replace('storeu_ps(data','storeu_ps(ref data')
        b=re.sub(r'\*(c\d) =',r'\1 =',b)
        b=b.replace('&node->aabb','in node.aabb').replace('b3LoadAABBV(a)','b3LoadAABBV(in a)').replace('b3LoadAABBV(b)','b3LoadAABBV(in b)')
        b=re.sub(r'&pair\[0\]\.aabb','in pair.aabb',b); b=re.sub(r'&pair\[1\]\.aabb','in Unsafe.Add(ref Unsafe.AsRef(in pair), 1).aabb',b)
        b=b.replace('B3AABBV result;','B3AABBV result = default;').replace('b3AABBV result;','B3AABBV result = default;')
        for a,c in T.items(): b=re.sub(r'\b%s\b'%a,c,b)
        b=''.join('        '+l+'\n' if l.strip() else '\n' for l in b.rstrip('\n').split('\n'))
        d=''.join('        '+l+'\n' for l in doc.strip().split('\n')) if doc.strip() else ''
        out.append('%s        [MethodImpl(MethodImplOptions.AggressiveInlining)]\n        public static %s %s(%s)\n        {\n%s        }\n'%(d,T.get(ret,ret),name,', '.join(p),b))
    return out
h='''// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Translated from simd_sse2.h and simd_avx2.h by tools/c2cs/simd.py

using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using static Box3D.NET.B3Intrinsics;

namespace Box3D.NET
{
    public static class B3SimdOps
    {
        public static readonly Vector128<float> b3_zeroV = Vector128<float>.Zero;
        public static readonly Vector128<float> b3_halfV = Vector128.Create(0.5f, 0.5f, 0.5f, 0.5f);
        public static readonly Vector128<float> b3_oneV = Vector128.Create(1.0f, 1.0f, 1.0f, 1.0f);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetV(Vector128<float> a, int index)
        {
            return a.GetElement(index);
        }

'''
t='\n'.join(conv('simd_sse2.h')+conv('simd_avx2.h'))
t=re.sub(r'_MM_SHUFFLE\((\d), (\d), (\d), (\d)\)',lambda m:'0x%02X'%sum(int(v)<<k for v,k in zip(m.groups(),(6,4,2,0))),t)
open(ROOT+'/src/Box3D.NET/Source/B3SimdOps.cs','w',encoding='utf-8',newline='\n').write(h+t+'    }\n}\n')
