using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Thief.Rare;

public class WahKiShot() : TheThiefCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Wah, CardTag.Ki, CardTag.Shoot];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar("ArrowDamage", 12, ValueProp.Move | ValueProp.FromArrow), new DamageVar("DislodgeDamage", 6, ValueProp.Move), new EnergyVar(1), new CardsVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.ForArrow(Owner), HoverTipFactory.ForEnergy(this)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        if (ArrowCmd.PlayerHasAnyArrows(Owner))
        {
            await ArrowCmd.ShootArrowAtTarget(cardPlay.Target, Owner,
                DamageCmd.Attack(DynamicVars["ArrowDamage"].BaseValue).FromArrow().FromCard(this, cardPlay)
                    .Targeting(cardPlay.Target), choiceContext);
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        }
        else if (ArrowCmd.CreatureIsImpaledByPlayersArrow(cardPlay.Target, Owner))
        {
            await ArrowCmd.DislodgeArrow(cardPlay.Target, Owner, choiceContext, this);
            await DamageCmd.Attack(DynamicVars["DislodgeDamage"].BaseValue).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target).Execute(choiceContext);
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ArrowDamage"].UpgradeValueBy(4);
        DynamicVars["DislodgeDamage"].UpgradeValueBy(2);
    }
}