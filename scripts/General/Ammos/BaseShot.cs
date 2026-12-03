using Godot;

public partial class BaseShot : Area2D
{
	protected float speed;
	protected float damage;
	public Vector2 direction;
	public AmmoData ammoData;
	[Export] public float MaxLifetime = 8f;
	private float age = 0f;
	[Export]
	VisibleOnScreenNotifier2D VisibleOnScreenNotifier2D;
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		AreaEntered += OnBodyEntered;
		VisibleOnScreenNotifier2D.ScreenExited += QueueFree;
	}

	public override void _Process(double delta)
	{
		GlobalPosition += direction * speed * (float)delta;

		// ScreenExited only fires after a shot was on screen; never leak the others
		age += (float)delta;
		if (age >= MaxLifetime)
			QueueFree();
	}

	public virtual void Setup(InstantAmmoData ammo, float finalDamage = 0)
	{
		ammoData = ammo;
		speed = ammo.Speed;
		damage = finalDamage == 0 ? ammo.Damage : finalDamage;
		direction = Vector2.Up.Rotated(Rotation);
	}

	protected virtual void OnBodyEntered(Node body)
	{

		if (body is IDamageable dmg)
		{
			dmg.OnApplyDamage(new DamageData
			{
				Amount = damage,
				Source = this,
				Type = DamageType.Normal,
				IgnoreArmor = false,
				IgnoreShield = false,
				CritMultiplier = 1f,
				ArmorPenetration = 0f
			});
		}

		if (ammoData?.ImpactScene != null)
		{
			var impact = ammoData.ImpactScene.Instantiate<Node2D>();
			GetTree().CurrentScene.AddChild(impact);
			impact.GlobalPosition = GlobalPosition;
		}

		QueueFree();
	}
}