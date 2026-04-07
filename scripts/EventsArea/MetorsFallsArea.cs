using Godot;
using System;

public partial class MetorsFallsArea : BaseEventArea
{

	[Export]
	PackedScene AsteroidBluePrint = GD.Load<PackedScene>("res://Scenes/Ennemies/Asteroid.tscn");
	[Export]
	private Node2D AsteroidManager;
	private Timer MeteorTimer;
	public override void _Ready()
	{
		AsteroidManager = GetNode<Node2D>("AsteroidManager");
		MeteorTimer = GetNode<Timer>("MeteorTimer");
		MeteorTimer.Timeout += TimerTimeOut;
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
		ZoneName = "Metors Rains";
		Color = Colors.Red;
	}

	public void TimerTimeOut()
	{
		for (int i = 0; i < 5; i++)
		{
			var Asteroid = AsteroidBluePrint.Instantiate();
			AsteroidManager.AddChild(Asteroid);
		}
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public override void OnBodyEntered(Node2D body)
	{
		MeteorTimer.Start();

		base.OnBodyEntered(body);
	}
	
	public override void OnBodyExited(Node2D body)
	{
		base.OnBodyExited(body);
		MeteorTimer.Stop();

	}
}
