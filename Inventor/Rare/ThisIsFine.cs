using BaseLib.Extensions;
using DiceTheSpire.Inventor.Gadgets;
using DiceTheSpire.Shared.Interfaces;
using DiceTheSpire.Shared.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Inventor.Rare;

public class ThisIsFine() : TheInventorCard(-1, CardType.Skill, CardRarity.Rare, TargetType.Self), IFuryModifier
{
    public override bool HasTurnEndInHandEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FuryPower>(1)];

    protected override IEnumerable<IHoverTip> ExtraInventorHoverTips =>
    [
        HoverTipFactory.FromPower<FuryPower>(DynamicVars.Power<FuryPower>().IntValue)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        await FuryPower.ApplyAsync(choiceContext, Owner, DynamicVars.Power<FuryPower>().IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<FuryPower>().UpgradeValueBy(1);
    }

    public override string GetScrapId => nameof(Fury);
    public bool ShouldIgnoreFury => true;
    public bool ShouldMaintainFury => true;
}