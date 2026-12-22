using System.Globalization;
using System.Text.Json;
using TrueCustomDifficulty.Infrastructure;
using TrueCustomDifficulty.Models;
using TrueCustomDifficulty.Services;

namespace TrueCustomDifficulty.ViewModels;

public sealed class ParameterViewModel : ObservableObject
{
    private const double Epsilon = 0.000001;
    private const double PercentageStep = 0.05; // 5 percentage-point UI steps.
    private const double NpcWeaponConditionVanillaMin = 0.25;
    private const double NpcWeaponConditionVanillaMax = 0.50;

    private double _currentNumber;
    private double _currentMinNumber;
    private double _currentMaxNumber;
    private bool _currentBoolean;
    private string _currentText = string.Empty;
    private string _referenceDifficulty;
    private bool _isSelected;
    private bool _drinkDurationOverrideEnabled;
    private bool _medicalOverrideEnabled;
    private Func<double>? _drinkDurationStepProvider;
    private Func<double>? _effectiveDamageMultiplierProvider;
    private Func<bool>? _dependencyEnabledProvider;
    private Func<bool>? _zoneScarcityProvider;
    private Func<bool>? _extraGearOwnsStashWeaponsProvider;
    private Func<bool>? _aggregateModifiedProvider;
    private Func<double>? _dynamicMaximumProvider;
    private Func<double>? _overweightCarryProvider;

    public ParameterDefinition Definition { get; }
    public string Id => Definition.Id;
    public string Label => Definition.Label;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    // Global UI-only mode owned by the visible ConsumableMixer anchor.
    // The flag is saved separately in PresetFile: it has no fake CFG target.
    public bool DrinkDurationOverrideEnabled
    {
        get => _drinkDurationOverrideEnabled;
        set => SetProperty(ref _drinkDurationOverrideEnabled, value);
    }

    // UI-only Medical Items ceiling mode, owned by the bandage visual anchor.
    public bool MedicalOverrideEnabled
    {
        get => _medicalOverrideEnabled;
        set => SetProperty(ref _medicalOverrideEnabled, value);
    }

    public string Description => Definition.Description;
    public string Rationale => string.IsNullOrWhiteSpace(Definition.Rationale) ? Definition.Description : Definition.Rationale;
    // The WHAT IT DOES paragraph contains gameplay rationale only.
    // Editor instructions are a separate, compact section at the bottom of the
    // right-hand pane, immediately ahead of the muted contextual footer.
    // Keep source-backed named-trader category reference in WHAT IT DOES
    // for every clicked Trader Stock checkbox, not just the first anchor cell.
    public string RationaleDisplay =>
        (string.IsNullOrWhiteSpace(Definition.Rationale)
            ? Description.Trim()
            : Definition.Rationale.Trim())
        + (IsTraderSellsMember
            ? Environment.NewLine + Environment.NewLine + TraderStockRationale.NamedCategories
            : string.Empty)
        + (Id == "loot.npcMedicalChance"
            ? Environment.NewLine + Environment.NewLine
              + "Checked Bandage, Medkit, Army Medkit and Anti-Rad rows replace this "
              + "slider for that item; the two never stack. Unchecked items follow this slider."
            : string.Empty)
        + (Id == "loot.worldAmmoCratesRemoved"
            ? Environment.NewLine + Environment.NewLine
              + "MOD ITEMS — WORLD\n"
              + "Affected mods: ZoneWatch; Point of No Return — Backpacks Pack; "
              + "Point of No Return — Repair System; Point of No Return — AR Goggles Pack; "
              + "Point of No Return — Knives Pack.\n"
              + "Removes that share of the mod items added to world stashes and containers: "
              + "0% leaves them, 100% removes them all. Traders, corpses and the five loot "
              + "bars are unchanged. Project Itemization Reborn is not supported."
            : Id == "loot.npcCorpseBonus"
                ? Environment.NewLine + Environment.NewLine
                  + "NEED BOOST\n"
                  + "Bonus packs turn up more often when you are short of that item: 10% when "
                  + "stocked up, up to 70–90% when lacking. OFF keeps a flat 10%, 1× is "
                  + "vanilla, 2× doubles the extra chance (max 100%). SCARCITY still applies.\n"
                  + "STANDARD NPC CONSUMABLE CHANCE — FOOD / DRINKS / MEDICAL\n"
                  + "Each checked item multiplies that item's chance (0–3×, 1× = vanilla, "
                  + "max 100%), so higher ranks still find more. N/E/V/M bars = average "
                  + "chance per player rank: colour = now, outline = vanilla. Food and "
                  + "drinks have no global slider; checked meds replace only their own part "
                  + "of MED DROPS. Water is in the bonus packs. Named NPCs, zombies and "
                  + "stashes are never touched.\n"
                  + "MOD LOOT SCARCITY — CORPSE\n"
                  + "Affected mods: Point of No Return — Backpacks Pack; "
                  + "Point of No Return — Repair System; "
                  + "Point of No Return — Knives Pack.\n"
                  + "Removes that share of the mod items added to human corpses: 0% leaves "
                  + "them, 100% removes them all. Traders, stashes and SMART LOOT are "
                  + "unchanged. Project Itemization Reborn is not supported."
                : string.Empty);

    /// <summary>
    /// Player-facing interaction guide. These entries describe the ACTUAL
    /// visible control grammar, not the internal CFG implementation. Resolve
    /// visual families for both anchors and clicked child parameters so
    /// choosing one handle does not fall back to an unrelated generic hint.
    /// Never include the heading here: XAML owns the single CONTROLS heading.
    /// </summary>
    public string ControlHelp
    {
        get
        {
            if (IsVisualAggregateMember)
            {
                var instruction = VisualAggregateFamily switch
                {
                    "HumanCombatProfile" => "Drag the bottom ring for enemy HP, the left ring for enemy gun damage, or the center for both. The EXPLOSION DAMAGE knob changes blast damage separately.",
                    "EquipmentWearBalance" => "Three independent dials: armor durability, weapon wear per shot, and weapon base durability.",
                    "FlycatcherSlowdown" => "Drag the bottom ring to change movement speed, the left ring for turning speed, or the center to adjust both.",
                    "HungerLadder" => "Use the upper tracks for hunger buildup and the well-fed stamina bonus. Move stage markers for hunger penalties, and use the food sliders below to set how many hunger points each item removes.",
                    "FatigueCurve" => "Set fatigue buildup and Energy Drink relief at the top. Adjust fatigue-stage thresholds and combat penalties below.",
                    "RadiationBalance" => "Adjust radiation buildup, HP damage and natural recovery separately. Select a radiation level on the ring to preview its danger. The estimate assumes no healing.",
                    "StarvationTimeline" => "Set when starvation penalties start, how often damage strikes and how strong each penalty is. The timeline is only a preview.",
                    "ConsumableMixer" => "Set Water and Energy Drink instant stamina gains, lasting buffs and effect durations separately. OVERRIDE LIMITS allows longer durations.",
                    "SleepingDashboard" => "Set when you can sleep, the minimum hours and how much HP and stamina you regain when you wake up.",
                    "CoreHealthDashboard" => "Set MAX HP and PASSIVE HP REGEN at the top. REGEN DELAY, REGEN STRENGTH and LOW-HP RECOVERY RATE use separate tracks.",
                    "StaminaCore" => "Set MAX STAMINA and STAMINA REGEN at the top. VAULT HEIGHT below controls how high you can vault. MAX CARRY WEIGHT is now on the Overweight System graph.",
                    "OverweightThresholds" => "Set MAX CARRY WEIGHT on the top slider to rescale the kilogram axis. Drag gold graph nodes to change load-penalty thresholds. Four cards below update their kilograms and penalties live; stages stay in order.",
                    "WaterStaminaPressure" => "Drag the MEDIUM WATER or DEEP WATER track separately.",
                    "SevereFatiguePenaltyBoard" => "Enable severe-fatigue mechanics, then drag each of the five vertical penalty equalizer bars independently.",
                    "MasterLowHealth" => "Enable low-health mechanics and turn the HEALTH RECOVERY LOSS knob: how much slower HP regenerates while your health is low.",
                    "MasterRadiationPenalty" => "Enable the heavy-radiation stamina penalty, then choose how much extra stamina actions cost while it applies.",
                    "MasterMedicalHealing" => "Switch HEALING ITEM EFFICIENCY REDUCTION on or off; adjust the Bandage, Medkit or Army Medkit healing tracks independently.",
                    "CouponFlow" => "Drag STARTING COUPONS to change your new-game wallet. Main and side quest payouts are separate.",
                    "TradingDashboard" => "PRICES TRADERS PAY controls selling; PRICES YOU PAY controls buying. The lower tracks handle sellable condition and broken-gear value.",
                    "RepairCurve" => "Drag one reputation point up or down to set its repair price; neighbouring points keep their order.",
                    "ServiceCostsBoard" => "Adjust guide travel, upgrades and repairs separately. Discounts and reputation may still affect final prices.",
                    "ItemWeightBoard" => "Adjust ammunition, food and medicine, weapons or armor weight independently.",
                    "ZoneWeather" => "RANDOM EMISSIONS and STORMS: turn up for more frequent bad weather, down for fewer events, or 0× to turn off random occurrences (not story events). TIME TO FIND COVER sets how many seconds you get after the warning. ONE EMISSION shows the warning, the blast, the aftermath and when NPCs leave shelter.",
                    "FallDamage" => "Turn DAMAGE TAKEN: 100% = the game's fall damage, 50% = half, 0% = falls never hurt.",
                    "TraderRestock" => "Drag RESTOCK EVERY to set how many in-game hours traders wait before restocking. The line under it shows the stalkers you trade with.",
                    "LairPopulation" => "Turn HUMAN CAMPS or MUTANT NESTS to set how many enemies their lairs hold. The counts below show a real camp or nest across Newbie, Experienced, Veteran and Master ranks. The larger RESPAWN TIME dial shows how long a typical lair takes to fill; below it are half-full and after-wipe times. Higher = slower refill.",
                    "HumanTactics" => "COMBAT MINUTE: each row is one minute of a fight. Drag a row's marker left for more GRENADES, SUPPRESSION, FLANKING, PUSH or CAMPING PENALTY, right for fewer (hollow = vanilla, shaded = random window). ENEMY ACCURACY: drag the ring; tighter = more of their bullets hit you (dashed = vanilla).",
                    "HumanAwareness" => "Radar, enemy in the centre facing up: drag the vision tip (SIGHT), the footstep circle (HEARING) or the end of the outer ring (MEMORY). FOG VISIBILITY = how much they still see in fog; RAIN / THUNDER NOISE = how much the weather hides your noise. Mutants are not changed.",
                    "ArtifactHunting" => "Turn a knob: SPAWN CHANCE (odds a field actually grows an artifact when it refills), RARE LUCK (how often a find is rare or epic, shown per zone below) and PER SPAWN (how many drop at once). Quest and unique artifacts are not changed.",
                    "AnomalySpecialEffects" => "Adjust Glass Shards bleeding and Psy drain independently. Their other damage effects remain separate.",
                    "NpcLootLoadout" => "SCARCITY thins the food, drinks, meds and SMART LOOT packs on ordinary corpses, not weapons. R resets the board, NEED BOOST and the item rows; MOD LOOT SCARCITY resets on its own (R with it selected).",
                    ZoneScarcityPolicy.Family => "Click VANILLA, HARD, BRUTAL or CUSTOM. The table shows how much of the vanilla amount is left at each of your ranks. On CUSTOM drag any bar, or click it and use the arrow keys; the first time it starts from the level you had. While the curve is on, the flat supply and quest coupon boards are grey; their saved settings return on VANILLA.",
                    "WorldLootLayout" => "Shuffle weapons, attachments and blueprints separately. Remove loose armor, loose detectors or the fixed loose artifacts on their own; quest rewards and anomaly fields stay. GUNS TO FIND sets how many loose guns appear with weapon shuffle on (0% still keeps one of each model).",
                    "StashContentMix" => "ADJUST ODDS: each cell keeps X% of the vanilla odds for that kind of loot in that stash tier (100% = vanilla, 0% = never); Basic GRENADES and Rare COUPONS set the real chance per stash. ODDS PER STASH shows the result. SUPPLY REDUCTION lowers the odds of all supplies; AMMO AMOUNT and RGD-5 AMOUNT change how much you get.",
                    "StashMedicalComposition" => "ADJUST ODDS: each item keeps X% of the vanilla odds in every stash (100% = vanilla, 0% = never); ODDS PER STASH · MEDS shows the result per tier. QUANTITY sets Medkit and Army Medkit MIN/MAX stack sizes.",
                    "StashSmartLoot" => "Checkbox: smart loot ON/OFF in ordinary stashes. EXTRA LOOT WHEN STOCKED / WHEN LOW: how often a set appears when you have enough or run low. SMART LOOT GIVES: which items it may give. Bars = chance a set appears (grey tick = vanilla).",
                    "StashGear" => "BONUS GEAR COVERAGE chooses how many stashes can get extra gear; PRIORITY favors item kinds; BONUS CHANCE is the chance per item. Quest and unique loot are protected.",
                    "AmmoDistribution" => "AMMO/GRENADES change box quantities; AMMO TYPE MIX controls calibers. FOOD/DRINK BOXES: select NEWBIE for relative Weight (not drop chance), or EXP/VET/MASTER for exact Chance in 10% steps. Knobs show literal 0–100% and the rank preview uses individual Chance tracks, not fake combined probability.",
                    "BreakableBoxYields" => "Drag the ammo or grenade yield track to change only that box's contents.",
                    "PlayerWeaponProfile" => "Turn WEAPON DAMAGE, HEADSHOT DAMAGE and JAM RATE independently. Scroll or use arrow keys for fine adjustments.",
                    "HumanGroupSizeRadar" => "Drag each player-rank track to change that rank's maximum human squad size.",
                    _ => "Select a setting and click or drag its control. Each active handle edits its own value."
                };
                return instruction + Environment.NewLine
                    + "Right-click a control to reset it; R resets the whole board.";
            }

            if (IsDrunkennessMember)
                return "Drag BEER or VODKA to change that drink's intoxication strength. The stages update in the preview."
                    + Environment.NewLine + "Right-click one drink to reset it; R resets both.";
            if (IsBleedingCurveMember)
                return "BLEEDING SEVERITY and NATURAL RECOVERY control bleeding strength and how quickly it fades. On the BLEEDING DAMAGE PROFILE, drag the LOW/MEDIUM/SEVERE damage handles or the Medium/Severe threshold markers."
                    + Environment.NewLine + "The three stage cards below only show thresholds and HP per tick."
                    + Environment.NewLine + "Right-click one handle to reset it; R resets all seven bleeding settings.";

            if (IsActionCostMember)
                return "Drag an action's track to change how much stamina that move costs."
                    + Environment.NewLine + "Right-click one track to reset it; R resets all Stamina Usage actions.";
            if (IsExhaustionRecoveryMember)
                return "On the STAMINA THRESHOLDS ruler, drag the top marker to choose when sprint stops, or the bottom marker to choose when the low-stamina boost starts. The ruler uses 100 stamina by default and expands when MAX STAMINA exceeds 100; each marker keeps its own limit."
                    + Environment.NewLine + "Aiming, exhaustion delay and low-stamina boost stay independent. Right-click one marker to reset it; R resets all.";
            if (IsMedicalHealingMember)
                return "Each medicine has HEAL, BLEED and TIME columns; four RAD columns (Scientific, Anti-Rad, Beer, Vodka) set radiation removal."
                    + Environment.NewLine + "Drag a column to adjust it. Right-click one column to reset it; R resets the board. FOOD HEALING is separate.";
            if (IsWorldLootRemovalMember)
                return "Drag a vertical removal bar. MOD ITEMS is the sixth lane and has its own checkbox; disabled values have no effect."
                    + Environment.NewLine + "Right-click one bar to reset it; R resets the five loot bars. MOD ITEMS resets on its own when selected.";
            if (IsMutantDropMember)
                return "Drag a mutant's track to change its part-drop chance."
                    + Environment.NewLine + "Right-click one species to reset it; R resets all fourteen.";
            // GLOBAL lives on the DAMAGE BY ANOMALY board (no separate board).
            if (IsIndividualAnomalyDamageMember || Id == "environment.anomalyDamage")
                return "Each bar sets an anomaly's BASE damage (tick = vanilla). EFFECTIVE includes GLOBAL ANOMALY DAMAGE, before your protection."
                    + Environment.NewLine + "Turn GLOBAL in the same card. Right-click one bar to reset it; R resets the whole board.";
            if (IsItemPriceScalerMember)
                return "Drag a category's price track to tune its multiplier."
                    + Environment.NewLine + "Right-click one category to reset it; R resets the whole board.";
            if (IsMutantHealthMember)
                return "Each species card has a health track (multiplier and resulting HP on its top line), then one knob per attack and ability with its real wait in seconds. Drag a knob up or right, or use the wheel, to make that move come back sooner. SPECIAL MOVES paces growls, shields and knockdown attacks for the whole fight; the bright tick on a knockdown knob is its limit."
                    + Environment.NewLine + "Right-click one track or knob to reset it; R resets the whole board.";
            if (IsHumanGroupSizeMember)
                return "Drag NEWBIE, EXPERIENCED, VETERAN or MASTER to set that rank's maximum human squad size."
                    + Environment.NewLine + "Right-click one rank to reset it; R resets all four.";
            if (Id is "survival.waterRegenDuration" or "survival.energyFullCostDuration" or "survival.energyPartialCostDuration")
                return "Drag the short effect to change its real duration. Its main drink effect sets the upper limit.";
            if (IsMutantGroupSizeMember)
                return "Drag the track for a mutant species; its four player-rank squad caps update together."
                    + Environment.NewLine + "Right-click one species to reset it; R resets all fourteen.";

            if (IsTraderSellsMember || IsTraderSupply)
                return "Pick a trader type, then drag a category's rail: 100% keeps vanilla odds for those offers, lower makes them rarer, 0% removes the category. AMMO / MEDICAL SUPPLY change stack sizes for every trader; where a stack is already 1 a lower supply makes the offer rarer instead. RARE GEAR (STALKERS only): chance to offer one rare item, occasionally two (8% chance of a second); 0% = off."
                    + Environment.NewLine + "Right-click a rail to reset it; R resets the board. CLEAR removes restrictions left by older presets.";
            if (IsRange)
                return "Drag MIN or MAX to choose the range. Arrow keys make small changes; Home/End jump to the limits."
                    + Environment.NewLine + "Right-click the range to reset it.";
            if (IsChoiceSlider)
                return "Click or drag to pick an option. Arrow keys cycle through the choices."
                    + Environment.NewLine + "Right-click to reset it.";
            if (IsToggle)
                return "Click to turn the rule ON or OFF. Press Space when the switch is focused."
                    + Environment.NewLine + "Right-click to reset it.";
            return "Click or drag the track to tune the value. Arrow keys adjust it in small steps; Home/End jump to its limits."
                + Environment.NewLine + "Right-click the track to reset it.";
        }
    }
    // Right-hand panel view. A clicked NPC LOOT card shows its own
    // gamer-facing title, text and control hint and hides the technical
    // value / logic / interaction sections; null = the parameter itself.
    private NpcLootCard? _panelCard;
    public NpcLootCard? PanelCard
    {
        get => _panelCard;
        set
        {
            if (ReferenceEquals(_panelCard, value))
                return;
            _panelCard = value;
            OnPropertyChanged(nameof(PanelCard));
            RaisePanelChanged();
        }
    }
    public string PanelTitle => _panelCard?.Title ?? OwnPanelTitle ?? Label;

