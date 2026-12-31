//using DiceTheSpire.Shared.Commands;
//using DiceTheSpire.Shared.Interfaces;
//using DiceTheSpire.Shared.Powers;
//using DiceTheSpire.Shared.Utility;
//using MegaCrit.Sts2.Core.CardSelection;
//using MegaCrit.Sts2.Core.Combat;
//using MegaCrit.Sts2.Core.Commands;
//using MegaCrit.Sts2.Core.Entities.Cards;
//using MegaCrit.Sts2.Core.Entities.Players;
//using MegaCrit.Sts2.Core.Entities.Powers;
//using MegaCrit.Sts2.Core.GameActions.Multiplayer;
//using MegaCrit.Sts2.Core.Localization.DynamicVars;
//using MegaCrit.Sts2.Core.Models;
//using Pikcube.Common.Code.Extensions;

//namespace DiceTheSpire.Warrior.Rare;

//  //"DICETHESPIRE-NIGHTMARE_CRYSTAL.description": "Choose a card,\nit costs {Energy:diceIcons()} more.\nNext turn, add {Cards:plural:a copy|{Cards:diff()} copies}\nto your [gold]Hand[/gold].",
//  //"DICETHESPIRE-NIGHTMARE_CRYSTAL.title": "Nightmare Crystal",
//public class NightmareCrystal() : TheWarriorCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self), ICrystalCard
//{
//    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
//    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new CardsVar(3)];
//    protected override void OnUpgrade()
//    {
//        DynamicVars.Cards.UpgradeValueBy(1);
//    }

//    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
//    {
//        CardSelectorPrefs cardSelectorPrefs = new(DiceySelection.ToDupe, 1, 1);
//        CardModel? card = (await CardSelectCmd.FromHand(choiceContext, Owner, cardSelectorPrefs, null, this)).SingleOrDefault();
//        if (card is null)
//        {
//            return;
//        }

//        NightmareCrystalPower? power = await NightmareCrystalPower.ApplyAsync(choiceContext, Owner.Creature, DynamicVars.Cards.IntValue, Owner.Creature, this);

//        power?.SetCard(card);

//    }
    

//  //"DICETHESPIRE-NIGHTMARE_CRYSTAL_POWER.description": "Add clones of a chosen card to your [gold]Hand[/gold] next turn.",
//  //"DICETHESPIRE-NIGHTMARE_CRYSTAL_POWER.smartDescription": "Next turn, add {Amount:plural:a copy|{Amount} copies} of {CardName.StringValue} to your hand.",
//  //"DICETHESPIRE-NIGHTMARE_CRYSTAL_POWER.title": "Nightmare Crystal",

////    using DiceTheSpire.Shared.Commands;
////using MegaCrit.Sts2.Core.Combat;
////using MegaCrit.Sts2.Core.Commands;
////using MegaCrit.Sts2.Core.Entities.Cards;
////using MegaCrit.Sts2.Core.Entities.Players;
////using MegaCrit.Sts2.Core.Entities.Powers;
////using MegaCrit.Sts2.Core.GameActions.Multiplayer;
////using MegaCrit.Sts2.Core.Localization.DynamicVars;
////using MegaCrit.Sts2.Core.Models;

////namespace DiceTheSpire.Shared.Powers;

////public class NightmareCrystalPower : DiceTheSpirePower
////{
////    public override PowerType Type => PowerType.Buff;

////    public override PowerStackType StackType => PowerStackType.Counter;

////    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

////    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("CardName")];


////    public CardModel? Card { get; set; }

////    public async Task SetCard(CardModel card)
////    {
////        Card = card;
////        CardCmd.ClearAffliction(card);
////        if (card.EnergyCost.GetWithModifiers(CostModifiers.None) >= 0)
////        {
////            await NudgeCmd.NudgeAsync(card, NudgeDuration.Combat, -1, true);
////        }
////        ((StringVar)DynamicVars["CardName"]).StringValue = card.Title;

////    }

////    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
////    {
////        if (player != Owner.Player)
////        {
////            return;
////        }

////        if (Card is not null)
////        {
////            List<CardModel> clones = [];
////            for (int n = 0; n < Amount; ++n)
////            {
////                clones.Add(Card.CreateClone());
////            }

////            await CardPileCmd.AddGeneratedCardsToCombat(clones, PileType.Hand, player);

////        }

////        await PowerCmd.Remove(this);
////    }

////}

//}


