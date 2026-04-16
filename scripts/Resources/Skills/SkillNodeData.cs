using Godot;
[GlobalClass]

public partial class SkillNodeData : Resource
{
    [Export] public SkillsData Skill;

    [Export] public Godot.Collections.Array<SkillNodeData> Requirements;

    public bool IsUnlocked;
}