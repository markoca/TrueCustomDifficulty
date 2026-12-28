#!/usr/bin/env python3
"""Build Data/mod-generator-branches.json from decoded mod generator CFGs.

Every supported mod adds its items the same way: a {bpatch} on a native
ItemGeneratorPrototypes root, then ItemGenerator {bpatch}, then one new named
branch (a full struct). TCD clones that inherit such a root by refkey do not
inherit that branch, so the writer re-creates it from this manifest.

Usage:
  build_mod_generator_branches.py SRC_DIR [--check]

SRC_DIR holds one folder per mod key below, each with the mod's decoded
ItemGeneratorPrototypes patch CFG (decoded from the mod's PAK with
pakread.py + ooz). No version or hash checks (user decision, 2026-12).
"""
import json
import pathlib
import re
import sys

MODS = [
    # key, display name, exact PAK set that must be installed, source CFG (relative to SRC_DIR/key)
    ("zonewatch", "ZoneWatch",
     ["ZoneWatchStalker2-Windows-NewContent.pak"],
     "Content/GameLite/GameData/ItemGeneratorPrototypes/zZST_FieldWatch110.cfg"),
    ("backpacks", "PointOfNoReturn-BackpacksPack",
     ["PointOfNoReturn-BackpacksPackStalker2-Windows-NewContent.pak",
      "PointOfNoReturn-BackpacksPackStalker2-Windows-OverrideContent.pak"],
     "zBackpackGeneratorPatch.cfg"),
    ("repair", "PointOfNoReturn-RepairSystem",
     ["PointOfNoReturn-RepairSystemStalker2-Windows-NewContent.pak",
      "PointOfNoReturn-RepairSystemStalker2-Windows-OverrideContent.pak"],
     "ItemGeneratorPrototypes/zRepairKitGeneratorPatch.cfg"),
    ("goggles", "PointOfNoReturn-ArGogglesPack",
     ["PointOfNoReturn-ArGogglesPackStalker2-Windows-NewContent.pak",
      "PointOfNoReturn-ArGogglesPackStalker2-Windows-OverrideContent.pak"],
     "ItemGeneratorPrototypes/zArGogglesGeneratorPatch.cfg"),
    ("knives", "PointOfNoReturn-KnivesPack",
     ["PointOfNoReturn-KnivesPackStalker2-Windows-NewContent.pak",
      "PointOfNoReturn-KnivesPackStalker2-Windows-OverrideContent.pak"],
     "ItemGeneratorPrototypes/zKnivesPackGeneratorsPatch.cfg"),
    ("sleeping", "PointOfNoReturn-SleepingBags",
     ["PointOfNoReturn-SleepingBagsStalker2-Windows-NewContent.pak",
      "PointOfNoReturn-SleepingBagsStalker2-Windows-OverrideContent.pak"],
     "ItemGeneratorPrototypes/zSleepingBagsGeneratorPatch.cfg"),
]

OUT = pathlib.Path(__file__).resolve().parents[1] / "src/TrueCustomDifficulty/Data/mod-generator-branches.json"
BEGIN = re.compile(r"^(\S+)\s*:\s*struct\.begin\s*(\{[^}]*\})?\s*$")
ASSIGN = re.compile(r"^(\S+)\s*=\s*(.*?)\s*$")


def parse(text):
    """Return a list of (name, opts, node); node = {"a": [[k, v]], "c": [[name, node]]}."""
    root = {"a": [], "c": []}
    stack = [root]
    meta = []
    for raw in text.replace("\r\n", "\n").split("\n"):
        line = raw.split("//", 1)[0].strip()
        if not line:
            continue
        m = BEGIN.match(line)
        if m:
            node = {"a": [], "c": []}
            stack[-1]["c"].append([m.group(1), node])
            meta.append((node, m.group(2) or ""))
            node["_o"] = m.group(2) or ""
            stack.append(node)
            continue
        if line == "struct.end":
            stack.pop()
            continue
        m = ASSIGN.match(line)
        if not m:
            raise SystemExit("unparsed line: " + raw)
        stack[-1]["a"].append([m.group(1), m.group(2)])
    if len(stack) != 1:
        raise SystemExit("unbalanced struct.begin/struct.end")
    return root


def resolve_stars(node):
    """[*] inside a new full struct appends: number them [0], [1], ..."""
    if node.pop("_o", "").strip():
        raise SystemExit("option inside a mod branch is not supported")
    n = 0
    for child in node["c"]:
        if child[0] == "[*]":
            child[0] = f"[{n}]"
            n += 1
        elif child[0].startswith("["):
            n = max(n, int(child[0][1:-1]) + 1)
        resolve_stars(child[1])
    return node


def main():
    if len(sys.argv) < 2:
        raise SystemExit(__doc__)
    src = pathlib.Path(sys.argv[1])
    mods = []
    for key, name, packages, rel in MODS:
        tree = parse((src / key / rel).read_text(encoding="utf-8-sig"))
        branches = {}
        for root_name, root in tree["c"]:
            if root.get("_o") != "{bpatch}":
                raise SystemExit(f"{name}: {root_name} is not a bpatch root")
            for gen_name, gen in root["c"]:
                if gen_name != "ItemGenerator" or gen.get("_o") != "{bpatch}" or gen["a"]:
                    raise SystemExit(f"{name}: {root_name}/{gen_name} has an unsupported shape")
                for branch_name, branch in gen["c"]:
                    if branch_name.startswith("[") or branch.get("_o"):
                        raise SystemExit(f"{name}: {root_name}/{branch_name} is not a new named branch")
                    # A repeated root/branch in one file: the later block wins (CFG merge order).
                    branches[(root_name, branch_name)] = resolve_stars(branch)
            if root["a"]:
                raise SystemExit(f"{name}: {root_name} edits native fields, not supported")
        mods.append({
            "name": name,
            "packages": packages,
            "branches": [{"root": r, "branch": b, "node": n} for (r, b), n in branches.items()],
        })
        print(f"{name}: {len(branches)} branches")
    data = json.dumps({"mods": mods}, indent=1, ensure_ascii=False) + "\n"
    if "--check" in sys.argv:
        if OUT.read_bytes() != data.encode("utf-8"):
            raise SystemExit("mod-generator-branches.json is out of date")
        print("OK")
        return
    OUT.write_text(data, encoding="utf-8", newline="\n")
    print("wrote", OUT)


if __name__ == "__main__":
    main()
