using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using TrueCustomDifficulty.Services;
using TrueCustomDifficulty.ViewModels;

namespace LootSpecialGeneratorsContract;

internal static partial class Program
{
    static void VerifyExtraStashGearWeaponRemoval()
    {
        var root = Path.Combine(Keep ?? Path.GetTempPath(), "TCD_Stash_Gear_Removal");
        var enabledPath = Path.Combine(root, "enabled");
        var offPath = Path.Combine(root, "off");
        var conflictPath = Path.Combine(root, "conflict");
        const string source = "GameData/ItemGeneratorPrototypes.cfg";
        try
        {
            var off = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            new CfgPatchWriterService().Write(off, Catalog, null, offPath);
            Check(!File.Exists(OutputPath(offPath, source)),
                "Extra Gear OFF must not patch existing authored weapon slots.");

            var on = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            var toggle = on.AllParameters.Single(x => x.Id == "loot.stashGearEnabled");
            Check(toggle.IsToggle && !toggle.CurrentBoolean, "Extra Gear master must be OFF by default.");
            toggle.CurrentBoolean = true;
            // All six new gear selectors are still OFF, but existing ordinary
            // authored weapons must nevertheless disappear from eligible stashes.
            var coverage = on.AllParameters.Single(x => x.Id == "loot.stashGearCoveragePercent");
            Check(coverage.CurrentNumber == 0 && coverage.IsControlEnabled,
                "Enabled Extra Gear must activate a 0-percent coverage control.");

            var result = new CfgPatchWriterService().Write(on, Catalog, null, enabledPath);
            var file = OutputPath(enabledPath, source);
            Check(File.Exists(file) && result.EditCount >= 13,
                "Extra Gear ON must write the original weapon removal BPatch.");
            var text = File.ReadAllText(file);
            var removed = Regex.Matches(text,
                @"^\s*\[0\]\s*:\s*removenode\s*$", RegexOptions.Multiline);
            Check(removed.Count == 13,
                $"Expected 13 exact authored regular weapon removals, got {removed.Count}.");
            var regularStashes = new[]
            {
                "07727ED446A8EB9D0F56B3ABB9542CAD",
                "0CC8DAA64C554EF5C010439FE1CC448B",
                "393A3DB04B0C6906EBF05299C8E3DEEE",
                "4AB2B2CF48D0FC16B2E853BF27922273",
                "837831724DFAE2B9000E369F7D767BA3",
                "8E3157704F88075AAB9F519551CDA57D",
                "91D632284EAEDA16F6CD7098A676611F",
                "A3B04A9949CA27AA3E62FD9F3CD08ECD",
                "A4D6A1EA48DDDEE35883379DFFD93F81",
                "B3F81A794CB50D8DD300F794E6FDAF25",
                "BB1EF91D4CEC1424FF522FBD6DCA3148",
                "C59BE52D481BCA2E1EB1CE816B67EF71",
                "E67E4BD743B8868C0D9715826155DA1D"
            };
            Check(regularStashes.Length == 13 && regularStashes.All(id =>
                Regex.IsMatch(text,
                    @"(?m)^" + @"\s*[^\r\n]*_" + id + @"\s*:\s*struct\.begin\s*\{bpatch\}",
                    RegexOptions.CultureInvariant)),
                "An approved original weapon generator was not patched.");
            Check(!text.Contains("1CBBBE27428A1766B7F911863C044833", StringComparison.Ordinal)
                && !text.Contains("464E8FB14AEEC7B154602AB22BEA1EBC", StringComparison.Ordinal),
                "Reserved Trophy or protected STC Malachite generator must remain untouched.");

            // Extra Stash Gear and Shuffle Loose Weapons are independent:
            // toggling one never changes the other, and both ON builds.
            var both = new MainViewModel(Catalog) { SelectedReferenceDifficulty = "Veteran" };
            var bothGear = both.AllParameters.Single(x => x.Id == "loot.stashGearEnabled");
            var bothShuffle = both.AllParameters.Single(x => x.Id == "loot.worldWeaponShuffle");
            Check(!bothGear.CurrentBoolean && !bothShuffle.CurrentBoolean,
                "Extra Gear and World Weapon Shuffle must initialize OFF.");
            bothGear.CurrentBoolean = true;
            bothShuffle.CurrentBoolean = true;
            Check(bothGear.CurrentBoolean && bothShuffle.CurrentBoolean,
                "Enabling World Weapon Shuffle must not turn Extra Stash Gear OFF.");
            bothShuffle.CurrentBoolean = false;
            bothShuffle.CurrentBoolean = true;
            bothGear.CurrentBoolean = false;
            bothGear.CurrentBoolean = true;
            Check(bothGear.CurrentBoolean && bothShuffle.CurrentBoolean,
                "Re-toggling either feature must leave the other unchanged.");

            // Preset round-trip keeps both ON (save normalization no longer
            // drops Shuffle Loose Weapons).
            Directory.CreateDirectory(conflictPath);
            var presetPath = Path.Combine(conflictPath, "both-on.json");
            new PresetService().Save(both.CreatePresetFile("both-on"), presetPath);
            var reloaded = new MainViewModel(Catalog);
            reloaded.ApplyPresetFromPath(presetPath);
            Check(reloaded.AllParameters.Single(x => x.Id == "loot.stashGearEnabled").CurrentBoolean
                  && reloaded.AllParameters.Single(x => x.Id == "loot.worldWeaponShuffle").CurrentBoolean,
                "Extra Gear + World Weapon Shuffle must survive preset save/load.");

            // Writer: Extra Gear owns its 13 authored stash weapon slots; the
            // shuffle neither re-fills nor re-removes them.
            var bothOut = Path.Combine(conflictPath, "out");
            new CfgPatchWriterService().Write(both, Catalog, null, bothOut);
            var bothText = File.ReadAllText(OutputPath(bothOut, source));
            foreach (var id in regularStashes)
            {
                var block = Regex.Match(bothText,
                    @"(?ms)^[^\r\n]*_" + id + @"\s*:\s*struct\.begin\s*\{bpatch\}.*?^struct\.end",
                    RegexOptions.CultureInvariant).Value;
                Check(block.Length > 0, "Extra Gear generator missing with shuffle ON: " + id);
                Check(Regex.Matches(block, @"^\s*\[0\]\s*:\s*removenode\s*$", RegexOptions.Multiline).Count == 1
                      && !block.Contains("ItemPrototypeSID", StringComparison.Ordinal),
                    "World Weapon Shuffle edited an Extra Gear-owned stash slot: " + id);
            }
            Console.WriteLine("PASS Extra Gear: 13 safe authored weapons removed only when enabled; protected entries excluded; independent of World Weapon Shuffle (UI, preset round-trip, writer slot ownership).");
        }
        finally
        {
            if (Keep is null && Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }
}
