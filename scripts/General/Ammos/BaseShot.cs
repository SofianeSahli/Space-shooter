using Godot;

public partial class BaseShot : Area2D
{
	protected float speed;
	protected float damage;
	public Vector2 direction;
	public AmmoData ammoData;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		AreaEntered += OnBodyEntered;

	}

	public override void _Process(double delta)
	{
		GlobalPosition += direction * speed * (float)delta;
	}

	public virtual void Setup(InstantAmmoData ammo, float finalDamage = 0)
	{
		ammoData = ammo;
		speed = ammo.Speed;
		damage = finalDamage == 0 ? ammo.Damage : finalDamage;
		direction = Vector2.Up.Rotated(Rotation);
	}

	protected virtual void OnBodyEntered(Node body)
	{
		Node target = body;
		while (target != null &&
			   target.GetNodeOrNull<HealthIndicator>("HealthIndicator") == null)
		{
			target = target.GetParent();
		}

		if (target == null)
		{
			QueueFree();
			return;
		}

		var health = target.GetNode<HealthIndicator>("HealthIndicator");

		health.ApplyDamage(-damage);
		GD.Print(damage);
		if (ammoData?.ImpactScene != null)
		{
			var impact = ammoData.ImpactScene.Instantiate<Node2D>();
			GetTree().CurrentScene.AddChild(impact);
			impact.GlobalPosition = GlobalPosition;
		}

		QueueFree();
	}
}