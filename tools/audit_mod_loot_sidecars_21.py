#!/usr/bin/env python3
"""Source-locked mod generator Chance reduction and preset/UI regression."""
from pathlib import Path
import json
import re
import sys as _sys; _sys.path.insert(0, str(__import__("pathlib").Path(__file__).resolve().parent))
from catalog_census import CATALOG, VISIBLE, HIDDEN, EDIT_POINTS, DIRECT_IDS

ROOT = Path(__file__).resolve().parents[1]
def read(p): return (ROOT / p).read_text(encoding="utf-8")
def required(source, needle, msg):
    assert needle in source, msg + ": " + needle

catalog = json.loads(read("src/TrueCustomDifficulty/Data/parameters.json"))
assert len(catalog["parameters"]) == CATALOG, "Mod-only sidecars must not become native source IDs"
native_ids = {p["id"] for p in catalog["parameters"]}
assert not any("ModItemsRemoval" in x or "ModItemsBlocked" in x for x in native_ids)
writer = read("src/TrueCustomDifficulty/Services/CfgPatchWriterService.ModItems.cs")
main = read("src/TrueCustomDifficulty/ViewModels/MainViewModel.cs")
preset = read("src/TrueCustomDifficulty/Models/PresetFile.cs")
preset_svc = read("src/TrueCustomDifficulty/Services/PresetService.cs")
service = read("src/TrueCustomDifficulty/Services/CfgPatchWriterService.cs")
build = read("src/TrueCustomDifficulty/Services/ModBuildService.cs")
xaml = read("src/TrueCustomDifficulty/MainWindow.xaml")
world_ui = read("src/TrueCustomDifficulty/Controls/WorldLootRemovalRadar.cs")
npc_ui = read("src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs")
vm = read("src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs")
for prop, field in [
    ("WorldModItemsRemoval", "worldModItemsRemoval"),
    ("CorpseModItemsRemoval", "corpseModItemsRemoval"),
]:
    required(main, "public double " + prop, "numeric sidecar")
    required(main, prop + " = 0.0;", "both reset routes")
    required(main, prop + " = preset." + prop, "preset loads numeric first")
    required(main, prop + " = " + prop + ",", "preset saves percentage")
    required(main, "double.IsFinite(value)", "finite editor value guard")
    required(preset, 'JsonPropertyName("' + field + '")', "new preset fraction")
    required(preset_svc, "must be between 0% and 100%", "saved range validation")
    required(xaml, "DataContext." + prop + ", Mode=TwoWay", "live slider binding")
    required(writer, "vm." + prop, "writer sidecar")
    required(world_ui if prop.startswith("World") else npc_ui,
             "ModItemsRemoval = 0.0;", "native right-click/R reset")
for legacy in ("worldModItemsBlocked", "corpseModItemsBlocked"):
    required(preset, 'JsonPropertyName("' + legacy + '")', "legacy flag load")
    required(main, "== true ? 1.0 : 0.0", "legacy true => full removal")
required(service, "WriteAuditedModItemRemovals(vm, modsFolder, documents)", "writer hook")
required(build, "_cfgWriter.Write(vm, catalog, writerInstall, stagingRoot, modsFolder)", "build path")
required(writer, '"Chance", effectiveChance.ToString("0.######", CultureInfo.InvariantCulture)',
         "native Chance change")
required(writer, 'sourceChance * (1.0 - removal)', "exact fractional multiplier")
required(writer, 'if (removal >= 1.0)', "full removal uses branch delete")
required(writer, 'AddRemovalNode(root, new[] { "ItemGenerator" }, branch)',
         "100% isolated branch removal")
required(writer, 'new[] { "ItemGenerator", branch, "PossibleItems", "[0]" }',
         "intermediate isolated leaf Chance edit")
