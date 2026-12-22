using System;
using System.Collections.Generic;
using System.Linq;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// ZONE SCARCITY CURVE (2026-12-22): one control that makes supplies scarcer as
/// the player's rank grows. The story raises that rank: Experienced at the end
/// of E02_MQ03, Veteran on leaving SIRCAA, Master after E08_MQ04 / E08_MQ05.
/// While it is on it replaces the flat controls in <see cref="OwnedParameterIds"/>:
/// they are greyed out, keep their saved values and write nothing.
/// </summary>
public static class ZoneScarcityPolicy
{
    public const string ParameterId = "loot.zoneScarcityCurve";
    public const string Family = "ZoneScarcityCurve";

    public static IReadOnlyList<string> Ranks { get; } =
        new[] { "Newbie", "Experienced", "Veteran", "Master" };
    public static IReadOnlyList<string> Levels { get; } =
        new[] { "Vanilla", "Hard", "Brutal", "Custom" };
    public const int CustomLevel = 3;

    /// <summary>Share of the vanilla amount that stays, per rank (N, E, V, M).</summary>
    public sealed record Curve(double[] BodyMeds, double[] BodySupplies, double[] Stashes, double[] Coupons);

    // Vanilla bodies carry about 6x more bandages and 3x more medkits from
    // Veteran on, so BodyMeds drops hardest there. Starting values: they need
    // play testing.
    private static readonly Curve[] Curves =
    {
        new(new[] { 1.0, 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 1.0, 1.0 },
            new[] { 1.0, 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 1.0, 1.0 }),
        new(new[] { 1.00, 0.80, 0.20, 0.15 }, new[] { 1.00, 0.85, 0.60, 0.50 },
            new[] { 0.90, 0.70, 0.50, 0.40 }, new[] { 1.00, 0.75, 0.55, 0.40 }),
        new(new[] { 0.80, 0.50, 0.12, 0.08 }, new[] { 0.85, 0.60, 0.40, 0.30 },
            new[] { 0.70, 0.50, 0.35, 0.25 }, new[] { 0.85, 0.55, 0.40, 0.28 })
    };

    public static int LevelIndex(double value)
        => double.IsFinite(value) ? (int)Math.Clamp(Math.Round(value), 0, Levels.Count - 1) : 0;

    /// <summary>Row keys of the 16 CUSTOM cells, in Curve order.</summary>
    public static IReadOnlyList<string> Rows { get; } =
        new[] { "bodyMeds", "bodySupplies", "stashes", "coupons" };

    public static string CellId(int row, int rank)
        => $"loot.zoneScarcity.{Rows[row]}.{Ranks[rank].ToLowerInvariant()}";

    public static IReadOnlyList<string> CellIds { get; } = Enumerable.Range(0, Rows.Count)
        .SelectMany(row => Enumerable.Range(0, Ranks.Count).Select(rank => CellId(row, rank))).ToArray();

    /// <summary>The level's curve; <paramref name="cell"/> reads a CUSTOM cell (0-1).</summary>
    public static Curve ForLevel(double value, Func<string, double> cell)
    {
        var level = LevelIndex(value);
        if (level != CustomLevel)
            return Curves[level];
        double[] Row(int row) => Enumerable.Range(0, Ranks.Count).Select(rank =>
        {
            var share = cell(CellId(row, rank));
            return double.IsFinite(share) ? Math.Clamp(share, 0.0, 1.0) : 1.0;
        }).ToArray();
        return new Curve(Row(0), Row(1), Row(2), Row(3));
    }

    public static double[] Values(Curve curve, int row) => row switch
    {
        0 => curve.BodyMeds,
        1 => curve.BodySupplies,
        2 => curve.Stashes,
        _ => curve.Coupons
    };

    // The flat supply and quest coupon controls the curve replaces.
    public static IReadOnlySet<string> OwnedParameterIds { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "economy.mainQuestReward", "economy.sideQuestReward",
        "loot.genericCorpseReduction", "loot.npcSmartLootEnabled", "loot.npcCorpseBonus",
        "loot.npcMedicalChance", "loot.npcWeaponAmmoSupply",
        "loot.genericStashReduction", "loot.blueBoxSupplyReduction",
        "loot.stashMixAmmo", "loot.stashMixMedical", "loot.stashMixFood",
        "loot.stashMixDrinks", "loot.stashMixGrenades", "loot.stashMixCoupons",
        "loot.cheapStashAmmoQuantity", "loot.mediumStashAmmoQuantity", "loot.expensiveStashAmmoQuantity",
        "loot.cheapStashGrenadeChance", "loot.cheapStashGrenadeQuantity",
        "loot.standardStashChanceScale", "loot.rareStashChanceScale",
        "loot.mediumStashMedicalChance", "loot.mediumStashDrinksChance", "loot.mediumStashCouponsChance",
        "loot.expensiveStashAmmoChance", "loot.expensiveStashMedicalChance", "loot.expensiveStashFoodChance",
        "loot.expensiveStashDrinksChance", "loot.expensiveStashGrenadesChance", "loot.expensiveStashMoneyChance",
        "loot.stashMedicalBandageBias", "loot.stashMedicalMedkitBias",
        "loot.stashMedicalArmyMedkitBias", "loot.stashMedicalAntiRadBias",
        "loot.stashMedicalBandageChanceScale", "loot.stashMedicalMedkitChanceScale",
        "loot.stashMedicalArmyMedkitChanceScale", "loot.stashMedicalAntiRadChanceScale",
        "loot.stashMedkitMinCount", "loot.stashMedkitMaxCount",
        "loot.stashArmyMedkitMinCount", "loot.stashArmyMedkitMaxCount",
        "loot.stashSmartLootEnabled", "loot.stashSmartStockedChance", "loot.stashSmartShortChance",
        "loot.stashSmartMeds", "loot.stashSmartAmmo", "loot.stashSmartFoodDrinks", "loot.stashSmartGrenades"
    };
}
