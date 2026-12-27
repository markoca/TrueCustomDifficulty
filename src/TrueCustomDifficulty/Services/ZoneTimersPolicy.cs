using System;
using System.Collections.Generic;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// ZONE WEATHER and TRADER RESTOCK source map (2.1 base dump,
/// docs/ZONE-WEATHER-AND-RESTOCK.md).
///
/// EMISSIONS / STORMS are direct edit points (DifficultyPrototypes.cfg
/// EnvironmentDifficulty.Weather_Emission_Weight / Weather_Storm_Weight per
/// difficulty). EMISSION WARNING and TRADER RESTOCK need coupled edits and
/// are written by CfgPatchWriterService.ZoneTimers.cs from the constants
/// below (audited against the dump by tools/audit_zone_timers.py).
/// </summary>
public static class ZoneTimersPolicy
{
    public const string EmissionFrequencyId = "environment.emissionFrequency";
    public const string StormFrequencyId = "environment.stormFrequency";
    public const string EmissionWarningId = "environment.emissionWarning";
    public const string TraderRestockId = "economy.traderRestockHours";
    public const string StalkerRestockId = "economy.stalkerRestockDays";
    public const string RepeatableQuestCooldownId = "economy.repeatableQuestCooldownHours";

    // RESTOCK TIMERS board: named traders (hours) + stalker traders (days)
    // + repeatable quest cooldown (hours, since 2026-12-27).
    public static IReadOnlyList<string> RestockIds { get; } =
        new[] { TraderRestockId, StalkerRestockId, RepeatableQuestCooldownId };

    public static IReadOnlyList<string> WeatherIds { get; } =
        new[] { EmissionFrequencyId, StormFrequencyId, EmissionWarningId };

    // ---- EMISSION WARNING ----------------------------------------------
    // EmissionPrototypes.cfg [0] (SID Default): the world emission (and the
    // EQ29 side quest). The story emissions [1]..[5] have their own Stages and
    // are never retimed. They inherit Default's AIEvents; the moved EmissionEnd
    // (80–130 s) still comes after every story emission is over (≤ 61 s).
    public const string EmissionFile = "GameData/EmissionPrototypes.cfg";
    public const string EmissionDefault = "[0]";
    public const double VanillaWarningSeconds = 60.0;
    public const double MinWarningSeconds = 10.0;
    public const double MaxWarningSeconds = 60.0;
    /// <summary>The Emission weather lasts 300 s; the stages must end inside it.</summary>
    public const double EmissionWeatherSeconds = 300.0;

    /// <summary>Latest story emission end (its own stages, never retimed).</summary>
    public const double LatestStoryEmissionEnd = 61.0;

    /// <summary>Stage node, vanilla start, vanilla duration (Default).</summary>
    public static IReadOnlyList<(string Node, string Stage, double Start, double Duration)> Stages { get; } = new[]
    {
        ("[0]", "BeforeTheStorm", 0.0, 60.0),
        ("[1]", "ActivateQuest", 0.0, 1.0),
        ("[2]", "ShockWave", 60.0, 10.0),
        ("[3]", "Active", 60.0, 60.0),
        ("[4]", "AfterTheStorm", 120.0, 20.0)
    };

    /// <summary>AIEvents [3] EmissionEnd: NPCs leave cover (vanilla 130 s).</summary>
    public const string AiEndNode = "[3]";
    public const double VanillaAiEndSeconds = 130.0;

    /// <summary>Seconds every stage after the warning moves by.</summary>
    public static double Shift(double warningSeconds) => warningSeconds - VanillaWarningSeconds;

    /// <summary>Last stage end at this warning (must stay ≤ 300 s).</summary>
    public static double EmissionEnd(double warningSeconds) => 140.0 + Shift(warningSeconds);

    /// <summary>
    /// Brief, gamer-facing frequency cues that fit INSIDE a 47-DIP dial.
    /// No second caption on EMISSION WARNING: it displays only a number
    /// and the native SECONDS unit, avoiding two overlapping lower lines.
    /// The weather weights are relative, not a fixed event countdown.
    /// </summary>
    public static string? KnobText(string id, double value, double reference)
    {
        const double eps = 0.0001;
        if (id is not (EmissionFrequencyId or StormFrequencyId))
            return null;
        return value <= eps ? "OFF"
            : Math.Abs(value - reference) < eps ? "NORMAL"
            : value < reference ? "LESS OFTEN" : "MORE OFTEN";
    }

    // ---- TRADER RESTOCK ------------------------------------------------
    // BoolProviderPrototypes.cfg: the only refresh conditions trade uses.
    // 84 named traders (base + DLC1) refresh on TradeRegenHoursPassed8; the
    // generic stalker traders (BasicTrader, TraderNPC, AllTraderNPC,
    // RC_TraderNPC) on TradeRegenDaysPassed7. Since 2026-12-22 the two have
    // separate controls: scaling 7 days by the hours ratio gave 28 days at 32 h.
    public const string RestockFile = "GameData/BoolProviderPrototypes.cfg";
    public const string NamedTraderCondition = "TradeRegenHoursPassed8";
    public const string GenericTraderCondition = "TradeRegenDaysPassed7";
    public const int VanillaRestockHours = 8;
    public const int VanillaGenericRestockDays = 7;
    public const int MinGenericRestockDays = 1;
    public const int MaxGenericRestockDays = 30;

    // ---- REPEATABLE QUEST COOLDOWN (2026-12-27) --------------------------
    // QuestNodePrototypes.cfg (base): each repeatable job giver has one
    // SetTimer node (InGameHours = 24) that resets its job after completion.
    // DLC1 has no RSQ timers.
    public const string QuestNodeFile = "GameData/QuestNodePrototypes.cfg";
    public const int VanillaQuestCooldownHours = 24;
    public const int MinQuestCooldownHours = 1;
    public const int MaxQuestCooldownHours = 48;
    public static IReadOnlyList<string> RepeatableQuestTimers { get; } = new[]
    {
        "RSQ01_SetTimer", "RSQ04_SetTimer", "RSQ05_SetTimer",
        "RSQ06_C00___SIDOROVICH_SetTimer", "RSQ07_C00_TSEMZAVOD_SetTimer",
        "RSQ08_C00_ROSTOK_SetTimer", "RSQ09_C00_MALAHIT_SetTimer", "RSQ10_C00_HARPY_SetTimer"
    };
}