required(writer, 'var slidersActive = worldRemoval > 0.0 || corpseRemoval > 0.0;', "zero emit nothing")
required(writer, 'if (!slidersActive && clones.Length == 0)', "zero emit nothing without TCD stash clones")
# 2026-12-22: mods are recognized by PAK name only; no version/hash gate.
assert "SHA256" not in writer and "not the audited version" not in writer, "mod version check returned"
assert not re.search(r'"[0-9a-f]{64}"', writer), "pinned mod PAK hash returned"
# 2026-12-28: PIR is no longer excluded; WritePirIntegration puts it under
# MOD ITEMS WORLD / CORPSE (docs/PIR-WORLD-AUDIT-2026-12-28.md).
required(writer, "handled by WritePirIntegration", "PIR handed to its own writer")
required(writer, "no supported mod PAK set was found", "fail closed without mod")
assert not re.search(r'AddRemovalNode\([^;\n]*Pool', writer), "never globally remove shared rank pools"
# Native integrated editors replaced the retired XAML overlay and its
# MainWindow handlers. Assert actual source controls, not obsolete names.
required(world_ui, "protected override void OnMouseRightButtonDown",
         "world native right-click reset")
required(npc_ui, "protected override void OnMouseRightButtonDown",
         "corpse native right-click reset")
required(world_ui, "protected override void OnKeyDown", "world native keyboard")
required(npc_ui, "protected override void OnKeyDown", "corpse native keyboard")
required(world_ui, "if (e.Key == Key.R && IsEnabled && ModItemsEditorAvailable)",
         "world R reset")
required(npc_ui, "if (e.Key == Key.R)", "corpse R reset")
required(world_ui, "step * 0.01", "world 1% keyboard increment")
required(npc_ui, "modStep * 0.01", "corpse 1% keyboard increment")
required(world_ui, "Math.Round(modRatio, 2", "world 1% pointer snapping")
required(npc_ui, "Math.Round(ratio, 2", "corpse 1% pointer snapping")
required(world_ui, "private const int ModLane = 5;", "sixth world lane")
required(world_ui, 'DrawCenteredText(dc, "MOD ITEMS"', "world native caption")
required(npc_ui, 'DrawNpcCompactDial(dc, card, "MOD LOOT SCARCITY"', "corpse native dial caption")
required(npc_ui, 'DrawNpcModItemsCard(dc, layout.Mod,', "corpse native mod knob card")
required(npc_ui, 'DrawHorizontalTrackCard(dc, ammo, "AMMO PACK SIZE", ammoCard,', "bonus ammo native track card")
required(npc_ui, 'DrawNpcCompactMultiplierKnob(dc, medical,', "independent medical compact knob")
required(npc_ui, 'DrawNpcCompactMultiplierKnob(dc, scarcity,', "source-backed percent knob")
required(npc_ui, 'DrawNpcCompactDial(dc, card, "MOD LOOT SCARCITY"', "optional mod percent knob")
required(npc_ui, '_npcModKnobHit.Contains(point)', "mod knob click/drag hit geometry")
required(npc_ui, '_npcModKnobHit.Contains(pointer)', "mod knob mouse wheel editing")
required(npc_ui, 'CurrentNpcLootLayout(ActualWidth)', "shared contextual layout")
required(npc_ui, 'NpcLootBoardHeight(width)', "measure follows compact NPC strip")
required(world_ui, "BooleanCheckboxChrome.Draw", "world checkbox")
required(npc_ui, "BooleanCheckboxChrome.Draw", "corpse checkbox")
assert xaml.count('Text="MOD ITEMS"') == 0, "obsolete floating XAML strips returned"
for prefix in ("World", "Corpse"):
    for suffix in ("ModItemsEnabled", "ModItemsRemoval"):
        required(xaml, "DataContext." + prefix + suffix + ", Mode=TwoWay",
                 "native two-way enabled/value binding")
required(xaml, "DataContext.IsBuildIdle", "build-phase editor lock binding")
required(world_ui, "ModItemsEditorAvailable", "world disabled during build")
required(npc_ui, "ModItemsEditorAvailable", "corpse disabled during build")
required(world_ui, 'new("loot.worldAmmoCratesRemoved"', "world source anchor")
required(npc_ui, 'P("loot.npcCorpseBonus")', "corpse source anchor")
mod_audit = read("docs/MOD-AUDIT.md")
for mod in ("ZoneWatch", "Backpacks Pack", "Repair System", "AR Goggles Pack",
            "Knives Pack", "PNR Sleeping Bags", "Project Itemization Reborn"):
    required(mod_audit, mod, "audited mod rationale roster")
