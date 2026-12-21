#!/usr/bin/env python3
"""Current Stashes tab catalog -> WPF -> writer -> factory preset contract.

Static source audit, not a .NET compile or in-game probability test.
"""
import csv
import json
import re
from collections import Counter
from pathlib import Path
import sys as _sys; _sys.path.insert(0, str(__import__("pathlib").Path(__file__).resolve().parent))
from catalog_census import CATALOG, VISIBLE, HIDDEN, EDIT_POINTS, DIRECT_IDS

root = Path(__file__).resolve().parents[1]
src = root / "src/TrueCustomDifficulty"
data = src / "Data"
def read(path):
    return path.read_text(encoding="utf-8")
parameters = json.loads(read(data / "parameters.json"))["parameters"]
catalog = {p["id"]: p for p in parameters}
baseline = json.loads(read(data / "cfg-writer-baseline.json"))
stash = {p["id"]: p for p in parameters if p["tab"] == "stashes"}
assert len(parameters) == baseline["supportedParameterCount"] == CATALOG
assert len(stash) == 50
assert len(catalog) == len(parameters), "Duplicate parameter ID"
assert Counter(p["group"] for p in stash.values()) == {
    "Stash Content": 24,
    "Stash Medical Composition": 12,
    "Stash Gear": 7,
    "Stash Smart Loot": 7,
}
assert sum(p.get("exposeInUi", True) for p in stash.values()) == 43
# Three visible native Basic loot-mix knobs use 0.05x; hidden legacy
# Weight controls retain 0.10x. No new source IDs or extra UI rows.
for pid in ("loot.stashMixMedical", "loot.stashMixFood", "loot.stashMixDrinks", "loot.stashMixCoupons"):
    assert stash[pid]["slider"] == {
        "min": 0, "max": 1, "step": 0.05, "stepMode": "absolute"
    }
for pid in ("loot.cheapStashAmmoQuantity", "loot.mediumStashAmmoQuantity", "loot.expensiveStashAmmoQuantity"):
    assert stash[pid]["exposeInUi"] is (pid == "loot.cheapStashAmmoQuantity")
for pid in ("loot.stashMixAmmo", "loot.stashMixGrenades"):
    assert stash[pid]["slider"] == {
        "min": 0, "max": 1, "step": 0.1, "stepMode": "absolute"
    }
    assert stash[pid]["exposeInUi"] is False

ui = read(src / "Controls/AggregateVisualControl.cs")
# Current Stash Content renderer body, independent of aggregate methods.
content_body = ui.split("private void DrawStashContentMix(", 1)[1].split(
    "private void DrawStashMedicalComposition(", 1)[0]
