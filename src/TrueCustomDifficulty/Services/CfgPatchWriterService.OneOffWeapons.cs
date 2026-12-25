using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// One-off weapon spots (part of Shuffle Loose Weapons).
//
// Data/one-off-weapon-slot-manifest.csv (tools/build_one_off_weapon_manifest.py)
// lists 33 hand-placed or quest-filled single containers whose fixed generator
// holds exactly one regular-pool weapon: quest-filled stashes (EQ66 car bag,
// Scar, Akopan ...), quest bodies, story stashes placed in the world (E03
// Roosevelt / Shah, E11 Dark ...), DLC1 story stashes and special stashes (X19,
// CNPP, Iron Forest). The builder rejects any spot whose quest names that
// weapon by SID, and NPC loadouts / unique weapons are never in it.
//
// Only while SHUFFLE LOOSE WEAPONS is ON and GUNS TO FIND > 0%: the weapons
// are PERMUTED among these spots, so every one of them still appears
// somewhere. Pistols trade with pistols, primaries with primaries, same tier
// (a tier with a single spot is grouped with its neighbour tier). The spot's
// own ammo becomes the new weapon's caliber (same variant letter, else D,
// count scaled by magazine size), its own weapon-specific magazine becomes
// the new weapon's or rolls nothing, and authored weapon-specific upgrades
// are removed. Everything else in the container stays vanilla.
public sealed partial class CfgPatchWriterService
{
    private const string OneOffWeaponResource = "TrueCustomDifficulty.Data.one-off-weapon-slot-manifest.csv";

    private sealed record OneOffWeaponRow(
        string Group, string Scope, string GeneratorSid, string Role, string NodePath,
        string ItemSid, string Family, string Tier, string Caliber, string MinCount, string MaxCount, bool Upgrades);

    private static readonly Dictionary<string, string> OneOffWeaponCaliber = new(StringComparer.Ordinal)
    {
        ["GunPM_HG"] = "A918", ["GunUDP_HG"] = "A045", ["GunAK74_ST"] = "A545", ["GunAKU_PP"] = "A545",
        ["GunViper_PP"] = "A919", ["GunObrez_SG"] = "A012", ["GunTOZ_SG"] = "A012", ["GunMark_SP"] = "A762NATO",
        ["GunKora_HG"] = "A045", ["GunM10_HG"] = "A045", ["GunFora_ST"] = "A545", ["GunG37_ST"] = "A556",
        ["GunGvintar_ST"] = "A939", ["GunM16_ST"] = "A556", ["GunBucket_PP"] = "A918", ["GunFora230_PP"] = "A919",
        ["GunM860_SG"] = "A012", ["GunSVDM_SP"] = "A762Sniper", ["GunSKP_DMR"] = "A762Sniper",
        ["GunPKP_MG"] = "A762Sniper", ["GunAPB_HG"] = "A918", ["GunRhino_HG"] = "A939", ["GunArev_ST"] = "A556",
        ["GunGrim_ST"] = "A939", ["GunLavina_ST"] = "A939", ["GunIntegral_PP"] = "A919", ["GunZubr_PP"] = "A919",
        ["GunSPSA_SG"] = "A012", ["GunM701_SP"] = "A762NATO", ["GunGP3A_DMR"] = "A762NATO",
        ["GunDnipro_ST"] = "A545", ["GunKharod_ST"] = "A556", ["GunD12_SG"] = "A012", ["GunRam2_SG"] = "A012",
        ["GunSVU_SP"] = "A762Sniper"
    };

    // Native ammo variants (ItemPrototypes.cfg) and a typical load per caliber.
    private static readonly Dictionary<string, (string Variants, int Load)> OneOffAmmo = new(StringComparer.Ordinal)
    {
        ["A918"] = ("DA", 30), ["A045"] = ("DAE", 30), ["A919"] = ("DA", 30), ["A545"] = ("DAE", 30),
        ["A939"] = ("DASE", 30), ["A556"] = ("DASE", 30), ["A012"] = ("DAE", 10),
        ["A762Sniper"] = ("DAS", 20), ["A762NATO"] = ("DAS", 20)
    };

    // Weapon-specific magazines that exist as items (ItemPrototypes.cfg).
    private static readonly HashSet<string> OneOffMagazines = new(StringComparer.Ordinal)
    {
        "GunAK74_MagIncreased", "GunAK_MagPaired", "GunAPB_MagIncreased", "GunBucket_MagIncreased",
        "GunD12_MagIncreased", "GunD12_MagLarge", "GunD12_MagPaired", "GunDnipro_MagPaired",
        "GunFora230_MagIncreased", "GunFora_MagIncreased", "GunGP3A_MagIncreased", "GunGP3A_MagLarge",
        "GunGrim_MagIncreased", "GunGrim_MagLarge", "GunGvintar_MagIncreased", "GunIntegral_MagIncreased",
        "GunKharod_MagPaired", "GunKora_MagIncreased", "GunLavina_MagIncreased", "GunM10_MagIncreased",
        "GunM16_MagIncreased", "GunM860_MagLarge", "GunMark_MagIncreased", "GunPKP_MagIncreased",
        "GunPKP_MagLarge", "GunPM_MagIncreased", "GunSKP_MagIncreased", "GunSVU_MagIncreased",
        "GunUDP_MagIncreased", "GunViper_MagIncreased", "GunZubr_MagIncreased"
    };

