## CURRENT 2026-12-21 — Blue Box Supply Reduction by role; Shuffle Loose Weapons ON in all roles

All twelve factory profiles now set **BLUE BOX REDUCTION** (`loot.blueBoxSupplyReduction`), stacked on their 15–25% STASH SUPPLY REDUCTION, so a blue box keeps (1 − stash) × (1 − blue) of its supply odds and fixed items. Explorer/scrounger roles keep the big chests as a reward; scarcity roles cut them hard. With Shuffle Loose Weapons and Extra Stash Gear now independent, the five Extra Gear roles (Anomaly Runner, Mercenary, Mutant Hunter, Scavenger, Smuggler) also turn **Shuffle Loose Weapons ON** with their already-authored dormant Guns to Find density; Extra Gear keeps its 13 authored stash weapon slots. Policy: `tools/factory_preset_bluebox_shuffle_2026_12_21.json`.

| Profile | Stash reduction | Blue box reduction | Blue box odds kept | Extra Gear | Shuffle (density) | Role intent |
|---|---:|---:|---:|:-:|:-:|---|
| Wanderer | 15% | 5% | 81% | — | ON (55%) | Explorer: big chests reward going off-road |
| Scavenger | 20% | 5% | 76% | ON | ON (40%) | Small stashes picked over, big chest is the payday |
| Anomaly Runner | 20% | 10% | 72% | ON | ON (60%) | Caches near anomaly fields stay worth the risk |
| Smuggler | 20% | 10% | 72% | ON | ON (45%) | Knows the hiding places |
| Field Medic | 15% | 15% | 72% | — | ON (60%) | Supplies come from people and traders |
| Mutant Hunter | 20% | 20% | 64% | ON | ON (50%) | Lives from the hunt, not from chests |
| Mercenary | 20% | 20% | 64% | ON | ON (60%) | Paid by contracts, no windfalls |
| Immersive | 20% | 25% | 60% | — | ON (55%) | A chest is a find, not a loot piñata |
| Tactical | 20% | 25% | 60% | — | ON (55%) | Disciplined supply line |
| Hardcore | 20% | 35% | 52% | — | ON (35%) | Big caches help but do not reset scarcity |
| Outcast | 25% | 45% | 41% | — | ON (30%) | Others reached the caches first |
| Hardcore+ | 25% | 50% | 38% | — | ON (25%) | Even the big chests are half empty |

Checks: `tools/audit_bluebox_supply_reduction.py`, `tools/audit_factory_profile_role_coverage.py`, `tools/audit_stashes_current.py`. In-game validation pending.

## CURRENT 2026-11-23 — Direct binocular/NVG pickup removal and full rank tabs

All twelve 2.1 factory profiles now persist 497 native settings. `loot.looseOpticsRemoved` disables only the **17 audited active direct WorldMap binocular/NVG pickups** (15 base, two DLC1). **ON:** Hardcore, Hardcore+, Outcast. **OFF:** the other nine profiles; existing player-authored presets with no new field remain Vanilla OFF. Trader, NPC, quest, stash and mod-added NVG sources remain unchanged. Role rationale: restrictive survival modes cannot collect convenient world optics, while explorer/professional modes preserve the scarce original finds. The four Food/Drink source-selecting rank tabs now show full names alongside the standalone RANK: prefix. All authored Food/Drink chance values, Newbie weight multipliers and Overweight thresholds remain unchanged.

See `docs/generators/LOOSE-OPTICS-REMOVAL-2026-11-23.md` and `tools/audit_loose_optics.py`. Static tests and live Windows writer contract are separate from actual in-game loot behavior.

## CURRENT 2026-11-23 — Food / Drink box source balance for all 12 profiles

**Current source of truth:** `tools/factory_preset_food_drink_boxes_2026_11_23.json`. The earlier ten-multiplier-derived higher-rank values and table are **superseded**. All 12 factory presets now have **40 deliberately authored native settings each**: 10 Newbie relative Weight multipliers and 30 literal Chance values (10 for each of EXP, VET and MASTER). Across the presets, **325 existing numbers** changed in this pass; no gameplay CFG writer or UI code changed.

- **NEWBIE:** FOOD/DRINK branch and eight item weights remain **relative multipliers** (not absolute drop rates), displayed as a normalized mix. An enabled branch must keep at least one nonzero possible outcome.
- **EXPERIENCED / VETERAN / MASTER:** ten distinct direct CFG Chances at each rank, expressed in actual **0–100% in exact 10-percentage-point steps** (`0.6` native = `60%` in UI). Independent item Chances do not sum to 100%, and the separate gate Chance is not a measured final item drop rate.
- **Intent:** Hardcore+ and Outcast are brutally scarce; Hardcore remains limited but survivable; Scavenger and Wanderer emphasize basic food and water; Mutant Hunter prioritizes meat; Smuggler prioritizes alcohol and cans; Anomaly Runner prioritizes water and energy; Field Medic supports practical food and water; Tactical and Mercenary use field rations; Immersive maintains grounded variety.
- **Protected:** the compact left Food 2×2 / right Drink 2×2 knobs, centered rank buttons, rank-aware horizontal bars, 40 pre-existing 2.1 writer coordinates (10 Weight `scale`, 30 Chance `set`), catalog size 496, and existing saved custom profiles. Separately tuned `STAMINA / OVERWEIGHT SYSTEM` capacities and four whole-percent stage thresholds for all 12 roles are **unchanged**.

