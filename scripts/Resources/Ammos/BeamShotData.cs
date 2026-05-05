using Godot;

[GlobalClass]
public partial class BeamShotData : AmmoData
{
    [Export] public float BeamLength = 600f;
    [Export] public float DamagePerSecond = 20f;
    [Export] public float AmmoConsumptionPerSecond = 10f;

    public override void EmitStillReloading()
    {
        EmitSignal(SignalName.StillOnCharge);
    }

    public override void OnShoot(Canon canon, float chargeTime, PlayerStats playerStats)
    {
    }

    public override void ProcessCharge(ref float currentCharge, float delta)
    {
    }
}