required(mod_audit, "Percentage-based MOD ITEMS removal", "original source audit")
for source in ("docs/UI-DESIGN-LOCK.md", "docs/VISUAL-CONTROL-SYSTEM.md"):
    required(read(source), "Mod-item reduction controls (2026-11-15)",
             "current native integrated UI contract")
for name, expected in (("BackpackCorpseRoots", 48), ("RepairCorpseRoots", 55)):
    match = re.search(r"private static readonly string\[\] " + name +
                      r" =\s*\{(.*?)\n    \};", writer, re.S)
    assert match, "Missing " + name
    roots = re.findall(r'"(GeneralNPC_[A-Za-z0-9_]+_ItemGenerator)"', match[1])
    assert len(roots) == len(set(roots)) == expected, (name, len(roots))
names = re.findall(r'new\(\s*"([^"]+)",\s*new\[\]', writer)
assert names == ["ZoneWatch", "PointOfNoReturn-BackpacksPack",
                 "PointOfNoReturn-RepairSystem", "PointOfNoReturn-ArGogglesPack",
                 "PointOfNoReturn-KnivesPack"], names
# Audit 008: Knives Pack — 16 world stash roots (4 GamePass + 12 rank-tier
# wrappers) and the exact 55 Repair System GeneralNPC roots, branch KnivesPack.
match = re.search(r"private static readonly string\[\] KnivesWorldRoots =\s*\{(.*?)\n    \};", writer, re.S)
assert match, "Missing KnivesWorldRoots"
knives_world = re.findall(r'"([A-Za-z0-9_]+)"', match[1])
assert len(knives_world) == len(set(knives_world)) == 16, knives_world
assert sum(r.startswith("GamePass_Stash_") for r in knives_world) == 4
assert sorted(r for r in knives_world if r.startswith("Stash_")) == sorted(
    "Stash_%s_%s" % (t, k) for t in ("Cheap", "Medium", "Expensive")
    for k in ("Newbie", "Experienced", "Veteran", "Master"))
required(writer, 'KnivesWorldRoots.Select(root => (root, "KnivesPack")).ToArray()', "knives world branch")
required(writer, 'RepairCorpseRoots.Select(root => (root, "KnivesPack")).ToArray()', "knives corpse branch")
required(writer, '"PointOfNoReturn-KnivesPackStalker2-Windows-NewContent.pak"', "knives NewContent PAK name")
required(writer, '"PointOfNoReturn-KnivesPackStalker2-Windows-OverrideContent.pak"', "knives Override PAK name")
assert "PointOfNoReturn-SleepingBags\"," not in writer, "trader-only Sleeping Bags must not join world/corpse sliders"
for text in ("AR Goggles Pack; \"", "Point of No Return — Knives Pack.\\n"):
    required(vm, text, "rationale lists Knives Pack")
assert vm.count("Point of No Return — Knives Pack.") == 2, "world + corpse rationale"
for source in ("1.0, 0.0", "0.10, 0.10", "0.05, 0.04", "0.05, 0.0", "0.05, 0.05"):
    required(writer, source, "source-verified Chance by mod/domain")
required(writer, "DugaRadar_Officer", "corrected ZoneWatch world root")
assert "Promzona_AhropromResearchInstitute_StashGenerator3_1B259E604F001F533511BD889B771B3C\", \"ZST_SignalmanHold207" not in writer
# Exact arithmetic contract independent of intermediate display rounding.
for original in (1.0, 0.10, 0.05, 0.04):
    for reduction, ratio in ((0, 1.0), (0.25, .75), (0.50, .5), (0.75, .25), (1.0, 0)):
        chance = round(original * (1.0 - reduction), 6)
        assert abs(chance - original * ratio) < 1e-10
