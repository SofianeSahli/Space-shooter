using Godot;
using System;

public partial class ExperienceSystem : Node2D
{
    public float CurrentXp;
    public int CurrentLevel = 1;
    public float XpToNextLevel = 200;
    public int SkillPoint;
    [Signal]
    public delegate void ExperienceUpdateEventHandler(float CurrentExperience, float XpToNextLevel, int CurrentLevel, int SkillPoint);
    [Signal]
    public delegate void LevelUpEventHandler(float CurrentLevel);

    public void AddExperience(float experience)
    {
        CurrentXp += experience;

        while (CurrentXp >= XpToNextLevel)
        {
            CurrentXp -= XpToNextLevel;
            CurrentLevel++;
            SkillPoint++;
            EmitSignal(SignalName.LevelUp, CurrentLevel);
            UpdateXpRequirement();
        }

        EmitSignal(SignalName.ExperienceUpdate, CurrentXp, XpToNextLevel, CurrentLevel, SkillPoint);
    }
    private void UpdateXpRequirement()
    {
        XpToNextLevel = 100 + CurrentLevel * 20; 
    }
}
