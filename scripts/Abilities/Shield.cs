using Godot;
using System;

public partial class Shield : Node2D
{
    private CharacterBody2D owner;
    private IShieldable shieldable;
    AnimatedSprite2D AnimatedSprite2D;
    private GpuParticles2D particles;

    public override void _Ready()
    {
        particles = GetNodeOrNull<GpuParticles2D>("Particles");
        AnimatedSprite2D = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
      
    }

    public void Init(CharacterBody2D ownerRef)
    {
        owner = ownerRef;
        shieldable = owner as IShieldable;

        if (shieldable is PlayerObject player)
        {
            player.OnShieldBreak += OnShieldBreak;
        }
    }

    private async void OnShieldBreak()
    {
        AnimatedSprite2D.Visible = false;
        if (particles != null)
        {
            particles.Restart(); 

            await ToSignal(
                GetTree().CreateTimer(particles.Lifetime),
                SceneTreeTimer.SignalName.Timeout
            );
        }

        QueueFree();
    }

    public override void _ExitTree()
    {
        if (shieldable is PlayerObject player)
        {
            player.OnShieldBreak -= OnShieldBreak;
        }
    }
}