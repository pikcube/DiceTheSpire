using DiceTheSpire.Shared.Cards;
using DiceTheSpire.Shared.Listeners;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Shared.Powers;

public class StarpickPower : DiceTheSpirePower, IModifyPipOnPlayListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StarsVar(Amount)];
    public bool ShouldModify(Pip pip) => pip.Owner == Owner.Player;

    public LocString? PipDescription
    {
        get
        {
            LocString l = new LocString("powers", Id.Entry + ".pipDescription").WithDynamicVars(DynamicVars);
            l.Add("Amount", Amount);
            return l;
        }
    }

    public IEnumerable<IHoverTip> PipHoverTips => [];
    public async Task ModifyPipOnPlayAsync(PlayerChoiceContext choiceContext, CardPlay cardPlay, Pip pip)
    {
        if (!ShouldModify(pip) || Owner.Player is null)
        {
            return;
        }

        await PlayerCmd.GainStars(Amount, Owner.Player);
    }

    public decimal ModifyPoisonAppliedByPip(Pip pip, decimal currentPoison)
    {
        return currentPoison;
    }
}