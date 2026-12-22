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
    // ZONE SCARCITY CURVE (2026-12-22): Vanilla writes nothing; Hard / Brutal
    // give each player rank its own factor and lock the flat controls.
    private static void VerifyZoneScarcity()
    {
        var root = Path.Combine(Path.GetTempPath(), "TCD_ZoneScarcity_" + Guid.NewGuid().ToString("N"));
        string Build(string name, int level, bool dlc = false, string difficulty = "Veteran",
            Action<MainViewModel>? before = null)
        {
            var vm = new MainViewModel(Catalog) { SelectedReferenceDifficulty = difficulty };
            before?.Invoke(vm);
            vm.AllParameters.Single(x => x.Id == ZoneScarcityPolicy.ParameterId).CurrentNumber = level;
            var output = Path.Combine(root, name);
            new CfgPatchWriterService().Write(vm, Catalog,
                dlc ? new GameInstallInfo { HasDlc1 = true } : null, output);
            return string.Join("\n", Directory.GetFiles(output, "*", SearchOption.AllDirectories)
                .OrderBy(x => x, StringComparer.Ordinal).Select(File.ReadAllText));
        }
        void Must(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException("Zone Scarcity: " + message);
        }
        static string Block(string text, string key) => Regex.Match(text,
            "(?ms)^" + Regex.Escape(key) + @"\s*:\s*struct\.begin.*?^struct\.end").Value;
        try
        {
            Must(!Build("off", 0, dlc: true).Contains("struct.begin", StringComparison.Ordinal),
                "Vanilla must write nothing.");

            var hard = Build("hard", 1);
            const string rare = "TCD_GamePass_Stash_ItemGenerator_Rare";
            var dispatcher = Block(hard, rare);
            foreach (var rank in ZoneScarcityPolicy.Ranks)
                Must(Regex.IsMatch(dispatcher, @"PlayerRank = ERank::" + rank + @"\s")
                     && dispatcher.Contains($"ItemGeneratorPrototypeSID = {rare}_Rank{rank}", StringComparison.Ordinal)
                     && Block(hard, $"{rare}_Rank{rank}").Length > 0, "missing rank branch " + rank);
            Must(Regex.Matches(dispatcher, "EItemGenerationCategory::SubItemGenerator").Count == 4,
                "dispatcher needs exactly four rank branches.");
            string First(string rank) => Regex.Match(Block(hard, $"{rare}_Rank{rank}"),
                @"Chance = ([\d.]+)\s*(?:\r?\n\s*)ItemPrototypeSID = Bandage").Groups[1].Value;
            Must(First("Newbie").StartsWith("0.9", StringComparison.Ordinal)
                 && First("Master").StartsWith("0.4", StringComparison.Ordinal),
                $"rare stash bandage odds {First("Newbie")} / {First("Master")}, expected 0.9 / 0.4.");

            Must(Block(hard, "E14_MQ01_reward_var1").Contains("MinCount = 13200", StringComparison.Ordinal),
                "Master story coupons must keep 40%.");
            Must(Block(hard, "E01_MQ02_reward_var1").Length == 0
                 || !Block(hard, "E01_MQ02_reward_var1").Contains("Count", StringComparison.Ordinal),
                "Hard keeps Newbie coupons vanilla.");

            // Saved flat values must not leak into the output, not even combined.
            var mixed = Build("mixed", 1, before: vm =>
            {
                vm.AllParameters.Single(x => x.Id == "loot.genericStashReduction").CurrentNumber = 1.0;
                vm.AllParameters.Single(x => x.Id == "loot.npcMedicalChance").CurrentNumber = 0.0;
                vm.AllParameters.Single(x => x.Id == "economy.mainQuestReward").CurrentNumber = 0.1;
                vm.AllParameters.Single(x => x.Id == "loot.blueBoxSupplyReduction").CurrentNumber = 0.5;
                vm.StashPresence.Set(StashPresenceViewModel.CheapAmmoId, 0.0);
                vm.CorpseSmartLootNeedBoost = 2.0;
            });
            Must(mixed == hard, "greyed-out saved values changed the output.");

            foreach (var difficulty in new[] { "Novice", "Stalker", "Veteran", "Master" })
                foreach (var level in new[] { 1, 2 })
                {
                    var text = Build($"{difficulty}{level}", level, dlc: true, difficulty);
                    var defined = Regex.Matches(text, @"(?m)^(TCD_\S+)\s*:\s*struct\.begin")
                        .Select(m => m.Groups[1].Value).ToArray();
                    Must(defined.Length == defined.Distinct().Count(), "duplicate generator.");
                    var used = Regex.Matches(text, @"(?m)= *(TCD_[^\r\n]+)").SelectMany(m =>
                        m.Groups[1].Value.Split(',', StringSplitOptions.TrimEntries)).Distinct();
                    var dangling = used.Except(defined).ToArray();
                    Must(dangling.Length == 0, "undefined " + string.Join(", ", dangling.Take(3)));
                }
            // Features that stay live must still build next to the curve.
            Build("combo", 2, dlc: true, before: vm =>
            {
                foreach (var id in new[] { "loot.topGearDelay", "loot.worldWeaponShuffle", "loot.worldAttachmentShuffle", "loot.stashGearEnabled" })
                    vm.AllParameters.Single(x => x.Id == id).CurrentBoolean = true;
                vm.AllParameters.Single(x => x.Id == "loot.stashGearCoveragePercent").CurrentNumber = 50;
            });

            var ui = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            var owned = ui.AllParameters.Where(p => ZoneScarcityPolicy.OwnedParameterIds.Contains(p.Id)).ToArray();
            Must(owned.Length >= 45 && ZoneScarcityPolicy.OwnedParameterIds.All(id => Catalog.Parameters.Any(p => p.Id == id)),
                $"unknown owned control: {owned.Length}.");
            Must(owned.All(p => p.IsControlEnabled), "controls must be live on Vanilla.");
            var knob = ui.AllParameters.Single(x => x.Id == "loot.genericStashReduction");
            knob.CurrentNumber = 0.35;
            var curve = ui.AllParameters.Single(x => x.Id == ZoneScarcityPolicy.ParameterId);
            curve.CurrentNumber = 2;
            Must(owned.All(p => !p.IsControlEnabled) && curve.IsControlEnabled, "owned controls must lock.");
            var boards = new[] { "StashContentMix", "StashMedicalComposition", "StashSmartLoot" };
            Must(ui.AllParameters.Where(p => boards.Contains(p.VisualAggregateFamily)).All(p => p.IsZoneScarcityLocked),
                "stash boards must lock as a whole.");
            curve.CurrentNumber = 0;
            Must(owned.All(p => p.IsControlEnabled) && Math.Abs(knob.CurrentNumber - 0.35) < 1e-9,
                "saved values must return on Vanilla.");
            Console.WriteLine("PASS Zone Scarcity Curve: rank factors, story coupons, no leaks, locks, 4 difficulties.");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
