#!/usr/bin/env python3
"""DELAY TOP GEAR: manifest, catalog, UI, writer and preset wiring.

Source values are checked when the manifest is built:
python3 tools/build_top_gear_delay_manifest.py BASE_GameData_DIR DLC1_DIR
"""
import csv
import json
from collections import defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
APP = ROOT / "src/TrueCustomDifficulty"
ID = "loot.topGearDelay"


def read(path):
    return (APP / path).read_text(encoding="utf-8")


rows = list(csv.DictReader((APP / "Data/top-gear-delay-manifest.csv").open(encoding="utf-8")))
assert len(rows) == 47 and len({r["change"] for r in rows}) == 23
assert len({(r["file"], r["prototype"], r["node_path"], r["key"]) for r in rows}) == 47
ranks = {r["ItemSID"]: int(r["ProgressionTier"][1])
         for r in csv.DictReader((APP / "Data/gear-progression-ranks.csv").open(encoding="utf-8"))}
swaps = [r for r in rows if r["key"] in ("ItemPrototypeSID", "ItemSID")]
for r in swaps:
    old, new = r["source_value"], r["target_value"]
    assert old != new and not old.startswith("Gun_"), r      # uniques stay
    if old in ranks and new in ranks:
        assert ranks[new] < ranks[old], r
# Quest trigger (SQ20 arena RPG) and prologue gun must never be edited.
protos = {r["prototype"] for r in rows}
assert not protos & {"8120046040B6A7232BC956BBAF8FCA6A", "3E7D96E649CA298D7F452F898B76C774"}
# Optics trade places: the same optics exist before and after.
optics = defaultdict(lambda: ([], []))
for r in rows:
    if r["change"].startswith("optic-"):
        optics[r["change"]][0].append(r["source_value"])
        optics[r["change"]][1].append(r["target_value"])
assert len(optics) == 2 and all(sorted(a) == sorted(b) for a, b in optics.values())
# A swapped actor carries item, prototype and mesh together.
for sid in {r["prototype"] for r in rows if r["file"].endswith("SpawnActorPrototypes.cfg")}:
    keys = {r["key"]: r["target_value"] for r in rows if r["prototype"] == sid}
    assert keys["ItemSID"] == keys["SpawnedPrototypeSID"] and "Mesh'" in keys["MeshPath"], sid
catalog = {p["id"]: p for p in json.loads(read("Data/parameters.json"))["parameters"]}
assert catalog[ID]["control"] == "toggle" and catalog[ID]["vanilla"] == {"All": False}
special = json.loads(read("Data/cfg-writer-baseline.json"))["special"]["topGearDelay"]
assert special["parameterId"] == ID and special["edits"] == len(rows)
writer = read("Services/CfgPatchWriterService.cs")
assert "supported.Add(TopGearDelayId);" in writer
assert writer.index("editCount += WriteWorldAttachmentShuffle(") < writer.index("editCount += WriteTopGearDelay(") \
    < writer.index("editCount += PropagateEditsIntoInheritingClones(")
ui = read("Controls/AggregateVisualControl.cs")
assert '(topGear, "Delay Top Gear")' in ui and ui.count(f'"{ID}"') == 2
assert read("ViewModels/MainViewModel.cs").count(f'"{ID}"') == 3
assert f'["{ID}"] = "WorldLootLayout"' in read("ViewModels/ParameterViewModel.cs")
assert 'LogicalName="TrueCustomDifficulty.Data.top-gear-delay-manifest.csv"' in read("TrueCustomDifficulty.csproj")
presets = [p for p in (APP / "Presets").glob("*.json")]
assert len(presets) == 12
for p in presets:
    assert json.dumps(json.loads(p.read_text(encoding="utf-8"))).count(f'"{ID}": {{"kind": "toggle", "boolean": false}}') == 1, p
print("[OK] Delay Top Gear: 23 swaps / 47 edits, uniques and quest triggers excluded, wired, OFF in 12 presets")
