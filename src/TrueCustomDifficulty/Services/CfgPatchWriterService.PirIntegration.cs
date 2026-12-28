using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// Project Itemization Reborn under TCD's controls (user rule, 2026-12-28:
/// TCD is in charge, PIR adapts; what TCD removes stays removed).
///
/// Per installed PIR pack (its OC PAK in ~mods), from Data/pir-generator-plan.json
/// (tools/build_pir_generator_plan.py):
///  * Replaced vanilla entries: where PIR replaced a native ItemGenerator [n]
///    and TCD edits that [n], the vanilla [n] is written back in full with
///    TCD's edits merged on top, so TCD's values land on the shape they were
///    made for. Untouched [n] keep PIR's version.
///  * MOD ITEMS WORLD / CORPSE scale PIR's named branches on native roots
///    (box, GamePass stash, human/zombie/quest NPC and mutant loot): the
///    branch is rewritten in full with Chance x (1 - removal); a Weight-based
///    branch becomes Chance-based with the same expected count
///    (keep x w / sum w per leaf); 100% removes the branch. Trader branches
///    are not scaled. Faction patches (PIR_Items_Patches) always drop at any
///    CORPSE value (user decision): PIR's odds plus
///    bAllowSameCategoryGeneration = true. PIR branches are also
///    re-created in TCD full-template clones of their roots.
///  * WORLD also scales the PIR items PIR adds to native PackOfItems groups
///    (loose loot weights; 100% removes them) and takes PIR's misc pool off
///    that share of breakable crates (vanilla generators restored).
/// Actors or entries TCD removed are never re-created.
/// </summary>
public sealed partial class CfgPatchWriterService
{
    private const string PirPlanResource = "TrueCustomDifficulty.Data.pir-generator-plan.json";
    private const string PackOfItemsFile = "GameData/PackOfItemsGroupPrototypes.cfg";

