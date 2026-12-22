using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// Adds the independently-authored StashPrototypes SmartLoot layer to the
// existing source-backed Stashes controls. Of 831 audited candidate
// WorldMap_WP actors, 28 carry named clue SIDs and are held back for review.
// Only 803 no-clue ordinary actors may be redirected. Unique, quest and
// independent ItemGeneratorSettings remain unchanged.
public sealed partial class CfgPatchWriterService
{
    private const string SmartLootSourceResource =
        "TrueCustomDifficulty.Data.smartloot-world-source-entries.csv";
    private const string SmartLootActorResource =
        "TrueCustomDifficulty.Data.smartloot-regular-world-actor-manifest.csv";
    private const string DlcSmartLootActorFile = "DLCGameData/DLC1/SpawnActorPrototypes.cfg";
    private const string DlcStashActorResource =
        "TrueCustomDifficulty.Data.dlc1-stash-eligible-actor-manifest.csv";

    private sealed record SmartStashItem(
        string Prototype, int Rank, string Group, int Set, int Item,
        string ItemSid, string Weight, string Chance,
        string MinCount, string MaxCount,
        string MinSpawnChance, string MaxSpawnChance, string ItemSetCount);

    private sealed record SmartStashActor(string ActorSid, string[] SourceSids, string ClueSid);

