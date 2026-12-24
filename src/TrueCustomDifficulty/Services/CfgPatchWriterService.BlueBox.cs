using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// BLUE BOX SUPPLY REDUCTION (2026-12-21).
// BlueBox is only a container look (ItemContainerPrototypes: IntChest mesh,
// own open/close sound); its loot comes from the actor's location generator,
// which reaches an ordinary Cheap / Common_Var1 / Rare tier. The 50 BlueBox
// actors that TCD tier-redirects are routed to their own TCD_BlueBox_* copy of
// the tier template, written with Stash Supply Reduction x Blue Box reduction.
// Their 16 author-placed fixed leaves are reduced the same way. No generator
// is shared between a BlueBox and any other container (source-checked).
public sealed partial class CfgPatchWriterService
{
    internal const string BlueBoxSupplyReductionId = "loot.blueBoxSupplyReduction";
    private const string BlueBoxClonePrefix = "TCD_BlueBox_";

    // Set only while a TCD_BlueBox_* template is written (see BlueBoxTemplateValues).
    [ThreadStatic] private static double? s_blueBoxRemaining;

    private static double BlueBoxRemaining(IReadOnlyDictionary<string, ParameterViewModel> all)
        => GenericSupplyRemaining(all, BlueBoxSupplyReductionId);

    private static bool BlueBoxReductionActive(IReadOnlyDictionary<string, ParameterViewModel> all)
        => BlueBoxRemaining(all) < 1.0 - 0.0000001;

    internal static string BlueBoxCloneSid(string tierCloneSid)
    {
        if (!tierCloneSid.StartsWith("TCD_", StringComparison.Ordinal)
            || tierCloneSid.StartsWith(BlueBoxClonePrefix, StringComparison.Ordinal))
            throw new InvalidDataException("Not a TCD stash tier clone: " + tierCloneSid);
        return BlueBoxClonePrefix + tierCloneSid["TCD_".Length..];
    }

    private static readonly Lazy<IReadOnlyDictionary<string, string>> BlueBoxActors = new(() =>
    {
        var rows = ReadBlueBoxCsv("TrueCustomDifficulty.Data.bluebox-actor-manifest.csv", 2);
        var map = rows.ToDictionary(r => r[0], r => r[1], StringComparer.Ordinal);
        if (map.Count != 50 || map.Values.Count(t => t == "cheap") != 3
            || map.Values.Count(t => t == "medium") != 11 || map.Values.Count(t => t == "expensive") != 36)
            throw new InvalidDataException("BlueBox actor manifest drifted: expected 50 (3 cheap / 11 medium / 36 expensive).");
        return map;
    });

    private sealed record BlueBoxFixedItem(
        string Scope, string File, string Tier, string ActorSid, string GeneratorSid,
        string EntryNodePath, string ItemSid, string Chance, string Weight,
        string CategoryWeightTotal, int CategoryEntryCount);

