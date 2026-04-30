using Godot;
using System;

public partial class LaserImpact : GpuParticles2D
{
	public override void _Ready()
	{
		Restart();
		Emitting = true;
		OneShot = true;
		GetTree().CreateTimer(Lifetime).Timeout +=IamFree;
	}
	public void IamFree()
	{
		 QueueFree();
	}

}
