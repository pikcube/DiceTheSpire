using DiceTheSpire.Shared.Keywords;
using DiceTheSpire.Shared.Listeners;
using DiceTheSpire.Shared.Powers;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DiceTheSpire.Inventor.Powers;

[UsedImplicitly]
public class SawWavePower : DiceTheSpirePower, IShouldReturnShockedCardListener
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(ShockModel.Shock)];

    public bool ShouldReturnCardToHand(CardModel card)
    {
        return card.Type != CardType.Status;
    }

    public async Task AfterReturnPreventedAsync()
    {

    }
}