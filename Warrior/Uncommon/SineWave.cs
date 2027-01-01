using DiceTheSpire.Shared.Commands;
using DiceTheSpire.Shared.Extensions;
using DiceTheSpire.Shared.Utility;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DiceTheSpire.Warrior.Uncommon;

public class SineWave() : TheWarriorCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    //public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(BetterStaticHoverTips.Nudge), HoverTipFactory.Static(BetterStaticHoverTips.Bump)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null || Owner.PlayerCombatState is null)
        {
            return;
        }

        //if (!IsUpgraded)
        {
            CardSelectorPrefs cardSelectorPrefs = new(DiceySelection.ToBump, 0, DynamicVars.Cards.IntValue);
            IEnumerable<CardModel> results = await CardSelectCmd.FromCombatPile(choiceContext, PileType.Draw.GetPile(Owner), Owner, cardSelectorPrefs);
            foreach (CardModel card in results)
            {
                await card.BumpAsync(choiceContext);
            }
        }
        //else
        //{
        //    CardSelectorPrefs cardSelectorPrefs = new(DiceySelection.ToBump, 0, 3);
        //    IEnumerable<CardModel> results = await CardSelectCmd.FromHand(choiceContext, Owner, cardSelectorPrefs, null, this);
        //    foreach (CardModel card in results)
        //    {
        //        await card.BumpAsync(choiceContext);
        //    }
        //}

        //if (!IsUpgraded)
        {
            CardSelectorPrefs cardSelectorPrefs = new(DiceySelection.ToNudge, 0, DynamicVars.Cards.IntValue);
            IEnumerable<CardModel> results = await CardSelectCmd.FromCombatPile(choiceContext, PileType.Discard.GetPile(Owner), Owner, cardSelectorPrefs);
            foreach (CardModel card in results)
            {
                await NudgeCmd.NudgeAsync(card, NudgeDuration.UntilPlayed);
            }
        }
        //else
        //{
        //    CardSelectorPrefs cardSelectorPrefs = new(DiceySelection.ToNudge, 0, 3);
        //    IEnumerable<CardModel> results = await CardSelectCmd.FromCombatPile(choiceContext, PileType.Draw.GetPile(Owner), Owner, cardSelectorPrefs);
        //    foreach (CardModel card in results)
        //    {
        //        await NudgeCmd.NudgeAsync(card, NudgeDuration.UntilPlayed);
        //    }
        //}
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }

    //  OLD EFFECT DESC
    //  "DICETHESPIRE-SINE_WAVE.description": "[gold]Bump[/gold] up to 3 cards in your {IfUpgraded:show:[gold]Hand[/gold].|[gold]Draw Pile[/gold].}\n[gold]Nudge[/gold] up to 3 cards in your {IfUpgraded:show:[gold]Draw Pile[/gold].|[gold]Discard Pile[/gold].}",

}