using System;
using System.Collections.Generic;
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
            // CUSTOM: own cells, meds independent of other supplies, 0% and 100%.
            Action<MainViewModel> Cells(params (int Row, int Rank, double Value)[] cells) => vm =>
            {
                foreach (var (row, rank, value) in cells)
                    vm.AllParameters.Single(x => x.Id == ZoneScarcityPolicy.CellId(row, rank)).CurrentNumber = value;
            };
            var everyHard = new List<(int, int, double)>();
            var hardCurve = ZoneScarcityPolicy.ForLevel(1, _ => 1.0);
            for (var row = 0; row < 4; row++)
                for (var rank = 0; rank < 4; rank++)
                    everyHard.Add((row, rank, ZoneScarcityPolicy.Values(hardCurve, row)[rank]));
            Must(Build("customHard", 3, before: Cells(everyHard.ToArray())) == hard,
                "CUSTOM with Hard's numbers must equal Hard.");
            Must(!Build("custom100", 3, dlc: true).Contains("struct.begin", StringComparison.Ordinal),
                "CUSTOM at 100% must write nothing.");
            Must(Build("cellsOnHard", 1, before: Cells((2, 0, 0.0), (3, 3, 0.0))) == hard,
                "saved CUSTOM cells must stay dormant on Hard.");
            var mixedCells = Build("customMixed", 3, dlc: true,
                before: Cells((0, 0, 1.0), (1, 0, 0.1), (0, 2, 0.0), (1, 3, 0.0), (2, 1, 0.0), (3, 3, 0.0)));
            string Chance(string rank, string item) => Regex.Match(
                Block(mixedCells, "TCD_GeneralNPC_Consumables_Recon_Rank" + rank),
                @"Chance = ([\d.]+)\s*ItemPrototypeSID = " + item + @"\s").Groups[1].Value;
            Must(Chance("Newbie", "Bandage") == "0.3" && Chance("Newbie", "Bread") == "0.07",
                $"meds 100% / food 10% gave {Chance("Newbie", "Bandage")} / {Chance("Newbie", "Bread")}.");
            Must(Regex.Matches(Block(mixedCells, "TCD_GeneralNPC_Consumables_Recon_RankVeteran"),
                    @"Chance = ([\d.]+)\s*ItemPrototypeSID = (Bandage|Medkit|ArmyMedkit|AntiRad)\s")
                    .All(m => m.Groups[1].Value == "0"), "0% meds must be zero.");
            Must(Block(mixedCells, "E14_MQ01_reward_var1").Contains("MinCount = 0", StringComparison.Ordinal),
                "0% coupons must pay nothing.");
            foreach (var difficulty in new[] { "Novice", "Stalker", "Master" })
            {
                var text = Build("customMixed" + difficulty, 3, dlc: true, difficulty,
                    Cells((1, 0, 0.0), (1, 2, 0.5), (2, 3, 0.0), (2, 1, 0.45)));
                var defined = Regex.Matches(text, @"(?m)^(TCD_\S+)\s*:\s*struct\.begin")
                    .Select(m => m.Groups[1].Value).ToHashSet();
                var dangling = Regex.Matches(text, @"(?m)= *(TCD_[^\r\n]+)").SelectMany(m =>
                    m.Groups[1].Value.Split(',', StringSplitOptions.TrimEntries)).Where(x => !defined.Contains(x)).ToArray();
                Must(dangling.Length == 0, "custom undefined " + string.Join(", ", dangling.Take(3)));
            }

            // Features that stay live must still build next to the curve.
            Build("combo", 2, dlc: true, before: vm =>
            {
                foreach (var id in new[] { "loot.worldWeaponShuffle", "loot.worldAttachmentShuffle", "loot.stashGearEnabled" })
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
            var cell = ui.AllParameters.Single(x => x.Id == ZoneScarcityPolicy.CellIds[0]);
            Must(!cell.IsControlEnabled, "cells must be locked outside CUSTOM.");
            curve.CurrentNumber = 3;
            Must(cell.IsControlEnabled && owned.All(p => !p.IsControlEnabled), "CUSTOM must unlock its cells only.");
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
