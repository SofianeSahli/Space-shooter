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
	private AbilitySystem AbilitySystem;
	private string[] AbilityActions;
	[Export] int AbilityCount = 4;
	public override void _Ready()
	{
		Player = GetParent<PlayerObject>();

		engine = Player.GetNode<Marker2D>("EngineMarker")
					   .GetChild<Engine>(0); // 🔥 safer than FindChild

		Player.GetNode<HealthIndicator>("HealthIndicator").Died += () =>
		{
			IsDying = true;
		};
		AbilitySystem = Player.GetNode<AbilitySystem>("AbilitySystem");
		AbilityActions = new string[AbilityCount];

		for (int i = 0; i < AbilityCount; i++)
			AbilityActions[i] = $"Ability_{i + 1}";
		CallDeferred(nameof(EmitEngineReady));
	}
	// ------------------- CHARGE SYSTEM -------------------

	public override void _Process(double delta)
	{
		if (Player == null || IsDying) return;

		if (Input.IsActionPressed("ui_accept"))
		{
			isCharging = true;
			currentCharge += (float)delta;

			float chargePercent = currentCharge / maxChargeTime;

			PlayerEventBus.Instance?.EmitChargeUpdated(chargePercent);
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
		PhysicsHandling(dt);
		float speedRatio = Player.Velocity.Length() / engine.Stats.Speed;
		PlayerEventBus.Instance?.EmitSpeedChanged(Mathf.Abs(speedRatio));
	}



	// ------------------- BOOST SYSTEM -------------------

	private void HandleBoost(float dt)
	{
		bool boostHeld = Input.IsActionPressed("Boost");

		if (engine.Stats.CooldownTimer > 0)
		{
			engine.Stats.CooldownTimer -= dt;
			engine.Stats.IsBoosting = false;
			BoostNotifier();
			return;
		}

		if (boostHeld && engine.Stats.BoostEnergy > 0f)
		{
			engine.Stats.IsBoosting = true;
			engine.Stats.BoostEnergy -= engine.Stats.DepletionRate * dt;
			engine.Stats.RechargeDelayTimer = engine.Stats.RechargeDelay;

			if (engine.Stats.BoostEnergy <= 0f)
			{
				engine.Stats.BoostEnergy = 0f;
				engine.Stats.IsBoosting = false;
				engine.Stats.CooldownTimer = engine.Stats.BoostCooldown;
			}
		}
		else
		{
			engine.Stats.IsBoosting = false;

			if (engine.Stats.RechargeDelayTimer > 0f)
			{
				engine.Stats.RechargeDelayTimer -= dt;
			}
			else
			{
				engine.Stats.BoostEnergy = Mathf.Min(
					engine.Stats.BoostEnergy + engine.Stats.RechargeRate * dt,
					engine.Stats.MaxBoostEnergy
				);
			}
		}

		BoostNotifier();
	}

	// ------------------- MOVEMENT -------------------

	private void PhysicsHandling(float dt)
	{
		Vector2 velocity = Player.Velocity;

		Vector2 mousePos = GetGlobalMousePosition();
		Vector2 toMouse = mousePos - Player.GlobalPosition;

		if (toMouse.Length() > 5f)
		{
			float targetRotation = toMouse.Angle() + Mathf.Pi / 2f;

			Player.Rotation = Mathf.LerpAngle(
				Player.Rotation,
				targetRotation,
				engine.Stats.RotationSpeed * dt
			);
		}

		Vector2 input = new Vector2(
			Input.GetAxis("ui_left", "ui_right"),
			Input.GetAxis("ui_down", "ui_up")
		);

		if (input.Length() > 1f)
			input = input.Normalized();

		float maxSpeed = engine.Stats.Speed;

		if (input != Vector2.Zero)
		{
			float speed = engine.Stats.Speed;
			float accel = engine.Stats.Acceleration;
			float speedFactor = (input.Y < 0 || Mathf.Abs(input.X) > 0) ? 0.33f : 1f;
			speed *= speedFactor;
			maxSpeed *= speedFactor;

			if (engine.Stats.IsBoosting)
			{
				engine.UpdateAnimation(EngineData.BOOST_ANIMATION);

				speed *= engine.Stats.BoostMultiplier;
				maxSpeed *= engine.Stats.BoostMultiplier;
				accel *= engine.Stats.BoostAccelerationModifier;
			}
			else
			{
				engine.UpdateAnimation(EngineData.MOVING_ANIMATION);
			}

			Vector2 forward = -Player.Transform.Y;
			Vector2 right = Player.Transform.X;
			Vector2 moveDir = forward * input.Y + right * input.X;
			velocity = velocity.MoveToward(moveDir * speed, accel * dt);
		}
		else
		{
			velocity = velocity.MoveToward(Vector2.Zero, engine.Stats.Friction * dt);
		}

		Player.Velocity = velocity.LimitLength(maxSpeed);
		engine?.ChangeAnimation(Player.Velocity);
		Player.MoveAndSlide();
		ClampPlayerToBounds();
	}

	// ------------------- BOOST UI -------------------

	private void BoostNotifier()
	{
		float value = engine.Stats.BoostEnergy / engine.Stats.MaxBoostEnergy;
		bool cooling = engine.Stats.CooldownTimer > 0;
		if (Mathf.IsEqualApprox(value, lastBoostValue) && cooling == lastCoolingState)
			return;
		lastBoostValue = value;
		lastCoolingState = cooling;
		PlayerEventBus.Instance?.EmitBoostChanged(value, cooling);
	}

	private void ClampPlayerToBounds()
	{
		Vector2 pos = Player.GlobalPosition;
		var bounds = GameManager.Instance.WorldBounds;
		float padding = 50f;
		float minX = bounds.Position.X + padding;
		float maxX = bounds.Position.X + bounds.Size.X - padding;
		float minY = bounds.Position.Y + padding;
		float maxY = bounds.Position.Y + bounds.Size.Y - padding;
		pos.X = Mathf.Clamp(pos.X, minX, maxX);
		pos.Y = Mathf.Clamp(pos.Y, minY, maxY);

		if (pos.X <= minX || pos.X >= maxX)
			Player.Velocity = new Vector2(0, Player.Velocity.Y);

		if (pos.Y <= minY || pos.Y >= maxY)
			Player.Velocity = new Vector2(Player.Velocity.X, 0);

		Player.GlobalPosition = pos;
	}
}