    // Board anchors carry the board name as their catalog label; the panel
    // names the control that was actually clicked, like its siblings.
    private string? OwnPanelTitle => Id switch
    {
        "health.bandageHealing" => "Bandage Healing",
        "stamina.sprintCost" => "Sprint Stamina Cost",
        "economy.consumableCost" => "Consumable Cost",
        "environment.electroAnomalyDamage" => "Electro Base Damage",
        "loot.mutant.blindDogChance" => "Blind Dog Part Chance",
        "alife.humanGroupSize.newbie" => "Newbie Human Group Size",
        "alife.mutantSpawn.bloodsucker" => "Bloodsucker Spawn",
        _ => null
    };
    public string PanelRationale => _panelCard?.Text ?? RationaleDisplay;
    public string PanelControlHelp => _panelCard?.Controls ?? ControlHelp;
    public bool PanelHasValueMeaning => _panelCard is null && HasValueMeaning;
    public bool PanelHasLogic => _panelCard is null && HasLogic;
    public bool PanelHasInteraction => _panelCard is null && HasInteraction;
    public bool PanelHasEffectiveDamage => _panelCard is null && HasEffectiveDamage;
    public bool PanelHasCooldownTimes => _panelCard is null && CooldownTimes.Length > 0;

    /// <summary>Mutant move knob: its move in real seconds.</summary>
    public string CooldownTimes
    {
        get
        {
            foreach (var (family, _, move) in MutantAggressionPolicy.MoveKnobs)
            {
                if (Id == MutantAggressionPolicy.MoveId(family, move))
                    return move.Name + " " + MutantAggressionPolicy.Seconds(
                        MutantAggressionPolicy.MoveSeconds(family, move, CurrentNumber, ReferenceNumber));
            }
            return string.Empty;
        }
    }

    /// <summary>Panel value of a move knob, e.g. "claw every 2.5 s".</summary>
    private string? MutantMoveDisplay()
    {
        if (!Id.StartsWith(MutantAggressionPolicy.MovePrefix, StringComparison.Ordinal))
            return null;
        foreach (var (family, _, move) in MutantAggressionPolicy.MoveKnobs)
        {
            if (Id == MutantAggressionPolicy.MoveId(family, move))
                return move.Name + " every " + MutantAggressionPolicy.Seconds(
                    MutantAggressionPolicy.MoveSeconds(family, move, CurrentNumber, ReferenceNumber));
        }
        return null;
    }

    private void RaisePanelChanged()
    {
        OnPropertyChanged(nameof(PanelTitle));
        OnPropertyChanged(nameof(PanelRationale));
        OnPropertyChanged(nameof(PanelControlHelp));
        OnPropertyChanged(nameof(PanelHasValueMeaning));
        OnPropertyChanged(nameof(PanelHasLogic));
        OnPropertyChanged(nameof(PanelHasInteraction));
        OnPropertyChanged(nameof(PanelHasEffectiveDamage));
        OnPropertyChanged(nameof(PanelHasCooldownTimes));
    }

    public string Logic => Definition.Logic;
    public bool HasLogic => !string.IsNullOrWhiteSpace(Logic);
    public string Interaction => Definition.Interaction;
    public bool HasInteraction => !string.IsNullOrWhiteSpace(Interaction);
    // Economy is a three-section dashboard in the UI. Its original catalog
    // groups remain untouched for native CFG provenance and preset round-trips.
    public string Group => Id == "environment.anomalyDamage"
        ? "Damage by Anomaly"
        : Definition.Tab != "economy" ? Definition.Group : Id switch
    {
        "economy.startingMoney" or "economy.mainQuestReward"
            or "economy.sideQuestReward" or "economy.buyCondition"
            or "economy.sellCondition" or "economy.traderMinBuyCondition"
            or "economy.itemValueFloor" => "MONEY FLOW",
        "economy.consumableCost" or "economy.ammoCost" or "economy.armorCost"
            or "economy.weaponCost" or "economy.artifactCost"
            or "economy.mutantPartValue" or "economy.traderAmmoStock"
            or "economy.medicStock" => "MARKET",
        _ => "EXPENSES"
    };
    public string Control => Definition.Control;
    public string SupportStatus => Definition.Support.Status;
    public IReadOnlyList<ChoiceOptionViewModel> ChoiceOptions { get; }
    public IReadOnlyList<VanillaMarkerViewModel> ChoiceMarkers { get; }
    public IReadOnlyList<VanillaMarkerViewModel> VanillaMarkers { get; }
    public bool IsSlider => Control == "slider";
    public bool IsRange => Control == "range";
    public bool IsToggle => Control == "toggle";
    // The only string-valued gameplay control is rendered as a discrete slider.
    public bool IsChoiceSlider => Control == "choiceSlider";

    private static readonly HashSet<string> MutantDropParameterIds = new(StringComparer.Ordinal)
    {
        "loot.mutant.blindDogChance",
        "loot.mutant.bloodsuckerChance",
        "loot.mutant.boarChance",
        "loot.mutant.burerChance",
        "loot.mutant.catChance",
        "loot.mutant.chimeraChance",
        "loot.mutant.controllerChance",
        "loot.mutant.deerChance",
        "loot.mutant.fleshChance",
        "loot.mutant.poltergeistChance",
        "loot.mutant.pseudodogChance",
        "loot.mutant.pseudogiantChance",
        "loot.mutant.snorkChance",
        "loot.mutant.tushkanChance"
    };

    public bool IsMutantDropMember => MutantDropParameterIds.Contains(Id);
    public bool IsMutantDropAnchor => Id == "loot.mutant.blindDogChance";

    private static readonly HashSet<string> IndividualAnomalyDamageParameterIds = new(StringComparer.Ordinal)
    {
        "environment.electroAnomalyDamage",
        "environment.chemicalAnomalyDamage",
        "environment.fireAnomalyDamage",
        "environment.carouselAnomalyDamage",
        "environment.toxicCloudDamage",
        "environment.steamAnomalyDamage",
        "environment.clickerHealthDamage",
        "environment.razorHealthDamage",
        "environment.soapBubbleHealthDamage",
        "environment.fireballHealthDamage"
    };

    public bool IsIndividualAnomalyDamageMember => IndividualAnomalyDamageParameterIds.Contains(Id);
    public bool IsIndividualAnomalyDamageAnchor => Id == "environment.electroAnomalyDamage";

    private static readonly HashSet<string> WorldLootRemovalParameterIds = new(StringComparer.Ordinal)
    {
        "loot.worldAmmoCratesRemoved",
        "loot.worldF1GrenadeBoxes",
        "loot.worldFoodDrinkCratesRemoved",
        "loot.worldMedicalCratesRemoved",
        "loot.looseWorldLootRemoved"
    };

    public bool IsWorldLootRemovalMember => WorldLootRemovalParameterIds.Contains(Id);
    public bool IsWorldLootRemovalAnchor => Id == "loot.worldAmmoCratesRemoved";
    public bool IsTraderBuysMember => Id.StartsWith(TraderBuysPolicy.Prefix, StringComparison.Ordinal);
    public bool IsTraderBuysAnchor => Id == TraderBuysPolicy.AnchorId;
    /// <summary>TRADER STOCK partial odds of this category (set by MainViewModel).</summary>
    public Func<double>? SellOddsProvider { get; set; }

    public void RefreshCurrentDisplay() => OnPropertyChanged(nameof(CurrentDisplay));

    public bool IsTraderSellsMember => Id.StartsWith(TraderSellsPolicy.Prefix, StringComparison.Ordinal);
    public bool IsTraderSupply => Id is "economy.traderAmmoStock" or "economy.medicStock";
    public bool IsTraderSellsAnchor => Id == TraderSellsPolicy.AnchorId;

    private static readonly HashSet<string> MedicalHealingParameterIds = new(StringComparer.Ordinal)
    {
        "health.bandageHealing",
        "health.medkitHealing",
        "health.armyMedkitHealing",
        "health.ecoMedkitHealing",
        "health.foodHealing",
        "health.bandageHealTime",
        "health.medkitHealTime",
        "health.armyMedkitHealTime",
        "health.ecoMedkitHealTime",
        // Each bleeding source is a directly editable right-hand sub-bar
        // within the same Medical Items visual, not a second top-level card.
        "health.bandageBleeding",
        "health.medkitBleeding",
        "health.armyMedkitBleeding",
        "health.ecoMedkitBleeding",
        // Scientific Medkit and Anti-Rad radiation removal now live in the
        // compact right-hand group inside the same MEDICAL ITEMS board.
        "health.ecoMedkitAntirad",
        "health.antiRadRadiation",
        "health.beerRadiationRemoval",
        "health.vodkaRadiationRemoval"
    };

    public bool IsMedicalHealingMember => MedicalHealingParameterIds.Contains(Id);
    public bool IsMedicalHealingAnchor => Id == "health.bandageHealing";

    private static readonly HashSet<string> ActionCostParameterIds = new(StringComparer.Ordinal)
    {
        "stamina.sprintCost", "stamina.jumpCost", "stamina.vaultCost",
        "stamina.meleeNormalCost", "stamina.meleeStrongCost",
        "stamina.butstockCost"
    };

    private static readonly HashSet<string> ExhaustionRecoveryParameterIds = new(StringComparer.Ordinal)
    {
        "stamina.aimRegenCoef", "stamina.sprintDisableThreshold",
        "stamina.sprintRecoveryDelay", "stamina.lowRecoveryThreshold",
        "stamina.lowRecoveryStrength", "stamina.lowRecoveryDuration"
    };

    public bool IsActionCostMember => ActionCostParameterIds.Contains(Id);
    public bool IsActionCostAnchor => Id == "stamina.sprintCost";
    public bool IsExhaustionRecoveryMember => ExhaustionRecoveryParameterIds.Contains(Id);
    public bool IsExhaustionRecoveryAnchor => Id == "stamina.sprintDisableThreshold";

    private static readonly HashSet<string> ItemPriceScalerParameterIds = new(StringComparer.Ordinal)
    {
        "economy.consumableCost",
        "economy.ammoCost",
        "economy.armorCost",
        "economy.weaponCost",
        "economy.artifactCost",
        "economy.mutantPartValue"
    };

    public bool IsItemPriceScalerMember => ItemPriceScalerParameterIds.Contains(Id);
    public bool IsItemPriceScalerAnchor => Id == "economy.consumableCost";

    private static readonly HashSet<string> MutantHealthParameterIds = new HashSet<string>(StringComparer.Ordinal)
    {
        "combat.mutantHealth.bloodsucker",
        "combat.mutantHealth.chimera",
        "combat.mutantHealth.deer",
        "combat.mutantHealth.pseudogiant",
        "combat.mutantHealth.pseudodog",
        "combat.mutantHealth.burer",
        "combat.mutantHealth.bayun",
        "combat.mutantHealth.controller",
        "combat.mutantHealth.blinddog",
        "combat.mutantHealth.boar",
        "combat.mutantHealth.flesh",
        "combat.mutantHealth.poltergeist",
        "combat.mutantHealth.snork",
        "combat.mutantHealth.tushkan",
    }.Concat(MutantAggressionPolicy.ParameterIds) // same board, one card per species
        .ToHashSet(StringComparer.Ordinal);

    public bool IsMutantHealthMember => MutantHealthParameterIds.Contains(Id);
    public bool IsMutantHealthAnchor => Id == "combat.mutantHealth.bloodsucker";

    private static readonly HashSet<string> HumanGroupSizeParameterIds = new(StringComparer.Ordinal)
    {
        "alife.humanGroupSize.newbie",
        "alife.humanGroupSize.experienced",
        "alife.humanGroupSize.veteran",
        "alife.humanGroupSize.master"
    };

