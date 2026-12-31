using HarmonyLib;
using MegaCrit.Sts2.Core.Timeline;
using MegaCrit.Sts2.Core.Timeline.Epochs;
using TheSorceressMod.TheSorceressModCode.Epochs;

namespace TheSorceressMod.TheSorceressModCode.Patches;

[HarmonyPatch(typeof(NeowEpoch), "GetTimelineExpansion")]
public static class SorceressNeowExpansionPatch
{
    private static EpochModel[]? _patchedModels;
    
    [HarmonyPostfix]
    public static void Postfix(ref EpochModel[] __result)
    {
        if (_patchedModels != null)
            __result = _patchedModels;
        var list = new List<EpochModel>(__result);
        EpochModel? epoch = (EpochModel?)Activator.CreateInstance(typeof (Sorceress4Epoch));
        if (epoch == null)
            return;
        if (list.All(e => e.Id != epoch.Id))
        {
            list.Add(epoch);
            _patchedModels = list.ToArray();
            __result = list.ToArray();
        }
        __result = list.ToArray();
    }
}