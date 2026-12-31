using HarmonyLib;
using MegaCrit.Sts2.Core.Timeline;

namespace TheSorceressMod.TheSorceressModCode.Patches;

[HarmonyPatch]
public class SorceressEpochPortraitPatch
{
    [HarmonyPatch(typeof(EpochModel), nameof(EpochModel.ResolvedPortraitPath), MethodType.Getter)]
    [HarmonyPostfix]
    public static void PlaceholderPortraitPathPostfix(EpochModel __instance, ref string __result)
    {
        if (__instance.Id.StartsWith("THESORCERESSMOD-"))
        {
            __result = "res://TheSorceressMod/images/epochs/" + __instance.Id.ToLowerInvariant() + ".png";
        }
    }

    [HarmonyPatch(typeof(EpochModel), "PackedPortraitPath", MethodType.Getter)]
    [HarmonyPostfix]
    public static void SorceressPortraitPathPostfix(EpochModel __instance, ref string __result)
    {
        if (__instance.Id.StartsWith("THESORCERESSMOD-"))
        {
            __result = "res://TheSorceressMod/images/epochs/" + __instance.Id.ToLowerInvariant() + "_small.png";
        }
    }
}