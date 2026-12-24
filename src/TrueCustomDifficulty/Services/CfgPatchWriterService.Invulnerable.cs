using System;
using System.Collections.Generic;
using System.IO;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

public sealed partial class CfgPatchWriterService
{
    public const string InvulnerableId = "health.invulnerable";
    public const string InvulnerableHitPoints = "9999";

    // INVULNERABLE: the same two fields as MAX HP, overwritten with 9999.
    // Runs after the generic edit-point loop, so a stored MAX HP value is
    // replaced (not merged) while ON and is written normally again when OFF.
    private static int WriteInvulnerable(
        IReadOnlyDictionary<string, ParameterViewModel> modifiedById,
        IReadOnlyDictionary<string, ParameterViewModel> allById,
        IDictionary<string, PatchDocument> documents,
        ISet<string> writtenParameters)
    {
        if (!modifiedById.ContainsKey(InvulnerableId))
            return 0;
        if (!allById.TryGetValue(InvulnerableId, out var toggle) || !toggle.IsToggle)
            throw new InvalidDataException("Missing INVULNERABLE checkbox.");
        writtenParameters.Add(InvulnerableId);
        if (!toggle.CurrentBoolean)
            return 0;

        GetDocument(documents, "GameData/ObjPrototypes.cfg").AddAssignment(
            "Player", new[] { "VitalParams" }, "MaxHP", InvulnerableHitPoints);
        GetDocument(documents, "GameData/EffectPrototypes.cfg").AddAssignment(
            "HealthMechanics", new[] { "MechanicsEffect", "ConditionEffects", "FullHP" },
            "ConditionValue", InvulnerableHitPoints);
        return 2;
    }
}
