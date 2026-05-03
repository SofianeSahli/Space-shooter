using Godot;

[GlobalClass]
public partial class MinesData : AmmoData
{
    [Export] public float SpawnOffset = 20f;
    [Export] public float MinDropRange = 40f;
    [Export] public float MaxDropRange = 180f;
    [Export] public float Damage = 500f;
    [Export] public float ExplosionRadius = 120f;
    public override void OnShoot(Canon canon, float chargeTime, PlayerStats playerStats)
    {
        if (ProjectileScene == null) return;

        var mine = ProjectileScene.Instantiate<Node2D>() as Mines;
        if (mine == null) return;

        var player = canon.GetParent<PlayerObject>();
        if (player == null) return;

        // 🔥 Build proper damage data
        var dmg = new DamageData
        {
            Amount = Damage * playerStats.DamageMultiplier, // or however you scale
            CritMultiplier = playerStats.CritMultiplier,
            ArmorPenetration = playerStats.ArmorPenetration,
            IgnoreArmor = false,
            IgnoreShield = false,
            Source = player,
            Type = DamageType.Explosion
        };

        mine.DamageData = dmg; // ✅ pass full data instead of float
        mine.ExplosionFXScene = ImpactScene;
        mine.ExplosionRadius = ExplosionRadius;

        float t = Mathf.Clamp(chargeTime, 0f, 1f);
        float dropDistance = Mathf.Lerp(MinDropRange, MaxDropRange, t);

        Vector2 direction = Vector2.Down.Rotated(player.Rotation);

        mine.GlobalPosition = player.GlobalPosition + direction * dropDistance;
        mine.Rotation = player.Rotation;

        canon.GetTree().CurrentScene.AddChild(mine);
    }

    public override void ProcessCharge(ref float currentCharge, float delta)
    {
    }


    public override void EmitStillReloading()
    {
        GD.Print("Mine still on charge, emitting signal...");
        EmitSignal(SignalName.StillOnCharge);
    }


}