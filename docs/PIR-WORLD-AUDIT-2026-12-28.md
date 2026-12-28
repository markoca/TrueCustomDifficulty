# Project Itemization Reborn (PIR) — world placement and generator audit, 2026-12-28

Source: the user's current PIR install, 12 PAKs in 6 packs (Main, ItemGenerators, StashRework, FactionPatches, Detectors, VanillaConsumables; NC + OC each). All CFGs were decoded (PAK index + Oodle). Extends audit 006 in `MOD-AUDIT.md`, which covered only Main + ItemGenerators. Figures are source counts, not observed spawn rates. Compared against the 2.1 dump and the user's built Melancholy mod.

## 1. How PIR puts items into the world

| Route | What PIR does | Count | Source |
|---|---|---:|---|
| **Breakable ammo boxes** (`D_WoodenAmmoCrate_01`) | Same vanilla generators; **669 boxes set `SpawnOnStart = false`** (removed), 382 kept | 1,051 | StashRework OC `SpawnActorPrototypes/WorldMap_WP/Ammo_Boxes/<SID>.cfg` |
| **Breakable food/drink boxes** (`D_WoodenDSPCrate_*`) | Rank variants collapsed to `DestructibleStash_Food_Drink`; **862 removed**, 280 kept | 1,143 | `FoodDrink_Boxes/` |
| **Breakable medical boxes** (`D_MetallCrate_01`) | Rank variants collapsed to `DestructibleStash_Med`; **458 removed**, 180 kept | 638 | `Medical_Boxes/` |
| **Breakable misc crates** (`D_WoodenBox_01..04`) | Vanilla: empty (no generator). PIR: **`PIR_DestructableMiscPool`** (junk/parts, Junk category, per-item Chance 0.02–0.04) on all, all spawn | 2,365 | `Misc_Crates/` |
| **Stashes** (backpacks, bags, safes, blue boxes) | `ItemGeneratorSettings` replaced by **`PIR_StashEmpty`**, `StashPrototypeSID` cleared (701), new `ClueVariablePrototypeSID`, 717 set `SpawnOnStart = false` | 887 | `Stashes/` |
| **Stash clue quests** | 57 quests pick a random stash per region and rank (Random nodes), **Spawn** the actor and fill it with **GiveCache** using the stash's vanilla generator (`GamePass_Stash_ItemGenerator_Cheap` 283, `…_Common_Var1` 33, `…_Rare` 23, unique stash generators) | 718 Spawn, 907 GiveCache | StashRework NC `QuestNodePrototypes/Stashes_*` |
| Stash clue items | `PIR_StashClues_Loot` / `_Trade` branches on NPC loot and trader roots; vanilla clue generation off (`ShouldGenerateStashClues` on 217 NPC prototypes); `CorpseClueStashPrototypes` chances changed (24) | — | StashRework OC |
| **Loose loot** (PackOfItems groups) | 12 groups (`Medkits`, `Stimulator`, `Drink`, `Food`, `Bandage`, `AntiRad`, 6 `Cabinet_*`) get a full `{bskipref}` item list with PIR parts/misc items added (weights ~0.03 each) | 12 groups | ItemGenerators OC `PackOfItemsGroupPrototypes` |
| Loose unique items | 7 placed items swapped (e.g. SEVA_Dolg → Battle_Dolg, Kharod → PKP, NVG Gen3 → Gen2) | 7 | ItemGenerators OC `SpawnActorPrototypes` |
| New loose items | 21 `PIR_msc_MoneyBriefcase` actors | 21 | ItemGenerators NC |

## 2. Generator patches

