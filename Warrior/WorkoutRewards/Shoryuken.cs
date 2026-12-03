using BaseLib.Extensions;
using DiceTheSpire.Inventor.Powers;
using DiceTheSpire.Shared.DynamicVars;
using DiceTheSpire.Shared.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Pikcube.Common.Code.Extensions;


namespace DiceTheSpire.Warrior.WorkoutRewards;

public class Shoryuken() : WorkoutCard(2, CardType.Power, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ShoryukenPower>(30), .. RangeVars.Make(0, 2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ShoryukenPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ShoryukenPower.ApplyAsync(choiceContext, Owner.Creature, DynamicVars.Power<ShoryukenPower>().IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Power<ShoryukenPower>().UpgradeValueBy(10);
    }

}
