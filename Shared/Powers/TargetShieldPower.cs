using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System.Diagnostics.Metrics;

namespace DiceTheSpire.Shared.Powers;


public class TargetShieldPower : DiceTheSpirePower
{

    //protected override IEnumerable<IHoverTip> ExtraHoverTips => (IEnumerable<IHoverTip>)HoverTipFactory.FromPower<DexterityPower>();
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    //public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player) //AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    //{
    //    TargetShieldPower targetShieldPower = this;
    //    targetShieldPower.Flash();
    //    await PowerCmd.Apply<DexterityPower>(choiceContext, targetShieldPower.Owner, 1M, targetShieldPower.Owner, null);

    //    await PowerCmd.Decrement(this);
    //}

    public override async Task AfterCardDiscarded(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (Owner.Player is null)
        {
            return;
        }

        Flash();

        await CreatureCmd.GainBlock(Owner, Amount, BlockProps.nonCardUnpowered, null);

    }
}

