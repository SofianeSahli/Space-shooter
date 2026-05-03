using Godot;
using System;
[GlobalClass]
public partial class ChargedAmmoData : AmmoData
{
	[Export] public float MaxChargeTime = 2f;
	[Export] public float MinDamage;
	[Export] public float MaxDamage;
	[Export] public float MinSpeed;
	[Export] public float MaxSpeed;
	[Export] public float MinScale;
	[Export] public float MaxScale;

	public override void ProcessCharge(ref float currentCharge, float delta)
	{
		currentCharge += delta;
	}

	public override void OnShoot(Canon canon, float chargeTime, PlayerStats playerStats)
	{
		canon.FireCharged(this, chargeTime);
	}

    public override void EmitStillReloading()
    {
    }

}
