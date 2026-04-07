using Godot;
using System;

public partial class Engine : Node2D
{
    [Export] public EngineData Stats;


    public bool IsBoosting { get; set; } = false;
    public bool IsMoving { get; set; } = false;
    public GpuParticles2D LeftFlame;
    public GpuParticles2D RightFlame;

    private string currentAnimation = "";

    public override void _Ready()
    {
        LeftFlame = GetNode<GpuParticles2D>("Particles/LeftTrails");
        RightFlame = GetNode<GpuParticles2D>("Particles/RightTrails");
    }


    public void UpdateAnimation(string AnimationName)
    {
        if (string.IsNullOrEmpty(AnimationName))
        {
            LeftFlame.Visible = false;
            RightFlame.Visible = false;

        }
        else if (AnimationName == EngineData.MOVING_ANIMATION)
        {

            LeftFlame.Visible = true;
            RightFlame.Visible = true;
            LeftFlame.Lifetime = 0.2;
            RightFlame.Lifetime = 0.2;
        }
        else
        {
            LeftFlame.Lifetime = 0.5;
            RightFlame.Lifetime = 0.5;
        }
    }

    public void ChangeAnimation(Vector2 velocity)
    {
        IsMoving = velocity.Length() > 5f;
    }
}