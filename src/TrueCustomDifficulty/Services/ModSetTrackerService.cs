using System.IO;
using System.Text.Json;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// Remembers which supported mod PAKs were in ~mods at the last successful
/// build, and reports what changed since (2026-12-28). TCD's output depends
/// on those mods (MOD ITEMS, clone carry-over, PIR integration), so a mod
/// added or removed after building means the build is out of date.
/// Stored in the user's LocalAppData; nothing is written to ~mods.
/// </summary>
public sealed class ModSetTrackerService
{
    private const string FileName = "built-mods.json";
    private readonly string _path;

    public ModSetTrackerService()
        : this(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))
    {
    }

    public ModSetTrackerService(string localAppDataDirectory)
    {
        _path = string.IsNullOrWhiteSpace(localAppDataDirectory)
            ? string.Empty
            : Path.Combine(localAppDataDirectory, "TrueCustomDifficulty", FileName);
    }

    private sealed class Snapshot
    {
        public string ModsFolder { get; set; } = string.Empty;
        public List<string> Packages { get; set; } = new();
        // PAK sizes at build time (2026-12-28): a changed size means the mod
        // was updated, so TCD's stored data for it may be stale.
        public Dictionary<string, long> Sizes { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private static Dictionary<string, long> SizesOf(string modsFolder, IEnumerable<string> packages)
    {
        var wanted = packages.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var sizes = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        if (!Directory.Exists(modsFolder))
            return sizes;
        foreach (var path in Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories))
        {
            var name = Path.GetFileName(path);
            if (!wanted.Contains(name))
                continue;
            try
            {
                // .pak plus its IoStore container, when the mod has one.
                long size = new FileInfo(path).Length;
                var ucas = Path.ChangeExtension(path, ".ucas");
                if (File.Exists(ucas))
                    size += new FileInfo(ucas).Length;
                sizes[name] = size;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        return sizes;
    }

    public static IReadOnlyList<string> Scan(string modsFolder)
    {
        if (string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return Array.Empty<string>();
        var supported = CfgPatchWriterService.SupportedModPackages();
        var present = Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
            .Select(Path.GetFileName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return supported.Where(present.Contains).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public void Save(string modsFolder, IReadOnlyList<string> packages)
    {
        if (string.IsNullOrEmpty(_path))
            return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, JsonSerializer.Serialize(new Snapshot
            {
                ModsFolder = Path.GetFullPath(modsFolder),
                Packages = packages.ToList(),
                Sizes = SizesOf(modsFolder, packages)
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public void Clear()
    {
        try
        {
            if (!string.IsNullOrEmpty(_path) && File.Exists(_path))
                File.Delete(_path);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    /// <summary>Null when nothing changed or nothing was recorded.</summary>
    public (IReadOnlyList<string> Added, IReadOnlyList<string> Removed, IReadOnlyList<string> Updated)? Changes(string modsFolder)
    {
        if (string.IsNullOrEmpty(_path) || !File.Exists(_path)
            || string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return null;
        Snapshot? saved;
        try
        {
            saved = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(_path));
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return null;
        }
        if (saved is null || !string.Equals(Path.GetFullPath(saved.ModsFolder), Path.GetFullPath(modsFolder),
                StringComparison.OrdinalIgnoreCase))
            return null;
        var now = Scan(modsFolder);
        var before = saved.Packages.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var after = now.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var added = now.Where(p => !before.Contains(p)).ToArray();
        var removed = saved.Packages.Where(p => !after.Contains(p)).ToArray();
        var nowSizes = SizesOf(modsFolder, now);
        var updated = now.Where(p => saved.Sizes is not null && saved.Sizes.TryGetValue(p, out var before)
                                     && nowSizes.TryGetValue(p, out var size) && size != before)
            .ToArray();
        return added.Length == 0 && removed.Length == 0 && updated.Length == 0 ? null : (added, removed, updated);
    }
}
