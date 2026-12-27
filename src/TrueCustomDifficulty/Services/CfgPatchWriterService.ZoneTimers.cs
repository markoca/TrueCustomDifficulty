using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// EMISSION WARNING (world emission stage timing), TRADER RESTOCK (shared
// trade refresh conditions) and REPEATABLE QUEST COOLDOWN (RSQ SetTimer
// nodes). See ZoneTimersPolicy.
public sealed partial class CfgPatchWriterService
{
    private static int WriteZoneTimers(
        IReadOnlyDictionary<string, ParameterViewModel> modifiedById,
        IDictionary<string, PatchDocument> documents,
        ISet<string> writtenParameters)
    {
        var edits = 0;

        if (modifiedById.TryGetValue(ZoneTimersPolicy.EmissionWarningId, out var warning)
            && warning.IsValueModifiedFromReference())
        {
            var seconds = Math.Round(warning.CurrentNumber);
            if (!double.IsFinite(seconds)
                || seconds < ZoneTimersPolicy.MinWarningSeconds
                || seconds > ZoneTimersPolicy.MaxWarningSeconds
                || ZoneTimersPolicy.EmissionEnd(seconds) > ZoneTimersPolicy.EmissionWeatherSeconds)
                throw new InvalidDataException("Invalid emission warning time.");
            var shift = ZoneTimersPolicy.Shift(seconds);
            var document = GetDocument(documents, ZoneTimersPolicy.EmissionFile);
            foreach (var (node, stage, start, duration) in ZoneTimersPolicy.Stages)
            {
                if (stage == "BeforeTheStorm")
                {
                    document.AddAssignment(ZoneTimersPolicy.EmissionDefault, new[] { "Stages", node },
                        "PhaseDuration", Seconds(seconds));
                    edits++;
                }
                else if (stage != "ActivateQuest")
                {
                    // Everything after the warning moves with it; durations stay.
                    document.AddAssignment(ZoneTimersPolicy.EmissionDefault, new[] { "Stages", node },
                        "PhaseStartTime", Seconds(start + shift));
                    edits++;
                }
            }
            // NPCs leave cover after the emission, not in the middle of it.
            document.AddAssignment(ZoneTimersPolicy.EmissionDefault,
                new[] { "AIEvents", ZoneTimersPolicy.AiEndNode },
                "AIEventStartTime", Seconds(ZoneTimersPolicy.VanillaAiEndSeconds + shift));
            edits++;
            writtenParameters.Add(ZoneTimersPolicy.EmissionWarningId);
        }

        if (modifiedById.TryGetValue(ZoneTimersPolicy.TraderRestockId, out var restock)
            && restock.IsValueModifiedFromReference())
        {
            var hours = (int)Math.Round(restock.CurrentNumber);
            if (hours < 1 || hours > 72)
                throw new InvalidDataException("Invalid trader restock time.");
            var document = GetDocument(documents, ZoneTimersPolicy.RestockFile);
            document.AddAssignment(ZoneTimersPolicy.NamedTraderCondition, Array.Empty<string>(),
                "Hours", hours.ToString(CultureInfo.InvariantCulture));
            edits++;
            writtenParameters.Add(ZoneTimersPolicy.TraderRestockId);
        }

        // Stalker traders: own control (no longer derived from the hours).
        if (modifiedById.TryGetValue(ZoneTimersPolicy.StalkerRestockId, out var stalkers)
            && stalkers.IsValueModifiedFromReference())
        {
            var days = (int)Math.Round(stalkers.CurrentNumber);
            if (days < ZoneTimersPolicy.MinGenericRestockDays || days > ZoneTimersPolicy.MaxGenericRestockDays)
                throw new InvalidDataException("Invalid stalker trader restock time.");
            GetDocument(documents, ZoneTimersPolicy.RestockFile).AddAssignment(
                ZoneTimersPolicy.GenericTraderCondition, Array.Empty<string>(),
                "Days", days.ToString(CultureInfo.InvariantCulture));
            edits++;
            writtenParameters.Add(ZoneTimersPolicy.StalkerRestockId);
        }

        // REPEATABLE QUEST COOLDOWN: the 8 RSQ SetTimer nodes, one value.
        if (modifiedById.TryGetValue(ZoneTimersPolicy.RepeatableQuestCooldownId, out var cooldown)
            && cooldown.IsValueModifiedFromReference())
        {
            var hours = (int)Math.Round(cooldown.CurrentNumber);
            if (hours < ZoneTimersPolicy.MinQuestCooldownHours || hours > ZoneTimersPolicy.MaxQuestCooldownHours)
                throw new InvalidDataException("Invalid repeatable quest cooldown.");
            var document = GetDocument(documents, ZoneTimersPolicy.QuestNodeFile);
            foreach (var node in ZoneTimersPolicy.RepeatableQuestTimers)
            {
                document.AddAssignment(node, Array.Empty<string>(),
                    "InGameHours", hours.ToString(CultureInfo.InvariantCulture));
                edits++;
            }
            writtenParameters.Add(ZoneTimersPolicy.RepeatableQuestCooldownId);
        }

        return edits;
    }

    private static string Seconds(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
}
