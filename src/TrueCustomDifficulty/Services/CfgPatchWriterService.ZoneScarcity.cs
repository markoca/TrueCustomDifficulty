using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using TrueCustomDifficulty.Models;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// ZONE SCARCITY CURVE: runs the audited supply writers once per player rank
// with that rank's factors and merges the four results. A TCD generator that
// differs between ranks becomes four "<sid>_Rank<X>" clones behind a
// dispatcher with the original TCD SID, so every existing redirect still works
// (vanilla uses the same rank-gated SubItemGenerator in GeneralNPC_Duty_Armor).
public sealed partial class CfgPatchWriterService
{
    private const string ZoneScarcityStoryResource =
        "TrueCustomDifficulty.Data.zone-scarcity-story-manifest.csv";
    private const string StashPrototypesFile = "GameData/StashPrototypes.cfg";

    /// <summary>
    /// Replaces every control the curve owns by its untouched vanilla state, so
    /// a greyed-out saved value can never reach the CFG output.
    /// </summary>
    private static ZoneScarcityPolicy.Curve? TakeOverZoneScarcity(
        string difficulty,
        Dictionary<string, ParameterViewModel> modified,
        Dictionary<string, ParameterViewModel> all)
    {
        if (!modified.TryGetValue(ZoneScarcityPolicy.ParameterId, out var level)
            || ZoneScarcityPolicy.LevelIndex(level.CurrentNumber) == 0)
            return null;
        foreach (var id in ZoneScarcityPolicy.OwnedParameterIds)
        {
            modified.Remove(id);
            if (all.TryGetValue(id, out var saved))
                all[id] = new ParameterViewModel(saved.Definition, difficulty);
        }
        return ZoneScarcityPolicy.ForLevel(level.CurrentNumber, id => all[id].CurrentNumber);
    }

    private static int WriteZoneScarcity(
        ZoneScarcityPolicy.Curve? curve,
        CfgWriterBaseline baseline,
        string difficulty,
        string difficultySid,
        IReadOnlyDictionary<string, ParameterViewModel> modified,
        IReadOnlyDictionary<string, ParameterViewModel> all,
        bool hasDlc1,
        IDictionary<string, PatchDocument> documents,
        ISet<string> written)
    {
        if (curve is null)
            return 0;
        written.Add(ZoneScarcityPolicy.ParameterId);
        written.UnionWith(ZoneScarcityPolicy.CellIds.Where(modified.ContainsKey));
        // CUSTOM with every cell at 100% is vanilla: nothing to write.
        if (Enumerable.Range(0, ZoneScarcityPolicy.Rows.Count)
            .All(row => ZoneScarcityPolicy.Values(curve, row).All(share => share >= 1.0)))
            return 0;

        var vanillaItems = NpcConsumableItemViewModel.SourceItems
            .Select(source => new NpcConsumableItemViewModel(source)).ToList();
        var vanillaPresence = new StashPresenceViewModel().Values;
        var runs = new List<Dictionary<string, PatchDocument>>();
        for (var rank = 0; rank < ZoneScarcityPolicy.Ranks.Count; rank++)
        {
            var rankAll = all.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
            var rankModified = modified.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
            void Set(string id, double value)
            {
                var parameter = new ParameterViewModel(all[id].Definition, difficulty);
                parameter.SnapCurrentNumberToMarker(value);
                rankAll[id] = parameter;
                // Every rank must emit the same structure, also at 100%.
                rankModified[id] = parameter;
            }
            Set(StashSupplyReductionId, 1.0 - curve.Stashes[rank]);

            var run = new Dictionary<string, PatchDocument>(StringComparer.OrdinalIgnoreCase);
            var ignored = new HashSet<string>(StringComparer.Ordinal);
            // 0% for one rank must keep the package link that other ranks still
            // use, so its spawn chances are written as 0 instead of removing it.
            Set(NpcSupplyReductionId, 1.0 - Math.Max(curve.BodySupplies[rank], 0.0000001));
            WriteNpcBonusSupplyReduction(baseline, rankModified, rankAll, difficultySid, 1.0, run, ignored);
            Set(NpcSupplyReductionId, 1.0 - curve.BodySupplies[rank]);
            WriteNpcMedicalLootProduction(baseline, rankModified, rankAll, vanillaItems, hasDlc1, run, ignored,
                medicalRemaining: curve.BodyMeds[rank]);
            s_stashPresence = vanillaPresence;
            try
            {
                WriteCheapStashProduction(baseline, rankModified, rankAll, hasDlc1, run, ignored);
                WriteMediumStashAmmoProduction(baseline, rankModified, rankAll, hasDlc1, run, ignored);
                WriteExpensiveStashProduction(baseline, rankModified, rankAll, difficultySid, hasDlc1, run, ignored);
            }
            finally
            {
                s_stashPresence = null;
            }
            WriteWorldStashSmartLoot(rankModified, rankAll, hasDlc1, run, ignored);
            WriteDlcCheapNoFreshStashes(baseline, rankModified, rankAll, vanillaPresence, hasDlc1, run, ignored);
            runs.Add(run);
        }

        var edits = MergeRankRuns(runs, documents);
        edits += WriteZoneScarcityStory(curve, all, hasDlc1, documents);
        return edits;
    }

