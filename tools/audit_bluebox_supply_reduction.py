#!/usr/bin/env python3
"""Static contract for BLUE BOX SUPPLY REDUCTION (2026-12-21).

Checks the catalog/baseline route, the two embedded manifests against the
audited tier redirect manifests, writer wiring in all three tiers, mod-branch
carry into TCD_BlueBox_* copies, UI family/geometry, factory presets and docs.
"""
import csv
import json
import re
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "src/TrueCustomDifficulty"
DATA = SRC / "Data"
PID = "loot.blueBoxSupplyReduction"


def read(path):
    return Path(path).read_text(encoding="utf-8")


# Catalog + baseline route.
catalog = json.loads(read(DATA / "parameters.json"))
param = {p["id"]: p for p in catalog["parameters"]}[PID]
assert param["tab"] == "stashes" and param["group"] == "Stash Content"
assert param["control"] == "slider" and param["vanilla"] == {"All": 0}
assert param["slider"] == {"min": 0, "max": 1, "step": 0.05, "stepMode": "absolute"}
baseline = json.loads(read(DATA / "cfg-writer-baseline.json"))
assert baseline["special"]["cheapStashProduction"]["blueBoxReductionParameterId"] == PID
assert baseline["supportedParameterCount"] == len(catalog["parameters"])

# Manifests vs audited tier redirect manifests.
physical = {r["actor_sid"]: r["container_sid"] for r in csv.DictReader(open(DATA / "physical-stashes.csv"))}
actors = {r["actor_sid"]: r["tier"] for r in csv.DictReader(open(DATA / "bluebox-actor-manifest.csv"))}
assert len(actors) == 49 and Counter(actors.values()) == {"expensive": 36, "medium": 10, "cheap": 3}
assert all(physical.get(a) == "BlueBox" for a in actors)
redirect_actors, wrappers, mixed = {}, {}, Counter()
customs = {}
for f in sorted(DATA.glob("*-stash-production-redirect-manifest.csv")):
    tier = f.name.split("-")[0]
    for r in csv.DictReader(open(f)):
        customs.setdefault(tier, set()).add(r["target_value"])
        actor = r["physical_container_sid"]
        if physical.get(actor) == "BlueBox":
            redirect_actors[actor] = tier
            if r["redirect_kind"] == "LOCATION_WRAPPER_SUBGENERATOR":
                wrappers[r["prototype"]] = actor
        mixed[(r["prototype"], physical.get(actor) == "BlueBox")] += 1
assert redirect_actors == actors, "BlueBox actor manifest differs from redirect manifests"
shared = {p for (p, blue) in mixed if blue and (p, False) in mixed}
assert not shared, f"generator shared between BlueBox and other containers: {sorted(shared)[:3]}"
fixed = list(csv.DictReader(open(DATA / "bluebox-fixed-item-manifest.csv")))
assert len(fixed) == 16
for r in fixed:
    assert wrappers.get(r["generator_sid"]) == r["actor_sid"], r
    assert bool(r["chance"]) != bool(r["weight"]), r
    assert re.fullmatch(r"ItemGenerator/\[\d+\]/PossibleItems/\[\d+\]", r["entry_node_path"]), r
for tier, targets in customs.items():
    assert all(t.startswith("TCD_") and not t.startswith("TCD_BlueBox_") for t in targets), tier

# Writer wiring.
main = read(SRC / "Services/CfgPatchWriterService.cs")
blue = read(SRC / "Services/CfgPatchWriterService.BlueBox.cs")
mods = read(SRC / "Services/CfgPatchWriterService.ModItems.cs")
assert main.count("var blueBox = BlueBoxReductionActive(allById);") == 3
assert main.count("if (!tierChanged && !blueBox)") == 3
assert main.count("edits += WriteBlueBoxTierClones(allById, document, customSids,") == 3
assert main.count("var target = TierRedirectTarget(redirect.TargetValue, redirect.PhysicalContainerSid,") == 3
assert main.count(".WithValues(s_stashPresence).WithValues(BlueBoxTemplateValues(allById));") == 3
assert "editCount += WriteBlueBoxFixedItems(allById, hasDlc1, documents);" in main
assert "supported.Add(BlueBoxSupplyReductionId);" in main
for text in ('[StashSupplyReductionId] = 1.0 - combined',
             'GenericSupplyRemaining(all, StashSupplyReductionId) * blue',
             'owned.UnionWith(LoadStashAuthoredWeaponRemovals()',
             'owned.UnionWith(LoadWorldWeaponSlots()',
             'owned.UnionWith(LoadWorldAttachmentGeneratorSlots()',
             'document.AddAssignment(row.GeneratorSid, emptyPath, "ItemPrototypeSID", "Empty");',
             'var emptyWeight = total * (1.0 - remaining) / remaining;',
             'IsApprovedStashTierRedirect(row.File, row.GeneratorSid, row.ActorSid)',
             'return tierChanged ? targetValue : null;'):
    assert text in blue, text
