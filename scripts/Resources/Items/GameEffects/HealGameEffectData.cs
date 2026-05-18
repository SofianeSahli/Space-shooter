using Godot;

[GlobalClass]
public partial class HealGameEffectData : GameEffectData
{
    [Export] public int HealAmount;

    public override bool Apply(PlayerObject Player)
    {
        HealthIndicator health = Player.GetNodeOrNull<HealthIndicator>("HealthIndicator");
        if (health == null)
            return false;
        health.Heal(HealAmount);
        return true;
    }
}