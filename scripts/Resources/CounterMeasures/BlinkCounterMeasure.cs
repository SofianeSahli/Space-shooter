using Godot;

[GlobalClass]
public partial class BlinkCounterMeasure : CounterMeasureData
{
    [Export] public bool UseMouseDirection = true;
    [Export] public PackedScene FireTrailScene;
    public override void Activate(CharacterBody2D owner, RuntimeAbility stats)
    {
        if (owner == null || stats == null) return;

        Vector2 start = owner.GlobalPosition;

        Vector2 direction;

        if (UseMouseDirection)
        {
            Vector2 mousePos = owner.GetGlobalMousePosition();
            direction = (mousePos - start).Normalized();
        }
        else
        {
            direction = -owner.Transform.Y;
        }

        float distance = stats.Distance.GetValue();
        Vector2 end = start + direction * distance;
        if (stats.HasPassive(AbilityPassive.FireTrail))
            SpawnTrail(owner, start, end);

        (owner as PlayerObject)?.PerformBlink(end);
    }
    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }

    private void SpawnTrail(CharacterBody2D owner, Vector2 start, Vector2 end)
    {
        if (FireTrailScene == null) return;

        var parent = owner.GetTree().CurrentScene as Node2D;
        if (parent == null) return;

        Vector2 direction = end - start;
        float length = direction.Length();

        if (length <= 1f) return;

        var trail = FireTrailScene.Instantiate<Node2D>();
        parent.AddChild(trail);
        direction = direction.Normalized();
        trail.GlobalPosition = start + direction * (length * 0.5f);
        trail.Rotation = direction.Angle() + Mathf.Pi / 2f;
        trail.Scale = new Vector2(1f, length / 100f);
    }
}