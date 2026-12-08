using DiceTheSpire.Shared.Utility;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using Pikcube.Common.Code.Extensions;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(HealRestSiteOption), nameof(HealRestSiteOption.OnSelect))]
public class HealRestSiteOptionPatches
{
    public static async Task PostfixAsync(HealRestSiteOption __instance)
    { 
        Player? p = __instance.PrivatePropertyWrapper<RestSiteOption, Player>("Owner").Value;

        if (p is not null)
        {
            await DiceyHooks.BetterAfterRestingAsync(p.RunState, p.Creature.CombatState, p);
        }
    }
}