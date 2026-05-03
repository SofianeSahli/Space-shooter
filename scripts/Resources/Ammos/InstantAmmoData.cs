using Godot;
using System;

[GlobalClass]
public partial class InstantAmmoData : AmmoData
{
    [Export] public float Damage;
    [Export] public float Speed;
    [Export] public Vector2 Scale = Vector2.One;

    public override void ProcessCharge(ref float currentCharge, float delta)
    {
    }

    public override void OnShoot(Canon canon, float chargeTime, PlayerStats playerStats)
    {
        canon.FireInstant(this);
    }

    public override void EmitStillReloading()
    {
    }
}