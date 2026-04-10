using Godot;
using System;

public partial class Hunter : BaseEnnemy
{
    [Export] public float PreferredDistance;
    [Export] public float SlowRadius;

    private RandomNumberGenerator rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        base._Ready();

        rng.Randomize();
        BulletScene = GD.Load<PackedScene>("res://Scenes/Ennemies/Ammos/BulletRedEnnemies.tscn");
    }

    protected override void UpdateMovement(float dt)
    {
        Vector2 toPlayer = player.GlobalPosition - GlobalPosition;
        float distance = toPlayer.Length();
        if (distance >= DetectionRange && !TargetLocked)
            return;
        TargetLocked = true;
        Vector2 direction = toPlayer.Normalized();

        Rotation = direction.Angle() + Mathf.Pi / 2f;

        Vector2 targetVelocity = direction * Speed;

        // 🔻 Slow down near player
        if (distance < SlowRadius)
        {
            float t = Mathf.Clamp(distance / SlowRadius, 0f, 1f);
            t *= t;
            targetVelocity *= t;
        }

        // 🔻 Stop or back away
        if (distance < PreferredDistance)
        {
            Vector2 away = (GlobalPosition - player.GlobalPosition).Normalized();
            targetVelocity = away * Speed * 0.3f; // soft repel
        }

        // 🔻 Add separation
        Vector2 separation = GetSeparationForce();
        targetVelocity += separation;

        Velocity = Velocity.MoveToward(targetVelocity, Acceleration * dt);
        MoveAndSlide();
    }


    // 🔥 Customize bullet
    protected override void ConfigureBullet(Bullet bullet)
    {
        bullet.Speed = 800f;
        bullet.ImpactDamage = 25f;
        bullet.DesiredScale = Vector2.One * 0.5f;
    }

    public override void OnTookDamage(float current, float max)
    {
        // throw new NotImplementedException();
    }

}