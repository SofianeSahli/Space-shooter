using Godot;
using System;
[GlobalClass]
public  partial class SkillsData : BaseItemData
{

    [Export] public SkillType Type;
    [Export] public SkillsData[] Requirements;

    [ExportGroup("Active")]
    [Export] public CounterMeasureData Ability;

    [ExportGroup("Passive")]
    [Export] public StatModifier[] Modifiers;

}


public enum StatType
{
    Speed,
    MaxHealth,
    RotationSpeed,
    Armor,
    Regen,
    CooldownReduction
}

public enum SkillType
{
    Active,
    Passive
}
public enum ModifierType
{
    Flat,       
    Percent    
}