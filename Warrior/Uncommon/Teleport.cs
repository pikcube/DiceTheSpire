using DiceTheSpire.Shared.Commands;
using DiceTheSpire.Shared.Utility;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace DiceTheSpire.Warrior.Uncommon;
public class Teleport() : TheWarriorCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(BetterStaticHoverTips.Dodge)];
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null)
        {
            return;
        }

        //Because of how task blocking works, it's really important that we queue up the card owner last
        //Otherwise other players won't be able to dodge until the owner has finished dodging
        foreach (Player p in CombatState.Players.Where(p => p != Owner))
        {
            //Relatedly, we don't want all the other players to have to dodge in sequence
            //Instead, we want to start a dodge for each player, and then let them dodge at the same time
            //await DodgeCmd.DodgeAsync(choiceContext, p, DynamicVars.Cards.IntValue, this);
            
            //We are going to create a new choice context for each player.
            //Branching is going to be the kindest to work with, but a HookPlayerChoiceContext would have worked too.
            BranchingPlayerChoiceContext bpcc = new(LocalContext.NetId ?? 0, choiceContext);

            //We are now going to assign the task to the context we created and instruct it to wait for pause for completion
            //This will allow the loop to resume as soon as Dodge pulls up the choose a card screen, so other players dodging
            //won't block the card queue from resolving.
            await bpcc.AssignTaskAndWaitForPauseOrCompletion(DodgeCmd.DodgeAsync(choiceContext, p, DynamicVars.Cards.IntValue, this));
        }

        //Finally, we call our dodge command normally, since we *do* want to block the card from finishing if the owner hasn't finished dodging
        await DodgeCmd.DodgeAsync(choiceContext, Owner, DynamicVars.Cards.IntValue, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(2);
    }
}