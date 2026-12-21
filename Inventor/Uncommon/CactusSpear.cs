using BaseLib.Extensions;
using DiceTheSpire.Inventor.Gadgets;
using DiceTheSpire.Shared.Interfaces;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Inventor.Uncommon;

public class CactusSpear() : TheInventorCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy), ISimpleCalculatedDamageCard
{
    public int BaseDamage => 10;
    public int ExtraDamageMultiplier => 10;
    public ValueProp DamageType => DamageProps.card;
    public decimal CalculateDamage(Creature? target)
    {
        return Owner.HasPower<ThornsPower>() ? IsUpgraded ? 2 : 1 : 0;
    }
    public override string GetScrapId => nameof(Needle);

    protected override IEnumerable<IHoverTip> ExtraInventorHoverTips => [HoverTipFactory.FromPower<ThornsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }
}