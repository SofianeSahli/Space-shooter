using System;
using Godot;

public static class DamageableHelper
{
    public static HealthIndicator Setup(
        Node owner,
        Action onDeath,
        Action<float, float> onDamaged
    )
    {
        var health = owner.GetNode<HealthIndicator>("HealthIndicator");

        // 🔥 correct signals
        health.Connect(
            HealthIndicator.SignalName.Died,
            Callable.From(onDeath)
        );

        health.Connect(
            HealthIndicator.SignalName.Damaged,
            Callable.From(onDamaged)
        );

        return health;
    }
}