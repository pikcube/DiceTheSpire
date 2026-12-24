using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DiceTheSpire.Shared.Relics;

[UsedImplicitly]

//"DICETHESPIRE-PROTEIN_SHAKE.description": "Whenever you consume a [gold]Potion[/gold], gain {Energy:diceIcons()}.",
//"DICETHESPIRE-PROTEIN_SHAKE.flavor": "Strawberry",
//"DICETHESPIRE-PROTEIN_SHAKE.title": "Protein Shake",
public class NutritionalSuplement : TheWarriorRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    //protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    //public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    //{
    //    if (!CombatManager.Instance.IsInProgress)
    //    {
    //        return;
    //    }
    //    Flash();
    //    await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    //}

    //public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    //{
    //    if (Owner.PlayerCombatState is null || !cardPlay.Card.DynamicVars.ContainsKey("HitCount") || cardPlay.Player != this.Owner)
    //    {
    //        return;
    //    }

    //    if (cardPlay.Card.DynamicVars.HitCount.IntValue > 1)
    //    {
    //        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
    //        Flash();
    //    }
    //}

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Results.Count() > 1)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
            Flash();
        }
    }

}