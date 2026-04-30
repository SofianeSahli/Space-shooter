using Godot;
using System;

public partial class BulldozerScene : Area2D
{

	public float ImpactDamage = 200f;
	public float Duration = 10f;
	private float timer;
	[Export]
	private AnimatedSprite2D sprite2D;
	public override void _Ready()
	{
		BodyEntered += ApplyDamage;
		AreaEntered += ApplyDamage;
		timer = Duration;
		sprite2D.Modulate = new Color(1.5f, 1.5f, 1.5f);

	}

	public override void _Process(double delta)
	{
		timer -= (float)delta;

		if (timer <= 0f)
		{
			QueueFree();
		}
	}

	public void ApplyDamage(Node2D body)
	{
		if (body is IDamageable dmg)
		{

			dmg.OnApplyDamage(new DamageData
			{
				Amount = ImpactDamage,
				Source = this,
				Type = DamageType.Normal,
				IgnoreArmor = false,
				IgnoreShield = false,
				CritMultiplier = 1f,
				ArmorPenetration = 0f
			});
		}
	}

}
