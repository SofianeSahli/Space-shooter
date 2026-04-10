using Godot;
using System;

public partial class Hud : Control
{

	private ColorRect SpeedMeter;
	private Label ScoreLabel;
	private Label TimerLabel;
	private float elapsedTime = 0f;
	private Label AnouncementLabel;

	float currentAngle;
	public override void _Ready()
	{

		SpeedMeter = GetNode<ColorRect>("BottomContainer/HBoxContainer/BottomCenterStatus/SpeedMeter");
		ScoreLabel = GetNode<Label>("MarginContainer/HBoxContainer/ScoreLabel");
		TimerLabel = GetNode<Label>("MarginContainer/HBoxContainer2/TimerLabel");
		AnouncementLabel = GetNode<Label>("Anoucement");
		GameManager.Instance.ScoreChanged += OnScoreUpdated;

		var players = GetTree().GetNodesInGroup("PlayerObject");

		if (players.Count > 0)
		{
			var player = players[0];
			var control = player.GetNode<Controls>("ControlNode");
			var health = player.GetNodeOrNull<HealthIndicator>("HealthIndicator");
			(player as PlayerObject).CurrentZoneChanged += OnAnoucementChange;
			control.SpeedChanged += OnSpeedChanged;
		}

	}
	
	public override void _Process(double delta)
	{
		float dt = (float)delta;
		elapsedTime += dt;
		int minutes = (int)(elapsedTime / 60);
		int seconds = (int)(elapsedTime % 60);

		TimerLabel.Text = $"{minutes:00}:{seconds:00}";
	}




	private void OnScoreUpdated(int score)
	{
		ScoreLabel.Text = score.ToString();
	}

	public override void _ExitTree()
	{
		if (GameManager.Instance != null)
		{
			GameManager.Instance.ScoreChanged -= OnScoreUpdated;

		}
	}
	public void OnSpeedChanged(float speedRatio)
	{
		(SpeedMeter.Material as ShaderMaterial).SetShaderParameter("value", speedRatio);

	}
	public void OnAnoucementChange(string annoucement)
	{
		this.AnouncementLabel.Text = annoucement;
	}
}