# Built-mod output audit — 2026-12-21

Input: the user's built `zzzzz_TrueCustomDifficulty_Melancholy` (profile `Melancholy.json`,
tool 0.9.27.0, DLC1 present) compared against the decoded 2.1 base + DLC1 CFG dump.
Tool: `tools/audit_built_mod_against_dump.py <unpacked>/Stalker2/Content/GameLite <dump>`.
It resolves vanilla `refkey`/`refurl` inheritance and checks every BPatch path, key,
SID reference, removal and value in every staged patch file (10,157 files, of which
10,136 are per-actor `WorldMap_WP` removals).

## Findings and fixes

| # | Finding | Effect in game | Fix |
|---|---|---|---|
| 1 | **2,770 SpawnActor redirects wrote `ItemGeneratorSettings/[n]/PrototypeSID`.** Vanilla has the generator only at `ItemGeneratorSettings/[n]/ItemGenerators/[m]/PrototypeSID` (9,823 base + 946 DLC1 references, no other shape). | Every DIRECT/RANK container stash redirect (Cheap 973, Medium 237, Expensive 143 rows) and every destructible ammo (1,235) / grenade (182) crate redirect was a no-op: those containers kept vanilla content and ignored Supply Reduction, Blue Box Reduction, stash mix and crate quantity sliders. Only location-wrapper stashes (`ItemGenerator.[0].PossibleItems.[0]`) were affected by TCD. | All five manifests rewritten from the dump to `ItemGeneratorSettings.[n].ItemGenerators.[m]` (every row resolved to exactly one match; 2 rows use `[1]`). DLC CheapNoFresh actor writer fixed the same way. Loaders now throw on any other SpawnActor path (`RequireNativeActorGeneratorPath`). New `tools/audit_spawn_actor_redirect_paths.py` checks every row against the dump (before: 2,773 failures, after: 0). |
| 2 | **Three Cabin stash wrappers BPatched by SID instead of struct key.** Vanilla key `LesserZone_Cabin_StashGenerator1_…` has `SID = LesserZone_Cabin _StashGenerator1_…` (space). The Cheap manifest used the SID, producing a header with a space. | Redirect for Cabin stashes 1–3 did not reach the struct; the header is not a valid key. | Manifest uses the struct key (same as the Cabin medkit writer). `PatchDocument` now refuses any BPatch root containing whitespace. |
| 3 | **22 unique `*_Player_WS` weapons only inherit `DurabilityDamagePerShot`** from a patched parent (Lummox, Combatant, Whip, Lynx, Gauss Scar, Texas, Cavalier, Predator, Sledgehammer, …). | The 2026-12-21 Boiler House test proved a TCD clone with `refurl=…;refkey=X` reads X from the base file, not the patched X. Whether a vanilla refkey child sees a parent BPatch is the same open question, so these uniques may have kept vanilla wear. | Each now has its own `scaleNonZero` edit with its inherited source value (identical result if inheritance does propagate). Wear inventory 53 → 75 (64 base + 11 DLC1). |
| 4 | **833 actors both removed and BPatched.** Crate removal deletes an actor (`WorldMap_WP/<id>.cfg : removenode`) while the destructible redirect BPatches the same actor in `SpawnActorPrototypes.cfg`. | A BPatch on a deleted root. Harmless while the redirect path was dead (#1); after #1 it would target a missing root. | `DropBpatchesOnRemovedActors` runs before files are written and removes BPatch roots of every actor that a removal file deletes. Contract test `VerifyRemovedActorsCarryNoBpatch`. |
| 5 | 93 TCD clones did not see TCD BPatches on the root they inherit from (Attachment Shuffle stashes incl. 3 blue boxes, medic Trader Sells). | — | Already fixed in `88e18f24` (`PropagateEditsIntoInheritingClones`). |

## Checked and fine

- No dangling SID references once mod pools (installed Knives/Backpacks/AR Goggles/Repair/ZoneWatch PAKs) are counted; comma lists in `StashPrototypeSID` resolve to TCD stash prototypes.
- No new root shadows a vanilla SID, no missing `refkey` target, no duplicate new roots.
- No `Chance` outside 0–1, no negative `Weight`, no `MinCount > MaxCount`.
- `TradeGenerators/[n].ArmorSellMinDurability / WeaponSellMinDurability` are real fields (47 vanilla uses) even where a trader does not set them.
- `CorpseSmartLoot =` on `Stalker` equals vanilla (inherited from `Empty`).
- Mod branches (`KnivesPack`, `Backpacks`, `RepairKits`, `ArGoggles`, `ZST_*`) exist only with those mods installed; TCD writes them only when the mod's PAK files are installed (matched by name; the hash check was removed on 2026-12-22).
- `GeneralZombie_*` inherit from patched `GeneralNPC_*`; zombie loot is intentionally not a TCD domain (see `generators/ZOMBIE-LOADOUTS-AUDIT.md`). Emission `[1]`–`[4]` are scripted quest emissions with their own stages.

## Gameplay consequence of fix #1

With a strong Supply Reduction (e.g. Melancholy 80%) up to 563 more stash actors (minus protected quest stashes) and
1,417 ammo/grenade crate actors now actually use TCD content. Stashes and crates will feel
clearly poorer than in earlier builds; that is the configured value finally applying,
not a new reduction.

## Still open (in-game)

- BPatch identity for top-level keys that differ from their SID (`FastTravelPrototypes [1]…[14]`,
  `EmissionPrototypes [0]`) is by key in TCD. A fast-travel guide price ×1.3 (Melancholy) seen in
  game confirms key-based matching for those files.
- Runtime refkey propagation of parent BPatches to vanilla children is still unproven; TCD now
  avoids relying on it for wear.

## Packing check: are unchanged values written? (2026-12-22 build)

Tool: `tools/audit_built_mod_noop_edits.py`. The writer works from "modified versus
reference difficulty" (`IsValueModifiedFromReference`), so a slider left at its
reference value produces no CFG line. Melancholy build (Master reference):

- 5,983 assignments in BPatch roots: 5,634 change a vanilla value, 265 add list
  entries / mod branches / real optional fields, **84 equal vanilla**.
- No change smaller than 0.5 % (no float-formatting drift).
- 415 new TCD roots, none unreferenced.

The 84 equal-vanilla lines, all intentional or harmless:

| Lines | Source | Why |
|---:|---|---|
| 77 | Blueprint Shuffle `Stash_Blueprint_*` | `Chance = 1` restated next to the swapped `ItemPrototypeSID` (the swap itself is a real change). |
| 4 | `Stalker/EnvironmentDifficulty/AdditionalMechanicsEffects [0..3]` | The list is replaced as a whole; Master Effect Modifier OFF removes `[4]`. A real change, the kept elements just match. |
| 2 | `BaseDurability` on `Gun_SkifGun_HG`, `GunPM_PDA_Tutorial_HG` | `preserveSource`: pins story weapons to vanilla so a parent edit cannot leak in. |
| 1 | `Stalker/EconomyDifficulty.CorpseSmartLoot =` | NPC Smart Loot OFF on a difficulty whose native package list is already empty. **Removed**: the writer now records the toggle without emitting the line when the reference list is empty. |

Also by design: World Attachment Shuffle clones every physical generator slot even
when the shuffle hands a slot its own vanilla attachment (6 of 55 clones in this
build). Blue Box fixed items and Extra Stash Gear decide slot ownership from the
toggle, not from the random result, so those clones stay.