    private static int WritePirIntegration(
        MainViewModel vm, string? modsFolder, IDictionary<string, PatchDocument> documents)
    {
        if (string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return 0;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(PirPlanResource)
            ?? throw new InvalidDataException("Missing embedded resource: " + PirPlanResource);
        using var json = JsonDocument.Parse(stream);
        var plan = json.RootElement;
        var names = Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
            .Select(Path.GetFileName).ToArray();
        var installed = plan.GetProperty("packs").EnumerateArray()
            .Where(p => names.Count(n => string.Equals(n, p.GetProperty("package").GetString(),
                StringComparison.OrdinalIgnoreCase)) == 1)
            .Select(p => p.GetProperty("key").GetString()!)
            .ToHashSet(StringComparer.Ordinal);
        if (installed.Count == 0)
            return 0;

        var worldKeep = 1.0 - (vm.WorldModItemsEnabled ? vm.WorldModItemsRemoval : 0.0);
        var corpseKeep = 1.0 - (vm.CorpseModItemsEnabled ? vm.CorpseModItemsRemoval : 0.0);
        var generators = GetDocument(documents, ModItemGeneratorFile);
        var edits = 0;

        // 1. Vanilla shape back under TCD's own edits.
        foreach (var r in plan.GetProperty("replaced").EnumerateArray())
        {
            if (!installed.Contains(r.GetProperty("pack").GetString()!)
                || r.GetProperty("vanilla").ValueKind == JsonValueKind.Null
                || !generators.TryGetRoot(r.GetProperty("root").GetString()!, out var root) || root.IsRemoval
                || !root.TryGetChild("ItemGenerator", out var gen) || gen.IsRemoval)
                continue;
            var index = r.GetProperty("index").GetString()!;
            if (!gen.TryGetChild(index, out var tcd) || tcd.IsRemoval || !tcd.UseBpatch)
                continue; // TCD did not touch it, removed it, or already writes it in full.
            gen.RemoveChild(index);
            var full = gen.GetOrAddChild(index, useBpatch: false);
            BuildModBranch(full, r.GetProperty("vanilla"));
            tcd.MergeEditsIntoFull(full);
            edits++;
        }

        // 2. MOD ITEMS WORLD / CORPSE on PIR branches.
        foreach (var b in plan.GetProperty("branches").EnumerateArray())
        {
            if (!installed.Contains(b.GetProperty("pack").GetString()!))
                continue;
            var domain = b.GetProperty("domain").GetString();
            var faction = domain == "faction";
            var keep = domain switch { "world" => worldKeep, "corpse" => corpseKeep, _ => 1.0 };
            if (keep >= 1.0 && !faction)
                continue;
            var rootSid = b.GetProperty("root").GetString()!;
            if (generators.TryGetRoot(rootSid, out var existing) && existing.IsRemoval)
                continue;
            var gen = generators.GetOrAddNode(rootSid, new[] { "ItemGenerator" });
            if (gen.IsRemoval)
                continue;
            var name = b.GetProperty("branch").GetString()!;
            gen.RemoveChild(name);
            var branch = gen.GetOrAddChild(name, useBpatch: false);
            if (faction)
                BuildFactionPatchBranch(branch, b.GetProperty("node"));
            else if (keep <= 0.0)
                branch.SetRemoval();
            else
                BuildScaledPirBranch(branch, b.GetProperty("node"), keep);
            edits++;
        }

        // 2b. PIR branches inside TCD full-template clones of their roots:
        // stash production clones (StashCloneSources) and TCD_<root> clones
        // such as the NPC consumables redirects. Scaled like the native root.
        {
            var pirBranches = plan.GetProperty("branches").EnumerateArray()
                .Where(b => installed.Contains(b.GetProperty("pack").GetString()!)
                            && b.GetProperty("domain").GetString() is "world" or "corpse" or "faction")
                .ToArray();
            var bySource = pirBranches.ToLookup(b => b.GetProperty("root").GetString()!, StringComparer.Ordinal);
            var clones = StashCloneSources
                .Concat(bySource.Select(g => ("TCD_" + g.Key, new[] { g.Key })))
                .ToArray();
            foreach (var (clone, sources) in clones)
            {
                if (!generators.TryGetRoot(clone, out var cloneRoot) || cloneRoot.IsRemoval
                    || !string.Equals(cloneRoot.ReferenceKey, "[0]", StringComparison.Ordinal)
                    || !cloneRoot.TryGetChild("ItemGenerator", out var gen) || gen.IsRemoval)
                    continue;
                foreach (var b in sources.SelectMany(src => bySource[src]))
                {
                    var name = b.GetProperty("branch").GetString()!;
                    var keep = b.GetProperty("domain").GetString() switch
                    {
                        "world" => worldKeep,
                        "corpse" => corpseKeep,
                        _ => 1.0 // faction patches always drop
                    };
                    if (keep <= 0.0 || gen.HasChild(name))
                        continue;
                    var branch = gen.GetOrAddChild(name, useBpatch: false);
                    if (b.GetProperty("domain").GetString() == "faction")
                        BuildFactionPatchBranch(branch, b.GetProperty("node"));
                    else if (keep >= 1.0)
                        BuildModBranch(branch, b.GetProperty("node"));
                    else
                        BuildScaledPirBranch(branch, b.GetProperty("node"), keep);
                    edits++;
                }
            }
        }

        // 3. Loose loot: every native PackOfItems list PIR extends is written
        // in full (PIR's list, vanilla leaves as they are, PIR leaves scaled,
        // 100% drops them). No index is assumed, so a vanilla leaf can never be
        // hit by mistake; after a PIR update the stored list is the old one
        // until tools/build_pir_generator_plan.py is re-run (startup warns).
        if (worldKeep < 1.0 && installed.Contains("ItemGenerators"))
        {
            var packs = GetDocument(documents, PackOfItemsFile);
            foreach (var list in plan.GetProperty("packLists").EnumerateArray())
            {
                var group = list.GetProperty("group").GetString()!;
                if (packs.TryGetRoot(group, out var g) && g.IsRemoval)
                    continue;
                var entry = packs.GetOrAddNode(group, new[] { "PackOfItemsSettings", list.GetProperty("diff").GetString()! });
                if (entry.IsRemoval)
                    continue;
                entry.RemoveChild("Items");
                var items = entry.GetOrAddChild("Items", useBpatch: false);
                var next = 0;
                foreach (var leaf in list.GetProperty("items").EnumerateArray())
                {
                    var node = leaf[1];
                    var fields = node.GetProperty("a").EnumerateArray()
                        .ToDictionary(x => x[0].GetString()!, x => x[1].GetString()!, StringComparer.Ordinal);
                    var pir = fields.TryGetValue("ItemPrototypeSID", out var sid)
                              && sid.StartsWith("PIR_", StringComparison.Ordinal);
                    if (pir && worldKeep <= 0.0)
                        continue;
                    var target = items.GetOrAddChild($"[{next++}]", useBpatch: false);
                    BuildModBranch(target, node);
                    if (pir)
                        target.SetAssignment("Weight", FormatPirOdds(
                            (fields.TryGetValue("Weight", out var w) ? ParsePirNumber(w) : 1.0) * worldKeep));
                }
                edits++;
            }
        }

        // 4. Breakable misc crates: PIR pool off a stable share of crates.
        if (worldKeep < 1.0 && installed.Contains("StashRework"))
        {
            var crates = plan.GetProperty("miscCrates").EnumerateArray().ToArray();
            var take = (int)Math.Round(crates.Length * (1.0 - worldKeep), MidpointRounding.AwayFromZero);
            var spawn = GetDocument(documents, BaseSpawnActorFile);
            foreach (var crate in crates
                         .OrderBy(c => Convert.ToHexString(SHA256.HashData(
                             Encoding.UTF8.GetBytes("TCD-PIR-misc:" + c.GetProperty("sid").GetString()))),
                             StringComparer.Ordinal)
                         .Take(take))
            {
                var sid = crate.GetProperty("sid").GetString()!;
                if (spawn.TryGetRoot(sid, out var existing) && existing.IsRemoval)
                    continue;
                var root = spawn.GetOrAddNode(sid, Array.Empty<string>());
                root.TryGetChild("ItemGeneratorSettings", out var tcd);
                root.RemoveChild("ItemGeneratorSettings");
                var settings = root.GetOrAddChild("ItemGeneratorSettings", useBpatch: false);
                if (crate.GetProperty("vanilla").ValueKind != JsonValueKind.Null)
                    BuildModBranch(settings, crate.GetProperty("vanilla"));
                tcd?.MergeEditsIntoFull(settings);
                edits++;
            }
        }
        return edits;
    }

    // Faction patches always drop (user decision, 2026-12-28): PIR's own odds
    // (Chance 1.0, or one pick from a Weight list), and allowed next to any
    // other drop of the same category (Junk), so another Junk item on the same
    // corpse cannot block it.
    private static void BuildFactionPatchBranch(PatchNode node, JsonElement source)
    {
        BuildModBranch(node, source);
        node.SetAssignment("bAllowSameCategoryGeneration", "true");
    }

    // Full copy of a PIR branch with its odds scaled by keep (0 < keep < 1).
    private static void BuildScaledPirBranch(PatchNode node, JsonElement source, double keep)
    {
        foreach (var pair in source.GetProperty("a").EnumerateArray())
            node.SetAssignment(pair[0].GetString()!, pair[1].GetString()!);
        foreach (var pair in source.GetProperty("c").EnumerateArray())
        {
            var name = pair[0].GetString()!;
            var child = node.GetOrAddChild(name, useBpatch: false);
            if (name != "PossibleItems")
            {
                BuildModBranch(child, pair[1]);
                continue;
            }
            var leaves = pair[1].GetProperty("c").EnumerateArray().ToArray();
            var fields = leaves.Select(l => l[1].GetProperty("a").EnumerateArray()
                    .ToDictionary(a => a[0].GetString()!, a => a[1].GetString()!, StringComparer.Ordinal))
                .ToArray();
            var chanceBased = fields.Any(f => f.ContainsKey("Chance"));
            var weightSum = fields.Sum(f => f.TryGetValue("Weight", out var w) ? ParsePirNumber(w) : 1.0);
            for (var i = 0; i < leaves.Length; i++)
            {
                var leaf = child.GetOrAddChild(leaves[i][0].GetString()!, useBpatch: false);
                foreach (var (key, value) in fields[i])
                    if (key != "Weight" || chanceBased)
                        leaf.SetAssignment(key, value);
                foreach (var sub in leaves[i][1].GetProperty("c").EnumerateArray())
                    BuildModBranch(leaf.GetOrAddChild(sub[0].GetString()!, useBpatch: false), sub[1]);
                var chance = chanceBased
                    ? (fields[i].TryGetValue("Chance", out var c) ? ParsePirNumber(c) : 1.0) * keep
                    : keep * (fields[i].TryGetValue("Weight", out var w) ? ParsePirNumber(w) : 1.0) / weightSum;
                leaf.SetAssignment("Chance", FormatPirOdds(chance));
            }
        }
    }

    private static double ParsePirNumber(string value) =>
        double.Parse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);

    private static string FormatPirOdds(double value) =>
        Math.Max(0.0, value).ToString("0.######", CultureInfo.InvariantCulture);
}
