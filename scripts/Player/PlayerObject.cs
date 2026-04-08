using Godot;
using System;

public partial class PlayerObject : CharacterBody2D, IDamageable
{
	[Export]
	public Texture2D Damaged;
	[Export]
	public Texture2D SlightDamage;
	[Export]
	public Texture2D VeryDamaged;
	[Export]
	public Texture2D FullHealth;
	public Sprite2D PlayerSprite;
	private AnimatedSprite2D AnimatedSprite;
	public String CurrentZone { get; set; }
	private CollisionPolygon2D CollisionPolygon;
	[Signal]
	public delegate void CurrentZoneChangedEventHandler(string CurrentZone);
	Camera2D Camera;
	private HealthIndicator HealthIndicator;
	public override void _Ready()
	{
		base._Ready();
		PlayerSprite = GetNode<Sprite2D>("Sprite2D");
		HealthIndicator = DamageableHelper.Setup(this, OnShouldDie, OnTookDamage);
		AnimatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		AnimatedSprite.AnimationFinished += OnAnimationFinished;
		CollisionPolygon = GetNode<CollisionPolygon2D>("CollisionPolygon2D");
	}
	public void HealthUpdated(float current, float max)
	{

	}

	public void PlayDeathAnimation()
	{
		PlayerSprite.Visible = false;
		AnimatedSprite.Visible = true;
		GetNode<Node2D>("EngineMarker").QueueFree();
		AnimatedSprite.Play("Explosion");
		CollisionPolygon.SetDeferred("disabled", true); ;
	}
	public void OnAnimationFinished()
	{
		GameManager.Instance.ChangeScene("GameOver");

	}

	public void ChangeCurrentZone(string NewZone)
	{
		CurrentZone = NewZone;
		EmitSignal(SignalName.CurrentZoneChanged, CurrentZone);
	}

	public void OnShouldDie()
	{
		PlayDeathAnimation();
	}

	public void OnTookDamage(float CurrentHeal, float MaxHealth)
	{
		float healthPercent = CurrentHeal / MaxHealth;
		GD.Print(CurrentHeal, MaxHealth);
		if (healthPercent > 0.75f)
		{
			PlayerSprite.Texture = FullHealth;
		}
		else if (healthPercent > 0.5f)
		{
			PlayerSprite.Texture = SlightDamage;
		}
		else if (healthPercent > 0.25f)
		{
			PlayerSprite.Texture = Damaged;
		}
		else
		{
			PlayerSprite.Texture = VeryDamaged;
		}
	}

	public override void _ExitTree()
	{
		AnimatedSprite.AnimationFinished -= OnAnimationFinished;
		base._ExitTree();

	}
}