| Family | Shape | Roots |
|---|---|---:|
| Destructible box generators (`DestructibleStash_*`) | vanilla `[0]` **replaced** by PIR `*_Vanilla` sub-pools + named `PIR_Items_Core` / `PIR_Items_Var` / `PIR_Items_Misc`; Ammo SNG/NATO `[0]` replaced by per-caliber PIR sub-generators | 23 |
| Human NPC loot (`GeneralNPC_*`, `GuardNPC_*`, faction) | named `PIR_Items_Core`, `PIR_Items_StashClues`, `PIR_Items_Patches` (faction patches); consumables branch `[n]` **replaced** by faction pools (`Bandit_Consumables_CloseCombat` …) | ~110 |
| Zombies | `[n]{bpatch}` edits → `PIR_ConsumableFoodPool_Zombies` | 50 |
| Mutant loot | 12 new roots, 17 `[n]` replaced, 14 named branches | 26 |
| Traders / medics / bartenders | named `PIR_Items_Core`, `PIR_Items_Detectors`, `PIR_Items_NightVision`, `PIR_Items_Extra`; several `[n]` replaced (bartenders 16, medics 19, traders 4); `TradePrototypes` edits on 4 | ~60 |
| GamePass stash generators | `[0..3]` replaced + 30 named per-caliber ammo branches; `Common_Var2` re-pointed to `Common_Var1` | 4 |
| Quest item generators | 619 named `PIR_Items_Patches` (faction patches) | — |

PIR new content: 152 item prototypes, ~430 generator roots.

## 3. Conflicts with TCD (user's built mod)

TCD loads after PIR (`zzzzz_`), so where both write the same path, TCD wins.

1. **Stashes: TCD undoes the stash rework.** On 886 of PIR's 887 stash actors TCD writes `ItemGeneratorSettings/[0..3]/…/PrototypeSID` (TCD stash / blue-box clones) and/or `StashPrototypeSID` (Smart Loot). PIR leaves only `[0] = PIR_StashEmpty`, so TCD's `[1]..[3]` become new entries without `PlayerRank`, and `[0]` goes back to a full TCD stash. Result: stashes are filled by TCD **and** by PIR's GiveCache (double loot), and smart stash is re-enabled.
2. **GiveCache bypasses TCD stash controls.** PIR fills stashes from the *native* `GamePass_Stash_*` and unique generators; TCD's stash mixer / reduction work on TCD clones, so they do not reach PIR-filled stashes.
3. **Destructible box mixers hit PIR's replaced branches.** 14 `DestructibleStash_*` roots: TCD sets `PossibleItems/[n]/Chance` on `[0]`, which PIR replaced with Weight-based sub-generators (e.g. `Food_Drink_Experienced [0]` gets Chance 0.3 on PIR's `*_Vanilla` pools). TCD's food/drink/medical/ammo box mixes are built for the vanilla shape.
4. **NPC consumables: TCD replaces PIR's faction pools.** 18 NPC roots: TCD redirects consumables `[n]` to `TCD_GeneralNPC_Consumables_*` (vanilla clone), dropping PIR's faction pools there (`Bandit_Consumables_CloseCombat` …).
5. **Mutant loot**: 5 roots where TCD's mutant part chances edit `[n]` that PIR replaced.
6. **Trader Sells clones**: PIR's trader branches and replaced `[n]` are lost on redirected traders (same cause as the other mods; PIR is not in `mod-generator-branches.json`).
7. **Box removal stacks**: TCD's crate removal removes a random share of the same actors PIR already disabled (~64% of ammo/food/medical boxes).
8. **MOD ITEMS WORLD / CORPSE**: PIR is blocked, so its items are not scaled by those sliders.

## 4. Mapping onto the MOD ITEMS controls (proposal)

