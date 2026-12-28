using System.IO;
using System.Reflection;
using System.Text.Json;

namespace TrueCustomDifficulty.Services;

public sealed partial class CfgPatchWriterService
{
    /// <summary>
    /// Every mod PAK name whose presence changes what TCD writes: audited
    /// MOD ITEMS mods, mods carried into TCD clones, and the PIR packs.
    /// Used to warn when ~mods changed after the last build (2026-12-28).
    /// </summary>
    public static IReadOnlyCollection<string> SupportedModPackages()
    {
        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var mod in AuditedLootMods)
            names.UnionWith(mod.Packages);
        foreach (var mod in LoadModGeneratorBranches())
            names.UnionWith(mod.Packages);
        foreach (var resource in new[] { PirPlanResource, PirStashRestoreResource })
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)
                ?? throw new InvalidDataException("Missing embedded resource: " + resource);
            using var json = JsonDocument.Parse(stream);
            if (json.RootElement.TryGetProperty("packs", out var packs))
                foreach (var p in packs.EnumerateArray())
                    names.Add(p.GetProperty("package").GetString()!);
            if (json.RootElement.TryGetProperty("packages", out var list))
                foreach (var p in list.EnumerateArray())
                    names.Add(p.GetString()!);
        }
        return names;
    }
}
