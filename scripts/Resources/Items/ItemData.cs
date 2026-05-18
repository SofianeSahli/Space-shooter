using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ItemData : BaseItemData
{
    [Export] public int SellPrice;
    [Export] public int PurchasePrice;
    [Export] public Array<StatModifier> Modifiers;
    [Export] public UsageType UsageType;
    [Export] public GameEffectData GameEffect;
    [Export] public AmmoData AmmoData;
}


public enum UsageType
{
    Consumable,
    Equipment
}