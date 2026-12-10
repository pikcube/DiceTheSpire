using System.Data;
using System.Reflection;
using DiceTheSpire.Shared.Utility;
using HarmonyLib;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Pikcube.Common.Code.Utility;

namespace DiceTheSpire.Shared.Patches;

[HarmonyPatch]
public static class ModifyCardOnPlay
{
    [UsedImplicitly]
    public static IEnumerable<MethodBase> TargetMethods()
    {
        return PatchingUtilities.TargetMethodOverrides(typeof(CardModel), "OnPlay");
    }

    [UsedImplicitly]
    [HarmonyPrefix]
    public static bool Prefix(ref Task __result, object __instance, PlayerChoiceContext __0, CardPlay __1)
    {
        CardModel card = __instance as CardModel ?? throw new NoNullAllowedException();
        if (card.RunState is null)
        {
            return true;
        }

        if (!DiceyHooks.TryModifyUnplayableOnPlay(card.RunState, card.CombatState, card, out Func<PlayerChoiceContext, CardPlay, Task> newOnPlay))
        {
            return true;
        }

        __result = newOnPlay(__0, __1);
        return false;
    }
}