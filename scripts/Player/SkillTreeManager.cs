using Godot;
using System.Collections.Generic;

public partial class SkillTreeManager : Node2D
{
    [Export] private SkillDatabase SkillDatabase;

    [Export] private PlayerStats PlayerStats;
    private HashSet<SkillNodeData> UnlockedNodes = new();

    public override void _Ready()
    {

        SkillDatabase?.Build();
    }


    public bool IsUnlocked(SkillNodeData skill)
    {
        return skill != null && UnlockedNodes.Contains(skill);
    }

    public bool CanUnlock(SkillNodeData node)
    {
        if (node == null)
            return false;

        if (UnlockedNodes.Contains(node))
            return false;

        foreach (var req in node.Requirements)
        {
            if (req == null)
                continue;

            if (!UnlockedNodes.Contains(req))
                return false;
        }

        return true;
    }
    public bool Unlock(SkillNodeData SkillNodeData)
    {
        if (!CanUnlock(SkillNodeData))
            return false;

        UnlockedNodes.Add(SkillNodeData);
        ApplySkill(SkillNodeData.Skill);
        return true;
    }


    private void ApplySkill(SkillsData skill)
    {
        if (skill.Type == SkillType.Passive && skill.Modifiers != null)
        {
            foreach (var mod in skill.Modifiers)
            {
                ApplyModifier(mod);
            }
        }
    }

    private void ApplyModifier(StatModifier mod)
    {
        GD.Print(mod.Stat);
        switch (mod.Stat)
        {
            case StatType.MaxHealth:
                PlayerStats.MaxHealth += mod.Value;
                GD.Print(PlayerStats.MaxHealth);
                PlayerEventBus.Instance.EmitMaxHealthChanged(PlayerStats.MaxHealth);
                break;

            case StatType.Speed:
                PlayerStats.Speed += mod.Value;
                break;

            case StatType.Acceleration:
                PlayerStats.Acceleration += mod.Value;
                break;
        }
    }
}