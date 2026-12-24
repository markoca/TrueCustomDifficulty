# ALL STASHES relocation — Attachment Shuffle / Blueprint Shuffle (2026-12-24)

Two dependent toggles under WORLD ITEM SPAWNS > SHUFFLE:

| Control | Parent (`requiresToggle`) | Vanilla |
|---|---|---|
| `loot.worldAttachmentShuffleAllStashes` — *All Stashes* | `loot.worldAttachmentShuffle` | OFF |
| `loot.blueprintShuffleAllStashes` — *All Stashes* | `loot.blueprintShuffle` | OFF |

With the child OFF, the parent works as before and items are shuffled only between their own audited spots. With the child ON, each audited item instance leaves its vanilla spot and moves into **one random ordinary stash of the same level**. If the parent is OFF, a stored child value is dormant.

## Level (rank awareness)

A stash's level is the native `ItemGeneratorSettings/[n]/PlayerRank` (N/E/V/M) of its rank branch.

- **Destinations** (`Data/stash-relocation-destinations.csv`): 820 ordinary stashes, 712 base (N 284 / E 185 / V 161 / M 82) and 108 DLC1 (all N). Each has exactly one rank branch `[0]` and a contiguous, fully authored `ItemGenerators` list. Excluded:
  - the protected base stashes;
  - every attachment and blueprint origin actor;
  - multi-rank (`A`) actors;
  - actors with empty generator slots.
- **Origins** take the native rank of their own branch: all 77 blueprints, and 59 of the 67 attachments. The other 8 attachments (7 loose pickups plus 1 multi-branch actor) take the most common destination rank of their community map region (`tools/data/stalker2-community-regions.json`); for DLC1 that is N.
- The attachment item itself still comes from the parent shuffle: same category, at most ±1 tier.
- Blueprints are **not** item-swapped in this mode. Each blueprint keeps its own `Stash_Blueprint_*` generator, so it can never change level.

## CFG

**Attachments** (60 generator entries + 7 direct pickups; 57 + 5 without DLC1):

- Generator origins keep the existing `TCD_Attach_*` clone and redirect. The audited entry is neutralised: chance entries get `Chance = 0`, and weighted entries get native `ItemPrototypeSID = Empty`.
- Direct pickups are removed with `removenode` actor files, using the same mechanism as the loose-loot removals.
- Each item gets a private `TCD_AttachMove_<nn>_<Item>` generator with this structure: `refkey=[0]`, `ItemGenerator/[0]` `Category = Attach`, and `PossibleItems/[0]` holding the item and its native chance. For a weighted origin, that chance is its share of the weighted roll.

**Blueprints** (77):

- The origin link is redirected to `TCD_BlueprintMoved_<Blueprint>`, a clone of the vanilla generator with `Chance = 0`.
- The vanilla `Stash_Blueprint_*` generator is linked into the destination stash.

**Destination link:** `ItemGeneratorSettings/[0]/ItemGenerators/[k]/PrototypeSID`, where `k` is the first free index after the authored list.

- Extra Stash Gear owns `[GeneratorCount]`. Relocation runs after it and takes the next free index (`PatchNode.HasChild`).
- Authored entries are never overwritten.

At most one relocated item goes into each stash, across both modes (`StashRelocationPlanner`). Every Build creates a fresh layout.

## Sources and tests

- `tools/build_stash_relocation_manifests.py <dump>` builds the three manifests from the 2.1 dump. Run it with `--check` to verify they are unchanged.
- `tests/LootWorldPlacementContract` → `RelocationCase(base/dlc)` checks:
  - origin neutralisation;
  - removals;
  - appended indices only;
  - one item per stash;
  - 77 blueprints, each at its own level;
  - the attachment level multiset.
- Status: `runtime_test_required`. An in-game check is still needed that appended stash links spawn their items.

## UI and profiles (2026-12-24 update)

- The rows are labelled **Into All Stashes**, with the subline *random stash, same rank*. The catalog rationale, logic and interaction texts explain the difference between swapping between the original spots and moving into stashes of the same rank.
- When the parent is OFF, the child is cleared, drawn unchecked and not clickable.
- All 12 factory profiles have both modes ON; both parent shuffles are already ON in every profile.

## Fix 2026-12-24: staged-file accounting

The 7 moved direct pickups (5 without DLC1) are standalone `removenode` actor files, not BPatch documents. In the first version they were missing from the writer's file count, so the build stopped with "CFG output accounting mismatch: N writer-counted files but N+7 physical staged CFG files". `StashRelocationPlanner.RemovalFiles` now counts them, and the final `fileCount` adds that number.

