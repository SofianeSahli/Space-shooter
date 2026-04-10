using Godot;
using System;

public partial class BottomLeftStatusHUD : Control
{
	private HSlider HealthBar;
	private HSlider ChargeBar;
	private HSlider BoostSlider;
	private HSlider ExperienceSlider;
	private float targetBoostValue = 100f;
	private float targetCharge = 0f;
	private Label ExperienceLabel;
	public async override void _Ready()
	{
		// Get UI nodes
		HealthBar = GetNode<HSlider>("Box/HealthContainer/HealthBar");
		ChargeBar = GetNode<HSlider>("Box/ChargedShootContainer/CannonCharge");
		BoostSlider = GetNode<HSlider>("Box/EngineBoostContainer/EngineBoost");
		ExperienceSlider = GetNode<HSlider>("Box/ExperienceContainer/ExperienceSlider");
		ExperienceLabel = GetNode<Label>("Box/ExperienceContainer/ExperienceLabel");

		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		ConnectToPlayer();
	}

	private void ConnectToPlayer()
	{
		var players = GetTree().GetNodesInGroup("PlayerObject");

		if (players.Count == 0)
			return;

		var player = players[0];

		var control = player.GetNodeOrNull<Controls>("ControlNode");
		var health = player.GetNodeOrNull<HealthIndicator>("HealthIndicator");
		var Experience = player.GetNodeOrNull<ExperienceSystem>("ExperienceSystem");
		// Health
		if (health != null)
		{
			health.Damaged += OnHealthChanged;
			OnHealthChanged(health.CurrentHealth, health.MaxHealth);
		}

		if (control != null)
		{
			control.ChargeUpdated += OnChargeUpdated;
			control.BoostChanged += OnBoostChanged;
		}

		if (Experience != null)
		{
			Experience.ExperienceUpdate += OnExperienceUpdate;
			OnExperienceUpdate(Experience.CurrentXp, Experience.XpToNextLevel, Experience.CurrentLevel, Experience.SkillPoint);
		}
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		// Smooth charge
		ChargeBar.Value = Mathf.Lerp(
			(float)ChargeBar.Value,
			targetCharge,
			150f * dt
		);

		// Smooth boost
		BoostSlider.Value = Mathf.MoveToward(
			(float)BoostSlider.Value,
			targetBoostValue,
			80f * dt
		);
	}

	// --- SIGNAL HANDLERS ---

	private void OnHealthChanged(float current, float max)
	{
		HealthBar.MaxValue = max;
		HealthBar.Value = current;
	}

	private void OnChargeUpdated(float chargePercent)
	{
		targetCharge = chargePercent;
	}

	private void OnBoostChanged(float value, bool isCoolingDown)
	{
		targetBoostValue = Mathf.Clamp(value, 0f, 1f) * 100f;

		BoostSlider.Modulate = isCoolingDown
			? new Color(1f, 0.5f, 0.5f)
			: new Color(0.5f, 1f, 1f);
	}

	public override void _ExitTree()
	{
		var players = GetTree().GetNodesInGroup("PlayerObject");

		if (players.Count == 0)
			return;

		var player = players[0];

		var control = player.GetNodeOrNull<Controls>("ControlNode");
		var health = player.GetNodeOrNull<HealthIndicator>("HealthIndicator");

		if (health != null)
			health.Damaged -= OnHealthChanged;

		if (control != null)
		{
			control.ChargeUpdated -= OnChargeUpdated;
			control.BoostChanged -= OnBoostChanged;
		}
	}

	public void OnExperienceUpdate(float CurrentExperience, float XpToNextLevel, int CurrentLevel, int SkillPoint)
	{
		ExperienceSlider.Value = CurrentExperience;
		ExperienceSlider.MaxValue = XpToNextLevel;
		ExperienceLabel.Text = "Level " + CurrentLevel + " " + CurrentExperience + " / " + XpToNextLevel;
	}
}