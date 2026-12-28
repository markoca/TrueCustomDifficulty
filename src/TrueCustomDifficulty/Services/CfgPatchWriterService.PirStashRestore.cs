using System.IO;
using System.Reflection;
using System.Text.Json;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// Project Itemization Reborn's StashRework pack empties all 887 stash actors
/// (ItemGeneratorSettings -> PIR_StashEmpty), clears StashPrototypeSID and
/// turns 717 of them off, then fills a few through its clue quests. TCD is in
/// charge of stashes (user decision, 2026-12-28): when that pack is in ~mods,
/// every such actor is written back to its vanilla state (full
/// ItemGeneratorSettings, SpawnOnStart, StashPrototypeSID,
/// IsLootedOnDifficulties) and TCD's own stash edits are kept on top.
/// PIR's ClueVariablePrototypeSID is left as PIR set it, so its clue quests
/// still point at these stashes. Data: Data/pir-stash-restore.json, built by
/// tools/build_pir_stash_restore.py from the 2.1 dump and the decoded PAK.
/// </summary>
public sealed partial class CfgPatchWriterService
{
    private const string PirStashRestoreResource = "TrueCustomDifficulty.Data.pir-stash-restore.json";
    private const string BaseSpawnActorFile = "GameData/SpawnActorPrototypes.cfg";

    private static int WritePirStashRestore(string? modsFolder, IDictionary<string, PatchDocument> documents)
    {
        if (string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return 0;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(PirStashRestoreResource)
            ?? throw new InvalidDataException("Missing embedded resource: " + PirStashRestoreResource);
        using var json = JsonDocument.Parse(stream);
        var packages = json.RootElement.GetProperty("packages").EnumerateArray().Select(p => p.GetString()!).ToArray();
        var names = Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
            .Select(Path.GetFileName).ToArray();
        if (!packages.All(package =>
                names.Count(n => string.Equals(n, package, StringComparison.OrdinalIgnoreCase)) == 1))
            return 0;

        var document = GetDocument(documents, BaseSpawnActorFile);
        var edits = 0;
        foreach (var actor in json.RootElement.GetProperty("actors").EnumerateArray())
        {
            var sid = actor.GetProperty("sid").GetString()!;
            if (document.TryGetRoot(sid, out var existing) && existing.IsRemoval)
                continue; // TCD removed this actor on purpose.
            var root = document.GetOrAddNode(sid, Array.Empty<string>());
            foreach (var field in actor.GetProperty("fields").EnumerateArray())
            {
                var key = field[0].GetString()!;
                if (!root.HasAssignment(key))
                    root.SetAssignment(key, field[1].GetString()!);
            }
            PatchNode? tcdEdits = null;
            if (root.TryGetChild("ItemGeneratorSettings", out var current))
                tcdEdits = current;
            root.RemoveChild("ItemGeneratorSettings");
            var settings = root.GetOrAddChild("ItemGeneratorSettings", useBpatch: false);
            BuildModBranch(settings, actor.GetProperty("igs"));
            tcdEdits?.MergeEditsIntoFull(settings);
            edits++;
        }
        return edits;
    }
}
