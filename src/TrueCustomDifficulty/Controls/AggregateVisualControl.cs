using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using TrueCustomDifficulty.ViewModels;
using TrueCustomDifficulty.Models;
using TrueCustomDifficulty.Services;

namespace TrueCustomDifficulty.Controls;

/// <summary>
/// Reusable non-radar aggregate editor. Different Family values render the same backing
/// ParameterViewModels as curves, faders, dashboards, ladders, timelines, bands,
/// balance meters or distributions without changing preset/writer semantics.
/// </summary>
public sealed partial class AggregateVisualControl : FrameworkElement
{
    private const double Epsilon = 0.000001;

    private readonly Dictionary<string, ParameterViewModel> _parameters = new(StringComparer.Ordinal);
    // Read-only cross-panel inputs: visual calculations only, never reset/written here.
    private readonly Dictionary<string, ParameterViewModel> _linkedSources = new(StringComparer.Ordinal);
    // Read-only cross-tab input to Starvation's hypothetical full-HP timeline.
    // Deliberately excluded from the Starvation family's editable/reset members.
    private ParameterViewModel? _starvationMaxHp;
    private readonly List<HitTarget> _hitTargets = new();
    // Nine compact Standard/Rare Chance cards; tooltips are confined to their bounds.
    // Medical effective-pick preview uses the single original Veteran source pool.
    private bool _fatigueReloadInteraction;
    // RAD inspection only: no runtime clock, no persisted field simulation.
    private ParameterViewModel? _radiationMaxHp;
    private double _radLevel = 0.0;
    private bool _radRingDragging;
    private bool _radRingFocus;
    // Keep the completed 360-degree clockwise drag at 100 RAD.
    private bool _radRingHadScrub;
    private bool _radRingCompleted;

    private HitTarget? _dragTarget;
    private Rect _npcModCheckbox = Rect.Empty;
    private Rect _npcModKnobHit = Rect.Empty;
    private bool _npcModDragging;
    private bool _npcModFocused;
    private bool _npcModHoverCheckbox;
    private bool _npcModHoverKnob;
    private HitTarget? _hoverTarget;
    private int _hoverCouponMarker = -1;
    private readonly List<(Rect Hit, double Value, ParameterViewModel Parameter, int Index)> _couponMarkers = new();
    private ParameterViewModel? _selectedParameter;
    // Distinguish the two handles that edit one range-valued source parameter.
    private HitKind? _selectedHitKind;

    // The aggregate anchor owns the visible row, but each mixer channel must
    // activate its own parameter rationale in the parent view model.
    public event EventHandler<AggregateParameterSelectedEventArgs>? ParameterSelected;

    private void RaiseParameterSelected(ParameterViewModel parameter)
    {
        if (Family is "FlycatcherSlowdown" or "AnomalySpecialEffects" or "ServiceCostsBoard"
            or "CouponFlow" or "ItemWeightBoard" or "LairPopulation" or "ZoneWeather" or "TraderRestock" or "FallDamage" or "ArtifactHunting" or "StashSmartLoot" or "HumanTactics" or "HumanAwareness" or "EquipmentWearBalance"
            or "StashContentMix" or "StashMedicalComposition"
            or "StashGear" or "NpcLootLoadout" or "HumanCombatProfile" or "PlayerWeaponProfile"
            or "StarvationTimeline" or "SevereFatiguePenaltyBoard"
            or "TradingDashboard" or "RepairCurve" or "SleepingDashboard"
            or "RadiationBalance" or "StaminaCore" or "OverweightThresholds" or "ConsumableMixer"
            or "MasterLowHealth" or "MasterRadiationPenalty" or "MasterMedicalHealing")
        {
            // NPC LOOT: every selection inside a card reports that card and
            // its owning parameter, so the panel shows the card's own text.
            if (Family == "NpcLootLoadout" && _npcActiveCard is { } card
                && P(card.OwnerId) is { } owner)
            {
                ParameterSelected?.Invoke(this, new AggregateParameterSelectedEventArgs(owner, card));
                return;
            }
            ParameterSelected?.Invoke(this, new AggregateParameterSelectedEventArgs(parameter));
        }
    }

    // Source-audited mod Chance sidecar, not a native ParameterViewModel.
    public static readonly DependencyProperty ModItemsEnabledProperty = DependencyProperty.Register(
        nameof(ModItemsEnabled), typeof(bool), typeof(AggregateVisualControl),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender
            | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
    public bool ModItemsEnabled
    {
        get => (bool)GetValue(ModItemsEnabledProperty);
        set => SetCurrentValue(ModItemsEnabledProperty, value);
    }

    // Lock optional mod editing during the same build phase as the former WPF strip.
    public static readonly DependencyProperty ModItemsEditorAvailableProperty = DependencyProperty.Register(
        nameof(ModItemsEditorAvailable), typeof(bool), typeof(AggregateVisualControl),
        new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
    public bool ModItemsEditorAvailable
    {
        get => (bool)GetValue(ModItemsEditorAvailableProperty);
        set => SetCurrentValue(ModItemsEditorAvailableProperty, value);
    }

    public static readonly DependencyProperty ModItemsRemovalProperty = DependencyProperty.Register(
        nameof(ModItemsRemoval), typeof(double), typeof(AggregateVisualControl),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender
            | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
    public double ModItemsRemoval
    {
        get => (double)GetValue(ModItemsRemovalProperty);
        set => SetCurrentValue(ModItemsRemovalProperty, Math.Round(Math.Clamp(value, 0.0, 1.0), 2));
    }

    public static readonly DependencyProperty ParametersProperty = DependencyProperty.Register(
        nameof(Parameters),
        typeof(IEnumerable),
        typeof(AggregateVisualControl),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnBindingChanged));

    public static readonly DependencyProperty FamilyProperty = DependencyProperty.Register(
        nameof(Family),
        typeof(string),
        typeof(AggregateVisualControl),
        new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure, OnBindingChanged));

    // Preserve Base Preset for native field math; the global category panel
    // never filters knobs by rank, branch, prototype or difficulty.
    public static readonly DependencyProperty SelectedReferenceDifficultyProperty =
        DependencyProperty.Register(
            nameof(SelectedReferenceDifficulty),
            typeof(string),
            typeof(AggregateVisualControl),
            new FrameworkPropertyMetadata("Novice",
                FrameworkPropertyMetadataOptions.AffectsRender, OnReferenceDifficultyChanged));

    private static void OnReferenceDifficultyChanged(
        DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (AggregateVisualControl)d;
        if (control.Family != "StashContentMix")
            return;
        // No rank/branch selection exists in this global category UI.
        control.InvalidateVisual();
    }

    public IEnumerable? Parameters
    {
        get => (IEnumerable?)GetValue(ParametersProperty);
        set => SetValue(ParametersProperty, value);
    }

    public string Family
    {
        get => (string)GetValue(FamilyProperty);
        set => SetValue(FamilyProperty, value);
    }

    public string SelectedReferenceDifficulty
    {
        get => (string)GetValue(SelectedReferenceDifficultyProperty);
        set => SetValue(SelectedReferenceDifficultyProperty, value);
    }

    public AggregateVisualControl()
    {
        Focusable = true;
        // Family heights vary: compact two-setting boards may be under 320px.
        // WPF must not inflate those boards to a stale global minimum.
        MinHeight = 0.0;
        SnapsToDevicePixels = true;
        Cursor = Cursors.Arrow;
        Loaded += (_, _) => RebindParameters();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // The paired Economy dashboard cards must measure at their actual host
        // width rather than demanding the unrelated 520-DIP plot minimum.
        var compactBoard = Family is "CouponFlow" or "TradingDashboard"
            or "ServiceCostsBoard" or "RepairCurve"
            or "MasterLowHealth" or "MasterRadiationPenalty";
        var minimumWidth = compactBoard ? 280.0 : 520.0;
        var width = double.IsInfinity(availableSize.Width) ? 760.0
            : Math.Max(minimumWidth, availableSize.Width);
        return new Size(width, GetDesiredHeight(Family, width));
    }

    private static void OnBindingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((AggregateVisualControl)d).RebindParameters();

    private void RebindParameters()
    {
        foreach (var parameter in _parameters.Values)
            parameter.PropertyChanged -= Parameter_PropertyChanged;
        foreach (var parameter in _linkedSources.Values)
            parameter.PropertyChanged -= Parameter_PropertyChanged;
        _linkedSources.Clear();
        if (_starvationMaxHp is not null)
            _starvationMaxHp.PropertyChanged -= Parameter_PropertyChanged;
        _starvationMaxHp = null;
        if (_radiationMaxHp is not null)
            _radiationMaxHp.PropertyChanged -= Parameter_PropertyChanged;
        _radiationMaxHp = null;

        _parameters.Clear();

        // Observe Max HP without adding it to GetFamilyIds: group reset (R)
        // must never reset the Health tab from the Starvation panel.
        if (Family == "StarvationTimeline" && Parameters is not null)
        {
            _starvationMaxHp = Parameters.OfType<ParameterViewModel>()
                .FirstOrDefault(p => p.Id == "health.maxHP");
            if (_starvationMaxHp is not null)
                _starvationMaxHp.PropertyChanged += Parameter_PropertyChanged;
        }

        // Read-only full-HP reference. Never part of Radiation family reset/writes.
        if (Family == "RadiationBalance" && Parameters is not null)
        {
            _radiationMaxHp = Parameters.OfType<ParameterViewModel>()
                .FirstOrDefault(p => p.Id == "health.maxHP");
            if (_radiationMaxHp is not null)
                _radiationMaxHp.PropertyChanged += Parameter_PropertyChanged;
        }

        var linkedIds = Family switch
        {
            "ConsumableMixer" => new[] { "stamina.maxSP", "stamina.maxCarryWeight" },
            "SleepingDashboard" => new[] { "health.maxHP" },
            "FatigueCurve" => new[] { "survival.sleepEligibilityThreshold" },
            "RepairCurve" => new[] { "economy.repairCostBase" },
            // Preview-only cross-family inputs: observe source changes without
            // adding them to this board's edit/reset membership.
            "StashContentMix" => new[]
            {
                "loot.stashMedicalBandageBias", "loot.stashMedicalMedkitBias",
                "loot.stashMedicalArmyMedkitBias", "loot.stashMedicalAntiRadBias",
                "loot.stashMedicalBandageChanceScale", "loot.stashMedicalMedkitChanceScale",
                "loot.stashMedicalArmyMedkitChanceScale", "loot.stashMedicalAntiRadChanceScale",
                // Medical/amount preview-only links remain independent of
                // the three ammo quantity sources owned by this family.
                "loot.stashMedkitMinCount", "loot.stashMedkitMaxCount",
                "loot.stashArmyMedkitMinCount", "loot.stashArmyMedkitMaxCount",
                "loot.cheapStashGrenadeQuantity",
                StashEffectiveState.SmartEnabledId,
                StashEffectiveState.SmartStockedId, StashEffectiveState.SmartShortId,
                StashEffectiveState.SmartMedsId, StashEffectiveState.SmartAmmoId,
                StashEffectiveState.SmartFoodDrinksId, StashEffectiveState.SmartGrenadesId
            },
            "StashMedicalComposition" => new[]
            {
                "loot.stashMixMedical", "loot.genericStashReduction",
                StashEffectiveState.SmartEnabledId,
                StashEffectiveState.SmartStockedId, StashEffectiveState.SmartShortId,
                StashEffectiveState.SmartMedsId
            },
            // The set-chance bars follow every input of the stash SmartLoot endpoints.
            // Basic cells (stashMix*) no longer reach SmartLoot (2026-11-17).
            "StashSmartLoot" => new[]
            {
                "loot.genericStashReduction",
                "loot.stashMedicalBandageBias", "loot.stashMedicalMedkitBias",
                "loot.stashMedicalArmyMedkitBias", "loot.stashMedicalAntiRadBias",
                "loot.stashMedicalBandageChanceScale", "loot.stashMedicalMedkitChanceScale",
                "loot.stashMedicalArmyMedkitChanceScale", "loot.stashMedicalAntiRadChanceScale"
            },
            "NpcLootLoadout" => new[] { "economy.traderMinBuyCondition" },
            _ => Array.Empty<string>()
        };
        if (Parameters is not null)
            foreach (var source in Parameters.OfType<ParameterViewModel>())
                if (linkedIds.Contains(source.Id, StringComparer.Ordinal))
                {
                    _linkedSources[source.Id] = source;
                    source.PropertyChanged += Parameter_PropertyChanged;
                }

        var familyIds = GetFamilyIds(Family);
        if (Parameters is not null && familyIds.Count > 0)
        {
            var wanted = new HashSet<string>(familyIds, StringComparer.Ordinal);

            foreach (var parameter in Parameters.OfType<ParameterViewModel>())
            {
                if (!wanted.Contains(parameter.Id))
                    continue;

                _parameters[parameter.Id] = parameter;
                parameter.PropertyChanged += Parameter_PropertyChanged;
            }
        }

        _npcModDragging = false;
        _npcModFocused = false;
        _npcModCheckbox = Rect.Empty;
        _npcModKnobHit = Rect.Empty;
        _npcModHoverKnob = false;
        _radRingDragging = false;
        _radRingFocus = false;
        _radRingHadScrub = false;
        _radRingCompleted = false;
        _dragTarget = null;
        _hoverTarget = null;
        Cursor = Cursors.Arrow;
        _selectedParameter = null;
        _selectedHitKind = null;
        InvalidateMeasure();
        InvalidateVisual();
    }

    private void Parameter_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Switching SmartLoot packages changes the occupied board height.
        if (Family == "NpcLootLoadout"
            && sender is ParameterViewModel { Id: "loot.npcCorpseBonus" }
            && e.PropertyName == nameof(ParameterViewModel.CurrentText))
        {
            if (!NpcBonusPackageSelected()
                && _selectedParameter?.Id == "loot.npcWeaponAmmoSupply")
            {
                _selectedParameter = null;
                _selectedHitKind = null;
                _hoverTarget = null;
            }
            InvalidateMeasure();
        }

        if (e.PropertyName is nameof(ParameterViewModel.CurrentNumber)
            or nameof(ParameterViewModel.TickFrequency)
            or nameof(ParameterViewModel.CurrentBoolean)
            or nameof(ParameterViewModel.DrinkDurationOverrideEnabled)
            or nameof(ParameterViewModel.Maximum)
            or nameof(ParameterViewModel.CurrentText)
            or nameof(ParameterViewModel.CurrentMinNumber)
            or nameof(ParameterViewModel.CurrentMaxNumber)
            or nameof(ParameterViewModel.ReferenceChoiceIndex)
            or nameof(ParameterViewModel.ReferenceNumber)
            or nameof(ParameterViewModel.CurrentDisplay)
            or nameof(ParameterViewModel.IsModified)
            or nameof(ParameterViewModel.IsControlEnabled))
        {
            InvalidateVisual();
        }
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        // Every card drawn below reports itself to the shared white-hover layer.
        using var cardScope = _cardHover.BeginRender();
        _hitTargets.Clear();

        var text = FindBrush("TextBrush", Brushes.White);
        var muted = FindBrush("RadarMutedTextBrush", Brushes.Gray);
        var border = FindBrush("BorderBrush", Brushes.DimGray);
        var soft = FindBrush("BorderSoftBrush", border);
        var accent = FindBrush("AccentBrush", Brushes.Goldenrod);
        var panel = FindBrush("PanelAltBrush", Brushes.Black);

        IndustrialChrome.DrawFrame(
            dc,
            new Rect(2, 2, Math.Max(0.0, ActualWidth - 4.0), Math.Max(0.0, ActualHeight - 4.0)),
            panel,
            border,
            accent,
            soft,
            8.0,
            accentEdge: true,
            technicalMarks: true);

        switch (Family)
        {
            case "ServiceCostsBoard":
                DrawServicePriceKnobs(dc, text, muted, border, accent, panel);
                break;
            case "CouponFlow":
                DrawCouponFlow(dc, text, muted, border, accent, panel);
                break;
            case "ItemWeightBoard":
                DrawEquipmentWeightBoard(dc, text, muted, border, accent, panel);
                break;
            case "LairPopulation":
                DrawLairPopulationBoard(dc, text, muted, border, accent, panel);
                break;
            case "ZoneWeather":
                DrawZoneWeatherBoard(dc, text, muted, border, accent, panel);
                break;
            case "TraderRestock":
                DrawTraderRestockBoard(dc, text, muted, border, accent, panel);
                break;
            case "FallDamage":
                DrawFallDamageBoard(dc, text, muted, border, accent, panel);
                break;
            case "ArtifactHunting":
                DrawArtifactHunting(dc, text, muted, border, accent, panel);
                break;
            case "HumanTactics":
                DrawHumanTacticsBoard(dc, text, muted, border, accent, panel);
                break;
            case "HumanAwareness":
                DrawHumanAwarenessRadar(dc, text, muted, border, accent, panel);
                break;
            case "FlycatcherSlowdown":
                DrawFlycatcherSlowdown(dc, text, muted, border, soft, accent, panel);
                break;
            case "AnomalySpecialEffects":
                DrawAnomalySpecialEffects(dc, text, muted, border, accent, panel);
                break;
            case "NpcLootLoadout":
                DrawNpcLootLoadout(dc, text, muted, border, accent, panel);
                break;
            case "WorldLootLayout":
                DrawWorldLootLayout(dc, text, muted, border, accent, panel);
                break;
            case "StashContentMix":
                DrawStashContentMix(dc, text, muted, border, accent, panel);
                break;
            case "StashMedicalComposition":
                DrawStashMedicalComposition(dc, text, muted, border, accent, panel);
                break;
            case "StashGear":
                DrawStashGear(dc, text, muted, border, accent, panel);
                break;
            case "StashSmartLoot":
                DrawStashSmartLoot(dc, text, muted, border, accent, panel);
                break;
            case "StaminaCore":
                DrawStaminaMovementBoard(dc, text, muted, border, accent, panel);
                break;
            case "OverweightThresholds":
                DrawOverweightThresholdBoard(dc, text, muted, border, accent, panel);
                break;
            case "WaterStaminaPressure":
                DrawWaterStaminaBoard(dc, text, muted, border, accent, panel);
                break;
            case "FatigueCurve":
                DrawFatigueCurve(dc, text, muted, border, soft, accent, panel);
                break;
            case "EquipmentWearBalance":
                DrawEquipmentWearBalance(dc, text, muted, border, soft, accent, panel);
                break;
            case "HumanCombatProfile":
                DrawHumanCombatProfile(dc, text, muted, border, soft, accent, panel);
                break;
            case "PlayerWeaponProfile":
                DrawYourWeaponsKnobs(dc, text, muted, border, accent, panel);
                break;
            case "CoreHealthDashboard":
                DrawCoreHealthDashboard(dc, text, muted, border, accent, panel);
                break;
            case "SevereFatiguePenaltyBoard":
                DrawSevereFatiguePenaltyBoard(dc, text, muted, border, soft, accent, panel);
                break;
            case "MasterMedicalHealing":
                DrawMasterMedicalHealing(dc, text, muted, border, soft, accent, panel);
                break;
            case "MasterLowHealth":
            case "MasterRadiationPenalty":
                DrawMasterConditionalPenalty(dc, text, muted, border, soft, accent, panel);
                break;
            case "ConsumableMixer":
                DrawConsumableMixer(dc, text, muted, border, accent, panel);
                break;
            case "SleepingDashboard":
                DrawSleepingDashboard(dc, text, muted, border, accent, panel);
                break;
            case "HungerLadder":
                DrawHungerLadder(dc, text, muted, border, soft, accent, panel);
                break;
            case "StarvationTimeline":
                DrawStarvationTimeline(dc, text, muted, border, soft, accent, panel);
                break;
            case "RadiationBalance":
                DrawRadiationBalance(dc, text, muted, border, soft, accent, panel);
                break;
            case "TradingDashboard":
                DrawTradingDashboard(dc, text, muted, border, accent, panel);
                break;
            case "RepairCurve":
                DrawRepairCurve(dc, text, muted, border, accent, panel);
                break;
            case "AmmoDistribution":
                DrawAmmoDistribution(dc, text, muted, border, soft, accent, panel);
                break;
            default:
                DrawHeader(dc, "VISUAL CONTROL", "Nothing to show here.", text, muted, accent);
                break;
        }

        // One canonical overlay owns hover feedback for all ordinary native
        // horizontal / vertical / range / choice handles and switch indicators.
        // Graph joint handles call the same helper at their derived coordinates.
        DrawHoveredHandle(dc, accent);

        // NPC LOOT owns an explicit card layer (NpcLootCards); every other
        // family uses the generic recorded cards.
        _cardHover.Finish(_hitTargets.Select(target => target.HitRect), RenderSize);
        if (Family is not ("NpcLootLoadout" or "HumanTactics"))
            _cardHover.DrawHover(dc);
    }

    private void DrawHoveredHandle(DrawingContext dc, Brush accent)
    {
        var target = _hoverTarget;
        if (target is null || !target.Parameter.IsControlEnabled
            || IsNpcBonusSliderLocked(target.Parameter))
            return;

        var source = target.Parameter;
        // All three Equipment rings draw their own matching Combat-style halo.
        // The generic map-center glow would be in the wrong position here.
        if (Family is "EquipmentWearBalance" or "FlycatcherSlowdown"
            or "AnomalySpecialEffects" or "PlayerWeaponProfile"
            or "HumanAwareness" or "HumanTactics")
            return;
        if (Family == "HumanCombatProfile" && target.Kind == HitKind.Knob)
            return;
        // Crosshair X/Y handles already draw the exact shared glow at their
        // own axes. Avoid a second overlay from their broad plot map rect.
        if (Family == "HumanCombatProfile"
            && target.Kind is HitKind.Horizontal or HitKind.Vertical
            && target.MapRect.Width > 100.0 && target.MapRect.Height > 100.0)
            return;
        // The Hunger LOW control already draws its own glow at (lowX, Y(0)).
        // Its horizontal hit target maps X across the tall 2D graph: the
        // generic overlay would place a second ring at the plot's mid-height.
        // Keep only the real LOW handle glow, as with the other Hunger joints.
        if (Family == "HungerLadder"
            && target.Kind == HitKind.Horizontal
            && source.Id == "survival.hungerLowThreshold")
            return;
        // The Overweight Profile draws two curves and two handle positions.
        // Generic rail glow would appear at the wrong position or twice.
        if (Family == "OverweightThresholds")
            return;
        if (Family == "SleepingDashboard"
            && target.Kind == HitKind.Horizontal
            && source.Id == "survival.minimumSleepHours")
            return;
        // Landmark captions snap to exact authored values. Their tiny fixed
        // mapping rectangles are not actual handles, so suppress the
        // generic selection glow on the caption.
        if (Family == "StaminaCore"
            && target.Kind == HitKind.Horizontal
            && source.Id == "stamina.vaultMaxHeight"
            && Math.Abs(target.VisualMaximum - target.VisualMinimum) < Epsilon)
            return;
        if (target.Kind == HitKind.Vertical
            && Family is ("SevereFatiguePenaltyBoard" or "RadiationBalance"
                or "RepairCurve"))
            return;
        if (Family == "TradingDashboard"
            && target.Kind == HitKind.Horizontal
            && target.Parameter.Id is ("economy.buyCondition" or "economy.sellCondition"))
            return;
        // Medical MIN/MAX use converted display values (MAX 0 stored = 5 shown),
        // and separated Y centers when handles overlap. Their local renderer
        // owns the precisely positioned glow. OFF/ON buttons use borders,
        // never a projected numeric-value halo between the two cells.
        if (Family == "StashMedicalComposition"
            && (source.Id == "loot.stashMedicalAntiRadBias"
                || IsStashMedicalMin(source.Id)
                || IsStashMedicalMax(source.Id)))
            return;
        var range = Math.Max(0.000001, target.VisualMaximum - target.VisualMinimum);
        // The two NPC condition handles share one rail except when they
        // nearly overlap, where both real centers are separated by 7 DIP.
        // Hover glow must follow the rendered center, not the track center.
        var conditionSplit = Family == "NpcLootLoadout" && source.IsRange
            && Math.Abs(ValueToX(source.CurrentMinNumber, target.VisualMinimum,
                    target.VisualMaximum, target.MapRect, false)
                - ValueToX(source.CurrentMaxNumber, target.VisualMinimum,
                    target.VisualMaximum, target.MapRect, false)) < 16.0;
        var conditionOffset = conditionSplit ? 7.0 : 0.0;
        var center = target.Kind switch
        {
            HitKind.Horizontal => new Point(
                ValueToX(source.CurrentNumber, target.VisualMinimum,
                    target.VisualMaximum, target.MapRect, target.Reverse),
                target.MapRect.Top + target.MapRect.Height / 2.0),
            HitKind.Vertical => new Point(
                target.MapRect.Left + target.MapRect.Width / 2.0,
                ValueToY(source.CurrentNumber, target.VisualMinimum,
                    target.VisualMaximum, target.MapRect)),
            HitKind.RangeMin => new Point(
                ValueToX(source.CurrentMinNumber, target.VisualMinimum,
                    target.VisualMaximum, target.MapRect, false),
                target.MapRect.Top + target.MapRect.Height / 2.0
                    - conditionOffset),
            HitKind.RangeMax => new Point(
                ValueToX(source.CurrentMaxNumber, target.VisualMinimum,
                    target.VisualMaximum, target.MapRect, false),
                target.MapRect.Top + target.MapRect.Height / 2.0
                    + conditionOffset),
            HitKind.Choice when Family == "NpcLootLoadout" =>
                new Point(double.NaN, double.NaN), // chip hover uses chip border
            HitKind.Choice => new Point(
                target.MapRect.Left + target.MapRect.Width *
                    Math.Clamp((source.ChoiceIndex - target.VisualMinimum) / range, 0.0, 1.0),
                target.MapRect.Top + target.MapRect.Height / 2.0),
            // Hovering the reference/Base marker must remain unobtrusive.
            _ => new Point(double.NaN, double.NaN)
        };

        if (double.IsFinite(center.X) && double.IsFinite(center.Y))
            ControlHoverGlow.Draw(dc, center, accent, hovered: true);
    }

    // Anomalies are four independent source-exact panels: global strength,
    // eleven individual damage scalers (the dedicated radar), a 2D Flycatcher,
    // and three special-effect sources. No six-strip mixer remains.

    // Economy panels reuse the same compact Stamina-style horizontal controls.
    // Shared compact Economy card dimensions remain in use by the original
    // item-weight panels and their Stamina Usage-style source editors.
    private static int EconomyColumns(double width) => width >= 672.0 ? 2 : 1;

    // Full-width top-level sections may be wide; their editable cards stay compact.
    // Measure and render use the same 672-DIP single/two-column breakpoint.
    private static double EconomyCardWidth(double width, int columns)
    {
        const double gap = 12.0;
        var available = (Math.Max(1.0, width - 32.0) - gap * (columns - 1)) / columns;
        return Math.Max(1.0, Math.Min(available, columns == 2 ? 370.0 : 440.0));
    }

    private static double EconomyBoardHeight(double width, int count)
    {
        var rows = (count + EconomyColumns(width) - 1) / EconomyColumns(width);
        return 48.0 + rows * 94.0 + 12.0;
    }

    private static double CouponBoardHeight(double width)
        => width >= 390.0 ? 274.0 : 367.0;

    // Three service knobs fit one row only when labels and full dial hit zones
    // have enough room; narrower hosts use a two-plus-one arrangement.
    private static double ServicePriceBoardHeight(double width)
        => width >= 470.0 ? 242.0 : 438.0;

    // Card readout: the current value, or a derived line (seconds, metres)
    // for the human tactics / awareness cards; rail ends stay EconomyValue.
    // Combat cards show the concrete result only (seconds, metres, spread);
    // the slider factor is not a game value by itself and stays in the panel.
    private static string CardReadout(ParameterViewModel parameter)
        => CardValue(parameter, parameter.CurrentNumber);

    private static string CardValue(ParameterViewModel parameter, double value)
        => HumanCombatPolicy.CardText(parameter.Id, value, parameter.ReferenceNumber)
            ?? ArtifactSpawnPolicy.CardText(parameter.Id, value)
            ?? EconomyValue(parameter, value);

    // Track ends: the first concrete figure only ("80–140 s", "20 m", "400%",
    // "4× slower", "3 artifacts"),
    // so both ends fit under narrow cards.
    private static readonly System.Text.RegularExpressions.Regex EndpointFigure =
        new(@"\d+(?:\.\d+)?(?:–\d+(?:\.\d+)?)?\s?(?:%|s\b|m\b|× (?:faster|slower)|artifacts?\b)");

    private static string CardEndpoint(ParameterViewModel parameter, double value)
    {
        if ((HumanCombatPolicy.CardText(parameter.Id, value, parameter.ReferenceNumber)
                ?? ArtifactSpawnPolicy.CardText(parameter.Id, value)) is not { } concrete)
            return EconomyValue(parameter, value);
        var figure = EndpointFigure.Match(concrete);
        return figure.Success ? figure.Value : concrete;
    }

    // Generic compact board of economy-style cards (two columns when wide).
    private void DrawCardBoard(DrawingContext dc, string title, (string Id, string Label)[] controls,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        DrawCenteredText(dc, title,
            new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        var columns = EconomyColumns(ActualWidth);
        var cardWidth = EconomyCardWidth(ActualWidth, columns);
        const double gap = 12.0;
        var bankWidth = columns * cardWidth + (columns - 1) * gap;
        var left = (ActualWidth - bankWidth) / 2.0;
        for (var i = 0; i < controls.Length; i++)
        {
            var rect = new Rect(left + (i % columns) * (cardWidth + gap),
                48.0 + (i / columns) * 94.0, cardWidth, 80.0);
            DrawEconomyCard(dc, P(controls[i].Id), controls[i].Label,
                rect, text, muted, border, accent, panel);
        }
    }

    private static string EconomyValue(ParameterViewModel parameter, double value)
        => parameter.Id switch
        {
            "economy.startingMoney" => value.ToString("N0", CultureInfo.InvariantCulture),
            ZoneTimersPolicy.EmissionWarningId => $"{value:0} s",
            ZoneTimersPolicy.TraderRestockId => $"{value:0} h",
            ZoneTimersPolicy.StalkerRestockId => $"{value:0} {(Math.Round(value) == 1 ? "day" : "days")}",
            "economy.repairCostBase" or "economy.traderMinBuyCondition" or "economy.itemValueFloor"
                or "environment.flycatcherMovementSpeed" or "environment.flycatcherTurnSpeed" => $"{value * 100.0:0.#}%",
            _ => $"{value:0.##}×"
        };

    // Money Flow / compact native coupons counter + two independent reward meters.
    // This is a number editor, not a fake 0..100000 progress bar. The exact
    // source-native step remains 10 coupons (keyboard and wheel share it).
    private void DrawCouponFlow(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "COUPONS & REWARDS", "", text, muted, accent);
        var width = Math.Min(620.0, ActualWidth - 28.0);
        var left = (ActualWidth - width) / 2.0;
        DrawStartingCouponsRail(dc, P("economy.startingMoney"),
            new Rect(left, 49.0, width, 96.0), text, muted, border, accent, panel);
        DrawText(dc, "QUEST REWARDS", new Point(left + 8.0, 158.0),
            10.0, muted, FontWeights.Bold);

        var twoColumns = ActualWidth >= 390.0;
        const double gap = 10.0;
        var cardWidth = twoColumns ? (width - gap) / 2.0 : width;
        DrawTradingMeter(dc, P("economy.mainQuestReward"), "MAIN QUEST",
            new Rect(left, 175.0, cardWidth, 84.0), false,
            text, muted, border, accent, panel);
        DrawTradingMeter(dc, P("economy.sideQuestReward"), "SIDE QUEST",
            new Rect(twoColumns ? left + cardWidth + gap : left,
                twoColumns ? 175.0 : 268.0, cardWidth, 84.0), false,
            text, muted, border, accent, panel);
    }

    // A direct-position 0..100,000-coupon rail replaces tedious +/- clicks.
    // Value changes use the *native* 10-coupon step on drag and keyboard.
    private void DrawStartingCouponsRail(
        DrawingContext dc, ParameterViewModel? coupons, Rect card,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .62),
            new Pen(border, .9), card, 4.0, 4.0);
        DrawText(dc, "STARTING COUPONS", new Point(card.Left + 12.0, card.Top + 8.0),
            10.2, text, FontWeights.Bold);
        if (coupons is null)
            return;

        _couponMarkers.Clear();
        var changed = coupons.IsControlEnabled && coupons.IsValueModifiedFromReference();
        DrawRightAlignedText(dc,
            coupons.CurrentNumber.ToString("N0", CultureInfo.InvariantCulture),
            new Point(card.Right - 13.0, card.Top + 5.0),
            15.0,
            changed ? ReadoutInk.Numbers(accent, text) : coupons.IsControlEnabled ? text : muted,
            FontWeights.Bold);

        var track = new Rect(card.Left + 18.0, card.Top + 45.0,
            Math.Max(1.0, card.Width - 36.0), 12.0);
        var y = track.Top + track.Height / 2.0;
        var x = ValueToX(coupons.CurrentNumber, coupons.Minimum,
            coupons.Maximum, track, reverse: false);
        var referenceX = ValueToX(coupons.ReferenceNumber, coupons.Minimum,
            coupons.Maximum, track, reverse: false);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(border, .32), null, track, 3, 3);
        dc.DrawLine(new Pen(CloneWithOpacity(coupons.IsControlEnabled ? accent : muted, .8), 4.0),
            new Point(track.Left, y), new Point(x, y));
        for (var index = 0; index <= 4; index++)
        {
            var tickValue = coupons.Minimum
                + index * (coupons.Maximum - coupons.Minimum) / 4.0;
            var tickX = ValueToX(tickValue, coupons.Minimum,
                coupons.Maximum, track, reverse: false);
            dc.DrawLine(new Pen(muted, .9),
                new Point(tickX, y - 5.0), new Point(tickX, y + 5.0));
            var label = (tickValue / 1000.0).ToString("0", CultureInfo.InvariantCulture) + "K";
            DrawCenteredText(dc, label,
                new Point(tickX, card.Bottom - 16.0), 9.0,
                coupons.IsControlEnabled && _hoverCouponMarker == index ? Brushes.White : muted,
                FontWeights.SemiBold);
            if (coupons.IsControlEnabled)
                _couponMarkers.Add((
                    new Rect(tickX - 18.0, card.Bottom - 24.0, 36.0, 25.0),
                    tickValue, coupons, index));
        }
        dc.DrawLine(new Pen(muted, 2.0), new Point(referenceX, y - 10.0),
            new Point(referenceX, y + 10.0));
        var hovered = _hoverTarget?.Kind == HitKind.Horizontal
            && ReferenceEquals(_hoverTarget.Parameter, coupons);
        ControlHoverGlow.Draw(dc, new Point(x, y), accent, hovered);
        dc.DrawEllipse(panel, new Pen(coupons.IsControlEnabled ? accent : muted,
            hovered ? 2.8 : 1.7), new Point(x, y), 6.5, 6.5);

        AddHorizontalTarget(coupons,
            new Rect(track.Left - 8.0, track.Top - 12.0,
                track.Width + 16.0, track.Height + 24.0),
            track, coupons.Minimum, coupons.Maximum);
    }

    // Three independent source knobs. In narrow columns their two-row
    // arrangement follows the same measured break point as GetDesiredHeight.
    private void DrawServicePriceKnobs(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "SERVICE PRICES", "", text, muted, accent);
        var channels = new (string Id, string Label)[]
        {
            ("economy.fastTravelCost", "GUIDE TRAVEL FEES"),
            ("economy.upgradeCost", "UPGRADES"),
            ("economy.repairCostBase", "BASE REPAIR")
        };
        var columns = ActualWidth >= 470.0 ? 3 : 2;
        const double gap = 10.0;
        var bankWidth = Math.Min(606.0, ActualWidth - 30.0);
        var cellWidth = Math.Min(194.0, (bankWidth - (columns - 1) * gap) / columns);
        for (var i = 0; i < channels.Length; i++)
        {
            var column = i % columns;
            var row = i / columns;
            var lastRowCount = Math.Min(columns, channels.Length - row * columns);
            var rowWidth = lastRowCount * cellWidth + (lastRowCount - 1) * gap;
            var rowLeft = (ActualWidth - rowWidth) / 2.0;
            DrawSourceKnob(dc, P(channels[i].Id), channels[i].Label,
                new Rect(rowLeft + column * (cellWidth + gap),
                    (columns == 3 ? Math.Max(49.0, (ActualHeight - 181.0) / 2.0) : 49.0)
                        + row * 191.0, cellWidth, 181.0),
                text, muted, border, accent, panel,
                percentageReadout: channels[i].Id == "economy.repairCostBase");
        }
    }

    private void DrawEconomyCard(
        DrawingContext dc, ParameterViewModel? parameter, string label, Rect card,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9), card, 4.0, 4.0);
        if (parameter is null)
        {
            dc.DrawText(CreateText(label, 10.0, text, FontWeights.Bold,
                    Math.Max(1.0, card.Width - 24.0)),
                new Point(card.Left + 12.0, card.Top + 9.0));
            DrawText(dc, "PARAMETER UNAVAILABLE",
                new Point(card.Left + 12.0, card.Top + 34.0),
                9.0, muted, FontWeights.Normal);
            return;
        }

        var modified = parameter.IsValueModifiedFromReference();
        var value = CardReadout(parameter);
        var readout = CreateText(value, 11.8,
            modified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
        // Reserve the measured readout width, not an arbitrary 95-DIP lane.
        // At minimum window width titles cannot overwrite the live value.
        var labelWidth = Math.Max(1.0, card.Width - 36.0
            - readout.WidthIncludingTrailingWhitespace - 10.0);
        dc.DrawText(CreateText(label, 10.0, text, FontWeights.Bold, labelWidth),
            new Point(card.Left + 12.0, card.Top + 9.0));
        dc.DrawText(readout, new Point(
            card.Right - 12.0 - readout.WidthIncludingTrailingWhitespace,
            card.Top + 8.0));

        var track = new Rect(card.Left + 14.0, card.Top + 40.0,
            Math.Max(1.0, card.Width - 28.0), 12.0);
        var y = track.Top + track.Height / 2.0;
        var x = ValueToX(parameter.CurrentNumber, parameter.Minimum,
            parameter.Maximum, track, reverse: false);
        var referenceX = ValueToX(parameter.ReferenceNumber, parameter.Minimum,
            parameter.Maximum, track, reverse: false);

        dc.DrawLine(new Pen(border, 3.0),
            new Point(track.Left, y), new Point(track.Right, y));
        dc.DrawLine(new Pen(CloneWithOpacity(accent, 0.70), 3.0),
            new Point(track.Left, y), new Point(x, y));
        IndustrialRulerChrome.DrawActiveRailGlint(dc, track.Left, x, y,
            accent, parameter.IsControlEnabled);
        // Repair reputation has a meaningful separate 1x "no modifier"
        // reference; it is NOT the selected-difficulty Base marker.
        if (parameter.Id is "economy.repairFriend" or "economy.repairNeutral"
            or "economy.repairDisaffection" or "economy.repairEnemy")
        {
            var unmodifiedX = ValueToX(1.0, parameter.Minimum,
                parameter.Maximum, track, reverse: false);
            if (Math.Abs(unmodifiedX - referenceX) >= 2.0)
                dc.DrawLine(new Pen(CloneWithOpacity(muted, 0.55), 1.0)
                    { DashStyle = DashStyles.Dash },
                    new Point(unmodifiedX, y - 8.0), new Point(unmodifiedX, y + 8.0));
        }
        dc.DrawLine(new Pen(muted, 1.8),
            new Point(referenceX, y - 8.0), new Point(referenceX, y + 8.0));

        var hovered = ReferenceEquals(_hoverTarget?.Parameter, parameter);
        ControlHoverGlow.Draw(dc, new Point(x, y), accent, hovered);

        dc.DrawEllipse(panel, new Pen(accent,
            hovered || IsSelected(parameter) ? 2.5 : 1.5),
            new Point(x, y), 6.0, 6.0);
        dc.DrawEllipse(accent, null, new Point(x, y), 2.5, 2.5);

        AddHorizontalTarget(parameter,
            new Rect(track.Left - 6.0, track.Top - 6.0,
                track.Width + 12.0, track.Height + 12.0),
            track, parameter.Minimum, parameter.Maximum);

        DrawText(dc, CardEndpoint(parameter, parameter.Minimum),
            new Point(track.Left, card.Top + 60.0),
            9.0, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, CardEndpoint(parameter, parameter.Maximum),
            new Point(track.Right, card.Top + 60.0),
            9.0, muted, FontWeights.Normal);
    }

    // Four independent Item Weight cards share the native source scale:
    // ammunition, food and medicine, weapons, suits and helmets.
    private void DrawEquipmentWeightBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "ITEM WEIGHT",
            new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);

        var controls = new (string Id, string Label)[]
        {
            ("equipment.ammoWeight", "AMMO WEIGHT"),
            ("equipment.consumableWeight", "FOOD & MEDICINE"),
            ("equipment.weaponWeight", "WEAPON WEIGHT"),
            ("equipment.armorWeight", "ARMOR WEIGHT")
        };
        var columns = EconomyColumns(ActualWidth);
        var cardWidth = EconomyCardWidth(ActualWidth, columns);
        const double gap = 12.0;
        var bankWidth = columns * cardWidth + (columns - 1) * gap;
        var left = (ActualWidth - bankWidth) / 2.0;

        for (var i = 0; i < controls.Length; i++)
        {
            var rect = new Rect(left + (i % columns) * (cardWidth + gap),
                48.0 + (i / columns) * 94.0, cardWidth, 80.0);
            DrawEconomyCard(dc, P(controls[i].Id), controls[i].Label,
                rect, text, muted, border, accent, panel);
        }
    }

    // LAIR POPULATION: three frameless source-backed rotary controls.
    // Percentages scale lair capacities; the larger central respawn knob
    // shows the typical full-refill time instead of an abstract multiplier.
    private const double LairPreviewGap = 12.0;
    private const double LairPreviewHeight = 58.0;   // RESPAWN TIME preview has two lines

    private static double LairPopulationBoardHeight(double width)
        => ArtifactKnobTop + ArtifactKnobHeight + LairPreviewGap + LairPreviewHeight + 10.0;

    private void DrawLairPopulationBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "LAIR POPULATION",
            new Point(ActualWidth / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);

        // Keep the two capacities on the outside; RESPAWN TIME is the
        // prominent center control with the native combat hero sizing.
        var knobs = new (string Id, string Label, string Example, string Prototype, string Faction)[]
        {
            (LairPopulationPolicy.HumanId, "HUMAN CAMPS", "BANDIT CAMP", "Bandits", "Bandits"),
            (LairPopulationPolicy.RespawnTimeId, "RESPAWN TIME", "", "", ""),
            (LairPopulationPolicy.MutantId, "MUTANT NESTS", "TUSHKAN NEST", "Tushkan", "Tushkan")
        };
        var ranks = new[] { "Newbie", "Experienced", "Veteran", "Master" };
        var rankLabels = new[] { "N", "E", "V", "M" };
        var (left, _, cellWidth) = ArtifactKnobBank(ActualWidth);
        var previewTop = ArtifactKnobTop + ArtifactKnobHeight + LairPreviewGap;

        for (var i = 0; i < knobs.Length; i++)
        {
            var source = knobs[i];
            var parameter = P(source.Id);
            var area = new Rect(left + i * (cellWidth + ArtifactKnobGap),
                ArtifactKnobTop, cellWidth, ArtifactKnobHeight);
            var isRespawn = source.Id == LairPopulationPolicy.RespawnTimeId;

            // Same native control, 270-degree arc, source step and reset.
            // No outer knob card/rectangular border.
            DrawSourceKnob(dc, parameter, source.Label, area,
                text, muted, border, accent, panel,
                percentageReadout: !isRespawn,
                prominent: isRespawn,
                secondaryReadout: isRespawn ? "FULL AGAIN" : "LAIR CAPACITY",
                valueFormatter: isRespawn
                    ? value => LairTime(LairPopulationPolicy.ScaleTimer(
                        LairPopulationPolicy.TypicalTimers[1], value))
                    : null);

            if (parameter is null)
                continue;

            var previewWidth = Math.Max(1.0, area.Width - 8.0);
            string title;
            FormattedText detail;
            FormattedText? secondLine = null;
            if (isRespawn)
            {
                var half = LairPopulationPolicy.ScaleTimer(
                    LairPopulationPolicy.TypicalTimers[0], parameter.CurrentNumber);
                var wiped = LairPopulationPolicy.ScaleTimer(
                    LairPopulationPolicy.TypicalTimers[2], parameter.CurrentNumber);
                // Plain words: thinned out → half back; killed to the last → restart delay.
                title = "AFTER A FIGHT";
                var ink = !parameter.IsControlEnabled ? muted
                    : parameter.IsValueModifiedFromReference() ? ReadoutInk.Numbers(accent, text) : text;
                detail = CreateText($"HALF BACK IN {LairTime(half)}", 9.4, ink, FontWeights.SemiBold, previewWidth);
                secondLine = CreateText($"WIPED OUT: RESTARTS IN {LairTime(wiped)}", 9.4, ink,
                    FontWeights.SemiBold, previewWidth);
            }
            else
            {
                title = $"{source.Example} BY RANK";
                var examples = ranks.Select(rank => LairPopulationPolicy.Example(
                    source.Prototype, source.Faction, rank, parameter.CurrentNumber)).ToArray();
                var parts = examples.Select((count, index) =>
                    $"{rankLabels[index]} {count.Current}").ToArray();
                var summary = string.Join(" · ", parts);
                detail = CreateText(summary, 9.4,
                    parameter.IsControlEnabled ? text : muted,
                    FontWeights.SemiBold, previewWidth);
                // Only the rank counts that actually change after the
                // source's half-up rounding become gold.
                if (parameter.IsControlEnabled)
                {
                    var offset = 0;
                    for (var rank = 0; rank < examples.Length; rank++)
                    {
                        if (examples[rank].Current != examples[rank].Vanilla)
                            ReadoutInk.Mark(detail, accent,
                                offset + rankLabels[rank].Length + 1,
                                examples[rank].Current.ToString(CultureInfo.InvariantCulture).Length,
                                9.4);
                        offset += parts[rank].Length + (rank < parts.Length - 1 ? 3 : 0);
                    }
                }
            }

            var heading = CreateText(title, 8.5, muted,
                FontWeights.SemiBold, previewWidth);
            dc.DrawText(heading, new Point(
                area.Left + (area.Width - heading.WidthIncludingTrailingWhitespace) / 2.0,
                previewTop));
            dc.DrawText(detail, new Point(
                area.Left + (area.Width - detail.WidthIncludingTrailingWhitespace) / 2.0,
                previewTop + 16.0));
            if (secondLine is not null)
                dc.DrawText(secondLine, new Point(
                    area.Left + (area.Width - secondLine.WidthIncludingTrailingWhitespace) / 2.0,
                    previewTop + 31.0));
        }
    }

    // ZONE WEATHER: frameless STORMS | TIME TO FIND COVER | EMISSIONS;
    // the central warning dial is the enlarged combat-style hero.
    // Only short text is drawn inside their faces; the warning uses its
    // native SECONDS unit, never a second overlapping descriptor.
    // The event timeline uses actual emission stage duration (warning + 80 s),
    // NOT the larger 300-second weather-selection window.
    private const double ZoneTimelineHeight = 92.0;

    private static double ZoneWeatherHeight(double width)
        => ArtifactKnobTop + ArtifactKnobHeight + ArtifactKnobGap + ZoneTimelineHeight + 14.0;

    private void DrawZoneWeatherBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "ZONE WEATHER",
            new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        var knobs = new (string Id, string Label)[]
        {
            (ZoneTimersPolicy.StormFrequencyId, "STORMS"),
            (ZoneTimersPolicy.EmissionWarningId, "TIME TO FIND COVER"),
            (ZoneTimersPolicy.EmissionFrequencyId, "EMISSIONS")
        };
        var (left, bankWidth, cellWidth) = ArtifactKnobBank(ActualWidth);
        for (var i = 0; i < knobs.Length; i++)
        {
            var parameter = P(knobs[i].Id);
            var knobCard = new Rect(left + i * (cellWidth + ArtifactKnobGap),
                ArtifactKnobTop, cellWidth, ArtifactKnobHeight);
            // No inner rectangular cards around weather knobs: native dial
            // arcs, ticks and hover glow provide the only control chrome.
            var isWarning = knobs[i].Id == ZoneTimersPolicy.EmissionWarningId;
            DrawSourceKnob(dc, parameter, knobs[i].Label, knobCard,
                text, muted, border, accent, panel,
                percentageReadout: !isWarning,
                rawReadout: isWarning, positivePrefix: false,
                prominent: isWarning,
                nativeUnit: isWarning ? "SECONDS" : null,
                secondaryReadout: isWarning ? null : "FREQUENCY");
        }

        // One complete Default emission from warning to the end of its
        // AfterTheStorm stage, using source timing. The 300 s weather window
        // continues past those stages and is not a phase of the emission.
        var warningParameter = P(ZoneTimersPolicy.EmissionWarningId);
        var warning = Math.Round(warningParameter?.CurrentNumber ?? ZoneTimersPolicy.VanillaWarningSeconds);
        var changed = warningParameter?.IsValueModifiedFromReference() == true;
        var card = new Rect(left, ArtifactKnobTop + ArtifactKnobHeight + ArtifactKnobGap,
            bankWidth, ZoneTimelineHeight);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9), card, 4.0, 4.0);
        DrawText(dc, "ONE EMISSION", new Point(card.Left + 12.0, card.Top + 8.0),
            10.0, text, FontWeights.Bold);
        DrawRightAlignedText(dc, "FIND COVER · EMISSION · AFTERMATH",
            new Point(card.Right - 12.0, card.Top + 9.0), 9.0, muted, FontWeights.Normal);

        var bar = new Rect(card.Left + 12.0, card.Top + 32.0,
            Math.Max(1.0, card.Width - 24.0), 12.0);
        var end = ZoneTimersPolicy.EmissionEnd(warning);
        var activeEnd = warning + ZoneTimersPolicy.Stages[3].Duration;
        double TimeX(double seconds) => bar.Left + bar.Width
            * Math.Clamp(seconds / Math.Max(1.0, end), 0.0, 1.0);
        // Three actual stages fill the ENTIRE rail: waiting for the wave,
        // surviving the active emission and its 20-second aftermath.
        dc.DrawRectangle(CloneWithOpacity(accent, .32), null,
            new Rect(bar.Left, bar.Top, TimeX(warning) - bar.Left, bar.Height));
        dc.DrawRectangle(accent, null,
            new Rect(TimeX(warning), bar.Top, TimeX(activeEnd) - TimeX(warning), bar.Height));
        dc.DrawRectangle(CloneWithOpacity(muted, .65), null,
            new Rect(TimeX(activeEnd), bar.Top, TimeX(end) - TimeX(activeEnd), bar.Height));
        dc.DrawRectangle(null, new Pen(CloneWithOpacity(border, .9), 0.8), bar);
        // AIEvent EmissionEnd falls inside AfterTheStorm; it is not the
        // moment when the full emission stage sequence finishes.
        var cover = ZoneTimersPolicy.VanillaAiEndSeconds + ZoneTimersPolicy.Shift(warning);
        dc.DrawLine(new Pen(text, 1.6), new Point(TimeX(cover), bar.Top - 4.0),
            new Point(TimeX(cover), bar.Bottom + 4.0));

        var ink = changed ? ReadoutInk.Numbers(accent, muted) : muted;
        var line1 = $"{warning:0} s to hide · Emission {warning:0}–{activeEnd:0} s · All clear at {end:0} s.";
        var line2 = $"NPCs leave shelter at {cover:0} s (white marker).";
        dc.DrawText(CreateText(line1, 9.6, ink, FontWeights.SemiBold, Math.Max(1.0, card.Width - 24.0)),
            new Point(card.Left + 12.0, bar.Bottom + 10.0));
        dc.DrawText(CreateText(line2, 9.6, ink, FontWeights.SemiBold, Math.Max(1.0, card.Width - 24.0)),
            new Point(card.Left + 12.0, bar.Bottom + 26.0));
    }

    // TRADER RESTOCK: two stacked cards in the ECONOMY card geometry.
    // NAMED TRADERS = TradeRegenHoursPassed8 (hours), STALKERS =
    // TradeRegenDaysPassed7 (days). Independent since 2026-12-22.
    private const double RestockCardHeight = 80.0;
    private const double RestockCardGap = 14.0;

    private void DrawTraderRestockBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "TRADER RESTOCK",
            new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        var cardWidth = EconomyCardWidth(ActualWidth, 1);
        var left = (ActualWidth - cardWidth) / 2.0;
        DrawEconomyCard(dc, P(ZoneTimersPolicy.TraderRestockId), "NAMED TRADERS",
            new Rect(left, 48.0, cardWidth, RestockCardHeight), text, muted, border, accent, panel);
        DrawEconomyCard(dc, P(ZoneTimersPolicy.StalkerRestockId), "STALKERS",
            new Rect(left, 48.0 + RestockCardHeight + RestockCardGap, cardWidth, RestockCardHeight),
            text, muted, border, accent, panel);
    }

    // FALL DAMAGE: one frameless source knob, the share of fall damage you
    // take (Player.Protection.Fall = 100 − value), in the ZONE WEATHER /
    // LAIR POPULATION knob geometry. Hero sizing, percent readout.
    private const string FallDamageId = "health.fallDamage";

    private void DrawFallDamageBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "FALL DAMAGE",
            new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        var (_, _, cellWidth) = ArtifactKnobBank(ActualWidth);
        var area = new Rect((ActualWidth - cellWidth) / 2.0, ArtifactKnobTop, cellWidth, ArtifactKnobHeight);
        DrawSourceKnob(dc, P(FallDamageId), "DAMAGE TAKEN", area,
            text, muted, border, accent, panel,
            percentageReadout: true, prominent: true,
            secondaryReadout: "FROM FALLS");
    }

    private static string LairTime(double seconds)
        => seconds >= 60.0
            ? (seconds / 60.0).ToString("0.#", CultureInfo.InvariantCulture) + " min"
            : seconds.ToString("0", CultureInfo.InvariantCulture) + " s";

    // ARTIFACT HUNTING: three source-backed frameless spawner knobs. Display
    // derived base spawn odds and the Rare+ share among Master-zone finds,
    // without mislabeling source multipliers as absolute probabilities.
    // The read-only per-zone rarity strip uses the same source math as the writer.
    private const double ArtifactRarityRowPitch = 22.0;
    private const double ArtifactKnobTop = 48.0;
    private const double ArtifactKnobHeight = 181.0;
    private const double ArtifactKnobGap = 12.0;

    private static (double Left, double BankWidth, double CellWidth) ArtifactKnobBank(double width)
    {
        var bankWidth = Math.Max(1.0, Math.Min(620.0, width - 36.0));
        var cellWidth = (bankWidth - 2.0 * ArtifactKnobGap) / 3.0;
        return ((width - bankWidth) / 2.0, bankWidth, cellWidth);
    }

    private static double ArtifactHuntingHeight(double width)
        => ArtifactKnobTop + ArtifactKnobHeight + ArtifactKnobGap
            + 30.0 + 4 * ArtifactRarityRowPitch + 14.0;

    private void DrawArtifactHunting(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "ARTIFACT HUNTING",
            new Point(ActualWidth / 2.0, 21.0), VisualControlTypography.BoardTitle, accent, FontWeights.Bold);

        // Three frameless source knobs (YOUR WEAPONS geometry). PER SPAWN
        // is the enlarged central hero, while the outer two show real odds.
        var controls = new (string Id, string Label)[]
        {
            (ArtifactSpawnPolicy.SpawnChanceId, "SPAWN CHANCE"),
            (ArtifactSpawnPolicy.CountId, "PER SPAWN"),
            (ArtifactSpawnPolicy.RareLuckId, "RARE+ ARTIFACT CHANCE")
        };
        var (left, bankWidth, cellWidth) = ArtifactKnobBank(ActualWidth);
        for (var i = 0; i < controls.Length; i++)
        {
            var parameter = P(controls[i].Id);
            var knobCard = new Rect(left + i * (cellWidth + ArtifactKnobGap),
                ArtifactKnobTop, cellWidth, ArtifactKnobHeight);
            // The source arc, ticks and hover glow are the only dial chrome.
            // Do not add an inner rectangular card around these knobs.
            var isCount = controls[i].Id == ArtifactSpawnPolicy.CountId;
            var isSpawn = controls[i].Id == ArtifactSpawnPolicy.SpawnChanceId;
            DrawSourceKnob(dc, parameter, controls[i].Label, knobCard,
                text, muted, border, accent, panel,
                rawReadout: isCount, positivePrefix: false,
                prominent: isCount,
                nativeUnit: isCount
                    ? (parameter?.CurrentNumber ?? 1.0) >= 1.5 ? "ARTIFACTS" : "ARTIFACT"
                    : null,
                secondaryReadout: isCount ? null
                    : isSpawn ? "BASE ODDS" : "MASTER ZONES",
                valueFormatter: isCount ? null
                    : value => ArtifactSpawnPolicy.KnobPercentage(controls[i].Id, value));
        }

        // Rarity split per zone rank (Common / Uncommon / Rare / Epic).
        var luck = P(ArtifactSpawnPolicy.RareLuckId)?.CurrentNumber ?? 1.0;
        var card = new Rect(left, ArtifactKnobTop + ArtifactKnobHeight + ArtifactKnobGap,
            bankWidth, 30.0 + 4 * ArtifactRarityRowPitch);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9), card, 4.0, 4.0);
        DrawText(dc, "RARITY BY ZONE", new Point(card.Left + 12.0, card.Top + 8.0),
            10.0, text, FontWeights.Bold);
        DrawRightAlignedText(dc, "COMMON · UNCOMMON · RARE · EPIC",
            new Point(card.Right - 12.0, card.Top + 9.0), 9.0, muted, FontWeights.Normal);

        var tones = new[]
        {
            CloneWithOpacity(muted, .35), CloneWithOpacity(muted, .75),
            CloneWithOpacity(accent, .6), accent
        };
        const double labelWidth = 92.0;
        const double readoutWidth = 74.0;
        var changed = Math.Abs(luck - 1.0) > 0.0000001;
        for (var rank = 0; rank < ArtifactSpawnPolicy.Ranks.Count; rank++)
        {
            var y = card.Top + 30.0 + rank * ArtifactRarityRowPitch;
            DrawText(dc, ArtifactSpawnPolicy.Ranks[rank].ToUpperInvariant(),
                new Point(card.Left + 12.0, y), 9.4, muted, FontWeights.Bold);
            var bar = new Rect(card.Left + 12.0 + labelWidth, y + 3.0,
                Math.Max(1.0, card.Width - 24.0 - labelWidth - readoutWidth), 9.0);
            var shares = ArtifactSpawnPolicy.Rarity(rank, luck);
            var x = bar.Left;
            for (var r = 0; r < shares.Length; r++)
            {
                var w = bar.Width * shares[r] / 100.0;
                if (w <= 0.0) continue;
                dc.DrawRectangle(tones[r], null, new Rect(x, bar.Top, w, bar.Height));
                x += w;
            }
            dc.DrawRectangle(null, new Pen(CloneWithOpacity(border, .9), 0.8), bar);
            var rare = shares[2] + shares[3];
            var rankChanged = changed && ArtifactSpawnPolicy.RarePlusShare(rank, 1.0) > 0.0;
            // Only the changed digits turn gold (Hunger rule).
            var readout = CreateText($"{rare:0.#}% RARE+", 9.4, text, FontWeights.Bold);
            if (rankChanged)
            {
                var digits = $"{rare:0.#}".Length;
                ReadoutInk.Mark(readout, accent, 0, digits, 9.4);
            }
            dc.DrawText(readout, new Point(
                card.Right - 12.0 - readout.WidthIncludingTrailingWhitespace, y));
        }
    }

    // This native-axis graph uses exactly the same triple-circle grammar as
    // Human Combat and Equipment Wear: X movement, Y turn, center both.
    // Source values are retained movement/turn speed (0–1), not negative CFG
    // deltas. The existing writer converts each to UI−1 for the two effects.
    private static double FlycatcherPlotSide(double width)
        => Math.Min(210.0, Math.Max(170.0, width * .31));

    private static double FlycatcherEffectsWidth(double width)
        => Math.Min(440.0, Math.Max(248.0, width * .46));

    private static double FlycatcherBoardHeight(double width)
        => Math.Max(348.0, 86.0 + FlycatcherPlotSide(width) + 54.0);

    private void DrawFlycatcherSlowdown(
        DrawingContext dc, Brush text, Brush muted, Brush border, Brush soft,
        Brush accent, Brush panel)
    {
        DrawCenteredText(dc, "FLYCATCHER SLOWDOWN",
            new Point((ActualWidth - FlycatcherEffectsWidth(ActualWidth) - 24.0) / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);

        var movement = P("environment.flycatcherMovementSpeed");
        var turning = P("environment.flycatcherTurnSpeed");
        if (movement is null || turning is null)
        {
            DrawCenteredText(dc, "Flycatcher settings unavailable.",
                new Point(ActualWidth / 2.0, 160.0), 10.0, muted,
                FontWeights.SemiBold);
            return;
        }

        var side = FlycatcherPlotSide(ActualWidth);
        var effectsWidth = FlycatcherEffectsWidth(ActualWidth);
        var leftAreaWidth = ActualWidth - effectsWidth - 24.0;
        var plot = new Rect((leftAreaWidth - side) / 2.0 + 15.0, 86.0, side, side);
        const double axisGap = 9.0;

        // Axis-aligned label/live-value pair, matching Combat. Only modified
        // numbers and their percentage units turn gold.
        var xCaption = CreateText("MOVEMENT SPEED", 10.5, text, FontWeights.Bold);
        var xChanged = movement.IsValueModifiedFromReference();
        var xValue = CreateText($"{movement.CurrentNumber * 100.0:0.#}%",
            13.0, xChanged ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
        var xStart = plot.Left + plot.Width / 2.0 -
            (xCaption.WidthIncludingTrailingWhitespace + axisGap +
             xValue.WidthIncludingTrailingWhitespace) / 2.0;
        dc.DrawText(xCaption, new Point(xStart, plot.Top - 32.0));
        dc.DrawText(xValue, new Point(
            xStart + xCaption.WidthIncludingTrailingWhitespace + axisGap,
            plot.Top - 34.0));

        var yCenter = plot.Top + plot.Height / 2.0;
        var yCaption = CreateText("TURN SPEED", 10.5, text, FontWeights.Bold);
        var yChanged = turning.IsValueModifiedFromReference();
        var yValue = CreateText($"{turning.CurrentNumber * 100.0:0.#}%",
            13.0, yChanged ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
        var yAnchor = plot.Left - 46.0;
        var yStart = yAnchor -
            (yCaption.WidthIncludingTrailingWhitespace + axisGap +
             yValue.WidthIncludingTrailingWhitespace) / 2.0;
        dc.PushTransform(new RotateTransform(-90.0, yAnchor, yCenter));
        dc.DrawText(yCaption, new Point(yStart, yCenter - 7.0));
        dc.DrawText(yValue, new Point(
            yStart + yCaption.WidthIncludingTrailingWhitespace + axisGap,
            yCenter - 9.0));
        dc.Pop();

        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), plot, 4.0, 4.0);
        for (var i = 0; i <= 4; i++)
        {
            var xTick = movement.Minimum + (movement.Maximum - movement.Minimum) * i / 4.0;
            var yTick = turning.Minimum + (turning.Maximum - turning.Minimum) * i / 4.0;
            var gridX = ValueToX(xTick, movement.Minimum, movement.Maximum, plot, false);
            var gridY = ValueToY(yTick, turning.Minimum, turning.Maximum, plot);
            var line = new Pen(CloneWithOpacity(soft, 0.5), 1.0)
                { DashStyle = DashStyles.Dot };
            dc.DrawLine(line, new Point(gridX, plot.Top), new Point(gridX, plot.Bottom));
            dc.DrawLine(line, new Point(plot.Left, gridY), new Point(plot.Right, gridY));
            if (i is 0 or 2 or 4)
            {
                DrawCenteredText(dc, $"{xTick * 100.0:0.#}%",
                    new Point(gridX, plot.Bottom + 32.0), 9.3, text,
                    FontWeights.Normal);
                DrawRightAlignedText(dc, $"{yTick * 100.0:0.#}%",
                    new Point(plot.Left - 12.0, gridY - 7.0), 9.3, text,
                    FontWeights.Normal);
            }
        }

        var baseX = ValueToX(movement.ReferenceNumber,
            movement.Minimum, movement.Maximum, plot, false);
        var baseY = ValueToY(turning.ReferenceNumber,
            turning.Minimum, turning.Maximum, plot);
        var currentX = ValueToX(movement.CurrentNumber,
            movement.Minimum, movement.Maximum, plot, false);
        var currentY = ValueToY(turning.CurrentNumber,
            turning.Minimum, turning.Maximum, plot);

        var basePen = new Pen(CloneWithOpacity(muted, 0.65), 1.2)
            { DashStyle = DashStyles.Dash };
        dc.DrawLine(basePen, new Point(baseX, plot.Top), new Point(baseX, plot.Bottom));
        dc.DrawLine(basePen, new Point(plot.Left, baseY), new Point(plot.Right, baseY));
        dc.DrawEllipse(panel, new Pen(muted, 1.7),
            new Point(baseX, baseY), 6.0, 6.0);

        var currentPen = new Pen(CloneWithOpacity(accent, 0.65), 1.2)
            { DashStyle = DashStyles.Dot };
        dc.DrawLine(currentPen, new Point(currentX, plot.Top),
            new Point(currentX, plot.Bottom));
        dc.DrawLine(currentPen, new Point(plot.Left, currentY),
            new Point(plot.Right, currentY));

        DrawHumanAxisHandle(dc, new Point(currentX, currentY), accent, panel,
            _hoverTarget?.Kind == HitKind.HumanJoint,
            _selectedHitKind == HitKind.HumanJoint);

        var xHandle = new Point(currentX, plot.Bottom + 10.0);
        DrawHumanAxisHandle(dc, xHandle, accent, panel,
            _hoverTarget?.Kind == HitKind.Horizontal &&
                ReferenceEquals(_hoverTarget.Parameter, movement),
            IsSelected(movement) && _selectedHitKind == HitKind.Horizontal);
        AddHorizontalTarget(movement,
            new Rect(currentX - 17.0, plot.Bottom + 1.0, 34.0, 22.0),
            plot, movement.Minimum, movement.Maximum);

        var yHandle = new Point(plot.Left - 11.0, currentY);
        DrawHumanAxisHandle(dc, yHandle, accent, panel,
            _hoverTarget?.Kind == HitKind.Vertical &&
                ReferenceEquals(_hoverTarget.Parameter, turning),
            IsSelected(turning) && _selectedHitKind == HitKind.Vertical);
        AddVerticalTarget(turning,
            new Rect(plot.Left - 28.0, currentY - 14.0, 27.0, 28.0),
            plot, turning.Minimum, turning.Maximum);

        if (movement.IsControlEnabled && turning.IsControlEnabled)
            _hitTargets.Add(new HitTarget(movement,
                new Rect(currentX - 18.0, currentY - 18.0, 36.0, 36.0),
                plot, HitKind.HumanJoint, movement.Minimum, movement.Maximum, false));

        // One unified native-source panel: grouped special effects to the right.
        DrawFlycatcherEffects(dc, text, muted, border, accent, panel,
            new Rect(ActualWidth - effectsWidth - 12.0, 42.0, effectsWidth, 277.0));
    }

    // Two independent source-native knobs share the Flycatcher board;
    // these do not alter the Flycatcher X/Y axes, difficulty, or damage math.
    private void DrawFlycatcherEffects(DrawingContext dc, Brush text, Brush muted,
        Brush border, Brush accent, Brush panel, Rect area)
    {
        DrawCenteredText(dc, "SPECIAL ANOMALY EFFECTS",
            new Point(area.Left + area.Width / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);

        // Match the standard 181-DIP mechanical source knob grammar exactly.
        // Keep both editors side by side, even in the 248-DIP narrow panel.
        const double gap = 10.0;
        var knobWidth = Math.Min(194.0, (area.Width - gap) / 2.0);
        var rowWidth = knobWidth * 2.0 + gap;
        var left = area.Left + (area.Width - rowWidth) / 2.0;
        var top = area.Top + 34.0;

        DrawCenteredText(dc, "BLEEDING",
            new Point(left + knobWidth / 2.0, area.Top + 9.0),
            10.0, muted, FontWeights.Bold);
        DrawCenteredText(dc, "PSY DRAIN",
            new Point(left + knobWidth + gap + knobWidth / 2.0, area.Top + 9.0),
            10.0, muted, FontWeights.Bold);

        DrawSourceKnob(dc, P("environment.razorBleeding"), "GLASS SHARDS",
            new Rect(left, top, knobWidth, 181.0),
            text, muted, border, accent, panel);
        DrawSourceKnob(dc, P("environment.psyAnomalyIntensity"), "STRENGTH",
            new Rect(left + knobWidth + gap, top, knobWidth, 181.0),
            text, muted, border, accent, panel);
    }

    // Kept for existing family/preset compatibility. Use the SAME two-knob
    // implementation if this retired independent visual host is ever shown.
    private void DrawAnomalySpecialEffects(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        var width = Math.Min(440.0, Math.Max(248.0, ActualWidth - 30.0));
        DrawFlycatcherEffects(dc, text, muted, border, accent, panel,
            new Rect((ActualWidth - width) / 2.0, 42.0, width, 277.0));
    }

    // Contextual readout: only dynamic numeric tokens use the gold accent.
    private FormattedText CreateDerivedText(string label, double size,
        Brush neutral, Brush accent, FontWeight weight, double width)
    {
        var result = CreateText(label, size, neutral, weight, width);
        foreach (System.Text.RegularExpressions.Match number in
            System.Text.RegularExpressions.Regex.Matches(label, @"[+\-−]?\d+(?:\.\d+)?"))
            ReadoutInk.Mark(result, accent, number.Index, number.Length, size);
        return result;
    }

    private void DrawDerivedCentered(DrawingContext dc, string value, Point top,
        double width, double size, Brush neutral, Brush accent, FontWeight weight)
    {
        var ft = CreateDerivedText(value, size, neutral, accent, weight, width);
        dc.DrawText(ft, new Point(top.X - ft.WidthIncludingTrailingWhitespace / 2.0, top.Y));
    }

    // Second in-dial readouts are derived from source values. Keep the
    // entire line muted; gold applies only to numbers when the derived result
    // differs from the selected difficulty reference. Signs and units stay grey.
    private void DrawKnobSecondaryReadout(
        DrawingContext dc, string label, Point centerTop, double maxWidth,
        Brush muted, Brush accent, bool modified)
    {
        var formatted = CreateText(label, 11.0, muted, FontWeights.Bold, maxWidth);
        if (modified)
        {
            foreach (System.Text.RegularExpressions.Match number in
                System.Text.RegularExpressions.Regex.Matches(label, @"\d+(?:\.\d+)?"))
                ReadoutInk.Mark(formatted, accent, number.Index, number.Length, 11.0);
        }

        dc.DrawText(formatted, new Point(
            centerTop.X - formatted.WidthIncludingTrailingWhitespace / 2.0,
            centerTop.Y));
    }

    private void DrawDerivedRight(DrawingContext dc, string value, Point rightTop,
        double size, Brush neutral, Brush accent, FontWeight weight)
    {
        var right = Math.Min(rightTop.X, ActualWidth - 12.0);
        var ft = CreateDerivedText(value, size, neutral, accent, weight,
            Math.Max(1.0, right - 12.0));
        dc.DrawText(ft, new Point(right - ft.WidthIncludingTrailingWhitespace, rightTop.Y));
    }

    private void DrawDerivedLeft(DrawingContext dc, string value, Point topLeft,
        double width, double size, Brush neutral, Brush accent, FontWeight weight)
        => dc.DrawText(CreateDerivedText(value, size, neutral, accent, weight, width), topLeft);

    private void DrawMixerCentered(
        DrawingContext dc,
        string label,
        Point centerTop,
        double maxWidth,
        double size,
        Brush color,
        FontWeight weight)
    {
        var formatted = CreateText(label, size, color, weight, maxWidth);
        dc.DrawText(formatted, new Point(
            centerTop.X - formatted.WidthIncludingTrailingWhitespace / 2.0,
            centerTop.Y));
    }

    // The smart-loot extra package is a categorical CFG list, not a multiplier.
    // Ammo/medical controls tune other independent generator surfaces. The actual
    // MIN/MAX weapon condition is an absolute range; its upper band is read-only.
    // One categorical corpse bonus, two native quantities, and one real
    // MIN/MAX condition range. The two vertically separated endpoint handles
    // are independently hit-testable even when both numbers coincide.

    // Sourced 24x24 icon geometry rather than improvised hand-drawn glyphs.
    // Tabler Icons (MIT): first-aid-kit, bottle, ban; Pictogrammers MDI
    // (Apache-2.0): ammunition. Attribution: docs/ICON-ASSET-CREDITS.md.
    // Cached vector geometry renders natively on WPF/Wine without icon fonts.
    private static readonly Geometry[] NpcMedkitIcon =
    [
        Geometry.Parse("M8 8v-2a2 2 0 0 1 2 -2h4a2 2 0 0 1 2 2v2"),
        Geometry.Parse("M4 10a2 2 0 0 1 2 -2h12a2 2 0 0 1 2 2v8a2 2 0 0 1 -2 2h-12a2 2 0 0 1 -2 -2l0 -8"),
        Geometry.Parse("M10 14h4"),
        Geometry.Parse("M12 12v4")
    ];

    private static readonly Geometry[] NpcWaterBottleIcon =
    [
        Geometry.Parse("M10 5h4v-2a1 1 0 0 0 -1 -1h-2a1 1 0 0 0 -1 1v2"),
        Geometry.Parse("M14 3.5c0 1.626 .507 3.212 1.45 4.537l.05 .07a8.093 8.093 0 0 1 1.5 4.694v6.199a2 2 0 0 1 -2 2h-6a2 2 0 0 1 -2 -2v-6.2c0 -1.682 .524 -3.322 1.5 -4.693l.05 -.07a7.823 7.823 0 0 0 1.45 -4.537"),
        Geometry.Parse("M7 14.803a2.4 2.4 0 0 0 1 -.803a2.4 2.4 0 0 1 2 -1a2.4 2.4 0 0 1 2 1a2.4 2.4 0 0 0 2 1a2.4 2.4 0 0 0 2 -1a2.4 2.4 0 0 1 1 -.805")
    ];

    // MDI "ammunition" SVG path, native fill (not a stroked approximation).
    private static readonly Geometry NpcAmmunitionIcon = Geometry.Parse(
        "M14,22H10V21H14V22M13,10V7H11V10L10,11.5V20H14V11.5L13,10M12,2C12,2 11,3 11,5V6H13V5C13,5 13,3 12,2" +
        "M8,22H4V21H8V22M7,10V7H5V10L4,11.5V20H8V11.5L7,10M6,2C6,2 5,3 5,5V6H7V5C7,5 7,3 6,2" +
        "M20,22H16V21H20V22M19,10V7H17V10L16,11.5V20H20V11.5L19,10M18,2C18,2 17,3 17,5V6H19V5C19,5 19,3 18,2Z");

    private static void DrawNpcOutlineIcon(
        DrawingContext dc, Geometry[] paths, Point center, double size, Brush ink)
    {
        var scale = size / 24.0;
        dc.PushTransform(new MatrixTransform(scale, 0.0, 0.0, scale,
            center.X - 12.0 * scale, center.Y - 12.0 * scale));
        var pen = new Pen(ink, 2.0)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
        foreach (var geometry in paths)
            dc.DrawGeometry(null, pen, geometry);
        dc.Pop();
    }

    private static void DrawNpcFilledIcon(
        DrawingContext dc, Geometry geometry, Point center, double size, Brush ink)
    {
        var scale = size / 24.0;
        dc.PushTransform(new MatrixTransform(scale, 0.0, 0.0, scale,
            center.X - 12.0 * scale, center.Y - 12.0 * scale));
        dc.DrawGeometry(ink, null, geometry);
        dc.Pop();
    }

    private static void DrawNpcCorpsePackageIcon(
        DrawingContext dc, string optionValue, Point center, Brush ink)
    {
        // One licensed pictogram per independent package chip.
        if (optionValue.Contains("NPC_Ammo_Smart", StringComparison.Ordinal))
            DrawNpcFilledIcon(dc, NpcAmmunitionIcon, center, 22.0, ink);
        else if (optionValue.Contains("NPC_Water_Smart", StringComparison.Ordinal))
            DrawNpcOutlineIcon(dc, NpcWaterBottleIcon, center, 25.0, ink);
        else
            DrawNpcOutlineIcon(dc, NpcMedkitIcon, center, 22.0, ink);
    }

    // Bonus ammo requires the optional NPC_Ammo_Smart corpse package.
    // Standard human medical drops use separate ItemGenerator clones and remain
    // fully editable with Water/None (including the default Veteran preset).
    private bool NpcBonusPackageSelected()
    {
        var corpse = P("loot.npcCorpseBonus");
        return P("loot.npcSmartLootEnabled")?.CurrentBoolean != false
            && corpse is not null
            && NpcCorpsePackages.Contains(corpse.CurrentText, NpcCorpsePackages.Ammo);
    }

    private bool NpcSmartLootOn()
        => P("loot.npcSmartLootEnabled")?.CurrentBoolean != false;

    // Native SmartLoot settings remain saved while OFF. The preview guards
    // prevent editing a dimmed package/boost/ammo area without affecting normal
    // corpse supply knobs or the independent master checkbox in its header.
    private bool IsDisabledNpcSmartArea(Point point)
    {
        if (Family != "NpcLootLoadout" || NpcSmartLootOn())
            return false;
        var smart = CurrentNpcLootLayout(ActualWidth).Smart;
        return smart.Contains(point) && point.Y > smart.Top + 30.0;
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseLeftButtonDown(e);
        if (IsDisabledNpcSmartArea(e.GetPosition(this))) e.Handled = true;
    }

    protected override void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseRightButtonDown(e);
        if (IsDisabledNpcSmartArea(e.GetPosition(this))) e.Handled = true;
    }

    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
        base.OnPreviewMouseWheel(e);
        if (IsDisabledNpcSmartArea(e.GetPosition(this))) e.Handled = true;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (Family == "NpcLootLoadout" && !NpcSmartLootOn()
            && (_selectedParameter?.Id is "loot.npcCorpseBonus" or "loot.npcWeaponAmmoSupply")
            && (e.Key is Key.Up or Key.Down or Key.Left or Key.Right or Key.Space))
            e.Handled = true;
    }

    private bool IsNpcBonusSliderLocked(ParameterViewModel? parameter)
        => Family == "NpcLootLoadout"
            && parameter is not null
            && parameter.Id == "loot.npcWeaponAmmoSupply"
            && !NpcBonusPackageSelected();

    // The native mod sidecar is not a ParameterViewModel: the checkbox and
    // percentage stay separate optional preset fields with no fake CFG source.
    // Its dial shares the exact compact 270-degree chrome of the two native
    // NPC scalar knobs, including disabled and hover treatments.
    private void DrawNpcModItemsCard(
        DrawingContext dc, Rect card, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        var enabled = ModItemsEnabled && ModItemsEditorAvailable && IsEnabled;
        var amount = Math.Clamp(ModItemsRemoval, 0.0, 1.0);
        DrawNpcCompactDial(dc, card, "MOD LOOT SCARCITY", $"{amount * 100.0:0}%",
            "0%", "100%", 0.0, 1.0, amount, 0.0, 0.01,
            enabled, enabled && amount > Epsilon,
            enabled && _npcModHoverKnob,
            text, muted, border, accent, panel,
            captionInset: 29.0);
        _npcModCheckbox = new Rect(card.Left + 9.0, card.Top + 10.0, 16.0, 16.0);
        BooleanCheckboxChrome.Draw(dc, _npcModCheckbox, ModItemsEnabled,
            IsEnabled && ModItemsEditorAvailable, _npcModHoverCheckbox,
            panel, border, accent);
        _npcModKnobHit = NpcCompactDialHit(card);
    }

    private void UpdateNpcModItems(Point point)
    {
        if (Family != "NpcLootLoadout" || !ModItemsEnabled
            || !IsEnabled || !ModItemsEditorAvailable)
            return;
        // Match the native 270-degree knob mapping, including the lower
        // 90-degree gap. A center click selects without changing the value.
        var center = _npcModKnobHit.Location
            + new Vector(_npcModKnobHit.Width / 2.0,
                _npcModKnobHit.Height / 2.0);
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;
        if (dx * dx + dy * dy < 20.0 * 20.0)
            return;
        var angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
        var clockwise = (angle - WeaponKnobStartAngle + 360.0) % 360.0;
        var ratio = Math.Clamp(clockwise > WeaponKnobSweepAngle
            ? clockwise < 315.0 ? 1.0 : 0.0
            : clockwise / WeaponKnobSweepAngle, 0.0, 1.0);
        ModItemsRemoval = Math.Round(ratio, 2, MidpointRounding.AwayFromZero);
    }

    private void SelectNpcModItems()
    {
        _npcModFocused = true;
        if (P("loot.npcCorpseBonus") is { } anchor)
            RaiseParameterSelected(anchor);
    }

    // One explicitly scoped SMART LOOT card owns packs, need-driven boost
    // and optional ammo. Standard corpse supplies and equipment stay outside.
    // Identical geometry is used by OnRender and MeasureOverride.
    private readonly record struct NpcLootGeometry(
        Rect Smart, Rect Selector, Rect Boost, Rect Ammo,
        Rect Supply, Rect Medical, Rect Mod, Rect Condition,
        double ContentLeft, double ContentWidth,
        double ConsumablesTop, double Height);

    private const double NpcLootMaxContentWidth = 780.0;

    private static NpcLootGeometry LayoutNpcLoot(double hostWidth, bool showBonusAmmo)
    {
        const double margin = 17.0;
        const double gap = 10.0;
        const double scalarHeight = 88.0;
        const double middleHeight = 139.0;
        var available = Math.Max(1.0, hostWidth - margin * 2.0);
        var contentWidth = Math.Min(NpcLootMaxContentWidth, available);
        var left = margin + (available - contentWidth) / 2.0;
        const double smartTop = 54.0;

        Rect smart;
        Rect selector;
        Rect boost;
        Rect ammo;
        Rect supply;
        Rect medical;
        Rect mod;
        Rect condition;
        double top;

        if (contentWidth >= 600.0)
        {
            // Header + one smart row. The right-hand ammo track has enough
            // vertical room for its three compact ammo example rows.
            smart = new Rect(left, smartTop, contentWidth, 179.0);
            var innerLeft = left + 10.0;
            var innerWidth = contentWidth - 20.0;
            var unit = (innerWidth - 2.0 * gap) / 5.2;
            var contentTop = smart.Top + 30.0;
            selector = new Rect(innerLeft, contentTop, 1.55 * unit, scalarHeight);
            boost = new Rect(selector.Right + gap, contentTop, unit, scalarHeight);
            ammo = new Rect(boost.Right + gap, contentTop,
                smart.Right - 10.0 - (boost.Right + gap), middleHeight);

            // Ordinary corpse modifiers and the dropped-weapon range
            // occupy one equal-height row, aligned at both edges.
            top = smart.Bottom + gap;
            var half = (contentWidth - gap) / 2.0;
            var knobWidth = (half - 2.0 * gap) / 3.0;
            supply = new Rect(left, top, knobWidth, scalarHeight);
            medical = new Rect(supply.Right + gap, top, knobWidth, scalarHeight);
            mod = new Rect(medical.Right + gap, top, knobWidth, scalarHeight);
            condition = new Rect(left + half + gap, top, half, scalarHeight);
            top = condition.Bottom;
        }
        else
        {
            // Compact stacked fallback: grouped controls remain contiguous
            // and none of their source rails gets squeezed to zero width.
            var innerLeft = left + 10.0;
            var innerWidth = Math.Max(1.0, contentWidth - 20.0);
            var selectorWidth = Math.Max(1.0, (innerWidth - gap) * .6);
            var contentTop = smartTop + 30.0;
            selector = new Rect(innerLeft, contentTop, selectorWidth, scalarHeight);
            boost = new Rect(selector.Right + gap, contentTop,
                Math.Max(1.0, innerWidth - selectorWidth - gap), scalarHeight);
            ammo = new Rect(innerLeft, selector.Bottom + gap, innerWidth, middleHeight);
            smart = new Rect(left, smartTop, contentWidth, ammo.Bottom - smartTop + 10.0);
            top = smart.Bottom + gap;
            var knobWidth = Math.Max(1.0, (contentWidth - 2.0 * gap) / 3.0);
            supply = new Rect(left, top, knobWidth, scalarHeight);
            medical = new Rect(supply.Right + gap, top, knobWidth, scalarHeight);
            mod = new Rect(medical.Right + gap, top, knobWidth, scalarHeight);
            condition = new Rect(left, supply.Bottom + gap, contentWidth, scalarHeight);
            top = condition.Bottom;
        }

        // A disabled Ammo pack preserves its saved amount and its same slot.
        _ = showBonusAmmo;
        var itemsTop = top + 12.0;
        return new NpcLootGeometry(smart, selector, boost, ammo,
            supply, medical, mod, condition, left, contentWidth,
            itemsTop, itemsTop + 167.0);
    }

    private NpcLootGeometry CurrentNpcLootLayout(double width)
        => LayoutNpcLoot(width, NpcBonusPackageSelected());

    private double NpcLootConsumablesTop(double width)
        => CurrentNpcLootLayout(width).ConsumablesTop;

    private double NpcLootBoardHeight(double width)
        => CurrentNpcLootLayout(width).Height;

    private const double NpcCompactDialRadius = 25.0;

    private static Rect NpcCompactDialHit(Rect card)
    {
        var centerX = card.Left + card.Width / 2.0;
        var centerY = card.Top + 54.0;
        return new Rect(centerX - NpcCompactDialRadius - 7.0,
            centerY - NpcCompactDialRadius - 7.0,
            2.0 * (NpcCompactDialRadius + 7.0),
            2.0 * (NpcCompactDialRadius + 7.0));
    }

    // One shared compact dial: both source-backed scalar parameters and
    // the optional mod percentage use the same paint grammar and geometry.
    // Min/max and label are muted, only truly changed digits are yellow.
    private void DrawNpcCompactDial(
        DrawingContext dc, Rect card, string caption, string value,
        string minimumLabel, string maximumLabel,
        double minimum, double maximum, double current, double baseline,
        double nativeStep, bool enabled, bool modified, bool hovered,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        double captionInset = 0.0)
    {
        IndustrialChrome.DrawRecessedCard(dc, card, panel,
            enabled ? border : CloneWithOpacity(border, 0.55));
        if (captionInset <= 0.0)
            DrawCenteredText(dc, caption,
                new Point(card.Left + card.Width / 2.0, card.Top + 8.0),
                9.4, enabled ? text : muted, FontWeights.Bold);
        else
        {
            // A checkbox owns the left of the caption row: center the caption
            // in the remaining space and step the size down until it fits.
            var region = new Rect(card.Left + captionInset, card.Top,
                Math.Max(1.0, card.Width - captionInset - 6.0), 1.0);
            var captionSize = 9.4;
            var captionText = CreateText(caption, captionSize, enabled ? text : muted, FontWeights.Bold);
            while (captionText.WidthIncludingTrailingWhitespace > region.Width && captionSize > 7.4)
            {
                captionSize -= 0.2;
                captionText = CreateText(caption, captionSize, enabled ? text : muted, FontWeights.Bold);
            }
            dc.DrawText(captionText, new Point(
                region.Left + (region.Width - captionText.WidthIncludingTrailingWhitespace) / 2.0,
                card.Top + 8.0 + (9.4 - captionSize) / 2.0));
        }

        var center = new Point(card.Left + card.Width / 2.0, card.Top + 54.0);
        const double radius = NpcCompactDialRadius;
        var span = Math.Max(Epsilon, maximum - minimum);
        var amount = Math.Clamp((current - minimum) / span, 0.0, 1.0);
        var reference = Math.Clamp((baseline - minimum) / span, 0.0, 1.0);
        var dialInk = enabled ? accent : muted;
        dc.DrawEllipse(CloneWithOpacity(panel, 0.96), null,
            center, radius - 6.0, radius - 6.0);
        DrawKnobArc(dc, center, radius, WeaponKnobStartAngle,
            WeaponKnobSweepAngle,
            new Pen(CloneWithOpacity(border, enabled ? .9 : .5), 4.0));

        var step = Math.Max(Epsilon, nativeStep);
        var stepCount = (int)Math.Floor(span / step + .000001);
        var pxPerStep = radius * WeaponKnobSweepAngle * Math.PI / 180.0
            / Math.Max(1.0, span / step);
        var stride = KnobVisibleStepStride(pxPerStep);
        for (var tick = 0; tick <= stepCount; tick += stride)
        {
            var angle = WeaponKnobStartAngle
                + (tick * step / span) * WeaponKnobSweepAngle;
            dc.DrawLine(new Pen(CloneWithOpacity(muted, .56), 1.0),
                KnobPoint(center, radius + 2.0, angle),
                KnobPoint(center, radius + 6.0, angle));
        }

        if (amount > Epsilon)
            DrawKnobArc(dc, center, radius, WeaponKnobStartAngle,
                amount * WeaponKnobSweepAngle,
                new Pen(CloneWithOpacity(dialInk, enabled ? .92 : .35), 4.2));
        var referenceAngle = WeaponKnobStartAngle
            + reference * WeaponKnobSweepAngle;
        dc.DrawLine(new Pen(muted, 1.8),
            KnobPoint(center, radius - 4.0, referenceAngle),
            KnobPoint(center, radius + 5.0, referenceAngle));
        var pointerAngle = WeaponKnobStartAngle
            + amount * WeaponKnobSweepAngle;
        if (hovered)
            dc.DrawEllipse(CloneWithOpacity(accent, .13), null,
                center, radius - 5.0, radius - 5.0);
        dc.DrawLine(new Pen(hovered ? Brushes.White : dialInk,
                hovered ? 2.7 : 1.9),
            KnobPoint(center, radius - 5.0, pointerAngle),
            KnobPoint(center, radius + 3.0, pointerAngle));

        var formatted = CreateText(value, 11.2, enabled ? text : muted,
            FontWeights.Bold, Math.Max(1.0, card.Width - 18.0));
        if (enabled && modified)
            foreach (System.Text.RegularExpressions.Match number in
                System.Text.RegularExpressions.Regex.Matches(
                    value, @"\d+(?:\.\d+)?"))
                ReadoutInk.Mark(formatted, accent, number.Index, number.Length, 11.2);
        dc.DrawText(formatted, new Point(
            center.X - formatted.WidthIncludingTrailingWhitespace / 2.0,
            center.Y - 7.0));
        DrawText(dc, minimumLabel,
            new Point(card.Left + 9.0, card.Top + 54.0),
            8.6, muted, FontWeights.SemiBold);
        DrawRightAlignedText(dc, maximumLabel,
            new Point(card.Right - 9.0, card.Top + 54.0),
            8.6, muted, FontWeights.SemiBold);
    }

    private void DrawNpcCompactMultiplierKnob(
        DrawingContext dc, ParameterViewModel parameter, string label, Rect card,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        bool percentage = false)
    {
        var enabled = parameter.IsControlEnabled && !IsNpcBonusSliderLocked(parameter);
        var hovered = enabled && _hoverTarget?.Kind == HitKind.Knob
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        var value = percentage
            ? $"{parameter.CurrentNumber * 100.0:0}%"
            : ComparablePairedValue(parameter, parameter.CurrentNumber);
        var low = percentage ? $"{parameter.Minimum * 100.0:0}%"
            : $"{parameter.Minimum:0.##}×";
        var high = percentage ? $"{parameter.Maximum * 100.0:0}%"
            : $"{parameter.Maximum:0.##}×";
        DrawNpcCompactDial(dc, card, label, value, low, high,
            parameter.Minimum, parameter.Maximum, parameter.CurrentNumber,
            parameter.ReferenceNumber, parameter.TickFrequency,
            enabled, parameter.IsValueModifiedFromReference(), hovered,
            text, muted, border, accent, panel);
        if (!enabled) return;
        var hit = NpcCompactDialHit(card);
        _hitTargets.Add(new HitTarget(parameter, hit, hit, HitKind.Knob,
            parameter.Minimum, parameter.Maximum, false));
    }

    private void DrawNpcLootLoadout(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        var corpse = P("loot.npcCorpseBonus");
        var smartEnabled = P("loot.npcSmartLootEnabled");
        var medical = P("loot.npcMedicalChance");
        var scarcity = P("loot.genericCorpseReduction");
        var ammo = P("loot.npcWeaponAmmoSupply");
        var condition = P("loot.droppedWeaponCondition");
        DrawHeader(dc, "NPC LOOT & EQUIPMENT", "", text, muted, accent);
        if (corpse is null || smartEnabled is null || medical is null
            || ammo is null || condition is null || scarcity is null
            || corpse.ChoiceOptions.Count == 0)
        {
            DrawCenteredText(dc, "NPC loot data unavailable.",
                new Point(ActualWidth / 2.0, 135.0), 10.0, muted, FontWeights.Bold);
            return;
        }

        var layout = CurrentNpcLootLayout(ActualWidth);
        var choiceCard = layout.Selector;
        _npcCards.Clear();
        RegisterNpcCard(NpcLootCards.Packs, layout.Selector);
        RegisterNpcCard(NpcLootCards.NeedBoost, layout.Boost);
        RegisterNpcCard(NpcLootCards.Scarcity, layout.Supply);
        RegisterNpcCard(NpcLootCards.MedDrops, layout.Medical);
        RegisterNpcCard(NpcLootCards.ModCut, layout.Mod);
        RegisterNpcCard(NpcLootCards.WeaponCondition, layout.Condition);
        RegisterNpcCard(NpcLootCards.AmmoPack, layout.Ammo);

        // A single grouped Smart Loot card: the checkbox is in its top
        // caption row, while all package-only controls stay inside.
        IndustrialChrome.DrawRecessedCard(dc, layout.Smart, panel, border);
        DrawWorldCheckRow(dc, smartEnabled, "SMART LOOT",
            layout.Smart, layout.Smart.Top + 2.0,
            text, muted, border, accent, panel);

        // Three independent package toggles: the native CorpseSmartLoot
        // field is a list, so any subset (including none) is valid. Each
        // chip adds or removes one authored package, not a drop chance.
        IndustrialChrome.DrawRecessedCard(dc, choiceCard, panel, border);
        DrawText(dc, "BONUS PACKS",
            new Point(choiceCard.Left + 9.0, choiceCard.Top + 12.0),
            9.2, text, FontWeights.Bold);
        var count = NpcCorpsePackages.Sids.Count;
        var chipGap = 4.0;
        var cell = Math.Min(88.0,
            (choiceCard.Width - 16.0 - (count - 1) * chipGap) / count);
        var groupWidth = count * cell + (count - 1) * chipGap;
        var start = choiceCard.Left + (choiceCard.Width - groupWidth) / 2.0;
        for (var i = 0; i < count; i++)
        {
            var rect = new Rect(start + i * (cell + chipGap),
                choiceCard.Top + 35.0, cell, 43.0);
            var optionValue = NpcCorpsePackages.Sids[i];
            var selected = NpcCorpsePackages.Contains(corpse.CurrentText, optionValue);
            var hover = _hoverTarget?.Kind == HitKind.Choice
                && Math.Abs(_hoverTarget.VisualMinimum - i) < Epsilon;
            dc.DrawTrackedRoundedRectangle(
                selected ? CloneWithOpacity(accent, 0.10) : panel,
                new Pen(selected ? accent : hover ? CloneWithOpacity(accent, 0.7) : border,
                    selected ? 1.6 : 0.9), rect, 4.0, 4.0);
            DrawNpcCorpsePackageIcon(dc, optionValue,
                new Point(rect.Left + rect.Width / 2.0, rect.Top + 13.0),
                hover ? Brushes.White : selected ? accent : muted);
            var optionLabel = NpcCorpsePackages.ChipLabels[i];
            DrawCenteredText(dc, optionLabel,
                new Point(rect.Left + rect.Width / 2.0, rect.Top + 30.0),
                8.1, selected ? accent : text, FontWeights.Bold);
            if (corpse.IsControlEnabled)
                _hitTargets.Add(new HitTarget(corpse, rect, rect, HitKind.Choice, i, i, false));
        }

        DrawNpcNeedBoostCard(dc, layout.Boost, text, muted, border, accent, panel);

        // Bonus ammo only applies with the AMMO package. Without it the
        // same card stays in place, muted and locked (no hit target), so the
        // row never collapses into empty space. The saved value is kept.
        // One Stamina Usage-style card: label left, live multiplier right,
        // native rail below, then the scaled stack examples underneath.
        var ammoActive = NpcBonusPackageSelected();
        {
            var ammoCard = layout.Ammo;
            DrawHorizontalTrackCard(dc, ammo, "AMMO PACK SIZE", ammoCard,
                text, muted, border, accent, panel, pairedValueFormatting: true);
            var examples = new (string Label, int Min, int Max)[]
            {
                ("12 GA", 2, 6),
                ("5.45", 15, 20),
                ("9×19", 15, 20),
                (".45 ACP", 8, 12),
                ("5.56", 15, 20),
                ("9×18", 15, 20),
                ("7.62 SN", 25, 30),
                ("7.62", 25, 30),
                ("9×39", 15, 20)
            };
            var countsModified = ammoActive && ammo.IsValueModifiedFromReference();
            var sampleLabelInk = ammoActive ? muted : CloneWithOpacity(muted, 0.55);
            var sampleValueInk = countsModified ? ReadoutInk.Numbers(accent, text)
                : ammoActive ? text : CloneWithOpacity(muted, 0.7);
            dc.DrawLine(new Pen(CloneWithOpacity(border, 0.55), 0.8),
                new Point(ammoCard.Left + 12.0, ammoCard.Top + 70.0),
                new Point(ammoCard.Right - 12.0, ammoCard.Top + 70.0));
            const double sampleColumnGap = 14.0;
            var sampleWidth = (ammoCard.Width - 24.0 - 2.0 * sampleColumnGap) / 3.0;
            for (var i = 0; i < examples.Length; i++)
            {
                var sample = examples[i];
                var cellLeft = ammoCard.Left + 12.0
                    + (i % 3) * (sampleWidth + sampleColumnGap);
                var rowTop = ammoCard.Top + 77.0 + (i / 3) * 19.0;
                var low = Math.Max(0, (int)Math.Floor(
                    sample.Min * ammo.CurrentNumber + 0.5));
                var high = Math.Max(0, (int)Math.Floor(
                    sample.Max * ammo.CurrentNumber + 0.5));
                DrawText(dc, sample.Label, new Point(cellLeft, rowTop),
                    8.8, sampleLabelInk, FontWeights.SemiBold);
                DrawRightAlignedText(dc, $"{low}–{high}",
                    new Point(cellLeft + sampleWidth, rowTop - 0.5),
                    9.8, sampleValueInk, FontWeights.SemiBold);
            }
        }

        // The master switch dims the whole dependent region, including the
        // NEED BOOST sidecar. Pointer, wheel, and keyboard editing are blocked
        // by the preview guards while all saved values are preserved.
        if (!smartEnabled.CurrentBoolean)
            dc.DrawRectangle(CloneWithOpacity(panel, 0.78), null,
                new Rect(layout.Smart.Left + 3.0, layout.Smart.Top + 30.0,
                    Math.Max(1.0, layout.Smart.Width - 6.0),
                    Math.Max(1.0, layout.Smart.Height - 33.0)));

        // Regular corpse loot is not governed by Smart Loot.
        DrawNpcCompactMultiplierKnob(dc, scarcity, "SCARCITY", layout.Supply,
            text, muted, border, accent, panel, percentage: true);
        DrawNpcCompactMultiplierKnob(dc, medical, "MED DROPS", layout.Medical,
            text, muted, border, accent, panel);
        DrawNpcModItemsCard(dc, layout.Mod, text, muted, border, accent, panel);

        var rangeCard = layout.Condition;
        // Equal-height companion to the three compact corpse knobs.
        // Preserve the two native range handles, the trader floor marker
        // and a single physical rail without a tall, misaligned panel.
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0),
            rangeCard, 4.0, 4.0);
        DrawText(dc, "DROPPED WEAPON CONDITION",
            new Point(rangeCard.Left + 11.0, rangeCard.Top + 7.0),
            VisualControlTypography.CardTitle, text, FontWeights.Bold);
        var accepted = Linked("economy.traderMinBuyCondition");
        if (accepted is not null)
            DrawDerivedRight(dc, $"TRADER ACCEPTS ≥ {accepted.CurrentNumber * 100.0:0}%",
                new Point(rangeCard.Right - 11.0, rangeCard.Top + 8.0),
                8.8, muted, accent, FontWeights.SemiBold);

        var minModified = Math.Abs(condition.CurrentMinNumber - 0.25) > Epsilon;
        var maxModified = Math.Abs(condition.CurrentMaxNumber - 0.50) > Epsilon;
        var center = rangeCard.Left + rangeCard.Width / 2.0;
        var minReadoutX = center - 73.0;
        var maxReadoutX = center + 73.0;

        // Fixed central readouts never collide, even at MIN == MAX,
        // unlike labels following handles to the same X coordinate.
        DrawCenteredText(dc, "MIN",
            new Point(minReadoutX, rangeCard.Top + 23.0),
            9.6, muted, FontWeights.Bold);
        DrawCenteredText(dc, "MAX",
            new Point(maxReadoutX, rangeCard.Top + 23.0),
            9.6, muted, FontWeights.Bold);
        DrawCenteredText(dc, $"{condition.CurrentMinNumber * 100.0:0}%",
            new Point(minReadoutX, rangeCard.Top + 37.0),
            13.0,
            minModified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.SemiBold);
        DrawCenteredText(dc, $"{condition.CurrentMaxNumber * 100.0:0}%",
            new Point(maxReadoutX, rangeCard.Top + 37.0),
            13.0,
            maxModified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.SemiBold);
        dc.DrawLine(new Pen(CloneWithOpacity(border, 0.60), 0.8),
            new Point(center, rangeCard.Top + 24.0),
            new Point(center, rangeCard.Top + 52.0));

        var rail = new Rect(rangeCard.Left + 20.0, rangeCard.Top + 56.0,
            Math.Max(1.0, rangeCard.Width - 40.0), 10.0);
        var y = rail.Top + rail.Height / 2.0;
        var xMin = ValueToX(condition.CurrentMinNumber, 0.0, 1.0, rail, false);
        var xMax = ValueToX(condition.CurrentMaxNumber, 0.0, 1.0, rail, false);
        if (accepted is not null)
        {
            // Trader floor is a filter, NOT a claim that every dropped weapon
            // in the surviving range is sold at a given price.
            var acceptedX = ValueToX(accepted.CurrentNumber, 0.0, 1.0, rail, false);
            dc.DrawLine(new Pen(muted, 1.6) { DashStyle = DashStyles.Dash },
                new Point(acceptedX, y - 12.0), new Point(acceptedX, y + 12.0));
        }

        var backPen = new Pen(CloneWithOpacity(border, 0.85), 3.5)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
        };
        dc.DrawLine(backPen, new Point(rail.Left, y),
            new Point(rail.Right, y));

        // The common 25-50% authored baseline is a faint SOLID reference
        // segment with tiny endpoint ticks (not conspicuous dashed blocks).
        // The isolated 35-45% vanilla weapon-row outlier remains untouched
        // until the condition is actually edited.
        var ghostMin = ValueToX(0.25, 0.0, 1.0, rail, false);
        var ghostMax = ValueToX(0.50, 0.0, 1.0, rail, false);
        dc.DrawLine(new Pen(CloneWithOpacity(muted, 0.32), 3.0),
            new Point(ghostMin, y), new Point(ghostMax, y));
        var ghostTick = new Pen(CloneWithOpacity(muted, 0.50), 1.0);
        dc.DrawLine(ghostTick, new Point(ghostMin, y - 6.0),
            new Point(ghostMin, y + 6.0));
        dc.DrawLine(ghostTick, new Point(ghostMax, y - 6.0),
            new Point(ghostMax, y + 6.0));

        // The active selected condition band is always the only prominent
        // colored length, with both endpoints ON its single centerline.
        var activePen = new Pen(accent, 4.5)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
        };
        dc.DrawLine(activePen, new Point(xMin, y), new Point(xMax, y));

        // At nearly coincident X coordinates, briefly stagger the two
        // SAME-looking handles so each remains visible/clickable. Otherwise
        // both lie directly on the rail; no permanent odd vertical offset.
        var overlapping = Math.Abs(xMax - xMin) < 16.0;
        var handleSeparation = overlapping ? 7.0 : 0.0;
        var minPoint = new Point(xMin, y - handleSeparation);
        var maxPoint = new Point(xMax, y + handleSeparation);
        if (overlapping)
        {
            var stem = new Pen(CloneWithOpacity(accent, 0.80), 1.5);
            dc.DrawLine(stem, minPoint, new Point(xMin, y));
            dc.DrawLine(stem, maxPoint, new Point(xMax, y));
        }
        foreach (var point in new[] { minPoint, maxPoint })
        {
            dc.DrawEllipse(panel, new Pen(accent, 1.8), point, 6.5, 6.5);
            dc.DrawEllipse(accent, null, point, 2.3, 2.3);
        }

        // Preserve full-length, 38-DIP tall physical track hit areas for
        // BOTH targets. FindTarget chooses by nearest X, then by actual
        // two-dimensional handle position when X coordinates overlap.
        var fullHit = new Rect(rail.Left - 14.0, y - 19.0,
            rail.Width + 28.0, 38.0);
        AddRangeTarget(condition, fullHit, rail, HitKind.RangeMin);
        AddRangeTarget(condition, fullHit, rail, HitKind.RangeMax);

        DrawText(dc, "0%", new Point(rail.Left, rangeCard.Bottom - 16.0),
            9.5, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, "100%",
            new Point(rail.Right, rangeCard.Bottom - 16.0),
            9.5, muted, FontWeights.Normal);

        DrawNpcConsumables(dc, text, muted, border, accent, panel);
        DrawNpcCardHover(dc);
    }

    // World-loot placement operations are four separate booleans. The source
    // density value belongs to the weapon-reshuffle operation only; it is not
    // a universal percentage of weapons removed from the base game world.
    // World placement toggles are the universal minimal checkbox chrome;
    // weapon density is a dependent source and stays saved when shuffle is off.
    private void DrawWorldLootLayout(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        var uniqueWeapons = P("loot.looseUniqueWeaponShuffle");
        var weapons = P("loot.worldWeaponShuffle");
        var density = P("loot.worldWeaponDensity");
        var attachments = P("loot.worldAttachmentShuffle");
        var detectors = P("loot.worldDetectors");
        var armor = P("loot.worldArmorRemoved");
        var artifacts = P("loot.looseArtifactsRemoved");
        var optics = P("loot.looseOpticsRemoved");
        var blueprints = P("loot.blueprintShuffle");
        var attachmentsAll = P("loot.worldAttachmentShuffleAllStashes");
        var blueprintsAll = P("loot.blueprintShuffleAllStashes");
        DrawHeader(dc, "WORLD ITEM SPAWNS", "", text, muted, accent);
        if (uniqueWeapons is null || weapons is null || density is null || attachments is null
            || detectors is null || armor is null || artifacts is null
            || optics is null || blueprints is null
            || attachmentsAll is null || blueprintsAll is null)
        {
            DrawCenteredText(dc, "World placement data unavailable.",
                new Point(ActualWidth / 2.0, 125.0),
                10.0, muted, FontWeights.Bold);
            return;
        }
        // Three compact list cards (WEAPONS / SHUFFLE / REMOVE) inside one
        // centered column capped at 620 DIP. Each row is the universal
        // checkbox immediately LEFT of its short label - no stretched pills.
        var layout = LayoutWorldLoot(ActualWidth);
        var weaponCard = layout.Weapons;
        DrawWorldListCard(dc, weaponCard, "WEAPONS", text, muted, border, panel);
        var weaponRows = WorldListRowTops(weaponCard, 3);
        DrawWorldCheckRow(dc, weapons, "Shuffle Loose Weapons", weaponCard, weaponRows[0],
            text, muted, border, accent, panel);
        DrawWorldDensityRow(dc, density, weaponCard, weaponRows[1],
            text, muted, border, accent, panel);
        DrawWorldCheckRow(dc, uniqueWeapons, "Shuffle Unique", weaponCard,
            weaponRows[2] + WorldDensityExtra, text, muted, border, accent, panel);

        // ALL STASHES rows are dependent modes of the row above (catalog
        // requiresToggle), drawn one checkbox-width indented.
        var shuffleRows = new (ParameterViewModel Parameter, string Label, double Indent)[]
        {
            (attachments, "Attachments", 0.0), (attachmentsAll, "Into All Stashes", WorldDependentIndent),
            (blueprints, "Blueprints", 0.0), (blueprintsAll, "Into All Stashes", WorldDependentIndent)
        };
        var removeRows = new (ParameterViewModel Parameter, string Label, double Indent)[]
        {
            (detectors, "Loose Detectors", 0.0), (armor, "Loose Armor", 0.0),
            (artifacts, "Loose Artifacts", 0.0), (optics, "Loose Binoculars / NVGs", 0.0)
        };
        DrawWorldToggleListCard(dc, layout.Shuffle, "SHUFFLE", shuffleRows,
            text, muted, border, accent, panel);
        DrawWorldToggleListCard(dc, layout.Remove, "REMOVE", removeRows,
            text, muted, border, accent, panel);
    }

    // Shorter cards share the WEAPONS card height; their two rows are
    // spread evenly instead of leaving an empty card bottom.
    private void DrawWorldToggleListCard(
        DrawingContext dc, Rect card, string title,
        (ParameterViewModel Parameter, string Label, double Indent)[] rows,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        DrawWorldListCard(dc, card, title, text, muted, border, panel);
        var tops = WorldListRowTops(card, rows.Length);
        for (var i = 0; i < rows.Length; i++)
            DrawWorldCheckRow(dc, rows[i].Parameter, rows[i].Label, card, tops[i],
                text, muted, border, accent, panel, rows[i].Indent);
    }

    private readonly record struct WorldLootGeometry(
        Rect Weapons, Rect Shuffle, Rect Remove, double Height);

    private const double WorldListHeader = 27.0;
    private const double WorldListRow = 30.0;
    private const double WorldDensityExtra = 30.0;
    private const double WorldListCardHeight =
        WorldListHeader + 3.0 * WorldListRow + WorldDensityExtra + 8.0;
    private const double WorldRemoveCardHeight = WorldListHeader + 4.0 * WorldListRow + 8.0;
    // SHUFFLE carries 4 rows (two toggles + their ALL STASHES modes).
    private const double WorldShuffleCardHeight = WorldRemoveCardHeight;
    private const double WorldDependentIndent = 12.0;

    private static WorldLootGeometry LayoutWorldLoot(double hostWidth)
    {
        const double margin = 17.0;
        const double gap = 10.0;
        const double top = 55.0;
        var available = Math.Max(1.0, hostWidth - 2.0 * margin);
        var content = Math.Min(620.0, available);
        var left = margin + (available - content) / 2.0;
        // At extra-narrow widths even half-width REMOVE cannot fit the full caption.
        // Stack all three cards and keep source hit targets attached to their rows.
        if (content < 400.0)
        {
            var weapons = new Rect(left, top, content, WorldListCardHeight);
            var shuffle = new Rect(left, weapons.Bottom + gap, content, WorldShuffleCardHeight);
            var remove = new Rect(left, shuffle.Bottom + gap, content, WorldRemoveCardHeight);
            return new WorldLootGeometry(weapons, shuffle, remove, remove.Bottom + 14.0);
        }

        // Full item names must fit REMOVE. Above this breakpoint provide
        // REMOVE more width, taken from the shorter SHUFFLE item labels.
        if (content >= 560.0)
        {
            // Three equal columns: SHUFFLE needs the room for its indented
            // two-line ALL STASHES rows, REMOVE still fits its full captions.
            var unit = (content - 2.0 * gap) / 3.0;
            var weapons = new Rect(left, top, unit, WorldListCardHeight);
            var shuffle = new Rect(weapons.Right + gap, top, unit, WorldShuffleCardHeight);
            var remove = new Rect(shuffle.Right + gap, top, unit, WorldRemoveCardHeight);
            return new WorldLootGeometry(weapons, shuffle, remove,
                Math.Max(weapons.Bottom, remove.Bottom) + 14.0);
        }

        // Very narrow hosts: WEAPONS on top, SHUFFLE + REMOVE side by side.
        var stacked = new Rect(left, top, content, WorldListCardHeight);
        var half = (content - gap) / 2.0;
        var lower = stacked.Bottom + gap;
        return new WorldLootGeometry(stacked,
            new Rect(left, lower, half, WorldShuffleCardHeight),
            new Rect(left + half + gap, lower, half, WorldRemoveCardHeight),
            lower + WorldRemoveCardHeight + 14.0);
    }

    private double WorldLootHeight(double width) => LayoutWorldLoot(width).Height;

    private static double[] WorldListRowTops(Rect card, int rows)
    {
        // WEAPONS (3 rows incl. density) uses the natural pitch; 2-row cards
        // spread across the same body height.
        var body = card.Height - WorldListHeader - 8.0;
        var pitch = rows >= 3 ? WorldListRow : body / Math.Max(1, rows);
        var offset = rows >= 3 ? 0.0 : (pitch - WorldListRow) / 2.0;
        var tops = new double[rows];
        for (var i = 0; i < rows; i++)
            tops[i] = card.Top + WorldListHeader + offset + i * pitch;
        return tops;
    }

    private void DrawWorldListCard(
        DrawingContext dc, Rect card, string title,
        Brush text, Brush muted, Brush border, Brush panel)
    {
        IndustrialChrome.DrawRecessedCard(dc, card, panel, border);
        DrawText(dc, title, new Point(card.Left + 11.0, card.Top + 8.0),
            VisualControlTypography.CardTitle, muted, FontWeights.Bold);
        dc.DrawLine(new Pen(CloneWithOpacity(border, 0.55), 0.8),
            new Point(card.Left + 9.0, card.Top + WorldListHeader - 3.0),
            new Point(card.Right - 9.0, card.Top + WorldListHeader - 3.0));
    }

    private void DrawWorldCheckRow(
        DrawingContext dc, ParameterViewModel parameter, string label, Rect card,
        double rowTop, Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        double indent = 0.0)
    {
        var enabled = parameter.IsControlEnabled;
        var hovered = enabled && _hoverTarget?.Kind == HitKind.Toggle
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        var box = new Rect(card.Left + 11.0 + indent,
            rowTop + (WorldListRow - BooleanCheckboxChrome.Size) / 2.0,
            BooleanCheckboxChrome.Size, BooleanCheckboxChrome.Size);
        var dependent = indent > 0.0;
        // A dependent mode row (ALL STASHES) is drawn unchecked and is not
        // clickable while its parent toggle is OFF.
        if (dependent && !enabled)
            BooleanCheckboxChrome.Draw(dc, box, false, false, false, panel, border, accent);
        else
            BooleanCheckboxChrome.Draw(dc, box, parameter.CurrentBoolean,
                enabled, hovered, panel, border, accent);
        var on = parameter.CurrentBoolean && enabled;
        var caption = CreateText(label, dependent ? 10.0 : 10.2, on ? text : enabled
                ? CloneWithOpacity(text, 0.82) : muted,
            FontWeights.SemiBold, Math.Max(1.0, card.Right - box.Right - 18.0));
        if (dependent)
        {
            // Second muted line says what the mode does: any stash, same rank.
            var sub = CreateText(enabled ? "random stash, same rank" : "needs the box above",
                8.0, enabled ? muted : CloneWithOpacity(muted, .65), FontWeights.SemiBold,
                Math.Max(1.0, card.Right - box.Right - 14.0));
            var blockTop = rowTop + (WorldListRow - caption.Height - sub.Height + 1.0) / 2.0;
            dc.DrawText(caption, new Point(box.Right + 7.0, blockTop));
            dc.DrawText(sub, new Point(box.Right + 7.0, blockTop + caption.Height - 1.0));
            if (enabled)
                AddToggleTarget(parameter, new Rect(box.Left - 3.0, rowTop,
                    Math.Min(card.Right - box.Left - 6.0, box.Width + 14.0
                        + Math.Max(caption.WidthIncludingTrailingWhitespace,
                            sub.WidthIncludingTrailingWhitespace)),
                    WorldListRow));
            return;
        }
        dc.DrawText(caption, new Point(box.Right + 8.0,
            rowTop + (WorldListRow - caption.Height) / 2.0));
        // Whole row (box + caption) toggles, never the full card width.
        AddToggleTarget(parameter, new Rect(box.Left - 3.0, rowTop,
            Math.Min(card.Right - box.Left - 6.0,
                box.Width + 14.0 + caption.WidthIncludingTrailingWhitespace),
            WorldListRow));
    }

    // GUNS TO FIND is the player-facing name for the source-backed weapon
    // density. The right-hand "N% OF POSSIBLE SPAWNS" readout is split into
    // two short lines so it stays legible in the narrow WEAPONS card.
    // 0% still guarantees one of every regular model; native 0–100% range,
    // reference tick and dependent shuffle toggle are unchanged.
    private void DrawWorldDensityRow(
        DrawingContext dc, ParameterViewModel parameter, Rect card, double rowTop,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        var enabled = parameter.IsControlEnabled;
        var hovered = enabled && ReferenceEquals(_hoverTarget?.Parameter, parameter);
        var left = card.Left + 11.0 + BooleanCheckboxChrome.Size + 8.0;
        var right = card.Right - 12.0;
        DrawText(dc, "GUNS TO FIND", new Point(left, rowTop + 4.0),
            9.6, muted, FontWeights.SemiBold);
        // The full friendly value is "N% of possible spawns". Keep the
        // numeric percentage in the existing top-right position and the
        // clarifying qualifier beneath it, not stretched across the label.
        var value = $"{parameter.CurrentNumber * 100.0:0.#}%";
        var valueText = CreateText(value, 10.6, enabled ? text : muted,
            FontWeights.SemiBold, Math.Max(1.0, right - left));
        if (enabled && parameter.IsValueModifiedFromReference())
            foreach (System.Text.RegularExpressions.Match token in
                System.Text.RegularExpressions.Regex.Matches(value, @"\d+(?:\.\d+)?"))
            {
                valueText.SetForegroundBrush(accent, token.Index, token.Length);
                valueText.SetFontSize(11.6, token.Index, token.Length);
            }
        dc.DrawText(valueText, new Point(
            right - valueText.WidthIncludingTrailingWhitespace, rowTop + 2.0));
        // Qualifier sits under the track, right-aligned beneath the value,
        // so label, number and slider never crowd one line.
        DrawRightAlignedText(dc, "OF POSSIBLE SPAWNS",
            new Point(right, rowTop + 38.0), 8.2,
            enabled ? muted : CloneWithOpacity(muted, .65), FontWeights.SemiBold);

        var track = new Rect(left + 2.0, rowTop + 21.0,
            Math.Max(1.0, right - left - 4.0), 12.0);
        var y = track.Top + track.Height / 2.0;
        dc.DrawLine(new Pen(CloneWithOpacity(border, enabled ? 1.0 : .5), 3.5)
            {
                StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
            },
            new Point(track.Left, y), new Point(track.Right, y));
        var x = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, track, reverse: false);
        if (enabled)
            dc.DrawLine(new Pen(CloneWithOpacity(accent, 0.65), 3.5),
                new Point(track.Left, y), new Point(x, y));
        DrawReferenceTick(dc, parameter, track, y, muted);
        dc.DrawEllipse(panel, new Pen(enabled ? accent : muted,
                hovered || IsSelected(parameter) ? 2.4 : 1.5),
            new Point(x, y), 5.5, 5.5);
        if (enabled)
        {
            dc.DrawEllipse(accent, null, new Point(x, y), 2.2, 2.2);
            AddHorizontalTarget(parameter,
                new Rect(track.Left - 7.0, track.Top - 4.0,
                    track.Width + 14.0, track.Height + 8.0),
                track, parameter.Minimum, parameter.Maximum);
        }
    }

    // Matched twin native multipliers: exact Core Health/Core Stamina
    // primary ruler chrome, not two smaller generic horizontal-track cards.
    // The linked Medium <= Deep constraint lives in ParameterViewModel.
    private void DrawWaterStaminaBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "WATER STAMINA DRAIN", "", text, muted, accent);
        var width = Math.Max(1.0, ActualWidth - 32.0);
        const double gap = 12.0;
        var cell = (width - gap) / 2.0;
        if (P("stamina.waterMediumDrain") is { } medium)
            DrawCoreResourceRuler(dc, medium, "MEDIUM WATER", "×",
                new Rect(16.0, 51.0, cell, 105.0),
                text, muted, border, accent, panel);
        if (P("stamina.waterStrongDrain") is { } deep)
            DrawCoreResourceRuler(dc, deep, "DEEP WATER", "×",
                new Rect(16.0 + cell + gap, 51.0, cell, 105.0),
                text, muted, border, accent, panel);
    }

    // Unified first Stamina card: four native CFG tracks, no redundant subtitle/footer.
    // Two compact rows; the third control retains body-height landmarks.
    // All four authored vanilla values are identical across difficulties,
    // so no misleading per-difficulty reference labels are displayed.
    // Dedicated native-height ruler, not a fictitious metres or jump-height
    // simulation: Unreal units are the exact CFG unit (1 uu = 1 cm). Markers are
    // body heights for a ~180 cm player: WAIST 105 / CHEST 130 (vanilla) /
    // HEAD 170 / REACH 230; the 300 cm maximum is beyond human reach.
    // Vault height and carry capacity share compact horizontal card anatomy.
    // The markers are source-specific; none of these values is a simulated
    // collision or load threshold. Preserve the real native CFG hit mapping.
    private void DrawMovementLimitRuler(
        DrawingContext dc, ParameterViewModel? parameter, string label, string unit,
        Rect card, Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        bool vaultHeight)
    {
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, 0.70),
            new Pen(border, 0.9), card, 4.0, 4.0);
        if (parameter is null)
            return;

        var enabled = parameter.IsControlEnabled;
        var value = $"{parameter.CurrentNumber:0} {unit}";
        var readout = CreateText(value, 12.4, enabled ? text : muted,
            FontWeights.Bold, Math.Max(1.0, card.Width - 26.0));
        if (enabled && parameter.IsValueModifiedFromReference())
        {
            // Changed number only; the cm / kg unit stays neutral.
            var digits = value.IndexOf(' ');
            if (digits > 0)
            {
                readout.SetForegroundBrush(accent, 0, digits);
                readout.SetFontSize(13.6, 0, digits);
            }
        }

        var availableTitle = Math.Max(1.0,
            card.Width - 26.0 - readout.WidthIncludingTrailingWhitespace - 8.0);
        dc.DrawText(CreateText(label, 10.7, text, FontWeights.Bold, availableTitle),
            new Point(card.Left + 12.0, card.Top + 11.0));
        dc.DrawText(readout,
            new Point(card.Right - 12.0 - readout.WidthIncludingTrailingWhitespace,
                card.Top + 7.0));

        // Both sliders use one shared rail location, scale and hit geometry.
        var rail = new Rect(card.Left + 18.0, card.Top + 45.0,
            Math.Max(1.0, card.Width - 36.0), 12.0);
        var y = rail.Top + rail.Height / 2.0;
        var currentX = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, rail, false);

        dc.DrawLine(new Pen(border, 4.0),
            new Point(rail.Left, y), new Point(rail.Right, y));
        if (enabled)
            dc.DrawLine(new Pen(CloneWithOpacity(accent, .78), 4.0),
                new Point(rail.Left, y), new Point(currentX, y));

        if (vaultHeight)
        {
            // These are authored editor landmarks, not meters or promised
            // traversable obstacle heights. Their captions remain clickable.
            foreach (var marker in parameter.VanillaMarkers)
            {
                var x = ValueToX(marker.Value, parameter.Minimum,
                    parameter.Maximum, rail, false);
                dc.DrawLine(new Pen(CloneWithOpacity(muted, .76), 1.2),
                    new Point(x, y - 8.0), new Point(x, y + 9.0));
            }
        }
        else
        {
            // Native kg calibration only; avoid implying invented
            // encumbrance, sprint, or fatigue thresholds.
            for (var tick = 1; tick <= 3; tick++)
            {
                var kg = parameter.Minimum +
                    tick * (parameter.Maximum - parameter.Minimum) / 4.0;
                var x = ValueToX(kg, parameter.Minimum, parameter.Maximum, rail, false);
                dc.DrawLine(new Pen(CloneWithOpacity(muted, .58), 1.0),
                    new Point(x, y - 8.0), new Point(x, y + 9.0));
                var kgHover = enabled && _hoverTarget?.Kind == HitKind.Horizontal
                    && ReferenceEquals(_hoverTarget.Parameter, parameter)
                    && Math.Abs(_hoverTarget.VisualMinimum - kg) < Epsilon
                    && Math.Abs(_hoverTarget.VisualMaximum - kg) < Epsilon;
                var markerText = CreateText($"{kg:0}", 9.0,
                    kgHover ? Brushes.White : muted, FontWeights.SemiBold);
                var labelX = x - markerText.WidthIncludingTrailingWhitespace / 2.0;
                var labelY = card.Top + 70.0;
                dc.DrawText(markerText, new Point(labelX, labelY));
                AddHorizontalTarget(parameter,
                    new Rect(labelX - 4.0, labelY - 3.0,
                        markerText.WidthIncludingTrailingWhitespace + 8.0,
                        markerText.Height + 6.0),
                    new Rect(x, labelY, 1.0, Math.Max(1.0, markerText.Height)),
                    kg, kg);
            }
        }

        DrawReferenceTick(dc, parameter, rail, y, muted);
        var hovered = enabled && _hoverTarget?.Kind == HitKind.Horizontal
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        dc.DrawEllipse(panel, new Pen(enabled ? accent : muted,
                hovered || IsSelected(parameter) ? 2.6 : 1.7),
            new Point(currentX, y), 7.0, 7.0);
        if (enabled)
            dc.DrawEllipse(accent, null, new Point(currentX, y), 2.4, 2.4);
        AddHorizontalTarget(parameter,
            new Rect(rail.Left - 7.0, rail.Top - 8.0,
                rail.Width + 14.0, rail.Height + 16.0),
            rail, parameter.Minimum, parameter.Maximum);

        if (vaultHeight)
        {
            // Captions sit on the 69-DIP row; one that would touch its left
            // neighbour drops to the 82-DIP row (WAIST 105 / CHEST 130 on
            // narrow cards) instead of overlapping.
            var previousRight = double.NegativeInfinity;
            var previousLow = false;
            foreach (var marker in parameter.VanillaMarkers.OrderBy(m => m.Value))
            {
                var x = ValueToX(marker.Value, parameter.Minimum,
                    parameter.Maximum, rail, false);
                var caption = marker.Label.Replace("VANILLA / ", "",
                    StringComparison.Ordinal);
                var fixedHover = _hoverTarget?.Kind == HitKind.Horizontal
                    && ReferenceEquals(_hoverTarget.Parameter, parameter)
                    && Math.Abs(_hoverTarget.VisualMinimum - marker.Value) < Epsilon
                    && Math.Abs(_hoverTarget.VisualMaximum - marker.Value) < Epsilon;
                var captionText = CreateText(caption, 9.0,
                    fixedHover ? Brushes.White : muted, FontWeights.SemiBold,
                    Math.Max(1.0, card.Width - 18.0));
                var captionLeft = Math.Clamp(
                    x - captionText.WidthIncludingTrailingWhitespace / 2.0,
                    card.Left + 9.0,
                    Math.Max(card.Left + 9.0,
                        card.Right - 9.0 - captionText.WidthIncludingTrailingWhitespace));
                var low = !previousLow && captionLeft < previousRight + 6.0;
                var captionTop = card.Top + (low ? 82.0 : 69.0);
                previousLow = low;
                if (!low)
                    previousRight = captionLeft + captionText.WidthIncludingTrailingWhitespace;
                dc.DrawText(captionText, new Point(captionLeft, captionTop));
                AddHorizontalTarget(parameter,
                    new Rect(captionLeft - 4.0, captionTop - 3.0,
                        captionText.WidthIncludingTrailingWhitespace + 8.0,
                        captionText.Height + 6.0),
                    new Rect(x, captionTop, 1.0, Math.Max(1.0, captionText.Height)),
                    marker.Value, marker.Value);
            }
        }

        DrawText(dc, $"{parameter.Minimum:0} {unit}",
            new Point(rail.Left, card.Bottom - 19.0),
            9.6, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, $"{parameter.Maximum:0} {unit}",
            new Point(rail.Right, card.Bottom - 19.0),
            9.6, muted, FontWeights.Normal);
    }

    // Core Stamina keeps MAX STAMINA and STAMINA REGEN plus the native
    // VAULT HEIGHT slider. MAX CARRY WEIGHT was moved to the Overweight
    // profile so the actual capacity editor and kilogram axis stay together.
    private void DrawStaminaMovementBoard(DrawingContext dc, Brush text, Brush muted,
        Brush border, Brush accent, Brush panel)
    {
        DrawHeader(dc, "CORE STAMINA", "", text, muted, accent);
        var width = Math.Max(1.0, ActualWidth - 32.0);
        const double gap = 12.0;
        var cell = (width - gap) / 2.0;

        if (P("stamina.maxSP") is { } stamina)
            DrawCoreResourceRuler(dc, stamina, "MAX STAMINA", "stamina",
                new Rect(16.0, 51.0, cell, 105.0),
                text, muted, border, accent, panel);
        if (P("stamina.regeneration") is { } recovery)
            DrawCoreResourceRuler(dc, recovery, "STAMINA REGEN", "stamina/s",
                new Rect(16.0 + cell + gap, 51.0, cell, 105.0),
                text, muted, border, accent, panel);

        DrawText(dc, "MOVEMENT LIMITS", new Point(19.0, 173.0),
            10.2, muted, FontWeights.Bold);
        DrawMovementLimitRuler(dc, P("stamina.vaultMaxHeight"),
            "VAULT HEIGHT", "cm",
            new Rect(16.0, 191.0, width, 116.0),
            text, muted, border, accent, panel, vaultHeight: true);
    }

    // Hunger and Fatigue share exactly the same two native-resource rulers as
    // Core Health and Core Stamina. One measured row precedes each stage graph.
    private const double SurvivalPrimaryRulerTop = 51.0;
    private const double SurvivalPrimaryRulerHeight = 105.0;
    private const double SurvivalPrimaryPreviewTop =
        SurvivalPrimaryRulerTop + SurvivalPrimaryRulerHeight + 12.0;
    // The stage strip is INSIDE the Fatigue Combat Profile frame. The combat
    // chart keeps its original 365-DIP native point/ring/footer geometry.
    private const double FatigueCombatInset = 105.0;
    private const double FatigueCombatGraphHeight = 365.0;

    // Fatigue stages affect when penalties begin, while their strengths remain
    // separate authored effects. The overview is read-only: thresholds and
    // different combat effects can coincide, so interactive graph points overlap.
    // Each CFG value instead has one full-width, native-range slider below.
    // Two-column editing on wide surfaces; single-column fallback when narrow.
    // Stage graph is read-only to avoid overlapping draggable graph handles.
    private ParameterViewModel? ReloadEffectFor(ParameterViewModel threshold)
        => P(threshold.Id == "survival.sleepMediumThreshold"
            ? "survival.fatigueMediumReloadPenalty"
            : "survival.fatigueStrongReloadPenalty");

    private ParameterViewModel? FatigueEffectFor(ParameterViewModel threshold)
    {
        var stage = threshold.Id == "survival.sleepLowThreshold" ? "Low" :
            threshold.Id == "survival.sleepMediumThreshold" ? "Medium" : "Strong";
        return P("survival.fatigue" + stage +
            (_fatigueReloadInteraction ? "ReloadPenalty" : "AimPenalty"));
    }
    private double FatigueAimMaximum()
        => Math.Max(P("survival.fatigueLowAimPenalty")?.Maximum ?? 0,
            Math.Max(P("survival.fatigueMediumAimPenalty")?.Maximum ?? 0,
                P("survival.fatigueStrongAimPenalty")?.Maximum ?? 0));
    private double FatigueReloadMaximum()
        => Math.Max(P("survival.fatigueMediumReloadPenalty")?.Maximum ?? 0,
            P("survival.fatigueStrongReloadPenalty")?.Maximum ?? 0);

    private void DrawFatigueCurve(
        DrawingContext dc, Brush text, Brush muted, Brush border, Brush soft,
        Brush accent, Brush panel)
    {
        var rate = P("survival.sleepinessRate");
        var relief = P("survival.energyDrinkFatigueRelief");
        var low = P("survival.sleepLowThreshold");
        var medium = P("survival.sleepMediumThreshold");
        var severe = P("survival.sleepStrongThreshold");
        var lowAim = P("survival.fatigueLowAimPenalty");
        var mediumAim = P("survival.fatigueMediumAimPenalty");
        var severeAim = P("survival.fatigueStrongAimPenalty");
        var mediumReload = P("survival.fatigueMediumReloadPenalty");
        var severeReload = P("survival.fatigueStrongReloadPenalty");

        DrawHeader(dc, "FATIGUE PROFILE", string.Empty, text, muted, accent);
        if (rate is null || relief is null || low is null || medium is null ||
            severe is null || lowAim is null || mediumAim is null ||
            severeAim is null || mediumReload is null || severeReload is null)
        {
            DrawCenteredText(dc, "Fatigue settings unavailable.",
                new Point(ActualWidth / 2.0, 140), 10, muted, FontWeights.Bold);
            return;
        }

        var width = Math.Max(460.0, ActualWidth - 34.0);
        var resourceWidth = Math.Max(1.0, ActualWidth - 32.0);
        const double resourceGap = 12.0;
        var half = (resourceWidth - resourceGap) / 2.0;
        DrawCoreResourceRuler(dc, rate, "FATIGUE RATE", "pts/s",
            new Rect(16.0, SurvivalPrimaryRulerTop, half, SurvivalPrimaryRulerHeight),
            text, muted, border, accent, panel);
        DrawCoreResourceRuler(dc, relief, "ENERGY DRINK FATIGUE RELIEF", "×",
            new Rect(16.0 + half + resourceGap, SurvivalPrimaryRulerTop,
                half, SurvivalPrimaryRulerHeight),
            text, muted, border, accent, panel);

        var previewTop = SurvivalPrimaryPreviewTop;
        // A single framed surface owns both the passive stage strip and the
        // editable AIM/RELOAD combat graph. The shared X endpoints refer to
        // exactly the same native 0-100 fatigue-point domain.
        var profile = new Rect(17.0, previewTop, width,
            FatigueCombatInset + FatigueCombatGraphHeight);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), profile, 4.0, 4.0);
        DrawCenteredText(dc, "FATIGUE COMBAT PROFILE",
            new Point(profile.Left + profile.Width / 2.0, profile.Top + 18.0),
            11.5, accent, FontWeights.Bold);

        // Sleep eligibility is a passive source-linked landmark, not an
        // extra fatigue stage or a draggable threshold.
        var sleepGate = Linked("survival.sleepEligibilityThreshold");
        if (sleepGate is not null)
            DrawDerivedRight(dc, $"SLEEP AVAILABLE {sleepGate.CurrentNumber:0} pts",
                new Point(profile.Right - 12.0, profile.Top + 15.0),
                9.0, muted, accent, FontWeights.SemiBold);

        // The upper strip uses the exact same horizontal X mapping as the
        // combat chart below; no second card or redundant preview heading.
        var axis = new Rect(profile.Left + 81.0, profile.Top + 55.0,
            profile.Width - 111.0, 12.0);
        double X(double value) => ValueToX(value, 0, 100, axis, false);
        var y = axis.Top + axis.Height / 2.0;
        if (sleepGate is not null)
        {
            var sleepX = X(sleepGate.CurrentNumber);
            dc.DrawLine(new Pen(CloneWithOpacity(text, .85), 1.6)
                { DashStyle = DashStyles.Dash },
                new Point(sleepX, y - 14.0), new Point(sleepX, y + 14.0));
            dc.DrawEllipse(panel, new Pen(text, 1.2),
                new Point(sleepX, y - 13.0), 3.0, 3.0);
        }
        var thresholds = new[] { low, medium, severe };
        var stops = new[] { 0.0, low.CurrentNumber, medium.CurrentNumber, severe.CurrentNumber, 100.0 };
        for (var i = 0; i < 4; i++)
            dc.DrawRectangle(CloneWithOpacity(i == 3 ? accent : soft,
                    i == 3 ? 0.72 : 0.2 + i * 0.12),
                null, new Rect(X(stops[i]), y - 4.0,
                    Math.Max(0.0, X(stops[i + 1]) - X(stops[i])), 8.0));
        for (var i = 0; i < 3; i++)
        {
            dc.DrawLine(new Pen(muted, 1.5),
                new Point(X(thresholds[i].ReferenceNumber), y - 10.0),
                new Point(X(thresholds[i].ReferenceNumber), y + 10.0));
            dc.DrawLine(new Pen(accent, 2.0),
                new Point(X(thresholds[i].CurrentNumber), y - 11.0),
                new Point(X(thresholds[i].CurrentNumber), y + 11.0));
            DrawCenteredText(dc, new[] { "LOW", "MEDIUM", "SEVERE" }[i] +
                $" {thresholds[i].CurrentNumber:0}",
                new Point(profile.Left + 12.0 +
                    (i + 0.5) * (profile.Width - 24.0) / 3.0,
                    profile.Top + 80.0),
                9.5, i == 2 ? accent : text, FontWeights.SemiBold);
        }
        dc.DrawLine(new Pen(CloneWithOpacity(border, 0.65), 0.9),
            new Point(profile.Left + 12.0, profile.Top + 101.0),
            new Point(profile.Right - 12.0, profile.Top + 101.0));

        DrawFatigueCombined(dc, profile.Top + FatigueCombatInset, width,
            rate, low, medium, severe, lowAim, mediumAim, severeAim,
            mediumReload, severeReload, text, muted, border, soft, accent, panel);
    }

    // Gold aim curve and white reload curve share fatigue-point thresholds
    // but have independent native Y scales and individually draggable rings.
    private void DrawFatigueCombined(DrawingContext dc, double top, double width,
        ParameterViewModel rate, ParameterViewModel low,
        ParameterViewModel medium, ParameterViewModel severe,
        ParameterViewModel lowAim, ParameterViewModel mediumAim,
        ParameterViewModel severeAim, ParameterViewModel mediumReload,
        ParameterViewModel severeReload, Brush text, Brush muted,
        Brush border, Brush soft, Brush accent, Brush panel)
    {
        // Geometry-only subregion inside the one shared profile frame.
        // Do not paint a second border or a duplicate profile heading here.
        var frame = new Rect(17, top, width, FatigueCombatGraphHeight);
        var area = new Rect(frame.Left + 81, top + 52, frame.Width - 111, 164);
        double X(double v) => ValueToX(v, 0, 100, area, false);
        var aimMax = Math.Max(lowAim.Maximum, Math.Max(mediumAim.Maximum, severeAim.Maximum));
        var reloadMax = Math.Max(mediumReload.Maximum, severeReload.Maximum);
        double YA(double v) => ValueToY(v, 0, aimMax, area);
        // Reload uses its own slightly shorter vertical range, while retaining
        // the exact native source maximum and shared fatigue-point X positions.
        var reloadArea = new Rect(area.Left, area.Top + 18, area.Width, area.Height - 30);
        double YR(double v) => ValueToY(v, 0, reloadMax, reloadArea);
        var thresholds = new[] { low, medium, severe };
        var aims = new[] { lowAim, mediumAim, severeAim };
        var reloads = new[] { mediumReload, severeReload };
        DrawCenteredText(dc, "FATIGUE POINTS (0–100)",
            new Point(area.Left + area.Width / 2, top + 25), 10.2, text, FontWeights.Bold);
        var left = new Point(area.Left - 55, area.Top + area.Height / 2);
        dc.PushTransform(new RotateTransform(-90, left.X, left.Y));
        DrawCenteredText(dc, "AIM TIME", left, 10.2, accent, FontWeights.Bold);
        dc.Pop();
        // Reload begins at MEDIUM: show a distinct, shorter secondary scale
        // within the chart edge instead of mirroring the complete AIM axis.
        var reloadAxisX = area.Right - 16.0;
        dc.DrawLine(new Pen(CloneWithOpacity(text, .48), 1.2),
            new Point(reloadAxisX, reloadArea.Top),
            new Point(reloadAxisX, reloadArea.Bottom));
        // Place the white Y-axis title vertically at the outer right margin.
        // Do not move the plot, its X mapping or the preview alignment.
        var reloadTitle = new Point(frame.Right - 8.0,
            reloadArea.Top + reloadArea.Height / 2.0);
        dc.PushTransform(new RotateTransform(90, reloadTitle.X, reloadTitle.Y));
        DrawCenteredText(dc, "RELOAD TIME", reloadTitle, 10.2, text, FontWeights.Bold);
        dc.Pop();
        for (int i = 0; i <= 4; i++)
        {
            var ratio = i / 4.0;
            var yy = area.Bottom - ratio * area.Height;
            dc.DrawLine(new Pen(CloneWithOpacity(soft, .35), 1)
                { DashStyle = DashStyles.Dot },
                new Point(area.Left, yy), new Point(area.Right, yy));
            DrawRightAlignedText(dc, $"+{aimMax * ratio * 100:0.#}%",
                new Point(area.Left - 7, yy - 7), 9, accent, FontWeights.SemiBold);
            var reloadTickY = reloadArea.Bottom - ratio * reloadArea.Height;
            dc.DrawLine(new Pen(CloneWithOpacity(text, .5), 1),
                new Point(reloadAxisX - 3, reloadTickY),
                new Point(reloadAxisX + 3, reloadTickY));
            DrawRightAlignedText(dc, $"+{reloadMax * ratio * 100:0.#}%",
                new Point(reloadAxisX - 5, reloadTickY - 7),
                9, text, FontWeights.SemiBold);
        }
        for (int t = 0; t <= 100; t += 25)
            DrawCenteredText(dc, $"{t}", new Point(X(t), area.Bottom + 16),
                VisualControlTypography.AxisTick, muted, FontWeights.SemiBold);
        void Steps(ParameterViewModel[] effects, bool reload, bool basePreset, Pen pen)
        {
            // Reload's white response is shown only in its MEDIUM–SEVERE
            // domain: no lead-in from zero and no trailing white segment.
            var previousX = reload
                ? X(basePreset ? medium.ReferenceNumber : medium.CurrentNumber)
                : area.Left;
            var previousY = reload
                ? YR(basePreset ? mediumReload.ReferenceNumber : mediumReload.CurrentNumber)
                : area.Bottom;
            for (int i = reload ? 1 : 0; i < effects.Length; i++)
            {
                var threshold = thresholds[i + (reload ? 1 : 0)];
                var x = X(basePreset ? threshold.ReferenceNumber : threshold.CurrentNumber);
                var value = basePreset ? effects[i].ReferenceNumber : effects[i].CurrentNumber;
                var yy = reload ? YR(value) : YA(value);
                dc.DrawLine(pen, new Point(previousX, previousY), new Point(x, previousY));
                dc.DrawLine(pen, new Point(x, previousY), new Point(x, yy));
                previousX = x;
                previousY = yy;
            }
            if (!reload)
                dc.DrawLine(pen, new Point(previousX, previousY),
                    new Point(area.Right, previousY));
        }
        Steps(aims, false, true, new Pen(CloneWithOpacity(accent, .38), 1.5)
            { DashStyle = DashStyles.Dash });
        Steps(reloads, true, true, new Pen(CloneWithOpacity(muted, .7), 1.5)
            { DashStyle = DashStyles.Dash });
        Steps(aims, false, false, new Pen(accent, 2.8));
        Steps(reloads, true, false, new Pen(text, 2.6));
        void Ring(ParameterViewModel threshold, ParameterViewModel effect, bool reload)
        {
            var x = X(threshold.CurrentNumber);
            var yy = reload ? YR(effect.CurrentNumber) : YA(effect.CurrentNumber);
            var by = reload ? YR(effect.ReferenceNumber) : YA(effect.ReferenceNumber);
            dc.DrawEllipse(panel, new Pen(muted, 1.4),
                new Point(X(threshold.ReferenceNumber), by), 6, 6);
            var kind = reload ? HitKind.FatigueReloadJoint : HitKind.FatigueJoint;
            DrawHumanAxisHandle(dc, new Point(x, yy), reload ? text : accent, panel,
                ReferenceEquals(_hoverTarget?.Parameter, threshold) && _hoverTarget?.Kind == kind,
                (reload ? ReferenceEquals(_selectedParameter, effect)
                        : IsSelected(threshold)) && _selectedHitKind == kind);
            _hitTargets.Add(new HitTarget(threshold,
                new Rect(x - 17, yy - 17, 34, 34), reload ? reloadArea : area, kind,
                threshold.Minimum, threshold.Maximum, false));
        }
        for (int i = 0; i < 3; i++) Ring(thresholds[i], aims[i], false);
        for (int i = 0; i < 2; i++) Ring(thresholds[i + 1], reloads[i], true);
        // Real-time onset is a passive projection from 0 SleepinessPoints.
        // Keep threshold, onset, AIM and RELOAD within the original cells.
        var cellWidth = (frame.Width - 16.0) / 3.0;
        for (var i = 0; i < 3; i++)
        {
            var cell = new Rect(frame.Left + 8.0 + i * cellWidth,
                top + 260.0, cellWidth, 93.0);
            dc.PushClip(new RectangleGeometry(cell));
            var cx = cell.Left + cell.Width / 2.0;
            var stage = new[] { "LOW", "MEDIUM", "SEVERE" }[i];
            var thresholdText = $"{stage} AT {thresholds[i].CurrentNumber:0} pts";
            var elapsed = StageOnsetEstimate(thresholds[i].CurrentNumber, rate.CurrentNumber);
            var timeText = $"AFTER {elapsed}";
            var headline = $"{thresholdText} {timeText}";
            // Measure headline before choosing a one- or two-line treatment.
            // Use the same larger stage text as Hunger, measuring the full
            // headline with clearance for selectively enlarged gold numbers.
            var wrap = cellWidth < 205.0 || CreateText(headline,
                VisualControlTypography.SurvivalStageSummary,
                text, FontWeights.SemiBold).WidthIncludingTrailingWhitespace > cellWidth - 22.0;
            if (wrap)
            {
                DrawCenteredNumericChanges(dc, thresholdText,
                    new Point(cx, top + 270.0), VisualControlTypography.SurvivalStageSummary, text, accent,
                    FontWeights.SemiBold, thresholds[i].IsValueModifiedFromReference());
                var count = System.Text.RegularExpressions.Regex.Matches(
                    timeText, @"\d+").Count;
                DrawCenteredNumericChanges(dc, timeText,
                    new Point(cx, top + 291.0), VisualControlTypography.SurvivalStageSummary, text, accent,
                    FontWeights.SemiBold, Enumerable.Repeat(true, count).ToArray());
            }
            else
            {
                var count = System.Text.RegularExpressions.Regex.Matches(
                    headline, @"\d+").Count;
                var highlight = new bool[count];
                if (count > 0)
                    highlight[0] = thresholds[i].IsValueModifiedFromReference();
                for (var token = 1; token < count; token++)
                    highlight[token] = true;
                DrawCenteredNumericChanges(dc, headline,
                    new Point(cx, top + 275.0), VisualControlTypography.SurvivalStageSummary, text, accent,
                    FontWeights.SemiBold, highlight);
            }
            DrawCenteredNumericChanges(dc,
                $"AIM TIME +{aims[i].CurrentNumber * 100:0.#}%",
                new Point(cx, top + (wrap ? 314.0 : 304.0)),
                VisualControlTypography.SurvivalStageSummary, text, accent, FontWeights.SemiBold,
                aims[i].IsValueModifiedFromReference());
            if (i > 0)
                DrawCenteredNumericChanges(dc,
                    $"RELOAD TIME +{reloads[i - 1].CurrentNumber * 100:0.##}%",
                    new Point(cx, top + (wrap ? 337.0 : 327.0)),
                    VisualControlTypography.SurvivalStageSummary, text, accent, FontWeights.SemiBold,
                    reloads[i - 1].IsValueModifiedFromReference());
            dc.Pop();
        }

    }

    // Master panels share Stamina Usage's compact source-first grammar.
    // Only ACTUAL native parameters are drawn; switch-disabled children retain
    // their staged values and remain non-interactive until enabled.
    private static Brush MasterDisabledInk(Brush text) => CloneWithOpacity(text, 0.70);

    private static double MasterConditionalHeight(double width) => 298.0;
    // The three healing modifiers share one aligned 0–200% bank at every width.
    private const double MasterMedicalBankTop = 103.0;
    private const double MasterMedicalBankHeight = 181.0;
    private const double MasterMedicalHealingHeight =
        MasterMedicalBankTop + MasterMedicalBankHeight + 12.0;
    private const double StarvationKnobsTop = 106.0;
    private const double StarvationKnobHeight = 181.0;
    private const double StarvationPreviewHeight = 176.0;
    private const double StarvationPreviewTop =
        StarvationKnobsTop + StarvationKnobHeight + 12.0;
    private const double StarvationEffectsTop =
        StarvationPreviewTop + StarvationPreviewHeight + 12.0;
    private static double MasterStarvationHeight(double width)
        => StarvationEffectsTop + 80.0 + 14.0;

    private void DrawMasterSectionTitle(DrawingContext dc, string title, Brush accent)
        => DrawCenteredText(dc, title, new Point(ActualWidth / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);

    private void DrawMasterBundleToggle(
        DrawingContext dc, ParameterViewModel? toggle, string label,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        if (toggle is null)
            return;
        var width = Math.Min(320.0, Math.Max(1.0, ActualWidth - 32.0));
        DrawTogglePill(dc, toggle, label,
            new Rect((ActualWidth - width) / 2.0, 52.0, width, 39.0),
            text, muted, border, accent, panel);
    }

    // A single native range track. A separate difficulty reference marker is
    // never the same thing as 100% normal healing or the zero penalty point.
    private void DrawMasterNativeCard(
        DrawingContext dc, ParameterViewModel? parameter, string title,
        Func<double, string> valueText, Rect card,
        Brush text, Brush muted, Brush border, Brush soft,
        Brush accent, Brush panel)
    {
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9),
            card, 4.0, 4.0);
        if (parameter is null)
        {
            dc.DrawText(CreateText(title, 10.0, muted, FontWeights.Bold,
                    Math.Max(1.0, card.Width - 24.0)),
                new Point(card.Left + 12.0, card.Top + 8.0));
            return;
        }

        var enabled = parameter.IsControlEnabled;
        var changed = enabled && parameter.IsValueModifiedFromReference();
        // Disabled Master child cards have one readable neutral ink regardless
        // of which bundle owns them. Never apply a second whole-card fade.
        var disabledInk = MasterDisabledInk(text);
        var display = CreateText(valueText(parameter.CurrentNumber),
            11.8,
            enabled ? changed ? ReadoutInk.Numbers(accent, text) : text : disabledInk, FontWeights.Bold);
        var labelWidth = Math.Max(1.0, card.Width - 36.0 -
            display.WidthIncludingTrailingWhitespace - 9.0);
        dc.DrawText(CreateText(title, 10.1, enabled ? text : disabledInk,
                FontWeights.Bold, labelWidth),
            new Point(card.Left + 12.0, card.Top + 8.0));
        dc.DrawText(display, new Point(
            card.Right - 12.0 - display.WidthIncludingTrailingWhitespace,
            card.Top + 7.0));

        var track = new Rect(card.Left + 14.0, card.Top + 38.0,
            Math.Max(1.0, card.Width - 28.0), 14.0);
        var y = track.Top + track.Height / 2.0;
        var currentX = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, track, false);
        var referenceX = ValueToX(parameter.ReferenceNumber,
            parameter.Minimum, parameter.Maximum, track, false);
        dc.DrawLine(new Pen(soft, 3.0),
            new Point(track.Left, y), new Point(track.Right, y));
        if (enabled)
            dc.DrawLine(new Pen(CloneWithOpacity(accent, 0.72), 3.0),
                new Point(track.Left, y), new Point(currentX, y));
        IndustrialRulerChrome.DrawActiveRailGlint(dc, track.Left, currentX, y,
            accent, enabled);

        // In Master consumable effects 100% means original healing strength,
        // whereas the source Base tick can be Bandage 25%, Medkit 71% or
        // Army Medkit 82%. Preserve this distinct meaningful reference.
        if (parameter.Id is "health.masterBandageModifier"
            or "health.masterMedkitModifier"
            or "health.masterArmyMedkitModifier")
        {
            var normalX = ValueToX(1.0, parameter.Minimum,
                parameter.Maximum, track, false);
            if (Math.Abs(normalX - referenceX) >= 2.0)
                dc.DrawLine(new Pen(CloneWithOpacity(muted, 0.55), 1.0)
                    { DashStyle = DashStyles.Dash },
                    new Point(normalX, y - 9.0), new Point(normalX, y + 9.0));
        }
        dc.DrawLine(new Pen(muted, 1.8),
            new Point(referenceX, y - 8.0),
            new Point(referenceX, y + 8.0));
        dc.DrawEllipse(panel, new Pen(enabled ? accent : muted,
                enabled && IsSelected(parameter) ? 2.4 : 1.5),
            new Point(currentX, y), 6.0, 6.0);
        if (enabled)
            dc.DrawEllipse(accent, null, new Point(currentX, y), 2.5, 2.5);

        // Hover halo comes from the common DrawHoveredHandle overlay, not
        // from card/label hover. One target edits exactly this source.
        AddHorizontalTarget(parameter,
            new Rect(track.Left - 6.0, track.Top - 6.0,
                track.Width + 12.0, track.Height + 12.0),
            track, parameter.Minimum, parameter.Maximum);
        DrawText(dc, valueText(parameter.Minimum),
            new Point(track.Left, card.Top + 59.0),
            9.1, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, valueText(parameter.Maximum),
            new Point(track.Right, card.Top + 59.0),
            9.1, muted, FontWeights.Normal);
    }

    private static string MasterPercent(double value) => $"{value * 100:0.#}%";
    private static string MasterPositivePercent(double value) => $"+{value * 100:0.#}%";
    private static string MasterNegativePercent(double value) => $"-{value * 100:0.#}%";
    private static string MasterScalar(double value) => $"{value:0.##}×";

    private void DrawMasterConditionalPenalty(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        var isLowHealth = Family == "MasterLowHealth";
        DrawMasterSectionTitle(dc,
            isLowHealth ? "LOW HEALTH PENALTY" : "RADIATION PENALTY", accent);
        var toggle = P(isLowHealth
            ? "advanced.lowHealthMechanics" : "advanced.radiationMechanics");
        DrawMasterBundleToggle(dc, toggle,
            isLowHealth ? "LOW HEALTH MECHANICS" : "RADIATION STAMINA PENALTY",
            text, muted, border, accent, panel);

        var source = P(isLowHealth
            ? "health.masterLowHealthPenalty"
            : "survival.radiationStaminaDrainPenalty");
        // Share the approved frameless, source-step-accurate rotary grammar
        // with all other knobs. The sign belongs to the player-facing
        // penalty display only; the stored native effect stays 0..1.
        const double knobHeight = 181.0;
        var knobWidth = Math.Min(204.0, Math.Max(170.0, ActualWidth - 34.0));
        DrawSourceKnob(dc, source,
            isLowHealth ? "HEALTH RECOVERY LOSS" : "ACTION STAMINA COST",
            new Rect((ActualWidth - knobWidth) / 2.0, 102.0, knobWidth, knobHeight),
            text, muted, border, accent, panel,
            percentageReadout: true, percentageSign: isLowHealth ? -1 : 1);
    }

    // Three independently writable source multipliers use one aligned,
    // compact instrument bank. Only actual native source tracks can be edited.
    // The 100% full-healing guide is separate from each difficulty reference.
    private void DrawMasterHealingLane(
        DrawingContext dc, ParameterViewModel? parameter, string label,
        Rect bank, int index, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        var rowTop = bank.Top + 11.0 + index * 49.0;
        if (parameter is null)
        {
            DrawText(dc, label + "  ·  SOURCE UNAVAILABLE",
                new Point(bank.Left + 16.0, rowTop + 1.0),
                10.1, muted, FontWeights.SemiBold);
            return;
        }

        var enabled = parameter.IsControlEnabled;
        var changed = enabled && parameter.IsValueModifiedFromReference();
        var disabledInk = MasterDisabledInk(text);
        var value = MasterPercent(parameter.CurrentNumber);
        var valueText = CreateText(value, 12.6,
            enabled ? text : disabledInk, FontWeights.Bold);
        if (changed)
        {
            foreach (System.Text.RegularExpressions.Match token in
                System.Text.RegularExpressions.Regex.Matches(value, @"\d+(?:\.\d+)?"))
            {
                valueText.SetForegroundBrush(accent, token.Index, token.Length);
                valueText.SetFontSize(13.8, token.Index, token.Length);
            }
        }
        var labelWidth = Math.Max(1.0,
            bank.Width - 46.0 - valueText.WidthIncludingTrailingWhitespace - 10.0);
        dc.DrawText(CreateText(label, 10.3, enabled ? text : disabledInk,
                FontWeights.Bold, labelWidth),
            new Point(bank.Left + 16.0, rowTop));
        dc.DrawText(valueText, new Point(
            bank.Right - 16.0 - valueText.WidthIncludingTrailingWhitespace,
            rowTop - 2.0));

        var track = new Rect(bank.Left + 18.0, rowTop + 26.0,
            Math.Max(1.0, bank.Width - 36.0), 10.0);
        var y = track.Top + track.Height / 2.0;
        var currentX = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, track, false);
        var referenceX = ValueToX(parameter.ReferenceNumber,
            parameter.Minimum, parameter.Maximum, track, false);

        dc.DrawLine(new Pen(soft, 3.2),
            new Point(track.Left, y), new Point(track.Right, y));
        if (enabled)
            dc.DrawLine(new Pen(CloneWithOpacity(accent, .72), 3.2),
                new Point(track.Left, y), new Point(currentX, y));
        IndustrialRulerChrome.DrawActiveRailGlint(dc, track.Left, currentX, y,
            accent, enabled);

        // Only draw a separate 100% guide when it is inside the range;
        // at the new native endpoint, the 100% label already explains the limit.
        if (parameter.Minimum < 1.0 && parameter.Maximum > 1.0)
        {
            var fullHealingX = ValueToX(1.0, parameter.Minimum,
                parameter.Maximum, track, false);
            if (Math.Abs(fullHealingX - referenceX) >= 2.0)
                dc.DrawLine(new Pen(CloneWithOpacity(muted, .55), 1.0)
                    { DashStyle = DashStyles.Dash },
                    new Point(fullHealingX, y - 7.0),
                    new Point(fullHealingX, y + 7.0));
        }
        dc.DrawLine(new Pen(muted, 1.8),
            new Point(referenceX, y - 8.0),
            new Point(referenceX, y + 8.0));
        dc.DrawEllipse(panel,
            new Pen(enabled ? accent : muted,
                enabled && IsSelected(parameter) ? 2.4 : 1.5),
            new Point(currentX, y), 6.0, 6.0);
        if (enabled)
            dc.DrawEllipse(accent, null, new Point(currentX, y), 2.5, 2.5);

        AddHorizontalTarget(parameter,
            new Rect(track.Left - 6.0, track.Top - 6.0,
                track.Width + 12.0, track.Height + 12.0),
            track, parameter.Minimum, parameter.Maximum);

        if (index < 2)
            IndustrialChrome.DrawEngravedSeparator(dc,
                bank.Left + 14.0, bank.Right - 14.0,
                rowTop + 43.0, muted);
    }

    // These modifiers are independent source ValueMultipliers, not HP previews.
    // Keep the universal parent toggle; avoid a dangling third card and
    // compare all three on one continuous native 0–100% horizontal axis.
    private void DrawMasterMedicalHealing(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        DrawMasterSectionTitle(dc, "CONSUMABLE EFFECT PENALTIES", accent);
        DrawMasterBundleToggle(dc, P("advanced.masterEffectModifierMechanics"),
            "HEALING ITEM EFFICIENCY REDUCTION",
            text, muted, border, accent, panel);

        var bankWidth = Math.Min(680.0, Math.Max(1.0, ActualWidth - 34.0));
        var bank = new Rect((ActualWidth - bankWidth) / 2.0,
            MasterMedicalBankTop, bankWidth, MasterMedicalBankHeight);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .78),
            new Pen(border, .9), bank, 4.0, 4.0);

        var channels = new (string Id, string Label)[]
        {
            ("health.masterBandageModifier", "BANDAGE HEALING"),
            ("health.masterMedkitModifier", "MEDKIT HEALING"),
            ("health.masterArmyMedkitModifier", "ARMY MEDKIT HEALING")
        };
        for (var i = 0; i < channels.Length; i++)
            DrawMasterHealingLane(dc, P(channels[i].Id), channels[i].Label,
                bank, i, text, muted, border, soft, accent, panel);

        // The shared axis is a neutral guide, not a fourth editable control.
        var first = P(channels[0].Id);
        var scaleMin = first?.Minimum ?? 0.0;
        var scaleMax = first?.Maximum ?? 1.0;
        var left = bank.Left + 18.0;
        var right = bank.Right - 18.0;
        var scaleTop = bank.Bottom - 19.0;
        DrawText(dc, MasterPercent(scaleMin),
            new Point(left, scaleTop), 9.0, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, MasterPercent(scaleMax),
            new Point(right, scaleTop), 9.0, muted, FontWeights.Normal);
        if (scaleMin < 1.0 && scaleMax > 1.0)
        {
            var centerX = left + (1.0 - scaleMin) / (scaleMax - scaleMin) *
                (right - left);
            DrawCenteredText(dc, "100%", new Point(centerX, scaleTop),
                9.0, muted, FontWeights.Normal);
        }
    }

    // Shared source-native vertical scale. A meter's own min/max/step,
    // reference marker, selected parameter and edit hit area are preserved.
    // This is an editable gauge, not an inferred rate/probability.
    private void DrawNativeGauge(
        DrawingContext dc, ParameterViewModel? parameter, string label,
        Func<double, string> format, Rect card, Brush text, Brush muted,
        Brush border, Brush accent, Brush panel)
    {
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, 0.60),
            new Pen(CloneWithOpacity(border, 0.85), 0.9), card, 4, 4);
        if (parameter is null)
            return;

        var enabled = parameter.IsControlEnabled;
        var modified = enabled && parameter.IsValueModifiedFromReference();
        var disabledInk = MasterDisabledInk(text);
        var center = card.Left + card.Width / 2.0;
        DrawMixerCentered(dc, label, new Point(center, card.Top + 9.0),
            Math.Max(30.0, card.Width - 10.0), 10.0,
            enabled ? text : disabledInk, FontWeights.Bold);
        DrawMixerCentered(dc, format(parameter.CurrentNumber),
            new Point(center, card.Top + 30.0),
            Math.Max(30.0, card.Width - 10.0), 12.1,
            !enabled ? disabledInk : modified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
        DrawMixerCentered(dc, format(parameter.Maximum),
            new Point(center, card.Top + 53.0),
            Math.Max(30.0, card.Width - 10.0), 8.7, muted, FontWeights.Normal);

        var plot = new Rect(center - 8.0, card.Top + 77.0, 16.0,
            Math.Max(18.0, card.Height - 112.0));
        var yNow = ValueToY(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, plot);
        var yBase = ValueToY(parameter.ReferenceNumber,
            parameter.Minimum, parameter.Maximum, plot);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(border, 0.26),
            new Pen(border, 0.8), plot, 3, 3);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(enabled ? accent : muted, 0.70),
            null, new Rect(plot.Left + 2, yNow, plot.Width - 4,
                Math.Max(0.0, plot.Bottom - yNow)), 2, 2);
        dc.DrawLine(new Pen(muted, 2.1),
            new Point(plot.Left - 9, yBase), new Point(plot.Right + 9, yBase));
        var hovered = _hoverTarget?.Kind == HitKind.Vertical
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        dc.DrawLine(new Pen(hovered ? Brushes.White : enabled ? accent : muted,
                hovered ? 3.2 : 2.4),
            new Point(plot.Left - 6, yNow), new Point(plot.Right + 6, yNow));
        DrawMixerCentered(dc, format(parameter.Minimum),
            new Point(center, card.Bottom - 24.0),
            Math.Max(30.0, card.Width - 10.0), 8.7, muted, FontWeights.Normal);
        AddVerticalTarget(parameter,
            new Rect(plot.Left - 18.0, plot.Top - 7.0,
                plot.Width + 36.0, plot.Height + 14.0),
            plot, parameter.Minimum, parameter.Maximum);
    }

    private void DrawSevereFatiguePenaltyBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        DrawMasterSectionTitle(dc, "SEVERE FATIGUE", accent);
        DrawMasterBundleToggle(dc, P("advanced.fatigueMechanics"),
            "SEVERE FATIGUE MECHANICS", text, muted, border, accent, panel);
        DrawText(dc, "PENALTY EQUALIZER", new Point(18, 102),
            10.6, muted, FontWeights.Bold);

        var sources = new (string Id, string Label, Func<double, string> Format)[]
        {
            ("survival.severeFatigueMaxStamina", "STAMINA LOSS", MasterNegativePercent),
            ("survival.severeFatigueCarryWeight", "CARRY LOSS", MasterNegativePercent),
            ("survival.severeFatigueRecoil", "RECOIL", MasterPositivePercent),
            ("survival.severeFatigueAimSway", "AIM SWAY", MasterPositivePercent),
            ("survival.severeFatigueDispersion", "SHOT SPREAD", MasterPositivePercent)
        };
        const double gap = 9.0;
        var width = Math.Min(780.0, ActualWidth - 34.0);
        var cellWidth = (width - 4.0 * gap) / 5.0;
        var x0 = (ActualWidth - width) / 2.0;
        for (var i = 0; i < sources.Length; i++)
        {
            var source = sources[i];
            DrawNativeGauge(dc, P(source.Id), source.Label, source.Format,
                new Rect(x0 + i * (cellWidth + gap), 125.0,
                    cellWidth, 236.0),
                text, muted, border, accent, panel);
        }
    }

    // CORE HEALTH — one large, source-bound HP-capacity ruler followed by
    // four independent recovery controls. No invented HP-per-second preview.
    // Max HP is a pool. Other sources control passive recovery, its wait,
    // and separate engine scalars; no item-healing, medkit or invented
    // low-health threshold is duplicated in this core module.
    private void DrawCoreHealthDashboard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "CORE HEALTH", "", text, muted, accent);
        var width = Math.Max(1.0, ActualWidth - 32.0);
        const double gap = 12.0;
        var half = (width - gap) / 2.0;

        // The two primary health parameters share one card layout.
        // Only their native units and number precision differ.
        var invulnerable = P("health.invulnerable");
        var godMode = invulnerable is { IsToggle: true, CurrentBoolean: true }
            && invulnerable.IsControlEnabled;
        var hpCard = new Rect(16.0, 51.0, half, 105.0);
        if (P("health.maxHP") is { } hp)
            DrawCoreResourceRuler(dc, hp, "MAX HP", "HP", hpCard,
                text, muted, border, accent, panel,
                lockedValue: godMode ? "9999 HP" : null);
        if (invulnerable is not null)
        {
            // INVULNERABLE sits under the MAX HP title. While ON, the MAX HP
            // ruler is greyed out and not draggable; its value stays saved.
            var box = new Rect(hpCard.Left + 15.0, hpCard.Top + 33.0,
                BooleanCheckboxChrome.Size, BooleanCheckboxChrome.Size);
            var enabled = invulnerable.IsControlEnabled;
            var hovered = enabled && _hoverTarget?.Kind == HitKind.Toggle
                && ReferenceEquals(_hoverTarget.Parameter, invulnerable);
            BooleanCheckboxChrome.Draw(dc, box, invulnerable.CurrentBoolean,
                enabled, hovered, panel, border, accent);
            var caption = CreateText("INVULNERABLE", 9.6,
                godMode ? accent : CloneWithOpacity(text, 0.82), FontWeights.Bold,
                Math.Max(1.0, hpCard.Width * 0.5));
            dc.DrawText(caption, new Point(box.Right + 7.0,
                box.Top + (box.Height - caption.Height) / 2.0));
            AddToggleTarget(invulnerable, new Rect(box.Left - 3.0, box.Top - 4.0,
                box.Width + 13.0 + caption.WidthIncludingTrailingWhitespace, box.Height + 8.0));
        }
        if (P("health.baseRegen") is { } passiveRecovery)
            DrawCoreResourceRuler(dc, passiveRecovery, "PASSIVE HP REGEN", "HP/s",
                new Rect(16.0 + half + gap, 51.0, half, 105.0),
                text, muted, border, accent, panel);

        DrawText(dc, "RECOVERY RESPONSE", new Point(19.0, 173.0),
            10.2, muted, FontWeights.Bold);
        var sources = new (string Id, string Label)[]
        {
            ("health.regenDelay", "REGEN DELAY"),
            ("health.regenerationScalar", "REGEN STRENGTH"),
            ("health.lowHealthRegen", "LOW-HP RECOVERY RATE")
        };
        var columns = ActualWidth >= 700.0 ? 3 : 2;
        var cardWidth = (width - (columns - 1) * gap) / columns;
        for (var i = 0; i < sources.Length; i++)
        {
            var row = i / columns;
            var column = i % columns;
            var onRow = Math.Min(columns, sources.Length - row * columns);
            var rowWidth = cardWidth * onRow + gap * (onRow - 1);
            var left = (ActualWidth - rowWidth) / 2.0;
            DrawHorizontalTrackCard(dc, P(sources[i].Id), sources[i].Label,
                new Rect(left + column * (cardWidth + gap),
                    193.0 + row * 83.0, cardWidth, 72.0),
                text, muted, border, accent, panel, hideBaseText: true,
                healthTypography: true);
        }
    }

    // Shared primary resource-ruler grammar for CORE HEALTH and CORE stamina.
    // Both use identical card geometry, typography, handles, native endpoints
    // and hit/ref mapping; only the source values and units differ.
    private void DrawCoreResourceRuler(
        DrawingContext dc, ParameterViewModel parameter, string label, string unit,
        Rect card, Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        string? lockedValue = null)
    {
        IndustrialChrome.DrawRecessedCard(dc, card, panel, border);

        // lockedValue: another control owns this value right now (INVULNERABLE
        // over MAX HP). The ruler is drawn greyed out and takes no input.
        var locked = lockedValue is not null;
        var active = parameter.IsControlEnabled && !locked;
        var modified = active && parameter.IsValueModifiedFromReference();
        var value = locked ? lockedValue! : unit switch
        {
            "HP" or "stamina" => $"{parameter.CurrentNumber:0} {unit}",
            "×" => $"{parameter.CurrentNumber:0.##}×",
            "pts/s" => $"{parameter.CurrentNumber:0.000} pts/s",
            "%" => $"{(Family == "OverweightThresholds" || parameter.CurrentNumber <= Epsilon ? "" : "+")}{parameter.CurrentNumber * 100.0:0.#}%",
            _ => FriendlyValue(parameter)
        };
        // Native 0.001-rate precision takes more room than HP/stamina, but uses
        // the same card, title/value positions, rail and modified-only gold.
        var valueSize = unit == "pts/s" ? 16.5
            : unit is "stamina" or "stamina/s" ? 16.0 : 19.0;
        var valueText = CreateText(value, valueSize, active ? text : muted,
            FontWeights.Bold, Math.Max(1.0, card.Width - 30.0));
        if (modified)
        {
            // Like Stamina Usage, only the edited numeric token turns gold;
            // HP, HP/s, stamina and stamina/s remain neutral; Base is not emphasized.
            foreach (System.Text.RegularExpressions.Match token in
                System.Text.RegularExpressions.Regex.Matches(
                    value, @"\d+(?:\.\d+)?"))
            {
                valueText.SetForegroundBrush(accent, token.Index, token.Length);
                valueText.SetFontSize(valueSize + 1.2, token.Index, token.Length);
            }
        }

        // Measure the live number first; reserve a real gap for the title
        // instead of letting two independent text draws collide when narrow.
        var titleWidth = Math.Max(1.0,
            card.Width - 30.0 - valueText.WidthIncludingTrailingWhitespace - 10.0);
        dc.DrawText(CreateText(label, 12.0, text, FontWeights.Bold, titleWidth),
            new Point(card.Left + 15.0, card.Top + 12.0));
        dc.DrawText(valueText,
            new Point(card.Right - 15.0 - valueText.WidthIncludingTrailingWhitespace,
                card.Top + 6.0));

        var track = new Rect(card.Left + 18.0, card.Top + 58.0,
            Math.Max(1.0, card.Width - 36.0), 14.0);
        var y = track.Top + track.Height / 2.0;
        var currentX = ValueToX(parameter.CurrentNumber, parameter.Minimum,
            parameter.Maximum, track, reverse: false);
        var referenceX = ValueToX(parameter.ReferenceNumber, parameter.Minimum,
            parameter.Maximum, track, reverse: false);
        var hovered = active && ReferenceEquals(_hoverTarget?.Parameter, parameter);

        dc.DrawLine(new Pen(border, 5.0),
            new Point(track.Left, y), new Point(track.Right, y));
        if (active)
            dc.DrawLine(new Pen(CloneWithOpacity(accent, 0.72), 5.0),
                new Point(track.Left, y), new Point(currentX, y));
        IndustrialRulerChrome.DrawActiveRailGlint(dc, track.Left, currentX, y, accent, active);
        IndustrialRulerChrome.DrawNativeTicks(dc, track,
            parameter.Minimum, parameter.Maximum, parameter.TickFrequency, muted);
        // Fatigue Relief keeps the universal gold/neutral ruler; colored
        // underlines are reserved for the drink duration effect markers.
        dc.DrawLine(new Pen(muted, 1.8),
            new Point(referenceX, y - 10.0),
            new Point(referenceX, y + 10.0));
        dc.DrawEllipse(panel, new Pen(active ? accent : muted,
                hovered || IsSelected(parameter) ? 2.6 : 1.8),
            new Point(currentX, y), 7.0, 7.0);
        if (active)
            dc.DrawEllipse(accent, null, new Point(currentX, y), 2.5, 2.5);

        if (!locked)
            AddHorizontalTarget(parameter,
                new Rect(track.Left - 7.0, track.Top - 9.0,
                    track.Width + 14.0, track.Height + 18.0),
                track, parameter.Minimum, parameter.Maximum);

        // The shared ruler must render endpoints in the same player-facing
        // units as its current readout, never the underlying 0.2 fraction.
        var minValue = unit is "HP" or "stamina"
            ? $"{parameter.Minimum:0}" : FormatCompact(parameter.Minimum);
        var maxValue = unit is "HP" or "stamina"
            ? $"{parameter.Maximum:0}" : FormatCompact(parameter.Maximum);
        var leftBound = unit switch
        {
            "×" => $"{minValue}×",
            "pts/s" => $"{parameter.Minimum:0.000} pts/s",
            "%" => $"{parameter.Minimum * 100.0:0.#}%",
            _ => $"{minValue} {unit}"
        };
        var rightBound = unit switch
        {
            "×" => $"{maxValue}×",
            "pts/s" => $"{parameter.Maximum:0.000} pts/s",
            "%" => $"{parameter.Maximum * 100.0:0.#}%",
            _ => $"{maxValue} {unit}"
        };
        DrawText(dc, leftBound,
            new Point(track.Left, card.Bottom - 20.0),
            10.4, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, rightBound,
            new Point(track.Right, card.Bottom - 20.0),
            10.4, muted, FontWeights.Normal);
    }

    // Native-source knob trio. Each dial owns one real CFG parameter, with
    // original range/step and selected-difficulty reference marker. The arc
    // represents its source value, never simulated damage or jam probability.
    private const double WeaponKnobStartAngle = 135.0;
    private const double WeaponKnobSweepAngle = 270.0;
    private const double WeaponKnobRadius = 47.0;

    private void DrawYourWeaponsKnobs(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "YOUR WEAPONS", "", text, muted, accent);

        var channels = new (string Id, string Label)[]
        {
            ("combat.playerWeaponDamage", "WEAPON DAMAGE"),
            ("combat.playerHeadshotMultiplier", "HEADSHOT DAMAGE"),
            ("combat.weaponJamming", "JAM RATE")
        };
        const double gap = 12.0;
        const double margin = 18.0;
        const double cardTop = 49.0;
        const double cardHeight = 181.0;
        var groupWidth = Math.Min(620.0, ActualWidth);
        var groupLeft = (ActualWidth - groupWidth) / 2.0;
        var cellWidth = (groupWidth - 2.0 * margin - 2.0 * gap) / 3.0;
        for (var i = 0; i < channels.Length; i++)
        {
            var card = new Rect(groupLeft + margin + i * (cellWidth + gap),
                cardTop, cellWidth, cardHeight);
            DrawSourceKnob(dc, P(channels[i].Id), channels[i].Label, card,
                text, muted, border, accent, panel,
                prominent: channels[i].Id == "combat.playerHeadshotMultiplier");
        }

        // HOLD BREATH: second row of the same knob cells (scoped weapons).
        const double breathTop = cardTop + cardHeight + 26.0;
        DrawText(dc, "HOLD BREATH", new Point(groupLeft + margin + 3.0, breathTop - 20.0),
            10.2, muted, FontWeights.Bold);
        Func<double, string> seconds = v => v.ToString("0.#", CultureInfo.InvariantCulture) + " s";
        var breath = new (string Id, string Label, Func<double, string>? Format)[]
        {
            ("combat.holdBreathDuration", "HOLD TIME", seconds),
            ("combat.holdBreathRecovery", "RECOVERY", seconds),
            ("combat.holdBreathAfterSway", "OUT-OF-BREATH SWAY", null)
        };
        for (var i = 0; i < breath.Length; i++)
        {
            var card = new Rect(groupLeft + margin + i * (cellWidth + gap),
                breathTop, cellWidth, cardHeight);
            DrawSourceKnob(dc, P(breath[i].Id), breath[i].Label, card,
                text, muted, border, accent, panel,
                valueFormatter: breath[i].Format);
        }
    }

    private void DrawSourceKnob(
        DrawingContext dc, ParameterViewModel? parameter, string label, Rect card,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        bool percentageReadout = false, bool rateReadout = false,
        int percentageSign = 0, bool rawReadout = false,
        string? nativeUnit = null, bool prominent = false,
        bool positivePrefix = true, string? secondaryReadout = null,
        bool inlineNativeUnit = false, bool secondaryModified = false,
        Brush? dialAccent = null, double dialScale = 1.0,
        double? visualMaximum = null, Func<double, string>? valueFormatter = null,
        bool compactLayout = false)
    {
        // All larger hero dials (Headshot, Starvation HP and Radiation HP)
        // raise ONLY the caption by 9 DIP to restore the ordinary knob's
        // title-to-top-tick clearance. Keep the dial/gesture geometry intact.
        var titleY = card.Top + (compactLayout ? 2.0 : prominent ? 10.0 : 19.0);
        DrawCenteredText(dc, label, new Point(card.Left + card.Width / 2, titleY),
            KnobTypography.CaptionSize,
            parameter?.IsControlEnabled == true ? text : muted, FontWeights.Bold);
        if (parameter is null)
            return;

        var center = new Point(card.Left + card.Width / 2,
            card.Top + (compactLayout ? 61.0 : 97.0));
        var radius = Math.Min(WeaponKnobRadius * (prominent ? 1.18 : 1.0) * dialScale,
            (card.Width - 24.0) / 2.0);
        var dialMaximum = visualMaximum ?? parameter.Maximum;
        var range = Math.Max(Epsilon, dialMaximum - parameter.Minimum);
        var position = Math.Clamp((parameter.CurrentNumber - parameter.Minimum) / range, 0.0, 1.0);
        var reference = Math.Clamp((parameter.ReferenceNumber - parameter.Minimum) / range, 0.0, 1.0);
        var hovered = _hoverTarget?.Kind == HitKind.Knob
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        var active = parameter.IsControlEnabled;
        var dialInk = dialAccent ?? accent;
        var face = CloneWithOpacity(panel, .96);

        // Industrial dial face and a 270-degree graduated rail, leaving the
        // bottom quadrant open so the limits never fight the center readout.
        // Keep the quiet face fill but no concentric interior rings:
        // the outer 270-degree source arc, pointer and native ticks carry the shape.
        dc.DrawEllipse(face, null, center, radius - 10, radius - 10);
        DrawKnobArc(dc, center, radius, WeaponKnobStartAngle, WeaponKnobSweepAngle,
            new Pen(CloneWithOpacity(border, .95), prominent ? 7.0 : 6.0));
        // The ticks must follow the SAME native min + N * TickFrequency
        // grid used by Snap(), not an arbitrary 10-way visual division.
        // A dense 0.01x source has 251 reachable values on a ~220-DIP arc:
        // draw only a legible 1/2/5/10/... subset of real steps, never
        // implied intermediate positions. Wheel, drag and keyboard retain
        // the complete native editing precision independently of tick density.
        var nativeStep = Math.Max(Epsilon, parameter.TickFrequency);
        var nativeIntervals = (int)Math.Floor(range / nativeStep + 0.000001);
        var pixelsPerStep = radius * WeaponKnobSweepAngle * Math.PI / 180.0
            / Math.Max(1.0, range / nativeStep);
        var tickStride = KnobVisibleStepStride(pixelsPerStep);
        var majorStride = tickStride * (tickStride == 1 ? 4 : 5);

        void DrawStepTick(double value, bool major)
        {
            var ratio = Math.Clamp((value - parameter.Minimum) / range, 0.0, 1.0);
            var angle = WeaponKnobStartAngle + ratio * WeaponKnobSweepAngle;
            dc.DrawLine(new Pen(CloneWithOpacity(muted, major ? .75 : .40),
                    major ? 1.6 : 1.0),
                KnobPoint(center, radius + 5.0, angle),
                KnobPoint(center, radius + (major ? 11.0 : 9.0), angle));
        }

        for (var tickIndex = 0; tickIndex <= nativeIntervals; tickIndex += tickStride)
        {
            var value = parameter.Minimum + tickIndex * nativeStep;
            DrawStepTick(value, tickIndex == 0
                || tickIndex % majorStride == 0
                || Math.Abs(value - dialMaximum) <= Epsilon);
        }

        // Last native step and the hard upper bound remain visible even if
        // they don't land on a decimated tick. Never invent an off-grid step.
        if (nativeIntervals % tickStride != 0)
            DrawStepTick(parameter.Minimum + nativeIntervals * nativeStep, true);
        if (dialMaximum - (parameter.Minimum + nativeIntervals * nativeStep) > Epsilon)
            DrawStepTick(dialMaximum, true);

        // Paint the source arc before the muted Base tick so the reference
        // remains visible even where the gold current arc passes across it.
        if (position > Epsilon)
            DrawKnobArc(dc, center, radius, WeaponKnobStartAngle,
                position * WeaponKnobSweepAngle,
                new Pen(CloneWithOpacity(active ? dialInk : muted, active ? .94 : .35),
                    prominent ? 7.0 : 6.0));
        var baselineAngle = WeaponKnobStartAngle + WeaponKnobSweepAngle * reference;
        dc.DrawLine(new Pen(muted, 2.4),
            KnobPoint(center, radius - 7, baselineAngle),
            KnobPoint(center, radius + 6, baselineAngle));

        var angleNow = WeaponKnobStartAngle + position * WeaponKnobSweepAngle;
        if (hovered)
            dc.DrawEllipse(CloneWithOpacity(dialInk, .13), null,
                center, radius - 11, radius - 11);
        dc.DrawLine(new Pen(hovered ? Brushes.White : active ? dialInk : muted,
                hovered ? 3.0 : 2.4),
            KnobPoint(center, radius - 8, angleNow),
            KnobPoint(center, radius + 3, angleNow));
        // A tiny mechanical pointer rivet follows the current source position.
        // Base stays represented solely by its original muted tick.
        dc.DrawEllipse(active ? CloneWithOpacity(dialInk, .82) : CloneWithOpacity(muted, .35),
            null, KnobPoint(center, radius + 2.0, angleNow), 1.7, 1.7);

        var modified = active && parameter.IsValueModifiedFromReference();
        string Percent(double value) =>
            $"{(percentageSign > 0 ? "+" : percentageSign < 0 ? "−" : "")}{value * 100.0:0.#}%";
        // Source-native rates and medicine amounts display the actual stat
        // value plus its physical/gameplay unit, never a fictitious 1x scalar.
        // A two-line center keeps both readable inside the compact dial.
        var currentLabel = valueFormatter is not null ? valueFormatter(parameter.CurrentNumber)
            : rateReadout ? $"{parameter.CurrentNumber:0.00}"
            : percentageReadout ? Percent(parameter.CurrentNumber)
            : rawReadout
                ? $"{(positivePrefix && nativeUnit is not null && parameter.CurrentNumber > Epsilon ? "+" : "")}{parameter.CurrentNumber:0.#}"
                : $"{parameter.CurrentNumber:0.##}×";
        // WPF draws at the text's top edge: center every source-backed dial
        // readout, including single-line multiplier/percentage and signed
        // percentage values. Two-line amount/unit or rate/unit pairs share
        // the same centered positions without per-family call-site offsets.
        var currentTop = center.Y - (rateReadout || nativeUnit is not null || secondaryReadout is not null ? 15.0 : 8.0);
        if (percentageSign != 0)
        {
            // In the two Master signed-percentage dials, only the editable
            // numeric token becomes gold; +/- and % remain neutral.
            var formatted = CreateText(currentLabel, 15.0,
                !active ? muted : modified ? ReadoutInk.Numbers(accent, text) : text,
                FontWeights.Bold, card.Width - 12.0);
            dc.DrawText(formatted, new Point(
                center.X - formatted.WidthIncludingTrailingWhitespace / 2.0,
                currentTop));
        }
        else if (inlineNativeUnit && nativeUnit is not null)
        {
            // Hercules: one centered value line; only the editable number turns gold.
            var combined = CreateText($"{currentLabel} {nativeUnit}",
                prominent ? 17.0 : 15.0,
                !active ? muted : modified ? ReadoutInk.Numbers(accent, text) : text,
                FontWeights.Bold, card.Width - 12.0);
            dc.DrawText(combined, new Point(
                center.X - combined.WidthIncludingTrailingWhitespace / 2.0, currentTop));
        }
        else if (percentageReadout)
        {
            // Percentage units remain neutral like other source-native controls:
            // only a modified numeric token becomes gold.
            var rendered = CreateText(currentLabel,
                prominent ? 17.0 : 15.0,
                !active ? muted : modified ? ReadoutInk.Numbers(accent, text) : text,
                FontWeights.Bold, card.Width - 12.0);
            dc.DrawText(rendered, new Point(
                center.X - rendered.WidthIncludingTrailingWhitespace / 2.0, currentTop));
        }
        else
        {
            DrawCenteredText(dc, currentLabel, new Point(center.X, currentTop),
                prominent ? 17.0 : 15.0,
                active ? modified ? ReadoutInk.Numbers(accent, text) : text : muted, FontWeights.Bold);
        }
        if (secondaryReadout is not null)
            DrawKnobSecondaryReadout(dc, secondaryReadout,
                new Point(center.X, center.Y + 7.0),
                Math.Max(1.0, card.Width - 12.0),
                muted, accent, active && secondaryModified);
        if (rateReadout)
            DrawCenteredText(dc, "PER SECOND",
                new Point(center.X, center.Y + 5.0),
                9.0, muted, FontWeights.SemiBold);
        else if (nativeUnit is not null && !inlineNativeUnit)
            DrawCenteredText(dc, nativeUnit,
                new Point(center.X, center.Y + 5.0),
                8.3, muted, FontWeights.SemiBold);
        DrawCenteredText(dc,
            valueFormatter is not null ? valueFormatter(parameter.Minimum)
                : rateReadout ? $"{parameter.Minimum:0.00}"
                : percentageReadout ? Percent(parameter.Minimum)
                : rawReadout ? $"{parameter.Minimum:0.#}"
                : $"{parameter.Minimum:0.##}×",
            new Point(center.X - radius * .80,
                card.Bottom - (compactLayout ? 15.0 : KnobTypography.EndpointInsetFromBottom)),
            KnobTypography.EndpointSize, Brushes.White, FontWeights.SemiBold);
        DrawCenteredText(dc,
            valueFormatter is not null ? valueFormatter(dialMaximum)
                : rateReadout ? $"{parameter.Maximum:0.00}"
                : percentageReadout ? Percent(dialMaximum)
                : rawReadout ? $"{dialMaximum:0.#}"
                : $"{dialMaximum:0.##}×",
            new Point(center.X + radius * .80,
                card.Bottom - (compactLayout ? 15.0 : KnobTypography.EndpointInsetFromBottom)),
            KnobTypography.EndpointSize, Brushes.White, FontWeights.SemiBold);

        if (!active)
            return;

        var hit = new Rect(center.X - radius - 5, center.Y - radius - 5,
            2.0 * (radius + 5), 2.0 * (radius + 5));
        _hitTargets.Add(new HitTarget(parameter, hit, hit, HitKind.Knob,
            parameter.Minimum, dialMaximum, false));
    }

    // Readability-only decimation of the physical marks: all rendered ticks
    // still correspond to an integer number of source-native steps.
    // For example: 0..3 in 0.25x -> stride 1 (13 marks);
    // 0..2.5 in 0.01x -> stride 10 (0.10x marks, 0.01x input).
    private static int KnobVisibleStepStride(double pixelsPerStep)
    {
        const double minimumTickSpacing = 6.5;
        var required = minimumTickSpacing / Math.Max(Epsilon, pixelsPerStep);
        var scale = 1;
        while (scale < 100000 && required > 10.0 * scale)
            scale *= 10;
        if (required <= scale)
            return scale;
        if (required <= scale * 2)
            return scale * 2;
        if (required <= scale * 5)
            return scale * 5;
        return scale * 10;
    }

    private static Point KnobPoint(Point center, double radius, double degrees)
    {
        var radians = degrees * Math.PI / 180.0;
        return new Point(center.X + radius * Math.Cos(radians),
            center.Y + radius * Math.Sin(radians));
    }

    private static void DrawKnobArc(
        DrawingContext dc, Point center, double radius, double startAngle,
        double sweep, Pen pen)
    {
        if (sweep <= Epsilon)
            return;

        var figure = new PathFigure
        {
            StartPoint = KnobPoint(center, radius, startAngle),
            IsClosed = false,
            IsFilled = false
        };
        figure.Segments.Add(new ArcSegment(
            KnobPoint(center, radius, startAngle + sweep),
            new Size(radius, radius), 0.0,
            sweep > 180.0, SweepDirection.Clockwise, true));
        dc.DrawGeometry(null, pen, new PathGeometry(new[] { figure }));
    }

    // Two independently editable native CFG axes plus a separate explosion-damage control.
    // The crosshair is a visual pairing, not an effective DPS, TTK or hit-rate model.
    private static void DrawHumanAxisHandle(
        DrawingContext dc, Point center, Brush accent, Brush panel, bool hovered, bool selected)
    {
        // The X, Y and joint handles intentionally share one visual language.
        // Draw the halo outside the ring so the current value remains legible.
        ControlHoverGlow.Draw(dc, center,
            Application.Current?.TryFindResource("AccentBrush") as Brush ?? accent,
            hovered);
        dc.DrawEllipse(panel, new Pen(accent, hovered || selected ? 3.0 : 1.8),
            center, 7.0, 7.0);
        dc.DrawEllipse(accent, null, center, 2.6, 2.6);
    }

    private void DrawHumanCombatProfile(
        DrawingContext dc,
        Brush text,
        Brush muted,
        Brush border,
        Brush soft,
        Brush accent,
        Brush panel)
    {
        DrawHeader(dc, "HUMAN ENEMY COMBAT", "", text, muted, accent);

        var health = P("combat.npcHealth");
        var damage = P("combat.npcWeaponDamage");
        var explosion = P("combat.explosionDamage");
        if (health is null || damage is null || explosion is null)
        {
            DrawCenteredText(dc, "Human combat data unavailable.",
                new Point(ActualWidth / 2.0, 165.0), 10.0, muted, FontWeights.SemiBold);
            return;
        }

        // Human HP and gun damage stay independent on the two-axis plot.
        // Explosion damage retains its compact, independent source knob.
        var wide = HumanCombatWide(ActualWidth);
        const double profileWidth = 300.0;
        var bankWidth = Math.Min(802.0, Math.Max(1.0, ActualWidth - 26.0));
        var bankLeft = (ActualWidth - bankWidth) / 2.0;
        var profileLeft = wide ? bankLeft : (ActualWidth - profileWidth) / 2.0;

        DrawHumanCombatReadout(dc, health, "HEALTH",
            profileLeft + profileWidth * .25, text, muted, accent);
        DrawHumanCombatReadout(dc, damage, "GUN DAMAGE",
            profileLeft + profileWidth * .75, text, muted, accent);

        const double plotSide = 191.0;
        var plot = new Rect(profileLeft + (profileWidth - plotSide) / 2.0 + 9.0,
            118.0, plotSide, plotSide);
        DrawCenteredText(dc, "BALANCE EDITOR",
            new Point(profileLeft + profileWidth / 2.0, 102.0),
            9.7, muted, FontWeights.SemiBold);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), plot, 4.0, 4.0);

        // Keep axis names and real source ticks. The profile readouts explain
        // the current values, not another editable setting.
        DrawCenteredText(dc, "ENEMY HP",
            new Point(plot.Left + plot.Width / 2.0, plot.Bottom + 29.0),
            10.0, text, FontWeights.SemiBold);
        var axisX = plot.Left - 61.0;
        var axisY = plot.Top + plot.Height / 2.0;
        var yAxisLabel = CreateText("ENEMY GUN DAMAGE",
            9.7, text, FontWeights.SemiBold);
        dc.PushTransform(new RotateTransform(-90.0, axisX, axisY));
        dc.DrawText(yAxisLabel, new Point(
            axisX - yAxisLabel.WidthIncludingTrailingWhitespace / 2.0,
            axisY - yAxisLabel.Height / 2.0));
        dc.Pop();

        for (var tick = 0; tick <= 4; tick++)
        {
            var healthTick = health.Minimum + (health.Maximum - health.Minimum) * tick / 4.0;
            var damageTick = damage.Minimum + (damage.Maximum - damage.Minimum) * tick / 4.0;
            var gridX = ValueToX(healthTick, health.Minimum, health.Maximum, plot, reverse: false);
            var gridY = ValueToY(damageTick, damage.Minimum, damage.Maximum, plot);
            var gridPen = new Pen(CloneWithOpacity(soft, 0.5), 1.0) { DashStyle = DashStyles.Dot };
            dc.DrawLine(gridPen, new Point(gridX, plot.Top), new Point(gridX, plot.Bottom));
            dc.DrawLine(gridPen, new Point(plot.Left, gridY), new Point(plot.Right, gridY));

            if (tick is 0 or 2 or 4)
            {
                DrawCenteredText(dc, $"{healthTick:0.##}×",
                    new Point(gridX, plot.Bottom + 13.0), 9.3, muted, FontWeights.Normal);
                DrawRightAlignedText(dc, $"{damageTick:0.##}×",
                    new Point(plot.Left - 13.0, gridY - 7.0), 9.3, muted, FontWeights.Normal);
            }
        }

        var baseHealthX = ValueToX(health.ReferenceNumber, health.Minimum, health.Maximum, plot, reverse: false);
        var baseDamageY = ValueToY(damage.ReferenceNumber, damage.Minimum, damage.Maximum, plot);
        var healthX = ValueToX(health.CurrentNumber, health.Minimum, health.Maximum, plot, reverse: false);
        var damageY = ValueToY(damage.CurrentNumber, damage.Minimum, damage.Maximum, plot);
        var basePen = new Pen(CloneWithOpacity(muted, 0.65), 1.2) { DashStyle = DashStyles.Dash };
        dc.DrawLine(basePen, new Point(baseHealthX, plot.Top), new Point(baseHealthX, plot.Bottom));
        dc.DrawLine(basePen, new Point(plot.Left, baseDamageY), new Point(plot.Right, baseDamageY));
        dc.DrawEllipse(panel, new Pen(muted, 1.7),
            new Point(baseHealthX, baseDamageY), 6.0, 6.0);

        var currentPen = new Pen(CloneWithOpacity(accent, 0.65), 1.2) { DashStyle = DashStyles.Dot };
        dc.DrawLine(currentPen, new Point(healthX, plot.Top), new Point(healthX, plot.Bottom));
        dc.DrawLine(currentPen, new Point(plot.Left, damageY), new Point(plot.Right, damageY));
        DrawHumanAxisHandle(dc, new Point(healthX, damageY), accent, panel,
            _hoverTarget?.Kind == HitKind.HumanJoint,
            _selectedHitKind == HitKind.HumanJoint);

        // Axis handles modify their own source; the joint ring modifies both.
        // Empty chart space stays noninteractive.
        var healthHandle = new Point(healthX, plot.Bottom + 10.0);
        DrawHumanAxisHandle(dc, healthHandle, accent, panel,
            _hoverTarget?.Kind == HitKind.Horizontal && ReferenceEquals(_hoverTarget.Parameter, health),
            IsSelected(health) && _selectedHitKind == HitKind.Horizontal);
        AddHorizontalTarget(health, new Rect(healthX - 17.0, plot.Bottom + 1.0, 34.0, 22.0),
            plot, health.Minimum, health.Maximum);

        var damageHandle = new Point(plot.Left - 11.0, damageY);
        DrawHumanAxisHandle(dc, damageHandle, accent, panel,
            _hoverTarget?.Kind == HitKind.Vertical && ReferenceEquals(_hoverTarget.Parameter, damage),
            IsSelected(damage) && _selectedHitKind == HitKind.Vertical);
        AddVerticalTarget(damage, new Rect(plot.Left - 28.0, damageY - 14.0, 27.0, 28.0),
            plot, damage.Minimum, damage.Maximum);

        if (health.IsControlEnabled && damage.IsControlEnabled)
            _hitTargets.Add(new HitTarget(health,
                new Rect(healthX - 18.0, damageY - 18.0, 36.0, 36.0),
                plot, HitKind.HumanJoint, health.Minimum, health.Maximum, false));

        // The only remaining secondary source: explosion damage.
        var knobBankLeft = wide ? profileLeft + profileWidth + 18.0 : bankLeft;
        var knobBankWidth = wide ? bankLeft + bankWidth - knobBankLeft : bankWidth;
        var knobWidth = Math.Min(170.0, knobBankWidth);
        var knobTop = wide ? 94.0 : 389.0;
        DrawSourceKnob(dc, explosion, "EXPLOSION DAMAGE",
            new Rect(knobBankLeft + (knobBankWidth - knobWidth) / 2.0,
                knobTop, knobWidth, 181.0),
            text, muted, border, accent, panel);
    }

    private static bool HumanCombatWide(double width) => width >= 790.0;

    // Match the responsive knob placement exactly: wide is a paired console,
    // narrow places the explosion knob BELOW the axis-labeled profile.
    private static double HumanCombatBoardHeight(double width)
        => HumanCombatWide(width) ? 366.0 : 589.0;

    private void DrawHumanCombatReadout(
        DrawingContext dc, ParameterViewModel parameter, string label,
        double centerX, Brush text, Brush muted, Brush accent)
    {
        DrawCenteredText(dc, label, new Point(centerX, 68.0),
            9.3, muted, FontWeights.Bold);
        var value = $"{parameter.CurrentNumber:0.##}×";
        var active = parameter.IsControlEnabled;
        var formatted = CreateText(value, 16.0, active ? text : muted,
            FontWeights.Bold);
        // Per-value modification grammar: highlight only digits, not the unit.
        if (active && parameter.IsValueModifiedFromReference())
            ReadoutInk.Mark(formatted, accent, 0, value.Length - 1, 16.0);
        dc.DrawText(formatted, new Point(
            centerX - formatted.WidthIncludingTrailingWhitespace / 2.0, 83.0));
    }

    private void DrawEquipmentWearBalance(
        DrawingContext dc, Brush text, Brush muted, Brush border, Brush soft,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "GEAR WEAR", "", text, muted, accent);
        var channels = new (string Id, string Label)[]
        {
            ("equipment.armorDurability", "ARMOR DURABILITY"),
            ("equipment.weaponWearPerShot", "WEAR PER SHOT"),
            ("equipment.weaponBaseDurability", "WEAPON BASE DURABILITY")
        };
        const double gap = 12.0;
        var knobWidth = Math.Min(194.0, Math.Max(1.0, (ActualWidth - 26.0 - 2.0 * gap) / 3.0));
        var left = (ActualWidth - (3.0 * knobWidth + 2.0 * gap)) / 2.0;
        for (var i = 0; i < channels.Length; i++)
            DrawSourceKnob(dc, P(channels[i].Id), channels[i].Label,
                new Rect(left + i * (knobWidth + gap), 49.0, knobWidth, 181.0),
                text, muted, border, accent, panel);
    }

    private void DrawRepairCurve(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "REPAIR PRICE BY REPUTATION", "", text, muted, accent);
        var channels = new (string Id, string Label)[]
        {
            ("economy.repairFriend", "FRIENDLY"),
            ("economy.repairNeutral", "NEUTRAL"),
            ("economy.repairDisaffection", "DISLIKED"),
            ("economy.repairEnemy", "HOSTILE")
        };
        var bank = new Rect((ActualWidth - Math.Min(720.0, ActualWidth - 34.0)) / 2.0,
            Math.Max(52.0, (ActualHeight - 259.0) / 2.0),
            Math.Min(720.0, ActualWidth - 34.0), 259.0);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, 0.65),
            new Pen(border, 0.9), bank, 4, 4);
        var plot = new Rect(bank.Left + 56, bank.Top + 20,
            bank.Width - 84, 157.0);
        const double sharedTop = 3.0;
        for (var tick = 0; tick <= 3; tick++)
        {
            var y = ValueToY(tick, 0.0, sharedTop, plot);
            dc.DrawLine(new Pen(CloneWithOpacity(muted, tick == 0 ? .5 : .23), 0.9)
                { DashStyle = DashStyles.Dot },
                new Point(plot.Left, y), new Point(plot.Right, y));
            DrawRightAlignedText(dc, $"{tick}×",
                new Point(plot.Left - 11, y - 7.0),
                9.3, muted, FontWeights.SemiBold);
        }

        var currentPoints = new List<Point>();
        var basePoints = new List<Point>();
        for (var i = 0; i < channels.Length; i++)
        {
            var parameter = P(channels[i].Id);
            if (parameter is null)
                return;
            var x = plot.Left + (i + 0.5) * plot.Width / channels.Length;
            var y = ValueToY(parameter.CurrentNumber, 0, sharedTop, plot);
            var referenceY = ValueToY(parameter.ReferenceNumber, 0, sharedTop, plot);
            currentPoints.Add(new Point(x, y));
            basePoints.Add(new Point(x, referenceY));
            // Shared 0–3x ruler describes *display position*, not the
            // per-source upper edit limit (Friendly/Neutral/Disliked cap at 2).
            var sourceCeiling = ValueToY(parameter.Maximum, 0, sharedTop, plot);
            dc.DrawLine(new Pen(CloneWithOpacity(muted, .65), 2.0),
                new Point(x - 7, sourceCeiling), new Point(x + 7, sourceCeiling));
            DrawMixerCentered(dc, channels[i].Label,
                new Point(x, plot.Bottom + 13.0),
                plot.Width / 4.0 - 10.0, 9.7, text, FontWeights.Bold);
            DrawMixerCentered(dc, $"{parameter.CurrentNumber:0.##}×",
                new Point(x, plot.Bottom + 37.0),
                plot.Width / 4.0 - 10.0,
                11.1,
                parameter.IsValueModifiedFromReference() ? ReadoutInk.Numbers(accent, text) : text,
                FontWeights.Bold);
            // Actual repair-price layers multiply: Base Repair times this
            // reputation factor; show the combined factor but edit only the
            // plotted reputation source. Difficulty layer remains independent;
            // this is not a final coupon bill.
            var baseRepair = Linked("economy.repairCostBase")?.CurrentNumber ?? 0.7;
            DrawDerivedCentered(dc, $"{baseRepair * parameter.CurrentNumber:0.##}×",
                new Point(x, plot.Bottom + 57.0),
                plot.Width / 4.0 - 10.0, 9.4, muted, accent, FontWeights.SemiBold);
        }

        var basePen = new Pen(CloneWithOpacity(muted, .70), 1.3)
            { DashStyle = DashStyles.Dash };
        var currentPen = new Pen(CloneWithOpacity(accent, .90), 2.7);
        for (var i = 1; i < currentPoints.Count; i++)
        {
            dc.DrawLine(basePen, basePoints[i - 1], basePoints[i]);
            dc.DrawLine(currentPen, currentPoints[i - 1], currentPoints[i]);
        }
        for (var i = 0; i < currentPoints.Count; i++)
        {
            var parameter = P(channels[i].Id)!;
            var pt = currentPoints[i];
            dc.DrawEllipse(panel, new Pen(muted, 1.4), basePoints[i], 4.0, 4.0);
            var hover = _hoverTarget?.Kind == HitKind.Vertical
                && ReferenceEquals(_hoverTarget.Parameter, parameter);
            dc.DrawEllipse(panel, new Pen(hover ? Brushes.White : accent,
                hover ? 2.9 : 2.1), pt, hover ? 7.5 : 6.5, hover ? 7.5 : 6.5);
            dc.DrawEllipse(accent, null, pt, 2.5, 2.5);
            AddVerticalTarget(parameter,
                new Rect(pt.X - 25.0, plot.Top - 4.0, 50.0, plot.Height + 8.0),
                new Rect(pt.X - 1.0, plot.Top, 2.0, plot.Height), 0.0, sharedTop);
        }
    }

    // Colored underlines are reserved for native WATER / ENERGY DRINK
    // timed stamina effects. Fatigue relief, alcohol, medicine, instant
    // stamina gain and generic stamina controls keep standard gold rails.
    private static readonly Brush WaterEffectLineBrush =
        new SolidColorBrush(Color.FromRgb(91, 173, 98));
    // Two game-inspired blues distinguish Energy Drink's independently
    // editable stamina-cost effects in both timeline and compact sliders.
    // Full (100%) cost cut is brighter; partial (30%) is deeper blue.
    private static readonly Brush EnergyDrinkEffectLineBrush =
        new SolidColorBrush(Color.FromRgb(92, 186, 243));
    private static readonly Brush EnergyDrinkPartialCostLineBrush =
        new SolidColorBrush(Color.FromRgb(58, 111, 180));
    // The Water 30-second cost-cut duration and its separate magnitude knob
    // share the warm UI accent yellow (#F0C419), unlike the green 5s bonus.
    private static readonly Brush WaterCostCutLineBrush =
        new SolidColorBrush(Color.FromRgb(240, 196, 25));

    private static Brush? DrinkEffectLineBrush(string sourceId) => sourceId switch
    {
        "survival.waterRegenDuration" or "survival.waterStaminaEffectStrength"
            => WaterEffectLineBrush,
        "survival.waterEffectDuration" or "survival.waterStaminaCostReduction"
            => WaterCostCutLineBrush,
        "survival.energyPartialCostDuration" => EnergyDrinkPartialCostLineBrush,
        "survival.energyDrinkEffectDuration" or "survival.energyFullCostDuration"
            => EnergyDrinkEffectLineBrush,
        _ => null
    };

    // Purely visual active-value fill beneath the existing source slider.
    // Do not add a second hit target or interpret this as another CFG value.
    private static void DrawDrinkEffectLine(
        DrawingContext dc, ParameterViewModel parameter, double startX,
        double effectMarkerX, double mainY, double offset = 9.0)
    {
        var brush = DrinkEffectLineBrush(parameter.Id);
        if (brush is null || !parameter.IsControlEnabled || effectMarkerX <= startX)
            return;
        dc.DrawLine(new Pen(brush, 2.4),
            new Point(startX, mainY + offset),
            new Point(effectMarkerX, mainY + offset));
    }

    // Three drink strength knobs sit above the combined eight-lane duration graph;
    // three independent medicine strength knobs sit beneath it.
    private const double ConsumableStrengthKnobTop = 53.0;
    private const double ConsumableDurationTop = 250.0;

    private void DrawConsumableMixer(
        DrawingContext dc,
        Brush text,
        Brush muted,
        Brush border,
        Brush accent,
        Brush panel)
    {
        var burst = P("survival.waterInstantStaminaRestore");
        var energyBurst = P("survival.energyDrinkInstantStaminaRestore");
        var waterStamina = P("survival.waterStaminaEffectStrength");
        var waterCostReduction = P("survival.waterStaminaCostReduction");
        var energyStamina = P("survival.energyDrinkStaminaRecoveryStrength");
        var waterTime = P("survival.waterEffectDuration");
        var energyTime = P("survival.energyDrinkEffectDuration");
        var drinkHunger = P("survival.drinkHungerPenalty");
        var waterHunger = P("survival.waterHungerRelief");
        var vodkaTime = P("survival.vodkaEffectDuration");
        var beerTime = P("survival.beerEffectDuration");
        var magicTime = P("survival.magicVodkaEffectDuration");
        var waterRegenTime = P("survival.waterRegenDuration");
        var energyFullCostTime = P("survival.energyFullCostDuration");
        var energyPartialCostTime = P("survival.energyPartialCostDuration");
        var vincaStrength = P("survival.vincaBleedRecovery");
        var herculesStrength = P("survival.herculesCarryBonus");
        var psiStrength = P("survival.psiBlockRecovery");
        var vincaTime = P("survival.vincaDuration");
        var herculesTime = P("survival.herculesDuration");
        var psiTime = P("survival.psiBlockDuration");

        DrawHeader(dc, "CONSUMABLE EFFECTS",
            string.Empty, text, muted, accent);

        if (burst is null || energyBurst is null || waterStamina is null ||
            waterCostReduction is null || energyStamina is null ||
            waterTime is null || energyTime is null || drinkHunger is null || waterHunger is null ||
            vodkaTime is null || beerTime is null || magicTime is null ||
            waterRegenTime is null || energyFullCostTime is null ||
            energyPartialCostTime is null ||
            vincaStrength is null || herculesStrength is null ||
            psiStrength is null || vincaTime is null ||
            herculesTime is null || psiTime is null)
        {
            DrawCenteredText(dc, "Consumable effect data unavailable.",
                new Point(ActualWidth / 2.0, 140.0), 10.0, muted, FontWeights.Bold);
            return;
        }

        var width = Math.Max(460.0, ActualWidth - 34.0);

        // Two direct-percent refills and the separate Energy regeneration knob;
        // Water's two distinct bonus/cost-cut effects use green/yellow
        // source-native knobs below, avoiding duplicate controls.
        const double knobGap = 10.0;
        var knobBankWidth = Math.Min(620.0, ActualWidth - 34.0);
        var knobWidth = (knobBankWidth - 2.0 * knobGap) / 3.0;
        var knobLeft = (ActualWidth - knobBankWidth) / 2.0;
        // Read-only refill points are centered with the editable native percentage.
        var maxStamina = Linked("stamina.maxSP");
        var staminaPool = Math.Max(1.0, maxStamina?.CurrentNumber ?? 100.0);
        var referenceStaminaPool = Math.Max(1.0, maxStamina?.ReferenceNumber ?? 100.0);
        DrawSourceKnob(dc, burst, "WATER INSTANT STAMINA",
            new Rect(knobLeft, ConsumableStrengthKnobTop, knobWidth, 181.0),
            text, muted, border, accent, panel, percentageReadout: true,
            secondaryReadout: $"+{burst.CurrentNumber * staminaPool:0.#} stamina",
            secondaryModified: Math.Abs(burst.CurrentNumber * staminaPool
                - burst.ReferenceNumber * referenceStaminaPool) > Epsilon);
        DrawSourceKnob(dc, energyBurst, "ENERGY DRINK INSTANT STAMINA",
            new Rect(knobLeft + knobWidth + knobGap, ConsumableStrengthKnobTop,
                knobWidth, 181.0),
            text, muted, border, accent, panel, percentageReadout: true,
            secondaryReadout: $"+{energyBurst.CurrentNumber * staminaPool:0.#} stamina",
            secondaryModified: Math.Abs(energyBurst.CurrentNumber * staminaPool
                - energyBurst.ReferenceNumber * referenceStaminaPool) > Epsilon);
        // The regular drink's EnergeticStamina effect is authored at +200%.
        // Show the live CFG strength, not a measured stamina-per-second rate.
        const double vanillaEnergyRegenPercent = 200.0;
        DrawSourceKnob(dc, energyStamina, "ENERGY DRINK STAMINA REGEN",
            new Rect(knobLeft + 2.0 * (knobWidth + knobGap),
                ConsumableStrengthKnobTop, knobWidth, 181.0),
            text, muted, border, accent, panel,
            secondaryReadout: $"+{vanillaEnergyRegenPercent * energyStamina.CurrentNumber:0.#}% regen",
            secondaryModified: Math.Abs(vanillaEnergyRegenPercent *
                (energyStamina.CurrentNumber - energyStamina.ReferenceNumber)) > Epsilon);

        var previewTop = ConsumableDurationTop;

        // One seconds-space editor: five drink multipliers and three direct
        // medicine durations, each with its correct native seconds mapping.
        var preview = new Rect(17.0, previewTop, width, ConsumableTimelineHeight(ActualWidth));
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), preview, 4.0, 4.0);
        DrawText(dc, "EFFECT DURATION  /  SECONDS",
            new Point(preview.Left + 12.0, previewTop + 8.0),
            11.0, text, FontWeights.Bold);
        // This is a single UI range override, not a gameplay CFG toggle.
        // Keep the existing universal 20-DIP checkbox in a compact header cell.
        var overrideRect = new Rect(preview.Right - 190.0, previewTop + 6.0, 178.0, 28.0);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), overrideRect, 4.0, 4.0);
        var checkboxRect = new Rect(
            overrideRect.Right - BooleanCheckboxChrome.Size - 8.0,
            overrideRect.Top + (overrideRect.Height - BooleanCheckboxChrome.Size) / 2.0,
            BooleanCheckboxChrome.Size, BooleanCheckboxChrome.Size);
        var overrideHovered = _hoverTarget?.Kind == HitKind.DrinkDurationOverride;
        BooleanCheckboxChrome.Draw(dc, checkboxRect, burst.DrinkDurationOverrideEnabled,
            true, overrideHovered, panel, border, accent);
        dc.DrawText(CreateText("OVERRIDE LIMITS", 9.7, text, FontWeights.Bold,
            Math.Max(1.0, checkboxRect.Left - overrideRect.Left - 19.0)),
            new Point(overrideRect.Left + 12.0, overrideRect.Top + 7.0));
        _hitTargets.Add(new HitTarget(burst, overrideRect, overrideRect,
            HitKind.DrinkDurationOverride, 0.0, 1.0, false));

        // The checkbox takes its own header row; axis labels sit underneath it
        // instead of crossing the checkbox and the effect title.
        var timeline = new Rect(preview.Left + 112.0, previewTop + 67.0,
            Math.Max(160.0, preview.Width - 207.0), 226.0);
        const double maxSeconds = 270.0;
        double SecondsX(double seconds) => timeline.Left + timeline.Width *
            Math.Clamp(seconds / maxSeconds, 0.0, 1.0);

        foreach (var seconds in new[] { 0.0, 90.0, 180.0, 270.0 })
        {
            var x = SecondsX(seconds);
            dc.DrawLine(new Pen(border, 1.0) { DashStyle = DashStyles.Dot },
                new Point(x, timeline.Top - 11.0),
                new Point(x, timeline.Top + 111.0));
            DrawCenteredText(dc, $"{seconds:0} s",
                new Point(x, timeline.Top - 20.0),
                9.6, muted, FontWeights.SemiBold);
        }

        var sources = new[] { waterTime, energyTime, vodkaTime, beerTime, magicTime };
        var names = new[] { "WATER", "ENERGY DRINK", "VODKA", "BEER", "MAGIC VODKA" };
        var durations = new[] { 30.0, 45.0, 20.0, 20.0, 90.0 };
        // Three native shorter effect durations now have their own explicit
        // source controls. Small timeline ticks are visual landmarks only;
        // edits happen in the compact native-duration cards directly below.
        var secondary = new ParameterViewModel[][]
        {
            new[] { waterRegenTime },
            new[] { energyFullCostTime, energyPartialCostTime },
            Array.Empty<ParameterViewModel>(),
            Array.Empty<ParameterViewModel>(),
            Array.Empty<ParameterViewModel>()
        };
        for (var i = 0; i < sources.Length; i++)
        {
            var parameter = sources[i];
            // Match Water's duration lane to the independent cost-cut knob.
            var laneBrush = i == 0 ? WaterCostCutLineBrush : accent;
            var y = timeline.Top + 8.0 + i * 23.0;
            var currentX = SecondsX(durations[i] * parameter.CurrentNumber);
            var referenceX = SecondsX(durations[i] * parameter.ReferenceNumber);
            var maximumX = SecondsX(durations[i] * parameter.Maximum);
            // The main Water/Energy source minima are now the shortest
            // native effect required by their independently edited children.
            // Map the hit lane from its real editable starting point.
            var minimumX = SecondsX(durations[i] * parameter.Minimum);
            var track = new Rect(minimumX, y - 6.0,
                Math.Max(1.0, maximumX - minimumX), 12.0);

            // The EFFECT DURATION seconds heading already names the unit.
            // Keep WATER one-line like the other drink rows.
            DrawRightAlignedText(dc, names[i],
                new Point(timeline.Left - 13.0, y - 8.0),
                10.4, text, FontWeights.Bold);
            // Any grey tail after this source's own max is not editable.
            dc.DrawLine(new Pen(CloneWithOpacity(border, 0.4), 2.0),
                new Point(timeline.Left, y), new Point(timeline.Right, y));
            dc.DrawLine(new Pen(border, 3.0),
                new Point(timeline.Left, y), new Point(maximumX, y));
            dc.DrawLine(new Pen(CloneWithOpacity(laneBrush, 0.75), 4.0),
                new Point(timeline.Left, y), new Point(currentX, y));
            // The colored underlines show the actual child-effect windows,
            // not the drink's longer parent duration. Water has one effect
            // marker; Energy Drink has two independent cost-cut markers.
            for (var j = 0; j < secondary[i].Length; j++)
            {
                var shortEffect = secondary[i][j];
                var secondaryX = SecondsX(shortEffect.CurrentNumber);
                // Two separate, slim tracks keep Energy Drink's two effects
                // distinct without adding another slider or legend.
                var effectOffset = secondary[i].Length == 2
                    ? 7.0 + j * 4.0 : 9.0;
                DrawDrinkEffectLine(dc, shortEffect, timeline.Left,
                    secondaryX, y, effectOffset);
                dc.DrawLine(new Pen(CloneWithOpacity(muted, 0.8), 1.7),
                    new Point(secondaryX, y - 6.0),
                    new Point(secondaryX, y + 6.0));
            }
            // No duplicate yellow parent underline: WATER already has its
            // editable yellow rail. Keep the short green Water child marker
            // and both blue Energy child-effect markers in the loop above.
            dc.DrawLine(new Pen(muted, 1.7),
                new Point(referenceX, y - 8.0), new Point(referenceX, y + 8.0));
            dc.DrawEllipse(panel,
                new Pen(laneBrush, IsSelected(parameter) ? 2.5 : 1.6),
                new Point(currentX, y), 6.0, 6.0);
            dc.DrawEllipse(laneBrush, null, new Point(currentX, y), 2.5, 2.5);

            var modified = parameter.IsValueModifiedFromReference();
            DrawRightAlignedText(dc,
                $"{durations[i] * parameter.CurrentNumber:0.#} s",
                new Point(preview.Right - 12.0, y - 9.0),
                11.0, modified ? ReadoutInk.Numbers(accent, text) : text,
                FontWeights.Bold);

            // Keep native source snapping and right-click/R reset. The hit
            // lane spans the chart, while the native editor clamps at max.
            AddHorizontalTarget(parameter,
                new Rect(track.Left - 6.0, y - 10.0,
                    track.Width + 12.0, 20.0),
                track, parameter.Minimum, parameter.Maximum);
        }

        // Medicine always uses its own 0..900s clock; Override Limits changes
        // each source's editable ceiling, not this axis or the drink clock.
        const double medicineMaximumSeconds = 900.0;
        double MedicineX(double seconds) => timeline.Left + timeline.Width *
            Math.Clamp(seconds / medicineMaximumSeconds, 0.0, 1.0);
        var medicineAxisY = timeline.Top + 131.0;
        var medicineFirstY = timeline.Top + 158.0;
        foreach (var seconds in new[] { 0.0, medicineMaximumSeconds / 3.0,
            medicineMaximumSeconds * 2.0 / 3.0, medicineMaximumSeconds })
        {
            var x = MedicineX(seconds);
            dc.DrawLine(new Pen(border, 1.0) { DashStyle = DashStyles.Dot },
                new Point(x, medicineFirstY - 10.0),
                new Point(x, medicineFirstY + 2.0 * 23.0 + 9.0));
            DrawCenteredText(dc, $"{seconds:0} s",
                new Point(x, medicineAxisY),
                9.6, muted, FontWeights.SemiBold);
        }

        var medicineLanes = new (ParameterViewModel Source, string Label)[]
        {
            (vincaTime, "VINCA"),
            (herculesTime, "HERCULES"),
            (psiTime, "PSI BLOCK")
        };
        for (var i = 0; i < medicineLanes.Length; i++)
        {
            var (source, label) = medicineLanes[i];
            var y = medicineFirstY + i * 23.0;
            var currentX = MedicineX(source.CurrentNumber);
            var referenceX = MedicineX(source.ReferenceNumber);
            var minimumX = MedicineX(source.Minimum);
            var maximumX = MedicineX(source.Maximum);
            var track = new Rect(minimumX, y - 6.0,
                Math.Max(1.0, maximumX - minimumX), 12.0);

            DrawRightAlignedText(dc, label,
                new Point(timeline.Left - 13.0, y - 8.0),
                10.4, text, FontWeights.Bold);
            dc.DrawLine(new Pen(CloneWithOpacity(border, 0.4), 2.0),
                new Point(timeline.Left, y), new Point(timeline.Right, y));
            dc.DrawLine(new Pen(border, 3.0),
                new Point(timeline.Left, y), new Point(maximumX, y));
            dc.DrawLine(new Pen(CloneWithOpacity(accent, 0.75), 4.0),
                new Point(timeline.Left, y), new Point(currentX, y));
            dc.DrawLine(new Pen(muted, 1.7),
                new Point(referenceX, y - 8.0),
                new Point(referenceX, y + 8.0));
            dc.DrawEllipse(panel, new Pen(accent,
                IsSelected(source) ? 2.5 : 1.6),
                new Point(currentX, y), 6.0, 6.0);
            dc.DrawEllipse(accent, null, new Point(currentX, y), 2.5, 2.5);

            var modified = source.IsValueModifiedFromReference();
            DrawRightAlignedText(dc, $"{source.CurrentNumber:0} s",
                new Point(preview.Right - 12.0, y - 9.0),
                11.0,
                modified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
            AddHorizontalTarget(source,
                new Rect(track.Left - 6.0, y - 10.0,
                    track.Width + 12.0, 20.0),
                track, source.Minimum, source.Maximum);
        }

        // Two centered rows, always 4 + 3, in the existing outer timeline
        // frame. No per-drink or per-hunger rectangles. Keep one cell width
        // across both rows so the shorter second row does not stretch.
        var effectsWidth = Math.Max(1.0, preview.Width - 24.0);
        var cellWidth = Math.Min(ConsumableEffectsMaxCellWidth,
            Math.Max(1.0, (effectsWidth - 3.0 * ConsumableEffectsCellGap) / 4.0));
        var top = preview.Top + ConsumableEffectsGroupTop;
        var secondTop = top + ConsumableEffectsHeaderHeight +
            ConsumableMiniKnobHeight + ConsumableEffectsFooterLine + ConsumableEffectsRowGap;
        Rect EffectCell(int row, int index)
        {
            var count = row == 0 ? 4 : 3;
            var rowWidth = count * cellWidth + (count - 1) * ConsumableEffectsCellGap;
            return new Rect(preview.Left + (preview.Width - rowWidth) / 2.0 +
                index * (cellWidth + ConsumableEffectsCellGap),
                (row == 0 ? top : secondTop) + ConsumableEffectsHeaderHeight,
                cellWidth, ConsumableMiniKnobHeight);
        }
        var waterReliefCell = EffectCell(0, 3);
        var drinkPenaltyCell = EffectCell(1, 0);
        DrawCenteredText(dc, "WATER",
            new Point(preview.Left + preview.Width / 2.0, top),
            10.2, text, FontWeights.Bold);
        DrawCenteredText(dc, "ENERGY / ALCOHOL",
            new Point(drinkPenaltyCell.Left + cellWidth / 2.0, secondTop),
            9.7, text, FontWeights.Bold);
        DrawCenteredText(dc, "ENERGY DRINK",
            new Point((EffectCell(1, 1).Left + EffectCell(1, 2).Right) / 2.0, secondTop),
            9.7, text, FontWeights.Bold);

        // All secondary captions sit below the scale endpoints, centered in
        // their own cells. Reserve the footer height in the shared geometry.
        void DrawEffectFooter(Rect cell, string prefix, string digits, string suffix,
            bool modified, int line = 0)
        {
            const double fontSize = 9.0;
            var readout = CreateText(prefix + digits + suffix, fontSize, muted,
                FontWeights.Normal, Math.Max(1.0, cell.Width - 4.0));
            if (modified)
                ReadoutInk.Mark(readout, accent, prefix.Length, digits.Length, fontSize);
            dc.DrawText(readout, new Point(cell.Left +
                (cell.Width - readout.WidthIncludingTrailingWhitespace) / 2.0,
                cell.Bottom + line * ConsumableEffectsFooterLine));
        }

        void DrawHungerReadout(Rect cell, ParameterViewModel source, string label,
            int vanillaPoints, bool relief, int line = 0)
        {
            var points = Math.Max(0.0, Math.Floor(vanillaPoints * source.CurrentNumber + 0.5));
            var referencePoints = Math.Max(0.0, Math.Floor(vanillaPoints * source.ReferenceNumber + 0.5));
            var digits = points.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
            var prefix = label + (relief ? ": -" : ": +");
            DrawEffectFooter(cell, prefix, digits, " pts",
                Math.Abs(points - referencePoints) > Epsilon, line);
        }

        DrawMiniConsumableKnob(dc, waterRegenTime,
            cellWidth < 140.0 ? "BONUS DURATION" : "WATER BONUS DURATION",
            $"{waterRegenTime.CurrentNumber:0.#} s",
            $"{waterRegenTime.Minimum:0.#} s", $"{waterRegenTime.Maximum:0.#} s",
            EffectCell(0, 0), text, muted, border, accent, panel, WaterEffectLineBrush);
        // The native source scales -10% SPDrain; retain the signed readout.
        var waterCostPercent = 10.0 * waterCostReduction.CurrentNumber;
        var waterCostText = waterCostPercent <= Epsilon
            ? "0%" : $"-{waterCostPercent:0.#}%";
        DrawMiniConsumableKnob(dc, waterCostReduction, "STAMINA COST",
            waterCostText, "0%", "-20%", EffectCell(0, 1),
            text, muted, border, accent, panel, WaterCostCutLineBrush);
        var waterBonusCell = EffectCell(0, 2);
        DrawMiniConsumableKnob(dc, waterStamina,
            cellWidth < 140.0 ? "STAMINA BONUS" : "WATER STAMINA BONUS",
            $"+{25.0 * waterStamina.CurrentNumber:0.#}%",
            "0%", "50%", waterBonusCell,
            text, muted, border, accent, panel, WaterCostCutLineBrush);
        var waterCap = staminaPool * (1.0 + 25.0 * waterStamina.CurrentNumber / 100.0);
        var referenceWaterCap = referenceStaminaPool *
            (1.0 + 25.0 * waterStamina.ReferenceNumber / 100.0);
        DrawEffectFooter(waterBonusCell, "", $"{waterCap:0.#}", " stamina cap",
            Math.Abs(waterCap - referenceWaterCap) > Epsilon);
        DrawMiniConsumableKnob(dc, waterHunger, "HUNGER RELIEF",
            $"{waterHunger.CurrentNumber:0.0}x", "0x", "4x",
            waterReliefCell, text, muted, border, accent, panel, accent);
        DrawHungerReadout(waterReliefCell, waterHunger, "Water", 10, true);

        DrawMiniConsumableKnob(dc, drinkHunger, "HUNGER PENALTY",
            $"{drinkHunger.CurrentNumber:0.0}x", "0x", "4x",
            drinkPenaltyCell, text, muted, border, accent, panel, accent);
        DrawHungerReadout(drinkPenaltyCell, drinkHunger,
            cellWidth < 140.0 ? "Regular" : "Energy / Alcohol", 10, false);
        DrawHungerReadout(drinkPenaltyCell, drinkHunger,
            cellWidth < 140.0 ? "Limited" : "Limited Energy", 5, false, 1);
        DrawMiniConsumableKnob(dc, energyFullCostTime, "NO COST DURATION",
            $"{energyFullCostTime.CurrentNumber:0.#} s",
            $"{energyFullCostTime.Minimum:0.#} s", $"{energyFullCostTime.Maximum:0.#} s",
            EffectCell(1, 1), text, muted, border, accent, panel, EnergyDrinkEffectLineBrush);
        DrawMiniConsumableKnob(dc, energyPartialCostTime, "-30% COST DURATION",
            $"{energyPartialCostTime.CurrentNumber:0.#} s",
            $"{energyPartialCostTime.Minimum:0.#} s", $"{energyPartialCostTime.Maximum:0.#} s",
            EffectCell(1, 2), text, muted, border, accent, panel,
            EnergyDrinkPartialCostLineBrush);

        // Position below the whole duration chart, including short effects.
        // MeasureOverride and OnRender share the same responsive geometry.
        var medicineKnobTop = ConsumableMedicineKnobTop(ActualWidth);
        // The three medicine knobs form their own centered row. Reusing the
        // first three cells of the four-drink bank left them visibly off-center.
        // Same compact hero-dial geometry as the Radiation center knob:
        // redistribute 18 DIP from the side cards to Hercules, not the row width.
        const double medicineHeroExtra = 18.0;
        var medicineBankWidth = 3.0 * Math.Min(184.0, knobWidth) + 2.0 * knobGap;
        var medicineSideWidth = (medicineBankWidth - 2.0 * knobGap - medicineHeroExtra) / 3.0;
        var medicineHeroWidth = medicineSideWidth + medicineHeroExtra;
        var medicineLeft = (ActualWidth - medicineBankWidth) / 2.0;
        // Native benefits, not relative sliders: +bleed-recovery points,
        // +kilograms and +psi-protection points. Keep the amount and its
        // unit centered, with a changed-only gold number and neutral unit.
        DrawSourceKnob(dc, vincaStrength, "VINCA BLEED REGEN",
            new Rect(medicineLeft, medicineKnobTop, medicineSideWidth, 181.0),
            text, muted, border, accent, panel,
            rawReadout: true, nativeUnit: "BLEED POINTS");
        var carryWeight = Linked("stamina.maxCarryWeight");
        var baseCarry = carryWeight?.CurrentNumber ?? 80.0;
        var referenceCarry = carryWeight?.ReferenceNumber ?? 80.0;
        DrawSourceKnob(dc, herculesStrength, "HERCULES CARRY",
            new Rect(medicineLeft + medicineSideWidth + knobGap,
                medicineKnobTop, medicineHeroWidth, 188.0),
            text, muted, border, accent, panel,
            rawReadout: true, nativeUnit: "kg", inlineNativeUnit: true,
            secondaryReadout: $"{baseCarry + herculesStrength.CurrentNumber:0.#} WITH BUFF",
            secondaryModified: Math.Abs(baseCarry + herculesStrength.CurrentNumber
                - referenceCarry - herculesStrength.ReferenceNumber) > Epsilon,
            prominent: true);
        DrawSourceKnob(dc, psiStrength, "PSI BLOCK PROTECTION",
            new Rect(medicineLeft + 2.0 * (medicineSideWidth + knobGap) + medicineHeroExtra,
                medicineKnobTop, medicineSideWidth, 181.0),
            text, muted, border, accent, panel,
            rawReadout: true, nativeUnit: "PSI POINTS");

    }

    // One true integer-hours selector, not an arbitrary 14-way percentage
    // slider. The other three Sleep System inputs stay native-source tracks.
    private void DrawSleepingDashboard(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        var threshold = P("survival.sleepEligibilityThreshold");
        var minimumHours = P("survival.minimumSleepHours");
        var healthRestore = P("survival.sleepHealthRestore");
        var staminaRestore = P("survival.sleepStaminaRestore");
        DrawHeader(dc, "SLEEP SYSTEM", string.Empty, text, muted, accent);
        if (threshold is null || minimumHours is null
            || healthRestore is null || staminaRestore is null)
        {
            DrawCenteredText(dc, "Sleep settings unavailable.",
                new Point(ActualWidth / 2.0, 140), 10, muted, FontWeights.Bold);
            return;
        }

        var width = Math.Min(740.0, ActualWidth - 34.0);
        var left = (ActualWidth - width) / 2.0;
        DrawCompactTrack(dc, threshold, "SLEEP THRESHOLD",
            $"{threshold.CurrentNumber:0} fatigue pts",
            $"{threshold.Minimum:0} pts", $"{threshold.Maximum:0} pts",
            new Rect(left, 54.0, width, 82.0),
            text, muted, border, accent, panel);

        // Engraved neutral split between sleep eligibility and hour selection.
        IndustrialChrome.DrawEngravedSeparator(dc, left + 8.0, left + width - 8.0,
            141.0, muted);
        var selector = new Rect(left, 146.0, width, 84.0);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .72),
            new Pen(border, .9), selector, 4, 4);
        DrawText(dc, "MIN HOURS ASLEEP",
            new Point(left + 11, 154.0), 10.6, text, FontWeights.Bold);
        var modified = minimumHours.IsValueModifiedFromReference();
        DrawRightAlignedText(dc, $"{minimumHours.CurrentNumber:0} HOURS",
            new Point(selector.Right - 11, 152.0),
            11.8, modified ? ReadoutInk.Numbers(accent, text) : text,
            FontWeights.Bold);

        const int hoursCount = 14;
        const double chipGap = 3.0;
        var chipWidth = (width - 22.0 - 13.0 * chipGap) / hoursCount;
        var chipStart = left + 11.0;
        const double chipY = 185.0;
        const double chipHeight = 34.0;
        var firstCenter = chipStart + chipWidth / 2.0;
        var lastCenter = chipStart + 13.0 * (chipWidth + chipGap) + chipWidth / 2.0;
        var stepMap = new Rect(firstCenter, chipY, lastCenter - firstCenter, chipHeight);
        for (var i = 0; i < hoursCount; i++)
        {
            var hour = i + 1;
            var cell = new Rect(chipStart + i * (chipWidth + chipGap),
                chipY, chipWidth, chipHeight);
            var selected = Math.Abs(minimumHours.CurrentNumber - hour) < .5;
            var vanilla = Math.Abs(minimumHours.ReferenceNumber - hour) < .5;
            var hot = _hoverTarget?.Kind == HitKind.Horizontal
                && ReferenceEquals(_hoverTarget.Parameter, minimumHours)
                && _hoverTarget.HitRect.Equals(cell);
            dc.DrawTrackedRoundedRectangle(
                selected ? CloneWithOpacity(accent, .16) : panel,
                new Pen(selected ? accent : hot ? CloneWithOpacity(accent, .72) : border,
                    selected ? 1.9 : 1.0), cell, 3, 3);
            DrawMixerCentered(dc, hour.ToString(CultureInfo.InvariantCulture),
                new Point(cell.Left + cell.Width / 2, cell.Top + 9.0),
                chipWidth - 4.0, 10.7,
                selected && modified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
            if (vanilla)
                dc.DrawLine(new Pen(muted, 2.0),
                    new Point(cell.Left + 5.0, cell.Bottom - 3.0),
                    new Point(cell.Right - 5.0, cell.Bottom - 3.0));
            AddHorizontalTarget(minimumHours, cell, stepMap,
                minimumHours.Minimum, minimumHours.Maximum);
        }

        IndustrialChrome.DrawEngravedSeparator(dc, left + 8.0, left + width - 8.0,
            237.0, muted);
        DrawText(dc, "RECOVERY WHEN YOU WAKE UP",
            new Point(left + 1.0, 247.0), 10.7, accent, FontWeights.Bold);
        const double gap = 12.0;
        var column = (width - gap) / 2.0;
        var maxHealth = Math.Max(1.0, Linked("health.maxHP")?.CurrentNumber ?? 100.0);
        DrawCompactTrack(dc, healthRestore, "HP RESTORE",
            $"+{healthRestore.CurrentNumber:0.#} HP · {100.0 * healthRestore.CurrentNumber / maxHealth:0.#}%",
            $"{healthRestore.Minimum:0} HP", $"{healthRestore.Maximum:0} HP",
            new Rect(left, 274.0, column, 82.0),
            text, muted, border, accent, panel, highlightDerivedLastNumber: true);
        DrawCompactTrack(dc, staminaRestore, "STAMINA RESTORE STRENGTH",
            $"+{staminaRestore.CurrentNumber * 100:0.#}%",
            $"{staminaRestore.Minimum * 100:0.#}%",
            $"{staminaRestore.Maximum * 100:0.#}%",
            new Rect(left + column + gap, 274.0, column, 82.0),
            text, muted, border, accent, panel);
    }

    // Trading directions and durability rules are independent authored CFG sources.
    // Reuse the compact Economy card grammar: label/current on one line, rail, bounds.
    // Mirrored source meters: merchant buys from you on the left and sells
    // to you on the right. Directions are mirrored, but actual CFG multipliers
    // are never inverted and each slider retains native range and 0.01x step.
    private void DrawTradingMeter(
        DrawingContext dc, ParameterViewModel? parameter, string label,
        Rect card, bool reverse, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, 0.66),
            new Pen(border, 0.9), card, 4.0, 4.0);
        if (parameter is null)
            return;
        DrawText(dc, label, new Point(card.Left + 12, card.Top + 10),
            10.5, text, FontWeights.Bold);
        var changed = parameter.IsValueModifiedFromReference();
        DrawRightAlignedText(dc, $"{parameter.CurrentNumber:0.##}×",
            new Point(card.Right - 12, card.Top + 8),
            12.1, changed ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);
        var track = new Rect(card.Left + 18, card.Top + 49,
            card.Width - 36, 12.0);
        var now = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, track, reverse);
        var reference = ValueToX(parameter.ReferenceNumber,
            parameter.Minimum, parameter.Maximum, track, reverse);
        var center = reverse ? track.Right : track.Left;
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(border, .32),
            null, track, 3, 3);
        dc.DrawLine(new Pen(CloneWithOpacity(accent, .78), 5.0),
            new Point(center, track.Top + 6.0),
            new Point(now, track.Top + 6.0));
        IndustrialRulerChrome.DrawActiveRailGlint(dc, center, now, track.Top + 6.0,
            accent, parameter.IsControlEnabled);
        dc.DrawLine(new Pen(muted, 2),
            new Point(reference, track.Top - 3),
            new Point(reference, track.Bottom + 3));
        var hover = _hoverTarget?.Kind == HitKind.Horizontal
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        dc.DrawEllipse(panel, new Pen(hover ? Brushes.White : accent,
            hover ? 3.0 : 2.0),
            new Point(now, track.Top + 6), 6.5, 6.5);
        var low = $"{parameter.Minimum:0.##}×";
        var high = $"{parameter.Maximum:0.##}×";
        DrawText(dc, reverse ? high : low,
            new Point(track.Left, card.Bottom - 19), 9.1, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, reverse ? low : high,
            new Point(track.Right, card.Bottom - 19), 9.1, muted, FontWeights.Normal);
        AddHorizontalTarget(parameter,
            new Rect(track.Left - 8, track.Top - 8, track.Width + 16, track.Height + 16),
            track, parameter.Minimum, parameter.Maximum, reverse);
    }

    private void DrawTradingDashboard(
        DrawingContext dc, Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        DrawHeader(dc, "TRADING", "", text, muted, accent);
        var width = Math.Min(750.0, ActualWidth - 34.0);
        const double gap = 12.0;
        var cell = (width - gap) / 2.0;
        var left = (ActualWidth - width) / 2.0;
        DrawTradingMeter(dc, P("economy.buyCondition"),
            "PRICES TRADERS PAY",
            new Rect(left, 52.0, cell, 92.0), false,
            text, muted, border, accent, panel);
        DrawTradingMeter(dc, P("economy.sellCondition"),
            "PRICES YOU PAY",
            new Rect(left + cell + gap, 52.0, cell, 92.0), true,
            text, muted, border, accent, panel);
        IndustrialChrome.DrawEngravedSeparator(dc, left + 8.0, left + width - 8.0,
            149.0, muted);
        DrawText(dc, "TRADE ACCEPTANCE", new Point(left, 158),
            10.2, muted, FontWeights.Bold);
        DrawEconomyCard(dc, P("economy.traderMinBuyCondition"),
            "MIN SELLABLE CONDITION",
            new Rect(left, 180.0, cell, 80.0),
            text, muted, border, accent, panel);
        DrawEconomyCard(dc, P("economy.itemValueFloor"),
            "BROKEN GEAR VALUE",
            new Rect(left + cell + gap, 180.0, cell, 80.0),
            text, muted, border, accent, panel);
    }

    // Hunger progress and stamina regeneration changes are distinct systems.
    // The threshold ladder is a read-only preview: LOW/MEDIUM/SEVERE can share
    // a source value without creating overlapping drag targets.
    // Compact three-across stage and recovery editing when room permits. At
    // narrow sizes, rows wrap rather than reducing fonts or slider hit areas.
    private void DrawHungerLadder(
        DrawingContext dc,
        Brush text,
        Brush muted,
        Brush border,
        Brush soft,
        Brush accent,
        Brush panel)
    {
        var rate = P("survival.hungerRate");
        var low = P("survival.hungerLowThreshold");
        var medium = P("survival.hungerMediumThreshold");
        var severe = P("survival.hungerStrongThreshold");
        var wellFed = P("survival.wellFedStaminaRegen");
        var mediumPenalty = P("survival.hungerMediumStaminaRegen");
        var severePenalty = P("survival.hungerStrongStaminaRegen");

        DrawHeader(dc, "HUNGER STATE LADDER",
            string.Empty,
            text, muted, accent);

        if (rate is null || low is null || medium is null || severe is null ||
            wellFed is null || mediumPenalty is null || severePenalty is null)
        {
            DrawCenteredText(dc, "Hunger system data unavailable.",
                new Point(ActualWidth / 2.0, 140.0), 10.0, muted, FontWeights.Bold);
            return;
        }

        var width = Math.Max(460.0, ActualWidth - 34.0);
        var resourceWidth = Math.Max(1.0, ActualWidth - 32.0);
        const double resourceGap = 12.0;
        var half = (resourceWidth - resourceGap) / 2.0;
        DrawCoreResourceRuler(dc, rate, "HUNGER RATE", "pts/s",
            new Rect(16.0, SurvivalPrimaryRulerTop, half, SurvivalPrimaryRulerHeight),
            text, muted, border, accent, panel);
        DrawCoreResourceRuler(dc, wellFed, "WELL-FED STAMINA RECOVERY", "%",
            new Rect(16.0 + half + resourceGap, SurvivalPrimaryRulerTop,
                half, SurvivalPrimaryRulerHeight),
            text, muted, border, accent, panel);

        const double previewTop = SurvivalPrimaryPreviewTop;
        // One visual frame for both the read-only hunger stage strip and the
        // editable stamina recovery graph: no second border/title and no gap.
        var profile = new Rect(17.0, previewTop, width,
            HungerSurvivalInset + HungerProfileHeight);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), profile, 4.0, 4.0);
        DrawCenteredText(dc, "HUNGER SURVIVAL PROFILE",
            new Point(profile.Left + profile.Width / 2.0, profile.Top + 18.0),
            11.5, accent, FontWeights.Bold);

        // The strip's 0–100 hunger scale and the graph's X scale have exactly
        // matching on-screen endpoints (profile.Left + 81 / width - 111).
        var axis = new Rect(profile.Left + 81.0, profile.Top + 55.0,
            profile.Width - 111.0, 12.0);
        var y = axis.Top + axis.Height / 2.0;
        double At(double value) => ValueToX(value, 0.0, 100.0, axis, false);

        var stops = new[]
        {
            0.0,
            Math.Clamp(low.CurrentNumber, 0.0, 100.0),
            Math.Clamp(medium.CurrentNumber, 0.0, 100.0),
            Math.Clamp(severe.CurrentNumber, 0.0, 100.0),
            100.0
        };
        for (var i = 0; i < stops.Length - 1; i++)
        {
            var from = At(stops[i]);
            var to = At(stops[i + 1]);
            dc.DrawRectangle(CloneWithOpacity(i == 3 ? accent : soft,
                    i == 3 ? 0.72 : 0.22 + i * 0.12), null,
                new Rect(from, y - 4.0, Math.Max(0.0, to - from), 8.0));
        }

        foreach (var threshold in new[] { low, medium, severe })
        {
            var now = At(threshold.CurrentNumber);
            var reference = At(threshold.ReferenceNumber);
            dc.DrawLine(new Pen(muted, 1.5),
                new Point(reference, y - 10.0), new Point(reference, y + 10.0));
            dc.DrawLine(new Pen(accent, 2.0),
                new Point(now, y - 11.0), new Point(now, y + 11.0));
        }

        var previewParameters = new[] { low, medium, severe };
        var previewLabels = new[] { "LOW", "MEDIUM", "SEVERE" };
        var legendWidth = (profile.Width - 24.0) / 3.0;
        for (var i = 0; i < 3; i++)
        {
            var parameter = previewParameters[i];
            var cx = profile.Left + 12.0 + (i + 0.5) * legendWidth;
            DrawCenteredNumericChanges(dc,
                $"{previewLabels[i]} {parameter.CurrentNumber:0}",
                new Point(cx, profile.Top + 80.0),
                9.5, text, accent, FontWeights.SemiBold,
                parameter.IsValueModifiedFromReference());
        }
        dc.DrawLine(new Pen(CloneWithOpacity(border, 0.65), 0.9),
            new Point(profile.Left + 12.0, profile.Top + 101.0),
            new Point(profile.Right - 12.0, profile.Top + 101.0));

        // The original 344-DIP plot and summary area is an internal geometry
        // region now. Only the outer "profile" rectangle paints a border.
        var frame = new Rect(17.0, profile.Top + HungerSurvivalInset,
            width, HungerProfileHeight);
        // Leave room only for Y tick labels/title; no separate Well-Fed lane.
        var plot = new Rect(axis.Left - 2.0, frame.Top + 43.0,
            axis.Width + 12.0, 183.0);

        var area = new Rect(plot.Left + 2.0, plot.Top + 8.0,
            plot.Width - 12.0, plot.Height - 21.0);
        double X(double value) => ValueToX(value, 0.0, 100.0, area, false);
        double Y(double percent) => area.Bottom - (percent + 100.0) / 100.0 * area.Height;
        var zeroY = Y(0);
        var medY = Y(-mediumPenalty.CurrentNumber * 100.0);
        var sevY = Y(-severePenalty.CurrentNumber * 100.0);
        var baseMedY = Y(-mediumPenalty.ReferenceNumber * 100.0);
        var baseSevY = Y(-severePenalty.ReferenceNumber * 100.0);
        var lowX = X(low.CurrentNumber);
        var medX = X(medium.CurrentNumber);
        var sevX = X(severe.CurrentNumber);
        var baseLowX = X(low.ReferenceNumber);
        var baseMedX = X(medium.ReferenceNumber);
        var baseSevX = X(severe.ReferenceNumber);

        DrawCenteredText(dc, "HUNGER POINTS (0–100)", new Point(plot.Left + plot.Width / 2.0,
            frame.Top + 27.0), 9.2, text, FontWeights.Bold);
        // Separate vertical axis caption from tick values; rotation is only visual.
        var yAxisCenter = new Point(plot.Left - 52.0, area.Top + area.Height / 2.0);
        dc.PushTransform(new RotateTransform(-90.0, yAxisCenter.X, yAxisCenter.Y));
        DrawCenteredText(dc, "STAMINA RECOVERY LOSS", yAxisCenter,
            9.2, text, FontWeights.Bold);
        dc.Pop();
        foreach (var tick in new[] { -100.0, -75.0, -50.0, -25.0, 0.0 })
        {
            var yy = Y(tick);
            dc.DrawLine(new Pen(CloneWithOpacity(soft, tick == 0 ? 0.85 : 0.35),
                tick == 0 ? 1.5 : 1.0) { DashStyle = tick == 0 ? DashStyles.Solid : DashStyles.Dot },
                new Point(area.Left, yy), new Point(area.Right, yy));
            DrawRightAlignedText(dc, tick == 0 ? "0%" : $"{tick:0}%",
                new Point(plot.Left - 7.0, yy - 7.0),
                10.0, tick == 0 ? text : muted, FontWeights.SemiBold);
        }
        for (var tick = 0; tick <= 100; tick += 25)
            DrawCenteredText(dc, $"{tick}", new Point(X(tick), plot.Bottom + 17.0),
                10.0, tick == 0 || tick == 100 ? text : muted, FontWeights.SemiBold);

        // Transparent stage bands distinguish the three difficulty transitions.
        dc.DrawRectangle(CloneWithOpacity(accent, 0.035), null,
            new Rect(lowX, area.Top, Math.Max(0.0, medX - lowX), area.Height));
        dc.DrawRectangle(CloneWithOpacity(accent, 0.065), null,
            new Rect(medX, area.Top, Math.Max(0.0, sevX - medX), area.Height));
        dc.DrawRectangle(CloneWithOpacity(accent, 0.10), null,
            new Rect(sevX, area.Top, Math.Max(0.0, area.Right - sevX), area.Height));

        // Dashed grey Base shows only authored discrete effects; yellow steps
        // show active MEDIUM and SEVERE effects with no fake interpolation.
        var ghost = new Pen(CloneWithOpacity(muted, 0.72), 1.6)
            { DashStyle = DashStyles.Dash };
        var gold = new Pen(accent, 2.8);
        dc.DrawLine(ghost, new Point(baseLowX, zeroY), new Point(baseMedX, zeroY));
        dc.DrawLine(ghost, new Point(baseMedX, zeroY), new Point(baseMedX, baseMedY));
        dc.DrawLine(ghost, new Point(baseMedX, baseMedY), new Point(baseSevX, baseMedY));
        dc.DrawLine(ghost, new Point(baseSevX, baseMedY), new Point(baseSevX, baseSevY));
        dc.DrawLine(ghost, new Point(baseSevX, baseSevY), new Point(area.Right, baseSevY));
        dc.DrawLine(gold, new Point(lowX, zeroY), new Point(medX, zeroY));
        dc.DrawLine(gold, new Point(medX, zeroY), new Point(medX, medY));
        dc.DrawLine(gold, new Point(medX, medY), new Point(sevX, medY));
        dc.DrawLine(gold, new Point(sevX, medY), new Point(sevX, sevY));
        dc.DrawLine(gold, new Point(sevX, sevY), new Point(area.Right, sevY));

        // LOW moves only its hunger threshold; it has no native regen penalty.
        var lowHandle = new Point(lowX, zeroY);
        dc.DrawEllipse(panel, new Pen(muted, 1.5), new Point(baseLowX, zeroY), 6.0, 6.0);
        DrawHumanAxisHandle(dc, lowHandle, accent, panel,
            ReferenceEquals(_hoverTarget?.Parameter, low), IsSelected(low));
        AddHorizontalTarget(low, new Rect(lowX - 17.0, zeroY - 17.0, 34.0, 34.0),
            area, low.Minimum, low.Maximum);

        void StateNode(ParameterViewModel threshold, ParameterViewModel loss,
            Point now, Point reference, string name)
        {
            dc.DrawEllipse(panel, new Pen(muted, 1.5), reference, 6.0, 6.0);
            DrawHumanAxisHandle(dc, now, accent, panel,
                ReferenceEquals(_hoverTarget?.Parameter, threshold), IsSelected(threshold));
            if (threshold.IsControlEnabled && loss.IsControlEnabled)
                _hitTargets.Add(new HitTarget(threshold,
                    new Rect(now.X - 18.0, now.Y - 18.0, 36.0, 36.0),
                    area, HitKind.HungerJoint, threshold.Minimum, threshold.Maximum, false));
        }
        StateNode(medium, mediumPenalty,
            new Point(medX, medY), new Point(baseMedX, baseMedY), "MEDIUM");
        StateNode(severe, severePenalty,
            new Point(sevX, sevY), new Point(baseSevX, baseSevY), "SEVERE");

        // Source-truthful stage / threshold / onset in one compact summary;
        // at narrow widths wrap AFTER so numbers never overlap stage cells.
        var footerTop = frame.Top + 269.0;
        var stageWidth = plot.Width / 3.0;
        void StageCaption(int index, string stageName,
            ParameterViewModel threshold, ParameterViewModel? recoveryLoss)
        {
            var cell = new Rect(plot.Left + index * stageWidth,
                footerTop, stageWidth, 69.0);
            dc.PushClip(new RectangleGeometry(cell));
            var cx = cell.Left + cell.Width / 2.0;
            var elapsed = StageOnsetEstimate(threshold.CurrentNumber, rate.CurrentNumber);
            var thresholdText = $"{stageName} AT {threshold.CurrentNumber:0} pts";
            var timeText = $"AFTER {elapsed}";
            var headline = $"{thresholdText} {timeText}";
            // Match Fatigue's stage type size. Wrap once the measured headline
            // cannot fit with room for modified-number gold emphasis.
            var narrow = stageWidth < 205.0 || CreateText(headline,
                VisualControlTypography.SurvivalStageSummary,
                text, FontWeights.SemiBold).WidthIncludingTrailingWhitespace > stageWidth - 22.0;
            if (narrow)
            {
                DrawCenteredNumericChanges(dc, thresholdText,
                    new Point(cx, footerTop + 7.0),
                    VisualControlTypography.SurvivalStageSummary,
                    text, accent, FontWeights.SemiBold,
                    threshold.IsValueModifiedFromReference());
                var timeNumbers = System.Text.RegularExpressions.Regex.Matches(
                    timeText, @"\d+").Count;
                DrawCenteredNumericChanges(dc, timeText,
                    new Point(cx, footerTop + 25.0),
                    VisualControlTypography.SurvivalStageSummary,
                    text, accent, FontWeights.SemiBold,
                    Enumerable.Repeat(true, timeNumbers).ToArray());
            }
            else
            {
                var numberCount = System.Text.RegularExpressions.Regex.Matches(
                    headline, @"\d+").Count;
                var highlight = new bool[numberCount];
                if (numberCount > 0)
                    highlight[0] = threshold.IsValueModifiedFromReference();
                for (var j = 1; j < numberCount; j++)
                    highlight[j] = true;
                DrawCenteredNumericChanges(dc, headline,
                    new Point(cx, footerTop + 11.0),
                    VisualControlTypography.SurvivalStageSummary,
                    text, accent, FontWeights.SemiBold, highlight);
            }
            if (recoveryLoss is not null)
            {
                var recoveryText =
                    $"-{recoveryLoss.CurrentNumber * 100:0}% STAMINA RECOVERY";
                var splitRecovery = CreateText(recoveryText,
                    VisualControlTypography.SurvivalStageSummary,
                    text, FontWeights.SemiBold).WidthIncludingTrailingWhitespace > stageWidth - 18.0;
                if (splitRecovery)
                {
                    DrawCenteredNumericChanges(dc,
                        $"-{recoveryLoss.CurrentNumber * 100:0}% STAMINA",
                        new Point(cx, footerTop + (narrow ? 44.0 : 32.0)),
                        VisualControlTypography.SurvivalStageSummary,
                        text, accent, FontWeights.SemiBold,
                        recoveryLoss.IsValueModifiedFromReference());
                    DrawCenteredNumericChanges(dc, "RECOVERY",
                        new Point(cx, footerTop + (narrow ? 60.0 : 49.0)),
                        VisualControlTypography.SurvivalStageSummary,
                        text, accent, FontWeights.SemiBold);
                }
                else
                {
                    DrawCenteredNumericChanges(dc, recoveryText,
                        new Point(cx, footerTop + (narrow ? 49.0 : 37.0)),
                        VisualControlTypography.SurvivalStageSummary,
                        text, accent, FontWeights.SemiBold,
                        recoveryLoss.IsValueModifiedFromReference());
                }
            }
            dc.Pop();
        }
        StageCaption(0, "LOW", low, null);
        StageCaption(1, "MEDIUM", medium, mediumPenalty);
        StageCaption(2, "SEVERE", severe, severePenalty);

        // These are the same four independent native sources, now part of the
        // Hunger board. One heading supplies the shared meaning; each compact
        // slider names only its food and displays actual points removed.
        DrawCenteredText(dc, "FOOD HUNGER RELIEF",
            new Point(ActualWidth / 2.0, frame.Bottom + HungerFoodHeadingOffset),
            11.0, text, FontWeights.Bold);
        var foodColumns = ActualWidth >= 700.0 ? 2 : 1;
        var gridWidth = Math.Min(HungerFoodMaxGridWidth, Math.Max(1.0, ActualWidth - 34.0));
        var cardWidth = foodColumns == 2
            ? (gridWidth - CompactColumnGap) / 2.0
            : Math.Min(360.0, gridWidth);
        var paintedWidth = foodColumns == 2 ? gridWidth : cardWidth;
        var gridLeft = (ActualWidth - paintedWidth) / 2.0;
        var foods = new[]
        {
            (Id: "survival.breadSatiety", Name: "BREAD"),
            (Id: "survival.sausageSatiety", Name: "SAUSAGE"),
            (Id: "survival.cannedFoodSatiety", Name: "CANNED FOOD"),
            (Id: "survival.milkSatiety", Name: "CONDENSED MILK")
        };
        for (var i = 0; i < foods.Length; i++)
        {
            var card = new Rect(
                gridLeft + (i % foodColumns) * (cardWidth + CompactColumnGap),
                frame.Bottom + HungerFoodCardsOffset + (i / foodColumns) * HungerFoodRowPitch,
                cardWidth, HungerFoodCardHeight);
            DrawHorizontalTrackCard(dc, P(foods[i].Id), foods[i].Name, card,
                text, muted, border, accent, panel);
        }
    }

    // Elapsed REAL seconds from a zero-point hunger pool, assuming the
    // configured points/second is constant and no food/other effects apply.
    // Whole-second truncation preserves the source-rate arithmetic without
    // interpreting game-day duration or creating a fictitious live clock.
    private static string StageOnsetEstimate(double threshold, double pointsPerSecond)
    {
        if (threshold <= Epsilon)
            return "0 s";
        if (pointsPerSecond <= Epsilon)
            return "NEVER";

        var totalSeconds = (int)Math.Floor(Math.Max(0.0, threshold) / pointsPerSecond);
        var hours = totalSeconds / 3600;
        var minutes = totalSeconds % 3600 / 60;
        var seconds = totalSeconds % 60;
        return hours > 0
            ? $"~{hours}h {minutes}m {seconds}s"
            : $"~{minutes}m {seconds}s";
    }

    // A source-grounded tick schedule plus hypothetical raw full-health
    // depletion. This does NOT model live HP, healing, mitigation or any
    // other runtime state; all tick markers remain read-only.
    private static string StarvationElapsed(double seconds)
    {
        if (seconds < 60.0)
            return $"{seconds:0.#} s";
        var hours = (int)(seconds / 3600.0);
        var minutes = (int)((seconds % 3600.0) / 60.0);
        var remaining = seconds % 60.0;
        return hours > 0
            ? $"{hours}h {minutes}m {remaining:00.#}s"
            : $"{minutes}m {remaining:00.#}s";
    }

    private void DrawStarvationTimeline(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        DrawMasterSectionTitle(dc, "STARVATION PENALTIES", accent);
        var toggle = P("advanced.starvationMechanics");
        var delay = P("survival.starvationPenaltyDelay");
        var interval = P("survival.starvationDamageInterval");
        var damage = P("survival.starvationDamage");

        DrawMasterBundleToggle(dc, toggle, "STARVATION MECHANICS",
            text, muted, border, accent, panel);

        // Three real source-native knobs in one bounded row immediately
        // beneath the mechanics toggle; all share the existing 270° input.
        // Source values remain seconds / HP, not fictitious multipliers.
        var knobs = new (string Id, string Label, string Unit)[]
        {
            ("survival.starvationPenaltyDelay", "PENALTIES START AFTER", "SECONDS"),
            ("survival.starvationDamage", "HP DAMAGE PER TICK", "HP"),
            ("survival.starvationDamageInterval", "DAMAGE EVERY", "SECONDS")
        };
        const double knobGap = 12.0;
        var knobBankWidth = Math.Min(606.0, Math.Max(1.0, ActualWidth - 34.0));
        var knobWidth = (knobBankWidth - 2.0 * knobGap) / 3.0;
        var knobLeft = (ActualWidth - knobBankWidth) / 2.0;
        for (var i = 0; i < knobs.Length; i++)
        {
            DrawSourceKnob(dc, P(knobs[i].Id), knobs[i].Label,
                new Rect(knobLeft + i * (knobWidth + knobGap),
                    StarvationKnobsTop, knobWidth, StarvationKnobHeight),
                text, muted, border, accent, panel,
                rawReadout: true, nativeUnit: knobs[i].Unit, positivePrefix: false,
                prominent: knobs[i].Id == "survival.starvationDamage");
        }

        var previewTop = StarvationPreviewTop;
        var bankWidth = Math.Min(760.0, Math.Max(1.0, ActualWidth - 32.0));
        var preview = new Rect((ActualWidth - bankWidth) / 2.0,
            previewTop, bankWidth, StarvationPreviewHeight);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9),
            preview, 4.0, 4.0);
        DrawText(dc, "DAMAGE TICK TIMELINE",
            new Point(preview.Left + 12.0, preview.Top + 9.0),
            10.2, text, FontWeights.Bold);

        if (delay is not null && interval is not null && damage is not null)
        {
            var active = toggle?.CurrentBoolean == true;
            const int previewTicks = 3;
            // This is a three-tick SOURCE SCHEDULE, not a prediction of
            // damage after game protections, healing or other effects.
            var startSeconds = Math.Max(0.0, delay.CurrentNumber);
            var intervalSeconds = Math.Max(0.0, interval.CurrentNumber);
            var endSeconds = startSeconds + previewTicks * intervalSeconds;
            var span = Math.Max(1.0, endSeconds);
            var rawHp = previewTicks * Math.Max(0.0, damage.CurrentNumber);
            DrawRightAlignedText(dc, $"3 TICKS  /  {rawHp:0.#} RAW HP",
                new Point(preview.Right - 12.0, preview.Top + 9.0),
                9.4, active ? text : muted, FontWeights.SemiBold);

            var axis = new Rect(preview.Left + 24.0,
                preview.Top + 67.0, Math.Max(1.0, preview.Width - 48.0), 16.0);
            var y = axis.Top + axis.Height / 2.0;
            double At(double seconds)
                => axis.Left + axis.Width * Math.Clamp(seconds / span, 0.0, 1.0);
            var startX = At(startSeconds);
            var tickGap = Math.Max(0.0, At(startSeconds + intervalSeconds) - startX);

            // Phase captions are spatially grounded in their actual durations.
            // Never call the pre-tick segment SAFE: unrelated penalties can
            // still apply even before this damage-tick schedule begins.
            if (startX - axis.Left > 58.0)
                DrawCenteredText(dc, "DELAY",
                    new Point((axis.Left + startX) / 2.0, preview.Top + 33.0),
                    9.1, muted, FontWeights.SemiBold);
            if (axis.Right - startX > 118.0)
                DrawCenteredText(dc, "DAMAGE WINDOW",
                    new Point((startX + axis.Right) / 2.0, preview.Top + 33.0),
                    9.1, active ? text : muted, FontWeights.SemiBold);

            // A subdued active region and its three numbered ticks show the
            // timing rhythm without creating any draggable/CFG-backed marker.
            dc.DrawLine(new Pen(soft, 3.0),
                new Point(axis.Left, y), new Point(axis.Right, y));
            if (axis.Right > startX + Epsilon)
            {
                dc.DrawTrackedRoundedRectangle(
                    CloneWithOpacity(active ? accent : muted, active ? 0.10 : 0.07),
                    null,
                    new Rect(startX, y - 7.0, axis.Right - startX, 14.0),
                    3.0, 3.0);
                dc.DrawLine(new Pen(
                        CloneWithOpacity(active ? accent : muted, active ? .75 : .42), 2.6),
                    new Point(startX, y), new Point(axis.Right, y));
            }
            dc.DrawLine(new Pen(muted, 2.1),
                new Point(startX, y - 12.0), new Point(startX, y + 12.0));
            for (var tick = 1; tick <= previewTicks; tick++)
            {
                var seconds = startSeconds + tick * intervalSeconds;
                var x = At(seconds);
                // Keep numbered tick labels OUTSIDE the actual rail markers.
                // Compressed schedules use a single 1–3 label instead of overlaps.
                dc.DrawEllipse(active ? accent : muted, null,
                    new Point(x, y), 4.7, 4.7);
                if (tickGap >= 20.0 || tick == previewTicks)
                    DrawCenteredText(dc, tickGap < 20.0 ? "1–3" :
                        tick.ToString(CultureInfo.InvariantCulture),
                        new Point(x, preview.Top + 49.0),
                        10.0, active ? text : muted, FontWeights.Bold);
                // Suppress closely packed intermediate timestamp captions;
                // the native controls still show the exact interval.
                if (tick == previewTicks || tickGap >= 45.0)
                    DrawCenteredText(dc, $"{seconds:0.#} s",
                        new Point(x, preview.Top + 91.0),
                        9.2, muted, FontWeights.Normal);
            }
            DrawText(dc, "0 s", new Point(axis.Left, preview.Top + 110.0),
                9.0, muted, FontWeights.Normal);
            DrawCenteredText(dc, $"START {startSeconds:0.#} s",
                new Point(Math.Clamp(startX, axis.Left + 65.0, axis.Right - 55.0),
                    preview.Top + 110.0),
                9.0, muted, FontWeights.SemiBold);

            // RAW time-to-zero from configured FULL HP; never a live death timer.
            var perTick = Math.Max(0.0, damage.CurrentNumber);
            var capacity = _starvationMaxHp?.CurrentNumber;
            var hasCapacity = capacity is > 0.0;
            var hasCountdown = hasCapacity && perTick > Epsilon && intervalSeconds > Epsilon;
            var lethalTicks = hasCountdown
                ? (long)Math.Ceiling(capacity!.Value / perTick) : 0L;
            var elapsed = startSeconds + lethalTicks * intervalSeconds;

            // One centered read-only sentence in the original 41-DIP slot.
            // It is a hypothetical raw full-HP estimate, not a live death timer.
            var hud = new Rect(preview.Left + 12.0, preview.Top + 127.0,
                Math.Max(1.0, preview.Width - 24.0), 41.0);
            const string prefix = "STARVATION KILLS IN ";
            const string connector = " TICKS AFTER ";
            var tickCountText = hasCountdown
                ? lethalTicks.ToString(CultureInfo.InvariantCulture) : "—";
            var timeText = hasCountdown ? $"~{StarvationElapsed(elapsed)}"
                : !hasCapacity ? "HP N/A"
                : perTick <= Epsilon ? "NO HP DAMAGE" : "NO TIMER";
            var summary = prefix + tickCountText + connector + timeText;
            var summaryText = CreateText(summary, 10.8, active ? text : muted,
                FontWeights.Bold, Math.Max(1.0, hud.Width - 16.0));
            if (active && hasCountdown)
            {
                summaryText.SetForegroundBrush(accent, prefix.Length, tickCountText.Length);
                summaryText.SetFontSize(14.5, prefix.Length, tickCountText.Length);
                var timeOffset = prefix.Length + tickCountText.Length + connector.Length;
                // Only the digits of ~1h 5m 20s are big and gold; h / m / s stay plain.
                foreach (System.Text.RegularExpressions.Match token in
                    System.Text.RegularExpressions.Regex.Matches(timeText, @"\d+(?:\.\d+)?"))
                {
                    summaryText.SetForegroundBrush(accent, timeOffset + token.Index, token.Length);
                    summaryText.SetFontSize(19.0, timeOffset + token.Index, token.Length);
                }
            }
            dc.DrawText(summaryText,
                new Point(hud.Left + (hud.Width - summaryText.WidthIncludingTrailingWhitespace) / 2.0,
                    hud.Top + (hud.Height - summaryText.Height) / 2.0));
        }

        // The remaining two independent native sliders occupy one compact
        // row even below MasterCardBank's unrelated 672-DIP breakpoint.
        var effects = new (string Id, string Label, Func<double, string> Format)[]
        {
            ("survival.starvationStaminaDrain", "STARVATION ACTION COST", MasterPositivePercent),
            ("survival.starvationHealthRegenPenalty", "HEALTH RECOVERY BLOCKED", MasterPercent)
        };
        const double effectGap = 12.0;
        var effectWidth = Math.Min(370.0,
            Math.Max(1.0, (ActualWidth - 32.0 - effectGap) / 2.0));
        var effectsLeft = (ActualWidth - 2.0 * effectWidth - effectGap) / 2.0;
        for (var i = 0; i < effects.Length; i++)
            DrawMasterNativeCard(dc, P(effects[i].Id),
                effects[i].Label, effects[i].Format,
                new Rect(effectsLeft + i * (effectWidth + effectGap),
                    StarvationEffectsTop, effectWidth, 80.0),
                text, muted, border, soft, accent, panel);
    }

    // Original GameData/EffectPrototypes.cfg ValueMin/ValueMax pairs,
    // verified 1:1 against the shipping CFG writer baseline. These are
    // damage-effect source values, NOT damage-per-second or exposure thresholds.
    // The 11th DEADLY prototype has its own value (20), lower than L10
    // (38.67); show it separately rather than claiming monotonic progression.
    private static readonly (string Label, string Prototype, double SourceDamage)[]
        RadiationDamageStages =
    {
        ("LIGHT", "LightRadiationDamage", 0.2),
        ("MED", "MediumRadiationDamage", 0.3),
        ("STRONG", "StrongRadiationDamage", 0.48),
        ("4", "RadiationLevel4Damage", 0.816),
        ("5", "RadiationLevel5Damage", 1.468),
        ("6", "RadiationLevel6Damage", 2.2),
        ("7", "RadiationLevel7Damage", 4.18),
        ("8", "RadiationLevel8Damage", 8.37),
        ("9", "RadiationLevel9Damage", 17.58),
        ("10", "RadiationLevel10Damage", 38.67),
        ("DEADLY", "DeadlyRadiationDamage", 20),
    };

    private const double RadiationProfileTop = 241.0;
    private const double RadiationProfileHeight = 388.0;
    // Lift the enlarged 142-DIP bezel to leave room for the RAD readout.
    private const double RadiationDialCenterY = 183.0;
    private const double RadiationDialTrackRadius = 122.0;
    private const double RadiationControlsNarrowHeight = 272.0;
    private const double RadiationGap = 12.0;
    private static bool RadiationWide(double width) => width >= 800.0;
    private static double RadiationBoardHeight(double width)
        => RadiationProfileTop + RadiationProfileHeight
            + (RadiationWide(width) ? 0.0
                : RadiationGap + RadiationControlsNarrowHeight) + RadiationGap;

    // Max HP is read only from Health: never an editable Radiation member.
    private double RadiationModelMaxHp => Math.Max(1.0, _radiationMaxHp?.CurrentNumber ?? 100.0);

    // Original threshold-to-prototype mapping. RAD=0 has no HP damage;
    // LIGHT starts at 1, and the special DEADLY prototype starts at 99.
    private static int RadiationStageIndex(double rad)
    {
        if (rad < 1.0) return -1;
        var index = 0;
        foreach (var threshold in RadiationRingThresholds)
            if (rad >= threshold) index++;
        return Math.Min(index, RadiationDamageStages.Length - 1);
    }

    private double RadiationDamageAtLevel(double level)
    {
        var index = RadiationStageIndex(level);
        var damageScale = Math.Max(0.0, P("survival.radiationDamage")?.CurrentNumber ?? 0.0);
        return index < 0 ? 0.0 : RadiationDamageStages[index].SourceDamage * damageScale;
    }

    // A fixed-level full-HP estimate only. Permanent-effect runtime cadence is
    // unverified; one damage charge/second and no protection/healing are assumed.
    private double RadiationTimeToZeroHp()
    {
        var damagePerAssumedCharge = RadiationDamageAtLevel(_radLevel);
        return damagePerAssumedCharge <= Epsilon
            ? double.PositiveInfinity
            : Math.Ceiling(RadiationModelMaxHp / damagePerAssumedCharge);
    }

    private static string RadiationTime(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0.0) return "N/A";
        if (seconds < 60.0)
            return seconds.ToString("0.#", CultureInfo.InvariantCulture) + " s";
        var min = (long)Math.Floor(seconds / 60.0);
        if (min < 60)
            return min.ToString(CultureInfo.InvariantCulture) + "m "
                + (seconds - min * 60.0).ToString("0", CultureInfo.InvariantCulture) + "s";
        return (min / 60).ToString(CultureInfo.InvariantCulture) + "h "
            + (min % 60).ToString("00", CultureInfo.InvariantCulture) + "m";
    }

    private void AdjustRadiationLevel(int step)
    {
        _radLevel = Math.Clamp(_radLevel + step, 0.0, 100.0);
        _radRingFocus = true;
        InvalidateVisual();
    }

    private void ScrubRadiationRing(Point point)
    {
        var ring = RadiationRingRect();
        var center = new Point(ring.Left + ring.Width / 2.0, ring.Top + RadiationDialCenterY);
        var angle = Math.Atan2(point.Y - center.Y, point.X - center.X) + Math.PI / 2.0;
        if (angle < 0.0) angle += Math.PI * 2.0;
        // Twelve o'clock means 0 on initial click, and 100 after a full
        // clockwise turn while the ring drag is captured.
        var level = Math.Clamp(Math.Round(angle * 100.0 / (Math.PI * 2.0)), 0.0, 100.0);
        if (_radRingHadScrub)
        {
            var previous = _radLevel;
            if (previous >= 95.0 && level <= 5.0)
                _radRingCompleted = true;
            else if (!_radRingCompleted && previous <= 5.0 && level >= 95.0)
                level = 0.0;
        }
        if (_radRingCompleted && level < 95.0)
            level = 100.0;
        else if (_radRingCompleted && level < 100.0)
            _radRingCompleted = false;
        _radLevel = level;
        _radRingHadScrub = true;
        InvalidateVisual();
        _radRingFocus = true;
    }

    private bool RadiationRingHit(Point point)
    {
        if (Family != "RadiationBalance") return false;
        var ring = RadiationRingRect();
        var dx = point.X - ring.Left - ring.Width / 2.0;
        var dy = point.Y - ring.Top - RadiationDialCenterY;
        var distance = Math.Sqrt(dx * dx + dy * dy);
        // This is the visible 13-DIP main track, not a disconnected
        // second outer ring. Give the player a modest drag tolerance.
        return distance >= 108.0 && distance <= 136.0;
    }

    private Rect RadiationRingRect()
    {
        var width = Math.Max(1.0, ActualWidth - 32.0);
        return new Rect(16.0, RadiationProfileTop,
            RadiationWide(ActualWidth) ? (width - RadiationGap) / 2.0 : width,
            RadiationProfileHeight);
    }

    private Rect RadiationControlsRect()
    {
        var ring = RadiationRingRect();
        return RadiationWide(ActualWidth)
            ? new Rect(ring.Right + RadiationGap, ring.Top, ring.Width, ring.Height)
            : new Rect(16.0, ring.Bottom + RadiationGap,
                Math.Max(1.0, ActualWidth - 32.0), RadiationControlsNarrowHeight);
    }

    // Authentic RadiationMechanics stage thresholds (read-only CFG facts).
    // 0..100 RAD maps to exactly one complete clockwise revolution.
    private static readonly double[] RadiationRingThresholds =
    {
        10.0, 20.0, 30.0, 40.0, 50.0,
        60.0, 70.0, 80.0, 90.0, 99.0
    };

    private static Point RadiationRingPoint(Point center, double radius, double rad)
    {
        var angle = rad / 100.0 * Math.PI * 2.0 - Math.PI / 2.0;
        return new Point(center.X + radius * Math.Cos(angle),
            center.Y + radius * Math.Sin(angle));
    }

    private static void DrawRadiationRingSector(
        DrawingContext dc, Point center, double radius,
        double startRad, double endRad, Brush ink)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(RadiationRingPoint(center, radius, startRad),
                isFilled: false, isClosed: false);
            ctx.ArcTo(RadiationRingPoint(center, radius, endRad),
                new Size(radius, radius), 0.0,
                isLargeArc: endRad - startRad > 50.0,
                SweepDirection.Clockwise, isStroked: true,
                isSmoothJoin: false);
        }
        geometry.Freeze();
        dc.DrawGeometry(null, new Pen(ink, 13.0), geometry);
    }

    // The game's lower-left HUD radiation dial inspires this in-tool inspector.
    // Thirty-two short teeth follow one exact 0..100 circular scale, while
    // the underlying pointer mapping and CFG stage thresholds stay continuous.
    private const int RadiationHudSegments = 32;
    private const int RadiationHudTickStep = 10; // even HUD ticks, independent of CFG stages
    private const double RadiationHudSegmentGap = 0.36; // RAD units per tooth gap

    private static void DrawRadiationHudSegments(
        DrawingContext dc, Point center, double rad, Brush inactive, Brush active)
    {
        const double radius = RadiationDialTrackRadius;
        var pitch = 100.0 / RadiationHudSegments;
        for (var i = 0; i < RadiationHudSegments; i++)
        {
            var first = i * pitch + RadiationHudSegmentGap / 2.0;
            var last = (i + 1) * pitch - RadiationHudSegmentGap / 2.0;
            DrawRadiationRingSector(dc, center, radius, first, last, inactive);
            var litEnd = Math.Min(last, rad);
            // Partial last tooth preserves each integer RAD; never quantize
            // the actual selection to the number of decorative HUD teeth.
            if (litEnd > first + Epsilon)
                DrawRadiationRingSector(dc, center, radius, first, litEnd, active);
        }
    }

    private static Point RadiationHudPolar(Point center, double radius, double degrees)
    {
        var radians = degrees * Math.PI / 180.0;
        return new Point(center.X + radius * Math.Cos(radians),
            center.Y + radius * Math.Sin(radians));
    }

    // Three solid vanes and a slightly larger central hub.
    // Leave a narrow, visible radial gap between the hub and each vane.
    // No perforations, holes, pin dots, numbers or imported game asset.
    private static void DrawRadiationHudTrefoil(
        DrawingContext dc, Point center, Brush symbol)
    {
        const double inner = 27.0;
        const double outer = 96.0;
        for (var blade = 0; blade < 3; blade++)
        {
            // Upper-left, upper-right and bottom; each vane stops before the hub.
            var angle = -150.0 + blade * 120.0;
            var from = angle - 33.0;
            var to = angle + 33.0;
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(RadiationHudPolar(center, inner, from),
                    isFilled: true, isClosed: true);
                ctx.LineTo(RadiationHudPolar(center, outer, from), true, false);
                ctx.ArcTo(RadiationHudPolar(center, outer, to),
                    new Size(outer, outer), 0.0, false,
                    SweepDirection.Clockwise, true, false);
                ctx.LineTo(RadiationHudPolar(center, inner, to), true, false);
                ctx.ArcTo(RadiationHudPolar(center, inner, from),
                    new Size(inner, inner), 0.0, false,
                    SweepDirection.Counterclockwise, true, false);
            }
            geometry.Freeze();
            dc.DrawGeometry(symbol,
                new Pen(CloneWithOpacity(Brushes.Black, 0.28), 0.75), geometry);
        }
        // Solid 23-DIP center; 27-DIP vane roots leave a 4-DIP gap.
        dc.DrawEllipse(symbol, null, center, 23.0, 23.0);
    }

    // Native ACCUMULATION RATE, RECOVERY, HP DAMAGE remain the only CFG-editable knobs.
    // The full-circle preview is independently scrubbable, never a game reading.
    private void DrawRadiationBalance(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        DrawHeader(dc, "RADIATION SYSTEM", string.Empty, text, muted, accent);
        // HP DAMAGE is the central hero knob. The two smaller source-native
        // knobs remain symmetrical; all three retain their own CFG bindings.
        var sources = new (string Id, string Label)[]
        {
            ("survival.radiationAccumulation", "ACCUMULATION RATE"),
            ("survival.radiationDamage", "HP DAMAGE"),
            ("survival.radiationRecovery", "RECOVERY")
        };
        const double gap = 12.0;
        const double centerExtra = 18.0;
        var bankWidth = Math.Min(606.0, ActualWidth - 34.0);
        var sideWidth = (bankWidth - gap * 2.0 - centerExtra) / 3.0;
        var left = (ActualWidth - bankWidth) / 2.0;
        for (var i = 0; i < sources.Length; i++)
        {
            var source = sources[i];
            var hero = i == 1;
            var knobWidth = sideWidth + (hero ? centerExtra : 0.0);
            var knobLeft = left + i * (sideWidth + gap)
                + (i == 2 ? centerExtra : 0.0);
            DrawSourceKnob(dc, P(source.Id), source.Label,
                new Rect(knobLeft, 49.0, knobWidth, hero ? 188.0 : 181.0),
                text, muted, border, accent, panel,
                rateReadout: source.Id == "survival.radiationRecovery",
                prominent: hero);
        }

        var profile = RadiationRingRect();
        // Borderless grouping fill: keep the current card geometry.
        dc.DrawTrackedRoundedRectangle(panel, null, profile, 4.0, 4.0);
        var damage = P("survival.radiationDamage");
        if (damage is null)
            return;

        var center = new Point(profile.Left + profile.Width / 2.0,
            profile.Top + RadiationDialCenterY);
        const double radius = RadiationDialTrackRadius;
        var currentRad = _radLevel;

        // Recessed matte bezel with restrained instrumentation. The dial
        // reads like the game's HUD symbol rather than a technical chart.
        // The 122-DIP outer tooth track is the sole RAD input (hit 108..136).
        dc.DrawEllipse(CloneWithOpacity(soft, 0.12),
            new Pen(CloneWithOpacity(border, 0.9), 1.3),
            center, 142.0, 142.0);
        dc.DrawEllipse(CloneWithOpacity(panel, 0.97),
            new Pen(CloneWithOpacity(muted, 0.46), 1.8),
            center, 136.0, 136.0);
        dc.DrawEllipse(null, new Pen(CloneWithOpacity(soft, 0.42), 1.0),
            center, 109.0, 109.0);
        dc.DrawEllipse(CloneWithOpacity(soft, 0.06),
            new Pen(CloneWithOpacity(border, 0.70), 1.0),
            center, 102.0, 102.0);

        // Exact level is 0..100: the 32 teeth are visual feedback, not quantization.
        // Draw the filled portion of the last tooth instead of snapping
        // radiation/thresholds to the segment count.
        DrawRadiationHudSegments(dc, center, currentRad,
            CloneWithOpacity(muted, 0.56), accent);
        // 0 RAD displays no lit segment and no highlighted cursor.
        if (currentRad > 0.0)
            dc.DrawEllipse(accent, new Pen(panel, 1.5),
                RadiationRingPoint(center, radius, currentRad), 4.1, 4.1);

        // Unnumbered HUD ticks every 10 RAD, evenly spaced from 10 to 100.
        // CFG thresholds remain original, including DEADLY at 99 RAD.
        for (var tick = 10; tick <= 100; tick += RadiationHudTickStep)
        {
            // Each decade marker lights once the preview reaches it.
            dc.DrawLine(new Pen(currentRad >= tick ? accent : muted,
                    tick == 100 ? 2.0 : 1.2),
                RadiationRingPoint(center, 137.0, tick),
                RadiationRingPoint(center, tick == 100 ? 147.0 : 144.0,
                    tick));
        }

        DrawRadiationHudTrefoil(dc, center, CloneWithOpacity(text, 0.82));
        DrawRadiationControls(dc, text, muted, soft, accent, panel);
    }

    // Preview-only RAD selection. No field accumulation model or playback.
    // The time estimate assumes constant RAD, full HP, no healing or mitigation,
    // and one radiation damage charge each second (unverified in engine).
    private void DrawRadiationControls(
        DrawingContext dc, Brush text, Brush muted,
        Brush soft, Brush accent, Brush panel)
    {
        var area = RadiationControlsRect();
        var wide = RadiationWide(ActualWidth);
        dc.DrawTrackedRoundedRectangle(panel, null, area, 4.0, 4.0);
        var index = RadiationStageIndex(_radLevel);
        // 0 RAD = level 0; 1–9 = level 1; ... 90–98 = level 10;
        // DEADLY at 99–100 RAD = level 11. Read-only preview stage.
        var level = index + 1;
        var damage = RadiationDamageAtLevel(_radLevel);
        var modified = P("survival.radiationDamage")?.IsValueModifiedFromReference() ?? false;
        var eta = RadiationTimeToZeroHp();
        // One numeric RAD readout, as the large yellow right-side headline.
        // Constrain each line to the panel: narrow layouts must not bleed
        // into the page or turn long death estimates into multi-line text.
        var contentWidth = Math.Max(1.0, area.Width - 32.0);
        void DrawStat(string value, double y, double fontSize, Brush ink, FontWeight weight)
        {
            dc.DrawText(CreateText(value, fontSize, ink, weight, contentWidth),
                new Point(area.Left + 16.0, area.Top + y));
        }

        DrawStat("RADS ACCUMULATED", wide ? 46.0 : 16.0,
            11.5, muted, FontWeights.SemiBold);
        DrawStat(_radLevel.ToString("0", CultureInfo.InvariantCulture) + " RAD",
            wide ? 76.0 : 43.0, 29.0, accent, FontWeights.Bold);
        // Keep LEVEL muted, with a larger yellow number aligned on its baseline.
        var levelPrefix = CreateText("LEVEL ", 13.5, muted,
            FontWeights.SemiBold, contentWidth);
        var levelNumber = CreateText(level.ToString(CultureInfo.InvariantCulture),
            22.0, accent, FontWeights.Bold, contentWidth);
        var levelPosition = new Point(area.Left + 16.0,
            area.Top + (wide ? 117.0 : 81.0));
        dc.DrawText(levelPrefix, levelPosition);
        dc.DrawText(levelNumber, new Point(levelPosition.X + levelPrefix.Width + 12.0,
            levelPosition.Y - 6.0));

        DrawStat("DAMAGE PER TICK", wide ? 165.0 : 115.0,
            11.5, muted, FontWeights.SemiBold);
        DrawStat(damage.ToString("0.###", CultureInfo.InvariantCulture),
            wide ? 192.0 : 140.0, 29.0,
            modified ? ReadoutInk.Numbers(accent, text) : text, FontWeights.Bold);

        // Only show estimated elapsed time under DEAD AFTER.
        // One charge/second is a preview assumption, not verified gameplay.
        // At zero effective damage, never claim a lethal countdown.
        var hasDeathEstimate = double.IsFinite(eta);
        DrawStat(hasDeathEstimate ? "DEAD AFTER" : "DEATH ESTIMATE",
            wide ? 244.0 : 180.0, 11.5, muted, FontWeights.SemiBold);
        if (hasDeathEstimate)
        {
            // One prominent time readout, not a duplicated tick count.
            DrawStat("~" + RadiationTime(eta),
                wide ? 273.0 : 199.0, 29.0, accent, FontWeights.Bold);
        }
        else
        {
            DrawStat("NO RAD DAMAGE", wide ? 286.0 : 215.0,
                25.0, text, FontWeights.Bold);
        }
    }

    // The six persisted stash channels scale original native Weight only.
    // Selection Chance is never normalized, combined, or invented here.
    private static readonly Brush[] StashMixPalette =
    {
        new SolidColorBrush(Color.FromRgb(0xF4, 0xC1, 0x3C)), // Ammo
        new SolidColorBrush(Color.FromRgb(0x53, 0xCC, 0x9F)), // Medical
        new SolidColorBrush(Color.FromRgb(0xF0, 0x93, 0x4D)), // Food
        new SolidColorBrush(Color.FromRgb(0x67, 0xB6, 0xE7)), // Drinks
        new SolidColorBrush(Color.FromRgb(0xE9, 0x68, 0x64)), // Grenades
        new SolidColorBrush(Color.FromRgb(0xB6, 0x96, 0xE9))  // Coupons
    };

    private static readonly Brush[] StashMedicalPalette =
    {
        new SolidColorBrush(Color.FromRgb(0xCD, 0xB9, 0x9A)), // Bandages
        new SolidColorBrush(Color.FromRgb(0xE9, 0x91, 0x4F)), // Medkits
        new SolidColorBrush(Color.FromRgb(0x62, 0xB8, 0xE4)), // Army Medkits
        new SolidColorBrush(Color.FromRgb(0xAA, 0x85, 0xD9))  // Anti-Rad
    };

    // BASIC is a visual home for the six GLOBAL category weights.
    // Exactly as in Breakable Boxes, native pools are shown separately:
    // percentages mean relative selection INSIDE one native Weight group,
    // never a synthetic chance to find an item in a physical stash.
    private void DrawStashContentMix(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "STASH LOOT MIX", "", text, muted, accent);
        var width = Math.Min(778.0, Math.Max(1.0, ActualWidth - 30.0));
        var left = (ActualWidth - width) / 2.0;
        var wide = width >= 670.0;

        // Row 1: the three amount / abundance controls that change how much
        // you get, not the odds below: supply reduction, ammo amount (one
        // value mirrored to all tiers by the VM) and the Basic RGD-5 amount.
        // Row 2: BLUE BOX REDUCTION, same compact cell, under SUPPLY REDUCTION.
        var rowGap = 10.0;
        var firstRowWidth = wide ? (width - 28.0 - 2.0 * rowGap) / 3.0 : width - 28.0;
        var narrowShift = wide ? BlueBoxRowPitch : 128.0 + BlueBoxRowPitch;
        Rect RowCell(int i) => wide
            ? new Rect(left + 14.0 + i * (firstRowWidth + rowGap), 53.0, firstRowWidth, 56.0)
            : new Rect(left + 14.0, 53.0 + i * 64.0, firstRowWidth, 56.0);
        DrawStashNativeRollControl(dc, "loot.genericStashReduction",
            "SUPPLY REDUCTION", 1, RowCell(0),
            text, muted, border, accent, panel);
        DrawStashNativeRollControl(dc, "loot.cheapStashAmmoQuantity",
            "AMMO AMOUNT", 0, RowCell(1),
            text, muted, border, accent, panel,
            percentage: false, multiplier: true);
        DrawStashNativeRollControl(dc, "loot.cheapStashGrenadeQuantity",
            "RGD-5 AMOUNT · BASIC", 4, RowCell(2),
            text, muted, border, accent, panel, percentage: false);
        var blueRow = wide
            ? new Rect(left + 14.0, 53.0 + BlueBoxRowPitch, firstRowWidth, 56.0)
            : RowCell(3);
        DrawStashNativeRollControl(dc, "loot.blueBoxSupplyReduction",
            "BLUE BOX REDUCTION", 1, blueRow,
            text, muted, border, accent, panel);

        // What a stash holds, per tier, after every control below.
        var oddsTop = 121.0 + narrowShift;
        DrawStashOdds(dc, new Rect(left, oddsTop, width, StashOddsHeight),
            text, muted, border, accent, panel);

        // Every odds cell's own control, in the same rows and columns.
        var controlsTop = oddsTop + StashOddsHeight + 8.0;
        DrawStashControlGrid(dc, new Rect(left, controlsTop, width, StashControlsHeight),
            text, muted, border, accent, panel);
    }

    // Native selectors are separate sources: Chance is never a normalized
    // four-medical-item share; Weight only competes within each actual group.
    private static bool IsMedicalPriorityWeight(ParameterViewModel parameter)
        => parameter.Id is "loot.stashMedicalBandageBias"
            or "loot.stashMedicalMedkitBias"
            or "loot.stashMedicalArmyMedkitBias";

    private static readonly (string Sid, string Label, string Id)[] StashMedicalItems =
    {
        ("Bandage", "BANDAGES", "loot.stashMedicalBandageChanceScale"),
        ("Medkit", "MEDKITS", "loot.stashMedicalMedkitChanceScale"),
        ("ArmyMedkit", "ARMY MEDKITS", "loot.stashMedicalArmyMedkitChanceScale"),
        ("AntiRad", "ANTI-RAD", "loot.stashMedicalAntiRadChanceScale")
    };

    private const double StashMedicalOddsHeight = 134.0;
    private const double StashMedicalCellHeight = 48.0;

    // MEDICAL COMPOSITION, same grammar as STASH LOOT MIX: what a stash holds
    // per item, then ONE "keep X% of game odds" control per item (it drives
    // the mirrored native Chance scale and Weight factor), then quantities.
    private void DrawStashMedicalComposition(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "MEDICAL COMPOSITION", "", text, muted, accent);
        var width = Math.Min(778.0, Math.Max(1.0, ActualWidth - 30.0));
        var left = (ActualWidth - width) / 2.0;
        var wide = width >= 670.0;

        // ---- ODDS PER STASH · MEDS ----------------------------------------
        var odds = new Rect(left, 40.0, width, StashMedicalOddsHeight);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .65),
            new Pen(CloneWithOpacity(border, .61), .9), odds, 4.0, 4.0);
        dc.DrawText(CreateText("ODDS PER STASH · MEDS", 11.4, text, FontWeights.Bold),
            new Point(left + 12.0, odds.Top + 8.0));
        DrawRightAlignedText(dc,
            $"{SelectedReferenceDifficulty?.ToUpperInvariant()} · ALL RANKS",
            new Point(odds.Right - 12.0, odds.Top + 9.0), 9.4, muted, FontWeights.SemiBold);
        var sids = StashMedicalItems.Select(item => item.Sid).ToArray();
        var current = CurrentStashEffectiveState(StashDifficultySid());
        var reference = ReferenceStashEffectiveState();
        var now = StashOddsTiers.Select(t => StashItemOdds(current, t, sids)).ToArray();
        var was = StashOddsTiers.Select(t => StashItemOdds(reference, t, sids)).ToArray();
        // Three tier columns plus SMART: the SmartLoot medicine set most
        // regular stashes also carry (range = low need → high need).
        var smartNow = StashSmartMedicineOdds(current, sids);
        var smartWas = StashSmartMedicineOdds(reference, sids);
        const double labelWidth = 104.0;
        var (gridLeft, columnWidth, columnGap) = StashOddsColumns(odds, labelWidth);
        var headerY = odds.Top + 30.0;
        for (var t = 0; t < 4; t++)
            DrawText(dc, t < 3 ? StashOddsTierLabels[t] : "SMART",
                new Point(gridLeft + t * (columnWidth + columnGap), headerY),
                9.4, muted, FontWeights.Bold);
        for (var k = 0; k < StashMedicalItems.Length; k++)
        {
            var y = headerY + 18.0 + k * 20.0;
            dc.DrawRectangle(StashMedicalPalette[k], null, new Rect(left + 12.0, y + 3.0, 3.0, 11.0));
            DrawText(dc, StashMedicalItems[k].Label, new Point(left + 20.0, y),
                10.0, text, FontWeights.SemiBold);
            for (var t = 0; t < 3; t++)
            {
                var x = gridLeft + t * (columnWidth + columnGap);
                if (!StashItemAuthored(StashOddsTiers[t], StashMedicalItems[k].Sid, StashDifficultySid()))
                {
                    // The game never puts this item in this tier at this difficulty.
                    DrawText(dc, "—", new Point(x, y), 10.0,
                        CloneWithOpacity(muted, .7), FontWeights.SemiBold);
                    continue;
                }
                DrawStashOddsBar(dc, x, y, columnWidth, now[t][k], was[t][k],
                    StashMedicalPalette[k], text, muted, border, accent);
            }
            var smartX = gridLeft + 3.0 * (columnWidth + columnGap);
            if (smartNow.High[k] <= Epsilon && smartWas.High[k] <= Epsilon)
                DrawText(dc, "—", new Point(smartX, y), 10.0,
                    CloneWithOpacity(muted, .7), FontWeights.SemiBold);
            else
                DrawStashOddsRangeBar(dc, smartX, y, columnWidth,
                    smartNow.Low[k], smartNow.High[k], smartWas.Low[k], smartWas.High[k],
                    StashMedicalPalette[k], text, muted, border, accent);
        }

        // ---- ADJUST ODDS ----------------------------------------------------
        var columns = wide ? 4 : 2;
        var rows = (StashMedicalItems.Length + columns - 1) / columns;
        var adjust = new Rect(left, odds.Bottom + 8.0, width,
            30.0 + rows * StashMedicalCellHeight + (rows - 1) * 6.0 + 10.0);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .65),
            new Pen(CloneWithOpacity(border, .61), .9), adjust, 4.0, 4.0);
        dc.DrawText(CreateText("ADJUST ODDS", 11.4, text, FontWeights.Bold),
            new Point(left + 12.0, adjust.Top + 8.0));
        DrawRightAlignedText(dc, "100% = VANILLA",
            new Point(adjust.Right - 12.0, adjust.Top + 9.0), 9.4, muted, FontWeights.SemiBold);
        const double cellGap = 8.0;
        var cellWidth = (width - 24.0 - (columns - 1) * cellGap) / columns;
        for (var k = 0; k < StashMedicalItems.Length; k++)
        {
            var cell = new Rect(left + 12.0 + (k % columns) * (cellWidth + cellGap),
                adjust.Top + 30.0 + (k / columns) * (StashMedicalCellHeight + 6.0),
                cellWidth, StashMedicalCellHeight);
            DrawStashMedicalCell(dc, P(StashMedicalItems[k].Id), StashMedicalItems[k].Label,
                StashMedicalPalette[k], cell, text, muted, border, accent, panel);
        }

        // ---- QUANTITY ---------------------------------------------------------
        DrawText(dc, "QUANTITY", new Point(left + 12.0, adjust.Bottom + 10.0),
            10.8, text, FontWeights.Bold);
        DrawStashMedicalQuantityCards(dc, left, width, adjust.Bottom + 27.0, wide,
            text, muted, border, panel);
    }

    // Shared odds bar: category/item colour fill, grey reference tick, value
    // right (gold when it differs from the untouched value).
    private void DrawStashOddsBar(DrawingContext dc, double x, double y, double columnWidth,
        double value, double vanilla, Brush tone, Brush text, Brush muted, Brush border, Brush accent)
    {
        value = Math.Clamp(value, 0.0, 1.0);
        vanilla = Math.Clamp(vanilla, 0.0, 1.0);
        var changed = Math.Abs(value - vanilla) > 0.005;
        var number = CreateText($"{value * 100.0:0}%", 10.0,
            changed ? ReadoutInk.Numbers(accent, text) : value <= Epsilon ? muted : text, FontWeights.Bold);
        const double numberWidth = 38.0;
        var bar = new Rect(x, y + 5.0, Math.Max(1.0, columnWidth - numberWidth - 6.0), 7.0);
        dc.DrawRectangle(CloneWithOpacity(border, .30), null, bar);
        if (value > Epsilon)
            dc.DrawRectangle(CloneWithOpacity(tone, .9), null,
                new Rect(bar.Left, bar.Top, bar.Width * value, bar.Height));
        var tick = bar.Left + bar.Width * vanilla;
        dc.DrawLine(new Pen(CloneWithOpacity(muted, .75), 1.2),
            new Point(tick, bar.Top - 2.0), new Point(tick, bar.Bottom + 2.0));
        dc.DrawText(number, new Point(
            bar.Right + 6.0 + numberWidth - number.WidthIncludingTrailingWhitespace, y));
    }

    // SMART column bar: a band from the low-need to the high-need odds, the
    // reference band as a grey outline, "lo–hi%" right; only changed digits gold.
    private void DrawStashOddsRangeBar(DrawingContext dc, double x, double y, double columnWidth,
        double low, double high, double vanillaLow, double vanillaHigh, Brush tone,
        Brush text, Brush muted, Brush border, Brush accent)
    {
        low = Math.Clamp(low, 0.0, 1.0);
        high = Math.Clamp(Math.Max(low, high), 0.0, 1.0);
        vanillaLow = Math.Clamp(vanillaLow, 0.0, 1.0);
        vanillaHigh = Math.Clamp(Math.Max(vanillaLow, vanillaHigh), 0.0, 1.0);
        var changed = Math.Abs(low - vanillaLow) > 0.005 || Math.Abs(high - vanillaHigh) > 0.005;
        var label = $"{low * 100.0:0}–{high * 100.0:0}%";
        var number = CreateText(label, 10.0,
            changed ? ReadoutInk.Numbers(accent, text) : high <= Epsilon ? muted : text, FontWeights.Bold);
        const double numberWidth = 52.0;
        var bar = new Rect(x, y + 5.0, Math.Max(1.0, columnWidth - numberWidth - 6.0), 7.0);
        dc.DrawRectangle(CloneWithOpacity(border, .30), null, bar);
        if (high > Epsilon)
            dc.DrawRectangle(CloneWithOpacity(tone, .9), null, new Rect(
                bar.Left + bar.Width * low, bar.Top,
                Math.Max(1.5, bar.Width * (high - low)), bar.Height));
        foreach (var tickValue in new[] { vanillaLow, vanillaHigh })
        {
            var tick = bar.Left + bar.Width * tickValue;
            dc.DrawLine(new Pen(CloneWithOpacity(muted, .75), 1.2),
                new Point(tick, bar.Top - 2.0), new Point(tick, bar.Bottom + 2.0));
        }
        dc.DrawText(number, new Point(
            bar.Right + 6.0 + numberWidth - number.WidthIncludingTrailingWhitespace, y));
    }

    // One medical "keep X% of game odds" cell: caption + value on top, rail below.
    private void DrawStashMedicalCell(DrawingContext dc, ParameterViewModel? parameter,
        string label, Brush tone, Rect cell, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .45),
            new Pen(CloneWithOpacity(border, .45), .7), cell, 3.0, 3.0, parameter);
        if (parameter is null) return;
        var enabled = parameter.IsControlEnabled;
        dc.DrawRectangle(tone, null, new Rect(cell.Left + 7.0, cell.Top + 7.0, 3.0, 11.0));
        dc.DrawText(CreateText(label, 9.8, enabled ? text : muted, FontWeights.SemiBold,
                Math.Max(1.0, cell.Width - 64.0)),
            new Point(cell.Left + 14.0, cell.Top + 5.0));
        var digits = (parameter.CurrentNumber * 100.0).ToString("0.#",
            System.Globalization.CultureInfo.InvariantCulture);
        var number = CreateText(digits + "%", 10.6, enabled ? text : muted, FontWeights.Bold);
        if (enabled && parameter.IsValueModifiedFromReference())
            ReadoutInk.Mark(number, accent, 0, digits.Length, 10.6);
        dc.DrawText(number, new Point(cell.Right - 8.0 - number.WidthIncludingTrailingWhitespace,
            cell.Top + 4.0));
        var rail = new Rect(cell.Left + 12.0, cell.Bottom - 15.0, Math.Max(1.0, cell.Width - 24.0), 3.0);
        double X(double v) => rail.Left + rail.Width * Math.Clamp(
            (v - parameter.Minimum) / Math.Max(Epsilon, parameter.Maximum - parameter.Minimum), 0.0, 1.0);
        var cy = rail.Top + 1.5;
        dc.DrawLine(new Pen(CloneWithOpacity(border, .9), 3.0),
            new Point(rail.Left, cy), new Point(rail.Right, cy));
        dc.DrawLine(new Pen(CloneWithOpacity(enabled ? tone : muted, enabled ? .94 : .34), 3.0),
            new Point(rail.Left, cy), new Point(X(parameter.CurrentNumber), cy));
        var tick = X(parameter.ReferenceNumber);
        dc.DrawLine(new Pen(CloneWithOpacity(muted, .7), 1.2),
            new Point(tick, cy - 5.0), new Point(tick, cy + 5.0));
        var hovered = enabled && _hoverTarget?.Kind == HitKind.Horizontal
            && ReferenceEquals(_hoverTarget.Parameter, parameter);
        dc.DrawEllipse(panel, new Pen(hovered ? Brushes.White : enabled ? tone : muted,
            hovered ? 1.8 : 1.4), new Point(X(parameter.CurrentNumber), cy), 4.5, 4.5);
        AddHorizontalTarget(parameter, new Rect(rail.Left - 6.0, cell.Top + 20.0,
            rail.Width + 12.0, cell.Height - 20.0), rail, parameter.Minimum, parameter.Maximum);
    }

    // Two native source values on one shared range rail like dropped weapon
    // condition. MAX 0=stored -1 (off); MAX 5=stored 0 (native source cap).
    private static bool IsStashMedicalMin(string id)
        => id is "loot.stashMedkitMinCount" or "loot.stashArmyMedkitMinCount";

    private static bool IsStashMedicalMax(string id)
        => id is "loot.stashMedkitMaxCount" or "loot.stashArmyMedkitMaxCount";

    private static double StashMedicalMaxDisplay(double stored)
        => stored < -.5 ? 0.0 : stored < .5 ? 5.0 : Math.Clamp(stored, 0.0, 5.0);

    private static double StashMedicalMaxStore(double displayed)
        => displayed < .5 ? -1.0 : displayed >= 4.5 ? 0.0
            : Math.Clamp(Math.Round(displayed), 1.0, 4.0);

    private void DrawStashMedicalQuantityCards(
        DrawingContext dc, double left, double width, double top, bool wide,
        Brush text, Brush muted, Brush border, Brush panel)
    {
        var families = new (string Name, string Min, string Max, Brush Tone)[]
        {
            ("MEDKITS", "loot.stashMedkitMinCount", "loot.stashMedkitMaxCount",
                StashMedicalPalette[1]),
            ("ARMY MEDKITS", "loot.stashArmyMedkitMinCount",
                "loot.stashArmyMedkitMaxCount", StashMedicalPalette[2])
        };
        const double gap = 10.0;
        var columns = wide ? 2 : 1;
        var cardWidth = (width - gap * (columns - 1)) / columns;
        for (var i = 0; i < families.Length; i++)
        {
            var family = families[i];
            var x = left + (i % columns) * (cardWidth + gap);
            var y = top + (i / columns) * 132.0;
            DrawStashQuantityDualRail(dc, P(family.Min), P(family.Max),
                family.Name, new Rect(x, y, cardWidth, 122.0),
                text, muted, border, panel, family.Tone);
        }
    }

    // Same shared-rail two-endpoint grammar as NPC WEAPON CONDITION,
    // but two independent, persisted native MIN/MAX source parameters.
    private void DrawStashQuantityDualRail(
        DrawingContext dc, ParameterViewModel? min, ParameterViewModel? max,
        string name, Rect card, Brush text, Brush muted, Brush border,
        Brush panel, Brush tone)
    {
        var focused = IsSelected(min) || IsSelected(max);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, focused ? .72 : .58),
            new Pen(CloneWithOpacity(focused ? tone : border,
                focused ? .84 : .54), focused ? 1.2 : .9),
            card, 4.0, 4.0);
        dc.DrawRectangle(tone, null,
            new Rect(card.Left + 9.0, card.Top + 9.0, 3.0, 12.0));
        DrawText(dc, name, new Point(card.Left + 18.0, card.Top + 7.0),
            10.8, text, FontWeights.Bold);
        if (min is null || max is null)
        {
            DrawCenteredText(dc, "LOADING",
                new Point(card.Left + card.Width / 2.0, card.Top + 53.0),
                10.0, muted, FontWeights.SemiBold);
            return;
        }

        var minValue = Math.Clamp(Math.Round(min.CurrentNumber), 0.0, 5.0);
        var maxValue = Math.Round(StashMedicalMaxDisplay(max.CurrentNumber));
        var center = card.Left + card.Width / 2.0;
        var minReadoutX = center - 62.0;
        var maxReadoutX = center + 62.0;

        // Fixed readouts do not follow handles and cannot overlap at MIN=MAX.
        DrawCenteredText(dc, "MIN", new Point(minReadoutX, card.Top + 27.0),
            9.6, muted, FontWeights.Bold);
        DrawCenteredText(dc, "MAX", new Point(maxReadoutX, card.Top + 27.0),
            9.6, muted, FontWeights.Bold);
        DrawCenteredText(dc, minValue.ToString(CultureInfo.InvariantCulture),
            new Point(minReadoutX, card.Top + 43.0),
            13.0,
            !min.IsControlEnabled ? muted :
                min.IsValueModifiedFromReference() ? ReadoutInk.Numbers(FindBrush("AccentBrush", Brushes.Goldenrod), text) : text,
            FontWeights.SemiBold);
        DrawCenteredText(dc, maxValue.ToString(CultureInfo.InvariantCulture),
            new Point(maxReadoutX, card.Top + 43.0),
            13.0,
            !max.IsControlEnabled ? muted :
                max.IsValueModifiedFromReference() ? ReadoutInk.Numbers(FindBrush("AccentBrush", Brushes.Goldenrod), text) : text,
            FontWeights.SemiBold);
        dc.DrawLine(new Pen(CloneWithOpacity(border, .60), .8),
            new Point(center, card.Top + 28.0),
            new Point(center, card.Top + 61.0));

        var rail = new Rect(card.Left + 20.0, card.Top + 80.0,
            Math.Max(1.0, card.Width - 40.0), 12.0);
        var y = rail.Top + rail.Height / 2.0;
        var xMin = ValueToX(minValue, 0.0, 5.0, rail, false);
        var xMax = ValueToX(maxValue, 0.0, 5.0, rail, false);
        var enabled = min.IsControlEnabled && max.IsControlEnabled;
        var backPen = new Pen(CloneWithOpacity(border, .85), 3.5)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
        };
        dc.DrawLine(backPen, new Point(rail.Left, y), new Point(rail.Right, y));

        // One active range band; no fabricated whole-stash chance.
        var activePen = new Pen(enabled ? tone : muted, 4.5)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
        };
        dc.DrawLine(activePen, new Point(xMin, y), new Point(xMax, y));

        // Like NPC weapon condition, offset near-equal handles vertically so
        // both are visible and can be independently selected in two dimensions.
        var overlap = Math.Abs(xMax - xMin) < 16.0;
        var separation = overlap ? 7.0 : 0.0;
        var minPoint = new Point(xMin, y - separation);
        var maxPoint = new Point(xMax, y + separation);
        if (overlap)
        {
            var stem = new Pen(CloneWithOpacity(tone, .80), 1.5);
            dc.DrawLine(stem, minPoint, new Point(xMin, y));
            dc.DrawLine(stem, maxPoint, new Point(xMax, y));
        }
        foreach (var handle in new[] { (Parameter: min, Position: minPoint),
                     (Parameter: max, Position: maxPoint) })
        {
            var hovered = enabled
                && _hoverTarget is { Kind: HitKind.Horizontal } target
                && ReferenceEquals(target.Parameter, handle.Parameter);
            // The shared generic glow assumes CurrentNumber uses the display
            // scale and the rail center. Medical MAX instead stores -1/0
            // sentinels and overlapping handles can be offset by +/-7 DIP.
            // Follow the exact point used to paint the hovered handle.
            if (hovered)
                ControlHoverGlow.Draw(dc, handle.Position,
                    Application.Current?.TryFindResource("AccentBrush") as Brush ?? tone,
                    hovered: true);
            dc.DrawEllipse(panel,
                new Pen(hovered ? Brushes.White : enabled ? tone : muted,
                    hovered ? 2.8 : 1.8),
                handle.Position, 6.5, 6.5);
            dc.DrawEllipse(enabled ? tone : muted, null,
                handle.Position, 2.3, 2.3);
        }

        // Nearest-handle FindTarget disambiguates these identical hit regions
        // and the drag continues to own its original native source parameter.
        var fullHit = new Rect(rail.Left - 14.0, y - 19.0,
            rail.Width + 28.0, 38.0);
        AddHorizontalTarget(min, fullHit, rail, 0.0, 5.0);
        AddHorizontalTarget(max, fullHit, rail, 0.0, 5.0);

        DrawText(dc, "0", new Point(rail.Left, card.Bottom - 19.0),
            9.5, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, "5",
            new Point(rail.Right, card.Bottom - 19.0),
            9.5, muted, FontWeights.Normal);
    }

    // Bonus Gear uses the writer's same 0.1x integer weight precision.
    // These are fractions of authored relative CLASS weight, not physical
    // stash drop odds or the final two-without-replacement pick frequency.
    private static double[] StashGearWeightShares(IReadOnlyList<double> raw)
    {
        var ticks = raw.Select(value => Math.Clamp(
            (int)Math.Round(value * 10.0), 0, 30)).ToArray();
        var total = ticks.Sum();
        return ticks.Select(value => total == 0 ? 0.0 :
            (double)value / total).ToArray();
    }

    private static readonly Brush[] StashGearMixPalette =
    {
        new SolidColorBrush(Color.FromRgb(0xE8, 0xA0, 0x54)), // Weapons
        new SolidColorBrush(Color.FromRgb(0x66, 0xAE, 0xD8)), // Armor
        new SolidColorBrush(Color.FromRgb(0x61, 0xC9, 0x99)), // Artifacts
        new SolidColorBrush(Color.FromRgb(0xAC, 0x94, 0xDE))  // Attachments
    };

    // Actor coverage is a build-time subset; four compact category knobs
    // set relative distribution weights, not physical drop percentages.
    private void DrawStashGear(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush accent, Brush panel)
    {
        DrawHeader(dc, "EXTRA STASH GEAR", "", text, muted, accent);
        var width = Math.Min(630.0, Math.Max(1.0, ActualWidth - 30.0));
        var left = (ActualWidth - width) / 2.0;
        DrawTogglePill(dc, P("loot.stashGearEnabled"), "ENABLE EXTRA GEAR",
            new Rect(left + 2.0, 52.0, Math.Min(252.0, width - 4.0), 30.0),
            text, muted, border, accent, panel);

        var coverage = P("loot.stashGearCoveragePercent");
        if (coverage is null) return;
        const double y = 99.0;
        DrawText(dc, "BONUS GEAR COVERAGE", new Point(left + 2.0, y),
            11.0, coverage.IsControlEnabled ? text : muted, FontWeights.SemiBold);
        DrawStashNumericReadout(dc, $"{(int)Math.Round(coverage.CurrentNumber)}%",
            new Point(left + width - 4.0, y - 1.0), 13.0,
            coverage.IsControlEnabled, coverage.IsValueModifiedFromReference(),
            text, muted, accent);

        var rail = new Rect(left + 10.0, y + 34.0, Math.Max(1.0, width - 20.0), 2.0);
        dc.DrawLine(new Pen(border, 2.0),
            new Point(rail.Left, rail.Top), new Point(rail.Right, rail.Top));
        var active = coverage.IsControlEnabled;
        var position = ValueToX(coverage.CurrentNumber, 0.0, 100.0, rail, false);
        dc.DrawLine(new Pen(active ? accent : muted, 2.0),
            new Point(rail.Left, rail.Top), new Point(position, rail.Top));
        dc.DrawEllipse(panel, new Pen(active ? accent : muted, 2.2),
            new Point(position, rail.Top), 6.5, 6.5);
        if (active)
            dc.DrawEllipse(accent, null, new Point(position, rail.Top), 2.5, 2.5);
        DrawText(dc, "0%", new Point(rail.Left, rail.Top + 12.0),
            10.0, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, "100%", new Point(rail.Right, rail.Top + 12.0),
            10.0, muted, FontWeights.Normal);
        AddHorizontalTarget(coverage,
            new Rect(rail.Left - 7.0, rail.Top - 15.0, rail.Width + 14.0, 44.0),
            rail, 0.0, 100.0);

        DrawText(dc, "BONUS PRIORITY", new Point(left + 2.0, 177.0),
            11.2, text, FontWeights.Bold);

        // Four source knobs; two rows of two when a 4-wide dial bank
        // would be too narrow for clear captions and hit targets.
        var narrowMix = width < 540.0;
        var mixColumns = narrowMix ? 2 : 4;
        var mixStrip = new Rect(left + 2.0, 194.0,
            Math.Max(1.0, width - 4.0), narrowMix ? 390.0 : 224.0);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(panel, .56),
            new Pen(CloneWithOpacity(border, .65), .9),
            mixStrip, 4.0, 4.0);

        var weights = new[]
        {
            ("loot.stashGearWeaponWeight", "WEAPONS"),
            ("loot.stashGearArmorWeight", "ARMOR"),
            ("loot.stashGearArtifactWeight", "ARTIFACTS"),
            ("loot.stashGearAttachmentWeight", "ATTACHMENTS")
        };
        const double mixGap = 8.0;
        const double mixInset = 8.0;
        var mixWidth = Math.Max(1.0,
            (mixStrip.Width - 2.0 * mixInset
                - (mixColumns - 1) * mixGap) / mixColumns);
        for (var i = 0; i < weights.Length; i++)
        {
            var cell = new Rect(mixStrip.Left + mixInset
                    + (i % mixColumns) * (mixWidth + mixGap),
                mixStrip.Top + (i / mixColumns) * 166.0, mixWidth, 166.0);
            DrawSourceKnob(dc, P(weights[i].Item1), weights[i].Item2,
                cell, text, muted, border, accent, panel,
                dialAccent: StashGearMixPalette[i], dialScale: .74);
        }

        // Read-only weight share. The color, order and label of every segment
        // are tied directly to the corresponding knob, with no extra hit zone.
        // Two class picks happen without replacement: displayed percentages
        // are relative source WEIGHTS, never actual category/drop chances.
        var shareTop = mixStrip.Top + (narrowMix ? 332.0 : 166.0);
        var shareEnabled = P("loot.stashGearEnabled")?.CurrentBoolean == true;
        var shares = StashGearWeightShares(weights.Select(channel =>
            P(channel.Item1)?.CurrentNumber ?? 0.0).ToArray());
        DrawText(dc, "PRIORITY SHARE",
            new Point(mixStrip.Left + 10.0, shareTop + 1.0),
            9.1, shareEnabled ? muted : CloneWithOpacity(muted, .55),
            FontWeights.SemiBold);
        var shareTrack = new Rect(mixStrip.Left + 10.0, shareTop + 20.0,
            Math.Max(1.0, mixStrip.Width - 20.0), 8.0);
        dc.DrawTrackedRoundedRectangle(CloneWithOpacity(border, .32), null,
            shareTrack, 2.0, 2.0);
        var shareX = shareTrack.Left;
        for (var i = 0; i < shares.Length; i++)
        {
            var segmentWidth = i == shares.Length - 1
                ? Math.Max(0.0, shareTrack.Right - shareX)
                : Math.Max(0.0, shareTrack.Width * shares[i]);
            if (shares[i] > Epsilon && segmentWidth > Epsilon)
                dc.DrawRectangle(shareEnabled ? StashGearMixPalette[i] :
                    CloneWithOpacity(muted, .25), null,
                    new Rect(shareX, shareTrack.Top, segmentWidth, shareTrack.Height));
            shareX += segmentWidth;
        }
        // The fixed legend stays readable even when a segment is zero or too
        // narrow to contain text. No hover-only information or duplicate knob.
        var shareCell = shareTrack.Width / shares.Length;
        for (var i = 0; i < shares.Length; i++)
        {
            var x = shareTrack.Left + i * shareCell;
            dc.DrawRectangle(shareEnabled ? StashGearMixPalette[i] :
                CloneWithOpacity(muted, .35), null,
                new Rect(x, shareTop + 37.0, 6.0, 6.0));
            DrawText(dc, weights[i].Item2,
                new Point(x + 9.0, shareTop + 33.0),
                narrowMix ? 8.1 : 8.8,
                shareEnabled ? text : muted, FontWeights.SemiBold);
            DrawRightAlignedText(dc, $"{shares[i] * 100.0:0.#}%",
                new Point(x + shareCell - 3.0, shareTop + 33.0),
                narrowMix ? 8.7 : 9.4, muted, FontWeights.SemiBold);
        }

        // One real CFG Chance setting, used for every optional bonus category.
        // Unlike the relative mixer weights, this slider writes PossibleItems.Chance.
        var chance = P("loot.stashGearBonusChance");
        if (chance is null) return;
        var chanceY = narrowMix ? 593.0 : 429.0;
        var chanceEnabled = chance.IsControlEnabled;
        DrawText(dc, "BONUS CHANCE · ALL ITEMS", new Point(left + 2.0, chanceY),
            11.0, chanceEnabled ? text : muted, FontWeights.SemiBold);
        DrawStashNumericReadout(dc, $"{(int)Math.Round(chance.CurrentNumber)}%",
            new Point(left + width - 4.0, chanceY - 1.0), 13.0,
            chanceEnabled, chance.IsValueModifiedFromReference(),
            text, muted, accent);
        var chanceRail = new Rect(left + 10.0, chanceY + 27.0,
            Math.Max(1.0, width - 20.0), 2.0);
        dc.DrawLine(new Pen(border, 2.0),
            new Point(chanceRail.Left, chanceRail.Top),
            new Point(chanceRail.Right, chanceRail.Top));
        var chanceX = ValueToX(chance.CurrentNumber, 0.0, 100.0, chanceRail, false);
        if (chanceEnabled)
            dc.DrawLine(new Pen(accent, 2.0),
                new Point(chanceRail.Left, chanceRail.Top),
                new Point(chanceX, chanceRail.Top));
        var chanceHover = chanceEnabled && ReferenceEquals(_hoverTarget?.Parameter, chance);
        dc.DrawEllipse(panel, new Pen(chanceHover ? Brushes.White :
            chanceEnabled ? accent : muted, chanceHover ? 2.6 : 2.0),
            new Point(chanceX, chanceRail.Top), 6.0, 6.0);
        if (chanceEnabled)
            dc.DrawEllipse(accent, null, new Point(chanceX, chanceRail.Top), 2.4, 2.4);
        DrawText(dc, "0%", new Point(chanceRail.Left, chanceRail.Top + 11.0),
            9.8, muted, FontWeights.Normal);
        DrawRightAlignedText(dc, "100%",
            new Point(chanceRail.Right, chanceRail.Top + 11.0),
            9.8, muted, FontWeights.Normal);
        AddHorizontalTarget(chance,
            new Rect(chanceRail.Left - 7.0, chanceRail.Top - 14.0,
                chanceRail.Width + 14.0, 42.0), chanceRail, 0.0, 100.0);
    }

    // The UI reads the SAME embedded ItemGenerator source templates as the
    // writer. Source categories are independent rolls; only Weight values
    // inside one exact PossibleItems branch can be normalized together.
    private static readonly Lazy<CfgWriterBaseline> StashPreviewBaseline =
        new(() => new CfgWriterBaselineService().Load());

    // Same immutable numeric snapshot as the actual CFG patch writer.
    // Preview sample is explicitly Easy for difficulty-gated Rare Coupons;
    // the branch selector for all difficulty/rank variants comes in Phase 4.
    private StashEffectiveState CurrentStashEffectiveState(string difficultySid = "Easy")
    {
        var sources = _parameters.Values.Concat(_linkedSources.Values)
            .GroupBy(p => p.Id, StringComparer.Ordinal)
            .Select(g => g.First()).ToArray();
        return new StashEffectiveState(sources,
            sources.Where(p => p.IsValueModifiedFromReference()).Select(p => p.Id),
            difficultySid).WithValues(StashPresence?.Values);
    }

    // Same value alignment and changed-digit-only gold rule on ALL Stashes
    // graphs. Units/suffixes (x, %, ITEMS) remain white even when modified.
    private void DrawStashNumericReadout(
        DrawingContext dc, string value, Point right, double size,
        bool enabled, bool modified, Brush text, Brush muted, Brush accent)
    {
        var formatted = CreateText(value, size, enabled ? text : muted,
            FontWeights.SemiBold);
        if (enabled && modified)
        {
            foreach (System.Text.RegularExpressions.Match number in
                System.Text.RegularExpressions.Regex.Matches(
                    value, @"-?\d+(?:\.\d+)?"))
                ReadoutInk.Mark(formatted, accent, number.Index, number.Length, size);
        }
        var x = Math.Min(right.X, ActualWidth - 12.0)
            - formatted.WidthIncludingTrailingWhitespace;
        dc.DrawText(formatted, new Point(x, right.Y));
    }

    // Stable native ammo-family identity shared by source knobs, each pool
    // segment and its permanent legend; never shade one gold accent four ways.
    // Index: 918 / 045 / 545 / 012. NATO/SNG reuse source-family colors.
    private static readonly Brush[] BreakableAmmoPalette =
    {
        new SolidColorBrush(Color.FromRgb(0xF4, 0xC1, 0x3C)), // 9×18 / 9×19 · amber
        new SolidColorBrush(Color.FromRgb(0x67, 0xB6, 0xE7)), // .45 ACP · blue
        new SolidColorBrush(Color.FromRgb(0x53, 0xCC, 0x9F)), // 5.45 / 5.56 · green
        new SolidColorBrush(Color.FromRgb(0xB6, 0x96, 0xE9))  // 12 Gauge · violet
    };

    // The real SNG/NATO generator pools are distinct. Their previews show the
    // normalized composition *inside* each pool, never global drop probability.
    // The preview is read-only; every family has one independent full-width editor.
    // SNG and NATO are different authored generator pools. Every colored bar
    // segment is keyed directly underneath by exact caliber and share; legend
    // swatches use the SAME opacity/brush as the segment, even at 0%.
    // SNG 9x18/9x19 maps two source rows; NATO 9x19 maps one.
    private void DrawAmmoDistribution(
        DrawingContext dc, Brush text, Brush muted, Brush border,
        Brush soft, Brush accent, Brush panel)
    {
        DrawHeader(dc, "BREAKABLE BOXES", "", text, muted, accent);
        var ammoYield = P("loot.destructibleAmmoQuantity");
        var weight918 = P("loot.ammoBoxWeight918");
        var weight045 = P("loot.ammoBoxWeight045");
        var weight545 = P("loot.ammoBoxWeight545");
        var weight012 = P("loot.ammoBoxWeight012");
        if (ammoYield is null || weight918 is null || weight045 is null ||
            weight545 is null || weight012 is null)
        {
            DrawCenteredText(dc, "Ammo distribution data unavailable.",
                new Point(ActualWidth / 2.0, 150.0),
                10.0, muted, FontWeights.Bold);
            return;
        }

        const double margin = 17.0;
        var geometry = LayoutAmmoDistribution(ActualWidth);

        // Yield sliders sit beside the preview on wide boards (stacked in a
        // compact left column) and side by side above it on narrow boards.
        DrawText(dc, "YIELD PER BOX", new Point(margin, 47.0),
            10.2, muted, FontWeights.Bold);
        DrawHorizontalTrackCard(dc, ammoYield,
            "AMMO PER BOX", geometry.AmmoYield,
            text, muted, border, accent, panel, pairedValueFormatting: true);
        DrawHorizontalTrackCard(dc, P("loot.destructibleGrenadeQuantity"),
            "GRENADES PER BOX", geometry.GrenadeYield,
            text, muted, border, accent, panel, pairedValueFormatting: true);

        // Live, source-exact read-only output for EACH of the eight
        // destructible ammo rows (ItemGeneratorPrototypes.cfg
        // DestructibleStash_AmmoSNG/NATO, all source Weight 2). Each tile shows
        // the stack range; only Ammo Yield scales it (same positive integer
        // half-up arithmetic as CfgPatchWriterService.ScalePositiveInteger).
        // The weight share lives in the single AMMO MIX card below the knobs.
        var countsModified = ammoYield.IsValueModifiedFromReference();
        var preview = geometry.Preview;
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9),
            preview, 4.0, 4.0);
        DrawText(dc, "AMMO YIELD PREVIEW",
            new Point(preview.Left + 11.0, preview.Top + 6.0),
            10.2, text, FontWeights.Bold);
        DrawRightAlignedText(dc, "ROUNDS IF ROLLED",
            new Point(preview.Right - 11.0, preview.Top + 6.0),
            9.4, muted, FontWeights.SemiBold);

        void YieldRow(string pool, double rowTop,
            (string Caliber, int MinCount, int MaxCount, ParameterViewModel Weight, int Color)[] items)
        {
            // Four entries per source pool. Cap tile width at 143 DIP and
            // center the row, so a wide host never stretches the tiles.
            const double rowInset = 11.0;
            const double poolLabelWidth = 42.0;
            const double gapToTiles = 9.0;
            const double sampleGap = 7.0;
            var innerWidth = Math.Max(1.0, preview.Width - 2.0 * rowInset);
            var tileWidth = Math.Min(143.0,
                Math.Max(1.0, (innerWidth - poolLabelWidth - gapToTiles
                    - 3.0 * sampleGap) / 4.0));
            var groupWidth = poolLabelWidth + gapToTiles
                + 4.0 * tileWidth + 3.0 * sampleGap;
            var rowLeft = preview.Left + (preview.Width - groupWidth) / 2.0;
            DrawCenteredText(dc, pool,
                new Point(rowLeft + poolLabelWidth / 2.0, rowTop + 12.0),
                10.0, muted, FontWeights.Bold);

            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var tile = new Rect(rowLeft + poolLabelWidth + gapToTiles
                        + i * (tileWidth + sampleGap),
                    rowTop, tileWidth, AmmoYieldTileHeight);
                // An individually zero-weighted ammo family cannot be
                // rolled, though its authored quantity values are retained.
                var eligible = item.Weight.CurrentNumber > Epsilon;
                dc.DrawTrackedRoundedRectangle(
                    CloneWithOpacity(panel, eligible ? 0.93 : 0.55),
                    new Pen(CloneWithOpacity(border, eligible ? 0.80 : 0.45), 0.9),
                    tile, 3.0, 3.0);
                var low = Math.Max(1, (int)Math.Floor(
                    item.MinCount * ammoYield.CurrentNumber + 0.5));
                var high = Math.Max(1, (int)Math.Floor(
                    item.MaxCount * ammoYield.CurrentNumber + 0.5));
                DrawCenteredText(dc, item.Caliber,
                    new Point(tile.Left + tile.Width / 2.0, tile.Top + 3.0),
                    9.7, muted, FontWeights.SemiBold);
                // Count + en dash is one value token; caliber digits are
                // neutral. The 1.2-DIP increase and gold apply only when
                // Ammo Yield itself differs from selected Base Preset.
                DrawCenteredText(dc, $"{low}–{high}",
                    new Point(tile.Left + tile.Width / 2.0, tile.Top + 17.0),
                    11.6,
                    countsModified ? ReadoutInk.Numbers(accent, eligible ? text : muted) : eligible ? text : muted,
                    FontWeights.SemiBold);
            }
        }

        // Center the two tile rows in the preview (it is taller on wide
        // boards, where it matches the stacked slider column).
        var rowSpace = preview.Height - 28.0 - 8.0;
        var rowGap = Math.Clamp(rowSpace - 2.0 * AmmoYieldTileHeight, 9.0, 16.0);
        var firstRowTop = preview.Top + 28.0
            + Math.Max(0.0, (rowSpace - 2.0 * AmmoYieldTileHeight - rowGap) / 2.0);
        YieldRow("SNG", firstRowTop, new[]
        {
            (Caliber: "9×18", MinCount: 3, MaxCount: 6, Weight: weight918, Color: 0),
            (Caliber: "9×19", MinCount: 5, MaxCount: 10, Weight: weight918, Color: 0),
            (Caliber: "5.45", MinCount: 5, MaxCount: 10, Weight: weight545, Color: 2),
            (Caliber: "12 GA", MinCount: 2, MaxCount: 4, Weight: weight012, Color: 3)
        });
        YieldRow("NATO", firstRowTop + AmmoYieldTileHeight + rowGap, new[]
        {
            (Caliber: ".45 ACP", MinCount: 5, MaxCount: 10, Weight: weight045, Color: 1),
            (Caliber: "9×19", MinCount: 5, MaxCount: 10, Weight: weight918, Color: 0),
            (Caliber: "5.56", MinCount: 5, MaxCount: 10, Weight: weight545, Color: 2),
            (Caliber: "12 GA", MinCount: 5, MaxCount: 10, Weight: weight012, Color: 3)
        });

        DrawText(dc, "AMMO TYPE MIX", new Point(margin, geometry.KnobTop - 19.0),
            10.2, muted, FontWeights.Bold);
        // One compact row of four native 0..3x source knobs (bank up to 780
        // DIP, centered). Their original 0.25x snap and existing SNG/NATO
        // coupling stay intact; knob colors key the share swatches above.
        var weights = new (ParameterViewModel Parameter, string Label)[]
        {
            (weight918, "9×18 / 9×19"),
            (weight045, ".45 ACP"),
            (weight545, "5.45 / 5.56"),
            (weight012, "12 GAUGE")
        };
        const double knobGap = 10.0;
        var knobCardTop = geometry.KnobTop;
        const double knobCardHeight = 181.0;
        var knobBankWidth = Math.Min(780.0, ActualWidth - margin * 2.0);
        var knobWidth = (knobBankWidth - 3.0 * knobGap) / weights.Length;
        var knobLeft = (ActualWidth - knobBankWidth) / 2.0;
        for (var i = 0; i < weights.Length; i++)
        {
            DrawSourceKnob(dc, weights[i].Parameter, weights[i].Label,
                new Rect(knobLeft + i * (knobWidth + knobGap),
                    knobCardTop, knobWidth, knobCardHeight),
                text, muted, border, accent, panel,
                dialAccent: BreakableAmmoPalette[i]);
        }

        // ONE consolidated mix card: SNG and NATO stay separate bars
        // (different physical boxes, shares never merged). Each segment is
        // one source row and names its caliber; width = its weight share.
        // A zero-weight caliber simply has no segment.
        var mix = geometry.Mix;
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9), mix, 4.0, 4.0);
        DrawText(dc, "AMMO BOX CONTENT DISTRIBUTION", new Point(mix.Left + 11.0, mix.Top + 6.0),
            10.2, text, FontWeights.Bold);
        var w918 = Math.Max(0.0, weight918.CurrentNumber);
        var w045 = Math.Max(0.0, weight045.CurrentNumber);
        var w545 = Math.Max(0.0, weight545.CurrentNumber);
        var w012 = Math.Max(0.0, weight012.CurrentNumber);
        void MixBar(string pool, double top, (double Weight, int Color, string Caliber)[] segments)
        {
            const double labelWidth = 42.0;
            var bar = new Rect(mix.Left + 11.0 + labelWidth, top,
                Math.Max(1.0, mix.Width - 22.0 - labelWidth), 16.0);
            DrawCenteredText(dc, pool, new Point(mix.Left + 11.0 + labelWidth / 2.0 - 4.0, top + 1.0),
                10.0, muted, FontWeights.Bold);
            dc.DrawTrackedRoundedRectangle(CloneWithOpacity(border, 0.22),
                new Pen(border, 0.7), bar, 2.0, 2.0);
            var sum = segments.Sum(segment => segment.Weight);
            var cursor = bar.Left;
            foreach (var segment in segments)
            {
                if (sum <= Epsilon || segment.Weight <= Epsilon)
                    continue;
                var span = bar.Width * segment.Weight / sum;
                var rect = new Rect(cursor, bar.Top, span, bar.Height);
                dc.DrawRectangle(BreakableAmmoPalette[segment.Color], null, rect);
                // Hairline between neighbours (9×18 and 9×19 share a colour).
                if (cursor > bar.Left + Epsilon)
                    dc.DrawLine(new Pen(CloneWithOpacity(panel, .9), 1.2),
                        new Point(cursor, bar.Top), new Point(cursor, bar.Bottom));
                var label = CreateText(segment.Caliber, 9.4,
                    Brushes.Black, FontWeights.Bold);
                if (label.WidthIncludingTrailingWhitespace + 6.0 <= span)
                    dc.DrawText(label, new Point(
                        cursor + (span - label.WidthIncludingTrailingWhitespace) / 2.0,
                        bar.Top + (bar.Height - label.Height) / 2.0));
                cursor += span;
            }
        }
        // SNG: 9×18 and 9×19 are two source rows under one family weight.
        MixBar("SNG", mix.Top + 27.0, new[]
        {
            (w918, 0, "9×18"), (w918, 0, "9×19"), (w545, 2, "5.45"), (w012, 3, "12 GA")
        });
        MixBar("NATO", mix.Top + 49.0, new[]
        {
            (w045, 1, ".45 ACP"), (w918, 0, "9×19"), (w545, 2, "5.56"), (w012, 3, "12 GA")
        });

        DrawMedicalBoxMix(dc, geometry.MedicalBox, text, muted, border, accent, panel);
        DrawFoodDrinkBoxes(dc, geometry.MedicalBox.Bottom + 30.0,
            text, muted, border, accent, panel);
    }

    // MEDICAL BOXES: the ARMY MEDKIT MIX knob (ArmyMedkit Weight factor) and,
    // per player rank, the Army Medkit share of one box's pick with the
    // vanilla tick (MedicalBoxPolicy, same Weights as the writer's points).
    private void DrawMedicalBoxMix(DrawingContext dc, Rect card,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        var parameter = P(MedicalBoxPolicy.ArmyMedkitWeightId);
        DrawText(dc, "MEDICAL BOXES", new Point(card.Left, card.Top - 19.0),
            10.2, muted, FontWeights.Bold);
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 0.9), card, 4.0, 4.0, parameter);
        if (parameter is null)
            return;
        var tone = StashMedicalPalette[2];
        const double knobWidth = 194.0;
        DrawSourceKnob(dc, parameter, "ARMY MEDKIT MIX",
            new Rect(card.Left, card.Top, knobWidth, card.Height),
            text, muted, border, accent, panel, dialAccent: tone);

        var table = new Rect(card.Left + knobWidth + 10.0, card.Top + 14.0,
            Math.Max(1.0, card.Width - knobWidth - 24.0), card.Height - 28.0);
        DrawText(dc, "ARMY MEDKIT PER BOX", new Point(table.Left, table.Top),
            10.2, text, FontWeights.Bold);
        const double labelWidth = 104.0;
        const double rowPitch = 26.0;
        var barLeft = table.Left + labelWidth;
        var barWidth = Math.Max(1.0, table.Right - barLeft);
        var rows = new[] { "NEWBIE" }.Concat(MedicalBoxPolicy.Ranks
            .Select(r => r.Rank.ToUpperInvariant())).ToArray();
        for (var i = 0; i < rows.Length; i++)
        {
            var y = table.Top + 28.0 + i * rowPitch;
            DrawText(dc, rows[i], new Point(table.Left, y), 9.4, muted, FontWeights.Bold);
            if (i == 0)
            {
                // Newbie-rank boxes hold Medkits and Bandages only.
                DrawText(dc, "—", new Point(barLeft, y), 10.0,
                    CloneWithOpacity(muted, .7), FontWeights.SemiBold);
                continue;
            }
            DrawStashOddsBar(dc, barLeft, y, barWidth,
                MedicalBoxPolicy.ArmyShare(i - 1, parameter.CurrentNumber),
                MedicalBoxPolicy.ArmyShare(i - 1, parameter.ReferenceNumber),
                tone, text, muted, border, accent);
        }
    }

    private const double AmmoYieldTileHeight = 39.0;
    private const double AmmoMixCardHeight = 76.0;
    private const double MedicalBoxCardHeight = 181.0;
    private const double AmmoDistributionWideWidth = 760.0;

    private readonly record struct AmmoDistributionGeometry(
        Rect AmmoYield, Rect GrenadeYield, Rect Preview, double KnobTop, Rect Mix,
        Rect MedicalBox, double Height);

    // Wide: a compact slider column (two stacked track cards) beside the
    // preview. Narrow: the two sliders side by side, preview below.
    private static AmmoDistributionGeometry LayoutAmmoDistribution(double width)
    {
        const double margin = 17.0;
        const double gap = 10.0;
        const double trackHeight = 72.0;
        const double top = 66.0;
        var previewHeight = 28.0 + 2.0 * AmmoYieldTileHeight + 9.0 + 11.0;
        var inner = Math.Max(1.0, width - margin * 2.0);
        Rect ammo, grenade, preview;
        if (width >= AmmoDistributionWideWidth)
        {
            var column = Math.Clamp(inner * 0.30, 220.0, 270.0);
            ammo = new Rect(margin, top, column, trackHeight);
            var stackGap = Math.Max(gap, previewHeight - 2.0 * trackHeight);
            grenade = new Rect(margin, top + trackHeight + stackGap, column, trackHeight);
            preview = new Rect(margin + column + gap, top,
                Math.Max(1.0, inner - column - gap), grenade.Bottom - top);
        }
        else
        {
            var cell = (inner - gap) / 2.0;
            ammo = new Rect(margin, top, cell, trackHeight);
            grenade = new Rect(margin + cell + gap, top, cell, trackHeight);
            preview = new Rect(margin, ammo.Bottom + gap, inner, previewHeight);
        }
        var knobTop = preview.Bottom + 30.0;
        var mix = new Rect(margin, knobTop + 181.0 + gap, inner, AmmoMixCardHeight);
        // MEDICAL BOXES: one knob + Army Medkit share per player rank.
        var medicalBox = new Rect(margin, mix.Bottom + 30.0, inner, MedicalBoxCardHeight);
        return new AmmoDistributionGeometry(ammo, grenade, preview, knobTop, mix,
            medicalBox, medicalBox.Bottom + 30.0 + FoodDrinkBoxesHeight(width) + 14.0);
    }

    // Shared density for the large Survival/Health aggregate panels. Rows are
    // column-aware; no independent sliders are stacked inside the same hit area.
    private const double CompactTrackHeight = 82.0;
    // Shared geometry for the compact, frameless 4+3 drink mini-knob bank.
    private const double ConsumableMiniKnobHeight = 128.0;
    private const double ConsumableEffectsGroupTop = 300.0;
    private const double ConsumableEffectsHeaderHeight = 18.0;
    private const double ConsumableEffectsMaxCellWidth = 148.0;
    private const double ConsumableEffectsCellGap = 8.0;
    private const double ConsumableEffectsRowGap = 6.0;
    private const double ConsumableEffectsFooterLine = 12.0;

    private static double ConsumableTimelineHeight(double width)
        => ConsumableEffectsGroupTop +
            2.0 * (ConsumableEffectsHeaderHeight + ConsumableMiniKnobHeight) +
            3.0 * ConsumableEffectsFooterLine + ConsumableEffectsRowGap + 8.0;
    // Reserved space for plot ticks plus three independently readable stage lines.
    private const double HungerProfileHeight = 344.0;
    // The read-only hunger stage strip sits inside the SAME frame as the
    // recovery-loss chart; keep original chart/hit/footer geometry intact.
    private const double HungerSurvivalInset = 105.0;
    // Keep the four food editors bounded within HungerLadder at all host widths.
    // The same geometry constants drive painting and measured board height.
    private const double HungerFoodHeadingOffset = 18.0;
    private const double HungerFoodCardsOffset = 41.0;
    private const double HungerFoodCardHeight = 70.0;
    private const double HungerFoodRowPitch = 78.0;
    private const double HungerFoodMaxGridWidth = 740.0;
    private const double CompactRowGap = 8.0;
    private const double CompactColumnGap = 10.0;

    // Compact form of the shared native 270-degree knob: same editable
    // ParameterViewModel and HitKind.Knob angle mapping, with a smaller ring.
    // The actual CFG scalar is independent from the percentage/seconds readout.
    private void DrawMiniConsumableKnob(
        DrawingContext dc, ParameterViewModel parameter, string caption,
        string value, string minimumLabel, string maximumLabel, Rect card,
        Brush text, Brush muted, Brush border, Brush accent, Brush panel,
        Brush effectBrush)
    {
        // The enclosing panel owns the frame; this dial has no individual box.
        var active = parameter.IsControlEnabled;
        var title = CreateText(caption, card.Width < 166.0 ? 9.0 : 9.8,
            active ? text : muted, FontWeights.Bold,
            Math.Max(1.0, card.Width - 12.0));
        dc.DrawText(title, new Point(card.Left + (card.Width -
            title.WidthIncludingTrailingWhitespace) / 2.0, card.Top + 6.0));

        var center = new Point(card.Left + card.Width / 2.0, card.Top + 67.0);
        var radius = Math.Min(32.0, Math.Max(18.0, (card.Width - 48.0) / 2.0));
        var span = Math.Max(Epsilon, parameter.Maximum - parameter.Minimum);
        var t = Math.Clamp((parameter.CurrentNumber - parameter.Minimum) / span, 0.0, 1.0);
        var reference = Math.Clamp((parameter.ReferenceNumber -
            parameter.Minimum) / span, 0.0, 1.0);
        var dialInk = active ? effectBrush : muted;
        dc.DrawEllipse(CloneWithOpacity(panel, .96), null,
            center, radius - 6.0, radius - 6.0);
        DrawKnobArc(dc, center, radius, WeaponKnobStartAngle,
            WeaponKnobSweepAngle, new Pen(border, 4.0));
        // Graduations are only actual multiples of TickFrequency; input
        // remains at full native precision even when most ticks are omitted.
        var nativeStep = Math.Max(Epsilon, parameter.TickFrequency);
        var count = (int)Math.Floor(span / nativeStep + .000001);
        var pxPerStep = radius * WeaponKnobSweepAngle * Math.PI / 180.0 /
            Math.Max(1.0, span / nativeStep);
        var stride = KnobVisibleStepStride(pxPerStep);
        for (var i = 0; i <= count; i += stride)
        {
            var angle = WeaponKnobStartAngle +
                (parameter.Minimum + i * nativeStep - parameter.Minimum) /
                span * WeaponKnobSweepAngle;
            dc.DrawLine(new Pen(CloneWithOpacity(muted, .60), 1.0),
                KnobPoint(center, radius + 3.0, angle),
                KnobPoint(center, radius + 8.0, angle));
        }
        if (t > Epsilon)
            DrawKnobArc(dc, center, radius, WeaponKnobStartAngle,
                t * WeaponKnobSweepAngle,
                new Pen(CloneWithOpacity(dialInk, .95), 4.2));
        var baseAngle = WeaponKnobStartAngle + reference * WeaponKnobSweepAngle;
        dc.DrawLine(new Pen(muted, 2.0),
            KnobPoint(center, radius - 5.0, baseAngle),
            KnobPoint(center, radius + 4.0, baseAngle));

        var angleNow = WeaponKnobStartAngle + t * WeaponKnobSweepAngle;
        var hovered = _hoverTarget?.Kind == HitKind.Knob &&
            ReferenceEquals(_hoverTarget.Parameter, parameter);
        if (hovered)
            dc.DrawEllipse(CloneWithOpacity(dialInk, .13), null,
                center, radius - 5.0, radius - 5.0);
        dc.DrawLine(new Pen(hovered ? Brushes.White : dialInk, hovered ? 2.8 : 2.0),
            KnobPoint(center, radius - 6.0, angleNow),
            KnobPoint(center, radius + 2.0, angleNow));
        dc.DrawEllipse(dialInk, null,
            KnobPoint(center, radius + 2.0, angleNow), 1.5, 1.5);

        var formatted = CreateText(value, 12.4, active ? text : muted,
            FontWeights.Bold, Math.Max(1.0, card.Width - 8.0));
        if (active && parameter.IsValueModifiedFromReference())
            foreach (System.Text.RegularExpressions.Match token in
                System.Text.RegularExpressions.Regex.Matches(value, @"\d+(?:\.\d+)?"))
                ReadoutInk.Mark(formatted, accent, token.Index, token.Length, 12.4);
        dc.DrawText(formatted, new Point(center.X -
            formatted.WidthIncludingTrailingWhitespace / 2.0, center.Y - 8.0));
        // Stashes knobs share the same small white lower value grammar as
        // the other native knobs. Keep ConsumableMixer's original typography.
        var stashDial = Family is "StashMedicalComposition" or "StashGear";
        var endpointSize = stashDial ? (card.Width < 166.0 ? 9.0 : 9.8) : 8.7;
        var endpointInk = stashDial ? Brushes.White : muted;
        var endpointY = card.Bottom - (stashDial ? 22.0 : 17.0);
        DrawCenteredText(dc, minimumLabel,
            new Point(center.X - radius * .80, endpointY),
            endpointSize, endpointInk, FontWeights.SemiBold);
        DrawCenteredText(dc, maximumLabel,
            new Point(center.X + radius * .80, endpointY),
            endpointSize, endpointInk, FontWeights.SemiBold);
        if (!active) return;
        var hit = new Rect(center.X - radius - 6.0, center.Y - radius - 6.0,
            2.0 * (radius + 6.0), 2.0 * (radius + 6.0));
        _hitTargets.Add(new HitTarget(parameter, hit, hit, HitKind.Knob,
            parameter.Minimum, parameter.Maximum, false));
    }

    private void DrawCompactTrack(
        DrawingContext dc,
        ParameterViewModel parameter,
        string label,
        string value,
        string minimumLabel,
        string maximumLabel,
        Rect card,
        Brush text,
        Brush muted,
        Brush border,
        Brush accent,
        Brush panel,
        bool highlightDerivedLastNumber = false)
    {
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0), card, 4.0, 4.0);
        var contentWidth = Math.Max(1.0, card.Width - 24.0);

        // Determine the actual value width before reserving space for the title.
        // The old fixed 155-DIP reserve truncated labels despite unused room.
        var valueText = CreateText(value, 11.5,
            parameter.IsControlEnabled ? text : muted, FontWeights.Bold, contentWidth);
        if (parameter.IsControlEnabled && parameter.IsValueModifiedFromReference())
            foreach (System.Text.RegularExpressions.Match token in
                System.Text.RegularExpressions.Regex.Matches(value, @"[+\-−]?\d+(?:\.\d+)?"))
            {
                valueText.SetForegroundBrush(accent, token.Index, token.Length);
                valueText.SetFontSize(12.7, token.Index, token.Length);
            }
        if (highlightDerivedLastNumber && parameter.IsControlEnabled)
        {
            var nums = System.Text.RegularExpressions.Regex.Matches(
                value, @"[+\-−]?\d+(?:\.\d+)?");
            if (nums.Count > 0)
            {
                var derived = nums[nums.Count - 1];
                ReadoutInk.Mark(valueText, accent, derived.Index, derived.Length, 11.5);
            }
        }
        // Measure after number highlights enlarge edited values; reserve a
        // genuine 10-DIP gap without making the compact card any wider.
        var labelWidth = Math.Max(1.0,
            contentWidth - valueText.WidthIncludingTrailingWhitespace - 10.0);
        // Single-line captions share the header with seconds. Shorten only
        // the three drink-effect captions on narrow cards instead of wrapping
        // or allowing their text to collide with the value.
        var visibleLabel = card.Width < 235.0 ? parameter.Id switch
        {
            "survival.waterRegenDuration" => "+25% STAMINA",
            "survival.energyFullCostDuration" => "NO STAMINA COST",
            "survival.energyPartialCostDuration" => "-30% STAMINA COST",
            _ => label
        } : label;
        dc.DrawText(CreateText(visibleLabel, card.Width < 235.0 ? 9.0 : 10.2,
                text, FontWeights.Bold, labelWidth),
            new Point(card.Left + 12.0, card.Top + 7.0));
        dc.DrawText(valueText,
            new Point(card.Right - 12.0 - valueText.WidthIncludingTrailingWhitespace,
                card.Top + 6.0));

        // Move only the three colored short-effect rails up by four DIP:
        // their separate underline then fits above the existing min/max text.
        var effectLine = DrinkEffectLineBrush(parameter.Id) is not null;
        var track = new Rect(card.Left + 20.0,
            card.Top + (effectLine ? 41.0 : 45.0),
            Math.Max(1.0, card.Width - 40.0), 16.0);
        var y = track.Top + track.Height / 2.0;
        var currentX = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, track, reverse: false);
        var baseX = ValueToX(parameter.ReferenceNumber,
            parameter.Minimum, parameter.Maximum, track, reverse: false);

        var trackAccent = accent;
        dc.DrawLine(new Pen(border, 4.0),
            new Point(track.Left, y), new Point(track.Right, y));
        if (parameter.IsControlEnabled)
            dc.DrawLine(new Pen(CloneWithOpacity(trackAccent, 0.9), 4.5),
                new Point(track.Left, y), new Point(currentX, y));
        // Effect-specific underlines are separate; the glow follows only the
        // real primary value and never extends to an unrelated duration marker.
        IndustrialRulerChrome.DrawActiveRailGlint(dc, track.Left, currentX, y,
            trackAccent, parameter.IsControlEnabled);
        DrawDrinkEffectLine(dc, parameter, track.Left, currentX, y);

        dc.DrawLine(new Pen(muted, 2.0),
            new Point(baseX, y - 10.0), new Point(baseX, y + 10.0));
        dc.DrawEllipse(panel,
            new Pen(parameter.IsControlEnabled ? trackAccent : muted,
                IsSelected(parameter) ? 2.8 : 1.9),
            new Point(currentX, y), 7.0, 7.0);
        if (parameter.IsControlEnabled)
            dc.DrawEllipse(trackAccent, null, new Point(currentX, y), 2.5, 2.5);

        AddHorizontalTarget(parameter,
            new Rect(track.Left - 7.0, track.Top - 3.0,
                track.Width + 14.0, track.Height + 6.0),
            track, parameter.Minimum, parameter.Maximum);

        dc.DrawText(CreateText(minimumLabel, 9.2, muted, FontWeights.Normal,
                Math.Max(1.0, track.Width / 2.0 - 4.0)),
            new Point(track.Left, card.Top + 64.0));
        var maxLabelText = CreateText(maximumLabel, 9.2, muted,
            FontWeights.Normal, Math.Max(1.0, track.Width / 2.0 - 4.0));
        dc.DrawText(maxLabelText,
            new Point(track.Right - maxLabelText.WidthIncludingTrailingWhitespace,
                card.Top + 64.0));
    }

    private static string ComparablePairedValue(ParameterViewModel parameter, double rawValue)
        => parameter.Id switch
        {
            "economy.fastTravelCost" or "economy.upgradeCost" or
            "economy.traderAmmoStock" or "economy.medicStock" or
            "equipment.ammoWeight" or "equipment.consumableWeight" or
            "equipment.weaponWeight" or "equipment.armorWeight" or
            "environment.anomalyDamage" or "environment.razorBleeding" or
            "environment.psyAnomalyIntensity" => $"{rawValue:0.##}×",
            "economy.repairCostBase" or
            "environment.flycatcherMovementSpeed" or
            "environment.flycatcherTurnSpeed" => $"{rawValue * 100.0:0.#}%",
            "loot.npcMedicalChance" or "loot.npcWeaponAmmoSupply" => $"{rawValue:0.##}×",
            "loot.genericCorpseReduction" or "loot.genericStashReduction"
                or "loot.blueBoxSupplyReduction" => $"{rawValue * 100.0:0}%",
            "loot.destructibleAmmoQuantity" or "loot.destructibleGrenadeQuantity" or
            "loot.cheapStashAmmoQuantity" or "loot.mediumStashAmmoQuantity" or
            "loot.expensiveStashAmmoQuantity" or
            "loot.ammoBoxWeight918" or "loot.ammoBoxWeight045" or
            "loot.ammoBoxWeight545" or "loot.ammoBoxWeight012" or
            "loot.medicalBoxArmyMedkitWeight" or
            "loot.foodBoxBranch" or "loot.drinkBoxBranch" => $"{rawValue:0.##}×",
            _ when parameter.Definition.Display?.Primary == "percent" => $"{rawValue * 100.0:0}%",
            "loot.cheapStashGrenadeChance" or "loot.expensiveStashMoneyChance" =>
                $"{rawValue * 100.0:0}%",
            "loot.cheapStashGrenadeQuantity" => $"{rawValue:0}",
            _ => FormatCompact(rawValue)
        };

    private void DrawHorizontalTrackCard(
        DrawingContext dc,
        ParameterViewModel? parameter,
        string label,
        Rect card,
        Brush text,
        Brush muted,
        Brush border,
        Brush accent,
        Brush panel,
        bool pairedValueFormatting = false,
        bool hideBaseText = false,
        bool healthTypography = false,
        bool combatTypography = false)
    {
        var enabled = parameter?.IsControlEnabled == true && !IsNpcBonusSliderLocked(parameter);
        var hovered = enabled && ReferenceEquals(_hoverTarget?.Parameter, parameter);
        IndustrialChrome.DrawRecessedCard(dc, card, panel,
            enabled ? border : CloneWithOpacity(border, 0.55));
        var textWidth = Math.Max(1.0, card.Width - 24.0);
        var labelSize = healthTypography ? HealthTypography.Label
            : combatTypography ? 11.2 : 9.8;
        var axisSize = healthTypography ? HealthTypography.Axis
            : combatTypography ? 10.0 : 9.0;
        // Reserve the actual width of the current HP/rate readout, not a
        // hard-coded 150 DIP lane that would clip health names on small windows.
        var valueReserve = (healthTypography || combatTypography) && parameter is not null
            ? CreateText(combatTypography ? $"{parameter.CurrentNumber:0.##}×" : FriendlyValue(parameter),
                (healthTypography ? HealthTypography.Value + 0.8 : 12.8) + 1.2,
                text, FontWeights.SemiBold).WidthIncludingTrailingWhitespace + 12.0
            : 126.0;
        dc.DrawText(CreateText(label, labelSize, enabled ? text : muted, FontWeights.Bold,
                Math.Max(1.0, card.Width - 24.0 - valueReserve)),
            new Point(card.Left + 12.0, card.Top + 5.0));

        if (parameter is null)
        {
            dc.DrawText(CreateText("SETTING UNAVAILABLE", 9.0, muted,
                    FontWeights.Normal, textWidth),
                new Point(card.Left + 12.0, card.Top + 22.0));
            return;
        }

        // Stamina Usage: one readable header line; the muted rail tick
        // alone communicates the selected reference difficulty.
        var value = combatTypography ? $"{parameter.CurrentNumber:0.##}×"
            : pairedValueFormatting ? ComparablePairedValue(parameter, parameter.CurrentNumber)
            : FriendlyValue(parameter);
        var baseSize = healthTypography ? HealthTypography.Value + 0.8
            : combatTypography ? 12.8 : pairedValueFormatting ? 11.9 : 10.9;
        var valueText = CreateText(value, baseSize,
            enabled ? text : muted, FontWeights.SemiBold, textWidth);
        if (enabled && parameter.IsValueModifiedFromReference())
        {
            foreach (System.Text.RegularExpressions.Match token in
                System.Text.RegularExpressions.Regex.Matches(
                    value, @"[+\-−]?\d+(?:\.\d+)?"))
            {
                valueText.SetForegroundBrush(accent, token.Index, token.Length);
                valueText.SetFontSize(baseSize + 1.2, token.Index, token.Length);
            }
        }
        dc.DrawText(valueText,
            new Point(card.Right - 12.0 - valueText.WidthIncludingTrailingWhitespace,
                card.Top + 5.0));

        var track = new Rect(card.Left + 14.0, card.Top + 34.0,
            Math.Max(1.0, card.Width - 28.0), 12.0);
        var y = track.Top + track.Height / 2.0;

        dc.DrawLine(new Pen(border, 3.5),
            new Point(track.Left, y), new Point(track.Right, y));
        var x = ValueToX(parameter.CurrentNumber,
            parameter.Minimum, parameter.Maximum, track, reverse: false);
        if (enabled)
            dc.DrawLine(new Pen(CloneWithOpacity(accent, 0.65), 3.5),
                new Point(track.Left, y), new Point(x, y));
        IndustrialRulerChrome.DrawActiveRailGlint(dc, track.Left, x, y,
            accent, enabled);

        IndustrialRulerChrome.DrawNativeTicks(dc, track,
            parameter.Minimum, parameter.Maximum, parameter.TickFrequency, muted);
        DrawReferenceTick(dc, parameter, track, y, muted);
        dc.DrawEllipse(panel,
            new Pen(enabled ? accent : muted,
                hovered || IsSelected(parameter) ? 2.5 : 1.5),
            new Point(x, y), 6.0, 6.0);
        if (enabled)
            dc.DrawEllipse(accent, null, new Point(x, y), 2.5, 2.5);

        if (enabled)
            AddHorizontalTarget(parameter,
                new Rect(track.Left - 7.0, track.Top - 4.0,
                    track.Width + 14.0, track.Height + 8.0),
                track, parameter.Minimum, parameter.Maximum);

        var halfWidth = Math.Max(1.0, track.Width / 2.0 - 4.0);
        var chanceTrack = parameter.Definition.Display?.Primary == "percent";
        dc.DrawText(CreateText(chanceTrack ? $"{parameter.Minimum * 100:0}%" : FormatCompact(parameter.Minimum), axisSize,
                muted, FontWeights.Normal, halfWidth),
            new Point(track.Left, card.Top + 52.0));
        var right = CreateText(chanceTrack ? $"{parameter.Maximum * 100:0}%" : FormatCompact(parameter.Maximum), axisSize,
            muted, FontWeights.Normal, halfWidth);
        dc.DrawText(right, new Point(
            track.Right - right.WidthIncludingTrailingWhitespace,
            card.Top + 52.0));
    }

    private void DrawTogglePill(
        DrawingContext dc,
        ParameterViewModel? parameter,
        string label,
        Rect rect,
        Brush text,
        Brush muted,
        Brush border,
        Brush accent,
        Brush panel)
    {
        if (parameter is null)
            return;

        var enabled = parameter.IsControlEnabled;
        var hovered = enabled && _hoverTarget?.Kind == HitKind.Toggle
            && ReferenceEquals(_hoverTarget.Parameter, parameter);

        // Same 20-DIP square, 3-DIP corners and gold check mark as
        // the WPF CheckBox template. The card and caption never glow.
        dc.DrawTrackedRoundedRectangle(panel, new Pen(border, 1.0),
            rect, 4.0, 4.0);
        var box = new Rect(rect.Right - BooleanCheckboxChrome.Size - 11.0,
            rect.Top + (rect.Height - BooleanCheckboxChrome.Size) / 2.0,
            BooleanCheckboxChrome.Size, BooleanCheckboxChrome.Size);
        BooleanCheckboxChrome.Draw(dc, box, parameter.CurrentBoolean,
            enabled, hovered, panel, border, accent);

        dc.DrawText(CreateText(label, 9.7,
                enabled ? text : muted, FontWeights.Bold,
                Math.Max(1.0, box.Left - rect.Left - 20.0)),
            new Point(rect.Left + 10.0,
                rect.Top + Math.Max(4.0, (rect.Height - 15.0) / 2.0)));

        // Keep the original click / keyboard / right-click hit contract.
        AddToggleTarget(parameter, rect);
    }

    private void DrawHeader(
        DrawingContext dc,
        string title,
        string subtitle,
        Brush text,
        Brush muted,
        Brush accent)
    {
        // Consistent centered card heading across every aggregate visual.
        DrawCenteredText(dc, title, new Point(ActualWidth / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        if (!string.IsNullOrWhiteSpace(subtitle))
            DrawCenteredText(dc, subtitle, new Point(ActualWidth / 2.0, 39.0),
                9.5, muted, FontWeights.Normal);
    }

    private void DrawReferenceTick(
        DrawingContext dc,
        ParameterViewModel parameter,
        Rect mapRect,
        double y,
        Brush muted,
        bool reverse = false)
    {
        var x = ValueToX(parameter.ReferenceNumber, parameter.Minimum, parameter.Maximum, mapRect, reverse);
        dc.DrawLine(new Pen(muted, 2.0), new Point(x, y - 9.0), new Point(x, y + 9.0));
    }

    private void AddHorizontalTarget(
        ParameterViewModel parameter,
        Rect hitRect,
        Rect mapRect,
        double visualMinimum,
        double visualMaximum,
        bool reverse = false)
    {
        if (!parameter.IsControlEnabled)
            return;

        _hitTargets.Add(new HitTarget(parameter, hitRect, mapRect, HitKind.Horizontal, visualMinimum, visualMaximum, reverse));
    }

    private void AddVerticalTarget(
        ParameterViewModel parameter,
        Rect hitRect,
        Rect mapRect,
        double visualMinimum,
        double visualMaximum)
    {
        if (!parameter.IsControlEnabled)
            return;

        _hitTargets.Add(new HitTarget(parameter, hitRect, mapRect, HitKind.Vertical, visualMinimum, visualMaximum, false));
    }

    private void AddToggleTarget(ParameterViewModel parameter, Rect hitRect)
    {
        if (!parameter.IsControlEnabled)
            return;

        _hitTargets.Add(new HitTarget(parameter, hitRect, hitRect, HitKind.Toggle, 0.0, 1.0, false));
    }

    private void AddRangeTarget(ParameterViewModel parameter, Rect hitRect, Rect mapRect, HitKind kind)
    {
        if (!parameter.IsControlEnabled)
            return;

        _hitTargets.Add(new HitTarget(parameter, hitRect, mapRect, kind,
            parameter.Minimum, parameter.Maximum, false));
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        Focus();

        var point = e.GetPosition(this);
        if (TrySelectFoodDrinkRank(point))
        {
            e.Handled = true;
            return;
        }
        NpcCardSelectAt(point);
        GenericCardSelectAt(point);
        if (NpcNeedBoostMouseDown(point) || StashPresenceMouseDown(point))
        {
            e.Handled = true;
            return;
        }
        if (NpcConsumableMouseDown(point))
        {
            e.Handled = true;
            return;
        }
        if (Family == "NpcLootLoadout" && IsEnabled && ModItemsEditorAvailable)
        {
            if (_npcModCheckbox.Contains(point))
            {
                SelectNpcModItems();
                ModItemsEnabled = !ModItemsEnabled;
                e.Handled = true;
                return;
            }
            if (_npcModKnobHit.Contains(point))
            {
                SelectNpcModItems();
                if (!ModItemsEnabled) return;
                _npcModDragging = true;
                CaptureMouse();
                UpdateNpcModItems(point);
                e.Handled = true;
                return;
            }
            _npcModFocused = false;
        }
        var couponMarker = Family == "CouponFlow"
            ? _couponMarkers.FirstOrDefault(m => m.Hit.Contains(point)) : default;
        if (couponMarker.Parameter is { IsControlEnabled: true })
        {
            _selectedParameter = couponMarker.Parameter;
            _selectedHitKind = HitKind.Horizontal;
            couponMarker.Parameter.CurrentNumber = Snap(couponMarker.Parameter, couponMarker.Value);
            RaiseParameterSelected(couponMarker.Parameter);
            InvalidateVisual();
            e.Handled = true;
            return;
        }
        if (RadiationRingHit(point))
        {
            _selectedParameter = null;
            _selectedHitKind = null;
            _radRingDragging = true;
            _radRingHadScrub = false;
            _radRingCompleted = false;
            CaptureMouse();
            ScrubRadiationRing(point);
            e.Handled = true;
            return;
        }
        _radRingFocus = false;
        // Read-only Bleeding-style stage cards select the matching rationale.
        // They must never drag or change the stage threshold.
        if (Family == "OverweightThresholds"
            && _cardHover.OwnerAt(point) is { } overweightStage)
        {
            _selectedParameter = overweightStage;
            _selectedHitKind = null;
            RaiseParameterSelected(overweightStage);
            InvalidateVisual();
            e.Handled = true;
            return;
        }
        var target = FindTarget(point);
        if (target is null || !target.Parameter.IsControlEnabled
            || IsNpcBonusSliderLocked(target.Parameter))
            return;

        _selectedParameter = target.Kind == HitKind.FatigueReloadJoint
            ? ReloadEffectFor(target.Parameter) ?? target.Parameter
            : target.Parameter;
        _selectedHitKind = target.Kind;
        SetHoverTarget(target);
        RaiseParameterSelected(target.Parameter);

        if (target.Kind == HitKind.DrinkDurationOverride)
        {
            target.Parameter.DrinkDurationOverrideEnabled =
                !target.Parameter.DrinkDurationOverrideEnabled;
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (target.Kind == HitKind.Toggle)
        {
            target.Parameter.CurrentBoolean = !target.Parameter.CurrentBoolean;
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        _dragTarget = target;
        CaptureMouse();
        UpdateTarget(target, point);
        e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        var point = e.GetPosition(this);
        if (Family == "NpcLootLoadout")
            NpcCardHover(point);
        else if (_cardHover.UpdateHover(point))
            InvalidateVisual();
        if (NpcNeedBoostMouseMove(point, e.LeftButton)
            || StashPresenceMouseMove(point, e.LeftButton))
        {
            e.Handled = true;
            return;
        }
        if (NpcConsumableMouseMove(point, e.LeftButton))
        {
            e.Handled = true;
            return;
        }
        if (Family == "NpcLootLoadout")
        {
            if (_npcModDragging && e.LeftButton == MouseButtonState.Pressed)
            {
                UpdateNpcModItems(point);
                e.Handled = true;
                return;
            }
            var hoverCheckbox = ModItemsEditorAvailable && IsEnabled
                && _npcModCheckbox.Contains(point);
            var hoverKnob = ModItemsEnabled && ModItemsEditorAvailable
                && IsEnabled && _npcModKnobHit.Contains(point);
            if (_npcModHoverCheckbox != hoverCheckbox
                || _npcModHoverKnob != hoverKnob)
            {
                _npcModHoverCheckbox = hoverCheckbox;
                _npcModHoverKnob = hoverKnob;
                InvalidateVisual();
            }
            if (hoverCheckbox || hoverKnob)
            {
                SetHoverTarget(null);
                Cursor = Cursors.Hand;
                return;
            }
        }
        if (Family == "CouponFlow" && _dragTarget is null)
        {
            var marker = _couponMarkers.FirstOrDefault(m => m.Hit.Contains(point));
            var next = marker.Parameter?.IsControlEnabled == true ? marker.Index : -1;
            if (_hoverCouponMarker != next)
            {
                _hoverCouponMarker = next;
                InvalidateVisual();
            }
            if (next >= 0)
            {
                Cursor = Cursors.Hand;
                return;
            }
        }
        if (_radRingDragging && e.LeftButton == MouseButtonState.Pressed)
        {
            if (RadiationRingHit(point))
                ScrubRadiationRing(point);
            e.Handled = true;
            return;
        }
        if (_dragTarget is null && RadiationRingHit(point))
        {
            SetHoverTarget(null);
            Cursor = Cursors.Hand;
            return;
        }
        // Keep BOTH the edited value and the visible hover indicator on
        // the captured endpoint until mouse-up. A nearby opposite handle
        // must never appear to steal the current drag.
        HitTarget? target;
        if (_dragTarget is not null && e.LeftButton == MouseButtonState.Pressed
            && ((Family == "NpcLootLoadout"
                    && (_dragTarget.Kind == HitKind.RangeMin
                        || _dragTarget.Kind == HitKind.RangeMax))
                || (Family == "StashMedicalComposition"
                    && _dragTarget.Kind == HitKind.Horizontal
                    && (IsStashMedicalMin(_dragTarget.Parameter.Id)
                        || IsStashMedicalMax(_dragTarget.Parameter.Id)))))
            target = _dragTarget;
        else
            target = FindTarget(point);
        if (target is not null && IsNpcBonusSliderLocked(target.Parameter))
            target = null;
        SetHoverTarget(target);
        Cursor = target?.Kind switch
        {
            HitKind.Horizontal or HitKind.RangeMin or HitKind.RangeMax
                or HitKind.TacticalCooldown => Cursors.SizeWE,
            HitKind.Vertical => Cursors.SizeNS,
            HitKind.Knob or HitKind.TacticalSpread => Cursors.Hand,
            HitKind.HumanJoint or HitKind.HungerJoint or HitKind.FatigueJoint or HitKind.FatigueReloadJoint
                or HitKind.RadarRadius or HitKind.RadarArc => Cursors.SizeAll,
            HitKind.Toggle or HitKind.DrinkDurationOverride or HitKind.Choice => Cursors.Hand,
            _ => Cursors.Arrow
        };
        if (Family == "StashMedicalComposition"
            && target?.Parameter.Id == "loot.stashMedicalAntiRadBias")
            Cursor = Cursors.Hand;

        if (_dragTarget is null || e.LeftButton != MouseButtonState.Pressed)
            return;

        UpdateTarget(_dragTarget, point);
        e.Handled = true;
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        var pointer = e.GetPosition(this);
        if (Family == "NpcLootLoadout")
            NpcCardFocusAt(pointer);
        if (NpcNeedBoostWheel(pointer, e.Delta))
        {
            e.Handled = true;
            return;
        }
        if (Family == "NpcLootLoadout" && IsEnabled
            && ModItemsEditorAvailable && ModItemsEnabled
            && _npcModKnobHit.Contains(pointer))
        {
            var modWheelDirection = Math.Sign(e.Delta);
            if (modWheelDirection == 0) return;
            SelectNpcModItems();
            Focus();
            ModItemsRemoval = Math.Clamp(ModItemsRemoval + modWheelDirection * 0.01,
                0.0, 1.0);
            e.Handled = true;
            return;
        }
        if (RadiationRingHit(pointer))
        {
            var radWheelDirection = Math.Sign(e.Delta);
            if (radWheelDirection == 0) return;
            _selectedParameter = null;
            AdjustRadiationLevel(radWheelDirection);
            Focus();
            e.Handled = true;
            return;
        }
        var stashGraph = Family is "StashContentMix"
            or "StashMedicalComposition" or "StashGear";
        if (!stashGraph && Family is not ("PlayerWeaponProfile" or "ZoneWeather" or "FallDamage" or "ArtifactHunting" or "StashSmartLoot" or "AmmoDistribution" or "ConsumableMixer" or "EquipmentWearBalance" or "ServiceCostsBoard" or "RadiationBalance" or "HumanCombatProfile" or "StarvationTimeline" or "FlycatcherSlowdown" or "AnomalySpecialEffects" or "NpcLootLoadout"))
            return;

        var target = FindTarget(e.GetPosition(this));
        if (target is null
            || target.Kind != HitKind.Knob
               && !((stashGraph || Family == "NpcLootLoadout")
                   && target.Kind == HitKind.Horizontal)
            || !target.Parameter.IsControlEnabled
            || IsNpcBonusSliderLocked(target.Parameter))
            return;

        Focus();
        _radRingFocus = false;
        _selectedParameter = target.Parameter;
        _selectedHitKind = target.Kind;
        SetHoverTarget(target);
        RaiseParameterSelected(target.Parameter);
        var direction = Math.Sign(e.Delta);
        if (direction == 0)
            return;

        if (Family == "StashMedicalComposition"
            && target.Parameter.Id == "loot.stashMedicalAntiRadBias")
            target.Parameter.SnapCurrentNumberToMarker(direction > 0 ? 1.0 : 0.0);
        else if (Family == "StashMedicalComposition"
            && IsStashMedicalMax(target.Parameter.Id))
        {
            var next = StashMedicalMaxDisplay(target.Parameter.CurrentNumber) + direction;
            target.Parameter.CurrentNumber =
                StashMedicalMaxStore(Math.Clamp(next, 0.0, 5.0));
        }
        else if (Family == "StashMedicalComposition"
            && IsStashMedicalMin(target.Parameter.Id))
            target.Parameter.CurrentNumber = Math.Clamp(
                target.Parameter.CurrentNumber + direction * target.Parameter.TickFrequency,
                0.0, 5.0);
        else
        {
            var next = target.Parameter.CurrentNumber
                + direction * target.Parameter.TickFrequency;
            if (Family == "StashMedicalComposition"
                && IsMedicalPriorityWeight(target.Parameter))
                next = Math.Clamp(next, 0.0, 1.0);
            target.Parameter.CurrentNumber = Snap(target.Parameter, next);
        }
        EnforceFamilyConstraints(target.Parameter);
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (NpcNeedBoostMouseUp() || StashPresenceMouseUp())
        {
            e.Handled = true;
            return;
        }
        if (_npcConsumableDragged is not null)
        {
            _npcConsumableDragged = null;
            ReleaseMouseCapture();
            e.Handled = true;
            return;
        }
        if (_npcModDragging)
        {
            _npcModDragging = false;
            ReleaseMouseCapture();
            e.Handled = true;
            return;
        }

        if (_radRingDragging)
        {
            _radRingDragging = false;
            _radRingHadScrub = false;
            _radRingCompleted = false;
            ReleaseMouseCapture();
            e.Handled = true;
            return;
        }
        if (_dragTarget is null)
            return;

        _dragTarget = null;
        ReleaseMouseCapture();
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _npcConsumableHoverSid = null;
        _npcConsumableHoverCheckbox = false;
        NpcNeedBoostMouseLeave();
        NpcCardMouseLeave();
        if (_cardHover.ClearHover())
            InvalidateVisual();
        if (Family == "NpcLootLoadout") InvalidateVisual();
        if (_npcModHoverCheckbox)
        {
            _npcModHoverCheckbox = false;
            InvalidateVisual();
        }
        if (_hoverCouponMarker >= 0)
        {
            _hoverCouponMarker = -1;
            InvalidateVisual();
        }
        if (_dragTarget is null && !_radRingDragging)
        {
            SetHoverTarget(null);
            Cursor = Cursors.Arrow;
        }
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        _npcConsumableDragged = null;
        NpcNeedBoostLostCapture();
        StashPresenceLostCapture();
        if (_npcModDragging)
        {
            _npcModDragging = false;
            Cursor = Cursors.Arrow;
        }
        if (_radRingDragging)
        {
            _radRingDragging = false;
            _radRingHadScrub = false;
            _radRingCompleted = false;
            Cursor = Cursors.Arrow;
        }
        if (_dragTarget is null)
            return;

        _dragTarget = null;
        SetHoverTarget(null);
        Cursor = Cursors.Arrow;
        InvalidateVisual();
    }

    private void SetHoverTarget(HitTarget? target)
    {
        // HitTarget records are rebuilt on every render. Compare their source
        // parameter and geometry, not object identity, to avoid invalidating
        // the whole control for every mouse movement.
        if ((_hoverTarget is null && target is null)
            || (_hoverTarget is not null && target is not null
                && ReferenceEquals(_hoverTarget.Parameter, target.Parameter)
                && _hoverTarget.Kind == target.Kind
                && _hoverTarget.HitRect.Equals(target.HitRect)))
        {
            return;
        }

        _hoverTarget = target;
        InvalidateVisual();
    }

    protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseRightButtonDown(e);
        NpcCardSelectAt(e.GetPosition(this));
        if (NpcNeedBoostRightClick(e.GetPosition(this))
            || StashPresenceRightClick(e.GetPosition(this)))
        {
            e.Handled = true;
            return;
        }
        if (NpcConsumableRightClick(e.GetPosition(this)))
        {
            e.Handled = true;
            return;
        }
        if (Family == "NpcLootLoadout" && IsEnabled && ModItemsEditorAvailable && ModItemsEnabled
            && _npcModKnobHit.Contains(e.GetPosition(this)))
        {
            SelectNpcModItems();
            ModItemsRemoval = 0.0;
            e.Handled = true;
            return;
        }
        if (RadiationRingHit(e.GetPosition(this)))
        {
            _radLevel = 0.0;
            _radRingFocus = true;
            InvalidateVisual();
            e.Handled = true;
            return;
        }
        var target = FindTarget(e.GetPosition(this));
        // Disabled sources must not be changed by right-click.
        if (target is null || !target.Parameter.IsControlEnabled
            || IsNpcBonusSliderLocked(target.Parameter))
            return;

        _radRingFocus = false;
        _selectedParameter = target.Kind == HitKind.FatigueReloadJoint
            ? ReloadEffectFor(target.Parameter) ?? target.Parameter
            : target.Parameter;
        _selectedHitKind = target.Kind;
        SetHoverTarget(target);
        RaiseParameterSelected(target.Parameter);
        if (target.Kind == HitKind.DrinkDurationOverride)
        {
            target.Parameter.DrinkDurationOverrideEnabled = false;
            InvalidateVisual();
            e.Handled = true;
            return;
        }
        if (target.Kind != HitKind.FatigueReloadJoint)
            target.Parameter.ResetToReference();
        if (target.Kind is HitKind.FatigueJoint or HitKind.FatigueReloadJoint)
        {
            _fatigueReloadInteraction = target.Kind == HitKind.FatigueReloadJoint;
            FatigueEffectFor(target.Parameter)?.ResetToReference();
        }
        if (target.Kind == HitKind.HungerJoint)
            P(target.Parameter.Id == "survival.hungerMediumThreshold"
                ? "survival.hungerMediumStaminaRegen"
                : "survival.hungerStrongStaminaRegen")?.ResetToReference();
        if (target.Kind == HitKind.HumanJoint)
            P(Family switch
            {
                "EquipmentWearBalance" => "equipment.weaponWearPerShot",
                "FlycatcherSlowdown" => "environment.flycatcherTurnSpeed",
                _ => "combat.npcWeaponDamage"
            })?.ResetToReference();
        EnforceFamilyConstraints(target.Parameter);
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (NpcNeedBoostKeyDown(e.Key))
        {
            e.Handled = true;
            return;
        }
        if (NpcConsumableKeyDown(e.Key))
        {
            e.Handled = true;
            return;
        }
        if (StashPresenceKeyDown(e.Key))
        {
            e.Handled = true;
            return;
        }
        if (Family == "NpcLootLoadout" && _npcModFocused && IsEnabled && ModItemsEditorAvailable)
        {
            if (e.Key == Key.Space)
            {
                ModItemsEnabled = !ModItemsEnabled;
                e.Handled = true;
                return;
            }
            if (e.Key == Key.R)
            {
                ModItemsRemoval = 0.0;
                e.Handled = true;
                return;
            }
            var modStep = e.Key switch
            {
                Key.Right or Key.Up or Key.Add or Key.OemPlus => 1,
                Key.Left or Key.Down or Key.Subtract or Key.OemMinus => -1,
                _ => 0
            };
            if (ModItemsEnabled && (modStep != 0 || e.Key is Key.Home or Key.End))
            {
                ModItemsRemoval = e.Key == Key.Home ? 0.0
                    : e.Key == Key.End ? 1.0
                    : Math.Clamp(ModItemsRemoval + modStep * 0.01, 0.0, 1.0);
                e.Handled = true;
            }
            return;
        }

        // Category knobs use the same keys as all other source knobs.
        if (e.Key == Key.R)
        {
            if (Family == "RadiationBalance")
                _radLevel = 0.0;
            if (Family == "ConsumableMixer")
            {
                var durationAnchor = P("survival.waterInstantStaminaRestore");
                if (durationAnchor is not null)
                    durationAnchor.DrinkDurationOverrideEnabled = false;
            }
            foreach (var resetParameter in GetFamilyParameters())
                resetParameter.ResetToReference();
            // Sidecar controls drawn on the same board reset with it, so the
            // board (and its modified marker) really returns to the Base
            // Preset. MOD ITEMS stays independent, like WORLD LOOT REMOVAL.
            if (Family == "StashContentMix")
                StashPresence?.Reset();
            if (Family == "NpcLootLoadout")
            {
                NeedBoost = 1.0;
                if (NpcConsumables is not null)
                    foreach (var item in NpcConsumables.OfType<NpcConsumableItemViewModel>())
                        item.Reset();
            }

            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (Family == "RadiationBalance" && _radRingFocus)
        {
            var radKeyStep = e.Key switch
            {
                Key.Right or Key.Up => 1,
                Key.Left or Key.Down => -1,
                _ => 0
            };
            if (radKeyStep != 0 || e.Key is Key.Home or Key.End)
            {
                if (e.Key == Key.Home) _radLevel = 0.0;
                else if (e.Key == Key.End) _radLevel = 100.0;
                else AdjustRadiationLevel(radKeyStep);
                InvalidateVisual();
                e.Handled = true;
                return;
            }
        }
        // A previously selected slider can become dependency-disabled when its
        // Master bundle is switched OFF. Keyboard input must respect that
        // transition just like mouse hit targets and the writer.
        if (_selectedParameter is null || !_selectedParameter.IsControlEnabled
            || IsNpcBonusSliderLocked(_selectedParameter))
            return;

        if (_selectedHitKind == HitKind.DrinkDurationOverride && e.Key == Key.Space)
        {
            _selectedParameter.DrinkDurationOverrideEnabled =
                !_selectedParameter.DrinkDurationOverrideEnabled;
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (_selectedParameter.IsToggle && e.Key == Key.Space)
        {
            _selectedParameter.CurrentBoolean = !_selectedParameter.CurrentBoolean;
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        var isChoice = _selectedParameter.IsChoiceSlider && _selectedHitKind == HitKind.Choice;
        if (isChoice && (e.Key == Key.Space || e.Key == Key.Enter))
        {
            InvalidateVisual();
            e.Handled = true;
            return;
        }
        var isRangeMin = _selectedParameter.IsRange && _selectedHitKind == HitKind.RangeMin;
        var isRangeMax = _selectedParameter.IsRange && _selectedHitKind == HitKind.RangeMax;
        if (!_selectedParameter.IsSlider && !isChoice && !isRangeMin && !isRangeMax)
            return;

        // Anti-Rad singleton Weight is a two-state source switch, not a
        // continuous selection-share knob. Arrow/Home/End remain accessible.
        if (Family == "StashMedicalComposition"
            && _selectedParameter.Id == "loot.stashMedicalAntiRadBias")
        {
            var nextState = e.Key switch
            {
                Key.Up or Key.Right or Key.Add or Key.OemPlus or Key.PageUp or Key.End => 1.0,
                Key.Down or Key.Left or Key.Subtract or Key.OemMinus or Key.PageDown or Key.Home => 0.0,
                _ => -1.0
            };
            if (nextState >= 0.0)
            {
                _selectedParameter.SnapCurrentNumberToMarker(nextState);
                InvalidateVisual();
                e.Handled = true;
                return;
            }
        }
        var weatherNoiseKeyboard = Family == "HumanAwareness"
            && HumanCombatPolicy.IsWeatherNoise(_selectedParameter.Id);
        var stepCount = e.Key switch
        {
            Key.Up or Key.Right or Key.Add or Key.OemPlus => 1,
            Key.Down or Key.Left or Key.Subtract or Key.OemMinus => -1,
            Key.PageUp => 10,
            Key.PageDown => -10,
            _ => 0
        };

        var isMedicalMax = Family == "StashMedicalComposition"
            && IsStashMedicalMax(_selectedParameter.Id);
        var isMedicalMin = Family == "StashMedicalComposition"
            && IsStashMedicalMin(_selectedParameter.Id);
        var minimum = isChoice ? _selectedParameter.ChoiceMinimum
            : isMedicalMax ? 0.0 : _selectedParameter.Minimum;
        var maximum = isChoice ? _selectedParameter.ChoiceMaximum
            : Family == "StashMedicalComposition"
                && IsMedicalPriorityWeight(_selectedParameter)
                ? 1.0 : isMedicalMax || isMedicalMin ? 5.0 : _selectedParameter.Maximum;
        var current = isChoice ? _selectedParameter.ChoiceIndex
            : isRangeMin ? _selectedParameter.CurrentMinNumber
            : isRangeMax ? _selectedParameter.CurrentMaxNumber
            : isMedicalMax ? StashMedicalMaxDisplay(_selectedParameter.CurrentNumber)
            : _selectedParameter.CurrentNumber;
        var step = isChoice ? _selectedParameter.ChoiceTickFrequency :
            ConsumableDurationStep(_selectedParameter);

        double next;
        // UP/RIGHT and END increase masking; HOME removes masking.
        if (e.Key == Key.Home)
            next = weatherNoiseKeyboard ? maximum : minimum;
        else if (e.Key == Key.End)
            next = weatherNoiseKeyboard ? minimum : maximum;
        else if (stepCount != 0)
            next = current + (weatherNoiseKeyboard ? -stepCount : stepCount) * step;
        else
            return;

        if (Family == "StashMedicalComposition"
            && IsMedicalPriorityWeight(_selectedParameter))
            next = Math.Clamp(next, minimum, maximum);
        if (isChoice)
            _selectedParameter.ChoiceIndex = Math.Clamp(next, minimum, maximum);
        else if (isRangeMin)
            _selectedParameter.CurrentMinNumber = Snap(_selectedParameter, next);
        else if (isRangeMax)
            _selectedParameter.CurrentMaxNumber = Snap(_selectedParameter, next);
        else if (isMedicalMax)
            _selectedParameter.CurrentNumber =
                StashMedicalMaxStore(Math.Clamp(Math.Round(next), 0.0, 5.0));
        else if (isMedicalMin)
            _selectedParameter.CurrentNumber = Math.Clamp(Math.Round(next), 0.0, 5.0);
        else
            _selectedParameter.CurrentNumber = Snap(_selectedParameter, next);

        EnforceFamilyConstraints(_selectedParameter);
        InvalidateVisual();
        e.Handled = true;
    }

    private void UpdateTarget(HitTarget target, Point point)
    {
        // Also guard an already-captured drag if its parent switch becomes OFF.
        if (!target.Parameter.IsControlEnabled || IsNpcBonusSliderLocked(target.Parameter)
            || target.Kind == HitKind.Toggle)
            return;

        if (target.Kind is HitKind.FatigueJoint or HitKind.FatigueReloadJoint)
        {
            _fatigueReloadInteraction = target.Kind == HitKind.FatigueReloadJoint;
            var threshold = target.Parameter;
            var effect = FatigueEffectFor(threshold);
            if (effect is null || !threshold.IsControlEnabled || !effect.IsControlEnabled)
                return;
            var x = Math.Clamp((point.X - target.MapRect.Left) /
                Math.Max(1.0, target.MapRect.Width), 0, 1);
            var y = Math.Clamp((target.MapRect.Bottom - point.Y) /
                Math.Max(1.0, target.MapRect.Height), 0, 1);
            var maximum = Family == "FatigueCurve" &&
                _fatigueReloadInteraction ? FatigueReloadMaximum() : FatigueAimMaximum();
            // White reload ring edits only its own penalty. The gold onset
            // threshold is exclusively owned by the gold aim ring.
            if (!_fatigueReloadInteraction)
                threshold.CurrentNumber = Snap(threshold, threshold.Minimum +
                    x * (threshold.Maximum - threshold.Minimum));
            effect.CurrentNumber = Snap(effect, Math.Clamp(y * maximum,
                effect.Minimum, effect.Maximum));
            EnforceFamilyConstraints(threshold);
            InvalidateVisual();
            return;
        }
        if (target.Kind == HitKind.HungerJoint)
        {
            var threshold = target.Parameter;
            var effect = P(threshold.Id == "survival.hungerMediumThreshold"
                ? "survival.hungerMediumStaminaRegen"
                : "survival.hungerStrongStaminaRegen");
            if (effect is null || !threshold.IsControlEnabled || !effect.IsControlEnabled)
                return;
            var x = Math.Clamp((point.X - target.MapRect.Left) /
                Math.Max(1.0, target.MapRect.Width), 0.0, 1.0);
            var y = Math.Clamp((target.MapRect.Bottom - point.Y) /
                Math.Max(1.0, target.MapRect.Height), 0.0, 1.0);
            threshold.CurrentNumber = Snap(threshold,
                threshold.Minimum + x * (threshold.Maximum - threshold.Minimum));
            // Joint Y spans actual negative recovery effects only: -100..0%.
            var signedEffect = -100.0 + y * 100.0;
            effect.CurrentNumber = Snap(effect,
                Math.Clamp(-signedEffect / 100.0, effect.Minimum, effect.Maximum));
            EnforceFamilyConstraints(threshold);
            InvalidateVisual();
            return;
        }

        if (target.Kind is HitKind.TacticalCooldown or HitKind.TacticalSpread)
        {
            UpdateHumanTacticsTarget(target, point);
            return;
        }

        if (target.Kind is HitKind.RadarRadius or HitKind.RadarArc)
        {
            UpdateAwarenessTarget(target, point);
            return;
        }

        if (target.Kind == HitKind.HumanJoint)
        {
            var h = P(Family switch
            {
                "EquipmentWearBalance" => "equipment.armorDurability",
                "FlycatcherSlowdown" => "environment.flycatcherMovementSpeed",
                _ => "combat.npcHealth"
            });
            var d = P(Family switch
            {
                "EquipmentWearBalance" => "equipment.weaponWearPerShot",
                "FlycatcherSlowdown" => "environment.flycatcherTurnSpeed",
                _ => "combat.npcWeaponDamage"
            });
            if (h is null || d is null || !h.IsControlEnabled || !d.IsControlEnabled)
                return;
            var x = Math.Clamp((point.X - target.MapRect.Left) / Math.Max(1.0, target.MapRect.Width), 0.0, 1.0);
            var y = Math.Clamp((target.MapRect.Bottom - point.Y) / Math.Max(1.0, target.MapRect.Height), 0.0, 1.0);
            h.CurrentNumber = Snap(h, h.Minimum + x * (h.Maximum - h.Minimum));
            d.CurrentNumber = Snap(d, d.Minimum + y * (d.Maximum - d.Minimum));
            EnforceFamilyConstraints(h);
            EnforceFamilyConstraints(d);
            InvalidateVisual();
            return;
        }

        // Dial edits directly by pointer angle, unlike rectangular X/Y bars.
        // The lower 90-degree gap snaps to its nearest end stop. Clicking
        // the center selects a knob without changing its configured value.
        if (target.Kind == HitKind.Knob)
        {
            var center = new Point(target.MapRect.Left + target.MapRect.Width / 2,
                target.MapRect.Top + target.MapRect.Height / 2);
            var dx = point.X - center.X;
            var dy = point.Y - center.Y;
            if (dx * dx + dy * dy < 20.0 * 20.0)
                return;

            var angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            var clockwise = (angle - WeaponKnobStartAngle + 360.0) % 360.0;
            var normalized = clockwise > WeaponKnobSweepAngle
                ? (clockwise < 315.0 ? 1.0 : 0.0)
                : clockwise / WeaponKnobSweepAngle;
            var value = target.VisualMinimum + normalized *
                (target.VisualMaximum - target.VisualMinimum);
            target.Parameter.CurrentNumber = Snap(target.Parameter, value);
            EnforceFamilyConstraints(target.Parameter);
            InvalidateVisual();
            return;
        }

        double ratio;

        if (target.Kind == HitKind.Choice && Family == "NpcLootLoadout")
        {
            // Chip index = package; toggle it within the canonical list.
            var package = NpcCorpsePackages.Sids[
                Math.Clamp((int)Math.Round(target.VisualMinimum), 0, NpcCorpsePackages.Sids.Count - 1)];
            target.Parameter.CurrentText = NpcCorpsePackages.Toggle(
                target.Parameter.CurrentText, package);
            InvalidateVisual();
            return;
        }

        if (target.Kind is HitKind.Horizontal or HitKind.RangeMin or HitKind.RangeMax)
        {
            ratio = Math.Clamp(
                (point.X - target.MapRect.Left) / Math.Max(1.0, target.MapRect.Width),
                0.0,
                1.0);

            if (target.Reverse)
                ratio = 1.0 - ratio;
        }
        else
        {
            ratio = Math.Clamp(
                (target.MapRect.Bottom - point.Y) / Math.Max(1.0, target.MapRect.Height),
                0.0,
                1.0);
        }

        var raw = target.VisualMinimum + ratio * (target.VisualMaximum - target.VisualMinimum);
        if (target.Kind == HitKind.Choice)
            target.Parameter.ChoiceIndex = Math.Round(raw, MidpointRounding.AwayFromZero);
        else if (target.Kind == HitKind.RangeMin)
            target.Parameter.CurrentMinNumber = Snap(target.Parameter, raw);
        else if (target.Kind == HitKind.RangeMax)
            target.Parameter.CurrentMaxNumber = Snap(target.Parameter, raw);
        else if (Family == "StashMedicalComposition"
            && IsStashMedicalMax(target.Parameter.Id))
            target.Parameter.CurrentNumber =
                StashMedicalMaxStore(Math.Clamp(Math.Round(raw), 0.0, 5.0));
        else if (Family == "StashMedicalComposition"
            && IsStashMedicalMin(target.Parameter.Id))
            target.Parameter.CurrentNumber = Math.Clamp(Math.Round(raw), 0.0, 5.0);
        else
            target.Parameter.CurrentNumber = Snap(target.Parameter, raw);

        EnforceFamilyConstraints(target.Parameter);

        InvalidateVisual();
    }

    private void EnforceFamilyConstraints(ParameterViewModel movedParameter)
    {
        EnforceAmmoPoolValidity(movedParameter);

        if (Family == "FatigueCurve")
        {
            EnforceOrderedTriplet(
                movedParameter,
                P("survival.sleepLowThreshold"),
                P("survival.sleepMediumThreshold"),
                P("survival.sleepStrongThreshold"));
        }
        else if (Family == "HungerLadder")
        {
            EnforceOrderedTriplet(
                movedParameter,
                P("survival.hungerLowThreshold"),
                P("survival.hungerMediumThreshold"),
                P("survival.hungerStrongThreshold"));
        }
    }

    private static void EnforceOrderedTriplet(
        ParameterViewModel movedParameter,
        ParameterViewModel? low,
        ParameterViewModel? medium,
        ParameterViewModel? high)
    {
        if (low is null || medium is null || high is null)
            return;

        if (ReferenceEquals(movedParameter, low))
        {
            if (medium.CurrentNumber < low.CurrentNumber)
                medium.CurrentNumber = low.CurrentNumber;
            if (high.CurrentNumber < medium.CurrentNumber)
                high.CurrentNumber = medium.CurrentNumber;
            return;
        }

        if (ReferenceEquals(movedParameter, medium))
        {
            if (low.CurrentNumber > medium.CurrentNumber)
                low.CurrentNumber = medium.CurrentNumber;
            if (high.CurrentNumber < medium.CurrentNumber)
                high.CurrentNumber = medium.CurrentNumber;
            return;
        }

        if (ReferenceEquals(movedParameter, high))
        {
            if (medium.CurrentNumber > high.CurrentNumber)
                medium.CurrentNumber = high.CurrentNumber;
            if (low.CurrentNumber > medium.CurrentNumber)
                low.CurrentNumber = medium.CurrentNumber;
        }
    }

    private void EnforceAmmoPoolValidity(ParameterViewModel movedParameter)
    {
        if (Family != "AmmoDistribution")
            return;

        var family918 = P("loot.ammoBoxWeight918");
        var family545 = P("loot.ammoBoxWeight545");
        var family012 = P("loot.ammoBoxWeight012");
        if (family918 is null || family545 is null || family012 is null)
            return;

        if (family918.CurrentNumber > Epsilon
            || family545.CurrentNumber > Epsilon
            || family012.CurrentNumber > Epsilon)
        {
            return;
        }

        // .45 ACP exists only in the NATO pool. The SNG pool therefore needs at least
        // one of its three shared families to retain a positive weight. If the user
        // tries to zero the final active SNG family, keep that actively edited family
        // at one visible tick above zero instead of silently changing another family.
        var fallback = ReferenceEquals(movedParameter, family918)
            ? family918
            : ReferenceEquals(movedParameter, family545)
                ? family545
                : ReferenceEquals(movedParameter, family012)
                    ? family012
                    : family918;

        var minimumPositive = Math.Max(fallback.TickFrequency, fallback.Minimum);
        if (minimumPositive <= Epsilon)
            minimumPositive = 0.25;

        fallback.CurrentNumber = Math.Clamp(minimumPositive, fallback.Minimum, fallback.Maximum);
    }

    private HitTarget? FindTarget(Point point)
    {
        // Medical quantity: two independent source values occupy one shared
        // physical rail. Choose the nearest handle, breaking ties by Y when
        // almost coincident, exactly as the dropped-weapon condition editor.
        if (Family == "StashMedicalComposition")
        {
            foreach (var pair in new[]
            {
                (Min: "loot.stashMedkitMinCount", Max: "loot.stashMedkitMaxCount"),
                (Min: "loot.stashArmyMedkitMinCount", Max: "loot.stashArmyMedkitMaxCount")
            })
            {
                var min = P(pair.Min);
                var max = P(pair.Max);
                var lower = _hitTargets.FirstOrDefault(t =>
                    ReferenceEquals(t.Parameter, min) && t.Kind == HitKind.Horizontal);
                var upper = _hitTargets.FirstOrDefault(t =>
                    ReferenceEquals(t.Parameter, max) && t.Kind == HitKind.Horizontal);
                if (min is null || max is null || lower is null || upper is null
                    || !lower.HitRect.Contains(point))
                    continue;
                var minX = ValueToX(Math.Clamp(min.CurrentNumber, 0.0, 5.0),
                    0.0, 5.0, lower.MapRect, false);
                var maxX = ValueToX(StashMedicalMaxDisplay(max.CurrentNumber),
                    0.0, 5.0, upper.MapRect, false);
                var dMinX = Math.Abs(point.X - minX);
                var dMaxX = Math.Abs(point.X - maxX);
                var centerY = lower.MapRect.Top + lower.MapRect.Height / 2.0;
                if (dMinX <= 14.0 && dMaxX <= 14.0)
                {
                    var separation = Math.Abs(maxX - minX) < 16.0 ? 7.0 : 0.0;
                    var dMin = Math.Pow(dMinX, 2) +
                        Math.Pow(point.Y - (centerY - separation), 2);
                    var dMax = Math.Pow(dMaxX, 2) +
                        Math.Pow(point.Y - (centerY + separation), 2);
                    if (Math.Abs(dMin - dMax) > Epsilon)
                        return dMin < dMax ? lower : upper;
                }
                if (Math.Abs(dMinX - dMaxX) > .001)
                    return dMinX < dMaxX ? lower : upper;
                return ReferenceEquals(_selectedParameter, max) ? upper
                    : ReferenceEquals(_selectedParameter, min) ? lower
                    : point.Y > centerY ? upper : lower;
            }
        }

        if (Family == "NpcLootLoadout")
        {
            var condition = P("loot.droppedWeaponCondition");
            var lower = _hitTargets.FirstOrDefault(t =>
                ReferenceEquals(t.Parameter, condition) && t.Kind == HitKind.RangeMin);
            var upper = _hitTargets.FirstOrDefault(t =>
                ReferenceEquals(t.Parameter, condition) && t.Kind == HitKind.RangeMax);
            if (condition is not null && lower is not null && upper is not null
                && lower.HitRect.Contains(point))
            {
                var minX = ValueToX(condition.CurrentMinNumber,
                    condition.Minimum, condition.Maximum, lower.MapRect, false);
                var maxX = ValueToX(condition.CurrentMaxNumber,
                    condition.Minimum, condition.Maximum, upper.MapRect, false);
                var dMinX = Math.Abs(point.X - minX);
                var dMaxX = Math.Abs(point.X - maxX);
                var centerY = lower.MapRect.Top + lower.MapRect.Height / 2.0;
                if (dMinX <= 14.0 && dMaxX <= 14.0)
                {
                    var separation = Math.Abs(maxX - minX) < 16.0 ? 7.0 : 0.0;
                    var a = Math.Pow(dMinX, 2) +
                        Math.Pow(point.Y - (centerY - separation), 2);
                    var b = Math.Pow(dMaxX, 2) +
                        Math.Pow(point.Y - (centerY + separation), 2);
                    if (Math.Abs(a - b) > Epsilon)
                        return a < b ? lower : upper;
                }
                if (Math.Abs(dMinX - dMaxX) > 0.001)
                    return dMinX < dMaxX ? lower : upper;
                return _selectedHitKind == HitKind.RangeMax ? upper
                    : _selectedHitKind == HitKind.RangeMin ? lower
                    : point.Y > centerY ? upper : lower;
            }
        }

        // Two Overweight stage thresholds may be only 2.5 percentage
        // points apart. Never let the last-painted handle steal an
        // overlapping hit: pick the nearest actual handle/axis marker.
        if (Family == "OverweightThresholds")
        {
            HitTarget? nearest = null;
            var distanceSquared = double.PositiveInfinity;
            foreach (var candidate in _hitTargets)
            {
                if (candidate.Kind != HitKind.Horizontal
                    || !candidate.HitRect.Contains(point))
                    continue;
                var handleX = ValueToX(candidate.Parameter.CurrentNumber,
                    candidate.VisualMinimum, candidate.VisualMaximum,
                    candidate.MapRect, candidate.Reverse);
                var handleY = candidate.MapRect.Top + candidate.MapRect.Height / 2.0;
                var distance = Math.Pow(point.X - handleX, 2.0)
                    + Math.Pow(point.Y - handleY, 2.0);
                if (distance < distanceSquared)
                {
                    distanceSquared = distance;
                    nearest = candidate;
                }
            }
            if (nearest is not null)
                return nearest;
        }
        // Fatigue rings can overlap because both axes share threshold X.
        // Select the nearest ring center, not whichever was drawn last.
        if (Family == "FatigueCurve")
        {
            HitTarget? nearest = null;
            var nearestDistance = double.PositiveInfinity;
            foreach (var candidate in _hitTargets)
            {
                if (candidate.Kind is not (HitKind.FatigueJoint or HitKind.FatigueReloadJoint)
                    || !candidate.HitRect.Contains(point))
                    continue;
                var cx = candidate.HitRect.Left + candidate.HitRect.Width / 2;
                var cy = candidate.HitRect.Top + candidate.HitRect.Height / 2;
                var distance = (point.X - cx) * (point.X - cx) +
                    (point.Y - cy) * (point.Y - cy);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = candidate;
                }
            }
            if (nearest is not null)
                return nearest;
        }
        for (var i = _hitTargets.Count - 1; i >= 0; i--)
        {
            if (_hitTargets[i].HitRect.Contains(point))
                return _hitTargets[i];
        }

        return null;
    }

    private IEnumerable<ParameterViewModel> GetFamilyParameters()
    {
        foreach (var id in GetFamilyIds(Family))
        {
            if (_parameters.TryGetValue(id, out var parameter))
                yield return parameter;
        }
    }

    private ParameterViewModel? P(string id)
    {
        if (_parameters.TryGetValue(id, out var parameter))
            return parameter;

        // Some WPF data templates resolve Family before their Window-level
        // Parameters binding has fully settled. Recover the real source VM
        // from the bound collection instead of showing a false missing-CFG
        // placeholder. Rebind on Loaded also covers reused template instances.
        parameter = Parameters?.OfType<ParameterViewModel>()
            .FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.Ordinal));
        if (parameter is not null && GetFamilyIds(Family).Contains(id))
        {
            _parameters[id] = parameter;
            parameter.PropertyChanged += Parameter_PropertyChanged;
        }
        return parameter;
    }

    private ParameterViewModel? Linked(string id)
        => _linkedSources.TryGetValue(id, out var value) ? value : null;

    private bool IsSelected(ParameterViewModel? parameter)
        => parameter is not null && ReferenceEquals(parameter, _selectedParameter);

    // All eight drink durations step in real seconds: OFF = 1s, ON = 5s.
    private static double ConsumableDurationSecondsPerUnit(string id) => id switch
    {
        "survival.waterEffectDuration" => 30.0,
        "survival.energyDrinkEffectDuration" => 45.0,
        "survival.vodkaEffectDuration" or "survival.beerEffectDuration" => 20.0,
        "survival.magicVodkaEffectDuration" => 90.0,
        "survival.waterRegenDuration" or "survival.energyFullCostDuration" or
        "survival.energyPartialCostDuration" => 1.0,
        _ => 0.0
    };

    private double ConsumableDurationStep(ParameterViewModel parameter)
    {
        var secondsPerUnit = Family == "ConsumableMixer"
            ? ConsumableDurationSecondsPerUnit(parameter.Id) : 0.0;
        if (secondsPerUnit <= 0.0)
            return parameter.TickFrequency;
        var anchor = P("survival.waterInstantStaminaRestore");
        return (anchor?.DrinkDurationOverrideEnabled == true ? 5.0 : 1.0) / secondsPerUnit;
    }

    private double Snap(ParameterViewModel parameter, double raw)
    {
        var step = Math.Max(0.0000001, ConsumableDurationStep(parameter));
        var origin = Family == "ConsumableMixer" &&
            ConsumableDurationSecondsPerUnit(parameter.Id) > 0.0 ? 0.0 : parameter.Minimum;
        var snapped = origin +
                      Math.Round((raw - origin) / step, MidpointRounding.AwayFromZero) * step;

        // Off-grid vanilla stays reachable (same rule as the catalog snap).
        return parameter.ReferenceMagnet(raw,
            Math.Clamp(snapped, parameter.Minimum, parameter.Maximum));
    }

    private static double ValueToX(
        double value,
        double minimum,
        double maximum,
        Rect rect,
        bool reverse)
    {
        if (maximum <= minimum)
            return reverse ? rect.Right : rect.Left;

        var ratio = Math.Clamp((value - minimum) / (maximum - minimum), 0.0, 1.0);
        if (reverse)
            ratio = 1.0 - ratio;

        return rect.Left + rect.Width * ratio;
    }

    private static double ValueToY(double value, double minimum, double maximum, Rect rect)
    {
        if (maximum <= minimum)
            return rect.Bottom;

        var ratio = Math.Clamp((value - minimum) / (maximum - minimum), 0.0, 1.0);
        return rect.Bottom - rect.Height * ratio;
    }

    private static Brush CloneWithOpacity(Brush brush, double opacity)
    {
        var clone = brush.Clone();
        clone.Opacity = Math.Clamp(opacity, 0.0, 1.0);
        return clone;
    }

    private Brush FindBrush(string key, Brush fallback)
        => TryFindResource(key) as Brush ?? fallback;

    private FormattedText CreateText(string value, double size, Brush brush, FontWeight weight,
        double maxWidth = double.PositiveInfinity)
    {
        // Across aggregate labels, suppress redundant Base 1x badges while
        // retaining the live value and non-unit reference values.
        value = System.Text.RegularExpressions.Regex.Replace(value,
            @"\s*(?:\||/)\s*BASE\s+1(?:\.0+)?x\b|\bBASE\s+1(?:\.0+)?x\b",
            "", System.Text.RegularExpressions.RegexOptions.IgnoreCase).TrimEnd();
        var (ink, numberInk) = ReadoutInk.Resolve(brush);
        var formatted = new FormattedText(
            value,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, weight, FontStretches.Normal),
            Math.Max(9.0, size),
            ink,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);

        if (!double.IsInfinity(maxWidth))
        {
            // Ellipsize instead of allowing long CFG labels and percentage
            // values to escape the card at 1024-wide / high-DPI layouts.
            formatted.MaxTextWidth = Math.Max(1.0, maxWidth);
            formatted.MaxLineCount = 1;
            formatted.Trimming = TextTrimming.CharacterEllipsis;
        }
        ReadoutInk.Highlight(formatted, value, numberInk, Math.Max(9.0, size));

        return formatted;
    }

    // Shared rule for compound gamer-facing captions. Numeric tokens map 1:1
    // to their source parameters: only changed values turn gold. Labels,
    // units, signs, percentage symbols and unchanged numbers stay neutral.
    // Callers must provide the change flag in the same order as numeric tokens.
    private void DrawCenteredNumericChanges(
        DrawingContext dc, string caption, Point center, double size,
        Brush normal, Brush changedBrush, FontWeight weight, params bool[] changed)
    {
        var formatted = CreateText(caption, size, normal, weight);
        var numbers = System.Text.RegularExpressions.Regex.Matches(
            caption, @"[+\-−]?\d+(?:\.\d+)?");
        for (var i = 0; i < numbers.Count && i < changed.Length; i++)
            if (changed[i])
            {
                formatted.SetForegroundBrush(changedBrush,
                    numbers[i].Index, numbers[i].Length);
                formatted.SetFontSize(Math.Max(9.0, size) + 1.2,
                    numbers[i].Index, numbers[i].Length);
            }
        // Same centered alignment as existing labels, no layout shifts.
        dc.DrawText(formatted, new Point(
            center.X - formatted.Width / 2.0,
            center.Y - formatted.Height / 2.0));
    }

    private void DrawText(DrawingContext dc, string value, Point point, double size, Brush brush, FontWeight weight)
    {
        const double edge = 12.0;
        var maxWidth = Math.Max(1.0, ActualWidth - edge - point.X);
        dc.DrawText(CreateText(value, size, brush, weight, maxWidth), point);
    }

    private void DrawRightAlignedText(DrawingContext dc, string value, Point point, double size, Brush brush, FontWeight weight)
    {
        const double edge = 12.0;
        var right = Math.Min(point.X, ActualWidth - edge);
        var formatted = CreateText(value, size, brush, weight,
            Math.Max(1.0, right - edge));
        dc.DrawText(formatted,
            new Point(right - formatted.WidthIncludingTrailingWhitespace, point.Y));
    }

    private void DrawCenteredText(DrawingContext dc, string value, Point point, double size, Brush brush, FontWeight weight)
    {
        const double edge = 12.0;
        var formatted = CreateText(value, size, brush, weight,
            Math.Max(1.0, ActualWidth - edge * 2.0));
        var left = Math.Clamp(
            point.X - formatted.WidthIncludingTrailingWhitespace / 2.0,
            edge, Math.Max(edge, ActualWidth - edge - formatted.WidthIncludingTrailingWhitespace));
        dc.DrawText(formatted, new Point(left, point.Y));
    }

    private static string FriendlyValue(ParameterViewModel parameter)
    {
        return parameter.Id switch
        {
            "survival.sleepEligibilityThreshold" => $"{parameter.CurrentNumber:0} pts",
            "survival.minimumSleepHours" => $"{parameter.CurrentNumber:0} h",
            "survival.sleepHealthRestore" => $"{parameter.CurrentNumber:0} HP",
            "survival.sleepStaminaRestore" => $"{parameter.CurrentNumber * 100:0}%",

            "survival.hungerRate" => $"{parameter.CurrentNumber:0.000} pts/s",
            "survival.hungerLowThreshold" or
            "survival.hungerMediumThreshold" or
            "survival.hungerStrongThreshold" => $"{parameter.CurrentNumber:0} pts",
            "survival.hungerMediumStaminaRegen" or
            "survival.hungerStrongStaminaRegen" or
            "survival.wellFedStaminaRegen" => $"{parameter.CurrentNumber * 100:0}%",

            "survival.starvationDamageInterval" or
            "survival.starvationPenaltyDelay" => $"{parameter.CurrentNumber:0.#} s",
            "survival.starvationDamage" => $"{parameter.CurrentNumber:0.#} dmg",
            "survival.starvationHealthRegenPenalty" => $"{parameter.CurrentNumber * 100:0}%",
            "survival.starvationStaminaDrain" => parameter.CurrentDisplay,

            "survival.radiationRecovery" => $"{parameter.CurrentNumber:0.00} pts/s",
            "survival.radiationAccumulation" or
            "survival.radiationDamage" => $"{parameter.CurrentNumber:0.##}×",

            "economy.buyCondition" or
            "economy.sellCondition" => $"{parameter.CurrentNumber:0.##}×",
            "economy.traderMinBuyCondition" or
            "economy.itemValueFloor" => $"{parameter.CurrentNumber * 100:0}%",

            "survival.sleepinessRate" => $"{parameter.CurrentNumber:0.000} pts/s",
            "survival.sleepLowThreshold" or
            "survival.sleepMediumThreshold" or
            "survival.sleepStrongThreshold" => $"{parameter.CurrentNumber:0} pts",
            "survival.energyDrinkFatigueRelief" => $"{parameter.CurrentNumber:0.##}×",

            "survival.waterInstantStaminaRestore" or
            "survival.waterStaminaEffectStrength" or
            "survival.energyDrinkStaminaRecoveryStrength" or
            "survival.waterEffectDuration" or
            "survival.energyDrinkEffectDuration" or
            "survival.vodkaEffectDuration" or
            "survival.beerEffectDuration" or
            "survival.magicVodkaEffectDuration" => $"{parameter.CurrentNumber:0.##}×",

            _ => parameter.CurrentDisplay
        };
    }

    private static string ShortLabel(ParameterViewModel parameter)
        => parameter.Label.Replace(" - ", " ").Trim();

    private static string FormatCompact(double value)
        => value.ToString(Math.Abs(value) < 1.0 ? "0.###" : "0.##", CultureInfo.InvariantCulture);

    private double GetDesiredHeight(string family, double width)
        => family switch
        {
            "CouponFlow" => CouponBoardHeight(width),
            "ServiceCostsBoard" => ServicePriceBoardHeight(width),
            "ItemWeightBoard" => EconomyBoardHeight(width, 4),
            "LairPopulation" => LairPopulationBoardHeight(width),
            "ZoneWeather" => ZoneWeatherHeight(width),
            "TraderRestock" => 48.0 + 2.0 * RestockCardHeight + RestockCardGap + 12.0,
            "FallDamage" => ArtifactKnobTop + ArtifactKnobHeight + 10.0,
            "ArtifactHunting" => ArtifactHuntingHeight(width),
            "HumanTactics" => HumanTacticsHeight(width),
            "HumanAwareness" => HumanAwarenessHeight(width),
            "FlycatcherSlowdown" => FlycatcherBoardHeight(width),
            "AnomalySpecialEffects" => 270.0,
            "NpcLootLoadout" => NpcLootBoardHeight(width),
            "WorldLootLayout" => WorldLootHeight(width),
            "StashContentMix" => StashContentMixHeight(width),
            "StashMedicalComposition" => StashMedicalCompositionHeight(width),
            "StashGear" => StashGearHeight(width),
            "StashSmartLoot" => StashSmartLootHeight(width),
            "StaminaCore" => 323.0,
            "OverweightThresholds" => OverweightProfileHeight(width),
            "WaterStaminaPressure" => 171.0,
            "FatigueCurve" => CompactFatigueHeight(width),
            "EquipmentWearBalance" => 242.0,
            "HumanCombatProfile" => HumanCombatBoardHeight(width),
            "PlayerWeaponProfile" => 449.0,
            "CoreHealthDashboard" => width >= 700.0 ? 282.0 : 365.0,
            "SevereFatiguePenaltyBoard" => 376.0,
            "MasterMedicalHealing" => MasterMedicalHealingHeight,
            "MasterLowHealth" => MasterConditionalHeight(width),
            "MasterRadiationPenalty" => MasterConditionalHeight(width),
            "ConsumableMixer" => CompactConsumableHeight(width),
            "SleepingDashboard" => 370.0,
            "HungerLadder" => CompactHungerHeight(width),
            "StarvationTimeline" => MasterStarvationHeight(width),
            "RadiationBalance" => RadiationBoardHeight(width),
            "TradingDashboard" => 273.0,
            "RepairCurve" => 324.0,
            "AmmoDistribution" => LayoutAmmoDistribution(width).Height,
            _ => 340.0
        };

    // Measured heights follow the painted responsive editors, so the
    // last mixer lane and every remaining gear/medical dial stay visible.
    // Mirrors DrawStashContentMix: 121 (+128 narrow: three stacked row-1
    // controls) + ODDS 172 + 8 + ADJUST ODDS 258 + 12 padding.
    // Row-2 BLUE BOX REDUCTION cell pitch (56-DIP cell + 8-DIP gap).
    private const double BlueBoxRowPitch = 64.0;

    private double StashContentMixHeight(double width)
        => width >= 700.0 ? 571.0 + BlueBoxRowPitch : 699.0 + BlueBoxRowPitch;
    // 40 + ODDS 134 + 8 + ADJUST (88 wide / 142 narrow) + 27 + QUANTITY
    // (122 wide / 254 narrow) + 14 padding.
    private static double StashMedicalCompositionHeight(double width)
        => width >= 700.0 ? 433.0 : 619.0;
    // Paint width is ActualWidth - 30 DIP. At host widths 540–569 DIP
    // the FOUR-knob mixer still paints in two rows and needs 612 DIP.
    private static double StashGearHeight(double width)
        => width < 570.0 ? 670.0 : 502.0;

    // Renderer measurements and painted card extents must agree at every breakpoint.
    private static double CompactFatigueHeight(double width)
    {
        return SurvivalPrimaryPreviewTop + FatigueCombatInset +
            FatigueCombatGraphHeight + 12.0;
    }

    private static double ConsumableMedicineKnobTop(double width)
        => ConsumableDurationTop + ConsumableTimelineHeight(width) + 14.0;

    private static double CompactConsumableHeight(double width)
        => ConsumableMedicineKnobTop(width) + 181.0 + 14.0;

    private static double CompactHungerHeight(double width)
    {
        var frameBottom = SurvivalPrimaryPreviewTop + HungerSurvivalInset +
            HungerProfileHeight;
        var foodRows = width >= 700.0 ? 2 : 4;
        return frameBottom + HungerFoodCardsOffset
            + (foodRows - 1) * HungerFoodRowPitch + HungerFoodCardHeight + 12.0;
    }

    private static IReadOnlyList<string> GetFamilyIds(string family)
        => family switch
        {
            "CouponFlow" => new[]
            {
                "economy.startingMoney",
                "economy.mainQuestReward",
                "economy.sideQuestReward"
            },
            "ServiceCostsBoard" => new[]
            {
                "economy.fastTravelCost",
                "economy.upgradeCost",
                "economy.repairCostBase"
            },
            "ArtifactHunting" => ArtifactSpawnPolicy.ParameterIds,
            "HumanTactics" => HumanCombatPolicy.TacticsBoardIds,
            "HumanAwareness" => HumanCombatPolicy.AwarenessIds,
            "LairPopulation" => LairPopulationPolicy.ParameterIds,
            "ZoneWeather" => ZoneTimersPolicy.WeatherIds,
            "TraderRestock" => ZoneTimersPolicy.RestockIds.ToArray(),
            "FallDamage" => new[] { FallDamageId },
            "ItemWeightBoard" => new[]
            {
                "equipment.ammoWeight",
                "equipment.consumableWeight",
                "equipment.weaponWeight",
                "equipment.armorWeight"
            },
            "FlycatcherSlowdown" => new[]
            {
                "environment.flycatcherMovementSpeed",
                "environment.flycatcherTurnSpeed",
                // The two native source knobs now live beside the crosshair.
                // Include them for live binding/refresh and shared R reset.
                "environment.razorBleeding",
                "environment.psyAnomalyIntensity"
            },
            "AnomalySpecialEffects" => new[]
            {
                "environment.razorBleeding",
                "environment.psyAnomalyIntensity"
            },
            "NpcLootLoadout" => new[]
            {
                "loot.npcSmartLootEnabled",
                "loot.npcCorpseBonus",
                "loot.genericCorpseReduction",
                "loot.npcMedicalChance",
                "loot.npcWeaponAmmoSupply",
                "loot.droppedWeaponCondition"
            },
            "WorldLootLayout" => new[]
            {
                "loot.looseUniqueWeaponShuffle",
                "loot.worldWeaponShuffle",
                "loot.worldWeaponDensity",
                "loot.worldAttachmentShuffle",
                "loot.worldDetectors",
                "loot.worldArmorRemoved",
                "loot.looseArtifactsRemoved",
                "loot.looseOpticsRemoved",
                "loot.blueprintShuffle",
                "loot.worldAttachmentShuffleAllStashes",
                "loot.blueprintShuffleAllStashes"
            },
            "StashContentMix" => new[]
            {
                "loot.genericStashReduction",
                "loot.blueBoxSupplyReduction",
                "loot.stashMixAmmo", "loot.stashMixMedical", "loot.stashMixFood",
                "loot.stashMixDrinks", "loot.stashMixGrenades", "loot.stashMixCoupons",
                "loot.cheapStashAmmoQuantity", "loot.mediumStashAmmoQuantity",
                "loot.expensiveStashAmmoQuantity",
                "loot.standardStashChanceScale", "loot.rareStashChanceScale",
                "loot.cheapStashGrenadeChance", "loot.cheapStashGrenadeQuantity",
                "loot.mediumStashMedicalChance", "loot.mediumStashDrinksChance",
                "loot.mediumStashCouponsChance", "loot.expensiveStashAmmoChance",
                "loot.expensiveStashMedicalChance", "loot.expensiveStashFoodChance",
                "loot.expensiveStashDrinksChance", "loot.expensiveStashGrenadesChance",
                "loot.expensiveStashMoneyChance"
            },
            "StashMedicalComposition" => new[]
            {
                "loot.stashMedicalBandageBias", "loot.stashMedicalMedkitBias",
                "loot.stashMedicalArmyMedkitBias", "loot.stashMedicalAntiRadBias",
                "loot.stashMedicalBandageChanceScale", "loot.stashMedicalMedkitChanceScale",
                "loot.stashMedicalArmyMedkitChanceScale", "loot.stashMedicalAntiRadChanceScale",
                "loot.stashMedkitMinCount", "loot.stashMedkitMaxCount",
                "loot.stashArmyMedkitMinCount", "loot.stashArmyMedkitMaxCount"
            },
            "StashSmartLoot" => new[]
            {
                StashEffectiveState.SmartEnabledId,
                StashEffectiveState.SmartStockedId, StashEffectiveState.SmartShortId,
                StashEffectiveState.SmartMedsId, StashEffectiveState.SmartAmmoId,
                StashEffectiveState.SmartFoodDrinksId, StashEffectiveState.SmartGrenadesId
            },
            "StashGear" => new[]
            {
                "loot.stashGearEnabled", "loot.stashGearCoveragePercent",
                "loot.stashGearWeaponWeight", "loot.stashGearArmorWeight",
                "loot.stashGearArtifactWeight", "loot.stashGearAttachmentWeight",
                "loot.stashGearBonusChance"
            },
            "StaminaCore" => new[] {
                "stamina.maxSP", "stamina.regeneration",
                "stamina.vaultMaxHeight" },
            "OverweightThresholds" => new[] {
                "stamina.maxCarryWeight",
                "stamina.overweightLightThreshold", "stamina.overweightMediumThreshold",
                "stamina.overweightHeavyThreshold", "stamina.overweightCriticalThreshold" },
            "WaterStaminaPressure" => new[] { "stamina.waterMediumDrain", "stamina.waterStrongDrain" },
            "FatigueCurve" => new[]
            {
                "survival.sleepinessRate",
                "survival.sleepLowThreshold",
                "survival.sleepMediumThreshold",
                "survival.sleepStrongThreshold",
                "survival.energyDrinkFatigueRelief",
                "survival.fatigueLowAimPenalty",
                "survival.fatigueMediumAimPenalty",
                "survival.fatigueStrongAimPenalty",
                "survival.fatigueMediumReloadPenalty",
                "survival.fatigueStrongReloadPenalty"
            },
            "EquipmentWearBalance" => new[]
            {
                "equipment.armorDurability",
                "equipment.weaponWearPerShot",
                "equipment.weaponBaseDurability"
            },
            "HumanCombatProfile" => new[]
            {
                "combat.npcHealth",
                "combat.npcWeaponDamage",
                "combat.explosionDamage"
            },
            "PlayerWeaponProfile" => new[]
            {
                "combat.playerWeaponDamage",
                "combat.playerHeadshotMultiplier",
                "combat.weaponJamming",
                "combat.holdBreathDuration",
                "combat.holdBreathRecovery",
                "combat.holdBreathAfterSway"
            },
            "CoreHealthDashboard" => new[]
            {
                "health.maxHP",
                "health.invulnerable",
                "health.baseRegen",
                "health.regenDelay",
                "health.regenerationScalar",
                "health.lowHealthRegen"
            },
            "SevereFatiguePenaltyBoard" => new[]
            {
                "advanced.fatigueMechanics",
                "survival.severeFatigueMaxStamina",
                "survival.severeFatigueCarryWeight",
                "survival.severeFatigueRecoil",
                "survival.severeFatigueAimSway",
                "survival.severeFatigueDispersion"
            },
            "MasterMedicalHealing" => new[]
            {
                "advanced.masterEffectModifierMechanics",
                "health.masterBandageModifier",
                "health.masterMedkitModifier",
                "health.masterArmyMedkitModifier"
            },
            "MasterLowHealth" => new[]
            {
                "advanced.lowHealthMechanics",
                "health.masterLowHealthPenalty"
            },
            "MasterRadiationPenalty" => new[]
            {
                "advanced.radiationMechanics",
                "survival.radiationStaminaDrainPenalty"
            },
            "ConsumableMixer" => new[]
            {
                "survival.waterInstantStaminaRestore",
                "survival.energyDrinkInstantStaminaRestore",
                "survival.waterStaminaEffectStrength",
                "survival.waterStaminaCostReduction",
                "survival.energyDrinkStaminaRecoveryStrength",
                "survival.waterEffectDuration",
                "survival.waterRegenDuration",
                "survival.energyDrinkEffectDuration",
                "survival.energyFullCostDuration",
                "survival.energyPartialCostDuration",
                "survival.waterHungerRelief",
                "survival.drinkHungerPenalty",
                "survival.vodkaEffectDuration",
                "survival.beerEffectDuration",
                "survival.magicVodkaEffectDuration",
                "survival.vincaBleedRecovery",
                "survival.vincaDuration",
                "survival.herculesCarryBonus",
                "survival.herculesDuration",
                "survival.psiBlockRecovery",
                "survival.psiBlockDuration"
            },
            "SleepingDashboard" => new[]
            {
                "survival.sleepEligibilityThreshold",
                "survival.minimumSleepHours",
                "survival.sleepHealthRestore",
                "survival.sleepStaminaRestore"
            },
            "HungerLadder" => new[]
            {
                "survival.hungerRate",
                "survival.hungerLowThreshold",
                "survival.hungerMediumThreshold",
                "survival.hungerStrongThreshold",
                "survival.hungerMediumStaminaRegen",
                "survival.hungerStrongStaminaRegen",
                "survival.wellFedStaminaRegen",
                "survival.breadSatiety",
                "survival.sausageSatiety",
                "survival.cannedFoodSatiety",
                "survival.milkSatiety"
            },
            "StarvationTimeline" => new[]
            {
                "advanced.starvationMechanics",
                "survival.starvationStaminaDrain",
                "survival.starvationDamage",
                "survival.starvationDamageInterval",
                "survival.starvationPenaltyDelay",
                "survival.starvationHealthRegenPenalty"
            },
            "RadiationBalance" => new[]
            {
                "survival.radiationAccumulation",
                "survival.radiationRecovery",
                "survival.radiationDamage"
            },
            "TradingDashboard" => new[]
            {
                "economy.buyCondition",
                "economy.sellCondition",
                "economy.traderMinBuyCondition",
                "economy.itemValueFloor"
            },
            "RepairCurve" => new[]
            {
                "economy.repairEnemy",
                "economy.repairDisaffection",
                "economy.repairNeutral",
                "economy.repairFriend"
            },
            "AmmoDistribution" => new[]
            {
                "loot.destructibleAmmoQuantity",
                "loot.destructibleGrenadeQuantity",
                "loot.ammoBoxWeight918",
                "loot.ammoBoxWeight045",
                "loot.ammoBoxWeight545",
                "loot.ammoBoxWeight012",
                "loot.medicalBoxArmyMedkitWeight",
                "loot.foodBoxBranch",
                "loot.drinkBoxBranch",
                "loot.foodBoxSausage",
                "loot.foodBoxBread",
                "loot.foodBoxCanned",
                "loot.foodBoxMilk",
                "loot.drinkBoxWater",
                "loot.drinkBoxBeer",
                "loot.drinkBoxVodka",
                "loot.drinkBoxEnergy",
                "loot.foodBoxBranchExperienced",
                "loot.foodBoxBranchVeteran",
                "loot.foodBoxBranchMaster",
                "loot.drinkBoxBranchExperienced",
                "loot.drinkBoxBranchVeteran",
                "loot.drinkBoxBranchMaster",
                "loot.foodBoxSausageExperienced",
                "loot.foodBoxSausageVeteran",
                "loot.foodBoxSausageMaster",
                "loot.foodBoxBreadExperienced",
                "loot.foodBoxBreadVeteran",
                "loot.foodBoxBreadMaster",
                "loot.foodBoxCannedExperienced",
                "loot.foodBoxCannedVeteran",
                "loot.foodBoxCannedMaster",
                "loot.foodBoxMilkExperienced",
                "loot.foodBoxMilkVeteran",
                "loot.foodBoxMilkMaster",
                "loot.drinkBoxWaterExperienced",
                "loot.drinkBoxWaterVeteran",
                "loot.drinkBoxWaterMaster",
                "loot.drinkBoxBeerExperienced",
                "loot.drinkBoxBeerVeteran",
                "loot.drinkBoxBeerMaster",
                "loot.drinkBoxVodkaExperienced",
                "loot.drinkBoxVodkaVeteran",
                "loot.drinkBoxVodkaMaster",
                "loot.drinkBoxEnergyExperienced",
                "loot.drinkBoxEnergyVeteran",
                "loot.drinkBoxEnergyMaster"
            },
            _ => Array.Empty<string>()
        };

    private enum HitKind
    {
        Horizontal,
        Vertical,
        Knob,
        HumanJoint,
        HungerJoint,
        FatigueJoint,
        FatigueReloadJoint,
        DrinkDurationOverride,
        Toggle,
        Choice,
        RangeMin,
        RangeMax,
        RadarRadius,
        RadarArc,
        TacticalCooldown,
        TacticalSpread
    }

    private sealed record HitTarget(
        ParameterViewModel Parameter,
        Rect HitRect,
        Rect MapRect,
        HitKind Kind,
        double VisualMinimum,
        double VisualMaximum,
        bool Reverse);
}

public sealed class AggregateParameterSelectedEventArgs : EventArgs
{
    public AggregateParameterSelectedEventArgs(ParameterViewModel parameter, NpcLootCard? card = null)
    {
        Parameter = parameter;
        Card = card;
    }
    public ParameterViewModel Parameter { get; }
    // NPC LOOT board card whose gamer-facing text the panel should show.
    public NpcLootCard? Card { get; }
}
