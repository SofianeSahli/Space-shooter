using Godot;

[GlobalClass]

public partial class AmmoData : BaseItemData
{
    [Export] public PackedScene ProjectileScene;
    [Export] public PackedScene ImpactScene;

    // 🔥 Behavior (polymorphism)
    public virtual void ProcessCharge(ref float currentCharge, float delta)
    {

    }
    public virtual void OnShoot(Canon canon, float chargeTime)
    {

    }


}