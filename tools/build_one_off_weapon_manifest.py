#!/usr/bin/env python3
"""Build Data/one-off-weapon-slot-manifest.csv: hand-placed / quest-filled
single-container weapon spots (stash, story stash, quest body) that the
regular Shuffle Loose Weapons surface does not cover.

usage: build_one_off_weapon_manifest.py <dump root> [--check]

Each row is one weapon entry or one dependent entry (its ammo, its own
magazine) inside a curated generator. A row is rejected (build fails) when the
generator, the entry, its caliber or its tier cannot be proven from the dump,
or when the generator's quest asks for that weapon by SID (fetch / give check).
"""
import csv, io, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / 'src/TrueCustomDifficulty/Data'
DUMP = Path(sys.argv[1]) if len(sys.argv) > 1 and not sys.argv[1].startswith('--') else ROOT.parent / 'dump'
CHECK = '--check' in sys.argv
R = re.compile(r'\n([^\s:][^\n:]*?) : struct.begin[^\n]*\n(.*?)\nstruct.end', re.S)

# group: A quest-filled stash, B quest body, C story stash placed in the world,
# D special stash. Excluded on purpose: the 14 regular stash weapons (already
# in the shuffle), unique weapons (Shuffle Unique), NPC loadouts (EQ82 rifles,
# Richter, General NPC sets) and every quest node whose target can be a live
# NPC (E09_EQ02 StashRight, EQ05 Krasnov, SQ47 Zahar).
CURATED = {
    'Stash_EQ66_LihachLoot': 'A', 'EQ151_QSBIG_ScarStash': 'A', 'SQ47_QSBIG_AkopanStash': 'A',
    'EQ35_QSBIG_Stash': 'A', 'EQ60_QSBIG_Stash': 'A', 'EQ164_QSBIG_LootStash': 'A',
    'SQ102_QSBIG_CherepStash_var1': 'A', 'SQ102_QSBIG_CherepStash_var2': 'A',
    'ANCQ24_QSBIG_Stash': 'A', 'ARG01_QSBIG_SuperStash': 'A', 'DLC01_EQ03_Stash': 'A',
    'SQ02_Corpse': 'B', 'SQ94_QSBIG_Deadbody': 'B', 'EQ143_QSBIG_DeadBodyRybakin': 'B',
    'EQ144_QSBIG_ArtemPodvodnikBody': 'B',
    'ANCQ23_QSBIG_Stash': 'C', 'Stash_E03_MQ03_RoseveltStash': 'C', 'Stash_E03_MQ03_ShachStash': 'C',
    'E03_MQ05_QSBIG_NestorStash': 'C', 'E11_MQ01_QSBIG_DarkStash': 'C', 'E11_MQ01_QSBIG_RooseveltStash': 'C',
    'EQ79_QSBIG_LootStash': 'C', 'SQ87_QSBIG_StashAdic': 'C', 'Stash_EQ70_StashDimona': 'C',
    'DLC01_ANCQ_IF_04_Stash': 'C', 'DLC01_EQ00_Stash': 'C', 'DLC01_MQ03_Stash': 'C',
    'DLC01_MQ06_Stash_teleport': 'C', 'DLC01_SQ06_Stash': 'C',
    'StashX19_2DB4EE78404EF8EDA5A6FDAF9DF61434': 'D', 'StashX19_8E8EF17B42AFDEF7D1207D8906625C49': 'D',
    'StashX19_BE7CEA964ACDE48092EF47A653A4AE44': 'D', 'CNPPStash_IntegralGun': 'D', 'CNPPStash_ZubrGun': 'D',
    'IronForestStash_AA1A846B4EF10FF3806EF6B25CFD5614': 'D', 'StashIronForest_06FF15EB4F899FFF384E6B90D4071A35': 'D',
}


def roots(path):
    return {m.group(1): m.group(2) for m in R.finditer(path.read_text(encoding='utf-8', errors='replace'))}


pool = {r['item_sid']: r for r in csv.DictReader((DATA / 'world-weapon-shuffle-pool.csv').open(encoding='utf-8-sig'))}
setup = roots(DUMP / 'GameData/WeaponData/WeaponGeneralSetupPrototypes.cfg')
caliber = {}
for sid in pool:
    body = setup.get(sid) or setup.get(sid + '_GS')
    m = re.search(r'\n   AmmoCaliber = EAmmoCaliber::(\S+)', body or '')
    if not m:
        raise SystemExit(f'no caliber for {sid}')
    caliber[sid] = m.group(1)
items = roots(DUMP / 'GameData/ItemPrototypes.cfg')
ammo_sids = sorted(s for s in items if re.fullmatch(r'A\d{3}[A-Za-z]*[A-Z]', s))

gens = {}
for scope, f in (('base', 'GameData/ItemGeneratorPrototypes.cfg'), ('dlc1', 'DLCGameData/DLC1/ItemGeneratorPrototypes.cfg')):
    for k, v in roots(DUMP / f).items():
        gens[k] = (scope, v)
quest_text = ''.join((DUMP / f).read_text(encoding='utf-8', errors='replace')
                     for f in ('GameData/QuestNodePrototypes.cfg', 'DLCGameData/DLC1/QuestNodePrototypes.cfg'))
quest_nodes = {m.group(1): m.group(2) for m in R.finditer(quest_text)}