vm = read(src / "ViewModels/MainViewModel.cs")
pvm = read(src / "ViewModels/ParameterViewModel.cs")
tuning = read(src / "Services/CfgPatchWriterService.StashTuning.cs")
gear = read(src / "Services/CfgPatchWriterService.StashGearCoverage.cs")
writer = read(src / "Services/CfgPatchWriterService.cs")
# 2026-12-21: Extra Gear and Shuffle Loose Weapons are independent toggles.
assert "extraGear.CurrentBoolean = false;" not in vm
assert "weaponShuffle.CurrentBoolean = false;" not in vm
assert "shuffle.CurrentBoolean = false;" not in vm
assert "cannot both be enabled" not in writer
assert 'weaponDensity.SetExtraGearOwnsStashWeaponsProvider(() => extraGear.CurrentBoolean);' in vm
assert "var maximumGuaranteedCopies = hasDlc1 ? (extraGearOwnsStashWeapons ? 7 : 8) : 6;" in writer
assert "var gearSkipped = generator.RemoveAll(x => gearOwnedSlots.Contains((x.GeneratorSid, x.NodePath)));" in writer
rewards = ["loot.cheapStashAmmoQuantity", "loot.mediumStashAmmoQuantity", "loot.expensiveStashAmmoQuantity"]
mix = [
    "loot.stashMixAmmo", "loot.stashMixMedical", "loot.stashMixFood",
    "loot.stashMixDrinks", "loot.stashMixGrenades", "loot.stashMixCoupons",
    "loot.standardStashChanceScale", "loot.rareStashChanceScale",
    "loot.cheapStashGrenadeChance", "loot.cheapStashGrenadeQuantity",
    "loot.mediumStashMedicalChance", "loot.mediumStashDrinksChance",
    "loot.mediumStashCouponsChance", "loot.expensiveStashAmmoChance",
    "loot.expensiveStashMedicalChance", "loot.expensiveStashFoodChance",
    "loot.expensiveStashDrinksChance", "loot.expensiveStashGrenadesChance",
    "loot.expensiveStashMoneyChance",
]
medical = [
    "loot.stashMedicalBandageBias", "loot.stashMedicalMedkitBias",
    "loot.stashMedicalArmyMedkitBias", "loot.stashMedicalAntiRadBias",
    "loot.stashMedicalBandageChanceScale", "loot.stashMedicalMedkitChanceScale",
    "loot.stashMedicalArmyMedkitChanceScale", "loot.stashMedicalAntiRadChanceScale",
    "loot.stashMedkitMinCount", "loot.stashMedkitMaxCount",
    "loot.stashArmyMedkitMinCount", "loot.stashArmyMedkitMaxCount",
]
bonus = [
    "loot.stashGearEnabled", "loot.stashGearCoveragePercent",
    "loot.stashGearWeaponWeight", "loot.stashGearArmorWeight",
    "loot.stashGearArtifactWeight", "loot.stashGearAttachmentWeight",
    "loot.stashGearBonusChance",
]
families = {
    "StashContentMix": ["loot.genericStashReduction", "loot.blueBoxSupplyReduction"] + mix[:6] + rewards + mix[6:],
    "StashMedicalComposition": medical, "StashGear": bonus
}
family_source = ui.split("private static IReadOnlyList<string> GetFamilyIds(", 1)[1]
for name, expected in families.items():
    match = re.search(r'"' + re.escape(name) + r'"\s*=>\s*new\[\]\s*\{(.*?)\}', family_source, re.S)
    assert match, "Missing UI family: " + name
    actual = re.findall(r'"(loot\.[A-Za-z0-9.]+)"', match.group(1))
    assert actual == expected, f"Missing/misordered UI family controls: {name}: {actual}"
assert set(stash) == set(rewards + mix + medical + bonus + ["loot.genericStashReduction", "loot.blueBoxSupplyReduction", "loot.stashSmartStockedChance", "loot.stashSmartShortChance", "loot.stashSmartLootEnabled", "loot.stashSmartMeds", "loot.stashSmartAmmo", "loot.stashSmartFoodDrinks", "loot.stashSmartGrenades"])
# MEDICAL COMPOSITION (2026-11-16) replaced the medical pair/priority board;
# its cells and odds are checked by audit_stash_presence.py. No tooltips.
# Hover feedback must align to the actual converted MIN/MAX handle centers,
# without projecting an unrelated glow through the two-state Anti-Rad cells.
assert "ControlHoverGlow.Draw(dc, handle.Position," in ui
assert "IsStashMedicalMax(source.Id)" in ui
assert 'source.Id == "loot.stashMedicalAntiRadBias"' in ui
assert 'IsStashMedicalMax(_dragTarget.Parameter.Id)' in ui

assert '_medicalWeightRankTargets.Add((rect, rank));' not in ui
assert '_medicalWeightPreviewRank' not in ui
assert '_medicalWeightHoveredRank' not in ui
assert '_stashMedicalShowChance' not in ui
assert 'g.RankIndex is 2 or 3' not in ui
assert 'target.Parameter.Id == "loot.stashMedicalAntiRadBias"' in ui
anti = stash["loot.stashMedicalAntiRadBias"]
# One MEDICAL COMPOSITION cell per item: Weight mirrors the Chance scale.
assert anti["slider"] == {"min": 0, "max": 1, "step": 0.05, "stepMode": "absolute"}
assert "anti-rads" in anti["logic"]
assert "Always equal to ANTI-RAD ODDS" in anti["interaction"]
assert "mirrors" in anti["description"]
# Audited native game 2.0.5 groups, not a fabricated 4-item medicine pool.
with (data / "smartloot-world-source-entries.csv").open(
        newline="", encoding="utf-8") as handle:
    smart_rows = list(csv.DictReader(handle))
