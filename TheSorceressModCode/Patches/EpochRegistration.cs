using System.Reflection;
using MegaCrit.Sts2.Core.Timeline;
using TheSorceressMod.TheSorceressModCode.Epochs;

namespace TheSorceressMod.TheSorceressModCode.Patches;

// The epoch implementation was originally copied from mremingtonb's early Hermit port, but it's become clear to me since then that code was largely if not entirely AI-produced.
// So I've gone back and rewritten it all to be if nothing else way more clean and readable.

public static class EpochRegistration
{
    internal static readonly Type[] SorceressEpochTypes =
    [
        typeof(Sorceress1Epoch),
        typeof(Sorceress2Epoch),
        typeof(Sorceress3Epoch),
        typeof(Sorceress4Epoch),
        typeof(Sorceress5Epoch),
        typeof(Sorceress6Epoch),
        typeof(Sorceress7Epoch)
    ];

    public static void RegisterEpochs()
    {
        RegisterEpochModels();
        RegisterStoryModel();
    }

    private static void RegisterEpochModels()
    {
        foreach (var type in SorceressEpochTypes)
        {
            EpochModel? epoch = (EpochModel?)Activator.CreateInstance(type);
            if (epoch == null)
                continue;
            string id = epoch.Id;

            if (EpochModel._epochTypeDictionary.ContainsKey(id))
            {
                continue;
            }

            EpochModel._epochTypeDictionary[id] = type;
            EpochModel._typeToIdDictionary[type] = id;
            EpochModel._allEpochs.Add(type);
        }
        EpochModel._allEpochIds = null;
        MainFile.Logger.Info("Sorceress Epochs registered");
    }

    private static void RegisterStoryModel()
    {
        string storyId = SorceressStory.PublicId;
        if (StoryModel._storyTypeDictionary.ContainsKey(storyId))
        {
            return;
        }
        StoryModel._storyTypeDictionary[storyId] = typeof(SorceressStory);
        MainFile.Logger.Info("Sorceress Story registered");
    }
}