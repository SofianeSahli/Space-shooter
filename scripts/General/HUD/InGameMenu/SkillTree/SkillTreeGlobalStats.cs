using Godot;
using System;

public partial class SkillTreeGlobalStats : MarginContainer
{
	[Export]
	Label PlayerLevel, AvailablePoints, InvestedPoints;

	public override void _Ready()
	{
		 PlayerEventBus.Instance.ExperienceUpdate += RefreshUi;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public  void RefreshUi(float CurrentXp, float XpToNext, int Level, int SkillPoints)
	{
		PlayerLevel.Text = Level.ToString();
		AvailablePoints.Text = SkillPoints.ToString();
	}
}
