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

