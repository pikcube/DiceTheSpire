using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(Sloth), nameof(Sloth.OnChosen))]
public class SlothPatch() : CustomSingletonModel(HookType.Combat)
{
    public static bool IsKnowledgeDemonDoingStuff => SlothsInProgress.Count > 0;

    private static List<Sloth> SlothsInProgress { get; } = [];

    public override Task BeforeCombatStart()
    {
        SlothsInProgress.Clear();
        return Task.CompletedTask;
    }

    public static void Prefix(Sloth __instance)
    {
        SlothsInProgress.Add(__instance);
    }

    public static void Postfix(Sloth __instance)
    {
        SlothsInProgress.Remove(__instance);
    }
}