    private static IReadOnlyList<OneOffWeaponRow> LoadOneOffWeaponRows()
    {
        var rows = ReadStashCsv(OneOffWeaponResource, 12).Select(r => new OneOffWeaponRow(
            r[0], r[1], r[2], r[3], r[4], r[5], r[6], r[7], r[8], r[9], r[10], r[11] == "1")).ToList();
        var weapons = rows.Where(x => x.Role == "weapon").ToList();
        if (weapons.Count != 33
            || weapons.Select(x => x.GeneratorSid).Distinct(StringComparer.Ordinal).Count() != 33
            || weapons.Any(x => !OneOffWeaponCaliber.TryGetValue(x.ItemSid, out var c) || c != x.Caliber)
            || rows.Count(x => x.Role == "ammo") != 20 || rows.Count(x => x.Role == "magazine") != 2)
            throw new InvalidDataException("One-off weapon spot manifest drifted.");
        return rows;
    }

    private static int WriteOneOffWeaponSpots(
        IReadOnlyDictionary<string, ParameterViewModel> allById,
        bool hasDlc1,
        IDictionary<string, PatchDocument> documents)
    {
        var shuffleOn = allById.TryGetValue("loot.worldWeaponShuffle", out var toggle)
                        && toggle.IsToggle && toggle.CurrentBoolean;
        var density = allById.TryGetValue("loot.worldWeaponDensity", out var d) ? d.CurrentNumber : 1.0;
        if (!shuffleOn || density <= 0.0)
            return 0;

        var rows = LoadOneOffWeaponRows().Where(x => IsScopeApplicable(x.Scope, hasDlc1)).ToList();
        var spots = rows.Where(x => x.Role == "weapon").ToList();
        var rng = new Random(RandomNumberGenerator.GetInt32(int.MaxValue));

        // Compatibility groups: slot type, then tier; a single-spot tier joins
        // the nearest tier group of the same slot type.
        static int Tier(string t) => t[1] - '0';
        var assignment = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var slotType in spots.GroupBy(x => x.Family == "Pistol"))
        {
            var byTier = slotType.GroupBy(x => Tier(x.Tier)).OrderBy(g => g.Key)
                .Select(g => g.ToList()).ToList();
            var groups = new List<List<OneOffWeaponRow>>();
            foreach (var tier in byTier)
            {
                if (groups.Count > 0 && (tier.Count < 2 || groups[^1].Count < 2))
                    groups[^1].AddRange(tier);
                else
                    groups.Add(tier.ToList());
            }
            foreach (var group in groups)
            {
                var weapons = group.Select(x => x.ItemSid).ToList();
                // Best of a few random permutations: fewest spots keeping their own SID.
                List<string>? best = null;
                var bestSame = int.MaxValue;
                for (var attempt = 0; attempt < 64 && bestSame > 0; attempt++)
                {
                    var p = weapons.OrderBy(_ => rng.Next()).ToList();
                    var same = p.Where((w, i) => w == weapons[i]).Count();
                    if (same < bestSame) { best = p; bestSame = same; }
                }
                for (var i = 0; i < group.Count; i++)
                    assignment[group[i].GeneratorSid] = best![i];
            }
        }

        var document = GetDocument(documents, "GameData/ItemGeneratorPrototypes.cfg");
        var edits = 0;
        foreach (var spot in spots)
        {
            var newWeapon = assignment[spot.GeneratorSid];
            if (newWeapon == spot.ItemSid)
                continue;
            var path = spot.NodePath.Split('/');
            document.AddAssignment(spot.GeneratorSid, path, "ItemPrototypeSID", newWeapon);
            edits++;
            if (spot.Upgrades)
            {
                document.AddRemovalNode(spot.GeneratorSid, path, "Upgrades");
                edits++;
            }

            var newCaliber = OneOffWeaponCaliber[newWeapon];
            foreach (var ammo in rows.Where(x => x.Role == "ammo" && x.GeneratorSid == spot.GeneratorSid))
            {
                if (newCaliber == spot.Caliber)
                    continue;
                var letter = ammo.ItemSid[^1].ToString();
                var (variants, load) = OneOffAmmo[newCaliber];
                var newAmmo = newCaliber + (variants.Contains(letter, StringComparison.Ordinal) ? letter : "D");
                var oldLoad = OneOffAmmo[spot.Caliber].Load;
                string Scale(string raw) => Math.Max(1, (int)Math.Round(
                    int.Parse(raw, CultureInfo.InvariantCulture) * (double)load / oldLoad,
                    MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture);
                var ammoPath = ammo.NodePath.Split('/');
                document.AddAssignment(spot.GeneratorSid, ammoPath, "ItemPrototypeSID", newAmmo);
                document.AddAssignment(spot.GeneratorSid, ammoPath, "MinCount", Scale(ammo.MinCount));
                document.AddAssignment(spot.GeneratorSid, ammoPath, "MaxCount", Scale(ammo.MaxCount));
                edits += 3;
            }

            foreach (var mag in rows.Where(x => x.Role == "magazine" && x.GeneratorSid == spot.GeneratorSid))
            {
                var suffix = mag.ItemSid[(mag.ItemSid.IndexOf('_') + 1)..];
                var baseName = newWeapon[..newWeapon.LastIndexOf('_')];
                var candidate = newWeapon is "GunAK74_ST" or "GunAKU_PP" && suffix == "MagPaired"
                    ? "GunAK_MagPaired"
                    : baseName + "_" + suffix;
                var magPath = mag.NodePath.Split('/');
                if (OneOffMagazines.Contains(candidate))
                    document.AddAssignment(spot.GeneratorSid, magPath, "ItemPrototypeSID", candidate);
                else
                    document.AddAssignment(spot.GeneratorSid, magPath, "Chance", "0");
                edits++;
            }
        }
        return edits;
    }
}
