using Godot;

[GlobalClass]
public partial class BuldozerCounterMeasure : CounterMeasureData
{
    [Export] public PackedScene BulldozerScene;

    public override void Activate(CharacterBody2D owner, RuntimeAbility stats)
    {
        if (owner == null || BulldozerScene == null || stats == null) return;

        var instance = BulldozerScene.Instantiate<BulldozerScene>();

        Node2D parent = owner.GetNodeOrNull<Node2D>("Canon")
                        ?? owner.GetTree().CurrentScene as Node2D;

        if (parent == null) return;

        parent.AddChild(instance);
        instance.Position = new Vector2(3f, 9f);
        instance.Rotation = 0f;
        instance.Scale = new Vector2(0.5f, 0.5f);
        instance.Duration = stats.Duration.GetValue();
        instance.ImpactDamage = stats.Damage.GetValue();
    }
    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }
}