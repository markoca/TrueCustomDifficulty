#!/usr/bin/env python3
"""Build top-gear-delay-manifest.csv from decoded 2.1 CFGs.

Usage: python3 tools/build_top_gear_delay_manifest.py BASE_GameData_DIR DLC1_DIR
Every row is checked against the dump: the edited struct must exist and hold
the expected original value. Any drift stops the build.
"""
import csv
import re
import sys
from pathlib import Path

OUT = Path(__file__).resolve().parents[1] / "src/TrueCustomDifficulty/Data/top-gear-delay-manifest.csv"
ACT, GEN, NODE = "SpawnActorPrototypes.cfg", "ItemGeneratorPrototypes.cfg", "QuestNodePrototypes.cfg"
W = "/Game/_Stalker_2/weapons/"
MESH = {
    "GunM860_SG": f"StaticMesh'{W}shotgun/SM_shg_m86000/SM_m86000.SM_m86000'",
    "GunM860_SG/Skeletal": "SkeletalMesh'/Game/_STALKER2/SkeletalMeshes/weapons/shg/m86000/SK_m86000.SK_m86000'",
    "GunKora_HG": f"StaticMesh'{W}pistol/pt_kora/SM_kora.SM_kora'",
    "GunGvintar_ST": f"StaticMesh'{W}sniper_riffle/sr_gvintar0/SM_gvintar0.SM_gvintar0'",
    "GunFora230_PP": f"StaticMesh'{W}pistol_mashine_gun/smg_fora230/SM_Fora230.SM_Fora230'",
    "GunArev_ST": f"StaticMesh'{W}sturm_riffle/st_arev/SM_Wpn_Arev_StaticMesh.SM_Wpn_Arev_StaticMesh'",
}
P0 = "ItemGenerator/[{0}]/PossibleItems/[0]"
rows = []


def add(change, owner, scope, name, proto, path, key, old, new, op="set"):
    rows.append([change, owner, scope, name, proto, path, key, old, new, op])


def gen(change, proto, index, old, new, owner="", scope="base"):
    add(change, owner, scope, GEN, proto, P0.format(index), "ItemPrototypeSID", old, new)


def actor(change, scope, sid, old, new, mesh=None):
    add(change, "", scope, ACT, sid, "", "SpawnedPrototypeSID", old, new)
    add(change, "", scope, ACT, sid, "", "ItemSID", old, new)
    add(change, "", scope, ACT, sid, "", "MeshPath", "*", MESH[mesh or new])


# Ordinary stashes. owner = the optional shuffle/gear feature that takes the
# same slot over when it is ON (this change is then skipped).
gen("stash-seva", "Promzona_StorageontheHill_StashGenerator6_B7D42B0E4B38CF5EA07443A6F7B576A3", 1,
    "SEVA_Neutral_Armor", "Zorya_Neutral_Armor")
gen("stash-apb", "Promzona_\u04255Lab_StashGenerator3_837831724DFAE2B9000E369F7D767BA3", 1,
    "GunAPB_HG", "GunKora_HG", "weapon")
gen("stash-gp3a", "IronForestStash_AA1A846B4EF10FF3806EF6B25CFD5614", 0,
    "GunGP3A_DMR", "GunM701_SP", "", "dlc1:base")
# Optics trade places with a lower optic of an allowed region; none is lost.
gen("optic-lesser-zone", "LesserZone_NorthernCheckpoint_StashGenerator1_CE3C517D422A62D2F61ECA9A396D06C9", 1,
    "RU_X4Scope_1", "EN_GoloScope_1", "attachment")
gen("optic-lesser-zone", "Wild_Island_AzimuthStation_StashGenerator4_0363359F46F9B92DBB1B709FCFA23C28", 1,
    "EN_GoloScope_1", "RU_X4Scope_1", "attachment")
gen("optic-rostok", "Rostok_VolkhovSAM_StashGenerator2_88D34BFA4BE526FEBBF2B4ABC6B38AE2", 1,
    "EN_X4Scope_1", "EN_X2Scope_1", "attachment")
gen("optic-rostok", "CementFactory_IntercomTower_StashGenerator3_0D4342DC44D4FB5A0824D8B70DDCA75D", 1,
    "EN_X2Scope_1", "EN_X4Scope_1", "attachment")
# Quest reward generators.
gen("e08-gauss", "E08_SQ01_reward_var8", 0, "GunGauss_SP", "GunM701_SP")
gen("e09-d12", "E09_MQ01_reward_var1", 0, "GunD12_SG", "GunSPSA_SG")
gen("e06-helmet", "E06_MQ04_PostCutsceneReward", 1, "Heavy_Svoboda_Helmet", "Heavy_Duty_Helmet")
g = "EQ164_QSBIG_LootStash"          # same 9x39 ammo; Grim-only upgrades go
gen("eq164-grim", g, 0, "GunGrim_ST", "GunGvintar_ST")
add("eq164-grim", "", "base", GEN, g, P0.format(0), "Upgrades", "*", "", "removeNode")
gen("eq164-grim", g, 2, "GunGrim_MagIncreased", "GunGvintar_MagIncreased")
g = "ARG01_QSBIG_SuperStash"         # Dnipro 5.45 -> Arev 5.56
gen("ancq27-superstash", g, 0, "GunDnipro_ST", "GunArev_ST")
add("ancq27-superstash", "", "base", GEN, g, P0.format(0), "Upgrades", "*", "", "removeNode")
add("ancq27-superstash", "", "base", GEN, g, P0.format(0), "Attaches", "*", "", "removeNode")
gen("ancq27-superstash", g, 1, "A545D", "A556D")
gen("ancq27-superstash", g, 2, "CArtifactLiquidStone", "CArtifactBouncyBall")
# Quest nodes that hand over one item.
for old, new in (("GunRam2_SG", "GunSPSA_SG"), ("GunD12_SG", "GunSPSA_SG"), ("GunKharod_ST", "GunArev_ST"),
                 ("GunDnipro_ST", "GunArev_ST"), ("GunSVU_SP", "GunM701_SP")):
    add("sq102-" + old, "", "base", NODE, "SQ102_ItemAdd_" + old, "", "ItemSID", old, new)
