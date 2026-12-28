#!/usr/bin/env python3
"""Build Data/pir-generator-plan.json: everything TCD needs to put Project
Itemization Reborn (PIR) spawns under its own controls (2026-12-28).

User rule: TCD is in charge, PIR adapts. TCD scales PIR spawns with MOD ITEMS
WORLD / CORPSE, and whatever TCD removes stays removed.

Contents, per PIR pack (detected by its OC PAK in ~mods):
  branches     named branches PIR adds to native generator roots, with domain
               world / corpse / trader / faction (faction patches, never
               scaled) and the full branch tree
  replaced     native ItemGenerator [n] entries PIR replaces outright, with the
               resolved vanilla [n] tree (null when PIR adds a new index)
  packItems    PIR items PIR adds to native PackOfItems groups (loose loot)
  packLists    the complete item list of every such group / difficulty entry
  miscCrates   breakable crates PIR gives PIR_DestructableMiscPool, with the
               vanilla ItemGeneratorSettings (null = vanilla had none)

Usage:
  build_pir_generator_plan.py DUMP_GAMEDATA PIR_DECODED_DIR [--check]

PIR_DECODED_DIR holds one folder per pack (as decoded with pakcfg.py):
  2_PIR_ItemGenerators/ProjectItemizationReborn_ItemGenerators_OC/...
No version or hash checks (user decision).
"""
import json
import pathlib
import re
import sys

PACKS = [
    # key, OC PAK, decoded folder (relative), mount below GameData
    ("ItemGenerators", "ProjectItemizationReborn_ItemGenerators_OC.pak",
     "2_PIR_ItemGenerators/ProjectItemizationReborn_ItemGenerators_OC", ""),
    ("Detectors", "ProjectItemizationReborn_Detectors_OC.pak",
     "3_PIR_Detectors/ProjectItemizationReborn_Detectors_OC", ""),
    ("FactionPatches", "ProjectItemizationReborn_FactionPatches_OC.pak",
     "3_PIR_FactionPatches/ProjectItemizationReborn_FactionPatches_OC", "ItemGeneratorPrototypes/"),
    ("StashRework", "ProjectItemizationReborn_StashRework_OC.pak",
     "3_PIR_StashRework/ProjectItemizationReborn_StashRework_OC", ""),
]
# Quest / prologue generators PIR edits: out of scope for any control.
QUEST_ROOTS = {"E01_MQ01_PlayerItemGenerator", "E02_MQ01_PlayerItemGenerator", "Stash_SQ01_ValenokStash"}
MISC_POOL = "PIR_DestructableMiscPool"
FACTION_BRANCHES = {"PIR_Items_Patches"}
OUT = pathlib.Path(__file__).resolve().parents[1] / "src/TrueCustomDifficulty/Data/pir-generator-plan.json"
BEGIN = re.compile(r"^(\S+)\s*:\s*struct\.begin\s*(\{[^}]*\})?\s*$")


def parse(text):
    root = {"a": [], "c": [], "o": ""}
    stack = [root]
    for raw in text.replace("\r\n", "\n").split("\n"):
        line = raw.split("//", 1)[0].strip()
        if not line:
            continue
        m = BEGIN.match(line)
        if m:
            node = {"a": [], "c": [], "o": m.group(2) or ""}
            stack[-1]["c"].append([m.group(1), node])
            stack.append(node)
        elif line == "struct.end":
            stack.pop()
        elif "=" in line:
            k, v = (x.strip() for x in line.split("=", 1))
            stack[-1]["a"].append([k, v])
    return root


def clean(node):
    """Drop parse-only keys; [*] -> [0], [1] ...; fail on options inside."""
    if node.get("o", "").strip():
        raise SystemExit("struct option inside a copied tree: " + node["o"])
    n = 0
    out = {"a": node["a"], "c": []}
    for name, child in node["c"]:
        if name == "[*]":
            name = f"[{n}]"
        if name.startswith("[") and name[1:-1].isdigit():
            n = max(n, int(name[1:-1]) + 1)
        out["c"].append([name, clean(child)])
    return out


def child(node, name):
    return next((c for n, c in node["c"] if n == name), None)


def domain(root):
    if root.startswith(("DestructibleStash", "GamePass_Stash", "Stash_")):
        return "world"
    if "Trade" in root:
        return "trader"
    return "corpse"  # human NPC, zombie, quest NPC and mutant loot


