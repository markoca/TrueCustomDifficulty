using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// HOLD BREATH (YOUR WEAPONS). Source: GameData/ObjHoldBreathParamsPrototypes.cfg
// DefaultHoldBreathParams (MaxStamina 100, Drain 25/s, Regen "12.5.f"/s,
// Cooldown 1 s) used by the player through [0] HoldBreathParamsSID, and the
// 18 post-breath IdleSway effects in EffectPrototypes.cfg used only by it.
// MaxStamina and the 100/75/50/25/10/0 release thresholds are never changed,
// so the authored penalty ladder keeps its meaning.
public sealed partial class CfgPatchWriterService
{
    public const string HoldBreathDurationId = "combat.holdBreathDuration";
    public const string HoldBreathRecoveryId = "combat.holdBreathRecovery";
    public const string HoldBreathAfterSwayId = "combat.holdBreathAfterSway";
    public static readonly string[] HoldBreathIds =
        { HoldBreathDurationId, HoldBreathRecoveryId, HoldBreathAfterSwayId };

    private const string HoldBreathFile = "GameData/ObjHoldBreathParamsPrototypes.cfg";
    private const string HoldBreathPrototype = "DefaultHoldBreathParams";
    private const double HoldBreathMaxStamina = 100.0;

    // Post-breath sway effects and their vanilla Duration (seconds).
    private static readonly (string Sid, double Duration)[] HoldBreathSwayEffects =
    {
        ("HoldBreathXModifierEffect75", 2.0), ("HoldBreathYModifierEffect75", 2.0), ("HoldBreathTimeModifierEffect75", 2.0),
        ("HoldBreathXModifierEffect50", 4.0), ("HoldBreathYModifierEffect50", 4.0), ("HoldBreathTimeModifierEffect50", 4.0),
        ("HoldBreathXModifierEffect50_5", 5.0), ("HoldBreathYModifierEffect50_5", 5.0), ("HoldBreathTimeModifierEffect50_5", 5.0),
        ("HoldBreathXModifierEffect50_6", 6.0), ("HoldBreathYModifierEffect50_6", 6.0), ("HoldBreathTimeModifierEffect50_6", 6.0),
        ("HoldBreathXModifierEffect25", 2.0), ("HoldBreathYModifierEffect25", 2.0), ("HoldBreathTimeModifierEffect25", 2.0),
        ("HoldBreathXModifierEffect25_2", 3.0), ("HoldBreathYModifierEffect25_2", 3.0), ("HoldBreathTimeModifierEffect25_2", 3.0)
    };

    private static string HoldBreathNumber(double value) =>
        Math.Round(value, 4).ToString("0.####", CultureInfo.InvariantCulture);

    private static int WriteHoldBreath(
        IReadOnlyDictionary<string, ParameterViewModel> modifiedById,
        IDictionary<string, PatchDocument> documents,
        ISet<string> writtenParameters)
    {
        var edits = 0;
        foreach (var (id, key) in new[]
                 {
                     (HoldBreathDurationId, "HoldBreathDrainPerSecond"),
                     (HoldBreathRecoveryId, "HoldBreathRegenPerSecond")
                 })
        {
            if (!modifiedById.TryGetValue(id, out var seconds))
                continue;
            if (seconds.CurrentNumber <= 0.0)
                throw new InvalidDataException(id + " must be a positive number of seconds.");
            GetDocument(documents, HoldBreathFile).AddAssignment(HoldBreathPrototype,
                Array.Empty<string>(), key, HoldBreathNumber(HoldBreathMaxStamina / seconds.CurrentNumber));
            writtenParameters.Add(id);
            edits++;
        }

        if (modifiedById.TryGetValue(HoldBreathAfterSwayId, out var sway))
        {
            if (sway.CurrentNumber <= 0.0)
                throw new InvalidDataException("Out-of-breath sway must stay above 0 (Duration 0 may mean unlimited).");
            var effects = GetDocument(documents, "GameData/EffectPrototypes.cfg");
            foreach (var (sid, duration) in HoldBreathSwayEffects)
            {
                effects.AddAssignment(sid, Array.Empty<string>(), "Duration",
                    HoldBreathNumber(duration * sway.CurrentNumber));
                edits++;
            }
            writtenParameters.Add(HoldBreathAfterSwayId);
        }
        return edits;
    }
}
