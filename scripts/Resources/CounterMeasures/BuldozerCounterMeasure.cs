using Godot;

[GlobalClass]
public partial class BuldozerCounterMeasure : CounterMeasureData
{
    [Export] public PackedScene BulldozerScene;

    public override void Activate(CharacterBody2D owner, RuntimeAbility stats)
    {
        if (owner == null || BulldozerScene == null || stats == null) return;

        var instance = BulldozerScene.Instantiate<BulldozerScene>();

        // Choose parent safely
        Node2D parent = owner.GetNodeOrNull<Node2D>("Canon")
                        ?? owner.GetTree().CurrentScene as Node2D;

        if (parent == null) return;

        parent.AddChild(instance);

        instance.GlobalPosition = parent.GlobalPosition;
        instance.GlobalRotation = parent.GlobalRotation;
        instance.Duration = stats.Duration.GetValue();
        instance.ImpactDamage = stats.Damage.GetValue();
        GD.Print(Duration);
        GD.Print(instance.ImpactDamage);
    }

    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }
}