using Godot;
using System;

public partial class Controls : Node2D
{
	private PlayerObject Player;
	private Engine engine;
	private float currentCharge = 0f;
	private float maxChargeTime = 2f;
	private bool isCharging = false;
	public bool IsDying { get; set; } = false;
	private float lastBoostValue = -1f;
	private bool lastCoolingState = false;
	[Export]
	private AbilitySystem AbilitySystem;
	private string[] AbilityActions;
	[Export] int AbilityCount = 4;
	[Export] PlayerStats PlayerStats;
	[Export] PlayerMotor PlayerMotor;
	[Export] HealthIndicator healthIndicator;
	[Export] GpuParticles2D ChargingCannon;
	public override void _Ready()
	{
		Player = GetParent<PlayerObject>();

		engine = Player.GetNode<Marker2D>("EngineMarker")
					   .GetChild<Engine>(0); // 🔥 safer than FindChild
		PlayerStats.Initialize(engine.Stats); // 🔥 THIS is the correct link

		healthIndicator.Died += () =>
		{
			IsDying = true;
		};
		AbilityActions = new string[AbilityCount];
		PlayerEventBus.Instance.MaxHealthChanged += MaxHealthChanged;
		for (int i = 0; i < AbilityCount; i++)
			AbilityActions[i] = $"Ability_{i + 1}";
		CallDeferred(nameof(EmitEngineReady));
	}
	// ------------------- CHARGE SYSTEM -------------------
	public void MaxHealthChanged(float MaxHealth)
	{
		healthIndicator.MaxHealthUpdated(MaxHealth);
	}
	public override void _Process(double delta)
	{
		if (Player == null || IsDying) return;

		if (Input.IsActionPressed("ui_accept"))
		{
			if (PlayerStats.CanChargeAttack)
			{
				isCharging = true;
				currentCharge += (float)delta;
				float chargePercent = currentCharge / maxChargeTime;
				PlayerEventBus.Instance?.EmitChargeUpdated(chargePercent);
			}
			else
			{
				isCharging = true;
				PlayerEventBus.Instance?.EmitChargeUpdated(0f);
				ReleaseAttack();
			}
		}

		if (Input.IsActionJustReleased("ui_accept"))
		{
			PlayerEventBus.Instance?.EmitChargeUpdated(0f);
			ReleaseAttack();
		}
		for (int i = 0; i < AbilityCount; i++)
		{
			if (Input.IsActionJustPressed(AbilityActions[i]))
			{
				AbilitySystem.Use(i);
			}
		}
		ChargingCannon.Visible = isCharging;

	}

	private void EmitEngineReady()
	{
		if (PlayerEventBus.Instance == null) return;

		PlayerEventBus.Instance.EmitEngineChanged(engine.Stats);
	}

	private void ReleaseAttack()
	{
		if (!isCharging) return;

		isCharging = false;
		float chargePercent = currentCharge / maxChargeTime;
		PlayerEventBus.Instance?.EmitShoot(chargePercent);
		currentCharge = 0f;
	}

	// ------------------- PHYSICS -------------------

	public override void _PhysicsProcess(double delta)
	{
		if (Player == null || IsDying) return;

		float dt = (float)delta;
		HandleBoost(dt);
		Vector2 input = new Vector2(
			Input.GetAxis("ui_left", "ui_right"),
			Input.GetAxis("ui_down", "ui_up")
		);
		PlayerMotor.TickMovement(input, PlayerStats.IsBoosting, dt);
		float speedRatio = Player.Velocity.Length() / PlayerStats.Speed;
		PlayerEventBus.Instance?.EmitSpeedChanged(Mathf.Abs(speedRatio));
	}


	// ------------------- BOOST SYSTEM -------------------

	private void HandleBoost(float dt)
	{
		bool boostHeld = Input.IsActionPressed("Boost");
		PlayerStats.UpdateBoost(dt, boostHeld);
		BoostNotifier();
	}

	// ------------------- MOVEMENT -------------------

	private void BoostNotifier()
	{
		float value = PlayerStats.BoostEnergy / PlayerStats.MaxBoostEnergy;
		bool cooling = PlayerStats.CooldownTimer > 0;

		if (Mathf.IsEqualApprox(value, lastBoostValue) && cooling == lastCoolingState)
			return;

		lastBoostValue = value;
		lastCoolingState = cooling;
		PlayerEventBus.Instance?.EmitBoostChanged(value, cooling);
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		PlayerEventBus.Instance.MaxHealthChanged -= MaxHealthChanged;

	}

}