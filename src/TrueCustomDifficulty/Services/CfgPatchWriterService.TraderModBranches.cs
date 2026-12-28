using System.Globalization;
using System.IO;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// Trader Sells clones (TCD_TS_*) inherit the vanilla trader generator from
/// ../ItemGeneratorPrototypes.cfg, so branches a mod adds to the original
/// trader root with {bpatch} never reach them, and the redirected trader
/// loses those items. For audited trader-only mods whose complete PAK set is
/// installed, the exact audited branch is re-created inside each root clone
/// (2026-12-28). The original generators are never edited.
/// </summary>
public sealed partial class CfgPatchWriterService
{
    private sealed record TraderModBranch(
        string Root, string Pool, double Chance, int MinCount, int MaxCount);

    private sealed record AuditedTraderMod(
        string Name, string[] Packages, string Branch, TraderModBranch[] Branches);

    // Audit 009, PointOfNoReturn-SleepingBags OverrideContent
    // ItemGeneratorPrototypes/zSleepingBagsGeneratorPatch.cfg: 18 named
    // trader roots, branch SleepingBags, SubItemGenerator, all ranks,
    // bAllowSameCategoryGeneration = true, one PossibleItems leaf.
    private static readonly AuditedTraderMod[] AuditedTraderMods =
    {
        new("PointOfNoReturn-SleepingBags",
            new[]
            {
                "PointOfNoReturn-SleepingBagsStalker2-Windows-NewContent.pak",
                "PointOfNoReturn-SleepingBagsStalker2-Windows-OverrideContent.pak"
            },
            "SleepingBags",
            new TraderModBranch[]
            {
                new("TraderZalesie_TradeItemGenerator", "SleepingBagsNewbiePool", 1, 1, 1),
                new("TraderChemicalPlant_TradeItemGenerator", "SleepingBagsNewbiePool", 1, 1, 1),
                new("NewbeeVillageTrader_TradeItemGenerator", "SleepingBagsNewbiePool", 1, 1, 1),
                new("TraderTerikon_TradeItemGenerator", "SleepingBagsExperiencedPool", 1, 1, 1),
                new("AsylumTrader_TradeItemGenerator", "SleepingBagsExperiencedPool", 1, 1, 1),
                new("IkarTrader_TradeItemGenerator", "SleepingBagsExperiencedPool", 1, 1, 1),
                new("SultanskTrader_TradeItemGenerator", "SleepingBagsExperiencedPool", 1, 1, 1),
                new("ShevchenkoTrader_TradeItemGenerator", "SleepingBagsExperiencedPool", 1, 1, 1),
                new("MalakhitTrader_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("CementPlantTrader_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("TraderSuska_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("EgerTrader_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("RedForestTrader_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("SelmaTrader_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("VartaTrader_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 1, 1),
                new("RostokTraderArmor_TradeItemGenerator", "SleepingBagsVeteranPool", 1, 2, 2),
                new("YanovTrader_TradeItemGenerator", "SleepingBagsMasterPool", 1, 1, 1),
                new("PripyatTrader_TradeItemGenerator", "SleepingBagsMasterPool", 1, 1, 1)
            })
    };

    private static int WriteTraderCloneModBranches(
        string? modsFolder, bool hasDlc1, IDictionary<string, PatchDocument> documents)
    {
        if (string.IsNullOrWhiteSpace(modsFolder) || !Directory.Exists(modsFolder))
            return 0;
        var packageNames = Directory.EnumerateFiles(modsFolder, "*.pak", SearchOption.AllDirectories)
            .Select(Path.GetFileName)
            .ToArray();
        var installed = AuditedTraderMods.Where(mod => mod.Packages.All(package =>
                packageNames.Count(name => string.Equals(name, package, StringComparison.OrdinalIgnoreCase)) == 1))
            .ToArray();
        if (installed.Length == 0)
            return 0;

        // Root clones per trader profile, exactly as WriteTraderSells names them.
        var profiles = LoadTraderSellOffers()
            .Where(r => IsScopeApplicable(r.TradeScope, hasDlc1))
            .Select(r => (r.TradeScope, r.TradeSid, r.TradeGeneratorSlot, r.RootSid, r.RootGeneratorScope))
            .Distinct()
            .ToArray();
        var edits = 0;
        foreach (var mod in installed)
        {
            var byRoot = mod.Branches.ToDictionary(b => b.Root, StringComparer.Ordinal);
            foreach (var p in profiles)
            {
                if (!byRoot.TryGetValue(p.RootSid, out var template)
                    || !documents.TryGetValue(SellGeneratorFile(p.RootGeneratorScope), out var document))
                    continue;
                var cloneSid = SellCloneSid(p.TradeScope, p.TradeSid, p.TradeGeneratorSlot, p.RootSid);
                if (!document.TryGetRoot(cloneSid, out var clone))
                    continue;
                if (template.Chance <= 0.0 || template.Chance > 1.0
                    || template.MinCount < 1 || template.MaxCount < template.MinCount)
                    throw new InvalidDataException("Invalid audited trader branch for " + mod.Name);
                // The clone inherits the native root, so ItemGenerator stays
                // {bpatch}; the mod branch itself is a new full struct.
                var itemGenerator = clone.GetOrAddChild("ItemGenerator", useBpatch: true);
                var branch = itemGenerator.GetOrAddChild(mod.Branch, useBpatch: false);
                branch.SetAssignment("Category", "EItemGenerationCategory::SubItemGenerator");
                branch.SetAssignment("PlayerRank", AllRanks);
                branch.SetAssignment("bAllowSameCategoryGeneration", "true");
                var leaf = branch.GetOrAddChild("PossibleItems", useBpatch: false)
                    .GetOrAddChild("[0]", useBpatch: false);
                leaf.SetAssignment("ItemGeneratorPrototypeSID", template.Pool);
                leaf.SetAssignment("Chance", template.Chance.ToString("0.######", CultureInfo.InvariantCulture));
                leaf.SetAssignment("MinCount", template.MinCount.ToString(CultureInfo.InvariantCulture));
                leaf.SetAssignment("MaxCount", template.MaxCount.ToString(CultureInfo.InvariantCulture));
                edits++;
            }
        }
        return edits;
    }
}
