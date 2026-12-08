using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Cards;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(Disintegration), nameof(Disintegration.OnChosen))]
public class DisintegrationPatch() : CustomSingletonModel(HookType.Combat)
{
    public static bool IsKnowledgeDemonDoingStuff => DisintegrationsInProgress.Count > 0;

    private static List<Disintegration> DisintegrationsInProgress { get; } = [];

    public override Task BeforeCombatStart()
    {
        DisintegrationsInProgress.Clear();
        return Task.CompletedTask;
    }

    public static void Prefix(Disintegration __instance)
    {
        DisintegrationsInProgress.Add(__instance);
    }

    public static void Postfix(Disintegration __instance)
    {
        DisintegrationsInProgress.Remove(__instance);
    }
}