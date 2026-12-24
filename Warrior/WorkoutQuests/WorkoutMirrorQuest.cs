using DiceTheSpire.Warrior.WorkoutRewards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Warrior.WorkoutQuests;
public class WorkoutMirrorQuest : WorkoutQuestCard
{
    //Add 2 quest cards to your deck
    public override CardModel RewardCard => WorkoutMirror.Create();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar(nameof(QuestsRemaining), 2)];

    [SavedProperty]
    public int QuestsRemaining
    {
        get => DynamicVars[nameof(QuestsRemaining)].IntValue;
        set
        {
            AssertMutable();
            DynamicVars[nameof(QuestsRemaining)].BaseValue = value;
        }
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Owner != Owner || card.Pile?.Type != PileType.Deck || card.Rarity != CardRarity.Quest)
        {
            return;
        }

        --QuestsRemaining;
        if (QuestsRemaining > 0)
        {
            return;
        }

        await OnWorkoutCompleteAsync();
    }
}