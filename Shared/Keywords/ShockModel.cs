using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using BaseLib.Utils;
using DiceTheSpire.Shared.Extensions;
using DiceTheSpire.Shared.Listeners;
using DiceTheSpire.Shared.Utility;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Shared.Keywords;

public class ShockModel() : CustomSingletonModel(HookType.Combat)
{
    private static readonly SpireField<CardModel, bool> ShockOnPlaySpireField = new(() => false);

    [CustomEnum, KeywordProperties(AutoKeywordPosition.After), UsedImplicitly]
    public static CardKeyword Shock = 0;

    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before), UsedImplicitly]
    public static CardKeyword Shocked = 0;

    public override CardLocation ModifyCardPlayResultLocation(CardModel card, bool isAutoPlay, ResourceInfo resources,
        CardLocation cardLocation)
    {
        if (card.Keywords.Contains(Shock) || card.ShouldShockOnNextPlay)
        {
            return new CardLocation(card.Owner, PileType.Exhaust, CardPilePosition.Bottom);
        }


        return cardLocation;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.Card.Keywords.Contains(Shock) && !cardPlay.Card.ShouldShockOnNextPlay)
        {
            return;
        }

        if (cardPlay.Card.IsDupe)
        {
            return;
        }

        cardPlay.Card.AddPurpleKeyword(Shocked);

        await DiceyHooks.OnShockAsync(cardPlay.Player.RunState, cardPlay.Player.Creature.CombatState, choiceContext, cardPlay.Card);
        cardPlay.Card.ShouldShockOnNextPlay = false;
    }

    public static async Task ShockCardAsync(PlayerChoiceContext choiceContext, CardModel card, bool skipVisuals = false)
    {
        await card.ExhaustAsync(choiceContext, false, skipVisuals);
        card.AddPurpleKeyword(Shocked);
        await DiceyHooks.OnShockAsync(card.Owner.RunState, card.Owner.Creature.CombatState, choiceContext, card);
    }

    internal static bool ShouldShock<T>(T instance) where T : CardModel
    {
        return !instance.ExhaustOnNextPlay && ShockOnPlaySpireField.Get(instance);
    }

    internal static void SetShouldShock<T>(T instance, bool value) where T : CardModel
    {
        ShockOnPlaySpireField.Set(instance, value);
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Keywords.Contains(Shocked) && card.Pile?.Type != PileType.Exhaust)
        {
            card.RemoveKeyword(Shocked);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.PlayerCombatState is null)
        {
            return;
        }

        List<CardModel> shockedCards = [.. player.PlayerCombatState.AllCards.Where(c => c.Keywords.Contains(Shocked))];
        List<Task> tasks =
        [
            .. shockedCards.Select(card => UnshockCardAsync(card)),
        ];
        if (tasks.Count > 0)
        {
            tasks.Add(Cmd.Wait(0.15f));
        }
        await Task.WhenAll(tasks);
    }

    public static async Task UnshockCardAsync(CardModel card, PileType destination = PileType.Hand)
    {
        card.RemoveKeyword(Shocked);
        
        if (card.Pile?.Type != PileType.Exhaust)
        {
            return;
        }

        if (DiceyHooks.ShouldUnshockCardAsync(card.Owner.RunState, card.CombatState, card, out IShouldReturnShockedCardListener? modifier))
        {
            await CardPileCmd.Add(card, destination);
        }
        else if(modifier is not null)
        {
            await modifier.AfterReturnPreventedAsync();
        }
    }
}