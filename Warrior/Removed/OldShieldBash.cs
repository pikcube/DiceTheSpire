//using BaseLib.Extensions;
//using DiceTheSpire.Shared.Powers;
//using MegaCrit.Sts2.Core.Commands;
//using MegaCrit.Sts2.Core.Entities.Cards;
//using MegaCrit.Sts2.Core.GameActions.Multiplayer;
//using MegaCrit.Sts2.Core.HoverTips;
//using MegaCrit.Sts2.Core.Localization.DynamicVars;
//using MegaCrit.Sts2.Core.Models.Powers;

//namespace DiceTheSpire.Warrior.Rare;

//public class ShieldBash() : TheWarriorCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
//{
//    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ShieldBashPower>(2)];
//    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>(), HoverTipFactory.Static(StaticHoverTip.Block)];
//    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
//    {
//        await PowerCmd.Apply<ShieldBashPower>(choiceContext, Owner.Creature, DynamicVars.Power<ShieldBashPower>().IntValue, Owner.Creature, this);
//    }
//    protected override void OnUpgrade()
//    {
//        DynamicVars.Power<ShieldBashPower>().UpgradeValueBy(1);
//    }
//}