### NEWBIE — native relative Weight multipliers

| Profile | Food gate | Drink gate | Sausage | Bread | Canned | Milk | Water | Beer | Vodka | Energy |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Anomaly Runner | 0.70× | 0.80× | 0.50× | 0.75× | 1.00× | 0.25× | 1.50× | 0.25× | 0.25× | 1.75× |
| Field Medic | 0.70× | 0.70× | 0.75× | 1.00× | 1.00× | 0.50× | 1.50× | 0.25× | 0.00× | 0.75× |
| Hardcore+ | 0.20× | 0.10× | 0.25× | 0.25× | 0.50× | 0.00× | 0.50× | 0.00× | 0.00× | 0.00× |
| Hardcore | 0.30× | 0.30× | 0.50× | 0.50× | 0.75× | 0.25× | 0.75× | 0.25× | 0.00× | 0.25× |
| Immersive | 0.70× | 0.70× | 0.75× | 1.00× | 1.00× | 0.50× | 1.25× | 0.50× | 0.50× | 0.50× |
| Mercenary | 0.70× | 0.70× | 0.50× | 0.75× | 1.50× | 0.50× | 1.25× | 0.25× | 0.25× | 1.25× |
| Mutant Hunter | 0.80× | 0.60× | 1.75× | 0.50× | 0.75× | 0.25× | 1.25× | 0.25× | 0.00× | 0.75× |
| Outcast | 0.30× | 0.20× | 0.75× | 0.50× | 0.25× | 0.00× | 0.50× | 0.00× | 0.00× | 0.00× |
| Scavenger | 0.60× | 0.50× | 1.50× | 1.50× | 0.50× | 0.00× | 1.50× | 0.25× | 0.00× | 0.25× |
| Smuggler | 0.70× | 1.00× | 0.50× | 0.75× | 1.50× | 0.75× | 0.75× | 1.50× | 1.75× | 0.75× |
| Tactical | 0.60× | 0.60× | 0.25× | 0.75× | 1.50× | 0.25× | 1.50× | 0.25× | 0.00× | 1.25× |
| Wanderer | 0.90× | 0.80× | 1.00× | 1.25× | 1.00× | 0.50× | 1.75× | 0.50× | 0.25× | 0.75× |

### EXP / VET / MASTER — real rank-specific FOOD / DRINK gate Chances

These are *gate* Chances only. The eight individually authored item Chances per rank (12 × 3 × 8) are listed exactly in the source-of-truth JSON above.

| Profile | EXP Food / Drink | VET Food / Drink | MASTER Food / Drink | Role intent |
|---|---:|---:|---:|---|
| Anomaly Runner | 40% / 50% | 50% / 60% | 60% / 70% | Anomaly raids: water and energy drinks over alcohol, food secondary; advanced ranks favor cans over perishable staples. |
| Field Medic | 40% / 40% | 50% / 50% | 60% / 60% | Medical relief supplies: water, bread and practical foods, with strongly reduced alcohol and luxury calories. |
| Hardcore+ | 10% / 10% | 20% / 10% | 20% / 20% | Extreme scarcity: very low box gates and limited scraps of food or water; no milk, alcohol or energy drinks. |
| Hardcore | 20% / 20% | 30% / 30% | 40% / 30% | Harsh but survivable subsistence: limited canned provisions and water with nearly absent drink luxuries. |
| Immersive | 50% / 50% | 60% / 60% | 70% / 70% | Grounded variety with moderate scarcity; older-rank provisions gradually shift to cans and durable drinks. |
| Mercenary | 40% / 40% | 50% / 50% | 60% / 60% | Professional mission rations: canned food, water and energy drinks over casual alcohol or fresh meat. |
| Mutant Hunter | 50% / 40% | 60% / 50% | 70% / 60% | Hunting diet favors sausage and water; higher ranks provide more cans while meat remains the signature find. |
| Outcast | 20% / 10% | 20% / 20% | 30% / 20% | Isolated survivor: rare scraps and water; no alcohol, milk or energy drinks, very sparse gate chances. |
| Scavenger | 40% / 30% | 50% / 40% | 60% / 40% | Salvaged staples: sausage, bread and water; expensive provisions and booze are unusual. |
| Smuggler | 50% / 70% | 60% / 80% | 70% / 90% | Contraband-heavy supply: beer, vodka and cans, with a strong drink gate and little ordinary fresh food. |
| Tactical | 40% / 40% | 50% / 50% | 60% / 60% | Disciplined field rations: cans, water and energy with alcohol and perishables minimized. |
| Wanderer | 50% / 50% | 60% / 60% | 70% / 70% | Travel provisions: bread, water and mixed food remain useful, with reasonable but not unlimited box access. |

