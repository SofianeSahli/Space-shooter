using Godot;
using System;

[GlobalClass]
public partial class AmmoData : BaseItemData
{
    [Export] public float Speed;

    [Export] public PackedScene ImpactScene;

    [Export] public float MaxScale;
    [Export] public float MinScale;

    [Export] public bool IsCharedShot;

    [Export] public float MaxSpeed;
    [Export] public float MinSpeed;

    [Export] public float MaxDamage;
    [Export] public float MinDamage;

    [Export]
    public float ImpactDamage;

    [Export]
    public Vector2 DesiredScale;
}