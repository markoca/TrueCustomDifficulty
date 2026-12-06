using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using TrueCustomDifficulty.Models;

namespace TrueCustomDifficulty.Services;

/// <summary>
/// Owns the portable Presets directory beside the executable.
/// Owns the twelve shipped factory presets and migrates away the retired vanilla-named factory files.
/// Unrelated user-created preset files are never deleted.
/// </summary>
public sealed class PresetDirectoryService
{
    private const string ReadmeResourceName = "TrueCustomDifficulty.Presets.README.md";

    // One-time RC cleanup: this test-only diagnostic used to be shipped.
    // An exact stock copy can be deleted; player edits are archived safely.
    private const string RetiredRcSignalFileName = "RC - CFG Signal.json";
    private const string RetiredRcSignalStockBlob = "12a9b6b5a1857815fa0627e5fdd67aa5527c574d";
    private static readonly string[] FactoryPresetNames =
    {
        "Anomaly Runner",
        "Field Medic",
        "Hardcore",
        "Hardcore+",
        "Immersive",
        "Mercenary",
        "Mutant Hunter",
        "Outcast",
        "Scavenger",
        "Smuggler",
        "Tactical",
        "Wanderer"
    };

    private static readonly string[] LegacyFactoryPresetNames = { "Novice", "Stalker", "Veteran", "Master" };

