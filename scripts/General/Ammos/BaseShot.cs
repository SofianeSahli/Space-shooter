using Godot;

public partial class BaseShot : Area2D
{
	protected float speed;
	protected float damage;
	public Vector2 direction;
	InstantAmmoData ammoData;

    public override void _Ready()
    {
        base._Ready();
		BodyEntered += OnBodyEntered;
    }
	public virtual void Setup(InstantAmmoData data)
	{
		ammoData = data;
		damage = data.Damage;
		speed = data.Speed;
		Scale = data.Scale;
		direction = Vector2.Up.Rotated(Rotation);

	}
	public override void _Process(double delta)
	{
		GlobalPosition += direction * speed * (float)delta;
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

		HealthIndicator health = target.GetNode<HealthIndicator>("HealthIndicator");
		health.ApplyDamage(-damage);

		if (ammoData?.ImpactScene != null)
		{
			var impact = ammoData.ImpactScene.Instantiate<Node2D>();
			GetTree().CurrentScene.AddChild(impact);
			impact.GlobalPosition = GlobalPosition;
		}

		QueueFree();
	}
}