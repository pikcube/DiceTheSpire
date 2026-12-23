using DiceTheSpire.Shared.Cards;
using DiceTheSpire.Shared.Listeners;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Shared.Powers;

public class CrossedWirePower : DiceTheSpirePower, IModifyPipOnPlayListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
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

    public IEnumerable<IHoverTip> PipHoverTips => [HoverTipFactory.Static(StaticHoverTip.Channeling)];

    public async Task ModifyPipOnPlayAsync(PlayerChoiceContext choiceContext, CardPlay cardPlay, Pip pip)
    {
        if (!ShouldModify(pip) || Owner.Player is null)
        {
            return;
        }

        for (var i = 0; i < Amount; i++)
        {
            await OrbCmd.Channel(choiceContext, OrbModel.GetRandomOrb(Owner.Player.RunState.Rng.CombatOrbGeneration),
                Owner.Player);
        }
    }

    public decimal ModifyPoisonAppliedByPip(Pip pip, decimal currentPoison)
    {
        return currentPoison;
    }
}