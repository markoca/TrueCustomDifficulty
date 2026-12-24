#!/bin/bash
# Headless writer probe. Builds the real CfgPatchWriterService with an
# instrumented PatchNode and runs it on presets (default: the 12 factory
# profiles, base + DLC1) or on a stress pass over every loot/stash control.
#   tests/WriterProbe/run.sh                    # factory profiles
#   tests/WriterProbe/run.sh my.json other.json # own presets
#   tests/WriterProbe/run.sh --stress           # all loot/stash toggles ON, sliders max/min/mid
# Prints a summary of collision events; full log in obj/probe.log.
set -e
cd "$(dirname "$0")"
python3 instrument.py
dotnet build -nologo -v q WriterProbe.csproj >/dev/null
dotnet bin/Debug/net10.0/WriterProbe.dll "$@" > obj/probe.log 2>&1 || true
grep "^##" obj/probe.log
echo "--- events (kind / writer) ---"
grep "^EV" obj/probe.log | awk -F'\t' '{print $4"\t"$5}' | sort | uniq -c | sort -rn
echo "--- dropped bpatch roots by creating writer ---"
grep "^EV" obj/probe.log | grep DROP_ROOT | awk -F'\t' '{print $7}' | sed 's/; keys=.*//' | sort | uniq -c
