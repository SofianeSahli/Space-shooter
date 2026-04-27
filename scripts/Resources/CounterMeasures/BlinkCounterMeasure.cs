using Godot;

[GlobalClass]
public partial class BlinkCounterMeasure : CounterMeasureData
{
    [Export] public bool UseMouseDirection = true;

    public override void Activate(CharacterBody2D owner, RuntimeAbility stats)
    {
        if (owner == null || stats == null) return;

        Vector2 direction;

        if (UseMouseDirection)
        {
            Vector2 mousePos = owner.GetGlobalMousePosition();
            direction = (mousePos - owner.GlobalPosition).Normalized();
        }
        else
        {
            direction = -owner.Transform.Y;
        }

        // 🔥 USE MODIFIED DISTANCE
        float distance = stats.Distance.GetValue();

        Vector2 targetPosition = owner.GlobalPosition + direction * distance;

        (owner as PlayerObject)?.PerformBlink(targetPosition);
    }

    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }
}