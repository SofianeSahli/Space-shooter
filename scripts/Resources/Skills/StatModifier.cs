using Godot;
[GlobalClass]
public partial class StatModifier : BaseItemData
{
    [Export] public StatType Stat;
    [Export] public ModifierType Type;
    [Export] public float Value;

    // NEW
    [Export] public float Duration = -1f; // -1 = permanent
    [Export] public SourcesIds SourceId;      // skill, buff, item, etc.
}


public enum SourcesIds
{
    Skills, buffs, debuffs
}