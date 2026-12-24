# Game 2.1.5 vs 2.1 — CFG diff (2026-12-24)

Compared the full decoded CFG dumps of 2.1 (identical to the repo's 2.1 baseline dump) and 2.1.5, GameData plus DLCGameData/DLC1.

| File | Change |
|---|---|
| `GameData/WeatherSelectionPrototypes.cfg` | Additions only: 10 new `Custom0`–`Custom9` weather entries per selection block, all with `BlendWeight = 0` (never picked). No existing line changed. |
| `DLCGameData/DLC1/WeatherSelectionPrototypes.cfg` | The same `Custom0`–`Custom9` additions. |
| `GameData/WeatherTypePrototypes.cfg` | New file: weather type flags (storm, rain, emission role, underground). |
| `GameData/InputMappingContextPrototypes.cfg` | New `IMC_ModioMuteUserList` (mod.io UI). |

Nothing else changed: SpawnActor, ItemGenerator, Trade, Difficulty, Emission, BoolProvider, AIGlobals and every other prototype file is byte-identical.

## Impact on TCD

None. TCD writes none of these files: Emission / Storm frequency use `DifficultyPrototypes.cfg`, and the emission window uses `EmissionPrototypes.cfg`. `audit_zone_timers.py --game/--dlc` gives the same result on 2.1.5 as on 2.1, including the existing 300 s Emission weather window in WeatherSelection. All stash, generator and relocation manifests stay valid. A mod built with TCD for 2.1 applies unchanged to 2.1.5.
