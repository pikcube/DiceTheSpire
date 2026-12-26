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
public class AthleticSponsershipQuest : WorkoutQuestCard
{
    //Spend 100 gold at a shop
    public override CardModel RewardCard => AthleticSponsership.Create();
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar(nameof(GoldRemaining), 250)];

    [SavedProperty]
    public int GoldRemaining
    {
        get => DynamicVars[nameof(GoldRemaining)].IntValue;
        set
        {
            AssertMutable();
            DynamicVars[nameof(GoldRemaining)].BaseValue = value;
        }
    }
    public override async Task AfterItemPurchased(Player player, MerchantEntry itemPurchased, int goldSpent)
    {
        if (player != Owner || Owner.RunState.CurrentRoom?.RoomType != RoomType.Shop)
            return;

        GoldRemaining = int.Max(GoldRemaining - goldSpent,0);
        if (GoldRemaining > 0)
        {
            return;
        }

        await OnWorkoutCompleteAsync();
    }
   
}