# 2026-12-20: installed ZoneWatch name (no browser "(1)") and empty-domain skip.
required(writer, '"ZoneWatchStalker2-Windows-NewContent.pak"', "ZoneWatch installed PAK name")
assert "NewContent(1).pak" not in writer, "browser download suffix must not be an expected PAK name"
assert writer.index("branches.Length == 0") < writer.index("Invalid audited source Chance"), \
    "empty domain must be skipped before source Chance validation"
# 2026-12-20: TCD stash clones are full templates (refkey=[0]); audited mod
# stash branches must be re-created inside every emitted clone.
import json as _json
_special = _json.load(open(ROOT / "src/TrueCustomDifficulty/Data/cfg-writer-baseline.json",
                           encoding="utf-8"))["special"]
_clone_sids = set()
for _key in ("cheapStashProduction", "mediumStashAmmoProduction", "expensiveStashProduction"):
    _cfg = _special[_key]
    assert _cfg["baseTemplateRefKey"] == "[0]", (_key, "clone no longer a fresh template; re-audit carry-over")
    _clone_sids.add(_cfg["customGeneratorSid"])
    _clone_sids.update(w["targetSid"] for w in _cfg["rankWrappers"])
assert len(_clone_sids) == 15, sorted(_clone_sids)
for _sid in _clone_sids:
    assert _sid.startswith("TCD_"), _sid
for text in ('list.Add(("TCD_" + parent, new[] { parent }));',
             'list.Add(("TCD_" + wrapper, new[] { wrapper, parent }));',
             '("Cheap", "GamePass_Stash_ItemGenerator_Cheap")',
             '("Medium", "GamePass_Stash_ItemGenerator_Common_Var1")',
             '("Expensive", "GamePass_Stash_ItemGenerator_Rare")',
             "CarryModBranchesIntoStashClones(mod, clones, cloneDocument, worldRemoval, carried)",
             "if (!slidersActive && clones.Length == 0)",
             "if (worldRemoval >= 1.0)\n            return 0;",
             'new ModStashBranch(\n                root, "KnivesPack", "KnifeLootPool", 0.05, 1, 1)',
             'new ModStashBranch(\n                root, "RepairKits", "RepairKitStashPool", 0.05, 1, 1)'):
    required(writer, text, "stash clone carry-over")
required(writer, 'string Category = "EItemGenerationCategory::SubItemGenerator"', "default branch category")
required(writer, 'bool AllowSameCategoryGeneration = true', "default bAllowSameCategoryGeneration")
# Every mod with a branch on a clone-source root must carry a stash template.
for _name in ("PointOfNoReturn-BackpacksPack", "PointOfNoReturn-RepairSystem",
              "PointOfNoReturn-ArGogglesPack", "PointOfNoReturn-KnivesPack"):
    _start = writer.index('"%s",' % _name)
    _end = writer.find("        new(\n", _start)
    _block = writer[_start:_end if _end > 0 else len(writer)]
    assert "new ModStashBranch(" in _block, _name + " has stash branches but no clone template"
for text in ('root, "Backpacks", "BackpackStashPoolGeneric", 0.10, 1, 1)',
             '"GamePass_Stash_ItemGenerator_Cheap", "ArGoggles",\n                    "ArGogglesNewbiePoolGeneric", 0.05, 1, 1)',
             '"GamePass_Stash_ItemGenerator_Common_Var1", "ArGoggles",\n                    "ArGogglesNewbiePoolGeneric", 0.05, 1, 1)',
             '"GamePass_Stash_ItemGenerator_Common_Var2", "ArGoggles",\n                    "ArGogglesExperiencedPoolGeneric", 0.05, 1, 1)',
             '"GamePass_Stash_ItemGenerator_Rare", "ArGoggles",\n                    "ArGogglesExperiencedPoolGeneric", 0.05, 1, 1)'):
    required(writer, text, "source-exact stash clone template")
print("[OK] 0-100% world and corpse mod Chance reduction, 0% neutral, 100% branch removal;")
print("     PAK names (any version), isolated pools, 48/55 NPC roots, Knives 16 world + 55 corpse,")
print("     UI, old preset migration, native 399-lock, stash clone carry-over (15 clones).")
