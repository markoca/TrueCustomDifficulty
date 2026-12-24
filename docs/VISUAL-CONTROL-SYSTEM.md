## CURRENT 2026-12-21 — STASH LOOT MIX: BLUE BOX REDUCTION (row 2)

New control `loot.blueBoxSupplyReduction` (**Blue Box Supply Reduction**, 0–100% in 5% steps, vanilla 0%, family `StashContentMix`). It is drawn with the existing compact `DrawStashNativeRollControl` cell (56 DIP high, same width as the row-1 cells, reduction tone), label **BLUE BOX REDUCTION**, in a new **row 2 directly under SUPPLY REDUCTION** (wide: left column; narrow: fourth stacked cell). Row 1 is unchanged — four cells in one row would truncate the labels and stretching is not allowed. Everything below row 1 moves down by `BlueBoxRowPitch` = 64 DIP: `narrowShift` is 64 wide / 192 narrow and `StashContentMixHeight` is **635 wide / 763 narrow** (was 571 / 699). Same rail, endpoints, hover, right-click reset, keyboard and yellow-only-modified digits as SUPPLY REDUCTION. No extra text. This is a scoped blue-box control requested explicitly by the user, not a new blanket-scarcity slider; ordinary stashes keep SUPPLY REDUCTION only.

## CURRENT 2026-11-23 — Full RANK selector and removable binocular/NVG pickups

The FOOD / DRINK BOXES selector shows **RANK:** followed by four separate, full-word tabs: **NEWBIE, EXPERIENCED, VETERAN, MASTER**. One centered 441-DIP selector group (40 DIP label + 10 DIP gap + four 94-DIP tabs and three 5-DIP gaps) replaces the former 251-DIP abbreviated selector. At widths below 760 DIP, the selector and following tracks use the existing 24-DIP second-row offset to avoid title collision. No change to the four source ranks, weight semantics, chance values, 2×2 knobs, preview bars or native selection behavior.

WORLD ITEM SPAWNS > REMOVE gains a fourth compact checkbox **Loose Binoculars / NVGs**, from `loot.looseOpticsRemoved`. REMOVE is now 155 DIP tall and has four 30-DIP rows; WEAPONS / SHUFFLE controls remain unchanged. Below 560 DIP of content width the board uses the stacked card layout so the full caption never has to be abbreviated or ellipsized. The full family remains navigable at wide and narrow widths, with a single native hit target per row. Source-backed ON removes only 15 base + 2 DLC1 direct WorldMap binocular/NVG pickup actors; NPC equipment, quests, stashes, merchants and modded goggles stay intact. Vanilla OFF. See `docs/generators/LOOSE-OPTICS-REMOVAL-2026-11-23.md` for source identities, CFG writer and test contract.

## CURRENT 2026-11-23 — Whole Overweight percentages, source-accurate kg

## 2026-11-23 — Food left 2×2 + Drink right 2×2 (latest visual lock)

**Supersedes the two full-width rows of four Food/Drink knobs.** In `Loot → Breakable Boxes → Food / Drink Boxes`, render two **simultaneous, symmetrical half-width groups** under the existing independent side-by-side FOOD/DRINK Weight-or-Chance tracks:

- **FOOD LEFT:** `SAUSAGE | BREAD` in the first row, `CANNED FOOD | MILK` in the second row.
- **DRINK RIGHT:** `WATER | BEER` in the first row, `VODKA | ENERGY DRINK` in the second row.
- Put **FOOD CONTENT WEIGHT/CHANCE** and **DRINK CONTENT WEIGHT/CHANCE** on the **same heading baseline** centered over their respective half-width groups, with the 10-DIP gap and 17-DIP outer margins inherited from the two existing branch slider cards and the read-only FOOD/DRINK preview columns.
- Each half centers its own 2-column bank with width `min(halfWidth − 16, 384)`, a **18-DIP inter-column gap**, equal cells and a **122-DIP row pitch**. The **108-DIP native compact knobs** keep `dialScale: 0.68`, `compactLayout: true`, native hit circles, reference marks, yellow modified values, palette, hover, wheel, drag, keyboard and right-click reset; NO rectangular knob frame is added. Ordering stays the original source-array order, using `column = i % 2` and `row = i / 2`.
- Measured vertical coordinates relative to the Food/Drink section origin: Food/Drink branch tracks `+21..93`; both content headings `+101`; both 2×2 banks `+117..347` (first row `+117..225`, second row `+239..347`); common preview heading `+363`; original read-only Food and Drink bar cards `+382..599`; 17-DIP bottom clearance. All values receive the existing +24-DIP responsive offset below 600-DIP panel width. `FoodDrinkBoxesHeight(width) = 616 + (width < 600 ? 24 : 0)`, down from 621 DIP on standard widths. The old "+117 four horizontal Food; +250 four horizontal Drink" contract is historical.
- Rank buttons stay horizontally centered; parent `AmmoDistribution` height derives directly from the same `FoodDrinkBoxesHeight(width)`. The Food and Drink preview bars remain **unchanged** and independently aligned to their branch sliders and 2×2 knob groups.
- This is a **layout-only change**. No new Chance/Weight source, CFG writer edit, rank step, factory profile, preset migration or physical drop rule changes. Regression checks cover narrow (520–599), breakpoint (600), normal (760–900), and wide (1600) widths.


## 2026-11-23 — Centered rank selector and compact Food/Drink knobs (latest layout lock)

Only the **Food / Drink Boxes** section of `AggregateVisualControl / AmmoDistribution` changes geometry. The full `NEWBIE · EXP · VET · MASTER` rank selector is a **251-DIP-wide group centered on the actual aggregate width** (`(ActualWidth - (4×59 + 3×5)) / 2`), no longer right-aligned. On widths below **600 DIP**, the whole selector occupies a dedicated row immediately below the left section heading (+24 DIP) so there is no title/tab overlap; the sliders and everything beneath move down by the identical offset. At wider widths, the chips remain centered in the title row. Tab click regions remain exact 59×19 DIP rectangles.

The Food and Drink content knobs are **two centered rows of four** using a capped **744-DIP bank**, **14-DIP inter-column gaps**, **108-DIP cards** and the native 270° renderer with **0.68× dial radius**. A scoped `compactLayout: true` option positions the dial center at **card top +61 DIP**, caption at **+2 DIP** and endpoint labels at **card bottom −15 DIP**, without modifying any other knob family's established visual geometry. Individual native hit targets still derive from the actual smaller circle; wheel, drag, keyboard, hover glow, color-only modified values and right-click reset retain the original behavior. No new frames appear around the knobs.

Exact section vertical contract (all offsets measured from Food/Drink header origin, add +24 DIP under 600 DIP panel width): branch tracks **+21..93** (72 DIP), Food heading **+101**, Food knobs **+117..225**, Drink heading **+234**, Drink knobs **+250..358**, preview heading **+368**, preview cards **+387..604** (217 DIP). The responsive measured continuation is `FoodDrinkBoxesHeight(width) = 621 DIP + (width < 600 ? 24 : 0)`, providing **17 DIP** after the preview. The older **689-DIP** geometry is superseded. The untouched ammo, grenade, medical cards and the two read-only native Chance/Weight previews keep their original widths and semantics. No CFG, profile, preset, chance step or native Weight mapping changes.


## 2026-11-23 — Direct 10%-step chances and Ammo-style Food/Drink bars (latest contract)

The previous ten-source multiplier model is **superseded**. The player chooses a rank (NEWBIE / EXP / VET / MASTER) in the existing BREAKABLE BOXES board; selection only changes which **actual backing sources** the two branch tracks and eight item knobs edit:

- **NEWBIE:** the original ten keys `loot.foodBoxBranch`, `loot.drinkBoxBranch`, `loot.foodBoxSausage`, `loot.foodBoxBread`, `loot.foodBoxCanned`, `loot.foodBoxMilk`, `loot.drinkBoxWater`, `loot.drinkBoxBeer`, `loot.drinkBoxVodka`, `loot.drinkBoxEnergy` remain **relative Weight multipliers** for the confirmed *base/Newbie* generator pools only. The Newbie preview is a single 100%-wide segmented bar of normalized Weight shares, not an invented per-item absolute Chance.
- **EXP / VET / MASTER:** each rank now has **ten independent literal CFG `Chance` controls**, named `<old root ID>Experienced`, `...Veteran`, `...Master`, i.e. 30 new source IDs. The knobs show **actual 0–100% Chance**, no ×. Native `0.6` is displayed as **60%** and written back as `0.6`; the legal click, drag, wheel and keyboard step is exactly **10 percentage points** (`0.1` CFG fraction). Each rank retains its own native Vanilla Chance as the reset reference (original wrapper 60/70/80%; item-specific native values 30–60%). Choosing a rank never edits the other three.
- The preview swaps the number grid for **one segmented Newbie composition strip and three rank rows of four independent, horizontal 0–100% mini-bars per family** (Food and Drink). The E/V/M bars deliberately do **not** form a single stacked 100% mix: authored Chance outcomes are independent, so their values can sum above 100%. The outer FOOD/DRINK `BOX GATE` Chance is displayed separately. Bars are read-only; editing remains in the two native branch tracks and eight source knobs.
- The UI remains compact and uses native hover, selection, right-click reset and R reset. UI family measurement includes the bar-card height (the Food/Drink continuation is 689 DIP after the unchanged medical controls). Modified numbers alone use yellow; rank chips use the native accent.
- CFG writer mapping remains **40 audited coordinates**: 10 base `Weight` points (`scale`) + 30 higher-rank `Chance` points (`set`). Support count is **496**; no extra physical actor patches, item quantities, quest/test SIDs or unverified `DestructibleStash_Food_Drink_Newbie` definition. No duplicate writer point targets are permitted.
- Twelve factory presets now persist all **40** values (10 Newbie weights + 30 literal chances, rounded to 10%-grid). Historical player presets carrying the old ten multipliers are migrated **in memory on load**: higher-rank effective chances are scaled from each rank's original source and snapped to the nearest 10%, while the old multiplier retains its base/Newbie Weight meaning. Existing explicit new chances are never overwritten. No automatic disk-file overwrite takes place.
- Static validation covers CFG point uniqueness, 496 mappings, 10% chance grids and all factory profiles. Local Windows/Wine compilation plus runtime loot checks are still required; do not claim actual in-game RNG proof.


## 2026-11-23 — Locked food/drink breakable-box controls (current)

`AmmoDistribution` now includes a second measured section after MEDICAL BOXES: **FOOD / DRINK BOXES**. Two native horizontal tracks `FOOD BOX ROLL` / `DRINK BOX ROLL`, followed by eight original-family unframed knobs (four food, four drink), then two compact read-only rank cards. The cards separate **NEWBIE relative Weight share** from **EXPERIENCED/VETERAN/MASTER item Chance** and print each outer `BOX GATE` Chance. There are never fabricated “Newbie chance” or generic quantity controls. All ten settings are source-backed parameters in `Breakable Containers`, live inside `AmmoDistribution`, and participate in its existing hit targets, per-source modified numeric ink, hover, right-click reset and R reset. The old ammo/medical controls retain their geometry; added section follows their bottom with 30 DIP gap and measured 651 DIP of new content. Physical world box removal remains independent.

**Source boundaries:** 40 native edit points in `GameData/ItemGeneratorPrototypes.cfg`; four defined rank paths × ten settings. Base/Newbie Weight scales in relative groups; higher-rank Chances scale with clamp to 100%. 0× is excluded; 1× is Vanilla. No MinCount/MaxCount, source SID or physical actor redirect changes. `DestructibleStash_Food_Drink_Newbie` has **20 unresolved physical references**, no supplied definition and is not modified. Runtime validation remains pending. Details: `docs/generators/DESTRUCTIBLE-FOOD-DRINK-PRODUCTION-AUDIT.md`.


* LIGHT / MEDIUM / HEAVY / CRITICAL: interactive threshold editing uses native-source 0.01 ratio steps (whole **1%** increments), and the four dynamic cards/rationale show integer percentage labels. Exact off-grid original 62.5% / 87.5% Vanilla references are preserved via reset and explicitly marked `~63%` / `~88%` on screen. The source and existing constraint retain the minimum 2.5-percentage-point gap. All 12 factory profiles use 1%-grid values while preserving their MAX CARRY WEIGHT amounts and all unrelated tuning.
* The STALKER 2.1 source stores `WeightEffectParams[i].Threshold` as **float kilograms** (e.g. `50.f`), not as percentages. The native BPatch writer preserves exact `carryKg × ratio` including fractional kg, never rounds it to integers just to match UI percentages. All existing writer routes and effect SIDs remain unchanged. See `docs/OVERWEIGHT-THRESHOLDS-2.1.md`.

## CURRENT 2026-11-23 — Overweight factory role threshold ladders

* All 12 shipped role JSONs now deliberately tune the four source-native OVERWEIGHT SYSTEM stages, preserving current MAX CARRY WEIGHT, 2.5-percentage-point snapping, ordered thresholds, dynamic kg axis, gold/white fixed-effect graphs, and read-only stage cards. Source-only ratio authoring does not create new UI controls or change the two catalogued GUI components. Full 12-role table: `docs/FACTORY-PRESETS.md`, numeric matrix: `tools/factory_preset_overweight_2026_11_23.json`. Right-click/R reset semantics and the 2.1 BPatch routes remain the same.

## CURRENT 2026-11-23 — Overweight graph capacity scaling and carry slider

* The **MAX CARRY WEIGHT** source-native 20–160 kg / 5 kg step slider now lives at the top of **OVERWEIGHT SYSTEM** above its Bleeding-style interactive graph; it is removed from CORE STAMINA, leaving MAX STAMINA / STAMINA REGEN and full-width VAULT HEIGHT. The same `stamina.maxCarryWeight` source is moved from StaminaCore to OverweightThresholds in `VisualAggregateFamilyByParameterId` and the family's membership, so no duplicate writes or UI owners exist. Right-click resets the weight slider, and R resets it together with the four threshold sources.
* Horizontal graph axis uses **kilograms 0..current MAX CARRY WEIGHT**, with five dynamic 0/25/50/75/100% capacity tick positions labeled as kg quantities (for example, max 80 kg: 0/20/40/60/80; max 115 kg: 0/28.75/57.5/86.25/115). Stage nodes and dashed reference nodes use current `carryKg × ratio`. Mouse moves still edit source ratios at 2.5-point steps; four bottom information cards show the live kilograms and threshold %. This is the player's configured capacity, not a simulated current inventory load. Compact measured heights 612 DIP wide / 726 DIP narrow; no changes to 2.1 BPatch, effects or preset storage. See `docs/OVERWEIGHT-THRESHOLDS-2.1.md`.

## CURRENT 2026-11-23 — Overweight System Bleeding-profile graph

* The STAMINA / OVERWEIGHT board is now a **Bleeding-style stage penalty profile**, not a graph of four horizontal sliders/parallel lanes. Its shared 0–100% MAX CARRY WEIGHT X axis edits the four activation thresholds via gold node handles and baseline markers. The Y axis is the source-native fixed stage penalty: gold **speed loss** (-15/-25/-50/-50%) and white **stamina regeneration loss** (-10/-20/-35/-50%), both drawn as non-interpolated steps; dashed reference profile and projected nodes match Bleeding's visual vocabulary.
* Four separate **read-only information cards below the plot** (LIGHT/MEDIUM/HEAVY/CRITICAL) update their threshold percentages, resulting kilograms, speed/regen effects and jogging availability live. Only edited threshold numbers turn yellow; derived kilograms turn yellow if their threshold or MAX CARRY WEIGHT changes. Each card supports rationale selection, not threshold editing. 4×1 wide / 2×2 narrow responsive cards, measured 490/604 DIP, maintain no clipped readouts. Thresholds, native effect strengths, strict 2.5-point gaps, mouse/keyboard/reset semantics, linked capacity, preset storage, and 2.1 BPatch writer are unchanged. See `docs/OVERWEIGHT-THRESHOLDS-2.1.md`.

## CURRENT 2026-11-23 — Overweight Thresholds interactive graph

* STAMINA / OVERWEIGHT THRESHOLDS uses **one Bleeding-style interactive four-stage graph**, not a 2×2 set of four sliders. Four named load-stage nodes share a 0–125% MAX CARRY WEIGHT axis with a live gold connected line, dashed factory reference line/nodes, individual percentage and derived kilogram readouts, and generous separate horizontal drag lanes. No extra source parameter is introduced.
* Click/drag a stage node or its row to edit the original percentage; the existing 2.5-point snapping, strict adjacent-stage ordering, hover/selection glow, modified-digits-only yellow, right-click one-stage reset, R all-stage reset, and linked MAX CARRY WEIGHT behavior remain. Graph connections visualize the four activation thresholds, **not** interpolated sprint speeds or independent penalty strengths. Keep the existing 365-DIP card height, source effects and synchronized BPatch writer unchanged. See `docs/OVERWEIGHT-THRESHOLDS-2.1.md`.

## CURRENT 2026-11-23 — Overweight Thresholds (2.1)

* STAMINA / OVERWEIGHT THRESHOLDS: one compact 2×2 native Core Stamina-style four-rail board, with LIGHT / MEDIUM / HEAVY / CRITICAL LOAD captions, edited percent of MAX CARRY WEIGHT (factory 62.5 / 75 / 87.5 / 100%), and a small read-only KG load line below each slider. Only edited digits turn yellow; retain neutral unit text, native reference tick, source hover glow and right-click / R reset. Keep 2.5-point snapping and a strict 2.5-percentage-point stage gap.
* The four active thresholds move proportionally with the existing base MAX CARRY WEIGHT control (50-kg and 115-kg preset examples included), while the original -15 / -25 / -50% velocity effects and stamina penalties stay unchanged. The writer synchronizes both InventoryPenaltyLessWeight fields and the two CoreVariables inventory UI markers, without duplicating controls or changing any source effect SID. Code/test/source matrix: `docs/OVERWEIGHT-THRESHOLDS-2.1.md`.

## CURRENT 2026-11-19 — Preset dropdown wheel cycling

* The 190-DIP profile dropdown maintains its exact existing shape and layout. Its scoped `PreviewMouseWheel` handler changes one entry up/down while collapsed and marks the gesture handled, preventing scrolling the surrounding editor. Changing `SelectedIndex` reaches the normal TwoWay `SelectedPreset` loading path so the whole editor updates immediately. The first/last entries are hard stops.
* Keep native popup scrolling if the dropdown is open; preserve the slider value-box wheel handler and all unrelated tab-scroll behavior. Do not introduce a secondary preset picker or click requirement. CI contract: `tools/audit_preset_dropdown_wheel.py`.

## CURRENT 2026-11-19 — Factory Human Combat role tuning without visual drift

* Six existing HUMAN TACTICS controls and six HUMAN AWARENESS controls take 12 unique factory sets (110 changed source values). The UI is completely unchanged: source-value scaling, native increments, compact interactive intervals, accuracy reticle, awareness radar, weather masking visuals, numeric accents, hover and context reset remain consistent with the catalog.
* The storm/noise fraction is the enemy's **remaining hearing distance**, not the percentage hidden. Lower rain/storm source values afford better stealth; every role gives more masking in thunderstorms than in rain. All 12 factory profiles keep the same 200 m sight cap and reference data with no invented difficulty knob. See `docs/FACTORY-PRESETS.md`.

## CURRENT 2026-11-19 — Selective loose detector / armor / artifact toggles

* The existing native World Loot remove controls now differ by factory role, **19 checkbox value changes across 10 profiles**, with all 12 role combinations verified. No new control, duplicate line, panel expansion, catalog range, spacing, border, hover, right-click reset or modified-meaning highlighting change.
* Source scopes remain precise: ordinary detector finds, non-quest loose suits/helmets, and fixed Weird/Water Drip artifact spawns. **Artifact fields and quest rewards remain**; the profile-only ON/OFF defaults do not lock user customization. See `docs/FACTORY-PRESETS.md`.

## CURRENT 2026-11-19 — Profile diversity uses existing source-aligned controls

* All 12 factory profiles now use 84 native sourced controls in an additional role-specific rebalance (363 actual preset edits). This is a **data-only** pass; compact 16:9 medical, survival, stash, economy, equipment and combat layouts, source rails/knobs, slider alignment, hover/reset, and yellow-only-modified-number behavior are unchanged.
* Scarcity is source-local, not a new general-purpose multiplier: generic stash reductions now range from 15–25% and stack with tier-category odds. All roles keep 5–10 s medical treatment duration and 0 bandage HP except Field Medic (10 HP). Never insert redundant labels or use inactive sliders to increase the number of changed values. See `docs/FACTORY-PRESETS.md`.

## CURRENT 2026-11-18 — Bandage HP is a factory role setting, not a UI restriction

* Default factory files now keep **Bandage Healing at 0 HP** in 11 roles, with **Field Medic at 10 HP**. BLEED REMOVAL remains independent and role-specific. The existing catalog-matched compact medical board and Healing/Bleeding/Heal Time controls remain entirely unchanged; no redundant captions, new switches, full-width rails or forced editor minimums.
* Source `BandageHealing2.ValueMin|ValueMax` still drives HP restoration separately from `BandageBleeding4`; UI controls preserve their native values and behavior. See `docs/FACTORY-PRESETS.md`.

## CURRENT 2026-11-18 — Factory healing follows the native medical controls

* Factory Bandage / Medkit / Army Medkit / Eco Medkit HEAL TIME values are now **5–10 s** with distinct roles, using the existing catalog's **1–10 s** source duration range and native 1 s step. No UI layout, range, control ID, renderer, frame or writer modification. Each existing medical vertical duration bar stays compact beside Healing and Bleeding, with the same hover/reset and numbers-only modified accent.
* The 5 s minimum is factory preset policy and does not limit the editor. Source `Duration` is not proof of use-animation timing; test actual healing completion in STALKER 2. See `docs/FACTORY-PRESETS.md`.

## CURRENT 2026-11-18 — Preset scarcity tuning follows existing native UI grammar

* The 12 factory profiles use existing, source-aligned CORPSE SCARCITY, STASH SUPPLY REDUCTION and STASH SMART LOOT source controls rather than inventing new domain-wide percentages. Native 5% grid for generic corpse/stash reductions, 0.05× Smart Loot chance steps, compact sibling knob/slider geometry, no extra frames, no superfluous Base/Vanilla labels, readable numbers and units, shared hover and reset semantics, accent only on modified digits. All values remain controlled by the same data catalog and reference difficulty.
* Loaded stock profiles keep their original role identifiers and now choose supply reduction only where its active item-generator domain is audited. Avoid showing inactive bonus settings as meaningful edits; the player still controls the same catalogued sources and no new UI width is required. No UI code changes in the scarcity pass.

## CURRENT 2026-11-18 — Source-native role tuning, unchanged UI grammar

* Different factory roles now select species-by-species values for existing 53 mutant move knobs rather than using one blanket attack multiplier. Role-specific special-move, human awareness/tactics, weather, artifact odds, lair, restock and fall-damage values also come from existing sources. This is a **preset-data change**, not a new control family: preserve the matched catalog knob/rail geometry, compact 16:9 card layout, hover, reset, native snap steps, text spacing and accent-only-modified-digits rules. The UI must not show hidden baselines or use full-width knobs merely because values vary by preset.

## CURRENT 2026-11-18 — Factory fine-step sliders

* The existing HUMAN ENEMY HP and PHANTOM SPAWN INTERVAL controls have a source catalog tick of **0.05×** within **0.25×–2×** (not 0.10×), so 12 unmodified factory role presets do not drift when loaded. The same catalog step drives click, drag, keyboard, wheel, import, rendering and serializable values; right-click reset uses the correct difficulty reference. Preserve compact Stamina Usage alignment, single readout, unchanged-label neutral text and accent only on edited digits. No additional controls, outlines or stretched sliders.

## CURRENT 2026-11-18 — Presets: every control saved, loaded and checked

* No UI change. SAVE writes the full state of every editor control (`AllParameters`), including the 53 mutant move knobs, SPECIAL MOVES, FALL DAMAGE, LAIR POPULATION, ZONE WEATHER, TRADER RESTOCK and REMOVE LOOSE ARTIFACTS. LOAD first resets every control to the preset's base difficulty, so a control missing from an older preset lands on vanilla.
* All 12 factory presets hold all 452 catalog ids. Duration values above the base range come with `drinkDurationOverride` ON (the extended 270 s / 900 s editor range).
* `MainViewModel.CreatePresetFile` (what SAVE writes) and `ApplyPresetFromPath` (LOAD without a dialog) are split out unchanged. AllControls now runs:
  * **SAVE → LOAD** with every control off vanilla, at Veteran, Master and Novice; every value must come back exactly;
  * a load of all 12 factory presets with no silent value change.

## CURRENT 2026-11-18 — Windows writer contracts green: 13 PASS / 0 FAIL

* First complete green `writer --wine` run (debb67e) for v0.9.27.0: Combat 62, Health/Stamina 56, Survival 130, Economy 48, Equipment 50, Environment 94, A-Life 92, Loot direct 117, Loot special 63+3, World removals 27, World placement 26, All controls 429/429, RC signal 13. The remaining NOT RUN are the source-ZIP audits (green earlier today with the ZIPs: 45 PASS) and manual in-game acceptance.

## CURRENT 2026-11-18 — Seventh Wine contract run: 12 PASS / 1 FAIL

* No UI change. GenericSupplyReduction had the same five pre-redesign NPC LOOT height pins (470 / 568). They are now 510 / 706, like NpcConsumableChanceFirstPass. No other board-height pins remain in the C# contracts, apart from the Health ones, which pass. All three reflection targets (`IsNpcBonusSliderLocked`, `_currentBoolean`, `StashGearWeightShares`) still exist.

## CURRENT 2026-11-18 — Sixth Wine contract run: 12 PASS / 1 FAIL

* No UI or writer change. LootSpecialGenerators `stash-medical-zero` still assumed that the Basic MEDS / FOOD / DRINKS cells are Weight-only. Since the stash consistency pass (4a52c2c), those cells also keep their share of Basic Chance rows (Bandage / Medkit / Vodka; `TierChanceParameterId`). The check now expects source Chance × cell. The Basic RGD-5 Chance stays with BASIC GRENADES CHANCE.

## CURRENT 2026-11-18 — Fifth Wine contract run: 12 PASS / 1 FAIL

* No UI change. The NPC LOOT board height pins in LootSpecialGenerators still had the pre-redesign values (470 / 470 / 568). The three-tier board from 2026-11-16/17 measures 510 at 920 and 860 DIP, and 706 at 600 DIP (compact stack), computed from `LayoutNpcLoot`.

## CURRENT 2026-11-18 — Fourth Wine contract run: 12 PASS / 1 FAIL

* No UI or writer change. LootSpecialGenerators `smart-need-half` changes only SMART LOOT NEED, which moves every Smart group's spawn endpoints but no item odds. The check skipped every group whose items were unchanged and counted nothing. Groups whose endpoints change are now checked too, against the writer's own endpoint rule.

## CURRENT 2026-11-18 — Third Wine contract run: 12 PASS / 1 FAIL

* No UI or writer change. The last failure was an old LootSpecialGenerators check written before the MEDICAL COMPOSITION kept-share rule. A SmartLoot Weight group's spawn chance scales by the kept share Σw·k / Σw, so each item keeps exactly its own k of vanilla odds. The check now asserts that rule: Medkit 0%, Army Medkit 100% → share 1/6, applied to the source endpoints. It uses the UI maximum of 100% instead of an unreachable 2×.

## CURRENT 2026-11-18 — Second Wine contract run: 9 PASS / 4 FAIL, all four expectations fixed

* No UI or writer change; the four remaining failures were stale test expectations.
  * Economy: the combined TRADER BUYS + MIN SELLABLE CONDITION case now skips Selma and Ragman, who keep their native 0%.
  * LootSpecialGenerators: 89 loot ids, 17 direct, 72 special.
  * LootWorldPlacement: the WORLD LOOT board has 8 controls, including REMOVE LOOSE ARTIFACTS.
  * AllControls: all 429 probes ran; the stale 344 pin now follows the probe list.

## CURRENT 2026-11-18 — Writer fix from the Wine contract run

* No UI change. **Bug fix:** with REMOVE LOOSE ARTIFACTS ON, Build Mod failed with "CFG output accounting mismatch". The writer staged its 4–5 `removenode` files but did not count them. They are now counted like the other per-actor removals.
* Windows contracts corrected after the first real `writer --wine` run (6 PASS / 7 FAIL):
  * Health/Stamina: 45 live controls, and FALL DAMAGE's `Protection.Fall` operation is checked.
  * Economy: TRADER RESTOCK is a zone-timers writer.
  * Environment: RARE+ ARTIFACT CHANCE and EMISSION WARNING are special writers; ARTIFACT SPAWN CHANCE uses `scaleClamp100`; 94 scenarios.
  * A-Life: the 3 LAIR POPULATION controls are a special writer, so the direct cases cover 18 controls.
  * LootWorldPlacement: catalog total is 452.
  * LootSpecialGenerators: two C# CS0136 name clashes fixed.

## CURRENT 2026-11-18 — Audit: Windows contract pins and panel names

* No UI change. The Windows C# writer contracts are back in step with the 452-control catalog. Fixed: ALife 22/21, Economy 95 (+6 TECHNICIAN source-only), Environment 23/21 and 74 points (artifacts, emission and storm; RARE+ ARTIFACT CHANCE and EMISSION WARNING are special writers), Health/Stamina 50 (10 source-only stamina ids), Loot 89 (40 Loot + 49 Stashes), 1557 direct points incl. 80 DLC1 weapon-condition rows and ARMY MEDKIT box odds, preset totals 452.
* New static gate `test-contract-pins` (`tools/audit_test_contract_pins.py`): 17 catalog and edit-point counts in the C# contracts must match the catalog.
* ARTIFACT SPAWN CHANCE panel: `RARE LUCK` → `RARE+ ARTIFACT CHANCE` (the label the board draws). Every other capitalised control name in panel texts matches a drawn label.

## CURRENT 2026-11-18 — v0.9.27.0: bpatch gate and gamer lines

* Version 0.9.27.0. No layout change.
* New static gate `bpatch-usage` (`tools/audit_bpatch_usage.py`). All 2831 direct edit points are written as `{bpatch}` from root to key. The 94 whole-list, clone, removenode and new-definition sites are pinned to their writer methods with reasons; see `CFG-BPATCH-USAGE-AUDIT-2026-11-18.md`.
* WHAT IT DOES: 37 dry panels (hunger, bleeding, stamina, repairs, quest coupons, Rare stash odds, flycatcher, mutant part chances…) get one extra sentence on what the value means in play. Vanilla numbers unchanged.

## CURRENT 2026-11-18 — Pre-release consistency pass

* No UI layout change. Mutant board help text now describes knobs and SPECIAL MOVES (no ATTACKS / ABILITIES sliders); the MUTANT HIT DAMAGE panel points to the health tracks on the same board.
* Source-mode gates run against the 2.1 base + DLC1 ZIPs: 44 PASS, 0 FAIL; the 13 NOT RUN are Windows/Wine writer contracts and archived snapshots. FALL DAMAGE's `Player.Protection.Fall` is traced to `[0]` (2.1 Player has no own Protection block).
* Dead code removed (old group-slider ids, headlines, references); MUTANT-AGGRESSION.md rewritten to the current state; RELEASE-TESTING.md has the current in-game checks for move knobs, SPECIAL MOVES and FALL DAMAGE.

## CURRENT 2026-11-18 — FALL DAMAGE as a knob board

* The plain FALL DAMAGE slider card is replaced by a board in the house style: centred title `FALL DAMAGE`, one frameless hero knob (same 270° source knob and 1.18× hero size as RESPAWN TIME / TIME TO FIND COVER), caption `DAMAGE TAKEN`, value `100%` with `FROM FALLS` beneath, endpoints `0%` and `100%`. Only changed digits turn gold. No frame, no Base/Vanilla text.

## CURRENT 2026-11-18 — FALL DAMAGE on the Health tab

* New plain slider card **FALL DAMAGE** (group Fall Damage) after the low-health recovery controls: 0–100 % in 5 % steps, vanilla 100 %, percentage readout like the other Health sliders. Only changed numbers turn gold.

## CURRENT 2026-11-18 — Mutant knob panels rewritten for players

* Every one of the 53 knob panels: one line on what the move does in a fight, `Vanilla:` with its wait in seconds (and Master), how turning the knob changes the wait; WHAT IT DOES lists the waits at 2×, 3× and 0.5×; the tips line says how to counter the move (and, for the five knockdown moves, that SPECIAL MOVES caps them). Text only.

## CURRENT 2026-11-18 — TRADER RESTOCK under SERVICE PRICES

* EXPENSES: the right column of the trader row is SERVICE PRICES, then (10 DIP gap) TRADER RESTOCK at the same width, filling the space beside TRADER STOCK. The standalone TRADER RESTOCK card below the row is gone. Narrow windows stack TRADER STOCK, SERVICE PRICES, TRADER RESTOCK. Board content unchanged.

## CURRENT 2026-11-18 — SPECIAL MOVES caps the knockdown knobs

* The second global card is titled **SPECIAL MOVES** with the value `one every 8–12 s` (Master `4–6 s`).
* Five knockdown knobs (Bloodsucker LEAP; Boar, Deer, Pseudogiant CHARGE; Pseudogiant WAVE) cannot turn faster than that pause. A short bright stop tick on their arc marks the limit; it moves with SPECIAL MOVES, and lowering SPECIAL MOVES pulls those knobs back. Other knobs unchanged.

## CURRENT 2026-11-18 — LAIR POPULATION vs GROUP SIZE explained in the panels

* Panel interaction texts of HUMAN CAMPS, MUTANT NESTS, RESPAWN TIME, HUMAN SQUAD SIZE (4 ranks) and MUTANT GROUP SIZE (15 species) now say which population each one moves (camp and nest residents vs roaming squads and packs) and where they meet (lairs A-Life sends squads to take). Text only.

## CURRENT 2026-11-18 — LAIR POPULATION: respawn preview in plain words

* Under RESPAWN TIME the preview reads `AFTER A FIGHT` and two centred lines: `HALF BACK IN 3 min` (a thinned-out lair is half full again) and `WIPED OUT: RESTARTS IN 8 min` (a lair killed to the last one). Only changed numbers turn gold. Preview block 58 DIP for the second line; knobs and other previews unchanged.

## CURRENT 2026-11-18 — Mutant knob CFG writer gate

* New gate `mutant-cooldown-cfg` (and `mutant-aggression` now in pre-release): the knob writer's `AgentCooldownMultipliers` list is re-derived and checked against the game files. No UI change.

## CURRENT 2026-11-18 — Mutant knob rationales in player words; no Controller DOGS

* Each of the 53 knob panels opens with one plain sentence on what the move does in a fight, then `Vanilla:` with the seconds (and Master), then how to read turning it up or down. No layout change.
* Controller ABILITIES are PSY, CORPSE and ZOMBIFY only (one empty grid column between CLAW and them).

## CURRENT 2026-11-18 — Mutant cards: knobs only

* No ATTACKS slider either: under the health track only the captions `ATTACKS` (left) and `ABILITIES` (over the right-aligned ability knobs, with the thin divider), then the five-column knob grid. Card 140 px.
* Knob size, captions, seconds, alignment and interaction unchanged. A knob's vanilla tick sits at 2× on Master for every move the game halves there.

## CURRENT 2026-11-18 — Mutant cards: one five-column knob grid, larger knobs, no overlap

* Species card 156 px. `ATTACKS` caption with its slider runs across the whole card (same width logic as the health track). Below it, one knob grid of five equal columns spanning the card (no mutant has more than five moves): attacks from the left, abilities right-aligned under a small `ABILITIES` header, separated by a thin vertical divider. Columns line up across cards.
* Knobs: 18 px radius, 3.6 px arcs; caption 9.4 pt bold below, seconds 11 pt bold under it. A column is about 80 DIP at the usual width, so the longest captions (PHANTOMS, GRENADES) no longer collide.

## CURRENT 2026-11-18 — Mutant cards: no ABILITIES slider, larger aligned knobs

* Species card 138 px. Under the health track one line: `ATTACKS` caption with its slider to the right (left half), `ABILITIES` caption only (right half, when the mutant has abilities). No ABILITIES slider: each ability knob is its own control.
* Knobs: 15 px radius, 3.2 px arcs, pointer from the hub, reference tick; on a fixed five-column grid per half, left-aligned, so columns line up across every card. Caption 9 pt bold (light muted), seconds 10.5 pt bold below. Only changed digits turn gold and grow.
* Interaction unchanged: drag up / right, wheel, arrows, right-click or R reset; click selects for the panel.

## CURRENT 2026-11-18 — Mutant knobs: attacks only

* The knob rows hold only moves that hurt or bring enemies (54). No ROAR, GROWL, HOWL, DODGE, BLINK or SHIELD knob, and no HOP (Chimera never short-leaps). Blind Dog, Chimera and Snork have no ABILITIES half any more: their card shows only the ATTACKS slider and its knob row on the left.
* Bayun ABILITIES is CLONES; Bloodsucker ANOMALY; Burer GRENADES, DISARM, THROW, WEAPONS; Controller PSY, CORPSE, ZOMBIFY, DOGS; Poltergeist ANOMALY, THROW; Pseudodog RETREAT, PHANTOMS; Pseudogiant WAVE, THROW. Layout, sizes and interaction are unchanged.

## CURRENT 2026-11-18 — One knob per mutant move, under its own slider

* Every species card on the mutant board is 146 px tall. Under the ATTACKS slider and under the ABILITIES slider sits a row of small 270° knobs, one per move of that group (68 in all), spread evenly across the half. Each knob: arc and reference tick, pointer, a short CAPS caption (≤9 letters, 8 pt) below, then the move's real wait in seconds (`2.5 s`, 9 pt). Only changed digits turn gold and grow.
* The knob's wait already includes its slider: seconds = vanilla × slider × knob. The slider halves carry no value text any more.
* Each summon is a knob of its own mutant: Pseudodog PHANTOMS / RETREAT, Bayun CLONES, Deer DOGS (new Deer ABILITIES slider), Controller DOGS. The global SUMMON RATE card is gone; SPECIAL ABILITY RATE is full width again.
* Knobs: drag up or right, mouse wheel, arrow keys when selected, right-click or R reset. Click selects the knob; the panel's COOLDOWNS block shows its move, and for a slider every move of the group with its knob.
* No knob for moves with no cooldown (Chimera claw and dodge).

## CURRENT 2026-11-18 — SUMMON RATE and mutant cooldowns in seconds

* Mutant board, second global row split in two equal cards: **SPECIAL ABILITY RATE** left, **SUMMON RATE** right. Same track grammar, markers, drag/wheel/keyboard, right-click and R reset. Board height unchanged.
* SUMMON RATE (`combat.mutantSummonRate`, 0.25–3×, vanilla 1×) scales Pseudodog phantoms (20 s, 10 s on retreat), Bayun clones (10 s) and Deer blind dogs (20 s). Card value in seconds: `phantoms 20 s · clones 10 s · dogs 20 s`.
* Pseudodog ABILITIES is its howl (`howl every 30 s`); its phantoms moved to SUMMON RATE.
* Mutant rate values read in seconds, never `2×`: card halves `claw every 2.5 s`; panel value the same.
* New panel block **COOLDOWNS** (after CURRENT RESULT) for every ATTACKS / ABILITIES knob and SUMMON RATE: one line per move, `name N s`, at the current value. Words stay neutral; only changed numbers turn gold and grow.

## CURRENT 2026-11-18 — Mutant cooldowns in real seconds; Pseudodog ABILITIES fixed

* `docs/combat/MUTANT-COOLDOWNS.md` (generated by `tools/build_mutant_cooldown_table.py` from the base and DLC1 CFG) lists every mutant move per family with its group (ATTACKS / ABILITIES / not covered), Normal and Master seconds, and special variants.
* Pseudodog ABILITIES now drive its real abilities: howl 30 s, summon 20 s, retreat summon 10 s. The old target, a shockwave tag, has no pseudodog ability behind it, so the knob did nothing; that tag now sits with ATTACKS as a no-op. Vanilla is 1× on every difficulty. The card reads `summon every 20 s`. Stock Hardcore moves from 2× (the old Master reference) to 1×; an untouched older Hardcore copy upgrades by blob hash.
* Card headlines match the CFG: Chimera growl 60 s (was 30 s), Snork growl 120 s (was 20 s). No layout change.

## CURRENT 2026-11-18 — Gate repairs after the knob redesign

* ZONE WEATHER and ARTIFACT RARE+ help text follow the panel-text rules again: `Vanilla:` follows the first sentence, logic opens with `Higher =`, and times read `60 s`. Board captions that hold no numbers (LAIR CAPACITY, FREQUENCY, BASE ODDS, MASTER ZONES) need no `secondaryModified` flag; only the three stamina and Hercules readouts that carry numbers do. No visual change.

## CURRENT 2026-11-18 — Mutant abilities catalog (no UI change)

* `docs/combat/MUTANT-ABILITIES-CATALOG.md` lists every mutant-ability lever in the game CFG: cooldowns, reaction windows, area, counts and strength, with vanilla values. It also covers the cooldown tags that ATTACKS, ABILITIES and SPECIAL ABILITY RATE do not reach yet (summons, howls, squeals, sound tricks), dependencies, excluded boss and story agents, and a recommended shortlist. No board, writer or preset changes yet.

## CURRENT 2026-11-18 — Enlarged center hero knobs: ARTIFACT HUNTING / ZONE WEATHER

* ARTIFACT HUNTING: exactly **SPAWN CHANCE | PER SPAWN | RARE+ ARTIFACT CHANCE** in the existing compact 620-DIP frameless three-knob bank. The middle PER SPAWN knob alone uses `prominent: true`, matching the 1.18× combat hero arc with the raised caption. Outer knobs retain their native size and percentages (base spawn odds, conditional Master-zone Rare+ share), PER SPAWN keeps its integer ARTIFACT(S) unit. Keep the RARITY BY ZONE display intact.
* ZONE WEATHER: exactly **STORMS | TIME TO FIND COVER | EMISSIONS** in the same bank. The middle TIME TO FIND COVER knob alone uses `prominent: true`, with native 10–60 SECONDS at step 5. Outer dials remain normal size with percent frequency and neutral `FREQUENCY` caption. No knob gets a rectangular frame; no extra Base/Vanilla text.
* Both boards preserve the original 270° control grammar, ticks, source value/step, drag/wheel/keyboard, hover glow, right-click/R reset and reference tick. The existing ONE EMISSION timeline, RARITY BY ZONE and CFG/preset values are unaffected.

## CURRENT 2026-11-18 — LAIR POPULATION: centered hero knob, no frames

* A-Life LAIR POPULATION is exactly **HUMAN CAMPS | RESPAWN TIME | MUTANT NESTS** in a compact centered three-knob bank (≤620 DIP), with **no rectangular knob cards**. Use the shared source-native 270° `DrawSourceKnob`, including original interaction, wheel/keyboard step snapping, hover, native ticks and right-click reset. Central RESPAWN TIME uses `prominent: true` (combat's 1.18× hero dial, raised title); other two are standard-size.
* HUMAN CAMPS and MUTANT NESTS show 25–300% of native lair capacity, caption `LAIR CAPACITY`; native source 1× = 100%, not a claim that a lair holds fractional enemies. Center shows typical full-respawn time `8 min` / `FULL AGAIN` with 2–32 min endpoints, **not** a raw multiplier. Its actual source range remains 0.25–4×, with unchanged 0.05 editing steps.
* Beneath the knobs are tightly aligned, borderless source examples: `BANDIT CAMP BY RANK` / N,E,V,M exact rounded counts; `TYPICAL LAIR TIMERS` / HALF + WIPE; `TUSHKAN NEST BY RANK` / N,E,V,M exact rounded counts. Only changed numeric tokens are yellow, with no Base/Vanilla copy or stretched controls. Gameplay CFG, preset and lair source scope remain unchanged.

## CURRENT 2026-11-18 — Frameless ARTIFACT HUNTING and reordered ZONE WEATHER

* ARTIFACT HUNTING retains its compact ≤620-DIP bank of three native 181-DIP knobs and the unchanged RARITY BY ZONE comparison; remove **all three rectangular knob frames**. The source dials, original 270° arcs, ticks, hitboxes and reference markers remain. SPAWN CHANCE reads effective **base spawn odds as a percentage** (e.g. 2.6× source factor → `65%`, subtitle `BASE ODDS`); RARE+ ARTIFACT CHANCE reads **Rare+Epic among Master-zone finds** (e.g. 2.5× source factor → `45.5%`, subtitle `MASTER ZONES`). Both dial endpoint labels also use the corresponding derived percentages, never × factors. Leave PER SPAWN as an integer without a + prefix and singular/plural ARTIFACT(S) beneath. No redundant second numeric line, no Base/Vanilla emphasis. Detail help clarifies the 15% vanilla spawn bonus and the rarity split by zone.
* ZONE WEATHER uses identical compact frameless knob geometry in the exact left-to-right order **STORMS · EMISSIONS · TIME TO FIND COVER**. STORMS and EMISSIONS show relative CFG **weather weight percentages** (`100%` = 1× weight, **not** an absolute event probability), with only `FREQUENCY` underneath; endpoints show 0–300%. TIME TO FIND COVER stays a raw seconds knob with `SECONDS` beneath, **10–60 s** in native 5-s steps, 60 s reference. The existing source-correct ONE EMISSION bar and event timing are unchanged. The 2026-11-18 concept sketch is stylistic only; its 15–180 s axis and multi-minute emission duration are not gameplay facts.

## 2026-11-18 — CURRENT: TIME TO FIND COVER 10–60 s

* The existing compact, frameless TIME TO FIND COVER source dial is bounded to **10–60 SECONDS**, in unchanged 5 s increments; 60 s is the vanilla/reference value. The same source range applies to wheel, drag, keyboard, native markers, right-click reset, presets, and CFG validation. No additional caption, frame, Base/Vanilla badge, or stretched control is introduced.
* The ONE EMISSION board derives its full width from warning + 80 s (90–140 s overall); active emission remains 60 s and aftermath 20 s. The NPC leave-shelter tick is warning + 70 s (80–130 s). The original three compact dials and their alignment are preserved.

## 2026-11-18 — CURRENT: Frameless ZONE WEATHER dials and actual emission phases

* The three source-backed dials keep the same compact `ArtifactKnobBank` positions and native ranges, but **no individual rounded-rectangle frames** are painted. Captions are **RANDOM EMISSIONS**, **STORMS**, and **TIME TO FIND COVER**. Both frequency dials show only a short second line (`OFF`, `NORMAL`, `LESS OFTEN`, `MORE OFTEN`) beneath their multiplier. The warning dial shows only its unsigned seconds value and `SECONDS` unit: no secondary `TO FIND COVER` drawn over it. Hover, 270° arcs, keyboard/wheel editing, disabled appearance, native ticks and reference markers stay unchanged.
* The **ONE EMISSION** rail is **not** a 0–300 s representation of the independent weather window. Its full width now covers the exact Default emission stage sequence from 0 to `ZoneTimersPolicy.EmissionEnd(warning)` = warning + 80 s (90–140 s over the configured 10–60 s warning range), and three distinct continuous segments fill it: **FIND COVER** from 0 to warning, **EMISSION** from warning through warning + 60 s (the Active stage), **AFTERMATH** for the final 20 s. The separately sourced NPC AI `EmissionEnd` at warning + 70 s remains a contrasting white marker inside AFTERMATH. The stage values and 300 s weather selection duration in the CFG are **not changed**.
* Below the rail, compact gamer-facing readouts report time to hide, the real active-emission interval, when its stages end, and when NPCs leave shelter. No fake five-minute-empty-tail or misleading `CALM` phase is drawn. Only edited numbers are accented. All changes are presentation-only; original source edits, factory presets, native step sizes, and save compatibility remain intact.
## 2026-11-18 — CURRENT: ZONE WEATHER as knobs, with an emission timeline

* The ZONE WEATHER board is now three knobs in the ARTIFACT HUNTING layout: **EMISSIONS**, **STORMS** and **EMISSION WARNING**. The scroll wheel works on them.
* Each knob has a short line in player words:
  * EMISSIONS: `VANILLA PACE` / `RARER EMISSIONS` / `MORE EMISSIONS` / `NO RANDOM EMISSIONS`;
  * STORMS: `CLEARER SKIES` / `MORE RAIN & THUNDER` / `NO STORMS`;
  * EMISSION WARNING: `TO FIND COVER`, with the value in SECONDS.
* New card **ONE EMISSION** under the knobs:
  * a 5-minute bar with the warning, the storm and the calm after it, plus a white tick where NPCs leave cover;
  * two lines in plain words: `You get 60 s to find cover. The storm hits at 60 s and is over at 120 s.` / `NPCs leave cover at 130 s (white tick).`
  * changed numbers turn gold.

## 2026-11-18 — CURRENT: ZONE WEATHER and TRADER RESTOCK

* New board **ZONE WEATHER** (Environment tab):
  * **EMISSIONS** and **STORMS** set how often random emissions and storms come (weather weights of the selected difficulty). Vanilla is Novice–Veteran 1×, Master 1.25×; 0 turns them off.
  * **EMISSION WARNING** (10–60 s, vanilla 60 s) sets the time between the warning and the shock wave. The later stages and the NPCs' leave-cover moment move with it; story emissions keep their own timing. The line under it reads `SHOCK WAVE AT 60 s · OVER AT 140 s`.
* New board **TRADER RESTOCK** (Economy tab): **RESTOCK EVERY** (1–48 h, vanilla 8 h) applies to the 84 named traders. Stalkers you trade with follow the same ratio (vanilla 7 days), shown under the card.
* Dependencies were checked in the game CFG and are written into WORKS WITH:
  * more emissions mean more artifacts (fields refill after each one) and more deaths outside (lairs refill on LAIR RESPAWN TIME);
  * storms are where RAIN / THUNDER NOISE hide you;
  * the restock conditions are used only by trade.
* Factory presets: Hardcore+ 1.5 / 1.5 / 40 s / 16 h, Hardcore 50 s / 12 h, Anomaly Runner emissions 1.25, Immersive storms 1.25, Wanderer emissions 1.15 and warning 60 s, Tactical storms 1.15, Scavenger 16 h, Outcast 12 h, Smuggler 6 h.
* Gate `tools/audit_zone_timers.py` (in `pre_release.py`). Census is now 422 controls, 213 visible. Details: `docs/ZONE-WEATHER-AND-RESTOCK.md`.

## 2026-11-18 — CURRENT: REFILL SPEED → LAIR RESPAWN TIME

* The third LAIR POPULATION card is now **RESPAWN TIME** (`alife.lairRespawnTime`, *Lair Respawn Time*). It multiplies the three respawn timers instead of dividing them, so a higher value means a longer wait: `Higher = cleared lairs stay quiet longer; lower = they come back sooner.` The line under the card is unchanged (`HALF FULL IN 3 min · FULL IN 8 min`).
* Factory values were inverted: Hardcore+ 0.65, Hardcore and Mutant Hunter 0.8, Mercenary and Tactical 0.85, Outcast 0.9, Anomaly Runner and Scavenger 1.2, Wanderer 1.35, the rest 1×. The REFILL SPEED stock files upgrade only when byte-identical (`PreLairRespawnTimeFactoryBlobs`).

## 2026-11-18 — CURRENT: LAIR POPULATION — REFILL SPEED

* Third card on the LAIR POPULATION board: **REFILL SPEED** (`alife.lairRefillSpeed`, 0.25×–4×, vanilla 1×). It sets how fast camps and nests fill back up after you thin them out.
  * Every eligible lair entry has three timers (back to half full, back to full, after a wipe). Each is divided by the speed, rounded to 0.1 s, and a 0 stays 0.
  * Vanilla is 180 / 480 / 480 s, except 12 Newbie entries at 6 / 30 / 30 s, which keep their ratio.
  * Under the card: `HALF FULL IN 3 min · FULL IN 8 min`; changed numbers turn gold.
* Factory presets: Hardcore+ 1.5, Hardcore and Mutant Hunter 1.25, Mercenary and Tactical 1.15, Outcast 1.1, Anomaly Runner and Scavenger 0.85, Wanderer 0.75, the rest 1×. The first LAIR POPULATION stock files upgrade only when byte-identical (`PreLairRefillFactoryBlobs`).
* Census is now 418 controls, 211 visible. Gate: `tools/audit_lair_population.py`.

## 2026-11-18 — CURRENT: LAIR POPULATION (A-Life)

* New board **LAIR POPULATION** on the A-Life tab with two cards:
  * **HUMAN CAMPS** (`alife.lairPopulation.human`) and **MUTANT NESTS** (`alife.lairPopulation.mutant`), 0.25×–3×, vanilla 1×. They set how many inhabitants a world lair can hold (`LairPrototypes.cfg MaxSpawnQuantity`, base + DLC1, 1116 eligible faction / rank entries). This is separate from GROUP SIZE, which is how many show up together.
  * Rounding is half-up; a vanilla 0 stays 0 and a non-zero count never drops below 1.
  * Under each card, one real lair by your rank: `BANDIT CAMP BY RANK 6 / 6 / 7 / 8`, `TUSHKAN NEST BY RANK 14 / 16 / 20 / 24`. Changed numbers turn gold.
* Not edited: settlement guard posts, friendly scientists, story / special prototypes (SIRCAA, MALACHITE, Object68, FW_*), the resting-lair default and the empty test prototype. Respawn timers, starting fill and archetype mix stay vanilla.
* Factory presets: Hardcore+ 1.5 / 1.4, Hardcore 1.25 / 1.15, Mutant Hunter 1 / 1.3, Mercenary and Tactical 1.25 / 1, Outcast 1.15 / 1.1, Anomaly Runner 0.75 / 0.85, Scavenger 0.75 / 1, Wanderer 0.85 / 1; the rest stay at 1×. Stock files upgrade only when byte-identical.
* Gate `tools/audit_lair_population.py` (in `pre_release.py`). Census is now 417 controls, 211 visible. Details: `docs/ALIFE-LAIR-POPULATION.md`.

## 2026-11-18 — CURRENT: every control has HIGHER / LOWER

* 80 visible controls had no HIGHER / LOWER section, so the panel skipped it. All of them now have one, in the `Higher = …; lower = …` shape:
  * combat damages and health, jams, and the 14 mutant health cards (`Higher = more bullets to put it down; lower = it drops faster.`);
  * hunger, fatigue and radiation rates, natural bleed and radiation recovery, and minimum sleep;
  * Max HP, comeback heal, healing / bleed / radiation treatment per item;
  * Max stamina, stamina regen, every action cost and carry weight;
  * starting money, prices, upgrades, repairs and quest rewards;
  * armor durability and item weights;
  * sleep stamina, the three severe-fatigue penalties and the three bleed stages;
  * the 14 mutant part chances (`Higher = more parts to sell; 100% = every kill, 0% = never.`);
  * ammo boxes removed.
* Where WHAT IT DOES carried that sentence (*Raise it to haul more loot…*, *Lower it and a bad wound needs more than one bandage*, *Higher = shorter breathers…*), it moved to HIGHER / LOWER instead of being said twice.
* WHAT IT DOES drops *under Master rules*, *under Master's weaker meds* and *(the … cell)*, because the master-switch sentence and the board already say that. *deers / fleshs* are now *deer / flesh*. Starvation damage WORKS WITH is now `Stacks with STARVATION DAMAGE INTERVAL (how often it hits) and STARVATION PENALTY DELAY (when it starts).`
* The style gate requires a non-empty HIGHER / LOWER on every visible control.

## 2026-11-18 — CURRENT: rationale trim — no value mapping that HIGHER / LOWER already gives

* **Mutant pack size** (14): `How many bloodsuckers show up per pack. Vanilla: 1× (Newbie / Experienced / Veteran / Master: 0 / 1 / 1 / 1). How often they spawn doesn't change. A vanilla 0 stays 0.` The text no longer says *2× = up to twice …* or *Each species has its own bar*. *deers* is now *deer*.
* **Human squad size** (4): drops *2× = up to twice …* and *Each rank has its own bar*.
* **Trader stock** (31): `How often stalkers you trade with offer grenades. Vanilla: 100%. At 0% you have to find grenades in the Zone.` Before, it said *ordinary stalkers you can trade with* and *50% = those offers turn up half as often*. HIGHER / LOWER is now `Lower = grenades offers turn up less often; 0% takes them off the shelf. Rank unlocks stay vanilla.` (was *5–95% makes every … offer*).
* **44 more rationales** drop a trailing value-mapping sentence (`0% removes it.`, `50% = half as often, 0% = never.`, `100% = no cut.`, `0 makes them harmless.` …) that HIGHER / LOWER already states. Tip sentences stay: pseudogiant ammo, sleep healing, artifact jackpot, Glass Shards running.
* Guns to Find: `How many loose guns lie around the Zone after shuffling. Vanilla: 100% (every safe spot filled). …` Medkit MIN / MAX: `Vanilla: 0.` / `Vanilla: 5.`
* Median WHAT IT DOES length is now 121 characters (was 138), with a longest of 222 (was 293).
* The style gate flags a short sentence after `Vanilla:` that starts with a number and only repeats HIGHER / LOWER values.

## 2026-11-18 — CURRENT: number ink, second sweep

* Four more places changed: Drunkenness *WASTED AFTER N*, the World Loot MOD lane `%`, the water stamina cap number, and the starvation HUD time (digits only, `h / m / s` plain).
* `tools/audit_number_ink.py` now also flags `changed ? size + N : size` and whole-value gold (`? accent :`) in text draws.

## 2026-11-18 — CURRENT: only numbers turn gold and grow, project-wide

* A changed value now changes **only its numbers**: they turn gold and are 1.2 DIP bigger (`ReadoutInk.NumberGrowth`). Words and units around them (`kg`, `%`, `×`, `s`, `HOURS`, `RARE+`) keep their colour and size.
* Removed 26 *changed → bigger font* ternaries that enlarged whole readouts. Ten manual gold ranges now use `ReadoutInk.Mark`, so they grow too. The manual number regexes no longer include `%` / `×`.
* XAML panel values (CURRENT, EFFECTIVE, RANGE MIN / MAX, the example line) use the new `controls:NumberRuns`. There is no more whole-text gold or 13.7 bold on IsModified.
* Gate `tools/audit_number_ink.py` (added to `pre_release.py`). Details: `docs/NUMBER-INK.md`.

## 2026-11-18 — CURRENT: panel example lines and value line separators

* **Example lines under the value** (`PracticalQuantityDisplay`, from `lootHint`):
  * Separator is `·`, not a hyphen: `Expected · Blind Dog part: ~15 parts / 100 kills` (was *Expected - … part drops / 100 eligible kills - 1 part per successful drop*).
  * Units are player words: *kills*, *Rare stashes*, *Basic stashes* (was *eligible …*, *eligible production Cheap stash rolls*).
  * Calibers use ×: `9×18`, `5.45×39`, `12×70`.
  * *F1 / RGD-5 crate* → `box`; *Weight 40* → `40% share`; *final counts use whole numbers* → `rounded to whole items`.
* **Value line**: the weapon shuffle line uses `·` (was `|`). The percent-of-vanilla help reads `Scales each vanilla item chance, not a flat drop rate: 50% turns a vanilla 20% into 10%.` The weapon-condition range help no longer says *Editing either*.
* The style gate now lints `lootHint` strings (×, *eligible*, *crate*, *Weight N*, `12/70`). It also flags a hyphen used as a separator (`word - word`) anywhere in panel texts and UI literals.

## 2026-11-18 — CURRENT: MIN / MAX everywhere, panel value labels in player words

* **MIN / MAX names**:
  * Labels: *Min Hit Protection*, *Min Sleep*, *Max Carry Weight*, *Min / Max Medkits*, *Min / Max Army Medkits*, *Min Sellable Condition*.
  * Captions: `MAX CARRY WEIGHT`, `MIN HOURS ASLEEP`.
  * Texts: `PEAK / MIN HIT PROTECTION`.
  * 22 value labels: `Max health`, `Max stamina`, `Max vault height`, …
* **Panel value line** (`display.valueLabel`, shown under the title as `<label> · <value>`) gets the same style rules:
  * `Health recovery strength` (was *multiplier*)
  * `Share of bonus gear` (was *Relative mix weight*)
  * `.45 ACP share` / `5.45×39 mm share` / `12×70 buckshot share` / `Army Medkit share` (was *… Weight*, with *x*)
  * `Hunger / Fatigue / Bleeding stage starts at` (was *state threshold*)
  * `Stamina while jogging / running / sprinting …` (was *internal Run state*)
  * `Pack size` (was *species encounter cap*)
  * `Weapon weight` / `Armor weight` (capitalized)
* The style gate now checks value labels (tech speak, ×, leading capital), *Minimum / Maximum* in names and value labels, and `MINIMUM / MAXIMUM` in UI captions.

## 2026-11-18 — CURRENT: Vanilla clause format — en-dash pairs, `s` / `min`

* Neighbouring difficulties merge with an en dash in every `Vanilla:` clause, pairs included: `Novice–Stalker 1×`, `Stalker–Veteran 1×` and `Veteran–Master 0.75×` (was *Novice and Stalker …*). This covers 13 texts: explosions, your weapon damage, healed hits, bleeding severity, HP regen strength, bonus packs (card too), Rare coupons, trader buy / sell, and upgrades.
* Times after a number are `s` / `min`, as on the boards. 16 texts changed, among them `Vanilla: 1× (30 s)`, `5 s`, `300 s (5 min)` and `ON allows up to 30 min`.
* The style gate enforces both (`\d seconds|minutes` and `Novice and Stalker`-style pairs inside `Vanilla:`).

## 2026-11-18 — CURRENT: `Vanilla:` always second, no repeated Higher = in WHAT IT DOES

* There are 20 rationales where `Vanilla:` used to come later and now follows the first sentence: combat damages and health, headshots, hit protection, Psy waves and phantoms, five mutant health cards, hunger and fatigue rate, radiation build-up and bleeding severity. Sentences that repeated WORKS WITH were dropped (*Pair it with WEAPON DAMAGE…*, *Headshots get an extra boost…*, *Mutant toughness is set separately…*, *Works together with PEAK HIT PROTECTION*, *Combine with a short spawn interval…*).
* 12 rationales lose their `Higher = … / Lower = …` sentence, because HIGHER / LOWER already says it. These are hit protection, mutant special moves, Psy waves, sleep threshold, bleeding severity, corpse scarcity, trader buy / sell prices, broken item value, ammo and med stock, and starvation interval.
* The style gate enforces both: `Vanilla:` after exactly one sentence, and no `Higher =` sentence in WHAT IT DOES when HIGHER / LOWER opens with one.

## 2026-11-18 — CURRENT: WORKS WITH second pass, no vanilla values in HIGHER / LOWER

* ~65 more WORKS WITH texts rewritten to the *Only … / Stacks with … / Separate from … / Multiplies with …* shape. This covers stamina costs, melee and vault, water and energy drinks, alcohol, bleeding stages, fatigue, starvation, the Psy encounters, item weights, prices, ammo and grenade boxes, Flycatcher, Soap Bubble and Fireball, and the Psy drain.
* UI and tech talk is gone: *Horizontal / vertical handles*, *Moves in 1% steps*, *Set on the … board*, *yaw and pitch*, *particle behavior*, *collision checks*, *child controls*.
* All seven raw anomaly damages now read `Multiplies with GLOBAL ANOMALY DAMAGE. Only this anomaly type changes.`
* HIGHER / LOWER no longer repeats vanilla numbers. Examples: drink durations (`Higher = the bonus lasts longer, up to the drink's main effect.`), Vinca, beer and vodka strength, grenades per box, Psy wave timing, phantom count and gear wear, and the anomaly base damages; the per-difficulty figures stay in WHAT IT DOES.
* The style gate now flags `vanilla <number>` / `vanilla Master` in HIGHER / LOWER, plus the new weak WORKS WITH openers (*Pair this*, *Use*, *Leave the*, *Sits beside*, *Set on*, *Moves in*, *Horizontal*, *Does not*).

## 2026-11-18 — CURRENT: every WORKS WITH filled, CAPS names point at real controls

* **No empty WORKS WITH**: 30 rows filled in the same shape. These are Healing Amount (bandage), Action Costs (sprint), Item Values, the Master radiation stamina cost, Bloodsucker / Newbie anchors, six mutant health rows and 14 mutant part chances. The four base-price rows drop *Same on every difficulty* (`PRICES TRADERS PAY and PRICES YOU PAY still apply on top.`).
* **Medical smart-loot twins**: the label *{Item} Odds (weighted picks)* becomes *{Item} Odds (Smart Loot)*. The texts now say what the player sees: `The same BANDAGE ODDS cell, applied to Basic and smart loot stashes too…` / `Always equal to BANDAGE ODDS…`.
* **CAPS names fixed**: *LOW-HP REGEN LOSS* → `LOW-HP RECOVERY RATE`. The energy drink regen now names `ENERGY DRINK STAMINA GAIN`, `ENERGY DRINK FATIGUE RELIEF` and `ENERGY DRINK REGEN DURATION` in full.
* Style gate adds three rules:
  * labels are linted too;
  * WORKS WITH may not be empty;
  * every CAPS name in a panel text must be a control label or a caption the UI draws (trailing ON / OFF allowed).

## 2026-11-18 — CURRENT: retired hidden settings load at vanilla; unit case on boards

* **Retired hidden settings**: `loot.stashMixAmmo`, `loot.stashMixGrenades`, `loot.standardStashChanceScale` and `loot.rareStashChanceScale` have no control, so loading a preset now keeps them at vanilla 1× (`RetiredHiddenPresetIds`). Older preset values for them are ignored; factory presets were already 1×. See `docs/RETIRED-HIDDEN-SETTINGS.md`.
* **Unit case**: a unit right after a number is lower case: `80 kg` (carry ruler, HERCULES CARRY), `12 pts` (healing radar), `40 rad`, `fatigue pts` / `0 pts – 100 pts` (SLEEP THRESHOLD), `MEDIUM AT 40 pts` (stage captions), `SLEEP AVAILABLE 60 pts`. A unit on its own line under a dial is a CAPS word: `BLEED POINTS`, `PSI POINTS`, `PER SECOND` (was `BLEED PTS`, `PSI PTS`, `PTS/S`).
* Vault height shows **cm**, the game's unit (was `uu` / *height units*); `Vanilla: 130 cm`.
* Times: `~1h 5m 20s` with spaces; a single unit is `45 s`.
* The style gate flags upper-case units after a number in UI code.

## 2026-11-18 — CURRENT: WORKS WITH names the scope and the partner

* ~110 WORKS WITH texts rewritten to one shape: `Only <scope>. <CAPS control> is separate.` / `Stacks with …` / `Multiplies with …` — e.g. `Only Chimera health. Other combat settings are separate.`, `Only how fast radiation fades. RADIATION ACCUMULATION sets how fast it builds.`, `BONUS GEAR COVERAGE picks which stashes join; BONUS CHANCE checks each item. Rank limits still apply.`, `Only Snork packs. Other mutants keep their own size.`
* Mouse tips moved out of WORKS WITH (heal-time *Drag this item's TIME column*, radar *right-click that point*) — CONTROLS already says them. *Affects eligible …* → `Only medical items in Standard stashes. …`; trader stock rows point to AMMO / MEDICAL SUPPLY.
* `tools/audit_panel_text_style.py` enforces it (`WORKS_WITH_BAD` openers; *right-click*, *drag this*, *radar point*, *eligible*).

## 2026-11-18 — CURRENT: HIGHER / LOWER opens with the direction

* Every HIGHER / LOWER text now opens with `Higher = …` / `Lower = …` or with the value that sets it (`0 = …`, `1× keeps …`, `100% = …`, `OFF …`) — ~60 rewritten: fatigue aim / reload penalties, Master healing cuts, water drains, Passive HP Regen, trader prices, satiety, drunkenness, heal times, vault height, sprint / aim regen, dropped weapon condition, medkit MIN / MAX, EXTRA STASH GEAR rows, repair-by-reputation, raw anomaly damages, artifact luck / count, human and mutant group sizes (*Higher = bigger groups can show up*; the vanilla caps stay in WHAT IT DOES), NPC sight / alert memory.
* `tools/audit_panel_text_style.py` enforces the opener (`LOGIC_OPENERS`); `alife.mutantSpawn.generic` (not used, no control) joins the skip list.

## 2026-11-18 — CURRENT: "vanilla" everywhere, MIN without a dot

* Panel texts say **vanilla**, never *original* (vodka radiation, Vinca / Hercules / Psi-block durations, medkit MIN / MAX, weapon / armor weight, Passive HP Regen, sleep healing, BUY restriction rows, stash odds / range meanings): e.g. `1× keeps vanilla weight. 0× makes them weightless; 2× doubles their weight.`, `0 means stashes never give it; 5 keeps the vanilla maximum.` HIGHER / LOWER of medicine durations and sleep healing no longer repeat the vanilla value (`Set in real seconds.`, `Higher = sleep heals more; 0 HP means sleep doesn't heal at all.`).
* Board caption `MIN SELLABLE CONDITION` (was `MIN.`), like MIN / MAX HP / MAX STAMINA; startup error *could not load its settings list* (was *parameter catalog*).
* Style gate adds two rules: *original* → vanilla (except *original spots* of shuffles) and a space before seconds (`45 s`).

## 2026-11-18 — CURRENT: style gate covers every on-screen string

* `tools/audit_panel_text_style.py` now also scans every string literal in `Controls/`, `ViewModels/` and `PresetService` (boards, panel blocks, dialogs, preset load errors), with interpolations blanked; only the modder-facing build summary (*BPatch CFG files / CFG edits*) is allowed.
* Fixed what it found: TechnicalDisplay rows for the shuffles / detectors / blueprints / Healed Damage Counts (*Moves scopes, suppressors … between matching spots* instead of *Redistribute … across compatible world locations*, no *source-verified* / *audited* / *tracker*), mutant part meaning (*Each mutant you kill has this chance to leave one part*), NEED BOOST appendix (*turn up* not *roll*), `Global anomaly damage: …×`, practical examples (*stashes that have it*), build dialog (*No setting differs from vanilla for the selected base difficulty*), preset errors (*setting* / *item* instead of *parameter ID* / *SID*, *NEED BOOST* without *Corpse SmartLoot*), board fallbacks (*SETTING UNAVAILABLE*, *Nothing to show here.*).
* The panel's third section is called **WORKS WITH** on screen; docs and the style guide now use that name (was *WITH OTHER SETTINGS* in docs only).

## 2026-11-18 — CURRENT: panel text style is a gated structure

* New style guide `docs/PANEL-TEXT-STYLE.md`: per-control structure (WHAT IT DOES = effect → `Vanilla:` → feel → master hint; HIGHER / LOWER = direction only; WITH OTHER SETTINGS = CAPS cross-references; CONTROLS = hands + one reset sentence), format rules (× / % / raw units, spacing, – and →, CAPS names) and a tech-speak → player-words table.
* New release gate `tools/audit_panel_text_style.py` (in pre_release): scans rationale / logic / interaction of every panel-reachable control, NPC LOOT cards and CONTROLS help for tech speak (CFG, native, entries, pools, rolls, picks, state, bundle, layer, component, internal ids, dev notes …), letter-x multipliers, hyphen ranges, `->`, multi-paragraph rationales, missing `Vanilla:`, missing `Only works while … is ON.` and over-long texts. `--report` lists all hits.
* The first run found 57 hits; all fixed (stash odds cells *never turns up* instead of *disables that roll*, fatigue / starvation / severe-fatigue *component* / *bundle* / *state* wording, Master healing and starvation delay / GUNS TO FIND master hints, Healed Damage Counts and Mutant Spawn Count `Vanilla:` lines, artifact *roll* wording, HEALING ITEM EFFICIENCY REDUCTION help, RARE GEAR *second roll*).

## 2026-11-18 — CURRENT: player-voice pass, second round (~55 texts)

* HIGHER / LOWER and WITH OTHER SETTINGS no longer speak about *states*, *bundles*, *layers*, *components*, *actor-level* or *configured* values: e.g. `Higher = a stronger second wind`, `Applies whenever you're severely tired`, `Once you're severely tired: −20% max stamina, −20% carry weight, +55% recoil …`, `Higher = HP regen waits longer after you get hurt`, `The base heal and this Master cut multiply, so changing both stacks up.`
* Movement-state stamina rows explain the state in play terms (*something slows you down (heavy load, injury)*, *the game switches to it by itself; there's no key*).
* Standard / Rare stash odds cells start with `How often … stashes have …` (was *Scales the chance of …*); Weapon Jam Rate puts `Vanilla:` right after the first sentence like every other row.
* Audits follow: headshot logic keeps `1.0×`; Standard meds caveat pinned to `bandages 40%`.

## 2026-11-18 — CURRENT: player-voice pass on the longest texts

* MUTANT AGGRESSION (25 species rows): WHAT IT DOES is `How often <species> use their attacks/abilities — <moves>. Vanilla: … Higher = less breathing room between them.` (variant lists, *2× = twice as often; 0.5× = twice the wait* and *The card shows the wait …* dropped — the card says it). HIGHER / LOWER: `2× halves every pause between these moves; 0.5× doubles it.` (was *Each attack has its own wait (cooldown) … scales the waits of all the family's attacks*).
* Rewritten short in player words: Explosion Damage, Scientific Medkit healing, AMMO / MEDICAL SUPPLY logic and interaction, Well-Fed Stamina Bonus, Mutant Parts Cost, Basic Grenades Chance, Starvation / Radiation mechanics (*Once you're severely hungry: actions cost +200% stamina, you lose 4 HP every 10 s …* instead of *this bundle adds … on a 10-second interval after its delay*), Healed Damage Counts, Healing Item Efficiency Reduction, Bleeding Severity, Dropped Weapon Condition, Stash Supply Reduction, Extra Stash Gear.

## 2026-11-18 — CURRENT: SMART LOOT texts in player words

* One idea everywhere: smart loot is **the Zone's helping hand** — stashes and bodies slip in what you are running low on. STASH SMART LOOT: `The Zone's helping hand: stashes slip in extra meds, ammo for your guns, food and grenades when you're running low. Vanilla: ON. OFF = stashes hold only their normal loot.` NPC SMART LOOT: `The same helping hand on bodies: dead stalkers may carry a bonus pack of meds, ammo or water you're short on.`
* EXTRA LOOT WHEN STOCKED / WHEN LOW, the four SMART LOOT GIVES checkboxes, BONUS PACKS and the BONUS PACKS card are rewritten short and in the same voice (no *spawn chances*, *roll count*, *zeroes*, *sets of every ordinary (non-quest) stash*).
* Fixed a wrong claim: WHEN STOCKED said the Basic MEDS / FOOD / DRINKS odds cells still apply to smart loot — they don't (since SMART LOOT GIVES); only SUPPLY REDUCTION does.

## 2026-11-18 — CURRENT: CONTROLS help — one reset sentence, no stale descriptions

* Reset hints follow one pattern: `Right-click one <bar | track | column | handle | marker | species | rank | category> to reset it; R resets <the whole board | all N>.` (was *Press R with the panel focused to reset the group*, *right-click to reset one source, or press R to reset this card*, *restore its starting setting*, *reset the selection*, *the price group*, *five physical categories*).
* DAMAGE BY ANOMALY help no longer says the bars are *% (100% unchanged)* — they set raw BASE damage (tick = vanilla); EFFECTIVE includes GLOBAL ANOMALY DAMAGE before protection.
* MEDICAL HEALING help: `Each medicine has HEAL, BLEED and TIME columns; four RAD columns … set radiation removal.` (was *source clusters … edit independent effects*); BLEEDING help drops the dev note *not clickable / no death-time simulation*.
* Range / choice help: `Arrow keys make small changes; Home/End jump to the limits.` / `Arrow keys cycle through the choices.`

## 2026-11-18 — CURRENT: seconds, axis captions, separators

* Single time readouts put a space before the unit like HUMAN TACTICS and the panel texts: `45 s`, `0 s`, `START 3 s` on the consumable / drink timelines, water and energy-drink duration knobs and hunger/fatigue timers (compound clocks such as `~1h05m` keep their compact form).
* Meter axis captions share one form: `HUNGER POINTS (0–100)`, `FATIGUE POINTS (0–100)`, `BLEEDING POINTS (0–100)` (was `0-100` / `BLEEDING POINTS  /  0-100`).
* Row-card value lines and practical examples use ` · ` as separator, `→` for vanilla → current and en dashes for ranges (`Example · Bandage: 40% vanilla → 20% current`, `Vanilla: Novice … · Stalker …`), instead of ` - ` and `->`.

## 2026-11-18 — CURRENT: × everywhere; typography pass

* **Multiplier sign is `×` in every readout**, not the letter `x`: board values, axis ticks, min/max captions, panel CURRENT values, MUTANT AGGRESSION / HUMAN TACTICS / AWARENESS readouts (`1.4× · …`), TRADER STOCK supply, ALife radars, item price radar, anomaly dials, unit `×` on the water / fatigue-relief rulers, and the build-error / preset-error messages. `HumanCombatPolicy.WithoutFactor` strips a leading `… ×` factor. Catalog strings follow (44). ReadoutInk is unchanged (only digits turn gold; `×` stays in the unit colour).
* Typography: en dash in numeric ranges (`9–12`, `0–90%`), no *UI masking range* wording, RGD-5 AMOUNT / BASIC GRENADES CHANCE / LOW HEALTH MECHANICS / BONUS GEAR COVERAGE named in caps where texts said *Amount*, *Master penalties*, *Coverage*; Rare coupon logic no longer repeats the vanilla line; NPC SMART LOOT rationale explains the switch in player words.

## 2026-11-18 — CURRENT: HUMAN TACTICS texts in seconds, help names in caps

* HUMAN TACTICS rows (grenades, suppression, flanking, push, camping penalty) read out pauses in seconds on COMBAT MINUTE, so their texts no longer talk in × (*2× = twice as often*, *The card shows the resulting pause … at 1×*): `Vanilla: Novice–Veteran every 20–35 s per squad, Master every 10–17 s. Shorter pause on COMBAT MINUTE = they do it more often.` HIGHER / LOWER: every enemy rank's pause changes together.
* CONTROLS help names controls in caps (EXPLOSION DAMAGE, MAX STAMINA, STAMINA REGEN, VAULT HEIGHT, MAXIMUM CARRY WEIGHT, STARTING COUPONS, WEAPON DAMAGE, HEADSHOT DAMAGE, JAM RATE).
* World removal texts say *bar* (the controls are bars, not sliders); Healed Damage Counts names PEAK / MINIMUM HIT PROTECTION instead of *the repeated-hit protection system*.

## 2026-11-17 — CURRENT: control references in caps, anomaly damage texts

* Every reference to another control inside WHAT IT DOES / HIGHER / LOWER / WITH OTHER SETTINGS is written in caps like the board draws it (95 references: GLOBAL ANOMALY DAMAGE, NATURAL BLEEDING RECOVERY, BONUS CHANCE, BASE REPAIR COST, PEAK HIT PROTECTION, …), so a control name is always recognisable as one.
* DAMAGE BY ANOMALY base-damage bars: HIGHER / LOWER reads `EFFECTIVE = BASE × GLOBAL ANOMALY DAMAGE, before your protection. The vanilla base 30 gives about Novice 9, …` (was *pre-protection output … game setting written for this anomaly*); Electro gains the same line. WITH OTHER SETTINGS no longer says *keep this at 100%* on a raw-damage bar.

## 2026-11-17 — CURRENT: endpoint units and duplicate vanilla lines

* "0 removes it" style endpoints use the control's unit: `0% removes it` on Master / severe-fatigue / starvation / well-fed / radiation penalties, `0× removes them` on the AMMO TYPE MIX calibers, `0× makes it free` on Guide Travel Fees (raw anomaly base damages keep plain `0`).
* HIGHER / LOWER no longer repeats the vanilla values already in WHAT IT DOES: Health Regen Strength and Master Bandage / Medkit / Army Medkit Healing (the Master lines also disagreed: *about 49 HP* vs *about 50 HP*). Stash medical cells say *vanilla odds*; Med Drops says `Vanilla: 1×.`

## 2026-11-17 — CURRENT: Vanilla values carry the readout unit

* `Vanilla:` now uses the same unit as the control's readout: Peak / Minimum Hit Protection in % (`Novice 100%, Stalker 75%…`, readout `% strength`), Low-HP Recovery Rate `1 HP/s` (was *100%*), Hunger / Fatigue / Bleeding / Radiation rates `pts/s`, hunger / fatigue / sleep thresholds `pts`, Starvation Damage Interval `10 seconds`, bleed-removal and anti-rad amounts `bleed pts` / `rad pts`, Stamina Regen and Boost Strength `stamina/s`, Psi Block / Vinca `+10 psi pts` / `+10 bleed pts`, Corpse Scarcity `0%`.
* Multiplier boards that also show the real amount state both: mutant health `Vanilla: 1× (500 HP)`, human squads `Vanilla: 1× (3 NPC)`, mutant groups `Vanilla: 1× (by your rank …: 2 / 3 / 5 / 6)`.

## 2026-11-17 — CURRENT: texts use the unit the control shows

* When a control reads out `1x`, its WHAT IT DOES / HIGHER / LOWER texts now speak in × too (was %): Psy Phantom Spawn Interval / Count / Gear Damage, Energy Drink Fatigue Relief, Radiation Damage, Prices Traders Pay / You Pay, Upgrade Cost, Main / Side Quest Coupons, Glass Shards Bleeding / Health Damage, Psy Drain Strength, Weapon Wear per Shot, Guide Travel Fees, Base Repair Cost (`0.7×`), Mutant Parts Cost, the item-price categories, Bleeding Severity, Ammo / Grenades per Box. Duration controls state `Vanilla: 1× (30 seconds)` etc.; Water cost cut `Vanilla: 1× (−10%)`; artifact knobs `Vanilla: 1× (25% + 15% bonus)`.
* Raw-number controls speak in numbers: Clicker / Soap Bubble / Fireball / Diamond health damage (`100 keeps vanilla; 0 removes it; 200 doubles it`).
* Percent controls keep % (Master healing lanes, Flycatcher, stash odds). Flycatcher logic no longer quotes raw effect values.
* SEVERE FATIGUE board: AIM SWAY and SHOT SPREAD read `+40%` / `+50%` like RECOIL and the panel (was `0.4x` / `0.5x`).
* Panel texts write the multiplier sign as `×` everywhere (37 texts had `1x`).

## 2026-11-17 — CURRENT: Master toggles, medicine labels, NPC LOOT cards

* **Master boards:** panel titles now read what the toggle draws — `Starvation Mechanics`, `Severe Fatigue Mechanics`, `Low Health Mechanics`, `Healing Item Efficiency Reduction` (was *Master … Penalties* / *Master Consumable Effect Penalties*); every text that referred to them uses the drawn name (`Only works while STARVATION MECHANICS is ON.`, `… while HEALING ITEM EFFICIENCY REDUCTION is ON`).
* **Consumable labels = board tokens:** `Energy Drink Regen` (board ENERGY DRINK REGEN), `Psi Block Protection` (PSI BLOCK PROTECTION), `Vinca Bleed Regen` (VINCA BLEED REGEN). SLEEPING board track `HP RESTORE` (was *HEALTH RESTORED*, label Sleep HP Restore). The three short-drink duration labels stay as locked.
* **NPC LOOT cards** (`NpcLootCards`): each card text is one paragraph with the shared `Vanilla:` sentence; NEED BOOST no longer describes the retired checkbox (needs SMART LOOT ON and one bonus pack; R resets to 1×). Appendix headings name the drawn controls (MOD ITEMS — WORLD, MOD LOOT SCARCITY — CORPSE); the MED DROPS appendix drops its heading (the panel title already says it). DROPPED WEAPON CONDITION rationale states `Vanilla: 25–50%`.

## 2026-11-17 — CURRENT: panel titles for board anchors, master hints, board/label names

* **Own panel title for board anchors** (`ParameterViewModel.OwnPanelTitle`): a control whose catalog label doubles as its board name shows its own name in the panel — Bandage Healing, Sprint Stamina Cost, Consumable Cost, Electro Base Damage, Blind Dog Part Chance, Newbie Human Group Size, Bloodsucker Spawn. Catalog labels (board names) unchanged.
* **Every control that needs a master switch says so** in WHAT IT DOES: `Only works while X is ON.` added to 23 texts (STASH SMART LOOT knobs and checkboxes, EXTRA STASH GEAR rails, NPC SMART LOOT ammo pack, Master starvation / severe fatigue / radiation penalties), same sentence as Master Low-HP Regen Loss already had.
* **Board token = panel title**: CORE HEALTH `REGEN STRENGTH` (was *RECOVERY MULTIPLIER*), SEVERE FATIGUE `STAMINA LOSS` / `CARRY LOSS` (was *LOST*); labels `Severe Fatigue Shot Spread` (was *Bullet Spread*, board SHOT SPREAD) and `Max HP` (was *Max Health*, board MAX HP). CORE HEALTH help names the tracks as drawn.

## 2026-11-17 — CURRENT: one Vanilla format, one paragraph, no file/engine names

* **WHAT IT DOES is one paragraph** for every control (24 combat / survival texts had a second paragraph).
* **One `Vanilla:` format:** `Vanilla: X.` when it is the same everywhere (no *on every difficulty*), otherwise `Vanilla: Novice a, Stalker b, Veteran c, Master d.` with equal neighbours merged (`Novice–Veteran 1×, Master 2×`, `Novice and Stalker 100%, …`). 53 rationales normalized; HUMAN TACTICS keep their seconds wording.
* HIGHER / LOWER and WITH OTHER SETTINGS no longer name game files, effect IDs or fields (AIGlobals.cfg, WeatherSettings, BandageHealing2, CinnamonDegenBleeding, HerculesWeight, PSYBlockerIncreaseRegen, KeepNew, MinSpawnChance, ClickerAnomalyHit, CheapNoFresh, SlowRun) or dev notes (*needs an in-game acceptance test*, *verified*, *when you build the mod*).
* Hunger thresholds say LOW / MEDIUM / SEVERE like the board (was STRONG / *Hunger Ladder*); labels `Low Fatigue Aim Delay` (was *Light*), `Severe Fatigue Aim Sway`, `Master Severe Fatigue Penalties` (no hyphen, like their siblings).

## 2026-11-17 — CURRENT: VANILLA instead of GAME ODDS; panel titles = board names

* Board captions read `100% = VANILLA` (ADJUST ODDS, MEDICAL COMPOSITION) and `100% = VANILLA · 0% = REMOVED` (TRADER STOCK); was *GAME ODDS*. Panel texts follow: `Vanilla: 100%` (no *= the game's odds* tail), *keeps vanilla odds*, *X% of the vanilla odds*, *1× keeps vanilla timing / spread*.
* Panel titles (catalog labels) now match what the board draws: Shuffle Loose Weapons / Shuffle Attachments / Shuffle Blueprints; NPC LOOT knobs Corpse Scarcity, Med Drops, Ammo Pack Size, Bonus Packs; Army Medkit Mix; ADJUST ODDS cells `{Tier} {Category} Odds` with the grid's category names (Meds, Food, Drinks, Ammo, Grenades, Coupons) and the two real-chance cells `Basic Grenades Chance` / `Rare Coupons Chance`; RGD-5 Amount; Ammo Amount. IDs unchanged.
* Every text that pointed to an old name now uses the new one (BONUS PACKS, RGD-5 AMOUNT, Shuffle Loose Weapons, GUNS TO FIND), including the build error when EXTRA STASH GEAR and Shuffle Loose Weapons are both on.

## 2026-11-17 — CURRENT: gamer-facing panel texts (WHAT IT DOES, HIGHER / LOWER, WITH OTHER SETTINGS, CONTROLS)

* Every panel section is player-facing, so engine words are gone from the texts a selected control shows: no *native*, *CFG*, *writer*, *SID*, *MinCount/MaxCount*, *DispersionRadius*, *HearingDistanceCoef*, *authored*, *SmartLoot package / generator branch* (≈70 texts, 31 of them the TRADER STOCK category lines).
* Cross-references name the controls as they are drawn today: PRICES TRADERS PAY / PRICES YOU PAY (was *Trader Buy/Sell Price*), GUNS TO FIND (*World Weapon Density*), AMMO AMOUNT (*One Ammo Quantity*), AMMO BOX CONTENT DISTRIBUTION, AMMO BOXES, REGEN DELAY, GLOBAL ANOMALY DAMAGE, BOOST STARTS BELOW / BOOST STRENGTH / BOOST DURATION, WATER / ENERGY DRINK STAMINA GAIN, RADIATION REMOVAL, BLEEDING SEVERITY, RADIATION STAMINA PENALTY, MASTER STARVATION PENALTIES, STAMINA REGEN, MAX STAMINA, BASE REPAIR COST, AMMO PACK SIZE, SMART LOOT, MED DROPS.
* "Vanilla:" is stated the same way everywhere (NPC SMART LOOT gains `Vanilla: ON`; energy drink / water / radiation texts say `Vanilla: 1×`); the TRADER STOCK anchor drops its generic intro and reads like its sibling cells.
* CONTROLS help for HUMAN TACTICS, HUMAN AWARENESS, NPC LOOT, WORLD LOOT, STASH SMART LOOT, BONUS GEAR, LOW HEALTH and REPAIR is shortened to what the hands do; the NPC LOOT / MOD ITEM appendices are rewritten the same way.
* The separate WHAT THIS VALUE MEANS block no longer repeats the Basic RGD-5 / Rare coupon caveat already in the panel.

## 2026-11-17 — CURRENT: factory presets tuned for the newest controls

* All 12 factory roles now give the newest boards real role values (HUMAN TACTICS / AWARENESS, MUTANT AGGRESSION, ARTIFACT HUNTING, STASH / NPC SMART LOOT, REMOVE ARMORS / LOOSE ARTIFACTS, Army Medkit in boxes, HEAL TIME, weight) plus TRADER STOCK odds and RARE GEAR where the role calls for it. No UI or writer change; matrix and reasons in docs/FACTORY-PRESETS.md and `tools/factory_preset_thematic_2026_11_17.json`.

## 2026-11-17 — CURRENT: STASH / LOOT consistency review (texts, SmartLoot inputs)

* Hidden Standard/Rare stash ammo mirrors (`loot.mediumStashAmmoQuantity`, `loot.expensiveStashAmmoQuantity`) name the real control **AMMO AMOUNT** (was *AMMO QUANTITY*) and use the multiplier grammar `0.25x–2x` / `1x` (was `25-200%` / `100%`).
* Hidden `loot.standardStashChanceScale` / `loot.rareStashChanceScale` interaction text says what they are: legacy compatibility-only, no visible control, older presets can still set them (was a reference to a non-existent *NATIVE* readout).
* NPC LOOT help (MOD ITEM REMOVAL — CORPSE) names **SMART LOOT** instead of the retired *Extra Corpse Loot*.
* STASH SMART LOOT board redraw inputs no longer list the six Basic `loot.stashMix*` cells: since SMART LOOT GIVES they do not reach SmartLoot (code and comment now agree). No value, writer or preset change.
* Open finding (user decision): four hidden legacy ids still reach the CFG when an older user preset sets them, with nothing on the board showing it — `loot.stashMixAmmo`, `loot.stashMixGrenades`, `loot.standardStashChanceScale`, `loot.rareStashChanceScale`. Factory presets keep them at 1. See docs/STASH-LOOT-CONSISTENCY-2026-11-17.md.

## 2026-11-17 — CURRENT: ADJUST ODDS without the CHANCE tag

* STASH LOOT MIX → **ADJUST ODDS**: the quiet `CHANCE` tag before the Basic GRENADES and Rare COUPONS rails is removed (redundant: row label, % readout and vanilla tick already say it); those rails now start at the same x as every other cell. The header is just `100% = GAME ODDS` (the former `· CHANCE = REAL %` referred to the tag). Supersedes the tag in the 2026-11-16 STASH consistency entry. Values, 5% grid, writer and presets unchanged; the CONTROLS help names the two real-chance cells instead.

## 2026-11-17 — CURRENT: TRADER STOCK consistency review (text fixes)

* **AMMO / MEDICAL SUPPLY** interaction text no longer claims the supply "does not alter availability chance": below 1x stacks shrink first and only offers already down to 1 turn up less often (`SupplyOddsFactor`), exactly as the logic text and the board help say. The pointer to the per-category control now names the board's **AMMO / MEDICAL rail of each trader type** (the former "odds sliders" wording referred to controls that do not exist). No value, range, preset key or writer change.
* Legacy BUY restriction labels (hidden, still saved and written for old presets; shown in change lists and the CLEAR notice context) use the same player-facing role names as TRADER STOCK: **Shopkeeper Buys …** (was *General Buys …* and the anchor *Trader Buys*) and **Stalker Buys …** (was *Generic NPC Buys …*); descriptions say shopkeepers / medics / bartenders / technicians / stalkers you can trade with. IDs unchanged.
* TECHNICIAN stays without a chip (user decision): in game, technicians sell upgrades, not items. The 15 base-game technician TradePrototypes do reference Attachments generators (141 source rows), but those are not a player-facing shop, so the locked rule "TECHNICIAN is not edited: only Bolshak (DLC1) sells items" stands unchanged. See docs/economy/TRADER-STOCK-CONSISTENCY-2026-11-17.md.


## 2026-11-17 — CURRENT: GUNS TO FIND displays possible-spawn coverage

* WORLD ITEM SPAWNS → WEAPONS: the numeric right readout for `loot.worldWeaponDensity` is **N% OF POSSIBLE SPAWNS**, not **N% density**. In the compact source-backed slider row, place **N%** at the top-right and **OF POSSIBLE SPAWNS** in smaller muted text directly beneath it; **GUNS TO FIND** stays left aligned. Preserve the existing 22-DIP rail offset, full rail width and reference tick; do not widen the card, introduce another frame, or move the controls below it.
* The formatted parameter value and the World Loot help text use the same gamer-facing meaning. This is shorthand for how many additional compatible weapon locations the density distribution fills after guaranteeing one of each of the 36 regular models; 0% still places 36 guns. The CFG ID, 0–100%/5% stepping, normal shuffle enable dependency, preset value and writer logic are unchanged.

## 2026-11-17 — CURRENT: DROPPED WEAPON CONDITION aligned with corpse knobs

* **NPC LOOT & EQUIPMENT:** the condition editor is titled **DROPPED WEAPON CONDITION**, matching its actual `loot.droppedWeaponCondition` source. The selected card title and catalog display label use the same wording (no implication that inventory/world weapons are affected). No numeric parameter, preset key, CFG writer, trader floor semantics or linked source changes.
* On the ≥600-DIP two-column NPC layout, **SCARCITY**, **MED DROPS**, **MOD LOOT SCARCITY**, and **DROPPED WEAPON CONDITION** share the same top and bottom edges: the range card uses the existing 88-DIP compact dial row height rather than the former 139-DIP ammo preview height. The narrow stacked fallback likewise uses an 88-DIP condition row. The next section follows the compact row with its existing 12-DIP gap.
* Inside the shorter condition panel, the title and read-only **TRADER ACCEPTS** threshold fit the top caption row, MIN/MAX and current percentages sit above the shared rail, and the 0–100% endpoints remain inside the bottom edge. Keep two native independently draggable handles, reference band, trader threshold dash, hover, keyboard and right-click reset. No extra labels or vertical empty space.

## 2026-11-17 — CURRENT: Source-gated COUPONS cells in STASH LOOT MIX

* The pinned STALKER 2.1 baseline has Basic (`GamePass_Stash_ItemGenerator_Cheap`) coupon **Weight** rows and Standard (`GamePass_Stash_ItemGenerator_Common_Var1`) coupon **Chance=0.1** rows only under native `EGameDifficulty::Easy, EGameDifficulty::Medium`; ranks Experienced/Veteran/Master are eligible, Newbie is not. Native `Hard/Stalker` has **no Basic/Standard coupon rows**. Rare contains coupon Chance rows for all four native difficulties (0.2 Easy/Medium, 0.1 Hard/Stalker).
* UI difficulty translation: **Novice → Easy**, **Stalker → Medium**, **Veteran → Hard**, **Master → Stalker**. Therefore, on **Veteran/Master**, both **ADJUST ODDS** and **ODDS PER STASH** show a plain muted `—` for Basic and Standard COUPONS; no invisible/disabled slider hit regions are registered. On Novice/Stalker both editable cells and source-derived odds bars remain. Rare coupons remain editable at every difficulty.
* Eligibility is computed from the writer-backed `StashSourceGroups` entries via `StashItemAuthored` (rank/difficulty, positive native selection), not hard-coded UI-difficulty names. The six category rows and column alignment remain fixed. Switching Base Difficulty Preset updates visibility; previously saved coupon values remain intact, including when inactive. No writer routes, parameter IDs, factory presets, source values or tier-wide quantities are changed.
* No synthetic coupon SmartLoot is added: source SmartLoot prototypes have **zero** money SIDs. The Basic and Standard coupon rationale text is updated accordingly. Source acceptance remains subject to in-game validation.

## 2026-11-17 — CURRENT: Gamer-facing description for Shuffle Loose Weapons supply

* In **WORLD ITEM SPAWNS → WEAPONS**, the dependent `loot.worldWeaponDensity` slider directly beneath **Shuffle Loose Weapons** now reads **GUNS TO FIND** instead of **Density**. Keep its compact Stamina Usage-style label-left, value-right, single-rail layout, native 0–100%/5% steps, original reference tick and muted/locked behavior when shuffle is disabled.
* The parameter's rationale/description clarifies the gameplay: more means more compatible loose-gun locations remain populated, lower means fewer guns to discover, 100% fills all eligible locations, and 0% still preserves one of each of the 36 regular models. Quest, unique and NPC guns are not changed. No new copy, baseline/Vanilla labels or extra panels were added to the card; CFG ID/writer/presets remain unchanged.

## 2026-11-17 — CURRENT: STASH SMART LOOT top-left master and borderless knobs

* Master `loot.stashSmartLootEnabled` checkbox and **STASH SMART LOOT** caption occupy the upper-left corner (12-DIP local title-row origin, canonical `DrawWorldCheckRow` checkbox chrome and caption-wide click target). They are no longer centered above the knobs.
* Two frameless, centered, source-backed dials: **EXTRA LOOT WHEN STOCKED** (`loot.stashSmartStockedChance`, player's supplies plentiful, source `MinSpawnChance`) and **EXTRA LOOT WHEN LOW** (`loot.stashSmartShortChance`, player's supplies depleted, source `MaxSpawnChance`). The rectangular panel outlines around individual knobs are removed; dial geometry, native 0–2×/0.05× range, central figures, reference ticks, hover and right-click reset are unchanged. These names describe bonus-set **chance**, not quantities. The single outlined MEDS/AMMO chance-of-set preview beneath the knobs remains.
* Preserve centered compact two-dial alignment and existing responsiveness; no additional explanation captions or Base/Vanilla readouts in the visual controls. Historical STASHES labels in older sections below are superseded by this entry.

## 2026-11-17 — CURRENT: Single NPC SMART LOOT master for NEED BOOST

* NPC **SMART LOOT** has one master ON/OFF checkbox in its title row. Its **NEED BOOST** knob has no checkbox or reserved checkbox-caption spacing; it keeps the existing 0–2× / 0.05× dial, FLAT endpoint, drag, wheel, keyboard and right-click reset. Master OFF dims and locks all Smart Loot-only controls, retaining the boost value for re-enable.
* Removed obsolete `NeedBoostEnabled` UI flag and the redundant preset sidecar `corpseSmartLootNeedBoostEnabled`. Loading an older preset ignores that retired flag; `corpseSmartLootNeedBoost` continues to save normally. Regular corpse SCARCITY, MED DROPS and independent MOD ITEMS controls are unaffected. Historical ON/OFF notes farther below are superseded.

## 2026-11-17 — CURRENT: Smart Loot cards own their ON/OFF master and all exclusive controls

* **NPC LOOT & EQUIPMENT:** one centered compact **SMART LOOT** sub-card now contains the master ON/OFF checkbox at the very top, all three independent Medicine/Ammo/Water bonus-package chips, the existing NEED BOOST dial without a separate checkbox, and the **AMMO PACK SIZE** slider with its original native caliber samples. These are the NPC SmartLoot-only inputs; they are not duplicated elsewhere. A single native source-backed `loot.npcSmartLootEnabled` (default ON) owns this scope. OFF replaces the selected difficulty's `EconomyDifficulty.CorpseSmartLoot` subtree with a blank assignment (no Medicine/Ammo/Water bonus packages), while keeping selected chips, NEED BOOST and ammo size stored. Turning it ON resumes the same saved choices; a deliberately empty chip selection remains valid while ON. Only bonus-smart-loot controls dim/lock while OFF.
* **Not Smart Loot:** regular NPC corpse **SCARCITY**, **MED DROPS**, **MOD LOOT SCARCITY**, weapon condition, and per-consumable Chance rows remain outside SMART LOOT and are unaffected by its master. The checkbox affects ordinary corpse optional SmartLoot only, not trader inventory, quest NPCs, weapon-attached ammo or normal corpse items.
* **STASHES:** the independent **STASH SMART LOOT** board continues to own **WHEN STOCKED**, **WHEN SHORT**, and the MEDS/AMMO chance-of-set preview. Its existing `loot.stashSmartLootEnabled` source-backed toggle is now integrated into the **top title row** as the single checkbox caption, removing the redundant repeated header/enable row. OFF keeps native SmartLoot stash groups disabled and its knobs saved, while Basic/Standard/Rare stash supply and medical composition stay independently editable.
* Compact responsive geometry: the NPC SMART LOOT outer card has one header line plus adjacent package selector, NEED BOOST knob and ammo-size rail. At 600-DIP+ content width, ordinary corpse knobs occupy the left half of the next row and the weapon condition range its right half; narrow widths stack without control clipping. No unrelated full-width editor or extra baseline/Vanilla captions.
* UI interactions: source checkbox uses canonical `BooleanCheckboxChrome` with whole-caption hit area and native hover glow. OFF prevents pointer, wheel and keyboard editing inside the disabled NPC Smart Loot area without altering stored values. Existing individual reset and `R` conventions remain; disabled ammo no longer emits an unused NPC_Ammo_Smart clone. `AllControlsPatchContract` now verifies OFF empty list, saved chip selection, inactive ammo output, re-enabling and the independent stash switch.
* The new source is a special native-list writer route, not a fake scalar BPatch: catalog 411 parameters, baseline 411 supported routes plus the two existing weather routes, 388 mounted probes. All changes are made together on main.

## 2026-11-17 — CURRENT: HUMAN AWARENESS review pass

* **MEMORY timer ring:**
  * It now sits a full gap (18 DIP) outside the 200 m ring, so at maximum SIGHT its handle no longer overlaps the SIGHT tip.
  * Dragging past 12 o'clock no longer jumps between the ends: from an almost full ring it stays full (3×), from an almost empty ring it stays at the minimum.
  * The caption sits 12 DIP outside the ring.
* **Layout:**
  * The wide-layout radar starts 68 DIP after the memory gap, so the MEMORY caption no longer leaves the board when the arc ends on the left half (it previously could, with the radar at x = radius + 24).
  * Radius is (width − 600) / 2, clamped to 90–150 DIP.
  * When the legend column is narrower than 250 DIP (700–760 DIP boards), its values are 1.5 pt smaller, so `spots you 80 m ahead, 25 m aside` stays on one line instead of being cut with "…".
* **Copy:** the FOG / RAIN / THUNDER rationales use the player voice ("How much rain covers your noise. Vanilla: 30% — in rain enemies hear you at 70% of the normal range…"). The CONTROLS help describes the radar handles and what the weather dials mean.
* Ranges, writer routes and presets are unchanged.

## 2026-11-17 — CURRENT: medical HEAL TIME check against the 2.1 source

* **Source confirmed (2.1 dump):** `GameData/EffectPrototypes.cfg` gives Duration = 1.0 and Charges = 4 for `BandageHealing2`, `MedkitHealing3`, `ArmyMedkitHealing4` and `EcoMedkitHealing4`.
  * Each item uses exactly one of these prototypes.
  * DLC1 does not redefine them.
  * The earlier "published observation" caveat is resolved: 1 s is the native value.
  * Writer `sourceRaw` is now the exact source spelling `1.0`.
  * HEAL TIME changes only Duration. The 4 charges and the total HP stay; the heal is spread over more seconds. Runtime pacing is still marked runtime_test_required.
* **TIME bar from 0 s:** the TIME bar is drawn from 0 s, like HEAL and BLEED are drawn from 0. Before, the scale ran 1–10 s, so the vanilla 1 s showed an empty bar. Drag mapping matches (0–10 s over the bar; snap clamps to 1 s).
* **Readouts:** HEAL / BLEED / TIME / RAD readouts gold only their digits (ReadoutInk); `s`, `HP`, `PTS`, `RAD` stay neutral. `MedicalHealingRadar.CreateText` now resolves ReadoutInk. `audit_readout_ink.py` also catches the multi-line `IsValueModifiedFromReference()\n ? FindBrush("AccentBrush")` pattern.
* **Copy:** the four rationales use the medical voice ("Vanilla: 1 s — almost instant. Longer spreads the same 70 HP over more seconds…"). Logic and support notes cite the 2.1 source.
* **Factory presets:** all 12 store the 4 HEAL TIME seconds (1 s) and the weather FOG / RAIN / THUNDER coefficients at their source values (406/406). `PreWeatherHealTimeFactoryBlobs` upgrades untouched stock copies.
* **Writer census:** RAIN / THUNDER NOISE are listed in `special.weatherHearing` and counted in `supportedParameterCount` (406). The "+2 outside the baseline" exception in `CfgPatchWriterService` is removed.
* **Audits:**
  * Pinned catalog counts live in one place, `tools/catalog_census.py`.
  * The source parser accepts the 2.1 `AISettings : struct.begin:` header.
  * All gates pass: static 23/23, cfg-routes 6/6, source 15/15, project consistency 0 FAIL.


## 2026-11-17 — CURRENT: per-item medical HEAL TIME in seconds

* MEDICAL ITEMS has **four item cards** (BANDAGE, MEDKIT, ARMY MEDKIT, SCIENTIFIC MEDKIT), each with exactly **three independently adjustable vertical bars** on its original chart lane: **HEAL** in HP, **BLEED** in points, **TIME** in seconds. The bars are narrow and evenly spaced, with non-overlapping pointer hit regions and alternating numeric-caption y positions to prevent collisions even at the 820-DIP minimum width. There is **no shared HEAL TIME horizontal track**, no additional top-level card and no duplicated baseline captions.
* The four direct-second IDs `health.bandageHealTime`, `health.medkitHealTime`, `health.armyMedkitHealTime`, `health.ecoMedkitHealTime` each edit `Duration` in `GameData/EffectPrototypes.cfg` at their corresponding `BandageHealing2`, `MedkitHealing3`, `ArmyMedkitHealing4`, `EcoMedkitHealing4` source. Each has **1–10 s**, steps of **1 s**, and a separately persisted value. The writer baseline maps each to a concrete `set` BPatch edit point with original reference `1`. The 1-second reference is the native 2.1 source value (Duration = 1.0, Charges = 4); in-game pacing still needs a local game test.
* Each bar supports click/drag and focused arrow keys, and **right click resets that bar alone**. **R** resets all HEAL/BLEED/TIME/RAD bars in the medical board. Modified numeric values use the canonical yellow; neutral values stay unaccented. This control does **not** change item use animation time, total HP `ValueMin`/`ValueMax`, bleeding removal, radiation removal, food healing or unrelated medical buffs.
* Older saved presets with shared `health.healTime` values migrate to the four new individual seconds if none of their per-item values are present; any explicit new per-item value wins. Preset migration clamps to 1–10 s. The old shared control is retired from the embedded catalog and no longer contributes to CFG output.
* The embedded writer baseline supported-source count is 406 (weather-hearing routes listed in special.weatherHearing since the same day). `AllControlsPatchContract` asserts four per-prototype Duration routes, complete 1–10 s contracts and updated 406 catalog/383 mounted-control counts.

## 2026-11-17 — CURRENT: centered weather-knob values and unambiguous vertical labels

* **FOG VISIBILITY**, **RAIN NOISE** and **THUNDER NOISE** retain the right-hand vertical column with 32-DIP-radius industrial 270° knobs. Each knob's current percentage is **centered inside its own dial**, using the matching native-knob readout typography (only modified numbers highlighted). There is **no numeric readout below the knob**.
* Each knob's **caption sits above its own dial**; the vertical cell pitch is now **132 DIP** (formerly 118 DIP). The 9-DIP outer tick extension plus the 15-DIP conservative caption-height contract leave **at least 24 DIP** from the previous knob's last tick to the following knob's caption. The caption itself clears its own outer dial by at least 8 DIP. No borders, connector lines, secondary labels, or duplicated sliders are added.
* Both narrow and wide responsive layouts derive board height from the same cell pitch, so no weather control is clipped. Source-native percent/rain-masking semantics, readout color, 5% steps, pointer hit area, hover glow, reset, keyboard operations, saved presets and CFG patch outputs remain unchanged. `AllControlsPatchContract` validates the caption-to-knob gutter.

## 2026-11-17 — CURRENT: enlarged vertical weather knobs at the right of HUMAN AWARENESS

* HUMAN AWARENESS is a **three-zone board** at 700 DIP and wider: the existing SIGHT/HEARING/MEMORY radar is left, its concise three-row legend is in the middle, and exactly **three larger 270° weather knobs stack vertically on the far right** (FOG VISIBILITY, RAIN NOISE, THUNDER NOISE). The previous three-knob horizontal strip below the legend is retired. A 148-DIP weather column uses a 118-DIP cell per knob: radius **32 DIP** (previously 21), larger handle/readout, native 5%-point ticks, clear caption and value spacing, expanded hover/hit region. Board height stays approximately 406 DIP at common 820–850 DIP widths.
* The radar size adapts to leave at least ~260 DIP for the legend before the 148-DIP knob column at common widths; its 200 m distance scale and source range do not change. Below 700 DIP, the radar moves above a two-column area: legend left, three **vertical** weather knobs right, without clipping/overlap. A layout regression check probes wide widths 700/750/850/1024 and narrow fallback 620 DIP.
* Knob values, inverted NOISE percentage semantics (30% / 40% native), modifier coloring, hover, right-click, keyboard and R reset, preset storage and CFG writer are **unchanged**. No duplicate individual weather sliders.

## 2026-11-17 — CURRENT: NOISE is the sound-masking percentage

* **RAIN NOISE** and **THUNDER NOISE** display the percentage of hearing masked, rather than remaining hearing. Game-native `HearingDistanceCoef = 0.70` is displayed as **30% RAIN NOISE**; `0.60` as **40% THUNDER NOISE**. Higher knob values mean stronger masking. 0% noise means no weather hearing penalty; the existing minimum coefficient of 0.10 means maximum 90% masking, in 5% steps. FOG VISIBILITY is unchanged (remaining visibility).
* The 270-degree dial orientation, thumb and grey source tick reverse for the two noise knobs. Pointer drag and keyboard Up/Right/End increase masking, Down/Left/Home decrease it; right click and R reset work as before. No redundant sliders or extra UI.
* Native catalog defaults, saved preset numbers, loading and CFG writer assignments remain unchanged. The player-facing readouts, reference label and rationale use `(1 - HearingDistanceCoef) × 100`. Rainy/LightRainy still share one source value; Thundery remains separate. Gameplay effect remains pending in-game validation.

## 2026-11-17 — CURRENT: no duplicate weather sliders below Human Awareness

* `combat.npcRainNoise` and `combat.npcStormNoise` are registered as **HumanAwareness visual-aggregate members** in `ParameterViewModel.VisualAggregateFamilyByParameterId`, like `combat.npcFogVisibility`. The single visible anchor remains `combat.npcSightRange`; the board contains exactly three weather knobs (FOG VISIBILITY, RAIN NOISE, THUNDER NOISE), with **no individual slider cards below it**.
* Both hearing parameters remain live in `MainViewModel.AllParameters` and the Human Awareness `AwarenessIds`; clicking the knobs still selects the parameter and shows its contextual panel. Preset values, the 2.1 CFG writer destinations, 5%-step snapping, right-click single reset, R group reset and hover/reference coloring are untouched. The AllControlsPatchContract now verifies the board-only visibility for all three weather knobs.

## 2026-11-17 — CURRENT: weather hearing (RAIN NOISE / THUNDER NOISE)

* Three enlarged 270-degree weather knobs form a right-hand vertical column beside the SIGHT / HEARING / MEMORY legend: FOG VISIBILITY, RAIN NOISE, THUNDER NOISE. The radar remains left; hover glow, reference marks, right-click reset, keyboard control, R group reset and only-changed-number accent match the catalog.
* RAIN NOISE (`combat.npcRainNoise`) changes both Rainy [3] and LightRainy [4] `HearingDistanceCoef` in `AISettings.WeatherSettings`, from the verified 2.1 source coefficient 0.7. THUNDER NOISE (`combat.npcStormNoise`) changes Thundery [5], source 0.6. Each knob ranges 10–100% with 5% steps.
* The native 2.1 source is `GameData/AIGlobals.cfg`. Both controls write only hearing values in the singleton cfg_patch and leave visibility, flair, audio, graphics and weather occurrence unchanged. The two direct routes are accounted for separately from the frozen writer-baseline blob; AI-class scope and effective metres require in-game testing.

## 2026-11-17 — CURRENT: HUMAN AWARENESS FOG VISIBILITY native coefficient knob

* FOG VISIBILITY is a fourth independent Human Awareness control, displayed as a **small 270° knob** in the legend column directly below SIGHT / HEARING / MEMORY. It does **not** add a fourth radar ring or expand the 200 m SIGHT distance. The wide two-column radar retains its current height; the narrow stacked legend is increased by only 72 DIP to accommodate the knob.
* Source: **STALKER 2.1** original `GameData/AIGlobals.cfg` → `AISettings` → `WeatherSettings` → `[2]` where `WeatherSID = Fogy` and `VisibilityCoef = 0.7`. Exact value is edited, 20–100% in 5% increments; source/Vanilla is 70%; modified numbers are gold, unchanged readouts white.
* Writer: one new direct baseline edit point with operation `set`. Emits only `AISettings.WeatherSettings[2].VisibilityCoef` in `GameData/AIGlobals.cfg_patch_TrueCustomDifficulty`. Nested BPatch/CFG patch grammar is the same as existing direct writer routes. Other weather records, `HearingDistanceCoef`, `FlairCoef` and `LuminanceSettings` remain untouched.
* All source IDs and board memberships use `combat.npcFogVisibility`. The knob uses existing `HitKind.Knob` 270° drag, thumb hover glow, reference tick, source-aligned steps, right click to reset one setting, keyboard arrows/Home/End and R to reset the whole Awareness board; changed numeric tokens only are highlighted. It serializes in presets without additional sidecar state.
* Fog visibility coefficient is **not** a confirmed linear range multiplier and its AI-class scope is not proven human-only. This control is marked `runtime_test_required`. Smoke tests should compare Fogy 0.70, 0.40 and 1.00 on identical NPC routes at a consistent time of day, and check HEARING, mutant AI, and no-fog weather.
* Source baseline supported parameter count 399 → 400, direct edit points +1. The audit `tools/audit_human_tactics.py` validates the exact target, 70% reference, numeric range, knob/board binding and source exclusions.

## 2026-11-17 — CURRENT: actual HUMAN AWARENESS SIGHT maximum is 200 m

* Changed `combat.npcSightRange` native catalog maximum from **3× to 2.5×**; source baseline 80 m ahead and 25 m periphery means actual maximum **200 m central / 62.5 m peripheral**. Minimum 0.25× and step 0.05× unchanged.
* This is a genuine source editor/output limit, not just the radar rendering cap. Legacy presets containing 3× SIGHT load as 2.5× through the existing slider normalizer; built-in factory presets are all 1×.
* The radar's 200 m outer ring and expanded inner scale remain; removed old 240 m overshoot, drag offset and input hooks. Rim drag now ends exactly at 200 m, matching the source and legend.
* HEARING and MEMORY retain their independent ranges; no writer changes. Source catalog, two UI catalogs, combat doc, help and audit are aligned.

## 2026-11-17 — CURRENT: HUMAN AWARENESS 200 m visual radar (without CFG change)

* SIGHT visual distance scale is now bounded to **200 m**, with the 200 m labelled ring placed exactly on the radar perimeter. The previous unused ring margin from the 240 m canvas is removed; 10 / 25 / 50 / 100 m all gain ~9.5% in displayed radius, making the central radar more readable while retaining the compact layout.
* The central vision cone, peripheral shape, SIGHT reference tick, hearing circle and distance rings all use the same accurate square-root 0–200 m visual ruler. SIGHT's true gameplay range remains **0.25×–3×** (20–240 m ahead); at 3× the image is **visually capped at 200 m**, but the legend still honestly displays **240 m ahead**.
* The SIGHT tip remains draggable at the rim. Pointer travel can continue a short distance beyond the visible radar, reaching the full 3× source limit without displaying another ring. A pointer-start offset prevents simply clicking the capped 3× handle from silently changing its value to 2.5×. The reference/reset/keyboard semantics, CFG output and presets are unchanged.
* The MEMORY timer ring stays just outside the 200 m circumference because it represents **time**, not another distance scale. All labels, controls and hover styles stay in place.
* Audited by `tools/audit_human_tactics.py` for the 200 m cap, 200 m outer ring and original 3× source drag contract.

## 2026-11-17 — CURRENT: removed redundant HUMAN TACTICS line above sliders

* HUMAN TACTICS now shows **one** full-width native-rate slider per action. The separate gold min–max seconds preview, grey dashed reference seconds line and 1 / 5 / 20 / 80 s ruler labels/ticks are removed.
* The actual cooldown range remains visible in the right-aligned numeric text beside each tactic. Only the rate slider has a muted **rate reference tick**, so no misleading second scale remains.
* Reclaimed space by moving the first lane up 10 DIP and sliders up 5 DIP: the measured board height is 340 DIP when side-by-side and 530 DIP when stacked. The ENEMY ACCURACY reticle is unchanged.
* Native 0.25×–3× full rail mapping, snapping, right-click default, R reset, keyboard navigation, presets, CFG writer and combat behavior are unchanged. Audit rejects accidental reintroduction of the seconds overlay.

## 2026-11-17 — CURRENT: HUMAN TACTICS sliders now use the entire rate rail

* Fixed the cooldown handles stopping part-way along the ruler. The upper thin gold line remains a **read-only actual min–max cooldown interval** on the shared logarithmic seconds scale. A distinct lower handle edits the **complete native 0.25×–3× rate range**, so 0.25× sits at the left end and 3× at the right end for every tactical action, including Master reference 2×. The two scales are no longer conflated.
* The lower rail has a muted reference tick, source-accurate snapped values, right-click source reset, R board reset and keyboard handling. Live seconds remain in the right-aligned readout; no duplicate factor labels or additional explanatory UI text. Layout heights and the accuracy reticle are unchanged.
* Regression audit validates the full-native-range mapping and that the displayed cooldown interval remains on a separate seconds ruler.

## 2026-11-17 — CURRENT: HUMAN TACTICS intervals and reticle

* HUMAN TACTICS is no longer six slider cards: it uses a bounded, two-part custom editor in Controls/AggregateVisualControl.HumanTactics.cs.
* Five tactical actions (GRENADES, SUPPRESSION, FLANKING, PUSH, CAMPING PENALTY) each show a real Newbie-rank min–max cooldown interval (seconds) on a shared logarithmic 0.5–160 s scale. The one draggable handle moves both endpoints together by changing the existing independent rate factor (0.25×–3×). Tick labels: 1 / 5 / 20 / 80 s; the muted dashed interval shows the selected reference difficulty, including Master-only timing and 2× reference where appropriate. This is a cooldown between available actions, not a guaranteed event frequency.
* ENEMY ACCURACY is a circular interactive shot-spread reticle: 100 / accuracyFactor %, using a logarithmic UI ring radius for a legible 50–400% spread range. A dashed ghost circle shows the reference. The graphic is neither bullet hit probability nor a simulated hit grouping; the source remains NPC weapon DispersionRadius.
* Above and including 600 DIP the five lanes sit beside the reticle in a centered bank at most 760 DIP wide, with 360-DIP measured height. Under 600 DIP the reticle stacks beneath the lanes, with 550-DIP measured height.
* Same catalog IDs, rate/accuracy ranges and steps, same CFG writer, presets, chosen-reference values, panel selection, right-click source reset, R group reset and arrow/Home/End keys. Handle-only hover glow; only changed numeric readout tokens become gold. No duplicate Base/Vanilla captions.
* HUMAN AWARENESS remains its existing radar, but the legend uses the side-by-side position only at 750 DIP or above so long player-facing readouts do not clip. Below 750 DIP the legend stacks underneath.
* Contract audit: tools/audit_human_tactics.py now checks custom UI routing, hit kinds and sizing as well as the gameplay source mappings.

## 2026-11-17 — CURRENT: HUMAN AWARENESS radar readability pass

* Ring labels (10 / 25 / 50 / 100 / 200 m) moved to the 6 o'clock axis behind the enemy. Each sits on a small panel-coloured backing, so they no longer pile up on one line.
* The extra outer boundary circle is removed. The MEMORY track is a thin line (1.2 px) and its filled arc is thicker (4 px), so the timer clearly differs from the distance rings.
* HEARING is drawn under the SIGHT field. Each handle carries its own caption on the radar (SIGHT at the cone tip, HEARING at the circle handle, MEMORY outside the arc end).
* The legend has a swatch for each shape (gold field / white circle / gold arc) and larger texts: 10.5 captions, 13 values, 14 when changed (only the numbers turn gold).
* Wider side margins leave room for the MEMORY caption. The legend starts 70 DIP right of the ring.

## 2026-11-17 — CURRENT: HUMAN AWARENESS detection radar

HUMAN AWARENESS is no longer three slider cards. It is a top-down **detection radar** with the enemy in the centre, facing up (`Controls/AggregateVisualControl.HumanAwareness.cs`).

* **SIGHT:** the vision field.
  * It reaches 80 m straight ahead (`CentralVisionDistance`) and 25 m at the 85° edge (`PeripheralVisionDistance`, `HorizontalVisionHalvedAngleDegrees`).
  * The outline between the two source distances is a straight blend. The game's angle curve is a UE asset, not CFG.
  * Drag the cone tip along the dashed axis. A muted tick marks the Base Preset distance.
* **HEARING:** the footstep circle (12 m). Drag the handle at the lower right. The dashed circle is the Base Preset.
* **MEMORY:** the timer ring outside the radar, filled clockwise from the top up to the slider maximum (3× = 90 s). Drag the end of the arc. A tick marks the Base Preset.
* **Scale:** distances use a square-root scale, so 3 m and 240 m (SIGHT at 3×) stay readable. Rings at 10 / 25 / 50 / 100 / 200 m show true metres.
* **Legend:** SIGHT / HEARING / MEMORY with the same player texts as the panel (`spots you 80 m ahead, 25 m aside`, `hears steps at 12 m`, `searches for 30 s`). Only the numbers turn gold.
  * At 600 DIP or wider the legend sits right of the radar.
  * Below that it sits under the radar.
* **Interaction:** new hit kinds `RadarRadius` / `RadarArc` (pointer distance / angle → slider value, snapped to the catalog step).
  * Hover glow sits on the handle itself.
  * Right-click reset, R group reset and arrow keys work as on every board.
* Catalog ids, ranges, writer and presets are unchanged. The CONTROLS help describes the radar.

## 2026-11-17 — CURRENT: ARTIFACT HUNTING in player terms

The cards no longer show a bare factor.

| Card | At 1× | Changed examples | Track ends |
|---|---|---|---|
| RESPAWN RATE | `fields regrow at game pace` | `fields regrow 2× faster` / `… 4× slower` | `4× slower` … `4× faster` |
| SPAWN CHANCE | `artifact chance 25% (+15% bonus)` | at 0: `0% · fields stay empty` | `0%` … `100%` |
| RARE LUCK | `25% rare finds in Master zones` | | Master rare+ share at the slider limits |
| PER SPAWN | `1 artifact per spawn` | `3 artifacts per spawn` | `1 artifact` … `3 artifacts` |

* The cooldown unit is still not documented in the CFG, so RESPAWN RATE stays relative to the game pace and never shows a time.
* The panel shows the same text (`ArtifactSpawnPolicy.CardText`). The retired `ArtifactSpawnChanceDisplay` is removed.
* The four rationales and the CONTROLS help are rewritten in the same voice. RARITY BY ZONE is unchanged.

## 2026-11-17 — CURRENT: descriptive combat card texts

The combat cards read as short sentences about the enemy. The panel adds the factor in front (`1x · …`).

| Card | Text at 1× |
|---|---|
| GRENADES | `throws a grenade every 20–35 s` |
| SUPPRESSION | `pins you down every 15–25 s` |
| FLANKING | `flanks you every 10–20 s` |
| PUSH | `rushes your cover every 12–25 s` |
| CAMPING PENALTY | `flushes you out every 2–5 s` |
| ENEMY ACCURACY | `shot spread 100%` |
| SIGHT | `spots you 80 m ahead, 25 m aside` |
| HEARING | `hears steps at 12 m` |
| MEMORY | `searches for 30 s` |
| SPECIAL ABILITY RATE | `special move every 8–12 s` |

* Track ends keep only the figure at each slider limit (`80–140 s`, `20 m`, `400%`), matched by `AggregateVisualControl.EndpointFigure`.
* Only the numbers turn gold when changed (ReadoutInk).
* The HUMAN TACTICS rationales quote the same texts.

## 2026-11-17 — CURRENT: Combat cards show the real values, not the slider factor

* The HUMAN TACTICS, HUMAN AWARENESS and MUTANT SPECIAL ABILITY RATE cards no longer show the `1.4x · ` prefix. The factor is not a game value by itself. The card shows only the concrete result:

  | Card | Before | After |
  |---|---|---|
  | GRENADES | `1x · grenade every 20–35 s` | `grenade every 20–35 s` |
  | SIGHT | `1.4x · ahead 112 m · side 35 m` | `ahead 112 m · side 35 m` |
  | HEARING | `1x · steps 12 m` | `steps 12 m` |
  | MEMORY | `1x · search 30 s` | `search 30 s` |
  | ENEMY ACCURACY | `1x · spread 100%` | `spread 100%` |
  | SPECIAL ABILITY RATE | `1x · pause 8–12 s` | `pause 8–12 s` |

* The track ends of these cards show the first concrete figure at the slider limits instead of `0.25x` / `3x`. Examples: GRENADES `80–140 s` … `6.7–11.7 s`; SIGHT `20 m` … `240 m`.
* The selected-control panel keeps the factor, e.g. `1.4x · ahead 112 m · side 35 m`, as for mutant ATTACKS / ABILITIES.
* MUTANT HIT DAMAGE is a real damage multiplier and keeps `1x hit dmg`.
* Code:
  * `HumanCombatPolicy.CardText` / `WithoutFactor`.
  * `AggregateVisualControl.CardValue` / `CardEndpoint`.
  * Writer, presets and ranges are unchanged.

## 2026-11-17 — CURRENT: changed values gold only their numbers (everywhere)

* Rule, enforced in one place: when a value differs from the selected Base Preset, **only its numeric tokens** turn gold. Words and units stay in the normal ink: `x`, `%`, `s`, `m`, `HP`, `NPC`, `HOURS`, `ahead`, `side`, `every`, `steps`, `search`, move names. Examples: `1.4x · ahead 112 m · side 35 m` (gold 1.4, 112, 35); `gore every 5 s` (gold 5); `75%` (gold 75); `12,000` (one gold token).
* `Controls/ReadoutInk.cs`:
  * Call sites pass `ReadoutInk.Numbers(accent, baseInk)` instead of `accent`.
  * Every control's `CreateText` / `Text` resolves that token and colours only the digits.
  * The slightly larger changed-value font size is unchanged.
* Converted: all card, rail, knob, gauge and bar readouts that previously painted the whole changed value gold. This covers the economy-style card boards (HUMAN TACTICS / AWARENESS, ARTIFACT HUNTING, …), Master cards, mixers, knobs, Flycatcher axes, NPC condition range, ammo samples, sleep hours, coupons, stash odds bars, anomaly, mutant, A-Life, price, world-loot, trader-stock, bleeding and drunkenness readouts.
* `tools/audit_readout_ink.py` fails if a text factory ignores ReadoutInk or if a readout paints its whole changed value in accent again.

## 2026-11-17 — CURRENT: build fix (MUTANT help string)

* The MUTANT CONTROLS help example `"gore every 10 s"` is now escaped inside the C# string. This fixes CS1002 at `ParameterViewModel.cs:201`. The text is unchanged.

## 2026-11-17 — CURRENT: MUTANT ATTACKS / ABILITIES read as the wait between uses

* On each species card the ATTACKS / ABILITIES readout now shows the **time between two uses** of the family's representative move, e.g. **`gore every 10 s`**, `psy every 6 s`. It no longer shows `1x · gore 10 s`, which did not say what the seconds meant. Dragging right shortens the wait (2x = twice as often). The card stays within the 166-DIP half-track width at the 760-DIP minimum content width.
* The selected-control panel keeps the rate: `1x · gore every 10 s`. A group without moves shows `1x attacks` / `1x abilities`.
* `MutantAggressionPolicy.CooldownDisplay` (card) and `RateDisplay` (panel) share one calculation. Writer and presets are unchanged.
* Copy:
  * The MUTANT CONTROLS help explains the wait.
  * The 24 rationales say "The card shows the wait for one of them (… every N s at 1×)".
  * HIGHER / LOWER is rewritten without the "abilitie" typo.

## 2026-11-17 — CURRENT: build without warnings

* `CfgPatchWriterService.StashTuning.cs`: `StashPresenceChanged` copies the thread-static presence map into a local before its local function uses it, removing warning CS8602. Behavior unchanged.

## 2026-11-17 — CURRENT: HUMAN AWARENESS · SIGHT readout names both distances

* The SIGHT card readout was `1x · 80 m / 25 m`, which did not say what the two numbers are. It now reads **`1x · ahead 80 m · side 25 m`**: AHEAD = central vision straight in front of the enemy, SIDE = peripheral vision at the edge of his view. Both scale with the slider.
* HUMAN AWARENESS CONTROLS help explains AHEAD / SIDE in one sentence. No tooltip, no extra caption on the board.

## 2026-11-17 — CURRENT: audits match the current project

The automated checks again describe the current tool. Every remaining failure is a real problem, not an outdated count.

* **Gates all pass:**
  * `pre_release.py static`: 23/23.
  * `cfg-routes`: 6/6.
  * `source` with the decoded 2.1 ZIPs: 15/15.
  * Every Python step of the CI workflow.
  * `audit_project_consistency.py`: 0 FAIL.
* **Counts and ranges were updated to the current catalog:**
  * 399 controls: 199 visible, 200 hidden.
  * 2830 edit points.
  * 175 special routes.
  * Combat 24 / Survival 35 / Economy 18 visible.
  * Stash cells use 5% steps.
  * MEDICAL COMPOSITION Weight is 0–100% and mirrors Chance.
* **Retired UI is no longer required:**
  * The stash weight mixer, the per-tier Chance browser and the medical pair/priority board.
  * The radiation stage readout.
  * The economy expense slots.
  * The tab summary footer.

  The stash audits now check the ADJUST ODDS, MEDICAL COMPOSITION and STASH GEAR boards, and check that the retired UI stays out.
* **Historical audits** compare only the slice they describe, via `tools/catalog_epochs.py`, which holds the 361-source slice. The 2026-10-15 factory ledgers only prove that every source got a decision; preset values were retuned after them.
* **Retired snapshot generators** (historical; superseded by `audit_final_cfg_mapping.py`, `audit_project_consistency.py` and `pre_release.py`):
  * `audit_rc_final_copy.py` (the 2026-10-19 copy freeze; all copy has been rewritten since).
  * `audit_production_integration.py`.
  * `audit_cfg_placement.py`.
  * `audit_cfg_provenance.py`.
* **Real fixes found along the way:**
  * **Catalog targets:**
    * ENEMY ACCURACY is now split into base + DLC1 targets.
    * MEMORY is split into scale + inverseScale.
    * Dropped-weapon condition declares its DLC1 target.
  * **Source audit:**
    * Quest armor that inherits Weight via `ArmorPrototypes.cfg` is resolved.
    * Rank-variant crate families are compared as lists.
    * Same-value / different-spelling fields (10.0 vs 10, 300.0 vs 300.f) are shown, not failed.
  * **Broken audit scripts:**
    * Fixed two syntax-broken scripts (progression weapon recipes, publish contract). The publish contract fixture now includes the Stashes renderer that `publish.sh` fingerprints.
    * The RC signal fixture is on game 2.1.
  * **Dead code removed:**
    * `TabViewModel.TabSummary`.
    * `StashEffectiveState.UniformSmartFactor`.
* Naming in code wins over older lock text: the stamina ruler is **STAMINA REGEN**, matching PASSIVE HP REGEN and the catalog label. Earlier "BASE RECOVERY" mentions are historical.

## 2026-11-17 — CURRENT: factory presets store every control

* All 12 factory presets now contain all 399 controls. The 40 controls added on 2026-11-16 (MUTANT AGGRESSION 25, ARTIFACT HUNTING 4, HUMAN TACTICS / HUMAN AWARENESS 9, corpse/stash SUPPLY REDUCTION 2) are stored at the preset's reference-difficulty vanilla value (Master presets: 2× on the Master-only combat-sync rows), exactly what loading produced while they were missing. Nothing plays differently; thematic tuning of these controls comes later.
* `PresetDirectoryService.PreNewControlsFactoryBlobs` holds the previous stock hashes, so byte-identical installed factory copies upgrade; edited presets stay untouched.
* `tools/audit_factory_preset_coverage.py` checks full coverage, the stored vanilla values and the upgrade hashes.

## 2026-11-17 — CURRENT: consistency pass (help, ranges, HUMAN AWARENESS, no status messages)

* CONTROLS help of ARTIFACT HUNTING, HUMAN TACTICS and HUMAN AWARENESS no longer repeats the reset sentence (the panel adds it under every board).
* Same board, same range: SPECIAL ABILITY RATE now starts at 0.25x like ATTACKS / ABILITIES; SIGHT, HEARING and MEMORY are all 0.25x–3x in 0.05 steps.
* ENEMY AWARENESS is renamed **HUMAN AWARENESS** (group *Human Awareness*), matching HUMAN ENEMIES / HUMAN TACTICS; it never affected mutants.
* Panel rationales use × throughout (the artifact texts used x).
* The undisplayed status-message helper (`VisualStatusMessage`) and all its calls are removed; no control ever showed those texts, redraws stay explicit.

## 2026-11-17 — CURRENT: BASE DIFFICULTY PRESET selector (header, top right)

* The Base Preset is a framed card (accent 1-DIP border, PanelAlt fill) with an accent **BASE DIFFICULTY PRESET** caption and four equal segments **NOVICE · STALKER · VETERAN · MASTER** (88×30 DIP, bold 11.5). The selected difficulty is a solid accent segment with dark text; hover = white border. Replaces the thin 4-step slider with a muted name above and muted labels below.
* Same behaviour: picking a segment sets the vanilla difficulty and resets every control to it; keyboard arrows move the selection. Binds `BasePresetSelection` (int) over the existing `BasePresetIndex`.

## 2026-11-16 — CURRENT: HUMAN TACTICS and HUMAN AWARENESS boards (Combat)

* Two new compact card boards after HUMAN ENEMIES, same grammar as ITEM WEIGHT / ARTIFACT HUNTING (two columns when wide): **HUMAN TACTICS** — GRENADES, SUPPRESSION, FLANKING, PUSH, CAMPING PENALTY, ENEMY ACCURACY; **HUMAN AWARENESS** — SIGHT, HEARING, MEMORY.
* Card readouts show the result, not just the rate: `2x · grenade every 10–17 s`, `1x · spread 100%`, `1x · 80 m / 25 m`, `1x · steps 12 m`, `1x · search 30 s`; rail ends stay plain `x`. Drag, right-click reset, R board reset, click selects the card's own panel text. Details: `docs/combat/HUMAN-TACTICS-AND-AWARENESS.md`.

## 2026-11-16 — CURRENT: TRADER STOCK redrawn as a board (supply rails, all roles, CLEAR, R)

* **TRADER STOCK** is now a custom-drawn board like every other (was native WPF Slider / Button / CheckBox): BoardTitle heading, `100% = GAME ODDS · 0% = REMOVED`, compact rail cards with the reference tick, gold handle and gold value when changed, white card hover. Same `TraderBuysMatrix` class / XAML slot.
* Top: **AMMO SUPPLY** and **MEDICAL SUPPLY** rails (0.25x–3x) replace the separate STOCK AMOUNT knob bank; the Economy trader row is now TRADER STOCK (42%) + SERVICE PRICES.
* Role chips **SHOPKEEPERS · MEDICS · BARTENDERS · STALKERS** (player-facing names; internal role ids `general` / `genericNpc` and CFG roles unchanged, labels *Shopkeeper Sells …* / *Stalker Sells …*) (a gold dot marks a changed role). TECHNICIAN is not edited: only Bolshak (DLC1) sells items; its catalog values stay saved-only and are never written, so nothing invisible reaches the CFG (AMMO / MEDICAL SUPPLY still apply to every trader).
* One rail per category (0% = removed). STALKERS: **RARE GEAR** is one rail, 0% = OFF, 1–100% = chance (was checkbox + CHANCE row).
* Older presets: a notice `OLDER PRESET: n item exclusions + m BUY restrictions still active` with **CLEAR** (was text only, impossible to undo).
* Click a track or card = its own panel text (GEAR and role chips included); right-click resets one rail; **R resets the board** (rails, odds, RARE GEAR, supplies; CLEAR stays separate). Arrow keys / Home / End on the selected rail.
* The board is marked modified also by RARE GEAR and legacy restrictions. Panel title of Shopkeepers → Weapons is *Shopkeeper Sells Weapons* (was *Trader Stock*).

## 2026-11-16 — CURRENT: Mutant Health covers variants

* No layout change. The species health tracks now also scale the variants with their own HP (Moldy Blind Dog, Ashy and prologue Bloodsucker, Helmed and Porcupine Boar, Boggy Flesh, five Poltergeist variants), matching ATTACKS / ABILITIES. The HP number on each card stays the base species value; the panel text names the variants. Illusion clones are not scaled.

## 2026-11-16 — CURRENT: mutant ATTACKS / ABILITIES with real cooldowns

* Each species card now has, under the health track, two half-width tracks side by side: **ATTACKS** (claws, bites, leaps, charges) and **ABILITIES** (psy, shields, throws, roars, teleports, shockwaves). Each value reads rate plus one real cooldown, e.g. `2x · psy 6 s`; only the numbers turn gold. Boar, Deer, Flesh and Tushkan have no abilities, so that half stays empty. Card size and board height (905) are unchanged.
* ATTACK RATE now covers every cooldown tag the family actually uses (was only the vanilla Master list, so e.g. Pseudogiant throw/roar, Burer grenade, Poltergeist burst stayed vanilla) and every base-game variant (Ashy/Prologue Bloodsucker, Helmed/Porcupine Boar, Moldy Blind Dog, Boggy Flesh, Poltergeist variants, Pseudodog phantoms). Click / right-click / R work per track. Details: `docs/combat/MUTANT-AGGRESSION.md`.

## 2026-11-16 — CURRENT: ARTIFACT HUNTING board (Anomalies tab)

* New full-width board **ARTIFACT HUNTING** after Special Anomaly Effects: four compact economy-style cards (two columns, one below 672 DIP) — RESPAWN RATE (`2x`), SPAWN CHANCE (readout is the resulting chance, `25% +15%`), RARE LUCK (`1x`), PER SPAWN (`1`–`3`) — and a read-only **RARITY BY ZONE** strip: NEWBIE / EXPERIENCED / VETERAN / MASTER rows, one stacked bar Common · Uncommon · Rare · Epic (grey to gold) and `x% RARE+` on the right (only the digits turn gold when RARE LUCK changes them).
* Same card grammar as ITEM WEIGHT: drag a track, right-click resets it, R resets the board. No tooltips, no vanilla emphasis beyond the usual reference tick. Details: `docs/environment/ARTIFACT-HUNTING.md`.

## 2026-11-16 — CURRENT: Bloodsucker card title, trader 0% exceptions

* The Bloodsucker health parameter (board anchor) is labelled **Bloodsucker Health** like the other 13 species, so its panel title matches its text.
* Minimum Sellable Condition leaves Selma and Ragman at the game's 0% (they buy anything); the slider moves the 40% rule of every other trader. Texts say so.

## 2026-11-16 — CURRENT: consistency pass (no hover tooltips, mutant texts, dead StashAmmoRadar)

* **Hover tooltips removed again** (2026-10-15 rule: no on-hover WPF tooltips): ADJUST ODDS / MEDICAL COMPOSITION cell hints, the TRADER STOCK rails and the GEAR checkbox / CHANCE rail. The same information is in the panel: each cell's own text (presence cells: their *Basic / Standard Ammo Odds* cards) and the TRADER STOCK CONTROLS help, which now also explains GEAR (Generic traders only, one rare item, 8% second roll, corpse loot unchanged). Entries above that mention hover hints are superseded.
* **Mutant board texts**: CONTROLS help no longer names a HEALTH caption the card does not draw and no longer calls the reference tick "vanilla" (it is the Base Preset reference). SPECIAL ABILITY RATE shows the same value on the board and in the panel (`MutantAggressionPolicy.SpecialAbilityDisplay`, e.g. `3x · pause 2.67–4 s`, the same rounding as the written CFG).
* **Dead code**: the retired `StashAmmoRadar` (collapsed in every parameter card, bound to a removed `IsStashAmmoAnchor`) and two responsive layout slots for removed ids (`combat.npcAttackCooldown`, `combat.npcHipAccuracy`) are deleted. No visible layout change.

## 2026-11-16 — CURRENT: MUTANT AGGRESSION (ATTACK RATE per family, SPECIAL ABILITY RATE)

* Mutant board renamed **MUTANT DAMAGE, HEALTH AND AGGRESSION** (height 905). Under MUTANT HIT DAMAGE a second global track, **SPECIAL ABILITY RATE** (0.5×–3×, value `2x · pause 4–6 s`), paces special / knockdown moves for all mutants (`CombatSynchronizer` token groups).
* Each of the 14 species cards has two compact tracks: HEALTH and **ATTACK RATE** (0.25×–3×; 2× = attacks twice as often → `AgentCooldownMultipliers`, 1/rate for every variant). Grey tick = the difficulty's vanilla (2× on Master for the eight families the game lists).
* Click a track to select it in the panel, right-click resets that row, R resets the board; vanilla always reachable by dragging (`ReferenceMagnet`). Details: `docs/combat/MUTANT-AGGRESSION.md`.

## 2026-11-16 — CURRENT: factory presets match MEDICAL COMPOSITION (option a)

* All 12 factory presets now store each medical Weight factor (`loot.stashMedical{Item}Bias`) equal to its Chance scale, i.e. what loading already produced since one MEDICAL COMPOSITION cell drives both (0–100%). The old 1.25–1.75× Weight boosts (Field Medic, Anomaly Runner, Mutant Hunter, Scavenger, Wanderer, Immersive, Smuggler) were silently dropped on load; they are now gone from the files too. Field Medic's stash medicine is therefore vanilla (100%); its medical identity stays in healing, bleeding and trader/NPC supply.
* `PresetDirectoryService.PreMedicalMirrorFactoryBlobs` holds the previous stock hashes, so byte-identical installed factory copies upgrade; edited presets stay untouched. Older tuning matrices under `tools/factory_preset_*.json` still list the retired Weight values.

## 2026-11-16 — CURRENT: presence cells select their own panel text

* Clicking a BASIC / STANDARD AMMO cell in ADJUST ODDS now shows its own panel card (*Basic Ammo Odds* / *Standard Ammo Odds*: what it does, 100% / 50% / 0%, smart ammo stashes separate, AMMO AMOUNT for amounts, key help), like the NPC LOOT sidecar cards. Before, the panel kept the previously clicked control.

## 2026-11-16 — CURRENT: control behaviour consistency (R reset, keyboard, vanilla reachable, preset mirrors)

* **R (group reset)** on STASH LOOT MIX also resets the BASIC / STANDARD AMMO presence cells; on NPC LOOT it also resets NEED BOOST and the per-item rows (MOD LOOT SCARCITY stays independent, like WORLD LOOT REMOVAL). Before, the board kept those values and its modified marker after "Visual group reset".
* **Keyboard on presence cells**: after clicking a BASIC / STANDARD AMMO cell, ←/→/↑/↓ move it by 5%, Home/End = 0% / 100%, like every catalog rail.
* **Vanilla always reachable by dragging**: `ParameterViewModel.ReferenceMagnet` (used by every slider snap and by the board snap) lands on the difficulty's vanilla value when the pointer is closer to it than to the nearest grid stop. Fixes off-grid vanillas such as NPC gun damage 0.17× / 0.85× / 1.02× / 1.35×, explosion 0.25×, mutant 0.35× / 1.35×, repeated-hit protection, player weapon damage 1.3× on Novice and Strong Reload Penalty 18.75%. Grid stops are unchanged.
* **Preset load re-syncs mirrored pairs**: AMMO AMOUNT → Standard/Rare backings and each MEDICAL COMPOSITION Chance scale → Weight factor, so an older preset with diverging values cannot keep a hidden value the board does not show.

## 2026-11-16 — CURRENT: texts match the boards (TRADER STOCK, CONTROLS help, anomaly EFFECTIVE, ammo mix names)

* **TRADER STOCK**: all 31 `economy.traderSells.*` texts describe the 0–100% rails ("keep X% of the game's odds", 0% removes) instead of CHECKED/UNCHECKED/ON/OFF. The panel value of a category shows the rail value (`50%`, `0%`) via `SellOddsProvider`, not ON/OFF; its CONTROLS help explains the rail.
* **CONTROLS help**: STASH LOOT MIX (ADJUST ODDS, CHANCE cells, supply reduction = odds) and MEDICAL COMPOSITION (ADJUST ODDS, ODDS PER STASH · MEDS, QUANTITY) replace the texts that named removed elements (DROP ROLLS, LOOT PRIORITY, EFFECTIVE PICK, weighted stack counts). Anomaly help says **EFFECTIVE** like the board (was FINAL).
* **Breakable Boxes**: ammo mix labels *9×18 / 9×19 Ammo Mix*, *.45 ACP Ammo Mix*, *5.45 / 5.56 Ammo Mix*, *12 Gauge Ammo Mix* (was *Ammo Type Mix* for the 9 mm family only); the 9 mm text names both calibers.

## 2026-11-16 — CURRENT: STASH rule reaches every list (supply reduction, DLC1 CheapNoFresh, smart Chance groups)

* **STASH SUPPLY REDUCTION** keeps (1 − r) of the odds in every list type: Weight lists now get the removed share as a native `Empty` pick (`WeightListEdit`), stack sizes stay vanilla. Before, one-item Basic food / drink / bandage / coupon picks did not change below 100%.
* **DLC1 CheapNoFresh** (six ordinary DLC1 Basic stashes) uses the Basic rule: `WeightListEdit` + `TierField("Cheap")`, Basic AMMO presence, supply reduction, full template with `Empty`. RGD-5 keeps its ratio to the Basic 10% (CheapNoFresh rolls it at 100%).
* **Smart Chance groups** (`StashFood_Smart`, 19 food/drink rows) follow the Basic FOOD / DRINKS cells; item Chance is scaled and the group endpoints are no longer scaled a second time (`SmartGroupEndpointFactor`, shared by writer and preview).
* **Ammo follows the CFG split**: BASIC / STANDARD AMMO cells are the regular tier ammo pick only; smart world ammo stashes keep their game odds (hint says so).
* No UI layout change. Texts: STASH SUPPLY REDUCTION, the four Basic cells, Basic RGD-5 chance. Audits and C# fixtures updated.

## 2026-11-16 — CURRENT: STASH consistency pass (Basic Chance rows, CHANCE cells, 5% grid, texts)

* **Basic MEDS / FOOD / DRINKS cells now own the Basic Chance rows too** (`StashEffectiveState.TierChanceParameterId("Cheap", …)` → `loot.stashMix*`). Before, Bandage / Medkit / Vodka Chance rows on Easy/Medium/Hard ignored the cell, so on Novice a 0% MEDS or DRINKS cell left them at 100%. Medical rows also multiply by MEDICAL COMPOSITION (same as Standard / Rare).
* **ADJUST ODDS**: header `100% = GAME ODDS · CHANCE = REAL %`; Basic GRENADES and Rare COUPONS (real per-stash chance) carry a quiet `CHANCE` tag before their rail. Every cell moves in **5% steps** (Standard/Rare Chance cells and Rare coupon chance were 1%; Basic COUPONS was 10%). Older presets snap to the 5% grid on load.
* **MEDICAL COMPOSITION**: the mirrored `…Bias` values are 0–100% like their cells (older presets above 100% clamp on load).
* **Texts**: labels / descriptions / logic / notes of the stashMix cells (*Basic Medical / Food / Drinks / Coupons Odds*, percent display), the medical pairs (*{Item} Odds* and *{Item} Odds (weighted picks)*), Rare Ammo Chance (now says it thins the Rare Weight ammo picks too), AMMO AMOUNT (*Stash Ammo Amount*, drives all three tiers) and the eight Standard/Rare Chance cells (no more "colored tier card") match the keep-odds rule. Smart world stashes are described as keep-share, not relative.
* **TRADER STOCK** header text in the same style: `100% = GAME ODDS · 0% = REMOVED`.
* **Code**: removed the unreachable stash helpers left from earlier layouts (weight mixer, tier chance cards, Basic pool preview and pool bar, medical pair shares, Anti-Rad switch, source preview, global status texts); ODDS PER STASH uses the shared `DrawStashOddsBar`. No layout or height change (571 / 699, 433 / 619 DIP).
* Superseded entries below are marked **SUPERSEDED** / **PARTLY SUPERSEDED**.

## 2026-11-16 — CURRENT: STASH LOOT MIX / MEDICAL COMPOSITION without SMART column and Basic mix preview

**Supersedes the SMART column entry and the BASIC MIX card.** Both ODDS tables and the ADJUST ODDS grid are back to three columns (BASIC / STANDARD / RARE, shared `StashOddsColumns`). The BASIC MIX card (MIX PREVIEW) is gone; its RGD-5 AMOUNT joins row 1, which now holds three amount controls: **SUPPLY REDUCTION · AMMO AMOUNT · RGD-5 AMOUNT · BASIC** (three columns wide, stacked narrow). STASH LOOT MIX height: 571 DIP wide / 699 DIP narrow. Writer, presets and the SmartLoot kept-share rule are unchanged.

## 2026-11-16 — SUPERSEDED: SMART column in both ODDS tables

ODDS PER STASH and ODDS PER STASH · MEDS gain a fourth column **SMART** (typical world smart stash, `docs/STASH-WEIGHT-VS-CHANCE.md`): `low–high%` from the need-based SmartLoot spawn range and `ItemSetCount`, solid fill to the low value, light fill to the high value, grey tick at the untouched high value, hover text per player rank. All three tables share `StashOddsColumns` (4 columns). The ADJUST ODDS grid keeps its 4-column alignment; its SMART column shows `= BASIC` for MEDS (the Basic MEDS factor also drives the smart medicine groups) and `—` elsewhere (no separate smart control).

## 2026-11-16 — CURRENT: TRADER STOCK — odds per category, supply for every trader

* **Category rails replace the SELL checkboxes** in `TraderBuysMatrix`: one compact "keep X% of the game's odds" rail per role × category (5% steps, value right, gold when changed, right-click resets). **0%** = the existing catalog SELL toggle off (offer entries removed), **5–95%** = `TraderSellOddsViewModel` sidecar (preset block `traderSellOdds`), **100%** = vanilla. Header: `100% = game odds · 0% removes the category`.
* **Writer** (`WriteTraderSells`, same per-trader generator clones): Chance offers (603 of 608 entries) get `Chance × X`; the 5 Weight offers (single-entry `DynamicTraderItemGenerator` lists) get `Weight × X` plus a native `Empty` pick with the rest. Source values come from the new hash-locked `Data/trader-stock-entries-2.1.csv` (608 entries, built from the 2.1 base + DLC1 dumps by `tools/build_trader_stock_entries_21.py`).
* **AMMO SUPPLY** now reaches all **39** trader profiles that sell ammo (was 29 fully + 1 partly); **MEDICAL SUPPLY** (renamed from MEDIC SUPPLIES; label *Trader Medical Supply*) reaches all **55** profiles that sell meds (was the 15 medics). Counts are written explicitly as source × factor in the clones; the audited in-place T1–T4 / medic points stay.
* Audit: `tools/audit_trader_stock_odds.py`. C# `EconomyPatchContract` accepts the supply superset.

## 2026-11-16 — CURRENT: MEDICAL COMPOSITION — one keep-odds control per item, odds table, SmartLoot kept-share rule

**Supersedes DROP ROLLS · CHANCE %, LOOT PRIORITY · NATIVE WEIGHTS, EFFECTIVE PICK and the ANTI-RAD ON/OFF switch.** Same grammar as STASH LOOT MIX (definition: `docs/STASH-WEIGHT-VS-CHANCE.md`).

* **ODDS PER STASH · MEDS** (134 DIP): rows BANDAGES / MEDKITS / ARMY MEDKITS / ANTI-RAD × BASIC / STANDARD / RARE, ≈ odds that one regular stash holds that item (selected difficulty, all ranks), item colour bar, grey reference tick, gold when changed; "—" where the game never puts that item in that tier. Same `StashOddsCore` as the category table (per-SID index).
* **ADJUST ODDS**: one "keep X% of game odds" cell per item (4×1 wide, 2×2 narrow, 48 DIP cells: colour mark, caption, value, rail, reference tick). The cell edits `loot.stashMedical{Item}ChanceScale`; the VM mirrors it to `loot.stashMedical{Item}Bias` both ways (last change wins; bias step now 0.05), so native Chance rows and native Weight picks always move together.
* **QUANTITY**: unchanged Medkit / Army Medkit stack floors and caps.
* **SmartLoot writer** (also fixes the "still relative" note for smart stashes): for every SmartLoot **Weight** group each item's Weight is scaled by its own factor k and the group's native `MinSpawnChance` / `MaxSpawnChance` by the kept share Σw·k/Σw (`StashEffectiveState.SmartKeptShare`). Every item then keeps exactly k of its game odds with native fields only (no `Empty`). Single-item groups (bandage, medkit, anti-rad) now respond across the whole range instead of only at 0%. Chance groups keep the existing uniform-factor rule.
* Heights 433 / 619 DIP. C# harness `LootSpecialGeneratorsContract` expects the mirrored pair for medical Bias cases.

## 2026-11-16 — PARTLY SUPERSEDED (BASIC MIX card removed): STASH LOOT MIX — one Weight/Chance rule, every ADJUST ODDS cell = "keep X% of game odds"

**Authoritative definition: `docs/STASH-WEIGHT-VS-CHANCE.md`** (Weight list = exactly one pick, Chance list = independent rolls, never mixed; evidence from the 2.1 dump scan and the Desolation generator tutorial). Supersedes the "IN MIX / priority" reading of the Basic cells below.

* Basic **MEDS / FOOD / DRINKS / COUPONS** cells (`loot.stashMix*`) no longer redistribute: in Basic/Standard/Rare tier templates the removed Weight goes to an appended native `Empty` entry (`StashEffectiveState.WeightListEdit`), so lowering MEDS no longer raises FOOD. Same rule for the ammo presence cells. Writer, ODDS PER STASH and the Basic MIX preview share that one method.
* Basic **DRINKS** cell is now `loot.stashMixDrinks` (water, energy drinks and milk); the same-day `stashPresence.cheapDrinks` sidecar and the MILK IN MIX control are retired (old key accepted and ignored in presets).
* **BASIC MIX** card: MIX PREVIEW (now shows a grey **NOTHING** share when items were removed) + RGD-5 AMOUNT. Heights 695 / 823 DIP.
* Still relative Weight scaling (documented, not in ODDS PER STASH): SmartLoot world groups, DLC1 regular stash rows, Cabin/direct rows.

## 2026-11-16 — PARTLY SUPERSEDED (BASIC MIX card removed): STASH LOOT MIX built around ODDS PER STASH (ADJUST ODDS grid + presence sidecars)

**Supersedes the BASIC STASH card, the STANDARD STASH / RARE STASH chance cards and the IN MIX knobs.** Board order: SUPPLY REDUCTION + AMMO QUANTITY · ALL TIERS → **ODDS PER STASH** (unchanged) → **ADJUST ODDS** → **BASIC MIX**.

* **ADJUST ODDS** (258 DIP): same rows (AMMO, MEDS, FOOD, DRINKS, GRENADES, COUPONS) and same BASIC / STANDARD / RARE columns as ODDS PER STASH, so each control sits under the cell it moves. Each cell is its own small card (white hover, click selects it) with a compact rail, a subtle reference tick and the value in % (gold when changed); "—" where the game has no such loot in that tier (Standard food / grenades). Header right: `100% = GAME ODDS`. Hover hints explain the three cell kinds (share of game odds, share in the Basic mix, real chance for Basic RGD-5 and Rare coupons).
  * AMMO: Basic presence · Standard presence · Rare Ammo Chance
  * MEDS: `stashMixMedical` · Standard medical chance · Rare medical chance
  * FOOD: `stashMixFood` · — · Rare food chance
  * DRINKS: Basic drinks presence · Standard drinks chance · Rare drinks chance
  * GRENADES: Basic RGD-5 chance · — · Rare grenades chance
  * COUPONS: `stashMixCoupons` · Standard coupon chance · Rare coupon chance
* **Presence sidecars** (`StashPresenceViewModel`, preset block `stashPresence`, 0–100% in 5% steps, not catalog parameters): Basic ammo, Basic water/energy drinks and Standard ammo are single-category native Weight picks that always yield one item, and ItemGenerator has no category-level Chance. Below 100% the writer appends a native **`Empty`** weighted entry (`ItemPrototypeSID = Empty`, the game's own weighted "nothing" SID) so Empty / (total + Empty) = 1 − presence; 0% zeroes the real entries and writes Empty = 1. **Rare ammo** reuses the existing catalog *Rare Ammo Chance*: it now thins the Rare ammo Weight picks the same way, in addition to the early-game ammo Chance rows (older presets with Rare Ammo Chance below 100% therefore give less Rare ammo than before). The shared math is `StashEffectiveState.PresenceEdit` and is used by the writer and ODDS PER STASH alike. ⚠ `Empty` is native but no vanilla list mixes it with real items — confirm in game.
* **BASIC MIX** (162 wide / 180 narrow): MIX PREVIEW for the selected difficulty, **MILK IN MIX** (`stashMixDrinks`: the only drink in the Basic shared food/milk/bandage pick; also smart world stashes) and RGD-5 AMOUNT.
* Heights: 741 DIP wide / 823 DIP narrow. Audit: `tools/audit_stash_presence.py`.

## 2026-11-16 — SUPERSEDED: STASH LOOT MIX in player terms (odds view, real chances, IN MIX knobs, difficulty preview)

Builds on the tier-grouped layout below. Parameters, presets and writer output are unchanged; only what the board shows changed.

* **ODDS PER STASH** (new card under the two global sliders, 172 DIP): rows AMMO / MEDS / FOOD / DRINKS / GRENADES / COUPONS × columns BASIC / STANDARD / RARE. Each cell is the ≈ odds that one regular stash of that tier holds at least one item of that category, for the selected base difficulty, averaged over the four player ranks, computed from the native branches with the writer's own `StashEffectiveState` (Weight category = one weighted pick, its share counts; every Chance entry rolls on its own). Bar in the category color, subtle grey tick at the untouched value, number gold when changed. Vanilla examples: Basic meds Novice 100% / Veteran 51% / Master 5%; Rare coupons 20% / 10%. Smart world stashes are not in this table.
* **Standard / Rare chance cards** show the **real resulting chance range** of the category's rows at the selected difficulty (e.g. Standard meds `40–100%` on Stalker), not "% of original". Rail ends read **NONE** / **GAME ODDS**; only Rare Coupons keeps a direct `0%`/`100%` rail. Hover hints say the same.
* **Basic priority knobs** are captioned **MEDS IN MIX / FOOD IN MIX / DRINKS IN MIX** and read as a percentage (100% = full share, 0% = out of the mix).
* **MIX PREVIEW** follows the selected base difficulty (`MIX PREVIEW · NOVICE` …): Novice/Stalker show the Newbie Weight branch (higher ranks add a coupon entry), Veteran the Hard branch, Master the game's "Stalker" branch.
* Heights: 977 DIP wide / 1355 DIP narrow.

## 2026-11-16 — SUPERSEDED: STASH LOOT MIX grouped by tier (BASIC / STANDARD / RARE cards)

**Supersedes the free-floating LOOT PRIORITY · ALL TIERS knob row, BASIC · LOOT PREVIEW and the unlabeled RGD-5 pair.** Row 1 keeps the two global sliders (SUPPLY REDUCTION, AMMO QUANTITY · ALL TIERS). Below it everything Basic lives in one **BASIC STASH** card, matching the STANDARD STASH and RARE STASH cards:

* title row: **BASIC STASH** left, muted **LOOT PRIORITY** right;
* the MEDICAL / FOOD / DRINKS priority knobs (no own frame inside the card — `DrawStashWeightMixer(..., drawFrame: false)`); they act on Basic stashes and the smart world stashes, not on Standard/Rare (those are Chance-only for these categories), so the old "ALL TIERS" label is gone and the WHAT IT DOES texts say so;
* **MIX PREVIEW · VETERAN** directly under the knobs (source Veteran Basic Weight branch; the other difficulty branches use the same food/drink/bandage mix, some with coupons);
* RGD-5 CHANCE / RGD-5 AMOUNT inside the card.

Heights: 797 DIP wide / 1175 DIP narrow (was 785 / 1159). Parameters, writer output and interactions are unchanged.

## 2026-11-16 — CURRENT: BREAKABLE BOXES — sliders beside the preview, one consolidated AMMO MIX card

**Supersedes the two separate SNG POOL / NATO POOL cards and the fixed 715-DIP board.** SNG and NATO stay two bars because they are different physical boxes with different source pools (2.1 `DestructibleStash_AmmoSNG`: 9×18, 9×19, 5.45, 12 GA 2–4; `DestructibleStash_AmmoNATO`: .45 ACP, 9×19, 5.56, 12 GA 5–10; every row Weight 2), but the weight-share visual is now **one card**.

* **Layout** (`LayoutAmmoDistribution(width)`): at ≥ 760 DIP the two yield sliders (AMMO PER BOX, GRENADES PER BOX) are stacked in a compact 220–270 DIP left column and **AMMO YIELD PREVIEW** fills the space beside them (its two tile rows are vertically centered); below 760 DIP the sliders sit side by side above the preview. Tiles show caliber + rounds if rolled only.
* **AMMO TYPE MIX** knobs follow, then **AMMO MIX PER BOX**: one 96-DIP card with an SNG bar and a NATO bar (shares normalized per box; SNG counts 9×18 and 9×19 under the one 9 mm weight), percentages inside a segment when it fits, a 0% family has no segment, and **one shared four-family legend** in the knob colors.
* Board height is measured from the same geometry instead of 715 DIP. Writer output, parameters, knob snap and SNG validity guard are unchanged.

## 2026-11-16 — CURRENT: NPC LOOT mod card renamed MOD LOOT SCARCITY

The NPC LOOT corpse mod-sidecar dial is captioned **MOD LOOT SCARCITY** (card title *Mod Loot Scarcity*), pairing with SCARCITY. `DrawNpcCompactDial(..., captionInset)` centers a caption in the space right of a caption-row checkbox and shrinks it (9.4 → min 7.4 DIP) only when it would not fit, so the card never widens. Behavior, preset fields and writer output are unchanged.

## 2026-11-16 — CURRENT: gamer-facing WHAT IT DOES text, tab by tab (all tabs done)

Every catalog `rationale` is being rewritten tab by tab (Combat → Survival → Health → Stamina → Loot → Stashes → Economy → Equipment → Environment → A-Life → Master) into plain gamer language: what you feel in play, the vanilla value per difficulty taken from the catalog's own `vanilla` field, and one practical tip — no CFG keys or file names. Technical detail stays in the separate value / logic / interaction sections. Custom radar controls of each tab get per-card selection as the tab is done: the card's owning parameter is passed to `dc.DrawTrackedRoundedRectangle(..., owner)` and a click anywhere in the card raises `ParameterSelected`.

* **Combat (done):** all 28 parameters, including the 13 per-species mutant health entries that previously had no text (vanilla HP from the radar's source table). `MutantHealthRadar` now selects the clicked mutant or MUTANT HIT DAMAGE card.
* **Survival (done):** 57 parameters rewritten (consumable effects, hunger, fatigue, bleeding, sleeping, alcohol, radiation). `BleedingCurveControl`: the BLEED SEVERITY / RECOVERY cards select their parameter, the MEDIUM / SEVERE stage cards select their threshold. `DrunkennessControl`: BEER / VODKA cards and their progression strips select that drink's strength. `CardHoverTracker.PushOffset(Vector)` mirrors a `TranslateTransform` on the drawing context (Drunkenness draws below its header through one) so hover and selection stay aligned; a card recorded twice (chrome + owner tag) keeps the owner.
* **Health (done):** all 18 parameters (core health, low-HP recovery, healing amounts, bleed removal, radiation removal). `MedicalHealingRadar`: a click anywhere in an item lane selects the HEAL or BLEED bar of that item nearest to the click; a click in the RADIATION REMOVAL group selects the nearest radiation bar.
* **Stamina (done):** all 23 parameters (core stamina, action costs, exhaustion & second wind, movement drain, traversal, water, carry weight). Both `ActionCostsRadar` boards (ACTION COSTS and EXHAUSTION & RECOVERY) select per card through the shared `CardHoverTracker.SelectAt(point, targets)`: the card's owner if it has one, otherwise the control inside that card nearest to the click (MOVEMENT / MELEE groups pick the nearest action bar).
* **Loot (done):** all 37 parameters (NPC loot, breakable boxes, 14 mutant part chances, world loot removal and shuffles). `MutantDropRadar`: each mutant card selects its part chance. `WorldLootRemovalRadar`: each removal lane selects its population (the MOD ITEMS lane is a preset sidecar, not a catalog parameter, so it keeps the anchor text). NPC LOOT keeps its own `NpcLootCards` card texts.
* **Stashes (done):** all 42 parameters (supply reduction, content mix, medical composition incl. medkit stack floors/caps as shown on the board — MAX 5 = game cap, MAX 0 = none, MIN 0 = game floor — stash gear, Basic / Standard / Rare amounts and chances; stash ammo amount is one slider mirrored to all three tiers, so its three texts say so). `StashAmmoRadar`: each tier card selects its ammo amount.
* **Economy (done):** all 94 parameters (trading, stock, item values, services, repair per reputation, quest coupons, the 40-cell Trader Buys and 31-cell Trader Stock matrices — each cell names its trader type, item kind and vanilla state; the Trader Stock named-trader reference is still appended). `ItemPriceScalersRadar`: each item-value lane selects its price parameter.
* **Equipment (done):** all 6 parameters (armor durability, weapon wear, ammo / consumable / weapon / armor weight). Equipment has no custom radar: its WEAR and WEIGHT boards are `AggregateVisualControl` families, which already select per card.
* **Environment (done):** all 17 parameters (global anomaly multiplier per difficulty, per-anomaly base damage, Clicker / Glass Shards / Soap Bubble / Fireball / Diamond effects, Flycatcher slowdown, psy drain). `AnomalyDamageRadar`: a click anywhere in an anomaly lane selects that anomaly; the borderless GLOBAL MULTIPLIER area is recorded as a card with `CardHoverTracker.Record(card, 4, global)`, so it gets the white hover outline and selects the global multiplier.
* **A-Life (done):** all 19 parameters (human squad cap per player rank — vanilla 3 / 4 / 5 / 6 — and per-species mutant group caps with their vanilla Newbie / Experienced / Veteran / Master limits; the hidden generic mutant limit says why it is unused). `HumanGroupSizeRadar` and `MutantGroupSizeRadar`: a click anywhere in a rank lane or species card selects it, not only on the bar.
* **Master (done):** all 20 parameters (low-HP, weaker meds, starvation, radiation and severe-fatigue bundles with their vanilla Master values; every bundle switch states it is ON only on vanilla Master). Its boards are `AggregateVisualControl` families, which already select per card.

**Result:** all 361 catalog parameters carry gamer-facing WHAT IT DOES text, and every custom control selects per card (owner tag or nearest control inside the card via `CardHoverTracker.SelectAt`).

## 2026-11-16 — CURRENT: white card hover on every control, all tabs

**Extends the NPC LOOT white card hover to the whole app** and supersedes every older "cards never glow" rule. Control-level hover (white dial pointer, handle rings, chip icons, checkbox edge) is unchanged and still drawn by each control.

* **Shared layer:** `Controls/CardHoverTracker.cs`. While a control renders inside `BeginRender()`, every filled + outlined rounded rectangle drawn with `dc.DrawTrackedRoundedRectangle(...)` (drop-in for `DrawRoundedRectangle`) and every `IndustrialChrome.DrawRecessedCard` is recorded as a card. Shapes smaller than 46 × 30 DIP, shapes equal to a clickable element (chips, pills, buttons) and shapes covering > 80% of the control (board frames) are not cards. The **smallest card under the pointer** gets a 1.2-DIP **white** outline along its own border and corner radius, drawn on top.
* **Coverage:** `AggregateVisualControl` (every family; NPC LOOT keeps its explicit `NpcLootCards` layer) and all twelve custom controls — ActionCosts, AnomalyDamage, HumanGroupSize, ItemPriceScalers, MedicalHealing, MutantDrop, MutantGroupSize, MutantHealth, StashAmmo, WorldLootRemoval radars, BleedingCurve and Drunkenness (their former `OnRender` is now `RenderCardContent`, wrapped by the tracker). Plain parameter rows in the list get the same white border on hover via a `MultiDataTrigger` (not on rows that host a visual control).
* **Click → rationale:** in every `AggregateVisualControl` family a click anywhere in a card selects the control in that card nearest to the click and shows its WHAT IT DOES text (even for families that previously kept the anchor text). NPC LOOT cards show their own gamer-facing card text. Plain rows already select on click. The twelve custom controls now select per card as well (see the gamer-facing WHAT IT DOES entry above).

## 2026-11-16 — CURRENT: NPC LOOT card names, white card hover and per-card panel text

**Card captions** (on-card): **BONUS PACKS** (package chips), **NEED BOOST**, **SCARCITY** (`loot.genericCorpseReduction`), **MED DROPS** (`loot.npcMedicalChance`), **MOD LOOT SCARCITY** (corpse mod sidecar; formerly MOD LOOT CUT — caption is centered right of its checkbox and steps down from 9.4 to ≥7.4 DIP only if it would not fit), **WEAPON CONDITION** (`loot.droppedWeaponCondition`), **AMMO PACK SIZE** (`loot.npcWeaponAmmoSupply`), **FOOD**, **DRINKS**, **MEDICAL**. Catalog IDs, catalog labels and presets are unchanged.

**White card hover:** every NPC card registers its rectangle while painting (`RegisterNpcCard`). With the pointer anywhere inside a card, a 1.2-DIP **white** outline is drawn along that card's own border (same 4-DIP corners), on top of everything else on the board. This supersedes the older "cards never glow" rule **for the NPC LOOT board only**; control-level hover (white dial pointer, chip icon, handle ring) is unchanged.

**Per-card panel text:** clicking anywhere in a card (including its own control) selects that card. `NpcLootCards` holds, per card, the owning catalog parameter (sidecar cards use the `loot.npcCorpseBonus` anchor), a short Title-case panel title, a gamer-friendly WHAT IT DOES text (plain words, no CFG terms) and a CONTROLS hint. The right-hand panel binds to `PanelTitle` / `PanelRationale` / `PanelControlHelp`; while a card is shown, the technical value / logic / interaction / effective sections are hidden. Selecting a parameter from the list restores its normal panel.

## 2026-11-16 — CURRENT: NEED BOOST knob and full-height rank lane

**NEED BOOST** (`MainViewModel.CorpseSmartLootNeedBoost`, preset sidecar `corpseSmartLootNeedBoost`, not a catalog parameter) is a fifth 88-DIP knob in the NPC top row, immediately right of CORPSE SMART LOOT: row = selector 1.5 units + NEED BOOST, FEWER SUPPLIES, MED DROPS, FEWER MOD ITEMS (1 unit each, `(contentWidth − 4·gap) / 5.5`); below 600 DIP of content the selector is centred alone and the four knobs share the next row. Same shared 270° dial chrome: caption `NEED BOOST`, value `0×`…`2×` (yellow digits only when ≠ 1×), muted endpoints `OFF` / `2×`, neutral 1× reference pointer. Range 0–2× in 0.05× steps; drag, wheel, ←/→, Home (OFF), End (2×), right-click / R back to 1×. Muted and inert while no package chip is on (value kept). Writer: for every group of the selected packages, `Max = clamp(0.1 + (vanillaMax − 0.1) · boost)`, then FEWER SUPPLIES scales Min and Max; `0×` = flat 10%, `1×` emits nothing.

**Rank lane (supersedes the 12-DIP bars):** each item row ends with a lane at the card's right edge spanning the full row height — four 7 × 24 DIP columns, 2.5-DIP gaps, N / E / V / M initials once in the card header. Each column has a recessed 0–100% well (border tint), a solid category-tint fill for the Chance after this board and a bright muted outline at the vanilla height (always visible), plus a baseline. The value readout sits left of the lane and the rail ends before it; labels ellipsize before the value. Board heights are unchanged.

## 2026-11-16 — CURRENT: CORPSE SMART LOOT as three independent package chips

**Supersedes the three radio chips MED + AMMO / WATER / NONE.** `EconomyDifficulty.CorpseSmartLoot.GeneralNPC` is a native list, so the card now shows **three toggle chips — MED, AMMO, WATER** — each with its own licensed pictogram (Tabler first-aid-kit, MDI ammunition, Tabler bottle). Any subset is valid; all off = none. Selected chip: accent fill/border, accent icon and caption; unselected: muted icon, neutral caption; hover: white icon. Clicking a chip toggles only that package. Same card geometry, chip size (max 88 × 43 DIP) and title; no NONE chip and no explanatory text.

**Value format:** `NpcCorpsePackages` composes the list in the canonical order Medicine, Ammo, Water, joined by `, ` — the three vanilla strings (`NPC_Medicine_Smart, NPC_Ammo_Smart`, `NPC_Water_Smart`, empty) are byte-identical, so old presets and reference markers keep working. The parameter exposes all 8 subsets as choice options. BONUS AMMO is active whenever AMMO is on; FEWER SUPPLIES clones and links exactly the selected packages (e.g. `TCD_Supply_NPC_Medicine_Smart, TCD_Supply_NPC_Water_Smart`). Right-click still restores the selected base difficulty's vanilla list.

## 2026-11-16 — CURRENT: NPC item rows are source multipliers with rank bars

**Supersedes the absolute 0–100% per-item Chance rows.** Each FOOD / DRINKS / MEDICAL row is now a **0–3× multiplier of every native Chance** of that SID (0.05× grid, clamped at 100%), so the vanilla growth by player rank is kept. Value right reads `1.25×` (yellow only when ≠ 1×); unchecked stays a muted `—`. The rail spans 0–3× with a neutral 1× reference tick and no caption. Drag, ←/→ (0.05×), Home 0×, End 3×, Space toggles, right-click / R unchecks. A checked medical row replaces MED DROPS for its SID; FEWER SUPPLIES still applies last. Presets save `multiplier`; old `chancePercent` presets keep their literal Chance (shown `40%`) until the row is edited.

**Rank bars:** each row has a fixed four-column lane just left of the value (4.5-DIP bars, 2.5-DIP gaps, 12 DIP tall) for player rank **N / E / V / M**; the initials sit once in the card header above the lane. (Superseded below by the 24-DIP rank lane.) Dim muted bar = vanilla average Chance, category-tint bar = Chance after this board (row multiplier or MED DROPS, then FEWER SUPPLIES) for the selected base difficulty; a raised value shows a muted tick at the vanilla height; empty ranks keep a 1-DIP stub. Averages are over the role pools that can carry the item (`NpcConsumableRankProfile`, from the writer baseline; same transform as the CFG writer via `NpcConsumableItemViewModel.ScaleSourceChance`). Labels ellipsize before the lane. Board geometry and heights are unchanged.

## 2026-11-16 — CURRENT: NPC loot controls now reach roaming NPCs (no UI change)

The NPC LOOT & EQUIPMENT controls MED DROPS, the ten FOOD / DRINKS / MEDICAL item rows, the consumable half of FEWER SUPPLIES and DROPPED WEAPON CONDITION previously reached only 31 settlement `GuardNPC_*` + 2 custom loadouts. Their writer scope is now the **92 ordinary-human loadouts** (roaming `GeneralNPC_*` + guards; 4 DLC1 NORD), 738 weapon rows. Layout, captions, values, presets and interaction are unchanged. Details and in-game checklist: `docs/generators/NPC-ORDINARY-HUMAN-SCOPE-2.1-2026-11-16.md`.

## 2026-11-16 — CURRENT: World Item Spawns compact list cards

**Supersedes the two-column stretched-pill layout** (left Weapon Shuffle / Density / Unique block, right column of four 44-DIP full-half-width toggle pills with the checkbox at the far right, fixed 275-DIP height). Parameters, the Weapon Shuffle ⇄ Extra Stash Gear exclusivity, density dependency, writers and presets are unchanged; layout and paint only.

**Geometry:** `LayoutWorldLoot(hostWidth)` — one centered column capped at **620 DIP**, starting at Y=55. Three equal-height cards (**139 DIP**) in a 1.3 : 1 : 1 row with 10-DIP gaps: **WEAPONS**, **SHUFFLE**, **REMOVE**. Below 440 DIP of content WEAPONS spans the row and SHUFFLE + REMOVE sit side by side beneath it. Measured height comes from the same geometry (`WorldLootHeight`): **208 DIP** wide.

**Cards:** muted bold card title + hairline (same as NPC item columns). Each toggle row is the universal 20-DIP `BooleanCheckboxChrome` **immediately left** of a short Title-case label; the hit target covers only checkbox + caption, never the card width. Checked captions are full text color, unchecked slightly dimmed, disabled muted.
- **WEAPONS:** `Shuffle Loose Weapons` (`loot.worldWeaponShuffle`), indented dependent **Density** row (label left, single value right, native rail + reference tick, yellow digits only when modified, muted while the shuffle disables it, value kept), `Shuffle Unique`.
- **SHUFFLE:** `Attachments`, `Blueprints`. **REMOVE:** `Detectors`, `Armor`. Two-row cards spread their rows evenly over the shared card height — no empty card bottoms.

No ON/OFF text, no stretched pills, no Vanilla/Base captions. `tools/audit_project_consistency.py` guards the list grammar and forbids `DrawTogglePill` in this renderer. Wine visual acceptance remains a local step.

## 2026-11-16 — CURRENT: NPC Loot three-tier redesign

**Supersedes every earlier NPC LOOT & EQUIPMENT layout entry** (centered lone selector, AMMO QTY knob + 3×3 BONUS AMMO STACKS tiles, condition beside three knobs, DEFAULT item labels). Behaviour, sources, CFG writers, presets and hit/reset semantics are unchanged; only layout and paint change.

**One centered column, capped at 780 DIP** (`NpcLootMaxContentWidth`), never full host width. `LayoutNpcLoot(hostWidth, showBonusAmmo)` returns `ContentLeft` / `ContentWidth` and drives paint, hit targets and measurement. Three tiers:

1. **Top row (88 DIP):** CORPSE SMART LOOT selector (1.5 units) + **FEWER SUPPLIES** (`loot.genericCorpseReduction`), **MED DROPS** (`loot.npcMedicalChance`), **FEWER MOD ITEMS** (corpse mod sidecar) knobs (1 unit each), 10-DIP gaps, when content width ≥ 600 DIP. Below that the selector (max 330 DIP) sits centered on its own row and the three knobs share the next row. Knob grammar, MOD ITEMS checkbox and 270° interaction are unchanged.
2. **Middle row (139 DIP):** DROPPED WEAPON CONDITION in the left half, **BONUS AMMO** in the right half (content ≥ 520 DIP; otherwise stacked). The ammo slot is **always reserved**: with WATER/NONE the same card is drawn muted and locked (no hit target, saved value kept), so the row never leaves an empty half.
3. **Item Chance columns:** FOOD / DRINKS / MEDICAL inside the same capped column, each header with a small category dot using the STASH LOOT MIX tints (`StashMixPalette` food / drinks / medical). All three cards share the tallest card's height (4 rows); the 3-item groups spread their rows evenly inside it, leaving no empty card bottoms.

**BONUS AMMO card** is the shared Stamina Usage `DrawHorizontalTrackCard`: label left, single live `N×` value right (only modified digits yellow), native rail with reference tick and muted 0/3 endpoints; drag, wheel, keyboard and right-click reset. The AMMO QTY knob is retired. Beneath a hairline, nine compact `calibre … min–max` rows (3 columns) show the scaled stacks; calibre muted, counts yellow only when the multiplier is modified. No rank captions, no tiles.

**Per-item rows** keep checkbox, Stamina Usage label-left / value-right, 3.5-DIP rail and 5.5-DIP handle. Unchecked rows show a muted **—** (`NpcConsumableItemViewModel.UntouchedText`) and a faded rail with no handle — the word DEFAULT is retired as redundant text.

**Knob captions** are player-facing: FEWER SUPPLIES (0% = untouched, 100% = none), MED DROPS (native 0–2× multiplier), FEWER MOD ITEMS (opt-in 0–100% mod item removal). Catalog labels, IDs and presets are unchanged.

**Measured heights:** 470 DIP at host ≥ 634 (content ≥ 600) for every package; 568 DIP at 600-DIP host. Contract tests (`GenericSupplyReduction`, `NpcConsumableChanceFirstPass`) and `tools/audit_project_consistency.py` assert this geometry. Wine visual acceptance remains a local step.

### 2026-11-16 — NPC knob wheel CS0136 fix

In `AggregateVisualControl.OnMouseWheel`, the optional MOD ITEMS sub-branch now uses `modWheelDirection` rather than declaring `direction`, which already exists in the enclosing method scope for all native knob wheel handlers. This removes C# CS0136 without affecting 1% wheel increments, other knob input, selected-state layout, presets, or CFG output. The project consistency audit now checks both distinct wheel variable names; local .NET/Wine compilation is still the acceptance gate.

## 2026-11-16 — CURRENT: three matched NPC supply knobs

The always-relevant middle tier of **NPC LOOT & EQUIPMENT** is three equal-height **88-DIP native 270-degree knob cards**: **SUPPLY REDUCTION**, **STANDARD MED**, and **MOD ITEMS**. All share one precise dial renderer (same arc, native tick sampling, neutral reference pointer, center value, small muted min/max labels and white hover pointer). The actual range matters, not the graphic: corpse supply reduction is **0–100% in 5% increments**, Standard Med remains its native **0–2×** multiplier, and Mod Items remains an optional **0–100% in 1% increments** source-mod reduction. Only modified numeric digits become yellow. Keep the fourth, wider **DROPPED WEAPON CONDITION** two-ended range rail unchanged. The centered three-mode SmartLoot selector and optional MED + AMMO amount knob/preview remain unchanged.

**MOD ITEMS** stays a true independent preset sidecar, not a fabricated catalog parameter: its existing small opt-in checkbox sits in the left of the knob header. Unchecked means muted non-interactive dial and no CFG effect, but retains the saved percent. Checked allows circular click/drag (same 270° angular mapping as the source knobs), 1% mouse wheel or keyboard increments, Home/End, and right-click/R reset of percentage only. Checkbox toggling does not reset its percent. No clickable phantom bar or stale rectangle remains; pointer targets follow dial geometry. The NPC family now admits wheel editing for the native source knob values too, matching other knob boards.

Existing shared responsive layout, heights, source category chance editors, percent DEFAULT labels, preset schema, supply reduction CFG writer, original mod allowlist, and source 361-parameter catalog remain unchanged. Source audits assert both native knobs and opt-in sidecar knob, their percentage/step contracts, and removal of the old horizontal rails. Local Windows/Wine compilation and visual testing remain separate acceptance gates.

---

## 2026-11-16 — CURRENT: gamer-friendly NPC loot control grammar

**Two native multipliers use compact 270-degree knobs, not crowded sliders:** `AMMO QTY` (`loot.npcWeaponAmmoSupply`, only visible in MED + AMMO) and `STANDARD MED` (`loot.npcMedicalChance`, visible in all packages). Each knob lives in its existing **88-DIP card**, keeps the exact native multiplier scale, tick step, original reference marker and numeric readout, and inherits the shared 270° `HitKind.Knob` click/drag, wheel, keyboard and right-click-to-reference behavior. Hovered pointer turns white; only modified digits turn yellow, not the units. Min/max multipliers are small and muted at the outside edges. No additional title bar or redundant BASE/Vanilla labels.

**Percentages and ranges stay as real sliders:** `SUPPLY REDUCTION` remains a horizontal 0–100% scarcity rail, checked `MOD ITEMS` remains an opt-in 0–100% rail with native checkbox, `DROPPED WEAPON CONDITION` keeps its two-handle MIN/MAX physical range rail, and FOOD/DRINKS/MEDICAL per-item Chance editors keep compact literal 0–100% tracks with muted DEFAULT when off. The centered three-way SmartLoot chooser remains the only top selector, and AMMO QTY plus BONUS AMMO STACKS are absent under WATER/NONE.

**Layout lock:** The knob changes are entirely within existing card bounds. No row is enlarged, no new panel is added, and `LayoutNpcLoot(hostWidth, showBonusAmmo)` continues to control paint and measurement. Wide, medium and narrow heights, mode-specific visibility and source control hit ownership do not change. Source IDs, CFG writers, serialized presets, generator Chances and mod allowlists are untouched. The static source audits assert dial construction and selected-only presentation; successful Wine rendering remains a separate acceptance step.

---

## 2026-11-16 — CURRENT: centered NPC SmartLoot selector with contextual controls

The three native CORPSE SMART LOOT options, MED + AMMO / WATER / NONE, sit alone in one centered top selector (330-DIP max width, 88-DIP height, Y=54); no unrelated editor shares their row. The source options remain mutually exclusive and their original source values are unchanged.

MED + AMMO alone reveals its AMMO QTY slider and nine-cell BONUS AMMO STACKS sample preview below the selector. Both disappear entirely under WATER or NONE, including hit targets and layout space. Those options have no other package-specific child editors. Switching away does not erase the bonus ammo multiplier saved in the preset; the existing inactive-package editing guard still applies.

SUPPLY REDUCTION, STANDARD MED, MOD ITEMS, DROPPED WEAPON CONDITION, and FOOD/DRINKS/MEDICAL per-item controls remain independently relevant in all three modes and are always displayed. At host width 900 DIP or more, supply, standard med and mod cards share a tier with the wider two-handle condition panel (42% of usable space). Below 900 DIP those three scalars sit alongside each other and the condition card moves to a centered following row. Optional ammo cards stand side by side at 680 DIP or wider; below 680 DIP they stack without crushing the nine sample cells.

A single LayoutNpcLoot(hostWidth, showBonusAmmo) method determines paint rectangles, target locations, consumable placement and measured height; changing the choice CurrentText invalidates WPF measurement. At widths 920 / 860 / 600 DIP, total heights are 619 / 717 / 815 for MED + AMMO and 470 / 568 / 568 for WATER or NONE. The unchecked per-item label remains DEFAULT. Game CFG writers, presets, source parameters, third-party mod allowlists and the Echo/attached-ammunition exclusions are unchanged. Contract checks updated; real Wine visual acceptance remains required.

---

### 2026-11-16 — NPC wide preview CS0136 build correction

In `DrawNpcLootLoadout`, the wide middle-tier layout uses `middlePreviewWidth` for the panel width and keeps `previewWidth` for the later per-sample tile width. This eliminates a C# nested/local variable name collision (CS0136). Layout geometry, hit targets, gameplay CFG, and preset values are unchanged. The consistency audit guards the distinct names; Wine build and visual verification remain local acceptance steps.

## 2026-11-16 — CURRENT: NPC loot layout reflow and DEFAULT labeling

The NPC Loot & Equipment panel uses available width instead of constraining four primary controls to a 726-DIP island. **CORPSE SMART LOOT**, **AMMO QTY**, **STANDARD MED** and **MOD ITEMS** fill one 88-DIP strip (10-DIP gaps; source selector 36%, ammo and med 21% each, mod remainder) when the host is at least **820 DIP** wide. Below 820 DIP they form two readable rows (SmartLoot + Ammo, then Medical + Mod), capped at 640 DIP rather than squeezing the three native source-choice chips. Checkbox, mod opt-in and marker interactions are unchanged.

At host width **at least 900 DIP**, the three middle elements sit **in the same horizontal row**, not stacked vertically: **SUPPLY REDUCTION** (22% of usable width, compact 88-DIP slider centered vertically), **BONUS AMMO STACKS** (39%, nine read-only samples in a roomier 3×3 layout with 31-DIP tiles), and **DROPPED WEAPON CONDITION** (remaining 39%, two native MIN/MAX handles). The full band is 139 DIP high and uses 12-DIP gaps. The condition card displays the trader acceptance threshold on its own line to avoid colliding with the title or MIN/MAX values. At 820–899 DIP, supply + bonus share a row and condition moves directly beneath; below 820 DIP the top four controls also wrap. FOOD, DRINKS and MEDICAL remain three aligned columns beneath this tier. Responsive heights: **472 DIP** at ≥900, **623 DIP** at 820–899, **721 DIP** below 820. All positions and hit targets use the same width breakpoints.

Unchecked NPC per-item Chance controls display muted **DEFAULT**, never **CFG**; this remains a literal untouched source-Chance state, not a fabricated baseline percentage. No CFG writer, source probability, native catalog ID, preset representation, mod allowlist or gameplay logic changes. Static checks cover narrow/intermediate/wide measurement and display text; local Windows/Wine visual testing is still required.

---

## 2026-11-16 — CURRENT: two native generic supply-reduction controls

Two independent **source-backed** controls are now hosted inside the existing WPF families, without creating another full-width matrix. `loot.genericCorpseReduction` (NPC LOOT & EQUIPMENT) and `loot.genericStashReduction` (STASH LOOT MIX) both range from **0% to 100% in 5% steps**, with **0% original CFG/no edits** as the fixed default. Their main UI label is **SUPPLY REDUCTION**. Each source is part of the existing aggregate reset/selection family, and its real value is serialized in presets; old 359-value presets load with both new sources at their 0% defaults. Original item priority remains on the established `Weight` mixer. No Echo detector or weapon-attached ammo controls have been added.

**NPC board:** The four 88-DIP SmartLoot / Ammo Qty / Standard Med / Mod Items cardlets remain a single centered row at host width >=714 DIP or two pairs at narrower widths; the new reduction slider is an independent compact **328-DIP max-width, 74-DIP cardlet below those peers** rather than adding a fifth unreadably thin column. Bonus Ammo example/condition/per-item Chance bands move down by **82 DIP**. Measured family heights become **640 DIP** at >=714 and **738 DIP** below 714 (using the existing common preview/consumable top functions). The new master reduces 104 normal-human Food/Drinks/Medical CFG `Chance` rows in six cloned pools/33 approved redirects **after** checked absolute Chance and STANDARD MED, and scales the original 39 optional corpse SmartLoot spawn endpoint pairs. At 100%, it selects the existing native **None** bonus state in emitted CFG without overwriting the saved package choice. Carried weapons, attached ammo, armor, quest and named NPCs are unchanged.

**Stashes board:** At >=700 DIP host width, the new source control and existing **AMMO QUANTITY · ALL TIERS** are **two compact 56-DIP peer tracks side-by-side** above the original Weight mixer. At narrower widths they stack and all lower sections move by 64 DIP; measured panel heights **785 / 1159 DIP**. The master applies a single last-stage multiplier to eligible 22 ItemGenerator item Chance groups, reduces `MinCount/MaxCount` for the 19 Weight-only groups (positive one-item rolls cannot be halved, and selection ratios do not change), and scales native `MinSpawnChance`/`MaxSpawnChance` of all approved, private world SmartLoot clones. Existing category Weight ratios, spawned item SID lists, difficulty/rank gates, coupon source rules, protected actor guards, DLC1 allowlists, and separately opted-in Extra Stash Gear and mod items are unchanged. At 100%, source 0 endpoints, zero item selection and zero count are emitted; **live engine zero-endpoint/fallback behavior is not yet verified**. A slider percentage is NOT a promise that the same percentage of physical corpses or stashes will be empty.

**Code and tests:** `CfgPatchWriterService.GenericLootReduction.cs`, the existing NPC/three-tier/World SmartLoot writer partials, shared `StashEffectiveState`, `parameters.json` (361 params), baseline (361 supported), `MainViewModel`, WPF `AggregateVisualControl`, and `tests/LootSpecialGeneratorsContract/GenericSupplyReduction.cs` must change together. The tests exercise 0/50/100 baseline semantics and native group field identity. Static source/CFG acceptance is distinct from successful Wine display and game-runtime loot verification.

---

## 2026-11-15 — CURRENT: one horizontal NPC SmartLoot control strip

The `NpcLootLoadout` renderer now places four **peer controls in one horizontal row**, not four full-width blocks: **CORPSE SMART LOOT** (three exact MED + AMMO / WATER / NONE chips), **AMMO QTY** (optional bonus stack multiplier 0–3×), **STANDARD MED** (independent standard-medical Chance multiplier 0–2×), and **MOD ITEMS** (disabled-by-default mod Chance reduction 0–100% with a small checkbox). The strip begins at local **Y=54**, with four bordered cardlets of **88 DIP** height, **8 DIP** gaps, and a centered total width cap of **726 DIP**. At host width **at least 714 DIP**, the package card receives 36% of usable row width, ammo and standard-medical cards each 21%, and Mod Items the remainder. The two source sliders use Stamina Usage-like left labels / right values, one rail per card, source markers, hover feedback, changed numbers only in yellow, and right-click reset. Inactive bonus ammo stays muted under WATER/NONE. Mod checkbox, opt-in semantics, reset, 1% rounding and audited PAK allowlist are unchanged. There are no redundant Base/Vanilla captions or mod rail endpoint labels.

At host widths **below 714 DIP**, the strip reflows **only** into two centered horizontal pairs (SmartLoot + Ammo on the first row, Standard Med + Mod Items on the second), capped at **540 DIP** total peer width; it never truncates the SmartLoot chips to force four unreadable cards. The **nine-sample bonus ammo preview** and **MIN/MAX weapon-condition band** remain distinct read-only/editable sources below the strip, each in a centered card capped at **548 DIP** width. Both retain their native functionality; **Food / Drinks / Medical** remain ten checkbox + literal-Chance controls in their existing 3-column block.

Geometry is driven by **one shared width breakpoint** for measurement and drawing. Wide: preview Y=154, condition Y=264, consumables Y=391, aggregate height **558 DIP**. Narrow: preview Y=252, condition Y=362, consumables Y=489, aggregate height **656 DIP**. The lowest item card ends 9 DIP above the measured bottom at both widths. The mod card no longer sits below the weapon range. No CFG writer, source SID, preset key, direct edit point or mod allowlist changes.

**Explicit exclusion:** Echo Detector Chance is **not** to be implemented or surfaced in the NPC UI. Although 36 Echo entries were cataloged in an earlier research audit, they remain research-only; this is a product decision, not a claim the source fields are invalid. New weapon-attached ammo quantity controls remain a separate candidate for further source validation, not part of this UI-only commit.

The source-contracted test checks heights at 760- and 600-DIP host widths, while `tools/audit_mod_loot_sidecars_21.py` asserts the peer strip, mod card and common breakpoint. These tests do not establish game runtime behavior or a local Wine visual acceptance.

---

## 2026-11-15 — CURRENT: NPC corpse loot literal Chance and compact 720-DIP board

The **NPC LOOT & EQUIPMENT** aggregate measures **720 DIP**, retaining four source catalog IDs and ten optional SID-specific Chance editors. The three-column **FOOD** (3), **DRINKS** (3), **MEDICAL** (4) area begins at **Y=553**. Each item row uses a 15-DIP checkbox, aligned item caption and value, and a 0–100% rail with 1% steps. Unchecked: muted **DEFAULT**, no item-specific override. Checked: literal `Chance = percentage / 100`; **100% = Chance 1** on eligible entries, not a guarantee for every corpse. Right-click or R disables that row override. Old multiplier presets remain `×` until changed.

**STANDARD MED** is a separate 0–2× multiplier for 58 medical entries (only those without a checked SID-specific override). **CORPSE SMART LOOT** selects the native three packages; **BONUS AMMO QTY** changes optional SmartLoot stack sizes and is disabled unless MED + AMMO is selected; **DROPPED WEAPON CONDITION** preserves its two-handle MIN/MAX behavior. The nine-example bonus ammo preview is **98 DIP** tall (Y=238); weapon condition is **115 DIP** (Y=348); corpse MOD ITEMS is **68 DIP** (Y=474), centered and capped at **420 DIP** width. Redundant mod percentage endpoints are gone. The 3-column item editor begins Y=553 and ends at Y=711; there are 9 DIP of lower padding. The board does not expand to full screen. Only actual effective changes turn yellow.

No writer or preset semantics change: original six private consumable pool clones, 104 Chance fields, 33 scoped human redirects, rank gates, and mod allowlists remain. The independently audited 121 NPC weapon-attached-ammo entries and 36 Echo detector Chance entries remain future candidates, **not shipped sliders** until their path/value fixtures and gameplay outcomes are validated. This audit documents static integrity, not a local Windows/Wine build.

---

## 2026-11-15 — CURRENT: Base Difficulty visibility for source-exclusive controls

**Authoritative visibility rule:** only the five Master-only native punishment bundles and their dependent members on the `master` tab are available when Base Difficulty is **Master**. On **Novice / Stalker / Veteran** the complete Master tab is collapsed (not a blank or grey panel); its five aggregates and members are hidden and non-editable. On Master the tab and its existing compact controls are visible and work unchanged.

The `ParameterViewModel.IsAvailableForReferenceDifficulty` predicate applies uniformly to the Master tab and all of its backing source members, not just visual anchor cards. `TabViewModel.IsVisible` controls the TabItem via a `BasedOn` style that retains the canonical App.xaml tab chrome. Changing Base Difficulty or loading a preset refreshes visibility and moves selection away from a hidden tab. Disabled/unavailable controls contribute **no** modified source fields to the CFG writer; their preset values remain serializable for backward compatibility. No new catalog IDs, data files or fake BPatch branches.

**Do not overgeneralize:** a source having different defaults at each difficulty does **not** mean the editor belongs only to one of those difficulties. The baseline contains 27 direct selected-difficulty parameter families, each with all four SID routes (Easy/Medium/Hard/Stalker). In particular, **Extra Corpse Loot** remains a selectable custom package on *all* four Base Difficulties, as does ordinary NPC Medical Drops; the additional Bonus Ammo editor is gated by the chosen `NPC_Ammo_Smart` package, not by the Novice label. Ordinary Survival, Combat, Economy and Stashes controls remain in their current tabs.

Source scope and proposed safe future NPC corpse loot granularity are documented in `docs/generators/NPC-CORPSE-LOOT-GRANULARITY-2.1-2026-11-15.md`. No new corpse loot writer controls are introduced by this audit. Static contract: `tests/AllControlsPatchContract/ReferenceDifficultyVisibility.cs`.

---

## 2026-11-15 — CURRENT: NPC standard medical drop independence (baseline audit fix)

**Authoritative correction; supersedes the earlier 2026-10-14 dual-slider lock:** In `NpcLootLoadout`, **MEDICAL DROPS** (`loot.npcMedicalChance`) is always interactive when the normal panel is editable, even when Extra Corpse Loot is Water or None. Its separate 2.1 source-backed ItemGenerator clone/33-redirect writer does not depend on CorpseSmartLoot. Only **BONUS AMMO DROPS** (`loot.npcWeaponAmmoSupply`) is muted and locked until Extra Corpse Loot contains `NPC_Ammo_Smart`. Preserve saved values and right-click reset, no synthetic medicine/ammo dependency. Source ownership, 2.1 baseline row counts, scope, static regression and in-game limits: `docs/generators/NPC-LOOT-2.1-END-TO-END-AUDIT-2026-11-15.md`. The former instruction to grey out both scalar cards is retired.

---

## 2026-11-15 — CURRENT: MOD ITEMS as native peer controls in World and NPC Loot

The **WORLD LOOT DEPLETION** board has **six equally spaced vertical lanes**: the five unchanged physical-loot sources plus a sixth **MOD ITEMS** lane with the same bar, border, readout-above and caption-below grammar, and a small in-lane checkbox. All six share the single 0–100% REMOVED ruler and fit within the existing 330-DIP chart. The sixth editor is a mod-generator sidecar, not an additional vanilla CFG source or an overlapping strip.

The **NPC LOOT & EQUIPMENT** board has its own **MOD ITEMS** card, drawn as the last card inside the same `NpcLootLoadout` industrial frame, immediately beneath Dropped Weapon Condition. The board is 662 DIP high; the new 88-DIP card uses matching native card background/border, checkbox chrome, horizontal percentage rail and right-aligned value. Neither panel uses the prior absolute-positioned `WorldModLootControl` / `CorpseModLootControl` WPF strip.

Both controls are **unchecked by default**, with muted labels, values, rails and handles. The small checkbox alone stays active. Checking it enables 0–100% editing in 1% increments; unchecking preserves the percentage in the preset but disables all CFG effects. Only enabled, nonzero percentages display yellow. Right-clicking the active mod bar/rail or pressing R with that editor selected resets **only its percentage** to 0%. Ordinary world and NPC group resets retain native-source behavior; Reset Loot and Reset All clear both mod enable flags and percentages. The existing rationale on each section anchor retains the exact affected-mod list. No new native catalog member or redundant explanatory UI text is created.

| Board / optional preset sidecar (fraction 0–1) | Affected audited mods | Native source Chance before reduction |
|---|---|---|
| WORLD LOOT DEPLETION / `worldModItemsRemoval` | ZoneWatch; Point of No Return — Backpacks Pack; Point of No Return — Repair System; Point of No Return — AR Goggles Pack; Point of No Return — Knives Pack | ZoneWatch `1`; Backpacks `0.10`; Repair System `0.05`; AR Goggles `0.05`; Knives `0.05` |
| NPC LOOT & EQUIPMENT / `corpseModItemsRemoval` | Point of No Return — Backpacks Pack; Point of No Return — Repair System; Point of No Return — Knives Pack | Backpacks `0.10`; Repair System `0.04`; Knives `0.05` |

**Writer semantics:** for installed mods recognized by PAK file name (any version, see 2026-12-22 in MOD-AUDIT.md), at any intermediate removal percentage `r` (0–1), write `Chance = sourceChance × (1 − r)` in the single relevant mod-added named generator branch's `ItemGenerator/<branch>/PossibleItems/[0]/Chance`. The original `[*]` append is the only leaf in each newly-added named branch; the patch references its final `[0]` entry. **0%** emits no patch for mod items. **100%** removes the corresponding mod-added named branch using `removenode`. The source mod PAKs, other original branch fields, native loot, nested/shared mod item pools, merchant generator branches and opposite loot domain remain unchanged. Do not interpret this `Chance` as the final observed probability of a given NPC having the item or a guaranteed item in a cache; upstream rolls and ranks still apply.

**Preset compatibility:** `worldModItemsRemoval` and `corpseModItemsRemoval` are new optional numeric fraction sidecars, not fake entries in the frozen 359-native-source catalog or factory presets. Loading a prior binary preset migrates `worldModItemsBlocked=true` / `corpseModItemsBlocked=true` to 100%; `false` or absent fields to 0%. Explicit new fractions take precedence. New presets save both percentage fields and independent `worldModItemsEnabled` / `corpseModItemsEnabled` flags; older percentage-only presets with nonzero removal migrate as enabled to preserve gameplay. Values outside `[0,1]` or non-finite values are rejected. The two renderer-native editors preserve all existing preset and generator semantics.

**Scope and safety:** Only the five audited matching PAK families are supported (Knives Pack added 2026-12-20, audit 008). Project Itemization Reborn is **not** supported because of `{bskipref}` and shared weighted/PackOfItems branches: an enabled, non-zero MOD ITEMS setting with PIR installed rejects the build before emitting its patch. Mods are recognized by PAK file name; the version is **not** checked (since 2026-12-22). Incomplete PAK sets must not be silently patched; a nonzero slider requires at least one matching mod in the chosen domain. OXA Standard, Sleeping Bag (001) and PNR Sleeping Bags (009) have no evidenced eligible world/corpse route; they are trader-only. The proper ZoneWatch `ZST_SignalmanHold207` source root is `DugaRadar_Officer'sQuarters_StashGenerator1_D729B70449C0E7FDE1D0C8A18659D10C`, not the Ahroprom stash (the latter holds `ZST_LabSentinel207` only). Source extracted from the exact original PAK, not inferred from item names.

**Acceptance still open:** actual 2.1 CFG load order and merge of the mod's own `{bpatch}` named branch with TCD's nested `{bpatch}` Chance assignment, `[*]` materialization as `[0]`, real spawn/drop frequency and third-party mod interactions require in-game validation. Static test: `python3 tools/audit_mod_loot_sidecars_21.py`. No files of the installed third-party mods are modified.

---

## 2026-11-14 — Economy right-click individual reset

Every editable Economy control must reset to its own currently active preset reference with a right-click, not reset the whole board. The existing `AggregateVisualControl` hit-target reset remains authoritative for Coupon Flow, Trading, Service Prices, Stock Amount, reputation-based Repair Prices, and other Economy numeric boards; standard parameter sliders retain their built-in right-click handler. The compact Trader Stock role/category editor additionally handles right-click anywhere on each category row or checkbox and calls that source parameter's `ResetToReference()`. Its modified-cell outline refreshes immediately. Generic NPC **GEAR** right-click turns that optional stock feature OFF; its conditional **CHANCE** rail right-click restores **2%** independently without changing GEAR. A hidden CHANCE keeps its stored value. No new UI labels, expanded controls, altered CFG mappings or mass reset behavior. Static audit: `tools/audit_generic_npc_rare_trader_21.py`.

## 2026-11-14 — CURRENT Generic NPC GEAR checkbox + conditional CHANCE slider

In **Economy → Trader Stock → Generic NPC**, render an additional **GEAR** checkbox after the existing vanilla stock category checkboxes, using the SAME compact 34-DIP row, right-aligned native checkbox and changed-only accent outline. When GEAR is **checked**, display one **CHANCE** slider row directly **beneath GEAR**, without separate board, instructions, a long label, redundant baseline/Vanilla numbers or forced full-width sizing. Hide (collapse, not disable-in-place) this slider row when GEAR is OFF. Use the established Stamina Usage-style **label left, slider center, single value right** reading `N%` (white until changed from the stored 2% default, then yellow). Slider is `1..100%`, 1 percentage-point ticks. The 30% trader-table / 70% knob-bank layout remains unchanged.

Unlike the existing five Generic NPC SELL category switches, GEAR is a **non-vanilla additive stock feature**. GEAR is OFF by default, CHANCE retains 2% even while hidden, and both are serialized as `genericNpcRareGearEnabled` / `genericNpcRareGearChance` in optional preset sidecars. They are real interactive controls bound two-way to `MainViewModel` and the CFG writer, with reset, save/load and old-presets defaulting safely to OFF/2%. They do **not** invent original-game source parameter IDs or alter the 359-source catalog, 31 SELL cells, the original vanilla checkbox behavior or factory preset values. On an enabled build, only the nine source-exact 2.1 Generic NPC TradePrototype stock clones receive the added rare branch at the selected native `Chance`; at **100%** the branch is configured to always roll for gameplay testing. When disabled, **no bonus stock output** is generated. A rare offer is one weighted item, with an optional independent 8%-chance second item; weapon condition is mostly 2–17% and rarely 42–68%. Corpse loot and NPC loadouts are unaffected. The earlier environment-only `TCD_GENERIC_NPC_RARE_STOCK` test switch is retired.

Contract and test plan: `docs/generators/GENERIC-NPC-RARE-TRADER-STOCK-21.md`, `tools/audit_generic_npc_rare_trader_21.py`, EconomyPatchContract and PresetSaveContract. Native runtime verification remains pending.

## 2026-11-14 — Generic NPC rare trader stock, **explicit test opt-in**

The 2.1 nine **Generic NPC trader** profiles can offer a small **trade-only** rare bonus through private `TCD_TS_...` stock generator clones. Do **not** edit NPC equipment, CorpseStashSID, Difficulty CorpseSmartLoot, quest/named traders, original shared generators, or the 31 existing Trader Stock checkbox controls. This is an experimental source-native **new stock** path, distinct from the SELL writer's existing category-removal path; the two merge on the same per-trader root clone.

Because stock generation/refresh and new-array BPatch runtime behavior still need in-game proof, this is **OFF by default**, with NO new UI control, parameter/preset, or catalog change yet. To test, launch the app with `TCD_GENERIC_NPC_RARE_STOCK=test` in its environment before pressing **Build Difficulty**. The first optional trader-stock branch is then forced to `Chance=1` for every one of the nine Generic NPC trade profiles; this does **not** make every candidate SID appear independently. One **weighted** item is selected, with an independent **8% second-slot** attempt using a disjoint pool, for **one, rarely two distinct bonus items** (pending game-runtime confirmation). The normal-but-still-opt-in mode `TCD_GENERIC_NPC_RARE_STOCK=1` has a first branch `Chance=0.02` (2%) and the same conditional 8% second slot (nominal 0.16% double-offer). An unset variable or `0` emits no rare-stock patch. Invalid settings fail closed. This experiment does not persist into normal app presets.

The primary selector weights total 100: broken primary weapons 58, broken pistols 16, rarer better-condition weapons 8, true anomaly artifacts 14 and attachments 4. Broken weapon condition is **2–17%**; rarer better guns are **42–68%**. The second bonus selector uses only *different* item SIDs: Battery artifact (50), Bear detector (25), and AKU weapon (25; 42–68%). The single-item pools use native `Weight`, `MinCount=1`, `MaxCount=1` and type-correct `EItemGenerationCategory`, rather than independent high-`Chance` entries for every SID. Exact source SIDs and scopes are recorded in `docs/generators/GENERIC-NPC-RARE-TRADER-STOCK-21.md`; static and real-writer contract tests check the nine private trade redirects and merged SELL category removal.

**Runtime acceptance still pending:** new BPatch category append under inherited roots, in-game individual-stock roll behavior, actual one/two item count, rank/refresh timing, weapon condition, final offer price, and whether different NPC actors sharing a TradePrototype resolve distinct stock. No corpse-drop relationship is assumed or requested.

## 2026-11-14 — CURRENT Hunger: stage strip merged into Survival Profile

**Survival → Hunger** now has a **single HUNGER SURVIVAL PROFILE frame** beneath the two original independent Hunger Rate / Well-Fed Stamina Recovery rulers. The former standalone **HUNGER POINTS / STAGE PREVIEW** is incorporated directly into this frame as a compact, passive LOW / MEDIUM / SEVERE strip, sharing the same 0–100 X-axis endpoints as the lower interactive stamina recovery-loss step graph. A thin separator divides the strip from the chart; no duplicate heading, border or 55-DIP inter-card gap remains.

Keep the unchanged 344-DIP Hunger plot geometry, modified-only gold threshold values, source baseline ticks, draggable LOW / MEDIUM / SEVERE graph markers, their full native hit zones, recovery-loss Y axis, three aligned threshold/onset/recovery summary cells, and the existing FOOD HUNGER RELIEF cards below the combined profile. The shared framed board begins at `SurvivalPrimaryPreviewTop = 168 DIP` and is `HungerSurvivalInset (105 DIP) + HungerProfileHeight (344 DIP) = 449 DIP` tall. The FOOD HUNGER RELIEF section remains directly below the combined board using the original heading/card offsets, with no overlaps at either 2-column or narrow 1-column editor widths. `CompactHungerHeight` uses these same constants. This is layout only — there are no catalog source, preset or CFG writer changes. Supersedes historical two-frame Hunger drawings lower in this document.

## 2026-11-14 — CURRENT Fatigue: stage strip merged into Combat Profile

**Survival → Fatigue** has **one FATIGUE COMBAT PROFILE frame**, not a separate FATIGUE POINTS / STAGE PREVIEW card above another combat card. The read-only LOW / MEDIUM / SEVERE stage strip now lives directly below the single title inside the same border as the native AIM TIME (gold) and RELOAD TIME (white) step graph. The existing independent **SLEEP AVAILABLE N PTS** passive marker and its dashed tick remain in the strip. A thin internal separator, not a second frame, marks the transition into the graph. Both the strip and graph use the same source-bound 0–100 fatigue-point X endpoints (`Left + 81 DIP`, `Width − 111 DIP`), so their markers align vertically. Do not duplicate chart headings or add instructions to the card.

The primary two source rulers (Fatigue Rate and Energy Drink Fatigue Relief) are unchanged above the board. Shared frame begins at `SurvivalPrimaryPreviewTop = 168 DIP`, its stage-strip/graph offset is `FatigueCombatInset = 105 DIP`, and the original native graph geometry/footer occupy `FatigueCombatGraphHeight = 365 DIP`. Total combined board height is **470 DIP**; measured control height is **650 DIP** including primary controls and bottom padding. Existing 270°/ruler typography rules, threshold/source states, sleep landmark, aim/reload ring hit targets, right-click reset, keyboard wheel behavior, gold modified values, reference markers, onset-time calculations and footer wrapping are preserved. This supersedes historical references below to two separate stage and combat frames; no model/CFG/preset changes.

## 2026-11-14 — CURRENT Trader Stock rationale: named 2.1 trader inventories

The right-hand WHAT IT DOES rationale must append the same source-backed **NAMED TRADER STOCK (2.1 SOURCE)** reference whenever **any** of the 31 Trader Sells category parameters is selected, not just the visible General / Weapons anchor. The reference lists verified specific NPC/TradePrototype identities: Barkeep, Ganja and Ragman in the base game, plus Garpun, Suslov, Gurza, Skoba, Veza, Mednyi, Gorcak, Kolba, Bereza and Bolshak in DLC1. Every displayed category is the exact set of reachable stock categories in the embedded 2.1 runtime CSV for that TradePrototype; story stages are listed separately when their stock changes. It must not imply guaranteed availability or direct control of an individual named NPC. The source-only Binoculars category is labeled as not directly editable, and Bolshak is clearly marked as an informational Technician exception (the Technician tab remains hidden).

Keep this data out of the checkbox editor itself: no more rows, dropdowns, search bars, redundant labels or enlarged cards. This is a text-only rationale extension built from `TraderStockRationale.NamedCategories`, leaving native category controls, original rank/chance/refresh, preset values and CFG writers unchanged. The named-profile source inventory and verification are documented in `docs/generators/TRADER-NAMED-PROFILES-2026-11-13.md`, with an exact manifest/category regression in `tools/audit_trader_named_rationale.py`.

## 2026-11-14 — CURRENT Trader Economy: 30% checkbox table / 70% horizontal knob boards

**Economy → EXPENSES** divides its usable side-by-side content width into **30% Trader Stock** on the left and **70% Stock Amount / Service Prices** on the right, excluding only the fixed **10-DIP gutter**. The category checkbox rows and four visible merchant tabs occupy the narrow left column. The right column fills its entire assigned width with **STOCK AMOUNT** on top and **SERVICE PRICES** below; both continue to display their existing knobs horizontally, using their fixed native dial dimensions, not stretched dials or oversized typography. Preserve the selected/modified-only highlighting, input precision and individual parameter help.

The ratio is computed from the current available Economy width in both WPF Measure and Arrange; neither column has a maximum width in the side-by-side layout. If 30% would provide less than **300 DIP** for the trader role tabs/checkboxes or 70% less than **470 DIP** for the service knobs, switch to the compact narrow-screen fallback: Trader Stock first, followed by Stock Amount and Service Prices stacked underneath and bounded to **820 / 606 DIP** respectively. This prevents clipped role tabs or controls at minimum window sizes. This change affects **layout only** — native source parameters, 31 SELL switches, hidden BUY settings, presets, and CFG writers remain unchanged.

## 2026-11-14 — CURRENT Trader Economy: horizontal knob banks stacked to the right

**Economy → EXPENSES** has one responsive two-column trader layout. Left: the existing category-only **TRADER STOCK** table with General, Medic, Bartender and Generic NPC tabs. Right: two compact boards stacked vertically — **STOCK AMOUNT** above **SERVICE PRICES**. Inside Stock Amount the native AMMO SUPPLY and MEDIC SUPPLIES knobs run **left-to-right**; inside Service Prices the GUIDE TRAVEL FEES, UPGRADES and BASE REPAIR knobs run **left-to-right**. No duplicate Trader Stock title, redundant Vanilla/Base text or stretched full-width knob card.

At **740 DIP** or more of available Economy width, the table and right-hand bank column sit side by side, with a maximum **820-DIP** table, **500-DIP** knob-column width and **10-DIP** gap. The measured combined height is the greater of the table and the two stacked banks (each normally **242 DIP** high); the banks are never placed in separate side-by-side columns. Below 740 DIP the table goes first and both banks follow underneath in the same vertical order, centered and width-bounded. Service Prices uses a three-knob horizontal row from **470 DIP** and a 2+1 compact wrap below that; Stock Amount keeps two knobs in one row from **320 DIP** and wraps below that only to avoid clipped dials. The narrow layout is measured to its actual painted height, without overlap.

This is a layout-only change. Preserve the original 270° source knob geometry, native value/range/step, yellow **changed-only** readouts, hover behavior, individual parameter selection/help, Base Repair percentage and CFG writers. Existing four visible trader roles, 31 SELL toggles, 40 hidden legacy BUY flags, presets, DLC1 sources and RepairCurve stay untouched. TraderEconomyPanel owns placement; AggregateVisualControl uses its normal horizontal layout with no portrait-only flag. This replaces the prior three-column portrait layout contract below.

## 2026-11-14 — CURRENT Trader Stock: technician role hidden from the stock editor

**Economy → Trader Stock has four player-facing role tabs:** General, Medic, Bartender, Generic NPC. Do **not** display a Technician tab or technician category checkboxes. In the 2.1 CFG, technician trade profiles and source stock paths exist, but these do not establish that ordinary repair/upgrade technicians expose a shop to the player. The rare selling technician is not justification for applying broad role-wide stock changes through the UI.

This is **UI filtering only**, not parameter deletion: all 31 original SELL IDs (including six technician SELL IDs), all 40 legacy BUY IDs, their preset values, DLC1 data, legacy compatibility sidecars and CFG writer routing remain intact. Existing customized technician settings are not silently discarded. Maintain the exact separation between `TraderSellsPolicy.Roles` (all five source roles for persistence/writer) and `TraderSellsPolicy.EditorRoles` (four visible tabs). No extra card, blank Technician placeholder, or default check highlight.

## 2026-11-14 — CURRENT Trader Stock: remove orphan Trader Buys ON row

The legacy `economy.traderBuys.general.weapon` anchor must **not** render an individual parameter card (including the redundant `Trader Buys — ON` header and mouse-wheel `−/+` hints). All 40 BUY settings remain loaded, saved and routed to their CFG writer, but every BUY source is hidden as an independent card. The single compact category-only Trader Stock board remains hosted by `economy.traderSells.general.weapons`, with the five role tabs and original SELL checkboxes unchanged. No second BUY editor or empty placeholder spacing. `IsVisualControlAnchor` and XAML toggle layout reserve the trader-board anchor only for SELL. Catalog IDs, visible/hidden catalog metadata, preset values and generated patch behavior do not change.

## 2026-11-13 — CURRENT trader editor: CATEGORY ON/OFF (supersedes individual item-SID UI)

Economy → Traders is a single compact, maximum-820-DIP card. Select one of five native trader roles (General, Medic, Technician, Bartender, Generic NPC) and toggle only stock categories actually available for that role. Exactly 31 original source-backed seller category flags are retained: Weapons, Armor, Attachments, Ammo, Medical, Food, Drinks, Artifacts, Detectors, Grenades. ON keeps original source stock and probabilities; OFF removes that category from that role's private trader generator copies. This is a category-only UI: no item SID list, no item search, no BUY grid. Each cell is independently highlighted only when its own value differs from the reference. Catalog still has 359 IDs / 184 visible / 175 hidden; economy.traderSells.general.weapons remains the sole visible trader anchor. Previously saved per-item exclusions are still honored by the writer and shown as a legacy warning rather than silently discarded. Previously saved BUY restrictions likewise remain active and are disclosed. Category toggles affect roles, not individually named NPCs; named and location-specific TradePrototype inventory is documented in docs/generators/TRADER-NAMED-PROFILES-2026-11-13.md. Barkeep has no confirmed NPC-to-TradePrototype mapping yet. Compilation/Wine/gameplay remain local acceptance steps.

## 2026-11-13 — CURRENT TRADER STOCK item-offer editor (supersedes all BUY/SELL matrices)

Economy → Trader Stock is ONE compact 820-DIP stock editor, not a 5×9 BUY/SELL matrix. Choose one of five source merchant roles (General, Medic, Technician, Bartender, Generic NPC); filter by original stock category, search by source item SID or readable spaced SID, and independently retain/remove each original item offer. The scroll list is bounded to 365 DIP and 31-DIP item rows. Items are grouped by category when ALL is selected. The verified embedded 2.0.5 merchant manifest yields 164 distinct item SIDs and 260 role/item pairs (including NightVision and Binoculars); DLC1-only and original 0%-chance candidates are annotated. 0%-chance entries do not count as available offers. Source SHA256 is verified. Spaced SIDs are not claims about localized game names.

The TraderItemOverrides property is a validated deterministic sorted semicolon-separated set of roleId|itemSid pairs. It is saved as the optional traderItemOverrides field in preset JSON, so existing 359-parameter catalogs, writer baseline, 12 factory presets, and old preset files remain compatible and load with an empty item selection. Editing an item generates private per-trade generator clones and removes only that exact source SID path, preserving original stock chances, rank gates, quantities, refresh rules and other traders' inventories. Item selections do not create new stock, and an original 0%-chance entry is not magically made available by checking it. The original 31 seller-category toggles remain in presets and CFG writer; if a legacy category was disabled, enabling one of its items converts the category to individual exclusions for its remaining items. The 40 old BUY limitations are no longer shown; their saved changes still apply and a warning with RESET BUY RULES allows explicit clearing rather than silent data loss.

The visible catalog anchor moves from economy.traderBuys.general.weapon to economy.traderSells.general.weapons, keeping 359 total / 184 visible / 175 hidden. The existing TraderBuysMatrix class and XAML instance name are retained as internal compatibility names but now render the stock list. The active XAML trigger is IsTraderSellsAnchor; no second trader table exists. This is a source-backed selective removal editor, not a general-purpose generator authoring system. WPF compilation, Wine rendering and in-game stock refresh remain to be verified locally.

## 2026-11-13 — CURRENT category-paired Traders board (supersedes separate 12-row / 10-action-column presentation)

**Economy → Traders** is exactly **one 5-role × 9-category table**, bounded at **820 DIP**, with a **115-DIP category column** and five equal trader columns. Each role/category intersection is **one tile**, with a **BUY half and SELL half inside the same tile** (42-DIP BUY zone, remaining width SELL zone); no independent ten-column chessboard. Role headings have one aligned BUY/SELL subtitle row. The 9 rows are Weapons, Armor, Attachments, Ammo, Grenades, Consumables, Artifacts, Detectors, Mutant Parts. Normal rows are **32 DIP high**; Consumables is **47 DIP** to fit the seller subcategory initials above native 20-DIP checkboxes. Header rows are 28 + 19 DIP. Gentle alternate row shading and subtle separators before Consumables and Artifacts improve scanning without additional cards, giant padding, redundant legends, or competing highlights. Each tile has just one restrained outline; only the individually changed **checkbox's own 26×26-DIP halo** turns accent yellow via IsOwnValueModified. Neutral and unavailable controls never light up the top-left control.

**Precise category alignment:** BUY Consumables remains **one native EItemType toggle** applying jointly to Medical, Food and Drinks. Within that *same* category row, each merchant's SELL side contains up to three **distinct original source-backed** toggles, marked **M**, **F**, and **D**. Missing seller stock yields a subdued dash in that subslot; each initial, corresponding checkbox and the Consumables row label has a full tooltip. Detectors has SELL only; Mutant Parts has BUY only. All other categories have independent left BUY and right SELL checkboxes in one cell, or an unavailable passive dash for source-unsupported SELL. BUY and SELL are *not* forced into the same setting and must never share values, modified borders, presets or CFG patches.

The former unused separate TraderSellsMatrix visual and XAML trigger are retired (the SELL source IDs remain live hidden backing controls). The original 40 BUY and 31 SELL parameters, five trader roles, all 359 source IDs (184 visible/175 hidden), original role-specific exceptions, 12 presets, exact merchant stock manifest, DLC1 handling, production writers and trade semantics do not change. The right-hand parameter help follows the *clicked* checkbox. Geometry and source-binding changes are guarded by both trader static audits and the active UI-to-CFG audit. WPF compilation, Wine usability, and in-game vendor stock behavior require local acceptance.

## 2026-11-13 — CURRENT compact Traders layout (supersedes earlier dimensions)

The unified Traders board remains one five-role matrix with 12 category rows and two source-backed BUY/SELL columns per role; all 71 editable toggles, original preset IDs, per-cell modification borders and separate buying/stock CFG writers are unchanged. The panel is now **820 DIP max width**, with a **112-DIP category label column**, **27-DIP role header**, **19-DIP BUY/SELL header**, **28-DIP category rows**, and **1-DIP cell gaps**. Panel internal padding is 5 DIP. Keep the established full-size checkbox template (20 DIP) and center each control inside the shorter row. Remove the two redundant footer explanation lines; the BUY/SELL headings explain direction, unavailable cells show dashes and the precise consumables mapping remains in the BUY Consumables tooltip. No duplicate trader cards, stretched control rows, hidden invented category, changed write semantics or right-side help regression. Verify readability and click targets under the 16:9 compact screen layout.

## 2026-11-13 — CURRENT unified Traders matrix (supersedes separate tables)

**Economy → Traders** shows one bounded 5-role × 12-category matrix with paired independent BUY and SELL checkboxes. Categories run vertically; each merchant type has BUY and SELL subcolumns. Exactly 40 native BUY flags and 31 source-backed SELL flags remain, with their existing IDs, presets and production CFG writers unchanged. BUY is player-to-trader acceptance; SELL is generated stock sold to the player. Every unavailable/unsupported direction displays a passive dash. The eight BUY categories are Weapons, Armor, Attachments, Ammo, Grenades, Artifacts, Consumables and Mutant Parts; SELL has the ten source-backed categories Weapons, Armor, Attachments, Ammo, Grenades, Artifacts, Medical, Food, Drinks and Detectors. **Consumables** on BUY is one native combined EItemType, not three separate rules: SELL Medical/Food/Drinks remain independent. A check on SELL preserves original offers; an uncheck suppresses only that stock category. BUY untouched preserves merchant-specific vanilla exceptions. The single displayed anchor is `economy.traderBuys.general.weapon` under group Traders; `economy.traderSells.general.weapons` remains an instantiated, saved and editable backing parameter but is no longer a second visible card. Source totals: 359 / 184 visible / 175 hidden. Cell borders depend only on `IsOwnValueModified`. WPF/Wine visual and in-game behavior still require local acceptance.

## 2026-10-20 — CURRENT portable Presets storage

## 2026-11-13 — CURRENT Trader Sells (separate from Trader Buys)

**Economy → Trader Sells** is a compact **5×10** role/category table. The ten headers are Weapons, Armor, Attachments, Ammo, Medical, Food, Drinks, Artifacts, Detectors and Grenades. Each category has deliberate two-line heading splits where necessary, within a 49-DIP header; the board is bounded to 920 DIP, the role column is 123 DIP and each active row is 40 DIP. Exactly **31 source-backed ON/OFF checkboxes** exist. The remaining 19 cells show a passive dash and cannot be edited because the source role has no vanilla offers. No stretched empty card, duplicated label, misleading default flag, global checkbox overlay or unbounded text.

Every checkbox is ON by default and means **keep original generated offers**; OFF means **remove the category for this trader role**. Original rarity/Chance, PlayerRank, counts, quantities, refresh, NPC and quest loot, merchant buying rules and price modifiers remain independent. The writer makes private **per-merchant inherited generator copies** and private copies of nested, cross-context pools as needed. It never edits shared originals. Base/DLC1 stock source identities and exact `TradeGenerators/[0]` trade redirects are audited separately from BuyLimitations. Technical details and runtime-validation caveats: `docs/generators/TRADER-SELLS-IMPLEMENTATION-2026-11-13.md`.

**UI highlighting:** Matrix cell borders bind their own `IsOwnValueModified` boolean, not aggregate `IsModified`; checking/unchecking any cell must never highlight General → Weapons unless that specific cell changed. Every modified cell uses the established yellow accent. The right-hand help panel follows the clicked source parameter. Existing Trader Buys uses the same corrected cell-local rule.

**Current source inventory:** **359 total parameters, 185 visible anchors, 174 hidden parameters; 12 official factory presets with 359 neutral/curated values**. Existing historical RC wording ledger applies to the original 183 anchors. Both trader matrices have new source-reviewed wording and do not alter the freeze of earlier controls.


## 2026-11-13 — Trader Buys screenshot fixes (CURRENT)

**Header fit:** every trader matrix category heading uses a deliberate short line break for long words (Attachments, Grenades, Artifacts, Consumables, Mutant Parts), in a fixed-height two-line 46-DIP heading row. Typography 10.5 DIP; ellipsis clip fallback and full hover tooltip ensure no bleed into neighboring columns at 920-DIP and narrow layouts. The subtitle is shorter at 11 DIP; the footer is shorter at 10.5 DIP. Category labels remain unambiguous, no duplicate text or room-filling padding.

**Checkbox highlight isolation:** the source aggregate anchor reports any-child changes for the overall matrix. Its own top-left cell, however, binds to `IsOwnValueModified`, a separate per-parameter, reference-relative property, rather than aggregate `IsModified`. Changes in any other cell therefore **do not outline General → Weapons**. Modified borders on the actually changed cells still use the canonical yellow accent. The live parameter model raises `PropertyChanged` for both values after edits/resets. No changes to the CFG writer or category semantics.


## 2026-11-13 — CURRENT Trader Buys matrix (40 source controls, 1 visible card)

**UI contract:** Economy → Trader Buys is a single compact 5-row × 8-column checkbox matrix. Rows **General, Medic, Technician, Bartender, Generic NPC**; columns **Weapons, Armor, Attachments, Ammo, Grenades, Artifacts, Consumables, Mutant Parts**. It uses the global 20-DIP Checkbox template and subdued hover border, 132-DIP first column, eight equal stretch columns, 46-DIP header, 42-DIP per trader row, no redundant Vanilla/Base strings or exaggerated empty padding. At 1600×900, retain a centered responsive width bounded by 920 DIP, with the existing right-hand detail panel. The matrix is owned by visible anchor `economy.traderBuys.general.weapon`; the remaining 39 `economy.traderBuys.*` real toggle source IDs are hidden as standalone rows but instantiated, saved, reset and written independently. Clicking a cell selects its specific right-side rationale. Modified cells use the existing yellow-accent modified state; unchecked is not synonymous with unchanged.

**Gameplay contract:** the 40 control IDs patch only native `TradeGenerators/[0]/BuyLimitations` seller acceptance (not shop-stock generation, Buy/Sell prices, discounts, wallet, refresh or minimum buy condition). `Consumables` intentionally combines Food + Drinks + Medical: native `EItemType::Consumable` has no proven finer acceptance distinction. Default each role's cell to its typical vanilla acceptance; a **cell never changed by the user emits no CFG write**. This preserves exact individual merchant exceptions including Eger and Bolshak, even when their native behavior differs from the role-wide displayed default. When any role cell is changed, it explicitly applies that category to **all 86 mapped production seller profiles of that role**, preserving each trader's other original blocked types. Producer uses exact 86-row source manifest, 53 original lists and no blanket inventory changes. When the resulting list is empty, delete the child using `removenode`; otherwise replace only the list child under `{bpatch}` ancestors. Other modifications in `TradeGenerators/[0]` (including Minimum Sellable Condition) share the same document and survive. Original authored 0% condition baselines are retained for two traders. DLC1 profiles are only emitted when DLC1 is installed.

**Current data/UI accounting:** 328 source parameters (288 existing +40 buyer-category bits), 184 catalog-visible anchors (183 previous +1), 144 catalog-hidden (105 existing +39 backing), and 12 factory presets with 328 source entries each; all new entries start neutral. Original 183-entry RC wording ledger remains frozen/historical; the one new matrix anchor has a separate source-reviewed copy check. The new controls are runtime-test-required; .NET compilation, Wine visual acceptance, Unreal BPatch application, mod conflicts, in-game buy eligibility and DLC1 save behavior remain local acceptance gates.


**All factory and custom presets live in the single portable `Presets` directory beside the EXE.** Save Preset and Load Preset both default to `<app>\Presets`; the preset picker reads that same directory. No custom preset is redirected to LocalAppData.

Windows preset saving serializes the complete JSON first and then writes the target file directly. Do not use the previous temp-file `File.Move(..., overwrite: true)` replacement path. Before Save Preset opens, the app must also prove **new-file creation** in `Presets` rather than assuming that successful overwrite of an existing JSON implies directory create permission. If the create probe is denied, grant the current Windows SID **Modify** on `Presets` only via Windows' built-in `%SystemRoot%\System32\icacls.exe /grant:r` with object/container inheritance; try unelevated first and request UAC only when Windows refuses the ACL update. No separate icacls dependency may be shipped or required. Re-probe after the ACL change and fail clearly if create permission is still absent; any ACL/UAC/process failure must be surfaced as a normal dialog, never an application crash. Preset JSON format, factory contents, migrations, control values and gameplay behavior are unchanged.

## 2026-10-20 — CURRENT direct ~mods build destination

Build Difficulty persists generated mod archives **only** in the user-selected game `~mods`. The app directory has no active `Output/` build state. Packing uses OS-temporary staging; validated archives are transactionally installed into `~mods` before temporary cleanup. This supersedes every older catalog statement that describes `Output/` as a working or final build artifact. No gameplay control geometry or CFG semantics change.

## 2026-10-20 — CURRENT Stash Loot Mix precision lock (supersedes 0.10× step references)

**STASH LOOT MIX → LOOT PRIORITY · ALL TIERS:** The only three visible Basic Weight knobs — **MEDICAL**, **FOOD**, and **DRINKS** (`loot.stashMixMedical`, `loot.stashMixFood`, `loot.stashMixDrinks`) — must use the catalog's exact **0.05×** absolute step, within the unchanged **0–1×** range. This provides 21 reachable positions (0, 0.05, 0.10, …, 0.95, 1.00×). Drag, wheel and keyboard edits all use the same catalog snap grid; center numeric values show up to two decimals (e.g. 0.05×, 0.15×), with modified digits only colored yellow. Existing category colors, knob geometry, Stamina Usage conventions, one native Basic source preview and bounded responsive layout remain unchanged.

**Scope:** This precision change affects these **three visible** knobs only; the hidden legacy Ammo/Grenades/Coupons Weight sources retain their catalog steps and saved-preset semantics. No other Stashes knob (including Extra Stash Gear), item eligibility, native Chance, CFG writer field formatting, preset JSON format or probability math is changed. The live renderer and static audit must agree with the current catalog, not with superseded 0.10× statements further below.

## 2026-10-20 — CURRENT Stashes Medical hover correction

**Medkits / Army Medkits MIN/MAX:** Retain the single 0–5 source-backed rail and 38-DIP shared hit zone. The common numeric hover projector is suppressed for these four source IDs: it cannot resolve the MAX -1/0 storage sentinels or the vertically separated centers of overlapping handles. Instead render the canonical hover halo directly at the hovered handle's actual displayed 0–5 X and +/-7 DIP Y position. The nearest-handle hit test and captured drag continue to select exactly one MIN or MAX and hold that hover until release. Do not illuminate the other endpoint, fixed readouts or reference markers.

**ANTI-RAD · PRIORITY OFF/ON:** No circular numeric halo or yellow centerline crossing the two buttons. Highlight only the hovered cell itself using a subtle violet fill and white outline, while retaining the selected violet state and existing compact geometry. Pointer uses a hand over either enabled button. No change to source values, discrete OFF/ON semantics, preset round-trip, CFG writer, or independent Anti-Rad Chance. Shared Stamina Usage visual grammar remains authoritative.

**Verification scope:** current WPF source + static Stashes regression assertions updated in the same commit. Local compiled/Wine/visual interaction tests remain necessary.

## 2026-10-20 — CURRENT Stashes preview and tier labels (supersedes earlier rank-toggle UI)

**BASIC · LOOT PREVIEW:** retain exactly the existing read-only hard-difficulty Basic source pool (medical/food/drinks) and its true within-pool Weight shares. Remove the **VETERAN** text above the stacked bar; keep the color bar and item/share legend, nudged upward into the available space. No rank or difficulty picker and no invented loot odds.

**Tier panels:** caption **STANDARD STASH** for the Medium internal tier and **RARE STASH** for the Expensive internal tier. This is display text only: original category Chance sources, eligibility, percentages, interaction rails, tier IDs, group checks, CFG writer and presets remain unchanged.

**MEDICAL COMPOSITION → EFFECTIVE PICK:** show one compact, read-only Medkits/Army Medkits share bar calculated **only from the original Veteran / RankIndex 2 SmartLoot Weight pair** (5:1 at untouched source settings), without printing any rank name. Remove the Veteran/Master selector entirely, including its hover, click, state and hit targets; do **not** average ranks, alter the two source multipliers or simulate a whole-stash probability. The formerly selectable Master (4:1) view is no longer exposed. Keep the EFFECTIVE PICK heading, actual colored percentages, and adjacent Anti-Rad PRIORITY switch exactly where they are. The existing 60-DIP preview height, bounded 64% share width, responsive card geometry and source-value formatting remain compact and unchanged.

**Parity gate:** the two current UI catalog locks, active WPF renderer, player-facing help, static Stashes audits and test expectations must all describe this same single-view display. Earlier documented visible rank tabs and bare STANDARD/RARE captions are historical and superseded.

## 2026-10-20 — CURRENT Combat control retirement (supersedes earlier Attack Frequency / Accuracy UI locks)

**Retired, not replaced:** `combat.npcAttackCooldown` (Enemy Attack Rate / Attack Frequency) and `combat.npcHipAccuracy` (Enemy Shot Accuracy / Fire Accuracy) are no longer part of the playable control catalog, the Human Combat aggregate, any of the twelve shipped presets, or the production CFG writer baseline. These two scalar fields do not represent the full enemy attack-timing and aiming behavior systems; no invented one-knob proxy replaces them. Previously saved presets containing these retired IDs load with those keys ignored and omit them on resave. No generated CFG edit targets `NPCCombatDifficulty.NPC_AttackCooldown` or `NPCCombatDifficulty.HipAccuracyMultiplier` via these retired settings.

**Active Human Enemies editor:** independent X/Y **ENEMY HP** and **ENEMY GUN DAMAGE** plot with exterior axis handles and an interactive joint, plus **one** compact **EXPLOSION DAMAGE** knob. Use the existing 270° knob grammar, neutral references, number-only gold modified values and the same wide/narrow responsive layout. Remove every inactive three-knob/fader/Attack Rate/Accuracy drawing, dependency, help hint and preset migration. Do not stretch the surviving knob to fill the empty bank. All other combat source targets, the Stamina Usage layout conventions, and hover/reset behavior stay unchanged.

**Current authority:** **285** catalog/writer parameters, **180** player-visible controls (**15** Combat), **105** hidden; **12** shipped factory presets with **285** values each; **1230** direct CFG baseline edit points / **215** direct source IDs. The 2026-10-19 copy ledger is reduced to 180 current rows, without rewriting the historical wording decisions for other controls. Previous dated sections below remain design history wherever they conflict with this retirement.

## CURRENT FINAL RC COPY FREEZE — 180 visible controls

## CURRENT RC rationale readability lock (180 visible)

## 2026-10-19 — RC detail-pane redundancy cleanup

The per-parameter right-hand help pane ends after the single `CONTROLS` guide. Remove the repeated `TabSummary` footer from that pane: the selected tab already establishes context, while `WHAT IT DOES`, conditional value semantics, `WORKS WITH`, and `CONTROLS` provide specific guidance. Keep all gameplay caveats and the 182-entry frozen copy ledger intact. This is a layout-only text removal, not a change to controls, CFG routes or source semantics. WPF visual acceptance remains pending.

## 2026-10-19 — HISTORICAL FINAL RC COPY FREEZE — 182 visible controls

**Authoritative RC wording:** all **182** exposed parameter labels, WHAT IT DOES rationales, HIGHER / LOWER notes and WORKS WITH notes are reviewed in `docs/RC-FINAL-COPY-INDEX-2026-10-19.csv` and enforced against `src/TrueCustomDifficulty/Data/parameters.json` by `tools/audit_rc_final_copy.py`. Exactly **104** of the visible controls received copy cleanup, including **62** shorter or more accurate labels. Previous copy and naming lists lower in this document are historical where superseded by this heading.

**No redundant control text:** a knob or slider presents only its compact functional label, live value (yellow numeric token only when modified), necessary neutral markers and input affordance. Do not insert duplicate label subtitles, repeated numerical readouts, Vanilla/Base banners or implementation details into controls. In the right-side detail pane, gameplay explanation belongs to WHAT IT DOES, genuinely useful value interpretation to WHAT THIS VALUE MEANS, direction to HIGHER / LOWER, related mechanics to WORKS WITH, and gestures exclusively to CONTROLS. Optional meaning blocks must collapse when empty.

**Gameplay copy guardrails:** Priority ≠ absolute chance; scaled chance ≠ guaranteed item; coverage ≠ bonus chance; stack quantity ≠ item chance; Trader Buy/Sell are player-opposite directions; mutant kill roll yields one part; repeated-hit protection is not direct damage-reduction percentage; Starvation Action Cost is not passive drain; Food Hunger Relief is per-item (HungerLadder member), not passive Hunger Rate. Keep all exact native IDs, writer routes, data values, presets and control geometry untouched. This is the RC **wording freeze only**, not a release or gameplay-pass claim. See `docs/RC-FINAL-COPY-AUDIT-2026-10-19.md`.

## 2026-10-19 — RC gamer-label and redundancy pass (182 visible controls)

Reviewed all 182 exposed catalog controls across Combat, Survival, Health, Master, Stamina, Loot, Stashes, Economy, Equipment, Environment and A-Life. This pass makes **10 targeted label/rationale corrections**: removes internal `SmartLoot` from Anti-Rad, fixes inconsistent Standard/Rare stash chance capitalization, uses singular "Grenade Chance" for the roll and shortens Psy gear damage. No source IDs, CFG mappings, controls, units, slider ranges, groups, game logic or preset keys are renamed. In particular, `100%` on scaled stash chance controls means **original odds**, not guaranteed drops. Controls remain compact; keep source caveats in WHAT IT DOES rather than duplicating label text in card chrome.

**RC wording gate:** use short nouns for labels; no backend jargon, avoid restating a label in adjacent prose, and keep genuinely different source semantics (priority vs chance, damage vs durability, passive drain vs action cost) explicit. More extensive text compression should be checked visually against the right-hand WHAT IT DOES and CONTROLS panes before any deletion; never delete a gameplay caveat merely to shorten copy. This is a text-only RC pass; build/Wine/gameplay acceptance remains pending.

## 2026-10-19 — CURRENT: Food Hunger Relief integrated into the Hunger card

Survival → **Hunger** is one `HungerLadder` visual board. Beneath the unchanged Hunger Rate / Well-Fed rulers, stage preview and interactive Hunger Survival Profile, a quiet **FOOD HUNGER RELIEF** subsection now contains four independent native sliders in strict order: **Bread**, **Sausage**, **Canned Food**, **Condensed Milk**. These sources are aggregate members (not additional standalone UI rows). Their own CFG values, presets, saved-state identities and hover/selection remain independent; the Hunger family modified state and card-wide `R` reset now include them.

**Compact layout lock:** exactly 2 columns × 2 rows at host widths ≥700 DIP and four stacked rows below 700 DIP. Center the group; cap its width at 740 DIP and narrow single cards at 360 DIP instead of stretching to the whole Hunger chart. Reuse the Stamina Usage-aligned `DrawHorizontalTrackCard` layout: neutral short food label on the left, live `N pts` on the right, rail and muted reference tick below, neutral 0/max endpoints. Height 70 DIP, row pitch 78 DIP, 10-DIP column gap; cards start 41 DIP after the existing profile frame and retain 12 DIP bottom padding. Only modified **numeric** tokens become larger/yellow, not `pts` or labels. No `VANILLA`/`BASE` captions, extra descriptions, invented preview or duplicated “Hunger Relief” on each card. `GetFamilyIds`, visual membership, MainViewModel aggregate modification wiring and measured board height must stay in sync. Each slider supports drag/click, wheel, keyboard and individual right-click reference reset; `R` resets the combined Hunger board.

**Verified source semantics (unchanged):** `GameData/EffectPrototypes.cfg` normal food effects `BreadSatiety2`, `SausageSatiety2`, `CannedSatiety3`, `MilkSatiety4` have signed native `ValueMin`/`ValueMax` of **-20/-30/-50/-100 HungerPoints**. The UI displays positive hunger points **removed per item**, with original references **20/30/50/100**, valid Bread 0–40, Sausage 0–60, Canned Food 0–100, Condensed Milk 0–100, all in steps of exactly 5. The existing `negateSet` writer writes both *negative* bounds, never positive (which would increase hunger). Milk's reference 100 already clears the documented 0–100 hunger meter. Changing this relief affects neither passive hunger buildup nor HP healing, Fresh Bread's separate effect, alcohol, Weird Kettle, availability or the unverified difficulty `Effect_Satiety` scalar. Twelve stock preset defaults and their safe factory migration remain unchanged. Native writer/source test plus composite-membership test must pass; runtime Wine and game acceptance remain to be verified. Inventory remains **287 source IDs, 182 exposed definitions / 105 catalog-hidden, 274 operational native sources, 1238 direct leaves**.

## 2026-10-19 — CURRENT RC rationale readability lock (182 visible)

Authoritative player-facing copy for **all 182 visible settings**, including eight formerly missing Standard/Rare stash Chance rationales. The 105 hidden source/preset dimensions keep their technical documentation. `WHAT IT DOES` now gives the effect in-game in one or two concise sentences; it does **not** explain CFG structures, authored patches, generic source Weight or UI gestures. More detailed number interpretation belongs to `WHAT THIS VALUE MEANS`; direction belongs to `HIGHER / LOWER`; related mechanics belong to `WORKS WITH`; gestures belong to `CONTROLS`. Twenty-five specialized contextual control-help families have also been shortened and matched to the current RC labels.

**Semantics protected:** Stash category `Priority` is selection preference within existing loot pools, not a whole-stash drop percentage. Category `Chance` scales existing chances, and 100% need not guarantee an item. Stash `Quantity` affects stack counts. `Bonus Gear Coverage` chooses which eligible stash actors are candidates; `Bonus Chance` controls the chance checks for their offered items. NPC Bonus Ammo is independent from loaded weapon ammo. Trader purchase and sale directions stay distinct. `Starvation Action Cost` never claims passive stamina drain. The tool's sleep heal default is 100 HP although the original game's source was 300 HP.

`tools/audit_rc_rationale_readability.py` is the release gate for every visible rationale and high-risk caveats. The global detail-panel structure remains covered by `tools/audit_rationale_ui.py`, with a single CONTROLS heading and no repeated interaction paragraphs in WHAT IT DOES. This is a text-only change: no gameplay source ID, CFG writer, preset value, control geometry, layout or slider behavior changes.

## 2026-10-19 — CURRENT RC player-facing labels (41 approved)

Authoritative labels for this release candidate supersede older terminology in historical sections below. 36 player-facing catalog labels, four WPF headings (STASH LOOT MIX, LOOT POOLS, BASIC · LOOT PREVIEW, HUMAN ENEMY COMBAT), and GEAR WEAR were approved, with catalog groups Item Values, Gear Wear, Damage by Anomaly and Human Squad Size aligned. All 283 parameter identities, CFG routes, values, preset schemas, and slider geometry are unchanged.

- `combat.npcHealth` → **Human Enemy HP**
- `combat.npcAttackCooldown` → **Enemy Attack Rate**
- `combat.playerWeaponDamage` → **Weapon Damage**
- `combat.playerHeadshotMultiplier` → **Headshot Damage**
- `combat.weaponJamming` → **Weapon Jam Rate**
- `combat.psySpawnCycleDelay` → **Phantom Spawn Interval**
- `survival.hungerRate` → **Hunger Rate**
- `survival.sleepinessRate` → **Fatigue Rate**
- `survival.sleepEligibilityThreshold` → **Sleep Threshold**
- `health.maxHP` → **Max Health**
- `health.baseRegen` → **Passive HP Regen**
- `health.regenDelay` → **Regen Delay**
- `stamina.maxSP` → **Max Stamina**
- `stamina.vaultMaxHeight` → **Vault Height**
- `stamina.regeneration` → **Stamina Regen**
- `loot.npcCorpseBonus` → **Extra Corpse Loot**
- `loot.npcWeaponAmmoSupply` → **Bonus Ammo Drops**
- `loot.destructibleAmmoQuantity` → **Ammo per Box**
- `loot.destructibleGrenadeQuantity` → **Grenades per Box**
- `loot.ammoBoxWeight918` → **Ammo Type Mix**
- `loot.stashGearCoveragePercent` → **Bonus Gear Coverage**
- `loot.expensiveStashMoneyChance` → **Rare Stash Coupon Chance**
- `economy.buyCondition` → **Prices Traders Pay**
- `economy.sellCondition` → **Prices You Pay**
- `economy.traderMinBuyCondition` → **Minimum Sellable Condition**
- `economy.itemValueFloor` → **Broken Gear Value**
- `economy.traderAmmoStock` → **Trader Ammo Supply**
- `economy.medicStock` → **Medic Supplies**
- `economy.consumableCost` → **Item Values**
- `economy.fastTravelCost` → **Guide Travel Fees**
- `equipment.weaponWearPerShot` → **Weapon Wear per Shot**
- `environment.electroAnomalyDamage` → **Damage by Anomaly**
- `environment.psyAnomalyIntensity` → **Psy Drain Strength**
- `alife.humanGroupSize.newbie` → **Human Squad Size**
- `advanced.radiationMechanics` → **Radiation Stamina Penalty**
- `survival.starvationStaminaDrain` → **Starvation Action Cost**

Trader buy-from-player = Prices Traders Pay; trader sell-to-player = Prices You Pay. Bonus Ammo Drops is bonus corpse ammo (not weapon-loaded ammo). Ammo Type Mix affects relative weights, not guaranteed drops. Bonus Gear Coverage selects eligible stash actors; Starvation Action Cost changes action stamina expense, not passive drain.

## 2026-10-19 — CURRENT: verified Wine launch for NATIVE-free Stashes cards

The active `DrawStashChanceTier` has **no `NATIVE` text or native-percent renderer**. Repeated screenshots showing the obsolete caption indicate that the displayed executable/window has not yet been proven to come from current `main`; they are not grounds to reintroduce or merely hide the same row a second time. **Use `bash run-latest.sh` from the project root** for the one-step `git pull --ff-only origin main` → clean publish → source/binary integrity check → Wine launch. A running old app blocks the workflow instead of being silently reused.

`publish.sh` writes `BUILD-INFO.txt` with `source_commit`, `exe_sha256`, `stash_tier_source_sha256` and `stash_chance_native_row=absent`. The runner verifies all four against the current checkout and published EXE, then checks the active C# renderer itself. If any check fails, Wine does **not** launch. The run prints the identities being tested; this is terminal-only build diagnosis, **not** a new player-facing control or label. `tools/audit_stashes_current.py` enforces this contract. No changes to loot probability, source IDs, CFG writer, presets, UI layout, or other visual families.

## 2026-10-19 — CURRENT: Standard / Rare NATIVE caption is forbidden in published builds

**The nine tier Chance cards must not contain a player-facing `NATIVE` caption or any native per-item Chance percentage/range.** The current renderer already removes both; the visible card consists solely of the category label, selected 0–100% value, editable rail, reference tick and small endpoints. Hover help explains relative percent-of-source semantics (with the Rare Coupons absolute exception), without exposing CFG diagnostics. No changes to per-entry Chance calculations, parameter IDs, presets or CFG writing.

A stale running Wine instance or an outdated `publish/win-x64/TrueCustomDifficulty.exe` can still display the old row even though `main` does not render it. `publish.sh` now rejects any literal `"NATIVE` in the dedicated tier renderer, and records `stash_chance_native_row=absent` beside `source_commit` and `exe_sha256` in `publish/win-x64/BUILD-INFO.txt`. The Stashes static audit independently checks the active renderer and the build guard. After a successful pull/publish, compare `git rev-parse --short HEAD` with `source_commit` and `sha256sum publish/win-x64/TrueCustomDifficulty.exe` with `exe_sha256`. Close old Wine instances before testing; never use a previous build as evidence of current UI.

## 2026-10-19 — CURRENT: compact Standard / Rare Chance cards without NATIVE captions

**Supersedes earlier 88-DIP Chance card layouts and NATIVE row descriptions.** All nine Standard/Rare category cards display only their category label, live percentage, source/reference rail marker, horizontal slider and small 0%/100% endpoints. The technical `NATIVE XX–YY%` CFG-value readout is **not drawn** in player-facing tier cards. The underlying nine Chance source IDs, source-native mapping, CFG writer, 1%-step editing, presets and other Stashes controls are unchanged.

**Player-facing hover help:** Hovering any of the eight relative Chance cards gives: “100% keeps each item's original Chance. It does not guarantee that the item or category will appear in a stash.” Rare Coupons alone uses an absolute Chance field; its hover text explains that the per-entry Chance is not a stash-wide guaranteed reward. The existing contextual CONTROLS help is synchronized. Hover hints do not invent a drop chance or display individual CFG ranges.

**Compact responsive geometry (DIP):** width remains capped at 778; tier cards are 70 high, pitched every 78 (was 88/96). STANDARD retains 3 wide / 2 narrow columns at y441/595, outer height 122/200. RARE begins y571/803, outer height 200/278 with 3 wide / 2 narrow columns. Measured `StashContentMixHeight` is **785 wide / 1095 narrow** (host 700-DIP threshold, matching paint width 670). All tier hit targets and the original Stamina Usage-style 0–100% slider alignment remain intact. The BASIC controls and editor family are not modified.

## 2026-10-19 — CURRENT: Standard / Rare Chance controls max 100%

All nine visible Standard (Medical, Drinks, Coupons) and Rare (Ammo, Medical, Food, Drinks, Grenades, Coupons) Chance rails have a real 0–100% range in 1-percentage-point increments. Eight relative category Chance factors use existing IDs and numeric 0..1 instead of 0..2 (Standard Coupons previously allowed 0..10). The ninth, Rare Coupons, retains its genuine absolute native 0..1 Chance. The WPF range and endpoint labels already read ParameterViewModel.Minimum/Maximum from the catalog, so handle mapping and right endpoint now agree at 100%, without a fake hardcoded ruler. Keep the compact 88-DIP cards, same selection/hover, wheel, drag, keyboard, right-click reset, and source-backed read-only NATIVE percentages.

CRITICAL: for the eight relative scales, displayed 100% means 1x the original individual native Chance, NOT 100% chance of an item spawning. For example native 40% × input 50% = 20%, and Standard Coupons 10% × input 100% = 10%. NATIVE continues to show true 40–100% or 50–100% source-backed ranges when appropriate. An item may still be subject to its source eligibility, roll, tier and rank. Boosts above vanilla native Chance are no longer editable using these eight visible controls. Two hidden retired tier-wide factors (standardStashChanceScale and rareStashChanceScale) retain their legacy 0..2 range for existing preset/writer compatibility; they are not rendered as duplicate controls. Old user preset category factors above 1.0 are clamped to 1.0 upon loading under the new visible range. No fabricated spawn odds, changed writer formulas, or added CFG routes; preserve quest/protected exclusions.

## 2026-10-19 — CURRENT: Shuffle Weapons / Extra Stash Gear mutual exclusion

The two original boolean controls (`loot.worldWeaponShuffle` in World Item Spawns and `loot.stashGearEnabled` in Stashes) are **independent** (2026-12-21; supersedes the 2026-10-19 mutual exclusion). Toggling either never changes the other; preset save/load and builds no longer drop Shuffle Loose Weapons when both are ON. Extra Stash Gear ON owns its 13 authored stash weapon slots: the weapon shuffle excludes exactly those slots from its allocator (296 → 283 base, 376 → 363 DLC1 locations; the 14th generator slot, protected STC Malachite, stays in the shuffle). The guaranteed minimum copies per model become 6× base / **7×** DLC1 with Extra Gear ON (max-flow proof: 8× DLC1 reaches only 285/288). Guns to Find shows the matching totals. No extra control or message.

## 2026-10-19 — CURRENT: Medkit MIN/MAX shared two-handle range (Dropped Weapon Condition parity)

Medkits and Army Medkits now use ONE shared, continuous, source-backed 0–5 MIN/MAX range rail each, exactly the same two-endpoint interaction pattern as Loot → DROPPED WEAPON CONDITION. Each compact bounded 122-DIP card has fixed center-aligned separate MIN and MAX readouts, one colored interval between the handles, and 0/5 lower axis endpoints. Retire the former two independent half-width rails. The two native source IDs remain independent and their existing MIN<=MAX automatic coupling is unchanged. Mouse hit-test chooses the nearest endpoint; when handles coincide or nearly overlap, they visibly separate vertically by 7 DIP and remain independently selectable in 2D. The 38-DIP hit zone and active pointer capture mirror the NPC condition range. Wheel, keyboard/Home/End, source-specific right-click and family R reset remain supported; changed numbers alone highlight yellow.

MIN 0 preserves original source floor and 1–5 raises it; MAX 0 disables that item (stored legacy -1), MAX 1–4 caps the native maximum, MAX 5 preserves the original maximum (stored legacy 0). Legacy stored 6 survives until directly edited, without false VANILLA/AUTO labels. Same native patch routes, quest protections and preset state; no new drop probability. Quantity card Y start 473 wide / 782 narrow, card height 122, narrow row pitch 132, total medical panel measured 609 wide / 1050 narrow DIP including bottom padding. Renderer, catalog, audit and UI locks agree; previously documented half-rail geometry is superseded.

## 2026-10-19 — CURRENT: Stash medical axes and Breakable Boxes family colors

**Medkits and Army Medkits:** Both source-backed quantity cards show two independent monotonically increasing left-to-right **0 → 5** rails. MIN runs 0 on its **left** to 5 on its **right**; MAX also runs 0 on its **left** to 5 on its **right**. The previous mirrored MIN (5 → 0), which put its 0 marker beside MAX 0 in the center and misleadingly put 5 on the far left, is retired. Drag/click mapping, endpoints and visible numeric readouts all follow the same left-to-right direction. Each 98-DIP card remains compact with the same pair of half-rails and unchanged native source IDs, stored MAX -1/0 compatibility, floor/cap semantics, cross-field coupling, keyboard/wheel/reset and CFG writer. No VANILLA/AUTO label is restored.

**Loot → Breakable Boxes:** Four existing 0–3× ammo-family native Weight knobs are now color-keyed **9×18/9×19 amber (#F4C13C), .45 ACP blue (#67B6E7), 5.45/5.56 green (#53CC9F), 12 Gauge violet (#B696E9)**. The *identical* family brush colors each knob's arc/pointer, its SNG/NATO stacked-bar segments, and the permanent caliber legend swatches (including zero-share legends). Palette membership is always source-family keyed (918=0, 045=1, 545=2, 012=3), never pool segment index; same 9×19 amber appears in both pools. Replace the former four opacity shades of one yellow with four truly distinct colors. Percent labels and 0% legends remain readable, no new odds/entries/controls are invented. Existing two yield rails, SNG/NATO weighting arithmetic, four source steps, interaction behavior, chart dimensions and no-stretch UI rules remain locked. Catalog interaction text and static regressions updated. Runtime/publish/Wine/gameplay verification remains a local acceptance step.

## 2026-10-19 — CURRENT Stashes numeric medical bounds and player-facing Priority

Every player-facing Stashes **Weight** label is now **Priority**: `LOOT PRIORITY · ALL TIERS`, `LOOT PRIORITY · NATIVE WEIGHTS`, `ANTI-RAD · PRIORITY`, `BONUS PRIORITY`, and `PRIORITY SHARE`. The underlying `Weight` CFG property is NOT renamed or replaced. Priority describes relative selection preference inside the actual authored native candidate pool, not a physical-stash probability. The read-only Extra Gear priority-share strip normalizes build-time class weights but does not calculate the final two distinct picks or Chance. Native Chance controls remain independent. The separate yellow modified-state mark beside Anti-Rad OFF/ON is removed; selected/hovered boundaries stay visible.

Medkit and Army Medkit **MIN/MAX** rails show only **integer 0–5** in readouts and endpoint labels. **MIN 0** leaves the authored minimum alone; MIN 1–5 raises its floor. **MAX 0** excludes that medical item (stored legacy -1, writer writes both counts 0). **MAX 1–4** caps its authored maximum; **MAX 5** leaves the original maximum intact (stored legacy 0). As before, these are floor/cap controls and do **not** guarantee exact item counts or raise a lower original source cap. The stored -1/0/1–6 schema and old presets retain their meanings; legacy 6 is visually clamped at the editor's 5 end until changed, without silently rewriting stored values. MAX edits below MIN lower MIN; MIN edits above MAX raise MAX. The same mapping works with mouse click/drag, wheel and keyboard, and right-click reset. On-screen numeric 0–5 replaces VANILLA/AUTO and removes the misleading middle sentinel without changing progression/quest protection. Responsive compact geometry unchanged. Catalog labels, WPF code, shared static audits and both authoritative UI documents synchronized. Compile/Wine and gameplay checks must be run locally.

## 2026-10-19 — CURRENT Medical Composition: Drop Rolls and Loot Priority (supersedes preceding layout)

The **DROP ROLLS · CHANCE %** header introduces four independently authored percent-of-source Chance knobs. **LOOT PRIORITY · WEIGHT** differentiates the three Weight knobs (Basic Bandages, Medkits, Army Medkits) from separate native Chance. Their player-facing dials run **0–1× in 0.25× steps** (not 3×); existing catalog/writer 0–3× numerical maxima are intentionally retained to round-trip legacy presets without silently clamping old values, until the user edits a dial. Source eligibility and independent fields are unchanged. No fabricated four-way Weight distribution.

The read-only competitor graphic is exactly **one EFFECTIVE PICK bar**, calculated from actual paired Medkit/ArmyMedkit SmartLoot source values, with compact clickable **VETERAN / MASTER** view-only rank tabs (original source ratios 5:1 and 4:1). No blended rank-wide percentages or invented whole-stash drop odds. Place the **ANTI-RAD · WEIGHT** OFF/ON control immediately to its right, on the same responsive row. Anti-Rad Chance remains a separate true source Chance knob. Existing Medkit/ArmyMedkit MIN/MAX rails remain unchanged.

**Geometry**: max paint width 778 DIP, break at paint width 670. Four Chance knobs y53 (narrow two rows y53/207); Weight knobs y230 wide or y384/538 narrow. Single effective bar y384 wide / y692 narrow, height 60, width .64 of available inner width; Anti-Rad adjacent at barTop+2 with remaining width. Quantity header y452/761 and two source quantity rails start y473/782. Host height **585 wide / 1001 narrow**, with 14 DIP bottom inset. Labels concise, bright on hover; numeric values change highlight only when modified. Rank tabs have explicit clickable hover states. Right-click reset and keyboard/wheel input are maintained. Rendering, authoritative UI lock docs, catalog and audit checks must remain consistent. Source numeric ranges above 1× remain for preset compatibility, not visible user control. Build/Wine/game validation pending.

## 2026-10-19 — CURRENT Medical Composition: native competitors, separate Chance, Anti-Rad switch

The four legacy alternating WEIGHT/CHANCE knobs are replaced with **four simultaneously visible CHANCE percent-of-native-source knobs** (Bandages, Medkits, Army Medkits, Anti-Rad), a **WEIGHT · NATIVE POOLS** section, and unchanged independent Min/Max amount rails for Medkits and Army Medkits. Chance sliders remain independent persisted native source factors, not a four-way sum or whole-stash chance.

The Weight layout reflects verified authored game 2.0.5 entries rather than normalizing four unrelated medical categories: **Bandages · Basic** affects its authored Basic Weight rows where Bandages 2 competes with Milk 1, Bread 5, Sausage 5, Canned Food 3 (and separately with coupons in other native groups). **Medkits + Army Medkits** are a visually paired set of independent 0–3×/0.25× native knobs, shown with **read-only live effective Veteran 5:1 / Master 4:1 SmartLoot share bars**. The bars are calculated from precisely the source pairs via StashBranchPreview.EffectiveSelection (same production field transformer), not a promise of stash drop frequency. **Anti-Rad Weight** is a compact **OFF/ON** choice (writes existing factor 0 or 1) because every audited native Anti-Rad Weight SmartLoot group contains that one candidate only. An old saved positive factor up to 3 is still loaded and held without rewriting until the player actually toggles or resets; its numerical source ID/backend range remains for compatibility. Native Anti-Rad Chance is a separate knob and remains active independently. No fabricated extra candidates, chance values, rank gates, source IDs or quest paths are introduced.

**UI compact responsive dimensions (DIP):** bounded max width 778, wide paint width ≥670, measured height **653 wide / 1067 narrow**. Four 146-high Chance knobs in four columns at y53 wide or 2×2 y53/207 narrow. Weight header y213/367; three Weight knobs at y230 in three columns wide (Bandage / Medkit / Army), narrow: Bandage at y384 and adjacent Medkit/Army pair y538. Source-based Veteran/Master share preview top y384/692, height 60. Anti-Rad two-state source choice y452/760, height 56 (not an empty fourth knob). Quantity header y520/829, Medkit/Army min/max cards start y541/850; two columns wide or two stacked cards narrow. Layout ends with 14px bottom spacing. Hover and click target the actual source, ordinary knob wheel/drag/keyboard semantics remain, OFF/ON supports click plus arrows, Home/End and wheel, right-click resets original field and R resets the entire Medical Composition family. Changed numeric digits remain gold; labels and percent signs stay neutral.

**Contracts:** all 12 original Medical Composition parameter IDs, groups, presets, source writer mappings, and ownership remain unchanged; the Anti-Rad catalog describes the discrete visible editor while retaining its original numerical 0–3× backend for legacy profiles. Current WPF and both UI design locks supersede any historic four-equal-knob or WEIGHT/CHANCE mode-switch instructions. Static audits must verify source rank pairing, anti-rad solo source coverage, no false medical normalization, and compact geometry. Build/Wine/game verification still needs to run locally.

## 2026-10-19 — CURRENT: one global Ammo Quantity and percent-based native Chance controls

`STASH CONTENT MIX` displays exactly **one** source-backed `AMMO QUANTITY · ALL TIERS` slider (0.25–2×, 0.25× steps) above the common Weight mixer. It is the existing `loot.cheapStashAmmoQuantity` anchor; MainViewModel synchronizes its value to **the existing Standard and Rare quantity writer IDs** on edit, reset, preset load, difficulty reset and before build. These three CFG writer routes remain separate in output, but share one visible amount factor; an old preset with conflicting per-tier quantities is normalized to its Basic setting. No extra source ID is introduced. Standard and Rare tier panels no longer contain an Ammo Quantity rail.

All visible native Chance category controls display 0–100% of each original source Chance; 100% preserves original native Chance rather than guaranteeing a spawn. STANDARD Coupons now ends at 100% of its original Chance rather than 1000% of it. The Rare Coupon source remains a genuine *absolute* 0–100% probability. Basic RGD-5 native Chance remains absolute %, while the global Ammo Quantity and Weight controls remain relative × where appropriate. Percentages on category rails are explicitly **percent of native source Chance**, not fictional whole-stash drop odds; the muted `NATIVE` percentage/range reports actual resulting authored per-entry Chance. The code continues to store original 1.0-based factors in presets and writer inputs; the percent is presentation only. Underlying source eligibility, ranks, Weight, and quest exclusions are unchanged.

**Locked geometry (DIP, max 778 wide):** global Ammo Quantity at y53, width ≤360, height 56; common Weight heading y125 and mixer y141, 146 wide / 300 narrow; one native Basic pool preview y295/449, height 74; Basic RGD-5 pair y377/531, height 56. STANDARD starts y441/595, height 140/236; RARE starts y589/839, height 236/332; their Chance cards start panelTop+35, unchanged pitch 96 and height 88. The whole control height is **839 wide / 1185 narrow**, with 14-DIP bottom inset. Changed digits only get the gold highlight, endpoints are neutral, and all controls must remain compact with their original hover/click/drag/keyboard/reset semantics. The legacy three parameter IDs are still in the catalog, and both UI lock documents, aggregate families, and static tests must agree. Build/Wine/in-game verification is pending.

## 2026-10-19 — Build fix: tier-local ammo editors belong in DrawStashChanceTier (CS0103)

Corrects the compile failure at `AggregateVisualControl.StashBranch.cs:242` after the STASH REWARDS relocation. The `ammoId = tierName == "Medium" ...` and its compact `AMMO QUANTITY` rail/`CHANCE` heading were mistakenly placed inside `DrawStashWeightMixer`, where `tierName` does not exist. Move that whole code block unchanged into `DrawStashChanceTier` immediately after the tier title and before the Chance card columns. `DrawStashWeightMixer` must own only the three BASIC Medical/Food/Drinks Weight knobs; it may not reference `tierName`, `ammoId`, or native quantity rails. STANDARD and RARE each retain one native ammo quantity editor at panelTop+30 and Chance cards at panelTop+112. Static regressions check method ownership directly to prevent recurrence; no parameter IDs, preset values, CFG writer, eligibility gates, board dimensions or UI catalog counts change. The build failure was confirmed by the user's local `net10.0-windows/win-x64` compilation, but a successful rebuild/Wine/game acceptance still requires local execution.

## 2026-10-19 — CURRENT: native STASH REWARDS ammo quantity moved into each Stash Content tier

The separate `STASH REWARDS` visual family, heading, chart and panel are **retired**. This is a **UI/ownership relocation only**, not a CFG or preset change. The three original `loot.cheapStashAmmoQuantity`, `loot.mediumStashAmmoQuantity` and `loot.expensiveStashAmmoQuantity` persist unchanged with native **0.25–2× / 0.25×** multiplier ranges and their original guarded per-tier MinCount/MaxCount writer mapping. No ammo chance, category weight, item availability, rank selection or quest/protected actor routing changes. All three now belong to the one `StashContentMix` visual family anchored by `loot.stashMixMedical`. The three catalog groups change from `Stashes` to `Stash Content`; there are still **41** Stashes parameters (**34 visible / 7 hidden**), now Stash Content 22 / Medical 12 / Gear 7. No duplicate editor, hidden orphan source or additional preset ID.

**Compact layout contract (all DIP):** Stash Content width ≤778; renderer/host uses **670/700** effective paint/host breakpoint. `WEIGHT MIX · ALL TIERS` and the one Basic Veteran native Weight example are unchanged. **BASIC** includes `BASIC · AMMO QUANTITY` alongside source-native `RGD-5 CHANCE` and `RGD-5 AMOUNT`: three 56-high side-by-side rails at y289 on wide hosts; on narrow hosts Basic Ammo is a short max-360-wide rail at y443 above the paired grenade rails at y507. **STANDARD** begins at y353 wide / y571 narrow (212 / 308 high); **RARE** begins y573 / y887 (308 / 404 high). Each tier panel shows one max-360-wide 56-high **AMMO QUANTITY** rail beginning at panelTop+30, then the existing independently editable source Chance category tiles starting at panelTop+112 with unchanged 88-high cards and 96 pitch. A quiet `CHANCE` caption separates distinct mechanisms, with no false per-stash probabilities or redundant Vanilla/Base explanations. Last panel ends with 14 DIP bottom inset; full family height **895 wide / 1305 narrow**.

All three quantity controls use the shared compact native rail rendering, ammo palette, Stamina Usage left label/right aligned live multiplier digits, native reference tick and readable *0.25× / 2×* endpoints. The label/suffix stay neutral; only modified digits highlight. They retain click, drag, wheel, keyboard, endpoint hover/click and per-source right-click reset; **R** now resets the combined Stash Content Mix family, including three quantities, category Chance, legacy factors and Basic grenade controls. The retired separate reward anchor is no longer constructed, rendered or measured. `UI-DESIGN-LOCK.md`, `VISUAL-CONTROL-SYSTEM.md`, rendered WPF, parameter catalog, MainViewModel/ParameterViewModel family mappings, and source-aware audits must match. Previous instructions advocating a separate STASH REWARDS panel are historical and superseded. Local .NET build, Wine geometry and in-game native CFG acceptance remain pending.

## 2026-10-19 — CURRENT independently editable Stashes native Chance categories (supersedes tier-wide editor)

STANDARD: individually editable **Medical / Drinks / Coupons** native Chance. RARE: individually editable **Ammo / Medical / Food / Drinks / Grenades / Coupons** native Chance. BASIC RGD-5 Chance and separate Amount remain. STANDARD Ammo is **Weight-only**, not a fake Chance category; RARE Ammo has real native Chance and independent Weight rows. The source inventory must match these exact categories. Source per-item Chance stays independent of relative Weight, progression rank, difficulty, and protected quest/special actors.

Each chance category has a compact source-tinted 88-DIP card, one editable Stamina Usage-style rail (left caption, right value, native baseline marker, muted min/max endpoints; hover/click/drag/wheel/keyboard/right-click reset), gold **changed digits only**, and a read-only NATIVE effective Chance percentage/range from the same source calculator as the writer. NATIVE is not the chance that an entire physical stash includes an item. Visible category Chance factors are 0–1×/0.01× (displayed as 0–100%); STANDARD Coupons no longer exposes 10× boosting, and RARE Coupons continues to edit its original absolute 0–100% Chance. No created loot odds or special-quest edits.

Two retired tier-wide scales (`loot.standardStashChanceScale`, `loot.rareStashChanceScale`) stay **hidden and preset-compatible** rather than removed from the writer. All nine underlying category IDs are unchanged, now exposed independently; original user-preset values remain valid, and factory common scales default 1×. Stashes: **41 IDs / 34 visible / 7 hidden**. Maximum content width 778 DIP. Stash Content Mix height **751 DIP wide / 1097 DIP narrow**; STANDARD begins y353/507 and occupies 140/236 DIP, RARE begins y501/751 and occupies 236/332 DIP (3 columns wide, 2 narrow). The separate STASH REWARDS three ammo *quantity* multipliers stay unchanged until the user chooses whether to relocate them into tier sections. Actual .NET compile/Wine/game acceptance is pending.

## 2026-10-19 — CURRENT Standard / Rare universal native Chance scale (supersedes per-category editors)

**Implemented:** STANDARD and RARE each expose **one compact, Stamina Usage-style native horizontal `CHANCE SCALE` slider**, separate from BASIC RGD-5 Chance/Amount and Extra Stash Gear Bonus Chance. Values range **0–2× in 0.01× steps**, with neutral 1× and no prominent Vanilla/Base readout. STANDARD maps to the existing Medium/Standard regular stash generator's authored Chance fields; RARE maps to Expensive/Rare. These are **two different independent controls**, not one blanket Stashes probability.

**Native semantics:** the final per-entry native Chance is `clamp(original authored Chance × legacy category multiplier × tier scale, 0, 1)`, preserving original rank/difficulty gating and individual 40%/50%/100%/10% source differences. The existing special Rare coupon source Chance is applied first, then the RARE scale applies to its regular authored Chance rows. Weight-only rows remain untouched: in particular STANDARD Ammo is labeled **WEIGHT**, not a false Chance. The labels below the common rail show **read-only effective native per-entry Chance ranges**, not extra draggable sliders, a single combined loot probability, or a guarantee of finding a reward.

**Compatibility:** two actual catalog/CFG-backed IDs `loot.standardStashChanceScale` and `loot.rareStashChanceScale` are added; original eight tier category Chance sources and `loot.expensiveStashMoneyChance` remain known, instantiated and preset-loadable but are hidden as redundant editors. The twelve factory presets are extended with both scales at neutral 1×. Untouched prior stock JSONs are upgraded only on exact verified Git blob identity; locally edited presets remain untouched. No original coupon reward, quest stash, protected actor, rank selection, category Weight, item count or existing player preset field is deleted. The new common scales do not affect BASIC or DLC-specific unrelated generators.

**Locked UI:** STANDARD and RARE retain source-derived category membership in bounded cards, but each panel has only one slider hit target. The tier preview cells are informational. Panel height is 152 DIP on wide and 204/266 DIP on narrow layouts. Stash Content Mix measures 679 DIP (host ≥700) / 999 DIP (narrow), while the 778-DIP max width and existing three-knob BASIC mix remain unchanged. Actual .NET, Wine UI, and in-game acceptance remain to be verified independently.

## 2026-10-19 — CURRENT Stash Content Mix: three knobs, one native Basic preview (supersedes earlier layout)

The user-confirmed duplicate Basic Weight visualization is removed. The original `ItemGenerator/[7]` Easy/Medium + Experienced consumable Weight pool contains the same **Milk, Bread, Sausage, CannedFood and Bandage** items as `ItemGenerator/[1]` Hard/Veteran **plus MoneyCommon**. Show **only the source-authored Hard/Veteran pool** as one compact read-only `BASIC · LOOT EXAMPLE / VETERAN` mix bar. Its only member categories are Medical, Food and Drinks; there is no coupon segment. Do not conflate this native group with whole-stash probabilities, or with the source-authored Easy/Medium Experienced pool still operating in the game.

The editable `WEIGHT MIX · ALL TIERS` renders exactly **three** compact 0–1×, 0.05×-step native `Weight` knobs — **MEDICAL / FOOD / DRINKS** — with the existing source-specific knob colors, shared Stamina Usage typography, pointer behavior, hover and right-click reset. On wide render widths (≥670 DIP) they form one three-column row; below that they render 2+1 with the final knob centered. Mixer size remains 146 DIP wide / 300 DIP narrow. Remove only the **COUPONS Weight knob**; `loot.stashMixCoupons` remains in the source catalog with `exposeInUi=false` and its original persisted value/CFG writer and preset mapping for backward compatibility (the same hidden-backend convention as Ammo and Grenades). **Do not remove native coupon loot**, Rare/Standard native coupon `Chance` controls, or modify original source `Weight` or `Chance` transformations. Existing legacy presets with non-1× coupon Weight continue to be interpreted by the writer; the removed knob is not an editor for those legacy overrides.

Only one Basic preview bar remains, shortening its block from **115 to 74 DIP** and moving all subsequent paired grenade native rails / Standard / Rare cards upward by **41 DIP**, with unchanged control geometry. Stash Content Mix measured family height becomes **547 DIP (host ≥700 DIP)** and **881 DIP (host below 700 DIP)**. The editor stays bounded to **778 DIP**, no new full-width elements, and no Vanilla/Base emphasis. Total Stashes catalog remains **39 parameters**: **34 UI-visible / 5 hidden backing**. UI code, the `parameters.json` catalog, static tests and both authoritative locks must match. This is a **UI/layout-only change** (besides catalog visibility metadata and retained preset compatibility); no gameplay eligibility, item probabilities or payout amounts are changed. Compiling, Wine layout review and game QA are independent of the GitHub push.

## 2026-10-19 — Extra Stash Gear read-only weight-share mixer strip (LATEST)

Under the existing four WEAPONS / ARMOR / ARTIFACTS / ATTACHMENTS compact rotary controls, render exactly one 8-DIP-high stacked **WEIGHT SHARE** bar and a four-cell swatch/label/percent legend inside the same bounded 630-DIP mixer bank. Colors match the respective knob arcs. The preview updates from those same four persisted control values in real time and normalizes only the positive clamped **0.1× integer class-weight ticks** also used by `ChooseStashGearClasses`; when all four are 0×, the track is empty and all legend shares read 0%. For example 3× / 1× / 0× / 2× shows 50% / 16.7% / 0% / 33.3%. Master OFF mutes the drawing without erasing the retained settings. A zero category stays visible in the fixed legend. This strip is **read-only**, never a fifth editor/slider/hit target and never a native `PossibleItems.Chance` or physical stash reward percentage. The production algorithm still chooses **up to two distinct categories without replacement**, and rank-specific eligibility (including the three T1-compatible attachments) can change the actual categories offered in a specific stash: the weight-share strip is a global class-weight comparison, **not** an assertion of per-rank or final selection probabilities. No invented probability model.

The wide four-knob bank retains its compact columns, narrow bank remains 2×2 below paint width 540 DIP; the existing band grows 58 DIP to accommodate the legend/bar, and native `BONUS CHANCE · ALL ITEMS` rail moves down 58 DIP. WPF measured family height becomes **502 DIP for host widths ≥570 DIP and 670 DIP below**, preserving the 570-DIP responsive breakpoint and all Stamina Usage-aligned slider readouts/hit areas, no added full-width controls, no Vanilla/Base emphasis. Renderer, static layout audits, executable weight preview parity test and both locked UI documents are changed together. No changes to item selection, native chance, CFG writer, catalogs' control count, protected actors, factory presets or existing T1 compatibility. The test harness requires .NET/Wine locally; a GitHub push alone does not establish acceptance.

## 2026-10-19 — T1 attachment eligibility from real weapon fitting (LATEST)

**Current rule:** Newbie/T1 stash branches may select only `GunAK74_MagIncreased`, `GunUDP_MagIncreased` or `RU_GLaunch_1` as loose attachment bonus candidates. The original `GameData/ItemPrototypes.cfg` `FittingWeaponsSIDs` gives `GunAK74_ST` for the first and third and `GunUDP_HG` for the second; both weapons are among the eight audited T1 weapons in `gear-progression-ranks.csv`. Each candidate retains its existing T2 **world/trader progression tier**; T1 is a separate, explicitly source-verified weapon-compatibility exception, not a tier rewrite. The other 16 approved attachment candidates remain excluded from T1. T2–T4 keep the same tier `<= native stash rank` rule as before. Existing rank branches, 800/108 actor allowlists, two-distinct-category limit, deterministic mixer and native Chance remain unchanged. T1 attachment reward is a **loose item** and does not require a compatible weapon to coexist in the container. No extra UI control or fake drop percentage is introduced.

**Evidence:** original user-supplied `STALKER2-GameData-CFG(20261017-140154).zip`, `GameData/ItemPrototypes.cfg` SHA256 `f6b98e5931a3c936cd9f279aac23b39b45527b1995fc7008b0a7940eed790d42`. The complete 19-entry fitting list is recorded in `src/TrueCustomDifficulty/Data/stash-bonus-attachment-progressions.csv` alongside the separately curated source tier. Tests independently verify the exact three T1-compatible SIDs against the eight T1 weapon IDs. This changes the *eligibility* of T1 extra gear, not the nested-generator native syntax. A real generated CFG and freshly unpopulated in-game T1 stash must still be tested to establish whether an attachment is actually delivered. Earlier text saying "attachments T2+" or "no T1 attachment" is historical and superseded by this section.

## 2026-10-18 — P1 Extra Stash Gear: two distinct rank-gated bonus categories (LATEST)

**Native/build-time distinction:** `ELIGIBLE STASHES` (0–100%, whole 1% increments) deterministically selects exactly the rounded share of the **800 base + 108 available DLC1 eligible physical ActorSIDs**. Selection happens during mod build, not when the player opens the container. `BONUS CHANCE · ALL ITEMS` (0–100%, whole 1% increments, unchanged default 50%) writes the **real native `PossibleItems.Chance`** independently for each optional bonus candidate; the native engine may produce no reward. The controls are intentionally separate because they change different things; no fake overall stash drop odds.

**Hard authoring budget per active rank branch:** An eligible actor receives exactly one private `TCD_ExtraGear_{ActorSID}_{RankCode}` prototype per native player-rank branch when at least one Bonus Mix class is enabled. The builder deterministically selects up to **two distinct categories without replacement**, using the existing WEAPONS, ARMOR, ARTIFACTS, ATTACHMENTS **0–3× build-time relative weights**. Positive-weight, rank-valid classes are considered only (T1: only three original CFG T1-weapon-compatible attachment SIDs; T2+: original tier gating), so all-zero mix produces no added bonus generator; one valid nonzero class yields exactly one candidate, and two or more classes yield exactly two possible candidates. Each candidate has one `PossibleItems[0]` entry, `MinCount=MaxCount=1` for direct items, `bAllowSameCategoryGeneration=false`, and its own `Chance`. For attachments the existing source-audited singleton `SubItemGenerator` remains responsible for its original internal gate. Selection and SID picks are stable under the same actor/rank/configuration; original native rank branches are preserved, rather than globally mixing tiers. Quest, unique, protected, Weird/Gauss/RPG and unreviewed DLC sources remain excluded.

**Limit of the guarantee:** Code now enforces at most **two authored bonus candidates per active native rank branch**, not two *guaranteed physical drops*. The original separate source loot is untouched except the 13 independently authorized fixed regular weapon entries suppressed when the master checkbox is enabled (including Coverage 0%). Multiple native branches are source-audited by player rank, but engine behavior, additional mods, previously-generated saves, and possible nested singleton behavior are **not** proven by static analysis to obey a physical-inventory maximum. Do not advertise a hard absolute whole-container two-item guarantee without gameplay verification.

**UI and catalog lock:** Retain exactly seven Stash Gear IDs and controls: one master toggle, one compact coverage rail, four compact knob weights arranged 4/2 by width, and one compact native Bonus Chance rail. **No extra item-count slider, percentage duplication, full-width knob row, redundant descriptions, or Vanilla/Base emphasis.** Knob and slider hit targets, default values, input/ruler alignment and existing responsive `570 DIP` host-height breakpoint remain unchanged. Code/parameter catalog, rank inventory, 12 factory preset IDs and the named `StashGear` WPF family stay synchronized.

**Verification:** `tools/audit_stashes_current.py` and `tools/audit_stash_gear_coverage.py` now guard the 1–2-candidate logic and uniqueness. `tests/LootSpecialGeneratorsContract/StashGearCoverage.cs` checks default 2-class generation, the source item ranks, independent Chance=0.5 for two candidates, and single-class forced mixes. No claim that a GitHub push itself executes Python, .NET/Wine or native game loot rolls. This latest P1 section supersedes older one-candidate and old 1-weapon-plus-optional-armor descriptions further below.

## 2026-10-18 — Stashes tab audit, current main (supersedes prior UI counts)

Source-backed Stashes catalog contains **39 parameters**: Stash Content **17**, Stash Medical Composition **12**, Stash Gear **7**, and Stashes/Ammo Rewards **3**. **35 visible / 4 hidden aggregate backings**. All seven gear sources must be in the same aggregate binding (`GetFamilyIds("StashGear")`), `MainViewModel.WireVisualAggregate` and `ParameterViewModel` family map: Enabled, Coverage, Weapons, Armor, Artifacts, Attachments, Bonus Chance. Prior code omitted Attachments from the WPF family binding even though its knob was painted; the corrected family includes it.

The four-knob Extra Gear strip uses `paintWidth = min(630, max(1, ActualWidth - 30))`. Two-row mode when `paintWidth < 540` must be assigned **612 DIP** high, equivalently when *host* `width < 570`; single-row mode is **444 DIP** high otherwise. Previously the host height breakpoint used 540 and truncated the two-row UI at host widths 540–569 DIP. Never stretch the strip full-screen, reposition Stamina Usage-style numeric readouts, or highlight unmodified base values.

The baseline source-route registry now lists all seven Extra Gear parameter IDs; the writer already supported their concrete C# behavior through `WriteStashGearCoverage` and `WriteStashAuthoredWeaponRemovals`, and the registration must not pretend these are six obsolete tier sliders. The 12 built-in presets now store all **281** current parameter IDs (10 missing Stashes values filled with native/unchanged defaults rather than overwriting other preset choices). The canonical static audit is `python3 tools/audit_stashes_current.py`, which validates live WPF family/controller parity, routing, responsive breakpoints, complete presets and protected stash inventories. Older audits and historical spec text may refer to 276/29 or 34+4; they are superseded and must not be trusted as current counts.

**Source/behavior scope:** eligible source actors = 800 base + 108 optional DLC1; 39 explicit source weapon entries reviewed, 13 strictly allowlisted ordinary original weapon nodes removable, quest/unique/protected and eight unapproved DLC source rows untouched. Bonus mixer uses 34 regular weapons, 39 suits, 69 ordinary artifacts and 19 independently validated rank-only loose attachments (T2=8, T3=7, T4=4); only one possible bonus category/entry per chosen native actor-rank branch, shared outer native `Chance` with potentially additional attachment-inner native roll. Coverage 0–100% is a **build-time physical-actor subset**, not an observed drop percentage. The code, not historic prose about “up to two”, is authoritative. Preserve all original quest, special, clue and unique sources, and original ammunition/medical category meanings.

**Validation:** Static source/contract review and GitHub push alone do not establish a successful WPF .NET compilation or runtime drop rates. GitHub Actions jobs for the pre-audit commit were marked failure without usable step/log evidence; do not claim they passed or attribute that status to a specific code defect without logs. Validate `tests/LootSpecialGeneratorsContract`, Wine UI at host widths around 550 DIP, and several unopened base/DLC stash actors before gameplay acceptance.

> **2026-10-18 Fourth Bonus Mix knob:** Add `ATTACHMENTS` alongside Weapons/Armor/Artifacts in the same bounded rotary control family; four dials across at widths ≥540 DIP, two-by-two below. Keep max width 630 DIP, 444/612 DIP responsive section height, separate coverage and Bonus Chance rails, established knob typography/hover/reset behavior and neutral unmodified values. Rank-only attachments are independent loose items; no matched-weapon rendering or duplicate Chance UI.

> **2026-10-18 — CURRENT Bonus Mix knob strip:** The Stash Gear family keeps exactly six existing persisted controls: master toggle, 0–100% Eligible Stashes actor-coverage slider, **one horizontal BONUS MIX strip with three side-by-side source knobs** (Weapons / Armor / Artifacts, unchanged relative 0–3×/0.1× weights, default 1× each), and the separate shared BONUS CHANCE · ALL ITEMS 0–100% slider below. A single lightly bordered 166-DIP strip spans the same max 630 DIP bounded area, with three equal knob cells, project-standard 270° arcs, centered white values and white min/max endpoint captions; only modified values highlight. Preserve master-off disabling, hover/drag/wheel/keyboard/right-click reset, source rank/quest/Weird exclusions and the *actual* writer Chance. No slider targets for the three mix weights. Coverage, Chance and total family height 444 DIP remain unchanged. This current rule supersedes historical three-stacked-rail designs below.

> **2026-10-18 Stash Gear Chance row:** One shared 0–100% / 1%-step `BONUS CHANCE · ALL ITEMS` slider sits **below** the three relative item-class weight rails. The control writes real `PossibleItems.Chance` for all added class candidates (not a predicted whole-stash odds slider). Keep all six bounded Stash Gear controls ≤630 DIP wide, section 444 DIP high, existing Stamina Usage-style left label/right value plus 0%/100% endpoints, clickable/hoverable rail and reset behavior, neutral unchanged values and gold modified numeric digits only. No new full-width card, per-category controls or duplicated explanations.

> **2026-10-18 Extra Stash Gear mixer:** The three compact Weapons / Armor / Artifacts relative weight rails sit below the existing coverage slider within a 630 DIP bounded section (379 DIP total). All rails share the same label-left/value-right Stamina Usage readout and hit-target geometry; changed numeric digits alone use accent. Do not normalize the displayed weights into invented drop probabilities. The separate actual authored 0.5 native CFG Chance is a writer detail, not a UI-guarantee label. See `docs/generators/GEAR-PROGRESSION-RANK-CATALOG.md`.

> **2026-10-18 Extra Stash Gear:** updated item pool adds no UI controls. Preserve the existing two compact controls, aligned slider indicators and no redundant Vanilla/Base emphasis. Details: `docs/generators/GEAR-PROGRESSION-RANK-CATALOG.md`.

## 2026-10-18 — EXTRA STASH GEAR: ONE ACTOR-COVERAGE PERCENT SLIDER (CURRENT)

**Player-facing layout:** the **EXTRA STASH GEAR** family now has **exactly two live controls**: one compact `ENABLE EXTRA GEAR` checkbox (`loot.stashGearEnabled`, off by default), and one compact, disabled-while-off `ELIGIBLE STASHES` slider (`loot.stashGearCoveragePercent`, **0–100% in exact 1% steps**, default 0%). One shared narrow width (max 630 DIP), one slider rail with left 0% / right 100%, source-like Stamina Usage label/value placement; family height 184 DIP. Remove all six BASIC/STANDARD/RARE weapons/armor OFF/RARE/MOD/FREQ controls from the catalog, VM aggregate, renderer, emitted CFG writer and audits. No new faux chance, no full-width controls, no Vanilla/Base value prominence or verbose in-control copy. Old six-ID preset inputs are no longer supported controls.

**Actual denominator:** the existing 803 approved base-game `REGULAR_SMARTLOOT` actor IDs and 112 DLC1 manifest-approved actor IDs undergo the additional **native rank/generator validation**. Exclude two empty-generator base actors, four empty-generator DLC actors, and **the potentially unique `Gun_Trophy_AR` source actor**: exactly **800 base** and **108 DLC1** physical stash actors are eligible for *extra gear*. Quest, special, clue-bearing, unknown and source-protected actors never enter the percentage. The denominator is 800 for base-only installs; 800+108 for installed DLC1. **For each content scope independently**, choose `(eligibleCount × percentage + 50) / 100` rounded down in integer arithmetic, after ordering actors by a SHA256 hash of the stable, exact ActorSID. This yields an exact, reproducible, monotonic **physical actor coverage fraction at build time**, not an in-game drop Chance. Examples: 0%=0/0, 1%=8 base+1 DLC, 50%=400+54, 100%=800+108. Installing DLC does not reshuffle the previously selected base physical actors.

**Gear and count:** each selected actor receives a **private additional ItemGenerator prototype** referenced in a newly appended native `ItemGeneratorSettings[*].ItemGenerators` slot. This does **not** replace existing native generators or globally modify a common gear pool. Its exact *native rank branch* is reused to ensure source-audited `Newbie/Experienced/Veteran/Master` player progression rather than guessed region levels: one deterministic weapon selected from all normal tier ≤ branch rank and optionally one armor suit selected from tier ≤ rank, each `MinCount=MaxCount=1`. The 34 normal weapon SIDs and four native player-gear armor anchor SIDs are taken from `gear-progression-ranks.csv`; Gauss, RPG, quest, special, unique and item definitions without explicit tiers are excluded. For two selectable categories, the game engine's final generator behavior must still be verified in-game; never claim guaranteed real drops or an unproven physical stash hard cap across multiple generators. PlayerRank selection is per native actor rank or native `Newbie/Experienced/Veteran/Master` branch, NOT the region.

**Original weapon removal remains independent of coverage**: checkbox ON still removes only the previously audited 13 regular authored original weapon `PossibleItems` entries; even 0% coverage does not undo this previous explicit removal choice. Checkbox OFF removes none and adds no gear. The other 26 quest/unique/protected/deferred original source entries are never removed, and the World Weapon Shuffle conflict check remains enforced before patch generation. Source-wide 39-entry catalog remains authoritative separately.

**Implementation/source parity:** `src/TrueCustomDifficulty/Data/stash-gear-actor-ranks.csv` freezes 915 class-approved physical ActorSIDs and their native rank branch/slot counts; `src/TrueCustomDifficulty/Data/gear-progression-ranks.csv` contains 38 candidate items. The writer validates every source actor against the existing smartloot base/DLC manifests and all 106 protected actors, then selects the 800/108 eligible subset and emits actor-local extra generators. `tools/audit_stash_gear_coverage.py` tests all 101 percentage settings and selected actor counts; `tests/LootSpecialGeneratorsContract/StashGearCoverage.cs` checks the production writer's actual BPatch structure including 0%, 1%, 50%, 100%, base and DLC. This is source and static verification, **not claimed successful local .NET/Wine/in-game acceptance**. Supersedes all earlier six-control Extra Gear designs below.

## 2026-10-18 — FULL STASH WEAPON SOURCE AUDIT / REMOVAL POLICY (CURRENT)

Original extracted **base game v2.0.5** source: `STALKER2-GameData-CFG(20261017-181645).zip`; corresponding DLC1 source: `STALKER2-DLC1-CFG(10).zip`. Audited physical `ESpawnType::ItemContainer` actors on `WorldMap_WP` **and quest world sublevels**, across both `SpawnActorPrototypes.cfg` files. Followed all explicit `ItemGeneratorSettings[*].PrototypeSID` references, direct `WeaponPrimary`/`WeaponSecondary`/`WeaponPistol` `PossibleItems` (without assuming `Gun` in the name) and nested `SubItemGenerator` links, including **DLC actor references to base GameData generators**. The source-audit result is `src/TrueCustomDifficulty/Data/stash-weapon-source-inventory.csv`; `tools/audit_all_stash_weapons.py` reproducibly checks the source ZIPs and fails on any added/missing weapon entry or classification drift.

| Classification | CFG weapon entries | Policy |
| --- | ---: | --- |
| Approved ordinary base-game stash weapons | **13** | Remove original weapon item node when Extra Stash Gear ON |
| Quest-associated base and DLC1 | **16** | Keep source reward entirely unchanged |
| Potentially unique `Gun_Trophy_AR` | **1** | Keep; identity requires proof |
| Source-protected STC Malachite stash | **1** | Keep under 106-actor protected gate |
| DLC1 cross-archive weapons in non-allowlisted/special actors | **8** | Keep pending dedicated quest/identity/actor eligibility validation |
| **Total source-authored entries** | **39** | **13 remove / 26 keep** |

These are **39 distinct source entries in 38 physical actors**, not guaranteed live loot spawns. In particular, eight unapproved DLC1 actors reference ordinary weapon SIDs from base-game generator definitions, but their physical actors are not in the DLC1 112-actor approval manifest. Named quest/special generators and `Gun_Trophy_AR` remain protected without guessing. `StashPrototypes.cfg` contains no direct `Gun*` item declaration in this snapshot. The scan is CFG-literal and cannot prove third-party references, generated/previously opened inventory or engine runtime branch execution; nonresolved external generator references are reported, **not silently treated as weapon-free**.

**Production enforcement:** The exact 13-row `stash-authored-weapon-removal-manifest.csv` stays separate and intentionally unchanged. When the master checkbox is ON, the writer validates its 13 rows against the embedded 39-row classification catalog, also applying the existing regular and protected actor gates before emitting precisely scoped `PossibleItems/[i] : removenode` edits. There is no category-wide deletion and no patch to quest/unique/DLC1/special entries. When OFF, zero original weapon removals occur. Six existing compact tier gear controls, 0/RARE/MOD/FREQ meanings, 1+1 bonus template constraint and World Weapon Shuffle exclusivity remain unchanged. The user-facing UI and `parameters.json` parameter IDs do **not** change.

**Audit commands:** `python3 tools/audit_extra_stash_gear.py` validates catalog-to-writer source parity without raw ZIPs. For the original CFG source re-scan:
```bash
python3 tools/audit_all_stash_weapons.py \
  --game-zip "/path/to/STALKER2-GameData-CFG(20261017-181645).zip" \
  --dlc-zip "/path/to/STALKER2-DLC1-CFG(10).zip"
```
Source scan, static checks, C# compile, Wine and game testing are **distinct** forms of evidence; no claim of successful compile or live stash generation is made here. This section supersedes narrower older statements that the 14-row backlog covered every weapon-containing stash.

## 2026-10-18 — EXTRA STASH GEAR REPLACES SAFE AUTHORED WEAPONS (CURRENT)

**Intentional change:** When `loot.stashGearEnabled` is ON, the writer removes precisely **13 source-audited regular original weapon entries** from separate world stash `ItemGeneratorPrototypes.cfg` generator SIDs by `ItemGenerator/[1]/PossibleItems/[0] : removenode`. This happens **even if all six Extra Stash Gear sliders are OFF**. No removal occurs while master is OFF. These source slots are listed in `Data/stash-authored-weapon-removal-manifest.csv`; runtime validates 13 distinct ActorSIDs, the 803-source regular allowlist, the 106-source protected denylist and strict exact node paths. Original non-weapon entries (medicine, ammo, attachments and armor) and the physical stash containers remain untouched. Original weapon-specific nested upgrades/attachments inside the removed weapon node naturally disappear with that weapon.

**Excluded:** The 14th documented authored weapon slot is `Gun_Trophy_AR`, withheld as potentially special/unique until verified. Separately, the STC Malachite original weapon slot from World Weapon Shuffle is explicitly protected and never removed. Other quest/unique/clue/undocumented actor populations remain unaffected. No global weapon removal from SmartLoot, NPCs or physical world actors is attempted. Pre-generated/previously opened stash contents in an existing save may not reflect CFG changes.

**What the six sliders mean:** Basic/Standard/Rare each has independent WEAPONS and ARMOR controls: OFF=0 (no new bonus category), RARE=0.02, MOD=0.07, FREQ=0.15 **per eligible item entry's native Chance**. These are not guaranteed drop rates for physical stashes. Changing them never controls the 13 original weapon removals; the master checkbox alone controls removal. New rank-gated bonus categories have `MinCount=MaxCount=1`, but a hard 2-item maximum across several independent generators remains unverified. Prohibited Gauss/RPG/unique/quest items remain excluded.

**Combination safety:** The independent World Weapon Shuffle feature allocates source-weapon copies into some of the same original 13 slots; with Extra Stash Gear ON and World Weapon Shuffle ON together the writer **fails closed with an actionable error**, instead of lying about the shuffled weapon copy count or silently overriding either patch. Other independent placement controls continue to work. No extra checkbox, wide layout, redundant text or Vanilla/Base highlight is introduced.

**Parity:** UI keeps the existing compact master checkbox, six-tier/kind controls, unchanged hit targets, typography and original Stamina Usage placement semantics. Update `parameters.json`, embedded removal manifest, writer, source/executable audits and both design locks in one `main` commit. Static tests can verify 13 exact `removenode` outputs and protected exclusions; Unreal engine application and pre-opened stash gameplay still require local tests. [Source and scope details](generators/STASH-AUTHORED-WEAPON-REMOVAL-2026-10-18.md).

## 2026-10-18 — EXTRA STASH GEAR OPT-IN AND PROGRESSION-SAFE CATEGORIES (CURRENT)

The compact **ENABLE EXTRA GEAR** checkbox (`loot.stashGearEnabled`, default OFF) gates the existing six `loot.stashGear{Cheap,Medium,Expensive}{Weapon,Armor}` selectors. OFF disables their input and excludes all new equipment categories from the generated CFG; saved strength values remain in presets. ON without any selector above OFF still adds no gear. Existing source-specific four-state strength values (OFF/RARE/MOD/FREQ) author per-entry Chance 0/0.02/0.07/0.15, **never** physical-stash drop probabilities.

Each enabled rank/tier source template receives **at most one added weapon entry and one added suit entry** (each with MinCount=MaxCount=1 and no repeated same-category generation). Target is 0–1 bonus weapon + 0–1 bonus armor per active generator, not a guaranteed spawn. **A hard maximum of two additional items per physical stash cannot yet be guaranteed:** multiple rank/consumer generator invocations may exist, and game runtime semantics remain untested. No false overall odds or unconditional cap are advertised. The 14 original authored weapon slots are neither rewritten nor subject to that new-entry budget.

New item choices are explicitly checked against `gear-progression-ranks.csv`: Cheap never above T1, Standard/Medium never above T2; Rare follows PlayerRank Newbie T1 → Experienced T2 → Veteran T3 → Master T4. Gauss, RPG and unique/quest gear are excluded. PlayerRank is NOT map region rank, and a region-only progression claim is not justified by current CFG evidence. Source-verified [authored 14 weapon stash locations](generators/STASH-WEAPON-LOCATIONS-2026-10-18.md) are separately inventoried.

**UI parity:** One common 20-DIP checkbox is the visible StashGear family anchor. All seven IDs align in parameter catalog, MainViewModel, ParameterViewModel and aggregate-family mapping. Six compact card selectors keep their previous behavior/values, but are muted and not interactive while disabled. Three/two/one tier columns at host widths ≥746/≥580/<580; card tops shift to y97, measured heights 265/428/591 DIP. No full-width controls or redundant Vanilla/Base labels. Baseline parameter count, writers, audits and both design catalogs change together. This is static/source verification; .NET, Wine and in-game validation have NOT been performed. This paragraph supersedes older Extra Stash Gear layout and behavior descriptions below.

## 2026-10-18 — STASHES CONTROL / ELIGIBILITY PARITY

The Stashes control catalog and rendered controls are unchanged by the documented-actor filter. Existing compact layouts, Stamina Usage slider alignment and changed-value treatment remain authoritative. The source-backed stash filter only admits **803** ordinary base and **112** allowlisted DLC1 physical actors; quest/unique/clue, non-world/test and unclassified actors are withheld. No new knobs, badges, source counters, tooltip noise or per-stash selectors are authorized by this inventory change. See `docs/generators/PHYSICAL-STASH-SAFETY-AUDIT.md` for the reproducible actor classification.

## 2026-10-17 — MEDICAL QUANTITY MIN/MAX ORDER (AUTHORITATIVE)

The MEDKITS and ARMY MEDKITS Quantity dual rails now enforce **MIN <= MAX for active positive MIN**. MIN is authoritative: raising MIN past MAX immediately raises the stored MAX to the same count. Lowering MAX below an active MIN, including through drag, click, wheel, keyboard or individual reset, leaves MAX at MIN instead of reducing MIN. Apply the identical repair after loading old presets and before saving/building; do not change medical Weight/Chance or other loot. Preserve native sentinel semantics: MIN=0 means VANILLA (no explicit floor), MAX=0 means VANILLA (no explicit cap), and MAX=-1 is the true **0 items** exclusion; the exclusion remains selectable with MIN=VANILLA, but an active positive MIN raises a conflicting MAX to match. Keep both handles, card dimensions, readouts and 12 catalog IDs unchanged; do not introduce explanatory UI text. The catalog interaction and static audit must reflect this behavior.

## 2026-10-17 — MEDICAL COMPOSITION FOUR-MODE-KNOB / TWO-WAY-QUANTITY LOCK (AUTHORITATIVE)

The one **MEDICAL COMPOSITION** panel now presents **four** source-backed item knobs, not eight visible knobs: BANDAGES (beige), MEDKITS (orange), ARMY MEDKITS (blue), ANTI-RAD (purple). Each knob has a compact, directly click/hoverable **WEIGHT / CHANCE** mode selector in its own card. WEIGHT (initial view) edits its real 0–3× source Weight field; CHANCE edits its separately persisted source Chance scale (0–100% in native 5-point increments), not an invented overall stash drop rate. The two parameter IDs and values for each item remain independent, both continue through MainViewModel, presets, CFG writer and catalog and switching modes never alters the hidden source value. Normal wheel, pointer, keyboard, right-click single-source reset and source-selected highlighting apply to whichever native field is visible. No fake four-way medical odds and no redundant separate Chance knob row.

Below the knobs, **two single two-way Quantity rails**, MEDKITS and ARMY MEDKITS, replace the dot cards. In each one-line rail, the left MIN handle edits the existing native 0..6 floor (reverse direction), and the right MAX handle edits existing -1..6 cap. Show VANILLA for stored 0 and plain numeric 0 for stored MAX=-1 exclusion, then 1..6 for native integer stops; never player-facing AUTO or 0 ITEMS. The two handles are separate real hit targets on the shared rail, including drag, click, wheel, keyboard and individual right-click reset. No nested/secondary MIN/MAX slider rows. Preserve the original MaxCount writer exclusion semantics, tier/rank variation and protected-stash scope; MIN and MAX source values both persist independently.

**Layout contract (DIP):** max inner width 778; four source knob cards in one row at inner width >=670 (else two rows of two), top 53, h146, row gap 8; integrated WEIGHT/CHANCE selector inside each card at top+36. QUANTITY caption y208/365, two-way Quantity cards top y229/386 and h98, two across when wide, or second narrow card +107. Measured aggregate height = **345 wide / 607 narrow**. Existing twelve Stash Medical Composition catalog IDs and source transforms are unchanged; slider labels for the four Quantity IDs now describe the two-way visualization. Any older MEDICAL COMPOSITION "CURRENT" block below is historical and superseded by this lock. The static audit checks source family, mode/handle mapping and measured height; build/Wine/in-game testing is still necessary.

## 2026-10-17 — MEDICAL COMPOSITION: FINAL COMPACT LAYOUT, NO MISLEADING WEIGHT PREVIEW (CURRENT)

Medical Composition retains **all twelve original source-backed settings** in one panel: four medical item Weight knobs (Bandages beige, Medkits orange, Army Medkits blue, Anti-Rad purple), followed directly by the four matching independent Chance Scale knobs, followed by compact MIN/MAX Quantity cards for Medkits and Army Medkits. **Remove both Veteran/Master SmartLoot relative-selection bars entirely** and remove the `DrawStashMedicalWeightPreview` renderer: although real native Weight exists for **all four** medical items, they do not form a single common four-way pool, and the only two-item Veteran/Master SmartLoot pools are too narrow and similar to warrant a permanent chart. The absence of this chart does **not** remove, disable, normalize, or otherwise change any native Weight; each source-backed knob still writes through the same existing medical Weight/Chance and count transforms. Do not invent a replacement combined medical percentage, spawn rate or global drop probability.

**Compact layout lock:** heading y16, Weight Mix caption y37 with knob cards y53 (h146); Chance Scale caption y208/360 with knobs y224/376, two columns at narrow widths and four at wide widths; Quantity caption y391/697 and two colored MIN/MAX dot cards at y410/716 (the second narrow card is +129), each h121. Total aggregate height is **550 DIP when the host width is >=700 DIP**, otherwise **990 DIP** (rendering uses inner content width >=670 DIP for the matching four-column breakpoint). Constrain total width to 778 DIP, retain standard knob geometry (0–3x Weight, 0–100% Chance Scale in 5%-point steps) and white endpoint labels. Preserve Quantity AUTO=0, MAX 0 ITEMS=-1, native 1–6 integer stops, clickable/hoverable labels, drag, right-click reset, color-matched accents. No redundant explanatory text or Vanilla/Base emphasis on the board.

**Catalog, writer and audit:** the same 12 `Stash Medical Composition` IDs, anchor, linked VM, stored presets, CFG targeting, MaxCount exclusion, protected-stash boundaries, and chance-versus-weight independence remain unchanged. `tools/audit_stashes_mixer_ui.py` now asserts the preview is truly absent, validates all four authentic medical Weight SIDs in the source, checks coordinate/host height parity and verifies the original control-to-catalog mapping. Supersedes the earlier two-rank-preview proposal and its placement specifications in this document; older sections are historical only. Source audit is not a substitute for local .NET build and Wine rendering.

## 2026-10-17 — MEDICAL COMPOSITION: INTEGRATED QUANTITY AND TRUE WEIGHT PREVIEW (CURRENT)

All twelve original medical CFG controls now share one compact MEDICAL COMPOSITION visual aggregate. Weight Mix shows four independent source Weight multipliers (0–3×) with item colors: Bandages beige, Medkits orange, Army Medkits blue, Anti-Rad purple. A read-only Weight bar pair between Weight knobs and Chance knobs uses only real `StashMedicine_Smart` `ConsumablesParams.[0]` groups. Veteran PLAYER RANK original Medkit:ArmyMedkit weights are 5:1; Master PLAYER RANK weights are 4:1. These rank-scoped percentages reflect relative selection ONLY within their native SmartLoot groups, updated through the actual `StashBranchPreview.EffectiveSelection` and shared writer math. The Bandage and Anti-Rad entries reside in other independent source groups, so no fabricated four-way bar or physical-stash drop chance is displayed.

Chance Scale retains four independent 0–100% knobs with 5%-point steps and source-preserving 100% default. Beneath Chance, compact QUANTITY cards exist only for Medkits (orange) and Army Medkits (blue). MIN choices are AUTO / 1–6, MAX choices 0 ITEMS / AUTO / 1–6. AUTO is native 0, MAX 0 ITEMS native -1. Each dot and its numeric or AUTO/0 ITEMS label has a real click/hover hit target, with continuous integer lane drag and per-parameter right-click reset. The old duplicate AUTO readout is removed. No new quantity IDs, no artificial probabilities or rewritten source counts.

**Visual/control lock:** one MEDICAL COMPOSITION family for all twelve medical items; remove the old standalone StashMedicalQuantity family/card and re-home the four existing quantity catalog entries in `Stash Medical Composition`. Preserve their IDs, values, presets, source targeting and writer output. Same compact dial and typography as Stash Weight Mix; four/two dial columns, two/one quantity cards by width. Weight knob top 53; genuine 99-DIP source rank preview top 207/361; Chance knob top 330/482; quantity cards top 520/822 (second narrow card +129), each 121 DIP; aggregate 660/1090 DIP at host width >=700/<700. Audit synchronizes all family IDs, native source rows, UI and catalogs. No quest/unique actor changes; local .NET and Wine QA still required.

## 2026-10-17 — MEDICAL COMPOSITION: INDEPENDENT WEIGHT + CHANCE (CURRENT)

The old four item biases were not four actual drop chances: each scaled native **Weight** and native **Chance** together. **Split the fields.** Keep the original four `loot.stashMedical{Bandage,Medkit,ArmyMedkit,AntiRad}Bias` IDs and their 0–3×, 0.25× bounds for preset compatibility, but now these edit **Weight only**. Introduce four independently persisted `loot.stashMedical{Bandage,Medkit,ArmyMedkit,AntiRad}ChanceScale` IDs. These edit **Chance only**, with 0–100% in exactly **5-percentage-point steps**, represented internally as 0–1, default 100% (unchanged native source). This is **percentage of native Chance**, NOT a fabricated absolute physical-stash drop probability. For example, a source-authored 40% Chance becomes 20% at 50% scale, while an authored 100% source becomes 50%; different tier entries retain their separate original values. If no native Chance or Weight field exists, that field remains absent; both fields must not be conflated. `0×` Weight never forces independently-authored Chance to 0, nor does `0%` Chance suppress Weight. Existing explicit medical MaxCount=0 ITEMS exclusions still suppress both.

**Visual lock:** One compact medical **WEIGHT MIX** bank of four native rotary controls (0–3×) and one **CHANCE SCALE** bank of four native percentage rotary controls (0–100%, 5% increments). Both use `DrawSourceKnob` with the same geometry, hit testing, hover, white endpoints and selected-number highlighting as Weight Mix; original item colors: Bandages beige `#CDB99A`, Medkits orange `#E9914F`, Army Medkits blue `#62B8E4`, Anti-Rad purple `#AA85D9`. Four columns at wide widths, two columns at narrow widths; no redundant preview and no old `MEDICAL SOURCE CHANCE FIELDS` panel. Host height >=700 DIP 398; narrower 704. Do not label the scale as an absolute Chance or treat it as a stash-wide drop percentage. The two banks reuse their catalog control IDs, and all IDs must appear in MainViewModel, ParameterViewModel family map, aggregate family, CFG writer selectors, tests/audits, catalog and presets with 100% missing-key fallback. The changes must not affect protected actors, source-defined rank/difficulty conditions, quantities, or source-authored unrelated groups.

Legacy saved presets with the four old Bias IDs now influence **Weight only**. New ChanceScale IDs omitted by older presets default to 100% native source. Existing old preset numeric Bias values are retained without normalization; an old 0× Bias no longer suppresses independently-authored Chance. Document the behavior change rather than silently merging the two fields again. Source-audit and GitHub tree verification are not equivalent to a .NET build/Wine launch.

## 2026-10-17 — BASIC LOOT PREVIEW DIFFICULTY/RANK CLARITY (CURRENT)

The Basic display is **not** a new difficulty or loot-tier selector. The two source-native Basic consumable Weight examples are actual authored `ItemGenerator` pools: group `[7]` has `Diff=Easy,Medium` and a separate `PlayerRank=Experienced` filter; group `[1]` has `Diff=Hard`, with **no explicit** `PlayerRank` field. The app labels game difficulties as Novice (Easy), Stalker (Medium), Veteran (Hard), and Master (Stalker game enum). Only these two source examples are shown; the Master group is not part of the two sample bars. Do not infer "all ranks" for the second source row.

**Compact UI lock:** Change the global Weight-knob heading to `WEIGHT MIX · ALL TIERS`. Inside the existing 115-DIP panel, display `BASIC · LOOT EXAMPLES` and two true-source bars labeled `NOVICE / STALKER` with independent muted `RANK: EXPERIENCED` at right, and `VETERAN` on the second bar. Do not repeat raw `EASY/MEDIUM · EXPERIENCED` or `HARD` in the player UI. Keep the two bars and editable knobs separate in meaning and interaction. Increase game-facing caption, pool-legend, tier/card-label and numeric percentages slightly; adapt sizes for narrow viewports and fit within the **unchanged** 115-DIP preview panel, without adding textual explanations or stretching controls. Do not change any actual Weight/Chance transforms, input bounds, values, CFG writer, control IDs, or presets. The source-specific rank label must be protected by `tools/audit_stashes_mixer_ui.py` and both design locks. Source checks are not a replacement for local .NET/Wine QA. This section supersedes older raw source-label wording below.

## 2026-10-17 — STASH CONTENT MIX COMPACT LABELS (CURRENT)

Repeated labels are removed from Stash Content Mix: "WEIGHT APPLIES TO ALL TIERS", "BASIC POOL COMPOSITION", both "RELATIVE SELECTION" stamps, and the duplicated "NATIVE CHANCE" subtitles. The two genuine Basic source-pool captions and their real category shares remain. Standard Ammo is a read-only **WEIGHT** source indicator with no deceptive inactive slider or invented drop probability. Native Chance cards show one effective per-item Chance or min–max range (e.g. Standard Drinks 50–100% reflects different authored entries, not two slider values and not overall stash odds); repeated "V" source percentages and unlabeled source ticks are removed. The compact LOADING/CONTROL UNAVAILABLE state remains noninteractive when its live parameter is missing. All existing Chance hit targets, writer transforms, parameter IDs, presets, and native source rows are retained.

`loot.stashMixAmmo` already scales eligible ammo Weight fields, but Standard/Rare ammo-only Weight groups do not change **relative caliber selection** when every entry is uniformly multiplied. No deceptive Chance-like ammo slider was added; distinct caliber-specific Weight controls would require separate source-based design.

Responsive coordinates: Basic knobs y53 h146/300; source pools y207/361 h115; RGD-5 pair y330/484 h56; Standard y394/548 h86/146; Rare y488/702 h86/206. Chance cells h53, row pitch60; host height 588/922 at >=700/<700 DIP. Updated `tools/audit_stashes_mixer_ui.py` protects the new dimensions and no-fake-Chance contract. This supersedes the older 67-DIP/Vanilla-label descriptions below.

## 2026-10-17 — STASH CHANCE BUILD REGRESSION (CS0136)

`DrawStashChanceTier` receives a `label` argument. The missing-VM render fallback must name its temporary status string `unavailableText`, not redeclare `label` in a nested scope (C# CS0136). Keep `LOADING` / `CONTROL UNAVAILABLE` non-interactive, without synthetic Chance or hit targets; use source-native percentages only. `tools/audit_stashes_mixer_ui.py` checks this identifier and fallback call, and both UI design catalogs must stay consistent with implementation. A failed publish does not replace the previously built Windows executable; do not interpret its subsequent Wine crash as evidence that the new render fix ran. Verify a successful .NET build before the Wine launch.

## 2026-10-17 — STASHES TAB RENDER CRASH FIX

**Regression:** Clicking Stashes could throw `InvalidDataException: Missing live stash Chance control loot.mediumStashMedicalChance` from `AggregateVisualControl.DrawStashChanceTier` during WPF Arrange/OnRender. The source code previously used `P(id) ?? throw` and assumed the full `AllParameters` Window binding was already populated every time the visual family was rendered. That is not a safe render-time precondition.

**Rendering contract:** All eight tier Chance IDs remain real, catalog-exposed, bound aggregate members and CFG writer parameters, not fake readouts. When the bound ParameterViewModel cannot yet be found, the Standard/Rare card must render a compact, disabled **LOADING** or **CONTROL UNAVAILABLE** state with the actual static source Vanilla range, without creating a hit target or attempting a CFG modification. When the collection binding settles, existing WPF `OnBindingChanged`/`Loaded` `RebindParameters` restores the active source controls and the full live readout. A genuine persistent catalog mismatch is still visibly identified as unavailable instead of silently claiming the slider works. No fallback synthetic or inferred Chance is allowed.

**Static regression:** `tools/audit_stashes_mixer_ui.py` checks all eight new IDs against the embedded source catalog, family membership, ParameterViewModel mapping, and MainViewModel, plus the nonthrowing render branch. Keep this check aligned with the WPF design locks. No changes to source-native Chance math, protected actor allowlists, preset IDs, or production CFG writer.

**Validation:** Source-level and GitHub tree verification only; local .NET/Wine launch remains required. If **CONTROL UNAVAILABLE** remains after the tab fully loads, check for a stale explicit `STALKER2_TCD_PARAMETERS_PATH` catalog override and inspect the WPF `AllParameters` binding rather than treating Vanilla preview values as editable controls.

## STANDARD / RARE NATIVE CHANCE SLIDERS — CURRENT (2026-10-17)

Authoritative update (supersedes old read-only colored Standard/Rare tiles): these tier cards now contain **interactive colored Chance rails** with filled effective *per-item native CFG Chance*, a white current-value range (e.g. Standard drinks 50–100%), and an always-visible muted **V** Vanilla range plus a narrow Vanilla tick. Each category's native source row remains independent; a combined range is explicitly *not* a physical-stash drop percentage. No broad invented chance or synthetic normalization is allowed. Standard Ammo has only native Weight: it is a non-interactive **WEIGHT ONLY** rail. Rare Ammo has native Weight **and** Chance: its real Chance rows become editable, while weighted rows remain unaffected.

Eight genuinely backed new scoped parameter IDs were introduced: `loot.mediumStash{Medical,Drinks,Coupons}Chance` and `loot.expensiveStash{Ammo,Medical,Food,Drinks,Grenades}Chance`. Original authored values: Standard Medical 40–100%, Drinks 50–100%, Coupons 10%; Rare Ammo 50–100%, other Rare Chance categories 100%. Each setting scales only matching tier/ItemPrototypeSID **Chance** entries using the same `StashEffectiveState.TierField` numeric pipeline as the production CFG writer. Source rank/difficulty gates, protected quest/unique stash exclusions, non-targeted Chance rows and native Weight remain unchanged. Sliders default to neutral **1×**, with valid native Chance effect 0..100% and an exact 0.01× source resolution. The Standard Coupons 10%-native source allows a 0..10× factor so the actual authored chance can reach 100%, without falsely claiming the factor itself is a 10× stash frequency. The Rare coupon card stays bound to the **existing** `loot.expensiveStashMoneyChance` absolute-source editor, not a duplicate new ID, and honors source difficulty targeting. All original IDs persist; no default source Chance is silently overwritten. A previously saved preset missing these eight IDs must load with each missing new parameter at 1× neutral. Factory profiles gain the eight neutral entries.

**Layout:** Basic four actual mixer knobs and RGD-5 pair unchanged. Standard card y415/y569, height 100/177 DIP, in 4/2 responsive columns. Rare card y523/y754, height 100/251 DIP, in 6/2 columns. Each colored per-category rail cell is 67 DIP high, with current native percent or range, actual colored fill, Vanilla tick, and compact “V 50–100%” marker. Parent Stash Content height 637/1019 DIP at host width >=700/<700. Each rail is directly clickable/draggable using its original parameter; hover/drag and right-click reset use native aggregate interactions. Compact read-only Weight-only rail never receives an interactive hit target. The catalog, writer, presets, audits, and both UI design locks must be maintained together on `main`; .NET build and Wine/game validation remain pending until actually executed.

## STASHES — FOUR REAL BASIC WEIGHT MIXER KNOBS, 0–1× (CURRENT, 2026-10-17)

**Authoritative implementation and UI contract; this block supersedes all older Stash Content Mix six-knob / 0–3× design text below.**

CFG source audit of the **two actual Basic mixed Weight pools displayed** (`ItemGenerator.[7].PossibleItems`: Easy/Medium Experienced; `ItemGenerator.[1].PossibleItems`: Hard) proves the union of weight-bearing categories is **MEDICAL (green), FOOD (orange), DRINKS (blue), COUPONS (purple)**. Only these FOUR affect the rendered mixer distributions; draw only these four native 270° rotary knobs. The yellow **AMMO** category in Basic has a separate *ammo-only* Weight group, so scaling every entry equally does not alter its own normalized ammo-family mix. Basic **GRENADES** are authored as an independent native `Chance` entry, with zero Basic native grenade `Weight` items. Neither AMMO nor GRENADES is an editable Basic pool knob. This does **not** assert these global IDs have no effect on unrelated SmartLoot paths.

**Range and compatibility:** The four rendered knob source sliders are **0–1× in exact 0.1× steps**, with 1× unchanged, 0× zero eligible Weight in the affected branch. The maximum is 1× because these are relative choices within source groups; reducing one category raises others' relative share without inflating the authored Weight. The full six existing `loot.stashMix{Ammo,Medical,Food,Drinks,Grenades,Coupons}` IDs and writer transformations are retained for **old preset compatibility** and supported non-preview contexts. Their catalog `slider.max` is 1×, so old values above 1× are clamped when loaded into the current ViewModel. `loot.stashMixAmmo` and `loot.stashMixGrenades` explicitly have `exposeInUi=false`, are still instantiated as legacy backing sources, and do not appear as independent rows or knob controls. The **visual aggregate anchor is MEDICAL**, not the now-hidden Ammo source. The existing source-level `GlobalStashParameterIds` remains six-entry for classification/writer parity; the four-item `BasicVisibleWeightKinds={1,2,3,5}` is the audited *only rendered* set.

**Compact responsive geometry:** Four colored native dials arranged **4×1** with a 146-DIP mixer frame at inner width ≥670 DIP, or **2×2** within 300 DIP below. Existing 146-DIP knob card height, 8-DIP gap, native arc/endpoint/hover, changed-only yellow digits and 0×–1× bounds all follow the Breakable Boxes source-knob style. Mixer frame at y53. The same independently normalized source-backed Basic pool bars now start at y207/y361 (136 DIP), paired native **RGD-5 Chance** and **RGD-5 Amount** remain in one row at y351/y505 (56 DIP), Standard native read-only field cards at y415/y569 (72/116 DIP), Rare cards at y495/y693 (72/142 DIP), Rare coupon Chance at y575/y843 (56 DIP). Parent StashContentMix measured height **645/913 DIP** at host widths ≥700/<700 DIP, with at least 14 DIP clear bottom. The view remains capped at 778 DIP; no full-width inflated controls, no redundant placeholder text, no impossible 3× stop.

**Safety and parity:** Changing a global eligible native Weight is not a whole-stash drop probability. Separate `Chance` fields, non-normalized SmartLoot source groups, difficulty/rank gates and the 106 protected base special/quest/unique actors plus exact 112 DLC1 allowlist remain untouched. The existing native grenade and Rare coupon Chance controls and Basic grenade amount retain their exact IDs, source semantics, and positions. Keep `parameters.json`, ViewModel hidden instantiation and family anchor, UI renderer, audits and both design catalogs synchronized in the same `main` commit. Static audits and local .NET/Wine/gameplay verification have distinct scope; do not claim Wine acceptance without executing it.

## STASHES — BASIC BREAKABLE-BOX STYLE / RGD-5 PAIR (CURRENT, 2026-10-17)

**Current UI implementation and catalog lock; supersedes older Stash Content Mix and Stash Rewards geometry/descriptions below.** Six unchanged global native `Weight` controls (AMMO yellow, MEDICAL green, FOOD orange, DRINKS blue, GRENADES red, COUPONS purple; 0–3× with original 0.1× steps) in BASIC now use the same compact **270° colored native source knobs** as BREAKABLE BOXES, rather than horizontal tracks. Grid is **3 columns × 2 rows** at width ≥670 DIP and **2 × 3** below; the six parameters still tune all eligible regular stash tiers, not only Basic. Source knob gestures, original-value mark, changed-number emphasis and original preset IDs remain unchanged. No 6-way global drop probability.

**Breakable Boxes-style native composition:** Beneath the knobs the Basic section renders exactly two separate, real source **Weight-only** groups from the embedded `GameData/ItemGeneratorPrototypes.cfg` baseline: BASIC group `[7]` (Easy/Medium + Experienced consumables) and BASIC group `[1]` (Hard consumables). Each individually normalized multicolor bar shows genuine relative Weight shares *within that group*, with exact category legend/percentages. No cross-rank, cross-difficulty, Chance entry, whole-stash or SmartLoot normalization. Every multiplier updates both bars using the existing `StashEffectiveState.TuneSelection` numerical path shared with the emitted CFG writer. The present two groups are examples, not comprehensive stash drop odds.

**Grenades paired:** Under those pool bars, the two compact red rails **RGD-5 CHANCE** (`loot.cheapStashGrenadeChance`: native 0–100% item roll) and **RGD-5 AMOUNT** (`loot.cheapStashGrenadeQuantity`: original integer 0–4 grenades) are side-by-side on both responsive widths. Each retains native snap precision, white clickable/hoverable endpoint labels, gold modified numeric digits, independent mouse/keyboard/reset and source semantics. `loot.cheapStashGrenadeQuantity` is moved from the **StashRewardProfile** visual aggregate to **StashContentMix**; `parameters.json` group is `Stash Content`, no ID, default, writer or preset change. **STASH REWARDS** now contains only its three Basic/Standard/Rare ammo-quantity rows and measures 225 DIP, not the former fourth grenade row.

**Standard and Rare** retain the exact audited native Chance-led *read-only* category tiles. Independent **RARE COUPON CHANCE** remains a source-native rail on Rare, with original 20%/10% native difficulty semantics; do not invent global Chance or change protected actor exclusions.

**Responsive coordinates (DIP) and screenshot contract:** Basic title y37, six native knobs in an outer panel y53 of height 300 (3×2) /454 (2×3), individual knob-card height 146, gap 8; two actual Basic composition bars in a 136-DIP panel y361/y515; RGD-5 paired 56-DIP cards at y505/y659; Standard card at y569/y723 (72/116 high), Rare card at y649/y847 (72/142 high), Rare Coupon rail y729/y997, 56 high. Parent measures 799 DIP at host width ≥700 and 1067 below; all controls are capped to the original 778-DIP content width, not stretched full-screen. `docs/UI-DESIGN-LOCK.md`, `docs/VISUAL-CONTROL-SYSTEM.md`, renderer, catalog, family mapping and static checks MUST match. Build/Wine/game runtime acceptance requires separate execution; do not claim it from static assertions.

## STASHES — BASIC WEIGHT / STANDARD & RARE CHANCE-LED (CURRENT AUTHORITATIVE UI, 2026-10-17)

This section **supersedes all earlier Stash Content Mix visual descriptions below**. The physical actor allowlists, original field semantics, native RNG eligibility, six category multipliers, two real Chance controls, medical/gear controls, all 26 persisted Stashes parameter IDs and source CFG writer rules are unchanged.

**Player-facing hierarchy:** Under **STASH CONTENT MIX**, display **BASIC · WEIGHT MIX** with six independent color-coded 0–3× source Weight rails for AMMO (gold), MEDICAL (green), FOOD (orange), DRINKS (blue), GRENADES (red), COUPONS (purple). All remain editable at 0.1× increments with clickable 0×/1×/3× markers, Stamina Usage number alignment, drag, wheel, keyboard, per-control right click and family R reset. Display exactly one short **WEIGHT APPLIES TO ALL TIERS** note: the Basic-first visualization is **not** a Basic-only backend control and must never advertise a Basic-specific multiplier or erase native Chance-only entries. Retain the compact audited item descriptions within each Weight lane, but remove the duplicate long footer.

**BASIC authored exception:** One narrow **BASIC RGD-5 CHANCE** rail below the Basic mixer controls only original `loot.cheapStashGrenadeChance` (0–100%, source 10%) in its eligible native grenade branch. **STANDARD** and **RARE** then display only compact, read-only, colored **native source field-coverage tiles**, not a second editable Weight mixer, fake percent bars or global Chance sliders. Tiles say **CHANCE ONLY**, **WEIGHT**, or **WEIGHT + CHANCE** (no invented drop odds). Source-audited coverage is Standard AMMO=Weight; MEDICAL, DRINKS, COUPONS=Chance only; FOOD/GRENADES absent. Rare AMMO=Weight+Chance; MEDICAL, FOOD, DRINKS, GRENADES, COUPONS=Chance only. A native Weight presence is still shown in the Chance-led tiers even if global Weight is 0×, because the authored field exists. The separate **RARE COUPON CHANCE** narrow rail is embedded in Rare and edits only original `loot.expensiveStashMoneyChance` (source Novice/Stalker 20%, Veteran/Master 10%). The two Chance controls retain 0%/100% clickable/hoverable landmarks and original source-relative writer semantics; they never promise that a physical stash will include a reward.

**Responsive locked geometry (DIP):** content width bounded to 778; top header BASIC at y37, mixer at y53 with 262 height for inner width ≥670 or 496 below, unchanged six-lane 3×2/6×1 pitch/marker positions. Basic Chance card: y321/y555, 56 high, max 360 wide. Standard source card: y385/y620, 72/116 high. Rare card: y465/y745, 140/216 high; Rare Chance card: y535/y890, 56 high, aligned right on both widths. Source tiles appear in four/six columns on wide tier cards and two on narrow cards; no horizontal scrolling/full-width controls. Total StashContentMix measured height is **619 DIP for host ≥700**, **975 otherwise**, leaving at least 14 DIP after the lowest panel. Stash Rewards remains a separate compact 310-DIP four-row quantity/amount editor, with no duplicates of Chance controls.

**Evidence boundary:** Tier readouts are the **41 audited native ItemGenerator groups**, **not** all world SmartLoot, physical stash discovery odds, quest/scripted/direct rewards or independent selection pools merged into one probability. Full physical stash containing quest/unique/ambiguous clue rewards stays out of scope. Fail closed if source tier count or exact category field mapping changes. The embedded `parameters.json`, VisualAggregate family ownership, renderer and three Python source audits must match this lock. Local .NET/Wine visual validation and in-game RNG testing remain pending until executed.

## STASHES — SCOPED NATIVE CHANCE SUBCONTROLS (CURRENT) — 2026-10-17

**Current contract (supersedes older Stashes layout descriptions below):** Keep the six editable, compact 0–3× native Weight rails. Place exactly two **existing**, separately authored Chance edits immediately below the corresponding Grenades and Coupons lanes: **BASIC RGD-5 CHANCE** (`loot.cheapStashGrenadeChance`, original 10%) and **RARE COUPON CHANCE** (`loot.expensiveStashMoneyChance`, original 20% Novice/Stalker or 10% Veteran/Master). Two narrow native 0–100% rails show current percentages with gold changed digits only, neutral original tick, clickable/hoverable 0% and 100% endpoints; drag, wheel, arrow keys, right-click reset, family R reset use existing aggregate interaction. They are scoped CFG item-roll Chance fields, **not** a seventh global category multiplier or the probability of discovering an item in every physical stash.

**Responsive layout:** Keep six Weight lanes 3×2 or 6×1 in the existing 262/496 DIP mixer at y38. Below, the two Chance cards are side-by-side (56 DIP high, y308) when content width ≥670 DIP or stacked (y542/y603) below. Read-only three-tier source category coverage starts at y378 (244 DIP) or y672 (302 DIP). Aggregate measured height 634/986 DIP at host width ≥700/<700. Stash Rewards contains ONLY three Basic/Standard/Rare ammo amount editors and the Basic RGD-5 amount (310 DIP total, down from 398): **no duplicated Chance editor**. Six Weight lanes and their original 0×/1×/3× markers preserve Stamina Usage alignment. Both Chance edits use the already persisted `loot.*` IDs and the original source-backed writer behavior.

**Safety/parity:** Exactly 26 Stashes persisted IDs remain, no new drop chance, no global cross-group percent or rank/branch selector. Whole-actor protection excludes quest/unique/clue-bearing stashes in both base and DLC1, including their otherwise ordinary items. Maintain synchronized `parameters.json`, `ParameterViewModel` family ownership, renderer, static audits, and these authoritative UI documents in one commit. Native engine/Wine gameplay validation is pending.

## STASHES — ACTUAL TIER CONTENT / WEIGHT-CHANCE COVERAGE (CURRENT) — 2026-10-17

**Supersedes the earlier one-sample-per-tier percentage preview.** Three compact, non-interactive strips under STASH CONTENT MIX now enumerate **all ItemGenerator category groups native to that particular stash tier** (Basic/Cheap 12; Standard/Medium 10; Rare/Expensive 19) using the exact embedded `StashBranchPreviewCatalog` / original `cfg-writer-baseline.json` source, not one convenient ammo or consumable group. There are **no summed cross-group percentages**: groups with independent rank/difficulty gating, different categories, and native Weight-vs-Chance decisions cannot be normalized into truthful odds.

**Audited tier coverage at source baseline:** BASIC has AMMO (Weight); MEDICAL (Weight + Chance); FOOD (Weight + Chance); DRINKS (Weight + Chance); GRENADES (Chance only); COUPONS (Weight). STANDARD has AMMO (Weight); MEDICAL (Chance only); DRINKS (Chance only); COUPONS (Chance only). RARE has AMMO (Weight + Chance); MEDICAL, FOOD, DRINKS, GRENADES and COUPONS (Chance only). All present categories get an equal-width colored slot; this signifies **presence only**, never odds. A category with native Weight has color strength driven by its existing 0–3x global slider (showing its exact current multiplier); native Chance-only categories remain outlined, labelled CHANCE ONLY, and are never changed by global Weight. Mixed categories show `Nx + CHANCE`, including at 0x Weight. Absence means there is no corresponding item in the audited tier's ItemGenerator sources. No new six-way probability, percentage, persistent control, writer rule, or misleading claim that 0x Weight blocks Chance-only rows. Native SmartLoot and unrelated physical/direct/scripted/quest rewards cannot be assigned to one of the three ItemGenerator tiers and are **outside these bars' scope**.

**Layout and controls:** Preserve the original 6-lane color-coded input mixer, all selection/readouts/right-click/reset/keyboard, widths, and measured sizes. Preview has three labeled category-coverage strips and adaptive 6/4-wide or 2-column legends with clear per-category Weight/Chance semantics; its existing 244/302 DIP panel heights and parent heights 568 DIP (wide) / 860 DIP (narrow) remain aligned. Keep this source-backed presentation and both catalogs in lockstep with code and regression checks. Runtime validation still requires local audit/build/Wine testing.

## STASHES — THREE SOURCE-NATIVE TIER POOL BARS (CURRENT) — 2026-10-17

**One real Weight group per tier, not a synthetic global stash probability:** Directly below the existing six-lane **STASH CONTENT MIX** editor is one non-interactive **STASH POOL COMPOSITION** panel with **three distinct colored composition bars**, BASIC, STANDARD and RARE, using the same swatch/percentage grammar as Breakable Boxes **only within each particular native group**. Each bar recomputes its exact group weights using the production `StashEffectiveState.TierField` pipeline and the same bundled `cfg-writer-baseline.json` as the writer. Categories absent from that group never appear in its legend; source-present categories scaled to zero still show 0%. The row legends are read-only, with no new hit targets or persistent IDs.

**Grounded representative groups:** BASIC = `CheapStashProduction.TemplateCategories.[7]` (Consumable, Experienced, Easy/Medium; six Weight entries: Medical 2, Food 13, Drinks 1, Coupons 1.77 at 1×). STANDARD = `MediumStashAmmoProduction.TemplateCategories.[3]` (Ammo, Experienced; five Weight entries with native sum 23 at 1×). RARE = `ExpensiveStashProduction.TemplateCategories.[6]` (Ammo, Experienced; three Weight entries, sum 5 at 1×). Standard and Rare therefore legitimately display **100% Ammo** when their native ammo Weight is positive; 0× Ammo leaves their Weight bars empty and their actual Chance-based rows remain separate. These examples are **not** all ranks, groups, world SmartLoot, or chances of items appearing in a physical stash. Fail closed if the original group source fields/rank/difficulty/category drift.

**Compact geometry:** mixer remains 3×2 or 6×1, top y=38 and heights 262/496 DIP unchanged. New tier panel starts at y=312 for host ≥700 DIP or y=546 below; read-only preview height 244 DIP (outer width ≥550) or 302 DIP (narrower), with responsive one/two-line legends. Parent measured heights 568, 802, or 860 DIP for widths ≥700, 580–699, or <580 DIP. Three native source bars add zero editable dimensions; the six Weight controls and independent authored Chance controls are unchanged. Catalog/control parity and native fixtures must be checked in source audits; local .NET publish, Wine visual acceptance and in-game stash rolls remain pending.

### 2026-10-17 — Stashes SmartLoot audit guard synchronized

`tools/audit_stashes_mixer_ui.py` now verifies the **live** `StashEffectiveState.SmartSelectionFactor` classification guard (rejects unknown SmartLoot item SIDs) and delegation to `SelectionFactor(sid, selectionField)`, plus `SmartFactor`'s native `TierFactor` mapping. Its previous `var id = SmartItemBiasId(sid)` assertion referenced a removed local variable and failed despite the actual guard still existing. This is an **audit correction only**, not a change to six Weight controls, independently authored Chance, emitted CFG, drop rates, or mixer geometry. Source checks are distinct from local Python audit execution, .NET/Wine validation and in-game behavior.

## STASHES COMPACT RELATIVE WEIGHT MIXER (CURRENT) — 2026-10-17

**Authoritative Stash Content Mix UI (supersedes every older Content Mix layout in this document):** One bounded, non-stretched **six-lane Weight mixer**, using the independent native source-weight scale style of Survival > Breakable Boxes > AMMO FAMILY WEIGHTS, not the SNG/NATO normalized pool-percentage visualization. The original six editable persisted catalog IDs remain AMMO, MEDICAL, FOOD, DRINKS, GRENADES and COUPONS; each occupies one color-keyed horizontal 0–3× rail (0.1× native steps, original 1×), with separate source value and clickable 0×/1×/3× labels. Rails use the established Stamina Usage alignment, native drag, wheel, keyboard, per-lane right-click reset and family-wide R. Only changed numeric digits turn gold; original/reference markers are muted. No six circular knobs, duplicated read-only item-weight table, source counters, unsupported 100% distribution, or fabricated drop odds.

**Compact responsive geometry:** single frame at y=38, centered maximum 778 DIP wide, containing three rows × two columns for outer mixer width ≥670 DIP and six rows × one column below it. Same 78-DIP lane pitch in both, panel heights 262/496 DIP and parent measured heights 312/546 DIP for parent widths ≥700/<700 DIP. Native source category descriptions or relevant medical subtype exclusions appear inline with the associated weight rail only once. A single bottom caption says relative Weight and independent Chance; it does not imply categories share a pool or that 0× Weight disables Chance-only entries. The existing medical detail and truly authored RGD-5/Rare Coupons Chance editors stay where they are; all 26 Stashes IDs, source-native writer behavior and baseline parity remain unchanged. Static geometry and interaction contracts are updated; local .NET build, Wine screenshot acceptance and game RNG verification are pending.

## STASHES GLOBAL WEIGHT WITH NATIVE CHANCE EXCEPTIONS (CURRENT) — 2026-10-17

**Current design/behavior:** Exactly six persistent Stash Content Mix category knobs (AMMO, MEDICAL, FOOD, DRINKS, GRENADES, COUPONS) now scale **only native Weight** across all supported eligible ItemGenerator, SmartLoot and guarded direct/DLC1 sources and ranks. The knobs use **0–3× / 0.10×**, with **1× original**, **0.1–0.9× reduced relative Weight**, **1.1–3× increased relative Weight**, and **0× zero Weight entries**. A native Weight is relative *within its source group*; where all rows are one category, multiplying all nonzero weights equally may not change normalized selection frequency. In Weight-only SmartLoot pools, the shared Min/MaxSpawnChance is **not** multiplied by a positive Weight factor; all-zero Weight groups still receive source-native zero-selection/count/spawn fallback guards. No number in this UI is a fabricated whole-stash drop percentage. Source-native rank/difficulty eligibility and protected quest/scripted actors remain unaffected.

**Independent Chance:** Global Weight controls do **not** multiply, clamp, disable, or turn into Weight any Chance-only rows (including MEDICAL when its global Weight is 0×). Existing *real source-exposed* `loot.cheapStashGrenadeChance` (RGD-5) and `loot.expensiveStashMoneyChance` (rare coupon rolls) remain **independent, editable controls in Stash Rewards**; do not manufacture additional global Chance parameters or duplicate persistence/controls. Existing Medical Composition/medical quantity controls retain their genuinely item-specific native Chance and exclusion behavior. Any future relocation of those two native chance controls underneath their category knobs is a **separate UI decision**, not implicit authorisation to add new probability knobs.

**Player-facing Stash Content Mix:** six colored compact knobs on one row; beneath them the always-visible noninteractive **STASH ITEM WEIGHTS** panel continues to show audited item-kind descriptions, but now uses **ORIGINAL / REDUCED / INCREASED / WEIGHT OFF** status, with MEDICAL **PARTIAL / ADJUSTED / EXCLUDED** only for genuine subtype-specific medical overrides. `WEIGHT OFF` explicitly states **independent Chance may still select an item**; do not falsely claim 0× Weight universally excludes the category. Remove native source entry counts / ItemGen / World / W/C debug counters from the game UI. Layout bounds remain 778 DIP wide, y237 panel, 290 DIP two-column or 500 DIP single-column, measured 545/755 DIP. Catalog + implementation + writer + preview/parity tests must agree. Retain the original 26 Stashes parameter IDs and factory preset compatibility; there is no five-phase selection system in the game UI. Older 0–1× global Weight/Chance hybrid and `WHAT CAN APPEAR`/EXCLUDED-for-everything descriptions below are **historical**, superseded here. .NET build/Wine and in-game RNG remain unverified until executed.

**2026-10-17 — Responsive Stash Content Mix audit contract:** The live read-only `STASH ITEM WEIGHTS` panel starts at local y=237. At host widths ≥700 DIP (inner width ≥670 DIP), the panel is 290 DIP tall in two columns and the family measures 545 DIP; below 700 DIP, the panel is 500 DIP tall in one column and the family measures 755 DIP. The inner panel uses a 30-DIP host inset, and both layouts preserve 18 DIP below the drawn panel. `tools/audit_stashes_mixer_ui.py` verifies these paint/measure/breakpoint relationships; the former 520/665 DIP check belonged to the retired source-counter panel. This synchronizes the audit with the existing compact, read-only UI; no parameter, CFG writer, probability, or interactive control changed.

## STASHES PLAYER-FACING LOOT STATUS (CURRENT) — 2026-10-17

**The six global item-type knobs remain the only Stash Content Mix edits.** Knob values represent a multiplier applied to the original native *selection* field, NOT an overall chance to find that item in a stash. `1×` = ORIGINAL source selection, `0.1–0.9×` = REDUCED native selection (not a proportional real-world drop-frequency claim), `0×` = EXCLUDED from the mod-controlled eligible generators. The original selection can be a relative Weight or independent Chance, with no fabricated single global probability. Do not claim a positive multiplier guarantees appearance or that `0×` removes items from quest/scripted/protected sources.

**What the player sees:** each original one-row colored knob gains a short neutral `ORIGINAL`, `REDUCED`, `EXCLUDED` (or MEDICAL `PARTIAL`/`ADJUSTED`) status; beneath is one bounded always-visible read-only **WHAT CAN APPEAR** panel with six item-kind descriptions and dynamically recomputed eligibility/status. Descriptions are source-backed: AMMO supported ammunition, MEDICAL bandages/medkits/army medkits/anti-rad, FOOD bread/sausage/canned food, DRINKS water/energy drink/beer/milk/vodka, GRENADES RGD-5/F1, COUPONS native coupon bundles. MEDICAL explicitly lists affected subtypes as `EXCLUDED: ...` when medical composition or MAX=0-items settings disable them; its global knob remains independent, with no new persisted IDs. Status copy states `CAN APPEAR` or `STILL POSSIBLE` only as eligibility, never as promised physical loot. Footer explains possible is not guaranteed and `OFF` applies only to mod-controlled stashes.

**Retire all developer/source counters from player UI:** `GLOBAL SOURCE COVERAGE`, `ITEMGEN`, `WORLD`, `WEIGHT`, `CHANCE`, entry counts and W/C abbreviations; keep original 463-group/1,124-row inventories only for source validation and executable CFG parity. Panel shows two columns of three source-aligned categories when outer width ≥670 DIP (panel height 290 DIP; family measured 545 DIP for width ≥700), otherwise one column of six (panel height 500 DIP; family measured 755 DIP). Starts y237 and remains ≤778 DIP wide, with small category swatches, compact neutral typography, no extra editing dimension, no extra rank/branch/drop-rate controls. All original 26 Stashes IDs, 0–1× / 0.10× global snapping, native eligibility/quest safety, Weight/Chance writer transforms and catalog/UI synchronization are preserved. Runtime/Wine and game acceptance are not claimed. Older global-source-coverage proposals below are historical, **not current UI**.

## STASHES GLOBAL ITEM-CATEGORY SOURCE COVERAGE (CURRENT) — 2026-10-17

**One global knob per item type, never per generator branch or rank.** The six persisted Stash Content Mix controls (AMMO, MEDICAL, FOOD, DRINKS, GRENADES, COUPONS) each apply a single identical 0–1× multiplier in 0.10× increments to *all eligible matching source item SIDs*, irrespective of Basic/Standard/Rare ItemGenerator tier, SmartLoot prototype, native branch, player rank or difficulty. Supported guarded direct/DLC1 stash paths share that category mapping. Existing native rank/difficulty eligibility gates remain, as do protected actor/quest constraints; the global knob does **not** create absent items or guarantee physical spawns. Original Weight and Chance fields keep distinct native semantics. Medical detail effects remain MEDICAL-only and there is no global combined loot probability.

**Visible compact UI:** six unboxed knobs on one row, then an always-visible noninteractive **GLOBAL SOURCE COVERAGE** panel, **not** a Native Branch browser. Six category readouts each show original authored Weight/Chance item-row counts and ItemGenerator/SmartLoot counts **across every native rank/group/prototype**, with no generator, branch, rank, difficulty, prototype, group or disclosure selectors. Counts are from the audited 463 original groups / 1,124 item rows; supported guarded direct/DLC1 overrides are **not included in these inventory counts**. No normalized six-way percentages or invented drop rates. Bounded 778-DIP width, summary starts at y237; total measured family height = **520 DIP for widths ≥700 DIP**, **665 DIP narrower**. Source keys and 26 persisted Stashes IDs remain unchanged. Color/size hierarchy, white neutral copy and gold changed *digits only* follow the locked visual system. The old Native Branch UI below in historical sections is retired from the player-facing screen; its source catalog is kept for backend CFG parity only. Real .NET/Wine/gameplay acceptance remains pending.

**2026-10-17 — Static audit baseline synchronization:** Audits now follow the live rotary wheel dispatch (including its Stashes precondition), source-native numerical readouts and bounded editor geometry. Untracked local notes and legitimate C# `partial` class files are not source duplicates; Medical MAX uses the persisted -1 sentinel displayed as **0 ITEMS**. Preset builds list installed output files and keep the configured ~mods safety check. Stamina derived readouts remain neutral where no independent CFG source was changed, while direct edited values retain gold digits. These corrections do not change any gameplay value, CFG writer, preset ID or UI control; .NET/Wine verification remains necessary.

**STASH CONTENT MIX — ALWAYS-VISIBLE NATIVE DETAILS + 0–1× KNOBS (2026-10-17, authoritative):** Six compact global category knobs — AMMO, MEDICAL, FOOD, DRINKS, GRENADES, COUPONS — are independently editable from **0× to 1× in exact 0.10× steps** (11 native stops, default/original 1×). Each affects only its own eligible item category across Basic/Standard/Rare ItemGenerator and world SmartLoot, all ranks, using original **Weight OR Chance** fields rather than converting 429 native Weight groups into Chance. Weight remains relative within its own original group; Chance remains an independent source entry, clamped to [0,1]. 0× suppresses eligible matches in TCD clones, not a guaranteed world-drop outcome. This is a **reduction-only global category range**; separate item-specific Medical Composition knobs keep their original ranges. The 463-branch read-only **NATIVE BRANCH** inspector is **always visible** beneath the knob row (browser y237–657 DIP, section height 675 DIP, width at most 778 DIP); there is **no Show/Hide/Source Details button**, extra per-branch tuning axis, or separate difficulty selector. Base Preset remains the only difficulty source. Preserve 26 Stashes IDs, writer transformations, guard filters, read-only Weight/Chance previews, compact knob typography and changed-digit-only yellow. Old 0–3×/0.25× and collapsible-inspector descriptions further below are **historical**, not current contracts. Runtime .NET/Wine and in-game RNG verification remain pending.

**STASH SOURCE SAFETY UPDATE (2026-10-17):** [Expanded 5,013-edge physical source graph](generators/STASH-CONSUMER-GRAPH-2026-10-16.md) and whole-wrapper protection exclude unsafe Rostok edits. The Native Branch inspector continues to follow the top Base Preset and retains its single difficulty source, original rank/prototype navigation, compact layout and read-only preview. No parameter or UI control catalog changes.

**STASH NATIVE BRANCH — GLOBAL DIFFICULTY SYNC (2026-10-17):** [Authoritative visual/source contract](generators/STASH-PER-BRANCH-BROWSER-2026-10-16.md): the Stash Content Mix native ItemGenerator browser must derive its difficulty exclusively from the *existing top Base Preset* (`MainViewModel.SelectedReferenceDifficulty`, bound to the read-only aggregate control). Novice→Easy, Stalker→Medium, Veteran→Hard, Master→Stalker native CFG. Remove all in-browser DIFFICULTY arrows, controls, shadow state and keyboard shortcut; show only a centered RANK stepper for BASIC/STANDARD/RARE, while SMARTLOOT retains PROTOTYPE+RANK. On Base Preset change immediately refilter the group list, reset its index and redraw effective Chance/Weight/count values. Preserve the 778-DIP browser, all six existing knob layouts, group navigation, rank, rank gates, source/CFG writer, saved keys, presets and original Native Branch semantics. Local Wine visual acceptance remains pending.

**PRE-COMPILE STASHES AUDIT (2026-10-16):** Source review of all five phases found and fixed a genuine missing C# method (`StashCategoryIndex` used by both the older stash previews and Phase 4 browser), a stale Phase 4 static assertion (`TuneCount` instead of the Phase 5 `SmartCount`), and a stale Phase 3 project-audit signature (`private` instead of the actual `public MedicalDisabled`). The browser now resolves all 46 distinct authored item SIDs through the two production category mappings, including SmartLoot `Antirad`; the Phase 5 executable harness checks the same coverage. Browser hover no longer forces Arrow over an underlying knob or drops the Hand cursor on repeated motion. Phase 1 inventory (463 branches/1,124 item rows) and Phase 2 source manifests (5,013 edges, 106 protected actors, 112 approved DLC1 actors) were independently cross-counted from the GitHub source and match their documented scopes. **This is source-level remediation only: no successful .NET build, Wine execution or game test is claimed.** Latest GitHub Actions run for `ab725bb` reported failure in all 14 jobs with zero reported steps (also observed in the preceding run); treat CI as an infrastructure/runner-or-account blocker, not as passing or informative executable acceptance. Phase 4 still intentionally lacks per-physical-actor activated/blocked consumer statuses in the browser, so it is a **native source browser**, not a live world-stash consumer inspector. Phase 5 remains **not runtime accepted**.

**CURRENT 2026-10-16 — STASHES PHASE 5 CFG PARITY GATE:** [Executable source-browser → real generated-CFG acceptance](generators/STASH-PHASE-5-CFG-PARITY-AND-ACCEPTANCE-2026-10-16.md) adds comprehensive tests for 463 groups / 1,124 rows, native gates and separate Weight/Chance semantics, zero/3× category effects, difficulty-scoped coupon and grenade bonuses, mixed SmartLoot spawn rules, emitted tier/SmartLoot fields and protected actor/DLC1 boundaries. A discovered Phase 4 count-preview mismatch is fixed using `StashEffectiveState.SmartCount` in **both** SmartLoot writer and read-only browser: any 0-factor item has MinCount=MaxCount=0, not just medical items. The source count readout stays compact (unchanged counts show once; changed quantities on a second line); no source controls/IDs or native writer semantics change. **Code and tests are committed, but .NET/Wine/game acceptance has NOT run from this environment**; actual 2.0.5 gameplay RNG is not represented as a drop probability.

**PHASE 4 SOURCE-LINK COMPLETENESS (2026-10-16):** The read-only native group browser subscribes to all Stash Rewards ammo quantities, grenade Chance/Amount, Rare Coupons Chance, plus both Medical MIN/MAX values. These are cross-panel inputs only: the original 26 persisted IDs, R-family reset ownership, and all visual control layouts remain unchanged. Preview quantity edits reflect TierField count output without duplicate editors. Source audit checks this input list; .NET/Wine acceptance remains pending.

**CURRENT 2026-10-16 — STASHES PHASE 4 NATIVE BRANCH BROWSER (authoritative; supersedes older fixed-sample previews):** [Compact 463-branch browser and source-truth contract](generators/STASH-PER-BRANCH-BROWSER-2026-10-16.md) replaces the six fixed cross-branch source examples below the existing Content Mix knobs with a single 778-DIP-bounded read-only native browser. BASIC / STANDARD / RARE / SMARTLOOT selector; actual DIFFICULTY and RANK gates; SmartLoot PROTOTYPE / RANK and per-native GROUP navigation. 41 ItemGenerator + 422 SmartLoot branches, 1,124 original item rows; one-group Weight shares or independent per-item Chance source fields; SmartLoot spawn endpoints use the writer's uniform-factor-only path. Browser/writer share StashEffectiveState and the existing embedded source inputs; no new persisted loot IDs, no 463 edit cards, no edits or synthetic whole-stash probabilities. Selector values remain neutral, source knob modified digits only remain yellow, original six unboxed knobs and medical controls remain as before. Content family measure is **675 DIP**, bounded browser y237–657 DIP; all other Stashes families unchanged. This supersedes historical descriptions of the fixed NATIVE SOURCE POOLS + SOURCE CHANCE examples still recorded for source provenance below. Actor eligibility is only conditional per Phase 2; emitted CFG/Wine/in-game acceptance remain unverified. Static gate: `python tools/audit_stashes_mixer_ui.py`.

**CURRENT 2026-10-16 — STASHES PHASE 3 SHARED EFFECTIVE CFG:** [Phase 3 shared effective CFG calculator](generators/STASH-EFFECTIVE-CFG-CALCULATION-2026-10-16.md) now records the actual shared StashEffectiveState used by Basic/Standard/Rare native-field writers, SmartLoot, and both Stashes preview example sections. The source preview now composes Basic RGD-5 bonus Chance and Rare Coupons bonus Chance with category multipliers; the Rare Coupons sample explicitly assumes EASY until Phase 4 provides rank/difficulty selection. Existing source controls and their positions are unchanged. 1:1 *numeric authored field* parity is gated by new generated-CFG LootSpecialGeneratorsContract assertions, **NOT verified until the .NET/Wine harness runs**. No claims of physical stash RNG/drop rates.

**CURRENT 2026-10-16 — STASHES PHASE 2 SOURCE CONSUMER GRAPH:** [Writer-guarded container → generator → native branch graph](generators/STASH-CONSUMER-GRAPH-2026-10-16.md) and [5,013 source evidence edges](generators/stash-consumer-generator-edges.csv) record source joins and allowed/blocked statuses. This is a **source-only audit**, not a new UI implementation and not generated-CFG or in-game probability proof. The six unboxed Content Mix knobs and current partially composed sample previews remain unchanged until Phase 3/4. Run `python tools/audit_stash_consumer_graph.py`; do not label all eligible edges ACTIVE.

**CURRENT 2026-10-16 — STASHES BRANCH MIXER ARCHITECTURE (PHASE 1 ONLY):** Generator-branch inventory and locked implementation order are recorded in [Stashes generator-branch architecture](generators/STASH-GENERATOR-BRANCH-ARCHITECTURE-2026-10-16.md) and [463-source-branch inventory](generators/stash-generator-branches.csv). Source group counts: 41 ItemGenerator (19 Weight / 22 Chance) + 422 SmartLoot (410 Weight / 12 Chance). **No generator selector, shared effective-value engine, consumer-graph parity or new branch editor is implemented yet.** The currently implemented Source-Native sample previews below are partial examples, not complete CFG output parity. Preserve current controls/IDs and do not claim native source rows alone prove whole-stash drop probabilities.

## CURRENT 2026-10-16 — STASHES SOURCE-NATIVE WEIGHT/CHANCE PREVIEWS (authoritative; supersedes multiplier-share previews)

The previous six-way Stash Content Mix preview was WRONG as a loot representation: normalizing six independent category multipliers creates artificial equal 16.7% sectors at 1×. The same error applied to the former four-way Medical Composition preview. **Both fake share previews are retired.** The native ItemGenerator CFG sources do NOT define one global category pool. Individual `PossibleItems` lists can use `Weight` or `Chance`, are independently gated by tier/player rank/difficulty, and are supplemented by distinct world SmartLoot prototypes with their own group/set/spawn rules. Never normalize across these boundaries or call such a total a drop chance.

**Stash Content Mix** keeps all six unboxed, color-keyed native source knobs on one centered row, their size hierarchy, 0–1×/0.10× snap, hover/focus, Stamina Usage typography and modified-numeric-only yellow. Directly underneath, **NATIVE SOURCE POOLS** now reads the very same embedded `Data/cfg-writer-baseline.json` `cheapStashProduction.templateCategories` source as the production CFG writer, without retyping weight constants. The two strictly separate normalized bar rows are:
- **BASIC / EASY+MEDIUM / EXPERIENCED / CONSUMABLE**, exact `[7]` source group: at 1× native Food Weight 13, Medical (Bandage) 2, Drinks (Milk) 1, Coupons (MoneyCommon) 1.77, total 17.77; respectively **73.2%, 11.3%, 5.6%, 10.0%** after rounding. Zero source categories are not inserted to fabricate six-way odds.
- **BASIC / HARD / CONSUMABLE**, exact `[1]` source group: at 1× Food 13, Medical 2, Drinks 1, total 16, respectively **81.3%, 12.5%, 6.3%** rounded.
These percent shares measure *authored relative selection weights only among items inside that exact PossibleItems group*. The live calculation is `sum(max(0, original Weight × content category knob × matching medical detail knob)) / sum(group adjusted weights)`. Medkit/ArmyMedkit explicit `MAX=0 ITEMS` still suppresses matching items. All-zero totals display empty bars and 0%, not made-up fallback odds. Original `f` suffixed CFG numerics are parsed invariantly.

**SOURCE CHANCE FIELDS** (directly below those bars) shows six separate original `Chance` fields, each with its actual source-context tier and current **content/medical tuning factor only**: Rare `[1]` ammo `A918A` (1.0), Basic `[0]` Bandage (0.4), Rare `[0]` CannedFood (1.0), Basic `[0]` Vodka (0.5), Basic `[5]` GrenadeRGD5 (0.1), Rare `[11]` MoneyCommon (0.2). Display `clamp(original Chance × applicable content/medical bias, 0, 1)`, i.e. a true **edited source Chance field**, NEVER six fractions of a common pool or empirical per-stash drop percentages. Rows belong to **different native groups**, difficulty/rank gates can differ, and separate Stash Rewards special chance changes can further compose with grenades/coupons; this deliberately scoped preview labels itself **CONTENT BIAS ONLY**, not final integrated bonus output.

**Medical Composition** continues four editable native horizontal bias rows, but its old equal-fraction “relative bias” preview is replaced by **MEDICAL SOURCE CHANCE FIELDS** for actual Basic `[0]` Bandage/Medkit 0.4 and Rare `[4]` ArmyMedkit/AntiRad 1.0 source entries. Each uses the same global Medical × individual bias factors and cap-to-1 rule as the source writer, plus explicit Medkit/ArmyMedkit zero-count exclusion. They are different independent source categories, not a normalized medical-item drop distribution. Do not change Medical Quantity, Stash Rewards, Extra Stash Gear, generator writers, persistent `loot.*` IDs, reset behavior, presets, quest/DLC safety limits or 45 reserved unique stash gear entries.

**Layout:** Content knob row remains y49–225 DIP, exact-source preview starts y237 DIP, 268 DIP tall above 700 DIP and 304 DIP below; measured Content family height **520/557 DIP**. Medical source preview starts y253 DIP, height 105/141 DIP, section height **373/409 DIP**. Both cap centered width at 778 DIP, share source colors with the corresponding knob and preview, use muted read-only percent digits, and have **no preview hit targets**. Dynamic render/measure breakpoints must match. Source audit: `python tools/audit_stashes_mixer_ui.py`; local `./publish.sh`, Wine display and actual in-game sampling remain REQUIRED and are not certified by static results.


## CURRENT 2026-10-16 — STASH CONTENT MIX SINGLE-ROW COLOR-KEYED DIALS (supersedes earlier Content Mix grids)

**STASH CONTENT MIX** keeps its six source-backed 0–1× knobs and native 0.10× steps in **one centered horizontal row at all supported widths**, capped at **778 DIP**. Remove all six individual rounded/selected card bounding boxes. The row uses weighted card/hit-region widths `1.28 / 1.28 / 1.05 / 1.05 / .92 / .92` and actual dial-size factors `1.24 / 1.24 / .98 / .98 / .78 / .78`, in original category order: Ammo, Medical (large), Food, Drinks (medium), Grenades, Coupons (small). Each knob retains its title, white endpoints, exact native snap/ticks, restrained selected/hover underline, hit target, click/drag/wheel/key control, rationale focus, right-click source reset and R family reset. **Changed digits only remain yellow**; unit x and ordinary captions remain neutral white.

Apply **six distinct, consistent category hues** to the *dial arc/pointer/rivet/hover treatment* and the corresponding read-only preview's stacked-bar segment and legend swatch, with one-to-one source order: Ammo `#F4C13C` gold, Medical `#53CC9F` mint, Food `#F0934D` amber, Drinks `#67B6E7` blue, Grenades `#E96864` coral, Coupons `#B696E9` violet. Do not tint numeric changed-value typography to these category colors. Keep all six labels/percentages explicitly visible in the preview, with six legend columns at `>=700 DIP` and two rows of three narrower. The stacked preview is **only a normalized display of selected bias multipliers**, not observed stash composition or probabilistic drop output; maintain neutral preview percentages and all-zero handling, with no duplicated editable controls. The reference marker stays muted, even for color-coded dials.

**Shared draw/measure parity:** editor begins at 49 DIP with 176-DIP tall cells; read-only bias preview begins at 237 DIP with 105/130-DIP heights for wide/narrow; measured section height is **360/385 DIP**. The `StashMedicalComposition`, `StashMedicalQuantity`, `StashGear` and `StashRewardProfile` geometry and source semantics remain **unchanged**, as do 26 persistent IDs, presets, CFG writers, quest/DLC safety and reserved unique gear. Repeatable static audit: `python tools/audit_stashes_mixer_ui.py`; visual acceptance requires local publish + Wine inspection at both wide and narrow widths.

## CURRENT 2026-10-16 — STASHES MIXED CONTROLS + LIVE BIAS FEEDBACK (supersedes A+C dial-only visuals)

The user-approved Stashes layout retains all **five original visual families and all 26 persistent `loot.*` source IDs**, including two nonvisual backing values. It alters **presentation only**; existing authored stash writers, DLC1/quest exclusions, 0× suppression rules, min/max precedence, presets and source focus remain unchanged. Source-owned editors are not duplicated.

1. **STASH REWARDS** remains its centered **398-DIP** two-bank, six-source editable bar graph (three ammo tier quantities, Basic RGD-5 Chance/Amount, Rare Coupons).
2. **STASH CONTENT MIX** retains six native **0–3×, 0.25× step** knobs (Ammo, Medical, Food, Drinks, Grenades, Coupons) in bounded **3×2 / 2×3** responsive tiles. Immediately underneath is one **live read-only normalized multiplier-balance stacked bar** with one key and derived percentage per category. Calculation is `max(0, each.CurrentNumber) / sum(max(0, all six CurrentNumber))`; all-zero produces an empty 0% bar. This measures **share of chosen multipliers**, **NOT** item distribution, baseline-weight share, actual stash output or drop probability: the underlying sources do not share a single homogeneous pool.
3. **MEDICAL COMPOSITION** uses four **editable horizontal source rows** on one 0–3× ruler (Bandages, Medkits, Army Medkits, Anti-Rad), followed by a separate **live read-only four-part multiplier-balance stacked bar** with the same normalization and all-zero treatment. The four biases are independent source multipliers, not comparable stash-wide odds; general Medical bias remains separate.
4. **MEDICAL QUANTITY** uses two compact side-by-side / stacked **dot rails** for Medkits and Army Medkits. Each has independent native MIN and MAX editors. MIN stops: `AUTO(0),1..6`. MAX stops: **`0 ITEMS(-1)`**, `AUTO(0)`, `1..6`, preserving distinct persistence and explicit-zero precedence. Active mode is visible on the rail and in one compact right-aligned value; no separate redundant knobs.
5. **EXTRA STASH GEAR** uses three bounded tier cards BASIC/STANDARD/RARE, in **3/2/1 columns** by width. Each card has two native source-backed four-position rails WEAPONS/ARMOR with **OFF(0), RARE(1), MOD(2), FREQ(3)**. These are named authored frequency modes, **not percentage probabilities**. The 45 reserved unique/gear entries remain excluded.

All editable rails use existing `HitKind.Horizontal` pointer click/drag, wheel, keyboard arrows/Home/End, right-click one-source reset, and R family reset; knobs retain native `HitKind.Knob` gestures. Source focus, disabled guards, subdued reference ticks, compact max **778-DIP** layout, Stamina Usage readout alignment, and **yellow digits only for modified source values** are preserved. Derived preview percentages remain neutral-colored; accent-colored preview segments are a graphical legend, not modified source numbers. No output preview is editable.

**Measured section heights:** Content Mix 550/754 DIP (wide/narrow), Medical Composition 373 DIP, Medical Quantity 220/383 DIP, Extra Gear 220/383/546 DIP. These are matched to renderer breakpoints. Source-true static gate: `python tools/audit_stashes_mixer_ui.py`; game CFG acceptance remains `./tests/run-wine.sh LootSpecialGeneratorsContract`. **Local .NET publish, Wine visual QA and in-game outcome checks are outstanding.** This section supersedes prior A+C dial-only descriptions for UI geometry and presentation but does not rewrite the earlier source-scope/history audit.

## CURRENT 2026-10-16 — A+C STASHES MIXER (authoritative, supersedes prior graphs)

The approved visual redesign combines **A: always-visible Content Mix** and **C: focused Medical details**, on the original Stashes tab between Loot and Economy. The five unchanged source families and all **26 original persistent `loot.*` IDs** are retained, including 24 player-visible controls / two hidden backing values. All existing game writer, source meanings, preset serialization, zero-medical suppression, DLC1 filters and source selection constraints remain unchanged. The new WPF UI consists of:

1. **STASH REWARDS** (existing, unchanged): six compact native horizontal source bars in two banks at 398 DIP; tier ammo counts, Basic RGD-5 Chance and Amount, Rare Coupons. No redundant knob editor.
2. **STASH CONTENT MIX** (redesigned): six independent native 0–3× knobs in a bounded 3×2 grid (2×3 at widths below 700 DIP). Categories: Ammo / Medical / Food / Drinks / Grenades / Coupons. Each dial has its native 0.25× increments, muted source-reference tick, source-native pointer and clickable arc, centered current value with **only changed digits yellow**, white `x` unit, compact caption. On selection, the specific source appears in the existing rationale sidebar. Selecting Medical focuses its source; the Medical detail banks directly below remain visible instead of making the user hunt through modes.
3. **MEDICAL COMPOSITION** (redesigned focus detail): four compact independently editable 0–3× knob tiles for Bandages, Medkits, Army Medkits and Anti-Rad (4 columns wide / 2 below 720 DIP). Each source bias composes with global Medical; the display never claims a measured stash-level probability.
4. **MEDICAL QUANTITY** (redesigned focus detail): one compact paired **MIN/MAX** card for Medkits and another for Army Medkits. Each has two separate native knob editors, arranged as two cards across above 700 DIP and one per row below. MIN stores 0 = original source / 1–6 floor; MAX stores **-1 = explicit 0 ITEMS**, 0 = original source / 1–6 cap. `AUTO` is a neutral display name for retained original source bounds, not a new stored setting. The explicit count-zero override, selected source and distinct stored value are preserved.
5. **EXTRA STASH GEAR** (redesigned): **three tier cards BASIC/STANDARD/RARE**, with a WEAPONS and an ARMOR native four-mode dial inside each. 3 columns at 746+ DIP, 2 at 580–745 DIP, 1 below. Modes are source levels 0 OFF, 1 RARE, 2 MODERATE, 3 FREQUENT, not estimated whole-stash odds. This gear panel tunes only TCD-added generic equipment; the **45 separately authored items reserved for future randomization are not moved or modified**.

Each knob uses existing WPF `HitKind.Knob` gestures, native-step ticks, click/drag/wheel, keyboard arrows/Home/End, **right-click reset** and `R` family reset. All five families keep their individual source-binding, history and tooltip/rationale contracts. Disabled sources cannot be changed. Scroll-width bounded at 778 DIP with dynamically matched `GetDesiredHeight` measure/render breakpoints (no clipped dial rows). Hover and selected focus use thin muted/accent borders, **never giant glowing panels**. No exaggerated Vanilla/Base values, new presets, new slider cards, or full-window-width individual controls.

**Owner code:** `src/TrueCustomDifficulty/Controls/AggregateVisualControl.cs`; authoritative sources `src/TrueCustomDifficulty/Data/parameters.json`; repeatable source/static UI gate `python tools/audit_stashes_mixer_ui.py`. Existing source-true CFG acceptance still goes through `./tests/run-wine.sh LootSpecialGeneratorsContract`. UI physical appearance/scrolling and label clearance on Linux/Wine remain **not verified** until the rebuilt executable is viewed.


**CURRENT 2026-10-16 — 12 native direct medical entries covered:** Two ordinary Richter Cabin direct Medkits are already covered; the same existing medical controls now additionally tune ten canonically named Medkit/ArmyMedkit/EcoMedkit/Bandage rows in six other regular stash wrappers. Nine Hercules/PSYBlocker booster rows and lowercase `medkit` remain out of this medical source scope, and 45 weapon/gear rows are explicitly reserved for a later randomized-gear feature. [Exact 22-row consumable inventory](generators/REGULAR-STASH-DIRECT-CONSUMABLES-2026-10-16.md) · [reserved gear queue](generators/STASH-GEAR-UNIQUE-RANDOMIZATION-BACKLOG.md).

**CURRENT post-prologue Cabin MEDICAL coverage (2026-10-16):** The original 803 base regular SmartLoot actor count and the 112 DLC1 scope are unchanged. Two eligible Cabin WorldMap ItemContainers (BigSafe actor `1C2FD1C141D6DA11E518758CC1CD36AE`, SmallSafe actor `59FDC1CD4D0D094270C695A18D84373A`) each contain an additional *fixed 100% Medkit* outside ordinary Cheap and SmartLoot generation. The same MEDICAL, Medkit Bias and Medkit MIN/MAX controls now apply to these two exact direct `ItemGenerator.[1]` entries, using minimal source-native patches. No unrelated quest/blueprint/mixed reward, UI control, preset, or knob style changed. [Exact evidence and implementation](generators/CABIN-DIRECT-MEDKITS-2026-10-16.md).

**CURRENT 2026-10-16 — STASHES actor integrity:** Existing five graph families, compact layout, Stamina Usage visual alignment, gold-changed-digit semantics and all `loot.*` IDs remain identical. Whole-actor exclusion now protects 106 base WorldMap ItemContainers across **all three** Basic/Standard/Rare production ItemGenerator writers (105 old redirect entries skipped (30 direct, 75 indirect)) as well as the already scoped 803 SmartLoot base actors; the 112 approved DLC1 actors retain their separate strict gate. Mixed blueprint and named-clue source rewards are never re-pointed just to change generic loot. [Source inventory and regression](generators/BASE-STASH-PROTECTED-ACTORS-2026-10-16.md).

**CURRENT DLC1 Stashes production scope (2026-10-16):** The five existing compact Stashes graphs, 26 persistent `loot.*` sources, Stamina Usage style numeric alignment and changed-digits-only yellow are **unchanged**. Their writer now also redirects exactly 112 approved no-clue ordinary DLC1 world ItemContainers through reference-cloned regular SmartLoot sources, plus six additional safe CheapNoFresh ItemGenerator actors via a source-native 35-row clone. Other DLC1 clues, MQ06/quest/test, special/unique and mixed-item contexts remain excluded from newly-approved actors. A separate 69-row Medium DLC path defect is repaired with an active 112-actor safety gate. No new slider, knob, tab or redundant informational text. [Detailed source and regression](generators/DLC1-STASH-REGULAR-PRODUCTION-2026-10-16.md).

### 2026-10-16 — Top-left radiation mark spins during Build Difficulty

**CURRENT 2026-10-16 — stricter quest/unique safety:** The supplied 831-row ordinary stash candidate CSV is a source inventory, not the full active patch list. In addition to the 71 explicit quest/unique/blueprint exclusions, 28 more candidate actors with named `ClueVariableSID` values are now withheld. Only **803** actors with `ClueVariableSID=EmptyInherited` are eligible for SmartLoot redirection. All existing Stashes controls, graph layout, source IDs and preset values remain unchanged; no vanilla SmartLoot root is globally edited.


**CURRENT 2026-10-16 — active SmartLoot source contract:** The five existing compact Stashes visual families are unchanged. Their source actions now include TCD_ clone edits in StashPrototypes.cfg for the 13 world SmartLoot prototypes represented by 991 exact source item entries, and actor-only StashPrototypeSID redirects on 831 safe WorldMap_WP ItemContainers from the uploaded CFG dump. All 71 blueprint/unique/quest-linked actor references remain unaffected; NPC corpse and destructible loot remain out of this domain. MEDICAL 0x suppresses both selection and counts in these source entries; original per-tier ItemGenerator behavior is retained. Native control layouts, current-value gold semantics and v1 profiles unchanged. In-game result and WPF build not confirmed. [Evidence](generators/SMARTLOOT-PRODUCTION-EXTENSION-2026-10-16.md).


**CURRENT 2026-10-16 — MEDICAL 0x generated-CFG fail-safe:** In TCD regular Basic/Standard/Rare production stash clones, disabling general MEDICAL or an individual Bandage/Medkit/ArmyMedkit/AntiRad bias now sets both selection Chance/Weight and the item MinCount/MaxCount to 0; EcoMedkit follows general MEDICAL. VANILLA count bounds never override an explicit 0x exclusion. The UI source graph is unchanged. Existing populated, quest/scripted/CNPP/unredirected and third-party stash generators are outside this claim. Runtime game effect is not yet verified. Generator-output regression is enforced by LootSpecialGeneratorsContract and audit_stash_content_gear.py.


**VANILLA / zero conflict:** Native **VANILLA** retains the game's individual Medkit/ArmyMedkit bounds and is stored as MAX=0. The separate visual MAX `0 ITEMS` value is stored as -1. If MIN FLOOR=1 (or 2–6) and MAX CAP=0 ITEMS, the explicit zero overrides the minimum: writer sets both count fields to 0 and the matching selection Chance/Weight to 0. Positive MAX caps retain their ordinary cap-over-floor rule. This affects only eligible TCD regular stash generators, not scripted rewards or other medical items; in-game validation remains required.


## CURRENT 2026-10-16 — STASHES GRAPH-ONLY NATIVE VISUAL CONTRACT

Stashes has five independent edit graphs, no ordinary slider cards. DrawStashNumericReadout must give the same right-aligned value lane in Rewards/Content/Medical Composition and color only changed number glyphs, not x/%/ITEMS suffixes. The medical dot plot likewise colors only the 0 or count number.  StashRewardProfile is the 398-DIP two-section six-row source-true bar chart (3 ammo tiers, RGD-5 chance, RGD-5 amount, Rare coupon chance); StashContentMix is the existing 376-DIP six-row shared-scale bias bar graph; StashMedicalComposition is the existing 304-DIP four-row bias bar graph; StashMedicalQuantity is the new 290-DIP two-row/two-column dot graph; StashGear is the existing 370-DIP 3x2 four-mode dot plot.

The new MEDKIT MAX CAP and ARMY MEDKIT MAX CAP dot axes distinguish 0 ITEMS at stored -1 from VANILLA at stored 0. MIN axes retain VANILLA/1..6. Selection of zero writes native zero MinCount/MaxCount and also zero Chance/Weight on the corresponding Medkit/ArmyMedkit entry in TCD regular stash clones. It does not affect scripted/unrouted rewards. Click/drag of each plotted row/point uses AddHorizontalTarget with source VM and native step; arrows, Home/End, group R and per-input right-click reset stay available. Text and changed numeric readouts follow the Stamina Usage layout. Reference lines are muted, no highlighted Vanilla/Base. Stash Rewards contains no DrawSourceKnob and no DrawHorizontalTrackCard; Medkit Quantity contains no DrawCompactTrack. Existing stable loot.* preset IDs and writer paths are unchanged.


## CURRENT 2026-10-16 — STASHES NAVIGATION AND COMPACT VISUAL CONTRACT

Stashes is a first-class grouped tab immediately after Loot, before Economy, using existing WPF TabControl and existing five compact aggregate boards. No chart doubles as a new parameter: the 26 stable loot.* sources retain 24 visible controls and two hidden backing values. The sources stay in StashRewardProfile (6), StashContentMix (6), StashMedicalComposition (4), StashMedicalQuantity (4), StashGear (6). Reuse original renderers, widths, input mechanics, shared readout placement and source-specific preset/CFG routing.

Preserve the 382/465-DIP stash reward control, 376-DIP stash content chart, 304-DIP medical composition, 257-DIP min/cap board and 370-DIP gear dot plot; none should unnecessarily fill an entire window. Yellow only on actually modified numeric values; native Vanilla/Base markers stay subdued, source titles and unmodified secondary numbers remain neutral. Do not repeat separate slider cards for aggregate members or show invented total stash probabilities. Loot still displays breakable crates and independent world/NPC/mutant loot controls. Older dated instructions about placing stash visuals inside Loot are superseded ONLY for navigation.

The alternate streamlined design in STASHES-TAB-AND-REDESIGN-PROPOSAL.md is PROPOSED ONLY, not implemented and not authoritative until approved; this migration strictly changes source tab membership, not visual controls or data.


## CURRENT 2026-10-16 — Medical stash charts and source-native stack bounds

In Loot, keep `StashContentMix` (six-row shared-scale graph) and `StashGear` (Basic/Standard/Rare × Weapon/Armor dot plot) unchanged; insert the following independently wired visual families with compact top/bottom typography:
- **`StashMedicalComposition`** — anchor `loot.stashMedicalBandageBias` and backing members `loot.stashMedical{Medkit,ArmyMedkit,AntiRad}Bias`; 304-DIP four-bar shared 0x..3x axis with muted 1x reference. Individual 0.25x native snap. This graph is *not* a 0–100% inventory simulation. All four are independently selectable source-backed `Weight`/`Chance` multipliers.
- **`StashMedicalQuantity`** — anchor `loot.stashMedkitMinCount` and backing members `loot.stashMedkitMaxCount`, `loot.stashArmyMedkitMinCount`, `loot.stashArmyMedkitMaxCount`; 257-DIP two-row/two-column native tracks, clearly labeled MEDKITS / ARMY MEDKITS × MIN FLOOR / MAX CAP. Numeric 0 is visibly `VANILLA` and means retain original source `MinCount`/`MaxCount`; 1..6 are floors/caps. If both are enabled and conflict, MAX CAP wins. Clicking one slider modifies only its one persistent ID.
Both use source-based `CurrentNumber`, `AddHorizontalTarget` and the existing reset/preset/modified-color contracts; no duplicate standalone row for visual members, no golden vanilla labels, no unnecessary full-width individual slider cards. Source/writer details and manual QA are in [STASH-MEDICAL-COMPOSITION.md](STASH-MEDICAL-COMPOSITION.md).


## 2026-10-16 — Stash content / gear visual family lock (CURRENT)

Implement two distinct centered chart boards in Loot immediately after STASH REWARDS:
- `StashContentMix` / anchor `loot.stashMixAmmo`: **376-DIP, six-row shared-axis horizontal bar chart**, sources `loot.stashMix{Ammo,Medical,Food,Drinks,Grenades,Coupons}`, native 0–3x / 0.25x. One labelled 0x/1x/2x/3x axis spans the six rows, with a neutral reference guide and individually draggable/clickable series.
- `StashGear` / anchor `loot.stashGearCheapWeapon`: **370-DIP, 3×2 discrete dot plot**, rows BASIC/STANDARD/RARE and columns WEAPONS/ARMOR, sources `loot.stashGear{Cheap,Medium,Expensive}{Weapon,Armor}`, native 0 OFF / 1 RARE / 2 MODERATE / 3 FREQUENT stops. Two common labelled axes underneath its columns; six separate active markers and readouts.

Both graphs have maximum plot bank width 785 DIP, no nested six-card layout and no redundant labels. Current values and edited parameters are still independent. Only changed numeric readouts turn gold; reference lines and category/mode names remain neutral. `AddHorizontalTarget` on every bar or cell provides existing hover, pointer click/drag and precise native snapping; arrow/Home/End and R/right-click reset still work. The `Weight` and `Chance` multipliers and gear modes are **source settings**, not normalized loot shares or actual probabilities of finding an item in a stash.

Both are production-only generator editors, structurally independent from the existing `StashRewardProfile` ammo/bonus family, but sharing one actual clone writer per tier. No promised whole-stash probability or imaginary gameplay formula. See [STASH-CONTENT-GEAR-IMPLEMENTATION.md](STASH-CONTENT-GEAR-IMPLEMENTATION.md) for exact source/weight/chance/rank and release acceptance.


The existing **38-DIP top-left radiation mark** retains its original three 120°-spaced yellow blades, center dot, size, spacing and palette. Follow the connected Localization Workbench's `UI/StalkerTheme.cs` `StalkerBrandMark.Spinning` behavior: **clockwise +10° per ~33ms (~300°/second)** while the application is busy, **stationary at 0° when idle**. In TrueCustomDifficulty, the original 34×34 Canvas uses a WPF `RotateTransform` centered at (17,17) with a linear, repeating **0→360° / 1.2-second** storyboard. A `DataTrigger` bound to the existing read-only `MainViewModel.IsBuilding` begins the animation after a real build begins and a matching `StopStoryboard` resets the icon when the build completes or fails. The already asynchronous repak/retoc pipeline keeps the animation responsive; no UI timer, artificial progress estimation, non-build spinning, profile/CFG alteration or new UI control appears. Error dialogs are displayed only after `IsBuilding=False`, so the icon must not keep spinning behind the dialog.

Regression: `python tools/audit_build_progress_contract.py` checks icon shape and geometry, exact 300deg/s equivalent speed, build-only trigger, exit reset and unchanged OneWay progress bar binding. **Manual Wine QA still required:** icon stationary at startup, spinning throughout ~10-second CFG/repak/retoc/install build, smooth animation without white background, returning to the same idle orientation on success **and** on failure/no-op/vanilla build; the default WPF title-bar border and other controls must remain unchanged. Source static acceptance never substitutes for Wine visual confirmation.

### 2026-10-16 — Wine build-time white background regression

Observed in a real Wine build: the normal dark instrument grid and window background intermittently became **white** while `Build Difficulty` showed `WRITING CFG`, returning to normal after the operation. The 2026-10-16 build progress implementation disabled entire WPF `Grid` and `TabControl` subtrees through inherited `IsEnabled=False`, which can cause disabled control template re-rendering/invalidations on Wine. Preserve the normal dark painting by switching editor and footer interaction locks to `IsHitTestVisible="{Binding IsBuildIdle}"`. This keeps visuals enabled and unchanged, blocks mouse interactions, and avoids disabled visual states. A `MainWindow`-level `PreviewKeyDown` / `PreviewTextInput` guard blocks keyboard edits while `IsBuilding` is true. `BuildCommand` still refuses a concurrent invocation, Settings still checks `IsBuilding`, and window closing remains blocked until the atomic build/install finishes. The real async writer, repak/retoc phases, output, progress milestones and dialog semantics remain unchanged.

Regression: `python tools/audit_build_progress_contract.py` now asserts the correct build input lock, absence of inherited disabled styling, and keyboard guards. **Wine QA pending:** launch, build a real modified preset, ensure the original dark grid remains throughout WRITING CFG / PACKING PAK / BUILDING IOSTORE / INSTALLING, verify clicks, keys and preset selection cannot change values while busy, test the failed-tool and vanilla build paths. A static PASS cannot establish that Wine's renderer is fixed.

### 2026-10-16 — Build progress WPF startup crash regression

An actual Wine startup on the first progress-rail revision threw `InvalidOperationException: A TwoWay or OneWayToSource binding cannot work on the read-only property 'BuildProgressStep'`. This was a **WPF binding defect**, not a Vulkan/RADV, Wine keyboard-layout or packaging problem. WPF `ProgressBar.Value` defaults to `TwoWay` binding; `MainViewModel.BuildProgressStep` is deliberately public-get/private-set. Bind `Value="{Binding BuildProgressStep, Mode=OneWay}"` explicitly. Never expose a public setter merely to silence this error: the build pipeline is the only progress author. `tools/audit_build_progress_contract.py` now rejects any regression to the default binding mode. The failure occurred during window construction, before the user could start a build. Re-publish and check actual application startup under Wine **before** rechecking stage animation, final pack/install or error paths; an unexecuted source audit is not a Wine PASS.

### 2026-10-16 — Build Difficulty: LocalizationWorkbench-inspired compact activity rail

The bottom command bar now has **one compact, bounded live build-progress rail** in the available gap **between Settings on the left and the profile selector/action buttons on the right**. **Collapsed when idle** (no reserved blank space); visible only from the start of actual asynchronous CFG/package work through final install/uninstall. It reuses the matching LocalizationWorkbench `UI/StalkerTheme.cs:StalkerProgressBar` rendering cues: flat 8-DIP graphite track, 1-DIP muted #3B4038 outline, 6-DIP warm-yellow #FFD438 to #F0C419 gradient fill, and a restrained live pulse. A small muted current-stage caption sits above the track. No full-width band, permanent status banner, numeric timer, or fabricated per-process percentage.

The six **completed-stage** values (0..6) are deliberately coarse: 0 **WRITING CFG**; 1 **PACKING PAK**; 2 **BUILDING IOSTORE**; 3 **VERIFYING PACKAGE**; 4 **PUBLISHING OUTPUT**; 5 **INSTALLING**; 6 **COMPLETE**. The no-mod case skips packing, reports **CLEARING OUTPUT**, then **INSTALLING** and remains subject to the same failure/error behavior. Because repak/retoc do not expose reliable granular percent, the bar never claims a stopwatch-derived completion fraction. Long-running packing shows a subtly pulsing current stage until the next actual milestone.

The build operation runs off the WPF dispatcher using `Task.Run` with `Progress<BuildProgressUpdate>` marshalled onto the dispatcher; editing, preset selection and Settings are disabled during the operation. Concurrent builds and closing mid-packaging are prevented. The rail collapses before the outcome dialog on both success and failure. The original `ModBuildService` packaging, validation, atomic Output replacement, `ModDeploymentService` atomic install, and vanilla/uninstall semantics remain unchanged. No CFG source, source ID, slider or gameplay mapping was modified.

**Verification:** `python tools/audit_build_progress_contract.py` (also in CI and pre-release static suite) checks XAML/footer placement, state binding, milestones and no fake percentage. **Manual Wine acceptance required:** start with a real modified preset and working repak/retoc; see live label changes over ~10 seconds, smoothly pulsing gold fill, no UI freezing, controls disabled, hidden immediately on completion, and existing success/error dialogs. Repeat with missing retoc/repak, a fully vanilla no-mod build, and a second-click attempt; verify no stale rail, no duplicate execution, and proper atomic install. At minimum 1024×576 and normal 1600×900 check the footer has no text clipping, shifted buttons or overlay.

### 2026-10-15 — RC diagnostic preset (NO NEW CONTROL TYPE)

`RC - CFG Signal` is an opt-in sparse v1 test profile seeded alongside (not within) the twelve factory-role snapshots. It introduces **zero** new UI control types, anchors, layout changes, parameter IDs or catalog/source disagreements: it only selects 13 existing source-backed slider values far from their Stalker references. The regular preset selector shows the entry after the factory roles, and a tester's edited diagnostic preset is preserved. See `docs/RC-CFG-SIGNAL-TEST.md` for evidence, BPatch paths and testing boundaries.

### 2026-10-15 — Effective A-Life factory-role values (CURRENT)

The existing compact A-Life human (four rank) and mutant (fourteen species) controls remain exactly as specified, including source-backed integer-effective steps, no inert multiplier stops, native reset, reference markers, and only modified effective counts highlighted. To match these controls, the twelve factory JSON profiles now store canonical selectable stops for every A-Life source. **39 stored decimal values are remapped without changing any of 216 original real rank/species `MaxCount` results.** No new controls, card expansion, visual text or change to the writer: this is factory preset data, not a UI redesign. See `docs/FACTORY-PRESETS.md` and `tools/factory_preset_alife_effective_mapping.json`.

### 2026-10-15 — A-Life integer-effective controls (CURRENT)

Human Squad Size (four ranks) and Mutant Group Size (14 species) now select **only multiplier stops that produce a distinct actual integer `MaxCount` output**. The shared `ALifeIntegerCapSteps` policy reads the embedded writer baseline, not duplicated renderer numbers; each human rank uses its own one-count source and each species compares all four player-rank counts. It preserves the writer's half-up rounding, authored zeros, native **0.25–3x / 0.05x underlying grid**, 1x neutral anchor, effective end limits and all existing parameter IDs, preset serialization and BPatch operations. A plateau such as Bloodsucker 0.95x (still 0/1/1/1) snaps to **1x**, whereas Blind Dog 0.95x (4/6/8/11) stays selectable. Keyboard arrows skip directly between count-changing stops. Drag/click/marker/preset inputs normalize through the same policy before saving, so old ineffective preset values do not reach the writer.

No extra UI text or card growth. Human bars continue displaying the effective **NPC count** above a muted multiplier; mutant cards prioritize the four effective ranked counts (larger font, gold only on changed count digits) over the now-muted small multiplier. Keep the existing 350/546 DIP boards, group/rank ordering, hit zones, right-click resets, R reset, source selection and baseline markers. The CFG writer retains its defensive rejection of any bypassed integer no-op. This source-effective interaction rule supersedes older statements that *every* 0.05x native step is selectable. In-game spawn behavior still requires separate runtime verification.

# Visual Control System

### 2026-10-15 — Factory snapshots aligned to the unchanged source control system (CURRENT)

The full 248-source × 12-profile audit updates **preset data only** (plus tests/documents), not the native UI controls, controls catalogue, bindings, zoom/font rules, slider layout, or CFG writers. Stored factory values now sit on the exact `ParameterViewModel` step and override limits, including 5pp percent chance selection and five-second expanded consumable durations. Existing compact override checkboxes and source-specific knobs stay intact; no additional redundant UI text, layout stretch, or vanilla/base value emphasis is introduced. Explicit source-specific profile decisions and runtime-validation notes are in `tools/factory_preset_full_source_audit.json` and `docs/FACTORY-PROFILE-FULL-AUDIT-2026-10-15.md`.

### 2026-10-15 — Factory consumable override snapshot, no UI redesign (CURRENT)

Factory profiles explicitly persist the **existing** `drinkDurationOverride` root mode, enabling drink durations up to 270s and Vinca/Hercules/Psi Block durations up to 900s; Field Medic additionally uses the separate Medical Items override. These are saved role snapshots and independent native CFG-backed values, **not new UI controls or synthetic CFG parameters**. Preserve both compact override checkboxes, shared cap/step/parent-child logic, native interaction, existing typography, knob and slider positions, modified-number highlighting and no full-width/redundant UI labels. Match `tools/factory_preset_consumable_balance.json` without redesigning these controls.

### 2026-10-15 — Unified Hunger and Fatigue profile footer typography (CURRENT)

In **Survival → Hunger → HUNGER SURVIVAL PROFILE** and **Survival → Fatigue → FATIGUE COMBAT PROFILE**, all LOW/MEDIUM/SEVERE stage-footer captions share **10.8 DIP Segoe UI SemiBold** through `VisualControlTypography.SurvivalStageSummary`. This increases/equalizes threshold PTS and AFTER-onset headlines, Hunger STAMINA RECOVERY loss and Fatigue AIM TIME / RELOAD TIME penalties, retiring older 9.0–10.1 DIP local sizes. Numeric highlighting still follows the original source/derived semantics and applies its unchanged +1.2 DIP ONLY to highlighted numbers; labels and units remain neutral.

Keep the exact compact **344-DIP Hunger** and **365-DIP Fatigue** frames, each with three equal clipped footer cells. At normal widths display a combined stage/PTS/AFTER headline only if its *measured* larger text fits; otherwise wrap into threshold and AFTER rows. On narrow Hunger cells measure the stamina-recovery loss and split to **`-N% STAMINA`** / **`RECOVERY`** when needed, fitting up to four lines in the existing **69-DIP** footer at +7/+25/+44/+60 DIP. Fatigue preserves its own **93-DIP** footer and separate AIM and RELOAD rows. Never reduce font size for narrow panels, enlarge charts/control widths, duplicate information, touch mouse/keyboard/reset hit maps, alter thresholds, colors, gold reference policy, CFG writer or presets. Local wide/narrow Wine screenshot acceptance remains pending.

### 2026-10-15 — Water stamina-cap typography and signed cost (CURRENT)

In **Survival → Consumable Effects → WATER**, make these display-only refinements to the same compact, centered three-knob bank:

- Enlarge the read-only derived **stamina cap** heading: neutral text **11.2 DIP SemiBold** (was 9.2 DIP), dynamic numeric capacity **13.0 DIP Bold**, only modified numeric digits gold, aligned at **Water box Top + 4 DIP** within the existing **24-DIP header**. Keep right alignment, current/reference Max Stamina + Water bonus calculation and the current bank dimensions unchanged.
- Set **WATER STAMINA BONUS** (`survival.waterStaminaEffectStrength`, `WaterCell(2)`) **ring and pointer yellow #F0C419**, matching the middle knob. Its native `+25%` source and value range **0–50%** do not change. **WATER BONUS DURATION** (`WaterCell(0)`) and the short Water effect timeline indicator remain **green**.
- Rename the middle knob (`survival.waterStaminaCostReduction`, `WaterCell(1)`) from WATER COST CUT to **STAMINA COST**. Display its negative gameplay effect directly as **`-10%`** (default, no LESS suffix), with **0%** left and **-20%** right endpoints. The zero source displays **`0%`**, never `-0%`. Keep the visual minus sign and units neutral; only numbers turn gold when changed. The positive **0–2x native scale** continues to multiply negative `WaterStaminaPerAction1.ValueMin|ValueMax`; no sign inversion or CFG writer change.
- Maintain Water three / Energy two independent source-backed mini-knobs, all layout breakpoints, key/mouse/wheel/reset, reference markers, presets, Water 30s duration slider and all other energy/medicine controls. No extra redundant controls or descriptions.

### 2026-10-15 — Water timeline cleanup and knob order (HISTORICAL; SUPERSEDED)

In **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, the main yellow 30-second Water duration slider (`survival.waterEffectDuration`) is once again named simply **WATER**, with the same compact single-line label as the other drinks. The section heading supplies the duration unit. Do not modify its original `WaterStaminaPerAction1.Duration` target, CFG output or edit mechanics.

- Remove the redundant **thin yellow line directly below the main WATER slider** (previous `DrawDrinkEffectLine` on the parent parameter at Y+14 DIP). That colored underline was a duplicate representation of the main 30-second source, not an independent slider. Retain the yellow editable rail and handle, seconds, reference marker, and complete hit area. Preserve the independent **green Water bonus 5s** stripe/marker and both **blue Energy 5s/15s** stripes/markers within the main timeline; do not remove their controls or sources.
- Inside the existing compact **WATER** group swap positions of just the two strengths: left to right **WATER BONUS DURATION** (green, `WaterCell(0)`), **WATER COST CUT** (yellow, `WaterCell(1)`) and **WATER STAMINA BONUS** (green, `WaterCell(2)`). The ENERGY DRINK group (two blue knobs) is unchanged. Their independent knob sources, colors, hit circles and native ranges move with them.
- Keep shared 3+2 responsive group geometry, medicine controls, override, native input/reset/snap logic, preset compatibility and writer mappings intact. Earlier two-line WATER COST CUT DURATION and separate yellow parent underline contracts are superseded. Update static assertions, then verify wide/narrow layouts locally in Wine.

### 2026-10-15 — Water cost-cut duration caption disambiguation (HISTORICAL; SUPERSEDED)

In **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, the yellow main 30s Water cost-cut **slider** (`survival.waterEffectDuration`) is named **WATER COST CUT DURATION**, while the separate yellow 10%-less **mini-knob** (`survival.waterStaminaCostReduction`) stays **WATER COST CUT** under the WATER group. Both affect the same native `WaterStaminaPerAction1` effect but edit independent seconds and magnitude CFG fields; never couple their values or duplicate either source.

- Render the longer slider caption in the existing **112-DIP** left timeline gutter on two compact lines: **WATER COST CUT** (10.0 DIP bold) above **DURATION** (9.0 DIP muted), with the same **23-DIP row spacing**, source handle, seconds axis, chart height and hit rectangle. The mini-knob stays compact in the existing Water 3 + Energy 2 grouped boxes; do not widen the chart or add explanatory filler.
- Preserve yellow Water cost-cut controls, green 5s/+25% Water bonus, blue Energy duration markers, modified-value-only gold digits, original keyboard/mouse/wheel/reset interactions, native numerical steps, presets, override logic and CFG mappings. Only the main Water duration label is modified. Confirm the two-line caption visually under Wine.

### 2026-10-15 — One-row Water and Energy Drink mini-knob boxes (CURRENT)

In **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, display the five independently editable native 270° mini-knobs inside exactly **two compact drink boxes**, not five scattered cards in two rows. At effective centered bank width **≥730 DIP**, place **WATER** (three equally sized knobs) at left and **ENERGY DRINK** (two equally sized knobs) at right in the **same row**, with a 12-DIP inter-group gap and equal 128-DIP mini-knob cells. Cap the entire bank at **850 DIP** so it never stretches unnecessarily.

- The **WATER** box contains, left to right, **WATER BONUS DURATION** (native 5s; green, `survival.waterRegenDuration`), **STAMINA COST** (native -10%, 0% to -20%; yellow, `survival.waterStaminaCostReduction`) and **WATER STAMINA BONUS** (native +25%; yellow, `survival.waterStaminaEffectStrength`). The **ENERGY DRINK** box contains **NO COST DURATION** (5s, light blue, `survival.energyFullCostDuration`) and **−30% COST DURATION** (15s, dark blue, `survival.energyPartialCostDuration`). Each remains one independent CFG-backed source, dial, caption and reference marker.
- Each drink box uses **one thin border and one heading** at the top; retire the five redundant individual mini-card borders. Reuse the same compact 128-DIP knob renderer and native hit circles, exact min/max, ticks, selection and only-modified-digit gold logic. Keep the read-only **`<number> stamina cap`** projection in WATER's heading with the 11.2-DIP neutral unit and 13.0-DIP bold number (gold digits only when changed); avoid repeating the knob's +25% amount.
- On narrow layouts, stack the **two complete boxes** (Water three across, Energy two across), with the Energy box centered and capped at 480 DIP. Use a common 24-DIP group header, **160-DIP group height**, 12-DIP gap and shared `ConsumableTimelineHeight(width)` measurement: **472 DIP inline, 644 DIP stacked**. Keep the controls legible; do not force five tiny knobs across narrow windows.
- Preserve the five primary seconds timeline sliders, including yellow WATER (30s) and Energy Drink regeneration (45s), three medicine timelines, three full-size consumable knobs, three medicine knobs, source identities/colors, override limits, full keyboard/mouse/wheel/right-click/group reset, preset persistence, CFG targets and native numerical limits. The change is presentation-only. Validate screenshot under local Wine after publish.

### 2026-10-15 — Yellow Water cost-cut duration/strength pairing (HISTORICAL; SUPERSEDED)

In **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, rename the main **WATER** timeline lane **WATER COST CUT**, matching its native `WaterStaminaPerAction1` effect and existing **WATER COST CUT** knob. The panel heading already provides the seconds/duration context, so the lane caption needs no extra `DURATION` suffix. The main lane controls `survival.waterEffectDuration` (native **30s**, −10% SPDrain effect duration); its corresponding mini-knob `survival.waterStaminaCostReduction` controls the **independent 10% LESS magnitude**. These are **different** writer targets, never the same editor or coupled values.

- Use the stable UI **yellow `#F0C419`** for the Water cost-cut lane's active fill, handle, independent 30s underline and matching cost-cut mini-knob ring/pointer. The source's modified-number gold rule remains unchanged; neutral headings, unchanged numbers and reference markers do not turn yellow. Do not enlarge the lane, label gutter, controls, target geometry or duration board.
- The separate `WaterStamina2` effect keeps **green**: **WATER BONUS DURATION** edits its native **5s** duration (`survival.waterRegenDuration`), and **WATER STAMINA BONUS** edits its **+25%** magnitude (`survival.waterStaminaEffectStrength`). Preserve all three pairwise-independent Water parameters.
- The **ENERGY DRINK** primary lane edits **45s stamina-regeneration duration** via `survival.energyDrinkEffectDuration` (both `EnergeticStamina` and `EnergeticLimitedStamina`), while the separate top **ENERGY DRINK REGEN** knob edits normal Energy's regeneration magnitude. The existing **NO COST DURATION** (5s, −100% SPDrain) and **−30% COST DURATION** (15s) source-native mini-knobs remain independently editable with light/deep blue colors. This change does not recolor Energy.
- Preserve all IDs, exact CFG writer paths, value units/ranges/steps, child caps, override semantics, presets, mouse/keyboard/reset, compact layout and source audits. Change only visual identification and the misleading Water parent caption.

### 2026-10-15 — Five color-linked mini-knobs for Water and Energy effects (HISTORICAL; SUPERSEDED)

**Survival → Consumable Effects / EFFECT DURATION / SECONDS** uses **five compact source-native 270° mini-knobs** instead of the five small horizontal editor bars in the screenshot. Group them in **two centered rows** inside the existing bounded duration panel: first row = **WATER BONUS DURATION** (`survival.waterRegenDuration`, 5s vanilla, bright green), **NO COST DURATION** (`survival.energyFullCostDuration`, 5s vanilla, light blue), **−30% COST DURATION** (`survival.energyPartialCostDuration`, 15s vanilla, deep blue); second row = **WATER STAMINA BONUS** (`survival.waterStaminaEffectStrength`, +25% default, 0–50% magnitude, bright green), **WATER COST CUT** (`survival.waterStaminaCostReduction`, 10% less at default, 0–20% magnitude, UI yellow `#F0C419`). The three ordinary large knobs above (Water instant 38%, Energy instant 50%, Energy sustained regen 1x), five main duration timeline sources, and the three independent medicine knobs below are retained.

- Each of the five **mini-knobs** is a real `HitKind.Knob` 270-degree dial using existing native ParameterViewModel limits, angle mapping, wheel, keyboard, per-source reset, group reset and preset/CFG routes. Small centered physical rings (max radius **32 DIP**) and one-line captions/values/endpoint labels remain compact and legible at narrow widths. Gold appears **only on changed numeric value digits**; the ring/pointer is always its stable green or blue effect identity, with reference ticks neutral grey.
- The main duration timeline remains a **read-only temporal context for these five edits**, except its five existing independently writable parent duration sliders: **WaterStamina2's 5s child duration** is underlined **bright green**, **WaterStaminaPerAction1's 30s parent duration** gets its **own yellow** underline, **EnergeticStaminaPerAction2** gets light blue, **EnergeticStaminaPerAction1** deep blue. The mini-knobs share these exact colors, including yellow for the separate Water 30s cost-cut lane and magnitude knob. Moving a duration mini-knob updates only its matching timeline marker/underline; changing strength updates the applicable visible magnitude and **live Water buff capacity caption**, but does not falsely change effect duration.
- Actual Water effects remain distinct: `WaterStamina2` is native `Stamina` +25% (not proven `RegenStamina`) and `WaterStaminaPerAction1` is native negative `SPDrain` −10%. Their editable sources, sign, 0–2x/0.05x native ranges, separate 5s/30s authored durations, older preset migration, and all writer destinations are unchanged. Energy native −100%/−30% magnitudes are untouched; only their independently source-backed **seconds duration** editors change visual family.
- The duration panel and medicine group are measured from shared compact geometry: **128-DIP-high mini-knob rows**, 10-DIP gap, captions, underlines and responsive widths; centered group and existing chart/toggle do not stretch to the full application width. The former five miniature horizontal edit rails are retired, including their click targets; no duplicate editor or extra explanatory line.

This supersedes earlier four-/five-horizontal-slider designs and generic gold duration bar presentation. Keep code, catalog, source coverage and audit in the same GitHub `main` commit; accept layout through local .NET publish, Wine inspection and source-contract tests.

### 2026-10-15 — Independent green Water stamina bonus and cost-cut bars (HISTORICAL; SUPERSEDED)

In **Survival / Consumable Effects** keep existing **WATER STAMINA GAIN** (instant native 38%) knob, **ENERGY DRINK STAMINA GAIN** (50%) knob and **ENERGY DRINK REGEN** native multiplier knob. The former fourth **WATER STAMINA BUFF** knob was a **shared 1x control** that scaled *both* unrelated Water CFG effects; retire the visible shared knob in favor of **two independent green source-backed horizontal percentage bars**, positioned together in one centered compact row directly below the three pre-existing duration bars inside the EFFECT DURATION frame (and above the medicine knobs). The top bank has **three centered, capped knobs** instead of four; no duplicate value editor, full-width stretching, or filler caption.

- **WATER STAMINA BONUS**: original `survival.waterStaminaEffectStrength`, now edits **only** `WaterStamina2.ValueMin|ValueMax` (`scale`, raw authored `+25%`), with clear magnitude readout **0–50%**, default **+25%**, native 0–2x / 0.05x steps (display 1.25-percentage-point increments). This effect is `EEffectType::Stamina`, **not verified RegenStamina**; do not promise a health/stamina-per-second regeneration rate or confuse it with the distinct 38% instant gain. Its 5-second `survival.waterRegenDuration` stays a separately editable green duration bar.
- **WATER COST CUT**: new native-source `survival.waterStaminaCostReduction`, edits **only** `WaterStaminaPerAction1.ValueMin|ValueMax` (`scale`, authored **−10% SPDrain**), displayed as positive **0–20% LESS** per-action stamina drain (default **10% LESS**) with raw 0–2x / 0.05x steps (0.5 percentage point). The original **30-second Water duration** editor is unchanged, as are action categories and writer units.
- Both source bars preserve native drag/keyboard/wheel, individual source selection, right-click reset and group R, muted per-source reference tick, gold **only for modified value digits** and visibly **green source fill/underline/handle**, modeled on Energy Drink's two **blue** short-effect bars. The three existing Water + Energy short-duration bars retain their actual seconds and distinct green/blue underlines. The single timeline height and medicine top/total measured height move down together by one compact **92-DIP bar row**; no overlap of track or control regions.
- The CFG writer baseline retains the exact four original Water strength edit points but moves the negative `WaterStaminaPerAction1` pair to the new independently writable ID. The source catalog gains **one parameter (247 → 248)**; the Survival cohort becomes **64 IDs**, with **63 live**; 145 existing Survival edit points stay unchanged. Historical saved presets containing only the former shared Water strength map that value to **both** new independent sources on load; an explicit new cost-cut value always wins. No changes to Energy Drink/Limited Drink targets, original drink instant values, or game-executable patch logic.

This supersedes all earlier documentation requiring one shared Water multiplier or four consumable top knobs. Update source contract tests and static audit along with both mandatory UI catalogs. Local .NET/Wine appearance and in-game effect/stacking semantics require separate validation.

### 2026-10-15 — Starvation onset and Master healing 100% cap (CURRENT)

- **Master / STARVATION PENALTIES:** The `survival.starvationPenaltyDelay` knob caption is **PENALTIES START AFTER** (formerly `PENALTIES START`). Keep its exact native **0–6 seconds / 0.5-second step**, live current value, neutral endpoints, compact three-knob bank, independently editable source, right-click/reset, presets and CFG writer unchanged.
- **Master / CONSUMABLE EFFECT PENALTIES:** The three existing BANDAGE HEALING, MEDKIT HEALING and ARMY MEDKIT HEALING sliders now have actual native editor ranges **0–100%** (raw `0.00–1.00`, step `0.01`), **not 0–200%**. Edit only `health.masterBandageModifier`, `health.masterMedkitModifier` and `health.masterArmyMedkitModifier` in the canonical catalog, retaining their 25% / 71% / 82% fixed vanilla reference ticks, global parent toggle and original CFG target paths. At the right endpoint **100% equals unmodified normal healing**; there is no duplicate interior 100% guide or middle axis label. Keep the three independent source bars in the centered 680-DIP-cap / 181-DIP-high bank, original click/drag/wheel/keyboard, modified-only yellow digits, native save/load clamping and unchanged main Master section layout. No other consumable or nonmedical ranges change.

Supersedes all earlier Master Medical Healing 0–200% screenshots, catalog range notes and reference-tick positions, and the short Starvation onset caption. Audit checks actual JSON parameter limits, source vanilla values, toggle dependencies, both code paths and documentation. Local .NET/Wine and screenshot verification remain required.

### 2026-10-15 — Sprint drain percentage and regen start wording (CURRENT)

In the Stamina Usage `ActionCostsRadar` MOVEMENT board, **SPRINT** retains its native editable numeric stamina cost and live neutral `100 × cost / current Max Stamina` percentage, but the entire percentage suffix is now **`STAMINA DRAIN`**, e.g. `5.25 stamina · 5.3% STAMINA DRAIN`, with **no `PER SPRINT`**. This is a source-native coefficient/pool projection, **not** a discrete sprint activation or assumed fixed distance/time. The other five action rows retain **`PER JUMP`**, **`PER VAULT`** or **`PER SWING`**, as appropriate; those wording rules remain intact.

In **AFTER EXHAUSTION**, rename only the visible slider caption **`REGEN DELAY` → `REGEN STARTS AFTER`** in both wide and narrow responsive layouts. Leave `AFTER EXHAUSTION`, the real delay source `stamina.sprintRecoveryDelay`, seconds formatting, default/reference/tick scale, drag and reset logic untouched. Do not rename unrelated regen controls or CFG IDs.

This overrides historical `PER SPRINT` and `REGEN DELAY` examples in prior dated catalog entries. No additional explanatory UI text, card expansion, layout movement, value/cost arithmetic or presets. Static source audit enforces the exact two responsive render paths.

### 2026-10-15 — Hercules hero knob, cleaner Bleeding, shorter Stamina readouts (CURRENT)

- **Consumable Effects / HERCULES CARRY:** Treat the centered carry-bonus dial as a **hero** of the same family as centered Headshot/Starvation/Radiation dials. Use `DrawSourceKnob(... prominent: true)` (native arc radius **1.18×**, larger editable readout, raised caption) and the established **+18 DIP center-column allowance / 188-DIP center height**, leaving both Vinca and Psi at **181 DIP**. Redistribute width within the **same centered medicine bank**, never stretch its overall width. Preserve `+KG`, the in-dial read-only `WITH BUFF` total, per-number modified coloring, all native pointer areas, source IDs, durations, parent timeline, independent resets and CFG/presets.
- **Bleeding System:** Remove only the redundant `GLOBAL EFFECTS` subtitle. Expand the **visual** Bleeding Damage Profile HP/TICK vertical ruler from **0–4** to **0–6** and draw all seven integer ticks **0, 1, 2, 3, 4, 5, 6**. The renderer's shared `CurveMaximumDamage` governs both vertical display mapping and pointer-to-value conversion; the Low / Medium / Severe editor ranges now all reach **0–6 HP/tick** (0.1 steps) while preserving their source references **1 / 1.5 / 2 HP/tick**. Preserve all seven controls, x-axis threshold positions, graph frame size, read-only stage cards, color/reference logic, presets and writer.
- **Stamina Usage:** Keep the existing six contextual rows and current `cost / maxSP` percentage, but shorten suffixes to **`STAMINA DRAIN`** (Sprint), **`PER JUMP`**, **`PER VAULT`** and **`PER SWING`** for Quick Melee, Strong Melee and Buttstock. Remove `SPENT` in all on-screen labels. Source value remains the only number that becomes gold when changed; percentage and suffix stay neutral. No impact on controls' width, rails, hit testing or CFG.

These replace earlier prescriptive screenshot text where it differs. Static audit enforces all three UI edits, original gameplay limits and representative layout geometry; .NET/Wine visual acceptance remains local.

### 2026-10-15 — Repair preview and Flycatcher axis text economy (CURRENT)

Remove redundant explanatory text **without changing gameplay values or edit behavior**:

- **Economy / REPAIR PRICE BY REPUTATION** (`RepairCurve`): beneath each native reputation multiplier keep the exact existing read-only combined multiplier `baseRepairCost × reputationModifier`, displaying the number and its `x` unit only (for example `0.53x`). Remove the appended `BASE×REP` suffix. The computed value and its derived-number coloring stay intact; the chart, real reputation source, reference lines and linked base-repair dependency remain unchanged.
- **Anomalies / FLYCATCHER SLOWDOWN** (`FlycatcherSlowdown`): the live X-axis title becomes **MOVEMENT SPEED**, and the vertical Y-axis title becomes **TURN SPEED**. Both retained-speed percentages, interactive handles, axis ticks, native CFG sources and their visual coordinates stay unchanged.

This rule supersedes older catalog screenshots/prose requiring `BASE×REP` as a visible suffix or the two `REMAINING` captions. No new control, extra explanation or expansion of the compact board geometry. Static audit guards the live strings and calculation; local Wine layout still requires confirmation.

### 2026-10-15 — Slider numeral readability, mutant HP, concise anomaly layout (CURRENT)

**Shared slider typography:** Increase editable current-value numerals slightly (usually **+0.8 DIP**) in the ordinary WPF slider template, WPF MIN/MAX range values, and currently rendered hand-drawn horizontal/vertical slider families: Stamina Usage and Recovery, Mutant Health/Group/Part, Human Squad, Item Price, World Loot, Stash Ammo, Bleeding, Drunkenness, Medical and shared Aggregate native slider tracks. The narrow Stamina Usage rows grow only +0.4 DIP to protect one-line readouts. Keep slider cards compact, all original hit areas, native precision/ranges, modified-number-only gold and subdued Vanilla/Base reference markers. Do **not** enlarge every heading, graph legend, axis title or rotary knob as though it were a slider value.

**Mutant Health:** On all 14 native two-column species rows, the center multiplier is **13 DIP**; the current computed HP and the `HP` unit are **12.5 DIP Bold white**, with changed-source HP digits alone at **13.7 DIP gold**. Labels, rail positions, 58-DIP row height and 65-DIP pitch remain unchanged; no duplicate Vanilla number is introduced.

**Anomaly Damage:** Remove three redundant section strings — `ALL ANOMALIES`, `Scales damage across every anomaly`, `INDIVIDUAL DAMAGE · BARS VS VANILLA` — and replace the column header `FINAL` with **`EFFECTIVE`**, preserving `BASE` for the independently editable native CFG source. After removing the labels, raise the ten-bar bank **58 DIP** (plot **307–468** instead of 365–526; column frames start at **248**), and shrink the radar/WPF minimum height **606 → 548 DIP** with the same plot range, bars, knob, interactive targets and native calculations. Slightly increase the computed EFFECTIVE and BASE numeric values, not the global dial's independent knob fonts.

All relevant code, catalog specifications and static regression checks must match. Local .NET publish and Wine narrow/wide visual acceptance remain user-run.

### 2026-10-15 — Stamina Usage contextual spend captions (CURRENT)

In the six compact `ActionCostsRadar` / `Mode=Usage` rows, replace the generic `SPENT PER ACTION` caption with action-specific wording: **SPRINT** = `SPENT PER SPRINT`, **JUMP** = `SPENT PER JUMP`, **VAULT** = `SPENT PER VAULT`; **QUICK MELEE**, **STRONG MELEE** and **BUTTSTOCK** = `SPENT PER SWING`. These are contextual labels for the existing `cost/current maxSP × 100%` read-only projection; Sprint remains a source-native coefficient, **not** an inferred fixed duration or discrete activation count.

Preserve the single editable native stamina number (gold **only when modified**), neutral derived percentage/caption, both compact MOVEMENT/MELEE cards, reference rails, hover/drag/keyboard/right-click/group reset behavior, exact six source IDs, catalog ranges, saved presets and CFG writer. No other visual geometry or gameplay values change. Static audit must validate the six source-to-caption mappings; local .NET/Wine rendering still requires confirmation.

### 2026-10-15 — Visual parity across related controls (CURRENT)

Use source-native **control families**, not arbitrary tab-by-tab styling. Shared `VisualControlTypography.cs` defines a **12.5 DIP Bold accent board heading**, **9.3 DIP Bold axis caption**, **9.2 DIP SemiBold muted axis tick**, and **10.8 DIP Bold compact native-track/card title** where the components perform equivalent functions. Apply board headings to the 12 active `*Radar` / chart / `AggregateVisualControl` renderers, including Combat, Stamina, Survival, Anomaly, Mutant, Loot, and Economy. Health/Medical titles retain their special `HealthTypography` contract, but its title now aliases the common board-heading token. Comparable chart scales in Human Squad Size, Item Price, World Loot, Anomaly Damage, and the Fatigue chart receive shared axis labels/ticks. Comparable compact source track captions in Bleeding, Alcohol drink cards, Mutant Hit Damage, and the aggregate dropped-weapon-condition range share `CardTitle`.

Ordinary numeric sliders, choices and toggles continue to share the actual `MainWindow.xaml` parameter card/template and WPF slider/checkbox chrome, never independent copies. Both MIN/MAX lines of the two-handle range editor use `RangeTrackCaptionStyle` and `RangeTrackValueStyle`, preserving their existing muted/reference appearance, exact geometry, and yellow changed-value triggers. The `KnobTypography` and `BooleanCheckboxChrome` contracts remain independent but uniform across their families. Do not flatten purpose-specific layouts (Health/Medical multi-axes, 270-degree source knobs, Bleeding damage curve, Survival phase timeline, Radiation dial, bespoke distribution or staged bars) into the same geometry just to standardize them. Controls with semantic color axes keep their native source-backed hue.

Change only comparable typography and shared styling; **no gameplay/CFG/preset changes, no hit-box/slider binding changes, no card-width expansion, no new redundant text, no hardcoded reset differences**. `docs/CONTROL-FAMILY-VISUAL-AUDIT.md` records coverage and intentional exceptions. Static guard checks the new shared contracts. Local .NET/Wine and narrow/wide screenshot acceptance remain required.


### 2026-10-15 — White, closer MIN/MAX numbers on all rotary knobs (CURRENT)

All native 270-degree source knobs, including shared `AggregateVisualControl.DrawSourceKnob` and the independent `AnomalyDamageRadar.DrawGlobalDamageKnob`, must display both **lower minimum/maximum labels in white** (`Brushes.White`), at exactly the **same Segoe UI size as the upper caption**: `KnobTypography.EndpointSize = KnobTypography.CaptionSize` (currently **10.8 DIP**). The two lower endpoint anchors are **6 DIP closer to their knobs**, changing their position from `card.Bottom - 19.0` to `card.Bottom - KnobTypography.EndpointInsetFromBottom` with a shared inset of **25.0 DIP**. Keep the endpoints `SemiBold` and upper caption `Bold`; preserve the common native dial rendering, hero/ordinary title position, and both endpoint labels for every source.

The endpoint numbers are neutral scale limits, **never dynamically yellow**; unchanged editable center values remain neutral and modified editable center numbers retain their yellow convention. The separate lower derived readout on two-line knob centers keeps its muted-text and modified-only numeric-color contract. No knob arc/geometry, hit test, pointer, source precision, gameplay mapping, preset, CFG writer or build/deployment change. Confirm Windows/.NET compilation and Wine rendering locally.


### 2026-10-15 — Unified rotary caption and endpoint typography (CURRENT)

All actual **270-degree source knob** families, including the shared source knobs in `AggregateVisualControl` (Combat, Anomalies, Stamina, Survival, Economy, Consumables, etc.) and the separate **Global Anomaly Damage** knob in `AnomalyDamageRadar`, must use the same **Segoe UI** type sizes and weight rules: **10.8 DIP Bold** for the title directly above each knob and **10.2 DIP SemiBold** for the lower-left MIN and lower-right MAX readouts. These are controlled by `Controls/KnobTypography.cs` (`CaptionSize`, `EndpointSize`) and must not drift independently per family or hero dial. The previous titles were 10.0/10.7 DIP and lower endpoint numbers were 9.0 DIP.

Maintain existing positions: enlarged hero knobs keep their +10 DIP caption offset, ordinary knobs keep +19 DIP, and bottom limit labels stay at `card.Bottom - 19`. Preserve title wording, full center-value/secondary-value grammar, grey neutral endpoints, modified-only yellow current numbers, native 270-degree dial arcs, ticks, pointer/reference indicator, hit targets, drag/wheel/keyboard input, response layout, CFG mappings, and presets. This is strictly a readability/typography update; confirm under local Windows/.NET and Wine visual tests.


### 2026-10-15 — Secondary readouts inside two-value knobs (CURRENT)

For every source-native rotary knob that displays **two readout lines inside the dial**, keep the upper native editable value and its existing modified-only color rule untouched. The **lower read-only derived line** must always be grey/muted; turn **only its numerical digits** gold when the displayed derived value actually differs from the selected reference difficulty. Keep leading signs, `stamina`, `WITH BUFF` and all other unit/word text grey even when the number changes. Unchanged numbers must stay grey. Apply this to WATER STAMINA GAIN, ENERGY DRINK STAMINA GAIN and HERCULES CARRY, using a shared dedicated secondary-line renderer rather than changing all unrelated contextual previews.

The refill bottom number derives from refill source percent × current Max Stamina; compare against that refill source's reference percent × reference Max Stamina. The Hercules bottom total derives from current carry-weight capacity + current Hercules bonus; compare with reference carry-weight capacity + reference bonus. Thus a changed linked parameter is reflected even if the knob's own source is untouched, and a cancelled-out pair of source changes does not falsely highlight an unchanged total. This is **read-only UI styling and correct reference comparison only**: keep dial geometry, native pointer hits, selection, reset, preset data, CFG edits, current numbers, layout, typography, and Build Difficulty installation unchanged. Local .NET/Wine visual validation is still required.


### 2026-10-15 — Contextual STAMINA capitalization for headings and units (CURRENT)

Restore uppercase **STAMINA** wherever it belongs to an otherwise ALL-CAPS visible heading, card title, control caption, stage label or descriptive phrase in the native UI: examples include `CORE STAMINA`, `STAMINA USAGE`, `MAX STAMINA`, `STAMINA THRESHOLDS`, `LOW-STAMINA BOOST`, `WATER STAMINA GAIN`, `NO STAMINA COST DURATION`. This explicitly supersedes the previous blanket lowercase instruction for all-uppercase UI labels, which had resulted in inconsistent mixed-case headings.

Use lowercase `stamina` for **quantity units**, especially readouts such as `100 stamina`, `+10 stamina`, `10 stamina/s`, axes annotated with quantities, interactive numeric unit strings and prose descriptions (`STAMINA/s` is forbidden). Preserve the independently editable CFG-backed controls, reference ticks, per-source precision, visual hierarchy, native units, existing reset/preset interaction and all build/deployment semantics. The underlying `stamina.*` parameter IDs and catalog numeric values are not renamed. Update static assertions for headings and lowercase numeric readouts and confirm the Windows build/Wine visual appearance locally.


### 2026-10-15 — Lowercase stamina labels in all player-facing UI (CURRENT)

Every literal uppercase `STAMINA` appearing in the active application UI must instead be written **`stamina`**. This includes native stamina panels, titles, graph captions/axes, slider/current-value units, derived numerical readouts, consumable and exhaustion controls, tooltips and catalog-driven descriptions/rationales. `STAMINA/s` becomes `stamina/s`. Other words retain their existing casing and the existing compact typography, control dimensions, native value highlighting and non-emphasized Base/Vanilla markers. This rule supersedes earlier uppercase UI-label examples in these historical catalogs; they are preserved as historical records, not active rendering requirements.

Implement in `Controls/ActionCostsRadar.cs`, `Controls/AggregateVisualControl.cs`, `ViewModels/ParameterViewModel.cs` and active display fields in `Data/parameters.json`. Do not rename any `stamina.*` parameter IDs, CFG keys, preset fields, enums, resources, filenames or game mechanic values. Adjust static audit expectations and assert that uppercase `STAMINA` cannot return in these UI sources. No gameplay, build, Settings, presentation geometry or interactive behavior change. Local .NET build and Wine visual confirmation pending.


### 2026-10-15 — Settings: Open ~mods folder (CURRENT)

Add exactly one compact **Open ~mods folder** button in the existing Settings modal's bottom row, left-aligned opposite the existing right-aligned Cancel/Save pair. Keep the modal size, ~mods path field, Browse, Save and Cancel intact; do not introduce a large panel, extra instructions, or a permanent footer. The Open button is **visible only if a previously saved ~mods directory exists and still passes the same strict path validation used by Build Difficulty**. While the path text is edited or a new folder is browsed but not saved, hide Open to prevent opening an unsaved destination. After saving, the next Settings opening shows Open for the valid persisted folder; an unset, invalid or missing directory displays no Open button.

Clicking Open revalidates the **persisted** path and launches that actual directory with the system's default folder handler via `Process.Start` and `UseShellExecute = true` (including the Windows shell under Wine). It does not open the Paks parent folder, switch target paths, launch packing, create directories, or change the Settings state. Show a concise warning on failure without crashing the application; preserve path persistence and Build Difficulty output behavior. The button is a small ordinary WPF button, following the shared border, hover and typography resources. No gameplay/UI-control family, CFG writer, preset serialization or source value change. Confirm local .NET/Wine opening against an existing test `~mods` path.


### 2026-10-15 — Remove unused game install path/provenance metadata (CURRENT)

The `GameInstallInfo` model retains only `RootPath` and `HasDlc1`, the game-discovery information needed by production CFG/DLC-aware writers. Remove the unconsumed derived `BasePakDirectory`, `Dlc1Directory`, `ModsDirectory` properties and the unconsumed `DetectionSource` string. The `GameInstallLocatorService` enumeration now passes candidate path strings directly rather than carrying an otherwise unused `GameCandidate(Path, Source)` record and descriptive source labels. Preserve, in the same order, the `STALKER2_GAME_DIR` override, Steam manifest lookup, Steam library fallback, Wine Z: fallback, normalization/deduplication of candidates, original game-root validation and DLC1 triplet detection. This is a no-UI/no-CFG-change infrastructure cleanup. In particular, no inferred install path is allowed to bypass the user-selected `~mods` Settings destination; Build Difficulty continues to use `ModDestinationSettingsService` and `ModDeploymentService`. All active controls, preset data, source catalog and native compact geometry remain unchanged. Source audit covers these boundaries; local Windows/.NET/Wine acceptance is pending.


### 2026-10-15 — Settings CS0103 build fix (CURRENT)

The new `MainWindow.Settings_Click` error handler catches `InvalidDataException` while reporting an invalid saved `~mods` path. Add the required `using System.IO;` in `MainWindow.xaml.cs` to resolve CS0103 on `net10.0-windows`; extend the static consistency audit to protect that dependency. No changes to Settings geometry, footer layout, path persistence, Build Difficulty deployment, CFG writing, presets or native controls. Local .NET publish and Wine acceptance remain pending.


### 2026-10-15 — Footer Settings and direct ~mods difficulty installation (CURRENT)

Replace the lower-left `Modified N · Vanilla N` statistics with exactly one compact `Settings` button. It opens a restrained graphite window with an editable `~mods folder` field and `Browse`, `Save`, `Cancel`. Avoid permanently displayed folder paths, redundant explanations, extra status counters, and full-width panels. The chosen folder must exist and be named `~mods`; Save atomically persists its normalized location to portable `user-settings.json` beside the EXE. Cancel makes no change. The existing right-hand preset/reset button layout remains intact; its primary action becomes **Build Difficulty**.

Build Difficulty requires a valid saved `~mods` directory *before* packing. **No persistent application `Output/` folder participates in the build.** CFG staging plus the repak/retoc triplet live only under the OS temporary directory until validation; `ModBuildService` then calls `ModDeploymentService` while those temporary files still exist, staging and rollback-protecting the final preset-named `.pak/.utoc/.ucas` directly inside the selected `~mods`. Only root-level files with prefix `zzzzz_TrueCustomDifficulty_` and those three extensions are application-owned. Never modify any other mod. Building with no gameplay differences removes only old True Custom Difficulty triplets from the chosen `~mods`, preventing stale gameplay edits. Missing or inaccessible folders must fail with a clear error; never silently fall back to a different game folder. Native gameplay controls, preset contents, CFG writer mapping, native slider layouts, modified-only yellow values and muted Vanilla/Base references are unchanged.


### 2026-10-15 — Retire unused responsive card-width converter (CURRENT)

`ResponsiveCardWidthConverter` was only instantiated as a resource in `MainWindow.xaml`, with no consuming Binding, other XAML reference, or C# usage across all 48 application `.cs`, `.xaml` and `.csproj` files. Delete the unused converter class and its lone resource declaration. Preserve `ResponsiveParameterGridPanel` and `ResponsiveSectionGridPanel`, their geometry, grouping and responsive breakpoints. No visible control, input behavior, source/CFG mapping, preset or writer changes. WPF/Wine visual regression confirmation is still pending.

### 2026-10-15 — Shared transient status helper cleanup (CURRENT)

The internal `VisualStatusMessage` helper has no consumer of its former persistent-text property and no caller of `SetPersistent`. Remove `_persistentText`, `Text` and `SetPersistent` only. Keep its existing `ShowTransient`, `Clear`, `ClearTransient`, three-second dispatcher timer, and redraw callback behavior used by active mouse/keyboard handlers across visual families. This is a dead API removal, **not** a redesign of feedback, handle glow, controls, status displays or timing. Maintain the compact visual system, preset and CFG source behavior; local WPF/Wine confirmation remains pending.

### 2026-10-15 — Shared responsive layout metadata cleanup (CURRENT)

The central `ResponsiveParameterGridPanel.SemanticSlots` dictionary contains **visible-layout positions only**, not CFG/preset identities. Retire 19 unreachable mappings: 3 parameter IDs no longer present in `parameters.json`, 6 old Combat PSY/repeated-hit rows explicitly filtered out of normal UI, and 10 catalog-hidden backing values already owned by active visual aggregates. **Do not remove these 16 still-supported CFG parameter definitions, change writer mappings or clear saved preset values.** Preserve all remaining 104 semantic slots and current column geometry, including the visible `stamina.sprintDisableThreshold` Exhaustion anchor (catalog-hidden as a separate slider but visible as a composite control), the paired Economy dashboard anchors, and existing responsive breakpoint rules. Removing never-used dictionary entries must not change actual UI or hit behavior. Enforce current-catalog ID coverage and hidden-source/anchor distinctions in the project consistency audit; WPF/Wine runtime verification remains pending.

### 2026-10-15 — Survival dead-helper cleanup and Health no-op review (CURRENT)

The active Survival `BleedingCurveControl` uses separate CFG-backed severity/recovery controls, independently source-owned bleeding damage/threshold editors, read-only stage cards and a passive Max Health comparison. Remove only its unreachable `DrawPolyline` helper; no active drawing or hit-testing path calls it. `DrunkennessControl` retains both Beer and Vodka strength controls, progression markers, the three authored drunkness thresholds and its compact Alcohol Tolerance interface. Remove only the unused `OverDrunknessReference = 89.0` constant; this had no event source, renderer reference, editable range or CFG mapping. Keep both controls' actual values, per-source input/hover/reset semantics, native ranges, styles, dimensions, presets and CFG writer unchanged.

The Health tab was reviewed in the same pass: `CoreHealthDashboard` and `MedicalHealingRadar` expose no further independently proven dead private drawing methods, so **no Health code or UI is changed**. Do not delete active HEAL/BLEED/RAD/food inputs or the Max Health/recovery rulers. Static regression guards validate Survival removals and continued active inputs; local build/Wine acceptance remains pending.

### 2026-10-15 — Combat / Mutant Health unused renderer cleanup (CURRENT)

Keep the live two-column `MutantHealthRadar` (14 independently editable source-backed species, native 0.05–2x controls, read-only derived HP values and the separate mutant hit-damage track) exactly as approved. Remove its unused `HpToX` absolute-pool mapping and its now-orphaned `GlobalHpMaximum = 7500` constant; the obsolete `ValueToY` mapping, uncalled `DrawRightAlignedText` helper, and never-used pipe-character accent loop in `CreateText`. Also remove the unconsumed `ShowMist` flag from the internal `MutantDefinition` record and its 14 constructor calls; retain all source IDs, names and original vanilla-HP numbers. The active `ContentRect`, `ValueToX`, drawing and mouse/keyboard/reset functions stay unchanged. This removes only dead renderer metadata: do not change actual mutant health values, CFG writer/presets, 605-DIP layout, typography, hit zones, color rules or active Combat tabs. Static audit is updated; local .NET/Wine build and in-game confirmation remain pending.

### 2026-10-15 — A-Life tab, unused human ladder helper cleanup (CURRENT)

`HumanGroupSizeRadar` uses its own native source/value mapping for the four NEWBIE, EXPERIENCED, VETERAN and MASTER rank rows. Its private `ValueToX` projection function has no callers and is removed as dead UI code. Keep the four human rank controls, existing `MutantGroupSizeRadar` controls, original compact card geometry, rendered values, hover and drag behavior, keyboard stepping, individual resets, presets and CFG writer mappings fully unchanged. There is no new A-Life parameter, movement of controls, spawn/population inference or gameplay change. Project consistency audit asserts removed helper stays absent and rank/input handlers remain; local .NET/Wine acceptance is pending.

### 2026-10-15 — Anomalies tab, unused radar helpers cleanup (CURRENT)

The live `AnomalyDamageRadar` renders ten alphabetized individually editable anomaly damage rows, with source-native controls and the separate global knob. Remove only its unreferenced `ContentRect` layout helper, its now-unused `MaxContentWidth` constant, and the uncalled `Compact` string-ellipsis helper. No active code depends on these declarations. Preserve all anomaly labels (including GLASS SHARDS), exact value ranges/steps, modified-value coloring, hover/click/drag/keyboard/right-click controls, source mappings, both global and individual damage paths, all other anomaly families, presets and CFG writer. Card geometry and user-visible text remain unchanged. The consistency audit checks source retention and dead-code absence; local build/Wine confirmation remains pending.

### 2026-10-15 — Loot tab: retired mixer cleanup (CURRENT)

The `BreakableBoxYields` aggregate family has no active renderer or editable members. Its two genuine sources (`loot.destructibleAmmoQuantity` and `loot.destructibleGrenadeQuantity`) are already shown by the live `AmmoDistribution` board. Remove the empty family dispatcher, member registration and height calculation, the unreachable vertical mixer renderer chain (`DrawNumericMixerBoard`, `DrawMixerBoard`, `DrawMixerStrip`) with source lists, sizing helpers and `MixerValue`, plus their exclusively obsolete `MixerSelect` / `MixerBaseMarker` event branches and hit types. Never display a second editor for those source values.

Retain all currently visible Loot groups, including `AmmoDistribution`, `StashRewardProfile`, `NpcLootLoadout` and `WorldLootLayout`, source-native mouse and keyboard handling, right-click and family resets, the actively used shared `DrawMixerCentered` helper, original compact card geometry, data catalog, presets and CFG writer. No gameplay or visible layout changes; the project consistency audit must enforce retirement. .NET build and Wine visual test remain pending.

### 2026-10-15 — Stamina hover removal and project dead-helper cleanup, pass 6 (CURRENT)

Stamina Usage **does not show hover-derived count or ratio text** above MOVEMENT or MELEE. Remove the former `FROM FULL`, `POOL/COST` and zero-cost overlay as well as its hover-only string lookup and formatter. Preserve the actual hoverable handles, pointer cursor/glow, drag, click, right-click source reset, keyboard editing and `R` group reset. The six editable action source values, read-only current-Max-Stamina `%` with action-specific `SPENT PER ...` context, native-value-only gold text, 2× reference tracks, 187-DIP two-card geometry, presets and CFG writer remain unchanged.

Further project cleanup removes fourteen proven unused private helpers from `AggregateVisualControl`: old Master staggered-card layout/formatters, inactive Equipment Wear plot-size helpers, dead compact grid sizing/slots and an obsolete `AddChoiceTarget` wrapper. Preserve live Master healing/native cards, Equipment Wear knobs, compact Health/Survival renderers and direct choice handlers; no catalog source, visual sizing, preset or gameplay value is modified. Regression assertions cover both cleanup scopes; local .NET/Wine acceptance is pending.

### 2026-10-15 — Stamina native cost and passive-projection color cleanup, pass 5 (CURRENT)

In `ActionCostsRadar` Stamina Usage, the leading editable action-cost number is the **only** source readout number allowed to turn gold when modified. The adjacent live `cost / maxSP` percentage and its contextual `SPENT PER ...` caption are **read-only, neutral projections**, including when the cost changes. The transient hover-only `FROM FULL` / `POOL/COST` comparison uses an easy-to-read white number on hover, **not modified-source gold**; zero remains `NO COST`. This removes the unconditional second-token highlight and the unnecessary one-call `DrawSourceValue` wrapper. Preserve the six source actions, 2x reference rail mapping, actual-cost math and max-stamina repaint, cursor/drag/right-click/`R` interactions, 187-DIP two-card geometry, labels, source-native steps and ranges, preset and CFG writer output, and all other Stamina editors. Static audit guards native-vs-derived coloring; local build/Wine visual confirmation remains pending.

### 2026-10-15 — Stamina lifecycle and hidden-rank cleanup, pass 4 (CURRENT)

Keep the existing approved compact StaminaCore, Water Stamina Drain, Stamina Usage and Exhaustion & Recovery layouts, titles, readouts, native ranges and current-value color rules exactly as they are. In `ActionCostsRadar`, tab unload detaches the actual observed parameter objects, releases any active mouse capture and clears stale gesture targets; tab reload rebinds the active mode and the read-only `stamina.maxSP` comparison. A Mode/Parameters rebind also releases captured drag state *before* old hit rectangles can be used. External capture loss cancels the gesture safely, and mouse exit restores the default cursor. Keep native wheel/keyboard/drag, individual right-click reset, group `R` reset and preset/CFG output intact. Remove the five normal-UI-hidden movement regeneration coefficients only from `MainViewModel.ParameterSortOrder`; preserve all source definitions and writer logic. Static audit guards the lifecycle and no-UI sort boundary; local .NET/Wine testing remains pending.

### 2026-10-15 — Stamina ActionCostsRadar binding cleanup, pass 3 (CURRENT)

Fix event ownership during `ActionCostsRadar` rebinding: `Mode` and `Parameters` both trigger `RebindParameters`, but unsubscribing via `EnumerateBoundParameters()` after `Mode` changes inspects the **new** source group, leaving handlers attached to the old group. Track the actual subscribed `ParameterViewModel` objects, detach them before rebinding, and attach each active editable source once. Continue observing `stamina.maxSP` as a **read-only** display dependency without including it in `R` reset or editable targets. Keep the two independent WPF modes, six Usage sources, six Exhaustion sources, native editing and reset behavior, existing catalog ranges, compact geometry, yellow-current-value styling and all CFG/preset routes unchanged. Regression audit guards subscription ownership; local WPF/Wine confirmation remains required.

### 2026-10-15 — Stamina ActionCostsRadar dead status removal (CURRENT)

`ActionCostsRadar` displays **no status-message readout** in either the Usage or Exhaustion view, yet retained an orphaned `VisualStatusMessage` instance, a transient timer, `ShowTransient`/`Clear` calls and a `ShortLabel` helper used only for unseen reset messages. Remove those inactive paths; **keep** native drag editing, arrow/plus/minus stepping, per-source right-click reset, `R` family reset, current-value rendering, handle hover and direct `InvalidateVisual` refresh. Leave the shared `VisualStatusMessage` class intact for any other consumers. Also remove the unused `|` separator-coloring loop in `ActionCostsRadar.CreateText`; no current action/recovery heading or readout uses pipe separators. Do not alter the six Movement/Melee sources, six Exhaustion sources, max-stamina read-only comparison, linked constraints, presets, CFG writer or approved compact WPF layouts. Static audits guard removed paths and remaining live interactions.


### 2026-10-15 — Stamina dead UI cleanup, pass 1 (CURRENT)

The `PhysicalLimits` visual family is unreachable: both `stamina.vaultMaxHeight` and `stamina.maxCarryWeight` are mapped to the active compact `StaminaCore` aggregate, and no parameter selects `PhysicalLimits`. Remove its old dispatcher, height/member registry and obsolete help/anchor entries, along with the entire now-unused `DrawPairedSystemBoard` helper. That helper contained historical StaminaCore, Water Stamina Drain, Trader Stock and Item Weight variants which the current dedicated editors supersede; its Radiation Treatment fallback was already retired. Only the obsolete helper is removed; do not delete the active standalone Trader Stock / Item Weight / Water renderer or `DrawHorizontalTrackCard` used by them and other tabs.

Remove the duplicated, UI-only `WireVisualAggregate("stamina.vaultMaxHeight", ...)` subscription for the hidden movement member; source values and active `StaminaCore` member mapping remain. Delete the stale stamina/movement formatting branches from `ComparablePairedValue`, used exclusively by the retired board. Preserve the user-approved 323-DIP `StaminaCore` with Max Stamina, Recovery, Vault Height (clickable WAIST/EYES landmarks) and Carry Weight; preserve the two 171-DIP Water Drain source rulers, native ranges/steps, active hit targets, right-click/R reset, group ordering and source constraints. The CFG writer, presets, reference values, gameplay values and all other tab UI remain unchanged. Health's earlier dead Radiation Treatment audit must now assert complete absence of `DrawPairedSystemBoard`.


### 2026-10-15 — Health dead-code cleanup, pass 2 (CURRENT)

Remove the unused `Brush soft` argument from the live `CoreHealthDashboard` dispatcher and drawing method; neither the five underlying Core Health source controls nor their renderer uses that brush. Remove the unused `HealthTypography.Section` constant, retaining the Title, Label, Value and Axis typography values used by Core Health and Medical Items. Remove five unreachable Master-only parameter ranks from the Health branch of `MainViewModel.ParameterSortOrder`: `advanced.lowHealthMechanics`, `health.masterLowHealthPenalty`, `health.masterBandageModifier`, `health.masterMedkitModifier`, and `health.masterArmyMedkitModifier`. Those parameters have `tab=master`, so they cannot match an `if (Tab == "health")` branch; their Master controls and CFG writer routes remain untouched.

Audited `MedicalHealingRadar` method call sites, bindings, hit targets and HEAL/BLEED/RAD/food input paths: no further medical handlers were safe to delete. Preserve all 13 independently editable medical source values, override-limits lifecycle, snapshots/presets and selected-parameter reset/keyboard/drag handling. No card sizes, colors, slider positioning, labels, native bounds, game values or layout change in this pass. The static audit now catches cross-tab sort cases and unused Health-specific dispatch/typography regressions.


### 2026-10-15 — Health dead-code cleanup, pass 1 (CURRENT)

The active Health UI consists of `CoreHealthDashboard` and the consolidated `MedicalHealingRadar`, preserving all original HP, healing, bleeding and radiation-removal sources. Remove the **unused** `DrawRecoveryMeter` (replaced by the current Core Health native resource rulers and recovery controls), the orphaned `RADIATION TREATMENT` default renderer in `DrawPairedSystemBoard`, and its unreachable Health-specific paired-value formatting cases. The paired board now rejects an unregistered family rather than silently rendering a second radiation card. Preserve the independent `MedicalHealingRadar` HEAL/BLEED/RAD columns and `CoreHealthDashboard` source mappings, ranges, native steps, keyboard/mouse/reset behavior and compact layout.

Remove the redundant UI-only `WireVisualAggregate("health.bandageBleeding", ...)` subscription: the bleeding anchor is not a visible editor. The active `health.bandageHealing` modified-state provider already observes the full Medical Items backing family (including all bleeding sources, Scientific/Anti-Rad, Beer/Vodka and Food Healing); preserve this provider and the CFG/preset routes. No gameplay setting, visible card, UI geometry, controls or user-facing text is added.

The cleanup regression audit matches old hidden-bleeding aggregate wiring with a whitespace-tolerant expression; a formatting-only change cannot bypass this guard.

### 2026-10-15 — Combat cleanup pass 3: orphaned helpers and UI sorting (CURRENT)

Remove five never-called private methods `DrawDualParameterHeading`, `DrawInlineHorizontalTrack`, `DrawCurveLine`, `AddVerticalPointTarget`, `DrawChangedNumbers` and obsolete Combat-specific branches of the shared paired-value formatter. Existing native Human Combat/Your Weapons/Mutant Health renderers and WPF hit/reset behavior are unchanged; the old `DrawDualParameterHeading` was not an active renderer.

`MainViewModel.ParameterSortOrder` needs ranks only for visible Combat editors/anchors, not hidden PSY, repeated-hit, mutant hit-damage or non-anchor species definitions. The Explosion Damage knob remains inside `HumanCombatProfile`; its source now participates in the visible `combat.npcHealth` aggregate modified-state calculation instead of a redundant explosion self-aggregate subscription. This fixes the group modified indicator for explosion-only edits without altering the original parameter, its value, any preset or CFG writer. Preserve all compact UI/layout/color rules and Combat group order.


### 2026-10-15 — Combat PSY / Repeated-Hits dead UI removal (CURRENT)

The four `combat.psy*` and three `combat.accumulatedDamage*` controls remain **intentionally absent** from Combat, including their group headers. Remove the unreachable `PsyPhantomPressure` and `RepeatedHitBand` WPF drawing routines, family rendering/height/member registries, obsolete per-family input dispatches, UI-only modified-state wiring and UI-family help/anchors. **Retain all seven** source parameter definitions, original preset keys, difficulty data, special PSY CFG writer and the value-based `MIN <= MAX` repeated-hit constraint. Preserve live Human Combat, Equipment Wear and Flycatcher crosshair input, knob wheel routes and resets. Historic PSY/Repeated-Hits visual descriptions are superseded, not authorized active editors. No visible Combat redesign or added UI content.


### 2026-10-15 — Combat dead-code cleanup, pass 1 (CURRENT)

Remove the two **unreachable** visual families `BlastDamageBoard` and `MutantCombatPressure` from the aggregate renderer, measurement/family-ID registry and obsolete UI-family anchors. `combat.explosionDamage` remains an independent native CFG parameter edited in the active `HumanCombatProfile`; `combat.mutantDamage` remains a catalog/preset/CFG source and is NOT removed. The retired `combat.mutantAttackCooldown` reference must not be restored through UI legacy cases. No new controls, hit targets, layout changes or altered CFG writer routes. Earlier descriptions of `BlastDamageBoard` or `MutantCombatPressure` as active UI are historical and superseded here. PSY and Repeated-Hits currently have hidden UI routes and are reserved for a separate audit; keep their preset/CFG sources intact.


### 2026-10-15 — Fatigue stage onset times with explicit AIM TIME / RELOAD TIME labels (CURRENT)

Under **Survival → Fatigue → FATIGUE COMBAT PROFILE**, show each existing LOW/MEDIUM/SEVERE stage's **source threshold and projected onset time together** on the first line, followed by the stage's original AIM TIME and (MEDIUM/SEVERE only) RELOAD TIME penalty percentages, each on its own next line. This mirrors Hunger's consolidated stage summaries without adding controls or subtitles.

At vanilla `survival.sleepinessRate = 0.010 PTS/s` and actual fatigue-stage thresholds 50 / 60 / 80 PTS, the dynamic **example** readouts are `LOW AT 50 PTS AFTER ~1h23m20s` followed by `AIM TIME +15%`; `MEDIUM AT 60 PTS AFTER ~1h40m0s` followed by `AIM TIME +25%` and `RELOAD TIME +15%`; and `SEVERE AT 80 PTS AFTER ~2h13m20s` followed by `AIM TIME +40%` and `RELOAD TIME +18.75%`. All values use original live source parameters, not hardcoded examples.

In each existing equal-width clipped stage cell, render the combined headline on one line when its actual measured width fits; below 205 DIP or when too long, wrap it as `MEDIUM AT 60 PTS` / `AFTER ~1h40m0s` and keep AIM/RELOAD on distinct lower lines. The longer `AIM TIME +N%` and `RELOAD TIME +N%` labels express the original proportional increases to action time (not added seconds). Readouts stay within the original **93-DIP** footer cells and unchanged **365-DIP** Fatigue chart and measured host. No new elapsed-time bar, stage timeline, slider, hit region or tooltip. The shared stage onset formatter used by Hunger computes `floor(threshold / sleepinessRate)` in elapsed **real seconds** from assumed zero SleepinessPoints, without recovery, energy-drink relief or other changing influences. `NEVER` applies when rate is zero but threshold positive; `0s` applies when threshold zero. This is a conditional projection, not a confirmed live gameplay timer.

**Only elapsed onset-time numeric tokens are always gold**; threshold PTS, AIM TIME and RELOAD TIME real CFG percentage tokens retain their existing modified-only gold rule, with all labels and units neutral. Preserve native Fatigue Rate and Energy Drink Relief rulers, read-only 0–100 stage preview, gold AIM and white independent RELOAD Y axes, all interactive stage rings, hit/cursor/hover feedback, source values, reset/preset behavior and source CFG writers without changes.


### 2026-10-15 — Integrated Hunger stage, onset time and stamina recovery (CURRENT)

In **Survival → Hunger State Ladder → HUNGER SURVIVAL PROFILE**, the three existing stages retain their true CFG thresholds and recovery penalties, but the two previously separate stage/timing areas now form **one compact summary per stage**. Display, at normal widths, **`LOW AT 17 PTS AFTER ~18m53s`**, **`MEDIUM AT 33 PTS AFTER ~36m40s`**, **`SEVERE AT 83 PTS AFTER ~1h32m13s`** using the original 0.015 PTS/s and stage thresholds 17/33/83. Directly underneath the MEDIUM line display the actual `-33% STAMINA RECOVERY`, and underneath the SEVERE line the actual `-70% STAMINA RECOVERY` (both derived from their individually editable recovery-loss sources, so these are illustrative original-state values). LOW has no fictitious stamina penalty. All stage names, point thresholds, `AFTER`, time and recovery wording respond only to original live CFG sources; no new parameters, threshold slider, controls, or preview hit targets.

When a stage cell is narrower than 205 DIP, break its summary into **`MEDIUM AT 33 PTS`** / **`AFTER ~36m40s`** / **`-33% STAMINA RECOVERY`**, preserving full readable numbers without crossing into adjacent stage columns. The headline starts at the existing profile footer Y+269 and both layouts stay within the original compact **344 DIP** `HungerProfileHeight` (renderer and measured height use the same constant). **Remove** the old `LOW/MEDIUM/SEVERE IN ...` row, separator and its extra 44 DIP of profile height. Restore no redundant `EST. FROM 0 HUNGER PTS` text.

Color the *editable threshold number* gold only when changed from its source reference; **all elapsed time numeric tokens** stay gold because they are relative derived values. Recovery percentage follows its original source modified-only gold rule; ordinary text, time suffixes and units remain neutral. The time is a read-only estimated real duration from assumed 0 HungerPoints with constant live `survival.hungerRate` and no food/other effects, and uses `threshold/rate`, floored to seconds; zero positive-threshold gain is `NEVER` and zero threshold is `0s`. All original HUNGER RATE/Well-Fed native rulers, three editable graph handles, hit behavior, stage-preview bands, stamina penalty CFG settings, reset logic, presets and the visual hover grammar remain intact.


### 2026-10-15 — Remove hover tooltips, highlight live numbers and rename Hunger times (HUNGER FORMAT SUPERSEDED)

Remove every **on-hover WPF tooltip** from parameter and Preset XAML labels, Mutant Parts, Anomaly Damage and all AggregateVisualControl controls (knobs, sliders, NPC loot icons, Starting Coupons markers, Radiation ring). Disable hover-only popup producers and tooltip-delay configuration, **not** white-hover chrome, hover cursors, click/drag, wheel/keyboard, independent/reset semantics, non-hover explanations, native CFG fields or presets. No new tooltips.

All live **derived / relative numeric values** are rendered **gold**; words and units remain neutral. Cover stamina spent percentage and hovered repeat/ratio count, Water/Energy Drink restored stamina points, temporary Water maximum-stamina cap, Hercules total `N WITH BUFF`, Sleep health-restored percent, Fatigue sleep-availability threshold, NPC trader acceptance threshold, repair Base×Reputation combined multiplier, and Bleeding damage `% MAX HP`. These remain passive calculations, not new knobs, editable hit targets, CFG or reset members. Native source values continue using modified-only gold; do not emphasize Base/Vanilla.

At the bottom of the existing **Hunger State Ladder** stepped graph show three live read-only results `LOW IN ~18m53s`, `MEDIUM IN ~36m40s`, `SEVERE IN ~1h32m13s` for vanilla 0.015 HungerPoints/s, thresholds 17/33/83. Only the **changing time digits** turn gold; the stage names, `IN` and time units remain neutral. Remove `EST. FROM 0 HUNGER PTS · NO FOOD` completely with no replacement subtitle. Preserve native HUNGER RATE, WELL-FED and existing interactive threshold handles; **no new Hunger Threshold slider**. Keep a compact single panel with 388-DIP HungerProfileHeight measurement and matching rendered frame. These estimates assume uninterrupted constant gain from zero HungerPoints without eating/other effects, not the game's current hunger, a day/night conversion or a guaranteed clock. Zero rate with positive threshold reads NEVER.


### 2026-10-15 — Hunger onset times without new threshold sliders (HUNGER FORMAT SUPERSEDED)

**Survival → Hunger State Ladder** keeps the existing **HUNGER RATE** and **WELL-FED STAMINA RECOVERY** top-row native rulers, unchanged 0–100 HUNGER POINTS stage preview and original interactive stepped **HUNGER SURVIVAL PROFILE**. **Do not add a Hunger Threshold, Medium Hunger or any other new slider**; the three LOW/MEDIUM/SEVERE threshold values already belong to the existing graph handles and remain independently editable there, with current native ranges, ordering, hit targets, resets, CFG routes and presets.

At the **bottom of the existing stepped profile**, underneath the existing three stage readout columns, add one compact, read-only aligned line showing **LOW**, **MEDIUM**, **SEVERE** with live **estimated real elapsed times** from an assumed `0 HungerPoints` initial state. The neutral heading `EST. FROM 0 HUNGER PTS · NO FOOD` explicitly states the calculation boundary. Each time uses the current `survival.hungerRate` (in points **per real second**, per the existing CFG catalog) and the corresponding live stage threshold: `threshold / rate`, floored to whole seconds and formatted `~18m53s`, `~36m40s`, `~1h32m13s` for vanilla `0.015 PTS/s` and thresholds `17/33/83 PTS`. If the rate is zero, a positive threshold reads `NEVER`; a zero threshold reads `0s`. The readouts update whenever the existing rate slider or existing threshold graph handles move and never become editing/reset targets or persisted values.

Use neutral text (not source-modified yellow), no second panel or duplicate instructions, and three plot-aligned bounded cells beneath the graph footer. Extend the *existing* profile height from **344 to 398 DIP** so the new 52-DIP bottom band is not clipped, using the same `HungerProfileHeight` constant for rendering and `CompactHungerHeight` measurement. Time estimates assume uninterrupted constant gain without food or other game effects; they are **not** the player's current hunger, an in-game clock, a day/night conversion or a guaranteed runtime hunger timer. This approval supersedes older prohibitions on elapsed-time **readouts**, but does **not** authorize fabricated state simulation, countdowns or new gameplay CFG parameters.


### 2026-10-14 — Remove Medical Items Max HP percentages (CURRENT)

**Health → Medical Items** no longer displays the four `N% MAX HP` readouts below **BANDAGE**, **MEDKIT**, **ARMY MEDKIT**, and **SCIENTIFIC MEDKIT**. Do not add replacement text or extra empty layout padding. The four native **HEAL** vertical bars still display their exact editable HP amounts above the bars, while their separately editable **BLEED** bars retain exact bleeding-removal PTS values. Their native HP/PTS axes, colored handles, reference marks, item labels, mouse/keyboard/right-click/reset interactions, Food Healing / Override Limits checkboxes and CFG writer/preset mapping remain intact.

Since the relative healing percentages were the **only** reason this Medical Items renderer observed `health.maxHP`, remove that read-only subscription and derived calculation as well. This retires projection **#4** from the earlier twelve projections; together with retired bleeding-stage markers (#7) and mutant RETURN INDEX (#12), **nine cross-control projections remain**. This section supersedes historical instructions to keep `% MAX HP` below the medical item names.


### 2026-10-14 — Remove bleeding-stage overlays from Medical Items (SUPERSEDED BY LATEST MEDICAL CONTRACT)

**Medical Items** HEAL/BLEED pairs retain only the four items' native HEAL HP and BLEED removal PTS controls with independent rulers and muted source reference ticks. **Remove** the entire `BLEED STAGES | MEDIUM ... | SEVERE ...` heading and both dashed stage-threshold lines from **all four BLEED columns**. Stage thresholds belong only to **Survival → Bleeding System**. Keep all original bar hit areas, labels, colored source bars, reference ticks, resets, CFG mappings, checkboxes and measured panel size unchanged. The later current section above also removes the unrelated `% MAX HP` readouts and Max HP observation.

This retires cross-control projection **#7** from the earlier twelve-preview introduction; the Mutant Parts RETURN INDEX (#12) was already retired. Following the more recent removal of the Medical Items Max HP percentages, **nine active cross-panel projections remain**. Any former Medical Items stage-heading or bleed-threshold marker specification below is superseded.


### 2026-10-14 — Remove mutant-part return index (CURRENT)

**Mutant Parts / MutantDropRadar** displays only each species' independently editable native DROP CHANCE percentage and compact chance rail. Remove every `RETURN INDEX` readout, its chance × mutant-price calculation, its economy.mutantPartValue repaint subscription, and its explanatory tooltip. Shift the chance rail slightly upward into the freed space without enlarging the cards or changing hit semantics, source ranges, reset behavior, preset IDs or CFG writers. The economic mutant-part price multiplier remains separately editable in Economy; it is no longer a visual dependency of Mutant Parts. This supersedes item 12 in the historical 12-projection introduction below; **11 cross-control projections remain active**.


### 2026-10-14 — Hercules compact in-dial buff readout (CURRENT)

The existing **HERCULES CARRY** native +kg knob displays its editable source number and neutral `KG` together on the **same centered line** (`+16 KG`); only the changed source number may turn gold. Directly beneath it **inside the dial**, show a legible neutral `96 WITH BUFF`-style read-only projection, calculated as current Max Carry Weight plus the current Hercules bonus (not the bonus alone and never twice the bonus). Remove the detached `N KG WITH HERCULES` footer. Maintain the 181-DIP compact knob geometry, native range and source mappings; do not add any editable handle, CFG writer, reset group member or redundant caption. The contextual total has no leading `+`: it is the full carrying capacity with Hercules active, not another increment to add to the bonus.


### 2026-10-14 — Clearer stamina / bleeding contextual readouts (PARTIALLY SUPERSEDED)

Historical: Stamina Usage action rows originally appended a generic per-action caption to the derived current-Max-Stamina percentage alongside absolute STAMINA cost; see the current 2026-10-15 contextual-label rule above. Sprint remains a nondiscrete native coefficient: this caption describes the relative displayed cost, not a newly inferred sprint duration or activation count.

Survival's Water / Energy Drink STAMINA GAIN knobs now show their Max-Stamina-dependent read-only `+N STAMINA` projection centered **inside** the dial immediately below the editable percent, at a stronger neutral 11-DIP weight rather than as detached tiny text underneath. The shared source knob renderer takes an optional secondary readout for these two existing sources; it does not add a CFG parameter, editor hit area, or independent reset. Only modified real source values can turn gold.

The Medical Items BLEED STAGES readout described here was subsequently removed; see the current Medical Items overlay-removal rule above. Stamina readouts from this entry remain current.


### 2026-10-14 — Twelve cross-control live projections (HISTORICAL; nine remain)

**Approved all 12 as visualization-only dependencies.** Six-groups-or-fewer existing compact boards, native CFG sliders, numeric steps, default/reference values, preset serialization, writer operations, hit targets, hover, right-click resets and group R resets are unchanged. The linked source from another group/tab is *subscribed to for repaint only*; it is never added to the receiving editor's writable member list or reset group. Suppress decorative subtitles; derived values are neutral (not false modified-yellow CFG values). No new real gameplay parameter, speculative mechanic, live game simulation, global multiplier, or auto-propagated slider adjustment.

1. **Max Stamina → Stamina Usage:** each action row retains raw `STAMINA` cost, with a derived `cost / current stamina.maxSP × 100%`. The former per-handle action count and continuous Sprint ratio hover readouts were retired on 2026-10-15; rail and handle hover remain. Original actions remain independent; the linked maxSP is read-only and cannot be reset by this panel.
2. **Max Stamina → Water/Energy instant refills:** immediately below the two native percentage knobs, display actual `percent × maxSP` stamina points. Relative percentage remains the editable native effect. The game's pool cap still applies.
3. **Max Stamina → Water +25% maximum-stamina buff:** the compact `WATER BUFF` group header includes `1.25 × maxSP` as a read-only cap during its temporary effect; duration retains its native CFG source and original 5..source-parent ceiling. Use shortened caption on narrow cards, without a second line.
4. **Retired:** Medical Items no longer displays relative `% MAX HP` below its HEAL/BLEED pairs or subscribes to Max HP; the raw native HP healing values remain editable.
5. **Max HP → Sleep Recovery:** Sleep Health Restore uses its source-backed 0..600 HP slider; the compact readout adds `100 × HP restored / maxHP` as a read-only relative capacity measure, with source-accurate endpoints in HP. It is not a guarantee of exceeding the actual HP cap.
6. **Max Carry Weight → Hercules:** directly beneath the Hercules native `+KG` dial, show `maxCarryWeight + herculesCarryBonus` kilograms *while the buff is active*. The two Hercules effect prototypes remain a shared +kg setting, **not +2× that amount**.
7. **Retired:** BLEED STAGES captions and threshold overlays were removed from Medical Items on 2026-10-14; the treatment controls remain independent.
8. **Max HP → Bleeding damage step graph:** its existing three **read-only** LOW/MEDIUM/SEVERE stage cards keep their original threshold `PTS` and `HP/TICK` values, now adding `100 × HP/tick / maxHP` on the same second line. No timeline, death estimate, hoverable stage card, or interactive projection.
9. **Sleep eligibility → Fatigue preview:** an independent dashed/neutral `SLEEP AVAILABLE {threshold} PTS` landmark appears on the read-only 0–100 Fatigue stage preview. It does not reorder LOW/MEDIUM/SEVERE stages, create a fourth stage or alter the separate Sleep System slider.
10. **Base Repair Cost → Repair reputation curve:** preserve all four native reputation multipliers and chart's 0..3x scale. Beneath each native readout show `baseRepairCost × reputationModifier` as `BASE×REP` (projection of two existing CoreVariables layers). **Do not call it the final coupon bill**: difficulty repair layer, item condition and other game rules are separate.
11. **Trader minimum accepted condition → NPC Weapon Condition range:** add a neutral dashed vertical marker on the existing 0–100% condition rail at the current `economy.traderMinBuyCondition` with a compact `TRADER ACCEPTS ≥ N%` caption. It marks a *condition-eligibility cutoff*, not a promise that the dropped item is guaranteed to sell. The MIN/MAX NPC range still owns the only hit targets.
12. **Retired:** The mutant-part RETURN INDEX projection was removed on 2026-10-14; Mutant Parts shows native drop chances only.

**Cross-panel repaint and contract tests:** `ActionCostsRadar` subscribes to read-only `stamina.maxSP` in both modes; `AggregateVisualControl` subscribes as needed to `maxSP`, `maxCarryWeight`, `maxHP`, `sleepEligibilityThreshold`, `repairCostBase`, `traderMinBuyCondition`; `MedicalHealingRadar` has no unrelated cross-panel subscriptions; `BleedingCurveControl` observes `maxHP`. Unsubscribe and rebind safely when the data context changes. Every derived label is read-only, so the editable controls and the two original UI catalogs must stay synchronized with these exact projections.

### 2026-10-14 — Stamina thresholds: source-truthful player scale (CURRENT)

**This block replaces all earlier STAMINA ZONES / 0–60 axis / Sprint Locks / Recovery Kicks In visual prescriptions below.** The existing `ActionCostsRadar` `Mode="Exhaustion"` left board is **STAMINA THRESHOLDS**. Its two independent value headers are **SPRINT STOPS BELOW** (`stamina.sprintDisableThreshold`) and **BOOST STARTS BELOW** (`stamina.lowRecoveryThreshold`). Match the parameter catalog labels **Sprint Stops Below** and **Boost Starts Below**. These captions communicate the event when stamina drops below each number without claiming the second effect is always active beyond its own mechanics.

**Axis contract:** the native sprint cutoff can be edited only between 0–32.2 STAMINA, while the low-stamina boost boundary can be edited between 1–60 STAMINA. The second 60 is **not player maximum stamina**. Vanilla `stamina.maxSP` is 100 STAMINA and its editor supports 25–200. The common physical rail uses `0..max(100, current stamina.maxSP)` in absolute STAMINA units: default endpoint **0 STAMINA / 100 STAMINA**, expanding when the current Max Stamina exceeds 100, remaining a consistent 100-point reference ruler when the player max is reduced below 100. Endpoint text sits **11 DIP immediately below the rail**, aligned precisely with both rail ends, never at the bottom of the tall left card. The labels do not imply the entire ruler is an editable domain.

**Interaction:** two separate top/bottom native-range hit lanes and offset handles remain exactly source-owned; the upper hit rectangle terminates at the native sprint maximum 32.2; the lower hit rectangle terminates at the boost native maximum 60 (and begins at its native minimum 1). The remaining 60–100+ lower rail and 32.2–100+ upper rail are strictly passive, not hidden click-to-max surfaces. The muted reference ticks remain; values may coincide on X without coupling. `stamina.maxSP` is a **read-only visual dependency** with a change-event subscription so the drawing follows the Core Stamina slider instantly, but is never added to Exhaustion's six-editable-member R-reset or hit targets. Keep compact cards, no redundant axis text, native step snapping, right-click per-control reset, arrow editing, existing preset IDs, 6 CFG writer targets and right-hand Aiming/After Exhaustion/Low-Stamina Boost controls unchanged. Audit tests cover current labels, real caps, dynamic axis, non-interactive tail and endpoint anchoring.

### 2026-10-14 — Single-line buff titles and concise combat/radiation/bleeding labels (CURRENT)

**Supersedes earlier visible-caption requirements only; source contracts and control geometry are unchanged.** Human Combat's `HumanCombatProfile` no longer draws the redundant **ENEMY PROFILE** and **OFFENSIVE PRESSURE** section titles. The existing HEALTH/GUN DAMAGE readouts, BALANCE EDITOR with both labeled native axes, and the three independent ATTACK FREQUENCY / FIRE ACCURACY / EXPLOSION DAMAGE knobs remain visible and editable at their existing positions. Context help no longer refers to removed titles.

Under **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, the three source-native child duration sliders display their captions on **one line**, not two, while their seconds values remain right-aligned on the same header baseline. At normal widths the captions are **+25% MAX STAMINA**, **NO STAMINA COST DURATION**, and **-30% STAMINA COST DURATION**; for cards narrower than 235 DIP, compact variants **+25% STAMINA**, **NO STAMINA COST**, and **-30% STAMINA COST** avoid overlap without wrapping or increasing the card widths. Keep WATER BUFF / ENERGY DRINK BUFFS headings, native ranges, colors, tracks, parent-duration coupling and global override unchanged. The narrower water caption is presentation-only; no reinterpretation of `WaterStamina2` is implied.

In **RADIATION SYSTEM**, rename the `survival.radiationAccumulation` native knob from **BUILD-UP** to **ACCUMULATION RATE**. In **BLEEDING SYSTEM**, rename the `survival.bleedingSeverity` top slider from **BLEEDING INFLICTED** to **BLEEDING SEVERITY**, including its catalog label. Synchronize hover/help text and regression audit expectations. Neither operation changes CFG keys, numerical values, preset IDs, slider ranges, hit targets, or build output semantics.

### 2026-10-14 — Remove Bleeding tick timeline and stage selection (CURRENT)

**Survival → BLEEDING SYSTEM:** remove the entire lower **DAMAGE TICK TIMELINE** panel, its fixed 1/2/3 estimated tick rail, **DEAD IN** HUD, hypothetical one-second tick/death calculations and all LOW/MEDIUM/SEVERE stage-selection interaction. This decision supersedes every earlier Bleeding timeline, simulation, death-clock and clickable-stage requirement in this document. The separate `BleedingTimelineProjection` model and its projection-only tests are retired, with no cross-tab dependency on Max HP.

Keep the actual **BLEEDING DAMAGE PROFILE** step graph with **all seven original editable source parameters**: Bleeding Inflicted, Natural Recovery, three independent LOW/MEDIUM/SEVERE HP/TICK values, Medium threshold and Severe threshold. The existing **single 3-card row** directly below the graph remains visible at Y=405, each 44 DIP tall, as **passive readouts** of LOW/MEDIUM/SEVERE threshold PTS and live HP/TICK. Cards are not buttons: no hover highlighting, hand cursor, selection border, left/right click, keyboard focus or reset target; the original graph handles and two top sliders retain all their existing mouse/keyboard edit, selected-reference marker, individual reset, group R reset, native ranges/steps and source edits. Cards reflect values edited on the graph without accepting input themselves.

Compact the Bleeding visual/host height from **665 to 466 DIP**, leaving only sufficient space beneath the stage cards (ending at 449 DIP). No blank reserved timeline area and no extra explanatory UI copy. Keep the existing max-width 618-DIP centered stage row and no full-width stretching. The Bleeding tooltip describes the actual graph-only editing, not fictional death timing. CFG mappings, writer leaves, catalog group membership, presets and difficulty-baseline semantics are unchanged. The regression audit must enforce absent timeline/selector code, absent projection file/tests, read-only stage cards, retained native graph hit regions, and host-height parity.


### 2026-10-14 — Override Limits checkbox without status lamp (CURRENT)

In Survival → Consumable Effects → EFFECT DURATION / SECONDS, the compact 178×28-DIP OVERRIDE LIMITS cell now contains only the text label and the original right-aligned 20-DIP BooleanCheckboxChrome. Remove the small yellow status lamp on the left: the checkmark already communicates whether DrinkDurationOverrideEnabled is on. The label moves from a left inset of 18 to 12 DIP, retaining a clear gap from the checkbox. Remove the now-unused IndustrialChrome.DrawStatusLed helper. No other checkbox should gain a redundant status light.

This is a draw-only change: preserve the original clickable region, hover/reset/key handling, values, native/override ceilings, parent-child duration constraints, preset persistence, source CFG mappings and all surrounding controls. The audit checks that the LED helper and call are absent and that the existing canonical checkbox and label positions remain correct. This supersedes the former 2026-10-13 micro-LED exception.


### 2026-10-14 — Clear Water and Energy Drink buff captions (CURRENT)

**Supersedes the earlier 2026-10-14 short-duration captions and beverage headings.** Inside **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, the same three adjacent 82-DIP child duration controls sit below two compact section headings: **WATER BUFF** (one slider) and **ENERGY DRINK BUFFS** (two sliders). Left-to-right slider captions must read **+25% MAX STAMINA**, **NO STAMINA COST DURATION**, and **-30% STAMINA COST DURATION**, respectively. To prevent cutoff at narrow widths, each title is deliberately drawn in two lines (+25% MAX / STAMINA; NO STAMINA / COST DURATION; -30% STAMINA / COST DURATION), with the current seconds readout sharing only the first line and the second line allowed the whole card width. Do not widen the board, duplicate section labels in the tracks, or repeat the labels in extra help text.

Only player-facing naming and its label layout change; the backing source IDs are still `survival.waterRegenDuration` (`WaterStamina2`), `survival.energyFullCostDuration` (`EnergeticStaminaPerAction2`) and `survival.energyPartialCostDuration` (`EnergeticStaminaPerAction1`). Native baselines are still 5s/5s/15s. Preserve all CFG writer targets, source rates, slider steps, parent duration caps, global limits override, seconds axis, reference markers, interactions and presets. The **+25% MAX STAMINA** caption is requested UI terminology; `WaterStamina2` is classified by the CFG as `EEffectType::Stamina`; this copy-only update is not new verification of runtime max-stamina semantics.


### 2026-10-14 — Water / Energy Drink duration sections (CURRENT)

**Supersedes the earlier three long, truncated child-duration captions and wrapped multirow layout only.** Under **Survival → Consumable Effects → EFFECT DURATION / SECONDS**, the three source-native child-duration sliders form a single horizontal row at every supported panel width, visually grouped as **WATER** (first track) and **ENERGY DRINK** (the following two tracks). The individual track captions are now only **STAMINA +25%**, **COST -100%**, and **COST -30%**; no repeated beverage names or DURATION, because the shared frame already identifies duration in seconds. Section headings sit at Y=300 DIP, tracks at Y=322 DIP. Keep a 16-DIP separation between Water and Energy Drink and the standard 10-DIP spacing within Energy Drink; the full measured frame is 416 DIP high, with the medicine controls translated below it.

The Water track still edits survival.waterRegenDuration (WaterStamina2, 5s baseline; native Stamina effect, not verified regen rate). Energy Drink tracks still edit survival.energyFullCostDuration (EnergeticStaminaPerAction2, 5s) and survival.energyPartialCostDuration (EnergeticStaminaPerAction1, 15s). No changes to ranges, native steps, dependent parent limits, Override Limits, second readouts, reference ticks, hover/drag/wheel/keyboard editing, reset, presets or CFG writer. No extra full-width controls or explanatory text.


### 2026-10-14 — Spell out STAMINA everywhere (CURRENT)

All player-facing Stamina source values now say **STAMINA** or **STAMINA/s**, never the short resource abbreviation. This applies to CORE STAMINA's MAX STAMINA/BASE RECOVERY rulers (current value and native endpoints), STAMINA USAGE action costs, EXHAUSTION & RECOVERY's default 0–100 STAMINA threshold axis and current values, emergency recovery strength, source hover/rationale summaries, difficulty/reference comparisons and Master severe-fatigue maximum-stamina penalty. Preserve native CFG identifiers such as `stamina.maxSP`, `RegenSP` and `NormalSP` and all existing numbers, reset behaviors, preset keys, rulers and writer mappings. Stamina rulers use a smaller number font where needed to fit the longer unit without widening cards. This contract supersedes abbreviated resource units in any earlier historical text.

### 2026-10-14 — Dedicated Equipment tab (CURRENT)

**Supersedes the 2026-10-11 Equipment-in-Survival layout only.** Reinstate a single **Equipment** navigation tab after Economy and before Anomalies. The four existing source-native controls are moved from Survival into exactly two compact, independent groups: **Equipment Wear** first (ARMOR DURABILITY `equipment.armorDurability`, WEAR PER SHOT `equipment.weaponWearPerShot`), then **Item Weight** (AMMUNITION WEIGHT `equipment.ammoWeight`, FOOD & MEDICINE WEIGHT `equipment.consumableWeight`). Preserve the currently implemented 242-DIP two-rotary wear bank and bounded two-source item-weight tracks, original labels, hover/keyboard/wheel/right-click reset, gold-only-on-change values and reference markers; no duplicate editors, no stretched new cards, no redundant explanatory UI text.

This is **presentation-only**: unchanged four CFG source IDs, native ranges/steps, per-difficulty vanilla baselines, writer operations (113 total: 4 armor + 52 weapon wear + 34 ammo + 23 consumables), saved preset fields, source rationales and group-reset semantics. **Carry Weight remains exclusively in Stamina**; no additional per-item weight sliders are invented. Survival returns to **31 visible sources, 82 writer leaves**; Equipment has **4 visible sources, 113 writer leaves**. Overall visible count is unchanged at **149**. `TabViewModel`, `ParameterSortOrder`, the JSON tab catalog and the static coverage/deep audit must agree.

### 2026-10-14 — Alphabetical anomaly damage and special-effect knobs (CURRENT)

**Supersedes the earlier Anomalies layout notes on ordering and special-effect horizontal sliders.** The ten independent Anomaly Damage lanes are presented **alphabetically by their player-facing names**, left to right: **CAROUSEL, CHEMICAL, CLICKER, ELECTRO, FIRE, FIREBALL, GLASS SHARDS, SOAP BUBBLE, STEAM, TOXIC CLOUD**. Sorting changes only the `AnomalyDamageRadar` presentation order; the existing source IDs, global damage knob, original per-source native/Final readouts, selected rationale, hit targets, reset behaviors and CFG writer mappings remain unchanged. Do not sort by internal `environment.*` ID.

Inside the unchanged compact **Flycatcher Slowdown** board, the right-hand **SPECIAL ANOMALY EFFECTS** section now has **two 181-DIP-high native rotary controls placed side-by-side** rather than two vertically stacked horizontal sliders. Left = **BLEEDING / GLASS SHARDS** (`environment.razorBleeding`); right = **PSY DRAIN / INTENSITY** (`environment.psyAnomalyIntensity`). Each uses the shared `DrawSourceKnob` mechanical 270-degree dial, a 0–2x source multiplier, exact 0.01x tick snapping, decimated *source-accurate* tick marks, grey vanilla-reference mark, white hover pointer and gold only for modified values. Knobs are centered within the right column, 10 DIP apart and each capped at 194 DIP wide (`min(194,(availableWidth−10)/2)`), fitting the existing right column down to 248 DIP without increasing the Flycatcher board height. Their cards start at local `area.Top+34`, under the header and source scope labels, and use the standard 181-DIP knob geometry. Both knobs retain normal mouse drag, scroll wheel, keyboard, right-click individual reset and group R semantics via the existing generic knob renderer and hit target plumbing. Nothing edits Flycatcher's two-axis chart or invents combined anomaly effects.

The retired standalone `AnomalySpecialEffects` family reuses the very same knob renderer if displayed, with measured 270-DIP host instead of a three-slider layout. Diamond remains intentionally hidden, and its catalog/preset/CFG source records remain intact. Do not reintroduce Glass Shards/Psy Drain sliders or an empty Diamond slot.


### 2026-10-14 — Glass Shards identity and Diamond visibility (CURRENT)

**Latest Anomalies identity/layout contract, overriding older Razor/Diamond player-facing design entries below.** Razor is the game's floating **Glass Shards** anomaly (`RazorAnomaly` CFG SID). Keep existing source-backed IDs `environment.razorHealthDamage` and `environment.razorBleeding`, original `RazorAnomalyDamageDPSLow/High` and `RazorAnomalyLowBleed/HighBleed` source edit paths and existing scaling/writer/preset behavior, but label them **GLASS SHARDS** in the 10-lane Individual Anomaly Damage `AnomalyDamageRadar` and in the compact Flycatcher-side bleeding card. The associated user help, descriptions and rationales say **Glass Shards Health Damage** and **Glass Shards Bleeding**. The damage radar uses `Anomalies.Length` to space **ten** lanes dynamically, with no empty Diamond column. Do not introduce invented bleeding or anomaly damage math.

`DiamondAnomaly` is a **real distinct CFG prototype** and has `DiamondDPS` and `DiamondBleeding` effects, but there is no independently verified in-game encounter/placement. Therefore its two parameter IDs are **not player-facing**: remove the Diamond damage lane, the Diamond bleeding card and any fallback special-effects card, and exclude the Diamond pair from active aggregated UI membership; explicitly set `environment.diamondBleeding.exposeInUi=false` (Diamond Health Damage is already catalog-hidden). This is a **UI exclusion due to unverified gameplay use, not a factual claim that DiamondAnomaly does not exist**. Retain both catalog IDs, original CFG mappings, fixed source baselines and writer paths so old saved presets remain readable and writable. No orphan visibility or group-level R reset should reach those hidden sources.

The existing Flycatcher graph remains untouched; the right-hand special-effects panel has one **centered, max-280-DIP GLASS SHARDS bleeding** source control and a separate full-width **PSY DRAIN** control, compactly grouped without gaps for Diamond. The retired separate `AnomalySpecialEffects` renderer, if revived, likewise contains just those two sources. The Anomalies tab has 17 catalogued Environment sources including two Diamond legacy entries, but only 15 active player-facing sources (global anomaly knob + 10 damage lanes + 2 Flycatcher axes + Glass Shards bleeding + Psy Drain). Do not change unrelated parameters. New proof/rollback path: [Anomaly identity audit](ANOMALY-IDENTITY-AUDIT-2026-10-14.md).


### 2026-10-14 — Bleeding removes redundant full-HP tick caption (CURRENT)

Under Survival → BLEEDING SYSTEM → DAMAGE TICK TIMELINE, remove the entire permanent centered line showing `FULL HP N · N HP/TICK · 1 S/TICK EST.` at local preview Y+110. Do not replace it with another status label. Existing unified selectable LOW/MEDIUM/SEVERE cards already show exact HP/TICK, numbered tick markers show timing, and the bottom `DEAD IN m:ss` or `NO HP DAMAGE` HUD is sufficient. Preserve stage selection, read-only timeline, damage calculations, card geometry, host height (665 DIP), original CFG writers and preset behavior. The conditional-stage and unverified one-second-per-tick assumptions remain in the existing hover tooltip; remove the permanent duplicate from the visual only. This entry supersedes the previous same-day instruction requiring a visible `1 S/TICK EST.` caption.

### 2026-10-14 — Bleeding unified stage row and concise death HUD (CURRENT)

Survival → BLEEDING SYSTEM: replace two duplicated LOW/MEDIUM/SEVERE rows with one compact, selectable row. The original threshold and HP/TICK readout cards at Y=405 are now the only stage choices; display LOW/MEDIUM/SEVERE AT live PTS threshold and source HP/TICK. Center all 3 in a max-618-DIP bank, 8-DIP gaps, 44-DIP height. Gold outline indicates selected; white outline/text on hover. Only modified native numbers turn gold. Entire card clickable, keyboard navigation preserved and right-click sets preview back to LOW. Remove the later 480-DIP stage choice row entirely; no duplicate controls or repeated text. The source graph's threshold/HP-tick handles and all CFG/preset behavior are unchanged.

Move the strictly read-only 176-DIP-high DAMAGE TICK TIMELINE from Y=531 to Y=470. The entire board and XAML MinHeight become 665 DIP (previous 726). Preserve its max 760-DIP centered width, up to three source-derived tick markers, and the existing 1 S/TICK EST. caveat. Replace the bottom message with only DEAD IN m:ss, with gold time, or NO HP DAMAGE if selected stage cannot damage HP. The stage-constant assumption stays in the card tooltip, not the permanent HUD. No timeline scrubbing or additional scenario sliders. This is the latest binding Bleeding UI specification and supersedes earlier same-day layouts below.


### 2026-10-14 — Bleeding read-only timeline like Hunger (CURRENT)

**Supersedes the 2026-10-14 manual-stage-timeline, WOUND BLEED, HP AT ONSET and draggable tick rail contracts below.** Survival → BLEEDING SYSTEM keeps its original CFG-backed, editable step graph: LOW/MEDIUM/SEVERE damage HP/TICK, Medium/Severe thresholds, Bleeding Inflicted and Natural Recovery. The stage editor still uses three **compact 50-DIP choice chips** at Y=470, centered in a maximum-480-DIP bank, directly above the existing 176-DIP DAMAGE TICK TIMELINE card at Y=531. Click a chip to switch the **single stage being previewed**. Hover is white, selected outline is gold, and only genuinely modified source HP/TICK numerals become gold. Right-click any chip to return to LOW; Left/Right/Up/Down/Home/End work on a selected chip. These choices are local-only preview controls and write no CFG. Source stage graph remains the only editor for actual HP/TICK and threshold values.

**The timeline itself is strictly read-only**, following Hunger/Starvation. No timeline click or hover action, mouse capture, dragging, keyboard focus target, time scrub cursor, user-inserted stage boundary or per-second stage schedule. It draws up to **three sequential numbered source damage ticks** (at 1, 2, 3 modeled seconds) with measured timestamps and a subdued/gold damage window. A lethal tick is clipped to available full HP and no tick is invented after death. If configured stage damage is zero, the rail has no damaging markers and shows NO HP DAMAGE. Compact heading shows **N TICKS / N HP LOST** for visible source charges only. Single bottom 41-DIP HUD shows **IF [STAGE] HOLDS: N TICKS / ~m:ss TO 0 HP** for the selected stage, based on Health-tab Max HP and the current stage's exact source HP/TICK; no extra initial-health slider or invented wound-points formula. Stage changes are global chip selections and immediately recalculate the entire preview. The card stays bounded to 760 DIP, inside the unchanged 726-DIP aggregate host; zero redundant instructions or new footer.

**Important limits:** stages are NOT automatically transitioned by this visualization, so "IF [STAGE] HOLDS" is a conditional reference, not a prediction of the player's changing bleed severity. The real CFG's Bleeding Inflicted, Natural Recovery and stage thresholds are preserved but do not feed an unverified wound/decay equation into the read-only tick schedule. Tick spacing remains the **explicit 1 second/tick estimate**, not proven runtime cadence; the UI labels it `1 S/TICK EST.`. Armor, medicine, damage mitigation, new wounds, and active HP regeneration are excluded. The original source IDs, preset/group reset, difficulty markers and writer mappings remain unchanged. Regression tests and consistency audit must reject any return of timeline scrub, per-second stage edits, hypothetical wound input, or source-agnostic HP tick damage.


### 2026-10-14 — Bleeding timeline uses manual source stage schedule (CURRENT)

**Supersedes all previous WOUND BLEED, HP AT ONSET, inferred bleeding-points recovery transitions and hypothetical wound-to-stage timeline descriptions below.** Survival → BLEEDING SYSTEM preserves the original seven CFG writer parameters (Bleeding Inflicted, Natural Recovery, three stage HP/TICK values, Medium/Severe thresholds) and the native step graph with 0–100 PTS thresholds. The graph alone supplies the **actual configured HP damage per stage per tick**, not the duration or occurrence of the stage. The timeline **never derives bleeding points from a fabricated wound or automatic stage decay**.

In the existing compact 726-DIP Bleeding host, a centered, max-480-DIP row of three 50-DIP high **LOW / MEDIUM / SEVERE** stage choices replaces both WOUND BLEED and HP AT ONSET rails. Choices show the exact live corresponding HP/TICK from the graph (changed values gold only if source modified), white hover, gold active outline, clear hit area. The choice sets the selected stage **from the currently inspected tick**; the first tick defaults to LOW. Scrubbing the 176-DIP Starvation-style source-charge rail selects a different second; choosing a stage then creates a persistent local transition at that second, without erasing later different transitions. Timeline bands and actual tick landmarks show the manually authored stage spans and the real configured HP/TICK for each. Adjacent identical stages collapse. Right-clicking a stage choice resets the local schedule to LOW from tick 1; right-clicking the time rail returns inspection to tick 1; arrow/Home/End/Page keys navigate when scrubbing. Stage choices and the schedule are **preview-only**, never CFG or preset writers, and group R resets only original source-backed parameters.

HP starts from live `health.maxHP` with no invented "HP at onset" knob. Each selected stage's configured HP/TICK is applied once per modeled tick; selected stage persists until manually changed. No assumption about how long bleeding remains in Low/Medium/Severe is made. Since exact engine tick scheduler is not independently established, the **1 second per HP damage tick and time-to-death remain estimates** and are labeled accordingly. No guessed Effect_Bleeding wound formula, passive bleed-point recovery, healing/armor/new injuries or extra stage transition formula is applied. Natural Recovery and thresholds still write their genuine CFG values, but do not automatically move the manual timeline. Zero-damage stages remain selectable for at least 120 seconds; model bounded at 3600 seconds; no death is claimed when no lethal result is reached. Preview readout shows inspected STAGE / configured HP/TICK / remaining HP (no speculative BLEED PTS). Update tests for real graph values, stage edits, stage breaks, source HP, HP limits and no-damage behavior.


### 2026-10-14 — Bleeding wound-vs-HP scenario and damage math (CURRENT)

**Survival → BLEEDING SYSTEM → DAMAGE TICK TIMELINE:** resolve the two misunderstood independent preview dimensions without deleting either. The left preview-only rail is **WOUND BLEED (PTS)**, not current HP: it picks the hypothetical **base bleeding points caused by an incoming wound** (0–100), initial 80. Its right-aligned live number shows **`base PTS → inflicted PTS`**, and updates immediately from the real, difficulty-selected **BLEEDING INFLICTED** control (`survival.bleedingSeverity`, `GameData/DifficultyPrototypes.cfg → EnvironmentDifficulty.Effect_Bleeding`). The new assumed preview link is `initialBleedingPts = clamp(baseWoundPts * max(0, Effect_Bleeding), 0, 100)`; 0 disables the hypothetical wound. **This linear wound-to-points conversion is an explicit simulation assumption, not a proven exact Unreal Engine formula.** Do not multiply the HP/TICK damage magnitudes by the infliction scalar; the real CFG output of all seven existing Bleeding source controls stays unchanged. Difficulty markers, preset/reset and stable source IDs remain intact.

The right preview-only rail is **HP AT ONSET**, initial 100% of the currently selected `health.maxHP`, adjustable in 5-percentage-point steps from 5–100%. The readout must show **both the selected percentage and actual HP**, e.g. `100% = 100 HP` or `50% = 100 HP` when Max HP is 200, so this control is not confused with wound bleeding points and is visibly not fixed at 100 HP. Both rails are compact adjacent 50-DIP simulation-only controls: neither input is a preset/CFG writer, and Bleeding R reset still touches only the authored bleeding settings. The hover help explicitly explains bleeding PTS versus HP and labels both timing and infused-bleed math as estimates.

The projected source damage per second is still **stage-correct**: each simulated tick selects LOW/MEDIUM/SEVERE from the **actual effective starting PTS**, current stage thresholds and natural bleeding decay, then subtracts the corresponding configured HP/tick (Low up to 2 HP, Medium up to 3 HP, Severe up to 4 HP), and *only then* applies configured passive PTS recovery. The active stage timeline bands and scrub inspector display the live configured stage damage; do not silently assume 1 HP/tick (the normal Low vanilla reference is 1 HP, which can dominate a long-declining wound). Show **HP LOST** rather than **RAW HP**, since HP cannot go below zero and the last lethal tick is clipped. The inspector initializes at the **first hit (1 s)** rather than the empty 0-s NONE state, and slides/resetting scenario values return to first-hit inspection; clicking time zero remains possible. Original Starvation-style tick rail, centered 760-DIP max width, 176-DIP card, 726-DIP host and stage graph layout are retained.

Regression contracts cover difficulty wound scaling (including zero/Novice/Master/cap), correct health percentages, explicit 1.7/2.5/3.5/4.0 HP/tick stage cases, exact death time, and recovery-driven phase transitions. **Time is hypothetical:** the engine's full tick scheduler, exact damage/mitigation order and inflicted-bleed stacking formula have not been independently confirmed; exclude healing, HP regeneration, armor, new injuries and consumables. This specification supersedes the earlier fixed-start assumption that Bleeding Inflicted could not influence the scenario at all; it influences **assumed initial wound bleeding only**, never directly the stage damage-per-tick field.


### 2026-10-14 — Bleeding timeline follows the authored damage profile (CURRENT)

**Survival → BLEEDING SYSTEM:** The compact Starvation-style DAMAGE TICK TIMELINE now depicts the **live Low/Medium/Severe damage profile**, not arbitrary three-tick positions. The horizontal rail has proportional **SEVERE → MEDIUM → LOW** time bands, only where actually reached. The bands use the identical per-second simulation samples as death/tick totals. Their boundaries react to START BLEED, Natural Recovery and the editable Medium/Severe stage thresholds, and truncate correctly at bleeding termination or death. Shading intensity distinguishes each stage; show the real stage name and **HP/TICK** when there is space, never colliding text in narrow bands. The scrub inspection displays stage, its current HP/TICK, remaining HP and bleeding PTS. A vertical transition marker remains even if the stage currently deals 0 damage.

Actual numbered hit markers are the first damaging hit in each reached stage and the final real damaging hit (with an additional middle hit for single-stage deaths); no artificial events. Calculate summary and death time using all samples. Preserve the 176-DIP Starvation-like schedule with one bottom HUD, the 726-DIP Bleeding host, centered maximum 760-DIP width, unchanged compact profile editor and its two independent simulation-only START BLEED / START HP controls. Changing any damage magnitude, stage threshold, passive recovery or linked Health Max HP updates the timeline immediately. No new CFG targets, no fake continuous HP graph.

**Retain Bleeding Strength because it is a confirmed useful source.** `survival.bleedingSeverity` writes difficulty-selected `GameData/DifficultyPrototypes.cfg → EnvironmentDifficulty.Effect_Bleeding` (Novice 0.25, Stalker/Veteran 1.0, Master 1.5), affecting **bleeding inflicted by incoming damage sources**, not HP damage per tick once START BLEED already fixes a starting bleeding amount. Clarify the visible heading to **BLEEDING INFLICTED** and parameter label to **Bleeding Inflicted**; keep the same slider range, clickable difficulty marks, parameter identity, preset/CFG writer and reset handling. Do not incorrectly multiply the fixed-bleed preview by inflicted-bleeding strength. All death estimates still assume 1 charge/second (not verified from live engine) and exclude HP regeneration, healing and mitigation. This supersedes previous non-stage-aware milestone descriptions, while preserving all Starvation visual rules.


### 2026-10-14 — Bleeding uses the Starvation tick graph (CURRENT)

**Survival → BLEEDING SYSTEM** replaces the former stepped HP-vs-time plot and the two separated TICKS TO 0 HP / TIME TO 0 HP scorecards with **the same 176-DIP DAMAGE TICK TIMELINE visual grammar as Starvation**: 0.9-DIP framed compact panel, 16-DIP horizontal source schedule rail (at panel top+67), subdued/accent 3-DIP line, numbered gold tick dots, timestamps above/below, DAMAGE WINDOW caption and **one centered 41-DIP bottom HUD sentence** with emphasized gold death tick count and time. Header also shows actual projected **N TICKS / N RAW HP**. A small muted `AT m:ss · HP · BLEED` inspector occupies the pre-summary row. If bleeding stops first show `SURVIVES / BLEED ENDS`; zero-damage cases show `SURVIVES / NO HP DAMAGE`. No misleading HP line or two independent scorecards return.

Unlike Starvation's illustrative first three fixed source charges, Bleeding's three **representative milestone dots are real first, middle and last HP damage events**, preserving their actual cumulative hit numbers and seconds, because natural recovery can change stages or end bleeding. If fewer than three charges exist, show only real ones. Always calculate total ticks and death time from **all** per-second source samples, never the three compressed display markers. Compress or omit overlapping timestamp/number labels at narrow widths. The entire rail remains draggable/scrubbable for inspecting any second; source stage controls, their separate reset/mappings, scenario START BLEED/START HP rails and Max HP cross-tab subscription remain unchanged. Scenario rails at y=470 and Starvation-style 176-DIP preview at y=531 replace the former oversized 261-DIP chart; total control and WPF host minimum height are now **726 DIP** (previously 744). Max content width 760 DIP, centered; no page-wide stretched timeline.

This is still a **conditional 1 damage charge/s estimate**, not verified engine cadence. Natural recovery, live Low/Medium/Severe damage and stage thresholds, and Health Max HP continue driving the readout. The simulated selected START BLEED and START HP remain local-only (no CFG/preset additions), and ordinary bleeding strength remains an infliction multiplier rather than an extra direct HP damage factor. The existing assumptions/caveats appear in hover/help, while the tilde (`~`) distinguishes estimated times. This supersedes the earlier 2026-10-14 HP-curve / dual-summary-card design, not the existing gameplay writer contracts.


### 2026-10-14 — Interactive Bleeding Timeline (CURRENT)

**Survival → BLEEDING SYSTEM** extends `BleedingCurveControl` from **458 to 744 DIP** by appending one **261-DIP compact BLEEDING TIMELINE** card at local Y=466 under the existing stage damage profile and its three 44-DIP stage readout cards. The original native **Bleeding Strength**, **Natural Recovery**, Low/Medium/Severe damage values and Medium/Severe threshold editors retain exactly their positions, hit targets, ranges, source IDs, right-click/reset/keyboard behavior and CFG output.

The timeline has **two local-only native-rail scenario controls** in one balanced row: **START BLEED** (0–100 bleeding points, integer; initial 80) and **START HP** (5–100% of the current `health.maxHP`, 5%-point steps; initial 100%). They are not saved to presets, not additional source-backed sliders, and never written to a CFG. The existing Health tab **Max HP** backing parameter is subscribed as a **read-only cross-tab input**, excluded from Bleeding's group reset. Timeline recomputes immediately when Max HP, Natural Recovery, three damage magnitudes or either authored stage boundary change. Existing **Bleeding Strength** controls *new wound infliction*, not the value of an already chosen starting bleeding level or direct HP damage, so it is intentionally **not multiplied into this fixed-start projection**.

The graph is a compact **discrete stepped HP-vs-time line** with a draggable/scrubbable time cursor and `AT m:ss · HP · BLEED` readout, driven from the same hypothetical per-second samples as the two summary readouts **TICKS TO 0 HP** and **TIME TO 0 HP**. When bleeding stops before death or no HP damage occurs, show **SURVIVES** and a non-numeric tick-to-death dash, optionally **BLEED ENDS m:ss** when recovery stops bleeding. Zero initial bleed and zero damage never fabricate death. The scenario tracks and cursor accept mouse dragging, arrow keys, Home/End, PageUp/PageDown, and per-track right-click reset; source-backed Bleeding R reset continues to touch only the original CFG controls. No playback timers or running clocks.

**Critical estimation boundary:** source `TimePerCharge=1s` for bleeding and radiation suggests, but does not prove, recurring one-second game damage. The projection explicitly **assumes one HP hit per second**, applies the current Low/Medium/Severe source damage at the bleeding level present **at the start of that second**, then subtracts `Natural Bleeding Recovery` as bleeding points per second. Stage boundaries use original Low=0.1 PTS and live Medium/Severe thresholds. It excludes health regeneration, healing/consumables, additional wounds, armor, difficulty damage mitigation, runtime scheduling differences and real engine first-tick latency. No fabricated damage scalar from Bleeding Strength, random spread or extra damage interval is introduced. Show a single small permanent **ESTIMATE · 1 S / TICK** tag, with full caveats only in a hover tooltip/help text, not a long footer. Math is bounded to 3,600 hypothetical seconds; the drawn path may decimate samples, but death tick counts and timing are always computed on full 1-second steps. The timeline is **advisory, not verified in-game death timing**. The paired UI catalog, source audit and `HealthStaminaPatchContract` scenario tests track this contract.


### 2026-10-14 — NPC sliders gated by Medicine + Ammo (CURRENT)

**Loot → NPC LOOT & EQUIPMENT:** both **MEDICAL DROPS** (`loot.npcMedicalChance`) and **NPC AMMO DROPS** (`loot.npcWeaponAmmoSupply`) below the Extra Corpse Loot icons are **muted and noninteractive** when the selected bonus package is **Water** or **None** (the current choice lacks `NPC_Ammo_Smart`). Labels, source readouts, rails, ticks/handles and card borders use disabled styling; gold modified values, active gold rails and glints, and hover glow are suppressed. No slider input hit targets are registered while locked, with additional stale-target mouse, keyboard, right-click and drag guards. Returning to **Medicine + Ammo** immediately restores both source controls and their last saved selections. **Dropped Weapon Condition** remains enabled.

The old **“Bonus ammo off · weapon ammo unaffected”** text beneath the 3×3 Bonus Ammo Preview is **removed**, not replaced. The preview remains muted when inactive, with no further explanatory caption. Native slider geometry, widths/positioning, selected choice icons and source data are unchanged. This lock is specifically **UI-only**: the standard NPC medical generator is independent of the extra corpse-bonus package and its existing CFG/preset logic is not rewritten. No new game-setting dependency is fabricated; existing group `R` reset retains its four-source behavior. This authoritative rule supersedes earlier catalog notes prescribing an inactive text footer.


### 2026-10-14 — Standard-library NPC corpse package icons (CURRENT)

**Loot → NPC LOOT & EQUIPMENT → EXTRA CORPSE LOOT** replaces the previously improvised icon geometry with recognizable **original open-source vector glyphs** rendered using cached WPF `Geometry.Parse` (no icon font, emoji, downloaded runtime asset or fallback glyph). **Medicine + Ammo:** Tabler **first-aid-kit** at 30 DIP beside the native filled Pictogrammers Material Design Icons **ammunition** (three recognizable bullets, 29 DIP). **Water:** Tabler **bottle** at 34 DIP with its native internal waterline. **None:** Tabler **ban** at 30 DIP. Sources/licensing are documented in `docs/ICON-ASSET-CREDITS.md`. The icon forms are centered inside the same 112-DIP selection chips, preserving the 43-DIP chip height, 10-DIP gaps, 90-DIP selector panel, existing gold selected/white hovered states, tooltip labels, original hit areas and keyboard/preset/CFG behaviors. No labels, extra frame, user-facing legal text or new settings were added. This standard glyph replacement supersedes the earlier custom medkit/cartridges/jar drawings; the existing NPC ammo scope and layout specification immediately below remain in force.


### 2026-10-14 — NPC bonus ammo presentation (CURRENT)

**Loot → NPC LOOT & EQUIPMENT** retains four independent sources and the unchanged **564-DIP** measured board and weapon-condition rail. The second scalar is now labeled **NPC AMMO DROPS** in the UI and catalog (source ID loot.npcWeaponAmmoSupply stays stable for existing presets); it scales only BONUS ammunition from the NPC_Ammo_Smart corpse package, NOT normal weapon-attached NPC ammo. The additional package applies only with **Medicine + Ammo**; choosing Water or None does not remove normal weapon ammo. The source range 0–3× / step 0.25×, generator clones, selected difficulty, save/reset, and output are unchanged. The preview heading is now **BONUS AMMO PREVIEW**. The old inactive message is removed by the newer same-day dual-slider interlock; muted states alone communicate the selection.

The three 43-DIP-high centered **EXTRA CORPSE LOOT** selection chips are each capped at **112 DIP width** (not the old 180 DIP) and now show font-independent WPF vector icons only: medical case plus cartridges (Medicine + Ammo), capped water bottle (Water), or circle with slash (None). Each icon maps directly to the original ordered ChoiceOptions value; no hidden fourth option. Unchanged full-chip choice hit rectangles, gold selected state, white hovered icon, mouse/keyboard selection and source right-click reset. Names and succinct package explanations, including independent regular NPC inventory, appear in per-chip tooltips; no redundant permanent labels or explanatory footer.

The nine source-derived, read-only rank/caliber tiles now form a **maximum 516-DIP-wide** centered **3×3** grid (previously 630 DIP), retaining the 6-DIP gaps, 36-DIP tile height, 41-DIP row pitch, original order, integer-half-up preview, disabled styling and modified-value-only highlights. Host widths below 516 DIP shrink this group naturally. No extra UI controls, height increase or CFG/vanilla changes. This specification supersedes earlier 630-DIP, text-chip and generic NPC AMMO preview contracts. The consistency audit guards layout, icons, label and both catalogs. Local Wine visual and in-game verification remain pending.


### 2026-10-13 — Headshot Damage maximum increased to 4× (CURRENT)

**Combat → YOUR WEAPONS → HEADSHOT DAMAGE** (`combat.playerHeadshotMultiplier`) retains its existing compact, prominent 270° rotary control and selected-difficulty baseline marker. The editable native range is now **0.5×–4×** (formerly 0.5×–3×), with the unchanged **0.25× step**, giving **15 genuine native tick positions**, including 4×. Keep the established radius, group spacing, label and number alignment, white hover indicator, changed-value-only yellow, source-only reset and preset handling. The CFG writer still targets `NPCCombatDifficulty.PlayerWeapon_HeadshotMultiplier`; only the allowed editor upper bound changes. This current specification supersedes historical 3×-maximum notes.


### 2026-10-13 — Lift labels above every prominent 270° knob (CURRENT)

The shared `AggregateVisualControl.DrawSourceKnob` renderer now positions a source knob title at **card Y+10 DIP when `prominent: true`**, versus the unchanged **Y+19 DIP for ordinary knobs**. The **9-DIP upward adjustment** restores the visual gap between the title and the taller hero dial's upper native ticks, without raising the dial itself or shifting any of its center text, baseline indicators, endpoints or input hit targets. It applies identically to every enlarged knob, currently **Your Weapons → HEADSHOT DAMAGE** (`combat.playerHeadshotMultiplier`), **Master → HP DAMAGE PER TICK** (`survival.starvationDamage`) and **Survival → Radiation System → HP DAMAGE** (`survival.radiationDamage`). Never create per-call-site label offsets, vary the smaller neighboring knob titles or change the shared radius/270° interaction/source step. Card sizes, group positioning, disabled styling, glyph colors, hover and writer operations are unchanged. Keep the source audit enforcing prominent-versus-standard title placement and all three call sites.


### 2026-10-13 — Master healing toggle caption (CURRENT)

In **Master → CONSUMABLE EFFECT PENALTIES**, the centered 39-DIP toggle now reads **HEALING ITEM EFFICIENCY REDUCTION** (uppercase), replacing the former **CONSUMABLE EFFECT BUNDLE** caption. This is only a visible caption change on the existing `advanced.masterEffectModifierMechanics` checkbox; keep its 320-DIP maximum pill width, standard 20-DIP checkbox, centered position, 39-DIP height and original editable-state behavior. Its authored effect scope **still includes other consumable modifiers beyond the three displayed medical healing sliders**; the new wording is a user-requested UI label and must not be used to narrow the CFG, toggle dependencies or writer logic. The three aligned native healing lanes, their ranges and the 296-DIP board stay unchanged.

### 2026-10-13 — Master Consumable Effect Penalties: three aligned native lanes (CURRENT)

**Master → CONSUMABLE EFFECT PENALTIES** replaces the staggered two-above/one-below independent card bank with **one centered panel**, max **680 DIP** wide, containing exactly **three horizontal source-native rows** in fixed order: **BANDAGE HEALING**, **MEDKIT HEALING**, **ARMY MEDKIT HEALING**. Each row presents a neutral name at left, a right-aligned current percentage (only its changed numeric digits become gold), and one draggable source-value rail directly below. Rows use a compact **49-DIP pitch**, thin neutral separators in the existing gaps, and one shared bottom **0% / 100%** axis instead of three repeated endpoint pairs. The muted per-source selected-difficulty reference ticks (authored vanilla **25% / 71% / 82%**) remain separate from the **100% normal-healing endpoint** on each actual source rail. Neither kind of reference becomes a preset, a new slider or a highlighted Base number.

The section's centered heading and existing **HEALING ITEM EFFICIENCY REDUCTION** toggle (the canonical 20-DIP checkbox) retain their height, native binding and location. The unified bank starts at **Y=103 DIP**, measures **181 DIP** high, and sets the entire section's measured height to a **fixed 296 DIP** at both narrow and wide widths, with a 12-DIP bottom margin. The physical slider tracks remain linked independently to their real **0–1 ValueMultiplier / 0.01 source step**, including parameter selection, click/drag, keyboard/wheel, right-click-one reset, R-group reset, presets, disable-while-OFF and CFG edits. The parent toggle still covers additional nonmedical consumable effects; the three displayed lanes **do not** claim to cover the entire bundle.

This new visual contract supersedes earlier 2026-10-09 `MasterMedicalHealing` 307/401-DIP staggered 2×2 / 1-column card descriptions. Other Master panels keep their own current layouts and shared `DrawMasterNativeCard` renderer. Do not change source IDs, actual difficulty baselines, percentages, Master dependencies or writer behavior. Source audit must enforce these dimensions and independent hit targets; actual .NET publish/Wine acceptance remains pending.


### 2026-10-13 — Starvation Kills In: single-line ticks and time (CURRENT)

**Master → Starvation Penalties / DAMAGE TICK TIMELINE:** within the same **41-DIP read-only HUD slot at timeline Y+127**, show one horizontally centered sentence: `STARVATION KILLS IN ` **[yellow tick count]** ` TICKS AFTER ` **[larger yellow approximate time]** (e.g. `STARVATION KILLS IN 25 TICKS AFTER ~4m 13s`). Labels remain neutral; while the mechanics are enabled and the result is calculable, the tick number is **14.5 DIP bold gold**, and the full `~time` token is **19 DIP bold gold**. These deliberately highlighted summary values do **not** depend on whether the underlying CFG differs from the chosen Base preset. Disabled / unavailable / zero-damage cases stay muted with no invented count or time. Measure the actual `FormattedText` after applying runs, then center the single line; avoid clipping at the minimum width.

The earlier two-row summary is retired entirely: **remove** `ESTIMATE · NO HEALING`, `IF ENABLED · ESTIMATE`, the redundant `FULL N HP` note, the separate right-side `N TICKS` value, inner vertical divider, yellow left rail and inner framed background. Preserve the enclosing three-tick timeline, original header, three source tick markers, controls and measured dimensions (176 DIP preview, 581 DIP section). Only the display changes: `K=ceil(health.maxHP/starvationDamage)` and `T=starvationPenaltyDelay+K*starvationDamageInterval` remain a **raw, full-health, no-healing projection**, never a live guaranteed death timer. Keep native controls, OFF gating, presets and CFG writes unchanged. This rule supersedes both 2026-10-12 two-row HUD descriptions.


### 2026-10-13 — Remove innermost concentric rings from all native knobs (CURRENT)

All **270-degree source-native knobs** have a clean, single unoutlined face fill and the existing outer editable arc, native-step ticks, live indicator and neutral reference tick. Remove the two **innermost decorative circles** from shared `AggregateVisualControl.DrawSourceKnob` (the 22-DIP inset machining seam and the 17-DIP inset hover bezel); remove the sole thin face-outline stroke from the standalone `AnomalyDamageRadar.DrawGlobalDamageKnob` so both renderers use the same interior styling. The faint face fill itself remains; **do not remove** the 270° interactive track, current-value endpoint rivet, source-native ticks, center readout, hover feedback, modified-number color semantics, or any hit geometry. This does **not** apply to the separate large Radiation Levels HUD instrument, which is not a 270° parameter knob. No card dimensions, layout, controls, presets, or CFG writer changes. The source audit enforces absence of interior circle outlines and retention of actual value/reference indicators.

### 2026-10-13 — Four restrained telemetry details: rails, dials, separators, status (CURRENT)

**Illuminated Slider Rails:** `IndustrialRulerChrome.DrawActiveRailGlint` adds exactly one **0.9-DIP, 27%-opacity** upper-edge sheen *inside the already-active source-value segment*, not above the whole slider or on Base/Vanilla markers. It is a passive stroke between the existing track paint and handle/reference mark: no new cursor targets, no extra numeric labels. The renderer is reused by shared Core Health/Stamina, compact source tracks, short effect duration tracks (which retain their separate semantic underlines), Master native tracks, economy/trading source tracks and the Beer/Vodka strength rails. WPF standard sliders retain their exact **8×8 DIP thumb** and original commands, with a 0.6-DIP/20%-opacity accent glint inside the **DecreaseRepeatButton active fill** only. Disabled custom controls receive no new glint.

**Mechanical Knob Details (latest):** The frameless `AggregateVisualControl.DrawSourceKnob` 270° dial keeps only the **1.7-DIP radius endpoint rivet** anchored to the actual current value. The earlier 0.8-DIP machining seam and recessed hover-bezel circles have been removed. The outer arc, native source ticks, muted reference, hover state and changed-number-only gold rule stay unchanged; no outer rectangular knob border.

**Engraved Separators:** `IndustrialChrome.DrawEngravedSeparator` paints two **neutral, hairline-only** recessed strokes inside *pre-existing empty gaps* at Alcohol Tolerance (between strength cards and progression, local Y=116), Sleep System (eligibility → hour selector Y=141 and selector → wake-up recovery Y=237), and Trading (buy/sell meters → acceptance Y=149). These have no labels, hit targets, padding or independent cards; they must not become bright gold header ornaments.

**Override checkbox indicator:** The former micro-LED exception is retired. The compact OVERRIDE LIMITS cell has only its caption and canonical right-aligned BooleanCheckboxChrome, with no second lamp or status dot.

The remaining rail, knob and recessed-divider treatments are draw-only. After removing the duplicate override lamp, its caption uses a 12-DIP left inset; existing controls, saved settings and CFG writers retain their behavior. The shared audit enforces this checkbox-only design.

### 2026-10-13 — Fix MC3088 in modified-indicator animation (CURRENT)

In `MainWindow.xaml`, the ordinary parameter-card `IsModified` `DataTrigger` must place its `<DataTrigger.EnterActions>` **after all sibling `<Setter>` elements** (or before them, never between setters). WPF rejects a property element interleaved with setter content with `MC3088` (reported at former line 587). Preserve the existing 120-ms one-shot `ModifiedIndicator` opacity transition, all gold-on-modification typography and numeric styling, 2-DIP indicator, slider grip, compact card geometry, native source interactions and writer semantics. `tools/audit_project_consistency.py` now parses the relevant WPF XAML triggers structurally and rejects reintroduction of this ordering defect; XML well-formedness alone is insufficient. Windows publish + Wine still require local confirmation.

### 2026-10-13 — Alcohol Tolerance uses standard system-card chrome (CURRENT)

**Survival → ALCOHOL TOLERANCE** uses the same `IndustrialChrome.DrawFrame` geometry as SLEEP SYSTEM and the other aggregate system cards: inset 2-DIP frame, 8-DIP corner cut, accent left edge, and restrained technical corner marks. Its single centered heading is **12.5-DIP bold yellow** (`AccentBrush`) at **Y=21 DIP**; there is no extra caption or duplicate label. The BEER/VODKA pair, progression rows, and stage cards retain their own internal sizes and native bindings but are translated downward by **42 DIP** to clear the standard heading. The editor's measured height and XAML minimum are both **402 DIP**. All pointer hit rectangles, including clickable DRUNK/WASTED progression stages, must use the same translation; stage selection, source values and CFG writes do not change. The stage-marker declaration must precede its first hit-rectangle use to compile (CS0841 regression guard). This replaces the former 26-DIP, 386-DIP, white-title, plain-bordered alcohol panel.

### 2026-10-13 — Recessed card surfaces, 120 ms feedback and precision slider grips (CURRENT)

Implement the approved **subtle eye-candy pass** with the existing Stamina Usage hierarchy and changed-number-only gold rule. Ordinary parameter rows use a neutral dark `RecessedParameterRowBrush` gradient and 1-DIP muted inset rim. Offset the original `Padding="9,6"` with **`Padding="8,5"`** when adding that 1-DIP border so child content and total card measurements stay unchanged. For custom-rendered primary resource rulers and shared compact horizontal slider cards, `IndustrialChrome.DrawRecessedCard` paints the original bounded card plus only a 1-DIP dark top interior shadow and muted bottom interior seam; BEER/VODKA strength cards use the same renderer with original 3-DIP corners. Do not add yellow header bars, full-card hover effects, decorative text or framing around already frameless knobs.

The native WPF slider **thumb remains 8×8 DIP**, with its original color logic and unchanged hit box, but gains a **1×4-DIP centered dark precision notch**. Its existing canonical yellow hover glow (15-DIP blur, 0.67 opacity, zero depth) fades in and out over **120 ms** using the thumb-local `DropShadowEffect.Opacity`; the track, labels, current values and card backgrounds never glow on hover. The ordinary card's **existing 2-DIP modified indicator** fades in once over 120 ms when a parameter first becomes modified; no persistent pulse and no full-row animation. The hand-drawn handle hover halo contract, unanimated checkbox hover, native steps, reference values, slider input/reset, section sizes, preset data and CFG writers are unchanged. Static project auditing must verify the new renderer and WPF template; actual .NET build and Wine visual check remain local acceptance tasks.

### 2026-10-13 — Industrial Minimal / Zone Telemetry decoration (CURRENT; clean header revision)

The parameter-list **workbench background** adds only a dim, fixed **32-DIP square instrument grid** in gutters between cards; the cards remain opaque and the right 320-DIP context panel does not change. All major `IndustrialChrome.DrawFrame` surfaces preserve the shared 8-DIP chamfer, 3-DIP left accent rail and corner technical marks, **without a yellow header sheen or short top-right accent line**; no extra titles, dividers or card heights. The decoration is painted behind the real content and is not interactive. The project consistency audit prints PASS/FAIL only after all checks (including this decoration and the previously appended slider/Alcohol markers) have completed.

For compact source-native horizontal sliders, the shared `IndustrialRulerChrome.DrawNativeTicks` adds at most three tiny **neutral** below-rail calibration marks. Each mark snaps to an actual source-native step (never an invented gameplay threshold), with tracks narrower than 64 DIP or fewer than four native intervals left untouched. It is used by `DrawCoreResourceRuler`, `DrawHorizontalTrackCard`, and both beer/vodka strength rails. The shared `DrawSourceKnob` 270° dial retains its simple face fill and source-native arc **without any decorative inner-circle bezel**, while retaining existing native ticks, muted source reference and frameless knob cards. Clickable Alcohol DRUNK/WASTED progression cells add a thin yellow outline on hover without changing their white hover text or original hit rectangles. No parameter IDs, CFG writers, preset values, native bounds, track coordinate mapping, UI labels, responsive layout, or card dimensions change.

### 2026-10-13 — Physical Limits editable landmark captions (CURRENT)

The authored WAIST / EYES / ABOVE EYES vault-height marker labels retain click-to-snap but now turn white when their exact marker is hovered, including the additional external landmark row. The native kilogram calibration numerals on the neighboring carry-weight slider gain the same white-hover, hand-cursor and exact-value click target. Use existing source-native snapping and constraints; do not invent new gameplay thresholds or rearrange the layout.

### 2026-10-13 — Bleeding Strength difficulty markers (CURRENT)

Bleeding Strength's genuine difficulty labels under the horizontal slider are selectable marker targets: hover makes their text **white**, displays the hand cursor and clicking snaps the source `survival.bleedingSeverity` to the marker's exact value via the existing native step. The markers stay compact and their visible positions do not change. Do not treat the nearby graph axis numerals as independent edit controls.

### 2026-10-13 — Alcohol progression stage markers as slider presets (CURRENT)

The beer and vodka progression strips now support hover/click on DRUNK or WASTED stage cells **only where their exact stage threshold is representable within that drink slider's native strength range**. Hovered state text turns white and the cursor becomes a hand. Clicking maps the indicated drink number to the source stage boundary (30/drink or 80/drink), snaps to the source step and adjusts the associated beer/vodka slider. Preserve the read-only global stage reference cards and avoid pretending that unreachable TIPSY/SOBER thresholds are editable. The currently configured heading translation is respected by hit targets. No changes to source stage thresholds, character intoxication semantics, or layout dimensions.

### 2026-10-13 — Clickable slider reference indicators (CURRENT)

All actual selectable reference labels must respond to pointer hover with **white text**, a hand cursor and click-to-snap to their indicated native value. The shared VanillaMarkerBar retains existing click and snapping logic and now makes only the hovered label white. Starting Coupons 0K/25K/50K/75K/100K labels are individual hit targets; selecting one applies the corresponding currency value using the existing native step and preserves the compact rail. Distinguish genuine selectable preset/value marks from informative outcome previews or stage descriptions, which cannot be assumed to map one-to-one to editable source values. Do not change source constraints, saved schema or unrelated preview labels.

### 2026-10-13 — Radiation HP DAMAGE maximum 25× (CURRENT)

The central HP DAMAGE hero knob uses its existing native multiplier source with **0.00×–25.00×** range, **0.01×** step and vanilla **1.00×**. Do not change the rotary geometry, radiation stage thresholds, source prototypes, 22 writer leaves or the rest of the UI. This supersedes the former 20× ceiling; keep static audits aligned.

### 2026-10-13 — Loot label, compact NPC ammo preview, frameless global anomaly knob (CURRENT)

In Loot, remove the redundant generic **World Loot Removal** parameter label: the original `loot.worldAmmoCratesRemoved` entry now reads **Ammo Boxes Removed**, matching its actual domain, without changing its stable ID, writer or percentage control. The NPC AMMO PREVIEW retains three columns and nine sample counts, but the nine tiles share a **maximum 630-DIP wide centered grid** (6-DIP gaps) rather than expanding with the whole card; each sample tile is 36 DIP tall with 41-DIP row pitch, inside the same outer panel and without moving later controls. In Anomaly Damage, the central GLOBAL MULTIPLIER knob retains its rotary chrome/hit target but the *outer surrounding knob card* has **no border pen**; the background fill, layout and native scaling remain intact. Keep the UI compact, with no extra captions. The project audit guards the three changes.

### 2026-10-13 — Centered Alcohol Tolerance heading (historical; superseded by standard system-card chrome)

The Survival alcohol editor has a single centered **ALCOHOL TOLERANCE** heading in 12-DIP bold primary text above the BEER/VODKA paired controls. Reserve just **26 DIP** of header height and translate the original drink cards, progression strips and drunkenness-stage cards together by that amount, preserving their internal compact spacing. Increase the editor's measured/minimum height from 360 to **386 DIP** so the final row is not clipped. Mouse hit rectangles must use the translated coordinates; strength/CFG stage behavior remains unchanged. No duplicate headings or secondary explanatory text.

### 2026-10-13 — Radiation HP DAMAGE maximum 20× (CURRENT)

Increase the source-backed central HP DAMAGE rotary range to **0.00×–20.00×**, native step **0.01×**, vanilla **1.00×**. Keep its existing position, hero diameter, all 11 original radiation stages, 22 CFG writer leaves, 0–100 RAD preview and all remaining UI unchanged. This supersedes earlier 10× and 15× ceilings; both audits must verify the 20× limit.

### 2026-10-13 — Radiation: accumulated decade marks (CURRENT)

On the HUD ring, each unlabeled outer calibration mark at 10, 20, …, 100 RAD uses the yellow accent when the current preview RAD is **greater than or equal to that mark**, and muted ink otherwise. This includes 100 RAD only after reaching 100; retain its slightly longer/thicker geometry. The 99-RAD DEADLY CFG stage is separate from the 100-RAD visual mark. Preserve the existing 32 teeth, ring hit testing, 0-RAD default, stage calculation and no extra numbers or labels.

### 2026-10-13 — Radiation LEVEL 12 DIP gap / HP DAMAGE 10× (CURRENT)

The muted LEVEL caption and bold yellow level number have **12 DIP horizontal separation**, double the previous gap; positions and fonts remain unchanged. Restore the source-backed HP DAMAGE maximum to **10×** (range 0–10×, step 0.01×, vanilla 1×). This overrides the preceding 15×/6 DIP requirement without modifying radiation stage thresholds, 22 CFG writer leaves or other UI.

### 2026-10-13 — LEVEL number spacing and HP DAMAGE 15× (CURRENT)

In the Radiation System status, add **6 DIP** of horizontal separation between the muted LEVEL caption and its 22-DIP bold yellow stage number without moving either row or introducing another label. The source-backed central HP DAMAGE hero knob now spans **0.00×–15.00×**, native step **0.01×**, vanilla **1.00×**. Preserve its existing footprint, 11 authentic radiation stages, 22 CFG writer leaves, the 0–100 RAD preview and the rest of the compact status hierarchy. This supersedes earlier 10× limits; keep both regression audits aligned.

### 2026-10-13 — Radiation LEVEL number emphasis (CURRENT)

Retain the compact right-side RADS ACCUMULATED / 29-DIP yellow N RAD / LEVEL N hierarchy. Keep the muted **LEVEL** caption at 13.5 DIP and increase only the yellow numeric level from 13.5 to **22 DIP bold**, offset vertically by **−6 DIP** so it visually aligns with the caption and fits before DAMAGE PER TICK. Preserve the same horizontal anchor and the genuine stage index (0–11); no new labels, extra row, card growth or other stat changes. Both static audits must guard the 22-DIP level typography and −6-DIP baseline alignment.

### 2026-10-13 — Radiation right-side RADS ACCUMULATED / LEVEL hierarchy (CURRENT; overrides prior radiation readout prescriptions)

The ring carries **no numeric readout below it**; remove the former yellow N RAD text at dial Y+347. In the right borderless status area, the small 11.5-DIP muted caption is **RADS ACCUMULATED**, followed by **N RAD** in the existing 29-DIP bold yellow stage-value slot (wide Y+76 / narrow Y+43). The third line (wide Y+117 / narrow Y+81) reads **LEVEL N**, with LEVEL in 13.5-DIP muted semi-bold and only its stage number yellow 13.5-DIP bold. Level derives from the original zero-based radiation stage index plus one, so 0 RAD = LEVEL 0, 22 RAD = LEVEL 3, and 99–100 RAD = LEVEL 11; do not infer level from a rounded RAD division. Remove the old textual stage name and 20–29 RAD interval from this block. The lower DAMAGE PER TICK and DEAD AFTER tiers, genuine source thresholds/damage and CFG mapping, ring input geometry and 0 RAD preview default are unchanged. Keep both UI catalogs and audit contracts in step.

### 2026-10-13 — Radiation: RAD count as level heading (CURRENT)

In the right Radiation System stats, replace the static ACTIVE STAGE heading with the live selected **N RAD** count in the same compact 11.5-DIP muted caption slot. The 29-DIP bold yellow value immediately beneath it shows the **stage identity**, without the redundant LEVEL word: LIGHT, MED, STRONG, 4–10, DEADLY, or NONE at 0 RAD. The genuine interval remains in 13.5-DIP muted type on the following line. Keep the existing large yellow N RAD preview under the ring, all coordinates, damage/death tiers and CFG/source behavior unchanged. The dynamic heading names the current RAD selection and the yellow stage number conveys level state. Both project and radiation audits must enforce the updated renderer. No new card, legend or control.

### 2026-10-13 — Radiation central HP DAMAGE upper limit 10× (CURRENT)

The source-backed middle HP DAMAGE hero knob must use the native `survival.radiationDamage` range **0.00×–10.00×** with step **0.01×** and vanilla **1.00×**. Its maximum endpoint reads **10x**; WPF knob size, placement, font and gesture are unchanged because the control reads its range from the parameter catalog. Keep the 11 native damage stages and 22 CFG edits and the existing zero-default 32-tooth RAD ring and bold yellow estimated death time. This supersedes all previous 6× references; the two source audits must verify 10× scaling and the same UI structure.

### 2026-10-13 — Radiation single highlighted estimated death time (CURRENT)

In the RadiationBalance right readout, keep ACTIVE STAGE and DAMAGE PER TICK as previously specified. The third tier shows **DEAD AFTER** at **11.5 DIP muted semi-bold** and exactly one time estimate **`~21s`**, **`~Xm Ys`**, etc., as **29-DIP bold yellow/accent** text. Position it at **wide Y=273 DIP, narrow Y=199 DIP** and constrain to `area.Width - 32` through the shared `DrawStat` helper. Remove the obsolete **N TICKS** numeric text and its second, white 27-DIP time row completely. Do not add other legends, boxes, or a footer. The zero-damage state remains **DEATH ESTIMATE** / **NO RAD DAMAGE**, without any fictitious countdown.

The current source-backed 10× HP DAMAGE knob, knob bank geometry, 0–100 RAD default/rotary ring, 32-segment trefoil, 11 stage sources, stage-onset CFG behavior and 22 write leaves remain untouched. This is a presentation correction only: elapsed time uses the existing `RadiationTime(eta)` formatter with `eta = ceil(fullHP / currentSourceScaledDamage)` and assumes one hypothetical charge per second (runtime cadence unverified). Supersedes all prior separate yellow tick and white time designs for this panel. Keep both catalogs and both audits synchronized.

### 2026-10-13 — Radiation information hierarchy and HP DAMAGE center hero (CURRENT)

RadiationBalance presents two coordinated visual anchors: the established **29-DIP yellow N RAD** beneath the enlarged 32-segment ring on the left; and three equally prominent, **29-DIP bold** source-derived status values on the right, grouped as stage/damage/death-time. The headings for those values are **11.5-DIP muted semi-bold**, not microscopic 9-DIP debug captions. The actual stage interval is **13.5 DIP muted**, placed immediately under the large yellow stage value on the same left alignment. On no-damage state the longer NO RAD DAMAGE value is **25 DIP bold** to fit. Format with bounded `CreateText` at `Math.Max(1, area.Width - 32)` so long tick counts truncate locally rather than drawing into adjacent controls. Use the same three vertical tiers in wide/narrow presentations: stage label 46/16, value 76/43, range 117/81; damage label 165/115, value 192/140; death label 257/188 and time 286/215. The right panel remains compact and without its former outer stroke. Its final metric is now **one yellow estimated time**, per the latest contract above, not a separate tick count plus white time.

Above the ring/status row, the three independent source-native 270° dials are strictly left-to-right **BUILD-UP · HP DAMAGE · RECOVERY**. HP DAMAGE is the central hero, using `DrawSourceKnob(..., prominent: hero)` with `hero = i == 1`; the shared helper scales hero radius by 1.18 and its own labels/value without changing other controls. A bank of at most **606 DIP** uses 12 DIP gaps, side width = `(bankWidth - gap*2 - 18)/3`, middle 18 DIP wider, and mirrored left/right widths. The side rectangles are y=49/height181; the centered hero y=49/height188, remaining clear of the ring panel beginning y=241. Keep all knob hit rectangles tied to the actual visual radii and original source min/max/step. This supersedes any earlier equal-size knob bank or RECOVERY-center descriptions.

All earlier functional rules remain: 0 RAD default, ring-only interaction and proper 100-RAD seam, actual 99-RAD DEADLY source onset, 11 radiation stages, fixed-HP conditional preview, existing 10× HP DAMAGE upper bound and exactly 22 writer leaves. No additional legends, card frames or explanatory UI text.

### 2026-10-13 — Radiation enlarged HUD-only ring, 0 RAD idle and no rail (CURRENT)

The outer ring is **122 DIP** radius with a common pointer/paint center at panel Y+183, click/drag annulus 108–136, bezels 142/136, inner face 109/102 DIP. Render 32 original separately filling teeth and ten evenly placed 10-RAD ticks (start radius 137, end 144; 100 end 147), with exact preview RAD 0–100 independent of game CFG 99-RAD Deadly onset. Trefoil: three 66° matte solid vanes at −150°/−30°/+90°, radial span **27–96 DIP**, centered **23-DIP-radius** hub, clear 4-DIP radial gap. The icon and tooth ring are centered inside the original 388-DIP tall panel; the only numeric **N RAD** is bold yellow 29 DIP at Y+347 immediately under it. At 0 RAD no tooth and no yellow cursor is active.

The circular ring is the *sole* local preview selector: clockwise 0–100 RAD with full-turn 100 seam retention, ±1 wheel/keyboard, Home/right-click/group R=0 and End=100. It does not change saved settings or emitted CFG data. Physically remove the horizontal rail, its input and mouse-capture paths and methods, along with the former right-side RAD value. Eliminate `RADIATION LEVELS`, `RAD CONTROLS`, `RADIATION LEVEL` and the long `1 TICK/S ASSUMED · NO HEALING/PROTECTION` text. Reflow the adjacent compact stats upward, keeping source stage (NONE/0 RAD at idle), damage per assumed tick and conditional full-HP death estimate. Original side-by-side and stacked heights, three source knobs, 11 stage values and 22 CFG writer targets are unchanged. The estimation assumption remains documented (one unverified damage charge/s at fixed RAD with no healing/mitigation) despite removal of the distracting footer. Older two-input/1-RAD minimum layouts are superseded.

### 2026-10-13 — Radiation prominent stage, dynamic death ticks, HP DAMAGE 4× (CURRENT)

In the native Radiation System 270° knob bank, HP DAMAGE ranges **0.00×–4.00×** with step 0.01 and 1× reference. It continues to scale each of 11 original effects; no CFG source/writer changes. In RAD CONTROLS, **ACTIVE STAGE** is drawn as 10.5 DIP bold primary text and the stage itself as 18 DIP bold accent. The original RAD stage interval remains right-aligned; no extra card or space is allocated.

Omit the former right-side **MAX N HP** label entirely. For positive damage, the conditional time readout header reads **DEAD AFTER N TICKS IN**, with the existing ~time below (N = `ceil(HealthMaxHP / effectiveStageDamage)`). For zero damage use **DEATH ESTIMATE** and **NO RAD DAMAGE**. Keep **1 TICK/S ASSUMED · NO HEALING/PROTECTION** at the foot to identify the approximation, not measured gameplay cadence. Preserve 32 segmented dial, no card outlines, native controls, fixed-level RAD selection, panel geometry and UI audit parity.

### 2026-10-13 — Trefoil audit geometry correction (CURRENT)

`tools/audit_radiation_damage_profile.py` must validate the currently implemented HUD radii (inner vane **25**, outer vane **89**, center hub **21**, separation **4** DIP), not the retired 17-DIP inner root. Keep one authoritative set of geometry checks and no duplicate outer assertion. Other rendered controls and cardinality (**32** perimeter segments) do not change. The stale assertion was a false-positive audit failure, not evidence of incorrect WPF rendering. This section only updates the visual-control acceptance criteria.

### 2026-10-13 — Borderless RAD cards with gamer-facing tick damage / full-HP timing (CURRENT)

RadiationBalance: draw both existing outer rounded rectangles as grouping fills only (panel, null, profile / area); keep their original dimensions and the complete internal ring bezel. No outer card strokes. The title RADIATION LEVELS and RAD CONTROLS remains. Omit top-right 1–100 RAD and FIXED RAD, but do not hide the actual selected RAD on the rail.

Readouts in RAD CONTROLS: **DAMAGE PER TICK** (current source radiation effect amount × live HP DAMAGE multiplier); **FULL HP → 0 · EST. TIME** (time required to exhaust full HP under fixed radiation, one hypothetical damage tick each second); right-side **MAX N HP**; footer **1 TICK/S ASSUMED · NO HEALING/PROTECTION**. These labels must not imply verified permanent-effect repetition: maintain the existing discrete ceiling of HP / effective damage and NO RAD DAMAGE for zero. Keep unchanged native knob mappings, 32 HUD segments, source-staged thresholds, input hit rectangles, responsive layout and narrow typography. Tests must reject the old frames and obsolete caption strings.

### 2026-10-13 — 32-tooth Radiation HUD face with detached center (CURRENT; overrides previous 48-tooth geometry)

**RadiationBalance visual primitive (AggregateVisualControl.cs):** 32 separately stroked annular segments on the same radius-113 track. Preserve partial tooth activation at exact integer RAD without snapping or changing hit tests. Exterior marks are rendered at every **10 RAD through 100**, equally spaced and without numeral captions; 100 has the gold accent. Do **not** render an additional 99 mark: 99 is an underlying source stage boundary, not a calibration tick, and must stay intact in the stage/damage calculation. Decorative perimeter pitch is 100/32 RAD with the existing 0.36 RAD gap.

The trefoil has three solid 66° blades at −150°/−30°/+90°, radial span **25–89 DIP**. Its **21-DIP-radius solid hub** is detached by **4 DIP** from each blade root and drawn in the same matte ink. The icon stays centered at RadiationDialCenterY=194 in both wide/narrow cards; keep existing 388-DIP frame, 113-DIP cursor circle, dark bezels and no central readings. This supersedes all earlier 48-tooth, vane-overlap and 99-highlighted exterior-tick guidance. UI catalog, project consistency checks and radiation source-profile tests must all enforce the same values; CFG editor bindings, RAD preview, right-hand rail and conditional HP tick estimate stay unchanged. The source-stage threshold loop must not be mistaken for the renderer's visual tick loop when auditing.

### 2026-10-13 — Balanced Radiation instrument and discrete-tick stat readout (CURRENT)

The main HUD-like Radiation icon is the only visual feature of the left ring card. Keep 48 segmented teeth with a *partially illuminated last tooth* for exact whole-number RAD 1..100, ten exact source threshold positions without numbers, and a centered trefoil of three full filled blades (outer radius 89 DIP / solid hub radius 18 DIP). Place the **same radial center offset `RadiationDialCenterY=194`** in renderer, scrub gesture and hit-test; all use the ring's 113-DIP radius, with click tolerance 100..127 DIP. Preserve the dark double-bezel/chrome, soften trefoil ink to 82% for an industrial neutral face, and use subtle dark blade edges without holes. The dial is visually centered inside the 388-DIP card. Remove the lower technical footnotes and verbose right-hand header instruction; retain only `RADIATION LEVELS` and `1–100 RAD`. No central number or duplicate axis labels. These choices supersede the previous y+181 center and two lower text captions.

The right-side RAD CONTROLS card continues to use just one rail and readout. Active stage, exact threshold interval and current editor-scaled CFG damage remain independently visible. The **EST. HP ZERO · 1 TICK/S** statistic now shows a *discrete* conditional tick count rounded **up** to the next whole second, `ceil(MaxHP / damagePerTick)`, with displayed footer `FIXED RAD · NO HEALING OR PROTECTION`; show NO RAD DAMAGE when the edited global HP DAMAGE is zero. This reflects a 1-s source cadence default and player observation, *not* verified engine repeat/permanence. BUILD-UP/RECOVERY remain source knobs but are deliberately ignored by a fixed-level HP projection. No other controls/writer/serializer/game HUD are modified.

The project consistency audit must key to the **current** source-backed UI, not literal text removed during previous approved redesigns. Current Survivor/EQUIPMENT presentation is 35/0 visible, total visible 149; Core Health and Hunger/Fatigue use `DrawCoreResourceRuler`, Stamina uses `DrawMovementLimitRuler` and 323-DIP board, Aiming Regen Penalty is the current label, consumable full-cost and partial-cost effect labels include **ENERGY DRINK**, gain knobs say **STAMINA GAIN**, shared native knob signature includes `prominent`, and Anomaly Damage explains **FINAL** and **BASE** in its existing combined view. Audit test targets must preserve semantic source alignment and catch actual regressions without requesting deleted functions. Still requires local WPF visual confirmation.

### 2026-10-13 — Radiation solid fullscreen trefoil and single rail control (CURRENT)

**Renderer anatomy locked after actual WPF screenshot feedback.** In `AggregateVisualControl.cs`, the existing in-game HUD-inspired 48 separate perimeter teeth still fill clockwise at integer preview RAD 1–100, on the main 113-DIP radius, with the original 10 authored RadiationMechanics boundaries preserved as **unnumbered short ticks**. Remove every perimeter numerical threshold label. Inside the 94-DIP instrument-face radius, draw one large **solid unperforated** trefoil centered precisely at the dial center: vane outer radius 89 DIP, inner radius 17 DIP, vane spans 66 degrees, three angles −150°/−30°/+90°, plus a filled 18-DIP center disc that overlaps all vanes. No dark pinholes, small circle cutout, central selected RAD number or text `RAD`. The live numeric RAD selection is only in the neighboring statistics/control panel, not superimposed on the icon.

**RAD CONTROLS:** eliminate both the painted **+ / −** 36-DIP buttons and their entire helper/hit-test/event branches (`RadiationStepButton` / `RadiationStepHit`). The user selects RAD by dragging the now longer single horizontal rail (x=card.Left+22, width=card.Width−44) or directly clockwise on the segmented ring; keyboard/wheel still step 1 RAD, Home/End reach 1/100 and right-click resets preview to 1. Remove decorative endpoint labels 1/100 under the rail. The numeric RAD shown above the rail, current original source damage stage and exact range, multiplier-scaled CFG DAMAGE / CHARGE, and fixed-level EST. HP ZERO remain. Native CFG editor source knobs at top unchanged, no new parameter IDs, no game HUD edit. Keep responsive panel geometry and one-second-charge hypothetical timing disclaimer.

**Regression rules:** both audit scripts should fail for any reintroduced dial threshold numbers, radial numeric center, vignette pinholes, step button methods/painted buttons, rail-end 1/100 text, or a source-mapping change. Preserve the single shared `_radLevel`, 48-tooth progressive lighting, actual radiation thresholds, original 22 radiation CFG writer edit points, source knobs and no-playback timeline policy. This section supersedes the previous center-number/mini-glyph/+− sections.

### 2026-10-12 — Radiation HUD icon dial: 48 segmented teeth + vector trefoil (CURRENT)

**Implementation anatomy.** `AggregateVisualControl.DrawRadiationBalance` retains the 606-DIP / three-column centered source knob bank (BUILD-UP, RECOVERY PTS/S, HP DAMAGE) and two existing responsive content cards. The left **RADIATION LEVELS** card now uses the player's supplied game HUD radiation-icon image as inspiration: weathered recessed circular bezel (outer radius 132 DIP, rim radius 126 DIP, inner rims 101 and 94 DIP), 48 dark-grey radial teeth at **radius 113 DIP / stroke 13 DIP**, and three light radiation trefoil vanes in the center. **DrawRadiationHudSegments** and **DrawRadiationHudTrefoil** are WPF vector operations without image assets or game HUD edits.

**Rendering rules.** `RadiationHudSegments=48`, `RadiationHudSegmentGap=.36` (RAD units). Pitch=`100/48`, each segment's start=`i*pitch+gap/2`, end=`(i+1)*pitch-gap/2`. Draw every unlit tooth then overlay gold only through `min(end,selectedRad)` if that is greater than start. The last active tooth may be partially lit; never quantize the actual preview RAD to segment count. At 100 all 48 gold teeth are complete with their intentionally dark gaps. Preserve pointer dot and direct track hit distance 100–127 DIP, one 360° clockwise rotation from 12 o'clock, selected whole-number 1–100, and captured seam behavior. Draw authentic unrounded stage thresholds at 10/20/30/40/50/60/70/80/90/99 independently of the tooth positions; 99 receives accent-colored exterior marker.

**Trefoil geometry.** Three vector blades spanning 60 degrees each, oriented −150°, −30° and +90°, annulus inner radius 14 / outer radius 40 around a location 26 DIP above the dial's center. Neutral bright blades, subdued/dark inset and black/soft perforation marks echo the in-game icon. The large selected gold RAD integer sits at dial center y+43; a compact `RAD` caption sits y+68. No per-stage CFG value labels or current damage calculations overlay the center; this is explicitly a HUD-like inspector, not the live game's UI. Header/right caption: `DRAG RING · 1–100`. Lower left-card microtext: `11 CFG STAGES · 99 RAD DEADLY` and `HUD-STYLE PREVIEW · NOT GAME HUD`.

**Stats, interactions, source separation.** All actual source data stay in the adjacent **RAD CONTROLS** card: fixed preview level, actual staged effect, **stage RAD interval on the same baseline**, live current source × HP DAMAGE readout, and conditional full-HP `EST. HP ZERO` (still assumed one permanent damage charge per second; engine cadence not verified). The card's horizontal rail and −/+ are **not** duplicate CFG controls; they edit the *same ephemeral* `_radLevel` as the circular track. Native HP DAMAGE is the only editor of 11 source effect magnitudes (22 CFG writer leaves). The built-in BUILD-UP/RECOVERY knobs do not influence the fixed-RAD estimate; original Max HP remains read-only. Mouse/wheel/keyboard semantics, copy/reset/drag controls, base preset state, responsive 388-DIP wide / 272-DIP stacked card, 641/925-DIP overall height and field-free preview all remain consistent. Retired simulation and timeline never return.

**Audit lock.** Both `tools/audit_radiation_damage_profile.py` and `tools/audit_project_consistency.py` must reject regressions to the smooth analytical stage ring, loss of 48 tooth graphics, trefoil, partial last tooth, original threshold values, source effects, same-track scrubbing or native knob behaviors. The old documentation describing large text clusters inside the dial and a continuous gold stage arc is historical and superseded. Wine visual/layout acceptance remains required.

### 2026-10-12 — RAD level inspector and static HP-zero estimate (CURRENT; supersedes playback layout)

The three source-native Radiation knobs retain the same independent 270° geometry, hover, default/reset, wheel and keyboard interactions. The main **RADIATION LEVELS** circumference stays the 13-DIP single primary pointer surface, filled clockwise to the selected 1–100 RAD, with source-exact angular splits and numbers. Center caption is **SELECTED RAD**, the active source stage, its original threshold range, and its damage magnitude × live HP DAMAGE. Selected RAD remains a local state, NOT a source-backed fourth knob or live in-game reading.

Remove the retired **RADIATION SIMULATION** / **RADIATION TIMELINE** panels, FIELD/START/RECOVERY preview selectors, animated playback, 10× speed, TO 99 RAD chart, mock HP decay, dispatcher timer and all stale keyboard/gesture hit targets. In their place, render **RAD CONTROLS** side by side with the ring when width >=800 DIP, otherwise below it. The panel includes a compact, aligned 1–100 RAD horizontal rail and its **−1 / +1** buttons, selected numeric RAD, active stage label, scaled **CFG DAMAGE / CHARGE** and conditional **EST. HP ZERO**. The rail and ring always display/control the same integer value; the gold current-number convention applies. Pointer capture is independent for the native ring and compact RAD rail. Wheel/arrow ±1, Home 1, End 100 work without changing game settings; right-click resets preview to 1.

**Estimated HP zero** assumes fixed selected RAD, full HP from current Health Max HP source (fallback 100), source-effect damage × currently edited HP DAMAGE multiplier, exactly one hypothesized repeating damage charge each second, and no healing/mitigation. Zero effective damage shows **NO RAD DAMAGE** instead of infinity or a fake clock. Label the assumption *inside the RAD panel* as `ASSUME 1 CHARGE/s · NO HEALING`; actual in-game repeat cadence is unverified. BUILD-UP and RECOVERY remain CFG editors and intentionally do not enter this fixed-level calculation. All 22 existing radiation damage writer leaves preserve their original source magnitudes. In particular L10 38.67 > DEADLY 20; the displayed estimate at 99 RAD can be longer than at 90 RAD under this simplistic model.

Geometry: 388-DIP ring card starting y=241, radius=113; right-hand controls card 388 DIP in >=800 DIP layout or **272 DIP stacked**, shared rail/step hit rectangles, panel root height `RadiationBoardHeight(width)` **641 DIP wide / 925 DIP narrow**. Keep compact typography; no duplicated timeline, synthetic source IDs, inoperative buttons or redundant long text inside UI. Source/native interactions and preset writer are unchanged. Older historical sections describing separate outer ring, simulated fields, playback, 184-DIP simulator and 202-DIP timeline are all superseded.

### 2026-10-12 — Radiation wheel C# scope regression fix (CURRENT)

In `AggregateVisualControl.OnMouseWheel`, the preview-only ring branch uses `radWheelDirection` (±1 per notch), while the existing source-native knob branch retains its own `direction`. These local variables must not reuse one identifier within nested and enclosing blocks (CS0136). Neither gesture mapping nor the 1–100 clockwise ring, preview stage inspector, knob editing, tooltip, model, responsive geometry, or CFG output changes. The source build must succeed before declaring the visual interaction verified.

### 2026-10-12 — Radiation clockwise native-ring scrubbing with active CFG damage (CURRENT)

The 13-DIP RADIATION LEVELS circle is now a **single shared input/feedback surface**. All 11 genuine stage arcs remain low-contrast beneath the live gold fill; clockwise selection paints that SAME circular rail proportionally from 12 o'clock to the chosen RAD, with a small aligned knob/handle. The old 4.5-DIP auxiliary outer ring is retired. At 100 RAD draw the entire circle explicitly so the start/end seam is never omitted. Keep original ring radius 113 and original 360-degree 0–100 radial mapping: 10 RAD is 36°, 50 RAD 180°, 99 RAD 356.4°. The 1-RAD click begins the nearly empty fill; clockwise arrival at 100 closes it.

Interaction: hit-test distance 100–127 DIP from the ring center, drag captured on the native ring, move ignored outside its bounded annulus, integer 1..100 selection, wheel/arrow ±1, Home=1, End=100. A 12-o'clock initial click resolves to 1; while a captured drag reaches the end of a clockwise revolution, seam state retains 100 instead of jumping back to 1. Right-click resets the preview to its selected START RAD (possibly 0). Ring preview selection and the main PLAY/PAUSE timeline remain separate from source-backed edit knobs, their writes and preset values. Source knob edits rewind the hypothetical run but preserve the current selected level.

The center reports selected **RAD / 100**, original active stage title and threshold interval, live `CFG DAMAGE` amount (author-original stage value × current HP DAMAGE source, yellow only if changed), then NEXT threshold or FINAL STAGE. Exact breakpoints: no damage at 0, LIGHT 1–9, MED 10–19, STRONG 20–29, L4=30–39 through L10=90–98, DEADLY=99–100. The authentic last stage is **20**, less than stage 10 **38.67**. All 11 small printed values inside the ring also update with the same HP DAMAGE multiplier. Do not reinterpret those effect values as experimentally verified damage per second. The separately labeled MODEL HP ZERO timeline is intentionally still a hypothetical one-charge-per-second/no-healing estimate. No extra cards, explanation blocks, full-width inputs, C# parameter IDs or CFG writers are introduced; original source knobs remain compact.

### 2026-10-12 — Radiation interactive ring, playback and explicitly estimated HP death (CURRENT)

The original compact three source-native BUILD-UP/RECOVERY/HP DAMAGE knobs stay independent and use the established label/rail/yellow-value design. RADIATION LEVELS retains its proportional original 360° threshold/effect-value circle, while a **gold narrow progress outline and active dot** indicate the preview-only value. Pointer scrubbing on the outer circumference (101–130 DIP from center), wheel, keyboard arrows/Home/End change the preview's exact 0–100 RAD start; right-click returns to the START RAD selection. The center shows **SIMULATED N RAD**, range guidance and conditional HP / Max HP (from the existing Health parameter, read only). This is not a fourth native parameter, not an automatic reading from the game, and never written into presets/CFG.

In RADIATION SIMULATION, 3 original FIELD/START/RECOVERY scenario selectors remain compact (narrow row/wide column). Two short adjacent buttons PLAY ×10/PAUSE and RESET occupy space below these selectors; keyboard Space when the ring is selected also toggles playback. Animation advances 10 model seconds per actual second on the WPF UI dispatcher and stops at the hypothetical HP-zero result or, if non-lethal, a filled 100-RAD ring. Restarting from an already completed HP-zero playback rewinds; RESET returns to the selected scenario start. Scenario choices and source-value changes to BUILD-UP, RECOVERY and HP DAMAGE rewind playback; a stationary non-damaging model never starts the timer. Scenario-choice changes deselect any custom initial RAD only when START RAD itself changes; other choices preserve the custom ring start. Off-screen/unloaded views stop their active playback timer; no background simulations run.

The 202-DIP RADIATION TIMELINE has two compact status rows: **MODEL HP ZERO** estimate and HP remaining, then **TO 99 RAD** estimate and current RAD. Its lower 0–100 line retains exact stage markers and sparse time captions; a tiny start/current dot pair and gold segment show simulated progression. Estimated damage integrates source stage magnitudes × current HP DAMAGE multiplier from the initial preview RAD, using 1 RAD as onset and 99 as Deadly. Assumptions: constant net RAD gain (field rate × current BUILD-UP − optional RECOVERY), full HP from current Health Max HP source or default 100, one *hypothetical* source charge per second, zero healing/protection. Runtime permanent-effect repeat timing is **not established**; the displayed HP-zero time is a conditional mathematical model, not a proven time to die in STALKER 2. Direct 9000-point RadBlock hazard at 2.7 seconds is excluded even when deadly field presets are selected. No false claim that Deadly source 20 is higher than Level 10 38.67.

Geometry shared by rendering, hit detection and MeasureOverride: ring 388 DIP from Y=241; simulation 388 DIP wide, 184 DIP narrow, playback buttons wide y=+270 and narrow y=+109; timeline 202 DIP, threshold rail y=+111, model warning y=+182. Total board height = 855 DIP (>=800 width) or 1051 DIP (narrow). Ring drag capture is independent of native knob drag capture. The real-source knob bank, individual right-click reset, wheel, keyboard, preset and writer remain unchanged. Older read-only-ring, 122-DIP simulation, 172-DIP timeline and NO HP/DEATH ETA rules are historical and explicitly superseded. Do not introduce additional explanation boxes into UI; evidence caveat stays one line inside timeline.

### 2026-10-12 — Radiation keyboard compile fix (CURRENT)

The Radiation Simulation keyboard handler uses a distinct local `simulationDirection` instead of shadowing the native slider's `step` variable in `OnKeyDown`. This resolves C# compiler error CS0136 without changing simulation selection, key direction/step size, CFG-backed knob keyboard editing, hit testing, tooltip semantics, writer mappings, or compact visual layout. Keep these two distinct concepts separately named when modifying this method.

### 2026-10-12 — Radiation preview focus and tooltip cleanup (CURRENT)

The scenario-only FIELD / START / RECOVERY buttons keep their own selected preview control but release keyboard selection when the user wheel-edits or right-clicks a real CFG-backed knob; subsequent keyboard arrows affect the native knob, not the previous preview. The model-only tooltip clears when the pointer leaves the scenario buttons, with normal parameter tooltips restored by their existing native hit logic. This is a presentation/input-consistency correction; source CFG mappings, model equations, emitted presets and responsive dimensions are unchanged.

### 2026-10-12 — Radiation three-part visual and source-safe simulator (CURRENT)

Current RadiationBalance composition: original three native editable 270° rotary knobs remain in one row, then a compact, complete 360° Radiation Levels dial and independent Radiation Simulation scenario card in **two columns at width >=800 DIP**. At smaller widths, dial is followed by three horizontally grouped scenario-choice buttons. A read-only horizontal Radiation Timeline appears beneath both. The ring card remains full-circle 0–100 RAD with 10 genuine proportional source-level cuts (10,20,30,40,50,60,70,80,90,99) and authored damage values including Deadly=20, NOT a current player radiation reading. The display radius expands to 113 DIP; damage values have radial offset 91 DIP, threshold labels 143 DIP. Centered 99 RAD · DEADLY / CFG DAMAGE summary replaces the previous long bottom edge-to-edge label pair. Main warning still says CFG EFFECT VALUES · NOT A DEATH TIMER.

The simulator has real input interaction for three local-only options: FIELD PRESET (seven real original rates 1,3,6,33,50,1,1 RAD/s), START RAD (0/25/50/75), and PASSIVE RECOVERY (ON/OFF). Mouse click, wheel, selected arrow keys/Space/Enter advance values; right-click resets scenario input. These are preview choices, not controls in the CFG family, cannot alter source knob values or be serialized in presets, and have no extra source keyboard/right-click/reset target. The timeline uses assumed net RAD/s = max(0, fieldRADperSecond × current difficulty Build-up scalar − optional current passive Recovery), clamping non-positive rates to NO NET BUILD-UP, then estimates only conditional threshold crossing times to 99 RAD. Label all outputs MODEL ONLY; never call time-to-99 an HP death clock, and explicitly exclude RadBlock's independent direct damage, armor, falloff, cures and regeneration. True radiation effect charge cadence is still not proven.

Geometry: profile top=241 height=388; scenario compact height=122; timeline height=172; gap=12. Calculated board height = 825 DIP at width>=800, or 959 DIP below 800. Frame geometry, simulation choices' clickable bounds, timeline rail and MeasureOverride share the same calculations. UI source three-knob row remains Y49..230 unchanged. Previous 613-DIP single-card ring and previous 395-DIP horizontal bars are historical. Static auditors must check stage/parsing correctness, source mapping and input independence; Wine visual test pending.

### 2026-10-12 — Radiation threshold ring audit decimal parser fix (CURRENT)

The actual 360-degree C# ring uses the audited values `10.0 ... 99.0` and was already correct. The Python regression auditor incorrectly tokenized each decimal as two integers (`10.0` became `10, 0`), causing a false assertion failure before publish. `tools/audit_radiation_damage_profile.py` now parses complete numeric literals with `[0-9]+(?:\.[0-9]+)?` as floats, asserts precisely the same ten native radiation thresholds, and uses a tolerance when checking the 99 RAD -> 356.4-degree mapping. Do not modify source threshold coordinates, radiation UI, CFG values, controls, or writer to work around this test-only defect. Pull and rerun `python3 tools/audit_radiation_damage_profile.py` before publishing.

### 2026-10-12 — Radiation full-circle segmented knob (CURRENT)

The only new element is a NONINTERACTIVE closed annular dial under the existing three interactive 270-degree BUILD-UP, RECOVERY and HP DAMAGE knobs. The full 0–100 RAD circle uses a WPF StreamGeometry ArcTo per CFG state range, starting vertically at 12 o'clock and sweeping clockwise. Draw ten crisp split ticks at source-confirmed 10,20,30,40,50,60,70,80,90 and 99 RAD, with label positions calculated directly from RAD/100 rather than an invented evenly spaced stage count. The 99–100 RAD segment must be just 3.6 degrees; put its Deadly damage value in the footer for readability. Other ten source magnitudes are shown as small numeric labels anchored at true arc-sector centers. Native radiation damage first starts at 1 RAD: mention this explicitly at the center while keeping user-approved cut positions unchanged.

The ring is not a live in-game meter, death countdown, or new editing affordance. Its source stage values use the unchanged live HP DAMAGE multiplier, and source amounts turn gold only when that input is modified. For explicit meaning: the center says RADIATION / 0–100 / RAD / HP LOSS AT 1 RAD; bottom retains CFG EFFECT VALUES · NOT A DEATH TIMER. No new knobs, clock labels, tooltips pretending to know runtime RAD, or alternate values for the independent RadBlock 9000 hazard.

Geometry: RadiationProfileTop=241, RadiationProfileHeight=360, total RadiationBoardHeight=613; radius 95, threshold caption radius 121, source value radius 73, dial centerY=profile.Top+165. The three real 270-degree knobs at Y=49..230 retain their native input, reference and source ownership. Supersedes the previous 142-DIP horizontal damage bar chart and 395-DIP panel height.

### 2026-10-12 — Radiation mechanics audit does not authorize a death ETA (CURRENT SOURCE INTERPRETATION)

See [RADIATION-CFG-DEEP-AUDIT-2026-10-12.md](RADIATION-CFG-DEEP-AUDIT-2026-10-12.md). The radiation damage-stage strip has verified **RAD thresholds 1 through 99**, 11 CFG damage magnitudes, and an independent field hazard RadBlockFieldDamage=9000 (2.7s source charge). Inherited TimePerCharge=1 in EffectPrototypes is NOT the same as a proven runtime damage-per-second rate. Keep the previously approved RadiationBalance **395-DIP native three-knob + read-only profile** architecture. This source audit modifies no rendering layout, controls, source mappings or writer.

### 2026-10-12 — Radiation Damage Stages: audited stage-by-stage source profile (CURRENT)

`RadiationBalance` stays a single independent source-native three-knob row at Y=49..230 (`BUILD-UP | RECOVERY | HP DAMAGE`), where RECOVERY remains absolute `PTS/S`. Add one bounded, **read-only** 142-DIP panel at Y=241 called **RADIATION DAMAGE STAGES**. Ten evenly spaced small level markers **LIGHT, MED, STRONG, 4–10** appear with their actual dynamically scaled source values beneath, followed by a **separated DEADLY effect** marker to avoid implying that its authored 20.0 damage exceeds level 10's 38.67. Use actual untouched source coefficients from the 22 audited paired min/max entries: **0.2, 0.3, 0.48, 0.816, 1.468, 2.2, 4.18, 8.37, 17.58, 38.67 | DEADLY 20.0**. Bars are proportional to a common source magnitude (not elapsed time); current source value = original prototype amount × the live `survival.radiationDamage` scalar. Changed numbers can be gold only when that CFG scalar differs from reference. These authored damage quantities are **not proven as HP/s, radiation points per second or a periodic tick value**.

The lower caption states `CFG EFFECT VALUES · NOT A DEATH TIMER`; do not supply an estimated time to death, dose buildup phases, immunity thresholds or safe-to-dead timeline. No user-configurable time axis is derivable just from difficulty Radiation_AccumulationSpeed (multiplier), Player.DegenRadiation (points/sec), and 11 independent damage effect ValueMin/Max pairs. UI is source-backed without claiming complete runtime radiation transition timing. Native knobs keep exact input ranges, hit targets and source ownership. Update `RadiationBalance` measurement to `RadiationBoardHeight = RadiationProfileTop(241) + RadiationProfileHeight(142) + 12 = 395 DIP`. No new scroll panels, full-width editable cards, duplicate sliders or altered source/preset CFG semantics; historical 242-DIP and no-derived-chart UI notes are superseded by this approved read-only profile.

**Project-wide consistency gate update (same current contract):** `tools/audit_project_consistency.py` now checks the updated `RadiationBoardHeight` formula and the rendered `RADIATION DAMAGE STAGES` read-only graph, rather than asserting the retired fixed 242-DIP knob-only panel. Source knob checks, RECOVERY PTS/S unit checks, all radiation CFG routes and native input constraints remain locked; independent source-value parity is additionally checked by `tools/audit_radiation_damage_profile.py`.


### 2026-10-12 — Starvation dial bounds and exact source steps (CURRENT)

`StarvationTimeline` top center **HP DAMAGE PER TICK** remains the sole prominent dial, but its real catalog range expands from `0..8` to **`0..10 HP`**, step **`0.5 HP`** using `slider.stepMode="absolute"`. The neighboring **DAMAGE EVERY** native dial narrows from `1..20` to **`1..10s`** in **`1s`** steps; its unchanged vanilla 10s endpoint is at the right-hand extreme. No altered dial/track layout or added captions: min/max, actual tick marks, arc mappings, pointer/wheel/keyboard snapping, and grey baseline markers all follow the revised source bounds. The first PENALTIES START dial stays 0–6 seconds. The full-health/no-healing starvation countdown remains derived from the true current sources rather than any independently imposed 15-second-to-hour constraint.

Catalog values remain `HungerNegativeDamage.ValueMin|ValueMax` (4 vanilla HP) and `HungerNegativeDamage.TimePerChargeMin|TimePerChargeMax` (10 vanilla seconds), with the same Master-only dependency. Legacy preset inputs above new ceilings clamp; two lower native faders, three-knob hero styling, WPF render hit rectangles, parent toggle, source writer, preset schema and timeline remain intact. New contract tests assert both endpoints/steps and actual generated CFG output at changed extremes. Any older 0–8 HP / 1–20s examples are superseded.

### 2026-10-12 — Central Starvation damage dial uses hero prominence (CURRENT)

Within `StarvationTimeline`'s native 270° three-knob bank (`PENALTIES START | HP DAMAGE PER TICK | DAMAGE EVERY`), call `DrawSourceKnob(..., prominent: knobs[i].Id == "survival.starvationDamage")` so **only the middle real HP-damage source** uses the existing hero styling: nominal **1.18× arc radius**, 7-DIP rail, 10.7-DIP heading, and increased source-value font. Radius and selection/hit geometry still clamp to the current centered **606-DIP maximum row / three equal cells**; don't enlarge or shift neighboring source knobs, change group width, height or gap. Preserve actual HP and seconds labels without introducing `x` readouts, Base badges or explanation blocks. `DrawYourWeaponsKnobs` keeps its own Headshot Damage prominence. All five Master Starvation native inputs, read-only tick strip and `STARVATION KILLS IN` raw-HP/no-healing formula remain unmodified (including the user's accepted time range). Native step, wheel, drag, keys, disabled state, source references, R reset, presets and CFG writes are unchanged.

### 2026-10-12 — Starvation source-native knob trio and dual lower faders (CURRENT)

`StarvationTimeline` keeps its single toggle, five source-backed values and unchanged read-only tick/HUD preview. Under the checkbox (Y=52..91), **three independent native 270° knobs** at Y=106..287 display `PENALTIES START` (seconds), `HP DAMAGE PER TICK` (actual HP) and `DAMAGE EVERY` (seconds). Source IDs respectively `survival.starvationPenaltyDelay`, `survival.starvationDamage`, `survival.starvationDamageInterval`; 12-DIP gaps and bounded **606-DIP** total group. Use `DrawSourceKnob` in raw-unit mode **without the positive-prefix normally applied to consumable medicine**. Its original native step/range, subdued Base reference tick, changed-only gold current digits, angular drag/wheel/keyboard/right-click and Master-disabled behavior must all apply. No ghost slider for HP damage remains below.

At Y=299 starts the unchanged **176-DIP** source-derived 3-tick timeline + `STARVATION KILLS IN` display. At Y=487 are the two remaining real independent Master sliders, **EXTRA STAMINA COST** and **HEALTH RECOVERY BLOCKED**, each in its own 80-DIP compact horizontal card, centered, capped at 370 DIP, separated by 12 DIP. They always sit side by side at the minimum actual host width 520 (ignore general MasterCardBank's 672-DIP breakpoint). Shared render/measurement constants yield total height 581 DIP, leaving sufficient bottom space. No CFG manipulation, new sources, dependency bypass or changes to source step/presets. This is the CURRENT Starvation composition and supersedes the obsolete timing-card/effect-card arrangement.

### 2026-10-12 — Starvation Kills In read-only HUD (HISTORICAL; superseded by 2026-10-13 single-line HUD)

`StarvationTimeline` retains three passive dot markers (numbers ABOVE the rail), phase names, timestamps, source-accurate `3 TICKS / N RAW HP` heading and its five native Starvation controls. The previous footer sentence becomes a **41-DIP bounded two-row read-only HUD** inside a **176-DIP** preview. Left label `STARVATION KILLS IN` above `ESTIMATE · NO HEALING`; bold middle `~48s` at 16 DIP; right `15 TICKS` over `FULL 100 HP` (dynamic values). Bounded timer text avoids collision with the right values on the minimum-width host. A thin accent edge and neutral divider organize the row without adding redundant prose or clickable elements. Time is neutral at reference, gold only when a contributing CFG/Health Max HP value is modified, and muted when OFF with `IF ENABLED · ESTIMATE` sublabel. Zero-damage and unavailable inputs show short appropriate non-countdown status strings.

The same **raw, full-health, no-healing** formula remains: `K=ceil(health.maxHP/starvationDamage)`, `T=starvationPenaltyDelay + K*starvationDamageInterval` measured from underlying starvation-bundle activation. This is not a simulation or guarantee of actual death; other active mechanics, HP protections and regeneration are excluded. Observe health.maxHP read-only and never reset it with Starvation. The effect cards shift down by the same `StarvationPreviewHeight=176` measurement used for rendering. All five source parameters and toggle dependency/CFG/preset inputs remain identical. Supersedes the prior 152-DIP one-line readout, not the original three-tick source timeline.

### 2026-10-12 — Starvation full-HP preview and uncluttered tick markers (HISTORICAL; footer superseded)

`StarvationTimeline` keeps the same parent switch, **2 native timing sliders**, **3 native effect sliders**, fixed three-tick read-only visualization and the `3 TICKS / N RAW HP` header. Timeline frame is **152 DIP** with its native markers at +75 DIP. Tick numbers are **above** the rail (+49 DIP), never inside the dots; tight spacing merges ordinal text to `1–3` without changing the source times. Times sit below the rail; 0s and START occupy their own lower band. The final +130 DIP line states **FULL X HP → 0 IN ~T · K TICKS (RAW, NO HEALING)**, or its zero-damage/unavailable fallback. No slider state or tick labels overlap this line; the effect bank follows the common `StarvationPreviewHeight` layout value.

`X` comes from the independent live `health.maxHP` source (25–200 HP), **read-only and subscribed** to rerender on changes; it is not a Starvation family member, cannot receive tick-marker interaction, and is excluded from Starvation R/reset. `K = ceil(X / starvationDamage)`, `T = starvationPenaltyDelay + K × starvationDamageInterval` from the moment the underlying bundle triggers. This is **hypothetical unmitigated full-HP damage** only, not an assertion about runtime health loss, healing, resistance, indefinite hunger status, or an actual death event. If parent mechanics are OFF, the readout is neutral/muted and prefixed `IF ENABLED`; if tick damage is zero it shows no lethal countdown; zero interval or missing health capacity does not manufacture an estimate. All original source parameters, presets, dependency guards and writer operations are untouched. Previous 124-DIP strip sizing and no-estimate restriction are superseded by this specifically approved arithmetic projection.

### 2026-10-12 — Hero Headshot Damage knob and Starvation Timeline v2 (CURRENT)

**Your Weapons / Headshot Damage:** the central **HEADSHOT DAMAGE** source-native 270-degree knob is the group's visual hero: its circular radius and native rail are **18% larger** than the two neighboring WEAPON DAMAGE and JAM FREQUENCY knobs, its current value is slightly larger, and its own label has modest emphasis. The group stays compact, centered and bounded; two neighbors remain their previous size. The shared `DrawSourceKnob` renderer has an optional `prominent` presentation flag used for `combat.playerHeadshotMultiplier` in `DrawYourWeaponsKnobs` and, under the newer Starvation contract, only `survival.starvationDamage` in `StarvationTimeline`. Arc input range, real tick marks, native source step, selected-difficulty reference indicator, position/value mapping, hit target, edit gesture, wheel and keyboard precision, right-click reset, presets and CFG patch writer are unchanged. Do not increase the width of all three knobs or create a new master slider.

**Master / Starvation Penalties:** the read-only DAMAGE TICK TIMELINE becomes an informative **124-DIP phase strip** without turning tick markers into editable sources. Keep its parent STARVATION MECHANICS toggle, two editable timing cards (**PENALTIES START**, **DAMAGE EVERY**) and three editable effect cards (**EXTRA STAMINA COST**, **HP LOST PER TICK**, **HEALTH RECOVERY BLOCKED**) intact. A single compact header at top right reads **3 TICKS / N RAW HP**, with N = 3 × the genuine HP LOST PER TICK value (unmitigated source-event sum, not predicted effective health loss). A neutral **DELAY** phase is shown before the configurable start marker where there is space; a softly highlighted **DAMAGE WINDOW** and three numbered circular ticks follow it. Display source-correct elapsed timestamps below the three ticks when they can fit, retaining the final timestamp even when intermediate ones would overlap, and **START Ns** beneath the actual delay marker. The background fades to the same neutral OFF styling as other Master controls whenever the mechanics toggle is off; no fake live-game simulation, SAFE-window claim, invented resistance/HPS or extra descriptions. Vertical layout measurement and rendering share the `StarvationPreviewHeight=124` constant, with the three native effect cards moving down 44 DIP to avoid collision. Keep read-only markers and all original underlying CFG sources. This supersedes the former 80-DIP single-rail, dot-only Starvation preview. Local publish/Wine acceptance pending.


### 2026-10-12 — Water/Energy Drink accents, centered medicine trio and uniform Master OFF styling (CURRENT)

**Energy Drink Fatigue Relief has no blue secondary line.** It uses only the normal gold/neutral primary ruler, matching other uncolored fatigue controls. Blue underlines remain reserved for the distinct Energy Drink stamina-cost duration effects (light blue for -100%, dark blue for -30%); Water's own duration marker remains green. The Fatigue Relief control retains its exact slider range, value, native CFG source and mouse/keyboard/reset behavior.

**Vinca Bleed Regen, Hercules Carry and Psi Block Protection** are exactly three separate source-native 270-degree knobs **centered as a trio** beneath the duration/short-effect timeline. Compute a bounded medicine knob width from the existing four-drink row, derive the combined width of just three medicine knobs plus two gaps, and center that group on the card. Do not left-align them to the four-knob drink row or stretch them to full width. The center values, units (bleed points / kg / psi points), references, native ranges, wheel/drags/resets and CFG mappings are unchanged.

**Master OFF-state uniformity:** `ParameterCard`'s XAML whole-card opacity=0.48 applies only to ordinary non-visual rows whose `IsControlEnabled` is false. A composite visual anchor (especially the dependency-disabled StarvationTimeline) must **not** be faded again as a complete card because its native drawing already renders each child in its disabled state. All native Master slider cards and severe-fatigue native gauges share `MasterDisabledInk` (70% main text opacity), muted inactive handles and rails with no gold change accent while off. Starvation and Severe Fatigue therefore follow the same source-disabled contrast rule. The toggle remains readable and clickable so the player can enable the bundle. No disabled child becomes editable, no game mechanics or dependency wiring change. Previous family-specific Starvation text-opacity special case is superseded. Local publish/Wine visual test pending.


### 2026-10-12 — Instant stamina knobs renamed to STAMINA GAIN (CURRENT)

The two independently writable direct-percent consumable controls are now named **WATER STAMINA GAIN** (38% vanilla) and **ENERGY DRINK STAMINA GAIN** (50% vanilla) in the 270-degree knobs, catalog labels and contextual help. "Gain" means **immediate stamina restored on consumption**, not sustained stamina regeneration; the existing WATER STAMINA BUFF and ENERGY DRINK REGEN knobs remain separately named and operate unchanged. This is nomenclature only: retain parameter IDs `survival.waterInstantStaminaRestore` and `survival.energyDrinkInstantStaminaRestore`, actual 0–100% units, 1-percentage-point steps, exact `ValueMin/ValueMax` direct CFG writes, vanilla levels, Limited Energy Drink unaffected, old-preset migration, override control, and every native knob interaction. Earlier "REFILL" instructions for these two UI labels are superseded.


### 2026-10-12 — Independent direct-percent Water and Energy Drink instant stamina refill (CURRENT)

The former single **WATER + ENERGY DRINK REFILL** 1x control `survival.instantStaminaRestore` is retired from production. **WATER STAMINA GAIN** uses independent `survival.waterInstantStaminaRestore` and exposes the exact **38%** vanilla refill; **ENERGY DRINK STAMINA GAIN** uses `survival.energyDrinkInstantStaminaRestore` and exposes the exact **50%** vanilla refill. Both are real, separate source-backed **0–100%** 270-degree rotary knobs with **1 percentage-point** source steps and clearly centered percent values and 0%/100% ends. Their writer operations **directly set** the corresponding `ValueMin` and `ValueMax` in `WaterStaminaInstant` and `EnergeticStaminaInstant3`, respectively. They must not remain multipliers or share writes. Normal game stamina capacity caps the effect; this is the share of full stamina restored instantly, not regeneration over time.

**Consumable Effects top row** comprises four *bounded* equal-sized rotary controls: WATER STAMINA GAIN (38%), ENERGY DRINK STAMINA GAIN (50%), WATER STAMINA BUFF (1x; preserves the existing coupled stamina regeneration and action cost effects), and ENERGY DRINK REGEN (1x; sustained stamina regeneration). This replaces the obsolete three-knob bank without changing the existing duration timeline / child markers, drink-color visual contract, medicine knobs or their positioning. **Limited Energy Drink's standalone `EnergeticLimitedStaminaInstant4` 100% refill is untouched** because the user requested independent controls for the two regular drinks, not an additional Limited Edition slider.

Old presets containing the original `survival.instantStaminaRestore` multiplier are migrated on load when new source IDs are absent: scalar × 0.38 → Water, scalar × 0.50 → regular Energy Drink, clamped at 100%. The old scale no longer writes to Limited Energy Drink, which stays vanilla. The Drink Duration Override editor-only flag continues under the new Water anchor while retaining the same `drinkDurationOverride` preset property. Native source intervals, right-click reset, selected-source help, wheel, preset roundtrip and source baseline counts and SurvivalPatchContract must agree. No new CFG prototype, runtime effect, synthetic calculation or altered duration behavior is introduced. This entry supersedes historical shared-multiplier wording below. Local build/Wine verification is pending.


### 2026-10-12 — Two blue shades for Energy Drink effect markers (CURRENT)

The previously approved Water / Energy Drink underlines remain strictly visual and are still bounded by **each real child-effect marker** rather than the parent drink duration handle. **Water stays green (RGB 91,173,98)**. For Energy Drink, the independently editable **−100% stamina cost** effect (`survival.energyFullCostDuration`) uses **light blue (RGB 92,186,243)**, while the **−30% stamina cost** effect (`survival.energyPartialCostDuration`) uses **deeper blue (RGB 58,111,180)**. The two separate colored lines on the main Energy Drink timeline therefore communicate which cost-cut duration belongs to which marker, and the two matching small effect-duration tracks below use the exact same source-specific colors. The general Energy Drink duration identity and Energy Drink fatigue-relief underline continue to use the light blue, with no third Energy Drink color. Keep both child marker positions, their +7/+11 DIP line separation, actual seconds coordinates, handles, neutral/gold base rails, source values and interaction regions unchanged. This is presentation-only: no CFG change, source additions, altered snap/ranges, preset change, or color for alcohol/medicine/mixed refill controls. This subsection supersedes the earlier single-blue Energy Drink visual rule. Local build/Wine visual acceptance is pending.


### 2026-10-12 — Water / Energy Drink effect-marker stripes: green and blue (CURRENT)

This supersedes the earlier **blue Water / orange Energy Drink** colored-line rule. **Water = subdued green** (RGB **91,173,98**); **Energy Drink = subdued blue** (RGB **76,149,215**). Do not change the shared gold main slider track, numeric highlighting, inactive rail or native handles. Colored underlines remain purely visual, thin (**2.4 DIP**) and exclusive to Water and Energy Drink effects; no new CFG source, interactivity or tutorial legend.

**Critical timeline semantics:** in `ConsumableMixer` main WATER / ENERGY DRINK rows, the colored line(s) terminate at the *independent child-effect marker*, **never at the main drink duration handle**. WATER draws **one green stripe** from the 0-second baseline to `survival.waterRegenDuration` (+25% stamina effect marker). ENERGY DRINK draws **two blue stripes** from the baseline to `survival.energyFullCostDuration` (−100% stamina cost) and `survival.energyPartialCostDuration` (−30% stamina cost), respectively. Position Energy Drink's two stripes at **+7 DIP / +11 DIP** below its main rail so they remain distinguishable; Water uses **+9 DIP**. All X coordinates come from the same source-native `SecondsX` mapping already used to render the short-effect markers. The muted marker ticks, editable parent gold duration bars, min/max, baseline references and shared seconds axes remain unchanged.

The three compact short-effect cards keep their colored underlines ending at **their own editable handles**, and the Energy Drink Fatigue Relief ruler keeps its own blue line ending at its current handle. Alcohol, medicine, generic stamina and mixed Water+Energy refill knobs remain standard gold/neutral. Preserve native clamps/linked duration constraints, range override, pointer/keyboard edit, right-click/R reset, presets, and CFG writer. This is presentation-only; local publish/Wine acceptance is pending.


### 2026-10-12 — Water / Energy Drink slider underlines (CURRENT)

Only **Water** and **Energy Drink** source-backed horizontal effect sliders receive a **second thin, colored line just below their existing gold slider rail**. Water uses subdued **blue** (RGB 72,159,190); Energy Drink uses subdued **orange** (RGB 215,139,62). The line is **2.4 DIP thick**, follows the real current slider value from the track's left position to its current handle, and is non-interactive. When a value is at the left endpoint or the source is disabled, no colored fill is drawn. The main track, gold handle, reference tick, actual scale, number highlighting, snapping, keyboard/mouse behavior and reset remain unchanged.

The rule applies **only** to `survival.waterEffectDuration` and `survival.waterRegenDuration` (blue), plus `survival.energyDrinkEffectDuration`, `survival.energyFullCostDuration`, `survival.energyPartialCostDuration` and `survival.energyDrinkFatigueRelief` (orange). The five-drink duration timeline colors its first two lanes; the three compact short-effect cards use the same underline and move their existing rails up 4 DIP solely to avoid collisions with min/max captions. The Energy Drink Fatigue Relief native ruler in Survival uses the same orange underline. **Other drink sliders (Vodka, Beer, Magic Vodka), medical duration sliders, generic stamina controls and mixed Water + Energy Drink refill knobs remain standard gold/neutral.** No colored ring is added to the separate strength knobs, no new indicator/legend or redundant descriptive text, no second source/control, and no CFG or preset change. The original slider interaction rectangle follows any shifted compact rail exactly. This rule supersedes any suggestion to color every consumable category.


### 2026-10-12 — Human Combat: Tactical Control Console (CURRENT)

Approved **solution 1 / Tactical Control Console** replaces the earlier Squad Pressure Dashboard layouts. The Human Combat card remains one native five-source `HumanCombatProfile` WPF aggregate, but its width is **bounded to 802 DIP** rather than stretching across the entire available host. On wide hosts (at least **790 DIP**), a **300-DIP left enemy-profile column** and a **three-knob offensive-pressure row** are paired; total measured height is **366 DIP**. For narrower hosts, the 2D profile is centered above the same three-knob horizontal row; measured height is **589 DIP** and controls remain inside the panel. Rendering and height use the exact same breakpoint.

**ENEMY PROFILE:** compact inline **HEALTH** and **GUN DAMAGE** readouts replace the two boxed stat cards. They are read-only live values; only digits change to gold when modified. Below, the **BALANCE EDITOR** is a 191-DIP source-exact X/Y graph with visible **ENEMY HEALTH** horizontal axis, **ENEMY GUN DAMAGE** vertical axis and real native tick values (including selected Base reference crosshair). The three original interactive rings remain: bottom edits health, left edits gun damage, center edits both. No duplicate editing knobs for these two parameters, no numeric invention or changes to source ranges, steps or value-based snapping.

**OFFENSIVE PRESSURE:** the three long horizontal slider cards are removed. **ATTACK FREQUENCY** (`combat.npcAttackCooldown`), **FIRE ACCURACY** (`combat.npcHipAccuracy`) and **EXPLOSION DAMAGE** (`combat.explosionDamage`) are three independent 270-degree rotary knobs in a single tight row, using the existing `DrawSourceKnob` native-source renderer, subdued Base tick and modified value coloring. The `HumanCombatProfile` family is included in the shared knob mouse-wheel dispatch so drag, wheel, keyboard, right-click per-control reset and R reset-group retain their standard behavior. No additional gameplay or CFG controls are created. Preserve exact parameter IDs, writer/preset roundtrips and source selection. Old oversized offensive slider or two-value-card contracts are superseded. Local build/Wine visual approval remains pending.


### 2026-10-12 — Human Combat: balanced dashboard spacing with named axes (CURRENT)

The approved Squad Pressure Dashboard keeps the **two current-value stat cards** above the left **BALANCE EDITOR** and the **three independent OFFENSIVE PRESSURE sliders** on the right. Adjust both column headings to the same baseline, use matching top alignment between the stat-card row and the offensive slider stack, and give the slider cards consistent height and spacing. The left graph is slightly larger where width permits and is centered within a bounded left column while reserving room for its two axis titles, ticks and the existing bottom/left handles.

**Explicit requirement: retain axis text.** Show **ENEMY HEALTH** beneath the horizontal native X axis and **ENEMY GUN DAMAGE** vertically beside the native Y axis; show the real minimum/midpoint/maximum tick labels for both. Do not hide, abbreviate or replace axis names with a tooltip, remove the stat cards, or repeat instructional paragraphs. The current values remain in the stat cards (gold only when modified), so axis titles need no extra duplicate values. Keep the centered joint handle (both sources), bottom handle (health only), left handle (gun damage only), subdued per-difficulty reference crosshair, and all original values and native input/CFG/reset/preset behavior. The measured board height is **449 DIP** so the bottom-axis labels fit *inside* the industrial frame; do not clip the labels below the 2D plot. This is presentation-only and supersedes prior axis-text removal in the earlier solution 2 description. Local publish/Wine visual acceptance is pending.


### 2026-10-12 — Human Combat: Squad Pressure Dashboard (CURRENT)

The approved **solution 2 / Squad Pressure Dashboard** supersedes the previous oversized Human Combat Profile graph-first layout. `HumanCombatProfile` remains one bounded **414-DIP** editor with all five native independent CFG sources. On the LEFT, two compact, read-only live stat cards show **ENEMY HEALTH** (`combat.npcHealth`) and **GUN DAMAGE** (`combat.npcWeaponDamage`) above a smaller **BALANCE EDITOR** 2D graph; values use selected-reference-aware gold only when modified. The graph retains the original source X/Y ranges, exact ticks/steps, grey selected-difficulty reference crosshair, and three actual edit handles: bottom = health only, left = gun damage only, joint center = both. The two stat cards do not introduce duplicate editable controls. The obsolete lengthy vertical gun-damage caption and redundant graph-top health caption are removed.

On the RIGHT, **OFFENSIVE PRESSURE** groups three compact real-source slider cards: **ATTACK FREQUENCY** (`combat.npcAttackCooldown`), **FIRE ACCURACY** (`combat.npcHipAccuracy`) and **EXPLOSION DAMAGE** (`combat.explosionDamage`). Existing native slider hit regions, right-click/R resets, mouse and keyboard interactions, reference ticks, selection/help routing, and preset/CFG writer mappings must stay intact. Preserve the common Stamina Usage value/label alignment and subdued reference marks; do not display redundant base labels or explanatory paragraphs. This is a layout-only change. Local compile and Wine visual acceptance remain pending.


### 2026-10-12 — Quick Melee terminology (CURRENT)

The Stamina Usage melee action with native parameter ID `stamina.meleeNormalCost` must be labeled **QUICK MELEE**, never **NORMAL MELEE**, in the visible radar. Its catalog label, description, rationale and value label use **Quick Melee** as well. The underlying source ID intentionally stays `stamina.meleeNormalCost` for preset/CFG compatibility. This is a terminology-only change: no source values, sliders, steps, interactions, or writer semantics change.


### 2026-10-12 — Energy Drink terminology (CURRENT)

Every visible control label for the energy-drink consumable must say **ENERGY DRINK**, not bare **ENERGY**, to avoid confusing the item with stamina or energy. In Survival > Fatigue, the source ruler reads **ENERGY DRINK FATIGUE RELIEF**. In Consumables this applies to the Water + Energy Drink refill knob, Energy Drink stamina regeneration knob, Energy Drink timeline name, and the two Energy Drink stamina-cost-duration rows. Matching player-facing parameter-catalog titles and help use the same naming. Native parameter IDs, effect-prototype symbols, exact values, ranges, presets, engine references, interactions and CFG writer are unchanged. Do not rename generic player energy/stamina concepts or technical game identifiers to the consumable label.


### 2026-10-12 — Combined Flycatcher / Special Anomaly Effects (CURRENT)

The approved Flycatcher **Movement Profile (option C)** and **Special Anomaly Effects group layout (option C)** now share **one visible compact editor** under the original Flycatcher anchor. The 2D Flycatcher movement/turn-speed plot is positioned on the LEFT, preserving the native independently draggable X/Y axis handles and the joint center handle; the RIGHT area groups **BLEEDING** (Razor and Diamond source sliders in two small side-by-side cards) above a full-width **PSY DRAIN / INTENSITY** source slider. This eliminates the formerly independent Special Anomaly Effects full-width panel and its uneven 2+1 layout. Each of the five CFG sources remains independent, writable and selectable for its own help, with native source ranges, steps, reset, keyboard and preset semantics. The combined control measures dynamically to a compact minimum 348 DIP; controls are bounded, never stretched into another full-width section. The effect sliders retain their existing native `DrawEconomyCard` interaction renderer. Changes are presentation/grouping only, not new game mechanics.

In Survival > Hunger, the upper Well-Fed ruler's visible label is now **WELL-FED STAMINA RECOVERY**, explicitly identifying the stamina effect. Source ID, percentage, reference, native step and gameplay behavior are unchanged.


### 2026-10-12 — Anomaly Damage: gamer-first FINAL / BASE presentation (CURRENT)

The one-card `AnomalyDamageRadar` keeps its centered native GLOBAL 270° knob and eleven independent native vertical anomaly sliders. Supersede the old three-line technical footer (`RESULT = SOURCE × GLOBAL`, bar-scale explanation, top/lower-number instructions) with three compact in-context headings: **ALL ANOMALIES**, **Scales damage across every anomaly**, and **INDIVIDUAL DAMAGE · BARS VS VANILLA**. No redundant help paragraphs or additional controls are added.

Every individual column explicitly labels its top computed number **FINAL** and lower editable source number **BASE**, directly adjacent to the respective numbers. Here BASE means the *current, editable individual source strength*, **not** the unchanged selected-difficulty vanilla/reference value. FINAL is the existing individual source × global multiplier *before protection*, not a second writable source and not a guaranteed in-game damage number after protection. The vertical bar and grey reference marker still express the individual source as % of its own selected-difficulty vanilla value, excluding global. Razor keeps its genuine multiplier unit. Keep the previous 606-DIP board, native bounds/steps, value-based accent rules, selection, drag, keyboard, wheel, right-click and R resets, exact parameter IDs, preset round trips, and CFG writing unchanged. The richer formula explanation is available on hover and in context help rather than as constant on-screen prose. This is UI-only.


### 2026-10-12 — Exhaustion & Recovery: gamer-first Stamina States panel (CURRENT)

**Build regression guard (2026-10-12):** The Stamina States help tooltip in `ParameterViewModel.cs` is one C# `return` expression with its optional `Environment.NewLine` continuation before the final semicolon. Do not leave the retired recovery-group tooltip as a standalone `+ Environment.NewLine` statement after that semicolon: it causes `CS0023` and `CS0201`. The static consistency audit checks this exact invalid pattern. This is a compile-only fix; no on-screen placement, input, preset, CFG or gameplay behavior changes.

The approved **solution 1 / STAMINA STATES** supersedes ALL previous six-identical-card and generic slider-bank layouts. `ActionCostsRadar` with `Mode="Exhaustion"` displays **one STAMINA THRESHOLDS card on the left** and **three gameplay-context groups on the right**; there are still exactly six writable CFG source parameters. Stamina Usage (`Mode="Usage"`) and Water Drain are untouched.

**STAMINA THRESHOLDS (CURRENT; old 0–60 ruler superseded):** one absolute player-context 0..max(100, current Max Stamina) rail. Two offset native handles: **SPRINT STOPS BELOW** (source 0–32.2) and **BOOST STARTS BELOW** (source 1–60). User values appear alongside the respective headers, the rail endpoints appear immediately beneath the track, and input outside each native range stays passive. Source reference ticks, independent editing and all six original CFG leaves remain unchanged.

**Context groups:** to the right place **AIMING** (one **REGEN PENALTY** %-source `stamina.aimRegenCoef`), **AFTER EXHAUSTION** (one **REGEN DELAY** s-source `stamina.sprintRecoveryDelay`), and **LOW-STAMINA BOOST** (two compact side-by-side **STRENGTH** `stamina.lowRecoveryStrength` in STAMINA/s and **DURATION** `stamina.lowRecoveryDuration` in seconds). Every independent value has its native editable slider, 1:1 parameter ID, original steps/ranges, gold-only-changed numeric readout, muted exact reference tick and small real-unit min/max endpoints. Group headings supply context instead of verbose repeated control labels or instructional paragraphs; only these four simple source tracks remain, not another six identical boxes.

**Measured layout:** for control widths **≥780 DIP**, one **268-DIP tall** left Stamina Zones board is paired with a vertically arranged right group (70-DIP AIMING, 70-DIP AFTER EXHAUSTION, 108-DIP LOW-STAMINA BOOST, 10-DIP gaps), all inside a **330-DIP** outer panel. The left area is at most 340 DIP and 40% of available width; the right gets the rest. Below 780 DIP, stack a **192-DIP** full-width Zones card above two **82-DIP** half-width Aiming/After Exhaustion cards and a **94-DIP** full-width Boost card; measured total panel height **450 DIP**. The main heading stays centered. The renderer must not stretch cards or use duplicate filler text.

**Interaction invariant:** keep native snap/keyboard arrow keys, exact selected-parameter ownership, per-handle right-click reset, family-scoped R reset, preset persistence and original CFG writer transforms. The selected source stays independent of the other five, regardless of coincident zone marker positions. UI description/catalog labels for the two zones now read **Sprint Stops Below** and **Boost Starts Below**, and the boost members are **Boost Strength** and **Boost Duration**. The aiming/exhaustion catalog IDs and source definitions retain their original meaning. No gameplay constants or CFG output logic change.

### 2026-10-12 — Beer radiation removal 3x and Exhaustion naming (historical; Stamina States supersedes layout)

**MEDICAL ITEMS / RADIATION REMOVAL:** Beer now allows **0–30 RAD (0x–3x of 10 RAD vanilla)** at the unchanged 5-RAD step. The real `BeerAntirad1.ValueMin/ValueMax` still receives **-30/-30** via `negateSet` at max. Preserve the four-column 0–200 RAD ruler, handling, highlighting and independent Vodka 0–100 RAD range.

**EXHAUSTION & RECOVERY:** Six real CFG controls keep their established 94-DIP cards, 2+4 layout, responsive alignment, neutral source reference marks and raw ranges. Their on-screen/parameter-catalog titles are **SPRINT LOCK BELOW**, **BOOST ACTIVATES BELOW**, **AIMING REGEN PENALTY**, **EXHAUSTION REGEN DELAY**, **low-stamina BOOST RATE** and **low-stamina BOOST DURATION**. The first threshold disables sprint when stamina falls below it; the second threshold controls the separate temporary low-stamina `RegenStamina` effect. Aiming penalty reduces ongoing regeneration while aiming. Exhaustion delay affects time before regeneration after sprint lockout; the last two knobs edit the conditional effect's strength (STAMINA/s) and duration (s). No new derived values, extra labels, source changes, larger cards or simulated stamina model. This semantic revision supersedes the 2026-10-11 titles and the earlier Beer 2x ceiling.

### 2026-10-20 — Sleep Health Restored native 300 HP default (current)

**Survival → Sleep System:** HEALTH RESTORED starts/resets at **300 HP**, matching original `SleepHealthRestore.ValueMin/ValueMax`. The compact slider spans **0–600 HP** in **5 HP** steps; the endpoints are 0 HP and 600 HP, with an unobtrusive grey source mark at 300 HP. The existing +HP/current Max HP relative readout remains; 300 HP is neutral and must not emit a patch or modified highlight. Editing to another value writes both CFG source leaves. Preserve saved preset values, including earlier 100 HP settings; 300–600 HP presets no longer clamp to 200 HP. Do not add redundant Base/Vanilla text or change layout, stamina recovery, unrelated CFG values or UI sizing. This supersedes the old 100 HP/0–200 rule.

### 2026-10-12 — All rotary knob readouts vertically centered (current)

**Project-wide 270° knob grammar:** all one-line numeric center readouts in the shared `AggregateVisualControl.DrawSourceKnob` renderer use the WPF text top-edge position **`center.Y - 8 DIP`**, replacing the legacy **`center.Y + 3 DIP`** (an 11-DIP lift). This applies to all native multiplier/percentage/signed-percentage knobs across Combat (Your Weapons, Psy), Survival (Equipment Wear, Radiation, Consumables), Loot (Stash and Ammo Family Weights), Economy (Service Prices, Trader Stock), Master penalties and any other call site. **Two-line center readouts** (Vinca/Hercules/Psi Block amount + unit and Radiation Recovery value + `PTS/S`) use a shared **number top `center.Y - 15 DIP` / unit top `center.Y + 5 DIP`**. No per-consumer readout-offset argument or duplicate renderer is needed. The separate `AnomalyDamageRadar.DrawGlobalDamageKnob` uses a truly vertically centering `DrawCenteredText` helper, so its text must be anchored at **`(center.X, center.Y)`**, without the old extra +3 DIP. Keep horizontal centering, ring/arc geometry, tick marks, source values, highlighting, unit styling, card sizes, hit regions and all CFG/preset behavior unchanged. Do not move title text or min/max footer marks.

### 2026-10-11 — Matched Hunger/Fatigue primary resource rulers (current)

The **first two controls** in both **Survival → Hunger** and **Survival → Fatigue / Sleepiness** must reuse the *actual* `DrawCoreResourceRuler` from **Core Health / Core Stamina**, not smaller generic `DrawCompactTrack` cards or lookalikes. Each pair consists of two equal 105-DIP native-resource cards on a centered row (margin 16 DIP, 12-DIP gap, top 51 DIP), using the same 19-DIP primary readout (16.5 DIP only where native 0.001 rate precision requires space), 12-DIP label, same rail/handle geometry, native min/max endpoints, subdued reference tick and **only changed digits yellow**. No highlighted Vanilla/Base label, extra explanatory lines or full-width cards. At minimum window width, abbreviate the titles rather than let label and value overlap.

**HUNGER:** `HUNGER RATE` is `survival.hungerRate`, real **0.000–0.030 pts/s** (original 0.015, step 0.001); `WELL-FED RECOVERY` is `survival.wellFedStaminaRegen`, displayed as **+20%** of the original Well-Fed stamina-recovery bonus (0–40%, step 1 percentage point). Its raw `0.2` must **never** appear as “0.2%”; endpoint labels remain 0%/40%. **FATIGUE:** `FATIGUE RATE` is `survival.sleepinessRate`, **0.000–0.020 pts/s** (original 0.010, step 0.001); `ENERGY FATIGUE RELIEF` is `survival.energyDrinkFatigueRelief`, genuine **0–2x** multiplier (original 1x, step 0.01). These controls keep their independent CFG/preset mappings and each slider's original native snapping, wheel/keyboard, reset and hit targets.

The existing Hunger stage preview, Hunger Survival Profile, Fatigue stage preview and Fatigue Combat Profile stay intact. Their top coordinates and the aggregate component's measured heights must be shifted together to begin below the new 105-DIP ruler row (shared preview top `51 + 105 + 12 = 168 DIP`), without blank gap or overlapping captions. The two top rows may show different units because the underlying CFG source types genuinely differ, but their **visual grammar and placement must be identical to Core Health/Core Stamina**. This is a presentation change, not a difficulty/CFG transformation.


### 2026-10-11 — Consumable strength labels and shared Override Limits (current)

**Survival → Consumable Effects:** The three top 0–2x source-backed knobs must be self-explanatory without additional filler text. Label them **WATER + ENERGY REFILL** (immediate STAMINA refill by Water, Energy Drink and Limited Energy Drink), **WATER REGEN + COST CUT** (Water's *two linked* sustained stamina regeneration and lower per-action stamina drain), and **ENERGY STAMINA REGEN** (normal Energy Drink's sustained stamina regeneration). Their 1x numeric readouts follow the **project-wide single-line center placement** (`center.Y - 8 DIP`), also used by every other shared rotary source knob; no special drink-only offset. Keep horizontal centering, knob circles, title positions, reference ticks and limits unchanged. Their 0.05x edit steps, real `scale` CFG operations, individual preset IDs, compact aligned 3-knob layout, neutral base ticks and changed-only yellow values remain unchanged. `ControlHelp` and catalog labels/rationale must agree. These **are** multipliers, unlike the three source-native point/kg medicine knobs below the duration graph.

In the existing single **EFFECT DURATION / SECONDS** frame, remove the gray `MEDICINE` section caption (not the three medicine lane names or the second calibrated seconds axis). `OVERRIDE LIMITS` applies to **all eleven** real existing duration sources through the same backward-compatible UI-only preset flag `drinkDurationOverride`, with no new CFG field. OFF preserves the five original per-drink main maxima and the three short Water/Energy child maxima linked to their parents, plus medicine maxima **Vinca 540s / Hercules 900s / Psi Block 300s**. ON keeps the drink axis at **0–270s** and allows all three medicine durations to reach **900s (15 minutes)** independently (Hercules already has that native limit); the medicine axis remains **0/300/600/900s** in both modes. Turning ON does not change current durations; turning OFF clamps only values above the appropriate native maximum and respects child≤parent. Medicine durations retain 5-second steps and independently writable original `Duration` CFG targets; Hercules' two effects always move together. Do not introduce a second checkbox, duration panel, fake duration multiplier, unitless source label or full-width control. These are editor ranges, not a newly verified in-game duration cap.

This supersedes historical statements that override is drink-only or that medicine override reaches 1800 seconds.


### 2026-10-11 — Medicine knobs show actual game-effect units (current)

In **Survival → Consumable Effects**, the three bottom medicine strength knobs must display concrete **source-native bonuses**, never `x`, vanilla percentages or implied regeneration per-second rates. `VINCA BLEED REGEN` displays **+10 BLEED PTS** by default (native source 10, range 0–30, step 1); `HERCULES CARRY` displays **+20 KG** (native 20, range 0–60, step 1); `PSI BLOCK PROTECTION` displays **+10 PSI PTS** (native 10, range 0–30, step 1). Vertically center the signed number and muted, smaller unit **as one two-line block** inside each existing 270-degree dial: WPF text tops are `center.Y − 15 DIP` for the number and `center.Y + 5 DIP` for the unit, lifting both 11 DIP compared with the previous low alignment. Horizontal centering, line spacing, ring geometry and non-medicine knob readouts do not change. Only modified **numbers** become yellow; units and reference ticks remain neutral. The existing min/max scale endpoints stay compact. Do not add text cards, second controls or alter the graph placement.

These are the effect **amounts** exposed by the game's consumable descriptions: Vinca's bleeding regeneration, Hercules' additional carry kilograms and Psi Block's psi protection. Source IDs remain `CinnamonDegenBleeding`, both paired `HerculesWeight` effects and `PSYBlockerIncreaseRegen`. Setting +20 KG writes 20 to **both** Hercules effects, not 40 or a percentage. For the bleeding and psi effect, game-facing +10 points does **not** assert a particular damage/healing tick frequency or rate per second; that runtime detail remains unverified. Preserve all original `ValueMin/ValueMax`, duration, `KeepNew`, preset and right-click reset semantics. `CurrentDisplay`, catalog rationale, visual controls and production regression contracts must agree on the units.


### 2026-10-11 — Consumable Effects: compact knobs below duration graph (current)

**Survival → Consumable Effects:** Delete the entire passive `LIVE EFFECT PREVIEW` stamina graph and its obsolete renderer. Keep the existing three native drink-strength knobs (Instant Stamina, Water Buff, Energy Regen) together at Y=53 DIP, preserving their CFG/preset mappings and interactions. Put the **single shared `EFFECT DURATION / SECONDS` frame immediately below** at Y=250 DIP, with the five existing drink duration lanes on their 0–270 s clock, three real medicine lanes (Vinca, Hercules, Psi Block) on an independent, labeled 0–900 s clock **within the same frame**, and all three original short Water/Energy duration tracks at the foot of that frame. Existing duration step/limit rules and draggable targets remain unchanged; the shared `OVERRIDE LIMITS` checkbox also controls medicine caps (native OFF, 900s ON).

**Medicine effect strengths below durations:** render exactly three source-backed frameless 270° knobs in one compact centered row, **below the full duration frame**, not between the drinks and the frame. Labels are `VINCA BLEED`, `HERCULES CARRY` and `PSI BLOCK`; their real 1-point native steps, max-620-DIP knob bank, 181-DIP knob card height, neutral vanilla tick, gold-only-when-changed current values and per-knob resets are unchanged. The medicine row's position is computed from the responsive duration chart's bottom: `ConsumableDurationTop + ConsumableTimelineHeight(width) + 14 DIP`. MeasureOverride must return that top + 181 + 14 DIP; never clip the controls or reserve the now-removed preview's empty vertical space. Vinca/Hercules/Psi Block magnitudes, Hercules dual-CFG coupling, six preset IDs and eight source-backed duration lanes remain intact. No duplicate medicine sliders, separate duration cards, redundant text, or full-width controls.

**Supersedes:** previous live stamina preview and medicine-knobs-above-duration layout. This is a UI-only rearrangement; no CFG gameplay parameter, effect duration, or output mapping is altered.


### Superseded: medicine knobs above chart with passive stamina preview

**Resolved missing controls:** the six medicine IDs must be instantiated by `MainViewModel.consumableAggregateParameterIds`, not merely listed in the catalog, visual family dictionary, or CFG writer. The visible `ConsumableMixer` anchor binds all six hidden-but-editable source VMs. Missing one is a failed runtime UI contract, not permission to show an empty board.

**One combined editor:** preserve the original three drink strength knobs at Y=53, existing six-bar live drink preview at Y=250 and all original drink-duration sources. Directly below preview, put **three frameless 270° raw-strength knobs on ONE centered row** (medicine top Y=474; shared maximum bank width 620 DIP): **VINCA BLEED** (raw 10, 0–30/1), **HERCULES CARRY** (raw 20, 0–60/1) and **PSI BLOCK** (raw 10, 0–30/1). These edit `ValueMin/ValueMax`, and Hercules updates both existing carry/weight-penalty prototypes. Only changed numbers go gold; no “x”, invented percentages, large medicine card, redundant value labels or additional standalone medicine panel.

**Effect Duration:** the **existing SINGLE** `EFFECT DURATION / SECONDS` frame now starts at Y=670 and contains **eight direct draggable lanes**: first the original Water, Energy, Vodka, Beer and Magic Vodka rows on the unchanged **0–270s** clock; then Vinca (180s default, 0–540s native), Hercules (300s, 0–900s) and Psi Block (60s, 0–300s) on a visibly separate **0–900s MEDICINE ruler inside the same frame**. The second scale is necessary for honest source seconds without compressing the drink handles; there is no second boxed medicine graph and no duplicated duration slider. Every medicine lane has left item label, right-aligned actual seconds, current editable gold rail/handle, neutral reference tick, own native maximum, mouse drag, arrow-key step 5s, right-click reset and family R reset. Keep the original three Water/Energy short-effect duration cards **inside the same frame**, shifted below the new medicine lanes, still bound to their own drink parent as before. Frame measurement and renderer agree at narrow widths; all paths remain independently owned.

`OVERRIDE LIMITS` remains a **drink-only** editor mode, never caps medicine to 270s. Preserve presets, source magnitudes, linked Hercules effects, original `KeepNew` behavior and existing CFG writes. This supersedes the earlier detached three medicine cards and the old requirement that the duration renderer remain literally unchanged.


### Superseded medicine layout (historical)

The previous detached Medicine Effects panel and three extra duration sliders were replaced by the current combined Consumable Effects design specified above.

### 2026-10-11 — Starvation inactive-state readability; medicine candidates (current)

**Master → Starvation Penalties:** when the authored **Starvation Mechanics** parent is OFF, all five child source values **remain disabled/non-editable** and receive no editable gold track/handle or hover hit targets. Their **card captions and current numerical readouts** must nevertheless use neutral high-legibility text (`CloneWithOpacity(text, 0.75)`), not the much dimmer common `muted` brush that made the entire Starvation section appear blacked out compared with the other Master panels. Source rails, grey native references, parent toggle behavior, preset and CFG writes remain unchanged. Enabled and modified states continue to use the existing normal/changed-only accent convention. This is a presentation-only correction to `DrawMasterNativeCard` scoped to `StarvationTimeline`, not a forced activation of Master-only gameplay mechanics.

**Medicine effects are now implemented:** the six source-backed Vinca, Hercules and Psi Block magnitude/duration controls live inside Consumable Effects. See the current medicine UI contract at the top of this catalog and the CFG mapping audit.

### 2026-10-11 — Paired Master Radiation / Low Health penalty knobs (latest authoritative layout)

The **RADIATION PENALTY** (`MasterRadiationPenalty`, group `Radiation`) and **LOW HEALTH PENALTY** (`MasterLowHealth`, group `Low Health`) sections retain their **separate** original parent mechanics toggles, two independent source parameters and normal Master-section heading style. Their former horizontal penalty sliders are replaced by the **same frameless 270° `DrawSourceKnob` family** used throughout the application (native-step-aligned graduated arc, yellow current arc, muted source/reference tick, interactive angular dragging, wheel/keyboard and right-click per-source reset). Both knobs use a centered **204 × 181 DIP** maximum local footprint and source-native **0.01 steps over 0–1**; their visual endpoints and center readout use explicit **signed percentages**:

- **ACTION STAMINA COST** (`survival.radiationStaminaDrainPenalty`) displays **+0…+100%** while editing the exact native 0…1 modifier (original Master reference 0.5 = +50%).
- **HEALTH RECOVERY LOSS** (`health.masterLowHealthPenalty`) displays **−0…−100%** while editing the exact native 0…1 modifier (original Master reference 0.7 = −70%). The original 30-HP activation threshold is not altered.

These **two independent Master group sections sit beside each other in one responsive row** (Radiation left, Low Health right) when the section host is at least **740 DIP** wide, with **12 DIP** separation. Below 740 DIP they remain full-width **stacked in the same order** to prevent clipping. This pairing is restricted to those two adjacent group identities in `ResponsiveSectionGridPanel`; all unrelated top-level sections still occupy their own rows. Each conditional group's native height is **298 DIP**, including the centered section heading, unchanged **39-DIP** mechanics toggle at Y=52, and centered dial starting at Y=102. The pair is not one new CFG field or combined switch, and it must never occupy the entire row per knob when there is enough room.

**Behavior invariant:** Both existing toggles still gate their own knob's enabled styling and interaction (`IsControlEnabled`); their Source ID / `AdditionalMechanicsEffects` membership, selected difficulty default, native min/max/step, current/reference values, preset serialization and BPatch writer operations are unchanged. Only source-value **numbers** turn yellow on modification; static `+`/`−` and % units and subdued Base tick do not need separate emphasis. No redundant explanation/Vanilla value below the controls. This specification supersedes older 204-DIP standalone horizontal penalty sections and 440-DIP slider-bank directions.

### 2026-10-11 — Compact Movement Limits and gamer-facing Exhaustion labels (historical; later Stamina States supersedes Exhaustion layout)

**MOVEMENT LIMITS** in `StaminaCore` is now **two matching compact horizontal 116-DIP cards**, not a tall vertical vault bar paired with an oversized carry chart. **MAXIMUM VAULT HEIGHT** (`stamina.vaultMaxHeight`, native **70–300 uu**, 1-uu steps, vanilla **130 uu**) and **MAXIMUM CARRY WEIGHT** (`stamina.maxCarryWeight`, native **20–160 KG**, 5-KG steps, vanilla **80 KG**) share the **same title-left/value-right, rail, source-reference, handle and endpoint geometry**. Each card starts at **Y=191**, with its rail centered at card top +51, a 12-DIP sibling gap, and native min/max units in the bottom footer. The vault rail retains three **source-authored, clickable exact-value landmark captions**: **WAIST=130**, **EYES=225**, **ABOVE EYES=300**. At narrow widths ABOVE EYES drops one short label line to prevent overlap; clicking captions snaps the unchanged underlying source value exactly, not an approximation. The carry rail has only three intermediate kg calibration ticks (native quarter increments); it **does not** duplicate a separate “LOAD CAPACITY / KG” caption or suggest fabricated fatigue thresholds. Only a modified numeric token is highlighted, never its `uu`/`KG` unit or Vanilla/Base tick. Board height is **323 DIP** rather than 382, retaining the two top CORE STAMINA 105-DIP cards unchanged. Existing pointer, keyboard, right-click per-source reset, `R` family reset and original four CFG/preset mappings are preserved.

**EXHAUSTION & RECOVERY** retains its six independent source-native sliders and the 2+4 arrangement, 94-DIP card grammar, default 0–100 STAMINA *visual ruler* for the thresholds, real Sprint Lock **0–32.2 STAMINA** interactive range, and compact responsive wrapping. The six current visible names, and corresponding catalog `label` metadata, are:
- **SPRINT LOCK BELOW** — `stamina.sprintDisableThreshold`: below this STAMINA level sprint locks
- **BOOST ACTIVATES BELOW** — `stamina.lowRecoveryThreshold`: below this STAMINA level the separate stamina boost can start
- **AIMING REGEN PENALTY** — `stamina.aimRegenCoef`: percent stamina regeneration penalty specifically while aiming
- **EXHAUSTION REGEN DELAY** — `stamina.sprintRecoveryDelay`: seconds before regeneration after sprint exhaustion
- **low-stamina BOOST RATE** — `stamina.lowRecoveryStrength`: independent low-stamina regeneration boost strength (STAMINA/s)
- **low-stamina BOOST DURATION** — `stamina.lowRecoveryDuration`: time the low-stamina boost lasts (seconds)

The names are user-facing wording only: no source range, step, transformation, unit, writer, constraint or save format is modified. Supersede the older vertically oriented Vault Height design, 175-DIP Movement card, 382-DIP StaminaCore height, and technical Exhaustion captions in dated catalog sections below.

### 2026-10-11 — Frameless knobs, Equipment in Survival, expanded drink strengths (current)

**All rotary knobs:** The common `AggregateVisualControl.DrawSourceKnob` renders every native 270° knob without a rectangular card fill or border. Preserve dial face, selected/hover highlighting, native source-grid ticks, left/right limits, current value, neutral reference marker, pointer/wheel/keyboard interaction and right-click reset. Applies to Your Weapons, Radiation System, Consumable Effects, Ammo Family Weights, Economy, Trader Stock and all other consumers of this renderer. Do not add extra frames, filler text or full-width control backgrounds.

**Equipment now lives in Survival:** Remove the separate Equipment navigation tab. Under Survival place the two original groups after Bleeding: **Equipment Wear** keeps its compact two-axis original armor durability (`equipment.armorDurability`) and player weapon wear per shot (`equipment.weaponWearPerShot`) editor; **Item Weight** keeps the two original source-native weight controls (`equipment.ammoWeight`, `equipment.consumableWeight`). Only the catalog UI tab assignment for those four changes from `equipment` to `survival`. Preserve source IDs, values, order within each group, steps, reference handling, CFG targets, writer operations and preset compatibility. No duplicate equipment tab and no duplicate controls.

**Alcohol Tolerance:** Beer Strength (`survival.beerDrunknessStrength`) now spans **8–40** in **1** point increments (vanilla **15**); Vodka Strength (`survival.vodkaDrunknessStrength`) spans **15–80** in **5** point increments (vanilla **30**). The native catalog controls both real editing bounds and the DrunkennessControl preview/labels. These maxima are user tuning limits only; original DrunknessMechanics stage thresholds and the beer/vodka CFG effect targets remain unchanged.

This active design supersedes historical rectangular knob banks, Equipment tab navigation and 30/60 drink strength ceilings.

### 2026-10-11 — Exhaustion and water native-card redesign (historical; Exhaustion board superseded)

**EXHAUSTION & RECOVERY (CURRENT; earlier six-card layouts superseded):** `ActionCostsRadar / Mode=Exhaustion` shows a single compact STAMINA THRESHOLDS left card with separate SPRINT STOPS BELOW and BOOST STARTS BELOW handles on the default 0–100 ruler (expands if `stamina.maxSP` exceeds 100). Both endpoint labels sit immediately beneath this shared rail; source-native limits remain 0–32.2 and 1–60. Aiming Regen Penalty, Exhaustion Regen Delay, Boost Strength and Boost Duration remain the four independent right-hand source controls. No new CFG parameters, preset keys, cross-coupled controls, or full-width slider expansion.

**WATER STAMINA DRAIN:** Preserve the two independent source editors `stamina.waterMediumDrain` (native **0–2×**) and `stamina.waterStrongDrain` (native **0–3×**) with the existing **Medium <= Deep** value-based cascade. Both are now compact **105-DIP primary resource rulers** rendered through the exact `DrawCoreResourceRuler` grammar used by CORE HEALTH and CORE STAMINA: same title/value row, 19-DIP current numeric, 5-DIP filled track, 7-DIP handles, muted reference tick and 10.4-DIP native min/max labels. Readouts and endpoint units are **1x / 2x** (not “x drain” or “x x”), and only modified numeric tokens turn gold. Two equal cards start at Y=51 with a 12-DIP gap in a **171-DIP** board. No extra instruction labels, full-width controls or synthetic percentages. All native edit/reset and linked-source mapping behavior remains unchanged.

This specification supersedes historical 240/419-DIP Exhaustion and 149-DIP Water card layouts in older dated passages below; the underlying writer/preset/CFG contract is identical.

### 2026-10-11 — Core Stamina matches Core Health (current authoritative layout)

The existing `StaminaCore` family is rendered under **CORE STAMINA** (replacing the former **STAMINA & MOVEMENT** outer title and redundant **STAMINA CORE** subheading). The top two 105-DIP primary resource cards are **MAX STAMINA** (`stamina.maxSP`, native **STAMINA**) and **BASE RECOVERY** (`stamina.regeneration`, native **STAMINA/s**). They share the **exact** `DrawCoreResourceRuler` renderer also used by the Core Health MAX HEALTH / PASSIVE RECOVERY cards: the same 12-DIP heading at +15/+12, 19-DIP right-aligned current value at -15/+6, 5-DIP horizontal rail and 7-DIP handle at card top +65, muted reference marker, and 10.4-DIP native min/max labels at bottom -20. Only edited **numeric tokens** become gold; neutral units, scale ticks and baseline markers remain subdued. Native STAMINA-capacity and regeneration values/ranges/steps are not interchanged.

The new layout uses the Core Health header position (Y=21) and identical two-card geometry (Y=51, H=105, gap=12). The next line is **MOVEMENT LIMITS** (Y=173), followed by the **unchanged native vault-height vertical ruler** and **calibrated maximum carry-weight rail** (Y=191, H=175, gap=12). These lower controls retain their exact clickable landmarks, underlying `stamina.vaultMaxHeight` / `stamina.maxCarryWeight` values, drag/keyboard/reset and reference semantics. Board height is **382 DIP** (366-DIP bottom plus 16-DIP padding). There is **no duplicate heading**, no new gameplay control, no full-width slider and no change to the separate Stamina Usage panel.

All four parameters keep their original per-source mappings, preset serialization, validation, selection, reset, and CFG writer operations. This overrides older 351/336-DIP and 72-DIP StaminaCore visual descriptions without changing their gameplay audits.

### 2026-10-11 — Mutant, consumable and sleep labels / preview direction (current)

- The single `MutantHealthRadar` panel is titled **MUTANT DAMAGE AND HEALTH** instead of Mutant Properties. The original mutant hit-damage track and fourteen independently editable health tracks remain intact.
- The `ConsumableMixer` read-only LIVE EFFECT PREVIEW uses **WATER STAMINA COST CUT** for the underlying `WaterStaminaPerAction1` action stamina-drain modifier: original native **−10% SPDrain**, displayed as **10%** reduction. Like all other preview bars, this bar and its reference tick fill **left to right** according to effect magnitude. It is not a draggable slider. Only the sign/reading of the preview changes, not the negative source value, shared water knob, writer or effects. Preview captions are locally width-bounded next to their right-aligned percent readout.
- The three compact sliders directly below the duration ruler use exact, source-distinct descriptions: **WATER +25% STAMINA EFFECT DURATION** (`survival.waterRegenDuration`, `WaterStamina2`, original 5s), **ENERGY -100% STAMINA COST DURATION** (`survival.energyFullCostDuration`, `EnergeticStaminaPerAction2`, 5s) and **ENERGY -30% STAMINA COST DURATION** (`survival.energyPartialCostDuration`, `EnergeticStaminaPerAction1`, 15s). `WaterStamina2` is natively `EEffectType::Stamina`, not `RegenStamina`: do not describe it as a verified regeneration-rate effect. The original seconds-range/steps, interactive behavior, reference markers, and preset/CFG routes are unchanged.
- Sleep's wake-up-percent control is **STAMINA RESTORE STRENGTH**: `SleepStaminaRestore` is an authored stamina-effect strength, vanilla **+100%** (raw `1.0`), not 100 additional stamina points, max stamina or STAMINA/s. **HEALTH RESTORED** is the original `SleepHealthRestore` **300 HP per sleep completion** (not HP/s); actual recovered HP is bounded by maximum HP. No new sleep simulation or CFG parameter.

This current layout specification supersedes old captions, the inverted negative-preview direction and alternate terminology in earlier dated sections. All controls remain compact; visual and gameplay-value models are not conflated.

### 2026-10-11 — Radiation, Core Health, Stamina & Movement compact pass (current)

**Radiation System:** three independently editable **native 270° rotary knobs on one row**, labeled BUILD-UP (`survival.radiationAccumulation`, 0–2.50×, native 0.01×), RECOVERY (`survival.radiationRecovery`, 0–0.10 **PTS/S**, native 0.01 points per second), and HP DAMAGE (`survival.radiationDamage`, 0–2.00×, native 0.01×). No invented radiation net-dose preview or unified artificial scale. Each knob retains source-derived native tick marks, selection/rationale, mouse drag, wheel, keyboard and independent Base Preset right-click reset. Three 181-DIP dials are centered in a 606-DIP bank in the 242-DIP RadiationBalance card. RECOVERY must not be rendered as a multiplier. This **supersedes** all earlier audit/catalog requirements to render three `DrawNativeGauge` vertical controls or a 308-DIP RadiationBalance board.

**Core Health:** a compact source-specific board. Top row pairs an interactive, native MAX HEALTH HP ruler (`health.maxHP`, no synthetic current-health reading) with PASSIVE RECOVERY (`health.baseRegen`). Both upper 105-DIP cards must use the **same shared primary-ruler renderer**: 12-DIP bold title at +15/+12, 19-DIP right-aligned live value at -15/+6, a source-native 5-DIP rail centered at card top +65 with matching 7-DIP handles and muted reference ticks, and 10.4-DIP min/max labels at bottom -20. Current changed **numbers** alone turn gold (units stay neutral); values retain their own HP or HP/s units, including the native-range endpoints. Card boundaries, margins and heights align at all supported widths; do not render PASSIVE RECOVERY using the small 72-DIP generic horizontal-track grammar. No CFG, editing or reset semantics change. Below, the RECOVERY RESPONSE band has only three source-native independent tracks: RECOVERY DELAY (`health.regenDelay`), RECOVERY MULTIPLIER (`health.regenerationScalar`) and LOW-HP RECOVERY RATE (`health.lowHealthRegen`). These are actual existing CFG parameters. The lower row fits three columns from 700 DIP onward, otherwise wraps 2+1. Height 282 / 365 DIP respectively. **No Medkit Power control** and no fictitious Low-HP threshold or player-body health simulation: medkit efficacy remains solely in existing Medical Items UI.

**Core Stamina:** use the exact CORE HEALTH primary-ruler renderer for both independent MAX STAMINA (STAMINA) and BASE RECOVERY (STAMINA/s) source cards, with the shared 105-DIP height, title/number/rail/endpoints alignment and changed-numeric-only gold styling. Centered title CORE STAMINA replaces the old STAMINA & MOVEMENT title and redundant STAMINA CORE subheader. MOVEMENT LIMITS remains a separate heading below. Put the original native MAXIMUM VAULT HEIGHT vertical ruler on the left of MOVEMENT LIMITS, with existing exact WAIST/EYES/ABOVE EYES landmarks and click/reset mapping unchanged. Replace the right-hand floating carry slider with a same-height **MAXIMUM CARRY WEIGHT calibrated kg bar**: native 20–160 KG, 5 KG steps; live value, selected difficulty reference tick and five evenly-spaced source-based guide ticks are rendered in one 175-DIP card. These ticks communicate source limits, **not** newly invented weight/fatigue/sprint game thresholds. The two lower cards align top/bottom in one 382-DIP board with no large dead space around carry weight. The remaining Stamina Usage board still has exactly six native-source movement/melee sliders in the original two-column MOVEMENT / MELEE groups. It is visually tightened from 207 to 187 DIP with 124-DIP group cards and 31-DIP internal row spacing. The six individual costs, 2× reference ruler and writer/preset mappings are unchanged. All modifications are UI-only; no CFG IDs, values, step, constraints or writer operations have changed.

Validation contract: verify the three active Radiation knobs and native rate units, both source-specific Core Health rows and responsive height, the true vault ruler + calibrated kilogram card with matching measured frame, and all six retained Stamina Usage editable channels. Update the old "Seven source-native visual controls" audit to test the actual current renderer rather than outdated vertical gauges and 336/308-DIP board heights. No existing unrelated sliders are converted.


### 2026-10-11 — Economy alignment and native Starting Coupons rail (latest)

The previous 2026-10-11 **plus/minus Starting Coupons stepper is retired**. A direct, source-native **0–100,000** horizontal amount rail replaces it, with live coupon amount, 0K/25K/50K/75K/100K milestones, selected-difficulty reference tick, pointer drag-to-value and exact **10-coupon snapping** using the generic WPF `HitKind.Horizontal` path. Existing Home/End, arrows, PageUp/PageDown and right-click reset remain available; there are no thousands of required +/- clicks and no special coupon mouse-wheel branch. Main/Side Quest reward meters remain independent.

Economy section captions are now **MONEY FLOW**, **MARKET**, **EXPENSES** — no 01/02/03 numbering. Pairable Money Flow panels and Expenses panels use the existing responsive grid with centered, bounded native controls. Compact CouponFlow two-meter layout begins at 390 DIP, allowing its 274-DIP board to align with the 273-DIP Trading board. Service Costs switches to a single 3-knob row at 390 DIP (242 DIP board), with 2+1 only on smaller widths. The compact Service and Repair content is vertically centered when its section row is taller than its native frame; headers remain aligned at the top. Original source, preset and CFG contracts are unchanged.

### 2026-10-11 — Combined global and individual anomaly damage (latest)

**One visible Anomaly Damage card**, not separate Global and Individual sections: `AnomalyDamageRadar` renders the existing eleven independent source sliders plus a native 270° GLOBAL damage knob (`environment.anomalyDamage`, exact 0–2.5× with 0.01× increments). The global source joins the Individual Anomaly Damage UI grouping but its old stand-alone aggregate anchor is hidden; no CFG ID, writer or modifier is removed.

A **direct explanation in the panel** separates the three values: (1) GLOBAL multiplies all eleven individual CFG sources, (2) upper number `RESULT = SOURCE × GLOBAL` is the computed pre-protection effect (not another writable CFG value), and (3) lower number is the individual editable native SOURCE. The shared chart axis `% VANILLA` represents only each individual source relative to its selected Base value: **100% = original individual source; 200% = twice that source; it does NOT include the GLOBAL knob**. The same chart is intentionally not labeled as raw damage points. Razor's source is a multiplier, all other columns use their actual authored units. Direct individual vertical dragging edits native steps; the knob preserves native ticks, angular drag, mouse wheel, selected keyboard arrows/Home/End/Page keys, independent right-click reset, and grey per-difficulty Base marker. Clicking a control selects its source rationale; `R` resets all twelve sources in the unified card. The combined card is 606 DIP high. Existing effective-value provider drives live upper readouts; runtime engine protection and other effects are not simulated.

This is the current approval contract. Any older catalog instructions demanding two independent Anomaly Damage cards, an Economy numbered heading, or CouponFlow +/- buttons are superseded.


### 2026-10-11 — Economy audit initialization-order fix

The CouponFlow mouse-wheel regression check executes during the Economy audit, **before** the generic rotary audit initializes `_knob_source`. It therefore reads the already-initialized `_economy_aggregate` source text. Do not reference late-initialized audit globals from an earlier check: Python `py_compile` detects syntax errors but not `NameError` caused by execution order. Run the full `python tools/audit_project_consistency.py` after the syntax check. Runtime UI, source mappings, and CFG writers are unchanged.


### 2026-10-11 — CouponFlow wheel-handler compile invariant (CS0136)

`AggregateVisualControl.OnMouseWheel` retains separate input paths for the native 10-coupon counter and the shared WPF rotary knobs. The CouponFlow nested branch uses `couponDirection`; the later generic rotary branch retains `direction`. C# disallows reusing the later enclosing-scope local name inside that preceding nested block (CS0136). Keep the variables distinct. `tools/audit_project_consistency.py` asserts both wheel paths and their native step multiplication, so this compile regression cannot recur unnoticed. No visual geometry, CFG bindings, preset behavior or writer contract is changed.


### 2026-10-11 — Economy three-section dashboard (authoritative layout)

**Approved game-centric Economy layout supersedes older six-full-width section instructions, historical horizontal CouponFlow/ServiceCostsBoard descriptions, and older trader-stock descriptions.** The *UI grouping* is implemented in `ParameterViewModel.Group`, not by altering the source `parameters.json` catalog: all original CFG IDs, difficulty baselines, constraints, native min/max/step and BPatch writers remain unchanged. Only these three Economy group headers are visible:

1. **01 / MONEY FLOW**: compact paired `CouponFlow` and `TradingDashboard` panels. `CouponFlow` uses a real **0–100,000 coupons native 10-coupon stepper** (`economy.startingMoney`); minus/plus buttons, keyboard Home/End/arrows/PageUp/PageDown and mouse wheel operate on `CurrentNumber` with its native `TickFrequency`. The center number is selectable; right-click resets only the selected parameter. There is no fictitious money-progress bar. The two independently editable 0–2×/0.01× MAIN QUEST and SIDE QUEST meters are source-bound to `economy.mainQuestReward` and `economy.sideQuestReward`, not a calculated earning projection. `CouponFlow` measures 274 DIP when width ≥470 DIP, 367 DIP otherwise; current-value text uses gold only if modified. `TradingDashboard` retains the direction-correct opposite BUY/SELL meters and independent minimum accepted condition/broken item value sources, with no invented spread or profit calculation.
2. **02 / MARKET**: existing `ItemPriceScalersRadar` with six independent native 0–2× columns (Mutant Parts writes its own item prototypes), and existing `TraderStockBoard` with two 270° native source knobs (Ammo/Medic, 0.25× step). These larger source graphs remain centrally bounded rather than cramped into half-size editors. No inventing inventory slots/stock odds.
3. **03 / EXPENSES**: compact paired `ServiceCostsBoard` and existing `RepairCurve`. Service Costs are **three 270° native WPF knobs** FAST TRAVEL (`economy.fastTravelCost`), UPGRADES (`economy.upgradeCost`), BASE REPAIR (`economy.repairCostBase`); each uses native 0–2×/0.01× and the existing `DrawSourceKnob` snap/tick/drag/wheel/keyboard/reset infrastructure. **BASE REPAIR displays source multiplier as a percent** (0.70x => 70%), without composing a fictional final repair price. At ≥418 DIP the knobs form one bounded three-column bank; below that they wrap 2+1, centered and height 438 DIP instead of 242 DIP. Repair Curve stays the editable four-point FRIENDLY → NEUTRAL → DISLIKED → HOSTILE source graph with native maximums and existing value-based ordering.

`ResponsiveParameterGridPanel` pairs only the small Money Flow and Expenses visual anchors when the Economy content width is ≥700 DIP; otherwise they stack. The Market six-bar graph and Trader Stock remain intact and centered. Cards do not stretch indefinitely; responsive `AggregateVisualControl.MeasureOverride` uses the actual available width for these four paired Economy families, while leaving other families' established measurement contracts untouched. The group header template in `MainWindow.xaml` reveals only the three Economy group labels and keeps headings for all other tabs unchanged. No redundant explanation is shown inside controls. The rationale panel retains detailed descriptions. Audit must verify both catalog names and active implementation, not historical renderers.


### 2026-10-11 — Seven-controller source audit after Stash Tier knobs

The historical seven-source-visual audit must **not** require `DrawNativeGauge(dc, P(tier.Id), ...)` for Stash Rewards: BASIC / STANDARD / RARE Ammo by Stash Tier were intentionally converted to three native `DrawSourceKnob` WPF controls. The audit now checks all three literal CFG parameter IDs inside `DrawCompactStashRewards`, native knob dispatch and bounded 606-DIP bank, plus the three separate BONUS REWARDS horizontal source controls. Radiation Balance **still** uses `DrawNativeGauge` for its three independent native sources; Repair per Reputation **still** uses its four source-point graph and editable vertical hit regions. Guard the correct family in the shared rotary input gate. The CFG writers, ranges and the UI's existing geometry are not modified by this audit correction.


### 2026-10-11 — Shared rotary input audit validation

A single WPF mouse-wheel gate dispatches the shared `HitKind.Knob` renderer across approved source families: PlayerWeaponProfile, AnomalyGlobalDamage, AmmoDistribution, ConsumableMixer, StashRewardProfile, TraderStockBoard, PsyPhantomPressure, EquipmentWearBalance. The static audit validates each required family by independent membership, so extension does not break existing controller contracts. Check Python syntax (`python -m py_compile tools/audit_project_consistency.py`) before running the consistency audit. A syntax fix to the Psy Combat / Equipment Wear audit does not modify WPF control geometry or native CFG mappings.


### 2026-10-11 — Psy Combat and Equipment Wear rotary banks

Psy Combat replaces the former two-axis square plot and side fader with three independent 194×181 DIP native WPF knobs: spawn-cycle delay, phantom count and gear durability damage. Its bleeding toggle remains independently interactive. The small bar preview is **relative only**, not a calculated spawn timeline or deterministic spawn frequency; no inferred AI scheduling rules. Height 378 DIP. Equipment Wear replaces the combined 2D chart with two independent 194×181 DIP native knobs, armor durability and weapon wear per shot, height 242 DIP. Shared native ticks, snapping, drag, wheel and keyboard handling apply to both families. Original source IDs and writers are unchanged.


### 2026-10-11 — Trader Stock native knobs

Trader Stock is a compact two-column 194×181 DIP pair of WPF 270° source rotary knobs, AMMO STOCK (`economy.traderAmmoStock`) and MEDIC STOCK (`economy.medicStock`). The existing `DrawSourceKnob` native grid, snapping, drag, wheel, keyboard and reference reset apply unchanged. Board height is 242 DIP. These are quantity multipliers, not claims about slot count or restocking. Other economy surfaces are unchanged.


### 2026-10-11 — Ammo by Stash Tier rotary

Stash Rewards uses **three independent, compact native-source 270° WPF knobs** for Ammo by Stash Tier: BASIC (`loot.cheapStashAmmoQuantity`), STANDARD (`loot.mediumStashAmmoQuantity`) and RARE (`loot.expensiveStashAmmoQuantity`). Reuse `DrawSourceKnob` and its native parameter range/step, mouse drag, wheel, keyboard and reference-reset behavior, in a centered bank capped at 606 DIP with 194 × 181 DIP cards. No duplicated informational labels. The separate BONUS REWARDS chance/count horizontal rails and their CFG bindings stay unchanged. The family `StashRewardProfile` must be enabled in the shared knob wheel gate.


### 2026-10-11 — Consumable Effects: three source knobs and six live preview bars (latest authoritative UI)

**User-approved replacement applies ONLY above `EFFECT DURATION / SECONDS` in `ConsumableMixer`.** Remove the three horizontal strength sliders and two passive instant/sustained text-readout cards. Their replacement is **three compact, independently editable 270° WPF rotary knobs in one centered row** (max bank width 620 DIP, shared `DrawSourceKnob`/`HitKind.Knob`) above **one source-bound LIVE EFFECT PREVIEW graph containing six read-only bars**. The knob names and real `GameData/EffectPrototypes.cfg` sources are **INSTANT STAMINA** = `survival.instantStaminaRestore`, **WATER BUFF** = `survival.waterStaminaEffectStrength`, **ENERGY REGEN** = `survival.energyDrinkStaminaRecoveryStrength`. All retain their exact **0–2x / 0.05x native range and steps, Vanilla/Base 1x**, reference tick, centered value, gold-only-when-modified number, correct tick graduation, mouse angular drag/wheel, keyboard, one-source right-click reset and family `R` reset. No new source, writer field or second slider exists.

**LIVE EFFECT PREVIEW** is one frame with two side-by-side subgraphs. **INSTANT STAMINA**: WATER = `+38% × instant multiplier` (scale 0–76%), ENERGY = `+50% × instant multiplier` (0–100%), LIMITED ENERGY = `+100% × instant multiplier` (0–200%). **SUSTAINED EFFECTS**: WATER REGEN = `+25% × water buff` (0–50%), WATER STAMINA COST CUT = magnitude of `−10% × water buff` (0–20% cost reduction, with bar and reference growing *right* from zero while native SPDrain stays negative), ENERGY REGEN = `+200% × energy regen` (0–400%). These are the **exact six preexisting authored derived values**, not DPS estimates, extra effects or inferred effectiveness. Each bar has its own correct scale and muted native reference tick. Preview numbers are gold only when their controlling source is changed; captions remain neutral. Hovering/choosing a knob highlights exclusively its one, two or three linked bars, respectively; there is no preview drag target and no separate persisted selection.

Layout positions: knob cards from Y=53 DIP (height 181); live preview from Y=250 (height 211); the previous entire duration frame starts at the shared **`ConsumableDurationTop = 475` DIP**. `CompactConsumableHeight` and the renderer both use this same constant to avoid cut-off. **The full preexisting duration rendering block after `// A true seconds-space editor` remains literally unchanged**: all five main real-seconds timeline lanes, three independent short-duration sliders, visible second ticks and vanilla markers, 270s optional limits, universal 20-DIP `OVERRIDE LIMITS` checkbox, original snap/dependency logic, CFG writer, and native presets remain exactly as before. The duration section is translated downward only; its internal layout, source IDs and behavior must not be redesigned in this change. Earlier horizontal-strength/text-readout guidance and earlier duration redesign history are superseded ONLY for the upper strength/summary area. Local .NET/Wine and actual-game acceptance pending.


### 2026-10-11 — Seven gamer-centric native visual controllers (latest authoritative UI contract)

Implemented directly in `AggregateVisualControl` as source-backed WPF drawing and hit targets, not fake previews or new gameplay parameters. This latest user-authorized design supersedes earlier slider/card geometry for the exact seven families below; unrelated controls keep their prior design.

1. **Economy / REPAIR PRICE BY REPUTATION** (`RepairCurve`, **324 DIP**): one bounded, interactive **4-point reputation curve**: FRIENDLY → NEUTRAL → DISLIKED → HOSTILE. Points are individually vertical-drag editable on a shared **0–3x display Y-axis**, but remain restricted to each native domain: Friendly/Neutral/Disliked 0–2x, Hostile 0–3x, all native 0.01x steps. Small per-point ceiling notches indicate source-specific maxima; the connecting current polyline and grey dashed actual vanilla reference line are read-only, not separate controls. True current numbers are below each label, gold only if source-modified. Each point has its own source rationale/right-click reset; existing real-value source ordering/cascade in the coordinator is preserved. No fabricated final repair bill.
2. **Economy / TRADING** (`TradingDashboard`, **273 DIP**): two independent **opposed horizontal price meters** in the top row: YOU SELL TO TRADERS (`economy.buyCondition`, 0–2x/0.01) increases rightward, YOU BUY FROM TRADERS (`economy.sellCondition`, 0–2x/0.01) increases leftward. Only the *visual orientation* is mirrored (mouse mapping reverses with it); native CFG values and writer semantics are NOT inverted. Each has an exact per-difficulty Base tick and current number. MINIMUM ACCEPTED CONDITION (`economy.traderMinBuyCondition`, 0–100%) and BROKEN ITEM VALUE (`economy.itemValueFloor`, 0–20%) stay separate native horizontal cards beneath. This is not a simulated bid-ask spread or trade profit estimate.
3. **Loot / STASH REWARDS** (`StashRewardProfile`, **382 DIP wide / 465 DIP narrow**): three equal independent **tier reward rack vertical gauges**, BASIC, STANDARD, RARE, centered as a bounded row; each edits its exact `loot.cheap/medium/expensiveStashAmmoQuantity` original 0.25–2x, 0.25x source, with its native reference marker. The three separate actual generator reward editors stay beneath as compact horizontal controls: RGD-5 CHANCE (0–100%, 0.05 native), RGD-5 AMOUNT (0–4 integer), COUPON CHANCE (0–100%, 0.01). Never infer a guaranteed grenade from a successful-roll amount. No extra tier probabilities or duplicated anchors.
4. **Survival / SLEEP SYSTEM** (`SleepingDashboard`, **370 DIP**): `survival.minimumSleepHours` now uses a compact **14-position stepped hour selector**, positions 1–14 in the native source's exact 1-hour increments; each clickable cell directly edits the same numeric CFG value. Sliding the pointer along the selected row, keyboard arrows/Home/End, exact reference reset, and family R continue to operate. The Vanilla **7 h** cell has a muted reference underline; only modified current values use gold. The other three original controls retain native independent horizontal tracks for sleep eligibility (fatigue points), wake-up HP restored and wake-up stamina restored. No invented sleep quality/HP-rate computation.
5. **Master / SEVERE FATIGUE** (`SevereFatiguePenaltyBoard`, **376 DIP**): five compact native-source **vertical penalty equalizer gauges** in one centered row after the existing universal bundle switch: STAMINA LOST (0–40%, step 1 percentage point), CARRY LOST (0–40%, same), RECOIL (0–110%, same), AIM SWAY (0–0.8x/0.01) and SHOT SPREAD (0–1x/0.01). Each gauge has its own independent normalized 0–100% *track position* representing its personal min/max, with displayed **true source value and unit**, not a shared scalar. Disabled-source handling, individual right-click reset, whole-group R reset, tooltip, writer and dependency toggle behavior are retained.
6. **Survival / RADIATION SYSTEM** (`RadiationBalance`, **308 DIP**): three compact independent **vertical radiation gauges**: BUILD-UP (`survival.radiationAccumulation`, 0–2.5x/0.01), RECOVERY (`survival.radiationRecovery`, 0–0.10 PTS/S/0.01), HP DAMAGE (`survival.radiationDamage`, 0–2x/0.01). Each gauge shows its own native min, max, base tick and live actual unit. No synthetic net-dose or combined health-damage calculation. Full pointer/touch-equivalent mouse editing, keyboard and original per-source CFG writers remain intact.
7. **Stamina / STAMINA & MOVEMENT** (`StaminaCore`, **336 DIP**): Maximum Vault Height becomes one **vertical native Unreal-unit (`uu`) ruler** on the left, editing the original `stamina.vaultMaxHeight` 70–300 uu in exact 1-uu steps. The existing source-marker points WAIST=130, EYES=225, ABOVE EYES=300 are labelled, clickable and separate from the real vanilla Base marker (130). A vertical current cap, 50-uu landmark grid and precise integer current value replace only the old vault slider. Other three independent Stamina Capacity, Base Recovery and Maximum Carry Weight controls remain native horizontal tracks, with Maximum Carry Weight centered vertically beside the taller vault card. No metre conversion or new vaulting capability is invented.

**Cross-family interaction contract:** actual stored `ParameterViewModel` sources own each hit target. Click/drag, native step snapping and arrow/Page/Home/End input, hover only on the real editable handle, source selection/right rationale, right-click one-source reference reset and `R` all-family reference reset must remain functional and accurately reflect dependency-disabled states. Never recolor neutral labels/scale/reference numbers just because a section contains modified values. The original CFG/BPatch writer, source membership, counts, per-difficulty Vanilla/Base presets and saved preset format are unchanged. Local .NET publish, Wine rendering and in-game evaluation are pending.


### 2026-10-11 — Rotary tick marks follow native CFG editing steps (current authoritative rule)

**Applies to all 8 source-backed WPF rotary controls**: Your Weapons (Weapon Damage / Headshot Damage / Jam Frequency), Global Anomaly Damage (Overall Damage Multiplier), and Loot > Breakable Boxes (four Ammo Family Weights). The former hard-coded eleven graduation lines (`tick=0..10`) were inaccurate and are removed. The shared `DrawSourceKnob` computes tick positions as **`Minimum + nativeStepIndex * TickFrequency`**, then uses precisely the same native interval / 270° scale as mouse angular editing and `Snap` (whose origin is the parameter's native Minimum). First and last native boundaries are always drawn; every intermediate drawn line is a real reachable edit step, never an invented 10% slice of the dial. Muted marker positions for the selected vanilla Base Preset are **independent of the editable grid** and are not silently quantized.

Native marker counts: **Weapon Damage** 0.25–2x / 0.25x = **8** marks; **Headshot Damage** 0.5–4x / 0.25x = **15**; **Jam Frequency** 0–2x / 0.25x = **9**; each of the **four Ammo Family Weights** 0–3x / 0.25x = **13**. Every original 0.25x step has one visual mark. **Global Anomaly Damage** 0–2.5x / **0.01x** has **251 reachable values (250 native intervals)** but its ~47-DIP-radius ring cannot fit 251 legible strokes; the shared renderer draws **every tenth native step** (**26 marks at 0.10x intervals**), with major marks at 0.5x, while pointer, wheel, arrow keys and preset values still retain **full 0.01x precision**. The legibility sampling always chooses `1/2/5/10/...` **integer native step strides**, never arbitrary fractional intervals, and ends on real bounds. The outer tick lengths are bounded to prevent clipping of the four narrower Loot cards.

**Important reference exception:** the Novice Base Preset for Weapon Damage is **1.30x**, which is *not* on its user-editable 0.25x grid. Its separate grey reference notch must stay at exactly 1.30x, between neighboring native marks; Reset returns to 1.30x, but ordinary manual click/scroll stays on 0.25x step values. This is deliberate and not a wrongly placed graduation. All CFG writers, per-source ranges, native snapping, the SNG nonempty-pool guard, preview graphs, preset keys and existing input/reset behavior remain unchanged. The static consistency audit now checks all eight native tick grids and prohibits a return to the fixed eleven-line visual scheme. Local .NET/Wine visual acceptance remains required.


### 2026-10-11 — Ammo Family Weights: four native rotary knobs (authoritative)

Inside Loot > **BREAKABLE BOXES**, only the **AMMO FAMILY WEIGHTS** subsection changes presentation: its four independent source-backed horizontal sliders are replaced by **four compact WPF rotary knobs in one centered row**. Labels and order: **9×18 / 9×19**, **.45 ACP**, **5.45 / 5.56**, **12 GAUGE**. Each uses the canonical shared `DrawSourceKnob` renderer and `HitKind.Knob`, the same 270° circular dark face, gold current arc/indicator, muted per-source baseline tick, centered current `x` value (gold only when modified), and muted native endpoints as Your Weapons / Global Anomaly Damage. No additional labels, synthetic odds, or full-width individual controls. The bank is bounded to **780 DIP**, with four equal-width 181-DIP cards and 10-DIP gaps. The **Breakable Boxes board measures 715 DIP** (previous 680) to avoid overlap with the two pool previews.

Original CFG parameters stay **independent, 0–3x, 0.25x native steps**, with authored vanilla 1x: `loot.ammoBoxWeight918`, `loot.ammoBoxWeight045`, `loot.ammoBoxWeight545`, `loot.ammoBoxWeight012`. Mouse angular click/drag, mouse wheel, keyboard arrows/Page/Home/End, right-click one-source reset and R family reset retain existing native snapping. Editing the **last positive SNG member** below one tick must still be corrected via `EnforceAmmoPoolValidity`: SNG cannot become all-zero; this applies to pointer AND wheel edits. The two original **AMMO YIELD** and **GRENADE YIELD** controls remain horizontal and unchanged, as does the read-only eight-caliber ammo count preview. The two **SNG/NATO POOL** normalized composition bars remain read-only with permanent source-color swatches, caliber names, and exact percentages; zero-weight families do not silently gain generator rows. Original `GameData/ItemGeneratorPrototypes.cfg` weight/count writer, baseline manifest and preset fields are unchanged. This 2026-10-11 authorization supersedes older Loot text prescribing four horizontal family sliders, but no other Loot family redesign is authorized. Build/Wine and in-game confirmation pending.


### 2026-10-11 — Global Anomaly Damage single knob (current authoritative contract)

**GLOBAL ANOMALY DAMAGE** (`AnomalyGlobalDamage`) now contains **one centered compact WPF rotary knob**, labeled **OVERALL DAMAGE MULTIPLIER**. It replaces the former `DrawEconomyCard` horizontal slider; all prior global-anomaly horizontal-slider descriptions are historical and superseded by this section. It shares **the exact same `DrawSourceKnob` / `HitKind.Knob` renderer, 270° arc, native source-selection semantics and input handlers as Your Weapons**, with one 194×181 DIP inner card and a **242-DIP measured top-level section**. There is no second slider or preview, and no full-width knob stretching.

Native source: `environment.anomalyDamage`, multiplier **0–2.5x**, **0.01x native step**. The real Base reference marker changes with selected difficulty (Novice **0.30x**, Stalker **1.00x**, Veteran **1.45x**, Master **1.75x**). Center current value and its `x` suffix turn yellow only when different from the selected reference; a muted reference tick and neutral endpoints do not become gold. Clockwise angular click/drag and scroll wheel adjust only this CFG value; the center is selection-only, the unused lower quadrant clamps to its nearest endpoint. Keyboard arrows, Page Up/Down, Home/End, right-click reset and R reset follow the existing shared knob contract. `ParameterSelected` continues to select the actual source rationale.

**No CFG/logic changes:** the source keeps the same `GameData/DifficultyPrototypes.cfg` / `EnvironmentDifficulty.Anomaly_Damage` writer target, preset key, selected-difficulty baseline, and layered multiplication with the 11 independent individual anomaly values. This is a WPF presentation/interaction change, not a new synthetic source or a WinForms dependency. Local dotnet/Wine visual and in-game behavior still require verification.


### 2026-10-11 — YOUR WEAPONS rotary knobs (current authoritative contract)

The **YOUR WEAPONS** section uses exactly **three compact, independent WPF rotary knobs in one row**, ordered **WEAPON DAMAGE**, **HEADSHOT DAMAGE**, **JAM FREQUENCY**. This replaces and supersedes all earlier Your Weapons horizontal/vertical slider specifications. The board is a single full-width Combat section with **242-DIP** measured content height and **three equal inner cells centered inside a maximum-620-DIP group** (18-DIP margins, 12-DIP gaps), not a full-width control per source. Old inactive horizontal weapon-lane methods are removed.

Each knob has a dark circular face, 270° muted track, a gold live arc/indicator, a small grey **selected Base Preset reference tick**, an in-center current multiplier (neutral until modified, then gold), and neutral native min/max under the arc; labels sit above. No duplicate BASE text, fake DPS/TTK, invented jam chance, or explanatory footer. Use shared theme brushes, industrial frame, centered heading and hover-only white indicator. **Only current modified values turn gold**, including their x unit.

All three knobs edit the same independent real CFG properties as before: `combat.playerWeaponDamage` **0.25–2x**, `combat.playerHeadshotMultiplier` **0.5–4x**, `combat.weaponJamming` **0–2x**, each with **0.25x snapping** and independent preset persistence. Clockwise angular dragging/clicking chooses a source value; the bottom gap clamps to the closest end, clicking the center selects without editing. Mouse wheel, arrow keys and Page Up/Down adjust by native steps; Home/End snap to limits; right-click resets one source, R resets all three. The source selection/rationale, CFG/BPatch writer and preset round-trip are unchanged. This is **WPF-native**, not a WinForms dependency. Local publish/Wine visual and actual-game confirmation remain pending.


**2026-10-10 — Human Squad Size warning cleanup:** removed the unused `minAxis` constant from the vertical-bar renderer (`CS0219`). The 0–3x ruler, 0.25–3x source range, slider behavior, CFG/ BPATCH mapping and preset semantics are unchanged. Local warning-free publish is not yet verified.


### 2026-10-10 — Individual anomalies inherit Global Anomaly Damage

All eleven **INDIVIDUAL ANOMALY DAMAGE** vertical editors now show their **effective strength** above the native authored source value, derived live as `individual source × environment.anomalyDamage`. The selected vanilla difficulty supplies the global default (Novice 0.30x, Stalker 1x, Veteran 1.45x, Master 1.75x) and moving the global slider changes the combined effect without overwriting individual settings. The upper readout is the combined value, the muted secondary readout is the editable native CFG value; the vertical handle, baseline-relative 0–200% Y ruler and original source range continue to edit only the native per-anomaly field. Razor displays its combined coefficient as x; its existing low/high effect breakdown remains in the parameter detail. The actual writer retains one global DifficultyPrototypes `EnvironmentDifficulty.Anomaly_Damage` source plus eleven individual anomaly sources, with no additional baked-in multiplier and no double scaling. Preset formats and existing mappings are unchanged. Local publish/Wine and runtime validation pending.


### 2026-10-10 — Human Squad Size and Individual Anomaly Damage vertical editors

**HUMAN SQUAD SIZE** is now four independent one-row Medical Items-style vertical bars (NEWBIE, EXPERIENCED, VETERAN, MASTER) on a shared **0–3x SQUAD SIZE** ruler. The native source domain remains **0.25–3x**, step **0.05x**, with each bar showing its *effective integer NPC cap* using the existing round-half-up rule and its multiplier in a muted secondary line. The actual CFG multiplier, rank-specific selection callback, muted reference marker, individual right-click reset, keyboard adjustment and R reset are preserved. No new domain or control is created.

**INDIVIDUAL ANOMALY DAMAGE** is now eleven independent vertical bars in one compact row (Electro, Chemical, Fire, Carousel, Toxic Cloud, Steam, Clicker, Razor, Soap Bubble, Fireball, Diamond). Their individual source values are shown above the handles; a common **0–200% DAMAGE** ruler measures each source relative to its own audited 1x reference, not absolute HP across unlike anomalies. All eleven native sources have a 0–2x reference-relative limit and preserve their different real CFG numbers and native steps (Razor is itself an x multiplier). Only changed current values turn gold; baseline ticks are muted. Exact source writer mapping, individual selection/help callback, right-click source reset, keyboard input and R reset remain unchanged. The anomaly panel and XAML host now measure **360 DIP**, human panel **350 DIP**, with compact one-row controls and no redundant text. Local build/Wine visual and in-game checks remain pending.


### 2026-10-10 — World Item Spawns heading

The former **WORLD PLACEMENT** panel heading is now **WORLD ITEM SPAWNS**. This is a display-title change only: existing placement sources, native controls, internal identifiers, presets and CFG/BPatch writers remain unchanged.


### 2026-10-10 — World Loot Depletion vertical bank (authoritative)

The **WORLD LOOT DEPLETION** editor uses five independent, directly editable vertical removal bars in one compact row: AMMO BOXES, F1 GRENADE BOXES, FOOD & DRINK BOXES, MEDICAL BOXES, and LOOSE WORLD LOOT. A single truthful **0–100% REMOVED** Y ruler, current percent above each bar, discreet native reference ticks, and category names below follow the Medical Items / Item Value Layers source-bar grammar. Each control retains its real 0–1 CFG range, 0.01 increment, distinct source writer, reset-on-right-click, keyboard arrow editing and panel-wide R reset. Only modified values are gold. The frame and XAML host both measure 330 DIP, minimum renderer width 600 DIP, with no second row or redundant legend. No loot-domain merge, unique-weapon override, preset or BPatch mapping change. Base/DLC1 population evidence remains in the source audit and parameter definitions rather than adding a noisy legend to the direct editor. Local build/Wine visual verification remains pending.


### 2026-10-10 — Item Value Layers vertical controls (authoritative)

The **ITEM VALUE LAYERS** editor is now a compact, one-row six-column vertical source bank, following the Medical Items direct-edit grammar. CONSUMABLES, AMMO, ARMOR, WEAPONS, ARTIFACTS and MUTANT PARTS each have an independent native vertical drag handle, a current `x` multiplier above the bar, a muted reference tick, and a short item caption below. All six audited CFG values range from **0.00x to 2.00x**, with **0.01x** steps, so the editor uses one truthful **0–2x VALUE** ruler at left rather than unrelated per-card scales. Only modified current numbers turn gold; no Base/Vanilla legend or duplicate bounds are shown. The frame measures 330 DIP high at a minimum 560-DIP width; the original six real parameters, distinct mutant-parts ItemPrototypes Cost writer, keyboard arrows, right-click individual reset and R all-reset remain intact. This visual change does not modify CFG targets, preset format or writer rules. Local publish/Wine and game validation remain pending.
Build fix (2026-10-10): `ItemPriceScalersRadar.OnKeyDown` uses a distinct loop-local name for the six-source R reset to avoid C# CS0136 shadowing of the selected key-control pattern variable. UI behavior and CFG mappings are unchanged; local build verification pending.



### 2026-10-10 — Medical Items shared Override Limits (current contract)

The 370-DIP Medical Items frame places **FOOD HEALING at top-left** and one canonical **OVERRIDE LIMITS checkbox at top-right**. This is a UI-only `medicalOverride` preset flag owned by `health.bandageHealing`; no synthetic CFG boolean or new writer route. OFF (default, including legacy presets) keeps all twelve sources' independent catalog maxima. ON expands their independent caps to the existing physical axes: **HEAL 200 HP, BLEED 100 PTS, RAD 200 RAD**. Individual sliders are never linked or synchronized. Disabling Override clamps only values beyond their respective original source caps; source edits persist via their existing CFG/BPatch writers. Checkbox retains canonical 20-DIP appearance, click/hover, right-click reset, whole-panel R reset, tab reset, and baseline reset. Numeric labels, compact row, reference ticks, and independent source writers remain unchanged. Local Wine visual and in-game confirmation pending.


### 2026-10-10 — Beer and Vodka independent RAD removal (latest binding contract)

Within the **single MEDICAL ITEMS card** the right-hand RADIATION REMOVAL bank now has **four compact vertical sliders on one row**: **SCIENTIFIC MEDKIT**, **ANTI-RAD**, **BEER** and **VODKA**. There is no second-row, duplicate standalone Radiation Treatment card, or separate consumable alcohol antirad slider. The RAD bank is given additional horizontal space by tightening the four gold HEAL / copper BLEED pairs on the left; at least 820 DIP board width is reserved so all 12 numeric columns remain one row without clipping. Each column uses the shared horizontal cap/white-on-hover and independent source-native drag/keyboard/right-click/R reset; the RAD bank keeps a separate teal 0–200 vertical scale, with numbers not conflated with HP or bleeding points.

**Actual original CFG prototypes:** `BeerAntirad1.ValueMin/ValueMax=-10/-10`; `VodkaAntirad3.ValueMin/ValueMax=-50/-50`. New independent positive-unit control IDs: `health.beerRadiationRemoval` (vanilla **10 RAD**, **0–20 RAD**, 5-RAD native steps) and `health.vodkaRadiationRemoval` (vanilla **50 RAD**, **0–100 RAD**, 5-RAD native steps). Scientific Medkit remains 60 RAD/120 max; Anti-Rad 100 RAD/200 max. Both new controls write exclusively to their own source prototypes via the existing positive-to-negative `negateSet` operation; neither affects intoxication, drink duration, alcohol tolerance or the other drink. The previous `survival.alcoholRadiationRemoval` shared 0–2x parameter and its common Beer/Vodka CFG ownership have been retired from the catalog/Consumable Effects UI. **Preset compatibility:** when an old preset still contains the shared multiplier and lacks new individual drink values, load converts it to Beer `10 × old multiplier` and Vodka `50 × old multiplier`, retaining even fractional authored RAD amounts; new presets persist the two independent positive-unit values. Thus default 1x restores 10/50 without changing how the original game works.

The existing Medical Items anchor `health.bandageHealing` reflects changes in every HEAL/BLEED/RAD source plus Food Healing, but production CFG writing remains strictly per-source. No new effect, source ID collision or duplicate writer output is allowed. This current specification overrides historical shared-alcohol and two-RAD-bank UI descriptions.

### 2026-10-10 — Medical Items: compact HEAL/BLEED row plus RAD removal bank (current authoritative layout)

**MEDICAL ITEMS** is a single 370-DIP-high frame containing **four closely paired HEAL/BLEED item clusters in one horizontal row on the left** (Bandage, Medkit, Army Medkit, Scientific Medkit) and **a fifth, dedicated RADIATION REMOVAL group on the right** (Scientific Medkit and Anti-Rad). Do **not** create or revive a separate Radiation Treatment card, aggregate anchor, or an additional row. The HEAL and BLEED columns keep their two real independent physical axes: vertical **HP** in gold (0–200) on the far left and vertical **PTS** in copper (0–100) between the medical pairs and the RAD bank. The narrower right-hand pair uses **teal** (`RadiationAccent`) for both bar-top handles and the **vertical RAD Y-axis title**, with its **own 0–200 RAD scale** (0/50/100/150/200). Units are not converted or normalized across these distinct physical axes. Food Healing stays an independent checkbox at upper right.

In each left item pair, the **HEAL caption below its vertical bar is now gold** to match the gold healing bar (the BLEED caption remains copper to match its secondary bar). Shrink medical pair spacing to `Min(23 DIP, laneWidth × 0.22)`, medical bar widths to `Min(39 DIP, laneWidth × 0.31)` HEAL and `Min(27 DIP, laneWidth × 0.21)` BLEED, and reserve `ActualWidth − 334 DIP` (minimum 270 DIP) for the four-item medical chart and a **compact right bank starting 55 DIP beyond that chart**. The existing four-item card order and on-card labels remain; on very narrow charts, stagger the BLEED numeric label down enough not to collide with HEAL numeric labels. Keep a single horizontal row throughout rather than stacking or spreading into a second large panel.

The radiation bank has **two full native vertical handles** with the same `VerticalBarHandleChrome` current-value cap / white-hover behavior as the medical bars: **Scientific Medkit 60 RAD reference, 0–120 RAD editable** and **Anti-Rad 100 RAD reference, 0–200 RAD editable**, both in **5-point steps**. They have separate actual numeric readouts and muted native reference/max ticks. Drag, keyboard arrows and right-click reset target only the selected source; `R` resets all eight HEAL/BLEED bars, both RAD bars and Food Healing. All **11 source parameters** (4 healing + 4 bleeding + 2 radiation removal + 1 Food Healing checkbox) live under the existing visible `health.bandageHealing` UI anchor. They remain **11 independently persisted CFG-backed controls**, with the original sign-converting `negateSet` radiation/bleeding patch writers unchanged. Modified-state tracking includes both radiation children. Supersede historical 4x2-only and detached Radiation Treatment UI contracts; this is visual regrouping, not gameplay coupling.

### 2026-10-10 — Medical Items colored vertical Y-axis titles (current binding refinement)

In the existing **MEDICAL ITEMS** paired vertical-bar graph, the **left HP axis title** is **vertical (−90°)**, centered beside its 0–200 HP ruler and drawn in the **same gold AccentBrush as the HEAL columns**. The **right PTS axis title** is **vertical (+90°)**, centered beside its 0–100 PTS ruler and drawn in the **same copper BleedingAccent as the BLEED columns**. The titles use the reserved side gutters (left `chart.Left − 38 DIP`, right `chart.Right + 44 DIP`) and do not interfere with horizontal muted axis tick values or the chart/column hit areas. Both must match the respective column colors, not swap sides or inherit neutral gray. No extra legend, axis scaling change, increased chart size, preset or CFG changes are introduced.

### 2026-10-10 — Medical Items final spacing and contrast refinement (latest binding design)

Keep the **four HEAL/BLEED vertical pairs in one MEDICAL ITEMS row**, but tighten each pair with `spread = Min(27 DIP, laneWidth × 0.235)` rather than the former 35-DIP spread. The gold HEAL bar stays wider and on the left; the copper BLEED sub-bar stays narrower and on the right. This must not merge the independently editable hit areas or overlap the HP/PTS readouts at the existing 560-DIP minimum board width. Tone down the *native maximum* gray cap to muted opacity **0.38**, stroke **0.8 DIP**, and the separate muted reference tick to opacity **0.68**, stroke **1.35 DIP**, retaining the brighter current-value top caps. The **Food Healing OFF checkbox** retains `BooleanCheckboxChrome` universal 20-DIP shape, checkmark and hover behavior, but receives a clearer muted border (opacity **0.75**) in the Medical Items board. No extra UI framing, text, enlarged board, CFG/preset changes or modifications to other checkboxes.

### 2026-10-10 — MEDICAL ITEMS: four HEAL/BLEED paired vertical controls (authoritative UI)

The Health tab shows **one full-width MEDICAL ITEMS frame**, replacing separate MEDICAL HEALING and BLEEDING TREATMENT cards. **Exactly four item clusters in one horizontal row**: BANDAGE, MEDKIT, ARMY MEDKIT, SCIENTIFIC MEDKIT. Every cluster contains **two independently editable vertical columns**: a **wider, gold HEAL** bar on the left (HP restored) and a **narrower, copper-colored BLEED** bar immediately to its right (bleeding points removed). Their **separate actual HP and PTS readouts** sit directly above the bars; small HEAL/BLEED captions distinguish the controls, and the item name sits underneath its pair. The two effects are visually grouped only; there is **no value linking or dependency**.

The compact board is **370 DIP high**, remains one row across all window widths, uses four equal item cells inside the existing max-920-DIP renderer, and has two clearly labeled simultaneous physical rulers: **HP 0–200 at the left** and **PTS 0–100 at the right**, marked in 50-HP / 25-PTS steps. These aligned Y coordinates do not imply the two measures are interchangeable. Healing true native maxima remain **40/140/170/200 HP** respectively; Bleeding true native maxima remain **100/30/70/50 PTS** respectively, with Bandage's max **1x (100 PTS)**. Both use native 5-point increments and **independent native-bounded hit zones**. Reference/native-max ticks remain muted gray; only genuinely changed numeric readouts receive the relevant color. Both bar types share `VerticalBarHandleChrome`: their horizontal top caps become white with subtle glow on hover and track their exact own value during dragging. Right-click resets the selected HEAL or BLEED source, arrow keys edit the last-selected bar, and `R` resets all four pairs plus Food Healing. The existing **Food Healing checkbox** is retained compactly at the upper-right inside this same frame.

The **single visible UI anchor is `health.bandageHealing`**. All eight original numeric backing parameters plus `health.foodHealing` stay live, individually persisted and handled by the existing CFG writer (including bleeding `negateSet` paths), and changes to any of them count as modification of the Medical Items card. The old `BleedingTreatmentMixer` UI family, duplicated standalone card and source renderer are retired. This supersedes older standalone Bleeding Treatment and Medkit Healing layouts elsewhere in the historical design documentation; preserve all source mappings and do not introduce eight disconnected or horizontally stacked sliders.

### 2026-10-10 — Bleeding Treatment: 100-PTS Y axis, Bandage maximum 1x (current)

The **BLEEDING TREATMENT** vertical-bar editor uses a common **Y axis 0–100 bleeding points**, with labeled steps **0 / 25 / 50 / 75 / 100**. The independent **Bandage** `health.bandageBleeding` slider is now limited to **0–100 PTS** in 5-PTS increments: 100 PTS is both its original reference and its hard upper editing limit (**1x**, not 2x). Medkit, Army Medkit and Scientific Medkit retain independent native **0–30 / 0–70 / 0–50 PTS** ranges and 5-PTS steps, including matching bounded hit maps. On the common Y axis the Bandage original 100-PTS bar reaches the top; gray native maximum and reference ticks retain their meanings and the gold/white horizontal hover cap stays aligned to the editable current amount. The `negateSet` CFG writer and source reference values remain untouched. Old presets containing Bandage values above 100 are clamped through the existing ViewModel setter. This supersedes previous Bleeding Treatment 200-PTS-ruler / 200-PTS Bandage UI contracts, not historical source evidence.

### 2026-10-10 — Medical and Bleeding vertical-bar hover handles (current authoritative contract)

**MEDKIT HEALING** (Medkit, Army Medkit, Scientific Medkit) and **BLEEDING TREATMENT** (Bandage, Medkit, Army Medkit, Scientific Medkit) use one common `VerticalBarHandleChrome` design instead of a circular handle / hover halo. Each editable vertical bar has a **short horizontal gold cap across its current-value top edge**. Hovering that bar produces a **white cap with subtle horizontal glow**, following the actual current HP/PTS height as the value is dragged; moving off restores the gold cap. Native per-item maximum bounds, gray reference ticks, chart Y axis, number formatting, direct source-value editing, presets, mouse/keyboard inputs and CFG writer are unchanged. The ordinary circular generic `AggregateVisualControl.DrawHoveredHandle` overlay is disabled **only** for `BleedingTreatmentMixer` vertical targets; `MedicalHealingRadar` also stops drawing its circular medkit-chart ring. Bandage's **separate horizontal slider** retains the usual circular handle/hover. No extra floating circle, bogus marker, explanatory text or expanded layout is allowed.

### 2026-10-10 — Hunger LOW single-halo correction (current binding UI contract)

In `AggregateVisualControl / HungerLadder`, the interactive **LOW** threshold has exactly **one** yellow hover glow, centered on its actual circular handle at `(lowX, Y(0))` on the top edge of the Stamina Recovery Loss plot. That handle already uses `DrawHumanAxisHandle`; suppress the generic `DrawHoveredHandle` overlay **only** for the `survival.hungerLowThreshold` horizontal target in the HungerLadder family, because its tall 2D hit-map would incorrectly draw a second glow at the plot's vertical midpoint. Other hunger handles (MEDIUM/SEVERE), graph geometry, values, selected ring, hover interaction and editing remain unchanged. Do not add a second marker, duplicate legend or unused visual spacing.

### 2026-10-10 — Mutant Properties difficulty marker interaction (current authoritative contract)

Inside the single **MUTANT PROPERTIES** card, the **MUTANT HIT DAMAGE** track displays complete **NOVICE**, **STALKER**, **VETERAN** and **MASTER** labels in uppercase below their native difficulty reference dots. Labels and dots are independent click/hover targets. Default labels remain muted; hovering either the dot or its text changes that marker's dot and **label to white** and shows a hand cursor. Clicking either one calls `SnapCurrentNumberToMarker` on the existing `combat.mutantDamage` ViewModel and sets its real value to the selected difficulty's **exact authored reference** (Novice 0.35x, Stalker 1.00x, Veteran 1.35x, Master 1.50x). Marker clicks have priority over the rail's overlapping hit rectangle, are single-click (no dragging) and bypass 0.10x mouse/keyboard step quantization while keeping all standard preset/CFG edits and modification highlighting. Mouse-leave restores muted color. Right-clicking a marker resets the underlying damage parameter like right-clicking the rail. This is a focused visual/interaction refinement: do not add a separate card, buttons, extra labels or highlight vanilla by default.

### 2026-10-10 — Mutant Properties unified card (current authoritative layout)

The existing Mutant Health radar frame is now a **single MUTANT PROPERTIES card**. Directly below the header, the full-content-width **Mutant Hit Damage** rail is rendered *inside the same frame*, showing complete Novice / Stalker / Veteran / Master markers; below it stays the two-column, fourteen-mutant health grid. The old separate `combat.mutantDamage` parameter card is hidden only in UI; its actual ViewModel, presets and CFG writer remain intact and independent. Mouse drag and arrow editing, right-click reset and group R reset operate on the embedded damage slider as well. Layout height is measured at 605 DIP and its member cards are shifted down; no disconnected standalone row or duplicate control. The explicit full-width exception for the former standalone row is removed.

### 2026-10-10 — Mutant Hit Damage top full-width layout (current)

Within **Mutant Health**, `combat.mutantDamage` is the first full-width row, above the Mutant Health radar. Only this one slider receives the full section width to clearly display complete reference difficulty names **Novice, Stalker, Veteran, Master** instead of N/S/V/M. Its ordinary compact card/sliding behavior, marker hit targets, source ID, values and writer remain unchanged. The full-width exception is specific to this section; other independent sliders keep the compact responsive grid. Do not restore the earlier below-radar or orphaned placement.

### 2026-10-10 — Mutant Hit Damage section placement

The existing **Mutant Hit Damage** slider is a member of the **Mutant Health** Combat section, immediately after the Mutant Health radar, not an orphaned standalone **Mutant Combat** section between framed panels. It remains a compact independent slider with unchanged ID, value, preset, vanilla markers, and original CFG writer. Parameter catalog grouping and explicit Combat sort order must match the rendered layout; no duplicate text or new control is introduced.

### 2026-10-10 — Bleeding Damage Profile vertical Y-axis caption

The **HP / TICK** Y-axis title in BleedingCurveControl is rotated 90 degrees counterclockwise and centered next to the chart vertically, matching other profile graph axis labels. The plot geometry, tick numbers, hit targets and compact overall dimensions remain unchanged; do not display the title horizontally at the upper-left.

### 2026-10-10 — Secondary effects never exceed their drink; exact seconds stepping

The three independently editable secondary Effect Duration controls (Water Regen, Energy −100% Cost, Energy −30% Cost) have a **live maximum equal to their matching main drink duration, in both Override Limits modes**. Override Limits changes only the main source's allowable maximum (native OFF / 270s ON); it never decouples the secondary source from its parent. Lowering the main duration immediately caps any longer secondary duration. Each of the eight duration controls enforces a whole-second source-aligned grid in the ViewModel itself: OFF = 1 second; ON = 5 seconds. All main multiplier-backed durations convert this seconds step to their native units; short effects use native seconds. GUI mouse and keyboard edits share the same normalization. This supersedes earlier documentation permitting 270s independent secondary caps in Override ON or saying 0.5s steps remain.

### 2026-10-10 — Drink duration slider increments (authoritative)

All eight independent drink duration sliders snap in real seconds: **Override Limits OFF = 1-second steps; ON = 5-second steps**. Mouse dragging/clicking and keyboard arrows use the same increment; Page Up/Down use ten increments. Five multiplier-backed main controls convert seconds to the correct source multiplier (30/45/20/20/90 seconds per 1x); three secondary tracks use seconds directly. Existing original and 270s override caps and parent constraints continue to apply. Mode changes alone do not alter the current values, and no new CFG or preset fields, UI text or controls are added. The generated BPatch retains the source duration fields.

### 2026-10-10 — OVERRIDE LIMITS: all eight drink duration editors (current authoritative contract)

**One compact global checkbox labeled `OVERRIDE LIMITS`** appears inside the `EFFECT DURATION / SECONDS` frame's top-right header, using the *same* 20-DIP `BooleanCheckboxChrome` as all other booleans. It is stored as preset metadata `drinkDurationOverride` (default false; absent in older presets means OFF), NOT a fictitious CFG source. A hit target `DrinkDurationOverride` supports mouse click, Space on focus, right-click OFF/reset and R on the Consumable group; hover provides the short explanation. The timeline axis labels are shifted down to leave the checkbox/header row clear; the three source-backed short duration cards also move down by 40 DIP from the previous layout. Renderer and measurement both use `ConsumableTimelineHeight(width) = 200 + 82*rows + 8*(rows-1) + 12` with the existing responsive three/two/one-column behavior.

**OFF = original separate limits, NOT shared values**: WATER main 30×3 = 90s, ENERGY main 45×3 = 135s, VODKA and BEER 20×3 = 60s each, MAGIC VODKA 90×3 = 270s. The three extra Water/Energy source durations remain bounded by their corresponding live main drink duration, with 5/5/15s vanilla minimum. This precisely preserves the previous behavior.

**ON = identical allowable 270-second maximum for *all eight* independent durations**, not one shared multiplier. Existing authored 0–270s ruler is unchanged; the five primary source multipliers gain source-aware dynamic ceilings: Water `270/30=9x`, Energy `270/45=6x`, Vodka and Beer `270/20=13.5x`, Magic Vodka `270/90=3x`. The three true-seconds secondary controls get a dynamic 270s cap, removing the parent-duration dependency *only while ON*. Every effect can be set to 180s simultaneously or to completely different values. Vanilla/ref positions, primary source minima, unchanged steps (0.05x primaries / 0.5s secondaries), source `Duration` writer operations, UI highlight rules and independent hit handles remain intact. The checkbox alone NEVER changes any CFG duration; it changes only the allowed maximum.

**Transitions:** OFF→ON must not edit any source number. ON→OFF must restore all native limits and clamp *only out-of-bounds* parent/child durations to their now-allowed maxima (without synchronizing the valid remaining values); main sources clamp before secondary. Switching ON again does not resurrect clamped values, and users should save a preset before disabling if they want to keep extreme settings. Resetting the Survival group/all returns checkbox to OFF. Saving/loading a preset records/restores `drinkDurationOverride` before applying numeric values so 270-second custom settings round-trip losslessly. Legacy presets default OFF. **NO fake new CFG boolean, NO eight synchronized sliders, NO additional catalog parameter**; the same 239 source-backed catalog dimensions and 1,220 direct edit points remain valid. Static audits and production writer tests verify both modes and source-only BPatch output.

### 2026-10-10 — Independently editable short Water/Energy durations (active UI lock)

**Authoritative supersession of every earlier passive-only Water/Energy tick instruction.** The original five primary drink-duration controls remain in one compact 0–270s real-time ruler. Under this ruler, add **exactly three** small independent source-native duration sliders, inside the SAME measured `ConsumableMixer` board: **WATER +25% STAMINA EFFECT DURATION** (`survival.waterRegenDuration`, source `WaterStamina2.Duration`, vanilla 5s), **ENERGY -100% STAMINA COST DURATION** (`survival.energyFullCostDuration`, source `EnergeticStaminaPerAction2.Duration`, vanilla 5s, shared with Limited Energy), and **ENERGY -30% STAMINA COST DURATION** (`survival.energyPartialCostDuration`, source `EnergeticStaminaPerAction1.Duration`, vanilla 15s, normal Energy + Limited Weird Kettle alternative). Each is a genuine separate mouse/keyboard/right-click/R editable parameter, stored in presets and written to its **own** `GameData/EffectPrototypes.cfg` `Duration` field via `set`, without a second CFG owner.

**Actual-value linked bounds:** every short track starts at its exact authored vanilla minimum (5/5/15 s, never below it), and its live maximum equals its linked main drink's **current authored effect duration**: Water `30 × survival.waterEffectDuration` seconds, Energy `45 × survival.energyDrinkEffectDuration` seconds. The source parameter has a static ceiling of 90/135/135 seconds to cover the parent's native 3× maximum, and the UI reads a dynamically lower maximum from the parent. Shrinking the parent automatically clamps only children above its new duration; expanding never moves them without direct input. To prevent impossible bounds (the main shorter than a mandatory vanilla child), the two parent sliders' lower endpoints are **5/30×** and **15/45×** respectively, on the familiar original 1×-anchored 0.05× step grid. Their other behavior stays unchanged. This slight main-slider restriction is mandatory to preserve both requested child invariants simultaneously.

**Compact layout:** keep the five 23-DIP-separated primary source lanes, small subdued reference ticks and their short-effect duration ticks, now positioned from the **three independent child source values** rather than multiplying the main value. Place the three source-native **82-DIP** slider cards in a responsive 3/2/1 column bank at local Y=160 under the timeline, with a compact header, numeric seconds and native minimum/maximum endpoints. Use exactly the same rendering/handle grammar as Stamina Usage. Main duration rail hit maps begin at the actual new native minimum position, not zero. `ConsumableTimelineHeight(width)` computes the real content size at every column breakpoint and `CompactConsumableHeight(width)` uses the same value. Remove the former four passive explanatory footer lines, which become redundant with the editable labels and on-rail gray marks. At baseline, all new controls retain native 5/5/15s with neutral numeric styling; only changed numeric tokens turn gold and grow +1.2 DIP. Do not highlight Vanilla/Base values, add full-width cards or invent effects/engine SPDrain stacking behavior.

**Compatibility:** previous custom presets missing short-duration keys migrate their earlier scaled short effect times where possible without going under vanilla or above the main; all twelve untouched factory presets are upgraded by content-identical SHA migration and include the three vanilla short values. Total source dimensions become **239** (150 visible anchors, 89 hidden), of which **226** are player-editable (including 76 hidden aggregate backings); Survival is now 57 catalog dimensions / 56 live VM dimensions (one deliberately internal). The physical writer still owns exactly **1,220 direct edit points** overall, **139 Survival points**, because three existing points are *reassigned* rather than duplicated. Full local Windows/Wine acceptance and actual UE mixing remain separate.

### 2026-10-10 — CFG-confirmed Energy Drink variants (current source-exact UI contract)

Decoded `EffectPrototypes.cfg` and `ItemPrototypes.cfg` prove that ordinary Energy has **two SPDrain effects**: -100% for 5 s and -30% for 15 s, both targeting eight named actions. Limited Energy's normal effect list has **only -100% for 5 s**; its Weird Kettle alternative includes -30% for 15 s. Their respective `RegenStamina` effects are +200% and +500% for 45 s. `EnergeticStaminaPerAction2` inherits the SPDrain type/actions from PerAction1. Keep four clear, read-only timeline captions: **WATER** regen/stamina effect and lower cost; **ENERGY** -100%/-30% cost timing; **ENERGY** stamina regeneration; **LIMITED** -100% cost and regeneration. Percentage tokens are fixed effect strengths (neutral even when duration changes); only duration `s` numerals change and get gold/+1.2 when the corresponding time source differs from its selected baseline. No claim that simultaneous SPDrain effects add or override. The renderer and measurement share `ConsumableTimelineHeight = 240.0` DIP, caption Y offsets 161/178/195/212, leaving the five original source lanes and exactly nine Consumable Effects inputs unchanged. See [verified source audit](ENERGY-DRINK-EFFECT-SOURCE-AUDIT-2026-10-10.md).

### 2026-10-10 — Active Radiation System caption and compact header sizing

Radiation System uses **RADIATION BUILD-UP / RADIATION RECOVERY / RADIATION HP DAMAGE**. Recovery is the real `survival.radiationRecovery` / `VitalParams.DegenRadiation` source measured in **PTS/S**; it reduces radiation accumulated on the player and never represents HP regeneration. The `DrawCompactTrack` renderer must measure the fully styled current numeric value before allocating the label's remaining width, leaving at least 10 DIP between the two. This supersedes the arbitrary fixed 155-DIP number lane responsible for the ellipsis. Preserve original compact three-column geometry, Stamina Usage ordering, modifier-number highlighting, base ticks and independent CFG controls.

### 2026-10-10 — Active Mutant Combat contract

The Combat tab retains one **Mutant Hit Damage** scalar (`combat.mutantDamage`) as a compact normal horizontal slider; Mutant Health remains its existing fourteen-species grouped control. No additional mutant attack-pacing controls or species ability editor exist. Use Stamina Usage alignment: label left, current numeric value adjacent and clear, rail directly beneath; no full-width padded dashboard, no redundant instruction or Base/Vanilla emphasis. **Human Attack Frequency** is unaffected. This active specification supersedes all earlier Combat bank/board proposals.


True Custom Difficulty keeps every gameplay setting as its original parameter in the preset and CFG-writer graph, while related parameters may be edited through one aggregate visual surface.

**Mixer and responsive grid implementation must follow [UI-MIXER-GRID-SPEC.md](UI-MIXER-GRID-SPEC.md).** This document continues to describe existing non-mixer visual families and their established interaction contracts.

The visual layer never invents replacement gameplay values. It edits the same live `ParameterViewModel` instances used by the ordinary parameter system.

## Compact readability contract

Semantic controls follow one density/readability baseline:

- The default application window is **1600×900**, minimum **1024×576**, preserving **16:9**. The window fits itself to the available work area. Mixer/grid layout follows the authoritative [Mixer + Responsive Grid UI specification](UI-MIXER-GRID-SPEC.md).
- Large semantic controls are centered and capped at 920 px so maximizing the window does not stretch tracks across the whole screen.
- Custom-rendered text has a 9.0 minimum FontSize. Important values and labels use larger sizes.
- Shared aggregate title/subtitle typography uses 11.5/9.5 px; the shared renderer confines labels to the available horizontal viewport, **trims long labels on one line with an ellipsis**, and shifts centered labels away from clipped panel edges. This does not shrink below the 9 px minimum or change any numeric values.
- Shared Base Preset reference ticks are visually thicker and taller for legibility.
- Paired **72 px** source-value cards (Core Health, Human Combat, Psy Phantom Pressure) have a fixed hierarchy: title, current/Base Preset value, native-range track, and legible min/max. Titles and values occupy separate rows and are clipped **inside their own card**, not to the right edge of the full panel.
- Boolean editors use the single 20-DIP square checkbox with a gold checkmark; a neutral label remains beside it. Earlier toggle ON/OFF lanes are historical and no longer rendered.
- Equipment Wear and Human Combat crosshair panels show both independent axis captions and the current/Base Preset multipliers on separate, half-width rows above the plot. No crosshair drag semantics, sliders, or CFG values change.
- Detailed implementation caveats belong in the rationale/help panel; the control surface itself should show only the value, Base Preset reference and immediate gameplay meaning.
- Large entity families use multiple columns when that improves scanability instead of growing into very tall single-column dashboards.
- The Fatigue, Consumables and Hunger aggregate panels use a shared 82 px source-value card, with native-range sliders, 9.2+ px axis labels, 10+ px headings and a grey Base Preset reference tick. The heading and current/base values have separate lines and are clipped to their own card, not across neighboring columns.
- These panels dynamically reflow: ordinary editing cards use two columns at **700 px** aggregate width; Hunger and fatigue stage-threshold cards use up to three columns at **850 px** aggregate width. Narrower containers use fewer columns while retaining the original font sizes and hit targets.
- Their measured heights are calculated from the same wrapped row counts used by the renderer; no fixed 975/1080/748 px boards or bottom clipping at breakpoint changes.
- Grey ticks/markers carry Base Preset reference information so repeated micro-labels such as `VANILLA`, `0%` and `200%` do not need to be printed on every row.
- Compactness must never change backing parameter values, constraints, preset serialization or CFG-writer behavior.

### 2026-10-09 — Anomalies actual grouped rendering / CS8510 follow-up

`TabViewModel.SliderGuide` must contain **only one** `"environment"` arm (the four-panel-specific guide). The previous duplicate caused CS8510 and prevented publishing. `environment` must also appear in the explicit `ParametersView.GroupDescriptions` tab whitelist; without it the named families would not render as four independent top-level group cards, contrary to the Anomalies UI contract. Source sort order 0/100/200/300 for the four family names is unchanged. Compile and Wine smoke test remain pending on the user's local setup.

## Master tab — five compact toggle-gated panels (2026-10-09, latest)

The final tab-by-tab UI pass replaces the five previously oversized Master renderers' inconsistent full-width rails, tiny captions and repeating status footers with one dense **toggle + native compact card bank** grammar. Five independent Master families preserve **five boolean AdditionalMechanicsEffects toggles + fifteen numerical source values** and their fifteen `requiresToggle` edges; no effective gameplay outcomes are fabricated. Each parent remains a universal 20-DIP checkbox in the centered toggle pill immediately under one 12.5-DIP centered heading.

**Shared `DrawMasterNativeCard` contract**: source label left, native current number right, 80-DIP card / 94-DIP pitch, native min/max and selected difficulty reference tick, 0.01/0.5/1.0 step as specified by catalog rather than a fabricated common slider step. At editor width >=672 DIP, max 370-DIP cards arranged in two centered columns; below 672 use max 440-DIP single column. Gold and +1.2 DIP only for modified current numeric token and suffix `%/x/s/HP` when enabled; disabled children retain values in muted text and cannot be edited until the parent's toggle is enabled. The genuine saved custom child value remains intact across toggle changes. Handle-only common `DrawHoveredHandle` glow, native mouse/keyboard/right-click/R scope and parameter-specific rationale selection are mandatory. Original range, difficulty reference and writer mapping are authoritative.

- **StarvationTimeline**, 496/684 DIP: centered toggle, two editable timing cards, native read-only start-delay + three HP damage-tick timeline, followed by three effect cards. No damage-pressure HP/s simulation, no claim the time axis changes the authored severe-hunger activation threshold.
- **SevereFatiguePenaltyBoard**, 401/589 DIP: toggle and five independent positive player-facing magnitude sliders (max stamina loss, carry loss, recoil increase, native aim-sway scalar, native dispersion scalar); 2-column rows with final 5th card centered.
- **MasterRadiationPenalty**, 204 DIP: toggle and one bounded +0–100% additional stamina-action cost source. Does not change radiation buildup or injury.
- **MasterLowHealth**, 204 DIP: toggle and one bounded −0–100% HP recovery-loss source. Authored 30 HP low-health state threshold remains fixed.
- **MasterMedicalHealing**, **296 DIP fixed**: original universal bundle toggle plus three directly editable **aligned lanes in one compact panel**, using native 0–100% Bandage/Medkit/Army Medkit `ValueMultiplier` sources. Each retains its independent muted 25%/71%/82% difficulty reference and 100% original-heal guide; one shared 0/100/200% axis replaces repeated per-card bounds. Additional nonmedical Master consumable modifiers remain governed by the same parent toggle. The older 307/401-DIP staggered cards are superseded.

Earlier Master UI sections describing separate full-width effect rows, oversized fixed 390/532-DIP canvases, bright ACTIVE status badges or a 3-fader Starvation lower lane are superseded. Do not change their field semantics, source-specific reference, dependency behavior or preset/writer scope. This completes the UI redesign pass before deep CFG audit; local WPF/Wine visual QA is pending.

## A-Life — current Human and Mutant group-cap editors (2026-10-09)

**Active, approved design.** Two full-width A-Life sections expose **18** native Director `MaxCount` scalers: four human player-rank settings and fourteen mutant-species settings. The screen edits **group-size caps**, not A-Life encounter frequency, lair population, lair respawn or scenario weighting. Current source `x` values and derived integer caps obey the source's existing rank-specific authored cap and half-up integer rounding.

**HUMAN SQUAD SIZE / HumanGroupSizeRadar** is a 350-DIP section comprising four compact full-bank cards (max 760 DIP wide, 66 DIP high, 72 DIP pitch, start Y=50). Each shows its actual rank name left, neutral MAX SQUAD, a **large actual integer cap** and a native multiplier `x` on the same header. Compact horizontal rail with native 0.25–3x source / 0.05x increment, one grey reference tick and quiet bounds 0.25x/3x below. Only cap changes relative to the reference resulting cap and multiplier changes relative to reference source appear yellow, each with +1.2-DIP growth. User may drag/click one rank track, keyboard-adjust the source, right-click one to reset or press `R` to reset all four.

**MUTANT GROUP SIZE / MutantGroupSizeRadar** is a 546-DIP section. All fourteen concrete species appear in **alphabetical order**, in two equal columns by seven rows, with a joint content width cap 784 DIP and 12-DIP gap. Each card height 61 DIP, row pitch 68 DIP, start Y=64. Line 1 = species name left + actual multiplier right. Line 2 = muted `N / E / V / M` (player rank) label + the four **resulting integer max caps**, formatted one token at a time; each numeric token becomes accent-colored and +1.2 DIP only if THAT rank's result differs from reference. Authored zeroes remain zero and neutral. A compact horizontal actual 0.25–3x, 0.05x-step source track (gold fill, muted selected-reference tick and handle-only common `ControlHoverGlow`) occupies the bottom. Each row selects its source rationale and supports native drag/click, right-click-one and `R` reset-all-species. The formerly broad per-card captions and under-9-DIP result labels are not current UI.

Both custom controls raise the existing `AggregateParameterSelectedEventArgs` via their new `ParameterSelected` event to the same `MainWindow` handler already used for aggregate editors; selecting a source no longer strands the rationale at the group anchor. The H/M control's WPF `MinHeight` agrees with its renderer's actual measured height, preventing clipped bottom rows. `alife.mutantSpawn.generic` stays hidden. Lair/World Population audit-only proposals are not implemented. Reference, native tick, CFG writer and preset contracts unchanged.

## Anomalies — four distinct source-bound boards (2026-10-09, latest)

**This explicitly supersedes the earlier six-column `AnomalyEffectsBoard` mixer and older one-section Anomalies presentation.** The `environment` tab's four top-level sections contain 1+11+2+3 = **17** existing gameplay settings. Group names are exact: `Global Anomaly Damage`, `Individual Anomaly Damage`, `Flycatcher Slowdown`, `Special Anomaly Effects`, in that order; each occupies a full-width section.

- **Global**: `AnomalyGlobalDamage` renders one centered **OVERALL DAMAGE MULTIPLIER** 270° knob (194×181 DIP inner card, **242-DIP board**), retaining its native 0–2.5x, 0.01x step and selected-difficulty grey reference tick. The central current number and `x` suffix turn gold only when modified. Interaction is the same WPF dial grammar as Your Weapons, not a separate horizontal slider.
- **Individual damage**: `AnomalyDamageRadar` retains all eleven independent 0–200%-of-own-vanilla source rows in 2×6 grid (756-DIP content cap, 52-DIP row pitch, 420-DIP board), enlarged readable labels, native raw source values and steps. The edited row now raises `ParameterSelected` for exact right rationale selection; its track position is a *relative editing aid*, NOT effective post-protection damage. There is no synthetic merged health-damage control. Razor Health Damage is independently backed by its real 0–2x multiplier.
- **Flycatcher**: `FlycatcherSlowdown` reuses Combat/Equipment three matching circular rings and `HitKind.HumanJoint`. Bottom horizontal ring edits only `flycatcherMovementSpeed` retained speed; left vertical ring only `flycatcherTurnSpeed`; center edits **both** from X/Y position. Source range 0–1, tick 0.01; UI axis/live unit percent 0–100%. Higher means less slowdown. Current 50%/30% vanilla ghost, neutral grid/ticks and gold guides. Above-X and rotated-Y labels carry only modified-current gold numerics. Hover-only circle glow, right-click single vs dual reset, keyboard step and R group reset precisely follow Combat.
- **Special effects**: `AnomalySpecialEffects` is three `DrawEconomyCard` rails (Razor Bleeding 0–2x/0.01; Diamond Bleeding 0–20 points/0.5; Psy Drain Intensity 0–2x/0.01), native suffixes, no unrelated damage or duration simulation. 2-column cap 370 DIP and centered final card (248-DIP board) or 1-column 440 DIP (342-DIP board).
- No changes to authored CFG transforms (Flycatcher retained speed converts via UI−1, yaw and pitch together; Razor two bleeding tiers; Psy native negative drain) or preset/writer routes. Bonus cap work in Equipment and finished Loot layout are unaffected.

## Equipment UI — authoritative compact two-panel contract (2026-10-09)

This latest approved Equipment contract **supersedes the historical Equipment Wear Balance graph layout and Item Weight vertical-fader descriptions below**. Equipment currently has *four* player-facing sources and two full-width section rows, not the eight controls counted in the older v0.2.49 audit.

**Equipment Wear** (`EquipmentWearBalance`): now draws and behaves like the real **Human Combat Profile** 2D editor. A centrally placed square native CFG plot has side `min(240, max(200, ActualWidth − 360))` DIP, top 86, and board height `147 + side`. The graph uses Combat's upper X-axis title **ARMOR TOUGHNESS** and live `x` value, rotated Y-axis title **WEAPON WEAR / SHOT** with its live `x` value, five neutral grid lines per axis with min/middle/max captions, grey dashed selected-difficulty ghosts and gold dotted current guides. Titles and source values are attached directly to the axes; former detached readout cards are removed. Three matching circles use `DrawHumanAxisHandle`, with universal halo only on hover: **bottom ring** = `equipment.armorDurability` X (0.10–2x, 0.01 step), **left ring** = `equipment.weaponWearPerShot` Y (0–2x, 0.01 step), **center ring** = **both sources**, each independently mapped to its native axis. Unlike the previous read-only intersection, center has the same 36×36 interactive joint target and drag routing as Combat; outside X/Y targets are 34×22/27×28 DIP. The inactive plot background is not a target. Right-click either outer handle resets its own source; right-click the center resets both; `R` resets both. Current values are accent +1.2 DIP only when source-modified. Hover-only glow, native source snapping/keyboard steps, selected-difficulty reference and right rationale follow the shared Combat controls. **Do not infer armor condition-loss percentages** from `Armor_Durability`: its exact engine conversion remains runtime-test-required. Weapon wear continues to scale 41 base + 11 DLC1 per-shot records, preserving authored differences and jamming separation.

**Item Weight** (`ItemWeightBoard`): exactly two independent source-bound horizontal `DrawEconomyCard` controls, AMMO WEIGHT and FOOD & MEDICINE, both in 0–2x with 0.01x catalog steps, 1x fixed reference, neutral endpoints, centered bank and bounded text. Cards: 80 DIP each, gap 12 DIP, native slider hit rail; >=672 DIP gives two columns with each card capped to 370 DIP (154-DIP board height), below 672 gives one column with 440-DIP cap (248-DIP height). The source reference tick stays muted. Handle-only glow, one-line value alignment, right-click-one and R reset-both match Stamina Usage. These are item-mass scalers, not carry-capacity controls.

**Bonus caps excluded:** historical `RegenStamina.MaxValue`, `DegenBleeding.MaxValue`, `AdditionalInventoryWeight.MaxValue`, `PenaltyLessWeight.MaxValue` represent upper limits only; the actual gameplay composition is not yet source/runtime-verified. Do not render them. In the **current** live parameter catalog only the above four Equipment sources exist. Do not infer that the older eight-control audit describes eight still-visible editors. Preserve all existing current writer/preset semantics; do not fabricate cap parameters.

## Shared interaction contract

- Left-click or drag a visible handle, point, meter or track to edit its backing value.
- Mouse wheel is not consumed by aggregate visual controls; the surrounding page continues to scroll.
- Hovered slider tracks show a subtle gold outline and a short source-parameter tooltip; draggable controls use horizontal/vertical resize cursors, while toggles use a hand cursor. Read-only graphs have no clickable hit target.
- A keyboard-selected slider retains its outline while the aggregate control has focus, even after the pointer leaves its track.
- Left/Right and Up/Down adjust the selected slider by its **catalog tick**. PageUp/PageDown move 10 ticks; Home/End select the source minimum/maximum. All keyboard edits use the same source-value snapping as dragging.
- Right-click an individual interactive element to restore only that backing parameter to the current Base Preset.
- Press `R` while a visual control has focus to restore the whole visual family to the current Base Preset.
- Vanilla/Base Preset values are shown with grey ticks, dashed curves, ghost envelopes or labelled reference markers.
- Preset serialization and CFG writer routes remain unchanged.

### WPF template visibility guard

When an aggregate family is anchored on a toggle (currently `advanced.fatigueMechanics`), the template must keep the `ControlRow` visible for its `AggregateVisualControl`. Ordinary toggle styling is therefore conditioned on **both** `IsToggle=True` and `IsVisualAggregateAnchor=False`. This prevents the later toggle trigger from hiding the entire visual board. The board itself contains the bundle toggle; no second ordinary checkbox should appear.

The WPF visual-anchor contract is maintained in the source and the UI design documentation.

### Constraint authority

Ordered gameplay relationships are owned by the central `SliderConstraintCoordinator`, not by individual visual controls.

The coordinator receives every `CurrentNumber` change, including changes made through aggregate visuals, and applies constraints using actual parameter/CFG values. The actively edited value has priority; neighbouring values move only as far as required.

Current ordered families include:

- Bleeding damage: `LOW <= MEDIUM <= SEVERE`.
- Bleeding stage thresholds: `MEDIUM <= SEVERE`; LOW stays fixed at the authored 0.1 boundary.
- Fatigue stage thresholds: `LOW <= MEDIUM <= SEVERE`.
- Fatigue aim penalty: `LOW <= MEDIUM <= SEVERE`.
- Fatigue reload penalty: `MEDIUM <= SEVERE`.
- Hunger stage thresholds: `LOW <= MEDIUM <= SEVERE`.
- Hunger stamina-recovery penalty: `HUNGRY <= SEVERE` by penalty magnitude.
- Repeated-hit protection: `MIN <= MAX`.
- Repair pricing: `FRIENDLY <= NEUTRAL <= DISLIKED <= HOSTILE`.
- Water stamina drain and melee stamina cost relationships.

Ammo-box pool validity is a separate family invariant rather than an ordering constraint. The UI prevents the SNG pool from reaching all-zero weights, and the CFG writer independently rejects any destructible ammo pool whose effective weights are all zero.

## Aggregate-family audit

| Family | Semantic visualization | Status |
| --- | --- | --- |
| Fatigue | Read-only LOW / MEDIUM / SEVERE stage preview and compact native-range combat-penalty/source tracks | Semantic |
| Equipment Wear | Two independent native CFG axes: armor toughness and player-weapon wear per shot, with current/base comparison | Semantic |
| Psy Phantom Pressure | Two independent phantom-cycle timing/count axes, plus gear damage and bleeding toggle | Semantic |
| Human Combat Profile | Native human health and gun-damage axes, plus independent attack-frequency and accuracy tracks | Semantic |
| Your Weapons | Three native 270° rotary knobs for weapon damage, headshot multiplier and weapon jamming | Semantic |
| Core Health | Max-HP rail, recovery-delay ruler, passive regen, difficulty effect scaling and a separate low-health recovery track | Semantic |
| Master Severe Fatigue | On/off bundle plus five independently editable severe-fatigue penalties; inactive tracks preserve stored values | Semantic |
| Master Medical Healing | Master consumable effect bundle toggle plus three source-exact healing-retention multipliers, on a common 0–100% axis | Semantic |
| Master Low Health | Compact bundle toggle and linked conditional health recovery loss, on a 0–100% native scale | Semantic |
| Master Radiation | Compact bundle toggle and linked additional action stamina cost, on a 0–100% native scale | Semantic |
| Bleeding Treatment | Shared normalized treatment-strength mixer against each item's own vanilla value | Semantic |
| Consumables | Authored instant-effect previews plus one real-seconds duration timeline | Semantic |
| Sleeping | Sleep gate, minimum sleep window and wake-up recovery | Semantic |
| Hunger | Shared stamina-recovery axis from penalty through neutral to bonus | Semantic |
| Starvation | Real-time grace period, repeating damage cadence and active penalty meters | Semantic |
| Repeated Hits | Current and vanilla protection envelopes on one curve-weight scale | Semantic |
| Radiation | Separate exposure/clearance controls, normalized tuning bias and downstream damage | Semantic |
| Coupons & Rewards | Three independent native horizontal source cards: starting coupons, main and side quest reward multipliers | Semantic |
| Trading | Four independent compact horizontal cards for buy/sell scalers, acceptance condition and value floor | Semantic |
| Repair | Four independent compact native horizontal reputation modifiers, actual-value-linked ordering | Semantic |
| Ammo Distribution | Separate SNG/NATO pool composition previews plus family-weight editors | Semantic |
| Stash Reward Rolls | Three source-native vertical faders: Basic grenade chance, Basic grenade count, Rare coupon chance; Wine QA pending | Mixer pilot |
| Breakable Box Yields | Two vertical mixer faders for ammo and grenade counts; original 0.25x / 0.5x steps retained; Wine QA pending | Mixer pilot |
| World Loot Layout | Four independent reshuffle/removal toggles and a weapon-shuffle-dependent density track | Semantic |
| NPC Loot & Equipment | Discrete corpse-loot selector, independent medical/ammo tracks and MIN/MAX dropped-weapon condition | Semantic |
| Explosion Damage | Direct blast-damage multiplier and read-only Base Preset comparison band | Semantic |
| Physical Limits | Independent vault height (uu) / carry mass (kg) source tracks with original vault landmarks | Semantic |
| Trader Stock | Two compact native horizontal source cards for ammo and medic supply (0.25x steps), 2-column/single-column responsive | Semantic |
| Service Prices | Three compact horizontal source cards for fast travel, upgrade cost and base repair %; 2-column/single-column responsive | Semantic |
| Item Weight | Two independent native-value vertical weight faders; Wine QA pending | Mixer pilot |
| Anomaly Effects | Six native-value vertical mixer faders with responsive rows, clickable Base marks and per-channel rationale selection; Wine QA pending | Pilot |

The old generic duration fader-bank helper is no longer used.

## Family mapping

### Fatigue Response

`AggregateVisualControl / FatigueCurve`

The redesigned **Fatigue Penalties** panel separates actual SleepinessPoints progression, the three authored stage thresholds and the five combat penalties. The previous combined X/Y graph with overlapping drag targets is replaced by a **read-only stage preview** and ten native-range, independently editable sliders. The compact panel uses **two columns for build-up and other ordinary controls** (at least 700 px wide), with **up to three threshold and combat-penalty cards per row** at 850 px. On narrower screens, all controls wrap without shrinking text or editing targets.

- **Fatigue Build-up Rate**: `survival.sleepinessRate`, raw `VitalParams.RegenSleepinessPoints` (0–0.020 points/s, 0.001 step; vanilla 0.010).
- **Energy Drink Fatigue Relief**: `survival.energyDrinkFatigueRelief`, a 0–2x scaler (0.01 step, vanilla 1x) on the four already-authored energy-drink fatigue-removal effects. This changes their effect strength, not the effect duration.
- **Low / Medium / Severe Fatigue Thresholds**: `survival.sleepLowThreshold`, `survival.sleepMediumThreshold`, `survival.sleepStrongThreshold`. Each uses the real 0–100 SleepinessPoints scale in whole points; vanilla 50 / 60 / 80. The noninteractive stage preview shows colored progression, gold current threshold marks, grey Base Preset marks and three fixed-width live/base labels to avoid collisions.
- **Aim-Time Penalties**: Low `survival.fatigueLowAimPenalty` (0–30%, vanilla +15%); Medium `survival.fatigueMediumAimPenalty` (0–50%, vanilla +25%); Severe `survival.fatigueStrongAimPenalty` (0–80%, vanilla +40%). All three are independent 0.01-raw-step editors with their own CFG effect prototypes.
- **Reload-Time Penalties**: Medium `survival.fatigueMediumReloadPenalty` (0–30%, vanilla +15%, 0.01 step); Severe `survival.fatigueStrongReloadPenalty` (0–37.5%, vanilla +18.75%, 0.0025 raw step). The fractional vanilla value remains fully visible; it is not rounded to 19%.
  
There is **no Low-stage reload effect** in the authored CFG, so no fabricated sixth combat slider is exposed. The stage thresholds and combat penalty intensities remain separate independent controls. Base Preset reference values appear in grey behind gold current handles, with original source bounds at track endpoints.

The centralized value-based `LOW <= MEDIUM <= SEVERE` threshold constraint remains active, prioritizing the currently moved slider and adjusting neighbors minimally. Right-click resets one source setting, while `R` resets all ten family parameters. No new CFG writer mappings, preset fields, inferred formulas or gameplay semantics were introduced.

> **Historical renderer description only:** The 2026-10-09 Combat-parity override above supersedes the old square Y-handle / read-only center / detached text layout for Equipment Wear. The current center is a genuine two-source draggable Combat-style circle.

### Equipment Wear Balance

`AggregateVisualControl / EquipmentWearBalance`

- Horizontal axis = `equipment.armorDurability` (`EnvironmentDifficulty.Armor_Durability`); higher means tougher armor, but is **not** a proven inverse wear percentage.
- Vertical axis = `equipment.weaponWearPerShot`, scaling each nonzero `DurabilityDamagePerShot` in the existing 41 base + 11 DLC player-weapon routes; higher means faster weapon condition loss.
- Grey dashed lines/ghost point = the selected Base Preset; yellow lines/point = the current values.
- Drag the **bottom gold circle** to edit armor toughness or the **left square** to edit weapon wear. The gold crosshair intersection is a read-only summary; clicking it does not modify either CFG value. The on-panel legend now identifies these two separate handles.
- Right-click either handle to reset just that parameter; R resets the pair.
- Both axis headings and live/Base Preset values now occupy separate, width-bounded text lines, eliminating the left/right label collision at the minimum window width.
- Both parameters retain their distinct native ranges/steps, per-difficulty baselines, preset serialization and writer routes. The two item-weight sliders remain separate and unchanged.
- The visual does **not** claim a specific armor durability-to-wear formula and does **not** alter weapon jamming.

### Human Combat Profile

`AggregateVisualControl / HumanCombatProfile`

- X axis: `combat.npcHealth` (the selected difficulty's `NPC_HP` multiplier); farther right = tougher human enemies.
- Y axis: `combat.npcWeaponDamage` (the selected difficulty's `NPC_Weapon_BaseDamage` multiplier); higher = stronger firearm hits from human enemies.
- A grey ghost marker is the selected Base Preset; the yellow crosshair is the current pair. The crosshair is display-only; the **bottom circle** adjusts enemy health and the **left square** adjusts gun damage. The on-panel legend now names both handles explicitly.
- Below the plot, `combat.npcAttackCooldown` edits player-facing attack **frequency**, preserving the existing writer's reciprocal `NPC_AttackCooldown` conversion. `combat.npcHipAccuracy` edits the native accuracy multiplier.
- Each axis has its own two-line title and exact current/Base Preset value, with a strict left/right half-width text boundary so the two headings do not overlap.
- Both lower tracks use separate title/value lines, a gold editable handle, grey Base Preset marker, native range labels and the original step.
- These four independent controls do **not** produce a computed hit chance, attack DPS, or time-to-kill; the engine's complete combat model is not claimed.

### Psy Phantom Pressure

`AggregateVisualControl / PsyPhantomPressure`

- **Phantom Cycle Wait** (`combat.psySpawnCycleDelay`) is the horizontal source multiplier, edited only with the **bottom circular handle**.
- **Phantom Count** (`combat.psyPhantomCount`) is the vertical source multiplier, edited only with the **left square handle**.
- Both headings and current/Base Preset numbers occupy independent, width-bounded rows, matching the Human Combat and Equipment Wear graph style. The interior crosshair point and its guideline intersections are **read-only**, even when the current and base points overlap.
- **Psy Gear Damage** (`combat.psyDurabilityDamage`) remains its own native-range slider and **Psy Bleeding** (`combat.psyBleeding`) remains a separate ON/OFF bundle control. No artificial phantoms-per-minute estimate or joint-axis editing has been introduced.

### Your Weapons

`AggregateVisualControl / PlayerWeaponProfile`

Three directly adjustable and independent rotary knobs in one compact row:

- `combat.playerWeaponDamage` tunes the selected difficulty's `EnvironmentDifficulty.Weapon_BaseDamage` (0.25x–2x). Its Base Preset reference can be 1.30x, 1x or 0.75x depending on the selected difficulty.
- `combat.playerHeadshotMultiplier` tunes `NPCCombatDifficulty.PlayerWeapon_HeadshotMultiplier` (0.5x–4x). The selected baseline is 1x for Novice/Stalker/Veteran and 2x for Master.
- `combat.weaponJamming` tunes `NPCCombatDifficulty.Weapon_JammingMultiplier` (0x–2x). The selected baseline is 1x for Novice/Stalker/Veteran and 1.5x for Master.

Each knob uses its own native absolute multiplier range and **0.25x step**. A grey arc tick denotes the selected Base Preset, not a universal 1x. Gold arc and notch adjust only that CFG setting. Mouse angular drag, wheel, keyboard, right-click and group R reset remain source-specific. No damage-per-second, hit probability or headshot final-damage calculation is invented. The older horizontal-lane section is historical and superseded by the 2026-10-11 contract.

### Core Health

`AggregateVisualControl / CoreHealthDashboard`

- MAX HEALTH edits `health.maxHP` on its real 25–200 HP range. This updates both the player `VitalParams.MaxHP` and the `HealthMechanics.FullHP.ConditionValue` value, but other 100-HP gameplay assumptions remain runtime-test required.
- CONFIGURED RECOVERY DELAY edits `health.regenDelay` in the raw 0–10 second range. The shaded section represents the *configured delay*, not a proven HP recovery timeline: not every recovery source is confirmed to honor it.
- PASSIVE REGEN edits `health.baseRegen` (0–5 native `VitalParams.RegenHP`, 0.5 step). The source field's actual tick cadence and effect layering still need a runtime test, so it is not labeled as HP/s.
- RECOVERY EFFECT SCALE edits `health.regenerationScalar` (0x–2x, 0.01 step), the selected difficulty's `EnvironmentDifficulty.Regen_HP` multiplier. This changes compatible regeneration effects but does not create passive healing by itself.
- The paired PASSIVE REGEN and RECOVERY EFFECT SCALE cards now put the heading above the exact current/Base Preset value instead of trying to fit both on a single line. Both keep native ranges, grey reference markers, and independent draggable hit targets.
- Four independent controls preserve their own ranges, steps, presets, and CFG routes. Gold handles are editable, grey ticks are Base Preset references. Right-click restores a single setting; R restores all four. No fabricated healing-rate curve or effective HP-per-second arithmetic is shown.

### Master Severe Fatigue

`AggregateVisualControl / SevereFatiguePenaltyBoard`

- Toggle: `advanced.fatigueMechanics`, the `SleepinessNegativeMechanics` membership of the selected difficulty's `EnvironmentDifficulty.AdditionalMechanicsEffects`. Master defaults ON; the other vanilla difficulties default OFF.
- MAX STAMINA LOSS: `survival.severeFatigueMaxStamina`, a 0–40% loss (vanilla 20%).
- CARRY CAPACITY LOSS: `survival.severeFatigueCarryWeight`, a 0–40% penalty applied to both existing carry-related effects (vanilla 20%).
- RECOIL INCREASE: `survival.severeFatigueRecoil`, a 0–110% increase (vanilla 55%).
- AIM SWAY: `survival.severeFatigueAimSway`, a 0x–0.8x source multiplier (vanilla 0.4x) mapped to both X and Y sway effects.
- SHOT SPREAD: `survival.severeFatigueDispersion`, a 0x–1x source multiplier (vanilla 0.5x).
- The compact panel uses two capacity tracks, two handling tracks, and a centered final Shot Spread track. Each active track displays a gold fill from its actual minimum to the current value; the grey Base Preset tick remains visible even when current and reference values coincide. The five numeric values and axis endpoints use larger text to remain legible.
- When OFF, the five penalty sliders retain their stored values but cannot be edited until the bundle is switched ON. Base Preset references remain visible in grey. The activation point is unchanged and ordinary Low/Medium fatigue mechanics are separate. Right-click restores a single enabled setting; R restores all six source values and the toggle.
- The panel edits these six existing CFG paths exclusively. It does not infer compounded spread/recoil formulas or introduce a new in-game difficulty.

### Master Medical Healing

`AggregateVisualControl / MasterMedicalHealing`

- `advanced.masterEffectModifierMechanics` controls membership of `MasterEffectModifierNegativeMechanics` in the selected vanilla difficulty's `AdditionalMechanicsEffects`. It activates **more than just medical effects**, including bundled food, energy-drink and artifact behavior. The panel must never imply the toggle affects medkits alone.
- Bandage, Medkit and Army Medkit are direct `MasterEffectModifier.EffectModifiers[*].ValueMultiplier` scalars with distinct fixed vanilla references: 25%, 71% and 82%, respectively. They share a real 0–100% of **each item's normal healing** axis; 100% means the unmodified item healing strength, not the vanilla Master value.
- Golden fills show each currently configured healing-retention multiplier. The grey tick shows the item's vanilla source multiplier. The subtle dashed center marker shows 100% original healing for reference; it is not a separate parameter.
- Child tracks are disabled while the bundle toggle is off without discarding preset values. There is no invented final HP-restored calculation since base healing can be changed independently on the Health tab.
- Right-click an individual slider or switch resets that backing parameter; R resets the entire four-parameter family. No CFG writer or preset schema changes.

### Master Low Health and Radiation

`AggregateVisualControl / MasterLowHealth`

- Toggle `advanced.lowHealthMechanics` adds/removes `RegenHealthNegativeMechanics` on the selected Base Preset.
- Child slider `health.masterLowHealthPenalty` edits the source `RegenHealthNegativeHealthRegeneration.ValueMin/ValueMax` as a 0–100% recovery loss, with the vanilla negative 70% effect encoded by the writer.
- The authored Master activation threshold remains 30 HP. This control never changes ordinary low-health behavior or the selected Health-tab regeneration multiplier.
- OFF locks the slider without discarding its setting. Master defaults ON; lower vanilla difficulties default OFF.

`AggregateVisualControl / MasterRadiationPenalty`

- Toggle `advanced.radiationMechanics` adds/removes `RadiationNegativeMechanics` on the selected Base Preset.
- Child slider `survival.radiationStaminaDrainPenalty` edits `RadiationNegativeStaminaPenalty.ValueMin/ValueMax`, adding 0–100% to action stamina costs when the existing heavy-radiation condition applies. Vanilla is +50%.
- The radiation accumulation, passive removal, health damage and authored state thresholds do not change.
- OFF locks the slider without discarding its setting. Master defaults ON; lower vanilla difficulties default OFF.

Both panels use 235px height rather than the global 320px minimum: this is possible because the common WPF control and its XAML declaration no longer impose the old minimum. The other existing aggregate families retain their explicit measured heights (320px and above). Each toggle and its source-true child share one visual card; grey ticks show Base Preset reference values. Right-click one handle to reset it, and R resets its two-member family.

### Bleeding Treatment

`AggregateVisualControl / BleedingTreatmentMixer`

The redesigned board separates **read-only relative strength comparison** from the four **independent, full-width, raw bleeding-removal controls**. The previous narrow vertical faders are removed.

The upper comparison has a small, fixed-width column for **Bandage / Medkit / Army Medkit / Scientific Medkit**. Each column normalizes its current authored removal to that **specific item's own Base Preset value**, on a shared 0–200% relative scale. The grey midpoint tick marks 100% (the item's original strength). Current percentage and raw bleeding-removal points appear below each mini-bar without floating labels or draggable hit targets. **100% does not mean 100 bleeding points for every item.**

The four independently editable source values are:

- **Bandage**: `health.bandageBleeding`, 0–200 bleeding points in 5-point steps; vanilla 100. Writes `BandageBleeding4.ValueMin|ValueMax` with the original `negateSet` operation.
- **Medkit**: `health.medkitBleeding`, 0–30 points in 5-point steps; vanilla 15, `MedkitBleeding2`.
- **Army Medkit**: `health.armyMedkitBleeding`, 0–70 points in 5-point steps; vanilla 35, `ArmyMedkitBleeding3`.
- **Scientific Medkit**: `health.ecoMedkitBleeding`, 0–50 points in 5-point steps; vanilla 25, `EcoMedkitBleeding2`.

Each horizontal row uses the real raw slider min/max, current bleeding points, Base Preset bleeding points, and a percentage of that item's own vanilla reference. Gold handles and grey baseline ticks can be read independently. The stored numeric values remain **positive bleeding-removal magnitudes**; the existing CFG writer continues applying `negateSet`. This panel does **not** control HP healing or overwrite any medical-health-restore effect.

Right-click resets an individual slider; `R` resets the family of four. No changes to CFG bindings, preset schemas, original step frequency or healing/gameplay semantics.

### Consumable Effect Board

`AggregateVisualControl / ConsumableMixer`

The compact panel retains **nine independent native-range horizontal sliders**, reflowed into two source-value columns when at least 700 px wide (one column otherwise), while the five timed-effect editors use up to three columns at 850 px. It retains the **read-only instant-stamina/radiation previews** and the **real-seconds duration preview**. Every value remains selectable independently; the two-line compact cards prevent label/value collisions and do not shrink text or hit areas. Actual CFG targets and original slider steps remain unchanged.

**Immediate-effect preview:** current authored stamina refill shown separately for Water (vanilla 38%), Energy Drink (50%) and Limited Energy Drink (100%). The `survival.instantStaminaRestore` multiplier scales all three existing effects together (0–2x, step 0.05) without changing their proportions or effect durations. The adjacent alcohol preview displays Beer (10 radiation points removed) and ordinary Vodka (50 radiation points removed), controlled together by `survival.alcoholRadiationRemoval` (0–2x, step 0.05). Magic Vodka remains separate.

**Sustained stamina strength:** `survival.waterStaminaEffectStrength` scales Water's existing +25% stamina regeneration and −10% action-stamina cost effects together; `survival.energyDrinkStaminaRecoveryStrength` independently scales the ordinary Energy Drink's +200% sustained stamina regeneration. Both range from 0–2x in 0.05x steps. Neither strength control changes a timed effect's duration.

**Duration preview:** a five-row **read-only real-seconds overview (0–270 seconds)** shows the longest current effect for each drink as a gold line and its Base Preset reference as a grey tick. Its endpoints cannot be dragged; each actual duration is edited using a separate source-range slider in the responsive card grid below. Five authored duration families (0–3x, 0.05x step) are:

- **Water** `survival.waterEffectDuration`: 5-second stamina regeneration + 30-second stamina-cost effect.
- **Energy Drink** `survival.energyDrinkEffectDuration`: the original 45 / 15 / 5-second timed stamina-effect set, including the normal/Limited and per-action effects.
- **Vodka** `survival.vodkaEffectDuration`: original 20-second stamina-drain penalty.
- **Beer** `survival.beerEffectDuration`: original 20-second stamina-drain penalty.
- **Magic Vodka** `survival.magicVodkaEffectDuration`: original 90-second psi protection.

Each duration slider keeps the original relative durations **inside its own source family**, with the live scaled seconds visible in the summary below the grid (all five families) and in the preview for the longest effect. The control never invents new effect prototypes or silently combines unrelated modifiers. Gold handles show current multipliers; grey ticks and explicit text display the Base Preset reference, and the slider endpoints use the original catalog limits. Right-click resets the one selected slider; `R` resets all nine source settings.

**Drunkenness and OverDrunkenness are separate parameters and stay outside this board.** Neither alcoholic duration control changes how quickly the player becomes drunk; duration in this panel refers to its specifically authored stamina or psi effect.

### Sleeping System

`AggregateVisualControl / SleepingDashboard`

The redesigned panel separates **sleep access** from **post-sleep recovery** with four full-width horizontal tracks. All settings retain their existing catalog ranges, steps, Base Preset references and CFG target routes:

- **Sleep Becomes Available At** edits `survival.sleepEligibilityThreshold`, the actual `DefaultSleepParams.AllowSleepThreshold` in **sleepiness points** (0–100, 5-point steps, vanilla 50). This is a rule for when the player *may sleep*, not a live meter of the player's current sleepiness.
- **Minimum Sleep** edits `survival.minimumSleepHours`, the actual `DefaultSleepParams.MinSleepHours` in **hours** (1–14, 1-hour steps, vanilla 7).
- **Post-Sleep Health Restore** edits `survival.sleepHealthRestore`, the authored `SleepHealthRestore` effect's **HP amount** (0–600 HP, 5-HP steps, vanilla 300 HP). The amount is not an HP-per-second rate; restored health cannot exceed the player's health cap.
- **Post-Sleep Stamina Effect** edits `survival.sleepStaminaRestore`, the authored `SleepStaminaRestore` **Stamina effect strength** (0–2 raw effect units, displayed as 0–200%, 0.01 raw increments, vanilla +100%). This does not change the player's maximum stamina or stamina regeneration rules.

Each wide row displays the current value and Base Preset value in the appropriate units, with a gold handle and grey reference tick. Right-click an individual slider to reset only that source setting; `R` resets the four-member family. The original two narrow half-width recovery meters have been removed in favor of separate, readable recovery editors. No in-game sleep timing simulation, additional CFG fields or changed writer semantics have been introduced.

### Hunger State Ladder

`AggregateVisualControl / HungerLadder`

This panel now separates the **actual hunger build-up source**, a **read-only 0–100 HungerPoints stage preview**, three **native-range stage-threshold editors** and three **independent stamina-recovery effects**. No overlapping threshold handles remain on the overview: even when two thresholds have the same value, all three remain editable on distinct native-range sliders. When at least 850 px wide the three threshold cards sit in one row; the three recovery cards likewise share one row. At narrower widths, these cards wrap to two or one column.

- **Hunger Build-up**: `survival.hungerRate`, raw `VitalParams.RegenHungerPoints` (0–0.030 points/s, 0.001 step; vanilla 0.015).
- **Low / Medium / Severe Hunger Thresholds**: `survival.hungerLowThreshold`, `survival.hungerMediumThreshold`, `survival.hungerStrongThreshold`. Each uses the true 0–100 HungerPoints range, in whole points; vanilla 17 / 33 / 83. The read-only overview colors the four consecutive regions and shows fixed-position live/base legends, so labels never collide when thresholds converge.
- **Well-Fed Stamina Recovery Bonus**: `survival.wellFedStaminaRegen`, 0–40% bonus (1% step; vanilla +20%). The direct `VeryLowHungerStaminaRegeneration` effect remains a positive value.
- **Medium Hunger Recovery Loss**: `survival.hungerMediumStaminaRegen`, 0–66% loss (1% step; vanilla −33%).
- **Severe Hunger Recovery Loss**: `survival.hungerStrongStaminaRegen`, 0–100% loss (5% step; vanilla −70%).

The Medium and Severe effect values remain stored as **positive magnitudes** while their CFG writer uses the original `negateSet` operation; the UI explicitly displays them as negative stamina-recovery changes. The three recovery effects are independent of the threshold positions. Medium and Severe hunger retain their separate authored **no-sleep** state without creating any new sleep control.

Every slider displays its current value and actual Base Preset reference, with the source min/max, a gold editable handle and a grey Base Preset tick. The existing value-based `LOW <= MEDIUM <= SEVERE` constraint still prioritizes the actively edited threshold and minimally moves neighbors. Right-click resets the targeted slider; `R` resets all seven source parameters. No new CFG mapping, preset field, simulated time-to-starvation result or writer behavior has been introduced.

### Starvation Timeline

`AggregateVisualControl / StarvationTimeline`

- Master Starvation Penalties.
- Starvation Penalty Delay.
- Starvation Damage Interval.
- Starvation Stamina Drain.
- Starvation Damage.
- Starvation Health Recovery Penalty.

The Master-only bundle toggle gates all five numeric settings without discarding their staged values. Two separate, native-range horizontal timing sliders control the penalty delay (0–6s) and repeat interval (1–20s); their grey ticks show the Base Preset. The charge timeline is **read-only** and expands its seconds scale to keep repeated damage ticks visible without overlapping timing hit targets. Three full-width, horizontal effect strips edit extra stamina cost (0–400%), direct HP lost per tick (0–8 HP) and health recovery blocked (0–100%). Each preserves the original CFG target and shows the Base Preset mark. Right-click an active track to reset just that parameter; press R to reset the family.

`DAMAGE PRESSURE` is derived as:

`HP per tick / seconds per tick`

and is displayed only as an explanatory average health-pressure metric.

### Repeated-Hit Protection

`AggregateVisualControl / RepeatedHitBand`

- **Minimum Protection / Weaker End** edits `combat.accumulatedDamageWeightMin`.
- **Maximum Protection / Stronger End** edits `combat.accumulatedDamageWeightMax`.
- **Healed Damage Still Counts** edits `combat.accumulatedDamageIncludesHealedHealth`.

The wide, read-only **Protection Window** previews the two current golden endpoints and the two grey Base Preset endpoints on the same 0.00-1.00 source curve-weight axis. The title and live/Base Preset range now appear on **separate, panel-bounded text lines**, so they cannot collide at the minimum width. It is intentionally not draggable: when MIN and MAX are equal, there are no overlapping drag handles or ambiguous click targets. The two full-width horizontal sliders below it are independent editors, with current values, Base Preset numbers and grey reference ticks.

These source values are hidden protection-strength weights, **not literal damage-reduction percentages**. The catalog's value-based `MIN <= MAX` slider constraint is preserved, with the actively dragged value taking priority. The switch changes only whether healed damage remains in the repeated-hit tracker; it does not change the actual amount of healing.

Right-click on either slider or the switch resets that single source value to Base Preset. `R` resets all three settings. All three CFG mappings and preset schema remain unchanged.

### Radiation Pressure

`AggregateVisualControl / RadiationBalance`

Three independent, **full-width horizontal tracks** replace the old dual half-width meters and inferred relative-bias display:

- **Exposure Accumulation** edits `survival.radiationAccumulation` as the selected difficulty's incoming radiation **multiplier** (0–2.5x; base differs by difficulty).
- **Radiation Recovery** edits `survival.radiationRecovery` as the Player's absolute passive radiation removal (0.00–0.10 points/s; base 0.05 points/s). Higher recovery removes accumulated radiation faster.
- **Health Damage from Radiation** edits `survival.radiationDamage` as a 0–2x scaler on the eleven existing harmful-radiation effect prototypes, without changing their relative strengths or state thresholds.

A compact, read-only **Exposure / Recovery / HP Damage** overview explains the three distinct game systems without pretending that the gain multiplier and the absolute removal rate can be subtracted into a net rate. Each overview column now clips its own caption and explanation before the next column begins. The former `RELATIVE TUNING BIAS` indicator is removed to avoid suggesting such a calculation.

Each editable slider uses its real catalog limits and step, shows current and Base Preset values on a **separate, wider value line below its title**, and keeps a grey reference tick behind the gold handle. The gameplay explanation remains on its own line; the lower editor track is moved slightly to maintain spacing within the existing card height. Right-click resets one slider; `R` resets all three. There are no new parameters or CFG-writer changes.

### Trading Flow

`AggregateVisualControl / TradingDashboard`

The redesigned Trading Flow surface separates four independently authored economy settings:

- **You Sell / Trader Payout** edits `economy.buyCondition` on its real 0–2x axis. This is the difficulty-profile `BuyCondition` used when a trader **buys from the player**, not an exact final payout.
- **You Buy / Trader Shop Price** edits `economy.sellCondition` on its real 0–2x axis. This is the difficulty-profile `SellCondition` used when a trader **sells to the player**, not the full shop-price formula.
- **Minimum Condition Traders Accept** edits `economy.traderMinBuyCondition` on a 0–100% durability gate: gear below the chosen threshold is refused. The source maps to the weapon and armor buy-eligibility gates of 86 audited production trading profiles, including DLC1 when installed. Vanilla is 40%.
- **Item Value at 0% Durability** edits `economy.itemValueFloor` on a 0–20% base-item-value axis. Vanilla is 10%. This changes the value retained by fully broken items independently from whether a trader agrees to buy them.

A compact read-only **You Sell → Trader Buys / Trader Sells → You Buy** overview establishes the direction of each transaction. Its two captions are bounded inside separate halves; even at the minimum width, one side cannot overwrite the other. All four values have their own full-width horizontal editor, with **distinct title, live/Base Preset value and gameplay-explanation rows** rather than overlapping labels at the top. The gold current handle, grey Base Preset tick and labelled source-range endpoints remain independent. The acceptance threshold uses neutral grey for refused condition and gold for accepted condition.

The former `DIFFICULTY PRICING GAP` display is removed. Subtracting two difficulty settings is not the player's actual shop markup; trader-specific modifiers, item condition and other vanilla trade rules affect the result. Right-click an editor to reset that parameter; `R` resets the four-member family. All existing CFG mappings, presets, steps and writer behavior remain unchanged.

### Repair Price Curve

`AggregateVisualControl / RepairCurve`

The panel combines a **read-only reputation curve** with four independently editable full-width horizontal sliders:

- **Hostile / Enemy** edits `economy.repairEnemy` (0–3x, vanilla 2x).
- **Disliked** edits `economy.repairDisaffection` (0–2x, vanilla 1.5x).
- **Neutral** edits `economy.repairNeutral` (0–2x, vanilla 1x).
- **Friendly** edits `economy.repairFriend` (0–2x, vanilla 0.75x).

The chart connects current values in gold and Base Preset values with a grey dashed line. Its title and legend have separate bounded half-width captions, and the 1x reference explanation occupies its own line. It has **no draggable hit targets**: the live handles are on the four wide tracks underneath, whose labels, exact live/Base Preset numbers and 1x-relative surcharge/discount hints have **three distinct clipped text lines**. Native bounds, grey Base Preset ticks and the separate **1x unmodified-price** reference remain visible. The chart uses a common 0–3x axis for accurate visual comparison; each slider retains its own original source range and 0.01 step.

`1x` means no reputation-specific change to the underlying repair price; values above 1x are surcharges and values below 1x are discounts. These are reputation modifiers, **not final repair bills**: base repair price and other underlying repair settings are unchanged.

The centralized value-based slider constraint remains `HOSTILE >= DISLIKED >= NEUTRAL >= FRIENDLY`. It prioritizes the actively edited setting and adjusts neighbors minimally. Right-click on a slider resets only its parameter to Base Preset; `R` resets the full four-member family. The control continues writing the four existing `ReputationRepairCostModifiers` entries without changing the CFG or preset schema.

### Breakable Box Ammo Mixer

`AggregateVisualControl / AmmoDistribution`

The redesigned panel has two **read-only, full-width distribution previews** and four **full-width editable family-weight tracks**. It retains the two real authored breakable-box ammo generators rather than simulating a single merged ammunition pool.

**SNG pool:** `A918D`, `A919D`, `A545D`, `A012D`. The first two entries are controlled together by the 9x18/9x19 slider, so the authored vanilla weights of 2 each produce normalized shares of **50% 9x18/9x19, 25% 5.45, 25% 12 Gauge**.

**NATO pool:** `A045D`, `A919D`, `A556D`, `A012D`. Their authored weights are all 2, so the vanilla normalized shares are **25% .45 ACP, 25% 9x19, 25% 5.56, 25% 12 Gauge**.

Each preview renders a proportional stacked bar and a separate, always-visible legend beneath it. Pool title and original generator-entry IDs have separate lines; every legend caption is clipped within its own family column rather than painting over adjacent labels. The legend includes the **current normalized percentage and vanilla percentage** for every authored candidate family, including families currently at 0%, without trying to squeeze text inside narrow bar segments. Pool order and source entry membership are preserved. **The percentage is a selection-weight share within that pool, not a global box spawn chance and not the number of bullets generated.**

The independent family editors are:

- **9x18 / 9x19 mm:** influences both SNG candidates (`A918D` and `A919D`) and the NATO `A919D` candidate.
- **.45 ACP:** changes NATO `A045D` only; does not add a .45 candidate to SNG.
- **5.45 / 5.56 mm:** controls existing SNG `A545D` and NATO `A556D` entries.
- **12 Gauge:** controls existing `A012D` entries in both pools.

All four tracks use their existing **0x–3x range in 0.25x steps**. At `1x` an authored `Weight = 2` entry remains unchanged; at `0x` that family's existing entries receive no positive selection weight. Each track shows its exact current multiplier, a grey Base Preset marker (`1x` in the unmodified source), its slider bounds and the current SNG/NATO shares. The **family title, current/Base Preset multiplier and per-pool share** now occupy separate, card-bounded rows; the horizontal track is kept below them.

The live SNG guard remains mandatory: at least one of the **9x18/9x19, 5.45/5.56 or 12 Gauge** family knobs must stay above `0x`. The editor corrects an attempted all-zero SNG selection, and the CFG writer retains its own non-empty-pool validation. The previews are not draggable; only the four family knobs create edit hit targets. Right-click resets one track, while `R` resets all four. No extra candidate entries, CFG routes, preset fields or spawn/quantity controls have been introduced.

## Non-aggregate visual controls

Dedicated semantic controls remain appropriate where a parameter family has its own gameplay model rather than belonging in the shared aggregate renderer.

Current specialized surfaces include:

- Bleeding damage curve with real Medium/Severe stage-threshold X handles (Low stays fixed at 0.1).
- Drunkenness threshold control.
- Stamina pressure board for action costs, aiming recovery, sprint lockout and emergency low-stamina recovery.
- Medical healing output board.
- Item value layers board.
- Mutant health roster.
- Mutant special-ability pacing board.
- Human squad-cap ladder.
- Mutant encounter-cap matrix.
- Stash ammo tier/stack board.
- World-loot depletion board.
- Mutant part drop probability board.
- Individual anomaly damage table.

The semantic-control audit is complete: no polygon/ring radar renderer remains in `Controls/`. Several C# type names still end in `Radar` only as historical internal names used by existing XAML declarations; they no longer describe the rendered UI or interaction model. `RadarMutedTextBrush` is likewise only a legacy theme-resource key.

## Architecture

`ParameterViewModel.VisualAggregateFamily` maps backing parameter IDs to visual families and exposes exactly one visible anchor per family.

`AggregateVisualControl` receives the full live parameter collection plus the anchor's family name, binds only the required backing parameters and edits those instances directly.

`MainViewModel` assigns aggregate modified-state providers so the visible family is considered modified when any backing member differs from the current Base Preset.

`SliderConstraintCoordinator` subscribes to every numeric parameter change and remains the single authority for ordered slider relationships.

The CFG writer remains the final safety boundary for writer-specific invariants such as destructible-ammo pools requiring at least one positive effective weight.

No aggregate visual control changes the parameter catalog target, preset serialization format or CFG writer contract.

## Approved Human Combat UI-09 revision (2026-10-08)

- Both independent axis handles use one ring-and-dot glyph, matching hover/selection glow.
- Center crosshair is interactive: drag edits Health X and Gun Damage Y simultaneously, each using its native range and step; right-click center resets both to Base. Axis rings remain independently draggable.
- Attack Frequency capped at 2x; Fire Accuracy capped at 1x, with existing minimums and 0.01 steps retained.
- User explicitly approved these changes; other UI components remain locked.

## Approved Human Combat Profile layout (2026-10-08, UI-09)

**Status: LOCKED after implementation; runtime visual acceptance pending.** The user explicitly authorized this layout revision.

- Human Enemies uses a **square 2D plot** (width equals height), never the previous wide, shallow rectangle. The plot measures 180–280 DIPs per side based on the actual aggregate width. Position: 64 DIPs from the left, 91 DIPs from the top (extra left margin for unclipped Y-axis labels).
- The two editable graph axes remain **Enemy Health** (bottom circle / horizontal X) and **Gun Damage** (left square / vertical Y). The central crosshair is an **interactive joint handle**: drag to adjust both Enemy Health (X) and Gun Damage (Y), preserving each source's native bounds and steps; right-click it to reset both. The axis rings are independently draggable. Base indicators and empty plot background are noninteractive.
- The **Attack Frequency** and **Fire Accuracy** source controls appear as **two separate vertical mixer strips immediately to the right of the square graph**, each 128–140 DIPs wide; they use `DrawMixerStrip` with native ranges, steps, current/Base markers and source-specific rationale.
- The aggregate is **465 DIPs tall**. X-axis ticks sit 32 DIPs below the plot; Y-axis tick labels are right-aligned 12 DIPs to its left. Two concise explanation lines sit directly below the square plot, centered on the plot rather than the entire aggregate: `LEFT: DAMAGE · BOTTOM: HEALTH` at max(405, plot bottom + 56), and `DRAG CENTER: BOTH AXES` 18 DIPs lower. The left and bottom controls use the exact same ring-and-dot icon; no shape-specific legend wording is permitted. At the two-section grid breakpoint, a 540-DIP section can fit the 180-DIP square plot and both ≥128-DIP faders without horizontal overflow.
- In Combat, **Human Enemies + Mutants** are an explicitly approved adjacent two-column section pair. The existing global threshold remains 1096 DIPs of editor width; below that, section order is unchanged and they stack.
- Do not alter these sizes, placement, styling, interaction mechanics or pairing without fresh explicit user approval and UI Design Lock update. This arrangement changes **no gameplay semantics or source CFG values**.

### Human Combat hover visibility clarification — 2026-10-08

All three edit handles (bottom Health X, left Gun Damage Y, central joint X/Y) use the same gold ring/dot glyph. Hovering any draws an outer 20-DIP-radius translucent gold halo and a 12-DIP-radius emphasized ring; the central joint has a 36×36 DIP mouse target for more reliable interaction. Dragging the joint changes both native source parameters; right-click resets both with a dual-parameter status message. Empty plot background has no edit action. Attack Frequency remains limited to 2x and Fire Accuracy to 1x in `parameters.json`. This is explicitly approved UI-09 behavior and locked after implementation.

### Human Combat native runtime ceilings — 2026-10-08

Human Attack Frequency (`combat.npcAttackCooldown`) is limited to **2.00x**; Human Fire Accuracy (`combat.npcHipAccuracy`) is limited to **1.00x**. These bounds are enforced by both the embedded `parameters.json` catalog and `ParameterViewModel.Maximum` at runtime. The vertical faders, drag/key steps, normalized preset imports and CFG writer source values obey these runtime ceilings. This changes the frequency of attacks and shot accuracy respectively, **not the weapon's mechanical rate of fire**. No other sliders inherit either cap.

### Human Combat implementation vs. runtime screenshot (2026-10-08)

The intended source design has three identical gold circular ring-and-dot controls (Health bottom, Damage left, combined center), with a plot-centered two-line footer: `HEALTH ← BOTTOM | LEFT → DAMAGE`, then an accented `CENTER HANDLE: DRAG BOTH`. The user's reported screenshot displaying square/circle shapes and `POINT = PREVIEW` is **not** an approved baseline; it represents an older running artifact. A publish receipt `publish/win-x64/BUILD-INFO.txt` records source commit and binary SHA-256. This does not establish visual acceptance until confirmed in Wine.

### Human Combat runtime-verification requirement

The UI guide must reflect the **user-confirmed running UI**, not substitute source inspection for visible acceptance. A reported runtime showing 4x Attack Frequency, 2x Fire Accuracy, square Y glyph and `POINT = PREVIEW` is an **unaccepted stale UI**. `AggregateVisualControl.DrawHumanCombatProfile` explicitly asserts the 2x and 1x runtime maxima. To prove the actual EXE matches source, close all old TrueCustomDifficulty windows and invoke `./run-latest.sh`, which checks the publish receipt and starts the verified executable. Visual acceptance remains pending.


### Human Combat hover and labels (2026-10-08)

The two right-hand Human Combat strips have no surrounding rectangular frame in default, selected, or hovered states. Hover only adds a soft gold halo around the active fader handle; the rail, current gold value, grey Base marker, and actual parameter hit targets remain intact. Their headings are **ATTACK FREQUENCY** (NPC attack tempo, maximum 2x) and **SHOT ACCURACY** (human shot accuracy, maximum 1x). Below the plot, read **BOTTOM: ENEMY HEALTH | LEFT: GUN DAMAGE**, followed by **DRAG CENTER: BOTH VALUES**. The shared circular handle glyphs and their hover glow are preserved. Other mixer families retain their borders and labels.


### Human Combat — selection overlay and multiplier typography (2026-10-08)

No yellow rectangular hit-target/selection outline may be drawn around Human Combat's glowing handles or their two fader channels. Selection is communicated by the ring and halo only; hit testing and dragging remain active. The mixer-family current multiplier is set in 16.2 DIP type and scale endpoint multipliers in 11.3 DIP type. Mixer strips no longer print an explicit BASE multiplier caption; the grey reference tick remains available and clickable. Other aggregate labels omit redundant `BASE 1x` text but keep non-unit Base values. These are presentation-only changes and do not normalize the actual chosen difficulty reference to 1x.


### Human Combat axis labels (2026-10-08)

The Human Combat plot identifies its X axis as **ENEMY HEALTH →** centered immediately above the square plot, with the current multiplier beneath that title. The Y axis is identified by a rotated **GUN DAMAGE ↑** caption and its current multiplier in the left margin, physically attached to the vertical axis. Do not put these labels into independent left/right top panel cells. The panel no longer uses the “enemy toughness and gun damage, plus attack tempo and shot accuracy” subtitle. Preserve native parameters and faders.

### Human Combat axis headings — 2026-10-08

Keep ENEMY HEALTH and the current multiplier centered above the chart. The GUN DAMAGE caption alone is rotated vertically in the left outer margin; its current numeric multiplier is shown above the top-left Y-axis scale, separated from the rotated caption. Never use Unicode arrow glyphs in these labels because they can render as missing-glyph boxes in Wine. The interactive chart geometry is unchanged.

### Human Combat inline axis values (2026-10-08)

Draw the selected multiplier beside its axis title rather than on a different row: `ENEMY HEALTH` and its value share one horizontal line centered above the square; `GUN DAMAGE` and its value share one line that is rotated together along the left side. Use a small fixed gap, maintain title and value colors, and preserve the native axes and edit interactions.

### Human Combat grey fader endpoint typography (2026-10-08)

The Attack Frequency and Shot Accuracy grey minimum/maximum multiplier captions are 13.0 DIP. This applies only to Human Combat's frameless vertical mixer strips; other control families retain their established font sizes.

### Human Combat terminology — 2026-10-08

The vertical Human Combat axis label is **ENEMY GUN DAMAGE** (not GUN DAMAGE). Its multiplier remains inline with the rotated label; the footer names the left handle ENEMY GUN DAMAGE.

### Your Weapons + Human Combat layout (2026-10-08)

At widths supporting the existing 540-DIP-per-section responsive pairing, **Human Enemies** is directly left of **Your Weapons**. When narrower, they stack in that order. Your Weapons consists of four independent vertical source faders, displayed in responsive rows: WEAPON DAMAGE (`combat.playerWeaponDamage`), HEADSHOT DAMAGE (`combat.playerHeadshotMultiplier`), WEAPON JAMMING (`combat.weaponJamming`), EXPLOSION DAMAGE (`combat.explosionDamage`). The former explosion damage graph and redundant separate horizontal slider are retired from the active UI, not from catalog/CFG writing. Base reference ticks, numeric ranges, source steps and individual rationale remain available. The Mutants section follows the paired controls. This redesign supersedes the previous Human Enemies+Mutants and Your Weapons+Explosives pairing descriptions.

### Responsive combat section placement (2026-10-08)

The Human Enemies and Your Weapons sections form one 2x1 responsive row when usable grid width permits two 540-DIP-wide sections plus the 16-DIP gap (at least 1096 DIP). At smaller widths they are two stacked 1x1 sections. WPF section pairing must identify neighboring `GroupItem` entries using their `CollectionViewGroup` content, rather than relying solely on inherited DataContext.

### Fixed Combat columns (2026-10-08)

Human Enemies occupies the left column and Your Weapons the right column of a permanently paired 2x1 row, including when the viewport is narrower than the combined minimum. The section content maintains a minimum of 1096 DIP and offers horizontal scrolling when necessary; it does not reflow this particular pair into 1x1. Existing unrelated section pairings remain responsive.

### Combat fixed layout slots (2026-10-08)

Combat section row 1 is always **Human Enemies | Your Weapons**, two equal columns separated by 16 DIP. This relationship is defined by fixed first/second Combat catalog group positions, not automatic pairing or WPF group-name extraction. The Combat section panel reserves at least 1096 DIP, preserving each section's usable width; horizontal scrolling handles smaller viewports. The other Combat sections follow underneath, and other tabs do not inherit this fixed minimum.

### Combat group identity resolution (2026-10-08)

The actual WPF group enumeration may put Mutants between Human Enemies and Your Weapons. Read the group name from each GroupItem's bound Tag; for the Combat layout, arrange the Human Enemies and Your Weapons group elements first and together in a fixed 2-column row, with Mutants following. Never pair the first two raw WPF elements merely by index.

### Your Weapons fader alignment — 2026-10-08

The Combat Your Weapons section uses a fixed **2×2 mixer layout** (two columns, two rows), not generic automatic 3-column/4-column packing. The order is Weapon Damage | Headshot Damage on row one and Weapon Jamming | Explosion Damage on row two. All four faders share equal widths, centered within the section, with a consistent row gap and sufficient panel height. They retain their independent actual CFG ranges, steps and markers.

### 2026-10-08 — All sections fixed 1x1 (supersedes two-column designs)

**Explicit user instruction:** Every top-level section must occupy its own full-width row (1x1). No responsive or fixed side-by-side pairing is permitted, including Human Enemies / Your Weapons, Mutants, trader, equipment, loot and other catalog sections. `ResponsiveSectionGridPanel` now measures and arranges one GroupItem per row, preserving catalog visual order. Combat no longer reserves a 1096-DIP minimum, and horizontal scrolling is disabled again. The four faders **inside** Your Weapons retain their internal 2x2 arrangement; this change concerns top-level sections only. Earlier 2x1 instructions are superseded. No CFG or parameter mappings change. Wine acceptance pending.

### Combat visual update — 2026-10-08

HUMAN COMBAT PROFILE combines the health/damage X/Y graph and three frameless right-hand vertical faders: Attack Frequency, Shot Accuracy, and Explosion Damage. Explosion Damage is the original difficulty blast multiplier, **not** radius and not ordinary gun hit damage. YOUR WEAPONS now has three source-exact faders, excluding Explosion Damage. MUTANT HEALTH displays all eight mutant health multipliers as identical gold-ring vertical faders arranged across four columns and two rows, with grey clickable Base indicators, source-native min/max, 0.05 steps and derived HP below each name. No rectangular hover highlight. Preserve full-width, 1x1 top-level sections.

### Single-row faders — Mutant Health and Your Weapons (2026-10-08)

Mutant Health renders all eight equal-width vertical controls in **one row**, with 8-DIP gaps and compact long labels broken into two lines. Its minimum measured width is 760 DIP; it maintains vertical source ranges and ring-only hover feedback. Your Weapons renders its three independent source faders in one centered row (no second row), with the common mixer geometry. Each stays within its full-width top-level section, and the shorter content determines section height.

### Combined Mutant Combat board (2026-10-08)


### Mutant Combat orthogonal slider directions (2026-10-08)


### Corrected Global Combat positioning — 2026-10-08

The two horizontal sliders are **side by side**, not stacked: Damage Per Hit on the left, Attack Frequency on the right, equal-width columns separated by 24 DIP. The eight vertical cooldown faders remain underneath. Only their placement changes; mouse mapping and range semantics stay as before.

### Combat UI density and Psy graph — 2026-10-08


### Locked Combat section order — 2026-10-08

The four visible Combat groups are ordered **Your Weapons → Human Enemies → Mutant Combat → Mutant Health**, one full-width card per row. The Psy Combat section and Repeated Hit Protection section are completely absent from the Combat view, including their headers; source CFG definitions remain available internally. Your Weapons uses one centered row of three equal-width faders, with two equal gaps rather than the former off-center bank calculation. Combat explanatory text must not mention repeated-hit protection as a visible control.

### Centered card title system (2026-10-08)


### Unified heading system across all tabs (2026-10-08)

Full-width 1x1 section cards and removal of duplicate section separators apply globally. Dedicated visual control titles are centered, bold, gold and 12.5 DIP, with centered 9.5-DIP grey explanatory subtitles, matching the Combat aggregate family. Gameplay ranges, interactions, visuals inside each specialized chart and CFG mapping stay unchanged. The beer/vodka drunkenness editor has no standalone top heading and retains its custom compact internal arrangement until its tab's individual redesign.

### Your Weapons historical horizontal layout (2026-10-08; superseded by 2026-10-11 knobs)

Three compact horizontal tracks occupy one row, left to right: Weapon Damage, Headshot Damage, Weapon Jamming. Each track controls the native parameter by dragging horizontally, with its own Base tick and right-click reset. Equal-width cells separated by 12 DIP, centered card heading, and 169-DIP overall height. Vertical faders are no longer used in Your Weapons.

### Hunger graph interaction and Your Weapons labels (2026-10-08)

Hunger State Ladder: keep the top Hunger Build-up slider and the existing HUNGER POINTS/STAGE PREVIEW. Replace both three-slider arrays with connected three-handle graphs. Stage thresholds use X=the native hunger points; their three levels are visual categories only, not extra config variables. Recovery handles use Y with an actual signed recovery axis: Well-Fed positive bonus versus Medium/Severe negative loss. Click or drag only the rings to edit one real parameter at a time; preserve source ordering constraints, native snapping, reference ghosts and reset behavior. The three Your Weapons horizontal sliders show live value only, not redundant `BASE 1` caption; reference ticks remain.

### Unified Hunger Effect Curve (2026-10-08)

The Hunger State Ladder has one interactive 2D graph beneath the existing Hunger Points preview. X maps thresholds in hunger points; Y maps signed stamina recovery (+ bonus, - penalty). LOW edits X only; MEDIUM and SEVERE are true 2D controls, each bound to its own native threshold and recovery-loss CFG values; WELL-FED is a separate Y-only bonus ring at zero hunger. Current connected effect curve in gold, Base in dashed grey. Right-click a MEDIUM/SEVERE ring resets both underlying values, with native snapping and existing low <= medium <= severe constraints. The previous separate Threshold and Recovery plots are superseded.

### Gamer-style hunger stage graph (2026-10-08)

Survival's Hunger State Ladder retains build-up control and threshold preview, with an updated **HUNGER SURVIVAL PROFILE**. Inside the profile the WELL-FED bonus has its own dedicated vertical channel, visually separate from the thresholds. A stepped, not diagonal, curve depicts discrete LOW, MEDIUM and SEVERE effects. LOW moves horizontally only; MEDIUM/SEVERE gold rings move in two dimensions (hunger onset X / negative stamina regeneration effect Y), with grey baseline markers and dashed baseline steps. Persistent state captions are in separate slots beneath the graph, not floating above handles. Intuitive instructions use WHEN and HOW MUCH. Keep original vanilla CFG semantics and threshold ordering.

### Interaction polish (2026-10-08)

The reference is Human Combat: no rectangular bounding-box selection overlays and no gold transient reset confirmation text. Gold ring handles and hover glow remain; underlying source reset behavior is unchanged. Shared mixer faders no longer draw selection card frames. Dedicated radar control reset messages are never rendered. Hunger Survival Profile removes the word BASE from its live value/preview/footer; grey reference ticks and dashed reference step profile stay visible.

### Hunger visual axis labeling (2026-10-08)

Show WELL-FED / STAMINA RECOVERY / BONUS directly above its vertical positive bonus rail, with UP = MORE RECOVERY below. Main chart captions: horizontal HUNGER POINTS (0–100) and vertical STAMINA RECOVERY LOSS in the dedicated left gutter. Avoid arrows that can render as missing glyphs in Wine; keep axis tick labels apart from the vertical caption. Native parameters and handle interactions remain untouched.

### Hunger axis tick typography (2026-10-08)

The Hunger Survival Profile uses 10-DIP semibold X/Y tick labels, emphasizes the 0/100 endpoints, and labels the Y-axis neutral state `0% NORMAL`. Keep accurate values on the axes (do not replace 100 with MAX). Remove the two redundant bottom instructional captions. Preserve handle behavior, stage markers, axes and game configuration mapping.

### Hunger Survival Profile — player-facing axis and stage captions (2026-10-08)

The Well-Fed bonus fader shows its live `+N% RECOVERY` value without the redundant `UP = MORE RECOVERY` explanation. Keep adequate physical separation between the vertically rotated `STAMINA RECOVERY LOSS` axis title and its numeric percent ticks; the profile plot starts 20 DIPs farther right, with its title 15 DIPs farther left relative to the plot. The vertical zero tick is simply `0%` rather than `0% NORMAL`. Stage summaries distinguish the onset point from the actual recovery reduction on two lines: `LOW AT N PTS` (no invented LOW penalty), `MEDIUM AT N PTS` / `-N% RECOVERY`, and `SEVERE AT N PTS` / `-N% RECOVERY`. This is labeling and spacing only: the native X/Y edit mapping, baseline ghosts, snapped source values and reset actions stay unchanged.

### Hunger stage footer — single-line readability update (2026-10-08)

The interactive Hunger Survival Profile retains its plot and Well-Fed bonus fader. Place the three stage readouts in separate left-aligned, full-width, single-line rows, at offsets +266, +286, and +306 DIPs below the 334-DIP frame top. All three rows are below X-axis ticks (+243 DIPs); none follows its handle's X coordinate. LOW displays `LOW AT N PTS`; MEDIUM and SEVERE explicitly display `MEDIUM AT N PTS | -N% STAMINA RECOVERY` and `SEVERE AT N PTS | -N% STAMINA RECOVERY`. The frame and measured aggregate height gain 40 DIPs. Preserve native parameter editing and other locked presentation unchanged.

### Hunger State Ladder — top-row Well-Fed and aligned full-width plot (2026-10-08)

HUNGER BUILD-UP (`survival.hungerRate`) and WELL-FED STAMINA RECOVERY (`survival.wellFedStaminaRegen`) are independent horizontal `DrawCompactTrack` editors in a shared two-column top row, each preserving its source range, Base tick, and drag/reset mapping. Well-Fed has no vertical slider within the graph. The HUNGER POINTS / STAGE PREVIEW remains an unchanged full-width read-only overview. HUNGER SURVIVAL PROFILE occupies the same outer panel width, with only a left gutter for recovery-loss ticks/title; it retains discrete gold steps and 2D MEDIUM/SEVERE drag rings. Its 294-DIP frame has a one-line stage footer at +259 DIPs, split into three independently clipped, evenly allocated horizontal zones: LOW left, MEDIUM center, SEVERE right; each caption updates with actual current threshold, and MEDIUM/SEVERE captions name the associated `-N% STAMINA RECOVERY`. No back-end or other UI contracts changed.

### Hunger preview/profile X-axis alignment (2026-10-08)

The preview and profile share identical 0–100 hunger-point X coordinates, not merely the same outer frame width. Preview axis starts at `preview.Left + 81` and spans `preview.Width - 111`; the lower profile derives its plot from that rectangle (`plot.Left = axis.Left - 2`, `plot.Width = axis.Width + 12`; internal profile `area` restores the same `axis.Left`/`axis.Width`). This deliberately reserves the Y-axis caption/tick gutter without shifting only the lower graph. All threshold markers, step transitions and ghost references therefore align vertically with the preview's threshold markers at any supported panel width. No gameplay or other controls are changed.

### Hunger header and Y-axis caption correction (2026-10-08)

The HUNGER STATE LADDER header has no explanatory subtitle. The rotated STAMINA RECOVERY LOSS text is aligned to the exact middle of the interior charting area, not the surrounding plot padding; its horizontal location is unchanged, preserving the gap to percentage tick labels. Preview/profile X-axis alignment, existing layout and native editing semantics remain intact.

### Hunger stage labels — consistent AT wording (2026-10-08)

All three stage footer captions include `AT` before the threshold value. LOW: `LOW AT N PTS`; MEDIUM: `MEDIUM AT N PTS | -N% STAMINA RECOVERY`; SEVERE: `SEVERE AT N PTS | -N% STAMINA RECOVERY`. This wording update does not affect the fixed three-zone layout or any interactions.

### Locked graph design archetype: Hunger Survival Profile (2026-10-08)

The confirmed Hunger graph is the permanent design reference for similar interactive stage-effect profiles. Its stable pattern is two native horizontal control tracks above a full-width read-only stage preview, exactly X-aligned with a full-width stepped graph; independent interactive gold rings, grey Base ghosts, clearly titled native X/Y axes with physically separate Y text/ticks, and LOW/MEDIUM/SEVERE one-line three-column dynamic captions. Preserve actual CFG values, snap, ordering, player-facing labels, reset behavior, and discrete authored effects. Different gameplay families must only reuse the visual grammar; their gameplay parameters/step heights must be audited separately.

### Fatigue profile: two native combat penalty plots (2026-10-08)

The FatigueCurve uses ten original parameters: `survival.sleepinessRate` build-up and `survival.energyDrinkFatigueRelief` as two top-row horizontal source tracks; `survival.sleepLowThreshold`, `survival.sleepMediumThreshold`, `survival.sleepStrongThreshold` for X thresholds (0–100 sleepiness points); `survival.fatigueLowAimPenalty`, `survival.fatigueMediumAimPenalty`, `survival.fatigueStrongAimPenalty` for native increased aim time, and `survival.fatigueMediumReloadPenalty`, `survival.fatigueStrongReloadPenalty` for native increased reload time. No LOW reload effect exists in CFG. The stage preview is read-only and shows gold current/grey base marker positions. The two curves render **discrete stairs** (not interpolations) on the shared sleepiness X axis, with actual source-family maxima setting each Y scale. Gold ring joints edit their own source threshold and one corresponding penalty; the two curves share thresholds. Right-click a joint resets those two values, R resets the entire visual family; low reload marker is threshold-only. The graphs reserve Y-title clearance, show real percentage labels and clipped one-line player-facing LOW/MEDIUM/SEVERE captions. These are distinct gameplay axes, not a combined/average fatigue score. Pending local Wine verification.

### Unified Fatigue Combat Profile — independent Y axes (2026-10-08)

The former two separate penalty graphs are superseded by a **single plot** with a shared 0–100 fatigue-point X axis and two separate **native independent Y scales**: gold AIM TIME on the left (0 to the maximum of the three original aim penalties) and white RELOAD TIME on the right (0 to the maximum of the two existing reload penalties). Both appear as discrete step curves, with matching Base ghosts. At LOW, only the gold aim penalty is authored; white reload stays zero until MEDIUM. Gold LOW/MEDIUM/SEVERE and white MEDIUM/SEVERE rings each edit the existing threshold X and corresponding native effect Y; the white and gold endpoints never represent a mathematically combined fatigue penalty. Pointer kind distinguishes two joint families even within the same plot, replacing fragile Y-position detection. Right-click each joint resets its own threshold and penalty, R resets the complete family. Top build-up and energy-drink tracks plus full-width stage preview remain as the approved Hunger-derived design. Graph height and control measurement have been shortened for the single panel. Pending Wine visual review.

### Fatigue combined graph — reload-only domain + correct dragging (2026-10-08)

The combined chart keeps the gold full-stage AIM curve. White RELOAD has no LOW effect: its visible step curve starts at MEDIUM's current native threshold and its grey ghost at Base MEDIUM. White percent tick marks use their own shortened reload vertical mapping (18 DIPs below the aim chart's top, 12 DIPs above its bottom), and a small right-inner secondary rail rather than a duplicate full-height Y caption. Its 0% is bottom and highest native reload slowdown is top. A reload joint maps pointer Y from its own reloadArea; both types of fatigue joint use `effect = ratioFromBottom * nativeFamilyMax` for intuitive upward-increases-penalty semantics. 34×34 hit rectangles and nearest-center arbitration resolve overlapping white/gold handles. The ring kind continues to distinguish aim versus reload effects and preserve targeted reset semantics. The Hunger design lock and all other source parameter mappings stay intact.

### Fatigue white reload scope: independent penalty controls (2026-10-08)

In the unified Fatigue graph, the gold aim handles own all LOW/MEDIUM/SEVERE shared fatigue thresholds (X) and aim slow-down values (Y). White reload handles are **Y-only** native penalty controls: MEDIUM maps to `survival.fatigueMediumReloadPenalty`, SEVERE maps to `survival.fatigueStrongReloadPenalty`; horizontal drag must not edit `survival.sleep*Threshold`, and selected-key adjustments also target the reload effect. White right-click resets only its own effect. The white step preview (and Base dashed ghost) is drawn **only from its MEDIUM threshold to its SEVERE threshold**, starting at MEDIUM's actual reload penalty and ending at the SEVERE step, without a fabricated 0–MEDIUM base segment or any line beyond SEVERE. The right-hand independent reload percentage ticks remain a guide to the white Y values. Gold stage thresholds and all original CFG mappings are preserved.

### Fatigue stage captions and vertical reload title (2026-10-08)

Fatigue's dynamic three-zone row uses `LOW AT N PTS | AIM +N%`, `MEDIUM AT N PTS | AIM +N% | RELOAD +N%`, and `SEVERE AT N PTS | AIM +N% | RELOAD +N%`, with a compact legend explicitly defining positive values as longer/slower aim or reload actions. The white axis title `RELOAD TIME` is rotated vertically at the **outer right margin**, centered against the shorter independent reload Y range. Its ticks, white curve and Y-only handles retain their native independent scale, restricted MEDIUM-to-SEVERE response and white reset behavior. The main plot rectangle, horizontal X values, preview alignment and locked Hunger archetype remain unchanged.

### Fatigue — final approved and locked (2026-10-08)

The user accepted the unified Fatigue Combat Profile: gold AIM stage graph and white independent, vertically titled right-hand RELOAD scale; gold handles control stage X thresholds while white handles change only native reload penalty Y. White response exists only MEDIUM–SEVERE; no unsupported LOW reload effect or additional white segments. Keep preview X alignment, separate native Y ranges, nearest-ring pointer behavior, grey Base references and concise gamer-facing percentages unchanged unless explicitly authorized. This is a design reference, not a required layout for other control families.

### Consumables Effect Board — gamer-facing effects (2026-10-08)

All nine independent source sliders survive. Four 0–2x strength tracks appear first: shared instant stamina refill (Water 38%, Energy 50%, Limited Energy 100% at 1x), Beer/Vodka radiation removed (10/50 points at 1x), Water sustained regen +25% and stamina action cost -10% at 1x, Energy sustained regen +200% at 1x. Three responsive read-only cards immediately explain the current resulting effects; these do not introduce extra parameter coupling or edit targets. A real-seconds timeline previews each drink's longest authored timed effect, with native grey Base markers. Five 0–3x duration tracks then edit Water's 5/30s regen/cost effects, Energy's 45/15/5s effect set, Vodka and Beer's 20s stamina penalties, and Magic Vodka's 90s psi protection separately. The panel explicitly distinguishes duration from strength and drunkenness, which is controlled elsewhere. Width-driven layout measurement now includes both strength rows, three preview cards and five duration controls. Keep native catalog snapping, Base resets, preset serialization and CFG mappings unchanged. Wine visual approval pending.

### 2026-10-08 — Consumables preview compile correction

Removed the duplicate local `previewTop` declaration in `DrawConsumableMixer` (CS0128). The seconds timeline now uses the single preview position derived from its redesigned title (`previewTitle + 23`), consistent with `CompactConsumableHeight`. No parameter, interaction, or approved UI layout was intentionally changed. Local publish/Wine verification pending.

### Consumables vertical compact fader layout (2026-10-08)

The nine independent editable ConsumableMixer tracks use a reusable compact 179-DIP vertical fader: two-line effect title, live native multiplier, gold vertical rail and knob, top max / bottom min labels, and side grey Base marker. Four strength faders precede the read-only instant/sustained/radiation statistics; five duration faders follow the retained read-only five-row real-seconds preview. Layout uses 3/4/5 columns by available width with measured height matched to the number of rows. Original source IDs, value bounds, ticks, reset semantics and all displayed effects remain. No Hunger/Fatigue modifications. Wine acceptance pending.

### Consumables approved revision: horizontal strengths, vertical duration faders (2026-10-08)

Supersedes the previous all-nine-faders arrangement. Four native 0–2x strength editors are compact horizontal source tracks; the five independent 0–3x Water/Energy/Vodka/Beer/Magic-Vodka duration editors remain compact vertical faders. The three effect-statistics cards and longest-effect seconds preview stay intact. Numeric value highlighting is conditional on `IsValueModifiedFromReference()` relative to the selected vanilla Base Preset: changed consumables values are yellow, unchanged values normal text; the color signal extends to effect readouts and current seconds. Remove the three bottom prose/explanation lines; explanation belongs to the existing rationale pane. Board height follows actual responsive rows and ends just below the five faders. No changes to CFG bindings, range/snapping, or other locked panels.

### 2026-10-08 — Precise highlighting inside Consumables readouts

User correction: in the three live Consumables statistics cards, highlight **only individual numerical values** that differ from their corresponding selected Base/Vanilla source values. Never color the whole statistics line: drink/effect names, separators, percentage signs, RAD units and unchanged numbers keep ordinary foreground color. For a mixed-effect line, Water's source modification and Energy's source modification are evaluated separately; one must not highlight the other's unaffected number. Upper horizontal strength sliders, lower vertical duration faders, effect values, and rationale remain otherwise unchanged. Local Wine QA pending.

### 2026-10-08 — Consumables warning cleanup

After the upper four controls returned to horizontal sliders, the local `FaderEnd` calculation in `DrawConsumableMixer` became unused (CS8321). Removed only that dead local helper. Duration faders, layout and all source/editor behavior remain unchanged. The user's previous publish succeeded with this warning; a fresh post-fix publish remains to be run locally.

### Locked Consumables and gamer-facing Drunk stages (2026-10-08)

Final Consumables design is **locked by user instruction**: top four compact horizontal effect-strength sliders; bottom five compact vertical effect-duration faders; three read-only live gameplay-statistic cards whose only modified **numeric substrings** turn yellow, not their labels/units; retained five-drink seconds timeline; no extra footer prose. The nine native parameter IDs, ranges, reset/CFG behavior are preserved.

DrunkennessControl keeps vanilla stage thresholds and existing beer/vodka strength controls. Visible stages use SOBER (<0.001), TIPSY (LOW 0.001), DRUNK (MEDIUM 30), WASTED (STRONG 80), with progression tiles, threshold reference cards and headline vocabulary updated consistently. This does not change intoxication math, the separate OverDrunkness 89 reference, or any source CFG mechanics.

### Sleep System simplified source dashboard (2026-10-08)

SleepingDashboard now reuses compact horizontal native tracks in two logical groups: access rules (`SLEEP UNLOCKS AT`, required fatigue points; `MINIMUM TIME ASLEEP`, minimum configured hours) and wake-up recovery (`HEALTH RESTORED` in HP, `STAMINA RESTORE STRENGTH` as authored effect percentage). Source identifiers remain `survival.sleepEligibilityThreshold`, `survival.minimumSleepHours`, `survival.sleepHealthRestore`, and `survival.sleepStaminaRestore`. Player-facing value text and range endpoints use meaningful points/hours/HP/% units; no BASE wording, redundant descriptions, or bottom legend. Grey source-reference ticks remain for orientation and right-click/R reset continues through the existing hit-target system. Grid is two columns at widths 700+ and one at narrower widths, with runtime height matching rendered rows. This is a UI-only redesign, with no changes to sleeping CFG effects or other locked boards. Local Wine validation pending.

### Radiation System — compact gameplay controls (2026-10-08)

RadiationBalance now presents three native horizontal sliders without the former 3-column prose overview, descriptive sentence under each value, or bottom control legend. The labels are RADIATION BUILD-UP (source multiplier, 0..native limits), RADIATION RECOVERY (native radiation points per second), and RADIATION HP DAMAGE (native damage multiplier). The three use the original `survival.radiationAccumulation`, `survival.radiationRecovery`, and `survival.radiationDamage` parameters and their actual catalog ranges and steps. Values show x or PTS/S appropriately; no BASE text, while grey Base reference ticks are retained for visual reference. The controls reflow with CompactStageColumns and measured height uses the same CompactGridEnd layout. No fake aggregate graph and no modification to threshold states or to any other approved board. Local runtime test pending.

### 2026-10-08 — Bleeding damage graph richer, native editing preserved

User-authorized BleedingCurveControl visual revamp: keep the two independent top bleeding-strength and natural-recovery sliders, and the existing native three damage plus two onset threshold parameters. The graph is taller (458-DIP control; plot y=185 height=185), with readable BLEEDING POINTS 0–100 X and HP/TICK Y captions, numeric X grid ticks, three gently shaded low/medium/severe exposure domains derived live from the editable medium/severe thresholds, a stronger gold live damage curve/fill, dashed vanilla reference, dotted live-value guides and a compact three-column stage readout at the bottom showing `STAGE AT N PTS` and `N HP / TICK`. Only damage readout numbers that differ from their source references are accented; current stage names remain unchanged. Stages have independent caption cells to avoid overlap even if thresholds converge. The LOW threshold remains fixed at 0.1; interactive damage drag, threshold sliders, threshold ordering, values and original CFG mappings are untouched. Existing other panels remain design-locked. Pending local build/Wine validation.

### 2026-10-08 — Core Health native controls with mixed visual grammar

User-authorized redesign of CoreHealthDashboard only, to avoid a panel of five similar sliders. The maximum HP parameter remains an interactive health-pool meter with source-exact native range and grey reference marker; recovery delay remains a separate interactive wait meter in real seconds. The three independent recovery sources (`health.baseRegen`, `health.regenerationScalar`, `health.lowHealthRegen`) are now compact **vertical faders** in a 3-column bank, showing current source value, its original min/max, a grey reference tick and a gold vertical handle. Do not combine or sum the three recovery mechanisms or suggest a fabricated HP/s formula. Recovery effects remain separate from passive and low-health rates. All five source IDs, native ranges, snapping, mouse/keyboard/reset routing, and CFG writer semantics remain intact. The gratuitous BASE string on both upper meters and the bottom tutorial line are removed. Panel height is adjusted for the new fader bank. Other approved panels, including locked Hunger, Fatigue and Consumables, remain unchanged. Local build/Wine inspection pending.

### 2026-10-08 — Core Health recovery channels horizontal

Explicit user correction supersedes the previous vertical recovery fader bank. In CoreHealthDashboard, all three independent recovery channels (passive healing, healing effects, low-HP recovery) use compact **horizontal** native source tracks in the existing three-column row, with Base text suppressed while reference ticks and native source values/reset behavior remain. Maximum HP and recovery-delay meters are unchanged. Removed vertical fader hit areas and updated panel height to 395 DIP. No other panels are affected. Local build/Wine visual verification pending.

### Medical Healing Output — interactive dosage panel, no preview (2026-10-08)

MedicalHealingRadar (legacy WPF control name) has a 390-DIP interactive direct-edit board. Top: `health.foodHealing` ON/OFF switch. The former standalone Food Restores Health row is collapsed using `IsMedicalHealingMember` and the existing card visibility contract, while `AllParameters` still supplies the real toggle to the integrated board. The medical aggregate-modified provider now includes the food Boolean and subscribes to `CurrentBoolean` changes.

Below: four direct source editor cards (Bandage, Medkit, Army Medkit and Scientific Medkit) in 2x2 layout, each showing current real HP, a relative healing percentage label, and exactly five clickable controls: minus / HALF / NORMAL / MAX / plus. Numeric HP changes accent yellow, static labels do not. The clicked actions change actual source values with native snapping, native range, and current-difficulty reference: HALF=0.5 reference, NORMAL=reference, MAX=native catalog maximum; plus/minus=one native tick. Keyboard arrow control and mouse right-click reset remain available. No separate read-only medical strength visualization, HP comparison bars, outcome simulation or preview is rendered. The food switch only changes the original food-healing Boolean; satiety and Weird Kettle are unaffected, and Scientific Medkit remains outside the separate Master medical penalty subset. Preserve the CFG writer, presets, other boards and separate Master parameters.

### 2026-10-08 — MedicalHealingRadar CS0136 compile correction

Resolved the C# CS0136 name-shadowing error in `OnKeyDown` by renaming the R-reset foreach variable from `p` to `medicalItem`, preserving all reset behavior and the separately declared selected parameter `p`. No UI, source mapping or editor behavior change. Fresh publish/Wine check pending.

### 2026-10-08 — Medical Healing UI correction: native horizontal sliders and tiny Food switch

The user rejected the five-step/button strip (-, HALF, NORMAL, MAX, +) and oversized Food toggle. That layout is **superseded**. Each of the four medical HP cards now has just its item label, live HP amount, one slim **horizontal** native-value draggable slider with a grey difficulty reference tick, and native endpoint labels; no step button presets, no second preview/comparison bar. Click and drag maps the real source parameter min/max with native snapping; mouse right-click resets one medicine, keyboard arrows change its native tick, and R resets the board. Modified HP values alone are accented. The Food Restores Health switch is now a small 52×23 DIP ON/OFF pill on the right of a 39-DIP header row; only the pill is clickable, not the entire large header. Food keeps its real CFG-backed Boolean, unchanged semantics and right-click reset. Overall MedicalHealingRadar board and XAML minimum height reduced from 390 to 304 DIP. Preserve the four native medicine parameters, presets and CFG writer, and all unrelated locked UI panels. Build/Wine review pending.

### 2026-10-08 — Final requested Medical Healing layout: four horizontal faders

User explicitly chose the simple alternative instead of another combined graph. Replace the 2x2 medical card grid with **four independent full-width horizontal fader lanes**, one each for Bandage, Medkit, Army Medkit and Scientific Medkit. Each lane contains a terse item name, its real HP value (yellow only if modified), a slim gold source-value rail/handle and an understated grey reference tick. No separate preview, graph, large boxed cards, preset buttons, prose, BASE strings or additional slider endpoints. A single compact Food Restores Health ON/OFF switch remains at the top. Preserve the native source parameters, snapping, pointer dragging, keyboard nudging, right-click/R reset, preset state and CFG writer. The horizontal rails span nearly the full board width; drag mapping uses the same geometry as rendering, not the earlier two-column mapping. MedicalHealingRadar measures 305 DIP; its XAML min-height matches. Other locked boards untouched. Local build/Wine verification pending.

### 2026-10-08 — Medical Healing compact 2×2 dosage layout (latest user decision)

Supersedes the earlier full-width four-lane Medical Healing design. Four independent native HP controls now occupy a compact, legible **2×2 grid**: Bandage / Medkit on the first row, Army Medkit / Scientific Medkit on the second. Each small medical cell presents a strong item label, prominent current HP readout (yellow only for modified values), a single native draggable horizontal HP fader, subtle five-part rail graduation for orientation, a grey selected-difficulty reference tick, and minimal actual native min/max markers. No extra comparison/preview bars, no preset buttons, no aggregate graph and no BASE prose. Hover/selection emphasize the directly editable rail, rather than introducing additional controls. Drag mapping is now derived from exactly the hit rectangle created during rendering, preserving accuracy across both columns and widths. A compact Food Restores Health ON/OFF pill remains at the top as the same real boolean. Native HP bounds/ticks, preset/CFG mapping, per-item right-click reset and keyboard editing remain unchanged. Medical control and XAML height set to 297 DIP. Other locked designs remain unchanged. User local build/Wine visual review pending.

### 2026-10-08 — Medical selection highlight and Bleeding Treatment copy refinement

Per explicit user request, Medical Healing's selected/hovered slider **does not acquire a yellow card outline, gold selection halo or thicker gold handle**. The normal active gold rail and gold numeric value only when modified remain; source interaction, keyboard focus and CFG behavior are unchanged. Bleeding Treatment no longer prints any `BASE` / `BASE PRESET` text, eliminates explanatory and reset footer prose, and shortens the live labels to treatment strength %, absolute `PTS`, and `BLEEDING REMOVED PER USE`. The reference markers remain visually present (subtle grey), and the read-only comparison, four native bleeding-removal tracks and actual source values stay intact. Pending local build/Wine review.

### Mutant Health — audited complete roster (2026-10-09)


### 2026-10-09 — Source-aware numeric-only highlighting in compound captions

**General design rule:** where gamer-facing labels combine dynamic CFG numbers with explanatory words/units, never color the entire caption yellow simply because one source differs from its reference. Use a reusable `DrawCenteredNumericChanges` text-rendering helper that takes the ordered numeric tokens' individual modified-from-reference flags. Only the digits of each modified numeric token are accented; other digits, `LOW/MEDIUM/SEVERE`, `AT`, `PTS`, `STAMINA RECOVERY`, delimiters, minus and percent symbols remain normal. Do not automatically highlight numbers in static scales, axis limits or labels without a parameter association. Applied now to Hunger State Ladder's three stage-preview readouts and its three bottom Hunger Survival Profile stage captions, with independent change flags for each stage's threshold and recovery loss. Never infer modification from a combined sentence-wide Boolean. Existing Hunger geometry, lock, hit areas and native CFG values are unchanged. This helper is the standard for other affected compound text when updating those renderers, rather than indiscriminately recoloring literals. Pending local build/Wine verification.

### 2026-10-09 — Unified source-aware numeric highlighting across value captions

User requested that **all dynamic CFG-value captions** follow the Hunger rule: label words, units, signs, `%`, `x`, `HP`, `PTS`, separators, `BASE` and unmodified/reference numbers remain in their original neutral text colors. Only the digits of a value that differs from the parameter's selected reference receive accent yellow. Source changes must be checked **per parameter**, never by painting an entire mixed sentence. Static axes, scale limits, section headers and explanatory text do not represent changed source values and are not highlighted. Implemented a reusable formatted-text source-number renderer in `AggregateVisualControl` and applied it to the common compact/horizontal track components, Hunger stage preview/footers, Master medical and penalty readouts, Bleeding Treatment, Player Weapons, Bleeding curve stage captions, and Mutant Health live value/HP readouts. Existing custom Consumables statistic lines already color independent numeric values; no geometry, native CFG values, or locked board layouts were changed. Other specialized renderer captions should follow the same established pattern when touched; they must not be blanket-colored or falsely presented as changed without a source comparison. Local build/Wine verification pending.

### 2026-10-09 — Changed numeric value highlights include adjacent gameplay notation

Clarification from user: **when a dynamic numeric value differs from its selected Vanilla/Base reference, color the whole compact numeric token yellow**, including any immediately attached leading `+`, `-` (hyphen or mathematical minus `−`) and trailing `%`, `x` or `×`. Examples: `+20%`, `-33%`, `2x`, `1.5×`; keep `HP`, `PTS`, `RAD`, `STAMINA RECOVERY`, other words, separators and all unchanged/reference tokens in their normal color. This supersedes the earlier digits-only rule. Updated shared numeric-token regex renderers in AggregateVisualControl (Hunger captions and stage labels, compact/value tracks, Consumables readouts and other mapped usage), BleedingCurveControl and MutantHealthRadar. Compare each value with **its own** reference; no blanket line-wide gold coloring. No CFG source or layout changes. Compile/Wine validation pending.

### 2026-10-09 — Your Weapons 0.25× increments

The three existing Your Weapons source sliders — Base Hit Damage (`combat.playerWeaponDamage`), Headshot Multiplier (`combat.playerHeadshotMultiplier`) and Jam Frequency (`combat.weaponJamming`) — now have a native editor snap/tick of **0.25×** instead of 0.01×. Original min/max, CFG targets, reference markers and reset behavior are unchanged. This is a user-requested tuning precision change, not a layout redesign. Local compilation and Wine verification pending.

### 2026-10-09 — Combat numeric multiplier steps: 0.10x except Your Weapons


### 2026-10-09 — Mutant Health 0.05× step restored

User explicitly reverted the recent Combat-wide 0.10× step **only for all 14 Mutant Health faders**. Their catalog sliders again use **0.05× increments** with original 0.25× minimum and 2× maximum. Native drag and keyboard adjustments read the catalog tick dynamically; the existing 1.00×-centered snap grid supports the full 0.25×–2× range in 0.05× increments. Other Combat multiplier controls retain 0.10×; the three Your Weapons controls retain 0.25×. No changes to layout, CFG mappings, presets, or gameplay values. Local build/Wine verification pending.

### 2026-10-09 — Footer removal and numeric emphasis refinement


### 2026-10-09 — Mutant Combat wording cleanup


### 2026-10-09 — Mutant Combat label implementation verified

The active `MutantCombatPressure` source control's `FirstLabel` is **DAMAGE FROM MUTANTS**, matching the previously authorized Mutant Combat wording contract. Only the displayed caption changed; `combat.mutantDamage`, slider geometry, ranges, editing, and reset semantics are unchanged.


### 2026-10-09 — Mutant Health subtitle removed

The Mutant Health card displays only its centered **MUTANT HEALTH** title: remove the `live MaxHP + direct multiplier` subtitle directly beneath it. Preserve the 14 editable faders, positions, source parameters, HP readouts, ranges and reset interactions; no gameplay change.


### 2026-10-09 — Mutant Health lower bound 0.05×

All fourteen Mutant Health multiplier controls now range from **0.05× to 2.00×**, with the existing **0.05× step**, 1.00× vanilla reference, and unchanged CFG mappings. The catalog slider minimum, runtime lower label and drag/keyboard bounds must agree; 0.25× is no longer the minimum. Existing values remain unchanged unless outside the new range.


### 2026-10-09 — Mutant Health two-row spacing

The seven-fader top row and seven-fader bottom row have a subtle **12-DIP vertical gap** instead of a 1-DIP gap. This changes only the second row's Y placement; individual fader height, width, order, hit targets, slider range/step, and outer card height stay unchanged.


### 2026-10-09 — Fatigue Combat Profile source-aware numeric emphasis and footer removal

The three stage captions (LOW, MEDIUM, SEVERE) are source-aware composite labels: fatigue-point threshold, aim penalty and (for MEDIUM/SEVERE) reload penalty each show the shared numeric-only gold emphasis and +1.2 DIP numeric size **only if that specific value differs from its selected Base reference**. Attached signs and % symbols follow their number; unchanged numbers, stage names and descriptive words stay neutral. The lower static legend (`GOLD = SLOWER AIM | WHITE = SLOWER RELOAD | HIGHER % = LONGER ACTION`) is removed. The X/Y axis scales, original aim/reload line colors, hit targets, drag geometry, source mappings and effect values are unchanged.


### 2026-10-09 — Bleeding System difficulty baseline markers

The **Bleeding Strength** slider displays labeled grey ticks at its actual vanilla values: **N** at **0.25×**, **S/V** at **1.00×** (shared by Stalker and Veteran), and **M** at **1.50×**. Labels are drawn below the rail instead of the min/max captions to avoid overlaps in the compact card. These correspond to `ParameterViewModel.VanillaMarkers`, not manufactured levels. **Natural Recovery** and all Bleeding Damage Profile stages have shared `All` references, so they do not receive separate per-difficulty labels. Existing active handles, drag hit boxes, controls, values and reset-to-base behavior remain unchanged.


### 2026-10-09 — Stamina Core and Movement Limits unified

The first Stamina card is **STAMINA & MOVEMENT** and combines four independent full-width horizontal sliders: **Stamina Capacity**, **Base Recovery Rate**, **Maximum Vault Height**, **Maximum Carry Weight**. The old separate Movement Limits card is hidden through shared `StaminaCore` aggregate membership and the original `stamina.maxSP` anchor remains first in the Stamina tab. Vault-height landmark labels (WAIST/EYES etc.) keep their exact values and clickable reset-to-landmark behavior. No subtitle or bottom explanatory footer. Numeric current/Base readouts use the common source-aware gold-only modified-number typography, with units and static words neutral. The existing four CFG bindings, reference markers, native bounds, edits, drag/right-click behavior, and preset serialization remain independent and unchanged.


### 2026-10-09 — Vault-height landmarks use body references only

In **Stamina & Movement → Maximum Vault Height**, show only authored body-reference labels (for example **WAIST**, **EYES**, **ABOVE EYES**) beneath the rail. Do **not** append raw Unreal-unit numbers or `uu` to those labels. Landmark positions and clickable snap targets retain the original source values; only the visible label text is simplified. The retired PhysicalLimits renderer follows the same caption rule for consistency.


### 2026-10-09 — Amok DLC1 boss mapping verification gate

Amok is excluded from the current fourteen Mutant Health faders. Do not invent a MaxHP override or add a UI channel until the DLC1 boss prototype, health path and three-phase/weak-point mechanics are verified against original CFG and runtime. See docs/combat/MUTANT-HEALTH-AUDIT.md. Existing 2 × 7 layout and gameplay remain unchanged.


### 2026-10-09 — Medical Healing combined card

Medical Healing uses one 400-DIP board: top row has the editable Bandage Healing horizontal rail left and Food Healing checkbox right; below, an interactive three-column shared 0–200 HP graph compares Medkit, Army Medkit and Scientific Medkit. Each bar is draggable vertically, with a small grey line at that item's actual vanilla reference (70/85/100 HP respectively). Current numeric HP values turn yellow and grow by 1.2 DIP only if changed from the selected Base preset; static HP and names remain neutral. The Bandage readout uses the same changed-numeric-only rule. No bottom explanatory text, duplicated per-medkit sliders or extra subtitle. Five original CFG-backed parameters, references, native discrete 5 HP steps, and reset interactions remain preserved. No game values are modified by this layout change.


### 2026-10-09 — Bleeding Treatment compact shared comparison

The Bleeding Treatment card is now 407 DIP tall. Top: a full-width editable Bandage bleeding-removal slider. Below: one interactive three-column chart for Medkit, Army Medkit, and Scientific Medkit on the same 0–70 bleeding-points display axis. Vanilla grey reference ticks are specific to each source (15, 35 and 25 pts), rather than normalized to 100%; the shared chart shows their real relative bleeding removal. Each column edits its original native CFG parameter with existing 5-point snapping and its own legal bounds. Only numeric values changed from Base turn gold and grow slightly, including associated +/-/%/x when present. No redundant preview, slider duplicates, explanatory footer or fabricated healing/HP units; this card is about bleeding removal, not health restored. Existing bandage and medkit CFG semantics remain unchanged.


### 2026-10-09 — Bandage joins the Bleeding Treatment chart

Bleeding Treatment now uses one interactive four-column chart for Bandage, Medkit, Army Medkit, and Scientific Medkit. A shared 0–200 bleeding-points scale compares actual values; each column has a grey vanilla/Base tick (100, 15, 35, 25 respectively), independently editable underlying CFG value, original legal range, and 5-point snapping. Remove the standalone Bandage slider, explanatory footer and duplicate preview. Numeric values follow changed-only yellow/enlarged styling; all other text stays neutral. Board height: 376 DIP.


### 2026-10-09 — Factory presets: role-first balancing



### 2026-10-09 — Three additional factory role profiles

Add Mercenary, Wanderer and Outcast to the shipped Presets list (ten total). These are preset-data additions only: no new slider, UI card, difficulty mode or input behavior. All numeric changes remain subject to the existing yellow-only-when-modified number rule; baseline references are Veteran, Stalker and Veteran, respectively. See docs/FACTORY-PRESETS.md for authored playstyles.


### 2026-10-09 — Factory preset embedding fix

The three new JSON preset files (Mercenary, Wanderer, Outcast) must be explicitly included in `TrueCustomDifficulty.csproj` as embedded resources with `TrueCustomDifficulty.Presets.<Name>.json` logical names. `PresetDirectoryService.WriteEmbedded()` uses those exact manifest names during first-run factory seeding; a file present in the repository but absent from the embedded manifest causes startup failure. All ten factory JSON resources now have explicit entries. No gameplay parameters or UI layout changed.


### 2026-10-09 — Alphabetical profiles and two new roles

Twelve factory presets are ordered alphabetically, adding full 201-value Field Medic (Stalker Base) and Smuggler (Veteran Base) roles. Both are bundled as explicit .NET embedded resources and seeded on first run only when missing. UI and CFG editing rules, including yellow-only-changed-numbers, are unchanged. See docs/FACTORY-PRESETS.md.


### 2026-10-09 — A-Life factory preset depth

All twelve shipped factory presets now include the four human Director group size values and fourteen species-specific mutant Director group size values (219 entries total). The hidden generic mutant scaler remains excluded. Profiles preserve existing visual group radar controls and yellow-number-on-change behavior; A-Life Director group sizes are not conflated with lair population, encounter cadence or respawn. See docs/FACTORY-PRESETS.md.


### 2026-10-09 — Health tab compact boards

**Core Health** uses a compact two-column, three-row layout (302 DIP): Max Health, Recovery Delay, Passive Healing, Healing Effects and Low-HP Recovery. All five original CFG-backed native-range sliders remain editable, with subdued vanilla tick marks. Remove the old giant full-width HP/recovery-delay lanes, their min/max captions and redundant recovery heading. **Radiation Treatment** uses two side-by-side native-range sliders (Scientific Medkit and Anti-Rad) in a 149-DIP card, with no subtitle/footer. Preserve source values and changed-numeric-only gold highlight, neutral label/unit text, slider drag and resets. No catalog or gameplay values changed.


### 2026-10-09 — Compact Stamina & Movement

Unified Stamina & Movement is a 259-DIP two-column/two-row board: Stamina Capacity and Base Recovery on top, Maximum Vault Height and Maximum Carry Weight below. No repeated Base values in text: native horizontal sliders retain a grey vanilla/Base reference tick and modified numeric tokens alone turn gold and slightly larger. Vault retains compact, clickable body-height landmarks (WAIST / EYES / ABOVE EYES); no numeric UU landmark captions. All four authored catalog vanilla values are identical across difficulty presets (100 stamina, 5 regeneration, 130 vault height, 80 carry capacity), so do not invent or display per-difficulty differences. This is layout-only; native CFG values and sliders' independent reset/edit behavior do not change.


### 2026-10-09 — Vault landmark alignment correction

Within the two-column Stamina & Movement card, WAIST / EYES / ABOVE EYES captions must be positioned by measuring actual glyph width and centering on their respective track marker X positions. Clamp labels inside the card only at its edges (especially ABOVE EYES); hit targets follow the visible caption bounds. Never left-align caption glyphs inside a fixed-width box, as this visually misaligns labels and ticks. Preserve body-part-only captions, slider values and no redundant explanatory text.


### 2026-10-09 — Radiation Treatment binding fix

Scientific Medkit (`health.ecoMedkitAntirad`) and Anti-Rad (`health.antiRadRadiation`) are not individually exposed catalog rows. Both must be included in `MainViewModel`'s always-instantiated composite parameter ID set; otherwise `AllParameters` omits them and Radiation Treatment renders `CFG PARAMETER UNAVAILABLE`. Maintain both live backing VMs even when only one aggregate anchor is visible. The existing side-by-side 149-DIP layout, raw CFG semantics, vanilla ticks, independent interaction and modified-number highlighting remain unchanged.


### 2026-10-09 — Radiation Treatment delayed binding recovery

The compact Radiation Treatment board requires live `health.ecoMedkitAntirad` and `health.antiRadRadiation` VMs. AggregateVisualControl now rebinds on WPF Loaded and resolves a missing family member from the bound `Parameters` collection on demand; it caches and subscribes to the actual source VM only if that ID belongs to the active family. This addresses template/Window-relative binding timing without inventing CFG values or substituting fallback placeholders. Verify Scientific Medkit and Anti-Rad render editable values after fresh publish. If unavailable persists, inspect runtime binding diagnostics; do not claim gameplay verified.


### 2026-10-09 — Stamina Usage wording and clean presentation

Rename the Action Costs radar panel title from **STAMINA PRESSURE** to **STAMINA USAGE**. Keep the six independent movement/melee costs, aiming recovery control, sprint lock, low-stamina recovery threshold, restart delay, recovery boost and boost duration. Omit the explanatory panel subtitle, repeated gold/Base legend, 'continuous stamina-regeneration slowdown', 'absolute stamina values' and duplicated percentages beside direct STAMINA costs. Static action labels remain neutral; modified numeric values alone use the gold highlight; vanilla reference ticks stay visible on tracks. Bring rows closer together and size the board at 393 DIP, without changing backing source values, reference baselines or interaction mappings.


### 2026-10-09 — Aim stamina terminology

In Stamina Usage, display **AIM REGEN SLOWDOWN** instead of `AIMING RECOVERY PENALTY`. This names the gameplay effect precisely: aiming slows stamina regeneration, rather than directly spending stamina. Keep the original CFG setting, percent readout, reference tick, and modified-value coloring.


### 2026-10-09 — Cross-panel Stamina Usage visual consistency pass

Adopt Stamina Usage text economy for specialized slider dashboards without replacing meaning-bearing diagrams: short titles, no generic explanatory subtitle, no duplicated Base-vs-current prose where grey source ticks already show the reference, neutral static labels, and gold numeric readouts only when their parameter differs from its Base. Applied to Anomaly Damage, Human Group Size, Item Value Layers, Mutant Part Drops, Mutant Group Size, Stash Ammo, World Loot Depletion and Mutant Special Ability controls; removed redundant generic subtitles in aggregate editors. Preserve native control maps, original interactive charts, hit targets, baseline semantics and CFG values. Further per-panel geometry tuning must be tested in Wine; do not assume every specialized slider can be replaced by an ordinary horizontal track.


### 2026-10-09 — Specialized slider geometry pass (Stamina Usage alignment)

Retain original interactive ranges, native CFG backing IDs, vanilla/base ticks and panel-specific charts. Across Anomaly Damage, Mutant Part Drops, Stash Ammo, Human Group Size, Mutant Group Size, Item Value Layers and World Loot Depletion, use compact horizontal tracks with consistent approximately 10–12 DIP rails, 10 DIP side padding where applicable, neutral static names, and right-aligned current values that turn gold only when modified from Base. Remove duplicated conversion percentages on Anomaly Damage where the source value already labels the rail; show one chance percentage rather than repeating expected rolls in Mutant Drops. Stash Ammo keeps distinct sample-stack values alongside its shortened native slider, with no redundant tier subtitle. Human and Mutant Group Size preserve authored effective-cap references and species/rank breakdowns. World Loot preserves base/DLC1 population estimates and removal semantics. Do not flatten specialized radar/fader interactions into ordinary sliders; further per-panel geometry changes require local Wine visual verification. No source CFG values, preset values, or mappings changed.


### 2026-10-09 — Shared hover feedback alignment

Interactive hover styling is standardized across the Stamina Usage slider rail/handle controls, shared aggregate horizontal-track cards, aggregate toggle pills and specialized horizontal-row radar panels (anomaly damage, mutant drops, mutant group sizes, world loot, human squad caps, stash ammo and item prices). Hover uses subtle gold/Accent tinted card surface and/or name accent, with consistent stronger interactive handle outline; current numeric value stays gold **only** when modified from the selected Base Preset. Keep hovered styles transient and independent of value changes; keep clickable target geometry, keyboard and right-click reset behavior unchanged. Non-interactive explanations remain neutral. The existing specialized curved plots and vertical faders retain their interaction-specific hover and must not gain rectangular fake buttons. Local Windows/Wine visual testing remains required.


### 2026-10-09 — Hover target-only rule (user-approved correction)

For **all sliders**, hovering must not turn the whole card, track label, helper text or value text gold. Only the interactive slider **handle/control point** receives hover glow/outline. Current numeric text becomes gold only for an actual change from the selected Base Preset, never due solely to hover or selection. Specifically, the three bottom Stamina Usage mini-sliders keep their labels neutral while hovering; Radiation Treatment's two horizontal cards keep neutral panel/labels but their handles visibly respond to hover. Standard aggregate tracks, world-loot, anomaly, stash-ammo, mutant-drop, economy and A-Life slider row cards must not tint their entire surface gold on hover. Standalone toggle/buttons remain buttons and may retain their normal surface-hover feedback. Do not alter CFG mappings, native slider ranges, baseline markers or input hit targets.


### 2026-10-09 — Anomaly hover syntax correction

The Anomaly Damage row fill must use a syntactically valid two-branch conditional (`selected ? accent-tinted : neutral panel`). A prior hover-only cleanup accidentally left a third `:` branch and broke compilation (CS1003, lines 182–183); this has been corrected without changing slider targets, source CFG parameters, reset behavior or the handle-only hover policy.


### 2026-10-09 — Mutant Health grouped horizontal redesign

Mutant Health now uses the approved Stamina Usage presentation: fourteen independent, alphabetically ordered species multipliers in **two columns of seven compact horizontal cards** (58 DIP each, 65 DIP row pitch, 12 DIP column gap) within a 526-DIP board. Each card shows one neutral species label, current multiplier in a compact top-right value, small calculated HP readout and one editable horizontal rail. The source/base tick stays grey; only a modified multiplier turns gold (+1.2 DIP), and hover glow belongs **only to the handle**, not the entire card or its text. Mouse drag mapping is now horizontal, and original source IDs, exact 0.05x lower limits, slider tick snapping anchored at 1.00x, keyboard input, per-species right-click reset, group R reset and source CFG mappings remain intact. No large vertical faders or redundant explanatory text.

### 2026-10-09 — Mutant Health compact row value alignment

User-approved change for the fourteen grouped horizontal Mutant Health cards: display the neutral mutant name on the left, the editable source multiplier centered horizontally in the card's top row, and the derived actual HP right-aligned in that same top row. Compare both dynamic values to the selected Base reference using the source parameter's modification state. When modified, the complete multiplier token (including x) and **only the numeric HP amount** turn accent yellow and increase by 1.2 DIP; the HP unit, mutant label, card background and slider remain neutral. Keep the two-column/seven-row Stamina-style layout, horizontal rail, handle-only hover glow, 0.05x–2.00x range, 0.05x editing step, reference ticks, original CFG mappings and reset behavior. No extra subtitle/footer or UI family redesign.

### Economy Trading — compact direct editing (2026-10-09)

The four source-bound trading editors are displayed as a two-column/two-row bank of horizontal cards when available width is at least 672 DIP, falling back to one column without squeezing labels. Their independent semantics are: player selling multiplier (`economy.buyCondition`), player buying multiplier (`economy.sellCondition`), minimum accepted gear durability (`economy.traderMinBuyCondition`), and zero-durability retained item value (`economy.itemValueFloor`). The first pair displays x multipliers; the second pair percentages. Every card uses Stamina-style neutral labels, current numeric gold only when source-modified, a gold circular active handle, grey Base tick, native endpoints, and direct horizontal editing. Original right-click reset and keyboard handling are retained. This supersedes the former long-form Trading Flow diagram and four stacked controls, **not** the remaining Economy visual families.

### 2026-10-09 — Economy reputation repair compact controls

User-authorized Economy redesign: replace the former read-only repair reputation curve plus four long source sliders with a compact two-column/two-row group of four **independently editable, horizontal Stamina-style cards** (single-column fallback below 672 DIP). The cards are FRIENDLY, NEUTRAL, DISLIKED and HOSTILE, preserving their original `economy.repairFriend`, `economy.repairNeutral`, `economy.repairDisaffection`, `economy.repairEnemy` source bindings. Show the current multiplier with neutral-at-Base/yellow-and-1.2-DIP-larger-when-modified formatting, a neutral one-line surcharge/discount cue compared with 1x, grey selected-Base marker, separate subtle 1x mark, original endpoint bounds and circular handle. Hover must highlight the handle only. Keep original direct drag, selected-slider keyboard edits and resets. The global linked constraint continues to enforce actual source-value ordering FRIENDLY <= NEUTRAL <= DISLIKED <= HOSTILE with priority given to the actively moved slider. No CFG writer/preset changes; 300 DIP wide and 526 DIP narrow board heights. This replaces **RepairCurve only**; the other Economy sections keep their recorded layout until individually converted.

### 2026-10-09 — Global concise-control rule (user-authorized)

Apply across all tabs and all reusable visual-control families: remove redundant instructional footer legends (gold=current, grey=Base, right-click/R reset), duplicate explicit Base reference prose when a reference tick already communicates the same information, and explanatory captions that do not add gameplay meaning. Retain unique game-mechanic explanations, real units, essential source semantics, value labels, state-dependent warnings, accessibility through tooltips, and native reference ticks. Preserve the existing visual family shape, draggable handles, source bindings, keyboard interactions, reset, preset persistence and CFG output. Render modified source numbers gold and +1.2 DIP larger only when genuinely different from the selected vanilla reference; all static text remains neutral. Do not globally strip meaningful subtitles/axis labels or change unrelated locked geometry to fill the vacated space without a specific redesign approval. First implementation pass removes repeated footers and Base prose from shared AggregateVisualControl families, including mixer, explosion, NPC equipment, world loot and toggle-led dashboards. This is a progressive cleanup contract; other dedicated custom renderers must be audited individually rather than assumed to have been changed.

### 2026-10-09 — Global compact-text cleanup: dedicated visual families


### 2026-10-09 — Trading source-card anatomy (current)

`TradingDashboard` now invokes the identical 80-DIP `DrawEconomyCard` renderer used by `CouponFlow`. Its original four sliders remain independently editable on a compact 2x2 grid, with one-column fallback, 94-DIP row pitch, 12-DIP inter-card gap, neutral labels/limits and one right-aligned live source value per card. The two transaction-direction scalers have `x` units; accepted-gear condition and broken-item retained value use `%` units (value * 100). Redundant explanatory rows were removed; the direction remains explicit in YOU SELL / YOU BUY labels. Hover is handle-only, reference markers are unobtrusive, and current numbers become gold only when source-modified. The new board measurement is 248 DIP (wide) or 436 DIP (narrow). The older Trading descriptions using 106-DIP cards, long meaning rows, or 300-/536-DIP board heights are superseded. Coupon cards are unchanged and remain the common Stamina Usage layout reference. No change to native CFG semantics, values, stepping, reset or presets; Wine check pending.


### Economy — six complete compact source-bound boards (2026-10-09)

This entry **supersedes** the historical Trading Flow/Repair Curve diagrams and the former Services/Trader Stock vertical-mixer examples in this document. The earlier sections remain as development history; the current source renderer contracts below are authoritative alongside `docs/UI-DESIGN-LOCK.md`:

| Board | Source VMs (all independent) | Layout |
| --- | --- | --- |
| `CouponFlow` | `startingMoney`, `mainQuestReward`, `sideQuestReward` (economy namespace) | 3 cards, two columns then one centered; one column at narrow widths |
| `TradingDashboard` | `buyCondition`, `sellCondition`, `traderMinBuyCondition`, `itemValueFloor` | Existing compact four-card layout |
| `TraderStockBoard` | `traderAmmoStock`, `medicStock` | 2 compact horizontal cards |
| `ItemPriceScalersRadar` | `consumableCost`, `ammoCost`, `armorCost`, `weaponCost`, `artifactCost`, `mutantPartValue` | 2×3 compact horizontal source cards |
| `ServiceCostsBoard` | `fastTravelCost`, `upgradeCost`, `repairCostBase` | 3 compact horizontal cards, 2+1 centered |
| `RepairCurve` | `repairFriend`, `repairNeutral`, `repairDisaffection`, `repairEnemy` | Existing four-card horizontal layout, real CFG-value linked ordering |

All IDs above have prefix `economy.`. There are **22** source-editable Economy values. `economy.repairDifficultyCost` stays audit-only and nonvisible. Service price values are not collapsed into reputation price, trader payout formulae are not invented, starting coupons affect only new-game initialization, and Mutant Parts retains its actual per-item `Cost` scaling.

The reusable `DrawEconomyCard` grammar and Item Value Layers renderer preserve one true numeric value, native endpoints and steps, grey Base tick, gold handle and handle-only hover glow. Only the number changed from selected Base is accent-colored and +1.2 DIP larger. No Base prose, bottom legend or long footnote is rendered. Right-side parameter rationale remains available for fuller technical context. These are source-value editors, not fake previews.

### 2026-10-09 — Economy latest UI grammar: bounded cards and repair handles

This **supersedes** the earlier Economy examples that depict overly long horizontal cards, 106/104-DIP Trading/Repair editors, 300/536/526-DIP Trading/Repair boards or redundant reputation surcharge text.

- **CouponFlow** (3), **TradingDashboard** (4), **TraderStockBoard** (2), **ServiceCostsBoard** (3) and **RepairCurve** (4) use the **same real source editor** `AggregateVisualControl.DrawEconomyCard`, with 80-DIP cards, 94-DIP row pitch, title left/current editable value right, gold track/handle and muted min/max and reference tick. Hover shows the exact common `ControlHoverGlow` halo **on the handle alone**, never gold card backgrounds/text. Current numeric glyphs and attached `x`/`%` go gold and +1.2 DIP only if source differs from reference. Title width is based on the measured live number, clipped to one line.
- **Internal card width max = 370 DIP** with two columns at editor width >=672 DIP, **440 DIP** with one column below that. The complete cards are centered inside their respective full-width top-level section. Columns have 12-DIP spacing, short final Coupon/Service rows have centered cards. Board height is calculated with the real row count: one row 154 DIP, two rows 248 DIP, three rows 342 DIP, four rows 436 DIP. All source hit rectangles and slider tracks follow the centered cards.
- **RepairCurve** retains distinct FRIENDLY/NEUTRAL/DISLIKED/HOSTILE sliders and the global source-value ordering/cascade. It now uses the shared compact 248-/436-DIP bank without the redundant per-row surcharge/discount caption. Its subtle extra dashed 1x tick indicates **no reputation modifier** only when separate from the grey selected-reference tick; it does not change the reference or represent a completed repair-cost calculation.
- **ItemPriceScalersRadar** keeps six independent 0–2x item-category multipliers, including independently sourced mutant-part `Cost`; its 78-DIP cards remain in a 2×3 grid, 90-DIP pitch, 326-DIP board, and are capped at **370 DIP** per card and centered together. Labels reserve measured live-value width and ellipsize without overlapping the number. The existing global handle-only glow, native ticks, hit targets, keyboard/drag and reset behavior remain.
- Trader Stock is **supply multiplier**, not an invented visible item count; Guides/Upgrades are `x` and repair base price uses the genuine source `%`; Buying/Selling retain direction-specific `x` values, while the condition gate and broken value use genuine `%`. Starting Coupons remain raw coupons, advancing in 10-coupon ticks. No other source, CFG-writer or preset behavior changes.

### Economy QA requirements

At full and minimum 16:9 window sizes, verify that all 22 source controls appear once, within their intended six boards, with no missing parameter placeholders. Confirm drag and keyboard steps preserve the native slider limits, coupon amounts snap to 10, Trader/Medic stock snaps to 0.25x, single-source right-click reset, R reset-all per family, source-modified highlighting, correct selected-difficulty reference ticks and preset-save round trip. Build and Wine visual acceptance is still pending.

### 2026-10-09 — Global Stamina Usage slider anatomy and neutral references (latest user-approved rule)

**This entry supersedes conflicting older slider-value positions and any requirement to visually emphasize Vanilla/Base values across ALL tabs.** For every ordinary horizontally editable source slider, use one coherent, non-overlapping top line: **source name on the left, editable CURRENT value right-aligned** (shared card left/right padding and reserved space so the label cannot run beneath the current value); place the continuous interactive rail directly below that line, and display any native min/max labels underneath the rail in the same neutral small typography. Do not alternate between left-justified current values on the next line, right-justified current values in the same family, or side-by-side current/Base figures. When a separate preview/semantic graph needs read-only numeric results, keep those unambiguously labeled as derived results rather than a second slider value.

Current source numbers remain text-colored at the selected reference and turn gold **only after a real source deviation**; modified current numbers grow by +1.2 DIP while all units, bounds, captions and explanatory text stay neutral. The interactive rail/handle can retain its gold affordance, but on hover only the **handle** glows. Never color a full card or the displayed value merely because the mouse hovers. **Vanilla/Base references are not highlighted**: retain a thin, unobtrusive grey tick for source comparison and native snapping/reset where already supported; where standard `VanillaMarkerBar` displays clickable reference labels, keep the labels/dots muted even during hover. Do not place gold/white duplicate Base numbers or instructive legends in card headers or footers.

The reusable `AggregateVisualControl.DrawHorizontalTrackCard` and `DrawCompactTrack` now follow this exact hierarchy. This affects shared health, stamina, fatigue, survival, loot, equipment and economy layouts without changing source bindings or hit-target semantics. Two-axis profiles keep their currently rendered independent value labels; the unused `DrawDualParameterHeading` helper has been retired. Existing Trading, Reputation Repair, Coupon, Service, Stock and Item Value cards already place the live value on the right. The compact vertical mixers, native semantic curves, separate multi-axis controls and Mutant Health's previously approved **species left / multiplier centered / actual HP right** remain differentiated where the meaningful control structure requires it; their **reference readouts still stay muted**, and vertical mixer editable numbers are no longer yellow at Base. Dedicated Action Costs, Medical Healing, Special Ability, Human/Mutant group, Anomaly Damage, Mutant Drops and World Loot horizontal rows use the same changed-number emphasis rule.

This is a visual presentation change, not a global rescale: preserve sliders' native min/max, source/CFG stepping and mapping, actual Base reference values, value-based cascades, right-click/R reset, selected-parameter rationale, preset round trips and writer output. Do not substitute a universal 1x or mask Base values in internal calculations. Local publish and Wine inspection are required to verify text widths and min-width layouts; do not claim they passed without running them.

### 2026-10-09 — One universal hover glow across every interactive control

**User-approved global visual change; supersedes all earlier per-family hover halo sizes, opacities, double-rings, whole-card hover backgrounds and selection-only glow.** All hand-drawn editor handles use the single helper `Controls/ControlHoverGlow.cs` with **halo radius 15 DIP / opacity 0.17** and **outline ring radius 11 DIP / opacity 0.67 / 1.6-DIP stroke**, drawn using the existing gold AccentBrush. Hover state alone enables it. Selected/focused/modified-but-not-hovered controls do not manufacture this glow.

- Shared aggregate renderers determine the current editable handle position from the actual source mapping and show the halo **only on the hovered active hit target**. Combined graph rings reuse the same helper at their actual drawn point. Toggles receive the same indicator-sized halo, not a glowing entire panel. Hovering a Base/Vanilla reference tick, selection-only area, static preview or noninteractive legend does not glow or edit values.
- Ordinary WPF controls use `UniversalHoverGlowEffect` in `App.xaml`, matching gold, radius 15 and opacity 0.67 with zero shadow depth. The same resource drives Button/PrimaryButton/window buttons, preset ComboBoxes and their options, TabItem, TextBox, CheckBox switch **thumb**, native Slider **thumb** and wheel-editable value box. On slider mouseover the track, label and current numeric text stay neutral; only the thumb gets hover effect. The ordinary parameter-card background must not change because a mouse is merely over the card.
- Disabled controls remain non-editable and do not receive active handle halos. Preserve focus styling, keyboard/touch/mouse behavior, native snapping, preset reset, CFG and value-reference calculations. Handle-only hover is strictly visual; no new gameplay parameter or hit surface.

The canonical drawing parameters are deliberately fixed in one class and the WPF equivalent is a single named effect resource. Do not introduce another custom blur, radius, selector-opacity or full-card hover wash in later UI work without an explicit user-approved change. Local publish + Wine acceptance is still required.

### Hunger Survival Profile — fixed stage caption clearance (2026-10-09)

**Current authoritative override** to the 2026-10-08 one-line stage-footer notes: real Wine view showed long `MEDIUM AT N PTS | -N% STAMINA RECOVERY` and `SEVERE AT N PTS | -N% STAMINA RECOVERY` sentences truncated in three narrow footer columns. Keep the profile's plotting/interactive geometry and aligned read-only preview, but switch to separate short centered footer lines within three fixed plot-aligned columns:

| Stage | Line 1 | Line 2 | Line 3 |
| --- | --- | --- | --- |
| LOW | LOW | AT N PTS | — |
| MEDIUM | MEDIUM | AT N PTS | -N% RECOVERY |
| SEVERE | SEVERE | AT N PTS | -N% RECOVERY |

The editable threshold and penalty numbers color independently and grow +1.2 DIP **only if source-modified**. The chart Y-axis already defines the meaning of RECOVERY. Footer begins at frame offset +269 DIP, below X-tick text; stage names start +270, threshold centers +296, penalty centers +316. Stage zones are plot-aligned thirds and clipped only as a safety boundary, not to hide long text. Increase the chart frame from 294 to 344 DIP, using the same `HungerProfileHeight` constant in renderer and measured height `CompactHungerHeight` so WPF scroll layout reserves sufficient space. Redundant drag-help subtitle is removed. The 0–100 axes, horizontal alignment, handles, native parameter bounds, reference ghosts, hover glow and cfg writer are unchanged.

### 2026-10-09 — Universal minimal checkbox design (explicit approval; latest rule)

**Supersedes the earlier WPF pill switch, per-panel checkbox shapes, ON/OFF status-lane pills and the 2026-10-09 global hover-halo requirement specifically for boolean checkboxes.** Across all tabs, every ordinary boolean input renders as the same compact **20 × 20 DIP square**, 3-DIP corner radius, 1-DIP neutral border and dark `PanelAltBrush` face. The checked state is communicated **only by the gold checkmark** (two rounded 2.2-DIP strokes), not by a yellow card, yellow text, yellow track, extra ON/OFF caption or a glowing outline. The unchecked state has an empty square. Static control names remain neutral and adjacent to the box; long names fit in the remaining width without overlapping it.

**Hover policy for boolean controls only:** a slightly lighter neutral border on the square itself (`RadarMutedTextBrush`), no drop shadow, no halo, no animation, no changed font or card background. No ON/OFF label highlighting. Keyboard focus and checked state remain distinct from hover; disabled checkboxes are not editable. The broader universal `ControlHoverGlow` continues to govern sliders and graph handles; **checkboxes are deliberately exempt**.

**Single implementation contract:** WPF's global `CheckBox` template in `App.xaml` and the drawn `BooleanCheckboxChrome.Draw` in `Controls/BooleanCheckboxChrome.cs` share exactly the same size, corner radius, border, stroke, color and hover behavior. `AggregateVisualControl.DrawTogglePill` uses this chrome for all toggle-led panels (World Loot Layout, bundle toggles, healing/radiation/fatigue, starvation, equipment mechanics); `MedicalHealingRadar` uses it for Food Healing. No old slider-style toggle halo overlay may activate for `HitKind.Toggle`. Regular WPF parameter checkbox rows keep one label at left and the same square at right, without repeating ON/OFF.

**Nonvisual behavior unchanged:** each boolean retains its real `ParameterViewModel.CurrentBoolean`, enabled state, existing clickable row/target, click/Space/keyboard selection, right-click reference reset, visual-family R reset, preset persistence, source catalog and CFG writing. The Food Healing card remains clickable in its existing hit area, but only hovering the 20-DIP checkbox brightens its border. No changes to sliders, graphs, native step limits or gameplay values. Inspect the WPF template and draw-based panels under Wine; source/UI geometry checks are not a substitute for a runtime build.

### Health panel font scale — Core Health and Medical Healing (2026-10-09)

**Current presentation override for these two panels only:** Core Health and Medical Healing share `HealthTypography` values of 12.5-DIP panel titles, 11.4-DIP bold control labels, 12.8-DIP live current/HP figures, and 10.4-DIP neutral scale/endpoints. Edited numeric readouts grow by the existing +1.2 DIP to 14.0 DIP with gold numeric highlighting. The `MEDKIT HEALING` section label is 11.4 DIP; `HP RESTORED` and numeric chart Y ticks are 10.4 DIP. Medkit labels also use 11.4 DIP. Earlier 8.4-DIP graph ticks and 9.0-DIP health-card endpoints are superseded; these sizes are not to be used in these two health panels.

The reusable `AggregateVisualControl.DrawHorizontalTrackCard` receives `healthTypography: true` only from `DrawCoreHealthDashboard`. It measures the current output's actual width to reserve space for the source name without truncation at smaller layouts. Other consumers of the same helper preserve their earlier font scale and appearance. No changed position, native control count (Core Health five; Medical Healing Bandage/three medkits/Food checkbox), graphics, reference behavior, focus, keyboard or mouse input is authorized. Use the shared `HealthTypography.cs` values rather than reintroducing independent tiny literal font sizes. Build/visual verification under Wine is still required.

### 2026-10-09 — Combat tab gamer-centric redesign (explicitly approved; authoritative)

The user approved the four-part Combat wireframe and specifically requested source+docs deployment on `main`. **This is the latest authoritative Combat UI design and supersedes conflicting 2026-10-08/09 vertical cooldown-fader, Human Combat side-fader, and oversize Mutant Health min-height notes.** Keep four separate **full-width (1×1)** sections in existing order, with only one in-card centered gold heading per section:

1. **YOUR WEAPONS** (`PlayerWeaponProfile`): three independent compact **270° rotary knobs** in one row — WEAPON DAMAGE, HEADSHOT DAMAGE, JAM FREQUENCY — with centered current multiplier, gold arc, muted Base tick, native endpoints and **0.25x** steps. The active measured board is **242 DIP**, not the superseded 169-DIP horizontal layout. Preserve the three actual CFG fields and per-source resets; no DPS/jam-probability simulation. The 2026-10-11 knob contract is authoritative.
2. **HUMAN ENEMIES** (`HumanCombatProfile`): keep the square **180–280 DIP 2D graph** with X=enemy health and Y=enemy gun damage, independent gold exterior drag handles and an interactive central joint. **Replace the three right-hand vertical faders** with three **90-DIP horizontal cards stacked vertically**, ATTACK FREQUENCY, FIRE ACCURACY, EXPLOSION DAMAGE, with current values right-aligned and native min/max below. Fixed graph start (64,91), cards start X=plot.Right+16, Y=91/192/293, equal measured right-lane width; unchanged 465-DIP frame. The frame no longer renders the redundant bottom drag/axis legend: the axes and joint tooltip already explain interaction. Graph axis current values are neutral at source reference and gold/+1.2 only if modified. Attack Frequency has the verified 2x maximum and Fire Accuracy 1x maximum; native CFG steps and the explosion source remain unchanged.
3. **MUTANT COMBAT**: a compact standalone `combat.mutantDamage` slider using the standard Stamina-style label / current value / rail layout. Keep source-accurate endpoints and subdued reference ticks; no aggregate board or duplicate instructions.
4. **MUTANT HEALTH** (`MutantHealthRadar`): preserve the approved two-column seven-row Stamina-style card layout, alphabetical order of **14** independently editable mutants, native **0.05x–2x** source range and **0.05x source step**. Keep species name on the left, editable multiplier **centered**, derived actual `HP` **right-aligned**, single rail below, grey reference tick and handle-only glow. Improve tiny numbers without moving handles: species name **10.8 DIP**, multiplier **11.2 DIP**, actual HP **10.5 DIP**, and numeric change highlighting still +1.2 DIP. WPF minimum is brought into alignment with the unchanged renderer's **526 DIP** measured height (instead of the stale 672-DIP blank-space minimum). The target values `VanillaHp × sourceMultiplier` remain unchanged; no fake boss/Amok control.

**Global rules:** all displayed current numerics are neutral if equal to the selected difficulty reference; on change, only the numeric token (and attached ×/x) turns gold and grows 1.2 DIP; static labels and native endpoints remain neutral. No full-card hover, no hover on Base reference, no repeated section title, no instruction footer, no checkbox changes. Preserve existing same-source hit targets, source range/bounds, catalog steps, reference reset, keyboard drag semantics and preset/CFG writer. Psy/Repeated-Hit family mappings remain available in the catalog but are not added as new top-level Combat cards. Do not change the gameplay parameters, source ranges or writer from this UI redesign.

**Acceptance after publish:** verify that all visible Combat families render once and their full labels/values remain readable at normal and minimum WPF sizes; hover is identical. A local Wine build and visual test is still required.

### Global CFG-to-visual selection grammar (approved 2026-10-09)

The visual catalog is a **selection system, not a slider-only library**. Before redesigning a tab, audit every relevant catalog source (`parameters.json`, constraints, native steps/ranges, authored relations and CFG writer) and make an explicit decision for each semantic group:

| CFG relationship | Preferred editable representation | Reject when |
| --- | --- | --- |
| One scalar source | Compact slider/ruler | A decorative chart would obscure the real current value |
| Two meaningful independent scalar axes | X/Y interactive graph with source-accurate axis and optional joint handle | Either axis is synthetic or the joint cannot write both |
| Discrete threshold/effect stages | Editable stepped profile or threshold band | A smooth line suggests nonexistent interpolation |
| Real timing windows/intervals | Timeline with editable native event points | The depicted cadence is stochastic or inferred |
| Source-backed min/max / ordering | Dual-handle range band, native-value cascade | Relative baseline percentages hide required absolute ordering |
| Comparable category channels | Compact grouped bank, proportional bar or meaningful radar | Units/scales are incompatible or normalization is unexplained |
| Boolean | Locked minimal 20-DIP checkbox | Full-card hover or glowing switch competes with checked state |
| Enum/discrete option | Segmented choice / native selector | A continuous slider would invent intermediate states |
| Actual derivable result | Read-only preview with explicit unit and proven formula | Game/runtime behavior is not deterministically supported by CFG |

**Interaction invariants:** no synthetic gameplay knobs; preserve native source IDs, limits, tick snapping, constraints, CFG/preset round-tripping, selected vanilla-difficulty reference and individual right-click/R resets. Current editable numbers are neutral at reference, yellow and +1.2 DIP on genuine change. The canonical hover halo belongs only to interactive handles; checkbox hover is deliberately restrained. Graph axes must name real units, handle geometry must match the CFG transform (including inverses), and labels/values must not overlap at minimum editor width. Every chart must provide equivalent discrete keyboard access through its real underlying source parameters. Avoid extra descriptive footer copy when labels and controls already communicate meaning.

**Process:** propose a compact wireframe and map each visual back to source parameters; seek user approval for a tab redesign; then update the implementation, `UI-DESIGN-LOCK.md` and this file together in the GitHub `main` branch. This approval broadens the available control vocabulary but **does not silently unlock existing layouts** or authorize replacing a working control without a specific request.

### 2026-10-09 — Survival tab gamer-centric CFG-first redesign (approved; current)

**This is the authoritative current Survival UI contract.** It supersedes the older "read-only duration preview + five vertical duration faders", "smooth bleeding-damage curve", "long one-line fatigue captions", "three intoxication tiles", and overly small stage/axis typography. The user explicitly approved the seven-section Survival redesign based on the catalog's **43 Survival definitions**. All real editable source controls remain available: 7 Hunger, 10 Fatigue, 9 Consumable Effects, 2 Alcohol Strength, 4 Sleep, 3 Radiation, 7 Bleeding, with one additional audit/hidden drunkness-threshold scaler not made into a fictitious new editor. No change to source IDs, CFG write paths, native min/max/steps, reset/presets, select-difficulty reference numbers, gameplay calculations, or established constraint cascades.

1. **Hunger State Ladder** (`HungerLadder`): preserve the accepted synchronized 0–100 HungerPoints preview and threshold-linked *discrete* stamina-recovery loss profile. The three thresholds stay native editing sources and Medium/Severe loss remains true positive stored magnitude / negative UI effect. Keep live stage labels in fixed cells and avoid smoothing authored step changes. Improve the stage preview heading to **11.0 DIP**. No fabricated elapsed-time-to-hunger simulation.
2. **Fatigue Response** (`FatigueCurve`): keep the two independent, real-Y-scale gold AIM TIME and pale RELOAD TIME stepped profiles with shared real 0–100 SleepinessPoints thresholds; LOW has no reload source. Preserve the separate white Y-only reload handles. Widen the footer vertically from one clipped sentence to one fixed **four-line-capable** stage cell in each third: LOW/MEDIUM/SEVERE label; `AT N PTS`; `AIM +N%`; where authored, `RELOAD +N%`. No forced LOW reload. The actual frame and `CompactFatigueHeight` must both use **365 DIP** instead of 320; lines at frame Y+262 / +282 / +304 / +326 and cells Y+260 height93, safely below X-axis ticks. Use 11-DIP stage preview headings and 10.2-DIP real axis captions. Golden modified numbers only when the corresponding source differs from the difficulty reference.
3. **Consumable Effects** (`ConsumableMixer`): retain four independent 0–2x top strength sliders with original native 0.05 steps, and three concise *read-only* effect readouts for Water/Energy/Limited Energy instant stamina, Water/Energy sustained buffs and Beer/Vodka radiation removal. The effect readouts now place **one effect per line** rather than clipping pipe-separated sentences; up to three 9.8-DIP effect lines under a 10.4-DIP title, highlighting/enlarging only changed numeric tokens by +1.2 DIP. No extra duplicate readout headings.
   
   **Replace all five vertical duration faders and the read-only longest-effect preview with one directly editable common-seconds timeline.** Five horizontally independent native source lanes are labeled WATER, ENERGY, VODKA, BEER and MAGIC VODKA. Its common **0–270 real-second** ruler shows 0/90/180/270 seconds. Proven longest authored duration prototypes are **30 / 45 / 20 / 20 / 90 seconds**, respectively, scaled by the same original native **0–3x multiplier** and **0.05x step**. Each lane renders an interactive gold handle at `SecondsX(authoredSeconds × currentMultiplier)`, a thin neutral selected-reference tick, a subdued uneditable tail *beyond that lane's own native maximum*, and a right-aligned exact current longest duration in seconds. WATER's shorter 5-second effect and ENERGY's shorter 5/15-second effects appear only as passive minor ticks at their scaled times, **not as independent controls**. Do not imply all five families can last 270 seconds. Native hit mapping uses the lane's physically shorter `0..authoredSeconds*3` track, rather than stretching the source multiplier across the entire 270s axis; any grey tail cannot receive hover/edit. `AddHorizontalTarget` retains source-native snapping, track selection, focused arrows and right-click/R reset. There must be **exactly nine editable sources** (four strengths + five durations), not duplicated read-only and interactive duration handles. Remove unused `DrawConsumableFader` and `ConsumableFaderColumns`, and measure actual new panel bottom as `previewTop + ConsumableTimelineHeight + 14` rather than retaining the stale 179-DIP fader bank.
4. **Alcohol Tolerance / Drunkenness** (`DrunkennessControl`): keep the two native Beer/Vodka strength sliders and their deterministic already-audited number-of-drinks stage previews. The progression captions use legible ~10-DIP type. Four *read-only* fixed stage tiles now represent **SOBER (below 0.001), TIPSY (0.001+), DRUNK (30+) and WASTED (80+)**, with two separate lines per tile at minimum width and no fake thresholds. The existing hidden `survival.drunknessThresholdScale` stays hidden and OverDrunkness is not folded into the graph. Static stage boundaries and labels are muted, the source value and derived WASTED-after-N count are gold and +1.2 DIP **only if the corresponding Beer/Vodka source is modified**, and the old yellow VANILLA baseline caption disappears; its muted source-reference tick remains. All native source steps, mouse, keyboard, reset and saved preset semantics are unchanged.
5. **Sleeping System** (`SleepingDashboard`): preserve two distinct native access controls (required fatigue points / minimum hours) and two distinct true wake-up effects (HP / stamina effect), with no invented overnight recovery timeline or simulated sleep mechanics. Increase the RECOVERY WHEN YOU WAKE UP section heading to **11.4 DIP**; current source-value cards, reference markers and original editable mappings stay unchanged.
6. **Radiation System** (`RadiationBalance`): intentionally preserve **three independent editable sliders** for difficulty-scoped exposure multiplier, absolute passive points-per-second radiation recovery and harmful-radiation health-damage scalar. A combined exposure-minus-clearance graph or predicted HP/s curve would mix incompatible native units and pretend unverified runtime math. No composite "radiation balance" scalar is added. Existing native source/units, selection and resets remain.
7. **Bleeding** (`BleedingCurveControl`): retain two independent top sources, Bleeding Effect Strength and Natural Recovery, and all five lower native editable stage damage/threshold sources. Render the *current and dashed reference damage path as true LOW→MEDIUM→SEVERE **horizontal steps with vertical transitions*** rather than lines interpolating between discrete authored states. The accent fill follows the same stepped polygon to the chart's right edge. The existing native damage handles and separate Medium/Severe threshold handles stay at the true authored points, including ordered thresholds. Raise chart and native axis typography to ~10–11.4 DIP, and enlarge each independent stage caption zone to **44 DIP** with `STAGE AT N PTS` and `N HP/TICK` as distinct rows; no longer clip 35-DIP footer cells. The 458-DIP frame and existing pointer/CFG mappings remain unchanged.

**Shared invariants:** current values remain neutral at the selected vanilla difficulty reference; yellow and +1.2-DIP size apply only to source-modified numeric tokens; thin reference marks never receive highlight; labels do not overlap or turn gold solely on hover; all handle halos use `ControlHoverGlow` and boolean editors remain universal minimal checkboxes. Do not add redundant on-panel instructions or unrelated simulated gameplay. This contract applies only to Survival and does **not** unlock Combat or any other established tab. Full compile and Wine appearance checks remain the local acceptance step; source-level verification is not equivalent to having run them.

### Health — native-value graphic editors (approved 2026-10-09)

**Supersedes the 2026-10-09 Health compact-card snapshot.** Each of the 16 source controls remains editable once in four full-width groups. Core Health (5) has one expanded MAX HEALTH ruler and four 2×2 recovery lanes; Medical Healing (5) retains Bandage, Food checkbox and three directly draggable HP bars; Bleeding Treatment (4) presents four directly draggable shared-unit columns; Radiation Treatment (2) presents two source-clipped horizontal common-unit lanes. Their measured heights are **348 / 400 / 376 / 250 DIP** in section order. No additional preview-only replicas or invented HP/s/radiation-balance formulae.

For medical bars the plotted shared HP axis is 0–200; native editable ceilings are 140, 170 and 200 for Medkit, Army and Scientific. For bleeding-removal bars the same 0–200 visual-unit principle applies with native editable ceilings 200, 30, 70 and 50. Each vertical target's `MapRect` begins at the plotted native ceiling, and its `VisualMaximum` is the real source maximum, preserving exact native chart Y mapping and hit testing; data remain in 5-point steps. Radiation's two lanes share a fixed visual 0–200 scale, but the Scientific lane's editable `MapRect` physically stops at 120 while Anti-Rad continues to 200. Grey beyond-native tails are never hit targets. The HP ruler reads real 25–200 MaxHealth in 5-HP steps and does not depict current in-game HP damage.

All charts use true CFG source points, the existing `ControlHoverGlow`, a tiny muted per-source reference tick, current-value-only gold highlighting (+1.2 DIP when changed), neutral labels and accessible direct mouse/keyboard source edits. Food Healing retains its neutral square checkbox with minimal-border hover. Existing `HealthTypography` stays in force and no other tab's controls are restyled.

### 2026-10-09 — Approved Stamina four-panel wireframe (implemented on main)

The approved four-card Stamina arrangement is implemented with **two visual families and one split editor family**, not an aggregate all-in-one knob.

| Tab order | Source-bound UI family | Editable sources | Actual interface |
| --- | --- | ---: | --- |
| 1. Stamina & Movement | `AggregateVisualControl / StaminaCore` | 4 | Compact 2×2 horizontal native sliders; Vault body-reference landmark snapping |
| 2. Stamina Usage | `ActionCostsRadar / Mode=Usage` | 6 | Two columns of three action STAMINA costs, Movement and Melee |
| 3. Exhaustion & Recovery | `ActionCostsRadar / Mode=Exhaustion` | 6 | Independent Sprint Lock/Recovery Below on default 0–100 STAMINA axis; four native recovery/slowing/time source cards |
| 4. Water Stamina Drain | `AggregateVisualControl / WaterStaminaPressure` | 2 | Two compact native multiplier sliders in one row |

**Actual Stamina source map (18 visible controls, no synthetic parameters):**
- Core: `stamina.maxSP`, `stamina.regeneration`, `stamina.vaultMaxHeight`, `stamina.maxCarryWeight`.
- Usage: `stamina.sprintCost`, `stamina.jumpCost`, `stamina.vaultCost`, `stamina.meleeNormalCost`, `stamina.meleeStrongCost`, `stamina.butstockCost`.
- Exhaustion: `stamina.sprintDisableThreshold`, `stamina.lowRecoveryThreshold`, `stamina.aimRegenCoef`, `stamina.sprintRecoveryDelay`, `stamina.lowRecoveryStrength`, `stamina.lowRecoveryDuration`.
- Water: `stamina.waterMediumDrain`, `stamina.waterStrongDrain`.

The two `ActionCostsRadar` instances bind to the same live `AllParameters` store but each mode subscribes to, paints and resets **only its own six source values**. Their anchors are `stamina.sprintCost` and `stamina.sprintDisableThreshold` respectively; `ParameterViewModel.IsControlVisible` hides other family members as standalone rows. Their modified-state provider scopes are likewise independent. The explicitly configured Stamina sort places the anchor rows in approved order. The water family uses `DrawWaterStaminaBoard` rather than reusing the unrelated radiation treatment renderer.

Exhaustion threshold tracks have a *common visual domain* of 0–max(100, current Max Stamina) actual STAMINA with independently native-limited hit mapping (Sprint Lock 0..32.2, Recovery Below 1..60). The right recovery cards do not normalize different units onto the threshold axis. Usage's native raw STAMINA values are editable via existing relative-to-reference two-times rails and retain original snapping/constraints. Water retains source-native 0–2x and 0–3x domains and the native Medium ≤ Deep ordering. All 18 source parameters remain part of the original catalog/preset/writer graph. The five internal movement-state coefficient definitions stay unexposed.

Visual contract: compact dark panels, one centered gold section title, neutral source labels and units, value above rail, only genuinely modified numeric tokens highlighted +1.2 DIP, understated grey reference marks, handle-only gold hover. No redundant explanatory text, current-vs-Base tables or made-up simulation. Wide mode height 240 DIP for Exhaustion with threshold and 2×2 cards side-by-side; narrow mode 419 DIP with thresholds stacked above the 2×2 bank. Confirm the WPF live result in Wine; source checks alone do not establish visual acceptance.


### 2026-10-09 — Loot tab six-section gamer-centric redesign (approved)

| Display order | Family renderer | Normal editable sources | Display rule |
| --- | --- | ---: | --- |
| 1. World Loot Depletion | `WorldLootRemovalRadar` | 5 | 2-column/3-row compact percentage cards; dedicated F1 boxes independent |
| 2. World Placement | `AggregateVisualControl / WorldLootLayout` | 5 | 4 universal small checkboxes, one dependent weapon-density rail |
| 3. NPC Loot & Equipment | `AggregateVisualControl / NpcLootLoadout` | 4 | discrete 3-option selector, 2 scalar sliders, 1 two-endpoint MIN/MAX source range |
| 4. Stash Rewards | `AggregateVisualControl / StashRewardProfile` | 6 | three tier ammo quantities and three independent bonus-roll chances/counts |
| 5. Breakable Boxes | `AggregateVisualControl / AmmoDistribution` | 6 | 2 yield sliders, 4 source-backed rotary knobs, two linked *read-only* pool composition bars |
| 6. Mutant Part Drops | `MutantDropRadar` | 14 | 2 × 7 alphabetized independent 0–100% sliders |
| **Total** | | **40** | No additional source, generic difficulty, invented loot event or hidden duplicate editor |

### Breakable Boxes — caliber identity is a first-class chart requirement

`AmmoDistribution` contains the four existing independent **relative weight** sources:
- `loot.ammoBoxWeight918` — label **9×18 / 9×19**. SNG has two underlying entries using this weight, so SNG numerator is `2 × weight918`; NATO has just one 9×19 entry, numerator `weight918`.
- `loot.ammoBoxWeight045` — **.45 ACP**, NATO only.
- `loot.ammoBoxWeight545` — **5.45 / 5.56**, SNG shows **5.45**, NATO shows **5.56**.
- `loot.ammoBoxWeight012` — **12 Gauge**, both pools.

For the **SNG POOL** stacked bar the normalized current segments are `(2*w918, w545, w012)/sum` in that order. The **NATO POOL** segments are `(w045, w918, w545, w012)/sum`. Each bar displays a permanent **swatch + caliber name + exact share percentage** for *every* segment immediately below the drawn bar **inside the same bordered chart card**, regardless of whether a 0% segment becomes invisible. Swatch and bar segment draw from identical source-color family indices `918=0, 045=1, 545=2, 012=3`, opacities `[.95,.72,.50,.30]`. **Do not assign palette by segment index** (because SNG and NATO orders differ); this would falsely imply different meanings for the same source weight. `Source weight=0` retains the grey/zero numerical current value as required while the read-only legend remains visible. Changes to relative weights do not affect which ammo membership entries exist or how many rounds each box grants.

Both yield sliders and all four rotary knobs retain their individual source range/step and right-click/R semantics. The two additional `loot.destructibleAmmoQuantity` and `loot.destructibleGrenadeQuantity` sources are now members of `AmmoDistribution`; the former standalone `BreakableBoxYields` has no visible anchor. The previous vertically extended read-only per-pool Base percentages and long prose are intentionally removed. The parameter catalog/CFG writer remains authority for raw input.

Other Loot panels follow the approved `UI-DESIGN-LOCK.md` mapping. `StashAmmoRadar` is retired from the visible tab without deleting its existing source values; `StashRewardProfile` contains all six related sources and owns the `loot.cheapStashAmmoQuantity` anchor. Minor source and font changes in `WorldLootRemovalRadar` and `MutantDropRadar` only affect the Loot tab. No other tab UI is reauthorized. Wine acceptance pending.

### 2026-10-09 — Source-verified NPC Ammo / Breakable Box Ammo boundary

**Control membership and hit architecture:**
- `NpcLootLoadout` remains one aggregate anchor `loot.npcCorpseBonus`; it owns four independent source IDs: `loot.npcCorpseBonus`, `loot.npcMedicalChance`, `loot.npcWeaponAmmoSupply`, `loot.droppedWeaponCondition`. Its current 496-DIP layout supersedes the prior 354/401/463-DIP panels.
- `EXTRA CORPSE LOOT` draws three compact capped-width **chips** centered within the option frame. Each chip has a distinct full-rectangle `HitKind.Choice` hit area and a fixed `VisualMinimum=VisualMaximum=choiceIndex`, so click and drag cannot accidentally select the next tile. Hover is shown by the chip's border; keyboard arrows navigate the three option indices, Enter/Space preserve the selected choice. No gap click and no range-like choice bar.
- `NPC AMMO` is **`loot.npcWeaponAmmoSupply` in the persistent preset**. It is now a *source-derived generic corpse SmartLoot multiplier*, not weapon-attached NPC spare ammunition. The normal 0–3x / 0.25x native CFG slider remains and shows compact source-grounded Newbie `NPC_Ammo_Smart` examples: 12 GA 2–6, 5.45 15–20, .45 ACP 8–12 at 1x, including zero and half-up rounding at other values. The sample panel explicitly notes when `Medicine + Ammo` is required for activation. No other NPC source or Breakable Box count is used for these examples.
- `DROPPED WEAPON CONDITION` is still one source with two separately editable values; `RangeMin/RangeMax` now map *horizontally* on the native 0–100% rail and `FindTarget` chooses by nearest current X/2D handle distance rather than top/bottom-only lane or last target in list. 38-DIP high clickable surface, stable drag capture, separately staggered visible handles, hover centered at each actual handle, native 1% snap and automatic minimal boundary cascade. Clicks on empty rail choose nearest endpoint. Right-click resets whole range; R resets the source family.

**CFG binding — three strictly distinct ammo domains:**
1. `NPC_Ammo_Smart` / `GameData/StashPrototypes.cfg`: **43 item MinCount/MaxCount** across **24 rank-specific groups**; linked only through the selected difficulty's `GeneralNPC CorpseSmartLoot` `Medicine + Ammo` package. Writer creates `TCD_NPC_Ammo_Smart` referenced clone when this NPC source differs from reference and is activated.
2. `DestructibleStash_AmmoSNG/NATO` / `GameData/ItemGeneratorPrototypes.cfg`: eight item `MinCount/MaxCount` rows with independent Weight=2 originals, used by physical breakable ammo boxes. `Ammo Yield` and four `Ammo Family Weights` remain their own six-control editor; UI-colored pool legends are not NPC sample indicators.
3. NPC weapon-attached 121 standard NPC weapon rows / `ItemGeneratorPrototypes.cfg`: **old ammo scalar route retired**, only weapon condition still applies to weapon rows. No old 242 ammo editpoints in the writer baseline.

Evidence: upload-normalized NPC source inventory checksum `0x61073f67` matches `SMARTLOOT-CORPSE-BONUS-ENTRY-CATALOG.md` on all 43 rank/group/item/SID/min/max rows. The DLC1 dump has no parallel `StashPrototypes.cfg`; it reuses base SNG/NATO breakable generator references through DLC1 SpawnActor. All runtime behavior and Windows/Wine build remain unverified.


### 2026-10-09 — NPC Ammo Preview: 3 mini-card lock

Current `NpcLootLoadout` desired height is **463 DIP**, matching `AggregateVisualControl.GetDesiredHeight`. The preview is **read-only**; do not add `HitTarget` records, hover handles, focusable controls, fake select zones or a second ammo editor.

The `NPC AMMO PREVIEW` outer rect is local **Y=238 / H=104**, with heading at Y+7 and muted **NEWBIE SOURCE** at top right. At Y+29 draw 3 noninteractive tile rects (H=52; horizontal inset 11, gaps 8). Tile top line: neutral caliber (`12 GA`, `5.45`, `.45 ACP`), 10.0 DIP. Tile bottom line: a centered `MIN–MAX` numeric string in the original integer-half-up scaled source range, **13.0 DIP** when `ammo.IsValueModifiedFromReference()==false`, **14.2 DIP gold** when true. The **complete count range including the en dash** changes color and size together, and caliber label digits are never gold. Do not bind the highlight to group-level `IsModified`.

When the Extra Corpse Loot choice lacks `NPC_Ammo_Smart`, retain three subdued cards and show the muted line **Inactive until Medicine + Ammo is selected** at Y+86; this does not remove or reset the NPC Ammo multiplier. Count values remain gold if this source is independently modified, even while the inactive hint is visible. Following the increased preview, the interactive Dropped Weapon Condition range moves to Y=352 (H=97) and must retain its native physical click map and keyboard support. **No change** to source CSVs, item counts, selected difficulty isolation or Breakable Box Ammo mapping. Local Wine proof pending.

### 2026-10-09 — NPC condition dual-ended slider: central readout lock

This is the latest `NpcLootLoadout` rendering contract and **supersedes** the 463-DIP NPC layout's lower range details. The card is 130 DIP high at local Y=352; parent measured height **496 DIP**.

**READOUT:** keep the title on the left top line, and move both actual numeric values to **two fixed, centrally balanced positions** (centerX−73, centerX+73). Muted small `MIN`/`MAX` captions above their larger respective `N%` values; no overlapping digits or moving labels. Use per-endpoint changed-state values against authored baseline 0.25/0.50, giving neutral **13.0 DIP** at base or accent **14.2 DIP** for modified tokens, `%` included. The rest of the card is neutral; divider between centered readouts is subtle.

**TRACK & PREVIEW:** one fully horizontal selected MIN→MAX gold range at local card Y+81, with a faint grey **solid** authored 25–50% reference and tiny grey reference ticks. Remove the previous eye-catching dashed ghost. Two identical 6.5-DIP circular handles are centered directly on the gold rail. Only when their X values are less than 16 DIP apart, separate them vertically by ±7 DIP with minimal connector stems. No permanent displaced handles. Grey 0/100 endpoints remain beneath the rail.

**INTERACTION LOCK:** preserve the 38-DIP full-length shared clickable rail; nearest-X active endpoint selection, geometric 2D disambiguation near the handles, automatic native min/max ordering, keyboard step 1%, individual right-click reference reset and family-wide R reset. `OnMouseMove` holds visual hover on `_dragTarget` for range movements under active mouse capture, so the other endpoint never appears to hijack the drag. Halo follows actual rendered centers ±7 DIP only when overlapping. Reference marks and numeric readouts are read-only, so they cannot steal pointer events. The `NPC AMMO PREVIEW` mini-cards and both ammo/medical sources are unchanged.

### 2026-10-09 — AmmoDistribution physical breakable-box yield preview

**Latest locked visual:** `AggregateVisualControl / AmmoDistribution` is now **680 DIP** tall (previously 536) because native **AMMO YIELD** has a read-only per-caliber quantity preview underneath the yield scalers. The six independent editable Loot sources stay exactly the same. Yield and Grenade horizontal cards start at Y=66 (H=72). Add a bordered, read-only `AMMO YIELD PREVIEW` frame at Y=147 H=121. Heading on left; `ROUNDS IF ROLLED` on right, explicitly not guaranteeing any drop. Two miniature source-pool rows at Y=173 and Y=219, each with four centered fixed-label/quantity cards. At full width cap tile width to 143 DIP; at minimum supported control width dynamically fit all four with 7-DIP gaps and a left 42-DIP neutral SNG/NATO identifier. Rows are not editable and register **no hit target**.

SNG source item entries (actual `DestructibleStash_AmmoSNG`): `A918D 9×18 = 3–6`, `A919D 9×19 = 5–10`, `A545D 5.45 = 5–10`, `A012D 12 GA = 2–4`. NATO (`DestructibleStash_AmmoNATO`): `A045D .45 ACP = 5–10`, `A919D 9×19 = 5–10`, `A556D 5.56 = 5–10`, `A012D 12 GA = 5–10`. These are **eight distinct generator entries** read from the verified writer baseline, not six unique caliber-weight sliders or any `NPC_Ammo_Smart` values. `loot.destructibleAmmoQuantity` alone scales both source `MinCount/MaxCount` values using the existing `ScalePositiveInteger = max(1,floor(source*multiplier+0.5))`, native **0.5–2x**, **0.25x steps**, and no chance manipulation.

For each read-only sample tile, print neutral caliber name on the top line at 9.7 DIP. On its second line, center the formatted whole **MIN–MAX** count. Normal numeric font 11.6 DIP and neutral foreground; only when the **amount source itself** differs from selected Base, display the **whole numeric range including en dash** in gold at 12.8 DIP (+1.2). Never highlight the numeric substring in a caliber label. If that caliber's weight is currently zero, retain its range as an appropriately muted read-only sample, without implying it is currently eligible; an independently modified amount retains gold digits according to universal rule.

After the sample preview, weights heading Y=279; first and second weight-card rows Y=297/377; composition heading Y=459; unmodified live SNG/NATO share graphs at Y=481/575 with exactly the same permanent color-keyed percent legend semantics. NATO card bottom is 664 and parent height is 680. Right-click/R, native mouse/keyboard and preset writer paths are unchanged. The preview is derived *only* from the breakable box base SNG/NATO generator inventory, not world containers, named NPC corpses or all ammo-generating game systems. Runtime/Wine verification pending.


### 2026-10-10 — Nine NPC Ammo caliber previews (supersedes three-tile lock)

`NpcLootLoadout` is 564 DIP high. The read-only NPC Ammo preview is local Y=238/H=172 and uses a compact 3×3 grid (40-DIP-high tiles, 6-DIP gaps); the dropped-weapon condition range starts at Y=420. Each tile shows its caliber, earliest source rank and live Min–Max counts. Source tuples: Newbie 12 GA 2–6, 5.45 15–20, 9×19 15–20, .45 ACP 8–12; Experienced 5.56 15–20; Veteran 9×18 15–20, 7.62 sniper 25–30, 7.62 25–30; Master 9×39 15–20. These are illustrative source entries, not guaranteed drops and not an aggregate across ranks. Counts follow exactly `floor(source * multiplier + 0.5)`; only modified numeric ranges (including dash) grow and turn gold. Caliber/rank text stays neutral. Inactive `Medicine + Ammo` continues to dim the previews and show the concise activation hint. No CFG/writer/multiplier/preset change. Prior Newbie-only 3-mini-card geometry in this document is historical. Build/Wine and in-game acceptance pending.

### 2026-10-10 — Source-backed loose unique weapon shuffle (replaces removal control)

**Final approved behavior:** `SHUFFLE UNIQUE WEAPONS` is a **boolean toggle in WORLD PLACEMENT**, not a depletion slider. Parameter `loot.looseUniqueWeaponShuffle` (default OFF) is separate from ordinary `loot.worldWeaponShuffle`, weapon density, and `loot.looseWorldLootRemoved`. The World Loot Depletion panel remains the original **five** sliders; no unique-weapon percentage, removal path, or obsolete preset parameter is active.

**Compact UI contract:** World Placement aggregate has **six** settings (five independent toggles and one dependent weapon-density slider). Height 275 DIP. The left compact column contains regular weapon shuffle at local top=65/H44, its dependent density card at 122/H72, and unique weapon shuffle at 208/H44. Three other toggle pills remain on the right, 46 DIP high, 57 DIP apart. Reuse the established compact checkbox/toggle chrome, hover highlight, independent right-click reference reset and family R reset. No redundant Vanilla/Base labels or helper paragraphs inside the control.

**Original CFG evidence:** GameData `SpawnActorPrototypes.cfg`, exact `WorldMap_WP` actors with `SpawnOnStart=true`, `SpawnType=Item`, matching `ItemSID`/`SpawnedPrototypeSID`. Nine included ItemSIDs: `Gun_Tank_MG`, `Gun_S15_AR`, `GunArevPrecise_AR`, `Gun_SOFMOD_AR`, `Gun_GStreet_HG`, `Gun_Texas_SG`, `GunNightStalker_HG`, `Gun_Cavalier_SR`, `Gun_RatKiller_SMG`. Exact actor IDs and original presentation tuple are in `src/TrueCustomDifficulty/Data/loose-unique-weapon-shuffle-manifest.csv`, kept separate from regular weapon pools.

**Writer contract:** OFF emits no patch. ON uses a cryptographically seeded Sattolo cycle over the nine original weapon tuples, meaning **every item changes location and each original weapon exists exactly once**. Each original location keeps its actor SID, coordinates and rotation; only the `SpawnedPrototypeSID`, `ItemSID`, `MeshPath`, `Durability`, and `DisablePhysicsAndCollision` tuple is redirected together by exact per-actor `{bpatch}`. Nine output actor files, 45 exact assignment fields, **zero** `removenode` operations. Neither the ordinary weapon shuffle nor its density can edit any of these actor IDs. Quest/deferred pickup locations, trader rewards, NPC inventories and global item definitions are never targeted.

**Quest limits:** The nine actor/item SIDs were not directly referenced in the base or DLC1 `QuestNodePrototypes.cfg` searches; this does not certify every possible script/reward linkage. Do not expand the actor pool without separate source/quest audit. Production writer regression now asserts permutation conservation, no fixed points, original mesh/condition tuple fidelity and coexistence with other World Placement edits. Local Windows build, BPatch resolution and actual in-game placement/pickup remain **NOT RUN** until executed.

### 2026-10-10 — World Placement blank-panel regression fix

The `SHUFFLE UNIQUE WEAPONS` setting remains **aggregate-only** (`exposeInUi=false`), so `MainViewModel` MUST materialize it as a live `ParameterViewModel` before passing `AllParameters` to `AggregateVisualControl`. The World Placement family has exactly six live IDs: `loot.worldWeaponShuffle`, `loot.worldWeaponDensity`, `loot.looseUniqueWeaponShuffle`, `loot.worldAttachmentShuffle`, `loot.worldDetectors`, `loot.blueprintShuffle`. All six must be present even though only `loot.worldWeaponShuffle` is the **visible aggregate anchor**. Otherwise the entire panel incorrectly renders `World placement data unavailable`.

`MainViewModel` now explicitly includes all six IDs in its materialization filter, includes Unique Weapon Shuffle in the aggregate modified-state wiring, and keeps it in World Placement sort order. `tests/LootWorldPlacementContract` checks the actual `MainViewModel.AllParameters`, anchor/visibility mapping, and `AggregateVisualControl`'s six bound sources; this guards the exact user-observed failure. Existing World Placement compact height and checkbox design, all real CFG mappings, writer logic and original-world eligibility remain unchanged. Windows/.NET publish and Wine screenshot acceptance still require execution.

### 2026-10-10 — Global right-hand rationale and CONTROLS pass (authoritative)

**Source of truth:** `MainWindow.xaml`, `ParameterViewModel.RationaleDisplay` and `ParameterViewModel.ControlHelp`. This updates the presentation of every gameplay tab without changing any CFG/preset parameter, values, calculations, writer route, sliders, hit targets, or actual reset behavior.

**Required reading order from top to bottom:** selected control name; WHAT IT DOES (**gameplay explanation only**); conditionally WHAT THIS VALUE MEANS; HIGHER / LOWER; WORKS WITH; CURRENT RESULT; one **CONTROLS** section; then the existing muted `TabSummary` context at the very bottom. All conditional sections retain their previous behavior. The interaction instructions **must not** be appended inside `RationaleDisplay`, and the title `CONTROLS` is authored **exactly once** in XAML, never emitted by a view-model string.

**Player-friendly controls grammar:** keep CONTROLS compact and plainly actionable (what to click/drag, what the control changes, how to reset); avoid CFG identifiers, explanation repetition, two full help paragraphs, generic repeated Vanilla/Base blurbs, duplicated headings and fake UI interactions. Use concise specialized guidance for **all 33** current `VisualAggregateFamily` types, including when the selected item is a child inside its group; use equivalent semantic guidance for specialized editors (mutant health/drop/group, stamina costs/recovery, medical healing, anomalies, world loot, etc.). Generic slider/range/choice/toggle fallbacks apply to ordinary controls. The guide is normal foreground text, not a bright callout, with a small single accent heading and no extra large card. Reuse existing right-column scrolling and responsive layout.

**Muted bottom text:** keep the short `TabSummary` only. Remove the old `SliderGuide` from the visible footer; it repeated instructions already covered by CONTROLS and conflicted with individual semantic controls. Do not put it back as a redundant long paragraph.

**Regression:** `python3 tools/audit_rationale_ui.py` asserts one heading, ordering ahead of the grey footer, all 33 family guides, generic fallbacks, preserved conditional meaning/results, and absence of duplicated old control text. It is static source verification only; local .NET publish, Wine visual layout and interaction remain unverified until run.

### 2026-10-10 — Rationale CONTROLS compile syntax correction

Fixed a C# switch-expression punctuation typo in `ParameterViewModel.ControlHelp`: the `RadiationTreatment` arm ended in a semicolon rather than the required comma, causing `CS1003` at `ParameterViewModel.cs(66,134)`. The player-facing wording, right-panel layout and writer mappings are unchanged. `tools/audit_rationale_ui.py` now verifies that every named switch-expression instruction arm ends with a comma so this error cannot pass the source audit again. **Static arm review passes; an actual .NET 10 Windows publish and Wine UI acceptance remain to be run locally.**

### 2026-10-10 — Starvation OFF must disable its visual-anchor slider

**Bug observed in Wine UI:** Under MASTER → STARVATION PENALTIES, the EXTRA STAMINA COST slider stayed gold and interactive even with STARVATION MECHANICS OFF. Unlike the four other child sliders, the stamina-cost parameter (`survival.starvationStaminaDrain`) is also the visible `StarvationTimeline` **visual aggregate anchor**. The earlier `ParameterViewModel.IsControlEnabled` expression bypassed every dependency check for aggregate anchors, including the anchor's own `requiresToggle: advanced.starvationMechanics`.

**Correct contract:** `IsControlEnabled` always honors the real `requiresToggle` provider; being a visual anchor grants visibility, **never edit permission**. `IsControlVisible` separately preserves the Starvation composite row while the parent is OFF. OFF leaves **all five child values visible, grey and non-interactive** (no gold accent, mouse drag, keyboard edit, or child CFG output). Switching ON reactivates all five using their preserved settings. The independent parent toggle remains clickable. This is also the correct pattern for future dependency-gated visual anchors.

**Implementation:** `ParameterViewModel.IsControlEnabled` no longer ORs `IsVisualAggregateAnchor`. Existing `DrawMasterNativeCard` already uses `IsControlEnabled` to draw the active accent and handles, and `AddHorizontalTarget` rejects disabled hit areas. Added safety guards for stale keyboard selection, mouse hit targets and captured drags that could survive a parent toggle transition. No gameplay number, difficulty baseline, source CFG target, writer algorithm, control geometry or formatting has changed.

**Regression:** `tests/SurvivalPatchContract` now includes the Starvation anchor in its Veteran-disabled and Master-OFF/re-enable checks; the entire five-child dependency set must disable/re-enable together, keep its anchor row visible, preserve modified values and produce no child writer edit while OFF. The production suite adds two scenarios (from 85 to 87 based on the prior inventory). Static audit: `python3 tools/audit_master_dependency_ui.py`; both this source gate and actual Windows .NET suite should be run before release. The source inspection alone is **not** a successful WPF build or Wine/in-game visual acceptance.

### 2026-10-10 — Unique Weapon Shuffle CFG writer baseline / audit reconciliation

The dedicated `loot.looseUniqueWeaponShuffle` control was already implemented in the World Placement UI and in `CfgPatchWriterService.WriteLooseUniqueWeaponShuffle`, but the central `cfg-writer-baseline.json` still declared **244** supported parameters and lacked its manifest-backed production route. This made the actual C# `ValidateBaseline` fail before export, and the Python audits report the parameter as unsupported. **Do not remove, defer or fake a single-field CFG edit for this control.**

**Correct current inventory:** **245** catalog entries, **152 visible aggregate anchors/standalone controls**, **93 hidden backing IDs**, **232 effective editable source dimensions**, **13 intentionally non-UI source IDs**, **80 hidden-but-editable backings**. The source-backed direct/special writer route union covers **245/245**, including the new nine-actor shuffle.

**Canonical production route:** `cfg-writer-baseline.json.special.looseUniqueWeaponShuffle` contains the real `parameterId`, embedded `manifestResource` and `expectedActorCount=9`. `CfgWriterBaseline` deserializes this exact route and `CfgPatchWriterService` validates it, includes it in supported count and uses its embedded manifest in the actual writer. The writer remains a real per-actor `{bpatch}` derangement of nine physical world pickups (five item/presentation fields per actor, no `removenode`), separate from regular World Weapon Shuffle.

**Regression gates:** `tools/audit_ui_cfg_contract.py` and `tools/audit_project_consistency.py` now agree on the new totals and discover the new special route. The project audit additionally verifies route identity, manifest resource, exactly nine distinct actor/item pairs and linkage to the real C# writer. `tests/LootWorldPlacementContract` checks that the loaded production baseline contains the precise route and matches the live catalog count; its existing **24 writer scenarios** already cover unique-only, DLC, mixed weapon and other placements. Run the two Python audits, then the Windows `.NET` writer tests and Wine application. Source/structure verification alone does not prove local publish or UE runtime acceptance.


### 2026-10-11 — Audit reconciliation: native UI geometry and consumable sources

- Mutant Health remains a 14-mutant, two-column, seven-row layout at 605 DIP; the seventh row ends at 573 DIP, so a 526-DIP assertion would clip live controls. Preserve the shared 0–7500 HP scale and current/reference sources.
- The shared WPF rotary mouse-wheel path supports `PlayerWeaponProfile`, `AnomalyGlobalDamage`, `AmmoDistribution` and the newly introduced `ConsumableMixer`; do not remove a family while updating another.
- Medical Items binds four HEAL, four BLEED and four RAD bars (`_medical`, `_bleeding`, `_radiation`) plus Food Healing. Keyboard reset must traverse all three groups.
- Writer baseline currently contains 42 Health and 86 *exposed Survival* edit points in `cfg-writer-baseline.json` (the audit's exposed-parameter filter, not all Survival points). Future CFG additions must update the baseline and audit expectations together after verifying native prototype/path ownership; do not invent edit points to satisfy historical counts.
- Energy Drink source facts: `EnergeticStaminaPerAction1` −30% for 15 s; `EnergeticStaminaPerAction2` −100% for 5 s; `Energetic_Limited`, `MeleeButstock`, and **Engine stacking** remain explicit source audit facts. These short effects stay independently editable from the main Energy regeneration duration.

### 2026-10-27 — 2.1 unified guide price source

The **existing** `economy.fastTravelCost` / Guide Travel Fees control is unchanged visually (one 270° knob, 0–2×, 0.01×). It writes both classic hub-guide route prices and (only if the game has the new 2.1 CFG) the roaming-guide `ALifeGuideEconomy` GeneralCoefficient/MinPrice. No new parameter, second knob, spacing, or visual group. See `docs/STALKER2-2.1-CFG-COMPATIBILITY-2026-10-27.md`.

## 2026-11-13 — Remove World Armor (active source-backed control)

A single default-OFF **REMOVE WORLD ARMOR** checkbox is added to **World Item Spawns** in the Loot tab. It shares the existing compact right-hand toggle column, which now has four 44-pixel-high toggles at 49-pixel pitch, rather than adding a new card or slider. The World Item Spawns aggregate retains one visible anchor; this checkbox is an independently bound control.

When enabled at Build, exactly **76 source-audited direct base-world suit/helmet actors**, plus **18 DLC1 direct actors** when installed, are removed using per-ActorSID `removenode` patches. Six independently approved **regular physical-stash helmet item nodes** are removed with indexed ItemGenerator BPatch paths. No broad removal by armor item name is allowed. Vanilla source slots are otherwise inherited.

The source domains are `src/TrueCustomDifficulty/Data/world-armor-direct-manifest.csv` and `world-armor-stash-manifest.csv`; only safe `WorldMap_WP` normal wearable pickups and independently established non-quest stash generator/actor pairs qualify. Quest/story suits including X7, quest-linked stash armor, named-clue/shared reward generator slots, protected stashes, NPC/player equipment and merchant inventory are excluded. If Extra Stash Gear is also enabled, it keeps other bonus gear classes but suppresses its Armor bonus class, so this removal is not silently undone.

One toggle, not a second stash checkbox: `loot.worldArmorRemoved` with independently serialized ON/OFF default OFF. The source control is #286 (previously 285) and the player-visible control inventory is #181 (previously 180). The historical 180-control RC copy freeze predates this addition and remains an archive; this control has a new reviewed copy row. The real-world game result requires in-game validation, particularly with previously opened stashes.

## 2026-11-13 — Bleeding Damage Profile 0–6 HP/tick (CURRENT)

The Bleeding Damage Profile graph already displays its HP/TICK ruler from 0 to 6. Its three independent, source-backed editable damage handles now all cover **0–6 HP/tick in 0.1 steps**, rather than the former Low 0–2, Medium 0–3, Severe 0–4 limits. A drag to the top reaches exactly 6 on every stage; keyboard/wheel and preset values use the same ceiling. The existing nondecreasing Low ≤ Medium ≤ Severe constraint remains active.

The actual game's source references **Low 1, Medium 1.5, Severe 2 HP/tick**, original CFG `ValueMin/ValueMax` destinations, independent edits, initial values and right-click/group reset behavior are unchanged. No chart scaling or layout change is needed: `BleedingCurveControl.CurveMaximumDamage = 6.0` already maps both drawing and pointer input. These are increased editor limits, not claims of original game-imposed maxima. Production Windows Survival writer regression must verify both Severe-only 6 and all-three 6 emit the corresponding native CFG values.

## 2026-11-13 — Weapon and Armor Weight (CURRENT)

Equipment / Item Weight now has **four independent native horizontal source cards**: AMMO WEIGHT, FOOD & MEDICINE, WEAPON WEIGHT and ARMOR WEIGHT. The two new sliders use 0–2× / 0.01× steps, reference 1×, editable per-source preset storage, same hover highlights, native markers, keyboard, mouse, individual right-click reset and group R reset. This is a compact 2×2 bank (≥672 DIP, 248 DIP total) or a 4×1 column (<672 DIP, 436 DIP total); both measured and rendered geometry derive from `EconomyBoardHeight(width, 4)`. The original first two cards, Equipment Wear X/Y board and tab navigation stay unchanged.

The production source reader selected **112 base + 12 DLC1 weapons** (one tutorial gun omitted) and **86 base + 8 DLC1 suits/helmets** from the actual decoded `ItemPrototypes.cfg` `Type=Weapon/Armor` inheritance and `Weight`. Two separate direct CFG IDs `equipment.weaponWeight` and `equipment.armorWeight` scale their own resolved source weights, 1× produces no patch, 0× writes zero, and 2× doubles mass. Each exact concrete child overrides `Weight` even when that field was originally inherited. No templates or original zero-weight items become nonzero. Special named variants, NPC gear and quest-owned equipment with normal nonzero `Weight` remain in scope because this is an **item mass setting**, not a spawn/availability/removal setting.

Exact source and exclusions are tracked in `src/TrueCustomDifficulty/Data/equipment-weapon-armor-weight-source.csv` (218 distinct base/DLC1 rows), with accompanying `docs/equipment/WEAPON-ARMOR-WEIGHT-SOURCE-2026-11-13.md`. Direct writer entries increase from 1230 to 1448; total catalog dimensions 286 → 288 and player-visible sources 181 → 183. All twelve stock presets add independent neutral 1× values. Existing player-customized presets keep their values, and only byte-identical previous factory JSONs migrate. Gameplay and DLC load-order acceptance remain separate from source parity and Windows BPatch tests.



## 2026-11-14 — Stash Medical responsive height audit synchronization

The active `StashMedicalCompositionHeight` source is **609 DIP** at widths ≥700 DIP and **1050 DIP** below 700 DIP. The source's later layout adjustment was already present; the static `tools/audit_stashes_mixer_ui.py` expected the retired 585/1001-DIP geometry and therefore falsely failed. The test now asserts the current measured geometry. No UI control rendering, slider positions, values, CFG writer, or preset behaviors were changed in this reconciliation.


## 2026-11-14 — Stash Extra Gear wording/audit consistency

The four Extra Gear weight dials are rendered by the existing compact 4-category knob mixer. Catalog `interaction` describes **Coverage** versus **Bonus Chance**, and `logic` describes **category priority** and the zero-excludes boundary; it intentionally does **not** repeat the word “knob” in each item's interaction text. `tools/audit_stashes_mixer_ui.py` now asserts the actual semantic contract instead of an obsolete literal `knob` copy requirement. No UI renderer geometry, active value, or preset file changes.


## 2026-11-14 — Stash Medical MAX sentinel readout contract

The native Medical MAX value can use a negative sentinel, but the compact dual-rail display intentionally renders `StashMedicalMaxDisplay(max.CurrentNumber)` through a neutral 0–5 numeric scale. The static test now checks that exact current display mapping, rather than an obsolete `value < -.5 ? "0"` expression that the live renderer no longer uses. No UI rendering, CFG logic, or underlying min/max handling changes.


## 2026-11-14 — Stash Content Mix height regression guard

The live `StashContentMixHeight(width)` returns 785 DIP for board widths ≥700 DIP and 1095 DIP below that threshold. The static source audit had kept obsolete 839/1185-DIP expectations from an earlier geometry. The audit now asserts the **current renderer measurements**; no UI source, controls or gameplay values have been changed.


## 2026-11-14 — Current Stashes board height guards

Retired hardcoded 839/1185-DIP lane arithmetic and older 373/409, 220/383, 220/383/546-DIP assertions were removed from the Stashes audit. Their former helpers are no longer live controls. Tests now check active Stash Content Mix (785/1095 DIP), Medical (609/1050 DIP), and Bonus Gear (502/670 DIP) bounds. No renderer or gameplay values changed.


## 2026-11-14 — Current Stash Content static contract consistency

The Stashes A+C audit now enforces the current catalog: the three visible Medical/Food/Drinks relative priority sliders use 0.05× increments; the three hidden compatibility-only Ammo/Grenades/Coupons weight IDs retain 0.10× increments. The renderer's already-adopted Stash Content Mix height is 785/1095 DIP, not the retired 839/1185 values. This commit changes the static verification only; visual geometry, catalog values, game writer and existing presets remain unchanged.


## 2026-11-14 — Basic Stash source-preview verification

The Basic Stash preview now reads `StashSourceGroups.Value` from the shared source-backed preview catalog. The older audit string `StashPreviewBaseline.Value, effective, r.Item` belongs to the retired renderer. The audit asserts the current catalog boundary and actual 785/1095-DIP renderer height. Source, UI visuals, values, and saved presets remain unchanged.


## 2026-11-14 — Stash Source Factor regression label

StashEffectiveState uses the local `factor` variable when clamping its per-source Chance value to 0..1. The stale static test expected the retired `multiplier` variable name. The audit now checks the live operation rather than the removed identifier; no CFG or gameplay semantics changed.


## 2026-11-14 — Current Stashes regression references

Static assertions now follow the existing source-backed rendering: 'PRIORITY ZERO' replaces obsolete 'WEIGHT OFF'; the 78-DIP tier-card row pitch, 70-DIP tiles, percent-of-source readout and `StashMixPalette[kind]` match current control code. Source text no longer prints redundant native preview diagnostics. Medical sentinel exclusion is based on the authored MaxCount sentinel, not a retired per-item weight gate; a Weight-zero control does not disable independent Chance-only fields. All edits are **test-only**, with UI geometry, native CFG logic and preset values untouched.


## 2026-11-14 — Phase 5 source-backed fixture names

The current native Stash branch contract uses the `food-half` (0.5×) scenario, not the retired `food-3x` scenario. The static test now requires `food-half` alongside `all-category-zero`, preserving exact coverage of the active actual-writer fixture. No UI/source values have changed.


## 2026-11-14 — Anti-Rad semantic regression check

The compact Anti-Rad cell remains an OFF/ON two-state control. Its present catalog describes OFF/ON in `logic` and independent Chance scaling in `interaction` rather than using the redundant literal phrase `two-state`. The static test checks those source semantics. No layout or native-value changes.


## 2026-11-14 — Stashes current source audit method scope

The Stashes current source auditor now obtains `content_body` from the live `DrawStashContentMix` method before checking ammo quantity placement. A stale undefined `content` alias blocked all later checks. Duplicate identical static assertions were consolidated without weakening the current source contract. No UI runtime code or source values changed.


## 2026-11-14 — Unified Stash ammo quantity source visibility

The active unified Ammo Quantity rail edits `loot.cheapStashAmmoQuantity`; the Standard/Rare ammo amount sources stay supported, saved and synchronized by the ViewModel but hidden from direct UI. Stashes current audit now asserts this exact one-visible / two-hidden catalog arrangement, instead of incorrectly requiring three visible rails. UI/control semantics and CFG output remain unchanged.

## 2026-11-14 — Stashes audit visibility-scope repair

The single visible Ammo Quantity rail has exactly one exposed source, `loot.cheapStashAmmoQuantity`; Standard and Rare remain hidden and synchronized. The source-visibility assertion now iterates those three quantity IDs, **not** the unrelated Medical/Food/Drinks priority knobs. Those three priority knobs still retain their 0.05× step contract. This fixes a false CI failure without changing any WPF layout, parameter value or game writer.

## 2026-11-14 — Complete unified Ammo Quantity visibility regression

The active Stashes UI deliberately exposes one `loot.cheapStashAmmoQuantity` rail for all tiers while retaining two hidden, routed `loot.mediumStashAmmoQuantity` / `loot.expensiveStashAmmoQuantity` model values. The end-of-audit three-reward loop now checks this same one-visible/two-hidden invariant as the earlier visibility block, rather than incorrectly demanding three separate controls. No runtime, CFG writer or layout was modified.

## 2026-11-14 — Stashes source auditor aligned to current compact UI

The Stash Content/Gear static test now matches the live compact Standard Stash title, responsive layout heights, current medical-control approach and absence of redundant Vanilla text; it also verifies the unified Ammo Quantity label in the actual renderer instead of searching for a display string inside view-model code. Removed legacy rank-target bookkeeping remains explicitly forbidden. No UI implementation was modified.

## 2026-11-14 — Vertical knob build scope fix

WPF cross-build revealed shadowing of the existing horizontal renderer's local `cellWidth` and `left` variables inside the added portrait branches. These were renamed to `portraitWidth` and `portraitLeft`, preserving the same geometry and source interactions. Both trader layout audits check the corrected expression.


## Mod-item reduction controls (2026-11-15)

- World and corpse MOD ITEMS reductions use compact inline controls within their existing loot boards, not independent right-edge boxed strips or separate cards.
- Each is a small checkbox, concise MOD ITEMS caption, percentage slider, and right-aligned percentage readout. The slider is visually disabled until its checkbox is checked; unchecked is the default for new sessions and fresh presets.
- The underlying slider percentage is retained when disabled; only an enabled control contributes to generated mod-item CFG changes. An unchecked control must never trigger mod scanning or an incompatibility error.
- Existing presets containing nonzero percentages without an enabled field migrate as enabled to retain gameplay behavior. Saving writes explicit independent enable flags.
- Right click on the control restores the reduction percentage to zero; yellow modified-value emphasis is active only when the control is enabled and nonzero. Mod rationales remain attached to their source board.


### 2026-11-15 — Implementation map (native integrated mod editors)

- Renderer: `WorldLootRemovalRadar.cs` draws a sixth vertical MOD ITEMS peer lane and its `BooleanCheckboxChrome` checkbox. Original five `PopulationDefinition` IDs remain unchanged; the sixth is mapped only to `WorldModItemsEnabled` and `WorldModItemsRemoval` through TwoWay dependency properties.
- Renderer: `AggregateVisualControl.cs` draws the added `NpcLootLoadout` MOD ITEMS card within its frame at Y=561, height 88, as a distinct 0–100% horizontal rail and 20-DIP checkbox. NPC source members stay the same four; the sidecar binds only `CorpseModItemsEnabled` and `CorpseModItemsRemoval`. Board height is 662 DIP, with no overlaid WPF strip.
- Input: checkbox toggles only enablement, with stored percentages retained. The optional editors also bind `ModItemsEditorAvailable` to `IsBuildIdle`, so they cannot be changed during a build. Disabled mod rails cannot be dragged or altered with arrows. Active controls support click/drag, 1% keyboard arrows and individual right-click/R reset. Gold indicates enabled, nonzero reduction; disabled percentages appear muted.
- Persistence and writer: existing `PresetFile` sidecar fields and migration remain authoritative. `CfgPatchWriterService.ModItems.cs` observes the independent enabled flags and must not scan PAKs, reject a build or patch generators when both mod controls are disabled or at zero. Affected third-party mods are listed in the original board rationale, not in the on-screen control.
- Required validation on Windows/Wine: six visibly separate World bars with no overlap at 1600×900; complete native NPC cards followed by the independent mod card; checkbox enable/disable, drag, right-click reset, old-preset migration and build CFG.


### 2026-11-15 — Native mod editors compiler fix

- World Loot Depletion mod bar uses a separately named local `modRatio` in `UpdateFromPoint` to avoid CS0136 against the native bar's `ratio` local.
- NPC Loot & Equipment mod card keyboard handler uses a separately named `modStep` to avoid CS0136 against the existing aggregate keyboard handler's `step` local.
- These are local identifier fixes only: no changes to control appearance, snap increments, preset data, or CFG writer semantics. Validate with `./publish.sh` and Wine before considering the editors visually verified.


### 2026-11-15 — Reference difficulty visibility expression compiler fix

- `ParameterViewModel.IsControlVisible` combines the `IsAvailableForReferenceDifficulty` property with the UI exposure/anchor condition using the explicit boolean `&&` operator. Treat this property as a boolean, not an invocable method (CS1955).
- Syntax-only correction: no changes to control visuals, interaction, default values, preset serialization or CFG output. Confirm the Windows publish build before UI validation.


### 2026-11-15 — NPC consumables: literal CFG Chance percent (0–100%)

- Applies ONLY to the ten checked FOOD/DRINKS/MEDICAL item rows inside the existing compact NPC Loot & Equipment board (836 DIP). No separate panel, full-width rail, redundant BASE/Vanilla text or layout expansion. Keep the 3-column/3+3+4 rows, left item labels, right aligned 0–100% readouts, short horizontal rails and small opt-in checkboxes.
- A checked percent writes literal `Chance = percentage / 100` into every matching `ItemPrototypeSID` entry of the six cloned 2.1 standard-human consumable generators; 0% writes 0 and 100% writes 1. The control is NOT a source-relative multiplier. Arrow keys move 1%, Home/End select 0/100, and R/right-click **disable** the override to restore each distinct original raw CFG `Chance`.
- Unchecked defaults to `DEFAULT` in muted text, preserves the current edit for re-enable, and leaves all source rows unmodified unless the independent global Medical Drops control is changed. No single source percentage can represent the same SID across role/rank/difficulty source rows (104 entries with differing Chances); therefore never display a fabricated shared baseline.
- Checked numbers use the existing yellow modified treatment; keep inactive rows visually disabled. Unchanged source gates, native item counts and other loot packages remain outside this editor. 100% guarantees only that an *eligible, executed Chance entry* passes its roll; it does not add a missing SID to an NPC role pool or guarantee one on every corpse.
- Existing saved `npcConsumableChances[*].multiplier` values remain loadable and preserve their 0–2× source-relative semantics exactly; while loaded they visibly use `×`, not a misleading `%`. Moving a rail or pressing an arrow converts that item to the literal percentage format, persisted as `chancePercent` (1% increments). See `docs/generators/NPC-CONSUMABLE-CHANCE-FIRST-PASS-2026-11-15.md`.


### 2026-11-15 — NPC SmartLoot semantic and compact layout reconciliation

- `NpcLootLoadout` remains a **single compact board**; it is **784 DIP** high (previously 836). The source-consumable 3-column / 3+3+4 Chance section begins at **Y=614 DIP**, immediately after the untouched 88-DIP corpse MOD ITEMS card at Y=515. No new full-width editor, floating panel or redundant reference-value copy.
- The top section is explicitly titled **CORPSE SMART LOOT**. Its three native source-list choices have short, permanent captions **MED + AMMO**, **WATER**, **NONE** under small original licensed source icons. These are mutually exclusive **package selections**, not item-drop chance percentages. The same original `loot.npcCorpseBonus` choice ID and three source values remain; there are no invented combinations.
- Two adjacent compact sliders are reordered to **BONUS AMMO QTY** (left, directly above its samples) and **STANDARD MED** (right). The first scales only the optional `NPC_Ammo_Smart` stack counts and stays disabled with WATER/NONE; the second continues scaling standard human consumable-generator medical Chance in **every** corpse package state. Their IDs, slider ranges, original source writers and saved preset keys are unchanged.
- The read-only **BONUS AMMO STACKS** preview keeps all **nine** source/rank samples but uses 29-DIP tiles with 31-DIP row pitch inside a 124-DIP card instead of a 172-DIP card. Values use disabled muted styling, **never** modified yellow when the corresponding bonus package is inactive. The compact 130-DIP dropped weapon condition card follows at Y=374; no overlaps or source-field changes intended.
- The `parameters.json` label/rationale fields now distinguish **bonus package selection**, **quantity** of bonus ammunition and **standard NPC medical source-Chance multiplier**. `tools/audit_project_consistency.py` asserts the new captions, geometry and source choice/icon rules. Exact compile, Wine appearance at 1600×900 and in-game outcome remain separate acceptance gates.


### 2026-11-15 — GitHub Actions verification follow-up (native NPC / MOD ITEMS)

- Restore the actual Loot special-generators contract build after CS0165: the single produced ItemGenerator output is checked before binding the local `generated` dictionary, so C# definite assignment is provable. This is a test-only correction; 0–100% literal NPC Chance production values and 104 original source entries remain unchanged.
- The `MOD ITEMS` static audit now inspects the integrated `WorldLootRemovalRadar` sixth lane and `AggregateVisualControl` NPC peer card, their right-click/R/Space/1%-step handlers and current two-way XAML bindings. Removed overlay names and obsolete `MainWindow.xaml.cs` handlers are not a valid live UI contract. Source MOD PAK scope, failure-closed fingerprints, 359 native catalog lock and initial unchecked flags remain enforced.
- The Master visibility test now distinguishes a composite-family member from its own separate visible anchor; `advanced.starvationMechanics` is retained for the `StarvationTimeline` board and is not a duplicate standalone row.
- The Economy production fixture test correctly expects 48 cases (including five roaming-guide feature-gate cases), not its older 47 total. No economy writer or CFG scalar changes.


### 2026-11-15 — Rare generic NPC stock audit source matching

- `tools/audit_generic_npc_rare_trader_21.py` matches all nine real `GenericRareProfiles` C# rows, including the final array entry that legitimately has no trailing comma. It checks the actual `WriteGenericNpcRareTraderStock(enabled, chance, documents)` call instead of a retired no-argument signature. This restores static audit coverage; no merchant CFG writer, RNG behavior, UI control or preset value changes.


### 2026-11-15 — CI rare-trader source parser quoting correction

- The nine-root generic trader audit must compile as Python: its optional C# trailing-comma regex ends with a closed Python raw-string literal (`\),?$'`). Regex-check all nine verified merchant tuples before applying any source/writer assertions. No merchant or loot generator production logic changes.


### 2026-11-15 — Rare trader writer ordering audit follow-up

- The generic-NPC rare-stock audit now checks the real argument-bearing `WriteGenericNpcRareTraderStock(` invocation when comparing call order against `WriteTraderSells`. The prior substring asserted an obsolete no-argument call and stopped the audit before its actual CFG/UI/preset validations. No production behavior changed.


### 2026-11-15 — Eliminate duplicate retired generic stock signature assertion

- Both generic trader audit hook checks now use the same current argument-bearing `WriteGenericNpcRareTraderStock(` signature. A second copy of the stale no-argument assertion was found after the order check. Assert the actual caller arguments separately; retain all nine source-profile, trader-only isolation and preset/UI checks.


### 2026-11-15 — Complete duplicate-audit cleanup

- The previous generic-NPC rare-trader audit unexpectedly contained a second copy of the checks after its first PASS footer, including an obsolete invocation assertion. Remove the duplicate while retaining one complete nine-profile test, source scope verification, writer ordering check and UI/preset checks. The script has one regex parse and one PASS footer again. No gameplay CFG or control logic changed.


### 2026-11-15 — Corpse SmartLoot bonus ammo gate audit correction

- The current NPC bonus-ammo UI lock is **only** `parameter.Id == "loot.npcWeaponAmmoSupply"` when the bonus ammo package is absent. Standard NPC medical Chance remains independent/editable with WATER and NONE. The whole-project audit previously expected an older gate that also locked `loot.npcMedicalChance`; it now asserts the active source behavior without weakening the bonus-gate regression.

## CURRENT 2026-11-17 — ARTIFACT HUNTING: RESPAWN RATE RETIRED

ARTIFACT HUNTING has three cards: SPAWN CHANCE, RARE LUCK, PER SPAWN, plus the RARITY BY ZONE
strip. RESPAWN RATE (`environment.artifactRespawnRate`, spawner `MinCooldown`/`MaxCooldown`) is
removed: field refill follows emissions, so the cooldown had no proven effect. Catalog 405 /
201 visible; old presets with the key load and ignore it. See docs/environment/ARTIFACT-HUNTING.md.

## CURRENT 2026-11-17 — WORLD ITEM SPAWNS: REMOVE LOOSE ARTIFACTS

The REMOVE card has three rows: Detectors, Armor, **Loose Artifacts** (`loot.looseArtifactsRemoved`,
universal checkbox, vanilla OFF). It removes the four fixed Weird artifact spots and the DLC Water Drip
spot; anomaly fields and quest artifacts stay. Catalog 406 / 202 visible. See
docs/generators/LOOSE-ARTIFACT-REMOVAL-2026-11-17.md.

## CURRENT 2026-11-17 — ARTIFACT HUNTING KNOBS · LOOSE LABELS · ARMY MEDKIT ODDS

* ARTIFACT HUNTING: SPAWN CHANCE, RARE LUCK and PER SPAWN are source knobs (DrawSourceKnob, three
  across, 181-DIP cards, ≤ 620 DIP bank) above RARITY BY ZONE. In-dial line: `25% CHANCE`,
  `25% RARE+`; PER SPAWN reads `1 ARTIFACT` / `N ARTIFACTS`. Only changed digits are gold.
* WORLD ITEM SPAWNS → REMOVE rows read **Loose Detectors**, **Loose Armor**, **Loose Artifacts**.
* MEDICAL COMPOSITION → ODDS PER STASH · MEDS draws "—" for a tier whose lists do not contain the item
  at the selected difficulty (Army Medkits: Rare only, Easy only). See STASH-MEDICAL-COMPOSITION.md.

## CURRENT 2026-11-17 — AMMO MIX PER BOX: CALIBERS, NOT PERCENTAGES

AMMO MIX PER BOX is a 76-DIP card with the SNG and NATO bars only. Every segment is one source row
and is labelled with its caliber (SNG: 9×18, 9×19, 5.45, 12 GA; NATO: .45 ACP, 9×19, 5.56, 12 GA);
its width is the weight share. 9×18 and 9×19 share the 9 mm colour and are split by a hairline. No
percentages and no legend (the AMMO TYPE MIX knobs carry the colours). A label that does not fit its
segment is omitted; a zero-weight caliber has no segment. Supersedes the 96-DIP percentage + legend card.

## CURRENT 2026-11-17 — AMMO BOX CONTENT DISTRIBUTION (title)

The caliber card below the AMMO TYPE MIX knobs is titled **AMMO BOX CONTENT DISTRIBUTION**
(formerly AMMO MIX PER BOX). Layout and caliber segments unchanged.

## CURRENT 2026-11-17 — CONSISTENCY PASS

* World Loot catalog labels match the board: Remove Loose Detectors / Remove Loose Armor / Remove Loose
  Artifacts; removal lanes all read "<X> Removed"; World Weapon Density title-cased.
* The Global Anomaly Damage knob is titled GLOBAL MULTIPLIER, the same name as in Damage by Anomaly.
* Stash medical MIN/MAX readouts use the accent marker (ReadoutInk), not hard-coded yellow.
* Help: ARTIFACT HUNTING says "Turn a knob"; AMMO help names AMMO BOX CONTENT DISTRIBUTION.

## CURRENT 2026-11-17 — GLOBAL ANOMALY DAMAGE: ONE PLACE ONLY

`environment.anomalyDamage` is edited only by the GLOBAL MULTIPLIER knob on the DAMAGE BY ANOMALY
board. The former standalone AnomalyGlobalDamage aggregate board (already hidden by IsControlVisible)
is removed from code; selecting GLOBAL shows the DAMAGE BY ANOMALY help.

## CURRENT 2026-11-17 — ARMY MEDKIT: EVERY SOURCE VISIBLE AND EDITABLE

* Stashes → MEDICAL COMPOSITION → ODDS PER STASH · MEDS: BASIC / STANDARD / RARE / **SMART**. SMART is
  the SmartLoot medicine set as a `low–high%` range bar (well stocked → short of meds), grey ticks =
  vanilla range, only changed digits gold.
* Loot → Breakable Containers: new **MEDICAL BOXES** card (181 DIP) under AMMO BOX CONTENT
  DISTRIBUTION: ARMY MEDKIT MIX knob (0–3×) + ARMY MEDKIT PER BOX bars for NEWBIE (—) / EXPERIENCED /
  VETERAN / MASTER. See docs/generators/MEDICAL-BOX-ARMY-MEDKIT-2026-11-17.md.
* Catalog 407 / 202 visible.

## CURRENT 2026-11-17 — STASH SMART LOOT: SMART COLUMNS + SMART LOOT NEED

* Both ODDS tables (STASH LOOT MIX and MEDICAL COMPOSITION) use 4 columns: BASIC / STANDARD / RARE /
  **SMART** (`low–high%` range bar, grey ticks = vanilla range, only changed digits gold). The ADJUST
  ODDS grid keeps the same geometry with an empty 4th column. Supersedes the 2026-11-16 removal.
* New Stashes board **SMART LOOT NEED** (family StashSmartLoot): WHEN STOCKED and WHEN SHORT knobs
  (0–2×, in-dial "N% A SET"), then CHANCE A SET APPEARS with MEDS and AMMO range bars. Mouse wheel works
  on its knobs (and on ARTIFACT HUNTING knobs). Catalog 409 / 204 visible.
* See docs/STASH-SMART-LOOT-NEED.md.

## HISTORICAL 2026-11-17 — NEED BOOST ON/OFF (superseded by SMART LOOT master)

The NPC LOOT NEED BOOST card gets the MOD LOOT SCARCITY checkbox chrome (top-left, caption inset 29).
OFF = the corpse SmartLoot need span stays vanilla; the dial value is kept (dimmed) and returns when ON.
The 0× end label reads FLAT (flat 10%), so "OFF" only means the switch. Space toggles, R resets to 1×
and ON. Preset sidecar `corpseSmartLootNeedBoostEnabled` (written only when OFF; missing = ON).

## CURRENT 2026-11-17 — STASH SMART LOOT: ON/OFF

The SMART LOOT NEED board is titled **STASH SMART LOOT** and starts with the universal checkbox row
"Smart loot in stashes" (`loot.stashSmartLootEnabled`, vanilla ON); the two knobs move down 28 DIP and
dim while it is OFF (requiresToggle). OFF zeroes every stash SmartLoot set. Catalog 410 / 205 visible.

## CURRENT 2026-11-17 — SMART LOOT CONSISTENCY PASS

* Catalog labels match the board: **Extra Loot When Stocked** / **Extra Loot When Low**; help and notes
  say EXTRA LOOT WHEN STOCKED / WHEN LOW and STASH SMART LOOT (not SMART LOOT NEED / WHEN SHORT).
* "Smart loot in stashes" OFF is documented as the 803 ordinary base + 112 audited DLC1 stashes;
  protected/quest stashes and 32 breakable crates keep vanilla SmartLoot.
* `loot.npcSmartLootEnabled` is integrated everywhere: all 12 presets (ON), stock-upgrade hashes,
  baseline special `npcSmartLoot` (WriteCorpseSmartLoot), census 411 / 206 visible, audits.
* Review matrix: docs/STASH-SMART-LOOT-NEED.md → "Consistency review".

## CURRENT 2026-11-17 — STASH SMART LOOT: SMART ODDS CELLS

Between the two EXTRA LOOT knobs and CHANCE A SET APPEARS sits an outlined **SMART ODDS** card ("100% =
GAME ODDS" right): MEDS, AMMO, FOOD & DRINKS, GRENADES keep-odds cells (same chrome as MEDICAL
COMPOSITION cells, 4 across ≥ 520 DIP bank, else 2×2), dimmed while the smart switch is OFF. Basic cells
no longer move the SMART columns; the SMART columns follow SMART ODDS. Stash Gear sort order shifted to
331–337. Catalog 415 / 210 visible.

## CURRENT 2026-11-17 — SMART LOOT GIVES CHECKBOXES (supersedes SMART ODDS cells)

The card between the EXTRA LOOT knobs and CHANCE A SET APPEARS is **SMART LOOT GIVES**: four canonical
`DrawWorldCheckRow` checkboxes — Meds, Ammo, Food & Drinks, Grenades — 4 across at ≥ 520-DIP bank,
else 2×2; no percentages, no "100% = GAME ODDS" caption. Dimmed while the smart switch is OFF.
Ids `loot.stashSmartMeds/Ammo/FoodDrinks/Grenades` (toggles, vanilla ON).

## CURRENT 2026-11-17 — HUMAN TACTICS: COMBAT MINUTE + SHOT GROUP

Left column title **COMBAT MINUTE** with 0 s / 30 s / 60 s axis labels; five rows (label 104 DIP, 22-DIP
track, readout 112 DIP) replace the slider rails. Right column **ENEMY ACCURACY**: silhouette + dashed
vanilla ring + tinted current ring with shot dots. Track, window and silhouette are non-card geometry
(no card hover). Board geometry and heights unchanged. See docs/combat/HUMAN-TACTICS-AND-AWARENESS.md.

Current REMOVE caption spelling: **Loose Binoculars / NVGs** (not the earlier shortened "Binoculars / NVG"). At widths >=560 DIP of card content, WEAPONS/SHUFFLE/REMOVE distribute as 1.25:0.8:1.25. Below 560 DIP the two lower cards share a row; below 400 DIP all three cards stack vertically to retain the full caption without ellipsis. No CFG semantics change.

## 2026-11-24 — Shared Drink Hunger Penalty (current)

In Consumable Effects (`ConsumableMixer`), place one shared native mini-knob **HUNGER GAIN** (`survival.drinkHungerPenalty`, catalog label Hunger From Drinks) in its own **DRINKS** group between WATER and ENERGY DRINK. The group uses the identical rounded frame, fill, border and height as its neighbors. Keep the existing 270-degree compact dial, centered multiplier, hover, reference tick, modified-number gold, keyboard/wheel/right-click reset. Two small live readout rows below the dial show **Regular: +N pts** (Energy Drink, Beer, Vodka and equivalent positive variants; base 10) and **Limited / Kettle beer: +N pts** (base 5), computed using the same nonnegative integer half-up rule as the writer. Only changed digits turn gold. These are CFG hunger points, not difficulty-adjusted runtime measurements. On narrow widths keep WATER above the shared knob and ENERGY DRINK together on the next row; shared measurement matches rendering. Range 0–4x in 0.2x steps, vanilla 1x. The existing `scaleIntegerHalfUpPreserveZero` writer scales the seven positive roots (14 fields) documented in the [2.1 audit](NONFOOD-HUNGER-PENALTIES-AUDIT-2.1.md), preserving integer source format and allowing zero. Water, food, medicine, Weird Kettle relief/independent penalty, duration and passive hunger are unchanged. This supersedes the earlier deferred four-knob proposal; all twelve factory profiles start at neutral 1x to avoid unrequested rebalance. Runtime acceptance pending.

## 2026-11-24 — Independent water relief and energy/alcohol penalty (current)

Supersedes the previous shared drink hunger control. Consumable Effects uses two independently framed native dials between WATER and ENERGY DRINK: WATER / HUNGER RELIEF (`survival.waterHungerRelief`) and ENERGY / ALCOHOL / HUNGER PENALTY (`survival.drinkHungerPenalty`, retained for saved-profile compatibility). Both use 0–4x, 0.2x steps, 1x Vanilla, native hover/reset, centered multiplier and live signed raw hunger points with only modified digits in gold. Wide layouts use four adjacent frames; compact layouts keep water and relief on row one, penalty and energy on row two. Water scales only WaterSatiety1 ValueMin/ValueMax from -10 using signed `scale`; the exact step yields integral signed CFG output. The penalty scales only EnegeticSatiety1 (+10), EnegeticSatiety2 (+5), BeerSatiety1 (+10), VodkaSatiety1 (+10; shared with DvupalovVodka), using `scaleIntegerHalfUpPreserveZero`. All Weird Kettle alternate and composite effects, food, passive hunger, difficulty modifiers and other drink effects are excluded. 0x removes the selected effect; 1x preserves vanilla. Older user profiles retain their penalty setting; missing water defaults to Vanilla. Unmodified prior factory profiles migrate to the new role-specific settings; custom profiles are not overwritten. Raw CFG behavior is documented; game runtime acceptance remains pending.

## 2026-12-06 — Independent weapon base durability (current)

Gear Wear currently renders three native independent 270-degree knobs: ARMOR DURABILITY, WEAR PER SHOT and WEAPON BASE DURABILITY. The latter is `equipment.weaponBaseDurability`, 0.1–2x, step 0.01x, Vanilla 1x. Three evenly sized cells, matching native hover, keyboard/wheel and right-click reset. The old crosshair design is historical. Source: decoded 2.1 base and DLC1 CFG archive SHA-256 `d1f38f28effae06d5009cbf823e268e9fa2db42ab4fdd0f4de4a8b0ef08228a9`. `Data/weapon-base-durability-source.csv` records 112 base + 12 DLC1 concrete weapon item SIDs with resolved effective BaseDurability (1125–4000). Each scales its original value via an explicit ItemPrototypes.cfg BPatch, preserving relative differences including uniques. Skif's pistol and the tutorial PM inherit the ordinary PM's 1500 capacity: the writer emits two literal vanilla preservation overrides only when base durability changes (operation preserveSource), preventing indirect scaling. No templates, melee stubs or internal launchers are scaled. Weapon wear now includes Gun_Sharpshooter_AR_Player_WS (2.5), which overrides the M16 wear parent; other unique weapons trace to already covered wear roots. Wear inventory: 64 base + 11 DLC1, 74 nonzero + one unchanged UA_GLaunch_Player zero; Skif's own zero override remains untouched. The 64 base entries include 22 unique `*_Player_WS` weapons (Lummox, Whip, Gauss Scar, Texas, Cavalier…) that only inherit wear from a patched parent; since 2026-12-21 each gets its own explicit edit with its inherited source value, because a BPatch on a parent is not guaranteed to reach a refkey child at runtime. All 12 factory profiles receive neutral 1x for the new control, leaving existing balance intact; custom presets missing it default to Vanilla. Source counts are verified, runtime inheritance, existing saves and repair behavior still require testing. Equipment writer tests cover independent and combined changes, exclusions and DLC gating. Catalog now 500 controls.

## CURRENT 2026-12-07 — Consumable Effects: compact frameless two-row mini-knobs

Supersedes all earlier per-drink and per-hunger inner-frame/inline-breakpoint layout rules, including the 2026-11-24 four-frame arrangement. Keep the existing outer EFFECT DURATION / SECONDS panel. Its seven short-effect native dials always render as two independently centered rows, using one shared cell width (maximum 148 DIP, 8 DIP horizontal gap; shrink cells to fit narrow widths). Do not stretch the shorter second row across the panel. No inner rounded rectangles, card fills or separate bounding boxes. Row 1: WATER, with WATER BONUS DURATION, STAMINA COST, WATER STAMINA BONUS and HUNGER RELIEF. Row 2: ENERGY / ALCOHOL above HUNGER PENALTY, and ENERGY DRINK centered over NO COST DURATION and -30% COST DURATION. On narrow cells omit the redundant WATER prefix from duration/bonus labels and use Regular / Limited for the penalty footers under their explicit group heading. Keep original 270-degree dials, native angle hit areas, hover and reference markers, wheel/keyboard/right-click interactions and effect colors. Place all secondary readouts beneath the dial scale endpoints in their own cells, centered, muted 9 DIP, 12 DIP line pitch, changed digits only gold. WATER STAMINA BONUS footer shows the live stamina cap; HUNGER RELIEF shows Water: -N pts; HUNGER PENALTY shows Energy / Alcohol: +N pts and Limited Energy: +N pts on separate lines. Header 18 DIP, dial cell 128 DIP, row gap 6 DIP, one footer line reserved for the first row and two for the second. Measurement and painting share these constants so the following medicine bank cannot overlap the footers. No source IDs, values, CFG mapping, preset balance, durations, override behavior or other controls change.

## CURRENT 2026-12-07 — Explicit instant stamina vs regeneration labels

In Consumable Effects, the top three native knobs now read WATER INSTANT STAMINA, ENERGY DRINK INSTANT STAMINA and ENERGY DRINK STAMINA REGEN. The first two retain their exact direct percentage values (38% and 50% vanilla) and live restored stamina-point readouts. The third retains the 0–2x strength multiplier (0.05x steps, vanilla 1x) and gains a centered muted second line inside the dial showing the actual authored regular Energy Drink CFG effect: +200% regen at 1x, +100% at 0.5x, +400% at 2x. The numeric token turns gold only when changed from reference. The projection is the EnergeticStamina ValueMin/ValueMax strength, not a measured stamina-per-second rate or a claim about total regeneration. The normal drink's instant refill and sustained regeneration remain distinct; Limited Energy Drink's separate refill and regeneration strength are not edited, and the existing shared duration coverage stays unchanged. Catalog labels and interaction references match the renamed UI. No source ID, target, range, factory profile, timeline geometry or CFG writer change. The compact frameless 4+3 mini-knob bank below remains unchanged.

## CURRENT 2026-12-22 — TRADER RESTOCK: NAMED TRADERS + STALKERS

* The TRADER RESTOCK board (EXPENSES, under SERVICE PRICES) now holds two stacked economy cards in the standard card geometry: **NAMED TRADERS** (`economy.traderRestockHours`, 1–48 h, vanilla 8 h, `TradeRegenHoursPassed8`) and **STALKERS** (`economy.stalkerRestockDays`, 1–30 days, vanilla 7 days, `TradeRegenDaysPassed7`). The derived "STALKERS YOU TRADE WITH: EVERY N DAYS" line is gone.
* Reason: the stalker days used to follow the hours ratio (7 × h / 8), so 32 h meant 28 days for stalker traders. They are independent now. Board height 48 + 2 × 80 + 14 + 12 DIP; width unchanged.

## CURRENT 2026-12-24 — WORLD ITEM SPAWNS > SHUFFLE: ALL STASHES modes

* SHUFFLE now has four 30-DIP rows: **Attachments**, then an indented **All Stashes** (`loot.worldAttachmentShuffleAllStashes`), then **Blueprints**, then an indented **All Stashes** (`loot.blueprintShuffleAllStashes`). Indented rows sit one checkbox-width (16 DIP) to the right and use the universal checkbox chrome. Each is a catalog `requiresToggle` child of the row above it, so it is disabled and muted while its parent is OFF.
* The SHUFFLE card height matches REMOVE (`WorldShuffleCardHeight` = 155 DIP). WEAPONS keeps 139 DIP. The 1.25 : 0.8 : 1.25 split and the < 560 / < 400 DIP stacking rules are unchanged. The World Placement family has 11 live IDs.
* Meaning: OFF = shuffle between the original spots. ON = every item moves into a random ordinary stash of the same native level. See `docs/generators/STASH-RELOCATION-2026-12-24.md`. Vanilla OFF. All 12 factory profiles are ON. Catalog 504 controls.
* Update the same day: the dependent rows read **Into All Stashes**. They use a 9.6 DIP caption plus a muted 7.4 DIP second line, *random stash, same rank*, which changes to *needs the box above* while the parent is OFF. The indent is 12 DIP.
* While the parent is OFF, a dependent row is drawn unchecked and has no hit target. Turning the parent OFF also clears the child value (`MainViewModel.AllStashesModeIds`), so it cannot come back ON by itself.
* Readability pass (2026-12-24): at content widths >= 560 DIP, WEAPONS / SHUFFLE / REMOVE are three equal columns instead of 1.25 : 0.8 : 1.25. At the 620 DIP cap each is 200 DIP wide, so the indented two-line ALL STASHES rows are never ellipsized. Their caption is 10 DIP and the subline 8 DIP. REMOVE still fits *Loose Binoculars / NVGs* in full. The < 560 / < 400 DIP stacking rules are unchanged.
* GUNS TO FIND spacing (2026-12-24):
  - The label (9.6 DIP) and the value (10.6 DIP) share the top line.
  - The track starts 21 DIP below the row top.
  - The muted qualifier *OF POSSIBLE SPAWNS* (8.2 DIP) sits right-aligned under the track, 38 DIP below the row top. It is no longer squeezed between the value and the track.
  - `WorldDensityExtra` is 30 DIP, so WEAPONS is 155 DIP tall, the same height as SHUFFLE and REMOVE.

## CURRENT 2026-12-24 — MAX HP / MAX STAMINA range 25–300

* `health.maxHP` (CORE HEALTH) and `stamina.maxSP` (Core Stamina) now go up to **300** instead of 200. Min 25, step 5, vanilla 100 and the CFG targets (`Player.VitalParams.MaxHP` + `HealthMechanics FullHP`, `Player.VitalParams.MaxSP`) are unchanged.
* The rulers scale from `parameter.Maximum` and `TickFrequency`, so their geometry is unchanged. Factory profiles and saved presets keep their values, since every old value is inside the new range.

## CURRENT 2026-12-24 — CORE HEALTH > INVULNERABLE

* New checkbox `health.invulnerable`, a CoreHealthDashboard member that is not a separate row. It is drawn inside the MAX HP card, under the title, as the universal checkbox plus a 9.6 DIP bold **INVULNERABLE** caption, which is gold while ON. Hit target: box plus caption.
* While ON, the MAX HP ruler is greyed out and has no drag target (`DrawCoreResourceRuler(..., lockedValue: "9999 HP")`). The value readout shows *9999 HP*, and the stored MAX HP value is kept.
* Writer `WriteInvulnerable` runs after the generic edit-point loop. It overwrites the same two fields MAX HP writes, `Player.VitalParams.MaxHP` and `HealthMechanics FullHP.ConditionValue`, with 9999. Damage itself is not disabled.
* Vanilla OFF; no factory profile uses it (all 12 profiles OFF). Catalog 505.

## CURRENT 2026-12-24 — FATIGUE RATE range 0–0.050

* `survival.sleepinessRate` (FATIGUE RATE ruler) now goes up to **0.050 pts/s**; it was 0.020. Vanilla 0.010, step 0.001 and the CFG target are unchanged. The ruler scales from `parameter.Maximum`.

## CURRENT 2026-12-24 — VAULT HEIGHT: real body-height markers, cm

* The `stamina.vaultMaxHeight` unit is **cm** (1 uu = 1 cm). The range 70–300 and the 1 cm step are unchanged. The game writes only `Player.VaultingParams.MaxObstacleHeight`, inherited from the `[0]` base (Min 70, Max 130).
* The markers replace WAIST 130 / EYES 225 / ABOVE EYES 300, which did not match a human body. The new markers assume a ~180 cm player with eyes at ~165–170 cm:
  * **WAIST 105**
  * **CHEST 130** (vanilla)
  * **HEAD 170**
  * **REACH 230** (overhead reach, the tallest wall a fit person can pull themselves over)
* 230–300 cm is kept as a deliberate "beyond human" range.
* Captions use the 69 DIP row. A caption that would touch its left neighbour drops to the 82 DIP row, replacing the old narrow-only rule for the last label.
* The readout is "N cm (WAIST / CHEST / HEAD / REACH / in-between / beyond human reach)".
* The game's clearance and landing checks (HeightBetweenObjects 123, AboveObstaclesCheckHeight 55, Landing*) stay vanilla.

## CURRENT 2026-12-24 — YOUR WEAPONS > HOLD BREATH

* The YOUR WEAPONS board (`PlayerWeaponProfile`) gains a second row of the same three native knob cells, under a muted 10.2 DIP **HOLD BREATH** caption:
  * **HOLD TIME** (`combat.holdBreathDuration`): 1–12 s, step 0.5, vanilla 4 s.
  * **RECOVERY** (`combat.holdBreathRecovery`): 2–30 s, step 0.5, vanilla 8 s.
  * **OUT-OF-BREATH SWAY** (`combat.holdBreathAfterSway`): 0.1–3×, vanilla 1×.
* Board height 242 → 449 DIP. The row sits 26 DIP below the first. The cell width, 620 DIP cap and knob geometry are unchanged.
* What the writer (`WriteHoldBreath`) changes in `DefaultHoldBreathParams` (ObjHoldBreathParamsPrototypes.cfg):
  * `HoldBreathDrainPerSecond = 100 / HOLD TIME`
  * `HoldBreathRegenPerSecond = 100 / RECOVERY`. The vanilla source value is the malformed literal "12.5.f".
* OUT-OF-BREATH SWAY scales `Duration` of the 18 post-breath IdleSway X/Y/Time effects (vanilla 2–6 s). Those effects are used only by this ladder. Their strength stays vanilla.
* Never changed: MaxStamina 100, the release thresholds 100/75/50/25/10/0 and the 1 s cooldown. Stock upgrades with -75% drain still apply on top.
* Breath hold works only with scopes that allow it (x3 / x4 / x8 and the Gauss scope).
* Vanilla in all 12 factory profiles. Catalog 508.

