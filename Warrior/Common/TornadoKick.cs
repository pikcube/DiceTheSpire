using DiceTheSpire.Shared.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Warrior.Common;

public class TornadoKick() : TheWarriorCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, DamageProps.card), new CalculationBaseVar(1), new CalculationExtraVar(1), new CalculatedHitCountVar("CalculatedHitCount").WithMultiplier(Bonus)];

    private static decimal Bonus(CardModel card, Creature? target)
    {
        return card.Owner.Creature.GetPower<FlurryOfKicksPower>()?.Amount ?? 0;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        int hitCount = (int)((CalculatedVar)DynamicVars["CalculatedHitCount"]).Calculate(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.Damage.EnchantedValue)
            .WithHitCount(hitCount)
            .FromCard(this, cardPlay)
            .WithHitFx(VfxCmd.slashPath)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        await PowerCmd.Apply<FlurryOfKicksPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        if (IsUpgraded)
        {
            await PowerCmd.Apply<FlurryOfKicksPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        }
    }
}