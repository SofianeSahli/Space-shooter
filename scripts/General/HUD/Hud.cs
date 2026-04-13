using Godot;
using System;

public partial class Hud : Control
{
	private ColorRect SpeedMeter;
	private Label ScoreLabel;
	private Label TimerLabel;
	private Label AnouncementLabel;

	private float elapsedTime = 0f;

	public override void _Ready()
	{
		SpeedMeter = GetNode<ColorRect>("BottomContainer/HBoxContainer/BottomCenterStatus/SpeedMeter");
		ScoreLabel = GetNode<Label>("MarginContainer/HBoxContainer/ScoreLabel");
		TimerLabel = GetNode<Label>("MarginContainer/HBoxContainer2/TimerLabel");
		AnouncementLabel = GetNode<Label>("Anoucement");

		if (GameManager.Instance != null)
			GameManager.Instance.ScoreChanged += OnScoreUpdated;

		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.CurrentZoneChanged += OnAnoucementChange;
			PlayerEventBus.Instance.SpeedChanged += OnSpeedChanged;
		}
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;
		elapsedTime += dt;

		int minutes = (int)(elapsedTime / 60);
		int seconds = (int)(elapsedTime % 60);

		if (TimerLabel != null)
			TimerLabel.Text = $"{minutes:00}:{seconds:00}";
	}

	private void OnScoreUpdated(int score)
	{
		if (!IsInstanceValid(ScoreLabel)) return;
		ScoreLabel.Text = score.ToString();
	}

	public void OnSpeedChanged(float speedRatio)
	{
		if (!IsInstanceValid(SpeedMeter)) return;

		var mat = SpeedMeter.Material as ShaderMaterial;
		if (mat != null)
			mat.SetShaderParameter("value", speedRatio);
	}

	public void OnAnoucementChange(string annoucement)
	{
		if (!IsInstanceValid(AnouncementLabel)) return;
		AnouncementLabel.Text = annoucement;
	}

	public override void _ExitTree()
	{
		// ✔ GameManager cleanup
		if (GameManager.Instance != null)
			GameManager.Instance.ScoreChanged -= OnScoreUpdated;

		// 🔥 CRITICAL: EventBus cleanup
		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.CurrentZoneChanged -= OnAnoucementChange;
			PlayerEventBus.Instance.SpeedChanged -= OnSpeedChanged;
		}
	}
}