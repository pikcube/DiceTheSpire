using DiceTheSpire.Shared.DynamicVars;
using DiceTheSpire.Shared.Utility;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DiceTheSpire.Warrior.Rare;
public class PersonalTraining() : TheWarriorCard(2, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. RangeVars.Make(2, 2)];
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null)
        {
            return;
        }

        CardSelectorPrefs cardSelectorPrefs = new(DiceySelection.ToDupe, 1, 1);
        CardModel? card = (await CardSelectCmd.FromHand(choiceContext, Owner, cardSelectorPrefs, null, this)).SingleOrDefault();
        if (card is null || cardPlay.Target is null)
        {
            return;
        }

        // This code actually simplifies a lot when you only need to know one card and are already confidant it isn't null.
        //if (card is not null)
        //{
        //    List<CardModel> clones = [];
        //    for (int n = 0; n < 1; ++n)
        //    {
        //        clones.Add(card.CreateClone());
        //    }

        //    await CardPileCmd.AddGeneratedCardsToCombat(clones, PileType.Hand, cardPlay.Target.Player);
        //}

        await CardPileCmd.AddGeneratedCardToCombat(card.CreateClone(), PileType.Hand, cardPlay.Target.Player);
    }
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}