    private static IReadOnlyList<BlueBoxFixedItem> LoadBlueBoxFixedItems()
    {
        var rows = ReadBlueBoxCsv("TrueCustomDifficulty.Data.bluebox-fixed-item-manifest.csv", 11)
            .Select(c => new BlueBoxFixedItem(c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], c[8], c[9],
                int.Parse(c[10], NumberStyles.Integer, CultureInfo.InvariantCulture)))
            .ToArray();
        if (rows.Length != 16
            || rows.Any(r => !BlueBoxActors.Value.ContainsKey(r.ActorSid)
                || !r.GeneratorSid.EndsWith("_" + r.ActorSid, StringComparison.Ordinal)
                || (r.Chance.Length == 0) == (r.Weight.Length == 0)))
            throw new InvalidDataException("BlueBox fixed-item manifest drifted: expected 16 exact Chance-or-Weight leaves.");
        return rows;
    }

    private static List<string[]> ReadBlueBoxCsv(string resource, int columns)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)
            ?? throw new InvalidDataException("Embedded BlueBox manifest was not found: " + resource);
        using var reader = new StreamReader(stream);
        reader.ReadLine();
        var rows = new List<string[]>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var c = line.Split(',');
            if (c.Length != columns)
                throw new InvalidDataException("Invalid BlueBox manifest row in " + resource);
            rows.Add(c);
        }
        return rows;
    }

    // Template override: the TCD_BlueBox_* copy keeps (1 - stash) x (1 - blue)
    // of the supply odds, through the SAME Chance / Empty rule as the tiers.
    private static IReadOnlyDictionary<string, double>? BlueBoxTemplateValues(
        IReadOnlyDictionary<string, ParameterViewModel> all)
    {
        if (s_blueBoxRemaining is not { } blue)
            return null;
        var combined = GenericSupplyRemaining(all, StashSupplyReductionId) * blue;
        return new Dictionary<string, double>(StringComparer.Ordinal)
        {
            [StashSupplyReductionId] = 1.0 - combined
        };
    }

    /// <summary>
    /// Writes the TCD_BlueBox_* copies of one tier's clone set. The tier's own
    /// template writer runs unchanged, with the extra reduction scoped to it.
    /// </summary>
    private static int WriteBlueBoxTierClones(
        IReadOnlyDictionary<string, ParameterViewModel> all,
        PatchDocument document,
        IEnumerable<string> tierCloneSids,
        string refUrl,
        string refKey,
        Func<PatchNode, int> writeTemplate)
    {
        var edits = 0;
        s_blueBoxRemaining = BlueBoxRemaining(all);
        try
        {
            foreach (var sid in tierCloneSids)
            {
                var blueSid = BlueBoxCloneSid(sid);
                var root = document.GetOrAddReferencedRoot(blueSid, refUrl, refKey);
                root.SetAssignment("SID", blueSid);
                edits++;
                edits += writeTemplate(root);
            }
        }
        finally
        {
            s_blueBoxRemaining = null;
        }
        return edits;
    }

    /// <summary>
    /// Redirect target for one audited tier row, or null when the row must not
    /// be written in this build (tier unchanged and not a BlueBox actor).
    /// </summary>
    private static string? TierRedirectTarget(
        string targetValue, string physicalContainerSid, bool tierChanged, bool blueBoxActive,
        IReadOnlyCollection<string> tierCloneSids)
    {
        var isBlue = blueBoxActive && BlueBoxActors.Value.ContainsKey(physicalContainerSid);
        if (!isBlue)
            return tierChanged ? targetValue : null;
        if (!tierCloneSids.Contains(targetValue))
            throw new InvalidDataException("BlueBox tier redirect targets an unknown clone: " + targetValue);
        return BlueBoxCloneSid(targetValue);
    }

    /// <summary>
    /// TCD clones declared {refurl=../X.cfg;refkey=&lt;root&gt;} read the ORIGINAL
    /// base-file definition of that root, so every BPatch TCD writes on the
    /// root in the same patch file is invisible to the clone's consumers.
    /// Observed in game 2026-12-21: the Boiler House blue box (repointed by
    /// World Attachment Shuffle to TCD_Attach_*_34) kept vanilla Rare content.
    /// Affected: 52 attachment clones (21 stash tier redirect rows, blue box
    /// redirects and fixed items) and Trader Sells copy-on-write clones (e.g.
    /// medic stock amounts). Every such BPatch subtree is copied into each
    /// inheriting TCD clone; the clone's own values win, source removals win.
    /// </summary>
    private static int PropagateEditsIntoInheritingClones(IDictionary<string, PatchDocument> documents)
    {
        var copied = 0;
        foreach (var document in documents.Values)
        {
            var roots = document.Roots.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
            foreach (var (sid, clone) in roots)
            {
                if (!sid.StartsWith("TCD_", StringComparison.Ordinal)
                    || string.IsNullOrWhiteSpace(clone.ReferenceKey)
                    || !roots.TryGetValue(clone.ReferenceKey, out var source)
                    || !source.UseBpatch || source.IsRemoval
                    || ReferenceEquals(source, clone))
                    continue;
                copied += source.CopyEditsInto(clone, sid);
            }
        }
        return copied;
    }

    /// <summary>
    /// Reduces the author-placed fixed items of redirected blue boxes. A slot
    /// owned by an enabled Weapon / Attachment Shuffle or Extra Stash Gear
    /// follows that feature and is skipped. Chance leaves are scaled; a Weight
    /// category gets one appended native Empty pick; 100% removes the leaf.
    /// </summary>
    // The fixed-item rows Blue Box reduction actually scales: applicable scope,
    // approved redirect, not a blueprint stash, not owned by an enabled shuffle
    // or Extra Stash Gear. Shared with WriteRegularStashDirectMedical, which
    // composes its medical tuning with this reduction on the same leaves.
    private static IEnumerable<BlueBoxFixedItem> BlueBoxReducedFixedRows(
        IReadOnlyDictionary<string, ParameterViewModel> all, bool hasDlc1)
    {
        bool On(string id) => all.TryGetValue(id, out var p) && p.IsToggle && p.CurrentBoolean;
        var owned = new HashSet<(string, string)>();
        if (On("loot.stashGearEnabled"))
            owned.UnionWith(LoadStashAuthoredWeaponRemovals().Select(x => (x.GeneratorSid, x.NodePath)));
        if (On("loot.worldWeaponShuffle"))
            owned.UnionWith(LoadWorldWeaponSlots().Select(x => (x.GeneratorSid, x.NodePath)));
        if (On("loot.worldAttachmentShuffle"))
            owned.UnionWith(LoadWorldAttachmentGeneratorSlots().Select(x => (x.GeneratorSid, x.EntryNodePath)));
        return LoadBlueBoxFixedItems().Where(row =>
            IsScopeApplicable(row.Scope, hasDlc1)
            && IsApprovedStashTierRedirect(row.File, row.GeneratorSid, row.ActorSid)
            // Blueprint stashes keep their authored fixed extras.
            && !BlueprintStashActors.Value.Contains(row.ActorSid)
            && !owned.Contains((row.GeneratorSid, row.EntryNodePath))).ToList();
    }

    private static int WriteBlueBoxFixedItems(
        IReadOnlyDictionary<string, ParameterViewModel> all,
        bool hasDlc1,
        IDictionary<string, PatchDocument> documents)
    {
        if (!BlueBoxReductionActive(all))
            return 0;
        var remaining = BlueBoxRemaining(all);

        var edits = 0;
        var weightCategories = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in BlueBoxReducedFixedRows(all, hasDlc1))
        {

            var path = row.EntryNodePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (path.Length != 4 || path[0] != "ItemGenerator" || path[2] != "PossibleItems")
                throw new InvalidDataException("Invalid BlueBox fixed-item node path: " + row.EntryNodePath);
            var document = GetDocument(documents, row.File);

            if (remaining <= 0.0)
            {
                document.AddRemovalNode(row.GeneratorSid, path[..^1], path[^1]);
                edits++;
                continue;
            }

            if (row.Chance.Length > 0)
            {
                document.AddAssignment(row.GeneratorSid, path, "Chance",
                    ReduceNativeChance(row.Chance, remaining));
                edits++;
                continue;
            }

            // Weight category: one Empty pick keeps `remaining` of its odds.
            if (!weightCategories.Add(row.GeneratorSid + "|" + path[1]))
                continue;
            var total = ParseNumber(row.CategoryWeightTotal);
            if (total <= 0.0)
                throw new InvalidDataException("BlueBox fixed Weight category has no weight: " + row.GeneratorSid);
            var emptyWeight = total * (1.0 - remaining) / remaining;
            var emptyPath = new[] { "ItemGenerator", path[1], "PossibleItems",
                $"[{row.CategoryEntryCount}]" };
            document.AddAssignment(row.GeneratorSid, emptyPath, "ItemPrototypeSID", "Empty");
            document.AddAssignment(row.GeneratorSid, emptyPath, "Weight",
                emptyWeight.ToString("0.####", CultureInfo.InvariantCulture));
            edits += 2;
        }
        return edits;
    }
}
