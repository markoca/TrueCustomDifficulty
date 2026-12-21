#!/usr/bin/env python3
"""Audit a BUILT TCD mod against the decoded vanilla 2.1 (+DLC1) CFG dump.

usage: audit_built_mod_against_dump.py <unpacked mod>/Stalker2/Content/GameLite <dump root>

The dump root contains GameData/ and DLCGameData/DLC1/ (flattened .cfg files).
Reports, per category:
  bpatch-missing-root / bpatch-missing-child / removenode-missing
      a BPatch path that does not exist in the effective (refkey-resolved)
      vanilla struct. Mod branches (KnivesPack, Backpacks, ...) are expected
      when those mods are installed.
  bpatch-new-key     a key not present on the effective vanilla node
                     (2026-12-21: caught 2,535 SpawnActor redirects written to
                     ItemGeneratorSettings/[n]/PrototypeSID instead of
                     ItemGeneratorSettings/[n]/ItemGenerators/[m]/PrototypeSID)
  root-key-has-whitespace  a SID used as a struct key (e.g. "LesserZone_Cabin _...")
  dangling-sid       a *SID value that names no vanilla or TCD root
  tcd-clone-of-bpatched-root / vanilla-child-of-bpatched-root
                     inheritance that may not see a TCD BPatch at runtime
  chance-out-of-range, negative-weight, min-gt-max, bad-number
Findings are a review list, not automatic failures: read each category.
Full JSON goes to /tmp/audit_build.json.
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
SUFFIX = '_patch_TrueCustomDifficulty'
findings = collections.defaultdict(list)


def add(cat, msg):
    findings[cat].append(msg)


# ---------------------------------------------------------------- vanilla
def vanilla_target(rel):
    """GameData/X/X_patch_TCD.cfg -> GameData/X.cfg ; CoreVariables.cfg_patch_TCD -> CoreVariables.cfg"""
    d, f = os.path.split(rel)
    if f.endswith('.cfg' + SUFFIX):
        return os.path.join(d, f[:-len(SUFFIX)])
    base = f.replace(SUFFIX, '')
    parent = os.path.dirname(d)
    return os.path.join(parent, base)


vanilla_cache = {}
eff_cache = {}


class Eff:
    __slots__ = ('keys', 'kids')

    def __init__(self):
        self.keys, self.kids = set(), {}


def merge_into(e, node):
    for k, _, _ in node.assigns:
        e.keys.add(k)
    for c in node.children:
        sub = e.kids.get(c.name)
        if sub is None:
            sub = e.kids[c.name] = Eff()
        merge_into(sub, c)


def copy_eff(e):
    n = Eff(); n.keys = set(e.keys); n.kids = {k: copy_eff(v) for k, v in e.kids.items()}
    return n


def effective(vrel, key, depth=0):
    ck = (vrel, key)
    if ck in eff_cache:
        return eff_cache[ck]
    roots = vanilla(vrel)
    node = roots.get(key) if roots else None
    if node is None or depth > 20:
        return None
    e = Eff()
    rk, ru = node.flag('refkey'), node.flag('refurl')
    if rk:
        prel = vrel
        if ru:
            prel = os.path.normpath(os.path.join(os.path.dirname(vrel), ru))
        if vanilla(prel) is None or rk not in (vanilla(prel) or {}):
            prel = vrel  # dump is flattened: referenced sub-files live in the parent file
        pe = effective(prel, rk, depth + 1)
        if pe is not None:
            e = copy_eff(pe)
    merge_into(e, node)
    eff_cache[ck] = e
    return e


def vanilla(rel):
    if rel not in vanilla_cache:
        p = os.path.join(DUMP, rel)
        if os.path.exists(p):
            roots, _ = parse(p)
            vanilla_cache[rel] = {r.name: r for r in roots}
        else:
            vanilla_cache[rel] = None
    return vanilla_cache[rel]


# global SID index from every dump cfg (top-level names)
SIDS = collections.defaultdict(set)   # sid -> files
for base, _, files in os.walk(DUMP):
    for f in files:
        if f.endswith('.cfg'):
            p = os.path.join(base, f)
            rel = os.path.relpath(p, DUMP)
            try:
                roots, _ = parse(p)
            except Exception as e:
                continue
            for r in roots:
                SIDS[r.name].add(rel)

# ---------------------------------------------------------------- built
patches = []
for base, _, files in os.walk(BUILT):
    if 'WorldMap_WP' in base:
        continue
    for f in files:
        p = os.path.join(base, f)
        rel = os.path.relpath(p, BUILT)
        roots, trem = parse(p)
        patches.append((rel, roots, trem))

TCD_ROOTS = {}     # sid -> (rel, node)
for rel, roots, _ in patches:
    seen = collections.Counter(r.name for r in roots)
    for name, n in seen.items():
        if n > 1:
            add('duplicate-root-in-file', f'{rel}: {name} x{n}')
    for r in roots:
        if not r.bpatch:
            if r.name in TCD_ROOTS:
                add('duplicate-new-root', f'{r.name}: {TCD_ROOTS[r.name][0]} and {rel}')
            TCD_ROOTS[r.name] = (rel, r)


def known_sid(v):
    return v in SIDS or v in TCD_ROOTS


SID_KEYS = re.compile(r'(SID|PrototypeSID|GeneratorSID|ItemGenerator|Generator)$')
SKIP_VALUES = {'Empty', 'None', 'none', '', 'true', 'false'}


def check_refs(rel, node):
    for n in node.walk():
        for k, v, line in n.assigns:
            if not SID_KEYS.search(k):
                continue
            for v in [x.strip() for x in v.split(',')]:
              if v in SKIP_VALUES or re.match(r'^-?[0-9.]+$', v) or v.startswith('E') and '::' in v:
                continue
              if '::' in v or v.startswith('"'):
                continue
              if not known_sid(v):
                add('dangling-sid', f'{rel}:{line} {n.path()}.{k} = {v}')


def compare_path(rel, vnode, pnode, vroots):
    """bpatch node vs effective vanilla node (Eff): unknown keys / children."""
    vkeys = vnode.keys
    vkids = set(vnode.kids)
    for k, v, line in pnode.assigns:
        if k not in vkeys and not re.match(r'^\[', k):
            add('bpatch-new-key', f'{rel}:{line} {pnode.path()}.{k} = {v} (not in vanilla node)')
    for c in pnode.children:
        if c.name in ('[*]',) or c.name.startswith('[') and c.name not in vkids:
            continue
        vc = vnode.kids.get(c.name)
        if vc is None:
            if c.bpatch:
                add('bpatch-missing-child', f'{rel}:{c.line} {c.path()} (bpatch on child not in vanilla)')
            continue
        if c.bpatch or not c.header:
            compare_path(rel, vc, c, vroots)
    for name, line in pnode.removes:
        if name.startswith('['):
            continue
        if name not in vnode.kids and name not in vkeys:
            add('removenode-missing', f'{rel}:{line} {pnode.path()}/{name}')


# ---------------------------------------------------------------- per patch checks
bpatched = collections.defaultdict(list)   # (vanilla rel, sid) -> patch rel
for rel, roots, trem in patches:
    vrel = vanilla_target(rel)
    vroots = vanilla(vrel)
    if vroots is None:
        add('no-vanilla-file', f'{rel} -> {vrel}')
        continue
    for name, line in trem:
        if name not in vroots:
            add('removenode-missing', f'{rel}:{line} {name} (top level)')
    for r in roots:
        if re.search(r'\s', r.name):
            add('root-key-has-whitespace', f'{rel}:{r.line} "{r.name}"')
        check_refs(rel, r)
        if r.bpatch:
            bpatched[(vrel, r.name)].append(rel)
            v = vroots.get(r.name)
            if v is None:
                where = sorted(SIDS.get(r.name, []))
                add('bpatch-missing-root', f'{rel}:{r.line} {r.name} (defined in: {where or "nowhere"})')
                continue
            compare_path(rel, effective(vrel, r.name), r, vroots)
        else:
            rk, ru = r.flag('refkey'), r.flag('refurl')
            if r.name in SIDS:
                add('new-root-shadows-vanilla', f'{rel}:{r.line} {r.name} in {sorted(SIDS[r.name])}')
            if rk and not rk.startswith('['):
                if rk not in SIDS and rk not in TCD_ROOTS:
                    add('refkey-missing', f'{rel}:{r.line} {r.name} refkey={rk}')

# ---------------------------------------------------------------- inheritance gaps
# vanilla children whose parent TCD bpatched but which TCD did not patch itself
for (vrel, sid), rels in bpatched.items():
    vroots = vanilla(vrel)
    kids = [n for n, node in vroots.items()
            if node.flag('refkey') == sid and not node.flag('refurl')]
    unpatched = [k for k in kids if (vrel, k) not in bpatched]
    if unpatched:
        add('vanilla-child-of-bpatched-root', f'{vrel}: {sid} -> {len(unpatched)} unpatched children e.g. {unpatched[:4]}')

# TCD clones referencing bpatched roots of the same file
for sid, (rel, node) in TCD_ROOTS.items():
    rk = node.flag('refkey')
    if rk and (vanilla_target(rel), rk) in bpatched:
        add('tcd-clone-of-bpatched-root', f'{rel}: {sid} refkey={rk}')

# ---------------------------------------------------------------- value sanity
for rel, roots, _ in patches:
    for r in roots:
        for n in r.walk():
            d = {k: v for k, v, _ in n.assigns}
            for k, v, line in n.assigns:
                if v.lower() in ('nan', 'inf', '-inf') or 'e+' in v.lower() and re.match(r'^-?[0-9.]+e', v.lower()):
                    add('bad-number', f'{rel}:{line} {n.path()}.{k} = {v}')
                if k == 'Chance':
                    try:
                        x = float(v.rstrip('f'))
                        if x < 0 or x > 1.0000001:
                            add('chance-out-of-range', f'{rel}:{line} {n.path()} Chance={v}')
                    except ValueError:
                        add('bad-number', f'{rel}:{line} {n.path()}.Chance = {v}')
                if k == 'Weight':
                    try:
                        if float(v.rstrip('f')) < 0:
                            add('negative-weight', f'{rel}:{line} {n.path()} Weight={v}')
                    except ValueError:
                        pass
            for lo, hi in (('MinCount', 'MaxCount'), ('AmmoMinCount', 'AmmoMaxCount'), ('MinDurability', 'MaxDurability')):
                if lo in d and hi in d:
                    try:
                        if float(d[lo]) > float(d[hi]):
                            add('min-gt-max', f'{rel}:{n.line} {n.path()} {lo}={d[lo]} {hi}={d[hi]}')
                    except ValueError:
                        pass

# ---------------------------------------------------------------- report
for cat in sorted(findings):
    items = findings[cat]
    print(f'## {cat}: {len(items)}')
    for m in items[:25]:
        print('  ', m)
json.dump(findings, open('/tmp/audit_build.json', 'w'), indent=1)
