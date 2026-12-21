using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TrueCustomDifficulty.Services;

// Removal writers (crates, loose loot, armor, optics, artifacts, F1 boxes)
// write one "<ActorSID> : removenode" file per actor under
// <scope>/SpawnActorPrototypes/WorldMap_WP. Redirect writers (stash tiers,
// destructible ammo/grenade) independently BPatch the same actors in
// <scope>/SpawnActorPrototypes.cfg. The removal wins; the leftover BPatch
// would only point at a root that no longer exists, so drop it.
public sealed partial class CfgPatchWriterService
{
    private static readonly Regex RemovedActorLine =
        new(@"^\s*(\S+)\s*:\s*removenode\s*$", RegexOptions.Compiled | RegexOptions.Multiline);

    private static int DropBpatchesOnRemovedActors(
        string outputRoot, IDictionary<string, PatchDocument> documents)
    {
        var dropped = 0;
        foreach (var scope in new[] { "GameData", "DLCGameData/DLC1" })
        {
            var mapDir = Path.Combine(outputRoot, "Stalker2", "Content", "GameLite",
                scope.Replace('/', Path.DirectorySeparatorChar),
                "SpawnActorPrototypes", "WorldMap_WP");
            var key = scope + "/SpawnActorPrototypes.cfg";
            if (!Directory.Exists(mapDir) || !documents.TryGetValue(key, out var document))
                continue;
            foreach (var file in Directory.EnumerateFiles(mapDir, "*.cfg", SearchOption.AllDirectories))
                foreach (Match m in RemovedActorLine.Matches(File.ReadAllText(file)))
                    if (document.RemoveBpatchRoot(m.Groups[1].Value))
                        dropped++;
        }
        return dropped;
    }
}
