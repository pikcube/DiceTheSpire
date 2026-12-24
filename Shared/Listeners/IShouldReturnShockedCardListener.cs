using MegaCrit.Sts2.Core.Models;

namespace DiceTheSpire.Shared.Listeners;

public interface IShouldReturnShockedCardListener
{
    public bool ShouldReturnCardToHand(CardModel card);
    public Task AfterReturnPreventedAsync();
}