using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Warrior.Rare;


public class QuickAttack() : TheWarriorCard(3, CardType.Attack, CardRarity.Rare, TargetType.RandomEnemy)
{ 
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(16, DamageProps.card)];

    //public override async Task AfterAutoPrePlayPhaseEnteredEarly(PlayerChoiceContext choiceContext, Player player)
    //{
    //    if (player != Owner || Pile?.Type != PileType.Hand)
    //    {
    //        return;
    //    }

    //    if (CombatState is null)
    //    {
    //        return;
    //    }

    //    await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
    //        .TargetingRandomOpponents(CombatState)
    //        .WithHitFx(VfxCmd.slashPath)
    //        .Execute(choiceContext);
    //}

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card == this)
        {
            if (CombatState is null)
            {
                return;
            }

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, null)
                .TargetingRandomOpponents(CombatState)
                .WithValueProp(DynamicVars.Damage.Props)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingRandomOpponents(CombatState)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}