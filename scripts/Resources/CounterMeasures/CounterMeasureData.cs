using Godot;
using System;
[GlobalClass]
public abstract partial class CounterMeasureData : BaseItemData
{

    [Export] public float Cooldown = 5f;

    [Signal] 
    public delegate void StillOnCooldownEventHandler();
    public abstract  void Activate(CharacterBody2D owner);
    public abstract void EmitStillOnCooldown();
}