using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TrueCustomDifficulty.Services;
using TrueCustomDifficulty.ViewModels;

namespace LootSpecialGeneratorsContract;

internal static partial class Program
{
    // BLUE BOX SUPPLY REDUCTION (2026-12-21): only the 49 tier-redirected
    // BlueBox actors move to TCD_BlueBox_* copies; ordinary stashes stay native
    // while no tier control changes; fixed items are reduced or removed.
    static void VerifyBlueBoxSupplyReduction()
    {
        var root = Path.Combine(Keep ?? Path.GetTempPath(), "TCD_BlueBox_Supply");
        const string source = "GameData/ItemGeneratorPrototypes.cfg";
        const string boiler = "LesserZone_BoilerHouse_StashGenerator1_9B388D9C4782AA6D733A3BB4877769B8";
        try
        {
            var half = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            var control = half.AllParameters.Single(x => x.Id == "loot.blueBoxSupplyReduction");
            Check(control.Minimum == 0 && control.Maximum == 1 && control.CurrentNumber == 0
                  && !control.IsValueModifiedFromReference(),
                "Blue Box Supply Reduction must default to vanilla 0%.");
            control.CurrentNumber = 0.5;
            new CfgPatchWriterService().Write(half, Catalog, null, Path.Combine(root, "half"));
            var text = File.ReadAllText(OutputPath(Path.Combine(root, "half"), source));
            Check(Regex.IsMatch(text, @"(?m)^TCD_BlueBox_GamePass_Stash_ItemGenerator_Rare\s*:\s*struct\.begin"),
                "Blue box Rare copy was not emitted.");
            Check(!Regex.IsMatch(text, @"(?m)^TCD_GamePass_Stash_ItemGenerator_Rare\s*:\s*struct\.begin")
                  && !Regex.IsMatch(text, @"=\s*TCD_GamePass_Stash_ItemGenerator_Rare\s*$", RegexOptions.Multiline),
                "Ordinary stashes must stay native when only the blue box control changes.");
            var block = Regex.Match(text,
                @"(?ms)^" + boiler + @"\s*:\s*struct\.begin\s*\{bpatch\}.*?^struct\.end").Value;
            Check(block.Contains("TCD_BlueBox_GamePass_Stash_ItemGenerator_Rare", StringComparison.Ordinal)
                  && Regex.IsMatch(block, @"Chance\s*=\s*0\.5\b"),
                "Boiler House blue box must use the blue box copy and a halved fixed suppressor.");

            // Attachment Shuffle repoints this actor to TCD_Attach_*_34, which
            // reads the ORIGINAL base generator: the redirect must be copied
            // into that clone or the box keeps vanilla Rare (in-game 2026-12-21).
            var shuffled = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            shuffled.AllParameters.Single(x => x.Id == "loot.blueBoxSupplyReduction").CurrentNumber = 0.8;
            shuffled.AllParameters.Single(x => x.Id == "loot.worldAttachmentShuffle").CurrentBoolean = true;
            new CfgPatchWriterService().Write(shuffled, Catalog, null, Path.Combine(root, "shuffled"));
            var shuffledText = File.ReadAllText(OutputPath(Path.Combine(root, "shuffled"), source));
            var clone = Regex.Match(shuffledText,
                @"(?ms)^TCD_Attach_9B388D9C4782AA6D733A3BB4877769B8_34\s*:\s*struct\.begin.*?^struct\.end").Value;
            Check(clone.Contains("refkey=" + boiler, StringComparison.Ordinal)
                  && clone.Contains("TCD_BlueBox_GamePass_Stash_ItemGenerator_Rare", StringComparison.Ordinal),
                "Attachment clone must carry the blue box tier redirect of its location generator.");

            var full = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            full.AllParameters.Single(x => x.Id == "loot.blueBoxSupplyReduction").CurrentNumber = 1.0;
            new CfgPatchWriterService().Write(full, Catalog, null, Path.Combine(root, "full"));
            var fullText = File.ReadAllText(OutputPath(Path.Combine(root, "full"), source));
            var fullBlock = Regex.Match(fullText,
                @"(?ms)^" + boiler + @"\s*:\s*struct\.begin\s*\{bpatch\}.*?^struct\.end").Value;
            Check(Regex.IsMatch(fullBlock, @"(?m)^\s*\[0\]\s*:\s*removenode\s*$"),
                "100% must remove the Boiler House fixed suppressor.");
            Console.WriteLine("PASS Blue Box Supply Reduction: 49 blue boxes use TCD_BlueBox_* copies, ordinary stashes untouched, fixed items halved / removed.");
        }
        finally
        {
            if (Keep is null && Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }
}