    // SHA-1 Git blob identities of the previously shipped, unmodified factory JSONs.
    // Upgrade only exact stock files; locally edited presets remain the user's own.
    // Prior twelve factory files without the A-Life Director settings.
    // Used only for exact-byte factory upgrades; modified user copies stay untouched.
    private static readonly Dictionary<string, string> PreAlifeFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "932ee5d991e1dc812f36f5cc9c81e6547d4d8750",
        ["Field Medic"] = "5f25e615f7523dd45a8cf9ad5c6f5c26a83e07f1",
        ["Hardcore"] = "8cbd3d71c8069f5460910082f1538f0d4e32c17f",
        ["Hardcore+"] = "432885a199e0078422469a2399d6620f80f91cc5",
        ["Immersive"] = "9574e6ea453a418d3e89d7aa137dafbf7624a76a",
        ["Mercenary"] = "960eb5e1ab1cb114e0a6f1010c677b2469ddcbaa",
        ["Mutant Hunter"] = "ae146ab2b6aa5954b77196baa9fddbcef3cbc6bb",
        ["Outcast"] = "82b33ce9a513769765edd68e6d1bc7393f2660ec",
        ["Scavenger"] = "f321e7f76bd49c871200633a5ca63ddc9c079815",
        ["Smuggler"] = "4fcbbbea93e033e88a37cdf9e93dfddec5c91d23",
        ["Tactical"] = "e29c8b7e940a013cfc6dc7120d4057f2ed0817e9",
        ["Wanderer"] = "5c14b7f49f909271a7faf30780ef775380992706"
    };

    private static readonly Dictionary<string, string> PreviousFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Immersive"] = "2886bc8983cec7cf893b5584cdd95b903fee62b8",
        ["Tactical"] = "917da30873fc9558a94b45ba90bc3b6bdc808788",
        ["Scavenger"] = "87b9e5a7ebcedc67c659abdb2911e46fe7325cef",
        ["Mutant Hunter"] = "4aa35decba71fcc321f7102647d3a2610323a46d",
        ["Anomaly Runner"] = "2fdf56972b7bb118e87cdd7a75895bce489e7bfc",
        ["Hardcore"] = "fbc49bb05db2fa3e05acc7c13c04470e86fb44c5",
        ["Hardcore+"] = "af5987719650099df0565027bb2e33bbcbe14bff"
    };



    // Exact identities of the twelve stock files before retiring mutant pacing controls.
    // Upgrade untouched installed copies; never overwrite custom player changes.
    private static readonly Dictionary<string, string> PreCooldownFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "a9c0ce094946cf17693c330640b6782bb1e38279",
        ["Field Medic"] = "cae10e7151cc5f341a140ff8a4e729aead549cb5",
        ["Hardcore"] = "c2d7f350e6dc885b94485eaa23c7b315e64ad0a9",
        ["Hardcore+"] = "3eb6d3985a35891413ba97ab3165fda7cb48027b",
        ["Immersive"] = "7d9cfefdae3d01779e82d36686ad262d8cac3ff4",
        ["Mercenary"] = "90c92757c52b084a0b4b5e10b49759206758bb65",
        ["Mutant Hunter"] = "2fa7b55667f99eb6b7ccbc03c74878aaaa7f634d",
        ["Outcast"] = "365aec3e6446d5630364140ca20496421be19391",
        ["Scavenger"] = "51fc63275f8d695c4693b2db0603823b231b66fa",
        ["Smuggler"] = "e96a212b63144c2efeb76aab4fb9ec88abd22f15",
        ["Tactical"] = "d1386e5ad082d09e003aef998cca0a1d21a0803f",
        ["Wanderer"] = "eaedd7b9f14a274386f6dfbae3dcbd55f7a4ef23"
    };

    // Git blob SHA-1 identities of the unmodified stock presets shipped just
    // before the three independently editable Water/Energy short durations.
    // Preserves user edits; only exact original factory files are upgraded.
    private static readonly Dictionary<string, string> PreShortDurationFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "7c38b41302187ded7c67339e53d43272b90991a0",
        ["Field Medic"] = "deb68004efcca7f4b01169c6d6144f3fe9a60c37",
        ["Hardcore"] = "64252be28859660919a991908d8447a221dc222b",
        ["Hardcore+"] = "73f77a7554a7bdda86d4f0b7296eac3319db56cf",
        ["Immersive"] = "ca60b566f4c2789fe3556844b6f008bf610ef48c",
        ["Mercenary"] = "88562b8b313f80bea384e3bca21a5d6343e7d9b2",
        ["Mutant Hunter"] = "c3ec7bca085e2990b0606f3ea221836562139282",
        ["Outcast"] = "0c92c045d3a53af7fd765f0b86a541d277201071",
        ["Scavenger"] = "5394ebe40a42c89bf7f393a0487b50064df7491c",
        ["Smuggler"] = "4bb34763340782ecf7b580074a8145af41bdf271",
        ["Tactical"] = "5a27b549d7db01e3fc279c2d01e9ab54202cec4b",
        ["Wanderer"] = "8626f6371f1a5bc793d3e50165876720a46b82d5"
    };

    // Exact stock identities of the 213-key, pre-complete-coverage factory
    // presets. Upgrade only untouched copies to all 247 source-backed controls.
    // Factory-named user edits must not be overwritten.
    private static readonly Dictionary<string, string> PreFullCoverageFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "9ee7c1b681021f29059ef8f77f0921251f64ac3c",
        ["Field Medic"] = "ac6937227bd4a6b693c504a2e4e9eb2b8b57d8e7",
        ["Hardcore"] = "0b772daf862db333d6534cfb99082c870ef1b2e9",
        ["Hardcore+"] = "316c358603a8372b8b622ec56da747f7d598afff",
        ["Immersive"] = "67024e7275640be1c52eef992974cee8195cf9da",
        ["Mercenary"] = "6ddcc30a4ee2c9e660249a095fb33a252efd29ba",
        ["Mutant Hunter"] = "d00d40dbc52b2dc4a72a0c64a702e6a68b2a1971",
        ["Outcast"] = "7adf57f7a4abb84800874c725a418cf5c12e9652",
        ["Scavenger"] = "fda1f0268cafa1afe41991c666aa94bbb61f44ab",
        ["Smuggler"] = "5573751a2aea8b58365255ff7ce183027d28258f",
        ["Tactical"] = "ad690289c77c92bdd97b0ea5f3cbe4ac6b7bcee8",
        ["Wanderer"] = "4a166781ebe98967454d83521c7f07bc6e09edd5",
    };

    // Immediate predecessor: fully source-complete 247-entry factory files.
    // Match exact Git blob identities: NEVER overwrite customized factory names.
    private static readonly Dictionary<string, string> PreScarcityBalanceFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "b2eb8030864f3588aefcd00103dd6a620dc15007",
        ["Field Medic"] = "827d491b84a00c05da656ca6b2da6a46fe57e219",
        ["Hardcore"] = "a210b7247cfa7de0e534de2e81b3f4b9d84fd01f",
        ["Hardcore+"] = "2b357713e3ad46dddd70b0a1abfc80bd396eeaeb",
        ["Immersive"] = "a45e761d9ba40c30cd1802efe487aa8e5a6a38b6",
        ["Mercenary"] = "b1cc2175ae464dcfc54ef35f7537aad88aba4f1f",
        ["Mutant Hunter"] = "98e6596f7a4eb8f20ada15abbd20097363277ef2",
        ["Outcast"] = "d9e73ed6a8123862a784eb5a3efa14066ba73353",
        ["Scavenger"] = "03d415702d72e2fd09580d214244770efe365f82",
        ["Smuggler"] = "0f4c402a4131987bdb227331e7b2d3ccee2cba3f",
        ["Tactical"] = "5f5ad32a1deb8685e5c57d5ba9b5a1b77ea056db",
        ["Wanderer"] = "0d3be7a1e48a937369c4bd04e7179a155b5e2cb5",
    };

    // Exact 248-source stock identities shipped before role-first tuning.
    // These do not match player-edited files; never overwrite custom work.
    private static readonly Dictionary<string, string> PreRoleRebalanceFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Immersive"] = "3c4eea2fb6770f381b4513ea23686edbf3fc88fd",
        ["Tactical"] = "d5bff23a96938447c25320e1e628c2d1dea29ab1",
        ["Field Medic"] = "3ca87bc2a719507ebbc9980333cd08ea57deea87",
        ["Mutant Hunter"] = "43cf8f818707ecb2746331940bca44ecbf8f58f2",
        ["Anomaly Runner"] = "db3e54c7a022cdafa7a360409ba4d85fa06cc198",
        ["Wanderer"] = "1f537e4c768a58386f6c5c0cdb6e5b9921ead144",
        ["Mercenary"] = "22a862e8de46f66a99160d62b25834e0b56c4a62",
        ["Smuggler"] = "785f390e40c2014aaf756473903170b6e3f05ad4",
        ["Scavenger"] = "242734e642a08006753826b0c93c1a87d8ecdc33",
        ["Outcast"] = "4d43faf1ba8d9a7d4613cb78a0648a8435a5c06c",
        ["Hardcore"] = "aa900e79fd20ad26853333d6ee92864ade7e7715",
        ["Hardcore+"] = "4a849dff785a8c33864e14b651195ad206385aef",
    };

    // Exact pristine stock profiles before 2026-10-15 consumable cadence
    // and duration-override rebalance. Customized files remain untouched.
    private static readonly Dictionary<string, string> PreConsumableRebalanceFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Immersive"] = "76c40e5a7c364991d320d01be671cbf2a73a81b0",
        ["Tactical"] = "3017ab08b5f9933bce9e22603a02b2803e17c015",
        ["Field Medic"] = "68aaf6c89241a2fa066c73db838855faba41b924",
        ["Mutant Hunter"] = "cde631534a0ebf351512b0d976c774adf59c7c97",
        ["Anomaly Runner"] = "5f9e5f091ae94b6dbfbfd0c9d172aae74a69a38a",
        ["Wanderer"] = "5cdd7192768e06096f93d6a9c74941b294b07493",
        ["Mercenary"] = "33f3248392c502f4696137188fc0274490372f9a",
        ["Smuggler"] = "d0eedab8dba1d6a6a991606aa29954b722160266",
        ["Scavenger"] = "cd6d395e72fd0762a96e322770cfbb25ed5e684a",
        ["Outcast"] = "e7addc89ef6e160e7e6c81f22dbfe1d6a27694b4",
        ["Hardcore"] = "7e85bf6f1e892d4b106122beee45ce03db6dc3ea",
        ["Hardcore+"] = "1393b57ab6d7a8428d1728602396ea18c911b256",
    };

    // 2026-10-15 source-native full factory audit: only byte-identical
    // preceding stock JSONs migrate. Never overwrite user-modified profiles.
    private static readonly Dictionary<string, string> PreFullDeepAuditFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Immersive"] = "f33933af3b85f509ddcd58fe99fe0b9a00663e",
        ["Tactical"] = "b7f561645ae3ef7a285ed561efcbe7ae763336fc",
        ["Field Medic"] = "655555d3ce09f20c1d1549b90d2dc09899f81fb6",
        ["Mutant Hunter"] = "6879cde6a8728f0c9e86251495c64f171abf4206",
        ["Anomaly Runner"] = "e5dcd8d49dab42ec58fc445ccfaed5c7487d03da",
        ["Wanderer"] = "1d5de557850038c7173c97cb67dca445ec1149e0",
        ["Mercenary"] = "b49ebc3b91839c49c5d42c3a7391fe6616339062",
        ["Smuggler"] = "e8f17e36b5d8a03419d75a7f188f63b69ab7168e",
        ["Scavenger"] = "8b9419231fa0355ec5e12b1ad79a1572d94f6f77",
        ["Outcast"] = "ae64af6afa62ac67c2d33c282852d2b535804a44",
        ["Hardcore"] = "a91d781f85d2c6d4fd82704ee8d311fc7ab2488c",
        ["Hardcore+"] = "521b3902d1dbf9a57f3e21ed54a4d1e5ccaf0533",
    };

    // Final CFG route and integer-output audit: upgrade only pristine
    // pre-audit stock snapshots. User changes always win.
    private static readonly Dictionary<string, string> PreFinalCfgAuditFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Immersive"] = "db16beaf5af906a69742f6ae3c94349375b6a01c",
        ["Tactical"] = "8c3759d0823025bbf3a7d49b5a6ad823fae92927",
        ["Field Medic"] = "6de4f20ea23c7ea24266830451f79bd6c5ae9d5b",
        ["Mutant Hunter"] = "d74a716d89529386359ca8ee0a3be4d5038502ea",
        ["Anomaly Runner"] = "fc63d8cf0455854d80053a29b88488827cf3cc65",
        ["Wanderer"] = "e1a380844aec46dd4ac2e58290e45ea2f4eed1d1",
        ["Mercenary"] = "622580572e71fee53c4b2bd3d263b0bd438457ee",
        ["Smuggler"] = "47c8c67dd6469d8d04d56df9ef7548147aa1768b",
        ["Scavenger"] = "4a7ab4a244d923e932b46ae4c6be3d80a7b24c3f",
        ["Outcast"] = "7fb05b09cc86610e6c6d32754faeb5176cef1ba1",
        ["Hardcore"] = "29233b424c92e0d12faf80cdec1fc0d893154c61",
        ["Hardcore+"] = "f813e67c0aed365638c8e822a1bded45774b0769",
    };

    // Load the newly canonical A-Life stock values only when the previous
    // factory file is byte-identical. A user-edited file must not be replaced.
    private static readonly Dictionary<string, string> PreEffectiveALifeFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Immersive"] = "e21b9812866616a6bc9cc4dd337d56c3e82d7f75",
        ["Tactical"] = "560c735dcd1f4ba18e6942f727b11159d6e1428f",
        ["Field Medic"] = "a26c8021f42d62073e5a967be4444cd9a0332941",
        ["Mutant Hunter"] = "39ecdcc19e0144ec6ffea5977c785039c8a4fa10",
        ["Anomaly Runner"] = "8a93952d58c7ca5ba8a4b6feefe5a1e39817bfeb",
        ["Wanderer"] = "d671b9cf32f67932c7d518b2b0aa03f5931430f0",
        ["Mercenary"] = "b63ed1dd6fcd195d0a7c027d546825fed3493a86",
        ["Smuggler"] = "098a1159bb3e209ba4292e477dfa741b1f809381",
        ["Scavenger"] = "d2126bd33893994a400a80d1d3809d38e3f8a438",
        ["Outcast"] = "94797e80f8498383f20c73e8402f04915cb48e49",
        ["Hardcore"] = "c1a9b1ec2b87a59dd92b83e52bee302790b53e3e",
        ["Hardcore+"] = "6674aa193990081ed3e4166645873ac9e6e7b3ee",
    };

    // Exact pristine factory snapshots before STASH CONTENT / EXTRA STASH GEAR.
    // Only these byte-identical older stock files migrate; user-edited copies stay.
    private static readonly Dictionary<string, string> PreStashContentGearFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "e71030009d9b56aa8c9e86611b9a27ddfed690f5",
        ["Field Medic"] = "a26c8021f42d62073e5a967be4444cd9a0332941",
        ["Hardcore"] = "bc732679c08c08121ebc9ee42e5731b09cd5ed9e",
        ["Hardcore+"] = "762a2aba5004a0d6474faae8ea497216f0e717f9",
        ["Immersive"] = "e21b9812866616a6bc9cc4dd337d56c3e82d7f75",
        ["Mercenary"] = "73d7d0219e4ad678a7c251de189c4b912bdd76ed",
        ["Mutant Hunter"] = "5b737bada7c573a69484e85a6737f87741053d4a",
        ["Outcast"] = "92813860b2ba0513b90dbc5516c55f42ca467193",
        ["Scavenger"] = "2261537e26b9d250bff313dabbbdae5cf9298f9a",
        ["Smuggler"] = "098a1159bb3e209ba4292e477dfa741b1f809381",
        ["Tactical"] = "d15b267d8c6a0ffc7f9f1f3005b66d4e0ca366fd",
        ["Wanderer"] = "8d123be710f4d625be5577c9efcae7d856bb0e7b",
    };

    // Exact pristine 260-ID factories before medical item composition and
    // MEDKIT/ARMY-MEDKIT floor+cap editors. Never touch user-edited profiles.
    private static readonly Dictionary<string, string> PreStashMedicalFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "3b0fef0b27a44f3a70f0e08e62488cf97182cdc0",
        ["Field Medic"] = "d9250d4f8d767a99aac67b1293cc4b6e3eff15f0",
        ["Hardcore"] = "2227134a19e8d77180a0b67f5959a46eba1cba83",
        ["Hardcore+"] = "9c20a11521f2e534354298f38a33ba9fc9539e07",
        ["Immersive"] = "4c3203a6548fe4b2ab150cc73adb9f1a2f41317d",
        ["Mercenary"] = "992ffbac1374999d8f2537d69dad9865ed8e0544",
        ["Mutant Hunter"] = "0f9b4ca152f809efcc58cc1e6658120f01da9616",
        ["Outcast"] = "0b740b087617c436851fc17ef863b35984093e7b",
        ["Scavenger"] = "a11d1f1a061c3470008b8742356d02b9b3ae1a2d",
        ["Smuggler"] = "79556f665374d4dedcfe76670ba9464ecde50b81",
        ["Tactical"] = "28c409102233024bfe95a470bb9dd599913d62e4",
        ["Wanderer"] = "081d139380524ce9527a76f6de92ff2f1beb406f",
    };

    public string Ensure()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Presets");
        Directory.CreateDirectory(directory);

        var readmePath = Path.Combine(directory, "README.md");
        EnsureReadmeIfPossible(readmePath);

        // v0.9.26.51 factory-preset migration:
        // the four old shipped presets are intentionally retired from the application.
        // Remove only those exact legacy factory filenames; unrelated user presets are untouched.
        foreach (var legacyName in LegacyFactoryPresetNames)
        {
            var legacyPath = Path.Combine(directory, $"{legacyName}.json");
            if (File.Exists(legacyPath))
                File.Delete(legacyPath);
        }

        // The twelve repository/embedded factory profiles own their names.
        // One portable file per role; startup and publish both restore the
        // current source values. Unrelated custom-named files are preserved.
        foreach (var name in FactoryPresetNames)
        {
            var resourceName = $"TrueCustomDifficulty.Presets.{name}.json";
            var destination = Path.Combine(directory, $"{name}.json");
            var embedded = ReadEmbedded(resourceName);
            if (!File.Exists(destination)
                || !string.Equals(File.ReadAllText(destination), embedded, StringComparison.Ordinal))
                File.WriteAllText(destination, embedded);
        }

        // Remove the discontinued QA preset from the player's picker.
        // Byte-identical shipped copies are deleted; edited copies archived.
        RetireRcSignalPreset(directory);

        return directory;
    }

    /// <summary>
    /// Returns the portable Presets directory after proving that the current
    /// Windows user can create a brand-new file there. Existing-file overwrite
    /// permission is not enough for Save Preset.
    /// </summary>
    public string EnsureWritable()
    {
        var directory = Ensure();
        if (TryCreatePermissionProbe(directory, out _))
            return directory;

        if (!OperatingSystem.IsWindows())
            throw new UnauthorizedAccessException(
                $"True Custom Difficulty cannot create new files in '{directory}'.");

        GrantCurrentUserModifyPermission(directory);

        if (!TryCreatePermissionProbe(directory, out var failure))
        {
            throw new UnauthorizedAccessException(
                $"True Custom Difficulty could not obtain permission to create new preset files in '{directory}'.",
                failure);
        }

        return directory;
    }

    private static bool TryCreatePermissionProbe(string directory, out Exception? failure)
    {
        var probe = Path.Combine(directory, ".tcd-create-probe-" + Guid.NewGuid().ToString("N") + ".tmp");
        failure = null;

        try
        {
            using (var stream = new FileStream(
                       probe,
                       FileMode.CreateNew,
                       FileAccess.Write,
                       FileShare.None))
            {
                stream.WriteByte(0);
            }

            return true;
        }
        catch (Exception ex) when (IsCreatePermissionFailure(ex))
        {
            failure = ex;
            return false;
        }
        finally
        {
            try
            {
                if (File.Exists(probe))
                    File.Delete(probe);
            }
            catch
            {
                // The probe only establishes create-file permission. Cleanup is
                // best-effort and must not hide the permission result.
            }
        }
    }

    private static bool IsCreatePermissionFailure(Exception ex)
    {
        if (ex is UnauthorizedAccessException)
            return true;

        // Windows: ERROR_ACCESS_DENIED (5) and
        // ERROR_PRIVILEGE_NOT_HELD (1314 / 0x522).
        return ex is IOException && (ex.HResult & 0xFFFF) is 5 or 1314;
    }

    private static void GrantCurrentUserModifyPermission(string directory)
    {
        string sid;
        try
        {
            sid = WindowsIdentity.GetCurrent().User?.Value
                ?? throw new IOException("Windows could not resolve the current user SID for the Presets folder.");
        }
        catch (Exception ex) when (ex is not UnauthorizedAccessException)
        {
            throw new UnauthorizedAccessException(
                "Windows could not resolve the current user account needed to repair Presets permissions.",
                ex);
        }

        var systemDirectory = Environment.GetFolderPath(Environment.SpecialFolder.System);
        var icaclsPath = string.IsNullOrWhiteSpace(systemDirectory)
            ? "icacls.exe"
            : Path.Combine(systemDirectory, "icacls.exe");

        // icacls is part of Windows. Nothing is bundled or needs installing.
        // Try without elevation first; only request UAC if the ACL itself blocks us.
        try
        {
            if (RunIcaclsGrant(icaclsPath, directory, sid, elevate: false))
                return;

            if (RunIcaclsGrant(icaclsPath, directory, sid, elevate: true))
                return;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            throw new UnauthorizedAccessException(
                "Windows permission approval was cancelled. Save Preset needs Modify permission for the portable Presets folder.",
                ex);
        }
        catch (Exception ex)
        {
            throw new UnauthorizedAccessException(
                $"Windows could not repair permissions for '{directory}'.",
                ex);
        }

        throw new UnauthorizedAccessException(
            $"Windows could not grant the current user Modify permission for '{directory}'.");
    }

    private static bool RunIcaclsGrant(string icaclsPath, string directory, string sid, bool elevate)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = icaclsPath,
            UseShellExecute = elevate,
            CreateNoWindow = !elevate,
            Arguments = $"{QuoteProcessArgument(directory)} /grant:r {QuoteProcessArgument($"*{sid}:(OI)(CI)M")} /Q"
        };

        if (elevate)
            startInfo.Verb = "runas";

        using var process = Process.Start(startInfo)
            ?? throw new IOException("Windows could not start its built-in icacls.exe permission tool.");
        process.WaitForExit();
        return process.ExitCode == 0;
    }

    private static string QuoteProcessArgument(string value)
        => "\"" + value.Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";

    public IReadOnlyList<PresetListItem> List()
    {
        var directory = Ensure();
        return Directory.EnumerateFiles(directory, "*.json", SearchOption.TopDirectoryOnly)
            .OrderBy(path => FactoryOrder(Path.GetFileNameWithoutExtension(path)))
            .ThenBy(path => Path.GetFileNameWithoutExtension(path), StringComparer.OrdinalIgnoreCase)
            .Select(path => new PresetListItem
            {
                Name = Path.GetFileNameWithoutExtension(path),
                Path = path
            })
            .ToList();
    }

    private static int FactoryOrder(string name)
    {
        var index = Array.FindIndex(FactoryPresetNames, n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
        return index >= 0 ? index : FactoryPresetNames.Length;
    }

    // Exact stock 247-source files before Water's +25% Stamina and -10%
    // SPDrain split. A byte-identical factory preset should acquire its new
    // second Water strength; customized user copies are never overwritten.
    private static readonly Dictionary<string, string> PreWaterSplitFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "d137e71e95c4a87d16a00d2f6bd7e5e4ae9dea87",
        ["Field Medic"] = "f82491c7488713854ad6e8b25afbf0462691d3ff",
        ["Hardcore"] = "b07148e1a40f203a9ed5480eb3f071aeea5eb322",
        ["Hardcore+"] = "e418f173fc950f3d9a6c249d60963cfce10e1a14",
        ["Immersive"] = "07ed02cd1db7bea301482a03f720198488ce9115",
        ["Mercenary"] = "fd8589e2540b8c908e947c50674c5a914978e300",
        ["Mutant Hunter"] = "a41dc89559f0f9394f08ad3c9b584c698d02be06",
        ["Outcast"] = "1c32c7ee583460dcafa0f3edbc278bb33261befa",
        ["Scavenger"] = "567382e0921d08f22d2390038fd28aee9b210281",
        ["Smuggler"] = "370c0b8303838fd663faf72f3f32de03bf0f2023",
        ["Tactical"] = "0eb421d60ca3d4ebc9ee359123fa4154a246ac26",
        ["Wanderer"] = "55677a66b97b0ef8faead62fb0da418514adf139",
    };

    // Exact preceding 281-key factory stock IDs. Upgrade to the new
    // 283-key stock only if the disk file is byte-for-byte untouched.
    private static readonly Dictionary<string, string> PreTierChanceFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "e3f897d92836fab4690761158887376dede7d710",
        ["Field Medic"] = "35a88ad612dc9170d896789b5196c1078e8acc1c",
        ["Hardcore+"] = "db775605f6c92882cbf81c98e2a4277a623b2467",
        ["Hardcore"] = "bfa250c476a490893f6572fd6ba2de7cb0d2c2cd",
        ["Immersive"] = "c45b7851f9b0605be469b4220dc93b6a89fe1007",
        ["Mercenary"] = "d86e37a623c968af971b66b2c82cd6e0c51debfd",
        ["Mutant Hunter"] = "a2eee097916ab04e490a74942624fd4f496a6c52",
        ["Outcast"] = "85dd96298a965c580791c23cf6e70b585ef227ac",
        ["Scavenger"] = "f6b46be6e64be17e080f68be401e01375e6b8118",
        ["Smuggler"] = "1cb4c81d0172d92be24a87297106c0bd47a17118",
        ["Tactical"] = "a72ac83e7267a9f4e24d34c8ea08265b6c6f7c16",
        ["Wanderer"] = "bf7d2e1c12d06efd6c8e975be8daca5fe567652d"
    };

    // Git blob identities of pristine 283-source stock presets before the
    // four new native Food Hunger Relief controls. Player edits are preserved.
    private static readonly Dictionary<string, string> PreFoodSatietyFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "545b42bcf25017b101ec422d9551bef8e253fe91",
        ["Field Medic"] = "eba521229774053fb5a8d90533b800dc485b9fce",
        ["Hardcore"] = "00a5a6509379e0488bcf3ab853708a14e2336d0a",
        ["Hardcore+"] = "6a6d863efec3c2c5f1a59879be1f621b4b7bb974",
        ["Immersive"] = "3c8b97563572ce671fd682baa3fdad308dd95f04",
        ["Mercenary"] = "5e2bee980a627bb6a017040d81333288cb0a2123",
        ["Mutant Hunter"] = "1a9992be16f440ed21c968469ed27b4634f68c77",
        ["Outcast"] = "30a9b2d9a0b395c1e2e02018915abd9e463fe2c9",
        ["Scavenger"] = "21b55b3aa26a841058ac93e80484fe57ba5c10c1",
        ["Smuggler"] = "28e4ab24a8fc8b94c227867d233426a016704f51",
        ["Tactical"] = "daef93d5471073e2a1bdefa43e577389191442f5",
        ["Wanderer"] = "ad38cee1ba7dd95c87a2d6b9cb6a7ad2d6a15d3a",
    };

    // Pristine 287-ID stock profiles immediately before the current role coverage.
    // Byte-identical only: never replace user edits.
    private static readonly Dictionary<string, string> PreRoleCoverageFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "c703a1171d5f1573d1b386a2b5bf15efa83e634d",
        ["Field Medic"] = "4dfb85a3c3b1274192d9a9acf1568eb63e78278f",
        ["Hardcore+"] = "fa51f7c6da648a1afe7edc07816b87caeff1446b",
        ["Hardcore"] = "559106747f9f309e7a7c0067c708e419eaac5500",
        ["Immersive"] = "e41c0cda92a70a137bd89a9d19a8cc63e19e3577",
        ["Mercenary"] = "0fe9da89fac19557dca890a1d4ddd7287541f2d3",
        ["Mutant Hunter"] = "cbd1b1e1d862ecd6bda981d46ce4c820e6e35e67",
        ["Outcast"] = "c1deb9f74e9c9603707186f6aed9c52d74a6e2ad",
        ["Scavenger"] = "50fea3e770d020d419282d62d4376d31f708ab7e",
        ["Smuggler"] = "c8356b534b707a9b461f8a76070215b59bf169f3",
        ["Tactical"] = "b46b0110f0356e6dd6515b93604be5102f6963f9",
        ["Wanderer"] = "ab4b9c07b2411e9f0c644aa642045bb1a620e828",
    };

    // Immediately preceding 285-ID factory profiles, before the single
    // world/stash armor removal checkbox. Upgrade ONLY byte-identical stock
    // files; customized user presets remain untouched.
    private static readonly Dictionary<string, string> PreWorldArmorRemovalFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "8bc0974bad4bdc7e2640fd7ea2f11b7f02efa8ff",
        ["Field Medic"] = "9d3bf2e8d25da5713c3a7d88e06657fe8b930627",
        ["Hardcore+"] = "976fbe57a15d32b21b423f708446af7b25cb177e",
        ["Hardcore"] = "724cf97e6c160620c955cac74f5e14b67915c4a3",
        ["Immersive"] = "5c5d0a16342e0357ef7cbb5e3836d486782c5ecc",
        ["Mercenary"] = "1a65c2ecc078109528af4379c625b9f0dc183d33",
        ["Mutant Hunter"] = "cade1ba7bdf4964548ff4dab2602c7039ddafd7f",
        ["Outcast"] = "3fb786d319a5d9a7ddcc51e3f4fa29d6a9eec4e8",
        ["Scavenger"] = "f128ac47c45070e2e5baecc37e353303853b41e6",
        ["Smuggler"] = "a1dc8e87a9c5b4316974632e26e1582b78d8e4b1",
        ["Tactical"] = "41b2e3bcfa1dae12e9b6105ba0c2764b43697ddb",
        ["Wanderer"] = "ed0e3920ce77a59f6e539e1483338114a4c9a2a5",
    };

    // Immediately preceding 286-source factory presets. Migrate only exact
    // stock copies; preserve every modified factory-named user preset.
    private static readonly Dictionary<string, string> PreWeaponArmorWeightFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "feb15262b6bb647b57fec729da86a832a95dcfc3",
        ["Field Medic"] = "af9cad3ba4682acd0c4dcabd3c8528bee4af6669",
        ["Hardcore+"] = "7b37be84ac5a1331eca49534942b52d210743069",
        ["Hardcore"] = "fa78da1518754def8753d9d8f4180f8d5472eccc",
        ["Immersive"] = "49891449c80115ba2687c8e5a4816994f7c4cd1a",
        ["Mercenary"] = "7cc24785a8c5dabe17bbdd17f9f50f9b4ed8553d",
        ["Mutant Hunter"] = "e8a2cd5c587caa72bb1d4d8a85b034ec5fc81ea6",
        ["Outcast"] = "1a22b7c2db37ff3f4e7a379efc70c35f1541612d",
        ["Scavenger"] = "d6dbb52baf09c3f21d4cf971659d07d09ab1c63a",
        ["Smuggler"] = "164201cb77b90ed12da4abe8cb40d9a781d5d6c2",
        ["Tactical"] = "1fd1217afdefda05b48a1f44541c6d50c3023b6d",
        ["Wanderer"] = "b97953269c4487b01a0a46fa5b16ef1059c5473b",
    };

    // Exact old stock preset blobs before the 2.1 metadata cutover;
    // never overwrite user-edited factory-named presets.
    private static readonly Dictionary<string, string> Pre21FactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "41f3bcbca9cb58a93efcd12c590dc4a55fb375d5",
        ["Field Medic"] = "a6ff6b15f0631aef44d799b7feb5f769565284c5",
        ["Hardcore"] = "44d5ec3b5300b9a2091572da0039622b816de0fa",
        ["Hardcore+"] = "c2d2ccff5c4b17368d5d0be185d11fa9f7b7a041",
        ["Immersive"] = "a82482c25751ce586ba563f7e4874c27f26dd5bd",
        ["Mercenary"] = "432ba5f699626da9867f0487f79b83a1835f3e35",
        ["Mutant Hunter"] = "642771d1616d1d6f0ede681ec6fd0f1ee253b736",
        ["Outcast"] = "ba9ade30bb0751d251f2c6e90cead5a095a40785",
        ["Scavenger"] = "e7da8148a2cb839b07b2b22173e0f65f28310538",
        ["Smuggler"] = "a7e6b46819bfb659e027b5033edd9b6fc18d0a22",
        ["Tactical"] = "c39842c262d5dc36b191005686cc99b9c67c7233",
        ["Wanderer"] = "f8c6f8441756ef9c749b8023765628e68fefd5cb",
    };

    // Exact stock files before the medical Weight factors were set equal to
    // their Chance scale (one MEDICAL COMPOSITION cell per item, 0–100%,
    // 2026-11-16). Byte-identical copies upgrade; edited presets stay.
    private static readonly Dictionary<string, string> PreMedicalMirrorFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "a97ac2089ddf7e6bea0f21c0e60c820a641b6cc9",
        ["Field Medic"] = "ac53ba9497f984b1b5b7a8b76b61f0ce089e4765",
        ["Hardcore+"] = "2d2077bc4f62bb4f108461cfc7480a75e19b608e",
        ["Hardcore"] = "5c3068d71dd5064c3f84fb1060a44d8316cb5555",
        ["Immersive"] = "84784b604b12095a43d20c19ae7e7f90c5a4ac8b",
        ["Mercenary"] = "e24202071f3ecd5237d0c914f672327ffd002a80",
        ["Mutant Hunter"] = "1548af475c40f148cdb4f9da8c98f0c7acd1fbe1",
        ["Outcast"] = "98966b1a6a48f0b4a3200933696a65a0ac485fc1",
        ["Scavenger"] = "cf69b866a3c9f82caf409c562d650d2dc0a75c2f",
        ["Smuggler"] = "2d10be0ded45f23eec3e8c43e5f8748b25a0167f",
        ["Tactical"] = "1794cb7f0e792ec6444e45487055995047b8d95a",
        ["Wanderer"] = "eef85efa9c5e5051fdb6bcff02bdb9c8440e8044",
    };

    // Exact stock files before every factory preset stored the 2026-11-16
    // controls (MUTANT AGGRESSION, ARTIFACT HUNTING, HUMAN TACTICS / HUMAN
    // AWARENESS, supply reductions) at its reference difficulty's vanilla.
    // Byte-identical copies upgrade; edited presets stay.
    private static readonly Dictionary<string, string> PreNewControlsFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "c08e270f36e6772060f1a238c3a74debca2660ca",
        ["Field Medic"] = "7ca9e6f9ea9d23a3b28a6911998befcb48fd3a41",
        ["Hardcore+"] = "e260e8d05060c8a7484ba8ae5d38e063160bb0d1",
        ["Hardcore"] = "e46d98f3128f074eb03a0130c30639841915eacf",
        ["Immersive"] = "b2112d17158a03d8335a68414e93f68ae511bd53",
        ["Mercenary"] = "f3fd78311fa21e87a190b08420e0b5041fa8d188",
        ["Mutant Hunter"] = "3fcef45fd781d0974ad7198886097dea357b81bc",
        ["Outcast"] = "396eb18fd3c2caef727795b3f53fec1d73cfb6d0",
        ["Scavenger"] = "9a14aa33a903ce77a47ff3b1e8d029cf28e81885",
        ["Smuggler"] = "020f78804fbc66a3139fc5912252f4aff5bebff5",
        ["Tactical"] = "770247c6ca7720b498a7153038431e26e8362246",
        ["Wanderer"] = "98fd063277744c7b995fb60340f339ae9c6bc342",
    };

    // Exact stock files before the factory presets stored the weather AI
    // coefficients (fog / rain / thunder) and the four medical HEAL TIME
    // seconds at their source values (2026-11-17).
    private static readonly Dictionary<string, string> PreWeatherHealTimeFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "79a0c881ec8c171aa23e9ff5540416de2b0daa28",
        ["Field Medic"] = "e29faee84bf3a09ba0aedcf2c49f67779b48f9f0",
        ["Hardcore+"] = "ffd0ab09aa7efa72dd5cbc24c4cb45f213bc9b2b",
        ["Hardcore"] = "fd0ce0316e01c632ed3ba9278075795361e79f95",
        ["Immersive"] = "db3bd4fdc55d9f0402ebf181fcc9b231959d05f5",
        ["Mercenary"] = "24e02854df9a7d55ec05316769d998d3f6890901",
        ["Mutant Hunter"] = "cbf5ad545c125eb60d335b3f2febe47f01e81def",
        ["Outcast"] = "bfb1a60f499e9d38efa9b0e9759f6bf98b1f9232",
        ["Scavenger"] = "ff1dd0956e21742b1676e72bf9b21d285e2197ab",
        ["Smuggler"] = "761f79813ee07a1cb7a4ac00a612bdd03a7f59e8",
        ["Tactical"] = "2ccd9193569f9a343baebb953e2195aed3edcb3c",
        ["Wanderer"] = "934e6744f451424fa540fd1dd61b264ec6bd86da",
    };

    // Exact stock files before RESPAWN RATE was retired (2026-11-17).
    private static readonly Dictionary<string, string> PreRespawnRetirementFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "4a22e0d2b9be04a75f42d1ea6dfc262450e3218e",
        ["Field Medic"] = "1eb4900626eb46ab8e1237f206f98784b7a7417d",
        ["Hardcore+"] = "10d5f356e1c5898c8ad3e314f73d339ead1e4012",
        ["Hardcore"] = "077dc8ab19fac5d4d2fd06aae968c272c1c96901",
        ["Immersive"] = "9f370d179845562f7286e010202354c41ba32070",
        ["Mercenary"] = "bdce43cdd31a3e76547965bd0fe75cac3caa29e7",
        ["Mutant Hunter"] = "08cab7814322820920806370d9124f77a977a07b",
        ["Outcast"] = "00e7b60db9ced3914034c232556777c8d02af41c",
        ["Scavenger"] = "833c4ce137db21c1e1b61097f9814c78f4ed004e",
        ["Smuggler"] = "96fef4cee53790819d14c59456fe3f2d4f096a14",
        ["Tactical"] = "db174b08b16c3b2e7569c6ddd155ea6473f960dd",
        ["Wanderer"] = "1c5f703e141ec5a8dfc996eaa89d7033457ca584",
    };

    // Exact stock files before REMOVE LOOSE ARTIFACTS was added (2026-11-17).
    private static readonly Dictionary<string, string> PreLooseArtifactFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "82dab5bf75940c0851d99e74af3d14ef732345ac",
        ["Field Medic"] = "a82b88302cef6214dc973c188b8f99a4e7728160",
        ["Hardcore+"] = "20729fda95a7ce5c65ee0c247e9f42672464ab4d",
        ["Hardcore"] = "413463e4c5f2085bb15a5993d6bf156aea60e86f",
        ["Immersive"] = "1753c42747c7056df47a6db5342cd1d26ba019b7",
        ["Mercenary"] = "0ce7168c710d6f9a70fc99dbdca5a8f700b4e716",
        ["Mutant Hunter"] = "0145c04e9884ba4ddf66234f88361c4979a1cbf2",
        ["Outcast"] = "1d59077609b9ddaae8edb44805953cc1dc7b4b16",
        ["Scavenger"] = "31b83037ed1630e9d140851b1847b9ba44c83f00",
        ["Smuggler"] = "c58ea4693212218fb68ec88555d451c9ce094ca5",
        ["Tactical"] = "b76c40136fc40311291ace64d020d381961d9311",
        ["Wanderer"] = "a6cf2491025661cc47e86d42e79b39deacf2dc12",
    };

    // Exact stock files before ARMY MEDKIT MIX (medical boxes) was added (2026-11-17).
    private static readonly Dictionary<string, string> PreMedicalBoxFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "77aa6bf685e1786df158023cc8aa5f3df78f9ded",
        ["Field Medic"] = "845417af12973e215fcb0a41965a423a37170aa0",
        ["Hardcore+"] = "6c6e475c15447f0e1f8d34151a885685db1a03ee",
        ["Hardcore"] = "7a90dfd416fffd7731f8da0c7ed053bbb3d907ba",
        ["Immersive"] = "c540f7d61a97632da37fc69b29942cd30de237ec",
        ["Mercenary"] = "497c66060e79298bd783a2445b732f5088c2aa90",
        ["Mutant Hunter"] = "38c1860195c6a1c5352f0a84c0959f340f01f47b",
        ["Outcast"] = "b5e3e997823386c69f45529836b2bf06e23a92b8",
        ["Scavenger"] = "81e4cba3fc65870627c8a3832c0ccfe523f3d247",
        ["Smuggler"] = "49bded4605691f3aa9092e0d704ddd60813ba1da",
        ["Tactical"] = "e2b8647c0bf7821722aaf5b465261cd8e12498b3",
        ["Wanderer"] = "1094eaf2950e80d56e0a5ffaf4c17d097ff7c3ee",
    };

    // Exact stock files before SMART LOOT NEED was added (2026-11-17).
    private static readonly Dictionary<string, string> PreSmartLootNeedFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "562ac2b6a27c8d91e4a432a413929241ac281542",
        ["Field Medic"] = "2ed172571858ec3a5188391f0b8b6af3d22b6122",
        ["Hardcore+"] = "f50c143fb6fa77b8e54a90a031da817e266a5ac6",
        ["Hardcore"] = "4e03ac194cbbaa378860d8fb6e327796903ea183",
        ["Immersive"] = "57d36f4d361512c668bbd442e2e4ed548677e1b5",
        ["Mercenary"] = "cb88eb4fa60fc8d0bae516ba1f7baf760aeb2a3e",
        ["Mutant Hunter"] = "a3258d603afd5c619dd88241735ebac86849d5c9",
        ["Outcast"] = "5d8c8f71d9e9c29d0ddd3713e0f9060656804b28",
        ["Scavenger"] = "eab631723938346408a49eb43a143f2d87dee00c",
        ["Smuggler"] = "8529964b34811c02224795ca8c81f0d6ed35cda3",
        ["Tactical"] = "e67d29c50c6ef9f44d7a65a3cef319d3c6e777e1",
        ["Wanderer"] = "b8b5a4bf92241f4c5d16725d1d370c6cb7bb2575",
    };

    // Exact stock files before SMART LOOT IN STASHES (ON/OFF) was added (2026-11-17).
    private static readonly Dictionary<string, string> PreSmartLootSwitchFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "1b0a3219ae78bb56705fbcd8e4ec55dbd11a52e1",
        ["Field Medic"] = "778efd626ae92a4ca66c813b7addcfe60a99fc0c",
        ["Hardcore+"] = "4dc079eb62a6f57984ab721c1804e3baf27fcc5a",
        ["Hardcore"] = "979fb8b2697ab33504e0d93e6e1af9294d65bb42",
        ["Immersive"] = "9724865d647c519716906b3c546c6ab72c7d0b08",
        ["Mercenary"] = "f985fd2f473c11b352fac899fb897917fe4c4c5e",
        ["Mutant Hunter"] = "74e081f3fd35ea1743674ebbbd54e8512330a55d",
        ["Outcast"] = "4be214da94806e171fa4d483b19c861403b401a3",
        ["Scavenger"] = "be7619b0af09a424072a22e4e5a84ada6816164d",
        ["Smuggler"] = "b32fb509893e9d5f5d2e81c3aee3991043917e96",
        ["Tactical"] = "48f293897ec45d689fff9824b6f61676b87d9a3e",
        ["Wanderer"] = "4aa5db72532f5588384b712f278e168392883c86",
    };

    // Exact stock files before NPC SMART LOOT (ON/OFF) joined the presets (2026-11-17).
    private static readonly Dictionary<string, string> PreNpcSmartLootFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "f0a13d9025013ab8ccddbc41e41a26df4968cd4d",
        ["Field Medic"] = "7c360afd923bd94ad365c3dd7681dc8970d94258",
        ["Hardcore+"] = "faf077b0d93850f434f7840aa4efd1ec63283d5d",
        ["Hardcore"] = "40f672779e9cf4b7a47527f17b00f534df98b8dd",
        ["Immersive"] = "9578faffe8994d393873dcbac275e86c51aede99",
        ["Mercenary"] = "c65cbf60df537ce20a149ed2bab0af46f6ea5f8b",
        ["Mutant Hunter"] = "44925c8dc798369478d90c1240d28070c6e23541",
        ["Outcast"] = "41c64e6c3dccd4776c4cfcffbad403bc61b9981e",
        ["Scavenger"] = "1646768157cb6d0774cedf9d0d252c735e3174d1",
        ["Smuggler"] = "444d1bbfe1adf6a86e309c25faa03a7844495495",
        ["Tactical"] = "3ac868e36ef99de2900ca680ce3b0c93b325fc60",
        ["Wanderer"] = "d6abc3863f568d24146c9c79063ebaecb04ed0aa",
    };

    // Exact stock files before SMART ODDS (stash SmartLoot categories) were added (2026-11-17).
    private static readonly Dictionary<string, string> PreSmartOddsFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "ffd752566beb0ebb36ad3c831afe47b9e8ad1b06",
        ["Field Medic"] = "7b1d74073bfa4238bec7f3b9c45585758ad78cde",
        ["Hardcore+"] = "af1e6826a2a6e8df150047d102faf4f53e76b1b8",
        ["Hardcore"] = "89275e9912e328aabb8b9b6e16d769248ced13e4",
        ["Immersive"] = "7a6d6f5623b35f5bb83a5f062884df1a0b71194c",
        ["Mercenary"] = "ee63f12706aed99756c00fc34d3462090f2def97",
        ["Mutant Hunter"] = "f8ede12c05fc33dae821056deeb37a5cef2802e7",
        ["Outcast"] = "835c068ec0e5a909ab2d5296aac374d30e528977",
        ["Scavenger"] = "30008cb480cf59e7307d6b066ebd744baf3465d1",
        ["Smuggler"] = "e69bc5de9e8f8df135af0eee73797acc59cc6e00",
        ["Tactical"] = "c5c1f9205f5a90ca19cde0fa7722afcebea5946d",
        ["Wanderer"] = "76b7854e2a05ff1bfa4cff8ac29d0de5e687f9d3",
    };

    // Exact stock files before SMART ODDS became SMART LOOT GIVES checkboxes (2026-11-17).
    private static readonly Dictionary<string, string> PreSmartGivesFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "d88d4a0c66ad8499d81e8935bcd1c70218abf87a",
        ["Field Medic"] = "105b8decf9dff957636c6496820dbbdb6a543d14",
        ["Hardcore+"] = "dda71d56dafbfab0f135c98a93049d7595dc2938",
        ["Hardcore"] = "61d258fce36831b9016c125d6d685dbbe7f01907",
        ["Immersive"] = "2303f367ed330f860e856fbc92d9e3932ea25526",
        ["Mercenary"] = "1de2c853010ad42725d9c41adf17ad5bc5717f5e",
        ["Mutant Hunter"] = "071ccb29d9a1fc4d5923f810421f702e9454883c",
        ["Outcast"] = "45c366f3f5caf26c3fa136a36c1238d48563d484",
        ["Scavenger"] = "5815e6a54b23f93eb500860fa1a1303e6348759d",
        ["Smuggler"] = "251d688224500edfb06db1bcf8db53be5250f82a",
        ["Tactical"] = "296099267750c807902aa21ca901fe6dcaf676db",
        ["Wanderer"] = "bb6d4d335428b3b29b953ba129e58bd1c64b609d",
    };

    // Exact stock files before the thematic tuning of the newest controls (2026-11-17).
    private static readonly Dictionary<string, string> PreThematicFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "bafe4b6774f15451883913933dd9dcece4ba36ad",
        ["Field Medic"] = "50b929ad0ed2801b9fb6ac6f5c2ae4870eda56f4",
        ["Hardcore+"] = "aca7ae27b5d661c27e811e0eac3a3d4967d2f6da",
        ["Hardcore"] = "5eb984ab8262a6764db1862ef030caad3ea4a2d1",
        ["Immersive"] = "d3c1ee94ca91a1374dc8a6b19e0f30858ec8f4f2",
        ["Mercenary"] = "5148dd363f4ab084dc886bc1817bf1fb948a3bbc",
        ["Mutant Hunter"] = "92d25caad54f56773c37f50258bcf1c5adbe852a",
        ["Outcast"] = "9c7208b035b0c9b8d5f1512ddabc54e782eb3174",
        ["Scavenger"] = "f18ce42dee8d49e28d62f2e97c754aff11ba33e7",
        ["Smuggler"] = "7e54006b24bbffe12659c937889fd71d406079b6",
        ["Tactical"] = "3b0c32e9c225ff2ef7a427a9144bb068602f7246",
        ["Wanderer"] = "5b6217bbedd9231ad1a3d4c1085bd0ed5550a69b",
    };

    // Exact stock files before LAIR POPULATION was added (2026-11-18).
    private static readonly Dictionary<string, string> PreLairPopulationFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "a939727ded510f1a256139b96d42b7a96e6463dd",
        ["Field Medic"] = "9a6724d7cf56221748e782234efa4c34e4374b96",
        ["Hardcore+"] = "f5a046e3fa9c5baa9a63ec8fb147bd2362a39679",
        ["Hardcore"] = "318b9fb4e5e119bfe784283bb9a4f7c71d64b33f",
        ["Immersive"] = "f16a64dd39fc3301a533850e858e972d17c6e0f5",
        ["Mercenary"] = "52fae80012569ff3576c65c813c6efe253a7c033",
        ["Mutant Hunter"] = "b619161dc7d4bb04d6ed3edff9e3d34b136bedcc",
        ["Outcast"] = "a12c4f4215d21aa366f1d7d5e96d2d35c1e7bc43",
        ["Scavenger"] = "9ae5adab84502ba292501d94fbdc48895c74650a",
        ["Smuggler"] = "2557eb63496a58a23efebe98f6b72c9dd91b53a1",
        ["Tactical"] = "ae64543b18affb9fff8207d9e4feff00865ab314",
        ["Wanderer"] = "74bc9e8b3b038f24c40b327f4ae91e03ed61489f",
    };

    // Exact stock files with LAIR POPULATION but before REFILL SPEED (2026-11-18).
    private static readonly Dictionary<string, string> PreLairRefillFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "02a886f73b3deb89d1291f879fe7419ab30c84b5",
        ["Field Medic"] = "f9b9f4b6fbe79a9cbbcd63675efed62d2ff0acbc",
        ["Hardcore+"] = "e42c2e31ca2fd02810e13766ecbb5e700a7842f0",
        ["Hardcore"] = "2a63d9d3f708d53abb7e6027606f844cd41c0eb5",
        ["Immersive"] = "111b8e426bfe9fdad7e8654c7be3fcb2c1e026e4",
        ["Mercenary"] = "02888de727537613b5f1731cbc12d9973370fabd",
        ["Mutant Hunter"] = "7cc81c5a41a464ddb4ae79b18fa09c9b1dae2efc",
        ["Outcast"] = "d636a8b47403a2cb9c4d8e9732fee842ca34db0d",
        ["Scavenger"] = "dd69ea8983f3016f97c6d40db9171ee2cf5a1672",
        ["Smuggler"] = "8da1b84a9476a4e53071f9a18c7dff4c899b175e",
        ["Tactical"] = "a91edf969bcf9f01781cbc37ce78af64fd9f12b1",
        ["Wanderer"] = "65972c7817b0831368f24c632bef0070c895e455",
    };

    // Exact stock files with the short-lived REFILL SPEED key (2026-11-18).
    private static readonly Dictionary<string, string> PreLairRespawnTimeFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "19cf294b0e0d76baacfedf5c833d21a80704e9d0",
        ["Field Medic"] = "316ef0d7210e29c40c86d982deca9032e864362e",
        ["Hardcore+"] = "01c28749eb0aa38d5f9e75bf9bec6d8eddd09b89",
        ["Hardcore"] = "05c432c7c47a3aa802279d657eafd819d1cd87aa",
        ["Immersive"] = "37388e42e9159bc65781d5ef0e3d60df45b6c1c6",
        ["Mercenary"] = "d464f0c369e9935547434d7158dd2be5fa6d3698",
        ["Mutant Hunter"] = "b2ac9b3eced7916103ae2f79d1e75cd5d24e65b4",
        ["Outcast"] = "5fc800be5425a980038d13d7c5322edbbdf84a0b",
        ["Scavenger"] = "a6953f15a176b297a2378880dc5a4b131cc748f4",
        ["Smuggler"] = "17978ea82d548c0475d9e8e3edddd16c865a15b5",
        ["Tactical"] = "c6a9c779ac5cbf74f3b7f0293e17b1287151939c",
        ["Wanderer"] = "b22aaa1df4326fd35bc8fbeafee1c32e6e380348",
    };

    // Exact stock files before ZONE WEATHER and TRADER RESTOCK (2026-11-18).
    private static readonly Dictionary<string, string> PreZoneWeatherFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "6c9b5c6d5935d8b4e9d5cb0dcdfc1e9fe54cdac2",
        ["Field Medic"] = "d9624820555dded65c8f75bb5daba7a9c95a35af",
        ["Hardcore+"] = "306fe171288363bdbe34f180e8213d058cba998b",
        ["Hardcore"] = "da147615c54b400742aaaee37ea7be79773dd69c",
        ["Immersive"] = "b9c9a79166063c55848eadf9659d38595c3d7d9e",
        ["Mercenary"] = "789dfac6c8f46e77324d4391dcf79cb8251f3ab2",
        ["Mutant Hunter"] = "a0ec1892c2a3d5cb5e552e886a0a9e3e65647b08",
        ["Outcast"] = "3d6837047b82dc91cf0a4f33f49401076113053b",
        ["Scavenger"] = "e1b1b15102560efbe4af1d4a293c91f895883af7",
        ["Smuggler"] = "01ab977303f9e405c6aef94c609fd026fd56532c",
        ["Tactical"] = "7afb493af3365d8550c5bbb44c5c54aac584ff82",
        ["Wanderer"] = "7a7a00e33fce3d777d77857baa1691b91c934a5b",
    };

    // Stock Hardcore before Pseudodog ABILITIES moved to howl and summons (2026-11-18):
    // it stored 2×, the old Master reference of a knob that did nothing.
    private static readonly Dictionary<string, string> PrePseudodogAbilityFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Hardcore"] = "3bc16c0d89a73d5b5c8a4bc6a01c8d4221c0a7c4",
    };

    // Pre-range-limit stock Wanderer (75 s warning). Upgrade only an exact,
    // untouched factory copy; never overwrite a user-customized preset.
    private static readonly Dictionary<string, string> PreCoverRangeFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Wanderer"] = "d5a1637e0953a24b539b9d408513edbea38f00b1",
    };

    // Exact stock files before SUMMON RATE (2026-11-18).
    private static readonly Dictionary<string, string> PreSummonRateFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "c105342add10bda6f23e05cf21963b24da93319b",
        ["Field Medic"] = "53f727d46df3a51480a08b357bc338f7cad6b9a3",
        ["Hardcore+"] = "ea4796099f8affd57642448f2b1892e8cd1f6f53",
        ["Hardcore"] = "6a30c61bc8dae7ecf8eb440db73786afa526680f",
        ["Immersive"] = "96a8e20b33e27770698c6f4359cfe35c0e463a58",
        ["Mercenary"] = "7761c94151363bf85b2b57cdb851d30b9cb0b552",
        ["Mutant Hunter"] = "97d2cd520891ecca94db639653535329a5ac5910",
        ["Outcast"] = "059df715cc193c52f1a312c8ba3f3a53f38be639",
        ["Scavenger"] = "ba16ebeb89c971b539952e235ab716756d629f1f",
        ["Smuggler"] = "767a3012c27ad711c21b5cf04dcab7b4b78aed38",
        ["Tactical"] = "ab62cca0d1bbc624d60d116c4c1c1f219b366d92",
        ["Wanderer"] = "338f2148291231c28fd9eb37752850ccf445ee67",
    };

    // Exact stock files before the per-move mutant knobs (2026-11-18).
    private static readonly Dictionary<string, string> PreMoveKnobFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "4bd5750a0a03a989e7e2e91b62c136828df5843d",
        ["Field Medic"] = "a58b445ebfdcd8fea491841386783604262f0984",
        ["Hardcore+"] = "be88a24c484ce827be44272612c13d8ffb5ee23a",
        ["Hardcore"] = "3e9d003f08da823597997fb7cc614dcaa42a48ba",
        ["Immersive"] = "39d0160a5cefe0baf1704dd4ac57a03826945f46",
        ["Mercenary"] = "d91cb070755e80f28d84f1dc115fc95785f09fda",
        ["Mutant Hunter"] = "447b1473d669b1ec075d6ab4ba57a19c95891719",
        ["Outcast"] = "82efad519f89c5f28ac6d0e9d1a5df8c70ddbed3",
        ["Scavenger"] = "c9eae6a8b899201d16f6dfd78d94c7b3491fc034",
        ["Smuggler"] = "978879a7075884fc64847ad860ddd27e45a6e9b2",
        ["Tactical"] = "4dad9804a774fa036c1e91277a3de0df934c8e07",
        ["Wanderer"] = "ef6483c22ba7a023b3619e41ea048c640ce9c7f2",
    };

    // Exact stock files before attack-only mutant knobs (2026-11-18).
    private static readonly Dictionary<string, string> PreAttackOnlyFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "1bacef43df413701522eb9c66b465d158d21af11",
        ["Field Medic"] = "e5f40029aa32f41ece2dbbc8eb7b071fd5ada5c2",
        ["Hardcore+"] = "3cbd5556d583bd24d07322670445d643489d0e6d",
        ["Hardcore"] = "1382de5d3e207e70934b0ededd4ea680e11562c3",
        ["Immersive"] = "665440d5407704a455ec4eb08a278feb3a7af3fe",
        ["Mercenary"] = "5849ebe0f0d6b34313d4795fc4204f8022d2ad50",
        ["Mutant Hunter"] = "4eacd967026f89df2eba9c1e2667ca0d146ec60d",
        ["Outcast"] = "5c42c2531c172b284d274bd79192ca91d64b74fe",
        ["Scavenger"] = "626f809e395b58b16de2be10519241a7c7a9989b",
        ["Smuggler"] = "2656aa0fa2c0a5f28897d476b4bcd1392e9542c4",
        ["Tactical"] = "b46ad32a11ccfb27f69fe4c361e09e174e15d0ea",
        ["Wanderer"] = "ebe7dc195e63a193723743bb22427b640e517c73",
    };

    // Exact stock files before the ABILITIES sliders folded into their knobs (2026-11-18).
    private static readonly Dictionary<string, string> PreAbilityKnobFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "48ed95a0b65125bbb60886d0d56f8c051fc1bae6",
        ["Field Medic"] = "714d66cea545eb750047e2bef2d7f452d8809424",
        ["Hardcore+"] = "a19da21c782b71dca1849ade86bf16d616b7665b",
        ["Hardcore"] = "4e50182e0bcadcde4a199e8583f29df98d8b952e",
        ["Immersive"] = "33b1fbf1b87cc92650f517dc93607cad76065569",
        ["Mercenary"] = "da0b96c9b5e79b3f7eb8766a52bd0391bc8f569e",
        ["Mutant Hunter"] = "866123830458a76da4e97f288b76033ed3170200",
        ["Outcast"] = "da2501667b8ff2fc3a98fc410ce7d1d7f8f7facd",
        ["Scavenger"] = "50c35db531df079e7b73b77594bec5d81fad8e34",
        ["Smuggler"] = "9ca2e1d8e1d54edc066037ffd5d01f8047b2df16",
        ["Tactical"] = "7b5d50ac5415f5eb4ab917bb2e80a36bf9670a87",
        ["Wanderer"] = "87a3da9b8715731f3e5b47bf8a7d9f14618063d1",
    };

    // Exact stock files before the ATTACKS sliders folded into their knobs (2026-11-18).
    private static readonly Dictionary<string, string> PreAttackKnobFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "07dd96d1c3684c257ce4fdce20c38b5bcd41a18b",
        ["Field Medic"] = "46d6e476041e96beca6ee3cab90274abf5810a48",
        ["Hardcore+"] = "73f309c2ace3a72c8d99d018345dd66cd23332b4",
        ["Hardcore"] = "16d5012ffb9e5632ca4caccabfdc01ab90e35451",
        ["Immersive"] = "824f6b8b89b8d989dfa5bfe53a369b7d1f0392b7",
        ["Mercenary"] = "b849ecbef599d819c1661cdc6e7fc05d855a3a5b",
        ["Mutant Hunter"] = "b1f5942c96c8f4aa9747347b18809b81002f9bf8",
        ["Outcast"] = "1e2ffc32590ae6231eee2756bdcb1fb1c8428d60",
        ["Scavenger"] = "bbb226619ff148d3b64a8be44c59d1a659c819e3",
        ["Smuggler"] = "e897a18f4e3d97e98966a0ce77ba42eaed634cfc",
        ["Tactical"] = "060bf070766328a1e6ff87e7f9607193cf3a6ace",
        ["Wanderer"] = "6a9aa3340e8bd8d0c1219f919ec782b2a26620ef",
    };

    // Exact stock files before the Controller DOGS knob was removed (2026-11-18).
    private static readonly Dictionary<string, string> PreControllerDogsFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "70a43390e748afbcce74e5421f7b5e17f09063db",
        ["Field Medic"] = "bafef06ec6f707de7422288e056918e6f6d9c481",
        ["Hardcore+"] = "3e13bcfdf71095a17a96d3c93ab5834f799d7ea0",
        ["Hardcore"] = "f226618538e432b1881bcfa51a4bd533a0306b47",
        ["Immersive"] = "2c8ed91673ffc56b6234e03c8ee65cdce010d7c3",
        ["Mercenary"] = "11471fcb559a27ae32f014c36f480e244b81567e",
        ["Mutant Hunter"] = "0e6c01fc27f8729c083854e90c7f57470bd0f4bb",
        ["Outcast"] = "a1a09e3daa5bc22a96c2f98eed974b1160b582fa",
        ["Scavenger"] = "9dc0f9b5372736ff51902947a3184a579fe8a14a",
        ["Smuggler"] = "c023eae70c6c1ac805236b0bc93f307d98988997",
        ["Tactical"] = "6b8d8227f2cf82a44b3f944372dcac8449067773",
        ["Wanderer"] = "0dc80072cf5c0d277c7bce01d5e928545b970bd5",
    };

    // Exact stock files before FALL DAMAGE (2026-11-18).
    private static readonly Dictionary<string, string> PreFallDamageFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "fd5197a3c847e6db91e653353d1efcef8487facb",
        ["Field Medic"] = "9671e2efa65d49972dd74057454080867f6a6e81",
        ["Hardcore+"] = "6a93abb0ff9951e7e4f53f5e7660e0c2f0f68c15",
        ["Hardcore"] = "f91168284cdbee813ab06bcd1b8d75e93b3a9196",
        ["Immersive"] = "3d1efa37061735c6c2cd8542c12540549105c68d",
        ["Mercenary"] = "4f935fadd463da1839f04d2072c8a8c6cf6f9a29",
        ["Mutant Hunter"] = "f26c01db94a003e27e9bc37ba9ae99852d9cdf70",
        ["Outcast"] = "c1b8a42a4009965af086350fd35bcac2a04eafa3",
        ["Scavenger"] = "f32c253de40ffbcb86a6d2c687902ac0af9468a8",
        ["Smuggler"] = "449d02d93d717ad385a63f4965282e826482af15",
        ["Tactical"] = "eefdfbb770d8596ec37d317644189a2c638fe545",
        ["Wanderer"] = "e8dd1db5f280af68842555dd3fe9796e259c0577",
    };

    // 2026-11-18 role-first vibe rework: 12 immediately preceding, byte-identical
    // factory presets. Never migrate player-edited copies or custom files.
    private static readonly Dictionary<string, string> PreVibeFactoryBlobs = new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "dc621d344a680b96dedc29b1d6fd15a106ab552a",
        ["Field Medic"] = "6d85f11321181a2bc782b9525a45068ad21dab2c",
        ["Hardcore+"] = "0691ba45acaa0fe786d57c45676ec4ba1e222c67",
        ["Hardcore"] = "7f5582fd23df602ac9d036996e90d7d38bf627f8",
        ["Immersive"] = "0ecaa94d5e42e3f3970364170a724df26e366fbc",
        ["Mercenary"] = "3882ed3f7cd01581b58d99e3e190f4b22fe13dd3",
        ["Mutant Hunter"] = "eab512b14001507a8a6abc99c7a9eb5599584754",
        ["Outcast"] = "c6e29480191e15d3559700cdff5ce06a15db6fbe",
        ["Scavenger"] = "46c514692049270fc355e82610d5c4b5e7ab4fd9",
        ["Smuggler"] = "3dd69178ef8eb739910cab13685be51f8da1383a",
        ["Tactical"] = "6f5df933eb205187cadc6c7df6d1f125fdc4f8bf",
        ["Wanderer"] = "cf8f627b52d5acb09aa18dc2425b1585d54ce351",
    };

    // 2026-11-18: exact stock profiles before role-specific scarcity
    // refinement. Player-edited factory names and custom presets are never replaced.
    private static readonly Dictionary<string, string> PreScarcityRefineFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "55d9446c972a108ae0f5c59d03bf774c95177a84",
        ["Field Medic"] = "21a45512782ff2efe9b3cbc074036f385c79fc96",
        ["Hardcore+"] = "10d601b0d60afa40c7a282591b0864f7eeaf8e6a",
        ["Hardcore"] = "d363f2ac77e1bb5626aaab7a371b1adc23ad8d2d",
        ["Immersive"] = "8d886d85d407acdf05b9517b61529c595bbed9d8",
        ["Mercenary"] = "785969dd4c770aca6e14c3f7c4b0a0f219315072",
        ["Mutant Hunter"] = "92f06e2e8deb99e8a88ed9c52d6a4a03f40af615",
        ["Outcast"] = "ebd9ac6f94efc6feb60f2f2230903912b378507b",
        ["Scavenger"] = "4f7e361bed496642f8aff368a5cfd1e18e0b1aca",
        ["Smuggler"] = "76c7e535dc3a1e59f3ab49fc345f20ca38fbb353",
        ["Tactical"] = "282bca62e4c7ed26668c7a4de7bc13077b9bbcbd",
        ["Wanderer"] = "f4166a7791858bcf98600aa3b1ae1822ace65041",
    };

    // 2026-11-18: factory healing times are tactical (5–10 s). Never overwrite
    // user-edited factory names; upgrade only exact old stock Git blob identities.
    private static readonly Dictionary<string, string> PreHealTimeFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "c51b0daa0f228ab4aade4f663c7f211d49d8b116",
        ["Field Medic"] = "3293a8996967f59eada054b0d5c4401a42650431",
        ["Hardcore+"] = "5aecc6080dcb2f8a8f062ccdaf57c5c1133bfdd7",
        ["Hardcore"] = "c448a2982c399ba75c56c819b003b8adbd72a982",
        ["Immersive"] = "c15555f62a5e1a68500e679a4f1c27dd3f0a2b36",
        ["Mercenary"] = "046015f798b29c937a05f1ae5018ef8acb065d57",
        ["Mutant Hunter"] = "ee8015e552d1771ebb245dfec4deb45495a6dee8",
        ["Outcast"] = "4686fdcf9f7770b52b416411af0b555da7d39ef2",
        ["Scavenger"] = "aadbdd82cc4bcbb1cb1ae211998cd9d316803605",
        ["Smuggler"] = "1afed671661ae01d3ed8839c2f8f94372458ce75",
        ["Tactical"] = "85ab6e1513789c4f794e8720c522e6dc83554dac",
        ["Wanderer"] = "e495c007cd6310ad00be8ce6b41fe7adf4a6b219",
    };

    // 2026-11-18: Scavenger no longer restores HP with bandages.
    // Exact former factory blob only; never overwrite player-customized presets.
    private static readonly Dictionary<string, string> PreBandageHpPolicyFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Scavenger"] = "162438f40e6615d7e0488cc4535b53f3c7a536fa",
    };

    // 2026-11-19: source-native differentiation of all 12 factory roles.
    // Only their immediately prior, byte-identical stock versions migrate.
    // Never replace player-edited factory-name files or custom presets.
    private static readonly Dictionary<string, string> PreRoleDiversityFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "a3d3b1941ac852811a4227b01c00213849293b32",
        ["Field Medic"] = "8f930eda1f0ced31911ce11b757839f86fc62519",
        ["Hardcore+"] = "36cdad5525ea93859df5925bee08dadfe685f689",
        ["Hardcore"] = "148f7e30aaa93c3427d129bb21020880da8f542b",
        ["Immersive"] = "ff152d39220cfdc59df9e9dc80135b980202ed0a",
        ["Mercenary"] = "81138ba62f0f96785c03c0d06c3e0baef90434b9",
        ["Mutant Hunter"] = "f7242fa033f5cee4d8484af502cfca1aa1aadc14",
        ["Outcast"] = "2be742c43b05d9f8fb31f33f87844a22ff59db09",
        ["Scavenger"] = "95004c3a01f27f85e66dc15b65e327cf4294fdf5",
        ["Smuggler"] = "80c6c81fbaad648e26abde97e884c6ade15d7141",
        ["Tactical"] = "8b7f848c8efd0916dc0bd4feb67880160ee68356",
        ["Wanderer"] = "3fa10467aa4b9826d928a7fca95a4cd28930d373",
    };

    // 2026-11-19: loose non-quest equipment becomes a profile choice.
    // Only exact previous factory blobs migrate, never player-edited files.
    private static readonly Dictionary<string, string> PreWorldRemovalPolicyFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "2187877248d2ee0b7de8497145081a59c377ef3d",
        ["Field Medic"] = "00af67cabd152d2279b10f8391341871376472c1",
        ["Hardcore"] = "b7b4d2878a96dc88d90751f989f0ae31b3869de8",
        ["Immersive"] = "d8347b83b0a1d09c1a4b8b662c5c430a8e060d73",
        ["Mercenary"] = "4544aabcd2766be21f28616bdc4d790711141ae3",
        ["Mutant Hunter"] = "09af3e4fc6108362e0fd0adab43f3873a2b75ab9",
        ["Outcast"] = "489983df241981a0b0c4abead96d5fbc572366a7",
        ["Smuggler"] = "0ed51d31358b877e5de8da18e5361f609a8ab70f",
        ["Tactical"] = "e930b45f67fa7a9de91fcd8e7dfc0be8ba6e2079",
        ["Wanderer"] = "d6a8ceeb9478ad22163e821cade6ec186180fcb1",
    };

    // 2026-11-19: updated human tactics and awareness for all twelve roles.
    // Match only exact previous factory Git blobs; customized profiles survive.
    private static readonly Dictionary<string, string> PreHumanRolesFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "c832deed788c7ca49c01fe51e6ffd7915e7f6ecc",
        ["Field Medic"] = "1be3a19d39eda2a3090b6e175492b277a4d35e29",
        ["Hardcore+"] = "13b7fcd19fb937b276126711310734c70846abcd",
        ["Hardcore"] = "41ae72c9f73479913265bfc0a588da838306eb2f",
        ["Immersive"] = "e786b0f118031001e59a0c593b63978c19349a3f",
        ["Mercenary"] = "a3d5c2c4ac0b212fbe1b3b64a3fb0e96287bca7d",
        ["Mutant Hunter"] = "4604ed9c0c333bdcd7917d471f75dad8a97df8db",
        ["Outcast"] = "d4147e63093fdb5e1b160c30e8e0d7b2fdbb38b4",
        ["Scavenger"] = "27bbf474ca294cbb616528a0cedee8ac775081f6",
        ["Smuggler"] = "02cbf5b66562137c96bcf2b62127d0d1ff083b4f",
        ["Tactical"] = "302ddcad4fe2b4416742b5e6f7f77285d56827fd",
        ["Wanderer"] = "942ea2b44744423e1f7748462443582c8cd16e41",
    };

    // Exact factory blobs before the shared drink hunger penalty.
    private static readonly Dictionary<string, string> PreDrinkHungerFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "4deacfdb6584d51eb9872c17c2829700d70e810b",
        ["Field Medic"] = "0a7306339ce61c089750b282fd55dcf68129b750",
        ["Hardcore+"] = "142a835266ca4d0733d94ba65b9710f118dbe902",
        ["Hardcore"] = "9ee7d7925850e6f4f7e7afcc0fad0bdf522626c9",
        ["Immersive"] = "dbe09ce8b54208ead64a68633c699d82f513833d",
        ["Mercenary"] = "d623b0fa1f7df510ebe41885a8671981d950555b",
        ["Mutant Hunter"] = "5d89921200dcca177a4c204372ae72a4cb2df10f",
        ["Outcast"] = "81a5477deaf93fbc97f09bdcef9881578c607b7b",
        ["Scavenger"] = "97659984d827e73e3c25e9632d9f41c47e104697",
        ["Smuggler"] = "22c67ee11087a86cfc1c30ea2916f50330c4af32",
        ["Tactical"] = "6c723d1eb53c92bc0f4e07d084dbccbe4adf315a",
        ["Wanderer"] = "d157e27454941d3d128dfed1504a03432b8ad72e",
    };

    // Factory blobs before splitting drink hunger and rebalancing profiles.
    private static readonly Dictionary<string, string> PreSplitDrinkHungerFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "09a248dac6beaa7bb857c6ee6d2d9b2a0c9ecb22",
        ["Field Medic"] = "09f197f74d8a4c48a322315b1e094726d1d4721e",
        ["Hardcore+"] = "bfb8b4d7bb086b1b13ace8166c88c6a88e9241d3",
        ["Hardcore"] = "bb4392082fa6031a00cf0350b7f3fcbffb7d3b18",
        ["Immersive"] = "46a0243e9bb84e16e35fe17432c18141a8b933e1",
        ["Mercenary"] = "d6fba0de5334b90ead8c977731b181078ee4e674",
        ["Mutant Hunter"] = "d85660f73969bdd3b44da21250f3950183b9f817",
        ["Outcast"] = "022b3520b112d7cbcf48ec667cd124853f205ce2",
        ["Scavenger"] = "efdb83aa78a92a3aa75ca84815e291ef7bbbd2ce",
        ["Smuggler"] = "7e1dfba36382d3a6e349f73ba476e875bfbbe034",
        ["Tactical"] = "ba2d06eac94c53f3e0c9095b144987c3e3a6e212",
        ["Wanderer"] = "9ed9952484859d0cbf52d9742f3eef8ea76eea79",
    };

    // Factory blobs before adding independent weapon base durability.
    private static readonly Dictionary<string, string> PreWeaponBaseDurabilityFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "2e931e3af5f0631150cf62414f64a45e46946038",
        ["Field Medic"] = "e3a0d443f0830f13dd2c06c93f6e25f562be4f11",
        ["Hardcore+"] = "639f3ce5122ccf39310151a5655a50264b7dca1a",
        ["Hardcore"] = "37bb15e66ae8bed4b8234c22b46682aa0df882e5",
        ["Immersive"] = "b60e5479b725391586bad176992f7f04f85a59c1",
        ["Mercenary"] = "307abff147e41b2f0a95f31564b5c200d887f338",
        ["Mutant Hunter"] = "f721f6036ab79ddfb2a0701d0c34149c1f483e5e",
        ["Outcast"] = "6c3f5c46e6c5f01e91725fdcfd48372225a4c8ea",
        ["Scavenger"] = "17614e81c9f352db33f20ac9d88276c33b978f43",
        ["Smuggler"] = "05fecf0658f82f32766e4f6a1ddeec12f49f7a2e",
        ["Tactical"] = "9e4efc8eff3a5bafb472d85a95639d43f69df842",
        ["Wanderer"] = "f64711070e94b7b21ee3c76b41d10f328b278c90",
    };

    // Factory blobs before role-specific weapon base durability balance.
    private static readonly Dictionary<string, string> PreWeaponCapacityBalanceFactoryBlobs =
        new(StringComparer.Ordinal)
    {
        ["Anomaly Runner"] = "6611d379112eeff6767ae830f4ea5b82131672de",
        ["Field Medic"] = "bce89c1118061b1353b90f9e15ad915fa09ea97a",
        ["Hardcore+"] = "b1cde442e182102ac54dc57b2bc75ac77b82f49b",
        ["Hardcore"] = "d13b2d202bec30d3b7950ea0a06aca9a5a660c2e",
        ["Immersive"] = "ca410f68b31f52968d4bb853865b66b47465df44",
        ["Mercenary"] = "e303c98ab0c4bd45a2905c50cba5e238961cff7b",
        ["Mutant Hunter"] = "127f911c694cc92a586b3ee445985196bd630d45",
        ["Outcast"] = "e7e00fd18b4f195003ddc60c44b2c27faa1af741",
        ["Scavenger"] = "1945701e986d07b5cfaedab44eb6fed62f1411e4",
        ["Smuggler"] = "ddf3737c1ebb05e6f62d2c9fe0ecd375e4b2a2ca",
        ["Tactical"] = "41ba61e528d7b0a237965bb95e363d15787c3d57",
        ["Wanderer"] = "a24ad4169f749701b1dce5492037f265c6f94a01",
    };

    private static bool IsUnmodifiedPreviousFactory(string name, string path)
    {
        if (!PreviousFactoryBlobs.TryGetValue(name, out var knownHash)
            && !PreAlifeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreCooldownFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreShortDurationFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreFullCoverageFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreScarcityBalanceFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWaterSplitFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreRoleRebalanceFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreConsumableRebalanceFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreFullDeepAuditFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreFinalCfgAuditFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreEffectiveALifeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreStashContentGearFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreStashMedicalFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreTierChanceFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreFoodSatietyFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreRoleCoverageFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWorldArmorRemovalFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWeaponArmorWeightFactoryBlobs.TryGetValue(name, out knownHash)
            && !Pre21FactoryBlobs.TryGetValue(name, out knownHash)
            && !PreMedicalMirrorFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreNewControlsFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWeatherHealTimeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreRespawnRetirementFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreLooseArtifactFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreMedicalBoxFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreSmartLootNeedFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreSmartLootSwitchFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreNpcSmartLootFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreSmartOddsFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreSmartGivesFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreThematicFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreLairPopulationFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreLairRefillFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreLairRespawnTimeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreZoneWeatherFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreCoverRangeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PrePseudodogAbilityFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreSummonRateFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreMoveKnobFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreAttackOnlyFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreAbilityKnobFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreAttackKnobFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreControllerDogsFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreFallDamageFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreVibeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreScarcityRefineFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreHealTimeFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreBandageHpPolicyFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreRoleDiversityFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWorldRemovalPolicyFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreHumanRolesFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreDrinkHungerFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreSplitDrinkHungerFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWeaponBaseDurabilityFactoryBlobs.TryGetValue(name, out knownHash)
            && !PreWeaponCapacityBalanceFactoryBlobs.TryGetValue(name, out knownHash))
            return false;

        try
        {
            // Git object identity = SHA1("blob " + byte length + NUL + exact bytes).
            // This deliberately rejects every user-edited version, including edits
            // to metadata, rather than guessing whether it is still a factory file.
            var bytes = File.ReadAllBytes(path);
            var header = Encoding.ASCII.GetBytes($"blob {bytes.Length}\0");
            var input = new byte[header.Length + bytes.Length];
            Buffer.BlockCopy(header, 0, input, 0, header.Length);
            Buffer.BlockCopy(bytes, 0, input, header.Length, bytes.Length);
            var actual = Convert.ToHexString(SHA1.HashData(input));
            return actual.Equals(knownHash, StringComparison.OrdinalIgnoreCase)
                || (PreAlifeFactoryBlobs.TryGetValue(name, out var preAlifeHash)
                    && actual.Equals(preAlifeHash, StringComparison.OrdinalIgnoreCase))
                || (PreCooldownFactoryBlobs.TryGetValue(name, out var preCooldownHash)
                    && actual.Equals(preCooldownHash, StringComparison.OrdinalIgnoreCase))
                || (PreShortDurationFactoryBlobs.TryGetValue(name, out var preDurationHash)
                    && actual.Equals(preDurationHash, StringComparison.OrdinalIgnoreCase))
                || (PreFullCoverageFactoryBlobs.TryGetValue(name, out var preFullCoverageHash)
                    && actual.Equals(preFullCoverageHash, StringComparison.OrdinalIgnoreCase))
                || (PreScarcityBalanceFactoryBlobs.TryGetValue(name, out var preScarcityHash)
                    && actual.Equals(preScarcityHash, StringComparison.OrdinalIgnoreCase))
                || (PreWaterSplitFactoryBlobs.TryGetValue(name, out var preWaterHash)
                    && actual.Equals(preWaterHash, StringComparison.OrdinalIgnoreCase))
                || (PreRoleRebalanceFactoryBlobs.TryGetValue(name, out var preRoleHash)
                    && actual.Equals(preRoleHash, StringComparison.OrdinalIgnoreCase))
                || (PreConsumableRebalanceFactoryBlobs.TryGetValue(name, out var preConsumableHash)
                    && actual.Equals(preConsumableHash, StringComparison.OrdinalIgnoreCase))
                || (PreFullDeepAuditFactoryBlobs.TryGetValue(name, out var preDeepHash)
                    && actual.Equals(preDeepHash, StringComparison.OrdinalIgnoreCase))
                || (PreFinalCfgAuditFactoryBlobs.TryGetValue(name, out var preFinalCfgHash)
                    && actual.Equals(preFinalCfgHash, StringComparison.OrdinalIgnoreCase))
                || (PreEffectiveALifeFactoryBlobs.TryGetValue(name, out var preEffectiveALifeHash)
                    && actual.Equals(preEffectiveALifeHash, StringComparison.OrdinalIgnoreCase))
                || (PreStashContentGearFactoryBlobs.TryGetValue(name, out var preStashHash)
                    && actual.Equals(preStashHash, StringComparison.OrdinalIgnoreCase))
                || (PreStashMedicalFactoryBlobs.TryGetValue(name, out var preMedicalHash)
                    && actual.Equals(preMedicalHash, StringComparison.OrdinalIgnoreCase))
                || (PreTierChanceFactoryBlobs.TryGetValue(name, out var tierChanceHash)
                    && actual.Equals(tierChanceHash, StringComparison.OrdinalIgnoreCase))
                || (PreFoodSatietyFactoryBlobs.TryGetValue(name, out var foodBeforeHash)
                    && actual.Equals(foodBeforeHash, StringComparison.OrdinalIgnoreCase))
                || (PreRoleCoverageFactoryBlobs.TryGetValue(name, out var preRoleCoverageHash)
                    && actual.Equals(preRoleCoverageHash, StringComparison.OrdinalIgnoreCase))
                || (PreWorldArmorRemovalFactoryBlobs.TryGetValue(name, out var preArmorHash)
                    && actual.Equals(preArmorHash, StringComparison.OrdinalIgnoreCase))
                || (PreWeaponArmorWeightFactoryBlobs.TryGetValue(name, out var preWeightHash)
                    && actual.Equals(preWeightHash, StringComparison.OrdinalIgnoreCase))
                || (Pre21FactoryBlobs.TryGetValue(name, out var pre21Hash)
                    && actual.Equals(pre21Hash, StringComparison.OrdinalIgnoreCase))
                || (PreMedicalMirrorFactoryBlobs.TryGetValue(name, out var preMirrorHash)
                    && actual.Equals(preMirrorHash, StringComparison.OrdinalIgnoreCase))
                || (PreNewControlsFactoryBlobs.TryGetValue(name, out var preNewControlsHash)
                    && actual.Equals(preNewControlsHash, StringComparison.OrdinalIgnoreCase))
                || (PreWeatherHealTimeFactoryBlobs.TryGetValue(name, out var preWeatherHealTimeHash)
                    && actual.Equals(preWeatherHealTimeHash, StringComparison.OrdinalIgnoreCase))
                || (PreRespawnRetirementFactoryBlobs.TryGetValue(name, out var preRespawnHash)
                    && actual.Equals(preRespawnHash, StringComparison.OrdinalIgnoreCase))
                || (PreLooseArtifactFactoryBlobs.TryGetValue(name, out var preLooseArtifactHash)
                    && actual.Equals(preLooseArtifactHash, StringComparison.OrdinalIgnoreCase))
                || (PreMedicalBoxFactoryBlobs.TryGetValue(name, out var preMedicalBoxHash)
                    && actual.Equals(preMedicalBoxHash, StringComparison.OrdinalIgnoreCase))
                || (PreSmartLootNeedFactoryBlobs.TryGetValue(name, out var preSmartNeedHash)
                    && actual.Equals(preSmartNeedHash, StringComparison.OrdinalIgnoreCase))
                || (PreSmartLootSwitchFactoryBlobs.TryGetValue(name, out var preSmartSwitchHash)
                    && actual.Equals(preSmartSwitchHash, StringComparison.OrdinalIgnoreCase))
                || (PreNpcSmartLootFactoryBlobs.TryGetValue(name, out var preNpcSmartHash)
                    && actual.Equals(preNpcSmartHash, StringComparison.OrdinalIgnoreCase))
                || (PreSmartOddsFactoryBlobs.TryGetValue(name, out var preSmartOddsHash)
                    && actual.Equals(preSmartOddsHash, StringComparison.OrdinalIgnoreCase))
                || (PreSmartGivesFactoryBlobs.TryGetValue(name, out var preSmartGivesHash)
                    && actual.Equals(preSmartGivesHash, StringComparison.OrdinalIgnoreCase))
                || (PreThematicFactoryBlobs.TryGetValue(name, out var preThematicHash)
                    && actual.Equals(preThematicHash, StringComparison.OrdinalIgnoreCase))
                || (PreLairPopulationFactoryBlobs.TryGetValue(name, out var preLairHash)
                    && actual.Equals(preLairHash, StringComparison.OrdinalIgnoreCase))
                || (PreLairRefillFactoryBlobs.TryGetValue(name, out var preLairRefillHash)
                    && actual.Equals(preLairRefillHash, StringComparison.OrdinalIgnoreCase))
                || (PreLairRespawnTimeFactoryBlobs.TryGetValue(name, out var preLairRespawnHash)
                    && actual.Equals(preLairRespawnHash, StringComparison.OrdinalIgnoreCase))
                || (PreZoneWeatherFactoryBlobs.TryGetValue(name, out var preZoneWeatherHash)
                    && actual.Equals(preZoneWeatherHash, StringComparison.OrdinalIgnoreCase))
                || (PreCoverRangeFactoryBlobs.TryGetValue(name, out var preCoverRangeHash)
                    && actual.Equals(preCoverRangeHash, StringComparison.OrdinalIgnoreCase))
                || (PrePseudodogAbilityFactoryBlobs.TryGetValue(name, out var prePseudodogHash)
                    && actual.Equals(prePseudodogHash, StringComparison.OrdinalIgnoreCase))
                || (PreSummonRateFactoryBlobs.TryGetValue(name, out var preSummonHash)
                    && actual.Equals(preSummonHash, StringComparison.OrdinalIgnoreCase))
                || (PreMoveKnobFactoryBlobs.TryGetValue(name, out var preMoveKnobHash)
                    && actual.Equals(preMoveKnobHash, StringComparison.OrdinalIgnoreCase))
                || (PreAttackOnlyFactoryBlobs.TryGetValue(name, out var preAttackOnlyHash)
                    && actual.Equals(preAttackOnlyHash, StringComparison.OrdinalIgnoreCase))
                || (PreAbilityKnobFactoryBlobs.TryGetValue(name, out var preAbilityKnobHash)
                    && actual.Equals(preAbilityKnobHash, StringComparison.OrdinalIgnoreCase))
                || (PreAttackKnobFactoryBlobs.TryGetValue(name, out var preAttackKnobHash)
                    && actual.Equals(preAttackKnobHash, StringComparison.OrdinalIgnoreCase))
                || (PreControllerDogsFactoryBlobs.TryGetValue(name, out var preControllerDogsHash)
                    && actual.Equals(preControllerDogsHash, StringComparison.OrdinalIgnoreCase))
                || (PreFallDamageFactoryBlobs.TryGetValue(name, out var preFallDamageHash)
                    && actual.Equals(preFallDamageHash, StringComparison.OrdinalIgnoreCase))
                || (PreVibeFactoryBlobs.TryGetValue(name, out var preVibeHash)
                    && actual.Equals(preVibeHash, StringComparison.OrdinalIgnoreCase))
                || (PreScarcityRefineFactoryBlobs.TryGetValue(name, out var preScarcityRefineHash)
                    && actual.Equals(preScarcityRefineHash, StringComparison.OrdinalIgnoreCase))
                || (PreHealTimeFactoryBlobs.TryGetValue(name, out var preHealTimeHash)
                    && actual.Equals(preHealTimeHash, StringComparison.OrdinalIgnoreCase))
                || (PreBandageHpPolicyFactoryBlobs.TryGetValue(name, out var preBandageHpHash)
                    && actual.Equals(preBandageHpHash, StringComparison.OrdinalIgnoreCase))
                || (PreRoleDiversityFactoryBlobs.TryGetValue(name, out var preRoleDiversityHash)
                    && actual.Equals(preRoleDiversityHash, StringComparison.OrdinalIgnoreCase))
                || (PreWorldRemovalPolicyFactoryBlobs.TryGetValue(name, out var preWorldRemovalHash)
                    && actual.Equals(preWorldRemovalHash, StringComparison.OrdinalIgnoreCase))
                || (PreHumanRolesFactoryBlobs.TryGetValue(name, out var preHumanRolesHash)
                    && actual.Equals(preHumanRolesHash, StringComparison.OrdinalIgnoreCase))
                || (PreDrinkHungerFactoryBlobs.TryGetValue(name, out var preDrinkHungerHash)
                    && actual.Equals(preDrinkHungerHash, StringComparison.OrdinalIgnoreCase))
                || (PreSplitDrinkHungerFactoryBlobs.TryGetValue(name, out var preSplitDrinkHungerHash)
                    && actual.Equals(preSplitDrinkHungerHash, StringComparison.OrdinalIgnoreCase))
                || (PreWeaponBaseDurabilityFactoryBlobs.TryGetValue(name, out var preWeaponBaseDurabilityHash)
                    && actual.Equals(preWeaponBaseDurabilityHash, StringComparison.OrdinalIgnoreCase))
                || (PreWeaponCapacityBalanceFactoryBlobs.TryGetValue(name, out var preWeaponCapacityBalanceHash)
                    && actual.Equals(preWeaponCapacityBalanceHash, StringComparison.OrdinalIgnoreCase));
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static void RetireRcSignalPreset(string directory)
    {
        var previous = Path.Combine(directory, RetiredRcSignalFileName);
        if (!File.Exists(previous))
            return;

        var bytes = File.ReadAllBytes(previous);
        var prefix = Encoding.ASCII.GetBytes($"blob {bytes.Length}\0");
        var combined = new byte[prefix.Length + bytes.Length];
        Buffer.BlockCopy(prefix, 0, combined, 0, prefix.Length);
        Buffer.BlockCopy(bytes, 0, combined, prefix.Length, bytes.Length);
        var actualBlob = Convert.ToHexString(SHA1.HashData(combined));
        if (actualBlob.Equals(RetiredRcSignalStockBlob, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(previous);
            return;
        }

        // Keep customized copies recoverable, but out of the active picker.
        var archived = Path.Combine(directory, "Archived");
        Directory.CreateDirectory(archived);
        var destination = Path.Combine(archived, RetiredRcSignalFileName);
        for (var suffix = 1; File.Exists(destination); suffix++)
            destination = Path.Combine(archived, $"RC - CFG Signal ({suffix}).json");
        File.Move(previous, destination);
    }

    private static void EnsureReadmeIfPossible(string readmePath)
    {
        // README is documentation, not runtime state. Never rewrite an existing
        // file: Windows installs may carry read-only/archive attributes or ACLs.
        if (File.Exists(readmePath))
            return;

        try
        {
            WriteEmbedded(ReadmeResourceName, readmePath);
        }
        catch (UnauthorizedAccessException)
        {
            // A read-only installation can still run from its embedded factory
            // presets. Missing optional documentation must not abort startup.
        }
        catch (IOException)
        {
            // Treat only the README as best-effort; required preset writes below
            // still fail normally if the Presets directory itself is unusable.
        }
    }

    private static string ReadEmbedded(string resourceName)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
            ?? throw new InvalidDataException($"Embedded preset resource '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static void WriteEmbedded(string resourceName, string destinationPath)
        => File.WriteAllText(destinationPath, ReadEmbedded(resourceName));
}