    public bool IsHumanGroupSizeMember => HumanGroupSizeParameterIds.Contains(Id);
    public bool IsHumanGroupSizeAnchor => Id == "alife.humanGroupSize.newbie";

    private static readonly HashSet<string> MutantGroupSizeParameterIds = new(StringComparer.Ordinal)
    {
        "alife.mutantSpawn.bloodsucker",
        "alife.mutantSpawn.blindDog",
        "alife.mutantSpawn.flesh",
        "alife.mutantSpawn.controller",
        "alife.mutantSpawn.poltergeist",
        "alife.mutantSpawn.snork",
        "alife.mutantSpawn.boar",
        "alife.mutantSpawn.chimera",
        "alife.mutantSpawn.bayun",
        "alife.mutantSpawn.tushkan",
        "alife.mutantSpawn.ratSwarm",
        "alife.mutantSpawn.burer",
        "alife.mutantSpawn.pseudodog",
        "alife.mutantSpawn.deer"
    };

    public bool IsMutantGroupSizeMember => MutantGroupSizeParameterIds.Contains(Id);
    public bool IsMutantGroupSizeAnchor => Id == "alife.mutantSpawn.bloodsucker";

    private static readonly HashSet<string> BleedingCurveParameterIds = new(StringComparer.Ordinal)
    {
        "survival.bleedingSeverity",
        "survival.bleedingRecovery",
        "survival.bleedingLowDamage",
        "survival.bleedingMediumDamage",
        "survival.bleedingStrongDamage",
        "survival.bleedingMediumThreshold",
        "survival.bleedingStrongThreshold"
    };

    public bool IsBleedingCurveMember => BleedingCurveParameterIds.Contains(Id);
    public bool IsBleedingCurveAnchor => Id == "survival.bleedingSeverity";

    private static readonly Dictionary<string, string> VisualAggregateFamilyByParameterId = new(StringComparer.Ordinal)
    {
        // Remaining paired gameplay controls: independent raw CFG axes in one semantic panel.
        ["stamina.maxSP"] = "StaminaCore",
        ["stamina.regeneration"] = "StaminaCore",
        ["stamina.waterMediumDrain"] = "WaterStaminaPressure",
        ["stamina.waterStrongDrain"] = "WaterStaminaPressure",
        ["stamina.overweightLightThreshold"] = "OverweightThresholds",
        ["stamina.overweightMediumThreshold"] = "OverweightThresholds",
        ["stamina.overweightHeavyThreshold"] = "OverweightThresholds",
        ["stamina.overweightCriticalThreshold"] = "OverweightThresholds",
        ["survival.sleepinessRate"] = "FatigueCurve",
        ["survival.sleepLowThreshold"] = "FatigueCurve",
        ["survival.sleepMediumThreshold"] = "FatigueCurve",
        ["survival.sleepStrongThreshold"] = "FatigueCurve",
        ["survival.energyDrinkFatigueRelief"] = "FatigueCurve",
        ["survival.fatigueLowAimPenalty"] = "FatigueCurve",
        ["survival.fatigueMediumAimPenalty"] = "FatigueCurve",
        ["survival.fatigueStrongAimPenalty"] = "FatigueCurve",
        ["survival.fatigueMediumReloadPenalty"] = "FatigueCurve",
        ["survival.fatigueStrongReloadPenalty"] = "FatigueCurve",

        ["equipment.armorDurability"] = "EquipmentWearBalance",
        ["equipment.weaponWearPerShot"] = "EquipmentWearBalance",
        ["equipment.weaponBaseDurability"] = "EquipmentWearBalance",

        ["combat.npcHealth"] = "HumanCombatProfile",
        ["combat.npcWeaponDamage"] = "HumanCombatProfile",

        ["combat.playerWeaponDamage"] = "PlayerWeaponProfile",
        ["combat.playerHeadshotMultiplier"] = "PlayerWeaponProfile",
        ["combat.weaponJamming"] = "PlayerWeaponProfile",

        ["health.maxHP"] = "CoreHealthDashboard",
        ["health.baseRegen"] = "CoreHealthDashboard",
        ["health.regenDelay"] = "CoreHealthDashboard",
        ["health.regenerationScalar"] = "CoreHealthDashboard",
        ["health.lowHealthRegen"] = "CoreHealthDashboard",

        ["advanced.fatigueMechanics"] = "SevereFatiguePenaltyBoard",
        ["survival.severeFatigueMaxStamina"] = "SevereFatiguePenaltyBoard",
        ["survival.severeFatigueCarryWeight"] = "SevereFatiguePenaltyBoard",
        ["survival.severeFatigueRecoil"] = "SevereFatiguePenaltyBoard",
        ["survival.severeFatigueAimSway"] = "SevereFatiguePenaltyBoard",
        ["survival.severeFatigueDispersion"] = "SevereFatiguePenaltyBoard",

        ["advanced.masterEffectModifierMechanics"] = "MasterMedicalHealing",
        ["health.masterBandageModifier"] = "MasterMedicalHealing",
        ["health.masterMedkitModifier"] = "MasterMedicalHealing",
        ["health.masterArmyMedkitModifier"] = "MasterMedicalHealing",

        ["advanced.lowHealthMechanics"] = "MasterLowHealth",
        ["health.masterLowHealthPenalty"] = "MasterLowHealth",

        ["advanced.radiationMechanics"] = "MasterRadiationPenalty",
        ["survival.radiationStaminaDrainPenalty"] = "MasterRadiationPenalty",

        ["survival.waterInstantStaminaRestore"] = "ConsumableMixer",
        ["survival.energyDrinkInstantStaminaRestore"] = "ConsumableMixer",
        ["survival.waterStaminaEffectStrength"] = "ConsumableMixer",
        ["survival.waterStaminaCostReduction"] = "ConsumableMixer",
        ["survival.energyDrinkStaminaRecoveryStrength"] = "ConsumableMixer",
        ["survival.waterEffectDuration"] = "ConsumableMixer",
        ["survival.waterRegenDuration"] = "ConsumableMixer",
        ["survival.energyFullCostDuration"] = "ConsumableMixer",
        ["survival.energyPartialCostDuration"] = "ConsumableMixer",
        ["survival.waterHungerRelief"] = "ConsumableMixer",
        ["survival.drinkHungerPenalty"] = "ConsumableMixer",
        ["survival.energyDrinkEffectDuration"] = "ConsumableMixer",
        ["survival.vodkaEffectDuration"] = "ConsumableMixer",
        ["survival.beerEffectDuration"] = "ConsumableMixer",
        ["survival.magicVodkaEffectDuration"] = "ConsumableMixer",
        ["survival.vincaBleedRecovery"] = "ConsumableMixer",
        ["survival.vincaDuration"] = "ConsumableMixer",
        ["survival.herculesCarryBonus"] = "ConsumableMixer",
        ["survival.herculesDuration"] = "ConsumableMixer",
        ["survival.psiBlockRecovery"] = "ConsumableMixer",
        ["survival.psiBlockDuration"] = "ConsumableMixer",

        ["survival.sleepEligibilityThreshold"] = "SleepingDashboard",
        ["survival.minimumSleepHours"] = "SleepingDashboard",
        ["survival.sleepHealthRestore"] = "SleepingDashboard",
        ["survival.sleepStaminaRestore"] = "SleepingDashboard",

        ["survival.hungerRate"] = "HungerLadder",
        ["survival.hungerLowThreshold"] = "HungerLadder",
        ["survival.hungerMediumThreshold"] = "HungerLadder",
        ["survival.hungerStrongThreshold"] = "HungerLadder",
        ["survival.hungerMediumStaminaRegen"] = "HungerLadder",
        ["survival.hungerStrongStaminaRegen"] = "HungerLadder",
        ["survival.wellFedStaminaRegen"] = "HungerLadder",
        ["survival.breadSatiety"] = "HungerLadder",
        ["survival.sausageSatiety"] = "HungerLadder",
        ["survival.cannedFoodSatiety"] = "HungerLadder",
        ["survival.milkSatiety"] = "HungerLadder",

        ["advanced.starvationMechanics"] = "StarvationTimeline",
        ["survival.starvationStaminaDrain"] = "StarvationTimeline",
        ["survival.starvationDamage"] = "StarvationTimeline",
        ["survival.starvationDamageInterval"] = "StarvationTimeline",
        ["survival.starvationPenaltyDelay"] = "StarvationTimeline",
        ["survival.starvationHealthRegenPenalty"] = "StarvationTimeline",

        ["survival.radiationAccumulation"] = "RadiationBalance",
        ["survival.radiationRecovery"] = "RadiationBalance",
        ["survival.radiationDamage"] = "RadiationBalance",

        ["economy.startingMoney"] = "CouponFlow",
        ["economy.mainQuestReward"] = "CouponFlow",
        ["economy.sideQuestReward"] = "CouponFlow",

        ["economy.buyCondition"] = "TradingDashboard",
        ["economy.sellCondition"] = "TradingDashboard",
        ["economy.traderMinBuyCondition"] = "TradingDashboard",
        ["economy.itemValueFloor"] = "TradingDashboard",

        ["economy.repairEnemy"] = "RepairCurve",
        ["economy.repairDisaffection"] = "RepairCurve",
        ["economy.repairNeutral"] = "RepairCurve",
        ["economy.repairFriend"] = "RepairCurve",

        ["combat.explosionDamage"] = "HumanCombatProfile",
        ["stamina.vaultMaxHeight"] = "StaminaCore",
        ["stamina.maxCarryWeight"] = "OverweightThresholds",
        ["economy.fastTravelCost"] = "ServiceCostsBoard",
        ["economy.upgradeCost"] = "ServiceCostsBoard",
        ["economy.repairCostBase"] = "ServiceCostsBoard",
        ["equipment.ammoWeight"] = "ItemWeightBoard",
        ["equipment.consumableWeight"] = "ItemWeightBoard",
        ["equipment.weaponWeight"] = "ItemWeightBoard",
        ["equipment.armorWeight"] = "ItemWeightBoard",
        ["alife.lairPopulation.human"] = "LairPopulation",
        ["alife.lairPopulation.mutant"] = "LairPopulation",
        ["alife.lairRespawnTime"] = "LairPopulation",
        ["environment.emissionFrequency"] = "ZoneWeather",
        ["environment.stormFrequency"] = "ZoneWeather",
        ["environment.emissionWarning"] = "ZoneWeather",
        ["economy.traderRestockHours"] = "TraderRestock",
        ["health.fallDamage"] = "FallDamage",
        ["environment.flycatcherMovementSpeed"] = "FlycatcherSlowdown",
        ["environment.flycatcherTurnSpeed"] = "FlycatcherSlowdown",
        ["environment.razorBleeding"] = "FlycatcherSlowdown",
        ["environment.diamondBleeding"] = "FlycatcherSlowdown",
        ["environment.psyAnomalyIntensity"] = "FlycatcherSlowdown",
        ["combat.npcGrenadeRate"] = "HumanTactics",
        ["combat.npcSuppressionRate"] = "HumanTactics",
        ["combat.npcFlankRate"] = "HumanTactics",
        ["combat.npcPushRate"] = "HumanTactics",
        ["combat.npcCamperPunishRate"] = "HumanTactics",
        ["combat.npcAccuracy"] = "HumanTactics",
        ["combat.npcSightRange"] = "HumanAwareness",
        ["combat.npcHearingRange"] = "HumanAwareness",
        ["combat.npcAlertMemory"] = "HumanAwareness",
        ["combat.npcFogVisibility"] = "HumanAwareness",
        // Weather hearing is edited on this same board; no duplicate slider cards.
        ["combat.npcRainNoise"] = "HumanAwareness",
        ["combat.npcStormNoise"] = "HumanAwareness",
        ["environment.artifactSpawnChance"] = "ArtifactHunting",
        ["environment.artifactRareLuck"] = "ArtifactHunting",
        ["environment.artifactCount"] = "ArtifactHunting",

        ["loot.genericCorpseReduction"] = "NpcLootLoadout",
        ["loot.npcSmartLootEnabled"] = "NpcLootLoadout",
        ["loot.npcCorpseBonus"] = "NpcLootLoadout",
        ["loot.npcMedicalChance"] = "NpcLootLoadout",
        ["loot.npcWeaponAmmoSupply"] = "NpcLootLoadout",
        ["loot.droppedWeaponCondition"] = "NpcLootLoadout",

        ["loot.looseUniqueWeaponShuffle"] = "WorldLootLayout",
        ["loot.worldWeaponShuffle"] = "WorldLootLayout",
        ["loot.worldWeaponDensity"] = "WorldLootLayout",
        ["loot.worldAttachmentShuffle"] = "WorldLootLayout",
        ["loot.worldDetectors"] = "WorldLootLayout",
        ["loot.worldArmorRemoved"] = "WorldLootLayout",
        ["loot.looseArtifactsRemoved"] = "WorldLootLayout",
        ["loot.looseOpticsRemoved"] = "WorldLootLayout",
        ["loot.blueprintShuffle"] = "WorldLootLayout",
        [ZoneScarcityPolicy.ParameterId] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodyMeds.newbie"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodyMeds.experienced"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodyMeds.veteran"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodyMeds.master"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodySupplies.newbie"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodySupplies.experienced"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodySupplies.veteran"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.bodySupplies.master"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.stashes.newbie"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.stashes.experienced"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.stashes.veteran"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.stashes.master"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.coupons.newbie"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.coupons.experienced"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.coupons.veteran"] = ZoneScarcityPolicy.Family,
        ["loot.zoneScarcity.coupons.master"] = ZoneScarcityPolicy.Family,

        ["loot.genericStashReduction"] = "StashContentMix",
        ["loot.blueBoxSupplyReduction"] = "StashContentMix",
        ["loot.stashMixAmmo"] = "StashContentMix",
        ["loot.stashMixMedical"] = "StashContentMix",
        ["loot.stashMixFood"] = "StashContentMix",
        ["loot.stashMixDrinks"] = "StashContentMix",
        ["loot.stashMixGrenades"] = "StashContentMix",
        ["loot.stashMixCoupons"] = "StashContentMix",
        ["loot.stashMedicalBandageBias"] = "StashMedicalComposition",
        ["loot.stashMedicalMedkitBias"] = "StashMedicalComposition",
        ["loot.stashMedicalArmyMedkitBias"] = "StashMedicalComposition",
        ["loot.stashMedicalAntiRadBias"] = "StashMedicalComposition",
        ["loot.stashMedicalBandageChanceScale"] = "StashMedicalComposition",
        ["loot.stashMedicalMedkitChanceScale"] = "StashMedicalComposition",
        ["loot.stashMedicalArmyMedkitChanceScale"] = "StashMedicalComposition",
        ["loot.stashMedicalAntiRadChanceScale"] = "StashMedicalComposition",
        ["loot.stashMedkitMinCount"] = "StashMedicalComposition",
        ["loot.stashMedkitMaxCount"] = "StashMedicalComposition",
        ["loot.stashArmyMedkitMinCount"] = "StashMedicalComposition",
        ["loot.stashArmyMedkitMaxCount"] = "StashMedicalComposition",
        ["loot.stashSmartLootEnabled"] = "StashSmartLoot",
        ["loot.stashSmartStockedChance"] = "StashSmartLoot",
        ["loot.stashSmartShortChance"] = "StashSmartLoot",
        ["loot.stashSmartMeds"] = "StashSmartLoot",
        ["loot.stashSmartAmmo"] = "StashSmartLoot",
        ["loot.stashSmartFoodDrinks"] = "StashSmartLoot",
        ["loot.stashSmartGrenades"] = "StashSmartLoot",
        ["loot.stashGearEnabled"] = "StashGear",
        ["loot.stashGearCoveragePercent"] = "StashGear",
        ["loot.stashGearWeaponWeight"] = "StashGear",
        ["loot.stashGearArmorWeight"] = "StashGear",
        ["loot.stashGearArtifactWeight"] = "StashGear",
        ["loot.stashGearAttachmentWeight"] = "StashGear",
        ["loot.stashGearBonusChance"] = "StashGear",

        ["loot.cheapStashAmmoQuantity"] = "StashContentMix",
        ["loot.mediumStashAmmoQuantity"] = "StashContentMix",
        ["loot.expensiveStashAmmoQuantity"] = "StashContentMix",
        ["loot.cheapStashGrenadeChance"] = "StashContentMix",
        ["loot.cheapStashGrenadeQuantity"] = "StashContentMix",
        ["loot.standardStashChanceScale"] = "StashContentMix",
        ["loot.rareStashChanceScale"] = "StashContentMix",
        ["loot.mediumStashMedicalChance"] = "StashContentMix",
        ["loot.mediumStashDrinksChance"] = "StashContentMix",
        ["loot.mediumStashCouponsChance"] = "StashContentMix",
        ["loot.expensiveStashAmmoChance"] = "StashContentMix",
        ["loot.expensiveStashMedicalChance"] = "StashContentMix",
        ["loot.expensiveStashFoodChance"] = "StashContentMix",
        ["loot.expensiveStashDrinksChance"] = "StashContentMix",
        ["loot.expensiveStashGrenadesChance"] = "StashContentMix",
        ["loot.expensiveStashMoneyChance"] = "StashContentMix",
        ["loot.destructibleAmmoQuantity"] = "AmmoDistribution",
        ["loot.destructibleGrenadeQuantity"] = "AmmoDistribution",

        ["loot.ammoBoxWeight918"] = "AmmoDistribution",
        ["loot.ammoBoxWeight045"] = "AmmoDistribution",
        ["loot.medicalBoxArmyMedkitWeight"] = "AmmoDistribution",
        ["loot.ammoBoxWeight545"] = "AmmoDistribution",
        ["loot.ammoBoxWeight012"] = "AmmoDistribution",
        ["loot.foodBoxBranch"] = "AmmoDistribution",
        ["loot.drinkBoxBranch"] = "AmmoDistribution",
        ["loot.foodBoxSausage"] = "AmmoDistribution",
        ["loot.foodBoxBread"] = "AmmoDistribution",
        ["loot.foodBoxCanned"] = "AmmoDistribution",
        ["loot.foodBoxMilk"] = "AmmoDistribution",
        ["loot.drinkBoxWater"] = "AmmoDistribution",
        ["loot.drinkBoxBeer"] = "AmmoDistribution",
        ["loot.drinkBoxVodka"] = "AmmoDistribution",
        ["loot.drinkBoxEnergy"] = "AmmoDistribution",
        ["loot.foodBoxBranchExperienced"] = "AmmoDistribution",
        ["loot.foodBoxBranchVeteran"] = "AmmoDistribution",
        ["loot.foodBoxBranchMaster"] = "AmmoDistribution",
        ["loot.drinkBoxBranchExperienced"] = "AmmoDistribution",
        ["loot.drinkBoxBranchVeteran"] = "AmmoDistribution",
        ["loot.drinkBoxBranchMaster"] = "AmmoDistribution",
        ["loot.foodBoxSausageExperienced"] = "AmmoDistribution",
        ["loot.foodBoxSausageVeteran"] = "AmmoDistribution",
        ["loot.foodBoxSausageMaster"] = "AmmoDistribution",
        ["loot.foodBoxBreadExperienced"] = "AmmoDistribution",
        ["loot.foodBoxBreadVeteran"] = "AmmoDistribution",
        ["loot.foodBoxBreadMaster"] = "AmmoDistribution",
        ["loot.foodBoxCannedExperienced"] = "AmmoDistribution",
        ["loot.foodBoxCannedVeteran"] = "AmmoDistribution",
        ["loot.foodBoxCannedMaster"] = "AmmoDistribution",
        ["loot.foodBoxMilkExperienced"] = "AmmoDistribution",
        ["loot.foodBoxMilkVeteran"] = "AmmoDistribution",
        ["loot.foodBoxMilkMaster"] = "AmmoDistribution",
        ["loot.drinkBoxWaterExperienced"] = "AmmoDistribution",
        ["loot.drinkBoxWaterVeteran"] = "AmmoDistribution",
        ["loot.drinkBoxWaterMaster"] = "AmmoDistribution",
        ["loot.drinkBoxBeerExperienced"] = "AmmoDistribution",
        ["loot.drinkBoxBeerVeteran"] = "AmmoDistribution",
        ["loot.drinkBoxBeerMaster"] = "AmmoDistribution",
        ["loot.drinkBoxVodkaExperienced"] = "AmmoDistribution",
        ["loot.drinkBoxVodkaVeteran"] = "AmmoDistribution",
        ["loot.drinkBoxVodkaMaster"] = "AmmoDistribution",
        ["loot.drinkBoxEnergyExperienced"] = "AmmoDistribution",
        ["loot.drinkBoxEnergyVeteran"] = "AmmoDistribution",
        ["loot.drinkBoxEnergyMaster"] = "AmmoDistribution"
    };

