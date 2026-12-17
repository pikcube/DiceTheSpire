using DiceTheSpire.Inventor.Powers;
using DiceTheSpire.Shared.Powers;
using DiceTheSpire.Shared.Unions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;

namespace DiceTheSpire.Shared.Utility;

public static class RandomDebuffManager
{
    private static List<Debuff> RandomDebuffs
    {
        get
        {
            if (field != null)
            {
                return field;
            }

            field = [
                Debuff.Entry<FreezePower>(1, IsTargetMonster, IsNotPresentOnTarget<FreezePower>),
                Debuff.Entry<FrailPower>(1, IsTargetPlayer),
                Debuff.Entry<EnergyDownNextTurnPower>(1, IsTargetPlayer, IsNotPresentOnTarget<EnergyDownNextTurnPower>),
                Debuff.Entry<PoisonPower>(4, IsTargetMonster),
                Debuff.Entry<NoDrawPower>(1, IsTargetPlayer),
                Debuff.Entry<DarkShacklesPower>(3, IsTargetMonster),
                Debuff.Entry<DoomPower>(5),
                Debuff.Entry<ExhaustionPower>(1),
                Debuff.Entry<ShrinkPower>(1),
                Debuff.Entry<WeakPower>(1),
                Debuff.Entry<VulnerablePower>(1)
            ];

            ModifyRandomDebuffsAvailable?.Invoke(field);

            return field;
        }
    }

    public static event Action<List<Debuff>>? ModifyRandomDebuffsAvailable;

    public static Task ApplyRandomDebuffAsync(PlayerChoiceContext choiceContext, IRunState runState,
        Participant target, Participant? applier, CardModel? cardSource, bool silent = false)
    {
        return runState.Rng.CombatOrbGeneration
            .NextItem(RandomDebuffs.Where(d => d.IsAllowed(runState, target, applier)))?
            .Apply(choiceContext, target, applier, cardSource, silent) ?? Task.CompletedTask;
    }

    public static bool IsTargetPlayer(IRunState state, Participant target, Participant? applier)
    {
        return target.IsPlayer;
    }

    public static bool IsTargetMonster(IRunState state, Participant target, Participant? applier)
    {
        return !target.IsPlayer;
    }

    public static bool IsNotPresentOnTarget<T>(IRunState state, Participant target, Participant? applier) where T : PowerModel
    {
        return !target.Creature.HasPower<T>();
    }

    public static Func<IRunState, Participant, Participant?, bool> Default => (_, _, _) => true;

}

public class Debuff
{
    public required PowerModel CanonicalDebuff { get; init; }
    public required int Amount { get; init; }
    public required Func<IRunState, Participant, Participant?, bool> IsAllowed { get; init; }
    public async Task Apply(PlayerChoiceContext choiceContext, Creature target, Creature? applier,
        CardModel? cardSource, bool silent = false)
    {
        await PowerCmd.Apply(choiceContext, CanonicalDebuff.ToMutable(), target, Amount, applier, cardSource, silent);
    }

    public static Debuff Entry<T>(int amount, params Func<IRunState, Participant, Participant?, bool>[] rules) where T : PowerModel
    {
        return new Debuff
        {
            CanonicalDebuff = ModelDb.Power<T>(),
            Amount = amount,
            IsAllowed = (a, b, c) => rules.All(rule => rule(a, b, c))
        };
    }
}
