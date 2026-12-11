using DiceTheSpire.Shared.Commands;
using DiceTheSpire.Shared.DynamicVars;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

public static class RerollPatches
{
    [TempoPatch(typeof(ConfusedPower), "AfterCardDrawn")]
    public static class ConfusedPatch
    {
        public static async Task<ITempoReturn> Prefix(PlayerChoiceContext choiceContext, ConfusedPower __instance, CardModel card)
        {
            if (!RangeVars.TryGet(card, out _, out _) || card.Owner != __instance.Owner.Player || card.EnergyCost.Canonical < 0)
            {
                return TempoReturn.Continue();
            }
            await RerollCmd.RerollAsync(choiceContext, card, RerollDuration.Combat);
            return TempoReturn.Return();
        }
    }

    [TempoPatch(typeof(Slither), "AfterCardDrawn")]
    public static class SlitherPatch
    {
        public static async Task<ITempoReturn> Prefix(PlayerChoiceContext choiceContext, Slither __instance, CardModel card)
        {
            if (!RangeVars.TryGet(card, out _, out _) || card != __instance.Card || __instance.Card.Pile?.Type != PileType.Hand)
            {
                return TempoReturn.Continue();
            }


            await RerollCmd.RerollAsync(choiceContext, card, RerollDuration.Combat);
            return TempoReturn.Return();
        }
    }

    [TempoPatch(typeof(SneckoOil), "OnUse")]
    public static class SneckoOilPatch
    {
        public static async Task<ITempoReturn> Prefix(SneckoOil __instance, PlayerChoiceContext choiceContext,
            Creature? target)
        {
            ArgumentNullException.ThrowIfNull(target?.Player);
            NCombatRoom.Instance?.PlaySplashVfx(target, new Color("6ec46f"));
            await CardPileCmd.Draw(choiceContext, __instance.DynamicVars.Cards.BaseValue, target.Player);
            foreach (CardModel card in PileType.Hand.GetPile(target.Player).Cards.Where(c => !c.EnergyCost.CostsX))
            {
                await RerollCmd.RerollAsync(choiceContext, card, RerollDuration.UntilEndOfTurnOrPlayed);
            }

            return TempoReturn.Return();
        }
    }
}