    private static IReadOnlyList<string[]> ReadStashCsv(string resource, int columns)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)
            ?? throw new InvalidDataException("Missing embedded stash SmartLoot manifest: " + resource);
        using var reader = new StreamReader(stream);
        if (reader.ReadLine() is null)
            throw new InvalidDataException("Missing stash manifest CSV header: " + resource);
        var result = new List<string[]>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (line.Length == 0) continue;
            var values = ParseStashCsvLine(line);
            if (values.Length != columns)
                throw new InvalidDataException(
                    $"Stash manifest {resource} has {values.Length} columns, expected {columns}");
            result.Add(values);
        }
        return result;
    }

    private static string[] ParseStashCsvLine(string line)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (ch == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else quoted = !quoted;
            }
            else if (ch == ',' && !quoted)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else current.Append(ch);
        }
        if (quoted) throw new InvalidDataException("Unterminated quote in stash manifest");
        result.Add(current.ToString());
        return result.ToArray();
    }

    private static IReadOnlyList<SmartStashItem> LoadSmartStashItems()
    {
        var rows = ReadStashCsv(SmartLootSourceResource, 14);
        if (rows.Count != 991)
            throw new InvalidDataException($"Expected 991 world SmartLoot item rows, found {rows.Count}");
        var entries = rows.Select(x => new SmartStashItem(
            x[0], int.Parse(x[1], CultureInfo.InvariantCulture), x[3],
            int.Parse(x[4], CultureInfo.InvariantCulture),
            int.Parse(x[5], CultureInfo.InvariantCulture),
            x[6], x[7], x[8], x[9], x[10], x[11], x[12], x[13])).ToArray();
        if (entries.Select(x => x.Prototype).Distinct(StringComparer.Ordinal).Count() != 13
            || entries.Any(x => x.Rank is < 0 or > 3 || x.Set < 0 || x.Item < 0
                || x.Prototype.Contains("Corpse", StringComparison.Ordinal)
                || x.Prototype.StartsWith("NPC_", StringComparison.Ordinal)
                || x.ItemSid.Length == 0)
            || entries.Select(x => (x.Prototype, x.Rank, x.Group, x.Set, x.Item))
                .Distinct().Count() != 991)
            throw new InvalidDataException("World SmartLoot source structure changed");
        return entries;
    }

    private static IReadOnlyList<SmartStashActor> LoadSmartStashActors()
    {
        var rows = ReadStashCsv(SmartLootActorResource, 8);
        var actors = rows.Select(x => new SmartStashActor(x[0],
            x[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            x[3])).ToArray();
        if (actors.Length != 831
            || actors.Select(x => x.ActorSid).Distinct(StringComparer.Ordinal).Count() != 831
            || actors.Any(x => x.ActorSid.Length != 32 || x.SourceSids.Length == 0)
            || rows.Any(x => x[2].Contains("Blueprint", StringComparison.OrdinalIgnoreCase)
                || x[2].Contains("Unique", StringComparison.OrdinalIgnoreCase)
                || x[2].Contains("Quest", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("Unsafe or unexpected world SmartLoot actor manifest");
        // A named stash clue can indicate an authored/quest-associated reward.
        // Protect those actors until individual actor/gameplay verification.
        var ordinary = actors.Where(x => x.ClueSid == "EmptyInherited").ToArray();
        // The 28 withheld named-clue actors MUST match the full protected roster.
        // A new clue or a renamed special container must fail closed instead
        // of silently appearing as an ordinary documented stash.
        var clueActors = actors.Where(x => x.ClueSid != "EmptyInherited").ToArray();
        if (clueActors.Length != 28
            || clueActors.Any(x => !BaseProtectedStashActors.Value.Contains(x.ActorSid)))
            throw new InvalidDataException(
                "Named-clue stash candidates are missing whole-actor protection.");
        // Entire protected stash is off-limits, even if its SmartLoot is generic:
        // never reroute one source layer of a quest/unique/clue-bearing container.
        if (ordinary.Length != 803
            || ordinary.Any(x => BaseProtectedStashActors.Value.Contains(x.ActorSid)))
            throw new InvalidDataException(
                "Unsafe regular SmartLoot allowlist: protected or unexpected stash actor.");
        return ordinary;
    }

    // Read the independently audited DLC actor list. Do not infer DLC approval
    // from the mere presence of a generic generator on a quest/unique stash.
    private static readonly Lazy<IReadOnlyList<SmartStashActor>> DlcActors =
        new(LoadDlcSmartStashActors);

    private static IReadOnlyList<SmartStashActor> LoadDlcSmartStashActors()
    {
        var rows = ReadStashCsv(DlcStashActorResource, 4);
        var allowedGenerators = new HashSet<string>(StringComparer.Ordinal)
        {
            "", "GamePass_Stash_ItemGenerator_Cheap",
            "GamePass_Stash_ItemGenerator_CheapNoFresh",
            "GamePass_Stash_ItemGenerator_Common_Var1",
            "GamePass_Stash_ItemGenerator_Rare"
        };
        var actors = rows.Select(x => new SmartStashActor(x[0],
            x[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            x[3])).ToArray();
        if (actors.Length != 112
            || actors.Select(x => x.ActorSid).Distinct(StringComparer.Ordinal).Count() != 112
            || actors.Any(x => x.ActorSid.Length != 32 || !x.ActorSid.All(Uri.IsHexDigit)
                || x.SourceSids.Length == 0 || x.ClueSid != "EmptyInherited")
            || rows.Any(x => !allowedGenerators.Contains(x[2])
                || x[1].Contains("NPC_", StringComparison.Ordinal)
                || x[1].Contains("Corpse", StringComparison.Ordinal)
                || x[1].Contains("Blueprint", StringComparison.OrdinalIgnoreCase)
                || x[1].Contains("Unique", StringComparison.OrdinalIgnoreCase)
                || x[1].Contains("Quest", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("Unexpected DLC1 ordinary stash allowlist");
        return actors;
    }

    private const string BaseProtectedActorFile = "GameData/SpawnActorPrototypes.cfg";
    private const string BaseProtectedActorResource =
        "TrueCustomDifficulty.Data.base-stash-protected-actor-manifest.csv";

    // All 106 protected WorldMap_WP ItemContainer roots from the exact base CFG:
    // 77 special-generator actors (including 5 named clues) and 29 other
    // named-clue actors. Do not redirect ANY ItemGeneratorSettings on them,
    // even if a tier manifest also references an otherwise ordinary loot pool.
    private static readonly Lazy<HashSet<string>> BaseProtectedStashActors =
        new(LoadBaseProtectedStashActors);

    private static HashSet<string> LoadBaseProtectedStashActors()
    {
        var entries = ReadStashCsv(BaseProtectedActorResource, 2);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var special = 0;
        var named = 0;
        var overlap = 0;
        foreach (var entry in entries)
        {
            if (entry[0].Length != 32 || !entry[0].All(Uri.IsHexDigit)
                || !ids.Add(entry[0]))
                throw new InvalidDataException("Invalid or duplicate protected base stash actor SID");
            switch (entry[1])
            {
                case "SPECIAL_GENERATOR": special++; break;
                case "NAMED_CLUE": named++; break;
                case "SPECIAL_GENERATOR_AND_NAMED_CLUE": overlap++; break;
                default: throw new InvalidDataException("Unrecognized base stash protection reason");
            }
        }
        if (ids.Count != 106 || special != 72 || named != 29 || overlap != 5
            || !ids.Contains("098E76F14ADD5CFF9C62508DB31013E3")
            || !ids.Contains("02E9BD8341141FEC43FBBB9B6E8F8891"))
            throw new InvalidDataException(
                "The exact 106-actor base world stash protection gate has drifted");
        return ids;
    }

    // 2026-12-22: a named clue (GDN_* note / PDA marker, e.g. Baptist Hill
    // GDN_84_StashOnCrossHill) only REVEALS a stash; it does not author its
    // loot. The 29 clue-only actors hold ordinary Basic/Standard/Rare tier
    // content (some with ordinary fixed extras, which stay untouched), so loot
    // REDUCTION writers (tier production, Blue Box, stash SmartLoot) treat them
    // as ordinary. The 77 special-generator actors (blueprint/unique/quest,
    // incl. 5 that also have a clue) stay fully protected. Gear additions,
    // armor/weapon removals and direct medical still use the full 106 roster.
    private static readonly Lazy<HashSet<string>> ClueOnlyStashActors = new(() =>
    {
        var ids = ReadStashCsv(BaseProtectedActorResource, 2)
            .Where(x => x[1] == "NAMED_CLUE").Select(x => x[0])
            .ToHashSet(StringComparer.Ordinal);
        if (ids.Count != 29 || !ids.Contains("2050CB3B4844A80A9404ACBC69DBD4F4")
            || !ids.IsSubsetOf(BaseProtectedStashActors.Value))
            throw new InvalidDataException("Clue-only stash roster drifted (expected 29).");
        return ids;
    });

    // 2026-12-22 (second step): the 77 special-generator actors are all
    // BLUEPRINT stashes. Each carries its blueprint in a SEPARATE actor
    // generator (ItemGeneratorSettings/[n]/ItemGenerators/[1] =
    // Stash_Blueprint_*) next to an ordinary Basic/Standard/Rare tier slot.
    // Tier redirects touch only that tier slot / wrapper leaf, so loot
    // reductions apply to them too; the blueprint and the 8 authored fixed
    // extras (BlueBox fixed-item writer skips these actors) stay intact.
    private static readonly Lazy<HashSet<string>> BlueprintStashActors = new(() =>
    {
        var ids = BaseProtectedStashActors.Value
            .Where(x => !ClueOnlyStashActors.Value.Contains(x))
            .ToHashSet(StringComparer.Ordinal);
        if (ids.Count != 77 || !ids.Contains("098E76F14ADD5CFF9C62508DB31013E3"))
            throw new InvalidDataException("Blueprint stash roster drifted (expected 77).");
        return ids;
    });

    // No actor-level veto remains for loot REDUCTION writers in the base
    // game; DLC1 keeps its exact 112-actor allowlist (IsApprovedStashTierRedirect).
    private static readonly Lazy<HashSet<string>> LootProtectedStashActors =
        new(() => new HashSet<string>(StringComparer.Ordinal));

    // 71 of the 77 blueprint stashes carry the native stash SmartLoot pair.
    private const string BlueprintSmartLootActorResource =
        "TrueCustomDifficulty.Data.blueprint-stash-smartloot-actor-manifest.csv";

    private static IReadOnlyList<SmartStashActor> LoadBlueprintSmartStashActors()
    {
        var actors = ReadStashCsv(BlueprintSmartLootActorResource, 2)
            .Select(x => new SmartStashActor(x[0],
                x[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
                "Blueprint")).ToArray();
        if (actors.Length != 71
            || actors.Select(x => x.ActorSid).Distinct(StringComparer.Ordinal).Count() != 71
            || actors.Any(x => !BlueprintStashActors.Value.Contains(x.ActorSid)
                || x.SourceSids.Length != 2
                || !x.SourceSids.Contains("StashMedicine_Smart", StringComparer.Ordinal)
                || !x.SourceSids.Contains("Stash_Ammo_Smart_CommonRare", StringComparer.Ordinal)))
            throw new InvalidDataException("Blueprint stash SmartLoot roster drifted (expected 71).");
        return actors;
    }

    // The 28 clue-only SmartLoot candidates (the 29th clue-only actor has no
    // SmartLoot StashPrototypeSID). Used only by the stash SmartLoot writer.
    private static IReadOnlyList<SmartStashActor> LoadClueOnlySmartStashActors()
    {
        var actors = ReadStashCsv(SmartLootActorResource, 8)
            .Where(x => x[3] != "EmptyInherited")
            .Select(x => new SmartStashActor(x[0],
                x[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
                x[3])).ToArray();
        if (actors.Length != 28
            || actors.Any(x => !ClueOnlyStashActors.Value.Contains(x.ActorSid) || x.SourceSids.Length == 0))
            throw new InvalidDataException("Clue-only SmartLoot stash candidates drifted (expected 28).");
        return actors;
    }

    // The redirect manifest sometimes gives ONE shared wrapper generator
    // multiple physical actor SIDs joined by '|'. Reject the entire edit
    // whenever ANY consumer is protected: partial approval would rewrite
    // the same wrapper for a named/quest-related stash.
    private static bool TouchesProtectedStashTierActor(string physicalContainerSids)
    {
        var actors = physicalContainerSids.Split('|', StringSplitOptions.TrimEntries);
        if (actors.Length == 0 || actors.Any(sid =>
                sid.Length != 32 || !sid.All(Uri.IsHexDigit))
            || actors.Distinct(StringComparer.Ordinal).Count() != actors.Length)
            throw new InvalidDataException(
                "Malformed stash tier redirect physical actor SID roster: "
                + physicalContainerSids);
        return actors.Any(LootProtectedStashActors.Value.Contains);
    }

    // Shared for all three Basic/Standard/Rare writer paths. Direct and
    // indirect wrapper edits obey the same full-physical-consumer guard.
    private static bool IsApprovedStashTierRedirect(
        string file, string actorSid, string physicalContainerSid)
        => !TouchesProtectedStashTierActor(physicalContainerSid)
           && (!file.Equals(BaseProtectedActorFile, StringComparison.OrdinalIgnoreCase)
               || !LootProtectedStashActors.Value.Contains(actorSid))
           && (!file.Equals(DlcSmartLootActorFile, StringComparison.OrdinalIgnoreCase)
               || DlcActors.Value.Any(x => x.ActorSid == actorSid));

    private static PatchNode SmartStashGroupNode(PatchNode root, SmartStashItem item)
        => root.GetOrAddChild("ItemGenerators", useBpatch: true)
            .GetOrAddChild($"[{item.Rank}]", useBpatch: true)
            .GetOrAddChild("SmartLootParams", useBpatch: true)
            .GetOrAddChild(item.Group, useBpatch: true)
            .GetOrAddChild($"[{item.Set}]", useBpatch: true);

    private static int WriteWorldStashSmartLoot(
        IReadOnlyDictionary<string, ParameterViewModel> modified,
        IReadOnlyDictionary<string, ParameterViewModel> all,
        bool hasDlc1,
        IDictionary<string, PatchDocument> documents,
        ISet<string> written)
    {
        // Leave original world SmartLoot and all actors untouched at VANILLA.
        // StashMixParameterIds stay listed only so a legacy preset still
        // records them as handled; they no longer change SmartLoot output.
        var relevant = StashMixParameterIds.Concat(StashMedicalParameterIds)
            .Append(StashSupplyReductionId)
            .Concat(StashSmartNeedParameterIds)
            .Concat(StashSmartOddsParameterIds)
            .Where(modified.ContainsKey).ToArray();
        if (relevant.Length == 0)
            return 0;
        // One numeric source snapshot for all affected SmartLoot groups.
        var effective = new StashEffectiveState(all.Values, modified.Keys, "Easy");
        var masterChanged = modified.ContainsKey(StashSupplyReductionId);
        // SMART LOOT NEED reshapes every group's spawn endpoints.
        var (stocked, shortFactor) = effective.SmartNeedFactors();
        var needChanged = StashSmartNeedParameterIds.Any(modified.ContainsKey);
        // SMART LOOT IN STASHES OFF: every group gets 0 / 0 / ItemSetCount 0.
        var smartOff = !effective.SmartLootEnabled;
        var remaining = GenericSupplyRemaining(all, StashSupplyReductionId);
        var source = LoadSmartStashItems();
        var actors = LoadSmartStashActors().Concat(LoadClueOnlySmartStashActors())
            .Concat(LoadBlueprintSmartStashActors()).ToArray();
        var groups = source.GroupBy(x => x.Prototype, StringComparer.Ordinal).ToArray();
        var rewritten = new Dictionary<string, string>(StringComparer.Ordinal);
        var edits = 0;
        var doc = GetDocument(documents, "GameData/StashPrototypes.cfg");
        foreach (var group in groups)
        {
            var affected = group.Where(item =>
                masterChanged
                || Math.Abs(effective.SmartSelectionFactor(item.ItemSid,
                    item.Chance.Length > 0 ? "Chance" : "Weight") - 1.0) > 0.0000001
                || (item.ItemSid is "Medkit" or "ArmyMedkit")
                && (StashTuningCurrent(all, $"loot.stash{item.ItemSid}MinCount", 0) > 0
                    || StashTuningCurrent(all, $"loot.stash{item.ItemSid}MaxCount", 0) > 0))
                .ToArray();
            if (affected.Length == 0 && !needChanged)
                continue;
            var target = "TCD_" + group.Key;
            rewritten.Add(group.Key, target);
            var root = doc.GetOrAddReferencedRoot(target, "../StashPrototypes.cfg", group.Key);
            root.SetAssignment("SID", target);
            edits++;

            // Native spawn endpoints are NOT global Weight multipliers.
            // Suppress only an all-zero Weight group (fallback guard);
            // preserve legacy Medical Chance-only modifier behavior.
            foreach (var category in group.GroupBy(x => (x.Rank, x.Group, x.Set)))
            {
                var items = category.ToArray();
                var selectionField = items[0].Chance.Length > 0 ? "Chance" : "Weight";
                var biases = items.Select(item =>
                    effective.SmartSelectionFactor(item.ItemSid, selectionField)).ToArray();
                var groupNode = SmartStashGroupNode(root, items[0]);
                // Weight group (one pick by Weight per spawned set): scale the
                // native spawn endpoints by the KEPT share of source Weight,
                // so every item keeps exactly its own factor of the game odds
                // (docs/STASH-WEIGHT-VS-CHANCE.md). Chance group: each item
                // already rolls its own scaled Chance, so the endpoints stay
                // (scaling both would apply the factor twice); an all-zero
                // group is switched off as a whole.
                var groupFactor = StashEffectiveState.SmartGroupEndpointFactor(
                    selectionField, items.Select(item => item.Weight).ToArray(), biases);
                // Apply the master once, AFTER the source correction. Never
                // multiply two separately emitted endpoint assignments.
                var endpointFactor = smartOff ? 0.0 : groupFactor * remaining;
                if (Math.Abs(endpointFactor - 1.0) > 0.0000001
                    || Math.Abs(stocked - 1.0) > 0.0000001
                    || Math.Abs(shortFactor - 1.0) > 0.0000001)
                {
                    var (minOut, maxOut) = StashEffectiveState.SmartNeedEndpoints(
                        items[0].MinSpawnChance, items[0].MaxSpawnChance,
                        endpointFactor, stocked, shortFactor);
                    foreach (var pair in new[]
                    {
                        (Name: "MinSpawnChance", Raw: items[0].MinSpawnChance, Value: minOut),
                        (Name: "MaxSpawnChance", Raw: items[0].MaxSpawnChance, Value: maxOut)
                    })
                    {
                        if (string.IsNullOrWhiteSpace(pair.Raw) || pair.Value == pair.Raw) continue;
                        groupNode.SetAssignment(pair.Name, pair.Value);
                        edits++;
                    }
                    if (endpointFactor <= 0.0
                        && !string.IsNullOrWhiteSpace(items[0].ItemSetCount))
                    {
                        groupNode.SetAssignment("ItemSetCount", "0");
                        edits++;
                    }
                }
            }

            foreach (var item in affected)
            {
                var selectionField = item.Chance.Length > 0 ? "Chance" : "Weight";
                var factor = effective.SmartSelectionFactor(item.ItemSid, selectionField);
                var disabled = factor <= 0.0000001 || remaining <= 0.0000001;
                var itemNode = SmartStashGroupNode(root, item)
                    .GetOrAddChild("Items", useBpatch: true)
                    .GetOrAddChild($"[{item.Item}]", useBpatch: true);
                foreach (var field in new[] { ("Weight", item.Weight), ("Chance", item.Chance) })
                {
                    if (field.Item2.Length == 0) continue;
                    var tuned = disabled
                        ? StashEffectiveState.FormatLikeSource(0, field.Item2)
                        : effective.SmartSelection(item.ItemSid, field.Item1, field.Item2);
                    itemNode.SetAssignment(field.Item1, tuned);
                    edits++;
                }
                // All zero-factor SmartLoot entries need both count endpoints
                // explicitly disabled: selection zero alone may have engine
                // fallback semantics. Share EXACT count output with the browser.
                if (disabled || item.ItemSid is "Medkit" or "ArmyMedkit")
                {
                    foreach (var (fieldName, raw) in new[]
                        { ("MinCount", item.MinCount), ("MaxCount", item.MaxCount) })
                    {
                        if (raw.Length == 0) continue;
                        var tuned = remaining <= 0.0000001 ? "0"
                            : effective.SmartCount(item.ItemSid, fieldName,
                                raw, item.MinCount, item.MaxCount, selectionField);
                        if (!disabled && tuned == raw) continue;
                        itemNode.SetAssignment(fieldName, tuned);
                        edits++;
                    }
                }
            }
        }
        if (rewritten.Count == 0) return 0;

        var actorSources = new List<(string File, IReadOnlyList<SmartStashActor> Actors)>
        {
            ("GameData/SpawnActorPrototypes.cfg", actors)
        };
        if (hasDlc1)
            actorSources.Add((DlcSmartLootActorFile, DlcActors.Value));
        foreach (var (file, sourceActors) in actorSources)
        {
            var actorDoc = GetDocument(documents, file);
            foreach (var actor in sourceActors)
            {
                var mapped = actor.SourceSids.Select(x =>
                    rewritten.TryGetValue(x, out var replacement) ? replacement : x).ToArray();
                if (actor.SourceSids.SequenceEqual(mapped, StringComparer.Ordinal))
                    continue;
                actorDoc.AddAssignment(actor.ActorSid, Array.Empty<string>(),
                    "StashPrototypeSID", string.Join(",", mapped));
                edits++;
            }
        }

        foreach (var id in relevant)
            written.Add(id);
        return edits;
    }
}