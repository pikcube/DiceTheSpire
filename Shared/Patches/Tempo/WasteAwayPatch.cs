using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;

namespace DiceTheSpire.Shared.Patches.Tempo;

[HarmonyPatch(typeof(WasteAway), nameof(WasteAway.OnChosen))]
public class WasteAwayPatch() : CustomSingletonModel(HookType.Combat)
{
    public static bool IsKnowledgeDemonDoingStuff => WasteAwaysInProgress.Count > 0;

    private static List<WasteAway> WasteAwaysInProgress { get; } = [];

    public override Task BeforeCombatStart()
    {
        WasteAwaysInProgress.Clear();
        return Task.CompletedTask;
    }

    public static void Prefix(WasteAway __instance)
    {
        WasteAwaysInProgress.Add(__instance);
    }

    public static void Postfix(WasteAway __instance)
    {
        WasteAwaysInProgress.Remove(__instance);
    }
}