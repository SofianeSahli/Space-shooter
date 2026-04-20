using Godot;
using System;

public partial class PlayerMotor : Node2D
{
    private PlayerObject Player;
    private Engine engine;
    private PlayerStats stats;

    public override void _Ready()
    {
        Player = GetParent<PlayerObject>();

        engine = Player.GetNode<Marker2D>("EngineMarker")
                       .GetChild<Engine>(0);

        stats = Player.GetNode<PlayerStats>("PlayerStats");
    }

    public void TickMovement(Vector2 input, bool isBoosting, float dt)
    {
        Vector2 velocity = Player.Velocity;
        Vector2 mousePos = GetGlobalMousePosition();
        Vector2 toMouse = mousePos - Player.GlobalPosition;

        // ---------------- ROTATION ----------------
        if (toMouse.Length() > 5f)
        {
            float targetRotation = toMouse.Angle() + Mathf.Pi / 2f;
            Player.Rotation = Mathf.LerpAngle(
                Player.Rotation,
                targetRotation,
                stats.RotationSpeed * dt
            );
        }

        // ---------------- INPUT ----------------
        if (input.Length() > 1f)
            input = input.Normalized();

        float currentMaxSpeed = stats.Speed;
        float effectiveAcceleration = stats.Acceleration;
        float effectiveFriction = stats.Friction;

        if (input != Vector2.Zero)
        {
            float speedFactor = (input.Y < 0 || Mathf.Abs(input.X) > 0) ? 0.33f : 1f;
            currentMaxSpeed = stats.Speed * speedFactor;

            if (isBoosting)
            {
                engine.UpdateAnimation(EngineData.BOOST_ANIMATION);
                currentMaxSpeed *= stats.BoostMultiplier;
                effectiveAcceleration *= stats.BoostAccelerationModifier;
            }
            else
            {
                engine.UpdateAnimation(EngineData.MOVING_ANIMATION);
            }

            Vector2 forward = -Player.Transform.Y;
            Vector2 right = Player.Transform.X;
            Vector2 moveDir = forward * input.Y + right * input.X;
            Vector2 targetVelocity = moveDir * currentMaxSpeed;

            // Calculate acceleration force (units/sec²)
            Vector2 accelerationForce = moveDir * effectiveAcceleration;

            float alignment = velocity.Normalized().Dot(targetVelocity.Normalized());
            if (velocity.Length() < currentMaxSpeed || alignment > 0)
            {
                velocity += accelerationForce * dt;
            }
        }

        // Apply friction (deceleration in units/sec²)
        if (velocity.Length() > 0)
        {
            float frictionDecel = Mathf.Min(effectiveFriction * dt, velocity.Length());
            velocity = velocity.MoveToward(Vector2.Zero, frictionDecel);
        }

        // Clamp to max speed
        Player.Velocity = velocity.LimitLength(currentMaxSpeed);

        engine?.ChangeAnimation(Player.Velocity);
        Player.MoveAndSlide();
        ClampPlayerToBounds();
    }

    private void ClampPlayerToBounds()
    {
        Vector2 pos = Player.GlobalPosition;
        var bounds = GameManager.Instance.WorldBounds;

        float padding = 50f;

        float minX = bounds.Position.X + padding;
        float maxX = bounds.Position.X + bounds.Size.X - padding;
        float minY = bounds.Position.Y + padding;
        float maxY = bounds.Position.Y + bounds.Size.Y - padding;

        pos.X = Mathf.Clamp(pos.X, minX, maxX);
        pos.Y = Mathf.Clamp(pos.Y, minY, maxY);

        if (pos.X <= minX || pos.X >= maxX)
            Player.Velocity = new Vector2(0, Player.Velocity.Y);

        if (pos.Y <= minY || pos.Y >= maxY)
            Player.Velocity = new Vector2(Player.Velocity.X, 0);

        Player.GlobalPosition = pos;
    }
}