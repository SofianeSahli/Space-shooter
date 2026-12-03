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
        // ---------------- ROTATION (constant angular speed, no easing tail) ----------------
        Vector2 toMouse = GetGlobalMousePosition() - Player.GlobalPosition;
        if (toMouse.Length() > 5f)
        {
            float targetRotation = toMouse.Angle() + Mathf.Pi / 2f;
            float diff = Mathf.AngleDifference(Player.Rotation, targetRotation);
            float step = stats.RotationSpeed * dt;
            Player.Rotation += Mathf.Clamp(diff, -step, step);
        }

        // ---------------- INPUT ----------------
        if (input.Length() > 1f)
            input = input.Normalized();

        // Boost without direction input thrusts forward
        if (isBoosting && input == Vector2.Zero)
            input = Vector2.Up;

        // Velocity moves toward a target: thrust when steering, friction when idle.
        // This gives acceleration, braking and drift decay without special cases
        // and without snapping the speed.
        Vector2 targetVelocity = Vector2.Zero;
        float rate = stats.Friction;

        if (input != Vector2.Zero)
        {
            float speedFactor = (input.Y < 0 || Mathf.Abs(input.X) > 0) ? 0.33f : 1f;
            float maxSpeed = stats.Speed * speedFactor;
            rate = stats.Acceleration;

            if (isBoosting)
            {
                maxSpeed *= stats.BoostMultiplier;
                rate *= stats.BoostAccelerationModifier;
                engine.UpdateAnimation(EngineData.BOOST_ANIMATION);
            }
            else
            {
                engine.UpdateAnimation(EngineData.MOVING_ANIMATION);
            }

            Vector2 forward = -Player.Transform.Y;
            Vector2 right = Player.Transform.X;
            targetVelocity = (forward * input.Y + right * input.X) * maxSpeed;
        }
        else
        {
            engine.UpdateAnimation(""); // flames off
        }

        Player.Velocity = Player.Velocity.MoveToward(targetVelocity, rate * dt);
        engine?.ChangeAnimation(Player.Velocity);
        Player.MoveAndSlide();
    }
/*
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
    }*/
}