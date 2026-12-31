using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Timeline;
using TheSorceressMod.TheSorceressModCode.Epochs;

namespace TheSorceressMod.TheSorceressModCode.Patches;

/// <summary>
/// It turns out that setting up an epoch implementation isn't TOO bad. There's a lot of moving parts you need to patch but the patching itself is straightforward.
/// I originally figured out how to handle epochs by looking at mremingtonb's Hermit port, but that was heavily vibe-coded and it made the patching seem way more complicated than it actually is.
/// I've rewritten the code by hand so you can actually follow what's happening and it's not a pain in the ass.
/// </summary>
[HarmonyPatch]
public static class SorceressEpochUnlockPatches
{
    [HarmonyPatch(typeof(ProgressSaveManager), "ObtainCharUnlockEpoch")]
    [HarmonyPostfix]
    public static void SorceressUnlockEpochPostfix(ProgressSaveManager __instance, Player localPlayer, int act)
    {
        if (!(localPlayer.Character is Character.TheSorceressMod))
            return;
        EpochModel? epoch = act switch
        {
            0 => EpochModel.Get(EpochModel.GetId<Sorceress5Epoch>()),
            1 => EpochModel.Get(EpochModel.GetId<Sorceress6Epoch>()),
            2 => EpochModel.Get(EpochModel.GetId<Sorceress1Epoch>()),
            _ => null
        };
        if (epoch != null)
        {
            __instance.TryObtainEpochMidRun(epoch, localPlayer);
        }
    }
    
    [HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenElitesDefeatedEpoch")]
    [HarmonyPostfix]
    public static void SorceressEliteEpochPostfix(ProgressSaveManager __instance, Player localPlayer)
    {
        if (!(localPlayer.Character is Character.TheSorceressMod))
            return;
        EpochModel epoch = EpochModel.Get(EpochModel.GetId<Sorceress3Epoch>());
        HashSet<ModelId> eliteEncounterIds = ProgressSaveManager.GetEliteEncounters();
        int eliteWins = 0;
        foreach (EncounterStats stats in SaveManager.Instance.Progress.EncounterStats.Values.Where(s => eliteEncounterIds.Contains(s.Id)))
        {
            foreach (FightStats fightStat in stats.FightStats)
            {
                if (fightStat.Character == localPlayer.Character.Id)
                {
                    eliteWins += fightStat.Wins;
                    break;
                }
            }
        }
        if (eliteWins >= 15)
        {
            __instance.TryObtainEpochMidRun(epoch, localPlayer);
        }
    }

    [HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenBossesDefeatedEpoch")]
    [HarmonyPostfix]
    public static void SorceressBossEpochPostfix(ProgressSaveManager __instance, Player localPlayer)
    {
        if (!(localPlayer.Character is Character.TheSorceressMod))
            return;
        EpochModel epoch = EpochModel.Get(EpochModel.GetId<Sorceress2Epoch>());
        HashSet<ModelId> bossEncounters = ModelDb.Acts
            .SelectMany((ActModel a) => a.AllBossEncounters.Select((EncounterModel e) => ((AbstractModel)e).Id))
            .ToHashSet();
        int bossWins = 0;
        foreach (EncounterStats stats in SaveManager.Instance.Progress.EncounterStats.Values.Where(s => bossEncounters.Contains(s.Id)))
        {
            foreach (FightStats fightStat in stats.FightStats)
            {
                if (fightStat.Character == localPlayer.Character.Id)
                {
                    bossWins += fightStat.Wins;
                    break;
                }
            }
        }
        if (bossWins >= 15)
        {
            __instance.TryObtainEpochMidRun(epoch, localPlayer);
        }
    }


    [HarmonyPatch(typeof(ProgressSaveManager), "CheckAscensionOneCompleted")]
    [HarmonyPostfix]
    public static void SorceressAscensionEpochPostfix(ProgressSaveManager __instance,
        SerializablePlayer serializablePlayer, SerializableRun serializableRun)
    {
        if (serializableRun.Ascension != 1 || serializablePlayer.CharacterId == null)
            return;
        if (serializablePlayer.CharacterId == ModelDb.GetId<Character.TheSorceressMod>())
        {
            EpochModel epoch = EpochModel.Get(EpochModel.GetId<Sorceress7Epoch>());
            __instance.TryObtainEpochPostRun(epoch, serializablePlayer, serializableRun);
        }
    }

    [HarmonyPatch(typeof(ProgressSaveManager), "PostRunUnlockCharacterEpochCheck")]
    [HarmonyPostfix]
    public static void UnlockSorceressEpochPostfix(ProgressSaveManager __instance, SerializablePlayer serializablePlayer, SerializableRun serializableRun)
    {
        if (serializablePlayer.CharacterId != ModelDb.GetId<Character.TheSorceressMod>())
        {
            return;
        }
        EpochModel epoch = EpochModel.Get(EpochModel.GetId<Sorceress4Epoch>());
        __instance.TryObtainEpochPostRun(epoch, serializablePlayer, serializableRun);
    }

    [HarmonyPatch(typeof(SaveManager), "GetCardUnlockEpochIds")]
    [HarmonyPostfix]
    public static void SorceressCardEpochIdsPostfix(ref string[] __result)
    {
        List<string> list = new List<string>(__result)
        {
            EpochModel.GetId<Sorceress3Epoch>(),
            EpochModel.GetId<Sorceress5Epoch>(),
            EpochModel.GetId<Sorceress7Epoch>(),
        };
        __result = list.ToArray();
    }

    [HarmonyPatch(typeof(SaveManager), "GetRelicUnlockEpochIds")]
    [HarmonyPostfix]
    public static void SorceressRelicEpochIdsPostfix(ref string[] __result)
    {
        List<string> list = new List<string>(__result)
        {
            EpochModel.GetId<Sorceress2Epoch>(),
            EpochModel.GetId<Sorceress6Epoch>()
        };
        __result = list.ToArray();
    }
}