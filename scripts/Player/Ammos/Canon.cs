using Godot;
using System;

public partial class Canon : Marker2D
{
	private bool CanShoot = true;

	private Timer ShootTimer;
	private Line2D AimingLine;

	[Export]
	public AmmoData PrimaryLoadOut;
	[Export]
	public AmmoData SecondaryLoadOut;
	[Export]
	private PlayerStats PlayerStats;
	public override void _Ready()
	{
		ShootTimer = GetNode<Timer>("BaseShotTimer");
		AimingLine = GetNode<Line2D>("AimingLine");
		AimingLine.Visible = false;

		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.ShootSignal += OnBaseShoot;
			PlayerEventBus.Instance.ChargeUpdated += UpdateAimingLine;
			PlayerEventBus.Instance.PrimaryLoadOutChanged += OnPrimaryLoadOutChanged;
			PlayerEventBus.Instance.SecondaryLoadOutChanged += OnPrimaryLoadOutChanged;
			//	PlayerEventBus.Instance.CounterMeasureSystemChanged += OnPrimaryLoadOutChanged;
			PlayerEventBus.Instance.CallDeferred(
				nameof(PlayerEventBus.EmitPrimaryLoadOutChanged),
				PrimaryLoadOut
			);
		}
	}

	// 🔥 Set ammo from outside (Player/Loadout)
	public void SetAmmo(AmmoData ammo)
	{
		PrimaryLoadOut = ammo;
	}

	private void OnPrimaryLoadOutChanged(AmmoData ammo)
	{
		PrimaryLoadOut = ammo;
	}
	private void OnSecondaryLoadOutChanged(AmmoData ammo)
	{
		SecondaryLoadOut = ammo;
	}

	// ================================
	// 🎯 AIMING LINE
	// ================================

	public void UpdateAimingLine(float chargePercent)
	{
		if (PrimaryLoadOut is not ChargedAmmoData)
		{
			AimingLine.Visible = false;
			return;
		}

		if (chargePercent <= 0f)
		{
			AimingLine.Visible = false;
			return;
		}

		AimingLine.Visible = true;

		Vector2 start = Vector2.Zero;
		Vector2 direction = Vector2.Up.Rotated(Rotation);

		float length = 600f;

		var space = GetWorld2D().DirectSpaceState;
		var query = PhysicsRayQueryParameters2D.Create(
			GlobalPosition,
			GlobalPosition + direction * length
		);

		var result = space.IntersectRay(query);
		Vector2 end = result.Count > 0
			? ToLocal((Vector2)result["position"])
			: direction * length;

		AimingLine.Points = new Vector2[] { start, end };
	}

	// ================================
	// 🔫 SHOOT ENTRY POINT (EventBus)
	// ================================

	public void OnBaseShoot(float chargeValue)
	{
		if (PrimaryLoadOut == null) return;

		// 🔥 Polymorphism happens HERE
		PrimaryLoadOut.OnShoot(this, chargeValue);

		AimingLine.Visible = false;

		CanShoot = false;
		ShootTimer.Start();
	}

	// ================================
	// 🔥 CALLED BY AmmoData
	// ================================

	public void FireCharged(ChargedAmmoData ammo, float chargeTime)
	{
		var projectile = ammo.ProjectileScene.Instantiate<ChargedShot>();

		var player = GetParent<PlayerObject>();

		projectile.GlobalPosition = player.GlobalPosition;
		projectile.Rotation = player.Rotation;

		float t = Mathf.Clamp(chargeTime / ammo.MaxChargeTime, 0f, 1f);

		float baseDamage = Mathf.Lerp(ammo.MinDamage, ammo.MaxDamage, t);

		float finalDamage =
			baseDamage * PlayerStats.DamageMultiplier +
			PlayerStats.FlatDamageBonus;


		// OPTIONAL: if you want fully correct architecture
		projectile.Setup(ammo, chargeTime, finalDamage);

		GetTree().CurrentScene.AddChild(projectile);
	}
	public void FireInstant(InstantAmmoData ammo)
	{
		var projectile = ammo.ProjectileScene.Instantiate<BaseShot>();

		var player = GetParent<PlayerObject>();

		projectile.GlobalPosition = player.GlobalPosition;
		projectile.Rotation = player.Rotation;

		float finalDamage =
			ammo.Damage * PlayerStats.DamageMultiplier +
			PlayerStats.FlatDamageBonus;

		projectile.Setup(ammo, finalDamage);

		GetTree().CurrentScene.AddChild(projectile);
	}
	// ================================
	// 🔄 RESET
	// ================================

	public void CansShootAgain()
	{
		CanShoot = true;
	}

	public override void _ExitTree()
	{
		base._ExitTree();

		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.ShootSignal -= OnBaseShoot;
			PlayerEventBus.Instance.ChargeUpdated -= UpdateAimingLine;
			PlayerEventBus.Instance.PrimaryLoadOutChanged -= OnPrimaryLoadOutChanged;
			PlayerEventBus.Instance.SecondaryLoadOutChanged -= OnPrimaryLoadOutChanged;
		}
	}

}