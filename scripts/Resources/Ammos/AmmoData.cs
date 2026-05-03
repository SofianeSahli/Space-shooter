using Godot;

[GlobalClass]

public abstract partial class AmmoData : BaseItemData
{
    [Export] public PackedScene ProjectileScene;
    [Export] public PackedScene ImpactScene;
    [Export]
    public float ReloadTime;
    [Export]
    public bool IsUnlimited;
    [Export] public float MagazineSize = 10f;

    [Export] public float MaxReserveAmmo = 100f;
    [Signal]
    public delegate void StillOnChargeEventHandler();
    public abstract void ProcessCharge(ref float currentCharge, float delta);
    public abstract void OnShoot(Canon canon, float chargeTime, PlayerStats playerStats);
    public abstract void EmitStillReloading();

}