**Static checks:** `python3 tests/test_food_drink_boxes_source_contract.py` and `python3 tools/audit_factory_food_drink_boxes.py` enforce exact 480 values, their step grids, 40 unique native 2.1 mappings, twelve unique role mixes, active branch safety and preservation of the overweight matrix. `./publish.sh`, Wine and live game RNG verification are still required for runtime confirmation.

## CURRENT 2026-11-23 — Whole-percent Overweight editing

The STALKER 2.1 source `DefaultWeightParams.WeightEffectParams[i].Threshold`
is a **kilogram float**, not a percentage or integer-only field: Vanilla
is `50.f` / `60.f` / `70.f` / `80.f`. Every manual load-stage
edit now snaps in **1%** steps; all 12 factory role profiles now have
**integer percentage** thresholds, stored as 0.01-grid source ratios.
The native CFG patch still writes precise kg = MAX CARRY WEIGHT × ratio;
85 kg × 73% writes 62.05f, not 62f, to avoid game-balance drift.

The exact off-grid Vanilla source ratios (62.5%, 87.5%) survive reset;
the UI shows ~63% / ~88% rather than pretending they are exact integers.
The source minimum 2.5 percentage-point gap remains for backward
compatibility; edited pairs on the 1% grid effectively need 3 points.
Old user presets may snap to the new 1% grid on load; original Vanilla
reference values are protected. No capacity, native speed/regen penalties,
CFG writer output path or unrelated factory settings change.

## 2026-11-23 — Distinct Overweight profiles for all 12 factory roles

The latest STAMINA / OVERWEIGHT SYSTEM graph is now role-tuned: 12 unique
LIGHT / MEDIUM / HEAVY / CRITICAL threshold ladders, all in 2.5% increments.
All four source values per profile are stored directly in its canonical
`values` JSON; no extra knobs, toggles, or runtime settings. MAX CARRY
WEIGHT is left unchanged (Hardcore+ 50 kg through Smuggler 115 kg) and
determines the kilogram location of each stage. Hardcore+ / Outcast burden
starts earlier; Smuggler / Wanderer / Anomaly Runner retain mobility longer;
Scavenger and Mutant Hunter are taxed for salvage/trophies. Full 12×4 table,
rationale and CFG regression plan: `docs/FACTORY-PRESETS.md`; exact source
matrix: `tools/factory_preset_overweight_2026_11_23.json`. Existing
player-named custom presets are unaffected.

## 2026-11-19 — Four-domain factory-role rebalance

All twelve canonical profiles now vary alcohol intoxication strength, two bleeding-stage thresholds, seven native breakable-container controls and Trader Stock category offer odds. Former 100% trader entries were neutral: the 31 category switches were ON, while only three roles had authored partial `traderSellOdds` sidecars. The current matrix uses **289 native category odds entries**, 5%-step fractions of original offer Chance, and preserves each profession's signature supplies. All source CFG routes, gameplay thresholds, separate stock amounts, UI controls and custom-named user files remain unchanged. Authoritative policy: `tools/factory_preset_four_domain_balance_2026_11_19.json`; rationale: `docs/FACTORY-PRESETS.md`.

## 2026-11-19 — Radiation HP Damage: 4.5× to 25× by role

All twelve canonical factory profiles use much stronger, differentiated `survival.radiationDamage` values: Wanderer 4.5×; Field Medic 5.5×; Immersive 7×; Scavenger 9×; Mercenary 10×; Mutant Hunter 12.5×; Smuggler 14×; Anomaly Runner 16×; Tactical 18×; Hardcore 22.5×; Outcast 24×; Hardcore+ 25×. HP damage sources alone change: build-up, recovery, medicine, stage thresholds, UI and CFG writer are unchanged. Conditional radiation inspector death estimates do not establish engine runtime cadence. Policy: `tools/factory_preset_radiation_lethality_2026_11_19.json`.

## 2026-11-19 — One canonical root JSON per official role

The twelve tracked profiles in `src/TrueCustomDifficulty/Presets/` are the only source of factory balance. Every successful `./publish.sh` writes those exact bytes into `publish/win-x64/Presets/<role>.json` with the EXE and build receipt; the application loads that same root file and refreshes from embedded sources on launch. No `Factory` directory or `(local)` role is used. Any changes to an official installed file are overwritten by the next successful build or launch. Save differently named custom profiles if you want an independent local variant; to edit a factory role permanently, commit its source JSON.

## 2026-11-19 — Factory presets synchronize on every successful publish

`git pull` updates the tracked source JSONs and `./publish.sh` synchronizes all 12 to `publish/win-x64/Presets/Factory` together with the new EXE and BUILD-INFO receipt. The main `Presets` directory and local edits are preserved; user-edited factory-named files remain selectable as `(local)`. Failed builds retain the previous EXE and matching Factory files.

## 2026-11-19 — Factory selection is independent from local copies

The twelve official dropdown roles read up-to-date factory JSONs from `Presets/Factory`. Modified root `Presets/<role>.json` files are preserved and separately listed as `<role> (local)`; identical duplicates are hidden. Use the official role entry for the latest Human Tactics/Awareness values. Load/Save still use the portable Presets root.

## 2026-11-19 — Distinct human enemy behavior for all factory roles

