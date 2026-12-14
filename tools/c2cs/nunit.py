"""Turn the C style test functions into NUnit tests."""
import re,os,glob
from paths import SRC
SUB=set(); MAIN=set(); CALLED={}
for f in glob.glob(os.path.join(SRC,'test','test_*.c')):
    s=open(f,encoding='utf-8').read()
    SUB|=set(re.findall(r'RUN_SUBTEST\(\s*(\w+)\s*\)',s))
    for n in re.findall(r'\b(\w+Test\w*)\s*\(',s): CALLED[n]=CALLED.get(n,0)+1
    for m in re.finditer(r'^int (\w+Test)\( void \)\n\{(.*?)^\}',s,re.S|re.M): MAIN.add((m[1],'RUN_SUBTEST' in m[2]))
RUNNERS={n for n,sub in MAIN if sub}
PLAIN={n for n,sub in MAIN if not sub}
RECORDING=re.compile(r'b3CreateRecording|b3RecPlayer|b3ValidateReplay|b3Hash64NonZero|HashProbe|b3ValidateCompound|b3DynamicTree_Save|b3GetByteCount|compound\.byteCount')

def ensure(t):
    t=re.sub(r'^( *)do\n *\{\n *if \((?:\((.*)\)|(.*)) == false\)\n *\{\n *Console\.Write(?:Line)?\(.*\);\n *return 1;\n *\}\n *\}\n *while \(false\);\n',lambda m:'%sAssert.That(%s);\n'%(m[1],m[2] or m[3]),t,flags=re.M)
    t=re.sub(r'^( *)do\n *\{\n *if \((.*) < -(.*?) \|\| (.*?) < .*\)\n *\{\n *Console\.Write(?:Line)?\(.*\);\n *return 1;\n *\}\n *\}\n *while \(false\);\n',lambda m:'%sAssert.That(%s, Is.InRange(-%s, %s));\n'%(m[1],m[2].strip(),m[3],m[4]),t,flags=re.M)
    return t

def convert(name,t):
    """returns the new text or None to drop the function"""
    t=re.sub(r'^ *Assert\.That\(compound\.(byteCount|nodeOffset).*\n','',ensure(t),flags=re.M)
    if name in RUNNERS or RECORDING.search(t): return None
    seen={}
    def once(m):
        seen[m[1]]=k=seen.get(m[1],0)+1
        return m[0] if k==1 else re.sub(r'\b%sBox\b'%m[1],'%sBox%d'%(m[1],k),m[0])
    t=re.sub(r'^ *object (\w+)Box = .*\n.*\n.*\n',once,t,flags=re.M)
    if name not in SUB and name not in PLAIN: return t
    rets=re.findall(r'\breturn\b *([^;]*);',t)
    new='Run' if name in PLAIN else name
    if all(r in('0','1') for r in rets):
        t=re.sub(r'public static int %s\(\)'%name,'[Test]\n        public static void %s()'%new,t)
        t=re.sub(r'\n+ *return 0;\n( *\}\s*)$',r'\n\1',t)
        t=re.sub(r'\breturn 0;','return;',t); t=re.sub(r'\breturn 1;','Assert.Fail();',t)
    else: t=re.sub(r'public static int %s\(\)'%name,'[Test(ExpectedResult = 0)]\n        public static int %s()'%new,t)
    return t
