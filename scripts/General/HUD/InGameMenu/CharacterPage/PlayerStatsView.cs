using Godot;
using System;

public partial class PlayerStatsView : VBoxContainer
{
	[Export]
	Label Health, Speed, Acceleration, Armor;
	PlayerStats stats;

	public override void _Ready()
	{
		var player = GetTree().GetFirstNodeInGroup("PlayerObject") as PlayerObject;
		if (player == null)
		{
			GD.PrintErr("Player not found in group 'PlayerObject'");
			return;
		}
		stats = player.GetNode<PlayerStats>("PlayerStats");

		PlayerEventBus.Instance.PlayerStatsChanged += RefreshUI;
	}
	public override void _ExitTree()
	{
		base._ExitTree();
		PlayerEventBus.Instance.PlayerStatsChanged -= RefreshUI;

	}
	public void RefreshUI()
	{
		Health.Text = stats.MaxHealth.ToString();
		Speed.Text = stats.Speed.ToString();
		Acceleration.Text = stats.Acceleration.ToString();
		Armor.Text = "0";
	}

}
