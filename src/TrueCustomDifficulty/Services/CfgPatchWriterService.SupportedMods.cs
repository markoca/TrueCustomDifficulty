using System.IO;
using System.Reflection;
using System.Text.Json;

namespace TrueCustomDifficulty.Services;

/// <summary>One mod TCD supports, the exact PAK set it needs and what TCD does with it.</summary>
public sealed record SupportedMod(string Name, string Use, IReadOnlyList<string> Packages);

/// <summary>Detection result for one supported mod in a ~mods folder.</summary>
public sealed record SupportedModStatus(SupportedMod Mod, IReadOnlyList<string> Missing)
{
    public bool Found => Missing.Count == 0;
    public bool Partial => Missing.Count > 0 && Missing.Count < Mod.Packages.Count;
    public string State => Found ? "FOUND" : Partial ? "INCOMPLETE" : "NOT FOUND";
}

public sealed partial class CfgPatchWriterService
{
    // Player-facing names and what TCD does when the mod is present.
    private static readonly (string Key, string Name, string Use)[] SupportedModLabels =
    {
        ("ZoneWatch", "ZoneWatch", "MOD ITEMS, TCD stash and trader copies"),
        ("PointOfNoReturn-BackpacksPack", "PNR Backpacks Pack", "MOD ITEMS, TCD stash and trader copies"),
        ("PointOfNoReturn-RepairSystem", "PNR Repair System", "MOD ITEMS, TCD stash and trader copies"),
        ("PointOfNoReturn-ArGogglesPack", "PNR AR Goggles Pack", "MOD ITEMS, TCD stash and trader copies"),
        ("PointOfNoReturn-KnivesPack", "PNR Knives Pack", "MOD ITEMS, TCD stash and trader copies"),
        ("PointOfNoReturn-SleepingBags", "PNR Sleeping Bags", "Trader copies"),
        ("PIR:ItemGenerators", "PIR Item Generators", "MOD ITEMS, loose loot, trader copies"),
        ("PIR:FactionPatches", "PIR Faction Patches", "Faction patches always drop"),
        ("PIR:Detectors", "PIR Detectors", "Trader copies"),
        ("PIR:StashRework", "PIR Stash Rework", "Stashes under TCD, misc crates"),
    };

    /// <summary>
    /// Every mod whose presence changes what TCD writes, with its exact PAK
    /// set (union of the audited MOD ITEMS mods, mod-generator-branches.json,
    /// pir-generator-plan.json and pir-stash-restore.json), 2026-12-28.
    /// </summary>
    public static IReadOnlyList<SupportedMod> SupportedMods()
    {
        var packages = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        void Add(string key, IEnumerable<string> names)
        {
            if (!packages.TryGetValue(key, out var set))
                packages[key] = set = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            set.UnionWith(names);
        }
        foreach (var mod in AuditedLootMods)
            Add(mod.Name, mod.Packages);
        foreach (var mod in LoadModGeneratorBranches())
            Add(mod.Name, mod.Packages);
        using (var plan = OpenJson(PirPlanResource))
            foreach (var p in plan.RootElement.GetProperty("packs").EnumerateArray())
                Add("PIR:" + p.GetProperty("key").GetString(), new[] { p.GetProperty("package").GetString()! });
        using (var stash = OpenJson(PirStashRestoreResource))
            Add("PIR:StashRework", stash.RootElement.GetProperty("packages").EnumerateArray().Select(p => p.GetString()!));

        var result = new List<SupportedMod>();
        foreach (var (key, name, use) in SupportedModLabels)
            if (packages.Remove(key, out var set))
                result.Add(new SupportedMod(name, use, set.ToArray()));
        // A mod added to the data without a label still shows up.
        foreach (var (key, set) in packages.OrderBy(p => p.Key, StringComparer.Ordinal))
            result.Add(new SupportedMod(key, "Supported", set.ToArray()));
        return result;
    }

    public static IReadOnlyCollection<string> SupportedModPackages() =>
        SupportedMods().SelectMany(m => m.Packages).ToHashSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>Which supported mods have their full PAK set in the folder.</summary>
    public static IReadOnlyList<SupportedModStatus> DetectSupportedMods(string? modsFolder)
    {
        var present = !string.IsNullOrWhiteSpace(modsFolder) && Directory.Exists(modsFolder)
            ? Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
                .Select(Path.GetFileName).ToArray()
            : Array.Empty<string?>();
        return SupportedMods().Select(mod => new SupportedModStatus(mod,
                mod.Packages.Where(p => present.Count(n => string.Equals(n, p, StringComparison.OrdinalIgnoreCase)) != 1)
                    .ToArray()))
            .ToArray();
    }

    private static JsonDocument OpenJson(string resource)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)
            ?? throw new InvalidDataException("Missing embedded resource: " + resource);
        return JsonDocument.Parse(stream);
    }
}
