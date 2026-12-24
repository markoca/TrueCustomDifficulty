#!/usr/bin/env python3
"""Build the ALL STASHES relocation manifests for Attachment / Blueprint Shuffle.

usage: build_stash_relocation_manifests.py <dump root> [--check]

Inputs: decoded 2.1 GameData + DLCGameData/DLC1 dump, the existing audited
attachment / blueprint / Extra Stash Gear manifests and the community region
polygons. Outputs (src/TrueCustomDifficulty/Data):

  stash-relocation-destinations.csv  ordinary single-rank stashes that may
      receive a relocated item: scope, file, actor, rank (N/E/V/M), the
      ItemGeneratorSettings index of that rank branch, the native generator
      count of that branch (first free ItemGenerators index) and map region.
  blueprint-relocation-manifest.csv  77 blueprint generators, the origin
      actor links to neutralise and the origin level (native stash rank).
  attachment-relocation-manifest.csv 67 attachment instances (60 generator
      entries + 7 direct pickups) with entry mode / chance and origin level.

"Level" is the game's own stash rank (ERank of the ItemGeneratorSettings
branch). An origin without exactly one native rank (multi-rank actor, loose
world pickup, non-stash container) takes the most common destination rank of
its map region (community polygons; DLC1: most common DLC1 rank).
"""
import csv, io, json, re, sys
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / 'src/TrueCustomDifficulty/Data'
GEO = ROOT / 'tools/data/stalker2-community-regions.json'
DUMP = Path(sys.argv[1]) if len(sys.argv) > 1 and not sys.argv[1].startswith('--') else ROOT.parent / 'dump'
CHECK = '--check' in sys.argv
RANK = {'ERank::Newbie': 'N', 'ERank::Experienced': 'E', 'ERank::Veteran': 'V', 'ERank::Master': 'M'}
FILES = {'base': 'GameData/SpawnActorPrototypes.cfg', 'dlc1': 'DLCGameData/DLC1/SpawnActorPrototypes.cfg'}
HDR = re.compile(r'^(.+?)\s*:\s*struct\.begin')


class Node:
    __slots__ = ('name', 'vals', 'kids')

    def __init__(self, name):
        self.name, self.vals, self.kids = name, {}, {}


def parse(path):
    roots, stack = {}, []
    with open(path, encoding='utf-8-sig', errors='replace') as fh:
        for raw in fh:
            s = raw.split('//', 1)[0].strip()
            if not s:
                continue
            m = HDR.match(s)
            if m:
                n = Node(m.group(1))
                if stack:
                    stack[-1].kids[n.name] = n
                else:
                    roots[n.name] = n
                stack.append(n)
            elif s == 'struct.end':
                if stack:
                    stack.pop()
            elif '=' in s and stack:
                k, _, v = s.partition('=')
                stack[-1].vals[k.strip()] = v.strip()
    return roots


def rows(name):
    with (DATA / name).open(newline='', encoding='utf-8-sig') as fh:
        return list(csv.DictReader(fh))


def inside(x, y, ring):
    hit = False
    for i in range(len(ring)):
        ax, ay = ring[i]
        bx, by = ring[i - 1]
        if (ay > y) != (by > y) and x < (bx - ax) * (y - ay) / (by - ay) + ax:
            hit = not hit
    return hit


FEATURES = json.loads(GEO.read_text(encoding='utf-8'))['features']


def region_of(node):
    try:
        x, y = float(node.vals['PositionX']) / 100, float(node.vals['PositionY']) / 100
    except (KeyError, ValueError):
        return 'UNRESOLVED'
    names = [f['properties']['svgID'].lstrip('#') for f in FEATURES
             if inside(x, y, f['geometry']['coordinates'][0])]
    return names[0] if len(names) == 1 else 'UNRESOLVED'


def branches(actor):
    igs = actor.kids.get('ItemGeneratorSettings')
    return list(igs.kids.values()) if igs else []


spawn = {scope: parse(DUMP / f) for scope, f in FILES.items()}
igp = parse(DUMP / 'GameData/ItemGeneratorPrototypes.cfg')
igp.update(parse(DUMP / 'DLCGameData/DLC1/ItemGeneratorPrototypes.cfg'))

# ---------------------------------------------------------------- destinations
protected = {r['ActorSID'] for r in rows('base-stash-protected-actor-manifest.csv')}
attach_gen = rows('world-attachment-generator-manifest.csv')
attach_dir = rows('world-attachment-direct-manifest.csv')
blue = rows('blueprint-shuffle-manifest.csv')
origin_actors = {r['actor_sid'] for r in attach_gen} | {r['world_source_id'] for r in blue}
dest = []
for g in rows('stash-gear-actor-ranks.csv'):
    if g['RankCodes'] not in RANK.values() or g['ActorSID'] in protected or g['ActorSID'] in origin_actors:
        continue
    actor = spawn[g['Scope']][g['ActorSID']]
    br = branches(actor)
    if len(br) != 1 or RANK.get(br[0].vals.get('PlayerRank')) != g['RankCodes']:
        continue
    gens = br[0].kids.get('ItemGenerators')
    kids = list(gens.kids.values()) if gens else []
    count = sum(1 for k in kids if k.vals.get('PrototypeSID'))
    if count != int(g['ExistingGeneratorCount']):
        raise SystemExit(f'generator count drift {g["ActorSID"]}')
    # Only contiguous, fully authored lists: the appended link index is then
    # unambiguous (Extra Stash Gear owns [count], relocation takes the next one).
    if count == 0 or [k.name for k in kids] != [f'[{i}]' for i in range(count)]:
        continue
    dest.append(dict(scope=g['Scope'], file=FILES[g['Scope']], actor_sid=g['ActorSID'], rank=g['RankCodes'],
                     setting_index=br[0].name, generator_count=count,
                     region=region_of(actor) if g['Scope'] == 'base' else 'dlc1'))

