using Godot;

[GlobalClass]
public partial class BlinkCounterMeasure : CounterMeasureData
{
    [Export] public float Distance = 300f;
    [Export] public bool UseMouseDirection = true;

    public override void Activate(CharacterBody2D owner)
    {

        Vector2 direction;

        if (UseMouseDirection)
        {
            Vector2 mousePos = owner.GetGlobalMousePosition();
            direction = (mousePos - owner.GlobalPosition).Normalized();
        }
        else
        {
            direction = -owner.Transform.Y; // forward
        }

        Vector2 targetPosition = owner.GlobalPosition + direction * Distance;

        (owner as PlayerObject).PerformBlink(targetPosition);
    }
    
    public override void EmitStillOnCooldown()
    {
        EmitSignal(SignalName.StillOnCooldown);
    }

}