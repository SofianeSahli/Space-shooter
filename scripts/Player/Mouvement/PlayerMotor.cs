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

        float maxSpeed = stats.Speed;

        if (input != Vector2.Zero)
        {
            float speed = stats.Speed;
            float accel = stats.Acceleration;

            float speedFactor = (input.Y < 0 || Mathf.Abs(input.X) > 0) ? 0.33f : 1f;

            speed *= speedFactor;
            maxSpeed *= speedFactor;

            if (isBoosting)
            {
                engine.UpdateAnimation(EngineData.BOOST_ANIMATION);

                speed *= stats.BoostMultiplier;
                maxSpeed *= stats.BoostMultiplier;
                accel *= stats.BoostAccelerationModifier;
            }
            else
            {
                engine.UpdateAnimation(EngineData.MOVING_ANIMATION);
            }

            Vector2 forward = -Player.Transform.Y;
            Vector2 right = Player.Transform.X;
            Vector2 moveDir = forward * input.Y + right * input.X;

            velocity = velocity.MoveToward(moveDir * speed, accel * dt);
        }
        else
        {
            velocity = velocity.MoveToward(Vector2.Zero, stats.Friction * dt);
        }

        Player.Velocity = velocity.LimitLength(maxSpeed);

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