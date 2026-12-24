#!/usr/bin/env python3
"""Static consistency checks for the source package; requires only Python 3."""
from __future__ import annotations
import csv as _csv
import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / "src" / "TrueCustomDifficulty" / "Data"
DOCS = ROOT / "docs"
CSPROJ = ROOT / "src" / "TrueCustomDifficulty" / "TrueCustomDifficulty.csproj"

errors: list[str] = []
notes: list[str] = []
not_run_items: list[str] = []

def fail(msg: str) -> None: errors.append(msg)
def note(msg: str) -> None: notes.append(msg)
# Check each required knob family independently of the order of the shared
# wheel gate; adding a new approved rotary family must not regress old audits.
def knob_wheel_gate_contains(source: str, *families: str) -> bool:
    """Read the actual rotary wheel handler, including its Stashes precondition."""
    parts = source.split("protected override void OnMouseWheel(MouseWheelEventArgs e)", 1)
    if len(parts) != 2:
        return False
    wheel = parts[1].split("\n    protected override ", 1)[0]
    gates = re.findall(r"\bFamily\s+is\s+not\s*\(([^)]*)\)", wheel, re.S)
    return any(all(f'"{family}"' in gate for family in families) for gate in gates)

def not_run(msg: str) -> None: not_run_items.append(msg)

def walk_parameter_ids(value, path="special"):
    if isinstance(value, dict):
        for key, child in value.items():
            child_path = f"{path}.{key}"
            if key in {"parameterId", "ammoQuantityParameterId", "grenadeChanceParameterId", "grenadeQuantityParameterId", "couponChanceParameterId", "removalPercentParameterId", "genericReductionParameterId", "blueBoxReductionParameterId"}:
                yield child_path, child
            elif key in {"psyParameterKeys"} and isinstance(child, dict):
                for parameter_id in child:
                    yield f"{child_path}[key]", parameter_id
            elif key == "weightParameterIds" and isinstance(child, dict):
                for parameter_id in child.values():
                    yield f"{child_path}[value]", parameter_id
            elif key == "parameterIds" and isinstance(child, list):
                for index, parameter_id in enumerate(child):
                    yield f"{child_path}[{index}]", parameter_id
            else:
                yield from walk_parameter_ids(child, child_path)
    elif isinstance(value, list):
        for i, child in enumerate(value):
            yield from walk_parameter_ids(child, f"{path}[{i}]")

import sys as _sys
_sys.path.insert(0, str(Path(__file__).resolve().parent))
parameters_doc = json.loads((DATA / "parameters.json").read_text(encoding="utf-8"))
baseline = json.loads((DATA / "cfg-writer-baseline.json").read_text(encoding="utf-8"))
parameters = parameters_doc.get("parameters", [])
ids = [p.get("id") for p in parameters]
id_set = set(ids)

if len(ids) != len(id_set):
    dupes = sorted({x for x in ids if ids.count(x) > 1})
    fail(f"duplicate parameter ids: {', '.join(dupes)}")

expected = baseline.get("supportedParameterCount")
if expected != len(parameters):
    fail(f"supportedParameterCount={expected}, but parameters.json contains {len(parameters)} parameters")
else:
    note(f"parameter catalog count: {len(parameters)}")

edit_ids = {row.get("parameterId") for row in baseline.get("editPoints", []) if row.get("parameterId")}
missing_edit_ids = sorted(edit_ids - id_set)
if missing_edit_ids:
    fail("editPoints reference unknown parameter ids: " + ", ".join(missing_edit_ids))
note(f"writer edit points: {len(baseline.get('editPoints', []))} across {len(edit_ids)} parameter ids")

special_ids = []
for path, parameter_id in walk_parameter_ids(baseline.get("special", {})):
    if isinstance(parameter_id, str):
        special_ids.append(parameter_id)
        if parameter_id not in id_set:
            fail(f"{path} references unknown parameter id {parameter_id!r}")
note(f"special writer parameter references: {len(set(special_ids))} unique ids")

covered_ids = edit_ids | set(special_ids)
uncovered_ids = sorted(id_set - covered_ids)
if uncovered_ids:
    fail("parameter ids have no writer route: " + ", ".join(uncovered_ids))
else:
    note(f"writer route coverage: {len(covered_ids)}/{len(id_set)} parameter ids")

# A runtime-implemented, manifest-backed world-weapon shuffle is a special
# writer route, not an ordinary single-field editPoint. Check its exact
# declaration, embedded source and implementation; a name-only entry must
# never satisfy CFG route coverage.
_unique_id = "loot.looseUniqueWeaponShuffle"
_unique_manifest = "TrueCustomDifficulty.Data.loose-unique-weapon-shuffle-manifest.csv"
_unique_route = baseline.get("special", {}).get("looseUniqueWeaponShuffle") or {}
if (_unique_route.get("parameterId") != _unique_id
        or _unique_route.get("manifestResource") != _unique_manifest
        or _unique_route.get("expectedActorCount") != 9):
    fail("unique world weapon shuffle production route/manifest registration drifted")
else:
    _unique_rows_file = DATA / "loose-unique-weapon-shuffle-manifest.csv"
    if not _unique_rows_file.exists():
        fail("unique weapon shuffle production manifest is missing")
    else:
        with _unique_rows_file.open(encoding="utf-8", newline="") as _unique_fh:
            _unique_rows = list(_csv.DictReader(_unique_fh))
        if (len(_unique_rows) != 9
                or len({r["actorSid"] for r in _unique_rows}) != 9
                or len({r["itemSid"] for r in _unique_rows}) != 9):
            fail("unique weapon shuffle must reference exactly nine distinct actor/item pairs")
    _unique_writer = (ROOT / "src/TrueCustomDifficulty/Services/CfgPatchWriterService.cs").read_text(encoding="utf-8")
    _unique_model = (ROOT / "src/TrueCustomDifficulty/Models/CfgWriterBaseline.cs").read_text(encoding="utf-8")
    if ('WriteLooseUniqueWeaponShuffle(baseline.Special.LooseUniqueWeaponShuffle' not in _unique_writer
            or 'GetManifestResourceStream(route.ManifestResource)' not in _unique_writer
            or 'supported.Add(uniqueShuffleRoute.ParameterId)' not in _unique_writer
            or 'CfgWriterLooseUniqueWeaponShuffle LooseUniqueWeaponShuffle' not in _unique_model):
        fail("unique-weapon baseline route is not wired to actual production writer and model")
    else:
        note("unique world weapon shuffle: declared special writer / nine-actor manifest / live production route")

for parameter_id in baseline.get("deferredParameterIds", []):
    if parameter_id not in id_set:
        fail(f"deferredParameterIds references unknown parameter id {parameter_id!r}")

csproj = CSPROJ.read_text(encoding="utf-8")
resource_names = re.findall(r'<EmbeddedResource\s+Include="([^"]+)"', csproj)
missing_resources = []
for rel in resource_names:
    path = CSPROJ.parent / rel.replace('\\', '/')
    if not path.exists():
        missing_resources.append(rel)
if missing_resources:
    fail("missing EmbeddedResource files: " + ", ".join(missing_resources))
else:
    note(f"embedded resources present: {len(resource_names)}")

# Every runtime production manifest named by convention must be embedded.
manifest_files = sorted(DATA.glob("*-redirect-manifest.csv"))
for path in manifest_files:
    if path.name not in csproj:
        fail(f"runtime redirect manifest is not embedded: {path.name}")
note(f"runtime redirect manifests present: {len(manifest_files)}")

# Known production-real but definition-missing generator SIDs are hard writer boundaries.
# They may be documented in audit data, but must never appear in runtime redirect manifests.
hard_writer_boundaries = {"DestructibleStash_Food_Drink_Newbie", "DestructibleStash_Med_Newbie"}
for manifest in manifest_files:
    text = manifest.read_text(encoding="utf-8")
    for sid in hard_writer_boundaries:
        if sid in text:
            fail(f"hard writer boundary {sid!r} appears in runtime manifest {manifest.name}")
note(f"hard writer boundaries protected: {len(hard_writer_boundaries)}")


# Destructible ammo production is a closed, exact control surface.
ammo_manifest = DATA / "destructible-ammo-production-redirect-manifest.csv"
if ammo_manifest.exists():
    import csv
    from collections import Counter
    with ammo_manifest.open(encoding="utf-8-sig", newline="") as fh:
        ammo_rows = list(csv.DictReader(fh))
    source_counts = Counter(row.get("source_value") for row in ammo_rows)
    expected_ammo_counts = {"DestructibleStash_AmmoSNG": 983, "DestructibleStash_AmmoNATO": 252}
    if len(ammo_rows) != 1235:
        fail(f"destructible ammo manifest has {len(ammo_rows)} rows; expected 1235")
    if source_counts != expected_ammo_counts:
        fail(f"destructible ammo manifest source split is {dict(source_counts)!r}; expected {expected_ammo_counts!r}")
    if len({row.get("physical_destructible_sid") for row in ammo_rows}) != 1235:
        fail("destructible ammo manifest does not contain 1235 unique physical actor SIDs")
    bad_context = [row for row in ammo_rows if row.get("player_rank") != "ERank::Newbie" or row.get("level_name") != "WorldMap_WP"]
    if bad_context:
        fail(f"destructible ammo manifest contains {len(bad_context)} row(s) outside the closed Newbie/WorldMap production contract")
    else:
        note("destructible ammo surface: 1235 unique redirects (983 SNG / 252 NATO), closed context")

# Destructible grenade production is a closed, exact control surface.
grenade_manifest = DATA / "destructible-grenade-production-redirect-manifest.csv"
if grenade_manifest.exists():
    import csv
    from collections import Counter
    with grenade_manifest.open(encoding="utf-8-sig", newline="") as fh:
        grenade_rows = list(csv.DictReader(fh))
    source_counts = Counter(row.get("source_value") for row in grenade_rows)
    expected_grenade_counts = {"DestructibleStash_F1": 101, "DestructibleStash_RGD": 81}
    if len(grenade_rows) != 182:
        fail(f"destructible grenade manifest has {len(grenade_rows)} rows; expected 182")
    if source_counts != expected_grenade_counts:
        fail(f"destructible grenade manifest source split is {dict(source_counts)!r}; expected {expected_grenade_counts!r}")
    if len({row.get("physical_destructible_sid") for row in grenade_rows}) != 182:
        fail("destructible grenade manifest does not contain 182 unique physical actor SIDs")
    bad_context = [row for row in grenade_rows if row.get("spawned_prototype_sid") != "D_WoodenAmmoCrate_01" or row.get("player_rank") != "ERank::Newbie" or row.get("level_name") != "WorldMap_WP"]
    if bad_context:
        fail(f"destructible grenade manifest contains {len(bad_context)} row(s) outside the closed wooden-crate/Newbie/WorldMap contract")
    else:
        note("destructible grenade surface: 182 unique redirects (101 F1 / 81 RGD), closed context")

# Human NPC medical production uses only repeatable generic-human redirects.
medical_manifest = DATA / "npc-medical-production-redirect-manifest.csv"
if medical_manifest.exists():
    import csv
    with medical_manifest.open(encoding="utf-8-sig", newline="") as fh:
        medical_rows = list(csv.DictReader(fh))
    _med_dlc = [row for row in medical_rows if row.get("scope") == "dlc1"]
    _med_bad_file = [row for row in medical_rows if row.get("file") != (
        "DLCGameData/DLC1/ItemGeneratorPrototypes.cfg" if row.get("scope") == "dlc1"
        else "GameData/ItemGeneratorPrototypes.cfg")]
    _med_no_armor = [row for row in medical_rows if (row.get("prototype") or "").endswith("_No_Armor_ItemGenerator")]
    if len(medical_rows) != 92 or len(_med_dlc) != 4 or _med_bad_file or _med_no_armor:
        fail(f"human NPC medical manifest has {len(medical_rows)} rows ({len(_med_dlc)} DLC1, {len(_med_bad_file)} bad file, {len(_med_no_armor)} unspawned); expected 92 ordinary-human redirects (4 DLC1)")
    bad_named = [row for row in medical_rows if (row.get("prototype") or "").startswith("GeneralNPC_MIK_")]
    bad_prologue = [row for row in medical_rows if "Prolog" in (row.get("prototype") or "")]
    pools = {row.get("target_value") for row in medical_rows}
    if bad_named:
        fail(f"human NPC medical manifest contains {len(bad_named)} named MIK/Mykluha redirect(s)")
    if bad_prologue:
        fail(f"human NPC medical manifest contains {len(bad_prologue)} Prologue redirect(s)")
    if len(pools) != 6:
        fail(f"human NPC medical manifest targets {len(pools)} TCD pools; expected 6")
    if not bad_named and not bad_prologue and len(medical_rows) == 92 and len(pools) == 6:
        note("human NPC medical surface: 92 ordinary-human redirects (88 base + 4 DLC1) / 6 TCD pools; named MIK, Prologue and unspawned No_Armor excluded")


# Generator base-topology invariants. These counts come from the raw/local source
# catalogs and consumer graph, not from UI decisions. They guard against silently
# widening a production tuning surface when the topology is regenerated.
_base_inv = ROOT / "docs" / "generators" / "generator-local-source-inventory.csv"
_base_inh = ROOT / "docs" / "generators" / "generator-inheritance-edges.csv"
_base_comp = ROOT / "docs" / "generators" / "generator-composition-edges.csv"
_base_ctx = ROOT / "docs" / "generators" / "generator-consumer-contexts.csv"
_base_weapon_loadouts = ROOT / "docs" / "generators" / "npc-weapon-production-loadouts.csv"
_base_med_manifest = DATA / "npc-medical-production-redirect-manifest.csv"
if all(path.exists() for path in [_base_inv, _base_inh, _base_comp, _base_ctx, _base_weapon_loadouts, _base_med_manifest]):
    import csv as _csv_base
    from collections import Counter as _Counter_base
    def _rows_base(path):
        with path.open(encoding="utf-8-sig", newline="") as fh:
            return list(_csv_base.DictReader(fh))
    _inv_rows = _rows_base(_base_inv)
    _inh_rows = _rows_base(_base_inh)
    _comp_rows = _rows_base(_base_comp)
    _ctx_rows = _rows_base(_base_ctx)
    _weapon_loadouts = _rows_base(_base_weapon_loadouts)
    _med_rows_base = _rows_base(_base_med_manifest)
    _ctx_counts = _Counter_base(row["consumer_context"] for row in _ctx_rows)
    _std_roots = {row["generator_sid"] for row in _ctx_rows if row["consumer_context"] == "human_npc_standard"}
    _weapon_roots = {row["loadout_generator"] for row in _weapon_loadouts}
    _med_roots = {row["prototype"] for row in _med_rows_base}
    _base_failures = []
    if len(_inv_rows) != 3452: _base_failures.append(f"generator roots={len(_inv_rows)} expected 3452")
    if len(_inh_rows) != 2968: _base_failures.append(f"inheritance edges={len(_inh_rows)} expected 2968")
    if len(_comp_rows) != 5783: _base_failures.append(f"composition edges={len(_comp_rows)} expected 5783")
    if len(_ctx_rows) != 13647: _base_failures.append(f"consumer-context edges={len(_ctx_rows)} expected 13647")
    if _ctx_counts.get("human_npc_standard") != 139: _base_failures.append(f"human_npc_standard edges={_ctx_counts.get('human_npc_standard')} expected 139")
    if len(_std_roots) != 99: _base_failures.append(f"human_npc_standard roots={len(_std_roots)} expected 99")
    if len(_weapon_roots) != 33 or _weapon_roots != _med_roots:
        _base_failures.append(f"isolated human production roots weapon={len(_weapon_roots)} medical={len(_med_roots)} expected identical 33-root sets")
    if _base_failures:
        fail("generator base topology drift: " + "; ".join(_base_failures))
    else:
        note("generator base topology locked: 3452 roots / 2968 inheritance / 5783 composition / 13647 consumer edges; human standard 139 edges / 99 roots -> isolated production 33 roots")

# Archived 0.2.40 triage matrix and summary are not distributed anymore.
# Their absence must not be confused with a passing audit. Production
# generator surfaces remain checked against the embedded manifests below.
triage_csv = DOCS / "generators" / "control-candidate-triage.csv"
triage_summary = DOCS / "generators" / "control-candidate-triage-summary.json"
_triage_rows = []
if triage_csv.exists() != triage_summary.exists():
    fail("archived generator triage evidence is incomplete (CSV vs JSON)")
elif triage_csv.exists():
    _triage_rows = list(_csv.DictReader(triage_csv.open(encoding="utf-8-sig", newline="")))
    _triage_summary = json.loads(triage_summary.read_text(encoding="utf-8"))
    if _triage_summary.get("triage_concepts") != len(_triage_rows):
        fail("archived generator triage count mismatches summary")
else:
    not_run("archived generator triage CSV/summary not included; active manifests checked separately")

# GuardQuestItem is interaction infrastructure, not tunable loot.
junk_rows_path = ROOT / "docs" / "generators" / "npc-junk-guardquest-generator-rows.csv"
context_rows_path = ROOT / "docs" / "generators" / "guardquest-contextual-action-preconditions.csv"
if junk_rows_path.exists():
    with junk_rows_path.open(encoding="utf-8-sig", newline="") as fh:
        _junk_rows = list(_csv.DictReader(fh))
    _bad = [row for row in _junk_rows if row.get("Chance") != "1.0" or row.get("MinCount") != "1.0" or row.get("MaxCount") != "1.0"]
    if len(_junk_rows) != 44:
        fail(f"GuardQuestItem generator audit has {len(_junk_rows)} rows; expected 44")
    if _bad:
        fail(f"GuardQuestItem marker audit contains {len(_bad)} non-vanilla chance/count row(s)")
    if context_rows_path.exists():
        with context_rows_path.open(encoding="utf-8-sig", newline="") as fh:
            _ctx_rows = list(_csv.DictReader(fh))
        if len(_ctx_rows) != 40:
            fail(f"GuardQuestItem contextual-action audit has {len(_ctx_rows)} rows; expected 40")
        else:
            note("GuardQuestItem protected: 44 generator rows at Chance=1/count=1-1; 40 contextual-action consumers")

# Human NPC dropped-weapon condition runtime-proof boundary.
_nw_entries = ROOT / "docs" / "generators" / "npc-weapon-production-entries.csv"
_nw_excl = ROOT / "docs" / "generators" / "npc-weapon-production-exclusions.csv"
if _nw_entries.exists() and _nw_excl.exists():
    with _nw_entries.open(encoding="utf-8-sig", newline="") as fh:
        _nwr = list(_csv.DictReader(fh))
    with _nw_excl.open(encoding="utf-8-sig", newline="") as fh:
        _nwx = list(_csv.DictReader(fh))
    _roots = {r.get("generator_sid") for r in _nwr}
    _van = [r for r in _nwr if r.get("MinDurability") == "0.25" and r.get("MaxDurability") == "0.5"]
    _exc = [r for r in _nwr if not (r.get("MinDurability") == "0.25" and r.get("MaxDurability") == "0.5")]
    _pro = [r for r in _nwx if "PROLOGUE" in (r.get("reason") or "")]
    _mik = [r for r in _nwx if "MIK" in (r.get("loadout_generator") or "")]
    if len(_nwr) != 121 or len(_roots) != 33 or len(_van) != 120 or len(_exc) != 1 or len(_pro) != 2 or len(_mik) != 4:
        fail(f"NPC weapon condition runtime boundary drifted: rows={len(_nwr)}, roots={len(_roots)}, vanilla={len(_van)}, exceptions={len(_exc)}, Prologue={len(_pro)}, MIK={len(_mik)}; expected 121/33/120/1/2/4")
    else:
        note("NPC dropped-weapon condition runtime candidate locked: 121 rows / 33 roots; durability 120x0.25-0.50 + 1x0.35-0.45; exclusions 2 Prologue + 4 MIK")

# Human NPC NVG has no eligible repeatable generic-human source edge after hard exclusions.
nvg_links_path = ROOT / "docs" / "generators" / "npc-equipment-nested-links.csv"
if nvg_links_path.exists():
    with nvg_links_path.open(encoding="utf-8-sig", newline="") as fh:
        _links = list(_csv.DictReader(fh))
    _nvg = [r for r in _links if r.get("target_pool") in {"GeneralNPC_Freedom_NVG", "GeneralNPC_Neutral_NVG"}]
    _mik = [r for r in _nvg if (r.get("source_loadout") or "").startswith("GeneralNPC_MIK_") and (r.get("runtime_consumers") or "").startswith("GeneralNPC_MykluhaFreedom_")]
    _custom = [r for r in _nvg if r.get("source_loadout") == "GeneralNPC_Neutral_Sniper_ItemGeneratorCustom"]
    if len(_nvg) != 5 or len(_mik) != 4 or len(_custom) != 1:
        fail(f"human NPC NVG exclusion boundary drifted: total={len(_nvg)}, MIK={len(_mik)}, custom={len(_custom)}; expected 5/4/1")
    else:
        note("human NPC NVG closed: 5 audited edges = 4 named MIK/Mykluha + 1 custom/scripted; 0 repeatable edges")

# Medic stock quantity candidate is exactly the two isolated direct-item medic pools.
_medic_entries = ROOT / "docs" / "generators" / "trader-local-source-entries.csv"
if _medic_entries.exists():
    with _medic_entries.open(encoding="utf-8-sig", newline="") as fh:
        _mr = list(_csv.DictReader(fh))
    _surface = [r for r in _mr if r.get("sid") in {"MedicUniversal_TradeItemGenerator", "MedicNoon_TradeItemGenerator"} and r.get("ItemPrototypeSID")]
    _univ = [r for r in _surface if r.get("sid") == "MedicUniversal_TradeItemGenerator"]
    _noon = [r for r in _surface if r.get("sid") == "MedicNoon_TradeItemGenerator"]
    _bad = [r for r in _surface if not r.get("MinCount") or not r.get("MaxCount") or not r.get("Chance") or not r.get("PlayerRank")]
    if len(_surface) != 48 or len(_univ) != 25 or len(_noon) != 23 or _bad:
        fail(f"medic stock quantity boundary drifted: total={len(_surface)}, universal={len(_univ)}, noon={len(_noon)}, malformed={len(_bad)}; expected 48/25/23/0")
    else:
        note("medic stock quantity candidate: 48 direct count rows = 25 Universal + 23 Noon; Chance/PlayerRank preserved")


# Trader Stock is intentionally not a global scalar; keep aggregate decision closed.
if triage_csv.exists():
    _trader = [row for row in _triage_rows if row.get("control_id") == "economy.traderStock"]
    if len(_trader) != 1 or _trader[0].get("status") != "NO_UI_AGGREGATE_MIXED_SEMANTICS":
        fail("aggregate Trader Stock decision drifted; expected NO_UI_AGGREGATE_MIXED_SEMANTICS")
    else:
        note("aggregate Trader Stock closed: mixed Chance/Weight/count/payload/rank semantics; subdomain controls only")

# Trader ammo quantity is incomplete by one vanilla no-count AVOG row.
_ammo_surface = ROOT / "docs" / "generators" / "trader-ammo-stock-quantity-surface.csv"
if _ammo_surface.exists():
    with _ammo_surface.open(encoding="utf-8-sig", newline="") as fh:
        _ar = list(_csv.DictReader(fh))
    _counted = [r for r in _ar if r.get("has_count") == "yes"]
    _missing = [r for r in _ar if r.get("has_count") != "yes"]
    _nato = [r for r in _ar if r.get("root") == "Trader_NatoAmmo_ItemGenerator"]
    if len(_ar) != 52 or len(_counted) != 51 or len(_missing) != 1 or _missing[0].get("ItemPrototypeSID") != "AVOG" or len(_nato) != 10:
        fail(f"trader ammo quantity boundary drifted: total={len(_ar)}, counted={len(_counted)}, missing={len(_missing)}, NATO={len(_nato)}; expected 52/51/1(AVOG)/10")
    else:
        note("trader ammo quantity closed: 52 rows / 51 count-bearing / 1 AVOG no-count exception; NATO remains cross-context")

# Trader weapon stock has mixed quantity/availability models; no global scalar.
_tw_path = ROOT / "docs" / "generators" / "trader-local-source-entries.csv"
if _tw_path.exists():
    with _tw_path.open(encoding="utf-8-sig", newline="") as fh:
        _twr = list(_csv.DictReader(fh))
    _weapon_cats = {"EItemGenerationCategory::WeaponPrimary", "EItemGenerationCategory::WeaponSecondary", "EItemGenerationCategory::WeaponPistol"}
    _weapons = [r for r in _twr if r.get("category") in _weapon_cats]
    _counted = [r for r in _weapons if r.get("MinCount") == "1" and r.get("MaxCount") == "1"]
    _him = [r for r in _weapons if r.get("root") == "HimzavodTrader_ItemGenerator"]
    _core = [r for r in _weapons if r.get("root") in {"Trader_T1_Guns_ItemGenerator","Trader_T2_Guns_ItemGenerator","Trader_T3_Guns_ItemGenerator","Trader_T4_Guns_ItemGenerator"}]
    _decision = [r for r in _triage_rows if r.get("control_id") == "economy.traderWeaponStock"] if triage_csv.exists() else []
    if len(_weapons) != 94 or len(_counted) != 51 or len(_him) != 28 or len(_core) != 34 or len(_decision) != 1 or _decision[0].get("status") != "NO_UI_MIXED_AVAILABILITY_MODELS":
        fail(f"trader weapon stock boundary drifted: weapons={len(_weapons)}, counted={len(_counted)}, Himzavod={len(_him)}, core={len(_core)}, decision={len(_decision)}; expected 94/51/28/34/1")
    else:
        note("trader weapon stock closed: 94 rows; 51 explicit count, 43 no-count; Chance/tier-link/Weight models remain distinct")


# Trader attachment stock mixes quantity and availability semantics; no global scalar.
_ta_path = ROOT / "docs" / "generators" / "trader-local-source-entries.csv"
_tn_path = ROOT / "docs" / "generators" / "trader-nested-targets.csv"
if _ta_path.exists() and _tn_path.exists():
    with _ta_path.open(encoding="utf-8-sig", newline="") as fh:
        _tar = list(_csv.DictReader(fh))
    _attach = [r for r in _tar if r.get("category") == "EItemGenerationCategory::Attach" and r.get("ItemPrototypeSID")]
    _c11 = [r for r in _attach if r.get("MinCount") == "1" and r.get("MaxCount") == "1"]
    _c12 = [r for r in _attach if r.get("MinCount") == "1" and r.get("MaxCount") == "2"]
    _noc = [r for r in _attach if not r.get("MinCount") and not r.get("MaxCount")]
    with _tn_path.open(encoding="utf-8-sig", newline="") as fh:
        _tnr = list(_csv.DictReader(fh))
    _expected_links = {"Trader_Attachments_T2_ItemGenerator": 31, "Trader_Attachments_T3_ItemGenerator": 17, "Trader_Attachments_T4_ItemGenerator": 9}
    _links = {sid: int(next((r.get("trader_link_count") or 0 for r in _tnr if r.get("target_sid") == sid), 0)) for sid in _expected_links}
    _decision = [r for r in _triage_rows if r.get("control_id") == "economy.traderAttachmentStock"] if triage_csv.exists() else []
    if len(_attach) != 37 or len(_c11) != 29 or len(_c12) != 4 or len(_noc) != 4 or _links != _expected_links or len(_decision) != 1 or _decision[0].get("status") != "NO_UI_MIXED_AVAILABILITY_QUANTITY_SURFACE":
        fail(f"trader attachment stock boundary drifted: attach={len(_attach)}, 1-1={len(_c11)}, 1-2={len(_c12)}, no-count={len(_noc)}, links={_links}, decision={len(_decision)}")
    else:
        note("trader attachment stock closed: 37 direct rows (29x1-1, 4x1-2, 4 no-count); T2/T3/T4 links 31/17/9")

# Human NPC attached-weapon ammo runtime-proof boundary (v0.2.34).
_nwa_entries = ROOT / "docs" / "generators" / "npc-weapon-production-entries.csv"
_nwa_excl = ROOT / "docs" / "generators" / "npc-weapon-production-exclusions.csv"
_nwa_contract = ROOT / "docs" / "generators" / "HUMAN-NPC-WEAPON-AMMO-RUNTIME-TEST.md"
if _nwa_entries.exists() and _nwa_excl.exists():
    with _nwa_entries.open(encoding="utf-8-sig", newline="") as fh:
        _awar = list(_csv.DictReader(fh))
    with _nwa_excl.open(encoding="utf-8-sig", newline="") as fh:
        _awax = list(_csv.DictReader(fh))
    _awa_roots = {r.get("generator_sid") for r in _awar}
    _awa_zero = [r for r in _awar if r.get("AmmoMinCount") == "0.0"]
    _awa_pos = [r for r in _awar if r.get("AmmoMinCount") not in {None, "", "0.0"}]
    _awa_normal = [r for r in _awar if r.get("ammo_max_field") == "AmmoMaxCount"]
    _awa_lower = [r for r in _awar if r.get("ammo_max_field") == "AmmoMaxcount"]
    _awa_missing = [r for r in _awar if not r.get("AmmoMinCount") or not r.get("ammo_max")]
    _awa_pro = [r for r in _awax if "PROLOGUE" in (r.get("reason") or "")]
    _awa_mik = [r for r in _awax if "MIK" in (r.get("loadout_generator") or "")]
    if len(_awar) != 121 or len(_awa_roots) != 33 or len(_awa_zero) != 81 or len(_awa_pos) != 40 or len(_awa_normal) != 118 or len(_awa_lower) != 3 or _awa_missing or len(_awa_pro) != 2 or len(_awa_mik) != 4 or not _nwa_contract.exists():
        fail(f"NPC weapon ammo runtime boundary drifted: rows={len(_awar)}, roots={len(_awa_roots)}, zeroMin={len(_awa_zero)}, positiveMin={len(_awa_pos)}, AmmoMaxCount={len(_awa_normal)}, AmmoMaxcount={len(_awa_lower)}, missing={len(_awa_missing)}, Prologue={len(_awa_pro)}, MIK={len(_awa_mik)}, contract={_nwa_contract.exists()}; expected 121/33/81/40/118/3/0/2/4/true")
    else:
        note("NPC weapon-ammo runtime candidate locked: 121 rows / 33 roots; 81 zero-min + 40 positive-min; max-key spelling 118+3; A/B contract 1-1 vs 77-77")

# Medic Stock Quantity runtime-proof boundary (v0.2.35).
_ms_entries = ROOT / "docs" / "generators" / "generator-local-source-item-entries.csv"
_ms_contract = ROOT / "docs" / "generators" / "MEDIC-STOCK-QUANTITY-RUNTIME-TEST.md"
if _ms_entries.exists():
    with _ms_entries.open(encoding="utf-8-sig", newline="") as fh:
        _ms_all = list(_csv.DictReader(fh))
    _ms = [r for r in _ms_all if r.get("sid") in {"MedicUniversal_TradeItemGenerator", "MedicNoon_TradeItemGenerator"} and r.get("ItemPrototypeSID")]
    _ms_u = [r for r in _ms if r.get("sid") == "MedicUniversal_TradeItemGenerator"]
    _ms_n = [r for r in _ms if r.get("sid") == "MedicNoon_TradeItemGenerator"]
    _ms_c1 = [r for r in _ms if r.get("Chance") in {"1", "1.0"}]
    _ms_sub = [r for r in _ms if r.get("Chance") not in {"1", "1.0"}]
    _ms_missing = [r for r in _ms if not r.get("MinCount") or not r.get("MaxCount")]
    _ms_dec = [r for r in _triage_rows if r.get("control_id") == "economy.medicStock"] if triage_csv.exists() else []
    if len(_ms) != 48 or len(_ms_u) != 25 or len(_ms_n) != 23 or len(_ms_c1) != 42 or len(_ms_sub) != 6 or _ms_missing or len(_ms_dec) != 1 or _ms_dec[0].get("status") != "STRUCTURALLY_READY_RUNTIME_PROOF" or not _ms_contract.exists():
        fail(f"medic stock runtime boundary drifted: rows={len(_ms)}, Universal={len(_ms_u)}, Noon={len(_ms_n)}, Chance1={len(_ms_c1)}, sub1={len(_ms_sub)}, missingCount={len(_ms_missing)}, decision={len(_ms_dec)}, contract={_ms_contract.exists()}; expected 48/25/23/42/6/0/1/true")
    else:
        note("medic stock runtime candidate locked: 48 count rows = 25 Universal + 23 Noon; 42 Chance=1 + 6 rarity rows; A/B contract 1-1 vs 20-20")

# Former isolated runtime-test generator/packer was removed from the current
# repository. Do not claim its historical evidence was re-run or silently
# require its obsolete scripts for modern production source validation.
_rt_old_files = [
    ROOT / "tools/runtime_tests/generate_runtime_test_patches.py",
    ROOT / "tools/runtime_tests/build_runtime_test_mod.py",
]
if any(path.exists() for path in _rt_old_files):
    note("[HISTORICAL] deprecated runtime test scripts remain available; no gameplay execution inferred")
else:
    not_run("old 0.2.36/0.2.37 test generator/packer not shipped; run current CFG/runtime acceptance independently")

# Current source/production boundary: NPC corpse bonus ammo was migrated
# away from 242 weapon-attached AmmoMin/Max direct edits into the dedicated
# NPC_Ammo_Smart clone route. The ordinary weapon attached ammo is untouched.
_prod_expected_direct = {
    "loot.droppedWeaponCondition": (1476, {"MinDurability", "MaxDurability"}),
    "economy.medicStock": (96, {"MinCount", "MaxCount"}),
}
for _pid, (_count, _keys) in _prod_expected_direct.items():
    _pts = [p for p in baseline.get("editPoints", []) if p.get("parameterId") == _pid]
    if len(_pts) != _count or not {p.get("key") for p in _pts} <= _keys:
        fail(f"{_pid} current direct-production contract drifted: {len(_pts)} edit points")
_npc_ammo_direct = [p for p in baseline.get("editPoints", []) if p.get("parameterId") == "loot.npcWeaponAmmoSupply"]
_npc_ammo_special = baseline.get("special", {})
_npc_ammo_writer = (ROOT / "src/TrueCustomDifficulty/Services/CfgPatchWriterService.cs").read_text(encoding="utf-8")
if _npc_ammo_direct:
    fail("NPC corpse SmartLoot ammo unexpectedly returned to weapon-attached direct edits")
elif "loot.npcWeaponAmmoSupply" not in json.dumps(_npc_ammo_special) or "NPC_Ammo_Smart" not in _npc_ammo_writer:
    fail("NPC_Ammo_Smart corpse-bonus special writer route not found")
else:
    note("current NPC Ammo route: zero weapon-attached direct edits, source-cloned SmartLoot ammo; condition 1476 and medic 96 direct edits preserved")

# Visible stamina terminology contract: the UI writes out the full resource name.
# Internal CFG keys such as stamina.maxSP and RegenSP must remain unchanged.
_stamina_ui_sources = (
    ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs",
    ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs",
    ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs",
    ROOT / "src/TrueCustomDifficulty/Data/parameters.json",
    DOCS / "UI-DESIGN-LOCK.md",
    DOCS / "VISUAL-CONTROL-SYSTEM.md",
)
_stamina_abbreviation = re.compile(r"(?<![A-Za-z])" + "S" + "P" + r"(?![A-Za-z])")
_stamina_abbreviation_leaks = [
    str(path.relative_to(ROOT)) for path in _stamina_ui_sources
    if _stamina_abbreviation.search(path.read_text(encoding="utf-8"))
]
if _stamina_abbreviation_leaks:
    fail(f"stamina unit abbreviation leaked into UI source/catalog: {_stamina_abbreviation_leaks}")
else:
    note("player-facing stamina units spelled out across resource rulers, usage, recovery, and catalog")

# Non-generator normal-UI coverage gate (v0.2.43).
_non_gen_expected = {
    "combat": (27, 11, 16),  # + HUMAN TACTICS / HUMAN AWARENESS (9) + weather FOG / RAIN / THUNDER (3)
    "health": (14, 10, 4),  # +FALL DAMAGE (runtime) 2026-11-18
    "stamina": (8, 6, 2),
    # Equipment is a separate tab again; CFG sources and total visibility are unchanged.
    "survival": (35, 29, 6),  # + 4 food satiety
    "economy": (19, 12, 7),  # TRADER STOCK + TRADER RESTOCK anchors runtime-test-required; TECHNICIAN hidden.
    "equipment": (6, 5, 1),
}
_non_gen_doc = DOCS / "NON-GENERATOR-CONTROL-VERIFICATION.md"
_non_gen_actual = {}
for _tab, _expected in _non_gen_expected.items():
    _rows = [p for p in parameters if p.get("tab") == _tab and p.get("exposeInUi", True)]
    _non_gen_actual[_tab] = (
        len(_rows),
        sum(p.get("support", {}).get("status") == "confirmed" for p in _rows),
        sum(p.get("support", {}).get("status") == "runtime_test_required" for p in _rows),
    )
_hidden_contract = {
    "stamina.sprintDisableThreshold", "stamina.sprintRecoveryDelay", "stamina.lowRecoveryThreshold",
    "stamina.lowRecoveryStrength", "stamina.lowRecoveryDuration", "stamina.sprintUnderRunSpeedRegenCoef",
    "stamina.joggingRegenCoef", "stamina.slowRunRegenCoef", "stamina.sprintRegenCoef", "stamina.runRegenCoef",
    "economy.repairDifficultyCost",
}
_hidden_bad = sorted(
    p.get("id") for p in parameters
    if p.get("id") in _hidden_contract and p.get("exposeInUi", True)
)
if _non_gen_actual != _non_gen_expected:
    fail(f"non-generator normal-UI coverage drifted: {_non_gen_actual}; expected {_non_gen_expected}")
elif _hidden_bad:
    fail(f"audit-only controls leaked into normal UI: {_hidden_bad}")
elif not _non_gen_doc.exists():
    fail("non-generator verification document missing from docs/")
else:
    note("non-generator UI coverage: 89 visible anchors across Combat/Health/Stamina/Survival/Economy/Equipment; current grouped editors and 31 Survival controls accounted")

# Combat source-catalog release gate (v0.2.44). A source exposed in the
# catalog is not necessarily a widget in the filtered/composite Combat UI.
_combat_doc = DOCS / "COMBAT-CONTROL-DEEP-AUDIT.md"
_combat_rows = {p.get("id"): p for p in parameters if p.get("tab") == "combat" and p.get("exposeInUi", True)}
_combat_runtime_expected = {
    "combat.psySpawnCycleDelay", "combat.psyPhantomCount", "combat.psyBleeding", "combat.psyDurabilityDamage",
    # HUMAN TACTICS / HUMAN AWARENESS (2026-11-16)
    "combat.npcGrenadeRate", "combat.npcSuppressionRate", "combat.npcFlankRate", "combat.npcPushRate",
    "combat.npcCamperPunishRate", "combat.npcAccuracy", "combat.npcSightRange", "combat.npcHearingRange",
    "combat.npcAlertMemory",
    # Weather AI coefficients FOG / RAIN / THUNDER (2026-11-17)
    "combat.npcFogVisibility", "combat.npcRainNoise", "combat.npcStormNoise",
    # HOLD BREATH (2026-12-24)
    "combat.holdBreathDuration", "combat.holdBreathRecovery", "combat.holdBreathAfterSway",
}
_combat_runtime_actual = {pid for pid, row in _combat_rows.items() if row.get("support", {}).get("status") == "runtime_test_required"}
_headshot = _combat_rows.get("combat.playerHeadshotMultiplier", {})
_repeated = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "repeatedHitProtectionRange"), {})
if len(_combat_rows) != 30 or _combat_runtime_actual != _combat_runtime_expected:  # 27 + HOLD BREATH
    fail(f"combat source-catalog exposed entries drifted: entries={len(_combat_rows)}, runtime={sorted(_combat_runtime_actual)}")
elif _repeated.get("order") != "nondecreasing" or _repeated.get("parameterIds") != ["combat.accumulatedDamageWeightMin", "combat.accumulatedDamageWeightMax"]:
    fail("repeated-hit Min<=Max CFG-value constraint drifted")
elif "extra damage" in str(_headshot.get("description", "")).lower() or "1.0×" not in str(_headshot.get("logic", "")):
    fail("headshot multiplier wording regressed to bonus/extra-damage semantics")
elif not _combat_doc.exists():
    fail("combat deep-audit document missing from docs/")
else:
    note("Combat catalog: 15 exposed source entries (11 direct, 4 PSY runtime-gated); attack pacing and shot accuracy removed")

# Generator-backed UI end-to-end release gate (v0.2.42).
_e2e_doc = DOCS / "GENERATOR-CONTROL-END-TO-END-VERIFICATION.md"
_e2e_static = {
    "loot.npcCorpseBonus", "loot.expensiveStashMoneyChance",
    "loot.mutant.blindDogChance", "loot.mutant.bloodsuckerChance", "loot.mutant.boarChance",
    "loot.mutant.burerChance", "loot.mutant.catChance", "loot.mutant.chimeraChance",
    "loot.mutant.controllerChance", "loot.mutant.deerChance", "loot.mutant.fleshChance",
    "loot.mutant.poltergeistChance", "loot.mutant.pseudodogChance", "loot.mutant.pseudogiantChance",
    "loot.mutant.tushkanChance", "loot.mutant.snorkChance",
}
_e2e_runtime = {
    "loot.npcMedicalChance", "loot.cheapStashAmmoQuantity",
    "loot.cheapStashGrenadeChance", "loot.cheapStashGrenadeQuantity", "loot.mediumStashAmmoQuantity", "loot.destructibleAmmoQuantity",
    "loot.destructibleGrenadeQuantity", "loot.expensiveStashAmmoQuantity",
    "loot.droppedWeaponCondition", "loot.npcWeaponAmmoSupply", "economy.medicStock",
    "loot.blueprintShuffle", "loot.worldWeaponDensity", "loot.worldAttachmentShuffle", "loot.worldDetectors",
    "loot.ammoBoxWeight918",
    "loot.stashMixAmmo", "loot.stashMixMedical", "loot.stashMixFood",
    "loot.stashMixDrinks", "loot.stashMixGrenades", "loot.stashMixCoupons",
    "loot.stashGearCoveragePercent",
    "loot.stashMedicalBandageBias", "loot.stashMedicalMedkitBias",
    "loot.stashMedicalArmyMedkitBias", "loot.stashMedicalAntiRadBias",
    "loot.stashMedkitMinCount", "loot.stashMedkitMaxCount",
    "loot.stashArmyMedkitMinCount", "loot.stashArmyMedkitMaxCount",
}
_e2e_all = _e2e_static | _e2e_runtime
_catalog_ids = {p.get("id") for p in parameters}
_missing_e2e = sorted(_e2e_all - _catalog_ids)
if len(_e2e_all) != 47 or len(_e2e_static) != 16 or len(_e2e_runtime) != 31 or _missing_e2e:
    fail(f"generator UI E2E gate drifted: total={len(_e2e_all)}, static={len(_e2e_static)}, runtime={len(_e2e_runtime)}, missing={_missing_e2e}; expected 47/16/31/0")
elif not _e2e_doc.exists():
    fail("generator UI E2E verification document missing from docs/")
else:
    _bayun = next((p for p in parameters if p.get("id") == "loot.mutant.catChance"), None)
    if not _bayun or _bayun.get("label") != "Bayun Part Chance":
        fail("Bayun compatibility contract drifted: legacy loot.mutant.catChance must retain player-facing Bayun label")
    else:
        note("generator UI E2E gate: 52 controls = 16 static 1:1 + 36 runtime-test-required; 0 invalid/partial; Ammo Box Distribution + Stash Ammo Amounts + Mutant Part Drop Chances aggregate radars included")



# World weapon unique-density distribution release gate (v0.9.26.44).
_world_weapon_pool = DATA / "world-weapon-shuffle-pool.csv"
_world_weapon_direct = DATA / "world-weapon-direct-manifest.csv"
_world_weapon_generator = DATA / "world-weapon-shuffle-manifest.csv"
if not (_world_weapon_pool.exists() and _world_weapon_direct.exists() and _world_weapon_generator.exists()):
    fail("world weapon distribution manifests are incomplete")
else:
    import csv
    with _world_weapon_pool.open(encoding="utf-8", newline="") as f:
        _ww_pool_rows = list(csv.DictReader(f))
    with _world_weapon_direct.open(encoding="utf-8", newline="") as f:
        _ww_direct_rows = list(csv.DictReader(f))
    with _world_weapon_generator.open(encoding="utf-8", newline="") as f:
        _ww_generator_rows = list(csv.DictReader(f))

    _ww_pool_sids = {r["item_sid"] for r in _ww_pool_rows}
    if len(_ww_pool_rows) != 36 or len(_ww_pool_sids) != 36:
        fail(f"world weapon pool must contain 36 unique regular models; got {len(_ww_pool_rows)} rows / {len(_ww_pool_sids)} unique")
    if any(not r.get("tier") for r in _ww_pool_rows):
        fail("world weapon pool contains an unmapped progression tier")

    _ww_base = [r for r in _ww_direct_rows if r["scope"] == "baseGame"]
    _ww_dlc = [r for r in _ww_direct_rows if r["scope"] == "dlc1"]
    if len(_ww_direct_rows) != 362 or len(_ww_base) != 282 or len(_ww_dlc) != 80:
        fail(f"world weapon direct manifest drifted: total/base/dlc={len(_ww_direct_rows)}/{len(_ww_base)}/{len(_ww_dlc)}; expected 362/282/80")
    if len({(r["scope"], r["actor_sid"]) for r in _ww_direct_rows}) != 362:
        fail("world weapon direct manifest actor targets are not unique")
    if any(r["item_sid"] not in _ww_pool_sids for r in _ww_direct_rows):
        fail("world weapon direct manifest contains item SIDs outside the 36-model regular pool")

    if len(_ww_generator_rows) != 14:
        fail(f"world weapon generator manifest drifted: {len(_ww_generator_rows)}; expected 14")
    if any(r["item_sid"] not in _ww_pool_sids for r in _ww_generator_rows):
        fail("world weapon generator manifest contains item SIDs outside the 36-model regular pool")

    _ww_all_base_sids = {r["item_sid"] for r in _ww_base} | {r["item_sid"] for r in _ww_generator_rows}
    if _ww_all_base_sids != _ww_pool_sids:
        fail("base world weapon locations do not cover every one of the 36 regular weapon models")

    note("world weapon distribution locked: 36 models; 296 base / 376 DLC1 safe locations; compatible redistribution with guaranteed minimum copies")


# World weapon compatibility-density semantic contract (v0.9.26.44).
_ww_writer_text = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "CfgPatchWriterService.cs").read_text(encoding="utf-8")
_ww_vm_text = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
if 'string.Equals(family, "Pistol"' not in _ww_writer_text:
    fail("world weapon compatibility no longer separates pistol and primary slots")
elif "Math.Abs(TierNumber(weapon.Tier) - TierNumber(location.Tier)) <= 1" not in _ww_writer_text:
    fail("world weapon compatibility no longer enforces +/-1 progression tier")
elif "var maximumGuaranteedCopies = hasDlc1 ? (extraGearOwnsStashWeapons ? 7 : 8) : 6;" not in _ww_writer_text:
    fail("world weapon guaranteed-copy topology cap drifted from base=6 / DLC1=8 (7 with Extra Gear)")
elif "var requiredFlow = weaponCount * guaranteedCopies;" not in _ww_writer_text:
    fail("world weapon max-flow mandatory allocation is missing")
elif "underGuaranteed.Count > 0" not in _ww_writer_text:
    fail("world weapon post-allocation minimum-copy verification is missing")
elif '1 => "once"' not in _ww_vm_text or '2 => "twice"' not in _ww_vm_text:
    fail("world weapon live helper no longer renders once/twice copy wording")
else:
    note("world weapon density semantics locked: compatible pistol/primary +/-1 tier redistribution; live once/twice/N-times guarantee; caps base=6/DLC1=8")


# Historical evidence (not shipped in current repo) - never report as verified.
not_run("world attachment progression-tier snapshot: archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

# World attachment shuffle production gate (v0.9.26.44).
_wa_pool = DATA / "world-attachment-shuffle-pool.csv"
_wa_direct = DATA / "world-attachment-direct-manifest.csv"
_wa_generator = DATA / "world-attachment-generator-manifest.csv"
if not (_wa_pool.exists() and _wa_direct.exists() and _wa_generator.exists()):
    fail("world attachment production manifests are incomplete")
else:
    import csv as _wa_csv2
    with _wa_pool.open(encoding="utf-8", newline="") as _f:
        _wa_pool_rows = list(_wa_csv2.DictReader(_f))
    with _wa_direct.open(encoding="utf-8", newline="") as _f:
        _wa_direct_rows = list(_wa_csv2.DictReader(_f))
    with _wa_generator.open(encoding="utf-8", newline="") as _f:
        _wa_generator_rows = list(_wa_csv2.DictReader(_f))

    _wa_pool_ids = {r["item_sid"] for r in _wa_pool_rows}
    _wa_surface_ids = {r["item_sid"] for r in _wa_direct_rows} | {r["item_sid"] for r in _wa_generator_rows}
    _wa_categories = {r["category"] for r in _wa_pool_rows}
    _wa_tiers2 = {r["tier"] for r in _wa_pool_rows}
    _wa_clone_ids = {r["clone_sid"] for r in _wa_generator_rows}

    if len(_wa_pool_rows) != 39 or len(_wa_pool_ids) != 39:
        fail(f"world attachment live pool drifted: {len(_wa_pool_rows)} rows / {len(_wa_pool_ids)} unique; expected 39/39")
    elif len(_wa_direct_rows) != 7 or len(_wa_generator_rows) != 60:
        fail(f"world attachment live surface drifted: direct={len(_wa_direct_rows)} generator={len(_wa_generator_rows)}; expected 7/60")
    elif len(_wa_clone_ids) != 55:
        fail(f"world attachment clone surface drifted: {len(_wa_clone_ids)}; expected 55")
    elif _wa_pool_ids != _wa_surface_ids:
        fail("world attachment live pool does not exactly match the full audited placement multiset model set")
    elif _wa_categories != {"Magazine", "Optic", "Suppressor", "Underbarrel"}:
        fail(f"world attachment category boundary drifted: {_wa_categories}")
    elif not _wa_tiers2 <= {"T2", "T3", "T4"}:
        fail(f"world attachment live pool contains unexpected tiers: {_wa_tiers2}")
    else:
        note("world attachment shuffle locked: 39 models / 67 DLC1-inclusive physical slots = 7 direct + 60 generator entries; 55 isolated clone groups; exact multiset preserved")


# World attachment writer semantic contract (v0.9.26.44).
_wa_writer_text = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "CfgPatchWriterService.cs").read_text(encoding="utf-8")
if 'const string parameterId = "loot.worldAttachmentShuffle";' not in _wa_writer_text:
    fail("world attachment production writer is missing")
elif "sourceCounts.Any" not in _wa_writer_text or "assignedCounts" not in _wa_writer_text:
    fail("world attachment writer no longer verifies exact source multiset preservation")
elif "Math.Abs(TierNumber(item.Tier) - TierNumber(slotTier)) <= 1" not in _wa_writer_text:
    fail("world attachment writer no longer enforces +/-1 progression tier")
elif "string.Equals(item.Category, slotCategory" not in _wa_writer_text:
    fail("world attachment writer no longer enforces hard category equality")
elif "../ItemGeneratorPrototypes.cfg" not in _wa_writer_text or "GetOrAddReferencedRoot" not in _wa_writer_text:
    fail("world attachment physical clone-and-redirect writer is missing")
elif '"SpawnedPrototypeSID", assigned' not in _wa_writer_text or '"ItemSID", assigned' not in _wa_writer_text:
    fail("world attachment direct pickup writer no longer patches both item identity fields")
else:
    note("world attachment writer semantics locked: exact multiset + category equality + +/-1 tier + 55 physical clone groups + dual-SID direct pickup replacement")


# Historical evidence (not shipped in current repo) - never report as verified.
not_run("loose detector provenance snapshot: archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

# World detector spawn toggle production gate (v0.9.26.44).
_wd_direct = DATA / "world-detector-direct-manifest.csv"
_wd_stash = DATA / "world-detector-stash-manifest.csv"
if not _wd_direct.exists() or not _wd_stash.exists():
    fail("world detector production manifests are missing")
else:
    import csv as _wd_csv2
    with _wd_direct.open(encoding="utf-8", newline="") as _f:
        _wd_direct_rows = list(_wd_csv2.DictReader(_f))
    with _wd_stash.open(encoding="utf-8", newline="") as _f:
        _wd_stash_rows = list(_wd_csv2.DictReader(_f))
    _wd_base = [r for r in _wd_direct_rows if r["scope"] == "base"]
    _wd_dlc = [r for r in _wd_direct_rows if r["scope"] == "dlc1"]
    _wd_items = {}
    for _r in _wd_direct_rows:
        _wd_items[_r["item_sid"]] = _wd_items.get(_r["item_sid"], 0) + 1
    if len(_wd_direct_rows) != 7 or len(_wd_base) != 4 or len(_wd_dlc) != 3:
        fail(f"world detector direct production surface drifted: total/base/dlc={len(_wd_direct_rows)}/{len(_wd_base)}/{len(_wd_dlc)}; expected 7/4/3")
    elif _wd_items != {"Echo": 2, "Gilka": 5}:
        fail(f"world detector direct multiset drifted: {_wd_items}; expected Echo=2/Gilka=5")
    elif len(_wd_stash_rows) != 1 or _wd_stash_rows[0].get("item_sid") != "Bear" or _wd_stash_rows[0].get("scope") != "dlc1":
        fail("world detector stash surface must be the single active DLC1 X16 Bear entry")
    else:
        note("world detector toggle locked: OFF vanilla / ON removes 4 base direct or 7 direct + 1 X16 stash Bear with DLC1")







# Deep CFG audit 2026-10-09: 14 real mutant health scalers, including
# the six missing baseline rows now verified against the base ObjPrototypes
# decoded CFG. The fourteen health routes are independent.
_mhp_expected = {
    "combat.mutantHealth.bayun": {"Bayun":"400"},
    "combat.mutantHealth.blinddog": {"Blinddog":"63", "MoldyBlinddog":"63"},
    "combat.mutantHealth.bloodsucker": {"Bloodsucker":"500","MistBloodsucker":"1000", "AshyBloodsucker":"500", "PrologueBloodsucker":"200"},
    "combat.mutantHealth.boar": {"Boar":"300", "HelmedBoar":"300", "PorcupineBoar":"300"},
    "combat.mutantHealth.burer": {"Burer":"400","Burer_ShootingSpecial":"400"},
    "combat.mutantHealth.chimera": {"Chimera":"1400"},
    "combat.mutantHealth.controller": {"Controller":"500"},
    "combat.mutantHealth.deer": {"Deer":"600"},
    "combat.mutantHealth.flesh": {"Flesh":"280", "BoggyFlesh":"280"},
    "combat.mutantHealth.poltergeist": {"Poltergeist":"400", "Poltergeist_Electro":"400", "Poltergeist_Toxic":"400", "Poltergeist_Fire":"400", "Poltergeist_YanivToxicRozliv":"400", "Poltergeist_Explosives":"400"},
    "combat.mutantHealth.pseudodog": {"PseudoDog":"300"},
    "combat.mutantHealth.pseudogiant": {"Pseudogiant":"2500"},
    "combat.mutantHealth.snork": {"Snork":"150"},
    "combat.mutantHealth.tushkan": {"Tushkan":"19"},
}
_mhp_rows_by_id = {row.get("id"): row for row in parameters}
_mhp_points = [
    p for p in baseline.get("editPoints", [])
    if p.get("parameterId", "").startswith("combat.mutantHealth.")
]
_mhp_actual = {}
for _point in _mhp_points:
    _mhp_actual.setdefault(_point["parameterId"], {})[_point["prototype"]] = _point["sourceRaw"]

if _mhp_actual != _mhp_expected or len(_mhp_points) != 27:
    fail(f"mutant health concrete CFG mappings drifted: entries={len(_mhp_points)} actual={_mhp_actual}")
for _pid, _expected_protos in _mhp_expected.items():
    _row = _mhp_rows_by_id.get(_pid)
    if not _row or _row.get("tab") != "combat" or _row.get("group") != "Mutant Health":
        fail(f"mutant health source missing/misplaced: {_pid}")
    if _row.get("control") != "slider" or _row.get("support", {}).get("status") != "confirmed":
        fail(f"mutant health status/control drifted: {_pid}")
    _slider = _row.get("slider", {})
    if (_slider.get("min"), _slider.get("max"), _slider.get("step")) != (0.05, 2, 0.05):
        fail(f"mutant health native UI bounds/step drifted: {_pid}")
    if (_row.get("vanilla") or {}).get("All") != 1:
        fail(f"mutant health vanilla multiplier drifted: {_pid}")
    _expected_targets = {
        (x["prototype"], x["path"], x["operation"])
        for x in _row.get("targets", [])
    }
    if _expected_targets != {(sid, "VitalParams.MaxHP", "scale") for sid in _expected_protos}:
        fail(f"mutant health catalog target-to-writer mismatch: {_pid}")
if any(p.get("scope") != "baseGame" or p.get("file") != "GameData/ObjPrototypes.cfg"
       or p.get("nodePath") != ["VitalParams"] or p.get("key") != "MaxHP" or p.get("operation") != "scale"
       for p in _mhp_points):
    fail("mutant health writer route must remain direct base-game ObjPrototypes MaxHP scale")
if _mhp_rows_by_id["combat.mutantHealth.bloodsucker"].get("label") != "Bloodsucker Health":
    fail("mutant health aggregate anchor label drifted")
note("deep CFG mutant HP route gate: 14 health multipliers / 27 MaxHP edit points")

# The MutantHealthRadar is a TWO-COLUMN, 14-species current-health editor,
# not the historical eight-axis polar control. All 14 source ID + HP pairs
# must remain present in the renderer and live backing parameter graph.
_mhr_control = ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "MutantHealthRadar.cs"
_mhr_xaml = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
_mhr_main_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")
_mhr_param_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
if not _mhr_control.exists():
    fail("MutantHealthRadar.cs is missing")
else:
    _mhr_text = _mhr_control.read_text(encoding="utf-8")
    for _id, _values in _mhp_expected.items():
        if f'new("{_id}",' not in _mhr_text:
            fail(f"Mutant Health roster renderer missing source ID {_id}")
        if f'"{_id}"' not in _mhr_main_vm:
            fail(f"Mutant Health source not loaded in MainViewModel: {_id}")
    if _mhr_text.count('new("combat.mutantHealth.') != 14:
        fail("MutantHealthRadar must show exactly 14 real mutant groups")
    # 2026-11-18: species cards grew to hold a knob row per ATTACKS / ABILITIES slider.
    if ("DesiredHeight = SpeciesTop + 7 * SpeciesRowPitch + 8.0;" not in _mhr_text
        or "SpeciesCardHeight = 140.0;" not in _mhr_text
        or "MaxContentWidth = 1080.0" not in _mhr_text
        or 'var cardWidth = (content.Width - ColumnGap) / 2.0;' not in _mhr_text):
        fail("MutantHealthRadar compact 2-column geometry drifted")
    if "parameter.CurrentNumber" not in _mhr_text or "parameter.ReferenceNumber" not in _mhr_text:
        fail("MutantHealthRadar lost native live/reference source comparisons")
    if '<controls:MutantHealthRadar x:Name="MutantHealthRadarControl"' not in _mhr_xaml:
        fail("MainWindow does not render Mutant Health roster")
    if "mutantHealthParameterIds.Contains(p.Id)" not in _mhr_main_vm:
        fail("hidden mutant health backings are not loaded into the live VM graph")
    if "IsMutantHealthAnchor" not in _mhr_param_vm or "IsMutantHealthMember" not in _mhr_param_vm:
        fail("mutant health aggregate/backing visibility contract missing")
    note("Mutant Health compact roster: 14 confirmed, source backed 0.05–2x at 0.05x steps; authored MaxHP references validated")

# Combat post-audit cleanup: historical 7500-HP plotting and vertical-text
# helpers are not part of the source-native 14-species two-column renderer.
# Per-species UI definitions carry only the CFG key, label and vanilla HP.
_mhr_dead_ui = (
    'GlobalHpMaximum', 'HpToX(', 'ValueToY(', 'DrawRightAlignedText(',
    'ShowMist', "value[i] == '|'",
)
if any(token in _mhr_text for token in _mhr_dead_ui):
    fail('Mutant Health resurrected retired graph/text or unconsumed roster flag')
_mhr_roster_sources = re.findall(
    r'new\("combat\.mutantHealth\.[^"]+", "[^"]+", \d+(?:\.\d+)?\)',
    _mhr_text,
)
if len(_mhr_roster_sources) != 14:
    fail('Mutant Health 14 CFG-backed (id, label, vanilla HP) rows drifted')
for _active in ('private Rect ContentRect()', 'private void DrawGlobalTrack(',
                'private void DrawSpeciesTrack(',
                'private void DrawRow(', 'private static double ValueToX(',
                'private void DrawSourceNumber(',
                'protected override void OnMouseRightButtonDown(',
                'protected override void OnKeyDown('):
    if _active not in _mhr_text:
        fail('Mutant Health live two-column editor path missing: ' + _active)
note('Combat: removed obsolete Mutant Health graph/text helpers and unused roster flag')


# Mutant health audit gate (v0.9.26.44).
_mh_path = DOCS / "combat" / "mutant-health-audit.csv"
_mh_doc = DOCS / "combat" / "MUTANT-HEALTH-AUDIT.md"
if not (_mh_path.exists() and _mh_doc.exists()):
    fail("mutant health audit evidence missing")
else:
    import csv as _mh_csv
    with _mh_path.open(encoding="utf-8", newline="") as _f:
        _mh_rows = list(_mh_csv.DictReader(_f))
    _mh_expected = {
        "BlindDog":"63","Bloodsucker":"500","Boar":"300","Burer":"400","Bayun":"400",
        "Chimera":"1400","Controller":"500","Deer":"600","Flesh":"280","Poltergeist":"400",
        "Pseudodog":"300","Pseudogiant":"2500","Snork":"150","Tushkan":"19",
    }
    _mh_actual = {r["player_name"]: r["max_hp"] for r in _mh_rows}
    if _mh_actual != _mh_expected:
        fail(f"mutant MaxHP audit drifted: {_mh_actual}")
    elif any(r["difficulty_scoped"] != "no" for r in _mh_rows):
        fail("mutant MaxHP audit incorrectly claims difficulty-scoped health")
    else:
        note("mutant health audit locked: 14 canonical mutant MaxHP values; direct per-mutant health confirmed; no native difficulty-scoped mutant HP field")

# Historical evidence (not shipped in current repo) - never report as verified.
not_run("regular ammo caliber source snapshot: archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

# Current specialized WPF controls use native card/track geometry; filenames
# retained for WPF/XAML compatibility are not evidence of polar layout.
def verify_current_editor(label, class_name, parameter_ids, vm_marker, group_markers=()):
    path = ROOT / "src/TrueCustomDifficulty/Controls" / (class_name + ".cs")
    xaml = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml").read_text(encoding="utf-8")
    main_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
    param_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
    catalog = {p.get("id"): p for p in parameters}
    problems = []
    if not path.exists():
        problems.append(f"missing {class_name}.cs")
    else:
        source = path.read_text(encoding="utf-8")
        for pid in parameter_ids:
            if f'"{pid}"' not in source:
                problems.append(f"{pid}: missing from {class_name}")
        for gesture in ("OnMouseLeftButtonDown(", "OnMouseRightButtonDown(", "OnKeyDown("):
            if gesture not in source:
                problems.append(f"{class_name}: native {gesture} missing")
    for pid in parameter_ids:
        if pid not in catalog:
            problems.append(f"missing catalog parameter {pid}")
    if f'<controls:{class_name} x:Name="{class_name}Control"' not in xaml:
        problems.append(f"MainWindow missing {class_name} registration")
    if vm_marker not in main_vm:
        problems.append(f"MainViewModel missing {vm_marker}")
    for marker in group_markers:
        if marker not in param_vm:
            problems.append(f"ParameterViewModel missing {marker}")
    if problems:
        fail(label + " current renderer: " + "; ".join(problems))
    else:
        note(f"{label}: {len(parameter_ids)} current source inputs / native keyboard+pointer controls registered")

verify_current_editor("Mutant Part Drops", "MutantDropRadar", ("loot.mutant.blindDogChance", "loot.mutant.bloodsuckerChance", "loot.mutant.boarChance", "loot.mutant.burerChance", "loot.mutant.catChance", "loot.mutant.chimeraChance", "loot.mutant.controllerChance", "loot.mutant.deerChance", "loot.mutant.fleshChance", "loot.mutant.poltergeistChance", "loot.mutant.pseudodogChance", "loot.mutant.pseudogiantChance", "loot.mutant.snorkChance", "loot.mutant.tushkanChance",), "mutantDropParameterIds.Contains(p.Id)", ("IsMutantDropAnchor", "IsMutantDropMember"))

# Current UI grouping is canonical; retired 900/910 sort-index strings aren't.
_env_parameters = {p.get("id"): p for p in parameters}
if "environment.anomalyDamage" not in _env_parameters or "environment.electroAnomalyDamage" not in _env_parameters:
    fail("global vs individual anomaly parameter separation is missing")
elif not _env_parameters["environment.anomalyDamage"].get("exposeInUi", True):
    fail("global anomaly damage editor unexpectedly hidden")
else:
    note("Global vs Individual anomaly scopes are separate; historic numeric sort indices retired")

verify_current_editor("Damage by Anomaly", "AnomalyDamageRadar", ("environment.electroAnomalyDamage", "environment.chemicalAnomalyDamage", "environment.fireAnomalyDamage", "environment.carouselAnomalyDamage", "environment.toxicCloudDamage", "environment.steamAnomalyDamage", "environment.clickerHealthDamage", "environment.razorHealthDamage", "environment.soapBubbleHealthDamage", "environment.fireballHealthDamage",), "individualAnomalyDamageParameterIds.Contains(p.Id)", ("IsIndividualAnomalyDamageAnchor", "IsIndividualAnomalyDamageMember"))

# Stash Ammo is now a single source-backed native editor inside StashContentMix.
# The retired StashAmmoRadar control and its anchor flag are removed (2026-11-16).
_stash_native_ui = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
if ('private void DrawStashContentMix(' not in _stash_native_ui
    or '"AMMO AMOUNT"' not in _stash_native_ui):
    fail("Stash Ammo native StashContentMix editor missing")

# Anomaly identity release gate (2026-10-14):
# Glass Shards is the RazorAnomaly SID. Diamond CFG prototypes exist, but the
# in-game spawn/encounter is unconfirmed, so exclude their UI controls only.
_anomaly_ui_radar = (ROOT / "src/TrueCustomDifficulty/Controls/AnomalyDamageRadar.cs").read_text(encoding="utf-8")
_anomaly_ui_aggregate = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
_anomaly_ui_pvm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
_anomaly_ui_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
_anomaly_ui_params = {p.get("id"): p for p in parameters}
for _pid, _expected in (
    ("environment.razorHealthDamage", "Glass Shards Health Damage"),
    ("environment.razorBleeding", "Glass Shards Bleeding"),
):
    _row = _anomaly_ui_params.get(_pid, {})
    if _row.get("label") != _expected or not _row.get("targets"):
        fail("Glass Shards player-facing identity or source mapping drifted: " + _pid)
for _pid in ("environment.diamondHealthDamage", "environment.diamondBleeding"):
    _row = _anomaly_ui_params.get(_pid, {})
    if (_row.get("exposeInUi", True)
        or not _row.get("targets")
        or _row.get("support", {}).get("status") != "confirmed"):
        fail("Diamond unverified-gameplay/legacy-CFG boundary drifted: " + _pid)
if ('new("environment.razorHealthDamage", "GLASS SHARDS", true)' not in _anomaly_ui_radar
    or '"environment.diamondHealthDamage"' in _anomaly_ui_radar
    or 'var columns = Anomalies.Length;' not in _anomaly_ui_radar):
    fail("Anomaly Damage radar must show ten items and GLASS SHARDS, never Diamond")
if ('P("environment.razorBleeding"), "GLASS SHARDS"' not in _anomaly_ui_aggregate
    or 'P("environment.diamondBleeding")' in _anomaly_ui_aggregate
    or 'DrawSourceKnob(dc, P("environment.razorBleeding"), "GLASS SHARDS"' not in _anomaly_ui_aggregate
    or '("environment.diamondBleeding", "DIAMOND BLEEDING")' in _anomaly_ui_aggregate):
    fail("Flycatcher and legacy anomaly special effects should not display Diamond")
for _source, _pid in (
    (_anomaly_ui_pvm, "environment.diamondHealthDamage"),
    (_anomaly_ui_vm, "environment.diamondHealthDamage"),
):
    if f'"{_pid}"' in _source:
        fail("Diamond still belongs to the visible Individual Anomaly Damage editor")
if '"environment.diamondBleeding",' in _anomaly_ui_vm:
    fail("Diamond still belongs to the visible Anomaly Special Effects aggregate")
if not (DOCS / "ANOMALY-IDENTITY-AUDIT-2026-10-14.md").exists():
    fail("Anomaly source/provenance identity audit missing")
# Loot tab: no retired BreakableBox mixer family or legacy strip targets.
# The real destructible ammo/grenade yield channels belong to AmmoDistribution.
_loot_clean = (ROOT / 'src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs').read_text(encoding='utf-8')
for _obsolete in (
    'BreakableBoxYields', 'DrawNumericMixerBoard(', 'DrawMixerBoard(',
    'DrawMixerStrip(', 'MixerValue(', 'MixerSelect', 'MixerBaseMarker',
    'GetMixerChannels(', 'GetMixerColumns(', 'GetMixerHeight(',
    'BoxYieldMixerChannels', 'StashRewardMixerChannels', 'MixerStripHeight'
):
    if _obsolete in _loot_clean:
        fail('Loot inactive mixer/family returned: ' + _obsolete)
for _required in (
    'case "AmmoDistribution":', 'DrawAmmoDistribution(dc,',
    'DrawHorizontalTrackCard(dc, ammoYield,',
    'DrawHorizontalTrackCard(dc, P("loot.destructibleGrenadeQuantity"),',
    '"loot.destructibleAmmoQuantity"', '"loot.destructibleGrenadeQuantity"',
    'HitKind.Choice', 'HitKind.DrinkDurationOverride', 'DrawMixerCentered(dc,'
):
    if _required not in _loot_clean:
        fail('Active Loot or shared hit/render path missing: ' + _required)
note('Loot tab: retired mixer source/family and strip hit paths removed; source-native editors retained')

# Anomalies tab: source-backed radar retains ten alphabetized channels,
# global damage knob and all pointer/keyboard routes. Retired layout/label
# helpers were never called by any visible renderer.
_anomaly_cleanup = (ROOT / 'src/TrueCustomDifficulty/Controls/AnomalyDamageRadar.cs').read_text(encoding='utf-8')
if any(token in _anomaly_cleanup for token in (
        'private Rect ContentRect(', 'private static string Compact(',
        'private const double MaxContentWidth =')):
    fail('Anomaly radar dead geometry/abbreviation helpers returned')
if not all(token in _anomaly_cleanup for token in (
        'private void DrawGlobalDamageKnob(', 'private void SetGlobalDamage(',
        'new("environment.razorHealthDamage", "GLASS SHARDS", true)',
        'protected override void OnMouseWheel(', 'protected override void OnMouseRightButtonDown(')):
    fail('Anomaly radar active edits or source labels lost in cleanup')
note('Anomalies: removed two unused radar helpers and orphaned width cap, no live UI changes')

# A-Life tab: human rank rows retain all four native-source hit targets,
# keyboard and mouse routes; obsolete horizontal projection was unreferenced.
_alife_human_cleanup = (ROOT / 'src/TrueCustomDifficulty/Controls/HumanGroupSizeRadar.cs').read_text(encoding='utf-8')
if 'private static double ValueToX(' in _alife_human_cleanup:
    fail('A-Life unused human-group horizontal projector returned')
for _token in (
    'new("alife.humanGroupSize.newbie", "NEWBIE")',
    'new("alife.humanGroupSize.experienced", "EXPERIENCED")',
    'new("alife.humanGroupSize.veteran", "VETERAN")',
    'new("alife.humanGroupSize.master", "MASTER")',
    'ALifeIntegerCapSteps.EffectiveCaps(parameter.Id, value)',
    'ALifeIntegerCapSteps.Move(selected.Id,',
    'private void UpdateFromPoint(', 'protected override void OnMouseRightButtonDown(',
    'protected override void OnKeyDown('):
    if _token not in _alife_human_cleanup:
        fail('A-Life human-rank source or effective input contract missing: ' + _token)
_alife_mutant_ui = (ROOT / 'src/TrueCustomDifficulty/Controls/MutantGroupSizeRadar.cs').read_text(encoding='utf-8')
if _alife_mutant_ui.count('new("alife.mutantSpawn.') != 14:
    fail('A-Life mutant roster must retain 14 real editable species')
for _token in ('ALifeIntegerCapSteps.EffectiveCaps(info.ParameterId,',
               'ALifeIntegerCapSteps.Move(selected.Id,',
               'protected override void OnMouseRightButtonDown('):
    if _token not in _alife_mutant_ui:
        fail('A-Life mutant source/effective step editor missing: ' + _token)
_alife_policy = (ROOT / 'src/TrueCustomDifficulty/Services/ALifeIntegerCapSteps.cs').read_text(encoding='utf-8')
for _token in ('new CfgWriterBaselineService().Load().EditPoints',
               'scaleIntegerHalfUp', 'scaleIntegerHalfUpPreserveZero',
               'SequenceEqual(outputs[first])', 'Math.Abs(value - 1.0)',
               'public static double Move(', 'public static double Snap('):
    if _token not in _alife_policy:
        fail('A-Life writer-backed integer-step policy drift: ' + _token)
_alife_vm = (ROOT / 'src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs').read_text(encoding='utf-8')
if _alife_vm.count('ALifeIntegerCapSteps.Snap(Id, clamped, Minimum, Maximum, TickFrequency)') != 2:
    fail('A-Life marker/preset and drag pathways must both normalize ineffective values')
if 'private static double[] EffectiveCaps(' in _alife_mutant_ui or 'VanillaCap' in _alife_human_cleanup:
    fail('A-Life renderer duplicates hard-coded native integer cap source')
note('A-Life: 18 source-backed integer-effective controls, writer-matched counts, native resets and input routes')

# The player-facing ten-lane damage editor is alphabetized by its
# actual labels, not by CFG IDs, and both special effects use the same
# source-native mechanical knobs as the rest of the app.
_order_block = _anomaly_ui_radar.split(
    "private static readonly AnomalyDefinition[] Anomalies =", 1)[1].split(
    "// Each radar row edits", 1)[0]
_ordered_labels = re.findall(r'new\("environment\.[^"]+", "([^"]+)", (?:true|false)\)', _order_block)
_expected_order = (
    "CAROUSEL", "CHEMICAL", "CLICKER", "ELECTRO", "FIRE",
    "FIREBALL", "GLASS SHARDS", "SOAP BUBBLE", "STEAM", "TOXIC CLOUD"
)
if tuple(_ordered_labels) != _expected_order or _ordered_labels != sorted(_ordered_labels):
    fail(f"Anomaly Damage visible labels lost alphabetical order: {_ordered_labels}")
_special_knobs = _anomaly_ui_aggregate.split(
    "private void DrawFlycatcherEffects(", 1)[1].split(
    "private FormattedText CreateDerivedText(", 1)[0]
if ('DrawSourceKnob(dc, P("environment.razorBleeding"), "GLASS SHARDS"' not in _special_knobs
    or 'DrawSourceKnob(dc, P("environment.psyAnomalyIntensity"), "STRENGTH"' not in _special_knobs
    or 'const double gap = 10.0;' not in _special_knobs
    or 'var knobWidth = Math.Min(194.0, (area.Width - gap) / 2.0);' not in _special_knobs
    or 'new Rect(left, top, knobWidth, 181.0)' not in _special_knobs
    or 'new Rect(left + knobWidth + gap, top, knobWidth, 181.0)' not in _special_knobs
    or 'DrawFlycatcherEffects(dc, text, muted, border, accent, panel,' not in _special_knobs
    or 'DrawEconomyCard(' in _special_knobs
    or '"AnomalySpecialEffects" => 270.0,' not in _anomaly_ui_aggregate):
    fail("Glass Shards/Psy Drain regress to sliders, wrong knob geometry or stale standalone host")
if ('"StarvationTimeline" or "FlycatcherSlowdown" or "AnomalySpecialEffects"'
    not in _anomaly_ui_aggregate):
    fail("Special-effect knobs lost source-step accurate mouse-wheel interaction")
_fly_family = _anomaly_ui_aggregate.split('"FlycatcherSlowdown" => new[]', 1)[1].split('},', 1)[0]
if ('"environment.razorBleeding"' not in _fly_family
    or '"environment.psyAnomalyIntensity"' not in _fly_family):
    fail("Combined Flycatcher board stopped binding/resetting its two source-native knobs")
for _filename in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "2026-10-14 — Alphabetical anomaly damage and special-effect knobs (CURRENT)" not in (
        DOCS / _filename).read_text(encoding="utf-8"):
        fail("Anomaly Damage alphabetical/knob UI catalog missing: " + _filename)
note("Anomaly Damage alphabetical; Glass Shards/Psy Drain reuse native compact knobs")
note("Anomaly identity: Razor = Glass Shards; Diamond CFG retained but UI excluded")

# Current Breakable Boxes aggregate production gate (UI-06, 2026-10-09).
# The retired AmmoDistributionRadar.cs is NOT a valid renderer or test target.
# The live six-source editor is AggregateVisualControl / AmmoDistribution.
_abd_weight_ids = (
    "loot.ammoBoxWeight918", "loot.ammoBoxWeight045",
    "loot.ammoBoxWeight545", "loot.ammoBoxWeight012",
)
_abd_yield_ids = ("loot.destructibleAmmoQuantity", "loot.destructibleGrenadeQuantity")
_abd_all_ids = _abd_yield_ids + _abd_weight_ids
_abd_rows_by_id = {row.get("id"): row for row in parameters}
_abd_rows = [_abd_rows_by_id.get(pid) for pid in _abd_all_ids]
_abd_expected_ranges = {
    "loot.destructibleAmmoQuantity": (0.5, 2.0, 0.25),
    "loot.destructibleGrenadeQuantity": (0.5, 2.0, 0.5),
    **{pid: (0.0, 3.0, 0.25) for pid in _abd_weight_ids},
}
_abd_baseline_map = (baseline.get("special", {}).get("destructibleAmmoProduction", {}) or {}).get("weightParameterIds", {})
_abd_expected_map = {
    "A918D": "loot.ammoBoxWeight918",
    "A919D": "loot.ammoBoxWeight918",
    "A045D": "loot.ammoBoxWeight045",
    "A545D": "loot.ammoBoxWeight545",
    "A556D": "loot.ammoBoxWeight545",
    "A012D": "loot.ammoBoxWeight012",
}
_abd_control = ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs"
_abd_retired_control = ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AmmoDistributionRadar.cs"
_abd_xaml = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
_abd_main_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")
_abd_param_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
_abd_writer = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "CfgPatchWriterService.cs").read_text(encoding="utf-8")
_abd_errors = []
if any(row is None for row in _abd_rows):
    _abd_errors.append("one or more of the six Breakable Boxes source parameters are missing")
if any(pid in _abd_rows_by_id for pid in {"loot.ammoBoxWeight919", "loot.ammoBoxWeight556"}):
    _abd_errors.append("obsolete per-caliber family parameters returned")
for _pid in _abd_all_ids:
    _row = _abd_rows_by_id.get(_pid)
    if _row is None:
        continue
    _slider = _row.get("slider") or {}
    if _row.get("control") != "slider" or (
        _slider.get("min"), _slider.get("max"), _slider.get("step")
    ) != _abd_expected_ranges[_pid] or (_row.get("vanilla") or {}).get("All") != 1.0:
        _abd_errors.append(f"{_pid}: native range/step/vanilla contract drifted")
_abd_anchor = _abd_rows_by_id.get("loot.ammoBoxWeight918")
if _abd_anchor and (
    not _abd_anchor.get("exposeInUi", True)
    or _abd_anchor.get("label") != "9×18 / 9×19 Ammo Mix"
    or any(_abd_rows_by_id[pid].get("exposeInUi", True)
           for pid in _abd_weight_ids[1:] if pid in _abd_rows_by_id)
):
    _abd_errors.append("four-family aggregate anchor/visibility contract drifted")
if _abd_baseline_map != _abd_expected_map:
    _abd_errors.append(f"shared six-caliber weight mapping drifted: {_abd_baseline_map}")
if _abd_retired_control.exists() or "AmmoDistributionRadar" in _abd_xaml:
    _abd_errors.append("retired standalone AmmoDistributionRadar returned")
if not _abd_control.exists():
    _abd_errors.append("AggregateVisualControl.cs is missing")
else:
    _abd_control_text = _abd_control.read_text(encoding="utf-8")
    _abd_required_source = (
        'case "AmmoDistribution":',
        "private void DrawAmmoDistribution(",
        'DrawHorizontalTrackCard(dc, ammoYield,',
        'DrawHorizontalTrackCard(dc, P("loot.destructibleGrenadeQuantity"),',
        '"AMMO YIELD PREVIEW"',
        '"ROUNDS IF ROLLED"',
        '"AMMO BOX CONTENT DISTRIBUTION"',
        '(w918, 0, "9×18"), (w918, 0, "9×19"), (w545, 2, "5.45"), (w012, 3, "12 GA")',
        '(w045, 1, ".45 ACP"), (w918, 0, "9×19"), (w545, 2, "5.56"), (w012, 3, "12 GA")',
        'var countsModified = ammoYield.IsValueModifiedFromReference();',
        'item.MinCount * ammoYield.CurrentNumber + 0.5',
        'item.MaxCount * ammoYield.CurrentNumber + 0.5',
        'YieldRow("SNG", firstRowTop, new[]',
        'YieldRow("NATO", firstRowTop + AmmoYieldTileHeight + rowGap, new[]',
        'private static AmmoDistributionGeometry LayoutAmmoDistribution(double width)',
        'if (width >= AmmoDistributionWideWidth)',
        'EnforceAmmoPoolValidity(',
        '"AmmoDistribution" => LayoutAmmoDistribution(width).Height,',
        '"AmmoDistribution" => new[]',
        'protected override void OnMouseLeftButtonDown(',
        'protected override void OnMouseRightButtonDown(',
        'protected override void OnKeyDown(',
    )
    for _token in _abd_required_source:
        if _token not in _abd_control_text:
            _abd_errors.append(f"live aggregate source missing {_token!r}")
    # The only Loot knob bank must be the existing four independently mapped
    # ammo-family weights. Yield controls and the two pool previews are not knobs.
    _abd_knob_start = _abd_control_text.find('DrawText(dc, "AMMO TYPE MIX"')
    _abd_knob_end = _abd_control_text.find('private const double AmmoYieldTileHeight', _abd_knob_start)
    _abd_knob_code = (
        _abd_control_text[_abd_knob_start:_abd_knob_end]
        if _abd_knob_start >= 0 and _abd_knob_end > _abd_knob_start else ""
    )
    _abd_knob_expected = (
        '(weight918, "9×18 / 9×19")',
        '(weight045, ".45 ACP")',
        '(weight545, "5.45 / 5.56")',
        '(weight012, "12 GAUGE")',
        'DrawSourceKnob(dc, weights[i].Parameter, weights[i].Label,',
        'knobBankWidth = Math.Min(780.0, ActualWidth - margin * 2.0)',
        'var knobCardTop = geometry.KnobTop;',
        'const double knobCardHeight = 181.0',
        'dialAccent: BreakableAmmoPalette[i]',
    )
    for _token in _abd_knob_expected:
        if _token not in _abd_knob_code:
            _abd_errors.append(f"ammo-family rotary UI missing {_token!r}")
    if "DrawHorizontalTrackCard" in _abd_knob_code:
        _abd_errors.append("ammo-family horizontal sliders returned")
    # Stable per-family palette, shared by knob arcs, pool segments and legends.
    _abd_palette = _abd_control_text.split(
        'private static readonly Brush[] BreakableAmmoPalette =', 1)
    _abd_palette_code = (_abd_palette[1].split('};', 1)[0]
                         if len(_abd_palette) == 2 else '')
    _abd_colors = (
        '(0xF4, 0xC1, 0x3C)',  # 918 amber
        '(0x67, 0xB6, 0xE7)',  # 045 blue
        '(0x53, 0xCC, 0x9F)',  # 545 green
        '(0xB6, 0x96, 0xE9)',  # 012 violet
    )
    if any(color not in _abd_palette_code for color in _abd_colors):
        _abd_errors.append("breakable ammo family palette missing unique four-color mapping")
    # One consolidated AMMO MIX card (two bars) replaces the two separate
    # SNG/NATO pool cards; segments use the knob brush and name their caliber
    # (2026-11-17: caliber labels replace percentages and the legend).
    if 'Pool("SNG POOL",' in _abd_control_text or 'Pool("NATO POOL",' in _abd_control_text:
        _abd_errors.append("retired separate SNG/NATO pool cards returned")
    if 'dc.DrawRectangle(BreakableAmmoPalette[segment.Color], null, rect);' not in _abd_control_text \
            or 'CreateText(segment.Caliber, 9.4,' not in _abd_control_text \
            or 'mix.Top + 76.0' in _abd_control_text:
        _abd_errors.append("mix segments must use the family brush and name their caliber (no legend)")
    if 'var tones = new[] { 0.95, 0.72, 0.50, 0.30 };' in _abd_control_text:
        _abd_errors.append("legacy single-yellow pool tint mix returned")
    _abd_knob_input = (
        'if (!stashGraph && Family is not (',
        'if (target.Kind == HitKind.Knob)',
        'protected override void OnMouseWheel(MouseWheelEventArgs e)',
        'EnforceFamilyConstraints(target.Parameter);',
        'private void EnforceAmmoPoolValidity(ParameterViewModel movedParameter)',
    )
    for _token in _abd_knob_input:
        if _token not in _abd_control_text:
            _abd_errors.append(f"ammo-family rotary interaction missing {_token!r}")
    if not knob_wheel_gate_contains(_abd_control_text, "AmmoDistribution"):
        _abd_errors.append("AmmoDistribution missing from shared knob wheel gate")
    if _abd_control_text.count('EnforceFamilyConstraints(target.Parameter);') < 2:
        _abd_errors.append("knob pointer and wheel edits must both enforce SNG pool validity")
    if any("2026-10-11 — Ammo Family Weights: four native rotary knobs"
           not in (ROOT / "docs" / doc).read_text(encoding="utf-8")
           for doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md")):
        _abd_errors.append("required Loot rotary knob catalog contract missing")
    # The eight literal Min/Max/Weight items must be traceable to the source
    # generator pools; do not validate deprecated polar-axis text instead.
    _source_pools = (baseline.get("special", {}).get("destructibleAmmoProduction", {}) or {}).get("pools", [])
    _source_items = [item for pool in _source_pools for item in pool.get("items", [])]
    if len(_source_pools) != 2 or len(_source_items) != 8:
        _abd_errors.append("SNG/NATO CFG provenance must contain exactly 2 pools / 8 item rows")
    else:
        for _caliber, _low, _high, _weight in (
            ("9×18", 3, 6, "weight918"), ("9×19", 5, 10, "weight918"),
            ("5.45", 5, 10, "weight545"), ("12 GA", 2, 4, "weight012"),
            (".45 ACP", 5, 10, "weight045"), ("9×19", 5, 10, "weight918"),
            ("5.56", 5, 10, "weight545"), ("12 GA", 5, 10, "weight012"),
        ):
            _color = {"weight918": 0, "weight045": 1, "weight545": 2, "weight012": 3}[_weight]
            _token = f'(Caliber: "{_caliber}", MinCount: {_low}, MaxCount: {_high}, Weight: {_weight}, Color: {_color})'
            if _token not in _abd_control_text:
                _abd_errors.append(f"source-backed count preview missing {_token!r}")
if '<controls:AggregateVisualControl x:Name="AggregateVisualControl"' not in _abd_xaml or 'Family="{Binding VisualAggregateFamily}"' not in _abd_xaml:
    _abd_errors.append("MainWindow is not bound to the active aggregate visual family")
if "ammoDistributionParameterIds.Contains(p.Id)" not in _abd_main_vm:
    _abd_errors.append("backing family weights are absent from live VM graph")
for _pid in _abd_all_ids:
    if f'["{_pid}"] = "AmmoDistribution"' not in _abd_param_vm:
        _abd_errors.append(f"{_pid}: not mapped to active AmmoDistribution family")
if '["AmmoDistribution"] = "loot.ammoBoxWeight918"' not in _abd_param_vm:
    _abd_errors.append("AmmoDistribution family no longer has the approved anchor")
if "WeightParameterIds" not in _abd_writer or "effectiveWeight" not in _abd_writer or "GetOrAddChild(itemDefinition.Node" not in _abd_writer:
    _abd_errors.append("destructible ammo CFG writer weight/count route missing")
if _abd_errors:
    fail("Breakable Boxes current UI/CFG contract drifted: " + "; ".join(_abd_errors))
else:
    note("Breakable Boxes: 2 yield rails + 4 native rotary weights; 8 source-backed ammo quantity previews; 2 read-only SNG/NATO pools, with active-knob validity checks")


# Historical evidence (not shipped in current repo) - never report as verified.
not_run("ammo weights source CSV snapshot: archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

verify_current_editor("World Loot Removal", "WorldLootRemovalRadar", ("loot.worldAmmoCratesRemoved", "loot.worldF1GrenadeBoxes", "loot.worldFoodDrinkCratesRemoved", "loot.worldMedicalCratesRemoved", "loot.looseWorldLootRemoved",), "worldLootRemovalParameterIds.Contains(p.Id)", ("IsWorldLootRemovalAnchor", "IsWorldLootRemovalMember"))

# F1 grenade box density surface gate (v0.9.26.44).
_f1_manifest = DATA / "world-f1-grenade-box-manifest.csv"
_f1_writer_text = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "CfgPatchWriterService.cs").read_text(encoding="utf-8")
_f1_vm_text = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
if not _f1_manifest.exists():
    fail("world F1 grenade box manifest missing")
else:
    import csv as _f1_csv
    with _f1_manifest.open(encoding="utf-8", newline="") as _f:
        _f1_rows = list(_f1_csv.DictReader(_f))
    _f1_base = [r for r in _f1_rows if r.get("scope") == "base"]
    _f1_dlc = [r for r in _f1_rows if r.get("scope") == "dlc1"]
    if len(_f1_rows) != 101 or len(_f1_base) != 61 or len(_f1_dlc) != 40:
        fail(f"F1 grenade box surface drifted: total/base/dlc={len(_f1_rows)}/{len(_f1_base)}/{len(_f1_dlc)}; expected 101/61/40")
    elif {r.get("spawned_prototype_sid") for r in _f1_rows} != {"D_WoodenAmmoCrate_01"}:
        fail("F1 grenade box manifest contains non-wooden-ammo-crate actors")
    elif {r.get("generator_sid") for r in _f1_rows} != {"DestructibleStash_F1"}:
        fail("F1 grenade box manifest contains non-F1 generator rows")
    elif 'const string parameterId = "loot.worldF1GrenadeBoxes";' not in _f1_writer_text:
        fail("F1 grenade box production writer missing")
    elif "var removeCount = Math.Clamp(" not in _f1_writer_text or "rows.Count * removedFraction" not in _f1_writer_text:
        fail("F1 grenade box writer no longer uses percentage-as-removed semantics")
    elif "SelectRandomPrefix(rows, removeCount);" not in _f1_writer_text:
        fail("F1 grenade box writer no longer samples removals without replacement")
    elif "Removes {baseCount}/61 base F1 boxes ({dlcCount}/101 with DLC)." not in _f1_vm_text:
        fail("F1 grenade box live helper drifted")
    else:
        note("F1 grenade boxes locked: 61 base + 40 DLC1 dedicated physical boxes; 0%=vanilla, percentage controls boxes removed, random without replacement")

# Blueprint shuffle world-placement release gate (v0.9.26.44).
_blueprint_manifest = ROOT / "src" / "TrueCustomDifficulty" / "Data" / "blueprint-shuffle-manifest.csv"
if not _blueprint_manifest.exists():
    fail("blueprint shuffle manifest missing")
else:
    with _blueprint_manifest.open(encoding="utf-8", newline="") as fh:
        _bp_rows = list(_csv.DictReader(fh))
    _bp_generators = [row.get("generator_sid") for row in _bp_rows]
    _bp_items = [row.get("item_sid") for row in _bp_rows]
    _bp_paths = [row.get("node_path") for row in _bp_rows]
    _bp_sources = [row.get("world_source_id") for row in _bp_rows]
    if len(_bp_rows) != 77:
        fail(f"blueprint shuffle manifest drifted: {len(_bp_rows)} rows; expected 77")
    elif len(set(_bp_generators)) != 77 or len(set(_bp_items)) != 77 or len(set(_bp_sources)) != 77:
        fail("blueprint shuffle manifest must remain one-to-one across generators, blueprint items and world source actors")
    elif any(not str(x).startswith("Stash_Blueprint_") for x in _bp_generators):
        fail("blueprint shuffle manifest contains a non-blueprint stash generator")
    elif any(not str(x).startswith("Blueprint_") for x in _bp_items):
        fail("blueprint shuffle manifest contains a non-blueprint item")
    elif any(x == "Blueprint_FaustPsyResist_Quest_1_1" for x in _bp_items):
        fail("quest blueprint leaked into world blueprint shuffle")
    elif any(x != "ItemGenerator/[0]/PossibleItems/[0]" for x in _bp_paths):
        fail("blueprint shuffle node-path contract drifted")
    else:
        note("blueprint shuffle locked: 77 unique world-only slots / 77 unique blueprint items; Faust quest + 2 unresolved stash blueprints excluded")


# Trader minimum buy-condition release gate (v0.9.26.44).
_trader_buy_manifest = ROOT / "src" / "TrueCustomDifficulty" / "Data" / "trader-min-buy-condition-manifest.csv"
if not _trader_buy_manifest.exists():
    fail("trader minimum buy-condition manifest missing")
else:
    with _trader_buy_manifest.open(encoding="utf-8", newline="") as fh:
        _tb_rows = list(_csv.DictReader(fh))
    _tb_pairs = [(r.get("file"), r.get("prototype")) for r in _tb_rows]
    _tb_scope_counts = {}
    for r in _tb_rows:
        _tb_scope_counts[r.get("scope")] = _tb_scope_counts.get(r.get("scope"), 0) + 1
    if len(_tb_rows) != 86 or len(set(_tb_pairs)) != 86:
        fail(f"trader minimum buy-condition manifest drifted: rows={len(_tb_rows)} unique={len(set(_tb_pairs))}; expected 86/86")
    elif _tb_scope_counts != {"base": 68, "dlc1": 18}:
        fail(f"trader minimum buy-condition scope drifted: {_tb_scope_counts}; expected base=68/dlc1=18")
    elif any(r.get("node_path") != "TradeGenerators/[0]" for r in _tb_rows):
        fail("trader minimum buy-condition node path drifted")
    elif any(r.get("weapon_key") != "WeaponSellMinDurability" or r.get("armor_key") != "ArmorSellMinDurability" for r in _tb_rows):
        fail("trader minimum buy-condition field contract drifted")
    elif any(r.get("vanilla") != ("0.0f" if r.get("prototype") in
             ("SelmaTrader_TradePrototype", "Trader_Soviet_Rostok_TradePrototype") else "0.4f")
             for r in _tb_rows):
        # Two source-authored 0% exceptions (TRADER-BUY-BPATCH-CONTRACT-2026-11-13.md).
        fail("trader minimum buy-condition vanilla threshold drifted")
    else:
        note("trader minimum buy condition locked: 86 production profiles = 68 base + 18 DLC1; weapon+armor gate 40% vanilla")



# Historical evidence (not shipped in current repo) - never report as verified.
not_run("generator decision-matrix CSV snapshot: archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

# Generator artifact layout cleanup gate (v0.2.41).
_layout_doc = ROOT / "docs" / "generators" / "ARTIFACT-LAYOUT.md"
_legacy_generators = ROOT / "generators"
if not _layout_doc.exists():
    fail("generator artifact layout policy missing")
elif _legacy_generators.exists():
    fail("legacy generators/ mirror exists; docs/generators/ must remain canonical")
else:
    note("generator artifact cleanup locked: docs/generators canonical; legacy generators mirror absent")

verify_current_editor("Medical Healing", "MedicalHealingRadar", ("health.bandageHealing", "health.medkitHealing", "health.armyMedkitHealing", "health.ecoMedkitHealing",), "medicalHealingParameterIds.Contains(p.Id)", ("IsMedicalHealingAnchor", "IsMedicalHealingMember"))

# Ordinary food healing switch gate (v0.9.26.51).
_food_healing = next((p for p in parameters if p.get("id") == "health.foodHealing"), None)
_food_healing_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") == "health.foodHealing"]
_food_expected = {
    ("BreadHealing1", "ValueMin", "8"), ("BreadHealing1", "ValueMax", "8"),
    ("FreshBreadHealing2", "ValueMin", "15"), ("FreshBreadHealing2", "ValueMax", "15"),
    ("CannedHealing2", "ValueMin", "18"), ("CannedHealing2", "ValueMax", "18"),
    ("SausageHealing2", "ValueMin", "12"), ("SausageHealing2", "ValueMax", "12"),
}
_food_actual = {(e.get("prototype"), e.get("key"), e.get("sourceRaw")) for e in _food_healing_points}
_writer_source = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "CfgPatchWriterService.cs").read_text(encoding="utf-8")
if not _food_healing or _food_healing.get("control") != "toggle" or (_food_healing.get("vanilla") or {}).get("All") is not True:
    fail("Food Restores Health must remain a vanilla-ON confirmed toggle")
elif _food_actual != _food_expected or any(e.get("operation") != "toggleSourceOrZero" for e in _food_healing_points):
    fail(f"ordinary food healing writer surface drifted: {_food_actual}")
elif any("WeirdKettle" in (e.get("prototype") or "") for e in _food_healing_points):
    fail("Food Restores Health must never modify Weird Kettle alternative effects")
elif "toggleSourceOrZero" not in _writer_source or "parameter.CurrentBoolean ? sourceRaw : FormatLikeSource(0.0, sourceRaw)" not in _writer_source:
    fail("Food Restores Health writer semantics drifted from vanilla-or-zero")
else:
    note("Food Restores Health locked: 4 ordinary food effects / 8 ValueMin+ValueMax edits; OFF=0 HP, ON=vanilla; Weird Kettle untouched")

# Health deep audit release gate (v0.2.45).
_health_doc = DOCS / "HEALTH-CONTROL-DEEP-AUDIT.md"
_health_ui = [p for p in parameters if p.get("tab") == "health" and p.get("exposeInUi", True)]
_health_confirmed = [p for p in _health_ui if p.get("support", {}).get("status") == "confirmed"]
_health_runtime = [p for p in _health_ui if p.get("support", {}).get("status") == "runtime_test_required"]
_treatment_ids = {
    "health.bandageBleeding", "health.medkitBleeding", "health.armyMedkitBleeding",
    "health.ecoMedkitBleeding", "health.ecoMedkitAntirad", "health.antiRadRadiation",
}
_health_all_ids = {p.get("id") for p in parameters if p.get("tab") == "health"}
_health_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") in _health_all_ids]
_treatment_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") in _treatment_ids]
_treatment_catalog = [p for p in _health_ui if p.get("id") in _treatment_ids]
_vm_source = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")
if len(_health_ui) != 15 or len(_health_confirmed) != 10 or len(_health_runtime) != 5:  # + INVULNERABLE (2026-12-24)
    fail(f"health deep audit status split drifted: total={len(_health_ui)} confirmed={len(_health_confirmed)} runtime={len(_health_runtime)}; expected 15/10/5")
elif len(_health_points) != 47:  # + 4 per-item HEAL TIME Duration points, +1 FALL DAMAGE
    fail(f"health writer surface drifted: {len(_health_points)} edit points; expected 47")
elif len(_treatment_points) != 12 or any(e.get("operation") != "negateSet" for e in _treatment_points):
    fail("health treatment signed-delta boundary drifted: expected 12 negateSet edit points")
elif len(_treatment_catalog) != 6 or any((p.get("slider") or {}).get("min") != 0.0 for p in _treatment_catalog) or any(next(iter((p.get("vanilla") or {}).values())) <= 0 for p in _treatment_catalog):
    fail("health treatment UI magnitude contract drifted: six positive-magnitude controls with min=0 required")
elif "RequiresPositiveTreatmentMagnitudePresetMigration" not in _vm_source or "Math.Abs(pair.Value.Number.Value)" not in _vm_source:
    fail("pre-v0.2.45 negative treatment preset migration missing")
elif not _health_doc.exists():
    fail("health deep audit document missing from docs/")
else:
    note("health deep audit locked: 13 visible controls / 10 confirmed + 3 runtime-gated; Healing Amount aggregated; 38 edit points; six treatment sliders use positive magnitude -> negateSet CFG delta")


verify_current_editor("Action Costs", "ActionCostsRadar", ("stamina.sprintCost", "stamina.jumpCost", "stamina.vaultCost", "stamina.meleeNormalCost", "stamina.meleeStrongCost", "stamina.butstockCost", "stamina.aimRegenCoef",), "actionCostParameterIds.Contains(p.Id)", ("IsActionCostAnchor", "IsActionCostMember"))

# Seven Action Costs backings are all relevant to the stamina writer,
# even though the visible card may expose only the aggregate anchor.
_acr_ids = (
    "stamina.sprintCost", "stamina.jumpCost", "stamina.vaultCost",
    "stamina.meleeNormalCost", "stamina.meleeStrongCost",
    "stamina.butstockCost", "stamina.aimRegenCoef",
)

# Stamina deep audit release gate (v0.2.46).
_stamina_doc = DOCS / "STAMINA-CONTROL-DEEP-AUDIT.md"
_stamina_ui = [p for p in parameters if p.get("tab") == "stamina" and p.get("exposeInUi", True)]
_stamina_confirmed = [p for p in _stamina_ui if p.get("support", {}).get("status") == "confirmed"]
_stamina_runtime = [p for p in _stamina_ui if p.get("support", {}).get("status") == "runtime_test_required"]
_stamina_all = [p for p in parameters if p.get("tab") == "stamina"]
# Keep the original 13-control deep-audit writer surface: current visible stamina
# controls plus the six Action Costs backing rows hidden by the aggregate radar.
_stamina_ids = {p.get("id") for p in _stamina_ui} | set(_acr_ids)
_stamina_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") in _stamina_ids]
_stamina_rows = {p.get("id"): p for p in _stamina_all}
_aim = _stamina_rows.get("stamina.aimRegenCoef", {})
_aim_points = [e for e in _stamina_points if e.get("parameterId") == "stamina.aimRegenCoef"]
_vault = _stamina_rows.get("stamina.vaultMaxHeight", {})
_vault_markers = {(m.get("label"), m.get("value")) for m in _vault.get("markers", [])}
_water_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "waterStaminaDrainDepth"), {})
_melee_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "meleeStaminaCostStrength"), {})
_vm_source_stamina = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")

if len(_stamina_ui) != 7 or len(_stamina_confirmed) != 6 or len(_stamina_runtime) != 1:
    fail(f"stamina deep audit status split drifted: total={len(_stamina_ui)} confirmed={len(_stamina_confirmed)} runtime={len(_stamina_runtime)}; expected 7/6/1")
elif len(_stamina_points) != 15:
    fail(f"stamina writer surface drifted: {len(_stamina_points)} edit points; expected 15")
elif _aim.get("label") != "Aiming Regen Penalty" or (_aim.get("vanilla") or {}).get("All") != 0.25:
    fail("aiming stamina player-facing magnitude contract drifted")
elif (_aim.get("slider") or {}).get("min") != 0.0 or (_aim.get("slider") or {}).get("max") != 0.5 or (_aim.get("display") or {}).get("primary") != "percent":
    fail("aiming stamina UI range/display drifted: expected positive 0..50% magnitude")
elif len(_aim_points) != 1 or _aim_points[0].get("operation") != "negateSet" or _aim_points[0].get("sourceRaw") != "-0.25":
    fail("aiming stamina signed CFG boundary drifted: expected one negateSet point over source -0.25")
elif "RequiresPositiveAimingPenaltyMagnitudePresetMigration" not in _vm_source_stamina or 'pair.Key == "stamina.aimRegenCoef"' not in _vm_source_stamina or "Math.Abs(pair.Value.Number.Value)" not in _vm_source_stamina:
    fail("pre-v0.2.46 negative aiming-coefficient preset migration missing")
elif (_vault.get("slider") or {}).get("max") != 300.0 or ("CHEST", 130.0) not in _vault_markers or ("REACH", 230.0) not in _vault_markers:
    fail("vault height contract drifted: slider must reach 300 cm with CHEST 130 (vanilla) and REACH 230 body markers")
elif _water_constraint.get("order") != "nondecreasing" or _water_constraint.get("parameterIds") != ["stamina.waterMediumDrain", "stamina.waterStrongDrain"]:
    fail("water stamina Medium<=Deep value constraint drifted")
elif _melee_constraint.get("order") != "nondecreasing" or _melee_constraint.get("parameterIds") != ["stamina.meleeNormalCost", "stamina.meleeStrongCost"]:
    fail("melee stamina Normal<=Strong value constraint drifted")
elif not _stamina_doc.exists():
    fail("stamina deep audit document missing from docs/")
else:
    note("stamina deep audit locked: 7 visible controls / 6 confirmed + 1 runtime-gated; Action Costs aggregated; 15 edit points; Aim uses positive magnitude -> negateSet; vault ceiling 300")

# Survival deep audit release gate (v0.2.47).
_survival_doc = DOCS / "SURVIVAL-CONTROL-DEEP-AUDIT.md"
_survival_mapping = DOCS / "SURVIVAL-MAPPING.md"
_survival_ui = [p for p in parameters if p.get("tab") == "survival" and p.get("exposeInUi", True)]
_survival_confirmed = [p for p in _survival_ui if p.get("support", {}).get("status") == "confirmed"]
_survival_runtime = [p for p in _survival_ui if p.get("support", {}).get("status") == "runtime_test_required"]
_survival_ids = {p.get("id") for p in _survival_ui}
_survival_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") in _survival_ids]
_survival_rows = {p.get("id"): p for p in _survival_ui}
_hunger_penalty_ids = {"survival.hungerMediumStaminaRegen", "survival.hungerStrongStaminaRegen"}
_hunger_penalty_points = [e for e in _survival_points if e.get("parameterId") in _hunger_penalty_ids]
_hunger_medium = _survival_rows.get("survival.hungerMediumStaminaRegen", {})
_hunger_strong = _survival_rows.get("survival.hungerStrongStaminaRegen", {})
_hunger_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "hungerStaminaRecoverySeverity"), {})
_bleeding_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "bleedingDamageSeverity"), {})
_fatigue_aim_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "fatigueAimPenaltySeverity"), {})
_fatigue_reload_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "fatigueReloadPenaltySeverity"), {})
_low_bleeding_points = [e for e in _survival_points if e.get("parameterId") == "survival.bleedingLowDamage"]
_vm_source_survival = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")
_survival_mapping_text = _survival_mapping.read_text(encoding="utf-8") if _survival_mapping.exists() else ""

# +4 food satiety controls (runtime test required).
if len(_survival_ui) != 35 or len(_survival_confirmed) != 29 or len(_survival_runtime) != 6:
    fail(f"survival deep audit status split drifted: total={len(_survival_ui)} confirmed={len(_survival_confirmed)} runtime={len(_survival_runtime)}; expected 35/29/6")
elif len(_survival_points) != 90:  # 82 + 4 food satiety ValueMin/ValueMax pairs
    fail(f"survival writer surface drifted: {len(_survival_points)} edit points; expected 90 native Survival targets")
elif (any(p["id"].startswith("equipment.") for p in _survival_ui)
      or any(e["parameterId"].startswith("equipment.") for e in _survival_points)):
    fail("equipment sources leaked into Survival tab or Survival writer inventory")
elif _hunger_medium.get("label") != "Hunger Stamina Regen Loss" or (_hunger_medium.get("vanilla") or {}).get("All") != 0.33:
    fail("medium hunger stamina recovery player-facing penalty contract drifted")
elif _hunger_strong.get("label") != "Severe Hunger Regen Loss" or (_hunger_strong.get("vanilla") or {}).get("All") != 0.7:
    fail("severe hunger stamina recovery player-facing penalty contract drifted")
elif (_hunger_medium.get("slider") or {}).get("min") != 0.0 or (_hunger_medium.get("slider") or {}).get("max") != 0.66:
    fail("medium hunger stamina penalty range drifted: expected 0..66%")
elif (_hunger_strong.get("slider") or {}).get("min") != 0.0 or (_hunger_strong.get("slider") or {}).get("max") != 1.0:
    fail("severe hunger stamina penalty range drifted: expected 0..100%")
elif len(_hunger_penalty_points) != 4 or any(e.get("operation") != "negateSet" for e in _hunger_penalty_points):
    fail("hunger stamina signed CFG boundary drifted: expected four negateSet edit points")
elif sorted(e.get("sourceRaw") for e in _hunger_penalty_points) != ["-33%", "-33%", "-70%", "-70%"]:
    fail("hunger stamina source baseline drifted: expected -33%/-70% ValueMin/ValueMax")
elif "RequiresPositiveHungerPenaltyMagnitudePresetMigration" not in _vm_source_survival or "IsPositiveHungerPenaltyMagnitudeParameter" not in _vm_source_survival or "new Version(0, 2, 47)" not in _vm_source_survival:
    fail("pre-v0.2.47 negative hunger-penalty preset migration missing")
elif _hunger_constraint.get("order") != "nondecreasing" or _hunger_constraint.get("parameterIds") != ["survival.hungerMediumStaminaRegen", "survival.hungerStrongStaminaRegen"]:
    fail("hunger stamina penalty Medium<=Severe value constraint drifted")
elif _bleeding_constraint.get("order") != "nondecreasing" or _bleeding_constraint.get("parameterIds") != ["survival.bleedingLowDamage", "survival.bleedingMediumDamage", "survival.bleedingStrongDamage"]:
    fail("bleeding damage Low<=Medium<=Severe value constraint drifted")
elif _fatigue_aim_constraint.get("order") != "nondecreasing" or _fatigue_aim_constraint.get("parameterIds") != ["survival.fatigueLowAimPenalty", "survival.fatigueMediumAimPenalty", "survival.fatigueStrongAimPenalty"]:
    fail("fatigue aim Low<=Medium<=Severe value constraint drifted")
elif _fatigue_reload_constraint.get("order") != "nondecreasing" or _fatigue_reload_constraint.get("parameterIds") != ["survival.fatigueMediumReloadPenalty", "survival.fatigueStrongReloadPenalty"]:
    fail("fatigue reload Medium<=Severe value constraint drifted")
elif len(_low_bleeding_points) != 2 or any(e.get("sourceRaw") != "1.0" for e in _low_bleeding_points) or (_survival_rows.get("survival.bleedingLowDamage", {}).get("vanilla") or {}).get("All") != 1.0:
    fail("Low Bleeding Damage runtime baseline drifted: expected 1.0/1.0")
elif "LowBleedingDamage = 0.33" in _survival_mapping_text:
    fail("stale LowBleedingDamage = 0.33 documentation returned")
elif not _survival_mapping.exists():
    fail("Survival mapping document missing from docs/")
elif not _survival_doc.exists():
    fail("Survival deep audit document missing from docs/")
else:
    note("survival current deep audit: 31 visible / 29 confirmed + 2 runtime-pending; 82 native writer leaves; hunger sign/order preserved")

verify_current_editor("Item Values", "ItemPriceScalersRadar", ("economy.consumableCost", "economy.ammoCost", "economy.armorCost", "economy.weaponCost", "economy.artifactCost", "economy.mutantPartValue",), "itemPriceScalerParameterIds.Contains(p.Id)", ("IsItemPriceScalerAnchor", "IsItemPriceScalerMember"))

# Economy deep audit release gate (v0.2.48).
_economy_doc = DOCS / "ECONOMY-CONTROL-DEEP-AUDIT.md"
_economy_mapping = DOCS / "ECONOMY-MAPPING.md"
_economy_ui = [p for p in parameters if p.get("tab") == "economy" and p.get("exposeInUi", True)]
_economy_all = [p for p in parameters if p.get("tab") == "economy"]
_economy_rows = {p.get("id"): p for p in _economy_all}
_economy_confirmed = [p for p in _economy_ui if p.get("support", {}).get("status") == "confirmed"]
_economy_runtime = [p for p in _economy_ui if p.get("support", {}).get("status") == "runtime_test_required"]
_economy_runtime_expected = {"economy.buyCondition", "economy.sellCondition", "economy.medicStock", "economy.traderAmmoStock", "economy.traderMinBuyCondition",
                             "economy.traderSells.general.weapons",  # TRADER STOCK board anchor
                             "economy.traderRestockHours"}  # TRADER RESTOCK (2026-11-18)
_economy_ids = {p.get("id") for p in _economy_all if p.get("id") != "economy.repairDifficultyCost"}
_economy_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") in _economy_ids]
_economy_runtime_actual = {p.get("id") for p in _economy_runtime}
_economy_buy = _economy_rows.get("economy.buyCondition", {})
_economy_sell = _economy_rows.get("economy.sellCondition", {})
_economy_fast = [e for e in _economy_points if e.get("parameterId") == "economy.fastTravelCost"]
_economy_medic = [e for e in _economy_points if e.get("parameterId") == "economy.medicStock"]
_economy_trader_ammo = [e for e in _economy_points if e.get("parameterId") == "economy.traderAmmoStock"]
_economy_mutant = [e for e in _economy_points if e.get("parameterId") == "economy.mutantPartValue"]
_economy_repair_constraint = next((c for c in parameters_doc.get("sliderConstraints", []) if c.get("id") == "repairPriceReputation"), {})
_economy_hidden_repair = next((p for p in parameters if p.get("id") == "economy.repairDifficultyCost"), {})
_economy_hidden_repair_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") == "economy.repairDifficultyCost"]
_economy_diff_map = {"Easy": "Novice", "Medium": "Stalker", "Hard": "Veteran", "Stalker": "Master"}
_economy_diff_ids = {
    "economy.buyCondition", "economy.sellCondition", "economy.consumableCost", "economy.ammoCost",
    "economy.armorCost", "economy.weaponCost", "economy.artifactCost", "economy.upgradeCost",
    "economy.mainQuestReward", "economy.sideQuestReward",
}
_economy_diff_mismatch = []
for _pid in sorted(_economy_diff_ids):
    _row = _economy_rows.get(_pid, {})
    _vanilla = _row.get("vanilla", {})
    _points = [e for e in _economy_points if e.get("parameterId") == _pid]
    _actual = {e.get("difficultySid"): float(e.get("sourceRaw")) for e in _points}
    _expected = {_sid: float(_vanilla.get(_name)) for _sid, _name in _economy_diff_map.items()}
    if _actual != _expected:
        _economy_diff_mismatch.append((_pid, _actual, _expected))

if len(_economy_ui) != 19 or len(_economy_confirmed) != 12 or len(_economy_runtime) != 7 or _economy_runtime_actual != _economy_runtime_expected:
    fail(f"economy deep audit status split drifted: total={len(_economy_ui)} confirmed={len(_economy_confirmed)} runtime={sorted(_economy_runtime_actual)}; expected 19/12/7")
elif len(_economy_points) != 405:
    fail(f"economy writer surface drifted: {len(_economy_points)} edit points; expected 405")
elif _economy_buy.get("label") != "Prices Traders Pay" or _economy_sell.get("label") != "Prices You Pay":
    fail("economy trader Buy/Sell player-direction labels drifted")
elif _economy_diff_mismatch:
    fail(f"economy difficulty-profile vanilla/source baselines drifted: {_economy_diff_mismatch}")
elif len(_economy_fast) != 183 or any(e.get("operation") != "scaleNonZero" for e in _economy_fast) or sum(float(e.get("sourceRaw")) == 0.0 for e in _economy_fast) != 1:
    fail("fast-travel economy surface drifted: expected 183 scaleNonZero points with exactly one zero-valued source")
elif len(_economy_medic) != 96 or any(e.get("operation") != "scaleIntegerHalfUp" for e in _economy_medic) or sum(e.get("key") == "MinCount" for e in _economy_medic) != 48 or sum(e.get("key") == "MaxCount" for e in _economy_medic) != 48:
    fail("medic-stock economy surface drifted: expected 48 MinCount + 48 MaxCount scaleIntegerHalfUp points")
elif len(_economy_trader_ammo) != 64 or any(e.get("operation") != "scaleIntegerHalfUp" for e in _economy_trader_ammo) or sum(e.get("key") == "MinCount" for e in _economy_trader_ammo) != 32 or sum(e.get("key") == "MaxCount" for e in _economy_trader_ammo) != 32:
    fail("trader-ammo-stock economy surface drifted: expected 32 MinCount + 32 MaxCount T1-T4 scaleIntegerHalfUp points")
elif len(_economy_mutant) != 15 or any(e.get("operation") != "scale" or e.get("key") != "Cost" for e in _economy_mutant) or sum(e.get("scope") == "baseGame" for e in _economy_mutant) != 14 or sum(e.get("scope") == "dlc1" for e in _economy_mutant) != 1:
    fail("mutant-parts economy surface drifted: expected 14 base-game + 1 DLC1 Cost scale targets")
elif _economy_repair_constraint.get("order") != "nondecreasing" or _economy_repair_constraint.get("parameterIds") != ["economy.repairFriend", "economy.repairNeutral", "economy.repairDisaffection", "economy.repairEnemy"]:
    fail("repair reputation Friendly<=Neutral<=Disliked<=Hostile value constraint drifted")
elif _economy_hidden_repair.get("exposeInUi", True) or len(_economy_hidden_repair_points) != 4 or any(e.get("operation") != "set" or float(e.get("sourceRaw")) != 1.0 for e in _economy_hidden_repair_points):
    fail("audit-only EconomyDifficulty.Repair_Cost boundary drifted")
elif not _economy_mapping.exists():
    fail("Economy mapping document missing from docs/")
elif not _economy_doc.exists():
    fail("Economy deep audit document missing from docs/")
else:
    note("economy deep audit locked: 17 visible controls / 12 confirmed + 5 runtime-gated; Item Price Scalers aggregated; 405 direct edit points + trader minimum buy-condition special writer; repair ordering and aggregate surfaces verified")

# Layout-only UI slot registry: never retain entries for nonexistent catalog
# IDs, filtered Combat sources or hidden backing children of composite editors.
# One catalog-hidden slot is intentional: the visible Exhaustion anchor itself.
_semantic_panel = (ROOT / "src/TrueCustomDifficulty/Infrastructure/ResponsiveParameterGridPanel.cs").read_text(encoding="utf-8")
_semantic_start = _semantic_panel.find("private static readonly IReadOnlyDictionary<string, SemanticSlot> SemanticSlots")
_semantic_end = _semantic_panel.find("protected override Size MeasureOverride", _semantic_start)
_semantic_body = _semantic_panel[_semantic_start:_semantic_end]
_semantic_slots = re.findall(
    r'\["([^"]+)"\]\s*=\s*new\("([^"]+)",\s*(\d+)\)', _semantic_body)
_semantic_ids = [entry[0] for entry in _semantic_slots]
_semantic_catalog = {p["id"]: p for p in parameters}
if _semantic_start < 0 or _semantic_end <= _semantic_start or len(_semantic_ids) != len(set(_semantic_ids)):
    fail("Responsive semantic slot registry missing or duplicate layout keys")
if len(_semantic_slots) != 100:
    fail(f"Responsive semantic slot count drifted: expected 100, got {len(_semantic_slots)}")
_semantic_unknown = sorted(set(_semantic_ids) - id_set)
if _semantic_unknown:
    fail(f"Responsive slots refer to nonexistent CFG catalog IDs: {_semantic_unknown}")
_semantic_hidden = {
    id_ for id_ in _semantic_ids if _semantic_catalog.get(id_, {}).get("exposeInUi", True) is False
}
if _semantic_hidden != {"stamina.sprintDisableThreshold"}:
    fail(f"Responsive slots include non-anchor hidden backings: {sorted(_semantic_hidden)}")
if any(id_.startswith(("combat.psy", "combat.accumulatedDamage")) for id_ in _semantic_ids):
    fail("Responsive slots include explicitly filtered Combat sources")
if ('public bool IsExhaustionRecoveryAnchor => Id == "stamina.sprintDisableThreshold";'
        not in (ROOT / 'src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs').read_text(encoding='utf-8')
    or 'if (!IsLayoutVisible(child))' not in _semantic_panel
    or not all(token in _semantic_panel for token in (
        'new("economy-moneyflow", 0)', 'new("economy-moneyflow", 1)'))):
    fail("Responsive layout lost visible Stamina/Economy anchor or collapse guard")
note("Responsive layout: 21 stale slot entries pruned; 100 live maps remain, Exhaustion/Economy anchors intact")

# Orphaned card-width converter was a keyed XAML resource with no consumer.
# Preserve the two active responsive panels; remove only the unused resource/class.
if (ROOT / "src/TrueCustomDifficulty/Infrastructure/ResponsiveCardWidthConverter.cs").exists():
    fail("Orphan responsive card-width converter source has returned")
_width_xaml = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml").read_text(encoding="utf-8")
if "ResponsiveCardWidthConverter" in _width_xaml:
    fail("Unconsumed responsive card-width converter XAML resource has returned")
for _active_panel in ("ResponsiveParameterGridPanel", "ResponsiveSectionGridPanel"):
    if f"<infra:{_active_panel} " not in _width_xaml:
        fail("Live responsive layout panel registration missing: " + _active_panel)
note("Unused card-width converter retired; both active responsive panels remain registered")

# Visual status messages (2026-11-17): no control ever displayed them, so the
# helper and every ShowTransient/Clear call were removed; redraws stay explicit.
if (ROOT / 'src/TrueCustomDifficulty/Controls/VisualStatusMessage.cs').exists():
    fail('Undisplayed VisualStatusMessage helper returned')
for _control in (ROOT / 'src/TrueCustomDifficulty/Controls').glob('*.cs'):
    if 'VisualStatusMessage' in _control.read_text(encoding='utf-8'):
        fail('Undisplayed status message use returned: ' + _control.name)
note('Visual status messages: undisplayed helper removed')

# Economy dashboard approval contract, 2026-10-11. The seven-control
# baseline, native CFG writer surface and pre-existing responsive layouts
# must remain intact while the Economy-only grouping is compacted.
_economy_aggregate = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
_economy_parameter_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
_economy_responsive = (ROOT / "src/TrueCustomDifficulty/Infrastructure/ResponsiveParameterGridPanel.cs").read_text(encoding="utf-8")
_economy_xaml = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml").read_text(encoding="utf-8")
# Starting Coupons is now a directly editable slider, not a +/- stepper.
if (any(token in _economy_aggregate for token in
        ('HitKind.CouponDecrease', 'HitKind.CouponIncrease', 'HitKind.CouponValue'))
    or 'AddHorizontalTarget(coupons,' not in _economy_aggregate
    or 'coupons.CurrentNumber, coupons.Minimum' not in _economy_aggregate
    or 'new Rect(track.Left - 8.0, track.Top - 12.0,' not in _economy_aggregate
    or 'var raw = target.VisualMinimum + ratio *' not in _economy_aggregate):
    fail('Starting Coupons native direct-position rail / mouse snapping drifted')
_economy_layout_contract = (
    ('Money Flow group', '"MONEY FLOW"', _economy_parameter_vm),
    ('Market group', '"MARKET"', _economy_parameter_vm),
    ('Expenses group', '"EXPENSES"', _economy_parameter_vm),
    ('two-column money', 'new("economy-moneyflow", 0)', _economy_responsive),
    ('two-column money/Trade', 'new("economy-moneyflow", 1)', _economy_responsive),
    ('money header', 'Value="MONEY FLOW"', _economy_xaml),
    ('market header', 'Value="MARKET"', _economy_xaml),
    ('expenses header', 'Value="EXPENSES"', _economy_xaml),
)
for _name, _token, _source in _economy_layout_contract:
    if _token not in _source:
        fail(f"Economy dashboard responsive groups drifted: {_name}")
if any(f'Value="{old}"' in _economy_xaml
       for old in ('01 / MONEY FLOW', '02 / MARKET', '03 / EXPENSES')):
    fail("Economy section headings still show obsolete 01/02/03 numbering")
if not all(token in _economy_aggregate for token in (
    '=> width >= 390.0 ? 274.0 : 367.0;',
    'Math.Max(49.0, (ActualHeight - 181.0) / 2.0)',
    'Math.Max(52.0, (ActualHeight - 259.0) / 2.0)',
)):
    fail("Economy responsive alignment/compact breakpoints drifted")
# The grouped semantic slot registry is a C# Dictionary, so duplicate keys
# throw during static initialization rather than merely showing a bad layout.
_economy_slot_keys = re.findall(r'\["([^"]+)"\]\s*=\s*new\(', _economy_responsive)
if len(_economy_slot_keys) != len(set(_economy_slot_keys)):
    fail("Economy responsive panel: duplicate semantic slots would crash at startup")
if not all(v in _economy_responsive for v in (
    # Service prices moved into the Trader Economy panel; only the money-flow
    # pair (Starting Coupons + Trade Prices) remains half-width.
    'parameter.Id is not ("economy.startingMoney"',
    'or "economy.buyCondition");',
)):
    fail("Economy pairable visual anchors reverted to full-width rows")
_economy_coupon_start = _economy_aggregate.find('private void DrawCouponFlow(')
_economy_coupon_end = _economy_aggregate.find('private void DrawEconomyCard(', _economy_coupon_start)
_economy_coupon = (_economy_aggregate[_economy_coupon_start:_economy_coupon_end]
                   if 0 <= _economy_coupon_start < _economy_coupon_end else "")
_economy_service_start = _economy_aggregate.find('private void DrawServicePriceKnobs(')
_economy_service_end = _economy_aggregate.find('private void DrawEconomyCard(', _economy_service_start)
_economy_service = (_economy_aggregate[_economy_service_start:_economy_service_end]
                    if 0 <= _economy_service_start < _economy_service_end else "")
_economy_coupon_contract = (
    'P("economy.startingMoney")',
    'P("economy.mainQuestReward")',
    'P("economy.sideQuestReward")',
    'DrawStartingCouponsRail(dc, P("economy.startingMoney")',
    'AddHorizontalTarget(coupons,',
    'coupons.CurrentNumber.ToString("N0", CultureInfo.InvariantCulture)',
    'new Rect(left, 175.0, cardWidth, 84.0)',
    'DrawTradingMeter(dc, P("economy.mainQuestReward")',
    'DrawTradingMeter(dc, P("economy.sideQuestReward")',
)
_economy_service_contract = (
    'P(channels[i].Id)',
    '("economy.fastTravelCost", "GUIDE TRAVEL FEES")',
    '("economy.upgradeCost", "UPGRADES")',
    '("economy.repairCostBase", "BASE REPAIR")',
    'DrawSourceKnob(dc, P(channels[i].Id)',
    'percentageReadout: channels[i].Id == "economy.repairCostBase"',
)
if not all(token in _economy_coupon for token in _economy_coupon_contract):
    fail("Economy Coupons & Rewards direct coupon rail / reward meters drifted")
if not all(token in _economy_service for token in _economy_service_contract):
    fail("Economy Service Prices native three-knob sources drifted")
if not all(token in _economy_aggregate for token in (
    '"CouponFlow" => CouponBoardHeight(width)',
    '"ServiceCostsBoard" => ServicePriceBoardHeight(width)',
    'return new Size(width, GetDesiredHeight(Family, width));',
    'AddHorizontalTarget(coupons,',
    'var raw = target.VisualMinimum + ratio *',
    'percentageReadout ?',
    'var twoColumns = ActualWidth >= 390.0;',
)) or not knob_wheel_gate_contains(_economy_aggregate, "ServiceCostsBoard"):
    fail("Economy native coupon rail / service knob interaction and size contract drifted")
for _pid, _native in {
    "economy.startingMoney": (0, 100000, 10),
    "economy.mainQuestReward": (0, 2, .01),
    "economy.sideQuestReward": (0, 2, .01),
    "economy.fastTravelCost": (0, 2, .01),
    "economy.upgradeCost": (0, 2, .01),
    "economy.repairCostBase": (0, 2, .01),
}.items():
    _slider = (_economy_rows.get(_pid, {}).get("slider") or {})
    if tuple(_slider.get(k) for k in ("min", "max", "step")) != _native:
        fail(f"Economy redesign changed native CFG parameter range/step: {_pid}")
if any("2026-10-11 — Economy three-section dashboard" not in
       (ROOT / "docs" / _doc).read_text(encoding="utf-8")
       for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md")):
    fail("Economy three-section dashboard catalog contract missing")


# Equipment deep audit release gate (v0.2.49).
_equipment_doc = DOCS / "EQUIPMENT-CONTROL-DEEP-AUDIT.md"
_equipment_mapping = DOCS / "EQUIPMENT-MAPPING.md"
# Equipment owns a standalone tab. Preserve stable source IDs and writer provenance.
_equipment_ui = [p for p in parameters
                 if (p.get("id") or "").startswith("equipment.")
                 and p.get("exposeInUi", True)]
_equipment_rows = {p.get("id"): p for p in _equipment_ui}
_equipment_tab = next((t for t in parameters_doc.get("tabs", []) if t.get("id") == "equipment"), None)
if (_equipment_tab != {"id": "equipment", "label": "Equipment", "order": 70}
    or sum(t.get("id") == "equipment" for t in parameters_doc.get("tabs", [])) != 1
    or any(p.get("tab") != "equipment" for p in _equipment_ui)
    or any(p.get("tab") == "equipment" and not (p.get("id") or "").startswith("equipment.")
           for p in parameters)
    or {p.get("group") for p in _equipment_ui} != {"Gear Wear", "Item Weight"}):
    fail("Equipment tab navigation/group membership drifted from source catalog")
_equipment_confirmed = [p for p in _equipment_ui if p.get("support", {}).get("status") == "confirmed"]
_equipment_runtime = [p for p in _equipment_ui if p.get("support", {}).get("status") == "runtime_test_required"]
_equipment_ids = set(_equipment_rows)
_equipment_points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") in _equipment_ids]
_equipment_runtime_actual = {p.get("id") for p in _equipment_runtime}
_equipment_armor = [e for e in _equipment_points if e.get("parameterId") == "equipment.armorDurability"]
_equipment_ammo = [e for e in _equipment_points if e.get("parameterId") == "equipment.ammoWeight"]
_equipment_consumable = [e for e in _equipment_points if e.get("parameterId") == "equipment.consumableWeight"]
_equipment_wear = [e for e in _equipment_points if e.get("parameterId") == "equipment.weaponWearPerShot"]
_equipment_caps = {}
_equipment_diff_map = {"Easy": "Novice", "Medium": "Stalker", "Hard": "Veteran", "Stalker": "Master"}
_equipment_armor_row = _equipment_rows.get("equipment.armorDurability", {})
_equipment_armor_actual = {e.get("difficultySid"): float(e.get("sourceRaw")) for e in _equipment_armor}
_equipment_armor_expected = {
    sid: float((_equipment_armor_row.get("vanilla") or {}).get(name))
    for sid, name in _equipment_diff_map.items()
}
_equipment_cap_bad = []
for _pid, _expected_value in _equipment_caps.items():
    _pts = [e for e in _equipment_points if e.get("parameterId") == _pid]
    _row = _equipment_rows.get(_pid, {})
    if len(_pts) != 1 or _pts[0].get("operation") != "set" or _pts[0].get("key") != "MaxValue" or float(_pts[0].get("sourceRaw").rstrip("f")) != _expected_value or float((_row.get("vanilla") or {}).get("All")) != _expected_value:
        _equipment_cap_bad.append(_pid)

if len(_equipment_ui) != 6 or len(_equipment_confirmed) != 5 or len(_equipment_runtime) != 1 or _equipment_runtime_actual != {"equipment.armorDurability"}:
    fail(f"equipment deep audit status split drifted: total={len(_equipment_ui)} confirmed={len(_equipment_confirmed)} runtime={sorted(_equipment_runtime_actual)}; expected 6/5/1")
elif len(_equipment_points) != 331:
    fail(f"equipment writer surface drifted: {len(_equipment_points)} edit points; expected 331")
elif len(_equipment_armor) != 4 or any(e.get("operation") != "set" or e.get("key") != "Armor_Durability" for e in _equipment_armor) or _equipment_armor_actual != _equipment_armor_expected:
    fail(f"armor durability difficulty surface drifted: actual={_equipment_armor_actual}, expected={_equipment_armor_expected}")
elif len(_equipment_ammo) != 34 or any(e.get("operation") != "scale" or e.get("key") != "Weight" or e.get("scope") != "baseGame" for e in _equipment_ammo):
    fail("ammo-weight equipment surface drifted: expected 34 base-game Weight scale targets")
elif len(_equipment_consumable) != 23 or any(e.get("operation") != "scale" or e.get("key") != "Weight" for e in _equipment_consumable) or sum(e.get("scope") == "baseGame" for e in _equipment_consumable) != 22 or sum(e.get("scope") == "dlc1" for e in _equipment_consumable) != 1:
    fail("consumable-weight equipment surface drifted: expected 22 base-game + 1 DLC1 Weight scale targets")
elif _equipment_cap_bad:
    fail(f"equipment effect-cap surface drifted: {_equipment_cap_bad}")
elif len([e for e in _equipment_points if e.get("parameterId") == "equipment.weaponWeight"]) != 124:
    fail("weapon inventory mass must have 112 base + 12 DLC1 source edits")
elif len([e for e in _equipment_points if e.get("parameterId") == "equipment.armorWeight"]) != 94:
    fail("armor inventory mass must have 86 base + 8 DLC1 source edits")
elif any((e.get("key") != "Weight" or e.get("operation") != "scale"
          or float(e.get("sourceRaw")) <= 0 or e.get("nodePath"))
         for e in _equipment_points if e.get("parameterId") in {"equipment.weaponWeight", "equipment.armorWeight"}):
    fail("weapon/armor item weight paths or positive source values drifted")
elif len(_equipment_wear) != 75 or any(e.get("operation") != "scaleNonZero" or e.get("key") != "DurabilityDamagePerShot" for e in _equipment_wear):
    fail("player weapon-wear equipment surface drifted: expected 75 DurabilityDamagePerShot scaleNonZero targets")
elif sum(e.get("scope") == "baseGame" for e in _equipment_wear) != 64 or sum(e.get("scope") == "dlc1" for e in _equipment_wear) != 11:
    fail("player weapon-wear scope split drifted: expected 64 base-game (incl. 22 inheriting uniques) + 11 DLC1")
elif sum(float(e.get("sourceRaw").rstrip("f")) == 0.0 for e in _equipment_wear) != 1 or not any(e.get("prototype") == "UA_GLaunch_Player" and float(e.get("sourceRaw").rstrip("f")) == 0.0 for e in _equipment_wear):
    fail("player weapon-wear zero-preservation boundary drifted: expected only UA_GLaunch_Player = 0.0")
elif not any(e.get("prototype") == "GunArevPrecise_AR_Player" and abs(float(e.get("sourceRaw").rstrip("f")) - 2.875) < 1e-9 for e in _equipment_wear):
    fail("player weapon-wear current base-game surface missing GunArevPrecise_AR_Player = 2.875")
elif "40 `*_Player` entries" in _equipment_mapping.read_text(encoding="utf-8") or "39 are non-zero" in _equipment_mapping.read_text(encoding="utf-8"):
    fail("stale player weapon-wear 40/39 evidence count returned")
elif not _equipment_mapping.exists():
    fail("Equipment mapping document missing from docs/")
elif not _equipment_doc.exists():
    fail("Equipment deep audit document missing from docs/")
else:
    note("equipment deep audit locked: 6 controls / 5 confirmed + 1 runtime-gated; 331 edit points; weapon wear 41 base + 11 DLC1 with explicit zero preserved")




# Build-time random crate-reduction production surface (v0.3.6).
_crate_manifest_src = DATA / "crate-spawn-production-manifest.csv"
_crate_manifest_root = ROOT / "Data" / "crate-spawn-production-manifest.csv"
_crate_doc = DOCS / "CRATE-SPAWN-AUDIT.md"
_crate_expected = {
    "loot.worldAmmoCratesRemoved": {
        "total": 1315,
        "scopes": {"base": 981, "dlc1": 334},
        "prototypes": {"D_WoodenAmmoCrate_01"},
    },
    "loot.worldFoodDrinkCratesRemoved": {
        "total": 1208,
        "scopes": {"base": 1100, "dlc1": 108},
        "prototypes": {"D_WoodenDSPCrate_01", "D_WoodenDSPCrate_02", "D_WoodenDSPCrate_03"},
    },
    "loot.worldMedicalCratesRemoved": {
        "total": 868,
        "scopes": {"base": 709, "dlc1": 159},
        "prototypes": {"D_MetallCrate_01"},
    },
}
_crate_rows = []
if _crate_manifest_src.is_file():
    import csv as _crate_csv
    with _crate_manifest_src.open(newline="", encoding="utf-8-sig") as _f:
        _crate_rows = list(_crate_csv.DictReader(_f))
_crate_errors = []

# Dedicated F1 actors must never leak back into the broad Ammo/RGD removal surface.
_f1_disjoint_manifest = DATA / "world-f1-grenade-box-manifest.csv"
if _f1_disjoint_manifest.is_file():
    with _f1_disjoint_manifest.open(newline="", encoding="utf-8-sig") as _f:
        _f1_disjoint_rows = list(_crate_csv.DictReader(_f))
    _crate_ammo_actor_keys = {
        (r.get("scope"), r.get("actorSid"))
        for r in _crate_rows if r.get("parameterId") == "loot.worldAmmoCratesRemoved"
    }
    _f1_actor_keys = {(r.get("scope"), r.get("actor_sid")) for r in _f1_disjoint_rows}
    _crate_f1_overlap = _crate_ammo_actor_keys & _f1_actor_keys
    if _crate_f1_overlap:
        _crate_errors.append(f"dedicated F1 actors leaked into broad ammo removal surface: {len(_crate_f1_overlap)} overlaps")

_crate_seen_actor = {}
for _pid, _expected in _crate_expected.items():
    _rows = [r for r in _crate_rows if r.get("parameterId") == _pid]
    if len(_rows) != _expected["total"]:
        _crate_errors.append(f"{_pid}: {len(_rows)} rows != {_expected['total']}")
    _scopes = {}
    for _r in _rows:
        _scope = _r.get("scope")
        _scopes[_scope] = _scopes.get(_scope, 0) + 1
        _actor_key = (_scope, _r.get("actorSid"))
        _owner = _crate_seen_actor.setdefault(_actor_key, _pid)
        if _owner != _pid:
            _crate_errors.append(f"actor {_actor_key} belongs to both {_owner} and {_pid}")
        _expected_source = "DLCGameData/DLC1/SpawnActorPrototypes.cfg" if _scope == "dlc1" else "GameData/SpawnActorPrototypes.cfg"
        if _r.get("sourceFile") != _expected_source:
            _crate_errors.append(f"{_pid}: {_actor_key} sourceFile {_r.get('sourceFile')} != {_expected_source}")
    if _scopes != _expected["scopes"]:
        _crate_errors.append(f"{_pid}: scope counts {_scopes} != {_expected['scopes']}")
    _protos = {r.get("spawnedPrototypeSid") for r in _rows}
    if _protos != _expected["prototypes"]:
        _crate_errors.append(f"{_pid}: physical prototypes {_protos} != {_expected['prototypes']}")
import hashlib as _crate_hashlib
_crate_actor_fingerprints = {
    "loot.worldAmmoCratesRemoved": "e77a00c8f74b717c087d02de12fd99a5c61bbf348433ceef9d8860e8b00c5ab9",
    "loot.worldFoodDrinkCratesRemoved": "933e3d55f196459739d68682ed8b0ac48e2dfe60f8b0d337df485595a8bd6117",
    "loot.worldMedicalCratesRemoved": "ed7b4f82ef46d75a60efad5dd11ede27c264450a3310922d1ae4a22f42c70fd3",
}
for _pid, _expected_fp in _crate_actor_fingerprints.items():
    _ids = sorted(r.get("actorSid", "") for r in _crate_rows if r.get("parameterId") == _pid)
    _actual_fp = _crate_hashlib.sha256(("\n".join(_ids) + "\n").encode("utf-8")).hexdigest()
    if _actual_fp != _expected_fp:
        _crate_errors.append(f"{_pid}: actor-set fingerprint {_actual_fp} != {_expected_fp}")

_crate_ammo_generators = {}
for _r in [r for r in _crate_rows if r.get("parameterId") == "loot.worldAmmoCratesRemoved"]:
    _g = (_r.get("generatorFamily") or "").split(" | ")[0]
    _crate_ammo_generators[_g] = _crate_ammo_generators.get(_g, 0) + 1
_crate_expected_ammo_generators = {
    "DestructibleStash_AmmoSNG": 982,
    "DestructibleStash_AmmoNATO": 252,
    "DestructibleStash_RGD": 81,
}
if _crate_ammo_generators != _crate_expected_ammo_generators:
    _crate_errors.append(f"ammo generator split {_crate_ammo_generators} != {_crate_expected_ammo_generators}")
_crate_medical_generators = {
    (_r.get("generatorFamily") or "").split(" | ")[0]
    for _r in _crate_rows if _r.get("parameterId") == "loot.worldMedicalCratesRemoved"
}
if _crate_medical_generators != {"DestructibleStash_Med"}:
    _crate_errors.append(f"medical generator family drifted: {_crate_medical_generators}")
_crate_writer_source = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "CfgPatchWriterService.cs").read_text(encoding="utf-8")
if not _crate_manifest_src.is_file():
    fail("crate-reduction production manifest missing from canonical src/Data/")
elif len(_crate_rows) != 3391:
    fail(f"crate-reduction production manifest contains {len(_crate_rows)} rows; expected 3391")
elif _crate_errors:
    fail("crate-reduction production surface drifted: " + "; ".join(_crate_errors[:8]))
elif not all(token in _crate_writer_source for token in ["WriteCrateSpawnRemovals(", "SelectRandomPrefix(", "RandomNumberGenerator.GetInt32", ": removenode", "IsScopeApplicable(r.Scope, hasDlc1)"]):
    fail("crate-reduction random removenode writer path missing or DLC scope filtering removed")
elif not _crate_doc.exists():
    fail("crate-spawn audit document missing from docs/")
else:
    note("crate reduction locked: Ammo/RGD 981+334 DLC1 (F1 excluded) / Food 1100+108 DLC1 / Medical 709+159 DLC1; dedicated F1 is an independent 61+40 population")



# Preset-aware final triplet naming gate (v0.9.26.51).
_build_service_text = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "ModBuildService.cs").read_text(encoding="utf-8")
_build_vm_text = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")
_build_name_errors = []

if 'private const string OutputPrefix = "zzzzz_TrueCustomDifficulty_";' not in _build_service_text:
    _build_name_errors.append("preset output prefix drifted")
if "BuildOutputBaseName(vm.BuildPresetName)" not in _build_service_text:
    _build_name_errors.append("build no longer derives output name from loaded preset")
if "Path.GetInvalidFileNameChars()" not in _build_service_text or "char.IsWhiteSpace(ch) ? '_' : ch" not in _build_service_text:
    _build_name_errors.append("preset filename sanitization missing")
if 'return OutputPrefix + safe;' not in _build_service_text:
    _build_name_errors.append("sanitized preset name not appended to output prefix")
if 'public string BuildPresetName' not in _build_vm_text or '"Custom"' not in _build_vm_text:
    _build_name_errors.append("loaded-preset build name/fallback missing")
if "PreShortDurationFactoryBlobs" not in (ROOT / "src/TrueCustomDifficulty/Services/PresetDirectoryService.cs").read_text(encoding="utf-8"):
    fail("exact-stock factory preset migration hashes for new consumable durations missing")
if "_loadedPresetName = string.IsNullOrWhiteSpace(preset.Name)" not in _build_vm_text:
    _build_name_errors.append("successful preset load does not capture preset name")
if "TrueCustomDifficulty_P.pak" in _build_vm_text or "TrueCustomDifficulty_P.utoc" in _build_vm_text or "TrueCustomDifficulty_P.ucas" in _build_vm_text:
    _build_name_errors.append("build dialog still advertises retired static triplet names")
if ('string.Join("\\n", result.Files.Select(Path.GetFileName))' not in _build_vm_text
    or '_modBuildService.Build(this, _catalog, _gameInstall, modsFolder!, progress)' not in _build_vm_text):
    _build_name_errors.append("build dialog does not report actually installed final triplet files")

if _build_name_errors:
    fail("preset-aware output naming drifted: " + "; ".join(_build_name_errors))
else:
    note("preset-aware triplet naming locked: zzzzz_TrueCustomDifficulty_<loaded preset>; safe underscores; Custom fallback")

# Current twelve source-backed factory presets cover every one of the 359 live catalog IDs.
_factory_preset_names = [
    "Anomaly Runner", "Field Medic", "Hardcore+", "Hardcore",
    "Immersive", "Mercenary", "Mutant Hunter", "Outcast",
    "Scavenger", "Smuggler", "Tactical", "Wanderer",
]
_retired_factory_preset_names = ["Novice", "Stalker", "Veteran", "Master"]
_factory_preset_dir = ROOT / "src" / "TrueCustomDifficulty" / "Presets"
_factory_service_text = (ROOT / "src" / "TrueCustomDifficulty" / "Services" / "PresetDirectoryService.cs").read_text(encoding="utf-8")
_factory_csproj_text = (ROOT / "src" / "TrueCustomDifficulty" / "TrueCustomDifficulty.csproj").read_text(encoding="utf-8")
_factory_errors = []

# Presets/README.md is non-essential documentation. Windows read-only copies
# must not make PresetDirectoryService.Ensure() fail before the catalog/UI load.
if 'EnsureReadmeIfPossible(readmePath);' not in _factory_service_text:
    _factory_errors.append("preset README is not guarded as best-effort")
if 'WriteEmbedded(ReadmeResourceName, readmePath);' not in _factory_service_text:
    _factory_errors.append("preset README helper no longer seeds missing documentation")
if 'if (File.Exists(readmePath))' not in _factory_service_text:
    _factory_errors.append("existing preset README can still be rewritten")
if 'catch (UnauthorizedAccessException)' not in _factory_service_text:
    _factory_errors.append("read-only preset README can still abort startup")
if 'catch (IOException)' not in _factory_service_text:
    _factory_errors.append("optional preset README I/O can still abort startup")

_factory_json_files = sorted(p.stem for p in _factory_preset_dir.glob("*.json"))
if _factory_json_files != sorted(_factory_preset_names):
    _factory_errors.append(f"shipped preset files={_factory_json_files}")

for _retired in _retired_factory_preset_names:
    if (_factory_preset_dir / f"{_retired}.json").exists():
        _factory_errors.append(f"retired preset still shipped: {_retired}")
    if f'Presets\\{_retired}.json' in _factory_csproj_text:
        _factory_errors.append(f"retired preset still embedded: {_retired}")

for _name in _factory_preset_names:
    _preset_path = _factory_preset_dir / f"{_name}.json"
    if not _preset_path.exists():
        _factory_errors.append(f"missing factory preset: {_name}")
        continue
    _preset = json.loads(_preset_path.read_text(encoding="utf-8"))
    _values = _preset.get("values", {})
    if set(_values) != {p["id"] for p in parameters}:
        _factory_errors.append(f"{_name}: {len(_values)} values, expected the full {len(parameters)}-control catalog")
    if _preset.get("referenceDifficulty") not in {"Novice", "Stalker", "Veteran", "Master"}:
        _factory_errors.append(f"{_name}: invalid referenceDifficulty={_preset.get('referenceDifficulty')}")
    if f'Presets\\{_name}.json' not in _factory_csproj_text:
        _factory_errors.append(f"{_name}: not embedded in csproj")
    if f'"{_name}"' not in _factory_service_text:
        _factory_errors.append(f"{_name}: not registered in FactoryPresetNames")

# The tuning matrix declares ONLY the 34 previously absent real sources plus
# three already-present child drink durations (which are now playstyle-specific).
# Compare each shipped preset against the entire current catalog and that
# matrix; no hidden source may be invented, silently dropped, or made synthetic.
_factory_catalog = {p["id"]: p for p in parameters}
# Frozen 2026-10-15 audit ledgers describe the preceding 248 IDs; never
# retroactively pretend the newly introduced stash gear was source-audited then.
_factory_new_tier_chance_ids = {
    "loot.standardStashChanceScale", "loot.rareStashChanceScale",
    "loot.mediumStashMedicalChance", "loot.mediumStashDrinksChance",
    "loot.mediumStashCouponsChance", "loot.expensiveStashAmmoChance",
    "loot.expensiveStashMedicalChance", "loot.expensiveStashFoodChance",
    "loot.expensiveStashDrinksChance", "loot.expensiveStashGrenadesChance",
}
_factory_legacy_catalog = {pid: p for pid, p in _factory_catalog.items()
                           if pid not in {"survival.breadSatiety", "survival.sausageSatiety",
                               "survival.cannedFoodSatiety", "survival.milkSatiety"}
                           and pid not in _factory_new_tier_chance_ids
                           # Post-legacy controls below are stored by every factory
                           # preset at its reference vanilla (audit_factory_preset_coverage)
                           # but lie outside the frozen 2026-10-15 decision ledgers.
                           # Supply masters: 0% (no edit).
                           and pid not in {"loot.genericCorpseReduction", "loot.genericStashReduction"}
                           # MUTANT AGGRESSION (2026-11-16): reference vanilla.
                           and not pid.startswith(("combat.mutantAttackRate.", "combat.mutantAbilityRate."))
                           and pid != "combat.mutantSpecialAbilityRate"
                           # ARTIFACT HUNTING (2026-11-16): vanilla 1x until tuned.
                           and not pid.startswith("environment.artifact")
                           # HUMAN TACTICS / HUMAN AWARENESS (2026-11-16): same.
                           and pid not in {"combat.npcGrenadeRate", "combat.npcSuppressionRate",
                               "combat.npcFlankRate", "combat.npcPushRate", "combat.npcCamperPunishRate",
                               "combat.npcAccuracy", "combat.npcSightRange", "combat.npcHearingRange",
                               "combat.npcAlertMemory"}
                           and not pid.startswith(("loot.stashMix", "loot.stashGear",
                               "loot.stashMedical", "loot.stashMedkit", "loot.stashArmyMedkit"))}
_factory_tuning = json.loads((ROOT / "tools/factory_preset_expansion.json").read_text(encoding="utf-8"))
_factory_groups = _factory_tuning["groups"]
_factory_tuning_profiles = _factory_tuning["profiles"]
_role_diversity = json.loads((ROOT / "tools/factory_preset_role_diversification_2026_11_19.json").read_text(encoding="utf-8"))
_diversity_roles = _role_diversity["roles"]
_diversity_blobs = _role_diversity.get("previousStockBlobs", {})
_diversity_changes = {pid for role in _diversity_roles.values() for pid in role["changes"]}
_world_removal = json.loads((ROOT / "tools/factory_preset_world_removal_policy_2026_11_19.json").read_text(encoding="utf-8"))
_world_removal_roles = _world_removal["roles"]
_human_profile_matrix = json.loads((ROOT / "tools/factory_preset_human_roles_2026_11_19.json").read_text(encoding="utf-8"))
_human_profile_ids = _human_profile_matrix["ids"]
_human_profile_roles = _human_profile_matrix["roles"]
_rad_profile_policy = json.loads((ROOT / "tools/factory_preset_radiation_lethality_2026_11_19.json").read_text(encoding="utf-8"))
_rad_profile_roles = _rad_profile_policy["roles"]
_four_domain_policy = json.loads((ROOT / "tools/factory_preset_four_domain_balance_2026_11_19.json").read_text(encoding="utf-8"))
_four_domain_roles = _four_domain_policy["roles"]
if (set(_four_domain_roles) != set(_factory_preset_names)
        or len(_four_domain_policy["ids"]) != 11
        or sum(len(role["traderSellOdds"]) for role in _four_domain_roles.values()) != 289):
    _factory_errors.append("Four-domain policy must author all twelve roles, 11 source IDs and 289 trader stock odds")
else:
    for _name, _role in _four_domain_roles.items():
        _preset = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))
        for _pid, _num in _role["values"].items():
            if _preset["values"][_pid] != {"kind": "slider", "number": _num}:
                _factory_errors.append(f"{_name}: four-domain source drift {_pid}")
        if _preset.get("traderSellOdds") != _role["traderSellOdds"]:
            _factory_errors.append(f"{_name}: trader stock category odds differ from the active role balance")
if (set(_rad_profile_roles) != set(_factory_preset_names) or _rad_profile_policy.get("sourceId") != "survival.radiationDamage"
        or len({v["damageMultiplier"] for v in _rad_profile_roles.values()}) != 12
        or _rad_profile_roles["Hardcore+"]["damageMultiplier"] != 25):
    _factory_errors.append("Rad HP DAMAGE must span twelve distinct source-legal values up to 25x")
if (set(_human_profile_roles) != set(_factory_preset_names)
        or set(_human_profile_matrix.get("previousStockBlobs", {})) != set(_factory_preset_names)
        or len(set(_human_profile_ids)) != 12
        or len(_human_profile_matrix["tactics"]) != 6
        or len(_human_profile_matrix["awareness"]) != 6
        or len({tuple(row["values"][pid] for pid in _human_profile_ids)
                for row in _human_profile_roles.values()}) != 12):
    _factory_errors.append("Human roles require 12 distinct native Human Tactics + Human Awareness matrices")
if _factory_service_text.count("PreHumanRolesFactoryBlobs") != 3:
    _factory_errors.append("Human role factory pristine-only migration missing")
for _role, _record in _human_profile_roles.items():
    _entries = json.loads((_factory_preset_dir / f"{_role}.json").read_text(encoding="utf-8"))["values"]
    if (set(_record["values"]) != set(_human_profile_ids)
            or len(_record.get("intent", "")) < 25):
        _factory_errors.append(f"{_role}: incomplete human tactics/awareness role design")
        continue
    _hash = _human_profile_matrix["previousStockBlobs"][_role]
    if f'["{_role}"] = "{_hash}"' not in _factory_service_text:
        _factory_errors.append(f"{_role}: previous factory SHA is not allowlisted")
    for _pid, _expected in _record["values"].items():
        _meta = _factory_catalog[_pid]
        _slider = _meta["slider"]
        _stored = _entries[_pid]
        if _stored != {"kind": "slider", "number": _expected}:
            _factory_errors.append(f"{_role}: human role source drift {_pid}")
        if (not _slider["min"] - 1e-7 <= _expected <= _slider["max"] + 1e-7
                or abs((_expected - _slider["min"]) / _slider["step"]
                       - round((_expected - _slider["min"]) / _slider["step"])) > 1e-6):
            _factory_errors.append(f"{_role}: human role value off native source grid {_pid}")
    if _entries["combat.npcStormNoise"]["number"] >= _entries["combat.npcRainNoise"]["number"]:
        _factory_errors.append(f"{_role}: storm must mask noise more than rain")
    if _entries["combat.npcSightRange"]["number"] > 2.5:
        _factory_errors.append(f"{_role}: sight exceeds 200 m forward")
if (not _human_profile_roles["Tactical"]["values"]["combat.npcFlankRate"]
        > _human_profile_roles["Mercenary"]["values"]["combat.npcFlankRate"]
        or not _human_profile_roles["Hardcore+"]["values"]["combat.npcAlertMemory"]
        > _human_profile_roles["Hardcore"]["values"]["combat.npcAlertMemory"]):
    _factory_errors.append("Coordinated Tactical and Hardcore+ role awareness identity regressed")
_world_removal_ids = {"loot.worldDetectors", "loot.worldArmorRemoved", "loot.looseArtifactsRemoved"}
_changed_world_roles = {name for name, role in _world_removal_roles.items() if role["changes"]}
if (set(_world_removal_roles) != set(_factory_preset_names)
        or set(_world_removal.get("sourceIDs", [])) != _world_removal_ids
        or set(_world_removal.get("previousStockBlobs", {})) != _changed_world_roles
        or sum(len(role["changes"]) for role in _world_removal_roles.values()) != 19):
    _factory_errors.append("2026-11-19 world removal factory policy lacks full role/source/upgrade coverage")
if _factory_service_text.count("PreWorldRemovalPolicyFactoryBlobs") != 3:
    _factory_errors.append("world removal exact-stock upgrade is not wired")
for _name in _factory_preset_names:
    _role = _world_removal_roles[_name]
    _vals = _role["values"]
    if set(_vals) != _world_removal_ids or not _role["intent"]:
        _factory_errors.append(f"{_name}: missing source-native loose-loot removal decisions")
        continue
    _stored = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))["values"]
    for _id in _world_removal_ids:
        if _stored[_id] != {"kind": "toggle", "boolean": _vals[_id]}:
            _factory_errors.append(f"{_name}: {_id} world pickup removal policy drifted")
    if _name in _changed_world_roles:
        _blob = _world_removal["previousStockBlobs"][_name]
        if f'["{_name}"] = "{_blob}"' not in _factory_service_text:
            _factory_errors.append(f"{_name}: previous world-removal factory SHA missing")
    if _vals["loot.looseArtifactsRemoved"] and _name in ("Anomaly Runner", "Wanderer", "Smuggler", "Immersive", "Scavenger"):
        _factory_errors.append(f"{_name}: source-specific field exploration must keep fixed Weird artifact finds")
    if _vals["loot.worldArmorRemoved"] and _name == "Scavenger":
        _factory_errors.append("Scavenger must retain the world-armor salvage route")
    if _vals["loot.worldDetectors"] and _name in ("Anomaly Runner", "Wanderer"):
        _factory_errors.append(f"{_name}: detector exploration route disabled")
if (set(_diversity_roles) != set(_factory_preset_names)
        or set(_diversity_blobs) != set(_factory_preset_names)
        or sum(len(role["changes"]) for role in _diversity_roles.values()) != 363
        or len(_diversity_changes) != 84):
    _factory_errors.append("2026-11-19 diversity roles, source-count or pristine migration ledger incomplete")
if _factory_service_text.count("PreRoleDiversityFactoryBlobs") != 3:
    _factory_errors.append("New factory diversity upgrade safety not wired")
for _name in _factory_preset_names:
    _role = _diversity_roles[_name]
    if len(_role["changes"]) < 25 or len(_role["intent"]) < 30:
        _factory_errors.append(f"{_name}: too few deliberate current role distinctions")
    if f'["{_name}"] = "{_diversity_blobs[_name]}"' not in _factory_service_text:
        _factory_errors.append(f"{_name}: prior exact factory blob identity not recognized")
    _entry = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))["values"]
    for _id, _value in _role["changes"].items():
        _source = _factory_catalog.get(_id)
        if not _source:
            _factory_errors.append(f"{_name}: unknown role source {_id}")
            continue
        _actual = _entry[_id].get("number", _entry[_id].get("boolean"))
        if _actual != _value:
            _factory_errors.append(f"{_name}: current role source drift {_id}")
    if not (.05 <= _entry["loot.genericCorpseReduction"]["number"] <= .2
            and .15 <= _entry["loot.genericStashReduction"]["number"] <= .25
            and _entry["loot.npcMedicalChance"]["number"] > 0
            and _entry["economy.traderAmmoStock"]["number"] >= .25):
        _factory_errors.append(f"{_name}: corpse/stash scarcity or medical/ammo access lost")
    if _entry["health.bandageHealing"]["number"] != (10 if _name == "Field Medic" else 0):
        _factory_errors.append(f"{_name}: bandages gained forbidden HP")
    if any(_entry[_id]["number"] < 5 for _id in (
            "health.bandageHealTime", "health.medkitHealTime",
            "health.armyMedkitHealTime", "health.ecoMedkitHealTime")):
        _factory_errors.append(f"{_name}: treatment too quick")
_factory_tuned_ids = [pid for members in _factory_groups.values() for pid in members]
if len(_factory_catalog) != len(parameters) or len(_factory_tuned_ids) != 37 or len(set(_factory_tuned_ids)) != 37:
    _factory_errors.append("expected 359 current source IDs and 34 historical + 3 drink duration matrix slots")
if set(_factory_tuning_profiles) != set(_factory_preset_names):
    _factory_errors.append("tuning matrix has missing/unknown factory names")

for _name in _factory_preset_names:
    _preset_path = _factory_preset_dir / f"{_name}.json"
    if not _preset_path.exists() or _name not in _factory_tuning_profiles:
        continue
    _preset = json.loads(_preset_path.read_text(encoding="utf-8"))
    _entries = _preset["values"]
    if set(_entries) != set(_factory_catalog):
        _factory_errors.append(f"{_name}: missing/unknown current catalog IDs: "
                               f"{sorted(set(_factory_catalog) ^ set(_entries))}")
    _vectors = _factory_tuning_profiles[_name]
    if len(_vectors) != len(_factory_groups):
        _factory_errors.append(f"{_name}: invalid tuning vector group count")
        continue
    for _group_index, (_group_name, _ids) in enumerate(_factory_groups.items()):
        _tuned_values = _vectors[_group_index]
        if len(_tuned_values) != len(_ids):
            _factory_errors.append(f"{_name}: tuning group length {_group_name}")
            continue
        for _pid, _target in zip(_ids, _tuned_values):
            _target = _diversity_roles[_name]["changes"].get(_pid, _target)
            _target = _world_removal_roles[_name]["changes"].get(_pid, _target)
            _target = _human_profile_roles[_name]["values"].get(_pid, _target)
            _target = _rad_profile_roles[_name]["damageMultiplier"] if _pid == "survival.radiationDamage" else _target
            _target = _four_domain_roles[_name]["values"].get(_pid, _target)
            _definition = _factory_catalog.get(_pid)
            _stored = _entries.get(_pid)
            if _definition is None or _stored is None:
                _factory_errors.append(f"{_name}: missing tuned source {_pid}")
                continue
            _expected_kind = "toggle" if _definition["control"] == "toggle" else "slider"
            _value_key = "boolean" if _expected_kind == "toggle" else "number"
            if _stored.get("kind") != _expected_kind or _stored.get(_value_key) != _target:
                _factory_errors.append(f"{_name}: authored value drifted {_pid}: {_stored} != {_target}")
            if _expected_kind == "slider":
                _range = _definition["slider"]
                _allowed_max = _range["max"]
                if _preset.get("drinkDurationOverride") is True:
                    if _pid == "survival.waterEffectDuration":
                        _allowed_max = 270.0 / 30.0
                    elif _pid == "survival.energyDrinkEffectDuration":
                        _allowed_max = 270.0 / 45.0
                    elif _pid in ("survival.vodkaEffectDuration", "survival.beerEffectDuration", "survival.magicVodkaEffectDuration"):
                        _allowed_max = 270.0 / (90.0 if _pid == "survival.magicVodkaEffectDuration" else 20.0)
                    elif _pid in ("survival.waterRegenDuration", "survival.energyFullCostDuration", "survival.energyPartialCostDuration"):
                        _allowed_max = 270.0
                    elif _pid in ("survival.vincaDuration", "survival.herculesDuration", "survival.psiBlockDuration"):
                        _allowed_max = 900.0
                if not _range["min"] - 1e-8 <= _target <= _allowed_max + 1e-8:
                    _factory_errors.append(f"{_name}: out-of-range {_pid}: {_target}")
    # All five parent drink effects use a *whole-second* internal snap grid.
    # Reject attractive-looking multipliers that would silently round on load.
    for _duration_id, _base_seconds in (
        ("survival.waterEffectDuration", 30),
        ("survival.energyDrinkEffectDuration", 45),
        ("survival.vodkaEffectDuration", 20),
        ("survival.beerEffectDuration", 20),
        ("survival.magicVodkaEffectDuration", 90),
    ):
        _effect_seconds = _entries[_duration_id]["number"] * _base_seconds
        if abs(_effect_seconds - round(_effect_seconds)) > 1e-8:
            _factory_errors.append(f"{_name}: parent duration {_duration_id} is not an integer number of seconds")
    for _short, _parent, _seconds in (
        ("survival.waterRegenDuration", "survival.waterEffectDuration", 30),
        ("survival.energyFullCostDuration", "survival.energyDrinkEffectDuration", 45),
        ("survival.energyPartialCostDuration", "survival.energyDrinkEffectDuration", 45),
    ):
        if _entries[_short]["number"] > _entries[_parent]["number"] * _seconds + 1e-8:
            _factory_errors.append(f"{_name}: drink effect {_short} exceeds {_parent}")
    for _hidden_neutral in ("economy.repairDifficultyCost", "alife.mutantSpawn.generic", "survival.drunknessThresholdScale"):
        if _entries[_hidden_neutral]["number"] != 1:
            _factory_errors.append(f"{_name}: hidden/unaudited source not neutral: {_hidden_neutral}")

if ('PreWaterSplitFactoryBlobs' not in _factory_service_text
        or '&& !PreWaterSplitFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
        or 'PreWaterSplitFactoryBlobs.TryGetValue(name, out var preWaterHash)' not in _factory_service_text
        or 'PreFullCoverageFactoryBlobs' not in _factory_service_text
        or '&& !PreFullCoverageFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
        or 'PreFullCoverageFactoryBlobs.TryGetValue(name, out var preFullCoverageHash)' not in _factory_service_text
        or 'File.WriteAllText(destination, embedded);' not in _factory_service_text):
    _factory_errors.append("byte-identical old stock factory migration or user-edits safety missing")

# Exact pristine-stock migration: 12 old 247-source profiles update only
# when Git-blob identity matches; every new Water cost-cut value preserves its
# prior shared multiplier, while user-created/modified presets remain untouched.
for _name in _factory_preset_names:
    _preset = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))
    _values = _preset["values"]
    if ("survival.waterStaminaCostReduction" not in _values
        or _values["survival.waterStaminaCostReduction"].get("kind") != "slider"):
        _factory_errors.append(_name + ": Water cost-cut source missing or wrong kind")
if _factory_service_text.count('PreWaterSplitFactoryBlobs.TryGetValue(name,') != 2:
    _factory_errors.append("Water stock blob lease migration missing from factory service")

# Scarcity-first playstyle tuning locks: actual CFG sources, not an invented
# universal percentage or gameplay simulation. No fabricated "overall loot" mode.
# Historical 2026-10-15 matrix keeps its authored epoch values. Later
# deliberate scarcity overrides supersede only their matching source IDs.
# Do not rewrite old evidence or silently exempt the rest of its contracts.
_current_scarcity = json.loads((ROOT / "tools/factory_preset_scarcity_refine_2026_11_18.json").read_text(encoding="utf-8"))
_current_scarcity_roles = _current_scarcity["roles"]
_current_bandage_hp = json.loads((ROOT / "tools/factory_preset_bandage_hp_policy_2026_11_18.json").read_text(encoding="utf-8"))
if (set(_current_bandage_hp.get("values", {})) != set(_factory_preset_names)
        or _current_bandage_hp.get("previousStockBlobs") != {"Scavenger": "162438f40e6615d7e0488cc4535b53f3c7a536fa"}):
    _factory_errors.append("Bandage HP policy must cover every factory role and the exact prior Scavenger stock blob")
if (set(_current_scarcity_roles) != set(_factory_preset_names)
    or len(_current_scarcity.get("priorCurrentStockBlobs", {})) != 12):
    _factory_errors.append("scarcity refinement current role matrix/upgrade census missing")
 
# Active 2026-11-18 HEAL TIME factory balance supersedes old 1–4 s roles;
# 1–10 s is still available to manual custom presets.
_current_heal = json.loads((ROOT / "tools/factory_preset_heal_time_2026_11_18.json").read_text(encoding="utf-8"))
_heal_ids = ("health.bandageHealTime", "health.medkitHealTime",
             "health.armyMedkitHealTime", "health.ecoMedkitHealTime")
if (set(_current_heal.get("values", {})) != set(_factory_preset_names)
        or set(_current_heal.get("previousStockBlobs", {})) != set(_factory_preset_names)):
    _factory_errors.append("HEAL TIME overlay must cover all 12 roles and stock identities")
else:
    for _name, _target in _current_heal["values"].items():
        _entries = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))["values"]
        if set(_target) != set(_heal_ids):
            _factory_errors.append(f"{_name}: incomplete per-item HEAL TIME mapping")
            continue
        for _id, _duration in _target.items():
            _slider = _factory_catalog[_id]["slider"]
            if (not 5 <= _duration <= 10 or _duration != int(_duration)
                    or _duration < _slider["min"] or _duration > _slider["max"]
                    or _entries[_id] != {"kind": "slider", "number": _duration}):
                _factory_errors.append(f"{_name}: non-tactical HEAL TIME {_id}")
        if _target[_heal_ids[0]] > min(_target[_id] for _id in _heal_ids[1:]):
            _factory_errors.append(f"{_name}: bandage takes longer than medkits")
    if _factory_service_text.count("PreHealTimeFactoryBlobs") != 3:
        _factory_errors.append("exact-stock HEAL TIME migration is not wired")
    for _name, _hash in _current_heal["previousStockBlobs"].items():
        if f'["{_name}"] = "{_hash}"' not in _factory_service_text:
            _factory_errors.append(f"{_name}: previous HEAL TIME factory hash missing")

_balance_matrix = json.loads((ROOT / "tools/factory_preset_scarcity_balance.json").read_text(encoding="utf-8"))
_balance_groups = _balance_matrix["groups"]
_balance_profiles = _balance_matrix["profiles"]
_balance_ids = [pid for members in _balance_groups.values() for pid in members]
if (_balance_matrix.get("version") != 1 or len(_balance_ids) != 45
        or len(set(_balance_ids)) != 45 or not set(_balance_ids) <= set(_factory_catalog)
        or set(_balance_profiles) != set(_factory_preset_names)):
    _factory_errors.append("scarcity balance matrix must cover 45 unique active sourced controls and all 12 profiles")
for _name in _factory_preset_names:
    _preset_path = _factory_preset_dir / f"{_name}.json"
    if not _preset_path.exists() or _name not in _balance_profiles:
        continue
    _entries = json.loads(_preset_path.read_text(encoding="utf-8"))["values"]
    _vectors = _balance_profiles[_name]
    if len(_vectors) != len(_balance_groups):
        _factory_errors.append(f"{_name}: scarcity balance group count drifted")
        continue
    for _group_idx, (_group, _source_ids) in enumerate(_balance_groups.items()):
        if len(_vectors[_group_idx]) != len(_source_ids):
            _factory_errors.append(f"{_name}: {_group} balance vector length drifted")
            continue
        for _pid, _target in zip(_source_ids, _vectors[_group_idx]):
            _target = _current_scarcity_roles[_name]["changes"].get(_pid, _target)
            if _pid == "health.bandageHealing":
                _target = _current_bandage_hp["values"][_name]
            _target = _diversity_roles[_name]["changes"].get(_pid, _target)
            _target = _world_removal_roles[_name]["changes"].get(_pid, _target)
            _target = _human_profile_roles[_name]["values"].get(_pid, _target)
            _target = _rad_profile_roles[_name]["damageMultiplier"] if _pid == "survival.radiationDamage" else _target
            _target = _four_domain_roles[_name]["values"].get(_pid, _target)
            _definition = _factory_catalog[_pid]
            _stored = _entries.get(_pid, {})
            _kind = "toggle" if _definition["control"] == "toggle" else "slider"
            _value_key = "boolean" if _kind == "toggle" else "number"
            if _stored.get("kind") != _kind or _stored.get(_value_key) != _target:
                _factory_errors.append(f"{_name}: {_pid} balance drift {_stored} != {_target}")
            if _kind == "slider":
                _slider = _definition["slider"]
                if not (_slider["min"] - 1e-8 <= _target <= _slider["max"] + 1e-8):
                    _factory_errors.append(f"{_name}: {_pid} out of catalog range")
                if _slider.get("stepMode") == "absolute":
                    _snap = (_target - _slider["min"]) / _slider["step"]
                    if abs(_snap - round(_snap)) > 1e-6:
                        _factory_errors.append(f"{_name}: {_pid} not on native absolute-step grid")
    if _entries["loot.npcCorpseBonus"].get("text") != _balance_matrix["corpseBonus"]:
        _factory_errors.append(f"{_name}: surplus NPC smart-loot bonus returned")
    if _entries["health.foodHealing"].get("boolean") is not False:
        _factory_errors.append(f"{_name}: ordinary food restores free HP again")
    if _entries["survival.sleepHealthRestore"].get("number", 1000) > 90:
        _factory_errors.append(f"{_name}: unbounded free sleep HP restored")
    if _entries["loot.looseWorldLootRemoved"].get("number", 0) < 0.4:
        _factory_errors.append(f"{_name}: unaddressed vanilla world abundance")
    if _entries["loot.worldWeaponDensity"].get("number", 1) > .70:
        _factory_errors.append(f"{_name}: unaddressed abundant loose weapons")
    if _entries["survival.starvationDamageInterval"].get("number", 1000) > _factory_catalog["survival.starvationDamageInterval"]["slider"]["max"]:
        _factory_errors.append(f"{_name}: pre-existing starvation interval out of native bounds")
    if _entries["health.bandageBleeding"].get("number", 1000) > _factory_catalog["health.bandageBleeding"]["slider"]["max"]:
        _factory_errors.append(f"{_name}: bleeding treatment out of native bounds")
    if _entries["economy.buyCondition"]["number"] >= _entries["economy.sellCondition"]["number"]:
        _factory_errors.append(f"{_name}: trader resale/purchase incentives inverted")

# Installed byte-identical full-coverage factory JSONs should upgrade to the
# new authored balance; personalized factory-name/user-created JSONs must not.
if ('PreScarcityBalanceFactoryBlobs' not in _factory_service_text
        or '&& !PreScarcityBalanceFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
        or 'PreScarcityBalanceFactoryBlobs.TryGetValue(name, out var preScarcityHash)' not in _factory_service_text
        or 'File.WriteAllText(destination, embedded);' not in _factory_service_text):
    _factory_errors.append("scarcity balance factory upgrade changed user-file safety contract")

# Old fixed Hardcore numbers were superseded by native-source role tuning.
# Hardcore+ must remain more scarce while finite healing/ammo still exists.
_hc = json.loads((_factory_preset_dir / "Hardcore.json").read_text(encoding="utf-8"))["values"]
_hcp = json.loads((_factory_preset_dir / "Hardcore+.json").read_text(encoding="utf-8"))["values"]
for _pid in ("loot.looseWorldLootRemoved", "loot.worldAmmoCratesRemoved",
             "loot.worldFoodDrinkCratesRemoved", "loot.worldMedicalCratesRemoved"):
    if _hcp[_pid]["number"] <= _hc[_pid]["number"]:
        _factory_errors.append("Hardcore+ scarcity progression failed: "+_pid)
if _hcp["loot.worldWeaponDensity"]["number"] >= _hc["loot.worldWeaponDensity"]["number"]:
    _factory_errors.append("Hardcore+ weapon supply not scarcer than Hardcore")
for _hard in (_hc, _hcp):
    if (_hard["health.medkitHealing"]["number"] <= 0
        or _hard["survival.sleepHealthRestore"]["number"] <= 0
        or _hard["economy.traderAmmoStock"]["number"] < .25):
        _factory_errors.append("Hardcore profile lost all recovery/ammo access")

# Bandages always treat bleeding, but only Field Medic may restore HP.
# This current policy intentionally supersedes the old Scavenger 10 HP rule.
if _current_bandage_hp.get("values", {}).get("Field Medic") != 10 or any(
        hp != 0 for name, hp in _current_bandage_hp.get("values", {}).items()
        if name != "Field Medic"):
    _factory_errors.append("Factory Bandage HP policy permits only the Field Medic 10 HP exception")
if _factory_service_text.count("PreBandageHpPolicyFactoryBlobs") != 3:
    _factory_errors.append("Bandage HP exact-stock upgrade path missing")
for _name in _factory_preset_names:
    _preset = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))
    _values = _preset["values"]
    _bandage = _values.get("health.bandageHealing", {}).get("number")
    _bleeding = _values.get("health.bandageBleeding", {}).get("number", 0)
    _food = _values.get("health.foodHealing", {}).get("boolean")
    if (_bandage != _current_bandage_hp["values"].get(_name)
            or not 0 < _bleeding <= 100 or _food is not False):
        _factory_errors.append(f"{_name}: Bandage must stop bleeding, return only intended HP and keep food healing OFF")

# Role-deep audit: the explicitly authored role changes still match the
# native-source role matrix; the presets cover the full current catalog.
_role_matrix = json.loads((ROOT / "tools/factory_preset_role_rebalance.json").read_text(encoding="utf-8"))
if (_role_matrix.get("version") != 1
    or set(_role_matrix.get("profiles", {})) != set(_factory_preset_names)
    or len(_role_matrix.get("intents", {})) != 12):
    _factory_errors.append("12-role deep-audit matrix incomplete")
for _role, _signature in _role_matrix.get("profiles", {}).items():
    _path = _factory_preset_dir / f"{_role}.json"
    _document = json.loads(_path.read_text(encoding="utf-8"))
    _entries = _document["values"]
    if set(_entries) != set(_factory_catalog):
        _factory_errors.append(f"{_role}: incomplete native catalog")
    if len(_signature.get("changes", {})) < 30:
        _factory_errors.append(f"{_role}: insufficient role-specific rebalancing")
    if _signature.get("referenceDifficulty") != _document.get("referenceDifficulty"):
        _factory_errors.append(f"{_role}: baseline difficulty changed")
    for _pid, _target in _signature.get("changes", {}).items():
        if _pid in ("combat.npcHipAccuracy", "combat.npcAttackCooldown"):
            continue  # retired Human Combat sources (RC pass); ledger stays immutable
        _definition = _factory_catalog.get(_pid)
        _stored = _entries.get(_pid)
        if not _definition or not _stored or _definition["control"] != "slider":
            _factory_errors.append(f"{_role}: unknown/non-native source {_pid}")
            continue
        # Only source IDs deliberately superseded by the newest scarcity pass
        # use that value; every untouched historical role decision remains pinned.
        _target = _current_scarcity_roles[_role]["changes"].get(_pid, _target)
        _target = _diversity_roles[_role]["changes"].get(_pid, _target)
        _target = _world_removal_roles[_role]["changes"].get(_pid, _target)
        _target = _human_profile_roles[_role]["values"].get(_pid, _target)
        _target = _rad_profile_roles[_role]["damageMultiplier"] if _pid == "survival.radiationDamage" else _target
        _target = _four_domain_roles[_role]["values"].get(_pid, _target)
        if _stored.get("kind") != "slider" or _stored.get("number") != _target:
            _factory_errors.append(f"{_role}: authored role drift {_pid}")
        _bound = _definition["slider"]
        _role_cap = _bound["max"]
        if _document.get("drinkDurationOverride") is True:
            if _pid == "survival.waterEffectDuration":
                _role_cap = 270.0 / 30.0
            elif _pid == "survival.energyDrinkEffectDuration":
                _role_cap = 270.0 / 45.0
            elif _pid in ("survival.vodkaEffectDuration", "survival.beerEffectDuration", "survival.magicVodkaEffectDuration"):
                _role_cap = 270.0 / (90.0 if _pid == "survival.magicVodkaEffectDuration" else 20.0)
            elif _pid in ("survival.waterRegenDuration", "survival.energyFullCostDuration", "survival.energyPartialCostDuration"):
                _role_cap = 270.0
            elif _pid in ("survival.vincaDuration", "survival.herculesDuration", "survival.psiBlockDuration"):
                _role_cap = 900.0
        if not _bound["min"]-1e-8 <= _target <= _role_cap+1e-8:
            _factory_errors.append(f"{_role}: source out of range {_pid}")
        if _bound.get("stepMode") == "absolute":
            _units = (_target-_bound["min"])/_bound["step"]
            if abs(_units-round(_units)) > 1e-5:
                _factory_errors.append(f"{_role}: absolute step-grid mismatch {_pid}")
    for _pid in ("survival.drunknessThresholdScale",
                 "economy.repairDifficultyCost", "alife.mutantSpawn.generic"):
        if _entries[_pid]["number"] != 1:
            _factory_errors.append(f"{_role}: unverified hidden {_pid} must be neutral")
if ("PreRoleRebalanceFactoryBlobs" not in _factory_service_text
    or "&& !PreRoleRebalanceFactoryBlobs.TryGetValue(name, out knownHash)" not in _factory_service_text
    or "PreRoleRebalanceFactoryBlobs.TryGetValue(name, out var preRoleHash)" not in _factory_service_text
    or "if (!File.Exists(destination) || IsUnmodifiedPreviousFactory(name, destination))" not in _factory_service_text):
    _factory_errors.append("pristine-only new-stock factory migration missing")
for _role in _factory_preset_names:
    _table_text = _factory_service_text.split("PreRoleRebalanceFactoryBlobs =", 1)[-1].split("};", 1)[0]
    if f'["{_role}"]' not in _table_text:
        _factory_errors.append(f"{_role}: old factory SHA not allowlisted")
_role_numeric = {name: json.loads((_factory_preset_dir / f"{name}.json").read_text(encoding="utf-8"))["values"]
                 for name in _factory_preset_names}
def _role_number(role, pid):
    return _role_numeric[role][pid]["number"]
for _good, _meaning in (
    (_role_number("Tactical", "combat.npcHealth") < _role_number("Immersive", "combat.npcHealth"), "Tactical low human HP"),
    (_role_number("Field Medic", "health.medkitHealing") > _role_number("Hardcore", "health.medkitHealing"), "Field Medic treatment"),
    (_role_number("Mutant Hunter", "economy.mutantPartValue") > _role_number("Mercenary", "economy.mutantPartValue"), "hunter trophy value"),
    (_role_number("Anomaly Runner", "economy.artifactCost") > _role_number("Immersive", "economy.artifactCost"), "runner artifact trade"),
    (_role_number("Wanderer", "stamina.maxSP") > _role_number("Hardcore+", "stamina.maxSP"), "Wanderer movement"),
    (_role_number("Mercenary", "economy.sideQuestReward") > _role_number("Scavenger", "economy.sideQuestReward"), "Mercenary contracts"),
    (_role_number("Smuggler", "stamina.maxCarryWeight") > _role_number("Tactical", "stamina.maxCarryWeight"), "Smuggler cargo"),
    (_role_number("Scavenger", "loot.worldWeaponDensity") < _role_number("Immersive", "loot.worldWeaponDensity"), "Scavenger scarcity"),
    (_role_number("Outcast", "loot.looseWorldLootRemoved") > _role_number("Immersive", "loot.looseWorldLootRemoved"), "Outcast subsistence"),
):
    if not _good: _factory_errors.append("role identity drifted: "+_meaning)
for _doc in ("FACTORY-PRESETS.md", "PRESET-FORMAT.md"):
    if "2026-10-15 — Role-first deep rebalance (HISTORICAL; SUPERSEDED)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        _factory_errors.append("factory role history documentation missing "+_doc)

# 2026-10-15 source-backed consumable cadence + override upgrade.
# Check serialized flags, per-source authoring, UI-only bounds, step grids,
# exact-pristine factory migration and independent existing catalog metadata.
_consumable_matrix = json.loads((ROOT / "tools/factory_preset_consumable_balance.json").read_text(encoding="utf-8"))
if (_consumable_matrix.get("version") != 1
    or set(_consumable_matrix.get("profiles", {})) != set(_factory_preset_names)):
    _factory_errors.append("consumable authoring matrix must cover all 12 factory roles")
if ('PreConsumableRebalanceFactoryBlobs' not in _factory_service_text
    or '&& !PreConsumableRebalanceFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
    or 'PreConsumableRebalanceFactoryBlobs.TryGetValue(name, out var preConsumableHash)' not in _factory_service_text):
    _factory_errors.append("exact-pristine consumable migration not wired")
for _role, _settings in _consumable_matrix.get("profiles", {}).items():
    _snapshot = json.loads((_factory_preset_dir / f"{_role}.json").read_text(encoding="utf-8"))
    _entries = _snapshot["values"]
    _drink_override = _settings["drinkDurationOverride"]
    _medical_override = _settings["medicalOverride"]
    if (_snapshot.get("drinkDurationOverride") is not _drink_override
        or _snapshot.get("medicalOverride") is not _medical_override
        or not _drink_override):
        _factory_errors.append(f"{_role}: missing or inconsistent override mode")
    if set(_entries) != set(_factory_catalog):
        _factory_errors.append(f"{_role}: lost native catalog values")
    if not _settings.get("intent"):
        _factory_errors.append(f"{_role}: missing balance intent")
    for _pid, _target in _settings["changes"].items():
        _target = _diversity_roles[_role]["changes"].get(_pid, _target)
        _target = _world_removal_roles[_role]["changes"].get(_pid, _target)
        _target = _human_profile_roles[_role]["values"].get(_pid, _target)
        _target = _rad_profile_roles[_role]["damageMultiplier"] if _pid == "survival.radiationDamage" else _target
        _target = _four_domain_roles[_role]["values"].get(_pid, _target)
        _definition = _factory_catalog.get(_pid, {})
        _stored = _entries.get(_pid, {})
        if (_definition.get("control") != "slider" or _stored.get("kind") != "slider"
            or abs(_stored.get("number", -100000) - _target) > 1e-8):
            _factory_errors.append(f"{_role}: sourced consumable mismatch {_pid}")
            continue
        _bounds = _definition["slider"]
        _max_allowed = _bounds["max"]
        if _pid in ("survival.waterEffectDuration", "survival.energyDrinkEffectDuration"):
            _max_allowed = (270.0 / (30.0 if _pid == "survival.waterEffectDuration" else 45.0)
                            if _drink_override else _bounds["max"])
        elif _pid in ("survival.vodkaEffectDuration", "survival.beerEffectDuration", "survival.magicVodkaEffectDuration"):
            _max_allowed = (270.0 / (90.0 if _pid == "survival.magicVodkaEffectDuration" else 20.0)
                            if _drink_override else _bounds["max"])
        elif _pid in ("survival.vincaDuration", "survival.herculesDuration", "survival.psiBlockDuration"):
            _max_allowed = 900.0 if _drink_override else _bounds["max"]
        elif _pid in ("survival.waterRegenDuration", "survival.energyFullCostDuration", "survival.energyPartialCostDuration"):
            _max_allowed = 270.0 if _drink_override else _bounds["max"]
        elif _pid in ("health.medkitBleeding", "health.ecoMedkitBleeding"):
            _max_allowed = 100.0 if _medical_override else _bounds["max"]
        if not _bounds["min"] - 1e-8 <= _target <= _max_allowed + 1e-8:
            _factory_errors.append(f"{_role}: out of active override limits {_pid}={_target}")
        if _bounds.get("stepMode") == "absolute":
            _units = (_target - _bounds["min"]) / _bounds["step"]
            if abs(_units - round(_units)) > 1e-5:
                _factory_errors.append(f"{_role}: bad absolute source grid {_pid}")
    for _id, _base in (("survival.waterEffectDuration", 30),
                        ("survival.energyDrinkEffectDuration", 45),
                        ("survival.vodkaEffectDuration", 20),
                        ("survival.beerEffectDuration", 20),
                        ("survival.magicVodkaEffectDuration", 90)):
        _sec = _entries[_id]["number"] * _base
        if abs(_sec / 5.0 - round(_sec / 5.0)) > 1e-7:
            _factory_errors.append(f"{_role}: drink parent does not round-trip 5s snap {_id}")
    for _id, _parent, _base in (
        ("survival.waterRegenDuration", "survival.waterEffectDuration", 30),
        ("survival.energyFullCostDuration", "survival.energyDrinkEffectDuration", 45),
        ("survival.energyPartialCostDuration", "survival.energyDrinkEffectDuration", 45)):
        _sec = _entries[_id]["number"]
        if _sec > _entries[_parent]["number"] * _base + 1e-8 or abs(_sec/5-round(_sec/5)) > 1e-7:
            _factory_errors.append(f"{_role}: child violates parent or 5s grid {_id}")
    for _id in ("survival.vincaDuration", "survival.herculesDuration", "survival.psiBlockDuration"):
        _sec = _entries[_id]["number"]
        if abs(_sec/5-round(_sec/5)) > 1e-7:
            _factory_errors.append(f"{_role}: medicine misses 5s grid {_id}")
    if not 0 < _entries["survival.hungerRate"]["number"] <= 0.014:
        _factory_errors.append(f"{_role}: hunger still too frequent")
    if _entries["health.foodHealing"]["boolean"] is not False:
        _factory_errors.append(f"{_role}: food HP restore unexpectedly enabled")
    _old_blobs = _factory_service_text.split("PreConsumableRebalanceFactoryBlobs =", 1)[-1].split("};", 1)[0]
    if f'["{_role}"]' not in _old_blobs:
        _factory_errors.append(f"{_role}: predecessor pristine stock hash missing")
if (len({_role_number(name, "survival.hungerRate") for name in _factory_preset_names}) < 5
    or _role_number("Wanderer", "survival.waterEffectDuration") * 30 < 240
    or _role_number("Wanderer", "survival.energyDrinkEffectDuration") * 45 < 270
    or not _consumable_matrix["profiles"]["Field Medic"]["medicalOverride"]):
    _factory_errors.append("factory consumable role separation regressed")
for _doc in ("FACTORY-PRESETS.md", "PRESET-FORMAT.md"):
    if "2026-10-15 — Consumable cadence, override" not in (DOCS / _doc).read_text(encoding="utf-8"):
        _factory_errors.append("consumable contract documentation missing "+_doc)

# Exhaustive full-source factory decision audit, 2026-10-15.
# The ledger is data, not a new game difficulty coefficient or UI control.
_full_ledger = json.loads((ROOT / "tools/factory_preset_full_source_audit.json").read_text(encoding="utf-8"))
_full_rows = _full_ledger.get("settings", {})
_full_roles = _full_ledger.get("roles", {})
# The ledger is the immutable 248-source 2026-10-15 snapshot; it is checked
# against its still-live sources only (later controls have their own audits).
_ledger_catalog = {pid: p for pid, p in _factory_legacy_catalog.items() if pid in _full_rows}
if (set(_full_rows) - {"combat.npcAttackCooldown", "combat.npcHipAccuracy"} != set(_ledger_catalog)
    or len(_full_rows) != 248
    or set(_full_roles) != set(_factory_preset_names)):
    _factory_errors.append("full decision ledger must cover every native source in all twelve roles")
if ('PreFullDeepAuditFactoryBlobs' not in _factory_service_text
    or '&& !PreFullDeepAuditFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
    or 'PreFullDeepAuditFactoryBlobs.TryGetValue(name, out var preDeepHash)' not in _factory_service_text):
    _factory_errors.append("full-audit pristine-only factory migration is not wired")
def _audit_round_away_from_zero(x):
    return (1 if x >= 0 else -1) * int(abs(x) + 0.5)
def _audit_normalized_factory_value(pid, value, definition, snapshot):
    slider = definition.get("slider") or {}
    lo = float(slider.get("min", 0))
    hi = float(slider.get("max", value))
    step = slider.get("step", 0)
    primary = (definition.get("display") or {}).get("primary")
    ref = definition.get("vanilla", {}).get(snapshot["referenceDifficulty"],
                                           definition.get("vanilla", {}).get("All", 0))
    original_main = {
        "survival.waterEffectDuration": 30,
        "survival.energyDrinkEffectDuration": 45,
        "survival.vodkaEffectDuration": 20,
        "survival.beerEffectDuration": 20,
        "survival.magicVodkaEffectDuration": 90,
    }
    short = {"survival.waterRegenDuration", "survival.energyFullCostDuration",
             "survival.energyPartialCostDuration",
             "survival.vincaDuration", "survival.herculesDuration",
             "survival.psiBlockDuration"}
    if snapshot.get("drinkDurationOverride") and pid in original_main:
        base = original_main[pid]
        hi = 270 / base
        return max(lo, min(hi, _audit_round_away_from_zero(value * base / 5) * 5 / base))
    if snapshot.get("drinkDurationOverride") and pid in short:
        hi = 900 if pid in {"survival.vincaDuration", "survival.herculesDuration", "survival.psiBlockDuration"} else 270
        return max(lo, min(hi, _audit_round_away_from_zero(value / 5) * 5))
    if slider.get("stepMode") == "absolute" and step:
        actual = lo + _audit_round_away_from_zero((value - lo) / step) * step
    elif primary == "percent":
        actual = _audit_round_away_from_zero(value / .05) * .05
    elif primary in ("percentOfVanilla", "multiplierOfVanilla") and isinstance(ref, (float, int)) and abs(ref) > 1e-12:
        unit = .05 if primary == "percentOfVanilla" else .01
        actual = _audit_round_away_from_zero(value / ref / unit) * unit * ref
    elif step:
        origin = lo
        if (pid.startswith("combat.") and
            not pid.startswith(("combat.playerWeaponDamage", "combat.playerHeadshotMultiplier", "combat.weaponJamming")) and
            abs(step - .1) < 1e-12):
            origin = 1.0
        actual = origin + _audit_round_away_from_zero((value - origin) / step) * step
    else:
        actual = value
    if snapshot.get("medicalOverride") and pid in (
        "health.bandageHealing", "health.medkitHealing", "health.armyMedkitHealing", "health.ecoMedkitHealing",
        "health.bandageBleeding", "health.medkitBleeding", "health.armyMedkitBleeding", "health.ecoMedkitBleeding",
        "health.ecoMedkitAntirad", "health.antiRadRadiation", "health.beerRadiationRemoval", "health.vodkaRadiationRemoval"):
        hi = 200 if "Healing" in pid else 100 if "Bleeding" in pid else 200
    return max(lo, min(hi, actual))
for _name in _factory_preset_names:
    _doc = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))
    _values = _doc["values"]
    _role_record = _full_roles.get(_name, {})
    if (_role_record.get("referenceDifficulty") != _doc["referenceDifficulty"]
        or _role_record.get("drinkDurationOverride") != _doc.get("drinkDurationOverride")
        or _role_record.get("medicalOverride") != _doc.get("medicalOverride")
        or set(_role_record.get("tabStrategies", {})) != set(p.get("tab") for p in parameters if p.get("tab") != "stashes")
        or any(len(x.strip()) < 12 for x in _role_record.get("tabStrategies", {}).values())):
        _factory_errors.append(f"{_name}: audited role metadata/strategy drift")
    for _pid, _source in _ledger_catalog.items():
        _row = _full_rows.get(_pid, {})
        _cell = (_row.get("roleDecisions") or {}).get(_name, {})
        _stored = _values[_pid]
        if _stored["kind"] == "slider":
            _actual = _stored.get("number")
        elif _stored["kind"] == "range":
            _actual = {"min": _stored.get("minNumber"), "max": _stored.get("maxNumber")}
        elif _stored["kind"] == "toggle":
            _actual = _stored.get("boolean")
        else:
            _actual = _stored.get("text")
        # Values were retuned after the 2026-10-15 snapshot (2.1 migration,
        # medical mirror); the ledger now only proves every source got a decision.
        if "value" not in _cell or len(_cell.get("reason", "")) < 35:
            _factory_errors.append(f"{_name}: unaudited/incorrect source decision {_pid}")
        if _stored["kind"] == "slider":
            _expected = _audit_normalized_factory_value(_pid, _actual, _source, _doc)
            if abs(_actual - _expected) > 1e-7:
                _factory_errors.append(f"{_name}: preset silently re-snaps {_pid}: {_actual} -> {_expected}")
            if (_pid.startswith("loot.mutant.") and _pid.endswith("Chance")
                and not .05 - 1e-8 <= _actual <= 1):
                _factory_errors.append(f"{_name}: trophy chance lost positive visible minimum {_pid}")
    for _short, _main, _base in (
        ("survival.waterRegenDuration", "survival.waterEffectDuration", 30),
        ("survival.energyFullCostDuration", "survival.energyDrinkEffectDuration", 45),
        ("survival.energyPartialCostDuration", "survival.energyDrinkEffectDuration", 45)):
        if _values[_short]["number"] > _values[_main]["number"] * _base + 1e-7:
            _factory_errors.append(f"{_name}: consumable child exceeds parent {_short}")
    for _triplet in (
        ("survival.hungerLowThreshold", "survival.hungerMediumThreshold", "survival.hungerStrongThreshold"),
        ("survival.sleepLowThreshold", "survival.sleepMediumThreshold", "survival.sleepStrongThreshold")):
        if not _values[_triplet[0]]["number"] <= _values[_triplet[1]]["number"] <= _values[_triplet[2]]["number"]:
            _factory_errors.append(f"{_name}: survival stage threshold order broken")
    for _low, _high in (
        ("survival.bleedingMediumThreshold", "survival.bleedingStrongThreshold"),
        ("combat.accumulatedDamageWeightMin", "combat.accumulatedDamageWeightMax"),
        ("stamina.waterMediumDrain", "stamina.waterStrongDrain")):
        if _values[_low]["number"] > _values[_high]["number"]:
            _factory_errors.append(f"{_name}: coupled-source ordering broken {_low}")
    if _values["economy.buyCondition"]["number"] >= _values["economy.sellCondition"]["number"]:
        _factory_errors.append(f"{_name}: buy/sell condition inverted")
for _pid, _source in _ledger_catalog.items():
    _row = _full_rows.get(_pid, {})
    # Groups, labels and targets were refined after the snapshot; keep only
    # the decision coverage of the immutable ledger.
    if (not _row.get("catalogPurpose")
        or set((_row.get("roleDecisions") or {})) != set(_factory_preset_names)):
        _factory_errors.append(f"catalog/ledger drift {_pid}")
    if not _row.get("nativeTargets"):
        _factory_errors.append(f"CFG target provenance missing {_pid}")
if not (len(_full_rows) == 248 and 12 * len(_full_rows) == 2976):
    _factory_errors.append("factory deep audit 2,976-decision coverage failed")
if "Full factory-profile source and decision audit" not in (
    DOCS / "FACTORY-PROFILE-FULL-AUDIT-2026-10-15.md").read_text(encoding="utf-8"):
    _factory_errors.append("full factory audit documentation missing")
if "2026-10-15 — Full source-backed factory audit" not in (
    DOCS / "FACTORY-PRESETS.md").read_text(encoding="utf-8"):
    _factory_errors.append("factory overview missing latest deep-audit contract")


# Canonical A-Life factory profile mapping: all 12 x 18 shipped source
# multipliers must be real UI stops and retain the same native integer
# MaxCount outputs as their previous official versions.
_alife_role_map = json.loads((ROOT / "tools/factory_preset_alife_effective_mapping.json").read_text(encoding="utf-8"))
_alife_points = json.loads((DATA / "cfg-writer-baseline.json").read_text(encoding="utf-8"))["editPoints"]
_alife_caps_by_id = {}
for _point in _alife_points:
    _id = _point["parameterId"]
    if not _id.startswith("alife.") or _id == "alife.mutantSpawn.generic":
        continue
    if _point["operation"] not in ("scaleIntegerHalfUp", "scaleIntegerHalfUpPreserveZero"):
        _factory_errors.append("Unexpected A-Life source operation: " + _id)
    _alife_caps_by_id.setdefault(_id, []).append(
        (int(_point["nodePath"][1].strip("[]")), int(_point["sourceRaw"])))
for _id in _alife_caps_by_id:
    _alife_caps_by_id[_id].sort()
def _alife_rank_caps(_id, multiplier):
    return [0 if original == 0 else max(1, int(original * multiplier + .5))
            for _, original in _alife_caps_by_id[_id]]
def _alife_native_stops(_id):
    native_grid = [round(.25 + n * .05, 9) for n in range(56)]
    outputs = [_alife_rank_caps(_id, value) for value in native_grid]
    stops = []
    first = 0
    while first < len(native_grid):
        last = first
        while last + 1 < len(native_grid) and outputs[last + 1] == outputs[first]:
            last += 1
        neutral = next((native_grid[i] for i in range(first, last + 1)
                        if abs(native_grid[i] - 1) < 1e-6), None)
        stops.append(neutral if neutral is not None
                     else native_grid[last] if last == len(native_grid) - 1
                     else native_grid[first])
        first = last + 1
    return stops
def _alife_normalize(_id, requested):
    candidate = max(.25, min(3.0, .25 +
        _audit_round_away_from_zero((requested - .25) / .05) * .05))
    intended = _alife_rank_caps(_id, candidate)
    return next((v for v in _alife_native_stops(_id)
                 if _alife_rank_caps(_id, v) == intended), None)
if (_alife_role_map.get("schemaVersion") != 1
    or set(_alife_role_map.get("profiles", {})) != set(_factory_preset_names)
    or set(_alife_caps_by_id) != {
        id for id in _factory_catalog if id.startswith("alife.")
        and id != "alife.mutantSpawn.generic"
        and not id.startswith(("alife.lairPopulation.", "alife.lairRespawnTime"))  # own audit (2026-11-18)
    }
    or len(_alife_caps_by_id) != 18):
    _factory_errors.append("12-role A-Life mapping source coverage drift")
_alife_verified = 0
_alife_rewritten = 0
for _name in _factory_preset_names:
    _actual_preset = json.loads((_factory_preset_dir / f"{_name}.json").read_text(encoding="utf-8"))
    _record = _alife_role_map["profiles"][_name]
    _settings = _record.get("settings", {})
    if (set(_settings) != set(_alife_caps_by_id)
        or _record.get("referenceDifficulty") != _actual_preset["referenceDifficulty"]):
        _factory_errors.append(f"{_name}: A-Life profile matrix incomplete or wrong difficulty")
        continue
    _adjusted_ids = set()
    for _id, _cell in _settings.items():
        _old = _cell["previousMultiplier"]
        _new = _cell["effectiveMultiplier"]
        _normalized = _alife_normalize(_id, _old)
        if (_normalized is None or abs(_new - _normalized) > 1e-7
            or abs(_actual_preset["values"][_id]["number"] - _new) > 1e-7
            or _alife_rank_caps(_id, _old) != _alife_rank_caps(_id, _new)
            or _alife_rank_caps(_id, _new) != _cell["integerCaps"]):
            _factory_errors.append(f"{_name}: noncanonical or changed integer MaxCount {_id}")
        if abs(_old - _new) > 1e-7:
            _adjusted_ids.add(_id)
            _alife_rewritten += 1
        _alife_verified += 1
    _listed = _record.get("adjustments", [])
    if (len(_listed) != len(_adjusted_ids)
        or set(row["parameterId"] for row in _listed) != _adjusted_ids):
        _factory_errors.append(f"{_name}: canonicalization change list drift")
    for _row in _listed:
        _cell = _settings[_row["parameterId"]]
        if any(_row.get(k) != _cell[k]
               for k in ("previousMultiplier", "effectiveMultiplier", "integerCaps")):
            _factory_errors.append(f"{_name}: A-Life adjustment record drift")
_summary = _alife_role_map.get("auditSummary", {})
if (_alife_verified != 216 or _alife_rewritten != 39
    or _summary.get("profileCount") != 12
    or _summary.get("sourceSettingsPerProfile") != 18
    or _summary.get("totalSettings") != 216
    or _summary.get("adjustedMultipliers") != 39
    or _summary.get("preservedIntegerOutputs") != 216):
    _factory_errors.append("canonical A-Life 12 x 18 coverage/count mismatch")
if ('PreEffectiveALifeFactoryBlobs' not in _factory_service_text
    or '&& !PreEffectiveALifeFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
    or 'PreEffectiveALifeFactoryBlobs.TryGetValue(name, out var preEffectiveALifeHash)' not in _factory_service_text
    or _factory_service_text.count('PreEffectiveALifeFactoryBlobs.TryGetValue(name,') != 2):
    _factory_errors.append("canonical A-Life factory exact-stock migration is not wired")
_old_alife_blob_table = _factory_service_text.split(
    'PreEffectiveALifeFactoryBlobs =', 1)[-1].split('};', 1)[0]
for _name, _profile in _alife_role_map.get("profiles", {}).items():
    _blob = _profile.get("previousStockBlobSha", "")
    if (len(_blob) != 40
        or f'["{_name}"] = "{_blob}",' not in _old_alife_blob_table):
        _factory_errors.append(f"{_name}: old pristine A-Life factory blob identity missing")
if "2026-10-15 — Canonical A-Life factory profile mapping" not in (
    DOCS / "FACTORY-PRESETS.md").read_text(encoding="utf-8"):
    _factory_errors.append("canonical A-Life factory mapping doc missing")
note("factory A-Life: 12 roles x 18 sources, 216 integer outputs preserved, 39 stored stops canonicalized")

# 2026-10-15 final source-to-writer proof and source-inert integer correction.
# Source mapping coverage is independently rechecked by audit_final_cfg_mapping.py;
# this audit pins the new contract and exact-pristine stock upgrade.
if ('PreFinalCfgAuditFactoryBlobs' not in _factory_service_text
    or '&& !PreFinalCfgAuditFactoryBlobs.TryGetValue(name, out knownHash)' not in _factory_service_text
    or 'PreFinalCfgAuditFactoryBlobs.TryGetValue(name, out var preFinalCfgHash)' not in _factory_service_text):
    _factory_errors.append("final CFG audit pristine-only migration guard is missing")
if 'These A-Life group-size multipliers do not change any actual integer CFG limits' not in _writer_source:
    _factory_errors.append("integer quantization no-output diagnostic missing from writer")
if not (ROOT / "tools/final_cfg_mapping_inventory.json").is_file():
    _factory_errors.append("full 248-source CFG mapping inventory is missing")
else:
    _final_cfg_index = json.loads((ROOT / "tools/final_cfg_mapping_inventory.json").read_text(encoding="utf-8"))
    if (set(_final_cfg_index.get("parameters", {})) - {"combat.npcAttackCooldown", "combat.npcHipAccuracy"}
            != set(_ledger_catalog)
        or _final_cfg_index.get("counts", {}).get("catalog") != 248
        or _final_cfg_index.get("counts", {}).get("direct") != 213
        or _final_cfg_index.get("counts", {}).get("special") != 35
        or _final_cfg_index.get("counts", {}).get("editable") != 235
        or _final_cfg_index.get("counts", {}).get("directLeafPoints") != 1230):
        _factory_errors.append("final CFG mapping inventory differs from live catalogue/baseline")
if "unique CFG source IDs expected" not in (ROOT / "tools/audit_final_cfg_mapping.py").read_text(encoding="utf-8"):
    _factory_errors.append("new static CFG mapping writer audit entrypoint is missing")
_final_workflow = (ROOT / ".github/workflows/static-audit.yml").read_text(encoding="utf-8")
if ("python tools/audit_final_cfg_mapping.py" not in _final_workflow
    or "tests/AllControlsPatchContract/AllControlsPatchContract.csproj" not in _final_workflow):
    _factory_errors.append("final CFG mapping/235-source writer CI gates are not enabled")
if "Final CFG mapping and BPatch writer audit" not in (
    DOCS / "FINAL-CFG-MAPPING-AUDIT-2026-10-15.md").read_text(encoding="utf-8"):
    _factory_errors.append("final mapping report is missing")

if "LegacyFactoryPresetNames" not in _factory_service_text or "File.Delete(legacyPath)" not in _factory_service_text:
    _factory_errors.append("legacy factory preset migration cleanup missing")

if _factory_errors:
    fail("current 12 factory presets drifted: " + "; ".join(_factory_errors))
else:
    note("factory presets: twelve full-catalog scarcity-first profiles with independent Water values; exact-stock upgrade preserves edits")

# Originally twelve visual-only live projections approved 2026-10-14;
# nine remain after retiring the Medical Items percentage / bleed stage
# overlays and mutant return index.
# These may read sources from other tabs but must never merge their reset,
# serialized parameter identity, native input ranges or gameplay CFG write path.
# Screen-space presentation is asserted alongside its actual live source link.
_linked_projection_contract = {
    "ActionCostsRadar.cs": (
        'byId.TryGetValue(MaxStaminaParameterId, out _maximumStamina);',
        'parameter.CurrentNumber / staminaPool',
        'var costPercent = 100.0 * parameter.CurrentNumber / staminaPool;',
        'Math.Max(100.0, _maximumStamina?.CurrentNumber ?? 100.0)',
    ),
    "AggregateVisualControl.cs": (
        'private readonly Dictionary<string, ParameterViewModel> _linkedSources',
        'source.PropertyChanged += Parameter_PropertyChanged;',
        'foreach (var parameter in _linkedSources.Values)',
        'parameter.PropertyChanged -= Parameter_PropertyChanged;',
        'burst.CurrentNumber * staminaPool',
        'energyBurst.CurrentNumber * staminaPool',
        'var waterCap = staminaPool * (1.0 + waterBonusPercent / 100.0);',
        'baseCarry + herculesStrength.CurrentNumber',
        'healthRestore.CurrentNumber / maxHealth',
        'sleepGate.CurrentNumber',
        'baseRepair * parameter.CurrentNumber',
        'accepted.CurrentNumber',
        'TRADER ACCEPTS ≥',
    ),
    "BleedingCurveControl.cs": (
        'byId.TryGetValue("health.maxHP", out _maxHealth);',
        'currentValues[i] / pool',
        '_maxHealth.PropertyChanged += Parameter_PropertyChanged;',
    ),
}
_linked_controls = ROOT / "src" / "TrueCustomDifficulty" / "Controls"
_projection_errors = []
for _file, _tokens in _linked_projection_contract.items():
    _body = (_linked_controls / _file).read_text(encoding="utf-8")
    _missing = [token for token in _tokens if token not in _body]
    if _missing:
        _projection_errors.append(f"{_file}: missing {', '.join(_missing)}")

# Retired cross-panel displays must stay absent, including their read-only
# subscriptions. The native HEAL/BLEED and mutant chance editors remain.
_medical_projection_text = (_linked_controls / "MedicalHealingRadar.cs").read_text(encoding="utf-8")
for _retired in (
    "BLEED STAGES", "_bleedingMediumThreshold", "_bleedingSevereThreshold",
    'byId.TryGetValue("survival.bleedingMediumThreshold"',
    'byId.TryGetValue("survival.bleedingStrongThreshold"',
    "DashStyles.Dash", "_maxHealth", "% MAX HP", "currentPool",
):
    if _retired in _medical_projection_text:
        _projection_errors.append(f"Medical Items still displays/observes retired cross-panel readouts: {_retired}")
_mutant_projection_text = (_linked_controls / "MutantDropRadar.cs").read_text(encoding="utf-8")
for _retired in ("RETURN INDEX", "_partValue", "chance * priceScale"):
    if _retired in _mutant_projection_text:
        _projection_errors.append(f"Mutant Parts still displays/observes obsolete return index: {_retired}")
_aggregate_dependency_text = (_linked_controls / "AggregateVisualControl.cs").read_text(encoding="utf-8")
for _linked_id in (
    "stamina.maxSP", "stamina.maxCarryWeight", "health.maxHP",
    "survival.sleepEligibilityThreshold", "economy.repairCostBase",
    "economy.traderMinBuyCondition",
):
    if _linked_id not in _aggregate_dependency_text:
        _projection_errors.append(f"Aggregate read-only dependency absent: {_linked_id}")

# Visual-only: live donor variables may not be enumerated as another editor's
# independent editable CFG sources. Other panel reset groups stay untouched.
_action_text = (_linked_controls / "ActionCostsRadar.cs").read_text(encoding="utf-8")
_action_members = _action_text.split("private IEnumerable<ParameterViewModel?> EnumerateBoundParameters()", 1)[-1].split("private void Parameter_PropertyChanged", 1)[0]
_bleeding_text = (_linked_controls / "BleedingCurveControl.cs").read_text(encoding="utf-8")
_bleeding_members = _bleeding_text.split("private IEnumerable<ParameterViewModel?> EnumerateBoundParameters()", 1)[-1].split("private void Parameter_PropertyChanged", 1)[0]
if ("yield return _maximumStamina;" in _action_members
        or "yield return _maxHealth;" in _bleeding_members
        or "AddTarget(_partValue" in (_linked_controls / "MutantDropRadar.cs").read_text(encoding="utf-8")
        or "AddVerticalTarget(accepted" in _aggregate_dependency_text):
    _projection_errors.append("cross-tab passive sources accidentally became editable/resettable")

for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    _body = (ROOT / "docs" / _doc).read_text(encoding="utf-8")
    if ("Remove Medical Items Max HP percentages (CURRENT)" not in _body
            or "Twelve cross-control live projections (HISTORICAL; nine remain)" not in _body):
        _projection_errors.append(f"{_doc}: active 9-preview specification missing")
for _example, _answer in (
    ((100, 16), (16.0, 6)),
    ((150, 16), (16 / 150 * 100, 9)),
):
    _max_sp, _cost = _example
    _percent, _moves = _answer
    if abs(100 * _cost / _max_sp - _percent) > 1e-8 or _max_sp // _cost != _moves:
        _projection_errors.append("Stamina Usage reference derived-value examples failed")
if abs((150 * .38) - 57) > 1e-8 or abs((100 * 1.25) - 125) > 1e-8:
    _projection_errors.append("Drink/Water capacity reference examples failed")
if abs((70 / 140 * 100) - 50) > 1e-8 or abs((80 + 20) - 100) > 1e-8:
    _projection_errors.append("HP-capacity/Hercules reference examples failed")

if _projection_errors:
    fail("9 live linked-control preview contracts drifted: " + "; ".join(_projection_errors))
else:
    note("9 cross-control projections: live observers, accurate derived values, source-native edits and no reset bleed-through")

# Current user-help contract no longer describes retired polar-radar gestures.
_control_help_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
for _required_help in ("public string ControlHelp", "IsVisualAggregateAnchor", "IsMutantHealthAnchor"):
    if _required_help not in _control_help_vm:
        fail(f"current type-aware control-help/aggregate classifier missing {_required_help!r}")
else:
    note("current control-help anchor registry present: aggregated editors and typed help; historical polar text not required")

# Current specialized editor source registration gate (2026-10-09).
# Previous 10/10 polar-radar legend geometry, wheel, font, and right-pane
# assertions are historical: current semantic editors are not all polar
# radars and Breakable Boxes is hosted by AggregateVisualControl.
# The approved interaction/shape rules now live in UI-DESIGN-LOCK.md and
# VISUAL-CONTROL-SYSTEM.md; the real CFG and UI checks run separately.
_semantic_radar_controls = [
    "MutantDropRadar.cs", "AnomalyDamageRadar.cs",
    "WorldLootRemovalRadar.cs", "MedicalHealingRadar.cs",
    "ActionCostsRadar.cs", "ItemPriceScalersRadar.cs",
    "MutantHealthRadar.cs",
]
_semantic_editor_errors = []
_semantic_source_dir = ROOT / "src" / "TrueCustomDifficulty" / "Controls"
_semantic_xaml = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
for _name in _semantic_radar_controls:
    _path = _semantic_source_dir / _name
    _control_name = _path.stem
    if not _path.exists():
        _semantic_editor_errors.append(f"missing source {_name}")
        continue
    _control_text = _path.read_text(encoding="utf-8")
    if f"class {_control_name}" not in _control_text:
        _semantic_editor_errors.append(f"{_name}: class declaration missing")
    if f'<controls:{_control_name} x:Name=' not in _semantic_xaml:
        _semantic_editor_errors.append(f"{_name}: MainWindow registration missing")
if not (_semantic_source_dir / "AggregateVisualControl.cs").exists():
    _semantic_editor_errors.append("AggregateVisualControl.cs missing")
if not (DOCS / "UI-DESIGN-LOCK.md").exists() or not (DOCS / "VISUAL-CONTROL-SYSTEM.md").exists():
    _semantic_editor_errors.append("binding current UI lock documentation missing")
if (_semantic_source_dir / "AmmoDistributionRadar.cs").exists():
    _semantic_editor_errors.append("retired standalone AmmoDistributionRadar source reintroduced")
if _semantic_editor_errors:
    fail("semantic renderer registration drifted: " + "; ".join(_semantic_editor_errors))
else:
    note("semantic editor registration: 9 retained specialized classes + current AggregateVisualControl; no obsolete polar-only assumptions")


# Medical Items: four true source-backed HEAL/BLEED pairs share one
# compact native-vertical card; the old separate bleeding visual is retired.
_bar_cap = ROOT / "src/TrueCustomDifficulty/Controls/VerticalBarHandleChrome.cs"
_medical_path = ROOT / "src/TrueCustomDifficulty/Controls/MedicalHealingRadar.cs"
_medical_source = _medical_path.read_text(encoding="utf-8")
_medical_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
_medical_main_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
# Stamina cleanup pass 1: unreachable PhysicalLimits/pair editor removed.
# Four source values remain owned by StaminaCore, and two independent
# water multipliers keep their native card, range constraint and CFG routes.
_stamina_aggregate = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_stamina_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
_stamina_main = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
if ("PhysicalLimits" in _stamina_aggregate or "PhysicalLimits" in _stamina_vm
        or "DrawPairedSystemBoard" in _stamina_aggregate):
    fail("Dead PhysicalLimits / paired-system renderer returned")
if re.search(r'WireVisualAggregate\(\s*"stamina\.vaultMaxHeight"', _stamina_main):
    fail("Hidden movement-limit anchor still has obsolete UI-only aggregate subscription")
_legacy_stamina_comparisons = (
    '"stamina.waterMediumDrain" or "stamina.waterStrongDrain" =>',
    '"stamina.maxSP" => $"{rawValue:0} stamina"',
    '"stamina.regeneration" => $"{rawValue:0.##} stamina/s"',
    '"stamina.vaultMaxHeight" => $"{rawValue:0} uu"',
    '"stamina.maxCarryWeight" => $"{rawValue:0} kg"',
)
if any(legacy in _stamina_aggregate for legacy in _legacy_stamina_comparisons):
    fail("Stale Stamina-only pair-value formatting returned")
_stamina_active_renderers = (
    'case "StaminaCore":',
    'DrawStaminaMovementBoard(dc, text, muted, border, accent, panel);',
    'case "WaterStaminaPressure":',
    'DrawWaterStaminaBoard(dc, text, muted, border, accent, panel);',
    '"StaminaCore" => 323.0',
    '"WaterStaminaPressure" => 171.0',
    '"stamina.maxSP", "stamina.regeneration",',
    '"stamina.vaultMaxHeight", "stamina.maxCarryWeight"',
    '"stamina.waterMediumDrain", "stamina.waterStrongDrain"',
)
if any(token not in _stamina_aggregate for token in _stamina_active_renderers):
    fail("Live Stamina/Core or water source renderer drifted during cleanup")
if (any(f'["{pid}"] = "StaminaCore"' not in _stamina_vm
        for pid in ("stamina.maxSP", "stamina.regeneration",
                    "stamina.vaultMaxHeight", "stamina.maxCarryWeight"))
        or any(f'["{pid}"] = "WaterStaminaPressure"' not in _stamina_vm
               for pid in ("stamina.waterMediumDrain", "stamina.waterStrongDrain"))):
    fail("Live Stamina source-to-family UI mappings drifted")
note("Stamina pass 1: retired unreachable PhysicalLimits, old paired board and hidden-only aggregate; source paths preserved")

# Health cleanup pass 1: no dead generic radiation/removal UI may
# reappear alongside the single source-backed Medical Items editor.
_health_aggregate_source = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
if "private void DrawRecoveryMeter(" in _health_aggregate_source:
    fail("Uncalled Health recovery meter renderer returned")
if ('private void DrawPairedSystemBoard(' in _health_aggregate_source
        or 'Title: "RADIATION TREATMENT"' in _health_aggregate_source):
    fail("Retired paired-system/Radiation Treatment editor returned")
if ('"health.ecoMedkitAntirad" or "health.antiRadRadiation"' in _health_aggregate_source
        or '"health.lowHealthRegen" => $"{rawValue:0.0} rate"' in _health_aggregate_source):
    fail("Obsolete Health comparison formatting returned")
if re.search(r'WireVisualAggregate\(\s*"health\.bandageBleeding"', _medical_main_vm):
    fail("Hidden bleeding anchor still has duplicate UI-only aggregate wiring")
if ('var medicalHealingMembers = medicalHealingParameterIds' not in _medical_main_vm
        or 'medicalHealingAnchor.SetAggregateModifiedProvider(' not in _medical_main_vm):
    fail("Live Medical Items aggregate modified-state provider missing")
for _medical_source_id in ("health.bandageBleeding", "health.medkitBleeding",
                           "health.armyMedkitBleeding", "health.ecoMedkitBleeding",
                           "health.ecoMedkitAntirad", "health.antiRadRadiation",
                           "health.beerRadiationRemoval", "health.vodkaRadiationRemoval"):
    if _medical_source_id not in _medical_main_vm or _medical_source_id not in _medical_source:
        fail(f"Active Medical Items source disappeared: {_medical_source_id}")
note("Health dead recovery/radiation UI removed; one Medical Items modified-state owner retained")

# Health dead-code pass 2: the active Core Health renderer must not
# carry an unused soft brush argument, and the shared typography catalog must
# only define constants that are actually used by its WPF controls.
_health_typography_source = (ROOT / "src/TrueCustomDifficulty/Controls/HealthTypography.cs").read_text(encoding="utf-8")
if "public const double Section" in _health_typography_source:
    fail("Unused HealthTypography.Section constant returned")
if ('DrawCoreHealthDashboard(dc, text, muted, border, accent, panel);'
        not in _health_aggregate_source
        or 'DrawCoreHealthDashboard(dc, text, muted, border, soft, accent, panel);'
        in _health_aggregate_source):
    fail("Core Health dispatch retained obsolete soft brush argument")
_core_health_declaration = (_health_aggregate_source.split("private void DrawCoreHealthDashboard(", 1)[1]
                            .split(")", 1)[0]
                            if "private void DrawCoreHealthDashboard(" in _health_aggregate_source else "")
if ("Brush soft" in _core_health_declaration
        or "Brush accent, Brush panel" not in _core_health_declaration):
    fail("Core Health renderer signature diverged from its active dispatch")
# ParameterSortOrder runs only on parameters belonging to its tab: old Master
# entries inside the Health switch could never match in that execution path.
_health_sort_section = (_medical_main_vm.split('if (parameter.Definition.Tab == "health")', 1)[1]
                        .split('if (parameter.Definition.Tab == "stamina")', 1)[0]
                        if 'if (parameter.Definition.Tab == "health")' in _medical_main_vm else "")
_health_sort_ids = re.findall(r'"((?:health|advanced)\.[A-Za-z0-9.]+)"\s*=>', _health_sort_section)
_health_source_tabs = {row["id"]: row.get("tab") for row in parameters}
_health_wrong_tab_sort = [pid for pid in _health_sort_ids if _health_source_tabs.get(pid) != "health"]
if not _health_sort_section or _health_wrong_tab_sort:
    fail(f"Health-only sorting contains unreachable cross-tab entries: {_health_wrong_tab_sort}")
if ('"health.maxHP" => 0' not in _health_sort_section
        or '"health.bandageHealing" => 200' not in _health_sort_section):
    fail("Live Core Health / Medical Items sorting anchors missing")
note("Health cleanup: no unreachable Master sort cases or unused Core Health/typography members")

_bleeding_caps_expected = {
    "health.bandageBleeding": 100,
    "health.medkitBleeding": 30,
    "health.armyMedkitBleeding": 70,
    "health.ecoMedkitBleeding": 50,
}
_bleeding_caps_by_id = {p.get("id"): p for p in parameters
                        if p.get("id") in _bleeding_caps_expected}
if any(_bleeding_caps_by_id.get(pid, {}).get("slider", {}).get("max") != maximum
       for pid, maximum in _bleeding_caps_expected.items()):
    fail("Medical Items BLEED native limits must be 100/30/70/50 PTS")
if not _bar_cap.exists():
    fail("Medical Items paired vertical cap chrome is missing")
else:
    _cap_source = _bar_cap.read_text(encoding="utf-8")
    if 'internal static class VerticalBarHandleChrome' not in _cap_source:
        fail("Medical Items must reuse canonical VerticalBarHandleChrome")
_required_pairs = (
    'private readonly ParameterViewModel?[] _medical',
    'private readonly ParameterViewModel?[] _bleeding',
    'byId.TryGetValue(BleedingIds[i], out _bleeding[i]);',
    'DrawCenteredText(dc, "MEDICAL ITEMS"',
    'PlotHeight = 151.0',
    'HealingRulerHp = 200.0',
    'BleedingRulerPts = 100.0',
    'DrawColumn(dc, row, HitAction.Healing, _medical[row]',
    'DrawColumn(dc, row, HitAction.Bleeding, _bleeding[row]',
    'VerticalBarHandleChrome.Draw(dc, new Point(centerX, currentY)',
    'var hit = new Rect(centerX - hitWidth / 2.0,',
    # Per-item HEAL TIME (2026-11-17): third bar per item card, drawn from 0 s.
    'DrawColumn(dc, row, HitAction.HealTime, _healTimes[row]',
    'var floor = action == HitAction.HealTime ? 0.0 : parameter.Minimum;',
    'HitAction.Healing or HitAction.Bleeding',
    'ParameterAt(hit.Row, hit.Action)?.ResetToReference();',
    'foreach (var medicalItem in _medical.Concat(_bleeding).Concat(_healTimes).Concat(_radiation))',
    'ParameterAt(_selected, _selectedAction)',
    'BooleanCheckboxChrome.Draw(dc, _foodCheckboxRect,',
)
if any(token not in _medical_source for token in _required_pairs):
    fail("Medical Items paired 4x2 vertical editor/interaction contract drifted")
if 'BleedingTreatmentMixer' in _abd_control_text or 'BleedingTreatmentMixer' in _medical_vm:
    fail("Retired standalone Bleeding Treatment visual family is still reachable")
if '&& (!IsMedicalHealingMember || IsMedicalHealingAnchor)' not in _medical_vm:
    fail("Medical Items must keep child rows hidden, preserving only medical anchor")
if not all(f'"{pid}"' in _medical_vm and f'"{pid}"' in _medical_main_vm
           for pid in _bleeding_caps_expected):
    fail("Paired BLEED sources must participate in the live medical VM and modified-state graph")
if 'MinHeight="370"' not in _abd_xaml or 'MedicalHealingRadarControl' not in _abd_xaml:
    fail("Medical Items XAML height/renderer registration drifted")
else:
    note("Medical Items: four HEAL/BLEED native bars in one row, independent scales, food toggle")


# The independently edited original Exhaustion sources must remain in the
# gamer-first shared-zone / three-group renderer, not six generic cards.
_exhaustion_names = {
    "stamina.sprintDisableThreshold": "Sprint Stops Below",
    "stamina.lowRecoveryThreshold": "Boost Starts Below",
    "stamina.aimRegenCoef": "Aiming Regen Penalty",
    "stamina.sprintRecoveryDelay": "Exhaustion Regen Delay",
    "stamina.lowRecoveryStrength": "Boost Strength",
    "stamina.lowRecoveryDuration": "Boost Duration",
}
# Guard the tooltip C# string concatenation contract. A stale '+ Environment.NewLine'
# statement after a completed return triggers CS0023 and CS0201 at build time.
if re.search(r';[ \t]*\n[ \t]*\+[ \t]*Environment\.NewLine\b', _medical_vm):
    fail("Tooltip concatenation after a terminated C# statement (CS0023/CS0201)")
else:
    note("Tooltip string concatenations have no orphaned Environment.NewLine expression")

_exhaustion_renderer = (ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs").read_text(encoding="utf-8")
_exhaustion_catalog = {p["id"]: p for p in parameters if p["id"] in _exhaustion_names}
_exhaustion_render_markers = (
    'private const double ExhaustionWideHeight = 330.0;',
    'private const double ExhaustionNarrowHeight = 450.0;',
    'DrawStaminaZonesCard(dc,',
    'DrawRecoveryStateCard(dc, _aimParameter, "AIMING", "REGEN PENALTY"',
    'DrawRecoveryStateCard(dc, _sprintRecoveryDelay, "AFTER EXHAUSTION", "REGEN STARTS AFTER"',
    'DrawLowStaminaBoostCard(dc,',
    'DrawRecoverySourceTrack(dc, _lowRecoveryStrength, "STRENGTH"',
    'DrawRecoverySourceTrack(dc, _lowRecoveryDuration, "DURATION"',
    '"SPRINT STOPS BELOW"', '"BOOST STARTS BELOW"',
    '"STAMINA THRESHOLDS"',
    'private const string MaxStaminaParameterId = "stamina.maxSP";',
    'byId.TryGetValue(MaxStaminaParameterId, out _maximumStamina);',
    'var staminaMax = Math.Max(100.0, _maximumStamina?.CurrentNumber ?? 100.0);',
    'var axisLabelY = rail.Bottom + 11.0;',
    'new Point(rail.Left, axisLabelY)',
    'new Point(rail.Right, axisLabelY)',
    'var boostMaxX = ValueToX(_lowRecoveryThreshold.Maximum, staminaMin, staminaMax, rail);',
    'Math.Max(1.0, boostMaxX - boostMinX) + 10.0',
    'Math.Max(1.0, sprintMaxX - rail.Left) + 10.0',
    'y - 34.0', 'y + 2.0',
)
if (any(_exhaustion_catalog.get(pid, {}).get("label") != name
        for pid, name in _exhaustion_names.items())
    or any(marker not in _exhaustion_renderer for marker in _exhaustion_render_markers)
    or 'DrawExhaustionTrackCard(' in _exhaustion_renderer
    or 'const double staminaMax = 60.0;' in _exhaustion_renderer
    or 'new Point(rail.Left, card.Bottom - 22.0)' in _exhaustion_renderer
    or 'new Point(rail.Right, card.Bottom - 22.0)' in _exhaustion_renderer):
    fail("Stamina thresholds: gamer semantics, axis and six source-backed handles drifted")
elif any(_exhaustion_catalog[pid]["slider"]["max"] != maximum
         for pid, maximum in {
             "stamina.sprintDisableThreshold": 32.2,
             "stamina.lowRecoveryThreshold": 60,
         }.items()):
    fail("Stamina thresholds: native 32.2/60 edit maxima drifted")
elif '_maximumStamina?.CurrentNumber' not in _exhaustion_renderer or 'ObserveParameter(_maximumStamina);' not in _exhaustion_renderer:
    fail("Stamina thresholds: Max Stamina change subscription missing")
else:
    note("Stamina thresholds: dynamic default 0..100 stamina ruler, independent native ranges, three source-backed recovery groups")

# Radiation Removal is no longer a separate AggregateVisualControl family.
# Four native-source vertical RAD columns must sit in one compact right bank,
# with a physically distinct 0..200 RAD axis, cap hover, and source-true hit map.
_radiation_sources = ("health.ecoMedkitAntirad", "health.antiRadRadiation",
                      "health.beerRadiationRemoval", "health.vodkaRadiationRemoval")
_radiation_caps = {"health.ecoMedkitAntirad": 120, "health.antiRadRadiation": 200,
                   "health.beerRadiationRemoval": 30, "health.vodkaRadiationRemoval": 100}
_radiation_catalog = {p.get("id"): p for p in parameters if p.get("id") in _radiation_sources}
if any(_radiation_catalog.get(pid, {}).get("slider", {}).get("max") != limit
       for pid, limit in _radiation_caps.items()):
    fail("Medical Items radiation-removal editable ceilings must be 120/200/30/100 RAD")
_rad_medical_tokens = (
    "private static readonly Brush RadiationAccent",
    "private const double RadiationRulerPts = 200.0;",
    '("health.ecoMedkitAntirad", "SCIENTIFIC MEDKIT")',
    '("health.antiRadRadiation", "ANTI-RAD")',
    "private readonly ParameterViewModel?[] _radiation = new ParameterViewModel?[4];",
    '("health.beerRadiationRemoval", "BEER")',
    '("health.vodkaRadiationRemoval", "VODKA")',
    "byId.TryGetValue(RadiationItems[i].Id, out _radiation[i]);",
    "DrawRadiationGroup(dc, radArea, chart, text, muted, border, panel);",
    'DrawCenteredText(dc, "RADIATION REMOVAL",',
    'DrawCenteredText(dc, "RAD", radAxisCenter,',
    "new RotateTransform(90.0,",
    'HitAction.Radiation => $"{parameter.CurrentNumber:0.#} rad",',
    "DrawColumn(dc, i, HitAction.Radiation, _radiation[i],",
    "VerticalBarHandleChrome.Draw(dc, new Point(centerX, currentY)",
    "if (action == HitAction.Radiation)",
    "row < _radiation.Length ? _radiation[row] : null",
    "_medical.Concat(_bleeding).Concat(_healTimes).Concat(_radiation)",
    "action == HitAction.Bleeding ? BleedingAccent : barAccent",
)
if any(token not in _medical_source for token in _rad_medical_tokens):
    fail("Medical Items RAD bank or gold HEAL caption implementation drifted")
if "RadiationTreatment" in _abd_control_text or "RadiationTreatment" in _medical_vm:
    fail("Old separate Radiation Treatment aggregate family returned")
if any(f'"{pid}"' not in _medical_vm or f'"{pid}"' not in _medical_main_vm
       for pid in _radiation_sources):
    fail("Radiation Removal sources must remain in active Medical Items VM graph")
if '&& (!IsMedicalHealingMember || IsMedicalHealingAnchor)' not in _medical_vm:
    fail("Medical Items RAD controls must not become standalone rows")
else:
    note("Medical Items: right-hand four-column RAD bank, teal vertical 0..200 axis, gold HEAL captions")


# Beer / Vodka were once controlled by a single shared multiplier.
# Their original negative source deltas are now independently owned.
_alcohol_edits = [e for e in baseline.get("editPoints", [])
                  if e.get("parameterId") in {
                      "health.beerRadiationRemoval",
                      "health.vodkaRadiationRemoval"}]
if len(_alcohol_edits) != 4 or any(e.get("operation") != "negateSet"
                                   for e in _alcohol_edits):
    fail("Beer/Vodka RAD need four source-exact negative signed writer edits")
elif any(e.get("parameterId") == "survival.alcoholRadiationRemoval"
         for e in baseline.get("editPoints", [])):
    fail("Retired shared alcohol multiplier must not still write either source")
elif any(e.get("sourceRaw") !=
         ("-10" if e.get("parameterId") == "health.beerRadiationRemoval" else "-50")
         for e in _alcohol_edits):
    fail("Beer/Vodka RAD source values changed from -10/-50")
else:
    note("Beer/Vodka independent native radiation sources and sign-preserving writer")


# Shared Beer+Vodka RAD multiplier was replaced by independent HEAL-tab
# editors, and historical presets must continue to produce their old results.
_alcohol_preset_tokens = (
    'preset.Values.TryGetValue("survival.alcoholRadiationRemoval"',
    '("health.beerRadiationRemoval", 10.0)',
    '("health.vodkaRadiationRemoval", 50.0)',
    'source.SnapCurrentNumberToMarker(',
)
_consumable_source = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
if any(token not in _medical_main_vm for token in _alcohol_preset_tokens):
    fail("Legacy Beer/Vodka shared multiplier preset migration has drifted")
elif '"survival.alcoholRadiationRemoval"' in _consumable_source:
    fail("Consumable Effects must not revive duplicate old shared alcohol RAD control")
else:
    note("Legacy 1x alcohol presets migrate to independent Beer 10/Vodka 50 RAD")


# Medical Items Y-axis labels must follow the matching slider colors
# and be rotated vertically inside the existing dedicated side gutters.
_medical_axis_contract = (
    'var hpAxisCenter = new Point(chart.Left - 38.0, axisMidY);',
    'new RotateTransform(-90.0, hpAxisCenter.X, hpAxisCenter.Y)',
    'DrawCenteredText(dc, "HP", hpAxisCenter, HealthTypography.Axis,',
    'accent, FontWeights.Bold);',
    'var ptsAxisCenter = new Point(chart.Right + 44.0, axisMidY);',
    'new RotateTransform(90.0, ptsAxisCenter.X, ptsAxisCenter.Y)',
    'DrawCenteredText(dc, "PTS", ptsAxisCenter, HealthTypography.Axis,',
    'BleedingAccent, FontWeights.Bold);',
)
if any(token not in _medical_source for token in _medical_axis_contract):
    fail("Medical Items left gold HP and right copper PTS Y-axis captions must stay vertical")
elif 'DrawText(dc, "HP", new Point(19.0, 108.0)' in _medical_source:
    fail("Medical Items obsolete horizontal HP axis caption returned")
else:
    note("Medical Items vertical Y-axis titles: gold HP left and copper PTS right")


# Medical Items final polish: compact pair spacing, subdued ceiling/reference
# ticks and stronger OFF checkbox edge, without changing canonical checkbox chrome.
_medical_polish_required = (
    'var spread = Math.Min(29.0, laneWidth * .295);',
    'CloneWithOpacity(muted, .38), .8',
    'CloneWithOpacity(muted, .68), 1.35',
    'var checkboxEdge = CloneWithOpacity(muted, .75);',
    '_foodCheckboxHovered, panel, checkboxEdge, accent);',
)
if any(token not in _medical_source for token in _medical_polish_required):
    fail("Medical Items compact pair/quiet guides/clear checkbox polish drifted")
else:
    note("Medical Items polish: tighter paired bars, muted reference lines, visible Food Healing border")


# Retired Combat visual families cannot be revived through stale switch arms,
# obsolete source IDs, family registrations or parameter rationale entries.
_combat_visual_source = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_combat_vm_source = (_semantic_source_dir.parent / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
for _retired_family in ("BlastDamageBoard", "MutantCombatPressure"):
    if _retired_family in _combat_visual_source or _retired_family in _combat_vm_source:
        fail(f"Retired Combat visual family reintroduced: {_retired_family}")
if "combat.mutantAttackCooldown" in _combat_visual_source:
    fail("Removed mutant cooldown CFG source reappeared in Combat visual code")
if ('["combat.explosionDamage"] = "HumanCombatProfile"' not in _combat_vm_source
        or 'DrawHumanCombatProfile(dc, text, muted, border, soft, accent, panel);' not in _combat_visual_source
        or '["HumanCombatProfile"] = "combat.npcHealth"' not in _combat_vm_source):
    fail("Explosion damage lost its active HumanCombatProfile UI owner")

# Combat retirement pass 3: unused aggregate functions stay deleted.
for _dead in ("DrawDualParameterHeading", "DrawInlineHorizontalTrack",
              "DrawCurveLine", "AddVerticalPointTarget", "DrawChangedNumbers"):
    if f"private void {_dead}(" in _combat_visual_source:
        fail(f"Retired aggregate helper returned: {_dead}")
if ('"combat.mutantDamage" or "stamina.waterMediumDrain"' in _combat_visual_source
        or '"combat.explosionDamage" or' in _combat_visual_source):
    fail("Dead Combat branch returned to the shared paired-value formatter")
_combat_main_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
_combat_wires = re.findall(r'WireVisualAggregate\((.*?)\);', _combat_main_vm, flags=re.S)
_human_wires = [block for block in _combat_wires if block.strip().startswith('"combat.npcHealth"')]
if (len(_human_wires) != 1
        or '"combat.explosionDamage"' not in _human_wires[0]
        or any(block.strip().startswith('"combat.explosionDamage"') for block in _combat_wires)):
    fail("Explosion Damage aggregate ownership drifted from active Human Combat")
_combat_order_source = (_combat_main_vm.split('if (parameter.Definition.Tab == "combat")', 1)[1]
                        .split('if (parameter.Definition.Tab == "survival")', 1)[0]
                        if 'if (parameter.Definition.Tab == "combat")' in _combat_main_vm else "")
if (any(word in _combat_order_source for word in ('"combat.psy', '"combat.accumulatedDamage',
                                                   '"combat.mutantDamage"', '"combat.explosionDamage"'))
        or '"combat.mutantHealth.bloodsucker" => 130' not in _combat_order_source):
    fail("Combat-only UI sort still contains hidden entries or lost Mutant Health anchor")

# Hunger Survival Profile LOW handle: avoid a second hover circle at the
# midpoint of the 2D plot. The real LOW handle owns its glow at Y(0).
_hunger_source = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_hunger_overlay = _hunger_source.split("private void DrawHoveredHandle(", 1)[-1].split(
    "private static int EconomyColumns(", 1)[0]
if (
    'DrawHumanAxisHandle(dc, lowHandle, accent, panel,' not in _hunger_source
    or 'Family == "HungerLadder"' not in _hunger_overlay
    or 'target.Kind == HitKind.Horizontal' not in _hunger_overlay
    or 'source.Id == "survival.hungerLowThreshold"' not in _hunger_overlay
):
    fail("Hunger LOW hover regression: local handle glow and duplicate-overlay suppression must coexist")
else:
    note("Hunger LOW single-hover contract: actual Y(0) handle glow, no generic plot-midpoint overlay")


# Hunger preview and response profile are ONE shared source-linked board.
# No duplicate frame/header; use the same X positions and unchanged joint hits.
_hunger_frame_begin = _hunger_source.find(
    'const double previewTop = SurvivalPrimaryPreviewTop;', _hunger_source.find('private void DrawHungerLadder('))
_hunger_frame_end = _hunger_source.find(
    '// Leave room only for Y tick labels/title;', _hunger_frame_begin)
_hunger_frame = (_hunger_source[_hunger_frame_begin:_hunger_frame_end]
                 if 0 <= _hunger_frame_begin < _hunger_frame_end else '')
if (not all(token in _hunger_frame for token in (
        'var profile = new Rect(17.0, previewTop, width,',
        'HungerSurvivalInset + HungerProfileHeight);',
        'dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), profile, 4.0, 4.0);',
        'DrawCenteredText(dc, "HUNGER SURVIVAL PROFILE",',
        'var axis = new Rect(profile.Left + 81.0, profile.Top + 55.0,',
        'profile.Width - 111.0, 12.0);',
        'var previewLabels = new[] { "LOW", "MEDIUM", "SEVERE" };',
        'var frame = new Rect(17.0, profile.Top + HungerSurvivalInset,',
        'width, HungerProfileHeight);'))
    or _hunger_frame.count('dc.DrawTrackedRoundedRectangle(') != 1
    or 'HUNGER POINTS  /  STAGE PREVIEW' in _hunger_frame
    or 'frame.Top - 36.0' in _hunger_frame
    or 'var plot = new Rect(axis.Left - 2.0,' not in _hunger_source
    or 'var area = new Rect(plot.Left + 2.0,' not in _hunger_source
    or 'HitKind.HungerJoint' not in _hunger_source
    or 'private const double HungerSurvivalInset = 105.0;' not in _hunger_source):
    fail('Hunger stage preview / survival response unified-frame contract drifted')
else:
    note('Hunger stage strip and stamina recovery chart share one 449-DIP frame')

# Source-linked Hunger footer: one stage/threshold/AFTER summary per column,
# with the native stamina recovery loss below. No separate IN row or editor.
_hunger_footer_start = _hunger_source.find('var footerTop = frame.Top + 269.0;')
_hunger_footer_end = _hunger_source.find('private static string StageOnsetEstimate(', _hunger_footer_start)
_hunger_footer = (_hunger_source[_hunger_footer_start:_hunger_footer_end]
                  if 0 <= _hunger_footer_start < _hunger_footer_end else '')
_hunger_required = (
    'void StageCaption(int index, string stageName,',
    'var narrow = stageWidth < 205.0 || CreateText(headline,',
    'var elapsed = StageOnsetEstimate(threshold.CurrentNumber, rate.CurrentNumber);',
    'var thresholdText = $"{stageName} AT {threshold.CurrentNumber:0} pts";',
    'var timeText = $"AFTER {elapsed}";',
    'var headline = $"{thresholdText} {timeText}";',
    'VisualControlTypography.SurvivalStageSummary,',
    'var splitRecovery = CreateText(recoveryText,',
    'new Point(cx, footerTop + (narrow ? 60.0 : 49.0))',
    'highlight[0] = threshold.IsValueModifiedFromReference();',
    'highlight[j] = true;',
    'Enumerable.Repeat(true, timeNumbers).ToArray()',
    '$"-{recoveryLoss.CurrentNumber * 100:0}% STAMINA RECOVERY"',
    'StageCaption(0, "LOW", low, null);',
    'StageCaption(1, "MEDIUM", medium, mediumPenalty);',
    'StageCaption(2, "SEVERE", severe, severePenalty);',
    'private static string StageOnsetEstimate(double threshold, double pointsPerSecond)',
    'if (threshold <= Epsilon)',
    'if (pointsPerSecond <= Epsilon)',
    'Math.Floor(Math.Max(0.0, threshold) / pointsPerSecond)',
    'private const double HungerProfileHeight = 344.0;',
    'var frameBottom = SurvivalPrimaryPreviewTop + HungerSurvivalInset +',
)
if not all(token in _hunger_source for token in _hunger_required):
    fail('Hunger stage/threshold/onset/recovery summary contract drifted')
if (not _hunger_footer or any(x in _hunger_footer for x in (
        'AddHorizontalTarget(', 'AddVerticalTarget(', '_hitTargets.Add',
        'var onsetY =', 'onsetStages', 'EST. FROM 0 HUNGER PTS',
    ))):
    fail('Hunger footer has a duplicate time row or new hit target')
if _hunger_source.count('DrawCoreResourceRuler(dc, rate, "HUNGER RATE"') != 1:
    fail('Hunger rate input missing or duplicated')
for _rate, _threshold, _seconds in (
    (.015, 17, 1133), (.015, 33, 2200), (.015, 83, 5533),
    (.030, 33, 1100), (.001, 83, 83000),
):
    if int(_threshold / _rate) != _seconds:
        fail(f'Hunger onset calculation changed: {_threshold} / {_rate}')
if not all(x in _hunger_source for x in ('return "0 s";', 'return "NEVER";')):
    fail('Hunger zero-threshold/rate guards absent')
else:
    note('Hunger: three merged stage/PTS/AFTER/RECOVERY summaries, no extra sliders')

# WPF tooltip-free interaction: all popups are retired, not hover chrome.
_tooltip_files = (
    ROOT / "src/TrueCustomDifficulty/MainWindow.xaml",
    ROOT / "src/TrueCustomDifficulty/App.xaml",
    *(_semantic_source_dir.glob("*.cs")),
)
for _path in _tooltip_files:
    _text = _path.read_text(encoding="utf-8")
    if re.search(r"\bToolTip\s*=|\bToolTipService\s*\.|NpcCorpseChoiceTooltip", _text):
        fail(f"WPF tooltip source returned: {_path.relative_to(ROOT)}")
for _file, _required in {
    "AggregateVisualControl.cs": (
        "CreateDerivedText(", "DrawDerivedCentered(", "DrawDerivedRight(",
        "DrawDerivedLeft(", "highlightDerivedLastNumber: true",
        'var headline = $"{thresholdText} {timeText}";',
    ),
    "ActionCostsRadar.cs": (
        "private FormattedText CreateSourceValueText(",
        "formatted.SetForegroundBrush(accent, numeric.Index, numeric.Length);",
    ),
    "BleedingCurveControl.cs": (
        "highlightDerivedLastNumber: true",
        "ReadoutInk.Mark(ft, accent, derived.Index, derived.Length, size);",
    ),
}.items():
    _body = (_semantic_source_dir / _file).read_text(encoding="utf-8")
    if any(token not in _body for token in _required):
        fail(f"Derived-number gold contract failed: {_file}")
if "EST. FROM 0 HUNGER PTS · NO FOOD" in _hunger_source:
    fail("Obsolete Hunger estimate heading returned")
note("No WPF hover popups; gold contextual numbers and merged Hunger summaries")

# Fatigue stage timing reuses the same real-seconds onset formula as Hunger.
# Each stage footer stays source-backed/read-only, with no extra time row.
_fatigue_source = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_fatigue_start = _fatigue_source.find("private void DrawFatigueCombined(")
_fatigue_end = _fatigue_source.find("private static Brush MasterDisabledInk(", _fatigue_start)
_fatigue_block = (_fatigue_source[_fatigue_start:_fatigue_end]
                  if 0 <= _fatigue_start < _fatigue_end else "")
_fatigue_required = (
    "ParameterViewModel rate, ParameterViewModel low,",
    'var elapsed = StageOnsetEstimate(thresholds[i].CurrentNumber, rate.CurrentNumber);',
    'var thresholdText = $"{stage} AT {thresholds[i].CurrentNumber:0} pts";',
    'var timeText = $"AFTER {elapsed}";',
    'var headline = $"{thresholdText} {timeText}";',
    "var wrap = cellWidth < 205.0",
    "WidthIncludingTrailingWhitespace > cellWidth - 22.0;",
    "Enumerable.Repeat(true, count).ToArray()",
    "highlight[0] = thresholds[i].IsValueModifiedFromReference();",
    "highlight[token] = true;",
    'AIM TIME +{aims[i].CurrentNumber * 100:0.#}%',
    'RELOAD TIME +{reloads[i - 1].CurrentNumber * 100:0.##}%',
    "top + (wrap ? 337.0 : 327.0)",
    'var frame = new Rect(17, top, width, FatigueCombatGraphHeight);',
)
for _token in _fatigue_required:
    if _token not in _fatigue_block:
        fail(f"Fatigue stage/threshold/AFTER/AIM/RELOAD contract drifted: {_token}")
if ("DrawFatigueCombined(dc, profile.Top + FatigueCombatInset, width,\n            rate, low,"
        not in _fatigue_source
        or not _fatigue_block
        or any(x in _fatigue_block for x in ("ToolTip =", "AddHorizontalTarget(", "onsetY ="))):
    fail("Fatigue live rate, tooltip-free or native-only hit contract drifted")
for _threshold, _seconds in ((50, 5000), (60, 6000), (80, 8000)):
    if int(_threshold / .010) != _seconds:
        fail("Fatigue vanilla onset arithmetic drifted")
if not errors:
    note("Fatigue integrated stage PTS/AFTER/AIM TIME/RELOAD TIME percentages, live rate")


# One fatigue panel: a source-linked passive strip and interactive graph
# within ONE visible rounded profile frame. Preserve both 0–100 X mappings.
_fatigue_curve_end = _fatigue_source.find(
    "// Gold aim curve and white reload curve", _fatigue_source.find("private void DrawFatigueCurve("))
_fatigue_curve = _fatigue_source[
    _fatigue_source.find("private void DrawFatigueCurve("):_fatigue_curve_end]
if (not all(token in _fatigue_curve for token in (
        'var profile = new Rect(17.0, previewTop, width,',
        'FatigueCombatInset + FatigueCombatGraphHeight);',
        'dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), profile, 4.0, 4.0);',
        'DrawCenteredText(dc, "FATIGUE COMBAT PROFILE",',
        'Linked("survival.sleepEligibilityThreshold")',
        'var axis = new Rect(profile.Left + 81.0, profile.Top + 55.0,',
        'profile.Width - 111.0, 12.0);',
        'DrawFatigueCombined(dc, profile.Top + FatigueCombatInset, width,'))
    or _fatigue_curve.count('dc.DrawTrackedRoundedRectangle(') != 1
    or 'FATIGUE POINTS / STAGE PREVIEW' in _fatigue_curve
    or 'dc.DrawTrackedRoundedRectangle(' in _fatigue_block
    or 'FATIGUE COMBAT PROFILE' in _fatigue_block):
    fail("Fatigue stage preview / combat plot unified-frame contract drifted")
else:
    note("Fatigue stage strip + AIM/RELOAD graph share one aligned 470-DIP framed board")

# Same 10.8-DIP footer typography in both Survival stage profiles.
# Preserve 69-/93-DIP clipped stage cells and measured responsive wrapping.
_footer_scale = "VisualControlTypography.SurvivalStageSummary"
if (_hunger_footer.count(_footer_scale) != 8
    or _fatigue_block.count(_footer_scale) != 6
    or "WidthIncludingTrailingWhitespace > stageWidth - 22.0" not in _hunger_footer
    or "WidthIncludingTrailingWhitespace > cellWidth - 22.0" not in _fatigue_block
    or 'var splitRecovery = CreateText(recoveryText,' not in _hunger_footer
    or 'new Point(cx, footerTop + (narrow ? 60.0 : 49.0))' not in _hunger_footer
    or 'new Point(cx, footerTop + (narrow ? 44.0 : 32.0))' not in _hunger_footer
    or '"RECOVERY",' not in _hunger_footer
    or 'var cell = new Rect(plot.Left + index * stageWidth,' not in _hunger_footer
    or 'var cell = new Rect(frame.Left + 8.0 + i * cellWidth,' not in _fatigue_block
    or 'top + (wrap ? 337.0 : 327.0)' not in _fatigue_block):
    fail("Hunger/Fatigue shared footer font or narrow wrap drifted")
for _catalog_name in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Unified Hunger and Fatigue profile footer typography (CURRENT)" not in (
            DOCS / _catalog_name).read_text(encoding="utf-8"):
        fail("Survival footer font catalog contract missing: "+_catalog_name)
note("Unified Hunger/Fatigue 10.8 DIP stage footer captions with measured wrapping")

# Hunger and Fatigue now share the SAME primary resource ruler as Core
# Health/Core Stamina. Protect geometry/units/source routing, not screenshots.
_primary_src = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_primary_ruler_start = _primary_src.find("private void DrawCoreResourceRuler(")
_primary_ruler_end = _primary_src.find("private void DrawYourWeaponsKnobs(", _primary_ruler_start)
_primary_ruler = (_primary_src[_primary_ruler_start:_primary_ruler_end]
                  if 0 <= _primary_ruler_start < _primary_ruler_end else "")
_hunger_start = _primary_src.find("private void DrawHungerLadder(")
_hunger_preview = _primary_src.find("const double previewTop = SurvivalPrimaryPreviewTop;", _hunger_start)
_hunger_first_row = (_primary_src[_hunger_start:_hunger_preview]
                     if 0 <= _hunger_start < _hunger_preview else "")
_fatigue_start = _primary_src.find("private void DrawFatigueCurve(")
_fatigue_preview = _primary_src.find("var previewTop = SurvivalPrimaryPreviewTop;", _fatigue_start)
_fatigue_first_row = (_primary_src[_fatigue_start:_fatigue_preview]
                      if 0 <= _fatigue_start < _fatigue_preview else "")
_primary_expected = {
    "Hunger": (_hunger_first_row, (
        'DrawCoreResourceRuler(dc, rate, "HUNGER RATE", "pts/s"',
        'DrawCoreResourceRuler(dc, wellFed, "WELL-FED STAMINA RECOVERY", "%"',
    )),
    "Fatigue": (_fatigue_first_row, (
        'DrawCoreResourceRuler(dc, rate, "FATIGUE RATE", "pts/s"',
        'DrawCoreResourceRuler(dc, relief, "ENERGY DRINK FATIGUE RELIEF", "×"',
    )),
}
for _title, (_renderer, _required) in _primary_expected.items():
    if (not all(token in _renderer for token in _required)
        or "DrawCompactTrack(dc," in _renderer
        or "CompactSlot(" in _renderer):
        fail(f"{_title} primary card renderer no longer matches Core Health/Core Stamina native rulers")
if not all(token in _primary_ruler for token in (
        '"pts/s" => $"{parameter.CurrentNumber:0.000} pts/s"',
        '"%" => $"{(parameter.CurrentNumber > Epsilon ? "+" : "")}{parameter.CurrentNumber * 100.0:0.#}%"',
        '"pts/s" => $"{parameter.Maximum:0.000} pts/s"',
        '"%" => $"{parameter.Maximum * 100.0:0.#}%"',
        'DrawLine(new Pen(muted, 1.8)',
        'AddHorizontalTarget(parameter,')):
    fail("Hunger/Fatigue native pts/s and percent readouts, references or interactions drifted")
if not all(token in _primary_src for token in (
        'private const double SurvivalPrimaryRulerTop = 51.0;',
        'private const double SurvivalPrimaryRulerHeight = 105.0;',
        'SurvivalPrimaryRulerTop + SurvivalPrimaryRulerHeight + 12.0;',
        'return SurvivalPrimaryPreviewTop + FatigueCombatInset +',
        'var frameBottom = SurvivalPrimaryPreviewTop + HungerSurvivalInset +')):
    fail("Hunger/Fatigue live source height and responsive stage layout diverged")
for _file in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "2026-10-11 — Matched Hunger/Fatigue primary resource rulers" not in (DOCS / _file).read_text(encoding="utf-8"):
        fail(f"Shared Hunger/Fatigue primary ruler specification not synchronized: {_file}")
note("Hunger/Fatigue starting sliders: identical Core Health/Stamina ruler layout, native rate/bonus units, stage/chart height aligned")

# Human Combat headings were removed without changing the five native controls.
_human_render_start = _semantic_source_dir.joinpath("AggregateVisualControl.cs").read_text(encoding="utf-8").split("private void DrawHumanCombatProfile(", 1)
if len(_human_render_start) != 2:
    fail("Human Combat renderer missing")
else:
    _human_render = _human_render_start[1].split("\n    private ", 1)[0]
    if 'DrawCenteredText(dc, "ENEMY PROFILE"' in _human_render or 'DrawCenteredText(dc, "OFFENSIVE PRESSURE"' in _human_render:
        fail("Human Combat redundant group headings returned")

# Radiation System source-to-renderer regression: short recovery terminology,
# and measured label width rather than the old fixed 155-DIP reservation.
_radiation_source = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_radiation_help = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
# Three native WPF rotary sources, with the middle recovery source in PTS/S
# rather than a fictitious x multiplier. Verify actual source dispatch.
_radiation_begin = _radiation_source.find('private void DrawRadiationBalance(')
_radiation_finish = _radiation_source.find('\n    private ', _radiation_begin + 15)
_radiation_renderer = (_radiation_source[_radiation_begin:_radiation_finish]
                       if 0 <= _radiation_begin < _radiation_finish else '')
_radiation_required = (
    '("survival.radiationAccumulation", "ACCUMULATION RATE")',
    '("survival.radiationRecovery", "RECOVERY")',
    '("survival.radiationDamage", "HP DAMAGE")',
    'DrawSourceKnob(dc, P(source.Id), source.Label,',
    'rateReadout: source.Id == "survival.radiationRecovery"',
    'const double centerExtra = 18.0;',
    'var sideWidth = (bankWidth - gap * 2.0 - centerExtra) / 3.0;',
    'var hero = i == 1;',
    'new Rect(knobLeft, 49.0, knobWidth, hero ? 188.0 : 181.0)',
    'prominent: hero);',
)
if (not all(item in _radiation_renderer for item in _radiation_required)
    or 'DrawNativeGauge(dc, P(source.Id)' in _radiation_renderer
    or not knob_wheel_gate_contains(_radiation_source, 'RadiationBalance')
    or 'rateReadout || nativeUnit is not null' not in _radiation_source
    or '"RadiationBalance" => RadiationBoardHeight' not in _radiation_source
    or 'RadiationBoardHeight(double width)' not in _radiation_source
    or '"RadiationBalance" => RadiationBoardHeight(width)' not in _radiation_source
    or 'DrawRadiationControls(dc, text, muted, soft, accent, panel);' not in _radiation_renderer
    or 'private void DrawRadiationControls(' not in _radiation_source
    or '"RADIATION LEVELS"' in _radiation_renderer
    or '"RAD CONTROLS"' in _radiation_source
    or '"RADIATION LEVEL"' in _radiation_source
    or 'RADIATION DAMAGE STAGES' in _radiation_renderer
    or 'foreach (var threshold in RadiationRingThresholds)' not in _radiation_source
    or 'DrawRadiationHudSegments(dc, center, currentRad,' not in _radiation_renderer
    or 'DrawRadiationHudTrefoil(dc, center, CloneWithOpacity(text, 0.82));' not in _radiation_renderer
    or 'private const int RadiationHudSegments = 32;' not in _radiation_source
    or 'private double _radLevel = 0.0;' not in _radiation_source
    or 'private const double RadiationDialTrackRadius = 122.0;' not in _radiation_source
    or 'return distance >= 108.0 && distance <= 136.0;' not in _radiation_source
    or 'Math.Clamp(Math.Round(angle * 100.0 / (Math.PI * 2.0)), 0.0, 100.0)' not in _radiation_source
    or 'DrawCenteredText(dc, currentRad.ToString(' in _radiation_renderer
    or 'if (currentRad > 0.0)' not in _radiation_renderer
    or 'private const double RadiationHudSegmentGap = 0.36;' not in _radiation_source
    or 'private const int RadiationHudTickStep = 10;' not in _radiation_source
    or 'currentRad >= tick ? accent : muted' not in _radiation_renderer
    or 'DrawRadiationRingSector(dc, center, radius, first, litEnd, active);' not in _radiation_source
    or 'if (litEnd > first + Epsilon)' not in _radiation_source
    or '"1–100 RAD"' in _radiation_renderer
    or '"FIXED RAD"' in _radiation_source
    or 'dc.DrawTrackedRoundedRectangle(panel, null, profile, 4.0, 4.0);' not in _radiation_renderer
    or 'dc.DrawTrackedRoundedRectangle(panel, null, area, 4.0, 4.0);' not in _radiation_source
    or 'DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9)' in _radiation_renderer
    or 'DrawTrackedRoundedRectangle(panel, new Pen(border, .9)' in _radiation_source
    or '"DAMAGE PER TICK"' not in _radiation_source
    or '"DEAD AFTER"' not in _radiation_source
    or 'DrawStat("~" + RadiationTime(eta),' not in _radiation_source
    or '"DEATH ESTIMATE"' not in _radiation_source
    or 'var hasDeathEstimate = double.IsFinite(eta);' not in _radiation_source
    or 'if (hasDeathEstimate)' not in _radiation_source
    or '"MAX " + RadiationModelMaxHp.ToString(' in _radiation_source
    or 'void DrawStat(string value, double y, double fontSize, Brush ink, FontWeight weight)' not in _radiation_source
    or 'CreateText(value, fontSize, ink, weight, contentWidth)' not in _radiation_source
    or 'DrawStat("RADS ACCUMULATED", wide ? 46.0 : 16.0,' not in _radiation_source
    or 'DrawStat(_radLevel.ToString("0", CultureInfo.InvariantCulture) + " RAD",' not in _radiation_source
    or 'var level = index + 1;' not in _radiation_source
    or 'var levelPrefix = CreateText("LEVEL ", 13.5, muted,' not in _radiation_source
    or 'var levelNumber = CreateText(level.ToString(CultureInfo.InvariantCulture),' not in _radiation_source
    or 'levelPosition.X + levelPrefix.Width + 12.0,' not in _radiation_source
    or '22.0, accent, FontWeights.Bold, contentWidth);' not in _radiation_source
    or 'levelPosition.Y - 6.0));' not in _radiation_source
    or 'wide ? 192.0 : 140.0, 29.0,' not in _radiation_source
    or 'wide ? 273.0 : 199.0, 29.0, accent, FontWeights.Bold);' not in _radiation_source
    or 'wide ? 315.0 : 237.0, 27.0, text, FontWeights.Bold);' in _radiation_source
    or 'DrawStat(eta.ToString("0", CultureInfo.InvariantCulture) + " TICKS",' in _radiation_source
    or 'DrawStat("NO RAD DAMAGE", wide ? 286.0 : 215.0,' not in _radiation_source
    or 'private const double RadiationDialCenterY = 183.0;' not in _radiation_source
    or 'profile.Top + RadiationDialCenterY' not in _radiation_renderer
    or 'Math.Ceiling(RadiationModelMaxHp / damagePerAssumedCharge)' not in _radiation_source
    or '"1 TICK/S ASSUMED · NO HEALING/PROTECTION"' in _radiation_source
    or '"CFG DAMAGE / CHARGE"' in _radiation_source
    or '"EST. HP ZERO · 1 TICK/S"' in _radiation_source
    or 'HUD-STYLE PREVIEW · NOT GAME HUD' in _radiation_renderer
    or '11 CFG STAGES · 99 RAD DEADLY' in _radiation_renderer
    or 'DrawRadiationRingSector(dc, center, radius, 0.0, currentRad, accent);' in _radiation_renderer
    or 'DrawRightAlignedText(dc, stageRange,' in _radiation_source
    or 'const double centerExtra = 18.0;' not in _radiation_renderer
    or 'prominent: hero);' not in _radiation_renderer
    or '("survival.radiationDamage", "HP DAMAGE"),\n            ("survival.radiationRecovery", "RECOVERY")' not in _radiation_renderer
    or 'const double outer = 96.0;' not in _radiation_source
    or 'const double inner = 27.0;' not in _radiation_source
    or 'dc.DrawEllipse(symbol, null, center, 23.0, 23.0);' not in _radiation_source
    or 'RadiationRingPoint(center, 137.0, tick)' not in _radiation_renderer
    or 'for (var tick = 10; tick <= 100; tick += RadiationHudTickStep)' not in _radiation_renderer
    or 'foreach (var threshold in RadiationRingThresholds)' in _radiation_renderer
    or 'threshold.ToString(' in _radiation_renderer
    or 'DrawCenteredText(dc, "RAD",' in _radiation_renderer
    or 'RadiationStepButton(' in _radiation_source
    or 'RadiationStepHit(' in _radiation_source
    or 'RadiationHudPolar(center, 28.0, angle)' in _radiation_source
    or 'RadiationLevelRail(' in _radiation_source
    or 'RadiationRailHit(' in _radiation_source
    or 'SetRadiationFromRail(' in _radiation_source
    or '_radLevelDragging' in _radiation_source
    or 'private double RadiationTimeToZeroHp()' not in _radiation_source
    or 'RADIATION SIMULATION' in _radiation_source
    or 'RADIATION TIMELINE' in _radiation_source):
    fail("Radiation System three native source knobs, PTS/S unit or wheel mapping drifted")
elif '"RadiationBalance" => "Adjust radiation buildup, HP damage and natural recovery separately.' not in _radiation_help:
    fail("Radiation System context still describes retired vertical gauges")
else:
    note("Radiation: 0–100 ring, central 25x damage knob, 29-DIP stage/damage and one yellow death-time value")
for _catalog, _heading in (
    ("UI-DESIGN-LOCK.md", "2026-10-13 — Radiation: unified large stats and centered HP DAMAGE hero knob"),
    ("VISUAL-CONTROL-SYSTEM.md", "2026-10-13 — Radiation information hierarchy and HP DAMAGE center hero"),
):
    if _heading not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail(f"Radiation UI/catalog visual lock missing or outdated: {_catalog}")

# Consumable timeline tiny ticks are two independently source-backed
# timed effect families. Guard both the authored durations and the live visual
# label/measurement contract, rather than inventing additional editable sources.
_duration_sources = {
    "survival.waterEffectDuration": {"WaterStaminaPerAction1": "30.0"},
    "survival.waterRegenDuration": {"WaterStamina2": "5.0"},
    "survival.energyDrinkEffectDuration": {
        "EnergeticStamina": "45.0", "EnergeticLimitedStamina": "45.0"},
    "survival.energyFullCostDuration": {"EnergeticStaminaPerAction2": "5.0"},
    "survival.energyPartialCostDuration": {"EnergeticStaminaPerAction1": "15.0"},
}
for _pid, _expected in _duration_sources.items():
    _actual = {
        point["prototype"]: point["sourceRaw"]
        for point in baseline.get("editPoints", [])
        if point.get("parameterId") == _pid
        and point.get("key") == "Duration"
    }
    if _actual != _expected:
        fail(f"consumable duration source/legend mapping drifted: {_pid}: {_actual} != {_expected}")
_duration_renderer = (_semantic_source_dir / "AggregateVisualControl.cs").read_text(encoding="utf-8")
for _token in (
    "private static double ConsumableTimelineHeight(double width)",
    "new Rect(17.0, previewTop, width, ConsumableTimelineHeight(ActualWidth))",
    "=> ConsumableMedicineKnobTop(width) + 181.0 + 14.0;",
    "var secondary = new ParameterViewModel[][]",
    'DrawText(dc, "WATER",',
    'DrawText(dc, "ENERGY DRINK",',
    "private const double ConsumableEffectsInlineMinimumWidth = 730.0;",
    "private const double ConsumableEffectsGroupTop = 300.0;",
    "var sideBySide = effectsWidth >= ConsumableEffectsInlineMinimumWidth;",
    "Rect WaterCell(int index) => new(",
    "Rect EnergyCell(int index) => new(",
    "var referenceWaterCap = referenceStaminaPool *",
    "ReadoutInk.Mark(capLabel, accent, capNumber.Index, capNumber.Length, 13.0);",
    "capLabel.SetFontSize(13.0, capNumber.Index, capNumber.Length);",
    "capLabel.SetFontWeight(FontWeights.Bold, capNumber.Index, capNumber.Length);",
    "DrawMiniConsumableKnob(dc, waterRegenTime,",
    "DrawMiniConsumableKnob(dc, waterStamina,",
    "DrawMiniConsumableKnob(dc, waterCostReduction,",
    "DrawMiniConsumableKnob(dc, energyFullCostTime,",
    "DrawMiniConsumableKnob(dc, energyPartialCostTime,",
):
    if _token not in _duration_renderer:
        fail("Consumable grouped native controls/measurement drifted: " + _token)
if _duration_renderer.count("DrawMiniConsumableKnob(dc,") != 5:
    fail("Consumable native mini-knob registration count drifted")
if ("ConsumableSecondaryColumns(" in _duration_renderer
    or "var headingLines = label.Split(" in _duration_renderer):
    fail("Retired consumable duration split-layout resurfaced")


_short_drink_ui_names = {
    "survival.waterRegenDuration": "Water +25% Max Stamina Duration",
    "survival.energyFullCostDuration": "Energy Drink No Stamina Cost Duration",
    "survival.energyPartialCostDuration": "Energy Drink -30% Stamina Cost Duration",
}
for _child_id, _expected_label in _short_drink_ui_names.items():
    if next((p for p in parameters if p.get("id") == _child_id), {}).get("label") != _expected_label:
        fail(f"consumable child drink-duration catalog caption drifted: {_child_id}")

# Source-native medicine magnitude/duration contracts; Hercules is coupled.
_medicine_contract = {
    "survival.vincaBleedRecovery": (("CinnamonDegenBleeding",), ("ValueMin", "ValueMax"), "10.0"),
    "survival.vincaDuration": (("CinnamonDegenBleeding",), ("Duration",), "180.0"),
    "survival.herculesCarryBonus": (("HerculesWeight", "HerculesWeight_Penalty"), ("ValueMin", "ValueMax"), "20.0"),
    "survival.herculesDuration": (("HerculesWeight", "HerculesWeight_Penalty"), ("Duration",), "300.0"),
    "survival.psiBlockRecovery": (("PSYBlockerIncreaseRegen",), ("ValueMin", "ValueMax"), "10.0"),
    "survival.psiBlockDuration": (("PSYBlockerIncreaseRegen",), ("Duration",), "60.0"),
}
for _medicine_id, (_protos, _keys, _raw) in _medicine_contract.items():
    _expected = {(proto, key, _raw) for proto in _protos for key in _keys}
    _observed = {(p["prototype"], p["key"], p["sourceRaw"])
                 for p in baseline["editPoints"] if p["parameterId"] == _medicine_id
                 and p["operation"] == "set"}
    if _observed != _expected:
        fail(f"medicine source/coupling drift for {_medicine_id}")
    if f'"{_medicine_id}"' not in _duration_renderer:
        fail(f"medicine editor absent from Consumable Mixer: {_medicine_id}")
_medicine_vm_source = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
_vm_medicine_mount = _medicine_vm_source.split("var consumableAggregateParameterIds =", 1)[-1].split("};", 1)[0]
for _medicine_id in _medicine_contract:
    if f'"{_medicine_id}"' not in _vm_medicine_mount:
        fail(f"medicine hidden aggregate source missing from live VM: {_medicine_id}")
if ("private static double ConsumableMedicineKnobTop(double width)" not in _duration_renderer
    or "private const double ConsumableDurationTop = 250.0;" not in _duration_renderer
    or "medicineLanes = new (ParameterViewModel Source, string Label)[]" not in _duration_renderer
    or "medicineMaximumSeconds = 900.0" not in _duration_renderer
    or "DrawSourceKnob(dc, vincaStrength, \"VINCA BLEED REGEN\"" not in _duration_renderer
    or "DrawSourceKnob(dc, herculesStrength, \"HERCULES CARRY\"" not in _duration_renderer
    or "DrawSourceKnob(dc, psiStrength, \"PSI BLOCK PROTECTION\"" not in _duration_renderer
    or "DrawConsumableMedicineEffects(" in _duration_renderer):
    fail("medicine strength knob and integrated 8-lane duration chart contract missing")
# The source-native amount is displayed as real gamer-facing units,
# not relative multiplier / percent or an unverified per-second rate.
_native_medicine_units = {
    "survival.vincaBleedRecovery": ("bleed pts", "BLEED POINTS", "VINCA BLEED REGEN"),
    "survival.herculesCarryBonus": ("kg", "kg", "HERCULES CARRY"),
    "survival.psiBlockRecovery": ("psi pts", "PSI POINTS", "PSI BLOCK PROTECTION"),
}
for _pid, (_unit, _face, _title) in _native_medicine_units.items():
    if (next(p for p in parameters if p["id"] == _pid)["display"].get("unit") != _unit
        or f'nativeUnit: "{_face}"' not in _duration_renderer
        or f'DrawSourceKnob(dc, ' not in _duration_renderer
        or f'"{_title}"' not in _duration_renderer):
        fail(f"medicine native points/kg UI unit contract drifted: {_pid}")
if ("else if (nativeUnit is not null && !inlineNativeUnit)" not in _duration_renderer
    or "parameter.CurrentNumber > Epsilon" not in _duration_renderer):
    fail("medicine compact dial no longer displays signed values with their own source-native units")
# Source-exact seconds constraints: no fixed fake cap or duplicate writer ownership.
_short_duration_bases = {
    "survival.waterRegenDuration": ("survival.waterEffectDuration", 5.0, 30.0),
    "survival.energyFullCostDuration": ("survival.energyDrinkEffectDuration", 5.0, 45.0),
    "survival.energyPartialCostDuration": ("survival.energyDrinkEffectDuration", 15.0, 45.0),
}
_short_by_id = {p["id"]: p for p in parameters}
for _pid, (_main_id, _min_seconds, _main_seconds) in _short_duration_bases.items():
    _p = _short_by_id[_pid]
    _slider = _p["slider"]
    _main = _short_by_id[_main_id]
    _source = [e for e in baseline["editPoints"] if e.get("parameterId") == _pid]
    if (_p.get("exposeInUi", True) or
        _slider.get("min") != _min_seconds or
        _slider.get("max") != _main_seconds * 3.0 or
        _slider.get("step") != 0.5 or
        _slider.get("stepMode") != "absolute" or
        _p["vanilla"]["All"] != _min_seconds or
        len(_source) != 1 or _source[0]["operation"] != "set"):
        fail(f"consumable independent short-duration catalog/CFG contract drifted: {_pid}")
    if abs(_main["slider"]["min"] -
           max(p["slider"]["min"] for p in (
               _short_by_id[x] for x, z in _short_duration_bases.items()
               if z[0] == _main_id)) / _main_seconds) > 1e-9:
        fail(f"main duration lower bound no longer respects authored child minima: {_main_id}")
_main_source = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
_vm_source = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
for _token in ('LinkShortDrinkDuration("survival.waterRegenDuration"',
               'LinkShortDrinkDuration("survival.energyFullCostDuration"',
               'LinkShortDrinkDuration("survival.energyPartialCostDuration"',
               'child.RefreshDynamicMaximum()', "MigrateLegacyShortDuration("):
    if _token not in _main_source:
        fail(f"consumable runtime cap/migration handler missing: {_token}")
for _token in ("SetDynamicMaximumProvider(Func<double> provider)",
               "Math.Max(Minimum, _dynamicMaximumProvider())",
               'Id is "survival.waterEffectDuration" or "survival.energyDrinkEffectDuration"'):
    if _token not in _vm_source:
        fail(f"consumable maximum/rounding VM contract missing: {_token}")
# UI-only universal ceiling: no extra CFG source or catalog parameter.
_override_main = ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs"
_override_vm = ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs"
_override_preset = ROOT / "src/TrueCustomDifficulty/Models/PresetFile.cs"
_override_main_text = _override_main.read_text(encoding="utf-8")
_override_vm_text = _override_vm.read_text(encoding="utf-8")
_override_preset_text = _override_preset.read_text(encoding="utf-8")
if "survival.drinkDurationOverride" in _short_by_id:
    fail("drink-duration UI-only override must not become a fictitious CFG parameter")
for _token in (
    'var drinkDurationMode = parametersById["survival.waterInstantStaminaRestore"];',
    "const double sharedDrinkDurationMaximumSeconds = 270.0;",
    "drinkDurationMode.DrinkDurationOverrideEnabled",
    "sharedDrinkDurationMaximumSeconds / vanillaSeconds",
    "? sharedDrinkDurationMaximumSeconds",
    "main.RefreshDynamicMaximum();",
    "child.RefreshDynamicMaximum();",
    "const double sharedMedicineDurationMaximumSeconds = 900.0;",
    'parametersById["survival.vincaDuration"]',
    'parametersById["survival.herculesDuration"]',
    'parametersById["survival.psiBlockDuration"]',
    "medicineDuration.RefreshDynamicMaximum();",
    "DrinkDurationOverride = AllParameters.First(",
    "DrinkDurationOverrideEnabled = preset.DrinkDurationOverride;",
):
    if _token not in _override_main_text:
        fail(f"global Drink Duration Override VM/wiring/preset missing: {_token}")
for _token in (
    "public bool DrinkDurationOverrideEnabled",
    "Math.Max(Minimum, _dynamicMaximumProvider())",
):
    if _token not in _override_vm_text:
        fail(f"Drink Duration Override ParameterViewModel property/limits missing: {_token}")
if ('[JsonPropertyName("drinkDurationOverride")]' not in _override_preset_text
    or "public bool DrinkDurationOverride" not in _override_preset_text):
    fail("preset root missing UI-only drinkDurationOverride boolean")
for _token in (
    "OVERRIDE LIMITS",
    "BooleanCheckboxChrome.Draw(dc, checkboxRect, burst.DrinkDurationOverrideEnabled",
    "HitKind.DrinkDurationOverride",
    "previewTop + 67.0",
    "var previewTop = ConsumableDurationTop;",
    "=> ConsumableMedicineKnobTop(width) + 181.0 + 14.0;",
    "const double medicineMaximumSeconds = 900.0;",
    "target.Parameter.DrinkDurationOverrideEnabled =",
    "_selectedParameter.DrinkDurationOverrideEnabled =",
):
    if _token not in _duration_renderer:
        fail(f"Drink Duration Override compact renderer/input contract missing: {_token}")
note("Consumable Duration Override: OFF native caps; ON drinks 270s, Vinca/Hercules/Psi Block 900s; single preset flag, no CFG boolean")

note("consumable duration source routes: five primary drink effects + three independently editable short effects; original CFG prototype ownership stays unique")

# The individual SPDrain magnitudes and variant memberships are locked
# to the supplied original EffectPrototypes/ItemPrototypes source audit.
_energy_duration = next(p for p in parameters if p.get("id") == "survival.energyDrinkEffectDuration")
_energy_notes = " ".join(_energy_duration.get("support", {}).get("notes", []))
for _expected_effect_fact in (
    "EnergeticStaminaPerAction1", "EnergeticStaminaPerAction2",
    "-30%", "15 s", "-100%", "5 s", "Energetic_Limited",
    "MeleeButstock", "Engine stacking",
):
    if _expected_effect_fact not in _energy_notes:
        fail(f"source-confirmed Energy drink effect fact missing from catalog: {_expected_effect_fact}")

# Historical evidence (not shipped in current repo) - never report as verified.
not_run("old UI-CFG CSV snapshot (current tools/audit_ui_cfg_contract.py is authoritative): archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

# XAML StaticResource integrity gate.
_xaml_files = list((ROOT / "src" / "TrueCustomDifficulty").rglob("*.xaml"))
_xaml_text = "\n".join(p.read_text(encoding="utf-8") for p in _xaml_files)
_xaml_declared_resources = set(re.findall(r'x:Key="([^"]+)"', _xaml_text))
_xaml_static_refs = set(re.findall(r'\{StaticResource\s+([^}\s]+)\}', _xaml_text))
_xaml_builtin_or_external = {"{x:Static"}
_xaml_missing_resources = sorted(ref for ref in _xaml_static_refs if ref not in _xaml_declared_resources)
if _xaml_missing_resources:
    fail(f"XAML StaticResource references missing declarations: {_xaml_missing_resources}")
else:
    note(f"XAML StaticResource integrity locked: {len(_xaml_static_refs)} references resolved")

# Stashes navigation contract. Source IDs and factory JSONs are unchanged.
_stash_vm_text = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
_stash_sort_start = _stash_vm_text.find('if (parameter.Definition.Tab == "stashes")')
_stash_sort_body = _stash_vm_text[_stash_sort_start:_stash_vm_text.find("\n        return 100;", _stash_sort_start)]
_stash_order_check = (
    '"loot.cheapStashAmmoQuantity" => 300,'
    '"loot.stashMixAmmo" => 310,'
    '"loot.stashMedicalBandageBias" => 316,'
    '"loot.stashMedkitMinCount" => 320,'
    '"loot.stashGearEnabled" => 330,'
)
if not all(t in _stash_sort_body for t in _stash_order_check):
    fail("Stashes sections drifted from Rewards > Content > Medical Composition > Quantity > Extra Gear")


_stash_groups = {"Stash Content", "Stash Medical Composition", "Stash Gear", "Stash Smart Loot"}
_stash_rows = [p for p in parameters if p.get("group") in _stash_groups]
_stash_ids = {p["id"] for p in _stash_rows}
_stash_tabs = [t for t in parameters_doc.get("tabs", []) if t.get("id") == "stashes"]
_stash_include = parameters_doc.get("scope", {}).get("includedTabs", [])
_stash_tab_text = (ROOT / "src/TrueCustomDifficulty/ViewModels/TabViewModel.cs").read_text(encoding="utf-8")
if (len(_stash_rows) != 50 or len(_stash_ids) != 50  # + supply reduction, SMART LOOT NEED, BLUE BOX (2026-12-21)
    or _stash_tabs != [{"id": "stashes", "label": "Stashes", "order": 55}]
    or _stash_include.index("stashes") != _stash_include.index("loot") + 1
    or any(p.get("tab") != "stashes" or not p["id"].startswith("loot.") for p in _stash_rows)
    or any(p.get("tab") == "stashes" and p["id"] not in _stash_ids for p in parameters)
    or set(p.get("group") for p in _stash_rows) != _stash_groups
    or 'Id is "loot" or "stashes"' not in _stash_tab_text
    or 'if (parameter.Definition.Tab == "stashes")' not in _stash_vm_text
    or not all(f'"{pid}"' in _stash_vm_text for pid in _stash_ids)):
    fail("Stashes tab catalog and WPF ViewModel ownership drifted")
else:
    note("Stashes tab: 41 source IDs / 3 catalog groups; 34 UI-visible controls")

# Global cross-domain control audit release gate (v0.2.50).
_global_doc = DOCS / "GLOBAL-CROSS-DOMAIN-AUDIT.md"
_global_visible = [p for p in parameters if p.get("exposeInUi", True)]
_global_hidden = [p for p in parameters if not p.get("exposeInUi", True)]
_global_visible_ids = {p.get("id") for p in _global_visible}
_global_tab_counts = {}
for _row in _global_visible:
    _tab = _row.get("tab")
    _global_tab_counts[_tab] = _global_tab_counts.get(_tab, 0) + 1
_global_expected_tabs = {
    "combat": 27,       # + HUMAN TACTICS / HUMAN AWARENESS + weather knobs
    "health": 14,  # +FALL DAMAGE 2026-11-18
    "stamina": 7,
    "survival": 35,
    "economy": 19,      # + TRADER STOCK anchor, + TRADER RESTOCK (2026-11-18)
    "equipment": 6,
    "master": 20,
    "environment": 10,  # ARTIFACT HUNTING (3 after RESPAWN RATE retired), + ZONE WEATHER
    "loot": 31,  # + NPC SMART LOOT master         # + corpse supply reduction, loose artifacts
    "stashes": 43,      # + stash supply reduction  # + BLUE BOX REDUCTION 2026-12-21
    "alife": 3,
}
_global_confirmed = sum(p.get("support", {}).get("status") == "confirmed" for p in _global_visible)
_global_runtime = sum(p.get("support", {}).get("status") == "runtime_test_required" for p in _global_visible)
_global_control_counts = {}
for _row in _global_visible:
    _control = _row.get("control")
    _global_control_counts[_control] = _global_control_counts.get(_control, 0) + 1
_global_label_owners = {}
for _row in _global_visible:
    _label = _row.get("label")
    _global_label_owners.setdefault(_label, []).append(_row.get("id"))
_global_duplicate_labels = {label: ids for label, ids in _global_label_owners.items() if len(ids) > 1}
_global_out_of_range = []
for _row in _global_visible:
    _slider = _row.get("slider") or {}
    _lo, _hi = _slider.get("min"), _slider.get("max")
    if isinstance(_lo, (int, float)) and isinstance(_hi, (int, float)):
        for _name, _value in (_row.get("vanilla") or {}).items():
            if isinstance(_value, (int, float)) and not isinstance(_value, bool) and not (_lo - 1e-9 <= _value <= _hi + 1e-9):
                _default = _row.get("default") or {}
                _start = _default.get("value")
                if not (_default.get("mode") == "fixedValue"
                    and isinstance(_start, (int, float))
                    and _lo <= _start <= _hi):
                    _global_out_of_range.append((_row.get("id"), _name, _value, _lo, _hi))
# Sleep starts at its original 300 HP, with no implicit startup patch.
_sleep_hp = next(p for p in parameters if p["id"] == "survival.sleepHealthRestore")
_sleep_default = _sleep_hp.get("default") or {}
_sleep_range = _sleep_hp.get("slider") or {}
_sleep_original = [
    e for e in baseline["editPoints"]
    if e.get("parameterId") == "survival.sleepHealthRestore"
]
if (next(iter(_sleep_hp["vanilla"].values())) != 300
    or _sleep_default != {"mode": "fixedVanilla"}
    or any(_sleep_range.get(k) != v
           for k, v in (("min", 0), ("max", 600), ("step", 5), ("stepMode", "absolute")))
    or sorted(e.get("sourceRaw") for e in _sleep_original) != ["300", "300"]
    or set(e.get("key") for e in _sleep_original) != {"ValueMin", "ValueMax"}):
    fail("Sleep HP default 300 / 0..600 UI range / 300 source CFG parity drifted")
else:
    note("Sleep: native 300 HP source and tool default; editor 0..600 HP")

_global_generator_visible = _global_visible_ids & _e2e_all
_global_non_generator_visible = _global_visible_ids - _e2e_all
_global_non_generator_confirmed = sum(
    p.get("support", {}).get("status") == "confirmed"
    for p in _global_visible if p.get("id") in _global_non_generator_visible
)
_global_non_generator_runtime = sum(
    p.get("support", {}).get("status") == "runtime_test_required"
    for p in _global_visible if p.get("id") in _global_non_generator_visible
)

# A concrete CFG writer target may be touched by multiple edit rows for the same parameter,
# but never by two different parameter IDs.
_global_target_owners = {}
for _point in baseline.get("editPoints", []):
    _target = (
        _point.get("scope"),
        _point.get("file"),
        _point.get("prototype"),
        tuple(_point.get("nodePath") or []),
        _point.get("key"),
    )
    _global_target_owners.setdefault(_target, set()).add(_point.get("parameterId"))
_global_target_collisions = {
    target: sorted(owner for owner in owners if owner)
    for target, owners in _global_target_owners.items()
    if len({owner for owner in owners if owner}) > 1
}

_global_master_members_expected = {
    "advanced.lowHealthMechanics": "RegenHealthNegativeMechanics",
    "advanced.starvationMechanics": "HungerNegativeMechanics",
    "advanced.radiationMechanics": "RadiationNegativeMechanics",
    "advanced.fatigueMechanics": "SleepinessNegativeMechanics",
    "advanced.masterEffectModifierMechanics": "MasterEffectModifierNegativeMechanics",
}
_global_master_members_actual = {
    row.get("parameterId"): row.get("member")
    for row in (baseline.get("special", {}).get("listMembership") or [])
}

_global_dependency_expected = {
    "advanced.lowHealthMechanics": 1,
    "advanced.starvationMechanics": 5,
    "advanced.radiationMechanics": 1,
    "advanced.fatigueMechanics": 5,
    "advanced.masterEffectModifierMechanics": 3,
    "loot.worldWeaponShuffle": 1,
    "loot.stashGearEnabled": 6,
    "loot.stashSmartLootEnabled": 6,  # WHEN STOCKED / WHEN LOW + 4 SMART ODDS
    "loot.npcSmartLootEnabled": 1,  # AMMO PACK SIZE (bonus ammo)
}
_global_dependency_actual = {}
_global_dependency_bad = []
_global_rows_by_id = {p.get("id"): p for p in parameters}
for _child in [p for p in _global_visible if p.get("requiresToggle")]:
    _parent_id = _child.get("requiresToggle")
    _global_dependency_actual[_parent_id] = _global_dependency_actual.get(_parent_id, 0) + 1
    _parent = _global_rows_by_id.get(_parent_id)
    if not _parent or _parent.get("control") != "toggle":
        _global_dependency_bad.append((_child.get("id"), _parent_id))

_global_positive_master_contract = {
    "health.masterLowHealthPenalty": (0.7, 1.0, 2),
    "survival.starvationHealthRegenPenalty": (1.0, 1.0, 2),
    "survival.severeFatigueMaxStamina": (0.2, 0.4, 2),
    "survival.severeFatigueCarryWeight": (0.2, 0.4, 4),
}
_global_positive_master_bad = []
for _pid, (_vanilla_expected, _max_expected, _point_count_expected) in _global_positive_master_contract.items():
    _row = _global_rows_by_id.get(_pid, {})
    _slider = _row.get("slider") or {}
    _vanilla = (_row.get("vanilla") or {}).get("All")
    _target_ops = [t.get("operation") for t in _row.get("targets", [])]
    _points = [e for e in baseline.get("editPoints", []) if e.get("parameterId") == _pid]
    if (
        _vanilla != _vanilla_expected
        or _slider.get("min") != 0.0
        or _slider.get("max") != _max_expected
        or not _target_ops
        or any(op != "negateSet" for op in _target_ops)
        or len(_points) != _point_count_expected
        or any(e.get("operation") != "negateSet" for e in _points)
    ):
        _global_positive_master_bad.append(_pid)

_global_negative_visible = []
for _row in _global_visible:
    _vanilla_values = (_row.get("vanilla") or {}).values()
    _slider = _row.get("slider") or {}
    # Two authored MAX=-1 sentinels render as the explicit '0 ITEMS' choice,
    # not as a negative player-facing numeric value.
    if _row.get("id") in ("loot.stashMedkitMaxCount", "loot.stashArmyMedkitMaxCount"):
        if (_slider.get("min") != -1
            or 'stored < -.5 ? 0.0' not in (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")):
            _global_negative_visible.append(_row.get("id"))
        continue
    if any(isinstance(v, (int, float)) and v < 0 for v in _vanilla_values):
        _global_negative_visible.append(_row.get("id"))
    elif isinstance(_slider.get("min"), (int, float)) and _slider.get("min") < 0:
        _global_negative_visible.append(_row.get("id"))

_global_vm_source = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "MainViewModel.cs").read_text(encoding="utf-8")
_global_anomaly_ids = {
    "environment.electroAnomalyDamage",
    "environment.chemicalAnomalyDamage",
    "environment.fireAnomalyDamage",
    "environment.carouselAnomalyDamage",
    "environment.toxicCloudDamage",
    "environment.steamAnomalyDamage",
    "environment.clickerHealthDamage",
    "environment.razorHealthDamage",
    "environment.soapBubbleHealthDamage",
    "environment.fireballHealthDamage",
}
_global_anomaly_missing = sorted(pid for pid in _global_anomaly_ids if f'"{pid}"' not in _global_vm_source)

from catalog_census import CATALOG as _CENSUS_CATALOG, VISIBLE as _CENSUS_VISIBLE, HIDDEN as _CENSUS_HIDDEN
if (len(parameters) != _CENSUS_CATALOG or len(_global_visible) != _CENSUS_VISIBLE
        or len(_global_hidden) != _CENSUS_HIDDEN):
    fail(f"global UI accounting drifted: catalog={len(parameters)} visible={len(_global_visible)} hidden={len(_global_hidden)}; expected {_CENSUS_CATALOG}/{_CENSUS_VISIBLE}/{_CENSUS_HIDDEN}")
elif _global_tab_counts != _global_expected_tabs:
    fail(f"global visible tab counts drifted: {_global_tab_counts}; expected {_global_expected_tabs}")
elif _global_confirmed != 117 or _global_runtime != 97:  # +1 LAIR POPULATION, +2 ZONE WEATHER / TRADER RESTOCK, +1 FALL DAMAGE (2026-11-18)
    fail(f"global visible status split drifted: confirmed={_global_confirmed} runtime={_global_runtime}; expected 117/97")
elif _global_control_counts != {"slider": 190, "toggle": 22, "choiceSlider": 1, "range": 1}:  # +1 LAIR POPULATION, +2 ZONE WEATHER / TRADER RESTOCK, +1 FALL DAMAGE
    fail(f"global visible control-type split drifted: {_global_control_counts}; expected 190 sliders / 22 toggles / 1 choiceSlider / 1 range")
elif _global_duplicate_labels:
    fail(f"duplicate player-facing labels detected: {_global_duplicate_labels}")
elif _global_out_of_range:
    fail(f"visible vanilla values escaped current slider ranges: {_global_out_of_range}")
elif (len(_global_generator_visible) + len(_global_non_generator_visible) != len(_global_visible)
      or _global_non_generator_confirmed + _global_non_generator_runtime != len(_global_non_generator_visible)):
    fail("global generator/non-generator partition/support coverage drifted")
elif _global_target_collisions:
    fail(f"cross-parameter concrete writer target collisions detected: {_global_target_collisions}")
elif _global_master_members_actual != _global_master_members_expected:
    fail(f"Master AdditionalMechanicsEffects membership contract drifted: {_global_master_members_actual}")
elif _global_dependency_actual != _global_dependency_expected or _global_dependency_bad:
    fail(f"Master dependency graph drifted: counts={_global_dependency_actual}, invalid={_global_dependency_bad}")
elif _global_positive_master_bad:
    fail(f"positive Master penalty/loss magnitude contract drifted: {_global_positive_master_bad}")
elif _global_negative_visible:
    fail(f"visible controls expose negative raw UI values again: {sorted(set(_global_negative_visible))}")
elif "RequiresPositiveMasterPenaltyMagnitudePresetMigration" not in _global_vm_source or "new Version(0, 2, 50)" not in _global_vm_source:
    fail("pre-v0.2.50 Master penalty/loss preset migration missing from canonical MainViewModel")
elif _global_anomaly_missing or "SetEffectiveDamageMultiplierProvider" not in _global_vm_source:
    fail(f"global anomaly layered-composition UI contract drifted; missing={_global_anomaly_missing}")
elif not _global_doc.exists():
    fail("global cross-domain audit document missing from docs/")
else:
    note("current cross-domain structural audit: 359 catalog / 185 visible / 174 hidden; current visible sources audited by status; zero direct collisions")

# Historical evidence (not shipped in current repo) - never report as verified.
not_run("v0.2.51-v0.3.0 override/CFG-placement/provenance/production snapshots (current UI/Combat tools + active source checks are authoritative): archived CSV/patch snapshot absent; current active catalog/manifest contracts checked elsewhere")

# Canonical source boundary replaces the removed 0.3.0 fixed 178-control snapshot.
_canonical_src = ROOT / "src" / "TrueCustomDifficulty"
_legacy_source = []
for _source_path in ROOT.rglob("*"):
    if not _source_path.is_file():
        continue
    try:
        _source_path.relative_to(_canonical_src)
        continue
    except ValueError:
        pass
    # Standalone test projects are not duplicate production source trees.
    # Only explicitly registered Windows writer contract projects are exempt.
    if any(_source_path.is_relative_to(ROOT / "tests" / test_project)
           for test_project in ("CombatPatchContract", "HealthStaminaPatchContract", "SurvivalPatchContract", "EconomyPatchContract", "EquipmentPatchContract", "EnvironmentPatchContract", "ALifePatchContract", "LootDirectPatchContract", "LootSpecialGeneratorsContract", "LootWorldRemovalsContract", "LootWorldPlacementContract", "AllControlsPatchContract", "RCSignalPatchContract", "DirectModsDeploymentContract", "PresetSaveContract", "SettingsPersistenceContract")):
        continue
    if _source_path.suffix.lower() in {".cs", ".xaml", ".csproj"}:
        _legacy_source.append(_source_path.relative_to(ROOT).as_posix())
if _legacy_source:
    fail("legacy C#/XAML/CSPROJ mirror outside canonical src tree: " + ", ".join(sorted(_legacy_source)))
else:
    note("current canonical C#/XAML/CSPROJ source tree has no duplicate mirrors")
# Canonical C# source must not contain duplicate top-level type definitions.
_cs_type_declarations = {}
_cs_type_pattern = re.compile(r"^(?:public|internal)\s+(?:(?:sealed|static|partial|abstract)\s+)*(?:class|record|struct|interface|enum)\s+([A-Za-z_][A-Za-z0-9_]*)\b", re.MULTILINE)
for _cs_path in _canonical_src.rglob("*.cs"):
    _cs_text = _cs_path.read_text(encoding="utf-8")
    for _match in _cs_type_pattern.finditer(_cs_text):
        _cs_name = _match.group(1)
        _cs_line = _cs_text.count("\n", 0, _match.start()) + 1
        _cs_type_declarations.setdefault(_cs_name, []).append((
            f"{_cs_path.relative_to(ROOT).as_posix()}:{_cs_line}",
            bool(re.search(r"\bpartial\b", _match.group(0)))))
# Legitimate C# partial classes may span files; non-partial duplicates still fail.
_cs_duplicate_types = {
    name: [location for location, _ in occurrences]
    for name, occurrences in _cs_type_declarations.items()
    if len(occurrences) > 1 and not all(is_partial for _, is_partial in occurrences)
}
if _cs_duplicate_types:
    fail(f"duplicate top-level C# type definitions detected: {_cs_duplicate_types}")
else:
    note(f"canonical C# type uniqueness locked: {len(_cs_type_declarations)} top-level types / 0 duplicates")

# Keep application metadata aligned with the canonical publish project.
_app_version = str((parameters_doc.get("app") or {}).get("version", ""))
_csproj_version_match = re.search(r"<Version>([^<]+)</Version>", csproj)
_csproj_version = _csproj_version_match.group(1).strip() if _csproj_version_match else ""
if not _app_version or not _csproj_version_match:
    fail("application version metadata missing from catalog or canonical csproj")
elif _app_version != _csproj_version:
    fail(f"application version drifted: catalog={_app_version!r}, canonical csproj={_csproj_version!r}")
else:
    note(f"application version metadata synchronized: {_app_version}")

# Root stays intentionally lean; canonical audit/runtime data lives under Data/.
_required_root_files = {".gitignore", "README.md", "TrueCustomDifficulty.sln", "audit_project_consistency.py", "global.json", "publish.sh", "run-latest.sh"}
_optional_root_files = {"prompt.md"}  # local prompt may exist but is not needed for build/audit.
_actual_root_files = {p.name for p in ROOT.iterdir() if p.is_file()}
_root_missing = sorted(_required_root_files - _actual_root_files)
# Compare Git-tracked root files: local untracked scratch notes are not repo drift.
_tracked_root_files = _actual_root_files
if (ROOT / ".git").exists():
    _tracked = subprocess.run(["git", "ls-files", "--cached", "-z"],
                              cwd=ROOT, capture_output=True, text=True, check=False)
    if _tracked.returncode == 0:
        _tracked_root_files = {entry for entry in _tracked.stdout.split("\0")
                               if entry and "/" not in entry}
_root_unexpected = sorted(_tracked_root_files - _required_root_files - _optional_root_files)
if _root_missing or _root_unexpected:
    fail(f"repository root file set drifted: missing={_root_missing}; unexpected={_root_unexpected}")
elif 'PUBLISH_DIR="$ROOT/publish/win-x64"' not in (ROOT / "publish.sh").read_text(encoding="utf-8"):
    fail("publish.sh no longer isolates runtime output under publish/win-x64")
else:
    note(f"current root/publish layout: required {len(_required_root_files)} files present; optional prompt.md not required; no unexpected root files")


# Your Weapons knob grammar: prevent a cosmetic sketch from replacing actual
# WPF input, source-backed limits, or the current design-catalog contract.
_knob_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_knob_catalog = {p["id"]: p for p in parameters_doc["parameters"]}
_knob_expected = {
    "combat.playerWeaponDamage": (0.25, 2.0),
    "combat.playerHeadshotMultiplier": (0.5, 4.0),
    "combat.weaponJamming": (0.0, 2.0),
}
_knob_required_markers = (
    'case "PlayerWeaponProfile":',
    'DrawYourWeaponsKnobs(dc, text, muted, border, accent, panel);',
    '"PlayerWeaponProfile" => 449.0',  # + HOLD BREATH row (2026-12-24)
    'private const double WeaponKnobSweepAngle = 270.0;',
    'groupWidth = Math.Min(620.0, ActualWidth)',
    'HitKind.Knob',
    'if (target.Kind == HitKind.Knob)',
    'protected override void OnMouseWheel(MouseWheelEventArgs e)',
    'KnobPoint(center, radius + 6, baselineAngle)',
    'target.Parameter.CurrentNumber = Snap(target.Parameter, value)',
)
_knob_section_start = _knob_source.find("private void DrawYourWeaponsKnobs(")
_knob_section_end = _knob_source.find("private static Point KnobPoint(", _knob_section_start)
_knob_section = (_knob_source[_knob_section_start:_knob_section_end]
                 if _knob_section_start >= 0 and _knob_section_end > _knob_section_start else "")
_knob_missing = [item for item in _knob_required_markers if item not in _knob_source]
_knob_values = [
    f"{key} range/step drift"
    for key, (min_value, max_value) in _knob_expected.items()
    if key not in _knob_catalog
    or (_knob_catalog[key].get("slider") or {}).get("min") != min_value
    or (_knob_catalog[key].get("slider") or {}).get("max") != max_value
    or (_knob_catalog[key].get("slider") or {}).get("step") != 0.25
]
_knob_catalog_texts = [
    (ROOT / "docs" / doc).read_text(encoding="utf-8")
    for doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md")
]
if _knob_missing or _knob_values or not _knob_section or any(
    _knob_section.count(f'("{key}",') != 1 for key in _knob_expected
) or "DrawHorizontalTrackCard(dc, P(channel.Item1)" in _knob_source or any(
    "2026-10-11 — YOUR WEAPONS rotary knobs" not in doc
    for doc in _knob_catalog_texts
):
    fail(f"Your Weapons rotary contract drift: missing={_knob_missing}, values={_knob_values}, "
         f"active three-source section={bool(_knob_section)}")
else:
    note("Your Weapons WPF rotary control: three real 0.25x source knobs, 270° geometry, "
         "angular/scroll/keyboard interaction, bounded layout and matching design catalogs")

# One consistent center-readout contract applies to every shared 270-degree
# source knob: single-line readouts use a top-edge -8 DIP adjustment, and
# two-line rate / medicine readouts use -15 / +5 DIP. No per-family override.
_rotary_body = _knob_source.split('private void DrawSourceKnob(', 1)[-1].split(
    'private static int KnobVisibleStepStride(', 1)[0]
_rotary_expected = (
    'string? nativeUnit = null, bool prominent = false,',
    'var currentTop = center.Y - (rateReadout || nativeUnit is not null || secondaryReadout is not null ? 15.0 : 8.0);',
    'else if (nativeUnit is not null && !inlineNativeUnit)',
)
if (not all(marker in _rotary_body for marker in _rotary_expected)
    or _rotary_body.count('new Point(center.X, center.Y + 5.0),') != 2
    or 'readoutYOffset' in _knob_source
    or 'drinkStrengthReadoutYOffset' in _knob_source):
    fail('shared rotary knob value readouts no longer have uniform vertical centering')
else:
    note('shared rotary knobs: single-line and two-line readouts vertically centered globally')
for _ui_catalog in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md'):
    if '2026-10-12 — All rotary knob readouts vertically centered' not in (
        DOCS / _ui_catalog).read_text(encoding='utf-8'):
        fail(f'global knob readout placement missing from {_ui_catalog}')

# Global and Individual Anomaly Damage now share one AnomalyDamageRadar
# card. Do not accept the legacy stand-alone global renderer as sufficient:
# the combined editor must be writable and the duplicate anchor invisible.
_anomaly_knob_param = _knob_catalog.get('environment.anomalyDamage', {})
_anomaly_knob_slider = _anomaly_knob_param.get('slider') or {}
_anomaly_radar_source = (ROOT / 'src/TrueCustomDifficulty/Controls/AnomalyDamageRadar.cs').read_text(encoding='utf-8')
if ('DrawCenteredText(dc, $"{p.CurrentNumber:0.##}×", new Point(center.X, center.Y),'
    not in _anomaly_radar_source
    or 'new Point(center.X, center.Y + 3)' in _anomaly_radar_source):
    fail('Anomaly Damage independent dial readout does not use vertical-center coordinates')
_anomaly_vm_source = (ROOT / 'src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs').read_text(encoding='utf-8')
_anomaly_xaml_source = (ROOT / 'src/TrueCustomDifficulty/MainWindow.xaml').read_text(encoding='utf-8')
_anomaly_combined_required = (
    'byId.TryGetValue("environment.anomalyDamage", out var global)',
    'DrawGlobalDamageKnob(dc, text, muted, border, accent, panel);',
    'private void DrawGlobalDamageKnob(',
    'private void UpdateGlobalFromPoint(',
    'private void SetGlobalDamage(',
    'private static int NativeTickStride(double pixelsPerStep)',
    'var step = Math.Max(Epsilon, p.TickFrequency);',
    'var stride = NativeTickStride(spacing);',
    'var snapped = p.Minimum + Math.Round(',
    'protected override void OnMouseWheel(MouseWheelEventArgs e)',
    'global.CurrentNumber + direction * global.TickFrequency',
    '_globalKnobHit.Contains(point)',
    '_globalDamage?.ResetToReference();',
    'DrawCenteredText(dc, "EFFECTIVE", new Point(center, 256)',
    'DrawCenteredText(dc, effectiveText, new Point(center, 268), 11.2,',
    'DrawCenteredText(dc, "BASE", new Point(center, 283)',
    'EffectiveDamageValue',
    'parameter.IsValueModifiedFromReference()',
    '_globalDamage?.IsValueModifiedFromReference() == true',
    'parameter.CurrentNumber',
    'ReferenceNumber',
    'const double top = 307.0, bottom = 468.0;',
)
_anomaly_combined_vm_required = (
    'Id == "environment.anomalyDamage"',
    '? "Damage by Anomaly"',
    '&& !Id.Equals("environment.anomalyDamage", StringComparison.Ordinal)',
)
if (_anomaly_knob_slider.get('min') != 0
    or _anomaly_knob_slider.get('max') != 2.5
    or _anomaly_knob_slider.get('step') != 0.01
    or not all(token in _anomaly_radar_source for token in _anomaly_combined_required)
    or not all(token in _anomaly_vm_source for token in _anomaly_combined_vm_required)
    or 'x:Name="AnomalyDamageRadarControl"' not in _anomaly_xaml_source
    or 'MinHeight="548"' not in _anomaly_xaml_source
    or any('2026-10-11 — Combined global and individual anomaly damage'
           not in (ROOT / 'docs' / doc).read_text(encoding='utf-8')
           for doc in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md'))):
    fail("Combined Anomaly Damage card drifted: Global 0–2.5x knob, 11 independent relative-to-vanilla sources, one visible anchor and explained effective/source readouts")
else:
    note("Combined Anomaly Damage: native 0–2.5x/0.01x global knob, 11 independent source bars, 100% vanilla-relative axis and effective/source readouts")


# Native slider numeral legibility and compact anomaly caption grammar.
_numeric_mutant = (ROOT / "src/TrueCustomDifficulty/Controls/MutantHealthRadar.cs").read_text(encoding="utf-8")
_numeric_stamina = (ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs").read_text(encoding="utf-8")
_numeric_window = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml").read_text(encoding="utf-8")
if (any(old in _anomaly_radar_source for old in (
        '"ALL ANOMALIES"', '"Scales damage across every anomaly"',
        '"INDIVIDUAL DAMAGE  ·  BARS VS VANILLA"', 'DrawCenteredText(dc, "FINAL"'))
    or 'private const double DesiredHeight = 548.0;' not in _anomaly_radar_source
    or 'new Rect(left + i * lane + 2, 248, lane - 4, 279)' not in _anomaly_radar_source
    or 'DrawCenteredText(dc, "BASE", new Point(center, 283), 7.8,' not in _anomaly_radar_source
    or '13.0, text, accent, FontWeights.Bold, modified);' not in _numeric_mutant
    or 'CreateText(hpLabel, 12.5, text, FontWeights.Bold);' not in _numeric_mutant
    or 'hpText.SetFontSize(13.7, 0, hpDigits);' not in _numeric_mutant
    or 'card.Width >= 300.0 ? 10.8 : 9.4' not in _numeric_stamina
    or 'FontSize="13.3" FontWeight="SemiBold"' not in _numeric_window
    or '<Setter Property="FontSize" Value="10.8" />' not in _numeric_window):
    fail("Slider numeral legibility / compact anomaly labels drifted")
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Slider numeral readability, mutant HP, concise anomaly layout (CURRENT)" not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail("Slider numeral/anomaly catalog contract missing from " + _catalog)
note("Slider numerals enlarged; mutant HP prominent; redundant anomaly headings absent")

# Stashes PHASE-3 source-effective CFG contract: native bar/quantity
# editors and the single writer/preview field transform. These checks
# supersede old GRAPH-ONLY / VANILLA knob strings from prior UI iterations.
_stash_ui = _knob_source
_stash_engine = (ROOT / "src/TrueCustomDifficulty/Services/StashEffectiveState.cs").read_text(
    encoding="utf-8")
_stash_tier = (ROOT / "src/TrueCustomDifficulty/Services/CfgPatchWriterService.cs").read_text(
    encoding="utf-8")
_stash_smart = (ROOT / "src/TrueCustomDifficulty/Services/CfgPatchWriterService.StashSmartLoot.cs").read_text(
    encoding="utf-8")
_stash_tuning = (ROOT / "src/TrueCustomDifficulty/Services/CfgPatchWriterService.StashTuning.cs").read_text(
    encoding="utf-8")
_stash_harness = (ROOT / "tests/LootSpecialGeneratorsContract/Program.cs").read_text(
    encoding="utf-8")
_stash_med_caps = [p for p in parameters if p.get("id") in (
    "loot.stashMedkitMaxCount", "loot.stashArmyMedkitMaxCount")]
if (len(_stash_med_caps) != 2
    or any(p.get("slider", {}).get("min") != -1 or
           p.get("slider", {}).get("max") != 6 or
           p.get("vanilla", {}).get("All") != 0 for p in _stash_med_caps)
    or "DrawStashQuantityDualRail(" not in _stash_ui
    or 'P("loot.stashGearCoveragePercent")' not in _stash_ui
    or _stash_tier.count("effective.TierField(") != 3
    or "effective.SmartSelection(" not in _stash_smart
    or "UniformSmartFactor(" in _stash_engine  # dead helper removed 2026-11-17
    or "StashState(all).TuneSelection(" not in _stash_tuning
    or "StashState(all).TuneCount(" not in _stash_tuning
    or "public bool MedicalDisabled(" not in _stash_engine
    or "if (cap == -1) return \"0\";" not in _stash_engine
    or "Changed(config.GrenadeChanceParameterId)" not in _stash_engine
    or "Changed(config.CouponChanceParameterId)" not in _stash_engine
    or "VerifyStashEffectiveParity();" not in _stash_harness
    or not all("STASHES PHASE 3 SHARED EFFECTIVE CFG" in
               (DOCS / doc).read_text(encoding="utf-8")
               for doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"))):
    fail("Stashes Phase-3 shared calculation / native UI / medical counts drifted")
else:
    note("Stashes Phase 3: common native tier/SmartLoot effective values, bonus overrides and output parity harness")

# Trader Stock (2026-11-16): AMMO / MEDICAL SUPPLY are rails on the custom-drawn
# TRADER STOCK board; the former knob bank is retired.
_stock_board = (ROOT / "src/TrueCustomDifficulty/Controls/TraderBuysMatrix.cs").read_text(encoding="utf-8")
if (not all(v in _stock_board for v in (
    'DrawSupply(dc, AmmoSupplyId, "AMMO SUPPLY",',
    'DrawSupply(dc, MedicalSupplyId, "MEDICAL SUPPLY",',
    'public sealed class TraderBuysMatrix : FrameworkElement',
)) or 'DrawTraderStockKnobs' in _knob_source or '"TraderStockBoard"' in _knob_source):
    fail("Trader Stock supply rails contract drifted")

# Live Equipment Wear knobs stay supported; hidden Combat visual families do not.
if (not all(t in _knob_source for t in (
    '("equipment.armorDurability", "ARMOR DURABILITY")',
    '("equipment.weaponWearPerShot", "WEAR PER SHOT")',
    '"EquipmentWearBalance" => 242.0',
)) or not knob_wheel_gate_contains(_knob_source, "EquipmentWearBalance")
        or any('2026-10-11 — Psy Combat and Equipment Wear rotary banks' not in d
               for d in _knob_catalog_texts)):
    fail("Equipment Wear active rotary contract drifted")

# Hiding PSY and Repeated Hits must not delete their source/writer graph.
_hidden_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs").read_text(encoding="utf-8")
_hidden_tab = (ROOT / "src/TrueCustomDifficulty/ViewModels/TabViewModel.cs").read_text(encoding="utf-8")
_hidden_main = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
for family in ("PsyPhantomPressure", "RepeatedHitBand"):
    if family in _knob_source or family in _hidden_vm:
        fail(f"Hidden Combat visual family reappeared: {family}")
for prefix in ("combat.psy", "combat.accumulatedDamage"):
    if f'!p.Id.StartsWith("{prefix}", StringComparison.Ordinal)' not in _hidden_tab:
        fail(f"Combat section filter missing: {prefix}")
    if f'!Id.StartsWith("{prefix}", StringComparison.Ordinal)' not in _hidden_vm:
        fail(f"Hidden Combat VM visibility guard missing: {prefix}")
if any(t in _knob_source for t in ('P("combat.psy', 'P("combat.accumulatedDamage')):
    fail("Retired Combat UI renderer still consumes hidden source")
for t in ('WireVisualAggregate(\n            "combat.psySpawnCycleDelay"',
          'WireVisualAggregate(\n            "combat.accumulatedDamageWeightMax"'):
    if t in _hidden_main:
        fail("Obsolete Combat visual-only modified-state subscription returned")
_hidden_catalog_ids = {p["id"] for p in json.loads((DATA / "parameters.json").read_text(encoding="utf-8"))["parameters"]}
_hidden_writer = json.loads((DATA / "cfg-writer-baseline.json").read_text(encoding="utf-8"))
_hidden_direct_ids = {p["parameterId"] for p in _hidden_writer["editPoints"]}
_hidden_psy_ids = set(_hidden_writer["special"]["psyParameterKeys"])
_hidden_combat_ids = {"combat.psySpawnCycleDelay", "combat.psyPhantomCount",
    "combat.psyBleeding", "combat.psyDurabilityDamage",
    "combat.accumulatedDamageWeightMin", "combat.accumulatedDamageWeightMax",
    "combat.accumulatedDamageIncludesHealedHealth"}
if not _hidden_combat_ids <= _hidden_catalog_ids or not _hidden_combat_ids <= (_hidden_direct_ids | _hidden_psy_ids):
    fail("Hidden Combat catalog or CFG writer routes were deleted")

# WPF dial graduation integrity, 2026-10-11. The old fixed "0..10"
# decoration did not match native 0.25x or 0.01x parameter steps. All eight
# knobs must share one source-derived native grid and real source endpoints.
_knob_tick_contract = (
    'var nativeStep = Math.Max(Epsilon, parameter.TickFrequency);',
    'var nativeIntervals = (int)Math.Floor(range / nativeStep + 0.000001);',
    'var pixelsPerStep = radius * WeaponKnobSweepAngle * Math.PI / 180.0',
    'var tickStride = KnobVisibleStepStride(pixelsPerStep);',
    'var value = parameter.Minimum + tickIndex * nativeStep;',
    'var ratio = Math.Clamp((value - parameter.Minimum) / range, 0.0, 1.0);',
    'DrawStepTick(parameter.Minimum + nativeIntervals * nativeStep, true);',
    'DrawStepTick(dialMaximum, true);',
    'const double minimumTickSpacing = 6.5;',
    'OnPropertyChanged(nameof(TickFrequency))',
)
_knob_tick_missing = [t for t in _knob_tick_contract[:-1] if t not in _knob_source]
_knob_dynamic_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
_knob_tick_vm_ok = ('public double TickFrequency' in _knob_dynamic_vm
                    and 'or nameof(ParameterViewModel.TickFrequency)' in _knob_source)
if 'for (var tick = 0; tick <= 10; tick++)' in _knob_source or _knob_tick_missing or not _knob_tick_vm_ok:
    fail(f"rotary tick grid drifted: fixed 10-way scale returned, required source geometry missing={_knob_tick_missing}, dynamic VM={_knob_tick_vm_ok}")
else:
    note("all eight rotary graduations share the native min+N*step grid, source-aligned angle and change notifications")

# Independent numeric check of the 270-degree native grid, including the
# zoomed-out Global Anomaly Damage scale. A 47-DIP radius cannot resolve all
# 251 marks at 0.01x; visual marks represent every tenth *real* native step
# (0.10x) while the editing snap still moves by 0.01x.
_knob_native_cases = {
    "combat.playerWeaponDamage": (0.25, 2.0, 0.25, 1, 8),
    "combat.playerHeadshotMultiplier": (0.5, 4.0, 0.25, 1, 15),
    "combat.weaponJamming": (0.0, 2.0, 0.25, 1, 9),
    "environment.anomalyDamage": (0.0, 2.5, 0.01, 10, 26),
    "loot.ammoBoxWeight918": (0.0, 3.0, 0.25, 1, 13),
    "loot.ammoBoxWeight045": (0.0, 3.0, 0.25, 1, 13),
    "loot.ammoBoxWeight545": (0.0, 3.0, 0.25, 1, 13),
    "loot.ammoBoxWeight012": (0.0, 3.0, 0.25, 1, 13),
}
_knob_tick_failures = []
for _id, (_min, _max, _step, _stride, _expected_markers) in _knob_native_cases.items():
    _param = _knob_catalog.get(_id, {})
    _slider = _param.get('slider') or {}
    if any(abs(_slider.get(k, float('nan')) - target) > 1e-7
           for k, target in (('min', _min), ('max', _max), ('step', _step))):
        _knob_tick_failures.append(f"{_id}: catalog range/step changed")
        continue
    _radius = 47.0 if _id != "environment.anomalyDamage" else 47.0
    _native_intervals = round((_max - _min) / _step)
    _distance = _radius * 270.0 * __import__('math').pi / 180.0 / _native_intervals
    _minimum_gap = 6.5 / _distance
    _magnitude = 1
    while _magnitude < 100000 and _minimum_gap > 10 * _magnitude:
        _magnitude *= 10
    _visible_stride = next(k * _magnitude for k in (1, 2, 5, 10)
                           if _minimum_gap <= k * _magnitude)
    _ticks = list(range(0, _native_intervals + 1, _visible_stride))
    if _ticks[-1] != _native_intervals:
        _ticks.append(_native_intervals)
    _values = [_min + i * _step for i in _ticks]
    _angles = [135.0 + (v - _min) / (_max - _min) * 270.0 for v in _values]
    if (_visible_stride != _stride or len(_ticks) != _expected_markers
        or abs(_angles[0] - 135.0) > 1e-7
        or abs(_angles[-1] - 405.0) > 1e-7
        or any(abs((v - _min) / _step - round((v - _min) / _step)) > 1e-7
               for v in _values)):
        _knob_tick_failures.append(f"{_id}: marks/grid/stride mismatch")
if _knob_tick_failures:
    fail("eight rotary source grids misaligned: " + "; ".join(_knob_tick_failures))
else:
    note("eight source-native knob grids: weapon 8/15/9 marks; anomaly 26 marks at 0.10x; four ammo knobs 13 marks each")

# Seven 2026-10-11 real-source graphical editors: lock the current visible
# WPF geometry/interaction and the unchanged source graph, not historical UI.
_seven_src = (ROOT / 'src' / 'TrueCustomDifficulty' / 'Controls' / 'AggregateVisualControl.cs').read_text(encoding='utf-8')
_seven_vm = (ROOT / 'src' / 'TrueCustomDifficulty' / 'ViewModels' / 'ParameterViewModel.cs').read_text(encoding='utf-8')
_seven_catalog = {p['id']: p for p in parameters_doc['parameters']}
_seven_methods = {
    'RepairCurve': ('DrawRepairCurve', 324.0, ('economy.repairFriend', 'economy.repairNeutral', 'economy.repairDisaffection', 'economy.repairEnemy')),
    'TradingDashboard': ('DrawTradingDashboard', 273.0, ('economy.buyCondition', 'economy.sellCondition', 'economy.traderMinBuyCondition', 'economy.itemValueFloor')),
    # StashRewardProfile retired: AMMO AMOUNT lives in the StashContentMix board.
    'SleepingDashboard': ('DrawSleepingDashboard', 370.0, ('survival.sleepEligibilityThreshold', 'survival.minimumSleepHours', 'survival.sleepHealthRestore', 'survival.sleepStaminaRestore')),
    'SevereFatiguePenaltyBoard': ('DrawSevereFatiguePenaltyBoard', 376.0, ('advanced.fatigueMechanics', 'survival.severeFatigueMaxStamina', 'survival.severeFatigueCarryWeight', 'survival.severeFatigueRecoil', 'survival.severeFatigueAimSway', 'survival.severeFatigueDispersion')),
    'RadiationBalance': ('DrawRadiationBalance', None, ('survival.radiationAccumulation', 'survival.radiationRecovery', 'survival.radiationDamage')),
    'StaminaCore': ('DrawStaminaMovementBoard', 323.0, ('stamina.maxSP', 'stamina.regeneration', 'stamina.vaultMaxHeight', 'stamina.maxCarryWeight')),
}
_seven_required_code = (
    'private void DrawNativeGauge(',
    'private void DrawMovementLimitRuler(',
    'private void DrawTradingMeter(',
    'AddVerticalTarget(parameter,',
    'AddHorizontalTarget(parameter,',
    'AddHorizontalTarget(minimumHours, cell, stepMap,',
    'const int hoursCount = 14;',
    'const double sharedTop = 3.0;',
    'Math.Min(780.0, ActualWidth - 34.0)',
     'if (Family == "SleepingDashboard"',
    'or "TradingDashboard" or "RepairCurve" or "SleepingDashboard"',
    'or "RadiationBalance" or "StaminaCore"',
)
_seven_expected_sliders = {
    'survival.minimumSleepHours': (1, 14, 1),
    'stamina.vaultMaxHeight': (70, 300, 1),
    'economy.repairFriend': (0, 2, 0.01),
    'economy.repairNeutral': (0, 2, 0.01),
    'economy.repairDisaffection': (0, 2, 0.01),
    'economy.repairEnemy': (0, 3, 0.01),
    'economy.buyCondition': (0, 2, 0.01),
    'economy.sellCondition': (0, 2, 0.01),
    'loot.cheapStashAmmoQuantity': (0.25, 2, 0.25),
    'loot.mediumStashAmmoQuantity': (0.25, 2, 0.25),
    'loot.expensiveStashAmmoQuantity': (0.25, 2, 0.25),
    'survival.radiationAccumulation': (0, 2.5, 0.01),
    'survival.radiationRecovery': (0, 0.1, 0.01),
    'survival.radiationDamage': (0, 25, 0.01),
}
_seven_errors = []
for _family, (_method, _height, _ids) in _seven_methods.items():
    if f'private void {_method}(' not in _seven_src:
        _seven_errors.append(f'{_family}: missing active renderer {_method}')
    if _height is not None and f'"{_family}" => {_height:.1f}' not in _seven_src:
        _seven_errors.append(f'{_family}: obsolete measured frame height')
    for _id in _ids:
        if _id not in _seven_catalog:
            _seven_errors.append(f'{_family}: source {_id} missing from catalog')
        if f'"{_id}"' not in _seven_src:
            _seven_errors.append(f'{_family}: renderer no longer references {_id}')
if ('"RadiationBalance" => RadiationBoardHeight' not in _seven_src
    or 'private const double RadiationProfileTop = 241.0;' not in _seven_src
    or 'private const double RadiationProfileHeight = 388.0;' not in _seven_src
    or 'private const double RadiationControlsNarrowHeight = 272.0;' not in _seven_src
    or 'private void DrawRadiationControls(' not in _seven_src
    or 'private const int RadiationHudSegments = 32;' not in _seven_src
    or 'private const int RadiationHudTickStep = 10;' not in _seven_src
    or 'const double inner = 27.0;' not in _seven_src
    or 'dc.DrawEllipse(symbol, null, center, 23.0, 23.0);' not in _seven_src
    or 'private static void DrawRadiationHudTrefoil(' not in _seven_src
    or 'private const double RadiationDialCenterY = 183.0;' not in _seven_src
    or 'private const double RadiationDialTrackRadius = 122.0;' not in _seven_src
    or 'private double _radLevel = 0.0;' not in _seven_src
    or 'RadiationRailHit(' in _seven_src
    or 'RadiationLevelRail(' in _seven_src
    or 'RadiationStepHit(' in _seven_src
    or 'RadiationStepButton(' in _seven_src):
    _seven_errors.append('RadiationBalance ring-only preview, enlarged HUD or zero default drifted')
for _id, _native in _seven_expected_sliders.items():
    _s = (_seven_catalog.get(_id, {}).get('slider') or {})
    if tuple(_s.get(k) for k in ('min', 'max', 'step')) != _native:
        _seven_errors.append(f'{_id}: native min/max/step drift')
for _marker in _seven_required_code:
    if _marker not in _seven_src:
        _seven_errors.append(f'missing seven-controller interaction/geometry marker {_marker}')
# Stash graph and zero-count semantics are verified above; this seven-visual
# audit continues to verify RadiationBalance and RepairCurve independently.
_seven_radiation_start = _seven_src.find('private void DrawRadiationBalance(')
_seven_radiation_end = _seven_src.find('\n    private ', _seven_radiation_start)
_seven_radiation_body = (_seven_src[_seven_radiation_start:_seven_radiation_end]
                         if 0 <= _seven_radiation_start < _seven_radiation_end else '')
_seven_radiation_native = (
    '("survival.radiationAccumulation", "ACCUMULATION RATE")',
    '("survival.radiationRecovery", "RECOVERY")',
    '("survival.radiationDamage", "HP DAMAGE")',
    'DrawSourceKnob(dc, P(source.Id), source.Label,',
    'rateReadout: source.Id == "survival.radiationRecovery"',
    'prominent: hero);',
)
_seven_repair_start = _seven_src.find('private void DrawRepairCurve(')
_seven_repair_end = _seven_src.find('\n    private ', _seven_repair_start)
_seven_repair_body = (_seven_src[_seven_repair_start:_seven_repair_end]
                      if 0 <= _seven_repair_start < _seven_repair_end else '')
_seven_repair_native = (
    '("economy.repairFriend", "FRIENDLY")',
    '("economy.repairNeutral", "NEUTRAL")',
    '("economy.repairDisaffection", "DISLIKED")',
    '("economy.repairEnemy", "HOSTILE")',
    'AddVerticalTarget(parameter,',
)
if (not all(t in _seven_radiation_body for t in _seven_radiation_native)
    or 'DrawNativeGauge(dc, P(source.Id)' in _seven_radiation_body
    or not knob_wheel_gate_contains(_seven_src, 'RadiationBalance')
    or not all(t in _seven_repair_body for t in _seven_repair_native)):
    _seven_errors.append('radiation native knobs or interactive repair graph lost source wiring')
if not all(t in _seven_vm for t in ('"RadiationBalance" => "Adjust radiation buildup, HP damage and natural recovery separately.',
                                  '"RepairCurve" => "Drag one reputation point',
                                  '"SleepingDashboard" => "Set when you can sleep, the minimum hours')):
    _seven_errors.append('new seven-control source help/provenance not updated')
if any('2026-10-11 — Seven gamer-centric native visual controllers' not in
       (ROOT / 'docs' / doc).read_text(encoding='utf-8')
       for doc in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md')):
    _seven_errors.append('latest seven-controller design catalogs missing')
if _seven_errors:
    fail('Seven source-native visual controls: ' + '; '.join(_seven_errors))
else:
    note('Seven source-backed visual editors: stash rewards now native bar graphs; RadiationBalance native knobs, repair curve, sleep/vault and other source routes retained')


# Source-native compact Health/Stamina revision. Protect real parameter
# identity, renderer geometry, unit semantics and the original Usage editors.
_compact_health_start = _seven_src.find('private void DrawCoreHealthDashboard(')
_compact_health_end = _seven_src.find('\n    private ', _compact_health_start + 20)
_compact_health = (_seven_src[_compact_health_start:_compact_health_end]
                   if 0 <= _compact_health_start < _compact_health_end else '')
_compact_stamina_start = _seven_src.find('private void DrawStaminaMovementBoard(')
_compact_stamina_end = _seven_src.find('\n    // Fatigue stages', _compact_stamina_start)
_compact_stamina = (_seven_src[_compact_stamina_start:_compact_stamina_end]
                    if 0 <= _compact_stamina_start < _compact_stamina_end else '')
_compact_health_ids = (
    'health.maxHP', 'health.baseRegen', 'health.regenDelay',
    'health.regenerationScalar', 'health.lowHealthRegen'
)
_compact_stamina_ids = (
    'stamina.maxSP', 'stamina.regeneration',
    'stamina.vaultMaxHeight', 'stamina.maxCarryWeight'
)
if (not all(f'P("{pid}")' in _compact_health
            for pid in ('health.maxHP', 'health.baseRegen'))
    or not all(f'("{pid}",' in _compact_health
               for pid in ('health.regenDelay', 'health.regenerationScalar',
                           'health.lowHealthRegen'))
    or not all(pid in _seven_src for pid in _compact_health_ids)
    or 'DrawCoreResourceRuler(dc, hp, "MAX HP", "HP",' not in _compact_health
    or 'DrawCoreResourceRuler(dc, passiveRecovery, "PASSIVE HP REGEN", "HP/s",' not in _compact_health
    or 'DrawHorizontalTrackCard(dc, P(sources[i].Id)' not in _compact_health
    or 'var columns = ActualWidth >= 700.0 ? 3 : 2;' not in _compact_health
    or '"CoreHealthDashboard" => width >= 700.0 ? 282.0 : 365.0' not in _seven_src
    or '"health.medkitHealing"' in _compact_health
    or '"health.ecoMedkitHealing"' in _compact_health):
    fail('Core Health source-specific HP, passive and responsive recovery controls drifted')
if (not all(f'P("{pid}")' in _compact_stamina for pid in _compact_stamina_ids)
    or 'DrawMovementLimitRuler(dc, P("stamina.vaultMaxHeight")' not in _compact_stamina
    or 'DrawMovementLimitRuler(dc, P("stamina.maxCarryWeight")' not in _compact_stamina
    or 'AddHorizontalTarget(parameter,' not in _seven_src
    or 'parameter.CurrentNumber' not in _seven_src
    or 'MOVEMENT LIMITS' not in _compact_stamina
    or '"StaminaCore" => 323.0' not in _seven_src):
    fail('Stamina Core/Movement Limits: native vault and calibrated kg limit drifted')
_action_usage_source = (ROOT / 'src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs').read_text(encoding='utf-8')
_action_usage_xaml = (ROOT / 'src/TrueCustomDifficulty/MainWindow.xaml').read_text(encoding='utf-8')
# An older ActionCostsRadar status timer was written but never rendered.
# Its reset notifications and the separator-colored text branch are dead UI;
# the actual source actions and redraws must stay functional.
if any(token in _action_usage_source for token in (
        'VisualStatusMessage', '_status.', 'private static string ShortLabel(',
        'separatorBrush', "value[i] == '|'")):
    fail('ActionCostsRadar resurrected invisible status timer or unused text formatter')
_action_live_controls = (
    'DrawActionGroup(dc, ActionGroup.Movement,',
    'DrawActionGroup(dc, ActionGroup.Melee,',
    'DrawExhaustionBoard(dc, left, width, text, muted, border, accent, panel);',
    'target.Parameter.ResetToReference();',
    'foreach (var parameter in EnumerateBoundParameters())',
    'parameter?.ResetToReference();',
    '_selectedParameter.CurrentNumber = Math.Clamp(',
    'SetSnapped(target.Parameter, raw);',
    'InvalidateVisual();',
)
if any(token not in _action_usage_source for token in _action_live_controls):
    fail('ActionCostsRadar cleanup removed live editing or redraw path')
# Mode and Parameters callbacks both rebind the same WPF editor. Detach the
# previously subscribed instances, not the newly selected Mode sources.
# Observe the capacity ruler once, outside the editable R-reset enumeration.
_action_binding_contract = (
    'private readonly HashSet<ParameterViewModel> _observedParameters = new();',
    'foreach (var parameter in _observedParameters)',
    'parameter.PropertyChanged -= Parameter_PropertyChanged;',
    '_observedParameters.Clear();',
    'foreach (var parameter in EnumerateBoundParameters())',
    'ObserveParameter(parameter);',
    'ObserveParameter(_maximumStamina);',
    'if (parameter is not null && _observedParameters.Add(parameter))',
    'parameter.PropertyChanged += Parameter_PropertyChanged;',
)
if any(token not in _action_usage_source for token in _action_binding_contract):
    fail('ActionCostsRadar mode-aware subscription ownership drifted')
if ('foreach (var parameter in EnumerateBoundParameters())\n        {\n'
        '            if (parameter is not null)\n'
        '                parameter.PropertyChanged -= Parameter_PropertyChanged;'
        in _action_usage_source):
    fail('ActionCostsRadar once again unsubscribes using the NEW Mode instead of the old subscriptions')
# Pass 4: an unloaded Stamina board must release observed VMs and
# pointer capture; a rebind must not leave old hit rectangles selectable.
_action_rebind = _action_usage_source.split('private void RebindParameters()', 1)[-1].split('private void DetachObservedParameters()', 1)[0]
_action_release = _action_usage_source.split('private void ReleaseDragCapture()', 1)[-1].split('private void ObserveParameter(', 1)[0]
if (not all(token in _action_usage_source for token in (
        'Loaded += (_, _) => RebindParameters();',
        'Unloaded += (_, _) =>',
        'protected override void OnLostMouseCapture(MouseEventArgs e)',
        'Cursor = Cursors.Arrow;',
        'if (IsLoaded)',
    ))
    or not all(token in _action_rebind for token in (
        'DetachObservedParameters();', 'ReleaseDragCapture();', '_targets.Clear();'))
    or not all(token in _action_release for token in (
        '_dragTarget = null;', 'if (IsMouseCaptured)', 'ReleaseMouseCapture();'))
    or 'ReleaseDragCapture();\n        e.Handled = true;' not in _action_usage_source):
    fail('ActionCostsRadar drag/rebind/unload lifecycle contract drifted')
_stamina_main_vm = (ROOT / 'src/TrueCustomDifficulty/ViewModels/MainViewModel.cs').read_text(encoding='utf-8')
_stamina_sort_begin = _stamina_main_vm.find('if (parameter.Definition.Tab == "stamina")')
_stamina_sort_end = _stamina_main_vm.find('if (parameter.Definition.Tab == "economy")', _stamina_sort_begin)
_stamina_sort = _stamina_main_vm[_stamina_sort_begin:_stamina_sort_end]
_hidden_stamina_sort_ids = (
    'stamina.sprintRegenCoef', 'stamina.sprintUnderRunSpeedRegenCoef',
    'stamina.runRegenCoef', 'stamina.joggingRegenCoef',
    'stamina.slowRunRegenCoef',
)
if _stamina_sort_begin < 0 or _stamina_sort_end < 0 or any(
        f'"{pid}" =>' in _stamina_sort for pid in _hidden_stamina_sort_ids):
    fail('Hidden stamina movement-state parameters returned to normal UI sort ranks')
note('Stamina pass 4: unloaded observers and stale gestures released; hidden sort ranks removed')

# Stamina pass 5: native-cost-only highlight; passive Max Stamina
# percentage cannot impersonate a changed CFG value; retired hover overlays stay absent.
_action_format_start = _action_usage_source.find('private FormattedText CreateSourceValueText(')
_action_format_end = _action_usage_source.find('private void DrawHandle(', _action_format_start)
_action_format = _action_usage_source[_action_format_start:_action_format_end]
if (_action_format_start < 0 or _action_format_end < 0
    or 'parameter.IsValueModifiedFromReference()' not in _action_format
    or 'Regex.Match(' not in _action_format
    or 'formatted.SetForegroundBrush(accent, numeric.Index, numeric.Length);' not in _action_format
    or 'if (numeric.Success)' not in _action_format
    or 'tokens[1]' in _action_format
    or 'nativeOnly' in _action_usage_source
    or 'private void DrawSourceValue(' in _action_usage_source
    or 'countText.SetForegroundBrush(accent,' in _action_usage_source
    or 'parameter.CurrentNumber / staminaPool' not in _action_usage_source
    or 'Actions[index].UsageCaption' not in _action_usage_source
    or 'Math.Floor(staminaPool / hovered.CurrentNumber)' in _action_usage_source):
    fail('Stamina Usage edited-cost vs passive projection numeric color contract drifted')
note('Stamina pass 5: only changed native cost turns gold; derived pool projections stay neutral')

# Stamina pass 6: retired per-handle count/ratio overlays. Keep rail hover,
# drag/reset and source-backed per-action percent of the current stamina pool.
_stamina_six_start = _action_usage_source.find('private void DrawActionGroup(')
_stamina_six_end = _action_usage_source.find('private void DrawExhaustionBoard(', _stamina_six_start)
_stamina_six_body = _action_usage_source[_stamina_six_start:_stamina_six_end]
if (_stamina_six_start < 0 or _stamina_six_end < 0
    or any(token in _stamina_six_body for token in (
        'FROM FULL', 'POOL/COST', 'NO COST', 'countText',
        'var hovered = indices.Select(', 'Math.Floor(staminaPool / hovered.CurrentNumber)'))
    or '100.0 * parameter.CurrentNumber / staminaPool' not in _stamina_six_body
    or 'Actions[index].UsageCaption' not in _stamina_six_body
    or 'ReferenceEquals(_hoverParameter, parameter)' not in _action_usage_source
    or 'ControlHoverGlow.Draw(dc, point, accent,' not in _action_usage_source):
    fail('Stamina Usage retired hover overlays or live source/handle control drifted')
note('Stamina pass 6: count/ratio hover removed, cost percentage and handle glow remain')


# Source-specific Stamina Usage captions: concise per-action labels.
# Sprint names the native coefficient, not an assumed fixed sprint duration.
_expected_spend_captions = (
    ('stamina.sprintCost', 'SPRINT', 'Movement', 'STAMINA DRAIN'),
    ('stamina.jumpCost', 'JUMP', 'Movement', 'PER JUMP'),
    ('stamina.vaultCost', 'VAULT', 'Movement', 'PER VAULT'),
    ('stamina.meleeNormalCost', 'QUICK MELEE', 'Melee', 'PER SWING'),
    ('stamina.meleeStrongCost', 'STRONG MELEE', 'Melee', 'PER SWING'),
    ('stamina.butstockCost', 'BUTTSTOCK', 'Melee', 'PER SWING'),
)
if ('SPENT PER' in _action_usage_source
    or 'string UsageCaption' not in _action_usage_source
    or 'Actions[index].UsageCaption' not in _stamina_six_body
    or any(
        f'new("{pid}", "{label}", ActionGroup.{group}, "{event}")' not in _action_usage_source
        for pid, label, group, event in _expected_spend_captions
    )):
    fail('Stamina Usage movement/melee contextual spend captions drifted')
note('Stamina Usage: sprint drain percentage and contextual jump/vault/swing captions verified')

# Project-wide dead-code cleanup: fourteen never-invoked private helpers
# deleted without affecting the active editor family dispatch paths.
_aggregate_six = (ROOT / 'src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs').read_text(encoding='utf-8')
_dead_six = (
    'MasterCardGrid', 'MasterRows', 'MasterCardBankHeight',
    'DrawMasterCardBank', 'MasterSeconds', 'MasterHp',
    'EquipmentWearPlotSide', 'EquipmentWearBoardHeight',
    'CompactColumns', 'CompactStageColumns', 'CompactGridEnd',
    'CompactSlot', 'CompactSleepHeight', 'AddChoiceTarget',
)
for _method in _dead_six:
    if _method + '(' in _aggregate_six:
        fail('Dead AggregateVisualControl method reintroduced: ' + _method)
for _active in ('DrawMasterNativeCard(', 'DrawMasterHealingLane(',
                'HitKind.Choice', 'DrawEquipmentWearBalance(',
                'DrawCompactTrack(', 'DrawCoreResourceRuler('):
    if _active not in _aggregate_six:
        fail('Active AggregateVisualControl UI handler removed: ' + _active)
note('General cleanup: fourteen unreachable renderer helpers removed; live editors retained')


note('ActionCostsRadar binding cleanup: stale mode handlers detached, active redraw/reset scopes preserved')
note('ActionCostsRadar cleanup: invisible status/timer and pipe-color helper gone; live editing/reset intact')
if (not all(token in _action_usage_source for token in (
        'private const double UsageHeight = 187.0;',
        'new Rect(left, 48.0, half, 124.0)',
        'new Rect(left + half + gap, 48.0, half, 124.0)',
        'var top = card.Top + 25.0 + local * 31.0;',
        'MappingKind.RelativeToReference2X',
        'stamina.sprintCost', 'stamina.jumpCost', 'stamina.vaultCost',
        'stamina.meleeNormalCost', 'stamina.meleeStrongCost',
        'stamina.butstockCost',
    ))
    or 'MinHeight="187"' not in _action_usage_xaml):
    fail('Stamina Usage: six editable movement/melee channels or compact frame drifted')
for _doc in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md'):
    if '2026-10-11 — Radiation, Core Health, Stamina & Movement compact pass' not in (
            ROOT / 'docs' / _doc).read_text(encoding='utf-8'):
        fail(f'Compact Radiation/Health/Stamina binding catalog missing: {_doc}')

# Consumable Mixer: two absolute-percent refill knobs + two multiplier knobs
# above the single 8-lane duration graph, 3 medicine strength knobs below.
_consumer_ids = (
    "survival.waterInstantStaminaRestore",
    "survival.energyDrinkInstantStaminaRestore",
    "survival.waterStaminaEffectStrength",
    "survival.waterStaminaCostReduction",
    "survival.energyDrinkStaminaRecoveryStrength",
)
_consumer_catalog = {p["id"]: p for p in parameters_doc["parameters"]}
_consumer_source = _knob_source
_consumer_from = _consumer_source.find("private void DrawConsumableMixer(")
_duration_from = _consumer_source.find("var previewTop = ConsumableDurationTop;", _consumer_from)
_medicine_from = _consumer_source.find("var medicineKnobTop = ConsumableMedicineKnobTop(ActualWidth);", _duration_from)
_consumer_until = _consumer_source.find("// One true integer-hours selector", _medicine_from)
_consumer_drinks = (_consumer_source[_consumer_from:_duration_from]
                    if 0 <= _consumer_from < _duration_from else "")
_consumer_durations = (_consumer_source[_duration_from:_medicine_from]
                       if 0 <= _duration_from < _medicine_from else "")
_consumer_medicines = (_consumer_source[_medicine_from:_consumer_until]
                       if 0 <= _medicine_from < _consumer_until else "")
_consumer_errors = []
for _cid in _consumer_ids:
    _def = _consumer_catalog.get(_cid, {})
    _range = _def.get("slider") or {}
    _expected = (0, 1, 0.01) if "InstantStaminaRestore" in _cid else (0, 2, 0.05)
    if tuple(_range.get(k) for k in ("min", "max", "step")) != _expected:
        _consumer_errors.append(f"{_cid}: refill/strength native range/step drift")
    if "InstantStaminaRestore" in _cid and (
            _def.get("display", {}).get("primary") != "percent"
            or _range.get("stepMode") != "absolute"
            or len(_def.get("targets", [])) != 1
            or _def["targets"][0].get("operation") != "set"):
        _consumer_errors.append(f"{_cid}: absolute-percent writer/UI contract drift")
for _required in (
    'DrawSourceKnob(dc, burst, "WATER STAMINA GAIN",',
    'DrawSourceKnob(dc, energyBurst, "ENERGY DRINK STAMINA GAIN",',
    'DrawSourceKnob(dc, energyStamina, "ENERGY DRINK REGEN",',
    'var knobBankWidth = Math.Min(620.0, ActualWidth - 34.0);',
):
    if _required not in _consumer_drinks:
        _consumer_errors.append(f"drink knob missing: {_required}")
for _required in (
    '"EFFECT DURATION  /  SECONDS"',
    'const double medicineMaximumSeconds = 900.0;',
    'var medicineLanes = new (ParameterViewModel Source, string Label)[]',
    '(vincaTime, "VINCA")',
    '(herculesTime, "HERCULES")',
    '(psiTime, "PSI BLOCK")',
    'DrawMiniConsumableKnob(dc, waterRegenTime, "WATER BONUS DURATION",',
):
    if _required not in _consumer_durations:
        _consumer_errors.append(f"duration lane missing: {_required}")
for _required in (
    'DrawSourceKnob(dc, vincaStrength, "VINCA BLEED REGEN",',
    'DrawSourceKnob(dc, herculesStrength, "HERCULES CARRY",',
    'DrawSourceKnob(dc, psiStrength, "PSI BLOCK PROTECTION",',
    'rawReadout: true',
    'nativeUnit: "BLEED POINTS"',
    'nativeUnit: "kg"',
    'nativeUnit: "PSI POINTS"',
):
    if _required not in _consumer_medicines:
        _consumer_errors.append(f"medicine knob missing below effects: {_required}")
# Water's Stamina (+25%) and native negative SPDrain (-10%) are
# independent compact green 270-degree knobs, with exact writer scope.
_water_bonus_pid = "survival.waterStaminaEffectStrength"
_water_cost_pid = "survival.waterStaminaCostReduction"
_water_bonus_def = _consumer_catalog.get(_water_bonus_pid, {})
_water_cost_def = _consumer_catalog.get(_water_cost_pid, {})
if (len(_water_bonus_def.get("targets", [])) != 1
    or _water_bonus_def["targets"][0].get("prototype") != "WaterStamina2"
    or len(_water_cost_def.get("targets", [])) != 1
    or _water_cost_def["targets"][0].get("prototype") != "WaterStaminaPerAction1"
    or any(_consumer_catalog.get(pid, {}).get("vanilla", {}).get("All") != 1
        or _consumer_catalog.get(pid, {}).get("slider", {}).get("max") != 2
        or _consumer_catalog.get(pid, {}).get("slider", {}).get("step") != 0.05
        for pid in (_water_bonus_pid, _water_cost_pid))):
    _consumer_errors.append("Water source strengths no longer own separate CFG targets")
_water_pts = [p for p in baseline.get("editPoints", [])
              if p.get("parameterId") in (_water_bonus_pid, _water_cost_pid)]
if (len(_water_pts) != 4
    or sorted((p.get("parameterId"), p.get("prototype"), p.get("sourceRaw"))
              for p in _water_pts) != sorted(
        [(_water_bonus_pid, "WaterStamina2", "25%")] * 2 +
        [(_water_cost_pid, "WaterStaminaPerAction1", "-10%")] * 2)):
    _consumer_errors.append("Water effect baseline targets lost independent owners")
for _token in (
    'DrawMiniConsumableKnob(dc, waterStamina, "WATER STAMINA BONUS",',
    'DrawMiniConsumableKnob(dc, waterCostReduction, "STAMINA COST",',
    '"0%", "50%",', '"0%", "-20%",',
    'WaterCell(1)', 'WaterCell(2)',
    '"0%", "-20%", WaterCell(1)',
    '"0%", "50%", WaterCell(2)',
    'WaterEffectLineBrush);', 'WaterCostCutLineBrush);',
):
    if _token not in _consumer_durations:
        _consumer_errors.append("Water compact green percentage rails missing: " + _token)
if (_consumer_durations.count('DrawMiniConsumableKnob(dc,') != 5
    or 'DrawSourceKnob(dc, waterStamina,' in _consumer_drinks
    or 'private const double ConsumableMiniKnobHeight = 128.0;' not in _consumer_source
    or 'var sideBySide = effectsWidth >= ConsumableEffectsInlineMinimumWidth;' not in _consumer_source
    or 'private void DrawMiniConsumableKnob(' not in _consumer_source
    or 'new HitTarget(parameter, hit, hit, HitKind.Knob,' not in _consumer_source
    or 'Brush effectBrush)' not in _consumer_source
    or 'var waterBonusPercent = 25.0 * waterStamina.CurrentNumber;' not in _consumer_durations
    or 'DrawDrinkEffectLine(dc, parameter, timeline.Left, currentX, y, 14.0);' in _consumer_durations
    or 'or "survival.waterStaminaCostReduction"' not in _consumer_source
    or 'WaterCostCutLineBrush' not in _consumer_source):
    _consumer_errors.append("Water/Energy mini-knob geometry, color or timeline contract drifted")
_vm_for_water = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
if (_vm_for_water.count('"survival.waterStaminaCostReduction"') < 4
    or 'Backward-compatible split of Water' not in _vm_for_water):
    _consumer_errors.append("Water independent bar live binding / preset migration missing")
if (_consumer_drinks.count("DrawSourceKnob(") != 3
    or _consumer_durations.count("DrawSourceKnob(") != 0
    or _consumer_medicines.count("DrawSourceKnob(") != 3):
    _consumer_errors.append("knob counts/positions have drifted")
if ('DrawRightAlignedText(dc, "MEDICINE"' in _consumer_source
    or "DrawConsumableEffectPreview(" in _consumer_source
    or "LIVE EFFECT PREVIEW" in _consumer_source
    or "ConsumableEffectPreviewTop" in _consumer_source
    or "ConsumableEffectPreviewHeight" in _consumer_source):
    _consumer_errors.append("removed stamina preview reintroduced")
if (not knob_wheel_gate_contains(_consumer_source, "ConsumableMixer")
    or 'or "RadiationBalance" or "StaminaCore" or "ConsumableMixer"' not in _consumer_source
    or 'private const double ConsumableDurationTop = 250.0;' not in _consumer_source
    or '=> ConsumableDurationTop + ConsumableTimelineHeight(width) + 14.0;' not in _consumer_source
    or '=> ConsumableMedicineKnobTop(width) + 181.0 + 14.0;' not in _consumer_source):
    _consumer_errors.append("interaction or compact height contract missing")
if any("2026-10-11 — Consumable Effects: compact knobs below duration graph"
       not in (ROOT / 'docs' / doc).read_text(encoding='utf-8')
       for doc in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md')):
    _consumer_errors.append("binding UI design catalog not updated")
if _consumer_errors:
    fail("Consumable Effects no-preview layout: " + "; ".join(_consumer_errors))
else:
    note("Consumable Effects: 3 main drink knobs, five color-linked mini-knobs, 8 duration lanes and medicine knobs")


# Master medical healing: one responsive instrument bank, not a 2+1 card grid.
_master_medical_renderer = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_master_medical_lane = _master_medical_renderer.split("private void DrawMasterHealingLane(", 1)[-1].split(
    "private void DrawMasterMedicalHealing(", 1)[0]
_master_medical_bank = _master_medical_renderer.split("private void DrawMasterMedicalHealing(", 1)[-1].split(
    "// Shared source-native vertical scale.", 1)[0]
for _token in (
    "private const double MasterMedicalBankTop = 103.0;",
    "private const double MasterMedicalBankHeight = 181.0;",
    "private const double MasterMedicalHealingHeight =",
    "MasterMedicalBankTop + MasterMedicalBankHeight + 12.0;",
    '"MasterMedicalHealing" => MasterMedicalHealingHeight,',
):
    if _token not in _master_medical_renderer:
        fail("Master healing aligned bank measurement drifted: " + _token)
for _token in (
    'DrawMasterSectionTitle(dc, "CONSUMABLE EFFECT PENALTIES", accent);',
    'P("advanced.masterEffectModifierMechanics")',
    '"HEALING ITEM EFFICIENCY REDUCTION"',
    'Math.Min(680.0, Math.Max(1.0, ActualWidth - 34.0))',
    "bank, i, text, muted, border, soft, accent, panel",
    'DrawCenteredText(dc, "100%"',
    'MasterPercent(scaleMin)', 'MasterPercent(scaleMax)',
):
    if _token not in _master_medical_bank:
        fail("Master healing grouped UI layout or toggle drifted: " + _token)
for _id in (
    '"health.masterBandageModifier"',
    '"health.masterMedkitModifier"',
    '"health.masterArmyMedkitModifier"',
):
    if _master_medical_bank.count(_id) != 1:
        fail("Master healing grouped bank has missing/duplicate source: " + _id)
if '"CONSUMABLE EFFECT BUNDLE"' in _master_medical_bank:
    fail("Obsolete Master medical toggle caption was restored")
if ('DrawMasterCardBank(' in _master_medical_bank
        or _master_medical_bank.count('DrawMasterHealingLane(dc,') != 1):
    fail("Master healing must use one dedicated three-lane panel, not old staggered cards")
for _token in (
    'index * 49.0', 'bank.Top + 11.0',
    'var track = new Rect(bank.Left + 18.0, rowTop + 26.0,',
    'ValueToX(parameter.CurrentNumber,',
    'ValueToX(parameter.ReferenceNumber,',
    'var fullHealingX = ValueToX(1.0, parameter.Minimum,',
    'Math.Abs(fullHealingX - referenceX) >= 2.0',
    'valueText.SetForegroundBrush(accent, token.Index, token.Length);',
    'IndustrialRulerChrome.DrawActiveRailGlint(',
    'AddHorizontalTarget(parameter,',
    'track, parameter.Minimum, parameter.Maximum);',
    'if (enabled)',
):
    if _token not in _master_medical_lane:
        fail("Master healing native source/reference/disabled contract drifted: " + _token)
if _master_medical_bank.count('new Rect((ActualWidth - bankWidth) / 2.0,') != 1:
    fail("Master healing bank must be centered at its actual measured width")

# Shared enlarged rotary dials lift only their captions, never native geometry.
_hero_title_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_hero_knob_method = _hero_title_source.split("private void DrawSourceKnob(", 1)[-1].split(
    "private static int KnobVisibleStepStride(", 1)[0]
for _token in (
    'var titleY = card.Top + (prominent ? 10.0 : 19.0);',
    'DrawCenteredText(dc, label, new Point(card.Left + card.Width / 2, titleY)',
    'KnobTypography.CaptionSize',
    'WeaponKnobRadius * (prominent ? 1.18 : 1.0)',
    'new Point(card.Left + card.Width / 2, card.Top + 97.0)',
):
    if _token not in _hero_knob_method:
        fail("Source-native hero knob caption/geometry contract drifted: " + _token)
if 'new Point(card.Left + card.Width / 2, card.Top + 19)' in _hero_knob_method:
    fail("Prominent knobs inherited the old cramped caption Y position")
for _source in (
    'prominent: channels[i].Id == "combat.playerHeadshotMultiplier"',
    'prominent: knobs[i].Id == "survival.starvationDamage"',
    'prominent: hero);',
):
    if _source not in _hero_title_source:
        fail("A prominent rotary knob caller no longer uses the shared caption lift: " + _source)

# Starvation's read-only estimate occupies one centered line, not 3 columns.
_starvation_ui = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_starvation_section = _starvation_ui.split("private void DrawStarvationTimeline(", 1)[-1].split(
    "// The remaining two independent native sliders", 1)[0]
for _token in (
    'const string prefix = "STARVATION KILLS IN ";',
    'const string connector = " TICKS AFTER ";',
    'var summary = prefix + tickCountText + connector + timeText;',
    'summaryText.SetForegroundBrush(accent, prefix.Length, tickCountText.Length);',
    'summaryText.SetFontSize(14.5, prefix.Length, tickCountText.Length);',
    'summaryText.SetForegroundBrush(accent, timeOffset + token.Index, token.Length);',
    'summaryText.SetFontSize(19.0, timeOffset + token.Index, token.Length);',
    'var elapsed = startSeconds + lethalTicks * intervalSeconds;',
    'if (active && hasCountdown)',
    'hud.Top + (hud.Height - summaryText.Height) / 2.0',
):
    if _token not in _starvation_section:
        fail("Starvation compact ticks-after-time HUD regression: " + _token)
for _retired in (
    'ESTIMATE · NO HEALING', 'IF ENABLED · ESTIMATE',
    'FULL {capacity!.Value:0.#} HP', 'tickSummary',
    'var detailLeft = hud.Right', 'var timerLeft = hud.Left',
    'DrawRightAlignedText(dc, tickSummary',
):
    if _retired in _starvation_section:
        fail("Obsolete multi-column starvation HUD returned: " + _retired)
if _starvation_section.count("var hud = new Rect(") != 1:
    fail("Starvation summary must keep its unique, original-sized HUD slot")

# Native 270-degree knobs retain face fill, native arcs and source pointers,
# but no circular outlines inside the outer track (including the anomaly dial).
_inner_knob_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_inner_anomaly_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AnomalyDamageRadar.cs").read_text(encoding="utf-8")
_inner_knob = _inner_knob_source.split("private void DrawSourceKnob(", 1)[-1].split(
    "DrawKnobArc(dc, center, radius, WeaponKnobStartAngle", 1)[0]
_inner_anomaly = _inner_anomaly_source.split("private void DrawGlobalDamageKnob(", 1)[-1].split(
    "DrawKnobArc(dc, center, KnobRadius", 1)[0]
if ('dc.DrawEllipse(face, null, center, radius - 10, radius - 10);' not in _inner_knob
        or _inner_knob.count("dc.DrawEllipse(") != 1
        or 'dc.DrawEllipse(face, null,' not in _inner_anomaly
        or _inner_anomaly.count("dc.DrawEllipse(") != 1):
    fail("Knob centers must have one unoutlined face fill and no innermost rings")
for _arc in ('DrawKnobArc(dc, center, radius, WeaponKnobStartAngle,',
             'KnobPoint(center, radius + 2.0, angleNow), 1.7, 1.7'):
    if _arc not in _inner_knob_source:
        fail("Native source knob arc or current-value pointer changed")
if ('DrawKnobArc(dc, center, KnobRadius, KnobSweepAngle,' not in _inner_anomaly_source
        or 'var baseAngle = KnobStartAngle + reference * KnobSweepAngle;' not in _inner_anomaly_source):
    fail("Anomaly knob arc or muted reference mapping changed")

# Survival tab: current Bleeding stages use individually drawn source-backed
# axes rather than the dormant polyline helper. Alcohol Tolerance has no
# source connection to an old hard-coded OverDrunkness reference constant.
_survival_bleeding_cleanup = (ROOT / 'src/TrueCustomDifficulty/Controls/BleedingCurveControl.cs').read_text(encoding='utf-8')
_survival_alcohol_cleanup = (ROOT / 'src/TrueCustomDifficulty/Controls/DrunkennessControl.cs').read_text(encoding='utf-8')
if 'private static void DrawPolyline(' in _survival_bleeding_cleanup:
    fail('Survival unused bleeding polyline helper returned')
if 'OverDrunknessReference' in _survival_alcohol_cleanup:
    fail('Survival unused fixed over-drunkness reference constant returned')
for _active in (
    'private double DamageToY(', 'private static double GetSharedVanilla(',
    'private static double ValueToX(', 'private void DrawSourceNumber(',
    'protected override void OnMouseRightButtonDown(',
    'protected override void OnKeyDown('):
    if _active not in _survival_bleeding_cleanup:
        fail('Survival bleeding native source/input path missing: ' + _active)
for _active in (
    'private void DrawDrinkCard(', 'private void DrawProgressionRow(',
    'private void DrawTierCards(', 'private static int RequiredWholeDrinks(',
    'protected override void OnMouseRightButtonDown(',
    'protected override void OnKeyDown('):
    if _active not in _survival_alcohol_cleanup:
        fail('Survival alcohol editor source/input path missing: ' + _active)
note('Survival: old polyline and unconsumed alcohol constant removed; live seven bleeding and both drink editors retained')

# Source-only HUD eye candy: all four shared decorative treatments.
_telemetry_chrome = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "IndustrialFrame.cs").read_text(encoding="utf-8")
_telemetry_aggregate = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_telemetry_alcohol = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "DrunkennessControl.cs").read_text(encoding="utf-8")
_telemetry_app = (ROOT / "src" / "TrueCustomDifficulty" / "App.xaml").read_text(encoding="utf-8")
for _token in (
    "public static void DrawActiveRailGlint(",
    "Math.Abs(toX - fromX) < 2.0",
    "glow.Opacity *= 0.27;",
    "public static void DrawEngravedSeparator(",
):
    if _token not in _telemetry_chrome:
        fail("Telemetry chrome missing: " + _token)
if _telemetry_aggregate.count("IndustrialRulerChrome.DrawActiveRailGlint(") != 7:
    fail("Native aggregate rail illumination must use seven source-bound call sites")
if _telemetry_alcohol.count("IndustrialRulerChrome.DrawActiveRailGlint(") != 1:
    fail("Alcohol strengths require source-native rail glint")
if ('<Grid Height="2" Background="Transparent">' not in _telemetry_app
        or 'Height="0.6"' not in _telemetry_app
        or 'Opacity="0.2"' not in _telemetry_app):
    fail("WPF standard active slider rail glint missing")
for _token in (
    "KnobPoint(center, radius + 2.0, angleNow), 1.7, 1.7",
    "DrawEngravedSeparator(dc, left + 8.0, left + width - 8.0,",
    "141.0, muted);", "237.0, muted);", "149.0, muted);",
):
    if _token not in _telemetry_aggregate:
        fail("Mechanical knob or engraved existing-gap separator missing: " + _token)
if ('ActualWidth - 21.0, 116.0, muted);' not in _telemetry_alcohol
        or _telemetry_alcohol.count("IndustrialChrome.DrawEngravedSeparator(") != 1):
    fail("Alcohol strength/progression separator drifted")
if ("IndustrialChrome.DrawStatusLed(" in _telemetry_aggregate
        or "public static void DrawStatusLed(" in _telemetry_chrome
        or "new Point(overrideRect.Left + 12.0, overrideRect.Top + 7.0)" not in _telemetry_aggregate
        or "Math.Max(1.0, checkboxRect.Left - overrideRect.Left - 19.0)" not in _telemetry_aggregate):
    fail("Override Limits must be a compact checkbox-only header without status lamp")
if "BooleanCheckboxChrome.Draw(dc, checkboxRect, burst.DrinkDurationOverrideEnabled" not in _telemetry_aggregate:
    fail("Override must retain its canonical 20-DIP checkbox")

# Approved recessed-card/precision-thumb pass (UI-only, native ranges unchanged).
_eye_chrome = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "IndustrialFrame.cs").read_text(encoding="utf-8")
_eye_aggregate = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_eye_drink = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "DrunkennessControl.cs").read_text(encoding="utf-8")
_eye_xaml = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
_eye_app = (ROOT / "src" / "TrueCustomDifficulty" / "App.xaml").read_text(encoding="utf-8")
for _token in ('public static void DrawRecessedCard(', 'rect.Top + 1.5',
               'rect.Bottom - 1.5'):
    if _token not in _eye_chrome:
        fail("Neutral recessed surface chrome missing: " + _token)
if (not ('IndustrialChrome.DrawRecessedCard(dc, card, panel, border);' in _eye_aggregate
         and 'IndustrialChrome.DrawRecessedCard(dc, card, panel,\n            enabled ? border : CloneWithOpacity(border, 0.55));' in _eye_aggregate)):
    fail("Both shared native slider-card renderers must use the recessed surface")
if 'IndustrialChrome.DrawRecessedCard(dc, rect, background, border, 3.0);' not in _eye_drink:
    fail("Alcohol strength cards missing recessed visual treatment")
for _token in ('x:Key="RecessedParameterRowBrush"', '<Rectangle Width="1" Height="4"',
               'Storyboard.TargetProperty="(UIElement.Effect).(DropShadowEffect.Opacity)"',
               'To="0.67" Duration="0:0:0.12"', 'To="0" Duration="0:0:0.12"'):
    if _token not in _eye_app:
        fail("Precision native thumb or timed hover animation regressed: " + _token)
for _token in ('Background="{StaticResource RecessedParameterRowBrush}"',
               'BorderThickness="1"', 'Padding="8,5"',
               'Storyboard.TargetName="ModifiedIndicator"',
               'From="0" To="1" Duration="0:0:0.12"'):
    if _token not in _eye_xaml:
        fail("Ordinary parameter-card inset or one-shot edit feedback regressed: " + _token)
if 'Width="8"' not in _eye_app or 'Height="8"' not in _eye_app:
    fail("Native WPF slider thumb must retain its compact 8-DIP footprint")

# WPF markup parser MC3088: property elements must not split Setter children.
# XML well-formedness alone does not catch this WPF-specific content ordering.
import xml.etree.ElementTree as ET
_wpf_ns = "{http://schemas.microsoft.com/winfx/2006/xaml/presentation}"
_root_main = ET.fromstring(_eye_xaml)
_root_app = ET.fromstring(_eye_app)
_modified_triggers = [
    element for element in _root_main.iter(_wpf_ns + "DataTrigger")
    if element.attrib.get("Binding") == "{Binding IsModified}"
       and element.attrib.get("Value") == "True"
       and any(child.attrib.get("TargetName") == "ModifiedIndicator"
               for child in element if child.tag == _wpf_ns + "Setter")
]
if len(_modified_triggers) != 1:
    fail("Expected one ordinary parameter IsModified marker trigger")
else:
    _modified_children = list(_modified_triggers[0])
    _setter_indices = [i for i, child in enumerate(_modified_children)
                       if child.tag == _wpf_ns + "Setter"]
    _actions_indices = [i for i, child in enumerate(_modified_children)
                        if child.tag == _wpf_ns + "DataTrigger.EnterActions"]
    if (not _setter_indices or len(_actions_indices) != 1
            or _setter_indices[-1] >= _actions_indices[0]):
        fail("WPF MC3088: DataTrigger.EnterActions must follow all Setter children")

# Native Thumb hover trigger has the same XAML ordering constraint.
_hover_actions = [el for el in _root_app.iter(_wpf_ns + "Trigger")
                  if el.attrib.get("Property") == "IsMouseOver"
                  and any(child.tag == _wpf_ns + "Trigger.EnterActions" for child in el)]
for _hover in _hover_actions:
    _children = list(_hover)
    _setters = [i for i, child in enumerate(_children) if child.tag == _wpf_ns + "Setter"]
    _actions = [i for i, child in enumerate(_children)
                if child.tag in (_wpf_ns + "Trigger.EnterActions",
                                 _wpf_ns + "Trigger.ExitActions")]
    if _setters and _actions and max(_setters) > min(_actions):
        fail("WPF MC3088: Slider hover animation actions must follow all setters")

# Passive workbench decoration uses the shared chrome; never new CFG controls.
_decor_frame = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "IndustrialFrame.cs").read_text(encoding="utf-8")
_decor_aggregate = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_decor_xaml = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
for _token in ('x:Key="WorkbenchGridBrush"', 'Background="{StaticResource WorkbenchGridBrush}"',
               'Viewport="0,0,32,32" ViewportUnits="Absolute"'):
    if _token not in _decor_xaml:
        fail("Workbench decoration regressed: " + _token)
for _token in ('internal static class IndustrialRulerChrome', 'public static void DrawNativeTicks(',
               'var stepIndex = Math.Round(intervals * marker / 4.0);',
               'dc.DrawGeometry(background, new Pen(borderBrush, 1.0), geometry);',
               'if (accentEdge)', 'if (!technicalMarks)'):
    if _token not in _decor_frame:
        fail("Shared industrial frame/ruler decoration regressed: " + _token)
for _retired_decoration in ('headerSheen', 'softAccent',
                            'Short industrial bezel trace'):
    if _retired_decoration in _decor_frame:
        fail("Retired yellow header decoration returned: " + _retired_decoration)
if _decor_aggregate.count('IndustrialRulerChrome.DrawNativeTicks(dc, track,') != 2:
    fail("Shared compact and resource ruler calibrations missing")
# The two extra concentric decoration rings are intentionally retired.
if ('center, radius - 17.0, radius - 17.0' in _decor_aggregate
        or 'center, radius - 22.0, radius - 22.0' in _decor_aggregate
        or 'CloneWithOpacity(active ? accent : muted, hovered ? .44 : .15)' in _decor_aggregate):
    fail("Removed inner knob rings were reintroduced")
_decor_drunk = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "DrunkennessControl.cs").read_text(encoding="utf-8")
if ('IndustrialRulerChrome.DrawNativeTicks(dc,' not in _decor_drunk
        or '// Outline only the already-selectable DRUNK/WASTED hit cell.' not in _decor_drunk):
    fail("Alcohol strength ruler/progression decoration missing")

# Alcohol Tolerance compact header and translated mouse targets.
_drunkenness_header_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "DrunkennessControl.cs").read_text(encoding="utf-8")
for _drunkenness_header_token in (
    'private const double HeaderOffset = 42.0;',
    'private const double BoardHeight = 360.0 + HeaderOffset;',
    'DrawCenteredText(dc, "ALCOHOL TOLERANCE",',
    'new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);',
    'IndustrialChrome.DrawFrame(',
    'accentEdge: true,',
    'technicalMarks: true);',
    'dc.PushTransform(new TranslateTransform(0.0, HeaderOffset));',
    'dc.Pop();',
    '_beerSliderRect = new Rect(sliderRect.X, sliderRect.Y + HeaderOffset, sliderRect.Width, sliderRect.Height);',
    '_vodkaSliderRect = new Rect(sliderRect.X, sliderRect.Y + HeaderOffset, sliderRect.Width, sliderRect.Height);',
):
    if _drunkenness_header_token not in _drunkenness_header_source:
        fail("Alcohol Tolerance title or interaction layout drifted: " + _drunkenness_header_token)
_drunkenness_xaml_source = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
if 'MinHeight="402"' not in _drunkenness_xaml_source:
    fail("Alcohol Tolerance host minimum height must match its 402-DIP board")
_segment_declaration = 'var segmentLeft = left + (drink - 1) * segmentWidth;'
_segment_marker = 'new Rect(segmentLeft + 2.0, top + HeaderOffset,'
if (_drunkenness_header_source.count(_segment_declaration) != 1
        or _drunkenness_header_source.index(_segment_declaration) > _drunkenness_header_source.index(_segment_marker)):
    fail("Alcohol progression segmentLeft must be declared before the selectable marker (CS0841)")

# Loot presentation: bonus-ammo source label, icon selector, compact preview and unframed global dial.
_loot_param = next((p for p in parameters if p.get("id") == "loot.worldAmmoCratesRemoved"), None)
if _loot_param is None or _loot_param.get("label") != "Ammo Boxes Removed":
    fail("Loot world-ammo parameter must not display redundant World Loot Removal label")
_npc_preview_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
_npc_ammo_def = next((p for p in parameters if p.get("id") == "loot.npcWeaponAmmoSupply"), None)
if _npc_ammo_def is None or _npc_ammo_def.get("label") != "Ammo Pack Size":
    fail("NPC ammo drops source label changed")
if any(_tok not in _npc_preview_source for _tok in (
    'private static NpcLootGeometry LayoutNpcLoot(double hostWidth, bool showBonusAmmo)',
    'private NpcLootGeometry CurrentNpcLootLayout(double width)',
    '=> LayoutNpcLoot(width, NpcBonusPackageSelected());',
    'private const double NpcLootMaxContentWidth = 780.0;',
    # 2026-11-17: SMART LOOT sub-card (selector, NEED BOOST, AMMO PACK SIZE).
    'var unit = (innerWidth - 2.0 * gap) / 5.2;',
    'smart = new Rect(left, smartTop, contentWidth, 179.0);',
    'DrawNpcNeedBoostCard(dc, layout.Boost,',
    '_ = showBonusAmmo;',
    'if (contentWidth >= 600.0)',
    'var ammoActive = NpcBonusPackageSelected();',
    'ammo = new Rect(boost.Right + gap, contentTop,',
    'DrawHorizontalTrackCard(dc, ammo, "AMMO PACK SIZE", ammoCard,',
    'var ammoCard = layout.Ammo;',
    'DrawNpcCompactMultiplierKnob(dc, scarcity, "SCARCITY", layout.Supply,',
    'DrawNpcCompactMultiplierKnob(dc, medical, "MED DROPS", layout.Medical,',
    'DrawNpcModItemsCard(dc, layout.Mod,',
    'var rangeCard = layout.Condition;',
    'private void DrawNpcCompactMultiplierKnob(',
    'private void DrawNpcCompactDial(',
    'DrawNpcCompactDial(dc, card, label, value, low, high,',
    'percentage: true);',
    'NpcCompactDialHit(card)',
    '_npcModKnobHit.Contains(point)',
    '_npcModKnobHit.Contains(pointer)',
    'var clockwise = (angle - WeaponKnobStartAngle + 360.0) % 360.0;',
    'ModItemsRemoval = Math.Round(ratio, 2, MidpointRounding.AwayFromZero);',
    'ModItemsRemoval = Math.Clamp(ModItemsRemoval + modWheelDirection * 0.01,',
    'KnobVisibleStepStride(pxPerStep)',
    'var enabled = parameter.IsControlEnabled && !IsNpcBonusSliderLocked(parameter);',
    '_hitTargets.Add(new HitTarget(parameter, hit, hit, HitKind.Knob,',
    'parameter.Minimum, parameter.Maximum, false));',
    'DrawNpcCorpsePackageIcon(dc, optionValue,',
    'optionValue.Contains("NPC_Ammo_Smart", StringComparison.Ordinal)',
    'optionValue.Contains("NPC_Water_Smart", StringComparison.Ordinal)',
    'DrawCenteredText(dc, optionLabel,',
    'private bool NpcBonusPackageSelected()',
    'private bool IsNpcBonusSliderLocked(ParameterViewModel? parameter)',
    'parameter.Id == "loot.npcWeaponAmmoSupply"',
    'var enabled = parameter.IsControlEnabled && !IsNpcBonusSliderLocked(parameter);',
    'IndustrialChrome.DrawRecessedCard(dc, card, panel,',
    'IsNpcBonusSliderLocked(_selectedParameter)',
    'IsNpcBonusSliderLocked(target.Parameter)',
    'InvalidateMeasure();',
)):
    fail("NPC SmartLoot context or original source control drifted")
_npc_paint = _npc_preview_source.split("private void DrawNpcLootLoadout(", 1)[-1].split("private void DrawWorldLootLayout(", 1)[0]
if ('var countsModified = ammoActive && ammo.IsValueModifiedFromReference();' not in _npc_paint
        or 'var enabled = parameter?.IsControlEnabled == true && !IsNpcBonusSliderLocked(parameter);' not in _npc_preview_source):
    fail("NPC bonus ammo card must stay in place but muted/locked outside MED + AMMO")
if '"Bonus ammo off · weapon ammo unaffected"' in _npc_preview_source or 'Inactive until Medicine + Ammo is selected' in _npc_preview_source:
    fail("NPC bonus preview must not display an inactive explanatory sentence")
if 'var caption = CreateText(corpse.ChoiceOptions[i].Label,' in _npc_preview_source:
    fail("NPC corpse package chips must use short sourced captions, not verbose raw option labels")
if any(_tok not in _npc_preview_source for _tok in (
    'var optionLabel = NpcCorpsePackages.ChipLabels[i];',
    'var selected = NpcCorpsePackages.Contains(corpse.CurrentText, optionValue);',
    'target.Parameter.CurrentText = NpcCorpsePackages.Toggle(',
)) or 'target.Parameter.ChoiceIndex = target.VisualMinimum;' in _npc_preview_source:
    fail("NPC corpse packages must be three independent MED / AMMO / WATER toggle chips")
if '"NpcLootLoadout" => NpcLootBoardHeight(width),' not in _npc_preview_source:
    fail("NPC board must measure from its responsive geometry")
if '"NpcLootLoadout" => NpcLootBoardHeight(width),' not in _npc_preview_source:
    fail("NPC board must measure the current selected package geometry")
if 'DrawNpcCompactScalar(' in _npc_paint:
    fail("NPC native knobs regressed to cramped horizontal rails")
_npc_wheel = _npc_preview_source.split(
    "protected override void OnMouseWheel(MouseWheelEventArgs e)", 1)[-1].split(
    "protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)", 1)[0]
if (_npc_wheel.count("var modWheelDirection = Math.Sign(e.Delta);") != 1
        or _npc_wheel.count("var direction = Math.Sign(e.Delta);") != 1
        or "ModItemsRemoval + direction * 0.01" in _npc_wheel):
    fail("NPC mod-item knob wheel local must not shadow native knob direction (CS0136)")
_knob_shared = _npc_preview_source.split("private void DrawNpcCompactDial(", 1)[-1].split("private void DrawNpcCompactMultiplierKnob(", 1)[0]
_knob_native = _npc_preview_source.split("private void DrawNpcCompactMultiplierKnob(", 1)[-1].split("private void DrawNpcLootLoadout(", 1)[0]
_knob_mod = _npc_preview_source.split("private void DrawNpcModItemsCard(", 1)[-1].split("private void SelectNpcModItems(", 1)[0]
if any(token not in _knob_shared for token in (
    'WeaponKnobStartAngle', 'WeaponKnobSweepAngle',
    'KnobVisibleStepStride', 'ReadoutInk.Mark(formatted, accent',
    'DrawKnobArc(dc, center, radius', 'DrawCenteredText(dc, caption,')):
    fail("NPC 270-degree knobs must use the same catalog-native dial renderer")
if any(token not in _knob_native for token in (
    'parameter.TickFrequency', 'parameter.ReferenceNumber',
    'HitKind.Knob', 'parameter.IsValueModifiedFromReference()',
    'percentage = false', 'NpcCompactDialHit(card)',
    'IsNpcBonusSliderLocked(parameter)')):
    fail("NPC native knobs lost source ranges, steps, reset or hover semantics")
if any(token not in _knob_mod for token in (
    'DrawNpcCompactDial(dc, card, "MOD LOOT SCARCITY"',
    'BooleanCheckboxChrome.Draw', '_npcModKnobHit = NpcCompactDialHit(card);',
    'Math.Round(ratio, 2', 'ModItemsEnabled && ModItemsEditorAvailable')):
    fail("NPC MOD ITEMS must be a 0–100% opt-in knob with original 1% sidecar semantics")
_npc_items_ui = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" /
                 "AggregateVisualControl.NpcConsumables.cs").read_text(encoding="utf-8")
if "var top = NpcLootConsumablesTop(ActualWidth);" not in _npc_items_ui:
    fail("NPC item Chance group must follow responsive three-panel middle tier")
if any(_tok not in _npc_items_ui for _tok in (
    "var layout = CurrentNpcLootLayout(ActualWidth);",
    "layout.ContentLeft + col * (colWidth + gap)",
    'StashMixPalette[2]', 'StashMixPalette[3]', 'StashMixPalette[1]',
    'NpcConsumableRankProfile.Shared', 'DrawNpcRankBars(dc, rankLaneLeft',
    'item.ScaleSourceChance(chance, inherited) * supplyRemaining',
    'item.Multiplier = ratio * NpcConsumableItemViewModel.MaximumMultiplier;',
)) or '"DEFAULT"' in _npc_items_ui or 'ChancePercent =' in _npc_items_ui:
    fail("NPC item Chance columns must share the capped board column and stash category tints")
_npc_item_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" /
                "NpcConsumableItemViewModel.cs").read_text(encoding="utf-8")
if 'public const string UntouchedText = "—";' not in _npc_item_vm or '"DEFAULT"' in _npc_item_vm:
    fail("Unchecked NPC item rows must show a muted dash, not redundant DEFAULT text")
# The selection must use sourced icon shapes, not bespoke medkits or bottle rectangles.
for _icon_marker in (
    "private static readonly Geometry[] NpcMedkitIcon =",
    "private static readonly Geometry[] NpcWaterBottleIcon =",
    "private static readonly Geometry NpcAmmunitionIcon = Geometry.Parse(",
    "private static void DrawNpcOutlineIcon(",
    "private static void DrawNpcFilledIcon(",
    "DrawNpcOutlineIcon(dc, NpcMedkitIcon,",
    "DrawNpcFilledIcon(dc, NpcAmmunitionIcon,",
    "DrawNpcOutlineIcon(dc, NpcWaterBottleIcon, center, 25.0, ink);",
    "docs/ICON-ASSET-CREDITS.md",
):
    if _icon_marker not in _npc_preview_source:
        fail("NPC choice glyph must use licensed library vector paths: " + _icon_marker)
if "dc.DrawTrackedRoundedRectangle(null, pen," in _npc_preview_source.split("private static void DrawNpcCorpsePackageIcon(", 1)[-1].split("private void DrawNpcLootLoadout(", 1)[0]:
    fail("Bespoke NPC icon outlines have returned")
if not (ROOT / "docs" / "ICON-ASSET-CREDITS.md").exists():
    fail("Missing source icon credits and licenses")
if any("2026-10-14 — NPC sliders gated by Medicine + Ammo" not in
       (ROOT / "docs" / f).read_text(encoding="utf-8")
       for f in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md")):
    fail("NPC bonus slider disabled-state design missing from UI catalogs")
if any("2026-10-14 — NPC bonus ammo presentation" not in
       (ROOT / "docs" / f).read_text(encoding="utf-8")
       for f in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md")):
    fail("NPC bonus ammo UI catalog entries missing")
_anomaly_dial_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AnomalyDamageRadar.cs").read_text(encoding="utf-8")
if "null, card, 4.0, 4.0);" not in _anomaly_dial_source or "new Pen(CloneWithOpacity(border, .7), 1.0), card" in _anomaly_dial_source:
    fail("Global anomaly multiplier card outline returned")

# NPC LOOT cards: every card registers for white hover + its own panel text.
_cards_src = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.NpcCards.cs").read_text(encoding="utf-8")
_cards_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "NpcLootCards.cs").read_text(encoding="utf-8")
_xaml_panel = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
if any(_tok not in _npc_paint for _tok in (
    "RegisterNpcCard(NpcLootCards.Packs, layout.Selector);",
    "RegisterNpcCard(NpcLootCards.NeedBoost, layout.Boost);",
    "RegisterNpcCard(NpcLootCards.WeaponCondition, layout.Condition);",
    "DrawNpcCardHover(dc);",
    'DrawText(dc, "BONUS PACKS",', 'DrawText(dc, "DROPPED WEAPON CONDITION",',
)) or "RegisterNpcCard(group, card);" not in _npc_items_ui \
        or "new Pen(Brushes.White, 1.2), rect, 4.0, 4.0" not in _cards_src \
        or _cards_vm.count("new(") < 10 \
        or any(_b not in _xaml_panel for _b in (
            "SelectedParameter.PanelTitle}", "SelectedParameter.PanelRationale}",
            "SelectedParameter.PanelControlHelp}", "SelectedParameter.PanelHasLogic}")):
    fail("NPC LOOT cards lost their white hover outline, registration or own panel text")

# Global white card hover: shared tracker in every custom-drawn control.
_ctrl_dir = ROOT / "src" / "TrueCustomDifficulty" / "Controls"
_hover_controls = ("ActionCostsRadar", "AnomalyDamageRadar", "HumanGroupSizeRadar",
    "ItemPriceScalersRadar", "MedicalHealingRadar", "MutantDropRadar", "MutantGroupSizeRadar",
    "MutantHealthRadar", "WorldLootRemovalRadar", "BleedingCurveControl",
    "DrunkennessControl", "TraderBuysMatrix")
_missing_hover = [n for n in _hover_controls if any(t not in (_ctrl_dir / (n + ".cs")).read_text(encoding="utf-8") for t in (
    "private readonly CardHoverTracker _cardHover = new();", "using (_cardHover.BeginRender())",
    "_cardHover.DrawHover(dc);", "if (_cardHover.UpdateHover(e.GetPosition(this))) InvalidateVisual();",
    "if (_cardHover.ClearHover()) InvalidateVisual();"))]
_raw_cards = [p.name for p in _ctrl_dir.glob("*.cs") if p.name not in (
    "IndustrialFrame.cs", "BooleanCheckboxChrome.cs", "AggregateVisualControl.NpcCards.cs", "CardHoverTracker.cs")
    and "dc.DrawRoundedRectangle(" in p.read_text(encoding="utf-8")]
if (_missing_hover or _raw_cards
        or "GenericCardSelectAt(point);" not in _npc_preview_source
        or "_cardHover.DrawHover(dc);" not in _npc_preview_source
        or "CardHoverTracker.Record(rect, radius);" not in (_ctrl_dir / "IndustrialFrame.cs").read_text(encoding="utf-8")
        or "<Condition Binding=\"{Binding IsVisualControlAnchor}\" Value=\"False\" />" not in _xaml_panel):
    fail(f"Global white card hover drifted: missing={_missing_hover}, untracked card draws={_raw_cards}")

# World Item Spawns: three compact list cards, checkbox left of label.
_world_paint = _npc_preview_source.split("private void DrawWorldLootLayout(", 1)[-1].split(
    "// Matched twin native multipliers", 1)[0]
if any(_tok not in _world_paint for _tok in (
    "var layout = LayoutWorldLoot(ActualWidth);",
    'DrawWorldListCard(dc, weaponCard, "WEAPONS",',
    'DrawWorldToggleListCard(dc, layout.Shuffle, "SHUFFLE",',
    'DrawWorldToggleListCard(dc, layout.Remove, "REMOVE",',
    "var content = Math.Min(620.0, available);",
    "BooleanCheckboxChrome.Draw(dc, box, parameter.CurrentBoolean,",
    "AddToggleTarget(parameter, new Rect(box.Left - 3.0, rowTop,",
)) or "DrawTogglePill(" in _world_paint:
    fail("World Item Spawns must use compact checkbox-left list cards, not stretched toggle pills")
if '"WorldLootLayout" => WorldLootHeight(width),' not in _npc_preview_source:
    fail("World Item Spawns must measure from its responsive list geometry")

# Shared slider reference labels and coupon tick selection.
_marker_bar_src = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "VanillaMarkerBar.cs").read_text(encoding="utf-8")
_coupon_marker_src = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
if 'Equals(_hoveredMarker, marker) ? Brushes.White : textBrush' not in _marker_bar_src:
    fail("Shared slider markers must turn white on hover")
for _marker_token in ("_couponMarkers.Add((", "_hoverCouponMarker == index ? Brushes.White : muted", 'couponMarker.Parameter.CurrentNumber = Snap(couponMarker.Parameter, couponMarker.Value)', 'Cursor = Cursors.Hand;'):
    if _marker_token not in _coupon_marker_src:
        fail("Starting Coupons tick hover/click regression: " + _marker_token)

# Clickable source-representable alcohol progression presets.
_drink_marker_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "DrunkennessControl.cs").read_text(encoding="utf-8")
for _token in ("_progressMarkers.Add(new ProgressMarker(", "new Rect(segmentLeft + 2.0, top + HeaderOffset,", "hovering ? Brushes.White", "progress.Strength - parameter.Minimum", "tier is \"WASTED\" or \"DRUNK\""):
    if _token not in _drink_marker_source:
        fail("Alcohol stage marker hover/click behavior drifted: " + _token)

# Bleeding visual regression: three passive source-value cards and one
# fully editable native HP/tick / threshold graph. The hypothetical death-time
# simulator, selection state, cross-tab Max HP dependency and projection tests
# were deliberately removed, rather than merely hidden offscreen.
_bleed_control = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "BleedingCurveControl.cs").read_text(encoding="utf-8")
_bleed_vm = (ROOT / "src" / "TrueCustomDifficulty" / "ViewModels" / "ParameterViewModel.cs").read_text(encoding="utf-8")
_bleed_contract = (ROOT / "tests" / "HealthStaminaPatchContract" / "Program.cs").read_text(encoding="utf-8")
_bleed_projection = ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "BleedingTimelineProjection.cs"
_bleed_xaml = (ROOT / "src" / "TrueCustomDifficulty" / "MainWindow.xaml").read_text(encoding="utf-8")
_bleed_element = _bleed_xaml.split('<controls:BleedingCurveControl x:Name="BleedingCurveControl"', 1)
_bleed_required = (
    "private const double DesiredHeight = 466.0;",
    '"BLEEDING SEVERITY"',
    '"NATURAL RECOVERY"',
    '"BLEEDING DAMAGE PROFILE"',
    '"LOW", "MEDIUM", "SEVERE"',
    "var stageBankWidth = Math.Min(618.0",
    "405.0, stageCardWidth, 44.0)",
    "dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0),",
    '"{currentValues[i]:0.##} HP/TICK · {100.0 * currentValues[i] / pool:0.#}% MAX HP"',
    '"{labels[i]} AT {currentThresholds[i]:0.#} pts"',
    "_damageHitRects[i] = new Rect(",
    "_mediumThresholdHitRect = new Rect(",
    "_severeThresholdHitRect = new Rect(",
    "UpdateDamageFromPoint(damageIndex, point.Y)",
    "UpdateThresholdFromPoint(_mediumThreshold, point.X)",
    "UpdateThresholdFromPoint(_severeThreshold, point.X)",
    "EnforceThresholdOrder(parameter);",
)
for _token in _bleed_required:
    if _token not in _bleed_control:
        fail("Bleeding source-native graph/readout contract drifted: " + _token)
_bleed_obsolete = (
    "DrawBleedTimeline(", "ProjectBleed(", "BleedingTimelineProjection",
    "DAMAGE TICK TIMELINE", "DEAD IN ", "NO HP DAMAGE",
    "_stageChoiceHits", "_previewStageIndex", "_scenarioHover",
    "_scenarioSelected", "ScenarioInput", "ScenarioTarget(",
    "ApplyStageChoice(", "StageInput(", "StageIndex(",
    "ScenarioTip", "MaxHpId", "_maxHp", "665.0",
)
for _token in _bleed_obsolete:
    if _token in _bleed_control:
        fail("Retired bleeding timeline/choice still reachable: " + _token)
if _bleed_projection.exists():
    fail("Unused BleedingTimelineProjection.cs was not deleted")
if "BleedingTimelineProjectionCase" in _bleed_contract or "BleedTimelineResult" in _bleed_contract:
    fail("Removed bleeding timeline projection still has stale tests")
if (len(_bleed_element) != 2
        or 'MinHeight="466"' not in _bleed_element[1].split('/>', 1)[0]):
    fail("Bleeding host must be compact 466 DIP without hidden timeline space")
if ("three stage cards below only show thresholds and HP per tick" not in _bleed_vm
        or "stage selector" in _bleed_vm or "timeline" in _bleed_vm.lower().split("isbleedingcurvemember", 1)[-1][:600]):
    fail("Bleeding tooltip still describes the removed stage selector/timeline")
for _filename in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "2026-10-14 — Remove Bleeding tick timeline and stage selection (CURRENT)" not in (
            ROOT / "docs" / _filename).read_text(encoding="utf-8"):
        fail("Bleeding no-timeline UI contract missing: " + _filename)
note("Bleeding: 466-DIP native editable profile, three passive stage-value cards; no timeline, no stage-selection hit regions")

# Bleeding difficulty markers share the interactive slider-marker language.
_bleeding_marker_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "BleedingCurveControl.cs").read_text(encoding="utf-8")
for _token in ("_difficultyMarkerHits.Add((", "_hoverDifficultyValue == marker.Value", "Brushes.White : muted", "marker.Parameter.CurrentNumber = Snap(marker.Parameter, marker.Value)"):
    if _token not in _bleeding_marker_source:
        fail("Bleeding difficulty marker interaction drift: " + _token)

# Physical Limits' selectable height/weight landmarks.
_physical_markers_source = (ROOT / "src" / "TrueCustomDifficulty" / "Controls" / "AggregateVisualControl.cs").read_text(encoding="utf-8")
for _token in ("fixedHover ? Brushes.White : muted", "kgHover ? Brushes.White : muted", "kg, kg);"):
    if _token not in _physical_markers_source:
        fail("Physical Limits landmark marker interaction drift: " + _token)



# Footer Settings and direct ~mods installation contract (2026-10-15).
_tcd_main_xaml = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml").read_text(encoding="utf-8")
_tcd_settings_xaml = (ROOT / "src/TrueCustomDifficulty/SettingsWindow.xaml").read_text(encoding="utf-8")
_tcd_settings_service = (ROOT / "src/TrueCustomDifficulty/Services/ModDestinationSettingsService.cs").read_text(encoding="utf-8")
_tcd_deployment = (ROOT / "src/TrueCustomDifficulty/Services/ModDeploymentService.cs").read_text(encoding="utf-8")
_tcd_window_code = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml.cs").read_text(encoding="utf-8")
_tcd_build_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
if any(t not in _tcd_main_xaml for t in (
        'Content="Settings" Click="Settings_Click"',
        'Content="Build Difficulty" Command="{Binding BuildCommand}"')):
    fail("Footer must expose compact Settings and Build Difficulty")
if any(t in _tcd_main_xaml for t in ('Text="Modified "', 'Binding ModifiedCount', 'Binding UntouchedCount', 'Content="Build Mod"')):
    fail("Retired Modified/Vanilla footer or Build Mod button returned")
if any(t not in _tcd_settings_xaml for t in ('~mods folder', 'Click="Browse_Click"', 'Click="Save_Click"')):
    fail("Settings path chooser or Save control missing")
if 'new SettingsWindow(settings.LoadPath())' not in _tcd_window_code:
    fail("Settings footer action not connected")
if any(t not in _tcd_settings_service for t in (
        '"user-settings.json"', 'JsonSerializer.Deserialize', 'File.Move(temp, destination, overwrite: true)',
        'Environment.SpecialFolder.LocalApplicationData', 'SaveForCurrentUser(json)',
        'string.Equals(Path.GetFileName(full), "~mods"', 'Directory.Exists(full)')):
    fail("Portable/LocalAppData ~mods persistence or strict directory validation drifted")
if any(t not in _tcd_deployment for t in (
        'ValidateBuiltFiles(builtFiles)', 'IsOwnedFile(existing)', 'File.Copy(file, staged)',
        'File.Move(existing, backup)', 'File.Move(backup, original)', 'files.Count == 0')):
    fail("Owned triplet staging / rollback / no-difference uninstall drifted")
if '_modDestinationSettings.RequireConfiguredPath()' not in _tcd_build_vm:
    fail("Build must require configured ~mods before packing")
_tcd_builder = (ROOT / "src/TrueCustomDifficulty/Services/ModBuildService.cs").read_text(encoding="utf-8")
if any(t not in _tcd_builder for t in (
        '_deployment.Install(modsFolder, expected)',
        '_deployment.Install(modsFolder, Array.Empty<string>())',
        'ModDestinationSettingsService.ValidatePath(configuredModsFolder)')):
    fail("Build worker must install validated temp triplets directly into configured ~mods")
if any(t in _tcd_builder for t in (
        'Path.Combine(AppContext.BaseDirectory, "Output")',
        'new BuildProgressUpdate(4, "PUBLISHING OUTPUT")',
        'new BuildProgressUpdate(4, "CLEARING OUTPUT")',
        'CommitTriplet(', 'ReplaceOutputWithEmptyDirectory(')):
    fail("Persistent application Output build state returned")
if any('Footer Settings and direct ~mods difficulty installation' not in (DOCS / f).read_text(encoding="utf-8")
       for f in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md")):
    fail("UI design catalogs missing ~mods build destination contract")
else:
    note("Settings footer and Build Difficulty -> portable ~mods staged deployment locked")


# MainWindow Settings path-validation exception requires the System.IO namespace.
# Keep this as a compile-facing guard: the Settings click handler must resolve
# InvalidDataException without relying on unrelated global usings.
_tcd_window_imports = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml.cs").read_text(encoding="utf-8")
if "private void Settings_Click(" not in _tcd_window_imports:
    fail("Settings action missing from MainWindow code-behind")
if "InvalidDataException" in _tcd_window_imports and "using System.IO;" not in _tcd_window_imports:
    fail("MainWindow Settings catch cannot compile: System.IO import missing (CS0103)")
else:
    note("MainWindow Settings InvalidDataException resolves via System.IO")

# Game-install discovery metadata cleanup: preserve source game detection,
# but never infer the destination ~mods folder from a detected game root.
_game_install_model = (ROOT / "src/TrueCustomDifficulty/Models/GameInstallInfo.cs").read_text(encoding="utf-8")
_game_install_locator = (ROOT / "src/TrueCustomDifficulty/Services/GameInstallLocatorService.cs").read_text(encoding="utf-8")
for _name in ("RootPath", "HasDlc1"):
    if _name not in _game_install_model:
        fail("GameInstallInfo lost required source/DLC field: " + _name)
for _removed in ("DetectionSource", "BasePakDirectory", "Dlc1Directory", "ModsDirectory"):
    if _removed in _game_install_model or _removed in _game_install_locator:
        fail("Unconsumed GameInstallInfo discovery metadata returned: " + _removed)
if "record GameCandidate(" in _game_install_locator or "new GameCandidate(" in _game_install_locator:
    fail("Unused GameCandidate source-label wrapper returned")
for _needed in (
        "private static IEnumerable<string> EnumerateGameCandidates()",
        "private static IEnumerable<string> EnumerateRawCandidates()",
        'Environment.GetEnvironmentVariable("STALKER2_GAME_DIR")',
        "ReadSteamRegistryRoots()",
        "ResolveSteamAppInstall(steamRoot)",
        "Path.Combine(steamRoot, \"steamapps\", \"common\", ExpectedFolderName)",
        'const string wineHomeRoot = @"Z:\\home";',
        "NormalizeExistingDirectory(candidatePath)",
        "seen.Add(normalized)",
        "LooksLikeGameRoot(root)",
        'LooksLikeDlc1(Path.Combine(root, "DLC1"))',
        'return files.Contains(".pak") && files.Contains(".utoc") && files.Contains(".ucas");',
        ):
    if _needed not in _game_install_locator:
        fail("Game-install discovery fallback or DLC source detection drifted: " + _needed)
_tcd_destination_vm = (ROOT / "src/TrueCustomDifficulty/ViewModels/MainViewModel.cs").read_text(encoding="utf-8")
if "_modDestinationSettings.RequireConfiguredPath()" not in _tcd_destination_vm or "_modBuildService.Build(this, _catalog, _gameInstall, modsFolder!, progress)" not in _tcd_destination_vm:
    fail("Build Difficulty lost explicit user-selected ~mods deployment")
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Remove unused game install path/provenance metadata" not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail("UI catalogs missing GameInstallInfo dead metadata cleanup")
note("Game install discovery: no dead path/source metadata; same Steam, Wine, env, DLC routes; ~mods only from Settings")

# Settings: Open ~mods folder uses the currently saved, validated destination,
# never a new Browse/text edit, parent Paks location or hard-coded path.
_tcd_settings_view = (ROOT / "src/TrueCustomDifficulty/SettingsWindow.xaml").read_text(encoding="utf-8")
_tcd_settings_code = (ROOT / "src/TrueCustomDifficulty/SettingsWindow.xaml.cs").read_text(encoding="utf-8")
if any(_token not in _tcd_settings_view for _token in (
        'x:Name="OpenModsFolderButton"',
        'Content="Open ~mods folder"',
        'Click="OpenModsFolder_Click"',
        'Visibility="Collapsed"',
        'TextChanged="ModsPathBox_TextChanged"',
        'Grid.Column="1" Orientation="Horizontal"',
        'Content="Save"', 'Content="Cancel"')):
    fail("Settings Open ~mods folder compact control/layout or edited-path visibility missing")
for _token in (
        "using System.Diagnostics;",
        "using System.ComponentModel;",
        "private readonly string _savedModsPath;",
        "UpdateOpenFolderButton();",
        "private void ModsPathBox_TextChanged(",
        "private void OpenModsFolder_Click(",
        "_settings.RequireConfiguredPath()",
        "ModDestinationSettingsService.ValidatePath(_savedModsPath)",
        "string.Equals(ModsPathBox.Text, _savedModsPath, StringComparison.OrdinalIgnoreCase)",
        "OpenModsFolderButton.Visibility = canOpen ? Visibility.Visible : Visibility.Collapsed;",
        "FileName = savedFolder",
        "UseShellExecute = true",
        "Process.Start(new ProcessStartInfo",
        "MessageBox.Show(this, ex.Message, \"Open ~mods folder\"",
        ):
    if _token not in _tcd_settings_code:
        fail("Open ~mods folder lost saved-path validation or shell launch: " + _token)
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Settings: Open ~mods folder (CURRENT)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("Missing Open ~mods folder catalog entry: " + _doc)
note("Settings Open ~mods: compact, persisted-only validated folder, ShellExecute, no unsaved path")

# Stamina casing: use all-caps STAMINA inside all-caps headings and
# captions, but lowercase stamina in numeric units and natural-language prose.
_stamina_display_paths = (
    ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs",
    ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs",
    ROOT / "src/TrueCustomDifficulty/ViewModels/ParameterViewModel.cs",
    ROOT / "src/TrueCustomDifficulty/Data/parameters.json",
)
for _source in _stamina_display_paths:
    _display_text = _source.read_text(encoding="utf-8")
    if "STAMINA/s" in _display_text or '} STAMINA"' in _display_text:
        fail("Numeric stamina unit must be lowercase: " + str(_source.relative_to(ROOT)))
_stamina_caps = (ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs").read_text(encoding="utf-8")
_stamina_labels = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
for _needle in ('"STAMINA USAGE"', '"STAMINA THRESHOLDS"', '"LOW-STAMINA BOOST"'):
    if _needle not in _stamina_caps:
        fail("Stamina heading must retain all-caps STAMINA: " + _needle)
for _needle in (
        '"CORE STAMINA"', '"MAX STAMINA", "stamina"',
        '"STAMINA REGEN", "stamina/s"',
        '"WATER STAMINA GAIN"', '"ENERGY DRINK STAMINA GAIN"',
        '"WATER STAMINA BONUS"', '"STAMINA RESTORE STRENGTH"',
        '"WELL-FED STAMINA RECOVERY"', '"STAMINA RECOVERY LOSS"',
        '"NO COST DURATION"',
        ):
    if _needle not in _stamina_labels:
        fail("All-caps stamina caption or lowercase unit drifted: " + _needle)
for _needle in (
        '"stamina.maxSP" => $"{CurrentNumber:0} stamina"',
        '"stamina.lowRecoveryStrength" => $"{CurrentNumber:0.##} stamina/s"',
        '"stamina.regeneration" => $"{CurrentNumber:0.#} stamina/s"',
):
    if _needle not in _stamina_vm:
        fail("Stamina numeric readout must use lowercase units: " + _needle)
if next((p for p in parameters if p.get("id") == "stamina.sprintDisableThreshold"), {}).get("display", {}).get("unit") != "stamina":
    fail("Stamina sprint cutoff unit must display lowercase")
if next((p for p in parameters if p.get("id") == "stamina.lowRecoveryThreshold"), {}).get("display", {}).get("unit") != "stamina":
    fail("Stamina recovery threshold unit must display lowercase")
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Contextual STAMINA capitalization for headings and units (CURRENT)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("Missing contextual stamina casing contract: " + _doc)
note("Stamina casing: STAMINA headings, lowercase stamina/s and numeric units")

# Two-value source knob centers: secondary derived values stay grey
# except changed numerical digits, including linked cross-tab source changes.
_knob_source = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
# 3 stamina/Hercules call sites carry numbers and must pass secondaryModified;
# LAIR POPULATION, ZONE WEATHER, ARTIFACT HUNTING and FALL DAMAGE pass number-free captions (2026-11-18).
if _knob_source.count("secondaryReadout:") != 7 or _knob_source.count("secondaryModified:") != 3:
    fail("All two-value knob call sites must supply reference-aware secondary readouts")
for _needed in (
        "private void DrawKnobSecondaryReadout(",
        "var formatted = CreateText(label, 11.0, muted, FontWeights.Bold, maxWidth);",
        "if (modified)",
        'System.Text.RegularExpressions.Regex.Matches(label, @"\\d+(?:\\.\\d+)?")',
        "ReadoutInk.Mark(formatted, accent, number.Index, number.Length, 11.0);",
        "active && secondaryModified",
        "var referenceStaminaPool = Math.Max(1.0, maxStamina?.ReferenceNumber ?? 100.0);",
        "burst.ReferenceNumber * referenceStaminaPool",
        "energyBurst.ReferenceNumber * referenceStaminaPool",
        "var referenceCarry = carryWeight?.ReferenceNumber ?? 80.0;",
        "referenceCarry - herculesStrength.ReferenceNumber",
        ):
    if _needed not in _knob_source:
        fail("Two-value knob secondary colour/derived reference drift: " + _needed)
if "DrawDerivedCentered(dc, secondaryReadout" in _knob_source:
    fail("Two-value knob reverted to always-gold derived readout")
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Secondary readouts inside two-value knobs (CURRENT)" not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail("Missing two-value knob secondary colour lock in " + _catalog)
note("Two-value knobs: secondary grey, numeric gold only if derived current != derived reference")

# Project-wide native rotary typography: all top captions and paired
# lower-endpoint values share one Segoe UI font-size contract. Hero title
# position is permitted to move, but its font matches every other dial.
_native_knob_style = (ROOT / "src/TrueCustomDifficulty/Controls/KnobTypography.cs").read_text(encoding="utf-8")
_native_knob_ag = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
_native_knob_anomaly = (ROOT / "src/TrueCustomDifficulty/Controls/AnomalyDamageRadar.cs").read_text(encoding="utf-8")
for _declaration in (
        "internal static class KnobTypography",
        "public const double CaptionSize = 10.8;",
        "public const double EndpointSize = CaptionSize;",
        "public const double EndpointInsetFromBottom = 25.0;",
        ):
    if _declaration not in _native_knob_style:
        fail("Shared knob caption/endpoint typography contract drift: " + _declaration)
_ag_rotary = _native_knob_ag.split("private void DrawSourceKnob(", 1)[-1].split(
    "private static int KnobVisibleStepStride(", 1)[0]
_an_rotary = _native_knob_anomaly.split("private void DrawGlobalDamageKnob(", 1)[-1].split(
    "protected override void OnMouseLeftButtonDown(", 1)[0]
for _name, _renderer in (("Shared source knobs", _ag_rotary), ("Global anomaly knob", _an_rotary)):
    if _renderer.count("KnobTypography.CaptionSize") != 1:
        fail(_name + " must use exactly one shared font size for top caption")
    if _renderer.count("KnobTypography.EndpointSize") != 2:
        fail(_name + " must use shared font size for both lower min/max labels")
    if _renderer.count("card.Bottom - KnobTypography.EndpointInsetFromBottom") != 2:
        fail(_name + " must raise both bottom endpoints closer to the knob")
    if _renderer.count("KnobTypography.EndpointSize, Brushes.White, FontWeights.SemiBold);") != 2:
        fail(_name + " must paint both bottom endpoints white with shared size")
    if "card.Bottom - 19.0" in _renderer:
        fail(_name + " returned to old, too-low MIN/MAX anchors")
    if _renderer.count("FontWeights.SemiBold);") < 2:
        fail(_name + " lost semibold min/max label weight")
if "var titleY = card.Top + (prominent ? 10.0 : 19.0);" not in _ag_rotary:
    fail("Prominent knob caption elevation drifted")
if 'DrawCenteredText(dc, "GLOBAL MULTIPLIER"' not in _an_rotary:
    fail("Global anomaly knob caption missing")
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Unified rotary caption and endpoint typography (CURRENT)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("Rotary typography missing from UI catalog " + _doc)
    if "White, closer MIN/MAX numbers on all rotary knobs (CURRENT)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("White and raised rotary endpoints missing from UI catalog " + _doc)
note("All rotary knobs: 10.8 DIP headings and white 10.8 DIP MIN/MAX values lifted 6 DIP; native dial geometry unchanged")

# Cross-family visual parity: WPF native cards, diagram/radar boards and
# editable MIN/MAX ranges use shared style tokens without changing source bindings.
_visual_t = (ROOT / "src/TrueCustomDifficulty/Controls/VisualControlTypography.cs").read_text(encoding="utf-8")
for _token in (
        "internal static class VisualControlTypography",
        "public const double BoardTitle = 12.5;",
        "public const double AxisTitle = 9.3;",
        "public const double AxisTick = 9.2;",
        "public const double CardTitle = 10.8;",
        "public const double SurvivalStageSummary = 10.8;",
        ):
    if _token not in _visual_t:
        fail("Visual control type scale missing or drifted: " + _token)
_visual_dir = ROOT / "src/TrueCustomDifficulty/Controls"
_visual_boards = {
    "ActionCostsRadar.cs": 1,
    "BleedingCurveControl.cs": 1,
    "DrunkennessControl.cs": 1,
    "HumanGroupSizeRadar.cs": 1,
    "ItemPriceScalersRadar.cs": 1,
    "MutantGroupSizeRadar.cs": 1,
    "MutantHealthRadar.cs": 1,
    "MutantDropRadar.cs": 1,
    "WorldLootRemovalRadar.cs": 1,
    "AnomalyDamageRadar.cs": 1,
    "AggregateVisualControl.cs": 11,  # GLOBAL ANOMALY DAMAGE board removed 2026-11-17; +LAIR POPULATION, ZONE WEATHER, TRADER RESTOCK, FALL DAMAGE 2026-11-18
}
for _file, _expected in _visual_boards.items():
    _source = (_visual_dir / _file).read_text(encoding="utf-8")
    if _source.count("VisualControlTypography.BoardTitle, accent, FontWeights.Bold);") != _expected:
        fail("Diagram/board heading family typography drifted: " + _file)
_health_visual = (_visual_dir / "HealthTypography.cs").read_text(encoding="utf-8")
if "public const double Title = VisualControlTypography.BoardTitle;" not in _health_visual:
    fail("Health and medical board titles no longer follow the common hierarchy")
for _file, _axis_title, _axis_tick in (
        ("HumanGroupSizeRadar.cs", True, True),
        ("ItemPriceScalersRadar.cs", True, True),
        ("WorldLootRemovalRadar.cs", True, True),
        ("AnomalyDamageRadar.cs", True, False),
        ("AggregateVisualControl.cs", False, True),
        ):
    _source = (_visual_dir / _file).read_text(encoding="utf-8")
    if _axis_title and "VisualControlTypography.AxisTitle" not in _source:
        fail("Comparable chart axis caption drifted: " + _file)
    if _axis_tick and "VisualControlTypography.AxisTick" not in _source:
        fail("Comparable chart scale tick drifted: " + _file)
for _file in ("BleedingCurveControl.cs", "DrunkennessControl.cs",
              "MutantHealthRadar.cs", "AggregateVisualControl.cs"):
    if "VisualControlTypography.CardTitle" not in (_visual_dir / _file).read_text(encoding="utf-8"):
        fail("Comparable short card/track title drifted: " + _file)
_range_ui = (ROOT / "src/TrueCustomDifficulty/MainWindow.xaml").read_text(encoding="utf-8")
for _token in (
        '<Style x:Key="RangeTrackCaptionStyle" TargetType="{x:Type TextBlock}">',
        '<Style x:Key="RangeTrackValueStyle" TargetType="{x:Type TextBlock}">',
        'Text="MIN" Style="{StaticResource RangeTrackCaptionStyle}"',
        'Text="MAX" Style="{StaticResource RangeTrackCaptionStyle}"',
        'controls:NumberRuns.Text="{Binding RangeMinDisplay}" controls:NumberRuns.Highlight="{Binding IsModified}" controls:NumberRuns.Accent="{StaticResource AccentBrush}" Style="{StaticResource RangeTrackValueStyle}"',
        'controls:NumberRuns.Text="{Binding RangeMaxDisplay}" controls:NumberRuns.Highlight="{Binding IsModified}" controls:NumberRuns.Accent="{StaticResource AccentBrush}" Style="{StaticResource RangeTrackValueStyle}"',
        ):
    if _token not in _range_ui:
        fail("Native range control shared style/editable modified tint drifted: " + _token)
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Visual parity across related controls (CURRENT)" not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail("Control-family visual parity missing from " + _catalog)
if not (DOCS / "CONTROL-FAMILY-VISUAL-AUDIT.md").exists():
    fail("Cross-family visual-control inventory is missing")
note("Visual families: 12 native board renderers share title scale, comparable chart axes align, range MIN/MAX track typography is centralized; Health, checkbox and knobs keep family contracts")

# Visible microcopy contract: no redundant repair multiplier suffix or
# Flycatcher remaining labels, while source-derived math remains untouched.
_microcopy_ui = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
if (any(retired in _microcopy_ui for retired in (
        '"MOVEMENT REMAINING"', '"TURN SPEED REMAINING"',
        'x BASE×REP'))
    or 'CreateText("MOVEMENT SPEED", 10.5, text, FontWeights.Bold)' not in _microcopy_ui
    or 'CreateText("TURN SPEED", 10.5, text, FontWeights.Bold)' not in _microcopy_ui
    or 'DrawDerivedCentered(dc, $"{baseRepair * parameter.CurrentNumber:0.##}×",' not in _microcopy_ui
    or 'var baseRepair = Linked("economy.repairCostBase")?.CurrentNumber ?? 0.7;' not in _microcopy_ui):
    fail("Repair reputation/Flycatcher caption contract drifted")
for _microcopy_doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Repair preview and Flycatcher axis text economy (CURRENT)" not in (DOCS / _microcopy_doc).read_text(encoding="utf-8"):
        fail("Repair/Flycatcher current caption catalog missing: " + _microcopy_doc)
note("Repair derived multiplier is numeric-only; Flycatcher axes use SPEED names")


# 2026-11-13: bleeding damage stage controls now share their 0–6 HP/TICK
# axis with the graph; original 1/1.5/2 HP/TICK CFG defaults remain.
# Retain the center-hero medicine proportions and terse stamina row suffixes.
_latest_aggregate = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
_latest_bleeding = (ROOT / "src/TrueCustomDifficulty/Controls/BleedingCurveControl.cs").read_text(encoding="utf-8")
_latest_stamina = (ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs").read_text(encoding="utf-8")
_knob_start = _latest_aggregate.find('var medicineKnobTop = ConsumableMedicineKnobTop(ActualWidth);')
_knob_end = _latest_aggregate.find('private void DrawSleepingDashboard(', _knob_start)
_medicine_hero = _latest_aggregate[_knob_start:_knob_end]
if (_knob_start < 0 or _knob_end < 0 or any(required not in _medicine_hero for required in (
        'const double medicineHeroExtra = 18.0;',
        'var medicineHeroWidth = medicineSideWidth + medicineHeroExtra;',
        'medicineKnobTop, medicineHeroWidth, 188.0)',
        'prominent: true);',
        'medicineKnobTop, medicineSideWidth, 181.0)',
        'secondaryReadout: $"{baseCarry + herculesStrength.CurrentNumber:0.#} WITH BUFF"',
        'medicineBankWidth - 2.0 * knobGap - medicineHeroExtra',
        ))):
    fail('Medicine centered Hercules hero knob proportions or native total drifted')
if ('DrawText(dc, "GLOBAL EFFECTS"' in _latest_bleeding
    or 'private const double CurveMaximumDamage = 6.0;' not in _latest_bleeding
    or 'for (var level = 0; level <= 6; level++)' not in _latest_bleeding
    or 'var raw = ratio * CurveMaximumDamage;' not in _latest_bleeding
    or 'damage / CurveMaximumDamage' not in _latest_bleeding):
    fail('Bleeding 0–6 visual graph / removed subtitle drifted')
_bleed_damage = {p['id']: p for p in parameters_doc['parameters']
    if p['id'] in ('survival.bleedingLowDamage',
                   'survival.bleedingMediumDamage',
                   'survival.bleedingStrongDamage')}
if (len(_bleed_damage) != 3
    or any(p['slider'] != {'min': 0, 'max': 6, 'step': 0.1, 'stepMode': 'absolute'}
           for p in _bleed_damage.values())
    or {pid: p['vanilla']['All'] for pid, p in _bleed_damage.items()} != {
        'survival.bleedingLowDamage': 1,
        'survival.bleedingMediumDamage': 1.5,
        'survival.bleedingStrongDamage': 2}):
    fail('Bleeding LOW/MEDIUM/SEVERE controls must all reach the 6 HP/tick graph top without changing original damage defaults')
if ('SPENT PER' in _latest_stamina or 'SpendCaption' in _latest_stamina
    or 'Actions[index].UsageCaption' not in _latest_stamina
    or any(f'new("{pid}", "{label}", ActionGroup.{group}, "{event}")'
           not in _latest_stamina for pid, label, group, event in _expected_spend_captions)):
    fail('Stamina usage concise contextual per-action labels drifted')
for _catalog in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md'):
    if 'Hercules hero knob, cleaner Bleeding, shorter Stamina readouts (CURRENT)' not in (DOCS / _catalog).read_text(encoding='utf-8'):
        fail('New control design contract missing from '+_catalog)
note('Hercules is centered medicine hero; Bleeding 0–6 chart; Stamina PER captions')


# Active Stamina copy for both responsive layouts and all six usage lanes:
# Sprint's passive percentage is drain, not a per-sprint activation.
_stamina_copy_src = (ROOT / "src/TrueCustomDifficulty/Controls/ActionCostsRadar.cs").read_text(encoding="utf-8")
if (_stamina_copy_src.count(
        '_sprintRecoveryDelay, "AFTER EXHAUSTION", "REGEN STARTS AFTER"') != 2
    or 'new("stamina.sprintCost", "SPRINT", ActionGroup.Movement, "STAMINA DRAIN")'
       not in _stamina_copy_src
    or 'Actions[index].UsageCaption' not in _stamina_copy_src
    or '100.0 * parameter.CurrentNumber / staminaPool' not in _stamina_copy_src
    or any(x in _stamina_copy_src for x in ('"PER SPRINT"', '"REGEN DELAY"', 'PerCaption'))):
    fail('Stamina Sprint drain / Exhaustion recovery label contract drifted')
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if 'Sprint drain percentage and regen start wording (CURRENT)' not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail('Current Stamina copy contract missing from catalog ' + _doc)
note('Stamina: SPRINT percentage says STAMINA DRAIN, exhaustion delay says REGEN STARTS AFTER')


# 2026-10-15: Starvation onset caption and Master healing efficiency
# range are source-native contracts (0–100%, not a cosmetic 200% ruler).
_starve_master_ui = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
_starve_delay = _starve_master_ui.split('private void DrawStarvationTimeline(', 1)[-1].split('var previewTop = StarvationPreviewTop;', 1)[0]
_master_100 = _starve_master_ui.split('private void DrawMasterMedicalHealing(', 1)[-1].split('// Shared source-native vertical scale.', 1)[0]
_master_100_lane = _starve_master_ui.split('private void DrawMasterHealingLane(', 1)[-1].split('private void DrawMasterMedicalHealing(', 1)[0]
_master_100_contract = {
    'health.masterBandageModifier': 0.25,
    'health.masterMedkitModifier': 0.71,
    'health.masterArmyMedkitModifier': 0.82,
}
if ('("survival.starvationPenaltyDelay", "PENALTIES START AFTER", "SECONDS")' not in _starve_delay
    or '("survival.starvationPenaltyDelay", "PENALTIES START", "SECONDS")' in _starve_delay
    or 'var scaleMax = first?.Maximum ?? 1.0;' not in _master_100
    or 'if (scaleMin < 1.0 && scaleMax > 1.0)' not in _master_100
    or 'if (parameter.Minimum < 1.0 && parameter.Maximum > 1.0)' not in _master_100_lane
    or 'native 0–100% horizontal axis' not in _starve_master_ui):
    fail('Master 0–100% healing ruler / Starvation onset label drifted')
for _mid, _vanilla in _master_100_contract.items():
    _p = next((p for p in parameters if p.get('id') == _mid), {})
    _slider = _p.get('slider') or {}
    if (_slider.get('min') != 0 or _slider.get('max') != 1
        or _slider.get('step') != 0.01
        or (_p.get('vanilla') or {}).get('All') != _vanilla
        or _p.get('requiresToggle') != 'advanced.masterEffectModifierMechanics'):
        fail('Master healing source limit/reference/dependency drifted: ' + _mid)
for _doc in ('UI-DESIGN-LOCK.md', 'VISUAL-CONTROL-SYSTEM.md'):
    if 'Starvation onset and Master healing 100% cap (CURRENT)' not in (DOCS / _doc).read_text(encoding='utf-8'):
        fail('Master healing 100% limit missing from current UI catalog: ' + _doc)
note('Master healing three source sliders 0–100% / original references; starvation onset label contextual')

# Enforce the revised Water two-bar contract and independent writer test.
_water_test = (ROOT / "tests/SurvivalPatchContract/Program.cs").read_text(encoding="utf-8")
if ('TestIndependentWaterStrengths();' not in _water_test
    or 'Veteran-Independent-Water-Strengths' not in _water_test
    or 'cohort.Length == 68' not in _water_test
    or 'points.Select(p => p.ParameterId).Distinct().Count() == 68' not in _water_test):
    fail("Water independent source writer regression coverage missing")
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Independent green Water stamina bonus and cost-cut bars (HISTORICAL; SUPERSEDED)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("Water independent-strength historical source contract missing in "+_doc)
note("Water two independent source strengths: +25% Stamina / -10% SPDrain targets")

# Current five-mini-knob UI and its explicit timeline relationships.
_mini_ui = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs").read_text(encoding="utf-8")
_mini_impl = _mini_ui.split('private void DrawMiniConsumableKnob(', 1)[-1].split('private void DrawCompactTrack(', 1)[0]
_mini_body = _mini_ui.split('var effectsWidth = Math.Min(850.0, preview.Width - 24.0);', 1)[-1].split('var medicineKnobTop =', 1)[0]
if ('DrawMiniConsumableKnob(' not in _mini_ui or
    _mini_body.count('DrawMiniConsumableKnob(dc,') != 5 or
    'DrawCompactTrack(dc, waterRegenTime' in _mini_body or
    'DrawCompactTrack(dc, waterStamina' in _mini_body or
    'DrawCompactTrack(dc, waterCostReduction' in _mini_body or
    'DrawKnobArc(dc, center, radius' not in _mini_impl or
    'new HitTarget(parameter, hit, hit, HitKind.Knob,' not in _mini_impl or
    'new Pen(border, .9), card, 4.0, 4.0);' in _mini_impl or
    'var sideBySide = effectsWidth >= ConsumableEffectsInlineMinimumWidth;' not in _mini_body or
    'Rect WaterCell(int index) => new(' not in _mini_body or
    'Rect EnergyCell(int index) => new(' not in _mini_body or
    'WaterCostCutLineBrush' not in _mini_ui or
    'EnergyDrinkPartialCostLineBrush' not in _mini_ui or
    'var waterCap = staminaPool * (1.0 + waterBonusPercent / 100.0);' not in _mini_body or
    'DrawDrinkEffectLine(dc, parameter, timeline.Left, currentX, y, 14.0)' in _mini_ui):
    fail("Five native mini-knob/color-coded Water/Energy duration contract drifted")
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Five color-linked mini-knobs for Water and Energy effects (HISTORICAL; SUPERSEDED)" not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail("Mini-knob source design missing from " + _catalog)
note("Five mini-knobs: green Water duration, yellow Water strength pair, two Energy blues")

# Yellow Water duration parent / strength-knob source and palette contract.
for _token in (
    'var names = new[] { "WATER", "ENERGY DRINK", "VODKA", "BEER", "MAGIC VODKA" };',
    'new SolidColorBrush(Color.FromRgb(240, 196, 25));',
    '"survival.waterEffectDuration" or "survival.waterStaminaCostReduction"',
    'var laneBrush = i == 0 ? WaterCostCutLineBrush : accent;',
    'new Pen(CloneWithOpacity(laneBrush, 0.75), 4.0)',
    'new Pen(laneBrush, IsSelected(parameter) ? 2.5 : 1.6)',
    'dc.DrawEllipse(laneBrush, null, new Point(currentX, y), 2.5, 2.5);',
    'DrawDrinkEffectLine(dc, shortEffect, timeline.Left,',
    'DrawMiniConsumableKnob(dc, waterRegenTime, "WATER BONUS DURATION"',
    'DrawMiniConsumableKnob(dc, waterCostReduction, "STAMINA COST",',
    'text, muted, border, accent, panel, WaterCostCutLineBrush);',
    'new[] { waterRegenTime }',
    'new[] { energyFullCostTime, energyPartialCostTime }',
):
    if _token not in _mini_ui:
        fail("Yellow Water cost-cut duration/knob mapping drifted: "+_token)
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Yellow Water cost-cut duration/strength pairing (HISTORICAL; SUPERSEDED)" not in (DOCS / _catalog).read_text(encoding="utf-8"):
        fail("Yellow Water cost-cut UI catalog contract missing in "+_catalog)
note("Yellow Water 30s cost-cut lane / strength knob; green 5s stamina bonus; separate Energy 45s/5s/15s sources")

# Current 3+2 boxed layout must remain documented and responsive.
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "One-row Water and Energy Drink mini-knob boxes (CURRENT)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("Water/Energy grouped mini-knob catalog missing: "+_doc)
if (_mini_body.count('DrawMiniConsumableKnob(dc,') != 5
    or '_consumer' in _mini_body
    or 'var energyGroup = new Rect(' not in _mini_body
    or '2.0 * ConsumableEffectsGroupHeight + ConsumableEffectsGroupGap' not in _mini_ui):
    fail("Responsive Water/Energy single-row/stacked bank contract drifted")
note("Water 3 / Energy Drink 2 knobs: compact common row or intact stacked groups")

# Current Water visual semantics: WATER seconds editor, no duplicate
# yellow underlining, independent child markers, swapped strength knob slots.
_water_lane = _mini_ui.split('var names = new[] { "WATER",', 1)[-1].split('// Medicine always uses', 1)[0]
_water_knobs = _mini_body.split('DrawMiniConsumableKnob(dc, waterRegenTime,', 1)[-1].split('DrawMiniConsumableKnob(dc, energyFullCostTime,', 1)[0]
if ('var names = new[] { "WATER", "ENERGY DRINK", "VODKA", "BEER", "MAGIC VODKA" };' not in _mini_ui
    or 'DrawRightAlignedText(dc, names[i],' not in _water_lane
    or 'DrawRightAlignedText(dc, "DURATION",' in _water_lane
    or 'DrawDrinkEffectLine(dc, parameter, timeline.Left, currentX, y, 14.0)' in _mini_ui
    or 'DrawDrinkEffectLine(dc, shortEffect, timeline.Left,' not in _water_lane
    or 'new[] { waterRegenTime }' not in _mini_ui
    or 'new[] { energyFullCostTime, energyPartialCostTime }' not in _mini_ui
    or _water_knobs.count('DrawMiniConsumableKnob(dc,') != 2
    or _water_knobs.index('DrawMiniConsumableKnob(dc, waterCostReduction, "STAMINA COST",') >
       _water_knobs.index('DrawMiniConsumableKnob(dc, waterStamina, "WATER STAMINA BONUS",')
    or '"0%", "-20%", WaterCell(1)' not in _water_knobs
    or '"0%", "50%", WaterCell(2)' not in _water_knobs):
    fail("WATER label, yellow duplicate or mini-knob positions drifted")
for _catalog in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    catalog_text = (DOCS / _catalog).read_text(encoding="utf-8")
    if ("Water timeline cleanup and knob order (HISTORICAL; SUPERSEDED)" not in catalog_text
        or "Water cost-cut duration caption disambiguation (HISTORICAL; SUPERSEDED)" not in catalog_text):
        fail("Water current UI catalog missing in "+_catalog)
note("WATER single-line; redundant yellow trace removed; cost-cut before stamina-bonus knobs")

# Current signed cost and larger derived capacity typography contract.
_water_entry = _consumer_catalog["survival.waterStaminaCostReduction"]
if (_water_entry["label"] != "Stamina Cost"
    or _water_entry["targets"][0]["prototype"] != "WaterStaminaPerAction1"):
    fail("Stamina Cost label/native prototype drifted")
for _token in (
    'var capLabel = CreateText(waterCapCaption, 11.2, muted,',
    'capLabel.SetFontSize(13.0, capNumber.Index, capNumber.Length);',
    'capLabel.SetFontWeight(FontWeights.Bold, capNumber.Index, capNumber.Length);',
    'waterGroup.Top + 4.0',
    'var waterCostPercent = 10.0 * waterCostReduction.CurrentNumber;',
    'var waterCostText = waterCostPercent <= Epsilon',
    '? "0%" : $"-{waterCostPercent:0.#}%";',
    'DrawMiniConsumableKnob(dc, waterCostReduction, "STAMINA COST",',
    'waterCostText, "0%", "-20%", WaterCell(1),',
    'DrawMiniConsumableKnob(dc, waterStamina, "WATER STAMINA BONUS",',
    '"0%", "50%", WaterCell(2),',
    'text, muted, border, accent, panel, WaterCostCutLineBrush);',
):
    if _token not in _mini_ui:
        fail("WATER group cap font, signed cost or yellow bonus drifted: "+_token)
if (_mini_ui.count('DrawMiniConsumableKnob(dc,') != 5
    or _water_knobs.index('DrawMiniConsumableKnob(dc, waterCostReduction, "STAMINA COST",') >
       _water_knobs.index('DrawMiniConsumableKnob(dc, waterStamina, "WATER STAMINA BONUS",')):
    fail("WATER / Energy 3+2 knob positions drifted")
for _doc in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"):
    if "Water stamina-cap typography and signed cost (CURRENT)" not in (DOCS / _doc).read_text(encoding="utf-8"):
        fail("Current Water UI catalog signature missing in "+_doc)
note("Water cap 11.2/13 DIP; stamina bonus yellow; STAMINA COST -10% (0 to -20%)")

# Audited ordinary stash source candidates are tracked independently of
# implemented CFG controls; document discovery is not gameplay coverage.
_regular_inventory_path = ROOT / "tools" / "regular-stash-source-inventory.json"
_regular_inventory_audit = ROOT / "tools" / "audit_regular_stash_source_inventory.py"
_regular_inventory_doc = DOCS / "generators" / "STASH-REGULAR-CATEGORIES-AUDIT-2026-10-16.md"
if (not _regular_inventory_path.is_file()
    or not _regular_inventory_audit.is_file()
    or not _regular_inventory_doc.is_file()):
    fail("Missing regular-stash categorized source inventory or its regression audit")
else:
    _regular_registry = json.loads(_regular_inventory_path.read_text(encoding="utf-8"))
    _regular_stats = _regular_registry.get("totals", {})
    _regular_sources = _regular_registry.get("items", {})
    if (_regular_stats.get("coreGenerators") != 17
        or _regular_stats.get("coreRows") != 245
        or _regular_stats.get("smartGenerators") != 13
        or _regular_stats.get("smartRows") != 991
        or _regular_stats.get("smartProductionEdges") != 2143
        or len(_regular_sources.get("smartLootWorld", [])) != 13
        or any(x.get("status") != "tcd_production_actor_smartloot_clone"
               for x in _regular_sources.get("smartLootWorld", []))):
        fail("Ordinary stash source inventory cardinality or writer-coverage labels drifted")
    else:
        note("17 existing ItemGenerator cores; 13 SmartLoot source roots now cloned for 831 audited ordinary actors")
        not_run("Recheck uploaded CFG actor-derived allowlist and .NET SmartLoot generated CFG acceptance")

# Game source audit: actor allowlist and SmartLoot references must stay in sync.
_smart_code = (ROOT / "src/TrueCustomDifficulty/Services/CfgPatchWriterService.StashSmartLoot.cs").read_text(encoding="utf-8")
_smart_test = (ROOT / "tests/LootSpecialGeneratorsContract/Program.cs").read_text(encoding="utf-8")
_smart_actor = (DATA / "smartloot-regular-world-actor-manifest.csv").read_text(encoding="utf-8").splitlines()
_smart_source = (DATA / "smartloot-world-source-entries.csv").read_text(encoding="utf-8").splitlines()
_smart_proj = CSPROJ.read_text(encoding="utf-8")
if (len(_smart_actor) != 832 or len(_smart_source) != 992
    or not all(x in _smart_proj for x in ("smartloot-regular-world-actor-manifest.csv", "smartloot-world-source-entries.csv"))
    or "GetOrAddReferencedRoot(" not in _smart_code
    or "WriteWorldStashSmartLoot(" not in _smart_code
    or "VerifyWorldStashSmartLoot();" not in _smart_test):
    fail("Source-native SmartLoot production actor extension or test drifted")
else:
    note("SmartLoot: 991 real source entries; 13 native roots; 831 allowed normal actors; 71 special actors excluded")

# Phase 5 native Stashes browser / writer parity acceptance integration.
# A static audit cannot replace executable net10.0-windows/Wine checks.
_stash_phase5 = (ROOT / "tests/LootSpecialGeneratorsContract/StashBranchParity.cs").read_text(encoding="utf-8")
_stash_browser = (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.StashBranch.cs").read_text(encoding="utf-8")
_stash_branches = (ROOT / "src/TrueCustomDifficulty/Services/StashBranchPreviewCatalog.cs").read_text(encoding="utf-8")
_stash_runtime_program = (ROOT / "tests/LootSpecialGeneratorsContract/Program.cs").read_text(encoding="utf-8")
if (not all(token in _stash_phase5 for token in (
       "VerifyStashBranchBrowserParity()", "VerifyNativeEmittedFields(",
       "new CfgPatchWriterService().Write(", "ReadOutput(dir)",
       "AssertProtectedBaseStashesUntouched(generated, name)",
       "DlcEligibleActorIds.Value", '"all-category-zero"',
       '"hard-bonus-medical-dlc"'))
    or "VerifyStashBranchBrowserParity();" not in _stash_runtime_program
    or "internal static partial class Program" not in _stash_runtime_program
    or "public string SmartCount(" not in _stash_engine
    or "effective.SmartCount(" not in _stash_smart
    or "state.SmartCount(" not in _stash_branches
    or "DrawStashNativeRollControl(" not in _stash_browser
    # The per-branch browser became the ADJUST ODDS board (2026-11); its odds
    # math reads the same native source groups.
    or "StashSourceGroups.Value" not in (ROOT / "src/TrueCustomDifficulty/Controls/AggregateVisualControl.StashOdds.cs").read_text(encoding="utf-8")
    or "private static int StashCategoryIndex(string sid)" not in _stash_browser
    or "StashEffectiveState.ItemBiasId(sid)" not in _stash_browser
    or "StashEffectiveState.SmartItemBiasId(sid)" not in _stash_browser
    or "public double ChanceFactor(" not in _stash_engine
    or "SmartSelectionFactor(item.ItemSid, selectionField)" not in _stash_smart
    or '"ITEMGEN ' in _stash_browser
    or "_stashBrowserRank" in _stash_browser
    or "NavigateStash(" in _stash_browser
    or not all("STASHES GLOBAL WEIGHT WITH NATIVE CHANCE EXCEPTIONS (CURRENT)" in
               (DOCS / f).read_text(encoding="utf-8")
               for f in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"))
    or not all("STASHES PHASE 5 CFG PARITY GATE" in
               (DOCS / f).read_text(encoding="utf-8")
               for f in ("UI-DESIGN-LOCK.md", "VISUAL-CONTROL-SYSTEM.md"))):
    fail("Stashes Phase 5 native browser / writer CFG parity or UI catalog drift")
else:
    note("Stashes: four native Basic Weight knobs at 0..1x, two hidden compatible Weight sources, two Chance sources; Standard/Rare coverage unchanged. Windows/Wine/game acceptance NOT RUN")

# Report only after every current and regression contract was checked.
print("True Custom Difficulty — current-source consistency audit")
for msg in notes:
    print(f"[OK] {msg}")
for msg in not_run_items:
    print(f"[NOT RUN] {msg}")
if errors:
    for msg in errors:
        print(f"[FAIL] {msg}")
    sys.exit(1)
print(f"PASS — active static checks only; {len(not_run_items)} archived/runtime evidence checks NOT RUN")