All 12 factory profiles now have fully authored HUMAN TACTICS / HUMAN AWARENESS settings: 12 native parameters per profile, **110 real changes**, with role-specific enemy coordination, accuracy, sight, hearing, search memory and fog/rain/storm concealment. `tools/factory_preset_human_roles_2026_11_19.json` holds the active matrix and rationale; `docs/FACTORY-PRESETS.md` compares all roles. Exact unedited former stock blobs upgrade automatically; customized profiles are preserved. No UI, CFG mapping, medical, stash or loose-item removal behavior changed in this pass.

## 2026-11-19 — Current source-specific world pickup removal policy

The 12 native profiles now use intentionally distinct **Remove Loose Detectors**, **Remove Loose Armor**, and **Remove Loose Artifacts** toggles. 19 checkbox changes were authored across 10 profiles; two already matched. Anomaly Runner/Wanderer retain accessible explorer detectors and fixed Weird finds; Scavenger retains loose armor; Smuggler retains fixed artifacts; Hardcore/Hardcore+/Outcast remove all three. Quest, trade, NPC loadout, reward-only and anomaly-field artifact sources are outside these operations. No new UI or CFG writers; authored values and roles: `tools/factory_preset_world_removal_policy_2026_11_19.json`, `docs/FACTORY-PRESETS.md`. Only pristine prior stock copies update automatically, never edited/user presets.

## 2026-11-19 — Current factory role diversification (84 sources)

12 complete native factory presets now make 363 actual value changes across 84 existing sourced control IDs. All preserve 452 stored settings, 5–10 s per-item HEAL TIME, Field Medic-only bandage HP, one artifact per spawn, compact UI control grammar and protected quest/unique loot. Generic stash reduction is now 15–25% by role, alongside reduced category odds and different professional supply paths. The source-to-role matrix is `tools/factory_preset_role_diversification_2026_11_19.json`; documented rationale and full profile comparison are in `docs/FACTORY-PRESETS.md`. Pristine installed factory copies upgrade without overwriting user-edited/custom presets; 2.1 runtime must still be tested.

## 2026-11-18 — Factory bandages treat bleeding, not HP

**11 of the 12 factory profiles have Bandage Healing = 0 HP.** Field Medic alone retains 10 HP as a deliberate medical-role exception. Scavenger's former 10 HP bonus is removed. All twelve keep their separate native bleeding removal; 5–10 s factory treatment durations and medkit healing are unchanged. The manual bandage healing control remains editable. Only an exact unchanged Scavenger factory copy is replaced on startup; customized/user presets stay untouched. Source policy and full audit: `tools/factory_preset_bandage_hp_policy_2026_11_18.json`, `docs/FACTORY-PRESETS.md`.

## 2026-11-18 — Healing time is part of every factory role

All twelve shipped profiles now use **5–10 seconds** for their four native item HEAL TIME values. Field Medic remains quickest; Hardcore+ and Outcast expose the player longest. Previous 1–4 s factory heals are superseded. The manual catalog range remains **1–10 s** with unchanged compact UI. Existing exact-byte stock copies upgrade automatically; customized factory-named and user presets are never overwritten. Full role matrix and source notes: `docs/FACTORY-PRESETS.md` and `tools/factory_preset_heal_time_2026_11_18.json`.

## 2026-11-18 — Second role pass: scarcity matters

All twelve shipped profiles now have source-backed, role-specific **Corpse Scarcity** and **Stash Supply Reduction** instead of the previous uniform zero. Extra supplies from stash Smart Loot are scaled down; if a role depends on medicines (Field Medic), paid ammunition (Mercenary and Mutant Hunter), body scavenging (Scavenger) or long journeys (Wanderer), it retains a modest useful source instead of completely eliminating one. Hardcore+ retains both Smart Loot masters OFF and its existing severe world-item removals. These edits never touch quest/unique loot or NPC equipped weapons. Actual changes by role are documented in `docs/FACTORY-PRESETS.md` and `tools/factory_preset_scarcity_refine_2026_11_18.json`. Unmodified factory files upgrade on restart; user-edited copies are never overwritten.

## 2026-11-18 — Role-tuned factory profiles

The twelve built-in profiles now have distinctive native mutant move pacing and supporting combat, weather, artifact, lair, trading and fall-damage choices. Examples: **Hardcore+** has extreme predators and slow resupply; **Hardcore** has dangerous but readable elite moves; **Mutant Hunter** brings frequent mutant encounters and signature attacks; **Tactical** emphasizes enemy flanking and suppression; **Mercenary** combines disciplined human combat with fast paid resupply; **Smuggler** rewards low-profile routes and rapid trading; **Scavenger** emphasizes scarcity and evasive survival; **Anomaly Runner** specializes in anomalies and psi hazards; **Field Medic** favors treatment and recovery; **Wanderer** favors exploration with uneven wildlife; **Immersive** follows plausible ecology; **Outcast** faces hostile patrols and a dangerous Zone. Exact changes and source references: `docs/FACTORY-PRESETS.md` and `tools/factory_preset_vibe_2026_11_18.json` in the repository. Locally edited profiles never get overwritten by a stock update.

## 2026-11-17 — CURRENT: thematic tuning of the newest controls