    private static readonly Dictionary<string, string> VisualAggregateAnchorByFamily = new(StringComparer.Ordinal)
    {
        ["StaminaCore"] = "stamina.maxSP",
        ["OverweightThresholds"] = "stamina.overweightLightThreshold",
        ["WaterStaminaPressure"] = "stamina.waterMediumDrain",
        ["FatigueCurve"] = "survival.sleepinessRate",
        ["EquipmentWearBalance"] = "equipment.armorDurability",
        ["HumanCombatProfile"] = "combat.npcHealth",
        ["PlayerWeaponProfile"] = "combat.playerWeaponDamage",
        ["CoreHealthDashboard"] = "health.maxHP",
        ["SevereFatiguePenaltyBoard"] = "advanced.fatigueMechanics",
        ["MasterMedicalHealing"] = "advanced.masterEffectModifierMechanics",
        ["MasterLowHealth"] = "advanced.lowHealthMechanics",
        ["MasterRadiationPenalty"] = "advanced.radiationMechanics",
        ["ConsumableMixer"] = "survival.waterInstantStaminaRestore",
        ["SleepingDashboard"] = "survival.sleepEligibilityThreshold",
        ["HungerLadder"] = "survival.hungerRate",
        ["StarvationTimeline"] = "survival.starvationStaminaDrain",
        ["RadiationBalance"] = "survival.radiationAccumulation",
        ["CouponFlow"] = "economy.startingMoney",
        ["TradingDashboard"] = "economy.buyCondition",
        ["RepairCurve"] = "economy.repairEnemy",
        ["ServiceCostsBoard"] = "economy.fastTravelCost",
        ["ItemWeightBoard"] = "equipment.ammoWeight",
        ["LairPopulation"] = "alife.lairPopulation.human",
        ["ZoneWeather"] = "environment.emissionFrequency",
        ["TraderRestock"] = "economy.traderRestockHours",
        ["FallDamage"] = "health.fallDamage",
        ["ArtifactHunting"] = "environment.artifactSpawnChance",
        ["HumanTactics"] = "combat.npcGrenadeRate",
        ["HumanAwareness"] = "combat.npcSightRange",
        ["FlycatcherSlowdown"] = "environment.flycatcherMovementSpeed",
        ["AnomalySpecialEffects"] = "environment.razorBleeding",
        ["NpcLootLoadout"] = "loot.npcCorpseBonus",
        ["WorldLootLayout"] = "loot.worldWeaponShuffle",
        [ZoneScarcityPolicy.Family] = ZoneScarcityPolicy.ParameterId,
        ["StashContentMix"] = "loot.stashMixMedical",
        ["StashMedicalComposition"] = "loot.stashMedicalBandageBias",
        ["StashSmartLoot"] = "loot.stashSmartStockedChance",
        ["StashGear"] = "loot.stashGearEnabled",
         ["AmmoDistribution"] = "loot.ammoBoxWeight918"
    };

    public bool IsVisualAggregateMember => VisualAggregateFamilyByParameterId.ContainsKey(Id);

    public string VisualAggregateFamily
        => VisualAggregateFamilyByParameterId.TryGetValue(Id, out var family) ? family : string.Empty;

    public bool IsVisualAggregateAnchor
        => VisualAggregateFamilyByParameterId.TryGetValue(Id, out var family)
           && VisualAggregateAnchorByFamily.TryGetValue(family, out var anchorId)
           && anchorId == Id;

    private static readonly HashSet<string> DrunkennessParameterIds = new(StringComparer.Ordinal)
    {
        "survival.beerDrunknessStrength",
        "survival.vodkaDrunknessStrength"
    };

    public bool IsDrunkennessMember => DrunkennessParameterIds.Contains(Id);
    public bool IsDrunkennessAnchor => Id == "survival.beerDrunknessStrength";

    public bool IsVisualControlAnchor =>
        IsMutantDropAnchor ||
        IsIndividualAnomalyDamageAnchor ||
        IsWorldLootRemovalAnchor ||
        IsTraderSellsAnchor ||
        IsMedicalHealingAnchor ||
        IsActionCostAnchor ||
        IsExhaustionRecoveryAnchor ||
        IsItemPriceScalerAnchor ||
        IsMutantHealthAnchor ||
        IsHumanGroupSizeAnchor ||
        IsMutantGroupSizeAnchor ||
        IsBleedingCurveAnchor ||
        IsDrunkennessAnchor ||
        IsVisualAggregateAnchor;

    public bool HasEffectiveDamage => _effectiveDamageMultiplierProvider is not null;
    // The visual anchor keeps the composite row visible, but must NOT bypass
    // its own requiresToggle dependency. In particular, StarvationTimeline's
    // stamina-cost slider is both the anchor and a Master-only child.
    // Disabled children remain visible for inspection, but their handles,
    // accent paint and CFG writer edits must all be gated by the parent.
    // The Master tab is an authored Master-only editor. Keep all backing
    // values alive for preset compatibility, but never expose or emit them
    // when a different Base Difficulty is selected.
    public bool IsAvailableForReferenceDifficulty =>
        Definition.Tab != "master" || _referenceDifficulty == "Master";

    public bool IsControlEnabled =>
        IsAvailableForReferenceDifficulty && (_dependencyEnabledProvider?.Invoke() ?? true) && !IsZoneScarcityLocked;
    // ZONE SCARCITY CURVE is on and replaces this flat control. The board
    // stays visible but grey, and the saved value waits until it is off.
    public bool IsZoneScarcityLocked => _zoneScarcityProvider?.Invoke() == true;
    // Backing parameters for semantic visual families remain in the live VM/preset/writer graph
    // but are collapsed as individual rows. Each family exposes one visible anchor control.
    public bool IsControlVisible =>
        IsAvailableForReferenceDifficulty
        && // Catalog-hidden constraint members must not leak into standalone UI rows.
        (Definition.ExposeInUi || IsVisualControlAnchor)
        && !Id.Equals("environment.anomalyDamage", StringComparison.Ordinal) // Combined AnomalyDamageRadar.
        && !Id.Equals("alife.mutantSpawn.generic", StringComparison.Ordinal)
        // Hidden Combat sources remain mapped for preset/CFG output but have no visible editor.
        && !Id.StartsWith("combat.psy", StringComparison.Ordinal)
        && !Id.StartsWith("combat.accumulatedDamage", StringComparison.Ordinal)
        && (!IsMutantDropMember || IsMutantDropAnchor)
        && (!IsIndividualAnomalyDamageMember || IsIndividualAnomalyDamageAnchor)
        && (!IsWorldLootRemovalMember || IsWorldLootRemovalAnchor)
        // BUY restrictions remain in the model, presets and writer, but do not
        // own a standalone parameter card. Trader Stock uses the SELL anchor.
        && !IsTraderBuysMember
        && (!IsTraderSellsMember || IsTraderSellsAnchor)
        // AMMO / MEDICAL SUPPLY live on the TRADER STOCK board and the
        // service knobs in TraderEconomyPanel; no standalone rows.
        && !IsTraderSupply
        && Id != "economy.fastTravelCost"
        // TRADER RESTOCK sits under SERVICE PRICES in TraderEconomyPanel.
        && Id != ZoneTimersPolicy.TraderRestockId
        && (!IsMedicalHealingMember || IsMedicalHealingAnchor)
        && (!IsActionCostMember || IsActionCostAnchor)
        && (!IsExhaustionRecoveryMember || IsExhaustionRecoveryAnchor)
        && (!IsItemPriceScalerMember || IsItemPriceScalerAnchor)
        && (!IsMutantHealthMember || IsMutantHealthAnchor)
        && Id != "combat.mutantDamage"
        && (!IsHumanGroupSizeMember || IsHumanGroupSizeAnchor)
        && (!IsMutantGroupSizeMember || IsMutantGroupSizeAnchor)
        && (!IsBleedingCurveMember || IsBleedingCurveAnchor)
        && (!IsDrunkennessMember || IsDrunkennessAnchor)
        && (!IsVisualAggregateMember || IsVisualAggregateAnchor)
        && (IsVisualAggregateAnchor || (_dependencyEnabledProvider?.Invoke() ?? true));
    public string ToggleStateLabel => CurrentBoolean ? "ON" : "OFF";
    public double Minimum => Definition.Slider?.Min ?? 0;
    // Preserve confirmed health bounds in the Combat source editor.
    private double StaticMaximum => Id switch
    {
        _ when Id.StartsWith("combat.mutantHealth.", StringComparison.Ordinal) =>
            Math.Min(2.0, Definition.Slider?.Max ?? 2.0),
        _ => Definition.Slider?.Max ?? 1.0
    };
    // Optional source-exact cap for secondary drink effects: always use the
    // actual duration in seconds of the linked main effect, not a vanilla %
    // or a guessed global timeline coordinate.
    public double Maximum => _dynamicMaximumProvider is null
        ? StaticMaximum
        : Math.Max(Minimum, _dynamicMaximumProvider());

    public void SetOverweightCarryProvider(Func<double> provider)
    {
        _overweightCarryProvider = provider;
        RefreshOverweightCarryDisplay();
    }

    public void RefreshOverweightCarryDisplay()
        => OnPropertyChanged(nameof(CurrentDisplay));

    public void SetDynamicMaximumProvider(Func<double> provider)
    {
        _dynamicMaximumProvider = provider;
        RefreshDynamicMaximum();
    }

    public void RefreshDynamicMaximum()
    {
        OnPropertyChanged(nameof(Maximum));
        if (CurrentNumber > Maximum + Epsilon)
            SnapCurrentNumberToMarker(Maximum);
    }

    public double ReferenceNumber => GetReferenceNumber();
    public bool ReferenceBoolean
    {
        get
        {
            var element = GetReferenceElement();
            return element.ValueKind is JsonValueKind.True or JsonValueKind.False && element.GetBoolean();
        }
    }
    public double ChoiceMinimum => 0;
    public double ChoiceMaximum => Math.Max(0, ChoiceOptions.Count - 1);
    public double ChoiceTickFrequency => 1.0;
    // The difficulty-specific discrete option used by the visual corpse-loot selector.
    // Unlike ReferenceNumber (numeric-only), this resolves array-valued vanilla choices.
    public double ReferenceChoiceIndex
    {
        get
        {
            if (!IsChoiceSlider || ChoiceOptions.Count == 0)
                return 0;

            var reference = ElementToText(GetReferenceElement());
            for (var i = 0; i < ChoiceOptions.Count; i++)
            {
                if (string.Equals(ChoiceOptions[i].Value, reference, StringComparison.Ordinal))
                    return i;
            }

            return 0;
        }
    }