def main():
    if len(sys.argv) < 3:
        raise SystemExit(__doc__)
    dump, pir = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
    vanilla = {name: node for name, node in parse(
        (dump / "ItemGeneratorPrototypes.cfg").read_text(encoding="utf-8-sig"))["c"]}

    def vanilla_index(root, index, depth=0):
        node = vanilla.get(root)
        if node is None or depth > 8:
            return None
        gen = child(node, "ItemGenerator")
        hit = child(gen, index) if gen else None
        if hit is not None:
            return clean(hit)
        m = re.search(r"refkey=([A-Za-z0-9_]+)", node["o"])
        return vanilla_index(m.group(1), index, depth + 1) if m else None

    packs, branches, replaced, pack_items, misc = [], {}, {}, [], []
    pack_lists = []
    for key, pak, folder, mount in PACKS:
        base = pir / folder
        if not base.is_dir():
            raise SystemExit("missing decoded pack: " + str(base))
        packs.append({"key": key, "package": pak})
        for f in sorted(base.rglob("*.cfg")):
            rel = mount + str(f.relative_to(base))
            text = f.read_text(encoding="utf-8-sig", errors="replace")
            if rel.startswith("ItemGeneratorPrototypes/") or rel.startswith("DynamicItemGenerator/"):
                for root, node in parse(text)["c"]:
                    if root in QUEST_ROOTS or "bpatch" not in node["o"]:
                        continue  # new PIR-owned roots (refkey) are not native
                    gen = child(node, "ItemGenerator")
                    if gen is None:
                        continue
                    for name, b in gen["c"]:
                        if name.startswith("["):
                            if not b["o"]:  # full struct: PIR replaces vanilla [n]
                                replaced[(root, name)] = {"pack": key, "root": root, "index": name,
                                                          "trader": domain(root) == "trader",
                                                          "vanilla": vanilla_index(root, name),
                                                          "pir": clean(b)}
                            continue
                        # Faction patches always drop (user decision): never scaled.
                        dom = "faction" if name in FACTION_BRANCHES else domain(root)
                        branches[(root, name)] = {"pack": key, "root": root, "branch": name,
                                                  "domain": dom, "node": clean(b)}
            elif rel.startswith("PackOfItemsGroupPrototypes/"):
                for group, node in parse(text)["c"]:
                    settings = child(node, "PackOfItemsSettings")
                    for diff, d in settings["c"]:
                        items = child(d, "Items")
                        # Whole list, so TCD rewrites it in full and never
                        # depends on an index (2026-12-28).
                        if any(dict(it["a"]).get("ItemPrototypeSID", "").startswith("PIR_") for _, it in items["c"]):
                            pack_lists.append({"pack": key, "group": group, "diff": diff,
                                               "items": [[i, clean(it)] for i, it in items["c"]]})
                        for idx, it in items["c"]:
                            a = dict(it["a"])
                            sid = a.get("ItemPrototypeSID", "")
                            if sid.startswith("PIR_"):
                                pack_items.append({"pack": key, "group": group, "diff": diff, "item": idx,
                                                   "sid": sid, "weight": a.get("Weight", "1")})
    # Misc crates (StashRework): PIR puts its own pool on breakable crates.
    sa = (dump / "SpawnActorPrototypes.cfg").read_text(encoding="utf-8-sig")
    crates = {}
    for f in sorted((pir / PACKS[3][2] / "SpawnActorPrototypes/WorldMap_WP/Misc_Crates").rglob("*.cfg")):
        for sid, node in parse(f.read_text(encoding="utf-8-sig", errors="replace"))["c"]:
            igs = child(node, "ItemGeneratorSettings")
            text = json.dumps(igs)
            if MISC_POOL in text:
                crates[sid] = None
    wanted = set(crates)
    lines = sa.splitlines()
    i = 0
    while i < len(lines):
        m = BEGIN.match(lines[i]) if lines[i][:1] not in (" ", "\t") else None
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
            node = parse("\n".join(lines[i:j + 1]))["c"][0][1]
            igs = child(node, "ItemGeneratorSettings")
            crates[m.group(1)] = clean(igs) if igs and igs["c"] else None
            i = j
        i += 1
    misc = [{"sid": s, "vanilla": crates[s]} for s in sorted(crates)]

    # Trade generators PIR appends with [*] (ItemGenerators OC TradePrototypes):
    # index = vanilla entry count; PIR's named branches of the appended root.
    pir_roots = {}
    for f in sorted(pir.rglob("*.cfg")):
        if "ItemGenerator" in str(f) or "DynamicItemGenerator" in str(f):
            for name, node in parse(f.read_text(encoding="utf-8-sig", errors="replace"))["c"]:
                gen = child(node, "ItemGenerator")
                if gen is not None:
                    pir_roots.setdefault(name, []).append(gen)
    trades = {n: node for n, node in parse((dump / "TradePrototypes.cfg").read_text(encoding="utf-8-sig"))["c"]}
    first_trade = next(iter(trades.values()))

    def trade_count(name, depth=0):
        node = trades.get(name) if name != "[0]" else first_trade
        if node is None or depth > 8:
            return 0
        tg = child(node, "TradeGenerators")
        if tg is not None:
            return len(tg["c"])
        m = re.search(r"refkey=([A-Za-z0-9_\[\]]+)", node["o"])
        return trade_count(m.group(1), depth + 1) if m else 0

    appended = []
    tp = pir / PACKS[0][2] / "TradePrototypes"
    for f in sorted(tp.rglob("*.cfg")):
        for trade, node in parse(f.read_text(encoding="utf-8-sig", errors="replace"))["c"]:
            tg = child(node, "TradeGenerators")
            for idx, entry in (tg["c"] if tg else []):
                if idx != "[*]":
                    raise SystemExit(f"{trade}: unexpected TradeGenerators {idx}")
                gen_sid = dict(entry["a"])["ItemGeneratorPrototypeSID"]
                trade_branches = []
                for gen in pir_roots.get(gen_sid, []):
                    trade_branches += [{"branch": n, "node": clean(b)} for n, b in gen["c"] if not n.startswith("[")]
                appended.append({"pack": "ItemGenerators", "trade": trade,
                                 "index": f"[{trade_count(trade)}]", "generator": gen_sid,
                                 "branches": trade_branches})

    # GiveCache once (2026-12-28): every generator PIR's clue quests fill a
    # stash from, with the vanilla spawn actors that use it. Generators that a
    # vanilla quest GiveCache or another generator also uses are left out.
    give = set()
    for f in sorted((pir / PACKS[3][2].replace("_OC", "_NC")).rglob("*.cfg")):
        if "QuestNodePrototypes" in str(f):
            give |= set(re.findall(r"QuestItemGeneratorSID\s*=\s*(\S+)",
                                   f.read_text(encoding="utf-8-sig", errors="replace")))
    vanilla_give = set(re.findall(r"QuestItemGeneratorSID\s*=\s*(\S+)",
                                  (dump / "QuestNodePrototypes.cfg").read_text(encoding="utf-8-sig")))
    sub_refs = set(re.findall(r"ItemGeneratorPrototypeSID\s*=\s*(\S+)",
                              (dump / "ItemGeneratorPrototypes.cfg").read_text(encoding="utf-8-sig")))
    users = {g: [] for g in give}
    for scope, path in (("baseGame", dump / "SpawnActorPrototypes.cfg"),
                        ("dlc1", dump.parent / "DLCGameData/DLC1/SpawnActorPrototypes.cfg")):
        if not path.exists():
            continue
        sid, stack = None, []
        for raw in path.read_text(encoding="utf-8-sig").splitlines():
            line = raw.split("//", 1)[0].strip()
            if not line:
                continue
            m = BEGIN.match(line)
            if m:
                if not stack:
                    sid = m.group(1)
                stack.append(m.group(1))
            elif line == "struct.end":
                stack.pop()
            elif line.startswith("PrototypeSID") and len(stack) == 5 and stack[1] == "ItemGeneratorSettings" \
                    and stack[3] == "ItemGenerators":
                g = line.split("=", 1)[1].strip()
                if g in users:
                    users[g].append([scope, sid, stack[2], stack[4]])
    give_cache = [{"generator": g, "users": users[g]} for g in sorted(give)
                  if g not in vanilla_give and g not in sub_refs and g in vanilla]

    data = {"packs": packs,
            "branches": list(branches.values()),
            "replaced": list(replaced.values()),
            "packItems": pack_items,
            "packLists": pack_lists,
            "miscPool": MISC_POOL,
            "miscCrates": misc,
            "appendedTrade": appended,
            "giveCache": give_cache}
    out = json.dumps(data, separators=(",", ":"), ensure_ascii=False) + "\n"
    from collections import Counter
    print("branches", Counter(b["domain"] for b in data["branches"]),
          "| replaced", len(data["replaced"]), "(no vanilla:", sum(r["vanilla"] is None for r in data["replaced"]), ")",
          "| packItems", len(pack_items), "| miscCrates", len(misc),
          "(vanilla generators:", sum(c["vanilla"] is not None for c in misc), ")",
          "| appendedTrade", [(a["trade"], a["index"], len(a["branches"])) for a in appended],
          "| giveCache", len(give_cache), "generators /", sum(len(g["users"]) for g in give_cache), "actor slots",
          "(left out:", len(give) - len(give_cache), ")")
    if "--check" in sys.argv:
        if OUT.read_bytes() != out.encode("utf-8"):
            raise SystemExit("pir-generator-plan.json is out of date")
        print("OK")
        return
    OUT.write_text(out, encoding="utf-8", newline="\n")
    print("wrote", OUT)


if __name__ == "__main__":
    main()
