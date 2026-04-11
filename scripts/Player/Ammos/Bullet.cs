using Godot;
using System;

public partial class Bullet : Area2D
{


	[Export]
	public AmmoData AmmoStat;
	public Vector2 Direction { get; set; } = Vector2.Zero;
	public override void _Ready()
	{
		Tween tween = CreateTween();
		tween.TweenProperty(this, "scale", AmmoStat.DesiredScale, 0.5f)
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
		Position += moveDir * AmmoStat.Speed * (float)delta;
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
		health.ApplyDamage(-AmmoStat.ImpactDamage);
		var impact = AmmoStat.ImpactScene.Instantiate<Node2D>();
		GetTree().CurrentScene.AddChild(impact);
		impact.GlobalPosition = GlobalPosition;
		QueueFree();
	}
	public void Destroy()
	{
		QueueFree();
	}
}
