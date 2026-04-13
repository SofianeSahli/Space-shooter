using Godot;
using System;

public partial class ChargedShot : BaseShot
{

	private ChargedAmmoData ammoData;

	public override void _Ready()
	{
		direction = Vector2.Up.Rotated(Rotation);
		BodyEntered += OnBodyEntered;
	}

	public override void _Process(double delta)
	{
		GlobalPosition += direction * speed * (float)delta;
	}

	// 🔥 Called from Canon
	public void Setup(ChargedAmmoData data, float chargeTime)
	{
		ammoData = data;
		float t = Mathf.Clamp(chargeTime / data.MaxChargeTime, 0f, 1f);
		damage = Mathf.Lerp(data.MinDamage, data.MaxDamage, t);
		speed = Mathf.Lerp(data.MinSpeed, data.MaxSpeed, t);
		Scale = Vector2.One * Mathf.Lerp(data.MinScale, data.MaxScale, t);
	}

}