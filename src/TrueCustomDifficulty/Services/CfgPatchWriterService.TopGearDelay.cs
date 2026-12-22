using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// DELAY TOP GEAR (2026-12-22): gear above the tier of its region or story act
// is swapped for the same kind of gear from the allowed tier. Every edit is one
// row of a manifest built from and checked against the 2.1 dump
// (tools/build_top_gear_delay_manifest.py). Uniques and quest triggers stay.
public sealed partial class CfgPatchWriterService
{
    public const string TopGearDelayId = "loot.topGearDelay";
    private const string TopGearDelayResource =
        "TrueCustomDifficulty.Data.top-gear-delay-manifest.csv";

    private static int WriteTopGearDelay(
        IReadOnlyDictionary<string, ParameterViewModel> modifiedById,
        IReadOnlyDictionary<string, ParameterViewModel> allById,
        bool hasDlc1,
        IDictionary<string, PatchDocument> documents,
        ISet<string> writtenParameters)
    {
        if (!modifiedById.ContainsKey(TopGearDelayId))
            return 0;
        if (!allById.TryGetValue(TopGearDelayId, out var toggle) || !toggle.IsToggle)
            throw new InvalidDataException("Missing Delay Top Gear checkbox.");
        writtenParameters.Add(TopGearDelayId);
        if (!toggle.CurrentBoolean)
            return 0;

        var rows = ReadStashCsv(TopGearDelayResource, 10);
        if (rows.Count != 47
            || rows.Select(x => x[0]).Distinct(StringComparer.Ordinal).Count() != 23
            || rows.Select(x => (x[3], x[4], x[5], x[6])).Distinct().Count() != rows.Count)
            throw new InvalidDataException("Delay Top Gear source inventory drifted.");

        bool On(string id) => allById.TryGetValue(id, out var p) && p.IsToggle && p.CurrentBoolean;
        // These features already decide what lies in the same stash slot.
        var weaponSlotTaken = On("loot.worldWeaponShuffle") || On("loot.stashGearEnabled");
        var attachmentSlotTaken = On("loot.worldAttachmentShuffle");

        var edits = 0;
        foreach (var row in rows)
        {
            var skip = row[1] switch
            {
                "" => false,
                "weapon" => weaponSlotTaken,
                "attachment" => attachmentSlotTaken,
                _ => throw new InvalidDataException("Unknown Delay Top Gear slot owner: " + row[1])
            };
            if (skip || !IsScopeApplicable(row[2], hasDlc1))
                continue;
            var document = GetDocument(documents, row[3]);
            var path = row[5].Split('/', StringSplitOptions.RemoveEmptyEntries);
            switch (row[9])
            {
                case "set":
                    document.AddAssignment(row[4], path, row[6], row[8]);
                    break;
                case "removeNode":
                    document.AddRemovalNode(row[4], path, row[6]);
                    break;
                default:
                    throw new InvalidDataException("Unknown Delay Top Gear operation: " + row[9]);
            }
            edits++;
        }
        return edits;
    }
}
