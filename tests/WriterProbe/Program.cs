using TrueCustomDifficulty.Models;
using TrueCustomDifficulty.Services;
using TrueCustomDifficulty.ViewModels;

var catalog = new ParameterCatalogService().Load();
if (args.Length > 2 && args[0] == "--tracker")
{
    // --tracker <localAppData> <modsFolder> [save]: ModSetTrackerService check.
    var tracker = new TrueCustomDifficulty.Services.ModSetTrackerService(args[1]);
    if (args.Length > 3 && args[3] == "save")
        tracker.Save(args[2], TrueCustomDifficulty.Services.ModSetTrackerService.Scan(args[2]));
    var scan = TrueCustomDifficulty.Services.ModSetTrackerService.Scan(args[2]);
    Console.WriteLine("scan: " + string.Join(", ", scan));
    foreach (var st in TrueCustomDifficulty.Services.CfgPatchWriterService.DetectSupportedMods(args[2]))
        Console.WriteLine($"  {st.State,-10} {st.Mod.Name,-22} {st.Mod.Use} [{string.Join(", ", st.Missing)}]");
    var changes = tracker.Changes(args[2]);
    Console.WriteLine(changes is null ? "no change" :
        "added: " + string.Join(", ", changes.Value.Added) + " | removed: " + string.Join(", ", changes.Value.Removed) + " | updated: " + string.Join(", ", changes.Value.Updated));
    return;
}
if (args.Length > 0 && args[0] == "--stress")
{
    foreach (var mode in new[] { "max", "min", "mid" })
    foreach (var dlc in new[] { true, false })
    {
        CfgPatchWriterService.Probe.Events.Clear();
        var vm = new MainViewModel(catalog) { SelectedReferenceDifficulty = "Veteran" };
        foreach (var p in vm.AllParameters.Where(p => p.Definition.Tab is "loot" or "stashes"))
        {
            if (p.IsToggle) p.CurrentBoolean = true;
        }
        foreach (var p in vm.AllParameters.Where(p => p.Definition.Tab is "loot" or "stashes" && p.IsSlider))
        {
            if (!p.IsControlEnabled) continue;
            var v = mode == "max" ? p.Maximum : mode == "min" ? p.Minimum : (p.Minimum + p.Maximum) / 2.0;
            try { p.SnapCurrentNumberToMarker(v); } catch { }
        }
        var outDir = Path.GetTempPath() + "/tcd-probe-stress/" + mode + (dlc ? "-dlc" : "-base");
        if (Directory.Exists(outDir)) Directory.Delete(outDir, true);
        try
        {
            var r = new CfgPatchWriterService().Write(vm, catalog, dlc ? new GameInstallInfo { HasDlc1 = true, SupportsRoamingGuideEconomy = true } : new GameInstallInfo { SupportsRoamingGuideEconomy = true }, outDir, Environment.GetEnvironmentVariable("TCD_PROBE_MODS"));
            Console.WriteLine($"## stress-{mode} dlc={dlc}: files={r.FileCount} edits={r.EditCount} params={r.ParameterCount}");
        }
        catch (Exception e) { Console.WriteLine($"## stress-{mode} dlc={dlc}: EXCEPTION {e.GetType().Name}: {e.Message}"); }
        foreach (var ev in CfgPatchWriterService.Probe.Events)
            Console.WriteLine("EV\tstress-" + mode + "\t" + dlc + "\t" + ev);
    }
    return;
}
var presets = args.Length > 0 ? args : Directory.GetFiles("obj/src/Presets", "*.json");
var summary = new Dictionary<string, int>();
foreach (var path in presets)
{
    foreach (var dlc in new[] { true, false })
    {
        CfgPatchWriterService.Probe.Events.Clear();
        var vm = new MainViewModel(catalog);
        vm.ApplyPresetFromPath(path);
        vm.WorldModItemsEnabled = false; vm.CorpseModItemsEnabled = false;
        // TCD_PROBE_MODITEMS="world,corpse" (e.g. 0.9,0.8) turns MOD ITEMS on.
        var modItems = Environment.GetEnvironmentVariable("TCD_PROBE_MODITEMS");
        if (!string.IsNullOrWhiteSpace(modItems))
        {
            var parts = modItems.Split(',');
            vm.WorldModItemsEnabled = true; vm.CorpseModItemsEnabled = true;
            vm.WorldModItemsRemoval = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            vm.CorpseModItemsRemoval = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
        }
        var outDir = Path.Combine(Path.Combine(Path.GetTempPath(), "tcd-probe"), Path.GetFileNameWithoutExtension(path) + (dlc ? "-dlc" : "-base"));
        if (Directory.Exists(outDir)) Directory.Delete(outDir, true);
        try
        {
            var r = new CfgPatchWriterService().Write(vm, catalog, dlc ? new GameInstallInfo { HasDlc1 = true, SupportsRoamingGuideEconomy = true } : new GameInstallInfo { SupportsRoamingGuideEconomy = true }, outDir, Environment.GetEnvironmentVariable("TCD_PROBE_MODS"));
            Console.WriteLine($"## {Path.GetFileName(path)} dlc={dlc}: files={r.FileCount} edits={r.EditCount} params={r.ParameterCount} events={CfgPatchWriterService.Probe.Events.Count}");
        }
        catch (Exception e) { Console.WriteLine($"## {Path.GetFileName(path)} dlc={dlc}: EXCEPTION {e.GetType().Name}: {e.Message}"); }
        foreach (var ev in CfgPatchWriterService.Probe.Events)
            Console.WriteLine("EV\t" + Path.GetFileName(path) + "\t" + dlc + "\t" + ev);
    }
}