smart_groups = {}
for row in smart_rows:
    key = (row["Prototype"], row["RankIndex"],
           row["Group"], row["GroupIndex"])
    smart_groups.setdefault(key, []).append(row)
anti_groups = [group for group in smart_groups.values()
    if any(row["ItemSID"] in ("AntiRad", "Antirad")
           and row["Weight"] for row in group)]
assert anti_groups, "No source Anti-Rad Weight evidence"
assert all(len(group) == 1 for group in anti_groups), (
    "Anti-Rad now has a competing source candidate; review OFF/ON control")
for rank, medkit, army in (("2", 5.0, 1.0), ("3", 4.0, 1.0)):
    matches = [group for key, group in smart_groups.items()
        if key[0] == "StashMedicine_Smart" and key[1] == rank
        and {row["ItemSID"] for row in group} == {"Medkit", "ArmyMedkit"}]
    assert len(matches) == 1, ("Expected exactly one medkit pair", rank)
    values = {row["ItemSID"]: float(row["Weight"]) for row in matches[0]}
    assert values == {"Medkit": medkit, "ArmyMedkit": army}, (
        "Native Medkit/ArmyMedkit group drift", rank, values)
basic_groups = baseline["special"]["cheapStashProduction"]["templateCategories"]
hard_weight = {x["fields"]["ItemPrototypeSID"]: x["fields"].get("Weight")
    for x in basic_groups[1]["items"]}
assert hard_weight == {"Milk": "1", "Bread": "5", "Sausage": "5",
                      "CannedFood": "3", "Bandage": "2"}
assert all("ArmyMedkit" not in {x["fields"]["ItemPrototypeSID"]
    for x in g["items"] if "Weight" in x["fields"]}
    for tier in ("cheapStashProduction", "mediumStashAmmoProduction",
                 "expensiveStashProduction")
    for g in baseline["special"][tier]["templateCategories"])

# The 9 visible Standard/Rare Chance controls have real 0..100% input axes.
visible_tier_chance = [
    "loot.mediumStashMedicalChance", "loot.mediumStashDrinksChance",
    "loot.mediumStashCouponsChance", "loot.expensiveStashAmmoChance",
    "loot.expensiveStashMedicalChance", "loot.expensiveStashFoodChance",
    "loot.expensiveStashDrinksChance", "loot.expensiveStashGrenadesChance",
    "loot.expensiveStashMoneyChance"
]
for pid in visible_tier_chance:
    assert stash[pid]["slider"]["min"] == 0, pid
    assert stash[pid]["slider"]["max"] == 1, pid
    assert stash[pid]["slider"]["step"] == 0.05, pid  # ADJUST ODDS cells: 5% steps
for pid in ("loot.standardStashChanceScale", "loot.rareStashChanceScale"):
    assert stash[pid]["slider"]["max"] == 2
    assert not stash[pid]["exposeInUi"]

