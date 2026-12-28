using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Cards;
using TempoLib;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(Amnesia), nameof(Amnesia.OnChosen))]
public class AmnesiaPatch() : CustomSingletonModel(HookType.Combat)
{
    public static bool IsKnowledgeDemonDoingStuff => AmnesiasInProgress.Count > 0;

    private static List<WasteAway> AmnesiasInProgress { get; } = [];

    public override Task BeforeCombatStart()
    {
        AmnesiasInProgress.Clear();
        return Task.CompletedTask;
    }

    public static void Prefix(WasteAway __instance)
    {
        AmnesiasInProgress.Add(__instance);
    }

    public static void Postfix(WasteAway __instance)
    {
        AmnesiasInProgress.Remove(__instance);
    }
}