using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Rooms;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(MindRot), nameof(MindRot.OnChosen))]
public class MindRotPatch() : CustomSingletonModel(HookType.Combat)
{
    [TempoAsyncPrefix]
    public static void SignalOnChosenStart(MindRot __instance)
    {
        MindRotsInProgress.Add(__instance);
    }

    [TempoAsyncPostfix]
    public static void SignalOnChosenComplete(MindRot __instance)
    {
        MindRotsInProgress.Remove(__instance);
    }

    public static bool IsKnowledgeDemonDoingStuff => MindRotsInProgress.Count > 0;

    private static List<MindRot> MindRotsInProgress { get; } = [];

    public override Task BeforeCombatStart()
    {
        MindRotsInProgress.Clear();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        MindRotsInProgress.Clear();
        return Task.CompletedTask;
    }
}