    // Percentage controls move in 5 percentage-point increments. Point-based
    // controls can opt into an absolute catalog step (for example 0.25 stamina or
    // 5 bleeding points) so the slider never produces awkward tiny decimals.
    public double TickFrequency
    {
        get
        {
            if (_drinkDurationStepProvider is not null)
                return _drinkDurationStepProvider();
            if (UsesAbsoluteCatalogStep())
                return Definition.Slider?.Step ?? 0.01;

            if (Definition.Display?.Primary == "percent")
                return PercentageStep;

            if (Definition.Display?.Primary is "percentOfVanilla" or "multiplierOfVanilla")
            {
                var reference = Math.Abs(GetReferenceNumber());
                if (reference > Epsilon)
                {
                    if (Definition.Display?.Primary == "multiplierOfVanilla")
                        return reference * 0.01; // 0.01x steps.

                    return reference * PercentageStep;
                }
            }

            return Definition.Slider?.Step ?? 0.01;
        }
    }


    // All drink Duration editors use the same source-aware step for UI and
    // ViewModel writes; callers cannot bypass it via CurrentNumber.
    public void SetDrinkDurationStepProvider(Func<double> provider)
    {
        _drinkDurationStepProvider = provider;
        OnPropertyChanged(nameof(TickFrequency));
    }

    public event EventHandler? StateChanged;