assert "list.AddRange(list.ToArray().Select(c => (BlueBoxCloneSid(c.Item1), c.Item2)));" in mods
# Attachment Shuffle clones read the ORIGINAL base generator (refurl/refkey):
# every TCD BPatch on those 53 location generators must be copied into them.
assert "editCount += PropagateEditsIntoInheritingClones(documents);" in main
assert main.index("editCount += WriteAuditedModItemRemovals(vm, modsFolder, documents);") < \
       main.index("editCount += PropagateEditsIntoInheritingClones(documents);")
assert "public int CopyEditsInto(PatchNode target, string where)" in main
assert "copied += source.CopyEditsInto(clone, sid);" in blue
att = list(csv.DictReader(open(DATA / "world-attachment-generator-manifest.csv")))
att_gens = {r["generator_sid"] for r in att}
tier_on_att = sum(1 for f in DATA.glob("*-stash-production-redirect-manifest.csv")
                  for r in csv.DictReader(open(f)) if r["prototype"] in att_gens)
assert len(att_gens) == 52 and tier_on_att == 21, (len(att_gens), tier_on_att)
csproj = read(SRC / "TrueCustomDifficulty.csproj")
for name in ("bluebox-actor-manifest.csv", "bluebox-fixed-item-manifest.csv"):
    assert f'LogicalName="TrueCustomDifficulty.Data.{name}"' in csproj, name

# UI.
pvm = read(SRC / "ViewModels/ParameterViewModel.cs")
mvm = read(SRC / "ViewModels/MainViewModel.cs")
ui = read(SRC / "Controls/AggregateVisualControl.cs")
assert f'["{PID}"] = "StashContentMix",' in pvm
assert f'"loot.genericStashReduction",\n            "{PID}",' in mvm
assert f'"{PID}",\n            "BLUE BOX REDUCTION", 1, blueRow,' in ui
assert "private const double BlueBoxRowPitch = 64.0;" in ui
assert "=> width >= 700.0 ? 571.0 + BlueBoxRowPitch : 699.0 + BlueBoxRowPitch;" in ui

# Factory presets: role values from the 2026-12-21 policy, stacked on 15-25%
# Stash Supply Reduction; scarcity roles cut more than explorer roles.
policy = json.loads(read(ROOT / "tools/factory_preset_bluebox_shuffle_2026_12_21.json"))
presets = sorted((SRC / "Presets").glob("*.json"))
assert len(presets) == 12 and {p.stem for p in presets} == set(policy["roles"])
kept = {}
for preset in presets:
    values = json.loads(read(preset))["values"]
    value = values[PID]
    want = policy["roles"][preset.stem]["changes"][PID]
    assert value == {"kind": "slider", "number": want}, preset.name
    assert abs(want * 20 - round(want * 20)) < 1e-9 and 0.05 <= want <= 0.5, preset.name
    kept[preset.stem] = (1 - values["loot.genericStashReduction"]["number"]) * (1 - want)
assert max(kept, key=kept.get) == "Wanderer" and min(kept, key=kept.get) == "Hardcore+"
assert kept["Hardcore+"] < kept["Outcast"] < kept["Hardcore"] < kept["Immersive"]

# Docs.
for doc in ("docs/UI-DESIGN-LOCK.md", "docs/VISUAL-CONTROL-SYSTEM.md"):
    assert read(ROOT / doc).startswith("## CURRENT 2026-12-21 — STASH LOOT MIX: BLUE BOX REDUCTION"), doc
assert "BLUE BOX SUPPLY REDUCTION" in read(ROOT / "docs/STASH-CONTENT-GEAR-IMPLEMENTATION.md")

print("PASS: BLUE BOX SUPPLY REDUCTION — 49 actors (3/10/36), 16 fixed leaves, no shared generator,"
      " 3 tier writers, mod carry, UI row 2, 12 role presets, docs")
print("LIMIT: static contract; .NET build, Wine and in-game validation pending")
