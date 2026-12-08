using DiceTheSpire.Shared.Utility;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace DiceTheSpire.Shared.Patches.Harmony;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.CanPlay), [typeof(UnplayableReason), typeof(AbstractModel)], [ArgumentType.Out, ArgumentType.Out])]
public static class ModifyUnplayableBehaviorPatches
{
    public static bool Postfix(bool __result, CardModel __instance, ref UnplayableReason reason, ref AbstractModel? preventer)
    {
        if (__result || __instance.RunState is null || (reason ^ UnplayableReason.HasUnplayableKeyword) != 0)
        {
            return __result;
        }

        bool shouldModify = DiceyHooks.OnModifyUnplayableBehavior(__instance.RunState, __instance.CombatState, __instance);

        if (!shouldModify)
        {
            return __result;
        }

        reason = UnplayableReason.None;
        preventer = null;
        return shouldModify;
    }
}