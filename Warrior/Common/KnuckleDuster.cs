using BaseLib.Extensions;
using DiceTheSpire.Shared.Commands;
using DiceTheSpire.Shared.Powers;
using DiceTheSpire.Shared.Utility;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DiceTheSpire.Warrior.Common;

public class KnuckleDuster() : TheWarriorCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3), new PowerVar<KnuckleDusterStrengthPower>(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(BetterStaticHoverTips.Dodge), HoverTipFactory.FromPower<StrengthPower>(DynamicVars.Power<KnuckleDusterStrengthPower>().IntValue)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<KnuckleDusterStrengthPower>(choiceContext, Owner.Creature, DynamicVars.Power<KnuckleDusterStrengthPower>().IntValue, Owner.Creature, this);

        await DodgeCmd.DodgeAsync(choiceContext, Owner, DynamicVars.Cards.IntValue, this);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<KnuckleDusterStrengthPower>().UpgradeValueBy(2);
        //DynamicVars.Cards.UpgradeValueBy(1);
    }
}
