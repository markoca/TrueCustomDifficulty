#!/usr/bin/env python3
"""Which edits in a BUILT TCD mod do not change anything?

usage: audit_built_mod_noop_edits.py <unpacked mod>/Stalker2/Content/GameLite <dump root>

Compares every assignment inside a BPatch root with the effective
(refkey-resolved) vanilla value. "no-op" = same value as vanilla. Whole
list replacements (e.g. AdditionalMechanicsEffects) are compared element by
element, so a shortened list shows its kept elements as no-op although the
replacement removes the tail. New list entries / mod branches count as
"new key". 2026-12-21 Melancholy build: 5,983 assignments, 84 no-op.
"""
import sys, os, re, collections, json

HDR = re.compile(r"^(.+?)\s*:\s*struct\.begin\s*(.*)$")
REM = re.compile(r'^(\S+?)\s*:\s*removenode\s*$')


class Node:
    __slots__ = ('name', 'header', 'assigns', 'children', 'removes', 'line', 'parent')

    def __init__(self, name, header='', line=0, parent=None):
        self.name = name
        self.header = header
        self.assigns = []      # (key, value, line)
        self.children = []     # Node
        self.removes = []      # (name, line)
        self.line = line
        self.parent = parent

    @property
    def bpatch(self):
        return '{bpatch}' in self.header

    def flag(self, key):
        m = re.search(key + r'=([^;}]+)', self.header)
        return m.group(1).strip() if m else None

    def child(self, name):
        for c in self.children:
            if c.name == name:
                return c
        return None

    def get(self, key):
        for k, v, _ in self.assigns:
            if k == key:
                return v
        return None

    def path(self):
        p, n = [], self
        while n is not None:
            p.append(n.name)
            n = n.parent
        return '/'.join(reversed(p))

    def walk(self):
        yield self
        for c in self.children:
            yield from c.walk()


def parse(path):
    """Returns (roots: list[Node], top_removes: list[(name,line)])."""
    roots, top_removes, stack = [], [], []
    with open(path, encoding='utf-8-sig', errors='replace') as fh:
        for no, raw in enumerate(fh, 1):
            s = raw.split('//', 1)[0].strip()
            if not s:
                continue
            m = HDR.match(s)
            if m:
                parent = stack[-1] if stack else None
                n = Node(m.group(1), m.group(2).strip(), no, parent)
                (parent.children if parent else roots).append(n)
                stack.append(n)
                continue
            if s == 'struct.end':
                if stack:
                    stack.pop()
                continue
            m = REM.match(s)
            if m:
                (stack[-1].removes if stack else top_removes).append((m.group(1), no))
                continue
            k, eq, v = s.partition('=')
            if eq and stack:
                stack[-1].assigns.append((k.strip(), v.strip(), no))
    return roots, top_removes
BUILT, DUMP = sys.argv[1], sys.argv[2]
SUF = '_patch_TrueCustomDifficulty'
def vtarget(rel):
    d, f = os.path.split(rel)
    if f.endswith('.cfg' + SUF): return os.path.join(d, f[:-len(SUF)])
    return os.path.join(os.path.dirname(d), f.replace(SUF, ''))
vc = {}
def vroots(rel):
    if rel not in vc:
        p = os.path.join(DUMP, rel)
        vc[rel] = {r.name: r for r in parse(p)[0]} if os.path.exists(p) else None
    return vc[rel]
class E:
    __slots__=('vals','kids')
    def __init__(s): s.vals={}; s.kids={}
def merge(e,n):
    for k,v,_ in n.assigns: e.vals[k]=v
    for c in n.children:
        merge(e.kids.setdefault(c.name,E()),c)
def cp(e):
    n=E(); n.vals=dict(e.vals); n.kids={k:cp(v) for k,v in e.kids.items()}; return n
ec={}
def eff(rel,key,d=0):
    if (rel,key) in ec: return ec[(rel,key)]
    r=vroots(rel); n=r.get(key) if r else None
    if n is None or d>20: return None
    e=E(); rk,ru=n.flag('refkey'),n.flag('refurl')
    if rk:
        pr=rel
        if ru:
            pr=os.path.normpath(os.path.join(os.path.dirname(rel),ru))
        if vroots(pr) is None or rk not in (vroots(pr) or {}): pr=rel
        pe=eff(pr,rk,d+1)
        if pe: e=cp(pe)
    merge(e,n); ec[(rel,key)]=e; return e
def num(v):
    try: return float(v.rstrip('f'))
    except: return None
def same(a,b):
    if a==b: return True
    x,y=num(a),num(b)
    return x is not None and y is not None and abs(x-y)<=1e-6*max(1,abs(x),abs(y))
noop=collections.Counter(); real=collections.Counter(); newk=collections.Counter(); ex={}
tot=0
def walk(rel,pn,vn,path):
    global tot
    for k,v,_ in pn.assigns:
        tot+=1
        pat=(rel.split('/')[-1].replace(SUF,''), re.sub(r'\[\d+\]','[n]','/'.join(path[1:]))+'.'+k)
        if vn is None or k not in vn.vals:
            newk[pat]+=1; continue
        if same(v,vn.vals[k]):
            noop[pat]+=1; ex.setdefault(pat,f'{"/".join(path)}.{k} = {v} (vanilla {vn.vals[k]})')
        else: real[pat]+=1
    for c in pn.children:
        walk(rel,c,vn.kids.get(c.name) if vn and (c.bpatch or not c.header) else None,path+[c.name])
for base,_,fs in os.walk(BUILT):
    if 'WorldMap_WP' in base: continue
    for f in fs:
        rel=os.path.relpath(os.path.join(base,f),BUILT)
        vr=vtarget(rel)
        if vroots(vr) is None: continue
        for r in parse(os.path.join(base,f))[0]:
            if not r.bpatch: continue
            walk(rel,r,eff(vr,r.name),[r.name])
print('assignments in bpatch roots:',tot,'no-op:',sum(noop.values()),'changed:',sum(real.values()),'new key:',sum(newk.values()))
rows=[]
for pat,n in sorted(noop.items(),key=lambda x:-x[1]):
    rows.append((n,real.get(pat,0),pat,ex[pat]))
json.dump(rows,open('/tmp/noop.json','w'),indent=0)
for n,r,pat,e in rows[:70]: print(f'{n:5} noop {r:5} real  {pat[0][:28]:28} {pat[1][:70]:70} | {e[:110]}')
