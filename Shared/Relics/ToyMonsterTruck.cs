using DiceTheSpire.Shared.Powers;
using DiceTheSpire.Shared.Utility;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;

namespace DiceTheSpire.Shared.Relics;

[UsedImplicitly]
public class ToyMonsterTruck : TheWarriorRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;


    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power.Owner != Owner.Creature || power is not FuryPower)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, 1, Owner);
    }
}