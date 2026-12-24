# Loot writer overlap audit (2026-12-24)

The question was whether any two writers write the same final CFG field, so that one silently replaces the other.

## Method

`tests/WriterProbe` builds the **real** `CfgPatchWriterService` headless (net10.0, WPF stubbed) with an instrumented `PatchNode`. Every one of the following is logged together with the writer method that caused it:

- overwrite of a field another writer set (`OVERWRITE` / `SAME_VALUE`);
- replaced or cleared subtree (`REPLACED` / `CLEARED`);
- removenode over existing edits (`REMOVAL_OVER_EDITS`);
- edit under a removed node (`EDIT_UNDER_REMOVAL`);
- shape clash (`SHAPE`);
- re-referenced clone (`REREF`);
- bpatch root dropped by the removed-actor guard (`DROP_ROOT`).

The probe was run on:

- the 12 factory profiles (base + DLC1);
- the user's Melancholy presets;
- a stress pass with every loot/stash toggle ON (incl. ALL STASHES, Extra Gear, every removal) and every slider at max / mid.

Run it again with:

```
tests/WriterProbe/run.sh            # factory profiles
tests/WriterProbe/run.sh --stress   # every loot/stash control
tests/WriterProbe/run.sh my.json    # own presets
```

## Findings and fixes

1. **Blue Box Supply Reduction vs. stash medical tuning (fixed).** Azimuth Station (`Wild_Island_AzimuthStation_StashGenerator1_717745A8…`) is both a blue box and one of the six ordinary stashes with fixed medical entries (EcoMedkit, 3 Army Medkits, 3 Medkits, 5 Bandages). `WriteRegularStashDirectMedical` overwrote the Chance that `WriteBlueBoxFixedItems` had just reduced, so the blue-box reduction was lost on those four leaves. The medical writer now composes the two: its tuned Chance is multiplied by the blue-box remaining share, and it skips the leaf when the blue box removes it at 100%. The blue-box row filter is shared through `BlueBoxReducedFixedRows`. The remaining `OVERWRITE` events in the log are exactly this intended composite value.
2. **Immersive factory profile could not be built (fixed).** LAIR POPULATION HUMAN 0.95× rounds every lair count back to vanilla. The writer threw "does not change any lair after rounding" and aborted the whole build. It is now a valid no-op.
3. **No other collisions.** Not found in any run:
   - no field overwritten across writers (other than case 1);
   - no replaced or cleared subtree, no removenode over edits, no reference clash;
   - no link of Weapon/Attachment Shuffle, ALL STASHES relocation, Extra Stash Gear or stash tier redirects overwritten by another writer, including the stress pass with Extra Gear at 100% coverage plus relocation.
   - `SAME_VALUE` by `WriteGenericNpcRareTraderStock` writes the identical value twice, which is harmless.
4. **Dropped roots are intentional.** Every `DROP_ROOT` is a breakable crate whose loot production patch (`WriteDestructibleAmmoProduction` / `WriteDestructibleQuantityProduction`) is dropped because a crate-removal option removes that crate. No stash, relocation destination or shuffled pickup is ever dropped.
5. The probe also confirms that all C# from the last changes compiles: ALL STASHES, Invulnerable, Vault Height markers and the file-count fix.
