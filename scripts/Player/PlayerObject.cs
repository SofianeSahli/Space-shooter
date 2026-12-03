using Godot;
using System;
using System.Threading.Tasks;

public partial class PlayerObject : CharacterBody2D, IDamageable, IShieldable
{
	[Export] public Texture2D Damaged;
	[Export] public Texture2D SlightDamage;
	[Export] public Texture2D VeryDamaged;
	[Export] public Texture2D FullHealth;
	public Sprite2D PlayerSprite;
	private AnimatedSprite2D AnimatedSprite;
	private CollisionPolygon2D CollisionPolygon;
	public string CurrentZone { get; set; }
	protected DamageProcessor DamageProcessor = new();
	private ShaderMaterial blinkMaterial;
	private HealthIndicator HealthManager;
	public Action OnShieldBreak;

	public override void _Ready()
	{
		base._Ready();
		PlayerSprite = GetNode<Sprite2D>("Sprite2D");
		AnimatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		CollisionPolygon = GetNode<CollisionPolygon2D>("CollisionPolygon2D");
		blinkMaterial = PlayerSprite.Material as ShaderMaterial;
		HealthManager = DamageableHelper.Setup(this, OnShouldDie, OnTookDamage);
		//DamageProcessor.OnShieldHit += OnShieldHit;
		DamageProcessor.OnShieldBreak += BreakShield;
		//DamageProcessor.OnDamageTaken += OnDamageTaken;
		if (AnimatedSprite != null)
			AnimatedSprite.AnimationFinished += OnAnimationFinished;
	}

	public override void _PhysicsProcess(double delta)
	{
		DamageProcessor.Update((float)delta);
	}

	public void PlayDeathAnimation()
	{
		PlayerSprite.Visible = false;
		AnimatedSprite.Visible = true;
		GetNode<Node2D>("EngineMarker")?.QueueFree();
		AnimatedSprite.Play("Explosion");
		CollisionPolygon.SetDeferred("disabled", true);
	}

	public void OnAnimationFinished()
	{
		GameManager.Instance.ChangeScene(ScenaPathConst.GameOver);
	}

	public void ChangeCurrentZone(string NewZone)
	{
		CurrentZone = NewZone;
		PlayerEventBus.Instance.EmitZoneChanged(CurrentZone);
	}

	public void OnShouldDie()
	{
		PlayDeathAnimation();
	}

	public void OnTookDamage(float current, float max)
	{
		float healthPercent = current / max;

		if (healthPercent > 0.75f)
			PlayerSprite.Texture = FullHealth;
		else if (healthPercent > 0.5f)
			PlayerSprite.Texture = SlightDamage;
		else if (healthPercent > 0.25f)
			PlayerSprite.Texture = Damaged;
		else
			PlayerSprite.Texture = VeryDamaged;
	}


	private bool isBlinking = false;

	public async void PerformBlink(Vector2 targetPosition)
	{
		if (blinkMaterial == null || isBlinking) return;
		isBlinking = true;

		var space = GetWorld2D().DirectSpaceState;
		var query = PhysicsRayQueryParameters2D.Create(
			GlobalPosition,
			targetPosition
		);
		query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

		var result = space.IntersectRay(query);

		if (result.Count > 0)
			targetPosition = (Vector2)result["position"];

	var bounds = GameManager.Instance.WorldBounds;
		float padding = 20f;
		targetPosition = new Vector2(
			Mathf.Clamp(targetPosition.X, bounds.Position.X + padding, bounds.Position.X + bounds.Size.X - padding),
			Mathf.Clamp(targetPosition.Y, bounds.Position.Y + padding, bounds.Position.Y + bounds.Size.Y - padding)
		);
		blinkMaterial.SetShaderParameter("direction", 0f);
		await FadeBlink(1f, 0f);
		GlobalPosition = targetPosition;
		Velocity = Vector2.Zero;
		await ToSignal(GetTree().CreateTimer(0.05f), SceneTreeTimer.SignalName.Timeout);
		blinkMaterial.SetShaderParameter("direction", 1f);
		await FadeBlink(0f, 1f);
		isBlinking = false;
	}

	private async Task FadeBlink(float from, float to)
	{
		var tween = CreateTween();

		tween.TweenMethod(Callable.From((float v) =>
		{
			blinkMaterial.SetShaderParameter("reveal", v);
		}), from, to, 0.18f);

		await ToSignal(tween, Tween.SignalName.Finished);
	}

	private void SpawnFlash()
	{
	}

	public void OnApplyDamage(DamageData damage)
	{
		float finalDamage = DamageProcessor.ProcessDamage(damage);

		if (finalDamage <= 0f)
			return;

		HealthManager.ApplyDamage(-finalDamage);
	}

	public void ApplyShield(float amount, float duration)
	{
		DamageProcessor.ApplyShield(amount, duration);
	}
	
	public void BreakShield()
	{
		OnShieldBreak?.Invoke();
	}

		public override void _ExitTree()
	{
		if (AnimatedSprite != null)
			AnimatedSprite.AnimationFinished -= OnAnimationFinished;

		base._ExitTree();
	}

}