| PIR route | Control | Method |
|---|---|---|
| Named PIR branches on corpse roots (`PIR_Items_Core`, `PIR_Items_Patches`, `PIR_Items_StashClues`) | MOD ITEMS **CORPSE** | scale branch `Chance` / remove at 100%, like the other mods |
| Named PIR branches on destructible + GamePass roots, misc-crate pool | MOD ITEMS **WORLD** | scale branch `Chance`; misc crates: scale `PIR_DestructableMiscPool` item chances |
| PackOfItems groups | MOD ITEMS **WORLD** | scale the weights of PIR item leaves only (vanilla leaves untouched) |
| Trader branches | (no control) | carry into TS clones via the manifest |
| Replaced vanilla `[n]` (box mixes, NPC consumables, mutant parts, stash `[0..3]`) | — | TCD must **detect PIR and stand down** on those paths (or write PIR-aware) |
| Stash rework | **decision needed**: TCD stash controls vs PIR clue stashes | either keep PIR (TCD stops redirecting stash actors and the stash mixer works on the native GamePass generators) or keep TCD (TCD restores vanilla stash actors and PIR's quests only add) |

Runtime unverified.

## 5. Decision and first writer change (2026-12-28): TCD is in charge of stashes

User decision: **TCD commands the stashes; PIR adapts.**

`WritePirStashRestore` (`CfgPatchWriterService.PirStashRestore.cs`) runs when `ProjectItemizationReborn_StashRework_NC.pak` and `…_OC.pak` are in `~mods`. For all 887 PIR stash actors (base game) it writes, in TCD's `SpawnActorPrototypes` patch (loaded after PIR):
* the **complete vanilla `ItemGeneratorSettings`** (every rank entry with `PlayerRank`), replacing PIR's `[0] = PIR_StashEmpty`; TCD's own stash edits (clone redirects, blue box, gear coverage, relocation) are merged on top (`PatchNode.MergeEditsIntoFull`);
* vanilla `SpawnOnStart` (717 actors PIR turned off), `StashPrototypeSID` (701 PIR cleared) and `IsLootedOnDifficulties` (36), unless a TCD writer set that field;
* PIR's `ClueVariablePrototypeSID` is kept, so PIR's clue quests still lead to these stashes.

Actors TCD removed on purpose stay removed. Data: `Data/pir-stash-restore.json` from `tools/build_pir_stash_restore.py` (2.1 dump + decoded StashRework OC).

Known residue: a PIR clue quest's `GiveCache` still rolls the stash's native generator once when the clue is found (PIR's quest files live in the mod's own data and are not patched by TCD). Runtime check pending.

## 6. PIR under TCD's controls (2026-12-28)

User rule: **TCD scales PIR spawns, and whatever TCD removed stays removed.** `WritePirIntegration` (`CfgPatchWriterService.PirIntegration.cs`) replaces the old "PIR installed → set MOD ITEMS to 0%" build stop. Data: `Data/pir-generator-plan.json` from `tools/build_pir_generator_plan.py` (2.1 dump + decoded PIR packs). Each PIR pack is recognised by its OC PAK in `~mods` (ItemGenerators, Detectors, FactionPatches, StashRework).

| Part | What TCD writes |
|---|---|
| Vanilla shape under TCD edits | 102 native `ItemGenerator [n]` entries PIR replaces in full. Where TCD edits such an `[n]` (box mixes, NPC consumables redirect, mutant parts, …), TCD writes the resolved vanilla `[n]` in full with its edits merged on top. `[n]` TCD does not touch keep PIR's version; `[n]` TCD removed stay removed |
| MOD ITEMS WORLD | 47 PIR branches on box and GamePass stash roots; also re-created (scaled) in TCD stash production clones of those roots |
| MOD ITEMS CORPSE | 871 PIR branches on human / zombie / quest NPC and mutant loot roots; also in `TCD_<root>` full-template clones (e.g. NPC consumables redirects) |
| Scaling | branch rewritten in full: `Chance × (1 − removal)`; Weight-based branches become Chance-based with the same expected count (`keep × w / Σw` per leaf); 100% writes `removenode` for the branch |
| Loose loot (WORLD) | 3,126 PIR item leaves in the 12 native PackOfItems groups: `Weight × (1 − removal)`, 100% removes them; vanilla leaves untouched |
| Misc crates (WORLD) | a stable share (`removal`, SHA-256 order of the actor SID) of the 2,365 crates loses `PIR_DestructableMiscPool`: vanilla `ItemGeneratorSettings` back (133 had generators, the rest none) |
| Traders | 74 PIR trader branches are not scaled; carried into Trader Sells clones by `WriteModBranchesIntoRefClones` |

Never re-created: roots, `[n]`, actors or branches TCD removed (removal nodes are skipped). The 1,989 ammo / food / medical boxes PIR turned off are left as PIR set them.

Probe (Melancholy preset, MOD ITEMS world 90% / corpse 80%, all PIR packs): Food_Drink_Experienced `[0]` back to vanilla with TCD's 0.3 odds, PIR_Items_Core there Chance 0.1; faction patches 5/5 weight → Chance 0.1 each; Burer blood 0.3 → 0.06; PIR loose items 0.03 → 0.003; 2,129 misc crates without PIR pool; NPC consumables clones carry PIR_Items_Core at 0.2. Runtime unverified.

### 6.1 Faction patches always drop (2026-12-28)

User decision: PIR faction patches (`PIR_Items_Patches`, 729 branches on human and quest NPC loot roots) drop 100%, whatever else the corpse generates. They are a separate `faction` domain in the plan: never scaled by MOD ITEMS CORPSE (not even at 100%), and always written in full with PIR's odds (Chance 1.0, or one pick from the Loner/Neutral Weight list) plus `bAllowSameCategoryGeneration = true`, so another Junk drop on the same corpse cannot block them (12 of those roots have a vanilla Junk branch). Also carried in TCD clones of those roots. TCD's corpse controls (Corpse Scarcity, Smart Loot, Med Drops) do not touch these branches. Probe at WORLD/CORPSE 100%: 729 faction branches kept, 86 `PIR_Items_Core` corpse branches removed.

### 6.2 What PIR places in the world (answer, 2026-12-28)

* **No new breakable boxes.** All 6,084 box/stash actors PIR patches are vanilla actors. PIR fills the 2,365 vanilla misc crates (empty in vanilla) with its pool (under MOD ITEMS WORLD, §6) and turns 1,989 ammo / food / medical boxes off (left as is).
* **No new loose-loot points.** PIR changes the contents of 12 vanilla PackOfItems groups (under MOD ITEMS WORLD, §6) and swaps 7 placed vanilla items (TCD's loose removals / shuffles on those actors still win, they load later).
* **21 new money briefcases** (`PIR_msc_MoneyBriefcase`) are new actors in PIR's own mod data (`ModGameData/…/SpawnActorPrototypes/WorldMap_WP/PIR_SpecialItems`). TCD's actor patches target the base-game `WorldMap_WP` file, so they cannot be relied on to remove these; not handled.

## 7. Audit of the PIR support (2026-12-28, after §5–6.2)

Checked against the decoded PIR packs, the 2.1 dump and a WriterProbe build (Melancholy, all PIR packs).

**Holds**
* Weight → Chance conversion uses a shape vanilla already uses widely (2,492 Chance-based `SubItemGenerator` leaves, 504 Chance-based Junk leaves in the 2.1 dump).
* Each pack is detected separately; nothing is written without its PAK; startup warns when the set changes.
* Stash restore, faction patches, MOD ITEMS scaling, misc crates and loose loot write what §5–6.1 describe.

**Gaps**
1. **Trader stock rework lost on redirected traders.** 34 of PIR's 102 replaced `[n]` are trader / medic / bartender entries; every such root has a Trader Sells `TCD_TS_*` clone, which inherits the vanilla `[n]`. PIR's named trader branches are carried, its replaced entries are not.
2. **Four traders get a second PIR generator.** `TradePrototypes` `[*]` appends `Bartender_CementPlant_`, `Bartender_Zalesie_`, `CementPlantMedic_`, `ZalesieMedic_TradeItemGenerator` (PIR-owned roots) as an extra `TradeGenerators` entry. TCD only redirects `[0]`, so this extra stock bypasses Trader Sells.
3. **Stash clues still double-fill.** 85 `PIR_Items_StashClues` branches (75 corpse, 10 trader) still drop clues; finding one runs PIR's `GiveCache` into a stash TCD already fills.
4. **Zombie food.** 50 in-place `[n]{bpatch}` edits point zombie consumables at `PIR_ConsumableFoodPool_Zombies`; not under MOD ITEMS CORPSE.
5. **1,989 boxes PIR turned off** stay off; TCD's box removal sliders then act on the remaining third.
6. **21 money briefcases** (PIR's own actor file) not reachable.
7. **PackOfItems edits are by index** (`Items/[n]`), built from this PIR version. A PIR update that reorders those lists needs `tools/build_pir_generator_plan.py` re-run (no version check by design).

## 8. Fixes for §7 (2026-12-28, user decisions)

| §7 | Decision | Writer |
|---|---|---|
| 1 trader stock | fix | `WritePirTradersAndCacheRedirects`: PIR's 34 replaced trader `[n]` are copied into the Trader Sells clone of that root wherever the clone has no `[n]` of its own; entries TCD edits keep their vanilla base. |
| 2 four traders' second generator | fix | When TCD redirects that trader's `TradeGenerators/[0]`, PIR's appended `[1]` is `removenode` and its PIR branches (`PIR_Items_Core`) go into TCD's `[0]` clone, so the universal stock comes once, through Trader Sells. Not redirected → PIR's setup stays. |
| 3 stash filled once | fix (partial) | Each stash generator PIR's clue quests fill from (553 generators, 562 actor slots) moves its spawn actors to a `TCD_PIRC_<generator>` ref clone before clone propagation (TCD edits on the generator follow), then the native generator's `ItemGenerator` is emptied, so the clue's `GiveCache` adds nothing. **Not covered:** the three shared `GamePass_Stash_ItemGenerator_*` (342 other generators use them as sub-generators; 339 GiveCache nodes) and 6 generators missing from the 2.1 dump: those clue stashes still get PIR's extra roll. |
| 4 zombie food | keep PIR's while PIR is installed | none |
| 5 boxes PIR turned off | TCD leads | `pir-stash-restore.json` now also holds the 2,832 ammo / food / medical boxes: vanilla `SpawnOnStart` (1,989 back on) and vanilla `ItemGeneratorSettings` (rank entries PIR collapsed), TCD edits merged; TCD's own box removal then removes its share (removed actors drop their BPatch as before). Misc crates keep PIR's pool (MOD ITEMS WORLD). |
| 6 briefcases | leave | none |

Probe (Melancholy, all PIR packs): Bartender_CementPlant `[1] : removenode` and `PIR_Items_Core` in its `TCD_TS_*` clone; 553 `TCD_PIRC_*` clones, 534 actor slots repointed (rest removed by TCD), native generators emptied; no-mod build unchanged.

### 8.1 §7.7 PackOfItems by index → option C (2026-12-28)

* **Full lists:** the plan stores the complete item list of each of the 48 PackOfItems group / difficulty entries PIR extends (`packLists`). With any MOD ITEMS WORLD removal, TCD writes each `PackOfItemsSettings/[d]/Items` in full: vanilla leaves exactly as PIR lists them, PIR leaves with `Weight × (1 − removal)`, PIR leaves left out at 100%. No index is assumed, so no vanilla leaf can be hit by mistake. After a PIR update the list is the stored one until `tools/build_pir_generator_plan.py` is re-run.
* **Update notice:** `built-mods.json` now also stores each supported PAK's size (+ its `.ucas`). At startup a changed size is listed as `~ updated <pak>` with a note that TCD's data for that mod may be stale. Never blocks; not a version gate.
* Probe: 48 full `Items` lists, PIR parts at 0.003 (90%); at 100% no PIR leaf remains (184 vanilla leaves). Tracker: a changed ItemGenerators OC PAK is reported as updated.