def entries(body):
    """Yield (node_path, fields) for every ItemGenerator/[c]/PossibleItems/[i]."""
    lines = body.split('\n')
    stack, cur = [], None
    for line in lines:
        s = line.strip()
        m = re.match(r'(\S+) : struct.begin', s)
        if m:
            stack.append(m.group(1))
            if len(stack) == 5 and cur is not None:
                cur[1]['__child_' + m.group(1)] = '1'
            if len(stack) == 4 and stack[0] == 'ItemGenerator' and stack[2] == 'PossibleItems':
                cur = ('/'.join(stack), {})
            continue
        if s == 'struct.end':
            if len(stack) == 4 and cur:
                yield cur
                cur = None
            if stack:
                stack.pop()
            continue
        if cur is not None and len(stack) == 4 and '=' in s:
            k, _, v = s.partition('=')
            cur[1][k.strip()] = v.strip()


def quest_asks_for(gen, weapon):
    """True when a quest node that sets this generator belongs to a quest that
    also names the weapon SID anywhere (give / fetch / variable checks)."""
    quests = {re.search(r'QuestSID = (\S+)', b).group(1)
              for b in quest_nodes.values()
              if re.search(r'ItemGeneratorSID = ' + re.escape(gen) + r'\b', b) and 'QuestSID' in b}
    # Actor-placed story stashes: the quest is named in the generator SID
    # (E03_MQ03_..., EQ79_..., DLC01_SQ06_...).
    m = re.match(r'(?:Stash_)?((?:DLC01_)?(?:E\d+_)?(?:[A-Z]+Q\d+|ANCQ\d+|ANCQ_IF_\d+|ARG\d+))', gen)
    prefixes = set(quests) | ({m.group(1)} if m else set())
    return any(re.search(r'QuestSID = ' + re.escape(q), b) and re.search(r'= ' + re.escape(weapon) + r'\b', b)
               for q in prefixes for b in quest_nodes.values())


out, unsafe = [], []
for gen, group in CURATED.items():
    if gen not in gens:
        raise SystemExit('missing generator ' + gen)
    scope, body = gens[gen]
    es = list(entries(body))
    weapons = [(p, f) for p, f in es if f.get('ItemPrototypeSID') in pool]
    if len(weapons) != 1:
        raise SystemExit(f'{gen}: expected exactly one pool weapon, found {len(weapons)}')
    wpath, wf = weapons[0]
    wsid = wf['ItemPrototypeSID']
    if quest_asks_for(gen, wsid):
        unsafe.append(f'{gen} ({wsid})')
        continue
    base = re.sub(r'_(ST|PP|SG|HG|SP|DMR|MG)$', '', wsid)
    out.append(dict(group=group, scope=scope, generator_sid=gen, role='weapon', node_path=wpath,
                    item_sid=wsid, family=pool[wsid]['family'], tier=pool[wsid]['tier'],
                    caliber=caliber[wsid], min_count=wf.get('MinCount', ''), max_count=wf.get('MaxCount', ''),
                    upgrades='1' if '__child_Upgrades' in wf else ''))
    for p, f in es:
        sid = f.get('ItemPrototypeSID', '')
        if sid in ammo_sids and sid.startswith(caliber[wsid]) and re.fullmatch(caliber[wsid] + r'[A-Z]', sid):
            out.append(dict(group=group, scope=scope, generator_sid=gen, role='ammo', node_path=p, item_sid=sid,
                            family='', tier='', caliber=caliber[wsid], min_count=f.get('MinCount', '1'),
                            max_count=f.get('MaxCount', f.get('MinCount', '1')), upgrades=''))
        elif re.fullmatch(r'Gun[A-Za-z0-9]+_Mag[A-Za-z]+', sid) and (sid.startswith(base + '_') or
                                                                   (sid.startswith('GunAK_') and base in ('GunAK74', 'GunAKU'))):
            out.append(dict(group=group, scope=scope, generator_sid=gen, role='magazine', node_path=p, item_sid=sid,
                            family='', tier='', caliber='', min_count='', max_count='', upgrades=''))

buf = io.StringIO()
w = csv.DictWriter(buf, fieldnames=list(out[0].keys()), lineterminator='\r\n')
w.writeheader()
w.writerows(out)
text = buf.getvalue()
path = DATA / 'one-off-weapon-slot-manifest.csv'
# The writer's caliber table must match the dump for every pool weapon.
cs = (ROOT / 'src/TrueCustomDifficulty/Services/CfgPatchWriterService.OneOffWeapons.cs').read_text(encoding='utf-8')
table = dict(re.findall(r'\["(Gun[A-Za-z0-9_]+)"\] = "(A\w+)"', cs))
drift = {k: (table.get(k), v) for k, v in caliber.items() if k != 'GunThreeLine_SP' and table.get(k) != v}
if drift:
    raise SystemExit(f'OneOffWeaponCaliber drift: {drift}')
if CHECK:
    ok = path.exists() and path.read_bytes() == text.encode('utf-8')
    print('[PASS]' if ok else '[FAIL]', 'one-off weapon manifest up to date')
    sys.exit(0 if ok else 1)
path.write_text(text, encoding='utf-8', newline='')
from collections import Counter
print(len(out), 'rows', Counter(r['role'] for r in out), Counter((r['family'] == 'Pistol', r['tier']) for r in out if r['role'] == 'weapon'))
print('skipped, quest names the weapon:', ', '.join(unsafe) or 'none')