The controls added after the last factory pass (HUMAN TACTICS / HUMAN AWARENESS, MUTANT AGGRESSION, ARTIFACT HUNTING, STASH SMART LOOT, NPC SMART LOOT, REMOVE ARMORS / LOOSE ARTIFACTS, Army Medkit in medical boxes, HEAL TIME, weapon/armor weight) and the TRADER STOCK / RARE GEAR sidecars now carry role values. Source of truth: `tools/factory_preset_thematic_2026_11_17.json` (absent ids = reference-difficulty vanilla); gate: `tools/audit_factory_preset_coverage.py`.

| Role | Human tactics · accuracy | Awareness (sight · hearing · memory · fog/rain/storm) | Mutants (attack · ability · special) | Other |
|---|---|---|---|---|
| Tactical | 1.5/1.5/1.5/1.25/1.5 · 1.25 | 1.15 · 1.15 · 1.5 | — | smart .5/.75, heal 2–3 s |
| Mercenary | 1.25 all · 1.1 | 1.1 · 1.1 · 1.25 | — | smart .5/.8, RARE GEAR 3% |
| Hardcore | Master 2×, camper 1.5 · 1.15 | 1.2 · 1.2 · 1.5 · .75/.75/.65 | Master 2× | artifacts .8/.75, smart 0/.6 no grenades, Army Medkit .5×, heal 3–4 s, weight 1.1×, LOOSE ARTIFACTS ON, shopkeeper armor 75% |
| Hardcore+ | 2.5 all, camper 2 · 1.3 | 1.35 · 1.35 · 2 · .8/.8/.7 | 2.5 | artifacts .6/.5, stash + NPC smart loot OFF, REMOVE ARMORS + LOOSE ARTIFACTS ON, Army Medkit .25×, heal 5–6 s, weight 1.15×, armor/artifacts 50% and ammo 75% at traders |
| Immersive | — | 1.1 · 1.1 · 1.5 · .6/.6/.5 | — | smart .5/.8, heal 3–4 s |
| Smuggler | — | .85 · .85 · .75 · .6/.55/.45 | — | artifacts 1.2/1.25, smart .5/.75, weapon weight .9×, RARE GEAR 5% |
| Outcast | flank/push 1.25 · 1.1 | 1.1 · — · 1.5 | 1.25 | artifacts .8/1, smart 0/.5, REMOVE ARMORS ON, Army Medkit .5×, heal 3–4 s, shopkeeper weapons/armor 50% |
| Scavenger | — | .9 · .9 | — | RARE GEAR 3% |
| Mutant Hunter | — | — | 1.5 · 1.25 · 1.5 | smart .5/.8 |
| Wanderer | — | fog .65 | 1.25 | artifacts 1.2/1, smart .75/1, weight .85× |
| Field Medic | — | — | — | Army Medkit 1.5× |
| Anomaly Runner | — | — | — | artifacts 1.5/1.5, smart .75/1 |

SUPPLY REDUCTION (stash and corpse) stays 0 everywhere: scarcity is already set by the odds cells, boxes and loose loot, and would stack. Artifacts per spawn stay 1. `PresetDirectoryService.PreThematicFactoryBlobs` upgrades byte-identical stock copies; edited presets stay untouched.

## 2026-11-13 — Trader Sells factory preset extension

All 12 factory profiles now have **359 catalog entries**: the original 288, 40 independent Trader Buys cells, and 31 independent Trader Sells cells. The new seller cells are all ON/neutral, so **existing merchant stock remains unchanged** unless a player explicitly turns one OFF. No per-role merchant-category customization is introduced by default; reset and older preset import preserve the same vanilla behavior. See `docs/generators/TRADER-SELLS-IMPLEMENTATION-2026-11-13.md`.

## 2026-11-13 — Trader Buys matrix / factory profile source coverage

The 12 shipped profiles each contain **328 source IDs** (the historical 288 + 40 new `economy.traderBuys.*` boolean values). All new buyer cells are neutral and preserve each merchant's original buy limitations. The 2026-10-19 49-dimension preset tuning matrix remains a historical subset, not an instruction to limit full catalog coverage. See [`docs/generators/TRADER-BUYS-IMPLEMENTATION-2026-11-13.md`](../../../docs/generators/TRADER-BUYS-IMPLEMENTATION-2026-11-13.md).

## 2026-10-20 — RC candidate cleanup: diagnostic profile retired from app

The **RC - CFG Signal** diagnostic is no longer shipped, embedded or auto-created by the application. The preset picker contains the **12 official factory roles** plus any unrelated user profiles. During the first run after updating, the exact byte-for-byte stock diagnostic file is deleted. A user-edited diagnostic file is **moved without overwriting** into `Presets/Archived/` (with a numbered name if necessary), so it disappears from the picker without losing user changes. The 13-signal CFG contract remains in `tests/RCSignalPatchContract/Fixtures/RC-CFG-Signal.json`, embedded **only in the test assembly**, not in the published EXE. This is release-candidate cleanup, **not** proof of a passing post-change build, Wine UI test, game-load test or in-game effects.

# True Custom Difficulty — Factory Presets

