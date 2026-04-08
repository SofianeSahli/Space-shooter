using Godot;
using System;

public partial class Dreadnought : BaseEnnemy
{
	[Export] public float PreferredDistance = 500f;
	[Export] public float SlowRadius = 700f;
	[Export] public PackedScene MinionScene;
	[Export] public int MaxMinions = 5;
	[Export] public float SpawnCooldown = 3f;
	[Export] public float SpawnRadius = 100f;

	private float spawnTimer = 0f;
	private int currentMinions = 0;

	public override void _Ready()
	{
		base._Ready();
		MinionScene = GD.Load<PackedScene>("res://Scenes/Ennemies/Hunter.tscn");
		ShootRange = 700;
	}
	protected override void ConfigureBullet(Bullet bullet)
	{
		bullet.Speed = 600f;
		bullet.ImpactDamage = 80f;
		bullet.DesiredScale = new Vector2(5, 5);
	}
	protected override void UpdateMovement(float dt)
	{
		Vector2 toPlayer = player.GlobalPosition - GlobalPosition;
		float distance = toPlayer.Length();
		Vector2 direction = toPlayer.Normalized();
		Rotation = direction.Angle() + Mathf.Pi / 2f;
		Vector2 targetVelocity = direction * Speed;

		if (distance < SlowRadius)
		{
			float t = Mathf.Clamp(distance / SlowRadius, 0f, 1f);
			t *= t;
			targetVelocity *= t;
		}

		if (distance < PreferredDistance)
		{
			if (Velocity.Length() < 10f)
				Velocity = Vector2.Zero;
		}

		Velocity = Velocity.MoveToward(targetVelocity, Acceleration * dt);
		MoveAndSlide();
	}
	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);

		if (IsDying) return;
		BulletScene = GD.Load<PackedScene>("res://Scenes/Ennemies/Ammos/Waves.tscn");
		float dt = (float)delta;
		spawnTimer -= dt;

		if (spawnTimer <= 0f)
		{
			TrySpawn();
			spawnTimer = SpawnCooldown;
		}
	}
	private void TrySpawn()
	{
		if (MinionScene == null) return;

		if (currentMinions >= MaxMinions)
			return;

		var minion = MinionScene.Instantiate<CharacterBody2D>();
		minion.AddToGroup("RadarDetectable");
		minion.AddToGroup("Hunntersa");
		Vector2 offset = new Vector2(
			(float)GD.RandRange(-SpawnRadius, SpawnRadius),
			(float)GD.RandRange(-SpawnRadius, SpawnRadius)
		);

		minion.GlobalPosition = GlobalPosition + offset;
		GetTree().CurrentScene.AddChild(minion);
		currentMinions++;

		// 🔥 IMPORTANT: listen for minion death
		if (minion is BaseEnnemy enemy)
		{
			enemy.TreeExited += OnMinionRemoved;
		}
	}
	private void OnMinionRemoved()
	{
		currentMinions = Mathf.Max(0, currentMinions - 1);
	}
	public override void OnShouldDie()
	{
		base.OnShouldDie();

		// optional: stop spawning immediately
		spawnTimer = float.MaxValue;
	}

	public override void OnTookDamage(float current, float max)
	{
		// throw new NotImplementedException();
	}

}