    private static int MergeRankRuns(
        IReadOnlyList<Dictionary<string, PatchDocument>> runs,
        IDictionary<string, PatchDocument> documents)
    {
        static string Text(PatchNode node)
        {
            var sb = new StringBuilder();
            node.Render(sb, 0);
            return sb.ToString();
        }

        var edits = 0;
        foreach (var file in runs.SelectMany(run => run.Keys).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var target = GetDocument(documents, file);
            var perRank = runs.Select(run => run.TryGetValue(file, out var document)
                ? document.Roots.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal)
                : new Dictionary<string, PatchNode>(StringComparer.Ordinal)).ToArray();
            foreach (var sid in perRank.SelectMany(roots => roots.Keys)
                .Distinct(StringComparer.Ordinal).ToArray())
            {
                // A rank that keeps 100% may emit nothing: vanilla for that rank.
                var nodes = perRank.Select(roots => roots.GetValueOrDefault(sid)).ToArray();
                var present = nodes.OfType<PatchNode>().ToArray();
                var first = present[0];
                var smartLoot = file.Equals(StashPrototypesFile, StringComparison.OrdinalIgnoreCase);
                if (present.Length == nodes.Length && present.All(node => Text(node) == Text(first)))
                {
                    var same = first.ReferenceKey.Length > 0
                        ? target.GetOrAddReferencedRoot(sid, first.ReferenceUrl, first.ReferenceKey)
                        : target.GetOrAddNode(sid, Array.Empty<string>());
                    edits += first.CopyEditsInto(same, sid);
                    continue;
                }
                if (!sid.StartsWith("TCD_", StringComparison.Ordinal))
                {
                    // Game roots only hold links to TCD generators. A rank left
                    // at 100% may need fewer links, but never different ones.
                    var link = target.GetOrAddNode(sid, Array.Empty<string>());
                    foreach (var node in present)
                    {
                        if (present.Any(other => node.ConflictsWith(other)))
                            throw new InvalidDataException("Zone Scarcity cannot split a game root by rank: " + sid);
                        edits += node.CopyEditsInto(link, sid);
                    }
                    continue;
                }

                if (smartLoot)
                {
                    // SmartLoot already has one ItemGenerators entry per rank.
                    var root = target.GetOrAddReferencedRoot(sid, first.ReferenceUrl, first.ReferenceKey);
                    root.SetAssignment("SID", sid);
                    edits++;
                    for (var rank = 0; rank < nodes.Length; rank++)
                    {
                        if (nodes[rank] is not { } smart
                            || !smart.TryGetChild("ItemGenerators", out var generators)
                            || !generators.TryGetChild($"[{rank}]", out var entry))
                            continue;
                        edits += entry.CopyEditsInto(root.GetOrAddChild("ItemGenerators", generators.UseBpatch)
                            .GetOrAddChild($"[{rank}]", entry.UseBpatch), sid);
                    }
                    continue;
                }

                // An untouched CheapNoFresh pool emits no clone: that rank links
                // the original game generator.
                if (present.Length != nodes.Length && sid != TcdCheapNoFreshSid)
                    throw new InvalidDataException("Zone Scarcity ranks disagree on " + sid);
                var dispatcher = target.GetOrAddReferencedRoot(sid, "../ItemGeneratorPrototypes.cfg", "[0]");
                dispatcher.SetAssignment("SID", sid);
                edits++;
                var list = dispatcher.GetOrAddChild("ItemGenerator", useBpatch: false);
                for (var rank = 0; rank < nodes.Length; rank++)
                {
                    var name = ZoneScarcityPolicy.Ranks[rank];
                    var cloneSid = nodes[rank] is null ? CheapNoFreshSid : sid + "_Rank" + name;
                    if (nodes[rank] is { } source)
                    {
                        var clone = target.GetOrAddReferencedRoot(cloneSid,
                            source.ReferenceUrl, source.ReferenceKey);
                        clone.SetAssignment("SID", cloneSid);
                        edits += 1 + source.CopyEditsInto(clone, cloneSid);
                    }

                    var branch = list.GetOrAddChild($"[{rank}]", useBpatch: false);
                    branch.SetAssignment("Category", "EItemGenerationCategory::SubItemGenerator");
                    branch.SetAssignment("PlayerRank", "ERank::" + name);
                    var item = branch.GetOrAddChild("PossibleItems", useBpatch: false)
                        .GetOrAddChild("[0]", useBpatch: false);
                    item.SetAssignment("ItemGeneratorPrototypeSID", cloneSid);
                    item.SetAssignment("Chance", "1");
                    edits += 4;
                }
            }
        }
        return edits;
    }

    // Quest coupons and hand-placed blue box items have no rank field in the
    // game, so they use the rank the story gives at that point.
    private static int WriteZoneScarcityStory(
        ZoneScarcityPolicy.Curve curve,
        IReadOnlyDictionary<string, ParameterViewModel> all,
        bool hasDlc1,
        IDictionary<string, PatchDocument> documents)
    {
        var rows = ReadStashCsv(ZoneScarcityStoryResource, 7);
        if (rows.Count(x => x[0] == "money") != 292 || rows.Count(x => x[0] == "bluebox") != 12
            || rows.Any(x => x[4] is not ("0" or "1" or "2" or "3"))
            || rows.Select(x => (x[0], x[2], x[3])).Distinct().Count() != rows.Count)
            throw new InvalidDataException("Zone Scarcity story inventory drifted.");

        var edits = 0;
        foreach (var row in rows.Where(x => x[0] == "money" && IsScopeApplicable(x[1], hasDlc1)))
        {
            var remaining = curve.Coupons[row[4][0] - '0'];
            foreach (var (key, raw) in new[] { ("MinCount", row[5]), ("MaxCount", row[6]) })
            {
                var value = Math.Round(int.Parse(raw, CultureInfo.InvariantCulture) * remaining / 10.0,
                    MidpointRounding.AwayFromZero) * 10.0;
                var text = value.ToString("0", CultureInfo.InvariantCulture);
                if (remaining >= 1.0 || text == raw)
                    continue;
                GetDocument(documents, row[2]).AddAssignment(row[3], new[] { "MoneyGenerator" }, key, text);
                edits++;
            }
        }
        var boxes = rows.Where(x => x[0] == "bluebox")
            .ToDictionary(x => x[3], x => curve.Stashes[x[4][0] - '0'], StringComparer.Ordinal);
        return edits + WriteBlueBoxFixedItems(all, hasDlc1, documents, actor => boxes[actor]);
    }
}
