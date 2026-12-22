using DiceTheSpire.Inventor.Gadgets;
using DiceTheSpire.Shared.Interfaces;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Inventor.Rare;

public class BlastChiller() : TheInventorCard(-1, CardType.Attack, CardRarity.Rare, TargetType.None), ISimpleCalculatedDamageCard
{
    public int BaseDamage => 0;
    public int ExtraDamageMultiplier => 1;
    public ValueProp DamageType => DamageProps.cardUnpowered;
    public decimal CalculateDamage(Creature? target)
    {
        return Owner.Creature.Block;
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];

    protected override IEnumerable<IHoverTip> ExtraInventorHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        if (RunState is null || CombatState is null)
        {
            return;
        }

        if (IsUpgraded)
        {
            await CreatureCmd.Damage(choiceContext, [.. CombatState.Enemies], Owner.Creature.Block,
                DamageProps.cardUnpowered, Owner.Creature, this, null);
        }
        else
        {
            await CreatureCmd.Damage(choiceContext,
                CombatState.Enemies.Where(e => e.IsHittable).TakeRandom(1, RunState.Rng.CombatTargets),
                Owner.Creature.Block,
                DamageProps.cardUnpowered, Owner.Creature, this, null);
        }
    }

    public override string GetScrapId => nameof(WallOfIce);
}