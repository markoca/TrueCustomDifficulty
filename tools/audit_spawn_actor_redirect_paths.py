#!/usr/bin/env python3
"""Every SpawnActor / generator redirect row in the production manifests must
point at a node that really exists in the decoded 2.1 dump.

usage: audit_spawn_actor_redirect_paths.py <dump root>

SpawnActorPrototypes references a generator only at
  ItemGeneratorSettings/[n]/ItemGenerators/[m]/PrototypeSID
(9,823 base + 946 DLC1 references; no other shape exists). Before
2026-12-21 the stash-tier and destructible manifests stopped at
ItemGeneratorSettings.[n], so 2,770 redirects patched a key the engine does
not have. This audit fails on any row whose node_path + key does not hold
source_value in the dump, and on any prototype that is not a struct key.
"""
import os, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / 'src/TrueCustomDifficulty/Data'
DUMP = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT.parent / 'dump'
MANIFESTS = ['cheap-stash-production-redirect-manifest.csv',
             'medium-stash-production-redirect-manifest.csv',
             'expensive-stash-production-redirect-manifest.csv',
             'destructible-ammo-production-redirect-manifest.csv',
             'destructible-grenade-production-redirect-manifest.csv']
HDR = re.compile(r'^(.+?)\s*:\s*struct\.begin')


def roots(path):
    """{root key: {'/'.join(path) + '.' + key: value}} for one cfg file."""
    out, stack, cur = {}, [], None
    with open(path, encoding='utf-8-sig', errors='replace') as fh:
        for raw in fh:
            s = raw.split('//', 1)[0].strip()
            if not s:
                continue
            m = HDR.match(s)
            if m:
                stack.append(m.group(1))
                if len(stack) == 1:
                    cur = out.setdefault(stack[0], {})
                continue
            if s == 'struct.end':
                if stack:
                    stack.pop()
                continue
            k, eq, v = s.partition('=')
            if eq and len(stack) > 1 and cur is not None:
                cur['/'.join(stack[1:]) + '.' + k.strip()] = v.strip()
    return out


cache, failures, checked = {}, [], 0
for name in MANIFESTS:
    lines = (DATA / name).read_text(encoding='utf-8-sig').splitlines()
    head = lines[0].split(',')
    col = {h: i for i, h in enumerate(head)}
    for no, line in enumerate(lines[1:], 2):
        if not line.strip():
            continue
        c = line.split(',')
        proto, path, key, src = (c[col['prototype']], c[col['node_path']],
                                 c[col['key']], c[col['source_value']])
        if re.search(r'\s', proto):
            failures.append(f'{name}:{no} prototype is a SID, not a struct key: "{proto}"')
            continue
        f = c[col['file']]
        if f not in cache:
            cache[f] = roots(DUMP / f)
        node = cache[f].get(proto)
        field = path.replace('.', '/') + '.' + key
        checked += 1
        if node is None:
            failures.append(f'{name}:{no} {proto} not a root of {f}')
        elif node.get(field) != src:
            failures.append(f'{name}:{no} {proto}/{field} = {node.get(field)!r}, manifest says {src!r}')
        elif f.endswith('SpawnActorPrototypes.cfg') and not re.fullmatch(
                r'ItemGeneratorSettings\.\[\d+\]\.ItemGenerators\.\[\d+\]', path):
            failures.append(f'{name}:{no} non-native SpawnActor generator path {path}')

for x in failures[:40]:
    print('[FAIL]', x)
print(f'{checked} redirect rows checked, {len(failures)} failures')
sys.exit(1 if failures else 0)
