using DiceTheSpire.Warrior.WorkoutRewards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Pikcube.Common.Code.Extensions;

namespace DiceTheSpire.Warrior.WorkoutQuests;
public class ProteinShakeQuest : WorkoutQuestCard
{
    //Discard 2 Potions
    public override CardModel RewardCard => ProteinShake.Create();
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar(nameof(PotionDiscardsRemaining), 2)];

    [SavedProperty]
    public int PotionDiscardsRemaining
    {
        get => DynamicVars[nameof(PotionDiscardsRemaining)].IntValue;
        set
        {
            AssertMutable();
            DynamicVars[nameof(PotionDiscardsRemaining)].BaseValue = value;
        }
    }

    public override async Task AfterPotionDiscarded(PotionModel potion)
    {

        PotionDiscardsRemaining = int.Max(PotionDiscardsRemaining - 1, 0);
        if (PotionDiscardsRemaining > 0)
        {
            return;
        }

        await OnWorkoutCompleteAsync();

    }
}