#!/usr/bin/env python3
"""Build src/TrueCustomDifficulty/Data/bluebox-fixed-item-manifest.csv from a
2.1 CFG dump: author-placed (non-tier) PossibleItems leaves inside the location
stash generators of the BlueBox containers that TCD tier-redirects.

Usage: build_bluebox_fixed_item_manifest.py <dump_root>
<dump_root> holds GameData/ and DLCGameData/DLC1/ (unpacked 2.1 CFG dump)."""
import csv, re, sys, glob
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / "src/TrueCustomDifficulty/Data"
dump = Path(sys.argv[1])

blue = {r["actor_sid"] for r in csv.DictReader(open(DATA / "physical-stashes.csv", encoding="utf-8"))
        if r["container_sid"] == "BlueBox"}
wrappers = {}  # generator -> (tier, actor)
actors = {}
for f in sorted(DATA.glob("*-stash-production-redirect-manifest.csv")):
    tier = f.name.split("-")[0]
    for r in csv.DictReader(open(f, encoding="utf-8")):
        actor = r["physical_container_sid"]
        if actor not in blue:
            continue
        actors[actor] = tier
        if r["redirect_kind"] == "LOCATION_WRAPPER_SUBGENERATOR":
            wrappers[r["prototype"]] = (tier, actor, r["node_path"].replace(".", "/"), r["file"])

def blocks(path):
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    out = {}
    for m in re.finditer(r"^(\S+) : struct\.begin[^\n]*\n(.*?)^struct\.end", text, re.M | re.S):
        out[m.group(1)] = m.group(2)
    return out

src = {}
src.update({k: ("GameData/ItemGeneratorPrototypes.cfg", v)
            for k, v in blocks(dump / "GameData/ItemGeneratorPrototypes.cfg").items()})
src.update({k: ("DLCGameData/DLC1/ItemGeneratorPrototypes.cfg", v)
            for k, v in blocks(dump / "DLCGameData/DLC1/ItemGeneratorPrototypes.cfg").items()})

def parse(body):
    """Yield (category_index, fields, entries[(entry_index, fields)])."""
    stack, cats = [], {}
    for raw in body.splitlines():
        s = raw.split("//")[0].strip()
        if not s:
            continue
        m = re.match(r"^(\S+)\s*:\s*struct\.begin", s)
        if m:
            stack.append(m.group(1))
            if len(stack) == 2 and stack[0] == "ItemGenerator":
                cats[stack[1]] = ({}, {})
            if len(stack) == 4 and stack[2] == "PossibleItems":
                cats[stack[1]][1][stack[3]] = {}
            continue
        if s == "struct.end":
            stack.pop(); continue
        k, _, v = s.partition("=")
        k, v = k.strip(), v.strip()
        if len(stack) == 2 and stack[1] in cats:
            cats[stack[1]][0][k] = v
        elif len(stack) == 4 and stack[2] == "PossibleItems":
            cats[stack[1]][1][stack[3]][k] = v
    return cats

rows = []
for gen, (tier, actor, tier_path, rfile) in sorted(wrappers.items()):
    file, body = src[gen]
    assert file == rfile, (gen, file, rfile)
    for cat, (cfields, entries) in parse(body).items():
        uses_weight = any("Weight" in e for e in entries.values())
        total_weight = sum(float(e.get("Weight", "0")) for e in entries.values())
        for entry, fields in entries.items():
            path = f"ItemGenerator/{cat}/PossibleItems/{entry}"
            if path == tier_path:
                continue  # the tier sub-generator: covered by TCD_BlueBox_* clones
            sid = fields.get("ItemPrototypeSID") or fields.get("ItemGeneratorPrototypeSID") or ""
            if sid.lower() == "empty":
                continue
            chance = fields.get("Chance", "")
            if chance and float(chance) <= 0.0:
                continue
            rows.append({
                "scope": "dlc1" if file.startswith("DLCGameData") else "base",
                "file": file, "tier": tier, "actor_sid": actor, "generator_sid": gen,
                "entry_node_path": path, "item_sid": sid,
                "chance": chance, "weight": fields.get("Weight", "") if uses_weight else "",
                "category_weight_total": f"{total_weight:g}" if uses_weight else "",
                "category_entry_count": str(len(entries)),
            })

out = DATA / "bluebox-fixed-item-manifest.csv"
with open(out, "w", newline="", encoding="utf-8") as fh:
    w = csv.DictWriter(fh, fieldnames=list(rows[0].keys()), lineterminator="\n")
    w.writeheader(); w.writerows(rows)
with open(DATA / "bluebox-actor-manifest.csv", "w", newline="", encoding="utf-8") as fh:
    w = csv.writer(fh, lineterminator="\n")
    w.writerow(["actor_sid", "tier"])
    for actor, tier in sorted(actors.items()):
        w.writerow([actor, tier])

print(f"{len(actors)} redirected BlueBox actors, {len(wrappers)} location wrappers, {len(rows)} fixed leaves -> {out.name}")
