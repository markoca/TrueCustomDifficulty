#!/usr/bin/env python3
"""Build zone-scarcity-story-manifest.csv from decoded 2.1 CFGs.

Quest coupons and hand-placed blue box items have no player-rank field in the
game files, so ZONE SCARCITY CURVE uses the rank the player holds at that point
of the story. Main quests: E01-E02 Newbie, E03-E06 Experienced, E07-E08 Veteran,
E09+ Master (rank changes: E02_MQ03, leaving SIRCAA in E06_MQ03_C01, E08_MQ04/05).
Everything else: story phase of its quest/region in zone_scarcity_story_phases.csv.

usage: build_zone_scarcity_manifest.py BASE_GameData_DIR DLC1_DIR
"""
import csv
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / "src/TrueCustomDifficulty/Data"
FILES = (("baseGame", "GameData/ItemGeneratorPrototypes.cfg", Path(sys.argv[1])),
         ("dlc1", "DLCGameData/DLC1/ItemGeneratorPrototypes.cfg", Path(sys.argv[2])))
phase = {(r["kind"], r["id"]): int(r["phase"])
         for r in csv.DictReader((ROOT / "tools/zone_scarcity_story_phases.csv").open(encoding="utf-8"))}


def rank_of(generator):
    quest = re.split(r"_(?:RSQ_)?reward", generator, flags=re.I)[0]
    main = re.match(r"E(\d\d)_", generator)
    if main:
        act = int(main.group(1))
        return 0 if act <= 2 else 1 if act <= 6 else 2 if act <= 8 else 3
    value = phase.get(("reward", generator)) or phase.get(("quest", quest))
    if value is None and quest.startswith("SQ04_"):
        value = phase.get(("quest", "SQ04"))
    return None if value is None else value - 1


out, skipped = [], []
for scope, file, folder in FILES:
    text = (folder / "ItemGeneratorPrototypes.cfg").read_text(encoding="utf-8-sig")
    for m in re.finditer(r"(?ms)^(\S+) : struct\.begin.*?^struct\.end", text):
        key, body = m.group(1), m.group(0)
        money = re.search(r"MoneyGenerator : struct\.begin(.*?)struct\.end", body, re.S)
        if not money or not re.search("reward", key, re.I):
            continue
        low, high = (re.search(rf"{name} = (\d+)", money.group(1)) for name in ("MinCount", "MaxCount"))
        if not low or not high or int(high.group(1)) == 0:
            continue
        rank = rank_of(key)
        if rank is None:
            skipped.append(key)
            continue
        out.append(["money", scope, file, key, rank, low.group(1), high.group(1)])
for row in csv.DictReader((DATA / "bluebox-fixed-item-manifest.csv").open(encoding="utf-8")):
    entry = ["bluebox", "dlc1" if row["scope"] == "dlc1" else "baseGame", row["file"],
             row["actor_sid"], phase[("bluebox", row["actor_sid"])] - 1, "", ""]
    if entry not in out:
        out.append(entry)
with (DATA / "zone-scarcity-story-manifest.csv").open("w", encoding="utf-8", newline="") as handle:
    writer = csv.writer(handle, lineterminator="\n")
    writer.writerow(["kind", "scope", "file", "id", "rank", "source_min", "source_max"])
    writer.writerows(out)
print(f"[OK] {sum(r[0] == 'money' for r in out)} coupon rewards, "
      f"{sum(r[0] == 'bluebox' for r in out)} blue boxes; skipped {skipped}")
