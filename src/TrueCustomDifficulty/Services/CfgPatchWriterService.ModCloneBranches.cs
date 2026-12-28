using System.IO;
using System.Reflection;
using System.Text.Json;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// TCD clones that inherit a native generator by refkey (Trader Sells
/// TCD_TS_*, NPC and other ref clones) get the vanilla generator, not the
/// branches a mod adds to it with {bpatch}. A redirected trader (or other
/// user of the clone) would lose those mod items. For every supported mod
/// whose complete PAK set is in ~mods, each such clone gets the mod's exact
/// branch from Data/mod-generator-branches.json (built from the decoded mod
/// CFGs by tools/build_mod_generator_branches.py), 2026-12-28.
///
/// MOD ITEMS WORLD / CORPSE stay in charge of their own branches: a branch
/// that control removed from the native root is not re-created, and a scaled
/// Chance on the native root is applied to the re-created branch too. Trader
/// branches have no MOD ITEMS control and keep the mod's own odds.
/// Stash production clones (full templates) keep their own carry-over in
/// CarryModBranchesIntoStashClones. Native generators are never edited here.
/// </summary>
public sealed partial class CfgPatchWriterService
{
    private const string ModGeneratorBranchesResource = "TrueCustomDifficulty.Data.mod-generator-branches.json";

    private sealed record ModGeneratorBranch(string Root, string Branch, JsonElement Node);

    private sealed record ModGeneratorBranchMod(string Name, string[] Packages, ModGeneratorBranch[] Branches);

    private static ModGeneratorBranchMod[] LoadModGeneratorBranches()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ModGeneratorBranchesResource)
            ?? throw new InvalidDataException("Missing embedded resource: " + ModGeneratorBranchesResource);
        using var json = JsonDocument.Parse(stream);
        return json.RootElement.GetProperty("mods").EnumerateArray().Select(mod => new ModGeneratorBranchMod(
                mod.GetProperty("name").GetString()!,
                mod.GetProperty("packages").EnumerateArray().Select(p => p.GetString()!).ToArray(),
                mod.GetProperty("branches").EnumerateArray().Select(b => new ModGeneratorBranch(
                    b.GetProperty("root").GetString()!,
                    b.GetProperty("branch").GetString()!,
                    b.GetProperty("node").Clone())).ToArray()))
            .ToArray();
    }

    private static int WriteModBranchesIntoRefClones(
        string? modsFolder, IDictionary<string, PatchDocument> documents)
    {
        if (string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return 0;
        var packageNames = Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
            .Select(Path.GetFileName)
            .ToArray();
        var installed = LoadModGeneratorBranches().Where(mod => mod.Packages.All(package =>
                packageNames.Count(name => string.Equals(name, package, StringComparison.OrdinalIgnoreCase)) == 1))
            .ToArray();
        var branches = installed.SelectMany(mod => mod.Branches).Concat(LoadInstalledPirBranches(packageNames)).ToArray();
        if (branches.Length == 0)
            return 0;
        var byRoot = branches.ToLookup(b => b.Root, StringComparer.Ordinal);
        var stashClones = StashCloneSources.Select(c => c.Clone).ToHashSet(StringComparer.Ordinal);
        var edits = 0;
        foreach (var (file, document) in documents)
        {
            if (!file.EndsWith("ItemGeneratorPrototypes.cfg", StringComparison.OrdinalIgnoreCase))
                continue;
            foreach (var (sid, clone) in document.Roots.ToArray())
            {
                if (!sid.StartsWith("TCD_", StringComparison.Ordinal) || stashClones.Contains(sid)
                    || clone.IsRemoval || string.IsNullOrWhiteSpace(clone.ReferenceKey)
                    || !byRoot.Contains(clone.ReferenceKey))
                    continue;
                // The native root's own TCD edits (MOD ITEMS WORLD / CORPSE).
                PatchNode? nativeGenerator = null;
                foreach (var doc in documents.Values)
                    if (doc.TryGetRoot(clone.ReferenceKey, out var native) && !ReferenceEquals(native, clone)
                        && native.TryGetChild("ItemGenerator", out var generator))
                        nativeGenerator = generator;
                var itemGenerator = clone.GetOrAddChild("ItemGenerator", useBpatch: true);
                if (itemGenerator.IsRemoval)
                    continue;
                foreach (var template in byRoot[clone.ReferenceKey])
                {
                    if (itemGenerator.HasChild(template.Branch))
                        continue;
                    PatchNode? nativeBranch = null;
                    if (nativeGenerator is not null && nativeGenerator.TryGetChild(template.Branch, out var nb))
                    {
                        if (nb.IsRemoval)
                            continue;
                        nativeBranch = nb;
                    }
                    var branch = itemGenerator.GetOrAddChild(template.Branch, useBpatch: false);
                    if (nativeBranch is not null && !nativeBranch.UseBpatch)
                        nativeBranch.MergeEditsIntoFull(branch); // rewritten in full (PIR scaling)
                    else
                    {
                        BuildModBranch(branch, template.Node);
                        nativeBranch?.OverlayAssignmentsInto(branch);
                    }
                    edits++;
                }
            }
        }
        return edits;
    }

    private static void BuildModBranch(PatchNode node, JsonElement source)
    {
        foreach (var pair in source.GetProperty("a").EnumerateArray())
            node.SetAssignment(pair[0].GetString()!, pair[1].GetString()!);
        foreach (var pair in source.GetProperty("c").EnumerateArray())
            BuildModBranch(node.GetOrAddChild(pair[0].GetString()!, useBpatch: false), pair[1]);
    }

    // PIR named branches of the installed PIR packs (all domains), for the
    // same carry-over into TCD ref clones (Trader Sells, NPC clones).
    private static IEnumerable<ModGeneratorBranch> LoadInstalledPirBranches(string?[] packageNames)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(PirPlanResource)
            ?? throw new InvalidDataException("Missing embedded resource: " + PirPlanResource);
        using var json = JsonDocument.Parse(stream);
        var installed = json.RootElement.GetProperty("packs").EnumerateArray()
            .Where(p => packageNames.Count(n => string.Equals(n, p.GetProperty("package").GetString(),
                StringComparison.OrdinalIgnoreCase)) == 1)
            .Select(p => p.GetProperty("key").GetString()!)
            .ToHashSet(StringComparer.Ordinal);
        if (installed.Count == 0)
            return Array.Empty<ModGeneratorBranch>();
        return json.RootElement.GetProperty("branches").EnumerateArray()
            .Where(b => installed.Contains(b.GetProperty("pack").GetString()!))
            .Select(b => new ModGeneratorBranch(b.GetProperty("root").GetString()!,
                b.GetProperty("branch").GetString()!, b.GetProperty("node").Clone()))
            .ToArray();
    }
}
