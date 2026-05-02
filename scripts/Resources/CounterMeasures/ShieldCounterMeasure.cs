using Godot;

[GlobalClass]
public partial class ShieldCounterMeasure : CounterMeasureData
{
    [Export]
    private PackedScene ShieldScene;
    public override void Activate(CharacterBody2D owner, RuntimeAbility stats)
    {
        GD.Print(owner);
        if (owner == null || stats == null) return;

        var shieldable = owner as IShieldable;
        if (shieldable == null) return;

        float duration = stats.Duration.GetValue();
        float amount = stats.Damage.GetValue();
        shieldable.ApplyShield(amount, duration);
        var SpawnPosition = owner.GlobalPosition;
        SpawnShieldScene(SpawnPosition, owner);
    }
    private void SpawnShieldScene(Vector2 GlobalPosition, CharacterBody2D Owner)
    {
        if (ShieldScene == null) return;
        var Scene = ShieldScene.Instantiate<Node2D>();
        Scene.Position = Vector2.Zero;
        if(Scene is Shield shield)
        {
            shield.Init(Owner);
        }
        Owner.AddChild(Scene);
    }
    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }
}