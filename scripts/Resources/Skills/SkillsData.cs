using Godot;
using System;
[GlobalClass]
public partial class SkillsData : BaseItemData
{

    [Export] public SkillType Type;


    [ExportGroup("Active")]
    [Export] public CounterMeasureData Ability;

    [ExportGroup("Passive")]
    [Export] public Godot.Collections.Array<StatModifier> Modifiers;
}


public enum StatType
{
    Acceleration,
    Speed,
    MaxHealth,
    RotationSpeed,
    Armor,
    Regen,
    CooldownReduction,
    EnableChargedShot,
    Damage,
    Cooldown,
    Duration,
    Range,
}

public enum SkillType
{
    Active,
    Passive
}
public enum ModifierType
{
    Flat,
    PercentAdd,
    PercentMult,
    Percent
}

public enum AbilityPassive
{
    FireTrail,

}