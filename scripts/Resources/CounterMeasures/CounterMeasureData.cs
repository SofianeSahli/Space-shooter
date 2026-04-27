using Godot;
using System;
[GlobalClass]
public abstract partial class CounterMeasureData : Resource
{

    [Export] public float Cooldown;
    [Export] public float Duration;
    [Export] public float Damage;
    [Export] public float Distance;

    [Signal]
    public delegate void StillOnCooldownEventHandler();
    public abstract void Activate(CharacterBody2D owner, RuntimeAbility stats);
    public abstract void EmitStillOnCooldown();
}