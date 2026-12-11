using System.Reflection;
using DiceTheSpire.Shared.Utility;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Pikcube.Common.Code.Utility;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch]
public static class ModifyCardOnPlay
{
    [UsedImplicitly]
    static IEnumerable<MethodBase> TargetMethods() =>
        PatchingUtilities.TargetMethodOverrides(typeof(CardModel), "OnPlay");

    public static async Task<ITempoReturn> Prefix(CardModel __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (__instance.RunState is null || 
            !__instance.Keywords.Contains(CardKeyword.Unplayable) || 
            !DiceyHooks.TryModifyUnplayableOnPlay(__instance.RunState, __instance.CombatState, __instance, out Func<PlayerChoiceContext, CardPlay, Task> newOnPlay))
        {
            return TempoReturn.Continue();
        }

        await newOnPlay(choiceContext, cardPlay);
        return TempoReturn.Return();
    }
}