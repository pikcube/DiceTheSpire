using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;


namespace DiceTheSpire.Warrior.Rare;

public class Breadcrumbs() : TheWarriorCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DexterityPower>(1M), new BlockVar(1, BlockProps.card)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, DynamicVars.Dexterity.BaseValue, Owner.Creature, this);

        //await CardPileCmd.Add(this, PileType.Draw, CardPilePosition.Random);
    }

    //public override CardLocation ModifyCardPlayResultLocation(CardModel card, bool isAutoPlay,
    //    ResourceInfo resources,
    //    CardLocation cardLocation)
    //{
    //    return card == this && cardLocation.pileType == PileType.Discard ? new CardLocation(cardLocation.player, PileType.Draw, CardPilePosition.Random) : cardLocation;
    //}

    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
        if (CombatState == null)
        {
            return locationForCardPlay;
        }

        List<Creature> list =
        [
            .. CombatState.GetTeammatesOf(Owner.Creature)
                .Where(c => c is { IsAlive: true, IsPlayer: true } && c.Player != Owner)
        ];

        if (list.Count == 0)
        {
            return locationForCardPlay;
        }

        locationForCardPlay.player = Owner.RunState.Rng.CombatTargets.NextItem(list)?.Player ?? Owner;

        if (locationForCardPlay.pileType != PileType.Discard)
        {
            return locationForCardPlay;
        }

        locationForCardPlay.pileType = PileType.Draw;
        locationForCardPlay.position = CardPilePosition.Random;
        return locationForCardPlay;
    }
    protected override void OnUpgrade()
    {
        //AddKeyword(CardKeyword.Sly);
        DynamicVars.Block.UpgradeValueBy(4);
    }
}