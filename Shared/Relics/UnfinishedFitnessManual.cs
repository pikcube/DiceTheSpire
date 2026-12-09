using DiceTheSpire.Shared.Utility;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace DiceTheSpire.Shared.Relics;

[UsedImplicitly]
public class UnfinishedFitnessManual : TheWarriorRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner)
        {
            return false;
        }

        if (room?.RoomType == RoomType.Monster || room?.RoomType == RoomType.Boss || room?.RoomType == RoomType.Elite)
        {
            rewards.Add(WorkoutFactory.CreateWorkoutReward(CardCreationSource.Encounter, Owner, 2));
            return true;
        }
        return false;

    }

    public override Task AfterModifyingRewards()
    {
        Flash();
        return Task.CompletedTask;
    }

}