# World Weapon Shuffle Implementation

Version: 0.4.5

## Contract

The production writer only consumes `Data/world-weapon-shuffle-manifest.csv` and `Data/world-weapon-shuffle-pool.csv`. The manifest is an explicit allowlist. Discovery is never performed at build time.

A slot is runtime-compatible only when the pool contains at least one **different** regular weapon with the same `tier` and `family`. With the current audited data this is 8 slots.

`Weapon Shuffle Amount` samples exactly `round(compatible_slots × amount)` slots without replacement. Identical Base Preset and non-amount parameter values produce one deterministic ordering. Changing only Weapon Shuffle Amount reveals a longer or shorter prefix of that same ordering, so 25% ⊆ 50% ⊆ 100%.

For each selected slot the writer replaces the entire direct `PossibleItems[n]` node. It copies the original neutral spawn scalars when present but does not copy `Upgrades` or `Attaches`, preventing weapon-specific recipe references from leaking to another weapon.

## Intentionally absent

- cross-class replacement
- unique/special weapon replacement
- quest/reward/preset/NPC weapon replacement
- DLC1 world-weapon replacement (no DLC1 SAFE_WORLD surface has been proven)
- armor shuffle

## 2026-12-25 — One-off weapon spots (quest / story / special stashes)

This replaces the EQ66-only swap from 2026-12-24.

`Data/one-off-weapon-slot-manifest.csv` is built by `tools/build_one_off_weapon_manifest.py <dump> [--check]`. It lists **33 single containers** (31 without DLC1) whose fixed generator holds exactly one regular-pool weapon. None of them is in the regular shuffle surface.

| Group | Containers |
|---|---|
| A, quest-filled stashes | EQ66 Lihach car bag, EQ151 Scar, SQ47 Akopan, EQ35, EQ60, EQ164, ANCQ24, ARG01 SuperStash, DLC01_EQ03 |
| B, quest bodies | SQ94, EQ143 Rybakin, EQ144 Artem |
| C, story stashes placed in the world | ANCQ23, E03_MQ03 Roosevelt / Shah, E03_MQ05 Nestor, E11_MQ01 Dark / Roosevelt, EQ79, SQ87 Adic, EQ70 Dimona, 5 DLC1 story stashes |
| D, special stashes | X19 ×3 (PKP, Kharod, Ram-2), CNPP Integral / Zubr, Iron Forest GP3A / APB |

**Excluded by design:**
- **Quest names the weapon:** the builder rejects any spot whose quest names that weapon by SID (fetch / give / variable checks). Today that rejects SQ02_Corpse (AKU) and SQ102 Cherep var1/var2 (Lavina, M701).
- **Live NPC target:** quest nodes whose target can be a live NPC (E09_EQ02 StashRight, EQ05 Krasnov, SQ47 Zahar).
- **NPC loadouts:** EQ82 rifles, Richter, General NPC sets.
- **Unique weapons:** handled by Shuffle Unique.
- **Already shuffled:** the 14 regular stash weapons, which Shuffle Loose Weapons already covers.

**Rule:** active only while SHUFFLE LOOSE WEAPONS is ON and GUNS TO FIND > 0%. OFF or 0% leaves every one of these containers vanilla. `WriteOneOffWeaponSpots` **permutes** the weapons among these spots, so every one of them still appears somewhere in the Zone:

- **Slot type:** pistols trade with pistols, primaries with primaries.
- **Tier:** same tier. A tier with a single spot joins its neighbour tier, which today pairs the T2 M10 with the T3 APB.
- **Spread:** of 64 random permutations per group, the one with the fewest unchanged spots is used.
- **The spot's own ammo** becomes the new weapon's caliber. It keeps the same variant letter (A/D/E/S), falling back to D. The count is scaled by a typical load: 30 for pistol / rifle / SMG calibers, 10 for 12 ga, 20 for 7.62×54 and 7.62 NATO.
- **The spot's own magazine** becomes the new weapon's magazine of the same kind (e.g. `_MagIncreased`, `GunAK_MagPaired`), or `Chance = 0` when none exists.
- **Upgrades:** weapon-specific `Upgrades` on the weapon entry are removed (`removenode`), because they belong to the old model.
- **Not changed:** medicine, food, artifacts, money, generic scopes / silencers, the quest nodes and every SID.

The WriterProbe shows no collision with any other writer.