### 2026-10-19 — HISTORICAL 287-source role coverage (supersedes earlier factory snapshots)

The 12 official profiles still carry **all 287 source-backed parameter IDs** (3,444 serialized entries); **49 distinct real controls** were rebalanced in **445 actual value changes** versus the immediately preceding shipped stock profiles. Source: `tools/factory_profile_role_coverage_2026_10_19.json`, gate: `python3 tools/audit_factory_profile_role_coverage.py`. The earlier 248-ID tables below are HISTORICAL, not current numerical profile values. The RC CFG Signal diagnostic is retired from the application as of 2026-10-20; its writer fixture is test-only.

This pass tunes Bread/Sausage/Canned Food/Condensed Milk relief as actual HungerPoints removed; Hunger, Fatigue and Bleeding thresholds; Stamina exhaustion/low-recovery sources; three active Basic stash-category priorities; Medical priority, native Chance and MIN/MAX; Standard/Rare per-category source Chance; and Basic grenade quantity. **Chance scales per-entry authored odds, not a whole-stash guaranteed drop.** Priority changes source preference; MIN/MAX set authored floor/cap, not guaranteed exact counts. The already-curated world abundance, NPC resources, trader costs, overall hunger growth, HP healing and weapon economics remain intact. Do not adjust retired global stash Weight sources or integer-no-op A-Life dimensions to increase changed counts artificially.

**Extra Stash Gear (ON)** for Anomaly Runner, Mercenary, Mutant Hunter, Scavenger and Smuggler uses role-specific weapon/armor/artifact/attachment priorities and limited **8–12% eligible stash coverage** with **20–30% bonus candidate Chance**. To respect the live mutual-exclusion contract, **Shuffle Weapons is OFF** in precisely those five roles. Other seven roles retain Shuffle Weapons ON and Extra Stash Gear OFF. Dormant World Weapon Density is intentionally preserved for later manual toggling. No protected or quest stash entry list, source eligibility, original CFG writer, UI control catalog or game difficulty reference was changed.

`PresetDirectoryService.PreRoleCoverageFactoryBlobs` recognizes exact Git blob identities of the previous pristine 287-ID factory JSON files; startup migrates only byte-identical official copies, never modified factory-named or custom presets. Profiles remain balance hypotheses awaiting actual Windows/Wine and STALKER 2 in-game verification. The old 248-control rationale ledger stays available for provenance but is not the newest role value authority.


### 2026-10-15 — Historical diagnostic RC CFG Signal preset (RETIRED)

Historical context: the application previously auto-seeded a separate 13-setting extreme CFG diagnostic. Since 2026-10-20 the profile is absent from published builds and the preset picker; equivalent inputs remain a **test-only fixture** for the production writer contract. The archived A/B and gameplay test procedure remains in `docs/RC-CFG-SIGNAL-TEST.md`. None of the twelve official factory roles is modified by this removal.


**2026-10-15 — Canonical A-Life group-size profile mapping:** All 12 official factory roles retain 248 native sources and identical true human/mutant integer group caps. Only 39 source multipliers are replaced with the editor's canonical effective stops, across 216 unchanged group-size source outcomes. The per-role before/after matrix is `tools/factory_preset_alife_effective_mapping.json`; the native source ledger, role matrix, docs, and 12-file pristine migration hashes are synchronized. Modified or custom preset files are never overwritten. Local .NET/Wine/in-game verification remains pending.


**2026-10-15 — Final CFG-to-writer audit:** 12 × 248 source entries are preserved. **108 source-inert integer A-Life multipliers** were reset to real neutral 1×; their previous fractional values did not modify any `MaxCount` and could make the production writer reject the preset. Authored values, full per-source decisions and their source confidence levels are synchronized in `tools/factory_preset_full_source_audit.json`. The `PreFinalCfgAuditFactoryBlobs` migration only refreshes byte-identical old stock, never customized presets. [Full CFG report](../../../docs/FINAL-CFG-MAPPING-AUDIT-2026-10-15.md). No .NET/Wine/game execution is claimed from this static pass.

**2026-10-15 full-source audit:** 248 CFG-backed controls in each of 12 role profiles, **2,976 independently documented setting decisions** in `tools/factory_preset_full_source_audit.json`, source-normalized numeric values, differentiated major mutant HP classes and no unintended zero rare trophy chance. Existing consumable/editor overrides and slower hunger are preserved; `PreFullDeepAuditFactoryBlobs` upgrades only exact-byte stock files. This snapshot is not an in-game verified difficulty rating. Full report: `docs/FACTORY-PROFILE-FULL-AUDIT-2026-10-15.md`.

**2026-10-15 consumable cadence update:** All twelve stock profiles enable the serialized duration override, use slower hunger growth (0.007–0.014 points/s) and get longer, role-specific Water, Energy Drink, Vinca, Hercules and Psi Block effects. Field Medic alone additionally enables the medical-limit override for medkit bleeding treatment. All 248 native CFG controls remain independent; exact-byte pristine old factory files upgrade but user-edited/custom presets stay untouched. Source-of-truth: `tools/factory_preset_consumable_balance.json`. Publish/Wine/in-game effects remain unverified.

