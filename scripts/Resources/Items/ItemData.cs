using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ItemData : BaseItemData
{
    [Export] public int SellPrice;
    [Export] public int PurchasePrice;

    [Export] public Array<StatModifier> Modifiers;

    [Export] public ItemEffectType EffectType;
    [Export] public int Value;
    [Export] public string TargetAmmoId;

}

public enum ItemEffectType
{
    None,
    AddAmmo,
    Heal,
    AddLoadOut
}