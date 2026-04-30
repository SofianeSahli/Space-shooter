using Godot;
using System.Collections.Generic;

public partial class FireTrails : Area2D
{
    [Export] public float DamagePerTick = 10f;
    [Export] public float TickRate = 0.25f; // damage every 0.25s

    private Dictionary<Node, float> timers = new();

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        var keys = new List<Node>(timers.Keys);

        foreach (var body in keys)
        {
            if (body == null || !IsInstanceValid(body))
            {
                timers.Remove(body);
                continue;
            }

            timers[body] -= dt;

            if (timers[body] <= 0f)
            {
                ApplyDamage(body);
                timers[body] = TickRate;
            }
        }
    }

    private void OnBodyEntered(Node body)
    {
        // Only track enemies
        if (body is IDamageable)
        {
            timers[body] = 0f; // instant first tick
        }
    }

    private void OnBodyExited(Node body)
    {
        if (timers.ContainsKey(body))
            timers.Remove(body);
    }

    private void ApplyDamage(Node body)
    {
        if (body is IDamageable damageable)
        {
            damageable.OnApplyDamage(new DamageData
            {
                Amount = DamagePerTick,
                Source = this,
                Type = DamageType.Normal,
                IgnoreArmor = false,
                IgnoreShield = false,
                CritMultiplier = 1f,
                ArmorPenetration = 0f
            });
        }
    }
}