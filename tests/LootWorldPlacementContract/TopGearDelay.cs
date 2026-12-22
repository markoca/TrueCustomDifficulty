using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TrueCustomDifficulty.Models;
using TrueCustomDifficulty.Services;
using TrueCustomDifficulty.ViewModels;

namespace LootWorldPlacementContract;

internal static partial class Program
{
    // DELAY TOP GEAR (2026-12-22): OFF writes nothing; ON writes the audited
    // swaps; stash slots owned by an enabled shuffle are left to it.
    private static void VerifyTopGearDelay()
    {
        var root = Path.Combine(Path.GetTempPath(), "TCD_TopGearDelay_" + Guid.NewGuid().ToString("N"));
        string Build(string name, bool dlc, params string[] on)
        {
            var vm = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            foreach (var id in on)
                vm.AllParameters.Single(x => x.Id == id).CurrentBoolean = true;
            var output = Path.Combine(root, name);
            new CfgPatchWriterService().Write(vm, Catalog,
                dlc ? new GameInstallInfo { HasDlc1 = true } : null, output);
            return string.Join("\n", Directory.GetFiles(output, "*", SearchOption.AllDirectories)
                .OrderBy(x => x, StringComparer.Ordinal).Select(File.ReadAllText));
        }
        void Must(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        static string Block(string text, string key) => Regex.Match(text,
            "(?ms)^" + Regex.Escape(key) + @"\s*:\s*struct\.begin.*?^struct\.end").Value;
        try
        {
            const string id = "loot.topGearDelay";
            const string apb = "Promzona_\u04255Lab_StashGenerator3_837831724DFAE2B9000E369F7D767BA3";
            const string x4 = "LesserZone_NorthernCheckpoint_StashGenerator1_CE3C517D422A62D2F61ECA9A396D06C9";
            const string rpg = "5902901C4207335A1CFDEE9212D85049";
            Must(!Build("off", true).Contains("GunM701_SP", StringComparison.Ordinal), "OFF must stay vanilla.");
            var on = Build("on", false, id);
            Must(Block(on, "E08_SQ01_reward_var8").Contains("ItemPrototypeSID = GunM701_SP", StringComparison.Ordinal)
                 && Block(on, "SQ102_ItemAdd_GunSVU_SP").Contains("ItemSID = GunM701_SP", StringComparison.Ordinal)
                 && Block(on, apb).Contains("GunKora_HG", StringComparison.Ordinal)
                 && Block(on, x4).Contains("EN_GoloScope_1", StringComparison.Ordinal)
                 && Block(on, "867FD4094C67E752B02D77BB79EDA707").Contains("SK_m86000", StringComparison.Ordinal)
                 && Regex.IsMatch(Block(on, "ARG01_QSBIG_SuperStash"), @"Attaches\s*:\s*removenode"),
                "ON must write the audited swaps.");
            Must(!on.Contains(rpg, StringComparison.Ordinal), "DLC1 swaps need DLC1.");
            Must(Build("dlc", true, id).Contains(rpg, StringComparison.Ordinal), "DLC1 swaps missing.");
            var gear = Build("gear", false, id, "loot.stashGearEnabled");
            Must(!Block(gear, apb).Contains("GunKora_HG", StringComparison.Ordinal),
                "Extra Stash Gear owns the X5 lab pistol slot.");
            var optics = Build("optics", false, id, "loot.worldAttachmentShuffle");
            Must(!Block(optics, x4).Contains("EN_GoloScope_1", StringComparison.Ordinal),
                "Shuffle Attachments owns the optic slots.");
            Console.WriteLine("PASS Delay Top Gear: OFF vanilla, audited swaps ON, DLC gate and shuffle ownership.");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