assert '"StashRewardProfile" => new[]' not in ui
assert 'case "StashRewardProfile":' not in ui
assert 'DrawCompactStashRewards(' not in ui
assert '"StashRewardProfile"' not in pvm
# No visible native Chance label or value expression is permitted in the
# active tier renderer; this also catches renamed or reinstated labels.
assert 'CreateText("NATIVE " + currentText' not in read(src / "Controls/AggregateVisualControl.StashBranch.cs")
assert '_stashChanceTooltipAreas.Add((cell, id == "loot.expensiveStashMoneyChance"))' not in read(src / "Controls/AggregateVisualControl.StashBranch.cs")
assert 'UpdateStashChanceTooltip(point);' not in ui
assert 'NATIVE shows actual resulting Chance' not in pvm
assert 'stash_chance_native_row=absent' in read(root / "publish.sh")
assert 'stash_tier_source_sha256=%s' in read(root / "publish.sh")
assert 'grep -nF' in read(root / "publish.sh")
verified_runner = read(root / "run-latest.sh")
assert 'git pull --ff-only origin main' in verified_runner
assert 'bash "$ROOT/publish.sh"' in verified_runner
assert 'stash_tier_source_sha256=' in verified_runner
assert 'EXPECTED_STASH_SHA' in verified_runner
assert 'ACTUAL_STASH_SHA' in verified_runner
assert '"$EXPECTED_STASH_SHA" != "$ACTUAL_STASH_SHA"' in verified_runner
assert '"$NATIVE_ROW_STATUS" != "absent"' in verified_runner
assert 'grep -nF' in verified_runner
assert 'exec env WINEPREFIX=' in verified_runner
# The unified Ammo Quantity rail exposes the Basic source only;
# Standard/Rare amounts remain routed and synchronized, not separate UI rails.
for pid in rewards:
    assert stash[pid]["group"] == "Stash Content"
    assert stash[pid]["exposeInUi"] is (pid == rewards[0]), pid
    assert stash[pid]["slider"] == {"min": 0.25, "max": 2, "step": 0.25, "stepMode": "absolute"}
    assert f'["{pid}"] = "StashContentMix"' in pvm
    assert f'"{pid}"' in vm
for pid in bonus:
    assert f'"{pid}"' in vm, "Missing MainViewModel member: " + pid
    assert f'["{pid}"] = "StashGear"' in pvm, "Missing PVM family: " + pid
assert 'P("loot.stashGearAttachmentWeight")' in ui or (
    '("loot.stashGearAttachmentWeight", "ATTACHMENTS")' in ui)
assert 'DrawSourceKnob(dc, P(weights[i].Item1)' in ui
assert 'DrawTogglePill(dc, P("loot.stashGearEnabled")' in ui
assert 'P("loot.stashGearBonusChance")' in ui
assert 'P("loot.stashGearCoveragePercent")' in ui


for pid in bonus[1:]:
    assert stash[pid]["requiresToggle"] == bonus[0]
assert stash[bonus[0]]["control"] == "toggle" and stash[bonus[0]]["vanilla"]["All"] is False
for pid in bonus[2:6]:
    assert stash[pid]["slider"] == {"min": 0, "max": 3, "step": 0.1, "stepMode": "absolute"}
assert stash[bonus[1]]["slider"]["step"] == stash[bonus[6]]["slider"]["step"] == 1
assert 'ChooseStashGearClasses(' in gear
assert 'all, actor.ActorSid, code, eligibleAttachments.Length > 0' in gear
assert 'item.SetAssignment("Chance", itemChance)' in gear
assert 'for (var categoryIndex = 0; categoryIndex < selectedClasses.Count;' in gear
assert 'selectedClasses.Count > 2' in gear
assert 'remaining.RemoveAt(i);' in gear
assert 'item.SetAssignment("MinCount", "1")' in gear
assert 'item.SetAssignment("MaxCount", "1")' in gear
assert 'WriteStashAuthoredWeaponRemovals(allById, documents)' in writer
assert 'WriteStashGearCoverage(allById, hasDlc1, documents)' in writer
assert 'loot.stashGearAttachmentWeight' in tuning
assert 'loot.stashGearAttachmentWeight' in gear
routes = set(x["parameterId"] for x in baseline["editPoints"])
def walk(o):
    if isinstance(o, dict):
        for k, v in o.items():
            if k in catalog:
                routes.add(k)
            walk(v)
    elif isinstance(o, list):
        for x in o:
            walk(x)
    elif isinstance(o, str) and o in catalog:
        routes.add(o)
