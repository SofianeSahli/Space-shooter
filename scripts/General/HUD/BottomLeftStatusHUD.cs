using Godot;
using System;

public partial class BottomLeftStatusHUD : PanelContainer
{
	[Export]
	private HSlider HealthBar, ExperienceSlider, BoostSlider;
	[Export]
	private Label HealthLabel, ExperienceLabel, BoostLabel;

	private float targetBoostValue = 100f;


	public async override void _Ready()
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		ConnectToPlayer();
	}

	private void ConnectToPlayer()
	{
		var players = GetTree().GetNodesInGroup("PlayerObject");
		if (players.Count == 0) return;

		var player = players[0];
		var health = player.GetNodeOrNull<HealthIndicator>("HealthIndicator");

		if (health != null)
		{
			health.Damaged += OnHealthChanged;
			OnHealthChanged(health.CurrentHealth, health.MaxHealth);
		}

		// ✔ EventBus
		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.BoostChanged += OnBoostChanged;
			PlayerEventBus.Instance.ExperienceUpdate += ExperienceUpdate;
		}
	}

	public override void _Process(double delta)
	{


		if (BoostSlider != null)
		{
			BoostSlider.Value = Mathf.MoveToward(
				(float)BoostSlider.Value,
				targetBoostValue,
				80f * delta
			);
		}
	}


	private void OnHealthChanged(float current, float max)
	{
		if (!IsInstanceValid(HealthBar)) return;

		HealthBar.MaxValue = max;
		HealthBar.Value = current;

		if (IsInstanceValid(HealthLabel))
			HealthLabel.Text = $"{Mathf.Round(current)} / {Mathf.Round(max)}";
	}
	public void ExperienceUpdate(float currentExperience, float xpToNextLevel, int currentLevel, int skillPoints)
	{
		if (!IsInstanceValid(ExperienceSlider)) return;

		ExperienceSlider.MaxValue = xpToNextLevel;
		ExperienceSlider.Value = currentExperience;

		if (IsInstanceValid(ExperienceLabel))
			ExperienceLabel.Text = $"Lv {currentLevel} - {Mathf.Round(currentExperience)}/{Mathf.Round(xpToNextLevel)}";
	}


	private void OnBoostChanged(float value, bool isCoolingDown)
	{
		if (!IsInstanceValid(BoostSlider)) return;

		targetBoostValue = Mathf.Clamp(value, 0f, 1f) * 100f;

		if (IsInstanceValid(BoostLabel))
		{
			string state = isCoolingDown ? "CD" : "Boost";
			BoostLabel.Text = $"{state} {Mathf.Round(value * 100f)}%";
		}
	}

	public override void _ExitTree()
	{
		var players = GetTree().GetNodesInGroup("PlayerObject");

		if (players.Count > 0)
		{
			var player = players[0];
			var health = player.GetNodeOrNull<HealthIndicator>("HealthIndicator");

			if (health != null)
				health.Damaged -= OnHealthChanged;
		}

		// 🔥 CRITICAL FIX: unsubscribe from EventBus
		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.BoostChanged -= OnBoostChanged;
		}
	}
}