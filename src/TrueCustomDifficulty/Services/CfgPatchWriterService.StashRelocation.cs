using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// ALL STASHES relocation for Attachment Shuffle and Blueprint Shuffle.
//
// Original Spots (parent toggle only): items are shuffled between their own
// audited vanilla slots. All Stashes (dependent toggle): every audited item
// instance leaves its vanilla slot and is linked into ONE random ordinary
// stash of the same scope and the same native stash level (ERank of the
// ItemGeneratorSettings branch). Origins with no single native rank (loose
// pickups, multi-rank actors) use the dominant stash rank of their map region.
// Manifests: tools/build_stash_relocation_manifests.py (pinned to the 2.1 dump).
public sealed partial class CfgPatchWriterService
{
    public const string AttachmentAllStashesId = "loot.worldAttachmentShuffleAllStashes";
    public const string BlueprintAllStashesId = "loot.blueprintShuffleAllStashes";

    private const string RelocationDestinationResource =
        "TrueCustomDifficulty.Data.stash-relocation-destinations.csv";
    private const string AttachmentRelocationResource =
        "TrueCustomDifficulty.Data.attachment-relocation-manifest.csv";
    private const string BlueprintRelocationResource =
        "TrueCustomDifficulty.Data.blueprint-relocation-manifest.csv";

    private sealed record StashRelocationDestination(
        string Scope, string File, string ActorSid, string Rank,
        string SettingIndex, int GeneratorCount, string Region);

    private sealed record AttachmentRelocation(
        string Kind, string Scope, string ActorSid, string CloneSid, string EntryNodePath,
        string ItemSid, string Category, string EntryMode, string Chance, string Level);

    private sealed record BlueprintRelocation(
        string GeneratorSid, string ItemSid, string OriginActorSid,
        string OriginLinkPaths, string Level);

    private static bool IsRelocationEnabled(
        IReadOnlyDictionary<string, ParameterViewModel> allById,
        string id, ISet<string> writtenParameters)
    {
        if (!allById.TryGetValue(id, out var toggle) || !toggle.IsToggle)
            throw new InvalidDataException($"Missing toggle parameter {id}.");
        writtenParameters.Add(id);
        return toggle.CurrentBoolean;
    }

    private static IReadOnlyList<StashRelocationDestination> LoadStashRelocationDestinations()
    {
        var rows = ReadStashCsv(RelocationDestinationResource, 7);
        var result = rows.Select(r => new StashRelocationDestination(
            r[0], r[1], r[2], r[3], r[4],
            int.Parse(r[5], NumberStyles.Integer, CultureInfo.InvariantCulture), r[6])).ToList();
        if (result.Count != 820
            || result.Count(x => x.Scope == "base") != 712
            || result.Count(x => x.Scope == "dlc1") != 108
            || result.Select(x => x.ActorSid).Distinct(StringComparer.Ordinal).Count() != result.Count
            || result.Any(x => x.Rank is not ("N" or "E" or "V" or "M")
                || x.GeneratorCount < 1
                || x.SettingIndex != "[0]"
                || x.File != (x.Scope == "base" ? BaseProtectedActorFile : DlcSmartLootActorFile)))
            throw new InvalidDataException("Stash relocation destination roster drifted.");
        return result;
    }

    private static IReadOnlyList<AttachmentRelocation> LoadAttachmentRelocations()
    {
        var rows = ReadStashCsv(AttachmentRelocationResource, 13);
        var result = rows.Select(r => new AttachmentRelocation(
            r[0], r[1], r[2], r[3], r[4], r[5], r[6], r[7], r[8], r[11])).ToList();
        if (result.Count != 67
            || result.Count(x => x.Kind == "generator") != 60
            || result.Count(x => x.Kind == "direct") != 7
            || result.Any(x => x.Level is not ("N" or "E" or "V" or "M")
                || x.EntryMode is not ("chance" or "weight" or "direct")))
            throw new InvalidDataException("Attachment relocation manifest drifted.");
        return result;
    }

    private static IReadOnlyList<BlueprintRelocation> LoadBlueprintRelocations()
    {
        var rows = ReadStashCsv(BlueprintRelocationResource, 6);
        var result = rows.Select(r => new BlueprintRelocation(r[0], r[1], r[2], r[3], r[4])).ToList();
        if (result.Count != 77
            || result.Select(x => x.GeneratorSid).Distinct(StringComparer.Ordinal).Count() != 77
            || result.Any(x => x.Level is not ("N" or "E" or "V" or "M")
                || string.IsNullOrEmpty(x.OriginLinkPaths)))
            throw new InvalidDataException("Blueprint relocation manifest drifted.");
        return result;
    }

