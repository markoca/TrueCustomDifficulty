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

## 2026-12-24 — Quest reward weapon swap (EQ66, Lesser Zone)

The bag in the car that you fight an NPC over, in side quest EQ66 (Lihach), is filled by QuestNode `EQ66_P_SetItemGenerator_BP_Stash_EQ66_LihachLoot`. That node uses the fixed generator `Stash_EQ66_LihachLoot`: Medkit 1, Bandage 2, A545D ×30 and GunAKU_PP. The container itself is a protected quest container that no other writer touches.

While **SHUFFLE LOOSE WEAPONS is ON and GUNS TO FIND > 0%**, `WriteQuestRewardWeaponSwap` makes this swap on every Build:

- `PossibleItems/[3]` gets a random other **T1 primary** weapon with a CFG-verified caliber (`WeaponGeneralSetupPrototypes` AmmoCaliber):

  | Weapon | Ammo in `PossibleItems/[2]` |
  |---|---|
  | GunAK74_ST | A545D ×30 |
  | GunViper_PP | A919D ×30 |
  | GunObrez_SG | A012D ×10 |
  | GunTOZ_SG | A012D ×10 |

- Not changed: the medkit, the bandages, the quest node and the generator SID.
- Excluded: pistols, which are not a primary weapon, and GunThreeLine_SP, which has no base WeaponGeneralSetup entry.
- `EQ66_QSBIG_Stash` has the same items but no consumer in 2.1 / 2.1.5, so it is left alone.

Shuffle OFF or 0% writes nothing (vanilla AKU). The WriterProbe shows no collision with any other writer.
