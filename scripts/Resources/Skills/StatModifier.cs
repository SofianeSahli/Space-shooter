using Godot;
[GlobalClass]
public partial class StatModifier : Resource
{
    [Export] public StatType Stat;
    [Export] public ModifierType Type;
    [Export] public float Value;
    [Export] public float Duration = -1f;
    [Export] public SourcesIds SourceId;
    [Export] public bool IsPlayerModifer = true;
    [Export] public SkillsData UpdatableAbility;
}


public enum SourcesIds
{
    Skills, buffs, debuffs
}