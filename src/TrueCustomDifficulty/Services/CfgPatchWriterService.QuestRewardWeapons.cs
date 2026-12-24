using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Services;

// Quest reward weapon swap (part of Shuffle Loose Weapons).
//
// Lesser Zone side quest EQ66 (Lihach, the bag in the car you fight an NPC
// over) fills its container through QuestNode
// EQ66_P_SetItemGenerator_BP_Stash_EQ66_LihachLoot with the fixed generator
// Stash_EQ66_LihachLoot: Medkit 1, Bandage 2, A545D x30, GunAKU_PP. While
// SHUFFLE LOOSE WEAPONS is ON and GUNS TO FIND is above 0%, the AKU is swapped
// for a random other T1 primary weapon, and its 30 rounds for one load of
// that weapon's own ammo. The medkit and bandages, the quest node and the
// generator SID stay vanilla. EQ66_QSBIG_Stash (same items) has no consumer
// in 2.1 / 2.1.5 and is left alone.
public sealed partial class CfgPatchWriterService
{
    private sealed record QuestRewardWeaponSlot(
        string GeneratorSid, string WeaponPath, string AmmoPath, string VanillaWeapon);

    // T1 primary weapons with a CFG-verified caliber
    // (WeaponGeneralSetupPrototypes AmmoCaliber) and their default ammo.
    // GunThreeLine_SP is excluded: no base WeaponGeneralSetup entry.
    private static readonly (string Weapon, string Ammo, int Count)[] QuestRewardT1Primaries =
    {
        ("GunAKU_PP", "A545D", 30),   // EAmmoCaliber::A545
        ("GunAK74_ST", "A545D", 30),  // EAmmoCaliber::A545
        ("GunViper_PP", "A919D", 30), // EAmmoCaliber::A919
        ("GunObrez_SG", "A012D", 10), // EAmmoCaliber::A012
        ("GunTOZ_SG", "A012D", 10)    // EAmmoCaliber::A012
    };

    private static readonly QuestRewardWeaponSlot[] QuestRewardWeaponSlots =
    {
        new("Stash_EQ66_LihachLoot",
            "ItemGenerator/[0]/PossibleItems/[3]",
            "ItemGenerator/[0]/PossibleItems/[2]",
            "GunAKU_PP")
    };

    private static int WriteQuestRewardWeaponSwap(
        IReadOnlyDictionary<string, ParameterViewModel> allById,
        IDictionary<string, PatchDocument> documents)
    {
        var shuffleOn = allById.TryGetValue("loot.worldWeaponShuffle", out var toggle)
                        && toggle.IsToggle && toggle.CurrentBoolean;
        var density = allById.TryGetValue("loot.worldWeaponDensity", out var d) ? d.CurrentNumber : 1.0;
        if (!shuffleOn || density <= 0.0)
            return 0;

        var document = GetDocument(documents, "GameData/ItemGeneratorPrototypes.cfg");
        var edits = 0;
        foreach (var slot in QuestRewardWeaponSlots)
        {
            var choices = QuestRewardT1Primaries.Where(x => x.Weapon != slot.VanillaWeapon).ToArray();
            var pick = choices[RandomNumberGenerator.GetInt32(choices.Length)];
            var weaponPath = slot.WeaponPath.Split('/');
            var ammoPath = slot.AmmoPath.Split('/');
            document.AddAssignment(slot.GeneratorSid, weaponPath, "ItemPrototypeSID", pick.Weapon);
            document.AddAssignment(slot.GeneratorSid, ammoPath, "ItemPrototypeSID", pick.Ammo);
            var count = pick.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            document.AddAssignment(slot.GeneratorSid, ammoPath, "MinCount", count);
            document.AddAssignment(slot.GeneratorSid, ammoPath, "MaxCount", count);
            edits += 4;
        }
        return edits;
    }
}