**2026-10-15 factory role deep rebalance:** 12 full 248-ID profiles, 78 audited source controls, 702 changed values. Strong profession identities cover combat, medical supplies, traversal, artifact/trophy economies, world scarcity, repair/wear and hazard exposure. `tools/factory_preset_role_rebalance.json` is the reproducible per-role delta matrix, with the full rationale in `docs/FACTORY-PROFILE-DEEP-AUDIT-2026-10-15.md`. Exact-byte prior factory presets auto-upgrade without replacing user-edited files; user-created profiles are safe. Build/Wine and real gameplay checks are pending.

### 2026-10-15 — 248-source factory presets and exact stock upgrade (CURRENT)

The two independent Water strength sources are both present in all **twelve shipped factory presets**: `survival.waterStaminaEffectStrength` (WaterStamina2 +25% Stamina type) and `survival.waterStaminaCostReduction` (WaterStaminaPerAction1 −10% SPDrain). Each new cost-cut entry inherits that factory profile's **previous shared Water strength** so the pre-split gameplay setting stays equivalent. The source catalog has **248** independent entries per factory profile, versus the previous 247. The existing role-specific 46-source scarcity balance values, other drink settings, durations, difficulty references and raw writer routes are untouched. `PresetDirectoryService` recognizes exactly the twelve pristine previously-shipped 247-source JSON blob hashes; it upgrades only those byte-identical stock files and never overwrites user-edited presets. User presets without the new cost key continue to load via the existing in-memory Water split migration.

## Current scarcity-first balance — 2026-10-14

The twelve role presets deliberately reduce vanilla's excess supplies through real loot categories, NPC/stash/trader availability, limited medical healing, sleep recovery and coherent economy/repair costs. Food never heals HP in these factory profiles; extra corpse smart-loot bonuses are OFF. **Current 2026-11-18 correction:** Field Medic alone retains a 10 HP bandage heal; Scavenger and every other role use bandages only for bleeding control. The old two-role exception is superseded. The full source-backed tuning matrix lives in `tools/factory_preset_scarcity_balance.json`, described in `docs/FACTORY-PRESETS.md`. Previously shipped byte-identical factory JSON files automatically upgrade; edited/user presets stay untouched. This is preset data, not a new UI/CFG setting.

The application ships with twelve custom factory presets:

1. Anomaly Runner
2. Field Medic
3. Hardcore
4. Hardcore+
5. Immersive
6. Mercenary
7. Mutant Hunter
8. Outcast
9. Scavenger
10. Smuggler
11. Tactical
12. Wanderer

These presets replace the old Novice / Stalker / Veteran / Master preset files.

The game's vanilla difficulty selection is still the underlying reference model.
Each custom preset keeps its own `referenceDifficulty` internally and applies its
custom values onto that vanilla baseline.

Medical realism rules in the hard presets:
- Hardcore: Bandage Healing = 0; Food Restores Health = OFF
- Hardcore+: Bandage Healing = 0; Food Restores Health = OFF
- Mutant Hunter: Bandage Healing = 0; Food Restores Health = OFF
- Scavenger: Food Restores Health = OFF; Bandage Healing = 0 HP (current policy)

The Food Restores Health toggle only affects ordinary Bread, Fresh Bread,
Canned Food and Sausage. Weird Kettle alternative effects are intentionally untouched.

Rebuilt playstyle descriptions and verified 247-entry current catalogue coverage are maintained in `docs/FACTORY-PRESETS.md`. Factory presets are curated starting points; loading one retains the usual Base difficulty and CFG writer behavior.


## Factory profile upgrade (2026-10-09)

When the executable starts, it replaces a previously shipped factory preset **only if its complete local file still exactly matches the prior official factory JSON**. User-edited factory files, even those still using a factory filename, are preserved; custom preset filenames are never overwritten. Missing factory files are seeded normally. This is an intentional one-generation upgrade for the seven role-first profiles, not a universal forced reset. To adopt the new official balancing if an existing factory file was customized, save the customization under a separate name and remove the old factory-named file before restarting the application.


New role-focused presets:
- **Mercenary** (Veteran base): contract warrior, mobile and well equipped, profitable but dangerous gunfights.
- **Wanderer** (Stalker base): independent long-distance explorer, stamina and traversal, hazards and artifact value.
- **Outcast** (Veteran base): marginal survivor, scarce medicine and ammunition, expensive repairs and risky encounters.

All three include the full 201-value source mapping. The factory list now has ten profiles. Existing user presets and any personalized files remain untouched.


## Alphabetical factory presets — 2026-10-09

1. Anomaly Runner
2. Field Medic
3. Hardcore
4. Hardcore+
5. Immersive
6. Mercenary
7. Mutant Hunter
8. Outcast
9. Scavenger
10. Smuggler
11. Tactical
12. Wanderer

**Field Medic** (Stalker baseline): wound stabilisation, medicine, bleeding removal and sustained rescue expeditions; modest firepower.

**Smuggler** (Veteran baseline): black-market expeditions for valuable artifacts and trophies, fast retreats, gear wear and expensive supply chains.

