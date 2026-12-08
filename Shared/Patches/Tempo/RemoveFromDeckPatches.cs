using DiceTheSpire.Shared.Listeners;
using DiceTheSpire.Shared.Utility;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches.Tempo;

[TempoPatch(typeof(CardPileCmd), nameof(CardPileCmd.RemoveFromDeck), typeof(IReadOnlyList<CardModel>), typeof(bool))]
public static class RemoveFromDeckPatches
{
    public static async Task Prefix(TempoRef<IReadOnlyList<CardModel>> cards)
    {
        List<CardModel> allowed = [];
        foreach (CardModel c in cards.Value.ToArray())
        {
            if (c.RunState is null)
            {
                allowed.Add(c);
                continue;
            }
            bool isRemovalAllowed = !DiceyHooks.ShouldInterruptRemoval(c.RunState, c.CombatState, c, out IInterruptRemovalListener? listener);
            if (!isRemovalAllowed && listener is not null)
            {
                await listener.AfterRemovalInterrupted(c);
            }
        }

        cards.Value = allowed.AsReadOnly();
    }
}