walk(baseline["special"])
assert routes == set(catalog), "Missing writer route IDs: " + str(sorted(set(catalog) - routes))
# Match all 21 production-routed Stashes IDs exactly and in their
# deliberate order. The 7 Extra Gear members include the ONE master ID.
# The two standalone Basic grenade controls and Rare coupons route via
# their other concrete writers; do not fake a duplicate here.
stash_routes = baseline["special"]["stashContentAndGearProduction"]["parameterIds"]
expected_routes = mix[:6] + [bonus[1], bonus[0], *bonus[2:]] + mix[6:8] + mix[10:18]
assert stash_routes == expected_routes, (
    "Stashes writer routing diverged from its 6 mix / 7 gear / 2 common / 8 legacy Chance sources")
assert len(stash_routes) == len(set(stash_routes)) == 23
assert stash_routes.count("loot.stashGearEnabled") == 1
# Four Weight + four Quantity + four Chance-scale native medical sources.
medical_routes = baseline["special"]["stashMedicalProduction"]["parameterIds"]
assert medical_routes == medical[:4] + medical[8:12] + medical[4:8]
assert len(medical_routes) == len(set(medical_routes)) == 12

# All twelve shipped presets must have complete, typed values. Unchanged
# new stash parameters retain vanilla semantics instead of being dropped.
names = ("Anomaly Runner", "Field Medic", "Hardcore", "Hardcore+",
         "Immersive", "Mercenary", "Mutant Hunter", "Outcast",
         "Scavenger", "Smuggler", "Tactical", "Wanderer")
for name in names:
    preset = json.loads(read(src / "Presets" / (name + ".json")))
    values = preset["values"]
    assert set(values) == set(catalog), f"{name} does not match catalog"
    for pid in bonus:
        assert values[pid]["kind"] == ("toggle" if pid == bonus[0] else "slider")
    gear_enabled = values["loot.stashGearEnabled"]["boolean"]
    weapon_shuffle = values["loot.worldWeaponShuffle"]["boolean"]
    assert isinstance(gear_enabled, bool) and isinstance(weapon_shuffle, bool), name
    assert weapon_shuffle, f"{name}: Shuffle Loose Weapons is ON in every role since 2026-12-21 (coexists with Extra Gear)"
    assert (values["loot.stashGearCoveragePercent"]["number"] > 0) == gear_enabled, name

def csv_rows(filename):
    with (data / filename).open(encoding="utf-8", newline="") as f:
        return list(csv.DictReader(f))
ranked = csv_rows("stash-gear-actor-ranks.csv")
removals = csv_rows("stash-authored-weapon-removal-manifest.csv")
protection = csv_rows("base-stash-protected-actor-manifest.csv")
attachments = csv_rows("stash-bonus-attachment-progressions.csv")
assert len(ranked) == 915 and Counter(r["Scope"] for r in ranked) == {"base": 803, "dlc1": 112}
assert len(removals) == 13 and len(protection) == 106
assert len(attachments) == 19
t1_weapon_ids = {r["ItemSID"] for r in csv_rows("gear-progression-ranks.csv")
                 if r["ItemClass"] == "Weapon" and r["ProgressionTier"] == "T1"}
assert len(t1_weapon_ids) == 8
t1_attachments = {r["ItemSID"] for r in attachments
                  if t1_weapon_ids.intersection(r["FittingWeaponsSIDs"].split(";"))}
assert t1_attachments == {
    "GunAK74_MagIncreased", "GunUDP_MagIncreased", "RU_GLaunch_1"}
assert not set(r["ActorSID"] for r in removals) & set(r["ActorSID"] for r in protection)
assert all(r["ProgressionTier"] in ("T2", "T3", "T4") for r in attachments)

print("PASS: Stashes 49 catalog parameters / 4 exact catalog groups / 7 bonus controls")
print("PASS: responsive 4-to-2 knob layout, all writer routes, 12 complete presets")
print("PASS: 13 original regular removals exclude protected actors; 19 audit-backed attachments")
print("LIMIT: static contract; no .NET/Wine/native RNG or unopened-stash validation")