Both new factory files contain all 201 existing preset keys, are embedded in the executable and only seeded when absent. Existing customized presets remain untouched.

The twelve role presets each include 219 CFG-backed values, now including 18 A-Life Director group-size settings (4 human rank + 14 mutant species). Previously shipped untouched factory JSONs are upgraded on launch; custom files are preserved.

## 2026-10-10 — independent Water / Energy short-duration keys

Every stock preset now includes `survival.waterRegenDuration = 5s`, `survival.energyFullCostDuration = 5s`, and `survival.energyPartialCostDuration = 15s`. Main drink-duration multipliers and these three real-seconds sliders are independent but constrained to actual source duration. The factory migration upgrades only byte-for-byte stock JSONs; user modifications are not overwritten. Loading a pre-change custom preset without the three fields derives the former short durations from its old main multiplier, clamped to the new vanilla floor and live main ceiling. New saves write the three values explicitly.

## Balance direction — immersion over vanilla abundance

Vanilla S.T.A.L.K.E.R. 2 provides plentiful loot and supplies. All factory presets, including Immersive, should be evaluated against the full acquisition/spending loop rather than preserving this generous baseline as the goal. Progression and scarcity must be role-specific, meaningful and playable, without artificial bullet sponges or unverified CFG interpretations. This is a design rule for future numerical rebalance, not a claim that all existing values have been re-audited. See `docs/FACTORY-PRESETS.md`, “Abundance-aware, immersion-first balance policy”.

## 2026-10-14 — Fully tuned current catalog

All 12 shipped profile files now include **247 parameter IDs** (34 more than the previous 213) with playstyle-specific tuning of the new controls and three existing child drink durations. Full tuning and validation contract: `docs/FACTORY-PRESETS.md` and `tools/factory_preset_expansion.json`. Previously installed, byte-for-byte official factory files upgrade automatically; edited or custom JSONs are never overwritten. All three short drink effects remain bound by their Water / Energy parent duration. Hidden, unverified source multipliers remain neutral.


**2026-11-18 — LAIR POPULATION:** every profile stores HUMAN CAMPS / MUTANT NESTS (`alife.lairPopulation.human` / `.mutant`). The values are Hardcore+ 1.5 / 1.4, Hardcore 1.25 / 1.15, Mutant Hunter 1 / 1.3, Mercenary and Tactical 1.25 / 1, Outcast 1.15 / 1.1, Anomaly Runner 0.75 / 0.85, Scavenger 0.75 / 1, Wanderer 0.85 / 1; the others stay at 1×. Every non-1 value changes real lair caps (`tools/audit_lair_population.py`). Stock files upgrade only when byte-identical.

**2026-11-18 — LAIR REFILL SPEED:** every profile stores `alife.lairRefillSpeed`. The values are Hardcore+ 1.5, Hardcore and Mutant Hunter 1.25, Mercenary and Tactical 1.15, Outcast 1.1, Anomaly Runner and Scavenger 0.85, Wanderer 0.75; the others stay at 1×.

**2026-11-18 — REFILL SPEED → LAIR RESPAWN TIME:** profiles now store `alife.lairRespawnTime` (higher = longer). The values are Hardcore+ 0.65, Hardcore and Mutant Hunter 0.8, Mercenary and Tactical 0.85, Outcast 0.9, Anomaly Runner and Scavenger 1.2, Wanderer 1.35; the others stay at 1×.

**2026-11-18 — ZONE WEATHER + TRADER RESTOCK:** every profile stores EMISSIONS, STORMS, EMISSION WARNING and RESTOCK EVERY. The non-vanilla values are Hardcore+ 1.5 / 1.5 / 40 s / 16 h, Hardcore 50 s / 12 h, Anomaly Runner emissions 1.25, Immersive storms 1.25, Wanderer emissions 1.15 and warning 75 s, Tactical storms 1.15, Scavenger 16 h, Outcast 12 h, Smuggler 6 h. Everything else follows the reference difficulty.

**2026-11-18 — SUMMON RATE:** every profile stores SUMMON RATE (Pseudodog phantoms, Bayun clones, Deer blind dogs). Non-vanilla: Hardcore+ and Mutant Hunter 1.5×, Outcast and Wanderer 1.25×. Pseudodog ABILITIES is its howl; stock Hardcore stores it at 1×.

**2026-11-18 — Mutant move knobs:** SUMMON RATE is retired. Every profile stores one knob per mutant move (68) and Deer ABILITIES, all 1× except the summon knobs: Hardcore+ and Mutant Hunter 1.5×, Outcast and Wanderer 1.25× (Pseudodog phantoms, Bayun clones, Deer and Controller dogs).

**2026-11-18 — Attack-only mutant knobs:** roars, growls, howls, dodges, teleports and shields have no control any more and stay vanilla. Every profile stores 54 attack knobs; Hardcore stores Bayun and Bloodsucker ABILITIES at 1×.

**2026-11-18 — No ABILITIES sliders:** each ability knob holds its own value (the old slider was folded in). 466 controls per profile.

**2026-11-18 — No mutant group sliders:** every attack and ability is its own knob (the old ATTACKS / ABILITIES slider values were folded in). 452 controls per profile.
