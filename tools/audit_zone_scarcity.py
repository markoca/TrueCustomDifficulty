#!/usr/bin/env python3
"""ZONE SCARCITY CURVE: policy, manifest, greying, catalog and preset wiring."""
import csv
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
APP = ROOT / "src/TrueCustomDifficulty"
ID = "loot.zoneScarcityCurve"


def read(path):
    return (APP / path).read_text(encoding="utf-8")


policy = read("Services/ZoneScarcityPolicy.cs")
catalog = {p["id"]: p for p in json.loads(read("Data/parameters.json"))["parameters"]}
owned = set(re.findall(r'"((?:loot|economy)\.\w+)"', policy)) - {ID}
owned = {i for i in owned if not i.startswith("loot.zoneScarcity")}
assert len(owned) == 50 and owned <= set(catalog), owned - set(catalog)

# Every control on the fully greyed boards must be owned; the mixed boards
# keep exactly these live.
vm = read("ViewModels/ParameterViewModel.cs")
family = dict(re.findall(r'\["([\w.]+)"\] = "(\w+)",', vm))
boards = {"StashContentMix", "StashMedicalComposition", "StashSmartLoot", "CouponFlow", "NpcLootLoadout"}
live = {i for i, f in family.items() if f in boards and i in catalog} - owned
assert live == {"economy.startingMoney", "loot.droppedWeaponCondition"}, live

curves = [[float(x) for x in re.findall(r"\d\.\d+", row)]
          for row in re.findall(r"new\(new\[\] \{(.*?)\}\)[,\n]", policy, re.S)]
assert len(curves) == 3 and all(len(c) == 16 for c in curves), curves
assert set(curves[0]) == {1.0}
for hard, brutal in zip(curves[1], curves[2]):
    assert 0 < brutal < hard <= 1
for level in curves[1:]:
    for start in range(0, 16, 4):
        rank = level[start:start + 4]
        assert rank == sorted(rank, reverse=True) and len(set(rank)) == 4, rank

rows = list(csv.DictReader((APP / "Data/zone-scarcity-story-manifest.csv").open(encoding="utf-8")))
assert sum(r["kind"] == "money" for r in rows) == 292 and sum(r["kind"] == "bluebox" for r in rows) == 12
boxes = {r["actor_sid"] for r in csv.DictReader((APP / "Data/bluebox-fixed-item-manifest.csv").open(encoding="utf-8"))}
assert boxes == {r["id"] for r in rows if r["kind"] == "bluebox"}
for r in rows:
    act = re.match(r"E(\d\d)_", r["id"])
    if r["kind"] == "money" and act:
        n = int(act.group(1))
        assert int(r["rank"]) == (0 if n <= 2 else 1 if n <= 6 else 2 if n <= 8 else 3), r

row = catalog[ID]
assert row["vanilla"] == {"All": 0} and (row["slider"]["min"], row["slider"]["max"], row["slider"]["step"]) == (0, 3, 1)
cells = [i for i in catalog if i.startswith("loot.zoneScarcity.")]
assert len(cells) == 16 and all(catalog[i]["vanilla"] == {"All": 1} for i in cells)
writer = read("Services/CfgPatchWriterService.cs")
assert writer.index("TakeOverZoneScarcity(vm") < writer.index("editCount += WriteZoneScarcity(")
assert "&& !IsZoneScarcityLocked;" in vm and "SetZoneScarcityProvider(() =>" in read("ViewModels/MainViewModel.cs")
ui = read("Controls/AggregateVisualControl.cs")
for hook in ("DrawZoneScarcityLocks(dc", "ZoneScarcityMouseDown(", "IsZoneScarcityKeyLocked()", "IsZoneScarcityLockedAt("):
    assert hook in ui, hook
for p in (APP / "Presets").glob("*.json"):
    assert f'"{ID}": {{"kind": "slider", "number": 0}}' in json.dumps(json.loads(p.read_text(encoding="utf-8"))), p
print("[OK] Zone Scarcity Curve: 50 greyed controls, 3 levels + 16 custom cells, 292 coupon rewards, 12 blue boxes, Vanilla in 12 presets")
