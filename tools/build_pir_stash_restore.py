#!/usr/bin/env python3
"""Build Data/pir-stash-restore.json: vanilla state of the stash actors and the
ammo / food / medical breakable boxes that Project Itemization Reborn's
StashRework pack rewrites.

PIR empties every stash actor (ItemGeneratorSettings -> PIR_StashEmpty),
clears StashPrototypeSID and turns most off (SpawnOnStart = false), then fills
a few at random through its own clue quests. TCD is in charge of stashes
(user decision, 2026-12-28): with PIR installed TCD writes these actors back
to vanilla, then its own stash writers apply on top. PIR's ClueVariable
(its clue quests) is kept.

Usage:
  build_pir_stash_restore.py DUMP_GAMEDATA PIR_STASHREWORK_OC_DIR [--check]

DUMP_GAMEDATA: folder with the 2.1 SpawnActorPrototypes.cfg.
PIR_STASHREWORK_OC_DIR: decoded ProjectItemizationReborn_StashRework_OC.pak.
"""
import json
import pathlib
import re
import sys

PACKAGES = [
    "ProjectItemizationReborn_StashRework_NC.pak",
    "ProjectItemizationReborn_StashRework_OC.pak",
]
RESTORED_FIELDS = ("SpawnOnStart", "StashPrototypeSID", "IsLootedOnDifficulties")
# Stashes (2026-12-28) and the ammo / food / medical breakable boxes PIR
# collapses and turns off (2026-12-28: TCD leads box removal, PIR is not asked).
# Misc crates are not restored here (their PIR pool is under MOD ITEMS WORLD).
FOLDERS = ("Stashes", "Ammo_Boxes", "FoodDrink_Boxes", "Medical_Boxes")
OUT = pathlib.Path(__file__).resolve().parents[1] / "src/TrueCustomDifficulty/Data/pir-stash-restore.json"
BEGIN = re.compile(r"^(\S+)\s*:\s*struct\.begin\s*(\{[^}]*\})?\s*$")


def parse(lines):
    root = {"a": [], "c": []}
    stack = [root]
    for raw in lines:
        line = raw.split("//", 1)[0].strip()
        if not line:
            continue
        m = BEGIN.match(line)
        if m:
            node = {"a": [], "c": []}
            stack[-1]["c"].append([m.group(1), node])
            stack.append(node)
        elif line == "struct.end":
            stack.pop()
        elif "=" in line:
            k, v = (x.strip() for x in line.split("=", 1))
            stack[-1]["a"].append([k, v])
    return root


def root_blocks(text, wanted):
    """Yield (sid, lines) for top-level roots whose SID is in wanted."""
    lines = text.splitlines()
    i = 0
    while i < len(lines):
        m = BEGIN.match(lines[i].strip()) if not lines[i][:1].isspace() else None
        if m and m.group(1) in wanted:
            depth, j = 0, i
            while True:
                s = lines[j].split("//", 1)[0].strip()
                if BEGIN.match(s):
                    depth += 1
                elif s == "struct.end":
                    depth -= 1
                    if depth == 0:
                        break
                j += 1
            yield m.group(1), lines[i + 1:j]
            i = j
        i += 1


def main():
    if len(sys.argv) < 3:
        raise SystemExit(__doc__)
    dump, pir = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
    pir_roots = {}
    for folder in FOLDERS:
        for f in sorted((pir / "SpawnActorPrototypes/WorldMap_WP" / folder).rglob("*.cfg")):
            for sid, body in root_blocks(f.read_text(encoding="utf-8-sig", errors="replace"), _All()):
                pir_roots[sid] = parse(body)
    vanilla = {}
    text = (dump / "SpawnActorPrototypes.cfg").read_text(encoding="utf-8-sig")
    for sid, body in root_blocks(text, set(pir_roots)):
        vanilla[sid] = parse(body)
    missing = sorted(set(pir_roots) - set(vanilla))
    if missing:
        raise SystemExit(f"{len(missing)} PIR stash actors not in the base-game dump, e.g. {missing[:3]}")
    actors = []
    for sid in sorted(pir_roots):
        v, p = vanilla[sid], pir_roots[sid]
        va, pa = dict(v["a"]), dict(p["a"])
        fields = [[k, va[k]] for k in RESTORED_FIELDS if k in va and pa.get(k, va[k]) != va[k]]
        igs = next((n for name, n in v["c"] if name == "ItemGeneratorSettings"), None)
        if igs is None:
            igs = {"a": [], "c": []}  # a few vanilla boxes have no generator
        actors.append({"sid": sid, "fields": fields, "igs": igs})
    data = json.dumps({"packages": PACKAGES, "actors": actors}, indent=1, ensure_ascii=False) + "\n"
    print(f"{len(actors)} stash / box actors; fields restored:",
          {k: sum(1 for a in actors if any(f[0] == k for f in a["fields"])) for k in RESTORED_FIELDS})
    if "--check" in sys.argv:
        if OUT.read_bytes() != data.encode("utf-8"):
            raise SystemExit("pir-stash-restore.json is out of date")
        print("OK")
        return
    OUT.write_text(data, encoding="utf-8", newline="\n")
    print("wrote", OUT)


class _All:
    def __contains__(self, _):
        return True


if __name__ == "__main__":
    main()
