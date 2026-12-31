using DiceTheSpire.Inventor.Gadgets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Inventor.Uncommon;

public class CactusNeedle() : TheInventorCard(-1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(4, DamageProps.cardUnpowered), new PowerVar<ThornsPower>(1)];
    public override string GetScrapId => nameof(Needle);

    protected override IEnumerable<IHoverTip> ExtraInventorHoverTips =>
        [.. HoverTipFactory.FromPowerWithPowerHoverTips<ThornsPower>()];

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        if (CombatState is null)
        {
            //wut?
            return;
        }

        for (int n = 0; n < Owner.Creature.GetPowerAmount<ThornsPower>(); ++n)
        {
            await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies.TakeRandom(1, CombatState.RunState.Rng.CombatTargets), DynamicVars.Damage.BaseValue,
                DynamicVars.Damage.Props, Owner.Creature, this, null);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}