region_rank = {}
by_region = defaultdict(Counter)
for d in dest:
    by_region[d['region']][d['rank']] += 1
for reg, c in by_region.items():
    region_rank[reg] = sorted(c.items(), key=lambda kv: (-kv[1], 'NEVM'.index(kv[0])))[0][0]


def origin_level(scope, actor_sid, paths):
    actor = spawn[scope][actor_sid]
    br = branches(actor)
    ranks = {RANK.get(br_node.vals.get('PlayerRank')) for br_node in br
             if any(p.split('/')[1] == br_node.name for p in paths)} if paths else set()
    if len(br) >= 1 and len(ranks) == 1 and None not in ranks and len({RANK.get(b.vals.get('PlayerRank')) for b in br}) == 1:
        return ranks.pop(), 'NATIVE_RANK'
    reg = region_of(actor) if scope == 'base' else 'dlc1'
    if reg not in region_rank:
        raise SystemExit(f'no region rank for {actor_sid} ({reg})')
    return region_rank[reg], 'REGION_' + reg


# ---------------------------------------------------------------- blueprints
blue_out = []
for r in blue:
    actor = spawn['base'][r['world_source_id']]
    links = []
    for b in branches(actor):
        for k, g in (b.kids.get('ItemGenerators').kids.items() if b.kids.get('ItemGenerators') else []):
            if g.vals.get('PrototypeSID') == r['generator_sid']:
                links.append(f'ItemGeneratorSettings/{b.name}/ItemGenerators/{k}')
    if not links:
        raise SystemExit('blueprint link missing ' + r['generator_sid'])
    level, ev = origin_level('base', r['world_source_id'], links)
    blue_out.append(dict(generator_sid=r['generator_sid'], item_sid=r['item_sid'], origin_actor_sid=r['world_source_id'],
                         origin_link_paths=';'.join(links), level=level, level_evidence=ev))

# ---------------------------------------------------------------- attachments
att_out = []
for r in attach_gen:
    g = igp[r['generator_sid']]
    parts = r['entry_node_path'].split('/')
    node = g
    for p in parts:
        node = node.kids[p]
    mode = 'weight' if 'Weight' in node.vals else 'chance'
    if mode == 'chance':
        chance = node.vals.get('Chance', '1').rstrip('f')
    else:
        # Weight entry: carry its native share of the weighted roll.
        node_parent = g
        for p in parts[:-1]:
            node_parent = node_parent.kids[p]
        total = sum(float(k.vals.get('Weight', '0').rstrip('f')) for k in node_parent.kids.values())
        chance = f"{float(node.vals['Weight'].rstrip('f')) / total:.4g}"
    level, ev = origin_level(r['actor_scope'], r['actor_sid'], r['redirect_node_paths'].split(';'))
    att_out.append(dict(kind='generator', scope=r['actor_scope'], actor_sid=r['actor_sid'], clone_sid=r['clone_sid'],
                        entry_node_path=r['entry_node_path'], item_sid=r['item_sid'], category=r['category'],
                        entry_mode=mode, chance=chance, min_count=node.vals.get('MinCount', ''),
                        max_count=node.vals.get('MaxCount', ''), level=level, level_evidence=ev))
for r in attach_dir:
    level, ev = origin_level(r['scope'], r['actor_sid'], [])
    att_out.append(dict(kind='direct', scope=r['scope'], actor_sid=r['actor_sid'], clone_sid='', entry_node_path='',
                        item_sid=r['item_sid'], category=r['category'], entry_mode='direct', chance='1',
                        min_count='', max_count='', level=level, level_evidence=ev))


def render(items):
    out = io.StringIO()
    w = csv.DictWriter(out, fieldnames=list(items[0].keys()), lineterminator='\r\n')
    w.writeheader()
    w.writerows(items)
    return out.getvalue()


outputs = {'stash-relocation-destinations.csv': sorted(dest, key=lambda d: (d['scope'], d['actor_sid'])),
           'blueprint-relocation-manifest.csv': sorted(blue_out, key=lambda d: d['generator_sid']),
           'attachment-relocation-manifest.csv': att_out}
bad = 0
for name, items in outputs.items():
    text = render(items)
    path = DATA / name
    if CHECK:
        if not path.exists() or path.read_text(encoding='utf-8') != text:
            print('[FAIL] stale', name)
            bad += 1
    else:
        path.write_text(text, encoding='utf-8', newline='')
print('destinations', Counter((d['scope'], d['rank']) for d in dest))
print('region ranks', dict(sorted(region_rank.items())))
print('blueprint levels', Counter(b['level'] for b in blue_out), Counter(b['level_evidence'][:6] for b in blue_out))
print('attachment levels', Counter((a['scope'], a['level']) for a in att_out),
      Counter(a['level_evidence'][:6] for a in att_out), Counter(a['entry_mode'] for a in att_out))
sys.exit(1 if bad else 0)
