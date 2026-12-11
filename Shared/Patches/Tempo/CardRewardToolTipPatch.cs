using BaseLib.Abstracts;
using DiceTheSpire.Inventor;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(CardReward), "OnSelect")]
public class CardRewardToolTipPatch() : CustomSingletonModel(HookType.Run)
{
    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        TheInventorCard.EnableTipsOnCards.Remove(card);
        newCard = card;
        return false;
    }

    [TempoAsyncPrefix]
    public static void AddGadgetTipToCards(CardReward __instance)
    {
        if (__instance.Player.Character is TheInventor)
        {
            TheInventorCard.EnableTipsOnCards.AddRange(__instance.Cards);
        }
    }

    [TempoAsyncPostfix]
    public static void RemoveTipsAfterRewardIsSelected(CardReward __instance)
    {
        if (__instance.Player.Character is TheInventor)
        {
            TheInventorCard.EnableTipsOnCards.RemoveAll(__instance.Cards.Contains);
        }
    }
}