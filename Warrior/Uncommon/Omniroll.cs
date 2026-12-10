using BaseLib.Extensions;
using DiceTheSpire.Shared.Commands;
using DiceTheSpire.Shared.DynamicVars;
using DiceTheSpire.Shared.Powers;
using DiceTheSpire.Shared.Utility;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace DiceTheSpire.Warrior.Uncommon;
public class Omniroll() : TheWarriorCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(BetterStaticHoverTips.Reroll)];
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null)
        {
            return;
        }

        foreach (Player p in CombatState.Players) //.Where(p => p != Owner)
        {
            if (CombatState is null)
            {
                return;
            }

            foreach (CardModel card in PileType.Hand.GetPile(p).Cards.Where(c => !c.EnergyCost.CostsX))
            {
                if (card.EnergyCost.GetWithModifiers(CostModifiers.None) < 0)
                {
                    continue;
                }

                NCard.FindOnTable(card)?.PlayRandomizeCostAnim();
                await RerollCmd.RerollAsync(choiceContext, card, RerollDuration.UntilEndOfTurnOrPlayed);
            }
        }

    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}