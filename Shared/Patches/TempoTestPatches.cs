using MegaCrit.Sts2.Core.Models.Potions;
using TempoLib.TempoLibCode;

namespace DiceTheSpire.Shared.Patches;

[TempoPatch(typeof(BlockPotion), "OnUse")]
public static class TempoTestPatches
{
    [TempoPrefixAsync]
    public static async Task<TempoReturn> UnblockYourBlockPotion()
    {
        await Task.Delay(100);
        return TempoReturn.Continue();
    }
}