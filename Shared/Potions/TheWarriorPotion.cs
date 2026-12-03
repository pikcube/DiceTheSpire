using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using DiceTheSpire.Shared.Extensions;
using DiceTheSpire.Warrior;

namespace DiceTheSpire.Shared.Potions;

[Pool(typeof(TheWarriorPotionPool))]
public abstract class TheWarriorPotion : CustomPotionModel
{
    public override string CustomPackedImagePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
    public override string CustomPackedOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".PotionImagePath();
}