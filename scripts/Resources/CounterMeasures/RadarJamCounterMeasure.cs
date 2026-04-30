using Godot;


[GlobalClass]
public partial class RadarJamCounterMeasure : CounterMeasureData
{
    [Export] public PackedScene PackedScene;

    public override void Activate(CharacterBody2D owner, RuntimeAbility stats)
    {
        float duration = stats.Duration.GetValue();
        var enemies = owner.GetTree().GetNodesInGroup("RadarDetectable");
        SpawnPulse(owner, Distance);
        foreach (Node node in enemies)
        {
            if (node is BaseEnnemy enemy)
            {
                float dist = enemy.GlobalPosition.DistanceTo(owner.GlobalPosition);

                if (dist <= Distance)
                {
                    enemy.ApplyRadarJam(duration);
                }
            }
        }
    }
    private void SpawnPulse(CharacterBody2D owner, float radius)
    {
        if (PackedScene == null) return;

        var pulse = PackedScene.Instantiate<Node2D>();
        var parent = owner.GetTree().CurrentScene as Node2D;

        if (parent == null) return;

        parent.AddChild(pulse);
        pulse.GlobalPosition = owner.GlobalPosition;

        if (pulse is RadarJam p)
        {
            p.MaxRadius = radius;
            p.Play();
        }
    }
    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }
}