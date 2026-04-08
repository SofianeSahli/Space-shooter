using Godot;
using System;

public partial class Bullet : Area2D
{
	private PackedScene ImpactScene = GD.Load<PackedScene>("res://Scenes/Bullets/BulletImpact.tscn");

	public float Speed { get; set; }
	[Export]
	public float ImpactDamage { get; set; }
	[Export]
	public Vector2 DesiredScale { get; set; }
	public Vector2 Direction { get; set; } = Vector2.Zero;
	public override void _Ready()
	{
		Tween tween = CreateTween();
		GD.Print(ImpactDamage);
		tween.TweenProperty(this, "scale", DesiredScale, 0.5f)
				 .SetTrans(Tween.TransitionType.Bounce)
				 .SetEase(Tween.EaseType.Out);
		BodyEntered += CollisionDetected;
	}

	public override void _Process(double delta)
	{

		Vector2 moveDir;
		if (Direction != Vector2.Zero)
			moveDir = Direction;
		else
			moveDir = -Transform.Y; // fallback (player shooting)
		Position += moveDir * Speed * (float)delta;
	}


	public void CollisionDetected(Node2D body)
	{

		Node target = body;
		while (target != null && target.GetNodeOrNull<HealthIndicator>("HealthIndicator") == null)
		{
			target = target.GetParent();
		}
		if (target == null) return;

		HealthIndicator health = target.GetNode<HealthIndicator>("HealthIndicator");
		health.ApplyDamage(-ImpactDamage);
		var impact = ImpactScene.Instantiate<Node2D>();
		GetTree().CurrentScene.AddChild(impact);
		impact.GlobalPosition = GlobalPosition;
		QueueFree();
	}
	public void Destroy()
	{
		QueueFree();
	}
}
