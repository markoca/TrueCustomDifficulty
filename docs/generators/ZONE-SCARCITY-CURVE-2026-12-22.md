# Zone Scarcity Curve (2026-12-22)

Off by default. Not tested in the game yet.

## Player rank is story state

| Rank | Set by |
|---|---|
| Newbie | game start |
| Experienced | end of `E02_MQ03` |
| Veteran | leaving SIRCAA, `E06_MQ03_C01` (both story branches) |
| Master | `Arch_L_Assault_E08`, after `E08_MQ04` or `E08_MQ05` |

Vanilla ordinary NPCs carry about 6x more bandages and 3x more medkits from Veteran on
(Novice to Veteran difficulty). Vanilla stash supply amounts barely depend on rank.

## Zone Scarcity Curve — `loot.zoneScarcityCurve` (0 Vanilla, 1 Hard, 2 Brutal, 3 Custom)

Share of the vanilla amount that stays, Newbie / Experienced / Veteran / Master
(`Services/ZoneScarcityPolicy.cs`; starting values, to be tuned by play testing):

| | Hard | Brutal |
|---|---|---|
| Meds on ordinary bodies | 100 / 80 / 20 / 15 % | 80 / 50 / 12 / 8 % |
| Food, drinks and smart loot on bodies | 100 / 85 / 60 / 50 % | 85 / 60 / 40 / 30 % |
| Ordinary stash supplies | 90 / 70 / 50 / 40 % | 70 / 50 / 35 / 25 % |
| Quest coupons | 100 / 75 / 55 / 40 % | 85 / 55 / 40 / 28 % |

**Custom.** 16 cells, `loot.zoneScarcity.<bodyMeds|bodySupplies|stashes|coupons>.<rank>`, 0-100% in 1%
steps, vanilla 100%. They count only on Custom and are saved on every level. The first click on CUSTOM
copies Hard or Brutal if one was on and no cell was edited yet. All cells at 100% write nothing.

**Greying.** The curve replaces 50 flat controls (`OwnedParameterIds`): the STASH CONTENT, STASH MEDS
and STASH SMART LOOT boards, NPC LOOT except DROPPED WEAPON CONDITION and MOD LOOT SCARCITY, and the
two quest coupon rewards. They keep their saved values, write nothing, and come back on Vanilla. The
NEED BOOST, per-item NPC consumable and stash presence sidecars are ignored the same way.

**Writer.** `WriteZoneScarcity` runs the existing audited supply writers once per rank and merges the
results. A TCD item generator that differs becomes four `<sid>_Rank<X>` clones behind a dispatcher
with the original TCD SID (four rank-gated `SubItemGenerator` branches; vanilla precedent:
`GeneralNPC_Duty_Armor`). `StashPrototypes` smart loot already has one entry per rank. Smart loot
prototypes with only a Newbie entry use the Newbie share.

**No rank field in the game.** Quest coupons (292 `MoneyGenerator` rewards) and the 12 blue boxes with
hand-placed items use the rank the story gives there: `zone-scarcity-story-manifest.csv`, built by
`tools/build_zone_scarcity_manifest.py`. A reward shared by several quests uses the earliest one.
13 rewards whose quest could not be placed stay vanilla (EQ14, EQ88, SQ04_1, SQ04_2, SQ50,
DLC01_EQ00). Difficulty coupon multipliers still apply on top.

**Not covered:** traders, NPC guns, artifacts, mutant parts, breakable boxes, quest and unique stashes,
fixed medical items in ordinary stashes, coupons found on quest bodies and in quest stashes.

## Checks

`tools/audit_zone_scarcity.py`,
`tests/LootWorldPlacementContract/ZoneScarcity.cs`.