    // Shared per build: one relocated item per destination stash at most,
    // across Attachment and Blueprint relocation.
    private sealed class StashRelocationPlanner
    {
        private readonly Dictionary<(string Scope, string Rank), List<StashRelocationDestination>> _free;
        private readonly Random _rng = new(RandomNumberGenerator.GetInt32(int.MaxValue));

        // Standalone "<ActorSID> : removenode" files (moved direct pickups).
        // They live outside the BPatch documents, so the final staged-file
        // accounting must add them explicitly.
        public int RemovalFiles { get; set; }

        public StashRelocationPlanner()
        {
            _free = LoadStashRelocationDestinations()
                .GroupBy(x => (x.Scope, x.Rank))
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public StashRelocationDestination Take(string scope, string rank)
        {
            if (!_free.TryGetValue((scope, rank), out var list) || list.Count == 0)
            {
                // DLC1 stashes are all Newbie-ranked; any other exhausted level
                // falls back to the nearest level of the same scope.
                var order = "NEVM";
                var at = order.IndexOf(rank, StringComparison.Ordinal);
                var fallback = Enumerable.Range(1, 3)
                    .SelectMany(d => new[] { at - d, at + d })
                    .Where(i => i >= 0 && i < 4)
                    .Select(i => order[i].ToString())
                    .FirstOrDefault(r => _free.TryGetValue((scope, r), out var l) && l.Count > 0)
                    ?? throw new InvalidDataException($"No free relocation stash for {scope}/{rank}.");
                list = _free[(scope, fallback)];
            }
            var index = _rng.Next(list.Count);
            var chosen = list[index];
            list.RemoveAt(index);
            return chosen;
        }

        public void Shuffle<T>(IList<T> items)
        {
            for (var i = items.Count - 1; i > 0; i--)
            {
                var j = _rng.Next(i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }
    }

    // Appends one generator link after the authored list. Extra Stash Gear owns
    // index [GeneratorCount] on the same branch, so relocation takes the next
    // free index (written after Extra Gear in the writer order).
    private static void AppendRelocationLink(
        IDictionary<string, PatchDocument> documents,
        StashRelocationDestination destination, string generatorSid)
    {
        var parent = GetDocument(documents, destination.File).GetOrAddNode(
            destination.ActorSid,
            new[] { "ItemGeneratorSettings", destination.SettingIndex, "ItemGenerators" });
        var index = destination.GeneratorCount;
        while (parent.HasChild($"[{index}]"))
            index++;
        parent.GetOrAddChild($"[{index}]", useBpatch: false)
            .SetAssignment("PrototypeSID", generatorSid);
    }

    private static string RelocatedAttachmentSid(int ordinal, string itemSid) =>
        $"TCD_AttachMove_{ordinal:00}_{itemSid}";

    // Attachments, ALL STASHES: neutralises every audited origin and links the
    // (already category/tier-shuffled) item into a same-level ordinary stash.
    private static int WriteAttachmentRelocation(
        IReadOnlyDictionary<string, string> assignments,
        IReadOnlyList<WorldAttachmentGeneratorSlot> generator,
        IReadOnlyList<WorldAttachmentDirectSlot> direct,
        bool hasDlc1, string outputRoot,
        IDictionary<string, PatchDocument> documents,
        StashRelocationPlanner planner)
    {
        var plan = LoadAttachmentRelocations()
            .Where(x => IsScopeApplicable(x.Scope, hasDlc1))
            .ToList();
        if (plan.Count != generator.Count + direct.Count)
            throw new InvalidDataException("Attachment relocation manifest does not match the shuffle surface.");

        var generatorDocument = GetDocument(documents, "GameData/ItemGeneratorPrototypes.cfg");
        var edits = 0;
        var moves = new List<(AttachmentRelocation Origin, string Item)>();

        // Generator origins: the TCD clone keeps its redirect, but its audited
        // entry yields nothing (Chance 0, or native Empty in a weighted list).
        foreach (var cloneGroup in generator.GroupBy(x => x.CloneSid, StringComparer.Ordinal))
        {
            var first = cloneGroup.First();
            var cloneRoot = generatorDocument.GetOrAddReferencedRoot(
                first.CloneSid, "../ItemGeneratorPrototypes.cfg", first.GeneratorSid);
            cloneRoot.SetAssignment("SID", first.CloneSid);
            edits++;

            foreach (var row in cloneGroup)
            {
                var origin = plan.Single(x => x.Kind == "generator"
                    && x.CloneSid == row.CloneSid && x.EntryNodePath == row.EntryNodePath);
                var key = "generator|" + row.ActorScope + "|" + row.ActorSid + "|" + row.CloneSid + "|" + row.EntryNodePath;
                var path = row.EntryNodePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (origin.EntryMode == "weight")
                    generatorDocument.AddAssignment(row.CloneSid, path, "ItemPrototypeSID", "Empty");
                else
                    generatorDocument.AddAssignment(row.CloneSid, path, "Chance", "0");
                edits++;
                moves.Add((origin, assignments[key]));
            }

            var actorDocument = GetDocument(documents, first.ActorFile);
            foreach (var redirectPath in first.RedirectNodePaths.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                actorDocument.AddAssignment(first.ActorSid,
                    redirectPath.Split('/', StringSplitOptions.RemoveEmptyEntries),
                    "PrototypeSID", first.CloneSid);
                edits++;
            }
        }

        // Direct world pickups: removed exactly like the audited loose-loot removals.
        foreach (var row in direct)
        {
            var origin = plan.Single(x => x.Kind == "direct" && x.ActorSid == row.ActorSid);
            var path = GetSpawnActorRemovalOutputPath(outputRoot, row.SourceFile, row.LevelName, row.ActorSid);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path,
                "// Generated by True Custom Difficulty." + Environment.NewLine +
                "// Attachment Shuffle / All Stashes: pickup moved into a stash: " + row.ItemSid + Environment.NewLine +
                row.ActorSid + " : removenode" + Environment.NewLine,
                new UTF8Encoding(false));
            planner.RemovalFiles++;
            edits++;
            moves.Add((origin, assignments["direct|" + row.Scope + "|" + row.ActorSid]));
        }

        planner.Shuffle(moves);
        for (var i = 0; i < moves.Count; i++)
        {
            var (origin, item) = moves[i];
            var destination = planner.Take(origin.Scope, origin.Level);
            var sid = RelocatedAttachmentSid(i, item);
            var root = generatorDocument.GetOrAddReferencedRoot(sid, "../ItemGeneratorPrototypes.cfg", "[0]");
            root.SetAssignment("SID", sid);
            var category = root.GetOrAddChild("ItemGenerator", useBpatch: false)
                .GetOrAddChild("[0]", useBpatch: false);
            category.SetAssignment("Category", "EItemGenerationCategory::Attach");
            var entry = category.GetOrAddChild("PossibleItems", useBpatch: false)
                .GetOrAddChild("[0]", useBpatch: false);
            entry.SetAssignment("ItemPrototypeSID", item);
            entry.SetAssignment("Chance", origin.Chance);
            AppendRelocationLink(documents, destination, sid);
            edits += 2;
        }

        return edits;
    }

    // Blueprints, ALL STASHES: every blueprint keeps its own vanilla
    // Stash_Blueprint_* generator (no cross-level item swap) and that generator
    // is linked into a same-level ordinary stash. The origin link points at a
    // private clone whose single entry has Chance 0.
    private static int WriteBlueprintRelocation(
        IReadOnlyList<BlueprintShuffleSlot> slots,
        IDictionary<string, PatchDocument> documents,
        StashRelocationPlanner planner)
    {
        var plan = LoadBlueprintRelocations().ToDictionary(x => x.GeneratorSid, StringComparer.Ordinal);
        if (slots.Count != plan.Count || slots.Any(x => !plan.ContainsKey(x.GeneratorSid)
                || plan[x.GeneratorSid].ItemSid != x.ItemSid))
            throw new InvalidDataException("Blueprint relocation manifest does not match the shuffle manifest.");

        var generatorDocument = GetDocument(documents, "GameData/ItemGeneratorPrototypes.cfg");
        var actorDocument = GetDocument(documents, BaseProtectedActorFile);
        var order = slots.ToList();
        planner.Shuffle(order);
        var edits = 0;
        foreach (var slot in order)
        {
            var origin = plan[slot.GeneratorSid];
            var emptySid = "TCD_BlueprintMoved_" + slot.ItemSid;
            var clone = generatorDocument.GetOrAddReferencedRoot(
                emptySid, "../ItemGeneratorPrototypes.cfg", slot.GeneratorSid);
            clone.SetAssignment("SID", emptySid);
            generatorDocument.AddAssignment(emptySid,
                slot.NodePath.Split('/', StringSplitOptions.RemoveEmptyEntries), "Chance", "0");
            edits += 2;

            foreach (var link in origin.OriginLinkPaths.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                actorDocument.AddAssignment(origin.OriginActorSid,
                    link.Split('/', StringSplitOptions.RemoveEmptyEntries), "PrototypeSID", emptySid);
                edits++;
            }

            AppendRelocationLink(documents, planner.Take("base", origin.Level), slot.GeneratorSid);
            edits++;
        }
        return edits;
    }
}
