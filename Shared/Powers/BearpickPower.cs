using DiceTheSpire.Shared.Cards;
using DiceTheSpire.Shared.Listeners;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Shared.Powers;

public class BearpickPower : DiceTheSpirePower, IModifyPipOnPlayListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public bool ShouldModify(Pip pip) => pip.Owner == Owner.Player;

    public LocString PipDescription 
    {
        get
        {
            LocString l = new LocString("powers", Id.Entry + ".pipDescription").WithDynamicVars(DynamicVars);
            l.Add("Amount", Amount);
            return l;
        }
    }

    public IEnumerable<IHoverTip> PipHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];
    public Task ModifyPipOnPlayAsync(PlayerChoiceContext choiceContext, CardPlay cardPlay, Pip pip)
    {
        if (!ShouldModify(pip))
        {
            return Task.CompletedTask;
        }

        pip.BaseReplayCount += Amount;
        return Task.CompletedTask;
    }

    public decimal ModifyPoisonAppliedByPip(Pip pip, decimal currentPoison)
    {
        return currentPoison;
    }
}