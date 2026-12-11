using DiceTheSpire.Inventor;
using DiceTheSpire.Shared.Listeners;
using DiceTheSpire.Shared.Utility;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;

namespace DiceTheSpire.Shared.Relics;

[UsedImplicitly]
public class Manual : TheInventorRelic, IModifyFlavorRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new CardsVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(BetterStaticHoverTips.Gadget), HoverTipFactory.ForEnergy(this)
    ];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        return player == Owner ? amount + DynamicVars.Energy.IntValue : amount;
    }

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        return player == Owner ? count - DynamicVars.Cards.IntValue : count;
    }

    public override RelicModel GetUpgradeReplacement()
    {
        return ModelDb.Relic<Blueprint>();
    }

    public void ModifyFlavor(ref LocString locString)
    {
        CharacterStats? stats = SaveManager.Instance.Progress.GetStatsForCharacter(ModelDb.Character<TheInventor>().Id);
        int index = 0;
        if (stats is not null)
        {
            index = stats.StandardStats.TotalWins + stats.StandardStatsMultiplayer.TotalWins +
                    stats.BlitzStats.TotalWins + stats.BlitzStats.TotalWins + 
                    stats.DreadStats.TotalWins + stats.DreadStatsMultiplayer.TotalWins;
        }
        switch (index)
        {
            case <=0:
                return;
            case 1:
                locString = new LocString("relics", $"{Id.Entry}.flavor1");
                return;
            case 2:
                locString = new LocString("relics", $"{Id.Entry}.flavor2");
                return;
            case < 5:
                locString = new LocString("relics", $"{Id.Entry}.flavor3");
                return;
            case < 9:
                locString = new LocString("relics", $"{Id.Entry}.flavor4");
                return;
            case >= 9:
                locString = new LocString("relics", $"{Id.Entry}.flavor5");
                return;
        }
    }
}