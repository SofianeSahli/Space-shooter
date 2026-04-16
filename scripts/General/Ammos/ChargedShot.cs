using Godot;
using System;


public partial class ChargedShot : BaseShot
{
	
	public void Setup(ChargedAmmoData data, float chargeTime, float finalDamage)
	{
		ammoData = data;
		damage = finalDamage;
		float t = Mathf.Clamp(chargeTime / data.MaxChargeTime, 0f, 1f);
		speed = Mathf.Lerp(data.MinSpeed, data.MaxSpeed, t);
		Scale = Vector2.One * Mathf.Lerp(data.MinScale, data.MaxScale, t);
		direction = Vector2.Up.Rotated(Rotation);
	}
}