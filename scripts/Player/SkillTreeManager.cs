using Godot;
using System.Collections.Generic;

public partial class SkillTreeManager : Node2D
{
    [Export] private SkillDatabase SkillDatabase;
    [Export] private AbilitySystem AbilitySystem;
    [Export] private PlayerStats PlayerStats;
    [Export]private ExperienceSystem ExperienceSystem;
    public HashSet<SkillNodeData> UnlockedNodes { get; private set; } = new();
    public HashSet<SkillNodeData> UnlockedPassives { get; private set; } = new();
    public HashSet<SkillNodeData> UnlockedAbilities { get; private set; } = new();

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
        if (ExperienceSystem == null || ExperienceSystem.SkillPoint <= 0)
            return false;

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
        if (SkillNodeData.Skill.Type == SkillType.Active)
        {
            PlayerEventBus.Instance.EmitAbilityUnlocked(SkillNodeData);
            UnlockedAbilities.Add(SkillNodeData);
        }
        else UnlockedPassives.Add(SkillNodeData);

        ApplySkill(SkillNodeData.Skill);
        return true;
    }


    private void ApplySkill(SkillsData skill)
    {
        if (skill.Type == SkillType.Passive && skill.Modifiers != null)
        {
            foreach (var mod in skill.Modifiers)
            {
                if (mod.IsPlayerModifer)
                {
                    ApplyModifier(mod);
                }
                else
                {
                    AbilitySystem.ApplyModifier(mod);
                }
            }
        }
    }

    private void ApplyModifier(StatModifier mod)
    {
        switch (mod.Stat)
        {
            case StatType.MaxHealth:
                PlayerStats.MaxHealth += mod.Value;
                PlayerEventBus.Instance.EmitMaxHealthChanged(PlayerStats.MaxHealth);
                break;

            case StatType.Speed:
                PlayerStats.Speed += mod.Value;
                break;

            case StatType.Acceleration:
                PlayerStats.Acceleration += mod.Value;
                break;
            case StatType.EnableChargedShot:
                PlayerStats.CanChargeAttack = true;
                break;

        }
        PlayerEventBus.Instance.EmitPlayerStatsChanged();
    }
}