add("dlc-sq08-armor", "", "dlc1", NODE, "DLC01_SQ08_ItemAdd_Heavy_Svoboda_Armor", "", "ItemSID",
    "Heavy_Svoboda_Armor", "Battle_Svoboda_Armor")
# Guns lying in quest levels (mesh follows the item).
actor("seq09-apb", "base", "6FB66F63426204A5D4CFA99E85B01FAF", "GunAPB_HG", "GunKora_HG")
actor("seq09-grim", "base", "90008BA1477C2A8929696BB4990CC7CB", "GunGrim_ST", "GunGvintar_ST")
actor("seq09-spsa", "base", "C67814C34E5ADFC93A38168BA8C1A21C", "GuardGunSPSA_SG", "GunM860_SG")
s = "1C99D5E144CEE1FE79669DB7EB9DA10A"
actor("ancq103-integral", "base", s, "GunIntegral_PP", "GunFora230_PP")
add("ancq103-integral", "", "base", ACT, s, "", "UpgradeSID", "*", "")      # Integral-only upgrades
add("ancq103-integral", "", "base", ACT, s, "", "AttachmentSID", "*", "")
actor("e03-spsa", "base", "EBE4759E41FB4D81BF89AB9609DDCE46", "GunSPSA_SG", "GunM860_SG")
actor("e05-d12", "base", "867FD4094C67E752B02D77BB79EDA707", "GunD12_SG", "GunM860_SG", "GunM860_SG/Skeletal")
actor("dlc-sq06-rpg", "dlc1", "5902901C4207335A1CFDEE9212D85049", "GunRpg7_GL", "GunArev_ST")


def structs(path, wanted):
    found, name, stack = {}, None, []
    for raw in path.open(encoding="utf-8-sig", errors="replace"):
        line = raw.rstrip("\r\n")
        text = line.strip()
        if name is None:
            m = re.match(r"^(\S+) : struct\.begin", line)
            if m and m[1] in wanted:
                name, stack = m[1], []
                assert name not in found, "duplicate struct " + name
                found[name] = {}
            continue
        if text.startswith("struct.end"):
            if not stack:
                name = None
            else:
                stack.pop()
            continue
        m = re.match(r"^(\S+)\s*:\s*struct\.begin", text)
        if m:
            stack.append(m[1])
            found[name]["/".join(stack)] = "{}"
        elif "=" in text:
            key, value = text.split("=", 1)
            found[name]["/".join(stack + [key.strip()])] = value.strip()
    return found


def main():
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    roots = {"base": Path(sys.argv[1]), "dlc1": Path(sys.argv[2])}
    items = set()
    for root in roots.values():
        for line in (root / "ItemPrototypes.cfg").open(encoding="utf-8-sig", errors="replace"):
            m = re.match(r"^(\S+) : struct\.begin", line)
            if m:
                items.add(m[1])
    cache = {}
    for r in rows:
        scope = r[2].split(":")[-1]
        cache.setdefault((scope, r[3]), set()).add(r[4])
    data = {k: structs(roots[k[0]] / k[1], v) for k, v in cache.items()}
    for r in rows:
        change, _, scope, name, proto, path, key, old, new, op = r
        fields = data[(scope.split(":")[-1], name)].get(proto)
        assert fields, "missing " + proto
        actual = fields.get("/".join(filter(None, [path, key])))
        assert actual is not None, (proto, path, key, "missing")
        assert old == "*" or actual == old, (proto, key, actual, old)
        if op == "set" and key in ("ItemPrototypeSID", "ItemSID", "SpawnedPrototypeSID"):
            assert new in items, "unknown item " + new
        assert "," not in "".join(r)
    with OUT.open("w", encoding="utf-8", newline="") as f:
        w = csv.writer(f, lineterminator="\n")
        w.writerow("change,owner,scope,file,prototype,node_path,key,source_value,target_value,operation".split(","))
        for change, owner, scope, name, proto, path, key, old, new, op in rows:
            folder = "GameData/" if scope.endswith("base") else "DLCGameData/DLC1/"
            w.writerow([change, owner, "dlc1" if scope.startswith("dlc1") else "baseGame",
                        folder + name, proto, path, key, old, new, op])
    print(f"[OK] {len(rows)} edits, {len({r[0] for r in rows})} changes -> {OUT.name}")


if __name__ == "__main__":
    main()
