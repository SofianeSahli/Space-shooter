using Godot;
using System;

public partial class ExperienceSystem : Node2D
{
    public float CurrentXp;
    public int CurrentLevel = 1;
    public float XpToNextLevel = 200;
    public int SkillPoint;

    public override void _Ready()
    {
        base._Ready();
        PlayerEventBus.Instance.EmitExperienceUpdate(CurrentXp, XpToNextLevel, CurrentLevel, SkillPoint);
    }

    public void AddExperience(float experience)
    {
        CurrentXp += experience;

        while (CurrentXp >= XpToNextLevel)
        {
            CurrentXp -= XpToNextLevel;
            CurrentLevel++;
            SkillPoint++;
            PlayerEventBus.Instance.EmitLevelUp(CurrentLevel);
            UpdateXpRequirement();
        }
        PlayerEventBus.Instance.EmitExperienceUpdate(CurrentXp, XpToNextLevel, CurrentLevel, SkillPoint);

    }
    public bool SpendSkillPoint()
    {
        if (SkillPoint <= 0)
            return false;

        SkillPoint--;
        PlayerEventBus.Instance.EmitExperienceUpdate(CurrentXp, XpToNextLevel, CurrentLevel, SkillPoint);
        return true;
    }

    private void UpdateXpRequirement()
    {
        XpToNextLevel = 100 + CurrentLevel * 200;
    }
}
