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
		Laser = GD.Load<PackedScene>("res://Scenes/Bullets/BulletRed.tscn");
		ShootTimer = GetNode<Timer>("BaseShotTimer");
		AimingLine = GetNode<Line2D>("AimingLine");
		var Control = GetParent().GetNodeOrNull<Controls>("ControlNode");
		AimingLine.Visible = false;

		if (Control != null)
		{
			Control.ShootSignal += OnBaseShoot;
			Control.ChargeUpdated += UpdateAimingLine;
		}
	}

	public void UpdateAimingLine(float chargePercent)
	{
		if (chargePercent == 0)
			return;
		AimingLine.Visible = true;

		Vector2 start = Vector2.Zero;

		// direction player is facing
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
		float damage = Mathf.Lerp(10f, 100f, chargePercent);
		float speed = Mathf.Lerp(1800f, 3600f, chargePercent);
		float scale = Mathf.Lerp(0.5f, 2.0f, chargePercent);
		projectile.ImpactDamage = damage;
		projectile.Speed = speed;
		projectile.DesiredScale = Vector2.One * scale;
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