    public ParameterViewModel(ParameterDefinition definition, string referenceDifficulty)
    {
        PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(ValueMeaning) or nameof(HasValueMeaning)
                or nameof(ControlHelp) or nameof(HasEffectiveDamage) or nameof(Label))
                RaisePanelChanged();
        };
        Definition = definition;
        _referenceDifficulty = referenceDifficulty;
        ChoiceOptions = BuildChoiceOptions(definition);
        ChoiceMarkers = definition.Control == "choiceSlider"
            ? BuildChoiceVanillaMarkers(definition, ChoiceOptions)
            : Array.Empty<VanillaMarkerViewModel>();
        VanillaMarkers = definition.Id == "loot.droppedWeaponCondition"
            ? Array.Empty<VanillaMarkerViewModel>()
            : BuildVanillaMarkers(definition);
        ResetToReference(false);
    }

    public double CurrentNumber
    {
        get => _currentNumber;
        set
        {
            var normalized = NormalizeSliderValue(value);
            if (SetProperty(ref _currentNumber, normalized))
                NotifyDerived();
        }
    }

    /// <summary>
    /// Snaps a numeric slider to an exact visible reference-marker value. Unlike normal
    /// drag input this deliberately bypasses the current UI tick rounding, because a marker
    /// represents an exact source/vanilla value that may not be an integer percentage of the
    /// currently selected Base Preset. PropertyChanged still fires as CurrentNumber, so linked
    /// slider constraints continue to cascade normally.
    /// </summary>
    public void SnapCurrentNumberToMarker(double value)
    {
        var clamped = Math.Clamp(value, Minimum, Maximum);
        if (ALifeIntegerCapSteps.Handles(Id))
            clamped = ALifeIntegerCapSteps.Snap(Id, clamped, Minimum, Maximum, TickFrequency);
        if (SetProperty(ref _currentNumber, clamped, nameof(CurrentNumber)))
            NotifyDerived();
    }

    public double CurrentMinNumber
    {
        get => _currentMinNumber;
        set
        {
            var normalized = NormalizeRangeValue(value);
            if (normalized > _currentMaxNumber)
                _currentMaxNumber = normalized;

            if (SetProperty(ref _currentMinNumber, normalized))
            {
                OnPropertyChanged(nameof(CurrentMaxNumber));
                NotifyDerived();
            }
        }
    }

    public double CurrentMaxNumber
    {
        get => _currentMaxNumber;
        set
        {
            var normalized = NormalizeRangeValue(value);
            if (normalized < _currentMinNumber)
                _currentMinNumber = normalized;

            if (SetProperty(ref _currentMaxNumber, normalized))
            {
                OnPropertyChanged(nameof(CurrentMinNumber));
                NotifyDerived();
            }
        }
    }

    public void SnapCurrentMinNumberToMarker(double value)
    {
        var clamped = Math.Clamp(value, Minimum, Maximum);
        if (clamped > _currentMaxNumber)
            _currentMaxNumber = clamped;

        if (SetProperty(ref _currentMinNumber, clamped, nameof(CurrentMinNumber)))
        {
            OnPropertyChanged(nameof(CurrentMaxNumber));
            NotifyDerived();
        }
    }

    public void SnapCurrentMaxNumberToMarker(double value)
    {
        var clamped = Math.Clamp(value, Minimum, Maximum);
        if (clamped < _currentMinNumber)
            _currentMinNumber = clamped;

        if (SetProperty(ref _currentMaxNumber, clamped, nameof(CurrentMaxNumber)))
        {
            OnPropertyChanged(nameof(CurrentMinNumber));
            NotifyDerived();
        }
    }

    public string RangeMinDisplay => FormatPercentOfReference(CurrentMinNumber);
    public string RangeMaxDisplay => FormatPercentOfReference(CurrentMaxNumber);

    public bool CurrentBoolean
    {
        get => _currentBoolean;
        set
        {
            if (SetProperty(ref _currentBoolean, value))
                NotifyDerived();
        }
    }

    public string CurrentText
    {
        get => _currentText;
        set
        {
            if (SetProperty(ref _currentText, value))
            {
                OnPropertyChanged(nameof(ChoiceIndex));
                NotifyDerived();
            }
        }
    }

    public double ChoiceIndex
    {
        get
        {
            if (!IsChoiceSlider || ChoiceOptions.Count == 0)
                return 0;

            for (var i = 0; i < ChoiceOptions.Count; i++)
            {
                if (ChoiceOptions[i].Value == CurrentText)
                    return i;
            }

            return 0;
        }
        set
        {
            if (!IsChoiceSlider || ChoiceOptions.Count == 0)
                return;

            var rounded = (int)Math.Round(value, MidpointRounding.AwayFromZero);
            var index = Math.Clamp(rounded, 0, ChoiceOptions.Count - 1);
            CurrentText = ChoiceOptions[index].Value;
        }
    }

    public bool IsModified
        => _aggregateModifiedProvider?.Invoke() ?? IsValueModifiedFromReference();

    // Cell-local modified state. Composite anchors may aggregate all siblings,
    // but the selected top-left checkbox must not inherit sibling highlights.
    public bool IsOwnValueModified => IsValueModifiedFromReference();

    public bool IsValueModifiedFromReference()
    {
        var vanilla = GetReferenceElement();

        if (IsSlider)
            return vanilla.ValueKind == JsonValueKind.Number && Math.Abs(CurrentNumber - vanilla.GetDouble()) > Epsilon;

        if (IsRange)
        {
            if (Id == "loot.droppedWeaponCondition")
                return Math.Abs(CurrentMinNumber - NpcWeaponConditionVanillaMin) > Epsilon
                    || Math.Abs(CurrentMaxNumber - NpcWeaponConditionVanillaMax) > Epsilon;

            var reference = GetReferenceNumber();
            return Math.Abs(CurrentMinNumber - reference) > Epsilon
                || Math.Abs(CurrentMaxNumber - reference) > Epsilon;
        }

        if (IsToggle)
            return vanilla.ValueKind is JsonValueKind.True or JsonValueKind.False
                && CurrentBoolean != vanilla.GetBoolean();

        if (IsChoiceSlider)
            return CurrentText != ElementToText(vanilla);

        return false;
    }

    // Keep source-accurate off-grid Vanilla while showing whole percentages.
    // ~63% and ~88% mean exact 62.5% and 87.5% original values.
    public static string WholeOverweightPercent(double fraction)
    {
        var pct = fraction * 100.0;
        var rounded = Math.Round(pct, 0, MidpointRounding.AwayFromZero);
        return $"{(Math.Abs(pct - rounded) > 0.000001 ? "~" : "")}{rounded:0}%";
    }

    public string CurrentDisplay
    {
        get
        {
            // TRADER STOCK rails: 0% = category removed, else kept odds.
            if (IsTraderSellsMember && IsToggle)
                return CurrentBoolean
                    ? $"{(SellOddsProvider?.Invoke() ?? 1.0) * 100.0:0}%"
                    : "0%";
            if (IsToggle)
                return CurrentBoolean ? "ON" : "OFF";

            if (IsChoiceSlider)
                return ChoiceOptions.FirstOrDefault(o => o.Value == CurrentText)?.Label
                    ?? (string.IsNullOrWhiteSpace(CurrentText) ? "None" : CurrentText);

            if (IsRange)
            {
                if (Id == "loot.droppedWeaponCondition")
                    return $"{CurrentMinNumber * 100:0}-{CurrentMaxNumber * 100:0}% condition";

                return $"MIN {RangeMinDisplay} / MAX {RangeMaxDisplay}";
            }

            // Native values remain in presets/CFG; UI shows noise masking.
            if (HumanCombatPolicy.IsWeatherNoise(Id))
                return $"{HumanCombatPolicy.NoiseMaskingPercent(CurrentNumber):0}%";

            var playerFacing = FormatPlayerFacingCurrentValue();
            if (!string.IsNullOrWhiteSpace(playerFacing))
                return playerFacing;

            if (Id.StartsWith("stamina.overweight", StringComparison.Ordinal)
                && _overweightCarryProvider is not null)
                return $"{WholeOverweightPercent(CurrentNumber)} · {CurrentNumber * _overweightCarryProvider():0.###} kg";

            if (Definition.Display?.Primary == "percent")
                return $"{CurrentNumber * 100:0.#}%";

            if (Definition.Display?.Primary == "multiplier")
                return $"{CurrentNumber:0.##}×";

            var vanilla = GetReferenceNumber();
            if (Definition.Display?.Primary == "percentOfVanilla" && Math.Abs(vanilla) > Epsilon)
                return $"{CurrentNumber / vanilla * 100:0}%";
            if (Definition.Display?.Primary == "multiplierOfVanilla" && Math.Abs(vanilla) > Epsilon)
                return $"{CurrentNumber / vanilla:0.##}×";

            if (Definition.Display?.Primary == "raw" && !string.IsNullOrWhiteSpace(Definition.Display.Unit))
                return $"{FormatCompact(CurrentNumber)} {Definition.Display.Unit}";

            return FormatCompact(CurrentNumber);
        }
    }

    private string FormatPlayerFacingCurrentValue()
    {
        if (Id is "loot.stashMedkitMaxCount" or "loot.stashArmyMedkitMaxCount")
            return CurrentNumber < 0 ? "0 items max" : CurrentNumber == 0
                ? "5 items max (source cap)" : $"{Math.Min(5, CurrentNumber):0} items max";
        if (Id is "loot.stashMedkitMinCount" or "loot.stashArmyMedkitMinCount")
            return $"{Math.Clamp(CurrentNumber, 0, 5):0} items min";
        return Id switch
        {
            // Combat: keep true scalers as scalers, but say what is being scaled.
            "combat.npcHealth" => Times(CurrentNumber, "HP"),
            "combat.npcWeaponDamage" => Times(CurrentNumber, "gun dmg"),
            "combat.mutantDamage" => Times(CurrentNumber, "hit dmg"),
            MutantAggressionPolicy.SpecialAbilityRateId => MutantAggressionPolicy.SpecialAbilityDisplay(CurrentNumber),
            _ when MutantMoveDisplay() is { } moveDisplay => moveDisplay,
            "combat.playerWeaponDamage" => Times(CurrentNumber, "weapon dmg"),
            "combat.playerHeadshotMultiplier" => Times(CurrentNumber, "headshot dmg"),
            "combat.weaponJamming" => Times(CurrentNumber, "jam rate"),
            "combat.explosionDamage" => Times(CurrentNumber, "blast dmg"),
            "combat.accumulatedDamageWeightMax" or "combat.accumulatedDamageWeightMin"
                => $"{CurrentNumber * 100:0}% strength",
            "combat.psySpawnCycleDelay" => Times(CurrentNumber, "wait"),
            "combat.psyPhantomCount" => Times(CurrentNumber, "phantoms"),
            "combat.psyDurabilityDamage" => Times(CurrentNumber, "wear"),

            // Survival: show actual rates, thresholds, durations and player-facing penalties.
            "survival.hungerRate" => $"{CurrentNumber:0.000} pts/s",
            "survival.hungerMediumStaminaRegen" or "survival.hungerStrongStaminaRegen"
                => $"{CurrentNumber * 100:0.#}% regen loss",
            "survival.sleepinessRate" => $"{CurrentNumber:0.000} pts/s",
            "survival.energyDrinkFatigueRelief" => Times(CurrentNumber, "relief"),
            "survival.waterRegenDuration" or "survival.energyFullCostDuration" or
            "survival.energyPartialCostDuration" => $"{CurrentNumber:0.#} s",
            "survival.sleepEligibilityThreshold" => $"{CurrentNumber:0} pts",
            "survival.minimumSleepHours" => $"{CurrentNumber:0} h",
            "survival.radiationAccumulation" => Times(CurrentNumber, "accumulation rate"),
            "survival.radiationRecovery" => $"{CurrentNumber:0.##} pts/s",
            "survival.radiationDamage" => Times(CurrentNumber, "rad dmg"),
            "survival.bleedingSeverity" => Times(CurrentNumber, "bleed"),
            "survival.bleedingRecovery" => $"{CurrentNumber:0.##} pts/s",
            "survival.wellFedStaminaRegen" => SignedPercent(CurrentNumber, "regen"),
            "survival.fatigueLowAimPenalty" or
            "survival.fatigueMediumAimPenalty" or
            "survival.fatigueStrongAimPenalty" => SignedPercent(CurrentNumber, "aim time"),
            "survival.fatigueMediumReloadPenalty" or
            "survival.fatigueStrongReloadPenalty" => SignedPercent(CurrentNumber, "reload"),
            "survival.sleepHealthRestore" => $"{CurrentNumber:0} HP",
            "survival.sleepStaminaRestore" => SignedPercent(CurrentNumber, "stamina"),
            "survival.bleedingLowDamage" or
            "survival.bleedingMediumDamage" or
            "survival.bleedingStrongDamage" => $"{CurrentNumber:0.#} HP/tick",

            // Health: prefer actual HP/radiation/bleeding amounts over percent-of-vanilla abstractions.
            "health.maxHP" => $"{CurrentNumber:0} HP",
            "health.baseRegen" => $"{CurrentNumber:0.#} HP/s",
            "health.regenDelay" => $"{CurrentNumber:0.#} s",
            "health.regenerationScalar" => $"{CurrentNumber * 100:0.#}% regen",
            "health.lowHealthRegen" => $"{CurrentNumber:0.#} HP/s",
            "health.masterLowHealthPenalty" => $"{CurrentNumber * 100:0.#}% regen loss",
            "health.masterBandageModifier" or
            "health.masterMedkitModifier" or
            "health.masterArmyMedkitModifier" => $"{CurrentNumber * 100:0.#}% healing",
            "health.bandageBleeding" or
            "health.medkitBleeding" or
            "health.armyMedkitBleeding" or
            "health.ecoMedkitBleeding" => $"{CurrentNumber:0} bleed pts",
            "health.ecoMedkitAntirad" or
            "health.antiRadRadiation" => $"{CurrentNumber:0} rad pts",

            // Stamina: expose actual stamina/time/weight, and translate opaque state coefficients.
            "stamina.maxSP" => $"{CurrentNumber:0} stamina",
            "stamina.sprintDisableThreshold" => $"{CurrentNumber:0.#} stamina",
            "stamina.sprintRecoveryDelay" => $"{CurrentNumber:0.#} s",
            "stamina.lowRecoveryThreshold" => $"{CurrentNumber:0} stamina",
            "stamina.lowRecoveryStrength" => $"{CurrentNumber:0.##} stamina/s",
            "stamina.lowRecoveryDuration" => $"{CurrentNumber:0.#} s",
            "stamina.sprintUnderRunSpeedRegenCoef" or
            "stamina.joggingRegenCoef" or
            "stamina.slowRunRegenCoef" or
            "stamina.sprintRegenCoef" or
            "stamina.runRegenCoef" => RecoveryModifier(CurrentNumber),
            "stamina.vaultMaxHeight" => VaultHeight(CurrentNumber),
            "stamina.waterMediumDrain" or
            "stamina.waterStrongDrain" => Times(CurrentNumber, "drain"),
            "stamina.regeneration" => $"{CurrentNumber:0.#} stamina/s",
            "stamina.maxCarryWeight" => $"{CurrentNumber:0} kg",

            // Loot: distinguish literal chance from "times vanilla" amount scalers.
            "loot.npcMedicalChance" => Times(CurrentNumber, "drop chance"),
            ZoneScarcityPolicy.ParameterId => ZoneScarcityPolicy.Levels[ZoneScarcityPolicy.LevelIndex(CurrentNumber)],
            _ when Id.StartsWith("loot.zoneScarcity.", StringComparison.Ordinal) => $"{CurrentNumber * 100:0}% left",
            "loot.npcWeaponAmmoSupply" => Times(CurrentNumber, "ammo"),
            "loot.cheapStashGrenadeChance" => $"{CurrentNumber * 100:0.#}% chance",
            "loot.cheapStashGrenadeQuantity" => Count(CurrentNumber, "grenade"),
            "loot.destructibleAmmoQuantity" => Times(CurrentNumber, "ammo"),
            "loot.destructibleGrenadeQuantity" => Times(CurrentNumber, "grenades"),
            "loot.expensiveStashMoneyChance" => $"{CurrentNumber * 100:0.#}% chance",
            "loot.worldWeaponDensity" => $"{CurrentNumber * 100:0.#}% of possible spawns",

            // Economy: say whether the scalar changes payout, prices, stock or rewards.
            "economy.startingMoney" => Count(CurrentNumber, "coupon"),
            "economy.buyCondition" => Times(CurrentNumber, "payout"),
            "economy.sellCondition" => Times(CurrentNumber, "shop price"),
            "economy.traderMinBuyCondition" => $"{CurrentNumber * 100:0.#}% condition",
            "economy.itemValueFloor" => $"{CurrentNumber * 100:0.#}% value",
            "economy.traderAmmoStock" or "economy.medicStock" => Times(CurrentNumber, "stock"),
            "economy.fastTravelCost" or
            "economy.upgradeCost" or
            "economy.repairDifficultyCost" => Times(CurrentNumber, "price"),
            "economy.repairCostBase" => $"{CurrentNumber * 100:0.#}% base price",
            "economy.repairEnemy" or
            "economy.repairDisaffection" or
            "economy.repairNeutral" or
            "economy.repairFriend" => Times(CurrentNumber, "repair"),
            "economy.mainQuestReward" or
            "economy.sideQuestReward" => Times(CurrentNumber, "reward"),

            // Equipment.
            "equipment.armorDurability" or "equipment.weaponBaseDurability" => Times(CurrentNumber, "durability"),
            "equipment.ammoWeight" or "equipment.consumableWeight" or
            "equipment.weaponWeight" or "equipment.armorWeight" => Times(CurrentNumber, "weight"),
            "equipment.weaponWearPerShot" => Times(CurrentNumber, "wear"),

            // Anomalies.
            "environment.anomalyDamage" => Times(CurrentNumber, "anomaly dmg"),
            "environment.flycatcherMovementSpeed" => $"{CurrentNumber * 100:0.#}% move speed",
            "environment.flycatcherTurnSpeed" => $"{CurrentNumber * 100:0.#}% turn speed",
            "environment.razorBleeding" => Times(CurrentNumber, "bleeding"),
            "environment.diamondBleeding" => $"{CurrentNumber:0.#} bleed pts",
            "environment.psyAnomalyIntensity" => Times(CurrentNumber, "intensity"),
            HumanCombatPolicy.AccuracyId => HumanCombatPolicy.AccuracyDisplay(CurrentNumber),
            HumanCombatPolicy.SightRangeId => HumanCombatPolicy.SightDisplay(CurrentNumber),
            HumanCombatPolicy.HearingRangeId => HumanCombatPolicy.HearingDisplay(CurrentNumber),
            HumanCombatPolicy.AlertMemoryId => HumanCombatPolicy.MemoryDisplay(CurrentNumber),
            HumanCombatPolicy.FogVisibilityId => HumanCombatPolicy.FogVisibilityDisplay(CurrentNumber),
            _ when HumanCombatPolicy.Tactics.FirstOrDefault(t => t.Id == Id) is { } tactic
                => HumanCombatPolicy.TacticDisplay(tactic, CurrentNumber, ReferenceNumber),
            ArtifactSpawnPolicy.SpawnChanceId
                or ArtifactSpawnPolicy.RareLuckId or ArtifactSpawnPolicy.CountId
                => ArtifactSpawnPolicy.CardText(Id, CurrentNumber)!,

            // Medicine strengths are concrete bonuses shown in the game,
            // not x-vanilla multipliers and not speculative rates per second.
            "survival.vincaBleedRecovery" => $"+{CurrentNumber:0} bleed pts",
            "survival.herculesCarryBonus" => $"+{CurrentNumber:0} kg carry",
            "survival.psiBlockRecovery" => $"+{CurrentNumber:0} psi pts",

            // Master-only survival penalties.
            "survival.starvationStaminaDrain" => ExtraPercent(CurrentNumber, "stamina cost"),
            "survival.starvationDamage" => $"{CurrentNumber:0.#} HP/tick",
            "survival.starvationDamageInterval" => $"{CurrentNumber:0.#} s",
            "survival.starvationPenaltyDelay" => $"{CurrentNumber:0.#} s",
            "survival.starvationHealthRegenPenalty" => $"{CurrentNumber * 100:0.#}% regen loss",
            "survival.severeFatigueMaxStamina" => NegativePercent(CurrentNumber, "max stamina"),
            "survival.severeFatigueCarryWeight" => NegativePercent(CurrentNumber, "carry"),
            "survival.severeFatigueRecoil" => SignedPercent(CurrentNumber, "recoil"),
            "survival.severeFatigueAimSway" => SignedPercent(CurrentNumber, "sway"),
            "survival.severeFatigueDispersion" => SignedPercent(CurrentNumber, "spread"),
            "survival.radiationStaminaDrainPenalty" => ExtraPercent(CurrentNumber, "stamina cost"),

            _ => string.Empty
        };
    }

    private static string Times(double value, string meaning)
        => $"{value:0.##}× {meaning}";

    // Board and panel: the resulting base + bonus spawn chance.
    private static string SignedPercent(double value, string meaning)
    {
        var percent = value * 100.0;
        return $"{percent:+0.##;-0.##;0}% {meaning}";
    }

    private static string ExtraPercent(double value, string meaning)
    {
        if (Math.Abs(value) <= Epsilon)
            return $"No extra {meaning}";

        return $"+{Math.Abs(value) * 100:0.##}% extra {meaning}";
    }

    private static string NegativePercent(double value, string meaning)
    {
        if (Math.Abs(value) <= Epsilon)
            return $"0% {meaning}";

        return $"-{Math.Abs(value) * 100:0.##}% {meaning}";
    }

    private static string RecoveryModifier(double value)
    {
        if (Math.Abs(value) <= Epsilon)
            return "Neutral";

        return SignedPercent(value, "regen");
    }

    private static string Count(double value, string singular)
    {
        var rounded = Math.Round(value, MidpointRounding.AwayFromZero);
        var word = Math.Abs(rounded - 1.0) <= Epsilon ? singular : singular + "s";
        return $"{rounded:0} {word}";
    }

    private static string VaultHeight(double value)
    {
        var height = Math.Round(value, MidpointRounding.AwayFromZero);
        var marker = height switch
        {
            <= 129 => "below waist",
            130 => "WAIST",
            <= 224 => "waist-eye",
            225 => "EYES",
            <= 299 => "above eyes",
            _ => "ABOVE EYES"
        };

        return $"{height:0} ({marker})";
    }

    private static string FormatCompact(double value)
        => value.ToString("0.###", CultureInfo.InvariantCulture);

    public string TechnicalDisplay
    {
        get
        {
            if (Id == "loot.looseUniqueWeaponShuffle")
                return "Moves all nine unique weapons between their original spots. None are removed.";
            if (Id == "loot.worldWeaponShuffle")
                return "Moves regular loose weapons between matching spots; early areas still get early guns.";
            if (Id == "loot.worldWeaponDensity")
            {
                // Extra Stash Gear ON owns 13 authored stash weapon slots.
                var gear = _extraGearOwnsStashWeaponsProvider?.Invoke() == true;
                var baseTotal = gear ? 283 : 296;
                var dlcTotal = gear ? 363 : 376;
                var baseCount = 36 + (int)Math.Round((baseTotal - 36) * CurrentNumber, MidpointRounding.AwayFromZero);
                var dlcCount = 36 + (int)Math.Round((dlcTotal - 36) * CurrentNumber, MidpointRounding.AwayFromZero);
                var baseMinimum = Math.Clamp(baseCount / 36, 1, 6);
                var dlcMinimum = Math.Clamp(dlcCount / 36, 1, gear ? 7 : 8);

                static string Copies(int value) => value switch
                {
                    1 => "once",
                    2 => "twice",
                    _ => $"{value} times"
                };

                return $"{baseCount}/{baseTotal} base locations ({dlcCount}/{dlcTotal} with DLC1) · every weapon at least {Copies(baseMinimum)} ({Copies(dlcMinimum)} with DLC1).";
            }
            if (Id == "loot.worldF1GrenadeBoxes")
            {
                var baseCount = (int)Math.Round(61.0 * CurrentNumber, MidpointRounding.AwayFromZero);
                var dlcCount = (int)Math.Round(101.0 * CurrentNumber, MidpointRounding.AwayFromZero);
                return $"Removes {baseCount}/61 base F1 boxes ({dlcCount}/101 with DLC).";
            }
            if (Id == "loot.worldAttachmentShuffle")
                return "Moves scopes, suppressors, magazines and underbarrel attachments between matching spots.";
            if (Id == "loot.worldDetectors")
                return "ON removes loose and stash detectors. OFF keeps them where vanilla puts them.";
            if (Id == "loot.looseArtifactsRemoved")
                return "ON removes 4 fixed Weird artifact spots (+1 Water Drip with DLC). Anomaly fields stay.";
            if (Id == "loot.looseOpticsRemoved")
                return "ON removes 12 loose binoculars and 3 NVG (+1 of each with DLC1). NPC gear and traders stay.";
            if (Id == "loot.blueprintShuffle")
                return "Moves blueprints between their spots.";
            if (Id == "combat.accumulatedDamageIncludesHealedHealth")
                return "ON: healing restores HP, but PEAK / MIN HIT PROTECTION still count the healed damage.";
            if (IsToggle || IsChoiceSlider)
                return string.Empty;

            var descriptor = string.IsNullOrWhiteSpace(Definition.Display?.ValueLabel)
                ? "Current setting"
                : Definition.Display!.ValueLabel;

            if (IsRange)
            {
                if (Id == "loot.droppedWeaponCondition")
                    return $"{descriptor} · MIN {CurrentMinNumber * 100:0.#}% / MAX {CurrentMaxNumber * 100:0.#}%";

                return $"{descriptor} · MIN {CurrentMinNumber * 100:0.#}% / MAX {CurrentMaxNumber * 100:0.#}% of vanilla";
            }

            if (Definition.Display?.Primary == "percent")
                return $"{descriptor} · {CurrentNumber * 100:0.#}%";

            if (Definition.Display?.Primary == "multiplierOfVanilla")
            {
                var reference = GetReferenceNumber();
                var multiplier = Math.Abs(reference) > Epsilon ? CurrentNumber / reference : 0.0;
                return $"{descriptor} · {multiplier:0.##}×";
            }

            if (Definition.ValueKind == "probability")
                return $"{descriptor} · {CurrentNumber * 100:0.#}% chance";

            if (IsBleedingRemovalControl())
                return $"{descriptor} · {Math.Abs(CurrentNumber):0.##} points";

            if (IsRadiationRemovalControl())
                return $"{descriptor} · {Math.Abs(CurrentNumber):0.##} points";

            if (IsMovementStaminaEffect())
            {
                var state = CurrentNumber < -Epsilon
                    ? "drains stamina"
                    : CurrentNumber > Epsilon
                        ? "helps recovery"
                        : "neutral";
                return $"{descriptor} · {CurrentNumber:+0.##;-0.##;0} ({state})";
            }

            if (Id is "combat.accumulatedDamageWeightMax" or "combat.accumulatedDamageWeightMin")
                return $"{descriptor} · {CurrentNumber:0.##}× of full scale";

            if (Definition.ValueKind == "multiplier")
            {
                var basis = Definition.Display?.Primary == "percentOfVanilla" ? "of vanilla" : "of normal";
                return $"{descriptor} · {CurrentNumber:0.##}× {basis}";
            }

            if (Definition.Tab == "loot" && Definition.Display?.Primary == "percentOfVanilla")
            {
                var reference = GetReferenceNumber();
                var scale = Math.Abs(reference) > Epsilon ? CurrentNumber / reference : CurrentNumber;
                return $"{descriptor} · {scale:0.##}× of vanilla";
            }

            var value = FormatTechnicalValue(CurrentNumber);
            return $"{descriptor} · {value}";
        }
    }

    private string FormatTechnicalValue(double value)
    {
        var unit = Definition.Display?.Unit ?? string.Empty;

        if (Definition.Id == "economy.itemValueFloor")
            return $"{value * 100:0.#}% of base value";

        if (Definition.Display?.Primary == "percent" && Definition.ValueKind == "raw")
            return $"{value * 100:+0.#;-0.#;0}%";

        if (unit == "fraction")
        {
            if (value < -Epsilon)
                return $"{Math.Abs(value) * 100:0.#}% penalty";
            if (value > Epsilon)
                return $"{value * 100:0.#}% bonus";
            return "neutral";
        }

        var number = value.ToString("0.#####", CultureInfo.InvariantCulture);
        return unit switch
        {
            "" => number,
            "coefficient" => number,
            "regen rate" => $"{number} HP recovery rate",
            "HP-rate" => $"{number} HP recovery",
            "uu" => $"{number} cm",
            _ => $"{number} {unit}"
        };
    }

    private bool IsMovementStaminaEffect() => Id is
        "stamina.sprintUnderRunSpeedRegenCoef" or
        "stamina.sprintRegenCoef" or
        "stamina.runRegenCoef" or
        "stamina.joggingRegenCoef" or
        "stamina.slowRunRegenCoef";

    private bool IsBleedingRemovalControl() => Id is
        "health.bandageBleeding" or
        "health.medkitBleeding" or
        "health.armyMedkitBleeding" or
        "health.ecoMedkitBleeding";

    private bool IsRadiationRemovalControl() => Id is
        "health.ecoMedkitAntirad" or
        "health.antiRadRadiation" or
        "health.beerRadiationRemoval" or
        "health.vodkaRadiationRemoval";

    public double EffectiveDamageMultiplier => _effectiveDamageMultiplierProvider?.Invoke() ?? 1.0;
    public double EffectiveDamageValue => CurrentNumber * EffectiveDamageMultiplier;

    public string EffectiveDisplay
    {
        get
        {
            if (!HasEffectiveDamage)
                return string.Empty;

            var multiplier = _effectiveDamageMultiplierProvider?.Invoke() ?? 1.0;
            if (Id == "environment.razorHealthDamage")
            {
                var lowMin = 20.0 * CurrentNumber * multiplier;
                var lowMax = 25.0 * CurrentNumber * multiplier;
                var high = 100.0 * CurrentNumber * multiplier;
                return $"Effective {lowMin:0.##}–{lowMax:0.##} / {high:0.##}";
            }

            var effective = CurrentNumber * multiplier;
            return $"Effective {effective:0.##}";
        }
    }

    public string EffectiveDetails
    {
        get
        {
            if (!HasEffectiveDamage)
                return string.Empty;

            var multiplier = _effectiveDamageMultiplierProvider?.Invoke() ?? 1.0;
            if (Id == "environment.razorHealthDamage")
            {
                var lowMinBase = 20.0 * CurrentNumber;
                var lowMaxBase = 25.0 * CurrentNumber;
                var highBase = 100.0 * CurrentNumber;
                return $"Base anomaly damage: low {lowMinBase:0.##}–{lowMaxBase:0.##}, high {highBase:0.##}\n" +
                       $"Global anomaly damage: {multiplier:0.##}×\n" +
                       $"Before protection: low {lowMinBase * multiplier:0.##}–{lowMaxBase * multiplier:0.##}, high {highBase * multiplier:0.##} damage";
            }

            var effective = CurrentNumber * multiplier;
            return $"Base anomaly damage: {CurrentNumber:0.#####}\nGlobal anomaly damage: {multiplier:0.##}×\nBefore protection: {effective:0.##} damage";
        }
    }

    public bool HasPracticalQuantity => Definition.Tab == "loot" && Definition.LootHint is not null;

    public string PracticalQuantityDisplay
    {
        get
        {
            if (Definition.Tab != "loot" || Definition.LootHint is null)
                return string.Empty;

            var hint = Definition.LootHint;
            var label = string.IsNullOrWhiteSpace(hint.Label) ? "Practical" : hint.Label;

            if (hint.Kind == "absoluteChancePer100" && IsSlider)
            {
                var successes = CurrentNumber * 100.0;
                if (Id.StartsWith("loot.mutant.", StringComparison.Ordinal))
                    return $"Expected · {label}: ~{successes:0.#} parts / 100 {hint.Unit}";

                if (Id == "loot.expensiveStashMoneyChance")
                    return $"Expected · {label}: ~{successes:0.#} stashes with coupons / 100 {hint.Unit}";

                return $"Expected · {label}: ~{successes:0.#} / 100 {hint.Unit}";
            }

            if (hint.Kind == "scaledChanceExample" && IsSlider && hint.Chance.HasValue)
            {
                var reference = GetReferenceNumber();
                var scale = Math.Abs(reference) > Epsilon ? CurrentNumber / reference : CurrentNumber;
                var result = Math.Clamp(hint.Chance.Value * scale, 0.0, 1.0);
                var outcome = hint.Unit.Contains("stash", StringComparison.OrdinalIgnoreCase)
                    ? $"~{result * 100:0.#} stashes that have it / 100 {hint.Unit}"
                    : $"~{result * 100:0.#} drops / 100 {hint.Unit}";
                return $"Example · {label}: {hint.Chance.Value * 100:0.#}% vanilla → {result * 100:0.#}% current · {outcome}";
            }

            if (hint.Kind == "rangeCountExample" && IsRange && hint.Min.HasValue && hint.Max.HasValue)
            {
                var min = hint.Min.Value * CurrentMinNumber;
                var max = hint.Max.Value * CurrentMaxNumber;
                return $"Example · {label}: {hint.Min.Value:0.##}–{hint.Max.Value:0.##} {hint.Unit} vanilla → ~{min:0.##}–{max:0.##} {hint.Unit} current · rounded to whole items";
            }

            if (hint.Kind == "rangePercentExample" && IsRange && hint.Min.HasValue && hint.Max.HasValue)
            {
                var min = Math.Clamp(hint.Min.Value * CurrentMinNumber, 0.0, 1.0);
                var max = Math.Clamp(hint.Max.Value * CurrentMaxNumber, 0.0, 1.0);
                return $"Example · {label}: {hint.Min.Value * 100:0.#}–{hint.Max.Value * 100:0.#}% vanilla → {min * 100:0.#}–{max * 100:0.#}% current";
            }

            if (hint.Kind == "scaledCountEntries" && IsSlider && hint.Entries.Count > 0)
            {
                static int ScaleCount(double source, double multiplier)
                    => Math.Max(1, (int)Math.Floor(source * multiplier + 0.5));

                var lines = hint.Entries.Select(entry =>
                {
                    var currentMin = ScaleCount(entry.Min, CurrentNumber);
                    var currentMax = ScaleCount(entry.Max, CurrentNumber);
                    var qualifier = string.IsNullOrWhiteSpace(entry.Qualifier) ? string.Empty : $" [{entry.Qualifier}]";
                    var selection = string.IsNullOrWhiteSpace(entry.Selection) ? string.Empty : $" · {entry.Selection}";
                    return $"{entry.Label}{qualifier}: {entry.Min:0}–{entry.Max:0} → {currentMin}–{currentMax}{selection}";
                });
                return $"{label} · vanilla → current{Environment.NewLine}{string.Join(Environment.NewLine, lines)}";
            }

            if (hint.Kind == "exactCount" && IsSlider)
            {
                var unit = string.IsNullOrWhiteSpace(hint.Unit) ? "items" : hint.Unit;
                return $"{label} · vanilla {(hint.Min ?? GetReferenceNumber()):0} {unit} → current {CurrentNumber:0} {unit}";
            }

            if (hint.Kind == "text" && !string.IsNullOrWhiteSpace(hint.Text))
                return $"{label} · {hint.Text}";

            return string.Empty;
        }
    }

    public bool HasValueMeaning => !string.IsNullOrWhiteSpace(ValueMeaning);

    public string ValueMeaning
    {
        get
        {
            if (Definition.Tab != "loot")
                return string.Empty;

            // Choice/toggle state is already clear in its control and WHAT IT
            // DOES. Avoid a second block repeating the very same information.
            if (IsChoiceSlider || IsToggle)
                return string.Empty;

            if (IsRange)
            {
                if (Definition.ValueKind == "durabilityAbsoluteRange")
                    return "MIN is the lowest dropped condition; MAX is the highest. Together they replace the normal NPC weapon-condition range.";

                if (Definition.ValueKind == "durabilityRangeMultiplier")
                    return $"MIN {RangeMinDisplay} changes the low end of dropped weapon condition; MAX {RangeMaxDisplay} changes the high end. " +
                           "100% / 100% keeps every vanilla condition range unchanged.";

                return $"MIN {RangeMinDisplay} changes the smallest vanilla stack; MAX {RangeMaxDisplay} changes the largest. " +
                       "100% / 100% keeps the vanilla ranges, including differences between difficulty and your rank.";
            }

            if (Id.StartsWith("loot.mutant.", StringComparison.Ordinal))
                return "Each mutant you kill has this chance to leave one part. It changes how often a part appears, not how many.";

            // Basic RGD-5 and Rare coupon chances: their HIGHER / LOWER and
            // WORKS WITH texts already say it; no repeat block.
            if (Definition.ValueKind == "probability")
                return string.Empty;

            if (Definition.Display?.Primary == "percentOfVanilla")
            {
                return "Scales each vanilla item chance, not a flat drop rate: 50% turns a vanilla 20% into 10%.";
            }

            return string.Empty;
        }
    }

    public string VanillaReferenceText
    {
        get
        {
            if (HumanCombatPolicy.IsWeatherNoise(Id))
                return $"Vanilla noise masking: {HumanCombatPolicy.NoiseMaskingPercent(ReferenceNumber):0}%";
            if (Definition.Vanilla.TryGetValue("All", out var all))
                return $"Vanilla on all difficulties: {FormatVanillaValue(all, isSharedValue: true)}";

            var order = new[] { "Novice", "Stalker", "Veteran", "Master" };
            var values = order
                .Where(Definition.Vanilla.ContainsKey)
                .Select(k => $"{k}: {FormatVanillaValue(Definition.Vanilla[k], isSharedValue: false)}");

            return "Vanilla: " + string.Join(" · ", values);
        }
    }

    public string ReferenceLabel => Definition.Vanilla.ContainsKey("All")
        ? "Same on all difficulties"
        : $"Base Preset: {_referenceDifficulty}";


    public void SetEffectiveDamageMultiplierProvider(Func<double> provider)
    {
        _effectiveDamageMultiplierProvider = provider;
        RefreshComputedValues();
        OnPropertyChanged(nameof(HasEffectiveDamage));
    }

    public void SetAggregateModifiedProvider(Func<bool> provider)
    {
        _aggregateModifiedProvider = provider;
        OnPropertyChanged(nameof(IsModified));
    }

    public void RefreshAggregateModifiedState()
        => OnPropertyChanged(nameof(IsModified));

    public void SetExtraGearOwnsStashWeaponsProvider(Func<bool> provider)
    {
        _extraGearOwnsStashWeaponsProvider = provider;
        RefreshComputedValues();
    }

    public void SetDependencyEnabledProvider(Func<bool> provider)
    {
        _dependencyEnabledProvider = provider;
        OnPropertyChanged(nameof(IsControlEnabled));
        OnPropertyChanged(nameof(IsControlVisible));
    }

    public void SetZoneScarcityProvider(Func<bool> provider)
    {
        _zoneScarcityProvider = provider;
        OnPropertyChanged(nameof(IsControlEnabled));
    }

    public void RefreshDependencyState()
    {
        OnPropertyChanged(nameof(IsControlEnabled));
        OnPropertyChanged(nameof(IsControlVisible));
    }

    public void RefreshComputedValues()
    {
        OnPropertyChanged(nameof(TechnicalDisplay));
        OnPropertyChanged(nameof(EffectiveDisplay));
        OnPropertyChanged(nameof(EffectiveDamageMultiplier));
        OnPropertyChanged(nameof(EffectiveDamageValue));
        OnPropertyChanged(nameof(EffectiveDetails));
        OnPropertyChanged(nameof(CooldownTimes));
        OnPropertyChanged(nameof(ValueMeaning));
        OnPropertyChanged(nameof(PracticalQuantityDisplay));
    }

    public void ChangeReferenceDifficulty(string difficulty, bool resetValue)
    {
        _referenceDifficulty = difficulty;
        OnPropertyChanged(nameof(ReferenceLabel));
        OnPropertyChanged(nameof(ReferenceNumber));
        OnPropertyChanged(nameof(ReferenceChoiceIndex));
        OnPropertyChanged(nameof(VanillaReferenceText));
        OnPropertyChanged(nameof(TickFrequency));
        OnPropertyChanged(nameof(IsAvailableForReferenceDifficulty));
        OnPropertyChanged(nameof(IsControlEnabled));
        OnPropertyChanged(nameof(IsControlVisible));

        if (resetValue)
            ResetToReference();
        else
        {
            OnPropertyChanged(nameof(CurrentDisplay));
            OnPropertyChanged(nameof(ChoiceIndex));
            OnPropertyChanged(nameof(ToggleStateLabel));
            OnPropertyChanged(nameof(TechnicalDisplay));
            OnPropertyChanged(nameof(RangeMinDisplay));
            OnPropertyChanged(nameof(RangeMaxDisplay));
            OnPropertyChanged(nameof(ValueMeaning));
            OnPropertyChanged(nameof(PracticalQuantityDisplay));
            OnPropertyChanged(nameof(IsModified));
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ResetToReference(bool notify = true)
    {
        var element = GetReferenceElement();
        if (IsSlider && element.ValueKind == JsonValueKind.Number)
        {
            // Tool defaults and vanilla CFG references are separate concepts.
            // Preserve the real source for writer diffing and preset metadata.
            var fixedDefault = Definition.Default.Mode == "fixedValue"
                ? Definition.Default.Value : null;
            _currentNumber = fixedDefault.HasValue
                ? NormalizeSliderValue(fixedDefault.Value)
                : element.GetDouble();
        }
        else if (IsRange && element.ValueKind == JsonValueKind.Number)
        {
            if (Id == "loot.droppedWeaponCondition")
            {
                _currentMinNumber = NpcWeaponConditionVanillaMin;
                _currentMaxNumber = NpcWeaponConditionVanillaMax;
            }
            else
            {
                _currentMinNumber = element.GetDouble();
                _currentMaxNumber = element.GetDouble();
            }
        }
        else if (IsToggle && element.ValueKind is JsonValueKind.True or JsonValueKind.False)
            _currentBoolean = element.GetBoolean();
        else if (IsChoiceSlider)
            _currentText = ElementToText(element);

        OnPropertyChanged(nameof(CurrentNumber));
        OnPropertyChanged(nameof(CurrentMinNumber));
        OnPropertyChanged(nameof(CurrentMaxNumber));
        OnPropertyChanged(nameof(RangeMinDisplay));
        OnPropertyChanged(nameof(RangeMaxDisplay));
        OnPropertyChanged(nameof(CurrentBoolean));
        // CurrentBoolean may be reset by assigning the backing field directly during a
        // baseline switch. Notify the derived ON/OFF label explicitly as well, otherwise
        // the checkbox can visually keep the previous text (most noticeably OFF when
        // switching to Master, whose Master-only toggles default to ON).
        OnPropertyChanged(nameof(ToggleStateLabel));
        OnPropertyChanged(nameof(CurrentText));
        OnPropertyChanged(nameof(ChoiceIndex));
        OnPropertyChanged(nameof(CurrentDisplay));
        OnPropertyChanged(nameof(TechnicalDisplay));
        OnPropertyChanged(nameof(RangeMinDisplay));
        OnPropertyChanged(nameof(RangeMaxDisplay));
        OnPropertyChanged(nameof(EffectiveDisplay));
        OnPropertyChanged(nameof(EffectiveDetails));
        OnPropertyChanged(nameof(CooldownTimes));
        OnPropertyChanged(nameof(IsModified));
        OnPropertyChanged(nameof(ReferenceLabel));
        OnPropertyChanged(nameof(ReferenceChoiceIndex));
        OnPropertyChanged(nameof(TickFrequency));
        OnPropertyChanged(nameof(ValueMeaning));
        OnPropertyChanged(nameof(PracticalQuantityDisplay));

        if (notify)
            StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public PresetValue ToPresetValue() => new()
    {
        Kind = Control,
        Number = IsSlider ? CurrentNumber : null,
        MinNumber = IsRange ? CurrentMinNumber : null,
        MaxNumber = IsRange ? CurrentMaxNumber : null,
        Boolean = IsToggle ? CurrentBoolean : null,
        Text = IsChoiceSlider ? CurrentText : null
    };

    public void ApplyPresetValue(PresetValue value)
    {
        // v0.9.26.44 changed NPC Weapon Condition from a multiplier slider to an
        // absolute MIN/MAX condition range. Preserve old user presets by converting
        // their multiplier into the old vanilla 25%-50% range before normal handling.
        if (Id == "loot.droppedWeaponCondition"
            && IsRange
            && string.Equals(value.Kind, "slider", StringComparison.Ordinal)
            && value.Number.HasValue)
        {
            CurrentMinNumber = Math.Clamp(NpcWeaponConditionVanillaMin * value.Number.Value, Minimum, Maximum);
            CurrentMaxNumber = Math.Clamp(NpcWeaponConditionVanillaMax * value.Number.Value, Minimum, Maximum);
            return;
        }

        // Older presets may not have Kind populated. When present, require it to
        // match the current catalog control so a changed parameter type cannot
        // silently consume the wrong JSON value shape.
        if (!string.IsNullOrWhiteSpace(value.Kind)
            && !string.Equals(value.Kind, Control, StringComparison.Ordinal))
        {
            return;
        }

        if (IsSlider && value.Number.HasValue)
            CurrentNumber = value.Number.Value;
        else if (IsRange)
        {
            if (value.MinNumber.HasValue || value.MaxNumber.HasValue)
            {
                if (value.MinNumber.HasValue)
                    CurrentMinNumber = value.MinNumber.Value;
                if (value.MaxNumber.HasValue)
                    CurrentMaxNumber = value.MaxNumber.Value;
            }
            else if (value.Number.HasValue)
            {
                // Backward compatibility with early range presets that used
                // a single Number field.
                CurrentMinNumber = value.Number.Value;
                CurrentMaxNumber = value.Number.Value;
            }
        }
        else if (IsToggle && value.Boolean.HasValue)
            CurrentBoolean = value.Boolean.Value;
        else if (IsChoiceSlider && value.Text is not null
                 && ChoiceOptions.Any(option => option.Value == value.Text))
            CurrentText = value.Text;
    }

    // Every slider snap keeps the difficulty's vanilla value reachable.
    private double NormalizeSliderValue(double value)
    {
        var clamped = Math.Clamp(value, Minimum, Maximum);
        return IsSlider ? ReferenceMagnet(clamped, NormalizeSliderGrid(value)) : clamped;
    }

    private double NormalizeSliderGrid(double value)
    {
        var clamped = Math.Clamp(value, Minimum, Maximum);
        if (!IsSlider)
            return clamped;
        if (ALifeIntegerCapSteps.Handles(Id))
            return ALifeIntegerCapSteps.Snap(Id, clamped, Minimum, Maximum, TickFrequency);
        if (_drinkDurationStepProvider is not null)
        {
            var step = _drinkDurationStepProvider();
            if (step > Epsilon)
            {
                // Source-aligned whole-second grid, regardless of the CFG
                // multiplier base or authored minimum.
                var snapped = Math.Round(clamped / step, MidpointRounding.AwayFromZero) * step;
                return Math.Clamp(snapped, Minimum, Maximum);
            }
        }
        if (UsesAbsoluteCatalogStep())
            return SnapToCatalogStep(clamped);

        if (Definition.Display?.Primary == "percent")
        {
            var snappedValue = Math.Round(clamped / PercentageStep, MidpointRounding.AwayFromZero) * PercentageStep;
            return Math.Clamp(snappedValue, Minimum, Maximum);
        }

        if (Definition.Display?.Primary is "percentOfVanilla" or "multiplierOfVanilla")
        {
            var reference = GetReferenceNumber();
            if (Math.Abs(reference) <= Epsilon)
                return clamped;

            var ratio = clamped / reference;
            var ratioStep = Definition.Display?.Primary == "multiplierOfVanilla" ? 0.01 : PercentageStep;
            var snappedRatio = Math.Round(ratio / ratioStep, MidpointRounding.AwayFromZero) * ratioStep;
            var snappedValue = snappedRatio * reference;
            return Math.Clamp(snappedValue, Minimum, Maximum);
        }

        // Raw sliders must honor the catalog step as well. Previously the WPF slider
        // advertised TickFrequency/SmallChange but raw values were accepted continuously,
        // so controls such as Starting Coupons (step 10) could land on 3-decimal values.
        return SnapToCatalogStep(clamped);
    }

    /// <summary>
    /// The difficulty's vanilla value stays reachable by dragging even when
    /// it is not on the step grid (e.g. NPC gun damage 0.17x on Novice): a
    /// raw value closer to the reference than to the nearest grid stop lands
    /// on the reference. Grid stops themselves are unaffected.
    /// </summary>
    public double ReferenceMagnet(double raw, double snapped)
    {
        var reference = GetReferenceNumber();
        if (!double.IsFinite(reference) || reference < Minimum - Epsilon
            || reference > Maximum + Epsilon)
            return snapped;
        return Math.Abs(raw - reference) < Math.Abs(raw - snapped) ? reference : snapped;
    }

    private bool UsesAbsoluteCatalogStep() =>
        string.Equals(Definition.Slider?.StepMode, "absolute", StringComparison.OrdinalIgnoreCase);

    private double SnapToCatalogStep(double clamped)
    {
        var step = Definition.Slider?.Step ?? 0.0;
        if (step <= Epsilon)
            return clamped;

        // Combat multipliers are tuned in 0.10x increments around 1.00x,
        // not around their sometimes-offset minimum (e.g. 0.25x).
        // Keep vanilla 1.00x reachable without changing native min/max.
        var origin = (Id is "survival.waterEffectDuration" or "survival.energyDrinkEffectDuration")
            ? 1.0 : Id.StartsWith("combat.", StringComparison.Ordinal)
            && !Id.StartsWith("combat.playerWeaponDamage", StringComparison.Ordinal)
            && !Id.StartsWith("combat.playerHeadshotMultiplier", StringComparison.Ordinal)
            && !Id.StartsWith("combat.weaponJamming", StringComparison.Ordinal)
            && Math.Abs(step - 0.1) < Epsilon ? 1.0 : Minimum;
        var offset = clamped - origin;
        var snappedSteps = Math.Round(offset / step, MidpointRounding.AwayFromZero);
        var snappedValue = origin + snappedSteps * step;
        return Math.Clamp(snappedValue, Minimum, Maximum);
    }

    private double NormalizeRangeValue(double value)
    {
        var clamped = Math.Clamp(value, Minimum, Maximum);
        if (UsesAbsoluteCatalogStep())
            return SnapToCatalogStep(clamped);

        var reference = GetReferenceNumber();
        if (Math.Abs(reference) <= Epsilon)
            return clamped;

        var ratio = clamped / reference;
        var snappedRatio = Math.Round(ratio / PercentageStep, MidpointRounding.AwayFromZero) * PercentageStep;
        return Math.Clamp(snappedRatio * reference, Minimum, Maximum);
    }

    private string FormatPercentOfReference(double value)
    {
        var reference = GetReferenceNumber();
        return Math.Abs(reference) > Epsilon
            ? $"{value / reference * 100:0}%"
            : value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private JsonElement GetReferenceElement()
    {
        if (Definition.Vanilla.TryGetValue(_referenceDifficulty, out var specific))
            return specific;
        if (Definition.Vanilla.TryGetValue("All", out var all))
            return all;
        return Definition.Vanilla.Values.FirstOrDefault();
    }

    private double GetReferenceNumber()
    {
        var element = GetReferenceElement();
        return element.ValueKind == JsonValueKind.Number ? element.GetDouble() : 0;
    }

    private string FormatVanillaValue(JsonElement element, bool isSharedValue)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            var value = element.GetDouble();
            var unit = string.IsNullOrWhiteSpace(Definition.Display?.Unit) ? string.Empty : $" {Definition.Display!.Unit}";

            // Difficulty multipliers are easiest to understand as their actual vanilla percentages.
            if (Definition.Display?.Primary == "percent")
            {
                if (Id == "survival.radiationStaminaDrainPenalty")
                    return $"{value * 100:+0.#;-0.#;0}%";

                return $"{value * 100:0.#}%";
            }

            if (Definition.Display?.Primary == "multiplier")
                return $"{value:0.##}×";

            // Shared direct-value parameters are displayed as vanilla 1x plus their real CFG value.
            if (Definition.Display?.Primary == "percentOfVanilla" && isSharedValue)
                return $"1×  ({value:0.#####}{unit})";

            return $"{value:0.#####}{unit}";
        }

        if (element.ValueKind == JsonValueKind.True)
            return "On";
        if (element.ValueKind == JsonValueKind.False)
            return "Off";
        if (element.ValueKind == JsonValueKind.Array)
        {
            var items = element.EnumerateArray().Select(FriendlyElementText).ToList();
            return items.Count == 0 ? "None" : string.Join(" + ", items);
        }

        return FriendlyElementText(element);
    }

    private void NotifyDerived()
    {
        OnPropertyChanged(nameof(CurrentDisplay));
        OnPropertyChanged(nameof(ChoiceIndex));
        OnPropertyChanged(nameof(ToggleStateLabel));
        OnPropertyChanged(nameof(TechnicalDisplay));
        OnPropertyChanged(nameof(RangeMinDisplay));
        OnPropertyChanged(nameof(RangeMaxDisplay));
        OnPropertyChanged(nameof(EffectiveDisplay));
        OnPropertyChanged(nameof(EffectiveDetails));
        OnPropertyChanged(nameof(CooldownTimes));
        OnPropertyChanged(nameof(IsModified));
        OnPropertyChanged(nameof(IsOwnValueModified));
        OnPropertyChanged(nameof(ValueMeaning));
        OnPropertyChanged(nameof(PracticalQuantityDisplay));
        StateChanged?.Invoke(this, EventArgs.Empty);
    }


    private static IReadOnlyList<VanillaMarkerViewModel> BuildVanillaMarkers(ParameterDefinition definition)
    {
        if (definition.Control != "slider" && definition.Control != "range")
            return Array.Empty<VanillaMarkerViewModel>();

        var result = new List<VanillaMarkerViewModel>();

        if (definition.Vanilla.TryGetValue("All", out var shared) && shared.ValueKind == JsonValueKind.Number)
        {
            result.Add(new VanillaMarkerViewModel("VANILLA", shared.GetDouble()));
        }
        else
        {
            var labels = new Dictionary<string, (string Long, string Short)>(StringComparer.Ordinal)
            {
                ["Novice"] = (definition.Id is "combat.mutantDamage" or MutantAggressionPolicy.SpecialAbilityRateId ? "Novice" : "N", "N"),
                ["Stalker"] = (definition.Id is "combat.mutantDamage" or MutantAggressionPolicy.SpecialAbilityRateId ? "Stalker" : "S", "S"),
                ["Veteran"] = (definition.Id is "combat.mutantDamage" or MutantAggressionPolicy.SpecialAbilityRateId ? "Veteran" : "V", "V"),
                ["Master"] = (definition.Id is "combat.mutantDamage" or MutantAggressionPolicy.SpecialAbilityRateId ? "Master" : "M", "M")
            };

            var raw = new List<(string Difficulty, string Long, string Short, double Value)>();
            foreach (var difficulty in new[] { "Novice", "Stalker", "Veteran", "Master" })
            {
                if (definition.Vanilla.TryGetValue(difficulty, out var value) && value.ValueKind == JsonValueKind.Number)
                {
                    var label = labels[difficulty];
                    raw.Add((difficulty, label.Long, label.Short, value.GetDouble()));
                }
            }

            result.AddRange(raw
                .GroupBy(x => Math.Round(x.Value, 9))
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var items = g.ToList();
                    var label = items.Count == 4
                        ? "VANILLA"
                        : items.Count > 1
                            ? string.Join("/", items.Select(x => x.Short))
                            : items[0].Long;
                    return new VanillaMarkerViewModel(label, items[0].Value);
                }));
        }

        // Optional explicit UX reference points can coexist with the vanilla difficulty markers.
        // They share the same click-to-snap interaction but do not affect automatic baseline/reset behavior.
        foreach (var marker in definition.Markers)
        {
            if (!string.IsNullOrWhiteSpace(marker.Label))
                result.Add(new VanillaMarkerViewModel(marker.Label, marker.Value));
        }

        // Merge labels that intentionally occupy the same slider position, e.g. VANILLA/WAIST.
        return result
            .GroupBy(x => Math.Round(x.Value, 9))
            .OrderBy(g => g.Key)
            .Select(g => new VanillaMarkerViewModel(
                NormalizeSliderMarkerLabel(string.Join(" / ", g.Select(x => x.Label).Distinct(StringComparer.Ordinal))),
                g.First().Value))
            .ToList();
    }


    private static IReadOnlyList<VanillaMarkerViewModel> BuildChoiceVanillaMarkers(
        ParameterDefinition definition,
        IReadOnlyList<ChoiceOptionViewModel> options)
    {
        if (definition.Control != "choiceSlider" || options.Count == 0)
            return Array.Empty<VanillaMarkerViewModel>();

        var difficultyLabels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Novice"] = "N",
            ["Stalker"] = "S",
            ["Veteran"] = "V",
            ["Master"] = "M"
        };

        var markers = new List<(string Label, double Value)>();
        foreach (var difficulty in new[] { "Novice", "Stalker", "Veteran", "Master" })
        {
            if (!definition.Vanilla.TryGetValue(difficulty, out var element))
                continue;

            var raw = ElementToText(element);
            var index = -1;
            for (var i = 0; i < options.Count; i++)
            {
                if (string.Equals(options[i].Value, raw, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
                markers.Add((difficultyLabels[difficulty], index));
        }

        return markers
            .GroupBy(x => x.Value)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var labels = g.Select(x => x.Label).ToList();
                var label = labels.Count == 4
                    ? "VANILLA"
                    : string.Join("/", labels);
                return new VanillaMarkerViewModel(NormalizeSliderMarkerLabel(label), g.Key);
            })
            .ToList();
    }

    private static string NormalizeSliderMarkerLabel(string label)
    {
        if (string.IsNullOrWhiteSpace(label))
            return label;

        var tokens = label
            .Split(new[] { '/', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(token => token == "VNL" ? "VANILLA" : token);

        return string.Join(" / ", tokens);
    }

    private static IReadOnlyList<ChoiceOptionViewModel> BuildChoiceOptions(ParameterDefinition definition)
    {
        if (definition.Control != "choiceSlider")
            return Array.Empty<ChoiceOptionViewModel>();

        // Corpse SmartLoot is a native list: every subset of the three
        // authored packages is valid. Canonical order keeps vanilla text.
        if (definition.ValueKind == "smartLootPreset")
            return NpcCorpsePackages.AllCombinations
                .Select(value => new ChoiceOptionViewModel(value, NpcCorpsePackages.Label(value)))
                .ToArray();

        var order = new[] { "Novice", "Stalker", "Veteran", "Master", "All" };
        var result = new List<ChoiceOptionViewModel>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var key in order.Concat(definition.Vanilla.Keys.Where(k => !order.Contains(k))))
        {
            if (!definition.Vanilla.TryGetValue(key, out var element))
                continue;

            var raw = ElementToText(element);
            if (!seen.Add(raw))
                continue;

            result.Add(new ChoiceOptionViewModel(raw, FriendlyChoiceLabel(element)));
        }

        return result;
    }

    private static string FriendlyChoiceLabel(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            var items = element.EnumerateArray().Select(FriendlyElementText).ToList();
            return items.Count == 0 ? "None" : string.Join(" + ", items);
        }

        return FriendlyElementText(element);
    }

    private static string FriendlyElementText(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.String)
            return ElementToText(element);

        return (element.GetString() ?? string.Empty) switch
        {
            "NPC_Medicine_Smart" => "Medicine",
            "NPC_Ammo_Smart" => "Ammo",
            "NPC_Water_Smart" => "Water",
            var value => value
        };
    }

    private static string ElementToText(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Number => element.GetDouble().ToString("0.#####", CultureInfo.InvariantCulture),
        JsonValueKind.True => "ON",
        JsonValueKind.False => "OFF",
        JsonValueKind.String => element.GetString() ?? string.Empty,
        JsonValueKind.Array => string.Join(", ", element.EnumerateArray().Select(ElementToText)),
        JsonValueKind.Null => "-",
        _ => element.ToString()
    };
}


public sealed record ChoiceOptionViewModel(string Value, string Label)
{
    public override string ToString() => Label;
}

public sealed record VanillaMarkerViewModel(string Label, double Value);
