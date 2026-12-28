using System.IO;
using System.Reflection;
using System.Text.Json;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// PIR follow-ups (2026-12-28, user decisions):
///  * Trader stock: PIR's replaced trader / medic / bartender ItemGenerator [n]
///    are copied into the Trader Sells clones of those roots wherever the
///    clone has no own [n] (TCD's edits keep their vanilla base).
///  * The four traders PIR gives a second generator ([*] append in
///    TradePrototypes): when TCD redirects that trader, the appended entry is
///    removed and its PIR branches go into TCD's clone, so all stock goes
///    through Trader Sells once.
///  * A stash is filled once: every stash generator PIR's clue quests fill
///    from (GiveCache) moves its spawn actors to a TCD clone and is emptied
///    after clone propagation, so the clue no longer adds a second roll.
///    Generators also used by vanilla quests or other generators (the three
///    shared GamePass_Stash_ItemGenerator_*) cannot be emptied.
/// </summary>
public sealed partial class CfgPatchWriterService
{
    private static HashSet<string> InstalledPirPacks(string? modsFolder, JsonElement plan)
    {
        if (string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return new HashSet<string>(StringComparer.Ordinal);
        var names = Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
            .Select(Path.GetFileName).ToArray();
        return plan.GetProperty("packs").EnumerateArray()
            .Where(p => names.Count(n => string.Equals(n, p.GetProperty("package").GetString(),
                StringComparison.OrdinalIgnoreCase)) == 1)
            .Select(p => p.GetProperty("key").GetString()!)
            .ToHashSet(StringComparer.Ordinal);
    }

    // Before ref-clone carry and clone propagation.
    private static int WritePirTradersAndCacheRedirects(
        string? modsFolder, bool hasDlc1, IDictionary<string, PatchDocument> documents, ISet<string> emptyLater)
    {
        using var json = OpenJson(PirPlanResource);
        var plan = json.RootElement;
        var installed = InstalledPirPacks(modsFolder, plan);
        if (installed.Count == 0)
            return 0;
        var generators = GetDocument(documents, ModItemGeneratorFile);
        var edits = 0;

        // 1. PIR trader [n] into Trader Sells clones.
        var traderReplaced = plan.GetProperty("replaced").EnumerateArray()
            .Where(r => r.GetProperty("trader").GetBoolean() && installed.Contains(r.GetProperty("pack").GetString()!))
            .ToLookup(r => r.GetProperty("root").GetString()!, StringComparer.Ordinal);
        foreach (var (sid, clone) in generators.Roots.ToArray())
        {
            if (!sid.StartsWith("TCD_TS_", StringComparison.Ordinal) || clone.IsRemoval
                || !traderReplaced.Contains(clone.ReferenceKey))
                continue;
            var gen = clone.GetOrAddChild("ItemGenerator", useBpatch: true);
            if (gen.IsRemoval)
                continue;
            foreach (var r in traderReplaced[clone.ReferenceKey])
            {
                var index = r.GetProperty("index").GetString()!;
                if (gen.HasChild(index))
                    continue; // TCD edits this entry: vanilla base under TCD.
                BuildModBranch(gen.GetOrAddChild(index, useBpatch: false), r.GetProperty("pir"));
                edits++;
            }
        }

        // 2. PIR's appended trade generator folded into TCD's clone.
        if (installed.Contains("ItemGenerators") && documents.TryGetValue("GameData/TradePrototypes.cfg", out var trades))
        {
            foreach (var a in plan.GetProperty("appendedTrade").EnumerateArray())
            {
                var trade = a.GetProperty("trade").GetString()!;
                if (!trades.TryGetRoot(trade, out var root) || root.IsRemoval
                    || !root.TryGetChild("TradeGenerators", out var tg)
                    || !tg.TryGetChild("[0]", out var first)
                    || !first.HasAssignment("ItemGeneratorPrototypeSID"))
                    continue; // TCD does not redirect this trader: PIR keeps its setup.
                var cloneSid = first.GetAssignment("ItemGeneratorPrototypeSID");
                if (cloneSid is null || !generators.TryGetRoot(cloneSid, out var clone) || clone.IsRemoval)
                    continue;
                trades.AddRemovalNode(trade, new[] { "TradeGenerators" }, a.GetProperty("index").GetString()!);
                var gen = clone.GetOrAddChild("ItemGenerator", useBpatch: true);
                foreach (var b in a.GetProperty("branches").EnumerateArray())
                {
                    var name = b.GetProperty("branch").GetString()!;
                    if (!gen.HasChild(name))
                        BuildModBranch(gen.GetOrAddChild(name, useBpatch: false), b.GetProperty("node"));
                }
                edits++;
            }
        }

        // 3. Clue-quest stash generators: spawn actors to TCD clones.
        if (installed.Contains("StashRework"))
        {
            foreach (var g in plan.GetProperty("giveCache").EnumerateArray())
            {
                var generator = g.GetProperty("generator").GetString()!;
                if (generators.TryGetRoot(generator, out var native) && native.IsRemoval)
                    continue;
                var clone = "TCD_PIRC_" + generator;
                var used = false;
                foreach (var u in g.GetProperty("users").EnumerateArray())
                {
                    var scope = u[0].GetString();
                    if (scope == "dlc1" && !hasDlc1)
                        continue;
                    var file = scope == "dlc1" ? "DLCGameData/DLC1/SpawnActorPrototypes.cfg" : BaseSpawnActorFile;
                    var actor = u[1].GetString()!;
                    var spawn = GetDocument(documents, file);
                    if (spawn.TryGetRoot(actor, out var actorRoot) && actorRoot.IsRemoval)
                        continue;
                    var slot = spawn.GetOrAddNode(actor,
                        new[] { "ItemGeneratorSettings", u[2].GetString()!, "ItemGenerators", u[3].GetString()! });
                    var current = slot.GetAssignment("PrototypeSID");
                    if (current is not null && !string.Equals(current, generator, StringComparison.Ordinal))
                        continue; // TCD already points this slot elsewhere.
                    slot.SetAssignment("PrototypeSID", clone);
                    used = true;
                    edits++;
                }
                generators.GetOrAddReferencedRoot(clone, "../ItemGeneratorPrototypes.cfg", generator);
                emptyLater.Add(generator);
                if (!used)
                    edits++; // the clone still exists for TCD edits propagated later
            }
        }
        return edits;
    }

    // After clone propagation: the GiveCache generators yield nothing.
    private static int EmptyPirCacheGenerators(IDictionary<string, PatchDocument> documents, ISet<string> generators)
    {
        if (generators.Count == 0)
            return 0;
        var document = GetDocument(documents, ModItemGeneratorFile);
        foreach (var generator in generators)
        {
            var root = document.GetOrAddNode(generator, Array.Empty<string>());
            root.RemoveChild("ItemGenerator");
            root.GetOrAddChild("ItemGenerator", useBpatch: false);
        }
        return generators.Count;
    }
}
