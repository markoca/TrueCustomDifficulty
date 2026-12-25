#!/usr/bin/env python3
"""Build Data/loose-artifact-pack-manifest.csv for REMOVE LOOSE ARTIFACTS.

usage: build_loose_artifact_pack_manifest.py <dump root> [--check]

Loose artifacts are the PackOfItems actors on WorldMap_WP whose pack is one of
the artifact packs (Artifact / ArtifactCommon / ArtifactUncommon in
PackOfItemsGroupPrototypes.cfg): a fixed world spot that always spawns one
random artifact from the pack. Kept only when the spot surely exists
(SpawnOnStart = true) and no quest node names the actor. Never listed:
anomaly-field ArtifactSpawner actors, the unique Weird* spawners, the quest
Water Drip / Slug spawners and quest-spawned artifact items.
"""
import csv, io, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / 'src/TrueCustomDifficulty/Data'
DUMP = Path(sys.argv[1]) if len(sys.argv) > 1 and not sys.argv[1].startswith('--') else ROOT.parent / 'dump'
CHECK = '--check' in sys.argv
R = re.compile(r'\n([^\s:][^\n:]*?) : struct.begin[^\n]*\n(.*?)\nstruct.end', re.S)
PACKS = {'Artifact', 'ArtifactCommon', 'ArtifactUncommon'}

packs = {m.group(1): m.group(2) for m in R.finditer(
    (DUMP / 'GameData/PackOfItemsGroupPrototypes.cfg').read_text(encoding='utf-8', errors='replace'))}
for p in PACKS:
    items = re.findall(r'ItemPrototypeSID = (\S+)', packs[p])
    if not items or not all(re.fullmatch(r'[A-G]Artifact\w+', i) for i in items):
        raise SystemExit(f'pack {p} is not an artifact-only pack')
quests = ''.join((DUMP / f).read_text(encoding='utf-8', errors='replace')
                 for f in ('GameData/QuestNodePrototypes.cfg', 'DLCGameData/DLC1/QuestNodePrototypes.cfg'))
rows = []
for scope, rel in (('baseGame', 'GameData/SpawnActorPrototypes.cfg'),
                   ('dlc1', 'DLCGameData/DLC1/SpawnActorPrototypes.cfg')):
    for m in R.finditer((DUMP / rel).read_text(encoding='utf-8', errors='replace')):
        b = m.group(2)
        if 'SpawnType = ESpawnType::PackOfItems' not in b:
            continue
        pack = re.search(r'PackOfItemsPrototypeSID = (\S+)', b)
        if not pack or pack.group(1) not in PACKS:
            continue
        level = re.search(r'LevelName = (\S+)', b).group(1)
        sid = m.group(1)
        if level != 'WorldMap_WP' or 'SpawnOnStart = true' not in b or sid in quests:
            continue
        rows.append(dict(scope=scope, source_file=rel, level_name=level, actor_sid=sid, pack_sid=pack.group(1)))

buf = io.StringIO()
w = csv.DictWriter(buf, fieldnames=list(rows[0]), lineterminator='\r\n')
w.writeheader()
w.writerows(rows)
path = DATA / 'loose-artifact-pack-manifest.csv'
if CHECK:
    ok = path.exists() and path.read_bytes() == buf.getvalue().encode('utf-8')
    print('[PASS]' if ok else '[FAIL]', 'loose artifact pack manifest up to date')
    sys.exit(0 if ok else 1)
path.write_bytes(buf.getvalue().encode('utf-8'))
print(len(rows), 'spots:', sum(r['scope'] == 'baseGame' for r in rows), 'base,', sum(r['scope'] == 'dlc1' for r in rows), 'DLC1')
