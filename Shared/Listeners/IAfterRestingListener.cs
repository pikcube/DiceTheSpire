using MegaCrit.Sts2.Core.Entities.Players;

namespace DiceTheSpire.Shared.Listeners;

public interface IAfterRestingListener
{
    public Task BetterAfterRestSiteHealAsync(Player player);
}