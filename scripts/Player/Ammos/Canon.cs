using Godot;
using System;

public partial class Canon : Marker2D
{
	public PackedScene Laser;
	private bool CanShoot = true;
	Timer ShootTimer;
	Line2D AimingLine;

	public override void _Ready()
	{
		Laser = GD.Load<PackedScene>("res://Scenes/Character/Ammos/BulletRed.tscn");
		ShootTimer = GetNode<Timer>("BaseShotTimer");
		AimingLine = GetNode<Line2D>("AimingLine");
		AimingLine.Visible = false;

		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.ShootSignal += OnBaseShoot;
			PlayerEventBus.Instance.ChargeUpdated += UpdateAimingLine;
		}
	}

	public void UpdateAimingLine(float chargePercent)
	{
		if (chargePercent == 0)
			return;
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
		Vector2 end;

		if (result.Count > 0)
		{
			end = ToLocal((Vector2)result["position"]);
		}
		else
		{
			end = direction * length;
		}

		AimingLine.Points = new Vector2[] { start, end };
	}
	public void OnBaseShoot(float chargePercent)
	{
		if (!CanShoot) return;

		var projectile = Laser.Instantiate<Bullet>();
		float damage = Mathf.Lerp(projectile.AmmoStat.MaxDamage, projectile.AmmoStat.MinDamage, chargePercent);
		float speed = Mathf.Lerp(projectile.AmmoStat.MaxSpeed, projectile.AmmoStat.MinSpeed, chargePercent);
		float scale = Mathf.Lerp(projectile.AmmoStat.MaxScale, projectile.AmmoStat.MinScale, chargePercent);
		projectile.AmmoStat.ImpactDamage = damage;
		projectile.AmmoStat.Speed = speed;
		projectile.AmmoStat.DesiredScale = Vector2.One * scale;
		projectile.GlobalPosition = GlobalPosition;
		projectile.GlobalPosition = GetParent<PlayerObject>().GlobalPosition;
		projectile.Rotation = GetParent<PlayerObject>().Rotation;
		GetTree().CurrentScene.AddChild(projectile);
		AimingLine.Visible = false;
		ShootTimer.Start();
	}

	public void CansShootAgain()
	{
		CanShoot = true;
	}
}
