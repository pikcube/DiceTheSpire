using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.ValueProps;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Harmony;

[TempoPatch(typeof(BlockPotion), "OnUse")]
public static class TempoTestPatches
{
    [TempoAsyncPrefix]
    public static async Task<ITempoReturn> BlockPotionsNowDamageYou(PlayerChoiceContext choiceContext, Creature? target)
    {
        ArgumentNullException.ThrowIfNull(target);
        await CreatureCmd.Damage(choiceContext, target, 12, DamageProps.nonCardUnpowered, null, null);
        return TempoReturn.Return();
    }
}